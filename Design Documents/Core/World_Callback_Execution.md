# World callback execution and recovery

This work addresses [engine maturity finding F09](Engine_Maturity_Audit_20261114.md#f09-p2--synchronous-world-callbacks-and-progs-remain-an-operational-risk-boundary).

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

Ordinary FutureProg entry points keep their existing caching, recursion and other execution rules. The cooperative limit can be applied to another caller after it has a defined response to failure and partial effects.

## Active projects

The scheduled project sweep runs on the world thread. It snapshots the project and phase references, then starts at most 32 projects in a slice and stops starting more after 20 ms. It queues continuations behind other due work. The dispatcher skips deleted or replaced projects and projects whose phase changed while queued. One follow-up sweep can be pending. Additional ticks while backlogged coalesce. New projects wait for a later sweep. Server downtime earns no project labour.

A single project still runs synchronously, including worker checks, skill use, wages, native actions, offline owner loading and database saves. An individual call can exceed the slice allowance. Supplying the final material can also trigger completion in the command that delivered it. The interpreter limits apply to phase progs and `OnFinishProg` in either path. `debug performance` identifies them by prog ID and the `ProjectPhaseAction` or `ProjectFinish` call site. Start, cancel, labour impact and merit callbacks remain outside this limit.

Before an action can issue a reward, the active project records the ordered plan and marks the step pending. After it returns successfully, the engine flushes queued changes before advancing the saved cursor. If the world stops between those writes, the step may have made all, some or none of its changes. Ticks leave the project paused. Staff must inspect the actual result and use [project recovery](../Builder%20Guides/Projects_System_Builder_Workflows.md#recover-an-interrupted-project). Acknowledgement and the account note commit together. A confirmed boundary permits a retry of remaining work. A lost connection during commit can require a reload to establish the saved state. These guarantees begin with the first checkpoint on the upgraded engine.

## Periodic NPC and group decisions

The automatic heartbeat queues the five-second, ten-second, minute and hour event delegates on AI-controlled characters and the ten-second and minute group ticks. Other fuzzy subscribers run first. The queue starts up to 32 callbacks and stops starting more after 20 ms per slice, then schedules a continuation behind other due work. Each callback runs synchronously on the world thread. A large crowd can still cost time to enumerate. Group rosters, searches, native actions and hooks can each exceed the allowance.

The queue keeps one outstanding entry per bound delegate in arrival order. A later tick of the same kind for that instance merges into the waiting entry. Unsubscribing cancels pending work even when the same delegate is added again. A new subscription waits for its next generation. The complete NPC event travels together, including hooks and effect handlers on paused or hook-only NPCs. Manual heartbeat commands still dispatch synchronously. The queue is transient. A restart rebuilds subscriptions and does not replay missed events.

Each attached AI receives a separate allowance on each periodic event. One group tick shares an allowance across all members and candidates. A delayed walking, flying or arboreal wander evaluation gets its own allowance at expiry after checking attachment, pause, stasis, death, movement, combat and performance claims. For each allowance, the engine counts 50,000 steps or 50 ms cumulatively across the following Boolean checks, including nested progs. Each predicate call costs one step even on a static cache hit. Time in native work between calls is excluded.

- Wander enablement, destination and descent checks, and the pathing-enabled check on prog-target pathing AIs.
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
