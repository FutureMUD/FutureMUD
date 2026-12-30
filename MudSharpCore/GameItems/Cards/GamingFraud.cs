#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.GameItems.Cards;

/// <summary>Voluntary first-hand accounts of completed deception in funded games.</summary>
internal static class GamingFraud
{
	private static readonly TimeSpan Memory = TimeSpan.FromDays(30);
	private static readonly object ChargeLock = new();

	private static string Present(GamingWitness witness, IPerceiver viewer) =>
		$"[{witness.Id.ToString("0", viewer).ColourValue()}] {witness.Account} " +
		(witness.Recognised ? "I recognised the player." : "I can describe the player.");

	private static string Deliver(ICharacter actor, GamingWitness? witness, FuturemudDatabaseContext db)
	{
		var now = RuntimeClock.UtcNow;
		if (witness is null || !witness.Completed || witness.ReportedAt is not null ||
		    witness.WitnessId != GameLedger.Identity(actor) || witness.SubjectId == witness.WitnessId ||
		    witness.ObservedAt < now - Memory || witness.ObservedAt > now ||
		    witness.LawId is not { } lawId || witness.AuthorityId is not { } authorityId ||
		    actor.Gameworld.Laws.Get(lawId) is not { CrimeType: CrimeTypes.Fraud, CanBeAppliedAutomatically: false } law ||
		    law.Authority.Id != authorityId)
		{
			return "You have no such unreported account of completed gaming fraud.";
		}

		if (actor.Gameworld.Rooms.Get(witness.RoomId) is not { } room ||
		    !law.Authority.EnforcementZones.Contains(room.Zone) ||
		    !MudDateTime.TryParse(witness.GameTime, actor.Gameworld, out var when) ||
		    when.Calendar is null || when.Calendar.CurrentDateTime < when)
		{
			return "This account cannot be matched to a local funded game.";
		}

		if (GamingStatements.Officer(actor, law.Authority) is not { } officer)
		{
			return "Take your account to an officer of the appropriate authority in person.";
		}

		witness.Reporter = actor.HowSeen(officer, flags: PerceiveIgnoreFlags.IgnoreSelf).StripANSIColour();
		witness.ReportedAt = now;
		var round = db.GamingRounds.Find(witness.RoundKey);
		var wagers = db.TableGameWagers.AsNoTracking().Where(x => x.RoundKey == witness.RoundKey).ToList();
		if (!wagers.Any(x => Supports(witness, round, wagers, authorityId, lawId, witness.SubjectId, x.CharacterId, now)))
		{
			return "This account cannot be matched to two funded players.";
		}

		db.SaveChanges();
		if (officer != actor)
		{
			officer.OutputHandler.Send($"{witness.Reporter.ProperSentences()} gives a gaming fraud statement. {Present(witness, officer)}");
		}

		return $"You give your account to {law.Authority.Name.ColourName()}. The officer decides whether to bring a charge.";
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
			var accounts = db.GamingWitnesses.AsNoTracking()
				.Where(x => x.WitnessId == identity && x.Completed && x.ReportedAt == null &&
				            x.LawId != null && x.AuthorityId != null && x.ObservedAt >= since)
				.OrderByDescending(x => x.ObservedAt).Take(25).ToList();
			return accounts.Count == 0 ? "You have no unreported accounts of completed gaming fraud." :
				accounts.Select(x => Present(x, actor)).ListToLines() +
				"\nUse " + "report gaming fraud <number>".ColourCommand() + " in the presence of an officer.";
		}

		if (input.PeekSpeech().EqualTo("statements"))
		{
			input.PopSpeech();
			var courts = actor.Gameworld.LegalAuthorities
				.Where(x => x.EnforcementZones.Contains(actor.Location.Zone) &&
				            (actor.IsAdministrator() || x.GetEnforcementAuthority(actor) is not null))
				.Select(x => x.Id).ToArray();
			if (courts.Length == 0) return "Only local officers may review delivered statements.";

			var files = db.GamingWitnesses.AsNoTracking()
				.Where(x => x.Completed && x.ReportedAt != null && x.AuthorityId != null &&
				            courts.Contains(x.AuthorityId.Value));
			if (!input.IsFinished)
			{
				if (!long.TryParse(input.SafeRemainingArgument, out var number)) return "No such gaming fraud statement.";
				files = files.Where(x => x.Id == number);
			}

			var accounts = files.OrderByDescending(x => x.ReportedAt).Take(25).ToList();
			return accounts.Count == 0 ? "No such gaming fraud statement." :
				accounts.Select(x => $"{x.Reporter} reported a gaming fraud account. {Present(x, actor)}").ListToLines();
		}

		if (!long.TryParse(input.SafeRemainingArgument, out var id) || id <= 0)
		{
			return "Use report gaming fraud, report gaming fraud <number> or report gaming fraud statements [number].";
		}

		try
		{
			return Deliver(actor, db.GamingWitnesses.Find(id), db);
		}
		catch (DbUpdateException)
		{
			return "Your statement could not be confirmed. Check report gaming fraud before trying again.";
		}
	}

	// A report must be bound to the same funded round and to two different actual players.
	// The record alone cannot establish a funded game or identify the victim.
	internal static bool Supports(GamingWitness witness, GamingRound? round,
		IReadOnlyCollection<TableGameWager> wagers, long authority, long law, long accused, long victim, DateTime now)
	{
		if (!witness.Completed || witness.ReportedAt is not { } reported ||
		    witness.Id <= 0 || string.IsNullOrWhiteSpace(witness.Account) || string.IsNullOrWhiteSpace(witness.Reporter) ||
		    witness.WitnessId <= 0 || witness.WitnessId == accused || accused <= 0 || victim <= 0 || victim == accused ||
		    witness.SubjectId != accused || witness.LawId != law || witness.AuthorityId != authority ||
		    round is null || !Guid.TryParseExact(round.RoundKey, "N", out var key) || key == Guid.Empty ||
		    witness.RoundKey != round.RoundKey || witness.RoomId <= 0 || witness.RoomId != round.RoomId ||
		    round.RulesId <= 0 || round.FundedAt == default ||
		    witness.ObservedAt < round.FundedAt || reported < witness.ObservedAt || reported > now)
		{
			return false;
		}

		bool Funded(TableGameWager row) =>
			row.RoundKey == round.RoundKey && row.FundedAt == round.FundedAt &&
			row.RulesId == round.RulesId && row.Revision == round.Revision &&
			row.LicenceId == round.LicenceId && row.ComponentId > 0 && row.BodyId > 0 &&
			row.CurrencyId > 0 && row.Unit > 0 && row.Quantum > 0 && row.Reserved > 0 && row.Committed > 0;
		var subject = wagers.Where(x => x.CharacterId == accused && Funded(x)).ToList();
		var other = wagers.Where(x => x.CharacterId == victim && Funded(x)).ToList();
		return subject.Count == 1 && other.Count == 1 && subject[0].Seat != other[0].Seat &&
		       subject[0].ComponentId == other[0].ComponentId && subject[0].CurrencyId == other[0].CurrencyId &&
		       subject[0].Unit == other[0].Unit && subject[0].Quantum == other[0].Quantum;
	}

	internal static bool CanIdentify(GamingWitness witness, string? corroboration) =>
		witness.Recognised || !string.IsNullOrWhiteSpace(corroboration);

	internal static bool Applicable(ILaw law, ICharacter accused, ICharacter victim) =>
		law.CrimeType == CrimeTypes.Fraud && !law.CanBeAppliedAutomatically &&
		law.IsCrime(accused, victim, null!, "manual");

	internal static string Incident(string round, long authority, long accused) =>
		$"fraud/{round}/{authority}/{accused}";

	/// <summary>Officer review is voluntary and still subject to the law's classes and prog.</summary>
	internal static bool TryAccuse(ICharacter officer, ICharacter accused, ICharacter victim, ILaw law,
		long id, string? corroboration)
	{
		lock (ChargeLock)
		{
			var court = law.Authority;
			var accusedId = GameLedger.Identity(accused);
			var victimId = GameLedger.Identity(victim);
			if (law.CrimeType != CrimeTypes.Fraud || law.CanBeAppliedAutomatically ||
			    RuntimeSideEffectContext.IsCrimeCreationSuppressed || DocumentaryRegistry.Manages(law) ||
			    !court.EnforcementZones.Contains(officer.Location.Zone) ||
			    !(officer.IsAdministrator() || court.GetEnforcementAuthority(officer)?.CanAccuseOfCrime(officer, accused, law) == true) ||
			    accused.IsLawfulEnforcementActionAgainst(victim, CrimeTypes.Fraud))
			{
				return false;
			}

			using var database = new FMDB();
			var db = FMDB.Context;
			var witness = db.GamingWitnesses.AsNoTracking().SingleOrDefault(x =>
				x.Id == id && x.AuthorityId == court.Id && x.LawId == law.Id && x.ReportedAt != null);
			if (witness is null || !CanIdentify(witness, corroboration)) return false;
			var round = db.GamingRounds.Find(witness.RoundKey);
			var wagers = db.TableGameWagers.AsNoTracking().Where(x => x.RoundKey == witness.RoundKey).ToList();
			if (!Supports(witness, round, wagers, court.Id, law.Id, accusedId, victimId, RuntimeClock.UtcNow) ||
			    accused.Gameworld.Rooms.Get(witness.RoomId) is not { } room || !court.EnforcementZones.Contains(room.Zone) ||
			    !MudDateTime.TryParse(witness.GameTime, accused.Gameworld, out var when) || when.Calendar is null)
			{
				return false;
			}

			var age = when.Calendar.CurrentDateTime - when;
			if (age < TimeSpan.Zero || age > law.ActivePeriod ||
			    !Applicable(law, accused, victim))
			{
				return false;
			}

			var incident = Incident(witness.RoundKey, court.Id, accusedId);
			if (court.KnownCrimesForIndividual(accused).Concat(court.ResolvedCrimesForIndividual(accused))
			    .Concat(court.StaleCrimes.Where(x => x.CriminalId == accusedId))
			    .Any(x => ManualCrimeEvidence.Incident(x.AdditionalInformation) == incident) ||
			    !CommandExecutionScope.TryContinue())
			{
				return false;
			}

			CommandExecutionScope.MarkCommitted();
			var reason = $"Gaming fraud statement #{witness.Id} from {witness.Reporter}. {witness.Account} {corroboration}".TrimEnd();
			var crime = new MudSharp.RPG.Law.Crime(accused, victim, [], law, null, ManualCrimeEvidence.Capture(null, reason, incident),
				room, when, witness.ObservedAt)
			{
				AccuserId = CharacterInstanceIdentityComparer.IdentityId(officer),
				CriminalIdentityIsKnown = true,
				IsKnownCrime = true,
				CrimeLocation = room
			};
			court.AccuseCrime(crime);
			return true;
		}
	}
}
