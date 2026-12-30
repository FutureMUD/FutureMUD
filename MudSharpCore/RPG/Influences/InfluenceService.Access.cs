#nullable enable

using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using System;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	private void CheckPermission(long? id)
	{
		if (id is null) return;
		var prog = _world.FutureProgs.Get(id.Value);
		if (prog is null || prog.ReturnType != ProgVariableTypes.Boolean ||
		    !prog.MatchesParameters([ProgVariableTypes.Character]))
			throw new ArgumentException($"Expected a Boolean character condition for prog #{id}.");
	}

	private bool Permitted(ICharacter actor, long? id) => id is null ||
		_world.FutureProgs.Get(id.Value)?.Execute<bool?>(actor) == true;

	private static bool ReadyParticipant(ICharacter actor) => Live(actor) &&
		CharacterState.Able.HasFlag(actor.State) && actor.Combat is null && actor.Movement is null &&
		(!actor.IsPlayerCharacter || actor.Controller is not null && !actor.EffectsOfType<LinkdeadLogout>().Any());
}
