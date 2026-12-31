# DatabaseSeeder Repeatability Strategy and Audit

## Purpose
This document is the durable reference for how DatabaseSeeder packages should behave over time.

The optional EnvironmentalExposureSeeder audits installed solids, liquids and gases and can install natural/industrial and fantasy reaction profiles, preparations and demonstration equipment. It is idempotent and preserves builder edits through seeder-managed records; unowned same-name collisions are reported rather than adopted. Its optional packs do not enable exposure or create hazardous rooms. Seeder rates are authored game-balance content and are not presented as health-profile calibration. See [Environmental Exposure Builder Guide](../Builder%20Guides/Environmental_Exposure_Builder_Guide.md) and [catalogue audit](../Environment/Environmental_Exposure_Seeder_Audit.md).

It has four jobs:

1. Define the seeder repeatability goals and contributor rules.
2. Record the verified current state of every live `IDatabaseSeeder`.
3. Classify which seeders are currently safe, additive, one-shot, or in need of deeper refactor work.
4. Keep the improvement backlog and conversion order in one place.

This document is based on verified code behavior in the current stock repo, not on intent alone.

## Target Principles
- Minimize questions. If multiple stock options can coexist safely, prefer shipping more stock content over asking the builder to choose only one path.
- Treat stock seed definitions as the base install truth. Clean installs should receive corrected content directly from the source definitions, not from follow-up repair passes.
- Reuse previous answers wherever practical. Shared setup answers should come from the generic `SeederChoice` answer-memory flow rather than bespoke helper logic.
- Present honest rerun semantics. If a seeder is additive, idempotent, or one-shot, the menu and package details should say so clearly.
- Prefer deterministic lookup-and-upsert behavior for stock-owned records. The default rule for repeatable seeders is: install missing stock records, update stock-owned canonical records when safe, and leave clearly user-customized records alone unless the seeder explicitly documents a different rule.
- Keep prerequisites explicit. A blocked seeder should explain what is missing instead of relying only on broad boolean probes.
- Treat the seeder framework as shared infrastructure. Foundational seeders should not solve repeatability in isolation.

## Occupied anatomy

Use the standard execution service and tracked EF writes for body definitions. On a populated world it protects existing race and saved-body anatomy, including shared ancestors. Supported edits produce an anatomy review package. The installer reports the deferred transaction and its package ID. Rerunning after the change applies allows the installer to finish recording its own work. An unsupported structural change fails with its field or relationship identified. A fresh, independent body definition can be installed directly. The Mythical Animal Seeder refreshes combat values and severance wording on its own custom bodies. Mythical races that share a human or ordinary animal prototype inherit its settings. Redirecting a race to a different prototype does not grant the installer authority to rewrite it. Run installers while the game is stopped. See [Anatomy change packages](../Characters/Anatomy_Change_Packages_Design.md#seeder-changes-and-saved-bodies) for the transaction boundary and review workflow.

## Interactive Console Presentation

Menu, package, question, and execution transitions reset the interactive screen and colours. Windows Terminal and TERM-based terminals also receive a scrollback-clear sequence so previous seeder runs do not remain above the new screen. Redirecting only stderr does not disable screen clearing; redirected input or output retains a continuous transcript without clearing or paging keystrokes. Menu validation messages are rendered after the clear.

Package descriptions and question prompts use the terminal width instead of a fixed 90-column layout. Long prompts pause for a key between screen-sized chunks. Question headings occupy one wrapped line instead of a decorative box. Runs retain their output until the user returns to the menu.

Contiguous lists of four or more `#Boption#F: description` entries use two columns at widths of 120 or more when this reduces their height, read down the left column then the right. Narrow terminals retain a wrapped single column. Calendar descriptions are compact enough to make this useful at ordinary desktop terminal widths. Colour markup does not count towards column widths. These are presentation changes only: question IDs, validators, defaults, remembered answers, replay profiles, and database persistence are unchanged.

## Armageddon time and sky additions

TimeSeeder's Armageddon mode preserves existing clock/calendar definitions and current time/date on rerun, using canonical aliases and adding missing time members. CelestialSeeder offers `Armageddon` on its `packages` selection screen, installing the three authored members together by stable preset markers while preserving existing IDs and builder edits. It validates the compatible Armageddon time system before mutation. All Debug replay profiles explicitly omit Armageddon from their `packages` selection, retaining their existing Earth-based worlds. Time's `clocks` question accepts multiple selections. The native Armageddon profile supplies `default` and the ordinary profiles supply `utc`. The start-year default is 1 only for Armageddon. See [TimeSeeder](Seeders/TimeSeeder.md#armageddon-option) and [CelestialSeeder](Seeders/CelestialSeeder.md#armageddon-option).

## Base Install Truth

SkillPackage now presents one named preset for package, gerund style and modern-skill inclusion: twelve Simple/Complex/RPI combinations plus Armageddon. Ordinary cap/improvement/branching choices remain independent; Armageddon supplies its fixed policy through the real canonical installer. The three replaced question IDs stay declared but inactive. Complete validated legacy answer history suggests a preset for explicit acceptance; no installed shape is guessed from names. Direct six-key callers remain compatible, successful executor runs persist both contracts, and conflicting explicit preset/legacy values fail before writes. This changes the SkillPackage question contract; the earlier console-layout-only statement above retains its original scope. See [SkillPackageSeeder](Seeders/SkillPackageSeeder.md).
Stock seed definitions are the canonical output of a clean install. When stock content is wrong, incomplete, poorly named, or inconsistent with the authoring rules, fix the definition that creates it so a new database receives the corrected data immediately.

Do not seed known-bad stock data and then rely on a follow-up correction method to make the install usable. Compatibility update paths are acceptable only when they serve existing databases that may already have old stock rows, or when a seeder has an explicitly documented `RepairExisting` or `FullReconcile` ownership model.

Any repair-capable or compatibility update path must be:

- narrow to stock-owned rows with stable lookup keys
- documented in this strategy and in the affected seeder or subsystem design note
- safe for builder-customized data
- unnecessary for a clean install to be correct

For source-only catalogue fixes, prefer invariant tests that scan the seed definitions or generated specs so regressions fail before they become seeded data.

Armageddon Setting item writers store catalogue labels in item `UniqueName` and single-word primary nouns in `Name`, including supplies, weapons, provisions, specialised items, supplemental supports, foci and devices. Templar items retain their stable-key unique names while correcting baselined primary nouns; the internal reviewed-device installer also reconciles both fields. Reruns reconcile stock-owned prototypes by retained ID. Only an exact legacy catalogue-label `Name` baseline with no unique-name baseline and an empty live unique name establishes ownership of that formerly blank field; already baselined blanks reconcile normally. Builder edits and unbaselined records remain preserved, and case-insensitive label collisions block updates. Fresh installs write both fields correctly. The separate Worldfile writer's corrected source-keyword, door and furniture nouns apply only to fresh imports; its one-time import contract is unchanged. See [Armageddon Setting](Seeders/ArmageddonSettingSeeder.md).

Mythical and Supernatural person-word eligibility uses a narrow legacy repair: only plain, unrestricted stock values with the matching auto-generated stock profile receive a race applicability prog. Existing progs, ongoing-validity rules and edited value/profile shapes are not adopted or replaced by this repair. Fresh words are created with gates attached. The gates cover all catalogue races sharing the word and their descendants; package availability detects repairable legacy words. No question, ordering, replay profile or schema changes are required. See the individual seeder documents for the existing-world rerun and reload procedure and their wider rerun behaviour.

## Taxonomy

`SeederManagedRecords` has an optional `SeedBaseline` longtext field for field-level three-way reconciliation. A null baseline denotes an existing record without established field ownership. Consumers using `SeederManagedRecordReconciler` preserve those fields, preserve builder additions/removals/edits on later runs, and keep the proposed stock baseline separate from the live overridden values. The helper requires identities to be resolved before use; a matching display name does not establish ownership. Existing fingerprint-only consumers retain their current behavior.

### Repeatability mode
- `OneShot`: not currently intended to be rerun safely.
- `Additive`: reruns are intended to add more stock content, not reconcile earlier stock records.
- `Idempotent`: reruns are expected not to duplicate stock-owned records.

### Update capability
- `None`: no supported repeatability beyond the initial install.
- `InstallMissing`: reruns can add missing stock records.
- `RepairExisting`: reruns can repair or refresh stock-owned records that already exist.
- `FullReconcile`: the seeder can fully reconcile stock-owned records against current stock definitions.

## 2026 Repeatability Reconciliation Update

- `CoreDataSeeder` is now `Idempotent` / `RepairExisting` only for its foundation catalogues. A detected rerun skips account and game-identity questions and never recreates bootstrap accounts, characters, cells, shards, zones, channels, settings, or helper progs. It reconciles stock tags, materials, liquids, gases, terrain foundations and forage profiles, units, colours, default planes, and hearing profiles by stable stock identities. Material-tag reconciliation resolves the expected parent hierarchy as well as the leaf name, so independent stock taxonomies can safely share leaf names such as `Apiary Product`; terrain atmosphere backfill materializes stock terrain rows before resolving gas or liquid IDs so MySQL readers are not overlapped during rerun repairs.
- `AttributeSeeder`, `HumanSeeder`, `AnimalSeeder`, and `CombatSeeder` are now repeat-safe and declared `Idempotent` / `FullReconcile`. Their recorded structural choices are reused on a rerun; when a choice cannot be recovered safely, the seeder preserves the installed shape rather than converting it.
- Human blood, sweat, and their dried residues resolve their solvent from the stock `water` liquid by name. Installation does not assume water has database ID 1; a missing water prerequisite produces an explicit error. This changes newly seeded references and requires no schema migration.
- Rerunnable metadata seeders now all declare `SafeToRunMoreThanOnce`. `ItemSeeder` is `Idempotent` / `FullReconcile`, backed by an executable aggregate manifest and durable `SeederManagedRecords` provenance.
- Combat remains one user-facing menu package. Its reconciliation is internally split into foundation, melee/shield, ranged, early-firearm, modern-firearm, armour, era-dependency, and auxiliary/manual-command modules with dependency ordering. Missing firearm modules remain opt-in; installed firearm modules are repaired when Combat is rerun.
- Stock reconciliation adds missing named records and required links, refreshes canonical stock scalar data where a stable ownership key exists, and retains builder-added extensions. Duplicate natural keys, incompatible fixed IDs, or unresolvable structural choices are reported rather than guessed.

For stock programs managed by `SeederRepeatabilityHelper.EnsureProg`, the supplied signature is authoritative. On rerun the helper loads stored parameters even when lazy loading is disabled, updates matching positions, adds missing positions and removes obsolete ones. An empty signature clears all parameters without replacing the program. The caller controls when changes are saved.

## Verified Current Baseline
- Phase 1 is verified complete in code:
  - generic seeder metadata and structured assessment states are live
  - shared answer reuse is live through `SeederChoice`-backed shared answer keys
  - the menu and package-detail UI now explain blocked, ready, additive rerun, update-available, and current states
  - additive rerun messaging is wired through seeder metadata rather than only color
  - contributor guidance for repeatability now lives in `DatabaseSeeder/AGENTS.md`
- `AIStorytellerSeeder`, `UsefulSeeder`, `MythicalAnimalSeeder`, `RobotSeeder`, `CelestialSeeder`, `CurrencySeeder`, and `ClanSeeder` now explicitly set `SafeToRunMoreThanOnce`.
- Kickstart tracks `Example Private Game`, `Example Gaming House` and `Example Facility` separately under `ai`. It creates each missing example disabled. An existing site's posts, assignments and orders belong to the builder. Reruns leave those choices and existing game configuration intact.
- `UsefulSeeder` now exposes its AI examples as one repeatable stock package question instead of the older `ai` / `ai2` split, and that package installs or refreshes stock-owned AI examples by stable names, including the `BasicMount` stock `MountAI` definition used by mount-capable NPC imports. The disabled `Example Games Room` is tracked by name under the same `ai` question. An existing row keeps its fields, table bindings and operating status. Only a missing example is added. The item component package flushes cards and rules within its transaction before allocating IDs for lighting.
- `CoreDataSeeder` now owns the stock terrain catalogue, the complete former Useful tag taxonomy, and stock terrain forage-profile backfill so terrain-aware packages and animal grazing systems can rely on default terrain yield capacities without an extra prompt.
- `AgricultureSeeder` installs repair-capable stock agriculture profiles, crop/herd/woodland definitions, operations, and backing local project templates by stable names, including broad stock coverage for common crops and rough land-expansion profiles.
- `PrimaryProductionSeeder` installs repair-capable stock primary-production local projects by deterministic project names, using stock visible resource props, commodity outputs, and bulk commodity requirements.
- `StockMeritsSeeder` now provides a repair-capable stock merits and flaws package built around stable merit names and tag-driven helper FutureProgs.
- `ItemSeeder` now registers its stock items, crafts, outfits, supporting definitions, lifecycle relationships, and complete vehicle graphs through one executable manifest. The checked-in `Seeded_Item_Manifest.json` is a generated review artefact; the executable registry is authoritative.
- Shared answer reuse is no longer combat-only. The live shared-answer wave covers combat message style, damage randomness, human health model, and non-human health model.
- Many legacy seeders still rely on coarse installed-state checks such as `Accounts.Any()`, `WeaponAttacks.Any()`, `ClimateModels.Any()`, `ChargenScreenStoryboards.Any()`, or `SurgicalProcedures.Any()`. Phase 2 is the wave intended to replace those with deterministic stock-key detection.
- Duplicate `SortOrder` values were previously unstable in the menu flow; the structured assessment/menu work now gives that ordering deterministic tie-breaking.
- Seeder metadata now also declares its provider-seeder dependencies. The menu derives a stable topological installation order from those declarations, and startup rejects missing providers, self-dependencies, and dependency cycles. Database-backed prerequisite predicates remain authoritative so custom worlds can satisfy a requirement without having run its stock provider.
- Combat is explicitly blocked until the selected attribute/skill foundations, Human race, and Core crossbow spanning-tool tags exist. This prevents its era dependency repair from failing after the user has already answered the combat questions.
- Weather/climate regression coverage already exists in `MudSharpCore Climate Tests`, centered on `WeatherSeederOceanicClimateTests.cs`, and should continue to carry the slow, opt-in simulation-regression side of seeder verification rather than the default unit-test pass.
- `WeatherSeeder` owns the natural-light attenuation values on its canonical weather events. Clear, dry, and humid skies preserve full natural light; scattered cloud uses `0.8`; overcast uses `0.5`; and rain or snow steps down from `0.6` for light precipitation through `0.4`, `0.25`, and `0.1` as severity increases. Sleet uses `0.3`. Fresh installation applies these values. Existing worlds use the explicit `hazards` update: it verifies legacy stock against canonical definitions, adds suitable lightning/dust variants, records climate-graph ownership, and preserves customised graphs and unowned collisions. It does not broadly rewrite weather, seasons, regional temperatures or rain settings. See [Weather System](../World/Weather_System.md).

## Seeder Audit Matrix
| Seeder | Sort | Current prerequisite logic | Current rerun signal | Current answer reuse | Current duplicate / update behavior | Current repair ability | Target classification | Complexity | Recommended next action |
| --- | ---: | --- | --- | --- | --- | --- | --- | --- | --- |
| `CoreDataSeeder` | 0 | No prerequisite beyond database itself | Existing Core choice or bootstrap account | Core choices are retained but not re-asked | Fresh runs create bootstrap records; reruns reconcile only stock tags, materials, fluids, gases, terrain/forage, units, colours, planes, and hearing profiles | Does not alter accounts, characters, world records, bootstrap settings, channels, or bootstrap progs; missing/zero firearm tag/material ID bindings are filled with custom-value diagnostics | `Idempotent` / `RepairExisting` | High | Keep the bootstrap-world boundary explicit |
| `TimeSeeder` | 5 | Requires an account | Stock clock, timezone and calendar aliases | Ask for speed only when no usable rate exists | Adds distinct calendar variants and missing links, recognises legacy Julian and Gregorian aliases and preserves existing dates and rates | Reuses installed variants and inherits the live clock rate for new clocks | `Idempotent` / `RepairExisting` | Medium | Cover mixed selections and legacy alias recognition |
| `CelestialSeeder` | 6 | Requires an account | `Ready`/`ExtraPackagesAvailable`/`MayAlreadyBeInstalled` by celestial count | None | Additive by count, no explicit reconciliation | None | `Additive` / `InstallMissing` | Low | Keep additive semantics, improve messaging and docs |
| `AttributeSeeder` | 10 | Requires an account | Installed attribute traits | Reuses recorded package/decorator choice | Retains the installed structural shape and reconciles stock stamina support | Preserves unrelated builder traits | `Idempotent` / `FullReconcile` | High | Keep shape inference conservative |
| `SkillPackageSeeder` | 11 | Requires account and attribute traits | Deterministic stock-key check on package-owned skills/language scaffolding | None | Upserts package skills, checks, decorators, improvers, and language scaffolding by stable names | Repairs seeded package in place | `Idempotent` / `RepairExisting` | Medium | Preserve mutual exclusivity with `SkillSeeder` and add repeatability coverage |
| `SkillSeeder` | 11 | Requires account and attribute traits | Deterministic stock-key check on example-skill markers | None | Upserts example skills, checks, and sample language records by stable names | Repairs seeded package in place | `Idempotent` / `RepairExisting` | Medium | Preserve alternative-path warning semantics and add repeatability coverage |
| `CurrencySeeder` | 20 | Requires an account | `ExtraPackagesAvailable` if any currency exists | None | Additive by currency presence | None | `Additive` / `InstallMissing` | Low | Present clearly as additive rerun package |
| `HumanSeeder` | 50 | Requires account, skill traits, and calendars | Installed Humanoid foundation and stock drift checks | Reuses recorded structural choices | Refreshes stock combat balance, satiation, language-trait, wear-profile, and disfigurement data without recreating the admin avatar | Existing human body/race shape is retained | `Idempotent` / `FullReconcile` | High | Extend stock graph manifests as new human content ships |
| `ClanSeeder` | 50 | Requires account, clock, and currency | `ExtraPackagesAvailable` if some templates missing | None | Additive by named template presence | None | `Additive` / `InstallMissing` | Low | Keep additive semantics, improve messaging and docs |
| `CombatSeeder` | 90 | Requires account, attributes, shared skill/check scaffolding, `Human`, and Core crossbow-spanning tags | Installed attack foundation and module checks | Reuses recorded structural choices; missing firearm modules remain opt-in | Dependency-ordered internal modules refresh stock formulas, expanded melee, ranged, era, modern-firearm, and auxiliary content | Builder-added records are retained | `Idempotent` / `FullReconcile` | High | Keep module identities and dependencies covered by tests |
| `ChargenSeeder` | 100 | Requires at least one account and the `Human` race | Deterministic stock-key check on canonical stages, helper progs, static settings, and default starting-location role | None | Upserts chargen resources, helper progs, special-application static settings, default starting-location role, and one canonical storyboard row per chargen stage | Repairs seeded package in place, collapses duplicate storyboard rows, preserves the existing free-knowledge body, and reconciles marked stock Culture/Health grant sections | `Idempotent` / `RepairExisting` | Medium | Keep expanding focused rerun tests and preserve builder-authored storyboard and free-knowledge content outside stock-managed sections |
| `CultureSeeder` | 101 | Requires `Human`, skill decorators, and chargen size progs | Deterministic stock-key check on seeded simple name cultures/profile markers and pack markers, plus safely repairable script-grant drift when Chargen exists | None | Upserts simple name cultures, random profiles, languages, accents, scripts, additive script-language memberships, mutual intelligibilities, ethnicities, cultures, stock blood/sweat materials, and its marked free-script-knowledge rules | Repairs seeded stock records in place, replaces drifted keyed ethnicity-characteristic joins, and preserves cross-pack, builder-added script memberships, and builder-authored free-knowledge logic | `Idempotent` / `RepairExisting` | Medium | Finish deeper race-specific Middle-earth rerun coverage and keep the language and heritage coverage matrices synchronized |
| `StockMeritsSeeder` | 102 | Requires account, `Human`, and a merit or quirk selection storyboard | Deterministic stock-key check on canonical stock merit names and helper progs | None | Upserts stock merits, flaws, and tag-driven helper progs by stable names | Repairs seeded package in place | `Idempotent` / `RepairExisting` | Medium | Keep the catalogue mode-neutral and expand it only where merit types have clear stock ownership boundaries |
| `ArenaSeeder` | 110 | Requires an economic zone | Deterministic named-arena stock-key check | None | Upserts named stock arena scaffold, classes, sides, event types, and helper progs | Repairs seeded package in place | `Idempotent` / `RepairExisting` | Medium | Add same-name rerun tests and keep live arena runtime data builder-owned |
| `AppraisalSeeder` / `Commercial Appraisal` | 100010 | Core progs and an ordinary appraisal check with a trainable skill | One-shot with `AppraisalSeedVersion` marker | No questions | Reuse the explicit binding or a single unambiguous skill. Skip claimed sample names. | None after installation | `OneShot` / `None` | Low | Preserve builder-owned rules and check on rerun |
| `MarketKnowledgeSeeder` / `Market Knowledge` | 100020 | Core account and progs, configured Appraisal skill | Install once, with a separate marker for the optional report recipe | No questions | Preserve custom checks, settings and project bindings. Install the report when stock writing supplies are available. | Add the pending report after supplies are installed | `Idempotent` / `InstallMissing` | Low | Preserve builder-owned rules and content |
| `UsefulSeeder` / `Kickstart` | 200 | Requires an account | Package-level readiness based on tracked AI examples plus legacy item markers | None before framework; now generic memory is available | Installs or refreshes stock AI examples by stable names and installs missing tracked package parts without duplication | Repair path exists for the stock AI example package; other subpackages remain install-missing only | `Idempotent` / `InstallMissing` | Medium | Keep subpackages on stable ownership boundaries and expand repair-capable coverage only where names cleanly imply stock ownership |
| `AIStorytellerSeeder` | 215 | Requires an account | `ExtraPackagesAvailable` for partial install, `MayAlreadyBeInstalled` when full | None | Reuses and updates existing sample storyteller records by name/function name | Yes, for stock sample records | `Idempotent` / `RepairExisting` | Low | Keep as reference implementation for repair-capable packages |
| `AgricultureSeeder` | 220 | Requires account, `AlwaysTrue`, all stock agriculture tags, and the Farming trait | Deterministic stock-key check on agriculture operation names | None | Upserts stock field profiles, crops, herds, woodlands, operations, and backing local project templates by stable names | Repairs stock-owned agriculture definitions and project templates in place | `Idempotent` / `RepairExisting` | Medium | Keep field/cell assignments builder-owned and expand stock examples only where definitions remain setting-neutral |
| `HealthSeeder` | 250 | Requires account, `Organic Humanoid`, and tool tags | Deterministic stock-key check on seeded procedures/knowledges/drugs, plus safely repairable medical-grant drift when Chargen exists | None | Upserts stock procedures, phases, knowledges, targets, drugs, and its marked free-medical-knowledge rules | Repairs seeded package in place with forward-only tech upgrades while preserving builder-authored free-knowledge logic | `Idempotent` / `RepairExisting` | Medium | Keep the acquisition-prog and free-grant contracts covered together |
| `AnimalSeeder` | 300 | Requires `Humanoid` body and `Simple` name culture | Installed Quadruped Base and stock drift checks | Reuses recorded non-human structural choices | Refreshes stock bodies, catalogue backfills, combat balance, AI, diet, wear, disfigurement, and auxiliary links | Builder-added animal content is retained | `Idempotent` / `FullReconcile` | High | Keep the body/race manifest checks expanding with stock content |
| `WeatherSeeder` | 300 | Requires account and at least one celestial | Deterministic stock-key check on seeded climate/weather markers | None | Fresh install creates the catalogue and rain settings; explicit hazards update adopts verified legacy stock and adds hazard variants, preserving custom graphs and controller assignments | Adds hazards to verified stock graphs | `Idempotent` / `RepairExisting` | Medium | Keep controller assignment builder-owned and expand regression coverage only where needed |
| `MythicalAnimalSeeder` | 302 | Requires human and animal body frameworks, corpse models, characteristic profiles, and non-human strategies | `MayAlreadyBeInstalled` only when all stock mythic races exist | Non-human health model, damage randomness, and combat message style are now shareable | Installs incrementally and skips existing stock mythic races | Install-missing only | `Idempotent` / `InstallMissing` | Medium | Document exact skip behavior and preserve as repeatable package |
| `RobotSeeder` | 305 | Requires humanoid and animal body frameworks, characteristic profiles, corpse models, tool tags, progs, and prerequisite attacks | `MayAlreadyBeInstalled` only when all tracked robot content exists | None | Installs incrementally and skips existing stock robot records | Install-missing only | `Idempotent` / `InstallMissing` | Medium | Document exact skip behavior and preserve as repeatable package |
| `ItemSeeder` | 400 | Requires Useful item component prerequisites | Provenance-backed fresh/current/update status | Recalls installed eras; reruns retain installed eras and may add implemented eras | Reconciles manifest-owned aggregate graphs by stable identity and last-applied fingerprint | Repairs untouched stock, restores required links, preserves builder-customized aggregates, retires removed definitions without deletion | `Idempotent` / `FullReconcile` | High | Keep every persistence path behind the manifest registry and check the generated manifest in CI |
| `PrimaryProductionSeeder` | 420 | Requires account, `AlwaysTrue`, primary-production tags/materials, primary-production visible resource props, bloomery apparatus, and stock labour traits | Deterministic stock-key check on `Stock Primary Production: ` project names | None | Upserts stock prospecting, extraction, quarrying, kiln, smelting, salt, tar, peat, pigment, and coal local project templates by deterministic names | Repairs stock-owned project definitions, labour, material requirements, and actions in place | `Idempotent` / `RepairExisting` | Medium | Keep resource-site placement builder-owned and expand database-backed rerun coverage after more primary-production chains ship |
| `LawSeeder` | 5000 | Requires account and currency | Named authority, managed law ID and exact stock baseline | Generated restriction tag per new court | New court installation or existing court preview and explicit safety repair | Changes only automatic and repeat flags on verified unchanged stock laws | `Idempotent` / `RepairExisting` | Medium | [Review existing laws and preview limitations](Seeders/LawSeeder.md#declared-rerun-and-ownership-contract) |

## Current Buckets
### Explicit rerunnable baseline
- `AIStorytellerSeeder`
- `UsefulSeeder`
- `MythicalAnimalSeeder`
- `RobotSeeder`
- `TimeSeeder`
- `SkillPackageSeeder`
- `SkillSeeder`
- `ChargenSeeder`
- `StockMeritsSeeder`
- `CultureSeeder`
- `HealthSeeder`
- `WeatherSeeder`
- `ArenaSeeder`
- `AgricultureSeeder`
- `PrimaryProductionSeeder`
- `LawSeeder`

### Additive but originally ambiguous
- `CelestialSeeder`
- `CurrencySeeder`
- `ClanSeeder`

### Manifest-backed full reconciliation
- `ItemSeeder`, with foundations, shared pre-industrial, Antiquity, Medieval, Renaissance, Early Modern, inactive shared-industrialised/Industrial/Modern/Nuclear/Information architecture, lifecycle, outfit, craft, and vehicle modules

## ItemSeeder Ownership and Revision Rules

### Stock colour lookup compatibility

CoreDataSeeder now gives 34 secondary legacy Colour characteristic values unique builder lookup names such as `banana yellow (stock colour 284)`. The original primary lookup remains `banana yellow`. These are existing compatibility identities, not additional colours: all characteristic-value IDs, referenced Colour IDs, RGB/basic/fancy presentation data and profile definitions remain intact. Runtime colour descriptions use the referenced Colour, not the qualified characteristic lookup name, so the suffix is not garment prose.

Fresh source definitions use the unique names directly. The ordinary Core foundation rerun applies [narrow compatibility rules](../../DatabaseSeeder/Seeders/CoreDataSeeder.ColourLookups.cs) only when both old values, their stock Colour signatures and the parent definition match, with no customised flags/progs, duplicate targets or name collisions. Other records remain untouched and ItemSeeder's exact preflight still rejects unresolved ambiguities. Saved item XML and character selections retain their original value IDs. No migration, deletion, ID remapping or new installer package is introduced.

The four stock `Colour`/`Colour1`/`Colour2`/`Colour3` patterns now match complete variable names. A rerun anchors only their exact old stock patterns with the expected definition type/model/parent, preserving custom patterns. This prevents the general colour channel from capturing `finecolour` or a numbered channel. Existing Fine/Drab definitions and all IDs are retained. Runtime load arguments accept punctuation in quoted values and hyphenated unquoted lookup names; tests assert actual selection without random fallback.

### Clothing material-colour prerequisite stock

CoreDataSeeder also installs missing leather/wood/lacquer clothing colour profiles from existing Colour values. It validates all missing definitions before adding any, retains customised existing profiles, and never creates replacement colour identities. UsefulSeeder supplies the corresponding three Variable components and preserves installed component revisions on rerun; missing, ambiguous or incompatible profile prerequisites fail before that Variable batch. All three are standard-item package completeness markers: an otherwise complete older installation advertises missing stock rather than appearing current. The existing `items` question and all five replay profiles' `items=yes` answers remain unchanged. See the [native-material checkpoint](./Industrialised_Clothing_Wave2_Infrastructure_and_Gate2.md#native-material-colour-prerequisites).

### Human clothing prerequisite stock

HumanSeeder installs the 43 Industrialised/historical-correction wearable configurations and 109 consumed layer variants by stable component names. Fresh wear-stock installation and baseline upgrades use the same source definitions and produce identical graphs. Missing profiles/components are restored; existing clothing profiles, source wearable components and every existing variant revision are preserved, including builder customisations. This is install-missing behaviour within HumanSeeder's wider repair-capable package, not blanket ownership over customised clothing data. Thickness variants retain the actual current source's profiles, default, bulky/visibility flags and other supported configuration while changing layer consumption and, only when explicitly authored, bulk on a separately named identity. The two lounge jackets, rain shell and selected historical under/over-robes use non-bulky variants; other inherited flags remain unchanged. The entire missing variant batch is validated before insertion. Missing, ambiguous, non-current, invalid or conditionally wearable source components fail with a named prerequisite error, rather than creating invalid references or partially inserting that batch. No question, replay profile or selectable package is added. ItemSeeder must still validate actual revisions and full outfit composition before admission.

### Item aggregates

FutureMUD Item Seeder is an optional download. Run Database Seeder to prepare the schema and foundation packages, then connect Item Seeder to the same database. Database Seeder owns schema upgrades, Core, Useful, Humans, Animals and Agriculture. Item Seeder owns Items and the disabled Primary Production package. Its menu reports the missing provider records; custom worlds may supply equivalent records directly. Existing worlds retain their item choices and ownership history. The manifest and catalogue developer commands now run from the Item Seeder project.

- Stable references identify logical item prototypes; several revisions of one logical ID are valid, while the same active reference on multiple logical IDs blocks the run.
- Provenance is stored per logical aggregate. Item, craft, outfit, and vehicle fingerprints include their owned child graphs.
- Item reconciliation retains the revision already attached for a logical component ID; a newer current stock revision must not be added alongside it as a second component. Clothing preflight resolves the actual attached revision, not a same-name current replacement. Approved historical clothing dependencies retain their original aggregate owner, but their presence alone does not infer selection of that entire earlier-era package, including after their later-era admission is removed. Explicit answers, remembered era selection and other managed era content still determine genuine earlier-era installs.
- Clothing component, wearable-geometry and mandatory-layer checks use read-only snapshots before mutation. Invalid profiles, definite outfit layer/bulky conflicts and garments that cannot be worn alone fail without adopting records or writing default settings. These checks are not the remaining complete-inventory, anatomy/attachment or full-batch ownership proof; failed preflight still forbids every clothing application step.
- A legacy row is adopted only when its unique identity and complete canonical signature match. Drifted or ambiguous untracked rows remain unmanaged and block mutation.
- A managed aggregate is refreshed only while its live fingerprint matches the last applied stock fingerprint. Any builder modification preserves the entire aggregate.
- Clothing skins receive a read-only whole-batch ownership/signature check before clothing application, reused by the historical skin writer before changing its first batch entry. Exact unmanaged stock is adopted only during application. Managed logical IDs resolve compatible renamed/current revisions; duplicates, competing claims, missing-current states, unmanaged drift and preserved skins targeting another base reject. This does not close arbitrary custom-skin palette proof.
- Clothing outfits use a shared read-only whole-batch target/signature check before application and in the historical writer. Name/marker collisions, competing logical-ID ownership and unmanaged drift reject before earlier templates or provenance change. Compatible renamed templates, removed markers and customised defaults are preserved by managed identity. Live outfit signatures use managed skin IDs and stable keys rather than mutable skin names. Complete actual preserved-graph validation remains required; see the [outfit checkpoint](./Industrialised_Clothing_Wave2_Infrastructure_and_Gate2.md#outfit-batch-ownership-before-mutation).
- Normalized clothing recipes preflight their complete admitted craft/access-prog batch before clothing application and before the first adapter write. Unique current revisions and logical ownership resolve independently of mutable names; unmanaged rows need complete signatures. Shared identical planned gates are permitted, conflicting definitions or incompatible callable contracts reject, and fresh recipes need not have their future progs pre-created. The direct trait-gate writer validates all three targets before insertion. Valid customisations remain preserved, while source updates use tracked trait bindings. These checks do not certify every actual preserved recipe dependency or close database proof; see the [craft checkpoint](./Industrialised_Clothing_Wave2_Infrastructure_and_Gate2.md#craft-and-access-prog-ownership-before-mutation).
- New physical clothing bases receive complete target/signature ownership preflight and actual retained/projected component checks. Managed renames retain their logical IDs and are explicitly preserved, since canonical fingerprints do not include mutable unique names. The item writer rechecks the complete new-clothing ownership batch before its first application.
- Newly created outfits, progs and knowledge receive generated logical IDs during the first install's normal flush, before detachment. The complete pending batch validates exact entity/ownership identity, positive permanent keys and noncompeting claims before assigning any ID. A second save persists IDs inside the existing ItemSeeder transaction without changing fingerprints or application timestamps; failed saves retain pending state for retry. In-memory regressions do not prove MySQL rollback. Existing unresolvable legacy ownership is not guessed from names. See the [first-install checkpoint](./Industrialised_Clothing_Wave2_Infrastructure_and_Gate2.md#first-install-identities-and-new-base-ownership).
- Clothing reuse preflight projects the actual item writer. Exact untouched managed aggregates may replace obsolete component links, retaining attached revisions for continuing logical IDs. Missing-link repair stays additive; customised aggregates remain unchanged and must satisfy the intended clothing use as installed. Unresolved or duplicate links omitted by the name-only fingerprint block replacement. Only prototype relationships are replaced: component definitions and item instances are not deleted. Preflight performs no mutation, and full-batch ownership/database proof remains required.
- Builder-added records and relationships are retained. Removed stock is marked retired in provenance and is never deleted.
- Industrial is selectable now that its executable module contains real stock definitions. Modern, Nuclear, and Information remain unavailable until their independent activation gates pass. `revolution`, `atomic`, and `computer` remain accepted aliases for compatibility with VehicleSeeder data.
- Later-era technology-profile questions are owned by ItemSeeder. All replay profiles inventory answers for the profile and each custom dimension even while current-era filters keep them inactive. Reusable profile components are UsefulSeeder-owned prerequisites.
- Once later-era stock exists on a non-empty database, normal reconciliation must not change the remembered technology profile. A profile conversion requires an explicit migration because it can replace component graphs across managed and customised items.
- `--check-item-manifest` validates the checked-in registry without a database. `--export-item-manifest [path]` exports the same canonical document without connecting to a database.

## Debug Replay Profiles

The fixed local connection template uses `SslMode=Disabled`, the supported spelling for its existing no-TLS development connection in both MySql.Data and MySqlConnector. Connector/NET 9.6 removed the deprecated `None` spelling.

Debug builds expose a `REPLAY` option at the package menu for unattended developer setup. It is deliberately not part of a Release build or a consumer-facing installer path. Debug startup asks for a nonblank database name, inserts it into the fixed local development connection template with a MySQL connection-string builder, and then shows the ordinary interactive menu or the replay-profile menu. Manifest and blank-snapshot command modes remain noninteractive and retain their existing argument/environment-variable behavior.

Run Database Seeder replay first. To add the optional era catalogue, open Item Seeder separately, select the same prepared local database, and choose its replay. Each product checks its own enabled packages and question inventory. The matching profile IDs are:

- `medieval-standard` for a Medieval baseline.
- `renaissance-standard` for cumulative Medieval and Renaissance content.
- `early-modern-standard` for cumulative Medieval, Renaissance, and Early Modern content using the Europe/1703 DemoMUD-style baseline.
- `industrial-neutral` for cumulative content through Industrial using the neutral compatibility profile.
- `industrial-custom` for the same era set using explicit custom power, paper, telecommunications, network/media and vehicle-service bindings.
- `armageddon-native` for the Armageddon foundation and worldfile setup. The item profile skips the generic catalogue only after confirming the Armageddon skill preset in the target.

The foundation replay selects Commercial Appraisal after stock merits. Core and either skill installer alone leave player-facing appraisal disabled.

The foundation replay then selects Market Knowledge. It enables the optional feature and provisions a private scouting project. Its report recipe is added when the stock writing supplies are available. The Armageddon replay inherits these steps.

Each profile is a typed inventory of concrete seeder types and question IDs; it is not a recording of menu positions, display names, or console keystrokes. The inventory includes every enabled seeder in the current dependency plan except the intentionally alternative `SkillSeeder`; it uses `SkillPackageSeeder` instead. It includes the Mythical, Supernatural, Robot, and AI Storyteller packages. Answers are stored for every declared question, including questions that may be inactive for one particular profile run. The runner re-evaluates filters and validators against the live database, ignores supplied answers for inactive questions, and rejects an active missing or invalid answer before the relevant seeder starts.

Item Seeder also provides the independent `mirandola-1511` replay for a prepared disposable world. It answers `eras` with [`collection:mirandola-1511`](Seeders/ItemSeeder_Collections.md). Only use it on a first Items install or the same collection. The cumulative `renaissance-standard` profile selects both complete eras. There is no corresponding Database Seeder replay for the collection.

For ItemSeeder this inventory includes `technologyprofile`, `technologypower`, `technologypaper`, `technologytelecom`, `technologynetworkmedia`, and `technologyvehicle`. The standard profiles select `neutral`. The `industrial-custom` profile activates its explicit custom answers. Inactive answers remain inventoried so question-contract drift stays visible.

For CelestialSeeder, the five non-Armageddon profiles include `packages=EarthSun EarthMoon Jupiter Rails Scripts MorningStar MorningGlow`, all four calendar answers and all four epoch answers. The former install yes/no and name questions are removed. Interactive installation defaults to `EarthSun EarthMoon`; only selected incomplete packages ask follow-up questions, with the sole installed calendar selected automatically and stock Sun/Moon names applied. Its six geography-independent examples remain unattached; `SeederPreset` identifies existing members so reruns preserve IDs and builder edits while adding missing examples. Physical celestial packages retain their established detection and source formats.

Database Seeder replay requires a freshly migrated, unseeded database. The runner refuses a target with bootstrap accounts or remembered seeder choices and never resets, overwrites, or cross-seeder-rolls back a database. Each completed seeder commits through the same executor used by the interactive path. A blocked prerequisite or exception stops the run immediately; completed work is preserved, later steps are not run, and the result reports completed, failed, and unstarted steps.

The profiles use the Debug-only bootstrap credential `DebugReplayOnly!2026`. The UI warns that this credential and workflow must never be used for a reachable or production database.

Database Seeder profiles explicitly answer `install-psionics=yes` to exercise the optional Psionics package; interactive installation retains its yes/no choice.

### Replay-profile maintenance

Treat a replay-profile failure as deliberate configuration drift, not a reason to silently fall back to defaults. Review and update the owning product’s profiles whenever any enabled seeder, dependency/order metadata, question ID, filter, validator, default, or recommended answer changes. In particular, a new enabled seeder must be placed in dependency order, a removed or disabled one must be removed from the inventory, and a changed conditional question must still have a complete inventoried answer even if it is inactive in a profile today.

`SeederReplayTests` is the required fast gate for this contract. It verifies the full profile inventories, exact order, question coverage, the deliberate Skill Examples exclusion, connection construction, conditional answers, blocked prerequisites, persistence, and stop-on-failure behavior. These tests use in-memory fixtures and test seeders for execution control; they do not execute the complete stock profiles against MySQL. Run the full `DatabaseSeeder Unit Tests` suite after any DatabaseSeeder workflow or profile change, and use a disposable freshly migrated MySQL database for end-to-end profile verification.

Core bootstrap installs only missing mandatory static configurations, preserving settings already supplied by migrations or the blank snapshot. Bootstrap-specific board, prog, and expression references are still assigned to the newly created records. `CoreDataSeederStaticSettingsTests` executes the real static-string/settings phase with empty settings and with persisted economy analytics settings, both tracked and untracked, and verifies that existing values survive and missing defaults and bootstrap references are installed. This guards the migration/Core duplicate-key regression without claiming full MySQL replay coverage.

## System-Level Findings

### Menu and status flow
- The old menu ordered only by `SortOrder`, so duplicate values produced unstable ordering.
- The old package-detail view only warned for `PrerequisitesNotMet` and `MayAlreadyBeInstalled`. `ExtraPackagesAvailable` had no explanatory detail.
- The new framework introduces structured seeder assessments so the menu can distinguish blocked, ready, additive rerun, update-available, and current packages.

### Answer memory
- The old answer-memory behavior was effectively custom combat-message reuse only.
- The new framework adds generic shared answer keys on top of `SeederChoice`, while keeping the existing schema.
- The first shared-answer wave covers:
  - combat message style
  - damage randomness
  - human health model
  - non-human health model

### Prerequisites
- Most legacy prerequisite checks were broad booleans embedded in `ShouldSeedData`.
- The new framework adds explicit prerequisite metadata so package detail can name what is missing, even while legacy `ShouldSeedData` remains in place for compatibility.
- `DependencySeederTypes` supplies the separate ordering graph. Do not use it as the runtime readiness check: a custom database may provide equivalent records without having used the stock source seeder. Keep the exact database predicate in `Prerequisites` and declare only genuine stock-provider relationships as ordering edges.
- Dependencies must remain acyclic. The database-seeder unit suite reflects every discoverable seeder, verifies the graph has no errors, and asserts the critical Useful → Combat/Item/Economy and Animal → Mythical → Supernatural paths.

## Current Framework Decisions
- Keep the legacy tuple-based `SeederQuestions`, `SafeToRunMoreThanOnce`, and `ShouldSeedData` members for compatibility.
- Add richer concepts alongside them:
  - `SeederQuestion`
  - `SeederMetadata`
  - `SeederAssessment`
  - shared answer keys backed by `SeederChoice`
- Prefer central registries and shared framework code over mass rewriting every seeder at once.
- Do not enable Pomelo `EnableStringComparisonTranslations` as the default seeder fix. Provider opt-in is lower-touch, but Pomelo warns it can reduce index usage depending on collation and comparison mode, so the preferred seeder pattern is explicit query shaping: use SQL only for safe prefilters where practical, then finish case-insensitive matching in memory.

## Backlog and Conversion Order
### Phase 1: verified complete
- Add generic seeder metadata and assessment framework.
- Add generic question enrichment and shared answer memory.
- Update the menu and package-detail UI to use structured assessment states.
- Align `CelestialSeeder`, `CurrencySeeder`, and `ClanSeeder` with additive-rerun messaging.
- Update contributor guidance and record the audit.

### Phase 2: quick wins and medium conversions
- Convert `TimeSeeder`, `WeatherSeeder`, `HealthSeeder`, `CultureSeeder`, `SkillPackageSeeder`, `SkillSeeder`, `ChargenSeeder` and `ArenaSeeder` to deterministic lookup-and-upsert behavior where practical.
- Keep `LawSeeder` on its separate preview and explicit repair path. Removed laws and authority customisations must survive.
- Keep the default rule for this wave:
  - install missing stock records
  - update canonical stock-owned records when safe
  - leave clearly user-customized records alone unless explicitly documented

### Phase 3: high-complexity individual design plans
- `CoreDataSeeder`
- `HumanSeeder`
- `CombatSeeder`
- `AnimalSeeder`
- `ItemSeeder`

These five seeders need separate design work before repeatability claims are expanded because they seed foundational or very large interdependent graphs.

## UsefulSeeder media component package

The UsefulSeeder modern-component package owns deterministic component prototypes only for `MediaCamera_Video`, `MediaCamera_AV`, `PushToTalkMicrophone_Standard`, `MediaMonitor_AV`, `MediaSpeaker_Standard`, `ComputerMediaInterface_AV`, VHS and compact-cassette `MediaDeck`/`MediaStorageMedium` pairs, `MediaCable_AV`, and `MediaSplitter_AV`. It creates no finished camera, monitor, VCR, or boombox item prototypes and adds no new question; the existing Debug replay answer remains `modernitems=yes`.

The modern-package marker list and repeatability test own this complete media set. Reruns must preserve exactly one row per stable component name, retain the expected type/format/capability/capacity definitions, and must not recreate the retired `Tape` rows. Builders compose stock items from these components in their game-specific content layer.

## Contributor Checklist
- When adding or changing a seeder, update both its metadata and any shared-answer mapping that applies.
- Fix incorrect stock content at the seed definition first. Do not add a correction layer that is required for a clean install to be correct.
- If a seeder becomes safely rerunnable, document whether it is additive, install-missing, repair-capable, or full-reconcile.
- Add compatibility repair/update code only for existing databases or explicitly owned rerun reconciliation, and keep it narrow and documented.
- Do not rely on `ExtraPackagesAvailable` alone to communicate rerun safety.
- Do not pass `StringComparison`-based predicates directly into EF-translated seeder queries. Use `AsEnumerable()` explicitly or shape the query so EF only handles the safe prefilter.
- Prefer deterministic, stock-owned lookup keys over “anything exists” installed-state checks.
- If a seeder cannot yet be made repeatable safely, document why in this file instead of implying support.



## Armageddon fixed installation settings (S1)

The optional standalone Armageddon seeder prepares one fixed Classic/Simple direction, the earlier Chargen class setting, and typed native foundation IDs. First opt-in validates the embedded approved stock graph and native dependencies, then commits the dedicated null-LogicalId installation metadata record and three shared-answer mirrors atomically before catalogue modules. Later runs preserve choices; corrupt/missing/competing ownership and conflicting mirrors fail closed. Generic answer persistence remains after SeedData, so the dedicated initial transaction preserves choices across a later module failure. Chargen class answers now mirror `use-classes`; existing own answers remain accepted when the actual RolePicker agrees.

Product-local prepared-world Debug profiles declare all seven current question IDs and decline this optional package; the product's native replay installs it. Generic Database Seeder profiles contain no optional Armageddon steps. Existing prepared-world APIs retain their historical bindings, but cannot bypass fixed full-package settings. S1 creates no catalogue/player content. The same opt-in entrypoint continues through S2's independently committed progression foundations and the S3 catalogue composite: supplies, weapons, provisions, anatomy, races/ethnicities/culture, controllers, NPC templates and specialised stock. Successful earlier batches survive later failures and fixed-choice reruns resume/repair using retained identities and builder-preserving baselines. Dependencies include installed time, health, human, combat and item foundations. Package question IDs and answers are unchanged; admissions remain disabled. S4-S6 and N24 remain separate gates. See [S1 contract and acceptance](../Armageddon/Magic/Installation_Settings_S1_20261011.md) and [S2 progression/staging](../Armageddon/Magic/Stock_Progression_S2_20261011.md).

Core tag identities and guarded settings now follow [Core tag foundations](Core_Tag_Foundations.md). Useful has no tags question or tag installation marker. Its optional components and templates consume Core identities; generated room templates bind selectors explicitly to IDs and preserve renamed or edited owned templates. Genuine Useful component dependencies remain, including Item/AnimalButchery and the optional approved firearm Sheath donor.

## Weather timing and Armageddon weather

WeatherSeeder `install` remains fresh-only. `weathercelestial` auto-selects one eligible daylight context or asks for an explicit eligible ID; all maintained Debug inventories explicitly select ID 1. Native day/year lengths determine fresh hourly tables, conventional season offsets and multi-day drift periods. The hazards-only operation uses explicit canonical reference timing to verify graphs and never converts existing timing. No timing-repair operation is added.

Full Armageddon setting installation offers `armageddon-weather`; maintained replays explicitly decline it. Contextual yes requires compatible Armageddon time/Suk-Krath and verified shared weather/dust foundations. Explicit selection validates these and ownership/name/row conflicts before fixed setting preparation. The additive package owns nine seasonal subdivisions, four climate models and four regional temperature tables under `setting-weather-v1`. Field-level baselines preserve customisations, including whole edited transition XML and hourly table XML fields, and restore missing owned rows. Controllers and zones are never assigned or retargeted. See the [setting authoring guide](Seeders/ArmageddonSettingSeeder.md#regional-weather).


## Standalone Armageddon product boundary

Armageddon Setting and Armageddon Worldfile are owned by `ArmageddonSeeder`, with an independent solution, test suite, Debug replay and local packaging. `SeederFoundations` owns the reusable packages compiled from `DatabaseSeeder/Seeders`; `SeederFramework` retains the shared host/execution/question contracts. Foundation discovery explicitly uses its assembly, while the Armageddon host combines foundation and product packages. Base Database Seeder and Item Seeder do not reference the Armageddon executable or resources.

The optional setting integration supplies canonical skill creation/resolution, combat checks/ownership and optional Farming support. The normal installer hides/rejects unavailable setting presets; existing setting-skill ownership blocks accidental generic reseeding. Lightweight time/celestial presets remain generic foundations. Stable package names, question IDs, seed ownership/manifests and builder-edit protection are retained. Generic Debug profiles no longer include Setting/Worldfile steps. Armageddon replay validates its own complete enabled inventory and refuses nonblank databases; Release excludes Debug replay.

The Worldfile package still has no questions, requires external private data and cannot rerun/update an existing imported world. Product preparation never embeds original worldfiles or grants new migration authority. See [Armageddon product instructions](../../ArmageddonSeeder/README.md).
