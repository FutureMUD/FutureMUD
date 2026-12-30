#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Models;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.GameItems.Cards;

/// <summary>Witnesses can make a voluntary report. Only the officer may decide to lay a charge.</summary>
internal static class GamingStatements
{
	private const string Unknown = "No such gaming statement is available to you.";
	private const string NoOfficer = "Take your account to an officer of the appropriate authority in person.";
	private static readonly TimeSpan Memory = TimeSpan.FromDays(30);

	internal sealed record Charge(string Incident, string Statement, IRoom Location, MudDateTime When, DateTime Utc);

	internal static ICharacter? Officer(ICharacter witness, ILegalAuthority court)
	{
		if (!court.EnforcementZones.Contains(witness.Location.Zone)) return null;
		if (court.GetEnforcementAuthority(witness) is not null) return witness;
		return witness.Location.CharactersInImmediateVicinity(witness).FirstOrDefault(x => x != witness &&
			x.State.IsAble() && CardSession.Connected(x) && x.CanHear(witness) && witness.CanSee(x) &&
			(x.AffectedBy<EnforcerEffect>(court) || court.GetEnforcementAuthority(x) is not null));
	}

	private static string Present(GamingObservation memory, IPerceiver viewer) =>
		$"[{memory.Id.ToString("0", viewer).ColourValue()}] {memory.Account} " +
		(memory.Recognised ? "I recognised the keeper." : "I can describe the keeper.");

	private static string Deliver(ICharacter witness, GamingObservation? observation, FuturemudDatabaseContext db)
	{
		if (observation is null || observation.ReportedAt is not null ||
		    observation.WitnessId != GameLedger.Identity(witness) ||
		    observation.ObservedAt < RuntimeClock.UtcNow - Memory ||
		    witness.Gameworld.LegalAuthorities.Get(observation.AuthorityId) is not { } court)
		{
			return "You have no such unreported recollection.";
		}

		if (Officer(witness, court) is not { } officer) return NoOfficer;
		observation.Reporter = witness.HowSeen(officer, flags: PerceiveIgnoreFlags.IgnoreSelf).StripANSIColour();
		observation.ReportedAt = RuntimeClock.UtcNow;
		db.SaveChanges();
		if (officer != witness)
		{
			officer.OutputHandler.Send($"{observation.Reporter.ProperSentences()} gives a gaming statement. {Present(observation, officer)}");
		}

		return $"You give your account to {court.Name.ColourName()}. The officer decides whether to bring a charge.";
	}

	internal static void OfferAccount(ICharacter npc, string sitting, UnlicensedOffer offer)
	{
		if (npc.Gameworld.Laws.Get(offer.Law)?.Authority is not { } court || Officer(npc, court) is null) return;
		try
		{
			var identity = GameLedger.Identity(npc);
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			var db = FMDB.Context;
			var account = db.GamingObservations.SingleOrDefault(x => x.WitnessId == identity &&
				x.SittingKey == sitting && x.KeeperId == offer.KeeperId && x.AuthorityId == court.Id);
			Deliver(npc, account, db);
		}
		catch (Exception error)
		{
			npc.Gameworld.DebugMessage($"A regular could not give a gaming statement. {error.GetType().Name}");
		}
	}

	internal static string Report(ICharacter actor, StringStack input)
	{
		var identity = GameLedger.Identity(actor);
		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var database = new FMDB();
		var db = FMDB.Context;
		if (input.IsFinished)
		{
			var since = RuntimeClock.UtcNow - Memory;
			var accounts = db.GamingObservations.AsNoTracking().Where(x => x.WitnessId == identity &&
					x.ReportedAt == null && x.ObservedAt >= since)
				.OrderByDescending(x => x.ObservedAt).Take(25).ToList();
			return accounts.Count == 0 ? "You have no unreported gaming recollections." :
				accounts.Select(x => Present(x, actor)).ListToLines() +
				"\nUse " + "report gaming <number>".ColourCommand() + " in the presence of an officer.";
		}

		if (input.PeekSpeech().EqualTo("statements"))
		{
			input.PopSpeech();
			var courts = actor.Gameworld.LegalAuthorities.Where(x => x.EnforcementZones.Contains(actor.Location.Zone) &&
				(actor.IsAdministrator() || x.GetEnforcementAuthority(actor) is not null)).Select(x => x.Id).ToArray();
			if (courts.Length == 0) return "Only local officers may review delivered statements.";
			var files = db.GamingObservations.AsNoTracking().Where(x => x.ReportedAt != null && courts.Contains(x.AuthorityId));
			if (!input.IsFinished)
			{
				if (!long.TryParse(input.SafeRemainingArgument, out var number)) return Unknown;
				files = files.Where(x => x.Id == number);
			}

			var accounts = files.OrderByDescending(x => x.ReportedAt).Take(25).ToList();
			if (accounts.Count == 0) return Unknown;
			return accounts.Select(x =>
			{
				var receipt = db.GamingRounds.Find(x.RoundKey);
				var status = receipt?.LicenceId is > 0 ? "A licence covered this hand." :
					receipt?.OperationId is > 0 && receipt.AuthorityId == x.AuthorityId && receipt.LawId is > 0
						? $"No licence covered this hand. Investigate law #{receipt.LawId.Value.ToString("0", actor)}."
						: "Licence history unavailable.";
				return $"{x.Reporter} reported to {actor.Gameworld.LegalAuthorities.Get(x.AuthorityId)?.Name}. " +
				       $"{Present(x, actor)} {status}";
			}).ListToLines();
		}

		if (!long.TryParse(input.SafeRemainingArgument, out var id))
		{
			return "Use report gaming, report gaming <number> or report gaming statements [number].";
		}

		try
		{
			return Deliver(actor, db.GamingObservations.Find(id), db);
		}
		catch (DbUpdateException)
		{
			return "Your statement could not be confirmed. Check report gaming before trying again.";
		}
	}

	internal static bool Supports(GamingObservation observation, GamingRound? round, long authority, long law, long accused) =>
		observation.ReportedAt is not null && observation.AuthorityId == authority && observation.WitnessId != accused &&
		observation.KeeperId == accused && round is { LicenceId: null, OperationId: > 0, OperationVersion: > 0 } &&
		round.RoundKey == observation.RoundKey && round.SittingKey == observation.SittingKey &&
		round.AuthorityId == authority && round.LawId == law && round.KeeperId == accused &&
		observation.ObservedAt == round.FundedAt;

	internal static Charge? Check(ICharacter accused, ILaw law, long id, string? corroboration)
	{
		var court = law.Authority;
		var keeper = GameLedger.Identity(accused);
		using var database = new FMDB();
		var db = FMDB.Context;
		var observation = db.GamingObservations.AsNoTracking().SingleOrDefault(x =>
			x.Id == id && x.AuthorityId == court.Id && x.ReportedAt != null);
		if (observation is null || !observation.Recognised && string.IsNullOrWhiteSpace(corroboration)) return null;
		var round = db.GamingRounds.Find(observation.RoundKey);
		if (round is null || !Supports(observation, round, court.Id, law.Id, keeper) ||
		    accused.Gameworld.Rooms.Get(round.RoomId) is not { } room || !court.EnforcementZones.Contains(room.Zone) ||
		    !MudDateTime.TryParse(round.GameTime, accused.Gameworld, out var when) || when.Calendar is null ||
		    when.Calendar.CurrentDateTime - when > law.ActivePeriod) return null;

		var key = $"{round.SittingKey}/{court.Id}/{keeper}";
		if (court.KnownCrimesForIndividual(accused).Concat(court.ResolvedCrimesForIndividual(accused))
		    .Concat(court.StaleCrimes.Where(x => x.CriminalId == keeper))
		    .Any(x => ManualCrimeEvidence.Incident(x.AdditionalInformation) == key)) return null;
		var statement = $"Gaming statement #{observation.Id} from {observation.Reporter}. {observation.Account}";
		return new Charge(key, statement, room, when, round.FundedAt);
	}
}
