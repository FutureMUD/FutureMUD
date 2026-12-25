#nullable enable

using MudSharp.Communication.Language;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Audio;

namespace MudSharp.NPC.AI;

public partial class ReactAI
{
	private const int DefaultReplySeconds = 10;
	private static readonly ProgVariableTypes[] ReplyParameters =
		[ProgVariableTypes.Character, ProgVariableTypes.Character, ProgVariableTypes.Language, ProgVariableTypes.Text];
	private long _replyId;
	private int _replySeconds = DefaultReplySeconds;

	internal static void Listen(ICharacter listener, ICharacter speaker, SpokenLanguageInfo speech)
	{
		if (listener is not INPC npc || !speaker.IsPlayerCharacter || !ReferenceEquals(speech.Target, npc) ||
		    !ReferenceEquals(speech.Origin, speaker) || speech.Volume != AudioVolume.Decent ||
		    speech.Provenance is not { Kind: SpeechOriginKind.PlayerInput } source ||
		    source.ActingInstanceId != speaker.InstanceId || speaker.InstanceId == 0 ||
		    npc.AIs.OfType<ReactAI>().FirstOrDefault(x => x._replyId != 0) is not { } ai ||
		    npc.AIs.OfType<IAIControlledNpcDefinition>().Any() || !CanAnswer(npc, speaker, speech.Language) ||
		    npc.EffectsOfType<DelayedAction>().Any(x => x is PendingAmbientAction { Definition: ReactAI }) ||
		    !speech.FullyUnderstoodBy(npc))
		{
			return;
		}

		// Let the original utterance finish and recheck both participants before speaking.
		// Never submit the words (or the prog's reply) to a command interpreter.
		var room = npc.Location;
		var layer = npc.RoomLayer;
		var replyId = ai._replyId;
		var language = speech.Language;
		var message = speech.RawText;
		bool StillPresent() => npc.Location == room && npc.RoomLayer == layer && npc.AIs.Contains(ai) &&
		                       ai._replyId == replyId && !npc.AIs.OfType<IAIControlledNpcDefinition>().Any() &&
		                       CanAnswer(npc, speaker, language);
		npc.AddEffect(new PendingAmbientAction(npc, ai, _ =>
		{
			if (!StillPresent()) return;
			var prog = ai.Gameworld.FutureProgs.Get(replyId);
			if (prog is null || !prog.ReturnType.CompatibleWith(ProgVariableTypes.Text) ||
			    !prog.MatchesParameters(ReplyParameters)) return;
			var reply = prog.ExecuteString(npc, speaker, language, message);
			if (string.IsNullOrWhiteSpace(reply) || !StillPresent()) return;
			if (NpcAgentSpeech.TrySpeak(npc, speaker, reply))
			{
				AmbientEmotePolicy.DelayReply(npc, Math.Max(1, ai._replySeconds));
			}
		}, "reply to direct speech"), TimeSpan.FromSeconds(2));
	}

	private static bool CanAnswer(ICharacter listener, ICharacter speaker, ILanguage language) =>
		listener.CurrentLanguage == language && listener.CurrentAccent is not null &&
		listener.Languages.Contains(language) && AmbientEmotePolicy.Available(listener) &&
		AmbientEmotePolicy.CanReply(listener) && speaker.Location == listener.Location &&
		speaker.RoomLayer == listener.RoomLayer && speaker.State.IsAble() && speaker.Combat is null &&
		speaker.Movement is null && listener.CanSee(speaker);
}
