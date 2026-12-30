#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

internal static partial class GamingWork
{
	internal static void Notify(GamingTable place, ICharacter host, ICharacter guest, string action)
	{
		if (place.Venue.HostProgId is { } prog)
		{
			host.Gameworld.FutureProgs.Get(prog)?.Execute(host, guest, action);
		}
	}

	internal static bool Together(CardSession session, ICharacter host, ICharacter guest) =>
		GameLedger.Identity(host) != GameLedger.Identity(guest) &&
		session.Intact && session.Available(guest) && session.AtTable(host) &&
		(host.IsPlayerCharacter ? CardSession.Connected(host) : GamePlayerAI.Active(host) is not null) &&
		host.Movement is null && host.Combat is null &&
		CardSession.CanObserve(host, guest, session.Anchor) && CardSession.CanObserve(guest, host, session.Anchor);

	internal static bool Prepare(GamingTable place, ICharacter host, ICharacter guest, GamingBooking work,
		CardSession session, bool check)
	{
		if (session.Table.Surface != place.SurfaceId || !Current(host, place, work) ||
		    session.Table.Game is not { Phase: PracticePhase.Forming, Demonstration: false } game || game.Stake?.Illicit == true ||
		    !Together(session, host, guest) ||
		    game.Stake is not null && (work.Lesson || session.Seat(host) is not null) ||
		    check && !session.EquipmentReady(game))
		{
			return false;
		}

		var guestId = GameLedger.Identity(guest);
		var round = game.Round.ToString("N");
		return Write(host.Gameworld, db =>
		{
			var row = db.GamingBookings.Find(work.Id);
			if (row?.ActiveHostId != work.HostId || row.WitnessedAt is not null)
			{
				return false;
			}

			if (check)
			{
				if (row.RoundKey != round || row.GuestId != guestId || row.CheckedAt is not null)
				{
					return false;
				}

				row.CheckedAt = RuntimeClock.UtcNow;
				return true;
			}

			if (row.RoundKey == round && row.GuestId == guestId)
			{
				return false;
			}

			row.GuestId = guestId;
			row.RoundKey = round;
			row.CheckedAt = null;
			row.PlayedAt = null;
			return true;
		}, db => db.GamingBookings.Find(work.Id) is { } saved && saved.GuestId == guestId &&
		         saved.RoundKey == round && (!check || saved.CheckedAt is not null));
	}

	// A change to the proposal can keep the same round ID. Never transfer a check to
	// different people or terms, or let a later decision certify an automatic timeout.
	internal static bool NeedsNewCheck(CardTable before, CardTable after, bool close, bool timedOut) =>
		before.Surface != 0 && before.Game is { Phase: not PracticePhase.Finished } game &&
		(close || timedOut || after.Game?.Round != game.Round || after.Game.Stake != game.Stake ||
		 after.Game.Handling != game.Handling || before.ByInvitation != after.ByInvitation ||
		 !before.Seats.Select(s => (s.Number, s.Actor, s.Body))
			 .SequenceEqual(after.Seats.Select(s => (s.Number, s.Actor, s.Body))));

	internal static void ResetCheck(GamingBooking row)
	{
		// A paid booking can try again. A requested employee is assigned for just this hand.
		row.GuestId = null;
		row.RoundKey = null;
		row.CheckedAt = null;
		if (row.ContractId is not null && row.Fee == 0)
		{
			row.ActiveHostId = null;
			row.ReleasedAt = RuntimeClock.UtcNow;
		}
	}

	private static bool ClearCheck(FuturemudDatabaseContext db, long surface, string round)
	{
		if (db.GamingBookings.SingleOrDefault(x => x.SurfaceId == surface && x.ActiveHostId != null &&
		    x.RoundKey == round && x.PlayedAt == null) is not { } row)
		{
			return false;
		}

		ResetCheck(row);
		return true;
	}

	internal static Action<FuturemudDatabaseContext> Invalidate(CardTable before)
	{
		var round = before.Game!.Round.ToString("N");
		return db => ClearCheck(db, before.Surface, round);
	}

	internal static bool SameHand(GamingBooking work, CardTable? table) =>
		table?.Game is { Phase: not PracticePhase.Finished } game &&
		table.Surface == work.SurfaceId && game.Round.ToString("N") == work.RoundKey;

	internal static bool Supervising(ICharacter employee) =>
		Active(employee) is { CheckedAt: not null, PlayedAt: null } work &&
		SameHand(work, CardSession.LayoutOn(employee.Gameworld.Items.Get(work.SurfaceId)));

	internal static bool CanRecord(GamingBooking work, long surface, string round, PracticeResult result) =>
		work.ActiveHostId is not null && work.SurfaceId == surface && work.RoundKey == round &&
		work.CheckedAt is not null && work.PlayedAt is null && work.GuestId is not null &&
		work.GuestId != work.HostId && result is PracticeResult.Hit or PracticeResult.Miss or
			PracticeResult.Showdown or PracticeResult.Uncontested;

	// Only a completed playing decision can certify work. Forced exits, timeouts, refunds and
	// abandoning a layout do not call this path. The receipt shares the physical hand's commit.
	internal static Action<FuturemudDatabaseContext>? Evidence(CardSession session, PracticeGame game)
	{
		if (game.Demonstration) return null;
		var surface = session.Table.Surface;
		if (surface == 0 || game.Phase != PracticePhase.Finished || game.Stake?.Illicit == true ||
		    AtTable(surface) is not { } work || !CanRecord(work, surface, game.Round.ToString("N"), game.Result) ||
		    GameVenues.Find(surface) is not { } place)
		{
			return null;
		}

		var people = session.Anchor.Location.LayerCharacters(session.Anchor.RoomLayer).ToList();
		var host = people.Find(x => GameLedger.Identity(x) == work.HostId);
		var guest = people.Find(x => GameLedger.Identity(x) == work.GuestId);
		if (host is null || guest is null || !Current(host, place, work) || !Together(session, host, guest) ||
		    game.Stake is not null && session.Seat(host) is not null)
		{
			return null;
		}

		var automatic = GamePlayerAI.Active(guest) is not null;
		return db =>
		{
			if (db.GamingBookings.Find(work.Id) is not { } row ||
			    !CanRecord(row, surface, game.Round.ToString("N"), game.Result) || row.GuestId != work.GuestId)
			{
				return;
			}

			row.PlayedAt = RuntimeClock.UtcNow;
			if (automatic)
			{
				row.WitnessedAt = row.PlayedAt;
			}
		};
	}

	internal static bool Vouch(ICharacter guest, GamingBooking work, bool agrees) =>
		Write(guest.Gameworld, db =>
		{
			var row = db.GamingBookings.Find(work.Id);
			if (row is not { ActiveHostId: not null, PlayedAt: not null, WitnessedAt: null } ||
			    row.GuestId != GameLedger.Identity(guest) || row.RoundKey != work.RoundKey ||
			    row.HostId == row.GuestId)
			{
				return false;
			}

			if (agrees)
			{
				row.WitnessedAt = RuntimeClock.UtcNow;
			}
			else
			{
				// The assertion concerns the host's service only. The result and any wagers stand.
				row.GuestId = null;
				row.RoundKey = null;
				row.CheckedAt = null;
				row.PlayedAt = null;
			}

			return true;
		}, db => db.GamingBookings.Find(work.Id) is { } saved &&
		         (agrees ? saved.WitnessedAt is not null : saved.GuestId is null));

	internal static bool Close(ICharacter host, GamingTable place, GamingBooking work) =>
		Current(host, place, work) && Write(host.Gameworld, db =>
		{
			if (db.GamingBookings.Find(work.Id) is not
			    { ActiveHostId: not null, PlayedAt: not null, WitnessedAt: not null } row ||
			    row.HostId != GameLedger.Identity(host))
			{
				return false;
			}

			row.ActiveHostId = null;
			row.EarnedAt = RuntimeClock.UtcNow;
			return true;
		}, db => db.GamingBookings.Find(work.Id)?.EarnedAt is not null);

	internal static List<GamingBooking> Owing(ICharacter actor)
	{
		var id = GameLedger.Identity(actor);
		using (new FMDB())
		{
			return FMDB.Context.GamingBookings.AsNoTracking()
				.Where(x => x.HostId == id && x.EarnedAt != null && x.CollectedAt == null && x.Fee > 0)
				.ToList();
		}
	}

	internal static bool Collect(ICharacter actor, GamingBooking booking)
	{
		var id = GameLedger.Identity(actor);
		if (booking.HostId != id || booking.EarnedAt is null || booking.CollectedAt is not null ||
		    booking.Fee <= 0 || !actor.State.IsAble() ||
		    actor.Gameworld.Currencies.Get(booking.CurrencyId) is not { } currency ||
		    GameCoins.Receive(actor, currency, booking.Fee) is not { } delivery)
		{
			return false;
		}

		var key = Guid.NewGuid().ToString("N");
		try
		{
			actor.Gameworld.SaveManager.Flush();
			if (!Write(actor.Gameworld, db =>
			    {
				    if (db.GamingBookings.Find(booking.Id) is not
				        { EarnedAt: not null, CollectedAt: null, ReleasedAt: null, CollectionKey: null } row ||
				        row.HostId != id || row.Fee != booking.Fee || row.CurrencyId != currency.Id ||
				        !delivery.Write(db))
				    {
					    return false;
				    }

				    row.CollectionKey = key;
				    row.CollectedAt = RuntimeClock.UtcNow;
				    return true;
			    }, db => db.GamingBookings.Find(booking.Id)?.CollectionKey == key))
			{
				return false;
			}

			delivery.Publish();
			return true;
		}
		finally
		{
			delivery.Finish();
		}
	}
}
