# FutureMUD NPC AI and Group AI Runtime

## Purpose
This document explains how FutureMUD's NPC AI stack is assembled today:

- contract interfaces in `FutureMUDLibrary`
- concrete runtime implementations in `MudSharpCore`
- persistence and boot/loading behavior
- builder command workflow
- practical guidance for implementing or extending AI features

This is the primary AI reference. The companion document [Event_System_for_AI_and_Hooks.md](./Event_System_for_AI_and_Hooks.md) covers the event and hook machinery that AI authors depend on.

`AnimalAI` and `MonsterAI` are sibling controllers under `CreatureAIBase : PathingAIBase`. Shared mechanics cover observation, movement, home/refuge, threat assessment and bounded pursuit; Animal retains ecology and Wildlife group policy, while Monster owns configurable motives and schedules independent of needs. See [Monster AI](./Monster_AI.md) for commands, stock profiles and persistence. Monster definitions require one primary creature controller and cannot participate in Wildlife groups; auxiliary AIs remain supported.

The `aicontrolled` type supports a builder-authored role, permitted rooms, reference documents, optional memories, independent thinking levels and a per-body spending allowance. A purely conversational character can have a separate pathing AI. An embodied character requires one owner for each behaviour. Resolve competing movement, pursuit or animal behaviour before enabling it. Group AI membership blocks embodied control. The Animal AI's embodied helper mode can supply its native schedules, checks and selected activities while leaving initiative to the model. See the [builder guide](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md) and [controller](Embodied_NPC_Controller.md).

### Hollow AI

The optional `hollow` individual AI responds to audible sound, local speech and alerts. It remembers the room where a sound occurred for a bounded time and attempts one ordinary movement step after each delay. It never opens doors, takes fall exits or follows a moving character outside the sound memory. Route rooms are excluded from room-only investigation because their coordinates cannot be represented by this memory.

A `signal` from a signal instrument in the configured family takes priority over ordinary sounds. The default family is `Church bell`. Hearing and movement use the native checks. A local sound may draw attention to a visible player. The AI also periodically considers local players and warns them before engaging. It only initiates attacks against active, embodied, primary player characters. It excludes link-dead players, helpless targets and all NPCs, including other Hollows. Three or more visible, active non-Hollow bystanders suppress new attacks. The target, crowd, room, peaceful effects and native combat admission are checked again after the warning delay.

An audible bell interrupts an attack that is still being telegraphed. It does not break an established grapple or force disengagement from combat. Sound attracts the NPC to the source room. A player who leaves quietly can avoid it.

Use `ai edit new hollow <name>` and `ai set` with the following options.

| Option | Default | Meaning |
| --- | --- | --- |
| `bellfamily <family\|none>` | Church bell | Signal instrument family to prioritise, or none |
| `volume <1-7>` | 3 | Minimum received AudioVolume |
| `range <1-8>` | 4 | Maximum investigation distance in exits |
| `memory <10-600>` | 90 | Sound memory lifetime in seconds |
| `movedelay <2-60>` | 8 | Seconds before each movement attempt |
| `attackdelay <3-60>` | 8 | Seconds of visible warning before engagement |
| `movechance <0-100>` | 65 | Percent chance of a step at an opportunity |
| `attackchance <0-100>` | 20 | Percent chance of a local attack at an opportunity |

Attach the definition with `npc set ai add <name>`. Use a suitable native melee combat setting and race with the desired natural attacks. With `GrappleForKill`, a Hollow prefers a usable strangle attack during a grapple. Other combatants retain the ordinary strategy. The definition contains configuration only. Sound memories and pending actions are temporary effects on each NPC and are discarded on restart.

## Scope

### Table game opponents

Attach [GamePlayer](../../MudSharpCore/NPC/AI/GamePlayerAI.cs) to an individual NPC. The [profile](../../FutureMUDLibrary/NPC/AI/IGamePlayerAI.cs) supplies builder settings shared by any NPCs using the definition. The live session owns invitations, delayed decisions and observations of public betting. The [strategy](../../MudSharpCore/GameItems/Cards/GameStrategy.cs) receives only the regular's own hand and public information. The same validated decisions advance human and NPC turns. A paused, controlled, busy or incapacitated regular cannot act autonomously.

#### Dishonest play and attention

GamePlayer separates tactical bluffing (`deception`) from physical tricks. Existing definitions have no preferred tricks and a zero trick chance. To opt in, set `ai set tricks glimpse mark switch favour` in preferred order and `ai set trickchance 35`. `ai set tricks none` removes the list. Only actions allowed by the agreed game and available to the character can be attempted. A switch requires a real loose card held and visible to the NPC that improves the hand. The NPC cannot select a card from an unseen pack. Favour applies only to the named caster. Glimpses are queued before readiness, and physical card actions occur on the first decision. A failed attempt consumes the same opportunity as it does for a player.

`ai set risk 60` controls willingness to attempt a trick under stakes or after a concern. `ai set focus 40` gives a chance to focus on a visible opponent before the deal instead of attempting a trick. Focus and tricks share the game's ordinary restrictions. A willing teacher with `teach` enabled may attempt one glimpse when a visitor focuses on them in a voluntary demonstration. The teacher can fail the normal check.

`ai set suspicion 50` controls how readily the NPC treats observed handling as concerning. `ai set challenge 25` permits an optional public dispute after a clear observation. An uncertain sight or a public allegation does not establish a completed act. `ai set refusal 70` sets the chance of declining a future opponent after a sufficient concern, with the choice retained for that memory. `ai set memory 30` sets its lifetime in real minutes. Each NPC retains at most eight concerns during the current server session. A public challenge can make the challenger a source of friction without telling the accused whether the challenger saw anything. The NPC can focus on a concerning opponent and can inspect equipment in its custody when a public discrepancy warrants it. Inspection uses the ordinary checks and is attempted at most once per NPC per round.

The shared AI definition contains policy only. The session supplies the NPC's own hand, public actions and legitimately remembered glimpses. A glimpse may be stale after handling. No opponent's private hand, concealed intention or hidden equipment state is supplied to the strategy. Existing purse, willingness, licence and loss checks still apply. The optional reaction prog can receive `challenged` for a public dispute.


A regular can [lend equipment or join a player's game](../Items/Playing_Cards_Proposal.md#playing-a-regular). Teachers may offer a free game to an arriving player. NPCs only consent to stakes with a configured purse and their own spendable coin. Outstanding liabilities and recent losses follow the individual, including across restart. See [builder settings](../Items/Playing_Cards_Proposal.md#configuring-a-regular). A regular can also [host a game](../Items/Playing_Cards_Proposal.md#teach-a-hand-and-earn-a-fee) as a duty of an active employment contract with the venue shop. The guest initiates it with `game host ask <employee>` and vouches or objects after play. An NPC must sit out a wager they supervise. Neither accepting a challenge nor acting as a witness creates employment.

An invited regular at a [private table](../Items/Playing_Cards_Proposal.md#configuring-a-private-game) needs both an operation allowing NPCs and a profile with `ai set illicit` enabled. The playing keeper must be a PC. Existing profiles default to declining these stakes and share their ordinary retained purse and rolling loss budget across all games. `ai set report never|afterloss|always` lets a willing guest give an account after settlement when an appropriate officer is present. Afterloss compares the award with the reserved coin. A refund does not count as a loss. The regular needs a personal observation and cannot create a charge.

### Keeping a house and standing watch

Use [EmploymentWorkerAI](../../MudSharpCore/NPC/AI/EmploymentWorkerAI.cs) with the watch capability for a contracted doorman, floor attendant, patrol, watcher or keeper. Give the employer a [security site and posts](../Economy/Facility_Security.md). The roster checks the employee, shift and location before counting a post as covered. A designated principal can keep the house in person. A professional keeper stays out of the game. The table can operate without a game opponent AI.

Watchers use the same sight and stealth checks as other observers. An NPC on watch can respond to events it witnesses and to calls it hears. Site policy limits the response and a worker's ordinary combat and movement constraints still apply. A watch assignment gives no legal authority.

### Session disposition memory

`NpcDispositionMemory` stores one independent Hate, Fear or Like reaction toward a live character instance. It is an ordinary non-saving effect, not mutable state on a shared AI definition. `remember(actor, subject, reaction)`, `remembers(actor, subject, reaction)` and `forget(actor, subject, reaction)` expose creation, membership and removal to progs. Repeated creation does not stack. Invalid participants or reaction names return false. Neither a matching database ID nor a newly spawned replacement transfers the memory to a different live instance.

`rememberedcharacters(actor, reaction)` returns the distinct live subjects of that reaction, or an empty collection for invalid arguments. It grants no visibility or movement permission. AggressorAI's `aggressive` toggle controls classification for ambient danger/self-care independently of its targeting prog; XML `AggressiveClassification` defaults to true. A reactive-only template can therefore respond to learned hostility without making every instance count as an ambient aggressor.

There is no automatic timed expiry. Logout, death or deletion of either participant removes the effect and releases its event subscriptions. Restart discards every memory. Liking is independent of hate and fear; the caller's policy determines precedence. These functions store reactions only: they do not themselves engage combat, flee, grant riding permission or override legal duties. AI and content consumers must explicitly opt in.

Session-memory and pending-escape effects implement `IEffectRemovalNotification`. `EffectHandler` invokes `OnRemovedFromOwner()` after a successful detachment even when gameplay removal actions are suppressed. This is idempotent resource cleanup, independent of `RemovalEffect`; it releases event subscriptions during silent/bulk removal too. Existing effects without the optional interface keep their existing removal behaviour.

AggressorAI's `memory` toggle opts into reaction consumers (XML `RespectDispositionMemory`, default false for existing definitions). Liked and feared subjects are excluded at acquisition and checked again when delayed engagement executes. A visible feared subject in the same room/layer takes precedence over acquisition: combatants use native Flee strategy, while an idle actor attempts one ordinary move through an admissible exit. Hidden actors do not perform this fear reaction. Movement, doors and action blockers remain native. The attack prog still decides who qualifies for hostility, including whether a hate memory should admit a target; memory alone never overrides that prog or starts pursuit.

TrackingAggressorAI's `pursuitonly` toggle (XML `PursuitOnly`, default false) retains ordinary bounded target acquisition and pathing but disables its attack initiation and aggressive classification. Use it alongside a separate engagement controller when that controller owns combat admission, delays and opening actions. The ordinary attack prog also selects path targets; the pathing-enabled prog can stop the episode when memories expire, the actor is controlled, or other policy changes. Native pathing owns movement, door policy and path cleanup.

AggressorAI optionally accepts `openingprog <boolean(character,character) prog|none>`. It runs at delayed engagement time after native engagement admission. True consumes the normal engagement step; false falls back to native engagement if the actor has not already joined combat, changed body/location/layer, or lost engagement permission. XML `OpeningProg` defaults to zero; save/load and clone preserve it. Use this for authored native opening commands without adding a polling AI or altering the target-selection prog.


`ClanSentryAI` is an auxiliary departure observer. Configure its clan, cardinal directions, two-argument alert format and optional hide attempt through `ai ... set clan|direction|format|hide`. It reports only visible outsiders leaving the sentry's room while the sentry is conscious and out of combat. Reports go directly and privately to loaded conscious members of the configured clan; they are not public room output. The definition stores configuration only, with no shared mutable per-NPC state.

Prog-targeted pathing AIs treat an unset or missing pathing-enabled prog as disabled. This applies to fresh builder defaults and legacy saved zero or stale prog IDs, including SemiAggressive and TrackingAggressor AIs. A configured prog retains its existing boolean decision.
This document covers:

- `IArtificialIntelligence` and the concrete AI hierarchy
- `IGroupAI`, `IGroupAITemplate`, `IGroupAIType`, `IGroupEmote`, `IGroupTypeData`
- AI attachment to NPC templates and live NPCs
- group AI templates and live group instances
- builder workflows for `ai`, `npc ... ai`, `gait`, and `group`
- implementation constraints, edge cases, and likely extension paths

This document does not attempt to be a full event-system reference. Use the companion event-system document for hook contracts, event metadata, and `show events` / `hook` workflow.

## Primary Contracts
### Individual AI
| Contract | Role |
| --- | --- |
| `IArtificialIntelligence` | Shared contract for reusable AI definitions that can be attached to NPC templates and live NPCs |
| `IMountableAI` | Narrow extension for mount/rider behavior layered on top of normal AI behavior. Mounted movement is routed through the mount's rider-control path so only the primary rider can direct travel and `PermitControl` can deny control before any shared movement group is created. |
| `IHandleEvents` | Event-handling surface inherited by AI definitions so they can react to engine events and heartbeat ticks |

`IMountableAI` supplies the authored mount-control and buck-resistance difficulties, while item-mounted tack semantics come from the item system. The riding gear profile aggregates `IRidingGear` components from the mount and rider, then applies penalties for missing saddle, bridle, reins, bit or explicit bitless control, saddle pad, and stirrups. Bareback riding is still allowed, but movement control and buck/fall resistance checks are harder. Group movement cannot add a rider's mount unless that rider is the primary controller and passes the same mounted control path.

### Group AI
| Contract | Role |
| --- | --- |
| `IGroupAI` | Live runtime controller for a specific NPC group instance |
| `IGroupAITemplate` | Editable reusable template for creating `IGroupAI` instances |
| `IGroupAIType` | Behavior policy object that drives a group's state machine, role evaluation, and periodic behavior |
| `IGroupEmote` | Conditional group-emote rule with gender/role/target/action/alertness filters |
| `IGroupTypeData` | XML-persisted per-group state owned by a specific `IGroupAIType` implementation |

## Core Contract Behavior
### `IArtificialIntelligence`
`IArtificialIntelligence` is a reusable AI definition, not a per-NPC state object. A single AI record can be attached to:

- one or more NPC templates
- one or more already-spawned NPCs

That means most AI implementations are configuration-driven and must avoid storing per-NPC mutable state in the AI object itself unless that state is truly shared across every NPC using that AI.

The most important members are:

- `AIType`: persisted discriminator and builder-facing type identity
- `CountsAsAggressive`: classification flag used by downstream systems
- `RawXmlDefinition`: saved XML configuration payload
- `Clone(string newName)`: duplicates the AI definition as a new shared AI record
- `IsReadyToBeUsed`: readiness gate for incomplete or partially configured definitions
- `HandleEvent` / `HandlesEvent`: event subscription and event reaction surface

### `IGroupAI`
`IGroupAI` is the live runtime object for one group instance. Unlike `IArtificialIntelligence`, it does own live state:

- current members
- current alertness
- current action priority
- group roles
- type-specific XML-backed `Data`

It points back to a reusable `IGroupAITemplate`, but the actual group state belongs to the instance.

### `IGroupAITemplate`
`IGroupAITemplate` is the editable reusable configuration for group AI. It defines:

- which `IGroupAIType` policy is used
- optional FutureProg-based avoid-cell logic
- optional FutureProg-based threat evaluation logic
- random group emotes

Templates do not use the revisable editing framework. Changes apply immediately to future and existing groups that depend on them.

### `IGroupAIType`
`IGroupAIType` is the real behavior brain for a group. It provides:

- `ConsidersThreat`
- `EvaluateGroupRolesAndMemberships`
- `HandleTenSecondTick`
- `HandleMinuteTick`
- `LoadData`
- `GetInitialData`
- `SaveToXml`

In practice, the type determines how a herd, pack, or family group behaves over time, while the template supplies builder-controlled progs and emotes.

## Runtime Ownership and Lifecycle
### Registries in `IFuturemud`
The gameworld exposes AI registries through `IFuturemud`:

- `AIs`
- `GroupAITemplates`
- `GroupAIs`

Concrete runtime registration happens in `Futuremud`, which supports `Add(...)` and `Destroy(...)` for all three.

### Boot and Load Order
The load order matters:

- `LoadAIs()` runs after future progs and body definitions are available.
- `LoadNPCTemplates()` runs after AIs, so template AI references can be resolved.
- `LoadNPCs()` runs before `LoadGroupAIs()`.
- Before any NPC logs in, assigned guards are cached by the identity they protect. This lets an NPC principal restore a guard even if the principal was created first. Guards assigned to offline players still wait for login. Companions excluded by the colocation policy retain the normal independent login path.
- `LoadGroupAIs()` first loads all group AI templates, then loads all live groups.

The practical consequence is:

- individual AIs can safely reference FutureProgs during load
- NPC templates can safely reference AI ids
- group instances can safely resolve both their template and their current member ids

### Persistence Model
#### Individual AI
Individual AI persistence is split across:

- `MudsharpDatabaseLibrary/Models/ArtificialIntelligence.cs`
- `MudSharpCore/NPC/AI/ArtificialIntelligenceBase.cs`

Each AI row stores:

- `Id`
- `Name`
- `Type`
- `Definition`

`Type` is the runtime loader discriminator. `Definition` is XML owned by the concrete AI class.

#### NPC Attachments
NPC templates persist through `NPCTemplates` rows. In addition to the template `Name`, `Type`, revision state, and XML `Definition`, templates may carry two builder-only metadata fields:

- `UniqueName`: optional stable lookup key for builder commands and `loadnpc(text)`
- `BuilderNotes`: optional free-form builder comment for design intent and maintenance notes

For simple templates, `npc set accent <language> <accent>` resolves a language already known by the NPC before looking up its accent. An unknown language or accent returns the normal missing-accent message without changing the template.

`npc rename <match regex> <replacement text>` changes the template `Name` through the shared atomic rename workflow. `npc renameunique <match regex> <replacement text>` remains the separate operation for the optional stable `UniqueName` lookup key. `npc clone <id|unique name> [<new name>]` validates a supplied name before persisting the clone; when no name is supplied it creates a collision-free default appropriate to the template type.

Blank unique names are treated as unset. Nonblank unique names are trimmed, cannot be entirely numeric, and must be unique case-insensitively among active template revisions: `Current`, `PendingRevision`, and `UnderDesign`. Historical `Rejected`, `Revised`, and `Obsolete` revisions may duplicate them.

`npc rename <match regex> <replacement text>` bulk-renames active template `Name` values. Matching is case-sensitive by default and uses standard .NET numbered or named replacement groups; inline regex options such as `(?i)` remain available. The command calculates and displays the complete old-to-new map before checking the virtual final state. Swaps and rename chains are therefore permitted, while blank, numeric, or case-insensitive collisions between distinct template IDs abort the entire batch. Simple NPC names are additionally checked against their configured naming culture.

Builders can bulk rename active unique names with `npc renameunique <match regex> <replacement text>`. It matches `UniqueName`, not the template display `Name`, and preserves the existing active-revision scope, numeric-result rejection, collision checks, and empty-replacement clearing behavior.

The same template `Definition` XML also owns load-time additions that apply only when a new NPC is created from the template. These additions are shared by simple and variable NPC templates and are not part of the general `ICharacterTemplate` contract. Current load-time additions include clan memberships, outfit templates, hooks, bank accounts, implants, and prosthetics.

NPC-template and live-NPC attachment are separate:

- template linkage: `NpcTemplatesArtificalIntelligences`
- live NPC linkage: `NpcsArtificialIntelligences`

This is why the same AI definition can be attached at template level and also attached or removed on specific live NPCs.

#### Scheduled NPC absence

`requestnpcabsence(character, text)` defers an opt-in departure until the next world check. The text names a Boolean character prog whose true result means stay away. The pending request is transient and tied to the primary NPC, original room and layer. The service rechecks eligibility before and after evaluating the rule. A character who is busy, injured, detained, staff-controlled, assigned to a performance, in a group or party, employed or providing an escort cannot use this feature to leave. Employment stasis and companion caching keep their own lifecycles.

The ordinary NPC logout saves `ScheduledNpcAbsence` with the rule ID. The world keeps the same offline actor in its cache, registers it on boot without a room login and evaluates only outstanding requests and absences on a fuzzy five-second heartbeat. A false, missing or invalid rule releases the actor through ordinary room login. Login clears the marker and tracking. Death and archival cannot trigger a replacement. `isnpcaway(number)` looks up a tracked identity without loading any character.

#### Group AI Templates
Group AI templates persist through `GroupAiTemplate` rows:

- `Id`
- `Name`
- `Definition`

The XML stores template-level avoid/threat progs, group emotes, and serialized `GroupAIType` configuration.

#### Live Group AI Instances
Group instances persist through `GroupAi` rows:

- `Id`
- `Name`
- `GroupAiTemplateId`
- `Data`
- `Definition`

`Definition` stores action, alertness, and member ids. `Data` stores type-specific runtime state owned by the chosen `IGroupAIType`.

### Loader Registration and Discovery
#### Individual AI
`ArtificialIntelligenceBase.SetupAI()` scans the executing assembly for subclasses that expose a public static `RegisterLoader()` method.

Each concrete AI class normally registers:

- a database loader via `RegisterAIType(...)`
- a builder loader via `RegisterAIBuilderInformation(...)`

If a class registers only the database loader, it can load existing rows but cannot be created from the `ai edit new ...` builder workflow.

`WildAnimalHerdAI` is registered for loading with a deprecation message. Builders can inspect, edit and assign existing definitions. `ai typehelp wildanimalherd` explains the deprecation. Both `ai edit new wildanimalherd` and `ai clone` reject attempts to create another definition of this type.

#### Group AI Types
`GroupAITypeFactory.InitialiseGroupAITypes()` scans for `IGroupAIType` implementers that expose a public static `RegisterGroupAIType()` method.

Each registered group type supplies:

- a database loader from XML
- a builder loader from command arguments

### Heartbeats and Event Subscriptions
#### Individual NPC AI
Live NPC event dispatch is owned by `NPC`:

- `NPC.HandleEvent(...)` first notifies subscribed `IEventObserverAI` definitions, then forwards the event to ordinary AIs in attachment order until one handles it. Observer return values do not consume events. `NaturalTrapAI` uses this capability so a hunting AI cannot starve trap maintenance of its minute tick. Primary and secondary NPC instances share this dispatch policy, including the dead, stasis and `IPauseAIEffect` gates.
- `NPC.HandlesEvent(...)` returns true if either the NPC itself or any attached AI claims the event

Periodic tick wiring is explicit:

- `NPC.SetupEventSubscriptions()` subscribes only to heartbeat events claimed by the combined installed-hook/AI `HandlesEvent` result, including hook-only NPCs
- `NPC.ReleaseEventSubscriptions()` always detaches all four periodic delegates on quit/unload/inactivity, even if an AI has since been removed; repeated setup does not duplicate subscriptions. Primary, secondary and scripted NPC instances share this rule, and dead/stasis instances stay detached.

That means `HandlesEvent` is not just documentation. It directly controls whether the NPC is subscribed to expensive repeating heartbeats.

#### Periodic decisions under load

Automatic NPC and group ticks share a sliced world-thread queue. Each NPC's entire periodic event travels together, including hooks on paused or hook-only instances. Repeated pending callbacks coalesce, and detaching the subscription cancels queued work. Every AI on the event gets a fresh allowance for selected Boolean decisions. One group tick shares its allowance across all candidates. A failed check ends the decision without applying a fallback or replaying earlier actions. See [the exact coverage and recovery contract](../Core/World_Callback_Execution.md#periodic-npc-and-group-decisions).

Walking, flying and arboreal wanderers revalidate the actor and attached AI when their wait expires. `Wanderer` and `FlyingWanderer` now persist `IsWanderingProg` on save and clone. Older XML without the element keeps the always-true default. A choice lost by an earlier save has to be reconfigured.

#### Optional native door-smash scheduling

All `PathingAIBase` AIs retain their legacy native door-smash cadence unless a builder sets `smashdelay <prog>`. The optional prog must return `Number` and accept `(Character smasher, Exit obstruction)`; its result is a nonnegative delay in milliseconds. Negative results become zero. Delay timestamps use exact decimal and integer tick arithmetic and saturate at the last representable timestamp, so even `decimal.MaxValue` cannot overflow the scheduler.

When configured, the callback runs before the first native smash for a newly created `BreakDownDoor` focus and again after each real native smash attempt. The focus keeps its own transient next-attempt time, so different NPCs using the same AI remain independent. The focus and its wait are intentionally not saved: after a reload, reconstructed pathing calls the prog again before any attack. A pure delay callback therefore establishes a fresh future delay after downtime; it does not catch up missed attacks. Feature callbacks that persist policy state must preserve that no-catch-up reconstruction rule. Use `smashdelay none` to restore the legacy cadence.

Focus validity is checked before that first callback. Once valid, a null due time is initialised even while another effect blocks general actions or the `smash` command; the blocker still suppresses the native attack, and repeated blocked ticks reuse the same due time rather than calling the callback again.

Repeated movement attempts by the same `FollowingPath` episode against the same closed exit reuse that episode's existing `BreakDownDoor` focus. They do not append another focus or replace its due time. Different episodes and different exits retain independent focuses, including legitimate ownerless paths.

A smash-enabled route promises a door edge only while the current obstruction is closed, permits smashing, has an `IDestroyable` damage component, and the actor has at least one currently usable natural or feasible weapon smash. The same predicate is rechecked by the final consumer before scheduling or attacking. If the feasible attack set disappears, the AI removes that owned episode and replans rather than recreating a focus and callback indefinitely. Ordinary openable/traversable routes are evaluated first and are unchanged.

The focus is discarded when pathing is disabled, the NPC is dead or unable, the NPC leaves the exit origin, or the exact obstruction is no longer a closed door. Scheduling does not replace the native smash implementation: attack selection, damage, stamina, output, noise, and the ordinary command delay remain owned by the existing path.

#### Group AI
Group AI instances subscribe themselves directly on creation/load:

- `FuzzyTenSecondHeartbeat`
- `FuzzyMinuteHeartbeat`

`GroupAI` then delegates those ticks to its `GroupAIType`.

### Founder Live Wildlife Diagnostics
Configurable prey policy, observable risk assessment, ambush/trap openings, extraction and venom withdrawal are documented in [Predator Hunting](./Predator_Hunting.md). These opt-in AnimalAI settings preserve legacy XML behaviour and keep per-NPC intent in a saving effect. Group hunts apply each member's prey eligibility; defensive reactions remain separate.

For development and post-seed verification, Founder-level `impdebug` has a small retained wildlife toolkit:

- `impdebug wildlife [here|<npc id>]` reports the live `AnimalAI` activity state and reason, local `SeasonGroup`, dormancy mode, habitat band, survival urgency, and group role/control/action.
- `impdebug wildlife hungry <npc id>` drives a loaded wildlife NPC's existing needs model into hunger so the normal feeding or group-hunt path can be exercised deterministically. It never starts combat directly or changes an AI definition.
- `impdebug wildlife group <group id>` reports the live group schedule, rest/need gating, visible non-member candidates, template matches, and actionable threat count without changing the group.
- `impdebug heartbeat hour|minute|second|5second|10second|30second` invokes the selected cadence immediately. Use an hour heartbeat after `impdebug addtime <days:hours:minutes:seconds>` when a weather controller must refresh its seasonal state.
- `impdebug flush` commits queued saves and outgoing messages before a local restart or a persistence check.

These commands are diagnostics only; they do not alter a wildlife definition or bypass its normal AI logic.

### Template memberships and lasting authority

When loading a registered, persistent NPC, template additions apply its starting clan membership through the native membership records, including rank, paygrade and appointments. Existing memberships are left alone. Temporary examples do not gain persistent rows. Inspect the actual character after loading and after a restart, especially for an appointment such as a judicial office. An AI description, tool grant or saved intention cannot substitute for that membership.

## How AI Interacts with the Rest of the Engine
### NPC Templates and Spawned NPCs
`NPCTemplateBase` stores a list of `ArtificialIntelligences`. Builders manage these with:

- `npc set ai add <which>`
- `npc set ai remove <which>`

`NPCTemplateBase` also stores non-AI load additions that builders manage from the same template-editing surface:

- `npc set clan ...` for clan memberships, paygrades, and appointments
- `npc set outfit ...` for outfit templates to materialise on load
- `npc set hook ...` for character/NPC-valid hooks; adding or removing template hooks requires Senior Admin, matching direct hook installation permissions
- `npc set bank ...` for NPC-owned bank accounts and opening balances
- `npc set implant ...` and `npc set prosthetic ...` for installed body equipment

NPC-template lookup resolves numeric ids first, exact `UniqueName` second, then legacy name matching. This applies to normal builder surfaces such as `npc show`, `npc edit`, `npc clone`, `npc load`, spawners, magic effects, agriculture herd templates, and craft NPC products.

When a new `NPC` is created from a template, the template's AI list is copied into the NPC's `_AIs` collection. The references still point at shared AI definitions.

Load additions run during new NPC creation after the NPC is registered with the gameworld and before the template `OnLoadProg`, caller-specific on-load progs, and `NPCOnGameLoadFinished`. They do not reapply to already-persisted NPCs during server boot. Builder-time commands validate references where possible, but load-time validation is authoritative so drifted clans, appointments, hooks, outfit templates, account types, item prototypes, or body compatibility are skipped with warnings rather than preventing the NPC from loading.

### Live NPC Overrides
Builders can also attach or remove AIs from an already spawned NPC with the `ai add` / `ai remove` builder flow in `NPCBuilderModule`.

This is useful when:

- a particular spawn should diverge from its template
- testing or live administration needs a quick override

### NPC Spawning
`NPCSpawner` interacts with AI in two notable ways:

- newly created NPCs receive `EventType.NPCOnGameLoadFinished`
- territory-aware open-territory spawning looks for a `TerritorialWanderer` on the template and asks it for candidate cells

That makes `NPCOnGameLoadFinished` a useful initialization hook for AI authors, and it means some AI implementations participate in spawn placement before the NPC ever starts normal behavior.

### FutureProgs
FutureProgs are a core part of the AI architecture. Many AIs use progs for:

- target selection
- gating behavior on or off
- room/path filtering
- legal or social judgment
- fees, permissions, and dialogue outcomes
- combat or threat logic

Group AI templates also use progs for:

- avoid-cell logic
- threat evaluation

The runtime pattern is generally:

- the AI keeps the long-lived reactive behavior in C#
- builder-supplied progs supply game-specific policy decisions

### Pathing and Movement
Movement-centric AI commonly relies on:

- `WandererAI`
- `PathingAIBase`
- `PathingAIWithProgTargetsBase`
- `TerritorialWanderer`
- `FlyingWanderer`
- `TrackingAggressorAI`
- `PathToLocationAI`

The pathing bases centralize door handling, path following, fallback logic, and waypoint/prog-driven destination logic. New movement-heavy AI should usually extend one of these instead of re-implementing path and heartbeat plumbing from scratch.

### Combat

`AggressorAI` optionally persists an `AcquisitionRange` in rooms. Builders set `range <number>` (zero means local only), or `range weapon` to restore the legacy readied/readiable-weapon-derived radius. Omitting the XML element preserves legacy content. An explicit radius lets melee NPCs acquire nearby targets without inventing a ranged weapon. Acquisition still uses the target prog, native visibility, peaceful effects and engagement checks. Once engaged, ordinary combat settings determine whether and how the NPC approaches; a radius does not grant movement through blocked exits or override stationary tactics.

Combat-facing AI currently covers several distinct roles:

- pure aggression and target acquisition
- escalation and selective aggression
- disengagement / truce handling
- rescue/support behavior
- sparring
- herd/group threat response

The dominant combat event families used by current AI are:

- `EngageInCombat`
- `EngagedInCombat`
- `LeaveCombat`
- `TargetIncapacitated`
- `TargetSlain`
- `NoNaturalTargets`
- `TruceOffered`

### Law, Shops, Doors, and Social Systems
AI is already integrated into several content-heavy subsystems:

- `EnforcerAI` and `JudgeAI` interact with legal/court systems
- `LawyerAI` integrates with courtroom and hiring flows
- `ShopkeeperAI` reacts to shop events and restocking
- `DoorguardAI` reacts to door knocks and movement commands. When a close is due, the guard checks both rooms for active crossings of the same physical exit. It retries after three seconds while anyone is crossing. Cancelled movements and other exits do not delay closure.
- `CommandableAI` and `MountAI` expose player-to-NPC control surfaces
- `ReactAI` handles lightweight social/environmental reactions

### Emotes and Output
Many AI types store builder-authored emotes in XML and emit them during reactions or movement. Emote validation matters because the engine often expects:

- `$0` to be the acting NPC
- `$1` to be a target when one exists

Group emotes are stricter still because they can depend on target-role availability.

#### Idle actions and social reactions

`IdleEmoterAI` and `ReactAI` check the actual recipient's attachments. Their XML accepts optional `<Pacing personal="300" room="180" audience="true"/>`. Omitted values leave both limits and audience checks off. Actor and room waits are transient, keyed by live object and shared across participating definitions. Ambient events, witnessed damage, receiving an item and direct replies have independent waits. Only the first two use a shared room wait. An action prog is part of the paced reaction, so a suppressed gesture also suppresses its action. Emotes require an available actor and use normal visual output.

An idle `Emote` element accepts a positive `weight` (default one) and an optional Boolean character `prog` ID. The ten-second heartbeat schedules one delayed action per attached idle definition. At expiry, recheck the place, layer, attachment and availability, then evaluate conditions within a single periodic decision allowance. With multiple eligible texts the last idle text is excluded. Removing a definition cancels its pending idle or reply work. Neither wait is persisted.

Each named `Reaction` has an optional Boolean `Prog`, an `Emote` and an optional Void `Action`. The receiving character comes first for both progs. See the [builder table](../Builder%20Guides/NPC_Builder_Guide.md#give-a-bystander-something-to-do) for the remaining arguments. The dispatcher preserves priority if a predicate changes the attachment list. Detached AIs are skipped and new ones wait for a later event.

`Reply` holds an optional Text prog ID. `ReplySeconds` defaults to ten. The non-player output handler offers eligible original player speech to a single consumer. An AI-controlled agent definition excludes authored replies. A directed, ordinary-volume utterance requires full comprehension on one normal language perception pass. A two-second delay lets the question finish. The NPC rechecks both participants, presence, attachment, language and availability before calling the prog and again before speaking. Empty answers produce no output. Native speech uses generated provenance without a peer conversation, so it cannot trigger another authored reply. There is no external service involved.

### Group Membership
Group AI is a separate runtime system from per-NPC `IArtificialIntelligence`, but they are not mutually exclusive. A group member NPC may still have normal individual AI attached. In practice:

- individual AI controls local reactive behavior
- group AI controls collective priorities, movement, and alertness for the herd/pack/family

Each `INPC` exposes its loaded `GroupAI` membership without a duplicate database column. An NPC can belong to one live group only. Builder attempts to add a member that already belongs to another group are rejected; on loading old data with duplicate memberships the lowest-id group wins, the later memberships are removed, and an administrative warning is emitted.

Group types can expose a `GroupAIControlScope` to claim `Movement`, `Feeding`, `Threats`, `Activity`, `Shelter`, and/or `Senses`. A group owns only the scopes it claims; `AnimalAI` retains direct combat, urgent survival, and unclaimed reactions. This prevents a social animal from simultaneously wandering, fleeing, or seeking food to competing individual and group instructions. If every live member's `AnimalAI` requires rest, a wildlife group also rests even if the group template's activity window is open; combat, immediate threats, and urgent needs remain valid interruptions.

### Wildlife perception and feeding priority

`AnimalAI` acquires remote characters with a silent scan rather than treating pathfinding as omniscient perception. The scan uses `ScanPerceptionCheck`, cell spot difficulty adjusted by distance, contextual scan size, ordinary visible-door and corner rules, layer visibility, obscurity, and `CanSee`. It is capped at the smaller of the profile's effective awareness range and the engine's five-cell ranged-target memory. Successful scans register the character through `SeeTarget`; a remote live prey candidate must remain a current visible seen target before a predator selects it.

Local prey in the same reachable layer remains immediately eligible, so an immediate threat or defensive reaction is not delayed by a scan. Movement profiles additionally validate the prey's target layer before hunting: ground predators do not select underwater or aerial prey, swimmers can use water layers, flyers cannot use underwater layers, and arboreal profiles restrict their hunt to ground/tree layers. A failed, stale, or movement-unreachable prey target is discarded rather than repeatedly rebuilding an empty route. RouteCells use their authored longitudinal positions and room-equivalent range for the same scan gate.

Group-controlled animals perform those scan checks through their leader and sentries instead of every member. Before a hunting or scavenging group issues a fresh-kill attack, hungry members use the ordinary accessible local-corpse eating path. A remaining edible same-layer corpse suppresses the live hunt; the individual predator order remains local carrion, remote scavenging, remote foraging, then live prey.

Use group AI when the behavior needs to coordinate across multiple NPCs and maintain shared group state.

Linked SeniorAdmins can inspect individual AI assignments and live group rosters from Discord with `/npc overview` and `/npc group id:<ID>`. Group membership alone leaves an NPC in the count for no individual AI assignments. [Discord NPC AI overview](../Core/Discord_Remote_Operations.md#npc-ai-overview)

## Builder Workflow
### `ai`
The `ai` command is the primary builder surface for reusable individual AI definitions.

Key operations:

- `ai list`
- `ai edit new <type> <name>`
- `ai clone <old> <new>`
- `ai edit <which>`
- `ai show <which>`
- `ai typehelp <type>`
- `ai set ...`

The concrete builder options for `ai set` come from each AI's `TypeHelpText` and `BuildingCommand(...)`.

### `npc set ai`
NPC templates attach and remove reusable AI definitions with:

- `npc set ai add <which>`
- `npc set ai remove <which>`

This is the normal way to make future spawns of a template inherit a behavior package.

NPC templates also support builder-facing metadata:

- `npc rename <match regex> <replacement text>`
- `npc set unique <name>`
- `npc set unique clear`
- `npc set comment <text>`
- `npc set comment append <text>`
- `npc set comment edit`
- `npc set comment clear`

`npc show` displays the unique name and builder comment. `npc list` includes the unique-name column; `+<text>` and `-<text>` search names, unique names, and builder comments, while `comment:<text>` searches builder comments directly.

### `ai add` / `ai remove`
Live NPC instances can be modified directly:

- `ai add <ai> <npc>`
- `ai remove <ai> <npc>`

Use this for live overrides and testing. Remember that the AI definition is still shared. You are changing which NPC uses that AI, not cloning the AI automatically.

### `gait`
`gait` edits reusable group AI templates.

Key operations:

- `gait list`
- `gait edit new`
- `gait edit <id>`
- `gait show`
- `gait clone <which> <newname>`
- `gait set name ...`
- `gait set avoid ...`
- `gait set threat ...`
- `gait set type <newtype> <builder args>`
- `gait set emote ...`

The production wildlife type is created with `gait set type wildlife <gender> <kind> <tactic> <activity>`. Once selected, `gait set kind`, `tactic`, `scope`, `preferred`, `shelter`, `range`, `wander`, and `activity` configure the type. `gait show` reports these settings. The `scope` value is a comma-separated `GroupAIControlScope` list, for example `Movement,Feeding,Threats,Activity,Senses`.

When a wildlife builder setting expects an enum value, an omitted or invalid value reports the complete coloured list of accepted values. This applies when creating a wildlife group and when editing its kind, tactic, or control scope; the finished `AnimalAI` settings use the same feedback for layers, activity times, dormancy, senses, and threat responses.

Template changes are immediate and non-revisable.

### `group`
`group` manages live group AI instances.

Key operations:

- `group new <template> <name>`
- `group delete <which>`
- `group show <which>`
- `group addmember <which> <who>`
- `group removemember <which> <who>`
- `group setaction <which> <action>`
- `group setalertness <which> <alertness>`

### Template vs Instance
This distinction is essential:

- `IArtificialIntelligence` is usually a shared definition reused by many NPCs
- `IGroupAITemplate` is a shared definition reused by many group instances
- `IGroupAI` is a live instance with its own mutable state

For individual AI, avoid storing per-NPC mutable state on the AI definition.
For group AI, storing mutable state on the instance is the whole point.

## Base Class Guidance
### `ArtificialIntelligenceBase`
This is the standard base for almost every individual AI implementation.

It provides:

- save/load helpers
- loader registration support
- clone behavior
- builder registration support
- default `HelpText`, `Show`, and `name` editing behavior
- utility method `IsGenerallyAble(...)`

When adding a new AI, this is usually your starting point.

### `PathingAIBase`
Use this when the AI's identity is "an NPC that periodically moves around according to rules".

It centralizes common movement concerns such as:

- doors and keys
- guards and smashing doors
- path following
- movement delays
- location filtering

When `CloseDoorsBehind` is enabled, shared `FollowingPath` movement leaves an open door alone while another character is actively moving through the same exit. This considers traffic in either direction and other members of a coordinated movement. If the NPC had to unlock the door for that traversal, it still closes the door and, when key use is enabled, locks it again behind itself.

With key use enabled, path planning checks the door’s built-in lock as well as any separately fitted locks. Each locked component requires a usable key. The NPC uses a carried keyring as one key and checks access again at the door. It relocks a built-in lock only if it unlocked that same lock on this crossing. An unlocked public shopfront can therefore stay unlocked while the worker uses a key to enter a private store.

Each path created through `PathingAIBase` is a transient episode owned by that exact AI instance. Any `BreakDownDoor` focus created while advancing the path belongs to the same episode. On an NPC with several pathing AIs, only the owner may advance, reconfigure, smash for, or clear that episode; attachment order does not select a preferred AI. The ownership and door-smash deadline are deliberately not persisted. After load, whichever AI creates the replacement path owns the reconstructed episode. `FollowingPath` instances created by patrols, group policies, or other non-`PathingAIBase` consumers remain ownerless and continue to be advanced by those consumers directly.

### `PathingAIWithProgTargetsBase`
Use this when pathing destinations should come from content configuration instead of hard-coded logic.

It adds FutureProg-driven path control such as:

- pathing enabled checks
- target selection
- fallback location selection
- waypoint routing

#### Destinations and route selection

`PathToLocationAI` stays put when the primary prog returns no room or the current ordinary room. The planner checks ordinary and hybrid routes to the primary before evaluating a fallback. Arriving at that fallback is sufficient. If the fallback is absent or also unreachable, the AI can seek the nearest reachable configured waypoint. The start-path prog receives the actual destination of the chosen path, including when the path ends at a waypoint.

`SearchDistance` defaults to 12 and accepts 1–50 exits or the equivalent spatial cost. An optional `PathRoomProg` takes a character and a candidate location and returns a Boolean. The planner caches room decisions for one search and checks each exit separately. A zero ID leaves the map unrestricted. A stale configured ID blocks the search. Relaxed obstruction planning still respects the room rule. The rule chooses routes for this AI and has no effect on other movement.

Door planning projects access from the approaching side for a door farther down the route. A key-using walker needs accessible keys for all the locked mechanisms. A walker without key use cannot count on those keys. At the door itself ordinary interaction checks still determine whether the character can unlock, open and pass through it.

Its concrete AI definitions use the same persisted door, key, guard, forced-movement, and door-smashing options as `PathingAIBase`. Construction and reload restore those common options before the first path search, while older definitions that omit an option retain the legacy `false` default. The specialised FutureProg and aggression fields are still loaded only by their owning class.

### `GroupAIType`
This is the base class for most group behavior policies. It contributes:

- active time-of-day handling
- default group data with remembered water/threat locations
- default role maintenance
- leader assignment logic
- generalized movement helpers
- random emote handling

New group behavior should usually derive from this base instead of implementing `IGroupAIType` from scratch.

### `GroupAITypeFactory`
This is the discovery and builder-entry point for group AI types. If a new group type is not registered here through the reflection-based static registration pattern, builders cannot create it from `gait set type ...`.

## Concrete AI Catalogue
The table below covers every current concrete AI file in `MudSharpCore/NPC/AI`.

| AI class | Builder-creatable | Main role | Notes |
| --- | --- | --- | --- |
| `AggressivePatherAI` | Yes | Prog-target pathing AI that hunts for attack targets and engages with delay/emote support | Aggressive classification |
| `AggressorAI` | Yes | Simple immediate aggression against prog-selected targets | Aggressive classification |
| `AnimalAI` | Yes | Compositional animal AI with configurable movement, home, feeding, water, threat, awareness, refuge, and activity strategy slots | Replaces the branch-only solo predator and forager classes; stores configuration in one AI XML payload and per-NPC water/threat memories in effects |
| `ArborealWandererAI` | Yes | Tree-dwelling movement AI that prefers arboreal layers and only descends when explicitly allowed | Built on `PathingAIBase` plus multi-layer pathing |
| `ArenaParticipantAI` | Yes | Arena-aware combat AI that handles preparation, ambush options, and opponent-only targeting inside arena events | Keeps arena rules out of the general aggressor family |
| `CombatEndAI` | Yes | Controls truce acceptance and post-incapacitation combat ending behavior | Reactive combat cleanup layer |
| `CommandableAI` | Yes | Lets players command NPCs subject to prog checks and banned-command rules | Good for guards, servants, followers; command progs receive the NPC as `ch` and the issuing player as `tch`, so stock authorization checks must evaluate ownership/rank from that perspective |
| `DenBuilderAI` | Yes | Craft-backed den or nest builder that claims a home cell and can defend it | Uses persisted per-NPC home/anchor state |
| `DoorguardAI` | Yes | Manages NPCs who respond to knocks, open/close doors, and enforce door access rules | Strongly tied to doors and command timing |
| `TollkeeperAI` | Yes | Uses the existing guard-exit effect to block the NPC's active `toll <direction>` exit, demands a FutureProg-priced toll for the prospective movement group, and grants temporary passage after payment | The shared AI stores pricing, emotes and deposit behaviour; per-NPC toll position is stored on the persisted `TollkeeperMode` effect, paid-passage state is stored on `TollExitPermit`, and the block can either add guard exemptions for the movers or move aside for the permit window |
| `EnforcerAI` | Yes | Legal-authority AI that identifies and reacts to wanted criminals | Heavy legal-system integration; can override its default `ALERT` emotes and responds to heard alerts while on patrol |
| `FlyingWanderer` | Yes | Movement AI for flying creatures that wander through valid rooms/layers | Movement-focused specialization |
| `IdleEmoterAI` | Yes | Periodic idle-emote generator | Lightweight ambience AI |
| `JudgeAI` | Yes | Courtroom/legal progression AI built on top of `EnforcerAI` | Specialized judicial behavior |
| `LawyerAI` | Yes | Pathing/hiring/court-participation AI for lawyers | Legal-service specialization |
| `LairScavengerAI` | Yes | Full scavenger AI that collects items and returns them to a remembered lair/home | Reuses the same persisted home-base state as `DenBuilderAI` |
| `MountAI` | Yes | Mount/rider permission and control logic | Implements `IMountableAI` |
| `PathToLocationAI` | Yes | Prog-target pathing AI that travels to resolved locations | Generic destination-following behavior |
| `ReactAI` | Yes | Local reactions and optional authored replies | Greet, farewell, weather, gift, receive, damage and hide |
| `RescuerAI` | Yes | Helps or rescues prog-defined allies/friends | Supportive combat/social behavior |
| `ScavengeAI` | Yes | Legacy scavenging AI that evaluates items and executes a scavenging prog | Despite the name, it does not currently implement a full lair-returning scavenger loop |
| `SelfCareAI` | Yes | Performs self-preservation tasks such as responding to bleeding | Reactive health-maintenance helper |
| `SemiAggressiveAI` | Yes | Selective aggression plus movement/pathing | Aggressive classification |
| `ShopkeeperAI` | Yes | Shop staff behavior, buyer reaction, and restocking response | Shop-system integration |
| `SparPartnerAI` | Yes | Tracks the specific challenger's invitation during its delay, rechecks eligibility and consumes the pending offer on acceptance. Old invitations expire silently after separation or entry into combat. | Training and friendly combat |
| `StealthAI` | Yes | Hiding/sneaking cadence and stealth posture behavior | Tick-driven stealth utility |
| `TerritorialWanderer` | Yes | Territory-seeking and territory-maintaining wanderer AI | Also used by spawner open-territory placement |
| `TrackingAggressorAI` | Yes | Aggression AI that can track enemies over distance | Aggressive classification and pathing-heavy |
| `WandererAI` | Yes | Core wandering AI for non-flying movers | General-purpose locomotion package |
| `WildAnimalHerdAI` | No, deprecated | Individual herd behavior with its own role, threat and reaction model | Existing definitions remain usable and editable |
| `ArtificialIntelligenceBase` | Not applicable | Shared base class | Not a concrete AI type |
| `PathingAIBase` | Not applicable | Shared movement/pathing base | Not a concrete AI type |
| `PathingAIWithProgTargetsBase` | Not applicable | Shared prog-target pathing base | Not a concrete AI type |

### Reading the Current AI Set
The current AI roster clusters into a few families:

- aggression and combat: `AggressorAI`, `AnimalAI`, `AggressivePatherAI`, `SemiAggressiveAI`, `TrackingAggressorAI`, `ArenaParticipantAI`, `CombatEndAI`, `RescuerAI`, `SparPartnerAI`
- movement and territory: `WandererAI`, `FlyingWanderer`, `PathToLocationAI`, `TerritorialWanderer`, `AnimalAI`, `ArborealWandererAI`
- service/content roles: `DoorguardAI`, `ShopkeeperAI`, `LawyerAI`, `JudgeAI`, `EnforcerAI`, `MountAI`, `CommandableAI`
- ambience and lightweight reactions: `IdleEmoterAI`, `ReactAI`, `StealthAI`, `SelfCareAI`
- animal/specialized behavior: `AnimalAI`, `WildAnimalHerdAI`, `ScavengeAI`, `DenBuilderAI`, `LairScavengerAI`

`AnimalAI` exposes named strategy slots to builders: `movement` (`ground`, `swim`, `fly`, `arboreal`, `amphibious`), `home` (`none`, `territorial`, `denning`), `feeding` (`none`, `predator`, `denpredator`, `forager`, `scavenger`, `opportunist`, `omnivore`, `denomnivore`), `water` (`off`, `drink`, `immerse`, `surface`), `threat` (`passive`, `flee`, `defend`, `hungrypredator`), `awareness` (`none`, `wary`, `wimpy`, `skittish`, `guarding`), `refuge` (`none`, `home`, `den`, `trees`, `sky`, `water`, `prog`), and `activity` (`always`, `diurnal`, `nocturnal`, `crepuscular`, `custom`). It also has an `ecology` configuration group for shelter, seasonal range, nesting, and simple parental guarding helpers. Slot-specific builder commands configure movement range and layers, amphibious land/water filters and water bias, territory progs, den or burrow progs and craft, predator attack progs, engagement timing, awareness threat/avoidance progs, refuge layers/cell progs, activity windows, and ecology progs. `show` reports the slots together with readiness, and validation rejects impossible combinations such as `feeding denpredator` or `feeding denomnivore` without `home denning`, `refuge sky` without flying movement, `water immerse|surface` without water-capable movement, custom activity with no active times, nesting with no den or nest-site prog, or parenting with no protect prog or guarding awareness.

The `AnimalAI` water slot uses `NpcKnownWaterLocationsEffect` to persist water memories on each NPC. `water drink` remembers and uses drinkable local liquid sources. `water immerse` treats immersion in a valid aquatic cell as hydration, and `water surface` does the same while preferring cells with a surface-capable layer for air-breathing aquatic animals. When thirsty, animals satisfy water locally before eating, hunting, foraging, returning home, or building; pathing variants first attempt remembered water cells and then search nearby cells for a new compatible water source. If a remembered water cell is dry or no longer suitable when visited, the NPC forgets that location. The awareness slot similarly uses `NpcKnownThreatLocationsEffect` to remember recently seen threat cells with expiry. Wary, wimpy, and skittish animals consult current threats, avoid-cell progs, and remembered threat locations before survival needs.

The `AnimalAI` feeding, refuge, activity, home, and ecology settings cover the former branch-only solo predator and forager behavior plus basic solitary animal instincts. Predator variants eat local edible corpses before hunting and only choose edible prey when using hungry-predator threat behavior. Den predators and den omnivores claim killed prey, drag the corpse back to the den, and resume fighting if attacked while dragging or eating. Forager variants can eat fractional edible yields directly. For discrete food the helper checks the result's configured cost. A 100% cost requires one point, 25% requires a quarter point, and zero requires only a configured yield key. A wildlife group with an urgent unmet need can seek a reachable preferred neighbouring room with food. See the [primary production review](../Agriculture/Primary_Production_Runtime_Review.md) for how inherited race diets and food availability affect movement. Scavengers eat corpses, severed bodyparts, and edible items without hunting; opportunists combine scavenging and foraging without adding predator attacks; omnivores scavenge and forage before hunting. Denning animals return to their home cell when fed and watered, and can optionally create a burrow through the configured craft. Ecology settings let individual animals seek shelter, return to seasonal or nest cells, and defend protected young or friends through configured progs. Refuge and activity settings allow patterns such as wimpy animals retreating to a configured safe place, skittish arboreal animals returning to tree layers, and flyers returning to sky layers once thirst and hunger are satisfied. Finished catalogue profiles also set `feeding needs active`, so attaching one to an ordinary simple NPC template automatically supplies a persistent active needs model; no separate builder adjustment is required. Omitted legacy XML retains the older no-needs behavior.

Activity is authoritative for finished wildlife profiles. Diurnal, nocturnal, crepuscular, and custom inactive periods keep an animal resting unless it is in combat, under an immediate threat, or must meet a survival need. `dormancy` additionally supports seasonal `rest`, `hibernation`, and `torpor` policy using the local hemisphere-aware `SeasonGroup` name. `activity nestingseason` gates nest-building and parental behaviour, while `ecology seasonalhabitat <season group> <prog>` changes the preferred habitat in that season without widening tolerated transit. Preferred habitats guide normal movement, tolerated habitats remain traversable transit, and all other habitats are forbidden. Threat selection excludes same-race and same-group creatures before any custom threat prog runs. Contextual policy distinguishes ordinary encounters, hungry prey, attack/cornering, territory or den intrusion, threatened young, and aggressive seasons, with ignore, avoid, flee, posture, and attack responses. Posture has an authored emote, duration, and escalation response.

`senses` composes vigilant scanning, hiding, stalking/ambush, and lost-prey tracking with the compatible `StealthAI` and tracking runtime behavior. Stealth can now be gated by the same activity and habitat policy. Group-owned senses suppress only the overlapping individual cadence; direct threats and combat are still handled by the animal itself.

### Stock Individual Animal AI Templates
`AnimalSeeder` and `MythicalAnimalSeeder` retain their broad `Animal ...` rows as legacy examples. The separately repeatable `WildlifeCatalogueSeeder` supplies the production stock definitions: canonical `Wildlife - ...` wild/feral individual AIs, `Managed Animal - ...` individual AIs, and finished wildlife group templates. Those rows are owned and repaired by the package; clone a stock row before deliberately changing it.

The catalogue is deliberately shared-archetype based rather than one AI row per race. Its generated recommendation manifest gives every installed normal animal and every explicitly eligible non-sapient mythical beast exactly one wild/feral individual profile, plus either a finished group template or `Solitary`. It also gives every Agriculture herd race and the stock domestic companion races a managed alternative. Humanoid and sapient mythical peoples are explicitly excluded from wildlife recommendations.

Finished profiles cover terrestrial, arboreal, flying, freshwater, marine, coastal, riverine, amphibious, burrowing, colonial, migratory, hibernating, ambush, hunting, scavenging, and managed ecology. Aquatic profiles use `water immerse` or `water surface` where terrain-water hydration is the better default than drinking from containers. The catalogue never creates NPC templates or live groups: attach the recommended individual AI to an NPC template, then create a live group from the recommended group template for social animals.

The remaining intentional boundary is setting-specific content: species-specific prey/fear filters, breeding and offspring spawning, continent-scale migration routes, and sapient social behavior remain builder or game specific.

## Group AI Catalogue
### Current Group Types
Current builder-registered group AI types live under `MudSharpCore/NPC/AI/Groups/GroupTypes`.

| Group AI type | Main role | Notes |
| --- | --- | --- |
| `FamilyPredatorGroup` | Coordinated family-style predator packs | Uses predator-group behavior with a home/family bias |
| `NeutralHerdGrazers` | Herding grazers that react defensively but are not strongly territorial | Good baseline passive herd |
| `TerritorialHerdGrazer` | Herd grazers with territorial behavior | Combines herd and territory pressure |
| `WimpyHerdGrazers` | Highly evasive grazer herds | Strong flee/avoid posture |
| `WildlifeGroupAIType` | Finished shared wildlife coordination | Configurable herd, pack, family, pride, flock, school, pod, colony, swarm, or managed group across land, air, trees, water, and amphibious habitats |

There are also shared bases:

- `GroupAIType`
- `PredatorGroupBase`
- `HerdGrazers`

`WildlifeGroupAIType` supplies coordinated grazing and terrain-yield depletion, focus hunting, sentry/scout-style vigilant sensing, group posturing, controlled retreat, care of young, return to den/roost, and aquatic ambient movement. Its seeded templates include grazing and family herds; packs, a pride, and scavenger clan; ground, roosting, migratory, and waterfowl flocks; freshwater/marine/hunting schools and a surface-breathing pod; amphibious, burrowing, insect, and raptor colonies; a mythic hunting flight; and managed livestock, poultry/waterfowl, and companion groups.

### Alertness Model
Current alertness states are:

- `NotAlert`
- `Wary`
- `Agitated`
- `VeryAgitated`
- `Aggressive`
- `Broken`

Template threat progs and type-specific threat logic push the group between these states. Alertness then influences:

- emote eligibility
- threat response
- priority selection
- movement and posture decisions

### Action Model
Current `GroupAction` values include:

- `FindWater`
- `FindFood`
- `Graze`
- `Sleep`
- `Rest`
- `Alert`
- `FindShelter`
- `AvoidThreat`
- `Flee`
- `FleeToPreferredTerrain`
- `FleeToDen`
- `Posture`
- `ControlledRetreat`
- `AttackThreats`
- `MoveFood`
- `FindMate`
- `Mate`

In practice, only some are used by the current stock group types. The enum is broader than current implementation coverage.

### Role Assignment
Current roles are:

- `Leader`
- `Pretender`
- `Child`
- `Elder`
- `Outsider`
- `Adult`

`GroupAIType.EvaluateGroupRolesAndMemberships(...)` assigns missing roles, removes stale role entries for departed members, and ensures a leader exists.

### Group Emotes
Group emotes live on the template and are filtered by:

- emoter gender
- emoter role
- target role
- age category
- required action
- min/max alertness

When a target role is required, the emote text must remain valid with a `$1` target. Removing the target requirement without fixing the emote text is explicitly guarded against in the builder flow.

### Template Progs
Current template-level group progs are:

- avoid-cell prog
- threat-evaluation prog

Both support multiple compatible signatures so builders can choose whether alertness is passed as text, number, both, or not at all.

### Group Data Persistence
The group type owns runtime XML data through `IGroupTypeData`. The shared base data already tracks:

- last emote time
- known water locations
- known threat locations

Type-specific implementations extend that data with their own state.

Membership XML stores each member role and accepts older XML without a role. The wildlife group data also persists its home/roost and recent foraging cell, while repaired legacy group data preserves previously dropped family-home, adult-death, and child-attack state.

## Event and Hook Relationship
AI depends heavily on the event system but does not use it in exactly the same way as hooks.

At a high level:

- individual AI receives events directly through `NPC.HandleEvent(...)`
- hooks receive events through `IHook.Function`
- heartbeat events for NPC AI are opt-in through `HandlesEvent`
- heartbeat events for group AI are directly subscribed by the group instance

Use [Event_System_for_AI_and_Hooks.md](./Event_System_for_AI_and_Hooks.md) for the event contract and hook workflow details.

## Implementation Guidelines, Edge Cases, and Tips
### 1. Treat XML as a real schema
Each concrete AI owns its own `Definition` XML. If you evolve it:

- preserve load compatibility when possible
- make missing-element defaults explicit
- keep save and load logic in sync
- avoid hidden coupling between XML order and parsing

### 2. `HandlesEvent` is operational, not decorative
For NPC AI, `HandlesEvent` controls heartbeat subscription behavior through `NPC.SetupEventSubscriptions()`. Over-claiming events has real runtime cost.

Claim only the events the AI actually handles.

### 3. Event argument ordering is brittle
`HandleEvent(EventType type, params dynamic[] arguments)` depends on exact argument ordering. Always verify the order against:

- `EventTypeEnum.cs`
- `EventInfoAttribute`
- `show event <event>`

Do not infer argument order from the event name.

### 4. Builder registration is easy to miss
For a normal new AI type, you usually need all of:

- `RegisterAIType(...)`
- `RegisterAIBuilderInformation(...)`
- public static `RegisterLoader()`
- `SaveToXml()`
- load constructor from database row
- builder help text

If any of those are missing, the AI may load but not be creatable, or be creatable but not survivable across reboot.

### 5. Shared AI definitions are not per-NPC state
If you need mutable state that is different for each NPC, do not casually put it on an `IArtificialIntelligence` implementation. Either:

- derive it from events/effects on the NPC
- persist it elsewhere
- redesign the behavior around group or character state

### 6. `CountsAsAggressive` matters
Several AIs explicitly override `CountsAsAggressive`. New combat AI should set this deliberately rather than leaving the default accidentally.

### 7. Reuse the pathing bases
If the AI moves toward places or targets, start from `PathingAIBase` or `PathingAIWithProgTargetsBase` unless there is a strong reason not to. They already encode the engine's expected door, movement, and path-following behavior.

### 8. Prefer prog-driven policy over AI proliferation
If the behavior difference is mostly "who counts as valid", "which room qualifies", or "when should this be on", prefer a configurable prog before creating an entirely new AI class.

### 9. Prefer group AI for truly shared behavior
If the behavior depends on:

- multiple NPCs coordinating
- shared alertness
- leader/member roles
- remembered group resources or threats

then it likely belongs in group AI rather than duplicated per-NPC AI.

### 10. `WildAnimalHerdAI` is deprecated

`WildAnimalHerdAI` coordinates its own herds through per-NPC effects. Live groups use separate membership, roles and shared state. Existing herd effects, reactions and the `wildanimalherdrole` FutureProg function continue to use the legacy model.

Use `AnimalAI` with a Wildlife group policy for new herds. The Wildlife policy coordinates movement, feeding, sentries and shared threat responses, and can use role-sensitive emotes.

### 11. Group AI template edits are immediate
Because `IGroupAITemplate` is non-revisable, changes affect live behavior immediately. That is powerful, but it also means builders need to be careful with edits to progs, emotes, and type changes.

### 12. Template sharing is a feature and a risk
The same AI or group template may be reused widely. Before editing a shared AI definition, confirm whether you actually want to change all consumers or whether a clone would be safer.

## When to Use What
### Use a simple individual AI when

- behavior is local to one NPC
- decisions are mostly reactive
- little or no pathfinding is needed

Examples: `IdleEmoterAI`, `SelfCareAI`, `CombatEndAI`, `ReactAI`.

### Use a pathing AI when

- an NPC needs to move around intentionally
- room filtering and door behavior matter
- destinations come from fixed logic or progs

Examples: `WandererAI`, `FlyingWanderer`, `PathToLocationAI`, `TrackingAggressorAI`.

### Use a group AI when

- multiple NPCs need shared alertness and action priorities
- roles such as leader/outsider/child matter
- behavior should be coordinated at herd or pack scale

Examples: grazer herds and predator families.

## Recently Closed Runtime Gaps
The following individual-AI gaps described in earlier revisions of this document are now implemented:

### Arena-combat specialization
`ArenaParticipantAI` now provides an arena-specific combat family that:

- only activates while the NPC is attached to arena preparation/participation state
- limits targeting to opponents in the same arena event on other sides
- handles pre-fight preparation such as weapon-ready and optional ambush/hide behavior
- uses pathing to pursue arena opponents when they are not currently visible

### Den-building and lair ownership
`DenBuilderAI` now provides a craft-backed den or nest builder that:

- chooses and remembers a home cell per NPC
- starts or resumes a configured den craft at that home cell
- can identify and remember a den anchor item once the build is complete
- can optionally defend the claimed den via a prog

This is supported by a persisted per-NPC home-base effect (`NpcHomeBaseEffect`) that stores the home cell and optional anchor item without leaking that state onto shared AI definitions. Production wildlife shelters also receive a saving `WildlifeShelterClaimEffect`: it records the individual owner or live group, permits group sharing only where that profile enables it, releases an invalid claim after seven real-world days, and refreshes occupied AI-created shelters. Unoccupied created anchors morph away after thirty real-world days; missing or moved anchors are detected and rebuilt by the owning animal or group.

The production catalogue also supplies natural-trap bundles for web builders and burrow ambushers. Their `NaturalTrapAI` only deploys the stock web-snare or burrow-ambush trap at a valid owned shelter site, rather than claiming arbitrary world items.

### Arboreal specialization
`ArborealWandererAI` now fills the tree-dwelling movement gap by:

- preferring configured tree-capable layers
- wandering among cells whose terrain supports arboreal layers
- descending only when an explicit descent prog allows it

### True lair-return scavenging
`ScavengeAI` remains the legacy "evaluate and trigger a scavenging prog" AI.

`LairScavengerAI` is now the fuller scavenger implementation that:

- actively evaluates and collects visible items
- reuses the persisted home/lair state from `DenBuilderAI` when available
- falls back to a configured home-location prog otherwise
- returns scavenged items to the lair and deposits or drops them there

### Individual AnimalAI ecology and hydration expansion
`AnimalAI` now covers the individual-animal gaps that used to require broad placeholder templates:

- amphibious movement with separate land/water cell progs and a water-bias setting for ambient movement
- aquatic hydration modes for immersion-based and surface-breathing animals
- hunting omnivore and denning omnivore feeding strategies
- prog-backed shelter, seasonal-range, nesting, and simple parental-guarding helpers
- stock animal and mythical animal templates that exercise these modes for amphibians, aquatic mammals, crocodilians, bears, nesting birds, defensive parents, and weather-sensitive grazers

### Existing-type fixes landed during this pass
- `AggressivePatherAI` and `TrackingAggressorAI` now subscribe correctly to `CharacterEnterCellWitness`.
- `TerritorialWanderer` now accepts valid percentage input for the `chance` builder command.
- `ScavengeAI` now validates and displays `OnScavengeItemProg` correctly.

### Intentional content boundary
The production runtime supplies shared behavioral archetypes. Species-specific breeding and offspring spawning, continent-scale migration routes, setting-specific prey or fear exceptions, and sapient social behaviour remain game-content decisions.

## Practical Extension Strategy
When adding new AI, the safest progression is usually:

1. Decide whether the behavior is individual or group-oriented.
2. Reuse the nearest existing base (`ArtificialIntelligenceBase`, `PathingAIBase`, `PathingAIWithProgTargetsBase`, or `GroupAIType`).
3. Put world-specific policy into FutureProgs where possible.
4. Add builder help and validation at the same time as runtime logic.
5. Check the event metadata before wiring any new event-handling code.
6. Clone existing shared AI definitions instead of mutating them blindly when live content already depends on them.

## Related References
- Companion event document: [Event_System_for_AI_and_Hooks.md](./Event_System_for_AI_and_Hooks.md)
- Existing AI storyteller design for contrast with this subsystem: [AI_Storyteller_System.md](AI_Storyteller_System.md)

## Psychic disposition

`PsychicDispositionQuery` mediates discretionary aggression, target ordering and truce cooperation. Positive affinity discourages aggression; aversion affects ordering and cooperation. Configured refusal is never converted into permission. Enforcers retain legal duties. The `PsychicDisposition(character, subject)` FutureProg query exposes represented affinity/aversion for authored decisions without granting commands, prices, property rights or affiliation.

### Queued ordered combat actions

Commandable AI captures the accepted physical actor/controller, canonical IDs, original command text, authorizing prog and resolved command name. It prepares immutable grant provenance before running the acceptance predicate, then installs a scoped context only after approval. SelectedCombatAction created within that scope retains it. Native command guards still execute normally. The live AI attachment, same authorizing prog, current canonical command allowlist and executable policy are checked at execution, including after policy callbacks. Direct actions outside an order scope carry no order authority.

Durable corpse animations additionally retain the complete immutable lifecycle origin, including unique lifecycle GUID, creator, source/control deadline and animation deadline. The current active grant must match exactly; a replacement grant cannot authorize an old order. Diagnostic-only journal version changes do not replace that origin. Current physical identity/body/cell membership is verified without loading characters; distinct canonical objects sharing an ID refuse authority. Animated secondaries remain identity-local, and their borrowed dead owner's identity need not be alive. Independent following never supplies command permission and survives control expiry.

This is selected combat-action authority, not a general deferred-command system or completed PC charm. Builder-configured per-spell progs and canonical IC-command allowlists remain policy inputs; the planned PC-charm policy, other deferred mechanisms and full installed-world acceptance remain separate completion gates.

Ordered selected actions and their unchanged native moves also retain the exact combat context. Pure participation checks surround the executable policy, so leaving or replacing combat cannot transfer an old selected action into another fight or authorize a child resolution after a callback.

Retrieve, stand, change-position and reposition moves also revalidate after their own internal defender responses, before inventory or posture mutation. Refusal is sticky for that move and suppresses its action stamina cost. This qualifies those four paths; the remaining attack/manual/message/defence-Prog callback gaps are recorded in [the callback audit](../Armageddon/Magic/QueuedCommand_Callback_Audit.md). The original queued-authority checkpoint was rejected during parent review and remains uncleared as a comprehensive claim.


## Imported guard interactions

The Armageddon worldfile package composes conditional input hooks, native follow/bodyguard commands, periodic progs and `DoorguardAI`. Permission decisions remain package progs, including independently assigned Leader appointments. Noble-gate opening is asynchronous native door handling; a matching room-exit policy enforces permissions while the door is already open. Guard relationship queries and cleanup use loaded actors only, retaining an assigned ID for stale-target cleanup without materialising offline characters.

Defiler retaliation subscribes to the accepted Land magic gathering start witness event, not generic input or foraging. The event does not consume the command; an ensuing native combat action may interrupt its timed gathering normally. See [behaviour dispositions](../Seeding/Armageddon_Worldfile_Behaviour_Dispositions.md) for source attachments, exclusions and idle movement policies.

## Population of a live Group AI

The Group strategy on an NPC spawner reserves one live group ID. It counts active living NPC members, including living members in stasis and members outside the arrival zone. Quotas use template IDs across revisions. Group roles and activity-specific tick rosters do not affect that census. An empty group may recover unless survivor mode is enabled. Deleting the live group suspends recruitment.

The new recruit uses ordinary NPC construction, including its selected roles, merits, initial forms and template features. An explicit insert replaces the ordinary queued identity insert for this NPC. Merit-granted extra bodies are provisioned after commit. If provisioning throws, the primary NPC still enters play and the spawner retries the optional forms on a later check. Authored on-spawn and on-load callbacks see live membership. If a later publication callback throws, the spawner pauses until restart to avoid repeating its side effects. If the database loses a commit acknowledgement, the spawner checks for the generated NPC identity through a fresh session before deciding whether to publish. If even that check is unavailable, it preserves the persisted membership and refill state and suspends recruitment for that group until restart.

The spawner's Definition XML persists its group ID, per-template minimum, target, eligibility prog and unfinished refill, batch limit, minimum real interval, visibility policy, last successful arrival and rotation cursor. A count strictly below minimum starts a refill. Reaching target completes it. Eligible rows share one per-check budget. Finishing a batch starts the interval even if occupied arrival rooms or conditions prevented other rows from filling. The group-wide and per-row Boolean predicates receive the live group ID and living character collection. Null, missing and unsuccessful predicates fail closed. Builder preview evaluates the same predicates, which should be side-effect free.

For each Group arrival the generated native NPC, its primary physical instance reference in GroupAi.Definition, and refill progress are saved in one transaction before publication to live load callbacks. Existing ordinary spawners continue to use zone counting and the normal loading entry point. Group spawner clones retain the authored rules and rooms and start unbound with fresh progress. See the [builder walkthrough](../Builder%20Guides/Wildlife_Habitats_and_Predator_Behaviour_Builder_Guide.md).
