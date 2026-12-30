# FutureMUD Magic System: Powers

See [Magical and Psychic Combat Powers](./Magic_Combat_Powers.md) for ranged attacks, resisted control riders and sustained combat defenses.

## Purpose
This document explains how magic `powers` work in FutureMUD.

Powers are the hard-coded half of the magic subsystem. They are data-backed and builder-editable, but each power type still has a concrete runtime class with its own behavior.

This document is aimed at:

- agents that need the power subsystem map without reading the spell system
- developers adding or debugging a concrete power type
- builders authoring powers for a school
- seeder authors planning how power data should be staged manually

## Quick Map
- Read [Psychic Powers, Impressions and Witness Memory](./Psychic_Powers_Impressions_and_Witness_Memory.md) for the optional psionics schools, new power families and legal-memory integration.
- Read the runtime flow section if you need to understand how powers reach a player and how they consume resources.
- Read the builder workflow section if you are authoring content with `magic power`.
- Read the developer extension section if you are adding a new power type.
- Read [Magic System: Implemented Types](./Magic_System_Implemented_Types.md#power-types) if you only need the current type catalogue.
- Read [Magic System: Spells](./Magic_System_Spells.md) if the behavior you want is better expressed by editable triggers and spell effects instead of a new hard-coded power.

## What A Power Is
A power is a concrete runtime action that belongs to a `school` and is invoked through that school's player command verb.

In contrast to spells:

- powers are implemented as concrete C# classes
- powers expose one or more verbs for use through the school command surface
- each power type owns its own runtime flow and builder command set
- powers use common support from `MagicPowerBase` but are not assembled from generic trigger and effect pieces

## Runtime Flow
### Contracts and runtime entry points
Important files and contracts are:

- contract: `FutureMUDLibrary/Magic/IMagicPower.cs`
- runtime base: `MudSharpCore/Magic/Powers/MagicPowerBase.cs`
- runtime factory: `MudSharpCore/Magic/Powers/MagicPowerFactory.cs`
- shared interdiction helper: `MudSharpCore/Magic/MagicInterdictionHelper.cs`
- player dispatch: `MudSharpCore/Commands/Modules/MagicModule.cs`
- character aggregation: `MudSharpCore/Character/CharacterMagic.cs`

### How a character gets powers
`CharacterMagic.Powers` aggregates:

- powers explicitly learned through `LearnPower`
- powers granted inherently by active capabilities via `InherentPowers`

Important current-state note:

- the aggregation of learned powers clearly exists in `CharacterMagic`
- this documentation found the builder and runtime surfaces for power definitions, but did not identify a general builder workflow for teaching learned powers to characters
- for most inspected content flows, capability-granted inherent powers appear to be the main access path

### How players invoke powers
`MagicModule` is the player-facing gateway.

At runtime:

1. the engine checks whether the character has a capability whose school verb matches the command word
2. `MagicGeneric` resolves the school or schools behind that verb
3. the player can use:
   - `<schoolverb>` for current status, resources, and sustained powers
   - `<schoolverb> powers`
   - `<schoolverb> ?` for commands relevant to the character
   - `<schoolverb> help <power name or verb>`
   - `<schoolverb> <power verb> [arguments]`
   - `<schoolverb> spells`
   - `<schoolverb> spell <spellname>` / `<schoolverb> spellhelp <spellname>`
   - `<schoolverb> cast <spellname> <power> ...`
4. for powers, the chosen power's `UseCommand` method executes the type-specific behavior; for spells, trigger-specific help supplies the remaining cast arguments

The school command filters known powers by `IsVisibleTo(actor)` before listing, matching names or verbs, resolving abbreviations or showing help. A hidden power stays learned. The optional Boolean character prog `CanSeePowerProg` must return true for both discovery and use. An unresolved configured prog hides the power. Use `CanInvokePowerProg` for restrictions that depend on the current target or circumstances and should leave the help available.

The next sustain tick ends a power that loses visibility before taking its next upkeep payment. Multi-target sensing and broadcast powers check each recipient's room and wards when assembling the target list.

### What `MagicPowerBase` handles
`MagicPowerBase` is the shared runtime and builder foundation for most powers.

It currently handles:

- school ownership
- shared name, blurb, and help text fields
- invocation costs per verb
- `CanInvokePowerProg`
- `WhyCantInvokePowerProg`
- common builder commands for shared fields
- common general-use restrictions, such as movement, combat, and blocked state checks
- crime checks when using the power
- `IsPsionic`, which switches the crime category from unlawful magic to unlawful psionics

This means most new power work should build on `MagicPowerBase` rather than reimplementing the whole editing and cost framework.

### Wards and interdiction
The static room policy `magic` applies across schools. A power can explicitly allow or deny use in those rooms with `AllowInNoMagicRooms`. An omitted value retains the previous behaviour. Ordinary powers obey the room policy and psionic powers normally pass this check. A power that invokes a spell needs an explicit allowance to pass the wrapped spell's room check. The allowance is scoped to that caster and spell invocation. It cannot open ordinary casting of the same spell.

An allowance only waives the blanket room check at the source and affected locations. The school, power access prog, invocation checks, resource costs and independent wards still apply.

Targeted powers now consult the same ward/interdiction layer used by spells.

In current runtime behavior:

- `MagicPowerBase` target acquisition filters out targets blocked by matching room or personal wards
- custom target-gathering powers such as `SensePower` and `ConnectMindPower` also consult the shared interdiction helper
- this means school-based room and personal wards can block magical and psionic powers as well as spells
- contextual interdiction effects can inspect invocation metadata; tag-aware spell wards use this for `magictag` key/value matching

Unlike spells, powers do not currently use ward reflection retargeting. Their target acquisition path simply treats interdicted targets as invalid. Powers currently enter this shared helper without spell-effect tags, so tag-aware wards are primarily a spell-interdiction tool unless a future power type supplies explicit tags.

### How power types are loaded
`MagicPowerFactory` uses reflection to find `IMagicPower` implementers in the executing assembly and call their static `RegisterLoader` method.

That registration provides two maps:

- runtime load from the persisted `PowerModel`
- builder creation from the builder token

The persisted model stores:

- normal columns like `Name`, `Blurb`, `ShowHelp`, `MagicSchoolId`
- a `PowerModel` token
- subtype XML in `Definition`

Power load invariants:

- `DatabaseType` is the authoritative persisted `PowerModel` token for new rows.
- Builder tokens and display names may differ from the database token, but load aliases should be registered for older display-name or spelling variants that may already exist in world data.
- `Definition` XML must round-trip every required subtype field. Loaders should tolerate legacy element names where that can be done unambiguously, but new saves should emit the canonical element names.
- Builder-controlled numeric settings must reject non-finite values and enforce a practical upper bound before persistence.
- Player-authored or externally supplied text that is embedded into runtime emotes must be sanitised before it reaches the emote parser.

## Builder Workflow

For powers using the shared sustained duration, `magic power set duration <expression>` takes seconds and supplies the activation check's success degrees as `degrees`. Entering the literal `0` removes the time limit. An existing effect keeps its scheduled expiry when the power definition is edited.

Finite durations persist as a `Duration` element with a `unit` attribute. Unmarked definitions use historical milliseconds, including on subsequent saves. Power help displays the formula and its unit. Entering a replacement formula in the editor records it in seconds. An absent `Duration` element means the power can last while sustained.

### Entry point
The builder entry point is `magic power`.

The shared workflow is:

- `magic power list`
- `magic power edit new <type> <school> <name>`
- `magic power edit <which>`
- `magic power show`
- `magic power set ...`

### Shared builder behavior
Shared builder editing comes from `MagicPowerBase`.

All ordinary power types get these common commands:

- `name <name>`
- `school <which>`
- `blurb <blurb>`
- `cansee <Boolean character prog|none>` for discovery and use
- `nomagic allow|deny|default` to override or restore the room policy behaviour for this power
- `can <prog>`
- `why <prog>`
- `help`
- `cost <verb> <which> <number>`
- `psionic` / `psi`, which toggles the psionics crime category
- `trace` / `traces`, which toggles residual trace creation for psionic activity
- `traceduration <timespan>`, which sets how long residual traces persist
- `tracedifficulty <difficulty>`, which sets the base difficulty to read residual traces
- `tracedesc <description>`, which sets the residual trace text reported by `trace`

Each concrete power type then adds its own subtype commands in its overridden `BuildingCommand`.

### Bind a ministry

Use `magic power edit new ministry <school> "<name>" <scale> <rite key>` with a character ministry, item ministry or surety rite assigned to that school. Each binding identifies one scale and rite. The key becomes the default verb. Choose a key and verb that leave school commands such as `cast` and `rite` available. The latter lists any unbound rites in the school. Change the power verb with `magic power set verb <word>`. Grant the power through the normal capability or learning path.

The [influence service](../Features/Influence_Scales_System.md) owns site checks, participant consent where required, timing, the specific case and any exchange of standing. The power rechecks eligibility when the action finishes or the recipient accepts. The editor refuses an extra power price or a change of school. The ordinary rite command accepts the old spelling through the same power and omits it from the general rite list. Unbound rites retain their original behaviour.

#### Write the ritual echoes

`magic power show <id>` lists the start, elapsed steps, successful end and cancellation. While editing the power, use `@` or `$0` for the officiant and `$1` for the recipient or item. For example, a 30-second rite might have these settings.

```text
magic power set startecho @ turn|turns to $1.
magic power set stepecho 8 @ say|says [lang=Old Tongue]"Peace be with you."
magic power set stepecho 18 @ bow|bows in silence.
magic power set endecho @ raise|raises a hand in blessing.
magic power set cancelecho @ break|breaks off the prayer.
```

The times are whole seconds from the start. Repeat a time to replace its text or use `magic power set stepecho 8 none` to remove it. Use `none` on the other settings to restore their defaults. Each step must be after zero and before the end. If a scale edit shortens a rite, later steps stay in the definition and are marked inactive. The XML stores optional `StartEcho`, repeated `StepEcho` with a `seconds` attribute, `EndEcho` and `CancelEcho` elements. Entries without echoes keep the existing messages.

Echoes are room emotes. Use [per-quotation language preferences](../Markup/Emote_System.md#prefer-a-language-for-one-quotation) for spoken passages. An offer of surety has no timed steps. Its optional echoes cover the offer, acceptance or cancellation while the parties are present. Keep private terms out of room text.

### Choosing powers versus spells
Builders should usually choose a `power` when:

- the action is a stable, code-backed ability that deserves its own command flow
- the effect logic is specific enough that generic trigger/effect composition would be awkward
- the school should expose a bespoke verb or multi-step interaction

Builders should usually choose a `spell` when:

- the action can be expressed as a trigger plus one or more spell effects
- the world needs builder-editable composition rather than a new C# runtime type
- the desired behavior is closer to "data-defined magical effect" than to "new command mechanic"

## Seeder and Data Author Workflow
`PsionicsSeeder` and `SupernaturalSeeder` install optional power content; custom schools can still be authored manually.

Current seeder implications:

- optional packages seed stock powers; custom data authors can insert definitions into `MagicPowers`
- the school must already exist
- any referenced resources, progs, and other content must already exist
- the `PowerModel` token and `Definition` XML must match the concrete runtime class
- persisted `PowerModel` values should use the canonical `DatabaseType`; aliases exist for backwards compatibility, not as preferred seed data

Recommended manual data order:

1. schools
2. resources
3. capabilities and regenerators if the power will be granted inherently
4. powers
5. capabilities or other content that references the power

## Developer Extension Workflow
### When to add a new power type
Add a new power type when the behavior does not fit the spell system well and deserves its own runtime class, commands, and validation rules.

### Recommended implementation steps
1. Create a concrete class under `MudSharpCore/Magic/Powers`.
2. Inherit from `MagicPowerBase` or a more specific existing base if appropriate.
3. Implement:
   - constructor for builder-time creation
   - constructor for load from `Models.MagicPower`
   - `PowerType`
   - `DatabaseType`
   - `Verbs`
   - `UseCommand`
   - `SaveDefinition`
   - subtype builder commands and subtype show output
4. Add static registration in `RegisterLoader`:
   - `MagicPowerFactory.RegisterLoader(<database token>, ...)`
   - `MagicPowerFactory.RegisterBuilderLoader(<builder token>, ...)`
5. Persist subtype-specific data in the `Definition` XML.
6. Keep the builder token and the database token explicit and stable.

### Design guidance
- Use `MagicPowerBase` for shared costs, help text, progs, and school linkage.
- Put subtype-specific arguments in the builder loader rather than trying to overload the generic `magic power edit new` path.
- Keep help text player-facing, not developer-facing.
- If the power can consume resources under different verbs, define those costs per verb through the base `InvocationCosts` support.
- If the power should be treated as psionic rather than magical, make `IsPsionic` explicit and make sure the saved XML includes it through the base helper.
- For psionic powers that should leave investigable residue, enable the base trace configuration instead of adding per-power trace effects. Older XML without trace fields loads with tracing disabled for compatibility; newly builder-created psionic powers use a modest enabled default.

## Current Implemented Power Types
### Builder-registered power types
This table summarizes builder-creatable power tokens registered through `MagicPowerFactory`; the implemented-types inventory also lists the non-builder `armor` runtime alias.

| Builder token | Class | Summary |
| --- | --- | --- |
| `ministry` | `MinistryPower` | Bind a timed ministry or an offer of surety to a native power verb |
| `psionicprobe` | `PsionicProbePower` | Skill-tiered information about a contacted mind, with an optional memory-information prog |
| `psionicrejuvenate` | `PsionicRejuvenatePower` | Self-recovery paid with stun; failed exchanges worsen the selected condition |
| `psionicdisorient` | `PsionicDisorientPower` | Attribute impairment, equipment dropping and grapple release |
| `psionicsensepresence` | `PsionicSensePresencePower` | Sustained detection of sneaking psionic characters and unconcealed Vanish |
| `psionicvanish` | `PsionicVanishPower` | Observer-resisted appearance concealment with skill-gated geographic scope |
| `armour` | `MagicArmourPower` | Sustained defensive protection effect |
| `anesthesia` | `MindAnesthesiaPower` | Mental anesthesia style effect |
| `allspeak` | `AllspeakPower` | Sustained spoken-language comprehension without permanent language gain |
| `babble` | `BabblePower` | Timed hostile speech obfuscation |
| `choke` | `ChokePower` | Choking or constriction style offensive power |
| `clairaudience` | `ClairaudiencePower` | Sustained contact-based remote hearing through another mind's location |
| `clairvoyance` | `ClairvoyancePower` | Targeted remote viewing of the target's current location without moving the caster |
| `coerce` | `CoercePower` | Mode-based psionic influence for stamina, hunger, thirst, or thought injection |
| `connectmind` | `ConnectMindPower` | Creates or manages mind links |
| `dangersense` | `DangerSensePower` | Sustained nearby-threat sensing plus a short defensive combat check bonus |
| `empathy` | `EmpathyPower` | Delayed targeted wound transfer from the target to the psion, remapping wound locations where possible |
| `hear` | `HearPower` | Sustained listener for psionic thought and feeling traffic |
| `hex` | `HexPower` | Timed hostile check penalty across configured check categories |
| `invisibility` | `InvisibilityPower` | Applies invisibility behavior |
| `magicattack` | `MagicAttackPower` | Melee/ranged magical attack with optional resisted control riders |
| `magicdefense` | `MagicDefensePower` | Sustained opposed, charged or absorption defense |
| `magicsmash` | `MagicSmashPower` | Magical item damage with an optional item-context spell payload |
| `magicksense` | `MagicksensePower` | Sustained magical-aura perception grant |
| `mindaudit` | `MindAuditPower` | Mind-reading or auditing style power |
| `mindbarrier` | `MindBarrierPower` | Mental barrier or protection effect |
| `mindbroadcast` | `MindBroadcastPower` | Broadcast-style mind communication |
| `mindconceal` | `MindConcealPower` | Sustained psionic identity concealment for mind contacts, passive traffic, and audit difficulty |
| `mindexpel` | `MindExpelPower` | Expels connected minds or effects |
| `mindlook` | `MindLookPower` | Observe or inspect through mind-link mechanics |
| `mindsay` | `MindSayPower` | Directed mind-to-mind speech |
| `prescience` | `PresciencePower` | Opens an editor and posts a question to a configured board for staff response |
| `projectemotion` | `ProjectEmotionPower` | Injects an involuntary feeling into the target's mind and eligible listeners |
| `psychicbolt` | `PsychicBoltPower` | Targeted hostile stun-only psychic damage through the normal health pipeline |
| `sense` | `SensePower` | Sense targets across a configurable distance |
| `sensitivity` | `SensitivityPower` | Sustained magical/psychic sensitivity, activity pings, active aura scans, and hard capability reads |
| `suggest` | `SuggestPower` | Injects an involuntary thought, optionally with an emotional wrapper |
| `telepathy` | `TelepathyPower` | Telepathic communication or related perception |
| `trace` | `TracePower` | Inspects active mind links and residual psionic traces around a target mind while respecting concealment |

Important current-state note:

- `MagicArmourPower` also registers a runtime load alias of `armor` in addition to the builder-facing `armour` token. That alias matters to developers and seeder authors working with persisted `PowerModel` values, but it is not exposed as a distinct builder creation type.
- Several power classes also register legacy display-name aliases such as `Magic Attack`, `Connect Mind`, `Invisibility`, and `mindanesthesia` so older rows can still load. New rows should still use the lower-case database tokens.

### Psionic identity and passive traffic
The mind-link stack now shares a first-class concealment policy through `IMindContactConcealmentEffect`.

`mindconceal` is the builder-creatable sustained power for this policy. While active it can:

- replace the user's identity in `connectmind`, `mindsay`, `mindbroadcast`, `mindaudit`, and `mindexpel` output
- add configured difficulty stages to audit-style detection
- apply to the owning school and, optionally, child schools
- use a character/observer prog to decide who is affected

Passive psionic traffic can use either the existing `telepathy` flow or the dedicated V4 `hear` power, depending on whether the content wants ordinary telepathic communication or a sustained listener. Configure `telepathy` with `thinks`, `feels`, and `thinkemote` to represent broad passive links such as Thoughtsense or Immersion. When the thinker is sustaining `mindconceal`, passive `think` and `feel` traffic uses the concealed identity instead of leaking the actor's short description or personal name.

Directed `mindsay` powers persist both the skill check trait and difficulty so builder edits survive reload.

`mindbroadcast` persists its range as `PowerDistance`; loaders also accept the older `Distance` element. Broadcast and directed `mindsay` text is sanitised before it is embedded into the internal emote used for psychic speech delivery. This includes the sender's `mindbroadcast` echo when language handling is enabled and its template substitutes the message with `{0}`. Literal composite-format braces in player-authored messages are escaped with the shared `Sanitise()` helper while constructing the emote and restored when it is rendered. The shared emote renderer also reports malformed formats as emote errors rather than propagating a format exception into the player-input loop.

V4 adds a shared psionic traffic/coercion helper used by `projectemotion`, `suggest`, and `coerce`. It handles involuntary mental delivery, eligible listener forwarding, opt-out/refusal checks, consistent source/target messaging, and wiz-audit output. `coerce` supports stamina, hunger, thirst, and thought modes; it does not run the victim's command parser.

V5b adds timed residual psionic traces. `PsionicActivityNotifier` still broadcasts activity pings to `sensitivity`, and now also creates saveable `PsionicTrace` effects for powers with tracing enabled. Traces are placed on the source, involved targets, and the source cell where useful, using ordinary `EffectData` persistence and timed expiry rather than a permanent audit ledger. The trace facts include source, optional target, source cell, school, power, activity kind, created time, duration, read difficulty, and fallback identity text for unreadable sources.

`trace <target>` reports active mind links first. It then reports residual traces if any exist, including cases where the active link has ended or where both live links and residual evidence are present. Residual trace identity checks re-evaluate `mindconceal` against the current trace reader, so observer-specific concealment progs still decide whether that reader sees the source or the configured unknown identity text.

This is intentionally separate from true projection or possession. `mindconceal` hides identity across mind-contact and passive telepathy surfaces; `clairaudience` forwards remote audible output through another mind's location; neither creates a second acting body or remote command shell.

`clairvoyance` uses `RemoteLookRenderer` to render a normal LOOK-style view from the target's current location without moving the caster. The renderer respects ordinary visibility and darkness checks; clairvoyance should not grant implicit `IgnoreCanSee` or `IgnoreDark` perception.

The Old SOI parity slice adds seven builder-created psionic powers. `dangersense` and `sensitivity` are sustained self powers; `empathy`, `hex`, `clairvoyance`, and `psychicbolt` are targeted powers; `prescience` is a board-submission power. They reuse the shared power XML, cost, psionic-crime, and builder-command systems, with subtype XML for Old SOI-style defaults and FutureMUD-specific extensions such as wound remapping, configurable check categories, activity filters, and capability-read difficulty.

### Notable base or runtime-support types
These matter to developers extending the subsystem, but they are not standalone builder-created types.

| Class | Role |
| --- | --- |
| `MagicPowerBase` | Main shared base for most powers |
| `SustainedMagicPower` | Shared support for powers that persist and consume concentration over time |
| `MagicalMeleeAttackPower` | Abstract base for melee-style magic attacks; not a standalone builder type |
| `PsionicTrafficHelper` | Shared policy helper for involuntary thought/feeling delivery, eligible listener forwarding, opt-out checks, blocked command roots, and audit output |
| `PsionicSustainedPowerEffectBase<TPower>` | Shared runtime base for the V4 sustained psionic effects |
| `BodypartMappingUtilities` | Shared bodypart remapping helper used by form transformation-style wound migration and `empathy` wound transfer |
| `PsionicActivityNotifier` | Broadcast helper for magical or psychic activity pings consumed by `sensitivity`; also the shared residual trace creation point for trace-enabled powers |
| `RemoteLookRenderer` | LOOK-style remote cell renderer used by `clairvoyance` without relocating the viewer |
| `MagicAllspeakEffect` | Sustained `IComprehendLanguageEffect` used by `allspeak` |
| `MagicDangerSenseEffect` | Sustained danger-sense heartbeat effect that scans nearby cells and refreshes defensive warnings |
| `DangerSenseDefensiveEdge` | Short non-saving defensive check bonus applied by successful `dangersense` combat checks |
| `MagicHexEffect` | Saving `ICheckBonusEffect` debuff used by `hex` for configured check categories |
| `PsionicBabbleEffect` | Timed `IBabbleSpeechEffect` used by `babble` |
| `MagicMagicksenseEffect` | Sustained magical perception grant used by `magicksense` |
| `PsionicHearEffect` | Sustained `ITelepathyEffect` listener used by `hear` |
| `PsionicClairaudienceEffect` | Remote audible-observation effect used by `clairaudience` |
| `PsionicSensitivityEffect` | Sustained magical/psychic perception grant and activity listener used by `sensitivity` |
| `PsionicTraceEffect` | Saving timed trace effect used by `trace` to inspect residual psionic activity |

## Important Current-State Notes
- School verbs are the player namespace for powers. There is no separate general player command that bypasses the school.
- Capability-granted inherent powers are a first-class runtime path and are the main inspected content linkage for powers.
- Power definitions are polymorphic and XML-backed, so database seeding must match the runtime class exactly.
- Old SOI psionic powers depend on seeded variable checks: `DangerSenseNearbyThreat`, `DangerSenseDefense`, `EmpathyPower`, `HexPower`, `ClairvoyancePower`, `PresciencePower`, `SensitivityPower`, `SensitivityCapabilityRead`, and `PsychicBoltPower`.
- If a power type grows mostly into editable composition rather than unique runtime logic, it may be a better fit as a spell instead of as a new power class.
- Room and personal wards are authored as spell effects, but targeted powers and psionic sensing flows still respect them through the shared interdiction helper.
- `connectmind` has a target-eligibility prog in addition to its target-list prog. Use that for animal, wild, or setting-specific contact variants before adding a new hard-coded link power.

## Related Reading
- [Armageddon psionics and class access](../Armageddon/Magic/Psionics.md)
- [Magic System Overview](./Magic_System_Overview.md)
- [Magic System: Capabilities, Resources, and Generators](./Magic_System_Capabilities_Resources_and_Generators.md)
- [Magic System: Spells](./Magic_System_Spells.md)
- [Magic System: Implemented Types](./Magic_System_Implemented_Types.md#power-types)

Seeded and builder-default psionic echoes share `PsionicPowerEmotes`; see the [per-power content review](../Seeding/Psionics_Seeder.md#authored-power-defaults-and-contact-variants) for contact ranges, connect-back syntax, identity progs and rerun semantics.

The [echo catalogue completeness contract](../Seeding/Psionics_Seeder.md#echo-catalogue-completeness) covers every saved power echo, shared traffic and backing-spell defaults, plus named technique echo editing and legacy XML defaults.


### Seeded psionic player help

The optional psionic package uses school-local display names such as **Somatic Sense** and **Astral Projection**, while retaining compact invocation verbs (`apsi somaticsense <person>`, `apsi project insignificant`). `PsionicPlayerContent` contains the player-facing descriptions, syntax and examples; installation advice stays in the [Psionics seeder guide](../Seeding/Psionics_Seeder.md). Seeded identity metadata is optional XML and survives builder saves so reruns can preserve renamed content. No database migration is required.
