#nullable enable

using System.IO;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.Work.Projects;
using MudSharp.Work.Projects.MaterialRequirements;

namespace MudSharp.Work.Agriculture;

/// <summary>Project-local requirements. Never change the shared phase or its cached inventory plan.</summary>
internal sealed record AgricultureProjectSizing(double LabourScale, AgricultureSeedStock? Seed)
{
	internal static bool TryCreate(AgriculturePlot? plot, IAgricultureOperation operation, IFrameworkItem? target,
		out string definition, out string reason)
	{
		reason = string.Empty;
		var root = new XElement("Context");
		definition = root.ToString();
		if (plot is null) return true;

		var sizing = new XElement("PlotWork", new XAttribute("labour", plot.LabourScale));
		if (plot.CropScale != 1 && operation.OperationType is AgricultureOperationType.Sow or AgricultureOperationType.PlantOrchard)
		{
			if (target is not IAgricultureCropDefinition crop || crop.SeedRequirements.Count != 1)
			{
				reason = "This plot requires a crop with one planting stock definition.";
				return false;
			}

			var stock = crop.SeedRequirements.Single();
			var material = crop.Gameworld.Materials.GetByIdOrName(stock.MaterialName, false);
			var tag = string.IsNullOrWhiteSpace(stock.TagName) ? null : crop.Gameworld.Tags.GetByIdOrName(stock.TagName, false);
			var matching = operation.Project.Phases.SelectMany(x => x.MaterialRequirements)
				.OfType<CommodityTagProjectMaterial>()
				.Where(x => x.IsMandatoryForProjectCompletion && x.RequiredMaterialTag is not null &&
				            material?.IsA(x.RequiredMaterialTag) == true &&
				            (tag is null ? x.RequiredTag is null : x.RequiredTag is not null && tag.IsA(x.RequiredTag)))
				.ToList();
			if (material is null || tag is null && !string.IsNullOrWhiteSpace(stock.TagName) ||
			    matching.Count != 1 || !double.IsFinite(stock.BaseWeight) || stock.BaseWeight <= 0)
			{
				reason = "The planting stock does not match a single mandatory seed requirement for that project.";
				return false;
			}

			sizing.Add(new AgricultureSeedStock(matching[0].Id, material.Id, tag?.Id,
				SeedWeight(stock, plot.CropScale)).Save());
		}

		root.Add(sizing);
		definition = root.ToString();
		return true;
	}

	internal static double SeedWeight(AgricultureCommodityYield stock, double scale) =>
		Math.Max(1, Math.Ceiling(stock.BaseWeight * scale));

	internal static AgricultureProjectSizing? Load(string? definition)
	{
		if (string.IsNullOrWhiteSpace(definition)) return null;
		var sizing = AgricultureXmlExtensions.RootOrDefault(definition, "Context").Element("PlotWork");
		if (sizing is null) return null;
		var labour = (double?)sizing.Attribute("labour") ?? 0;
		if (!AgriculturePlot.ValidScale(labour)) throw new InvalidDataException("Invalid plot labour scale.");
		return new AgricultureProjectSizing(labour, AgricultureSeedStock.Load(sizing.Element("Seed")));
	}
}

internal sealed record AgricultureSeedStock(long RequirementId, long MaterialId, long? TagId, double Weight)
{
	internal XElement Save() => new("Seed", new XAttribute("requirement", RequirementId),
		new XAttribute("material", MaterialId), TagId is { } tag ? new XAttribute("tag", tag) : null,
		new XAttribute("weight", Weight));

	internal static AgricultureSeedStock? Load(XElement? element)
	{
		if (element is null) return null;
		var seed = new AgricultureSeedStock((long?)element.Attribute("requirement") ?? 0,
			(long?)element.Attribute("material") ?? 0, (long?)element.Attribute("tag"),
			(double?)element.Attribute("weight") ?? 0);
		if (seed.RequirementId <= 0 || seed.MaterialId <= 0 || seed.TagId is <= 0 ||
		    !double.IsFinite(seed.Weight) || seed.Weight <= 0)
			throw new InvalidDataException("Invalid plot planting stock.");
		return seed;
	}

	internal bool Accepts(IGameItem item, CommodityTagProjectMaterial requirement) =>
		item.GetItemType<ICommodity>() is { } commodity && commodity.Material.Id == MaterialId &&
		commodity.Tag?.Id == TagId && item.Quality >= requirement.MinimumQuality &&
		requirement.CharacteristicRequirements.Matches(commodity) && double.IsFinite(commodity.Weight) && commodity.Weight > 0;

	internal string Describe(ICharacter actor)
	{
		var world = actor.Gameworld;
		var tag = TagId is { } id ? $" ({world.Tags.Get(id)?.Name})" : string.Empty;
		return $"{world.UnitManager.DescribeExact(Weight, UnitType.Mass, actor)} of {world.Materials.Get(MaterialId)?.Name}{tag}";
	}
}
