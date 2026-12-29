# Clan Command Surface and Permissions

## Scope

This document describes the intended runtime command architecture for clans after the clan command refactor, with an emphasis on:

- moving player-facing clan operations onto `IClan` / `MudSharp.Community.Clan`;
- keeping `ClanModule` as an intent router instead of a mega-command implementation;
- making administrator short-circuit behaviour explicit; and
- documenting how clan privileges, appointment authority, and vassal control interact.

This document covers runtime command handling, not the full clan builder/edit surface.

The administrator `clan list` reports all membership records in Members. Alive and Active (logout within 30 days) count only members whose character can currently be resolved. Unavailable characters do not crash the listing or get assumed alive/active; each member is resolved once per listing.

## Architectural Split

The clan runtime now follows a thinner command-module pattern:

- `MudSharpCore/Commands/Modules/ClanModule.cs`
  - parses the top-level player intent;
  - resolves the target clan from player-visible scope; and
  - forwards the remaining argument stream to the clan entity.
- `FutureMUDLibrary/Community/IClan.cs`
  - exposes the clan-owned runtime command surface.
- `MudSharpCore/Community/Clan.CommandHandling.cs`
  - contains the concrete clan-owned implementations.
- `MudSharpCore/Community/Clan.Finance.cs`
  - contains clan-owned finance commands for appointment budgets, balance sheets, and payroll history.
- `MudSharpCore/Community/ClanCommandUtilities.cs`
  - contains shared helper logic for appointment-chain authority, election helper selection, term-limit checks, and appointment-capacity calculations.

The goal is that runtime operations which are fundamentally “things a clan does” live with the clan, rather than in a module that must manually re-implement clan rules for every subcommand.

## Clan-Owned Runtime Commands

The following runtime actions are now owned by `IClan` / `Clan`:

- `Show`
- `ShowMembers`
- `DescribeElections`
- `ShowElectionHistory`
- `Nominate`
- `WithdrawNomination`
- `Vote`
- `Appoint`
- `Dismiss`
- `Resign`
- `Recall`
- `ConfirmElection`
- `SubmitControl`
- `ReleaseControl`
- `TransferControl`
- `SetControllingAppointment`
- `AppointExternal`
- `DismissExternal`
- `BudgetCommand`
- `ShowBalanceSheet`
- `ShowPayrollHistory`

This is intentionally focused on operational clan behaviour. Builder-oriented commands that mutate multiple related entities or templates still live in `ClanModule` for now.

## Permission Model

### Administrator short-circuit

Administrators at `PermissionLevel.Admin` are intended to bypass almost all runtime clan permission restrictions.

That short-circuit now consistently applies to:

- clan structure visibility;
- member visibility;
- election viewing;
- direct appointment and dismissal;
- vassal control management; and
- external appointment management.

Admin access is treated as authoritative override rather than just “another privilege flag”.

### Membership privilege checks

Normal clan authority is resolved from `IClanMembership.NetPrivileges`.

`clan remove rank|paygrade|appointment` checks current authority when invoked, even if a clan remains selected in a builder editing effect. Only `PermissionLevel.Admin` or higher bypasses membership checks. Other users require an active, non-archived membership with the corresponding `CanCreateRanks`, `CanCreatePaygrades` or `CanCreateAppointments` privilege; missing membership or revoked privileges deny the removal before target lookup.

Net privileges combine:

- rank privileges; and
- appointment privileges held by that membership.

That means a character can gain runtime clan authority through rank, through appointment, or both.

### Visibility privileges

The command surface distinguishes between:

- `CanViewMembers`
- `CanViewClanOfficeHolders`
- `CanViewClanStructure`
- `CanViewClanStructureEqualRankOrLower`
- `CanViewTreasury`
- `CanCreateBudgets`

The view logic now consistently uses those distinctions so that:

- member rosters do not automatically imply full structure visibility;
- office-holder visibility does not automatically imply financial visibility; and
- lower-trust members can be limited to equal-or-lower-rank visibility when configured.

Budget creation and closure use `CanCreateBudgets`. Reviewing budgets, budget audit rows, balance sheets, and payroll history uses `CanViewTreasury`, which is the clan-level financial-information privilege. Budget drawdown also allows the holder of the budgeted appointment, or a superior appointment in that appointment chain, to draw from that appointment's active budget without granting broad treasury visibility.

### Appointment-chain authority

Elected appointments may opt into dismissal by their exact parent office with `election parentdismiss`. An active holder of that parent office gains dismissal authority without `CanDismiss`, but gains no appointment or confirmation power. Normal elected offices remain protected from general dismissal privileges. See [clan elections](Clan_Elections_and_External_Control.md#parent-dismissal-and-recall).

`clan recall <person> <clan> <appointment>` starts an opt-in removal ballot. Active clan membership and a separate boolean initiation prog are required. `clan vote <recall id> yes|no` uses a separate numeric recall-vote prog; ordinary election vote eligibility and administrator overrides do not confer recall participation. A successful recall still requires any configured election confirmation before removing the holder.

Some clan actions are intentionally not pure privilege-flag checks.

For appointment hierarchies, authority can also flow through the parent appointment chain. This is used for cases where a role may manage subordinate offices even if the actor does not hold a broad clan-management privilege.

Appointment editing rejects a parent that is the appointment itself, one of its descendants, or part of an already cyclic ancestor chain. Authority checks stop on repeated appointments even when historical data contains a loop. Clearing a parent remains available to repair such data. Both the parent appointment and the minimum rank required to appoint are persisted, including when either restriction is cleared.

The shared helper is:

- `ClanCommandUtilities.HoldsOrControlsAppointment`

That rule is used in places such as:

- direct appointment to subordinate positions;
- direct dismissal from subordinate positions; and
- appointment creation/edit flows that are restricted to “under own” authority.

Appointment budget drawdowns also use the appointment-chain helper, so a character who holds or controls the budgeted office can draw from that budget without needing broad budget-creation authority.

## Runtime Finance Commands

### Appointment budgets

`clan budget <clan> list`

`clan budget <clan> view <budget>`

`clan budget <clan> audit [<budget>]`

`clan budget <clan> create <appointment> <amount> "<interval>" <name>`

`clan budget <clan> draw <budget> <amount> <reason>`

`clan budget <clan> close <budget>`

Appointment budgets are recurring-period allowances backed by the clan's default bank account. Each budget stores its recurring interval, current period window, period drawdown, and drawdown audit rows. Period windows roll forward lazily when the budget is reviewed or used; a new period resets the tracked drawdown while preserving historical transactions.

Creating or closing a budget requires `CanCreateBudgets`. Drawing from a budget requires administrator authority, `CanCreateBudgets`, or appointment-chain authority over the assigned appointment. A successful drawdown withdraws from the clan bank account, issues a currency pile to the actor, and records the actor, amount, period window, bank balance after withdrawal, and audit reason.

Budget names are limited to 200 characters and drawdown audit reasons to 1000 characters. Oversized direct inputs are rejected with an explanation before rolling the budget period, debiting funds, or issuing cash. When a draw uses bank funds, its generated withdrawal description is truncated at a whole Unicode text-element boundary to fit 255 characters; the clan drawdown record preserves the full audit reason.

### Balance sheet

`clan balance <clan>`

`clan balance sheet <clan>`

The balance sheet is gated by `CanViewTreasury`. It summarises clan-owned bank accounts, property value and lease revenue, leased-property commitments, shop current-period gross and net results, shop cash and bank balances, controlled economic-zone revenues, payroll commitments, budget commitments, budget remaining, and backpay liability.

### Payroll history

`clan payroll <clan>`

`clan payroll <clan> member <who>`

`clan payroll <clan> rank <rank>`

`clan payroll <clan> appointment <appointment>`

Payroll history requires `CanViewTreasury`. It records nonzero payday accruals, manual backpay adjustments and pay collection events. A zero-paying grade or appointment still applies the backpay cap. Earlier zero entries remain visible. The member, rank and appointment filters apply to both the all-time totals and the latest 50 matching entries.

`wagebill <clan>` shows an approved household payroll, protected funds, arrears and the projected shortfall to active members with `CanViewTreasury` and to administrators. Personal balances, receipts and amendments require the administrator-only `wagegroup` command. Financial amendments require senior administrator authority. See [NPC wage setup](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#fund-purchases-from-npc-wages).

The `payday` command includes positive balances for the actor's former service and for current members who have no recurring grade. Neither case advertises a future salary. A former member can collect at the ordinary counter without regaining membership or authority. The paymaster callback runs after a successful payment, once for each paid clan. A supplement it awards remains due for a later collection. A rejected or unfunded claim never fires the callback for that clan.

### Clan hall cells

`clan hall <clan>`

Administrators can toggle their current cell as a clan hall cell. Hall cells are non-property workplaces for the unified clan employment host; clan-owned property cells are included automatically when the clan has any ownership share in the property. Clan hall cells are listed in administrator clan views alongside treasury and administration cells.

## External Control Permissions

External clan control has two distinct authority models:

- clan-level control via `CanManageClanVassals`; or
- appointment-level control via a configured controlling appointment in the liege clan.

If a control relationship has a controlling appointment configured, characters who hold that liege appointment are treated as authorised to manage the controlled vassal appointment, even without the broad vassal-management privilege.

This is the core support for relationships such as:

- a mayor appointing a chief of police in another clan;
- a king appointing a duke or governor in a subordinate domain clan; or
- a parent religious or military office appointing a subordinate office across organisational boundaries.

## Runtime Commands for External Control

### Submit

`clan submit <clan> <position> <new liege> [<liege appointment>] [<max appointees>]`

Creates an external-control relationship from the vassal clan to the liege clan.

If a liege appointment is supplied, the control becomes appointment-scoped rather than only clan-scoped.

### Vassal control

`clan vassal control <clan> <position> <liege appointment|none> [<liege clan>]`

Sets or clears the controlling appointment on an existing external-control relationship.

This command is important because the runtime data model already supported controlling appointments, but the command surface previously did not expose a robust way to author or change them.

### Vassal appoint / dismiss

`clan vassal appoint <who> <clan> <position> [<liege clan>]`

`clan vassal dismiss <who> <clan> <position> [<liege clan>]`

These commands operate through the external-control relationship and obey either:

- broad vassal-management authority; or
- the configured controlling appointment.

## Known Boundaries

The refactor does not yet move the full clan builder/edit surface onto `IClan`. In particular, commands that are primarily administrative authoring tools still remain in `ClanModule`.

That is intentional for now. The priority of this pass was:

- operational runtime correctness;
- permission consistency;
- election and external-control reliability; and
- reducing the amount of duplicated runtime rule logic in `ClanModule`.

## Election confirmation and resignation

`clan election confirm|veto <id>` routes the decision to the election's owning clan. Only an active holder of the configured confirming appointment (which may belong to another clan), or an administrator, can decide the whole result. External confirmation visibility is restricted to the offices that actor oversees. This does not grant ordinary clan privileges or electoral participation.

`clan resign <clan> <appointment>` routes to the clan and enforces the appointment's resignation flag and employment restriction, then uses the shared dismissal/vacancy path. `clan appoint` and `clan dismiss` also accept the configured confirmation authority across clans when discretionary appointment is enabled. Builder settings, indefinite tenure and the pending/veto lifecycle are detailed in [Clan Elections and External Control](Clan_Elections_and_External_Control.md).

Only a current job that supplied the appointment blocks ordinary resignation, dismissal and recall. A pre-existing office, a new elected term and a separate appointment after dismissal retain their own rules. Ending a job releases its grants once the last supporting job ends. It preserves a membership needed by an independently held office.

Local `clan dismiss` cannot remove an externally appointed holder; an authorised liege must use `clan vassal dismiss`. Non-administrators cannot dismiss themselves through either route: use `clan resign`, which enforces `CanResign` and employment restrictions. Administrators retain their dismissal override.

A successful recall of an externally appointed holder requires liege approval as well as any configured election confirmation office. Use `clan election confirm|veto <id>`; partial approvals survive save/reload. Liege authorities can discover their recall ballots through `clan elections` and login reminders, and inspect pending approvals with `clan election view <id>`. This grants no electoral participation or direct dismissal authority.

## Optional forms of address

Rank and appointment editing include `address` rules, with the same creation/editing permissions and parent-office restrictions as their existing fields. Empty rules permit fallback; `address none` explicitly suppresses it. `address list` describes rule order, relations, public/member audience, predicate IDs and stable rule IDs. Appointments additionally support `address priority <integer>`; this is presentation precedence and grants no authority.

`clan set addresslook` requires clan-detail editing permission and toggles that clan's shared-clan look hint. `clan address <clan> <speaker|none> <subject> [hidden]` is an administrator-only local-character resolution preview; `hidden` is an explicit diagnostic disclosure override. NPC-facing text getters have no such override. The global wording is edited through `editstaticstring ClanFormOfAddressLookFormat`.

See [Clan forms of address](Clan_Forms_of_Address.md) for commands, nullable-speaker behavior, conditional signatures and template-copy semantics.

## Municipal roster protection

Clans managed by an enabled municipal council charter use the municipal application and commission procedures. Generic roster changes, external control, recall and resignation are guarded for these clans. Chair elections continue through the native election commands with seated-councillor eligibility. The municipal command records applications and reasons, supports one independent review, and applies the relevant authority and location checks. See the [municipal council guide](../Builder%20Guides/Municipal_Council_Builder_Guide.md).
