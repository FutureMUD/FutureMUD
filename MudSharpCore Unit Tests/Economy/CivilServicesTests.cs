#nullable enable

using System;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Estates;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Products;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CivilServicesTests
{
	private sealed class Input(string xml, IFuturemud world)
		: GraveInput(new MudSharp.Models.CraftInput { Id = 11, Definition = xml }, Mock.Of<ICraft>(), world)
	{
		public string Definition => SaveDefinition();
	}

	private sealed class Product(string xml, IFuturemud world)
		: GraveStateProduct(new MudSharp.Models.CraftProduct { Id = 12, Definition = xml }, Mock.Of<ICraft>(), world)
	{
		public string Definition => SaveDefinition();
	}

	[TestMethod]
	[DataRow(true, GraveWorkOperation.Fill)]
	[DataRow(false, GraveWorkOperation.Reopen)]
	public void GraveRecipes_InputRequirementAndCompletionOperationSurviveRevision(bool open, GraveWorkOperation operation)
	{
		var world = Mock.Of<IFuturemud>();
		var input = new Input(new XElement("Definition", new XElement("Open", open)).ToString(), world);
		var product = new Product($"<Definition><Operation>{operation}</Operation></Definition>", world);

		var copy = new Input(input.Definition, world);
		var output = new Product(product.Definition, world);

		Assert.AreEqual(open, copy.RequiredOpen);
		Assert.IsFalse(copy.IsInput(Mock.Of<IGameItem>()));
		Assert.AreEqual(operation, output.Operation);
		Assert.IsTrue(output.IsValid());
		Assert.IsInstanceOfType<ICraftProductOnSuccessfulCompletion>(output);
	}

	[TestMethod]
	public void GraveWorkData_DeleteOfObsoleteWorkCannotReleaseSomeoneElsesReservation()
	{
		var world = new Mock<IFuturemud>();
		var item = Mock.Of<IGameItem>();
		world.Setup(x => x.TryGetItem(62L, true)).Returns(item);
		var old = new BurialPlot(12, 19, 4, "G04", 62, "first", "past", true, false, true);
		var current = old with { WorkToken = "new", ReservedUntil = "future" };
		var registry = CivilRegistry.For(world.Object);
		registry.Put(12, "BurialPlot", "19:4", current);
		var encoded = new GraveWorkData(old, item, world.Object).SaveToXml();
		var restored = new GraveWorkData(encoded, world.Object);
		Assert.AreSame(item, restored.Perceivable);
		Assert.AreEqual(old, restored.Plot);
		restored.Delete();
		Assert.AreEqual(current, BurialService.Plots(world.Object).Single());
		new GraveWorkData(current, item, world.Object).Delete();
		var remaining = BurialService.Plots(world.Object).Single();
		Assert.AreEqual(current with { WorkToken = null, ReservedUntil = null }, remaining);
	}

	[TestMethod]
	public void CivilRegister_ReloadKeepsNestedReceiptsAndZonesSeparate()
	{
		var death = new FuneralCase { CharacterId = 301, CorpseId = 401, EstateId = 501, ZoneId = 601 };
		death.Inventory.Add(new InventoryLine(70, 44, 2, "Character", 13));
		death.Entries.Add(new FuneralEntry("stamp", 33, "Admitted", "From a visitor"));
		var registry = new CivilRegistry([new MudSharp.Models.CivilServiceRecord
		{
			Kind = MortuaryService.CaseKind, RecordKey = "401", EconomicZoneId = death.ZoneId,
			Revision = 4, Definition = JsonSerializer.Serialize(death)
		}]);
		var restored = registry.All<FuneralCase>(MortuaryService.CaseKind).Single();
		Assert.AreEqual(death.Inventory.Single(), restored.Inventory.Single());
		Assert.AreEqual(death.Entries.Single(), restored.Entries.Single());
		registry.Put(602, MortuaryService.CaseKind, "401", new FuneralCase { ZoneId = 602 });
		Assert.AreEqual(2, registry.All<FuneralCase>(MortuaryService.CaseKind).Count);
		registry.Remove(602, MortuaryService.CaseKind, "401");
		Assert.AreSame(restored, registry.All<FuneralCase>(MortuaryService.CaseKind).Single());
		Assert.AreEqual(501L, registry.Get<FuneralCase>(601, MortuaryService.CaseKind, "401")?.EstateId);
	}

	[TestMethod]
	public void CourtCustody_AttachedChargeSurvivesAcquittalAndProtectionIsScopedToOneTransfer()
	{
		var world = Mock.Of<IFuturemud>();
		var item = Mock.Of<IGameItem>(x => x.Id == 70 && x.Gameworld == world);
		var nested = Mock.Of<IGameItem>(x => x.Id == 71 && x.Gameworld == world && x.ContainedIn == item);
		var first = new CourtExhibit { ZoneId = 2, Id = 1, CrimeId = 10, ItemId = item.Id };
		var second = first with { Id = 2, CrimeId = 11 };
		var registry = CivilRegistry.For(world);
		Assert.IsFalse(CivilProtection.IsCourtHeld(item));
		registry.Put(2, CourtService.ExhibitKind, "1", first);
		registry.Put(2, CourtService.ExhibitKind, "2", second);
		Assert.IsTrue(CivilProtection.IsCourtHeld(nested));
		registry.Put(2, CourtService.ExhibitKind, "1", first with { State = "Cleared" });
		using (CivilProtection.AuthoriseTransfer(item))
		{
			Assert.IsFalse(CivilProtection.IsHeld(item));
			Assert.IsTrue(CivilProtection.IsCourtHeld(nested));
		}
		Assert.IsTrue(CivilProtection.IsCourtHeld(item));
		registry.Put(2, CourtService.ExhibitKind, "2", second with { State = "Returned" });
		Assert.IsFalse(CivilProtection.IsCourtHeld(item));
		Assert.IsFalse(CivilProtection.IsCourtHeld(nested));
		var otherWorld = Mock.Of<IFuturemud>();
		Assert.IsFalse(CivilProtection.IsCourtHeld(Mock.Of<IGameItem>(x => x.Id == 70 && x.Gameworld == otherWorld)));
	}

	[TestMethod]
	public void CanSettle_UnrelatedRecoveryLotStillAllowedButInventedCivicReceiptIsRejected()
	{
		var world = Mock.Of<IFuturemud>();
		var lot = new AuctionItem { Asset = Mock.Of<IGameItem>(x => x.Id == 44), RecoveryContractId = 70 };
		Assert.IsTrue(CourtService.CanSettle(world, lot));
		Assert.IsFalse(CourtService.CanSettle(world, lot with { CivicExhibitId = 1 }));
		CivilRegistry.For(world).Put(2, CourtService.ExhibitKind, "1", new CourtExhibit { Id = 1, ItemId = 44 });
		Assert.IsFalse(CourtService.CanSettle(world, lot));
	}
}
