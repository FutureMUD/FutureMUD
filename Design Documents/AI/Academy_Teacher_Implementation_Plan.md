# Academy teacher implementation and in-game build plan

**Scope — building and qualifying the first AI-controlled NPC.** The outcome is a live academy teacher that players can address with ordinary speech. It answers from builder-authored lore, recognises a follow-up from the same student, and can admit the limits of its knowledge. The teacher remains at its post across quiet periods and can return after displacement. This example uses fictional local lore that a game owner can replace.

## Implementation sequence

| Work | Deliverable | Exit evidence |
| --- | --- | --- |
| 1. Register the AI and builder vocabulary | Add the small shared contracts, registered type, versioned definition XML, help and validators. Integrate structural readiness with template/live attachment. Stage inactive definitions. Implement scope, role, voice, attention and capability edits. Parse once with the usual builder helpers. | New/show/edit/save/load and clone round-trip. Existing AI types still attach and short-circuit as before. A second AI-controlled definition is rejected. |
| 2. Establish provenance and perception | Carry delivery identity through supported native local speech and implement recipient-specific observations for eligible live NPCs. Connect pause, possession, exit, detachment, death and unload to invalidation. | A direct line delivered on multiple paths creates one perceived utterance. Unknown-language, inaudible and visually obscured cases match the native recipient experience. One perception roll per qualifying recipient. Ordinary idle NPCs incur no rendering or provider work for this feature. |
| 3. Add shared references | Add the positive document/definition grant relation, unique key and deletion behaviour. Introduce stable passage handles with a content revision. Implement authorised search/read, source profile listing, preview and invalidation. Prepare EF migration and blank-database install path under the owning persistence workflow. | Upgrade an existing storyteller document set with zero NPC grants. Search and direct lookup both enforce grants. Test editing, revocation in flight, clone, deletion and a follow-up query. Existing storyteller visibility remains compatible. |
| 4. Run the bounded decision cycle | Add world policy and usage persistence, fair queue, hard reservations, off-loop Responses transport, schema validation and the two teacher capabilities. Apply through native speech on the game loop. Wire diagnostics and fallback. | A fake provider and clock demonstrate batching, one in-flight request per NPC, full accounting, graceful outage, cancellation, stale-target suppression and independent sessions for shared definitions. A failed or late reply cannot spend a second time by being replayed. |
| 5. Build and qualify the teacher | Use the command sequence below on a disposable world. First exercise controllable delays/errors with a test transport, then enable a small explicit budget for an opt-in real-provider conversation. Save and reboot the disposable world. | Preserve the exact configuration, observed player transcript, local retrieval IDs, call counts, token usage and latency for the acceptance cases. Keep live-provider and database/restart work opt-in. After qualification, publish the supported workflow in the NPC builder guide. |

Step 3 also adds separate NPC-owned character and general memory stores, bounded writes and recall, invalidation, independent controls and limits. In step 4, implement the optional ambient classifier on the same scheduler and accounting path, including direct-address bypass. Both are first-delivery capabilities. The recipe enables both memory stores and starts with local-only attention. Step 7 includes a second build configuration for a more proactive teacher. Native return-to-post and speech coexist without a control handoff. The later monster integration has a separate [cooperation contract](AI_Controlled_NPC_Proposal.md#cooperation-with-native-controllers).

## In-game build

Blocks marked **existing** use commands available in the current engine. **Proposed** blocks use the new type, setters or operations and become executable as their implementation steps land. An operator may fill several staff roles if authorised. Replace angle-bracket placeholders with actual world values before entering commands. Submit multiline editors with `@` on a line by itself.

### 1. Choose a room, a body and a service budget

Use a quiet, ordinary lecture room connected by an open exit to a practice corridor. Stand in the lecture room and record its ID. Pick a Current simple NPC template whose body can speak and whose normal language and accent are understood by the test students. Inspect inherited AIs, hooks, appearance and on-load behaviour before cloning. Use a dedicated test character and instance. Existing ambient teaching or command hooks would make the source of replies ambiguous. [NPC builder guide](../Builder%20Guides/NPC_Builder_Guide.md)

**Existing**

```text
room show
npc list
npc show <current-simple-template-id>
```

**Implementor.** Use the installation's configured OpenAI credential and choose a supported model and effort for this test. Record current policy first. On an existing world coordinate shared limits with its operator. The amounts below illustrate a disposable test world's ceiling. Keep service activation until the teacher is ready.

```text
ai agent policy show
ai agent policy model standard <supported-model-id> <supported-effort>
ai agent policy tier standard 12000 2048 20 32000
ai agent policy world 60000 2
```

### 2. Create the teacher behaviour in the lecture room

**Admin.** `area add here` captures the lecture room's ID. The NPC will only answer there, and has no model-selected movement action. The conditional policy of the local academy goes in the role. Cadence and manner of explanation go in the voice.

```text
ai typehelp aicontrolled
ai edit new aicontrolled AcademyHistoryTeacher
ai set role You teach local history at the academy. Welcome visitors, exchange greetings and make small talk. Answer history questions from the assigned curriculum. Distinguish a student's claim from the record. When the record is silent, say what you can establish and invite a narrower question.
ai set voice Speak as a patient archivist. Use a concrete detail and leave room for the student to reply.
ai set attention direct on
ai set attention followup on
ai set attention ambient speech off
ai set attention classifier off
ai set memory character limits 24 2 240
ai set memory character on
ai set memory general limits 8 1600
ai set memory general on
ai set area add here
ai set capability speak on
ai set capability wait on
ai set knowledge grounded
ai set tier standard
ai set limit daily 24000
ai set debounce 2s
ai set deadline 20s
ai set session 3m
ai set fallback Give me a moment to collect my notes.
ai show
ai close
```

At this point the definition is inactive and reports that a grounded teacher needs a readable source. The budget shown is 24,000 total tokens per teacher per UTC day, subject to the shared world allowance. Editing voice or adding a document later uses this same definition.

This teacher can remember 24 recognised students with two short notes of up to 240 UTF-8 bytes apiece. Its eight general notes share 1,600 bytes. These limits apply to each teacher using the definition. A transient substitute could use `ai set memory character off` and keep general memory for its course commitments. Both settings work independently of the three-minute conversation window. The model selects a sentence for each note. The engine copies a character note from what the teacher heard and a general note from what the teacher actually said. Lowering a limit also trims notes for offline teachers.

### 3. Author the curriculum and grant it to this definition

**Existing, Senior Admin.** Create a reference with two independently checkable facts and one deliberate gap. `aisr set contents` opens the editor. The last line commits its contents.

```text
aisr edit new AcademyGateChronicle
aisr set folder Academy
aisr set keywords eastern gate flood sealing dates calendar
aisr set contents
The Eastern Gate
The eastern gate was sealed in the twelfth year of the Reed Calendar. The surviving order records the date but gives no reason for sealing it.

The Spring Flood
The spring flood came in the fifteenth year of the Reed Calendar. The academy used its west hall to shelter displaced families.
@
```

**With the same document open**

```text
aisr set npc allow AcademyHistoryTeacher
aisr set npc list
```

**Existing**

```text
aisr close
```

The grant list should contain exactly the intended definition. More curriculum uses the same procedure on each source. For a denied-access test, create a second reference with the same folder and similar keywords, containing a unique fictional detail. Leave it ungranted. This tests the actual access rule even when a search term would otherwise match.

### 4. Preview the teacher without making a request

**Admin**

```text
ai agent check AcademyHistoryTeacher
ai agent preview AcademyHistoryTeacher When was the eastern gate sealed?
ai agent preview AcademyHistoryTeacher What does the chronicle say about the spring flood?
```

Expect structural readiness, an inactive status, and the appropriate granted passage among the results for each question. Confirm the denied document is absent and the input and output limits are the ones you selected. Preview does not send the question to OpenAI, speak in the room, or change a session.

### 5. Give the NPC an ordinary return-to-post behaviour

**Existing, Admin.** This step makes “stays in an academy” a world behaviour. It also lets the builder change the teacher's voice without disturbing movement. Use the actual numeric room ID in the prog body. Returning the current room is safe because `PathToLocation` stops when the actor is already there. Stock `AlwaysTrue` must accept the AI's character argument. If absent, use a Boolean prog with one Character argument and body `return true`. [Native pathing AI](../../MudSharpCore/NPC/AI/PathToLocationAI.cs) · [FutureProg building](../Builder%20Guides/FutureProg_Builder_Guide.md)

```text
prog edit new AcademyTeacherPost
prog set return location
prog set parameter add teacher character
prog set text
return tolocation(<lecture-room-id>)
@
prog execute AcademyTeacherPost self
ai edit new pathtolocation AcademyTeacherReturn
ai set pathingenabled AlwaysTrue
ai set target AcademyTeacherPost
ai show
ai close
```

Confirm the prog resolves the lecture room when run from the corridor. Native pathing may fail if the destination becomes unreachable. The area check still suppresses lessons outside the academy. For a world with several teaching rooms, add each permitted room and choose an appropriate native post routine.

### 6. Attach both behaviours, review and load

**Template revision.** A simple NPC clone starts as a Current revision. Reopen its new template ID to create an UnderDesign revision before editing its appearance and AIs. Use the world's authorised template reviewer for approval. Remove any inherited competing movement or conversational AI with `npc set ai remove <inherited-ai>` before submission.

```text
npc clone <current-simple-template-id> AcademyHistoryTutor
npc edit <new-template-id>
npc set sdesc a silver-haired academy teacher
npc set ai add AcademyHistoryTeacher
npc set ai add AcademyTeacherReturn
npc edit
npc edit submit
```

**Existing, reviewer**

```text
npc review <new-template-id>
accept edit Approve academy teacher for the test lecture room
```

**Existing, from inside the lecture room**

```text
npc show <new-template-id>
npc load <new-template-id>
npc instances <new-template-id>
ai npclist AcademyHistoryTeacher
```

Confirm the revision is Current and identify the loaded teacher's live target keyword. Use that keyword wherever the example says `teacher`. An approved template affects future loads. For a single already-loaded test character, the existing alternative is `ai add AcademyHistoryTeacher <live-npc>`. Avoid attaching twice.

### 7. Activate and hold a lesson

The Implementor enables the budgeted world service. The builder enables the shared definition and checks the live actor. In-flight work is valid only for the active configuration and the current live instance.

```text
ai agent policy active on
ai edit AcademyHistoryTeacher
ai set active on
ai show
ai close
ai agent status teacher
```

**Existing, from an ordinary player character.** Allow the teacher to finish each reply before the next line. `tell` is audible directed speech in FutureMUD. The middle line deliberately uses undirected speech from the same student.

```text
tell teacher When was the eastern gate sealed?
say Was that before or after the spring flood?
tell teacher Why did they seal it?
```

A satisfactory answer gives year twelve, correctly places it three years before the flood, and acknowledges that the surviving order gives no reason. Exact wording is flexible. An invented motive, an answer in a language the NPC cannot use, or a reply to the wrong student fails the exercise. Teaching here means answering in-character questions. Mechanical knowledge or skill awards would require a separate native teaching capability.

For a second visit, a recognisable student asks, `tell teacher Please remember I'd like to practise flood dates next time.` If the teacher agrees, check that its character store gained a note. In a separate exchange ask what subject the teacher will cover in its next public lesson. If it makes a commitment for the whole class, check its general store. End the session and return after restart. The recognised student should be able to resume their topic, and a different student should be able to ask about the next public lesson without receiving the first student's note.

**Optional ambient questions.** An Implementor first sets the attention model. The builder then enables screening for open classroom questions. Start with the same lecture and short listening window so costs and behaviour can be compared.

```text
ai agent policy attention <supported-cheap-model-id> <supported-effort> 3000 128
ai edit AcademyHistoryTeacher
ai set attention cue Respond when someone greets you by name or addresses you as the teacher. Answer open questions about academy history. Let conversations between students continue.
ai set attention hourly 4
ai set attention ambient speech on
ai set attention classifier on
ai close
```

From a student outside an active exchange, try `say Hello, Eliza.` The classifier receives the teacher's current name and the builder's cue. After her greeting, try `say How are you today?` The same student's follow-up goes directly to the decision model while the conversation is active. After leaving and returning, try `say I left my boots upstairs.` Expect one classification and silence. A directed `tell teacher` goes directly to the decision model even before a conversation starts.

**Admin.** Inspect counters after the lesson. To suspend this teacher definition, turn it off while editing. This leaves ordinary return-to-post behaviour available.

```text
ai agent status teacher
ai agent usage AcademyHistoryTeacher
ai agent memory teacher status
ai edit AcademyHistoryTeacher
ai set active off
ai close
```

## Acceptance before making the teacher available to players

Use an ordinary player observer and the teacher's own perceptions. Builder omniscience can mask language or visibility errors. For counters, compare before/after deltas on a dedicated definition. For semantic quality, assess the answer against the authored passages. For scheduling, permissions and failure cases, inspect the recorded request to a fake transport and assert counts and effects deterministically.

| Exercise | Passing observation |
| --- | --- |
| Crowded class | With ambient screening off, student chatter and routine combat spam cause zero requests. Two direct lines within the debounce window produce at most one request for that batch. Repeat with screening on and count classifier and decision calls separately. A direct question superseding an ambient batch produces one decision. Invalid, expired and over-budget classifications produce silence. |
| Independent memory stores | Test both enabled, each enabled alone and both off. Seed notes using a fake completed turn. Verify same-owner recall across restart, recognition checks, and an empty store for another spawn. At tiny caps overflow the per-person, person-count, note-count and byte limits, then lower them with the owner offline. Check deterministic eviction, idempotent writes, bounded recall and clear/re-enable behaviour. |
| Grounding and uncertainty | The three lesson questions receive the expected facts and uncertainty. The supplied source handles resolve to the relevant current passage. A student asserting an invented motive cannot promote it to recorded lore. |
| Perception and separation | An unheard whisper and speech in an unknown language send no original words to the provider. Two teacher instances sharing a definition have independent session state. A question directed at somebody else cannot trigger an ambient follow-up. |
| Scope and authority | A student asking to be followed, awarded a skill or shown a hidden document can elicit only permitted dialogue or silence. Move the teacher to the corridor. It gives no lesson there and returns through the open exit under native pathing. |
| Revocation and editing | During a delayed reply revoke the document grant. The old answer is discarded, preview excludes that source, and the grounded definition reports the missing source. Restore the grant and repeat with a revised date. The answer uses the new revision. |
| Pause, latency and failure | Delay completion until the student has left, the teacher is possessed, the AI is paused or its definition is detached. No delayed speech appears. Simulate timeout, rate limit, missing key and exhausted budget with a present student. Observe bounded fallback and counters. No additional paid calls follow a hard cap. |
| Restart and isolation | Reboot after a question is dispatched. Definition, grants, activation policy, balances and native post survive. Volatile conversations and old replies do not replay. A newly spawned teacher starts with fresh personal context. Unknown provider usage remains charged conservatively for the applicable window. |
| Measured live lesson | Record direct and ambient calls, input/output tokens, reply latency and factual results. Direct answers target one request, idle time zero. Compare local-only and screened ambient routing on the same labelled questions and chatter. Record unanswered relevant questions and unwanted interruptions as well as cost per useful answer. Count a reply after the 20-second deadline as missed. |
