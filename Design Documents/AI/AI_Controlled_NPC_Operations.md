# Operating AI Controlled NPCs

Use this guide with [the builder walkthrough](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md), [how the controller works](Embodied_NPC_Controller.md) and [tiered thinking](Tiered_NPC_Thinking.md).

## Support boundary

Start with a small cast of individually supervised NPCs in a single running game process per database. Plan for up to **ten simultaneously responding bodies** with three concurrent requests for a first trial, then measure your own world. A single conversation may use several requests. A large crowd of listeners or several NPCs calling to one another can use that allowance very quickly.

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
| Which route, tool and outcome were actually used? | Senior staff can use `ai agent trace <npc>`. Follow a turn number into its separate request numbers. Check the action receipt and the game before assuming a plan succeeded. |
| What does it think happened? | Senior staff can use `ai agent plan <npc>`, `mood`, `messages` and `recall` under `ai agent`. Private plans and saved memories can be wrong. See `ai agent help memory`. |

Recent timings are in milliseconds, for up to 512 samples. **NPC processing** includes local work. **Delay past 200 ms cadence** shows a late visit to the scheduler. **Queue after debounce** excludes the initial wait for more input. **Provider and polling** includes the delay before the engine noticed a reply. These values and turn traces are process-local. Saved intent, operator holds, selected memories and today's request ledger survive restart.

## Spending and time

- A request reserves the serialized UTF-8 byte length plus 64 for framing and the full output cap. This conservative local bound can be much larger than actual tokens. An input bound of 12,800 and an output cap of 1,024 require 13,824 tokens of headroom before submission. An exact provider usage report of 2,500 input and 200 output settles that reservation to 2,700. Limits govern tokens. Prices may vary by model.
- The request ledger uses UTC hour and day windows. It records the definition and NPC body. Check both the world and body allowance. A level's own hourly allowance also applies. If the shared hourly allowance is greater than one, ambient traffic leaves an opportunity for other events. This cannot reserve daily tokens or guarantee a response.
- Discovery, reading, planning, escalation and acting can each require a request. An embodied turn has at most six rounds and a single deadline. If a continuation is too large, a final choice may fit by dropping schemas while retaining history and the current target scope. Rehearse a busy scene. If the first request barely fits, try fewer grants, shorter prompts, a smaller context or a larger permitted limit.
- Calls run off the game thread. Admission, game actions and some database work still run on the game thread. The scheduler visits at a nominal 200 ms cadence with a soft 20 ms processing budget and at most two starts per visit. One database operation can exceed that budget. Each body has one active request. At most 128 turns queue across the world and eight per body. The scheduler favours older turns and rotates service across definitions, bodies and visitors.
- The transport makes a single submission attempt. A confirmed pre-submission failure releases the reservation. If a submission might have reached the provider, missing usage is charged conservatively. Treat **uncertain** as potentially spent. A late answer cannot act. Failed settlements suspend new admissions while the game retries the ledger write. On startup the game settles abandoned reservations without submitting them again. Settled previous-day rows are pruned during admission. Use external accounting for longer histories.

## Stop and recover

| Problem | Response |
| --- | --- |
| One body is stuck or needs a human | Senior staff run `ai agent pause <npc>`. Check for outstanding native proposals, movement, agreements, activities and obligations. Resolve the real state before `ai agent resume <npc>`. Pausing one body keeps its memories and leaves other copies running. |
| A definition has incorrect permissions | Open it with `ai edit <definition>` and use `ai set active off`. Correct the grants or rooms, rehearse, then re-enable. A definition may control several bodies. |
| Provider outage, overload or unexpected spending | An implementor runs `ai agent policy active off`. Check `ai agent health`. Give players the alternate service. Check the provider, database and effective models. Reopen deliberately with one supervised character. |
| An action is pending or unconfirmed | Inspect the relevant native record. An accepted proposal, an action starting and a completed result mean different things. Reconcile before retrying. Do not repeat a transfer or legal ruling just because the model did not receive a reply. |
| Provider request ignores cancellation | Its result is retired. A bounded number may still drain while fresh work proceeds. Admission pauses at the retirement limit. Stop the service and investigate a persistent backlog. |
| Repeated local refusal | Use `ai agent simulate <npc> <event> detail` as senior staff. Check hands, access, body capabilities, diet, visibility, allowed rooms, native role and the exact participant. Tool choices are rechecked at execution. |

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

These local, isolated Debug MUD measurements are sizing guidance. They used a loopback Responses fixture, a real MySQL database and native speech in one crowded room. The fixture waited 450 ms, chose one short speech per listener and returned a synthetic usage of 120 input and 30 output tokens. Three simultaneous calls were allowed. The table measures player input to visible speech, including the initial two-second debounce. Timings vary with the machine and other database work.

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

Before scaling up, repeat this measurement on your own hardware and representative models. Measure a busy scene both with and without the service. Include an idle interval, ordinary player commands, one noisy participant, a delayed answer and an interrupted action. Compare the server's normal game loop timings, `ai agent health`, the provider ledger and the actual time players wait. Reduce ambient attention or timer frequency before increasing concurrency. Keep the service off if ordinary play suffers or a consequential activity lacks a human fallback.

For controlled test instructions see the [loopback provider fixture](../../scripts/EmbodiedNpcSmoke/README.md). The [acceptance record](AI_Controlled_NPC_V1_Verification.md) separates scripted checks from observations of real models.
