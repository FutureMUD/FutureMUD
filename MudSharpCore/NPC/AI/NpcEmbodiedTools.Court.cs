#nullable enable

using MudSharp.Accounts;
using MudSharp.Character.Name;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Effects.Concrete;
using MudSharp.FutureProg;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private sealed record CourtTarget(ILegalAuthority Authority, ICharacter Defendant, OnTrial? Trial,
		ICrime? Charge, TrialPhase Phase, DateTime LastAction);
	private readonly Dictionary<string, CourtTarget> _courtTargets = new(StringComparer.Ordinal);
	private readonly List<object> _courtView = [];
	private bool _atBench;
	internal bool HasHearing { get; private set; }
	internal bool HasStockCounsel { get; private set; }

	internal static void DescribeLocalCourt(StringBuilder sb, ICharacter viewer, INPC npc, AIControlledAI ai)
	{
		if (!ai.EmbodiedEnabled || npc.Location is null) return;
		var bench = ai.EmbodiedTools.Contains("court_docket") || ai.EmbodiedTools.Contains("court_case");
		if (!bench && !ai.EmbodiedTools.Contains("advocate_case")) return;
		sb.AppendLine(NpcAgentRuntime.InspectWithoutScripts(viewer, () =>
		{
			var report = new StringBuilder();
			DescribeBench(report, viewer, npc, bench);
			return report.ToString().TrimEnd();
		}));
	}

	private static void DescribeBench(StringBuilder sb, ICharacter viewer, INPC npc, bool bench)
	{
		var courts = npc.Gameworld.LegalAuthorities.Where(x => x.CourtLocation == npc.Location).ToList();
		if (courts.Count == 0)
		{
			sb.AppendLine("    Court tools require a courtroom. This room is not one.".ColourError());
			return;
		}

		foreach (var court in courts)
		{
			var authority = false;
			string status;
			if (!bench) status = "counsel must have a seat in a manual hearing";
			else if (!FutureProgInspection.TryRead(() => court.GetEnforcementAuthority(npc)?.CanConvict == true, out authority, out var script))
				status = NpcAgentRuntime.DeferredNotice(viewer, "Judicial authority", script);
			else status = authority ? "has judicial authority".ColourValue() :
				"no native conviction authority here. Check the NPC's rank and legal filters.".ColourError();
			sb.AppendLine($"    {court.Name.ColourName()}: {status}".Wrap(viewer.InnerLineFormatLength));
			var hearing = court.CourtLocation.CharactersInImmediateVicinity(npc)
				.Where(x => viewer.CanSee(x) && npc.CanSee(x))
				.SelectMany(x => x.EffectsOfType<OnTrial>(h => h.LegalAuthority == court && h.ManualTrial))
				.FirstOrDefault(h => h.PresidingInstance == npc.InstanceId || SeatedSide(npc, h) is not null);
			if (hearing is null) continue;

			var pending = hearing.Crimes.Count(x => !x.HasBeenFinalised);
			sb.AppendLine($"    Manual hearing: {hearing.Phase.DescribeEnum(true).ColourValue()}, {pending.ToStringN0Colour(viewer)} outstanding. See {"trial".ColourCommand()}.");
			if (WaitReason(hearing) is { Length: > 0 } waiting) sb.AppendLine($"    {waiting}");
			if (hearing.PresidingInstance != npc.InstanceId) continue;
			if (authority && !CrimeModule.CanManuallyJudge(npc, hearing.CharacterOwner, court, out var refusal))
				sb.AppendLine($"    {refusal}".ColourError());
			sb.AppendLine("    During an outage, pause this NPC. A qualified judge can finish the hearing in person.".Wrap(viewer.InnerLineFormatLength));
		}
	}

	private bool AtBench(ILegalAuthority court) => !_routine && _npc is INPC && _npc.PermissionLevel == PermissionLevel.NPC &&
		court.CourtLocation is not null && _npc.Location == court.CourtLocation && CanControlHere() &&
		_npc.Combat is null && EligibleFor("Judicial authority", () => court.GetEnforcementAuthority(_npc)?.CanConvict == true);

	private bool InScope(ICharacter defendant, ILegalAuthority court) =>
		defendant.IsPrimaryInstance && defendant.Identity != _npc.Identity && defendant.Location is { } room &&
		_ai.AllowedRoomIds.Contains(room.Id) && !defendant.State.IsDead() && !defendant.State.IsInStatis() &&
		EligibleFor("Hearing eligibility", () => CrimeModule.CanManuallyJudge(_npc, defendant, court, out _) && !defendant.IdentityIsObscuredTo(_npc));

	private void ObserveCourt()
	{
		if (_routine || !HasGroup("court")) return;
		foreach (var court in _npc.Gameworld.LegalAuthorities.Where(AtBench))
		{
			_atBench = true;
			var trial = court.CourtLocation.Characters.SelectMany(x => x.EffectsOfType<OnTrial>(hearing => hearing.LegalAuthority == court)).FirstOrDefault();
			if (trial is not null)
			{
				if (!Grants("court_case") || !OwnHearing(trial, court)) continue;
				HasHearing = true;
				var hearing = new CourtTarget(court, trial.CharacterOwner, trial, null, trial.Phase, trial.LastTrialAction);
				var prosecutor = CounselDelivery(trial, trial.Prosecutor, true);
				var defender = CounselDelivery(trial, trial.Defender, false);
				HasStockCounsel |= prosecutor.Automatic || defender.Automatic;
				var charges = trial.Crimes.Where(x => !x.HasBeenFinalised && x.IsKnownCrime)
					.OrderBy(x => trial.Phase == TrialPhase.Verdict && trial.HasGuiltyFinding(x)).Take(12)
					.Select(x =>
					{
						var advocacy = Advocacy(trial, x);
						return new
						{
							handle = CourtHandle(hearing with { Charge = x }), number = trial.ChargeNumber(x), charge = x.Name,
							plea = trial.HasPleaBeenEntered(x) ? (trial.Pleas[x] ? "guilty" : "not guilty") : "no plea recorded",
							prosecution = advocacy.Prosecution, defence = advocacy.Defence, advocacy_balance = advocacy.Balance,
							prosecution_submission = trial.Submission(x, false), defence_submission = trial.Submission(x, true),
							allegation_at_verdict = trial.Phase == TrialPhase.Verdict ? FiledCharge(x, _npc) : null,
							statutory_penalty = trial.Phase == TrialPhase.Sentencing ? x.Law.PunishmentStrategy.Describe(_npc).RawText() : null,
							finding = trial.HasGuiltyFinding(x) ? "guilty, awaiting sentence" : "open"
						};
					}).ToArray();
				_courtView.Add(new { hearing = CourtHandle(hearing), jurisdiction = court.Name, defendant = trial.CharacterOwner.HowSeen(_npc, colour: false),
					stage = trial.Phase.DescribeEnum(true), plea_before_the_court = PleaBeforeCourt(trial), prosecutor = trial.Prosecutor?.HowSeen(_npc, colour: false),
					defender = trial.Defender?.HowSeen(_npc, colour: false),
					counsel_delivery = new { prosecution = prosecutor.Description, defence = defender.Description },
					charges, waiting = WaitReason(trial) });
				continue;
			}
			if (!Grants("court_docket")) continue;
			// A judge receives only filings for the local jurisdiction and its permitted legal classes.
			// Read details only after filtering the person, custody and allowed rooms.
			var cases = _ai.AllowedRoomIds.Select(id => id == court.CourtLocation.Id ? court.CourtLocation : _npc.Gameworld.Rooms.Get(id))
				.OfType<IRoom>().SelectMany(room => room.Characters)
				.Where(d => (d.AffectedBy<AwaitingSentencing>(court) || d.AffectedBy<OnBail>(court)) && InScope(d, court))
				.Select(d => new { defendant = d, charges = court.KnownCrimesForIndividual(d)
					.Where(x => x.IsKnownCrime && !x.HasBeenFinalised).Select(x => x.Name).Take(8).ToArray() })
				.Where(entry => entry.charges.Length > 0)
				.OrderByDescending(x => CanSummon(x.defendant, court)).ThenBy(x => x.defendant.Id).Take(12)
				.Select(x => new { handle = CourtHandle(new(court, x.defendant, null, null, default, default)),
					defendant = x.defendant.PersonalName.GetName(NameStyle.FullName), summonable = CanSummon(x.defendant, court), x.charges }).ToArray();
			_courtView.Add(new { jurisdiction = court.Name, cases });
		}
	}

	internal static string? PleaBeforeCourt(OnTrial trial) => trial.Phase == TrialPhase.Plea && trial.CurrentPleaCrime is { } current
		? $"Charge {trial.ChargeNumber(current)}: {current.Name}" : null;

	internal static string FiledCharge(ICrime charge, ICharacter judge)
	{
		var filing = new StringBuilder($"Filed charge: {Bound(charge.Name)}. ");
		filing.Append(charge.CriminalIdentityIsKnown
			? "The report accuses the defendant of committing this offence and identifies them as the offender."
			: "The record does not establish the offender's identity.");
		void Add(string label, string? value)
		{
			if (!string.IsNullOrWhiteSpace(value)) filing.Append($" {label}: {Bound(value)}.");
		}
		var offence = charge.Law.CrimeType.DescribeEnum(true);
		if (!offence.EqualTo(charge.Name)) Add("Offence", offence);
		string? FiledName(long id, ICharacter? person) => person?.PersonalName.GetName(NameStyle.FullName) ??
			judge.Gameworld.CharacterArchives?.Find(id)?.DisplayName;
		if (charge.AccuserId is { } accuser)
			Add("Reporting party", FiledName(accuser, judge.Gameworld.TryGetCharacter(accuser, true)));
		if (charge.VictimId is { } victim)
			Add("Recorded victim", FiledName(victim, charge.Victim));
		Add("Related person or object", charge.ThirdParty?.HowSeen(judge, colour: false, flags: PerceiveIgnoreFlags.IgnoreCanSee));
		Add("Place", RoomProgMarkup.ReportTitle(charge.CrimeLocation, null));
		return filing.ToString();
	}

	private static bool LeadsProsecutionPatrol(ICharacter ch, ILegalAuthority court) =>
		ch.CombinedEffectsOfType<PatrolMemberEffect>().Any(x => x.Patrol?.LegalAuthority == court &&
			x.Patrol.PatrolLeader == ch && x.Patrol.PatrolStrategy.Name == "Prosecutor");

	internal static string CaseFile(OnTrial trial, ICrime charge, ICharacter reader, bool includeAssessment)
	{
		var file = new StringBuilder(FiledCharge(charge, reader));
		if (trial.Submission(charge, false) is { } prosecution) file.Append($" Prosecution submission: “{prosecution}”");
		if (trial.Submission(charge, true) is { } defence) file.Append($" Defence submission: “{defence}”");
		if (includeAssessment)
		{
			var advocacy = Advocacy(trial, charge);
			file.Append($" Your assessment of the prosecution argument: {advocacy.Prosecution} Your assessment of the defence argument: {advocacy.Defence} {advocacy.Balance}");
		}
		if (!string.IsNullOrWhiteSpace(charge.AdditionalInformation))
			file.Append($" {AutomaticCrimeContext.DescribeForCrimeInfo(charge.AdditionalInformation, reader, null, false).RawText()}");
		file.Append($" Penalty under this law: {charge.Law.PunishmentStrategy.Describe(reader).RawText()}.");
		return file.ToString(0, Math.Min(NpcEmbodiedProtocol.ResultLimit, file.Length));
	}

	private (bool Automatic, string Description) CounselDelivery(OnTrial trial, ICharacter? advocate, bool prosecution)
	{
		if (advocate is null) return (false, "No advocate seated.");
		if (!Present(advocate, trial)) return (false, "Advocate unavailable.");
		if (advocate is not INPC npc || advocate.CharacterController is not null and not NPCController ||
		    advocate.AffectedBy<IPossessedBodyEffect>() || advocate.AffectedBy<ILiveBodyPossessionEffect>())
			return (false, "Participant can present an argument and may speak in court.");
		if (npc.AffectedBy<IPauseAIEffect>() || npc.EffectsOfType<PerformanceClaimEffect>().Any())
			return (false, "Advocate unavailable.");
		var automatic = (prosecution && LeadsProsecutionPatrol(npc, trial.LegalAuthority)) ||
			(npc.AIs.OfType<LawyerAI>().Any() && npc.EffectsOfType<Lawyering>().Any(x =>
				x.LegalAuthority == trial.LegalAuthority && (x.EngagedByCharacter is null || x.EngagedByCharacter == trial.CharacterOwner)));
		var canReply = _ai.AttendPeerSpeech && npc.AIs.OfType<AIControlledAI>().Any(ai => ai.AttendPeerSpeech &&
			ai.AttendDirectSpeech && ai.SpeakEnabled && (!ai.ThinkingEnabled || ai.Thinking.Route("direct") != "off") &&
			NpcAgentRuntime.MayUseEmbodiedTool(npc, ai, "speak", false));
		if (AdvocateController(npc, trial) is not null)
			return (false, canReply ? "Presents a public submission and can also reply in conversation."
				: "Presents a public submission for each charge. No separate reply expected.");
		if (automatic)
			return (true, canReply ? "Automatic arguments; this advocate can also respond in conversation."
				: "Automatic arguments only. No separate spoken response or closing address.");
		return (false, canReply ? "Advocate may respond in conversation." : "No automatic advocacy or known capacity to reply.");
	}

	internal sealed record ChargeAdvocacy(string Prosecution, string Defence, string Balance);

	private static ChargeAdvocacy Advocacy(OnTrial trial, ICrime crime) => DescribeAdvocacy(
		trial.GetResultProsecution(crime)[crime.ProsecutionDifficulty], trial.GetResultDefense(crime)[crime.DefenseDifficulty]);

	internal static ChargeAdvocacy DescribeAdvocacy(CheckOutcome prosecution, CheckOutcome defence)
	{
		var balance = "Comparison pending.";
		if (prosecution.Outcome != Outcome.NotTested && defence.Outcome != Outcome.NotTested)
		{
			var comparison = new OpposedOutcome(prosecution.Outcome, defence.Outcome);
			if (prosecution.IsAbjectFailure != defence.IsAbjectFailure)
				balance = prosecution.IsAbjectFailure ? "The defence made the more persuasive submission." : "The prosecution made the more persuasive submission.";
			else if (comparison.Outcome == OpposedOutcomeDirection.Stalemate)
				balance = "The submissions were equally persuasive.";
			else
			{
				var side = comparison.Outcome == OpposedOutcomeDirection.Proponent ? "prosecution" : "defence";
				balance = $"The {side} had the advantage in advocacy ({comparison.Degree.Describe().ToLowerInvariant()}).";
			}
		}
		return new(OnTrial.DescribeArgument(prosecution).RawText(), OnTrial.DescribeArgument(defence).RawText(), balance);
	}

	private bool OwnHearing(OnTrial trial, ILegalAuthority court) =>
		trial.ManualTrial && trial.PresidingInstance == _npc.InstanceId && trial.LegalAuthority == court &&
		!trial.Crimes.Any(DocumentaryRegistry.ManualOnly) &&
		InScope(trial.CharacterOwner, court) && trial.CharacterOwner.ColocatedWith(_npc) && _npc.CanSee(trial.CharacterOwner);

	private string CourtHandle(CourtTarget target)
	{
		var handle = $"{_scope}-c{_courtTargets.Count + 1}";
		_courtTargets[handle] = target;
		return handle;
	}

	private bool CanSummon(ICharacter defendant, ILegalAuthority court) =>
		!defendant.AffectedBy<OnTrial>() && !defendant.AffectedBy<OnBail>(court) &&
		!court.KnownCrimesForIndividual(defendant).Any(DocumentaryRegistry.ManualOnly) &&
		defendant.AffectedBy<AwaitingSentencing>(court) && (defendant.ColocatedWith(_npc) || court.IsInRemandRoom(defendant));

	private static string WaitReason(OnTrial trial) => trial.Phase switch
	{
		TrialPhase.Plea when trial.CurrentPleaCrime is not null && RuntimeClock.UtcNow < trial.LastTrialAction.AddSeconds(30)
			=> "The defendant has the floor to enter a plea.",
		TrialPhase.Case when !NeedsCounsel(trial) && !trial.CasesFinishedArguing() => "An argument is still pending. Each side has the floor for its outstanding charges.",
		TrialPhase.ClosingArguments when RuntimeClock.UtcNow < trial.LastTrialAction.AddSeconds(20) => "The floor remains open for optional closing remarks. No reply is required.",
		TrialPhase.Verdict when trial.Crimes.Any(c => !c.HasBeenFinalised && !trial.HasGuiltyFinding(c)) => "A finding is due on each open charge.",
		_ => ""
	};

	private IEnumerable<string> CourtChoices(string tool) => _courtTargets.Where(pair =>
	{
		var c = pair.Value;
		return tool switch
		{
			"court_summon" => c.Trial is null && CanSummon(c.Defendant, c.Authority),
			"court_case" => c.Charge is not null,
			"court_advance" => c.Trial is not null && c.Charge is null && c.Phase != TrialPhase.Sentencing && WaitReason(c.Trial).Length == 0,
			"court_rule" => c.Phase == TrialPhase.Verdict && c.Charge is not null && !c.Trial!.HasGuiltyFinding(c.Charge),
			"court_sentence" => c.Phase == TrialPhase.Sentencing && c.Charge is not null && c.Trial!.HasGuiltyFinding(c.Charge),
			_ => false
		};
	}).Select(x => x.Key);

	// Stage only the participants and charge touched by this ruling in the same commit as
	// the judge's receipt. Subsequent turns reconstruct the hearing from native effects.
	internal Action? StageCourtChanges { get; private set; }

	private NpcToolOutcome CourtAction(string tool, string target, string argument, string reason)
	{
		StageCourtChanges = null;
		_courtTargets.TryGetValue(target, out var before);
		var formerDefender = before?.Trial?.Defender;
		var formerProsecutor = before?.Trial?.Prosecutor;
		var outcome = ExecuteCourtAction(tool, target, argument, reason);
		if (!outcome.Succeeded || before is null || tool == "court_case") return outcome;
		StageCourtChanges = () =>
		{
			foreach (var person in new[] { before.Defendant, formerProsecutor, formerDefender,
				         before.Trial?.Prosecutor, before.Trial?.Defender }.OfType<MudSharp.Character.Character>().Distinct())
				person.StageCourtPresence();
			if (before.Charge?.HasBeenFinalised == true)
			{
				before.Charge.Save();
				if (before.Charge.FineRecorded > 0 && before.Authority is LegalAuthority authority)
					authority.StageFineBalance(FMDB.Context, before.Charge.CriminalId);
			}
		};
		return outcome;
	}

	private NpcToolOutcome ExecuteCourtAction(string tool, string target, string argument, string reason)
	{
		if (!NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, tool, false) || !CommandExecutionAuthority.IsCurrent(_npc, false))
			return NpcToolOutcome.Refused("You cannot act as judge here.");
		if (tool == "court_docket")
		{
			var courts = _npc.Gameworld.LegalAuthorities.Where(AtBench).ToList();
			if (courts.Count == 0) return NpcToolOutcome.Refused("You no longer sit in an authorised court.");
			var entries = new List<string>();
			foreach (var court in courts)
			{
				var hearing = court.CourtLocation.Characters.SelectMany(x => x.EffectsOfType<OnTrial>(t => t.LegalAuthority == court)).FirstOrDefault();
				if (hearing is not null)
				{
					entries.Add(OwnHearing(hearing, court) ? $"{court.Name}: your hearing is at {hearing.Phase.DescribeEnum(true)}." : $"{court.Name}: court is occupied.");
					continue;
				}
				var eligible = _courtTargets.Values.Count(c => c.Authority == court && c.Trial is null && InScope(c.Defendant, court) && CanSummon(c.Defendant, court));
				entries.Add($"{court.Name}: {eligible} callable docket entries on this page.");
			}
			return NpcToolOutcome.Success(string.Join(" ", entries));
		}
		if (!_courtTargets.TryGetValue(target, out var c) || !CourtChoices(tool).Contains(target) || !AtBench(c.Authority) ||
		    !InScope(c.Defendant, c.Authority) || !CommandExecutionAuthority.IsCurrent(c.Defendant, false))
			return NpcToolOutcome.Refused("That case is outside your present authority or has changed.");
		if (tool == "court_summon")
		{
			if (!Grants("court_docket") || !CanSummon(c.Defendant, c.Authority)) return NpcToolOutcome.Refused("The prisoner is unavailable.");
			return CrimeModule.TrySummonManualTrial(_npc, c.Defendant, c.Authority, _npc.InstanceId, out var refusal)
				? NpcToolOutcome.Success("Called the case and brought the defendant before the court.") : NpcToolOutcome.Refused(refusal.RawText());
		}
		var trial = c.Trial!;
		if (!Grants("court_case") || !c.Defendant.EffectsOfType<OnTrial>(hearing => hearing.LegalAuthority == c.Authority).Any(x => ReferenceEquals(x, trial)) ||
		    !OwnHearing(trial, c.Authority) || trial.Phase != c.Phase || trial.LastTrialAction != c.LastAction)
			return NpcToolOutcome.Refused("The hearing has changed since you observed it.");
		if (tool == "court_advance") return AdvanceHearing(trial);
		var charge = c.Charge!;
		if (charge.HasBeenFinalised || !charge.IsKnownCrime || charge.CriminalId != c.Defendant.Id ||
		    charge.LegalAuthority != c.Authority || !c.Authority.KnownCrimesForIndividual(c.Defendant).Contains(charge))
			return NpcToolOutcome.Refused("The charge is no longer before you.");
		if (tool == "court_case") return NpcToolOutcome.Success(CaseFile(trial, charge, _npc, includeAssessment: true));
		if (tool == "court_rule")
		{
			reason = reason.RawText().Trim();
			if (reason.Length is < 1 or > 1200 || reason.Any(char.IsControl) || argument is not ("guilty" or "acquit"))
				return NpcToolOutcome.Refused("Give a brief single-line reason for a valid finding.");
			_npc.OutputHandler.Handle(new EmoteOutput(new Emote("@ give|gives the court the grounds for the finding: $1", _npc,
				_npc, new DummyPerceivable(_ => reason))));
			if (argument == "guilty")
			{
				trial.RecordGuiltyFinding(charge);
				Announce($"find|finds the defendant guilty of charge {trial.ChargeNumber(charge)}.");
			}
			else CrimeModule.RecordAcquittal(_npc, c.Defendant, c.Authority, charge);
			return NpcToolOutcome.Success($"Recorded {argument} on charge {trial.ChargeNumber(charge)}.");
		}
		var severity = argument switch { "lenient" => 0.0, "standard" => 0.5, "severe" => 1.0, _ => -1.0 };
		if (tool != "court_sentence" || severity < 0) return NpcToolOutcome.Refused("Unknown sentence.");
		var punishment = charge.Law.PunishmentStrategy.GetResult(c.Defendant, charge, severity);
		CrimeModule.RecordConviction(_npc, c.Defendant, c.Authority, charge, punishment);
		return NpcToolOutcome.Success($"Sentenced on charge {trial.ChargeNumber(charge)} ({charge.Name}): {charge.DescribePunishment(_npc).RawText()}.");
	}

	private void Announce(string action) => _npc.OutputHandler.Handle(new QuickEmote($"@ {action}", _npc, _npc));

	private NpcToolOutcome AdvanceHearing(OnTrial trial)
	{
		var wait = WaitReason(trial);
		if (wait.Length != 0) return NpcToolOutcome.Refused(wait);
		switch (trial.Phase)
		{
			case TrialPhase.Case when NeedsCounsel(trial):
				return SeatCounsel(trial) ? NpcToolOutcome.Success("Replacement counsel seated. The case may continue.") :
					NpcToolOutcome.Refused("Eligible replacement counsel must attend court.");
			case TrialPhase.AwaitingLawyers:
				if (!SeatCounsel(trial)) return NpcToolOutcome.Refused("Both eligible counsel must be present to open this hearing.");
				break;
			case TrialPhase.Charges:
				trial.Phase = TrialPhase.Plea;
				return InvitePlea(trial);
			case TrialPhase.Plea:
				return InvitePlea(trial);
			case TrialPhase.Sentencing:
				return NpcToolOutcome.Refused("A sentence is due for each guilty finding.");
		}
		trial.Phase++;
		trial.LastTrialAction = RuntimeClock.UtcNow;
		Announce($"open|opens the {trial.Phase.DescribeEnum(true).ToLowerInvariant()} stage of the hearing.");
		return NpcToolOutcome.Success($"Opened {trial.Phase.DescribeEnum(true)}.");
	}

	private NpcToolOutcome InvitePlea(OnTrial trial)
	{
		var defendant = trial.CharacterOwner;
		defendant.RemoveAllEffects<ConsideringPlea>(x => x.LegalAuthority == trial.LegalAuthority);
		var charge = trial.NextCrime();
		trial.LastTrialAction = RuntimeClock.UtcNow;
		if (charge is null)
		{
			trial.Phase = TrialPhase.Case;
			Announce("invite|invites both counsel to present their cases.");
			WakeAdvocate(trial.Prosecutor, trial, "The bench gives the prosecution the floor to present its case.");
			WakeAdvocate(trial.Defender, trial, "The bench gives the defence the floor to present its case.");
			return NpcToolOutcome.Success("Both counsel now have the floor.");
		}
		defendant.AddEffect(new ConsideringPlea(defendant, trial.LegalAuthority, charge));
		_npc.OutputHandler.Handle(new EmoteOutput(new Emote($"@ invite|invites $1 to enter a plea on charge {trial.ChargeNumber(charge)}: $2.",
			_npc, _npc, defendant, new DummyPerceivable(_ => charge.Name))));
		defendant.OutputHandler.Send("You may plead guilty or plead innocent. Silence leaves the plea unrecorded.");
		return NpcToolOutcome.Success($"The court has invited the defendant to plead to charge {trial.ChargeNumber(charge)}: {charge.Name}. The defendant has the floor.");
	}

	private static bool Present(ICharacter? lawyer, OnTrial trial) => lawyer is not null && lawyer.State.IsAble() &&
		lawyer.Combat is null && lawyer.ColocatedWith(trial.CharacterOwner);

	private static bool NeedsCounsel(OnTrial trial) => !Present(trial.Prosecutor, trial) || !Present(trial.Defender, trial);

	private bool SeatCounsel(OnTrial trial)
	{
		var d = trial.CharacterOwner;
		var court = trial.LegalAuthority;
		var nearby = d.Location.CharactersInImmediateVicinity(d).Where(x => x != d && x != _npc &&
			x.State.IsAble() && x.Combat is null && x.ColocatedWith(_npc)).ToList();
		var applicants = nearby.OfType<INPC>().Where(x => x.IsPrimaryInstance && !x.AffectedBy<IPauseAIEffect>() &&
			x.AIs.OfType<LawyerAI>().Any(lawyer => lawyer.AvailableForCourtAppointment(x, court))).ToList();
		var hired = d.EffectsOfType<HasLegalCounsel>().FirstOrDefault()?.Lawyer;
		if (trial.Phase == TrialPhase.AwaitingLawyers && hired is not null && !Present(hired, trial)) return false;
		var prosecutor = Present(trial.Prosecutor, trial) ? trial.Prosecutor : nearby.FirstOrDefault(x => x != hired && x != trial.Defender && LeadsProsecutionPatrol(x, court)) ?? applicants.FirstOrDefault(x => x != hired && x != trial.Defender && !x.AffectedBy<PatrolMemberEffect>() &&
			court.GetEnforcementAuthority(x) is { CanAccuse: true } e && e.AccusableClasses.Contains(court.GetLegalClass(d)));
		var defender = Present(trial.Defender, trial) ? trial.Defender : Present(hired, trial) ? hired : applicants.FirstOrDefault(x => x != prosecutor && !x.AffectedBy<PatrolMemberEffect>());
		if (prosecutor is null || defender is null || defender == prosecutor || !nearby.Contains(defender)) return false;
		foreach (var previous in new[] { trial.Prosecutor, trial.Defender }.OfType<ICharacter>().Where(x => x != defender && x != prosecutor))
			previous.RemoveAllEffects<Lawyering>(x => x.LegalAuthority == court && x.EngagedByCharacter == d);
		trial.Prosecutor = prosecutor;
		trial.Defender = defender;
		foreach (var lawyer in new[] { defender, prosecutor })
		{
			if (!LeadsProsecutionPatrol(lawyer, court) && !lawyer.AffectedBy<Lawyering>())
				lawyer.AddEffect(new Lawyering(lawyer, court) { EngagedByCharacter = d });
			WakeAdvocate(lawyer, trial, "You are seated as counsel. Consult the charge file and prepare your submission.");
		}
		return true;
	}
}
