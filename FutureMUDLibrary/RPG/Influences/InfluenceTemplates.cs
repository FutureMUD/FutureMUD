#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MudSharp.RPG.Influences;

/// <summary>Optional authoring examples. Selecting a template creates an independent editable copy.</summary>
public static class InfluenceTemplates
{
	private static readonly string Prefix = typeof(InfluenceTemplates).Namespace + ".Templates.";
	private static readonly Dictionary<string, string> Resources = typeof(InfluenceTemplates).Assembly
		.GetManifestResourceNames()
		.Where(x => x.StartsWith(Prefix, StringComparison.Ordinal) && x.EndsWith(".json", StringComparison.Ordinal))
		.ToDictionary(x => x[Prefix.Length..^5], StringComparer.OrdinalIgnoreCase);

	public static IEnumerable<string> Names => Resources.Keys.Order(StringComparer.OrdinalIgnoreCase);

	public static InfluenceDefinition Load(string name)
	{
		if (!Resources.TryGetValue(name, out var resource)) throw new ArgumentException("Unknown influence template.");
		using var stream = typeof(InfluenceTemplates).Assembly.GetManifestResourceStream(resource)!;
		using var reader = new StreamReader(stream);
		var result = InfluenceJson.Read<InfluenceDefinition>(reader.ReadToEnd());
		result.Validate();
		return result;
	}
}
