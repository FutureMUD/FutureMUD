#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Law;

namespace MudSharp.FutureProg.Functions.Characters;

/// <summary>Queries native status contracts, including starting statuses without a parent spell.</summary>
internal sealed class CharacterStatusQueryFunction(IList<IFunction> parameters, string status) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }
	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"isavailableforpatrol", [ProgVariableTypes.Character],
			(pars, _) => new CharacterStatusQueryFunction(pars, "isavailableforpatrol"),
			["character"], ["Officer to check for assignment."],
			"Checks personal readiness for a new patrol, including current assignments and custody. " +
			"Jurisdiction, office, AI and enforcement mode are separate checks.", "Crime", ProgVariableTypes.Boolean));

		foreach (var name in new[] { "hasblindnesseffect", "hassilenceeffect", "hasparalysiseffect", "haspausedaieffect",
			         "haswounds", "isonpatrol", "isdoorguard", "isdragging" })
			FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(name, [ProgVariableTypes.Character],
				(pars, _) => new CharacterStatusQueryFunction(pars, name), ["character"], ["The embodied character to inspect"],
				"Pure query for the corresponding applicable native status contract, including non-spell and body effects. Does not change condition.", "Character", ProgVariableTypes.Boolean));
	}
	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var actor = ParameterFunctions[0].Result?.GetObject as ICharacter;
		var present = actor?.Body is not null && (status switch
		{
			"hasblindnesseffect" => actor.Body.CombinedEffectsOfType<IBlindnessEffect>().Any(x => x.Applies()),
			"hassilenceeffect" => actor.Body.CombinedEffectsOfType<ISilencedEffect>().Any(x => x.Applies()),
			"hasparalysiseffect" => actor.State.HasFlag(CharacterState.Paralysed) || actor.Body.CombinedEffectsOfType<IForceParalysisEffect>().Any(x => x.Applies()),
			"haspausedaieffect" => actor.EffectsOfType<IPauseAIEffect>().Any(),
			"haswounds" => actor.Wounds.Any(),
			"isavailableforpatrol" => PatrolController.IsAvailableForDispatch(actor),
			"isonpatrol" => actor.EffectsOfType<PatrolMemberEffect>().Any(x => x.Patrol is not null),
			"isdoorguard" => actor.AffectedBy<IDoorguardModeEffect>(),
			"isdragging" => actor.AffectedBy<Dragging>() || actor.AffectedBy<Dragging.DragHelper>(),
			_ => false
		});
		Result = new BooleanVariable(present);
		return StatementResult.Normal;
	}
}
