#nullable enable

using MudSharp.Database;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder
{
	private ItemCollection? _collection;
	private readonly HashSet<string> _capturedToolTags = new(StringComparer.OrdinalIgnoreCase);

	// In-memory catalogue capture runs without the world's numeric tag tree.
	// A tool supplies both its exact tag and each parent in the authored path.
	internal static IEnumerable<string> CaptureTagNames(string path)
	{
		var parts = path.Split(" / ", StringSplitOptions.TrimEntries);
		var qualified = string.Empty;
		foreach (var part in parts)
		{
			yield return part;
			qualified = qualified.Length == 0 ? part : $"{qualified} / {part}";
			if (qualified != part) yield return qualified;
		}
	}

	private bool IncludesItem(string stableKey) => _collection is null || _collection.Items.Contains(stableKey);
	private bool IncludesOutfit(OutfitManifestSpec manifest) => _collection is null || _collection.Outfits.Contains(manifest.StableKey);

	private static (bool Success, string Error) ValidateSelectionAnswer(string answer, FuturemudDatabaseContext? context)
	{
		try
		{
			var collection = ItemCollection.IsCollection(answer) ? ItemCollection.Load(answer) : null;
			if (context is not null) CheckInstalledCollection(context, collection);
			return collection is null ? ValidateEraSelection(answer) : (true, string.Empty);
		}
		catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException)
		{
			return (false, ex.Message);
		}
	}

	private static void CheckInstalledCollection(FuturemudDatabaseContext context, ItemCollection? requested)
	{
		var marker = context.SeederManagedRecords.SingleOrDefault(x =>
			x.Seeder == "Items" && x.EntityType == ItemCollection.RecordType);
		if (marker is not null)
		{
			RequireMatchingCollection(marker, requested);
			return;
		}

		// Answer memory is saved after the package transaction. Neither an absent answer nor
		// an old remembered era can silently change a previous installation's scope.
		var answer = SeederAnswerMemory.GetLatestSeederAnswer(context, "Items", "eras");
		if (ItemCollection.IsCollection(answer))
			throw new InvalidDataException($"Missing collection provenance for {answer}. Restore the installation record before rerunning.");
		if (requested is not null && (!string.IsNullOrWhiteSpace(answer) ||
		                              context.SeederManagedRecords.Any(x => x.Seeder == "Items")))
			throw new InvalidDataException("A collection requires a first Items installation. An era installation cannot be narrowed by rerunning.");
	}

	internal static void RequireMatchingCollection(SeederManagedRecord marker, ItemCollection? requested)
	{
		if (marker.Retired || requested is null || marker.StableKey != requested.Id ||
		    marker.AppliedFingerprint != requested.Fingerprint)
			throw new InvalidDataException($"This world requires the original {ItemCollection.Prefix}{marker.StableKey} selection. " +
				"Changing collections, editing their membership or switching to full eras would change installed stock.");
	}

	private const string EraSelectionRecord = "era-selection";

	internal static string[] UninstalledItems(IEnumerable<ItemSeederManifestEntry> attempted,
		IReadOnlyDictionary<string, GameItemProto> installed) =>
		attempted.Where(x => x.EntityType == "item" && !installed.ContainsKey(x.StableKey))
			.Select(x => x.StableKey)
			.Order(StringComparer.OrdinalIgnoreCase)
			.ToArray();

	private string? CompleteSelection(IReadOnlyCollection<string> eras)
	{
		_collection?.ValidateResult(_manifestEntries.Values);
		if (_manifestCaptureOnly) return null;

		var manifest = ItemSeederManifestCatalogue.LoadForRuntime();
		var active = _managedRecordsByIdentity.Values.Where(x => !x.Retired && RetainsManagedRecord(x));
		var selection = _collection is not null
			? RegisterManifestAggregate(ItemCollection.RecordType, _collection.Id, _collection.Fingerprint,
				module: "collections", eraAdmissions: _collection.Eras)
			: RegisterManifestAggregate(EraSelectionRecord, string.Join(" ", eras), eras,
				module: "selections", eraAdmissions: eras);
		RecordAppliedManifestEntry(selection, null, null, _collection?.Fingerprint);
		var marker = FindManagedRecord(selection.EntityType, selection.StableKey)!;
		// CreateItem can skip a prototype when its tag or component is unavailable.
		// Its manifest entry alone does not prove that a usable prototype exists.
		var missing = UninstalledItems(_manifestEntries.Values, _itemsByStableReference);
		if (missing.Length > 0)
		{
			var warning = $"Incomplete Items installation. {missing.Length:N0} missing item(s) including " +
				$"{string.Join(", ", missing.Take(8))}. Check the required tags and components before rerunning.";
			if (_collection is not null) throw new InvalidDataException(warning);
			marker.SeedBaseline = null;
			return warning;
		}

		marker.SeedBaseline = _collection is null
			? EraBaseline(eras, manifest, active)
			: CollectionBaseline(_collection, manifest, active);
		return null;
	}

	// A compiled craft can refer to synthetic input IDs and a live one to persistent IDs.
	// Compare each set to its own baseline, never the two sets to one another.
	internal static string CollectionBaseline(ItemCollection collection, ItemSeederManifestDocument manifest,
		IEnumerable<SeederManagedRecord> records) =>
		SelectionBaseline(manifest, records, collection, collection.Eras);

	internal static string EraBaseline(IReadOnlyCollection<string> eras, ItemSeederManifestDocument manifest,
		IEnumerable<SeederManagedRecord> records) =>
		SelectionBaseline(manifest, records, null, eras);

	private static string SelectionBaseline(ItemSeederManifestDocument manifest,
		IEnumerable<SeederManagedRecord> records, ItemCollection? collection, IReadOnlyCollection<string> eras)
	{
		var installed = records
			.Where(x => !x.Retired && x.EntityType is not (ItemCollection.RecordType or EraSelectionRecord))
			.OrderBy(x => x.EntityType, StringComparer.Ordinal)
			.ThenBy(x => x.StableKey, StringComparer.Ordinal)
			.Select(x => new { x.EntityType, x.StableKey, x.AppliedFingerprint })
			.ToArray();
		var identities = installed.Select(x => ManagedRecordIdentity(x.EntityType, x.StableKey))
			.ToHashSet(StringComparer.OrdinalIgnoreCase);
		if (collection is not null)
		{
			// Unowned dependencies, for example a pre-existing named liquid, are still selected.
			foreach (var (type, keys) in collection.Selections())
				identities.UnionWith(keys.Select(key => ManagedRecordIdentity(type, key)));
		}

		var entries = manifest.Entries
			.Where(x => identities.Contains(ManagedRecordIdentity(x.EntityType, x.StableKey)) ||
				(collection is null && (x.EraAdmissions.Count == 0 || x.EraAdmissions.Any(eras.Contains))))
			.OrderBy(x => x.EntityType, StringComparer.Ordinal)
			.ThenBy(x => x.StableKey, StringComparer.Ordinal)
			.Select(x => new { x.EntityType, x.StableKey, x.Fingerprint })
			.ToArray();
		return JsonSerializer.Serialize(new
		{
			Catalogue = ItemSeederManifestCatalogue.Fingerprint(entries),
			Installed = ItemSeederManifestCatalogue.Fingerprint(installed)
		});
	}

	private static SeederAssessment AssessCollection(FuturemudDatabaseContext context, SeederManagedRecord marker,
		IEnumerable<SeederManagedRecord> records, ItemSeederManifestDocument manifest)
	{
		ItemCollection collection;
		try
		{
			collection = ItemCollection.Load(ItemCollection.Prefix + marker.StableKey);
			RequireMatchingCollection(marker, collection);
		}
		catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException)
		{
			return new SeederAssessment(SeederAssessmentStatus.Blocked, "Installed collection unavailable.", [], [ex.Message], []);
		}

		var active = records.Where(x => !x.Retired)
			.ToDictionary(x => ManagedRecordIdentity(x.EntityType, x.StableKey), StringComparer.OrdinalIgnoreCase);
		// Foundation and builder liquids can be referenced without taking ownership.
		var liquids = collection.Liquids.Count == 0
			? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
			: context.Liquids.Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
		var missing = collection.Selections().Any(group => group.Keys.Any(key =>
			group.Type == "liquid" ? !liquids.Contains(key) : !active.ContainsKey(ManagedRecordIdentity(group.Type, key))));
		var revised = marker.SeedBaseline != CollectionBaseline(collection, manifest, active.Values);
		return new SeederAssessment(missing || revised ? SeederAssessmentStatus.UpdateAvailable : SeederAssessmentStatus.InstalledCurrent,
			$"Installed collection {collection.Answer}.", [], [],
			["Rerun this collection to reconcile selected stock and preserve builder changes."]);
	}
}
