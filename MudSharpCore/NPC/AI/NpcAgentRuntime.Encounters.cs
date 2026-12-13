#nullable enable
using MudSharp.Construction;
using MudSharp.GameItems;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	internal const string WarningMemoryKey = "encounter.warning";
	internal const string FightMemoryKey = "encounter.fight";

	private static bool RemembersEncounters(AIControlledAI ai) => ai.EmbodiedEnabled && ai.ThinkingEnabled &&
		ai.CharacterMemoryEnabled && ai.EmbodiedTools.Contains("warn");

	private void RememberEncounter(ICharacter npc, AIControlledAI ai, ICharacter visitor, long? observedSubject,
		string key, string text)
	{
		if (!RemembersEncounters(ai) || !observedSubject.HasValue || !Policy.IsActive ||
		    observedSubject != NpcAgentSpeech.RecognisedSubjectId(npc, visitor) || npc.RoomLayer != visitor.RoomLayer) return;
		try
		{
			var saved = NpcAgentStore.WriteMemory(ai.Id, Id(npc), NpcAgentMemoryStore.Character, observedSubject, key,
				"Encounter", text, null, ai.EffectiveMemoryLimits(Policy), Now);
			Journal(npc, ai).Add(Now, 0, "Encounter memory", saved ? text : "Outside the configured memory limits.");
		}
		catch (Exception)
		{
			Journal(npc, ai).Add(Now, 0, "Encounter memory", "Could not save the observation.");
		}
	}

	internal static void WarnedVisitorLeft(AIControlledAI ai, ICharacter npc, ICharacter visitor, IRoom origin)
	{
		if (!RemembersEncounters(ai) || !Worlds.TryGetValue(npc.Gameworld, out var runtime) ||
		    runtime.CurrentWarning(npc, ai) is not { } warning || !ReferenceEquals(warning.Visitor, visitor) ||
		    !ReferenceEquals(warning.Room, origin) || !Present(npc, visitor, ai) || visitor.Combat is not null ||
		    !ReferenceEquals(Definition(npc), ai) || !visitor.IsPlayerCharacter) return;
		runtime._warnings.Remove(npc);
		if (visitor.Movement is null || !visitor.Movement.IsConsensualMover(visitor) ||
		    !ai.WarnToLeaveRoom && HoldsProtectedItem(npc, visitor, ai)) return;
		runtime.RememberEncounter(npc, ai, visitor, warning.Subject, WarningMemoryKey,
			"This visitor left after your warning without fighting you.");
	}

	private static bool RemembersHandoffs(AIControlledAI ai) => ai.EmbodiedEnabled && ai.ThinkingEnabled &&
		ai.CharacterMemoryEnabled && ai.EmbodiedTools.Contains("give") && ai.WatchedItemPrototypeIds.Count > 0;

	internal static (string Title, string Text) HandoffNote(bool incoming, string item, string? previousTitle) =>
		!incoming ? ("Given", $"You handed {item} to this visitor.") :
		previousTitle is "Given" or "Returned" ? ("Returned", $"This visitor handed back {item}, the same item you gave them.") :
		("Received", $"This visitor handed you {item}.");

	internal static void ObserveHandoff(AIControlledAI ai, ICharacter npc, ICharacter visitor, IGameItem item, bool incoming)
	{
		var observed = incoming && ai.UsesPlanning;
		var watched = visitor.IsPlayerCharacter && ai.WatchedItemPrototypeIds.Count > 0 &&
		              ai.WatchedItemPrototypeIds.Contains(item.Prototype.Id);
		var remember = watched && RemembersHandoffs(ai);
		var wake = watched && incoming && ai.Thinking.Route("handoff") != "off";
		if (!(observed || remember || wake) || !ReferenceEquals(Definition(npc), ai) ||
		    !Present(npc, visitor, ai) || !npc.ColocatedWith(visitor) || !npc.CanSee(visitor) || !npc.CanSee(item) ||
		    item.Id <= 0 || item.Deleted || item.Destroyed ||
		    !ReferenceEquals(item.InInventoryOf, incoming ? npc.Body : visitor.Body)) return;
		var runtime = For(npc.Gameworld);
		if (!runtime.Policy.IsActive) return;
		var label = Short(item.HowSeen(npc, colour: false).RawText(), 80);
		if (observed)
		{
			// Passive evidence only. Durable character memory and provider wakes retain their own grants.
			var intent = Intent(npc, ai);
			var receipt = $"You received {label} from {Short(visitor.HowSeen(npc, colour: false).RawText(), 90)}.";
			intent.RecordExperience(runtime.Now, "receive", "succeeded", receipt);
			intent.RefreshSavedEffect();
			if (runtime._sessions.TryGetValue((Id(npc), Id(visitor)), out var session))
				session.LastAction = new(runtime.Now, "", receipt);
		}
		if (remember && NpcAgentSpeech.RecognisedSubjectId(npc, visitor) is { } subject)
		{
			try
			{
				var key = FormattableString.Invariant($"handoff.{item.Id}");
				var previous = incoming ? NpcAgentStore.PreviousHandoff(ai.Id, Id(npc), subject, key) : null;
				var note = HandoffNote(incoming, label, previous);
				var saved = NpcAgentStore.WriteMemory(ai.Id, Id(npc), NpcAgentMemoryStore.Character, subject, key,
					note.Title, note.Text, null, ai.EffectiveMemoryLimits(runtime.Policy), runtime.Now);
				runtime.Journal(npc, ai).Add(runtime.Now, 0, "Handoff memory", saved ? note.Text : "Outside the configured memory limits.");
			}
			catch (Exception)
			{
				runtime.Journal(npc, ai).Add(runtime.Now, 0, "Handoff memory", "Could not save the observation.");
			}
		}
		if (wake)
			runtime.NoticeTerritory(npc, ai, "handoff", $"{Short(visitor.HowSeen(npc, colour: false).RawText(), 100)} handed you {label}.",
				new TerritoryStimulus(npc.Location, npc.RoomLayer, item.Prototype.Id, null, visitor, Handoff: true));
	}

}
