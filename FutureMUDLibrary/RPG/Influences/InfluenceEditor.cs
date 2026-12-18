#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;

namespace MudSharp.RPG.Influences;

/// <summary>Build a fully validated copy. Only public definition fields are addressable.</summary>
public static class InfluenceEditor
{
	private static readonly Dictionary<string, PropertyInfo> Properties = typeof(InfluenceDefinition)
		.GetProperties(BindingFlags.Public | BindingFlags.Instance)
		.ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

	public static IEnumerable<string> Sections => Properties.Values.Where(x => x.PropertyType.IsGenericType &&
		x.PropertyType.GetGenericTypeDefinition() == typeof(Dictionary<,>)).Select(x => x.Name);

	private static (JsonObject Entries, Type Type) Section(JsonObject root, string section)
	{
		if (!Properties.TryGetValue(section, out var property) ||
			!Sections.Contains(property.Name) || root[property.Name] is not JsonObject entries)
			throw new ArgumentException("Choose a valid section.");
		return (entries, property.PropertyType.GetGenericArguments()[1]);
	}

	public static InfluenceDefinition Edit(InfluenceDefinition current, string section, string key,
		IReadOnlyList<(string Field, string Value)> fields, IFormatProvider culture, bool remove = false)
	{
		var root = JsonNode.Parse(InfluenceJson.Write(current))!.AsObject();
		var general = section.Equals("scale", StringComparison.OrdinalIgnoreCase);
		var (entries, type) = general ? (root, typeof(InfluenceDefinition)) : Section(root, section);
		if (remove)
		{
			if (general || !entries.Remove(key)) throw new ArgumentException("There is no such rule to remove.");
		}
		else
		{
			if (fields.Count == 0) throw new ArgumentException("Specify at least one field and its value.");
			var target = general ? root : (entries[key] ??= new JsonObject()).AsObject();
			foreach (var (field, value) in fields) Set(target, type, field, value, culture);
		}

		var result = InfluenceJson.Read<InfluenceDefinition>(root.ToJsonString());
		result.Validate();
		return result;
	}

	private static void Set(JsonObject target, Type type, string field, string value, IFormatProvider culture)
	{
		var path = field.Split('.');
		for (var index = 0; index < path.Length; index++)
		{
			var name = path[index];
			if (type == typeof(Dictionary<string, string>))
			{
				if (!InfluenceDefinition.IsKey(name) || index != path.Length - 1)
					throw new ArgumentException("Use a transition key such as Transitions.service.");
				if (value.Equals("none", StringComparison.OrdinalIgnoreCase)) target.Remove(name);
				else target[name] = value;
				return;
			}

			var property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
			if (property?.SetMethod is null || type == typeof(InfluenceDefinition) && Sections.Contains(property.Name))
				throw new ArgumentException($"Unknown field '{field}'.");
			type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
			if (index == path.Length - 1)
			{
				target[property.Name] = Value(type, value, culture);
				return;
			}

			if (type != typeof(InfluenceRange) && type != typeof(Dictionary<string, string>))
				throw new ArgumentException($"'{field}' is not a nested field.");
			target = (target[property.Name] ??= new JsonObject()).AsObject();
		}
	}

	private static JsonNode? Value(Type type, string text, IFormatProvider culture)
	{
		if (text.Equals("none", StringComparison.OrdinalIgnoreCase)) return null;
		if (type == typeof(string) || type.IsEnum) return JsonValue.Create(text);
		if (type == typeof(string[]))
			return new JsonArray(text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				.Select(x => (JsonNode?)JsonValue.Create(x)).ToArray());
		if (type == typeof(bool))
			return JsonValue.Create(text.ToLowerInvariant() switch
			{
				"true" or "yes" or "on" => true,
				"false" or "no" or "off" => false,
				_ => throw new ArgumentException("Use yes or no.")
			});
		if (type == typeof(int)) return JsonValue.Create(int.Parse(text, NumberStyles.Integer, culture));
		if (type == typeof(long)) return JsonValue.Create(long.Parse(text, NumberStyles.Integer, culture));
		if (type == typeof(decimal)) return JsonValue.Create(decimal.Parse(text, NumberStyles.Float, culture));
		if (type == typeof(double)) return JsonValue.Create(double.Parse(text, NumberStyles.Float, culture));
		if (type == typeof(InfluenceRange) && text.Equals("any", StringComparison.OrdinalIgnoreCase)) return new JsonObject();
		throw new ArgumentException("Use separate fields such as Range.Min and Range.Max.");
	}

	public static IEnumerable<string> Describe(InfluenceDefinition rules, string section, string? key = null)
	{
		var root = JsonNode.Parse(InfluenceJson.Write(rules))!.AsObject();
		var (entries, type) = Section(root, section);
		yield return $"Fields for {section} include " + string.Join(", ", type.GetProperties().Select(x => x.Name));
		foreach (var (id, value) in entries)
		{
			if (!string.IsNullOrEmpty(key) && key != id) continue;
			yield return id + "  " + string.Join("  ", Flatten(value!.AsObject()));
		}
	}

	private static IEnumerable<string> Flatten(JsonObject obj, string prefix = "")
	{
		foreach (var (key, value) in obj)
		{
			if (value is null) continue;
			if (value is JsonObject nested)
			{
				foreach (var item in Flatten(nested, prefix + key + ".")) yield return item;
			}
			else yield return $"{prefix}{key}={value}";
		}
	}
}
