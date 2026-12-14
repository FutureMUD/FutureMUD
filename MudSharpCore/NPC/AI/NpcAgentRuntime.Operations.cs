#nullable enable

using MudSharp.Accounts;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	internal static bool PrivateScene(ICharacter actor) =>
		actor.AffectedBy<NpcScenePrivacy>() ||
		actor.Location?.Characters.Any(x => x.IsPlayerCharacter && x.AffectedBy<NpcScenePrivacy>()) == true;

	internal static void SetScenePrivacy(ICharacter actor, bool enabled)
	{
		if (!actor.IsPlayerCharacter) return;
		var current = actor.EffectsOfType<NpcScenePrivacy>().FirstOrDefault();
		if ((current is not null) == enabled) return;
		if (enabled) actor.AddEffect(new NpcScenePrivacy(actor));
		else actor.RemoveEffect(current!);
		if (actor is MudSharp.Character.Character body) body.RequestInstanceEffectRefresh();
		else actor.EffectsChanged = true;
		if (enabled) SuspendScene(actor);
	}

	private static void SuspendScene(ICharacter actor)
	{
		if (actor.Location is null || actor.Gameworld is null || !Worlds.TryGetValue(actor.Gameworld, out var runtime)) return;
		// A native watch may have copied an observation into a different room.
		// Discard it there too, including coalesced turns and a later answer that
		// already incorporated the observation into its local context.
		var observers = runtime._territory.Where(p => p.Value.ObservedFrom(actor.Location.Id, actor.Id)).Select(p => p.Key);
		foreach (var npc in actor.Location.Characters.OfType<INPC>().Where(x => Definition(x) is not null)
			         .Cast<ICharacter>().Concat(observers).Distinct().ToArray())
		{
			NpcActionPermit.Revoke(npc);
			runtime.Discard(t => ReferenceEquals(t.Npc, npc), "Scene unavailable.");
			runtime._roomConversations.Remove(npc);
			runtime._territory.Remove(npc);
		}
		runtime.Discard(t => ReferenceEquals(t.Speaker, actor) || ReferenceEquals(t.Territory?.Visitor, actor) ||
			ReferenceEquals(t.MemoryVisitor, actor) || t.Territory?.WatchedPerson == actor.Id ||
			ReferenceEquals(t.Territory?.Watch?.RoomOwner, actor.Location), "Participant unavailable.");
	}

	internal static void ClearPrivateHistory(ICharacter npc)
	{
		var runtime = For(npc.Gameworld);
		Invalidate(npc);
		runtime._journals.Remove(npc);
		runtime._last.Remove(Id(npc));
		runtime._thinkingStatus.Remove(Id(npc));
#if DEBUG
		if (ReferenceEquals(runtime._debug?.Subject, npc)) runtime._debug = null;
#endif
	}

	internal static int RemoveRetainedInformation(ICharacter npc, AIControlledAI ai, long? person, long? note)
	{
		ClearPrivateHistory(npc);
		var runtime = For(npc.Gameworld);
		if (person is not { } subject || NpcEmbodiedIntentEffect.For(npc, ai.Id) is not { } intent)
			return NpcAgentStore.RemoveNotes(ai.Id, Id(npc), person, note);
		var count = 0;
		intent.ForgetParticipant(subject, runtime.Now, () => count = NpcAgentStore.StageRemoval(ai.Id, Id(npc), person, null));
		return count;
	}

	internal static string SetPaused(ICharacter viewer, INPC npc, bool paused)
	{
		if (Definition(npc) is not { } ai || npc.IsPlayerCharacter || npc.PermissionLevel != PermissionLevel.NPC)
			return "Choose a nearby ordinary NPC with one AI-controlled definition.".ColourError();
		var previous = npc.EffectsOfType<NpcAgentPause>().FirstOrDefault();
		if ((previous is not null) == paused)
			return paused ? "This body is already paused." : "This body is not paused.";
		Invalidate(npc);
		if (paused) npc.AddEffect(new NpcAgentPause(npc));
		else npc.RemoveEffect(previous!);
		if (npc is MudSharp.Character.Character body) body.RequestInstanceEffectRefresh();
		else npc.EffectsChanged = true;
		try
		{
			NpcEmbodiedIntentEffect.For(npc, ai.Id)?.RefreshSavedEffect();
		}
		catch (Exception)
		{
			if (!paused) npc.AddEffect(new NpcAgentPause(npc));
			npc.EffectsChanged = true;
			return "This body is paused in memory. Could not confirm the saved state. Check persistence before restarting.".ColourError();
		}
		return $"{npc.HowSeen(viewer)}: {(paused ? "external decisions paused" : "operator hold released")}. The definition and world switches are unchanged.";
	}

	internal static string Health(ICharacter viewer, INPC? npc)
	{
		var runtime = For(viewer.Gameworld);
		var policy = runtime.Policy;
		var sb = new StringBuilder();
		sb.AppendLine("AI NPC Service".GetLineWithTitle(viewer, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Active: {policy.IsActive.ToColouredString()}    Queued: {runtime._queue.Count.ToStringN0Colour(viewer)}/{QueueLimit.ToStringN0Colour(viewer)}" +
		              $"    Running: {runtime._running.Count.ToStringN0Colour(viewer)}    Reserving: {runtime._admitting.Count.ToStringN0Colour(viewer)}" +
		              $"    Limit: {policy.MaxConcurrentRequests.ToStringN0Colour(viewer)}");
		sb.AppendLine($"Peak queued / occupied: {runtime._peakQueued.ToStringN0Colour(viewer)} / {runtime._peakActive.ToStringN0Colour(viewer)}");
		sb.AppendLine($"Expired: {runtime._expiries.ToStringN0Colour(viewer)}    Queue full: {runtime._overloadDrops.ToStringN0Colour(viewer)}    Provider failures: {runtime._providerFailures.ToStringN0Colour(viewer)}");
		sb.AppendLine($"Late requests retired: {runtime._detached.ToStringN0Colour(viewer)}    Still pending: {runtime._retired.Count.ToStringN0Colour(viewer)}");
		sb.AppendLine($"Processing faults: {runtime._tickFailures.ToStringN0Colour(viewer)}    Failed reservations: {runtime._admissionFailures.ToStringN0Colour(viewer)}    Failed settlements: {runtime._settlementFailures.ToStringN0Colour(viewer)}    Settling: {runtime._unsettled.Count.ToStringN0Colour(viewer)}");
		if (runtime.Now < runtime._backoffUntil)
			sb.AppendLine($"Provider backoff for {(runtime._backoffUntil - runtime.Now).Describe(viewer)}.".ColourError());
		if (runtime.SettlementPaused) sb.AppendLine("Admission suspended while the reservation ledger recovers.".ColourError());
		if (runtime._retired.Count >= Math.Clamp(policy.MaxConcurrentRequests, 2, 16))
			sb.AppendLine("Admission suspended while cancelled requests drain.".ColourError());
		sb.AppendLine("Recent performance in milliseconds (median / 95th percentile / maximum)".ColourName());
		foreach (var (name, series) in new[]
		         {
			         ("NPC processing", runtime._tickDurations),
			         ("Delay past 200 ms cadence", runtime._tickDelay),
			         ("Queue after debounce", runtime._queueDelays),
			         ("Admission and durable charge", runtime._admissionDurations),
			         ("Admission through game thread pickup", runtime._approvalDelays),
			         ("Idle handoff work", runtime._pickupDurations),
			         ("Provider and polling", runtime._providerDurations),
			         ("Handling reply", runtime._completionDurations),
			         ("Settlement and retries", runtime._settlementDurations)
		         })
		{
			var ordered = series.Order().ToArray();
			string At(double pct) => ordered[(int)Math.Ceiling(pct * ordered.Length) - 1].ToString("N1", viewer).ColourValue();
			sb.AppendLine($"{name}: {(ordered.Length == 0 ? "no samples" : $"{At(.5)} / {At(.95)} / {At(1)}")}");
		}
		try
		{
			sb.AppendLine("UTC budget including reservations".GetLineWithTitleInner(viewer, Telnet.Cyan, Telnet.BoldWhite));
			void Show(string name, NpcAgentStore.BudgetSnapshot usage, long cap)
			{
				sb.AppendLine($"{name}: {Math.Max(0, cap - usage.Tokens).ToStringN0Colour(viewer)} of {cap.ToStringN0Colour(viewer)} daily tokens left");
				sb.AppendLine($"    Calls: {usage.Submitted.ToStringN0Colour(viewer)}    In flight: {usage.InFlight.ToStringN0Colour(viewer)}    Uncertain: {usage.Uncertain.ToStringN0Colour(viewer)}");
			}
			Show("World", NpcAgentStore.Budget(), policy.WorldDailyTokenLimit);
			if (npc is not null && Definition(npc) is { } ai)
			{
				var usage = NpcAgentStore.Budget(ai.Id, Id(npc));
				Show(npc.HowSeen(viewer), usage, ai.DailyTokenLimit);
				sb.AppendLine($"Hourly calls left: {Math.Max(0, ai.HourlyRequestLimit - usage.ThisHour).ToStringN0Colour(viewer)}");
				sb.AppendLine($"Paused on this body: {npc.AffectedBy<NpcAgentPause>().ToColouredString()}");
				NpcEmbodiedTools.DescribeLocalCourt(sb, viewer, npc, ai);
				var intent = NpcEmbodiedIntentEffect.For(npc, ai.Id);
				if (intent?.Activity is { } activity)
					sb.AppendLine($"Latest activity: {activity.Tool.ColourCommand()} ({activity.State.ColourValue()}), started {activity.StartedUtc.ToString("g", viewer)} UTC");
				if (intent?.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal) == true || intent?.Activity?.State == "unconfirmed")
					sb.AppendLine("Unconfirmed action. Inspect the native state before resuming or making another change.".ColourError());
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"Budget unavailable ({ex.GetType().Name}). Check database connectivity.".ColourError());
		}
		return sb.ToString();
	}
}
