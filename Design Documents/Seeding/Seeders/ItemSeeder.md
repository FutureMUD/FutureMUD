# ItemSeeder

Open the dedicated [ItemSeeder.sln](../../../ItemSeeder.sln) for the optional installer, catalogue, developer tools, and item tests. Operators first prepare a world with Database Seeder and then connect FutureMUD Item Seeder to that world. Primary Production ships with Item Seeder and is disabled. Agriculture ships with Database Seeder.

ItemSeeder uses one era-independent, typed C# catalogue for items, recipes and specialised graphs. Fixed variants are authored records. Era, module, readiness, evidence and dependency metadata determine admission; they do not select different authoring formats. No Python generator, TSV parser, external ownership manifest or SQL sidecar is required to build or run the installer. See the [implementation results](../ItemSeeder_Unified_Catalogue_Completion_Results.md) for qualification evidence and remaining platform limits. Earlier [stages 1–2](../ItemSeeder_Unified_Catalogue_Stage12_Results.md) and [first stage 3 batch](../ItemSeeder_Unified_Catalogue_Stage3_Results.md) are historical checkpoints.

## Start here to add content

The authority is [Catalogue](../../../ItemSeeder/Seeders/ItemSeeder/Catalogue). Content assemblies depend on the catalogue contracts and shared domain types, not on the installer. Each factory returns literal data; bounded selection methods enumerate those factories in the required order. The ordinary build compiles checked-in C# directly. Compatibility projections serve existing validators and persistence writers; they are not a second content source.

| Content | Authoritative definition | Selection/application |
| --- | --- | --- |
| Ordinary historical items and aliases | `Assemblies/Historical*/Content` and `HistoricalSpecs*/Content`, `CatalogueItemDefinition` and explicit spec/alias records | Owning `Compiled*Catalogue` selection; common item writer |
| Industrial ordinary items and price evidence | `Assemblies/Industrial01`–`Industrial04/Content`, `CatalogueItemDefinition` and `CataloguePriceEvidenceDefinition` | Existing technology-profile binding, dependency and ownership validation |
| Medical and repair | `Assemblies/Medical/Content`, explicit item records | `CompiledStockCatalogue` projection and medical prerequisite validation |
| Recipes | `Assemblies/Recipes*/Content`, `CatalogueRecipeDefinition` | Explicit `CompiledRecipeSelection*` batches; typed recipe XML writer and common craft persistence |
| Recipe access gates and selector programs | `Assemblies/Contracts/CatalogueRecipeGates.cs`, `NativeCatalogueRecipeGates.cs`, `Assemblies/RecipeSupport/Content` | Shared gate/program/knowledge ownership writers |
| Prepared food and liquids | `Assemblies/Food*/Content`, `CatalogueFoodDefinition` and literal liquid definitions | `CompiledFoodCatalogue`; existing component, freshness and liquid writers |
| Clothing physical sources | `Assemblies/ClothingSources*/Content`, explicit clothing admission records | `CompiledClothingSources`, physical identity and colour validation |
| Outfits and skins | `Assemblies/Outfits*/Content`, `CatalogueOutfitDefinition`; literal skin definitions | `CompiledOutfitCatalogue`; owned template/entry/skin writers |
| Vehicles | `Assemblies/Vehicles/Content`, complete `CatalogueVehicleDefinition` graphs | `CompiledVehicleCatalogue`; vehicle graph persistence and ownership |
| Industrial technology, food and clothing research | `Assemblies/IndustrialGraphs*`, typed graph records | Existing profile, dependency and readiness validators; migration does not activate developmental data |
| Planning and research metadata | `Assemblies/ProductionPlans/Content` and explicit research definitions | Inspection/audit only unless explicitly admitted |

Use the [item authoring guidelines](../../Builder%20Guides/Item_Authoring_Guidelines.md), [item content workflows](../../Items/Item_System_Content_Workflows.md), and [craft guide](../../Items/ItemSeeder_AddCraft_Guide.md) for narrative and runtime contracts. The craft guide's compact-string API remains an importer/developer compatibility surface; stock catalogue recipes author typed inputs, tools, phases and success/failure products.

For a new record:

1. Choose a stable identity and the owning domain. Preserve existing keys and aliases when revising stock. Record evidence, source notes, dependency/admission metadata and readiness alongside physical data.
2. Add explicit literal records for every fixed variant. Keep decimal scale, units, notes, quality, material, tags, components, lifecycle references and profile bindings. Runtime composition is reserved for actual installer/player choices, such as technology profile bindings or copied input colour.
3. Add the factory to the owning explicit selection batch in its intended order. Recipe order determines shared gate/knowledge creation order; do not casually sort the stock dispatch. Maintain the tested user-string heap budget below 4 MiB per content assembly; split a batch before exceeding it.
4. For a recipe, supply typed inputs/tools/products and an explicit gate. Preserve input order, variable input indices, failure routing, quality policy and phase references. Use ordered `CheckTraitChoices` where the original recipe selects a configured specialist skill before a fallback; a shared knowledge gate does not determine the recipe's check skill. Resolve output prototypes by stable reference. Fixed stock recipes do not derive quantities or materials from later builder edits to item prototypes.
5. For food, author nutrition, taste, serving scope, bites, freshness thresholds/multipliers, ingredients and admission profile. For clothing/outfits, author the real physical base, wear profile, load arguments, placement, order and optional skin; do not flatten these into item-only data. For vehicles, author the entire compartment/control/access/cargo/propulsion/damage graph.
6. Run the owning semantic/ownership tests and update the compiled inventory and inspection exports described below. Review intended count changes rather than weakening frozen parity fixtures. Original-binary fixtures preserve the migration baseline; they are not regenerated as a routine content-authoring step.

Legacy generators and TSV/reference tables remain historical evidence or explicitly invoked import/audit fixtures. Editing them does not change live compiled stock. No generator is part of the build. No runtime reflection discovers item variants.

## Purpose, choices and prerequisites

`ItemSeeder` (`Name = "Items"`) is discovered through `IDatabaseSeeder`; no manual Program registration is required. The same question IDs remain in use, including `eras`, conditional `technologyprofile`, five custom technology bindings, and rerun `scope` (`all` or `blackpowder`). `ResolveSelectedEras` merges installed and requested eras; narrowing a request does not uninstall previously selected stock.

For a first Items installation, the `eras` question also accepts one `collection:<name>` answer. A [collection](ItemSeeder_Collections.md) specifies fixed lists of items, recipes, outfits, liquids and vehicle graphs. The supplied `collection:mirandola-1511` draws on selected Medieval and Renaissance material. A subsequent collection run requires the same membership and has no partial rerun option. Era runs keep their normal additive behaviour.

Antiquity, Medieval, Renaissance, Early Modern and Industrial retain their registry admissions. Modern, Nuclear and Information remain non-selectable; retained later-era vehicle/research records do not activate them. Industrial food remains dependency-reviewed and its production-readiness gate still blocks unsupported activation. Industrial clothing's 13 source tables were header-only; their migrated graph is empty rather than invented garment content.

Renaissance military stock includes both the windlass and the cranequin for the heavy crossbows. Early Modern selections reuse those same tool identities. Each bow requires the matching spanning tag on an actual item. A fixed collection must explicitly include its weapons, tools and ammunition. Advancing a tool's earliest era leaves existing collection membership unchanged.

Metadata and domain preflights require the appropriate Core, attributes/skills, Human, Useful, Animal, combat and Health foundations. Exact materials, tag paths, components and traits must exist. Technology profiles retain their remembered immutable choices. The dependency map's ordering hints cannot replace database predicates.

## Execution, writes and ownership

```mermaid
flowchart TD
    A[Explicit compiled catalogue records] --> B[Era/profile/readiness selection and preflight]
    B --> C[Common item and component writers]
    C --> D[Typed recipe and program/knowledge writers]
    C --> E[Food, outfits, skins and vehicle graph writers]
    D --> F[Managed provenance and transaction commit]
    E --> F
```

`SeedData` loads a cached compiled ownership inventory, resolves eras, begins a relational transaction, initializes caches, validates dependencies, creates selected items and specialised content, flushes item identities, installs typed recipes/programs/knowledge and vehicles, retires missing owned definitions, then commits. Capture-only execution rolls back its relational transaction. Exceptions propagate and roll back; in-memory fixtures cannot prove relational rollback.

`CreateItem` registers the complete definition, resolves stable identity or a narrowly eligible legacy exact match, allocates editable revisions and writes item/tag/component links. Missing low-level prerequisites can prevent individual source-only payloads from becoming installed items. Qualification therefore compares actual native installations as well as synthetic inventories.

Durable `SeederManagedRecords` retain entity type/key, logical ID/revision, applied fingerprint and retirement state. Untouched owned stock can update. Builder-modified items, crafts and rich aggregates remain customised; unmanaged identity/signature conflicts block. Retirement changes provenance, not world entities. Prepared-food reconciliation now honours the common writer's customisation result before assigning fields. Generated spoilage-rule identities are flushed and bound in the same transaction. A legacy zero-ID binding is repaired only when its unique live rule still matches the recorded complete stock fingerprint; ambiguous or customised candidates fail closed.

MySQL can return an item's decimal price at a different scale from its authored literal. Ownership comparison accepts that representation change only when the numeric price is identical and the complete live definition, with that scale alone adjusted, matches the recorded stock fingerprint. Authored decimal literals and canonical fingerprints remain unchanged. Genuine price or description changes still protect customised content. Recipe selector programs are saved as one batch before product XML captures their permanent IDs; a nonpositive selector ID blocks installation. Independent fresh databases may allocate different program IDs, so differential fresh-install checks resolve unique program identities and validate complete persisted signatures. Upgrade and unchanged-rerun checks require exact existing IDs and fingerprints.

A complete era run records its installed eras and two independent fingerprints for the admitted catalogue and the installed ownership records. The installer compares each fingerprint with its own previous value because synthetic capture IDs differ from persistent world IDs. A legacy installation establishes this baseline on its next full pass. If a required tag or component is missing and an attempted prototype is skipped, the summary identifies missing stock and the package remains available for update. A collection rolls back on missing stock. Timed transformations resolve their targets at item creation, so install the cooled or unlit form first.

When a managed prototype still matches its complete previous stock fingerprint, an update may detach superseded tag or component links from that prototype. The tag definitions, component definitions and existing objects remain in place. A builder-added tag protects the aggregate. The missing-link repair path can restore a missing relationship and discard redundant ancestor tags. It cannot replace other tags or components. Medieval stock now supplies the rawhide cord tag when it includes the cord bundle.

The item installer also indexes existing craft revisions by logical ID and natural key before it starts flushing batches. A stable-key rename can therefore find its previous record after the tracking cache has been cleared. If an untouched cooked recipe gains or loses inputs, the installer rebuilds its children before resolving ingredient slots against the new input IDs. A changed live fingerprint keeps the builder's version.

Outfit reconciliation resolves live item names/revisions once per batch, including tracked builder renames. This avoids repeated tracked-graph scans while preserving the live ownership signature. Item/component/tag caches similarly avoid repeated whole-catalogue lookup work.

Resolving an existing tag path replays its leaf-name bindings in creation order, including homonyms. It retains already-owned parent tags without claiming unowned parents or rewriting their provenance. A parent ownership ID mismatch blocks reconciliation.

The original native installer suppresses a second tall leather arrow-quiver definition because both recipes share one craft key. The first registered recipe remains stock. `SuppressedLegacyRecipeVariants` preserves the hidden Kushite definition as dependency-reviewed data for a future deliberate identity decision. Thirty-six recipes found only in the earlier incomplete synthetic capture are also retained as inactive research, and their existing ownership records are protected from retirement. Neither category is silently activated or discarded.

The Mirandola collection includes twenty workshop maintenance recipes. They use existing skill gates, real materials or tools and a condition repair input. The basket, document satchel and sewing chest are restricted to their medieval prototypes. Shared working tools gain wear through the selected historic hand-tool definitions. Inspect an existing world's revisions, component links and ability to service the items before upgrading live instances. The generic installer supplies recipes and prototypes. Employment requirements, ownership, purchasing and staffing are separate setting choices.

## Gaming sets and cutting tools

The pre-industrial and early modern pairs of bone dice use the shared `Dice_Pair_d6` prototype. The historical catalogue creates it on demand with `DicePerItem="2"`. Each pair stays together as one item. Loose six-sided dice continue to use `Dice_d6`. Retain the managed component and item identities on rerun and check for builder edits before changing existing links.

The Early Modern household selection adds `earlymodern_household_bone_dice_trio` alongside the Italian pack. The [three-die set](../../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/HistoricalSpecs01/Content/Batch001.cs) uses `Dice_Triple_d6` from UsefulSeeder. This single item works for ordinary rolls and [Zara](../../Items/Playing_Cards_Proposal.md#stock-games). The existing pair keeps its two-die component.

Eligible utility, fighting, boarding and hunting knives carry the `Functions / Separation / Cutting / Knife` tag. This lets a held or wielded knife satisfy the default `CutPurseToolTagName` check. The check uses the tag hierarchy, independently of the item's name and weapon classification. Games can select a different tool tag in their own configuration.

## Recipe difficulty and training

Active stock recipes use `Outcome.Fail` for spoilage. Set `Difficulty` on each typed recipe according to the work required. A change of colour or decorative motif alone generally leaves the grade unchanged. Minimum skills and required knowledge control access independently. Keep the single-roll target positive at the recipe's entry skill under the intended check system.

The following progression uses the [standard craft check](../../Crafting/Crafting_System_Runtime_and_Extensibility.md#skill-and-quality-model) and a classic improver with ten points per difficulty step and no offset. The training column is the next boundary. A character at or above that skill stops gaining from work at that grade. Personal caps, delays and improvement conditions still apply.

| Difficulty | Work examples | Training below | Success at skill 60 |
| --- | --- | ---: | ---: |
| Extremely Easy | Cut bandage rolls, fold an envelope | 30 | 100% |
| Very Easy | Trim a quill, weave a bread basket | 40 | 100% |
| Easy | Rule rag paper, bake a hearth loaf | 50 | 100% |
| Normal | Forge a chisel, weave a market basket | 60 | 99% |
| Hard | Make a hand saw or textile shears | 70 | 96% |
| Very Hard | Bind a large parchment codex, make a fine warded lock | 80 | 91% |
| Extremely Hard | Make a twisted-stem goblet, carve a pulpit | 90 | 81.51% |
| Insane | Bind a choir antiphonary, build a screw press | 100 | 64% |

The skill seeders own the outcome expression. Item Seeder owns each recipe's grade and failure threshold. When updating an existing world, inspect both. Verify any shop replacement yields and intermediate input allowances independently after changing either. Builder-edited recipes retain their existing ownership protection.

### Trade selection and upgrades

Choose the trade from the work involved. A cabinet that holds armour uses Carpentry, while fitting the armour itself uses Armourcrafting. The medieval and Renaissance finishing recipes keep their original knowledge and minimum skill requirements of 10 and 15 respectively. The knowledge can be shared by several trades. Each recipe supplies its own skill, tools and work phases.

For a trade that some worlds combine with another skill, list the specialist first in `CheckTraitChoices` followed by the appropriate broader trade. For example, a warded lock uses Locksmithing where available and Blacksmithing on a world without a separate locksmith skill. The installer selects the first configured trait, including package aliases. It binds the craft check, listing, permission and failure message to that same trait. This choice applies to the whole world. A character without the specialist skill cannot switch to the broader skill when both exist.

Check that an item in the selected eras can supply each required tool tag. The tag tree alone cannot establish this. The block carving knife, leather creaser and whetstone are shared by Medieval and Renaissance installations. The bronze and iron medieval penknives also supply the generic `Knife` tag. The era integration tests check tool availability against the items admitted by each selection.

The historical prefixes `Residual Stock/` and `General craftwork/` remain part of the stable keys for collection membership and ownership. Keep `UseExplicitStableReference` enabled when changing the displayed category. Reinstalling updates owned stock in place and preserves builder customisations. Check workers' skills, access and available tools before upgrading a world that uses these recipes. The current Mirandola collection selects the grooved sharpening whetstone from this group. It requires Masonry, a stone chisel and a hammer.

## Medical stock

Use `--medical-manifest proposed.json --eras "medieval renaissance"` for a selected source graph or `--medical-manifest installed.json --installed` for a read-only world comparison. See [medical products and upgrade procedure](../Medical_Catalogue_Corrections_Proposal.md#implemented-catalogue-and-upgrade-procedure) for selection, symbolic capture IDs, live stock, shop lines and rollback. Keep existing work intact until it finishes. The installer rejects replacement of active craft inputs or products and changes to the component set of deployed medical stock.

## Inventory, distribution and verification

`Seeded_Item_Manifest.json` is an inspection and provenance export. The compiled inventory spans all supported eras. It includes 44,632 identities across 23,626 items, 14,192 crafts, 2,622 components, 1,931 programs, 1,323 outfits and their supporting liquid, vehicle, knowledge, tag, material, spoilage, skin and variable records. A collection marker belongs to the installed world and is outside this inventory.

Cooks and potters can light an updraft kiln through separate recipes. Both require Historic Workshop Foundations, an unlit kiln and 600 g of oak. The Cooking recipe checks Cooking (or Cookery) at 10. The Pottery recipe checks Pottery at 15. Each rolls against its own skill and returns the unlit kiln on failure.

After changing catalogue definitions, run `--export-compiled-item-inventory`, rebuild, run `--capture-item-manifest-in-memory`, and run `--check-item-manifest`. The first command writes checked-in bounded inventory C# from the selected definitions; the second captures the inspection JSON with the current source fingerprint. These are explicit developer refresh operations, not build or installation prerequisites. Review both diffs and source/identity parity. Relational capture uses the protected `FUTUREMUD_ITEM_MANIFEST_CONNECTION_STRING` environment variable; positional credentials are rejected.

The installed executable loads the compiled inventory directly. Item Seeder checks the database migration history before displaying its packages. Database Seeder owns database creation, migrations, blank snapshots and launcher generation. Both products use framework-dependent single-file publication. Item Seeder selectively precompiles its catalogue assemblies.

Run the Item Seeder unit suite and relevant persistence tests. Use real MySQL first install, unchanged rerun, legacy upgrade, staged era additions, customisation/rename preservation, missing-link repair, permanent IDs and rollback checks. For construction-path changes, exercise actual runtime craft products, food ageing/XML reload, wearable profile resolution and vehicle graph references. Source hashes and insertion counts alone do not prove these behaviours. The [completion results](../ItemSeeder_Unified_Catalogue_Completion_Results.md) distinguish completed checks, failed/superseded attempts, performance evidence and unavailable native platforms.

See the [shared execution contract](README.md#shared-execution-contract), [dependency map](Dependency_Map.md), and [coverage matrix](Coverage_and_Evidence.md).

## Standalone product measurements

The comparison on 8 November 2026 used the bundled revision `7c92ff07d` and the split Database Seeder on the same Windows x64 workstation. Both clean Release builds used `dotnet build DatabaseSeeder/DatabaseSeeder.csproj -c Release -m:1 -p:RestoreBuildInParallel=false -p:NuGetAudit=false`. Timings are individual observations under development load.

| Database Seeder measurement | Bundled | Split |
| --- | ---: | ---: |
| Projects in the development solution filter | 107 | 28 |
| Item catalogue projects in that filter | 80 | 0 |
| Clean Release build, including restore | 23 min 48 s | 6 min 15 s |
| Debug startup through first package menu and immediate quit, same Medieval world | 24.91 s | 20.54 s |
| Framework-dependent single-file win-x64 ZIP, bytes | 108,918,851 | 74,257,987 |

The normal Engine filter, Database Seeder unit-test dependency graph, and Database Seeder publication contained zero item catalogue assemblies or projects. The separate item manifest reproduced all 43,825 bundled entries in order, including their per-entry fingerprints. On MySQL the standalone and bundled item reruns of the same old-world fixture produced identical ownership records for all 14,321 managed item-package aggregates.

## Consolidated catalogue design

This guide supersedes the completed unified-catalogue implementation proposal. Typed compiled definitions, admission metadata, shared writer/ownership contracts and the standalone installer boundary above are the maintained design. Keep the linked completion and stage receipts for measurements, native comparisons and stated platform/remaining admission limits; their old source layouts and test counts are historical evidence rather than current authoring instructions.
