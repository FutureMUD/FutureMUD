#nullable enable
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	internal sealed record SituationCue(NpcSituation Entry, string About)
	{
		internal object View(string level, DateTime now) => level == "appraisal"
			? new { kind = Entry.Kind, about = About, topic = Entry.Topic, summary = Short(Entry.Summary, 80),
				confidence = Entry.Confidence }
			: new { id = Entry.Id, kind = Entry.Kind, about = About, topic = Entry.Topic, summary = Entry.Summary,
				confidence = Entry.Confidence, reconsider = Entry.Reconsider, review_utc = Entry.ReviewUtc,
				age_seconds = (int)(now - Entry.Recorded).TotalSeconds,
				expires_in_seconds = (int)Math.Ceiling((Entry.Expires - now).TotalSeconds) };
	}

	private static long? RecognisedSpeaker(Turn t) =>
		t.Speaker is { } speaker && speaker.RoomLayer == t.Npc.RoomLayer
			? NpcAgentSpeech.RecognisedSubjectId(t.Npc, speaker) : null;

	private static bool CanEditSituation(Turn t) => t.AI.UsesPlanning && !t.SituationEdited &&
		t.Level is "routine" or "reasoning" && t.Submissions + 1 < NpcEmbodiedProtocol.RoundLimit;

	private void EditSituation(Turn t, NpcEmbodiedIntentEffect intent, NpcEmbodiedProtocol.Call call)
	{
		if (!t.AI.UsesPlanning || t.SituationEdited || t.Level is not ("routine" or "reasoning"))
		{ Fail(t, "Situation edit unavailable"); return; }
		t.SituationEdited = true;
		var saved = intent.EditBelief(t.Npc.Location.Id, call.Args, Now);
		if (saved) intent.RefreshSavedEffect();
		var message = saved ? "Local belief updated. Nothing in the world changed." :
			"No change. Check the topic, lengths, duration and reconsider condition.";
		Outcome(t, message);
		t.Protocol!.Complete(call, message);
		if (t.Submissions >= NpcEmbodiedProtocol.RoundLimit || !Eligible(t) || _queue.Count >= 128) return;
		t.Due = Now;
		EnqueueTurn(t);
	}

	// Match only visible subjects in the immediate scene. Do not look up hidden items or
	// ask the engine whether an unseen change (e.g. unlocking a closed door) happened.
	private static IReadOnlyList<SituationCue> SituationCues(Turn t, NpcEmbodiedIntentEffect intent, DateTime now,
		bool reconcile)
	{
		var entries = intent.Situations(now).Reverse().ToArray();
		if (entries.Length == 0) return [];
		var npc = t.Npc;
		var result = new List<SituationCue>();
		var room = npc.Location;
		var speaker = RecognisedSpeaker(t);
		foreach (var entry in entries)
		{
			switch (entry.Kind)
			{
				case "belief" when entry.Subject == room.Id:
					result.Add(new(entry, "here"));
					break;
				case "promise" when speaker == entry.Subject:
					result.Insert(0, new(entry, "current speaker"));
					break;
				case "promise":
					var visitor = room.LayerCharacters(npc.RoomLayer).Where(x => x != npc && npc.CanSee(x))
						.Take(12).FirstOrDefault(x => NpcAgentSpeech.RecognisedSubjectId(npc, x) == entry.Subject);
					if (visitor is not null)
						result.Add(new(entry, Short(visitor.HowSeen(npc, colour: false).RawText(), 80)));
					else if (t.Reviews.Any(x => x.Id == entry.Id))
						result.Add(new(entry, "a person you cannot currently identify here"));
					break;
				case "obstacle" when t.AI.EmbodiedTools.Contains(entry.Topic):
					var item = room.LayerGameItems(npc.RoomLayer).Concat(npc.Body.ExternalItems)
						.Concat(room.ExitsFor(npc).Where(x => t.AI.AllowedRoomIds.Contains(x.Destination.Id) && npc.CanSee(room, x))
							.Select(x => x.Exit.Door?.Parent).OfType<IGameItem>())
						.FirstOrDefault(x => x.Id == entry.Subject && npc.CanSee(x));
					if (item is null) break;
					if (entry.Topic == "open" && item.GetItemType<IOpenable>()?.IsOpen == true)
					{
						if (reconcile)
						{
							intent.ForgetSituation(entry.Kind, entry.Subject, entry.Topic, now);
							intent.RefreshSavedEffect();
						}
						break;
					}
					result.Add(new(entry, Short(item.HowSeen(npc, colour: false).RawText(), 80)));
					break;
			}
		}
		return result.Take(t.Level switch { "appraisal" => 2, "routine" => 3, _ => 6 }).ToArray();
	}
}
