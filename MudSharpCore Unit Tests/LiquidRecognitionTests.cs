#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Character;
using MudSharp.Construction;
using System.Reflection;
using MudSharp.Form.Colour;
using MudSharp.Form.Shape;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

[TestClass]
public class LiquidRecognitionTests
{
	private sealed class VesselProto(IFuturemud world) : LiquidContainerGameItemComponentProto(
		new MudSharp.Models.GameItemComponentProto
		{
			Id = 90, Name = "test vessel", Type = "Liquid Container", Definition = "<Definition LiquidCapacity=\"100\" />",
			EditableItem = new MudSharp.Models.EditableItem { RevisionNumber = 1, RevisionStatus = 4 }
		}, world);

	[TestMethod]
	public void Pour_ColourAndRecognitionSurviveMixAndReload_OpaqueBottleStaysClosed()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var expert = Mock.Of<ICharacter>();
		var novice = Mock.Of<ICharacter>();
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(expert)).Returns(true);
		rule.SetupGet(x => x.Short).Returns("{0} dusk dye");
		rule.SetupGet(x => x.Long).Returns("a sample of {0} dusk dye");
		var colour = Mock.Of<IColour>(x => x.Id == 3 && x.Name == "violet");
		var dye = Mock.Of<ILiquid>(x => x.Id == 1 && x.MaterialDescription == "{0} fluid" &&
			x.Description == "a {0} fluid" && x.DisplayColour == Telnet.Magenta && x.Recognition == rule.Object);
		var clear = Mock.Of<ILiquid>(x => x.Id == 2 && x.MaterialDescription == "clear fluid" &&
			x.Description == "a clear fluid" && x.DisplayColour == Telnet.White);
		world.Setup(x => x.Liquids.Get(1)).Returns(dye);
		world.Setup(x => x.Liquids.Get(2)).Returns(clear);
		world.Setup(x => x.Colours.Get(3)).Returns(colour);
		var proto = new VesselProto(world.Object) { Closable = true, Transparent = false };
		LiquidContainerGameItemComponent Bottle(string definition) => new(
			new MudSharp.Models.GameItemComponent { Definition = definition }, proto,
			Mock.Of<IGameItem>(x => x.Gameworld == world.Object));
		var source = Bottle("<Definition Open=\"true\" />");
		var target = Bottle("<Definition Open=\"true\" />");
		source.LiquidMixture = new LiquidMixture(new ColourLiquidInstance(dye, colour, 10), world.Object);
		target.LiquidMixture = new LiquidMixture(clear, 5, world.Object);
		Assert.IsTrue(source.DescriptionDecorator(DescriptionType.Contents));
		string View(LiquidContainerGameItemComponent bottle, ICharacter viewer) =>
			bottle.Decorate(viewer, "bottle", "a bottle", DescriptionType.Contents, false, PerceiveIgnoreFlags.None).StripANSIColour();
		StringAssert.Contains(View(source, novice), "a violet fluid");
		StringAssert.Contains(View(source, expert), "a sample of violet dusk dye");
		var echo = DummyPerceivable.ForLiquid(source.LiquidMixture);
		target.MergeLiquid(source.RemoveLiquidAmount(5, novice, "pour"), novice, "pour");
		Assert.AreEqual(5.0, source.LiquidVolume);
		Assert.AreEqual(10.0, target.LiquidVolume);
		var restored = Bottle(target.PreparedDefinition(target.LiquidMixture));
		StringAssert.Contains(View(restored, expert), "violet dusk dye");
		StringAssert.Contains(View(restored, novice), "violet fluid");
		StringAssert.Contains(View(restored, expert), "a clear fluid");
		Assert.AreEqual(10.0, restored.LiquidVolume);
		source.RemoveLiquidAmount(5, novice, "empty");
		StringAssert.Contains(echo.HowSeen(expert), "violet dusk dye");
		StringAssert.Contains(echo.HowSeen(novice), "violet fluid");
		var opaque = Bottle("<Definition Open=\"false\" />");
		opaque.LiquidMixture = restored.LiquidMixture;
		Assert.IsFalse(opaque.DescriptionDecorator(DescriptionType.Contents));
		Assert.IsFalse(opaque.DescriptionDecorator(DescriptionType.Short));
		rule.SetupGet(x => x.Short).Returns("dye {1} {");
		StringAssert.Contains(echo.HowSeen(expert), "dye {1} {");
	}

	[TestMethod]
	public void Describe_UsesCurrentViewerWithoutChangingMixture()
	{
		var trained = Mock.Of<IPerceiver>();
		var untrained = Mock.Of<IPerceiver>();
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(trained)).Returns(true);
		rule.SetupGet(x => x.Short).Returns("a violet preparation");
		rule.SetupGet(x => x.Long).Returns("a violet preparation with a silver sheen");
		var liquid = new Mock<ILiquid>();
		liquid.SetupGet(x => x.Recognition).Returns(rule.Object);
		liquid.SetupGet(x => x.MaterialDescription).Returns("a pale liquid");
		liquid.SetupGet(x => x.Description).Returns("a pale liquid");
		var mixture = new LiquidMixture(liquid.Object, 10, Mock.Of<IFuturemud>());

		Assert.AreEqual("a pale liquid", mixture.Describe(untrained, coloured: false));
		Assert.AreEqual("a violet preparation", mixture.Describe(trained, coloured: false));
		Assert.AreEqual("a violet preparation with a silver sheen", mixture.Describe(trained, longDescription: true, coloured: false));
		Assert.AreEqual("a pale liquid", mixture.Describe(untrained, coloured: false));
		Assert.AreEqual(10.0, mixture.TotalVolume);
	}

	[TestMethod]
	public void DescribeLiquidSurface_SameSpill_UsesEachObserverAndLeavesQuantityAlone()
	{
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticBool("PuddlesEnabled")).Returns(true);
		var room = new Room(Mock.Of<IRoom>(x => x.Gameworld == world.Object), -123);
		var state = (SurfaceLiquidState)typeof(Room)
			.GetMethod("GetOrCreateSurfaceState", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(room, [RoomLayer.GroundLevel, null])!;
		var expert = Mock.Of<ICharacter>();
		var novice = Mock.Of<ICharacter>();
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(expert)).Returns(true);
		rule.SetupGet(x => x.Short).Returns("dusk dye");
		var liquid = Mock.Of<ILiquid>(x => x.MaterialDescription == "violet fluid" && x.Recognition == rule.Object);
		state.AddLiquid(new LiquidMixture(liquid, 3, world.Object));

		string View(ICharacter viewer) => room.DescribeLiquidSurface(RoomLayer.GroundLevel, viewer, false);
		StringAssert.Contains(View(novice), "of violet fluid");
		StringAssert.Contains(View(expert), "of dusk dye");
		StringAssert.Contains(View(novice), "of violet fluid");
		Assert.AreEqual(3.0, state.LiquidVolume);
	}

	private sealed class GasVesselProto(IFuturemud world, bool visible) : GasContainerGameItemComponentProto(
		new MudSharp.Models.GameItemComponentProto
		{
			Id = 91, Name = "test canister", Type = "GasContainer",
			Definition = $"<Definition><MaximumGasCapacity>100</MaximumGasCapacity><ShowGasLevels>{visible}</ShowGasLevels></Definition>",
			EditableItem = new MudSharp.Models.EditableItem { RevisionNumber = 1, RevisionStatus = 4 }
		}, world);

	[TestMethod]
	public void GasContainer_RecognisedDetail_RequiresVisibleLevels()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var expert = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var novice = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(expert)).Returns(true);
		rule.SetupGet(x => x.Short).Returns("A rosy vapour.");
		var gas = Mock.Of<IGas>(x => x.Name == "diagnostic name" && x.Recognition == rule.Object);
		world.Setup(x => x.Gases.Get(1)).Returns(gas);
		string View(bool visible, ICharacter viewer)
		{
			var canister = new GasContainerGameItemComponent(
				new MudSharp.Models.GameItemComponent { Definition = "<Definition><Gas>1</Gas><GasVolume>50</GasVolume></Definition>" },
				new GasVesselProto(world.Object, visible), Mock.Of<IGameItem>(x => x.Gameworld == world.Object));
			return canister.Decorate(viewer, "canister", "a canister", DescriptionType.Full, false, PerceiveIgnoreFlags.None);
		}

		StringAssert.Contains(View(true, expert), "rosy vapour");
		Assert.IsFalse(View(false, expert).Contains("rosy vapour"));
		Assert.IsFalse(View(true, novice).Contains("rosy vapour"));
		Assert.IsFalse(View(true, novice).Contains("diagnostic name"));
	}

	[TestMethod]
	public void Describe_MissingRecognisedText_UsesOrdinaryDescription()
	{
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(It.IsAny<IPerceiver>())).Returns(true);
		var liquid = new Mock<ILiquid>();
		liquid.SetupGet(x => x.Recognition).Returns(rule.Object);
		liquid.SetupGet(x => x.MaterialDescription).Returns("a clear liquid");
		liquid.SetupGet(x => x.Description).Returns("a clear liquid");
		var mixture = new LiquidMixture(liquid.Object, 1, Mock.Of<IFuturemud>());
		Assert.AreEqual("a clear liquid", mixture.Describe(Mock.Of<IPerceiver>(), coloured: false));
		Assert.AreEqual("a clear liquid", mixture.Describe(Mock.Of<IPerceiver>(), longDescription: true, coloured: false));
	}
}
