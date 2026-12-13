#nullable enable
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private CharacterAction? _observedActivity;
	private NpcEmbodiedIntentEffect? ActivityOwner => _ai.UsesPlanning ? NpcEmbodiedIntentEffect.For(_npc, _ai.Id) : null;

	private void TrackActivity(string name, CharacterAction action) =>
		ActivityOwner?.BeginActivity(name, DateTime.UtcNow, action);

	private void FinishActivity(CharacterAction action, string result) => ActivityOwner?.EndActivity(action, result);

	private bool CanStopActivity() => _observedActivity is not null && _npc.Movement is null &&
		ActivityOwner is { StoppableActivity: { } action, Activity: { State: "running" } active } &&
		ReferenceEquals(action, _observedActivity) && _ai.EmbodiedTools.Contains(active.Tool);

	private NpcToolOutcome StopActivity()
	{
		if (!CanStopActivity() || ActivityOwner is not { } intent || _observedActivity is not { } action ||
		    !CommandExecutionAuthority.IsCurrent(_npc, false) ||
		    !NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, "stop_activity", _routine))
			return NpcToolOutcome.Refused("That activity is no longer yours to stop.");
		_npc.RemoveEffect(action, true);
		if (_npc.Effects.Contains(action)) return NpcToolOutcome.Refused("The activity is still underway.");
		intent.EndActivity(action, "You stopped the activity.", true);
		return NpcToolOutcome.Success("You stopped the activity.");
	}
}
