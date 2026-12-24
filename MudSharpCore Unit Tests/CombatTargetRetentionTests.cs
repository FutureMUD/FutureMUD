#nullable enable

using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CombatTargetRetentionTests
{
	private sealed class TestInvitation(ICharacter applicant, ICharacter partner)
		: SparInvitationProposal(applicant, partner, null!)
	{
		public int Acceptances { get; private set; }
		public int Declines { get; private set; }
		public override void Accept(string message = "") => Acceptances++;
		public override void Reject(string message = "") => Declines++;
	}

	[TestMethod]
	[DataRow(true, false, 1)]
	[DataRow(false, false, 0)]
	[DataRow(true, true, 0)]
	public void SparTimeout_OnlyDeclinesInTheOriginalScene(bool present, bool fighting, int expected)
	{
		var applicant = Mock.Of<ICharacter>();
		var partner = new Mock<ICharacter>();
		partner.Setup(x => x.ColocatedWith(applicant)).Returns(present);
		if (fighting) partner.SetupGet(x => x.Combat).Returns(Mock.Of<ICombat>());
		var invitation = new TestInvitation(applicant, partner.Object);
		invitation.Expire();
		Assert.AreEqual(expected, invitation.Declines);
	}

	[TestMethod]
	[DataRow(true, true, true)]
	[DataRow(false, true, true)]
	[DataRow(true, false, true)]
	[DataRow(true, true, false)]
	public void SparPartner_ConsumesOnlyThePendingInvitationThatPassedBothChecks(
		bool pending, bool present, bool eligible)
	{
		var partner = new Mock<ICharacter>();
		var applicant = Mock.Of<ICharacter>();
		partner.SetupGet(x => x.State).Returns(CharacterState.Awake);
		partner.Setup(x => x.ColocatedWith(applicant)).Returns(present);
		var unrelated = new TestInvitation(Mock.Of<ICharacter>(), partner.Object);
		var offered = new TestInvitation(applicant, partner.Object);
		var invitation = new Accept(partner.Object, offered);
		var other = new Accept(partner.Object, unrelated);
		var offers = new List<IProposalEffect> { other, invitation };
		partner.Setup(x => x.EffectsOfType<IProposalEffect>()).Returns(offers);
		BlockingDelayedAction? delay = null;
		partner.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => delay = (BlockingDelayedAction)effect);
		var gate = new Mock<IFutureProg>();
		gate.SetupSequence(x => x.ExecuteBool(It.IsAny<object[]>())).Returns(true).Returns(eligible);
		var ai = (SparPartnerAI)Activator.CreateInstance(typeof(SparPartnerAI), nonPublic: true)!;
		ai.WillSparProg = gate.Object;
		ai.EngageDelayDiceExpression = "1d1";

		Assert.IsTrue(ai.CheckForSpar(partner.Object, applicant));
		Assert.IsNotNull(delay);
		if (!pending) offers.Remove(invitation);
		var replacement = new TestInvitation(applicant, partner.Object);
		offers.Add(new Accept(partner.Object, replacement));
		delay.ExpireEffect();

		var accepted = pending && present && eligible;
		Assert.AreEqual(accepted ? 1 : 0, offered.Acceptances);
		Assert.AreEqual(0, unrelated.Acceptances);
		Assert.AreEqual(0, replacement.Acceptances);
		partner.Verify(x => x.RemoveEffect(invitation, false), accepted ? Times.Once() : Times.Never());
		partner.Verify(x => x.RemoveEffect(other, false), Times.Never());
	}

	[TestMethod]
	[DataRow(CombatStrategyMode.FullAdvance, CombatStrategyMode.FullAdvance, true)]
	[DataRow(CombatStrategyMode.StandardRange, CombatStrategyMode.FullAdvance, true)]
	[DataRow(CombatStrategyMode.StandardRange, CombatStrategyMode.FullSkirmish, false)]
	public void SparAcceptance_UsesBothParticipantsPreferredStrategies(CombatStrategyMode applicantRange,
		CombatStrategyMode partnerRange, bool melee)
	{
		static Mock<ICharacter> Fighter(CombatStrategyMode close, CombatStrategyMode ranged)
		{
			var ch = new Mock<ICharacter>();
			ch.SetupGet(x => x.State).Returns(CharacterState.Awake);
			ch.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			ch.SetupGet(x => x.CombatSettings.PreferredMeleeMode).Returns(close);
			ch.SetupGet(x => x.CombatSettings.PreferredRangedMode).Returns(ranged);
			ch.SetupProperty(x => x.CombatTarget);
			ch.SetupProperty(x => x.MeleeRange);
			ch.SetupProperty(x => x.CombatStrategyMode);
			ch.SetupProperty(x => x.Combat);
			return ch;
		}

		var applicant = Fighter(CombatStrategyMode.Ward, applicantRange);
		var partner = Fighter(CombatStrategyMode.GrappleForControl, partnerRange);
		applicant.Setup(x => x.ColocatedWith(partner.Object)).Returns(true);
		partner.Setup(x => x.ColocatedWith(applicant.Object)).Returns(true);
		var spar = new Mock<ICombat>();
		spar.SetupGet(x => x.Friendly).Returns(true);
		applicant.Object.Combat = spar.Object;
		spar.Setup(x => x.JoinCombat(partner.Object, It.IsAny<Difficulty>(), It.IsAny<bool>()))
			.Callback(() => partner.Object.Combat = spar.Object);

		new SparInvitationProposal(applicant.Object, partner.Object, spar.Object).Accept();

		Assert.AreSame(spar.Object, partner.Object.Combat);
		Assert.AreSame(partner.Object, applicant.Object.CombatTarget);
		Assert.AreSame(applicant.Object, partner.Object.CombatTarget);
		Assert.AreEqual(melee, applicant.Object.MeleeRange);
		Assert.AreEqual(melee, partner.Object.MeleeRange);
		Assert.AreEqual(melee ? CombatStrategyMode.Ward : applicantRange, applicant.Object.CombatStrategyMode);
		Assert.AreEqual(melee ? CombatStrategyMode.GrappleForControl : partnerRange, partner.Object.CombatStrategyMode);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void MutualMelee_OnlyRetainsCompatibleAimAtTheOpponent(bool canFireInMelee)
	{
		var actor = new Mock<ICharacter>();
		var opponent = new Mock<ICharacter>();
		actor.SetupGet(x => x.CombatSettings.PreferredRangedMode).Returns(CombatStrategyMode.FullAdvance);
		opponent.SetupGet(x => x.CombatSettings.PreferredRangedMode).Returns(CombatStrategyMode.FullAdvance);
		opponent.Setup(x => x.ColocatedWith(actor.Object)).Returns(true);
		var unrelatedAim = new Mock<IAimInformation>();
		unrelatedAim.SetupGet(x => x.Target).Returns(Mock.Of<ICharacter>());
		actor.SetupProperty(x => x.Aim, unrelatedAim.Object);
		var opposingAim = new Mock<IAimInformation>();
		opposingAim.SetupGet(x => x.Target).Returns(actor.Object);
		opposingAim.SetupGet(x => x.Weapon.WeaponType.FireableInMelee).Returns(canFireInMelee);
		opponent.SetupProperty(x => x.Aim, opposingAim.Object);

		actor.Object.EstablishMutualEngagement(opponent.Object);

		Assert.IsNull(actor.Object.Aim);
		unrelatedAim.Verify(x => x.ReleaseEvents(), Times.Once);
		Assert.AreSame(canFireInMelee ? opposingAim.Object : null, opponent.Object.Aim);
		opposingAim.Verify(x => x.ReleaseEvents(), canFireInMelee ? Times.Never() : Times.Once());
	}

	[TestMethod]
	[DataRow(CharacterState.Unconscious, false, true)]
	[DataRow(CharacterState.Paralysed, false, true)]
	[DataRow(CharacterState.Awake, false, true)]
	[DataRow(CharacterState.Unconscious, true, false)]
	[DataRow(CharacterState.Awake, true, false)]
	[DataRow(CharacterState.Dead, false, false)]
	public void CheckCombatStatus_TargetedButUnableToAcquire_UsesCombatLeaveRules(
		CharacterState state, bool canLeave, bool remains)
	{
		var victim = TargetlessCharacter.Create(state);
		var attacker = new Mock<ICharacter>();
		attacker.SetupGet(x => x.CombatTarget).Returns(victim);
		var combat = new Mock<ICombat>();
		combat.SetupGet(x => x.Combatants).Returns([victim, attacker.Object]);
		combat.Setup(x => x.CanFreelyLeaveCombat(victim)).Returns(canLeave);
		typeof(PerceiverItem).GetField("_combat", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(victim, combat.Object);

		Assert.AreEqual(remains, victim.CheckCombatStatus());
		Assert.IsNull(victim.CombatTarget);
	}

	[TestMethod]
	public void CheckCombatStatus_NoNaturalTargetsEndsSpar_DoesNotQueryDepartedCombat()
	{
		var victim = TargetlessCharacter.Create(CharacterState.Awake);
		var attacker = new Mock<ICharacter>();
		attacker.SetupGet(x => x.CombatTarget).Returns(victim);
		var combat = new Mock<ICombat>();
		combat.SetupGet(x => x.Combatants).Returns([victim, attacker.Object]);
		var field = typeof(PerceiverItem).GetField("_combat", BindingFlags.Instance | BindingFlags.NonPublic)!;
		field.SetValue(victim, combat.Object);
		victim.OnNoNaturalTargets = () => field.SetValue(victim, null);

		Assert.IsFalse(victim.CheckCombatStatus());
		Assert.IsNull(victim.Combat);
		combat.Verify(x => x.CanFreelyLeaveCombat(victim), Times.Never);
	}

	[TestMethod]
	public void CheckCombatStatus_UnopposedUnconsciousVictim_CanLeave()
	{
		var victim = TargetlessCharacter.Create(CharacterState.Unconscious);
		var combat = new Mock<ICombat>();
		combat.SetupGet(x => x.Combatants).Returns([victim]);
		typeof(PerceiverItem).GetField("_combat", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(victim, combat.Object);
		Assert.IsFalse(victim.CheckCombatStatus());
	}

	private sealed class TargetlessCharacter : MudSharp.Character.Character
	{
		private TargetlessCharacter() : base(null!, null!, true) { }

		public static TargetlessCharacter Create(CharacterState state)
		{
			var character = TestObjectFactory.CreateUninitialized<TargetlessCharacter>();
			character.Body = new Mock<IBody>().Object;
			typeof(PerceivedItem).GetProperty(nameof(EffectHandler))!
				.SetValue(character, new EffectHandler(character));
			typeof(MudSharp.Character.Character).GetField("_state", BindingFlags.Instance | BindingFlags.NonPublic)!
				.SetValue(character, state);
			return character;
		}

		// An able but fully controlled victim cannot re-engage either. Exercise the real acquisition
		// and status methods while isolating the independent engagement permission and event systems.
		public override bool CanEngage(IPerceiver target) => false;
		public System.Action? OnNoNaturalTargets { get; set; }
		public override bool HandleEvent(EventType type, params dynamic[] arguments)
		{
			if (type == EventType.NoNaturalTargets) OnNoNaturalTargets?.Invoke();
			return false;
		}
		public override bool MeleeRange { get; set; }
	}
}
