#nullable enable
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcPatrolProgressTests
{
	private static NpcPatrolProgress OnPrimary() => new(Guid.NewGuid(), DateTime.UtcNow.AddMinutes(20),
		"primary", [10, 20, 30, 20, 10], 1, false, [100, 101], true, "");

	[TestMethod]
	public void ClosingDuringMovement_KeepsOnlyConfirmedLegsAcrossReload()
	{
		var order = NpcPatrolProgress.Begin(Guid.NewGuid(), DateTime.UtcNow.AddMinutes(10), 10, 99,
			"Check the road.", "End at dusk.");
		var crossed = order.Depart(20, "east").Reconcile(20, false, "Cove");
		var pending = crossed.Depart(30, "north");
		var closed = NpcPatrolProgress.Load(pending.Close("Expired").Save())!;
		Assert.AreEqual("Expired", closed.Result);
		Assert.AreEqual(1, closed.Legs);
		Assert.IsFalse(closed.Crossing);
		CollectionAssert.AreEqual(crossed.Waypoints, closed.Waypoints);
		CollectionAssert.AreEqual(crossed.Passages, closed.Passages);
		CollectionAssert.AreEqual(OnPrimary().Waypoints, (OnPrimary() with { Crossing = true }).Close("Expired").Waypoints);
	}

	[TestMethod]
	public void StandingOrders_EachOutingHasItsOwnTeamReportAndDeadline()
	{
		var order = Guid.NewGuid();
		var end = DateTime.UtcNow.AddMinutes(10);
		var first = NpcPatrolProgress.Begin(order, end, 10, 101, "Check the coast.", "Turn back at high tide.");
		Assert.IsTrue(first.Discretionary);
		Assert.IsFalse(first.Returned);
		Assert.IsFalse(first.CanSwitchTo([10, 21, 10]));
		first = first with { Roster = [101, 100], VolunteerInvited = true };
		var blocked = NpcPatrolProgress.Load(first.Depart(20, "west").Save())!;
		Assert.AreEqual(first.Mission, blocked.Mission);
		Assert.AreEqual(first.ReturnWhen, blocked.ReturnWhen);
		Assert.AreEqual(first.Purpose, blocked.Purpose);
		Assert.AreEqual(0, blocked.Legs);
		var refused = blocked.Reconcile(10, false);
		Assert.IsEmpty(refused.Passages);
		Assert.IsFalse(refused.Returned);
		var crossed = refused.Depart(30, "north").Reconcile(30, false);
		Assert.IsFalse(crossed.Returned);
		var back = NpcPatrolProgress.Load(crossed.Depart(10, "south").Save())!.Reconcile(10, false);
		Assert.IsTrue(back.Returned);
		Assert.AreEqual(2, back.Legs);
		CollectionAssert.AreEqual(new[] { "north", "south" }, back.Passages);
		var done = NpcPatrolProgress.Load((back with { Result = "Completed. High water." }).Save())!;
		Assert.IsFalse(done.Running);
		var second = NpcPatrolProgress.Begin(order, end.AddMinutes(20), 10, 100, "Look for the ferryman.", "Return before dark.");
		Assert.AreEqual(done.Assignment, second.Assignment);
		Assert.AreNotEqual(done.Mission, second.Mission);
		Assert.IsTrue(second.Running);
		Assert.IsFalse(second.VolunteerInvited);
		CollectionAssert.AreEqual(new long[] { 100 }, second.Roster);
	}

	[TestMethod]
	public void StandingOrders_RecordTheObservedEndsOfSuccessfulLegsOnlyIncludingAcrossReload()
	{
		var state = NpcPatrolProgress.Begin(Guid.NewGuid(), DateTime.UtcNow.AddHours(1), 10, 101, "Return.", "Soon.");
		state = state.Depart(20, "east", "The fork").Reconcile(10, false, "The fork");
		Assert.AreEqual(0, state.Passages.Length);
		state = state.Depart(30, "west", "The fork").Reconcile(30, false);
		Assert.IsTrue(state.NeedsArrivalView);
		state = NpcPatrolProgress.Load(state.Save())!;
		Assert.AreSame(state, state.Reconcile(10, false, "The wrong room"));
		state = state.Reconcile(30, false, "The overlook");
		Assert.IsFalse(state.NeedsArrivalView);
		Assert.AreSame(state, state.Reconcile(30, false, "Another description"));
		state = NpcPatrolProgress.Load(state.Depart(10, "east", "The overlook").Save())!.Reconcile(10, false, "The fork");
		CollectionAssert.AreEqual(new[] { "west from The fork to The overlook", "east from The overlook to The fork" },
			NpcPatrolProgress.Load(state.Save())!.Passages);
		var longLabel = new string('a', 53) + "\U0001F30A\t" + new string('x', 180);
		state = state.Depart(40, longLabel, longLabel).Reconcile(40, false, longLabel);
		Assert.IsNotNull(NpcPatrolProgress.Load(state.Save()));
		Assert.IsTrue(state.Passages[^1].Length <= 160);
	}

	[TestMethod]
	public void StandingOrders_TheTrailIsBoundedAndMalformedOrIncompleteOutingsCannotLoad()
	{
		var state = NpcPatrolProgress.Begin(Guid.NewGuid(), DateTime.UtcNow.AddHours(1), 10, 100, "Survey.", "Before dark.");
		for (var i = 11; i <= 50; i++)
			state = NpcPatrolProgress.Load(state.Depart(i, "east").Save())!.Reconcile(i, false);
		Assert.AreEqual(40, state.Legs);
		Assert.IsTrue(state.Waypoints.Length <= AIControlledAI.PatrolWaypointLimit);
		Assert.AreEqual(10L, state.Waypoints[0]);
		state = state.Depart(10, "west").Reconcile(10, false);
		Assert.IsTrue(state.Returned);
		Assert.AreEqual(41, state.Legs);
		var corrupt = state.Save();
		corrupt.Element("Outing")!.SetAttributeValue("id", Guid.Empty);
		Assert.IsNull(NpcPatrolProgress.Load(corrupt));
		corrupt = state.Save();
		corrupt.Element("Outing")!.Element("Passage")!.Remove();
		Assert.IsNull(NpcPatrolProgress.Load(corrupt));
		corrupt = state.Save();
		corrupt.Element("Outing")!.Element("Return")!.Value = " ";
		Assert.IsNull(NpcPatrolProgress.Load(corrupt));
	}

	[TestMethod]
	public void Switch_RequiresTheAlreadyTravelledPrefix()
	{
		var patrol = OnPrimary();
		Assert.IsTrue(patrol.CanSwitchTo([10, 20, 40, 20, 10]));
		Assert.IsFalse(patrol.CanSwitchTo([10, 40, 20, 10]));
		Assert.IsFalse(patrol.CanSwitchTo([10, 20]));
		Assert.IsFalse(AIControlledAI.ValidPatrolRoute([10, 20, 20, 10], 10));
	}

	[TestMethod]
	public void Reconcile_ResumesAnActualCrossingAndNeverCountsARefusal()
	{
		var patrol = OnPrimary() with { Crossing = true };
		var loaded = NpcPatrolProgress.Load(patrol.Save())!;
		Assert.AreEqual(patrol.Assignment, loaded.Assignment);
		Assert.AreEqual(patrol.Deadline, loaded.Deadline);
		Assert.IsTrue(loaded.VolunteerInvited);
		CollectionAssert.AreEqual(patrol.Roster, loaded.Roster);
		Assert.AreSame(loaded, loaded.Reconcile(20, true));
		var refused = loaded.Reconcile(20, false);
		Assert.AreEqual(1, refused.Step);
		Assert.IsFalse(refused.Crossing);
		var arrived = loaded.Reconcile(30, false);
		Assert.AreEqual(2, arrived.Step);
		Assert.IsFalse(arrived.Crossing);
		Assert.AreSame(arrived, arrived.Reconcile(30, false));
	}
}
