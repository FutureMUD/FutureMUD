# FutureMUD Item System Overview

## Observer recognition

Use [recognition](../Drugs/Ingredient_Recognition_Proposal.md) on an item prototype revision for conditional short, room and full text, or on the material when commodity and vessel components own the wording. The same observer supplies target keywords and craft input tags. Keep the ordinary description useful and a shared noun in both views. Recognition never substitutes a different prototype or changes the contents of a stack.

## Vancian magical writing

`spellbook` holds structured formulae on each physical instance. `spellscroll` holds one prepaid stored spell, with creator numerical potency and reader-owned activation. Prototypes configure capacity, usability and production; they never provide free formulae or charges. See [Vancian player workflows](../Magic/Vancian_Magic_Player_Guide.md) and [component authoring](../Builder%20Guides/Vancian_Magic_Builder_Guide.md).

The representative modern ranged catalogue and its item-component coverage are documented in [Ranged Weapon Balance Pass](../Combat/Ranged_Weapon_Balance_Pass.md).

Modern `Gun`, `InternalMagazineGun`, and `BoltAction` components can opt into named, form-factor-compatible attachment slots and finite single, burst, or automatic fire modes. Attachments remain ordinary composable items rather than embedded firearm data. See [Modern Firearms, Attachments, and Alternate Fire Modes](../Combat/Modern_Firearms_and_Attachments.md) for the runtime, builder, and persistence contract.

Crew-served artillery follows the same composition model without treating a cannon as a wieldable gun: `ArtilleryPiece` implements the shared ranged-platform contract, with sibling `ArtilleryAmmunition`, `ArtilleryChamber`, and `ArtilleryMount` components for payload, removable chamber, and host state. `WeaponCarrierAttachment` is likewise a physical retention relationship, not cosmetic clothing.

Black-powder weapon drills are physical item workflows. A musket or artillery piece never manufactures or virtualises its powder, wad, projectile, match, ignition stone, fuse, or primer: inventory plans locate real items, measured charges split from a gunpowder commodity, and inserted items remain persisted children until firing consumes them or unloading returns them. One-use stackable consumables are acquired as exactly one item, while measured commodities retain their required mass. A musket bundles its selected ball and wad before taking that single physical bundle in hand, so a held musket is never dropped merely to make room for its charge. Every weapon plan is bound to the exact firearm being operated, rather than another item sharing its prototype. Cleaning rods, ramrods, unjamming tools, sponges, vent tools, and linstocks are selected by functional tags rather than nouns.

## Purpose
This document set explains how the FutureMUD item system is structured, how item behaviour is composed through components, and how developers should add or extend item functionality.

The intended audience is engine developers. Builder commands and content workflows are included where they matter for implementing, validating, and shipping item work.

## Document Map
- [Item System Runtime Model](./Item_System_Runtime_Model.md) explains the core runtime abstractions, instance-versus-prototype model, persistence, revisions, and update flows.
- [Item System Component Authoring](./Item_System_Component_Authoring.md) explains how to add a new item capability or "item type" through interfaces, component prototypes, runtime components, registration, and content attachment.
- [Item System Content Workflows](./Item_System_Content_Workflows.md) explains the builder-facing `item` and `comp` workflows developers rely on when testing and shipping content.
- [Item System Presentation and Integration](./Item_System_Presentation_and_Integration.md) explains how items present themselves to players and how they integrate with inventory, grouping, skins, health, magic, and other runtime systems.

## Media A/V components

Computer and electronics A/V is an item-composition system: cameras, PTT microphones, monitors, speakers, computer media interfaces, decks, physical media, cables, and splitters are independent component roles joined through normal physical connection and containment rules. Their typed packets, durable recordings, and network delivery are documented in [Computer and Electronics A/V Framework](../Technology/Media_System_Runtime_and_Workflows.md). No media component puts A/V data on the numeric automation signal bus.

The retired `Tape` component is not a compatibility item type. Compose an audio-capable `MediaStorageMedium` with an answering machine, deck, or boombox instead.

## Core Idea
FutureMUD items are composed rather than inherited.

At runtime:
- `IGameItem` is the live perceivable object in the world.
- `IGameItemProto` is the revisioned definition used to create live items.
- `IGameItemComponent` adds a concrete slice of runtime behaviour to a live item.
- `IGameItemComponentProto` is the revisioned, reusable definition for a component.

Most gameplay-facing item behaviour is discovered by checking whether an item contains a component that implements some public interface such as `IContainer`, `IWearable`, `IMeleeWeapon`, `IProduceLight`, `ITelephone`, `ICellPhoneTower`, or `IImplant`.

Component-prototype markers protect this composition in both directions: exclusive capabilities cannot be supplied twice, while requirement providers can demand capabilities from sibling components. Builders may assemble components in any order, but unresolved sibling requirements warn during editing and block submission or approval.

## Recommended Reading Order
1. Start with [Item System Runtime Model](./Item_System_Runtime_Model.md) if you need to understand how items actually work.
2. Continue with [Item System Component Authoring](./Item_System_Component_Authoring.md) if you are adding a new item capability.
3. Use [Item System Content Workflows](./Item_System_Content_Workflows.md) when you need to create, revise, attach, load, or review content.
4. Use [Item System Presentation and Integration](./Item_System_Presentation_and_Integration.md) when working on descriptions, grouping, skins, or cross-subsystem behaviour.

## Important Notes
- Outfit templates can bind a current item skin to an individual prototype entry. This supports presentation-only stock distinctions such as civic dress, institutional livery, and mourning while preserving one shared behavioural prototype.

- The fastest way to add a new item capability is usually to add a new component prototype and component pair, not a new `GameItem` subclass.
- Telecommunications items follow the same composition model: a wired telephone handset, a telecommunications outlet, a telecommunications feeder, a cell tower, a cellular handset, and an implant telephone are all ordinary item capabilities expressed through components and public interfaces.
- Computer and signal automation work should follow the same pattern. Shared interfaces such as `IComputerHost`, `IComputerFileSystem`, `ISignalSource`, and `ISignalSink` belong in `FutureMUDLibrary`, while concrete behaviour should be delivered through distinct item component families rather than one generic "automation item" component.
- Explosive triggers follow the same composition rule. `Bomb` remains the `IDetonatable` payload, while impact, fuse, radio, countdown, clock, signal, and pin-pull components supply independent trigger policies. Every trigger component requires a sibling explosive payload rather than implementing blast behaviour itself.
- Riding and hitching gear also follow the composition model. `RidingGear` and `HitchGear` components give ordinary wearable or holdable items semantic roles such as saddle, bridle, reins, yoke, rope, chain, or tow bar, and the riding/vehicle systems query those interfaces rather than special item classes.
- Ritual foci follow the same composition model. `OfferingReceiver` owns item-offering and consumptive liquid-libation policy and history summary, while independent capabilities such as the oil-lamp shrine's lighting remain ordinary sibling components such as `Lantern`.
- Not every thematic item needs a mechanical family. The stock wooden measuring rod is intentionally a holdable static prop; builders can use descriptions and FutureProgs without introducing a dimension system solely to support it.
- Wildlife shelter anchors are likewise deliberately simple item prototypes: tagged, input-free craft products for burrows, dens, ground nests, tree nests/roosts, lairs, lodges, and web nests. `AnimalAI` and `DenBuilderAI` claim an anchor with a saved `WildlifeShelterClaim` effect rather than inventing a bespoke item component. The effect records an individual or group owner, permits sharing only to the configured same group, releases an invalid-owner claim after seven real-world days, and refreshes an AI-created anchor's thirty-day morph timer while occupied.
- The `Item Templates/GameItem` template is intended to be a starting skeleton, not a complete implementation. The authoring document calls out the manual work the template does not solve.
- Some component types are special cases. For example, `Holdable` is a read-only auto-initialised component type and should be treated differently from ordinary editable component prototypes.
- Vehicle exteriors and vehicle system projections are another special case. `VehicleExterior`, `VehicleAccessPoint`, and `VehicleCargoSpace` item components are projections for the canonical vehicle domain; they block generic manual item loading and should be created through the vehicle factory/prototype workflow rather than attached as ordinary builder components. Occupied vehicle exteriors also block normal item repositioning and hauling into containers, while dragged or forced exterior relocation delegates back to the canonical vehicle to either move visible occupants with the exterior or clear occupancy if the exterior is no longer cell-present. Vehicle movement and forced exterior relocation also run relevant connectable cleanup so independent cable/charger-style links do not remain logically connected across cells. Vehicle projections are targetable through ordinary attached-item targeting, with `thing@vehicle` as the preferred player-facing form. Vehicle damage-zone effects can disable projected access/cargo/install/tow behaviours at runtime, while item contents and installed module items remain normal item state. `VehicleInstallable` modules are normal held items that can be installed into vehicle installation points. See [Vehicle System](../World/Vehicle_System.md).
- Surface-water propulsion extends that composition model with held/wielded `Vehicle Oar` items and installed `Outboard Motor` items. Oars expose efficiency; fuelled or electric outboards combine with same-item liquid/power components and `VehicleInstallable`, while the vehicle owns active-mode persistence, contributor checks, timing, and departure charging.

## Computers And Signals
The planned computer-programs subsystem is an item-system feature, not a separate inheritance tree.

The intended component families are:
- host and network components such as `ComputerHost`, `ComputerTerminal`, `ComputerStorage`, `NetworkAdapter`, `NetworkSwitch`, and `WirelessModem`
- logic components such as `Microcontroller`
- signal-input components such as `PushButton`, `ToggleSwitch`, `MotionSensor`, `LightSensor`, `RainSensor`, `TemperatureSensor`, `TimerSensor`, `Keypad`, and `FileSignalGenerator`
- signal-output components such as `ElectronicDoor`, `ElectronicLock`, `SignalLight`, `RelaySwitch`, and `AlarmSiren`

Those families should share common computer/signal contracts, but each concrete behaviour should still have its own prototype, runtime component, builder help, and persistence rules.

The first shipped automation slice now includes:
- `ComputerHost`
- `ComputerTerminal`
- `ComputerStorage`
- `NetworkAdapter`
- `NetworkSwitch`
- `WirelessModem`
- `PushButton`
- `ToggleSwitch`
- `MotionSensor`
- `LightSensor`
- `RainSensor`
- `TemperatureSensor`
- `TimerSensor`
- `Keypad`
- `FileSignalGenerator`
- `Microcontroller`
- `AutomationMountHost`
- `AutomationHousing`
- `SignalCableSegment`
- `SignalLight`
- `ElectronicDoor`
- `ElectronicLock`
- `RelaySwitch`
- `AlarmSiren`

That slice now combines three patterns:
- same-item local bindings with stable local source identifiers plus explicit local endpoint keys
- separate mountable modules installed into `AutomationMountHost` bays as real items rather than collapsed components
- adjacent-room one-hop signal cable items that mirror one source endpoint across a specific exit

Builders still author local bindings by component prototype name or id, and the current built-in source families all expose a default local endpoint key of `signal`, but runtime resolution no longer depends on later component renames. `AutomationHousing` is now the dedicated housing or junction component family for concealed modules and cable ends, and is itself the lockable/openable/container access capability on the item. `MotionSensor`, `LightSensor`, `RainSensor`, `TemperatureSensor`, `TimerSensor`, `Keypad`, `FileSignalGenerator`, and `Microcontroller` are now powered-machine or selectable-input implementations, and the powered-machine families can optionally draw power from an automation host's parent-item power source when mounted. `FileSignalGenerator` is the first automation source that is also a local computer-style file owner: it persists a small text file on the item component, parses that file as a numeric signal while powered and switched on, and exposes the same file to host-local `FileManager`, public-file publication, and authenticated `FTP` workflows when the component lives on a host item. This is enough to support authored control panels, ambient and weather-driven automation, timed local automation, keypad entry panels, mounted controllers, relay-controlled power paths, indicator lights, signal-driven doors and locks, motion-triggered alarms, concealed service housings, file-driven automation sources, and one-room-at-a-time wiring while leaving broader graphs, richer sensors, and networked hosts for later phases.

Electronic access control now has four credential roles. `Keypad`, `BiometricScanner`, and `KeycardScanner` are powered signal sources that can be separate mounted modules or embedded controls; `Keycard` stores up to 64 opaque case-sensitive codes; and `KeycardWriter` performs powered card programming. Readers can drive ordinary signal-bound electronic locks, or one explicitly selected sibling lock in per-item self-target mode. Runtime keypad codes, biometric identities, card and reader codes, self-target selection, and an in-progress access pulse are item-instance state rather than prototype-only configuration.

The first live player command surface for that slice is also now present:
- `electrical` for inspecting signal-driven items, installing or removing mountable modules, routing or unrouting cable segments, and configuring sinks
- `programming` as a hybrid surface for both:
  - a private workspace of computer functions and programs
  - inspecting and live-programming real microcontroller items, including mounted ones
  - editing file-backed automation signal generators on live items through `programming item <item> file ...`
  - connecting to a powered `ComputerTerminal` and then targeting the connected `ComputerHost` or a mounted `ComputerStorage` as the current programming owner

The first real computer-host slice now also includes:
- powered `ComputerHost` components that own files, executables, running processes, and built-in application exposure
- `ComputerStorage` items that persist files and executables and can be mounted into a host
- `ComputerTerminal` items that own user sessions into a powered host
- `NetworkAdapter` items that represent the host's telecom-backed network-facing capability
- local computer runtime functions such as `ReadFile`, `WriteFile`, `AppendFile`, `FileExists`, `GetFiles`, `WriteTerminal`, `ClearTerminal`, `LaunchProgram`, `KillProgram`, `UserInput`, and `WaitSignal`
- the terminal-facing `type` verb, which now routes foreground terminal input and resumes programs waiting on `UserInput()`
- shipped built-in host applications `SysMon`, `FileManager`, `Directory`, `Mail`, `FTP`, and `Boards`
- shipped network services `Mail`, `FTP`, and `Boards`, including host-scoped service enablement, hosted domains for shared identity and mail, per-host FTP account and public-file configuration, hosted-board exposure, database-backed mailboxes, reused board persistence, and telecom-backed delivery or remote-file or remote-board access to reachable hosts
- file-owner-aware local and remote file workflows, where host-local component owners such as `FileSignalGenerator` can participate alongside the host and mounted storage devices

Computer-network visibility is now intentionally scoped rather than globally flat. Adapters and modems expose one or more route memberships, and discovery only shows hosts that share at least one route with the source device. In the current shipped slice those routes are:
- the public telecom-backed network
- exchange-local private subnets
- explicit VPN-style memberships

This keeps `Directory` and related tools from flooding players with every private sensor on the broader linked-grid graph, supports isolated exchange-local operational networks, and leaves space for future authorised tunnelling or hacking flows without changing the underlying addressing model.

Those verbs currently use staged delayed actions, inventory plans for tool handling, configurable static-string echoes, and dedicated checks rather than instant state changes.

## Explosive Triggers

The explosive system now has four additional component families:

- `CountdownDetonator` arms for a relative real-time duration. Builders set the default, minimum, maximum, whether players may choose the duration, and whether the trigger can be disarmed.
- `ClockDetonator` arms for an exact future in-game date and time interpreted through an authored calendar, feed clock, and timezone.
- `SignalDetonator` listens to a local numeric `ISignalSourceComponent` endpoint. It supports above/below threshold tests, edge or level activation, live `electrical bind` reconfiguration, and optional electrical power consumption.
- `PinPullDetonator` starts a fixed irreversible countdown when its pin is pulled.

`IArmableExplosiveTrigger` supplies the common `arm` and `disarm` interaction shared by countdown, clock, signal, and radio detonators. `IPinPullExplosiveTrigger` stays separate because pulling a pin is deliberately irreversible. Only one armable trigger component may be attached to an item prototype, while a pin-pull trigger remains a distinct capability.

The signal contract does not encode whether a source is electronic or mechanical. Microcontrollers and current electronic sources can drive a `SignalDetonator` today; future pressure plates, tripwires, opening sensors, or other trap components can use the same numeric pulse or maintained-level contract without changing the detonator.

## Thermal Sources
Room temperature now includes three layers:
- base weather and climate
- cell and zone environmental temperature effects
- item-driven thermal sources

Thermal source items are authored through dedicated item components rather than special item subclasses. The current supported families are:
- `ElectricHeaterCooler`
- `FuelHeaterCooler`
- `ConsumableHeaterCooler`
- `SolidFuelHeaterCooler`

All four use the shared `IProduceHeat` interface, which now exposes:
- a signed ambient room contribution
- explicit signed proximity-band contributions

This allows both heaters and coolers to use the same item capability, and lets a single item influence the room as a whole while also applying stronger or weaker effects to nearby people and things.

## Historical Arms and Constrained Storage

The item system includes reusable historical-equipment seams:

- `RidingGear` and `HitchGear` supply mount control, stability, and towing roles; ordinary wearable, armour, and container components remain responsible for those independent capabilities.
- `LockingCashRegister` is deliberately one component, because composing `CashRegister` and `LockingContainer` would create competing `IContainer` capabilities.
- standard `Container` prototypes can restrict admission with allowed and blocked tag lists.
- `BayonetAttachment` items occupy the musket's bayonet slot while retaining the attached item's ordinary melee weapon type.
- crossbows can require a tagged spanning tool and persist whether they are readied.

## Instruments, Signals, and Standards

- `Instrument` is the shared audible-performance capability. It supplies skill quality, stamina, posture and hand rules, styles, sustained ten-second ticks, route-aware audio, interruption, and play/stop hooks.
- `SignalInstrument` specializes that capability for named calls with a cooldown and one-shot cost. Failed calls remain audible but do not reveal a recognisable pattern or fire the success hook.
- `MilitaryStandard` is an identifiable and plantable objective. It preserves lawful item ownership while tracking `Unclaimed`, `Friendly`, or `Captured` custody and a distinct capture count. Scenario scoring, morale, AI, territory, and legal effects remain external consumers of its hooks and query functions.

## Restaurant Service Items

Restaurant service uses ordinary physical items rather than a restaurant-only virtual inventory. A designated dining table must combine `ITable` and `IContainer`; a serving plate, takeaway carton, and outer bag are ordinary compatible containers; an open-and-serve menu item must use an ordinary `IOpenable` item. Crafted meals remain real craft outputs. Restaurants can designate physical kitchen containers as ingredient, tool, servingware, inner-takeaway-container, or outer-takeaway-bag stores. Staff reuse items from those stores where possible and return clean plates and used craft tools after service. The outer bag prototype belongs to the restaurant rather than a menu entry, so all ready takeaway items for one collection are packed into the fewest real bags that will fit them. For dine-in service, a server carries the outermost serving item to the table and places it there in front of the named diner, so eating and empty-plate cleanup use normal table/container item interactions. The restaurant queue records each produced item and every packaging layer, so containment, weight, ownership, decay, destruction, and recovery continue through the regular item model.

## Psychic investigation

Items can optionally retain bounded custody and direct-involvement history for psychometry. This feature is off by default; character witness memory remains independent. See [Psychic Powers, Impressions and Witness Memory](../Magic/Psychic_Powers_Impressions_and_Witness_Memory.md).
