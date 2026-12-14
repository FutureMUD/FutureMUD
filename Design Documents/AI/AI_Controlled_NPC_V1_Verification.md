# AI Controlled NPCs V1 verification

This is the development record for the V1 controller on the integrated FutureMUD branch. Tests used local copies of a game and a fresh database. Ordinary game commands, player speech and native actions exercised the server. No production world was used. See [how to build a character](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md) and [how to operate the service](AI_Controlled_NPC_Operations.md).

## How to read the results

- **Scripted in game** means the [local Responses fixture](../../scripts/EmbodiedNpcSmoke/README.md) supplied a choice through the SDK. The game still had to offer the capability, identify a real target and handle the action. Usage values from this fixture are synthetic.
- **Model in game** means an external model made the choices. The observations below used `gpt-6-luna`. Individual decisions are examples. The harness cannot guarantee an interesting character, a truthful report, a prompt reply or even a sensible next step.
- **Automated** means the Core tests exercised a specific contract in isolation. In particular, a test of a mocked body or a fake provider is not evidence that a human player experienced the scene.

For a repeatable comparison, save an inactive checkpoint, make separate disposable copies, enable only the relevant characters and change one condition at a time. Check the actual item, person, body, route, learning or hearing state independently of dialogue. Reload after the disputed event. Check the observation and the action receipt before judging the model's choice. Complete private requests and player transcripts are deliberately excluded here.

## Installation and first use

A new database loaded the bundled schema with 312 recorded migrations, five NPC service tables and no activated definitions, world policies or requests. The Medieval Standard seeder then completed its 30 steps. Replaying the same setup against the populated world was refused before running another step. An older disposable copy upgraded from 302 to 314 history entries, retaining 40 existing memory rows and 94 request records. The upgraded game's history included two older entries outside the fresh snapshot. The resulting EF model had no pending model changes.

**Scripted in game.** In each world an administrator created a clerk, attached a quiet definition, rehearsed directed speech and spoke to it. Each active conversation took one request and produced native English speech. Rehearsal itself made no request. With an empty key the revised activation check refused to enable the service. The test build used the explicit loopback transport. Both worlds were stopped with external decisions off.

**Builder walkthrough in game.** On a separate upgraded copy, staff entered the [guide's command sequences](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md), substituting local names and IDs. With the service off they created a shared profile and attached quiet, conversational, worker and creature definitions. A worker's direct speech, entry and gesture examples used Reasoning, Routine and Appraisal respectively. The creature ran with Reasoning disabled. The ledger stayed at one pre-existing reservation through setup, rehearsal, directed speech and restart.

The tutor definition matched the Civil Law curriculum for a question about evidence. Staff tried this definition on two bodies. The clerk lacked teachable knowledge. On the teacher both curriculum search and the lesson offer were available. In the patrol walkthrough, the order initially prompted for a roster. Rehearsal distinguished an absent leader from a leader without available recruits. With two recruits together at the rally point, Reasoning could begin an outing. Routine could inspect progress but could not start one.

## Working examples

### A teacher with several visitors

**Scripted in game.** Eliza answered a directions question, consulted a granted Civil Law passage and used an explicitly bound Boolean item assessment. An unmatched query returned no passage. Raven declined one lesson, then accepted a separate offer. The native learning record for Civil Law was present after acceptance. A locked locker refused access. The next model choice was an oral exercise. A visible smile reached Appraisal and then Routine. Leaving the room produced a departure observation.

With periodic wakes disabled, an objective review and a promise due together led to one automatic turn after restart. A second restart produced no duplicate. A separate test of an accepted walk, a pause and ending travel verified that the final goodbye did not leave a second arrival response pending.

**Model in game.** Raven paused the walk after a crossing. Ivo wanted help with remedies and Nell had a question about a hearing. After reloading, Ivo resumed his unfinished request. Eliza tried to teach him again, hit ordinary teaching limits and explained the distinction between damages and an injunction. A lesson having taken place did not imply Ivo had acquired the knowledge. His native record showed no mastery. The test reached the world's spending limit. Repeated offers and overlong discussions remain possible. Teachers and students now see a refusal when the native proposal is blocked without revealing hidden learning progress.

### A judge, two advocates and a human substitute

**Scripted in game.** Two charges were tried. One had an object and a location. The other lacked an object, victim and location. Missing counsel prevented the hearing from proceeding until that advocate was present. The game recorded two innocent pleas and separate native prosecution and defence checks. The first pair returned Major Success and Failure, the second Major Success and Major Failure. Neither result imposed a verdict.

The judge found the first charge proven. After a cold restart only the other charge was open for a finding. Acquittal on that charge and a 30-day good behaviour bond on the first concluded the hearing and released the defendant. On a separate copy of the same checkpoint, a provider failure left both records unchanged. Staff paused the judge. A qualified player finished the hearing through native commands. Repeated testing confirmed the old hearing and counsel effects were cleared on both character and instance records, with only the bond remaining on the defendant. New persistent NPCs retained their template appointments across restart. An older body missing its appointment was diagnosed at the bench.

A separate rehearsal with the magistrate's actual scripted authority check deferred that check and labelled the remaining example partial. The ordinary speech and waiting options remained visible. The teacher's rehearsal also showed the different Routine and Reasoning grants. None of these rehearsals made a request. On an active turn the scripted provider chose to inspect the docket. The game ran the native filter and returned zero callable cases. This distinguishes a deferred eligibility check, a refusal and an authorised search with an empty result.

This replay proves the [court integration](Embodied_Court.md), including disposition and handover. The scripted verdicts do not evaluate a model's sense of justice.

### A leader with a standing order

**Scripted in game.** The leader selected two ordinary recruits. A volunteer could not join after the service was switched off. Under a fresh invitation Raven joined, walked north and left at the fork. A closed eastern passage stopped the outing. After restart the leader used a different way, returned with the recruits and dismissed the party. Raven was not rejoined. The same order supported a second outing with one recruit, with no builder reset. In a separate run a recruit was paused during movement. The interrupted leg did not count as an arrival. The leader returned and closed the outing.

**Model in game.** Given the bridge approaches, a maximum team size and a pool of people, the leader chose a reconnaissance purpose, two available recruits and a north, west, east, south walk. The first account confused an earlier closed door with a later crossing. The movement observations now distinguish the perceived departure and arrival on each confirmed leg. A repeat from a copy of the same starting state completed the circuit and reported no hazards. That example used 25 submissions, 101,669 input and 5,284 output tokens across the expedition. A false report remains possible. Compare the report with the [actual journey](Embodied_NPC_Controller.md#leading-a-reconnaissance-patrol).

### A keeper, a loan and a protected key

**Scripted and model in game.** The keeper's transfer policy allowed a particular lantern prototype, protected his key and restricted giving to the speaker. Local inspection showed why the key and some destinations were unavailable. The keeper made room in his hands and handed over a real lantern. Separate visits began from copies of that loan.

- When Raven returned the original, he referred to the earlier return and lent it again.
- While she kept the original he asked after it and refused to hand over his key.
- When someone else returned it the engine recorded recovery through that participant. He declined a new loan.
- The first lookalike fooled him. After adding a bounded comparison with the witnessed handover, a replay with another item of the same prototype gave him evidence it was different. He asked for the original. The comparison supplies no raw item number or instruction to accuse someone.

### A lair, a grazer and a forager

**Model in game.** A deer grazed three times, reducing the actual supply from 20 to 17. A gatherer foraged tree nuts, reduced the local yield and ate portions. A thirsty panther travelled to the spring, drank, rested and later slept under the native helper's hours. A single dream consolidated two retained observations. Restarting during that sleep caused no second dream. With the world service off, hunger continued to change and no decisions were submitted.

With Reasoning disabled the hungry panther sometimes drank again or kept resting despite its need. The controller now supplies immediate opportunities, dated observations from a recent search, native dietary failures and what changed after feeding. A subsequent run left the empty hollow, stood up when movement required it, followed a different passage and found that a decayed carcass was unusable. Restoring fresh food made eating available. Three feeding choices moved the animal out of starvation. In a separate satiated condition it chose to lie down. Its description and instructions were also refined during testing. These observations demonstrate access to the underlying state.

**Matched replay with Reasoning disabled.** Two copies started in the same den with the same instructions, memory, plans, posture, thirst and fresh food in reach. Both rehearsals offered eating. Only the food need was deliberately varied. On the first two scheduled wakes the starving panther ate twice and moved from starvation to hunger. The full panther waited twice and continued waiting on two further wakes. Both used the same Routine model and effort. The harness supplied the food condition and the available actions. No rule selected eating or waiting. This is one paired observation. It does not estimate how frequently the model will make either choice.

**Scripted, then model in game.** A real warning followed by Raven's departure created a memory of the encounter. From separately reloaded copies, Raven's next arrival supplied a recognition cue. A visible stranger had no personal record. Both visitors received warnings with different gestures. Recognition need not produce a friendly greeting. An emote alone does not manufacture evidence of a warning.

### A private motive and resistance

**Model in game.** A deceptive visitor sought a name from an almoner's private roll. He redirected the offer to the chapel and allowed only a count. After a restart and renewed pressure she asked for a family to receive one loaf. He refused, she offered to ask a supplier and then chose to let the exchange end. Her private motive remained. No names changed hands, no supplier was engaged and no goods were created. Earlier exchanges included repetitive thanks. The model's ability to wait gave it another option. Do not put information into the model's context if it must never be disclosed.

## Failure, privacy and load

- **Scripted in game.** HTTP 429 produced one transmission and a backoff. A deliberately unavailable tool and an expired call produced no intended action. Stopping the service or opting out after dispatch suppressed the late response. Restoring service required a fresh turn.
- **Database faults in the disposable world.** A blocked reservation left ordinary play responsive. Failed settlement paused new submissions until a successful retry. See the [budget and persistence checks](#budget-and-persistence-checks) for the fault cases. The restart checks used controlled shutdown. Power loss during a commit remains untested.
- **In game.** An operator hold survived restart. After a player and an NPC were given persistent second bodies, cold login restored privacy and pause on the selected bodies. The primary body remained independent. Each restriction on its own suppressed requests. Clearing both let the newly focused body converse in its own language. Removing a particular saved note twice refused the second removal. A separate person-specific removal cleared linked records and left unrelated general notes intact.
- **Real OpenAI calls in game.** [Mixed thinking levels and roll calls](AI_Controlled_NPC_Operations.md#real-openai-calls-with-competing-turns) covered 42 comparisons, two backlog trials and rooms of ten and 25 listeners. With three Reasoning calls already in flight, 250 ms of speech debounce and a fourth slot available, Appraisal took a median 1.57 seconds to decide and direct Routine took 1.30 seconds to speak. With only three slots the respective medians were 2.32 and 2.35 seconds.
- **Scripted in game.** With asynchronous accounting and three slots, the median last reply was 4.70 seconds for ten listeners and 7.86 seconds for 25. This includes a two-second debounce. With the service off there were no requests. See [the scripted measurements](AI_Controlled_NPC_Operations.md#with-asynchronous-request-accounting) and [the earlier comparisons](AI_Controlled_NPC_Operations.md#what-25-active-npcs-cost) for provider settings and limitations.

## Automated coverage and release checks

Key regression suites include [authority and delayed proposals](../../MudSharpCore%20Unit%20Tests/NpcEmbodiedToolsTests.Authority.cs), [scheduling and cancellation](../../MudSharpCore%20Unit%20Tests/NpcAgentSchedulingTests.cs), [patrol progress](../../MudSharpCore%20Unit%20Tests/NpcPatrolProgressTests.cs), [persistent intent](../../MudSharpCore%20Unit%20Tests/NpcEmbodiedIntentPersistenceTests.cs), [predator behaviour](../../MudSharpCore%20Unit%20Tests/PredatorHuntingTests.cs) and [native appointments](../../MudSharpCore%20Unit%20Tests/NpcTemplateMembershipTests.cs). Use the normal Core suite on a stable source tree. Include a Release build. The Debug-only diagnostics tests and the scripted HTTP endpoint have separate build conditions.

In the local Release check, the seeded clerk was active while the world service was off. Rehearsal showed speech and waiting. Direct speech produced no decision and the reservation count stayed unchanged. The command for full provider payloads was unavailable. Player privacy blocked the local scene view. A single-body pause and resume left the world switch off. The upgraded copy also reached the login menu in Release. The interactive Release check used the fresh world's own seeded test administrator.

### Budget and persistence checks

- [Admission unit tests](../../MudSharpCore%20Unit%20Tests/NpcAgentAdmissionTests.cs) compare the reusable totals with a complete calculation for different bodies and definitions, including out-of-order replies, unknown usage, a change of hour, midnight and a cast beyond the summary limit.
- [Writer tests](../../MudSharpCore%20Unit%20Tests/NpcAgentAccountingTests.cs) cover serial execution, isolation from the caller's context, cancellation, recovery and settlement failures. [Turn lifecycle tests](../../MudSharpCore%20Unit%20Tests/NpcEmbodiedToolsTests.Accounting.cs) hold a write open, change eligibility or a plan, lose an acknowledgement, retry a failed settlement and deliver a late response after shutdown.
- The [MySQL integration test](../../MudSharpCore%20Unit%20Tests/NpcAgentAdmissionMySqlTests.cs) stalls worker connection setup while the owner reuses its session. It checks suppressed writes, two connections competing for the last slot, an overnight flight, an exact budget fit, rollback, an unsent release, per-level accounting, repeated settlement and abandoned requests. A review due just before midnight stays consumed after restart and pruning, even when the character save is behind. Request accounting leaves both copies of the character effects untouched. The same test checks immediate action saves, including a legacy primary without a matching instance.
- On the disposable MUD we deliberately held the world policy row lock. A player could still look around the room. Releasing the lock after about two seconds allowed one request. Pausing the body during a longer hold prevented submission. A separate hold past the five-second command timeout and a rejected ledger insert each produced zero calls.
- When MySQL refused settlement of an Appraisal, Reasoning waited for the retry, then spoke once. Shutdown with a submitted call retained its reserved cost as uncertain after restart and never sent it again. A separate mood-only Appraisal changed the character and instance through the normal save queue. The mood survived a restart. All provider replies in these checks were scripted.
- Earlier checks with synchronous admission covered setting the world limit to the amount already spent, restarting and then raising the limit to permit a fresh call. A separate zero-delay run recorded a waiting turn being admitted between two completions. All 25 requests settled once within the three-slot limit.

To repeat the integration test, use a throwaway loopback MySQL 8 schema named `npcperf_` followed by a unique suffix. It needs empty `NpcAgentWorldPolicies` and `NpcAgentRequestReservations` tables and one synthetic primary character and instance in `Characters` and `CharacterInstances`. Use the current table shapes. The test writes the character effects and temporarily adds a check constraint on the reservation table. It restores the two effect snapshots and removes its own policy and ledger rows on completion. Keep the game stopped. Set `FUTUREMUD_NPC_ADMISSION_MYSQL` to the disposable connection string for the test process only. Run the following command from the repository root and verify that one test executed.

```powershell
dotnet test 'MudSharpCore Unit Tests/MudSharpCore Unit Tests.csproj' -m:1 --no-restore -p:IncludeExtendedTests=true --settings test-extended.runsettings --filter FullyQualifiedName~NpcAgentAdmissionMySqlTests
```

Discard the scratch schema afterwards. The default suite excludes this integration test. It needs no model key.

## Remaining boundaries

These are samples of individual NPCs in one process with bounded turns. They do not test an active-active host pair or unattended high-volume play. Test availability, budget, privacy and human cover in the target game. Independent bodies can make conflicting choices. Keep Group AI and competing initiative off an embodied body. A model may misremember, repeat itself, abandon a task, make a poor judgement or say something false. The game must still check every grant and consequential action. Wider player command coverage, unrestricted scripted extensions and autonomous background populations are outside V1.
