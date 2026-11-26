#nullable enable
using MudSharp.Body.Needs;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	internal static object? PerceivedNeeds(ICharacter npc)
	{
		if (npc.NeedsModel is not { NeedsSave: true } needs) return null;
		var status = needs.Status;
		return new
		{
			hunger = (status & NeedsResult.HungerOnly).Describe(),
			thirst = needs.ModelName == ActiveNoThirstNeedsModel.ModelNameValue ? null : (status & NeedsResult.ThirstOnly).Describe()
		};
	}

	private bool CanConsumeHere(IGameItem item) => NpcCanReachItem(item) && _npc.Movement is null &&
		!_npc.Effects.Any(x => x.IsBlockingEffect("general"));

	private bool CanConsumePortion(string tool, IGameItem item)
	{
		if (tool == "drink")
		{
			if (item.GetItemType<ILiquidContainer>() is not { IsOpen: true } vessel) return false;
			var sip = Sip(vessel);
			return double.IsFinite(sip) && sip > 0 && _npc.CanDrink(vessel, null, sip);
		}
		if (item.GetItemType<IEdible>() is { } food)
		{
			var bites = Math.Min(1.0, food.BitesRemaining);
			return double.IsFinite(bites) && bites > 0 &&
				_npc.CanEat(food, item.ContainedIn?.GetItemType<IContainer>(), null, bites);
		}
		return item.GetItemType<ICorpse>() is { RemainingEdibleWeight: > 0 } corpse &&
			_npc.Race.BiteWeight > 0 && _npc.CanEat(corpse, 1.0).Success;
	}

	private double Sip(ILiquidContainer vessel) =>
		Math.Min(NpcSurvivalAIHelpers.DrinkAmount(_npc), vessel.LiquidMixture?.TotalVolume ?? 0.0);

	private NpcToolOutcome ConsumePortion(string tool, Target target)
	{
		if (target.Entity is not IGameItem item || !CanConsumeHere(item) || !CanConsumePortion(tool, item))
			return NpcToolOutcome.Refused("You cannot consume that target here.");
		if (tool == "drink")
		{
			var vessel = item.GetItemType<ILiquidContainer>()!;
			return _npc.Drink(vessel, null, Sip(vessel), null)
				? NpcToolOutcome.Success("Took a drink.") : NpcToolOutcome.Refused("Unable to drink from that source.");
		}
		var ate = item.GetItemType<IEdible>() is { } food
			? _npc.Eat(food, item.ContainedIn?.GetItemType<IContainer>(), null, Math.Min(1.0, food.BitesRemaining), null)
			: _npc.Eat(item.GetItemType<ICorpse>()!, 1.0, null).Success;
		return ate ? NpcToolOutcome.Success("Ate one portion.") : NpcToolOutcome.Refused("Unable to take a bite.");
	}
}
