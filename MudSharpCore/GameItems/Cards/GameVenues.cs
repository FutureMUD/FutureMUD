#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Effects;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MudSharp.TimeAndDate;

namespace MudSharp.GameItems.Cards;

/// <summary>Window identifies the game day on which this shift opened, including after midnight.</summary>
internal readonly record struct GamingShift(bool Open, long Window)
{
	internal static GamingShift At(long day, int hour, int opens, int closes, int hoursPerDay)
	{
		if (hour < 0 || hour >= hoursPerDay || opens < 0 || opens >= hoursPerDay ||
		    closes < 0 || closes >= hoursPerDay)
		{
			return default;
		}

		var overnight = opens >= closes;
		var open = overnight ? hour >= opens || hour < closes : hour >= opens && hour < closes;
		return new GamingShift(open, overnight && hour < opens ? day - 1 : day);
	}

	internal static GamingShift Current(IFuturemud world, GamingVenue venue) =>
		venue.Enabled ? Current(world, venue.CalendarId, venue.Opens, venue.Closes) : default;

	internal static GamingShift Current(IFuturemud world, long? calendar, int opens, int closes)
	{
		if (calendar is not { } id ||
		    world.Calendars.Get(id)?.CurrentDateTime is not { } now)
		{
			return default;
		}

		var clock = now.Clock;
		var primary = now.GetByTimeZone(clock.PrimaryTimezone);
		var seconds = (long)clock.HoursPerDay * clock.MinutesPerHour * clock.SecondsPerMinute;
		var day = Math.DivRem(MudInstant.FromMudDateTime(primary).Ticks, seconds, out var remainder);
		return At(remainder < 0 ? day - 1 : day, primary.Time.Hours, opens, closes, clock.HoursPerDay);
	}
}

/// <summary>Local, short-lived and single use. Persist the admitted seat, never a reusable door pass.</summary>
internal sealed class GamingInvitation(ICharacter owner, GamingTable table, ICharacter sponsor) : Effect(owner)
{
	internal long Surface { get; } = table.SurfaceId;
	private long Venue { get; } = table.VenueId;
	private long Body { get; } = owner.Body.Id;
	private GamingShift Issued { get; } = GamingShift.Current(owner.Gameworld, table.Venue);
	protected override string SpecificEffectType => "GamingInvitation";
	public override string Describe(IPerceiver voyeur) => $"Invitation to game table #{Surface.ToString("N0", voyeur)}.";

	internal bool Matches(ICharacter guest, GamingTable place) =>
		Surface == place.SurfaceId && Venue == place.VenueId && Body == guest.Body.Id &&
		(!Issued.Open || Issued == GamingShift.Current(guest.Gameworld, place.Venue)) &&
		sponsor != guest && sponsor.ColocatedWith(guest) && sponsor.Location?.Id == place.RoomId &&
		GameVenues.CanSponsor(sponsor, place);
}

internal static class GameVenues
{
	internal const string Lesson = "lesson";
	internal const string Public = "public";
	internal const string Private = "private";

	internal static IQueryable<GamingTable> Tables(FuturemudDatabaseContext db) =>
		db.GamingTables.AsNoTracking().Include(x => x.Venue).Include(x => x.Games);

	internal static GamingTable? Find(long surface)
	{
		if (surface == 0)
		{
			return null;
		}

		using (new FMDB())
		{
			return Tables(FMDB.Context).SingleOrDefault(x => x.SurfaceId == surface);
		}
	}

	internal static List<GamingTable> Nearby(ICharacter actor)
	{
		var room = actor.Location.Id;
		using (new FMDB())
		{
			return Tables(FMDB.Context).Where(x => x.RoomId == room && x.Venue.Enabled)
				.OrderBy(x => x.Label)
				.ToList()
				.Where(x => Furniture(actor, x) is not null)
				.ToList();
		}
	}

	internal static IGameItem? Furniture(ICharacter actor, GamingTable table) =>
		actor.Location?.Id == table.RoomId
			? actor.Location.LayerGameItems(actor.RoomLayer).FirstOrDefault(x => x.Id == table.SurfaceId &&
				x.IsItemType<ITable>() && actor.ColocatedWith(x) && actor.CanSee(x))
			: null;

	internal static bool CanSponsor(ICharacter actor, GamingTable place) =>
		place.Service == Private && actor.Location?.Id == place.RoomId && actor.State.IsAble() && CardSession.Connected(actor) &&
		actor.Movement is null && actor.Combat is null &&
		(actor.IsAdministrator() ||
		 place.SponsorClanId is { } clan && actor.ClanMemberships.Any(x => x.Clan.Id == clan && !x.IsArchivedMembership) ||
		 place.RegularSponsors && place.RegularId == GameLedger.Identity(actor) && GamePlayerAI.Active(actor) is not null &&
		 RegularAvailable(actor, place));

	internal static GamingInvitation? Invitation(ICharacter guest, GamingTable place) =>
		guest.EffectsOfType<GamingInvitation>().FirstOrDefault(x => x.Matches(guest, place));

	internal static void Invite(ICharacter guest, GamingTable place, ICharacter sponsor)
	{
		foreach (var prior in guest.EffectsOfType<GamingInvitation>().Where(x => x.Surface == place.SurfaceId).ToList())
		{
			guest.RemoveEffect(prior);
		}

		guest.AddEffect(new GamingInvitation(guest, place, sponsor), TimeSpan.FromMinutes(2));
		guest.OutputHandler.Send($"{sponsor.HowSeen(guest, true)} offers you a seat at {place.Label.ColourName()} for two minutes. You may start or join one sitting. This commits no money.");
	}

	internal static bool RegularAvailable(ICharacter actor, GamingTable place) =>
		place.RegularId != GameLedger.Identity(actor) || !place.ScheduledRegular || GamingShift.Current(actor.Gameworld, place.Venue).Open;

	internal static bool Permitted(GamingTable place, long room, long? rules) =>
		place.Venue.Enabled && place.RoomId == room && place.Service is Lesson or Public or Private &&
		(rules is null || place.Games.Count == 0 || place.Games.Any(x => x.RulesId == rules));

	internal static bool MayStake(GamingTable place, GamingShift shift, decimal unit) =>
		place.Service is Public or Private && shift.Open && unit >= place.MinimumUnit;

	internal static bool Admitted(GamingTable place, CardSeat seat, bool player) =>
		place.Service != Private || !player || seat.Admission == place.VenueId;

	internal static string? Refusal(CardSession session, PracticeGame game, decimal? unit)
	{
		var layout = session.Table;
		var place = Find(layout.Surface);
		if (place is null)
		{
			return null;
		}

		if (!Permitted(place, layout.Room, game.Definition))
		{
			return "This establishment does not offer that game at this table.";
		}

		if (unit is { } amount && !MayStake(place, GamingShift.Current(session.Anchor.Gameworld, place.Venue), amount))
		{
			return "The table is closed for those stakes. You can still play for counters.";
		}

		if (place.Service == Private && !layout.ByInvitation)
		{
			return "This table requires a fresh invitation.";
		}

		var host = unit is null ? null : GamingWork.AtTable(place.SurfaceId);
		foreach (var seat in layout.Seats)
		{
			if (session.Player(seat.Number) is not { } actor ||
			    !Admitted(place, seat, actor.IsPlayerCharacter) || !RegularAvailable(actor, place))
			{
				return "A guest needs a new invitation or a regular is unavailable.";
			}

			if (host is not null && host.HostId == GameLedger.Identity(actor))
			{
				return "The supervising host must sit out a game for coin.";
			}
		}

		return null;
	}
}
