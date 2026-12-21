using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Work.Crafts.Tools;

#nullable enable

namespace MudSharp.Work.Crafts;

public partial class Craft
{
	// A hand tool may be needed several times. Accumulate actual usage across the proposed
	// phases, including tool speed and usage effects, before any item or stamina is spent.
	internal static bool CheckToolUsage(IReadOnlyList<(IGameItem Item, ICraftTool Tool)> tools,
		TimeSpan phaseLength, Dictionary<IGameItem, TimeSpan> spent, out IGameItem? exhausted)
	{
		exhausted = null;
		foreach (var (item, tool) in tools)
		{
			if (tool is not BaseTool native || !tool.UseToolDuration ||
			    item.GetItemType<IToolItem>() is not { } component) continue;
			var prior = spent.GetValueOrDefault(item);
			if (!native.TryGetUsage(item, phaseLength, out var usage) || usage > TimeSpan.MaxValue - prior ||
			    !component.CanUseTool(native.UsageTag, prior + usage))
			{
				exhausted = item;
				return false;
			}

			spent[item] = prior + usage;
		}

		return true;
	}

	private IInventoryPlan PlanTools(ICharacter actor, bool failed, int phase, CraftEmploymentSelection? selection,
		Dictionary<IGameItem, TimeSpan> spent, out string? blocked)
	{
		blocked = null;
		var toolIds = (failed ? _craftToolUsageFailPhases : _craftToolUsagePhases)[phase];
		var excluded = new HashSet<IGameItem>(ReferenceEqualityComparer.Instance);
		while (true)
		{
			var template = new InventoryPlanTemplate(Gameworld, [
				new InventoryPlanPhaseTemplate(1,
					from toolId in toolIds
					let tool = _tools[toolId]
					let accepts = tool.EvaluateToolFunction(this, phase)
					select InventoryPlanAction.LoadAction(Gameworld, tool.DesiredState, 0, 0,
						item => !excluded.Contains(item) && accepts(item) &&
						        CraftEmploymentSelection.PermitsTool(actor, tool, phase, item, selection),
						null, 1, tool.ToolFitness, true, tool))]);
			var plan = template.CreatePlan(actor);
			if (plan.PlanIsFeasible() != InventoryPlanFeasibility.Feasible)
			{
				if (excluded.Count != 0)
				{
					blocked = "The available tools do not have enough durability to finish the planned work.";
				}

				return plan;
			}
			var targets = plan.ScoutAllTargets()
			                  .Where(x => x.PrimaryTarget is not null && x.OriginalReference is ICraftTool)
			                  .Select(x => (Item: x.PrimaryTarget, Tool: (ICraftTool)x.OriginalReference)).ToList();
			var seconds = _craftPhases[phase - 1].PhaseLengthInSeconds;
			foreach (var (item, tool) in targets) seconds *= tool.PhaseLengthMultiplier(item);
			if (!TryGetPhaseLength(seconds, out var duration))
			{
				blocked = "The selected tools would give this phase an invalid duration.";
				return plan;
			}
			var proposed = new Dictionary<IGameItem, TimeSpan>(spent, ReferenceEqualityComparer.Instance);
			if (CheckToolUsage(targets, duration, proposed, out var exhausted))
			{
				foreach (var (item, amount) in proposed) spent[item] = amount;
				return plan;
			}

			// Try a spare before failing this job. An exact reservation is never silently substituted.
			if (exhausted is null || !excluded.Add(exhausted))
			{
				blocked = "The selected tool cannot complete this phase.";
				return plan;
			}
		}
	}
}
