#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Economy.Employment;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Work.Crafts;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	[TestMethod]
	public void EmploymentCraftReservations_UnconfiguredWorldCanUseARoomStation()
	{
		var (actor, _, _, context, _) = StationCraftFixture("station", 1);
		var world = Mock.Get(actor.Object.Gameworld);
		world.Setup(x => x.GetStaticDouble(It.IsAny<string>())).Returns((string key) =>
			double.Parse(DefaultStaticSettings.DefaultStaticConfigurations[key], System.Globalization.CultureInfo.InvariantCulture));
		var task = (EmploymentActiveTask)context.CurrentTask!;
		context.HydrateTaskState(task, 0);

		Assert.IsTrue(context.TryUseCraftStation(actor.Object, "10", out var reason, out var result), reason);
		StringAssert.Contains(result.ReservationReference, "capacity=1;");
		StringAssert.Contains(result.CraftJobReference, "\"CellId\":10");
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void EmploymentCraftReservations_SavedStationMovedOrReplaced_BlocksNativeStart(bool replaced)
	{
		var (actor, station, craft, context, _) = StationCraftFixture("station", 1);
		actor.Setup(x => x.TargetLocalOrHeldItem("forge")).Returns(replaced ? Item(999, "replacement forge").Object : null);

		Assert.IsFalse(context.CanStartCraft("test craft", actor.Object, out var reason));
		StringAssert.Contains(reason, "no longer accessible");
		Assert.IsFalse(context.TryStartCraft(actor.Object, "test craft", out reason, out _));
		StringAssert.Contains(reason, "no longer accessible");
		craft.Verify(x => x.CreateResourceReservation(actor.Object, It.IsAny<IActiveCraftGameItemComponent>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
		craft.Verify(x => x.BeginCraft(actor.Object), Times.Never);
		station.Verify(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()), Times.Never);
	}

	[TestMethod]
	[DataRow("station", 1, false)]
	[DataRow("input", 1, true)]
	[DataRow("input", 2, false)]
	[DataRow("tool", 1, true)]
	[DataRow("tool", 2, false)]
	public void EmploymentCraftReservations_NativeCraftRefresh_LocksOnlyCurrentResources(string resourceKind, int phase, bool preventsPickup)
	{
		var (actor, station, _, context, effects) = StationCraftFixture(resourceKind, phase);
		if (!preventsPickup)
		{
			SetupCraftReservationEffects(station, [new EmploymentCraftReservationEffect(station.Object,
				Guid.NewGuid(), Guid.NewGuid(), "other task", "shared station", DateTimeOffset.UtcNow.AddMinutes(10))]);
		}

		Assert.IsTrue(context.TryStartCraft(actor.Object, "test craft", out var reason, out _), reason);

		Assert.AreEqual(1, effects.Count);
		Assert.AreEqual(preventsPickup, effects.Single() is INoGetEffect);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void EmploymentCraftReservations_Morph_PreservesStationOrResourcePickupPolicy(bool resource)
	{
		var item = Item(601, "old item").Object;
		var morphed = Item(602, "new item").Object;
		EmploymentCraftReservationEffect effect = resource
			? new EmploymentCraftResourceReservationEffect(item, Guid.NewGuid(), Guid.NewGuid(), "task", "input", DateTimeOffset.UtcNow.AddMinutes(5))
			: new EmploymentCraftReservationEffect(item, Guid.NewGuid(), Guid.NewGuid(), "task", "station", DateTimeOffset.UtcNow.AddMinutes(5));

		var next = (EmploymentCraftReservationEffect)effect.NewEffectOnItemMorph(item, morphed)!;

		Assert.AreSame(morphed, next.Owner);
		Assert.AreEqual(effect.CorrelationId, next.CorrelationId);
		Assert.AreEqual(resource, next is INoGetEffect);
		Assert.AreEqual(resource, next.PreventsItemFromMerging(morphed, item));
	}

	[TestMethod]
	[DataRow("missing")]
	[DataRow("moved")]
	[DataRow("held")]
	[DataRow("owned")]
	[DataRow("destroyed")]
	[DataRow("ok")]
	[DataRow("blocked")]
	public void EmploymentCraftRecovery_CollectsOnlyTheWholeRecordedBatchAfterRehydration(string state)
	{
		var (actor, station, _, context, _) = StationCraftFixture("station", 1);
		var task = (EmploymentActiveTask)context.CurrentTask!;
		var active = actor.Object.EffectsOfType<IActiveCraftEffect>().Single();
		Mock.Get(active).SetupProperty(x => x.OnProductsReleased);
		Assert.IsTrue(context.TryStartCraft(actor.Object, "test craft", out var reason, out var started), reason);
		task.MarkStep(1, EmploymentActionStepStatus.InProgress, started);
		var first = Item(502, "salve");
		var second = Item(503, "salve");
		var decoy = Item(504, "salve", prototypeId: 503);
		if (state == "blocked")
		{
			actor.Setup(x => x.TargetLocalOrHeldItem("forge")).Returns((IGameItem?)null);
			Assert.IsFalse(context.CanStartCraft("test craft", actor.Object, out reason));
			task.MarkStep(1, EmploymentActionStepStatus.Blocked, started.WithFailure(reason));
			task.Block(reason);
		}

		active.OnProductsReleased!([first.Object, second.Object]);
		if (state == "blocked")
		{
			Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
			Assert.AreEqual(EmploymentActionStepStatus.Blocked, task.StepStates[1]);
			Assert.AreEqual(reason, task.BlockedReason);
			Assert.AreEqual(reason, task.StepOperationalStates[1].FailureDiagnostic);
			actor.Setup(x => x.TargetLocalOrHeldItem("forge")).Returns(station.Object);
		}

		active.OnProductsReleased!([decoy.Object]);
		actor.Setup(x => x.EffectsOfType<IActiveCraftEffect>(It.IsAny<Predicate<IActiveCraftEffect>>())).Returns([]);
		var resumed = new EmploymentTaskContext(context.Employer);
		resumed.HydrateTaskState(task, 1);
		var room = actor.Object.Location;
		resumed.SetAvailableItems(room, state == "missing"
			? [first.Object, decoy.Object]
			: [first.Object, second.Object, decoy.Object]);
		switch (state)
		{
			case "moved": actor.SetupGet(x => x.Location).Returns(Room(11, "other room").Object); break;
			case "held": second.SetupGet(x => x.InInventoryOf).Returns(Mock.Of<MudSharp.Body.IBody>()); break;
			case "owned": second.SetupGet(x => x.HasOwner).Returns(true); break;
			case "destroyed": second.SetupGet(x => x.Destroyed).Returns(true); break;
		}

		var collected = resumed.TryStartCraft(actor.Object, "test craft", out reason, out var result);
		decoy.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
		if (state is "ok" or "blocked")
		{
			Assert.IsTrue(collected, reason);
			Assert.AreEqual("craft-status=complete", result.OperationalPayload);
			CollectionAssert.AreEquivalent(new long[] { 502, 503 },
				resumed.CarriedTaskItems(actor.Object).Select(x => x.Id).ToArray());
			first.Verify(x => x.SetOwner(context.Employer), Times.Once);
			second.Verify(x => x.SetOwner(context.Employer), Times.Once);
			return;
		}

		Assert.IsFalse(collected, state);
		Assert.IsEmpty(resumed.CarriedTaskItems(actor.Object));
		first.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
		second.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
	}

	[TestMethod]
	[DataRow("cancelled")]
	[DataRow("worker changed")]
	public void EmploymentCraftRecovery_StaleReleaseCannotReopenAnOldAssignment(string change)
	{
		var (actor, _, _, context, _) = StationCraftFixture("station", 1);
		var task = (EmploymentActiveTask)context.CurrentTask!;
		var active = actor.Object.EffectsOfType<IActiveCraftEffect>().Single();
		Mock.Get(active).SetupProperty(x => x.OnProductsReleased);
		Assert.IsTrue(context.TryStartCraft(actor.Object, "test craft", out var reason, out var started), reason);
		task.MarkStep(1, EmploymentActionStepStatus.InProgress, started);
		if (change == "cancelled")
		{
			task.Cancel("test");
		}
		else
		{
			task.Assign(Character(42, "Other worker").Object);
		}

		var status = task.Status;
		var before = task.StepOperationalStates[1];
		active.OnProductsReleased!([Item(505, "later product").Object]);
		Assert.AreEqual(status, task.Status);
		Assert.AreEqual(before, task.StepOperationalStates[1]);
	}

	[TestMethod]
	[DataRow("missing")]
	[DataRow("wrong active item")]
	[DataRow("wrong revision")]
	[DataRow("invalid record")]
	public void EmploymentCraftRecovery_NoReleaseCannotBeInferredFromNewRoomItems(string change)
	{
		var (actor, _, craft, context, _) = StationCraftFixture("station", 1);
		var task = (EmploymentActiveTask)context.CurrentTask!;
		var record = task.StepOperationalStates[1];
		switch (change)
		{
			case "missing":
				actor.Setup(x => x.EffectsOfType<IActiveCraftEffect>(It.IsAny<Predicate<IActiveCraftEffect>>())).Returns([]);
				break;
			case "wrong active item":
				task.MarkStep(1, EmploymentActionStepStatus.InProgress, record with
				{
					CraftJobReference = record.CraftJobReference!.Replace("9001", "9002", StringComparison.Ordinal)
				});
				break;
			case "wrong revision":
				craft.SetupGet(x => x.RevisionNumber).Returns(4);
				break;
			case "invalid record":
				task.MarkStep(1, EmploymentActionStepStatus.InProgress, record with
				{
					CraftJobReference = "prefix=craft-v1;craft=42;craft=42;revision=3;active=9001"
				});
				break;
		}

		var dropped = Item(506, "unrelated parcel");
		context.SetAvailableItems(actor.Object.Location, [dropped.Object]);
		Assert.IsFalse(context.TryStartCraft(actor.Object, "test craft", out var reason, out _), reason);
		craft.Verify(x => x.BeginCraft(actor.Object), Times.Never);
		dropped.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
		Assert.IsEmpty(context.CarriedTaskItems(actor.Object));
	}

	private static (Mock<ICharacter> Actor, Mock<IGameItem> Station, Mock<ICraft> Craft,
		EmploymentTaskContext Context, List<EmploymentCraftReservationEffect> Effects) StationCraftFixture(string resourceKind, int phase)
	{
		var currency = Currency();
		var actor = Character(1, "Crafter");
		var room = Room(10, "workshop").Object;
		var station = Item(301, "forge");
		var craft = new Mock<ICraft>();
		craft.SetupGet(x => x.Id).Returns(42L);
		craft.SetupGet(x => x.Name).Returns("test craft");
		craft.SetupGet(x => x.RevisionNumber).Returns(3);
		craft.SetupGet(x => x.Status).Returns(RevisionStatus.Current);
		craft.Setup(x => x.AppearInCraftsList(actor.Object)).Returns(true);
		var crafts = new RevisableAll<ICraft>();
		crafts.Add(craft.Object);
		var world = Gameworld(currency.Object, new Dictionary<long, ICharacter>(), [room], new Dictionary<long, IGameItem> { [301] = station.Object });
		world.SetupGet(x => x.Crafts).Returns(crafts);
		world.Setup(x => x.GetStaticDouble("EmploymentCraftStationReservationCapacity")).Returns(2.0);
		world.Setup(x => x.GetStaticDouble("EmploymentCraftReservationDurationMinutes")).Returns(7.0);
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		actor.SetupGet(x => x.Location).Returns(room);
		actor.Setup(x => x.TargetLocalOrHeldItem("forge")).Returns(station.Object);
		station.SetupGet(x => x.Gameworld).Returns(world.Object);
		SetupCraftReservationEffects(station, []);
		var effects = new List<EmploymentCraftReservationEffect>();
		station.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => effects.Add((EmploymentCraftReservationEffect)effect));
		var component = new Mock<IActiveCraftGameItemComponent>();
		component.SetupGet(x => x.Craft).Returns(craft.Object);
		component.SetupGet(x => x.Parent).Returns(Item(9001, "active craft").Object);
		component.SetupGet(x => x.Phase).Returns(phase);
		var active = Mock.Of<IActiveCraftEffect>(x => x.Component == component.Object);
		actor.Setup(x => x.EffectsOfType<IActiveCraftEffect>(It.IsAny<Predicate<IActiveCraftEffect>>())).Returns([active]);
		craft.Setup(x => x.CreateResourceReservation(actor.Object, component.Object, phase, It.IsAny<int>()))
			.Returns((true, string.Empty, new CraftResourceReservation(42, 3, "test craft", 1, 1,
				resourceKind == "input" ? [new CraftInputReservation(501, "input", "simple", 301, "GameItem", "forge", 1, [301L])] : [],
				resourceKind == "tool" ? [new CraftToolReservation(502, "tool", "simple", 301, "forge", 1)] : [])));
		IEmploymentHost host = new TestEmploymentHost("shop", currency.Object);
		host.Hire(actor.Object, Offer(currency.Object, EmploymentRole.Manager,
			EmploymentAuthority.AssignTasks | EmploymentAuthority.ManageCraftRules), null);
		var task = (EmploymentActiveTask)host.TaskBoard.CreateActiveTask("station craft", new EmploymentActionPlan([new CraftStationActionStep("forge"), new CraftTriggerActionStep("test craft")]), actor.Object);
		task.MarkStep(0, EmploymentActionStepStatus.Completed, new EmploymentActionStepOperationalState(CraftJobReference: JsonSerializer.Serialize(new
		{
			Version = "craft-station-v1", Selector = "forge", CellId = 10L, ItemId = 301L, Description = "forge",
			ReservedAt = DateTimeOffset.UtcNow, ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(7)
		})));
		task.Assign(actor.Object);
		task.MarkStep(1, EmploymentActionStepStatus.InProgress, new EmploymentActionStepOperationalState(
			CraftJobReference: JsonSerializer.Serialize(new
			{
				Version = "craft-v2", CraftId = 42L, Revision = 3, CraftName = "test craft", ActiveItemId = 9001L
			})));
		var context = new EmploymentTaskContext(host);
		context.HydrateTaskState(task, 1);
		return (actor, station, craft, context, effects);
	}
}
