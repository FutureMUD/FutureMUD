#nullable enable

using MudSharp.GameItems.Inventory;
using MudSharp.Work.Agriculture;
using MudSharp.Work.Projects.ConcreteTypes;
using MudSharp.Work.Projects.MaterialRequirements;

namespace MudSharp.Work.Projects;

internal static class ActiveProjectRequirements
{
	internal static double RequiredLabour(this IActiveProject project, IProjectLabourRequirement labour,
		bool display = false)
	{
		var total = display ? labour.TotalProgressRequiredForDisplay : labour.TotalProgressRequired;
		return project is ActiveProject { PlotSizing: { } plot } ? total * plot.LabourScale : total;
	}

	internal static AgricultureSeedStock? PlantingStock(this IActiveProject project, IProjectMaterialRequirement material) =>
		project is ActiveProject { PlotSizing.Seed: { } seed } && seed.RequirementId == material.Id ? seed : null;

	internal static double RequiredQuantity(this IActiveProject project, IProjectMaterialRequirement material) =>
		project.PlantingStock(material)?.Weight ?? material.QuantityRequired;

	internal static IInventoryPlan SupplyPlan(this IActiveProject project, IProjectMaterialRequirement material,
		ICharacter actor) =>
		project.PlantingStock(material) is { } seed && material is CommodityTagProjectMaterial commodity
			? commodity.SeedPlan(actor, seed)
			: material.GetPlanForCharacter(actor);
}
