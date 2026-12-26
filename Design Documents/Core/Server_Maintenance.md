# Server maintenance and cleanup review

A founder controls the engine's built-in maintenance with `maintenance`. Use the command in the MUD. The server owns the schedule, selection, permission checks, execution and receipts. There is no external runner. Each job exposes one bounded pass. A scan can take many passes.

## Operating the service

Start by inspecting the policy and the next page. A preview leaves the cursor, configuration and affected records unchanged. It is a point-in-time check. The execution pass repeats its eligibility checks against current state. A preview never reserves candidates for deletion.

```text
maintenance
maintenance show ordinarynpcs
maintenance preview ordinarynpcs
maintenance preview corpses
maintenance run orphans
maintenance report orphans
maintenance history orphans
```

A founder account and an acting character with Founder permission are both required. For a destructive pass or a change to a schedule, type `accept maintenance` or `decline maintenance` within two minutes. Acceptance checks the account, permission, running service and exact revisions again. A competing change or automatic pass invalidates the proposal. A single report-only `orphans` pass needs no confirmation. A backlog always requires confirmation.

For example, to run a daily orphan report at 03:30 UTC, do the following.

```text
maintenance schedule orphans 1d 03:30
accept maintenance
maintenance show orphans
```

To run one page of corpse cleanup now, review its effect and stop automatic runs afterwards, use the following commands. A manual pass works when the schedule is already off.

```text
maintenance preview corpses
maintenance run corpses
accept maintenance
maintenance history corpses
maintenance disable corpses
accept maintenance
```

| Command | Behaviour |
| --- | --- |
| `maintenance list` or `maintenance` | Show all sixteen tasks, intervals, adjustable retention windows, due times, state and last finish in UTC. |
| `maintenance show <task>` | Show scope, built-in and selected intervals, configuring account, cursor, last initiator and latest result. |
| `maintenance history <task>` | Show up to ten recent results, newest first, with UTC start, elapsed time, outcome and account or automatic origin. Complete empty orphan pages do not displace findings. The latest page remains visible in `show`. |
| `maintenance preview <task>` | Show the next proposed work. Economy reports policy and previous checks. Spell NPCs require additional native checks on execution. |
| `maintenance run <task>` | Request a single pass. A database worker can finish on a later heartbeat. Check `show` for completion. |
| `maintenance backlog <task> [passes]` | Start one bounded sweep from the current position. Check progress and the last stop reason in `show`. |
| `maintenance cancel <task>` | Stop starting backlog passes. A running pass may still commit. |
| `maintenance report orphans [page]` | Read 50 candidate IDs per page from the current session. |
| `maintenance schedule <task> <interval> [HH:mm]` | Accept one whole number with `m`, `h` or `d`, between one minute and 365 days inclusive. The first run is one interval from acceptance or the next occurrence of the given 24-hour UTC time. |
| `maintenance retain <task> <days\|default> [minimum]` | Keep 1 to 36,500 whole real days. An optional `d` suffix is accepted. Only `shopperlogs` accepts a row minimum (0 to 1,000). |
| `maintenance hold <task> <account ID>` | Protect the account in `playerlogs` or `npclogs`. |
| `maintenance release <task> <account ID>` | End the hold in the specified command log. |
| `maintenance disable <task>` | Stop automatic runs and keep the scan position. This does not undo completed work. |
| `maintenance reset <task>` | Restore the built-in interval and its adaptive behaviour. Keep the cursor and results. For a stock-off task this switches off automatic work. |

All durations in the schedule are real time. An explicit interval replaces any built-in fast catch-up or idle delay. A custom daily schedule therefore processes **one batch a day**, even with a backlog. A missed sequence becomes one due pass, then the schedule advances to the next future interval without replaying every missed slot. A manual pass can satisfy an already due run. It leaves a future custom due time in place.

## Clearing a backlog

Use a one-off [backlog](../../MudSharpCore/Framework/Scheduling/ServerMaintenanceService.Backlog.cs) to handle an initial accumulation or finish a sweep after changing a policy. Check the next pass and any holds first. For example, these commands authorise at most 100 passes over expired player commands.

```text
maintenance preview playerlogs
maintenance backlog playerlogs 100
accept maintenance
maintenance show playerlogs
```

The first pass starts on confirmation. Later passes share the engine's one-second heartbeat with normal scheduled work. Only one pass runs at a time. A due task gets a turn between backlog passes. A worker can need a later heartbeat to complete its receipt. Database load and world checks affect elapsed time. This mode keeps each task's batch limits, schedule, retention and holds. It works when the schedule is off. A pass can satisfy a due interval.

The optional pass limit is a whole number from 1 to 10,000 and defaults to 10,000. No new backlog pass starts after two hours. A started pass can finish beyond the deadline. A partial result, failure, uncertain write, shutdown or `maintenance cancel playerlogs` stops further backlog starts. The normal schedule still applies. Cancel first and wait for any running pass to finish before changing this task's settings or adding a hold. After a failed or interrupted pass, inspect the result and confirm a single pass or review the schedule before requesting another backlog.

Progress is measured in committed pass receipts. Each pass records the initiating account and applies the checks afresh. A restart preserves the last durable cursor and receipts but ends the one-off permission. A later backlog continues at that cursor. No backlog loops back to revisit earlier protected rows. New claims and rows can change during the scan. Reaching the end means the sweep finished, even if some records must stay.

A page full of protected commands still advances. A backlog revisits a shopper or auction house after a full batch. Ordinary individual and scheduled passes rotate to the next owner so a busy one cannot block the rest. Legacy hospital indexing continues into request inspection. A queue without a cursor can request another batch, including a final empty check. The economy job stops on any failed queue and reports the other queues' outcomes.

## Task catalogue

| Key | Initial automatic schedule | Work per pass and protection |
| --- | --- | --- |
| `economy` | Due on first startup, then one minute while busy, one hour when quiet | One transaction per queue for journal, snapshots, bank, shop and virtual cash. Up to 500 rows per queue or eight snapshot headers. The existing `economy config retention` policy controls the horizons. |
| `periods` | Off | Remove up to 100 excess closed periods across economic zones. Normal period close continues to trim inside its own transaction, even if this extra schedule is off. |
| `tracks` | Hourly | Remove up to 500 tracks above `MaximumTrackCount`. The built-in schedule continues on the next heartbeat while making progress. Pending registrations wait. Weather and room decay continue locally. |
| `visits` | Due on first startup, then daily | Remove up to 500 closed player room visits ending at or before the 30-real-day cutoff. Protect open visits and visits overlapping the cutoff. |
| `discord` | Due on first startup, then daily | Redact up to 500 requests created more than 30 real days ago. Retain replay protection and expire outstanding confirmations. |
| `corpses` | Off | Inspect up to 100 saved corpse IDs and do at most five detailed checks against loaded remains. After the first detailed check, stop starting new ones when 150 ms has elapsed. Verify the physical owner, item, custody and destination. |
| `deadnpcs` | Off | Inspect up to 100 dead NPCs for proven spell ownership. Attempt at most one native archive. This cannot retire an ordinary NPC. |
| `ordinarynpcs` | Off | Inspect up to 100 eligible deaths beyond the grace period. Attempt at most one complete reference check and disposition. Existing populations are affected if enabled. |
| `orphans` | Off | Check up to 500 consecutive item IDs and advance past the full page. Sample up to 20 matches in the receipt and publish every candidate in the report. No deletion or quarantine. |

On a new writable world the service creates the built-in active schedules. After that the persistent next-run time governs restarts. The stock visits and Discord jobs continue with another batch on the next available heartbeat if the previous batch was full. Finishing a paged scan resets its cursor to zero. Holds and records below the cursor are reconsidered on a later sweep. A low number of removals may mean a high number of protected records.

## Retention settings and consequences

The seven [history tasks](../../MudSharpCore/Framework/Scheduling/ServerMaintenanceJobs.Retention.cs) below start **off** on both new and upgraded worlds. A day means 24 real hours. The cutoff is strict. A row or file exactly as old as the selected window stays until a later pass. The window controls eligibility. Running or scheduling the task is a separate decision. Increasing the window or switching the task off cannot restore anything already removed.

| Key | Initial window | One pass |
| --- | ---: | --- |
| `shopperlogs` | 90 days | Up to 500 diagnostics across ten shoppers. Keep at least the latest 50 entries per shopper by default. |
| `playerlogs` | 365 days | Up to 500 expired player commands outside this task's holds, oldest first. |
| `npclogs` | 90 days | Up to 500 expired NPC commands outside this task's holds, oldest first. |
| `logfiles` | 90 days | Inspect up to 25 registered closed logs and verify up to 256 MiB. |
| `auctions` | 365 days | One house, up to 100 reconciled results and up to 100 obsolete estate markers. |
| `restaurants` | 180 days | Up to 25 distinct bill numbers, 100 orders and 500 payment or produced-item rows. |
| `hospitals` | 365 days | Up to 50 old service requests, including eligible private booking tasks. Legacy indexing uses separate passes. |

For example, the following sets the shopper horizon to 120 days and keeps at least 100 entries per shopper. Check the preview and the first manual result before enabling automatic work.

```text
maintenance retain shopperlogs 120d 100
accept maintenance
maintenance preview shopperlogs
maintenance run shopperlogs
accept maintenance
maintenance history shopperlogs
maintenance schedule shopperlogs 1d 03:30
accept maintenance
```

Use `maintenance retain shopperlogs default` to restore both the built-in window and the minimum. Supplying only a new age keeps the existing minimum. A change to the window or to an account hold never enables the job, changes its next run or acknowledges an interrupted operation. Changing retention or holds restarts that task's scan from the beginning so newly eligible older rows receive attention. A schedule reset keeps the retention settings and scan position. The existing economy, financial period and death-grace policies still use their own controls.

### Shopper and staff investigations

The [shopper log](../../MudSharpCore/Economy/Shoppers/ShopperBase.cs) records diagnostic decisions. Its newest `noshop` and `skipped` entries per shopper survive even with a zero minimum. The minimum is counted across all ages. Equal timestamps use row ID as the tie-breaker. Neither sales nor statements are removed by this job.

Put an investigation hold in place **before** enabling the relevant [command log](../../MudSharpCore/Logging/LogManager.cs) job. A hold protects a match on either the account recorded with the command or the current account of the character. A hold in one log does not protect the other. Repeat the command for each required log. Use up to 500 account IDs per log and inspect the saved list with `show`.

With holds, one pass checks the next 1,000 expired commands plus one lookahead key, starting at the oldest time and using the ID to break ties. It can remove up to 500. When all checked records are protected, the scan still moves forward. A missing continuation record restarts the scan safely. The pass rechecks both account identities and the cutoff in the deletion query.

```text
maintenance hold playerlogs 42
accept maintenance
maintenance show playerlogs
maintenance retain playerlogs 365d
accept maintenance
maintenance preview playerlogs
```

Use `maintenance release playerlogs 42` to make that account's expired rows eligible again. Restoring the default retention window preserves holds. A hold does not stop an already executing batch. Disable the job while establishing an investigation policy and retain any independent evidence needed for disputes. **Every expired command outside holds can disappear from staff searches**, including the last command identifying a dead NPC. The ordinary NPC job can then delete an otherwise clear Delete-policy NPC. The cleanup does not leave command text in maintenance history.

### Closed engine logs

[Console](../../MudSharpCore/Server/FutureMUDConsoleWriter.cs), [exception](../../MudSharpCore/Server/ExceptionReporter.cs), [skill](../../MudSharpCore/Logging/CustomSkillLogger.cs) and [healing](../../MudSharpCore/Logging/HealingLogger.cs) writers create unique new files. Continuous writers rotate at a line boundary after 16,777,216 characters. A clean close records identity, timestamps, size and a streaming content digest in `.futuremud-closed-logs` beneath the server working directory. A crash before registration, an older filename, a custom log destination or an unrelated file never grants permission to delete. The age starts at close, and the last write must also be older than the window.

The [registry](../../MudSharpCore/Logging/RegisteredLogFile.cs) indexes receipt names on startup and receives new registrations when writers close. Preview checks metadata only. The worker moves the candidate without overwrite into the private registry, verifies the claimed contents there, then removes that file and its receipt. A later pass can resume a staged verification after a crash. A failed verification tries to restore the file without overwriting a replacement. An occupied original name can leave a `.checking` file for staff inspection. Keep the working directory and registry under exclusive administrative control. Receipts are not a security boundary against someone who can write both files. Keep them together when restoring a backup.

Busy, changed, oversized, invalid or linked files stay. A single exceptionally long line or report above 256 MiB needs manual review. A missing original with no staged copy allows removal of its stale receipt. Preview never hashes a backlog on the game thread. The job cannot reclaim unregistered legacy files or force a filesystem or database to shrink.

### Auctions and estate decisions

[Auction results](../../MudSharpCore/Economy/Auctions/AuctionHouse.Maintenance.cs) share a saved XML document with current business. New sales use their own real UTC recording time. Older results start aging at the house's first writable upgraded load. No conversion from game calendars is attempted. An unknown or malformed explicit age is held. One large house can still be expensive because its document must be parsed, compared and saved as a unit.

Active lots, unclaimed goods, relevant bidder refunds and unpaid proceeds protect the affected results. A payment retry can release a new sale only when its queued proceeds are covered. Unproven older unpaid results stay. A changed or incompletely loaded house, divergent saved definition or malformed claim data prevents compaction. Eligible result elements are removed by position in one transaction. The live collection changes after commit.

An active estate retains whether an asset had a result at that house and whether one was unsold. This prevents an automatic relist while retaining the existing explicit relist decision. Once the estate is finalised or cancelled the extra marker can expire. The marker has no price, text or buyer detail. Removed results cannot be inspected later to reconstruct prices or disputes.

### Restaurant bills and refunds

[Restaurant history](../../MudSharpCore/Economy/Shops/Restaurant.Maintenance.cs) expires whole closed table bills or individual terminal takeaway orders. The same numeric ID can describe a table and an unrelated takeaway. Both are considered before moving the cursor. Large bills that cannot fit a pass stay intact. A payment, refund, delivery, participant change or bill update within the window protects the associated history. Failed orders, open or abandoned tables, unsettled refunds, pending joins, cooking jobs and unreturned serviceware stay.

**When a settled served order is removed, its refund right ends.** A manual pass has the same effect as a scheduled pass. Check the proposed number of paid orders in `maintenance preview restaurants`. Set the window to cover the game's refund and investigation policy before the first run. A customer taking a purchased product is expected. A reusable serving container must be gone or back in that restaurant's registered servingware storage. The pass never deletes physical items, pays a refund, alters revenue or recreates a sale.

### Hospital requests and employment

[Hospital retention](../../MudSharpCore/Economy/Hospitals/Hospital.Maintenance.cs) uses both completion and last update in UTC. A first run can index up to 500 older hospital action steps without deleting any requests. The index uses the request ID from the native step payload and leaves the approval binding unchanged. An unreadable reference halts deletion and needs inspection.

Loaded hospital task boards maintain a per-request lookup. A pass limits its inspection of additional equipment and work dependencies to 4,096 entries in each of the loaded and stored sets. If the limit is exceeded or the board is unfamiliar, the page stays intact and the run reports a partial result. Review those dependencies before trying again.

A settled request and its proven completed, single-use native task and private action plan can be removed in the same transaction. The task must have the correct host, request, approval, step sequence and completed checkpoints. Unresolved or shared work, active employee effects, equipment custody, debt, staged belongings, deferred recovery, invasive device receipts and unsettled donor payment evidence keep their records. A completed donation needs a finished payout workflow. An outstanding original coin pile keeps the receipt. Expiry ends detailed request and task inspection. The employment register, ledgers, patient debt accounts, medical effects and equipment are left alone. See [hospital restart and recovery](../Economy/Employment_Restart_and_Recovery.md#hospital-bookings).

For auction, restaurant and hospital detail only, the deletion transaction marks the relevant character identities as having prior attribution. The [ordinary NPC archive](../../MudSharpCore/Character/CharacterArchiveService.cs) uses this when deciding between archive and irreversible deletion. The marker preserves identity without retaining individual prices, treatment notes or activity details. It does not bypass any physical claim.

## Safety and recovery

[The scheduler](../../MudSharpCore/Framework/Scheduling/ServerMaintenanceService.cs) is a single world-thread subscriber to the second heartbeat. The [job catalogue](../../MudSharpCore/Framework/Scheduling/ServerMaintenanceJobs.cs) accepts no arbitrary commands, SQL, scripts or shell tasks. Pure database work can use a separate session on a worker. Live entities, calendar snapshots and post-commit cache updates stay on the world thread. Only one pass runs at a time. Graceful shutdown waits for pending database work.

A confirmed physical cleanup flushes the world's normal write queue when it reaches a candidate. This makes newly queued claims visible to the independent transaction. An existing transaction, suppressed writes, a reentrant save or outstanding deferred save failures prevent removal. Preview does not flush. A fresh save can therefore change an apparent candidate into a hold.

The [store](../../MudSharpCore/Framework/Scheduling/ServerMaintenanceStore.cs) writes a revision-checked `Running` claim before work starts and a separate completion receipt afterwards. Updating the result, history, cursor and due time is one conditional save. A lost claim prevents the pass. A lost completion reply cannot prove whether the work committed. A run can touch several native transactions, so a failed pass may already have moved equipment or pruned one zone.

- **Succeeded** means the pass finished. Check the result for holds, amounts, skipped claims and the next cursor. It does not promise an empty world or a finished sweep.
- **Partial** means a pass reported an unresolved dependency, such as a failed economic queue or an unreadable employment reference. Inspect the result and server log. Successful queues remain committed. Automatic checking continues on the applicable interval.
- **Failed** or **Interrupted** pauses automatic work on that task. After an interruption, inspect the durable records and live objects, read the server log and preview again. Explicitly run, disable, reset or reschedule only after review. No automatic retry assumes the last attempt rolled back.
- **Uncertain** indicates a storage or concurrent revision problem. Reconcile the stored task, database and engine state before restarting. **Invalid** means inconsistent persisted state or unreadable history needs repair. Neither state can be overridden by accepting another proposal in that process.

Use `debug performance` to check the live cost of maintenance. The time shown in history measures elapsed time including any wait for the next heartbeat. Large physical reference checks can occupy the game thread for longer than its normal slice. Start with off-peak manual passes, watch the results and only then choose an interval. Keep a tested world backup before first enabling irreversible work. Changing a schedule cannot recover removed records.

## Review of existing cleanup routines

### Financial periods, accounting and statements

The [period close path](../../MudSharpCore/Economy/EconomicZone.FinancialClose.cs) has to calculate and commit the new trading period, taxes, reports and expiry together. Moving just the expiry to a later job would leave a window of inconsistent reports. Close and `periods` share the rule for the oldest contiguous prefix. Between closes the current period is extra to the configured count. At close the new successor supplies that extra period. Check the successor-keyed report convention before changing this rule.

The manual option is useful after lowering a zone's retention count. It checks for an active close, save or existing transaction, flushes pending saves, locks the zone row and verifies the current ID, retention, count and exact oldest IDs. Live report caches are released after commit. A negative count or a current period that is not last cannot supply a safe prefix. One zone can commit before a later zone fails. A trim never collects tax or advances time.

The [economic queues](../../MudSharpCore/Economy/Analytics/EconomyAnalyticsService.Retention.cs) have independent locked transactions, summary and deletion in the same commit, open-window checks and post-commit updates. The former private timer is gone. The original horizon defaults are 90 real days of detail, two years of daily data and ten years of monthly data. Unfinished hospital donor payment receipts must remain usable for reconciliation. Increasing retention later cannot recover detail already compacted. Snapshot collection is independent. See [retention workflows](../Economy/Economy_System_Workflows_and_Integration.md#automated-retention).

### Tracks and room visits

[Track trimming](../../MudSharpCore/Movement/Track.cs) previously used a comparison that orders calendars before local dates. One calendar in a multi-calendar world could lose its tracks before older tracks on another calendar. The new common order is increasing persisted track ID. For ordinary native inserts this approximates creation age without converting every date across clocks and calendars. Backfilled, imported or unusually delayed registrations can differ from chronological order. Exact elapsed age would require an independently stored creation timestamp for future tracks. A negative cap fails safely. A zero cap intentionally drains all registered tracks.

[Presence recording](../../MudSharpCore/Character/CharacterRoomPresenceRecorder.cs) previously issued unbounded pruning from startup or movement. A quiet world could stop pruning. The task selects the oldest closed records, then rechecks expiry in the delete. It does not cull current occupants, clip a visit at the cutoff, reconstruct missing history, or infer that an NPC is abandoned.

### Discord operations

[Remote invocation storage](../../MudSharpCore/Discord/DiscordRemoteStore.cs) already had a 30-day privacy horizon. A cleanup that dropped old request IDs could let a retried mutation run again. The job uses indexed expiry state, masks old output and clears arguments, details and confirmations. Reads and subsequent writes also enforce expiry. Turning off automatic work postpones storage cleanup while old details remain hidden. The minimal deduplication records still grow. Any future archive needs a durable replay check across both stores.

### Corpses, equipment and resurrection

The earlier command could remove a dead NPC's external equipment along with a skeleton. A status other than Deceased also included suspended and retired characters. Both are unsafe tests for unattended deletion. The new [corpse pass](../../MudSharpCore/Framework/Scheduling/RemainsMaintenance.cs) requires all the following.

1. The exact loaded final-death corpse resolves to the matching original character and body. A different form, animation, severed part or unresolved owner is protected. No offline player population is loaded to make a preview work.
2. For a dead owner, the stored character must be an accountless, non-admin NPC with native death evidence, the live character must still own this corpse, and both decay records must be skeletal. For an obsolete corpse, the exact active owner must be alive, with death cleared in storage. Living equipment and injuries belong to that owner.
3. The corpse is loose at the recorded room, layer and route position. Carried, contained, preserved, targeted, owned, spell-bound, independently occupied or otherwise protected remains stay. The saved component must match the live prototype and revision. Known item claims, unfinished animation loans and incomplete process checks veto a removal. Check for incoming physical references such as a mission parcel or a tether before dropping equipment and again before removal.
4. The dead body must be empty or its complete equipment graph must pass [native validation](../../MudSharpCore/Body/RemainsEquipment.cs). If one attachment is unsafe, no part of the graph is moved by that attempt.

The [body-to-room transfer](../../MudSharpCore/Body/BodyInventoryEvacuation.cs) preserves nested contents and legal ownership. It requires exact custody in memory and storage, registered IDs, a validated destination and a graph of at most 256 items. It supports ordinary removable gear, native prosthetics, disconnected cannulas, supported unpowered base, organ and trait implants, and lodged items on registered simple, simple organic, robot and healing-simple wounds. A pending cannula connection, powered implant, unknown component rollback, overlapping ownership, extra saved child, cycle, unsupported wound or other unresolved edge holds the whole transfer.

The engine detaches roots, saves the room joins and body changes together, and checks authority after native callbacks and before commit. A failure attempts to restore the exact runtime graph and rolls back the transaction. Compensation failure requires review. A successful transfer commits **before** the final empty-corpse check and native deletion. A later refusal can therefore leave the gear safely on the ground next to retained remains. Inspect both places before retrying. Deleting a final-death proxy leaves the original body's wounds and healing state alone.

### Ordinary and spell-created NPCs

The legacy `impdebug cleanupcorpses` proposal still runs one corpse pass followed by one guarded spell-NPC pass if the first succeeds. It never opts an ordinary population into retirement. The [spell lifecycle](../Magic/Spell_Owned_Lifecycle.md) needs a single eligible lifecycle, exact creation provenance, native death and its revision check. Ambiguous ownership retains the physical graph. The ordinary job excludes spell-owned characters and bodies.

For ordinary NPCs, use `npc set cleanup keep`, `npc set cleanup archive` or `npc set cleanup delete` on a template under design. A published revision cannot change its cleanup policy in place, even when a builder still has it open. Use `npc edit <id>` to open a new revision. Check `npc edit` before submission. The creation revision sets the minimum protection. A currently published revision of the same template can raise it. Keep wins over Archive, and Archive wins over Delete. For example, publishing Archive protects older Variable NPCs whose original setting was Delete. A later Delete cannot weaken an older Keep. With no published revision the original policy applies. Conflicting current revisions, an unknown status or a creation revision that is still a draft, pending or rejected cause a hold. Cloning preserves the setting. See [the NPC builder guide](../Builder%20Guides/NPC_Builder_Guide.md).

| Saved setting | When the graph is clear |
| --- | --- |
| `keep` | Retain both body and identity for possible future use or resurrection. |
| `archive` | Keep the canonical character and a permanent archive with original body ID, display name, descriptions, wound history, timestamp and provenance. Retire the physical graph and NPC registration. This is the Simple default. |
| `delete` | Remove the unreferenced character and its dependent physical state. If surviving history needs attribution, archive instead. This is the Variable default. |

These defaults apply when a recognised old definition has no policy field. An unknown type, missing template, invalid XML, unrecognised value or ambiguous policy keeps the character. **Archive and delete both prevent ordinary resurrection.** An archive preserves historical evidence. It cannot restore a character. Select `keep` for an important character who may return.

The default grace period is 30 real days from the persisted death. A founder can change `DeadNpcMaintenanceGraceDays` through `editstaticconfig DeadNpcMaintenanceGraceDays` and the in-game editor, from 0 through 36,500 whole days. Zero removes the time buffer only. A missing death time, inconsistent death flags or invalid configuration never grants authority. Check `maintenance preview ordinarynpcs` after changing it. The grace period applies to ordinary NPC retirement, independently of skeleton removal.

Both NPC tasks page in character ID order. The [ordinary pass](../../MudSharpCore/Framework/Scheduling/OrdinaryNpcMaintenance.cs) first counts definite holds such as spell ownership, loaded remains, saved effects, severed parts, infection records or possessions. These checks can only keep an NPC. Any proposed retirement still requires all native checks in the current serializable transaction and the live world. Parameterised relationship queries run again on each check. A bounded cache can reuse an exact XML document within a sweep. Resolved owners, reference matches and permission to remove a graph are never cached.

The [ordinary policy checks](../../MudSharpCore/Character/CharacterArchiveService.Ordinary.cs) and [archive transaction](../../MudSharpCore/Character/CharacterArchiveService.cs) separate two questions.

- **Can the physical graph be retired?** Hold active or ambiguous accounts, possessions, remains, body claims, other forms, dependants, guards, groups, effects, unsettled money, work, estates, unfinished magic, active enforcement and incoming physical references. New unclassified foreign keys, malformed known reference payloads or exceeded scan limits stop compaction. Check both loaded and saved evidence. A live actor with unsaved changes stays. Offline inspection does not require logging in an NPC.
- **Can the identity disappear?** Preserve direct attribution such as crime roles and witnesses, character logs, tracks, remembered targets, authorship, third-party wounds, payroll, statements, ledger counterparties, completed magic receipts and economic summaries. A retained identity can have more than one reason to survive. A relationship still needing the physical entity wins over the archive fallback.

The [checks on typed and serialized claims](../../MudSharpCore/Character/CharacterArchiveService.OrdinaryClaims.cs) distinguish live obligations from past transactions.

| Evidence | How the pass handles it |
| --- | --- |
| Bank accounts, property ownership, current tenancies, unreturned bonds, unsettled estate claims, loan obligations or pledged collateral | Keep the physical character. Check typed owners, including successors. A clan sharing the numeric ID of a character is a different owner. |
| Active or unclaimed auction lots, outstanding refunds, pending sale or seller payments | Keep the character. Once settled, a zero refund counter, a completed sale or the former seller's share of a funded mortgage requires identity only. |
| Employment contracts and applications | Keep the character. The current employment loader still resolves the physical person even for earlier contracts or applications. |
| Wages and project pay | Unsettled amounts hold the person. Claimed, settled or waived wages and claimed project payments preserve attribution. |
| Active route, vehicle, stable, patrol or arena links, a dependent track or a memory linked to an instance | Hold the physical graph until the owning feature releases that instance. A historical track or memory naming the identity alone preserves attribution. |
| Chef, server, customer, payer, other historical counterparties or a command queued for logging | Archive to preserve the attribution even when a table lacks a foreign key. |

A disposable character's own bodily damage is local state. Wounds on that body naming an attacker do not, by themselves, cause a permanent archive. A surviving wound naming this NPC as the attacker preserves the NPC's identity. An archive stores the original wound details. Choose `archive` to retain them even when this NPC has no other history. An unresolved wound dependency, equipment, shared hook or mixed owner prevents either removal.

The checks run in a serializable transaction. They verify death, template, exact ownership, relational dependants, native references and known typed XML/JSON channels again before removing the body. Loaded actors are released after commit. Spell archives retain their original lifecycle ID. Ordinary archives have a null lifecycle ID and record template provenance. The down migration refuses to manufacture spell ownership for an ordinary archive.

**Residual judgement.** A bare numeric ID in arbitrary FutureProg source, free text, imported blobs or third-party components cannot reliably be distinguished from an unrelated number. The [reference guard](../../MudSharpCore/Character/PhysicalReferenceGuard.cs) reads known typed contracts and character variables. It does not prove what a future script will expect. Use `keep` when a script needs a physical character and `archive` when an external history needs its identity. Extend the actual reference contract when adding a new storage mechanism. A generic substring match would hold unrelated characters with similar IDs.

### Orphan items and process ownership

A missing room and inventory association also describes legitimate craft inputs, unclaimed auction lots and component-owned goods. The former destructive sweep used incomplete negative evidence. A mass offline-player preload also changed the live world and could strand partially loaded state on failure. The replacement [candidate report](../../MudSharpCore/Framework/Scheduling/ItemCustodyReport.cs) never issues a deletion. `impdebug orphans`, `impdebug cleanupitems`, `impdebug cleanuporphans` and `impdebug cleanupthedead` preview the current page. Use `maintenance run orphans` to move forward.

The game thread snapshots which of the next 500 item IDs are unloaded. A worker checks saved links and process documents for an execution pass. Preview is synchronous and leaves the published report alone. Each unindexed incoming position or ownership channel is checked once per page. The saved cursor advances past scanned IDs, including those beyond the first 20 examples shown in a receipt.

Use `maintenance report orphans 2` for the second page of 50 IDs. The full list is in memory. Its heading identifies the covered range, including scans resumed partway through after restart. A new sweep replaces it. To bound memory, a backlog stops before another 500 IDs could exceed 100,000 candidates. Review this range before running again. The next manual or scheduled pass then starts a new range. Only the sampled receipts and scan position survive a restart.

The cheapest reliable process flag is often the process's own saved record. The report first looks at a primary-key page and excludes loaded items, normal locations, ownership, containment in either direction, physical attachments, incoming and outgoing owner and position links, native deletion journals and known relational claims. Those include wounds and tools, hooks, crime evidence, property keys, doors, shops, hotels, stables, work, estates, loans, computers, spells and vehicle infrastructure. Only if candidates remain does the [process reader](../../MudSharpCore/Framework/Scheduling/ProcessItemClaims.cs) inspect active craft inputs, pending products and active or unclaimed auction assets. If a candidate is a corpse, it also checks unfinished animation loans. A composite component index joins the exact prototype revision. The reader distinguishes property auctions, commodity originals and historical lots from currently held goods. Releasing custody removes the exclusion automatically when the owning system saves.

The process reader limits its work to 4,096 owner documents, 1,048,576 characters per document and 4,194,304 in aggregate. The separate [component reader](../../MudSharpCore/Framework/Scheduling/ComponentItemClaims.cs) checks child slots such as belt connections, magazine and chamber contents, containers, sheaths, bow ammunition and laser power packs. It reads up to 25,000 relevant component definitions, 1,048,576 characters per definition and 8,388,608 overall. It ignores unrelated numbers such as quantities and timers. A malformed or oversized contract produces an incomplete-scan warning. Unknown third-party storage, custom components, serialized references and in-flight saves can still yield false positives. A candidate means **inspect this item**, even if the same ID recurs over several sweeps. A future destructive path would need complete typed ownership registration, an audited backfill for old data, a grace period, an independent recheck and recoverable quarantine. A free-standing boolean can remain stale after either a missing claim or a missed release.

### Other administrative actions

- `purge`, `purge <item>` and `purge all <keyword>` remain explicit staff actions. A warning proposal captures the targets and their contents. It rechecks authority, account, room, layer and custody, including changes from earlier deletion callbacks. Ordinary targets can still be purged immediately. Purge can intentionally destroy belongings. Use `maintenance preview corpses` when the goal is to conserve them.
- `impdebug cleartraps` remains manual. It can remove functioning hazards and delayed payloads. [Trap discovery](../../MudSharpCore/Framework/Scheduling/OfflineTrapAnchors.cs) checks primary and embodied secondary inventories, follows containment and lodged references, skips unrelated offline players and reports unresolved anchors. It can still scan effect columns and load relevant owners. The confirmation covers only the exact effect objects found, including timer-only anchors. See [trap administration](Trap_System.md).
- `decay` remains a room-layer storyteller action. It accepts only finite changes whose sums remain finite. It snapshots the layer and marks explicit changes dirty even below the passive save threshold. Normal decay, effects, schedules, native deletion recovery and spell expiry continue to belong to their subsystems. They can have gameplay callbacks or require exact ordering.

### Cleanup that belongs to gameplay

A system may call its normal lifecycle "cleanup" while it still has player-visible work to do. Leave these triggers with their owners.

- [Retired bodies](../../MudSharpCore/Character/CharacterBodyCleanup.cs) have their own ownership and retirement evidence. A form, backup, projection, severed part, wound reference or stored possession can still need the body. An apparently unused body ID alone cannot authorise deletion.
- A [restaurant](../../MudSharpCore/Economy/Shops/Restaurant.cs) checks its configured interval while an employee clears an unoccupied table. The separate `restaurants` history pass waits until the bill and item claims are settled.
- A [hotel](../../MudSharpCore/Economy/Property/Property.Hotel.cs) gives a guest an in-game recovery window and can auction or liquidate a bundle at expiry. An apparently unplaced bundle still has a claimant and a disposition.
- [Medical service cleanup](../../MudSharpCore/Economy/Hospitals/HospitalMedicalServiceRunner.cs) releases equipment associated with a specific workflow. Repeating a release on a clock can disturb a later patient.
- An [arena](../../MudSharpCore/Arenas/Lifecycle/ArenaLifecycleService.cs) aborts interrupted events on startup and coordinates its own state transitions. Their timing affects combatants and reservations.

## Other growing data and proposed jobs

This is a source-based assessment of write patterns and consumers. It makes no assumption about the size of a particular game. Measure row counts, bytes, time span and write rate on that world's own storage before choosing horizons. The following proposals are deliberately outside the enabled catalogue.

| Priority | Candidate and evidence | Recommended next step and reason to hold |
| --- | --- | --- |
| 2 | [Arena events](../../MudSharpCore/Arenas/Core/ArenaEvent.cs), signups and reservations are loaded for each arena. [Restart recovery](../../MudSharpCore/Arenas/Lifecycle/ArenaLifecycleService.cs) handles interrupted matches. | Retain the result, competitors and elimination history. Audit closed reservations and spent event data for separate expiry after prizes, wagers, refunds, spectators and physical contestants are resolved. |
| 2 | [Computer mail](../../MudSharpCore/Computers/ComputerMailService.cs) soft-deletes mailbox entries. One shared message can have several recipients. | Age out deleted entries only after a recovery interval. Recheck all recipient, sender, attachment and host claims before reclaiming an unreferenced payload. A single user's deletion cannot remove another user's mail. |
| 2 | [Media recordings](../../MudSharpCore/Computers/MediaRecordingService.cs) and [computer media](../../MudSharpCore/Computers/ComputerMediaService.cs) can consume far more bytes than small log rows. Some devices already roll or delete data. | Report bytes by owner and storage medium first. Treat in-flight recordings, copies, surviving files, replay, evidence and legal ownership as references. Reclaim only proven abandoned fragments after owner reconciliation. |
| 2 | [Journeys](../../MudSharpCore/Vehicles/VehicleJourney.cs) accumulate per-trip state and history. [Journey rules](../../MudSharpCore/Vehicles/VehicleJourneyStateRules.cs) distinguish resumable work. | Assess terminal journeys only, with no open manifest, ticket, cargo, refund or incident claim. Preserve totals and identifiers before considering detail expiry. |
| 2 | [Conversation messages](../../MudSharpCore/OpenAI/OpenAIHandler.cs) are appended to threads. A request's history limit can reduce the selected context without freeing stored history. | Let each thread owner choose expiry or explicit preservation. Hold ongoing conversations and player-authored history. Avoid assuming every use is transient diagnostic output. |
| 3 | [NPC agent memory and reservations](../../MudSharpCore/NPC/AI/NpcAgentStore.cs) already evict memories on writes and prune older reservations on a later admission. | Surface counters for idle worlds. If a scheduled pass is needed, share the native review-grace and in-flight checks. Do not evict active reviews or persistent memories by a second, conflicting rule. |
| Hold | [Account registration IPs](../../MudSharpCore/Accounts/Account.cs) are used by [registration checks](../../MudSharpCore/Menus/MainMenu.cs). [Login](../../MudSharpCore/Framework/Futuremud.cs) updates the account's latest IP. | These paths do not establish a new historical row on every login. Audit the real volume and required registration and moderation evidence before shortening retention. |
| Hold | [Employment ledger and register](../../MudSharpCore/Economy/Employment/EmploymentPersistenceStore.cs), clan payroll and budgets, [bank audit records](../../MudSharpCore/Economy/Banking/BankManagerAuditLog.cs), [influence receipts](../../MudSharpCore/RPG/Influences/InfluenceStore.cs) and magic operation records encode obligations, attribution or retry protection. | Design domain-specific summaries, claim closure and permanent idempotency keys before trimming details. A settled balance does not prove all dispute, recovery and duplicate-execution windows have closed. |

For the next round, start with an inventory of retained bytes in media and closed arena events. Measure actual use before choosing a horizon. A high row count alone cannot justify erasing player history.

## Performance and limits

- Batches bound mutations. They cannot make every eligibility query constant time. A complete retirement may read many unrelated effects, serialized ownership documents and incoming relationships. Normal empty effect envelopes are skipped in SQL. Linked rows use typed IDs, reference checks on local wounds are batched and one non-local reference can stop the pass.
- In a local Debug run against disposable MySQL with 100,489 extra empty-effect items, an ordinary NPC check took hundreds of milliseconds on the world thread. This workload included few nonempty effects. It is a useful warning for a busy game and does not predict production latency. Enabling this job at one-minute intervals can process at most 60 detailed checks per hour. Candidates held by the page checks can share a pass. A candidate that reaches the full relationship check still consumes that pass, even when ultimately held.
- In a local Debug comparison on a migrated copy of an existing world, 5,067 eligible ordinary deaths took 3,397 passes, down from 4,673. The same 3,050 archives, 323 deletions and 1,694 holds were observed. A repeat after restart took 37 ordinary passes. The orphan report scanned 17,335 items in 35 pages instead of 278 overlapping pages, with a median of about 7 ms on the game thread per page. Component claims explained all 50 candidates removed from the report. These measurements exclude heartbeat delays. Run initial backlogs during quiet periods and monitor the slowest passes as well as the median.
- In a separate local MySQL check, a 500-ID page against 100,489 synthetic items and components with 100,000 spell lifecycles took 24 to 29 ms for the relational checks across four warm passes. The process checks took about 2 ms with one active craft and no auction history. The query used a covering index lookup on `MagicSpellLifecycles.RemainsItemId`. With no spell rows, the same relational pass took 23 to 30 ms. This verifies the index avoids a scan of that history. It does not cover the cost of many active crafts or large auction documents.
- On a disposable MySQL 8.0 database with 10,000 synthetic records per table, `EXPLAIN ANALYZE` selected covering range scans for the 500-row Discord and closed-visit selectors, using `IX_DiscordRemoteInvocations_DetailsExpired_CreatedUtc` and `IX_CharacterRoomPresences_Open`. This verifies selection only. Deletion, locking and cache publication have separate costs.
- A disposable MySQL 8.0 check used 100,489 synthetic rows in each of the shopper and command logs. For one busy shopper the original combined predicate sorted 97,204 matching entries. Selecting up to 502 oldest keys first used the time index, and the eligibility query read 502 rows by primary key. The command selector read 501 keys with no holds or 1,001 with holds, even with a completely protected backlog. These are local `EXPLAIN ANALYZE` observations for selection, excluding deletion, network and commit time.
- Measure unusually large effect, loan and auction histories before scheduling frequent checks. If physical scans dominate the loop, the next improvement is an owner-maintained typed reference index with a verified backfill and release rules for every writer. A stale negative cache could delete a needed graph. Continue checking authoritative state until such coverage is proven.

## Deployment and verification

Apply the generated `ServerAutomaticMaintenance` migration through the normal FutureMUD upgrade path. It adds `ServerMaintenanceTasks` with bounded results, indexed Discord expiry state, a nullable spell lifecycle ID for ordinary archives, and indexes for component and custody lookups. Building indexes on large, active tables can take time and adds storage and write cost. Plan the upgrade accordingly. A downgrade cannot represent ordinary archives and deliberately stops if any exist. A successful downgrade discards schedules and receipts. A blank installation uses the refreshed seeder snapshot. The engine creates default schedules when first loaded. No external scheduling, migration-time deletes or automatic ordinary NPC retirement are required.

Apply `MaintenanceHistoryRetention` after `ServerAutomaticMaintenance`. It adds the retention policy column, eligibility indexes, hospital request lookup, character attribution flag, legacy auction timestamp and estate evidence. It does not discard any existing history. Allow space and time to index the command, shopper, employment and service tables. The downgrade refuses to drop saved retention settings, estate markers or protected attribution. MySQL reports a duplicate key in the temporary guard table before any destructive DDL. Take a tested backup before adopting retention.

- Check the [history guard tests](../../MudSharpCore%20Unit%20Tests/MaintenanceHistoryTests.cs) and [log registration tests](../../MudSharpCore%20Unit%20Tests/RegisteredLogFileTests.cs) for boundary conditions and safe failure.
- Check the [scheduler tests](../../MudSharpCore%20Unit%20Tests/ServerMaintenanceTests.cs), [guard tests](../../MudSharpCore%20Unit%20Tests/MaintenanceGuardTests.cs), [physical references](../../MudSharpCore%20Unit%20Tests/PhysicalReferenceGuardTests.cs) and [spell NPC eligibility](../../MudSharpCore%20Unit%20Tests/NpcArchiveMaintenanceTests.cs). Verify command registration, permission loss, stale proposals, interrupted claims, UTC rollover, partial failure, no overlap, cursor wrap and bounded history.
- [MySQL coverage](../../MudSharpCore%20Unit%20Tests/ServerMaintenanceMySqlTests.cs) uses `FUTUREMUD_MAINTENANCE_TEST_CONNECTION` with an empty, fully migrated, disposable `fm_maintenance_` database. The [fiscal close](../../MudSharpCore%20Unit%20Tests/Economy/FinancialPeriodCloseMySqlTests.cs) and [economic retention](../../MudSharpCore%20Unit%20Tests/Economy/EconomicRetentionMySqlTests.cs) fixtures use their own isolated databases. Select extended tests explicitly. Never point these fixtures at a game database.
- The [populated retention test](../../MudSharpCore%20Unit%20Tests/MaintenanceHistoryMySqlTests.cs) requires `FUTUREMUD_MAINTENANCE_HISTORY_CONNECTION` pointing to a new disposable local database with the `fm_maintenance_history_` prefix. Use a migrated, seeded world with a room, economic zone, two shoppers, an account-owning character and a character with no account. It requires empty command and shopper logs, auction houses, restaurant orders and tables, hospital service requests and retained attribution. It writes fixtures and exercises live owners, cross-system holds, rollback and reload. The separate [booking tests](../../MudSharpCore%20Unit%20Tests/Economy/Employment/HospitalBookingMySqlTests.cs) need their own `FUTUREMUD_HOSPITAL_BOOKING_MYSQL` fixture with at least two rooms.
- The existing [native persistence harness](../../Temporary%20Scratch%20App/GatheringNativePersistenceHarness/Program.cs) supports `--maintenance-equipment-run`, `--npc-archive-maintenance-run` and `--spell-owned-retirement-run`. These are disposable database checks with controlled world catalogues, real engine objects and MySQL persistence. They exercise equipment transfer and rollback, resurrection, archive versus delete, permanent history, claims, restart and post-commit reconciliation. They do not substitute for observing the deployed world's game-loop timings.
- On an isolated seeded world, preview all tasks, decline and accept proposals, let a report become due across restart, inspect `maintenance history` and verify an interrupted claim pauses before retries. Confirm a new Variable template shows Delete, an explicit Archive survives restart and Simple defaults to Archive. Check that an expired Discord mutation keeps its request identity.
