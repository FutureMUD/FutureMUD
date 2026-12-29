#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MudSharp.RPG.Law;

namespace MudSharp.GameItems.Cards;

/// <summary>Private and professional games both require affirmative permission and an accountable keeper.</summary>
internal static class GamingOperations
{
	internal const string Unavailable = "You cannot offer those unlicensed stakes here. You may play for counters.";

	internal static GamingOperation? Find(CardTable table, PracticeGame game)
	{
		if (table.Surface == 0) return null;
		using (new FMDB())
		{
			return FMDB.Context.GamingOperations.AsNoTracking().SingleOrDefault(x => x.Enabled &&
				x.SurfaceId == table.Surface && x.RoomId == table.Room &&
				x.RulesId == game.Definition && x.Revision == game.Revision);
		}
	}

	internal static bool Reserved(FuturemudDatabaseContext db, long surface) =>
		db.GamingTables.Any(x => x.SurfaceId == surface) ||
		db.TableGameLicences.Any(x => x.SurfaceId == surface) ||
		db.GamingBookings.Any(x => x.SurfaceId == surface && x.ActiveHostId != null);

	internal static bool Covers(GamingOperation op, CardTable table, PracticeGame game, StakeTerms terms) =>
		op.Enabled && terms.Illicit && terms.Unlicensed is { } offer &&
		op.Id == offer.Operation && op.Version == offer.Version && op.LawId == offer.Law &&
		(op.KeeperId is null || op.KeeperId == offer.KeeperId) &&
		(op.Professional
			? offer.House is { } house && house.Site == op.SecuritySiteId && house.Fee == op.HouseFee &&
			  terms.Unit == op.MaximumUnit
			: offer.House is null && table.Dealer == offer.Seat && op.SecuritySiteId is null && op.HouseFee == 0) &&
		table.Surface > 0 && table.ByInvitation && table.Surface == op.SurfaceId && table.Room == op.RoomId &&
		game.Lender == 0 && op.RulesId == game.Definition && op.Revision == game.Revision &&
		op.CurrencyId == terms.Currency && terms.Unit > 0 && terms.Unit <= op.MaximumUnit;

	internal static bool OnSchedule(GamingOperation op, IFuturemud world) =>
		op.Enabled && GamingShift.Current(world, op.CalendarId, op.Opens, op.Closes).Open;

	internal static ICharacter? Keeper(CardSession session, UnlicensedOffer offer) =>
		offer.House is null ? session.Player(offer.Seat) :
			session.Anchor.Location.LayerCharacters(session.Anchor.RoomLayer)
				.FirstOrDefault(x => GameLedger.Identity(x) == offer.KeeperId && session.AtTable(x));

	internal static UnlicensedOffer? HouseOffer(CardSession session, GamingOperation op)
	{
		if (!op.Professional || op.SecuritySiteId is not { } site || op.LawId is not { } law ||
		    !FacilitySecurity.For(session.Anchor.Gameworld).TryKeep(site, op, session, out var keeper, out var charge))
		{
			return null;
		}

		return new UnlicensedOffer(op.Id, op.Version, GameLedger.Identity(keeper), 0, law, charge);
	}

	internal static bool CanKeep(GamingOperation op, ICharacter keeper, decimal unit)
	{
		if (!keeper.IsPlayerCharacter || op.KeeperId is { } id && GameLedger.Identity(keeper) != id)
		{
			return false;
		}

		if (op.PropertyId is { } propertyId &&
		    (keeper.Gameworld.Properties.Get(propertyId) is not { } property ||
		     !property.PropertyLocations.Contains(keeper.Location) ||
		     !(property.Lease is null ? property.IsAuthorisedOwner(keeper) : property.IsAuthorisedLeaseHolder(keeper))))
		{
			return false;
		}

		return op.KeeperProgId is not { } prog || keeper.Gameworld.FutureProgs.Get(prog)?.ExecuteBool(keeper, unit) == true;
	}

	internal static bool Admits(GamingOperation op, ICharacter person, decimal unit, int players)
	{
		if (!person.IsPlayerCharacter && (!op.AllowNpcs ||
		    GamePlayerAI.Active(person) is not { Profile.Illicit: true } ai ||
		    ai.Profile.Surface != 0 && ai.Profile.Surface != op.SurfaceId))
		{
			return false;
		}

		if (op.AdmissionProgId is not { } id) return true;
		if (person.Gameworld.FutureProgs.Get(id) is not { } prog) return false;
		return prog.MatchesParameters([ProgVariableTypes.Character, ProgVariableTypes.Number, ProgVariableTypes.Number])
			? prog.ExecuteBool(person, unit, players)
			: prog.MatchesParameters([ProgVariableTypes.Character, ProgVariableTypes.Number]) && prog.ExecuteBool(person, unit);
	}

	internal static bool CurrentRule(IFuturemud world, GamingOperation op) =>
		world.ItemComponentProtos.OfType<ITableGameRulesPrototype>().Any(x =>
			x.Id == op.RulesId && x.RevisionNumber == op.Revision && x.Status == RevisionStatus.Current &&
			x.Rules.Error == null);

	internal static ILaw? LocalLaw(ICharacter keeper, long id) =>
		keeper.Gameworld.Laws.Get(id) is { CrimeType: CrimeTypes.Gambling, CanBeAppliedAutomatically: false } law &&
		law.Authority.EnforcementZones.Contains(keeper.Location.Zone) ? law : null;

	// Evaluate builder progs before the money transaction. The writer rechecks the version, clock, venue
	// conflicts and seated identities under the same serializable transaction as the stakes.
	internal static string? Refusal(CardSession session, PracticeGame game, StakeTerms terms, ICharacter? joining = null)
	{
		var table = session.Table;
		var world = session.Anchor.Gameworld;
		if (!session.Intact || terms.Unlicensed is not { } offer || !table.ByInvitation ||
		    Find(table, game) is not { } op || !Covers(op, table, game, terms) ||
		    !OnSchedule(op, world) || !CurrentRule(world, op) ||
		    Keeper(session, offer) is not { } keeper || GameLedger.Identity(keeper) != offer.KeeperId ||
		    LocalLaw(keeper, offer.Law) is not { } law)
		{
			return Unavailable;
		}

		using (new FMDB())
		{
			if (Reserved(FMDB.Context, table.Surface)) return Unavailable;
		}

		if (op.Professional)
		{
			if (HouseOffer(session, op) != offer ||
			    op.KeeperProgId is { } prog && world.FutureProgs.Get(prog)?.ExecuteBool(keeper, terms.Unit) != true ||
			    joining is not null && !FacilitySecurity.For(world).MayPlay(offer.House!.Site, joining))
			{
				return Unavailable;
			}
		}
		else if (!session.Available(keeper) || !CanKeep(op, keeper, terms.Unit))
		{
			return Unavailable;
		}

		if (!keeper.IsAdministrator() && keeper.Account?.ActLawfully == true &&
		    GamingLaw.Applies(law, keeper))
		{
			return $"Keeping this table would be a crime. {CrimeExtensions.StandardDisableIllegalFlagText}";
		}

		var players = Math.Min(table.Seats.Count + (joining is null ? 0 : 1), game.Rules.MaximumPlayers);
		if (table.Seats.Any(s => session.Player(s.Number) is not { } person || !session.Available(person) ||
		        !Admits(op, person, terms.Unit, players)) ||
		    joining is not null && !Admits(op, joining, terms.Unit, players))
		{
			return "Someone at the table cannot agree to this private game.";
		}

		return session.Intact && session.Table == table ? null : Unavailable;
	}
}
