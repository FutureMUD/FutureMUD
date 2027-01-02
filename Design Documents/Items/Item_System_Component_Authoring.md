# FutureMUD Item System Component Authoring

## Automatically generated wearables

Creating or cloning a wear profile selects the new profile and creates a Current Wearable component whose only profile and default are that new ID. A clone persists the source's current body, direct locations or shape counts, location flags, and presentation settings. Builders can edit either profile independently. The generated component uses the standard new-wearable settings. [Clothing, armour and wear profiles](../Builder%20Guides/Clothing_Armour_and_Wear_Profiles_Builder_Guide.md)

## Magical writing components

Use `spellbook` and `spellscroll` with the normal component editor. Configure capacity, eligibility/usability progs, optional readable-writing requirements, duration, inventory plans and emotes; `check` reports invalid references/configuration. Instance formula/charge data cannot be authored as reusable prototype payloads. Scrolls cannot coexist with container, stackable or spellbook components; the shared prototype-exclusivity helper reports the conflict in either attachment order. The [Vancian builder guide](../Builder%20Guides/Vancian_Magic_Builder_Guide.md) supplies exact commands and signatures.

For stock modern firearm, attachment, ammunition, explosive, and artillery compositions, see [Ranged Weapon Balance Pass](../Combat/Ranged_Weapon_Balance_Pass.md).

## Scope
This document explains how to add a new item capability through the component system.

It is the primary implementation guide for creating new item "types" in FutureMUD.

For components that own children, consume power, subscribe to events or advance a timer, choose the durable key, activation phase, clock and teardown owner before implementing the hooks. The lifecycle guide traces the engine calls and lists the cases to exercise. [Item and component lifecycle](Item_Lifecycle.md)

### Climbing aids and locksmithing bonuses

`climbingaid` adds a native `Climbing Aid` component. Builder options are `bonus <number>`, `held` and `worn`; both equipment modes default on. Worn eligibility is independent of body location. Vertical and tree-to-tree climbing use the strongest eligible equipped aid, without stacking or granting climbing ability. Saved XML fields are `CheckBonus`, `WorksHeld` and `WorksWorn`. The component has no consumable instance state.

Climbing aids advertise the exclusive `IClimbingAidPrototype` capability. Equipment Bonuses advertises the aggregate `IEquippedItemBonusProviderPrototype` capability, matching the runtime's collection of all eligible bonus providers on an item.

Locksmithing tools retain their existing integer difficulty adjustment. The optional `checkbonus <number>` sets a separate flat target-number bonus for picking and relocking; missing `CheckBonus` XML means zero. It does not affect installation, fabrication, inspection or configuration permissions. Both tool families use `CheckEvaluationContext.FlatBonusParameterName` in check custom parameters, applied before any optional maximum-target cap. An absent value means zero, and the parameter does not bypass native timebound outcome retention. Ordinary weather/effect difficulty bonuses remain separate.


### Locking doors

For `LockingDoor` emotes with an actor, including `olock` and `ounlock` on the opposite side, `$0` is the actor, `$1` the door and `$2` the key. In the separate no-actor emotes, `$0` is the door. On load, the two old default messages that described the actor as locked or unlocked use `$1` to describe the door. Other custom emotes are preserved.

## Actor-driven physical operations

Use `ItemManipulationGuard.CanManipulate` in actorful feasibility, diagnostic and execution methods before resource use or mutation. Include the component parent and any separately manipulated tool, connector or target. Delayed work must recheck before each step. Generic operation requires a usable manipulator, not an empty hand; component-specific plans and lawful-action checks still apply. Actorful `Empty` preflights every source item with `CanTake` before clearing anything.

A null actor retains system/load/morph operations. Raw transfer and signal primitives remain available to those operations. Telekinesis supplies an internal actor-specific eligibility scope and revalidates on execution; body inventory requirements still apply. Neural control of internal implants installed in the actor remains non-manual; external endpoints are not exempt. Configured zero-hand instruments, scans of the actor's configured biometric part, projectile resolution and breath-operated blowgun firing use their own capability rules. See [the audit ledger](Physical_Manipulation_Audit.md).

## Treatment supplies

Use a single `Treatment` component when several actions share one balance. Set `treatment`, `uses`, `stages` and optionally `refill`. To link one action to a fixed contact dose, use `medication <action> <drug> <grams>`. A linked supply requires finite uses and cannot share its item with another treatment, an `IApplyPrototype` or an `IStackablePrototype`. For independent applications put separate items in a container. The [bedside supply guide](../Health/Medical_Supplies_and_Medicated_Treatments.md) includes a tested builder sequence and a comparison of stage values.

## Playing cards

Attach one `PlayingCardPack` to a single holdable, non-stackable item. The [card guide](Playing_Cards_Proposal.md#building-a-pack) covers templates, copies, individual ranks, suits, artwork, wear and the disconnect timer. The component and the seeder share [PlayingCardPattern](../../FutureMUDLibrary/GameItems/Prototypes/PlayingCardPattern.cs). The printing supplies new packs only. Physical copies of a closed pack receive fresh identities for the cards actually present, retaining wear and shortages.

The engine creates the read-only `PlayingCard` support prototype at startup. A new instance starts empty. [CardSession](../../MudSharpCore/GameItems/Cards/CardSession.cs) can bind one to a seated hand, or use an empty one for a committed extraction. Manual load is disabled. A loose card has a face and back of its own and survives ordinary inventory transfers.

Use a `GameRules` component to [publish a game](Playing_Cards_Proposal.md#creating-a-variant). Its current revision supplies the rule catalogue. An optional copy on a physical item shows the rules when examined. A card or dice item needs only its usual holdable and play components. Games start with free counters. Configure [regulars](Playing_Cards_Proposal.md#configuring-a-regular) and [licences](Playing_Cards_Proposal.md#licensing-a-game) separately.

## Single dice and sets

Use the `dice` component for both loose dice and inseparable sets. For a pair of ordinary dice use `template d6` followed by `count 2`. The template replaces the faces and resets their weights. It accepts d4 through d100 and leaves the count alone. The optional `DicePerItem` attribute on `Definition` defaults to 1 and accepts 1 through 100. A stack of three pairs therefore rolls six dice. Use separate items when players should be able to pass one die around.

The face numbers in builder commands start at 1. `face 6 weight 150%` gives that face one and a half times the weight of a face at 100%. The older `face weight 6 150%` order also works. Weights must be finite and non-negative, with a positive finite total. Swapping faces moves their weights with them. Removing a face renumbers the remaining weights and cannot remove the last possible result. The saved weight keys start at 0.

## Oral consumption emotes

Pill prototypes accept `emote <text|default>` to customise their oral-consumption echo. The emote receives `$0` as the consumed item, `$1` as its optional container and `$2` as its optional table. Missing or empty `ConsumptionEmote` XML retains the normal swallowing echo. Drug dosing, `OnSwallowProg`, consumption events and item deletion retain their native order. This permits oral medicines such as drinkable antidote vials without a parallel consumption system. The `swallowitem(character,item)` prog helper performs native swallowing with character-state, general action-blocking, access and anatomy checks.

## The Real Workflow
Adding a new item capability usually means all of the following:
1. Decide whether there should be a public interface in `FutureMUDLibrary`.
2. Create or update the component prototype class in `MudSharpCore/GameItems/Prototypes`.
3. Create or update the runtime component class in `MudSharpCore/GameItems/Components`.
4. Register the component type with `GameItemComponentManager`.
5. Add builder help and any custom component editing commands.
6. Attach the component prototype to one or more item prototypes with builder commands.
7. Load and test the resulting items in-game.

The template in `Item Templates/GameItem` helps with steps 2 through 4, but it does not solve the design work, interface design, or gameplay integration for you.

## Media component authoring

Media components start with the shared `IMediaSource`, `IMediaSink`, `IMediaAudioSink`, `IMediaCaptureSource`, `IMediaStorageMedium`, and `IMediaDeck` contracts in `FutureMUDLibrary`. Give every endpoint a durable key and explicit direction, define audio/video capability compatibility, and route through `IMediaChannelService`; do not reuse `ComputerSignal`. Physical endpoint topology still implements `IConnectable`. An audio sink authors a default output volume and persists per-device player overrides. A sink should define a distinct input endpoint when it can also republish media, append provenance on output, and accept no packet that has already visited it. Loud playback uses normal noise propagation; a camera that encounters its own loud stream provenance emits only the terminal non-propagating feedback echo.

Use a purpose-built sensor perceiver for any capture source. It must honour normal visibility, layers, planes, illumination, and audibility, and must exclude OOC/staff/non-observable output. Persist durable recording data through `IMediaRecordingService` rather than component XML. The detailed packet, snapshot, quota, and lifecycle contract is in [Computer and Electronics A/V Framework](../Technology/Media_System_Runtime_and_Workflows.md).

For internal-memory cameras, add `Digital Media Recorder` to the same item as `Camera` and configure matching capabilities. Its `capacity` is measured in bytes. For removable-media cameras, use `Media Deck` with `siblings` enabled plus a normal container; do not add a second recorder component. Implant recorders own their camera viewpoint and use the implant builder settings for body, bodypart, space, damage grace, and power alongside media capability, sensitivity, interval, endpoint, input, output, and capacity settings.

## Step 1: Decide on the Public Contract
### Reuse an existing interface when possible
Many item systems already query for public interfaces in `FutureMUDLibrary/GameItems/Interfaces`.

If your new item capability is just another implementation of an existing concept, reuse the existing interface. Examples:
- a new kind of container should still satisfy `IContainer`
- a new kind of light source should satisfy `IProduceLight`
- a new kind of weapon should satisfy the relevant weapon interfaces
- a new power, liquid, or telecom item that physically plugs into something should implement `IConnectable` and usually also a matching `ICanConnectTo...Grid` interface

### Add a new interface when the capability is new
If the capability is genuinely new and other systems need to query for it, add a new interface in `FutureMUDLibrary` first.

That interface should:
- describe the behaviour other systems care about
- avoid binding callers to a concrete component class
- stay focused on the game-facing contract, not internal XML or builder details

The runtime component in `MudSharpCore` should then implement that interface.

Crew-served artillery is the reference for a shared capability that must not inherit an unrelated interaction model. Add `IRangedWeaponPlatform` for common load/aim/fire callers, retain `IRangedWeapon` for wieldable weapons, and implement `IArtilleryPiece` directly for a local-cell platform. The paired `ArtilleryAmmunition`, `ArtilleryChamber`, `ArtilleryMount`, and `WeaponCarrierAttachment` prototypes must each have a matching exclusivity marker in `GameItemComponentPrototypeInterfaces.cs`, a database loader, a builder loader, type help, version-tolerant XML defaults, and lifecycle handling for contained or connected items.

Do not represent a black-powder loading step as a stage flag alone. Consumables must be real contained `IGameItem`s and tools must be real inventory-plan targets. Split measured powder through the selected `ICommodity` item so material, tag, characteristics, owner, and spoilage provenance are retained; never create a replacement commodity independently of the located source. Use typed ammunition components for projectiles and stable functional tags for tools, wadding, cord, ignition sources, and fuses; a flintlock or wheellock may additionally distinguish the tagged ignition source by physical material. Persist, log in, quit, delete, weigh, float, unload, and copy these children through the ordinary component lifecycle.

If the feature also needs shared immutable value objects rather than only a query surface, place those models in `FutureMUDLibrary` too. The recorded-audio implementation is the reference pattern:
- immutable playback data lives in `MudSharp.Form.Audio`
- gameplay-facing item queries live behind interfaces such as `IMediaStorageMedium` and `IAnsweringMachine`
- XML helpers live with the shared models so stage-1 persistence can stay inside normal item/component XML without feature-specific database tables

Zero-gravity components are another reference for small gameplay contracts:
- `ZeroGravityAnchor` implements `IZeroGravityAnchorItem` and needs no runtime XML state
- `ZeroGravityTether` implements `IZeroGravityTetherItem` and stores only its builder-authored maximum room length
- `RcsThruster` implements both `IZeroGravityPropulsion` and `IConnectable`, consuming gas from a connected `IGasSupply`

When adding similar movement equipment, keep the public movement contract in `FutureMUDLibrary/GameItems/Interfaces` and keep connector/gas details inside the concrete component pair.

Surface-water vehicle propulsion follows that same interface-first rule. `Vehicle Oar` implements `IVehicleOar` and exposes only a positive efficiency multiplier; the vehicle service discovers it while the item is held or wielded and combines that value with clamped parent-item condition. `Outboard Motor` implements `IOutboardMotor` and exposes a positive output multiplier plus either fuelled or electric energy configuration. It is intentionally compositional rather than a complete engine item by itself:

- every motor parent item must also have `Vehicle Installable` so it can occupy a vehicle installation point;
- a fuelled motor needs `fuel <liquid> <volume>` and a same-item `ILiquidContainer`;
- an electric motor needs `power <watts>` and a same-item `IProducePower`, normally `BatteryPowered` or a battery-fed `PowerSupply`;
- an optional same-item `IOnOff` participates automatically and must be switched on;
- `output <multiplier>` and oar `efficiency <multiplier>` must remain positive.

These component prototypes store their builder values in compatible XML and have no mutable live XML state. Submission rejects non-positive oar/output multipliers, a fuelled motor without a liquid and positive per-move volume, or an electric motor without a positive power spike. Propulsion selection, contributor outcomes, installed-motor identity, and resource charging belong to the vehicle domain rather than component XML. Use `comp typehelp VehicleOar` and `comp typehelp OutboardMotor` for the exact builder surface.

Terrestrial engines use a separate, extensible `IVehicleEngine` contract. Vehicle movement queries only `FormFactor`, `MaximumPowerInWatts`, `IsRunning`, `WhyNotRunning`, and `EmitOperatingNoise`; it does not depend on a concrete engine class. Every engine item also needs `Vehicle Installable`, and the engine form factor must match the installation point's mount type.

- `Combustion Engine` is the initial liquid-fuelled implementation. Author `formfactor`, `output`, `fuel`, `consumption`, and `noise`; put an `ILiquidContainer` on the same parent item. Its live component persists switch state and consumes the configured fuel continuously while running.
- `Electric Engine` is the initial electrical implementation. It derives from the powered-machine base, so `wattage`, `mountpower`, `switchable`, power emotes, and optional power progs work through the existing electrical topology. It additionally authors `formfactor`, mechanical `output`, and `noise`.
- Submission rejects blank form factors, non-positive mechanical power, missing or non-positive fuel configuration, and non-positive electrical draw. Use `comp typehelp CombustionEngine` and `comp typehelp ElectricEngine` for the exact commands.

New engine families should implement `IVehicleEngine` and use the shared `IVehicleEnginePrototype` exclusivity interface. Keep fuel chemistry, power storage, steam pressure, magic, or other implementation-specific state inside that component; the vehicle service should continue to aggregate only the common mechanical-power contract.

### Ordinary-item salvage

Use the revisioned `Salvageable` component to opt an ordinary item prototype into the player `salvage` command. This is separate from corpse and severed-bodypart salvage: it does not use races, anatomy, `IButcherable`, decay, skinning, or product subcategories.

The component proto owns the check trait and difficulty, one optional required held-tool tag, ordered timed stage emotes, and explicit products. Builder commands are:

- `trait <trait>` and `difficulty <difficulty>`
- `tool <tag|none>`
- `stage add <seconds> <emote>` and `stage remove <number>`; stage emotes use `$0` for the salvager, `$1` for the source and `$2` for the optional held tool
- `commodity fixed <material> <success weight> <failure weight> [<tag>]`
- `commodity fraction <material> <success percent> <failure percent> [<tag>]`
- `item <prototype> <success quantity> <failure quantity> <success chance> <failure chance>`
- `product remove <number>`

Products are always explicit; source material and description never select them. Both success and failure consume the source after the final stage, with the authored branch controlling reduced failure recovery. The worst-case product mass for each branch must fit the source prototype's base mass (multiplied by stack quantity); item chance does not discount this validation. Product amounts and chances must be finite; fractional outputs and chances are between 0% and 100%, and a salvage action may create at most 100 item products. Product construction is rollback-safe: a failure leaves the source and no partial recovered products.

The current-instance guard refuses an item that contains liquid or another item, or has any attached or connected item. This ensures deleting the source cannot silently delete independent state. It deliberately does not test size, carryability, fixture status, or movement prevention: component attachment is the definition-level eligibility boundary. The staged action is not saved, so interruption or restart before completion leaves the source intact and creates no products.

Computer-program and signal-automation work should follow the same rule:
- shared contracts such as `IComputerHost`, `IComputerFileSystem`, `IComputerExecutable`, `ISignalSource`, and `ISignalSink` belong in `FutureMUDLibrary/Computers`
- broader mutable file-owner contracts such as `IComputerFileOwner` belong in `FutureMUDLibrary/Computers` when item components need to expose files without also exposing executable storage
- item-facing component contracts such as `ISignalSourceComponent`, `ISignalSinkComponent`, and `IMicrocontroller` belong in `FutureMUDLibrary/GameItems/Interfaces`
- concrete behaviours such as `ComputerHost`, `ComputerStorage`, `ComputerTerminal`, `NetworkAdapter`, `NetworkSwitch`, `WirelessModem`, `Microcontroller`, `PushButton`, `MotionSensor`, or `ElectronicDoor` should still be separate runtime components and component protos in `MudSharpCore`
- avoid collapsing multiple distinct automation behaviours into one generic "sensor" or "actuator" component unless the gameplay contract is genuinely identical

## Step 2: Start from the GameItem Template
The repaired `Item Templates/GameItem` template should now generate a coherent pair:
- `ExampleGameItemComponent`
- `ExampleGameItemComponentProto`

Use it as the first scaffold, then immediately adapt it to the real feature.

What the template gives you:
- a correctly named component class
- a correctly named component proto class
- matching constructors and `Copy(...)`
- registration hooks for builder and database loading
- XML load/save hooks
- default builder help and `ComponentDescriptionOLC(...)`

What the template does not decide for you:
- whether a public interface is required
- what runtime state belongs on the component
- what builder-editable configuration belongs on the proto
- whether the component decorates descriptions
- whether it affects weight, movement, position, destruction, morphing, or purge warnings
- whether it should be primary, read-only, or manually loadable

## Step 3: Build the Component Proto
### Responsibilities of the proto
The component proto is the builder-authored and revisioned definition.

Put the following here:
- editable configuration values
- XML serialisation and deserialisation
- builder commands for changing the configuration
- help text that appears through `comp typehelp` and `comp set help`
- `CreateNew(...)` and `LoadComponent(...)`
- registration through `RegisterComponentInitialiser(...)`
- capability marker interfaces that mirror the runtime component interfaces

Persist numeric XML values with culture-independent XML conversions on both sides. Wearable layer consumption and damage ratios use `XElement`/`XAttribute` numeric serialization and explicit numeric casts when loading. Default-culture `double.Parse` is not the inverse: a fractional layer weight can fail or change magnitude on a comma-decimal server. Preserve absent-element defaults for legacy revisions and test both load and save/reload under multiple host cultures.

### Prototype capability markers
The Armageddon Ember Seed and native Topical Cream dose expose their matching exclusive capability markers together with `IApplyPrototype`. Ordinary Ember copies remain unbound and cannot detonate; the owned seeder prototype is classified as dependency-bound stock. Native one-use binding, committed consumption, callback fences and fever integration are described in [S3 special mechanics](../Armageddon/Magic/S3_Native_Special_Mechanics.md).

When a runtime component implements a public `IGameItemComponent` capability interface, the matching component proto should implement the corresponding marker in `FutureMUDLibrary/GameItems/Prototypes`.

For example:
- a runtime component that implements `IContainer` should have a proto that implements `IContainerPrototype`
- a runtime component that implements `IWearable` should have a proto that implements `IWearablePrototype`
- a runtime component that implements `ILiquidContainer` should have a proto that implements `ILiquidContainerPrototype`, which also implies the relevant parent capability markers
- inherited public component capabilities need markers too; for example `ICorpsePrototype` also advertises `IBodyRemainsPrototype` and `IButcherablePrototype`

These markers let item prototypes catch invalid component combinations before review. Most capability markers are exclusive, because runtime code usually calls `GetItemType<T>()` or `IsItemType<T>()` and expects one authoritative component. Aggregate service markers such as `IConnectablePrototype`, `IConsumePowerPrototype`, `IProducePowerPrototype`, `ISignalSourceComponentPrototype`, `IChangeTraitsInInventoryPrototype`, and grid-connection markers remain composable.

If you add a new public `IGameItemComponent` interface, add its matching `I...Prototype` marker at the same time and classify it as exclusive unless the runtime deliberately aggregates multiple sibling components of that interface.

### Sibling component requirements
Use `IGameItemComponentPrototypeRequirementProvider` when a component prototype relies on another component on the same item. Declare requirements as runtime capability interfaces, not concrete component classes or prototype names. This lets a requirement for `IRangedWeapon`, for example, be satisfied by any current or future ranged-weapon component that advertises the corresponding prototype marker.

`GameItemComponentPrototypeRequirements` resolves and validates these dependencies. Builders may attach components in either order, but `item show` and the attach/detach workflow warn while requirements are missing. An incomplete item prototype cannot be submitted or approved. Requirements deliberately exclude the requiring component itself: a declared dependency must be supplied by a sibling component.

`FirearmAttachment` is the first builder-configurable requirement provider:
- `require add <capability> [reason]`
- `require remove <capability>`
- `require clear`

The seeded modern bayonet mount requires `IMeleeWeapon`; the underbarrel launcher mount requires `IRangedWeapon`; and the weapon-light mount requires both `IProduceLight` and `IProducePower`. `ImpactDetonator` has a fixed requirement for `IDetonatable`, because it is only a trigger policy and cannot supply an explosive payload itself.

The other explosive trigger prototypes use the same fixed sibling requirement. Use `countdowndetonator`, `clockdetonator`, `signaldetonator`, or `pinpulldetonator` for the trigger and attach a `Bomb` component separately for the payload. `CountdownDetonator`, `ClockDetonator`, `SignalDetonator`, and `RadioDetonator` advertise the exclusive `IArmableExplosiveTriggerPrototype` role, so an item prototype can have only one authoritative `arm` / `disarm` target. `PinPullDetonator` advertises its separate exclusive pin-pull role.

The principal builder settings are:

- `CountdownDetonator`: `default`, `minimum`, `maximum`, `playerdelay`, `disarmable`, `armemote`, and `disarmemote`.
- `ClockDetonator`: `calendar`, `clock`, `timezone`, `disarmable`, `armemote`, and `disarmemote`. The selected clock must drive a calendar.
- `SignalDetonator`: `source <component> [<endpoint>]`, `threshold`, `mode <above|below>`, `activation <edge|level>`, `power`, `watts`, `disarmable`, and the arm/disarm emotes. Edge is the safe default because an already-active input does not detonate merely because the item was armed or repowered.
- `PinPullDetonator`: `delay` and `emote`. Its deadline cannot be cancelled once started.

Do not introduce a second physical-only detonator API for future traps. A tripwire, pressure plate, opening trigger, or similar component should expose an `ISignalSourceComponent` numeric endpoint: a momentary mechanism emits a pulse suitable for edge activation, while a maintained mechanism exposes a level. The signal detonator remains deliberately agnostic about the source's physical or electronic implementation.

### Opt-in condition maintenance
Use `IConditionDegradingComponent` when a component should optionally consume `IGameItem.Condition` as it is used. The interface extends `IAffectQuality`, and the matching `IConditionDegradingComponentPrototype` marker is aggregate, so a component can contribute a maintenance quality penalty without becoming the item's only quality-affecting component.

Supported component protos expose the shared builder commands:
- `condition on|off`
- `condition use <formula>`
- `condition quality <formula>`
- `condition defaults`

Legacy XML and fresh component protos must load disabled by default. Do not make old weapons, armour, shields, measuring instruments, or firearms begin degrading merely because the code now supports it; builders opt specific component revisions in.

Runtime condition formulas use exception-safe numeric evaluation. Invalid, missing-parameter, unknown-function, nonnumeric, or non-finite results apply no condition loss or quality penalty for that evaluation. The expression engine's dice count/side bounds also apply; extreme finite quality penalties are clamped to the supported quality range before integer conversion and component aggregation.

Use the shared `ConditionMaintenanceProfile` helper for XML load/save, builder parsing, formula validation, and clamping. Its formula variables are `condition`, `rawquality`, `basequality`, `usekind`, `outcome`, `degree`, `damage`, `absorbed`, and `passed`. The default quality formula applies no penalty above 20 percent condition and becomes progressively harsher only at very low condition. Hybrid combat profiles should branch their stock use-loss formula on `usekind`, so ranged firing and shield blocks can use the higher default while melee attacks, parries, and warding weapon uses keep the lower melee default.

Place use hooks after the use attempt has resolved so the current action uses the pre-use quality. Combat components should map melee attacks, parries, warding attacks, shield blocks, ranged shots, and armour absorption to the matching `ItemConditionUseKind`. Non-combat components should hook meaningful operation attempts such as a completed measurement or a breathing-filter gas consumption tick.

### Registration requirements
Every normal component proto must register itself with `GameItemComponentManager` using a static `RegisterComponentInitialiser(...)`.

Typical registration includes:
- `AddBuilderLoader(...)` for `comp edit new <type>`
- `AddDatabaseLoader(...)` for boot-time loading from the stored type string
- `AddTypeHelpInfo(...)` for type listings and builder help

Component registrations must also identify technology-specific builder entries. Use `AddModernTypeHelpInfo(...)` for contemporary industrial, electrical, electronic, computing, firearm, appliance, and medical-device types, and `AddFuturisticTypeHelpInfo(...)` for explicitly science-fictional types such as implants, lasers, zero-gravity hardware, and fictional power sources. Leave general-purpose physical capabilities on `AddTypeHelpInfo(...)` so historical games retain reusable containers, locks, wearables, weapons, and similar composition tools.

The static settings `ShowModernItemComponentTypes` and `ShowFuturisticItemComponentTypes` control whether those tagged registrations appear in `comp types`. Both default to `true`. They are discovery filters only: disabling either setting does not unregister loaders, prevent `comp edit new <type>`, block stored components from loading, or remove direct `comp typehelp <type>` access.

For automation and signal-capable types, use the type-summary text intentionally:
- signal emitters should usually advertise a coloured `[signal generator]` tag
- signal-driven sinks should usually advertise a coloured `[signal consumer]` tag
- components that both accept and emit signals, such as relays or microcontrollers, should usually advertise both

Use the builder loader names intentionally:
- one primary name should be the main builder-facing type keyword
- optional aliases can be added as non-primary names

### Ranged weapon components
Ranged weapon component families should reuse `IRangedWeapon` and `IRangedWeaponPrototype` unless they are introducing a genuinely new combat contract. The stock weapon components are authored as ordinary component/proto pairs and then bound to a `RangedWeaponType` definition that supplies the combat skill, range, load model, accuracy formula, damage formula, stamina costs, and timing.

Current builder-facing ranged component loaders include `bow`, `crossbow`, `firearm`, `sling`, and `blowgun`. `sling` and `blowgun` both store only their selected ranged weapon type in component XML, with `sling` also storing a readied stamina drain tick value. Their live components load, ready, unready, and fire through the existing ranged-weapon command surface. Slings use the shared `ReadiedRangedWeaponDrainStamina` path while readied, as bows do; the component decides whether readied use requires a free hand.

Modern `Gun`, `InternalMagazineGun`, and `BoltAction` prototypes may additionally author attachment slots, fire modes, and an action cycle. Use the `firearmattachment` loader for compatible accessory items; combine that component with existing light, switchable, melee-weapon, or ranged-weapon components for active accessories. Full syntax and compatibility rules are in [Modern Firearms, Attachments, and Alternate Fire Modes](../Combat/Modern_Firearms_and_Attachments.md).

For launched explosive ammunition, combine `Bomb` with `ImpactDetonator` on the bullet prototype referenced by the `Ammunition` component. `Bomb` supplies explosion behaviour; `ImpactDetonator` makes the shared firearm firing path invoke it only after the projectile has resolved where it landed. Do not put `ImpactDetonator` on timed or remotely triggered explosives.

Do not add `GetDamage` or another damage-expression path to sling or blowgun components. Their `Fire` methods consume the loaded ammunition and delegate to `IAmmo.Fire`; `AmmunitionGameItemComponent` constructs the actual damage from the selected ammunition and ranged-weapon type. Load failures must return a player-facing feasibility reason rather than throw, including for an unexpected or newly-added inventory-plan state.

Do not create bespoke ammunition components for ordinary projectile variants. Sling bullets and blowgun darts use the generic `Ammunition` component and rely on the `AmmunitionType` row's `RangedWeaponTypes` and `SpecificType` fields to match the weapon's `RangedWeaponType` and specific ammunition grade. Poisoned or drugged darts layer through the existing `WeaponPoisonCoating` and ammunition wound-delivery systems instead of changing the base ammunition contract.

### Writing and inscribing components

`PaperSheet` and `Book` implement `IConsumablePaper`. FutureProg `canconsumepage(character, item [, allowWritten])` previews consumption, and `consumepage` commits it. The item must be in the character's external inventory and native manipulation checks apply. A book must be open. By default the first surviving blank book page is selected without altering written/drawn pages; the preview never turns the book. Explicit `allowWritten = true` selects the current page, permitting deliberate destruction. Loose sheets with writing, drawings or a title require that explicit option; stacked sheets must first be separated. Consuming a sheet deletes it; consuming a book page records the native torn-page state and preserves the binding. This is physical consumption, not deletion of shared immutable writing records.

Books and paper sheets expose the exclusive `IConsumablePaperPrototype` marker alongside their runtime `IConsumablePaper` contract. This prevents a prototype from attaching two competing sources of consumable pages and keeps prototype lookups consistent with runtime page consumption.

Use `PaperSheet` for paper-like loose sheets and scrolls, and `Book` for paged codex-style objects. Both expose the standard `IWriteable` and `IReadable` contracts.

Use `ScribingImplement` when an implement should behave like a configurable writing tool instead of one of the modern fixed components such as `Biro`, `Pencil`, or `Crayon`. The prototype stores `ImplementType`, `Colour` or `ColourCharacteristic`, and `TotalUses`. Set `TotalUses` to `0` for non-consuming stylus-style tools.

Handwriting on a sheet, book page or inscribable surface uses the passage's occupied document length multiplied by its script's ink-use percentage. Round fractional uses up once per passage. Page capacity uses document length alone. A 0% ink setting consumes no implement uses, and the usual compatibility and priming rules still apply. Drawings use their drawing size.

Use `InscribableSurface` for wax, clay, wood, ostraca, or other non-paper surfaces. The prototype stores `MaximumCharacterLengthOfText` and an `AllowedImplementTypes` list. Builders should configure the accepted implement types narrowly: wax and clay generally use `Stylus`, wooden blocks may use `Stylus`, `Chisel`, or `Charcoal`, and ostraca may use ink or charcoal implements.

`BlowgunGameItemComponent` also enforces the physical breathing requirement. It cannot be readied or fired by a body that does not breathe, cannot currently breathe, lacks a mouth bodypart, or has anything worn over the mouth. This covers breathing filters and apparatus without a separate item-type check because those components are supplied by mouth-worn items in the breathing system.

`IRangedWeapon.CanFireWhileHidden` is deliberately narrow. Leave the default false for normal ranged weapons. Only components that should preserve hiding through `fire -> Engage/JoinCombat`, such as `BlowgunGameItemComponent`, should return true and use obscured output for ready/load/fire emotes.

### Seal and measuring components

Use `SealStamp` for signets, cylinder seals, office stamps, or similar authority-bearing tools. The prototype stores the design text, issuer, owner/clan/office metadata, material text, forgery difficulty, and optional authority prog. The matching runtime component is stateless; it exposes the stamped metadata through `ISealStamp`.

Use `Sealable` as a separate attachable component rather than folding seal state into containers, books, scrolls, or writing surfaces. This lets the same tamper-evidence behaviour compose with `IContainer`, `IWriteable`, `IReadable`, openable items, and other ordinary item capabilities. The prototype stores allowed media, inspection difficulty, and broken-residue behaviour. The live component stores the active seal snapshot, sealing actor/time evidence where available, medium descriptor, broken state, and residue state.

Use `MeasuringInstrument` for physical measurement tools that should produce falsifiable reported quantities. The current implementation supports `Weight` and `FluidVolume` modes. Length, cubit, and surveying tools can be authored as ordinary props where no coded target dimension is needed; the stock wooden rod intentionally follows that path. The prototype stores mode, precision, capacity, base drift per use, display unit text, and wrong-calibration limits. The live component stores stable drift direction, use count since calibration, calibration state, and any deliberate base-unit or percentage bias.

Measuring instruments can also opt in to shared condition maintenance. The stock loss formula is `0.0001` per measurement. Effective quality penalties from low condition feed the existing calibration-drift calculation, so a poorly maintained instrument becomes less reliable without a measuring-specific penalty path.

### Incense and offering components

Use `IncenseBurner` for room-scale aromatic burning rather than handheld smoking items. The prototype stores the required fuel tag, maximum contained fuel weight, seconds burned per unit of fuel weight, scent range, lingering multiplier, source and distant scent text, scent tracking difficulty, and optional inhaled drug pulse settings. The runtime component is its own transparent `IContainer` and an `ILightable`; builders load fuel with ordinary `put`, start it with `light`, and stop it with `extinguish`. Scent text appears through ambient description effects and can be discovered by smell checks in `tracks`.

Use `OfferingReceiver` for altars, votive basins, funeral trays, libation tables, and similar ritual foci. The item-offering side stores optional allowed and blocked tags, capacity, maximum item size, consumption mode (`ManualBurn`, `BurnOnOffer`, or `RecordOnly`), optional residue item prototype, `CanOfferProg`, `OnOfferProg`, `OnBurnProg`, and accepted/rejected/burn emotes. The runtime component is also its own transparent `IContainer`, so ordinary `put` and `take` still work, while `offer <item> at <focus>` and `burn <item> at <focus>` provide ritual-aware item workflows.

Enable consumptive libations with `liquids on`, then configure `liquidallow`, `liquidblock`, `liquidminimum`, `liquidmaximum`, `liquidcanprog`, `liquidwhyprog`, `liquidofferprog`, `oracleprog`, `liquidecho`, and `liquidrejectecho`. Blocked liquid tags win; an empty allowed list is unrestricted; and every constituent liquid in a mixture must satisfy an allowed family. Liquid-enabled definitions remain backward compatible because missing fields default to disabled/unrestricted/zero.

`liquidecho` must contain the literal `{0}` token for the coloured liquid description. The runtime replaces that token literally rather than treating builder text as a composite .NET format string, so other braces remain ordinary emote text and malformed legacy definitions cannot throw during `libate`.

`CanOfferProg`, `OnOfferProg`, and `OnBurnProg` receive `(Character actor, Item focus, Item offering)`. Liquid progs receive `(Character actor, Item focus, Item source, LiquidMixture liquid, Number amount)`; the gate is Boolean, the rejection/oracle progs return Text, and the success hook returns Void. `OfferingReceiver` raises item offering/burning events plus `LiquidOfferingReceived` and `LiquidOfferingReceivedWitness`. The witness variants append the witnessing perceivable. Detailed history, ownership policy, cooldown, legal, clan, and religion rules belong in external consumers rather than the stock component.

Burning rechecks `CanOfferProg` with the acting character before any burn emote, hook, event or item consumption. Ordinary container insertion still stores an item without ritual hooks; it cannot bypass this burn authorization. The burn check evaluates the gate without counting an already-contained offering against capacity again. A missing gate retains the existing unrestricted ritual policy.

### Readable book components
Books remain one component family rather than splitting blank books and published books into separate component types. `BookGameItemComponentProto` owns reusable authored defaults, while `BookGameItemComponent` owns live page state, torn pages, current page, title, and the actual readable rows attached to each loaded item.

Builder-authored book defaults include:
- `title <text|clear>` for the default fresh-item title
- `content list` for direct readable references and collection references
- `content add <page> <language> <script> [provenance]` followed by editor text entry to create a new immutable printed writing
- `content copy <page> <writing id>` to reference an existing immutable writing
- `content drawing <page> <drawing id>` to reference an existing immutable drawing
- `content collection <collection> [append|page <number>]` to expand a writing collection into each fresh book
- `content edit <index>` to replace a direct writing reference with newly entered immutable printed text
- `content remove <index>` and `content clear`

Prototype contents are stored as page-scoped readable references, not mutable embedded text. Legacy embedded printed-content XML still loads for backwards compatibility, but it is converted into a `PrintedWriting` record and saved back as a readable reference. Freshly loaded books share immutable `Writing` and `Drawing` references from the prototype instead of cloning long books into duplicate rows. When a prototype references a writing collection, each new book expands the collection into ordinary page-level readable references; the live book does not remain linked to the collection as a virtual book, so later appends to one book page do not mutate the source collection or other books. Because the live book component serializes readable ids, book and paper readable components initialise after child readable rows have had a database hit; load paths also ignore missing readable ids so legacy corrupted XML cannot leave null readables in the live page list. The builder path validates page range and page capacity, and the runtime constructor repeats those checks defensively when loading prototype XML.

Writing collections are admin-authored virtual books of immutable readables. Use `writingcollection new`, `edit`, `add writing`, `add drawing`, `move`, `remove`, `clear`, `import markdown|json`, and `apply <collection> <book> [append|page <number>]` to keep related writings together, upload long texts, and apply them wholesale to live books. Prototype `content collection` should be preferred when a reusable book definition needs a whole uploaded packet.

Printed book content uses the `PrintedWriting` writing type with `WritingImplementType.Printed`. Printed writing has no character author; use its provenance text for publisher, source, anonymous, or generated-document attribution. V1 printed books remain writable: player handwriting can still be added to any non-torn page if the printed content leaves enough page capacity, and that action adds another immutable readable reference rather than mutating an existing row.

### Example: Container proto
`ContainerGameItemComponentProto` is a good reference because it shows the common editable-proto pattern:
- several builder-editable properties
- XML persistence for those properties
- targeted building commands
- readable `ComponentDescriptionOLC(...)`
- standard registration and factory methods

## Step 4: Build the Runtime Component
### Responsibilities of the component
The runtime component should hold live behaviour and live state.

Typical responsibilities include:
- implementing the public gameplay interface
- storing runtime state that changes per live item
- reacting to morph, destruction, or swap flows
- contributing to description decoration
- exposing movement or reposition restrictions
- managing contained, attached, or connected sub-items

### Common overrides to consider
Not every component needs these, but authors should deliberately consider them:
- `Copy(...)`
- `UpdateComponentNewPrototype(...)`
- `SaveToXml()`
- `LoadFromXml(...)`
- `DescriptionDecorator(...)`
- `Decorate(...)`
- `Delete()`
- `Quit()`
- `Login()`
- `Take(...)`
- `SwapInPlace(...)`
- `HandleDieOrMorph(...)`
- `PreventsMovement()`
- `PreventsRepositioning()`
- `ComponentWeight`
- `ComponentWeightMultiplier`
- `ComponentBuoyancy(...)`
- `WarnBeforePurge`

`HandleDieOrMorph` runs before the default replacement placement. Check whether the replacement already has a custodian before attaching, equipping or installing it. Return `true` when the hook has placed the replacement. Return `false` when the hook only transfers state or children, or when a destination declines the replacement. Use the captured spatial point for children spilled to the floor. The parent item owns registration, activation and `ItemFinishedLoading`. [Replacement lifecycle](Item_Lifecycle.md#leaving-play-replacement-and-deletion)

Component `Delete` may recursively destroy children, so keep conservation checks at
the parent orchestration boundary before it invokes components. Removal-authorized
spell-owned corpses run that check both before and after deletion observers. A held
attempt preserves live events/decay and never reaches component destruction. Observers
are attempted once; a thrown observer latches a refusal rather than replaying partial
side effects. Positive corpse replacement morphs require a verified transfer adapter
and currently hold before replacement construction or activation. Container, lock and
attachment reachability does not authorize deleting foreign objects. See
[spell-owned lifecycle](../Magic/Spell_Owned_Lifecycle.md).

For ordinary native items the engine can delete an approved containment graph in a single transaction. Other persisted native items record a checkpoint before callbacks and complete it after teardown and the save flush. Boot can repeat the final row removal from a completed checkpoint. If teardown was interrupted, preserve the item IDs and side-effect evidence for reconciliation. Design new destructive callbacks so they can either commit their owned state together or recognize an already-applied operation. [Item deletion lifecycle](Item_Lifecycle.md#leaving-play-replacement-and-deletion)

### Runtime state versus proto state
Use this rule consistently:
- if the value is authored once and reused by many items, it belongs on the proto
- if the value changes per live item, it belongs on the runtime component

For example:
- container capacity belongs on the proto
- current contents belong on the runtime component
- connector lists, wattage settings, flow rates, and telecom numbering preferences belong on the proto
- live grid membership, connected peers, battery charge, and flowing liquid state belong on the runtime component
- pending inbound fax jobs, printed-page buffers, and current ink or paper state belong on the runtime component even when the machine's telecom and print capabilities are defined by the proto
- exchange-level telecommunications defaults such as prefix, subscriber digits, and maximum ring count belong to the grid or grid-creator side, not to individual handsets
- default audible behaviour such as telephone and cellular ring volume belongs on the prototype, while the live component owns the current player-selected ring setting that can diverge at runtime

### Connectable item patterns
When a component can join a physical network, treat the connector list as part of the prototype definition and the actual links as runtime state.

Keep each prototype connector's `id` with that physical port when revising or reordering a connector list. Instance connection records use `portid` and `peerportid` to identify the two ends. Use the shared free-port enumeration and compare physical identity when allocating a port. For standard two-sided connectors, use `ConnectPair` after selecting both free ports. It creates link-specific descriptors and queues item connection callbacks until the two records are installed. It skips notifications for a pair that an earlier observer removed or replaced. Compatibility checks continue to use the connector descriptor. Preserve an unresolved legacy descriptor when several physical ports could match it. [Connector lifecycle](Item_Lifecycle.md#relationships-and-power)

That pattern is now used by items such as:
- telephones and telecommunications feeders
- liquid pumps and liquid-grid connectors
- battery-backed devices that can charge from a mains source
- electric feeders and power sockets

The important implementation detail is that the proto should expose the builder-editable connector shapes, while the component should restore connected items through `FinaliseLoad()` and react to `Connect` / `Disconnect` events.

### Pattern: telecom devices versus telecom endpoints
The telephone and cellular implementation is a good reference when a subsystem has to separate "the thing a player uses" from "the thing the network addresses":
- `ITelephone` models the live handset behaviour such as dialling, ringing, pickup, answer, hangup, and speech relay
- `IFaxMachine` is the fax-specific companion pattern when a telecom item also scans readable documents, queues inbound traffic, and prints onto physical paper
- `ITelephoneNumberOwner` models the addressed endpoint that owns the number on the telecommunications grid
- exchange-hosted voicemail is a split responsibility: the grid owns the hosted service configuration and central mailbox storage, while each `ITelephoneNumberOwner` owns the per-line opt-in flag
- when persisting telecom state, save and restore the specific endpoint component identity rather than only the parent item identity; this matters when one item hosts multiple telecom endpoints
- a wired handset may delegate numbering to a connected outlet, so moving the handset between outlets can change its number without changing the handset component itself
- a cellular handset usually implements both roles itself because the number stays with the device rather than a wall outlet
- an implant telephone also usually implements both roles itself, but it should combine the telecom interfaces with implant-facing ones such as `IImplantReportStatus` and `IImplantRespondToCommands` so the neural command surface stays separate from handheld manipulation
- a fax machine usually combines telecom endpoint behaviour with machine-style runtime state such as paper storage, ink usage, and an in-memory queue for inbound faxes that arrived before the printer could physically output them
- if the item participates in telecom wiring or telecom-grid power, also consider `ICanConnectToTelecommunicationsGrid`, `IConnectable`, `IConsumePower`, and `IProducePower`. New telephone and telecom outlet prototypes use matching powered `TelephoneLine` connectors. Saved connection types are loaded as authored.
- an answering machine is the reference for a chained endpoint: it can expose both itself and downstream handsets through `ConnectedTelephones`, while still either owning its own number or delegating numbering to an upstream outlet
- the answering machine also shows how to keep a reusable medium generic: an audio-capable `IMediaStorageMedium` owns immutable recording references, while the machine owns the telecom-specific greeting, message, and `ISelectable` control surface
- the telecommunications grid creator proto is the reference for exchange-authored defaults: prefix, subscriber digits, maximum rings, hosted-voicemail enablement, and the reserved service access number all belong there and flow into the runtime grid instance
- for this kind of split design, keep authored defaults such as wattage, connector shapes, ring volume, ring emote, premote, and default answer-after-rings on the prototype, and keep inserted media, saved recordings, live call state, and armed recording state on the runtime component

When authoring similar systems, decide early whether identity belongs to the device, the connection point, or both.

For creator-style components that own a grid instance, author them so they can recreate that owned grid from prototype settings and current location context during load. That recovery path is part of the runtime contract, not an optional migration step.

## Step 5: Attach the Capability to Item Prototypes
Once the component proto exists and is current, attach it to item prototypes through builder workflows:
- create or edit the component with `comp`
- create or edit an item prototype with `item`
- attach the component to the item with `item set add <id|name>`

The item prototype then becomes the reusable content definition that creates live items carrying the runtime component.

## Step 6: Test with Builder Workflows
At minimum, validate:
- the component can be created with `comp edit new <type>`
- the component can be edited and submitted
- the item prototype can attach and detach the component
- the item can be loaded with `item load`
- the loaded live item actually exposes the expected interface and behaviour

If the component sets `PreventManualLoad`, also validate the expected restrictions around builder loading and prog loading.

## Special Cases
### Read-only framework components
Some components are framework primitives rather than normal builder-authored components.

`HoldableGameItemComponentProto` is the main example:
- read-only
- auto-initialised
- not opened for ordinary editing

Do not use these as the model for a normal component authoring flow.

### Singleton system item components
Some components exist only so a runtime subsystem can generate trusted items. These should be stricter than ordinary read-only components.

`StableTicketGameItemComponentProto` is the current reference pattern:
- it registers a database loader, but no builder loader
- it is read-only and sets `PreventManualLoad`
- `InitialiseItemType(IFuturemud)` auto-creates the singleton component prototype and item prototype if they are missing
- the generated item prototype is also read-only, so builders cannot create or revise ticket definitions by hand
- live tickets are created through `CreateNewStableTicket(IStableStay)`, not through `item load` or component editing

Use this pattern for system-generated authority tokens where copied or hand-authored items would be a security problem. Runtime validation should bind the item to persistent system state, as stable tickets do with stay id, ticket item id, and a random token.

### When to add custom initialisation
If a component type must always exist or must be created programmatically for engine reasons, provide a static initialiser such as `InitialiseItemType(...)` in addition to normal registration.

Use this sparingly. Most new item capabilities should be ordinary component types authored through `comp`.

## Example Authoring Checklist
Use this checklist when adding a new capability:

1. Add or reuse a public interface in `FutureMUDLibrary`.
2. Generate a starting scaffold from `Item Templates/GameItem`.
3. Rename and align the generated pair with the real gameplay concept.
4. Move reusable definition to the proto and live state to the component.
5. Implement XML save/load on both sides where required.
6. Implement registration through `RegisterComponentInitialiser(...)`.
7. Add builder help and focused building commands.
8. Implement any necessary runtime interfaces and behaviour.
9. Attach the component to an item prototype and load a test item.
10. Validate update, morph, and destruction implications if the feature is stateful.

## Common Mistakes
- Putting gameplay queries against the concrete component class instead of a public interface.
- Storing authored definition on the runtime component instead of the proto.
- Forgetting to register the database loader, which breaks boot-time loading.
- Forgetting to update `ComponentDescriptionOLC(...)` and type help, leaving builders without guidance.
- Ignoring copy or morph behaviour for stateful components.
- Assuming the template is enough on its own. It is only the skeleton.

## Recommended Reference Implementations
- `ContainerGameItemComponentProto` and `ContainerGameItemComponent`
- `WearableGameItemComponentProto` and `WearableGameItemComponent`
- `HoldableGameItemComponentProto` and `HoldableGameItemComponent` for the read-only special-case pattern
- `RidingGearGameItemComponentProto` and `HitchGearGameItemComponentProto` for semantic capability components where ordinary wearable or holdable items gain domain roles without becoming special item classes

## Riding And Hitch Gear Authoring
Riding and hitch gear are ordinary item components layered onto normal items:

- `RidingGear` declares one or more tack roles: saddle, saddle pad, bridle, reins, bit, stirrups, pack saddle, harness, and bitless control.
- `RidingGear` can add signed control and stability modifiers. Missing tack applies default penalties at runtime, so builders can still author bareback or rough riding scenes.
- `HitchGear` declares connector roles: tow bar, yoke, harness, lead rope, rope, chain, and traces.
- `HitchGear` also exposes the legacy drag-aid multiplier and maximum users because it implements `IDragAid` for compatibility.
- Non-direct vehicle tow point types use these roles to decide whether a physical connector item is valid. Direct/manual pull points such as `hand`, `manual`, `direct`, `none`, and `pull` remain item-free.

Seeded component prototypes include saddle, saddle pad, bridle, reins, bit, stirrups, pack saddle, bitless bridle, riding harness, lead rope, yoke, harness, rope, chain, traces, and tow bar templates.

## Signal Automation Authoring
The current computer-automation slice is a good reference for "shared contracts, separate concrete behaviours".

Implemented builder-facing component types:
- `computerhost`
- `computerterminal`
- `computerstorage`
- `networkadapter`
- `networkswitch`
- `wirelessmodem`
- `pushbutton`
- `toggleswitch`
- `motionsensor`
- `lightsensor`
- `rainsensor`
- `temperaturesensor`
- `timersensor`
- `keypad`
- `filesignalgenerator`
- `microcontroller`
- `automationmounthost`
- `automationhousing`
- `signalcable`
- `signallight`
- `electronicdoor`
- `electroniclock`
- `relayswitch`
- `alarmsiren`

Current authoring pattern:
- host and file-storage components author executable and file-owner behaviour, while transport-facing components author connectivity, addressing, and access-scope rules
- `networkadapter` authors preferred address, whether it participates in the public network, an optional exchange-private subnet name, and zero or more VPN memberships
- `networkswitch` authors powered-machine settings plus a port count for downstream daisy-chain or endpoint connections; it does not own host executables or file state
- `wirelessmodem` authors the same addressing and access-scope surface as `networkadapter`, but its runtime transport comes from cellular coverage rather than a direct physical telecommunications-grid attachment
- sources author their own output behaviour and expose `ISignalSourceComponent`
- sinks author a `source <componentname>` field and resolve that source from sibling components on the same item
- microcontrollers author a list of `input add <variable> <sourcecomponent>` bindings and inline `logic`; the binding command accepts a component prototype name or id and stores a stable local source identifier plus the current default local endpoint key
- automation hosts author one or more named bays plus an optional sibling `automationhousing` component prototype that must be open for service access
- automation housings author which categories of automation items they may conceal and are themselves the dedicated lockable-container service-access capability on the item
- signal cables have no meaningful static routing fields on the proto; they are routed at runtime and persist that live route on the component instance
- hosted computer mail is not a separate item component family in the current shipped phase; it is runtime configuration on a `ComputerHost` exposed through `programming mail ...`, while domains, accounts, messages, and mailbox entries persist in dedicated database tables
- hosted computer FTP is also not a separate item component family in the current shipped phase; it is runtime configuration on a `ComputerHost` exposed through `programming ftp ...`, while FTP accounts and per-file public visibility flags persist with the owning host or storage runtime data
- `motionsensor` authors powered-machine settings plus signal value, duration, minimum size, and movement mode (`any`, `begin`, `enter`, `stop`)
- `lightsensor` authors powered-machine settings and emits current ambient illumination as a live numeric signal
- `rainsensor` authors powered-machine settings and emits a live numeric rain-intensity signal based on the current weather when climate-exposed
- `temperaturesensor` authors powered-machine settings and emits the current ambient temperature as a live numeric signal in Celsius
- `timersensor` authors powered-machine settings plus active and inactive values, active and inactive durations, and its initial phase
- `keypad` authors powered-machine settings plus numeric code, emitted signal value, signal duration, and keypad entry emote
- `filesignalgenerator` authors powered-machine settings plus the designated signal file name, initial file contents, file-system capacity, and whether that file should start publicly accessible for remote file tools
- `microcontroller` authors powered-machine settings, including optional mount-host power draw via `mountpower`
- `electronicdoor` authors source component prototype, threshold, invert mode, and automatic open and close emotes
- `relayswitch` authors source component prototype, threshold, invert mode, and programmable power-supply behaviour through the relay-controlled power base
- `alarmsiren` authors source component prototype, threshold, invert mode, volume, and repeated alarm emote

Important implementation details from this slice:
- microcontroller inline logic is compiled immediately as a `ComputerFunction` and must return a number
- input variable names are validated and normalised to lower case at compile time
- sinks and microcontrollers detach and reconnect to sibling signal sources during load and teardown using stable local source identifiers plus endpoint keys rather than transient component names
- signal propagation is event-based, so components should avoid re-emitting unchanged values
- file-backed signal generators are the reference pattern for hybrid automation/file components: the runtime component owns a mutable file system, subscribes to its file-change event, reparses the designated text file into a numeric signal, and can participate in `FileManager` / `FTP` as an `IComputerFileOwner`
- transport-facing network components are also now the reference pattern for future security-layer expansion: current builder authoring sets steady-state public, subnet, and VPN memberships, while later tunnelling or hacking features should add temporary or authorised runtime memberships without changing the authored base config
- live player reconfiguration is a separate runtime concern from builder authoring:
  - configurable sinks that support live rewiring should implement `IRuntimeConfigurableSignalSinkComponent`
  - live-programmable controllers should implement `IRuntimeProgrammableMicrocontroller`
  - live-editable file-backed signal sources should expose a file-owner surface plus any focused runtime interface needed by `programming item <item> file ...`
  - those runtime interfaces are what the `electrical` and `programming` command verbs target on loaded items
  - standalone character-owned workspace executables are not item components and are instead managed through the computer-runtime services in `MudSharpCore/Computers`

This is the reference approach for the early phases of computerised items:
1. put the shared signal contract on interfaces first
2. keep authored thresholds, keywords, and sibling-source names on the proto
3. keep live signal state and subscriptions on the runtime component
4. treat broader cross-item graphs as a later concern, but follow the current reference patterns for automation host bays, automation housings, and one-hop cable items when the task explicitly implements them

## Thermal Source Components
The thermal-source family is the reference for "same gameplay concept, multiple activation models".

Shared authoring shape:
- all thermal sources implement `IProduceHeat`
- all thermal source protos author signed output for `ambient`, `intimate`, `immediate`, `proximate`, `distant`, and `verydistant`
- all steady-state variants also author switch-on and switch-off emotes plus active and inactive descriptive addenda

Current builder-facing thermal component types:
- `ElectricHeaterCooler`
  - authors wattage plus the shared thermal profile
  - runtime activation depends on being switched on and receiving power
- `FuelHeaterCooler`
  - authors a single fuel medium (`liquid` or `gas`), a specific fuel type, burn rate, connector shape, and the shared thermal profile
  - runtime activation depends on being switched on, connected, and still supplied with matching fuel
- `ConsumableHeaterCooler`
  - authors burn duration, optional spent-item replacement, spent emote, and the shared thermal profile
  - runtime state is just remaining burn time
- `SolidFuelHeaterCooler`
  - authors valid fuel tag, maximum loaded fuel weight, seconds-per-unit-weight, and the shared thermal profile
  - runtime state includes contained fuel items, the currently burning fuel item, and remaining burn time for that item

When adding similar capabilities in future:
1. Put the shared gameplay contract on a public interface first.
2. Keep the authored cross-family profile on a shared proto base.
3. Keep activation-specific state and persistence on the runtime component.
4. Explicitly decide how morph, destruction, load-time finalisation, and deep-copy flows should treat inserted media or fuel.

## Electronic Access-Control Components

- `keypad` adds a powered numeric reader. Configure `code`, `value`, `duration`, optional prototype-default `selftarget`, normal powered-machine settings, and `mountpower` for host power.
- `biometricscanner` adds a powered identity reader. Configure `shape <bodypart shape>`, signal settings, and optional self-target. Shape matching includes preserved subparts, so a severed hand may satisfy a thumb scanner.
- `keycard` supplies card storage; `code add|remove|clear` defines optional initial codes. Runtime writers and progs can later change each copy independently.
- `keycardscanner` accepts cards when any stored code matches. Its `code add|remove|clear` settings are copy defaults and it shares the reader signal, mount-power, and self-target settings.
- `keycardwriter` is a powered machine used by the staged `electrical ... writecard` workflow. It does not emit an access signal.
- For a built-in reader, put the reader and lock on one item and use `electrical <reader> selftarget <lock component>` on the live item. For multiple credential methods, mount separate readers and combine their ordinary `signal` endpoints through a microcontroller before the electronic lock.

## Refrigeration, Drying, and Portable Power Components

- `refrigerator` inherits standard container settings. Use `capacity`, `maxsize`, `transparent`, and `closable`, then configure `wattage`, `poweredclosed`, `poweredopen`, `unpoweredclosed`, and `unpoweredopen`. Rates are percentages of normal elapsed time. An unclosable refrigerator is always open and therefore uses an open rate.
- `implantrefrigerator` inherits implant-container capacity, size, transparency, closability, and implant power settings. It exposes the same four rate commands; impaired function interpolates refrigeration toward the matching unpowered rate.
- `dryer` is always closable. Configure its standard container settings, `wattage`, and `drying <multiplier>`. It cannot be switched on while open, and opening it switches it off.
- `powerbank` configures `capacity <watt-hours>`, `inputwatts`, `outputwatts`, `efficiency <percentage>`, and directional connector sets through `input add|remove` and `output add|remove`. A submitted prototype requires at least one connector in each direction.

Use `item set refrigeration` on a game-item prototype whose morph countdown represents spoilage or another environment-sensitive transformation. Do not enable it on ordinary delayed transformations. Component rates are authored as finite, non-negative values without forced ordering; refrigerator defaults are 10%, 50%, 75%, and 100% for powered/closed, powered/open, unpowered/closed, and unpowered/open respectively. Zero pauses a process. Extremely small positive rates can also pause morph scheduling when the resulting deadline cannot be represented; changing the environment resumes the preserved countdown when its wait becomes representable.

## Historical Firearm and Storage Authoring

- `lockingcashregister` authors till capacity, maximum item size, lock type, picking difficulty, and forcing difficulty. Use it instead of combining two container components.
- Keyless administrator lock and unlock operations use the prototype's no-actor lock echoes, matching the established `ILock` contract; keyed operations use the actor-and-key echoes.
- `container allow <tag>` and `container block <tag>` toggle admission rules; `allow clear` and `block clear` reset the respective list. Blocked matches always win and legacy definitions remain unrestricted.
- `musketcartridge powder <mass>|legacy` authors an explicit charge or restores weapon-defined charge behavior; `wad` toggles included wadding.
- `bayonetattachment style <plug|socket|sword>` and `bore <minimum> <maximum>` author the firearm attachment contract. Add an ordinary melee component to the same item prototype.
- `crossbow spanningtool <tag>|none` authors an optional readying tool, and `readyemote <emote>` authors its use. Tune delay, stamina, damage, and range on distinct ranged weapon type records.

## Instrument and Standard Authoring

- `instrument` authors family, performance trait and difficulty, volume, hands, handheld/worn/room use modes, allowed positions, styles, initial and tick stamina, interval, five emotes, and `CanPlay`, denial, play, and stop progs.
- A character can sustain only one active instrument performance at a time. Stop the current performance before beginning another, including when both instruments support room-positioned or zero-hand use.
- `signalinstrument` inherits those settings and adds named local/distant/failure signal patterns, signal stamina, cooldown, and `CanSignal`, denial, and success progs. Do not compose it with a second `Instrument` component.
- `militarystandard` authors family, default identity and design, optional unit/ship association, recognition check, named visual patterns, plant/take-up/recognition emotes, bearer and recognition gates, and transition hooks.
- Use `standard set <item> ...` for scenario-specific copy identity, association, custody, or capture count. `standard reset <item> ...` restores prototype identity or clean objective state. Use the existing `ownership` command to establish the standard's lawful character or clan side.

## Restaurant Furniture and Serviceware Authoring

No restaurant-specific item component is required. Create dining furniture with both `Table` and `Container` components, and create reusable plates, trays, cartons, and bags with a compatible `Container` component and adequate size/weight limits. A menu entry configured to `open` must use an item whose prototype supplies `IOpenable`; `plate` needs a serving-container prototype; and `package` needs an inner takeaway-container prototype. The outer takeaway bag is configured once on the restaurant and must have exactly one standard `Container` component so capacity is unambiguous. Put physical examples of reusable plates, inner containers, and bags into kitchen containers assigned the corresponding restaurant storage roles. Plates must be open/usable containers into which the crafted food can be put, and tables must be able to accept the loaded plate as well as allow a server to get it back after it is empty. Test actual containment before activating the menu entry, because restaurant validation rejects incompatible authored combinations.

## Psychometric integration

Psychometric history is a saved item effect, not a mandatory component. Inventory component authors should complete transfers before invoking inventory-change notifications so effective carrier continuity is observed after detach/attach operations. Splitting components should preserve history through the item copy/owner-copy hooks.


## Native spell-created consumable graphs

For primary-hand temporary weapon placement use an approved plain Holdable + MeleeWeapon prototype within the existing native creation eligibility boundary. Author its actual native weapon type and attacks; Storm Spear stock requires electrical attacks and at least one normal one-hand-capable melee attack. Keep placement and lifetime policy on the spell. Component rank is an explicit native tag hierarchy, not inferred from item quality: five Creation ranks zero through four with each higher tag descending from the previous tag satisfy the stock `max(grade-3,0)` requirement. Use spell `plan carried` and `plan ranks` controls to edit those persisted constraints.

For bounded lifecycle food author a loadable approved prototype with exactly Holdable + Food, finite positive bites, finite nonnegative nutrition, a bites decorator and no OnEatProg. For a worn light use exactly Holdable + Wearable + ProgLight, a native default wear profile without wear scripts and finite positive lux. Both prototypes must be unscripted and have no ordinary morphing/default item hooks. Add count/placement/lifetime policy on the spell, not on a duplicate component timer. Unsupported stacks, recipe payloads and component graphs require their own ownership adapters.

Liquid creation targets existing open LiquidContainer components; it creates no new container. Author unscripted stock containers for the qualified slice, native fluid capacity and the spell's litres/allowed-mixture/optional-plane recipe. Additional callback-bearing containers retain ordinary MergeLiquid callbacks and require separate failure qualification.

Create Item lifecycle output pools are editable using output <grade 1-7> <prototype> ...|none. Each grade pool contains 1-32 distinct approved plain-item prototypes, all validated before payment. A casting copy retains one sampled prototype through its preparation/application. The permanent <grade> switch controls lifetime independently from the selected pool. Pools cannot bypass worn-light or count-grade admission. eligibility <boolean(character) prog>|none and lifetimemultiplier <number(character) prog>|none configure environment admission and a finite positive lifetime multiplier; malformed persisted policy retains its original editable XML and refuses casting.

Consumed material plan grade <number> <grade 1-7>|all is persisted, displayed and bound on an invocation copy. Other grades omit that requirement without deleting materials; runtime selectors are preserved. Missing grade-dependent tags keep their original ID and refuse before payment and consumption, preventing null-tag wildcard consumption. The existing legacy/custom plan path remains unchanged when no grade selection exists. Temporary weapons refuse salvage; permanent staff remains ordinary salvage-eligible material. Exact expiry/restart conserves foreign bag, permanent staff and sibling goods; source/native qualification limits are recorded in Armageddon_FlameKnife_Stock_Verification.json.

## Sand Knife weapon profiles

Bounded Sand Knife stock selects six distinct temporary grade prototypes and eight distinct permanent staff prototypes. All require approved unscripted plain-item graphs, a usable one-hand native melee attack and physical Slashing/Chopping/Crushing/Piercing profiles. Historical statistics and charged staff payloads are unavailable; choose and document native profiles explicitly. The controlled acceptance authors piercing6 damage4 pain2 stun and exercises real native wield/combat; it does not establish historical profile parity. Configure lifetime, grade output pool, permanent-grade switch and eligibility on the spell, not duplicate component timers.


### Intrinsic equipment bonuses

The `equipmentbonuses` component contributes signed, additive trait and resource-capacity modifiers through the existing `EquippedItemBonuses` consumers. It does not create a spell parent or rewrite base traits. Builders toggle `worn`, `wielded` and `held`, exclude individual wear profiles with `exclude <profile ID>`, and configure `bonus <Trait|Health|Stun|Stamina|MagicResource> <target ID or 0> <signed amount>`. Trait and MagicResource require their native target IDs; capacity kinds use zero. A zero builder value removes that entry.

Directly worn and wielded activation default on; physical holding defaults off. Holding requires a unary native grabbing location, so the abstract inventory slot does not activate effects. Belt attachments and sheath contents are storage, not directly worn equipment. Worn profile exclusions apply only to wearing, not wielding. The component's XML stores activation flags, excluded profile IDs and bonus rows; there is no mutable per-instance state. Evaluation describes the configured modifiers. Bonuses add across active items and coexist with spell-owned equipment bonuses. Existing health strategies determine capacity semantics; this component does not change wounds or heal characters.


`CombatAttack`, `CombatDefence` and `SpellResistance` are additional zero-target equipment bonus kinds. They contribute flat target-number adjustments in the native standard, static, bonus-absent and OGL check evaluators (including their inherited timebound behaviour), before optional target caps. Combat classification uses the native offensive/defensive action helpers, including their penetration, coordination and manoeuvre checks. Spell resistance applies to `ResistMagicSpellCheck`, not casting success. These modifiers neither stage difficulty nor invalidate retained timebound outcomes.

`PhysicalAbsorption` is a nonnegative zero-target amount. Active items add their amounts together. The body applies the total after armour to physical damage and stun, clamping each to zero, before existing multiplicative damage protection. This is separate from a garment armour component and does not consume or damage the bonus item. It affects cutting, crushing, piercing, ballistic, bite/claw, shearing, wrenching, shrapnel, shockwave and falling damage, including armour-piercing physical types. It does not affect thermal, chemical, electrical, sonic, cellular, hypoxic, necrotic or magical damage types. Pain/shock and damage provenance remain unchanged. Recursive bone/organ routing does not apply it again.

## Graves and ossuaries

See [Grave work and burial registers](../Crafting/Grave_Work_and_Burial_Registers.md) for fixed grave components, targeted crafts and yard configuration. Both `Grave` and `Ossuary` provide their own container. Use one per fixture. Keep a permanent ossuary free of timers and ordinary container components. Place it in its final room and register it with the mortuary before the first deposit. Copies start empty. Occupied shelves keep their prototype revision to preserve custody of the physical remains.
