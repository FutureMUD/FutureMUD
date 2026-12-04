#nullable enable
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Body.Position;
using MudSharp.Database;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests.AnatomyPackages;

[TestClass]
public class AnatomyDraftTests
{
	private static FuturemudDatabaseContext CreateContext()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString("N"), x => x.EnableNullChecks(false))
			.Options;
		return new FuturemudDatabaseContext(options);
	}

	private static void SeedPrototype(FuturemudDatabaseContext db)
	{
		db.BodyProtos.AddRange(
			new BodyProto { Id = 1, Name = "parent", MinimumLegsToStand = 2, MinimumWingsToFly = 1 },
			new BodyProto { Id = 2, Name = "child", CountsAsId = 1, MinimumLegsToStand = 2, MinimumWingsToFly = 1 });
		db.BodypartProtos.AddRange(
			new BodypartProto { Id = 10, BodyId = 1, Name = "torso", BodypartShapeId = 1 },
			new BodypartProto { Id = 11, BodyId = 1, Name = "arm", BodypartShapeId = 1 },
			new BodypartProto { Id = 12, BodyId = 1, Name = "hand", BodypartShapeId = 1 },
			new BodypartProto { Id = 13, BodyId = 2, Name = "extra arm", BodypartShapeId = 1 },
			new BodypartProto { Id = 14, BodyId = 1, Name = "brain", BodypartType = 4, IsOrgan = 1, BodypartShapeId = 1 },
			new BodypartProto { Id = 15, BodyId = 1, Name = "bone", BodypartType = 20, BodypartShapeId = 1 });
		db.BodypartProtoBodypartProtoUpstream.AddRange(
			new BodypartProtoBodypartProtoUpstream { Child = 11, Parent = 10 },
			new BodypartProtoBodypartProtoUpstream { Child = 12, Parent = 11 });
		db.SaveChanges();
	}

	[TestMethod]
	public void Validate_StaleBeforeImage_ReturnsConflict()
	{
		using var db = CreateContext();
		SeedPrototype(db);

		var errors = AnatomyDraft.Validate(db, new[] { new AnatomyEdit(1, 11, "upstream", "0", "10") });

		Assert.IsTrue(errors.Any(x => x.Contains("Stale edit", StringComparison.Ordinal)));
	}

	[TestMethod]
	public void Validate_CycleInCandidateGraph_ReturnsError()
	{
		using var db = CreateContext();
		SeedPrototype(db);

		var errors = AnatomyDraft.Validate(db, new[] { new AnatomyEdit(1, 10, "upstream", "0", "11") });

		Assert.IsTrue(errors.Any(x => x.Contains("cycle", StringComparison.OrdinalIgnoreCase)));
	}

	[TestMethod]
	public void Apply_ReparentingChildPart_PreservesParentTopology()
	{
		using var db = CreateContext();
		SeedPrototype(db);
		db.SaveChanges();
		var edits = new[]
		{
			new AnatomyEdit(2, 13, "upstream", "0", "12")
		};

		Assert.AreEqual("0", AnatomyDraft.Read(db, 2, 13, "upstream"));
		Assert.AreEqual(0, AnatomyDraft.Validate(db, edits).Count);
		AnatomyDraft.Apply(db, edits);
		db.SaveChanges();
		Assert.AreEqual("12", AnatomyDraft.Read(db, 2, 13, "upstream"));
		Assert.IsTrue(db.BodypartProtoBodypartProtoUpstream.Any(x => x.Child == 11 && x.Parent == 10));
	}

	[TestMethod]
	public void Apply_ExcludingInheritedLeaf_IsScopedToChildAndLeavesParentRelationship()
	{
		using var db = CreateContext();
		SeedPrototype(db);
		db.Bodies.Add(new Body { Id = 100, BodyPrototypeId = 2, RaceId = 0, EthnicityId = 0 });
		db.SaveChanges();

		var edit = new[] { new AnatomyEdit(2, 12, "exclude", "false", "true") };
		Assert.AreEqual(0, AnatomyDraft.Validate(db, edit).Count);
		AnatomyDraft.Apply(db, edit);
		db.SaveChanges();

		Assert.AreEqual("true", AnatomyDraft.Read(db, 2, 12, "exclude"));
		Assert.IsFalse(db.BodyProtosAdditionalBodyparts.Any(x => x.BodyProtoId == 1 && x.BodypartId == 12 && x.Usage == "remove"));
		Assert.IsTrue(db.BodypartProtoBodypartProtoUpstream.Any(x => x.Child == 12 && x.Parent == 11));
		Assert.AreEqual(2, db.Bodies.Single(x => x.Id == 100).BodyPrototypeId);
	}

	[TestMethod]
	public void Apply_PositionMembershipAndThresholdChanges_ArePersisted()
	{
		using var db = CreateContext();
		SeedPrototype(db);
		PositionState.SetupPositions();
		db.BodyProtosPositions.Add(new BodyProtosPositions { BodyProtoId = 1, Position = 2 });
		db.SaveChanges();
		var edits = new[]
		{
			new AnatomyEdit(1, 0, "position:1", "false", "true"),
			new AnatomyEdit(1, 0, "minimum-legs-to-stand", "2", "3")
		};

		Assert.AreEqual(0, AnatomyDraft.Validate(db, edits).Count);
		AnatomyDraft.Apply(db, edits);
		db.SaveChanges();

		Assert.AreEqual("true", AnatomyDraft.Read(db, 1, 0, "position:1"));
		Assert.AreEqual("3", AnatomyDraft.Read(db, 1, 0, "minimum-legs-to-stand"));
	}

	[TestMethod]
	public void Impact_OrganWoundRequiresASurvivingPrimaryHost()
	{
		using var db = CreateContext();
		SeedPrototype(db);
		var parts = db.BodypartProtos.ToList();
		foreach (var part in parts) part.IsCore = true;
		db.BodypartInternalInfos.Add(new BodypartInternalInfos { BodypartProtoId = 12, InternalPartId = 14,
			IsPrimaryOrganLocation = true, HitChance = 100 });
		db.Bodies.Add(new Body { Id = 100, BodyPrototypeId = 2 });
		db.Wounds.Add(new Wound { Id = 101, BodyId = 100, BodypartProtoId = 14 });
		db.SaveChanges();

		var edit = new AnatomyEdit(2, 12, "exclude", "false", "true");
		var result = AnatomyImpactInspector.Inspect(db, [edit], "delete", false);
		Assert.IsFalse(result.CanApply, result.Summary);
		Assert.IsTrue(result.Findings.Any(x => x.PartId == 14 && x.BodyId == 100));
	}

	[TestMethod]
	public void Validate_MovementChangesUseFinalPositionsAndAliases()
	{
		using var db = CreateContext();
		SeedPrototype(db);
		PositionState.SetupPositions();
		db.BodyProtosPositions.AddRange(new BodyProtosPositions { BodyProtoId = 1, Position = 1 },
			new BodyProtosPositions { BodyProtoId = 1, Position = 2 });
		db.MoveSpeeds.Add(new MoveSpeed { Id = 20, BodyProtoId = 1, PositionId = 1, Alias = "walk" });
		db.SaveChanges();

		Assert.IsNotEmpty(AnatomyDraft.Validate(db, [new(1, 0, "position:2", "true", "false"),
			new(1, 0, "speed:20:position-id", "1", "2")]));
		var rename = new AnatomyEdit(1, 0, "speed:20:alias", "walk", "sprint");
		var speed = new AnatomyNewDefinitions.NewSpeed("sprint", 1, 1, 1, "sprint", "sprints", "sprinting");
		AnatomyEdit Create(AnatomyNewDefinitions.NewSpeed spec) => new(1, -1, "create-speed", "", System.Text.Json.JsonSerializer.Serialize(spec));
		Assert.IsNotEmpty(AnatomyPackageFields.Validate(db, [rename, Create(speed)]));
		Assert.IsEmpty(AnatomyPackageFields.Validate(db, [rename, Create(speed with { Name = "walk" })]));
	}

	[TestMethod]
	public void Apply_InternalLocationAndBoneProtection_UseStoredPercentageValues()
	{
		using var db = CreateContext();
		SeedPrototype(db);
		db.SaveChanges();
		var edits = new[]
		{
			new AnatomyEdit(1, 10, "internal-location:14", "", "20|true|core"),
			new AnatomyEdit(1, 15, "bone-protection:14", "", "25")
		};

		Assert.AreEqual(0, AnatomyDraft.Validate(db, edits).Count);
		AnatomyDraft.Apply(db, edits);
		db.SaveChanges();

		Assert.AreEqual(20.0, db.BodypartInternalInfos.Single(x => x.BodypartProtoId == 10 && x.InternalPartId == 14).HitChance);
		Assert.AreEqual(25.0, db.BoneOrganCoverages.Single(x => x.BoneId == 15 && x.OrganId == 14).CoverageChance);
	}
}
