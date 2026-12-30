#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.NPC;
using MudSharp.RPG.Performances;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcAbsenceTests
{
	private sealed class Fixture
	{
		public readonly Mock<IFuturemud> World = new();
		public readonly Mock<IRoom> Room = new();
		public readonly Mock<INPC> Actor = new();
		public readonly Mock<IFutureProg> Rule = new();
		public readonly List<IEffect> Effects = [];
		public bool Night = true;
		public NpcAbsences Service => NpcAbsences.For(World.Object);

		public Fixture()
		{
			Rule.SetupGet(x => x.Id).Returns(75);
			Rule.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
			Rule.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>()))
				.Returns((IEnumerable<ProgVariableTypes> types) => types.SequenceEqual([ProgVariableTypes.Character]));
			Rule.Setup(x => x.ExecuteBool(false, Actor.Object)).Returns(() => Night);
			var progs = new Mock<IUneditableAll<IFutureProg>>();
			progs.Setup(x => x.Get(75)).Returns(Rule.Object);
			World.SetupGet(x => x.FutureProgs).Returns(progs.Object);
			Actor.SetupGet(x => x.Gameworld).Returns(World.Object);
			Actor.SetupGet(x => x.Id).Returns(22);
			Actor.SetupGet(x => x.IsPrimaryInstance).Returns(true);
			Actor.SetupGet(x => x.CharacterController).Returns(new NPCController());
			Actor.SetupGet(x => x.Location).Returns(Room.Object);
			Room.SetupGet(x => x.Characters).Returns([Actor.Object]);
			Actor.SetupProperty(x => x.State, CharacterState.Awake);
			Actor.SetupGet(x => x.Effects).Returns(Effects);
			Actor.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(Effects.Add);
			Actor.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), false)).Callback<IEffect, bool>((e, _) => Effects.Remove(e));
			Actor.Setup(x => x.AffectedBy<ScheduledNpcAbsence>()).Returns(() => Effects.OfType<ScheduledNpcAbsence>().Any());
			Actor.Setup(x => x.EffectsOfType<ScheduledNpcAbsence>(null!)).Returns(() => Effects.OfType<ScheduledNpcAbsence>());
			Actor.Setup(x => x.Quit(false)).Callback(() => Actor.Object.State |= CharacterState.Stasis).Returns(true);
			Room.Setup(x => x.Login(Actor.Object)).Callback(() =>
			{
				Actor.Object.State &= ~CharacterState.Stasis;
				Effects.RemoveAll(x => x is ScheduledNpcAbsence);
				Service.Forget(Actor.Object);
			});
		}

		public void Queue() => Assert.IsTrue(Service.RequestDeparture(Actor.Object, Rule.Object));
		public void Tick() => Service.Run(World.Object);
	}

	[TestMethod]
	public void ScheduledAbsence_DefersDepartureUntilAfterEvent_WakesSameActorOnce()
	{
		var f = new Fixture();
		f.Queue();
		Assert.IsFalse(f.Service.RequestDeparture(f.Actor.Object, f.Rule.Object));
		f.Actor.Verify(x => x.Quit(false), Times.Never);
		f.Tick();
		f.Tick();
		f.Actor.Verify(x => x.Quit(false), Times.Once);
		Assert.IsTrue(f.Service.IsAway(22));
		f.Room.Verify(x => x.Login(f.Actor.Object), Times.Never);
		f.Night = false;
		f.Tick();
		f.Tick();
		f.World.Verify(x => x.Add(f.Actor.Object, true), Times.Once);
		f.Room.Verify(x => x.Login(f.Actor.Object), Times.Once);
		Assert.IsFalse(f.Service.IsAway(22));
		Assert.IsEmpty(f.Effects);
	}

	[TestMethod]
	[DataRow(EmploymentStatus.Active)]
	[DataRow(EmploymentStatus.Suspended)]
	public void ScheduledAbsence_NativeContractWithoutWorkerAI_BlocksNewAndPendingDepartures(EmploymentStatus status)
	{
		var f = new Fixture();
		f.Queue();
		var shop = new Mock<IShop>();
		shop.SetupGet(x => x.Id).Returns(87);
		var contract = new Mock<IEmploymentContract>();
		contract.SetupGet(x => x.Employee).Returns(Mock.Of<ICharacter>(x => x.Id == f.Actor.Object.Id));
		contract.SetupGet(x => x.Status).Returns(status);
		shop.SetupGet(x => x.EmploymentContracts).Returns([contract.Object]);
		var shops = new All<IShop>();
		shops.Add(shop.Object);
		f.World.SetupGet(x => x.Shops).Returns(shops);
		f.Tick();
		f.Actor.Verify(x => x.Quit(false), Times.Never);
		Assert.IsFalse(f.Service.RequestDeparture(f.Actor.Object, f.Rule.Object));
		contract.SetupGet(x => x.Status).Returns(EmploymentStatus.Ended);
		f.Queue();
		f.Tick();
		Assert.IsTrue(f.Service.IsAway(22));
	}

	[TestMethod]
	public void ScheduledAbsence_RequestDuringLogin_SurvivesForNextTick()
	{
		var f = new Fixture();
		f.Queue();
		f.Tick();
		f.Night = false;
		f.Room.Setup(x => x.Login(f.Actor.Object)).Callback(() =>
		{
			f.Effects.RemoveAll(x => x is ScheduledNpcAbsence);
			f.Service.Forget(f.Actor.Object);
			f.Actor.Object.State &= ~CharacterState.Stasis;
			f.Night = true;
			f.Queue();
		});
		f.Tick();
		Assert.IsFalse(f.Service.IsAway(22));
		f.Tick();
		Assert.IsTrue(f.Service.IsAway(22));
		f.Actor.Verify(x => x.Quit(false), Times.Exactly(2));
	}

	[TestMethod]
	public void ScheduledAbsence_BootRestoresRule_ChangedOrBrokenRuleReleasesNpc()
	{
		var before = new Fixture();
		before.Queue();
		before.Tick();
		var xml = ((ScheduledNpcAbsence)before.Effects.Single()).SaveToXml([]);
		var after = new Fixture();
		ScheduledNpcAbsence.InitialiseEffectType();
		after.Effects.Add(Effect.LoadEffect(xml, after.Actor.Object));
		Assert.IsTrue(after.Service.Restore(after.Actor.Object));
		after.Tick();
		after.Room.Verify(x => x.Login(after.Actor.Object), Times.Never);
		after.Rule.SetupGet(x => x.CompileError).Returns("missing function");
		after.Tick();
		after.Room.Verify(x => x.Login(after.Actor.Object), Times.Once);
		Assert.IsTrue(before.Service.IsAway(22), "World caches must be isolated.");
	}

	[TestMethod]
	[DataRow("moved")]
	[DataRow("party")]
	[DataRow("injury")]
	[DataRow("death")]
	[DataRow("custody")]
	[DataRow("performer")]
	[DataRow("paused")]
	[DataRow("controller")]
	[DataRow("date")]
	[DataRow("secondary")]
	[DataRow("escort")]
	public void ScheduledAbsence_RevalidatesAtDeparture(string interruption)
	{
		var f = new Fixture();
		f.Queue();
		switch (interruption)
		{
			case "moved": f.Actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>()); break;
			case "party": f.Actor.SetupGet(x => x.Party).Returns(Mock.Of<MudSharp.Movement.IParty>()); break;
			case "injury": f.Actor.SetupGet(x => x.Wounds).Returns([Mock.Of<MudSharp.Health.IWound>()]); break;
			case "death": f.Actor.Object.State = CharacterState.Dead; break;
			case "custody": f.Actor.Setup(x => x.AffectedBy<InCustodyOfEnforcer>()).Returns(true); break;
			case "performer": f.Actor.Setup(x => x.AffectedBy<PerformanceClaimEffect>()).Returns(true); break;
			case "paused": f.Actor.Setup(x => x.AffectedBy<MudSharp.Effects.Interfaces.IPauseAIEffect>()).Returns(true); break;
			case "controller": f.Actor.SetupGet(x => x.CharacterController).Returns((ICharacterController)null!); break;
			case "date": f.Night = false; break;
			case "secondary": f.Actor.SetupGet(x => x.IsPrimaryInstance).Returns(false); break;
			case "escort": f.Actor.SetupGet(x => x.BodyguardingCharacterID).Returns(42); break;
			default: Assert.Fail("Missing interruption."); break;
		}

		f.Tick();
		f.Actor.Verify(x => x.Quit(It.IsAny<bool>()), Times.Never);
		Assert.IsFalse(f.Service.IsAway(22));
		Assert.IsEmpty(f.Effects);
	}

	[TestMethod]
	public void ScheduledAbsence_RefusedQuit_RemovesOnlyThePendingAbsence()
	{
		var f = new Fixture();
		f.Actor.Setup(x => x.Quit(false)).Returns(false);
		f.Queue();
		f.Tick();
		Assert.IsEmpty(f.Effects);
		Assert.IsFalse(f.Service.IsAway(22));
	}

	[TestMethod]
	public void ScheduledAbsence_DeathWhileAbsent_NeverLogsDeadNpcBackIn()
	{
		var f = new Fixture();
		f.Queue();
		f.Tick();
		f.Actor.Object.State = CharacterState.Dead;
		f.Night = false;
		f.Tick();
		f.World.Verify(x => x.Add(It.IsAny<ICharacter>(), true), Times.Never);
		Assert.IsFalse(f.Service.IsAway(22));
	}

	[TestMethod]
	public void PerformanceAttendance_BoundRoomOnly_ProtectsCastAndPendingReturnsButLeavesAudienceFree()
	{
		var f = new Fixture();
		f.Room.SetupGet(x => x.Id).Returns(93);
		var service = PerformanceService.For(f.World.Object);
		var plan = new PerformancePlan { Id = 12, State = PerformanceState.Gathering };
		service.Plans.Add(plan);
		Assert.AreEqual("", service.Phase(12, f.Room.Object));
		plan.Places["nave"] = new PerformanceMark(93, RoomLayer.GroundLevel);
		Assert.AreEqual("gathering", service.Phase(12, f.Room.Object));
		Assert.IsFalse(service.Committed(f.Actor.Object));
		var member = CastMember.From(f.Actor.Object);
		plan.Registrations["reader"] = [member];
		Assert.IsTrue(service.Committed(f.Actor.Object));
		plan.Registrations.Clear();
		plan.LiveCast["reader"] = member;
		plan.State = PerformanceState.Performing;
		Assert.IsTrue(service.Committed(f.Actor.Object));
		Assert.AreEqual("performing", service.Phase(12, f.Room.Object));
		plan.State = PerformanceState.Cancelled;
		Assert.IsFalse(service.Committed(f.Actor.Object));
		plan.PerformerReturns.Add(new PerformerReturn(member, "reader", plan.Places["nave"], true));
		plan.CleanupDueUtc = DateTime.UnixEpoch;
		Assert.IsTrue(service.Committed(f.Actor.Object));
		Assert.AreEqual("cancelled", service.Phase(12, f.Room.Object));
	}
}
