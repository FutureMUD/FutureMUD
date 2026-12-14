using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Units;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Magic;

#nullable enable

namespace MudSharp_Unit_Tests;

[TestClass]
public class ApothecaryRemedyTests
{
	private sealed class ShopItem
	{
		public readonly Mock<IFuturemud> World = new();
		public readonly Mock<IGameItem> Parent = new();
		public readonly Mock<ICharacter> Customer = new();
		public readonly Mock<IBody> Body = new();
		public readonly IBodypart Part = Mock.Of<IBodypart>();
		public readonly Mock<IDrug> Drug = new();

		public ShopItem()
		{
			Drug.SetupGet(x => x.Id).Returns(36);
			World.SetupGet(x => x.Drugs).Returns(new All<IDrug> { Drug.Object });
			World.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
			World.SetupGet(x => x.MagicalSubstances).Returns(new All<IMagicalSubstance>());
			World.SetupGet(x => x.UnitManager).Returns(Mock.Of<IUnitManager>(x => x.BaseWeightToKilograms == 0.001));
			World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			Parent.SetupGet(x => x.Gameworld).Returns(World.Object);
			Parent.SetupGet(x => x.Prototype).Returns(Mock.Of<IGameItemProto>(x => x.Id == 81));
			Customer.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
			Customer.SetupGet(x => x.Body).Returns(Body.Object);
			Customer.Setup(x => x.ColocatedWith(It.IsAny<IPerceivable>())).Returns(true);
			Customer.Setup(x => x.CanManipulateItem(Parent.Object)).Returns((true, string.Empty));
			var hand = Mock.Of<IGrab>();
			Body.SetupGet(x => x.HoldLocs).Returns([hand]);
			Body.Setup(x => x.CanUseBodypart(hand)).Returns(CanUseBodypartResult.CanUse);
			Body.SetupGet(x => x.Actor).Returns(Customer.Object);
			Body.SetupGet(x => x.Gameworld).Returns(World.Object);
			Body.SetupGet(x => x.Bodyparts).Returns([Part]);
			Body.Setup(x => x.WornItemsProfilesFor(Part)).Returns([]);
		}
	}

	private static MudSharp.Models.GameItemComponentProto Model(string type, string definition) => new()
	{
		Id = 11, Name = type, Type = type, Definition = definition,
		EditableItem = new MudSharp.Models.EditableItem { RevisionNumber = 1, RevisionStatus = 4 }
	};

	private sealed class CreamProto(IFuturemud world) : TopicalCreamGameItemComponentProto(Model("TopicalCream",
		"""<Definition><TotalGrams>10</TotalGrams><Drugs><Drug id="36" grams="0.1" absorption="0.5"/></Drugs></Definition>"""), world);

	private sealed class Jar(TopicalCreamGameItemComponentProto proto, IGameItem item, string xml)
		: TopicalCreamGameItemComponent(new MudSharp.Models.GameItemComponent { Id = 5, Definition = xml }, proto, item)
	{
		public string SaveDefinition() => SaveToXml();
	}

	private sealed class PillProto(IFuturemud world) : PillGameItemComponentProto(Model("Pill",
		"<Definition><Drug>36</Drug><GramsPerPill>0.025</GramsPerPill></Definition>"), world);

	[TestMethod]
	public void MoonleafJar_QueuesOnlyAppliedTouchDoseAndReloadsTheRemainder()
	{
		var item = new ShopItem();
		var proto = new CreamProto(item.World.Object);
		var jar = new Jar(proto, item.Parent.Object, """<Definition Grams="10"/>""");
		jar.Apply(item.Body.Object, item.Part, 1.0, item.Customer.Object);
		item.Body.Verify(x => x.Dose(item.Drug.Object, DrugVector.Touched, 0.05), Times.Once);
		item.Parent.Verify(x => x.Delete(), Times.Never);

		var reloaded = new Jar(proto, item.Parent.Object, jar.SaveDefinition());
		Assert.AreEqual(9.0, reloaded.GramsRemaining);
		reloaded.Apply(item.Body.Object, item.Part, 20.0, item.Customer.Object);
		item.Body.Verify(x => x.Dose(item.Drug.Object, DrugVector.Touched, 0.45), Times.Once);
		item.Body.Verify(x => x.Dose(It.IsAny<IDrug>(), It.IsAny<DrugVector>(), It.IsAny<double>()), Times.Exactly(2));
		item.Parent.Verify(x => x.Delete(), Times.Once);
	}

	[TestMethod]
	[DataRow(true, false)]
	[DataRow(false, false)]
	[DataRow(true, true)]
	public void MothberryRemedy_OnlySuppressesItsConfiguredTargetWithoutErasingEitherDose(bool match, bool reverse)
	{
		var blight = Mock.Of<IDrug>(x => x.Id == 37 && x.DrugTypes == new[] { DrugType.Nausea });
		var other = Mock.Of<IDrug>(x => x.Id == 39 && x.DrugTypes == new[] { DrugType.Nausea });
		var relief = Mock.Of<IDrug>(x => x.Id == 36 && x.DrugTypes == new[] { DrugType.Analgesic });
		var remedy = new Mock<IDrug>();
		remedy.SetupGet(x => x.Id).Returns(38);
		remedy.SetupGet(x => x.DrugTypes).Returns([DrugType.NeutraliseSpecificDrug]);
		remedy.Setup(x => x.IntensityForType(DrugType.NeutraliseSpecificDrug)).Returns(1.0);
		remedy.Setup(x => x.AdditionalInfoFor<NeutraliseSpecificDrugAdditionalInfo>(DrugType.NeutraliseSpecificDrug))
			.Returns(new NeutraliseSpecificDrugAdditionalInfo { NeutralisedIds = [match ? 37L : 39L] });
		var drugs = new All<IDrug> { blight, other, relief, remedy.Object };
		var doses = new List<DrugDosage>
		{
			new() { Drug = blight, Grams = 0.025 },
			new() { Drug = other, Grams = 0.025 },
			new() { Drug = relief, Grams = 0.05 },
			new() { Drug = remedy.Object, Grams = 0.025 }
		};
		if (reverse) doses.Reverse();

		var effective = MudSharp.Body.Implementations.Body.EffectiveDrugGrams(doses, drugs);
		Assert.AreEqual(match ? 0.0 : 0.025, effective[blight]);
		Assert.AreEqual(match ? 0.025 : 0.0, effective[other]);
		Assert.AreEqual(0.05, effective[relief]);
		Assert.AreEqual(0.025, doses.Single(x => x.Drug.Id == blight.Id).Grams);
	}

	[TestMethod]
	[DataRow("en-AU")]
	[DataRow("de-DE")]
	public void MothberryPill_SwallowsOneSavedDoseRegardlessOfServerCulture(string serverCulture)
	{
		var previous = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(serverCulture);
			var item = new ShopItem();
			var pill = new PillGameItemComponent(new PillProto(item.World.Object), item.Parent.Object, true);
			pill.Swallow(item.Body.Object);
			item.Body.Verify(x => x.Dose(item.Drug.Object, DrugVector.Ingested, 0.025), Times.Once);
			item.Parent.Verify(x => x.Delete(), Times.Once);
		}
		finally
		{
			CultureInfo.CurrentCulture = previous;
		}
	}
}
