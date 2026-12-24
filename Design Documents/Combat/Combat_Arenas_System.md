# Combat Arenas System

**Current master design.** Lifecycle, participation, observation, NPC preparation/cleanup, betting/finance, ratings, builder commands and persistence are implemented. The former implementation plan's phase assignments, sketched interfaces and initial-migration instructions are retired; use the live contracts below. The April snapshot is dated history, not a statement that later features are absent.

Current implementation anchors: [shared contracts](../../FutureMUDLibrary/Arenas), [runtime services](../../MudSharpCore/Arenas), [commands](../../MudSharpCore/Commands/Modules/ArenaModule.cs) and [focused tests](../../MudSharpCore%20Unit%20Tests/Arenas).

> **Note for Codex Agent**
> This document intentionally **omits concrete interface/class definitions and method signatures**. Implementations must align with the existing FutureMUD codebase patterns (projects, namespaces, base interfaces, event/callback mechanisms, EF models, scheduler, finance, prog hooks, combat events). Where this document mentions concepts like "interfaces," "events," or "models," treat them as **contracts and responsibilities**, not prescriptive code.

## 1) Purpose & Summary
Arenas are configurable venues that host structured combats - manual or automated - between PCs and/or NPCs, with registration windows, inventory handling, NPC backfill, spectator viewing, betting, ratings, and post-fight cleanup. Arenas are businesses tied to Economic Zones (banking, solvency, taxation), can be managed by non-admins, and integrate with FutureProg hooks at key stages.

This feature must remain **data-driven**, **extensible**, and **safe under failure** (cancel and refund on reboot).

### 1.1 Implementation Snapshot (2026-04-10)
- Event types now expose explicit elimination terms via `ArenaEliminationMode`: `NoElimination`, `PointsElimination`, `KnockDown`, `Knockout`, `Death`.
- Event types now include an explicit `AllowSurrender` toggle.
- Player surrender is implemented as `arena surrender [<event>]`; while in combat, this is the only allowed `arena` subcommand.
- Live events are monitored on a short scheduler interval and auto-transition to resolving when elimination conditions are met (instead of waiting for timeout only).
- NPC cleanup now respects dead combatants: dead NPCs are never forced to a non-dead state, and corpses are moved to stable/after-fight locations.
- Combatant classes now support a separate stable-only recovery toggle for post-event NPC full restoration (guest-like health reset after return).
- NPCs that are auto-resurrected or successfully fully restored during cleanup now have all matching corpses and severed bodyparts purged to prevent arena remains from persisting.
- Cleanup now forces arena participants to leave active combat before any return/restore teleports, preventing timeout/draw bouts from re-wounding restored NPCs in stables.
- Event types now expose configurable rating parameters: `ArenaEloStyle` (`TeamAverage`, `PairwiseIndividual`, `PairwiseSide`) and per-type Elo `K` factor.
- Ratings settlement now keys participants by persistent character ID snapshots, so rating writes still occur when character objects are not currently loaded at completion.
- Event type sides now support optional inclusive rating gates (`MinimumRating` / `MaximumRating`) for signup eligibility.
- Fixed-odds betting now prices sides from side rating strength and adjusts draw probability from rating spread parity.
- NPC auto-fill signup ordering now favours candidates and combatant classes closest to the target side rating profile.
- FutureProg now exposes `arenarating(character, combatantClass)` for script-level rating checks and filtering.
- Arena lifecycle text announcements now use watcher-suppressed output flags to prevent duplicated observer spam from per-room broadcasts.
- Arena no-quit/no-timeout phase effects now self-prune if their referenced event is no longer active, preventing stale saved effects from blocking players after crashes.
- Automatic combat retargeting now excludes incapacitated combatants during reacquire, preventing misleading target-switch echoes as knockout eliminations resolve.
- Arena phase transitions now support an optional arena-level hook prog (`OnArenaEventPhaseProg`) executed after transition announcements with arguments: `arenaId:number`, `eventId:number`, `eventName:text`, `phaseName:text`.
- Arena payout liabilities are now typed (`Bet`, `Appearance`) so outstanding/unclaimed reporting remains understandable.
- Appearance fees now accrue as collectible liabilities at resolve time instead of immediate mandatory disbursement attempts.
- Manager-facing arena views now display unclaimed money totals (unblocked + uncollected bet and appearance payouts).
- Managers can now deposit/withdraw physical cash to/from arena cash reserves, inspect stable NPC rosters with ratings, and query/list arena ratings with filters.
- Pari-mutuel settlement now guarantees a winning bettor never receives less than their staked amount; arena takeout is applied only to the losing side(s) pool.
- NPC full-restore paths now explicitly clear `PainTolerance` effects so reused arena NPCs do not carry boosted pass-out thresholds into future bouts.
- Staged participant placement now uses randomized, evenly spaced side start anchors across arena floor cells so opposing teams start as far apart as possible while varying room assignments between bouts.
- `ArenaSeeder` now treats the named stock arena package as rerunnable: helper progs, combatant classes, event types, and event sides are refreshed in place by stable names, while room wiring, finances, schedules, ratings, and live event data remain builder-owned runtime state.
- The rerunnable stock arena package now seeds `Duel` (1v1 Gladiator), `Team Skirmish` (2v2 Gladiator), `Squad Skirmish` (3v3 Gladiator), `Boxing Match`, `Wrestling Match`, `Champion Challenge`, and `Animal Bohort`.
- Stock arena combatant classes now include `Gladiator`, `Boxer`, `Wrestler`, and `Arena Animal`.
- `Champion Challenge` now seeds as a 1v1 format with an open challenger side and a closed, stable-backed champion side that auto-fills NPCs and enforces a minimum Gladiator rating of 1800.
- `Animal Bohort` now seeds with the shared `isanimal(character)` eligibility helper and a blank stock NPC loader prog that intentionally returns an empty character collection for builder override.
- Arena scoring progs now receive appended live scoring telemetry collections for scoring attackers/defenders, side indices, landed-hit flags, undefended-hit flags, normalized impact locations, and impact bodypart descriptions. These collections are populated only for successful live combat resolutions where both combatants are active participants in the same arena event.
- The seeded boxing scoring prog now awards exactly 1 point per landed, undefended strike to the head or torso, independent of wound count.
- Arena guardrails now cap live scoring telemetry snapshots and clear them during cleanup/completion/abort, require signup commands to originate from the arena venue before staging teleports occur, and require surrender to be tied to the participant's current arena bout rather than unrelated combat.
- Arena betting and ratings now use persistent character IDs for participant/self-bet checks, bound bet-history output, rating values, Elo K-factors, and recurring schedule intervals, settle multi-winner pari-mutuel pools by distributing the losing pool once across all winners, and reject missing-winner Elo results without rating changes.
- Arena manager rating lookup now resolves only visible characters or characters with existing ratings in the managed arena, avoiding arbitrary offline character materialisation and true-description disclosure.
- Arena date/time entry paths rely on shared date parsing that rejects daylight-saving invalid local times as normal validation failures instead of throwing command exceptions.

## 2) Core Concepts (finalized)
- **Combat Arena** = venue + operator. Belongs to an **Economic Zone**; uses bank/virtual cash and solvency controls. Periodic P&L/tax integration remains finance groundwork, as qualified below.
- **Managers**: configure event types, schedules, fees, funds, NPC policies, launch/abort events, and reserve slots; no admin needed except to wire NPC loader progs.
- **Combatant Classes**: name/description; eligibility prog; optional admin-only NPC loader prog; independent `resurrect NPC on death` and `fully restore NPC on completion` flags; per-combatant identity metadata (optional stage-name random profile, signature colour/items).
- **Event Types**: immutable templates (multi-side, multi-room support); define side capacities (fixed at type), eligible classes per side, optional per-side rating gates, fees (appearance/victory), BYO toggle, per-side outfit prog, scoring prog, elimination mode, surrender policy, NPC signup/auto-fill flags, and registration/prep/time-limit durations. Managers can **clone** types for quick variants (for example, different capacities).
- **Seeded Formats**: the stock arena package provides open-entry gladiator duels/skirmishes, regulated boxing and wrestling 1v1s, rating-gated champion challenges, and animal-only bohort examples as editable templates rather than hard-coded runtime special cases.
- **Elimination Terms**: event types define explicit elimination modes (`NoElimination`, `PointsElimination`, `KnockDown`, `Knockout`, `Death`). Higher-severity outcomes still count (for example, death satisfies knockout/knockdown conditions).
- **Surrender** — When permitted, `arena surrender` removes the active fighter from contention. In points bouts a team stays in contention while it has a fighter who has yet to yield. Fully conceded sides drop out of the score comparison. A sole remaining side wins immediately, even if the time-limit scorecard would have named a different winner.
- **Events (instances)**: created from an Event Type, optionally with **reserved slots** for characters/clans when **manually launched**; progress via a lifecycle (below).
- **Observation**: **remote viewing only**, via an arena-scoped watcher effect mirroring in-arena output with appropriate audio "quietening" and notice checks for subtle actions.
- **Betting**: **custodied** wagers (stake moved immediately). Two selectable models: **Fixed-Odds** (snapshot at bet time) and **Pari-Mutuel** (pool). **Draw** outcome supported. If arena lacks payout funds, **payout is blocked** and can be collected later.
- **Appearance Fees**: appearance payouts are persisted as owed liabilities on resolve and collected later; NPC recipients are controlled by event-type configuration.
- **Ratings**: Elo-style per **Combatant Class** (not global), applied when events reach **Completed**. Event types choose style (`TeamAverage`, `PairwiseIndividual`, `PairwiseSide`) and K-factor.
- **Restart recovery** cancels interrupted bouts before resuming the scheduler. Unsettled stakes are refunded once. Offline bettors and failed immediate payments receive a collectible payout. Events already settled keep their existing winnings and losses.
- **Disconnects**: PCs cannot quit (effect); no linkdead auto-logout in an event. If disconnected, they **remain** in the match.
- **Mercy Stoppage**: allowed when **all other sides** are incapacitated; managers can always stop a fight manually.

## 3) Spatial Model & Requirements
Arena configuration must include room sets:
- **Waiting Rooms** (>=1, ideally per side)
- **Arena Rooms** (1..N). For multi-room arenas, different teams start from randomized, evenly spaced room anchors to maximize initial separation while avoiding deterministic repeat starts where possible; fights may traverse rooms.
- **Observation Rooms** (remote watcher effect)
- **Infirmary** (PC destination on elimination)
- **NPC Stables** (spawn/return/resurrect)
- **After-Fight Rooms** (PC dressing/debrief)

Block event start until the required rooms for the Event Type are present and reachable.

## 4) Event Lifecycle (state machine)
```
Draft -> Scheduled -> RegistrationOpen -> Preparing -> Staged -> Live -> Resolving -> Cleanup -> Completed
                          \-> (Abort) -> Aborted
```
- **Draft**: instance created from type; capacities fixed by type; optional reserved slots configured on manual launch.
- **Scheduled** — A real-time recurrence uses the reference instant as registration opening. Both the projected start and the created event's live start include the registration and preparation durations. The scheduler checks that the venue is free when it opens registration and on subsequent retries. A later opening preserves a full registration and preparation window. Durations, time limit and betting model come from the event snapshot.
- **RegistrationOpen**: PCs/NPCs sign up (per-side policies). Bets accepted. Reserved slots enforced. If NPC auto-fill is enabled but the side has **no loader prog**, auto-fill is prohibited.
- **Preparing** — Close registration and run any configured backfill. If a multi-side event has entrants on fewer than two sides, abort and refund wagers before stripping or issuing kit. Otherwise proceed to preparation, outfit progs and waiting rooms.
- **Staged**: intro prog/echoes; teleport to arena rooms (teams start separately when available); countdown.
- **Live**: combat proceeds; scoring and elimination receive combat callbacks; observers see mirrored output with hearing/notice rules.
- **Live (termination)**: scheduler polling checks elimination conditions continuously; time limit remains a fallback/end-cap.
- **Resolving** determines the outcome, settles bets, awards fees and applies rating policy. A friendly spar involving only registered participants on the floor stops before the result is announced. This prevents another exchange during the delay before cleanup. Hostile and mixed fights retain the usual cleanup timing.
- **Cleanup**: run the configured outfit/BYO inventory cleanup; confiscate illegal kit per policy; force participants out of active combat; restore bundled inventory; teleport PCs to after-fight/infirmary; return NPCs and then apply optional full restoration only once they are back in NPC stables. Dead NPCs are handled as corpses for relocation and are not forced to non-dead states unless explicitly resurrected by class policy. NPC restorative passes reset health state and clear transient tolerance effects (including `PainTolerance`) before reuse. NPCs auto-resurrected by class policy, or fully restored in stables, have matching corpse and severed-bodypart remains removed. Item re-get failures (e.g., no usable hands) must fall back to nearby placement instead of deletion.
- **Completed**: immutable record.
- **Aborted**: manual stop or pre-live failure; default: refund wagers, no appearance/victory fees unless arena policy says otherwise.

### Game-clock fixtures and recovery

An event type can use one of two clocks. The existing `AutoScheduleIntervalSeconds` and `AutoScheduleReferenceTime` describe real-time registration openings. Alternatively, `AutoScheduleGameDays` and `AutoScheduleGameStart` describe the number of game days between bouts and the first **live start** as a stored `MudDateTime`. Selecting one mode clears the other. Turning off a template stops future bookings. Already issued events keep their own settings.

The game-time editor uses the arena economic zone's calendar, feed clock and local time zone. The scheduler uses `MudInstant` and the clock's own day length to calculate future occurrences. Registration opens early enough for both entry and preparation. Each duration is entered in real time and converted using the clock rate, rounding the lead up to a whole game second. A full card can close early and wait for the published start. A fixed game-time slot is skipped if another event occupies the venue at the opening. The next date stays on the original cycle.

Each issued game-time card stores its own `GameStart`. Game clock listeners govern opening, cutoff, staging and the start. `ScheduledAt` supplies a UTC estimate for sorting and compatibility. Live combat limits and cleanup still use elapsed real time. Players see game dates for these cards in `arena events`. Ordinary real-time listings use the viewer's account time zone.

On boot the engine reattaches listeners to scheduled and open cards, refreshes the UTC estimate and schedules future openings from the saved game date. An open card retains its ID, entries and stakes. Expired cards do not start late. The engine cancels interrupted preparation, staging and combat and recovers equipment and unsettled wagers. A settled event does not pay again.

The staging, preparation and participation effects on a character save the event ID in `Definition/ArenaEventId`. Their loaders also accept an ID directly under the effect. A missing or invalid ID causes the character loader to discard that effect so the player can log in.

**Phase Transition Hook**: after each successful state transition announcement, optionally execute the arena phase prog with `(arenaId, eventId, eventName, phaseName)` and swallow/log hook exceptions so transitions remain reliable.

## 5) Strategies (plugin design; responsibilities only)
### 5.1 Elimination
Current built-in elimination modes:
1. **NoElimination**
2. **PointsElimination**
3. **KnockDown**
4. **Knockout**
5. **Death**

Current behaviour rules:
- Death satisfies knockout/knockdown conditions.
- Surrender is treated as elimination only when event type `AllowSurrender` is enabled.
- Points elimination requires a scoring prog and can resolve via either explicit winning side indexes or by highest side score.
- Mercy stoppage still applies when only one side remains non-eliminated.

**Responsibilities** (to be mapped to repo constructs):
- Subscribe to combat events (hit/wound/KO/death/surrender).
- Maintain per-combatant elimination state.
- Expose terminal-condition and winner-resolution state to lifecycle services.

### 5.2 Scoring
Minimum strategies:
1. **TotalHits** (landed legal strikes; configurable: contact vs damage>0)
2. **HitsToVitals** (uses "Vital" bodypart flag; counts damaging hits)
3. **HitsWithSeverity(>=X)**
4. **NoScore**

Current scoring prog contract:
- Event scoring progs still receive the original append-only event context `(participants, sideIndices, arenaCell, eventTypeName, arenaName, eventName)`.
- New live-scoring telemetry is appended after the legacy arguments as collections: `scoringAttackers`, `scoringDefenders`, `scoringAttackerSides`, `scoringDefenderSides`, `landedHits`, `undefendedHits`, `impactLocations`, `impactBodyparts`.
- Older scoring progs remain valid because they can keep using any prefix of the argument list.
- `impactLocations` is normalized to coarse values such as `head`, `torso`, `upper-limb`, `lower-limb`, `appendage`, `other`, or `unknown`.
- The stock boxing scorer uses this appended telemetry and counts one point only when `landedHits > 0`, `undefendedHits > 0`, and the matching `impactLocations` entry is `head` or `torso`.

**Responsibilities**:
- Subscribe to combat events.
- Maintain per-side tallies.
- Expose score per side and "victory reached?" based on strategy rules.

## 6) Betting & Finance
**Models**:
- **Fixed-Odds runtime behavior**: side and draw quotes are rating-aware; side prices derive from side rating strength and draw pricing is adjusted by rating spread parity.
- **Fixed-Odds**: odds fixed at bet time from ratings; a fixed 5% house edge (not builder-configurable); stake **custodied** at placement.
- **Pari-Mutuel**: pool per outcome; dynamic payouts at close with a guaranteed stake floor for winners. Arena takeout is applied to losing pool contributions (not winner stake principal), preventing winner payouts below stake.

**Solvency & Settlement**:
- A character identity may enter or hold a wager on an event. The same identity check applies in both directions, including alternative bodies and reserved signups. Cancelling a wager before Live removes that restriction. If the arena has rooms assigned the Betting role, place wagers there. Cancellation and collection remain available elsewhere.
- The world setting `ArenaRefundUnbackedPools` defaults to false. When enabled, a completed pari-mutuel event with no winning tickets refunds each active stake. This includes an unbacked draw. The sporting result, ratings and any appearance fees stand. Fixed odds keep their normal settlement.
- Stakes must be refundable in the currency's change coins. Both fixed and pooled payouts use the change algorithm before checking solvency, debiting the arena or posting a claim. Each winner receives at least their stake. Any unpayable fraction stays in the arena. For two opposing stakes of 24 base units with a one-unit coin, a 10% take from the losing stake gives 45 payable units and leaves 3 in the arena.
- Settlement **blocks payouts** if insolvent; players may collect later when funds exist.
- Appearance fees are accrued as payout liabilities at resolve, using the same blocked/unblocked collection model. When collecting an old, unpayable winning ticket, the clerk may return a remainder smaller than the smallest change coin to the arena after successfully delivering the payable coins. Refunds and appearance claims remain at face value.
- Maintain a **withholding ledger** for unsettled liabilities to avoid taxing phantom profit.
- Unclaimed money reporting is based on unblocked, uncollected payouts for both bet and appearance liability types.

**Outcomes**:
- Sides + **Draw** supported across both models.


## 7) Ratings & Records
- **Per Combatant Class** Elo-style rating (not global).  
- Ratings are applied at event **Completed** by the arena ratings service (`ApplyDefaultElo`) and persisted by `ArenaId + CharacterId + CombatantClassId`.
- Event types configure Elo variant and pace: `elostyle` (`TeamAverage`, `PairwiseIndividual`, `PairwiseSide`) and `elok` (K-factor > 0).
- FutureProg can query ratings with `arenarating(character, combatantClass)` for scripted matchmaking and class filtering.
- Performance record fields per combatant (per class, optionally per event type): W/L/D, rating, last N bouts, stage name and signature colour; signature-item provisioning remains an extension.


## 8) Inventory & Equipment
- **BYO=false**: bundle/strip to secure bundle (same mechanism as jail); apply the outfit prog and follow the configured inventory cleanup policy. There is no separate class signature-item-set provisioning contract.
- **BYO=true**: optional screening prog may block contraband; apply the configured outfit/BYO policy; tag each participant's direct carried/worn/wielded items with a saveable BYO ownership effect at preparation and reclaim those tagged items to the original owner on cleanup.
- **BYO tracked item repair (NPC only)**: when the tagged owner is an NPC whose combatant class has `FullyRestoreNpcOnCompletion`, reclaimed BYO items are repaired during cleanup.
- **BYO tracking limits**: emergent/split descendants are not tracked automatically; only items that were explicitly tagged at preparation are reclaimed.


## 9) Visibility (Watcher Effect)
- Arena‑scoped watcher effect (separate from Admin Spy) mirroring **all** in‑arena outputs to observation rooms.
- Hearing model reduces audio volume; **notice** checks gate subtle actions (via EmoteOutput flags or equivalent).
- Outputs intended as broad system announcements should use output flags that bypass watcher forwarding to avoid duplicated observer spam from multi-room broadcasts.
- Private whispers remain private unless normal audibility would allow overhearing.


## 10) Roles & Permissions
- **Admin**: can set NPC loader progs; full control.
- **Property Owner/Lease**: hires/fires managers.
- **Manager (unrestricted)**: configure event types, fees, schedules; launch/abort events; reserve slots; manage funds (deposit/withdraw/transfer); choose betting model; toggle NPC signup/backfill.
- **Manager cash operations**: manager cash commands operate only on arena cash reserve; deposits require physical cash on the manager and withdrawals return physical cash (or ground pile fallback).


## 11) Taxation policy and current groundwork

This is the target accounting policy. Current snapshot periods and the unimplemented periodic settlement boundary are qualified in Current finance and provisioning limits below.

- Intended policy: tax on **net profit per period**.
- Track **withheld liabilities** for unsettled wagers so P&L reflects exposure.
- Arena manager financial views include **unclaimed money**: payouts for this arena with type `Bet` or `Appearance`, `IsBlocked=false`, and `CollectedAt=null`.


## 12) Failure Modes & Policy
- **Reboot during preparation or combat** — Cancel the interrupted event, return unsettled wagers and recover equipment. Scheduled and open cards follow the recovery rules above.
- **Disconnect**: participants remain; quitting/linkdead prevention effects applied.
- **Under-capacity start**: registration-close preparation attempts configured NPC backfill and then proceeds even if a side remains short. There is currently no event-type minimum-capacity switch.


## 13) Integration Contracts (to be defined by Codex)
> The following are **capabilities** and **responsibilities** to implement, not fixed signatures. Map them to the existing abstractions (e.g., ICharacter, finance, banking, rooms/locations, combat events, FutureProg, scheduler, effects).

### 13.1 Arena Core
- **Arena entity** with: economic zone, bank/virtual cash, solvency check (including withheld liabilities), managers list, combatant classes, event types, room set, betting/ledger facade, status string.
- **Event instance** that exposes: state, schedules/timestamps, per‑side rosters and capacity, reserve/withdraw/registration APIs, betting API, lifecycle transitions (start/abort), and a tick/heartbeat driver for timed transitions.
- **Room set** abstraction pointing to configured waiting/arena/observation/infirmary/stables/after‑fight locations.
- **Combatant identity** abstraction (PC/NPC) with stage name, class, performance record, signature colour/items; helpers to bundle/restore inventory and equip signature items.

### 13.2 Strategies
- **Scoring** and **Elimination** abstractions that receive combat events and maintain internal state; factories to build them from serialized config (data‑driven).

### 13.3 Betting & Ledger
- **Betting book** with pluggable model (fixed‑odds/pari‑mutuel), solvency checks, custody on placement, settlement on outcome, payout blocking when insolvent, and withheld liabilities ledger. 

### 13.4 Hooks & Effects
- **Phase transition hook** should be available as a dedicated arena-level callback receiving arena id, event id, event name, and phase name text.
- **FutureProg hooks** at: event creation, registration open, preparing, staged, live, resolve, cleanup; per‑actor elimination/kill/crit‑injury.
- **Watcher effect** scoped to arena; mirrors output respecting hearing/notice rules and honours output-level "ignore watchers" flags.


## 14) Persistence & Data Model Outline (repo‑agnostic)
Treat the following as **storage shape suggestions**; map to existing EF conventions and composed models in the repo. Use compact serialized fields (XML/JSON) for strategy configs and tallies to avoid schema churn.

- **CombatArena**: zone, property/lease, bank account?, use virtual cash, managers, room sets.
- **CombatantClass Persistence Note**: class definitions persist a second boolean for stable-only full restoration on event completion (`FullyRestoreNpcOnCompletion`) alongside resurrect-on-death.
- **ArenaByoEquipmentEffect Persistence Note**: tagged BYO items persist an item effect payload containing `EventId` and `OwnerCharacterId` until cleanup resolves and removes it.
- **CombatantClass**: arena, name/description, eligibility prog, NPC loader prog?, resurrect‑on‑death flag.
- **EventType**: arena, name/description, allow BYO, registration/prep/time‑limit, scoring config, elimination config, hooks, per‑side definitions (name/desc, capacity, appearance/victory fees, eligible classes, allow NPC signup, auto‑fill, outfit prog).
- **EventInstance**: type, arena, state, timestamps, rosters (incl. reservations), scores, outcome, per‑side data.
- **Wager**: event, bettor, outcome, stake, odds snapshot/pool share, payout, state, payment method snapshot.
- **Persistence implication**: pari-mutuel stake-floor changes and start-cell randomization are runtime-only behaviors and do not add or alter persisted schema fields.
- **Performance**: combatant, class, rating, W/L/D, signature colour/items, stage name.


## 15) Command Surface (no signatures; user‑facing spec)
**Admin/Manager**
- `arena create <name>`
- `arena set <arena> economiczone|property|bank|virtualcash <...>`
- `arena rooms set <arena> waiting|arena|observe|infirmary|stable|after <room ids...>`
- `arena eventtype side ... rating <min> <max>|none` and `arena eventtype side ... rating min|max <value>|none` (per-side rating gates)
- `arena class add|edit|remove …`
- `arena eventtype add|edit|remove …` (sides, capacities, fees, BYO, outfit prog, scoring, elimination, NPC policies, rating style/K via `elostyle` and `elok`)
- `arena eventtype clone <arena> <eventtype> as <newname> [mutations…]`
- `arena schedule <arena> <eventtype> open <time> start <time>`
- `arena start <event> [reserve side:<n> whom:<char|clan> [ttl:<span>] …]`
- `arena abort <event> <reason>`
- `arena fund <arena> deposit|withdraw <amount> [bankaccount]`
- `arena manager deposit [<arena>] <amount>`
- `arena manager withdraw [<arena>] <amount>`
- `arena manager stable [<arena>] [class <class>] [search <text>] [top <count>]`
- `arena manager rating [<arena>] <character>`
- `arena manager ratings [<arena>] [class <class>] [search <text>] [min <rating>] [max <rating>] [sort <name|class|rating|updated>] [desc] [top <count>]`
- `arena status <arena>` (balances, withheld, upcoming, live, liabilities)

**Players**
- `arena list` / `arena events <arena>` / `arena view <event>`
- `arena signup <event> side <n>` / `arena withdraw <event>`
- `arena surrender [<event>]` (allowed only for current live participants when event type permits surrender)
- `arena bet <event> <side|draw> <amount> from <cash|account>`
- `arena collect <event|all>`
- `arena spectate <arena>`


## 16) Prog Hooks (context & intent only)
- Arena/Event lifecycle: `OnEventCreated`, `OnRegistrationOpened`, `OnPreparing`, `OnStaged`, `OnLive`, `OnResolve`, `OnCleanup`
- Arena phase transition: `OnArenaEventPhase(arenaId:number, eventId:number, eventName:text, phaseName:text)`.
- Per-actor: `OnEliminate`, `OnKill`, `OnCritInjury`
- Ratings: `OnRatingAdjust` (returns Δ/override)
- Hooks receive a context map (event, arena, side, combatant, cause, etc.) using existing **ProgVariableTypes**.
- Shared arena-oriented FutureProg helpers now include `arenarating(character, combatantClass)`, `isanimal(character)`, and `emptycharacters()` for stock template authoring.

### Local exhibition challenges

`startarenaexhibition(challenger, eventTypeId, opponent, combatantClassId)` returns the new event ID on success and zero when the pairing cannot proceed. The challenger must be a player in an observation room and the opponent an NPC in the same venue's stables. Both must be free to participate, with no other active event entry. Have the caller select a suitable reserve and check any local fitness or access rules first.

Use an unscheduled, fee-free, bring-your-own event with two open sides of one entrant each. Both sides must accept the class and the second must accept NPCs. Provide a positive registration window and time limit, allow surrender and choose an elimination mode other than death. Ordinary sign-up and class checks apply to each entrant. A failure during registration aborts that new event. The helper reserves the registration, preparation and contest time plus a minute for cleanup when checking for conflicts with scheduled registrations.

Staging records the NPC's original room and layer before the first move. Withdrawal, cancellation and normal cleanup use that origin. Completing an already cleaned event leaves returned participants in place. Friendly bouts retain the ordinary injury and recovery rules.


## 17) Implementation Plan (tasks for Codex)
1. Define repository‑conformant abstractions for: Arena, Event Type, Event Instance, Combatant Class, Room Set, Scoring/Elimination strategies, Betting Book & Models, Performance Record.  
2. Wire them into the gameworld registry (`All`/`IUneditableAll` patterns) and loading/saving flow.  
3. Add persistence models & migrations; serialize strategy configs and tallies.  
4. Implement **ArenaModule** commands (list/view/status/signup/surrender/bet/spectate first; creation/edit next).  
5. Drive transitions from the selected clock. Keep open registrations across reboot and cancel interrupted fights.
6. Hook combat events to strategy engines; enforce elimination/score rules and mercy stoppage by incapacitation.  
7. Build arena‑scoped watcher effect honoring hearing/notice/privacy rules.  
8. Implement inventory flows (bundle/restore), outfit progs, signature gear reclaim.  
9. Implement betting (custody, settlement, payout blocking), withheld liabilities ledger, and period tax integration.  
10. Supply default **Elo rating prog**; document K/decay configuration.  
11. QA: multi‑room starts, reservations, missing NPC loaders, insolvent payouts, disconnects, mercy stoppage, draws across both betting models.


## 18) Remaining Risks & Notes
- **Reserved slot no‑show**: default to convert to normal slot and allow NPC auto‑fill (if enabled and loaders exist).  
- **Under‑capacity starts**: allow when manually started; otherwise enforce full or min‑per‑side (per‑type setting).  
- **Whisper leakage**: ensure mirrored stream runs *after* normal audibility/notice checks.  
- **Draw pricing**: Fixed‑odds requires explicit draw price; pari‑mutuel requires draw pool.  


---

## 19) User Stories

### Story A — PC: Register & Fight in Multi‑Room Arena
**As a** player  
**I want** to sign up for a team bout in a multi‑room arena, get safely stripped/outfitted if required, start in a different room from the other team, and have my gear restored after  
**So that** I can enjoy fair, high‑stakes PvP without risking persistent gear.  
**Acceptance**  
- Fails if I’m ineligible by class.  
- On BYO=false, my inventory is bundled, I’m outfitted via `OutfitProg`, and signature items are assigned.  
- I start in my team’s starting room; observers see the mirrored fight.  
- On elimination, I’m sent to the infirmary; at Cleanup my inventory is restored.  
- W/L/D recorded; rating updated by completed-event Elo settlement; I can collect winnings if any.

### Story B — Manager: Manual Launch with Reserved Slots & NPC Backfill
**As a** manager  
**I want** to clone a popular 3v3 event type at a different capacity, reserve one slot per side for headliners, and auto‑fill remaining slots with NPCs (where loader progs exist)  
**So that** I can run a marquee fight on schedule.  
**Acceptance**  
- `arena eventtype clone` produces a new type with adjusted capacities.  
- `arena start` accepts `reserve` arguments for specific characters/clans, with TTL.  
- Registration opens; non‑reserved slots fill normally; at close, NPC auto‑fill occurs where permitted and loaders exist; missing loaders prevent fill but do not block the event.  
- Event completes; fixed‑odds or pari‑mutuel payouts settle; blocked if insolvent.  
- Tax ledgers reflect withheld liabilities; period profit shows correctly.

## Operational invariants and remaining qualification

Persist lifecycle transitions and keep cancellation, cleanup and financial settlement idempotent. Unsafe events on boot must follow their recovery/refund path; a normal runtime lifecycle is not proof of crash recovery. Stakes are held in custody, and insolvency must preserve collectable liabilities rather than fabricate a successful payout. Appearance fees and bet winnings remain distinguishable liabilities.

Cleanup must leave combat before relocation, return tagged BYO equipment to its recorded owner and use a recoverable fallback when re-equipping fails. Dead participants and corpses follow their explicit cleanup policy; a class's full-recovery option must not silently apply to every participant. Phase callbacks execute with the lifecycle's safety checks and must not make a failed hook corrupt the event transition. Observer output remains subject to perception and privacy gates.

Ratings use persistent character identity, the configured Elo style/K-factor and per-side signup bounds. No interface sketch in a retired plan overrides the actual library contracts or builder help.

Source review confirms implemented services and dedicated tests; this documentation consolidation did not run a complete live arena campaign. A joined restart/refund/inventory/observation/finance campaign remains useful acceptance work. Tax integration, signature-item presentation and staging policy must be checked against current configuration when extending those areas, rather than treated as unresolved initial implementation tasks.

## Current finance and provisioning limits

Fixed-odds wagers use a fixed 5% house edge with odds clamped to 1.1–20.0 in [ArenaBettingService](../../MudSharpCore/Arenas/Betting/ArenaBettingService.cs). Configurable house-edge policy is an extension, not an existing builder setting.

[ArenaFinanceService](../../MudSharpCore/Arenas/Finance/ArenaFinanceService.cs) currently groups snapshots by UTC `yyyy-MM`, not an Economic Zone/MUD tax period. `WithholdTax` and `PostProfitLoss` provide finance groundwork; this review found no arena runtime caller establishing a periodic tax/P&L settlement path. The taxation section describes the intended accounting policy. Period authority, trigger ownership and real settlement still require design/qualification before claiming Economic Zone tax integration.

Combatant classes persist a stage-name profile and signature colour. Outfit progs and BYO ownership are implemented, but no class signature-item-set reference/provisioning path was found in the inspected class/event/model contracts. Signature-item language elsewhere in the design remains a target extension, not delivered automatic equipment provisioning. At registration close, configured NPC backfill is attempted and preparation proceeds even if a side is still short; configurable minimum staffing is likewise future work.

These source boundaries replace the old plan's open questions without claiming that a live campaign or full finance integration was executed during documentation maintenance.

## Influence facts

After a successful stake and saved bet, arena betting reports the persisted bet ID to an observing influence service. A rejected stake produces no fact. When an enclosing database transaction remains open, the service withholds publication because it cannot establish commitment here. Local gambling law remains independent.
