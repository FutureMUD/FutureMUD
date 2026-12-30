# Event System for AI and Hooks

## Purpose
This document explains the parts of FutureMUD's event system that AI authors and maintainers actually need to understand.

It covers:

- `EventType` and event metadata
- `IHandleEvents` and related contracts
- hook contracts and runtime hook classes
- how AI receives events
- how builders inspect events and create hooks

This is intentionally narrower than a full engine-wide event encyclopedia. The companion document [NPC_AI_and_Group_AI_Runtime.md](./NPC_AI_and_Group_AI_Runtime.md) covers the AI runtime itself.

## Primary Contracts

The employee receives `CharacterStartedJob` (168) once when an ongoing job begins. The arguments are the employee, the numeric listing ID and the numeric active job ID. The listing identifies the post across hires. The active job identifies one engagement. By the time the hook runs, the character holds the job and any associated clan position. A hook can record a hire or consume an offer. Its result cannot veto the hire. Loading an existing job, browsing, refusing and failing an application leave the hook untouched.

`CharacterEscapedCombat` (event ID 167) fires on the escaping character after an actual exit traversal initiated by native combat flight. Parameters are actor, original room, and a character collection: characters visible at departure that still occupy the original room when entry completes. Bystanders can be included. The transient observer listens for the location change, because ordinary movers emit `OnMoved` before destination entry. Failed or cancelled moves, merely breaking melee, and retreat within the same route room do not fire it. Death/logout/deletion and movement cancellation release the observer; hooks cannot replay it on later movement. This notification does not determine combat pursuit or whether a character may cross an exit.

`CharacterBeginsLandMagicGatheringWitness` (appended event ID 156) is an accepted-start notification, not an input interceptor. The payload order is actor, perceivable witness, captured location, magic capability, method-key text, requested amount, operation-ID text. It fires only for accepted Land magic gathering, and witness return values do not consume the command. Previews, refusals, other magic-gathering methods and foraging are excluded; see [magic gathering](../Magic/Magic_Gathering.md).

`HookOnInput` keeps unconditional consumption as its default. Opt in with `hook conditional <hook> on` to let boolean payload progs decide handling: false continues to the next payload/normal command dispatch, while the first true consumes input. A declining hook preserves the original token stack, including quoted argument boundaries. All payloads must return boolean to enable this mode or add further progs while it is enabled. XML field `UseProgResultForHandling` persists the choice; missing fields retain legacy behaviour. In conditional mode only, command `*` matches all input and passes the complete original command (including raw argument quotes) in the command-text parameter. Ordinary exact hooks still pass the verb. Use `commandname(character, input)` to resolve native names/abbreviations without executing them. `hook list` reports the mode.
| Contract | Role |
| --- | --- |
| `EventType` | The canonical enumeration of engine events |
| `EventInfoAttribute` | Metadata describing an event's human-readable purpose and FutureProg-compatible parameter signature |
| `IHandleEvents` | Standard event receiver surface for perceivables and AI |
| `IHandleEventsEffect` | Effect-level event receiver surface |
| `IHook` | Persistent event-to-action binding installed on perceivables |
| `IHookWithProgs` | Hook subtype that exposes linked FutureProg payloads |
| `IDefaultHook` | Rule that auto-installs a hook on matching future perceivables |
| `ICommandHook` | Hook subtype that matches a specific command token |
| `IExecuteProgHook` | Hook subtype that supports adding/removing FutureProg payloads |

## `EventType` and Event Metadata
### `EventType`
`EventType` in `FutureMUDLibrary/Events/EventTypeEnum.cs` is the source of truth for event identifiers.

For AI authors, the important point is that event names are only half of the contract. The full contract is:

- the enum member
- the parameter order
- the semantic meaning of each parameter
- the FutureProg compatibility signature

### `EventInfoAttribute`
Every event entry carries `EventInfoAttribute`, which stores:

- a human-readable description
- parameter type names for display
- parameter variable names for display
- FutureProg-compatible parameter types

This metadata powers:

- `show events`
- `show event <event>`
- hook/prog compatibility checks when building hooks

If you change an event's runtime argument order without updating its metadata, builders and hook validation will drift out of sync.

## `IHandleEvents`
`IHandleEvents` defines the standard event receiver surface:

- `HandleEvent(EventType type, params dynamic[] arguments)`
- `HandlesEvent(params EventType[] types)`
- hook installation/removal methods
- hook collection access

Many engine objects implement this surface, including perceivables and NPCs. AI does not normally install hooks on itself, but it does implement `HandleEvent` and `HandlesEvent` through `IArtificialIntelligence`.

### Why `HandlesEvent` Matters
For AI, `HandlesEvent` is an operational subscription hint, not just a convenience method. `NPC.SetupEventSubscriptions()` uses the NPC's combined `HandlesEvent` result, including installed hooks and attached AIs. A hook-only NPC therefore resumes its periodic callbacks after reload or AI changes. Primary, secondary and scripted NPC instances release all four periodic subscriptions on inactivity/quit, regardless of which AI or hook originally requested them. Repeated setup removes then adds each requested delegate, preventing duplicates; dead/stasis instances remain unsubscribed.

That is why overly broad `HandlesEvent` implementations are undesirable.

[GamePlayer](../../MudSharpCore/NPC/AI/GamePlayerAI.cs) uses `CharacterEnterRoomFinishWitness` for optional free invitations. `NPCOnGameLoadFinished` and `MinuteTick` retry unpaid claims for an active regular, including one away from the original table. The table's own heartbeat handles pending invitations and delayed decisions. The NPC needs no per-second event subscription.

## Hook Contracts
### `IHook`
`IHook` is a persistent event binding with:

- `Function`: runtime handler for the event payload
- `Type`: target `EventType`
- `Category`: builder-facing categorization
- `InfoForHooklist`: summary text for `hook list`

Hooks are installed on perceivables such as rooms, characters, and items.

### `IHookWithProgs`
This is the common subtype used by hooks that directly execute one or more FutureProgs.

### `IDefaultHook`
Default hooks auto-install a normal hook on future perceivables of a matching type when an eligibility prog returns true. This is how builders can say "all future rooms/characters/items matching this rule should get this hook".

### `ICommandHook`
Command hooks are special because they only fire when the target event is:

- `CommandInput`
- `SelfCommandInput`

and the intercepted command text matches the configured command token.

### `IExecuteProgHook`
This subtype is used by hook flows that can add or remove FutureProg payloads after creation.

## Runtime Hook Implementations
### `HookBase`
`HookBase` is the common runtime base for hooks. It provides:

- loader registration through `HookLoaders`
- save/load plumbing
- shared identity/category/event-type behavior
- reflection-driven `SetupHooks()`

Hook loading is parallel in concept to AI loading:

- each hook subtype exposes a static `RegisterLoader()`
- `HookBase.SetupHooks()` discovers and registers them
- the persisted `Type` discriminator chooses the concrete loader

### `FutureProgHook`
`FutureProgHook` is the common "run one or more progs when this event fires" implementation.

Its runtime behavior is straightforward:

- ignore events whose `EventType` does not match
- execute each stored prog with the raw event parameter list
- return true once the hook has run

This simplicity is why event signature correctness matters so much. The hook does not reinterpret or reorder the payload for you.

### `HookOnInput`
`HookOnInput` is the command-input specialization for:

- `CommandInput`
- `SelfCommandInput`

It additionally checks the command token and only fires when it matches `TargetCommand`.

This is the major exception to the otherwise simple "event type is enough" rule for hooks. Command-input hooks need both:

- the event family
- the command text

### `DefaultHook`
`DefaultHook` links:

- a perceivable type
- an eligibility prog
- a normal hook

It is not itself an event receiver. It is an installation rule that decides whether future perceivables should receive the referenced hook.

### Reviewing existing character attachments

Normal character creation evaluates the Toon filters on the template. Materialising a stored character can also install matching defaults alongside saved attachments. Neither operation removes a saved hook when its filter changes. `hook reapplydefault` reconciles one hook in both directions. It requires an existing character default and a Senior Admin’s time-limited ACCEPT proposal before enumerating the persistent population. PC and NPC scopes use the stored NPC and guest records. The broader character scope also includes guests.

The review reuses active and cached identities and loads offline identities without logging them in. On a cold load it defers the selected default until the complete character, including NPC data, is available. Matching any character default for the hook qualifies the character. All filters must return false for removal. An error without an affirmative result leaves the attachment alone. Successful changes use the normal hook mutation and character save paths. The game loop processes the roster in batches. Re-running a review after interruption converges on the current rules.

### Other Hook Types
The hook subsystem also includes additional concrete types such as:

- `CommandHook`
- `CommandHookFutureProg`
- `GPTHook`

`CommandHook` and `CommandHookFutureProg` can make an event parameter execute an authored command. When that parameter is a staff PC, the command executes in temporary mortal mode so admin-only command roots and admin-only branches inside player-facing commands are not exposed through hook authorship.

For most AI and content-authoring work, the primary practical types are still `FutureProgHook`, `HookOnInput`, and `DefaultHook`.

## Save/Load Behavior
Hook persistence is split between:

- the common hook row in `Models.Hooks`
- subtype-specific XML definitions
- separate default-hook rows for `DefaultHook`

The common row stores:

- hook id
- name
- category
- target event type
- concrete hook subtype discriminator
- XML definition

At boot:

1. `HookBase.SetupHooks()` registers known hook loaders.
2. persisted hooks are loaded from the database
3. each row is delegated to the registered concrete loader

FutureProg `addhook` and `removehook` mutations participate in the target's normal save lifecycle. When either function returns true for a persistent character, item, or room, that target's hook attachment rows are updated by its next canonical save and restored at boot. A false result means no attachment changed and does not dirty the target. Temporary perceivables continue to reject hook mutations and do not acquire persistent state.

## Dispatch Model
### Direct `HandleEvent` Dispatch
Perceivables and related engine objects can receive events directly through `HandleEvent(...)`.

For AI, the main path is:

1. the NPC receives an engine event
2. `NPC.HandleEvent(...)` forwards it to attached AIs
3. each AI may react according to its own `HandleEvent(...)`

AI events do not block ordinary hooks from firing. The NPC still delegates to its base event handling path.

### Noise emission
`NoiseEmitted` exposes mechanically meaningful sound to builders without putting any particular game's reaction logic in the engine. `IRoom.HandleAudioEcho(...)` fires it once on the origin cell before propagating a non-silent audio echo. Firearms, muskets, explosions, alarms, telephones, lasers, instruments, and signal instruments use that shared path. The event payload is:

1. origin cell
2. source perceivable
3. numeric `AudioVolume` value (`1` through `7`)
4. stable noise category
5. distant-audio template

FutureProg also provides `emitnoise(source, volume, type, echo)`. The source must be a located character or item; the echo uses `{0}` for direction and may use `{1}` for the attenuated volume. This lets an action hook declare that a builder-defined action made noise while receiving normal audio propagation and the same single origin event as native emitters.

For receiver-side mechanics, `emitnoise(source, volume, propagation, mode, type, echo)` uses an explicit finite propagation budget with either `topological` or coordinate-aware route costs. Each eligible character reached through the cheapest valid route receives `CharacterNoiseReceived` once with `(listener, origin, source, received volume, proximity, type, initial direction, echo)`; the direction identifies the listener's first step toward the source, including the local longitudinal direction when the listener is inside a RouteCell. Reception means the sound reached the listener's exact spatial location, not that they noticed it. A receiver prog calls `canhearnoise(listener, source, received volume, proximity)` to apply the shared native hearing-profile and listen-check rules. This structured path remains separate from player-facing `AudioOutput` presentation.

The intent is to support content-authored reactions through hooks and progs. A game can, for example, attach a `NoiseEmitted` hook to cells and use its prog to make zombies investigate the source or to update a zone-wide noise register. The optional [Hollow AI](./NPC_AI_and_Group_AI_Runtime.md#hollow-ai) also consumes structured noise and existing speech and alert witness events. For legacy audio echoes, the engine delivers sound directly to attached Hollow AIs without generating additional hook events. Other reactions remain configurable through hooks and progs. Hook dispatch suppresses re-entry of the same installed hook on the same target within one synchronous dispatch chain, so a `NoiseEmitted` handler can safely call `emitnoise`: the nested sound still propagates, other hooks can react, and the same hook can still run on a different target, but the active hook does not recurse on its original target.

### Hook Dispatch
Hooks are installed on event-capable perceivables. When those perceivables process an event, installed hooks of the matching type are eligible to run.

In practical terms:

- AI is part of the NPC's behavior package
- hooks are installed event responders attached to items, rooms, characters, and similar targets

### Heartbeats
Heartbeat events are normal `EventType` members:

- `FiveSecondTick`
- `TenSecondTick`
- `MinuteTick`
- `HourTick`

For NPC AI:

- these are opt-in through `HandlesEvent`
- the NPC subscribes only when needed

For group AI:

- group instances subscribe directly to the ten-second and minute heartbeat managers
- there is no `IHandleEvents` layer between the group and the heartbeat

### Load/Finish Events
AI authors commonly rely on:

- `CharacterEntersGame`
- `NPCOnGameLoadFinished`
- `ItemFinishedLoading`

These are useful for initialization logic that should run once on load or first activation.

## Builder and Inspection Workflow
### Inspecting Events
Builders use:

- `show events`
- `show event <event>`

`show event <event>` is the safest way to confirm:

- whether the event is the right one
- parameter ordering
- parameter meaning

### Creating Hooks
Builders use:

- `hook create <name> <prog> <event>`
- `hook create <name> <prog> CommandInput|SelfCommandInput <command>`

Normal hooks need only the event type.
Command-input hooks additionally need the intercepted command token.

### Editing Hooks
Important editing commands include:

- `hook prog <hook> <prog>`
- `hook command <hook> <command>`
- `hook rename <hook> <name>`
- `hook category <hook> <category>`

### Installing and Removing Hooks
Builders attach hooks to targets with:

- `hook install <target> <hook>`
- `hook remove <target> <hook>`
- `npc set hook add <hook>` for hooks that should be installed on newly created NPCs from a template

Targets are usually:

- a room (`here`)
- a character
- an item

NPC-template hook attachments are not default hooks. They are explicit template load additions and run only when a new NPC is created from that template. The NPC-template builder accepts hooks whose event type is character/NPC-facing, command-input-facing, heartbeat-facing, or `NPCOnGameLoadFinished`; the same check is repeated at load time so drifted or incompatible hooks are skipped with warnings.

### Default Hooks
Builders manage installation rules with:

- `hook defaults`
- `hook adddefault <perceivable type> <hook> <filter prog>`
- `hook remdefault <perceivable type> <hook> <filter prog>`
- `hook reapplydefault characters|pcs|npcs <hook>`

Supported default-hook perceivable types are currently:

- room / cell
- character
- item

## Signature Safety and Compatibility
### Event metadata is the source of truth
When creating or editing hooks, the engine validates FutureProg compatibility against the event metadata. That means:

- event metadata must remain accurate
- prog parameter lists must match the documented event shape

For AI authors, the same principle applies even though `HandleEvent` itself is not validated the same way. The metadata remains the authoritative description of what a given event means.

### Command-input events are a special case
`CommandInput` and `SelfCommandInput` are unusual because:

- the hook builder requires an extra command token
- the runtime hook checks both the event family and the command text

Do not treat these as normal "fire on any command" hooks unless that is truly the intent.

### Parameter order discipline
Because event payloads are positional, changing parameter order is a breaking change for:

- hooks
- AI `HandleEvent(...)`
- FutureProgs bound to those events
- `show event` documentation accuracy

If you must change an event:

1. update the `EventType` metadata
2. update all hook/AI consumers
3. confirm builder flows still validate the correct signature

### Witnesses, recipients and speech

`CharacterGiveItemReceiver` delivers giver, receiver and item. `CharacterGiveItemWitness` appends the witness. `CharacterDamagedWitness` delivers victim, tool, originating character and witness. Unarmed and environmental damage can omit the tool or origin. `ReactAI` uses those actual recipients. Its builder-facing conditions and actions put the receiving NPC first. Older gift and damage conditions declared in event order are still called in that order. Hook event signatures are unchanged.

Direct speech events include the original message. Receiving the event does not establish that a listener understood those words. Authored React replies use the original targeted language output and `SpokenLanguageInfo.FullyUnderstoodBy` in place of rendering that same output for the NPC. Do not perform both operations for one listener, as that would repeat perception and language checks.

## AI Integration Guidance
### Use a dedicated AI class when

- behavior is continuous or stateful
- timing and repeated event handling matter
- pathing, combat cadence, or multi-step reactions are required
- the logic needs normal builder support and reusable AI configuration

Examples:

- wandering
- aggression
- shopkeeping
- legal authority behavior
- self-care and stealth cadence

### Use hooks and progs when

- the reaction is local to a room/item/character rather than a reusable AI package
- the behavior is small and event-driven
- builders should be able to attach it surgically without introducing a new AI type
- the response is mostly a prog-side effect or echo

Examples:

- room greets on entry
- item-specific triggered logic
- command interception on a specific target

### Use both when appropriate
Some systems benefit from both:

- AI handles the reusable long-lived behavior
- hooks provide localized or content-specific supplements

For example, an NPC can have a normal AI package while a particular room or item still has hooks that add scenario-specific reactions.

## AI-Relevant Event Families
The current AI set leans heavily on a subset of the total event enum.

### Movement
Frequently used movement events include:

- `CharacterEnterCell`
- `CharacterEnterCellWitness`
- `CharacterEnterCellFinish`
- `CharacterEnterCellFinishWitness`
- `CharacterBeginMovement`
- `CharacterBeginMovementWitness`
- `CharacterLeaveCell`
- `CharacterLeaveCellWitness`
- `CharacterStopMovement`
- `CharacterStopMovementClosedDoor`
- `CharacterCannotMove`

These drive wanderers, trackers, herds, doorguards, and greeting/farewell logic.

On movement registration and resolution, the room takes a snapshot of the eligible witnesses for each mover before it calls the first witness. If a handler leaves or brings someone in, the remaining original witnesses still receive the event. The newcomer waits for the next event. The mover's external items are captured separately when their turn begins, so removing equipment during a callback cannot interrupt that pass.

### Item Interaction
Useful item interaction events include:

- `CharacterOpenedItem`
- `ItemOpened`
- `CharacterOpenedItemWitness`
- `CharacterClosedItem`
- `ItemClosed`
- `CharacterClosedItemWitness`
- `ItemLocked`
- `ItemLockedWitness`
- `ItemUnlocked`
- `ItemUnlockedWitness`

These provide hook/prog surfaces for doors, containers, lockable props, alarms, security scripts, and NPC reactions to people manipulating objects in a room. Lock events fire on the lock item and on witnesses; the actor and key parameters may be null when a lock changes state without a keyed actor action.

### Equipment
Useful equipment events include:

- `ItemWielded`
- `ItemWieldedWitness`
- `ItemUnwielded`
- `CharacterUnwieldedItem`
- `CharacterUnwieldedItemWitness`
- `ItemWorn`
- `ItemWornWitness`
- `CharacterWornItemRemoved`
- `ItemRemovedFromWear`
- `CharacterWornItemRemovedWitness`

These are useful for weapon alarms, cursed or reactive equipment, guards responding to armed characters, and content that cares about people putting on or removing visible gear.

### Mounts
Mounting events include:

- `CharacterMounted`
- `CharacterMountedWitness`
- `CharacterDismounted`
- `CharacterDismountedWitness`

These let mount AI, stable areas, guards, and scenario hooks react to riders mounting or dismounting character mounts.

### Combat
Common combat events include:

- `EngageInCombat`
- `EngagedInCombat`
- `EngagedInCombatWitness`
- `LeaveCombat`
- `NoNaturalTargets`
- `TargetIncapacitated`
- `TargetSlain`
- `TruceOffered`
- `NoLongerEngagedInMelee`

These drive aggressive AI, combat-ending behavior, rescue behavior, and herd threat reactions.

### Crime and Law
Current AI-relevant legal events include:

- `CharacterAlertHeard`
- `WitnessedCrime`
- `VictimOfCrime`

These are important for law-enforcement style behaviors and related content logic.

`CharacterAlertHeard` is raised when a character actually hears the `ALERT` command after the alert's audible propagation and local hearing/listen checks. Its payload is `(alerter, witness, origin location, direction text, room range, emote text)`. The direction text is `"here"` for the origin room and a formatted relative direction such as "to the east" or "far away to the north" for nearby rooms. AIs should treat this as a heard signal, not as omniscient knowledge of the alerting character.

### Speech and Command Input
Current speech/input events include:

- `CharacterSpeaks`
- `CommandInput`
- `SelfCommandInput`
- `CommandIssuedToCharacter`
- `TelephoneDigitsReceived`

These are relevant to commandable NPCs, hook-based command interception, and speech-aware content.

`TelephoneDigitsReceived` is the telecom-specific input event:
- it fires on the receiving item or service endpoint, not the sending handset
- the payload is `(source item, digits text)`
- it is the intended hook/prog surface for keypad-driven routing, voicemail navigation, and future IVR-style services

### Shop and Economy
Important shop events include:

- `BuyItemInShop`
- `WitnessBuyItemInShop`
- `ItemRequiresRestocking`

These are primarily used by `ShopkeeperAI`.

### Damage and Health
Important damage/health events include:

- `BleedTick`
- `CharacterDamaged`
- `CharacterDamagedWitness`
- `CharacterDies`
- `CharacterDiesWitness`
- `CharacterIncapacitated`
- `CharacterIncapacitatedWitness`

These are relevant to self-care, reaction, and herd stress behavior.

### Weather
`WeatherChanged` exists and is already used by `ReactAI`.

### Heartbeats
Periodic tick events used by AI include:

- `FiveSecondTick`
- `TenSecondTick`
- `MinuteTick`
- `HourTick`

Automatic delivery to an AI-controlled character can run late. Only one pending event of each cadence is retained per instance, including its hooks and effects. Unsubscribing discards it. Avoid using tick counts for exact elapsed time. Manual delivery remains synchronous. See [periodic NPC and group decisions](../Core/World_Callback_Execution.md#periodic-npc-and-group-decisions).

### Load and initialization
Important startup/load events include:

- `CharacterEntersGame`
- `NPCOnGameLoadFinished`
- `ItemFinishedLoading`

## Needs transition events

`CharacterHungry`, `CharacterStarving`, `CharacterThirsty` and `CharacterParched` have `(character, location)` payloads. Matching `CharacterInRoom...` events append a perceivable witness. They fire when a changing native needs model enters the named category after committing the transition. Repeated heartbeats in the same category and character loading do not fire them. The location and witness list are captured before self callbacks, so callback movement does not redirect the original event. Room hooks receive the room as witness; local actions should still check that the character remains there. Feeding in a hook can cause a nested transition without replaying the original transition.

FutureProg exposes native food/drink satiation hours, water litres, maximum food/drink satiation hours, and hunger/thirst category text. `fulfilneeds(character, foodHours, drinkHours, waterLitres)` uses native additive fulfilment. `satisfyneeds(character, food, drink)` adds only deficits to comfortable native reserves and accounts for native fulfilment multipliers; it does not lower existing reserves. No-needs characters are a successful no-op.

## Adding or Changing Events Safely
When you add or change an event that AI or hooks may consume:

1. add or update the `EventType` enum member
2. add or update `EventInfoAttribute`
3. confirm the parameter order reflects actual runtime behavior
4. verify `show event` displays the intended contract
5. verify hook/prog compatibility logic still behaves correctly
6. search for AI `HandleEvent` consumers that may assume the old payload

Introduce a new event only when an existing event family cannot express the behavior cleanly. The engine already has many narrowly named events; adding more should be deliberate.

## Practical Advice for AI Authors

`CharacterCombatAttackResolved` (166) fires on an attacker after an ordinary melee/natural attack action has resolved while combat continues and the current opponent survives. Parameters are `attacker`, `target`, and boolean `successful`; a miss still fires with false. A multi-hit action produces one notification, rather than one per strike. Authored additional actions do not fire it. A hook can explicitly call `performcombataction(actor, target, command)` to attempt an NPC-usable manual action, or pass a numeric auxiliary-action ID instead of command text. Numeric selection reuses native race/action admission without creating a player command. Native validation, response, stamina and move-ending effects apply. Recovery is separate from the scheduled ordinary turn; recursive additional actions and combat-blocked actors are refused. This is an explicit extra-action mechanism, not the default NPC combat policy.

Pure queries `hasblindnesseffect(character)`, `hassilenceeffect(character)`, `hasparalysiseffect(character)` and `haspausedaieffect(character)` expose the corresponding native status contracts without requiring a spell-parent effect. Imported controller hooks explicitly check possession and AI pause; ordinary hooks retain their existing ability to fire while AI is paused.

- Start from `show event <event>` before implementing a new `HandleEvent(...)` branch.
- Keep `HandlesEvent(...)` narrow so NPC heartbeat subscriptions stay intentional.
- Prefer hook/prog solutions for tiny local reactions and dedicated AI classes for ongoing behavior.
- If an event is builder-facing, treat its metadata as part of the public API.
- Be especially careful with command-input hooks because they have an extra command-token contract beyond the enum member itself.

## Related References
- Primary AI runtime document: [NPC_AI_and_Group_AI_Runtime.md](./NPC_AI_and_Group_AI_Runtime.md)
