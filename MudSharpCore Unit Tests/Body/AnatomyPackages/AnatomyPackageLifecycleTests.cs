#nullable enable

using System;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp_Unit_Tests.AnatomyPackages;

[TestClass]
public class AnatomyPackageLifecycleTests
{
	private static FuturemudDatabaseContext World()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options;
		var db = new FuturemudDatabaseContext(options);
		db.BodyProtos.Add(new BodyProto { Id = 1, Name = "Courier" });
		db.BodypartProtos.AddRange(
			new BodypartProto { Id = 10, BodyId = 1, Name = "wrist", Description = "wrist" },
			new BodypartProto { Id = 11, BodyId = 1, Name = "arm", Description = "arm" });
		db.SaveChanges();
		return db;
	}

	[TestMethod]
	public void PrivateDraft_PreservesPublishedStateAcrossReopen_AndAppliesOnlyOnce()
	{
		using var db = World();
		var p = AnatomyPackageService.Create(db, 12, "Courier wrist");
		Assert.IsFalse(AnatomyPackageService.Visible(p, 22, true));
		AnatomyPackageService.Stage(db, p, 12, 1, 10, "description", "jointed wrist");
		AnatomyPackageService.Stage(db, p, 12, 1, 10, "description", "wrist");
		Assert.IsEmpty(AnatomyPackageService.Edits(p));
		AnatomyPackageService.Stage(db, p, 12, 1, 10, "description", "jointed wrist");
		db.ChangeTracker.Clear();
		p = db.AnatomyChangePackages.Find(p.Id)!;
		Assert.AreEqual("wrist", db.BodypartProtos.Find(10L)!.Description);
		Assert.AreEqual(p.Id, db.AnatomyPackageSelections.Single().PackageId);
		AnatomyPackageService.Transition(db, p, 12, false, "submit", "");
		Assert.ThrowsExactly<InvalidOperationException>(() => AnatomyPackageService.Stage(db, p, 12, 1, 10, "description", "other"));
		Assert.ThrowsExactly<InvalidOperationException>(() => AnatomyPackageService.Transition(db, p, 12, false, "queue", ""));
		AnatomyPackageService.Transition(db, p, 22, true, "approve", "");
		AnatomyPackageService.Transition(db, p, 22, true, "queue", "");
		Assert.AreEqual("wrist", db.BodypartProtos.Find(10L)!.Description);
		AnatomyPackageService.ApplyQueued(db, p.Id);
		Assert.AreEqual("Applied", p.Status);
		Assert.AreEqual("jointed wrist", db.BodypartProtos.Find(10L)!.Description);
		var version = p.Version;
		AnatomyPackageService.ApplyQueued(db, p.Id);
		Assert.AreEqual(version, p.Version);
	}

	[TestMethod]
	public void LocalPartAndLimbIds_StayPrivateUntilApply_ThenReceiveConnectedDatabaseIds()
	{
		using var db = World();
		var p = AnatomyPackageService.Create(db, 12, "Additional arm");
		string part = JsonSerializer.Serialize(new AnatomyNewDefinitions.NewPart(10, "newarm", 11));
		string finger = JsonSerializer.Serialize(new AnatomyNewDefinitions.NewPart(10, "newfinger", -1));
		string limb = JsonSerializer.Serialize(new AnatomyNewDefinitions.NewLimb("new arm", MudSharp.Body.LimbType.Arm, -1, [-1, -2], [], 1, 1));
		AnatomyPackageService.Stage(db, p, 12, 1, -1, "create-part", part);
		AnatomyPackageService.Stage(db, p, 12, 1, -2, "create-part", finger);
		AnatomyPackageService.Stage(db, p, 12, 1, -3, "create-limb", limb);
		AnatomyPackageService.Stage(db, p, 12, 1, 10, "upstream", "-1");
		AnatomyPackageService.Stage(db, p, 12, 1, 11, "upstream", "10");
		Assert.IsNotEmpty(AnatomyPackageService.Validate(db, p), "A cycle through a draft part must be rejected.");
		AnatomyPackageService.Stage(db, p, 12, 1, 11, "upstream", "0");
		Assert.AreEqual(2, db.BodypartProtos.Count());
		Assert.IsEmpty(db.Limbs.ToList());
		AnatomyPackageService.Transition(db, p, 12, false, "submit", "");
		AnatomyPackageService.Transition(db, p, 22, true, "approve", "");
		AnatomyPackageService.Transition(db, p, 22, true, "queue", "");
		AnatomyPackageService.ApplyQueued(db, p.Id);
		db.ChangeTracker.Clear();
		var arm = db.BodypartProtos.Single(x => x.Name == "newarm");
		var digit = db.BodypartProtos.Single(x => x.Name == "newfinger");
		Assert.IsGreaterThan(0L, arm.Id);
		Assert.AreEqual(arm.Id, db.Limbs.Single().RootBodypartId);
		Assert.AreEqual(arm.Id, db.BodypartProtoBodypartProtoUpstream.Single(x => x.Child == 10).Parent);
		Assert.AreEqual(arm.Id, db.BodypartProtoBodypartProtoUpstream.Single(x => x.Child == digit.Id).Parent);
		Assert.AreEqual(2, db.LimbsBodypartProto.Count());
	}

	[TestMethod]
	public void QueuedForce_ChangedDispositionReceipt_BlocksBeforeAnyAnatomyWrite()
	{
		using var db = World();
		var p = AnatomyPackageService.Create(db, 12, "Review affected equipment");
		AnatomyPackageService.Stage(db, p, 12, 1, 10, "description", "jointed wrist");
		AnatomyPackageService.Transition(db, p, 12, false, "policy", "drop");
		AnatomyPackageService.Transition(db, p, 12, false, "submit", "");
		AnatomyPackageService.RecordImpact(db, p.Id, p.Version, new("An earlier affected item was in room #101.", "different-set"));
		AnatomyPackageService.Transition(db, p, 22, true, "approve", "");
		AnatomyPackageService.Transition(db, p, 22, true, "queue", "force drop");
		AnatomyPackageService.ApplyQueued(db, p.Id);
		Assert.AreEqual("Blocked", p.Status);
		StringAssert.Contains(p.Report, "after review");
		Assert.AreEqual("wrist", db.BodypartProtos.Find(10L)!.Description);
	}

	[TestMethod]
	public void QueuedPackage_StaleInheritanceGraph_BlocksEvenWhenForcedAndRetainsCharacterData()
	{
		using var db = World();
		var p = AnatomyPackageService.Create(db, 12, "New wrist description");
		AnatomyPackageService.Stage(db, p, 12, 1, 10, "description", "jointed wrist");
		AnatomyPackageService.Transition(db, p, 12, false, "policy", "delete");
		AnatomyPackageService.Transition(db, p, 12, false, "submit", "");
		Assert.ThrowsExactly<InvalidOperationException>(() => AnatomyPackageService.Transition(db, p, 22, true, "approve", ""));
		Assert.IsTrue(AnatomyPackageService.RecordImpact(db, p.Id, p.Version, AnatomyPackageService.Preview(db, p)));
		AnatomyPackageService.Transition(db, p, 22, true, "approve", "");
		Assert.ThrowsExactly<ArgumentException>(() => AnatomyPackageService.Transition(db, p, 22, true, "queue", "force drop"));
		AnatomyPackageService.Transition(db, p, 22, true, "queue", "force delete");
		db.BodyProtos.Add(new BodyProto { Id = 2, CountsAsId = 1, Name = "New descendant" });
		db.SaveChanges();
		AnatomyPackageService.ApplyQueued(db, p.Id);
		Assert.AreEqual("Blocked", p.Status);
		Assert.AreEqual("wrist", db.BodypartProtos.Find(10L)!.Description);
		AnatomyPackageService.Transition(db, p, 12, false, "reopen", "");
		AnatomyPackageService.Rebase(db, p, 12);
		Assert.IsEmpty(AnatomyPackageService.Validate(db, p));
	}
}
