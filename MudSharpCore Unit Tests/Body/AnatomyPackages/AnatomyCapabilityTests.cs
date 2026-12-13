#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Database;
using MudSharp.Models;
using System;
using System.Linq;

namespace MudSharp_Unit_Tests.AnatomyPackages;

[TestClass]
public class AnatomyCapabilityTests
{
	[TestMethod]
	public void Normalize_NumericAndNamedPlainTypes_UsesStableNumericEncoding()
	{
		Assert.AreEqual("3", AnatomyPartCapabilities.Normalize("Wielding"));
		Assert.AreEqual("0", AnatomyPartCapabilities.Normalize("0"));
		Assert.AreEqual("1", AnatomyPartCapabilities.Normalize("GrabbingWielding"));
	}

	[TestMethod]
	public void Normalize_RejectsTypesOutsidePlainExternalConversionSet()
	{
		Assert.IsNull(AnatomyPartCapabilities.Normalize("Bone"));
		Assert.IsNull(AnatomyPartCapabilities.Normalize("33"));
		Assert.IsNull(AnatomyPartCapabilities.Normalize("999"));
	}

	[TestMethod]
	public void Inspect_CapabilityLossWithSavedHeldAndWieldedItems_BlocksOrMovesItemsWithoutChangingIds()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db);
		var held = db.BodiesGameItems.Single(x => x.GameItemId == 101);
		held.WearProfile = null;
		held.Wielded = null;
		db.BodiesGameItems.Single(x => x.GameItemId == 102).Wielded = 1;
		db.BodypartProtos.Single(x => x.Id == 10).BodypartType = 3;
		db.SaveChanges();
		var edit = new AnatomyEdit(1, 10, "part-type", "3", "0");

		Assert.IsFalse(AnatomyImpactInspector.Inspect(db, [edit], "block", false).CanApply);
		var applied = AnatomyImpactInspector.Inspect(db, [edit], "inventory", true);
		Assert.IsTrue(applied.CanApply);
		db.SaveChanges();
		Assert.IsTrue(db.BodiesGameItems.Any(x => x.GameItemId == 101 && x.WearProfile == null && x.Wielded == null));
		Assert.IsTrue(db.BodiesGameItems.Any(x => x.GameItemId == 102 && x.WearProfile == null && x.Wielded == null));
		Assert.IsTrue(db.GameItems.Any(x => x.Id == 101));
		Assert.IsTrue(db.GameItems.Any(x => x.Id == 102));
	}

	[TestMethod]
	public void Inspect_GrabbingLossWithSavedHeldItem_BlocksUntilInventoryDisposition()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db);
		db.BodiesGameItems.Remove(db.BodiesGameItems.Single(x => x.GameItemId == 102));
		db.GameItems.Remove(db.GameItems.Single(x => x.Id == 102));
		db.BodiesGameItems.Single(x => x.GameItemId == 101).WearProfile = null;
		db.BodypartProtos.Single(x => x.Id == 10).BodypartType = 2;
		db.SaveChanges();
		var edit = new AnatomyEdit(1, 10, "part-type", "2", "0");

		Assert.IsFalse(AnatomyImpactInspector.Inspect(db, [edit], "block", false).CanApply);
		Assert.IsTrue(AnatomyImpactInspector.Inspect(db, [edit], "inventory", true).CanApply);
		db.SaveChanges();
		Assert.IsTrue(db.BodiesGameItems.Any(x => x.GameItemId == 101 && x.WearProfile == null && x.Wielded == null));
		Assert.IsTrue(db.GameItems.Any(x => x.Id == 101));
	}

	[TestMethod]
	public void Inspect_CapabilityGainNoOpAndUnarmedLoss_DoNotDisplaceItems()
	{
		using var db = CreateContext();
		SeedBodyAndItems(db);
		db.BodypartProtos.Single(x => x.Id == 10).BodypartType = 0;
		db.SaveChanges();
		var gain = AnatomyImpactInspector.Inspect(db, [new(1, 10, "part-type", "0", "3")], "block", false);
		var noOp = AnatomyImpactInspector.Inspect(db, [new(1, 10, "part-type", "3", "3")], "block", false);
		Assert.IsTrue(gain.CanApply);
		Assert.IsTrue(noOp.CanApply);
		Assert.AreEqual(0, gain.DisplacedItemCount);
		Assert.AreEqual(0, noOp.DisplacedItemCount);

		db.BodiesGameItems.RemoveRange(db.BodiesGameItems);
		db.GameItems.RemoveRange(db.GameItems);
		db.SaveChanges();
		var unarmed = AnatomyImpactInspector.Inspect(db, [new(1, 10, "part-type", "3", "0")], "block", false);
		Assert.IsTrue(unarmed.CanApply);
		Assert.AreEqual(0, unarmed.DisplacedItemCount);
	}

	private static void SeedBodyAndItems(FuturemudDatabaseContext db)
	{
		db.BodyProtos.Add(new BodyProto { Id = 1, Name = "test", WearSizeParameterId = 1, WielderDescriptionPlural = "hands", WielderDescriptionSingle = "hand", ConsiderString = "", LegDescriptionSingular = "leg", LegDescriptionPlural = "legs", NameForTracking = "person", PlanarData = "{}" });
		db.BodypartProtos.Add(new BodypartProto { Id = 10, BodyId = 1, Name = "hand", Description = "", IsCore = true, BodypartShapeId = 1, BodypartType = 3 });
		db.Bodies.Add(new Body { Id = 1, BodyPrototypeId = 1, RaceId = 1, EthnicityId = 1, Gender = (short)MudSharp.Form.Shape.Gender.Male, Tattoos = "<Tattoos/>", Scars = "<Scars/>", EffectData = "<Effects/>", ShortDescription = "person", FullDescription = "person" });
		db.GameItems.AddRange(new GameItem { Id = 101, GameItemProtoId = 1, MaterialId = 1, OwnerType = "Body", OwnerId = 1 }, new GameItem { Id = 102, GameItemProtoId = 1, MaterialId = 1, OwnerType = "Body", OwnerId = 1 });
		db.BodiesGameItems.AddRange(new BodiesGameItems { BodyId = 1, GameItemId = 101, EquippedOrder = 0 }, new BodiesGameItems { BodyId = 1, GameItemId = 102, EquippedOrder = 1 });
		db.SaveChanges();
	}

	private static FuturemudDatabaseContext CreateContext()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString("N"), x => x.EnableNullChecks(false)).Options;
		return new FuturemudDatabaseContext(options);
	}
}
