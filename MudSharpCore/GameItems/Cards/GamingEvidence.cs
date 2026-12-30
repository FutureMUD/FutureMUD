#nullable enable

using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.GameItems.Cards;

/// <summary>Capture perception before the deal, commit it with the coins, notify only after the commit.</summary>
internal sealed class GamingEvidence(GamingRound round)
{
	internal GamingRound Round { get; } = round;
	private readonly List<GamingObservation> _accounts = [];
	private readonly List<(ICharacter Viewer, string Message)> _notices = [];

	internal static bool Recognises(ICharacter viewer, ICharacter keeper, long keeperId) =>
		viewer.Dubs.Any(x => x.TargetType == CharacterInstanceIdentityComparer.CharacterRecognitionTargetType &&
			x.TargetId == keeperId && ReferenceEquals(x.Owner, viewer) && x.HasVerifiedIdentity && !x.WasIdentityConcealed) &&
		!CharacterRecognitionAuthority.IsObscured(keeper, viewer);

	private static string Pieces(CardTable table) => table.Dice != 0
		? table.Dice.ToString(System.Globalization.CultureInfo.InvariantCulture)
		: string.Join(",", table.Packs.Select(x => x.Item));

	internal static bool Matches(GamingRound? round, CardTable table, PracticeGame game,
		IReadOnlyCollection<TableGameWager> seats) =>
		round is { LicenceId: null, AuthorityId: > 0 } && game.Stake is { Illicit: true, Unlicensed: { } offer } terms &&
		round.RoundKey == game.Round.ToString("N") && round.SittingKey == table.Id.ToString("N") &&
		round.RoomId == table.Room && round.SurfaceId == table.Surface && round.Equipment == Pieces(table) &&
		round.RulesId == game.Definition && round.Revision == game.Revision &&
		(round.Handling == SupervisedPlay.Receipt(game) ||
		 round.Handling is null && game.Handling == Prototypes.GameHandling.Protected) &&
		round.OperationId == offer.Operation && round.OperationVersion == offer.Version &&
		round.LawId == offer.Law && round.KeeperId == offer.KeeperId &&
		round.Terms == terms.Save().ToString(SaveOptions.DisableFormatting) &&
		(offer.House is null
			? seats.Any(s => s.Seat == offer.Seat && s.CharacterId == offer.KeeperId)
			: round.HouseEarnings is null && seats.All(s => s.CharacterId != offer.KeeperId));

	internal static GamingEvidence Capture(CardSession session, PracticeGame game)
	{
		var table = session.Table;
		var terms = game.Stake!;
		var unlicensed = terms.Unlicensed;
		var room = session.Anchor.Location;
		var now = room.DateTime();
		var keeper = (unlicensed is null ? session.Player(table.Dealer) : GamingOperations.Keeper(session, unlicensed))
		             ?? throw new InvalidOperationException("The keeper is no longer present.");
		var world = keeper.Gameworld;
		var authority = unlicensed is null ? null : world.Laws.Get(unlicensed.Law)?.Authority;
		if (unlicensed is not null && authority is null)
		{
			throw new InvalidOperationException("The gaming law no longer exists.");
		}

		var round = new GamingRound
		{
			RoundKey = game.Round.ToString("N"), SittingKey = table.Id.ToString("N"),
			RoomId = table.Room, SurfaceId = table.Surface, Equipment = Pieces(table),
			RulesId = game.Definition, Revision = game.Revision, Title = game.Rules.Title,
			Handling = SupervisedPlay.Receipt(game),
			LicenceId = terms.Licence, OperationId = unlicensed?.Operation, OperationVersion = unlicensed?.Version,
			KeeperId = unlicensed?.KeeperId, LawId = unlicensed?.Law, AuthorityId = authority?.Id,
			Terms = terms.Save().ToString(SaveOptions.DisableFormatting), GameTime = now.GetDateTimeString()
		};
		var evidence = new GamingEvidence(round);
		// Licensed play can be observed and reported as well. A witness cannot infer legality from recall.
		var courts = authority is null
			? world.LegalAuthorities.Where(a => a.EnforcementZones.Contains(room.Zone) &&
				a.Laws.Any(x => x.CrimeType == CrimeTypes.Gambling)).ToList()
			: [authority];
		var keeperId = GameLedger.Identity(keeper);
		foreach (var viewer in room.LayerCharacters(session.Anchor.RoomLayer).ToArray())
		{
			var witness = GameLedger.Identity(viewer);
			if (witness <= 0 || witness == keeperId || !CardSession.Connected(viewer) ||
			    !session.AtTable(viewer) || !CardSession.CanObserve(viewer, keeper, session.Anchor))
			{
				continue;
			}

			var seated = session.Available(viewer);
			var description = keeper.HowSeen(viewer).StripANSIColour();
			var action = $"I saw {description} take stakes for {round.Title}";
			if (!seated) evidence._notices.Add((viewer, $"You see {description} take stakes for {round.Title}."));
			if (!viewer.IsPlayerCharacter && (!seated || GamePlayerAI.Active(viewer)?.Profile.Illicit != true)) continue;

			var recognised = Recognises(viewer, keeper, keeperId);
			var account = $"{action} at {room.Name} on {now.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short)}.";
			if (seated)
			{
				account += $" I accepted {(terms.Licensed ? "licensed" : "unlicensed")} play with a maximum loss of " +
				           $"{terms.Money(world, terms.Maximum(game)).StripANSIColour()}.";
				if (terms.Professional)
				{
					account += $" That included a house fee of {terms.Money(world, terms.Fee).StripANSIColour()}.";
				}
			}

			foreach (var court in courts)
			{
				evidence._accounts.Add(new GamingObservation
				{
					RoundKey = round.RoundKey, SittingKey = round.SittingKey, AuthorityId = court.Id,
					WitnessId = witness, KeeperId = keeperId, Account = account, Recognised = recognised
				});
			}
		}

		return evidence;
	}

	internal void Write(FuturemudDatabaseContext db, DateTime now)
	{
		Round.FundedAt = now;
		db.GamingRounds.Add(Round);
		if (_accounts.Count == 0) return;

		var seen = db.GamingObservations.Where(x => x.SittingKey == Round.SittingKey)
			.Select(x => new { x.KeeperId, x.AuthorityId, x.WitnessId }).ToList()
			.Select(x => (x.KeeperId, x.AuthorityId, x.WitnessId)).ToHashSet();
		foreach (var account in _accounts)
		{
			if (!seen.Add((account.KeeperId, account.AuthorityId, account.WitnessId))) continue;
			account.ObservedAt = now;
			db.GamingObservations.Add(account);
		}
	}

	internal void Publish()
	{
		foreach (var notice in _notices)
		{
			notice.Viewer.OutputHandler.Send(notice.Message);
		}
	}

	internal static void ConsiderReports(CardSession session, PracticeGame game, List<TableGameWager> settled)
	{
		if (game.Stake?.Unlicensed is not { } offer) return;
		foreach (var seat in settled)
		{
			if (session.Player(seat.Seat) is not { } npc || !session.Available(npc) ||
			    GamePlayerAI.Active(npc) is not { } ai || !ai.Profile.WouldReport(seat.Award < seat.Reserved))
			{
				continue;
			}

			GamingStatements.OfferAccount(npc, session.Table.Id.ToString("N"), offer);
		}
	}
}
