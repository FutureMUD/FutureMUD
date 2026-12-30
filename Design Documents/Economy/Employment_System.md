# Employment System

**Master design and supported runtime boundary, reconciled 17 November 2026.** The host/contract/opening/task/goal framework described here exists. Earlier first-slice wording and the dated delivery ledger below record design evolution; they must not be read as proof that every proposed extension or durability requirement shipped. Use [economy workflows](Economy_System_Workflows_and_Integration.md) for the command surface and the [roadmap](Employment_Roadmap.md) for unfinished work.

### Recurring watches

Use [facility security](Facility_Security.md) for door, floor, patrol, response, table and keeper duties. The `StandWatch` step occupies a worker until relief or the end of a shift. The board persists the instruction and assignment. Coverage depends on the worker actually being present. PC employees use their Job and report for duty directly. Both paths use the same post, incident and withdrawal rules.

### Historical calendars

`EmploymentClockOffsetDays` defaults to zero. [EmploymentClock](../../MudSharpCore/Economy/Employment/EmploymentClock.cs) encodes a signed game instant in a date column by adding this many 86,400-second days and subtracts them on conversion back. Use it for games dated before the calendar epoch, where clamping to the earliest stored date would otherwise freeze pay periods. Keep the encoded dates positive and earlier than 1900, which separates game time from legacy real timestamps. A clan can use its own calendar or the economic zone of its premises, including its lease.

Choose the offset before creating contracts. Back up and audit existing contracts, payables, task dates and goals before changing it on a running world. Rebase encoded deadlines together. Values clamped at the minimum date cannot recover their original dates. Absolute game instants in manager goals retain their meaning. This option does not change the world clock, rent dates or PC Job intervals.

### Supported restart contract

Active-task provenance, plan-bound approvals, automation approvers, priority and lifecycle timestamps now persist. Missing legacy authority is not inferred; unsupported or malformed evidence stays quarantined. Use the [restart and recovery guide](Employment_Restart_and_Recovery.md) for exact commands, explicit-retry requirements, provider/live evidence and remaining physical-custody limits. The 16 November runtime-only boundary is superseded by merged PR #871.

> **Current persistence and recovery contract (source and scoped verification dated 17 November 2026):** active-task provenance/grants persist in a versioned task/host/correlation/ordered-plan-bound document; manager-goal approver, expression, risk limits and budgets, plus scheduled-rule approver, also persist. Missing legacy task approval and pre-migration automation issuers are never inferred. Re-author legacy rules/goals under an authorised manager for future financial tasks, or explicitly approve an already spawned legacy task. Invalid documents or plan/step mappings are quarantined with evidence retained. Issuer authority, grant scope, expiry and revocation are checked live. Audited show/revoke/replace/reconcile commands require exact task/grant/revision and plan authority. Interrupted financial steps remain held until evidence-based reconciliation; that command does not execute payments or retry work. Executed purchase/physical-float steps missing durable `SelectedResources`/`LoadedAssets` custody evidence cannot be cleared by native inventory/cash repair; current commands cannot attach that evidence or waive the guard. Remaining reconciled work requires an explicit authorised retry or requeue, persisted across restarts; assignment cannot bypass it. See [Employment task restart and recovery](Employment_Restart_and_Recovery.md) for live Telnet crash/restart verification and remaining recovery limits.

## 1. Purpose

The economy system has several institutional concepts that share the host-level employment framework: a business or institution has proprietors, managers, employees, money, inventory, duties, operating policies, and recurring work. Shops, auction houses, arenas, banks, stables, hotel businesses, and clans each expose some subset of these behaviours, and expose a common employment and task-dispatch model within their supported host/action matrix.

This design describes the unified employment layer, manager-goal layer and composable task-dispatch layer, with unfinished extensions separated in the roadmap.

The employment layer answers: who can hire, who is employed, under what terms, with what authority, and how they are paid.

The manager-goal layer answers: what standing business objectives have been delegated to managers, what authority they require, and when manager AIs should create or adjust operational work.

The task-dispatch layer answers: what conditions create work, what action steps make up that work, who can perform each step, how money/items/vehicles/accounts are authorised, and how the resulting activity is recorded.

The immediate intent is to create a foundation that can support store deliveries, stock purchasing, cash handling, crafting triggers, employee and manager delegation, board communication, and future organisation-specific work without duplicating the same mechanics in each business system.

## 2. Boundary with the existing PC-facing job system

The existing PC-facing job system is out of scope for this change.

Current code has PC-facing job concepts such as `IJobListing`, `IActiveJob`, job-finding cells, payroll/coffer arrangements, and the `job` command surface. Those systems are intended for player-character job discovery, active PC jobs, and related payroll workflows. They should be treated as similar but unrelated systems whose semantics do not define the new host-level employment model.

This design should not require `IJobListing`, `IActiveJob`, job-finding cells, payroll/coffer code, or the `job` commands to be replaced, renamed, refactored, or made to implement the new employment-host model.

A future project may bridge the systems so that a PC-facing job can grant employee, manager, proprietor, or other employment status in an `IEmploymentHost`. That bridge is deliberately not part of this implementation slice. Until such a bridge exists, the new employment system should define its own contracts, roles, employment openings, authority model, payment terms, applications, and task eligibility without depending on current PC job semantics.

Terminology note: this document uses **employment opening** for the new host-level labour-market posting. The design should avoid legacy job-posting names for new concepts unless a later bridge explicitly needs them.

## 3. Scope

### In scope for the first production slice

- A common employment-host interface named `IEmploymentHost`.
- Host shells first: shops, auction houses, arenas, banks, stables, hotels, and clans expose `IEmploymentHost` with contracts, authority, employment openings, a real host board reference, task board, manager-goal board, and operational register support before real dispatcher execution is required.
- Common domain objects for employment contracts, roles, manager authority, employment openings, applications, payment terms, working hours, and employment duration.
- A simple employment status model with no probation concept.
- Manager delegation: authorised managers can manage employees within their granted authority, including hiring, firing, creating employment openings, and eventually assigning or creating tasks.
- NPC-facing employment openings, with requirements expressed in skills, knowledges, and AI capability types.
- An NPC employment-seeking AI behaviour that can find suitable employment openings, compare offers, apply, and refuse offers below its reservation wage.
- Employee payment handling: cash payment, payment to an employee bank account, specified employer or employee account arrangements, and future support for employee payment items or floats.
- A host-level reference to a real persisted `IBoard` that employees can view and post to without requiring a separate in-world board item link. This is an employee communication surface, not the transport for tasks or goals.
- A composable task-dispatch model based on scheduled rules, condition types, action plans, and active task instances.
- Initial condition and action-step definitions for stock thresholds, time triggers, manual orders, purchasing, delivery/logistics, command execution, bank deposit/withdrawal, store-account payment, board posting, and craft triggering.
- Manager goals that allow manager AIs to create active tasks or scheduled rules in pursuit of business objectives such as maintaining stock, paying accounts, paying taxes, or adjusting prices.
- Integration with existing financial ledgers/transaction records plus a new operational employment/task/register layer for employment, wages, manager actions, task orders, purchasing, cash movements, store-account payments, board-post actions, and task outcomes.
- Separate persisted `IHotel`/`Hotel` entities as economy hosts, with properties remaining the ownership, location, and access-control anchor for hotel rooms.
- Command compatibility where practical, using adapters/shims during adoption if direct replacement would create avoidable regressions.

### Explicitly out of scope

- Changes to existing `IJobListing`, `IActiveJob`, job-finding cell, payroll/coffer, or `job` command behaviour.
- Migration of legacy employment data.
- Preservation of obsolete legacy employee, manager, proprietor, wage, or employment records.
- Migration of current property-hosted hotel XML into separate hotel entities unless it is deliberately included in the first hotel persistence milestone.
- Perfect optimisation of employee routing, vehicle loading, vehicle assignment, delivery batching, or market arbitrage.
- Full autonomous hiring strategy for every business type.
- Sophisticated labour economics, worker unions, employment law, morale systems, or probationary employment beyond a basic reservation wage and market-rate linkage.
- Unbounded task scripting. Arbitrary command execution must be permissioned, auditable, and constrained.

### Opening qualifications

Host openings can require named skills with minimum values, knowledge, AI capabilities, tags and specific crafts. Player-facing opening commands provide visibility-filtered discovery and a preview. Skill and knowledge names are matched case-insensitively. Craft requirements retain the craft identity across revisions and require a craft-capable employment worker with current recipe visibility and permission to use it. Qualification checks do not reserve resources or require tools, materials or free hands. The manager must still accept the application, and acceptance rechecks current skills, knowledge and craft eligibility. Existing openings and scheduled definitions without craft requirements continue to load. Task-based opening definitions support `requires craft "name"` alongside the existing requirement kinds.

## 4. Legacy data stance

Legacy employment data does not need to be migrated into the new contract model. Existing MUDs using the engine are not relying on the current employment-like mechanics in a way that should constrain this redesign. It is acceptable for legacy employment records to be discarded, ignored, or made obsolete by the new system.

The implementation should still avoid unnecessary crashes when loading old saved data. The preferred stance is:

- Preserve non-employment business data where it remains meaningful, such as shop inventory, bank account balances, auction listings, room definitions, hotel/property state, and tax/accounting records that are not part of obsolete employment state.
- Initialise new employment contracts, employment openings, task boards, manager goals, host board references, and operational registers from clean defaults.
- Do not import existing shop/stable employee XML, bank manager lists, or arena manager lists into new employment contracts.
- Do not spend implementation time building elaborate legacy employment-data migration code.
- If obsolete fields remain in save files, either ignore them or map them only when doing so is trivial.
- If removing obsolete fields is cleaner than adapting them, removal is acceptable provided the new baseline loads and operates correctly.

This stance applies specifically to legacy employment-like data. It is not permission to destroy unrelated economic state.

## 5. Design principles

1. **One employment model, many host adapters.** Each business type may keep its specific behaviour, but staff, roles, employment openings, manager goals, boards, and task assignment should route through common services.
2. **Relationships are records, not flags.** Employment should be represented by an explicit contract/relationship object rather than scattered character references or ad hoc owner fields.
3. **Authority is delegated, not implied.** A manager can only do what their role/contract permits, and cannot delegate authority they do not possess.
4. **Tasks are composable action plans.** The system should not depend on large hardcoded end-to-end task types that each combine a trigger and a full workflow. Scheduled rules evaluate conditions; active tasks execute ordered action steps.
5. **Manager goals create operational work.** Some business objectives are better represented as delegated manager goals than as simple condition/action schedules.
6. **Tasks are auditable work orders.** Any task that spends money, moves inventory, pays wages, posts official notices, alters accounts, or changes prices must write through the existing financial evidence systems and the new operational register as appropriate.
7. **Scheduled rules spawn active work.** A standing rule such as "buy butter when stock is low" should be distinct from the active task that an employee is currently performing.
8. **Command compatibility before command replacement.** Existing player-facing commands can become wrappers around common services where practical.
9. **Economic exploit resistance.** NPC workers should reject implausibly low pay, employer spending must be authorised, and payments must be traceable.

## 6. Terminology

- **Employment host / `IEmploymentHost`:** A shop, auction house, arena, bank, stable, hotel, clan, or future organisation that can employ NPCs or player characters through the new employment model.
- **Hotel / `IHotel`:** A separate persisted economy host for hotel business state. A hotel links to property/cell data for ownership, location, and access control, but owns hotel rooms, rentals, patron balances, lost property, tax configuration, manager workflows, bank account, virtual reserve, and operational state.
- **Employee agent:** A character, usually an NPC for this design, capable of accepting work and performing action steps.
- **Employment contract:** The active or historical relationship between an employment host and an employee agent, including role, pay, schedule, duration, status, payment method, and authority.
- **Employment role:** Employee, manager, proprietor, or a more specific host role. Roles may grant default authority, but the final authority must be explicit.
- **Manager authority:** The set of actions a manager can perform on behalf of the host, such as hiring employees, firing employees, changing pay within limits, creating employment openings, approving store-account use, creating scheduled rules, or assigning tasks.
- **Employment opening / `IEmploymentOpening`:** A posted position with requirements, pay terms, schedule, duration, role type, and application rules. It is unrelated to `IJobListing`, `IActiveJob`, and `IJob`.
- **Host board / `IBoard`:** A board associated directly with an `IEmploymentHost`, visible to employees through their employment relationship rather than through a physical board item. Host boards are for employee/manager communication and optional notices; scheduled rules, active tasks, and manager goals live in their own employment-host services and must not be routed through board posts.
- **Manager goal:** A standing objective delegated to a manager AI, such as maintaining minimum stock levels or keeping store accounts paid. Manager goals may create scheduled rules, create active tasks, alter prices, or post secondary board notices when the manager has authority.
- **Scheduled task rule:** A recurring, conditional, or manual rule that evaluates condition types and spawns active tasks from an action plan.
- **Condition type:** A reusable predicate or trigger input, such as time of day, stock below threshold, account balance below threshold, tax due, store account overdue, manual order, or market price condition.
- **Action plan:** An ordered, composable set of action steps that can be executed by one or more employees.
- **Action step:** A single operation in an action plan, such as move to location, find supplier, reserve funds, purchase commodity, load container, deliver item, trigger craft, deposit money, pay account, execute command, or write board post.
- **Active task:** A concrete work item created from a scheduled rule, manager goal, proprietor order, manager order, or system event.
- **Task dispatcher:** The service that evaluates active tasks, chooses eligible employees, assigns work, advances action steps, and records outcomes.
- **Financial evidence:** Existing financial records used for tax/accounting, such as bank account transactions, shop transaction records, stable ledgers, arena finance records, `VirtualCashLedger`, and other host-specific money movement records. This design should reuse these instead of introducing a parallel generic financial ledger.
- **Register:** New operational audit record: employment openings, applications, hires/fires, manager actions, goal changes, task creation, task assignment, task completion/failure, board posts, and authorisations.

## 7. Core interfaces and domain model

The exact names should follow the existing codebase style. The following is intentionally C#-shaped.

```csharp
public interface IEmploymentHost
{
    long Id { get; }
    string EmploymentHostName { get; }
    EmploymentHostType EmploymentHostType { get; }
    IMarket? Market { get; }

    IBoard HostBoard { get; }
    IEmploymentRegister EmploymentRegister { get; }

    ITaskBoard TaskBoard { get; }
    IManagerGoalBoard ManagerGoalBoard { get; }

    IReadOnlyCollection<IEmploymentContract> EmploymentContracts { get; }
    IReadOnlyCollection<IEmploymentOpening> EmploymentOpenings { get; }

    bool CanEmploy(ICharacter candidate, EmploymentRole role, out string reason);
    IEmploymentContract Hire(ICharacter candidate, EmploymentOffer offer, ICharacter? authorisedBy);
    void Fire(IEmploymentContract contract, EmploymentTerminationReason reason, ICharacter? authorisedBy);
    bool HasAuthority(ICharacter actor, EmploymentAuthority authority);
}
```

Recommended supporting interfaces/classes:

```csharp
public interface IEmploymentContract
{
    long Id { get; }
    IEmploymentHost Employer { get; }
    ICharacter Employee { get; }
    EmploymentRole Role { get; }
    EmploymentStatus Status { get; }
    EmploymentAuthoritySet Authority { get; }
    CompensationTerms Compensation { get; }
    WorkSchedule Schedule { get; }
    EmploymentDuration Duration { get; }
    PaymentMethod PaymentMethod { get; }
    DateTimeOffset StartedAt { get; }
    DateTimeOffset? EndsAt { get; }
    EmploymentTerminationReason? EndReason { get; }
}

public enum EmploymentStatus
{
    Active,
    Suspended,
    Ended
}

public sealed class EmploymentOpening
{
    public long Id { get; init; }
    public IEmploymentHost Employer { get; init; }
    public EmploymentRole Role { get; init; }
    public EmploymentRequirementSet Requirements { get; init; }
    public CompensationTerms Compensation { get; init; }
    public WorkSchedule Schedule { get; init; }
    public EmploymentDuration Duration { get; init; }
    public EmploymentOpeningStatus Status { get; set; }
    public int MaxPositions { get; init; }
    public bool NpcApplicationsOnly { get; init; }
}

public sealed class EmploymentRequirementSet
{
    public IReadOnlyCollection<SkillRequirement> Skills { get; init; }
    public IReadOnlyCollection<KnowledgeRequirement> Knowledges { get; init; }
    public IReadOnlyCollection<AICapabilityRequirement> Capabilities { get; init; }
    public IReadOnlyCollection<TagRequirement> Tags { get; init; }
}
```

`IEmploymentHost` is a business-facing interface, not a character-facing one. Characters are candidates, employees, managers, or proprietors of an employment host; they are not the host itself.

## 8. Employment contracts

An employment contract should be the single source of truth for an active or historical employment relationship. It should store:

- Employer reference.
- Employee reference.
- Role: employee, manager, proprietor, or business-specific role.
- Status: active or ended.
- End reason where applicable: fired, resigned, expired, host closed, manually cancelled, or system-cancelled.
- Compensation terms.
- Schedule/hours.
- Duration: indefinite, fixed term, seasonal/limited term, or task-limited.
- Payment method: cash, bank account, specified account, payment item, or employer float.
- Manager authority set.
- Created/started/ended timestamps.
- Created by / terminated by / last modified by references for auditability.

Do not model probationary employment in this design. If a future system needs probation, it can be added as a policy or contract term later; it should not complicate the baseline status model.

Contracts should be historical. Firing or expiry should end the active contract, not delete it. This is important for tax records, wage disputes, task attribution, and audit trails.

Applications and offers should be separate from employment contracts. A candidate who has applied to an employment opening or received an offer does not need a contract in a pending or probationary state until the offer is accepted and employment begins.

## 9. Roles and manager authority

Roles should be separated from permissions. A "manager" role is only useful if it has an explicit authority set. Example authorities:

- `ViewEmployees`
- `HireEmployees`
- `FireEmployees`
- `CreateEmploymentOpenings`
- `ModifyEmploymentOpenings`
- `SetPayWithinBand`
- `AssignTasks`
- `CancelTasks`
- `CreateScheduledRules`
- `ModifyScheduledRules`
- `CreateManagerGoals`
- `ModifyManagerGoals`
- `ApprovePurchases`
- `UseStoreAccount`
- `WithdrawBusinessCash` (also required for linked-bank account transfer tasks, at authoring, execution, and the finance operation)
- `DepositBusinessCash`
- `ManageStockRules`
- `ManageCraftRules`. Item-backed craft station reservations track employment capacity without preventing normal item pickup or merging. Craft start/resume checks that the saved station item remains accessible; genuine reserved craft inputs and tools retain their pickup and merge locks.
- `ManageDeliveryRoutes`
- `AdjustPrices`
- `PayTaxes`
- `PostToHostBoard`
- `ModerateHostBoard`

Manager rules:

- A manager can only exercise authority granted by their contract.
- A manager cannot grant another employee authority they do not have.
- A manager cannot fire, demote, or overrule a proprietor unless explicitly allowed by the host type.
- A manager cannot create a manager goal that would require authority they do not possess.
- A manager cannot create a scheduled rule or active task that uses employer money, stock, accounts, vehicles, animals, rooms, or store credit unless their authority permits that use.
- Any manager action that changes employment, money, inventory, accounts, prices, boards, goals, or tasks must write a register entry, and financial actions must write ledger entries.

## 10. Employment openings

An employment opening should be the canonical way for NPC workers to discover host-level work. It should support:

- Employer.
- Role type: employee, manager, proprietor-like operator if appropriate.
- Required skills and minimum thresholds.
- Required knowledges.
- Required AI capability types, such as `CanPurchaseCommodities`, `CanDeliverItems`, `CanUseBankAccount`, `CanUseVehicles`, `CanCraft`, `CanExecuteCommandTask`, `CanPostToBoard`, or `CanManagePrices`.
- Required tags/traits where the existing character system supports them.
- Rate of pay.
- Pay type: hourly, daily, weekly, per-task, salary, commission, mixed.
- Market-rate linkage: fixed value, market-rate multiplier, market-rate floor, or market-rate plus premium. Executable job-opening task actions require a positive `min <amount>` with market-rate pay clauses until the employment layer has a concrete market-wage evaluator for deriving effective pay.
- Hours/schedule.
- Employment duration.
- Number of positions.
- Whether the opening is NPC-only for now.
- Application policy: auto-accept best qualified, require manager approval, require proprietor approval, or first-qualified.

Recommended wage representation:

```csharp
public sealed class CompensationTerms
{
    public MoneyAmount? FixedRate { get; init; }
    public MarketRateBinding? MarketBinding { get; init; }
    public PayCadence Cadence { get; init; }
    public MoneyAmount? MinimumEffectivePay { get; init; }
    public PaymentSource EmployerPaymentSource { get; init; }
}
```

An employment opening should not be allowed to offer a non-positive wage unless it is explicitly marked as unpaid/volunteer and NPC employment-seeking AI is allowed to ignore it by default.

## 11. NPC employment-seeking AI

A single five-minute world pass handles marketplace searches for all NPCs with EmploymentWorker AI, including managers, doctors and orderlies. It reads vacancies, applications and contracts once per pass. Each ready candidate applies to a reachable opening with the highest qualifying global hourly rate, breaking ties by fewer overdue payroll days and then shorter travel. Pending applications for the current opening revision reserve places in this automatic allocation. Managers still decide each application. The worker's configured search cadence can defer it to a later pass.

Builders can enable unemployed stasis on an AI definition. An idle worker then logs out while waiting and remains available to the hiring pass from the last room. A pending application alone keeps the worker asleep. A contract or disabling the flag returns the NPC to its room on the next pass. The saved employment stasis effect distinguishes these workers from offline companions and stabled mounts.

Administrators can also assign a permanent role directly to a particular NPC. This creates a regular host contract with role authority, optional hourly pay, and a permanent duration. Outstanding wages remain payable and the worker stays employed. An administrator can end the assignment through the contract command.

The broader candidate-selection design includes the following considerations:

1. Find visible employment openings in the relevant market, region, or reachable world area.
2. Filter openings by requirements: skills, knowledges, capabilities, tags, availability, and pathing.
3. Calculate effective pay after schedule, distance/travel burden, payment reliability, and any market-rate binding.
4. Compare effective pay against the NPC's reservation wage.
5. Apply to the best qualifying opening.
6. Accept offers only if the final contract still satisfies reservation-wage and payment-method constraints.
7. Prefer payment to an existing bank account if available, open a bank account if allowed and needed, otherwise accept cash or a specified payment item if supported.

Reservation wage should avoid the exploit where players set the absolute minimum salary and absorb excess unemployed workers. Suggested formula:

```text
reservation_wage = max(
    species_or_culture_minimum,
    subsistence_basket_cost_per_pay_period,
    skill_market_rate * skill_multiplier,
    local_unemployment_adjusted_floor
)
```

Where the existing market system has population and price data, use it. If not, begin with fixed defaults and make the calculation injectable/configurable.

The AI should record rejected openings and reasons in a lightweight way to avoid thrashing: below minimum wage, lacks capability, cannot path, no acceptable payment method, employer full, opening closed, or application rejected.

## 12. Payment and banking

Employees should support these payment modes:

- **Cash:** employer pays physical currency to employee.
- **Employee bank account:** wages are deposited into an account owned by or assigned to the employee.
- **Specified bank account:** contract names the account to receive pay, subject to validation.
- **Payment item / float:** employer gives an item, purse, token, or cash float used for tasks or wages.
- **Hold wages / unpaid balance:** if immediate payment fails, a payable liability is recorded rather than silently losing the debt.

NPC employment-seeking AI should be able to:

- Use an existing account.
- Open an account at a suitable bank if the bank system supports this and the NPC can path/interact with it.
- Accept cash if banking is unavailable.
- Reject jobs requiring an unacceptable payment method.

All wage payments should write through the appropriate existing financial systems. Bank payments should create account transaction records. Cash or virtual payments should use the existing host-specific money records, such as shop transaction records, stable ledgers, arena finance records, or `VirtualCashLedger` as appropriate. The new employment layer should add operational register correlation, not a parallel general-purpose wage ledger.

### Recurring processing and task progress

The automatic minute sweep queues work for loaded hosts with registered rules. Worker minute ticks request payroll and, when tasking is enabled, rule and assignment checks. Only eligible manager or proprietor workers with the management capability can request goal evaluation. Goals retain priority order. The dispatcher rechecks eligibility before continuing, including AI attachment, pause and performance claims. A worker can claim a task that is already ready while more host work is waiting.

A worker starts at most eight local steps per task tick. After 20 ms it normally waits for the next tick. An adjacent collection and delivery can stay together if no travel is needed. A financial step, incomplete action, change of worker or need for movement ends that sequence. The next tick uses the task's saved progress and current eligibility. A purchase, its financial flush and completion checkpoint stay on the same world thread. Manager approval, the hourly claim gate, permanent contracts and the separate five-minute hiring pass retain their existing policies.

See [automatic work limits](../Core/World_Callback_Execution.md#employment-and-management) and [payroll and scheduled task recovery](Employment_Restart_and_Recovery.md#scheduled-tasks-and-wage-accrual).

## 13. Host board

Every `IEmploymentHost` should expose a reference to a real persisted `IBoard` directly through the host. Employees should be able to view and post to this board according to their employment contract and authority without requiring a separate item link to an in-world board object.

The host board can be used for:

- Internal instructions.
- Manager announcements.
- Employee task notes.
- Delivery or stock warnings.
- Automated posts from action plans.
- Audit-friendly summaries of important operational changes.
- Optional player-facing notices if the host type permits them.

The host board should support at least:

- View permissions by role/authority.
- Post permissions by role/authority.
- Optional moderation authority for managers/proprietors.
- Posts linked to employment contract, manager goal, scheduled rule, active task, or action step where applicable.
- Register entries for official or automated board posts.

Recommended interface shape:

```csharp
public interface IEmploymentHostBoardAccess
{
    IBoard HostBoard { get; }
    bool CanViewBoard(ICharacter actor);
    bool CanPostToBoard(ICharacter actor, BoardPostType postType);
    IBoardPost PostToBoard(ICharacter actor, BoardPostRequest request);
}
```

The board is part of the host's operational surface and should be backed by the existing persisted board implementation. Employees should not need to know or carry a physical board reference to use it.

## 14. Task model: conditions, action plans, and active tasks

The task system should be composable. Avoid creating large monolithic task types such as â€œpurchase butter taskâ€ or â€œcarrot delivery taskâ€ that encode both the trigger condition and the full workflow as a special case.

Where existing code or interfaces use names such as `TaskBoard` or `IEmploymentTaskBoard`, that means an internal employment-host scheduler/dispatcher queue. It is separate from the host communication `IBoard`, and task or goal propagation should not require board posts.

Instead, use this structure:

```text
Scheduled task rule
  -> evaluates one or more condition types
  -> instantiates an active task from an action plan
  -> dispatcher assigns eligible employee(s)
  -> employee executes ordered action steps
  -> existing financial records and operational register entries are written throughout
```

One-off manager or proprietor orders can skip the scheduled-rule layer and create an active task directly from an action plan.

A scheduled task rule should contain:

- Trigger type: periodic evaluation, time-based recurrence, event hook, or manual evaluation.
- Conditions: one or more condition types combined with `all`, `any`, or a small explicit expression model.
- Action plan template to instantiate when conditions are satisfied.
- Cooldown/idempotency key to prevent duplicate task storms.
- Priority.
- Required employee capabilities.
- Required authorisations and payment source.
- Register classification and existing financial-record correlation.

An active task should contain:

- Employer.
- Created by / ordered by.
- Source: scheduled rule, manager goal, manager order, proprietor order, manual order, or system event.
- Action plan and current action-step state.
- Required capabilities.
- Required authority/payment source.
- Assigned employee or employee group.
- Priority.
- State.
- Failure/blocker reason.
- Created/assigned/started/completed timestamps.
- Ledger/register correlation IDs.
- Versioned provenance, issuer and approval grant bound to this task, host and ordered action plan; the issuer's authority is rechecked at execution.
- Recovery status for uncertain financial steps, which must be reconciled against native evidence before execution resumes.

An approval grant is specific to its task and plan. Replacing or revoking a grant is an audited state change; approval alone never retries a task or clears a financial recovery hold. Completed steps are not natively repeated. Older task rows with null approval provenance do not inherit a new grant during load.

Suggested lifecycle:

```text
Draft -> Ready -> Assigned -> InProgress -> Blocked -> Completed
                              \-> Failed
Ready/Assigned/InProgress ----> Cancelled
```

## 15. Condition types

Condition types are reusable predicates or trigger inputs. They should be small enough to compose and inspect. Initial condition types should include:

### Time and recurrence conditions

- At a specific time of day.
- On a recurrence schedule.
- Before or after a due date.
- During working hours or between two explicit hours of the day, including overnight windows.

### Inventory and stock conditions

- Stock below threshold.
- Stock above threshold.
- Specific room/container inventory below or above threshold, using the shared task item selector grammar: prototype id by default, `*<id>` for live item id, `&<id|name>` for verified tag, and visible keyword targets where authored in-room.
- Specific room/container commodity weight below or above threshold, using compact descriptors such as `Wheat`, `Iron|Nails`, or `Cloth|Bolt|colour=vermillion` for material, optional verified tag, and optional commodity variables.
- Required item/prototype missing.
- Perishable stock approaching expiry, if the existing item system supports it.

### Account, tax, and payment conditions

- Business cash above or below threshold.
- Bank account balance above or below threshold.
- Permanent shop cash-register float above or below threshold.
- Store account balance due or overdue.
- A specified shop line-of-credit account owing more than a configured amount.
- Tax due or approaching due date.
- Wage liability outstanding.

### Market and price conditions

- Market price above/below target.
- Supplier available for a commodity/prototype.
- Store profitability below target.
- Price margin outside a configured band.

### Resource and logistics conditions

- Vehicle/animal/container available.
- Required room accessible.
- Required route/path available.
- Required craft station or tool available.

### Workload and staffing conditions

- No active task already exists for the same purpose.
- Employee with required capability available.
- Host has fewer employees/managers than a target staffing level.
- Open job positions remain unfilled.

### Manual and event conditions

- Manager/proprietor ordered this work once.
- Manual order, manager/proprietor order, or business event requested this work.
- Weather event transition occurred at the host location, such as precipitation beginning or wind reaching a configured level.
- External system event occurred.

Conditions should be serialisable, inspectable, and usable by both scheduled rules and manager goals where appropriate.

## 16. Action step types

Action step types are the composable operations that make up action plans. Each action step should define:

- Required actor capabilities.
- Required authority.
- Required resources.
- Preconditions.
- Execution behaviour.
- Success output.
- Failure/blocker reasons.
- Existing financial-record effects and operational register effects.

Initial action step families should include the following.

### Planning and lookup actions

- Find supplier for commodity/item/prototype.
- Select source stock location.
- Select destination room/container.
- Select suitable container.
- Select suitable vehicle/animal/consist.
- Calculate route/path.
- Estimate price or total task cost.

### Authorisation and reservation actions

- Authorise employer payment source.
- Reserve employer funds.
- Reserve store credit.
- Reserve stock.
- Reserve container, vehicle, animal, or room.
- Release reservation.

### Movement and logistics actions

- Move to location.
- Pick up item/commodity.
- Put item/commodity in room/container/stock location.
- Load container or vehicle.
- Unload container or vehicle.
- Deliver quantity to destination.
- Return vehicle/animal/container.
- Transfer money or item to a specific character, room, container, or account endpoint.

### Purchasing and account actions

- Purchase commodity/item/prototype.
- Pay store account.
- Deposit money in bank.
- Withdraw money from bank.
- Transfer between authorised accounts.
- Take employee payment item or float.
- Return unused float.

### Production actions

- Trigger craft.
- Reserve craft inputs.
- Use craft station/tool.
- Move craft outputs to destination.

### Communication and command actions

- Write post to host board.
- Execute allowlisted command at location.
- Report task completion or failure.

### Administrative actions

- Create employment opening.
- Close employment opening.
- Create scheduled task rule.
- Create active task.
- Adjust shop price within authority.
- Mark task blocked/failed with reason.

Administrative actions are especially important for manager goals. They must always check manager authority and write register entries.

## 17. Action plan examples

These examples illustrate composition. They should not be implemented as indivisible end-to-end task types.

### Low-stock purchase rule

Rule:

```text
When butter stock in the shop stock room is below 5 kg, create work to buy 10 kg of butter and return it to the stock room.
```

Conditions:

- `StockBelowThreshold(stockLocation: ShopStockRoom, commodity: Butter, threshold: 5 kg)`
- `NoActiveTaskWithIdempotencyKey("restock-butter")`

Action plan:

1. Find supplier for butter.
2. Authorise employer payment source or store account.
3. Move to supplier.
4. Purchase 10 kg of butter.
5. Move to shop stock room.
6. Put butter in stock room.
7. Write optional host-board post summarising the restock.

### Daily delivery route

Rule:

```text
At 8am every day, use a donkey and cart to deliver 50 kg of carrots to five locations, then return.
```

Conditions:

- `TimeOfDay(08:00)`
- `StockAtLeast(Carrot, 250 kg)`
- `VehicleAvailable(Cart)`
- `AnimalAvailable(Donkey)`
- `NoActiveTaskWithIdempotencyKey("daily-carrot-route")`

Action plan:

1. Reserve carrot stock.
2. Select donkey and cart.
3. Reserve donkey and cart.
4. Load 250 kg carrots into cart.
5. For each destination: move to destination, deliver 50 kg carrots, record delivery.
6. Return cart and donkey.
7. Release reservations.
8. Write optional host-board route completion post.

### Craft replenishment

Rule:

```text
When widgets fall below threshold, produce 5 widgets.
```

Conditions:

- `StockBelowThreshold(Widget, threshold)`
- `CraftInputsAvailable(WidgetRecipe, quantity: 5)`
- `CraftStationAvailable(WidgetRecipe)`

Action plan:

1. Reserve craft inputs.
2. Move to craft station.
3. Trigger craft for 5 widgets.
4. Move outputs to stock destination.
5. Record material use and output movement.

### Bank cash handling

One-off order:

```text
Take excess till cash, deposit it in the bank, and post confirmation to the host board.
```

Action plan:

1. Authorise cash movement.
2. Take cash from till.
3. Move to bank.
4. Deposit money in account.
5. Return to host.
6. Write board post with deposit summary.

### Command execution at location

One-off order:

```text
Go to this location and execute an allowlisted command.
```

Action plan:

1. Validate command and arguments.
2. Validate location and path.
3. Move to location.
4. Execute command.
5. Record result.

Command execution is powerful and risky. It must be restricted by allowlisted commands or command categories, required authority, argument validation, location/pathing validation, and a register entry containing command, actor, employer, target location, and result.

## 18. Dispatcher eligibility and execution

The dispatcher should only assign a task if an employee can complete the action plan or the next assignable portion of it. Eligibility checks should include:

- The employee has an active contract with the employer.
- The employee is on duty or otherwise available.
- The employee has the required AI capability types.
- The employee has required skills/knowledge where relevant.
- The employee can path to required origin, purchase location, delivery location, bank, workshop, room, or board endpoint.
- The employee can access required rooms, containers, vehicles, animals, accounts, store credit, or host board.
- The employee can carry or transport the required weight/bulk/volume, or can obtain a suitable container/vehicle through earlier action steps.
- The employer has an authorised payment source for any purchase, withdrawal, store-account payment, wage payment, or tax payment.
- The action plan can create required financial records and operational register entries.
- No other active task has reserved the same exclusive resource unless sharing is allowed.

If no employee is eligible, the task should become `Blocked`, with a reason such as no qualified employee, no path, insufficient funds, no store sells commodity, unavailable vehicle, unauthorised account, missing craft station, no board-post permission, or missing manager authority.

The dispatcher blocks at the action-step level and now matches candidates against the next pending step rather than the whole action plan. When a worker completes a step and cannot execute the next one, the task can be released back to `Pending` for another worker if no task items are in that worker's custody. If physical custody exists, the task remains a manager-review problem until a persisted custody handoff model is designed.

## 19. Manager goals

Manager goals are standing objectives delegated to manager AIs. They are similar to scheduled task rules because they are evaluated periodically or in response to events, but they are higher-level and may produce multiple operational changes rather than one fixed action plan.

A manager goal should contain:

- Employer.
- Assigned manager role or specific manager.
- Goal type.
- Goal configuration.
- Required authority.
- Priority.
- Evaluation cadence.
- Constraints and limits.
- Current state.
- Last evaluation time/result.
- Register correlation ID.

Manager-goal evaluations should use a goal-scoped idempotency key for spawned active tasks. While a pending, assigned, in-progress, or blocked task from the same goal exists, the goal records the evaluation but does not enqueue duplicate work.

The worker's one-minute check and the goal's own cadence can span the calendar epoch. The dispatcher and the synchronous host check compare signed game seconds for the same calendar and clock. A goal stores its last signed instant alongside the older date field. The time supplied to payroll, task provenance and condition evaluation is unchanged. See [manager goal timing](Employment_Restart_and_Recovery.md#manager-goal-timing).

Historical status at the 2026-06-19 implementation: manager-goal policy limits were runtime-only. The current versioned approval configuration persists the authorising principal, condition expression, per-currency budgets and risk limits; see [Employment task restart and recovery](Employment_Restart_and_Recovery.md) for scoped verification and remaining limits.

As of 2026-06-19, manager goals have explicit runtime `Satisfied` and `Failed` states. A standing goal becomes `Satisfied` when its trigger conditions are not currently calling for work, but that state is non-terminal and the goal can reactivate on a later evaluation. A goal becomes `Failed` when it has no viable action plan or when one of its spawned active tasks fails, carrying a manager-readable diagnostic forward.

Recommended interface shape:

```csharp
public interface IManagerGoalBoard
{
    IReadOnlyCollection<IManagerGoal> Goals { get; }
    IManagerGoal CreateGoal(ManagerGoalDefinition definition, ICharacter authorisedBy);
    void CancelGoal(IManagerGoal goal, ICharacter cancelledBy, string reason);
    void EvaluateGoals(DateTimeOffset now);
}

public interface IManagerGoal
{
    long Id { get; }
    IEmploymentHost Employer { get; }
    ManagerGoalType GoalType { get; }
    EmploymentAuthoritySet RequiredAuthority { get; }
    ManagerGoalStatus Status { get; }
    ManagerGoalConfiguration Configuration { get; }
}
```

Initial manager goal types should include the catalogue-backed families below. Older broader types can remain loadable for existing persisted goals, but new manager-facing authoring should start from these explicit keys:

### Keep physical cash float between certain levels

The manager monitors supported physical register/till/float cash through two explicit catalogue-backed goals: `cashfloatlow` restores cash when a float falls below a configured minimum, and `cashfloathigh` reduces cash when a float rises above a configured maximum. A complete target band is represented by one low-float goal plus one high-float goal so the current flat AND-composed goal conditions remain meaningful.

An approved `float skim` transfers the requested net amount from physical tills into virtual working capital. It selects matching tills only and requires exact change. Expected cash falls by the same amount as the ledger credit. There is no requirement to reserve that amount in the receiving ledger first. The reverse transfer retains the normal funds reservation. [Example register transfer](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#move-takings-into-working-capital)

A permanent shop or a shop with a trading stall can set a single `sweepfloat` goal with a change reserve, a trigger at least as high as the reserve, a destination and an optional per-transfer cap. `shop float auto` creates it with an hourly game-time cadence. A draft can set its own cadence. A manager evaluation compares eligible till cash with the trigger and issues one capped authorisation and transfer when cash is strictly above it. The normal outstanding-task and permission checks apply. Execution uses the smaller of the original approval and the current surplus, subject to the cap. A cancelled rule or depleted surplus results in no transfer. A changed bank link blocks the task. Manual preview and transfer use the same calculation and need no worker.

### Pay taxes

The manager monitors supported tax liabilities and creates tax-payment tasks or warnings when configured owing thresholds are reached.

### Pay other shop accounts that are owing

The manager monitors store-account balances and due dates, then creates payment tasks when balances exceed thresholds or approach due dates.

### Maintain shop stock levels by crafting merchandise

Use `craftstock` to require a merchandise shortfall and enough input at a reachable workshop. The employee reserves the station, runs the configured native craft and collects its recorded item products. Finish with `stocktransfer to self merch <line> destination <shopfront-room-id>` to offer the goods for sale. A plain delivery leaves the items at the destination without registering them as merchandise.

A permanent shop includes active craft batches in the purchase cap for a retail item. Both the player’s buying list and the sale check allow for work ending in a transfer to the same shop and exact merchandise profile. Count all batches carried forward to that transfer. Before release, use the matching item prototypes and applicable skins from `ICountedItemCraftProduct` definitions. A script-only quantity is unknown until release. Then count the matching units in transit, excluding spoiled work and intermediate products already consumed. Completed, cancelled and failed orders release the reservation. A trip to fetch raw materials alone leaves the finished article’s offer open.

The `craftmaterials` and `craftstock` manager goals use the same count for a `stock merch … below …` shortfall. This avoids another trip when the last inputs have just been consumed and a replacement is already in production. Conditions requiring goods on hand, ordinary stocktakes and the stock reported to a customer still use physical goods.

The task stores the craft ID, revision, work item and release evidence. An unrelated item dropped in the workshop or a returned input cannot substitute for a product. A blocked step can still record completion of its own native run, preserving the hold until the manager addresses it. [Craft and purchase recovery](Employment_Restart_and_Recovery.md#shop-production-and-purchasing) covers interrupted work.

### Replenish shop ingredients

A permanent shop can accept held goods at its counter through [a buy-only profile](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#buy-workshop-supplies-from-players). `WillBuy` controls player sales to the shop. A separate `buyinputs` goal authorises a worker to buy the shortfall from a named supplier. For counted goods, both sources feed a non-sale item profile in the shop's stockroom. They can be enabled independently.

`stock inputs <profile> atleast <units>` and the supplier order count the same eligible loose stockroom units, including unowned materials. They exclude customers' property, temporary items, retail stock, carried items and goods on order. The shop counts a stack by quantity. A paid batch in transit reserves space against the player's purchase limit. An unpaid order also protects its approved shortfall against competing player sales.

Read the last evaluation with `shop goals show <id>`. A satisfied goal has no work to generate at that check. A full shelf and a missing input can both produce this state. The message names the profile, its current count and the comparison or target.

The purchasing goal generates the same four steps as a finished order below, with the stockroom as its destination. A second ingredient order for that profile waits while the first is outstanding. At checkout the worker must still need the approved quantity. After payment, a changed destination or a switch to retail requires review before the handoff. See [the cottage example](../Builder%20Guides/Hospital_Builder_Guide.md#buy-ingredients-from-players-and-suppliers).

For bulk supplies the same goal accepts a commodity profile, target mass and optional trip limit. The supplier must offer matching material, any required pile tag and compatible characteristics. The worker delivers loose shop-owned piles. They have no retail display effect, so a partial reservation by a craft changes the next physical measurement. Use a commodity condition to inspect a workshop supply. The player counter's counted purchase cap and `stock inputs` syntax still apply to item profiles only.

### Buy finished merchandise from another shop

A permanent shop or a linked stall can use `buystock` to order a sale line from a named trading supplier in the same currency. The condition records the receiving line and prototype, supplier, currency, target and maximum total cost per order. Counted orders cover the deficit across the counter and stockroom. Weighed orders bind the commodity and take the smaller of the mass deficit and the per-trip limit. A single suitable supplier offer must cover that batch. A closed supplier, unaffordable quote or incomplete batch leaves the goal available for a later evaluation.

The dispatcher also checks for a closed named supplier after a stock or craft material order has been issued. A capped order with an untouched purchase step waits for a new assignment. The dispatcher can release a worker who has no task goods or equipment in custody. The worker stops following the route to the closed supplier, even if the journey has already begun. The same task retains its approval and any reservation. On reopening the ordinary checkout checks still apply. A started purchase, a payment requiring reconciliation or an outstanding delivery stays on its existing recovery path.

If a fresh supplier quote exceeds the amount authorised for an unpaid `buystock` order, the dispatcher cancels that order through the task board. The reservation stops reducing available funds. The next manager evaluation checks the remaining shortage, the supplier, available money and the original goal limit before issuing a new order. A quote above that limit leaves the goal waiting. The worker cannot increase the original approval. A failed checkout, uncertain payment or goods already in custody still require normal recovery.

The manager goal generates `authorise`, `reserve`, `purchase` and `stocktransfer`. The manager checks the available balance after other reservations before creating work. The employee reserves the quoted amount when taking the task. The employee checks the remaining shortage, item match, price ceiling, delegated authority, funds and physical pickup capacity before buying. The supplier receives the actual payment and the buyer records custody of the purchased items. The employee takes them to the buyer's first shopfront or the original linked stall and puts them on sale. The next order requires a new shortfall and a fresh evaluation. See [the two sourcing goals](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#buy-finished-stock-from-a-supplier).

A worker delivering to a permanent stockroom can approach the shopfront if the full route is unavailable from the supplier. Ordinary local key and path checks then decide whether the worker can enter. A blocked final delivery can [resume with the same buyer](Employment_Restart_and_Recovery.md#shop-production-and-purchasing) after a manager restores access and verifies custody.

A stall transfer binds the physical stall and its room. It requires a sale line and places the entire batch inside the linked, open stall before adding the goods to stock. The supplier order checks available capacity before checkout. The worker checks it again on arrival. A different shop can issue a direct transfer only with the issuer's delivery authority at the receiving stall. This grants no general right to gather goods at the destination.

One proprietor with the relevant employment contract, authority and capabilities can evaluate these goals and work the resulting tasks. See [equipment, haulage, repair and sole proprietors](Employment_Workshop_Logistics.md) for boundaries and future work.

### Maintain reusable equipment

The shared `IEmploymentEquipmentRegister` applies to every employment host. A `MaintainEquipment` goal evaluates one approved requirement. Its steps recover items, call a condition repair craft on the selected original, or buy and receive a single replacement within policy. A shop can manage reusable tools without listing them for sale. See [register, service and replacement policies](Employment_Workshop_Logistics.md#maintain-reusable-equipment) and [task recovery](Employment_Restart_and_Recovery.md#workshop-equipment).

### Maintain materials required for crafting merchandise

The manager monitors item or commodity material thresholds and creates purchase, retrieval, loading, unloading, or delivery work to keep craft inputs available.

### Keep employment payroll current

The manager monitors accrued payroll liabilities, total outstanding wage amounts, and maximum overdue payroll days, then creates native payroll-settlement work through the employment payroll service when thresholds are reached.

### Maintain business cash and bank balances

The manager monitors supported host cash, bank, or available-funds balances through two explicit catalogue-backed goals: `bankbalancelow` creates withdrawal or review work when business funds fall below a configured minimum, and `bankbalancehigh` creates deposit or review work when virtual cash rises above a configured maximum.

### Protect replacement cost or set a catalogue price

The `profitability` shop goal requires `CreateManagerGoals` and `AdjustPrices`. Each `margin` condition protects one merchandise profile. Add a fixed cost per batch attempt, one or more supplier `input` conditions, or both. Each target can specify a different markup, yield and output. A worker does not need to reprice stock. Every checkout evaluates the policy against current quotes. A manager evaluation reports whether the sources still resolve. A broken source leaves the sale protected until repaired or cancelled. [Calculation and checkout order](Economy_System_Runtime.md#replacement-costs-at-checkout)

The existing `pricemargin` goal can issue explicit `price` changes and native `sale` actions. Use it for deliberate catalogue edits and deals. Neither goal changes regional market influences.

### Maintain hospital procedure supplies

The manager monitors active hospital service equipment requirements through `hospitalstock` conditions and creates generated purchase/delivery work when configured procedure-repeat targets are below stock. `hospitalconsumables` maintains consumable supply-room stock only. `hospitaltools` maintains reusable tools and counts matching items in supply rooms, operating theatres, and active medical staff inventories as available. These goals are native generated-plan goals: they carry conditions and policy, but the purchase, authorise, reserve, and delivery steps are produced at evaluation time from current service definitions and inventory.

### Maintain staffing levels

The manager monitors active contracts, open positions, or combined coverage for configured roles. In the current hybrid implementation, `staffing` can create executable `jobopening` action steps to create, close, or modify openings through the same `JobOpeningDefinition` model used by normal employment host state.

Additional later manager goal families can include:

### Maintain hotel operations

The manager monitors hotel room occupancy, rental payments, cleaning/maintenance needs, guest notices, lost property, and supply levels, then creates appropriate active tasks or board posts.

### Adjust prices and staffing through executable administrative tasks

Price changes, sale/deal changes, shop-stocktake checks, shop-cash reconciliation, explicit shop stock-transfer finalisation, and job-opening changes are task-executable administrative mutations. `price merch <id|name> <amount>` changes exact shop merchandise base price and records the native shop price-adjustment transaction plus employment audit evidence. `sale create|modify|cancel` manages native shop-owned `ShopDeal` rows for temporary sales and volume deals with normal authority validation, register entries, and optional expiry. `stocktake all|merch <id|name>` calls native shop stocktake routines, recording item count or commodity weight evidence on the task step and employment register without automatically writing off discrepancies. `cashreconcile [note]` snapshots expected, virtual, and same-currency physical shop cash, calls the native shop float check, and records variance evidence without directly moving funds. `stocktransfer to <shop> merch <merchandise> [destination <cell>] [container <selector>]` finalises carried source-shop stock into the receiving permanent shop or its designated transient stall by calling native stock disposal/addition paths and writing paired employment register evidence, without creating sale or profit ledger entries. `price market ...` is deprecated, parser-hidden, and quarantined on persisted load because employment tasks, rules, and goals must not mutate `MarketInfluence` state. `jobopening create|close|modify` creates, closes, or fully modifies employment openings with normal authority validation and register entries.

Manager goals may be less composable than scheduled task rules. Some goal types can be hardcoded objective types because they involve policy decisions rather than a simple condition/action sequence. Even so, goal outputs should use the same shared services: create active tasks, create scheduled rules, create employment openings, adjust prices, pay accounts, or post to the host board through permissioned actions.

Manager goal evaluation must never bypass authority checks. A manager AI may only create work that the manager could have created through commands.

## 20. Financial records and operational registers

Separate existing financial records from new operational register entries. The employment/task system should not introduce a parallel general-purpose financial ledger.

### Existing financial records

Financial actions should write through the systems that already own the relevant money movement. Examples include:

- Bank account transactions for deposits, withdrawals, transfers, and wage payments into accounts.
- Shop transaction records for shop purchases, sale proceeds, tills, store-account payments, and stock-related money movement.
- Stable ledger entries for boarding, rental, animal-care, transport, and related stable operations.
- Arena finance records for event payouts, fees, takings, maintenance, and arena-specific employment payments.
- `VirtualCashLedger` for virtual reserves, cash abstractions, and host-level value movement where a concrete account or transaction record is not appropriate.
- Existing tax/accounting records for tax liabilities, tax payments, and reportable business activity.

Where those systems allow metadata or notes, employment/task actions should correlate the financial record with:

- Employer/business ID.
- Actor/employee ID where applicable.
- Task ID, action-step ID, manager-goal ID, or employment-contract ID where applicable.
- Counterparty.
- Amount/currency/commodity valuation.
- Tax category.
- Timestamp.
- Narrative/description.

If an existing financial system cannot hold all correlation data directly, the operational register should record the missing correlation while referencing the canonical financial record.

### Register entries

Register entries are new shared operational records used for employment and task traceability:

- Employment opening created/modified/closed.
- Application submitted/accepted/rejected.
- Employee hired/fired/suspended/reactivated.
- Manager authority granted/changed/revoked.
- Host-board post created/edited/deleted where operationally meaningful.
- Manager goal created/modified/evaluated/cancelled.
- Scheduled task rule created/modified/deleted.
- Active task created/assigned/started/blocked/completed/failed/cancelled.
- Action step started/completed/failed where useful.
- Payment authorisation granted/used/revoked.
- Command-execution actions executed.
- Price adjustments performed by managers.

Every financial task must create canonical financial evidence in the owning subsystem and operational register correlation where appropriate. Every employment, authority, task, board, or manager-goal transition that matters operationally must create register evidence.

## 21. Business-specific adoption notes

### Shops

Shops are the highest priority because deliveries and stock purchases are the motivating use case. Shops should expose employees, managers, proprietors, store accounts, tills/cash handling, stock thresholds, delivery routes, price adjustments, and host-board notices through the common model. Existing shop commands should become wrappers around employment services where practical.

### Auction houses

Auction houses expose managers and employees through the same model. The first native-wrapper action slice supports task-authored auction-house-owned lot listing, due-lot settlement, and unclaimed movable lot claiming while keeping bid settlement, commission, payout/refund, results, and unclaimed records in the native auction subsystem. Third-party consignment intake, valuation policy, seller deposits, authority to bind outside sellers, and automatic buyer/seller delivery planning remain future auction-management design work.

### Arenas

Arenas use the model for managers and employees who operate events, payouts, scheduling, maintenance, or contestant handling. The first event-specific task automation slice now supports manager-authored native event creation, phase advancement, and abort handling through `arenaevent` steps while leaving competitor intake, purses/prizes, staffing/security, stable/equipment preparation, medical follow-up, cleanup, recurring event policy, and automatic scheduling as future arena-management work.

### Banks

Banks are both employers and payment infrastructure. Be careful to avoid circular assumptions: employee wage deposits may use banks, but bank employment must not depend on a working employment-seeking flow to initialise. Bank employees may include tellers, managers, and couriers. Account transaction records are the canonical financial evidence for bank account movement, while reserve-balancing employment tasks should update native bank reserves and a host-level virtual-cash counterbalance with correlated bank manager audit and employment register entries. The current bank automation slice now covers reserve audit/deposit/withdraw, account credit/status/close, and branch post/courier evidence through `bankadmin` task actions. Rollover, account opening, physical cash-in-transit custody, teller rosters, per-branch vaults, and branch-local controls remain future bank-service design work.

### Stables

Stables should use common employees/managers for stable hands, animal care, rental/boarding management, and transport-related work. The action-step design should be compatible with stable-managed animals, carts, and consists. The current stable automation slice covers `animal` lodge/return operations plus `stableadmin` care evidence, fee assessment, stay/ticket reconciliation, and account reconciliation against native stable stays/accounts; durable feed inventory, welfare/capacity policy, equipment readiness, and automatic account payment flows remain future stable-service work.

### Hotels

Hotels should be separate persisted economy entities implementing `IHotel` and `IEmploymentHost`. Properties remain the ownership, location, and access-control anchor for rooms and areas, but hotel business state belongs to the hotel subsystem rather than `Property.HotelDefinition`.

Hotel business state includes hotel rooms, rental offerings, active rentals, patron balances, lost property, taxes, manager workflows, host board, bank account, virtual reserve, task board, manager-goal board, and operational register. Hotels may employ clerks, cleaners, maintenance workers, security, managers, and couriers. Potential manager goals and action plans include maintaining room readiness, collecting unpaid rent, posting guest or staff notices, buying cleaning supplies, moving linen or fuel, depositing takings, reconciling patron balances, managing lost property, and paying taxes. The current hotel automation slice covers `hoteladmin` room-operation evidence, native lost-property expiry checks, lost-property audits, and patron-balance audits against native hotel/property rows; durable cleanliness/readiness/maintenance tickets, autonomous check-in/check-out, deposit/furnishing replacement policy, and physical lost-property release/auction flows remain future hotel-service work.

Current property-hosted hotel XML should remain loadable until the hotel split is implemented. Migrating `Property.HotelDefinition` into separate persisted `Hotel` records is an explicit later implementation concern unless it is deliberately included in the first hotel persistence milestone.

## 22. Adoption strategy

1. **Discovery pass.** Locate all existing proprietor, manager, employee, staff, wage, payroll, store-account, bank-account, property hotel, delivery, and task-like code paths.
2. **Confirm PC-facing job boundary.** Identify references to `IJobListing`, `IActiveJob`, job-finding cells, payroll/coffers, and `job` commands only to avoid accidental coupling; do not refactor them as part of this project.
3. **Introduce neutral domain types.** Add `IEmploymentHost`, contracts, authority, employment openings, host board references, manager goals, condition types, action steps, action plans, operational registers, and task boards without changing existing behaviour more than necessary.
4. **Create hotel entities.** Add separate persisted `IHotel`/`Hotel` economy hosts and define their property linkage before moving hotel business state out of property-hosted XML.
5. **Adopt host shells.** Make shops, auction houses, arenas, banks, stables, and hotels expose `IEmploymentHost` with contracts, authority, employment openings, host board reference, task board, manager-goal board, and operational register support before implementing full dispatcher execution.
6. **Reset obsolete employment state.** Initialise the new employment model from clean defaults. Ignore or remove legacy employment data rather than migrating it into contracts.
7. **Centralise commands/services gradually.** Route hire/fire/list/manage commands through common services while preserving user-facing syntax where practical.
8. **Add employment openings.** Implement postings, applications, candidate matching, and manager/proprietor approval.
9. **Add NPC employment-seeking AI.** Start with simple periodic search/apply/accept behaviour and a configurable reservation wage.
10. **Add host board access.** Expose the host `IBoard` reference to employees and add the board-post action step.
11. **Add task board and dispatcher.** Implement condition evaluation, action-plan instantiation, active task lifecycle, action-step execution, eligibility checks, and minimal task execution.
12. **Add manager goals.** Add the goal model and initial evaluators that create active tasks or scheduled rules through the same permissioned services.
13. **Wire financial records and registers.** Ensure every financial action uses the owning subsystem's records and every operational action creates the correct register record.
14. **Retire duplicate logic.** Remove or deprecate old ad hoc staff handling after the new model compiles, tests pass, and player-facing command paths are covered.

## 23. Data and save compatibility

Save compatibility should mean the world can still load and use the new baseline. It does not mean legacy employment state must survive.

- Obsolete employment records may be discarded.
- Old proprietor/manager/employee fields may be ignored or reset unless trivially useful.
- New employment contracts, employment openings, manager goals, task boards, host board references, and operational registers may start empty.
- Existing non-employment economic data should remain authoritative where possible.
- Existing financial records should remain authoritative; new entries should append rather than recreate history.
- Current `Property.HotelDefinition` data should remain loadable until the hotel split migration is implemented. Moving that XML into separate `Hotel` persistence is an explicit migration task, not an implicit employment-data import.
- Any intentional legacy employment data loss should be reflected in code comments, release notes, or schema notes so future maintainers understand it was deliberate.

## 24. Invariants

- Existing `IJobListing`, `IActiveJob`, job-finding cell, payroll/coffer, and `job` command systems are not dependencies of the new employment-host model.
- Every `IEmploymentHost` has a reference to a persisted host `IBoard`, a task board, a manager-goal board, and an operational register.
- Every active employee has exactly one active contract for a given employer/role combination unless the design explicitly allows multiple positions.
- Employment status remains simple: active, suspended, or ended.
- No manager action succeeds without authority.
- No manager goal creates work that the assigned manager lacks authority to create.
- No scheduled rule spawns work unless its conditions are satisfied.
- No active task spends employer money without a payment authorisation.
- No financial task completes without canonical financial evidence in the owning subsystem and operational register correlation where appropriate.
- No employment/task/manager-goal/board state transition that matters operationally occurs without a register entry.
- Scheduled task rules must be idempotent and must not spawn unlimited duplicate active tasks.
- Action plans are composed from action steps; end-to-end workflows should not become isolated one-off task types unless there is a strong host-specific reason.
- An NPC cannot accept an employment offer below its reservation wage unless explicitly configured to allow it.
- Firing/termination preserves new-system historical records.
- Legacy employment data preservation is not required.

## 25. Testing and validation

Minimum tests for the first implementation slice:

- `IEmploymentHost` implementations or adapters exist for shops, auction houses, arenas, banks, stables, and hotels.
- `IHotel`/`Hotel` exists as a separate persisted economy host linked to properties for ownership, location, and access control.
- The new model does not require existing `IJobListing`, `IActiveJob`, job-finding cell, payroll/coffer, or `job` command systems.
- Old worlds or fixtures with obsolete employment data load without requiring employment-data migration.
- Hire/fire operations create, activate, suspend, and end contracts correctly.
- Employment status does not include probationary state.
- Manager authority checks permit and deny the right actions.
- Employment openings validate requirements, pay, schedule, role, duration, and application limits.
- NPC candidate matching filters by skills, knowledges, AI capabilities, availability, pathing if available, and reservation wage.
- Payment method selection handles bank account, specified account, cash fallback, and payment failure/liability.
- Every `IEmploymentHost` exposes a persisted `IBoard` reference that employees can view/post to according to permissions without a physical board item reference.
- A write-board-post action step creates a board post and operational register entry.
- Scheduled task rule evaluation composes condition types and spawns an active task exactly once per trigger/cooldown window.
- Action plans can contain multiple action steps and preserve step state.
- Dispatcher eligibility blocks impossible tasks with useful reasons.
- Purchase, deposit, withdraw, store-account-payment, craft-trigger, command-execution, inventory retrieval/delivery, and board-post action steps create required ledger/register records.
- Manager goals can create active tasks or scheduled rules only when the manager has authority.
- Existing shop/auction/arena/bank/stable/hotel management commands still compile and either work directly or clearly route to the new service.

Recommended integration scenario:

1. Create a shop with a manager and one NPC employee.
2. Post an employment opening requiring commodity purchase capability.
3. Have a qualifying NPC apply and be hired.
4. Give the shop a host board.
5. Set a scheduled rule: if butter stock is below 5 kg, run an action plan that buys 10 kg and places it in the stock room.
6. Trigger the stock condition.
7. Verify an active task is created, an eligible employee is assigned, the purchase is authorised, the item is moved, a board post can be written, and required financial records plus operational register entries exist.
8. Add a manager goal to maintain stock levels and verify the manager AI creates equivalent operational work through authorised services rather than bypassing permissions.

## 26. Historical delivery ledger

This is the dated implementation ledger. The supported restart contract at the start of this guide overrides any broader durability wording in this historical ledger.

Last reviewed against the implementation on 2026-07-01.

### Completed

- Added the neutral `IEmploymentHost` contract and shared employment domain types for host type, roles, status, manager authority, contracts, compensation, work schedules, duration, payment methods, job openings, applications, host ledgers, and operational registers.
- Added common in-engine host state services for hire/fire, active/simple employment status, delegated authority checks, job-opening creation, NPC candidate matching, reservation-wage rejection, payment-method selection, host `IBoard` access, employment register entries, and business ledger entries.
- Added composable task-dispatch shells: manual, time-window, stock-threshold, and account-balance conditions; action plans; active task step state; scheduled task rules with idempotency/cooldown; dispatcher eligibility/blocking; and initial purchase, movement/delivery, craft-trigger, command, bank deposit, bank withdrawal, store-account payment, board-post, item retrieval, commodity retrieval, and item delivery action steps.
- Added manager-goal board support with delegated-authority enforcement and task creation through the shared task board rather than bypassing host permissions.
- Adopted the minimum host families as employment hosts: shops, auction houses, combat arenas, banks, stables, hotels, and clans. Shops, auction houses, arenas, banks, and stables expose lazy host shells; hotels now have a separate `IHotel` / `Hotel` runtime entity linked to an `IProperty`; clans use the clan entity itself as an organisation host for headquarters-style employment.
- Added clan employment host support. Clan work locations are the distinct cells from any property where the clan holds any ownership share, plus the admin-managed `clan hall <clan>` cell list for non-property workplaces. Clan employment finance uses the clan bank account currency when present, otherwise an existing contract compensation currency where available; paid authoring flows that need a currency block if neither exists, and supported clan cash movement uses `VirtualCashLedger` with the clan bank account as optional backing.
- Employment-host purchases, physical floats, completed crafts, and failed-craft salvage now carry the employer's durable item ownership reference rather than the assigned employee's. Host-controlled private-property cells admit every active employee role and timed permit holder; managers and proprietors can grant those permits and assign possessed items to their host.
- Added normalized EF persistence for the employment spine: host state keyed by host type/id, persisted host-board reference, contracts, openings, opening requirements, applications, action plans, action steps, scheduled rules, task conditions, active tasks, step states, manager goals, operational register rows, and employment ledger rows. Existing hosts lazily create an empty persisted employment state and a staff `IBoard` on first access.
- Wired shop, auction-house, arena, bank, stable, and hotel shells through the production employment persistence store while preserving the in-memory constructor path for isolated tests.
- Added a persisted `Hotels` root table linked one-to-one to properties. `Property.Hotel` now lazily creates/loads the durable hotel entity.
- Normalized hotel persistence beyond the root row. Hotel rooms, room-key assignments, furnishings, active rentals, patron balances, banned patrons, and lost-property bundles now persist through dedicated EF tables; the unpublished `Property.HotelDefinition` / `Hotels.HotelDefinition` XML compatibility path has been removed.
- Added the first player-facing `employment` command adapter for persisted host state inspection and authorised host-board posting across shops, auction houses, arenas, banks, stables, and hotels without replacing legacy host-specific staff commands.
- Added the second command-adapter slice for authority-checked creation of NPC-facing employment openings. Task, scheduled-rule, and manager-goal creation remain routed through the employment-host dispatcher/goal services rather than through the host `IBoard`; the board command remains a secondary employee communication surface.
- Added host-command shorthand for employment-only subcommands on the existing shop, auction, arena, bank, stable, and room-rental command surfaces, resolving the current local host and preserving legacy host-specific subcommands where names already collide. The employment financial-audit view uses the explicit `employmentledger`/`empledger` command name rather than `ledger` so existing shop, stable, and hotel cash-ledger commands remain unambiguous.
- Added first testable non-financial inventory action steps: get items by item prototype id from source locations, get items by tag from source locations, get commodity weight by material/tag/characteristics from source locations, and deliver carried task items to a destination or destination container tag. Dispatcher assignment now checks the next executable step rather than requiring later dependent steps to be executable before earlier collection steps run.
- Added permanent-shop stock movement bridges: authorised managers can create stockroom-to-shopfront restock movement tasks from existing stocked merchandise, and explicit cross-shop stock-transfer tasks from a source permanent-shop stockroom to a target permanent-shop destination. These bridges use real shop stockroom/shopfront/display-container resolution, physical cell/container movement through the employment action context, native stock disposal/addition paths for cross-shop retagging, and paired employment register evidence. They enforce both `AssignTasks` and `ManageDeliveryRoutes` authority and do not use host-board posts as the task carrier.
- Added manager-controlled application decisions: authorised managers can accept pending applications into active contracts using the opening's role, compensation, schedule, duration, payment method, and authority, or reject applications with a reason. These paths update persisted application state, reject closed/full/stale-revision applications, re-evaluate in-memory candidate profiles, enforce active occupied-position capacity, honour administrator authority, and write application plus hire register entries.
- Added drafted active-task authoring commands on the shared `employment` command and all host shorthand aliases. Manager-owned drafts are transient actor effects; managers add composable retrieval/delivery steps, review required authority and AI capabilities with descriptive step text, can inspect supported action syntax through `tasks actions`, and finalise through `IEmploymentTaskBoard.CreateActiveTask` so plan authority is rechecked and persistence/register entries happen only at finalise.
- Added action-step location hints for movement/delivery, command, prototype-id retrieval, tag retrieval, commodity retrieval, and item delivery steps. These hints are consumed by worker AI and keep active tasks on the internal task board, separate from host staff-board communication.
- Added `EmploymentWorkerAI`, a pathing AI that can scan adopted employment hosts for matching NPC openings, respect currency-bound reservation wage/payment/capability/host-type/path filters, submit applications without auto-hiring, path employed idle workers to their workplace, claim eligible pending tasks through `EmploymentTaskDispatcher`, and advance retrieval/delivery steps while retaining transient per-NPC task context. Newly-authored worker AIs default to closing doors behind them.
- Added the first employment payroll-liability and wage-disbursement slices. Periodic paid contracts now accrue durable wage payables with in-game due dates and overdue-day accounting; managers with `ManagePayroll` authority can run payroll evaluation and settle outstanding wage liabilities through `payroll run` and `payroll settle`; cash payables debit backed employer funds into durable claimable payroll escrow and can be claimed by active or former employees through `payroll claim`; employee-bank and specified-bank payables require a destination account in the payable currency and credit it through native bank-account transactions. Settlement writes wage ledger rows and payroll register entries. Hourly rates use explicit schedule windows to calculate guaranteed worked hours within the minimum daily payroll period, with final partial periods still payable when a short engagement ends. Unsettled payables remain after resignation/termination so an employer can settle the matter later and recover payroll reliability even if the employee is no longer actively employed.
- Added implementor payroll debug support: `impdebug payroll [days]` advances payroll accrual for all loaded employment hosts by that many host-local in-game days, and `impdebug payroll claim <character|all>` forces the worker-side payroll-claim evaluation path for loaded `EmploymentWorkerAI` NPCs.
- `EmploymentWorkerAI` now evaluates host payroll while employed, avoids employers whose unresolved host-wide payroll arrears exceed its configured overdue-day tolerance, and resigns with an `UnpaidWages` termination reason only when its own employee-specific arrears reach that tolerance. The AI setting is `MaximumUnpaidOverdueDays`, configured with the builder `arrears <days>` command and persisted in the AI XML definition.
- `EmploymentWorkerAI` now claims ready payroll on the hourly heartbeat rather than the minute task/search tick, and only when the worker is generally able, out of combat, not already moving, not assigned to an active employment task, and physically at the employment host workplace. Claiming uses the same `IEmploymentPayroll.TryClaimPayable` path as the player command, so cash payables enter the world as currency piles and are handled by the normal body inventory get/put logic.
- Worker AI host discovery now treats hotel roots as existing durable hosts only. Passive job-search and task scans do not call `Property.Hotel`, so they cannot lazy-create hotel rows, employment host states, or staff boards for every property; explicit hotel/employment access still performs the compatibility lazy creation path. Hot-path active-host selection uses a single pass over hosts and pending tasks while preserving assigned-work, priority, due-time, creation-time, task-id, and host-name ordering; employment-opening ranking also reuses its path-distance result instead of running reachability and commute pathfinding separately.
- Tightened the live worker loop so employed worker ticks evaluate scheduled task rules and manager goals before looking for pending active tasks. This gives scheduled rules a production path from durable rule to spawned active task to worker assignment. Worker-created host evaluations use a transient cooldown effect to avoid re-evaluating the same host on every tick for the same worker.
- Added employment observability hooks for the live NPC loop: pending NPC applications now echo to physically-present managers, proprietors, and administrators at the employment host, while worker job searches, applications, host evaluations, scheduled-rule/manager-goal evaluation, task assignment, and action-step progress emit `IFuturemud.DebugMessage` traces for administrators in debug mode.
- Added live task-claim diagnostics: `tasks diagnose` reports each active employee's auto-claim blockers, including missing `EmploymentWorkerAI`, disabled tasking, host-filter mismatch, missing AI capabilities, missing delegated authority, or next-step execution failures. Live-added NPC AIs now refresh heartbeat subscriptions immediately so newly attached `EmploymentWorkerAI` instances begin receiving minute ticks without requiring a reload.
- Added detailed active-task and scheduled-rule inspection through `tasks show <#|name>` on the shared employment command and host aliases. Task details now render concrete ordered action steps, including source/destination cells, requested quantities, item prototype descriptions/ids, delivery container targets, step state, required authority, and AI capabilities.
- Worker-facing openings created through the command adapter now grant role-based default execution authority: employee, clerk, courier, stable hand, and hotel worker openings grant `ManageDeliveryRoutes`; crafter openings grant both `ManageCraftRules` and `ManageDeliveryRoutes`; bank tellers grant bank cash deposit/withdrawal execution authority; managers receive day-to-day staff/task/rule/goal/stock/craft/delivery/pricing/board authority but not purchasing, store-account, cash-reserve, or tax authority; proprietors receive all authority. Managers may only create or accept openings whose delegated authority is a subset of authority they personally possess, while administrators bypass that guard.
- Manager-goal authoring now uses the same administrator authority semantics as the rest of employment management: administrators may create goals that require delegated authority even when they do not hold an employment contract for that host.
- Added an employment-system contract termination command (`contracts fire <#>`) for shared host aliases, so managers with `FireEmployees` authority can end persisted employment contracts without falling back to legacy shop/stable employee commands or requiring the employee to be present.
- Corrected job-opening capacity checks to count accepted applications for the specific opening rather than all active contracts with the same role on the host. Multiple openings for the same role can now fill independently, and a rejected application for one full opening does not prevent the worker AI from applying to another compatible opening.
- Application accept/reject commands now resolve the displayed application ID, including optional `#` prefixes, instead of treating the input as the visible row number from the sorted application list.
- Shop, stable, and arena staff-facing status/list displays now render active employment contracts rather than legacy shop/stable employee XML or arena manager rows. Shop and stable staff-management verbs (`employ`, `fire`, `manager`, and `proprietor`) now create, end, or toggle persisted employment contracts through the common employment service; shop clock-in/out commands no longer mutate the legacy register.
- Added post-hire delegated-authority management on the shared employment command and host aliases. Managers with `HireEmployees` authority can view, grant, revoke, or replace contract authority through `contracts delegate <#> ...`/`delegations <#> ...`; non-admin managers may only alter authority they personally possess, administrators bypass those restrictions, changes persist through the employment store, and `AuthorityChanged` register entries are written for auditing.
- Physical worker retrieval now routes through the existing inventory-plan system when collecting real items, so employees can free or juggle hands according to normal inventory rules rather than the employment dispatcher inventing its own hand logic. Multi-item retrieval will bundle bundleable items through the standard pile/bundle item prototype before collection when available, and delivery revalidates that the employee is still carrying task items so failed pickups cannot become phantom deliveries.
- Physical worker delivery now routes through normal inventory operations as well: employees drop carried task items or put them into containers through the body inventory API, while transport-only bundles are emptied at the destination rather than remaining bundled after delivery.
- Worker AI now immediately re-evaluates the next action step after a successful same-location step, so simple collect-and-deliver tasks do not wait for another minute tick unless the next step requires pathing.
- Worker AI task claiming and advancement now also runs from the existing fuzzy five-second NPC heartbeat. The longer minute/hour ticks remain responsible for heavier job search, host scheduled-rule evaluation, arrears checks, and payroll claiming, while active assigned work can resume quickly after movement or a completed step.
- Added active task cancellation on the shared task board and command surface (`tasks cancel <#|name> [reason]`) with delegated `CancelTasks` authority, persistence state updates, debug traces, and `ActiveTaskCancelled` operational register entries.
- Added one-shot active task creation syntax (`tasks create <name> <action> [then <action> ...]`) for managers who want to compose and finalise a simple action plan in a single command while still using the same parser, authority checks, task board, persistence, and register path as drafted tasks.
- Added catalogue-backed manager-goal authoring. `goals types [all|category|type]` documents the initial explicit goal families (`cashfloatlow`, `cashfloathigh`, `taxes`, `accounts`, `craftstock`, `craftmaterials`, `payroll`, `bankbalancelow`, `bankbalancehigh`, `pricemargin`, and `staffing`); managers with delegated `CreateManagerGoals` authority can draft, copy, edit by draft, add goal conditions through the scheduled-condition parser, add rich goal expressions through the scheduled-rule expression parser, add goal action steps through the task-action parser, set priority/cadence/budget/risk/required authority, finalise goals through `IManagerGoalBoard.CreateGoal`, inspect details, cancel goals with `ModifyManagerGoals`, and manually evaluate goals for testing. Existing scheduled-rule condition authority is normalised so manager goals do not require `CreateScheduledRules` merely to use read-only finance conditions, while stock/action authorities still contribute to the final required authority. Payroll, bank-balance, price-margin, and staffing goals can now use executable native action steps.
- Added the employment task action catalogue. `tasks actions [all|category|action]` now exposes grouped action metadata, syntax, catalogue status, required authority, required AI capabilities, payment-authorisation requirements, and financial flags. Existing retrieval/delivery, movement, board-post, command, supplier-selection, purchase, bank deposit/withdrawal, store-account payment, tax payment, shop-float adjustment, physical-float, craft-station, craft-trigger, inspection, price-change, shop stock-transfer, auction lot-listing, auction settlement, auction-claim, arena event-administration, and job-opening administration steps are catalogue-backed; planning/authorisation/report actions (`report`, `authorise`, `reserve`, `release`, `select`, `estimate`, and `route`) are now executable catalogue steps that write operational register entries and durable per-step operational state. The logistics catalogue now includes inventory-plan-backed `load`, `unload`, and `return container` actions plus `vehicle cargo` selection that validates and records accessible cargo spaces without autonomous driving. Supplier-selection steps preview the same native purchase resolver used by real purchases and record cheapest stocked supplier, merchandise, price, and location evidence without spending employer funds. Real shop purchases now call the native shop sale flow using an employer-backed payment method, store-account payments mutate native line-of-credit balances, shop and hotel tax payments use supported native tax paths, supported host bank/virtual-cash movements now use native finance adapters, physical-float steps can issue, return, or settle task-custody cash, craft-station steps validate a craft location/selector, craft-trigger steps start/resume native crafts, take custody of the exact item outputs reported by the native craft, record carried task-custody items as later craft inputs, and fail closed with salvage custody when a native craft component fails, inspection steps record QC notes against task-custody items, price steps mutate exact shop merchandise prices only, sale steps create, modify, or cancel native shop deals without touching market influences, shop stocktake steps call native count/weight stocktake APIs and record discrepancy-review evidence, shop cash-reconciliation steps snapshot native float variance, shop stock-transfer steps call native stock disposal/addition paths and write paired source/target register evidence without financial ledger entries, auction lot-listing steps list carried task-custody items through native auction-house lot records, auction settlement steps complete due lots through native result, commission, payout/refund, and unclaimed-item handling, auction-claim steps move selected unclaimed movable lots into task custody for downstream delivery, arena event-administration steps create, advance, or abort native combat arena events through `ICombatArena` and `IArenaLifecycleService`, bank administration steps cover reserve audit/deposit/withdraw, account credit/status/close, and branch post/courier evidence, stable administration steps record care/stay/account evidence and call native stable fee assessment, hotel administration steps record room/lost-property/patron-balance evidence and call native lost-property expiry checks, deprecated persisted market-price steps quarantine for builder review, job-opening steps create, close, or fully modify `JobOpeningDefinition` state, scheduled-rule lifecycle/evaluation steps pause, resume, cancel, or manually evaluate existing rules through the host task board, active-task administration steps retry, requeue, assign, or cancel existing active tasks through the host task board with custody safeguards, and manager-goal administration steps evaluate, cancel, or reactivate existing manager goals through the goal board with terminal cancellation safeguards. Cross-currency account transfer, parent/consolidated host settlement, autonomous vehicle driving, autonomous animal leading, deeper stable welfare/capacity/feed/account services, deeper hotel room-state/check-in/payment/lost-property release services, load optimisation, persisted station queue/retry scheduling, scheduled-rule create/edit, hard active-task state marking, and manager-goal definition mutation remain deferred until they can call their owning subsystem services with complete resource custody.
- Item-selector purchase steps now resolve concrete stocked items and call the native exact-stock shop sale path (`CanBuyExact` / `BuyExact`) so NPC task purchases buy the selected stock rather than falling back to shop keyword matching. Commodity-selector purchase steps now resolve first-class commodity merchandise and call the native weighted commodity sale path (`CanBuyCommodityWeight` / `BuyCommodityWeight`) so NPCs buy exactly the requested material/tag/characteristic weight where matching commodity stock can be split by the item system. The ordinary player-facing `buy` command also supports commodity merchandise by weight without changing existing item/prototype merchandise purchase semantics.
- Added first-class commodity shop merchandise. Merchandise records now persist a merchandise kind, commodity material, optional commodity tag, optional characteristic payload, and pricing weight; shop list/show surfaces render commodity stock by weight and prices as currency per configured weight; and shop merchandise builder flows can create commodity merchandise with an associated commodity item prototype anchor for existing item creation/splitting systems.
- Historical status at the finance-foundation implementation: active tasks carried runtime `EmploymentTaskProvenance`, creator/authoriser principals, priority, lifecycle timestamps, and an `EmploymentAuthorisationGrant`; `authorise [<amount> for] <description>` contributed authored grant limits at task creation/spawn time and recorded an audit step, but completing that step did not act as managerial approval. `reserve [<amount> for] <description>` created durable reservation references in step operational state after checking host available funds; `release [reservation <id>|all]` cleared matching task reservations. `bankdeposit <amount>` and `bankwithdraw <amount>` were executable for supported employment hosts with a linked native bank account. `transfer <amount> to <bank account id|bankcode:account|alias>` moved same-currency funds between native bank accounts with paired transfer records, employment ledger/register evidence, and transaction/reservation references. `settle <amount> to <host type> <id|name>` moved same-currency backed funds between supported hosts through native virtual-finance records and source/target employment evidence. The finance adapter covered supported shops, stables, hotels, auction houses, combat arenas, and banks; unsupported combinations blocked without partial records. Employment register/ledger rows cross-referenced native movements rather than becoming canonical accounting. Runtime grants carried amount, payment-source and counterparty scopes. Task grant persistence and revocation are now implemented in current source as detailed in [Employment task restart and recovery](Employment_Restart_and_Recovery.md); route-pair scoping and parent-organisation-scoped grants remain deferred.
- Added scheduled-rule authoring and condition-catalogue command support. Managers with delegated `CreateScheduledRules` authority can create transient scheduled-rule drafts, set idempotency keys and cooldowns, add AND-composed manual/time/stock/account conditions, reuse the existing action-step parser for planned work, and finalise through `IEmploymentTaskBoard.CreateScheduledRule` so condition authority and action-plan authority are rechecked. `tasks conditions [all|category|condition]` exposes condition syntax and authority; `tasks rule show`, `diagnose`, `evaluate [manual <key>]`, `pause`, `resume`, and `cancel` make rules inspectable, test-triggerable, temporarily suppressible, resumable, and removable from the shared employment command and all host aliases. Rule status is persisted in the `EmploymentScheduledTaskRules` table, paused rules do not spawn work, and `tasks rule draft copy <rule> [new name]` provides a safe edit-by-copy workflow that reuses the original rule's conditions, action steps, and cooldown while assigning a fresh idempotency key to the draft. Manual triggers are transient evaluation inputs, stock merchandise conditions read real shop merchandise stock where supported, item-count conditions inspect real room/container contents using the shared item selector grammar, commodity-weight conditions sum material/tag/variable-matching commodity weights using compact descriptors such as `Iron|Nails|grade=refined`, shop-account conditions read line-of-credit balances, shop-float conditions inspect permanent shop till currency piles, weather conditions detect newly-started precipitation or wind-level transitions, and account conditions read supported shop cash/bank/available finance state while leaving financial mutation guarded by task grants and reservation checks.
- Added rich scheduled-rule condition expressions. Scheduled rules now support persisted expression trees over numbered draft conditions with `and`, `or`, `not`, parentheses, and fail-closed reusable named predicates. Existing flat rules without expression JSON remain implicit AND rules, including empty-condition rules that are always eligible subject to cooldown/idempotency. The shared employment command now exposes draft expression authoring, predicate list/show/create/copy/cancel, reusable rule templates, expression-aware diagnostics, and a `marketprice` condition for shop merchandise effective/base pricing plus market multiplier/flat checks.
- Added central host operations scheduling. `EmploymentHostOperationsScheduler` is now the host-level entry point for scheduled-rule evaluation, optionally gated manager-goal evaluation, payroll accrual, fixed-term contract lifecycle expiry, and active-task assignment audits, returning countable result summaries for tests and future command/daemon callers. `EmploymentWorkerAI` delegates host-work evaluation to this scheduler instead of directly invoking scheduled-rule and manager-goal boards. `CanManageEmploymentHost` is implicitly required for all `Manager` openings, and worker-driven manager-goal evaluation requires both that capability and an active manager/proprietor contract; scheduled rules and the other maintenance passes retain their ordinary cadence. Host evaluation is now demand-gated: hosts with no live contracts, scheduled rules, evaluable manager goals, or auditable assigned work return before allocating a task context, and worker-triggered evaluations are coalesced once per host/cadence rather than once per employee. The global scheduled-rule pass uses a lazy active-host registry initialised by one batched persisted-key query and maintained when rules are created/cancelled; it therefore avoids both per-host database probes and employment-state creation for hosts with no rules. Scheduler-wide distributed idempotency, stale grant/reservation cleanup, retry/escalation policies, and capability-provider host discovery remain deferred.
- Added durable active-task step operational state for transaction references, selected resources, reservation references, route results, craft job references, loaded assets, operational payloads, and failure diagnostics. Dispatcher step execution now persists successful planning output and failed/blocking diagnostics, and `tasks show` renders that state alongside the concrete step description, authority, capability, and catalogue boundary information.
- Added craft resource reservation custody for employment-dispatched craft work. Native craft scouting now exposes an exact reservation snapshot for input targets and tool targets; craft-station validation persists a station reservation; new craft work writes versioned `craft-v2` step state while continuing to read legacy `craft-v1` state; input, tool, and item-station reservations add non-saving timed no-get effects keyed to the active task correlation; the expiry is controlled by `EmploymentCraftReservationDurationMinutes` with a default of 30 minutes; and reservations are released when a craft completes, an active task completes or fails, or a manager cancels the task.
- Standardised employment task item selectors. Numeric item selectors mean item prototype ids by default; `*<id>` selects a specific live item id; `&<id|name>` selects a verified framework tag; bare text resolves through the normal room/held item targeting path and persists the selected live item. Retrieval, delivery-container, load, unload, and return-container task authoring share this selector vocabulary.
- Grouped the built-in `employment` help and all host alias help surfaces into records, active task, scheduled-rule, and communication/audit sections. The help now advertises `tasks actions` and `tasks conditions` as the canonical discovery commands instead of embedding the full action and condition catalogues in every host command, and all aliases advertise `tasks rule show` for scheduled-rule inspection.
- Added active-task assignment failure hardening. Task boards now audit assigned work when contracts end, workers look for work, task views render, or scheduled rules evaluate. If a worker is fired, killed, placed in stasis, loses required delegated authority, or an assigned NPC loses usable `EmploymentWorkerAI` before taking custody of physical task items, the task is requeued to `Pending` with an `ActiveTaskRequeued` register row. If that failure happens after retrieval/unload steps may have placed real task goods in the worker's custody, the task is suspended as `Blocked` for manager review to avoid silently duplicating or losing physical items. Retrieval, purchase, load/unload, and delivery steps now persist collected, purchased, loaded, carried, and delivered item ids in operational state so reloads, missing-carry contexts, stolen items, destroyed items, or missing task containers block with manager-facing diagnostics rather than completing phantom deliveries.
- Worker AI now treats `Blocked` active tasks as manager-review state rather than runnable work. This prevents repeated task-step attempts and debug spam for structural logistics blockers, such as delivery targets outside the host's assigned work locations, while preserving any real task-item custody for manual recovery.
- Hardened central scheduled-rule host discovery. Passive central scans now check for existing persisted scheduled-rule host state before touching a host task board, enumerate existing hotel roots rather than lazy `Property.Hotel` access, skip hosts without scheduled-rule state, and emit debug diagnostics for skipped, inspected, spawned, or failed host evaluations without creating boards, employment host states, or hotel rows as a side effect of discovery.
- Kept the existing `IJobListing`, `IActiveJob`, job-finding cell, payroll/coffer, and `job` command systems out of the new employment-host contract. Added a separate read-only legacy bridge reporter for migration audits rather than coupling either model to the other.
- Added focused core unit coverage for host adoption, `IJob` independence, hire/fire status, manager permission checks, job openings and candidate matching, reservation wage, payment selection, host-board posting, condition-to-active-task spawning, action-plan step state, dispatcher blocking, manager goals, existing financial record reuse markers, financial ledger entries, operational register entries, persisted host-state/board creation, persisted contract/opening/application/task/goal/audit/payroll round-trip, hotel root and normalized hotel-state persistence, employment command host resolution, outsider/employee visibility, command-service board authority, command-service register entries, persisted command-service host-board use, command-service opening creation, command currency parsing, default opening execution authority, admin authority, subsystem shortcut recognition, application accept/reject, payroll listing/run/settlement, implementor payroll debug accrual/claim forcing, transient task drafts, one-shot task creation, active task cancellation, task assignment audit requeue/block behaviour, no-custody step-boundary worker handoff, detailed task display, task action catalogue display/filter/detail, safe-shell action authoring, deferred action rejection, catalogue-shell persistence and dispatcher eligibility, prototype-id retrieval, tag retrieval, commodity retrieval, delivery-to-container-tag action steps, plan-authority enforcement for active task creation, permanent-shop stockroom restock movement, inventory-plan hand clearing for worker retrieval, regular inventory drop delivery, stale-carried-item delivery blocking, same-tick and five-second worker step advancement, host alias help discoverability, scheduled-rule condition catalogue parsing/evaluation/persistence for item thresholds, commodity weight thresholds, shop account owing, cash-register float, weather transitions, rich scheduled-rule OR/NOT/named-predicate/template/market-price expression behaviour, scheduled-rule pause/resume/copy-draft ergonomics, scheduled-rule administration action behaviour, active-task administration action behaviour, manager-goal administration action behaviour, manager-goal rich-expression behaviour, arena event-administration action behaviour, and `EmploymentWorkerAI` XML/builder/currency/search/workplace-pathing/payroll-arrears/payroll-claim/scheduled-rule/task execution behaviour.

### Deferred

- Existing shop/stable legacy employee XML and existing bank/arena manager lists are not migrated into new contracts in this slice. That is intentional under the legacy data stance, but command adapters may later choose to bootstrap new contracts where useful.
- Additional player/builder command adapters, the fuller payroll reservation/disbursing/failed state machine, persisted attendance/time-record and explicit earning tables, payment-item and employer-float wage disbursement, autonomous vehicle driving, autonomous animal movement, persisted craft station queue/retry policy, automatic craft production-chain planning, scheduled-rule create/edit, hard active-task state marking, manager-goal definition mutation actions, schedule/personality/local-labour candidate preferences, automatic legacy-staff bootstrapping, and deeper real board command integration are deferred. The completed command-adapter, worker-AI, inventory-movement, payroll-liability, wage-disbursement, scheduled-hourly payroll, employee-specific arrears, runtime application revision guards, fixed-term expiry, durable step-state, action-catalogue, logistics, broadened host finance, scheduled-rule authoring, rich scheduled-rule expressions, finance-foundation, runtime task provenance/grants, priority task assignment, priority-aware active-host selection, central host operations scheduling, same-currency account-transfer, same-currency host-settlement, runtime grant source/counterparty scoping, physical-float, exact-stock and weighted-commodity purchase, hotel normalization, craft-progress, craft-resource-reservation, configurable craft-station capacity, no-custody step-boundary task handoff, basic sequential craft-chain custody, failed-craft salvage custody, task-custody inspection, explicit demand/storage batch-planning, task-scoped vehicle assignment, executable stable-animal operations, executable price-change, executable job-opening, task-executable scheduled-rule lifecycle/evaluation, task-executable active-task retry/requeue/assign/cancel, and task-executable manager-goal evaluate/cancel/reactivate, executable shop supplier-selection, shop stocktake, shop cash-reconciliation, shop stock-transfer, auction lot-listing, auction settlement, auction-claim, arena event-administration, bank reserve/account/branch administration, stable care/fee/account, hotel room/lost-property/patron-balance administration, and skill/knowledge/tag candidate-profile matching with normalised offer ranking slices supply read/access views, authorised host-board posting, safe creation and modification of non-financial openings, manager application decisions, drafted retrieval/delivery/planning/finance/craft/price/opening active tasks, central host-level scheduled-rule evaluation, real shop purchase/store-account/tax/float/craft-trigger/price adapters where supported, a first live NPC application/task loop, recoverable overdue-wage reputation pressure, real candidate-profile matching, and read-only legacy/new divergence reporting without replacing legacy host-specific employment commands.

### Current gap map

The foundation is now testable for live NPC employment, scheduled rules, exact-stock and weighted-commodity purchases, physical movement, host finance, native craft progress, expiring craft resource reservations, configurable station capacity, no-custody step-boundary task handoff, basic sequential craft-chain custody, failed-craft salvage custody, task-custody inspection, manager-goal-driven materials replenishment, runtime manager-goal budget/risk policy, runtime manager-goal satisfaction/failure states, runtime manager-goal rich condition expressions, task-executable scheduled-rule lifecycle/evaluation administration, task-executable active-task retry/requeue/assign/cancel administration, task-executable manager-goal evaluate/cancel/reactivate administration, executable shop supplier-selection evidence, executable shop stocktake count/weight evidence, executable shop cash-reconciliation evidence, executable shop stock-transfer evidence, executable auction-house lot listing/settlement/claim evidence, executable arena event-administration evidence, executable bank reserve/account/branch administration evidence, executable stable care/fee/stay/account administration evidence, executable hotel room/lost-property/patron-balance administration evidence, explicit demand/storage batch planning, task-scoped vehicle assignment, capacity-aware vehicle cargo compartment selection, executable stable-animal operations, persisted ordered route plans, auditable multi-stop route batching, task-local load/unload reservation evidence, auditable trip checks for fuel/feed/maintenance/rest policies, and assignment-audit recovery for unavailable workers, vehicles, animals, stables, and recorded destinations. Remaining gaps are narrower and mostly fall into native subsystem closure rather than the original host-shell architecture.

1. **Account transfer and broader finance targets.** Bank deposit/withdrawal, same-currency linked-bank account transfer, same-currency supported-host settlement, store-account payment, tax payment, register float, physical float, weighted commodity purchase, supported host virtual-cash movement, bank wage settlement, cash wage escrow, and task-grant amount/source/counterparty scoping are executable. Versioned task approval persistence and audited revoke/replace/reconciliation paths are implemented in the current source; scoped restart verification and remaining migration/provider limits are recorded in [Employment task restart and recovery](Employment_Restart_and_Recovery.md). Cross-currency account transfer, parent/consolidated host settlement, the fuller wage state machine, persisted attendance/time-record evidence, durable opening revisions/application snapshots/contract origin columns, explicit per-task/commission earnings, employer reliability scoring, payment-item wage settlement, employer-float wage settlement, richer employee-float recovery policies, and route-pair grant scoping still need native service boundaries.
2. **Craft production-chain recovery and capacity polish.** Craft steps now reserve exact input/tool/item-station resources with expiry and cleanup, enforce station capacity through `EmploymentCraftStationReservationCapacity` (default one), start/resume native crafts, adopt outputs, record carried intermediate outputs as later craft inputs, collect the recorded salvage of a failed craft before failing for manager review, and allow no-custody step-boundary handoff from a non-craft worker to a craft-capable worker. Remaining craft work is persisted station queue/retry policy, persisted multi-assignee/custody handoff, automatic chain planning, quality scoring/triage, automatic material supplier/quantity selection, autonomous demand forecasting, and richer recovery workflows for manager-directed salvage, interrupted crafts, and rework planning.
3. **Autonomous vehicles and animals.** Vehicle assignment now records a task-scoped driver/vehicle reservation, cargo selection records the chosen compartment/projection and capacity-checks carried task items through the cargo projection container, stable-animal operations can record lead plans plus call native ride/lodge/return APIs, `tripcheck` records manager-authored fuel/feed/maintenance/rest policy evidence against optional route stops, and active-task assignment audit revalidates completed worker, vehicle, animal, stable, and destination evidence. Autonomous driving, autonomous animal leading movement, route optimisation, automatic load balancing, direct native refuel/feed/repair/rest execution, cross-task cargo holds, richer cargo-space recovery, and richer stable-account/payment handling remain deferred.
4. **Remaining administrative task mutations.** Price changes, shop-deal administration, supplier-selection previews, shop stocktakes, shop cash reconciliation, shop stock-transfer finalisation, auction lot listing/settlement/claim, arena event creation/phase/abort administration, job-opening administration, existing scheduled-rule pause/resume/cancel/evaluate, active-task retry/requeue/assign/cancel, and manager-goal evaluate/cancel/reactivate are task-executable with native service calls and audit evidence. Scheduled-rule create/edit, hard active-task completed/failed marking, and manager-goal definition mutation remain command/service surfaces rather than task-executable actions.
5. **Remaining host-specific native workflows.** Shop supplier-selection, stocktake, cash reconciliation, stock transfer, auction lot listing/settlement/claim, arena event creation/phase/abort, bank reserve/account/branch administration, stable care/fee/stay/account administration, and hotel room/lost-property/patron-balance administration now have task-executable native wrappers. Remaining host-specific work includes bank rollover, account-opening, teller-roster, per-branch vault, and physical cash-custody design; arena competitor intake, purses/prizes, security/crowd control, stable/equipment preparation, medical and cleanup workflows; durable stable welfare/capacity/feed/payment services; and durable hotel room-state/check-in/payment/lost-property release services.
6. **Manager AI autonomy.** Manager-goal boards and catalogue-backed manager-goal authoring exist, including runtime priority, budget, risk-limit, satisfaction, failure-state, and rich-expression policies, and can create operational work through services. There is not yet a broad autonomous manager AI that routinely interprets goals, chooses between purchase/craft/price/account actions, or tunes rules over time.
7. **Candidate profile depth.** Worker matching covers reservation wage, accepted payment methods, host filters, capabilities, pathability, real skill traits, knowledges, derived candidate tags, case-insensitive profile requirements, normalised compensation ranking, overdue-payroll reputation pressure, commute tie-breaking, and simple rejection memory. Schedule availability, accepted-duty preferences, personality modifiers, fatigue/capacity, expected per-task/commission/mixed earnings, richer employer reputation history, training/progression, and local labour-market dynamics are still future slices.
8. **Legacy bridge and command replacement.** Several host aliases now route employment views and selected staff operations through the shared model, and `EmploymentLegacyBridgeReporter` can report loaded legacy/new-model divergence for migration audits. The PC-facing `IJobListing`/`IActiveJob` system, `job` command, job-finding cells, job coffers, automatic legacy-staff bootstrapping, and remaining legacy host-specific behaviours remain separate by design until a convergence design is approved.

### Active milestone

The recommended active milestone is **manager autonomy and administrative-services closure**:

- extend manager-readable diagnostics for no-viable-plan outcomes beyond the current satisfied/failed/reactivation runtime diagnostics;
- implement remaining recursive scheduled-rule create/edit, hard active-task state marking, and manager-goal administrative actions through their owning services with full provenance;
- continue native subsystem closure for cross-currency transfers, parent/consolidated settlements, route-pair scoping, persisted attendance/time-record evidence, remaining wage disbursement forms, remaining bank rollover/teller/vault/cash-custody design, and remaining arena/hotel/stable host-specific workflows.

Container return steps fail closed unless the selected object is a real container already carried in task custody or previously used by that task's load workflow. Reachability inside an assigned work location is not sufficient to let a return step adopt an unrelated world container.

## 27. Outstanding design

The roadmap owns unfinished manager autonomy, parent-organisation accounting, host-specific workflows and durable grant/provenance work. Select a bounded supported slice there; the retired personal-agent continuation command is not a system contract.
