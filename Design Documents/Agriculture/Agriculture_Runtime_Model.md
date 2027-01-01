# Agriculture Runtime Model

## Persistence
The agriculture tables live in `MudsharpDatabaseLibrary`:

- `AgricultureFieldProfiles`
- `AgricultureCropDefinitions`
- `AgricultureHerdDefinitions`
- `AgricultureWoodlandDefinitions`
- `AgricultureOperations`
- `AgricultureFields`
- `AgricultureFieldCrops`
- `AgricultureFieldHerds`
- `AgricultureFieldWoodlands`
- `AgricultureProjectContexts`

`AgricultureFields.CellId` is unique, enforcing one field per cell. `Terrains.DefaultAgricultureFieldProfileId` stores the terrain-level default profile. `AgricultureProjectContexts.ActiveProjectId` links a live local project to its dynamic field operation context.

Canonical NPC archival classifies only the known `AgricultureOperations.Definition`
Operation XML, `AgricultureCropDefinitions.Definition` Crop XML and
`AgricultureFieldProfiles.Definition` Profile XML as scalars and static
builder names. Numeric material, tag, score and planting-window names do not identify live
characters or bodies. Unknown or malformed XML shapes retain the physical graph, including
future fields that ordinary Agriculture loaders might ignore. Other Agriculture serialized
columns and typed relationships retain their existing reference checks. See the
[archival contract](../Magic/Spell_Owned_Lifecycle.md#canonical-npc-archival-boundary).

## Field Scores
Fields store these 0-100 scores:

- moisture
- drainage
- nutrients
- salinity
- topsoil
- tilth
- rockiness
- weeds
- pests
- fence integrity
- pasture biomass
- general condition

Player-facing output shows qualitative bands. Administrators see exact values through `field look`.

The enum also reserves `Custom1` through `Custom12`. These slots are disabled by default through the `AgricultureCustomScoreTypes` static configuration. When a slot is enabled, the configuration supplies its display name and whether higher values are beneficial or harmful. Built-in scores remain stored in their existing `AgricultureFields` columns; custom live field values are stored in the field definition XML under `<CustomScores>`.

Apiary adjunct state is also stored in the field definition XML, under `<Apiary>`. This keeps hive count, colony health, stores, yield potential, pollination radius, and derived pollination strength beside the field state without adding another EF table. Herd rows continue to use the existing `AgricultureFieldHerds` table and store secondary product yield potential in their definition XML.

Profiles, operations, and crop definitions persist score references by stable enum slot name. This means a builder can rename `Custom1` from one local term to another without rewriting existing field profile, operation, crop, or field XML.

## Daily Tick
The main agriculture schedule starts once every 60 real minutes while the server is online. The term `DailyTick()` describes one simulation step. Each [scheduled pass](../Core/World_Callback_Execution.md#agriculture-and-ecology) visits a snapshot of the fields in order across multiple world loops. New fields wait until the next pass. Removed fields and replacements are skipped. Each remaining field uses its current state when visited, including operations completed since the start of the pass.

The field samples current precipitation, then updates drainage effects, apiary, crop, herds and woodland in order. Applicable checks use current temperature and pollination support. Each field finishes before the next starts. Ordinary saves can commit part of a pass. After a restart fields resume from saved values at the next scheduled tick.

The tick applies coarse pressure:

- moisture responds to precipitation and drainage.
- crops gain growth days when conditions are reasonable.
- crop stress reduces health and yield potential.
- crop definitions can include additional score ranges, including custom score ranges, and out-of-range values count as stress.
- happy apiaries build stores and yield potential, and crop or orchard fields can receive capped pollination support from the best happy apiary within range.
- unmanaged weeds and pests increase slowly.
- fed herds consume pasture biomass, improve condition, and build secondary product yield potential when their definition has outputs.
- overstocked herds can damage fences, topsoil, compaction, condition, and secondary product yield potential.
- managed woodlands gain growth and yield potential slowly, with pest and condition pressure.

The point is to create agricultural consequences and timing, not a detailed soil simulator.

## Crop State
A crop field can hold one `AgricultureFieldCrop` row:

- crop definition
- growth stage
- growth days
- harvest count
- health
- yield potential
- planted MUD datetime text

Crop stages are `Planted`, `Germinating`, `Growing`, `Setting`, `Harvestable`, `Overripe`, and `Failed`. Sowing creates annual crop state, ticks advance it, and annual harvest operations clear it back to fallow.

Crop definitions can include planting windows, seed-requirement metadata, and one or more commodity outputs in their XML definition. Planting windows are saved as stable group or season names under `<PlantingWindows>`. No planting windows means unrestricted, which preserves older custom crops. Ordinary fields use the project's material requirements. Scaled plots also use the selected crop's planting stock to determine the material and amount.

Sow and orchard planting operations check the crop's planting windows against the field's current local season before a project starts. The agriculture completion action revalidates through the same operation path, so a long-running project that finishes after the valid planting window has closed does not bypass the crop rule.

When a cell has a weather controller, the current season is matched by season group, season name, or display name. If the cell has no current season, group windows fall back to the `AgricultureSeasonGroupWindows` static configuration, which maps broad groups such as Winter, Spring, Summer, and Autumn to normalized celestial-year fractions. Exact season-name windows require a live local season and do not use the fallback.

Harvesting creates commodity piles in the field cell, scaled by the crop's current health and yield potential. Overripe crops can still be harvested, but their output multiplier is lower than a clean harvest.

Seed stock is represented as ordinary commodity piles with a secondary `Seeds` tag. Stock crop definitions also tag their main edible or usable yield as `Seeded Yield`, which lets the generic `select seed stock` craft convert a portion of harvested commodity into seed-tagged commodity of the same material.

Stock crop outputs use the ordinary seeded material catalogue. Where a crop name would collide with a non-food material, such as walnut wood, the agriculture output uses a distinct food material such as `walnut nut`.

Optional crop score ranges are saved under `<ScoreRanges>`. They are independent of moisture and temperature, so a non-terrestrial crop can require a configured field score such as magical saturation, radiation, nutrient medium quality, or other setting-specific resources.

Crop definitions can also save pollination metadata. `None` crops ignore apiaries, `Beneficial` and `Strong` crops can receive capped daily health and yield bonuses during `Growing` and `Setting`, and `Required` crops take a stress penalty while setting fruit if no happy apiary support is in range. The stock crop catalogue uses concrete crop rules instead of assigning pollination to whole crop families.

## Orchard State
Orchards, vineyards, nut groves, and similar perennial crops use the `Orchard` field use and the same `AgricultureFieldCrop` persistence row as annual crops. Their crop definitions set `perennial=true`, use `growthDays` for establishment time, and use `harvestCycleDays` for recurring harvest cadence after the first successful harvest.

`PlantOrchard` operations require a perennial crop target and leave the field in `Orchard` use. Harvest operations for orchard fields release commodity outputs, increment the crop harvest count, reset growth days to the next cycle, and leave the crop in place rather than clearing the field to fallow.

## Herd State
Pasture fields can hold one or more `AgricultureFieldHerd` rows. Herds are abstract by default:

- herd definition
- head count
- condition
- secondary product yield potential

Animal-unit and daily-graze settings translate head count into pressure. Moderate grazing can be beneficial through nutrient cycling, while overstocking damages pasture biomass, topsoil, tilth, condition, fencing, and any pending secondary product yield.

Herd definitions can define per-head secondary commodity outputs, such as raw milk, wool, eggs, and manure. Stock cattle, sheep/goat, horse, pig, and poultry definitions use this for culture-neutral pastoral products, including a horse-herd milk path for kumis-facing foodways. Fed herds build a 0-100 secondary yield potential over daily ticks. The `HarvestHerdProducts` operation releases the configured outputs scaled by head count, herd condition, yield potential, and operation multiplier, then consumes the operation's herd yield cost.

When builders attach an NPC template to a herd definition, `field herd draw` can materialise live NPC livestock and decrement the abstract count. Drawn livestock recognise the drawing character as an ally. `field herd absorb` requires a non-player animal matching that configured template and the animal's own ally permission for the actor (administrators bypass the ally requirement). Animals with riders, a riding mount, or an active drag relationship cannot be absorbed. Validation precedes silent removal and the abstract count increment. Template-less definitions cannot absorb arbitrary live animals. Previously materialised animals require their existing ally configuration or administrator assistance to return to stock.

Herders can also drive abstract herds between adjacent agriculture fields with `field herd drive`. The destination must already have an agriculture field, must support pasture use, and must currently be fallow or pasture. Owned destination fields require the actor to be authorised for the property; unowned fields can receive herds, which supports wild pasture or semi-nomadic pastoral use cases.

## Woodland State
Woodland fields hold one `AgricultureFieldWoodland` row:

- woodland definition
- growth days
- health
- yield potential
- planted MUD datetime text

The same field model supports coppice, pollards, timber stands, and clearing. Orchards and vineyards are represented by the `Orchard` field use instead of woodland because they behave like perennial crop systems with harvest windows.

Woodland definitions can include commodity outputs such as poles, rods, timber, fruitwood, bamboo, firewood, galls, dye insects, lichens, and lac stock. Woodland operations can define a yield multiplier and a yield cost. When such an operation completes, the field releases commodities scaled by woodland health, current yield potential, and the operation multiplier, then consumes the configured amount of woodland yield.

## Apiary State
Apiaries are field adjuncts rather than a primary `AgricultureFieldUse`. A field can remain fallow, crop, orchard, pasture, or woodland while also carrying hive state:

- hive count
- colony health
- stores
- yield potential
- pollination radius
- pollination strength

A happy apiary requires colony health of at least 50, stores of at least 25, field condition of at least 40, pests no higher than 70, and an acceptable field temperature. Happy apiaries supply pollination support out to their configured radius, defaulting to two cell hops in seeded operations.

Install, tend, harvest, and remove apiary operations use `AllowedUses` so they can run across suitable primary uses without changing the field's current use. Harvesting can release raw honeycomb, pressed honey, and rendered beeswax commodity piles, scaled by colony state and the operation's harvest settings.

## Operations and Projects
Agriculture operations are definition rows backed by normal project templates. Starting an operation creates an `ActiveLocalProject` and writes an `AgricultureProjectContext` row with:

- active project id
- field id
- operation id
- target type and target id/text
- initiating actor id

`AgricultureOperationAction` is the completion action for those projects. On phase completion it reloads the context, revalidates the field and operation, applies score and state changes, emits local feedback, runs any completion FutureProg, and removes the ordinary field context. Plot projects mark the operation settled and retain the requirements until project deletion. This lets a subsequent completion step resume with the same targets without repeating an already settled harvest.

Start the work with the field command or `StartFieldProject`. Both require the initiator to be in the field's room and check field access, operation eligibility and the project template's initiation policy. They save the operation context and active project together in one database transaction. The normal project catalogue directs players to `field start` for templates with an agriculture completion action, including actions in later phases.

Property authorisation is checked at initiation. Completion rechecks field and target eligibility with the actor-access check disabled. If the field has changed and the operation fails, the action reports the reason and clears the context. The ordinary project lifecycle then advances.

During each project tick, agriculture projects record a Farming-weighted labour summary into the context XML. The summary stores total contributing hours, weighted worker skill, supervision hours, and weighted supervisor skill. Completion converts that summary into a capped work outcome:

- beneficial score deltas are strengthened or weakened
- harmful score deltas are dampened or amplified
- sowing and orchard planting adjust initial crop health and yield potential
- crop, orchard, and woodland outputs adjust commodity weight
- seed-tagged outputs receive their own seed recovery multiplier
- released commodities receive an output quality based on the Farming outcome
- apiary operations can install hives, improve or weaken colony state, harvest commodity outputs, or remove hive state
- herd product operations can release configured secondary herd commodities and consume herd yield potential

This means hired labour still supplies scale, but skilled farmers and supervisors influence the result that comes out of the project.

The completion FutureProg receives the field and the best available character context, but the initiating character is not a delivery target. If the prog returns an item or collection of items, those products are inserted into the field's cell at ground level when the operation completes.

This keeps project labour/material requirements generic while preserving dynamic agriculture state outside the project template.

Crafts can also depend on agriculture state through the `field` / `AgricultureField` craft input. It resolves the current cell's agriculture field, can require a particular field use, crop, orchard, woodland, minimum field condition, minimum crop or woodland health, and minimum crop or woodland yield, and can consume a configured amount of crop or woodland yield during reservation. Use this for forestry, orchard, or gathering crafts that should operate on a live field rather than consuming a pre-existing commodity pile. Herd secondary products are currently exposed through field operations that create commodity piles, after which ordinary craft inputs consume those piles.

## Small plots and enclosures

A field profile can carry a `Plot` element. Omitting it keeps the original field rules. Each plot uses the existing field, room, crop, operation and project records. The room still supports one field and its current use.

- `cropScale` scales the mass of all crop and orchard outputs, including seed recovery and byproducts. Growth time, climate stress, pollination and stage transitions still come from the crop. A local `Planting` entry replaces that crop's sowing windows with a list of season IDs at this site. Other sites keep their original calendars.
- With a crop scale below one, sowing and orchard planting require a single valid seed specification on the target and one matching mandatory commodity-tag requirement on the project. The required quantity is the scaled stock mass rounded up to at least one gram. Stock material, pile tag, quality and characteristic restrictions are checked. Surface water contributes no planting mass. Consumption and progress share a transaction, including unpaid partial deliveries.
- `labourScale` multiplies the required labour for each phase. Actual time, skill rolls, pay rates and the requirements of unrelated projects stay independent. `PlotWork` in the saved agriculture project context holds the labour factor and any seed requirement. The project list counts mandatory work for plot estimates.
- `dryLoss` sets the moisture lost per dry tick before drainage. `wateringLimit` limits positive moisture changes made by operations. Wetter soil stays wet and natural precipitation remains independent.
- A plot may allow specific operations, crops or one herd at a fixed capacity. A `plotOnly` operation requires explicit inclusion. A pen holds individual primary NPC identities in its herd XML. These animals skip ordinary NPC startup and return through draw. Moving them between compatible pens preserves their identities. Open pasture uses abstract counts, so animals must be drawn and led across that boundary. Uncollected yield stays with the pen and new animals dilute the store.
- The optional `ReservedPlantingStockTag` static setting names a tag by ID. With a positive ID, generic commodity craft inputs and project deliveries exclude matching planting stock and its child tags. Explicit tag requests still work. Zero keeps ordinary matching.

## Permission Model
When a field's cell belongs to a property, field work is allowed for administrators, authorised owners, and authorised leaseholders. Fields outside property are open to ordinary field commands unless the operation or project template applies its own gates.

On plots an active lease gives operational control to the tenant. A configured job also allows current employees to work if the listing's employer holds the lease or has a positive ownership share on an unleased property. A missing title on a job-bound site closes access. This delegation covers field operations, joining and supply. It grants no keys, management rights or livestock custody. Produce from an employee's project belongs to the employer. The project checks its initiator and contributors again before work, payment and completion. Losing authority suspends work and leaves cancellation available.

## FutureProg Surface
Agriculture registers the `field` FutureProg variable type and exposes `location.field`. Built-in helpers include:

- `FieldAt`
- `CreateField`
- `DeleteField`
- `StartFieldProject`
- `FieldScore`
- `SetFieldScore`
- `AdjustFieldScore`
- `DrawFieldHerd`
- `AbsorbNpcIntoFieldHerd`

These are intended for land expansion, scripted estates, controlled wilderness development, seasonal events, and builder automation.

Field dot properties include crop, woodland, and apiary state such as health, yield, growth days, crop stage, harvest readiness, hive count, apiary happiness, apiary stores, and pollination strength.

## Environmental resource inputs

Environmental magic profiles can read field presence, crop and woodland presence, crop and woodland health and yield potential, pasture biomass, and field condition. Native scores retain their 0-100 units; each environmental binding supplies its own explicit scale. Field absence is distinct from a present field whose score is zero. These reads do not consume agricultural yields or advance the daily tick.

The environmental coordinator maintains the field-by-cell lookup through world field creation, replacement, deletion and load. Changes to pasture or condition notify it directly. Daily ticks and field operations compare their native environmental values before and after the operation and send one coalesced invalidation when those values change. Crop and woodland yield consumption also invalidates the owning cell. An unchanged value or an unrelated field score does not invalidate native environmental inputs. Field profile default-score edits request bounded source-definition reconciliation; arbitrary policy-prog dependencies still require the explicit dirty helper or periodic reconciliation.

Forage-backed environmental inputs use `IRoom.TryPeekForagableYield`, which projects the effective profile without synchronising stored pools, subscribing a yield heartbeat, or enqueueing a save. A newly introduced yield key projects its profile maximum; an existing depleted key retains its stored amount, clamped to the current maximum. A missing configured key is an input error. After approval replaces a profile revision, cell, zone and terrain bindings resolve the current revision; pure previews project its values while leaving the stored pools untouched. Owning forage load/configuration/mutation paths perform the ordinary synchronisation and notify the environmental coordinator when the relevant source changes. Changing a terrain or zone forage default requests bounded source-definition reconciliation without scanning its cells in the setter; assigning the same default again does not notify. Environmental reads do not alter forage recovery rates.

## Native organic accounting and ecological production

An environmental profile may explicitly authorise the current crop/orchard, woodland or pasture native stock for a later Land gathering method. Authorisation remains on the environmental definition; source-unit accounting lives in the field's existing versioned definition XML and is saved with the corresponding integer native stock.

Crop and orchard share one generation because both use the same native crop row. Crop, woodland and pasture each retain a monotonic generation counter, a prepaid decimal source fraction, and their applicable positive-production progress remainders. A legacy live source receives a stable initial generation. Annual harvest/removal/death/replacement clears predecessor credit and progress but retains the counter so a successor cannot reuse its identity. A retained orchard harvest keeps its generation. Leaving and later re-establishing pasture creates a new pasture generation. Field deletion/recreation changes the owner ID; cell scars are unaffected.

Fractional conversion of an integer source conservatively prepays whole native units. Given integer stock `Q`, saved credit `C` and logical debit `d`, the field calculates `max(0, ceiling(d-C))`, requires that many whole units, subtracts them through the same native mutation path ordinary consumers observe, and saves `C + wholeDebit - d`. Ordinary crafts, harvest and grazing see only `Q`; all later callers share `C`.

Each positive crop-health, crop-yield, woodland-health, woodland-yield or pasture-biomass contribution is multiplied once by its current configured ecological factor. Whole points are realized and a separate decimal production remainder is retained. Same-operation losses create headroom for the positive contribution before the final native clamp: a full retained orchard with a +5 work bonus and a -20 harvest cost closes at 85. Crop tick negative nutrient/pollination contributions follow the same final native clamp. Negative stress, grazing, nutrient use, harvest costs, output weights and maturity/overripe calendars remain unchanged. Remainders are discarded when no same-operation contribution can fit at a full limit, on an invalid factor, absent/dead source or lifecycle replacement, and do not accrue during downtime.

Sowing, orchard planting, woodland establishment and pasture establishment apply their matching initial factor to productive values assigned by the operation. A new fallow field records its staged pasture default as pending in the field definition XML. Its first productive pasture entry assesses the staged default plus positive establishment allocation once, including herd-entry and drive transitions. The marker and result save with the native stock; a later re-entry does not refill or reassess retained biomass. Legacy definitions without the marker preserve existing stock as already assessed. Later environmental scar repair changes subsequent factors only; it does not restore current field stock, resurrect a failed crop, or recreate commodities. See [Native Organic Yields and Ecological Penalties](../Magic/Native_Organic_Yields_and_Ecological_Penalties.md) for the exact public owner/service contracts and Task 3B save boundary.

Destructive Land gathering can charge a configured crop or woodland health price after its native source debits. The field checks the living lifecycle and current health, applies at most the quoted integer loss, and clears the vegetation and its prepaid fraction if health reaches zero. The gathering parent saves the field before any body price or personal credit; a failed save restores dirty state for a later ordinary save and quarantines the parent receipt. This health loss is separate from the yield-unit debit and cannot resurrect or transfer an old prepaid fraction. See [Magic Gathering](../Magic/Magic_Gathering.md) for method authoring, receipt stages and player use.


## Influence work checks

Field starts check the actual operation type and field room. Active agriculture projects recheck the stored operation and field before work, payment and completion. A failed ground check preserves the context and work for a later attempt. The field also checks eligibility immediately before applying an operation. Ordinary daily growth remains governed by the agriculture model.
