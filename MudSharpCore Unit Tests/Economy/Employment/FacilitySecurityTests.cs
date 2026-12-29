#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Arenas;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Property;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems.Cards;
using MudSharp.Models;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests.Economy.Employment;

[TestClass]
public class FacilitySecurityTests
{
	private sealed class Sweep(ICombatMove first, ICombatMove second, ICharacter target, ICharacter bystander)
		: MultiTargetCombatMove([first, second], [target, bystander]);

	[TestMethod]
	public void Door_RequiresTheLiveInwardGuardAndNeverBlocksEgressOrPersistsTheEffect()
	{
		var site = new SecuritySite { InvitationOnly = true };
		var post = new SecurityPost { Id = 10, Site = site, Duty = (int)FacilityDuty.Door, Route = "15" };
		var station = Mock.Of<IRoom>();
		var employee = new Mock<ICharacter>();
		employee.SetupGet(x => x.Location).Returns(station);
		employee.SetupGet(x => x.State).Returns(CharacterState.Awake);
		var guarded = Mock.Of<IRoomExit>();
		var wayOut = Mock.Of<IRoomExit>();
		var guest = Mock.Of<ICharacter>();
		var pass = false;
		var guard = new GuardingExit(employee.Object, guarded, false) { DutyPermissions = _ => pass };
		var effects = new List<GuardingExit>();
		employee.Setup(x => x.EffectsOfType<GuardingExit>(null)).Returns(effects);
		var watch = new FacilitySecurity.Watch(post, employee.Object, station, 15, null) { Guard = guard };
		Assert.IsTrue(watch.Present);
		Assert.IsFalse(watch.OnStation);
		effects.Add(guard);
		Assert.IsTrue(watch.OnStation);
		Assert.IsFalse(guard.SavingEffect);
		Assert.IsTrue(new GuardingExit(employee.Object, guarded, false).SavingEffect);
		Assert.IsFalse(guard.PermittedToCross(guest, guarded));
		Assert.IsTrue(guard.PermittedToCross(guest, wayOut));
		pass = true;
		Assert.IsTrue(guard.PermittedToCross(guest, guarded));
		watch.Response = new FacilitySecurity.Intervention(guest, employee.Object, FacilityIncident.Refusal,
			FacilityResponse.Escort, DateTime.UtcNow.AddMinutes(1), station);
		Assert.IsFalse(watch.OnStation);
		watch.Response = null;
		employee.SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		Assert.IsFalse(watch.OnStation);
		employee.SetupGet(x => x.State).Returns(CharacterState.Awake);
		employee.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Assert.IsFalse(watch.OnStation);
	}

	[TestMethod]
	public void Response_EscortAllowsTimeForControlAndDoesNotExtendOtherOrders()
	{
		Assert.AreEqual(TimeSpan.FromMinutes(4), FacilitySecurity.ResponseLimit(FacilityResponse.Escort));
		foreach (var other in new[] { FacilityResponse.Kill, FacilityResponse.Injure, FacilityResponse.Defend })
		{
			Assert.AreEqual(TimeSpan.FromMinutes(2), FacilitySecurity.ResponseLimit(other));
		}
	}

	[TestMethod]
	public void Response_MultipleTargetsAreReducedToTheNamedOpponentOrRefused()
	{
		var target = Mock.Of<ICharacter>();
		var bystander = Mock.Of<ICharacter>();
		var move = new Mock<ICombatMove>();
		move.SetupGet(x => x.Assailant).Returns(Mock.Of<ICharacter>());
		move.SetupGet(x => x.CharacterTargets).Returns([target]);
		var sweep = new Sweep(move.Object, Mock.Of<ICombatMove>(), target, bystander);
		Assert.AreSame(move.Object, FacilitySecurity.AgainstOnly(sweep, target));
		Assert.IsNull(FacilitySecurity.AgainstOnly(sweep, bystander));
		move.SetupGet(x => x.CharacterTargets).Returns([target, bystander]);
		Assert.IsNull(FacilitySecurity.AgainstOnly(move.Object, target));
	}

	[TestMethod]
	public void HouseFunding_ChecksTheEmployersMandateSeparatelyFromThePropertyPayee()
	{
		SecuritySite Hotel() => new()
		{
			Id = 2, Version = 4, Enabled = true, HostType = (int)EmploymentHostType.Hotel,
			HostId = 18, PrincipalId = 5, PropertyId = 127
		};
		var current = Hotel();
		var stored = Hotel();
		Assert.IsTrue(FacilitySecurity.SameMandate(stored, current));
		stored.HostId = current.PropertyId;
		Assert.IsFalse(FacilitySecurity.SameMandate(stored, current));
		stored = Hotel();
		stored.HostType = (int)EmploymentHostType.Clan;
		Assert.IsFalse(FacilitySecurity.SameMandate(stored, current));
		stored = Hotel();
		stored.PrincipalId = 6;
		Assert.IsFalse(FacilitySecurity.SameMandate(stored, current));
		stored = Hotel();
		stored.Enabled = false;
		Assert.IsFalse(FacilitySecurity.SameMandate(stored, current));
	}

	[TestMethod]
	public void Receipt_UsesHotelPropertyCashAndRejectsWrongCurrencyAndNonLedgerHosts()
	{
		var currency = Mock.Of<ICurrency>(x => x.Id == 1);
		var hotel = new Mock<IHotel>();
		hotel.SetupGet(x => x.Property).Returns(Mock.Of<IProperty>());
		hotel.SetupGet(x => x.Currency).Returns(currency);
		Assert.AreSame(hotel.Object.Property, EmploymentFinanceService.VirtualCashPayee(hotel.Object, currency));
		Assert.IsNull(EmploymentFinanceService.VirtualCashPayee(hotel.Object, Mock.Of<ICurrency>(x => x.Id == 2)));
		var arena = new Mock<ICombatArena>();
		arena.SetupGet(x => x.Currency).Returns(currency);
		Assert.IsNull(EmploymentFinanceService.VirtualCashPayee(arena.Object, currency));
	}

	[TestMethod]
	public void Observation_ClearSightIsReachableOnASuccessfulTrickButNotOnAFumbleOrCloseContest()
	{
		Assert.IsTrue(StealthModule.ClearCardObservation(Outcome.MinorPass, Outcome.MajorPass));
		Assert.IsFalse(StealthModule.ClearCardObservation(Outcome.Pass, Outcome.MajorPass));
		Assert.IsFalse(StealthModule.ClearCardObservation(Outcome.MinorPass, Outcome.Pass));
		Assert.IsFalse(StealthModule.ClearCardObservation(Outcome.MajorPass, Outcome.MajorPass));
		Assert.IsFalse(StealthModule.ClearCardObservation(Outcome.Fail, Outcome.MajorPass));
	}

	[TestMethod]
	public void Evidence_UnsupportedClaimsAndSuspiciousMovementNeverAuthoriseForce()
	{
		const FacilityOrders all = FacilityOrders.Escort | FacilityOrders.Defend | FacilityOrders.Kill |
		                           FacilityOrders.Injure | FacilityOrders.LethalDefence;
		foreach (var type in new[] { FacilityIncident.Complaint, FacilityIncident.IrregularPack, FacilityIncident.Suspicion })
		foreach (var order in Enum.GetValues<FacilityResponse>())
			Assert.AreEqual(FacilityResponse.Observe, FacilitySecurity.Decide(type, all, all, order, true, true));
		Assert.IsNull(FacilitySecurity.ObservedAct("glimpse"));
		Assert.IsNull(FacilitySecurity.ObservedAct("remove"));
		Assert.IsNotNull(FacilitySecurity.ObservedAct("switch"));
		Assert.AreEqual(FacilityResponse.Warn, FacilitySecurity.Decide(FacilityIncident.Leave, all, all,
			FacilityResponse.Kill, true, true));
		Assert.AreEqual(FacilityResponse.Escort, FacilitySecurity.Decide(FacilityIncident.Refusal, all, all,
			FacilityResponse.Kill, true, true));
	}

	[TestMethod]
	public void Orders_InjuryAndKillingEachNeedBothCeilingsAnAuthorisedRequestAndWillingness()
	{
		foreach (var (required, response) in new[] { (FacilityOrders.Injure, FacilityResponse.Injure),
			         (FacilityOrders.Kill, FacilityResponse.Kill) })
		{
			var other = required ^ (FacilityOrders.Kill | FacilityOrders.Injure);
			foreach (var site in new[] { required, other })
			foreach (var post in new[] { required, other })
			foreach (var manager in new[] { true, false })
			foreach (var willing in new[] { true, false })
			{
				var permitted = manager && willing && site == required && post == required;
				Assert.AreEqual(permitted ? response : FacilityResponse.Warn, FacilitySecurity.Decide(
					FacilityIncident.ObservedHandling, site, post, response, manager, willing));
			}
		}

		const FacilityOrders quiet = FacilityOrders.Escort | FacilityOrders.Defend;
		Assert.AreEqual(FacilityResponse.Defend, FacilitySecurity.Decide(FacilityIncident.ArmedAssault,
			quiet, quiet, FacilityResponse.Kill, true, true));
		Assert.AreEqual(FacilityResponse.Warn, FacilitySecurity.Decide(FacilityIncident.Refusal,
			quiet, FacilityOrders.Civil, FacilityResponse.Escort, true, true));
		Assert.AreEqual(FacilityResponse.Kill, FacilitySecurity.Decide(FacilityIncident.ArmedAssault,
			FacilityOrders.LethalDefence, FacilityOrders.LethalDefence, FacilityResponse.Defend, false, true));
		Assert.AreEqual(FacilityResponse.Warn, FacilitySecurity.Decide(FacilityIncident.Assault,
			FacilityOrders.LethalDefence, FacilityOrders.LethalDefence, FacilityResponse.Defend, false, true));
	}

	[TestMethod]
	public void Orders_RequireNamedPositivePermissionsAndRejectMixedCivilAndArbitraryNumericFlags()
	{
		Assert.IsTrue(SecurityBuilder.TryOrders(new StringStack("escort defend"), out var flags));
		Assert.AreEqual(FacilityOrders.Escort | FacilityOrders.Defend, flags);
		Assert.IsTrue(SecurityBuilder.TryOrders(new StringStack("civil"), out var civil));
		Assert.AreEqual(FacilityOrders.Civil, civil);
		foreach (var invalid in new[] { "0", "4", "civil kill", "kill civil", "kill,injure", "lethal", "" })
			Assert.IsFalse(SecurityBuilder.TryOrders(new StringStack(invalid), out _), invalid);
	}

	[TestMethod]
	public void Post_ShiftKeySpansMidnightAndOnlyListsAuthoredRooms()
	{
		var site = new SecuritySite { EntranceId = 11, StreetId = 10 };
		site.Posts.Add(new SecurityPost { RoomId = 11, Duty = (int)FacilityDuty.Door, Route = "13" });
		site.Posts.Add(new SecurityPost { RoomId = 13, Duty = (int)FacilityDuty.Patrol, Route = "14 15 14" });
		CollectionAssert.AreEquivalent(new long[] { 11, 13, 14, 15 }, FacilitySecurity.Rooms(site).ToArray());
		var shift = GamingShift.At(100, 22, 22, 3, 24);
		Assert.AreEqual(shift, GamingShift.At(101, 2, 22, 3, 24));
		Assert.IsFalse(GamingShift.At(101, 3, 22, 3, 24).Open);
		var instruction = new WatchInstruction(6, 7, shift.Window);
		Assert.AreNotEqual(instruction.Key, (instruction with { SiteVersion = 8 }).Key);
		Assert.AreNotEqual(instruction.Key, (instruction with { PostId = 5 }).Key);
		Assert.AreNotEqual(instruction.Key, (instruction with { Window = 101 }).Key);
	}
}

public partial class UnifiedEmploymentDispatchTests
{
	[TestMethod]
	public void StandWatch_RosterAndWorkerTicksInEitherOrderReturnTheSamePostWithoutBypassingOtherHolds()
	{
		var before = CaptureFMDBState();
		using var context = BuildContext();
		try
		{
			PrimeFMDB(context);
			var worker = Character(7, "Porter").Object;
			var money = Currency().Object;
			var world = Gameworld(money, new Dictionary<long, ICharacter> { [7] = worker }).Object;
			IEmploymentHost host = new PersistedEmploymentHost(20, "Blue Bank", world, money);
			var instruction = new WatchInstruction(33, 3, 1894);
			var task = (EmploymentActiveTask)host.TaskBoard.CreateActiveTask("Watch the vault",
				new EmploymentActionPlan([new StandWatchActionStep(instruction)]), null,
				idempotencyKey: instruction.Key, priority: 50);
			task.Assign(worker);
			task.MarkStep(0, EmploymentActionStepStatus.InProgress);
			Assert.IsFalse(FacilitySecurity.ReturnUnavailableWatch(task, true));
			Assert.IsTrue(FacilitySecurity.ReturnUnavailableWatch(task, false));
			Assert.IsNull(task.AssignedEmployee);
			Assert.AreEqual(EmploymentTaskStatus.Pending, task.Status);
			task.Assign(worker);
			task.MarkStep(0, EmploymentActionStepStatus.Blocked);
			task.Block(StandWatchActionStep.Ineligible);
			Assert.IsTrue(FacilitySecurity.ReturnUnavailableWatch(task, true));
			Assert.IsNull(task.AssignedEmployee);
			Assert.AreEqual(EmploymentActionStepStatus.Pending, task.StepStates.Single());
			task.Assign(worker);
			task.Block("No route to the station.");
			Assert.IsFalse(FacilitySecurity.ReturnUnavailableWatch(task, false));
			Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
			task.Cancel(StandWatchActionStep.Ineligible);
			Assert.IsFalse(FacilitySecurity.ReturnUnavailableWatch(task, false));
			Assert.AreSame(task, host.TaskBoard.ActiveTasks.Single());
		}
		finally
		{
			RestoreFMDBState(before);
		}
	}

	[TestMethod]
	public void EmploymentPersistence_RestoresWatchInstructionsButDoesNotManufactureAttendance()
	{
		var before = CaptureFMDBState();
		using var context = BuildContext();
		try
		{
			PrimeFMDB(context);
			var money = Currency().Object;
			var world = Gameworld(money, new Dictionary<long, ICharacter>()).Object;
			IEmploymentHost employer = new PersistedEmploymentHost(20, "Blue Bank", world, money);
			var instruction = new WatchInstruction(33, 3, 1894);
			var task = employer.TaskBoard.CreateActiveTask("Watch the vault",
				new EmploymentActionPlan([new StandWatchActionStep(instruction)]), null,
				idempotencyKey: instruction.Key, priority: 50);
			IEmploymentHost loaded = new PersistedEmploymentHost(20, "Blue Bank", world, money);
			var copy = loaded.TaskBoard.ActiveTasks.Single();
			Assert.AreEqual(task.Id, copy.Id);
			Assert.AreEqual(instruction.Key, copy.IdempotencyKey);
			Assert.AreEqual(instruction, ((StandWatchActionStep)copy.ActionPlan.Steps.Single()).Instruction);
			Assert.IsNull(copy.AssignedEmployee);
			Assert.AreEqual(EmploymentTaskStatus.Pending, copy.Status);
		}
		finally
		{
			RestoreFMDBState(before);
		}
	}
}
