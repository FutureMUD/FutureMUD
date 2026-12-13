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
