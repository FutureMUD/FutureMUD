#nullable enable
using MudSharp.Commands.Modules;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private sealed record Vessel(Target Target, ILiquidContainer Container);
	private sealed record FillOption(Vessel Into, Vessel From, LiquidMixture Liquid, double Volume, double Capacity);
	private readonly Dictionary<string, FillOption> _fills = new(StringComparer.Ordinal);

	private void ObserveFill()
	{
		if (!FreeToAct("fill", true)) return;
		var vessels = _targets.Values
			.Where(x => x.Kind == "item" && x.Context is "held" or "room")
			.Select(x => new { Target = x, Container = ((IGameItem)x.Entity).GetItemType<ILiquidContainer>() })
			.Where(x => x.Container is { IsOpen: true, OwnsLiquidMixture: true })
			.Select(x => new Vessel(x.Target, x.Container!))
			.Where(AvailableVessel)
			.ToArray();
		foreach (var into in vessels.Where(v => v.Target.Context == "held" && v.Container is IPreparedLiquidContainer &&
		                                 v.Container.LiquidMixture?.IsEmpty != false))
		{
			var capacity = into.Container.LiquidCapacity;
			if (!double.IsFinite(capacity) || capacity <= 0) continue;
			foreach (var from in vessels)
			{
				if (!OrdinarySource(from.Container) || ReferenceEquals(from.Container, into.Container) ||
				    from.Container.LiquidMixture is not { IsEmpty: false } liquid ||
				    !double.IsFinite(liquid.TotalVolume) || liquid.TotalVolume <= 0) continue;
				_fills.Add($"{_scope}-{++_nextHandle}", new(into, from, liquid, liquid.TotalVolume, capacity));
				if (_fills.Count >= (_routine ? 4 : 12)) return;
			}
		}
	}

	private object? FillView() => _fills.Count == 0 ? null : _fills.Select(x => new
	{
		handle = x.Key, vessel = x.Value.Into.Target.Handle, source = x.Value.From.Target.Handle,
		appearance = Bound(x.Value.Liquid.LiquidDescription)
	}).ToArray();

	private bool AvailableVessel(Vessel vessel)
	{
		var item = vessel.Container.Parent;
		return ReferenceEquals(item, vessel.Target.Entity) && vessel.Container.IsOpen && vessel.Container.OwnsLiquidMixture &&
			ReferenceEquals(item.GetItemType<ILiquidContainer>(), vessel.Container) && StillInPlace(vessel.Target, item) &&
			_npc.CanManipulateItem(item).Truth;
	}

	// Removing from a scripted vessel can run a quantity prog between the two native
	// inventory writes. Only offer sources whose draw does not have that callback.
	private static bool OrdinarySource(ILiquidContainer source) =>
		source is WaterSourceGameItemComponent ||
		source is IPreparedLiquidContainer && source.Prototype is not LiquidContainerGameItemComponentProto { AdjustQuantityProg: not null };

	private bool CanFill(FillOption option) => FreeToAct("fill", true) && OrdinarySource(option.From.Container) &&
		AvailableVessel(option.Into) && AvailableVessel(option.From) &&
		option.Into.Container.LiquidMixture?.IsEmpty != false && option.Into.Container.LiquidCapacity == option.Capacity &&
		ReferenceEquals(option.From.Container.LiquidMixture, option.Liquid) && option.Liquid.TotalVolume == option.Volume;

	private IEnumerable<string> FillTargets() => _fills.Where(x => CanFill(x.Value)).Select(x => x.Key);

	private NpcToolOutcome Fill(string handle)
	{
		var option = _fills[handle];
		bool Authorised() => CanControlHere() && CanFill(option) &&
			NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, "fill", _routine) && CommandExecutionAuthority.IsCurrent(_npc, false);
		if (!Authorised()) return NpcToolOutcome.Refused("The vessel or source changed.");
		var amount = Math.Min(option.Volume, option.Capacity);
		ManipulationModule.FillVessel(_npc, option.Into.Container, option.From.Container, amount, stillAvailable: Authorised);
		return option.Into.Container.LiquidMixture is { IsEmpty: false } && option.Liquid.TotalVolume < option.Volume
			? NpcToolOutcome.Success("You transferred liquid into the held vessel.")
			: NpcToolOutcome.Refused("The transfer could not be confirmed. Check both vessels.");
	}
}
