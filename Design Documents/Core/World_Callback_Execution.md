# World callback execution and recovery

This work addresses [engine maturity finding F09](Engine_Maturity_Audit_20261114.md#f09-p2--synchronous-world-callbacks-and-progs-remain-an-operational-risk-boundary).

## Consolidated review, 12 December 2026

**The two P1 calendar failures are repaired. Broader F09 qualification remains open at P2.** The first six tranches reduced stalls and made several interrupted operations recoverable. The seventh addresses the calendar failures found in their review. The eighth measures synchronous persistence. The ninth reduces the work of collecting employment figures. None sets a deadline for a whole world loop. The figures below come from individual disposable-world campaigns on successive builds. Different scenarios use different sampling windows. Each link gives the workload, trade-offs and recovery checks.

| Tranche | What the comparison established | What still matters |
|---|---|---|
| [1. Projects](#project-profile-and-interruption-tests) | For 1,000 completions the longest `look` fell from 4,319 to 472 ms. A blocked deletion no longer repeated the reward. | Completions took about 30 seconds to spread out. A pending step requires staff reconciliation. |
| [2. Periodic AI](#npc-and-group-profile) | Ten slow groups reduced the longest `look` from 1,138 to 468 ms. All 42 slow decisions stopped. | Earlier effects survive. The next decision can run again. Other hooks and native searches remain synchronous. |
| [3. Employment](#employment-profile) | With 100 due rules the longest `look` fell from 2,570 to 453 ms. The payroll restart check retained 341 distinct liabilities. | Host discovery, assignment audits and individual commits can stall. Historical missing periods need separate reconciliation. |
| [4. Agriculture and ecology](#agriculture-and-ecology-profile) | Continuous forage requests peaked at 283 ms, down from 694 ms. Interrupted recovery preserved the 272 updated rooms out of 1,500. | Unsaved changes can be lost. Unfinished owners wait for the next online tick. The live trial used fallow fields and no recovering regional pools. |
| [5. Effects and heartbeats](#effect-and-heartbeat-profile) | The final burst peaked at 280 ms per `look`, down from 1,274 ms. The replacement timer fired once. | The last subscriber finished 10.97 seconds after registration, up from 2.28 seconds. Graceful shutdown adds a timer refresh. |
| [6. General FutureProg](#general-futureprog-profile) | A delayed five-million-iteration loop stopped at its step limit. The longest `look` fell from 682 to 266 ms. | The ordinary call completed and still stalled play. Its longest `look` rose from 1,144 to 1,279 ms in this sample. |
| [7. Recurring calendar progs](#recurring-calendar-progs-p1) | A daily schedule waited through a restart. Removing a reconciled schedule prevented the next invocation and fatal save. | Check the effects before acknowledging a paused run. Simultaneous calendar callbacks still share the clock update. |
| [8. Synchronous persistence](#synchronous-persistence-profile) | Employment collection dominated the first snapshot. A controlled log delay appeared in the database write. An interrupted collection no longer published a partial snapshot. | A single database operation, owner or native callback can still occupy the world thread. |
| [9. Employment market reads](#employment-market-reads) | Reports read unloaded employers in batches without creating staff boards. | A repeat report reads unloaded hosts again. First access to full employment state can still occur during gameplay. |

### Where the guarantees meet

- **One world thread.** The [game loop](../../MudSharpCore/Framework/Futuremud.cs) processes clocks, the main scheduler, effect expiry, logging and saves separately. The two schedulers each check their own 25 ms allowance between callbacks. Work inside one native callback can exceed that allowance. A heartbeat or AI continuation can become due in the same scheduler pass. None of these limits reserves time for another phase.
- **Different backlog rules.** Automatic heartbeats count every waiting second. AI merges a repeated pending delegate. Employment merges requests per host and operation. Projects retain one follow-up sweep. Ecology retains one waiting snapshot. A burst can drain while some owners have received fewer turns than elapsed intervals. Watch waiting ticks, pending counts and whether counts fall after the load stops.
- **Different durability rules.** A [project checkpoint](../../MudSharpCore/Work/Projects/ConcreteTypes/ActiveProject.Completion.cs) confirms the synchronous parent step. A positive [`delayprog`](../../MudSharpCore/FutureProg/Statements/DelayProg.cs) registered there can outlive a failed parent, stop independently or disappear on restart. Do not rely on that child for a required reward. A task commit, a wage accrual and a completed purchase also represent separate outcomes. Check the appropriate durable records before intervening.
- **Different failure rules.** A guarded decision failure can stop one decision. An ecology owner error is reported and the pass continues. An unhandled native schedule exception still escapes the scheduler. A cooperative limit neither rolls back changes nor guarantees that a slow native call will return.

The [combined regression](../../MudSharpCore%20Unit%20Tests/Economy/Employment/WorldCallbackDispatchTests.cs) uses virtual time, the real schedule heaps, a shop task board, a project dispatcher, a recovery sweep, a heartbeat with queued AI and a one-shot delayed prog. The first project and effect consume separate allowances. Between passes a rule pauses and a timer moves. The delayed prog stops once, a second project advances, the waiting subscriber precedes the AI decision, and both heaps drain. This checks ordering with controlled callbacks. Sustained simultaneous player load, persistence failures during that overlap and a process crash with every queue active remain untested.

### Recurring calendar progs, P1

**Tranche 7.** [ProgSchedule](../../MudSharpCore/FutureProg/ProgSchedule.cs) saves the first strictly future occurrence at creation. The reference anchors the cadence. A future reference can itself be due first. Loading a schedule never invokes the prog. A future date gets a listener for the start of that day, then an owned time listener if needed. Each registration checks its identity before acting. Removal deletes the row, retires the owner, cancels the current listener and aborts queued saves. Even a callback that removes its own schedule cannot rearm it.

The migration adds nullable `ProgSchedules.ExecutionState`. `ReferenceDate` still contains the full calendar, date, clock, timezone and time. Upgrade leaves existing rows in place. Use the upgraded server when recovering interrupted work. An older executable ignores the checkpoint.

| Stored state | On startup | During a live occurrence |
|---|---|---|
| Null (legacy) or `Ready` | Arm a future reference. Pause a due or overdue reference, since old anchors and unpaid work can look identical. | Claim the exact saved occurrence before calling the prog. A missing or changed record prevents the call. |
| `Running` | Pause as interrupted even if the restored clock is earlier. | Execute under the recurring guard. On success flush pending saves, commit a future reference and `Ready` together, then rearm. |
| `Failed`, `StepLimit` or `TimeLimit` | Stay paused. | Record the failure at the disputed time. No further listener runs. |
| Invalid reference, missing prog or unknown state | Leave disarmed for investigation. | Acknowledgement is unavailable. Inspect the row before repair or removal. |

A failed occurrence write stops local dispatch. If the server lost confirmation of a commit, an older in-memory value cannot overwrite the new occurrence. Check the database and reload before reconciling a mismatch. Review the actual effects, then use [`schedule acknowledge <id> <reason>`](../Builder%20Guides/Events_Hooks_and_Scripted_Interactions_Builder_Guide.md#the-prog-scheduler). The next future time and a note on the reviewing administrator's account commit in one transaction. Acknowledgement skips the recorded occurrence even after clock rollback.

A claim prevents automatic replay. The save manager can defer a dirty object for another pass. It cannot make arbitrary world effects, pending saves, positive-delay children and the next reference one transaction. Staff may need to repair partial work. Database round trips and save flushing still run on the world thread. Several simultaneous schedules can still stall clock processing.

#### Verification

[Deterministic tests](../../MudSharpCore%20Unit%20Tests/CalendarProgScheduleTests.cs) cover a current, past or future anchor, an alternate time zone, cancellation during the midnight handoff, re-entry, removal during a call, failed writes, guard failure, two reloads, acknowledgement after clock rollback and invalid records.

The upgrade, cancellation and normal-run checks used the first Release candidate. The final build added handling for missing progs. The rejected write and over-budget checks used that final build.

**Live upgrade and removal.** On a disposable Wayfarer MySQL world, the upgraded Release server added the nullable state column. The staff list and database both showed 2 January 1300 at 03:22:48 through shutdown and cold restart on 1 January. No console marker or board post appeared. An overdue three-minute legacy row paused on load. Acknowledgement recorded the reason and advanced 03:21:54 to 03:24:54. After removal the row and listing were empty. Over 100 real seconds at double game speed the former deadline passed with zero markers, zero posts and a clean exit.

**Normal run and interrupted confirmation.** A two-minute schedule wrote one post and advanced from 03:29:06 to 03:31:06. A cold restart left the count and time unchanged. For a separate occurrence, a temporary MySQL check constraint rejected the next reference after a second post had been saved. Staff saw `Paused (Unconfirmed)`. The database retained `Running` at 03:31:41. After a clean stop, removal of the constraint and cold startup, staff saw `Paused (Interrupted)`. Acknowledgement recorded the reason and advanced to 03:34:41. The post count stayed at two. This exercises a rejected write after a durable effect. An abrupt process kill mid-instruction remains untested.

**Partial effect and guard.** A second disposable world ran a one-minute recurring prog on the final Release build. It started a board post, then entered a five-million-iteration loop. The start marker appeared once. The end marker never appeared. The row paused at 03:23:48 with `StepLimit`. One post survived shutdown. Cold startup, acknowledgement and removal left exactly one post through the next scheduled minute. The staff note recorded the reason and 03:24:48 as the next occurrence. Both processes exited cleanly.

#### Original reproduction

**Original early execution.** On 12 December 2026 the consolidated Release server at `2a8c1304e` ran a console-only probe on a disposable Wayfarer MySQL database. An administrator entered `schedule add 3710 "every 1 days"` without a reference time. At 03:22:49 on 1 January 1300, `schedules` listed 03:22:49 on **2 January** as the first due time. The saved `ProgSchedules.ReferenceDate` stayed at **1 January** through graceful shutdown. The first run printed no marker. Cold startup printed one marker before the server was ready, while the game date was still 1 January. The saved and displayed next times then agreed on 2 January. Looking at the schedule list after restart alone would miss the early execution.

**Original execution after removal and fatal save.** A second test inserted an overdue three-minute schedule for the same console-only prog into the stopped disposable world. The stored clock was 03:23:19 and the reference was 03:22:19. The prog fired once on load. With the next occurrence at 03:25:19, staff used `schedule remove 2`. The database row disappeared and the staff list was empty. About 48 real seconds after removal, the marker appeared again. The server exited with code 1. The fatal report recorded `NullReferenceException` in `ProgSchedule.Save` during [`SaveManager.FlushTop`](../../MudSharpCore/Framework/Save/SaveManager.cs). The fixture ran two game seconds per real second.

### Synchronous persistence profile

Use `debug performance on`, exercise the workload, then read `debug performance`. Use `debug performance reset` between cold and repeat measurements. `debug performance off` retains the last counters. Sampling is disabled by default. The [monitor](../../MudSharpCore/Framework/Diagnostics/RuntimePerformanceMonitor.cs) records elapsed time, approximate p95, maximum, current-thread managed allocation, total items, items in the slowest sample and failures. Failure means a stage exited without completing. It does not establish whether an external write took effect.

**Read nested timings separately.** The loop phases cover work done at that point in the loop. The stages below cover calls wherever they originate, including explicit flushes during a command or a clock callback. Several stages can contain the same elapsed time and allocations. Their maxima can come from different calls. Reset and measure a single occurrence if attribution matters.

| Stage | What it measures | Item count |
|---|---|---|
| `SaveInitialisation` and `SaveInitialisationWrite` | Identity creation and registration callbacks, including the nested database writes. Empty phases still call `SaveChanges`. | Initial queue size or actions in the individual write phase. |
| `SavePrepare` and slowest save owners | Preparing one dirty batch, including the individual `Save()` calls. Owner work can issue queries or its own writes. | Queued owners. The separate owner table counts calls by concrete type. |
| `SaveWrite` | Final `SaveChanges` for that batch. | Distinct owners attempted, excluding suppressed saves. |
| `LogPrepare`, `LogWrite` and `LogCustom` | Command queue and context preparation, database save and installed custom loggers. | Commands queued, commands with a room and custom loggers called, respectively. |
| `EconomyDigestCheck` | Discord economy digest check, even when a snapshot is not due. | Checks attempted. |
| `SnapshotBaseline`, `SnapshotPeriodic`, `SnapshotManual` and `SnapshotRollover` | Capture after admission and duplicate checks, including the write. | Snapshot entries. |
| `SnapshotHoldings`, `SnapshotGrouping` and `SnapshotVolume` | Live and persisted assets, grouping by currency and control, then real-day activity. | Holdings, holdings grouped and activity events represented. |
| `SnapshotEntries`, `SnapshotEmployment` and `SnapshotWrite` | Derived entries including the nested employment query, the query itself and the final database save. | Total entries, openings and total entries. |

Counts describe work presented to a stage or its completed output. A failed stage can have zero output. A write count does not measure SQL rows affected. Write timings include EF processing and provider time, including any wait during `SaveChanges`. They cannot identify a database lock by themselves. The ten slowest owner types are displayed from at most 32 retained types. Evicted and unretained samples contribute to the other row. The monitor keeps no player, command or item references.

During `SavePrepare`, [SaveManager](../../MudSharpCore/Framework/Save/SaveManager.cs) preloads dirty game item rows when at least 32 distinct eligible IDs are absent from the current EF context. Each query loads at most 256 IDs. It skips unregistered, suppressed, deleted, superseded and offline maintenance items. Already tracked rows retain pending edits. The reads count towards batch preparation time, outside individual owner timings. Owners still run in queue order and handle missing rows through their normal save path. A failed preload requeues the batch before any owner is marked attempted and propagates the exception. Retry in a fresh database session if a query failed during tracking.

[Regression coverage](../../MudSharpCore%20Unit%20Tests/PersistencePerformanceTests.cs) checks failure requeueing, identity ordering, owner eviction, command filtering, custom log failures, empty skill logs and nested or cyclic cash custody. The [log manager](../../MudSharpCore/Logging/LogManager.cs) now queues the final command row directly. The skill logger skips an empty file write. [Physical cash collection](../../MudSharpCore/Economy/Analytics/EconomyAnalyticsService.cs) reuses roots only within the current census. The order of identity callbacks and dirty saves remains unchanged.

**Snapshot integrity.** The first access to a host's employment state can call [`LoadOrCreate`](../../MudSharpCore/Economy/Employment/EmploymentPersistenceStore.cs). Creating a staff board and host state calls `SaveChanges` in the same context. Attaching the snapshot header before collecting employment allowed that nested save to publish incomplete history. A regression forced a nested save followed by a collection failure. Before the fix one header survived. With the completed graph attached only at the write stage, no header or entries survived and a subsequent capture succeeded. This protects collection failures. It does not resolve an uncertain database commit or roll back host creation.

#### LabMUD immersion and save benchmarks, 17 December 2026

A temporary Release build on a disposable local LabMUD MySQL copy compared the changes with `37c452c56`, which already settled nested liquid changes once per delivery. The copy used Legacy exposure, a loopback listener and no connected players. The benchmark disabled outbound integrations. It measured elapsed wall time and managed allocation on the world thread. No benchmark switch ships in the engine.

| Workload | Previous median | Batched median | Previous / batched allocation |
|---|---:|---:|---:|
| 96-item swamp immersion tick | 9.24 ms | 1.68 ms | 6.25 / 1.72 MB |
| Two-delivery room immersion tick | 1.64 ms | 1.60 ms | 1.61 / 1.63 MB |
| Flush 95 items with empty EF tracking | 27.36 ms | 17.41 ms | 5.00 / 4.00 MB |
| Flush the same items with all rows tracked | 16.09 ms | 15.98 ms | 3.17 / 3.18 MB |

**Room method.** Count successful world advances after the reentrancy and elapsed-time guards in `EnvironmentalExposureService.Advance`, and time the entire scheduled room callback. Discard the first thirty seconds. Run the previous, batched, batched and previous implementations over successive thirty-second periods in the same world. Each median covers two observations. The swamp went from 96 advances to one, and the smaller room went from two to one. Target populations and weather can vary across periods. The [immersion regressions](../../MudSharpCore%20Unit%20Tests/EnvironmentalExposureIntegrationTests.cs) use a controlled clock for correctness instead of enforcing time limits.

**Save method.** After the room sample, run 32 trials with the same 95 registered game items. Each trial uses a fresh FMDB context and transaction. Alternate the preload on and off within each pair, reverse order on the next round and measure both empty and pretracked contexts. Change a short description on every item, queue them together and time only `SaveManager.Flush`. Clear tracking, check that all 95 database rows contain the marker and every runtime owner is clean, then roll back. Discard two warm-ups for each of four combinations, leaving six observations per median. The test includes the write but excludes transaction setup, verification and rollback. An empty context does not imply an empty MySQL buffer pool.

The mixed run recorded 15 ordinary save batches with zero preparation or write failures. Its early samples overlapped a separate build. Mixed owner counts varied, so the controlled flush comparison is the useful measure of item preloading. The simulation still recorded overruns, including an economic snapshot. These measurements do not establish live server latency.

After restarting the disposable engine, an injected exception on the fifteenth tracked row left all 95 items dirty and queued. A fresh FMDB session retried the batch, verified all 95 writes after clearing tracking and rolled back. A final session confirmed that the test marker had disappeared.

#### Disposable-world measurements

On 12 December 2026, Release servers on separate clones of the same Wayfarer MySQL dump ran four manual global snapshots, a minute heartbeat with a periodic capture due, ordinary staff commands and 70 seconds of a second player's `look` commands. Each sample required the expected room title and prompt. Counters were reset between snapshots, before the heartbeat and before the remainder of the observation window. Command times include the wait for a game turn. The first manual capture was the first snapshot after startup. It was not a cold database server.

| Observation | Calendar baseline | Tranche 8 final |
|---|---:|---:|
| Verified player responses | 271 | 271 |
| Median / p95 / maximum `look` (ms) | 254 / 267 / 771 | 254 / 266 / 889 |
| First manual capture command (ms) | 771 | 888 |
| Three repeat commands (ms) | 278 / 288 / 263 | 274 / 262 / 265 |
| Longest of six periodic save phases after the heartbeat (ms) | 30.7 | 28.0 |
| Longest of 256 log phases after the heartbeat (ms) | 27.3 | 44.9 |

Both servers exited cleanly with nine snapshots and 207 entries. The four manual captures and one periodic capture produced 115 new entries. The sorted rows agreed on snapshot ID, reason, currency, metric, control bucket, native value, global value and entity count. The first instrumented run also produced those same rows. The first baseline driver attempt consumed a stale prompt and was excluded. Each accepted comparison started on a fresh clone. The runs shared a development machine with other checks, so the higher final maximum and lower repeat times do not establish a general performance change.

The final build spent 613.7 ms inside the first manual capture. Employment collection took 461.0 ms, included within 466.9 ms of derived entry work. The holdings census took 33.7 ms, real-day volume 66.4 ms and attaching and saving the graph 45.9 ms. Repeat captures took 21.6, 14.5 and 13.1 ms, with employment at 0.45 ms or less. The later periodic capture took 16.4 ms inside a 17.4 ms callback. The first instrumented build before the graph change also spent 328.6 of 443.6 ms in employment. A separate run on that build with a periodic capture first spent 340.4 of 474.9 ms there. These timings include first-use code and database work. The measurements cannot separate query compilation from host loading.

After the heartbeat the final build processed 30 dirty owners across six batches. The slowest preparation took 15.8 ms and the slowest final write 12.2 ms. For 261 commands, preparation peaked at 2.6 ms and the database write at 43.8 ms. A later digest check took 0.025 ms without another capture. These short observations did not reproduce the historical 832 ms log stall.

**Controlled delay.** After the comparison window a separate MySQL session held only the disposable world's command log table for 1.2 seconds. One player `look` was recorded exactly once. The final report attributed 1,122.6 ms of the 1,123.8 ms log phase to writing, with preparation peaking at 1.1 ms. The server exited cleanly. An earlier test parser misread grouped numbers above 999 ms. The final run used a fresh clone and checked the full numbers. This verifies attribution for a known wait. The cause of the historical stall remains unknown.

The fixture had no reportable holdings, real-day activity or job openings in this sample. It contained a single saved arena employment host. The next comparison varies the number of employers.

### Employment market reads

The [market report](../../MudSharpCore/Economy/Analytics/EconomyAnalyticsService.Employment.cs) reads live contracts and vacancies for employers whose employment state is already in memory. For unloaded native employers it issues two read queries per batch of up to 1,000 distinct host IDs. One finds current contracts with eligible character identities. The other reads open positions. The census matches both host type and ID, then counts occupancy by state and opening ID. It builds host totals directly from each employer's rows. Reports retain employers with zero jobs and never cache a prior market.

The [regression tests](../../MudSharpCore%20Unit%20Tests/Economy/EconomyEmploymentAnalyticsTests.cs) cover a second batch at 1,001 hotels, overlapping shop and bank IDs, suspended staff, PC occupancy, excluded characters, cross-zone employment, an uncommitted ambient write, a saved opening edit and switching to live state.

#### First and repeat captures, 12 December 2026

Four fresh Wayfarer MySQL clones started with seven boards, no arena employment state and either one or 100 empty arenas. Each Release server took a global snapshot, reset the counters, repeated the snapshot and listed the employers. All four runs returned the expected employer count, zero vacancies and 23 new entries per capture. Times below are elapsed milliseconds inside the server.

| Employers | Build | First employment | First whole capture | Repeat employment | First employment allocation |
|---:|---|---:|---:|---:|---:|
| 1 | Tranche 8 | 361.2 | 479.1 | 0.30 | 8,478,512 bytes |
| 1 | Tranche 9 | 23.1 | 129.1 | 1.41 | 758,488 bytes |
| 100 | Tranche 8 | 1,228.7 | 1,339.0 | 0.31 | 61,222,760 bytes |
| 100 | Tranche 9 | 25.3 | 137.6 | 1.65 | 926,536 bytes |

The earlier first captures created one staff board and one state per arena. Both new runs retained seven boards and zero arena states. At 100 employers the first command took 359 ms including the wait for a game turn, down from 1,560 ms. Repeated collection cost more because unloaded hosts were read again. These are individual observations on a shared development machine. They measure first access in a server process and do not predict the cost of a market with many contracts, a remote database or a later full payroll pass.

### Remaining qualification, P2

1. **Measure individual stalls.** The [AI profile](#npc-and-group-profile) recorded an 832 ms log flush. [Agriculture](#agriculture-and-ecology-profile) included an economy snapshot of about 425 ms. The cancellation trial also logged 577 ms in [`CheckSnapshotSchedule`](../../MudSharpCore/Economy/Analytics/EconomyAnalyticsService.cs). Snapshot work, save flushing, clocks, synchronous tools and ordinary progs remain capable of occupying the world loop. Use the [stage breakdown](#synchronous-persistence-profile) to distinguish cold employment loading, later reporting work and database delays. Measure the first full employment operation after a report, large populated markets and the effect of slow database writes during competing work.
2. **Measure sustained overlap.** Combine due project completions, repeated AI decisions, scheduled rules, recovery, effect bursts and guarded progs on one disposable world. Record verified command latency, queue depth and oldest outstanding work during load and through drain. Check final rewards, wages, resources and timer counts after restart. Include overload long enough to observe whether waiting heartbeat seconds keep increasing. The existing single-workload results cannot establish a safe population limit.
3. **Qualify additional callers individually.** Start with expensive ordinary prog IDs from `debug performance`. Decide what the caller should do on failure and how to reconcile partial effects. A global timeout could turn a failed decision into a permissive default or strand a committed operation. Keep world mutations serial.

## Work and acceptance plan

1. Establish a baseline on the engine's serial world loop. Record a disposable authored world's ordinary player command latency, `debug performance` phases and heartbeat timings. Compare a scripted-event audience scan with and without a character filter, then repeat at two audience sizes to separate prog work from offline character loading and assignment persistence.
2. Qualify dispatch and failure paths. Exercise a burst of scheduled callbacks, a slow authored prog, a throwing callback, and an interrupted questionnaire consequence. Verify callback ordering, that remaining due work stays queued, and that saved player answers never trigger an automatic second attempt at an ambiguous consequence. Review heartbeat, effect, clock, save and Discord paths for the same interruption and ownership assumptions.
3. Target the measured bottleneck. Keep game state on the world thread. If many independent candidates dominate, split the scan at recipient boundaries and revalidate before assignment. If individual authored invocations dominate, use cooperative checks at interpreter boundaries, with explicit caller handling and attribution. Measure both changes against the baseline before deciding how broadly to apply them.
4. Publish the limits and recovery contract. State where a budget applies, what work can exceed it, which failures stop the loop, and what can safely be retried. Use deterministic regression tests for boundaries and an actual disposable MySQL world for end-to-end behaviour. Retain timings and the workload sizes with the result.

The result of the first profile can change what is implemented. The acceptance contract requires a measured improvement for the reproduced stall, an observable outcome for each failure case, and documentation for the remaining synchronous regions.

## Dispatch and failure boundaries

The main and effect schedulers each stop starting due callbacks after 25 ms or 1,000 callbacks in a pass. They start at least one due callback per pass. Work still queued keeps its UTC deadline and insertion order. The next world-loop pass resumes dispatch. Repeating schedules retain their cadence. Expiry and heartbeat work can run late during a backlog. A single callback can take longer than the entire dispatch allowance because it runs to completion.

An exception from a native schedule still reaches the process-level failure boundary with attribution. The scheduler takes the schedule out of its queue before firing it. It does not try the same callback again or keep executing the current pass after a failure. Effects, heartbeat subscribers, world clocks, save flushing, Discord actions and arbitrary native FutureProg functions can still occupy the world thread while their current operation runs. Their owners retain responsibility for their own persistence, retries and recovery.

## Supported cooperative FutureProg limit

Scripted-event audience filters, answer filters, answer consequences, project phase progs and final project hooks use a 50,000-step and 50 ms cooperative limit per invocation. Nested programs on the same world thread share the active limit. A nested execution error fails the enclosing guarded callback. The interpreter checks counted boundaries such as statements, loop iterations and collection extensions. It samples elapsed time every 64 counted steps and checks again before accepting the result. A native function, parameter conversion, database call or other work inside a single boundary can run longer. The interpreter cannot roll back writes already made.

A failed audience check makes that character ineligible. A failed answer filter hides that answer for the current evaluation. If a consequence fails or hits the limit, the saved choice requires staff acknowledgement before play resumes. An interruption after saving the pending choice has the same recovery path. Staff review the actual game state before using `sevent set acknowledge`. Acknowledgement records what they found and allows continuation. It never replays the prog. Designers can use idempotent operations when an effect needs manual reconciliation.

Story Area effects share the same cooperative limit. A call to
`queuenpcscene` records a bounded request within that limit. After a successful
effect the clock performs the native checks, casting and persistence on the
game thread before confirming the step. If the server stops partway through
those starts, the existing interrupted-step checkpoint requires staff review.
Immediate `startnpcscene` calls spend the caller’s budget.

## General FutureProg execution

Ordinary `Execute` and `ExecuteWithStatus` calls have no new global timeout. Some consumers interpret a null result as a default decision, while others can already have committed work before returning. A caller needs a failure policy before it can opt into interruption.

| Entry point | Execution and recovery |
|---|---|
| `prog execute` | Existing ordinary execution and cache semantics. Can occupy the world thread for the whole call. |
| `prog guarded` | Same Admin permission, argument resolver and fully static cache. The command reports a step limit, time limit or execution failure separately from a normal result. Check for completed actions before retrying. |
| `delayprog` with a positive delay | The main scheduler removes the one-shot callback before invoking the target. It receives a fresh 50,000-step and 50 ms budget, even if the creating prog later failed. A debug message identifies a stopped target by ID, name and reason. There is no automatic replay. |
| [Recurring calendar schedule](#recurring-calendar-progs-p1) | A durable claim precedes a guarded call. Failure or interruption pauses the schedule for review. |
| [Story area](../Builder%20Guides/Scripted_Login_Events_Builder_Guide.md#run-a-series-of-timed-decisions) | Guard each gate, electorate check, resolver and effect independently. A failed callback pauses the area. A saved in-progress effect requires acknowledgement before dispatch resumes. |
| `delayprog` with zero or negative delay | Immediate protected call, sharing any active budget and the same 250-level recursion counter as other user calls. |

### Timed story areas

Migration `20261222103613_TimedStoryAreas` adds `StoryAreas` and `StoryArcs`. The latter stores a frozen ballot definition, phase, UTC deadlines, tally, winner, next development, ending and recovery log. No areas are enabled by the migration. Ordinary Scripted Events have null ballot fields. Each personal ballot is unique by arc and character. The copied answer stores its option key. The question records the first accepted answer and UTC time in one conditional update.

The game loop checks enabled areas at startup and on the ten-second heartbeat. Selection uses queue order and the first passing gate. The audience scan yields between batches of at most 32 candidates or 20 ms of filter work. An unfinished scan can restart because the roll and opening checkpoint commit together at the end. The final insertion and registration of personal copies still run synchronously. A failed electorate prog stops opening the entire ballot to avoid treating an incomplete roll as a political result.

The progression is `Queued → Voting → Active → Complete`. For an effect, persist `Starting`, `Developing` or `Finishing` before invocation. A saved intermediate phase prevents replay on restart. The resolution prog must be observational. Staff repair ambiguous effects before acknowledging the step and resuming the area. Eligibility and outcome progs may read registers maintained by other systems. They must enforce the work deadline when writing evidence. The clock does not reconstruct world state as it stood before a period of downtime.

The limit checks interpreter boundaries and elapsed time before accepting a result. A guarded parent and its immediate descendants spend the same allowance. The guard cannot undo an earlier transfer, message or registration of a separate callback. Positive-delay callbacks are in memory and do not survive a restart. Multiple independent registrations can still fire. Native work can exceed the allowance before returning control. The existing native exception boundary still applies.

### Reading prog timings

Use `debug performance on` before a representative workload. The ordinary table records uncached body executions by prog ID, including nested calls and status executions. Times include binding and work done by descendants, so adding rows can count the same time twice. Fully static hits and rejected status calls that never reach binding do not enter this table. Failures reflect the individual executor's completion status. A default accepted by an ordinary outer caller can coexist with an inner failure.

The guarded table records one inclusive timing per outer callback by caller and prog ID. `Recurring` measures the interpreter call. Claim, save and advancement costs fall outside this timing. It distinguishes a failed result from a successful false, void or null. Budget failures also count as failures. Each table retains up to 64 identities and displays up to ten ranked by maximum duration. A new slower sample can replace the lowest maximum. Evicted and unretained samples contribute to the other row. Named counts cover the current stay in the table. Reset clears both tables. Neither retains arguments or world objects.

## Active projects

The scheduled project sweep runs on the world thread. It snapshots the project and phase references, then starts at most 32 projects in a slice and stops starting more after 20 ms. It queues continuations behind other due work. The dispatcher skips deleted or replaced projects and projects whose phase changed while queued. One follow-up sweep can be pending. Additional ticks while backlogged coalesce. New projects wait for a later sweep. Server downtime earns no project labour.

A single project still runs synchronously, including worker checks, skill use, wages, native actions, offline owner loading and database saves. An individual call can exceed the slice allowance. Supplying the final material can also trigger completion in the command that delivered it. The interpreter limits apply to phase progs and `OnFinishProg` in either path. `debug performance` identifies them by prog ID and the `ProjectPhaseAction` or `ProjectFinish` call site. Start, cancel, labour impact and merit callbacks remain outside this limit.

Before an action can issue a reward, the active project records the ordered plan and marks the step pending. After it returns successfully, the engine flushes queued changes before advancing the saved cursor. If the world stops between those writes, the step may have made all, some or none of its changes. Ticks leave the project paused. Staff must inspect the actual result and use [project recovery](../Builder%20Guides/Projects_System_Builder_Workflows.md#recover-an-interrupted-project). Acknowledgement and the account note commit together. A confirmed boundary permits a retry of remaining work. A lost connection during commit can require a reload to establish the saved state. These guarantees begin with the first checkpoint on the upgraded engine.

## Periodic NPC and group decisions

The automatic heartbeat queues the five-second, ten-second, minute and hour event delegates on AI-controlled characters and the ten-second and minute group ticks. Other fuzzy subscribers run first. The queue starts up to 32 callbacks and stops starting more after 20 ms per slice, then schedules a continuation behind other due work. Each callback runs synchronously on the world thread. A large crowd can still cost time to enumerate. Group rosters, searches, native actions and hooks can each exceed the allowance.

The queue keeps one outstanding entry per bound delegate in arrival order. A later tick of the same kind for that instance merges into the waiting entry. Unsubscribing cancels pending work even when the same delegate is added again. A new subscription waits for its next generation. The complete NPC event travels together, including hooks and effect handlers on paused or hook-only NPCs. Manual heartbeat commands still dispatch synchronously. The queue is transient. A restart rebuilds subscriptions and does not replay missed events.

Each attached AI receives a separate allowance on each periodic event. One group tick shares an allowance across all members and candidates. A delayed walking, flying or arboreal wander evaluation gets its own allowance at expiry after checking attachment, pause, stasis, death, movement, combat and performance claims. For each allowance, the engine counts 50,000 steps or 50 ms cumulatively across the following Boolean checks, including nested progs. Each predicate call costs one step even on a static cache hit. Time in native work between calls is excluded.

- Wander enablement, destination and descent checks, and the pathing-enabled check on prog-target pathing AIs.
- Idle emote eligibility progs share one allowance per delayed selection. It begins at expiry after the same availability checks as a delayed wander. The wait itself consumes no allowance.
- Animal, monster and shared creature checks for movement, habitat, territory, awareness, hunting, shelter, protection and home building, plus Natural Trap deployment and site checks.
- Group threat, room avoidance, preferred room, shelter and territorial aggression checks.

A valid false result follows the existing policy. An interpreter failure, invalid predicate or exhausted allowance ends that decision immediately. An ordinary AI failure blocks lower-priority behaviour for that event. Observer failures leave other observers and ordinary AI eligible. Hooks still run. Group failure releases any temporary performance roster. No failed check grants movement by default. Work already performed, including messages and movement, remains in effect. Keep predicates read-only. The next normal opportunity evaluates current state afresh and can call the same prog again. There is no immediate retry, durable pause or rollback. Staff should reconcile any unintended side effects before allowing further calls.

Use `debug performance on` and `debug performance` to inspect `NpcDecision`, `NpcWander` and `GroupDecision` timings by prog ID, failures and budget exhaustion. The heartbeat census lists pending AI ticks and cumulative continuations, coalesced and cancelled counts since startup. Those queue counts survive a monitoring reset. A console and debug warning identifies the first affected instance or group, AI where applicable, and prog. Further warnings for that prog are suppressed for one minute. Correct the prog and watch for healthy calls on later ticks.

These limits apply at the listed decision sites. Ordinary hooks, action progs, path destinations and waypoints, unrelated AI families and nonperiodic events retain their normal execution rules. Native callback exceptions outside predicate execution still reach the scheduler failure boundary.

## Employment and management

A per-world queue rotates between automatic scheduled-rule sweeps, manager goals and worker-requested payroll. Each slice advances up to 32 times and stops starting work after 20 ms. An advance inspects a rule, a goal, a payroll batch or the end of an operation. The scheduler resumes outstanding work behind other due callbacks. Repeated pending requests of the same kind for the same host merge. Worker requests are also throttled for one in-game minute per host and operation. The minute rule schedule continues without an NPC present.

The dispatcher checks host identity before resuming. It snapshots each rule list or priority-ordered goal list when that operation starts. It rechecks membership and eligibility at use. The manager must still be eligible and attached. A failed scheduled spawn identifies the host and rule and leaves later rules eligible. Scheduled rules and manager goals that refer to payroll can accrue wages in batches before testing liability. The check uses the evaluation time chosen for that decision. A payroll-dependent expression may therefore bring accrual up to date even when another condition makes the work unnecessary.

An accrual batch considers up to 32 periods or contract checks. Each save includes its wage register rows. The next batch checks the latest committed period in case a manual evaluation overtook the queue. The existing 1,000-period limit per contract per evaluation remains. An operator requesting payroll directly waits for the synchronous result. Assignment audits, contract expiry, host discovery, financial steps, individual native calls, task selection and explicit management commands can still exceed the slice budget. The separate marketplace hiring pass and legacy PC jobs are unchanged.

Automated workers perform up to eight steps per tick, yielding after financial actions and between long sequences. The [employment runtime](../Economy/Employment_System.md#recurring-processing-and-task-progress) describes the collection and delivery exception. A failed financial attempt keeps the [existing evidence and reconciliation requirements](../Economy/Employment_Restart_and_Recovery.md#operator-workflow). No automatic continuation repeats an uncertain purchase. The queue itself is transient. `debug performance` shows pending operations, continuations, coalesced requests, tasks, accrued wages and failures since startup for automatic processing.

## Agriculture and ecology

Three independent passes run on the world thread. The agriculture schedule still fires every 60 real minutes. The hourly heartbeat starts [room forage](../Builder%20Guides/Foraging_and_Renewable_Harvesting_Builder_Guide.md) and [shared regional recovery](../Magic/Regional_Land_Gathering.md#ownership-recovery-and-persistence). Each pass snapshots eligible owners, then visits at most 16 entries per slice and checks a 20 ms allowance between entries. Continuations become due after 100 ms. This delay spreads dirty owners across multiple world loops and, for larger populations, multiple regular saves. Initial enumeration, one owner's work and the save itself can still exceed the allowance.

- [Agriculture](../Agriculture/Agriculture_Runtime_Model.md#daily-tick) retains field order and checks that both the field and its room are still the loaded instances. Each turn samples current conditions. A manual field tick is an additional synchronous update.
- Depleted rooms share one hourly subscription per world. A room that refills and depletes again receives a new registration. A stale entry cannot credit that new registration or another room with the same ID.
- Regional recovery visits each eligible Area or Zone once. It rechecks membership in the recovery index and uses the current rate, capacity and balance. A payment between slices still counts against that balance.

If another tick arrives mid-pass, the latest waiting snapshot replaces any older waiting snapshot. A failed owner is identified in the debug message and the pass continues. An owner may already have changed before throwing. Inspect its live and saved state before making corrections. The scheduler never retries that turn. A later periodic tick is independent.

The queues are transient. Shutdown saves dirty owners through the ordinary save manager. A crash can lose unsaved changes. Restart loads committed state and waits for the next online tick. It neither finishes an interrupted pass nor awards offline growth. `debug performance` shows pending entries, processed entries, skips, failures, continuations and coalesced requests since startup. A processed entry can have unchanged stock. Inspect the save phase separately to distinguish callback cost from persistence delays.

## Effect expiry and heartbeat subscribers

### Effect timers

Each effect instance has one current timer. Adding a replacement removes its predecessor from the heap. Different instances of the same type can still expire independently. Cancelling or moving a timer uses an index into the effect heap. Equal deadlines retain insertion order. A timer still waiting when the scheduler yields remains visible to duration, cancellation and save operations.

The scheduler detaches the timer before invoking the effect. The effect can schedule its next turn without the old entry erasing it. When retiring an owner, the scheduler detaches the selected timers before running any requested expiry or save callbacks. A replacement registered by a callback survives the old batch. An attempt to delay an obsolete schedule has no effect.

Saving effects keep the existing XML and remaining-time rules. Before the final flush on graceful game-loop exit, the engine marks each owner of scheduled saving effects for an update. This adds work at shutdown and prevents a quiet owner from retaining an extra portion of the last 60-second save interval. A crash still leaves the last durable save. Only effects marked for persistence can return after a cold start. Ordinary overdue timers retain the scheduled marker even with zero or negative remaining time. There is no durable record of which side effects an individual callback committed. If a callback throws after making changes, check the owner's saved effects and any resulting world or financial records before intervening. An earlier save can still contain a timer that fired just before a crash.

### Automatic heartbeat dispatch

The heartbeat processes hard cadences and fuzzy generations in their existing order. Each group captures its subscriber list when reached. A slice runs up to 512 ordinary subscribers and checks elapsed time between them, yielding after 20 ms. A continuation enters the main scheduler behind already due work and can run in the same world loop if time permits. A single callback, subscription change or group enumeration can exceed the allowance.

Removing a registration cancels its pending call. Reattaching it waits for a later snapshot of that group. A later cadence observes the subscriptions in force when that group starts. Additional due seconds accumulate as a count while a pass is suspended. They are consumed in order, so recurring costs and healing still get their turns. Sustained overload can make those turns late. The separate [AI queue](#periodic-npc-and-group-decisions) retains its own rules for merging ticks and waits for the remaining subscribers before dispatch.

Staff-triggered heartbeats remain synchronous. They cause additional work and do not drain a suspended automatic pass. The cursor and waiting seconds are transient. After restart, each subsystem reconstructs its subscriptions from loaded state. Native exceptions still stop the pass and propagate with cadence and method context. A callback is never automatically retried by its continuation.

A water source with a positive refill rate keeps one five-second subscription while it is switched on and below capacity. Filling it, unloading it or deleting it releases the subscription. A finite cistern with a zero refill rate needs no callback, even after withdrawal. When investigating refill costs with `debug performance`, check the fuzzy five-second subscriber count as well as the automatic heartbeat backlog.

### Interpreting performance reports

Enable `debug performance on` before reproducing the workload. Inspect the scheduler and effect scheduler separately. The report lists up to ten slowest heartbeat methods by cadence and ten slowest expiry types. Each category retains 32 identities. A slower new sample can displace a faster entry into the aggregate for other callbacks. Totals for a named identity cover its current stay in the table. Timing retains no owner or delegate instances. `debug performance reset` clears timing statistics. The heartbeat backlog and lifetime counters remain available independently of the timing session.

The server logs individual heartbeat subscribers and effect expiries taking over 100 ms. A pass with expiries more than ten seconds overdue logs one summary with the count and oldest delay. Dispatch never calls the effect's player-facing description to produce those messages.

## Recipient scans

Template preview and the recheck after staff confirmation run in slices on the world thread. Each slice visits up to 32 candidates and stops starting more after 20 ms. The scan pages candidates in character ID order and queries attendance for each page. An individual page query, character load or prog can exceed the slice budget. The final database copy transaction also runs in one operation. A preview is taken over the duration of the scan. Changes to the template audience or its filter source cancel the scan, and a disconnect cancels unfinished work.

Confirmation considers only recipients originally previewed as eligible. It evaluates them again, then checks current character eligibility and existing copies immediately before a single database transaction creates the set. If interrupted during the scan, no copies have been written. If interrupted after commit, reload restores those copies and the unique template/recipient identity prevents duplicate assignments. A confirmation prompt is transient and can be regenerated after restart.

Use `debug performance on` to inspect world-loop delay, scheduler passes that deferred due work, heartbeat timing and the slowest monitored authored callbacks by prog ID and call site. Prog timings include failure and limit counts. The collector retains up to 64 prog and call-site pairs with an aggregate for additional pairs. Reset before measuring a new workload.

## Disposable world profile

On 3 December 2026, the Windows Release engine ran a seeded medieval-standard world on local MySQL with 16 or 160 fixture player characters and an admin. The first filtered preview used the seeded `IsMale` prog and cold offline character loads. A second Telnet client repeatedly sent `look` during the preview. The baseline was `0e43df190`. Use identical database fixtures and cold boots when comparing the baseline and the sliced scan.

| Eligible characters | Cold preview, baseline | Cold preview, sliced | Longest observed parallel `look`, baseline | Longest observed parallel `look`, sliced |
| ---: | ---: | ---: | ---: | ---: |
| 17 | 0.41 s | 2.24 s | 0.28 s | 0.17 s |
| 161 | 3.45 s | 20.04 s | 3.33 s | 0.21 s |

The unfiltered 161-character preview took 0.20 s on the baseline and 0.69 s with slicing. After the filtered scan loaded the characters, the sliced assignment preview and confirmation each took under half a second and produced all 161 copies. The final scheduling change let cheap slices share a permitted scheduler pass and reduced the cold scan from 23.08 s to 20.04 s. Completion time still includes queued world ticks and synchronous offline materialisation. These are single passes in a disposable world. The large baseline stall blocked the observer's first command. The final scan collected 78 replies from that client.

The attendance variant used the same room for both connected players and left the other characters offline. Preview and confirmation produced two witness copies. A second preview found zero eligible recipients. The runtime monitor reported scheduler deferrals, heartbeat timings and prog IDs during these checks.

The native recovery test recorded one player-visible consequence effect before an authored loop exhausted its budget. The database retained the selected answer and the unresolved consequence. After restart, the event remained blocked. A staff acknowledgement created a recovery note and the player could finish the event without receiving the effect again. Deterministic tests also cover native scheduler exceptions, ordered deferral, effect-map consistency, nested prog failures and the interpreter's loop and collection checkpoints.

## Project profile and interruption tests

On 12 December 2026 the Windows Release engine ran disposable Wayfarer worlds on local MySQL. The baseline was `fd9ded8bf`. The first group used one owner and a shared location with two clients. Idle projects had no workers. The completion burst started with satisfied requirements, a zero reserve and no phase actions. A separate workload added a finite 200,000-iteration arithmetic prog to each of ten projects. The test tick was 30 seconds.

| Workload | Longest parallel `look` before | Longest parallel `look` with slicing and guards |
| --- | ---: | ---: |
| 10 idle | 0.709 s | 0.567 s |
| 100 idle | 0.554 s | 0.685 s |
| 1,000 idle | 0.317 s | 0.473 s |
| 10 finishing | 0.311 s | 0.268 s |
| 100 finishing | 0.268 s | 0.688 s |
| 1,000 finishing, observed through completion | 4.319 s | 0.472 s |
| 10 with a slow phase prog | 0.683 s | 0.473 s |

Slicing spreads the work over more world ticks. The baseline took 4.518 s in one scheduler pass. The sliced 1,000-project run had a maximum pass of 0.463 s and finished over about 30 s between first and last observed completions. The observer saw 113 replies. The first fixed-duration sample had 70 projects left after 45 s, so the table uses a repeat that waited for all 1,000. The longest economy analytics heartbeat was 441 ms before and 442 ms afterwards. These are single runs on a shared host, with socket polling around a quarter second and database sampling roughly once a second. Small workloads sometimes had worse response times. The large burst shows a responsiveness improvement under this load. Individual commands can still wait on synchronous work.

All ten slow progs finished in the baseline. With the limit, `debug performance` recorded ten budget failures for `ProjectPhaseAction` prog 800001, averaging 3.709 ms with a maximum of 8.221 ms. All ten projects remained pending at their first step.

A separate staffing test used cloned offline characters with one worker per project. Half of the workers volunteered. The rest earned 1d for a quarter hour at 4d per hour, paid from individual 10d reserves. In the 1,000-worker replay all projects reached the next phase, all workers were released and exactly 500 distinct workers earned one payable each. The remaining balances totalled 4,500d. The 10-worker replay likewise produced five wage payables. The fixed run included the idle phase-two projects from the baseline, so these checks qualify payment and phase behaviour separately from the latency comparison.

### Recovery checks

- A foreign key blocked final deletion after a commodity reward. Before the change the same project produced another 1,234 units on each boot. With the checkpoint the project remained visible at one confirmed step out of one. Repeated live retries, a later tick and a cold retry after removing the guard left the amount unchanged.
- A separate constraint refused checkpoint advancement after a reward had been written. The pending state and commodity mass survived restart. A player could not use the staff command. Staff retry and acknowledgement without a reason were refused. Acknowledgement with a reason recorded the account note and completed without replay. A second restart preserved the terminal result.
- A local phase prog activated the Wayfarer overlay with the owner offline. A separate personal project used the same prog as its finish hook. A blocked final deletion retained the worker and the confirmed hook. After the guard was removed a live retry released the worker, and a cold restart preserved the open crossing and cleared assignment.

## NPC and group profile

On 12 December 2026, two Telnet clients entered disposable MySQL copies of the Wayfarer fixture. The observer issued `look` while an administrator enabled and reset `debug performance`. Each run lasted about 35 seconds. The Release baseline included the project changes at `71eb7af6d`. These single runs on a shared Windows host include scheduling, network polling and unrelated world work. Compare the same scenario across builds. The two probes used different socket polling intervals.

Each neutral grazer group had one leader in the same room as the other groups and both clients. The threat predicate sent a marker to its target and returned false. The slow version also ran 200,000 arithmetic iterations after sending the marker. Markers seen by players sample only checks that reached them.

| Groups and predicate | Longest main scheduler pass before / after | Guarded calls / budget failures |
|---|---:|---:|
| 10 cheap | 30.0 / 30.5 ms | 588 / 0 |
| 100 cheap | 82.8 / 50.6 ms | 43,680 / 0 |
| 10 slow | 1,302.7 / 30.8 ms | 42 / 42 |

Both cheap scenarios preserved the player marker counts of 44 and 440. With the slow predicate, the longest single ten-second group callback fell from 505.1 to 17.9 ms. Each guarded decision stopped before reaching the player. The observer received no markers in this case. The longest remaining loop included an 832 ms log flush. A limit on predicates cannot preempt that work.

After shutdown the slow predicate was replaced with a cheap one on the same database. In 25 seconds after cold restart, 420 checks succeeded, the player saw 32 markers and all ten groups retained the same members, instance IDs, leader roles, alertness and action. Saving changed the XML formatting. The check compared the parsed state.

The individual NPC probe placed walking Wanderers in one room with a one-second wait. Their enabled prog sent a room marker and returned false, with the same optional arithmetic loop. The effect scheduler already yields between delayed callbacks. The useful signals here were time spent in that scheduler, managed allocation and passes leaving due work behind.

| Wanderers and predicate | Mean effect scheduler pass before / after | Maximum before / after | Guarded calls / budget failures |
|---|---:|---:|---:|
| 10 cheap | 0.031 / 0.036 ms | 0.31 / 1.12 ms | 74 / 0 |
| 10 slow | 8.66 / 1.15 ms | 129.6 / 11.4 ms | 72 / 72 |
| 100 slow | 35.17 / 7.89 ms | 38.6 / 27.0 ms | 720 / 720 |

With 100 slow Wanderers, the effect scheduler deferred due work on 140 of 140 passes before and 36 of 140 afterwards. Its managed allocations fell from 13.82 GB to 3.04 GB over the observation window. The early marker could still be seen on failed decisions. The engine reduced work by stopping the expensive predicates, so those results do not represent a speedup for successful execution of the same loops.

### Player response checks

The initial socket sampler accepted a status prompt that background messages could also produce. The tables above use server-side counters only. The slow scenarios were repeated from cold starts on the same fixtures. The group probe required the room title followed by the final prompt for every timed command. The Wanderer probe required both the title and the status line. The repeat used the final Release build for both workloads. The earlier group runs preceded one additional check for a staged performance claim at Wanderer expiry.

| Repeated workload | Verified replies before / after | Median `look` before / after | Longest `look` before / after |
|---|---:|---:|---:|
| 10 slow groups | 64 / 68 | 253 / 252 ms | 1,138 / 468 ms |
| 100 slow Wanderers | 69 / 68 | 52 / 52 ms | 263 / 261 ms |

The group repeat reduced the longest scheduler pass from 1,391.8 to 34.6 ms and the longest group callback from 448.6 to 18.3 ms. All 42 expensive decisions hit the limit. The 100-Wanderer repeat reduced mean effect scheduler time from 34.66 to 8.22 ms, with 720 budget failures and little change in command latency. The measurements show the cost of these specific workloads. They provide no general latency guarantee.

## Employment profile

On 12 December 2026 two Telnet clients used disposable MySQL copies of the Wayfarer fixture and an arena employment host. The Release baseline was `3fc777b85`. The observer required the room title and a following prompt for each `look`. These are single comparisons on a shared Windows host. One measures the automatic minute schedule and the other measures a synchronous administrator command.

| Workload | Longest confirmed `look` before / after | Relevant runtime maximum before / after |
|---|---:|---:|
| 100 due rules on one host | 2,570 / 453 ms | Main scheduler 2,610 / 456 ms |
| Same host after restart with cooldowns | 2,023 / 466 ms | 100 tasks retained in both runs |
| 10 contracts with 31 daily periods each | 6,560 / 741 ms | World loop 6,332 / 481 ms |

The rules had distinct keys and simple nonfinancial plans. The first runs created 100 pending tasks, 100 distinct keys and 100 cooldowns. The new run used 48 continuations. The interval between observing the first four tasks and all 100 was about 7.7 seconds. Median response time stayed near 175 ms. A cold restart and a further sweep produced no duplicates. A separate database constraint refused a single rule's cooldown write. The task and cooldown were absent after shutdown. Removing the constraint and restarting produced one task and one cooldown. These empty plans had no step rows to roll back.

`impdebug payroll 31` took 6.762 seconds before and 0.949 seconds afterwards. Both runs accrued 310 distinct one-day liabilities worth 310d. Immediate re-evaluation added none. No settlement or claim was requested. No bank transactions were recorded and item count stayed at 36.

A check constraint then refused the first daily period of an eleventh contract. In the baseline, a second evaluation persisted the other 30 days and a restart failed to recover the first. With batched writes both refused attempts left the original 310 liabilities intact. After removing the constraint and restarting, all 31 days accrued. Repeating the command and restarting again left 341 distinct payables worth 341d, each with one matching wage entry. The change prevents new gaps from this failure. [Review historical gaps separately](../Economy/Employment_Restart_and_Recovery.md#scheduled-tasks-and-wage-accrual).

The timing runs preceded the final checks for paused managers, payroll-dependent conditions, per-rule failure isolation and the collection/delivery exception. Automated tests cover those paths and a simulated lost shop purchase confirmation. The live profiles measured task creation and wage accrual only.

A separate live check on the final build rejected the first of two rules on the same employer. The second rule still created its task during that sweep. After removing the constraint and restarting, there were two distinct tasks and two cooldowns. The second task retained its original correlation ID.

## Agriculture and ecology profile

On 12 December 2026 two Telnet clients exercised disposable MySQL copies of the Wayfarer world on a shared Windows host. The Release baseline was `ee4860be0`. Both timing builds shortened only the agriculture schedule from 60 minutes to 60 seconds. Each world had 1,500 fallow fields with moisture 50 and 1,500 rooms with 10 forage units, capacity 100 and recovery 2. One client issued `impdebug heartbeat hour` once. The observer required the room title and a following prompt on every `look`.

| Observation | Before | After |
|---|---:|---:|
| Hourly subscribers including the regional service | 1,501 | 2 |
| Longest regular save | 665 ms | 302 ms |
| Longest world loop | 678 ms | 426 ms |
| Verified responses in the first 82 seconds | 160 | 159 |
| Median / 95th percentile `look` | 188 / 205 ms | 188 / 205 ms |
| Longest sampled `look` | 363 ms | 377 ms |

The new run used 93 continuations per pass, with 1,500 processed and zero skips, failures or outstanding entries in each. Both runs saved every field at 47 moisture and every room at 12 units before shutdown. A cold boot retained the same totals. The baseline observation lasted 82 seconds. The new run continued to 105 seconds to cover the last save. Save and loop maxima cover the full runs. The longest scheduler pass in each run included an unrelated economy snapshot of about 425 ms. Spaced command samples showed no improvement in typical response time and missed some save stalls.

On a second forage heartbeat in the updated build, the operator requested a graceful shutdown after four seconds. Exactly 272 rooms reached 14 and 1,228 stayed at 12. A further cold boot, login and shutdown preserved that split and all 1,500 field values. This exercise covered an interrupted sweep with a final save. Automated tests separately exercise a failed save between slices, removal and replacement, partial owner failure, overlapping ticks and changes to regional balances and rates. The live fixture had no recovering regional pools or planted crops.

### Continuous forage requests

A second comparison isolated the forage pass before the agriculture timer. Each run started with 1,500 rooms at 12 units. A player issued the next `look` as soon as the preceding room description and prompt arrived. These are single 35-second observations with a different request cadence from the first trial.

| Observation | Before | After |
|---|---:|---:|
| Verified responses | 131 | 133 |
| Median `look` | 254 ms | 254 ms |
| 95th percentile `look` | 266 ms | 266 ms |
| Longest `look` | 694 ms | 283 ms |
| Longest save | 668 ms | 273 ms |

Both worlds finished with all 1,500 rooms at 14 units and every field unchanged at 47 moisture. The trade-off is that rooms later in the pass wait for their turn to regenerate.

## Effect and heartbeat profile

On 12 December 2026 two Telnet clients exercised disposable MySQL copies of Wayfarer on a shared Windows host. The baseline was `5f88046dc`. All three Release builds included the same temporary load generator. One staff command started the following workload. The other client issued `look` continuously for 24 seconds, requiring a room title and prompt before sending the next request.

- Schedule 12,000 timers for an hour and 2,200 for a common deadline two seconds away. The first expiry cancels 4,000 long timers and moves another 4,000.
- Give one additional effect deadlines of four and five seconds to test replacement.
- At eight seconds, attach 80 one-shot second-heartbeat subscribers. Each requests a six-millisecond sleep, which took about 15 ms on this host.
- Save a 55-second effect on room 2, shut down gracefully after the observation window and cold start the server.

| Observation | Baseline | With indexed timers and sliced heartbeats | Final repeat with shutdown refresh |
|---|---:|---:|---:|
| Verified responses | 89 | 94 | 93 |
| Median `look` | 254 ms | 261 ms | 263 ms |
| 95th percentile `look` | 266 ms | 266 ms | 268 ms |
| Longest `look` | 1,274 ms | 267 ms | 280 ms |
| Cancel and move 8,000 timers | 484.79 ms | 4.25 ms | 6.69 ms |
| Longest effect scheduler pass | 486.07 ms | 6.08 ms | 8.79 ms |
| Longest main scheduler pass | 1,256.04 ms | 51.41 ms | 37.63 ms |
| Longest game loop | 1,263.56 ms | 96.69 ms | 66.18 ms |
| Last subscriber finished after registration | 2.28 s | 10.88 s | 10.97 s |
| Expiries of the twice-registered effect | 2 | 1 | 1 |

All three runs delivered all 2,200 simultaneous expiries and all 80 subscribers in order, with 8,000 long timers still scheduled. The updated heartbeat used 40 continuations and finished with no waiting ticks. The longest command delay fell, while later subscribers waited longer and typical command latency changed little. These are single observations under synthetic load. The sleep models an indivisible callback and the engine still waits for it to return.

The first comparison also exposed a persistence defect. Despite about 24 seconds of play, the baseline saved 53,892 ms remaining on the room effect and the first updated build saved 53,962 ms. Both used an early save made before the next periodic timer refresh.

The final repeat reused the updated test database after confirming the earlier effect was gone. With the shutdown refresh, the same effect had 29,825 ms remaining at the first stop. It expired exactly once after a cold start. A second graceful shutdown left the room's saved effect list empty. The test exercised a normal exit with a working database. It did not simulate a crash or a failed final flush.

## General FutureProg profile

On 12 December 2026 two Telnet clients exercised separate disposable MySQL copies of Wayfarer on a shared Windows host. Both Release builds used the ordinary engine and the same three authored progs. The baseline was `91fe8a4c7`. The administrator enabled performance reporting and reset it before each eight-second window. A second client issued one `look` at a time and required the room title and prompt in every response.

Prog 3710 printed a start marker, summed the numbers from 1 to 5,000,000, printed an end marker and returned the sum. Prog 3711 scheduled 3710 after 1,000 ms and printed markers around that registration. Prog 3712 returned 42.

| Run | Verified replies | Median `look` | Longest `look` | Longest game loop | Result of 3710 |
|---|---:|---:|---:|---:|---|
| Baseline `prog execute 3710` | 29 | 262 ms | 1,144 ms | 1,043 ms | Completed |
| Updated `prog execute 3710` | 28 | 254 ms | 1,279 ms | 1,224 ms | Completed |
| Baseline `prog execute 3711` | 30 | 258 ms | 682 ms | 668 ms | Completed |
| Updated `prog execute 3711` | 32 | 253 ms | 266 ms | 17 ms | Step limit |
| Updated `prog guarded 3710` | 32 | 262 ms | 266 ms | 11 ms | Step limit |

Both direct executions returned 12,500,002,500,000. The updated ordinary timing identified prog 3710 at 1,163 ms. The longest main scheduler pass during delayed execution fell from 659.70 ms to 10.35 ms. The delayed and guarded manual calls recorded one budget failure each, after 5.18 ms and 3.10 ms respectively. Each printed its start marker once. Neither reached its end marker. Both parent markers were present and the delayed warning identified the stopped child. There was no retry during observation. A subsequent guarded call to 3712 returned 42.

These single runs show the effect of stopping excessive work. Ordinary execution still ran the entire loop and the longest observed response increased in that comparison. Host load and warm-up varied, including an automated test run during the updated trial. The numbers do not establish typical throughput or isolate monitoring overhead. The surviving marker demonstrates partial execution. This fixture made no durable gameplay changes.
