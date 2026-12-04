#nullable enable
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp_Unit_Tests.AnatomyPackages;

[TestClass]
public class AnatomyImpactTests
{
	[TestMethod]
	public void Inspect_BlockerOnNextBodyPage_PreservesEarlierInventory()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		for (long id = 2; id <= 129; id++)
			db.Bodies.Add(new Body { Id = id, BodyPrototypeId = 1, RaceId = 1 });
		db.Wounds.Add(new Wound { Id = 50, BodyId = 129, BodypartProtoId = 10 });
		db.SaveChanges();

		var report = AnatomyImpactInspector.Inspect(db, [new(1, 10, "role", "core", "extra")], "inventory", true);
		db.SaveChanges();
		db.ChangeTracker.Clear();
		Assert.IsFalse(report.CanApply);
		Assert.AreEqual(129, report.AffectedBodyCount);
		Assert.AreEqual(10L, db.BodiesGameItems.Single(x => x.GameItemId == 101).WearProfile);
	}

	[TestMethod]
	public void Inspect_MatchingNewWearLocationPreservesShapeBasedGarment()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		var profile = db.WearProfiles.Single();
		profile.Type = "Shape";
		profile.WearlocProfiles = "<Profiles><Shape ShapeId=\"1\" Count=\"2\" Mandatory=\"true\" /></Profiles>";
		db.SaveChanges();

		var edit = new AnatomyEdit(1, 11, "role", "core", "extra");
		var newPart = new AnatomyNewDefinitions.NewPart(11, "replacement", 10);
		var create = new AnatomyEdit(1, -1, "create-part", "", System.Text.Json.JsonSerializer.Serialize(newPart));
		Assert.IsTrue(AnatomyImpactInspector.Inspect(db, [edit, create], "block", false).CanApply);
		Assert.IsFalse(AnatomyImpactInspector.Inspect(db, [edit], "block", false).CanApply);
	}

	[TestMethod]
	public void Inspect_MovingLayeredGarmentsToFewerSlots_RequiresReview()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		var profile = db.WearProfiles.Single();
		profile.Type = "Shape";
		profile.WearlocProfiles = "<Profiles><Shape ShapeId=\"1\" Count=\"1\" Mandatory=\"true\" /></Profiles>";
		db.BodiesGameItems.Single(x => x.GameItemId == 102).WearProfile = profile.Id;
		db.SaveChanges();

		var report = AnatomyImpactInspector.Inspect(db, [new(1, 11, "role", "core", "extra")], "delete", true);
		Assert.IsFalse(report.CanApply);
		StringAssert.Contains(report.Summary, "layered");
		Assert.AreEqual(2, db.GameItems.Count());
	}

	[TestMethod]
	public void Inspect_UnknownPolicy_BlocksWithoutApplying()
	{
		using var db = CreateContext();
		var report = AnatomyImpactInspector.Inspect(db, [new(1, 10, "exclude", "false", "true")], "destroy-everything", true);
		Assert.IsFalse(report.CanApply);
		Assert.IsTrue(report.Summary.Contains("Unknown anatomy disposition", StringComparison.Ordinal));
	}

	[TestMethod]
	public void Inspect_InventoryPreviewThenApply_PreservesItemAndUnrelatedRows()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		var edit = new AnatomyEdit(1, 10, "exclude", "false", "true");
		var preview = AnatomyImpactInspector.Inspect(db, [edit], "inventory", false);
		Assert.IsTrue(preview.CanApply);
		Assert.AreEqual(1, preview.DisplacedItemCount);
		Assert.AreEqual(101L, preview.Findings.Single(x => x.Code == "disposition").ItemId);
		Assert.AreEqual(10L, db.BodiesGameItems.Single(x => x.GameItemId == 101).WearProfile);

		var applied = AnatomyImpactInspector.Inspect(db, [edit], "inventory", true);
		Assert.AreEqual(preview.DispositionFingerprint, applied.DispositionFingerprint);
		db.SaveChanges();
		var displaced = db.BodiesGameItems.Single(x => x.GameItemId == 101);
		Assert.IsNull(displaced.WearProfile);
		Assert.IsNull(displaced.Wielded);
		Assert.AreEqual(1L, db.BodiesGameItems.Single(x => x.GameItemId == 102).BodyId);
		Assert.AreEqual("Body", db.GameItems.Single(x => x.Id == 101).OwnerType);
	}

	[TestMethod]
	public void Inspect_BlockAndContainerDelete_LeaveRowsUnchanged()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		db.GameItems.Add(new GameItem { Id = 103, ContainerId = 101, OwnerType = "Body", OwnerId = 1 });
		db.SaveChanges();
		var edit = new AnatomyEdit(1, 10, "exclude", "false", "true");

		var blocked = AnatomyImpactInspector.Inspect(db, [edit], "block", true);
		Assert.IsFalse(blocked.CanApply);
		Assert.AreEqual(10L, db.BodiesGameItems.Single(x => x.GameItemId == 101).WearProfile);
		Assert.IsFalse(AnatomyImpactInspector.Inspect(db, [edit], "delete", true).CanApply);
		Assert.IsTrue(db.GameItems.Any(x => x.Id == 101));
		Assert.IsTrue(db.BodiesGameItems.Any(x => x.GameItemId == 102));
	}

	[TestMethod]
	public void Inspect_Delete_DeletesOnlyIdentifiedDisplacedItem()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		var report = AnatomyImpactInspector.Inspect(db, [new(1, 10, "exclude", "false", "true")], "delete", true);
		Assert.IsTrue(report.CanApply);
		db.SaveChanges();
		Assert.IsFalse(db.GameItems.Any(x => x.Id == 101));
		Assert.IsFalse(db.BodiesGameItems.Any(x => x.GameItemId == 101));
		Assert.IsTrue(db.GameItems.Any(x => x.Id == 102));
		Assert.IsTrue(db.BodiesGameItems.Any(x => x.GameItemId == 102));
	}

	[TestMethod]
	public void Inspect_Drop_PreservesItemInOwnersRoom()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		db.Rooms.Add(new Room { Id = 20, EffectData = "<Effects/>" });
		db.Characters.Add(new MudSharp.Models.Character { Id = 30, BodyId = 1, Location = 20, RoomLayer = 7 });
		db.GameItems.Single(x => x.Id == 101).OwnerType = "Clan";
		db.GameItems.Single(x => x.Id == 101).OwnerId = 901;
		db.SaveChanges();
		var edit = new AnatomyEdit(1, 10, "exclude", "false", "true");
		var preview = AnatomyImpactInspector.Inspect(db, [edit], "drop", false);
		Assert.IsTrue(preview.CanApply);
		Assert.AreEqual(20L, preview.Dispositions.Single().RoomId);
		var applied = AnatomyImpactInspector.Inspect(db, [edit], "drop", true);
		Assert.AreEqual(preview.DispositionFingerprint, applied.DispositionFingerprint);
		db.SaveChanges();
		Assert.IsTrue(db.GameItems.Any(x => x.Id == 101));
		Assert.IsFalse(db.BodiesGameItems.Any(x => x.GameItemId == 101));
		Assert.AreEqual(20L, db.RoomsGameItems.Single(x => x.GameItemId == 101).RoomId);
		Assert.AreEqual(7, db.GameItems.Single(x => x.Id == 101).RoomLayer);
		Assert.AreEqual("Clan", db.GameItems.Single(x => x.Id == 101).OwnerType);
		Assert.AreEqual(901L, db.GameItems.Single(x => x.Id == 101).OwnerId);
		Assert.IsTrue(db.BodiesGameItems.Any(x => x.GameItemId == 102));
	}

	[TestMethod]
	public void Inspect_InventoryFingerprint_ChangesWhenDisplacedItemChanges()
	{
		using var first = CreateContext();
		using var second = CreateContext();
		SeedBodyAndItems(first, 101);
		SeedBodyAndItems(second, 201);
		var edit = new AnatomyEdit(1, 10, "exclude", "false", "true");
		var firstReport = AnatomyImpactInspector.Inspect(first, [edit], "inventory", false);
		var secondReport = AnatomyImpactInspector.Inspect(second, [edit], "inventory", false);
		Assert.AreNotEqual(firstReport.DispositionFingerprint, secondReport.DispositionFingerprint);
	}

	[TestMethod]
	public void Inspect_FindingsPage_IsBoundedAndRetainsGlobalApplyState()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		for (var id = 200; id < 210; id++)
		{
			db.GameItems.Add(new GameItem { Id = id, GameItemProtoId = 1, MaterialId = 1, OwnerType = "Body", OwnerId = 1 });
			db.BodiesGameItems.Add(new BodiesGameItems { BodyId = 1, GameItemId = id, EquippedOrder = id, WearProfile = 10 });
		}
		db.SaveChanges();
		var firstPage = AnatomyImpactInspector.Inspect(db, [new(1, 10, "exclude", "false", "true")], "inventory", false, 1);
		var secondPage = AnatomyImpactInspector.Inspect(db, [new(1, 10, "exclude", "false", "true")], "inventory", false, 2);
		Assert.AreEqual(11, firstPage.TotalFindingCount);
		Assert.AreEqual(10, firstPage.Findings.Count);
		Assert.AreEqual(1, secondPage.Findings.Count);
		Assert.IsTrue(secondPage.CanApply);
		Assert.AreEqual(firstPage.DispositionFingerprint, secondPage.DispositionFingerprint);
	}

	[TestMethod]
	public void Inspect_PreExistingIncompatibleWornItem_BlocksInsteadOfDisplacing()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		db.WearProfiles.Add(new WearProfile { Id = 20, BodyPrototypeId = 1, Type = "Direct", WearlocProfiles = "<Profiles><Profile Bodypart=\"999\" Mandatory=\"true\" /></Profiles>", Name = "invalid fit", WearStringInventory = "", WearAction1st = "", WearAction3rd = "", WearAffix = "", Description = "" });
		db.BodiesGameItems.Single(x => x.GameItemId == 101).WearProfile = 20;
		db.SaveChanges();
		var report = AnatomyImpactInspector.Inspect(db, [new(1, 10, "exclude", "false", "true")], "delete", true);
		Assert.IsFalse(report.CanApply);
		Assert.IsTrue(db.GameItems.Any(x => x.Id == 101));
		Assert.IsTrue(db.BodiesGameItems.Any(x => x.GameItemId == 101));
		Assert.AreEqual(0, report.DisplacedItemCount);
	}

	[TestMethod]
	public void Inspect_LostHand_InventoryRetriesOnlyListedHeldRows()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		db.BodypartProtos.Single(x => x.Id == 10).BodypartType = (int)MudSharp.Body.BodypartTypeEnum.GrabbingWielding;
		db.BodiesGameItems.Single(x => x.GameItemId == 101).WearProfile = null;
		db.BodiesGameItems.Single(x => x.GameItemId == 102).WearProfile = null;
		db.SaveChanges();
		var report = AnatomyImpactInspector.Inspect(db, [new(1, 10, "exclude", "false", "true")], "inventory", true);
		Assert.IsTrue(report.CanApply);
		CollectionAssert.AreEquivalent(new long[] { 101, 102 }, report.Dispositions.Select(x => x.ItemId).ToArray());
		db.SaveChanges();
		Assert.IsTrue(db.BodiesGameItems.Where(x => x.GameItemId == 101 || x.GameItemId == 102).All(x => x.WearProfile == null && x.Wielded == null));
	}

	[TestMethod]
	public void Inspect_ExcludeWithEmptySavedXml_DoesNotBlock()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		var body = db.Bodies.Single();
		body.Tattoos = "<Tattoos/>";
		body.Scars = "<Scars/>";
		body.EffectData = "<Effects/>";
		db.SaveChanges();
		var report = AnatomyImpactInspector.Inspect(db, [new(1, 11, "exclude", "false", "true")], "block", false);
		Assert.IsTrue(report.CanApply);
	}

	[TestMethod]
	public void Inspect_ReparentIntactWrist_PreservesSamePartWound()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		db.BodiesGameItems.RemoveRange(db.BodiesGameItems);
		db.GameItems.RemoveRange(db.GameItems);
		db.BodypartProtos.Add(new BodypartProto { Id = 12, BodyId = 1, Name = "upper arm", Description = "", IsCore = true, BodypartShapeId = 1 });
		db.Wounds.Add(new Wound { Id = 50, BodyId = 1, BodypartProtoId = 10, ExtraInformation = "", WoundType = "test" });
		db.SaveChanges();
		var report = AnatomyImpactInspector.Inspect(db, [new(1, 10, "upstream", "0", "12")], "block", false);
		Assert.IsTrue(report.CanApply, report.Summary);
		Assert.IsTrue(db.Wounds.Any(x => x.Id == 50 && x.BodypartProtoId == 10));
	}

	[TestMethod]
	public void Inspect_ReparentIntoSavedAmputation_Blocks()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		db.BodiesGameItems.RemoveRange(db.BodiesGameItems);
		db.GameItems.RemoveRange(db.GameItems);
		db.BodypartProtos.Add(new BodypartProto { Id = 12, BodyId = 1, Name = "severed arm", Description = "", IsCore = true, BodypartShapeId = 1 });
		db.BodiesSeveredParts.Add(new BodiesSeveredParts { BodiesId = 1, BodypartProtoId = 12 });
		db.Wounds.Add(new Wound { Id = 51, BodyId = 1, BodypartProtoId = 10, ExtraInformation = "", WoundType = "test" });
		db.SaveChanges();
		var report = AnatomyImpactInspector.Inspect(db, [new(1, 10, "upstream", "0", "12")], "inventory", true);
		Assert.IsFalse(report.CanApply);
		Assert.IsTrue(db.Wounds.Any(x => x.Id == 51));
		Assert.IsTrue(db.BodiesSeveredParts.Any(x => x.BodypartProtoId == 12));
	}

	[TestMethod]
	public void Inspect_ExcludeSimpleLeaf_BlocksItsSavedWound()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db, 101);
		db.BodiesGameItems.RemoveRange(db.BodiesGameItems);
		db.GameItems.RemoveRange(db.GameItems);
		db.Wounds.Add(new Wound { Id = 52, BodyId = 1, BodypartProtoId = 11, ExtraInformation = "", WoundType = "test" });
		db.SaveChanges();
		var report = AnatomyImpactInspector.Inspect(db, [new(1, 11, "exclude", "false", "true")], "inventory", true);
		Assert.IsFalse(report.CanApply);
		Assert.IsTrue(db.Wounds.Any(x => x.Id == 52));
	}

	private static void SeedBodyAndItems(FuturemudDatabaseContext db, long displacedId)
	{
		db.BodyProtos.Add(new BodyProto { Id = 1, Name = "test", WearSizeParameterId = 1, WielderDescriptionPlural = "hands", WielderDescriptionSingle = "hand", ConsiderString = "", LegDescriptionSingular = "leg", LegDescriptionPlural = "legs", NameForTracking = "person", PlanarData = "{}" });
		db.BodypartProtos.AddRange(
			new BodypartProto { Id = 10, BodyId = 1, Name = "wrist", Description = "", IsCore = true, BodypartShapeId = 1 },
			new BodypartProto { Id = 11, BodyId = 1, Name = "finger", Description = "", IsCore = true, BodypartShapeId = 1 });
		db.BodypartProtoBodypartProtoUpstream.Add(new BodypartProtoBodypartProtoUpstream { Child = 11, Parent = 10 });
		db.Bodies.Add(new Body { Id = 1, BodyPrototypeId = 1, RaceId = 1, EthnicityId = 1, Gender = (short)MudSharp.Form.Shape.Gender.Male, Tattoos = "<Tattoos/>", Scars = "<Scars/>", EffectData = "<Effects/>", ShortDescription = "person", FullDescription = "person" });
		db.WearProfiles.Add(new WearProfile { Id = 10, BodyPrototypeId = 1, Type = "Direct", WearlocProfiles = "<Profiles><Profile Bodypart=\"10\" Mandatory=\"true\" /></Profiles>", Name = "test", WearStringInventory = "", WearAction1st = "", WearAction3rd = "", WearAffix = "", Description = "" });
		db.GameItems.AddRange(new GameItem { Id = displacedId, GameItemProtoId = 1, MaterialId = 1, OwnerType = "Body", OwnerId = 1 }, new GameItem { Id = 102, GameItemProtoId = 1, MaterialId = 1, OwnerType = "Body", OwnerId = 1 });
		db.BodiesGameItems.AddRange(new BodiesGameItems { BodyId = 1, GameItemId = displacedId, EquippedOrder = 0, WearProfile = 10 }, new BodiesGameItems { BodyId = 1, GameItemId = 102, EquippedOrder = 1 });
		db.SaveChanges();
	}

	private static FuturemudDatabaseContext CreateContext()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString("N"), x => x.EnableNullChecks(false)).Options;
		return new FuturemudDatabaseContext(options);
	}
}
