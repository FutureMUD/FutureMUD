#nullable enable

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Property;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Work;
using MudSharp.Work.Agriculture;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.ConcreteTypes;
using MudSharp.Work.Projects.MaterialRequirements;

namespace MudSharp_Unit_Tests;

[TestClass]
public class AgriculturePlotTests
{
	[TestMethod]
	public void Plot_RoundTripsSiteLimitsAndRejectsInvalidOrUnboundedProfiles()
	{
		var plot = AgriculturePlot.Load(XElement.Parse(
			"<Plot cropScale='0.01' labourScale='0.1' crops='1,4' operations='1,3' herd='7' capacity='4' job='9' dryLoss='1'><Planting crop='1' seasons='2,3'/></Plot>"))!;
		var read = AgriculturePlot.Load(XElement.Parse(plot.Save().ToString()))!;
		Assert.AreEqual(0.01, read.CropScale);
		Assert.AreEqual(0.1, read.LabourScale);
		Assert.AreEqual(1, read.DryLoss);
		Assert.AreEqual(9L, read.JobId);
		CollectionAssert.AreEqual(new long[] { 2, 3 }, read.Planting![1].ToArray());
		Assert.IsNotNull(read.Restriction(Mock.Of<IAgricultureOperation>(x => x.Id == 2), null));
		var herd = Mock.Of<IAgricultureHerdDefinition>(x => x.Id == 7);
		Assert.IsNull(read.StockRestriction(herd, 2, 2));
		Assert.IsNotNull(read.StockRestriction(herd, 2, 3));
		Assert.IsNotNull(read.StockRestriction(Mock.Of<IAgricultureHerdDefinition>(x => x.Id == 6), 0, 1));
		Assert.IsNull(AgriculturePlot.Load(null));
		foreach (var bad in new[] { "cropScale='NaN'", "labourScale='0'", "herd='7'", "capacity='4'",
			         "job='0'", "dryLoss='0'", "crops='0'", "cropScale='1.1'" })
			Assert.Throws<InvalidDataException>(() => AgriculturePlot.Load(XElement.Parse($"<Plot {bad}/>")));
	}

	[TestMethod]
	public void Employment_RequiresCurrentListingAndControlOfTheProperty()
	{
		var clan = Mock.Of<IClan>(x => x.Id == 10 && x.FrameworkItemType == "Clan");
		var owner = new Mock<IPropertyOwner>();
		owner.SetupGet(x => x.OwnerId).Returns(10L);
		owner.SetupGet(x => x.OwnerFrameworkItemType).Returns("Clan");
		owner.SetupGet(x => x.ShareOfOwnership).Returns(1.0m);
		var title = new Mock<IProperty>();
		title.SetupGet(x => x.PropertyOwners).Returns([owner.Object]);
		var listing = Mock.Of<IJobListing>(x => x.Id == 20 && x.Employer == clan);
		var job = new Mock<IActiveJob>();
		job.SetupGet(x => x.Listing).Returns(listing);
		var worker = new Mock<ICharacter>();
		worker.SetupGet(x => x.ActiveJobs).Returns([job.Object]);
		var plot = new AgriculturePlot(JobId: 20);
		Assert.AreSame(clan, plot.Employer(worker.Object, title.Object));
		Assert.IsNull((plot with { JobId = 21 }).Employer(worker.Object, title.Object));
		owner.SetupGet(x => x.OwnerFrameworkItemType).Returns("Character");
		Assert.IsNull(plot.Employer(worker.Object, title.Object));
		owner.SetupGet(x => x.OwnerFrameworkItemType).Returns("Clan");
		title.SetupGet(x => x.Lease).Returns(Mock.Of<IPropertyLease>(x => x.Leaseholder == worker.Object));
		Assert.IsNull(plot.Employer(worker.Object, title.Object));
		title.SetupGet(x => x.Lease).Returns(Mock.Of<IPropertyLease>(x => x.Leaseholder == clan));
		Assert.AreSame(clan, plot.Employer(worker.Object, title.Object));
		job.SetupGet(x => x.IsJobComplete).Returns(true);
		Assert.IsNull(plot.Employer(worker.Object, title.Object));
	}

	[TestMethod]
	public void ReservedSeeds_AreNotProduceAndCanStillBeRequestedExplicitly()
	{
		var world = new Mock<IFuturemud>();
		var seed = Mock.Of<ITag>(x => x.Id == 1);
		var harvest = Mock.Of<ITag>(x => x.Id == 2);
		var subset = Mock.Of<ITag>(x => x.Id == 3);
		Mock.Get(seed).Setup(x => x.IsA(seed)).Returns(true);
		Mock.Get(subset).Setup(x => x.IsA(seed)).Returns(true);
		var tags = new All<ITag>();
		tags.Add(seed);
		world.SetupGet(x => x.Tags).Returns(tags);
		Assert.IsTrue(CommoditySupply.AcceptsTag(world.Object, null, seed));
		world.Setup(x => x.GetStaticLong("ReservedPlantingStockTag")).Returns(1);
		Assert.IsTrue(CommoditySupply.AcceptsTag(world.Object, null, harvest));
		Assert.IsTrue(CommoditySupply.AcceptsTag(world.Object, null, null));
		Assert.IsFalse(CommoditySupply.AcceptsTag(world.Object, null, seed));
		Assert.IsFalse(CommoditySupply.AcceptsTag(world.Object, null, subset));
		Assert.IsFalse(CommoditySupply.AcceptsTag(world.Object, seed, harvest));
		Assert.IsTrue(CommoditySupply.AcceptsTag(world.Object, seed, seed));
		Assert.IsTrue(CommoditySupply.AcceptsTag(world.Object, seed, subset));
	}

	private sealed class Local(IProject definition, string context) : ActiveLocalProject(definition,
		Mock.Of<ICharacter>(x => x.Id == 5 && x.Location == Mock.Of<IRoom>(r => r.Id == 2)),
		new MudSharp.Models.AgricultureProjectContext { Definition = context });

	[TestMethod]
	public void Sowing_ScalesOnlyTheSelectedStockAndKeepsConcurrentProjectsIndependent()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var seed = Mock.Of<ITag>(x => x.Id == 1 && x.Name == "Seeds");
		Mock.Get(seed).Setup(x => x.IsA(seed)).Returns(true);
		var category = Mock.Of<ITag>(x => x.Id == 2 && x.Name == "Plantable");
		var tags = new All<ITag>();
		tags.Add(seed);
		tags.Add(category);
		world.SetupGet(x => x.Tags).Returns(tags);
		var material = Mock.Of<ISolid>(x => x.Id == 3 && x.Name == "rye");
		Mock.Get(material).SetupGet(x => x.Names).Returns(["rye"]);
		Mock.Get(material).Setup(x => x.IsA(category)).Returns(true);
		var materials = new All<ISolid>();
		materials.Add(material);
		world.SetupGet(x => x.Materials).Returns(materials);
		var requirement = new CommodityTagProjectMaterial(new MudSharp.Models.ProjectMaterialRequirement
		{
			Id = 4, Name = "Planting stock", IsMandatoryForProjectCompletion = true,
			Definition = "<Material><MaterialTag>2</MaterialTag><Tag>1</Tag><Amount>10000</Amount></Material>"
		}, world.Object);
		var phase = new Mock<IProjectPhase>();
		phase.SetupGet(x => x.MaterialRequirements).Returns([requirement]);
		var template = new Mock<IProject>();
		template.SetupGet(x => x.Gameworld).Returns(world.Object);
		template.SetupGet(x => x.Phases).Returns([phase.Object]);
		var operation = Mock.Of<IAgricultureOperation>(x => x.Project == template.Object && x.OperationType == AgricultureOperationType.Sow);
		var crop = new Mock<IAgricultureCropDefinition>();
		crop.SetupGet(x => x.Gameworld).Returns(world.Object);
		crop.SetupGet(x => x.SeedRequirements).Returns([new AgricultureCommodityYield("rye", 2500, "Seeds")]);
		var plot = new AgriculturePlot(0.01, 0.05);
		Assert.IsTrue(AgricultureProjectSizing.TryCreate(plot, operation, crop.Object, out var saved, out var reason), reason);
		var local = new Local(template.Object, saved);
		var full = new Local(template.Object, "<Context/>");
		var labour = Mock.Of<IProjectLabourRequirement>(x => x.TotalProgressRequired == 40);
		Assert.AreEqual(2.0, local.RequiredLabour(labour));
		Assert.AreEqual(40.0, full.RequiredLabour(labour));
		Assert.AreEqual(25.0, local.RequiredQuantity(requirement));
		Assert.AreEqual(10000.0, full.RequiredQuantity(requirement));
		Assert.AreEqual(10000.0, requirement.QuantityRequired);
		var pile = new Mock<ICommodity>();
		pile.SetupGet(x => x.Material).Returns(material);
		pile.SetupGet(x => x.Tag).Returns(seed);
		var item = new Mock<IGameItem>();
		pile.SetupGet(x => x.Weight).Returns(8);
		item.SetupGet(x => x.Weight).Returns(10); // surface liquid must not count as seed
		item.Setup(x => x.GetItemType<ICommodity>()).Returns(pile.Object);
		item.Setup(x => x.DropsWholeByWeight(25)).Returns(true);
		var stock = local.PlantingStock(requirement)!;
		Assert.IsTrue(stock.Accepts(item.Object, requirement));
		Assert.AreEqual(8.0, requirement.QuantitySuppliedByItem(item.Object, local));
		pile.SetupGet(x => x.Tag).Returns((ITag?)null);
		Assert.IsFalse(stock.Accepts(item.Object, requirement));
		pile.SetupGet(x => x.Tag).Returns(seed);
		pile.SetupGet(x => x.Material).Returns(Mock.Of<ISolid>(x => x.Id == 5));
		Assert.IsFalse(stock.Accepts(item.Object, requirement));
		phase.SetupGet(x => x.MaterialRequirements).Returns([]);
		Assert.IsFalse(AgricultureProjectSizing.TryCreate(plot, operation, crop.Object, out _, out _));
	}
}
