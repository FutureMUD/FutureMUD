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
