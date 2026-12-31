#nullable enable
using System.Collections.Generic;
using System.Xml.Linq;
using MudSharp.Character;

namespace MudSharp.Work.Crafts;

/// <summary>A named argument accepted by a craft, input or product.</summary>
public sealed record CraftArgumentDefinition(string Key, string Keyword, string Resolver, bool Required, string Help);

/// <summary>A resolved, stable value and optional named consumer data frozen when work starts.</summary>
public sealed record CraftArgumentValue(string Key, string Resolver, string Value, XElement? Data = null);

/// <summary>Opt in to named arguments. Existing crafts require no changes.</summary>
public interface ICraftArgumentConsumer
{
	IEnumerable<CraftArgumentDefinition> CraftArgumentDefinitions => [];

	/// <summary>
	/// Validate or prepare the shared bindings. Preview must never change game state.
	/// Consumers adding data should preserve other consumers' named children of the Data element.
	/// </summary>
	bool PrepareCraftArguments(ICharacter actor, IDictionary<string, CraftArgumentValue> arguments, bool preview,
		out string error)
	{
		error = string.Empty;
		return true;
	}

	/// <summary>Validate the frozen data on a resumed workpiece without preparing or rolling again.</summary>
	bool ValidatePreparedCraftArguments(ICharacter actor, IReadOnlyDictionary<string, CraftArgumentValue> arguments,
		out string error)
	{
		error = string.Empty;
		return true;
	}

	/// <summary>Whether the original author must finish a workpiece using these arguments.</summary>
	bool RequiresOriginalCraftAuthor => false;
}
