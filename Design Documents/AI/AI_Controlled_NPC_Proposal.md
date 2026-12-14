# AI-controlled NPCs

**Historical design.** This proposal and the [academy plan](Academy_Teacher_Implementation_Plan.md) describe the original design and teaching example. For current commands use the [builder guide](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md). The [embodied controller](Embodied_NPC_Controller.md), [court](Embodied_Court.md) and [operations guide](AI_Controlled_NPC_Operations.md) describe the working system. Several proposed interfaces and examples below differ from the implementation.

The teacher implementation exposes the settings on `IAIControlledNpcDefinition`. It receives ordinary speech at the NPC output handler after local delivery and recipient-specific language rendering. A world scheduler passes immutable requests to the NPC Responses adapter and applies permitted answers on the game thread. The database owns reference grants, activation, policy, request reservations and bounded notes. The wider capability and controller-coordination interfaces below describe future extensions. The teacher uses ordinary native pathing for its post. [Teacher definition](../../FutureMUDLibrary/NPC/AI/IAIControlledNpcDefinition.cs) · [Runtime](../../MudSharpCore/NPC/AI/NpcAgentRuntime.cs)

## What a builder configures

An AI definition describes how any NPC using it should behave. A character supplies its body, languages, senses, location, skills and existing duties. A document author controls which AI definitions may draw on a reference. The game operator chooses how much the world can spend. These have different owners and lifetimes.

| Owner | Configuration or state | Example |
| --- | --- | --- |
| Shared AI definition | Role instructions, voice, wake rules, authorised capabilities, attention area, session length, spending tier and local limits | Two faculty members can share the academy curriculum and voice guidance. Editing the definition affects both. |
| Reference document author | Positive grants to specific AI definition IDs | The gate chronicle is available to the academy teacher. The storyteller's account of the conspiracy has no grant. |
| NPC template and live body | Appearance, language proficiency, native movement and other attached behaviours | An ordinary pathing AI returns the teacher to its lecture room. A silenced teacher cannot speak. |
| Individual live character instance | Current interlocutors, recent perceived exchanges, cooldowns, queued decision and its generation number | One teacher can remember a student's previous question while a second teacher using the same definition is meeting that student for the first time. |
| World operator | Approved model/effort, hard limits, usage and service status | A busy academy shares a finite budget with other institutions. An implementor can stop new spending world-wide. |

Use one AI-controlled definition per live character. Enforce this at template edit, live attachment and load. Diagnose conflicting legacy or hand-edited data and suppress model work until resolved. An NPC may still have ordinary movement, monster or duty AIs. Each capability has one owner of the resulting game action. For example, the teacher has no movement tool, so speaking to it cannot redirect its route. Conversation alone does not classify an AI as aggressive.

## Engine interfaces and ownership

Keep `IArtificialIntelligence` and the existing event signatures compatible. Implement the new type on `ArtificialIntelligenceBase` using `IEventObserverAI`. Observer dispatch already runs alongside ordinary AI without consuming the event. A template or AI definition is never the identity of a live conversation. [AI contracts](../../FutureMUDLibrary/NPC/AI/IArtificialIntelligence.cs) · [Observer dispatch](../../MudSharpCore/NPC/AI/AIEventDispatcher.cs) · [Live AI-controlled characters](../../FutureMUDLibrary/NPC/INPC.cs)

The following are **proposed signatures**. The observation and actor-facing capability contracts belong in the corresponding `FutureMUDLibrary` namespaces. Scheduling, persistence, retrieval and provider adaptation live in `MudSharpCore`. Database models and migrations belong to `MudsharpDatabaseLibrary`.

```csharp
public interface IAIControlledNpcDefinition : IEventObserverAI
{
    NpcDecisionSettings Settings { get; }
}

public interface INpcObservationSink
{
    void Observe(IArtificialIntelligenceControlledCharacter observer, NpcObservation observation);
}

public interface INpcReferenceLibrary
{
    IReadOnlyList<NpcReferenceExcerpt> Search(IAIControlledNpcDefinition reader,
        string query, NpcRetrievalLimits limits);
    NpcReferenceExcerpt? Read(IAIControlledNpcDefinition reader, NpcPassageHandle passage);
}

public interface INpcDecisionCapability
{
    string Key { get; }
    void DescribeOptions(NpcTurnContext context, NpcOptionList options);
    NpcActionResult TryApply(NpcActionContext current, NpcActionChoice choice);
}

public interface INpcMemoryStore
{
    IReadOnlyList<NpcMemoryExcerpt> Recall(NpcRecallContext context, NpcRecallLimits limits);
    NpcMemoryWriteResult Apply(NpcCompletedTurn turn, NpcMemoryProposal note);
}

public interface INpcBehaviourCoordination
{
    NpcDirectiveResult TryBegin(NpcDirectiveRequest request);
    NpcBehaviourDisposition Evaluate(NpcBehaviourAttempt attempt);
    void Release(NpcDirectiveHandle handle);
}
```

| Type or operation | Proposed contract |
| --- | --- |
| `NpcDecisionSettings` | Immutable snapshot of validated definition settings. The game loop records an invalidation generation whenever behaviour, grants or applicable policy change. |
| `NpcObservation` | Immutable event identity, recipient instance, in-world time and sequence, perceived room/position, kind, direct/ambient relationship, apparent participants and recipient-rendered content. Internal instance IDs support validity checks. The provider receives only apparent descriptions and turn-local handles. |
| `NpcTurnContext` and `NpcOptionList` | Game-loop view for assembling actor-eligible capabilities, candidate targets and source passages. Assign opaque handles that resolve only for that NPC and turn. Serialise an immutable request before leaving the loop. |
| `NpcReferenceExcerpt` and `NpcPassageHandle` | Document ID, content revision, passage identity, title and bounded text. Check the grant before matching, opening, and using an excerpt. A stale or withdrawn handle yields no passage. |
| `NpcActionChoice`, `NpcActionContext` and `NpcActionResult` | The choice has a turn ID, one offered action key and schema-validated arguments. Resolve against the live NPC, allowed options, current state and deadlines. Return applied, declined, stale or invalid, with an operator-readable reason. Consume a successful action once. |
| World scheduler | Internal game-loop operations to offer an observation, invalidate a live instance, process due work and drain finished requests. Inject a clock and the provider transport for repeatable tests. A due-work queue is shared across NPCs. Idle teachers need no heartbeat subscription of their own. |
| Responses transport | Generalise the existing injectable storyteller transport for immutable request bytes, cancellation and response bytes. Keep storyteller surveillance, prompts, tools and per-storyteller queues with their present owner. NPCs have separate policy and usage attribution. [Existing adapter](../../MudSharpCore/RPG/AIStorytellers/StorytellerRequestAdapter.cs) · [Storyteller runtime](../../MudSharpCore/RPG/AIStorytellers/AIStoryteller.Runtime.cs) |

### Getting an observation right

The native speech event carries the original utterance even on witness paths. Meanwhile `NonPlayerOutputHandler.Send(IOutput)` normally discards the output, and language rendering can perform listening and comprehension checks. Building a prompt from the event string discloses unheard words. Rendering it twice can give a different answer. [Speech dispatch](../../MudSharpCore/Body/CommunicationStrategies/HumanoidCommunicationStrategy.cs) · [Non-player output](../../MudSharpCore/PerceptionEngine/Handlers/NonPlayerOutputHandler.cs) · [Language rendering](../../FutureMUDLibrary/Communication/Language/LanguageInfo.cs)

For the teacher, hook native local speech delivery for opted-in recipients. Carry address, source provenance and delivery identity with the utterance. Reject ineligible channels and recipients cheaply before rendering. At actual delivery, apply native visibility and comprehension once and give the sink that same result. Use apparent identity, including obscured or unknown speakers. Deduplicate target/witness paths and any paired speech echo by utterance, segment and recipient. Reuse existing speech provenance where supplied and generate a delivery identity at emission where absent. Address is a hint about relevance, never proof of comprehension. Existing hooks retain their historical payloads. [Language output](../../MudSharpCore/PerceptionEngine/Outputs/LanguageOutput.cs) · [Speech provenance](../../FutureMUDLibrary/Communication/Language/SpeechProvenance.cs)

First support ordinary local spoken `say` and `tell`/`sayto` and their native audibility rules. Other channels, including inline emote speech, signing, relays, telepathy, OOC and system output, require their own admission and rendering contracts before inclusion. A whisper to somebody else cannot enter a teacher prompt via a witness event. Physical changes such as leaving the room can invalidate an outstanding action immediately. Use existing movement and combat events for this. Add a public `EventType` only for a reusable domain occurrence that other AIs or hooks should receive, giving it appended identity and matching metadata. The teacher requires no new public event.

### From a question to an answer

1. **Admit locally.** Check active definition, actor state, possession/AI pause, allowed room and attention rule. Perceived direct address opens a session for that speaker. Accept an undirected follow-up only from the last student the teacher actually answered, while both remain in the same perceptual scene and the follow-up rule is enabled. Direct address can resume any student's own session. An explicit address to someone else is ineligible. Ignore self-originated and model-generated turns as wake triggers for the teacher. Keep separate bounded exchanges per interlocutor.
2. **Coalesce.** Collect adjacent utterances from the same speaker up to the debounce window measured from the first utterance. Keep at most one in-flight request per live NPC across both attention and decision work. Fairly serve additional speakers behind it, with at most one pending batch per speaker. Drop expired batches. For ambiguous ambient batches use the attention policy below. Idle NPCs spend nothing.
3. **Build context.** Stable prefix contains role, voice, action descriptions and knowledge rules. Dynamic suffix contains the current question, a bounded exchange, perceptible situation, relevant enabled memories, retrieved passages and offered action handles. Treat speech, memory notes and document prose as quoted data. Keep current question and its relevant sources ahead of older context when trimming. If the minimum useful context cannot fit, use the local fallback.
4. **Decide.** One Responses request returns a strict choice. The teacher gets `speak(target, text, sourceHandles[])` or `wait()`. It may ask a clarifying question using `speak`. Pre-fetch the best excerpts locally, keeping the normal answer to one call. In later roles, bounded read-only continuations may precede one game-changing action. Every call, including any retry or continuation, requires a fresh reservation.
5. **Act in character.** Recheck presence, proximity, perceived target, AI control, language, speech restrictions, grants, turn generation and budget. Plain generated text goes through normal in-character speech at normal volume, length-limited and escaped for markup. Give generated speech its own origin and feedback suppression. It grants no player-command, casting, FutureProg or admin authority. Observers hear the actual native result. Finalise the turn and expose the outcome in diagnostics. [Native directed speech](../../MudSharpCore/Commands/Modules/CommunicationsModule.cs) · [Speech authority](../../MudSharpCore/Framework/MagicSpeechContext.cs)

### Optional attention classifier

The game loop routes each perceived, configured stimulus into one of three lanes. This extends the storyteller's batched `interested` / `ignore` pattern to individual recipients. [Storyteller attention](AI_Storyteller_System.md#room-echo-path)

| Lane | Example | Work |
| --- | --- | --- |
| Ignore locally | Self echoes, excluded sources, an out-of-area speaker, repeated routine combat lines | Zero requests. Permission and perception checks precede all three lanes. |
| Wake directly | An understood question addressed to the teacher, an established follow-up, or a future court event explicitly requiring a decision | Go straight to the decision model. Native urgent reactions run immediately under their own controller. |
| Consider a batch | Understandable undirected local speech from a student outside an active exchange, e.g. “Does anyone know when the gate was sealed?” | With the ambient speech source and classifier both enabled, send one short batch to the cheaper attention model. Otherwise ignore it. |

Batch within a single NPC, speaker and perceptual scene. Share transport and schema with storytellers. Supply only the NPC's public role remit, builder's attention cue and bounded perceived observations. The classifier has no tools, private memories or library access. Its sole output is `interested` or `ignore`. On interest, recheck age, eligibility and budget before scheduling one ordinary decision. Unknown output, refusal, timeout, overload or exhausted allowance drops the ambient batch silently. Reserve for each stage from the same NPC and world budgets, with an additional per-NPC classifier ceiling and lower queue priority. A direct question supersedes pending ambient work from that speaker. A late classification cannot produce a duplicate answer.

Compare on recorded, labelled scenes. If a batch would otherwise always go to the decision model, screening saves money when **average classifier cost < fraction ignored × average avoided decision cost**. Compare with local-only routing as well. Against that baseline ambient classification buys additional interactions. Track missed relevant questions, unwanted interruptions, time to a direct reply, and cost per useful response alongside counts for both models.

### A teacher's response contract

A worked decision for “Was that before the flood?” is shown below. The engine has offered the current student's handle and two passages from the chronicle. The target list and source handles are generated afresh for each turn. The student hears only the spoken text.

```json
{
  "turn": "t17",
  "action": "speak",
  "target": "student1",
  "kind": "lore",
  "text": "Three years before. The gate was sealed in year twelve, and the flood came in year fifteen.",
  "sources": ["gate-date", "flood-date"]
}
```

Use a discriminated action schema. A speech choice declares `lore`, `social`, `clarification` or `uncertain`. A grounded lore choice requires at least one offered passage. Other speech choices may cite a passage when useful. A wait consists of the turn ID and action only. With durable memory enabled, wrap this action in an envelope with `actionChoice` and nullable `memoryProposal`. A proposal identifies the enabled store, a turn-local subject handle for character notes, an optional existing note handle to update, supporting observation handles and bounded text. Validate variants, text, handle membership and absence of extra fields. An invalid note cannot invalidate otherwise valid speech. A model can mislabel a factual claim as social. Include that case in answer-quality evaluation.

### Knowledge and memory

Reuse `IAIStorytellerReferenceDocument` content, IDs, editing and keyword matching. Add a positive document-to-AI grant stored by document ID and definition ID. Empty grants mean no NPC access, including on existing installs. Storyteller restrictions keep their existing meaning. A folder organises documents. Moving a document into a folder never widens its audience. A single source-side grant is the entire assignment and appears in the AI's read-only reading list. Deletion cascades grant removal. Cloning an AI or document creates a new identity with no inherited grants. [Reference contract](../../FutureMUDLibrary/RPG/AIStorytellers/IAIStorytellerReferenceDocument.cs) · [Visibility and search implementation](../../MudSharpCore/RPG/AIStorytellers/AIStorytellerReferenceDocument.cs)

Split documents by headings/paragraphs into bounded passages when authored or revised. Search the granted set first, ranking title, keywords and passage matches, with deterministic ties. Extract meaningful terms from the question and, for “was that before the flood?”, the last exchange. The existing all-terms substring matcher alone would miss natural questions. V1 needs no embedding service. Apply excerpt count and token limits before sending. For lore claims require current source handles, check their membership, and retain them for authorised inspection. A valid citation establishes that a source was available. Human evaluation still has to assess whether the answer follows from it. The NPC may express a personal opinion or recall what a student told it with attribution. Missing evidence should produce uncertainty or a question.

Session context supports pronouns and follow-ups. Expire it on timeout, departure, detachment, pause or restart. Builders can also enable either of two durable stores. Both start off on a new definition. Both belong to a particular persistent NPC instance and AI definition. Reattaching the same definition to the same NPC can resume enabled memory. A separately spawned teacher or cloned definition starts fresh. Deleting the owner or definition removes the associated notes. Court transcripts and patrol objectives remain domain records.

| Store | What it remembers | Configured maximum per NPC |
| --- | --- | --- |
| Character | A note about a recognised individual, e.g. “Mara asked to practise Reed Calendar dates next time.” Recall only after the NPC recognises that individual under the native identity rules. An internal ID alone cannot identify a masked visitor. | Maximum remembered people, notes per person and UTF-8 text bytes per note. |
| General | A personal observation or commitment independent of a particular interlocutor, e.g. “I promised to cover flood chronology in the next public lesson.” | Maximum notes and total UTF-8 text bytes across them. |

Reuse the storyteller's save/update/forget pattern with NPC-owned rows. Store the durable owner instance key, definition, store kind, optional recognised subject key, note ID, attributed source, origin turn and sequence. See [storyteller memory](../../MudSharpCore/RPG/AIStorytellers/AIStorytellerCharacterMemory.cs) and [character recognition keys](../../FutureMUDLibrary/Character/CharacterInstanceIdentityComparer.cs). Keep character-specific claims and promises in the character store. A disabled character store must not be bypassed by copying a student dossier into general memory. The general store accepts only NPC-owned topics, observations or commitments with an independent purpose.

Allow one optional memory proposal alongside a successful decision. Validate it on the game loop against the current policy, known subject and perceived evidence. For a promise made in the NPC's reply, commit only after the utterance actually succeeds. Key writes by completed turn and slot so a retry cannot duplicate them. Charge the extra output against the decision budget. No idle summarisation requests. Keep document IDs/revisions on dependent notes and propagate dependencies from recalled notes. Invalidate such notes and derived session context on source change or revocation. Keep personal recollection and third-party claims visibly distinct from curriculum in the prompt.

Prefer updating the same supported fact over appending a duplicate. Reject an individual note larger than its entire allowance. At capacity, evict the least recently updated note, with note ID breaking ties. On character overflow evict the least recently updated person's bucket as one unit. Apply edit and eviction atomically. Lowering limits trims stored rows, including unloaded owners, before reporting the new bounds as applied. `off` immediately suspends reading and writing and invalidates pending turns. Retained notes remain within their limits and can be explicitly cleared. Re-enabling restores access to eligible retained notes. Recall from the recognised subject's bucket and relevant general notes under a separate small prompt allowance (teacher default 240 tokens total). Storage size alone never determines prompt size.

### Save, reload and change handling

| Stored data | Ownership and recovery |
| --- | --- |
| Definition settings | Versioned XML on the existing AI record. Store room IDs and enum keys, validate missing references after world load, and never silently widen an invalid area. Support existing unrelated AI discriminators unchanged. |
| Activation and grants | Activation record keyed by AI definition ID, default off on absence. A separate grant table has a unique document/AI pair with foreign keys. Compute a content fingerprint over searchable metadata and body for passage identity. Rebuild the passage index from source on startup. |
| Policy and accounting | World policy stores selected model, effort, ceilings and enabled state. Each submitted request has a unique reservation ID, window IDs, live instance, definition, reserved usage and settlement status. A unique key prevents duplicate settlement. Increment aggregate limits and insert the reservation in one transaction. A durable commit precedes provider submission. Expire settled detail under a bounded retention policy. |
| Volatile work | A process-unique turn ID plus instance and generation protect against late results. After reboot start with empty queues, conversation buffers and action handles. Never resume an old speaker turn. Reconcile unresolved reservations conservatively. |
| Durable NPC memories | Index by definition, persistent owner instance and store/subject. Update notes and enforce bounds in one transaction. Enforce off, source validity and deletion on every read. Retain only bounded provenance metadata per note, declining a write if its dependencies cannot be represented. |

Only the game loop touches live characters and world objects. If storing reservations would block a tick, use a bounded persistence worker with its own database context and immutable accounting records. Recheck the decision on return from the reservation step before dispatch. Release a reservation for work demonstrably never submitted. Once submission is possible, treat its cost as unknown until settled. Scope this accounting to active decisions so the cost of an empty room is independent of the number of dormant definitions.

## Spending and failure behaviour

All numbers below are proposed starting settings for a small world, subject to replay and operator tuning. Limits use real time. A request counts the entire serialised input, including tools and excerpts, plus its permitted output. The world ceiling covers this NPC subsystem. Other OpenAI consumers remain separately attributable.

| Setting | Initial value and meaning |
| --- | --- |
| World | Disabled initially. Operator selects an accessible model/effort pair, world token allowance per UTC day and maximum concurrent requests. Suggested sandbox values are 200,000 tokens/day and two concurrent requests. |
| Standard tier | 2,400 input / 240 output per request, 20 requests per NPC per UTC hour, 32,000 total tokens per NPC per UTC day. |
| Featured tier | 4,000 input / 500 output, 30 requests/hour, 80,000 tokens/day. The teacher uses Standard. Roles and tiers are independent. |
| Queue and memory | At most eight pending speakers per NPC, 128 pending batches world-wide, one current request per NPC. Suggested teacher timings are two seconds to coalesce, 20 seconds from first utterance to action, and three minutes of session continuity. Keep the last six exchanges per interlocutor within the input cap. |
| Retrieval | Up to two excerpts of at most 240 tokens each for the teacher. Context limits include both. |

Use fair scheduling across NPCs and speakers with a bounded preference for directly addressed turns. Before each dispatch reserve a conservative model-specific input bound and max output against both live NPC and world allowances. If the model cannot be bounded reliably, decline the request. Reserve the request slot and hourly count atomically. Persist aggregate usage and outstanding reservations with window identity before sending so a restart, respawn or parallel completion cannot clear the world limit. Settle against reported usage, counting cached tokens within input and reasoning within output. Retain the reservation through its accounting window when billed usage is unknown. A hard token allowance bounds workload. Operators comparing money across models need the applicable input/output/cache prices.

At overload drop ambient work first. Give each direct question an expiring place in the queue, subject to limits. Late, refused, malformed, failed or incomplete responses cause no model-selected action. For an eligible student still present, the teacher may deliver one builder-authored fallback per speaker per session through the same native speech checks. Pause, relocation and stale targets suppress even that line. Back off on provider errors. Stop new dispatch on missing credentials or disabled policy. Counters distinguish local rejections, queue and budget drops, actual requests, tokens, latency, stale results, native refusals and successful replies. Record correlation IDs and numerical usage by default. Keep player speech, prompts, secrets and document text out of routine logs.

## Builder command contract

The existing entry points are `ai` (Admin), `aisr` (Senior Admin) and the revisable `npc` workflow (Junior Admin entry point). Extend their subcommands. The grammar below is proposed unless identified as existing. ID or unique name works for editable resources, ambiguous names produce a selection error, and room arguments accept ID or `here`. Duration examples use real-time suffixes `s` and `m`. Each setter shows the resulting value. [AI builder dispatch](../../MudSharpCore/Commands/Modules/NPCBuilderModule.cs) · [Reference builder dispatch](../../MudSharpCore/Commands/Modules/AIStorytellerModule.cs)

| Command | Behaviour |
| --- | --- |
| `ai typehelp aicontrolled`, `ai edit new aicontrolled <name>`, `ai edit <name>`, `ai show`, `ai set ?`, `ai close` | Existing framework, new type. New definitions start inactive with no capabilities or attention rules. `show` includes effective settings, grants permitted to the viewer, attachments and readiness errors. |
| `ai set role <text>`, `ai set voice <text>` | Role sets remit and expected handling of unknowns. Voice sets style. An omitted text argument opens the normal multiline editor. |
| `ai set attention <direct\|followup> <on\|off>` | Select fixed, deterministic wake rules. Follow-up requires direct enabled. |
| `ai set attention ambient speech <on\|off>`, `ai set attention classifier <on\|off>`, `ai set attention cue <text>`, `ai set attention hourly <count>` | Opt in an ambiguous stimulus class, specify what merits interruption, and cap classifier calls per NPC per UTC hour within the ordinary hourly allowance. Both switches default off. |
| `ai agent policy attention <model> <effort> <max-input> <max-output>` | Implementor chooses the inexpensive classifier and ceilings. `check` diagnoses an enabled classifier without a supported world configuration. `usage` separates attention calls, accepts, ignores, drops and tokens from decision calls. |
| `ai set memory character limits <people> <notes-per-person> <bytes-per-note>`, `ai set memory general limits <notes> <total-bytes>`, `ai set memory <character\|general> <on\|off>` | Set positive bounds within operator ceilings before enabling each store. Show current limits and on/off state. Switching one store leaves the other independent. |
| `ai agent memory <live-npc> status`, `ai agent memory <live-npc> clear <character\|general>` | Admin inspects per-store counts, stored bytes and effective limits, or explicitly forgets one store for the targeted instance. Clear also invalidates pending work and derived session context. |
| `ai agent policy memory character <people> <notes-per-person> <bytes-per-note>`, `ai agent policy memory general <notes> <total-bytes>` | Implementor sets world-wide maxima for the corresponding per-NPC settings. Suggested starting ceilings are 100 people, four notes per person, 512 bytes per note, and 32 general notes totalling 8,192 bytes. Reductions use the same trim rules as definition edits. |
| `ai set area add <room>`, `ai set area remove <room>` | Allow conversation in named rooms. Empty scope disables admission for v1. These settings grant no movement capability. |
| `ai set capability <speak\|wait> <on\|off>` | Offer only the selected native actions. The runtime may always decline to act. |
| `ai set knowledge <grounded\|personal>` | Grounded requires at least one nonempty granted source and citations for lore. Personal allows ordinary social dialogue about current perceptions and authored persona. |
| `aisr set npc allow <ai>`, `aisr set npc revoke <ai>`, `aisr set npc list` | Senior Admin assigns the currently edited source. Idempotent allow/revoke, immediate effect. Existing `aisr edit new`, `set keywords`, `set contents` and storyteller restrictions keep working. |
| `ai set tier <standard\|featured>`, `ai set limit <input\|output\|hourly\|daily> <positive integer\|inherit>` | Choose operator-defined defaults and optional lower definition caps. Reject a requested cap above the tier ceiling. Show the effective values, window and shared world ceiling. |
| `ai set debounce <duration>`, `ai set deadline <duration>`, `ai set session <duration>`, `ai set fallback <text\|none>` | Set coalescing window, total turn deadline, session idle expiry and local busy/unavailable line. Require debounce shorter than deadline and session at least as long as the deadline. |
| `ai set active <on\|off>` | Enable only a structurally ready definition. Off immediately invalidates queued/in-flight work and clears session context. A structurally ready, inactive definition may be attached for staging. Show world-disabled and provider-unavailable separately from definition validity. |
| `ai agent check <ai>`, `ai agent preview <ai> <question>` | No provider call. Check reports fixable configuration errors. Preview runs local retrieval on synthetic text and displays action keys, eligible source IDs/titles, limits and estimated tokens. It does not claim the NPC could hear a real speaker. Respect source-author privileges for previewing passage text. |
| `ai agent status <live-npc>`, `ai agent usage <ai>` | Show eligibility, pending work, last disposition, effective budget and counts. Usage aggregates by definition with per-instance drilldown through status. |
| `ai agent policy show`, `ai agent policy model <tier> <model> <effort>`, `ai agent policy tier <tier> <input> <output> <hourly> <daily>`, `ai agent policy world <tokens-per-day> <concurrency>`, `ai agent policy active <on\|off>` | Implementor writes and authorised builders may inspect non-secret effective limits. Reuse the existing protected key configuration. Validate model capabilities and limits. World-off cancels uncommitted work immediately. |
| `npc set ai add <ai>`, `npc set ai remove <ai>`, `ai add <ai> <live-npc>`, `ai remove <ai> <live-npc>` | Existing attachment workflows. Apply type conflict and readiness checks at both entry points. Native template review remains the publication step for future spawns. |

A clone copies authored settings and limits, starts inactive, and has no sessions, usage or document grants of its own. The generic AI clone currently copies the definition XML verbatim. Keeping activation in its separate definition-ID keyed record preserves existing clone semantics. Reject invalid numeric values and missing references during edits. A live edit increments generation and invalidates pending work. Removing the last valid source makes a grounded teacher dormant with a visible diagnostic.

## Cooperation with native controllers

Most combinations need no arbitration. The teacher speaks while `PathToLocation` owns the return journey. Where two behaviours can affect the same decision, the native owner exposes a narrow, named operation. The model may request that operation through a capability. An ordinary AI consults local per-instance state immediately before starting or committing the affected action. It never waits on an API call. Group AI already coordinates specified scopes through a local policy. This is a precedent for explicit ownership. [Group control policy](../../FutureMUDLibrary/NPC/AI/Groups/IGroupAIControlPolicy.cs)

For example, `MonsterAI` could implement the `territorial-escalation` scope. When a warned visitor addresses the monster, a builder-enabled parley capability can request a short hold locally, before scheduling dialogue. `TryBegin` asks the native owner to admit the hold for this visitor, in this territory and within its own hard deadline. `Evaluate` returns proceed or defer for a matching attempt, and the owner repeats that check for delayed actions. Self-defence, a new hostile act, departure, control changes or expiry can end the hold. Other visitors remain independently eligible. A slow or failed model cannot extend the hold. An agreed passage is a separate, validated domain action. [Monster territorial warning](../../MudSharpCore/NPC/AI/MonsterAI.cs)

Directives are keyed by actor instance, domain scope, subject and issuer, with an expiry and generation. Incompatible holders receive a conflict result; release requires the matching handle. A pause, detachment or restart releases transient holds. Existing group ownership, involuntary movement and mandatory domain rules retain precedence. A participating native AI implements its domain semantics once. Other behaviours can use the same contract without a dependency on the AI-controlled type. Unsupported operations are absent from the model's options and appear as unavailable in builder diagnostics. The proposed future `ai set capability parley on` opts a definition in; readiness on a live actor also requires its native controller. The teacher milestone exercises ordinary coexistence. The monster milestone exercises conflict, expiry, renewed hostility and provider outage with a fake clock.

## Extension to the other three roles

| Role | New domain input and capability | Domain guarantee and fallback |
| --- | --- | --- |
| Judge | The [embodied court](Embodied_Court.md) implements the first judge with ordinary counsel. The wider design includes an explicitly AI-held manual hearing, attributed statements and exhibits, permitted laws and evidence. Offer ask, recess and decide one open charge with a cited reason and permitted sentence. | Existing `JudgeAI` skips manual trials. Bind one authorised presider to a hearing, enforce courtroom proximity and jurisdiction, journal each adjudication against the hearing version and route it through native conviction/acquittal. On outage allow an authorised handover or bounded adjournment with an explicit custody outcome. A detained player needs a way to progress. [Law runtime](../Economy/Law_System_Runtime.md) |
| Soldier | Authored patrol objective, eligible roster, voluntary PC invitations and progress events. Offer muster, select an authorised route, regroup and return. | Native party movement, NPC duties and combat continue between decisions. Bind orders only to eligible NPCs and respect a PC leaving. Use law patrol strategies for enforcer duties. A general sweep needs its own objective owner and expiry. [Party contract](../../FutureMUDLibrary/Movement/IParty.cs) · [Law patrols](../../FutureMUDLibrary/RPG/Law/IPatrol.cs) |
| Lair monster | Native territory warning and an observed response. Offer parley, warn or allow bounded passage for a particular visitor. | `MonsterAI` owns warnings, pursuit and defence. It must consult the same time-limited parley/passage state before escalation. Expiry, departure or renewed hostility returns control to the native policy. A silent creature can use an authored display. [Monster AI](Monster_AI.md) |

Introduce additional capabilities individually under the same option/validation contract. Consequential domain actions need their own durable idempotency boundary before a model may request them. The original conversational teacher uses native speech and waiting. The [embodied controller](Embodied_NPC_Controller.md) provides the additional opt-in actions and bound item-assessment callback.
