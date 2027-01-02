# FutureMUD Item System Runtime Model

Inventory plans now support a non-consuming `Retained` material state. It uses the consumed-action quantity/tag/grade/custody selectors but reports a distinct action/result state and never splits, deletes or moves its selected item. Casting receipts include retained inputs. Optional/conditional casting policies and builder syntax are documented in [Configurable Casting](../Magic/Configurable_Casting.md#conditional-materials-and-named-summons--8-november-2026). Existing plans default to their previous behaviour.

## Native component discovery and updates

World item registration maintains media-source and possession-effect lookups without changing custody, item identity or component persistence. Prototype updates add/remove source membership with the corresponding component mutation, so deletion callbacks see the current component set. Obsolete component removal iterates a snapshot to avoid invalidating the active enumeration. Copy/morph construction and final item release retain their normal world-registration boundaries; source location and availability are evaluated from current state.

## Spellbook and spell scroll instance state

`ISpellbook` formulae and `ISpellScroll` payloads persist in component-instance XML with explicit schema validation. Book copies receive independent formula collections; normal scroll copies start blank. Scrolls reject stackable/container/book composition, merging and charge-transfer morph paths. A durable charge tombstone prevents a stale component save from reactivating or retranscribing a consumed scroll. Deleting a scroll does not delete its operation audit or numerical context retained by applied effects. Abandoned Reserved writing is cancelled on lazy access, restoring only matching unspent slot state. Matching item reservations clear even if the item loads later; committed or consumed work never refunds automatically. See [Vancian persistence and commitment boundaries](../Magic/Vancian_Magic_Runtime.md).

Firearm simulation copies preserve live ammunition, chamber, fire-mode, safety, and attachment state; explosive impact and trap integration are documented in [Ranged Weapon Balance Pass](../Combat/Ranged_Weapon_Balance_Pass.md).

Internal-magazine firearms restore containment for their saved chambered round, magazine rounds and casing when loading component XML. The existing callback-free load helper reconstructs these child references without a gameplay transfer or dirtying the restored items. Reconstruction checks current custody and the child's original database `ContainerId`, captured before its components load. Stale XML cannot reclaim a round returned to a hand or cell, even when the gun loads first. Missing or conflicting children remain absent. Current legitimate containment in the same gun takes precedence over the original database receipt, provided there is no competing direct body, cell or belt claim.

Internal-magazine Load requires a successful Held inventory-plan result and exact ammunition hand custody before detachment or splitting. Feasibility alone cannot admit a target. A refused acquisition finalises its plan and retains the floor item and persisted cell join; a still-floor target must not pass through Body.Take into containment. See [the native failed-plan receipt](../Magic/Armageddon_FirearmPlanResult_Verification.json). Load then pins pre-detach quantity, title, component/prototype identity, magazine/chamber and receiver facts. Changed capacity or participants refuse. Exact facts are checked after Take/split, output and merge eligibility callbacks; guarded native containment commits the same participant. Detachment runs inside plan finalisation and captured spatial floor completion so a thrown Take callback retains its original exception and recoverable round. Independent placement/refill survives without stale magazine adoption. [Checkpoint18](../Armageddon/Magic/Verification/Load_Output_Checkpoint.md) qualifies whole and split native ammunition in one declared fixture; composite Merge/Delete and Unload result semantics remain separately open.

Unready prepares delivery for the captured round or casing, rechecks authority and exact ownership after output, and clears and saves only that slot at admitted detachment. Prepared completion preserves later callback custody and replacement slots. A loaded round inherits the firearm's inventory and spatial host. This qualification covers the internal-magazine family; other firearm loaders retain their own acceptance gates.

## Ordered NPC custody continuation

Accepted spell-owned NPC orders retain the original principal and grant in an ephemeral execution scope. Prepared get/wield transfers finish only their exact already-detached participant; reentrant operations keep ordinary authority checks. Callback relocation or deletion takes precedence over the prepared destination. Foreign-body ordinary operations use independent scope unless the owning move explicitly identifies them as inflicted children.

`GameItem.Location` can be inherited from an inventory holder or containing item. Native custody validation therefore uses the direct stored location when deciding whether a tentative holder or container assignment is coherent. Get preparation and completion exclude occupied unary hands, while a non-unary inventory slot can accept additional items. Both live Get and inventory reconstruction prefer an eligible non-unary slot before physical hands, preserving hands for wielding; damaged or otherwise ineligible inventory slots retain the ordinary hand fallback. Outfit creation transfers a newly created weapon to its target body before ordinary wield completion; the same custody guard applies as for other wield transfers. Load transfers accept only an exact successfully detached participant and use a null holder for newly split powder, avoiding an untracked body claim. Delayed musket loading and unjamming retain ephemeral original authority and combat binding; they cannot acquire a replacement grant or replay after restart.

The complete supported callback acceptance is still open; see [the working closure checklist](../Armageddon/Magic/Ordered_NPC_Closure_Checklist.md) for actual passed/failed/not-run evidence and remaining families.

Created leaf-item removal also admits exact native passive detection effects on the holder, with their matching native spell parent and no applicability programs. Unsupported effects and custody dependencies retain their removal guards. Consumption records the used remainder before retirement; a held exhausted item cannot credit needs again after save/reload or removal retry. See [the lifecycle contract](../Magic/Spell_Owned_Lifecycle.md).

## Shallow media placement

Opt-in very shallow water and silt distinguish loose bottom items from floating, held, contained and genuinely platform-supported goods. Fully covered loose items are visually occluded only when the medium is opaque; this is independent from ordinary Hide and reach. Existing item buoyancy, container protection and corpse anatomy remain authoritative. Dropping never becomes deliberate burial merely because an item is obscured. See [very shallow water and silt](../World/Very_Shallow_Water_and_Silt.md).

## Physical manipulation and reach

[Playing cards](Playing_Cards_Proposal.md) use an ordinary pack placed in the room, optionally positioned on a table. A seat belongs to one character instance and body. A deal can land face down at an occupied seat with no available grip. Lifting the private hand occupies one working grip with a temporary fan. Laying it down, dropping it or playing the last card releases that grip. The pack and supporting surface stay reserved during play. Walking out folds the seat's remaining cards and leaves the pack behind.

A [defined game](Playing_Cards_Proposal.md#recovery-and-custody) occupies a layout on either the hosting pack or a set of dice. The accepted revision, roster, turn, lender, optional terms and public result travel together in the host component definition. A single edit commits the decision and its consequences before sending output. A dice session has seats and no card groups. The separate wager ledger preserves monetary claims after the host is released.

FoldedPocket is a spell-bound native container. Its frozen instance binding
supplies capacity, maximum size and Bearer/Creator access; prototype container
limits do not replace those values. Stored contents contribute their full native
weight. Nested bags use the outer pocket's admission and access rules at native
transfer boundaries. Copies are empty and unbound; pocket carriers refuse locks
and in-place replacement. `empty` transfers each admitted item separately and
places refused detached goods safely in the current room. `junk` retains the
carrier's custody when conservation is held. See [Folded Pocket lifecycle and
conservation limits](../Magic/Spell_Owned_Lifecycle.md#folded-pocket).

Ordinary manual actions require at least one current `IBody.HoldLocs` part for which `CanUseBodypart` succeeds. Occupied manipulators still count; inventory and weapon plans keep their stricter free-location requirements. Missing parts and restrained limbs fail at the body capability layer, including wield-only locations.

`CanReachItem` follows containment and automation mount hosts, checking planar interaction, closed ancestor containers, inventory-owner proximity/permission, cell/layer or installed-door adjacency, and room guard access. External locks remain reachable on closed doors. `Character.CanManipulateItem` combines reach, manual capability and mounted restrictions. Eating, drinking, swallowing and bodypart-operated devices use reach with their own anatomy rules.

A hospital can preview a surgical inventory plan before escort. Each action gets a private copy for scouting. Its candidates come from the doctor's inventory, the selected treatment room and the items due for delivery. For a prospective pickup, `CanReachItemOnArrival` checks access in the item's source room. Distance to that room can change during travel. The item must still be on the right layer and plane, with access through each container, mount and room guard. The body also checks whether it can retrieve or draw the item. The original action still sees the actor's actual vicinity. Starting treatment and executing each phase use the ordinary live plan, including reach checks. [Hospital inventory and handover](../Builder%20Guides/Hospital_Builder_Guide.md#follow-an-exploration-through-closure)

Weight and currency retrieval validate actual sources before previews, splitting or debiting. Commodity previews are temporary. A persistent copy queues the parent item for initialisation before world registration. This lets an exposure observer request an item ID and flush the queue without inserting a component ahead of its parent. Splits preserve shop display identity for existing stock-loss hooks. `WearExternally`, `CanSheatheExternally` and `SheatheExternally` preserve fit checks for validated dressing of another body and system outfit placement; the recipient need not use its own hands.

Accepting a strip request authorizes the scheduled removal of worn gear only. The removal callback creates item-specific consent just for each removal and clears it even if removal throws. Acceptance does not grant the general dressing/inventory consent effect, so held items, containers and unrelated inventory actions retain their ordinary permission checks during the stripping delay. Existing explicit dressing consent and trusted/helpless character rules still apply independently.

See [Physical Manipulation Audit](Physical_Manipulation_Audit.md) for all changed functions, exceptions and verification.

## Scope
This document explains how the item system is structured in code and at runtime:

- live items versus revisioned definitions
- item composition through components
- persistence and load flows
- revision updates
- morph and destruction behaviour

## Timed effects on item morph

Timed description addenda transferred by the native item morph path retain their absolute UTC expiry deadline. Adding the transferred effect with its remaining duration replaces any schedule created by `InitialEffect`, so one effect has one queued expiry callback. Overdue cold storage retires silently; live expiry announces once. See [the description-addendum contract](../Magic/Magic_Gathering.md).

## Removing externally equipped clothing

An outfit can place a garment directly on a body without first putting it in a hand. A loaded inventory can also have a holder link for the same garment. In either case, when the wearer removes it into a free hand, the body checks the exact worn item and establishes the holder link before clearing the wearer. The ordinary hand placement still checks custody after removal callbacks. A callback that moves or destroys the item takes precedence. External stripping and removals that deliberately skip hand placement keep their existing behaviour.

## Wearable numeric persistence

Wear eligibility rejects a profile when its required bodyparts or bodypart shapes cannot be mapped to the wearer. A null profile mapping is an ordinary fit failure; automatic selection may continue to another compatible profile.

Specific-profile failure messages and wearable components also reject missing mappings. Bulky clothing checks use the same directional `CountsAs` matching as the body's worn-item lookup, examining each matched wear-location record's mandatory flag without requiring an exact bodypart identity.

Wearable component XML uses culture-independent numbers for `LayerWeightConsumption`, `SeeThroughDamageRatio` and the `Waterproof` damage-ratio attribute, matching `XElement`/`XAttribute` serialization. Loading on a comma-decimal host must neither reject `0.25` nor reinterpret it as `25`. Legacy definitions without these values retain layer weight 1.0 and damage ratios 0.5. Profiles, default profile, bulky/visibility flags and waterproof state survive the same round trip; no schema or builder-command change is required.

## Primary Abstractions

## Media recording persistence

Media endpoints use stable item/component/endpoint addresses so live bindings survive reference reconstruction and can be safely compared for routing loops. Recordings are not stored in game-item XML: immutable metadata, Brotli packet chunks, deduplicated canonical scene blobs, frame ranges, and named component-owned references live in dedicated media tables. Components persist only runtime settings and stable bindings; deleting a final media reference transactionally reclaims its recording and unreferenced snapshots. See [Computer and Electronics A/V Framework](../Technology/Media_System_Runtime_and_Workflows.md).

### `IGameItem`
`IGameItem` is the live object that exists in the world. It extends perceiver and body-adjacent interfaces, so items are not just data records; they are active world objects with descriptions, location, health, events, and effects.

Important responsibilities include:
- holding runtime component instances through `Components`
- exposing convenience queries like `IsItemType<T>()`, `GetItemType<T>()`, and `GetItemTypes<T>()`
- tracking containment, inventory ownership, and true locations
- handling save/load, deletion, quitting, login, morphing, and update checks
- aggregating behaviour from components rather than owning all behaviour directly

In practice, `GameItem` is the orchestration layer. Components provide most specialised behaviour, while `GameItem` coordinates persistence, description composition, movement, inventory state, wound handling, and world integration.

The lifecycle guide traces the order of construction, registration, placement, graph finalisation, login, quit and removal for each major entry path. The dated review records where implementations diverge and which failures were reproduced. [Item and component lifecycle](Item_Lifecycle.md) · [Lifecycle review](Item_Lifecycle_Review_20261117.md)

Morph schedules created during item login use the stable item ID in diagnostic labels.
They must not render item descriptions: a cold corpse description can resolve its
original character before boot permits character materialisation. This leaves the
saved morph duration, deadline calculation and periodic save schedule unchanged.

Planar presence is resolved at the item level before component-specific physical interaction. A visible but non-interactable item can still appear in descriptions or be speech/observation targeted where commands allow it, while inventory and manipulation checks can reject it through `CanInteractPlanar`.

### Runtime Event Surface
Items participate in the shared event system through `HandleEvent(...)`, installed hooks, and component-level event forwarding.

Item-facing event surfaces include:
- load and creation activation through `ItemFinishedLoading`
- item manipulation such as being opened, closed, locked, unlocked, wielded, unwielded, worn, or removed from wear
- item health changes through `ItemDamaged` and `ItemDamagedWitness`
- local witness variants that let rooms, characters, room items, and carried external items react through hooks or AI

Inventory transfers can also be dispatched to an explicit witness set. This is used by stealth commands such as `palm` and `steal`: the underlying `Get` and `Put` mutations still raise the normal character/item inventory events, but witness variants are limited to characters who passed the stealth notice checks instead of automatically echoing to every event handler in the cell.

Deletion attempts `OnDeleted` once before releasing item events. Reentrant deletion
returns. An observer exception retains events and latches a refusal so a retry cannot
repeat partial callback side effects. For a removal-authorized spell-owned corpse,
the native lifecycle service checks foreign-custody conservation before and after
observers. A held second check retains the corpse and its minute decay; destructive
flags, component recursion and event/health tick release wait for successful checks.

### RouteCell spatial location

A top-level item in a linear RouteCell has an exact persisted `RoutePositionMetres` in addition to its cell and layer. Its effective location is therefore `(cell, layer, metres-along-cell)`. In an ordinary cell the coordinate remains null and all existing placement behavior is unchanged.

Carried, worn, contained, attached, installed, and hitched items inherit the effective external coordinate of their owner or host. Items placed in a RoomScale compartment remain ordinary top-level items in that compartment's stable hosted cell; spatial queries project the vehicle exterior's current external coordinate through the host without relocating or separately persisting a route coordinate on those interior items. Nested objects must not retain a divergent top-level world coordinate. Dropped items, crafting outputs, corpses, severed parts, thrown items, puddle-like objects, and summoned items inherit the actor/source coordinate unless the creating operation explicitly supplies a coordinate or RouteCell landmark. Local-project products inherit the project's persisted layer and site coordinate, even when its owner and workers are no longer standing there at completion time.

RouteCell stacking and manipulation use `IRouteSpatialService`; compatible stacks separated by more than manipulation range do not merge merely because they share a cell and layer. See [RouteCell Spatial System](../World/Route_Cell_System.md).

When adding a new item event, keep the `EventInfoAttribute` metadata in `FutureMUDLibrary/Events/EventTypeEnum.cs` aligned with the actual dispatch arguments. The event metadata is the builder-facing contract used by `show event`, hook validation, and FutureProg compatibility checks.

### `IGameItemProto`
`IGameItemProto` is the revisioned prototype for creating items.

It owns the reusable definition of:
- name and descriptive text
- optional builder-facing unique lookup name and builder comment
- base quality, weight, material, and size
- health strategy
- default registers
- attached component prototypes
- item group
- morph and destroyed-item setup
- on-load progs
- skin permissions and visibility flags
- default `PlanarData` for corporeality and metaphysical visibility

Prototype methods like `CreateNew(...)` instantiate a `GameItem`, create one runtime component per attached component prototype, apply variable initialisation, and execute on-load progs.

For [hospital-supplied implants](../Builder%20Guides/Hospital_Builder_Guide.md#plan-several-implant-procedures-in-one-visit), the doctor takes the new item in hand and completes `ItemFinishedLoading` and `Login()` before the operation. This activates the producer and supply components during the same visit. The installed device can draw power when connected. Implant containers, including refrigerated and liquid containers, register and release power on login and quit alongside their contents. Extraction releases power assignments and neural connections involving that device. The hospital uses normal item pickup to clear the previous room before packing an extracted device with the patient's clothing. A packed item inherits the bundle's location immediately. If a pickup event transfers an item elsewhere, staff leave it there and stop for review.

A [prosthetic fitting](../Builder%20Guides/Hospital_Builder_Guide.md#fit-a-carved-hand) starts with the existing held item. Passing the check transfers that exact component to the patient's `Body.Prosthetics` and sets `InstalledBody`. The saved `Bodies_Prosthetics` link restores the attachment on load alongside the original sever. The item leaves the fitter's held inventory. It can inherit the patient's room without being a loose item in it. A failed or interrupted fit leaves an unattached device in ordinary custody. If a callback has moved the item, its new custodian keeps it.

Liquid density uses kg/m³. `LiquidMixture.TotalWeight` converts its native volume to litres, then to cubic metres, before applying density and converting kilograms to native weight units. With litre/gram base units, one litre of water at 1,000 kg/m³ contributes 1,000 grams; one litre of wine at 990 kg/m³ contributes 990 grams. Liquid containers and other fluid-bearing components consume this shared mass. The total is recomputed from stored constituents, so correcting the conversion needs no persisted-total migration.

The public `GameItem(IGameItemProto, ICharacter, ItemQuality)` constructor retains its
three-argument binary signature and optional loader/quality defaults. It forwards to normal
initialisation. Deferred spell-owned construction uses an internal four-argument overload;
that private creation path does not replace the existing public contract.

`UniqueName` is a nullable, builder-facing identifier for the item template. It exists because the inherited `Name` property is the item noun in most builder workflows. Nonblank unique names are trimmed, must not be entirely numeric, and must be unique case-insensitively among active builder-visible revisions: `Current`, `PendingRevision`, and `UnderDesign`. Historical `Rejected`, `Revised`, and `Obsolete` revisions may duplicate active or historical unique names. Lookup code resolves item prototypes by numeric id first, exact unique name second, and legacy noun/name matching last.

`Name` is the item noun, not a unique builder identifier. Distinct prototype IDs may freely share it. Direct noun edits, cloning, and `item rename <match regex> <replacement text>` allow shared and numeric nouns, requiring only nonblank text. Bulk renames trim results and validate all replacements before mutation. These changes use the existing name persistence path and require no database migration.

Bulk unique-name renames use `item renameunique <match regex> <replacement text>`. The case-sensitive .NET regular expression is matched against each active revision's existing `UniqueName`, never its noun or short description. The engine calculates and normalises every replacement before mutation, validates the complete virtual final state, and then applies the batch through the normal changed-item persistence path. This final-state validation permits swaps and rename chains while rejecting numeric results and case-insensitive collisions across distinct prototype IDs. Multiple active revisions of the same prototype ID may continue to share a unique name. Invalid expressions, regex timeouts, or any validation conflict leave the complete batch unchanged.

`BuilderNotes` is nullable free-form metadata for builders. It is displayed in `item show`, copied through revisions and clones, and searchable through item list filters, but it does not affect live item behaviour.

If `PlanarData` is null or invalid, the item prototype resolves as ordinary Prime Material corporeal matter. Builders can use the item prototype `planar` command to make special items present on another plane, visible-only to another plane, or fully noncorporeal.

### Outfit templates
Outfit-template items may bind an optional logical item-skin id as well as their prototype. The database deliberately stores the skin's logical id without a foreign key because item skins are revisioned by id and revision number; runtime lookup resolves the current skin revision.

`IOutfitTemplate` is a non-revisable admin-authored batch definition that stores item prototype references instead of live item ids. It is global data, not character-owned data. Each `IOutfitTemplateItem` has a stable template key, current item prototype id, optional wear profile, placement rule, optional container key, load arguments, and wear/order position.

### Wildlife shelter anchors
The wildlife catalogue's burrow, den, nest, roost, lair, lodge, and web-nest prototypes are ordinary tagged holdable items created by input-free crafts. Ownership is runtime state, not a database column: `WildlifeShelterClaim` is a saving effect on the live anchor. It records an individual or group claimant and the last confirmed occupancy. A group claim may be shared only by live members of the same group when that profile permits it; unrelated live owners cannot take or share the anchor. If the owner is no longer valid for seven real-world days the effect is reclaimable. AI-created anchors use the normal item morph path to decay after thirty unoccupied real-world days, and activity/occupancy refreshes that timer. If a claimed anchor is deleted or moved away from a valid home, the animal's normal shelter-building lifecycle locates or creates a replacement.

Stock ItemSeeder clothing manifests use the same persistence model and runtime path as admin-authored templates. Their seeder-only ownership marker permits idempotent reconciliation of the name, description, exclusivity, prototype ids, and ordered item list. It does not change materialization behaviour or propagate changes into outfits that were already created.

Stock manifest reconciliation includes item-plus-skin bindings. Stock skins are reconciled before templates; untouched stock can be repaired, while builder-customised skins or templates remain untouched.

At runtime, outfit template materialization preflights the whole template before creating anything. It rejects missing, stale, or manual-load-blocked prototypes; worn entries whose prototypes are not wearable; container entries whose target key is missing, self-referential, non-container, or cyclic. Worn entries without an explicit wear profile use the created item's default profile at load time.

It also rejects missing, non-current, or prototype-mismatched skins. Before any item is created, each selected skin runs its target-dependent CanUseSkin check; successful materialisation passes the selected skin to the normal item factory.

When a template is loaded for a character, every item is created through the normal item prototype factory, added to the gameworld, receives `ItemFinishedLoading`, and logs in. Each created item is immediately inserted into the target cell before any further placement so failed later movement cannot leave an orphan. Container placements are attempted first, then worn, inventory, and room placements, followed by belt attachment and sheath placement. Successful worn, contained, attached, and sheathed placements remove the temporary room anchor before applying the target inventory state; inventory placements use the normal body get flow. Any failed container, wear, attachment, sheath, or inventory movement leaves the item in the target cell. The materializer then creates an ordinary character-owned `Outfit`, copies the template exclusivity and description, adds every created item in template order, attaches it to the target character, and returns it.

Template edits are not propagated to already-created outfits. Once materialized, the result is a normal `IOutfit` containing actual item ids.

### `IGameItemComponent`
`IGameItemComponent` is the runtime slice of behaviour attached to a live item.

A component may:
- implement gameplay interfaces such as `IContainer`, `IOpenable`, `IWearable`, or `IRangedWeapon`
- participate in saving/loading
- decorate descriptions
- block movement or repositioning
- react to morph/destruction
- manage contained, attached, or connected sub-items
- override material, weight contribution, buoyancy, and purge warnings

Runtime item behaviour is usually discovered by interface lookup on components. Code commonly asks questions like:
- does this item have an `IContainer`?
- does this item have an `IProduceLight`?

### Treatment stock

`ITreatment` exposes remaining uses, capacity, whether the stock can be verified and whether a clinician must select the item. Bedside care checks every treatment component on a legacy item. `TreatmentGameItemComponent` saves `UsesRemaining` and, for a linked supply, a copy of its action, drug ID and allocation. Missing or conflicting evidence blocks use. Ordinary unlimited stock uses −1. A linked copy or replacement starts empty. Changing the medication or adding a linked component to an existing item cannot replenish medicine. Refill saves both compatible balances together. See the [bedside supply guide](../Health/Medical_Supplies_and_Medicated_Treatments.md) for treatment receipts and recovery.

### Crew-served ranged platforms and weapon retention

`IRangedWeaponPlatform` is the shared load, ready, aim, fire, and ammunition-containment contract. Handheld launchers continue to implement `IRangedWeapon : IRangedWeaponPlatform, IWieldable`; a crew-served `IArtilleryPiece` implements the platform directly and is found in the local cell rather than a character's hands. Its mutable XML records the loading drill, loaded ammunition or removable chamber, emplacement/readied state, and an optional spatial firing solution. Crew assignments are intentionally transient: they are released when a crew member leaves the cell, becomes unable, logs out, or the piece is limbered.

`IArtilleryAmmunition`, `IArtilleryChamber`, and `IArtilleryMount` keep calibre-profile compatibility, contained ammunition, installation, and movement vetoes local to their live components. `IWeaponCarrierAttachment` similarly persists its attached item and `Detached`, `Carried`, `Wielded`, or `Hanging` state. A retained weapon is contained by the carrier while hanging; it is never silently re-equipped after a drop or disarm.

The artillery loading stage is backed by persisted physical contents: a measured gunpowder commodity charge, tagged wad, typed ammunition or loaded removable chamber, measured primer, and (for shells or carcasses) a tagged fuse. Sponge, rammer, vent tool, and linstock stages execute inventory plans against tagged real tools and restore those tools after use; firing performs a fresh linstock inventory plan so a merely remembered ready flag can never replace the physical ignition tool. `artillery <piece> fire air` deliberately discharges without a target, while a configured indirect path resolves its terminal cell. A partial unload returns every inserted object, but a readied piece must first be stood down. Muskets follow the same rule for loose powder, wad, ball, match cord, and ignition stone; paper cartridges remain physical packaged ammunition. A jammed musket cannot accept another load, and a readied musket must be un-readied before unloading. Legacy stage XML that claims a later stage without the required child objects is normalised back to the last physically supported stage.

Musket loading is one continuous timed action across its remaining stages. Its action effect blocks other general commands and movement until the next stage has completed, preventing a second manual `load` from moving the weapon out from under the active inventory plan. Asking to load an already completed weapon returns an ordinary state message rather than treating the player command as an unreachable engine state.

The timed loading and jam-clearing checks use the ranged type's operating trait. The shooting check uses its firing trait. An arquebus can therefore teach matchlock handling separately from long-gun accuracy. A successful ready fits a physical cord before lighting a matchlock.

If fitting a cord fails after splitting a stack, an unclaimed cord falls at the loader's position. An item already claimed by another action stays with its new owner. A musket resolves one discharge per shot. The first projectile uses the original outcome and later pellets retain their spread penalty.

The powder stage records whether the charge is blank. Resuming an interrupted load honours that choice. The loader retrieves a single bundle with the free hand and detaches the whole bundle before separating the wad and optional ball. This prevents a collapsing pile from putting the ball back in the hand or leaving an empty pile after a blank. Splits clear their inherited room. Reloading a saved weapon restores unclaimed contents and ignition parts through the callback-free ownership helpers.

Black powder contains its own oxidiser, so a closed flint- or wheel-ignited musket charge may discharge in vacuum. Vacuum suppresses firearm sounds. Underwater layers and liquid atmospheres block loading, readying and firing. Matchlocks and linstock-fired artillery require a gaseous atmosphere. Outdoors and in climate-exposed interiors, falling rain, snow or sleet blocks exposed powder and open ignition. The normal rainfall shelter rule protects a character positioned under a sufficiently large object. Sheltered rooms, missing weather, parched, dry and humid air give zero precipitation exposure. Musket fault formulas use this same exposure, retaining the gunpowder intensity scale for falling precipitation. Actual wet powder remains a separate input.
- does this item have an `IImplant`?

### `IGameItemComponentProto`
`IGameItemComponentProto` is the revisioned reusable definition of a component type instance.

It owns:
- builder-editable configuration
- XML persistence for that configuration
- the factory methods that create and load runtime components
- type help and builder help text
- flags such as `WarnBeforePurge` and `PreventManualLoad`

Component protos also advertise their runtime capability contracts through marker interfaces such as `IContainerPrototype`, `IWearablePrototype`, or `ILiquidContainerPrototype`. Item prototypes use these markers to reject duplicate exclusive capabilities when builders attach components or submit an item prototype for review. Aggregate markers remain intentionally stackable; for example, multiple worn trait-change components on the same item all contribute their bonuses or penalties while the item is worn.

Prototype composition is checked in both directions. `IGameItemComponentPrototypeRequirementProvider` declares the inverse relationship: a component can require one or more runtime capabilities from other siblings. Requirements are advisory while a builder is assembling an item, but unresolved requirements make `CanSubmit()` false and therefore block both submission and review approval.

### Explosive trigger composition and persistence

Explosive payload and trigger policy are separate capabilities. `Bomb` supplies `IDetonatable`; `CountdownDetonator`, `ClockDetonator`, `SignalDetonator`, `PinPullDetonator`, `RadioDetonator`, and `ImpactDetonator` only decide when that sibling payload should detonate. Their prototypes use `IGameItemComponentPrototypeRequirementProvider` to prevent approval without an `IDetonatable` sibling.

Countdown and pin-pull components persist an absolute UTC deadline rather than a remaining duration. They subscribe to the second heartbeat only while loaded and active, compare inclusively, and detonate immediately on the next `Login()` when a persisted deadline expired while the item or server was offline. Builder submission and runtime arming both reject durations that cannot be represented as a future UTC `DateTime`. Clock detonators persist a `MudInstant`, subscribe to their authored clock, and likewise use an inclusive `current >= target` comparison so skipped or accelerated clock ticks cannot miss the event. Applying a component revision that changes the calendar or clock safely disarms an already-armed clock trigger because ticks from different clock systems are not interchangeable.

Signal detonators are `IRuntimeConfigurableSignalSinkComponent` implementations. Edge mode establishes the current source state as a baseline when armed, connected, or repowered and fires only on the next inactive-to-active transition. Level mode fires whenever the armed, operational sink observes an active level. Optional power draw is active only while armed, and a signal observed while unpowered is not replayed later as a synthetic edge. Runtime source bindings, endpoint keys, thresholds, above/below mode, and armed state persist in component XML. A runtime binding with a source item id is strict: it never falls through to another nearby item with the same component prototype. Signal detonators re-resolve bindings when their parent or source moves or their physical connection topology changes, and reject events from sources that are no longer locally accessible.

## Composition Model
### Components define capabilities
The item system is intentionally interface-first and component-driven.

A live item becomes "a container" because one of its components implements `IContainer`. It becomes "a wearable" because one of its components implements `IWearable`. It becomes "a radio", "a telephone", "a cell tower", "a corpse", "a battery-powered machine", or "a prosthetic" for the same reason.

New-style food follows the same rule. A live item becomes prepared food because one component implements `IPreparedFood`, which extends `IEdible` with ingredient ledgers, freshness, serving scope, quality-scaled nutrition, and ingested drug doses. The legacy `Food` component remains available for old content, while `PreparedFood` is the current component for direct loadable foods and recipe-initialised foods.

Ranged weapons follow the same component rule. Bows, crossbows, firearms, slings, and blowguns are live item capabilities because their components implement `IRangedWeapon`; their projectiles remain ordinary `Ammunition` components keyed by `RangedWeaponType` and specific ammunition grade. The sling and blowgun components are first-class ranged weapons rather than melee stand-ins: slings use short-ranged sling ammunition, quick ready/load/fire timings, strength-weighted ranged type formulas, and the shared readied-ranged stamina drain while whirled; blowguns use very short-ranged piercing dart ammunition and opt in to `IRangedWeapon.CanFireWhileHidden`.

Projectile damage has one owner: the loaded `Ammunition` component builds damage from its `AmmunitionType` and the firing `RangedWeaponType`. Sling and blowgun components perform weapon state and feasibility work, then pass the shot into that shared ammunition pipeline. They do not expose a parallel component-level damage calculation. This keeps damage, lodging/recovery, cover interaction, and weapon-poison transfer consistent with the other ranged families.

Modern firearms extend this composition through `IFirearmAttachmentHost`. Installed attachments are ordinary contained items keyed to an authored slot, participate in attached-item targeting and spatial resolution, and aggregate passive modifiers into the host's aim, accuracy, damage, range, recoil, stamina, delay, aim loss, and audio values. Multi-projectile ammunition still delegates every pellet or projectile to the shared ammunition resolution pipeline. See [Modern Firearms, Attachments, and Alternate Fire Modes](../Combat/Modern_Firearms_and_Attachments.md).

A bayonet does not mutate or copy weapon-type data into the firearm. The firearm's `IMeleeWeapon` implementation dynamically delegates to an installed bayonet-category attachment's sibling `IMeleeWeapon` component and falls back to the firearm prototype when none is installed. Similarly, an attached launcher remains its own `IRangedWeapon`, and an attached flashlight remains its own light, switch, and power state. This keeps installation state separate from each accessory's functional state.

Blowgun use is breath-gated at the component level. A character must have a breathing body, currently be able to breathe, have a mouth bodypart, and have no item worn over that mouth in order to ready or fire a blowgun. Because breathing filters and rebreathers are discovered through mouth-worn item components, this same uncovered-mouth rule blocks blowgun use while wearing breathing apparatus, masks, gags, or any other mouth-covering item.

Hidden ranged fire is an explicit weapon capability, not a general ranged rule. `IRangedWeapon.CanFireWhileHidden` defaults to false, so existing ranged weapons still reveal the firer when combat engagement begins. Blowguns return true, and the `fire` command passes that through the combat engagement path so hide effects are preserved only for weapons that opted in. Their output uses the normal obscured-emote visibility path, so a hidden blowgun firer is not automatically named to observers but can still be discovered by ordinary perception.

A committed ranged attack spends any unused unseen backstab opening against its original target, including a miss or musket misfire; empty or refused firing operations do not. Backstab damage can independently skip the body's worn-armour absorption pass while natural and magical armour and prosthetic handling remain active. See [Backstab Attacks](../Combat/Backstab_Attacks.md).

Riding tack and hitch connectors follow the same component rule. `IRidingGear` marks ordinary wearable or held items as saddles, saddle pads, bridles, reins, bits, stirrups, pack saddles, riding harnesses, or explicit bitless-control gear. The mount gear profile aggregates those components from the mount and rider and feeds riding control, buck, and diagnostics without hard-coding particular item prototypes. `IHitchGear` extends the legacy `IDragAid` capacity contract with semantic roles such as tow bar, yoke, harness, lead rope, rope, chain, and traces. Vehicle and character hitching still accepts old `IDragAid` content for compatibility, but new connector content should use `IHitchGear` so non-direct tow point types can require compatible physical gear.

Ordinary wetness and residues now live in compact surface-liquid state on the item rather than saved contamination effects. Direct dry deposition uses `ISurfaceLiquidState.DepositResidue`, which marks the owner changed and retains the same native description, weight and cleaning paths. The state records a liquid mixture, residue entries, saturation, and last-resolved time; player-facing descriptions stay coarse, such as damp, wet, drenched, or visibly stained. Cleaning, washing, spills, rain exposure, food transfer, and material reactions query this surface state rather than scanning `LiquidContamination` effects.

Counted stacks persist one surface mixture and one set of residues for the entire stack. Film and internal absorption capacities scale with the unit count. Retained liquid and residue add their actual mass once. Split previews show the requested units' proportional share. A completed split moves that share of each liquid and residue, while a merge transfers the whole absorbed stack's surface state to the survivor. Existing saves use the stored volume and residue weights as stack totals.

Surface retention limits each substance to 256 active magical lots. Extra lots become permanently inert and can merge with equivalent inert portions, conserving liquid volume and physical properties. Older saved surfaces undergo the same compaction. Existing active lots retain their spent/suppressed provenance; inert charge state survives splitting, transfer and reload and cannot activate even if payload entries change later. Ordinary nonmagical liquid merging is unchanged.

The periodic immersion check settles elapsed environmental exposure once for the room before taking its shallow or layered water snapshots. Items and characters still receive separate liquid deliveries. Each item keeps its own coating capacity and buoyancy, including items resting on the bottom. The check skips items moved out of the room or layer, picked up, contained or deleted by earlier callbacks. Time spent processing the room accrues to the next settlement, even if a delivery throws. Empty rooms and rooms with only occupants above the water do not trigger a settlement.

Vehicle exterior items add one deliberate exception to ordinary underwater sinking. When the linked live vehicle's effective movement profile is `SurfaceWater`, the vehicle is intact, and its canonical exterior is at the ground-level water surface, the exterior remains `PositionFloatingInWater` regardless of material buoyancy. It still receives normal liquid exposure. The vehicle domain, rather than component XML, decides whether occupants are swim-supported and whether ambient terrain water reaches their exposed items.

Surface-water propulsion equipment remains ordinary composable item state. Held or wielded `IVehicleOar` items contribute their positive efficiency multiplied by clamped `GameItem.Condition`; destroyed or zero-condition oars are unusable. Installed `IOutboardMotor` items contribute only when the same parent item is a functional `IVehicleInstallable`, any optional `IOnOff` is on, and the same item can provide its configured `ILiquidContainer` fuel or `IProducePower` spike. Propulsion preflight does not mutate these items. Departure commit freezes the selected identities and consumes each selected motor's energy exactly once; later movement validation does not draw energy again.

Terrestrial propulsion uses installed `IVehicleEngine` components. Installation requires exact, case-insensitive equality between `IVehicleEngine.FormFactor` and the installation point's mount type. Movement readiness includes only intact, movement-functional, running engines and sums their positive `MaximumPowerInWatts` against the movement profile's required mechanical power. The vehicle layer never asks whether an engine is combustion, electric, or a later implementation. Engine components own their continuous energy lifecycle: combustion engines consume their configured same-item liquid each second, electric engines use the powered-machine draw/connection model, and both expose movement noise through `AudioOutput`.

Room-level liquid uses the same model as bounded per-layer cell surface state. In ordinary cells, rain, overflow, blood loss, magic-created liquid, and deliberate pouring add to that layer state rather than creating saved puddle game items. In a RouteCell, point sources additionally retain the source coordinate and are described or manipulated only from Immediate range; they do not merge with matching liquid kilometres away. Uniform environmental precipitation deliberately uses a null-coordinate layer state that applies throughout the RouteCell. Legacy puddle items remain loadable for database compatibility; when a layer is resolved with puddles enabled, their mixtures are merged into the coordinate-appropriate cell surface and the legacy items are deleted before the visible-item snapshot is taken. This prevents a migrated room from presenting both a virtual puddle and an older physical puddle for the same accumulated liquid.

Liquid-mixture presentation groups equal rendered descriptions before adding mixture wording. Several blood instances therefore render simply as `blood`, producing text such as “A puddle of blood is here.” The same collapse applies to plain, coloured, and long descriptions; genuinely distinct rendered liquids still say “a mixture of blood and water.”

Deliberate poison coatings are still a saved item effect rather than a weapon component. `WeaponPoisonCoating` implements `IWeaponPoisonCoatingEffect`, but it is intentionally decoupled from ordinary liquid contamination: it is not cleanable wetness, does not merge with spill or washing liquid, and is not used for powder-wetness checks. The dedicated effect is the combat-deliverable marker; incidental liquid exposure remains descriptive/reactive surface state and does not deliver poison through weapon hits.

Weapon-poison delivery treats nonpositive or nonfinite severity, damage and wound-nature multipliers as disabled gates before applying the configured minimum chance. A zero-severity wound therefore remains ineligible under the stock zero multiplier. Positive products retain the minimum/maximum clamp; invalid chance bounds fail closed instead of throwing.

Only held `IMeleeWeapon` items and held `IAmmo` stacks can receive the coating in the current runtime. `apply <source> to <weapon|ammo>` draws a small configurable volume from an open liquid container and requires the `ApplyPoisonToWeapon` check. `dip <weapon|ammo> in <source>` uses the same check at a configurable easier difficulty and fills to the configured dip capacity, but requires a large enough liquid source to submerge the requested item or ammunition count. Ammunition defaults to one round; explicit counts split off a separate coated stack so coated and uncoated ammunition do not silently merge.

Combat delivery is shared by melee weapon attacks and ammunition hits. A hit considers only wounds caused by the coated item itself, so shield, cover, and item-only impacts do not deliver poison in this pass. Mixed touched and injected drug liquids prefer injected delivery when an eligible wound exists; otherwise touched-vector drugs can be delivered as contact dosing. Each hit drains a configurable dose volume from the coating and computes chance from static configuration multipliers for wound severity, damage type, and wound nature, clamped by the configured minimum and maximum chance. Injected dosing uses the target body's health strategy `InjectedLiquid` path, while touched dosing uses ordinary body drug dosing with the `Touched` vector.

Condition is the item maintenance state for wear, dullness, fouling, looseness, calibration drift, and similar upkeep pressure between repair cycles. It is deliberately separate from item damage and wounds: a weapon can be physically undamaged but badly maintained, while a broken item can still have high maintenance condition. `GameItem.Condition` is clamped to `0.0..1.0` at the live item setter.

Components opt in to use-based condition loss through `IConditionDegradingComponent`. The interface is also an aggregate `IAffectQuality`, so low condition lowers the live item's effective `GameItem.Quality` through the same path already used by other quality modifiers. Legacy component XML loads with condition degradation disabled when the new condition elements are missing, and newly-authored component protos also default disabled until a builder turns the profile on.

The stock condition maintenance profile stores three XML values on the component proto: whether use-loss is enabled, the per-use loss formula, and the quality penalty formula. The default quality penalty is intentionally biased below 20 percent condition: no penalty at or above 20 percent, then staged penalties down to -5 at the lowest condition band. Formula variables are `condition`, `rawquality`, `basequality`, `usekind`, `outcome`, `degree`, `damage`, `absorbed`, and `passed`; unused values are supplied as `0`.

Combat equipment using this profile includes melee weapons, shields, armour, bows, crossbows, slings, blowguns, thrown weapons, lasers, firearms, internal-magazine firearms, bolt-action firearms, and muskets. Condition loss is applied after the relevant attack, shot, block, parry, ward, or armour absorption resolves, so the current use sees the pre-use effective quality. A fully absorbed armour hit has no pass-through damage packet; condition formulas receive `passed = 0` and treat the incoming damage amount as absorbed. Muskets still use their direct `condition` formula inputs for jam and misfire checks before shot loss is applied. Modern firearms gain the shared quality-based degradation effects but no new jamming mechanic in this slice.

Measuring instruments are the first non-combat condition-maintenance adopter. When enabled, each measurement consumes a small amount of condition and low condition reduces the parent item's effective quality, which naturally increases the existing quality-scaled calibration drift. Breathing filters consume condition from the installed filter consumable rather than their parent shell; consumption is clamped to zero and evaluation text reports the installed consumable's remaining condition.

Later candidates should follow the same opt-in profile rather than inventing bespoke wear logic: locks and electronic locks, powered machines, sensors and radios, restraints and doors, writing and scribing implements, prosthetics and implants, and vehicle modules. Their use hooks should be attached to successful or resolved operation attempts, not to passive existence.

Commodity piles are system-generated items whose `Commodity` component overrides material and weight and now also owns optional characteristic definition/value pairs. A commodity pile's identity is material, weight, optional tag, indirect-quantity display flag, its exact characteristic map, and compatible spoilage result state; two commodity piles do not merge unless the maps match exactly and any active spoilage rules would produce compatible results. These pairs persist in the component XML, so older commodity XML simply loads with no commodity characteristics.

Inventory plans include commodity consumption in preview and execution. Selection requires the requested material, tag and sufficient mass together. Feasibility totals repeated requirements against the same pile across the selected phases; insufficient combined mass is not a paid material source. Execution refuses a deleted or newly insufficient pile, reduces a partial pile by the requested mass, and deletes an exactly exhausted pile. Fractional mass survives plan XML persistence.

Mass comparisons allow only relative floating-point roundoff (1e-12, with no absolute floor), consistently in scouting, totals and exhaustion. Partial consumption updates the commodity component's persisted mass; native item weight is derived and its setter is inert. A stale commodity raises a consumption failure rather than returning an ignored action result: configured casting quarantines an already-paid operation without applying its effect or inventing a refund. Prepared selection admission also captures commodity identity, material, tag and mass before payment.

Commodity characteristics are surfaced through the item `IHaveCharacteristics` contract alongside ordinary variable item components. FutureProg can therefore create an uncharacterised pile with `loadcommodity(...)`, then call `setcharacteristic(item, definition, value)` to apply values such as colour. `characteristicvalue`, `characteristicid`, and item `.variables` see commodity-owned characteristic values once they are present. Commodity short and full descriptions render characteristic values before the material/tag phrase, for example `cherry red linen fabric bolts`.

Commodity spoilage is builder-owned data, not static configuration. `CommoditySpoilageRule` records match either an exact material or a material tag, can optionally narrow to a commodity pile tag, and specify the material and optional tag that the pile becomes when it expires. Commodity creation evaluates the best enabled valid rule by specificity, priority, and id; split piles copy the expiry; merged piles keep the earliest compatible expiry; heartbeat expiry rewrites the pile's material/tag while preserving its weight and characteristics.

This has two important consequences:
- most game logic should depend on interfaces from `FutureMUDLibrary`, not concrete component classes
- adding a new capability usually means adding a new component pair, not adding a new item class
- component protos must expose matching prototype markers so the builder flow can distinguish exclusive roles from aggregate service roles

Some item capabilities are best thought of as paired systems rather than isolated behaviours. Power, liquid, and telecommunications examples often combine:
- a grid creator that establishes the shared network
- a supply component that contributes to the grid
- one or more connectable consumer or connector components that physically join items together

Those relationships are usually expressed through `IConnectable` plus a domain-specific grid interface such as `ICanConnectToElectricalGrid`, `ICanConnectToLiquidGrid`, or `ICanConnectToTelecommunicationsGrid`.

IV bags combine a liquid container, a switch and physical connectors. Their five-second heartbeat moves liquid in the world's base fluid units. Character blood volumes are in litres. The first loss from a full donor starts the body's ordinary healing checks.

The drip stores its rate in base fluid units per minute. Manual `select` parses the player's units. The hospital passes the calculated number directly. Both require access to the drip and a finite, positive rate. The item description shows fractional rates in the viewer's units. Rate selection is independent of the display precision.

For [hospital IV care](../Health/Health_Medical_Interactions.md), the bag measures one order against a specific patient, drip and cannula. The two outward ports used by the heartbeat must be male `cannula` connectors. Changing direction during the order is blocked. Neutral stops flow. Disconnecting either end invalidates the live transfer. The bag's optional `Transfer` XML element records only the order ID and quantity moved in base fluid units. Loading the item always leaves it neutral. The hospital checks the saved receipt against the contents and clears it when closing the order. Ordinary manual use needs no receipt and a new transfer cannot inherit a previous order.

The full description of an IV bag shows its current flow setting (`Neutral`, `Drip` or `Drain`). [IV anaesthesia](../Builder%20Guides/Hospital_Builder_Guide.md#prepare-iv-anaesthesia-for-closure) uses the same receipt for the initial measured draw and subsequent drip ticks. The game measures concentration across the whole mixture, including any benign carrier. A zero drug shortfall pauses this order while keeping the line connected. A changed mixture, missing connection or changed patient invalidates delivery. Staff compare the recorded transfer with the starting and remaining bag volume. Disposable removal deletes the whole cannula item. Reusable removal gives it to the surgeon or places it nearby. If IV surgery is interrupted, staff apply the same setting to a cannula they installed for that visit. An unused item stays in stock. A line the patient already had stays installed.

Zero-gravity items follow the same interface-first pattern:
- `IZeroGravityAnchorItem` marks a component-backed object as a push-off anchor
- `IZeroGravityTetherItem` supplies a physical tether length for the `tether` command
- `IZeroGravityPropulsion` marks wearable propulsion such as an RCS thruster

Runtime tether constraints are effects rather than hardcoded item state. Physical tether items and magical tethers both create an `IZeroGravityTetherEffect`; physical tethers include a backing item, while spell-created tethers use no backing item. Fixed items can also be anchored through `FixedInPlaceEffect`, which combines no-get behaviour with zero-gravity anchoring.

Some subsystems also need reusable runtime data that is not owned by one concrete item type. Recorded audio is now the reference pattern:
- immutable audio payloads live in `FutureMUDLibrary/Form/Audio`
- a recording is an ordered list of utterance segments plus the elapsed delay before each segment
- each segment snapshots the language id, accent id, raw text, volume, speech outcome, and immutable speaker identity metadata needed to recreate later playback without consulting the speaker's current state
- the shared model owns XML round-tripping so stage-1 item implementations can persist recordings in ordinary component XML rather than new database tables

Readable documents now use immutable readable payloads. `ICanBeRead` rows such as writings and drawings are treated as authored content records; when gameplay edits or appends text to an existing written object, the writable component attaches a new readable row rather than mutating the old one. Book prototypes store page-scoped references to immutable writings and drawings, and may also store references to writing collections for builder convenience. Book runtime components store the individual readable ids attached to each live page in their own component XML.

This distinction is important for persistence. A prototype-authored book page is reusable immutable content; a loaded book page is mutable only in the sense that its ordered list of readable references can change. Fresh books share the prototype's immutable readable references instead of cloning long books into duplicate writing rows. When a prototype includes a writing collection, fresh books expand that collection into page-level readable references on the new book rather than remaining linked to the collection as a live virtual book. Ordinary handwritten writing can still be added later through the existing `IWriteable` contract if the page has spare capacity, but that addition creates or attaches another immutable readable. Book and paper components that persist readable ids are late-initialised after child writings/drawings so component XML never records newly created readables as id `0`; when loading old XML, missing readable ids are skipped rather than retained as null entries. Printed writing rows allow `Writings.AuthorId` to be null, with provenance carried in the writing definition and exposed to FutureProg as `.provenance`.

Ancient and non-paper writing surfaces use the same readable/writeable runtime contract. `ScribingImplement` is a configurable `IWritingImplement` for reed pens, quills, brushes, charcoal sticks, styluses, and similar tools. `InscribableSurface` is a writable/readable component for wax, clay, wood, and ostraca; it stores readable ids in component XML, enforces a configured capacity, and only accepts the configured writing implement types. Non-consuming tools such as styluses use a total-use value of `0`, while ink or charcoal implements can consume use as writing is added.

Writing component builders accept only defined implement types, including historical defined numeric values. Invalid stored scribing types load as `Quill`; inscribable surfaces discard invalid type entries and retain their existing `Stylus` fallback when no valid entries remain. Undefined enum values cannot reach implement descriptions through these load or builder paths.

Seals and measuring tools follow the same interface-first composition model. A `SealStamp` item implements `ISealStamp` and exposes design, issuer, owner, office/clan, material, forgery difficulty, and authority-prog metadata. A `Sealable` item implements `ISealable` separately from any container or writing component; it stores the active seal snapshot in live XML so a sealed envelope, scroll, tablet, jar, or chest can retain tamper evidence without duplicating state in each of those component families. Opening, reading, writing, drawing, or retitling a sealed item breaks the seal and then continues the requested action only when the actor can manipulate the item; visible-but-unreachable sealed items remain readable only after an authorized actor physically breaks or opens the seal.

`MeasuringInstrument` implements `IMeasuringInstrument` for physical weight and fluid-volume tools. The live component stores use-based calibration drift, stable drift direction, quality-scaled drift accumulation, honest calibration state, and optional deliberate wrong-calibration bias. The stock wooden measuring rod is intentionally a static prop and is not waiting on a length-measurement mode.

A new instrument uses its prototype to choose the initial drift direction while its parent item is awaiting registration. Asking for the item ID during construction would force an early save, including when an outfit supplies the instrument. Saved instruments keep their recorded direction.

`OfferingReceiver` stores contained item offerings plus a bounded liquid-libation summary in component XML: total count and volume, the last offerer's durable identity/name, the last liquid description and volume, and the UTC time. It does not retain an unbounded provenance log or store poured liquid. Fresh copies reset both contained offerings and liquid summary state. Prototype XML controls item admission/consumption separately from optional liquid admission, tag rules, volume bounds, emotes, and FutureProg integrations, so old definitions remain item-only by default.

### Computers and signal automation pattern
The planned computer-programs subsystem follows the same composition rules:
- shared contracts live in `FutureMUDLibrary/Computers`
- item-facing automation contracts such as `ISignalSourceComponent`, `ISignalSinkComponent`, and `IMicrocontroller` live in `FutureMUDLibrary/GameItems/Interfaces`
- live item behaviour should come from item components, not special-case `GameItem` subclasses
- common signal semantics should be expressed through interfaces like `ISignalSource` and `ISignalSink`
- concrete runtime behaviour should still be split into distinct component families such as `ComputerHost`, `ComputerTerminal`, `ComputerStorage`, `NetworkAdapter`, `NetworkSwitch`, `WirelessModem`, `Microcontroller`, `PushButton`, `MotionSensor`, `ElectronicDoor`, and `SignalLight`
- standalone player-owned computer code still exists outside the item runtime in `FutureMUDLibrary/Computers` / `MudSharpCore/Computers` as `ICharacterComputerWorkspace`, `IComputerExecutionService`, and `IComputerHelpService`, but the same runtime now also supports real host-owned and storage-owned executables through `IComputerExecutableOwner`
- host-owned and storage-owned file systems now also carry live network-file state such as per-file public visibility flags, while `ComputerHost` runtime configuration additionally carries FTP account data for the built-in remote file-transfer service
- the broader mutable file-surface contract is now `IComputerFileOwner`, which allows non-executable item components such as automation sources to expose a file system to local or remote file tools without also becoming full executable owners

This means "computerised" items are expected to compose multiple capabilities:
- a host component to own files, executables, and running processes
- one or more terminal or network-facing components for user and remote interaction
- signal source and sink components for electrical-style automation
- ordinary door, lock, light, or switch components when the item also has traditional physical behaviour

The current shipped computer-host slice now provides those first concrete families:
- `ComputerHost` is a powered machine component plus `IConnectable` that owns files, executables, processes, mounted storage, terminal connections, network adapters, and built-in application exposure
- `ComputerStorage` is an `IConnectable` storage owner that persists files and executables and can be mounted into a host
- `ComputerTerminal` is a powered machine component plus `IConnectable` that owns live player sessions into a connected powered host
- `NetworkAdapter` is a powered machine component plus `IConnectable` that exposes the host's telecom-backed network-facing readiness, preferred address, stable device identifier, access route memberships, canonical published address, and attached `ITelecommunicationsGrid`
- `NetworkSwitch` is a powered `INetworkInfrastructure` plus `IConnectable` component that can attach directly to a telecommunications grid or uplink through another infrastructure item, then daisy-chain that transport to downstream adapters and switches
- `WirelessModem` is a powered machine component plus `IConnectable` that exposes the same host-facing network contract as `NetworkAdapter`, but resolves transport by live `ICellPhoneTower` coverage rather than a direct physical uplink

Built-in applications now follow the same host-owned runtime model rather than existing as a disconnected catalog:
- a real `ComputerHost` exposes built-in application definitions as host-bound built-in programs
- those built-ins are not exposed by the private workspace or mounted storage devices
- executing one creates a real host process through the shared computer execution service
- in the current shipped phase `SysMon`, `FileManager`, `Directory`, `Mail`, `FTP`, and `Boards` have implemented built-in behaviour, while `Messenger` remains reserved for a future phase
- shared network identity is now a runtime abstraction above the first mail-backed persistence slice: hosts manage generic hosted domains and `user@domain` accounts through `IComputerNetworkIdentityService`, even though the current persisted backing tables are still the mail domain and mail account tables
- `Mail` is also the first shipped database-backed network service: mail domains, accounts, messages, and mailbox entries persist in dedicated EF-backed tables, while the host only owns the live service enablement and hosted-domain bindings
- `FTP` is the first shipped XML-backed network file service: the host owns live service enablement and account state, each owner file system owns its per-file public visibility flags, and the telecom-backed runtime layer resolves anonymous or authenticated remote access across reachable hosts. FTP usernames have a 64-character limit. Failed-login tracking records only existing enabled accounts, expires partial failures after five minutes and completed cooldowns after thirty seconds, and holds at most 1,024 entries. At capacity, authentication for an untracked account is temporarily delayed until cleanup or an existing account's successful login frees an entry; active backoffs are not evicted.

As with telecommunications, the runtime goal is interface-first integration. Game logic should ask for capabilities such as `IComputerHost` or `ISignalSink`, while the item itself remains the orchestration shell that aggregates whichever concrete components are attached.

The currently implemented automation runtime slice is intentionally narrower than the full target design:
- `PushButton` is an `ISelectable` same-item signal source with authored keyword, signal value, duration, and press emote
- `ToggleSwitch` is an `ISwitchable` same-item signal source with authored on and off values
- `MotionSensor` is a `PoweredMachineBaseGameItemComponent` same-item signal source that listens for witnessed movement events, filters by detection mode and minimum size, and emits a timed numeric signal
- `LightSensor` is a `PoweredMachineBaseGameItemComponent` same-item signal source that polls the current ambient illumination and emits that lux value as its signal
- `RainSensor` is a `PoweredMachineBaseGameItemComponent` same-item signal source that polls the current weather and emits a numeric rain-intensity scale while its location is climate-exposed
- `TemperatureSensor` is a `PoweredMachineBaseGameItemComponent` same-item signal source that polls the current ambient temperature and emits that value in Celsius
- `TimerSensor` is a `PoweredMachineBaseGameItemComponent` same-item signal source that alternates between authored active and inactive values on a recurring persisted cycle
- `Keypad` is a `PoweredMachineBaseGameItemComponent` plus `ISelectable` that accepts numeric `select <item> <digits>` input and emits a momentary numeric signal only when the entered code matches its authored code
- `FileSignalGenerator` is a `PoweredMachineBaseGameItemComponent` plus `ISignalSourceComponent` and `IComputerFileOwner` that owns a small mutable file system, parses one designated text file as a numeric signal, and emits that parsed value while switched on and powered
- `Microcontroller` is a `PoweredMachineBaseGameItemComponent` plus `IMicrocontroller` that:
  - binds named inputs to local `ISignalSourceComponent` instances
  - keeps live numeric input values
  - compiles authored inline logic in the `ComputerFunction` compilation context
  - emits a single numeric output signal
- `AutomationMountHost` is an `IConnectable` plus `IAutomationMountHost` component that owns named automation bays, persists installed module item ids, and can require a sibling `AutomationHousing` component before those bays are serviceable
- `SignalCableSegment` is an `ISignalSourceComponent` wire item that stores a source binding plus source and destination cells and a routed exit id, then mirrors the source endpoint across that one adjacent-room hop
- `SignalLight` is a signal sink layered on top of programmable-light runtime behaviour
- `ElectronicDoor` is a standalone signal-driven door component built on the shared internal door runtime base and retries until it reaches the currently commanded open or closed state
- `ElectronicLock` is a signal sink layered on top of programmable-lock runtime behaviour
- `RelaySwitch` is a signal-driven power producer layered on top of programmable power-supply behaviour, closing or opening its relay according to its configured threshold logic
- `AlarmSiren` is a `PoweredMachineBaseGameItemComponent` plus `ISignalSinkComponent` that resolves a sibling source, evaluates threshold logic, and emits repeated audible output while active, switched on, and powered

The current live-configuration runtime layer also adds:
- `IRuntimeConfigurableSignalSinkComponent` for sinks whose local binding, threshold, and activation mode can be changed on a live item
- `IRuntimeProgrammableMicrocontroller` for controllers whose inline logic and local input bindings can be changed on a live item
- `LocalSignalBinding` and `MicrocontrollerRuntimeInputBinding` as the stable runtime payloads for live local endpoint bindings

Current runtime connection rules for that slice are:
- sinks and microcontroller inputs resolve their upstream sources by stable local source identifiers plus explicit endpoint keys
- purely local live bindings still resolve on the same parent item
- mounted modules remain separate `IGameItem` instances connected through `AutomationMountHost` bays and move with the host item
- mounted modules inherit spatial context through their host item for `TrueLocations`, perception, and local signal discovery even while removed from ordinary room inventory
- `SignalCableSegment` is the current external wiring layer: one item mirrors one source endpoint across one adjacent-room exit hop, and longer runs require more cable items
- live player rewiring stores the runtime component id plus endpoint key in `LocalSignalBinding`, while builder-authored prototype defaults still use prototype-oriented identifiers
- the currently shipped built-in local source families each expose a single default output endpoint key named `signal`
- builder commands still accept component prototype names or ids, but stored bindings no longer depend on future component renames
- one sink definition points at one source endpoint
- microcontrollers do explicit aggregation by binding multiple input names and recomputing their own single output
- output propagation is event-driven and suppressed when the computed signal value has not actually changed
- motion sensors currently listen only to witnessed movement events on the same item/location path; they do not yet participate in cross-item or inventory-relayed signal graphs. The canonical arrival mode displays as Enter Room and accepts `enter room`; `enter cell` remains an input alias. Prototype XML retains `DetectionMode` value `EnterCell`, and its loader also accepts the renamed enum spelling and existing numeric values, preserving arrival-only sensors across the Room rename.
- timer sensors currently generate their own recurring same-item phase changes from a persisted cycle anchor rather than an external event source
- file-backed signal generators treat file changes as their triggering event source: editing the owned file locally or through network file tools recomputes the parsed signal state and re-emits if the live output value changes
- powered machine automation modules can be authored to draw power from their automation host's parent-item power source when mounted, including compatible attached or connected power-producing items on that host; otherwise powered machines still resolve power from their own parent item
- mounted automation modules lazily restore their host linkage from saved host identity during load/login so host-derived power, signal access, and room context continue to work after a reboot
- mounted automation modules now follow the shared item lifecycle contract: load restores structure, while `Login()` is the first point where they begin live power drawdown, signal subscriptions, timers, and similar active behaviour
- access readers share a fail-closed pulse lifecycle: an authorised use emits the configured value on `signal`, expiry or power loss returns it to zero, and self-target mode locks its selected sibling lock whenever the pulse is not valid
- keypad codes, biometric stable-character identities and saved display names, keycard contents, reader accept lists, and reader self-target selection persist in component XML; legacy keypads without an instance code continue to use the prototype code
- biometric scans require an exposed usable matching bodypart on a living actor, while a held `ISeveredBodypart` may authenticate its original character identity when any preserved part has the configured shape
- keycards and readers each store at most 64 unique ordinal case-sensitive printable codes of at most 64 characters; matching succeeds when any card code occurs in the reader list
- world boot repeatedly finalises registered items discovered during room and component loading, initialises grids and shops, then logs in a registry snapshot. The item finalisation guard covers recursion among materialised objects. Constructor-time ownership cycles, duplicate child login and later roots have separate behaviours. [Lifecycle review](Item_Lifecycle_Review_20261117.md)
- A saved corpse can enter its room before the engine can load its original character. After NPC loading, the engine resolves the body's wounds, finalises any lodged items and logs them in if the corpse is active.
- `AutomationMountHost` forwards `Login()`, `Quit()`, and `Delete()` to mounted bay items so extracted modules still come online and tear down with their host item even though they are not ordinary cell-contained items
- powered machine automation modules and other powered-machine-based automation components now treat power resolution as a topology-aware live process rather than a single login-time lookup: they subscribe to relevant parent and host power-topology changes, retry for a longer post-login window if switched on but initially unpowered, and refresh power resolution when connected or mounted power availability changes after reboot/load ordering
- `ElectronicDoor` now performs the same kind of late reconnect retry for its signal binding after load/login, so a controller or mounted module that becomes discoverable slightly later in the reboot sequence can still subscribe and drive the door without manual rewiring
- witnessed-movement automation ignores movers with `IImmwalkEffect`, and the movement event pipeline suppresses those events at the source as well, so administrator immwalk traversal does not trip motion-driven automation
- `AutomationHousing` is the dedicated housing or junction component family for concealed automation modules and cable ends, and is itself the lockable-container service-access capability on the item rather than a passive sibling marker
- automation hosts now use sibling `AutomationHousing` components for mount-bay service access
- `AutomationMountHost` forwards `Quit()` / `Delete()` teardown to installed mounted items so extracted bay modules do not remain live when their host leaves the game or is destroyed
- there is still not yet a broader persisted multi-hop signal graph or explicit electrical-network runtime object beyond mounted modules and cable segments
- local computer runtime now also exposes:
  - generic executable ownership through `IComputerExecutableOwner`
  - generic mutable file ownership through `IComputerFileOwner`
  - mutable host and storage owners through `IComputerMutableOwner`
  - terminal-scoped execution context via `IComputerTerminalSession`
  - local file, terminal, and signal-wait functions such as `ReadFile`, `WriteFile`, `AppendFile`, `FileExists`, `GetFiles`, `WriteTerminal`, `ClearTerminal`, `UserInput`, `WaitSignal`, `LaunchProgram`, and `KillProgram`

The current player-work runtime flow for that slice is:
- `electrical` and `programming` commands target live item components through the runtime-configurable interfaces above
- `programming` also targets the standalone character-owned workspace when the first token is a reserved workspace verb
- `programming terminal connect <terminal>` creates a terminal session on a powered connected `ComputerTerminal`
- `programming terminal owner host` or `programming terminal owner <storage>` selects which real computer owner the workspace-style `programming` verbs mutate
- when a terminal session is active, workspace-style `programming` verbs operate on that selected real computer owner instead of the private workspace
- `programming apps` lists the built-in applications exposed by the connected powered host, regardless of whether the current selected mutable owner is the host or one mounted storage device
- `programming app <name>` executes the named built-in application on that connected powered host as a real host process
- `programming item <item> file [<component>]`, `file edit`, `file write`, and `file public on|off` now provide the live local editing surface for `FileSignalGenerator` components on ordinary loaded items
- administrator characters can now configure shared host network identity and hosted VPN routes through the active terminal session with `programming network`, `programming network domain ...`, `programming network account ...`, and `programming network vpn ...`
- administrator characters can now configure host mail service state through the active terminal session with `programming mail`, `programming mail service ...`, `programming mail domain ...`, and `programming mail account ...`
- administrator characters can now configure host board-service exposure through the active terminal session with `programming boards`, `programming boards service ...`, and `programming boards add|remove ...`
- `FileManager` is now a shipped built-in application on that surface: it runs as a host process, keeps its current host-or-storage file target in persisted process state, and uses repeated `type <text>` input to drive `list`, `show`, `edit`, `write`, `append`, `delete`, `copy`, `owners`, `use`, `help`, and `exit`
- `FileManager` owner enumeration is now file-owner-aware rather than storage-only, so host-local component owners such as `FileSignalGenerator` appear alongside the host and mounted storage devices as selectable file targets
- `type edit <file>` hands off to the engine's ordinary multiline editor flow, recalls the current file contents, saves on `@`, and leaves the file unchanged on `*cancel`
- `Directory` is now also a shipped built-in application on that surface: it runs as a host process and uses repeated `type <text>` input to browse the local host summary plus its built-in services, mounted storage devices, connected terminals, and local network adapters, and it also supports telecom-backed discovery of reachable hosts through `hosts`, `show <host>`, and `services <host>`, plus route inspection and authenticated VPN tunnelling through `routes`, `gateways`, `tunnel connect ...`, and `tunnel disconnect ...`
- `Directory` and `SysMon` now present network adapters in terms of canonical address, stable device id, base access-route summary, and active session tunnels rather than as a flat all-devices-visible network, so players and administrators can see why a host is reachable without being overwhelmed by unrelated infrastructure
- `Mail` is now also a shipped built-in application on that surface: it runs as a host process, authenticates against reachable shared `user@domain` identities, and uses repeated `type <text>` input to log in, list inbox state, read and delete mailbox entries, compose drafts, and post messages
- `Boards` is now also a shipped built-in application on that surface: it runs as a host process, opens a reachable board-service host, authenticates against reachable shared `user@domain` identities, lists the boards exposed by that host, and uses the normal editor flow to compose posts
- `type` is now the terminal-facing input verb: it submits text to the current terminal session, auto-resolves and auto-connects to a nearby terminal when one can be identified cleanly, and resumes the single foreground program on that session if it is suspended in `UserInput()`
- `programming terminal status` now also surfaces any active session-scoped tunnel routes on the connected terminal session
- computer processes now persist terminal-wait metadata for `UserInput()` waits, including the waiting character and terminal item identity, so those waits can survive save/load and still route correctly from `type`
- host-backed computer processes can now also suspend in `WaitSignal()` with persisted signal-wait metadata that records the awaited local signal binding on the real execution host item
- the current v1 `WaitSignal()` implementation resolves only named signal source components on that real execution host item and resumes when that source emits a non-zero signal value
- `electrical` also handles the physical install/remove and cable routing workflow for separate automation items
- public-file publication and authenticated FTP mutation likewise operate on any reachable `IComputerFileOwner`, so a `FileSignalGenerator` on a host item can expose or accept edits through the same network file infrastructure as the host and its mounted storage
- reachable remote file and service discovery now respects the same route-key accessibility model as `Directory`, so exchange-private and VPN-scoped devices are not unintentionally exposed to unrelated hosts on the broader linked-grid cluster
- real host-backed or storage-backed program execution is now blocked when the execution host is not powered
- built-in application execution is likewise blocked when that connected execution host is not powered
- actions are modelled as targeted delayed effects rather than instant mutation
- required tools are acquired and restored through inventory plans, so failure costs time but does not permanently consume tools or materials
- success, progress, cancel, failure, and shock output are driven by configurable static strings rather than hard-coded prose
- electrical work uses dedicated install/configure checks, and abject electrical failures can apply electrical damage
- administrator characters bypass the live item tool/check/delay layer for `electrical` and item-targeted `programming`, but still go through the same targeting and service-access validation
- service housings on doors and automation hosts are addressed through normal `open` / `close` subtargets such as `open north panel`
- live controller and signal diagnostics are part of `electrical <item>` runtime inspection rather than ordinary item descriptions

### Telecommunications and cellular pattern
Telecommunications items are a useful example of how multiple item capabilities compose into one subsystem:
- wired handsets implement `ITelephone`, but the active phone number may belong to a separate `ITelephoneNumberOwner` endpoint such as a telecommunications outlet
- fax machines layer `IFaxMachine` on top of the same telecom-numbering model, but they also own machine runtime state such as paper storage, ink availability, and pending inbound fax memory
- telecommunications grids persist number ownership against the specific endpoint component identity, not just the parent item, so multiple telecom endpoints on one item keep distinct numbers across save/load
- a telecommunications grid is also a specialised power network, so telecom-connected devices can draw power from producers on that grid without exposing themselves as ordinary electrical-service endpoints
- telecom power feeders reject an upstream feeder connection that would create a power dependency cycle before reading delegated power properties; acyclic feeder chains and changes to another eligible source remain supported, with the former source's drawdown released on replacement
- each telecommunications grid owns exchange-level behaviour such as prefix, subscriber length, maximum rings before timeout, and direct exchange links used for long-distance routing
- the same telecommunications grid runtime now also serves as the transport substrate for computer networking: attached `NetworkAdapter` components join the grid as runtime-derived endpoints, publish canonical addresses, and can discover other reachable network-ready adapters across the linked-grid graph
- computer networking now also has an explicit access-scope model layered on top of that transport. Each reachable endpoint publishes one or more route keys, and host discovery only succeeds when the source and target share at least one route key.
- computer-network reachability is transitive across linked exchanges in this slice, unlike voice-call routing; discovery walks the linked-grid graph breadth-first with cycle protection
- canonical network addresses prefer a configured adapter address when it is unique within the reachable linked-grid cluster, and otherwise fall back to a stable generated address of the form `adapter-<itemid>`
- every network-facing device also now has a stable globally unique device identifier of the form `device-<itemid>`, which is the current player-facing equivalent of a hardware-address or IP-like identifier for diagnostics and future tooling
- current access-scope route keys are:
  - `public` for devices exposed to the broader telecom-backed network
  - exchange-private subnet keys scoped to a specific telecommunications grid and subnet name
  - explicit `vpn:<name>` memberships
- exchange-private subnet keys are the current reference model for isolated field networks at an exchange. Devices on the same exchange-local subnet can all see each other even when they are intentionally invisible from the broader public network.
- `NetworkSwitch` is the infrastructure reference pattern for daisy-chained network topology. It can take one upstream telecom path and fan that out to many downstream adapters or further switches without each endpoint needing a direct grid attachment.
- `WirelessModem` is the infrastructure reference pattern for untethered IoT or field devices. It joins the same telecom-backed network layer through powered cellular coverage and exposes the same public, subnet, and VPN memberships as a wired adapter.
- hosts can now also expose one or more hosted VPN network ids, which are advertised as a lightweight VPN gateway service on reachable hosts and can be granted to a terminal session after authenticating with a hosted `user@domain` identity on that gateway host
- active tunnel memberships are session-scoped rather than hardware-scoped: they extend route visibility only for the authenticated terminal session and do not mutate adapter or host wiring
- future hacking should layer on top of this route-key model by granting or emulating additional temporary route membership rather than replacing the underlying discovery rules
- only implemented built-in applications marked as network services are advertised through the computer discovery layer; `Mail`, `FTP`, and `Boards` are now shipped ones, while `Messenger` stays hidden until it actually ships
- `Mail` advertisement is host-service-aware rather than adapter-owned: a host only advertises `Mail` when that host has the service enabled and at least one enabled hosted domain
- `Boards` advertisement is likewise host-service-aware rather than adapter-owned: a host only advertises `Boards` when that host has the service enabled and at least one hosted board exposed
- long-distance routing is direct and prefix-based: a call only forwards to directly linked exchanges, never multi-hop chains, and a local-prefix dial always resolves locally instead of forwarding
- shared numbers are valid at the endpoint layer, which allows multiple outlets or towers to ring for the same number and later join the same live call
- fax routing is a sibling path rather than a speech-call variant: the grid resolves the same addressed number ownership, but voice-to-fax and fax-to-voice mismatches should surface as modem-like noise instead of a normal connected conversation
- fax receivers bound pending storage with `FaxMaximumPendingJobs` (default 50, ceiling 200); a full receiver becomes unavailable to incoming faxes and refuses direct queue admission. `FaxMaximumDocumentReadables` bounds writing/drawing entries per transmission (default 1024, ceiling 4096), checked before sending, exchange routing, and receipt. Invalid or nonpositive settings use the defaults. Existing saved jobs are retained over a lowered quota; printing them frees queue capacity.
- cellular phones still implement `ITelephone`, but they own their own number, require a separate local power source, and only function when a powered `ICellPhoneTower` on the same telecommunications grid covers their zone
- handheld and implant cellular coverage queries use the grid's registered towers rather than scanning all loaded items; each candidate uses a constant-time item-id lookup to confirm it is still loaded, then checks power, switch state, and tower location live so coverage follows changes immediately
- physical telephones and cellular phones each have an effective ring volume resolved from a prototype default plus the handset's current player-selected ring setting; wired phones expose `quiet`, `normal`, and `loud`, while cellular phones add `silent`
- silent cellular phones do not emit room audio, but if the handset is tucked into a worn container they can still notify the wearer with a non-audible vibration message; implant telephones remain text-only and silent to the room
- implant telephones follow the same cellular coverage rules as handheld cellular phones, but they are also implants: they draw power through implant power infrastructure and expose control/status through neural-interface implant commands rather than ordinary handheld room commands
- implant phone controls require their installed wearer and a linked, powered audio-capable neural interface; ordinary phone and manual transmit commands cannot control them, and incoming speech must come from another participant in their current connected call
- answering machines are daisy-chained endpoints: they can sit between an outlet and downstream handsets, expose both themselves and those downstream phones through `ConnectedTelephones`, and locally answer a ringing line before any future hosted voicemail layer
- greeting recording checks the installed medium's writable capacity before accepting each speech segment. When the next segment will not fit, recording stops and saves the content that already fits; removed or write-protected media stop recording and release the working buffer, with the failure reported to the recorder.
- telecommunications grids can now also host an exchange voicemail service: the grid owns the service toggle, a reserved access number on the local prefix, and central per-number mailboxes stored in grid XML rather than on a physical item
- hosted voicemail is opt-in twice: the exchange must enable the service, and each `ITelephoneNumberOwner` must enable it for its own number before unanswered calls route into the hosted mailbox
- hosted voicemail has configurable storage limits: `HostedVoicemailMaximumMessagesPerMailbox` defaults to 50 (ceiling 200), `HostedVoicemailMaximumMessagesPerGrid` to 1000 (ceiling 10000), `HostedVoicemailMaximumSegmentsPerMessage` to 64 (ceiling 128), and `HostedVoicemailMaximumCharactersPerMessage` to 8192 (ceiling 32768). Invalid or nonpositive values use the defaults. A full mailbox refuses new recordings; reaching a message limit ends the call and saves the bounded content already recorded. Existing saved messages are retained even if a quota is lowered or old storage exceeds it, and new saves recheck capacity before admission.
- same-line mailbox retrieval in v1 happens by dialling the exchange voicemail access number from the subscribed line; once connected, keypad digits drive playback and deletion over the existing in-call digit relay
- active calls now relay both speech and explicit keypad digits; `dial <phone> <number>` still starts a call while idle, but the same command becomes in-call digit transmission once the handset is already connected
- items and services that receive keypad digits get `EventType.TelephoneDigitsReceived`, which is the public extension point for future voicemail, IVR, routing, or keypad-driven automation

Grid creator items for power, liquid, and telecommunications are also responsible for owned-grid recovery. If a creator item loads with a missing or zero grid id, it recreates the expected grid immediately and direct-initialises it before the creator item can be saved again.

### `GameItem` aggregates component behaviour
`GameItem` delegates and aggregates a large amount of behaviour:
- movement prevention is aggregated across components
- description decoration is ordered by `DecorationPriority`
- material can be overridden by components
- attached and connected item relationships are exposed through component-provided interfaces
- location resolution checks components such as chairs, doors, belts, connectables, worn items, implants, and prosthetics
- connector-aware components can also persist and restore linked items so that networks survive save/load cycles
- hitch connector items can receive temporary no-get effects while reserved by active vehicle or mount hitch links

Installed doors are exit-anchored items. Runtime command paths should treat the exit's door reference as authoritative for targeting by direction or non-cardinal exit keyword, and repair a missing door-to-exit back-reference when the visible exit still owns that door. This keeps `install`, `uninstall`, lock manipulation, and location checks consistent with what LOOK shows to players.

This aggregation layer is why item code often looks simple at the call site even when item behaviour is complex.

## Prototypes, Revisions, and Live Items
### Revisioned content model
Item prototypes and component prototypes are editable revisable items. They move through the normal FutureMUD revision flow:
- under design
- pending revision
- current
- obsolete

Items loaded into the world are instances of specific current definitions at the time of creation, but both item prototypes and live items have update paths to move to newer component or prototype revisions.

### Prototype composition
A prototype stores attached component prototypes through the many-to-many revision-aware relationship between item prototypes and component prototypes.

When a prototype creates a new item:
1. a `GameItem` instance is created
2. each attached component prototype creates one runtime component instance
3. variable or stackable setup runs if applicable
4. skin overrides are applied if provided
5. on-load progs execute

## Save and Load Flow
### Loading prototypes
At boot, `FuturemudLoaders` loads:
1. item component prototypes
2. item prototypes
3. special auto-initialised item types
4. item skins

The ordering matters:
- component prototypes must exist before item prototypes
- special auto-initialisers such as `HoldableGameItemComponentProto.InitialiseItemType` run after item prototypes load

### Loading live items
When a live item is loaded:
- the `GameItem` is created from database data
- each stored component row is mapped back to its component proto and runtime component type
- component `FinaliseLoad()` hooks run after broader object availability is established
- `FinaliseLoad()` restores structural scaffolding only: references, pending ids, mount relationships, routed cable metadata, and similar non-live state
- after structural restoration completes, the world login pass logs in world-root items that are actually active in the world, while inventory-rooted item trees remain dormant until their owning body or character logs in
- `Login()` is the point where live runtime behaviour begins: power drawdown, heartbeats, signal subscriptions, timers, retries, ringing, and comparable active behaviour. Static item health is reconciled here from persisted wounds without retaining a recurring heartbeat; body-backed and overriding components retain their own health ticks.
- item-level late initialisation and effect restoration complete

### Saving live items
`GameItem.Save()` is responsible for item-level persistence such as:
- prototype revision references
- quality, material, ownership, morph progress, and position
- effect and magic data

Each component persists its own XML definition through `GameItemComponent.Save()` and `SaveToXml()`.

### Hospital payment items

The `BankPayment` component stores the account ID and remaining uses. The bank account separately stores the IDs of authorised items. An unlimited card starts with zero uses and the hospital leaves that counter alone. When a finite card spends its last use, the [booking transaction](../Economy/Economy_System_Runtime.md#hospital-security-and-integrity) saves the zero counter and removes the item's authorisation together. The game announces exhaustion and deletes the item after commit. A failed booking restores the counter and authorisation. If the server stops between commit and item removal, the remaining item cannot authorise another payment.

### Instance description overrides

`GameItems.OverrideSdesc` and `GameItems.OverrideDesc` are nullable text columns for an individual item's short and full descriptions. New and upgraded items default to null, retaining skin/prototype inheritance. Insert, save and load preserve nulls exactly; clearing an override writes null again. Updating a prototype or skin therefore still changes inherited text, while an explicit instance override remains in place.

Item copies and stack/commodity splits retain these overrides. Merge eligibility requires exact equality of both nullable values, so customised prose cannot be silently discarded by combining stacks. Overrides change the base descriptive text; they do not replace component decoration or perception effects.

### Durable legal ownership

Item ownership is a generic `(framework item type, id)` reference, separate from physical custody. The public `ItemOwnershipReference` value remains usable even when the owning entity is not currently resolved. Characters, clans, properties, estates, shops, and all live employment hosts can own items; clan templates cannot.

Ownership is copied through stack and commodity splits, deep copies, morphs, destroyed-item replacements, and component-driven spent-item replacements. Stackable items, commodities, and currency piles may merge only when both ownership references match, including both being unowned. Currency get, put, drop, and give operations likewise select coins from one ownership group and copy that reference to the reconstructed pile rather than consolidating differently titled money. Creation factories do not infer title from their loader argument; commands and subsystems assign ownership at the acquisition boundary where the recipient or commissioning host is known.

Opted-in spell creation also exposes an immutable `SpellCreationOrigin`, separate from this
legal owner reference and physical custody. Temporary native leaf items retain their source
and absolute expiry through title transfer, holding, wielding and containment. They refuse
ordinary copy, merge, split, replacement and prototype updates until those conversions have
a lifecycle adapter. Exact removal updates the custodian and deletes the owned row together;
foreign contents or uncertain persisted custody retain a recoverable hold. Permanent spell
output has no expiry and remains ordinary durable material. See
[Spell Owned Lifecycle](../Magic/Spell_Owned_Lifecycle.md#created-leaf-items) for the supported
component graph and restart guarantees.

## Update Behaviour
### Prototype update checks
`GameItemProto.CheckForComponentPrototypeUpdates()` updates a prototype if any attached component prototype has moved from current to revised or obsolete.

That process:
- swaps old component prototype references to the newest current revision
- updates the persisted mapping rows
- keeps the prototype definition aligned with the latest component prototype revisions

### Live item update checks
`GameItem.CheckPrototypeForUpdate()` updates live items when:
- the parent item prototype has been revised or obsoleted
- attached component membership has changed
- a component prototype revision has changed

It can:
- swap the item to a newer prototype revision
- create runtime components that newly exist on the prototype
- remove runtime components that no longer belong
- ask each runtime component to update itself to a newer prototype revision

The builder-facing `comp update` workflow exists to force these update passes across prototypes and items.

## Staff maintenance and canonical NPC retention

Founders use [server maintenance](../Core/Server_Maintenance.md) to preview, run and schedule bounded passes. `impdebug cleanupcorpses` still combines a corpse pass with guarded archival of creation-proven spell NPCs. The separate `ordinarynpcs` task follows the saved NPC template revision. Both archival paths check incoming physical references and retain identities for history. See [spell-owned lifecycle boundaries](../Magic/Spell_Owned_Lifecycle.md).

Corpse cleanup requires an exact loaded owner and body, a loose unpreserved item and matching saved evidence. Only a skeletal dead NPC or an obsolete corpse of a confirmed living owner qualifies. Recoverable equipment moves first. Unknown custody, unsupported attachments or a changed location preserve the remains. The [orphan report](../Core/Server_Maintenance.md#orphan-items-and-process-ownership) uses native item, component and process records to exclude known claims. It advances by scanned item ID. Use `maintenance report orphans` to page through the full set of candidate IDs for the current range. A component slot is evidence of possible custody and does not assign a new owner. Neither scan loads every offline player, and the report has no deletion action.

## Morphing, Destruction, and Replacement
### Morphing
Item prototypes can define morph behaviour:
- morph into another item after a timespan
- disappear after a timespan
- emit a morph emote

Morph timing is tracked on live items, and new items may preserve register values depending on prototype settings.

`IGameItemProto.MorphTargetId` is null for morph-to-nothing and identifies a positive
replacement target. Removal-authorized spell-owned remains preflight morphing before
loading a replacement, emitting output or transferring/activating items. Positive
replacement morphs hold until a verified transfer adapter exists; morph-to-nothing
uses the ordinary deletion path after foreign-custody conservation. See
[spell-owned retirement](../Magic/Spell_Owned_Lifecycle.md).

### Destroyed items
Item prototypes can also define a replacement prototype to load when the item is destroyed.

This allows patterns such as:
- intact item -> wreckage
- living body item -> corpse-style remains
- powered machine -> broken shell

### Component participation
Components can influence these transitions through:
- `HandleDieOrMorph`
- `SwapInPlace`
- `Take`
- `AffectsLocationOnDestruction`
- `ComponentDieOrder`

Container-style components are a good example: they often need to decide what happens to contents or locks when the parent item morphs or dies.

Read-only generated remains components such as `Corpse` and `Bodypart` now also pin themselves to the source body that created them.
- they still remember the originating character for identity-facing workflows such as resurrection, morgue ownership, and FutureProg lookups
- they also persist the specific source `Body` id so anatomy, inventory, carried implants, wound routing, and surgery compatibility continue to reflect the form that actually died or was severed
- later character form switches must not cause old corpses or severed parts to silently change shape, wearability, butchery yields, or transplant eligibility

On reload, a positive source body ID is read exactly, including legacy remains whose
form mappings were pruned before retirement records existed. This read rejects known
foreign bodies and non-final corpses pointing at a current or embodied body; cached
references receive the same checks. A living owner's severed part and a final-death
corpse may retain their owner's exact current body. Reading supplies no cleanup authority
or new ownership metadata and never substitutes a different body for a positive ID.

Unresolved remains keep that ID and show an unidentifiable corpse or part. Missing anatomy
contributes zero weight, buoyancy and edible mass, while known part contents still count
and release normally. Corpse illumination and damage/wound delegates remain safe.
Anatomy-dependent butchery, skinning, surgery and resurrection refuse the unresolved body;
staff final-corpse cleanup skips it. Corpse-target surgery additionally requires the
resolved owner's body to match the exact corpse body. Release leaves the survivor's inventory intact and
continues to require independently proven authority before deleting a retired body.

Runtime consumers treat unresolved anatomy as a supported remains state. Exposure refresh
and registration keep ordinary item tracking while omitting the missing body registration.
Eating and item/currency gifting refuse before nutrition, events or inventory transfers.
The shared physical-body target helper rejects unresolved corpses before staff commands can
take a held implant. Corpse-backed actor targeting, dressing and resurrection require a
resolved final corpse whose body matches the owner's current body; independently visible
actors and physical operations on other resolved bodies remain available. Global staff
resurrection and arena cleanup scans skip missing-owner corpses safely.

Persisted severed-part wounds can still be inspected without their original body or owner.
Descriptions do not borrow a surviving owner's activity, and admin treatment indicators
read only the exact part body when it resolves. Inspection preserves stored bleeding state.

Newly detached local infections follow the exact severed item across saves. Wound-linked
infections use the wound's existing ownership. Surgery validates the transfer before
consuming the item. Discarding it removes only the infections it still owns. See the
[severed bodypart lifecycle](../Health/Health_Adjacencies_and_Items.md#severed-bodyparts).

## Real Example: Container
`ContainerGameItemComponentProto` is a representative example of a typical editable component proto:
- stores builder-editable values like weight limit, max size, transparency, and preposition
- loads and saves its configuration as XML
- registers itself with `GameItemComponentManager`
- exposes type help and component-specific builder help
- creates and loads the runtime `ContainerGameItemComponent`

`ContainerGameItemComponent` then provides runtime behaviour by implementing `IContainer`, `IOpenable`, and `ILockable`.

It demonstrates several common component patterns:
- internal runtime state layered on top of a proto definition
- description decoration
- handling contained child items
- weight and buoyancy contribution
- destruction and morph transfer logic
- `Copy(...)` support for deep-copy item creation

## Real Example: Media Storage and Answering Machine
`MediaStorageMediumGameItemComponent` plus `AnsweringMachineGameItemComponent` is the current reference for a mixed media-and-telecom subsystem.

`MediaStorageMediumGameItemComponentProto` authors format key, audio/video capability, and duration capacity. The runtime medium component owns:
- write-protect state
- named immutable recording references
- used and remaining duration calculations
- database-backed recording-reference lifetime rather than recording XML

`AnsweringMachineGameItemComponentProto` authors:
- power draw while switched on
- default ring emote and ring setting
- the transmit premote used for live speech relays
- default rings before auto-answer
- connector shapes for upstream and downstream telephone-line chaining

The answering-machine runtime component then owns:
- number ownership or delegation to an upstream outlet
- live ringing, call participation, and auto-answer timing
- scheduled greeting playback, beep emission, and caller-message recording
- a one-slot compatible-audio-medium container workflow
- `ISelectable` commands for `on`, `off`, `rings`, `greeting ...`, `messages play`, `message <index>`, and `erase ...`
- recursive discovery of downstream handsets so a human pickup on an extension can displace the machine from the live call

The answering machine writes typed spoken-language packets through the common recording service and reconstructs its telephone greeting/message playback from those packets. The pre-A/V `Tape` component was intentionally retired without XML migration; recreate development prototypes with `MediaStorageMedium`.

## Special Cases
### Read-only or auto-initialised component types
Not every component type behaves like a normal editable component proto.

`HoldableGameItemComponentProto` is a key example:
- it is read-only
- it is auto-initialised through a static `InitialiseItemType`
- it is used as an always-available foundational capability when configured by world settings

`StableTicketGameItemComponentProto` is a stricter singleton example:
- it is auto-created by `InitialiseItemType(IFuturemud)` when missing
- it registers only the database loader, not a builder loader
- it is read-only and prevents manual loading
- its generated item prototype is read-only
- live ticket components persist the stable stay id, the ticket item id, and a random token so copied or stale tickets are invalid without needing to delete the physical item

When documenting or extending the system, treat these as framework-level special cases rather than normal builder-authored component content.

## Practical Guidance
- Reach for interfaces in `FutureMUDLibrary` first. Runtime systems should usually depend on `IContainer`, `IReadable`, `ITransmit`, and similar interfaces.
- Treat `GameItem` as the composition shell, not the place to add every feature directly.
- Put configuration on the component proto and runtime state on the component.
- Expect update, morph, and destruction flows to matter for any non-trivial item behaviour.

## Runtime Integration: Mechanical Trap Components

Mechanical traps bind ordinary live `IGameItem` instances to tagged trigger and payload requirements. The deployed saving effect persists item IDs, roles, spent-recovery chances, and quality weights in its existing effect XML. It recreates a non-saving `INoGetEffect` reservation on initialisation/login and removes that reservation when the trap is dismantled or deleted. Before installation, a held item anchor joins the distinct inventory-plan placement set even when it is not a component. This makes normal drop feasibility and custody rules apply to the anchor while only template-matched items receive component bindings. This avoids a second item type or relational ownership table while ensuring an installed wire, charge, signal device, reservoir, or dual-role bear trap cannot be picked up independently.

Cell-owned trap effects are parsed with their cells but defer item-dependent runtime initialisation until the startup world-item pass has completed. This is required because cells precede item groups and prototypes in the established boot dependency graph. The post-world-item trap pass then restores interrupted-resolution state, trigger subscriptions, and component reservations before NPCs load or gameplay begins; unrelated cell effects retain their existing load timing.

The trap effect is the lifecycle owner. Safe dismantling releases every extant component. Spent dismantling makes one recovery decision per distinct item even when that item satisfies two requirements, and failed recovery calls the ordinary item deletion path. If a spent trap has no component with any recovery opportunity, it removes its effect and deletes zero-chance remnants after the last delayed payload. A trap installed on a transient exit is the intentional destructive exception: if that logical exit disappears, the trap cancels its pending lifecycle effects, releases reservations, and deletes every distinct surviving installed component rather than restoring it to a cell. Replacing the runtime exit with the same stable key and endpoint cells merely rebinds the trap and preserves the items. Item quality remains the standard live `IGameItem.Quality`; trap calculations read it through configured requirement weights rather than duplicating quality state.

## Runtime Integration: Thermal Sources

Environmental exposure treats an item surface as a material-bearing contact target. Its bounded size-derived area, liquid/gas/thermal transmission and retained inward-soak rate are independent of reaction susceptibility. Items with destroyable health can receive routed deterioration; a material alone does not make an item damageable. Open containers transmit contact to contents, closed containers use route-specific transmission, and owned vessel contents can react with the vessel interior. Retained contamination continues to be processed while enclosed. See [Environmental Exposure Design](../Environment/Environmental_Exposure_Design.md).
Thermal-source components now integrate with room temperature through `IProduceHeat`.

`IProduceHeat` exposes:
- `CurrentAmbientHeat` for signed room-wide ambient contribution
- `CurrentHeat(Proximity proximity)` for signed target-specific proximity contribution

`Cell.CurrentTemperature(...)` now layers thermal-source output on top of the pre-existing weather and environmental-effect calculation:
- sheltered indoor cells (`Indoors`, `IndoorsWithWindows`, `IndoorsNoLight`) apply 100% of ambient thermal output
- `IndoorsClimateExposed` applies 50% of ambient thermal output
- outdoor cells apply no ambient thermal output
- target-specific proximity output always applies, regardless of room type

The runtime aggregation walks:
- room items, including deep contained items
- characters' external items, including deep contained items on those externals

This means a carried brazier, a lit crafted fire, or a connected heater can all participate in temperature calculation without needing bespoke cell-side registrations.

The current thermal-source component families use a shared authored thermal profile but different activation models:
- electric sources are active only when switched on and currently powered through `IConsumePower`
- fuel-fed sources are active only when switched on and still connected to a valid fuel source of the authored medium and fuel type
- consumable sources auto-start and remain active until their burn timer expires
- solid-fuel sources stay active while switched on and while they still have queued valid fuel items to burn

## Runtime Integration: Historical Equipment

`LockingCashRegister` combines `IContainer`, `ISelectable`, `IOpenable`, `ILockable`, and `ILock` in one component. It retains cash-register employee, currency, crime, and till-selection behavior. A locked drawer cannot be opened through the `nosale` selection path; built-in and installed lock state is saved in component XML.

Standard containers apply prototype tag rules before size and weight admission. Blocked tags win, an empty allowed list is unrestricted, and `IGameItem.IsA` permits descendant tags to satisfy an allowed ancestor.

`IMusketCartridge` extends ordinary ammunition with a nullable measured powder mass and an included-wad flag. Missing powder mass means the legacy weapon-defined charge; missing wad data means `true`. Muskets validate ammunition type, grade, bore, and any explicit charge before loading.

Musket attachments have distinct persisted bayonet, ramrod, cleaning-rod, and sight slots. The ramrod and cleaning rod must be `Beltable` items carrying the weapon's configured functional tag. Loading detaches an attached tool only for the drill and restores it to the same musket afterwards; loose tools return to their prior location. `IBayonetAttachment` supplies style and bore compatibility. Plug styles block firing; socket and sword styles do not. While attached, the firearm delegates melee weapon type to the bayonet item's existing `IMeleeWeapon`.

Crossbows may author a required spanning-tool tag. The inventory plan must acquire a matching tool before readying, while ready delays and stamina remain properties of the ranged weapon type. `IsReadied` is runtime XML state and defaults to false for legacy component definitions.

## Runtime Integration: Instruments and Military Standards

An active `Instrument` performance is a non-saving, character-exclusive effect. A character must stop the current performance before starting another instrument. Its initial check outcome is retained for hook consumers; output occurs immediately and every authored interval, and stamina is drained at admission and on each tick. Movement, melee engagement, item loss, invalid posture, incapacity, exhaustion, deletion, quit, or logout ends it. Audible propagation uses `IRoom.HandleAudioEcho` and does not create alert events.

Physical hand requirements use functioning `IWield` body locations rather than `IGrab` inventory locations. This distinction matters for inventory-model bodies, whose carried items share one non-unary grab location while their physical hands remain separate wielding locations. A location occupied by the item being used still counts toward that item's requirement; a location occupied by another item or disabled by injury does not. Ranged readying, ammunition manipulation, instruments, and signal instruments all use this shared rule.

`SignalInstrument` shares the same physical-use and skill rules. A per-character, per-item cooldown effect prevents repeated calls. Failed calls use neutral garbled audio and suppress `OnSignalProg`.

The Boolean FutureProg function `soundsignal(performer, instrument, pattern)` attempts one ordinary signal on the specified item. Use it from a conditional item command hook so a staged trigger and a character at the instrument share the same checks. It requires a stationary performer outside combat who can manipulate the item. The component still checks the pattern, use mode, available hands, authority, cooldown and stamina. A failed attempt can cost stamina and produce an audible failure even though the function returns false.

`MilitaryStandard` instance XML stores optional identity/design/association overrides, planted state, custody, and capture count. Copies retain identity overrides but reset planted state and capture history. Durable ownership remains on the item: an authorised carrier produces `Friendly` custody, an unauthorised carrier produces one `Captured` transition and count increment, and hostile-to-hostile transfers do not increment again. An authorised recovery returns the state to `Friendly`; dropping or planting preserves custody.

## Hospital IV Lifecycle Integrity

Hospital IV workflows persist the currently connected container id and every used container id in their employment operational payload. Completion, failure, and cancellation resolve those ids through the request's assigned worker and return only disconnected, tracked IV containers. No ambient theatre, contained, held, or cancelling-player item is inferred to be workflow-owned merely because it is IV-capable.

## Restaurant Container Runtime

Restaurant preparation does not clone a conceptual "dish" into a player inventory. It removes a real stock item or receives a real configured craft output, moves it through the restaurant kitchen, optionally opens it, and then inserts it into real containers. When an NPC works in the kitchen, it first draws matching reusable plates, inner packaging, or bags from their configured physical stores; the runtime creates a new item only when no reusable stored item is available. `CraftAndPlate` creates a serving-container parent; takeaway may add a per-menu inner container and then a restaurant-wide outer bag. The order retains persistent records for product, plate, package, and bag ids, with the outermost layer selected for delivery. Compatible ready takeaway roots for one recipient are assigned across the mathematically fewest outer bags that can contain them, rather than receiving a bag per item. A dine-in server gets that outermost item, physically carries it to the registered table, silently performs the native placement, and emits the service emote instead of silently granting it to the diner. The diner can therefore use ordinary `eat ... from <plate> on <table>` handling, and the later server cleanup retrieves empty persisted serving-container ids together, bundles compatible items for transport, and unbundles them into servingware storage. If storage cannot accept them, the items land on the kitchen floor. This preserves ordinary deep-item traversal and leaves a recoverable audit trail if a container is missing, destroyed, or cannot accept the item.

## Containment-Aware Time Rates

`IItemTimeRateModifier` supplies optional multipliers for prepared-food freshness, perishable-liquid freshness, biological decay, opted-in morphing, and surface-liquid drying. Resolution walks outward through `ContainedIn`; the nearest component that supports the requested rate wins for the entire descendant tree. Containers without a provider are transparent, unsupported rate types remain at `1.0`, `0.0` pauses a process, and values above `1.0` accelerate it. `IPackageFreshnessModifier` is the minimal future logistics contract: it declares whether protection is active and whether the package has been irreversibly opened, without supplying a package component in this gate.

Environment boundaries rebase elapsed state before and after containment, open/close, power, or switch changes. Prepared food persists effective age and its last resolution time while retaining the legacy `created` value. Corpses and severed body parts multiply their ordinary minute decay by the biological rate. Item morphing uses the rate only when the prototype's `RefrigerationSensitive` flag is enabled; effective remaining time survives pauses, save/load, and container changes. A non-finite legacy rate pauses the process. If a positive rate produces a wait outside `TimeSpan` or the remaining `DateTime` range, morph scheduling also pauses with cached progress intact until a subsequent environment change makes the wait representable. Effective elapsed-time conversions saturate rather than wrapping on overflow. Ordinary representable morph timers are unchanged.

Refrigerators modify prepared-food freshness, perishable-liquid freshness, biological decay, and opted-in morphs. A configured liquid instance retains its original identity, effective age, last UTC resolution and irreversible Fresh/Stale/Spoiled stage; consumption and presentation use the configured effective result liquid. Splits and copies retain state, same-origin merges weight age by volume without improving either reached stage, and unlike origins age independently. Legacy instance XML loads fresh at load time. Grid projections do not age the supplier mixture a second time. Dryers modify only surface-liquid drying and are active only while powered, switched on, and closed. Implant refrigerators use implant power and function factor. These providers affect nested descendants but never the provider item itself.

`PowerBank` combines power consumption and production around persisted internal watt-hours. Input power charges storage subject to the input limit and efficiency; output consumers always discharge storage subject to the output limit, including while charging. Depletion cuts output consumers and later charge recovery offers power again. Input and output connector sets are directional and live connections use the existing connectable restoration lifecycle.

## Optional psychometric history

Item custody and direct magic/violence impressions use a lazy `PsychometricHistoryEffect`. `EnablePsychometricImpressions` defaults false and gates recording and all gameplay reading, including authored clues. Effective container custody follows completed inventory transfers. Splits copy history; differing merges mark mixed provenance. No nearby ambient events are copied onto items. See [Psychic Powers, Impressions and Witness Memory](../Magic/Psychic_Powers_Impressions_and_Witness_Memory.md) for storage bounds and disabled-interval semantics.


## Magical substance integration

Liquid-instance XML preserves magical lot and charge state through splits, mixing and transfer. Substance exposure parents own persistent spell children and use the retained surface-liquid state for maintained oils. See [Magical Substances](../Magic/Magical_Substances.md).

Discrete power requests retain watts as the instantaneous load. The legacy one-argument `IProducePower.DrawdownSpike(wattage)` contract represents an instantaneous spike and remains suitable for continuous producers. Consumers whose operation has a measurable duration use the duration-aware overload instead. Finite stores such as `BatteryPowered` and `PowerBank` convert watts multiplied by elapsed hours into watt-hours for availability checks and debit, while continuous producers validate the same watt load without inventing stored-energy accounting. `PowerTool` uses this duration-aware path for both preflight and consumption, so a tool rated in watts no longer passes watt-seconds into an API whose argument is watts.

Direct forwarding supplies, sockets, feeders and implant power proxies preserve both watts and duration when delegating to their upstream producer. A chain leading to a finite bank therefore checks and debits the full operation's watt-hours and preserves upstream refusal when stored energy is insufficient. Electrical/telecommunications grid allocation retains its existing grid contract.


## Pending state during spell-owned custody evacuation

The bounded native evacuation transaction retains pending full-save state separately from
physical custody. Each captured item save, including direct `SaveMagic`, records resource,
surface-liquid, effect, hook and position flags before consuming them. Provider rollback
restores custody and rearms those flags while keeping current resource debits and other live
values. Component saves persist whole definitions; their dirty participation is restored too.
Rollback explicitly requeues missing participants without aborting save queues. A callback
cannot flush global queues inside this transaction. An ordinary flush after refusal persists
both the original custody and the pending values; independent native reload qualifies that
behavior. Other native adapters and installed-world acceptance remain separate gates. See
[Spell-owned lifecycle](../Magic/Spell_Owned_Lifecycle.md).


## Created food and wearable-light persistence

Spell-created melee weapons can request primary-hand placement. The casting service scouts a grade-bound invocation material plan, retaining legacy runtime material filters. Persisted direct carried/rank constraints are checked before payment and immediately before consumption. Native placement checks the exact dominant wield location and capacity, then verifies direct body custody after both Get and Wield callbacks. A callback redirect is a paid recoverable failure, not authority to add a conflicting wield record. The exact lifecycle claim remains available for normal reconciliation and expiry; foreign containers and siblings are not owned outputs.

The spell-owned leaf boundary admits unscripted native Food and Wearable+ProgLight graphs in addition to plain weapons. Food XML retains fractional or exhausted remaining bites; loading zero does not delete an incomplete parent. Failed/held consumption deletion retains a dirty zero remainder and native eating refuses it, preventing restored portions or duplicate nutrition. Explicit needs fulfilment queues the owning Character, whose row stores active nutrition/hydration, alongside Body changes.

Created lights persist Lit=true before publication and enter actual worn inventory through a configured profile. Character illumination includes their native external-item light. Wear-profile IDs, lit state and raw food remainders participate in normal saves and bounded removal rollback. Exact expiry removes the owned food/light and its components while retaining foreign gear, containers, contents and active player state. Ordinary permanent food still uses normal consumption deletion.

Container-only liquid creation initializes an empty mixture or merges into its existing instance graph, capacity-clamped and subject to an explicit allowed-liquid recipe. It does not replace the foreign container or silently convert its prior mixture. The generated liquid has no spell expiry; ordinary drinking, transfer and instance XML conserve subsequent amounts.

Create Item lifecycle output pools are editable using output <grade 1-7> <prototype> ...|none. Each grade pool contains 1-32 distinct approved plain-item prototypes, all validated before payment. A casting copy retains one sampled prototype through its preparation/application. The permanent <grade> switch controls lifetime independently from the selected pool. Pools cannot bypass worn-light or count-grade admission. eligibility <boolean(character) prog>|none and lifetimemultiplier <number(character) prog>|none configure environment admission and a finite positive lifetime multiplier; malformed persisted policy retains its original editable XML and refuses casting.

Consumed material plan grade <number> <grade 1-7>|all is persisted, displayed and bound on an invocation copy. Other grades omit that requirement without deleting materials; runtime selectors are preserved. Missing grade-dependent tags keep their original ID and refuse before payment and consumption, preventing null-tag wildcard consumption. The existing legacy/custom plan path remains unchanged when no grade selection exists. Temporary weapons refuse salvage; permanent staff remains ordinary salvage-eligible material. Exact expiry/restart conserves foreign bag, permanent staff and sibling goods; source/native qualification limits are recorded in Armageddon_FlameKnife_Stock_Verification.json.

## Sand Knife owned outputs

Sand Knife owns one item per paid invocation, keeping selected grade, prototype, caster provenance and an absolute deadline for temporary grades1-6. Mon consumes a directly carried Creation component and produces ordinary permanent material with no deadline. Native Get followed by explicit Wield is qualified with persisted piercing wounds. Wielded expiry and fresh-process foreign-container reconciliation remove only the exact owned temporary leaf; foreign bag, permanent staff and sibling goods survive. One random permanent pool outcome is qualified; every outcome, charged payload, ordinary combat selection/defence, arbitrary callback fault, full boot and concurrency remain separate gates.

## Prepared native container adoption

Cell.Extract removes native cell membership while retaining the direct location pointer for removal listeners. Container.Put accepts that exact already-extracted native source as well as an ordinarily detached item. It captures the source cell, layer and route position, then rechecks membership and all direct body/container/belt claims after callbacks and executable authority validation. The containment commit clears the stale source position together with destination membership. A callback that reacquires, relocates, deletes or claims the item wins. Global component detachment checks retain their stricter contract.

Children of a held or worn container inherit its body; inherited InInventoryOf is not a competing direct body claim. Container cleanup checks holdable/wearable/prosthetic/implant claims instead, preserving the exact child membership and ContainerId. Ordinary merging retains the existing survivor and consumes an unclaimed absorbed source. The bounded checkpoint qualifies native floor and held bags with exact currency maps, absorbed-row deletion, container XML and independent fresh-process reconstruction; broader noncurrency prepared-inventory merge conservation remains a separate open gate.

## Ordinary floor Get stack completion

Nonpositive stack quantities are never eligible for pickup or merging, including an omitted pickup quantity. A conserved empty source retained after a callback or refused cleanup therefore cannot be picked up again to trigger a committed-merge exception. A legitimate later refill restores eligibility.

Floor Get into a compatible held native stack commits the source debit and survivor credit before description, shop and deletion callbacks. It returns and publishes inventory events for the live survivor. Absorbed-source final deletion requires an unchanged empty source with exact native Stackable/Holdable leaf components, also permitting exact quiescent native ammunition on both participants. Callback refill, title/custody changes and unknown structural components preserve that source. Only a positive unclaimed remnant returns to the captured floor/layer/route point. An empty remnant retains its component graph detached from provisional hand custody, without returning to the floor; component-unload recovery also excludes empty stacks. Independently established callback custody remains intact. Stored nonpositive stacks cannot be retrieved, selected as merge participants, or exposed through local item targets or target projections. The conserved component quantities persist before absorbed native teardown, so a provider DELETE refusal leaves a coherent detached zero source available for later deletion rather than restoring duplicated units. Original-order reentrant operations retain ordinary authority checks after expiry.

The bounded [stack checkpoint](../Armageddon/Magic/Verification/Stack_Merge_Checkpoint.md) qualifies ordinary whole floor stacks, including an actual ordered parser and fresh native persistence reconstruction. Container Get and Give now share conserved native leaf-stack completion and publish the live survivor. Before detachment they retain exact source quantity/holder/component membership and recheck native permission plus pure participant facts after the final executable authority callback. Container ancestry is captured in two passes; all direct edges are validated before recursive effective facts. Give preserves its body/corpse permission overload and pins the original receiver actor/body and reach facts. Independent relocation, refill or ancestor closure wins. See [checkpoint17](../Armageddon/Magic/Verification/Custody_Merge_Checkpoint.md). Component Unload and other public Merge callers still require their separate result/component contracts and qualification.

Absorbed floor-stack deletion owns an independent required-write database scope. A refused DELETE cannot remain pending in an outer caller and destroy a later independent refill. Successful deletion evicts only the exact source row and its directly tracked FK graph from the restored caller, preventing cached native reload of the deleted source while retaining unrelated entries. The [caller-context correction](../Armageddon/Magic/Verification/Stack_Context_Checkpoint.md) qualifies both paths, exact stored custody before native placement, and observer counts through ordinary retry.


## Internal-magazine post-detach recovery

Native Unload and Ready ejection enclose exact slot detachment and receipt in captured floor recovery. Clearing the owner slot marks its component dirty before containment notifications. Body exact title/quantity/component validation runs inside its recovery boundary, so changed detached value is conserved at the original safe point. Recovery applies only to an unclaimed detached item; current independent hand, container, belt or spatial custody wins. A secondary recovery exception preserves the original gameplay exception, while an otherwise failing recovery propagates normally. A failed floor-membership observer can leave a captured floor pointer requiring an explicit independent membership retry; automatic recovery through a failing observer is not promised. See [bounded gameplay and cold persistence qualification](../Armageddon/Magic/Verification/Ammo_Detach_Recovery_Checkpoint.md).


## Opt-in hostile firearm admission

FirearmBaseGameItemComponent notifies opted-in physical recipient/body effects after exact accepted-round admission and before shot commitment, then validates captured ammunition and participants again. Empty triggers emit nothing. Independent admission-callback chamber replacement preserves both accepted and replacement ammunition and refuses stale shot work. Operation identity is shared with its executing ranged move and separate from independent countershots. See [bounded caller scope and qualification](../Armageddon/Magic/Emotional_Combat_Hooks.md); other ranged component families require their own receipts.


## Optional wearable fitting

`EnableWearableSizing` defaults to false. Each Wearable prototype independently opts in through `Sizing` XML and the `sizing` builder options. Existing prototypes and empty instance XML preserve their previous universal wear behaviour. A prototype selects first-wear or fixed fitting, an initial fit, measurement tolerances (default 15% height and 30% weight), and optionally a character-to-number scalar sizing prog. Scalar tolerance is `floor(character size / divisor) + flat`, default divisor 20 and flat 1.

Each Wearable instance stores an immutable `WearableFit` in its component XML: Unfitted, Universal, Measurements (native base height/weight), or Scalar. The legacy `WearableSizes` table is not allocated per garment. Measurements identify a fit, never a character owner. The existing body/profile/layer checks still apply. Fitting checks do not change the garment; only the committed ordinary wear action captures first-wear measurements. Inventory restoration does not bind an unfitted garment, nor do look, evaluate, outfit planning or shop previews. Disabling the feature suspends enforcement and automatic capture while retaining saved fits. Existing worn garments are not stripped if dimensions change.

Copies preserve their fitting snapshot. Morphs carry fitting forward only when both Wearable prototypes agree on sizing enablement and scalar sizing prog identity; an incompatible replacement keeps its authored initial fit. Prototype revisions do not erase existing instance fitting.


An explicit unfitted state supplied through a load string, prog or staff command binds on the next successful ordinary wear, including when the prototype normally creates fixed-size garments. Universal fitting remains a separate permanent exception. Prepared liquid containers also advertise their prepared-publication prototype marker, alongside their ordinary liquid-container capability.


## Opt-in item interaction and retirement policies

Item Permissions and Transient Item prototypes advertise aggregate capability markers. Multiple policies can coexist on one item: all permission components must permit an interaction, and any matching retirement policy can retire the item. Their source-specific stock profiles remain dependency-bound to the finished item's authored policy rather than generic placeholder stock.

`Item Permissions` leaves Holdable, Wearable and Wieldable capabilities intact. Its saved per-instance mask independently restricts Pickup, Drop, Give, Put, Sheathe, RoomListing and OneHandedWield. Existing items without this component retain their behaviour. Pickup restrictions govern retrieval from the ground/containers; direct handovers and regripping already held goods remain distinct. Drop and Give restrictions do not imply a Put restriction. Ordinary room/group/scan listings honour RoomListing; explicit keyword targeting and inventory inspection do not hide the item.

Builders use `itempermissions`, `restrict <interaction>`, `attemptprog <boolean(character,item) prog|none>` and `attemptonce`. An actual, visible, reachable ordinary pickup invokes the callback; true continues and false aborts. Feasibility queries do not execute it. The one-shot state is saved and copied with the component. Invalid callback references refuse pickup without consuming that state. Silent authored loading does not execute callbacks. Initial Outfit Template materialisation explicitly bypasses pickup and sheathing restrictions while retaining other native fit, capacity and anatomical checks. `setitempermission(item, interaction, permitted)` changes the saved instance mask.

`Transient Item` is optional lifecycle retirement, independent of timed morphs. New instances survive creation; configured database-restored instances retire during finalisation, and inventory items can retire on logout. Builders toggle `reload`, `logout`, or `trigger <BulkDrop|EtherealTransition|TransientBodyDeath|HostBodyChange>`; `plane <name|id|any>` limits ethereal-transition disposal to a destination plane. Only `drop all` invokes BulkDrop. Non-propagating planar inventory ejection invokes EtherealTransition on eligible carried roots, excluding worn/wielded equipment. `retirecarrieditems(character, trigger)` exposes the two explicit supernatural disposal events to content; ordinary deaths and general body changes do not call it. Deletion retains native custody safeguards. Load/logout enumerators snapshot item memberships before retirement-capable callbacks.

`applyitempresentationeffect(item, "glow"|"hum"|"magic")` installs saved, non-stacking intrinsic effects. Glow is descriptive and supplies no illumination; hum uses native local hearing, including deafness, without cross-room sound propagation. Carried humming equipment also aggregates in character appearance: two strength points per item, one for covered worn items, one audible level per five points, capped at four. Magic is detectable intrinsic classification without a fabricated spell parent; `clearitemmagicaura(item)` removes that classification without dispelling other effects.

`adddetectionvisibilityeffect(item, senses, planeId)` adds a saved visual detection requirement. Any configured sense, or presence on the optional plane, reveals the item through the ordinary perception pipeline. This does not change physical planar presence, light, reach, containers or permission to handle it. Independent detection requirements compose rather than overwrite one another.

`Item Permissions` can additionally carry a cleansable curse. Builders toggle `curse` and designate the configured restrictions removable with that curse using `curserestrict <interaction>`. This designation does not itself add a restriction. Both settings default to disabled/empty for older prototypes. `ICurseRemovableItem.RemoveCurse` releases only that component's designated restrictions, marks its curse removed and persists/copies the result. Independent components and other restrictions remain authoritative. A later explicitly added restriction is not silently classified as another curse. Stacks with different permission overrides, cleansing state or one-shot callback state cannot merge; equivalent state remains mergeable.


`ItemPickupHazard` is a saved, owner-agnostic HP/stun pickup effect, separate from permission components and feasibility queries. Its optional immunity prog must return a valid boolean for `(character,item)`. It persists spent state and copies that state through native item copy/split. A custody change, removed effect or nested discharge during the immunity callback cannot cause a second discharge. Explicit casting may rearm a spent item; onload preserves its marker.

`addetherealitemaffinity(item, planeId, ready, visible)` installs saved affinity once, preserving dispelled state. Ethereal visibility uses native detection/plane presence without changing physical interaction. Optional planar inventory retention uses readiness; it does not change carrying or transition defaults. Intrinsic presentation, visibility, affinity and glyph effects expose grade-gated dispelling. Cleansed source initial flags are guarded against recreation on reload by saved, copyable initialization markers.


`initialiseitemonce(item, key)` records a stable key in a saved `ItemInitialisation` effect and returns true only on its first use. Keys follow native item copies/splits and block merging with differently initialized items. This lets content guard initial onload setup without reapplying removed effects after a reload or copy. It does not prevent explicit later enchantment.
