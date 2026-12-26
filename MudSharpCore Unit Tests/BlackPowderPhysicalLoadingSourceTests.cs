#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using System;
using System.IO;

namespace MudSharp_Unit_Tests;

[TestClass]
public class BlackPowderPhysicalLoadingSourceTests
{
	[TestMethod]
	public void MusketLoading_SplitsLocatedCommodityAndKeepsPhysicalConsumables()
	{
		var source = ReadSource("MudSharpCore", "GameItems", "Components", "MusketGameItemComponent.cs");

		StringAssert.Contains(source, "ComponentItemTransfer.TakeByWeight(loader, powderSource");
		var transfer = ReadSource("MudSharpCore", "GameItems", "ComponentItemTransfer.cs");
		StringAssert.Contains(transfer, "source.GetByWeight(null, weight)");
		StringAssert.Contains(transfer, "ReferenceEquals(source.InInventoryOf, actor.Body)");
		StringAssert.Contains(source, "ContainLoadedItem(wad)");
		StringAssert.Contains(source, "_matchCord = installed");
		StringAssert.Contains(source, "_ignitionStone = installed");
		StringAssert.Contains(source, "PileGameItemComponentProto.CreateNewBundle");
		StringAssert.Contains(source, "CreateLoadingBundlePlan");
		StringAssert.Contains(source, "CreateBoundPlan");
		StringAssert.Contains(source, "item => item == Parent");
		StringAssert.Contains(source, "new XElement(\"CleaningRod\"");
		StringAssert.Contains(source, "_prototype.CleaningRodTag");
		StringAssert.Contains(source, "_cleaningRod?.Parent.Login()");
		StringAssert.Contains(source, "RestoreToolAttachment(loader, cleaningRod, restoreCleaningRodAttachment)");
		StringAssert.Contains(source, "RestoreToolAttachment(loader, ramrod, restoreRamrodAttachment)");
		StringAssert.Contains(source, "RestoreToolAttachment(actor, ramrod, restoreToolAttachment)");
		StringAssert.Contains(source, "ComponentItemTransfer.ContainPrepared(item, Parent");
		StringAssert.Contains(transfer, "CommandExecutionScope.TryContinue() && IsDetached(item)");
		StringAssert.Contains(source, "IsReadied || !IsLoaded");
		StringAssert.Contains(source, "stone.IsA(_prototype.IgnitionSourceTag)");
		var prototypeSource = ReadSource("MudSharpCore", "GameItems", "Prototypes",
			"MusketGameItemComponentProto.cs");
		StringAssert.Contains(prototypeSource, "null, 1, originalReference: \"ball\"");
		StringAssert.Contains(prototypeSource, "null, 1, originalReference: \"wad\"");
		StringAssert.Contains(prototypeSource, "null, 1, originalReference: \"cartridge\"");
		StringAssert.Contains(prototypeSource, "null, 1, originalReference: \"matchcord\"");
		StringAssert.Contains(prototypeSource, "useRetrievedItemAsResult: true");
		var inventoryPlanSource = ReadSource("MudSharpCore", "GameItems", "Inventory", "Plans",
			"InventoryPlanTemplate.cs");
		StringAssert.Contains(inventoryPlanSource, "UseRetrievedItemAsResult");
		StringAssert.Contains(inventoryPlanSource, "PrimaryTarget = gottenItem");
		StringAssert.Contains(inventoryPlanSource, "actor.Body.Get(item, quantity, null, silent,");
	}

	[TestMethod]
	public void AttachCommand_RoutesBeltableMusketToolsToTheCompatibleAttachmentSlot()
	{
		var source = ReadSource("MudSharpCore", "Commands", "Modules", "ManipulationModule.cs");

		StringAssert.Contains(source, "actor.TargetItem(ss.PeekSpeech())?.GetItemType<MusketGameItemComponent>()");
		StringAssert.Contains(source, "musket.CanAttachBeltable(targetAsBeltable) == IBeltCanAttachBeltableResult.NotValidType");
		Assert.IsTrue(source.IndexOf("ss.PeekSpeech()", StringComparison.Ordinal) <
		              source.IndexOf("musket.TryInstallIgnitionStone", StringComparison.Ordinal));
	}

	[TestMethod]
	public void ArtilleryLoading_PersistsEveryChargeSidePhysicalItem()
	{
		var source = ReadSource("MudSharpCore", "GameItems", "Components", "ArtilleryPieceGameItemComponent.cs");

		StringAssert.Contains(source, "_powderCharge");
		StringAssert.Contains(source, "_wad");
		StringAssert.Contains(source, "_primerCharge");
		StringAssert.Contains(source, "_fuse");
		StringAssert.Contains(source, "CreateStagePlan(loader)");
		StringAssert.Contains(source, "ComponentItemTransfer.TakeByWeight(loader, powderSource");
		StringAssert.Contains(source, "ComponentItemTransfer.TakeByWeight(loader, primerSource");
		StringAssert.Contains(source, "CharacterState.Able.HasFlag(actor.State)");
		StringAssert.Contains(source, "CreateTaggedPlan(actor, _prototype.LinstockTag, \"linstock\")");
		StringAssert.Contains(source, "linstockPlan?.FinalisePlan()");
		StringAssert.Contains(source, "int quantity = 1");
		StringAssert.Contains(source, "reference, 0)");
		StringAssert.Contains(source, "UseRetrievedItemAsResult = quantity == 1");
		StringAssert.Contains(source, "firingTarget ?? Parent");
	}

	[TestMethod]
	public void FireIntoAir_ClearsOutOfCombatAimAfterDischarge()
	{
		var source = ReadSource("MudSharpCore", "Commands", "Modules", "CombatModule.cs");
		var airFire = source.IndexOf("aiming.Aim.Weapon.Fire(actor, null", StringComparison.Ordinal);
		Assert.IsTrue(airFire >= 0);
		var cleanup = source.IndexOf("actor.RemoveEffect(aiming, true);", airFire, StringComparison.Ordinal);
		Assert.IsTrue(cleanup > airFire);
		var returnStatement = source.IndexOf("return;", airFire, StringComparison.Ordinal);
		Assert.IsTrue(returnStatement > cleanup);
	}

	[TestMethod]
	public void TimedMusketLoading_BlocksOverlappingCommandsAndMovement()
	{
		var weapon = new Mock<IRangedWeapon>();
		weapon.SetupGet(x => x.Parent).Returns(Mock.Of<IGameItem>());
		var loading = new LoadingMusket(Mock.Of<ICharacter>(), weapon.Object, LoadMode.Normal);
		Assert.IsTrue(loading.IsBlockingEffect("general"));
		Assert.IsTrue(loading.IsBlockingEffect("movement"));
	}

	private static string ReadSource(params string[] parts)
	{
		return File.ReadAllText(Path.GetFullPath(Path.Combine(
			AppContext.BaseDirectory,
			"..", "..", "..", "..",
			Path.Combine(parts))));
	}
}
