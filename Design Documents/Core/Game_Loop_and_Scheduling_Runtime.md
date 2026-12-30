# Game Loop and Scheduling Runtime

## Runtime cadence

`Futuremud.StartGameLoop()` is the authoritative 250 ms game-loop cadence. Each iteration admits accepted TCP connections and applies transport events, then processes player commands, idler warnings, clocks, normal schedules, effect schedules, logging, closed connections, optional Discord work, and the periodic save flush. Remaining time is available to bounded pathfinding and lazy-load work before the thread sleeps.

The TCP server is event-driven. A cancellable accept task publishes new sockets to a pending queue; the game-loop network phase constructs their menus and control contexts before starting one asynchronous read pump and one single-writer output pump per connection. There is no dedicated polling thread or idle 100 ms wake-up. Socket tasks parse or transmit bytes only: connection admission, account and MXP mutations, commands, link-dead effects, and connection disposal remain game-loop work.

Complete commands enter a bounded sixteen-command channel. A full channel pauses the socket reader and relies on TCP backpressure, so commands are not dropped, reordered, or coalesced. The game loop retains its reusable randomized work list and executes at most one command per ready connection per tick.

An exception during player input aborts only that connection and prevents its remaining queued commands from executing. The normal game-loop disposal path detaches the controller. The failure retains the existing crash report, but diagnostic callbacks or log-write failures are contained too. Debug and Release builds use the same boundary; a player-command exception does not terminate the server process.

All text, prompts, and Telnet negotiation frames share one ordered output writer. Staged and queued output is bounded to 2 MiB and 256 frames per connection. A non-reading client that exceeds either limit is disconnected rather than being allowed to grow the managed heap indefinitely. Ordinary logout, timeout, and administrative closure drains queued output for up to two seconds; socket failure and limit violations abort immediately. Engine shutdown stops acceptance, allows connection drains for up to five seconds, and then aborts any remainder.

## Startup loading and readiness

Startup retains its dependency order and the character-materialisation gate. After jobs and world items are loaded, the NPC loader selects the same eligible identities and prefetches their tracked character/body graphs in batches of at most 1,024 identities using split queries. Empty included collections are marked loaded. The temporary character-root lookup is released after NPC loading; ordinary on-demand player loading and pending spell-activation checks remain in place. EF keeps its connection open only within the bounded outer startup database scope, avoiding per-command pool/session resets without changing global connection-reset policy.

Persisted exits have a temporary boot lookup. Overlay membership and endpoint checks still select the applicable exits; unknown IDs fall back to the database. Persistent topology updates invalidate the lookup, which is released after critical-exit preloading. Vehicle graphs use split queries to avoid sibling-collection multiplication; shop graphs already use split queries.

Every loader and the NPC/room completion hooks have `[BOOT]` timing lines. Shared interior population retains its existing per-prog coalescing and drains after placement and room completion hooks, before the listener is declared ready. Room-specific completion hooks remain separate calls, and online interior population retains its deferred scheduling. `Total Boot Time` and `LastStartupSpan` include completion hooks, interior population and Discord startup. The first completed game-loop iteration has a separate diagnostic; the ready message alone is not proof of a responsive login menu.

Native NPC controller setup commits queued new identities in dependency order through `FlushInitialisationQueue` before reading an unregistered instance ID. This does not drain unrelated dirty saves. Dependencies needed for the controller's character/body identity retain their existing initialisation phases; subsequent item creation, periodic saves and graceful shutdown keep their normal boundaries.

Within the scoped startup loader, late character/body/item identity reads initialise their dependency queue without draining unrelated dirty saves. Outside that scope they keep the previous flush boundary, and explicit `Flush` calls remain explicit full saves. Startup then performs a timed full persistence pass before readiness; larger dirty character groups prefetch the tracked graph once per batch. This avoids moving the old startup save cost into the first live autosave or shutdown.

## Schedules and heartbeats

The main and effect schedulers use stable min-heaps ordered by trigger UTC and insertion order. Each pass starts at least one due callback, then stops starting callbacks after 25 ms or 1,000 starts. Remaining work keeps its deadline and position. Repeating schedules catch up one repetition at a time. Each callback runs to completion on the world thread. The effect heap also indexes each schedule by reference. An effect instance has one current timer. Registering another timer replaces the previous one.

[Recurring calendar progs](World_Callback_Execution.md#recurring-calendar-progs-p1) run from clock listeners during the clock update. The heap dispatch allowance does not cover this work. Each occurrence has its own cooperative interpreter limit. Its database claim, save flush and next-time write are synchronous. Startup pauses due and interrupted entries for staff review.

`HeartbeatManager` is a one-second repeating schedule. Hard heartbeats retain their cadence and fuzzy heartbeats retain their five-generation distribution. Automatic dispatch yields between subscribers after 20 ms or 512 callbacks. The current group resumes before later groups or waiting seconds. Detaching a subscriber cancels its waiting turn. The [effect and heartbeat contract](World_Callback_Execution.md#effect-expiry-and-heartbeat-subscribers) describes cancellation, catch-up, manual dispatch, slow callbacks and recovery.

Automatic periodic events for AI-controlled characters and group ticks run in a shared FIFO after the other heartbeat subscribers. Each slice starts at most 32 callbacks and yields after 20 ms between callbacks. Pending events of the same kind for the same instance coalesce. Detachment cancels the waiting event. See [periodic NPC and group decisions](World_Callback_Execution.md#periodic-npc-and-group-decisions) for timing, hook delivery and failure rules.

## Demand-gated work

Static `GameItemHealthStrategy` items evaluate destruction when wounded and once during item login. They do not retain a recurring ten-second heartbeat because their status cannot change with time. Body-backed and item-component override health behaviour continues to own its existing periodic processing.

Track decay remains local to each room on the fuzzy-minute heartbeat. A room with no expired tracks issues no delete. The hourly global cap now uses the [maintenance service](Server_Maintenance.md) and the oldest registered track IDs across calendars. It leaves unregistered tracks alone.

The world starts its maintenance service after loading the required subsystems. Each second it may start one due job or finish the current one. Work that changes live objects stays on the world thread. Database-only batches use their own sessions and return any world updates for the next heartbeat. Shutdown drains an outstanding batch before tearing down the world. Absolute UTC schedules survive restarts. A missed interval makes one pass due. An unfinished claim pauses the task for founder review.

The [history jobs](Server_Maintenance.md#retention-settings-and-consequences) are disabled until scheduled. Their windows use real UTC dates. Command, shopper and closed-log work can run on an isolated worker. Closed-log previews use an index of engine receipts. Auction, restaurant and hospital passes recheck native state and apply committed changes on the game thread. Large auction documents and heavily used businesses can still affect tick time.

## Diagnostics

### Exception reports

Release startup and game-loop failures exit with status `1` after crash reporting, including a malformed `Connection.config` handled before world construction. Clean engine shutdown retains status `0`; command-line utility modes retain their own success/usage/failure statuses. Process supervision can use the exit status to distinguish a fatal failure from an orderly stop.

Release startup and game-loop failures, isolated player-input failures (both configurations), and unexpected email-worker exits use the shared `Server.ExceptionReporter`. Reports remain UTF-8 text files in the working directory with the `Fatal Exception` prefix. UTC timestamps and a unique suffix, combined with exclusive creation, prevent simultaneous reports from overwriting each other. The header identifies whether the process is terminating; the historical filename prefix also applies to isolated failures.

Every report includes a report ID, UTC time, engine assembly version, informational version (including source revision when embedded in the build), build configuration, actual .NET runtime, OS/process architecture, process ID, uptime, thread identity, current operation and a best-effort memory snapshot. Startup stages and game-loop phases are recorded before execution even when performance monitoring is disabled. Operation context flows through asynchronous continuations and is isolated between workers.

Ordinary reports retain `Exception.ToString()` and enrich nested exceptions, aggregate children and reflection loader exceptions. The reflection handler tolerates null type slots. Additional fields include HRESULT, MySQL codes/SQL state, tracked EF entity metadata/table/state/primary keys/modified property names, XML/JSON locations, socket/HTTP classifications and file/type load identifiers. EF reporting never queries the database or dumps non-key property values. Extra diagnostics are bounded to 64 distinct exception nodes, 32 EF entries per exception, 64 modified property names per entry and 4,096 characters per field; truncation is labelled. Original exception text is retained without that field limit.

Optional context callbacks are independently guarded. Player reports include input, account, character and room IDs, character description and editing target identifiers; a broken description cannot suppress the original exception. Effect loading and scheduled callbacks attach operation/owner context and rethrow the original failure (unknown effect types retain their original lookup error as the inner exception). Schedule removal and retry behaviour are unchanged. Other callers can annotate `Exception.Data` with `Operation`, `EntityId`, `EntityType`, `DefinitionId` or `RequestId`; only these keys are exported, using bounded scalar values without arbitrary object serialization. This is contextual annotation, not automatic instrumentation of every definition loader.

File failures fall back to stderr. The existing Discord crash notification receives the report through the existing connection when available; notification failure cannot invalidate the local file, and notification is still attempted if the file cannot be written. Background worker notifications are queued for delivery by the game loop, so workers never access the Discord connection concurrently. Pending notifications are also drained after the email worker stops and during Release final shutdown; fatal/player reports retain direct delivery. No external reporting service is introduced. Reports can contain player input, exception messages, paths and primary keys: treat them as sensitive local diagnostics and review before sharing. Email worker reports additionally omit exception messages/data to preserve the email privacy contract described in [Outbound Email Delivery](Outbound_Email_Delivery.md).

Reporting is best-effort: stderr can also be unavailable, and catastrophic process failures such as stack exhaustion or forced termination cannot be guaranteed a managed text report. No database access, world traversal, forced collection or diagnostic monitoring activation is performed by the shared formatter.

Senior administrators can use `debug performance`, `debug performance on`, `debug performance off`, and `debug performance reset`. Monitoring is disabled by default and is in-memory only. When enabled it records loop and scheduler timing, allocations, memory/GC state, heartbeat callback timing, effect expiry timing by concrete type, subscriber counts, network bytes and operations, queue high-water marks, connection counts, slow-client disconnects, and transport errors. Network aggregates are atomic and never retain connection instances. Diagnostics do not create persistence records or alter runtime scheduling behaviour. The heartbeat report also shows the active cadence, waiting seconds, continuations and cancellations. Continuation and cancellation totals cover the lifetime of this server process.

The [synchronous persistence breakdown](World_Callback_Execution.md#synchronous-persistence-profile) separates command log preparation, database writes, custom loggers, save initialisation, owner calls and economy snapshots. It covers explicit saves during gameplay as well as periodic saves. A long owner call can therefore appear under commands or clocks even when the loop's `SaveFlush` line looks healthy. The diagnostics retain type names and aggregate counts. They do not retain the commands, objects or accounts.

`debug census [loaded character id]` reports current Actors, CachedActors, NPCs, Bodies,
and distinct current body objects attached to actors/cache/NPCs. `Bodies` is the separate
detached-body registry; ordinary actor construction does not populate it. It also reports
main/effect schedule heap counts and every hard/fuzzy heartbeat cadence, including all
five stored generations. An optional exact loaded character ID adds the actual quit,
deleted, combat-join, death, movement-start and movement-stop delegate counts and loaded followers. It never resolves
an unloaded character or fires callbacks. These snapshots support before/after lifecycle
qualification; retained historical database rows are measured separately. Run this staff
diagnostic on the game-loop thread, as with the existing scheduler diagnostics.

`debug scheduler` also identifies each queued effect's concrete type and its actual
owner's framework type and 64-bit ID, alongside the existing remaining duration and
description. It reads the queued objects directly without loading entities or firing
callbacks. Use it to distinguish a lingering summon schedule from an ordinary timed
effect on a retained actor or body.

## Boundaries

This runtime model intentionally keeps the 250 ms game loop, save/log cadence, heartbeat frequencies, Telnet protocol, and one-command-per-ready-connection behavior. `IServer` and `IPlayerConnection` remain source-compatible; event-driven implementations advertise optional async lifecycle interfaces, while synchronous implementations retain their existing entry points.

The listener binds to the IP address and port on the first two lines of `Connection.config`. Its optional third line is a comma-separated allowlist of trusted PROXY protocol senders. Two-line legacy files trust loopback (`127.0.0.1` and `::1`) so the recommended same-host `MudClientProxy` deployment preserves the browser's real address. A blank third line disables the trust boundary. PROXY headers from any other peer are treated as ordinary Telnet input, so operators must list only the exact private proxy addresses they control.

The trusted proxy address is resolved before admission and flood accounting. The resulting client address is then used by `PlayerConnection`, the database-backed site-ban check, duplicate-registration checks, and the TCP flood window. Consequently the `Bans` table remains the single authoritative ban list for direct Telnet and WebSocket clients; the proxy does not maintain a second list that can drift.

TLS termination, Discord transport, callback coalescing, and individual callback execution time limits are outside this runtime boundary. No networking state or diagnostic session is persisted.
