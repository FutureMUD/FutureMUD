# FutureMUD Projects System Overview

## Purpose
This document describes the current implementation of the projects system that lives under `MudSharp.Work.Projects` and the closely related runtime surfaces that consume it.

The intended audience is engine developers, maintainers, and agents working on the FutureMUD codebase. This is a current-state document, not an aspirational redesign. Where the implementation has TODOs, stubs, or quirks, they are called out explicitly.

## Document Map
- [Projects System Builder Workflows](../Builder%20Guides/Projects_System_Builder_Workflows.md) explains the in-game builder and admin command surface for authoring and operating projects.
- [Agriculture Runtime Model](../Agriculture/Agriculture_Runtime_Model.md) explains how farming operations use normal local projects plus `AgricultureProjectContext` and the `agriculture` completion action.

## Core Idea
Projects model a sustained commitment. Use a craft for a single maker’s foreground activity, especially where interruption, specific tools, or the properties of individual inputs determine the result. A short session (often under ten minutes) is a design guideline for a craft. Projects suit shared construction, paid shifts, training and delayed changes to the world. A craft can produce the fasteners a project consumes.

Project work continues for assigned characters across player logout on the running server’s scheduler. Server downtime does not accrue project ticks. Local projects require physical presence to take a role. Once assigned, a worker retains their slot and any queue claim while away. Normal ticks advance labour, continuity, eligible impacts and any funded wages. Workers can inspect and quit their current assignment remotely. New local assignments still require presence at the site.

Templates are revisioned, each active instance tracks its own work, and a character has only one selected labour role. This gives personal projects an opportunity cost. Someone assigned to a standing conditioning regimen can benefit during ordinary play, but moving to a paid assignment gives up the regimen’s active impacts. A role impact represents a condition of working; a permanent unlock belongs in a completion action or finish hook.

The system is composed from five layers:
- `IProject` is the revisioned template that builders approve and players browse from the catalogue
- `IActiveProject` is the live runtime instance created from a specific project revision
- `IProjectPhase` partitions the project into sequential stages
- `IProjectLabourRequirement` and `IProjectMaterialRequirement` define what a phase needs
- `IProjectAction` and `ILabourImpact` define side effects on completion and while working

## Public Contracts
### Template and active-project contracts
- `IProject` exposes catalogue visibility, initiation gating, start/cancel/finish hooks, player presentation, cancellation rules, and the ordered phase list.
- `IActiveProject` exposes the project definition, current phase, labour progress, material progress, active workers, payment reserve state, labour and material payment rates, join/leave/cancel operations, tick processing, and player-facing display.
- `IPersonalProject` is a marker for active projects owned by a single character.
- `ILocalProject` is a marker for active projects attached to a worksite where multiple people can enrol.

### Phase and requirement contracts
- `IProjectPhase` owns its phase number, description, labour requirements, material requirements, completion actions, duplication, deletion, and submit validation.
- `IProjectLabourRequirement` owns qualification logic, hourly progress, worker caps, mandatory status, hours remaining, builder commands, submit validation, and the attached labour impacts.
- `IProjectMaterialRequirement` owns item matching, supply logic, preview logic, quantity description, inventory-plan generation, builder commands, and submit validation.
- `IProjectAction` owns phase-completion side effects plus builder commands, duplication, and submit validation.
- `ILabourImpact` owns builder editing, duplication, apply gating via minimum hours, minimum-hours scope, and presentation for the `projects` command.
- `IProjectLabourQueueEntry` owns a durable scheduler entry: join-versus-start kind, stable template id, optional linked active project, labour preference, completion mode, duration/phase state, physical-instance claimant, queue order, timestamp, and readiness state.

### Project FutureProg surface
Active projects register `ProgVariableTypes.Project` and currently expose these dot references:
- `id`
- `name`
- `location`
- `owner`
- `workers`

These are implemented by `ActiveProject.RegisterFutureProgCompiler()` and returned from `ActiveProject.GetProperty`.

## Implemented Types
`ProjectFactory` is the central registry for all currently shipped project-family types.

### Project types
| Builder keyword | Runtime type | Purpose |
| --- | --- | --- |
| `personal` | `PersonalProject` / `ActivePersonalProject` | Private long-running work owned by one character |
| `local` | `LocalProject` / `ActiveLocalProject` | Cell-bound group work visible in the local area |

### Labour requirement types
| Builder keyword | Runtime type | Purpose |
| --- | --- | --- |
| `simple` | `SimpleProjectLabour` | Ordinary progress-producing labour |
| `endless` | `EndlessProjectLabour` | Labour that never completes and contributes no direct phase progress |
| `supervision` | `SupervisionProjectLabour` | Labour that contributes no direct progress, multiplies other workers' output, can optionally scale that multiplier by the supervisor's trait check target, and is always treated as non-mandatory |

### Material requirement types
| Builder keyword | Runtime type | Purpose |
| --- | --- | --- |
| `simple` | `SimpleProjectMaterial` | Counted items matched by tag and minimum quality |
| `commodity` | `CommodityProjectMaterial` | Weighted commodity inputs matched by material, optional tag, and quality |
| `commoditytag` | `CommodityTagProjectMaterial` | Weighted commodity inputs matched by material tag, optional pile tag, characteristics, and quality |

### Completion action types
| Builder keyword | Runtime type | Purpose |
| --- | --- | --- |
| `prog` | `ProgAction` | Executes a FutureProg when the phase completes |
| `skilluse` | `SkillUseAction` | Grants one or more free skill checks to the project owner when the phase completes |
| `agriculture` | `AgricultureOperationAction` | Applies a field operation from `AgricultureProjectContext` when a local agriculture project completes |
| `commodityoutput` | `CommodityOutputProjectAction` | Creates a commodity pile in the active project location or owner fallback location when the phase completes |
| `resourcediscovery` | `ResourceDiscoveryProjectAction` | Creates one configured visible resource marker in the active project location, gated by an optional location tag and duplicate-prevention tag |

For mining and quarrying, a `resourcediscovery` action checks the required room tag and searches the work site for an existing marker by tag or exact prototype revision. To award an ore sample, place a `commodityoutput` action later in the same phase and set its `discovery <prototype>` to the marker prototype. The sample is created only if discovery placed a new matching marker during this phase completion. A barren site or a repeat survey yields no sample. Use `discovery none` for an independent output such as quarried stone. The same ordering applies to personal and local projects. Neither action tracks a remaining ore reserve.

The stock iron, tin, copper and lead prospect samples have this dependency. When loading older definitions, the engine recognises each by its original project name, sample action name and marker prototype. A renamed custom prospect can opt in with `discovery <prototype>`. [Primary production review](../Agriculture/Primary_Production_Runtime_Review.md)

### Labour impact types
| Builder keyword | Runtime type | Purpose |
| --- | --- | --- |
| `trait` | `TraitImpact` | Adds or subtracts trait bonus values, optionally gated to a specific bonus context |
| `healing` | `HealingImpact` | Modifies healing checks, healing rate, and infection chance |
| `job` | `JobEffortImpact` | Converts project work into ongoing-job performance effort each project tick |
| `cap` | `TraitCapImpact` | Modifies trait caps while the impact applies |
| `marketscouting` | `MarketScoutingImpact` | Credits one qualifying tick to the bound scout on the configured personal project |

A positive cap impact on an ordinary skill lets a worker train beyond the definition's normal cap while committing a project slot to mastery. Reads and improvement writes use the applicable ceiling. Losing the impact limits the usable value without erasing the trained value, which persists across saves. For a base cap of 70 and a +10 impact, a worker trained to 78 uses 70 after leaving, gains nothing while over the ceiling, and resumes at 78 when the impact applies again. Independent magical improvement limits still apply.

## Runtime Model
### Revisioned definitions versus live instances
Project templates are revisioned content:
- `Project` derives from `EditableItem`
- projects are created, edited, submitted, and reviewed through `EditableRevisableItemHelper.ProjectHelper`
- active projects store both `ProjectId` and `ProjectRevisionNumber`, so a live instance is pinned to the exact revision it was started from

Live project state is separate:
- `ActiveProject` and its subclasses track the current phase, active workers, and accumulated progress
- live progress is not written back to the project definition
- cancelling or finishing an active project destroys only the runtime instance

### Phases as the unit of progression
Each `IProject` contains an ordered phase list.

Each phase may contain:
- labour requirements
- material requirements
- completion actions

Phase completion moves the active project to the next phase or finishes the project if no further phase exists.

### Labour, materials, actions, and impacts
Labour requirements answer:
- who is qualified
- how fast they progress
- how many workers can contribute at once
- what temporary or ongoing impacts apply while working

Material requirements answer:
- what items count
- how much must be supplied
- how the `project supply` and `project preview` commands locate items automatically

Actions run when the current phase completes.

Impacts apply while a character is working on a labour role and are consumed elsewhere in the codebase through marker interfaces such as:
- `ILabourImpactTraits`
- `ILabourImpactTraitCaps`
- `ILabourImpactHealing`
- `ILabourImpactActionAtTick`

## Lifecycle
### Loading and factory registration
Project data is loaded by `IFuturemudLoader.LoadProjects()` in `FuturemudLoaders`.

The loader:
- loads revisioned project definitions, their phases, and nested actions, labour requirements, impacts, and materials
- reconstructs concrete template types through `ProjectFactory.LoadProject`
- loads active runtime instances through `ProjectFactory.LoadActiveProject`

Factory registration currently lives entirely in `ProjectFactory`, which is the authoritative list of valid builder keywords.

### Catalogue visibility and initiation gating
`Project` stores these gating hooks in its definition XML:
- `AppearInProjectListProg`
- `CanInitiateProg`
- `WhyCannotInitiateProg`
- optional `CanCancelProg`
- optional `WhyCannotCancelProg`
- optional `OnStartProg`
- optional `OnFinishProg`
- optional `OnCancelProg`

Catalogue visibility currently requires:
- the project revision status is `Current`
- `AppearInProjectListProg(character)` returns true

Initiation currently requires:
- the project revision status is `Current`
- `CanInitiateProg(character)` returns true
- the character does not already have another personal project from the same definition id

### Active instance creation
Starting a project creates a concrete active instance:
- `PersonalProject.InitiateProject` creates `ActivePersonalProject`, adds it to the gameworld, and adds it to the character's personal projects
- `LocalProject.InitiateProject` creates `ActiveLocalProject`, adds it to the gameworld, and registers it on the current cell

`OnStartProg(project)` is executed from the active-project constructor.

Starting a project does not automatically join any labour role. It is normal for an active project to exist with no currently active workers.

### Labour joining, switching, and qualification
`project join` works against the current phase only.

Join rules are enforced by:
- `CharacterIsQualified`
- `MaximumSimultaneousWorkers`
- current phase membership
- the player-facing NPC displacement concession, which lets qualified player characters take over a full labour role when at least one current worker in that role is an NPC

Taking labour on a different project calls `Leave` on the old project. A direct role change on the same active project replaces the roster entry and updates `CurrentProject` in one assignment. The character retains project continuity and restarts labour continuity.

This means the system models:
- many active projects existing at once
- exactly one currently selected labour role per character

### Queueing and launching project labour
`project queue` is a persistent character-identity scheduler. It can join a live project or launch a new instance from a stable project definition id.

The player command forms are:
- `project queue join <active-project> [<labour>] [once|for <hours>|until phase|until completion]`
- `project queue start <template> [<labour>] [once|for <hours>|until phase|until completion]`
- `project queue <active-project> [<labour>]`, retained as the compatibility alias for a one-shot join
- `project queue mode`, `labour`, `move`, `remove`, `clear`, and `loop` for management

Start entries require catalogue visibility when they are added, but initiation is deliberately deferred. On activation the scheduler resolves the current approved revision and rechecks catalogue visibility, `CanInitiateProject`, personal-project duplication, labour qualification, location, capacity, and funding. An unavailable template or a temporarily ineligible character therefore blocks that entry without dropping it, while later ready entries can still run in the same activation pass.

Each entry records one completion mode:
- `once` leaves the entry immediately after a successful join and preserves historical FIFO behaviour
- `for <hours>` counts only successfully funded project-labour time; the tick reaching the limit contributes normally, then the worker leaves and the queue advances
- `until phase` records the claimed phase and advances when that phase changes, completes, or is cancelled
- `until completion` remains attached across phase changes and advances only when the active project completes or is cancelled

Looping requires every entry to use a repeatable mode. Completed looping entries reset their per-cycle duration/phase state and move to the tail. A looping start entry clears its old active-project link and launches a fresh instance on its next turn. Join entries retain their live-project link until that project disappears, at which point they become stale.

Labour names are preferences rather than permanent phase ids. `automatic` is used when no preference is set and activates only when exactly one qualified, joinable role exists. A missing preference falls back only to that same unambiguous case after a phase changes.

Labour preferences are limited to 100 characters to match `ProjectLabourQueues.LabourPreference`. Queue commands reject longer preferences before mutation, and queue-entry construction and updates enforce the same invariant without truncation.

Queue activation is re-evaluated when it matters, including:
- after `project quit`
- after labour completion clears the worker's active role
- after a project finishes or is cancelled
- after a local-project slot opens
- on login
- when an idle character enters a cell

A queued player assignment is considered ready when the labour has a genuinely free slot or when the slot is full only because an NPC worker can be displaced. NPC queue entries still require a genuinely free slot. The queue is identity-owned but its claim is persisted against one `CharacterInstance`, so two simultaneous bodies cannot claim the same scheduler entry.

### Material supply
Material supply is driven by `IProjectMaterialRequirement.GetPlanForCharacter`.

The current flow is:
1. The material requirement creates an inventory plan.
2. `project preview` or `project supply` scouts the first feasible target with original reference `target`.
3. The requirement decides how much of that item counts. A short stack supplies only the units actually delivered.
4. A paid delivery checks the reserve and exact coin denominations before settling. The consumed item or remaining quantity, reserve debit, ledger entry, material progress and coin payout commit together. The payout has a saved location at the supplier's position before ordinary pickup runs.
5. The project publishes the new progress and checks for phase completion. If the server stops after committing the delivery, a later project tick can check the saved completed requirements.

Supply is always against the current phase only. A refused paid delivery leaves the material and reserve available for retry. Some items have effects, hooks or dependent components that require their own removal workflow. If their custody cannot be settled as part of the delivery, use an ordinary delivery item for that requirement. Clearing the material rate makes the requirement volunteer-supplied again.

### Scheduled ticking and labour progress

[Market scouting](../Builder%20Guides/Market_Knowledge_Builder_Guide.md#scout-and-maintain-a-survey) uses the ordinary labour tick with a mandatory endless role. The market command binds the active project, physical worker and market. Queueing a template alone supplies no binding. Each qualifying tick counts once, independent of labour bonuses. Offline workers use their saved location. A missed tick retains the partial count and resets the working difficulty to the aged survey on return. Leaving the job discards the assignment.
Active projects advance in the main scheduler loop.

The current tick path is:
1. `FuturemudLoaders` schedules `"Main ActiveProjects Tick"` every `ProjectTickMinutes`.
2. The dispatcher snapshots active projects and their phases. It visits up to 32 entries or 20 ms of work per slice on the world thread, yielding between projects. A removed, replaced or phase-changed project is skipped. New projects wait for the next sweep. A tick that arrives during a sweep requests one follow-up sweep. Additional overlaps coalesce. A single project, its workers and synchronous database calls can take longer than one slice.
3. Ordinary labour entries contribute progress using `HourlyProgress(actor) * ProjectProgressMultiplier`.
4. Supervision-style multipliers are folded in through `ProgressMultiplierForOtherLabourPerPercentageComplete`.
5. Applicable `Project Labour Contribution` merits multiply that progress with a numeric `number(character, project)` FutureProg. Results stack multiplicatively; negative results clamp to zero and invalid results use `1.0` with an administrator diagnostic.
6. If that labour requirement has an hourly payment, the project reserves the tick's fraction of hourly pay as a project payable before recording skill use or progress.
7. Each worker gains the hours worked in both `CurrentProjectHours` and `CurrentProjectProjectHours`. For ordinary tasks the increment is `ProjectProgressMultiplier`.
8. `ILabourImpactActionAtTick` impacts execute when `Applies` accepts the updated hours for their configured scope, including the tick on which the worker reaches the minimum.

Contribution merits affect project progress and progress estimates only. They do not alter pay, elapsed queue time, continuity hours, labour impacts, or skill-check frequency.

Projects registered as [influence service shifts or lessons](../Features/Influence_Scales_System.md) use observed hours for both time worked and progress. The world samples eligible workers each second and submits accumulated work every 30 seconds or when the last requirement is met. A normal project tick can also consume these hours. Each sample counts once. Productivity multipliers do not shorten this work. Only a lesson explicitly configured for offline study can progress in stasis. An unattended relief shift releases its worker after the configured absence interval.

The default static settings currently include:
- `ProjectTickMinutes = 15`
- `ProjectProgressMultiplier = 0.25`

The standard labour check driving progress is `CheckType.ProjectLabourCheck`.

### Phase transition and finish behavior
When a phase is considered complete:
- each `IProjectAction` in `CurrentPhase.CompletionActions` is executed in ascending `SortOrder` and then id order
- the active project either advances to the next phase or finishes entirely
- labour and material progress dictionaries are cleared for the new phase
- only mandatory labour and material requirements gate phase completion

The two active-project families behave differently:
- personal projects may automatically rejoin the owner to the first qualified labour in the new phase if they were already working when the phase flipped
- local projects clear all active labour on phase transition and require workers to join again manually

When the last phase completes:
- `OnFinishProg(project)` executes
- the runtime active project is destroyed
- the project is removed from the character or cell container

A job's personal assignment is created once at hire. Its finish prog runs while the job can still be identified. Removing the finished project clears the job's project link and leaves employment intact. For checkpointed completion the link and project are cleared in the same transaction. A later resignation only cancels a remaining linked assignment. For [repeatable optional shifts](../Builder%20Guides/Projects_System_Builder_Workflows.md#pay-for-each-completed-shift), start a fresh instance of a separate finite template each time.

### Interrupted phase completion

A final refund must settle before phase effects begin. A pending refund still uses the automatic payment retry path. Once a phase has actions, a final hook or a registered influence outcome, the engine saves completed progress and records the next step before invoking it. The ordered plan includes each action ID and type, the configured prog IDs and the final hook when applicable. An influence shift or personal lesson keeps its worker assigned through verification. The active project ID identifies the receipt so resuming a confirmed step cannot grant the benefit twice. A confirmed discovery marker survives interruption so a later sample remains conditional on a successful discovery. Confirming a step flushes queued effects first. Acknowledging an uncertain discovery leaves its marker unconfirmed.

Phase action progs and the finish hook share the [cooperative world callback rules](../Core/World_Callback_Execution.md#supported-cooperative-futureprog-limit). A failed invocation, exception, failed checkpoint write or restart during completion pauses the project. While paused, ticks do no work, workers can leave, and the project refuses new labour, supplies, funding, withdrawals, rate changes and cancellation. Staff can inspect and reconcile the project using [project recovery](../Builder%20Guides/Projects_System_Builder_Workflows.md#recover-an-interrupted-project). The engine checks the current phase, mandatory requirements and ordered plan again. A stale or unreadable record requires investigation.

A successful phase change clears the checkpoint with the saved phase ID. After the last confirmed effect, a refused database deletion keeps the project available for retry. No action is replayed by that retry. Phase effects can commit independently, including writes inside a prog. A checkpoint cannot establish whether a partly executed step made every intended change. Start and cancellation progs, contribution merits and ordinary labour impacts retain their own execution rules.

### Cancellation
Cancellation rules are delegated to the template definition:
- the project must still be active when the cancellation is confirmed
- hard engine invariants run first
- administrators bypass builder-authored cancel rules, but not hard invariants
- optional `CanCancelProg(character, project)` and `WhyCannotCancelProg(character, project)` can author content-driven policy
- if no cancel progs are set, both personal and local projects fall back to owner-only cancellation

When cancellation succeeds:
- `OnCancelProg(project)` executes
- the runtime active project is destroyed

The current hard invariant is:
- a personal project cannot be cancelled while any unfinished active job still references that exact active project instance

Ending a project returns its unspent reserve to the owner as a claimable project payable. The reserve debit, ledger entry and refund payable commit together. A refund failure leaves the project available so the player can issue `project cancel` again. If the final requirements are complete, the project retries its refund on a later project tick before running its final actions and finish prog.

### Project payment reserves

Successful cash and bank collection of labour payables records one `ProjectPayment` economic activity per payable. Owner refunds are excluded from employment income. The event retains the payable's original owner, worker, currency and reference even after its project has ended. Zone attribution uses the still-loaded project's location when available; completed projects without a location are included in global analytics only, since payables do not persist a historic economic zone.
Active projects can hold a virtual cash reserve in a specific currency. The reserve uses the shared economy virtual-cash ledger path, while characters still fund and withdraw it through ordinary physical currency items at the command edge.

Project owners and administrators can:
- fund the reserve with `project fund`
- withdraw unspent reserve cash with `project withdraw`
- set the payment currency while the reserve is empty
- set or clear per-hour labour rates by current-phase labour requirement
- set or clear per-unit material rates by current-phase material requirement

Labour payments are measured in hours, so the normal 15-minute project tick pays one quarter of the configured hourly rate when the project uses the default `ProjectProgressMultiplier = 0.25`. Each labour payment commits its reserve debit, ledger entry and claimable payable together before awarding progress. A failed payment stops that paid shift without reducing the reserve or adding labour progress. Once payment is available again, the worker can rejoin. Material payments are paid immediately when `project supply` successfully contributes counted material.

Labour payment increases apply immediately. A decrease or removal also applies immediately when nobody is currently assigned to that labour, but if active workers are present the command creates an `Accept` proposal. Accepting recomputes the current workers, removes them from that labour through the normal project leave path, and then applies the lower rate.

Paid contributions are pay-before-progress:
- if a paid labour tick cannot be funded, that worker is removed from the active project before skill tracking, progress, hours, or labour-impact actions are applied
- if a paid material contribution cannot be funded, `project supply` rejects the attempt before consuming the item
- clearing a labour or material rate makes that requirement unpaid/volunteer again

Outstanding labour payables can be claimed as cash or deposited into a character-owned active bank account. Payables persist separately from the active project so workers can still claim earned labour after the project finishes or is cancelled.

## Persistence and Revisioning
### Builder content
Project definitions persist across these EF models:
- `Project`
- `ProjectPhase`
- `ProjectLabourRequirement`
- `ProjectLabourImpact`
- `ProjectMaterialRequirement`
- `ProjectAction`

Common properties such as names, descriptions, sort order, mandatory flags, and counts live in table columns.

Subtype-specific configuration is XML-backed in `Definition` fields:
- project-level FutureProg ids and tagline live in `Project.Definition`
- labour subtype configuration lives in `ProjectLabourRequirement.Definition`
- material subtype configuration lives in `ProjectMaterialRequirement.Definition`
- action subtype configuration lives in `ProjectAction.Definition`
- impact subtype configuration lives in `ProjectLabourImpact.Definition`

### Active runtime state
Active runtime instances persist separately in:
- `ActiveProject`
- `ActiveProjectLabour`
- `ActiveProjectMaterial`
- `ProjectPayable`

The active project row stores the selected payment currency and an optional `CompletionCheckpoint` JSON record. The record contains the phase ID, ordered plan, first unconfirmed step, pending flag, confirmed discovery markers, UTC timestamp and optional failure detail. Existing rows start with a null record. Labour and material progress rows also store the optional payment rate for their requirement. `ProjectPayable` stores earned but unclaimed labour pay, owner refund payables, the project name and revision at the time the payable was created, the earning character, currency, optional labour requirement, and claim metadata. It deliberately does not require a live active-project foreign key, so payables survive project completion and cancellation.

Character-side links are stored through:
- `Character.CurrentProjectId`
- `Character.CurrentProjectLabourId`
- `Character.CurrentProjectHours`
- `Character.CurrentProjectProjectHours`
- `ProjectLabourQueue`
- the character's `ActiveProjects` collection for owned personal projects

Local projects persist their owning cell id.
Personal projects persist their owning character id.

## Integration Points
### Command surface
The player and admin interaction layer is the `project` command in `CraftModule`, plus the summary `projects` command.

These commands cover:
- catalogue browsing
- initiation
- joining and leaving labour
- queueing next labour
- cancellation
- material preview and supply
- funding, withdrawing, payment-rate setup, and claiming project payments
- admin list/show/edit/set/review flows

### Character work state
`CharacterWork` persists and restores:
- `PersonalProjects`
- `CurrentProject`
- `CurrentProjectHours`
- `CurrentProjectProjectHours`
- `ProjectLabourQueue`

Multiple subsystems consume `CurrentProject` directly, so project work is not isolated inside the work namespace.

### Cell-local project registration
`Cell` maintains `LocalProjects`.

This is how:
- local projects are shown in `projects`
- `project details`, `project join`, `project supply`, and similar commands find local active instances
- local project lifecycle messages are scoped to a physical location

### Employment integration
Ongoing jobs can point at a personal project definition when `AppearInJobsList` is enabled.

Current job integration points are:
- `OngoingJobListing` exposes builder commands to choose a personal project definition for the job
- applying for such a job creates an `ActivePersonalProject`
- `JobEffortImpact` adds effort into `ActiveJob.CurrentPerformance`
- ending the employment attempts to cancel the linked active personal project

Active project names also replace `@job` with the linked active job's name through `ActiveProject.Name`.

### NPC project-worker AI
`ProjectWorkerAI` lets NPCs seek paid active projects without going through the unified employment host model.

The AI evaluates visible live local projects by current-phase labour requirements. It requires:
- a configured minimum hourly payment in its selected currency
- a funded project reserve with enough cash for at least one tick of work
- a reachable project location within its pathing range
- a labour requirement the NPC qualifies for and that still has a free worker slot

When several projects qualify, it chooses the highest global-base-currency equivalent hourly rate, paths to the project location, joins the selected labour, and claims outstanding project payables on its hourly tick. NPC project workers do not displace other NPCs or players; displacement is a player-facing join concession. The AI can optionally deposit claimed project payments into an owned bank account, and can open a configured account type if no suitable account exists.

### Trait, trait-cap, healing, and infection consumers
Project labour impacts currently feed into:
- `BodyTraits` for `ILabourImpactTraits`
- `BodyTraits` for `ILabourImpactTraitCaps`
- `BodyBiology` for healing rate and healing bonus modifiers
- `SimpleOrganicWound` for infection chance

Each impact now chooses whether its minimum-hours gate is measured against:
- labour continuity through `CurrentProjectHours`
- project continuity through `CurrentProjectProjectHours`

Healing-impact minimum-hours gating is now applied consistently to infection chance in the same way it is already applied to healing-rate and healing-check modifiers.

The free skill-check action uses `CheckType.ProjectSkillUseAction`.

The commodity-output action uses `CommodityGameItemComponentProto.CreateNewCommodity(...)` so it works with the system commodity prototype instead of manually loading an item prototype. It persists a solid material, positive mass, optional pile tag, optional indirect quantity display, optional local echo, and fixed commodity characteristics.

## Extending the System
Start in `FutureMUDLibrary` if the new feature needs a new public contract. Concrete implementations belong in `MudSharpCore`.

### Adding a new project type
1. Add or extend the public interface if the type needs new public surface.
2. Implement the template subclass of `Project`.
3. Implement the active runtime subclass of `ActiveProject`.
4. Implement load, create, `SaveDefinition`, `Show`, `ShowToPlayer`, `InitiateProject`, the cancellation fallback or invariant hooks, and `LoadActiveProject`.
5. Register the new builder keyword in `ProjectFactory.CreateProject`, `LoadProject`, and `ValidProjectTypes`.
6. Wire any extra runtime containers similar to personal-project character registration or local-project cell registration.

### Adding a new labour type
1. Prefer inheriting from `ProjectLabourBase`.
2. Implement subtype persistence, duplication, `Show`, `ShowToPlayer`, `HoursRemaining`, and any subtype-specific builder commands.
3. Make sure `CanSubmit` validates all required subtype data.
4. Register create/load keywords in `ProjectFactory`.
5. If the labour changes how other labour behaves, implement `ProgressMultiplierForOtherLabourPerPercentageComplete` or other overrides deliberately.

### Adding a new material type
1. Prefer inheriting from `MaterialRequirementBase`.
2. Implement item matching, supply, preview, quantity description, inventory-plan location, duplication, builder commands, and submit validation.
3. Persist subtype data in `SaveDefinition`.
4. Register create/load keywords in `ProjectFactory`.

### Adding a new action type
1. Prefer inheriting from `BaseAction`.
2. Implement subtype persistence, builder commands, submit validation, and `CompleteAction`.
3. Register create/load keywords in `ProjectFactory`.
4. If action ordering matters, preserve the current ascending `SortOrder` behavior or deliberately document any change.

### Adding a new impact type
1. Prefer inheriting from `BaseImpact`.
2. Implement subtype persistence, builder commands, submit validation, and display methods.
3. Register create/load keywords in `ProjectFactory`.
4. If the impact should affect other systems, add or reuse a marker interface and wire the consuming subsystem to query that interface.
5. If the impact should act each tick, implement `ILabourImpactActionAtTick`.

### Cross-cutting expectations
For every new family member, the expected minimum implementation work is:
- load
- save
- duplicate
- builder editing help and subcommands
- player and builder presentation
- submit validation
- factory registration
- any required integration consumers

## Known Quirks And Edge Cases
- A queue entry configured for `until phase` completes at the boundary. An `until completion` entry stays linked to the active project and rechecks role availability in the new phase.
- Passive trait, cap and healing impacts and per-tick job effort all honour the minimum hours for the configured scope.
- For backwards compatibility, characters loaded from worlds that predate `CurrentProjectProjectHours` bootstrap that value from `CurrentProjectHours` if they are already assigned to a current project.
- Older supervision labour definitions that predate multiplier persistence may have no saved multiplier value. Those now load with a safe default of `100%` rather than preserving the prior broken zero-multiplier behavior. Older definitions also default to non-scaled supervision until a builder enables the `scaled` option.
- `JobEffortImpact` is created from the builder keyword `job`, but its concrete type stores and loads using the runtime type string `JobEffort`. Treat the builder keyword list in `ProjectFactory` as the source of truth for authoring.
- Starting a project does not auto-join labour. A project may be active, visible in `projects`, and still have nobody currently working on any labour requirement.


## Influence work checks

Local projects check their own room at initiation and before labour, material delivery, payment and completion. A configured claim is acquired after the active project has a durable ID. Cancellation releases the matching claim after refund settlement and before cancellation callbacks or worker release.

Service and settlement projects record an `influence outcome` as the last step of the ordinary completion checkpoint, even with no authored actions. Save progress and assignments before attempting it. The influence service can check its receipt by active project ID on a retry. A confirmed step can then resume deletion without paying or crediting anyone again. Use project recovery to inspect interruptions. A builder must finish or cancel affected projects before adding, removing or changing their service or settlement outcome.

A completed [settlement project](../Features/Influence_Scales_System.md#work-and-land) leaves its claim ready for one measured offering on the site. A public service project instead credits eligible contributors on unpaid final tasks. Each completion can address one of the contributor's qualifying obligations at the time of completion. Project ownership alone grants no credit.
