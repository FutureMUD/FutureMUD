#nullable enable
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.FutureProg.Variables;
using System.Collections.Generic;

namespace MudSharp.FutureProg.Functions;

internal sealed class InfluenceQueryFunction(IList<IFunction> parameters, IFuturemud world, string name,
	ProgVariableTypes type) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => type; protected set { } }

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var subject = ParameterFunctions[0].Result?.GetObject;
		var scale = (ParameterFunctions[1].Result?.GetObject as string)?.Trim().ToLowerInvariant();
		var service = world.Influences;
		if (name is "hasinfluenceservice" or "hasinfluencestudy")
		{
			Result = new BooleanVariable(subject is ICharacter worker && !string.IsNullOrEmpty(scale) &&
				(name == "hasinfluenceservice"
					? service?.HasServed(worker, scale) == true
					: ParameterFunctions[2].Result?.GetObject is decimal id && id is > 0 and <= long.MaxValue &&
					  id == decimal.Truncate(id) && service?.HasStudied(worker, scale, (long)id) == true));
			return StatementResult.Normal;
		}
		if (name == "influenceeligible")
		{
			var role = (ParameterFunctions[2].Result?.GetObject as string)?.Trim().ToLowerInvariant();
			Result = new BooleanVariable(subject is ICharacter actor && !string.IsNullOrEmpty(scale) &&
				!string.IsNullOrEmpty(role) && service?.CheckRole(actor, scale, role).Allowed == true);
			return StatementResult.Normal;
		}

		var reading = subject is ICharacter person && !string.IsNullOrEmpty(scale) ? service?.Inspect(person, scale) : null;
		var ground = subject is IRoom room && !string.IsNullOrEmpty(scale) ? service?.Ground(room, scale) : null;
		if (name == "hasinfluencescale")
		{
			Result = new BooleanVariable(reading.HasValue || ground.HasValue);
			return StatementResult.Normal;
		}

		if (ground.HasValue && name == "influenceground" && ParameterFunctions[2].Result?.GetObject is bool effective)
		{
			Result = new NumberVariable(effective ? ground.Value.Effective : ground.Value.Durable);
			return StatementResult.Normal;
		}

		if (reading.HasValue)
		{
			Result = name == "influenceband"
				? new TextVariable(reading.Value.Band ?? string.Empty)
				: new NumberVariable(reading.Value.Present);
			return StatementResult.Normal;
		}

		ErrorMessage = "No active influence reading is available for this subject and scale. Check hasinfluencescale first.";
		return StatementResult.Error;
	}

	public static void RegisterFunctionCompiler()
	{
		var character = ProgVariableTypes.Character;
		var location = ProgVariableTypes.Location;
		var boolean = ProgVariableTypes.Boolean;
		var text = ProgVariableTypes.Text;
		var number = ProgVariableTypes.Number;
		Register("hasinfluencescale", character, boolean, "True if this character has an active reading.");
		Register("hasinfluencescale", location, boolean, "True if this location has active, bound ground.");
		Register("hasinfluenceservice", character, boolean, "True after accepted voluntary work on this scale.");
		Register("hasinfluencestudy", character, boolean, "True once the assigned reading is complete.",
			number, "project", "The personal project definition ID.");
		Register("influencevalue", character, number, "Returns the character's present value, including temporary influence.");
		Register("influenceband", character, text, "Returns the current band label, or empty text if the value has no band.");
		Register("influenceeligible", character, boolean, "Tests a role without disclosing the reason for a refusal. An unknown role or scale returns false.",
			text, "role", "The role key on this scale.");
		Register("influenceground", location, number, "Returns the location's durable or effective value.",
			boolean, "effective", "True includes temporary wards. False reads the lasting ground.");

		static void Register(string key, ProgVariableTypes subject, ProgVariableTypes result, string help,
			ProgVariableTypes? extra = null, string? label = null, string? description = null)
		{
			var types = new List<ProgVariableTypes> { subject, ProgVariableTypes.Text };
			var names = new List<string> { "subject", "scale" };
			var details = new List<string> { "The character or location to inspect.", "The influence scale name." };
			if (extra.HasValue)
			{
				types.Add(extra.Value);
				names.Add(label!);
				details.Add(description!);
			}
			FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(key, types.ToArray(),
				(pars, game) => new InfluenceQueryFunction(pars, game, key, result), names.ToArray(), details.ToArray(),
				help + " Use an uncached prog. Guard value, band and ground queries with hasinfluencescale.",
				"Influence", result));
		}
	}
}
