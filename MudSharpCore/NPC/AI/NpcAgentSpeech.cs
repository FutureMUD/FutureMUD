#nullable enable
using MudSharp.Character;
using MudSharp.Communication.Language;
using MudSharp.Framework;
using System;

namespace MudSharp.NPC.AI;

/// <summary>Shared by all branches of one conversation started by an independent wake or a player.</summary>
internal sealed class NpcPeerConversation
{
	internal const int MaximumReactions = 12;
	private int _remaining = MaximumReactions;
	public bool HasCapacity => _remaining > 0;
	public bool TryAdmit()
	{
		if (_remaining == 0) return false;
		_remaining--;
		return true;
	}
}

internal static class NpcAgentSpeech
{
	// Native Body.Say delivers synchronously on the game thread. Only that exact
	// emission can pass this conversation to a peer; echoes, scripts and fallback
	// speech keep their ordinary generated provenance and cannot start another turn.
	[ThreadStatic] private static (ICharacter Actor, Guid Id, NpcPeerConversation Conversation)? _speaking;

	internal static bool TryGetConversation(SpeechProvenance? provenance, ICharacter actor, out NpcPeerConversation? conversation)
	{
		conversation = null;
		if (provenance is null || provenance.ActingInstanceId != actor.InstanceId) return false;
		if (provenance.Kind == SpeechOriginKind.PlayerInput) return true;
		if (provenance.Kind != SpeechOriginKind.GeneratedCasting || _speaking is not { } emission ||
		    emission.Id != provenance.Id || !ReferenceEquals(emission.Actor, actor) || !emission.Conversation.HasCapacity) return false;
		conversation = emission.Conversation;
		return true;
	}

	public static long? RecognisedSubjectId(ICharacter observer, ICharacter speaker)
	{
		if (observer is null || speaker is null ||
			observer.InstanceId == 0 || speaker.InstanceId == 0 ||
			!Equals(observer.Location, speaker.Location) ||
			!observer.CanSee(speaker) ||
			CharacterRecognitionAuthority.IsObscured(speaker, observer))
		{
			return null;
		}

		long identityId = CharacterInstanceIdentityComparer.IdentityId(speaker);
		return identityId > 0 ? identityId : null;
	}

	public static bool TrySpeak(ICharacter actor, ICharacter? target, string text, NpcPeerConversation? conversation = null)
	{
		if (actor is null || string.IsNullOrWhiteSpace(text) ||
			actor.InstanceId == 0 || target is not null && (target.InstanceId == 0 ||
			!Equals(actor.Location, target.Location) || !actor.CanSee(target) || target.State.IsDead()) ||
			actor.State.IsDead() ||
			text.Length > actor.Gameworld.GetStaticInt("MaximumSayLength"))
		{
			return false;
		}

		Guid speechId = Guid.NewGuid();
		using var generatedSpeech = MagicSpeechContext.Generated(actor, speechId, "Say", text);
		var previous = _speaking;
		try
		{
			_speaking = conversation is null ? null : (actor, speechId, conversation);
			actor.Body.Say(target!, text);
			return generatedSpeech.Emitted;
		}
		finally
		{
			_speaking = previous;
		}
	}
}
