#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Economy.Lending;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private const string JusticeCaseKind = "MunicipalJusticeCase";
	private const string JusticeCustodyKind = "MunicipalJusticeCustody";
	private static string JusticeKey(long id) => id.ToString(CultureInfo.InvariantCulture);

	private static Municipality? JusticeOffice(IFuturemud world, long authorityId) =>
		Offices(world).FirstOrDefault(x => x.Justice is { Valid: true } policy && policy.AuthorityId == authorityId);

	internal static bool ControlsJustice(IFuturemud world, ILegalAuthority authority) =>
		JusticeOffice(world, authority.Id) is not null;

	private static MunicipalJusticeCase? JusticeCase(IFuturemud world, Municipality office, long id) =>
		CivilRegistry.For(world).Get<MunicipalJusticeCase>(office.ZoneId, JusticeCaseKind, JusticeKey(id));

	private static void SaveJusticeCase(IFuturemud world, Municipality office, MunicipalJusticeCase item) =>
		CivilRegistry.For(world).Put(office.ZoneId, JusticeCaseKind, JusticeKey(item.CrimeId), item);

	private static MunicipalJusticeCustody? JusticeCustody(IFuturemud world, Municipality office, long id) =>
		CivilRegistry.For(world).Get<MunicipalJusticeCustody>(office.ZoneId, JusticeCustodyKind, JusticeKey(id));

	private static void SaveJusticeCustody(IFuturemud world, Municipality office, MunicipalJusticeCustody item) =>
		CivilRegistry.For(world).Put(office.ZoneId, JusticeCustodyKind, JusticeKey(item.CharacterId), item);

	private static long JusticeIdentity(ICharacter character) => CharacterInstanceIdentityComparer.IdentityId(character);

	private static ICharacter? JusticeActor(IFuturemud world, long id) =>
		world.Actors.FirstOrDefault(x => JusticeIdentity(x) == id);

	// Authority attaches to the person's identity. Custody follows the particular
	// body that was actually received, even if its owner has another free body.
	internal static ICharacter? RemandedInstance(IEnumerable<ICharacter> active, MunicipalJusticeCustody custody) =>
		active.FirstOrDefault(x => JusticeIdentity(x) == custody.CharacterId &&
			(custody.InstanceId == 0 || CharacterInstanceIdentityComparer.PhysicalInstanceKey(x) == custody.InstanceId));

	private static ICharacter? JusticeDefendant(IFuturemud world, Municipality office, long id)
	{
		if (JusticeCustody(world, office, id) is not { State: "Remand" or "ReleaseDue" } custody)
			return JusticeActor(world, id);
		return RemandedInstance(world.Actors, custody);
	}

	private static MunicipalJusticeCase AppendJustice(MunicipalJusticeCase item, string text) =>
		item with { History = [.. item.History, text] };

	private static long JusticeDaySeconds(IFuturemud world, Municipality office)
	{
		var clock = world.EconomicZones.Get(office.ZoneId)?.FinancialPeriodReferenceClock;
		return clock is null ? 0 : checked((long)clock.SecondsPerMinute * clock.MinutesPerHour * clock.HoursPerDay);
	}

	private static bool JusticeDatePassed(IFuturemud world, Municipality office, string? date) =>
		date is not null && MudDateTime.TryParseStored(date, world, out var due, out _) && Date(world, office) >= due;

	private static string JusticeDateAfter(IFuturemud world, Municipality office, int days) =>
		(Date(world, office) + MudTimeSpan.FromSeconds(checked(JusticeDaySeconds(world, office) * days))).GetDateTimeString();

	private static bool JusticePresent(ICharacter actor, long roomId) =>
		actor.Location?.Id == roomId && actor.State.IsConscious() && actor.Combat is null;

	private static bool JusticeProtected(IFuturemud world, Municipality office, ICrime crime, ICharacter defendant)
	{
		var authority = world.LegalAuthorities.Get(office.Justice!.AuthorityId);
		return authority?.GetLegalClass(defendant) is not { } legalClass ||
		       office.Justice.ProtectedLegalClassIds.Contains(legalClass.Id);
	}


	/// <summary>Interest arising from disclosed ownership is independent of witness status.</summary>
	private static bool JusticeInterested(ICharacter officer, ICrime crime)
	{
		var world = officer.Gameworld;
		if (DocumentaryRegistry.File(crime) is { } file && DocumentaryRegistry.Interested(officer, file))
			return true;
		var id = JusticeIdentity(officer);
		if (crime.ThirdParty is IGameItem { OwnershipReference: { FrameworkItemType: "Character" } owner } &&
		    owner.Id == id) return true;
		if (CourtService.Exhibits(world).Any(x => x.CrimeId == crime.Id &&
		    (x.OwnerId == id && x.OwnerType == "Character" || x.ObjectorId == id ||
		     x.Contents.Any(child => child.OwnerId == id && child.OwnerType == "Character")))) return true;
		return world.Shops.Any(shop =>
			shop.EmployeeRecords.Any(x => x.IsProprietor && x.EmployeeCharacterId == id) &&
			shop.EmployeeRecords.Any(x => x.IsProprietor && (x.EmployeeCharacterId == crime.CriminalId ||
				x.EmployeeCharacterId == crime.VictimId || x.EmployeeCharacterId == crime.AccuserId)));
	}

	private static bool JusticeConflict(ICharacter judge, ICrime crime, MunicipalJusticeCase? item) =>
		JusticeIdentity(judge) == crime.CriminalId || JusticeIdentity(judge) == crime.VictimId ||
		JusticeIdentity(judge) == crime.AccuserId ||
		(item?.Testimony.Any(x => x.WitnessId == JusticeIdentity(judge)) ?? false) ||
		(item?.InvestigatorIds.Contains(JusticeIdentity(judge)) ?? false) ||
		(item?.Recusals.Any(x => x.OfficerId == JusticeIdentity(judge)) ?? false) ||
		crime.WitnessIds.Contains(JusticeIdentity(judge)) || JusticeInterested(judge, crime);

	private static bool JusticeQualified(IFuturemud world, Municipality office, ICharacter judge,
		ICrime crime, ICharacter defendant, bool reserve)
	{
		var policy = office.Justice!;
		if (JusticeConflict(judge, crime, JusticeCase(world, office, crime.Id)) ||
		    CouncilOnLeave(world, office, JusticeIdentity(judge))) return false;
		if (reserve && (!office.StaffIds.TryGetValue("ReserveJudge", out var namedReserve) ||
		    JusticeIdentity(judge) != namedReserve)) return false;
		var protectedCase = JusticeProtected(world, office, crime, defendant);
		var senior = !reserve && Officer(judge, policy.SeniorJudgeAppointmentId);
		// Protected cases can pass to the named relief jurist only when the senior
		// bench has a documented conflict in this particular case.
		var protectedRelief = reserve && policy.ReserveCanHearProtected &&
			office.StaffIds.TryGetValue("ReserveJudge", out var reserveId) && JusticeIdentity(judge) == reserveId &&
			office.StaffIds.TryGetValue("Judge", out var primaryId) &&
			JusticeActor(world, primaryId) is { } primary && Officer(primary, policy.SeniorJudgeAppointmentId) &&
			JusticeConflict(primary, crime, JusticeCase(world, office, crime.Id));
		return MunicipalJusticeRules.CanHearProtected(protectedCase, senior, reserve, protectedRelief) &&
		       (reserve || senior || Officer(judge, policy.JudgeAppointmentId));
	}

	/// <summary>A release order prevents another arrest on the same unchanged charges.</summary>
	internal static bool IsReleasedOnSummons(IFuturemud? world, ICrime crime)
	{
		if (world is null || crime.LegalAuthority is not { } authority ||
		    !CivilRegistry.For(world).HasRecords(CharterKind)) return false;
		var office = JusticeOffice(world, authority.Id);
		return office is not null && JusticeCase(world, office, crime.Id)?.ReleasedOnSummons == true;
	}

	/// <summary>Property orders remain stayed while a verdict or appeal is under review.</summary>
	internal static bool JusticeHold(IFuturemud world, long crimeId)
	{
		if (world.Crimes.Get(crimeId) is { HasBeenFinalised: false } crime &&
		    ControlsJustice(world, crime.LegalAuthority)) return true;
		return Offices(world).Where(x => x.Justice is { Valid: true })
			.Any(x => CivilRegistry.For(world).Get<MunicipalJusticeCase>(x.ZoneId, JusticeCaseKind, JusticeKey(crimeId)) is { } item &&
			          MunicipalJusticeRules.IsHeld(item.State));
	}

	/// <summary>Preserve the identities of the officers who actually investigated this case.</summary>
	internal static void RecordJusticeInvestigators(IFuturemud world, ICrime crime, IEnumerable<ICharacter> officers)
	{
		var office = JusticeOffice(world, crime.LegalAuthority.Id);
		if (office is null || crime.Id <= 0 || crime.HasBeenFinalised || !crime.IsKnownCrime) return;
		var item = JusticeCase(world, office, crime.Id) ?? new MunicipalJusticeCase
		{
			ZoneId = office.ZoneId, CrimeId = crime.Id, CriminalId = crime.CriminalId,
			OpenedAt = Seconds(world, office), OpenedDate = Date(world, office).GetDateTimeString(),
			History = ["Entered on the court docket"]
		};
		var investigators = item.InvestigatorIds.Concat(officers.Select(JusticeIdentity)).Distinct().ToArray();
		if (investigators.Length == item.InvestigatorIds.Length) return;
		item = AppendJustice(item with { InvestigatorIds = investigators }, "Investigating officers recorded");
		if (item.ClaimantId is { } claimant && investigators.Contains(claimant))
			item = AppendJustice(item with { State = "Open", ClaimantId = null, ClaimUntil = 0, Reasons = null },
				"Claim released because the judge investigated");
		if (item.State == "Provisional" && item.JudgeId is { } judge && investigators.Contains(judge))
			item = AppendJustice(item with { State = "Appealed", AppealReason = "The judge investigated the case.",
				ReviewDate = JusticeDateAfter(world, office, office.Justice!.AppealDays),
				ReviewNpcAfter = checked(Seconds(world, office) + office.Justice.ClaimSeconds)
			}, "Finding referred for independent review");
		SaveJusticeCase(world, office, item);
	}

	private static bool JusticeIsInCustody(Municipality office, ICharacter target, ILegalAuthority authority) =>
		target.AffectedBy<AwaitingSentencing>(authority) &&
		(office.Justice!.RemandRoomIds.Contains(target.Location?.Id ?? 0) ||
		 target.Location?.Id == office.Justice.CourtRoomId);

	private static bool JusticeEscort(IFuturemud world, Municipality office, ICharacter target, ILegalAuthority authority)
	{
		var policy = office.Justice!;
		if (target.AffectedBy<OnBail>(authority)) return false;
		if (JusticePresent(target, policy.CourtRoomId)) return true;
		if (!JusticeIsInCustody(office, target, authority) || target.Combat is not null ||
		    !target.State.IsConscious() || AtPost(world, office, "Escort") is not { } escort ||
		    !JusticePresent(escort, policy.CourtRoomId)) return false;
		var court = world.Rooms.Get(policy.CourtRoomId);
		if (court is null || target.Location is null) return false;
		CommandExecutionScope.MarkCommitted();
		target.OutputHandler.Send("The court escort calls you to answer the charges.");
		target.Movement?.CancelForMoverOnly(target);
		target.RemoveAllEffects(x => x.IsEffectType<IActionEffect>());
		target.Location.Leave(target);
		target.RoomLayer = RoomLayer.GroundLevel;
		court.Enter(target);
		target.Body.Look(true);
		return true;
	}

	// A summons asks an NPC to walk to court by an available route. Players retain
	// control of their movements, and existing duties and custody are never overridden.
	private static void RequestJusticeAppearance(IFuturemud world, Municipality office, ICharacter target)
	{
		var policy = office.Justice!;
		if (target is not INPC || target.Location is null || target.Location.Id == policy.CourtRoomId ||
		    office.RetainerIds.Contains(JusticeIdentity(target)) || !target.State.IsAble() ||
		    target.Combat is not null || target.AffectedBy<FollowingPath>() ||
		    target.AffectedBy<AwaitingSentencing>() || target.AffectedBy<InCustodyOfEnforcer>() ||
		    target.AffectedBy<ServingCustodialSentence>() || target.AffectedBy<OnTrial>() ||
		    target.AffectedBy<OnBail>() || world.Rooms.Get(policy.CourtRoomId) is not { } court) return;
		var path = target.PathBetween(court, 50, PathSearch.PathIncludeUnlockableDoors(target)).ToList();
		if (path.Count == 0) return;
		var follow = FollowingPath.CreateFullFriendlyPath(target, path, closeDoorsBehind: true);
		target.AddEffect(follow);
		if (target.CouldMove(false, null!).Success) follow.FollowPathAction();
	}

	private static bool JusticeCanRepresent(IFuturemud world, Municipality office, ICharacter actor,
		ICrime crime, MunicipalJusticeCase item)
	{
		var policy = office.Justice!;
		if (actor is INPC || !JusticePresent(actor, policy.CourtRoomId) || JusticeConflict(actor, crime, item) ||
		    Officer(actor, policy.JudgeAppointmentId) || Officer(actor, policy.SeniorJudgeAppointmentId) ||
		    policy.RegentAppointmentId > 0 && Officer(actor, policy.RegentAppointmentId)) return false;
		var enforcement = crime.LegalAuthority.GetEnforcementAuthority(actor);
		if (enforcement is not null && (enforcement.CanConvict || enforcement.CanAccuse ||
		                               enforcement.ArrestableClasses.Any())) return false;
		return ActivityDays(world, office, JusticeIdentity(actor), "court-practice") >= policy.AdvocatePracticeDays ||
		       policy.AdvocateQualificationProgId > 0 &&
		       world.FutureProgs.Get(policy.AdvocateQualificationProgId)?.Execute<bool?>(actor) == true;
	}

	private static ICharacter? JusticeRepresentative(IFuturemud world, Municipality office, ICrime crime,
		MunicipalJusticeCase item, bool defence)
	{
		var id = defence ? item.DefenceRepresentativeId : item.PresentationRepresentativeId;
		var representative = id is { } value ? JusticeActor(world, value) : null;
		return representative is not null && JusticeCanRepresent(world, office, representative, crime, item)
			? representative : null;
	}

	private static bool JusticeSupport(IFuturemud world, Municipality office, ICrime crime, ICharacter defendant,
		MunicipalJusticeCase item, ICharacter judge, out ICharacter? presenter, out ICharacter? advocate)
	{
		if (JusticeProtected(world, office, crime, defendant))
		{
			// The senior bench presents protected cases with an independent advocate.
			presenter = judge;
			advocate = JusticeRepresentative(world, office, crime, item, true) ?? AtPost(world, office, "Advocate");
			var court = office.Justice!.CourtRoomId;
			if (advocate is null || !JusticePresent(advocate, court) ||
			    JusticeConflict(advocate, crime, item) || JusticeIdentity(advocate) == JusticeIdentity(judge))
				advocate = AtPost(world, office, "ReserveAdvocate");
			return advocate is not null && JusticePresent(advocate, court) &&
			       JusticeIdentity(advocate) != JusticeIdentity(judge) &&
			       JusticeIdentity(advocate) != JusticeIdentity(defendant) && !JusticeConflict(advocate, crime, item);
		}
		var courtRoom = office.Justice!.CourtRoomId;
		presenter = JusticeRepresentative(world, office, crime, item, false) ?? AtPost(world, office, "Presenter");
		advocate = JusticeRepresentative(world, office, crime, item, true) ?? AtPost(world, office, "Advocate");
		var judgeId = JusticeIdentity(judge);
		if (advocate is null || !JusticePresent(advocate, courtRoom) || JusticeConflict(advocate, crime, item) ||
		    JusticeIdentity(advocate) == judgeId || JusticeIdentity(advocate) == JusticeIdentityOrZero(presenter))
			advocate = AtPost(world, office, "ReserveAdvocate");
		return presenter is not null && advocate is not null && JusticePresent(presenter, courtRoom) &&
		       JusticePresent(advocate, courtRoom) && judgeId != JusticeIdentity(presenter) &&
		       judgeId != JusticeIdentity(advocate) && JusticeIdentity(presenter) != JusticeIdentity(advocate) &&
		       JusticeIdentity(presenter) != JusticeIdentity(defendant) && JusticeIdentity(advocate) != JusticeIdentity(defendant) &&
		       !JusticeConflict(presenter, crime, item) && !JusticeConflict(advocate, crime, item);
	}

	private static bool JusticeNeedsSignorial(MunicipalJusticePolicy policy, ICrime crime) =>
		policy.SignorialReviewLawIds.Contains(crime.Law.Id);

	private static bool JusticeObjectiveEvent(ICrime crime) =>
		crime.CrimeLocation is not null &&
		((crime.ThirdPartyId is not null &&
		  string.Equals(crime.AdditionalInformation, "shoplifting", StringComparison.OrdinalIgnoreCase)) ||
		 crime.AdditionalInformation?.StartsWith("automatic=restaurant-skip-bill;", StringComparison.OrdinalIgnoreCase) == true ||
		 crime.AdditionalInformation?.StartsWith("automatic=private-property-entry;", StringComparison.OrdinalIgnoreCase) == true);

	private static bool JusticeIndependentEvidence(ICrime crime, MunicipalJusticeCase item) =>
		DocumentaryRegistry.Supported(crime) ||
		item.Testimony.Any(x => x.Supports && x.WitnessId != crime.CriminalId) ||
		crime.WitnessMemories.Any(x => x.ReportDelivered &&
			(x.Kind == CrimeWitnessSourceKind.Character && x.SourceId != crime.CriminalId && x.IdentityKnown && x.Reliability >= 0.8 ||
			 x.Kind == CrimeWitnessSourceKind.Virtual && x.IdentityKnown && x.Reliability >= 0.8));

	private static bool JusticeCanStage(IFuturemud world, Municipality office, ICrime crime, ICharacter defendant,
		MunicipalJusticeCase item, ICharacter judge, bool reserve, bool guilty)
	{
		if (crime.HasBeenFinalised || item.State != "Claimed" && item.State != "Open" ||
		    DocumentaryRegistry.ManualOnly(crime) && !DocumentaryRegistry.HumanJudge(judge) ||
		    !JusticeQualified(world, office, judge, crime, defendant, reserve) ||
		    !JusticePresent(judge, office.Justice!.CourtRoomId) ||
		    !JusticePresent(defendant, office.Justice.CourtRoomId) ||
		    defendant.AffectedBy<OnBail>(crime.LegalAuthority) ||
		    !JusticeSupport(world, office, crime, defendant, item, judge, out _, out _)) return false;
		if (guilty && (JusticeNeedsSignorial(office.Justice, crime) && item.SignorialReviewerId is null ||
		               (item.Answer != "admit" || DocumentaryRegistry.ManualOnly(crime)) &&
		               !JusticeIndependentEvidence(crime, item))) return false;
		return true;
	}

	private static MunicipalJusticeSentence StoreJusticeSentence(PunishmentResult result) => new()
	{
		Fine = result.Fine,
		Custody = result.CustodialSentence.GetRoundTripParseText,
		Bond = result.GoodBehaviourBondLength.GetRoundTripParseText,
		Hooks = result.OnPunishProgIds.ToArray(),
		Overrides = (int)result.BelowMinimumOverride
	};

	private static PunishmentResult RestoreJusticeSentence(MunicipalJusticeSentence value) => new()
	{
		Fine = value.Fine,
		CustodialSentence = MudTimeSpan.Parse(value.Custody),
		GoodBehaviourBondLength = MudTimeSpan.Parse(value.Bond),
		OnPunishProgIds = value.Hooks.ToList(),
		BelowMinimumOverride = (PunishmentKind)value.Overrides
	};

	private static void StageJustice(IFuturemud world, Municipality office, ICrime crime, MunicipalJusticeCase item,
		ICharacter judge, bool guilty, PunishmentResult? sentence, ICharacter presenter, ICharacter advocate)
	{
		var staged = AppendJustice(item with
		{
			State = "Provisional", JudgeId = JusticeIdentity(judge), Guilty = guilty,
			Sentence = sentence is null ? null : StoreJusticeSentence(sentence),
			PresenterId = JusticeIdentity(presenter), AdvocateId = JusticeIdentity(advocate),
			VerdictDate = JusticeDateAfter(world, office, office.Justice!.AppealDays),
			ClaimantId = null, ClaimUntil = 0
		}, $"Provisional {(guilty ? "guilty" : "not guilty")} finding by #{JusticeIdentity(judge)}");
		SaveJusticeCase(world, office, staged);
		// Public proceedings announce the roles and outcome without disclosing statements.
		if (presenter is INPC)
			presenter.OutputHandler.Handle(new EmoteOutput(new Emote("@ present|presents the charge to the bench.", presenter)));
		if (advocate is INPC)
			advocate.OutputHandler.Handle(new EmoteOutput(new Emote("@ speak|speaks for the defence.", advocate)));
		judge.OutputHandler.Handle(new EmoteOutput(new Emote(
			"@ record|records a provisional finding in the court docket.", judge)));
		if (judge is not INPC) Credit(judge, office, "judgment");
		if (presenter is not INPC && JusticeIdentity(presenter) != JusticeIdentity(judge))
			Credit(presenter, office, "court-practice");
		if (advocate is not INPC) Credit(advocate, office, "court-practice");
	}
}
