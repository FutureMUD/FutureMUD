#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using MudSharp.Testing.EnvironmentalMagic;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DbCrime = MudSharp.Models.Crime;

namespace MudSharp_Unit_Tests;

[TestClass]
public class LegalTrialFlowTests
{
	[TestMethod]
	public void PublicSubmissions_ArePairedWithOneNativeRollPerSideAndSurviveReload()
	{
		var court = Mock.Of<ILegalAuthority>(x => x.Id == 11);
		var charge = Mock.Of<ICrime>(x => x.Id == 40 && x.IsKnownCrime && x.Name == "Theft" &&
			x.ProsecutionDifficulty == Difficulty.Hard && x.DefenseDifficulty == Difficulty.Easy);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority> { court });
		world.SetupGet(x => x.Crimes).Returns(new All<ICrime> { charge });
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var accused = Mock.Of<ICharacter>(x => x.Gameworld == world.Object);
		ICharacter Counsel(long id, CheckType type, Difficulty difficulty, Outcome outcome)
		{
			var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
			actor.SetupGet(x => x.Id).Returns(id);
			actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			actor.Setup(x => x.ColocatedWith(accused)).Returns(true);
			var check = new Mock<ICheck>(MockBehavior.Strict);
			check.Setup(x => x.CheckAgainstAllDifficulties(actor.Object, difficulty, null, null, 0,
				TraitUseType.Practical, It.IsAny<(string, object)[]>())).Returns(Enum.GetValues<Difficulty>()
				.ToDictionary(x => x, _ => CheckOutcome.SimpleOutcome(type, outcome)));
			world.Setup(x => x.GetCheck(type)).Returns(check.Object);
			world.Setup(x => x.TryGetCharacter(id, true)).Returns(actor.Object);
			return actor.Object;
		}
		var prosecutor = Counsel(7, CheckType.ProsecuteLegalCase, Difficulty.Hard, Outcome.Fail);
		var defender = Counsel(8, CheckType.DefendLegalCase, Difficulty.Easy, Outcome.Pass);
		var trial = new OnTrial(accused, court, DateTime.UtcNow, [charge], true) { Prosecutor = prosecutor, Defender = defender };
		Assert.IsNull(trial.SubmitAdvocacy(prosecutor, charge, false, "Too early."));
		trial.Phase = TrialPhase.Case;
		Assert.IsNull(trial.SubmitAdvocacy(prosecutor, charge, true, "Wrong side."));
		Assert.IsNull(trial.SubmitAdvocacy(prosecutor, charge, false, "Two\nlines."));
		const string opening = "Japheth identifies the accused.";
		const string response = "Consider how much that identification establishes.";
		Assert.AreEqual(Outcome.Fail, trial.SubmitAdvocacy(prosecutor, charge, false, opening)?.Outcome);
		Assert.AreEqual(Outcome.Pass, trial.SubmitAdvocacy(defender, charge, true, response)?.Outcome);
		OnTrial.InitialiseEffectType();
		var restored = (OnTrial)Effect.LoadEffect(trial.SaveToXml(new Dictionary<IEffect, TimeSpan>()), accused);
		Assert.AreEqual(opening, restored.Submission(charge, false));
		Assert.AreEqual(response, restored.Submission(charge, true));
		Mock.Get(charge).Setup(x => x.Law.PunishmentStrategy.Describe(accused)).Returns("a fine");
		var counselFile = MudSharp.NPC.AI.NpcEmbodiedTools.CaseFile(restored, charge, accused, includeAssessment: false);
		StringAssert.Contains(counselFile, opening);
		StringAssert.Contains(counselFile, response);
		Assert.DoesNotContain("Your assessment", counselFile);
		var judgesFile = MudSharp.NPC.AI.NpcEmbodiedTools.CaseFile(restored, charge, accused, includeAssessment: true);
		StringAssert.Contains(judgesFile, opening);
		StringAssert.Contains(judgesFile, "Your assessment of the prosecution argument: The case put forward is weak, but still plausible.");
		Assert.IsNull(restored.SubmitAdvocacy(defender, charge, true, "Retry."));
		Assert.IsTrue(restored.CasesFinishedArguing());
		world.Verify(x => x.GetCheck(CheckType.ProsecuteLegalCase), Times.Once);
		world.Verify(x => x.GetCheck(CheckType.DefendLegalCase), Times.Once);
	}

	[TestMethod]
	public void OnTrial_LoadEffect_ShouldPreserveSavedPhase()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ICrime> crime = new();
		crime.SetupGet(x => x.Id).Returns(10L);

		All<ILegalAuthority> legalAuthorities = new();
		legalAuthorities.Add(authority.Object);

		All<ICrime> crimes = new();
		crimes.Add(crime.Object);

		Mock<IFuturemud> gameworld = new();
		gameworld.SetupGet(x => x.LegalAuthorities).Returns(legalAuthorities);
		gameworld.SetupGet(x => x.Crimes).Returns(crimes);
		gameworld.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());

		Mock<ICharacter> owner = new();
		owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);

		OnTrial.InitialiseEffectType();
		OnTrial trial = new(owner.Object, authority.Object, DateTime.UtcNow, [crime.Object])
		{
			Phase = TrialPhase.Verdict,
			ManualTrial = true
		};

		var saved = trial.SaveToXml(new Dictionary<IEffect, TimeSpan>());
		var result = saved.Descendants("Prosecution").Single().Elements().First();
		result.SetAttributeValue("outcome", (int)Outcome.MajorFail);
		result.SetAttributeValue("abject", true);
		var difficulty = (Difficulty)(int)result.Attribute("difficulty")!;
		OnTrial loaded = (OnTrial)Effect.LoadEffect(saved, owner.Object);
		loaded = (OnTrial)Effect.LoadEffect(loaded.SaveToXml(new Dictionary<IEffect, TimeSpan>()), owner.Object);
		Assert.IsTrue(loaded.GetResultProsecution(crime.Object)[difficulty].IsAbjectFailure);
		Assert.IsFalse(loaded.GetResultDefense(crime.Object)[difficulty].IsAbjectFailure);

		Assert.AreEqual(TrialPhase.Verdict, loaded.Phase);
		Assert.IsTrue(loaded.ManualTrial);
	}

	[TestMethod]
	public void PleaBeforeCourt_IdentifiesThePendingChargeEvenWhenOtherChargesShareItsName()
	{
		var court = Mock.Of<ILegalAuthority>();
		var first = Mock.Of<ICrime>(x => x.Id == 40 && x.Name == "Theft");
		var second = Mock.Of<ICrime>(x => x.Id == 41 && x.Name == "Theft");
		var accused = new Mock<ICharacter>();
		var prompt = new ConsideringPlea(accused.Object, court, second);
		accused.Setup(x => x.EffectsOfType<ConsideringPlea>(It.IsAny<Predicate<ConsideringPlea>>())).Returns([prompt]);
		var trial = new OnTrial(accused.Object, court, DateTime.UtcNow, [first, second], true) { Phase = TrialPhase.Plea };
		Assert.AreEqual("Charge 2: Theft", MudSharp.NPC.AI.NpcEmbodiedTools.PleaBeforeCourt(trial));
		trial.Phase = TrialPhase.Case;
		Assert.IsNull(MudSharp.NPC.AI.NpcEmbodiedTools.PleaBeforeCourt(trial));
	}

	[TestMethod]
	public void ReloadEnforcementRank_ResolvesOnlyItsOwnSeparateClassGrants()
	{
		var subject = Mock.Of<ILegalClass>(x => x.Id == 9);
		var official = Mock.Of<ILegalClass>(x => x.Id == 10);
		var exempt = Mock.Of<ILegalClass>(x => x.Id == 11);
		var authority = Mock.Of<ILegalAuthority>(x => x.LegalClasses == new[] { subject, official, exempt });
		var world = Mock.Of<IFuturemud>(x => x.FutureProgs == new All<IFutureProg>());
		var record = new MudSharp.Models.EnforcementAuthority { Id = 1, CanConvict = true };
		record.EnforcementAuthoritiesAccusableClasses.Add(new() { LegalClassId = subject.Id });
		record.EnforcementAuthoritiesArrestableLegalClasses.Add(new() { LegalClassId = official.Id });
		var rank = new MudSharp.RPG.Law.EnforcementAuthority(record, authority, world);
		CollectionAssert.AreEquivalent(new[] { subject }, rank.AccusableClasses.ToArray());
		CollectionAssert.AreEquivalent(new[] { official }, rank.ArrestableClasses.ToArray());
	}

	[TestMethod]
	public void EmbodiedHearing_ReloadKeepsActualPleasAndUnsentencedFindingsPerCharge()
	{
		var court = Mock.Of<ILegalAuthority>(x => x.Id == 51);
		var first = Mock.Of<ICrime>(x => x.Id == 7);
		var second = Mock.Of<ICrime>(x => x.Id == 8);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority> { court });
		world.SetupGet(x => x.Crimes).Returns(new All<ICrime> { first, second });
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var accused = Mock.Of<ICharacter>(x => x.Gameworld == world.Object);
		var trial = new OnTrial(accused, court, DateTime.UtcNow, [first, second], true)
			{ PresidingInstance = 501, Phase = TrialPhase.Verdict };
		trial.RecordPlea(second, false);
		trial.RecordGuiltyFinding(first);
		OnTrial.InitialiseEffectType();
		var loaded = (OnTrial)Effect.LoadEffect(trial.SaveToXml(new Dictionary<IEffect, TimeSpan>()), accused);

		Assert.AreEqual(501L, loaded.PresidingInstance);
		Assert.IsTrue(loaded.PhysicalReferences.Any(x => x.Id == 501 && x.Kind == PhysicalEntityKind.CharacterInstance));
		Assert.IsFalse(loaded.HasPleaBeenEntered(first));
		Assert.IsTrue(loaded.HasPleaBeenEntered(second));
		Assert.IsFalse(loaded.Pleas[second]);
		Assert.IsTrue(loaded.HasVerdictBeenAnnounced(first));
		Assert.IsFalse(loaded.HasSentenceBeenAnnounced(first));
		Assert.IsFalse(loaded.HasVerdictBeenAnnounced(second));
	}

	[TestMethod]
	public void OnTrial_LoadEffect_ShouldPreserveCrimeQueueAndPunishments()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ICrime> firstCrime = new();
		firstCrime.SetupGet(x => x.Id).Returns(10L);

		Mock<ICrime> secondCrime = new();
		secondCrime.SetupGet(x => x.Id).Returns(11L);

		All<ILegalAuthority> legalAuthorities = new();
		legalAuthorities.Add(authority.Object);

		All<ICrime> crimes = new();
		crimes.Add(firstCrime.Object);
		crimes.Add(secondCrime.Object);

		Mock<IFuturemud> gameworld = new();
		gameworld.SetupGet(x => x.LegalAuthorities).Returns(legalAuthorities);
		gameworld.SetupGet(x => x.Crimes).Returns(crimes);
		gameworld.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());

		Mock<ICharacter> owner = new();
		owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);

		OnTrial.InitialiseEffectType();
		OnTrial trial = new(owner.Object, authority.Object, DateTime.UtcNow, [firstCrime.Object, secondCrime.Object])
		{
			Phase = TrialPhase.Sentencing
		};
		trial.Punishments[firstCrime.Object] = new PunishmentResult
		{
			Fine = 12.5M,
			CustodialSentence = MudTimeSpan.FromDays(3.0),
			GoodBehaviourBondLength = MudTimeSpan.FromDays(30.0),
			Execution = true,
			OnPunishProgIds = [101, 102]
		};
		trial.Punishments[secondCrime.Object] = new PunishmentResult();
		Assert.AreSame(firstCrime.Object, trial.NextCrime());

		OnTrial loaded = (OnTrial)Effect.LoadEffect(trial.SaveToXml(new Dictionary<IEffect, TimeSpan>()), owner.Object);

		Assert.AreEqual(TrialPhase.Sentencing, loaded.Phase);
		Assert.IsTrue(loaded.Punishments.ContainsKey(firstCrime.Object));
		Assert.IsTrue(loaded.Punishments.ContainsKey(secondCrime.Object));
		Assert.AreEqual(12.5M, loaded.Punishments[firstCrime.Object].Fine);
		Assert.AreEqual(MudTimeSpan.FromDays(3.0), loaded.Punishments[firstCrime.Object].CustodialSentence);
		Assert.AreEqual(MudTimeSpan.FromDays(30.0), loaded.Punishments[firstCrime.Object].GoodBehaviourBondLength);
		Assert.IsTrue(loaded.Punishments[firstCrime.Object].Execution);
		CollectionAssert.AreEqual(new long[] { 101, 102 }, loaded.Punishments[firstCrime.Object].OnPunishProgIds);
		Assert.IsEmpty(loaded.Punishments[secondCrime.Object].OnPunishProgIds);
		Assert.IsTrue(loaded.HasSentenceBeenAnnounced(firstCrime.Object));
		Assert.IsFalse(loaded.HasSentenceBeenAnnounced(secondCrime.Object));
		Assert.AreSame(secondCrime.Object, loaded.NextCrime());
	}

	[TestMethod]
	public void OnTrial_Applies_ShouldFilterByLegalAuthority()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ILegalAuthority> otherAuthority = new();
		otherAuthority.SetupGet(x => x.Id).Returns(2L);
		otherAuthority.SetupGet(x => x.Name).Returns("Other Authority");

		Mock<ICrime> crime = new();
		crime.SetupGet(x => x.Id).Returns(10L);

		Mock<ICharacter> owner = new();

		OnTrial trial = new(owner.Object, authority.Object, DateTime.UtcNow, [crime.Object]);

		Assert.IsTrue(trial.Applies(authority.Object));
		Assert.IsFalse(trial.Applies(otherAuthority.Object));
	}

	[TestMethod]
	public void OnTrial_ShouldPreventQuitAndVoluntaryMovement()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ICrime> crime = new();
		crime.SetupGet(x => x.Id).Returns(10L);

		Mock<ICharacter> owner = new();

		OnTrial trial = new(owner.Object, authority.Object, DateTime.UtcNow, [crime.Object]);
		Assert.IsInstanceOfType(trial, typeof(INoQuitEffect));
		Assert.AreEqual("You cannot quit while you are on trial.", ((INoQuitEffect)trial).NoQuitReason);

		PerceivableRejectionResponse response = new();
		owner.Raise(x => x.OnWantsToMove += null, owner.Object, response);

		Assert.IsTrue(response.Rejected);
		StringAssert.Contains(response.Reason, "trial is in progress");
	}

	[TestMethod]
	public void OnTrial_HasPleaBeenEntered_ShouldFollowPleaQueue()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ICrime> firstCrime = new();
		firstCrime.SetupGet(x => x.Id).Returns(10L);

		Mock<ICrime> secondCrime = new();
		secondCrime.SetupGet(x => x.Id).Returns(11L);

		Mock<ICharacter> owner = new();
		owner.Setup(x => x.EffectsOfType<ConsideringPlea>(It.IsAny<Predicate<ConsideringPlea>>()))
		     .Returns(Array.Empty<ConsideringPlea>());

		OnTrial trial = new(owner.Object, authority.Object, DateTime.UtcNow, [firstCrime.Object, secondCrime.Object])
		{
			Phase = TrialPhase.Plea
		};

		Assert.IsFalse(trial.HasPleaBeenEntered(firstCrime.Object));
		Assert.IsFalse(trial.HasPleaBeenEntered(secondCrime.Object));

		ICrime? askedCrime = trial.NextCrime();
		trial.Pleas[askedCrime!] = false;

		Assert.IsTrue(trial.HasPleaBeenEntered(firstCrime.Object));
		Assert.IsFalse(trial.HasPleaBeenEntered(secondCrime.Object));
	}

	[TestMethod]
	public void OnTrial_RevealState_ShouldNotRevealSentencesBeforeSentencingAnnouncement()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ICrime> firstCrime = new();
		firstCrime.SetupGet(x => x.Id).Returns(10L);

		Mock<ICrime> secondCrime = new();
		secondCrime.SetupGet(x => x.Id).Returns(11L);

		Mock<ICharacter> owner = new();
		OnTrial trial = new(owner.Object, authority.Object, DateTime.UtcNow, [firstCrime.Object, secondCrime.Object])
		{
			Phase = TrialPhase.Verdict
		};

		Assert.IsFalse(trial.HasVerdictBeenAnnounced(firstCrime.Object));
		Assert.IsFalse(trial.HasSentenceBeenAnnounced(firstCrime.Object));

		ICrime? verdictCrime = trial.NextCrime();
		trial.Punishments[verdictCrime!] = new PunishmentResult { Fine = 10.0M };

		Assert.IsTrue(trial.HasVerdictBeenAnnounced(firstCrime.Object));
		Assert.IsFalse(trial.HasSentenceBeenAnnounced(firstCrime.Object));
		Assert.IsFalse(trial.HasVerdictBeenAnnounced(secondCrime.Object));

		trial.ResetCrimeQueue();
		trial.Phase = TrialPhase.Sentencing;

		Assert.IsTrue(trial.HasVerdictBeenAnnounced(firstCrime.Object));
		Assert.IsFalse(trial.HasSentenceBeenAnnounced(firstCrime.Object));

		Assert.AreSame(firstCrime.Object, trial.NextCrime());
		Assert.IsTrue(trial.HasSentenceBeenAnnounced(firstCrime.Object));
	}

	[TestMethod]
	public void LegalCustodyEffects_ShouldShowInScore()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ICharacter> owner = new();

		var effects = new IScoreAddendumEffect[]
		{
			new AwaitingSentencing(owner.Object, authority.Object, MudDateTime.Never),
			new OnBail(owner.Object, authority.Object, MudDateTime.Never),
			new ServingCustodialSentence(owner.Object, authority.Object, TimeSpan.FromDays(5.0), MudDateTime.Never),
			new AwaitingExecution(owner.Object, authority.Object, MudDateTime.Never)
		};

		foreach (IScoreAddendumEffect effect in effects)
		{
			Assert.IsTrue(effect.ShowInScore);
			Assert.IsFalse(effect.ShowInHealth);
			StringAssert.Contains(effect.ScoreAddendum.StripANSIColour(), "Test Authority");
		}

		StringAssert.Contains(effects[0].ScoreAddendum.StripANSIColour(), "on remand");
		StringAssert.Contains(effects[1].ScoreAddendum.StripANSIColour(), "on bail");
		StringAssert.Contains(effects[2].ScoreAddendum.StripANSIColour(), "custodial sentence");
		StringAssert.Contains(effects[3].ScoreAddendum.StripANSIColour(), "awaiting execution");
		StringAssert.Contains(effects[3].ScoreAddendum.StripANSIColour(), MudDateTime.Never.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Immortal));
	}

	[TestMethod]
	public void LegalSurrenderRoomDescriptionAddenda_ShouldPromptForReturnBailAtPrison()
	{
		Mock<IRoom> prison = new();
		Mock<IRoom> elsewhere = new();

		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Name).Returns("Test Authority");
		authority.SetupGet(x => x.PrisonLocation).Returns(prison.Object);

		Mock<ICharacter> actor = new();
		actor.SetupGet(x => x.Location).Returns(prison.Object);
		OnBail bail = new(actor.Object, authority.Object, MudDateTime.Never);
		OnBail[] bailEffects = [bail];
		actor.Setup(x => x.EffectsOfType<OnBail>(It.IsAny<Predicate<OnBail>>()))
		     .Returns((Predicate<OnBail>? predicate) => bailEffects.Where(x => predicate?.Invoke(x) ?? true));
		actor.Setup(x => x.EffectsOfType<WarnedByEnforcer>(It.IsAny<Predicate<WarnedByEnforcer>>()))
		     .Returns(Array.Empty<WarnedByEnforcer>());

		List<string> prisonAddenda = Room.LegalSurrenderRoomDescriptionAddenda(actor.Object, prison.Object)
		                                  .Select(x => x.StripANSIColour())
		                                  .ToList();
		List<string> elsewhereAddenda = Room.LegalSurrenderRoomDescriptionAddenda(actor.Object, elsewhere.Object)
		                                      .Select(x => x.StripANSIColour())
		                                      .ToList();

		Assert.AreEqual(1, prisonAddenda.Count);
		StringAssert.Contains(prisonAddenda[0], "on bail");
		StringAssert.Contains(prisonAddenda[0], "RETURNBAIL");
		StringAssert.Contains(prisonAddenda[0], "Test Authority");
		Assert.AreEqual(0, elsewhereAddenda.Count);
	}

	[TestMethod]
	public void LegalSurrenderRoomDescriptionAddenda_ShouldPromptForWantedSurrenderWhenEnforcersArePresent()
	{
		Mock<IRoom> room = new();

		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ICrime> crime = new();
		Mock<ICharacter> actor = new();
		actor.SetupGet(x => x.Location).Returns(room.Object);
		Mock<ICharacter> enforcer = new();
		enforcer.Setup(x => x.ColocatedWith(actor.Object)).Returns(true);

		Mock<IPatrol> patrol = new();
		patrol.SetupGet(x => x.PatrolMembers).Returns([enforcer.Object]);

		WarnedByEnforcer warned = new(actor.Object, authority.Object, crime.Object, patrol.Object);
		WarnedByEnforcer[] warningEffects = [warned];
		actor.Setup(x => x.EffectsOfType<OnBail>(It.IsAny<Predicate<OnBail>>()))
		     .Returns(Array.Empty<OnBail>());
		actor.Setup(x => x.EffectsOfType<WarnedByEnforcer>(It.IsAny<Predicate<WarnedByEnforcer>>()))
		     .Returns((Predicate<WarnedByEnforcer>? predicate) => warningEffects.Where(x => predicate?.Invoke(x) ?? true));

		List<string> addenda = Room.LegalSurrenderRoomDescriptionAddenda(actor.Object, room.Object)
		                           .Select(x => x.StripANSIColour())
		                           .ToList();

		Assert.AreEqual(1, addenda.Count);
		StringAssert.Contains(addenda[0], "wanted");
		StringAssert.Contains(addenda[0], "SURRENDER");
		StringAssert.Contains(addenda[0], "Test Authority");
	}

	[TestMethod]
	public void LegalSurrenderRoomDescriptionAddenda_ShouldNotPromptForWantedSurrenderWithoutPresentEnforcers()
	{
		Mock<IRoom> room = new();

		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		Mock<ICrime> crime = new();
		Mock<ICharacter> actor = new();
		actor.SetupGet(x => x.Location).Returns(room.Object);
		Mock<ICharacter> enforcer = new();
		enforcer.Setup(x => x.ColocatedWith(actor.Object)).Returns(false);

		Mock<IPatrol> patrol = new();
		patrol.SetupGet(x => x.PatrolMembers).Returns([enforcer.Object]);

		WarnedByEnforcer warned = new(actor.Object, authority.Object, crime.Object, patrol.Object);
		WarnedByEnforcer[] warningEffects = [warned];
		actor.Setup(x => x.EffectsOfType<OnBail>(It.IsAny<Predicate<OnBail>>()))
		     .Returns(Array.Empty<OnBail>());
		actor.Setup(x => x.EffectsOfType<WarnedByEnforcer>(It.IsAny<Predicate<WarnedByEnforcer>>()))
		     .Returns((Predicate<WarnedByEnforcer>? predicate) => warningEffects.Where(x => predicate?.Invoke(x) ?? true));

		Assert.AreEqual(0, Room.LegalSurrenderRoomDescriptionAddenda(actor.Object, room.Object).Count());
	}

	[TestMethod]
	public void OnBail_LoadEffect_ShouldPreserveReturnDueDate()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		All<ILegalAuthority> legalAuthorities = new();
		legalAuthorities.Add(authority.Object);

		Mock<IFuturemud> gameworld = new();
		gameworld.SetupGet(x => x.LegalAuthorities).Returns(legalAuthorities);
		gameworld.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());

		Mock<ICharacter> owner = new();
		owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);

		OnBail.InitialiseEffectType();
		OnBail bail = new(owner.Object, authority.Object, MudDateTime.Never);

		OnBail loaded = (OnBail)Effect.LoadEffect(bail.SaveToXml(new Dictionary<IEffect, TimeSpan>()), owner.Object);

		Assert.AreEqual(MudDateTime.Never.GetDateTimeString(), loaded.ReturnDueDate.GetDateTimeString());
	}

	[TestMethod]
	public void OnBail_LoadEffect_ShouldReadLegacyArrestTimeAsReturnDueDate()
	{
		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.Id).Returns(1L);
		authority.SetupGet(x => x.Name).Returns("Test Authority");

		All<ILegalAuthority> legalAuthorities = new();
		legalAuthorities.Add(authority.Object);

		Mock<IFuturemud> gameworld = new();
		gameworld.SetupGet(x => x.LegalAuthorities).Returns(legalAuthorities);
		gameworld.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());

		Mock<ICharacter> owner = new();
		owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);

		OnBail.InitialiseEffectType();
		XElement legacy = new(
			"Effect",
			new XElement("ApplicabilityProg", 0),
			new XElement("Type", "OnBail"),
			new XElement("Original", 0),
			new XElement("Remaining", 0),
			new XElement("Effect",
				new XElement("LegalAuthority", 1L),
				new XElement("ArrestTime", new XCData(MudDateTime.Never.GetDateTimeString()))
			)
		);

		OnBail loaded = (OnBail)Effect.LoadEffect(legacy, owner.Object);

		Assert.AreEqual(MudDateTime.Never.GetDateTimeString(), loaded.ReturnDueDate.GetDateTimeString());
	}

	[TestMethod]
	public void IsInRemandRoom_ShouldRequirePhysicalRoomPresence()
	{
		Mock<ICharacter> character = new();
		Mock<ICharacter> otherCharacter = new();

		Mock<IRoom> room = new();
		character.SetupGet(x => x.Location).Returns(room.Object);

		Mock<ILegalAuthority> authority = new();
		authority.SetupGet(x => x.RoomLocations).Returns([room.Object]);

		Assert.IsTrue(authority.Object.IsInRemandRoom(character.Object));
		Assert.IsFalse(authority.Object.IsInRemandRoom(otherCharacter.Object));
	}

	[TestMethod]
	public void CrimeLocation_UsesViewerTitleForReportsAndSafePublicProseForTheCourt()
	{
		using var world = new EnvironmentalMagicTestWorld();
		var room = world.Rooms.First();
		var overlay = (IEditableRoomOverlay)room.CurrentOverlay;
		Mock.Get(world.Builder).SetupGet(x => x.GetObject).Returns(world.Builder);
		Mock.Get(world.Builder).SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
		RoomProgMarkupTests.Compile(world, "PublicReader", ProgVariableTypes.Boolean, "return isnull(@reader)", true);
		overlay.RoomName = "prog{PublicReader}{The Old Crossing}{Private Ford}";
		var law = Mock.Of<ILaw>(x => x.Id == 1 && x.Name == "Trespass" && x.CrimeType == CrimeTypes.Custom);
		Mock.Get(law).SetupGet(x => x.Gameworld).Returns(world.World.Object);
		var crime = new Crime(new DbCrime
		{
			Id = 20, LawId = 1, CriminalId = 30, LocationId = room.Id,
			TimeOfCrime = MudDateTime.Never.GetDateTimeString(), RealTimeOfCrime = DateTime.UtcNow,
			CriminalShortDescription = "a defendant", CriminalFullDescription = "A defendant.",
			CriminalCharacteristics = "", WitnessIds = ""
		}, law, world.World.Object);
		StringAssert.EndsWith(crime.DescribeCrime(world.Builder).RawText(), " at Private Ford");
		StringAssert.EndsWith(crime.DescribeCrimeAtTrial(world.Builder), " at The Old Crossing");
		StringAssert.Contains(NpcEmbodiedTools.FiledCharge(crime, world.Builder), "Place: The Old Crossing.");
		RoomProgMarkupTests.Compile(world, "Unsafe", ProgVariableTypes.Text, "return \"$0 {3} @\"", true);
		overlay.RoomName = "prog{PublicReader}{@Unsafe}{Private Ford}";
		Assert.AreEqual("committed the offence of Trespass", crime.DescribeCrimeAtTrial(world.Builder));
	}

	[TestMethod]
	public void CrimeDescribeCrimeAtTrial_MissingVictim_ShouldUseUnnamedVictim()
	{
		Mock<IRoomOverlay> overlay = new();
		overlay.SetupGet(x => x.RoomName).Returns("The Entrance to Easy Street");

		Mock<IRoom> location = new();
		location.SetupGet(x => x.Id).Returns(1L);
		location.SetupGet(x => x.CurrentOverlay).Returns(overlay.Object);

		All<IRoom> rooms = new();
		rooms.Add(location.Object);

		Mock<IFuturemud> gameworld = new();
		gameworld.SetupGet(x => x.Rooms).Returns(rooms);
		gameworld.SetupGet(x => x.SaveManager).Returns(new Mock<ISaveManager>().Object);

		Mock<ILaw> law = new();
		law.SetupGet(x => x.Id).Returns(10L);
		law.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		law.SetupGet(x => x.CrimeType).Returns(CrimeTypes.GreviousBodilyHarm);

		Crime crime = new(new DbCrime
		{
			Id = 20L,
			LawId = 10L,
			CriminalId = 30L,
			VictimId = 40L,
			LocationId = 1L,
			TimeOfCrime = MudDateTime.Never.GetDateTimeString(),
			RealTimeOfCrime = DateTime.UtcNow,
			CriminalShortDescription = "a defendant",
			CriminalFullDescription = "A defendant is here.",
			CriminalCharacteristics = string.Empty,
			WitnessIds = string.Empty
		}, law.Object, gameworld.Object);

		string description = crime.DescribeCrimeAtTrial(new Mock<IPerceiver>().Object);

		StringAssert.Contains(description,
			"caused grievous bodily harm to an unnamed victim at The Entrance to Easy Street");
		Assert.IsFalse(description.Contains("to at", StringComparison.OrdinalIgnoreCase));
	}
}
