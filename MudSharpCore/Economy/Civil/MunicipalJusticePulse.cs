#nullable enable
using System;
using System.Linq;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;
using MudSharp.NPC;
using MudSharp.RPG.Law;
using MudSharp.Server;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	/// <summary>Called before native custody strips belongings or moves the prisoner.</summary>
	internal static bool BeginJusticeCustody(IFuturemud world, ILegalAuthority authority, ICharacter target)
	{
		var office = JusticeOffice(world, authority.Id);
		if (office is null) return true;
		var charges = authority.KnownCrimesForIndividual(target)
			.Where(x => x.CanSupportRemand() && !IsReleasedOnSummons(world, x)).ToArray();
		if (charges.Length == 0) return false;
		var id = JusticeIdentity(target);
		var previous = JusticeCustody(world, office, id);
		var instance = CharacterInstanceIdentityComparer.PhysicalInstanceKey(target);
		if (previous?.State == "ReleaseDue" ||
		    previous is { State: "Remand", InstanceId: > 0 } && previous.InstanceId != instance) return false;
		var current = previous?.State == "Remand" ? previous with
		{
			CrimeIds = previous.CrimeIds.Concat(charges.Select(x => x.Id)).Where(x => x > 0).Distinct().ToArray()
		} : new MunicipalJusticeCustody
		{
			ZoneId = office.ZoneId, CharacterId = id, InstanceId = instance, StartedAt = Seconds(world, office),
			CrimeIds = charges.Select(x => x.Id).Where(x => x > 0).Distinct().ToArray()
		};
		SaveJusticeCustody(world, office, current);
		return true;
	}

	// Bail transfers custody to the surety immediately. A later surrender has
	// its own review deadline, even if no heartbeat occurred in between.
	internal static void JusticeBailPosted(IFuturemud world, ILegalAuthority authority, ICharacter target)
	{
		var office = JusticeOffice(world, authority.Id);
		if (office is null ||
		    JusticeCustody(world, office, JusticeIdentity(target)) is not { State: "Remand" } custody ||
		    custody.InstanceId != 0 && custody.InstanceId != CharacterInstanceIdentityComparer.PhysicalInstanceKey(target)) return;
		SaveJusticeCustody(world, office, custody with { State = "Released" });
	}

	private static void ReleaseJusticeCustody(IFuturemud world, Municipality office, ILegalAuthority authority,
		MunicipalJusticeCustody custody, ICharacter? target)
	{
		// Persist the release before moving anyone. A restart resumes a ReleaseDue order.
		var charges = authority.KnownCrimes.Where(x => x.CriminalId == custody.CharacterId &&
			x.CanSupportRemand()).ToArray();
		foreach (var crime in charges)
		{
			// An observed body may have been arrested before a name was established.
			// Its release is binding even though it cannot yet be tried.
			var item = OpenJustice(world, office, crime, forRelease: true);
			if (item is null || item.ReleasedOnSummons) continue;
			SaveJusticeCase(world, office, AppendJustice(item with { ReleasedOnSummons = true },
				"Custody deadline reached. Released on summons without a finding."));
		}
		if (custody.State != "ReleaseDue")
		{
			custody = custody with { State = "ReleaseDue" };
			SaveJusticeCustody(world, office, custody);
		}
		if (target is null) return;
		if (target.AffectedBy<ServingCustodialSentence>(authority))
		{
			target.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == authority, true);
			target.RemoveAllEffects<OnTrial>(x => x.LegalAuthority == authority, true);
			if (office.Justice!.RemandRoomIds.Contains(target.Location?.Id ?? 0) ||
			    target.Location?.Id == office.Justice.CourtRoomId)
				authority.SendCharacterToPrison(target);
		}
		else if (target.AffectedBy<AwaitingSentencing>(authority) || target.AffectedBy<OnTrial>(authority) ||
		         office.Justice!.RemandRoomIds.Contains(target.Location?.Id ?? 0))
		{
			target.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == authority, true);
			target.RemoveAllEffects<OnTrial>(x => x.LegalAuthority == authority, true);
			if (office.Justice!.RemandRoomIds.Contains(target.Location?.Id ?? 0) ||
			    target.Location?.Id == office.Justice.CourtRoomId)
				authority.ReleaseCharacterToFreedom(target);
			target.OutputHandler.Send("The court releases you on a summons. Your charges remain on the docket.");
		}
		world.SaveManager.Flush();
		SaveJusticeCustody(world, office, custody with { State = "Released" });
	}

	private static void JusticeReviewCustody(IFuturemud world, Municipality office, ILegalAuthority authority)
	{
		var policy = office.Justice!;
		// Recover remands created before the policy was installed or during a restart.
		foreach (var target in authority.RoomLocations.SelectMany(x => x.Characters).Distinct().ToArray())
		{
			if (!target.AffectedBy<AwaitingSentencing>(authority) ||
			    !policy.RemandRoomIds.Contains(target.Location?.Id ?? 0)) continue;
			var custody = JusticeCustody(world, office, JusticeIdentity(target));
			if (custody is null || custody.State == "Released")
				BeginJusticeCustody(world, authority, target);
		}
		foreach (var custody in CivilRegistry.For(world).All<MunicipalJusticeCustody>(JusticeCustodyKind)
			.Where(x => x.ZoneId == office.ZoneId && x.State is "Remand" or "ReleaseDue").ToArray())
		{
			var target = RemandedInstance(world.Actors, custody);
			if (target is not null && custody.State == "Remand" && target.AffectedBy<OnBail>(authority))
			{
				JusticeBailPosted(world, authority, target);
				continue;
			}
			if (custody.State == "ReleaseDue")
			{
				ReleaseJusticeCustody(world, office, authority, custody, target);
				continue;
			}
			if (target is not null && !target.AffectedBy<AwaitingSentencing>(authority))
			{
				if (policy.RemandRoomIds.Contains(target.Location?.Id ?? 0) ||
				    target.Location?.Id == policy.CourtRoomId && target.AffectedBy<OnTrial>(authority))
					ReleaseJusticeCustody(world, office, authority, custody, target);
				else
				{
					world.SaveManager.Flush();
					SaveJusticeCustody(world, office, custody with { State = "Released" });
				}
				continue;
			}
			if (target is not null && !authority.KnownCrimes.Any(x => x.CriminalId == custody.CharacterId &&
			    x.CanSupportRemand() && !IsReleasedOnSummons(world, x)))
			{
				ReleaseJusticeCustody(world, office, authority, custody, target);
				continue;
			}
			var now = Seconds(world, office);
			if (MunicipalJusticeRules.IsDeadline(now, custody.StartedAt, policy.DischargeSeconds))
			{
				ReleaseJusticeCustody(world, office, authority, custody, target);
				continue;
			}
			if (custody.ReviewedAt is not null ||
			    !MunicipalJusticeRules.IsDeadline(now, custody.StartedAt, policy.ReviewSeconds)) continue;
			var charges = authority.KnownCrimes.Where(x => x.CriminalId == custody.CharacterId &&
				x.CanSupportRemand() && !IsReleasedOnSummons(world, x)).ToArray();
			var reviewer = new[] { AtPost(world, office, "Chief"), AtPost(world, office, "CourtNotary") }
				.FirstOrDefault(x => x is not null && x.State.IsConscious() && x.Combat is null &&
					charges.All(c => !JusticeConflict(x, c, JusticeCase(world, office, c.Id))));
			var advocate = new[] { AtPost(world, office, "Advocate"), AtPost(world, office, "ReserveAdvocate") }
				.FirstOrDefault(x => x is not null && JusticePresent(x, policy.CourtRoomId) &&
					JusticeIdentity(x) != JusticeIdentityOrZero(reviewer) &&
					charges.All(c => !JusticeConflict(x, c, JusticeCase(world, office, c.Id))));
			if (charges.Length == 0 || target is null || reviewer is null || advocate is null)
			{
				// A timely independent review and counsel are required to continue remand.
				ReleaseJusticeCustody(world, office, authority, custody, target);
				continue;
			}
			SaveJusticeCustody(world, office, custody with { ReviewedAt = now,
				ReviewedBy = JusticeIdentity(reviewer), AdvocateId = JusticeIdentity(advocate),
				ReviewGrounds = "The recorded charges permit remand. Independent counsel has been assigned."
			});
			target.OutputHandler.Send("The court has reviewed the grounds for your remand and assigned counsel. You may ask for a hearing.");
		}
	}

	private static long JusticeIdentityOrZero(ICharacter? character) =>
		character is null ? 0 : JusticeIdentity(character);

	private static (ICharacter? Judge, bool Reserve) JusticeDutyJudge(IFuturemud world, Municipality office,
		ICrime crime, ICharacter defendant)
	{
		var policy = office.Justice!;
		var judge = AtPost(world, office, "Judge");
		if (judge is not null && JusticePresent(judge, policy.CourtRoomId) &&
		    office.StaffIds.TryGetValue("Judge", out var namedJudge) && JusticeIdentity(judge) == namedJudge)
		{
			if (!JusticeConflict(judge, crime, JusticeCase(world, office, crime.Id)))
				return JusticeQualified(world, office, judge, crime, defendant, false) ? (judge, false) : (null, false);
		}
		var reserve = AtPost(world, office, "ReserveJudge");
		return reserve is not null && JusticePresent(reserve, policy.CourtRoomId) &&
		       JusticeQualified(world, office, reserve, crime, defendant, true) ? (reserve, true) : (null, false);
	}

	private static bool JusticeHasStrongEvent(IFuturemud world, Municipality office, ICrime crime, MunicipalJusticeCase item) =>
		!DocumentaryRegistry.ManualOnly(crime) &&
		MunicipalJusticeRules.CanDutyConvict(item.Answer == "admit",
			item.Answer == "dispute" || item.Testimony.Any(x => !x.Supports),
			office.Justice!.AutomaticVerdictLawIds.Contains(crime.Law.Id),
			JusticeObjectiveEvent(crime), JusticeIndependentEvidence(crime, item),
			JusticeDatePassed(world, office, item.NoticeDate));

	private static void JusticeReviewFinding(IFuturemud world, Municipality office, ICrime crime,
		MunicipalJusticeCase item, ICharacter defendant)
	{
		if (JusticeDatePassed(world, office, item.ReviewDate))
		{
			SaveJusticeCase(world, office, AppendJustice(item with { State = "ReviewExpired", Guilty = false,
				Sentence = null }, "Review deadline passed. Interim restraints lifted; finding withdrawn."));
			return;
		}
		// A computer cannot determine intent from an account, or reweigh a judge's reasons on appeal.
		if (DocumentaryRegistry.ManualOnly(crime) || Seconds(world, office) < item.ReviewNpcAfter) return;
		var reserve = item.JudgeId == JusticeIdentityOrZero(AtPost(world, office, "ReserveJudge"))
			? AtPost(world, office, "Judge") : AtPost(world, office, "ReserveJudge");
		if (reserve is null || JusticeIdentity(reserve) == item.JudgeId ||
		    JusticeIdentity(reserve) == item.PresenterId || JusticeIdentity(reserve) == item.AdvocateId ||
		    !JusticePresent(reserve, office.Justice!.CourtRoomId) ||
		    !JusticeQualified(world, office, reserve, crime, defendant,
			    JusticeIdentity(reserve) == JusticeIdentityOrZero(AtPost(world, office, "ReserveJudge"))))
		{
			return;
		}
		if (!JusticeSupport(world, office, crime, defendant, item, reserve, out _, out _)) return;
		// The reviewing bench independently checks the recorded event and any contrary evidence.
		var affirm = item.Guilty != true || JusticeHasStrongEvent(world, office, crime, item);
		SaveJusticeCase(world, office, AppendJustice(item with { State = "ReviewReady",
			ReviewerId = JusticeIdentity(reserve), ReliefJudgeId = JusticeIdentity(reserve), ReliefReason = "Appeal",
			Guilty = affirm ? item.Guilty : false,
			Sentence = affirm ? item.Sentence : null,
			Reasons = affirm ? "Independent review confirms the finding." : "Independent review finds the evidence insufficient."
		}, $"Independent judge #{JusticeIdentity(reserve)} reviewed the finding"));
	}

	private static void RecoverJusticeTransfer(IFuturemud world, Municipality office, ICrime crime, MunicipalJusticeCase item)
	{
		if (!item.TransferDue || item.State != "Final") return;
		var target = JusticeDefendant(world, office, item.CriminalId);
		if (target is null) return;
		var authority = crime.LegalAuthority;
		var location = target.Location?.Id ?? 0;
		if (target.AffectedBy<ServingCustodialSentence>(authority))
		{
			if (location == office.Justice!.CourtRoomId || office.Justice.RemandRoomIds.Contains(location))
			{
				target.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == authority, true);
				target.RemoveAllEffects<OnTrial>(x => x.LegalAuthority == authority, true);
				authority.SendCharacterToPrison(target);
			}
			else if (location != (authority.JailLocation ?? authority.PrisonLocation)?.Id) return;
		}
		world.SaveManager.Flush();
		SaveJusticeCase(world, office, AppendJustice(item with { TransferDue = false }, "Sentence transfer reconciled"));
	}

	private static void ApplyJusticeFinding(IFuturemud world, Municipality office, ICrime crime, MunicipalJusticeCase item)
	{
		var defendant = JusticeDefendant(world, office, crime.CriminalId);
		var guilty = item.Guilty == true;
		if (guilty && (defendant is null || !JusticePresent(defendant, office.Justice!.CourtRoomId) &&
			!JusticeIsInCustody(office, defendant, crime.LegalAuthority) ||
			defendant.AffectedBy<OnBail>(crime.LegalAuthority))) return;
		var judge = JusticeActor(world, item.ReviewerId ?? item.JudgeId ?? 0) ??
		            AtPost(world, office, "Judge") ?? AtPost(world, office, "ReserveJudge");
		if (judge is null) return;
		if (!crime.HasBeenFinalised)
		{
			var result = guilty && item.Sentence is not null ? RestoreJusticeSentence(item.Sentence) : null;
			if (guilty && result is null) return;
			LoanService.GuardedTransaction(world, () =>
			{
				if (crime.HasBeenFinalised) throw new InvalidOperationException("The charge was already resolved.");
				if (guilty) crime.Convict(judge, result!, "Municipal court finding after review");
				else crime.Acquit(judge, "Municipal court finding after review");
				SaveJusticeCase(world, office, AppendJustice(item with { State = "Final",
					FinalAt = Seconds(world, office), TransferDue = guilty && result!.CustodialSentence > MudTimeSpan.Zero
				}, "Finding entered on the court record"));
				return true;
			}, _ => CivilRegistry.For(world).GetFresh<MunicipalJusticeCase>(office.ZoneId, JusticeCaseKind,
				JusticeKey(crime.Id))?.State == "Final");
		}
		else
		{
			SaveJusticeCase(world, office, AppendJustice(item with { State = "Final" }, "Existing native finding reconciled"));
		}
		if (JusticeCase(world, office, crime.Id) is { TransferDue: true } final)
			RecoverJusticeTransfer(world, office, crime, final);
		if (defendant is null) return;
		var inCustody = JusticeIsInCustody(office, defendant, crime.LegalAuthority);
		if ((inCustody || JusticePresent(defendant, office.Justice!.CourtRoomId)) &&
		    defendant.AffectedBy<ServingCustodialSentence>(crime.LegalAuthority))
		{
			defendant.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == crime.LegalAuthority, true);
			crime.LegalAuthority.SendCharacterToPrison(defendant);
			return;
		}
		if (!inCustody || crime.LegalAuthority.KnownCrimesForIndividual(defendant).Any(x =>
			    x.CanSupportRemand() && !IsReleasedOnSummons(world, x))) return;
		defendant.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == crime.LegalAuthority, true);
		crime.LegalAuthority.ReleaseCharacterToFreedom(defendant);
	}


	// Presence in court is the on-duty condition. A judge gets one invitation per
	// case. Declining a file, losing office or leaving does not reset the invitation.
	private static bool OfferJusticeHearing(IFuturemud world, Municipality office, ICrime crime,
		ICharacter target, MunicipalJusticeCase item)
	{
		var now = Seconds(world, office);
		var policy = office.Justice!;
		if (item.OfferedTo.HasValue && item.OfferUntil <= now) return false;
		if (!JusticePresent(target, policy.CourtRoomId) && !JusticeIsInCustody(office, target, crime.LegalAuthority))
			return false;
		var judge = world.Rooms.Get(policy.CourtRoomId)?.Characters.FirstOrDefault(x =>
			x.IsPlayerCharacter && !x.IsGuest && !x.State.IsInStatis() && JusticePresent(x, policy.CourtRoomId) &&
			(!item.OfferedTo.HasValue || JusticeIdentity(x) == item.OfferedTo) &&
			Officer(x, policy.JudgeAppointmentId) && JusticeQualified(world, office, x, crime, target, false));
		if (judge is null) return false;
		if (item.OfferedTo.HasValue) return true;
		var next = item with { OfferedTo = JusticeIdentity(judge), OfferUntil = checked(now + 60) };
		SaveJusticeCase(world, office, AppendJustice(next, $"Hearing offered to judge #{next.OfferedTo}"));
		judge.OutputHandler.Send($"The usher offers case #{crime.Id}. Use municipal justice claim {crime.Id} within one running minute.");
		return true;
	}

	private static void JusticeProcessCase(IFuturemud world, Municipality office, ICrime crime, MunicipalJusticeCase item)
	{
		var policy = office.Justice!;
		if (item.State == "Final" || item.State == "Closed") return;
		if (crime.HasBeenFinalised)
		{
			SaveJusticeCase(world, office, AppendJustice(item with { State = "Final" }, "Native finding reconciled"));
			return;
		}
		var target = JusticeDefendant(world, office, crime.CriminalId);
		if (item.State == "ReviewReady" || item.State == "ReviewExpired" ||
		    item.State == "Provisional" && JusticeDatePassed(world, office, item.VerdictDate))
		{
			ApplyJusticeFinding(world, office, crime, item);
			return;
		}
		if (item.State == "Appealed")
		{
			var defendant = target ?? crime.Criminal;
			if (defendant is not null) JusticeReviewFinding(world, office, crime, item, defendant);
			else if (JusticeDatePassed(world, office, item.ReviewDate))
				SaveJusticeCase(world, office, AppendJustice(item with { State = "ReviewExpired",
					Guilty = false, Sentence = null }, "Review deadline passed without an available defendant."));
			return;
		}
		if (item.State == "Claimed")
		{
			var claimant = item.ClaimantId is { } id ? JusticeActor(world, id) : null;
			var now = Seconds(world, office);
			if (now < item.ClaimUntil && (claimant is null || claimant.State.IsInStatis()))
			{
				if (item.DisconnectedAt is null)
				{
					SaveJusticeCase(world, office, item with { DisconnectedAt = now });
					return;
				}
				if (now - item.DisconnectedAt.Value < 120) return;
			}
			else if (claimant is not null && now < item.ClaimUntil && JusticePresent(claimant, policy.CourtRoomId) &&
			         (target ?? crime.Criminal) is { } accused &&
			         JusticeQualified(world, office, claimant, crime, accused, false))
			{
				if (item.DisconnectedAt.HasValue) SaveJusticeCase(world, office, item with { DisconnectedAt = null });
				return;
			}
			item = AppendJustice(item with { State = "Open", ClaimantId = null, ClaimUntil = 0,
				Reasons = null }, "Unattended claim returned to the desk");
			SaveJusticeCase(world, office, item);
		}
		if (item.State != "Open") return;
		var defendantForReview = target ?? crime.Criminal;
		if (defendantForReview is null) return;
		var (judge, reserve) = JusticeDutyJudge(world, office, crime, defendantForReview);
		if (judge is null) return;
		if (target is not null && item.NoticeDate is null)
		{
			target.OutputHandler.Send($"The court has entered charge #{crime.Id}. Use municipal justice answer {crime.Id} admit, acknowledge or dispute.");
			item = AppendJustice(item with { NoticeDate = JusticeDateAfter(world, office, policy.NoticeDays) },
				"Notice delivered to the defendant");
			SaveJusticeCase(world, office, item);
		}
		if (JusticeNeedsSignorial(policy, crime) && item.SignorialReviewerId is null)
		{
			var regent = AtPost(world, office, "Regent");
			if (regent is not null && Officer(regent, policy.RegentAppointmentId) &&
			    !JusticeConflict(regent, crime, item) && JusticeIndependentEvidence(crime, item))
			{
				item = AppendJustice(item with { SignorialReviewerId = JusticeIdentity(regent),
					SignorialReason = "The Regent reviewed the recorded grounds and referred the charge to the bench."
				}, $"Signorial review by #{JusticeIdentity(regent)}");
				SaveJusticeCase(world, office, item);
			}
		}
		var evidenceDeadline = Date(world, office) >=
			(MudDateTime.TryParseStored(item.OpenedDate, world, out var opened, out _) ?
				opened + MudTimeSpan.FromSeconds(checked(JusticeDaySeconds(world, office) * policy.EvidenceDays)) :
				Date(world, office) + MudTimeSpan.FromSeconds(1));
		var noticeElapsed = JusticeDatePassed(world, office, item.NoticeDate);
		if (target is INPC && item.NoticeDate is not null)
			RequestJusticeAppearance(world, office, target);
		var canFindGuilty = JusticeHasStrongEvent(world, office, crime, item) &&
		                    (target is INPC || item.Answer is not null) &&
		                    (item.Answer == "admit" || noticeElapsed) &&
		                    (!JusticeNeedsSignorial(policy, crime) || item.SignorialReviewerId is not null);
		if ((canFindGuilty || evidenceDeadline) && target is not null &&
		    OfferJusticeHearing(world, office, crime, target, item)) return;
		if (canFindGuilty)
		{
			// An established case waits for attendance and a lawful sentence. It must
			// never be dismissed merely because a participant or sentence is unavailable.
			if (target is null || !JusticeEscort(world, office, target, crime.LegalAuthority) ||
			    !JusticeSupport(world, office, crime, target, item, judge, out var presenter, out var advocate) ||
			    presenter is null || advocate is null) return;
			var sentence = crime.Law.PunishmentStrategy.GetResult(target, crime, 0);
			if (sentence.Execution || sentence.BelowMinimumOverride != PunishmentKind.None) return;
			if (reserve)
			{
				var primary = office.StaffIds.TryGetValue("Judge", out var primaryId)
					? JusticeActor(world, primaryId) : null;
				var reason = primary is not null && JusticeConflict(primary, crime, item) ? "Conflict" : "Absence";
				item = AppendJustice(item with { ReliefJudgeId = JusticeIdentity(judge), ReliefReason = reason
				}, $"Case-specific relief commissioned for judge #{JusticeIdentity(judge)} for {reason}");
			}
			StageJustice(world, office, crime, item with { Reasons = "The duty bench reviewed the recorded event, authority and defence with the independent advocate." },
				judge, true, sentence, presenter, advocate);
			return;
		}
		if (evidenceDeadline && JusticeSupport(world, office, crime, defendantForReview, item, judge,
			    out var closingPresenter, out var closingAdvocate) && closingPresenter is not null && closingAdvocate is not null)
		{
			// Closing an unproven charge never requires the defendant to remain in custody.
			StageJustice(world, office, crime, item with { Reasons = "The evidence period ended without a proven charge." },
				judge, false, null, closingPresenter, closingAdvocate);
		}
	}

	/// <summary>Use native orders and auction safeguards. No implicit authority to
	/// seize property, resolve objections, infer title or re-list an unsold lot.</summary>
	private static void JusticeExhibits(IFuturemud world, Municipality office)
	{
		if (office.Justice is not { AutomaticExhibitReserve: > 0 } policy ||
		    CourtService.Office(world, office.ZoneId) is not { } court ||
		    court.AuthorityId != policy.AuthorityId) return;
		foreach (var exhibit in CourtService.Exhibits(world).Where(x => x.ZoneId == office.ZoneId &&
			         x.AuthorityId == policy.AuthorityId && (x.State is "Custody" or "Notice") && !x.PresumedOwner &&
			         x.OwnerType == "Character" && x.OwnerId == x.CriminalId && !x.ObjectorId.HasValue).ToArray())
		{
			if (world.Crimes.Get(exhibit.CrimeId) is not { HasBeenConvicted: true, HasBeenFinalised: true } crime ||
			    crime.CriminalId != exhibit.CriminalId || crime.Law.Id != court.LawId ||
			    crime.ThirdPartyId != exhibit.ItemId || crime.ThirdParty is not IGameItem ||
			    JusticeCase(world, office, crime.Id) is not { State: "Final", Guilty: true, Answer: "admit" } item ||
			    JusticeHold(world, crime.Id)) continue;
			if (exhibit.State == "Custody")
			{
				if (exhibit.DecidedBy.HasValue || !item.FinalAt.HasValue || Seconds(world, office) - item.FinalAt < 60 ||
				    AtPost(world, office, "Judge") is not { } judge ||
				    JusticeConflict(judge, crime, item)) continue;
				if (CourtService.Order(judge, exhibit, "forfeit",
				    "The admitted use of the convicted owner's identified equipment satisfies the standing forfeiture rule.",
				    0, out _))
					Notice(world, office, $"Forfeiture notice for exhibit #{exhibit.Id}. Objections may be lodged at the court office before sale.");
				continue;
			}
			if (!JusticeDatePassed(world, office, exhibit.NoticeEnds) ||
			    AtPost(world, office, "Chief") is not { } chief || chief.Id == exhibit.DecidedBy) continue;
			if (CourtService.Consign(chief, exhibit, policy.AutomaticExhibitReserve, out _))
				Notice(world, office, $"Exhibit #{exhibit.Id} has been placed at public auction following notice.");
		}
	}

	internal static void JusticePulse(IFuturemud world, Municipality office)
	{
		if (office.Justice is not { Valid: true } policy ||
		    world.LegalAuthorities.Get(policy.AuthorityId) is not { } authority ||
		    authority.CourtLocation?.Id != policy.CourtRoomId || JusticeDaySeconds(world, office) <= 0) return;
		JusticeReviewCustody(world, office, authority);
		JusticeIntakePulse(world, office);
		JusticeExhibits(world, office);
		// Final findings may outlive a restart between the verdict and physical transfer.
		foreach (var item in CivilRegistry.For(world).All<MunicipalJusticeCase>(JusticeCaseKind)
			.Where(x => x.ZoneId == office.ZoneId && (x.TransferDue || x.State is "Provisional" or "Appealed" or "ReviewReady" or "ReviewExpired"))
			.ToArray())
		{
			if (world.Crimes.Get(item.CrimeId) is not { } crime || crime.LegalAuthority.Id != authority.Id) continue;
			if (item.TransferDue) RecoverJusticeTransfer(world, office, crime, item);
			else if (crime.HasBeenFinalised)
				SaveJusticeCase(world, office, AppendJustice(item with { State = "Final" }, "Native finding reconciled"));
		}
		foreach (var crime in authority.KnownCrimes.Where(x => x.Id > 0 && !x.HasBeenFinalised &&
			         x.CriminalIdentityIsKnown).OrderBy(x => x.RealTimeOfCrime).ToArray())
		{
			try
			{
				var item = OpenJustice(world, office, crime);
				if (item is not null) JusticeProcessCase(world, office, crime, item);
			}
			catch (Exception error)
			{
				ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Municipal court case #{crime.Id}", false));
			}
		}
	}
}
