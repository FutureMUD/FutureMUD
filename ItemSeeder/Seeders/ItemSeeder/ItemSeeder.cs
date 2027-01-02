using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder : IDatabaseSeeder, ISeederAnswerNormalizer
{
	public IReadOnlyDictionary<string, string> NormalizeAnswers(IReadOnlyDictionary<string, string> answers)
	{
		var normalized = new Dictionary<string, string>(answers, StringComparer.OrdinalIgnoreCase);
		if (normalized.TryGetValue("eras", out var eras))
		{
			normalized["eras"] = ItemCollection.IsCollection(eras)
				? eras.Trim().ToLowerInvariant()
				: string.Join(" ", SplitSelectionTokens(eras)
				.Select(x => EraDefinitionsByToken.GetValueOrDefault(x))
				.Where(x => x is not null)
				.Select(x => x!.Key)
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.OrderBy(x => Array.IndexOf(EraDefinitions.Select(y => y.Key).ToArray(), x)));
		}
		if (normalized.TryGetValue("technologyprofile", out var profile))
		{
			normalized["technologyprofile"] = profile.Trim().ToLowerInvariant();
		}
		foreach (var key in new[] { "technologypower", "technologypaper", "technologytelecom", "technologynetworkmedia", "technologyvehicle" })
		{
			if (!normalized.TryGetValue(key, out var value))
			{
				continue;
			}
			normalized[key] = string.Join(", ", value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
		}
		return normalized;
	}

    /// <inheritdoc />
    public IEnumerable<(string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter, Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> SeederQuestions => new List<(string Id, string Question,
            Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
            Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)>
    {
		("eras",
				@"The item seeder includes items from a variety of eras, but you may want to limit the selection to better fit your world. The options are:

    #BAntiquity#0 - Classical antiquity prior to the fall of rome, for europe and near east
    #BMedieval#0 - The medieval period, roughly 500 to 1400 CE
    #BRenaissance#0 - The renaissance period, roughly 1400 to 1600 CE
    #BEarlyModern#0 - The enlightenment and early modern period, roughly 1600 to 1750 CE
    #BIndustrial#0 - Mechanised production, steam, rail, telegraphy and early practical electricity (alias: #3revolution#0)

Modern, Nuclear and Information Age catalogues remain unavailable until their own activation gates pass.


Enter the eras to install, separated by spaces. For a first installation you can instead enter #3collection:<name>#0 for a fixed selection. The bundled #3collection:mirandola-1511#0 selects town, court and church stock for northern Italy in January 1511. A collection must be rerun with the same selection. It cannot be combined with full eras.

What is your choice? ", (context, answers) => true,
				(text, context) =>
				{
					return ValidateSelectionAnswer(text, context);
				}
			),
		("technologyprofile",
				@"Later-era item catalogues use one remembered world technology profile so that stock power, paper, telecommunications, data/media and vehicle-support items remain mutually compatible.

Choose one of #3neutral#0, #3northamerican#0, #3continentaleuropean#0, #3britishirish#0, #3australasian#0, #3japanese#0, #3chinese#0 or #3custom#0.

The custom option composes exact component prototypes already supplied by UsefulSeeder; ItemSeeder does not create component prototypes.

What is your choice? ",
				(context, answers) => HasRequestedIndustrialisedEra(answers),
				(text, context) => ValidateTechnologyProfile(text)),
		("technologypower",
				@"Enter the exact UsefulSeeder component prototype names used by this custom profile for mains power and power conversion, separated by commas.

What is your choice? ",
				(context, answers) => HasSelectedCustomTechnologyProfile(answers),
				(text, context) => ValidateCustomComponentList(text, context, "power")),
		("technologypaper",
				@"Enter the paper format families admitted by this custom profile, separated by commas.

What is your choice? ",
				(context, answers) => HasSelectedCustomTechnologyProfile(answers),
				(text, context) => ValidateCustomText(text, "paper format")),
		("technologytelecom",
				@"Enter the exact UsefulSeeder component prototype names used by this custom profile for telecommunications, separated by commas.

What is your choice? ",
				(context, answers) => HasSelectedCustomTechnologyProfile(answers),
				(text, context) => ValidateCustomComponentList(text, context, "telecommunications")),
		("technologynetworkmedia",
				@"Enter the exact UsefulSeeder component prototype names used by this custom profile for networks and local media, separated by commas.

What is your choice? ",
				(context, answers) => HasSelectedCustomTechnologyProfile(answers),
				(text, context) => ValidateCustomComponentList(text, context, "network and media")),
		("technologyvehicle",
				@"Enter the exact UsefulSeeder component prototype names used by this custom profile for vehicle charging and service connectors, separated by commas.

What is your choice? ",
				(context, answers) => HasSelectedCustomTechnologyProfile(answers),
				(text, context) => ValidateCustomComponentList(text, context, "vehicle service")),
		("scope",
				@"This database already has managed ItemSeeder content. You can reconcile the whole selected-era catalogue, or run the much smaller black-powder support repair when you only need the physical ammunition, tools, tags, weapon items, and gunpowder craft used by muskets and artillery.

Enter #Ball#0 for the complete catalogue, or #Bblackpowder#0 for only black-powder weapon support.

What is your choice? ",
				(context, answers) => !ItemCollection.IsCollection(answers.GetValueOrDefault("eras")) &&
				                      context.SeederManagedRecords.Any(x => x.Seeder == "Items"),
				(text, context) =>
				{
					return text.Trim().ToLowerInvariant() switch
					{
						"" or "all" or "blackpowder" => (true, string.Empty),
						_ => (false, "You must enter either 'all' or 'blackpowder'.")
					};
				}),
	};

    /// <inheritdoc />
    public int SortOrder => 400;

    /// <inheritdoc />
    public string Name => "Items";

    /// <inheritdoc />
    public string Tagline => "A starter collection of items and crafts";

    /// <inheritdoc />
	public string FullDescription => BuildManifestBackedDescription();

	/// <inheritdoc />
	public bool SafeToRunMoreThanOnce => true;

    private Dictionary<string, GameItemComponentProto> _components = new(StringComparer.InvariantCultureIgnoreCase);
	private Dictionary<(long Id, int Revision), string> _componentNamesByKey = [];
	private HashSet<(long ItemId, int ItemRevision, long ComponentId, int ComponentRevision)> _itemComponentKeys = [];
    private Dictionary<string, Tag> _tags = new(StringComparer.InvariantCultureIgnoreCase);
    private Dictionary<string, Tag> _tagsByFullPath = new(StringComparer.InvariantCultureIgnoreCase);
    private Dictionary<string, Material> _materials = new(StringComparer.InvariantCultureIgnoreCase);
	private Dictionary<long, string> _materialNamesById = [];
    private Dictionary<string, Liquid> _liquids = new(StringComparer.InvariantCultureIgnoreCase);
    private Dictionary<string, FutureProg> _progs = new(StringComparer.InvariantCultureIgnoreCase);
    private DictionaryWithDefault<string, TraitDefinition> _traits = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, GameItemProto> _items = new(StringComparer.InvariantCultureIgnoreCase);
	private Dictionary<string, GameItemProto> _itemsByStableReference = new(StringComparer.OrdinalIgnoreCase);
	private Dictionary<long, GameItemProto> _itemsById = [];
	private HashSet<long> _preexistingItemIds = [];
	private Dictionary<long, string> _itemStableReferencesById = [];
	private Dictionary<string, IReadOnlyList<GameItemProto>> _legacyItemsByShortDescription =
		new(StringComparer.OrdinalIgnoreCase);
	private Dictionary<string, SeederManagedRecord> _managedRecordsByIdentity =
		new(StringComparer.OrdinalIgnoreCase);
	private Dictionary<string, Craft> _craftsByNameAndCategory = new(StringComparer.OrdinalIgnoreCase);
	private ILookup<long, Craft> _initialCraftsById = Array.Empty<Craft>().ToLookup(x => x.Id);
	private ILookup<string, Craft> _initialCraftsByName = Array.Empty<Craft>().ToLookup(x => x.Name);
	private long _nextItemId = 1;
	private long _nextCraftId = 1;
	private long _nextCraftInputId = 1;
	private bool _deferCraftProductSave;
	private int _deferredCraftPersistenceCount;
	private Stopwatch? _progressStopwatch;
	private int _progressStage;
	private int _progressStageCount;

    private FuturemudDatabaseContext? _context;
    private IReadOnlyDictionary<string, string>? _questionAnswers;
    private readonly List<string> _missingTags = new();
    private Account _dbAccount = null!;
    private DateTime _now = DateTime.UtcNow;

    private void InitialiseDependencies()
    {
		_activeCrafts = null;
		_retainedManagedTagParents.Clear();
		_activeCrafts = null;
		_traitGateProgRows = null;
		_pendingGeneratedManifestIdentities.Clear();
		if (_context is null)
		{
			throw new ApplicationException("Context cannot be null at this point.");
		}

		_managedRecordsByIdentity = _manifestCaptureOnly
			? new Dictionary<string, SeederManagedRecord>(StringComparer.OrdinalIgnoreCase)
			: _context.SeederManagedRecords
				.Where(x => x.Seeder == Name)
				.AsEnumerable()
				.GroupBy(x => ManagedRecordIdentity(x.EntityType, x.StableKey), StringComparer.OrdinalIgnoreCase)
				.ToDictionary(x => x.Key, x => x.OrderByDescending(record => record.AppliedAt).First(),
					StringComparer.OrdinalIgnoreCase);

		var componentPrototypes = _context.GameItemComponentProtos.Local
			.AsEnumerable()
			.Concat(_context.GameItemComponentProtos
				.Include(x => x.EditableItem)
				.AsEnumerable())
			.GroupBy(x => (x.Id, x.RevisionNumber))
			.Select(x => x.First())
			.ToArray();
		_components = componentPrototypes
			.GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
			.ToDictionary(
				x => x.Key,
				x => x.FirstOrDefault(y => y.EditableItem?.RevisionStatus == 4) ??
				     x.FirstOrDefault(y => y.EditableItem?.RevisionStatus is 1 or 2) ??
				     x.OrderByDescending(y => y.RevisionNumber).First(),
				StringComparer.OrdinalIgnoreCase);
		_componentNamesByKey = componentPrototypes
			.ToDictionary(x => (x.Id, x.RevisionNumber), x => x.Name);
		_itemComponentKeys = _context.GameItemProtosGameItemComponentProtos
			.AsNoTracking()
			.Select(x => new ValueTuple<long, int, long, int>(
				x.GameItemProtoId,
				x.GameItemProtoRevision,
				x.GameItemComponentProtoId,
				x.GameItemComponentRevision))
			.ToHashSet();
        _tags = _context.Tags
            .AsEnumerable()
            .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(tag => tag.Id).First(), StringComparer.OrdinalIgnoreCase);
        var tagList = _context.Tags.ToList();
        var tagsById = tagList.ToDictionary(x => x.Id);
        Dictionary<long, string> fullPathCache = new();
        string BuildTagFullPath(Tag tag)
        {
            if (fullPathCache.TryGetValue(tag.Id, out var cached))
            {
                return cached;
            }

			Tag? parent = null;
            if (tag.ParentId is not null)
            {
                tagsById.TryGetValue(tag.ParentId.Value, out parent);
            }
            else if (tag.Parent is not null)
            {
                parent = tag.Parent;
            }

            var path = parent is null
                ? tag.Name
                : $"{BuildTagFullPath(parent)} / {tag.Name}";
            fullPathCache[tag.Id] = path;
            return path;
        }

        _tagsByFullPath = tagList
            .GroupBy(BuildTagFullPath, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(tag => tag.Id).First(), StringComparer.OrdinalIgnoreCase);
		var materialGroups = _context.Materials
			.AsEnumerable()
			.GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
			.ToArray();
		var liquidGroups = _context.Liquids
			.AsEnumerable()
			.GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
			.ToArray();
		if (!_manifestCaptureOnly)
		{
			var ambiguousMaterials = materialGroups.Where(x => x.Count() > 1).Select(x => x.Key).ToArray();
			var ambiguousLiquids = liquidGroups.Where(x => x.Count() > 1).Select(x => x.Key).ToArray();
			if (ambiguousMaterials.Length > 0 || ambiguousLiquids.Length > 0)
			{
				throw new InvalidOperationException(
					$"ItemSeeder preflight found ambiguous canonical identities. Materials: {ambiguousMaterials.ListToString()}; liquids: {ambiguousLiquids.ListToString()}.");
			}
		}

		_materials = materialGroups.ToDictionary(x => x.Key, x => x.OrderBy(y => y.Id).First(),
			StringComparer.OrdinalIgnoreCase);
		_materialNamesById = _materials.Values.ToDictionary(x => x.Id, x => x.Name);
		_liquids = liquidGroups.ToDictionary(x => x.Key, x => x.OrderBy(y => y.Id).First(),
			StringComparer.OrdinalIgnoreCase);
		_nextItemId = _context.GameItemProtos.Any()
            ? _context.GameItemProtos.Max(x => x.Id) + 1
            : 1;
        _dbAccount = _context.Accounts.First();

        foreach (TraitDefinition trait in _context.TraitDefinitions)
        {
            _traits[trait.Name] = trait;
        }
		IndexStockSkillPackageTraitAliases();

		var itemPrototypes = _context.GameItemProtos
			.Include(x => x.EditableItem)
			.Include(x => x.GameItemProtosTags)
			.Include(x => x.GameItemProtosGameItemComponentProtos)
			.AsEnumerable()
			.ToArray();
		var activeStableReferenceConflicts = itemPrototypes
			.Where(x => !string.IsNullOrWhiteSpace(x.UniqueName) && x.EditableItem?.RevisionStatus is 1 or 2 or 4)
			.GroupBy(x => x.UniqueName, StringComparer.OrdinalIgnoreCase)
			.Where(x => x.Select(y => y.Id).Distinct().Count() > 1)
			.Select(x => $"{x.Key} ({string.Join(", ", x.Select(y => y.Id).Distinct().OrderBy(y => y))})")
			.ToArray();
		if (activeStableReferenceConflicts.Length > 0)
		{
			throw new InvalidOperationException(
				$"ItemSeeder preflight found stable references active on multiple logical IDs: {string.Join("; ", activeStableReferenceConflicts)}.");
		}

		_items = new Dictionary<string, GameItemProto>(StringComparer.InvariantCultureIgnoreCase);
		_preexistingItemIds = itemPrototypes.Select(x => x.Id).ToHashSet();
		_itemsByStableReference = new(StringComparer.OrdinalIgnoreCase);
		_itemsById = [];
		_itemStableReferencesById = [];
		_legacyItemsByShortDescription = itemPrototypes
			.Where(x => string.IsNullOrWhiteSpace(x.UniqueName))
			.GroupBy(x => x.ShortDescription, StringComparer.OrdinalIgnoreCase)
			.ToDictionary(x => x.Key, x => (IReadOnlyList<GameItemProto>)x.ToArray(), StringComparer.OrdinalIgnoreCase);
		foreach (var group in itemPrototypes.GroupBy(x => x.Id))
		{
			var item = group.FirstOrDefault(x => x.EditableItem?.RevisionStatus == 4) ??
			           group.FirstOrDefault(x => x.EditableItem?.RevisionStatus is 1 or 2) ??
			           group.OrderByDescending(x => x.RevisionNumber).First();
			_itemsById[item.Id] = item;
			if (!string.IsNullOrWhiteSpace(item.UniqueName))
			{
				_items[item.UniqueName] = item;
				_itemsByStableReference[item.UniqueName] = item;
				_itemStableReferencesById[item.Id] = item.UniqueName;
			}
		}

		foreach (var group in itemPrototypes.GroupBy(x => x.ShortDescription, StringComparer.OrdinalIgnoreCase)
		         .Where(x => x.Select(y => y.Id).Distinct().Count() == 1))
		{
			var item = group.FirstOrDefault(x => x.EditableItem?.RevisionStatus == 4) ??
			           group.FirstOrDefault(x => x.EditableItem?.RevisionStatus is 1 or 2) ??
			           group.OrderByDescending(x => x.RevisionNumber).First();
			_items[group.Key] = item;
		}

		// Local is a view of the current EF batch, not the catalogue. Flushes detach
		// persisted rows, including existing crafts we may not have visited yet.
		var initialCrafts = _context.Crafts.Local.ToArray()
			.Concat(_context.Crafts.AsNoTracking().AsSplitQuery()
				.Include(x => x.EditableItem)
				.Include(x => x.CraftPhases)
				.Include(x => x.CraftInputs)
				.Include(x => x.CraftTools)
				.Include(x => x.CraftProducts))
			.DistinctBy(x => (x.Id, x.RevisionNumber))
			.ToArray();
		_initialCraftsById = initialCrafts.ToLookup(x => x.Id);
		_initialCraftsByName = initialCrafts.ToLookup(x => CraftLookupKey(x.Name, x.Category),
			StringComparer.OrdinalIgnoreCase);
		_craftsByNameAndCategory = _initialCraftsByName.ToDictionary(x => x.Key,
			x => x.OrderBy(craft => craft.Id).First(), StringComparer.OrdinalIgnoreCase);
    }

    /// <inheritdoc />
    public string SeedData(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> questionAnswers)
    {
        _context = context;
		if (!_manifestCaptureOnly)
		{
			ItemSeederManifestCatalogue.LoadForRuntime();
		}

		var answer = questionAnswers.GetValueOrDefault("eras");
		_collection = ItemCollection.IsCollection(answer) ? ItemCollection.Load(answer!) : null;
		_manifestEntries.Clear();
		_manifestResults.Clear();
		_customizedManifestAggregates.Clear();
		_capturedToolTags.Clear();
		if (!_manifestCaptureOnly) CheckInstalledCollection(context, _collection);
		if (_collection is not null && IsBlackPowderOnlyScope(questionAnswers))
			throw new InvalidOperationException("A collection must be reconciled as a whole.");
		var resolvedEras = _collection is null ? ResolveSelectedEras(context, questionAnswers)
			: ImplementedEraKeys.Where(_collection.Eras.Contains).ToArray();
		_questionAnswers = new Dictionary<string, string>(questionAnswers, StringComparer.OrdinalIgnoreCase)
		{
			["eras"] = string.Join(" ", resolvedEras)
		};
		BeginProgressReporting(_questionAnswers);
		using var transaction = context.Database.IsRelational() ? context.Database.BeginTransaction() : null;
		try
		{
		RunSeedStage("Loading item prerequisites", InitialiseDependencies);
		var blackPowderOnly = IsBlackPowderOnlyScope(_questionAnswers);
		if (!blackPowderOnly && HasAnyEra(_questionAnswers["eras"], "industrial"))
		{
			RunSeedStage(_manifestCaptureOnly
				? "Preparing Industrialised clothing manifest capture"
				: "Validating Industrialised item and clothing prerequisites", () =>
			{
				var profile = ResolveIndustrialisedTechnologyProfile();
				if (_manifestCaptureOnly)
				{
					PrepareIndustrialisedClothingManifestCapture(_questionAnswers["eras"], profile);
					return;
				}
				ValidateIndustrialisedTechnologyProfileImmutability(profile);
				ValidateIndustrialisedCataloguePrerequisites(profile);
				ValidateIndustrialisedClothingPrerequisites(_questionAnswers["eras"], profile);
			});
		}
		if (_collection is null && !_manifestCaptureOnly && _questionAnswers.TryGetValue("eras", out var requestedEras) && HasAnyEra(requestedEras, "renaissance"))
		{
			RunSeedStage("Validating Renaissance military prerequisites", ValidateRenaissanceMilitaryPrerequisites);
		}
		if (!blackPowderOnly && !_manifestCaptureOnly && _questionAnswers.TryGetValue("eras", out requestedEras) &&
			HasAnyEra(requestedEras, "renaissance", "earlymodern"))
		{
			// Collections validate each selected definition at installation.
			if (_collection is null)
				RunSeedStage("Validating Renaissance and Early Modern jewellery and door prerequisites",
					ValidateRenaissanceEarlyModernJewelleryDoorsPrerequisites);
			RunSeedStage("Validating historical medical prerequisites",
				() => ValidateHistoricalMedicalPrerequisites(requestedEras));
		}
		if (blackPowderOnly)
		{
			SeedBlackPowderWeaponSupportItems();
			RunSeedStage("Saving black-powder item changes before crafting", SaveItemChangesBeforeCrafting);
			RunSeedStage("Creating black-powder crafting support progs", () =>
			{
				using var manifestModule = UseManifestModule("foundations");
				CreateProgs();
			});
			SeedBlackPowderCraftsOnly();
			RunSeedStage("Saving black-powder item and craft changes", SaveManifestChanges);
			transaction?.Commit();
			Console.WriteLine($"[Item Seeder] Completed in {_progressStopwatch!.Elapsed.TotalSeconds:N1}s.");

			var focusedSummary = BuildManifestResultSummary();
			return string.IsNullOrWhiteSpace(focusedSummary)
				? "The black-powder support reconciliation completed successfully."
				: $"The black-powder support reconciliation completed successfully.{Environment.NewLine}{focusedSummary}";
		}

        SeedReworkItems();
		if (_questionAnswers.TryGetValue("eras", out var selectedEras) &&
			HasAnyEra(selectedEras, "antiquity", "medieval", "renaissance", "earlymodern", "industrial"))
		{
			RunSeedStage("Saving item changes before crafting", SaveItemChangesBeforeCrafting);
		}

		RunSeedStage("Creating crafting support progs", () =>
		{
			using var manifestModule = UseManifestModule("foundations");
			CreateProgs();
		});
        SeedCrafts();
		if (_questionAnswers.TryGetValue("eras", out var eras))
		{
			if (ParseVehicleEraTokens(eras).Count > 0)
			{
				RunSeedStage("Creating vehicle items and prototypes", () =>
				{
					using var manifestModule = UseManifestModule("vehicles", ParseVehicleEraTokens(eras).ToArray());
					SeedVehicleItemsAndPrototypes(eras);
				});
			}
		}
		var incomplete = CompleteSelection(resolvedEras);
		RetireMissingManagedRecords();
		if (!_manifestCaptureOnly)
		{
			RunSeedStage("Saving item and craft changes", SaveManifestChanges);
		}
		if (_manifestCaptureOnly)
		{
			transaction?.Rollback();
		}
		else
		{
			transaction?.Commit();
		}
		Console.WriteLine($"[Item Seeder] Completed in {_progressStopwatch!.Elapsed.TotalSeconds:N1}s.");

		var summary = BuildManifestResultSummary();
		if (incomplete is not null) return $"{incomplete}{Environment.NewLine}{summary}";
		return string.IsNullOrWhiteSpace(summary)
			? "The operation completed successfully."
			: $"The operation completed successfully.{Environment.NewLine}{summary}";
		}
		catch
		{
			transaction?.Rollback();
			throw;
		}
    }

	private void BeginProgressReporting(IReadOnlyDictionary<string, string> questionAnswers)
	{
		_progressStopwatch = Stopwatch.StartNew();
		_progressStage = 0;
		if (IsBlackPowderOnlyScope(questionAnswers))
		{
			var focusedEras = questionAnswers.GetValueOrDefault("eras", string.Empty);
			_progressStageCount = 6 +
			                      new[] { "renaissance", "earlymodern" }
				                      .Count(era => HasAnyEra(focusedEras, era)) +
			                      (HasAnyEra(focusedEras, "renaissance") ? 1 : 0);
			return;
		}

		// In-memory manifest capture skips database-only prerequisite and final-save stages.
		_progressStageCount = _manifestCaptureOnly ? 3 : 4;

		if (!questionAnswers.TryGetValue("eras", out var eras))
		{
			return;
		}

		if (HasAnyEra(eras, "antiquity", "medieval", "renaissance", "earlymodern"))
		{
			_progressStageCount += 2;
		}

		if (HasAnyEra(eras, "industrial"))
		{
			_progressStageCount += 4; // Preflight or capture preparation, catalogue items, outfits and crafts.
		}

		if (!_manifestCaptureOnly && _collection is null && HasAnyEra(eras, "renaissance"))
		{
			_progressStageCount++;
		}

		if (!_manifestCaptureOnly && HasAnyEra(eras, "renaissance", "earlymodern"))
		{
			_progressStageCount += _collection is null ? 2 : 1;
		}

		if (HasAnyEra(eras, "antiquity", "medieval", "renaissance", "earlymodern", "industrial"))
		{
			_progressStageCount++;
		}

		_progressStageCount += new[] { "antiquity", "medieval", "renaissance", "earlymodern" }
			.Count(era => eras.Contains(era, StringComparison.InvariantCultureIgnoreCase));

		if (HasAnyEra(eras, "antiquity", "medieval", "renaissance", "earlymodern"))
		{
			_progressStageCount++;
		}

		if (ParseVehicleEraTokens(eras).Count > 0)
		{
			_progressStageCount++;
		}
	}

	private static bool IsBlackPowderOnlyScope(IReadOnlyDictionary<string, string>? questionAnswers)
	{
		return questionAnswers?.TryGetValue("scope", out var scope) == true &&
		       scope.Equals("blackpowder", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsBlackPowderOnlyScopeForTesting(IReadOnlyDictionary<string, string>? questionAnswers)
	{
		return IsBlackPowderOnlyScope(questionAnswers);
	}

	private void RunSeedStage(string description, Action action)
	{
		if (_progressStopwatch is null)
		{
			action();
			return;
		}

		_progressStage++;
		var startingItemCount = CountNewEntities<GameItemProto>();
		var startingCraftCount = CountNewEntities<Craft>();
		var stageStopwatch = Stopwatch.StartNew();
		Console.WriteLine($"[Item Seeder] [{_progressStage}/{_progressStageCount}] {description}...");
		action();

		var newItemCount = CountNewEntities<GameItemProto>() - startingItemCount;
		var newCraftCount = CountNewEntities<Craft>() - startingCraftCount;
		var additions = new List<string>();
		if (newItemCount > 0)
		{
			additions.Add($"{newItemCount:N0} new item{(newItemCount == 1 ? string.Empty : "s")}");
		}

		if (newCraftCount > 0)
		{
			additions.Add($"{newCraftCount:N0} new craft{(newCraftCount == 1 ? string.Empty : "s")}");
		}

		var additionSummary = additions.Count == 0 ? string.Empty : $"; {additions.ListToString()}";
		Console.WriteLine(
			$"[Item Seeder] [{_progressStage}/{_progressStageCount}] Completed in {stageStopwatch.Elapsed.TotalSeconds:N1}s{additionSummary}.");
	}

	private int CountNewEntities<TEntity>() where TEntity : class
	{
		return _context!.ChangeTracker
			.Entries<TEntity>()
			.Count(x => x.State == EntityState.Added);
	}

	private void SaveItemChangesBeforeCrafting()
	{
		if (_manifestCaptureOnly)
		{
			return;
		}

		SaveManifestChanges();
		DetachTrackedEntities(entity => entity is GameItemProto or
			GameItemComponent or
			GameItemProtosDefaultVariable or
			GameItemProtosGameItemComponentProtos or
			GameItemProtosOnLoadProgs or
			GameItemProtosTags or
			GameItemProtoExtraDescription or
			SeederManagedRecord or
			EditableItem);
	}

	private void DetachTrackedEntities(Func<object, bool> predicate)
	{
		foreach (var entry in _context!.ChangeTracker.Entries()
			         .Where(x => predicate(x.Entity))
			         .ToList())
		{
			entry.State = EntityState.Detached;
		}
	}

    /// <inheritdoc />
    public SeederMetadata Metadata => ItemPackageMetadata.Items;

    public ShouldSeedResult ShouldSeedData(FuturemudDatabaseContext context)
    {
        if (Metadata.Prerequisites.Any(prerequisite => !prerequisite.IsSatisfied(context)))
        {
            return ShouldSeedResult.PrerequisitesNotMet;
        }

		return context.SeederManagedRecords.Any(x => x.Seeder == Name && !x.Retired)
			? ShouldSeedResult.MayAlreadyBeInstalled
			: ShouldSeedResult.ReadyToInstall;
    }

	/// <inheritdoc />
	public SeederAssessment AssessSeedData(FuturemudDatabaseContext context)
	{
		var missingPrerequisites = Metadata.Prerequisites
			.Where(x => !x.IsSatisfied(context))
			.Select(x => x.Description)
			.ToArray();
		if (missingPrerequisites.Length > 0)
		{
			return new SeederAssessment(SeederAssessmentStatus.Blocked,
				"Required ItemSeeder foundations are missing.", missingPrerequisites, [], []);
		}

		ItemSeederManifestDocument manifest;
		try
		{
			manifest = ItemSeederManifestCatalogue.LoadForRuntime();
		}
		catch (Exception exception)
		{
			return new SeederAssessment(SeederAssessmentStatus.Blocked,
				"The executable ItemSeeder manifest is missing or invalid.", [], [exception.Message], []);
		}

		var records = context.SeederManagedRecords
			.Where(x => x.Seeder == Name)
			.AsEnumerable()
			.ToArray();
		var markers = records.Where(x => x.EntityType == ItemCollection.RecordType).ToArray();
		if (markers.Length > 1 || (markers.Length == 0 &&
		    ItemCollection.IsCollection(SeederAnswerMemory.GetLatestSeederAnswer(context, Name, "eras"))))
		{
			return new SeederAssessment(SeederAssessmentStatus.Blocked, "Inconsistent collection provenance.", [],
				["Restore the original Items collection record before rerunning."], []);
		}
		if (markers.Length == 1) return AssessCollection(context, markers[0], records, manifest);

		if (records.Length == 0)
		{
			return new SeederAssessment(SeederAssessmentStatus.ReadyToInstall,
				"No ItemSeeder provenance is installed.", [], [],
				[$"{manifest.Entries.Count:N0} manifest aggregates are available across the implemented eras."]);
		}

		// A legacy world establishes this baseline on its next complete run. The all-era
		// inventory contains variants and shared records that no individual world requires.
		var selections = records.Where(x => !x.Retired && x.EntityType == EraSelectionRecord).ToArray();
		var updateAvailable = selections.Length != 1 ||
		                      selections[0].SeedBaseline != EraBaseline(ParseEraTokens(selections[0].StableKey), manifest, records);
		return updateAvailable
			? new SeederAssessment(SeederAssessmentStatus.UpdateAvailable,
				"Run Items to establish its installation baseline or reconcile changes to the catalogue or ownership records.", [], [],
				["A rerun will repair untouched stock and preserve customized aggregates."])
			: new SeederAssessment(SeederAssessmentStatus.InstalledCurrent,
				"Installed ItemSeeder provenance matches the current manifest.", [], [],
				["Rerun to add another implemented era; installed eras are never removed."]);
	}

    /// <inheritdoc />
    public bool Enabled => true;

	private static readonly string[] BeltCapacityWearComponents =
	[
		"Wear_Waist",
		"Wear_Sash",
		"Wear_Bandolier"
	];

	private static readonly string[] BeltLikeItemTerms =
	[
		"baldric",
		"bandolier",
		"belt",
		"crossbelt",
		"cummerbund",
		"girdle",
		"harness",
		"obi",
		"sash"
	];

	private static readonly string[] SixSlotBeltItemTerms =
	[
		"baldric",
		"bandolier",
		"crossbelt",
		"harness",
		"obi",
		"sash"
	];

	GameItemProto? CreateItem(string stableReference,
												  string noun,
												  string sdesc,
												  string? ldesc,
												  string fdesc,
												  SizeCategory size,
												  ItemQuality quality,
												  double weightInGrams,
												  decimal inherentCost,
												  bool skinnable,
												  bool hideFromPlayers,
												  string material,
												  IEnumerable<string> tags,
												  IEnumerable<string> components,
												  string? morphToUniqueReference,
												  string? morphEmote,
												  TimeSpan? morphTimer,
												  string? destroyedItemUniqueReference,
												  string? builderNotes = null,
												  bool allowLegacyShortDescriptionMatch = true,
												  [System.Runtime.CompilerServices.CallerFilePath] string sourceFile = "",
												  [System.Runtime.CompilerServices.CallerLineNumber] int sourceLine = 0,
												  [System.Runtime.CompilerServices.CallerMemberName] string sourceMember = "")
	{
		if (CatalogueAuthoringTrace is { } trace && !sourceFile.Replace('\\', '/').EndsWith("/Catalogue/CatalogueInstaller.cs", StringComparison.Ordinal))
		{
			var rawTags = tags.ToArray();
			var rawComponents = components.ToArray();
			tags = rawTags;
			components = rawComponents;
			trace(new(sourceFile.Replace('\\', '/'), sourceLine, sourceMember,
				_materials.TryGetValue(material, out var sourceMaterial) ? sourceMaterial.BehaviourType : null,
				new CatalogueItemDefinition
				{
					Metadata = new(stableReference, _activeManifestModule, _activeManifestEras.ToArray(), [],
						morphToUniqueReference is null && destroyedItemUniqueReference is null ? ItemSeederOwnershipPolicy.StockAggregate : ItemSeederOwnershipPolicy.RequiredRelationship,
						CatalogueReadiness.ProductionReady, $"{sourceFile.Replace('\\', '/')}:{sourceLine}", []),
					Noun = noun, ShortDescription = sdesc, LongDescription = ldesc, FullDescription = fdesc,
					Size = size, Quality = quality, WeightInGrams = weightInGrams, Cost = inherentCost,
					Skinnable = skinnable, HiddenFromPlayers = hideFromPlayers, Material = material,
					Tags = rawTags, Components = rawComponents, MorphToStableReference = morphToUniqueReference,
					MorphEmote = morphEmote, MorphSeconds = morphTimer is null ? null : (int)morphTimer.Value.TotalSeconds,
					DestroyedItemStableReference = destroyedItemUniqueReference, BuilderNotes = builderNotes,
					AllowLegacyShortDescriptionMatch = allowLegacyShortDescriptionMatch
				}));
		}
		var tagList = BuildReworkItemTagList(tags);
		if (_manifestCaptureOnly && IncludesItem(stableReference))
			_capturedToolTags.UnionWith(tagList.SelectMany(CaptureTagNames));
		_definitionCapture?.Supplement("item", stableReference, new { BuilderNotes = builderNotes, AllowLegacyShortDescriptionMatch = allowLegacyShortDescriptionMatch });
		var componentList = EnsureBeltCapacityComponent(noun, sdesc, tagList, components);
		var definition = BuildItemManifestDefinition(
			stableReference,
			noun,
			sdesc,
			ldesc,
			fdesc,
			(int)size,
			(int)quality,
			weightInGrams,
			inherentCost,
			skinnable,
			hideFromPlayers,
			material,
			tagList,
			componentList,
			morphToUniqueReference,
			morphEmote,
			morphTimer,
			destroyedItemUniqueReference);
		var lifecycleDependencies = new[] { morphToUniqueReference, destroyedItemUniqueReference }
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => $"item:{x}")
			.ToArray();
		var manifestEntry = RegisterManifestAggregate(
			"item",
			stableReference,
			definition,
			lifecycleDependencies,
			morphToUniqueReference is null && destroyedItemUniqueReference is null
				? ItemSeederOwnershipPolicy.StockAggregate
				: ItemSeederOwnershipPolicy.RequiredRelationship);
		if (_manifestCaptureOnly)
		{
			if (!_materials.TryGetValue(definition.Material, out var capturedMaterial))
			{
				capturedMaterial = new Material
				{
					Id = -(_materials.Count + 1L),
					Name = definition.Material,
					MaterialDescription = definition.Material
				};
				_materials[definition.Material] = capturedMaterial;
			}

			var capturedItem = new GameItemProto
			{
				Id = _nextItemId++,
				RevisionNumber = 0,
				Name = definition.Noun,
				UniqueName = GameItemProtoLookupExtensions.NormaliseUniqueName(stableReference),
				ShortDescription = definition.ShortDescription,
				LongDescription = definition.LongDescription,
				FullDescription = definition.FullDescription,
				Keywords = definition.Keywords,
				MaterialId = capturedMaterial.Id,
				Size = definition.Size,
				Weight = definition.WeightInGrams,
				BaseItemQuality = definition.Quality,
				CostInBaseCurrency = definition.Cost,
				PermitPlayerSkins = definition.Skinnable,
				IsHiddenFromPlayers = definition.HiddenFromPlayers,
				MorphTimeSeconds = definition.MorphTimeSeconds,
				MorphEmote = definition.MorphEmote,
				BuilderNotes = null
			};
			foreach (var path in tagList.Distinct(StringComparer.OrdinalIgnoreCase))
			{
				if (!_tagsByFullPath.TryGetValue(path, out var tag)) continue;
				capturedItem.GameItemProtosTags.Add(new GameItemProtosTags
				{
					GameItemProto = capturedItem, GameItemProtoId = capturedItem.Id,
					GameItemProtoRevisionNumber = capturedItem.RevisionNumber, TagId = tag.Id, Tag = tag
				});
			}
			foreach (var name in componentList.Where(name => !string.IsNullOrWhiteSpace(name)))
			{
				if (!_components.TryGetValue(name, out var component)) continue;
				capturedItem.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
				{
					GameItemProto = capturedItem, GameItemProtoId = capturedItem.Id,
					GameItemProtoRevision = capturedItem.RevisionNumber, GameItemComponent = component,
					GameItemComponentProtoId = component.Id, GameItemComponentRevision = component.RevisionNumber
				});
			}
			CacheReworkItem(stableReference, capturedItem);
			return capturedItem;
		}

		var managedRecord = FindManagedRecord(manifestEntry.EntityType, manifestEntry.StableKey);
		var existing = _clothingPhysicalDefinitions.ContainsKey(stableReference)
			? ResolveClothingPhysicalItem(definition, IndustrialisedCatalogue.Clothing.Bases.Single(x => x.ItemReference == stableReference).Source)
			: FindItemByStableReference(stableReference);
		if (managedRecord?.LogicalId is { } ownedId && existing is null && IsMedicalItem(stableReference))
			throw new InvalidOperationException($"Missing or renamed medical item {stableReference} (owned ID {ownedId}). Resolve its identity before reinstallation.");
		if (existing is null && allowLegacyShortDescriptionMatch)
		{
			existing = FindExactLegacyItemMatch(stableReference, sdesc, definition);
		}

		if (existing is not null)
		{
			if (_manifestCaptureOnly)
			{
				CacheReworkItem(stableReference, existing);
				return existing;
			}

			if (managedRecord is not null && managedRecord.LogicalId is not null && managedRecord.LogicalId != existing.Id)
			{
				IncrementManifestResult(manifestEntry.Module, x => x with { Blocked = x.Blocked + 1 });
				throw new InvalidOperationException(
					$"ItemSeeder ownership conflict for item:{stableReference}: provenance names logical ID {managedRecord.LogicalId:N0}, but the active stable reference resolves to {existing.Id:N0}.");
			}

			// The canonical item fingerprint uses the managed stable key, not mutable UniqueName.
			// A renamed clothing target must therefore be explicitly preserved as customised.
			if (managedRecord is not null && IsRenamedClothingPhysicalItem(existing, stableReference))
			{
				MarkManifestAggregateCustomized(manifestEntry.EntityType, manifestEntry.StableKey);
				IncrementManifestResult(manifestEntry.Module, x => x with { Customized = x.Customized + 1 });
				CacheReworkItem(stableReference, existing);
				return existing;
			}
			var liveDefinition = BuildLiveItemManifestDefinition(existing, stableReference);
			void CheckMedicalTransition()
			{
				if (IsMedicalItem(stableReference) &&
				    !liveDefinition.Components.SequenceEqual(definition.Components, StringComparer.OrdinalIgnoreCase))
					ProtectMedicalStock(existing, stableReference);
			}
			var liveFingerprint = GetCompatibleItemFingerprint(liveDefinition,
				managedRecord?.AppliedFingerprint ?? manifestEntry.Fingerprint, definition.Cost);
			if (managedRecord is null && !liveFingerprint.Equals(manifestEntry.Fingerprint, StringComparison.OrdinalIgnoreCase))
			{
				IncrementManifestResult(manifestEntry.Module, x => x with { Blocked = x.Blocked + 1 });
				throw new InvalidOperationException(
					$"Unmanaged item conflict for stable reference '{stableReference}'. The uniquely matched record does not have the stock signature and will not be claimed or overwritten.");
			}

			if (managedRecord is not null &&
			    !liveFingerprint.Equals(managedRecord.AppliedFingerprint, StringComparison.OrdinalIgnoreCase))
			{
				if (IsRepairableMissingItemStock(liveDefinition, definition))
				{
					CheckMedicalTransition();
					ApplyItemManifestDefinition(existing, definition, tagList, componentList, builderNotes);
					CacheReworkItem(stableReference, existing);
					ApplyItemLifecycleSettings(existing, morphToUniqueReference, morphEmote, morphTimer, destroyedItemUniqueReference);
					RecordAppliedManifestEntry(manifestEntry, existing.Id, existing.RevisionNumber);
					IncrementManifestResult(manifestEntry.Module, x => x with { Updated = x.Updated + 1 });
					return existing;
				}

				MarkManifestAggregateCustomized(manifestEntry.EntityType, manifestEntry.StableKey);
				IncrementManifestResult(manifestEntry.Module, x => x with { Customized = x.Customized + 1 });
				CacheReworkItem(stableReference, existing);
				return existing;
			}

			CheckMedicalTransition();
			var changed = !liveFingerprint.Equals(manifestEntry.Fingerprint, StringComparison.OrdinalIgnoreCase);
			ApplyItemManifestDefinition(existing, definition, tagList, componentList, builderNotes,
				replaceStockLinks: managedRecord is not null);
			CacheReworkItem(stableReference, existing);
			ApplyItemLifecycleSettings(existing, morphToUniqueReference, morphEmote, morphTimer, destroyedItemUniqueReference);
			RecordAppliedManifestEntry(manifestEntry, existing.Id, existing.RevisionNumber);
			IncrementManifestResult(manifestEntry.Module,
				x => changed ? x with { Updated = x.Updated + 1 } : x with { Unchanged = x.Unchanged + 1 });
			return existing;
		}

		GameItemProto dbitem = new()
		{
			Id = _nextItemId++,
			Name = noun.ToLowerInvariant(),
			UniqueName = GameItemProtoLookupExtensions.NormaliseUniqueName(stableReference),
			BuilderNotes = null,
			Keywords = definition.Keywords,
			MaterialId = _materials[material].Id,
			EditableItem = new EditableItem
			{
				RevisionNumber = 0,
				RevisionStatus = 4,
				BuilderAccountId = _dbAccount.Id,
				BuilderDate = _now,
				BuilderComment = "Auto-generated by the system",
				ReviewerAccountId = _dbAccount.Id,
				ReviewerComment = "Auto-generated by the system",
				ReviewerDate = _now
			},
			RevisionNumber = 0,
			Size = (int)size,
			Weight = weightInGrams,
			ReadOnly = false,
			LongDescription = ldesc,
			BaseItemQuality = (int)quality,
			ShortDescription = sdesc,
			FullDescription = fdesc,
			PermitPlayerSkins = skinnable,
			CostInBaseCurrency = inherentCost,
			IsHiddenFromPlayers = hideFromPlayers,
			MorphTimeSeconds = 0,
			MorphEmote = "$0 $?1|morphs into $1|decays into nothing$.",
		};
		var addedTagIds = new HashSet<long>();
		foreach (string item in tagList.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			if (string.IsNullOrEmpty(item))
			{
				continue;
			}

			if (!_tagsByFullPath.ContainsKey(item))
			{
				return null;
			}

			var tagId = _tagsByFullPath[item].Id;
			if (!addedTagIds.Add(tagId))
			{
				continue;
			}

			dbitem.GameItemProtosTags.Add(new GameItemProtosTags
			{
				GameItemProto = dbitem,
				TagId = tagId
			});
		}

		foreach (string item in componentList)
		{
			if (string.IsNullOrEmpty(item))
			{
				continue;
			}

			if (!_components.ContainsKey(item))
			{
				return null;
			}

			dbitem.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
			{
				GameItemProto = dbitem,
				GameItemComponent = _components[item]
			});
		}

		_context!.GameItemProtos.Add(dbitem);
		CacheReworkItem(stableReference, dbitem);
		ApplyItemLifecycleSettings(dbitem, morphToUniqueReference, morphEmote, morphTimer, destroyedItemUniqueReference);
		RecordAppliedManifestEntry(manifestEntry, dbitem.Id, dbitem.RevisionNumber);
		IncrementManifestResult(manifestEntry.Module, x => x with { Inserted = x.Inserted + 1 });
		return dbitem;
	}

	private static IReadOnlyCollection<string> EnsureBeltCapacityComponent(
		string noun,
		string shortDescription,
		IReadOnlyCollection<string> tags,
		IEnumerable<string> components)
	{
		var componentList = components.ToArray();
		if (!componentList.Any(x => BeltCapacityWearComponents.Contains(x, StringComparer.OrdinalIgnoreCase)) ||
		    !IsBeltLikeItem(noun, shortDescription))
		{
			return componentList;
		}

		var beltComponent = componentList.Any(x =>
			BeltCapacityWearComponents.Skip(1).Contains(x, StringComparer.OrdinalIgnoreCase)) ||
			IsSixSlotBeltItem(noun, shortDescription)
			? "Belt_6"
			: tags.Any(x => x.StartsWith("Functions / Military Equipment", StringComparison.OrdinalIgnoreCase))
				? "Belt_4"
				: "Belt_2";
		var existingBeltComponent = componentList.FirstOrDefault(x =>
			x.StartsWith("Belt_", StringComparison.OrdinalIgnoreCase));
		if (existingBeltComponent is null)
		{
			return componentList.Append(beltComponent).ToArray();
		}

		if (!existingBeltComponent.Equals("Belt_2", StringComparison.OrdinalIgnoreCase) ||
		    existingBeltComponent.Equals(beltComponent, StringComparison.OrdinalIgnoreCase))
		{
			return componentList;
		}

		return componentList
			.Select(x => x.Equals(existingBeltComponent, StringComparison.OrdinalIgnoreCase) ? beltComponent : x)
			.ToArray();
	}

	internal static IReadOnlyCollection<string> EnsureBeltCapacityComponentsForTesting(
		string noun,
		string shortDescription,
		IReadOnlyCollection<string> tags,
		IEnumerable<string> components)
	{
		return EnsureBeltCapacityComponent(noun, shortDescription, tags, components);
	}

	private static bool IsBeltLikeItem(string noun, string shortDescription)
	{
		var words = GetItemWords(noun, shortDescription);
		return BeltLikeItemTerms.Any(term => words.Contains(term, StringComparer.OrdinalIgnoreCase));
	}

	private static bool IsSixSlotBeltItem(string noun, string shortDescription)
	{
		var words = GetItemWords(noun, shortDescription);
		return SixSlotBeltItemTerms.Any(term => words.Contains(term, StringComparer.OrdinalIgnoreCase));
	}

	private static string[] GetItemWords(string noun, string shortDescription)
	{
		return $"{noun} {shortDescription}"
			.Split([' ', '-', '_'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	}

	private GameItemProto? FindItemByStableReference(string stableReference)
	{
		return _itemsByStableReference.GetValueOrDefault(stableReference);
	}

	private GameItemProto? FindExactLegacyItemMatch(
		string stableReference,
		string shortDescription,
		ItemManifestDefinition definition)
	{
		var candidates = _legacyItemsByShortDescription
			.GetValueOrDefault(shortDescription, [])
			.Where(x => x.ShortDescription.Equals(shortDescription, StringComparison.OrdinalIgnoreCase))
			.ToArray();
		var expectedFingerprint = ItemSeederManifestCatalogue.Fingerprint(definition);
		var exactMatches = candidates
			.Where(x => GetCompatibleItemFingerprint(BuildLiveItemManifestDefinition(x, stableReference), expectedFingerprint, definition.Cost)
				.Equals(expectedFingerprint, StringComparison.OrdinalIgnoreCase))
			.ToArray();
		if (candidates.Length > 1)
		{
			throw new InvalidOperationException(
				$"Legacy item adoption for '{stableReference}' is ambiguous: {candidates.Length:N0} unmanaged records use the stock short description. Adoption requires one unique candidate with the complete stock signature.");
		}

		if (exactMatches.Length == 1)
		{
			return exactMatches[0];
		}

		if (candidates.Length > 0)
		{
			throw new InvalidOperationException(
				$"Unmanaged legacy item conflict for '{stableReference}': {candidates.Length:N0} record(s) use the stock short description but none has the complete stock signature. No record was claimed or overwritten.");
		}

		return null;
	}

	private void ApplyItemManifestDefinition(
		GameItemProto item,
		ItemManifestDefinition definition,
		IEnumerable<string> tags,
		IEnumerable<string> components,
		string? builderNotes,
		bool replaceStockLinks = false)
	{
		var desiredComponents = components.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(name => _components[name]).ToArray();
		if (replaceStockLinks)
		{
			var links = item.GameItemProtosGameItemComponentProtos.ToArray();
			if (links.Any(x => !_componentNamesByKey.ContainsKey((x.GameItemComponentProtoId, x.GameItemComponentRevision))) ||
				links.Select(x => _componentNamesByKey[(x.GameItemComponentProtoId, x.GameItemComponentRevision)])
					.Distinct(StringComparer.OrdinalIgnoreCase).Count() != links.Length)
			{
				throw new InvalidOperationException($"ItemSeeder cannot replace components on {definition.StableReference}: unresolved or duplicate component links are not covered by its stock fingerprint.");
			}
			// Only the exact last-applied managed aggregate reaches this branch. Remove obsolete
			// prototype links, never component definitions, item instances or customised aggregates.
			// The missing-link repair path is deliberately additive and does not use this permission.
			var desiredIds = desiredComponents.Select(x => x.Id).ToHashSet();
			foreach (var obsolete in item.GameItemProtosGameItemComponentProtos
				.Where(x => !desiredIds.Contains(x.GameItemComponentProtoId)).ToArray())
			{
				item.GameItemProtosGameItemComponentProtos.Remove(obsolete);
				_context!.GameItemProtosGameItemComponentProtos.Remove(obsolete);
			}
		}
		item.Name = definition.Noun;
		item.UniqueName = GameItemProtoLookupExtensions.NormaliseUniqueName(definition.StableReference);
		item.Keywords = definition.Keywords;
		item.MaterialId = _materials[definition.Material].Id;
		item.Size = definition.Size;
		item.Weight = definition.WeightInGrams;
		item.ReadOnly = false;
		item.LongDescription = definition.LongDescription;
		item.BaseItemQuality = definition.Quality;
		item.ShortDescription = definition.ShortDescription;
		item.FullDescription = definition.FullDescription;
		item.PermitPlayerSkins = definition.Skinnable;
		item.CostInBaseCurrency = definition.Cost;
		item.IsHiddenFromPlayers = definition.HiddenFromPlayers;
		ApplyReworkItemMetadata(item, definition.StableReference, tags, builderNotes, replaceStockLinks);
		var existingComponents = item.GameItemProtosGameItemComponentProtos
			.Select(x => x.GameItemComponentProtoId)
			.ToHashSet();
		foreach (var component in desiredComponents)
		{
			// Reconciliation retains an attached component revision; it must not add a second
			// revision of that logical component alongside it when newer stock becomes current.
			if (!existingComponents.Add(component.Id))
			{
				continue;
			}

			item.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
			{
				GameItemProto = item,
				GameItemComponent = component,
				GameItemComponentProtoId = component.Id,
				GameItemComponentRevision = component.RevisionNumber
			});
		}
	}

	private void CacheReworkItem(string stableReference, GameItemProto item)
	{
		_items[stableReference] = item;
		_itemsByStableReference[stableReference] = item;
		_itemsById[item.Id] = item;
		_items[item.ShortDescription] = item;
		if (!string.IsNullOrWhiteSpace(item.UniqueName))
		{
			_items[item.UniqueName] = item;
			_itemStableReferencesById[item.Id] = item.UniqueName;
		}
	}

	private static readonly (string Token, string Culture)[] ReworkStableReferenceCultureTokens =
	[
		("_early_anglo_saxon_", "Early Anglo-Saxon/Insular"),
			("_anglo_danish_", "Late Anglo-Saxon/Anglo-Danish"),
			("_norse_", "Norse"),
			("_norman_", "Norman/Angevin"),
			("_high_british_", "High Medieval Britain/Marcher"),
			("_gaelic_", "Gaelic/Welsh/Highland"),
			("_carolingian_", "Carolingian/Frankish"),
			("_capetian_", "Capetian/Low Countries"),
			("_german_hre_", "German/HRE/Alpine-North Italian"),
			("_iberian_christian_", "Iberian Christian"),
			("_andalusi_", "al-Andalus/Maghreb"),
			("_byzantine_", "Byzantine"),
			("_abbasid_", "Abbasid/Persianate"),
			("_fatimid_", "Fatimid Egypt/Ifriqiya"),
			("_seljuk_ayyubid_", "Seljuk/Ayyubid/early Mamluk"),
			("_rus_novgorod_", "Kyivan Rus/Novgorod"),
			("_steppe_turkic_", "Steppe Turkic/Cuman/Mongol-adjacent"),
			("_song_china_", "Song China"),
			("_hellenic_", "Hellenic"),
			("_roman_", "Roman"),
			("_italic_", "Italic/Roman"),
			("_celtic_", "Celtic"),
			("_germanic_", "Germanic"),
			("_punic_", "Punic"),
			("_phoenician_", "Punic/Phoenician"),
			("_persian_", "Persian"),
			("_median_", "Persian/Median"),
			("_egyptian_", "Egyptian"),
			("_kushite_", "Kushite"),
			("_nubian_", "Kushite/Nubian"),
			("_etruscan_", "Etruscan"),
			("_anatolian_", "Anatolian"),
			("_scythian_", "Scythian-Sarmatian"),
			("_sarmatian_", "Scythian-Sarmatian"),
			("_steppe_", "Scythian-Sarmatian"),
			("_renaissance_italian_", "Renaissance Italian"),
			("_renaissance_iberian_", "Renaissance Iberian"),
			("_renaissance_french_", "Renaissance French/Low Countries"),
			("_renaissance_english_", "Tudor/Elizabethan English"),
			("_renaissance_german_hre_", "Renaissance German/HRE"),
			("_renaissance_ottoman_", "Ottoman"),
			("_renaissance_safavid_", "Safavid/Persianate"),
			("_renaissance_mughal_", "Mughal/Indo-Persian"),
			("_renaissance_ming_", "Ming China"),
			("_renaissance_joseon_", "Joseon Korea"),
			("_renaissance_japanese_", "Muromachi/Sengoku/Momoyama Japan"),
			("_renaissance_west_african_", "West African"),
			("_renaissance_mesoamerican_", "Mesoamerican"),
			("_renaissance_andean_", "Andean"),
			("_renaissance_colonial_", "Early Colonial/Contact Zone"),
			("_earlymodern_british_", "Early Modern British"),
			("_earlymodern_french_", "Early Modern French"),
			("_earlymodern_dutch_", "Early Modern Dutch/Low Countries"),
			("_earlymodern_spanish_", "Early Modern Spanish"),
			("_earlymodern_portuguese_", "Early Modern Portuguese"),
			("_earlymodern_german_", "Early Modern German/HRE"),
			("_earlymodern_ottoman_", "Ottoman"),
			("_earlymodern_safavid_", "Safavid/Persianate"),
			("_earlymodern_mughal_", "Mughal/Indo-Persian"),
			("_earlymodern_qing_", "Qing China"),
			("_earlymodern_edo_", "Edo Japan"),
			("_earlymodern_joseon_", "Joseon Korea"),
			("_earlymodern_colonial_", "Colonial/Contact Zone"),
			("_earlymodern_atlantic_", "Atlantic World"),
			("_preindustrial_", "Shared Pre-Industrial")
	];

	private static readonly (string Token, string Status)[] ReworkStableReferenceStatusTokens =
	[
		("_peasant_", "Peasant"),
			("_artisan_", "Artisan"),
			("_merchant_", "Merchant/Burgher"),
			("_noble_", "Noble/Court"),
			("_clergy_", "Clergy/Monastic"),
			("_military_", "Military")
	];

	private static readonly (string SourceRoot, string FunctionalTag)[] ReworkFunctionalTagMappings =
	[
		("Market / Professional Tools", "Functions / Tools"),
			("Market / Military Goods", "Functions / Military Equipment"),
			("Market / Military Goods / Weapons", "Functions / Military Equipment / Military Weapons"),
			("Market / Military Goods / Ammunition", "Functions / Military Equipment / Military Ammunition"),
			("Market / Military Goods / Armour", "Functions / Military Equipment / Military Armour"),
			("Market / Military Goods / Armour / Shields", "Functions / Military Equipment / Military Armour / Military Shields"),
			("Market / Household Goods", "Functions / Household Items"),
			("Market / Household Goods / Simple Furniture", "Functions / Household Items / Household Furniture"),
			("Market / Household Goods / Standard Furniture", "Functions / Household Items / Household Furniture"),
			("Market / Household Goods / Luxury Furniture", "Functions / Household Items / Household Furniture"),
			("Market / Household Goods / Simple Decorations", "Functions / Household Items / Household Decorations"),
			("Market / Household Goods / Standard Decorations", "Functions / Household Items / Household Decorations"),
			("Market / Household Goods / Luxury Decorations", "Functions / Household Items / Household Decorations"),
			("Market / Household Goods / Simple Wares", "Functions / Household Items / Household Wares"),
			("Market / Household Goods / Standard Wares", "Functions / Household Items / Household Wares"),
			("Market / Household Goods / Luxury Wares", "Functions / Household Items / Household Wares"),
			("Market / Religious Goods", "Functions / Household Items / Household Religious Items"),
			("Market / Lighting", "Functions / Household Items / Household Lighting"),
			("Market / Domestic Heating", "Functions / Household Items / Household Heating"),
			("Market / Construction Materials", "Functions / Household Items / Household Construction Materials"),
			("Market / Writing Materials", "Functions / Writing Goods"),
			("Materials / Writing Product", "Functions / Writing Goods")
	];

	private IReadOnlyCollection<string> BuildReworkItemTagList(IEnumerable<string> tags)
	{
		var tagList = new List<string>();

		void AddTag(string tag, bool requireKnownTag)
		{
			if (string.IsNullOrWhiteSpace(tag))
			{
				return;
			}

			var trimmedTag = tag.Trim();
			if (requireKnownTag && !_tagsByFullPath.ContainsKey(trimmedTag))
			{
				return;
			}

			if (tagList.Any(x => x.Equals(trimmedTag, StringComparison.InvariantCultureIgnoreCase)))
			{
				return;
			}

			tagList.Add(trimmedTag);
		}

		foreach (var tag in tags)
		{
			AddTag(tag, false);
			foreach (var functionalTag in InferReworkFunctionalTags(tag))
			{
				AddTag(functionalTag, true);
			}
		}

		return RemoveRedundantParentTags(tagList);
	}

	private static IReadOnlyCollection<string> RemoveRedundantParentTags(IEnumerable<string> tags)
	{
		var distinctTags = tags
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => x.Trim())
			.Distinct(StringComparer.InvariantCultureIgnoreCase)
			.ToArray();
		return distinctTags
			.Where(candidate => !distinctTags.Any(other =>
				!candidate.Equals(other, StringComparison.InvariantCultureIgnoreCase) &&
				other.StartsWith($"{candidate} /", StringComparison.InvariantCultureIgnoreCase)))
			.ToArray();
	}

	private static IEnumerable<string> InferReworkFunctionalTags(string tag)
	{
		foreach (var (sourceRoot, functionalTag) in ReworkFunctionalTagMappings)
		{
			if (ReworkTagPathMatchesRoot(tag, sourceRoot))
			{
				yield return functionalTag;
			}
		}
	}

	private static bool ReworkTagPathMatchesRoot(string tagPath, string root)
	{
		return tagPath.Equals(root, StringComparison.OrdinalIgnoreCase) ||
			   tagPath.StartsWith($"{root} /", StringComparison.OrdinalIgnoreCase);
	}

	private void ApplyReworkItemMetadata(GameItemProto item, string stableReference, IEnumerable<string> tags,
		string? builderNotes, bool replaceStockLinks)
	{
		item.UniqueName = string.IsNullOrWhiteSpace(item.UniqueName)
			? GameItemProtoLookupExtensions.NormaliseUniqueName(stableReference)
			: item.UniqueName;
		item.BuilderNotes = RemoveSeededBuilderNotes(item.BuilderNotes, stableReference, tags, builderNotes);
		ApplyReworkItemTags(item, tags, replaceStockLinks);
	}

	private static string? RemoveSeededBuilderNotes(
		string? existingNotes,
		string stableReference,
		IEnumerable<string> tags,
		string? builderNotes)
	{
		if (string.IsNullOrWhiteSpace(existingNotes))
		{
			return null;
		}

		var seededLines = BuildReworkItemBuilderNotes(stableReference, tags, builderNotes)
			.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
			.Select(x => x.Trim())
			.ToHashSet(StringComparer.InvariantCultureIgnoreCase);
		var retainedLines = existingNotes
			.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
			.Select(x => x.Trim())
			.Where(x => !seededLines.Contains(x))
			.ToArray();
		return retainedLines.Length == 0 ? null : string.Join(Environment.NewLine, retainedLines);
	}

	private void ApplyReworkItemTags(GameItemProto item, IEnumerable<string> tags, bool replaceStockLinks)
	{
		var desiredPaths = tags
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => x.Trim())
			.ToHashSet(StringComparer.OrdinalIgnoreCase);
		var existingTagIds = item.GameItemProtosTags
			.Select(x => x.TagId)
			.ToHashSet();
		var existingTags = _tagsByFullPath.Where(x => existingTagIds.Contains(x.Value.Id)).ToArray();
		if (replaceStockLinks && (existingTags.Length != existingTagIds.Count ||
			desiredPaths.Any(path => !_tagsByFullPath.ContainsKey(path))))
		{
			throw new InvalidOperationException(
				$"ItemSeeder cannot replace tags on {item.UniqueName}: unresolved links are not covered by its stock fingerprint.");
		}

		// A source revision can move an untouched item to a sibling tag or remove a tag entirely.
		// During missing-link repair only discard parents already implied by a more specific tag.
		var obsoleteTagIds = existingTags
			.Where(x => replaceStockLinks
				? !desiredPaths.Contains(x.Key)
				: desiredPaths.Any(desired => desired.StartsWith($"{x.Key} /", StringComparison.OrdinalIgnoreCase)))
			.Select(x => x.Value.Id)
			.ToHashSet();
		foreach (var obsoleteTag in item.GameItemProtosTags
			         .Where(x => obsoleteTagIds.Contains(x.TagId))
			         .ToArray())
		{
			item.GameItemProtosTags.Remove(obsoleteTag);
			_context?.GameItemProtosTags.Remove(obsoleteTag);
		}

		existingTagIds.ExceptWith(obsoleteTagIds);
		foreach (var tag in desiredPaths)
		{
			if (!_tagsByFullPath.TryGetValue(tag, out var dbtag) || !existingTagIds.Add(dbtag.Id))
			{
				continue;
			}

			item.GameItemProtosTags.Add(new GameItemProtosTags
			{
				GameItemProto = item,
				TagId = dbtag.Id
			});
		}
	}

	private static string BuildReworkItemBuilderNotes(string stableReference, IEnumerable<string> tags, string? builderNotes)
	{
		var notes = new List<string>
			{
				$"Stock unique reference: {stableReference}."
			};

		var cultures = GetReworkItemCultureContexts(stableReference);
		if (cultures.Count > 0)
		{
			notes.Add($"Cultures: {string.Join(", ", cultures)}.");
		}

		var statuses = GetReworkItemStatusContexts(stableReference);
		if (statuses.Count > 0)
		{
			notes.Add($"Status/role: {string.Join(", ", statuses)}.");
		}

		if (stableReference.StartsWith("historic_", StringComparison.InvariantCultureIgnoreCase))
		{
			notes.Add("Shared scope: cross-era historic foundation.");
		}

		var category = GetReworkItemBuilderCategory(stableReference, tags);
		if (!string.IsNullOrWhiteSpace(category))
		{
			notes.Add($"Seeder category: {category}.");
		}

		if (!string.IsNullOrWhiteSpace(builderNotes))
		{
			notes.Add(builderNotes.Trim());
		}

		return string.Join("\n", notes);
	}

	private static string? MergeBuilderNotes(string? existingNotes, string? additionalNotes)
	{
		if (string.IsNullOrWhiteSpace(additionalNotes))
		{
			return string.IsNullOrWhiteSpace(existingNotes) ? null : existingNotes.Trim();
		}

		var trimmedAdditional = additionalNotes.Trim();
		if (string.IsNullOrWhiteSpace(existingNotes))
		{
			return trimmedAdditional;
		}

		var trimmedExisting = existingNotes.Trim();
		var newLines = trimmedAdditional
			.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
			.Select(x => x.Trim())
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Where(x => !trimmedExisting.Contains(x, StringComparison.InvariantCultureIgnoreCase))
			.ToList();

		return newLines.Count == 0
			? trimmedExisting
			: $"{trimmedExisting}\n{string.Join("\n", newLines)}";
	}

	private static IReadOnlyList<string> GetReworkItemCultureContexts(string stableReference)
	{
		var cultures = new List<string>();

		void AddCulture(string culture)
		{
			if (!cultures.Any(x => x.Equals(culture, StringComparison.InvariantCultureIgnoreCase)))
			{
				cultures.Add(culture);
			}
		}

		void AddIfStableReferenceIn(IReadOnlyDictionary<string, string> stableReferences, string culture)
		{
			if (stableReferences.ContainsKey(stableReference))
			{
				AddCulture(culture);
			}
		}

		AddIfStableReferenceIn(HellenicAntiquityClothingStableReferences, "Hellenic");
		AddIfStableReferenceIn(EgyptianAntiquityClothingStableReferences, "Egyptian");
		AddIfStableReferenceIn(RomanAntiquityClothingStableReferences, "Roman");
		AddIfStableReferenceIn(CelticAntiquityClothingStableReferences, "Celtic");
		AddIfStableReferenceIn(GermanicAntiquityClothingStableReferences, "Germanic");
		AddIfStableReferenceIn(KushiteAntiquityClothingStableReferences, "Kushite");
		AddIfStableReferenceIn(PunicAntiquityClothingStableReferences, "Punic");
		AddIfStableReferenceIn(PersianAntiquityClothingStableReferences, "Persian");
		AddIfStableReferenceIn(EtruscanAntiquityClothingStableReferences, "Etruscan");
		AddIfStableReferenceIn(AnatolianAntiquityClothingStableReferences, "Anatolian");
		AddIfStableReferenceIn(ScythianSarmatianAntiquityClothingStableReferences, "Scythian-Sarmatian");

		foreach (var culture in AntiquityFoodCultures)
		{
			if (stableReference.StartsWith($"antiquity_food_{culture.Key}_", StringComparison.InvariantCultureIgnoreCase))
			{
				AddCulture(culture.Display);
			}
		}

		foreach (var (token, culture) in ReworkStableReferenceCultureTokens)
		{
			if (stableReference.StartsWith("medieval_", StringComparison.InvariantCultureIgnoreCase) &&
				token.Equals("_steppe_", StringComparison.Ordinal))
			{
				continue;
			}

			if (stableReference.Contains(token, StringComparison.InvariantCultureIgnoreCase))
			{
				AddCulture(culture);
			}
		}

		if (stableReference.StartsWith("preindustrial_", StringComparison.InvariantCultureIgnoreCase))
		{
			AddCulture("Shared Pre-Industrial");
		}

		return cultures;
	}

	private static IReadOnlyList<string> GetReworkItemStatusContexts(string stableReference)
	{
		var statuses = new List<string>();

		foreach (var (token, status) in ReworkStableReferenceStatusTokens)
		{
			if (!stableReference.Contains(token, StringComparison.InvariantCultureIgnoreCase) ||
				statuses.Any(x => x.Equals(status, StringComparison.InvariantCultureIgnoreCase)))
			{
				continue;
			}

			statuses.Add(status);
		}

		return statuses;
	}

	private static string? GetReworkItemBuilderCategory(string stableReference, IEnumerable<string> tags)
	{
		var tagList = tags.ToList();
		bool HasTagText(string text)
		{
			return tagList.Any(x => x.Contains(text, StringComparison.InvariantCultureIgnoreCase));
		}

		if (stableReference.StartsWith("historic_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "shared historic foundation stock";
		}

		if (stableReference.StartsWith("preindustrial_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "shared pre-industrial foundation stock";
		}

		if (stableReference.StartsWith("renaissance_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "renaissance era stock";
		}

		if (stableReference.StartsWith("earlymodern_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "early modern era stock";
		}

		if (stableReference.StartsWith("primary_production_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "primary production tools and site-prop stock";
		}

		if (stableReference.StartsWith("medieval_food_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval food and beverage stock";
		}

		if (stableReference.StartsWith("medieval_clothing_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval clothing stock";
		}

		if (stableReference.StartsWith("medieval_writing_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_trade_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval writing and administration stock";
		}

		if (stableReference.StartsWith("medieval_medical_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval medical and apothecary stock";
		}

		if (stableReference.StartsWith("medieval_jewellery_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_devotional_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_offering_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval jewellery and devotional stock";
		}

		if (stableReference.StartsWith("medieval_military_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_weapon_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_shield_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval equipment and military stock";
		}

		if (stableReference.StartsWith("medieval_household_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval furniture, container, and household stock";
		}

		if (stableReference.StartsWith("medieval_textile_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_leather_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_metal_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval repair-kit stock";
		}

		if (stableReference.StartsWith("medieval_surveyor_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval writing and administration stock";
		}

		if (stableReference.StartsWith("medieval_music_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_game_", StringComparison.InvariantCultureIgnoreCase) ||
			stableReference.StartsWith("medieval_horse_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "medieval component-gap prop stock";
		}

		if (stableReference.StartsWith("antiquity_food_", StringComparison.InvariantCultureIgnoreCase))
		{
			return "antiquity food and beverage stock";
		}

		if (stableReference.StartsWith("jewellery_", StringComparison.InvariantCultureIgnoreCase) ||
			HasTagText("Jewellery"))
		{
			return "antiquity jewellery stock";
		}

		if (HasTagText("Professional Tools"))
		{
			return "antiquity tool or workshop support stock";
		}

		if (HasTagText("Military Goods"))
		{
			return "antiquity military stock";
		}

		if (HasTagText("Furniture"))
		{
			return "antiquity furniture stock";
		}

		if (HasTagText("Food and Drink"))
		{
			return "antiquity food and drink stock";
		}

		return null;
	}

	internal static string BuildReworkItemBuilderNotesForTesting(string stableReference,
																 IEnumerable<string> tags,
																 string? builderNotes = null)
	{
		return BuildReworkItemBuilderNotes(stableReference, tags, builderNotes);
	}

	internal static IReadOnlyList<string> InferReworkFunctionalTagsForTesting(IEnumerable<string> tags)
	{
		return tags
			.SelectMany(InferReworkFunctionalTags)
			.Distinct(StringComparer.InvariantCultureIgnoreCase)
			.ToList();
	}

	internal static IReadOnlyCollection<string> RemoveRedundantParentTagsForTesting(IEnumerable<string> tags)
	{
		return RemoveRedundantParentTags(tags);
	}

	internal GameItemProto? CreateReworkItemForTesting(FuturemudDatabaseContext context,
																	   string stableReference,
																	   string noun,
																	   string shortDescription,
																	   string material,
																	   string? builderNotes = null,
																	   IEnumerable<string>? tags = null)
	{
		if (!ReferenceEquals(_context, context))
		{
			_context = context;
			InitialiseDependencies();
		}

		return CreateItem(
			stableReference,
			noun,
			shortDescription,
			null,
			"A test item.",
			SizeCategory.Small,
			ItemQuality.Standard,
			1.0,
			1.0M,
			false,
			false,
			material,
			tags ?? [],
			[],
			null,
			null,
			null,
			null,
			builderNotes);
	}

	private void ApplyItemLifecycleSettings(GameItemProto item,
											string? morphToUniqueReference,
											string? morphEmote,
											TimeSpan? morphTimer,
											string? destroyedItemUniqueReference)
	{
		if (string.IsNullOrWhiteSpace(morphToUniqueReference) &&
			string.IsNullOrWhiteSpace(morphEmote) &&
			morphTimer is null &&
			string.IsNullOrWhiteSpace(destroyedItemUniqueReference))
		{
			return;
		}

		if (!string.IsNullOrWhiteSpace(morphToUniqueReference) &&
			_items.TryGetValue(morphToUniqueReference, out var morphItem))
		{
			item.MorphGameItemProtoId = morphItem.Id;
		}

		if (morphTimer is not null)
		{
			item.MorphTimeSeconds = (int)morphTimer.Value.TotalSeconds;
		}

		if (!string.IsNullOrWhiteSpace(morphEmote))
		{
			item.MorphEmote = morphEmote;
		}

		if (!string.IsNullOrWhiteSpace(destroyedItemUniqueReference) &&
			_items.TryGetValue(destroyedItemUniqueReference, out var destroyedItem))
		{
			item.OnDestroyedGameItemProtoId = destroyedItem.Id;
		}
	}


	private IReadOnlyCollection<string> ResolveSelectedEras(
		FuturemudDatabaseContext context,
		IReadOnlyDictionary<string, string> questionAnswers)
	{
		var eras = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (questionAnswers.TryGetValue("eras", out var requested))
		{
			eras.UnionWith(ParseEraTokens(requested));
		}

		if (!_manifestCaptureOnly)
		{
			eras.UnionWith(ParseEraTokens(SeederAnswerMemory.GetLatestSeederAnswer(context, Name, "eras")));
			foreach (var prior in context.SeederManagedRecords
			         .Where(x => x.Seeder == Name && !x.Retired && x.EntityType == EraSelectionRecord)
			         .Select(x => x.StableKey))
			{
				eras.UnionWith(ParseEraTokens(prior));
			}

			foreach (var module in context.SeederManagedRecords
			         .Where(x => x.Seeder == Name && !x.Retired)
			         .Select(x => new { x.Module, x.EntityType, x.StableKey })
			         .AsEnumerable()
			         // A reused dependency is not evidence that its entire owning era was installed.
			         // Keep this independent of current admissions so retiring a clothing row cannot activate an earlier package.
			         .Where(x => x.EntityType != "item" || FindHistoricalClothingSource(x.StableKey) is null)
			         .Select(x => x.Module).Distinct())
			{
				if (ImplementedEraKeys.Contains(module, StringComparer.OrdinalIgnoreCase))
				{
					eras.Add(module);
				}
			}
		}

		if (eras.Count == 0)
		{
			throw new InvalidOperationException("At least one implemented ItemSeeder era must be selected.");
		}

		return ImplementedEraKeys.Where(eras.Contains).ToArray();
	}

	private static bool HasAnyEra(string eras, params string[] eraKeys)
	{
		var selected = ParseEraTokens(eras);
		return eraKeys.Any(x => selected.Contains(x, StringComparer.OrdinalIgnoreCase));
	}

	private void SeedBlackPowderWeaponSupportItems()
	{
		if (_questionAnswers?.TryGetValue("eras", out var eras) != true || string.IsNullOrWhiteSpace(eras))
		{
			return;
		}

		RunSeedStage("Reconciling shared black-powder ammunition and tools", () =>
		{
			using var manifestModule = UseManifestModule("shared-preindustrial", "renaissance", "earlymodern");
			SeedPreIndustrialMilitarySupportGoods();
			EnsureFocusedItemTag("preindustrial_firearms_match_cord_bundle",
				"Functions / Material Functions / Match Cord");
			EnsureFocusedItemTag("preindustrial_firearms_musket_wadding_packet",
				"Functions / Material Functions / Musket Wadding");
			EnsureFocusedItemTag("preindustrial_firearms_ramrod",
				"Functions / Tools / Firearm Tools / Musket Ramrod");
			EnsureFocusedItemComponent("preindustrial_firearms_ramrod", "Beltable");
			EnsureFocusedItemTag("preindustrial_firearms_touchhole_pick",
				"Functions / Tools / Firearm Tools / Musket Unjamming Tool");
			EnsureFocusedItemTag("preindustrial_firearms_touchhole_pick",
				"Functions / Tools / Artillery Tools / Artillery Vent Tool");
			EnsureFocusedItemTag("preindustrial_firearms_cleaning_rod",
				"Functions / Tools / Firearm Tools / Musket Cleaning Rod");
			EnsureFocusedItemComponent("preindustrial_firearms_cleaning_rod", "Beltable");
		});

		if (HasAnyEra(eras, "renaissance"))
		{
			RunSeedStage("Reconciling Renaissance firearms and artillery", () =>
			{
				using var manifestModule = UseManifestModule("renaissance", "renaissance");
				SeedRenaissanceBlackPowderSupportItems();
				EnsureFocusedItemTag("renaissance_military_linstock_ash",
					"Functions / Tools / Artillery Tools / Artillery Linstock");
				EnsureFocusedItemTag("renaissance_military_artillery_ramrod",
					"Functions / Tools / Artillery Tools / Artillery Rammer");
			});
		}

		if (HasAnyEra(eras, "earlymodern"))
		{
			RunSeedStage("Reconciling Early Modern firearms and artillery", () =>
			{
				using var manifestModule = UseManifestModule("earlymodern", "earlymodern");
				SeedEarlyModernBlackPowderSupportItems();
				EnsureFocusedItemTag("earlymodern_military_naval_cannon_sponge",
					"Functions / Tools / Artillery Tools / Artillery Sponge");
				EnsureFocusedItemTag("earlymodern_military_naval_artillery_linstock",
					"Functions / Tools / Artillery Tools / Artillery Linstock");
				EnsureFocusedItemTag("earlymodern_military_firearm_gunflint_packet",
					"Functions / Material Functions / Ignition Source");
				EnsureFocusedItemTag("earlymodern_military_firearm_pyrite_packet",
					"Functions / Material Functions / Ignition Source");
				EnsureFocusedItemTag("earlymodern_military_naval_peterero_chamber",
					"Functions / Military Equipment / Military Ammunition");
			});
		}
	}

	private void EnsureFocusedItemTag(string stableReference, string tagPath)
	{
		if (!_itemsByStableReference.TryGetValue(stableReference, out var item) ||
		    !_tagsByFullPath.TryGetValue(tagPath, out var tag) ||
		    item.GameItemProtosTags.Any(x => x.TagId == tag.Id))
		{
			return;
		}

		item.GameItemProtosTags.Add(new GameItemProtosTags
		{
			GameItemProto = item,
			TagId = tag.Id
		});
	}

	private void EnsureFocusedItemComponent(string stableReference, string componentName)
	{
		if (!_itemsByStableReference.TryGetValue(stableReference, out var item) ||
		    !_components.TryGetValue(componentName, out var component) ||
		    item.GameItemProtosGameItemComponentProtos.Any(x =>
			    x.GameItemComponentProtoId == component.Id && x.GameItemComponentRevision == component.RevisionNumber))
		{
			return;
		}

		item.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
		{
			GameItemProto = item,
			GameItemComponent = component,
			GameItemComponentProtoId = component.Id,
			GameItemComponentRevision = component.RevisionNumber
		});
	}

	public void SeedReworkItems()
	{
		if (_questionAnswers?.TryGetValue("eras", out var eras) != true ||
			string.IsNullOrWhiteSpace(eras))
		{
			return;
		}

		if (HasAnyEra(eras, "antiquity", "medieval", "renaissance", "earlymodern"))
		{
			RunSeedStage("Creating shared pre-industrial foundations", () =>
			{
				using var manifestModule = UseManifestModule("shared-preindustrial", "antiquity", "medieval", "renaissance", "earlymodern");
				SeedSharedPreIndustrialBaselineItems();
				SeedSharedPreIndustrialFoodFoundation();
			});
		}

		if (HasAnyEra(eras, "medieval", "renaissance", "earlymodern"))
		{
			RunSeedStage("Creating shared food catalogue and leisure items", () =>
			{
				using var manifestModule = UseManifestModule("shared-preindustrial", "medieval", "renaissance", "earlymodern");
				foreach (var item in Historical06Stock.KitchenGoods())
				{
					InstallCatalogueItem(item);
				}
				SeedSharedPreIndustrialFoodCatalogue();
				SeedSharedPreIndustrialLeisureItems();
			});
		}

		if (HasAnyEra(eras, "medieval", "renaissance"))
		{
			using var manifestModule = UseManifestModule("shared-preindustrial", "medieval", "renaissance");
			SeedSharedMedievalAndRenaissanceGoods();
			foreach (var item in Historical06Stock.HouseholdAndLiturgicalGoods())
			{
				InstallCatalogueItem(item);
			}
		}

		if (eras.Contains("antiquity", StringComparison.InvariantCultureIgnoreCase))
		{
			RunSeedStage("Creating antiquity items", () =>
			{
				using var manifestModule = UseManifestModule("antiquity", "antiquity");
				SeedAntiquityClothing();
				SeedAntiquityHouseholdCraftTools();
				SeedAntiquityWritingImplementsAndDocuments();
				SeedAntiquityMedicalItems();
				SeedAntiquityJewellery();
				SeedAntiquityArmour();
				SeedAntiquityContainers();
				SeedAntiquityDoorsAndLocks();
				SeedAntiquityRepairKits();
				SeedAntiquityHouseholdFurniture();
				SeedAntiquityWeaponsShieldsAccessories();
				SeedAntiquityApiaryItems();
				SeedAntiquityFoodAndBeverageItems();
				SeedAntiquityComponentGapItems();
			});
		}

		if (eras.Contains("medieval", StringComparison.InvariantCultureIgnoreCase))
		{
			RunSeedStage("Creating medieval items", () =>
			{
				using var manifestModule = UseManifestModule("medieval", "medieval");
				SeedMedievalClothing();
				SeedMedievalHouseholdCraftTools();
				SeedMedievalWritingAdministrationAndDocuments();
				SeedMedievalMedicalAndApothecaryItems();
				SeedMedievalJewelleryAndDevotionalGoods();
				SeedMedievalArmour();
				SeedMedievalContainers();
				SeedMedievalDoorsLocksAndStrongboxes();
				SeedMedievalRepairKits();
				SeedMedievalHouseholdFurniture();
				SeedMedievalWeaponsShieldsAccessories();
				SeedMedievalFoodAndBeverageItems();
				SeedMedievalFoodCatalogue();
				SeedMedievalFoodProductionFoundationItems();
				SeedMedievalComponentGapItems();
			});
		}

		if (eras.Contains("renaissance", StringComparison.InvariantCultureIgnoreCase))
		{
			RunSeedStage("Creating renaissance items", () =>
			{
				using var manifestModule = UseManifestModule("renaissance", "renaissance");
				if (!HasAnyEra(eras, "medieval"))
				{
					SeedMedievalHouseholdCraftTools(sharedOnly: true);
				}
				SeedRenaissanceItems();
				// Combined installs keep the established Early Modern ordering and install each tool once.
				if (!HasAnyEra(eras, "earlymodern"))
				{
					SeedCrossbowSpanningTools("renaissance");
				}
			});
		}

		if (eras.Contains("earlymodern", StringComparison.InvariantCultureIgnoreCase))
		{
			RunSeedStage("Creating early modern items", () =>
			{
				using var manifestModule = UseManifestModule("earlymodern", "earlymodern");
				SeedEarlyModernItems();
			});
		}

		if (eras.Contains("industrial", StringComparison.InvariantCultureIgnoreCase))
		{
			RunSeedStage("Creating shared industrialised and Industrial items", () =>
				SeedIndustrialisedCatalogueItems(eras));
			RunSeedStage("Creating Industrial outfits and loadouts", () =>
				SeedIndustrialisedCatalogueOutfits(eras));
		}

		if (HasAnyEra(eras, "antiquity", "medieval", "renaissance", "earlymodern"))
		{
			RunSeedStage("Creating documented clothing outfits", () =>
			{
				using var manifestModule = UseManifestModule("outfits", "antiquity", "medieval", "renaissance", "earlymodern");
				SeedDocumentedClothingOutfitManifests(eras);
			});
		}

		// Add new standalone variants after the existing item allocations. Several craft definitions
		// still embed numeric prototype references in the manifest captured against a blank catalogue.
		if (eras.Contains("earlymodern", StringComparison.InvariantCultureIgnoreCase))
		{
			using var manifestModule = UseManifestModule("earlymodern", "earlymodern");
			InstallCatalogueItem(HistoricalSpecs01Stock.EarlymodernHouseholdItalianCards());
			InstallCatalogueItem(HistoricalSpecs01Stock.EarlymodernHouseholdBoneDiceTrio());
		}
	}
}
