#nullable enable

using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.Performances;

/// <summary>Requests an explicitly armed scene using its staff-issued capability.</summary>
internal sealed class StartNpcSceneFunction(IList<IFunction> parameters, IFuturemud world, bool ambient, bool queued = false)
	: BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var rawId = ParameterFunctions[0].Result?.GetObject;
		var actor = ambient ? null : ParameterFunctions[1].Result?.GetObject as ICharacter;
		var token = ParameterFunctions[ambient ? 1 : 2].Result?.GetObject as string;
		var accepted = false;
		if (rawId is decimal id && id is > 0 and <= long.MaxValue && id == decimal.Truncate(id) &&
		    token is not null && (ambient || actor is not null))
		{
			var service = RPG.Performances.PerformanceService.For(world);
			var planId = (long)id;
			accepted = queued
				? service.QueueStoryScene(planId, token)
				: service.TriggerScene(planId, token, actor, ambient);
		}

		Result = new BooleanVariable(accepted);
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"startnpcscene", new[] { ProgVariableTypes.Number, ProgVariableTypes.Character, ProgVariableTypes.Text },
			(pars, world) => new StartNpcSceneFunction(pars, world, false),
			new List<string> { "plan", "visitor", "token" },
			new List<string> { "The armed scene plan ID", "The local player character", "The staff-issued scene token" },
			"Starts an armed interactive NPC scene for a local eligible player. Returns whether it started.",
			"Performances", ProgVariableTypes.Boolean, allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"startnpcscene", new[] { ProgVariableTypes.Number, ProgVariableTypes.Text },
			(pars, world) => new StartNpcSceneFunction(pars, world, true),
			new List<string> { "plan", "token" },
			new List<string> { "The armed ambient scene plan ID", "The staff-issued scene token" },
			"Starts an explicitly armed ambient NPC scene without a player. Returns whether it started.",
			"Performances", ProgVariableTypes.Boolean, allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"queuenpcscene", new[] { ProgVariableTypes.Number, ProgVariableTypes.Text },
			(pars, world) => new StartNpcSceneFunction(pars, world, true, queued: true),
			new List<string> { "plan", "token" },
			new List<string> { "The armed ambient scene plan ID", "The staff-issued scene token" },
			"In a Story Area effect, requests an ambient scene after the prog succeeds. Returns whether the request was accepted.",
			"Performances", ProgVariableTypes.Boolean, allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
	}
}
