#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Celestial;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Movement;
using MudSharp.RPG.Law;
using MudSharp.RPG.Law.PatrolStrategies;

namespace MudSharp_Unit_Tests.RPG.Law;

[TestClass]
public class PatrolShiftTests
{
	// No global inventory or world setup. Exercise the real route dispatcher and
	// record which of its enforcement, circuit or return actions it invokes.
	private sealed class Circuit : RouteStrategyBase
	{
		public Circuit(IFuturemud gameworld) : base(gameworld) { }
		public override string Name => "Circuit";
		public string? Action { get; private set; }
		protected override void PatrolTickActiveEnforcement(IPatrol patrol) => Action = "escort";
		protected override void PatrolTickReturnPhase(IPatrol patrol) => Action = "return";
		protected override bool PatrolTickGeneral(IPatrol patrol)
		{
			Action = "look for cases";
			return true;
		}
	}

	private readonly Mock<IPatrol> _patrol = new();
	private readonly Mock<IZone> _zone = new();
	private readonly Mock<ICharacter> _officer = new();
	private readonly Circuit _strategy = TestObjectFactory.CreateUninitialized<Circuit>();

	public PatrolShiftTests()
	{
		var route = new Mock<IPatrolRoute>();
		route.SetupGet(x => x.IsReady).Returns(true);
		route.SetupGet(x => x.TimeOfDays).Returns([TimeOfDay.Dawn, TimeOfDay.Morning, TimeOfDay.Afternoon]);
		var authority = new Mock<ILegalAuthority>();
		authority.SetupGet(x => x.EnforcementZones).Returns([_zone.Object]);
		_zone.SetupGet(x => x.CurrentTimeOfDay).Returns(TimeOfDay.Dusk);
		_officer.SetupGet(x => x.State).Returns(CharacterState.Awake);
		_officer.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		_patrol.SetupAllProperties();
		_patrol.SetupGet(x => x.PatrolRoute).Returns(route.Object);
		_patrol.SetupGet(x => x.PatrolMembers).Returns([_officer.Object]);
		_patrol.SetupGet(x => x.LegalAuthority).Returns(authority.Object);
		_patrol.Object.PatrolLeader = _officer.Object;
		_patrol.Object.PatrolPhase = PatrolPhase.Patrol;
		_patrol.Setup(x => x.CompletePatrol()).Callback(() => _patrol.Object.PatrolPhase = PatrolPhase.Return);
	}

	[TestMethod]
	[DataRow(PatrolPhase.Preperation)]
	[DataRow(PatrolPhase.Deployment)]
	[DataRow(PatrolPhase.Patrol)]
	public void HandlePatrolTick_ShiftEnds_ReturnsBeforeTakingAnotherCase(PatrolPhase phase)
	{
		_patrol.Object.PatrolPhase = phase;
		_strategy.HandlePatrolTick(_patrol.Object);

		Assert.IsNull(_strategy.Action);
		Assert.IsTrue(_patrol.Object.Changed);
		Assert.AreEqual(PatrolPhase.Return, _patrol.Object.PatrolPhase);
		_zone.SetupGet(x => x.CurrentTimeOfDay).Returns(TimeOfDay.Dawn);
		_strategy.HandlePatrolTick(_patrol.Object);
		Assert.AreEqual("return", _strategy.Action);
		_patrol.Verify(x => x.CompletePatrol(), Times.Once);
	}

	[TestMethod]
	public void HandlePatrolTick_RecallDuringPreparation_WaitsForSeparatedPartnerAtMuster()
	{
		_patrol.Object.PatrolPhase = PatrolPhase.Preperation;
		var partner = new Mock<ICharacter>();
		partner.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		partner.SetupGet(x => x.Movement).Returns(Mock.Of<IMovement>());
		_patrol.SetupGet(x => x.OriginLocation).Returns(_officer.Object.Location);
		_patrol.SetupGet(x => x.PatrolMembers).Returns([_officer.Object, partner.Object]);
		_strategy.HandlePatrolTick(_patrol.Object);
		_strategy.HandlePatrolTick(_patrol.Object);
		Assert.IsNull(_strategy.Action);
		_patrol.Verify(x => x.ConcludePatrol(), Times.Never);
		partner.SetupGet(x => x.Location).Returns(_officer.Object.Location);
		partner.SetupGet(x => x.Movement).Returns((IMovement?)null);
		_strategy.HandlePatrolTick(_patrol.Object);
		Assert.AreEqual("return", _strategy.Action);
	}

	[TestMethod]
	public void HandlePatrolTick_ActiveCustodyAtDusk_CompletesEscortBeforeStandingDown()
	{
		_patrol.Object.ActiveEnforcementTarget = Mock.Of<ICharacter>();
		_strategy.HandlePatrolTick(_patrol.Object);

		Assert.AreEqual("escort", _strategy.Action);
		_patrol.Verify(x => x.CompletePatrol(), Times.Never);
		_patrol.Object.ActiveEnforcementTarget = null;
		_strategy.HandlePatrolTick(_patrol.Object);
		_patrol.Verify(x => x.CompletePatrol(), Times.Once);
	}

	[TestMethod]
	public void HandlePatrolTick_WithdrawnDuringShift_RecallsCircuit()
	{
		_zone.SetupGet(x => x.CurrentTimeOfDay).Returns(TimeOfDay.Morning);
		Mock.Get(_patrol.Object.PatrolRoute).SetupGet(x => x.IsReady).Returns(false);
		_strategy.HandlePatrolTick(_patrol.Object);
		_patrol.Verify(x => x.CompletePatrol(), Times.Once);
		Assert.AreEqual(PatrolPhase.Return, _patrol.Object.PatrolPhase);
	}

	[TestMethod]
	public void HandlePatrolTick_InShift_StillLooksForCases()
	{
		_zone.SetupGet(x => x.CurrentTimeOfDay).Returns(TimeOfDay.Morning);
		_strategy.HandlePatrolTick(_patrol.Object);
		Assert.AreEqual("look for cases", _strategy.Action);
		Assert.IsFalse(_patrol.Object.Changed);
		_patrol.Verify(x => x.CompletePatrol(), Times.Never);
	}

	[TestMethod]
	[DataRow(CharacterState.Awake, true)]
	[DataRow(CharacterState.Dead, false)]
	[DataRow(CharacterState.Stasis, false)]
	[DataRow(CharacterState.Sleeping, false)]
	[DataRow(CharacterState.Unconscious, false)]
	[DataRow(CharacterState.Paralysed, false)]
	public void IsAvailableForDispatch_OfficerCondition_MustBeAbleToServe(CharacterState state, bool available)
	{
		_officer.SetupGet(x => x.State).Returns(state);
		Assert.AreEqual(available, PatrolController.IsAvailableForDispatch(_officer.Object));
	}

	[TestMethod]
	public void IsAvailableForDispatch_InCustodyOnTrialOrAlreadyAssigned_ExcludesOfficer()
	{
		_officer.Setup(x => x.AffectedBy<AwaitingSentencing>()).Returns(true);
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
		_officer.Setup(x => x.AffectedBy<AwaitingSentencing>()).Returns(false);
		_officer.Setup(x => x.AffectedBy<ServingCustodialSentence>()).Returns(true);
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
		_officer.Setup(x => x.AffectedBy<ServingCustodialSentence>()).Returns(false);
		_officer.Setup(x => x.AffectedBy<InCustodyOfEnforcer>()).Returns(true);
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
		_officer.Setup(x => x.AffectedBy<InCustodyOfEnforcer>()).Returns(false);
		_officer.Setup(x => x.AffectedBy<OnTrial>()).Returns(true);
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
		_officer.Setup(x => x.AffectedBy<OnTrial>()).Returns(false);
		_officer.Setup(x => x.AffectedBy<PatrolMemberEffect>()).Returns(true);
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
	}

	[TestMethod]
	public void IsAvailableForDispatch_PausedOrEscortingInPersonalCustody_ExcludesOfficer()
	{
		_officer.Setup(x => x.AffectedBy<IPauseAIEffect>()).Returns(true);
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
		_officer.Setup(x => x.AffectedBy<IPauseAIEffect>()).Returns(false);
		var prisoner = new Mock<ICharacter>();
		Mock.Get(_officer.Object.Location).SetupGet(x => x.Characters).Returns([prisoner.Object]);
		var custody = new InCustodyOfEnforcer(prisoner.Object, _officer.Object, _patrol.Object.LegalAuthority);
		prisoner.Setup(x => x.EffectsOfType<InCustodyOfEnforcer>(null)).Returns([custody]);
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
		custody.Enforcer = Mock.Of<ICharacter>(x => x.Id == 2);
		Assert.IsTrue(PatrolController.IsAvailableForDispatch(_officer.Object));
	}

	[TestMethod]
	public void IsAvailableForDispatch_BusyOrHelpless_ExcludesOfficer()
	{
		_officer.SetupGet(x => x.Combat).Returns(Mock.Of<ICombat>());
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
		_officer.SetupGet(x => x.Combat).Returns((ICombat?)null);
		_officer.SetupGet(x => x.IsHelpless).Returns(true);
		Assert.IsFalse(PatrolController.IsAvailableForDispatch(_officer.Object));
	}
}
