# Operating AI Controlled NPCs

Use this guide with [the builder walkthrough](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md), [how the controller works](Embodied_NPC_Controller.md) and [tiered thinking](Tiered_NPC_Thinking.md).

## Support boundary

Size a trial by **how often NPCs wake and how many requests each turn needs**. A world can have 25 active NPCs and only one deciding what to do. One public remark can also wake all 25 at once. Ten simultaneous replies were an initial test case. There is no ten-body population cap. Use one running game process per database and measure the busiest scenes before expanding the cast.

The model chooses the character's purposes, beliefs, plans, tactics, words and silences. Treat its claims about what happened as fallible. Check native objects, membership, knowledge and hearing state for real changes. No text grants a right. A supplied profile, valid configuration and available key cannot guarantee a particular model is offered to your project, meets a deadline or makes a good decision.

Keep a human fallback for a service that players rely on. A visitor must be able to find directions, obtain essentials or get a hearing from another source. Use normal NPC AI for background populations. Group AI and competing autonomous controllers on the same body are outside this release.

## Commission a world

1. Back up the game. Use the release's normal database installation or migration process. Verify the default with `ai agent setup` and `ai agent policy show`. Fresh worlds start with the external NPC service off. Check upgraded games for previously enabled settings **before** connecting them to a provider.
2. Decide what players are told, who can inspect memories, what you will retain, and how players can reach staff. Test the player privacy command and a staff takeover in an isolated copy. Limit provider credentials to the game service and the appropriate project. Keep keys out of prompts, screenshots and logs.
3. An implementor configures the existing world OpenAI key, models, request limits and daily allowance. Set the service off while commissioning a new world. On an established world change an inactive definition in isolation. A world switch affects every enabled definition.
4. Create only the profiles needed. The example below is a starting point for a staged test. Replace the model placeholder with an available model that supports the required tools and effort. Choose a daily limit appropriate to your own budget.

```text
ai agent policy active off
ai agent policy model standard <model-id> default
ai agent policy tier standard 40000 1536 60 160000
ai agent policy world 480000 3
ai agent thinking profile starter village
ai agent thinking profile level village appraisal on default default 8000 512 20
ai agent thinking profile level village routine on default default 24000 768 24
ai agent thinking profile level village reasoning on default default 40000 1536 16
ai agent thinking profile show village
```

5. Follow the [builder guide](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md) for one named NPC. Use `ai agent check` and `ai agent simulate <npc>`. Check each required event at the appropriate thinking level, including a crowded room. Start with no timer. Review who else has an active definition, its behaviour when unattended and its spending limits before an implementor runs `ai agent policy active on`.
6. Ask a test character to talk to the NPC and verify the response in the game. Verify an unavailable action is refused, a participant can opt out, and a disabled NPC stays quiet. Restart once and check the same body, plans, grants and policy. Enable additional characters in small batches.

The static configuration key is `GPT_Secret_Key`. The world policy only reports whether a key is configured. If you need the older ambient-speech classifier, configure `ai agent policy attention <model-id> default 4000 512` separately. Tiered characters use their event routes. A tiered definition may specify a different model and effort at each level. The lowest *limit* across world tier, profile and definition wins. A zero profile or override limit inherits the enclosing limit. An override cannot turn on a level that the world profile disabled. A profile is shared, so check its other users before changing it.

## Know what is happening

| Question | In-game check |
| --- | --- |
| Is the service accepting work? | `ai agent health` shows current and peak load, expiries, backoff, pending accounting, timings and today's allowance. |
| Why is one NPC silent? | `ai agent health <npc>`, `ai agent status <npc>` and `ai agent check <npc>` distinguish the world, the definition and the particular body. Check controller conflicts, level routing, room, privacy and native authority. |
| What could this body do? | `ai agent simulate <npc>` lists events. Try one with `as routine` or `as reasoning` to compare possible observations and tools without a call. |
| Which route, tool and outcome were actually used? | Senior staff can use `ai agent trace <npc>`. Trace timestamps include milliseconds. Follow one turn number through Queued, Reserving, Submitted and Received. Subtract the configured debounce from the first interval to estimate the time spent waiting for a slot or the next scheduler visit. The Submitted to Received interval includes the provider and game polling. Check the action receipt and the game before assuming a plan succeeded. |
| What does it think happened? | Senior staff can use `ai agent plan <npc>`, `mood`, `messages` and `recall` under `ai agent`. Private plans and saved memories can be wrong. See `ai agent help memory`. |

Read the median, 95th percentile and maximum in milliseconds for up to 512 recent samples per row. The rows use different samples and some overlap. Avoid adding the percentiles. These counters and turn traces start afresh when the game restarts. Saved intent, operator holds, selected memories and today's request ledger survive restart.

| Timing in `ai agent health` | What it measures |
| --- | --- |
| NPC processing | Time spent on the game thread during a regular controller visit, including idle visits. See **Idle handoff work** for callbacks during spare time. Compare with the whole game loop in `debug performance`. |
| Delay past 200 ms cadence | How late the game reached the controller. The ordinary game loop aims for a pass every 250 ms. |
| Queue after debounce | Time from a queued request becoming due until it is selected. Check call slots, competing wakes and busy bodies. |
| Admission and durable charge | Time from queueing a reservation to the worker completing it, including earlier writes in the same queue. |
| Admission through game thread pickup | Time from starting a reservation to the game thread collecting its result. Includes the row above, any deferred retry and the wait for a free handoff. |
| Idle handoff work | Game-thread work collecting receipts and rechecking decisions during spare time between ticks. Excludes time asleep. |
| Provider and polling | Time from dispatch to when the game processes the result. The provider may have finished earlier. |
| Handling reply | Checking the reply, carrying out any action, saving its outcome and queueing the final usage. |
| Settlement and retries | Worker queue and database time for each usage update. Each retry has its own sample. |

Read **Reserving** and **Running** together against the request limit. A body waiting for its reservation still owns a slot. **Settling** counts completed or withdrawn calls whose accounting is being confirmed. A brief nonzero value is normal. A rising failure count with a suspension warning means the service is holding new admissions until the ledger catches up. Use `ai agent trace <npc>` to distinguish a turn waiting for a reservation from a request submitted to the provider.

## Spending and time

- A request reserves the serialized UTF-8 byte length plus 64 for framing and the full output cap. This conservative local bound can be much larger than actual tokens. An input bound of 12,800 and an output cap of 1,024 require 13,824 tokens of headroom before submission. An exact provider usage report of 2,500 input and 200 output settles that reservation to 2,700. Limits govern tokens. Prices may vary by model.
- The request ledger uses UTC hour and day windows. It records the definition and NPC body. Check both the world and body allowance. A level's own hourly allowance also applies. If the shared hourly allowance is greater than one, ambient traffic leaves an opportunity for other events. This cannot reserve daily tokens or guarantee a response.
- Discovery, reading, planning, escalation and acting can each require a request. An embodied turn has at most six rounds and a single deadline. If a continuation is too large, a final choice may fit by dropping schemas while retaining history and the current target scope. Rehearse a busy scene. If the first request barely fits, try fewer grants, shorter prompts, a smaller context or a larger permitted limit.
- Model calls and the [accounting worker](../../MudSharpCore/NPC/AI/NpcAgentAccounting.cs) run off the game thread. The game thread observes the world, builds prompts, rechecks authority and carries out actions. It still saves consequential action checkpoints synchronously. A scheduler visit can handle up to two replies and queue up to two reservations under a soft 20 ms budget. A single slow operation can exceed the budget.
- A completed reservation can interrupt the normal inter-tick sleep. The game only uses spare time and keeps a small margin for revalidation. Up to two handoffs can run across a visit and that idle period. No database acknowledgement is required for the next network poll. A late confirmation still has to meet the original decision deadline.
- The world queue holds 128 waiting turns with up to eight per body. Each body can have one reservation or provider call active. For fresh work, Appraisal goes first, then Routine, then Reasoning and legacy decisions. Every other selection gives first opportunity to work waiting at least three seconds. Within a priority the scheduler rotates across definitions, bodies and visitors. A busy Reasoning call keeps its existing slot until completion or retirement.
- Admission locks the world policy row and counts in-flight requests across midnight. The game can reuse totals for a settled portion of today's ledger, ending before the oldest unfinished request of the day. It reads all subsequent charges and the live policy inside each admission transaction. A slow early request therefore keeps later replies in the live calculation even when they finish first.
- The process rebuilds those totals on the first check of each UTC hour and after 512 checks. With more than 1,024 distinct definition and body pairs in the settled portion, it uses a full calculation. Restart also rebuilds from MySQL. The ledger is authoritative. Leave its rows to the engine and change limits with the policy commands.
- One transaction records the maximum charge, submission marker, thinking level and any due review on the reservation. Older character effects contribute their pre-upgrade level counts for the rest of the same UTC hour. At the first successful admission of each UTC day or process, settled older rows are pruned except for review receipts still inside their 30-minute window. Keep external accounting for longer histories.
- The transport makes a single submission attempt. A known failure before handoff releases the reservation. If the provider might have received it, missing usage is charged conservatively. Treat **uncertain** as potentially spent. A late answer cannot act. An accounting failure pauses new admissions during retries. A retry cannot overwrite a completed settlement. Startup settles abandoned reservations without resubmitting them.
- The game saves an unconfirmed action before acting and a receipt afterwards. For an effects-only primary-body save, one parameterised MySQL statement updates the character and the matching instance together. Plans, sleep, secondary bodies and coupled court or memory changes keep their existing persistence paths.

### What must be saved before a call

Normal effect changes already mark the character for the [ordinary save queue](../../MudSharpCore/Framework/Save/SaveManager.cs). The [game loop](../../MudSharpCore/Framework/Futuremud.cs) normally flushes it every ten seconds. A queued item's `Save()` stages changes. The manager writes the batch synchronously afterwards. The [failure hook](../../FutureMUDLibrary/Framework/Save/ISaveable.cs) lets an owner prepare to retry. An item leaving the queue gives no confirmation that its changes are durable.

The character save queue coalesces mood changes, the local copy of a review receipt and first-time binding when there are no old plans to migrate. A crash before the next flush can lose a recent mood change. Transferring an existing plan, deleting private material and saving action checkpoints still use immediate persistence. The first action checkpoint prevents a repeat if the outcome is unknown. The second records the actual result.

The [request ledger](../../MudSharpCore/NPC/AI/NpcAgentStore.cs) runs through one serial writer per world. It uses independent database sessions and receives only accounting data. Character XML, live objects, prompts and provider credentials stay out of the writer. A reservation must commit before submission. Back on the game thread the controller rechecks the body, permissions, scene, plan, reviews and deadline. A known unsent request releases its charge, including the level allowance and review. Uncertain submissions keep their charge. Finished requests queue settlement immediately, ahead of later reservations. There is no need to force a world save.

## Stop and recover

| Problem | Response |
| --- | --- |
| One body is stuck or needs a human | Senior staff run `ai agent pause <npc>`. Check for outstanding native proposals, movement, agreements, activities and obligations. Resolve the real state before `ai agent resume <npc>`. Pausing one body keeps its memories and leaves other copies running. |
| A definition has incorrect permissions | Open it with `ai edit <definition>` and use `ai set active off`. Correct the grants or rooms, rehearse, then re-enable. A definition may control several bodies. |
| Provider outage, overload or unexpected spending | An implementor runs `ai agent policy active off`. Check `ai agent health`. Give players the alternate service. Check the provider, database and effective models. Reopen deliberately with one supervised character. |
| An action is pending or unconfirmed | Inspect the relevant native record. An accepted proposal, an action starting and a completed result mean different things. Reconcile before retrying. Do not repeat a transfer or legal ruling just because the model did not receive a reply. |
| Database delays or rejects admission | The NPC holds its slot while waiting. Connection and command timeouts for accounting are capped at five seconds each. A refused or expired admission sends nothing. Check the failure counters, database availability and the original deadline. |
| Database rejects final usage | Admissions pause. The writer retries failed settlements after five seconds. The provider request is never repeated for an accounting error. |
| Provider request ignores cancellation | Its result is retired. A bounded number may still drain while fresh work proceeds. Admission pauses at the retirement limit. Stop the service and investigate a persistent backlog. |
| Repeated local refusal | Use `ai agent simulate <npc> <event> detail` as senior staff. Check hands, access, body capabilities, diet, visibility, allowed rooms, native role and the exact participant. Tool choices are rechecked at execution. |

After the game loop exits, the server gives pending accounting up to five seconds to finish. It cancels unsent requests and ignores late provider actions. At startup, abandoned slots are released. A reservation that may have reached the provider counts at its reserved amount if no final usage was saved. This includes a crash between committing the reservation and releasing a cancelled call.

A stop revokes pending decisions and controller-dependent delayed permissions. It cannot undo a completed game action. An animal still metabolises. A native offer, party, custody outcome or course of treatment may need human attention. Check consent and native status before taking over. Do not force another independent AI to take over the body's choices during a provider outage. For a manual trial, pause the judge, verify the docket, which findings are final, counsel, custody and the current phase. A qualified judge can continue under the game's own rules. Check release or detention after disposition. See [court operation](Embodied_Court.md).

## Player information

Tell players before the first external call. For example, adapt this notice to the game.

> Some named characters here use an external AI service. What they perceive, including names, words, actions, items and earlier encounters, may be sent to that service. They can remember information across visits. Use `npcprivacy on` to pause AI Controlled NPC decisions in your current room while this body is there. Type `npcprivacy` for your setting or `npcprivacy off` to withdraw your request. Contact staff to have stored information reviewed or to continue a scene with a human.

This is a room-level pause for the current player body, including another player's request in the same room. It persists on that body. Other playable bodies have their own setting. It applies to this subsystem. It cannot withdraw an earlier submission, erase a memory, stop ordinary simulation or change Storyteller and other services. Responses requests use `store: false`. Apply your own provider agreement and game policies for external data handling.

Use senior administrator authority to review a nearby NPC's current body and definition. The number in the example is the player's character identity. A visible person also works. Check the exact body and definition first.

```text
ai agent memory keeper status
ai agent memory keeper list 4565
ai agent memory keeper list general
ai agent plan keeper
ai agent recall keeper
```

- Turning off character or general memory stops its use. The stored rows can still be inspected. Reducing limits can trim existing rows across other bodies.
- `ai agent memory keeper delete 43 confirm` permanently deletes one note. Correct an incorrect recollection by removing that note. The NPC can learn again.
- `ai agent memory keeper forget 4565 confirm` removes linked notes and structured information for this person, including associated commitments and mood evidence. Check other definitions and bodies separately. Examine free text in general notes and plans for indirect mentions. This command cannot identify every reference by meaning, erase another character's records, undo a court record or rewrite prior logs.
- `ai agent memory keeper clear character` or `clear general` clears the selected note store for that body and definition. These are destructive operations. Do not use a bulk clear to diagnose a missing memory.

Use `health` and `status` for operational checks. Limit private views to staff who need them. Debug builds alone allow an implementor to use `ai agent debug keeper 1` for one minute, up to five minutes. Only one subscription is active per world. The selected implementor receives the request and response bodies directly. Stop with `ai agent debug off`. Key redaction leaves private role, plans, dialogue and observations visible. Keep this off except for controlled tests and protect client scrollback. Use Release builds for hosted games.

## Capacity measured during V1 development

### Real OpenAI calls with competing turns

In a disposable Debug MUD with MySQL we used `gpt-6-luna` for all three levels, with effort `none` for Appraisal and Routine and `medium` for Reasoning. Three clerks worked out separate duty rotas. Once all three calls were in flight, a player told a watchkeeper about a safe arrival (direct to Appraisal) or asked a greeter to welcome a courier (direct to Routine). For the quiet comparison the clerks had no work. We alternated conditions and checked each turn against its submitted request and actual usage.

These medians start when the NPC heard the event. They include speech debounce. Appraisal ends at its first decision, which can be silent or lead to another call. Routine ends when the NPC spoke in the game. A player also experiences network and input processing time.

| Speech debounce | Reasoning calls at event | World slots | Trials per level | Appraisal decision | Routine speech |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 2 s | 0 | 3 | 4 | 3.48 s | 3.35 s |
| 2 s | 3 | 3 | 4 | 3.25 s | 3.12 s |
| 2 s | 3 | 4 | 4 | 3.23 s | 3.15 s |
| 250 ms | 0 | 3 | 3 | 1.29 s | 1.29 s |
| 250 ms | 3 | 3 | 3 | 2.32 s | 2.35 s |
| 250 ms | 3 | 4 | 3 | 1.57 s | 1.30 s |

- With two seconds of debounce, all three slots were still busy when the quick turn became eligible in only two of eight trials at the three-slot limit. Small differences between the medians here are within the observed variation.
- With 250 ms of debounce, all three clerks were still busy in every loaded trial. At the three-slot limit, median time from eligibility to dispatch was 806 ms for Appraisal and 1,061 ms for Routine. With a fourth slot it was 13 ms and 16 ms respectively. The fourth slot is shared. Another Reasoning turn could also take it.
- Across these 42 turns, 18 of 21 Appraisals escalated to Routine and three ended immediately. When all three slots were occupied at the event, the entire turn starting at Appraisal took a median 4.33 s with two seconds of debounce and 2.95 s with 250 ms. All 21 direct Routine turns spoke.
- In two additional trials we gave six clerks work and used three slots. Each quick turn took the next available slot ahead of three older Reasoning turns. Appraisal decided at 3.09 s and its Routine follow-up chose to wait at 3.87 s. Direct Routine spoke at 2.34 s. Priority cannot interrupt a running call.

For a burst test, one player asked the room to answer a roll call. With three slots and a two-second debounce, ten Reasoning listeners replied between 3.41 s and 9.65 s (median 6.81 s). With 25 listeners the first, median and last replies came at 3.10 s, 9.39 s and 15.36 s. Each room size was tested once.

The session including warm-up used 201 real calls and 377,332 tokens. All 201 settled with known usage. There were no expiries, provider failures or failed writes. Median admission through game thread pickup was 6.9 ms, with a 95th percentile of 15.0 ms. Provider and polling took a median 2.05 s across levels.

For a quick conversational response, try `ai set debounce 250 milliseconds` on selected definitions. Allow spare capacity at typical load and watch `ai agent health`. Shorter debounce gives players less time to combine several lines into one turn and can increase usage. These small samples cover brief prompts and replies on one provider profile. They give no guaranteed response time for a larger scene or a slower model.

### With asynchronous request accounting

We measured player input to visible speech on a disposable Debug MUD with real MySQL, three request slots and a two-second debounce. A loopback provider waited 450 ms per call and selected one short spoken reply. Each row gives the median of three warm bursts, with the same 25 bodies present and only the indicated number active.

| Active listeners | First reply | Middle reply | Last reply |
| ---: | ---: | ---: | ---: |
| 1 | 2.99 s | 2.99 s | 2.99 s |
| 10 | 2.98 s | 4.00 s | 4.70 s |
| 25 | 2.98 s | 5.40 s | 7.86 s |

The service-off control produced no calls. The cold burst of 25 and all nine warm bursts produced 133 calls, 133 replies and 133 settled charges. The rolling median time from queuing the write to picking up the decision on the game thread was **10.1 ms**, with a 95th percentile of **20.4 ms**. This includes the worker's median **7.8 ms** for admission. Settlement took a median **4.2 ms** in the background. The game can pick up an approval during spare time between ticks. If a write takes longer, the next tick can proceed with the NPC still waiting.

After adding 12,000 earlier settled calls and restarting, all three groups of 25 replied. The last replies took 9.02 seconds cold and 7.86 and 8.21 seconds warm. In a separate queue of 20 Reasoning requests, a later interruption reached Appraisal on call 12 and Routine on call 14. All 22 calls settled. Queue order depends on when turns become eligible. An urgent turn still needs a free slot.

These timings include client sampling, unrelated game work and ordinary tick variation. They do not predict provider latency or isolate a speedup over the earlier trials. Time spent saving the outcome of an action still contributes to game-loop work.

### Earlier measurements

These first measurements predate the [database and scheduling changes](#what-25-active-npcs-cost). They are local Debug results for sizing a trial. They used a loopback Responses fixture, a real MySQL database and native speech in one crowded room. The fixture waited 450 ms, chose one short speech per listener and returned a synthetic usage of 120 input and 30 output tokens. Three simultaneous calls were allowed. The table measures player input to visible speech, including the initial two-second debounce. Timings vary with the machine and other database work.

| Trial | First audible reply | Last audible reply | What happened |
| --- | ---: | ---: | --- |
| World off, 1 / 10 / 25 listeners | — | — | No submissions or replies |
| 1, cold then warm | 3.34 / 3.02 s | 3.34 / 3.02 s | One reply each |
| 10, warm | 2.96 s | 5.42 s | Ten replies, no reported game loop overruns |
| 25, two quieter samples | 3.04 / 3.00 s | 10.04 / 10.32 s | All replied, one loop overrun per sample |
| 25 after restart, two model settings | 3.23 s | 9.79 s | 25 replies plus one periodic wait |
| 25, repeated mixed settings | 3.02 s | 13.48 s | 25 replies, one overrun |
| 25 during other database work | 3.16 s | 16.94 s | 25 replies, five overruns and an 883 ms maximum game loop |

The client command probe's 95th percentile for the warm ten-listener run was 215 ms, compared with 251 ms with ten disabled. These are sampled command round trips. They include command polling and scheduling. They do not establish a speedup or measure real provider performance. Twenty-five simultaneous listeners belong in a stress test. An unattended interaction with exploration, plans and multiple tool rounds can cost many times a single spoken reply.

A later check on the integrated controller repeated the 25-listener, two-model sample. One remark produced 25 submissions and 25 replies in 3.36 to 10.72 seconds. Four rapid remarks by the same visitor were combined into a single turn per body and produced 25 replies in 3.24 to 10.05 seconds. Three slots filled. No turns expired and the game reported no loop overruns in those two samples. The 95th percentile delay in the queue after debounce was still 7.31 seconds for the single remark. All these calls were to the scripted provider. Turning the world off produced zero requests under the same single remark.

### What 25 active NPCs cost

The population count alone is a poor guide to latency. With three free request slots, 25 simultaneous one-request turns need at least nine waves. Even with perfect scheduling that takes at least 2 + 9 × 0.45 = **6.05 seconds** from the remark to the last response in this fixture. Real slots remain occupied until the game processes replies. If several replies finish together, durable writes and the shared time budget can defer the next admission by another game-loop pass. Idle bodies use no request slots.

A follow-up local test used two fresh copies of the same room and 25 active NPCs, with 20 using one definition and five using another. The Responses fixture, two-second debounce, three slots and 30-second deadline were identical. Each scripted turn used one Reasoning call and one native speech action. The baseline was the V1 controller at `e2218a414`. The revised controller combines admission writes and can refill a freed slot between replies. Model choice, wake policy and spending limits were unchanged.

| Workload | V1 baseline | Revised controller |
| --- | ---: | ---: |
| Address a different NPC every second, median wait for its reply | 3.06 s | 3.14 s |
| Same 25 directed questions, 95th percentile | 3.44 s | 3.47 s |
| One remark heard by 25, quiet database, median first reply | 2.98 s | 3.07 s |
| Same remark, quiet database, median last reply | 10.32 s | 8.61 s |
| Same remark during a separate database import, median last reply | 11.38 s | 11.38 s |
| Request ledger statements per warm burst, including one health check | 301 | 126 |

Each burst row summarises three warm runs per build. The client sent a room look roughly every 350 ms. The directed trial used 25 questions per build and sampled replies about every 60 ms. Across the two builds, all 300 burst requests and all 50 directed questions received one reply each. The small differences in individual waits are hard to distinguish from ordinary game-loop variation. The last request reached the fixture about 1.7 seconds earlier on quiet MySQL and 0.4 seconds earlier during the import. Under load, time to the last visible reply was effectively unchanged.

We also ran an earlier comparison in reverse order before adding reuse of settled totals. The median last reply moved from 9.29 to 8.21 seconds on quiet MySQL and from 12.06 to 10.69 seconds during the import. The quiet result improved in both comparisons. A faster finish during database pressure was less consistent.

That comparison used private MySQL 8.0.45 with a 128 MiB InnoDB buffer pool, binary logging and durable commits. During each busy run a copy was imported into a **different schema on the same instance**. InnoDB recorded zero row-lock waits and zero log waits across the twelve warm bursts. In the 24-second burst windows, file syncs per sample increased from 926–1,714 to 16,712–18,791. There were 15 waits for free buffer pages during the imports and none in the quiet samples. Across the six windows in each condition, the median of the game's average explicit commit times rose from 3.37 to 4.44 ms. This points to shared storage and buffer pressure. It does not establish the cause of every delay.

In the original 16.94-second run, the longest controller visit took 874.5 ms and the slowest game loop took 883.2 ms. The 95th percentile wait after the initial pause was 12.71 seconds in the queue and 0.74 seconds for the provider including polling. These are separate rolling samples. No database wait trace was captured for that incident. The later runs also showed some long ticks in room and item processing.

For the same tiered speech, that version reduced six commits to four. It saved admission once, recorded the action before and after speech, then settled usage. The common effects-only update avoided loading two full records.

#### A busy day's budget checks

On a second disposable world, we added 12,000 earlier settled requests for other NPCs. Every burst still made 25 calls and produced 25 replies. This table gives the median across three warm bursts per build. The server also processed other game work, player command probes and one full budget report during each sample.

| Measurement | V1 baseline | Combined writes and queries | With settled totals reused |
| --- | ---: | ---: | ---: |
| Ledger row fetches reported by MySQL | 640,082 | 334,301 | 26,596 |
| Time to the last visible reply | 9.97 s | 9.27 s | 8.56 s |

The new timing counters showed a median of 14.7 ms per admission with the combined query alone and 5.4 ms after reusing settled totals. These are rolling medians for the two runs. The first admission in a new process or UTC hour can still be slower. A large wave of overdue work can fill the queue even when the ledger is fast.

#### When extra slots help

A separate run kept the 25 listeners, larger ledger and two-second debounce. With the scripted provider taking 450 ms per call, the last reply took 8.24 seconds with three slots and 8.58 seconds with eight. The extra slots made little difference in that pair. With **two seconds per call**, three slots took **21.17 and 21.53 seconds**, while eight took **11.01 and 11.07 seconds**. We reversed the order for the second pair. Each run returned all 25 replies.

Choose concurrency from the time spent waiting on calls and the provider's rate limits. The slow three-slot runs took longer than a 20-second speech deadline would allow. The fixture used 30 seconds. Turns with several model calls need more headroom. Keep the initial delay short for direct conversation where appropriate. Reducing the number of ambient listeners helps the whole queue.

### Diagnosing a slow scene

- Check `ai agent health` while the scene is busy. If queue time grows while slots are full, inspect the number of simultaneous wakes and tool rounds. Increasing slots can help when most time is spent waiting for the provider. Recheck model quotas and the game loop after changing them.
- If admission, reply handling or settlement gets slow, compare MySQL commit latency, `Innodb_row_lock_waits`, `Innodb_row_lock_time`, `Innodb_buffer_pool_wait_free` and `Innodb_data_fsyncs` over the same interval. These are instance-wide counters. Use differences, account for other schemas and keep large imports away from play hours when practical. Keep durable writes enabled.
- If the game loop is slow while NPC processing stays short, check the other phases and heartbeat callbacks in `debug performance`. Use matching sample windows. The health view is a rolling history and can still show an earlier maximum.

Before scaling up, repeat this measurement on your own hardware and representative models. Measure a busy scene both with and without the service. Include an idle interval, ordinary player commands, one noisy participant, a delayed answer and an interrupted action. Compare the server's normal game loop timings, `ai agent health`, the provider ledger and the actual time players wait. Reduce ambient attention or timer frequency before increasing concurrency. Keep the service off if ordinary play suffers or a consequential activity lacks a human fallback.

For controlled test instructions see the [loopback provider fixture](../../scripts/EmbodiedNpcSmoke/README.md). The [acceptance record](AI_Controlled_NPC_V1_Verification.md) separates scripted checks from observations of real models.
