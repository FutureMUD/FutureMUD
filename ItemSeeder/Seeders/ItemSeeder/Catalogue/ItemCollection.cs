#nullable enable

using MudSharp.Models;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace DatabaseSeeder.Seeders;

/// <summary>
/// Optional, closed lists of stock identities. A collection supplies no executable definitions.
/// New stock in an era must not expand an existing world's selection implicitly.
/// </summary>
internal sealed class ItemCollection
{
	internal const string Prefix = "collection:";
	internal const string RecordType = "collection";
	private const string ResourcePrefix = "DatabaseSeeder.ItemCollections.";
	private sealed record Document(string[] Eras, string[] Items, string[] Crafts, string[] Outfits,
		string[] Liquids, string[] Vehicles);

	private static readonly JsonSerializerOptions Options = new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
		AllowDuplicateProperties = false,
		RespectNullableAnnotations = true,
		RespectRequiredConstructorParameters = true
	};

	internal string Id { get; }
	internal string Answer => Prefix + Id;
	internal IReadOnlySet<string> Eras { get; }
	internal IReadOnlySet<string> Items { get; }
	internal IReadOnlySet<string> Crafts { get; }
	internal IReadOnlySet<string> Outfits { get; }
	internal IReadOnlySet<string> Liquids { get; }
	internal IReadOnlySet<string> Vehicles { get; }
	internal string Fingerprint { get; }

	private ItemCollection(string id, Document document)
	{
		Id = id;
		Eras = Keys(document.Eras, "era");
		if (Eras.Count == 0 || Eras.Any(x => x is not ("medieval" or "renaissance")))
			throw new InvalidDataException("Collections support the medieval and renaissance catalogues.");
		Items = Keys(document.Items, "item");
		if (Items.Count == 0) throw new InvalidDataException("A collection needs at least one item.");
		Crafts = Keys(document.Crafts, "craft");
		Outfits = Keys(document.Outfits, "outfit");
		Liquids = Keys(document.Liquids, "liquid");
		Vehicles = Keys(document.Vehicles, "vehicle");
		Fingerprint = ItemSeederManifestCatalogue.Fingerprint(new
		{
			Id, Eras = Ordered(Eras), Items = Ordered(Items), Crafts = Ordered(Crafts),
			Outfits = Ordered(Outfits), Liquids = Ordered(Liquids), Vehicles = Ordered(Vehicles)
		});

		static string[] Ordered(IReadOnlySet<string> keys) => keys.Order(StringComparer.Ordinal).ToArray();
		static FrozenSet<string> Keys(string[] entries, string kind)
		{
			if (entries.Any(x => string.IsNullOrWhiteSpace(x) || x.Trim() != x || x.Any(char.IsControl)))
				throw new InvalidDataException($"Invalid {kind} key in collection.");
			var keys = entries.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
			if (keys.Count != entries.Length) throw new InvalidDataException($"Duplicate {kind} key in collection.");
			return keys;
		}
	}

	internal static ItemCollection Read(string id, Stream source)
	{
		var document = JsonSerializer.Deserialize<Document>(source, Options)
			?? throw new InvalidDataException("A collection must contain a JSON object.");
		return new ItemCollection(id, document);
	}

	internal static bool IsCollection(string? answer) =>
		answer?.Trim().StartsWith(Prefix, StringComparison.OrdinalIgnoreCase) == true;

	internal static ItemCollection Load(string answer)
	{
		if (!IsCollection(answer)) throw new InvalidDataException("Expected collection:<name>.");
		var id = answer.Trim()[Prefix.Length..].ToLowerInvariant();
		if (!Regex.IsMatch(id, @"\A[a-z0-9][a-z0-9_-]{0,63}\z", RegexOptions.CultureInvariant))
			throw new InvalidDataException("Use a single collection name with letters, digits, hyphens or underscores.");
		using var resource = typeof(ItemCollection).Assembly.GetManifestResourceStream(ResourcePrefix + id + ".json");
		if (resource is not null) return Read(id, resource);
		var path = Path.Combine(AppContext.BaseDirectory, "Collections", id + ".json");
		if (!File.Exists(path)) throw new InvalidDataException($"Unknown item collection '{id}'. Expected {path}.");
		using var stream = File.OpenRead(path);
		return Read(id, stream);
	}

	internal static HashSet<long> AvailableTags(IEnumerable<long> supplied, IReadOnlyDictionary<long, Tag> tags)
	{
		var available = new HashSet<long>();
		foreach (var id in supplied)
		{
			var current = id;
			while (available.Add(current) && tags.TryGetValue(current, out var tag) && tag.ParentId is { } parent)
				current = parent;
		}
		return available;
	}

	internal void ValidateRecipe(CatalogueRecipeDefinition recipe, Func<string, bool> hasToolTag,
		Func<string, bool>? hasMaterialTag = null, Func<string, bool>? hasLiquidTag = null)
	{
		void Require(bool included, string kind, string key)
		{
			if (!included) throw new InvalidDataException(
				$"Collection {Id} needs {kind} '{key}' for craft '{recipe.Metadata.StableKey}'.");
		}

		foreach (var input in recipe.Inputs.OfType<CatalogueItemRecipeInput>())
			Require(Items.Contains(input.ItemStableReference), "item", input.ItemStableReference);
		foreach (var input in recipe.Inputs.OfType<CatalogueConditionRepairRecipeInput>())
		{
			Require(hasToolTag(input.Tag), "repair target with tag", input.Tag);
			if (input.ItemStableReference is { } key) Require(Items.Contains(key), "repair target", key);
		}
		// A pile tag describes an individual commodity. A material or liquid tag
		// must have an actual provider in the world, even if the tag itself exists.
		if (hasMaterialTag is not null)
		{
			foreach (var input in recipe.Inputs.OfType<CatalogueCommodityTagRecipeInput>())
				Require(hasMaterialTag(input.MaterialTag), "solid material with tag", input.MaterialTag);
		}
		if (hasLiquidTag is not null)
		{
			foreach (var input in recipe.Inputs.OfType<CatalogueLiquidTagRecipeInput>())
				Require(hasLiquidTag(input.LiquidTag), "liquid with tag", input.LiquidTag);
		}
		foreach (var input in recipe.Inputs.OfType<CatalogueLiquidRecipeInput>())
		{
			// Foundation liquids, such as water, predate the Items package. Catalogue
			// liquids are installed by name and must be selected explicitly.
			if (PreIndustrialFoodCatalogue.Liquids.Any(x => x.Name.Equals(input.Liquid, StringComparison.OrdinalIgnoreCase)))
				Require(Liquids.Contains(input.Liquid), "liquid", input.Liquid);
		}
		foreach (var tool in recipe.Tools.OfType<CatalogueItemRecipeTool>())
			Require(Items.Contains(tool.ItemStableReference), "tool", tool.ItemStableReference);
		foreach (var tool in recipe.Tools.OfType<CatalogueTagRecipeTool>())
			Require(hasToolTag(tool.Tag), "tool with tag", tool.Tag);
		foreach (var product in recipe.Products.Concat(recipe.FailProducts))
		{
			// Executable selectors can load an arbitrarily large family, bypassing the item allowlist.
			// A curated recipe must have a statically knowable output.
			var key = product switch
			{
				CatalogueItemRecipeProduct simple => simple.ItemStableReference,
				CatalogueVariableRecipeProduct variable => variable.ItemStableReference,
				CatalogueCookedRecipeProduct cooked => cooked.ItemStableReference,
				CatalogueLiquidRecipeProduct liquid => liquid.ItemStableReference,
				CatalogueCommodityRecipeProduct or CatalogueScrapRecipeProduct or CatalogueUnusedRecipeProduct => null,
				_ => throw new InvalidDataException($"Collection {Id} cannot verify the output of '{recipe.Metadata.StableKey}'. Choose a direct recipe.")
			};
			if (key is not null) Require(Items.Contains(key), "product", key);
			if (product is CatalogueLiquidRecipeProduct fill)
				Require(Liquids.Contains(fill.Liquid), "liquid", fill.Liquid);
		}
	}

	internal IEnumerable<(string Type, IReadOnlySet<string> Keys)> Selections()
	{
		yield return ("item", Items);
		yield return ("craft", Crafts);
		yield return ("liquid", Liquids);
		yield return ("outfit", Outfits);
		yield return ("vehicle", Vehicles);
	}

	internal void ValidateResult(IEnumerable<ItemSeederManifestEntry> entries)
	{
		var registered = entries.ToLookup(x => x.EntityType, StringComparer.OrdinalIgnoreCase);
		foreach (var (kind, keys) in Selections())
		{
			var actual = registered[kind]
				.Where(x => kind != "item" || x.Module != "vehicles" || keys.Contains(x.StableKey) ||
					!Vehicles.Any(vehicle => x.StableKey.StartsWith(vehicle + "_", StringComparison.OrdinalIgnoreCase)))
				.Select(x => x.StableKey)
				.ToHashSet(StringComparer.OrdinalIgnoreCase);
			if (actual.SetEquals(keys)) continue;
			var missing = keys.Except(actual, StringComparer.OrdinalIgnoreCase).Take(8);
			var unexpected = actual.Except(keys, StringComparer.OrdinalIgnoreCase).Take(8);
			throw new InvalidDataException($"Collection {Id} {kind} selection does not match. " +
				$"Missing [{string.Join(", ", missing)}]. Unexpected [{string.Join(", ", unexpected)}].");
		}

		foreach (var entry in registered["item"].Concat(registered["outfit"]))
		foreach (var dependency in entry.Dependencies.Where(x => x.StartsWith("item:", StringComparison.Ordinal)))
		{
			if (!Items.Contains(dependency[5..]))
				throw new InvalidDataException($"Collection {Id} needs {dependency} for {entry.StableKey}.");
		}
	}
}
