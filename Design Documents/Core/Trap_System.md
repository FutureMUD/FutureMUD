# Trap System

Item-anchored proximity traps re-register their receiver on login after the anchor has been placed in the world. This restores detection for saved webs loaded before item placement; repeated login replaces the previous registration and does not replay capture events.

Trap trigger and payload delays accept both XML Schema durations (for example `PT0S`) and invariant .NET time spans (for example `00:00:00`). Seeded templates use the invariant representation. This compatibility is significant for explosive exit traps: an invalid negative sentinel prevents payload resolution, while a valid zero delay detonates synchronously during exit traversal.

## Purpose and scope

FutureMUD traps are persistent combinations of one or more triggers and ordered payloads. They are not a new item type. A trap is a saving effect anchored to an existing perceivable, which permits physical traps, prepared spells, and natural hazards to share runtime, persistence, visibility, law, and FutureProg surfaces.

Version 1 uses a gated domain model:

| Domain | Anchor | Intended fiction | Prohibited v1 hybrid |
|---|---|---|---|
| Mechanical | Item or cell | Tripwires, pressure plates, trapped containers, bear traps, automation | Mechanical template plus magical payload |
| Magical | Item, cell, or exit side | Glyphs, wards, delayed spell effects | Spell template plus mechanical payload |
| Natural | Cell, item, or NPC-created anchor | Spider webs, burrow snares, environmental hazards | Natural template plus foreign payload |

An item may anchor a magical or natural trap, but its template still has exactly one domain. This avoids ambiguous costs, detection rules, law attribution, and builder support. Cross-domain combinations can be introduced later as a deliberate composite feature.

## Domain-composition decision

Fully arbitrary trigger/payload mixing was considered. Its advantage is maximum combinatorial freedom: a magical sensor could detonate a physical charge, and a natural web could emit an automation signal. It would, however, make resource consumption, magical counterplay, ownership, crime attribution, search language, and seeder examples depend on an implicit priority order between domains.

Version 1 therefore permits broad reuse within a domain but gates combinations at template validation. Generic effects such as damage, liquid, gas, restraint, and FutureProg payloads remain usable by all domains; mechanical detonation/signal payloads stay mechanical and prepared-spell payloads stay magical. This gives builders expressive multi-trigger, multi-payload traps without silently creating cross-domain hybrids. A future composite template can make hybrid cost, detection, and legal rules explicit instead of inferring them from its modules.

## Deployment recommendations

Mechanical traps use existing items and cells rather than a Trap game-item component. Every mechanical template declares at least one tagged trigger component and one tagged payload component. A single requirement may be both roles, and one item carrying two applicable tags may satisfy separate trigger and payload requirements; this is the bear-trap case. The requirement also configures spent recovery chance and quality weight. IDetonatable and existing automation components are still required for detonation and owner-routed signal payloads. A character may install parts they are holding or loose parts in the current cell; held/wielded matches are selected before room matches. Every selected part must pass the normal manipulation/access gate, held parts must also be removable from the character's inventory, and both checks are repeated when timed setup completes. If the trap's item anchor is held, it joins the distinct placement set even when it is not a matched component, so the same inventory plan validates and drops the anchor before installation. Only the template-matched items are bound as components. Successful placement extracts non-anchor components from their former inventory or cell collection and gives their reservation effect the trap anchor as an effective spatial host. They therefore cease to be loose targetable objects while their effective `Location`, `TrueLocations`, layer, and RouteCell position continue to resolve through the trap for explosions, signals, and other spatial behavior; the component remains its own `LocationLevelPerceivable` so layer-sensitive payload code uses that effective context. The captured install layer and RouteCell coordinate are persisted with the trap binding so this remains stable across reboot. Removal normally restores extant components at the captured anchor position before releasing their reservations. Contained items, worn items, and items in another character's inventory are not eligible. This keeps crafting free to produce ordinary physical items while making the actual parts, their quality, their authorization, and their fate explicit.

Magical traps are authored as magical templates, then placed by the createtrap/placetrap magic spell effect. An `exit` spell trigger creates the trap on the selected origin-side exit binding, rather than on the underlying shared exit object, so it responds only to traversal in that direction. Their payload can resolve another prepared spell. removetrap/dispeltrap is the corresponding magical countermeasure. This keeps casting costs with placement and makes dispelling a clear, configurable interaction rather than an item-only disarm exception.

Natural hazards use the same template/effect model. NaturalTrap AI gives an NPC a current natural template plus enabled/site FutureProgs; on its minute tick it anchors a proximity hazard to that NPC and other hazards to the suitable current cell. FutureProg createtrap is the complementary option for scripted world events. These approaches are preferred to a special spider-web object because they preserve the same detection, persistence, layer, restraint, and payload rules as all other traps.

## Runtime model

ITrapTemplate is a revisable, approved definition stored in TrapTemplates. Its XML definition contains source domain; OR-combined triggers; ordered payloads with independent delay and target selector; tagged physical component requirements; charges, cooldown, lifecycle, disarm policy, optional lifespan; setup/disarm/recovery action times; an optional character knowledge FutureProg; and named module parameters. A missing knowledge prog means everyone knows the template. The prog must return boolean and accept one character. Non-mechanical templates must not declare physical requirements.

TrapEffect is a saving effect on an IRoom, IGameItem, or character/NPC anchor. It pins template ID and revision, creator ID, state, charges, a stable instance GUID, and the IDs/roles/recovery settings of matched component items. Exit traps are always owned by the origin cell and persist the exit ID and origin-side cell ID separately from any door or component. Permanent exits continue to match by their stable positive ID. Transient exits additionally implement `ITransientExit` and expose a namespaced stable key: spell-portal instance GUIDs, portal-network/link IDs, vehicle/compartment-link IDs, and docking IDs supply deterministic logical identities. A transient trap persists that key in its effect XML and matches it centrally through `ITrap.MatchesExit`. This makes `north` and other exit keywords first-class bindings, permits distinct traps on several exits in one cell, and prevents traversing the opposite side from firing the wrong trap. Installed components receive a non-saving no-get reservation recreated from the trap on load; removal, safe dismantling, or administrative deletion releases it. A template revision is never retrospectively changed for an installed trap.

Cells are constructed before trap templates, item prototypes, and world item instances because item groups themselves depend on the loaded world. Persisted cell-owned trap effects therefore parse during cell construction but defer dependency-sensitive runtime initialisation. After world items load, a dedicated startup pass performs interrupted-resolution recovery, signal/proximity subscriptions, and component reservations. Vehicles and portal topology can then recreate transient exits. Registration with the same stable key and the same two endpoint cells atomically rebinds an installed trap to the replacement runtime exit ID; a reboot or topology refresh therefore does not consume the trap. A changed endpoint is removal of the old logical exit followed by creation of a new one. Once vehicle and portal topology loading is complete, a final reconciliation binds saved keys or destructively removes unresolved and legacy negative-ID bindings that have no recoverable key. Item- and character-owned traps load after their dependencies and retain the ordinary effect lifecycle. This avoids changing the established global load order or delaying unrelated cell effects.

True transient-exit removal includes spell-portal expiry, portal-network link deactivation or deletion, docking closure, and endpoint-cell changes. It cancels that trap's delayed payload, reset, and spent-cleanup effects; releases reservations; removes the trap; and deletes each distinct surviving installed component instead of returning items to the room. Consequences from payloads that already resolved are not rolled back. This destructive rule is intentional: installing equipment on a vanishing portal accepts the risk that the equipment vanishes with it.

Compatibility is fail-closed for the new physical contract. Previously deployed component-less mechanical effects retain their pinned runtime data and can resolve or be removed, but a legacy mechanical template cannot be newly deployed or submitted until a builder adds trigger and payload requirements in a new revision. Magical and natural definitions are unaffected. This is an XML-definition evolution and requires no relational migration.

Current trap template revision -> trap lay or create -> TrapEffect on cell or item -> matching event or signal -> avoidance, trigger chance, filters -> immediate or scheduled payloads -> cooldown, charges, spent or rearmed.

States are Unarmed, Armed, Resolving, CoolingDown, Spent, Disarmed, and Expired. Indefinite traps have no wall-clock expiry. FixedExpiry traps stop safely after their required lifespan, while Unstable traps resolve once at expiry before becoming expired. Resolution consumes its charge before payload execution, delayed payloads and cooldowns are separate saving effects, and load-time reconciliation consumes any historical trap left in Resolving; together these rules prevent a reboot or explosive shutdown from repeating a payload. A gradual deterioration policy is deliberately deferred until it has a distinct condition/material model rather than pretending finite charges are degradation.

## Triggers

First-party trigger modules use OR semantics. Common parameters are chance, filterprog, spotdifficulty, avoiddifficulty, and triggerEcho. ExitTraversal also accepts movementtypes (a comma-separated MovementType flag list), minimumsize, and maximumsize. The supported types are Upright, Crawling, Prostrate, Climbing, Swimming, Flying, and Floating; `All` permits all of them. Proximity triggers additionally accept maximumproximity. When omitted it resolves to Distant in an ordinary cell and Immediate in a RouteCell; RouteCell enum bands use RouteCellImmediateDistanceMetres, RouteCellProximateDistanceMetres, RouteCellDistantDistanceMetres, and RouteCellVeryDistantDistanceMetres. Signal triggers also accept minimumvalue and maximumvalue. Character-origin filters accept character or character+anchor; signal-origin filters accept source perceivable or source+anchor.

| Trigger | Engine event or source | Typical anchors |
|---|---|---|
| ExitTraversal | CharacterBeginMovementWitness, including exit and movement context | A specific exit side, cell, or item tripwire |
| Openable | ItemOpened | Container, door, or trapped item |
| Proximity | PerceivableProximityChanged; outside to at-or-within the configured band | Web, wire, mobile natural hazard, anchored glyph |
| CellEntry | CharacterEnterCellWitness with layer match | Room or glyph trap |
| Signal | bound ISignalSourceComponent.SignalChanged | Automation-connected mechanical trap |
| Manual | Explicit trap/admin invocation | Scripted or test trigger |

Proximity delivery is opt-in. A FutureProg hook on PerceivableProximityChanged automatically registers its owner; C# consumers such as TrapEffect register an explicit range. The engine indexes registered receivers by ordinary cell/layer and RouteCell coordinate, so normal movement does not fan out to every item or character. It batches before/after state around movement, route-coordinate changes, layer changes, position targets, containment, and party membership; it emits only when the receiver's calculated proximity actually changes. The event arguments are receiver, counterpart, previous proximity, current proximity, and cause. Both sides of a position-target relationship can receive the directional event when registered. Database position hydration deliberately suppresses these events: a restored position is state reconstruction, not a live transition.

New proximity traps require a real non-cell anchor: an item, door, character, NPC, or another perceivable with an effective spatial host. Use CellEntry for a cell or area hazard. Existing persisted cell-owned proximity effects retain legacy CellEntry compatibility so worlds do not lose hazards; builder and FutureProg deployment reject creating new ones.

## Payloads

Payload parameters are named so template XML remains extensible without schema changes.

| Payload | Required parameters | Behaviour |
|---|---|---|
| DetonateItem | none | Detonates the matched payload component that implements IDetonatable |
| CastSpell | spell, optional power | Resolves prepared spell effects using the recorded creator as caster, with duration and target resistance but no second cast action/resource cost; an unavailable creator fails safely |
| EmitSignal | optional targetitem, optional value | Delivers a ComputerSignal to the explicit item, or to a matched payload component with signal sinks when omitted |
| ExecuteProg | prog | Calls a matching character or character+anchor FutureProg |
| DirectDamage | damage, optional pain, optional stun, optional damagetype | Applies a normal damage packet to a random target bodypart |
| ExplosiveDamage | damage, optional pain, stun, damagetype, explosionsize, maximumproximity, elevation | Creates an outward `IExplosiveDamage` packet at the trap anchor without requiring or deleting an explosive item; every nearby target is resolved by the established explosion handler |
| LiquidDischarge | liquid, optional amount | Exposes target bodyparts to a LiquidMixture |
| GasCloud | gas, optional duration, dose, volume, cloudecho | Creates temporary local-layer gas cloud without changing bulk room atmosphere |
| Restraint | optional duration, description | Applies a timed movement-blocking TrapRestraintEffect |

A payload can target the triggerer, all same-layer anchor occupants, or a snapshot excluding the triggerer. Delayed payloads retain intended target ID rather than dynamically choosing a later bystander.

After a restraint payload is actually applied, the creator receives `TrapCaughtPrey` with creator, prey and trap-instance ID. Delayed restraints emit this event at application time, not trigger time. AnimalAI trap waiters verify matching restraint from their own trap before attacking. The common trigger option `ignorecreator` defaults to false; stock natural hunting traps set it true. `NaturalTrapAI`'s optional `home` setting anchors deployment to the NPC's home item and limits it to one active owned trap there; omitted legacy XML retains prior deployment behaviour.

Applied restraints persist the creator and capture cell as well as the trap-instance ID. This keeps capture ownership verifiable after a spent trap removes itself. Old restraint XML without these fields still resolves ownership through an extant local trap. NaturalTrapAI observes its subscribed events before consuming AI handlers, allowing it to deploy alongside AnimalAI.

### Parameter syntax and validation

`traptemplate set trigger <number>` and `traptemplate set payload <number>` list each setting as `name <syntax> = current value`, with the accepted value form and default beside it. Set an optional parameter to `none` to remove its stored value and restore the documented default; `none` is never emitted as literal echo text. Required references must be positive IDs, and the builder verifies that referenced spells, FutureProgs, liquids, gases, and signal-sink items exist and are compatible before it records the change.

Numeric parameters accept finite decimal values only. Chance is 0–100; damage, liquid amount, dose, and configured durations must be positive; signal values may be any finite number. Direct damage is a single positive number (for example, `25`), not a dice expression such as `1d40`. Enum parameters accept only named defined values, and paired signal bounds and exit size bounds cannot be inverted. A malformed legacy definition is rejected at template validation and fails closed at runtime rather than falling through to a harmful default.

#### Direct and Explosive Damage formulas

The generic numeric `damage` rule above applies to payload families that use a scalar damage value; it does not apply to Direct Damage or Explosive Damage.

The Direct and Explosive Damage-specific formula rules supersede the numeric `damage` rule above. `damage` is a required `IExpression`; `pain` and `stun` are separate optional expressions that default to the resolved damage. Formulas may use `quality` (the weighted payload-item quality, with Standard = 5) and `power` (the spell power that created a magical trap, with Standard = 5); pain and stun formulas may additionally use the resolved `damage`. Dice syntax such as `1d40` is supported. The builder checks formula syntax, permitted names, and a finite non-negative evaluation before it accepts the setting, and runtime repeats the guard before applying the resulting damage packet.

Explosive Damage has safe defaults suitable for a magical blast: `damagetype` is `Shockwave`, `explosionsize` is `Normal`, `maximumproximity` is `Proximate`, and `elevation` is `0` metres at the anchor. It uses the outward, local `IExplosiveDamage` path: no explosive item is required or deleted, and no contained-item or inventory branch is used. The target selector is ignored and this payload resolves once per activation; the established explosion handler selects affected body areas and applies its normal proximity and size propagation rules. `Unapproximable` is rejected as a maximum proximity because it cannot affect a local target.

## Detection, avoidance, and disarming

A successful spot or search adds TrapKnowledgeEffect keyed by trap instance GUID. trap pointout grants the same knowledge to another character. Once known, an item-anchored trap is called out in both `look` and `evaluate`; administrators always receive that presentation. Known traps use an automatic avoidance check; this reduces activation probability but does not grant creator or ally immunity. Administrators do not trigger traps. Trigger matching respects anchor cell, layer, specific exit side, movement type, and configured size range.

A [Party Travel](../Characters/Party_Travel_Leadership_Proposal.md) warning can prevent an accidental `ExitTraversal` or `RoomEntry` activation during an eligible joint walk. After trigger matching, filters, chance, administrator bypass and any successful known-trap avoidance, the first remaining eligible witness gets one warning roll for the trap instance GUID on that movement. Later eligible witnesses reuse either outcome, including repeated arrival notifications. Success sends each participating walker one warning and leaves the trap armed, with no spotting, knowledge, charge use, cooldown, trigger echo or payload. Failure continues normal spotting and activation for each otherwise valid trigger.

The decision ends with the movement. Other parties, unrelated entrants, arrivals without the matching movement and exit, forced triggers, proximity, signals and item interactions receive no protection from it. A warning never disarms the trap.

New check types are SetTrapCheck, SpotTrapCheck, SearchForTrapCheck, AvoidTrapCheck, DisarmTrapCheck, DispelTrapCheck, and EscapeTrapCheck.

The default seeder setup uses a dedicated Traps skill, while individual templates may use difficulty and FutureProg filters to model specialist domains. Existing Spot, Search, Survival, and magic traits remain valid template/campaign overrides.

Disarm policy is Impossible, Safe, Risky, or Dispellable. Risky failure manually triggers the trap. Magical deployment is supplied by the builder spell effect createtrap (alias placetrap), which accepts a current magical traptemplate and targets an item, cell, or selected exit side; a proximity template cannot target a cell. Magical dispelling is supplied by removetrap (alias dispeltrap), which targets a character, item, or cell and uses DispelTrapCheck after the spell's normal casting checks; trap disarm does not silently remove a magical trap.

Mechanical templates require positive setup, disarm (when disarmable), and recovery times before review. `trap lay`, `trap disarm`, and `trap recover` use cancellable general/movement actions for non-administrators and revalidate the anchor and trap state at completion. With no `using` clauses, `trap lay` first matches usable held or wielded parts, then loose parts at the actor's current layer; explicit clauses constrain that choice. Before the trap is installed, one inventory plan validates and moves the distinct union of matched components and any held item anchor to the current location using normal drop rules, then captures the components' installed spatial positions. This includes persistence, reservation, custody/location, drop feasibility, and the ordinary `CanManipulateItem` access decision for every selected physical item. A held anchor that also satisfies a component role is moved only once. Administrative operations remain immediate. Magical and natural deployment continue to use their spell, AI, or FutureProg action timing rather than the mundane setup timer.

Component quality is averaged by configured quality weight relative to Standard. Each trigger-quality stage changes configured trigger chance by 2.5 percentage points; every two stages change spot and avoidance difficulty by one step. Payload quality scales direct damage, discharged liquid, gas dose, and restraint duration by 5% per stage, clamped to 50-150%; specialised item payloads such as explosives retain their own item implementation as well. Safe dismantling returns every extant component. Dismantling a spent trap rolls each distinct item's base recovery chance plus 5 percentage points per weighted quality stage; failures delete the broken item. Spent traps retain their no-get reservations while any component has a non-zero recovery opportunity. If no recoverable component remains, the effect and any zero-chance remnants are removed automatically after the final delayed payload, preventing persistent clutter.

Direct and Explosive Damage formulas receive the unmodified weighted payload quality value instead, so template authors choose exactly how it affects damage, pain, and stun; magical traps likewise retain the creating spell's power through delayed payload resolution.

## Commands

Player surface:

- traps
- trap types (aliases: trap known, trap templates)
- trap inspect item|exit|here
- trap lay template on item|exit|here [using item ...] (held/wielded items are preferred; otherwise each item must be loose and manipulable in the current cell)
- trap pointout person item|exit|here
- trap disarm item|exit|here
- trap recover item|exit|here
- trap struggle

`trap types` includes all templates the character knows and labels whether each is deployed with `trap lay`, a spell/Prog, or an NPC/Prog; magical and natural rows do not misleadingly show a mundane setup time. `proximity [target]` is a related perception command. It groups visible local characters and items by Intimate, Immediate, Proximate, Distant, and Very Distant relationship so builders and players can understand proximity-trigger placement. `select <direction> <option>` resolves a door installed in that exit in the same way as `switch <direction> <option>`.

`arm item` first requires the ordinary `CanManipulateItem` permission. It recognises only a trap the actor already knows and permits player re-arming only from `Unarmed` or `Disarmed`; resolving, cooling-down, spent, and expired traps cannot bypass their lifecycle through the generic command. An unknown trap is not disclosed and the command continues through the ordinary armable-explosive path. `disarm item` directs players to the safer `trap disarm` workflow. Administrative `trap arm` remains the explicit force-control command.

Administrators can use `trap list` for active traps on loaded anchors, plus trap create, trap debug, trap arm, trap trigger, trap reset, trap reveal, and trap delete. A founder can use `impdebug cleartraps` to remove resolved traps and pending payload, cooldown and spent-cleanup timers. This includes timer-only anchors. It stays manual because even a healthy, functioning trap is a target.

The command searches saved player and item effects for the four exact trap types. It follows containers and lodged items to carried, installed and prosthetic roots and loads only relevant offline players. It reports unresolved anchors or malformed candidate XML and leaves them alone. Confirmation checks the founder account and the same effect objects again. A newly placed trap or replaced timer requires a fresh review. Removal callbacks cannot expand the confirmed set. See [server maintenance](Server_Maintenance.md).

Builders author revisions through traptemplate (aliases `trapt` and `tt`), with list, show, edit, set, and review lifecycle. set domain, set trigger, set payload, set component, set charges, set cooldown, set setuptime, set disarmtime, set recoverytime, set knowprog, set disarm, set lifecycle, and set validate are the first-party builder surface. `component add <trigger|payload|both> <tag> [spent recovery %] [quality weight]` and `component remove <number>` manage physical requirements. `traptemplate set trigger <number>` and `traptemplate set payload <number>` display every supported setting and parameter with its current/default value, exact syntax, valid values, and guidance. Invalid values are rejected immediately with the relevant syntax help; template review remains a second guard for imported or legacy XML definitions.

## FutureProg and automation integration

FutureProg receives trap payload execution through configured prog IDs. Filter progs are invoked as character or character+perceivable-anchor for movement/open triggers, and source perceivable or source+anchor for signal triggers. TrapSignalReceived is reserved for signal-trigger dispatch and diagnostics. PerceivableProximityChanged is available to normal perceivable hooks and exposes receiver, counterpart, old and new numeric Proximity enum values, and change cause. The Trap variable exposes instance UUID, state, template/revision, owner, source, and charges. trapat, createtrap, armtrap, disarmtrap, and triggertrap provide query, creation, and control. triggertrap accepts an optional character target; without one it can still resolve non-character payloads. createtrap uses the same current-revision, validation, and anchor gates as player deployment; its four-argument overload accepts an item collection and is required when a mechanical anchor item alone does not satisfy every component requirement.

Mechanical signal triggers subscribe to existing ISignalSourceComponent sources. Signal payloads use the existing ISignalSink contract and a trap-owned source identity, so automation consumers receive a normal ComputerSignal.

## Law and balance

Laying a non-administrative trap checks the new BoobyTrapping crime. The stock law seeder creates it as an automatic, arrestable, bailable deployment offence. Direct-damage and restraint payloads also check ordinary Assault law with the recorded creator as actor origin; explosions and spell payloads retain their own established law paths. This makes lawful alarms possible while preserving jurisdiction-specific intent and outcome offences. Natural traps do not create player crime records.

Balance defaults are conservative: one charge, normal deployment difficulty, hard spotting, normal avoidance/disarm, 30-second restraint/cloud duration, and no creator immunity. Authoring must set damage, gas dose, and explosive payload values explicitly. Seeder samples demonstrate alarm, damage, restraint, fluid, gas, and spell hazards rather than hidden one-shot kills.

## Seeder content
Gas-cloud payloads support a `contactstrength` parameter from 0 to 1 (or `none`). This controls environmental gas contact independently of any drug/reagent amount carried for inhalation. Simultaneous local clouds retain their source identities and their summed environmental strength is proportionally capped by `EnvironmentalExposureCloudStrengthCap`. External gas contact and inhalation have separate global switches. See [Environmental Exposure Builder Guide](../Builder%20Guides/Environmental_Exposure_Builder_Guide.md) for route semantics and configuration.


The trap seeder supplies a Traps skill; check definitions; a `Functions / Trap Components` tag family; and current template examples: tripwire alarm, tripwire explosive, pressure plate, trapped chest liquid splash, trapped chest needle, bear trap, spider web, magical glyph, magical explosion glyph, and gas release. Every stock mechanical example has tagged trigger and payload requirements, including dual-role pressure, needle, and bear-trap mechanisms. The seeder deliberately provides the reusable tag contract rather than inventing duplicate item prototypes: games apply those tags to their own crafted or seeded wire, mechanisms, explosives, reservoirs, and automation hardware. Signal-trigger parts must additionally implement the existing automation signal-source interface, while signal payload parts without an explicit target must implement a signal sink.

These examples are trap templates and reusable tag contracts, not new hard-coded item component types or duplicate physical item prototypes. NPCs create natural traps through a dedicated natural-trap AI/Prog action that deploys a current natural template with its NPC as creator.

## Persistence and upgrades

TrapTemplates has a composite Id/RevisionNumber key, an EditableItem foreign key, a name, and XML definition. Deployed traps, knowledge, cooldown, delayed payload, gas cloud, and restraint data are stored in existing effect XML. Transient trap binding keys and spell-portal instance GUIDs extend that existing XML; no relational schema change is required. Migration AddTrapTemplates creates the definition table and updates EF snapshot.

## Implementation progress and validation log

| Checkpoint | Status | Evidence |
|---|---|---|
| Core design, gated domains, module model | Complete | This document and ITrap contracts |
| Revisions and EF persistence | Complete | TrapTemplate, context mapping, AddTrapTemplates migration |
| Builder template workflow | Complete | traptemplate and editable helper |
| Runtime physical/natural payload engine | Complete | TrapEffect, gas cloud, restraint, delayed payload/cooldown effects |
| Prepared spell payload and magical deployment | Complete | IMagicSpell.ResolveTriggeredSpell plus createtrap/placetrap spell effect |
| Player/admin command surface | Complete | TrapModule plus arm integration |
| Law/check declarations | Complete | BoobyTrapping, new CheckType values |
| Seeder defaults/content | Complete | TrapSeeder, metadata dependencies, and repeatability test |
| FutureProg trap variable/functions | Complete | Trap variable plus trapat, createtrap, armtrap, disarmtrap, triggertrap |
| Natural NPC AI / Prog creation | Complete | NaturalTrapAI plus createtrap for scripted deployment |
| Proximity-change event and trigger migration | Complete | Indexed IProximityEventService, hook/explicit registration, movement/route/layer/position/containment/party batching, load-hydration suppression, and TrapEffect enter-band handling |
| Proximity-event regression and live verification | Complete | Five focused tests cover changed-only delivery, disposal, hydration suppression, and 1,000 unregistered local objects; LabMUD NPC movement changed a fresh item trap from Armed/1 to Spent/0. See Trap_Live_Test_Logs/93_LabMUD_Proximity_Event_Retest.txt. |
| Exit and player/builder UX follow-up | Complete | Exit-side identity is persisted separately from door items; template knowledge, traversal filters, contextual trigger help, timed mundane actions, item presentation, ordered proximity output, and direction-aware selectable targeting are implemented with focused regression coverage. LabMUD acceptance logs 94-96 verify the builder/player displays, physical explosive binding, movement-triggered signal, and non-admin setup delay. |
| Automated trap coverage | Complete | Core trap definition/registration coverage now includes exit-binding XML identity and ExitTraversal movement-parameter parsing in addition to module serialization, compatibility, event routing, gas dosing, anchor validation, and Prog/magic registration. Seeder repeatability remains covered. |
| Broad fast test suite | Complete | All 3,557 tests passed after the transient-exit lifecycle follow-up on 15 August 2026: 429 library, 21 expression engine, 687 seeder, 2,271 core, 33 database library, 22 Discord, 43 converter, and 51 web. |
| Live server vertical slice | Complete | Signed in through the existing admin account; created and armed an openable direct-damage trap on a disposable envelope; possessed the existing elderly NPC, triggered it by opening the envelope, and verified that the trap reached Spent with zero charges. Removed the trap and envelope. A final clean server run created then deleted a disposable template, confirmed the empty list, and exercised NPC possess/return without a server fault. |
| Blank-database snapshot refresh | Complete | Refreshed against a dedicated disposable local snapshot database. Manifest, dump history, and migration agree on `20260810130800_AddTrapTemplates`; all six snapshot tests pass. |
| Physical component lifecycle and spent cleanup | Complete | Mechanical templates require tagged trigger/payload parts; deployments persist and reserve matched items; dual-role parts, quality-weighted trigger/payload/recovery behaviour, safe and spent recovery, component-aware detonation/signal routing, FutureProg item collections, and automatic empty-spent cleanup are implemented. Focused core persistence and seeder coverage pass on 12 August 2026. LabMUD logs 98, 101, 102, and 103 prove builder authoring, tripwire binding/reservation/detonation, dual-role bear-trap recovery, interrupted-resolution repair, and same-session spent cleanup. No relational migration was required because both definitions and instances use their existing XML persistence seams. |
| Placement, authorization, and transient-exit lifecycle follow-up | Complete | Held item anchors use the same distinct drop plan as matched components; generic player re-arming requires manipulation permission, trap knowledge, and an unarmed/disarmed state; transient exit keys preserve traps across same-endpoint reconstruction and true logical removal destroys pending lifecycle effects and installed components. The 103 focused trap, command-security, portal, and vehicle tests pass on 15 August 2026. |


### Magical gas payloads

Gas clouds also deliver [magical substances](../Magic/Magical_Substances.md) bound to their gas. The optional positive `volume` setting specifies engine gas volume per recipient per five-second pulse (default 1). It is independent of the existing drug `dose` setting and does not require a drug on the gas. Authored magical potency is independent of trap-maker quality.

## Consumable powder and preassembled item traps

`closeditem` makes direction targets resolve to the shared installed door item. Item targets must be accessible closeable containers or doors. Doors must already be closed; containers use the normal close action. Held containers stay held while components follow the ordinary inventory installation plan. Both door sides share one charge.

`setupprog <prog|none>` optionally replaces the mundane setup roll. Its contract is **boolean(character, perceivable anchor, item collection matched components)**, invoked after access/topology/component validation and before installation. True continues; false stops. A false-returning prog may consume materials and apply setting accidents. These templates may use zero setup time. The default remains SetTrapCheck. `check(character, trait, difficulty, flatBonus)` exposes the native flat target-number bonus without bypassing retained outcomes.

`preassembled` permits intrinsic traps without separate component requirements. Players cannot lay them; item/world progs or staff deploy them. This flag defaults off, preserving the physical requirements for existing mechanical templates. Creation uses the ordinary `createtrap` validation and saving effect lifecycle.

The `Junked` trigger receives `ItemAboutToBeJunked(character, item)` immediately before confirmed, permitted native junking destroys the item. Dropping does not fire it. Charges are consumed before payloads; normal junk permissions and confirmation remain intact.

`adjusthitpoints(character, nonpositiveHPChange, nonnegativeStunDamage)` applies both channels through native direct health consequences. Unsupported channels fail without partial damage; healing cannot be combined with stun harm.
