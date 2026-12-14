#nullable enable

using System.Runtime.CompilerServices;
using MudSharp.Body;
using MudSharp.Character;

namespace MudSharp.NPC.AI;

/// <summary>
/// A pending action is valid only for one uninterrupted grant. Reattaching a controller,
/// unpausing a body or re-enabling the world never revives an earlier offer. Game thread only.
/// </summary>
internal sealed class NpcActionPermit(ICharacter actor, AIControlledAI definition, bool routine, ICharacter? other = null)
{
	private static readonly ConditionalWeakTable<object, object> Versions = new();
	private static readonly ConditionalWeakTable<object, object> DepartedCombat = new();
	private readonly IFuturemud? _world = actor.Gameworld;
	private readonly IBody _body = actor.Body;
	private readonly IBody? _otherBody = other?.Body;
	private readonly object? _worldVersion = Capture(actor.Gameworld);
	private readonly object? _definitionVersion = Capture(definition);
	private readonly object? _actorVersion = Capture(actor);
	private readonly object? _otherVersion = Capture(other);

	private static object? Capture(object? key) => key is null ? null : Versions.GetValue(key, _ => new());

	internal static void Revoke(object key, bool leftCombat = false)
	{
		DepartedCombat.Remove(key);
		if (leftCombat && Versions.TryGetValue(key, out var previous)) DepartedCombat.Add(key, previous);
		Versions.Remove(key);
	}

	private static bool Unchanged(object key, object? version) =>
		Versions.TryGetValue(key, out var current) && ReferenceEquals(current, version);

	internal bool Current => Unchanged(actor, _actorVersion) && SameOwner;

	// A native departure emits LeaveCombat before the selected move receives its
	// completion. Only a receipt can refer to that single, just-ended generation.
	internal bool JustLeftCombat => SameOwner && actor.Combat is null &&
		DepartedCombat.TryGetValue(actor, out var previous) && ReferenceEquals(_actorVersion, previous);

	private bool SameOwner => _world is not null && ReferenceEquals(_world, actor.Gameworld) &&
		Unchanged(_world, _worldVersion) && Unchanged(definition, _definitionVersion) &&
		ReferenceEquals(actor.Body, _body) &&
		(other is null || ReferenceEquals(_world, other.Gameworld) && ReferenceEquals(other.Body, _otherBody) &&
			Unchanged(other, _otherVersion));

	internal bool Allows(string tool) => Current && NpcAgentRuntime.MayUseEmbodiedTool(actor, definition, tool, routine) &&
		CommandExecutionAuthority.IsCurrent(actor, false) &&
		(other is null || ReferenceEquals(other, actor) || CommandExecutionAuthority.IsCurrent(other, false));
}
