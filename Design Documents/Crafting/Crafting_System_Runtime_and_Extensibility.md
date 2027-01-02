# FutureMUD Crafting System: Runtime and Extensibility

## Observer-dependent inputs

[Recognition rules](../Drugs/Ingredient_Recognition_Proposal.md) can change the set of tags a maker accepts. Use `IsInputForActor` for player lookups and the actor-aware reservation path for tagged liquids. Scouting and reservation must agree on eligible instances and volume. Retain `IsInput` for physical queries. Never rewrite stored tags, change a recipe gate or infer product identity from a description.

## Scope
This document explains the verified current implementation of the FutureMUD crafting subsystem.

It focuses on the code centred on `MudSharp.Work.Crafts`, but it also includes the adjacent contracts, persistence, commands, item integrations, and AI hooks required to understand how crafts actually work in the live engine.

This document is intentionally current-state focused. Where it gives extension guidance rather than describing existing runtime behaviour, that guidance is explicitly called out as inferred from the present implementation style.

## Layered Shape
Crafting is not implemented as a single isolated module. It is a distributed subsystem with one dominant runtime namespace and a supporting ring of contracts, persistence, commands, item integrations, and seeded content.

| Layer | Current responsibility | Typical locations |
| --- | --- | --- |
| Contracts | Public craft, input, tool, product, phase, and active-state interfaces | `FutureMUDLibrary/Work/Crafts`, `FutureMUDLibrary/GameItems/Interfaces`, `FutureMUDLibrary/Effects/Interfaces` |
| Runtime | Concrete craft execution, editing, phase orchestration, subtype implementations, active craft item behaviour | `MudSharpCore/Work/Crafts`, `MudSharpCore/GameItems/Components`, `MudSharpCore/Effects/Concrete` |
| Persistence | Revisioned craft tables and child records for phases, inputs, products, and tools | `MudsharpDatabaseLibrary/Models/Craft.cs`, `CraftPhase.cs`, `CraftInput.cs`, `CraftTool.cs`, `CraftProduct.cs` |
| Boot and loading | Craft loading and registration timing within world startup | `MudSharpCore/Framework/FuturemudLoaders.cs` |
| Commands and review | Player use, builder editing, listing, filtering, cloning, and review | `MudSharpCore/Commands/Modules/CraftModule.cs`, `MudSharpCore/Commands/Helpers/EditableRevisableItemHelper.cs` |
| Seeder and stock examples | Seeded FutureProgs and stock craft content | `ItemSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.cs` |
| Cross-system integration | Item skins, tool items, tags, liquids, NPC templates, AI, inventory plans, economy search | multiple runtime locations described below |

## Main Public Contracts

The optional [Analyse capability](./Analyse_Capability.md) provides a read-only reverse recipe view. It uses a binary static eligibility check, current recipe visibility/use restrictions and explicit product matchers. It never starts a craft or establishes an item's manufacture history.
The crafting subsystem is anchored around the following public interfaces:

- `ICraft`
- `ICraftPhase`
- `ICraftInput`
- `ICraftTool`
- `ICraftProduct`
- `IVariableInput`
- `IActiveCraftEffect`
- `IActiveCraftGameItemComponent`

Important contract consequences:

- `ICraft` is the top-level revisable definition and exposes the player-facing lifecycle methods such as `CanDoCraft`, `BeginCraft`, `PauseCraft`, `CanResumeCraft`, `ResumeCraft`, `HandleCraftPhase`, `DisplayCraft`, and `CalculateCraftIsValid`.
- `ICraftInput`, `ICraftTool`, and `ICraftProduct` are polymorphic extension seams. Most builder-visible craft variety comes from subtype instances rather than from branching inside `Craft` itself.
- `IVariableInput` is the bridge for inputs that can supply characteristic values to variable-aware products, including commodity inputs configured with a characteristic definition requirement.
- `IActiveCraftGameItemComponent` is the persisted runtime state holder for a live craft in progress.

## Named craft arguments

Crafts, inputs and products can opt in to named arguments through `ICraftArgumentConsumer`.
Each declaration has a stable key, a command keyword, a registered resolver, a required flag and help text.
Identical declarations share one value. Conflicting keys or keywords make the craft unavailable until a builder corrects it.
Resolvers return stable values rather than names that could later resolve to another object.
Consumers may validate and attach frozen XML data during preparation. Preview runs the same validation without changing the world.

For example, `craft preview "market report" for "Upper Hillford"` checks the report's requirements.
`craft begin "market report" for Hillford` prepares the selected survey and starts the craft.
The parser preserves complete craft-name matches and quoted argument values.
Existing crafts need no arguments. The established grave-target syntax remains available.
Automated callers without required arguments cannot start the craft.

The active workpiece stores the resolved values and prepared data. Resuming validates the saved bindings against the recipe.
Consumers can require the original author, as market reports do.
Input implementations can use the bound values when scouting and reserving inputs.
Products can read the bindings from the active workpiece. A completed report receives its original survey only after the last phase elapses.
The `BlankPaper` input accepts one unwritten, untitled paper sheet and uses ordinary craft consumption.
The `WritingTool` requires a primed, paper-compatible implement and charges its configured writing uses per phase.
The report's readable component grants knowledge only after the associated writing is successfully read.

## Boot and Load Order
Crafts are loaded as part of the normal game boot sequence.

Verified current load order details:

- `LoadCrafts()` runs after FutureProgs are loaded, so craft progs can be resolved during craft construction.
- `LoadCrafts()` runs before world items are loaded, which matters because active craft item components refer back to craft definitions by id and revision.
- the craft loader reads `Models.Craft` rows, orders them as needed, and materialises live `MudSharp.Work.Crafts.Craft` instances into `Gameworld.Crafts`

This ordering is important because crafts depend on several already-loaded domains:

- FutureProgs for availability and callback hooks
- traits for outcome checks
- tags, materials, liquids, item prototypes, skins, and NPC templates for subtype definitions

## Persistence Model
The persistence model is fully revision-aware.

### Top-level craft row
Each craft revision is stored in `MudsharpDatabaseLibrary/Models/Craft.cs` with fields for:

- id and revision number
- editable item linkage
- name, blurb, category, action description, and active craft item short description
- quality weighting fields
- free check count
- check trait and difficulty
- fail threshold and fail phase
- quality formula text
- practical versus theoretical flag
- appear/can-use/why-cannot-use/start/complete/cancel prog ids
- interruptable flag

### Child records
Each craft revision owns child rows for:

- `CraftPhase`
- `CraftInput`
- `CraftTool`
- `CraftProduct`

Important child-record details:

- phases are regular structured rows
- inputs, tools, and products persist subtype-specific settings in XML `Definition` blobs
- products also persist `IsFailProduct`
- products optionally persist `MaterialDefiningInputIndex`
- inputs, tools, success products and failure products are each ordered by `OriginalAdditionTime`, then by child ID for rows written in the same second. Loading, cloning and the Item Seeder use this order so numbered phase references stay attached to the same ingredients, tools and outcomes.

### Revision cloning behaviour
The craft clone and create-new-revision paths do more than duplicate top-level data:

- phases are copied as full phase records
- inputs and tools are cloned first so the new child ids exist
- products are then cloned, with input and tool id remapping available where needed
- subtype implementations that store child ids in their XML definitions can override revision-save behaviour to rewrite those ids safely

This remapping step is important for products such as:

- `UnusedInputProduct`
- `ScrapInputProduct`
- `DNATestProduct`
- any future subtype that stores input or tool ids inside its persisted definition

## Runtime Registration and Type Discovery
Craft subtypes are loaded through three reflection-backed factories:

- `CraftInputFactory`
- `CraftToolFactory`
- `CraftProductFactory`

Verified current pattern:

- each factory scans the executing assembly for types implementing the relevant interface
- each discovered type may expose a public static registration method with a fixed name:
  - `RegisterCraftInput`
  - `RegisterCraftTool`
  - `RegisterCraftProduct`
- that method registers:
  - a database type name used when loading persisted rows
  - a builder alias used by in-game craft authoring commands

This means subtype registration is data-driven once the concrete class is compiled into `MudSharpCore`; there is no central switch statement in `Craft` itself.

## Runtime Lifecycle
The main craft lifecycle is distributed across `Craft`, `ActiveCraftGameItemComponent`, and `ActiveCraftEffect`.

### 1. Listing and visibility
`ICraft.AppearInCraftsList(actor)` returns true only when all of the following hold:

- the craft is the current approved revision
- the craft is valid
- the appear prog returns true for the actor, unless the actor is an administrator

This is why a craft can exist in the database yet still be invisible to normal players.

### 2. Feasibility check
`ICraft.CanDoCraft(character, component, allowStartOnly, ignoreToolAndMaterialFailure)` checks:

- character state, combat, and movement blockers
- `CanUseProg`, if one is configured
- tool feasibility through inventory plans
- input feasibility through scouting and clash resolution

Important behaviour:

- interruptable crafts can be allowed to start or resume when only the immediate next phase is currently feasible
- failures distinguish between missing tools, missing wielders/hands, and missing materials

`BeginCraft` and `ResumeCraft` revalidate feasibility immediately before creating/resuming the effect. Each phase still validates its inventory plan, so changed limb function affects configured held/wielded tools. There is deliberately no universal hand requirement: tool-free crafts, room tools and prog-driven crafts can represent non-manual work. Tool requirements and `CanUseProg` supply those restrictions. See [Physical Manipulation Audit](../Items/Physical_Manipulation_Audit.md).

### 3. Starting a craft
`BeginCraft` performs the following actions:

1. create a system-generated active craft item via `ActiveCraftGameItemComponentProto.LoadActiveCraft`
2. place it in the current cell and room layer
3. create an `ActiveCraftEffect` on the character
4. subscribe the effect to character and item interruption events
5. schedule the first effect expiry after 5 seconds
6. echo the beginning of the craft
7. execute `OnUseProgStart`, if configured

### 4. Active craft item state
`ActiveCraftGameItemComponent` stores the live craft state:

- `Craft`
- `Phase`
- `HasFailed`
- `CheckOutcome`
- `QualityCheckOutcome`
- `ConsumedInputs`
- `ProducedProducts`
- `UsedToolQualities`

It also serializes:

- craft id and revision
- current phase
- check outcome
- reserved input data

Reserved input reload accepts both the standard `Data` payload and the legacy `Input` payload previously emitted by liquid-use inputs. New liquid saves use the standard `Data` payload. Each saved payload is loaded once so an interrupted craft retains its consumed-liquid reservation across persistence. Reloaded liquid data also reconstructs its temporary perceivable so resume-time clash solving can safely exclude already consumed inputs. Active-craft copies reuse those exact payloads and reconstructed perceivables.

The component decorates the in-progress item's short and full description so the progress item visibly represents the craft.

### 5. Phase execution
Each effect expiry calls `DoNextPhase`, which in turn calls `Craft.HandleCraftPhase`.

`HandleCraftPhase` currently does the following:

1. scout tools and inputs for the requested phase
2. pause or cancel if required tools or materials are no longer available
3. enforce per-phase stamina cost
4. raise character exertion to the phase minimum
5. execute the phase inventory plan
6. apply tool duration usage and phase time multipliers
7. reserve and store newly consumed inputs if their consumption phase has been reached
8. perform the craft outcome check at the configured fail phase
9. calculate the reference quality from check, tool, and input quality sources
10. produce newly available normal or fail products
11. emit the phase or fail echo
12. set the next reschedule duration to the computed phase length

### 6. Success and failure branching
Failure is not a separate mini-craft. The existing craft continues after `HasFailed` is set.

Once the craft has failed:

- fail echoes are used instead of normal echoes
- fail products are produced according to their resolved production phases
- normal products stop being produced unless they were already produced before failure

### 7. Pause, cancel, and resume
`PauseCraft` is called when the active effect is cancelled by interruption.

Current verified behaviour:

- if the craft is not interruptable, pausing immediately becomes cancellation
- cancellation releases products, executes `OnUseProgCancel`, and deletes the active craft item
- interruptable crafts keep the active craft item so they can be resumed later
- the progress item saves the failure branch alongside the check outcome. Older saves recover that branch from the recorded roll and the original recipe revision's failure threshold

`CanResumeCraft` and `ResumeCraft` then:

- re-check whether upcoming phases are currently feasible
- recreate and subscribe an `ActiveCraftEffect`
- schedule the effect again after 5 seconds

### 8. Completion and cleanup
When the last phase completes:

- stored products are released into the room
- on successful final completion a reserved repair target gains its configured condition (capped at 100%) before it is returned. Failed completion and cancellation return the target at its existing condition
- any releasable input-side items are also released
- `OnUseProgComplete` is executed
- the active craft item is deleted

### Employment craft results

An employment task subscribes to the active effect for its own run. At completion the native component releases item products as separate stacks and reports their identities to the step. That report includes failed products such as scrap and recovered material. Tools and inputs returned by the craft retain their ordinary handling. The worker checks the full batch before collecting it, and a failed craft stops with its recorded salvage for review.

A pause or cancellation produces no completion report. An untracked player craft retains normal stack merging. See [employment recovery](../Economy/Employment_Restart_and_Recovery.md#shop-production-and-purchasing) for the restart rules.

## Skill and Quality Model
Crafting has two separate but related check concepts.

### Outcome check
The outcome check happens at `FailPhase`.

It uses:

- `CheckTrait`
- `CheckDifficulty`
- `IsPracticalCheck`
- `FailThreshold`

If the rolled outcome is at or below the fail threshold, the craft enters the failure branch.

The stock skill seeders set the target expression for `CraftOutcomeCheck` to `1.5 * variable`, where `variable` is the effective value of the recipe's check trait. This expression is world data. Changing it also affects custom crafts that use the check. Updating a recipe or installing a new server binary alone leaves the world's expression in place.

With the standard Skill Check template, add the difficulty modifier after evaluating the expression. Divide by 100 and clamp to the range 0–1 to get the single-roll chance `p`. The template grades a run of like results on up to three rolls. A `MinorFail` threshold spoils a batch on the first miss. A `Fail` threshold needs two consecutive misses at the start of the check, so the batch succeeds with probability `1 - (1 - p)²`. A `MajorFail` threshold requires three. Missing-trait failures and situational bonuses or penalties can change these results.

At skill 60 with no other modifiers, the target is 90 on Normal and 80 on Hard. With `Fail` these yield 99% and 96% success respectively. The threshold controls spoilage. The recipe's difficulty also applies to the independent quality check and to the improvement rules. See [stock recipe grades](../Seeding/Seeders/ItemSeeder.md#recipe-difficulty-and-training).

### Free skill checks
`FreeSkillChecks` are extra improvement rolls using the same outcome check, trait and difficulty after the main roll. Their results cannot overturn the batch decision.

### Quality check
Reference product quality is determined by combining:

- the result of the craft quality check and `QualityFormula`
- net tool quality weighted by `ToolQualityWeighting`
- net input quality weighted by `InputQualityWeighting`
- the outcome-quality contribution weighted by `CheckQualityWeighting`

Current verified notes:

- the quality formula receives the `outcome` variable, and craft checks may also consult the trait context
- `DisableCraftQualityCalculation` suppresses a new calculated item grade. Preserving a source grade or the original vessel does not depend on this setting.

`CraftToolQuality` samples the actual tool after phase validation and before wear. Each positive-weight requirement contributes once. Within a slot, sum grade times scheduled duration and divide by total duration, truncating to a grade. A repeated phase cannot credit the same slot twice. Zero-duration uses do not add time. Missing or zero-weight groups fall back to Standard. Only positive finite weights count. A zero-weight liquid still has to match and be consumed.

Active work stores the quality outcome, phase, elapsed contributions and the duration still owed for a pending phase. A resumed timed phase must run its saved interval before the next phase advances. Inputs and wear already committed are not charged again. Older saves have no samples, so later uses contribute from the point of resumption. A missing quality outcome follows the existing first-use roll path. `craft discard confirm <workpiece>` abandons the worker's paused personal reservation. Employer work must be resolved through its task.

Some older craft clones stored the literal `ExpressionEngine.Expression` in place of their formula. Loading that value uses the established default, `5 + (outcome/3) + (variable/20)`, where `variable` is the crafter's value for the check trait. Loading leaves the stored revision alone. A normal save writes the effective formula, and a clone or new revision writes it to the new row. Authored formulas carry their original text, including trait bindings, through the same operations.

## Phase Semantics and Echo Tokens
Phases are more than timed messages. The engine parses token references in phase echoes and fail echoes to determine when craft elements come into play.

### Tokens
| Token | Meaning | Current effect |
| --- | --- | --- |
| `$iN` | input reference | first valid success-echo appearance sets the phase when that input is considered consumed |
| `$tN` | tool reference | marks that tool as required in that phase's inventory plan |
| `$pN` | normal product reference | first valid appearance sets the phase when that product becomes produced |
| `$fN` | fail product reference | only valid in fail echoes; first valid appearance sets the fail-product production phase |

### Important defaulting rules
If no token assigns a phase explicitly:

- unreferenced inputs default to consumed phase 1
- unreferenced normal products default to `FailPhase`
- unreferenced fail products default to `FailPhase`
- tools not referenced in any normal echo are treated as required in every normal phase

### Fail-echo rules
Fail echoes have stricter validity requirements:

- they may reference only inputs that were already consumable on the success path
- they may reference only tools that actually exist
- they may reference normal products only if those products are already valid on the normal path
- they may reference fail products with `$fN`
- using `$fN` in a normal echo is invalid

### Duration, exertion, and stamina
Each phase carries:

- `PhaseLengthInSeconds`
- `ExertionLevel`
- `StaminaUsage`

At runtime:

- phase duration starts from the configured phase length
- each participating tool may multiply that duration
- stamina must be available at phase execution time or the craft pauses/cancels
- character exertion is raised to at least the phase exertion level

## Implemented Type Catalogue

### Inputs

The `simple`, `simplematerial`, `tag` and `tagvariable` item inputs filter shop inventory before grouping candidate stacks. Shop retail goods and the contents of stocked containers are excluded. An authorised crafter with `ManageCraftRules` can use shop-owned internal stock in that shop's stockroom. An employee working for a shop also skips another owner's property. The task attaches an item filter to its running craft effect, including when resuming a saved work item. A later phase keeps the original employer's ownership rules during a hold. A cancelled or reassigned run cannot take new grouped item inputs. The native reservation withdraws only the selected units after splitting the stack. Stock removal and the later consumption of the reserved input are separate events. See [shop ingredient supply](../Economy/Employment_System.md#replenish-shop-ingredients).

| Builder alias | Runtime type | Purpose | Key builder options | Important notes |
| --- | --- | --- | --- | --- |
| `simple` | `SimpleItemInput` | Consume an exact item prototype | `item`, `quantity`, `quality`, `emptyliquid`, `wholefood`, `condition` | Valid only after a target item is set. Optional `emptyliquid` requires a liquid-container component with no remaining liquid during scouting and explicit input validation. Saved as `RequireEmptyLiquidContainer`; absent/false preserves legacy selection. |
| `simplematerial` | `SimpleMaterialInput` | Consume items made of a specific solid or a material tag | `material`, `tag`, `quantity`, `quality` | Accepts either an exact material or a material tag |
| `tag` | `TagInput` | Consume items with a specified tag | `tag`, `quantity`, `quality` | Basic tag-driven input |
| `tagvariable` | `TagVariableInput` | Consume tagged items that also supply characteristic definitions | `tag`, `quantity`, `variable`, `quality` | Implements `IVariableInput`; item must expose each declared definition |
| `commodity` | `CommodityInput` | Consume a commodity pile of a specific solid and mass | `material`, `weight`, optional `tag`, `characteristic`, `quality`, `portion` | Characteristic matching defaults to wildcard; `none` rejects characteristic-bearing piles; definition filters allow any value or one exact value |
| `commoditytag` | `CommodityTagInput` | Consume a commodity pile whose material matches a tag | `material`, `weight`, optional `tag`, `characteristic`, `quality` | Uses a material tag instead of one exact solid; characteristic filters work like `commodity` inputs |
| `liquid` | `LiquidUseInput` | Consume a specific liquid amount | `liquid`, `amount`, `quality` | Valid only with a target liquid and positive amount |
| `tagliquid` | `LiquidTagUseInput` | Consume liquid from a tagged source item | `tag`, `amount`, `quality` | Useful for containers or apparatus tagged for the craft |
| `repair` | `ConditionRepairInput` | Target an item to repair by condition percentage | `tag`, optional `proto` restriction, `repair`, `quality` | Holds the original damaged item. Successful completion adds the configured fraction of full condition once |
| `field` | `AgricultureFieldInput` | Require the agriculture field in the crafter's current cell | `use`, `crop`, `woodland`, `condition`, `health`, `yield`, `consume` | Can require crop or woodland state and consume crop or woodland yield during input reservation |

### Tools
All tool types inherit shared builder options from `BaseTool`:

- desired state: `held`, `worn`, `wield`, `room`
- `quality` / `qualityweight`
- `usetool` to toggle duration consumption on `IToolItem`

| Builder alias | Runtime type | Purpose | Type-specific options | Important notes |
| --- | --- | --- | --- | --- |
| `simple` | `SimpleTool` | Require one exact item prototype | `item` | Best when the specific prototype matters |
| `tag` | `TagTool` | Require any tool item matching a tag | `tag`, `return` | Works well with tool families such as hammers, anvils, or sewing needles |

For a duration-consuming tool, the planner uses the phase duration after speed modifiers and the actual usage adjustment. It sums repeated use of the same item across the phases it plans. If the selected tool cannot last, the planner tries a spare. It checks the actual selection again before spending durability. A tag alone does not add wear to an item. The item's tool component supplies the available time.

Employment reservations bind the exact tool ID by phase. Registered equipment is protected against ordinary consumable inputs, including groups containing a registered article. A liquid-use input can draw from an authorised vessel while preserving the vessel. A condition repair can use a registered target by reference. The work item stores the target ID, quality and whether the repair has been applied. It rechecks custody at resumption and release. Removing unfinished work leaves the original tool intact. See [workshop equipment](../Economy/Employment_Workshop_Logistics.md#maintain-reusable-equipment).

### Products
| Builder alias | Runtime type | Purpose | Key builder options | Important notes |
| --- | --- | --- | --- | --- |
| `simple` | `SimpleProduct` | Load one or more ordinary item prototypes | `item`, `skin`, `quantity`, `material`, `preservefood` | Optional craft-aware skin support through `IGameItemSkin.CanUseSkin(..., craft)` |
| `cookedfood` | `CookedFoodProduct` | Load a prepared-food item prototype and initialise its ingredient ledger from consumed inputs | `item`, `skin`, `quantity`, `purify`, `ingredient` | Uses the same `PreparedFood` runtime component as direct-load food; `purify` removes input drugs and transferable food effects; the `cook` command filters to crafts with this product type |
| `progcookedfood` | `ProgCookedFoodProduct` | Let a FutureProg select one prepared-food prototype (or a collection for custom workflows), then initialise its ingredient ledger | `prog`, `purify`, `ingredient` | Uses `ProgProduct`'s item/liquid input dictionaries but creates selected prototypes through `CookedFoodProduct`; catalogue selectors return one shuffled group member per craft |
| `liquid` | `LiquidProduct` | Load one or more liquid-container item prototypes and fill each with a concrete liquid | `item`, `skin`, `quantity`, `liquid`, `volume` | Fails validation if the prototype is not a liquid container, if the liquid is missing, or if the configured volume cannot fit |
| `fillvessel` | `FillVesselProduct` | Fill one existing empty vessel | `item`, `liquid`, `volume` | Reserve a matching simple input in phase one. Supply a single product in the final phase and no failure products. |
| `variable` | `SimpleVariableProduct` | Load items with characteristics inherited from `IVariableInput` sources and/or selected exact values | `item`, `skin`, `quantity`, `variable <definition> <input#>`, `variable <definition> value <value>` | One rule per definition; selected values must belong to it and mapped inputs must supply it |
| `inputvariable` | `InputVariableProduct` | Load items whose variable values depend on which item proto was used for an input | `item`, `skin`, `quantity`, `variable ...` | Supports per-input-index and per-item-to-value mappings |
| `commodity` | `CommodityProduct` | Produce a commodity pile of a material, mass, optional tag, and optional characteristics | `commodity`, `weight`, `tag`, `material`, `characteristic`, `grade`, `yield` | Characteristic outputs can be fixed values or copied from a variable-capable input |
| `money` | `MoneyProduct` | Produce money in a chosen currency | `currency`, `amount` | Valid only with currency plus positive amount |
| `npc` | `NPCProduct` | Spawn one or more NPCs from an approved NPC template | `template`, `quantity`, optional `prog` | Template accepts an id or unique name. Optional on-load prog must be `void(Character)` |
| `prog` | `ProgProduct` | Let a FutureProg decide which item or items are produced | `prog` | Prog must return item or collection of items and accept item/liquid input collections |
| `progvariable` | `ProgVariableProduct` | Load an item and fill characteristics through per-definition progs | `item`, `quantity`, `variable <definition> <prog>` | Uses progs instead of input indexes for characteristic resolution |
| `unusedinput` | `UnusedInputProduct` | Return copies of an unused portion of a consumed item input | `input`, `percentage` | Target input must consume items or item groups |
| `scrap` | `ScrapInputProduct` | Convert part of a consumed item input into commodity scrap | `input`, `percentage`, `tag`, `material` | Target input must consume items; output is commodity-like salvage |
| `dnatest` | `DNATestProduct` | Compare two liquid-consuming inputs and report whether they match | `input1`, `input2` | Both targeted inputs must consume liquids and must be different |
| `bloodtyping` | `BloodTypingProduct` | Analyse one liquid-consuming input against a blood model and report the result | `input`, `bloodmodel` | Requires a configured `IBloodModel` plus a liquid-consuming input |

Commodity input characteristic syntax is:

- `characteristic any`: accept any commodity characteristic state. This is the default for old and newly created inputs.
- `characteristic none`: require an uncharacterised commodity pile.
- `characteristic <definition> any`: require that the commodity has a value for the definition, but accept any value.
- `characteristic <definition> <value>`: require one exact value for the definition.
- `characteristic <definition> remove`: remove that definition filter.

When a commodity input requires a definition with `any` or an exact value, it implements `IVariableInput` for that definition. Commodity products can then use `characteristic <definition> from <input#>` to copy the consumed pile's value, or `characteristic <definition> <value>` to set a fixed output. `characteristic <definition> remove` clears the product rule. Commodity products with no characteristic rules produce uncharacterised commodity piles.

`SimpleVariableProduct` retains the existing zero-based `<Variable inputindex="0">definitionId</Variable>` XML and adds optional `<FixedVariable value="valueId">definitionId</FixedVariable>` siblings for selected values. Existing input-only products need no migration. Mixed rules preserve exact skin selection, quantity and ordinary craft-quality calculation for success and failure products. Duplicate definitions, missing definitions/values and incapable inputs invalidate the product; unresolved consumed values fail before any output is created. Invalid configured references remain invalid across save/reload instead of being silently discarded. Item characteristic-channel and palette compatibility remains a content/preflight obligation, not an implicit consequence of a valid value ID.

### Reservation and yield rules

- `ReservedVessel` owns the actual detached item. The product stores a receipt linking its ID and fill state. Closing, filling or losing the original blocks completion. Only successful completion commits liquid. Failure, cancellation or deleting the work returns the empty vessel. Release hands the original to the site or the employer's collection path. Quantity hooks run after the vessel has been returned. The item retains its owner and grade.
- `SimpleItemInput` can require whole prepared food or a minimum usable condition. Usable condition is the lower of the item's ordinary and damage conditions. A commodity product with `YieldInput` scales its maximum mass using that saved fraction from a single inspected unit. `QualitySource` defaults to `Prototype`. `Craft` opts into the calculated grade, and `Input` copies the one-based `QualityInput` slot. Keep these products in the last phase. The recipe author remains responsible for the combined mass budget across all products.
- A `CommodityInput` with `PortionItem` accepts a matching pile or a clean measured cut from one configured whole-item prepared food. Use an exact material with no required pile tag or characteristic filter. The portion is a detached serving, with its own remaining bites. No tradeable second pile is manufactured. A cut cannot supply an input requiring a whole serving. See [food and cooking](Food_and_Cooking_System.md).
- Reservations for an inspected item or a measured food alternative are tied to the original worker. A refill also binds the work site. `ValidReservedInputs` runs at resume, before the next phase and at release. A reservation that can no longer be completed must not produce a fresh replacement.

## Extension Workflow
The following extension guidance is inferred from the current implementation style and is the safest pattern to follow when adding a new craft subtype.

1. Decide whether a new shared capability is needed.
If the new type needs a reusable public contract, add that interface to `FutureMUDLibrary`. If it is only concrete runtime behaviour, keep the new class in `MudSharpCore`.

2. Place the concrete type in the correct runtime folder.
Use one of:

- `MudSharpCore/Work/Crafts/Inputs`
- `MudSharpCore/Work/Crafts/Tools`
- `MudSharpCore/Work/Crafts/Products`

3. Persist subtype-specific state through XML definitions.
Implement constructor load from `Models.CraftInput`, `Models.CraftTool`, or `Models.CraftProduct` and persist state through `SaveDefinition()`. If the subtype stores input or tool ids, also handle revision remapping.

4. Register both the persisted type name and builder alias.
Expose a public static registration method with the exact expected name and register:

- the persisted database type string
- the builder alias used by `craft set input/tool/product add <type>`

5. Implement builder editing and help.
Every subtype should provide:

- builder help text
- subtype-specific `BuildingCommand(...)`
- `IsValid()` and `WhyNotValid()`
- `HowSeen(...)`

6. Implement search/reference helpers where applicable.
If the subtype refers to item protos, tags, or liquids, implement:

- `RefersToItemProto`
- `RefersToTag`
- `RefersToLiquid`

These power craft searching and filtering outside the craft namespace.

7. Handle runtime data carefully.
Choose the correct runtime data behaviour:

- inputs reserve and possibly own consumed items or liquid mixtures
- products may release items, spawn NPCs, or emit informational results
- variable-aware products may need `IVariableInput` support or FutureProg support

8. Add verification coverage.
Prefer unit coverage for non-trivial runtime behaviour. The current suite already contains craft tool usage tests and DenBuilder AI regression coverage that treats active crafts as real runtime state, not as a purely builder concern.

## Integration Points

### FutureProg integration
Crafts integrate with FutureProg at multiple levels.

Craft-wide progs:

- `AppearInCraftsListProg`: must return boolean and accept one `Character`
- `CanUseProg`: must return boolean and accept one `Character`
- `WhyCannotUseProg`: must return text and accept one `Character`
- `OnUseProgStart`: must accept one `Character`
- `OnUseProgComplete`: must accept one `Character`
- `OnUseProgCancel`: must accept one `Character`

Subtype-specific prog use also exists in products such as:

- `ProgProduct`
- `ProgVariableProduct`
- `NPCProduct`

`ProgVariableProduct` supplies its variable progs with consumed inputs in the craft's configured input order. Single inputs remain single entries, while perceivable groups are expanded to their members. A prog accepting a collection of perceivables receives every individual consumed perceivable; a prog accepting a collection of items receives only consumed game items. Input selection uses a bounded snapshot of the prog's declared parameters, rather than compatibility matching or a singleton assumption, so a later builder edit to the referenced signature cannot cause craft completion to throw or to filter perceivables incorrectly; the product's validity check reports a no-longer-matching signature for correction.

### Item system integration
Crafting leans heavily on the item system.

Verified touchpoints include:

- item prototypes for simple item inputs, tools, and products
- tags for tag-based inputs and tools
- materials and liquids for commodity and liquid subtypes
- `IToolItem` for optional tool-duration usage
- `IGameItemSkin` for craft-aware skin application
- `IVariable` and characteristic definitions for variable-aware products

### Inventory plans and desired item states
Tool handling uses inventory plans, not ad hoc item grabs.

This is why tool definitions include desired states such as:

- held
- worn
- wielded
- in room

The engine checks feasibility against character anatomy and current context before allowing a craft to proceed.

### Character state, stamina, and exertion
Crafts are blocked or interrupted by:

- inability states
- movement
- melee engagement
- blocking effects
- loss of required tools or materials mid-craft
- insufficient stamina for a phase

### Revision and review framework
Crafts are not special-cased outside the normal revisable-content workflow.

They use:

- `EditableRevisableItemHelper.CraftHelper`
- standard edit/show/list/review/submit flows
- unique name enforcement across approved and in-design craft records

### Seeder content
`ItemSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.cs` seeds:

- stock availability and gating progs
- large numbers of example crafts
- common patterns such as room-bound forge tools, material-driven outputs, fail salvage, and multi-phase assembly

These seeded crafts are the best current examples of how the subsystem is expected to be used in real games.

### AI integration
`MudSharpCore/NPC/AI/DenBuilderAI.cs` treats crafts as reusable work definitions.

Verified current behaviour:

- the AI stores one selected `DenCraft`
- it can start or resume that craft
- it deliberately ignores active craft items when looking for den-anchor items

### Economy and search surfaces
Crafts are referenced outside the craft namespace for discovery and debugging.

Examples include:

- `EconomyModule`, which surfaces crafts related to an item
- `CraftModule craft find`, which searches by input, tool, or product relation
- `EditableRevisableItemHelper` custom search filters for tags, liquids, item protos, and category
- `ImplementorModule exportcrafts`, which exports craft metadata and child data for debugging

## Gotchas and Edge Cases
- `AppearInCraftsListProg` is required for craft validity, not merely for optional visibility filtering.
- `FailPhase` must point at a real phase. A craft with no valid fail phase cannot be submitted.
- Invalid echo references make the whole craft invalid. A typo such as `$i9` when only three inputs exist is enough to block submission.
- Fail echoes cannot introduce new unconsumed inputs or undeclared fail products.
- Tools default to every normal phase if they never appear in any normal echo.
- Inputs default to consumed phase 1 if they never appear in any normal echo.
- Normal products and fail products default to `FailPhase` if no earlier token reference sets their phase.
- Interruptable crafts still have to pass per-phase feasibility checks when starting or resuming; interruptability is not a bypass around tool or material scouting.
- Active craft items are system-only. `ActiveCraftGameItemComponentProto` is read-only and prevents manual load.
- Material-defining product inputs only work when the chosen input actually consumes game items or item groups.
- Tool durability or tool-time usage can be applied every phase in which the tool participates.
- Player interruption is event-driven. Movement, death, state change, item removal, and similar events can stop a craft even if no one explicitly typed a cancel command.
- Non-interruptable crafts do not survive interruption as paused craft items; they are cancelled.
- Craft names must remain unique across live and in-design entries, so cloning or renaming into an occupied name fails.
- `craft show` is the authoritative validation view. The error block there is part of the runtime contract builders depend on, not just a cosmetic summary.

## Inferred Guidance
The current system strongly suggests a preferred implementation style for future work:

1. keep craft behaviour polymorphic through subtype classes instead of growing `Craft` with new special-case branches
2. keep shared contracts in `FutureMUDLibrary` and concrete behaviour in `MudSharpCore`
3. preserve in-game authoring by always registering a builder alias and providing builder help
4. design new products and inputs so they participate in existing search, review, and revision flows

That guidance is inferred from the present codebase rather than enforced by one single base class, but it matches how the subsystem already works.


## Influence work checks

Configured craft rules are checked at start, resume and before each phase, including the final release. Maintained presence rules bind the starting room in the workpiece XML. Losing eligibility pauses an interruptible craft with its reservations intact. Existing access progs retain their start and resume behaviour. Maintained rules on noninterruptible crafts are refused.

An [influence-bound](../Features/Influence_Scales_System.md) workpiece preserves its pending products and completion progress if the last check holds release. Restore the original site and qualifications before resuming. Product data must support the corresponding XML reload so a resumed workpiece can release what it already made.

See [Grave work and burial registers](../Crafting/Grave_Work_and_Burial_Registers.md) for fixed grave components, targeted crafts and yard configuration.
