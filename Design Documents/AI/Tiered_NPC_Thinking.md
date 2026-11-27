# Tiered thinking for embodied NPCs

An embodied NPC can opt into three levels of attention and authority. A builder chooses where each kind of wake enters. All levels share one body, one turn queue and the native action executor. Set up the NPC's remit, rooms, tools, reference grants, wake subscriptions and spending tier first. [Embodied controller setup](Embodied_NPC_Controller.md)

## What each level owns

| Level | What it receives | Decisions it can make |
| --- | --- | --- |
| **Appraisal** | One perceived event or compact batch, whether it was directed at the NPC, current mood and one builder-authored cue such as “protect the quiet of the reading room.” | Drop the event or pass it up. Independently, propose one bounded mood change. It sees the immediate plan. It can request a review with its escalation. |
| **Routine** | Mood, one standing instruction, the immediate and short-term plans, a few relevant visible targets, the last relevant action result and recent conversational context when answering someone. A recognised person can have a short permitted memory summary. | Speak, emote, wait or take one ordinary action from its own subset. Escalate when information, permission or judgement is missing. It can report progress or a blocker. It may revise the immediate plan. It also owns the short-term plan on a profile with reasoning disabled. |
| **Reasoning** | The remit and voice, mood, ongoing conversation, current plans, the triggering event and any refusal, scoped memories, and discoverable authorised tools. | Answer or act, revise the standing instruction, maintain plans, and propose lasting memories subject to the ordinary store limits and source rules. It can leave a revised interpretation for the next appraisal. |

Routing and mood are independent fields. A bang behind a closed door could make the guardian more alert and warrant a closer look in the same decision. Putting that event through appraisal need only buy one small structured response. A directed question routed straight to reasoning can receive an answer immediately. A later appraisal can reflect what the NPC learned if it matters.

A sleeping animal can use one memory-only decision per sleep. Reasoning reviews its eligible spatial and social memories. If reasoning is disabled, routine can review places and journeys. Configure this separately from ordinary wake routing. [Scheduled sleep and memory consolidation](Embodied_NPC_Controller.md#sleeping-and-consolidating-memories)

### Mood and recognition

Let builders supply a small vocabulary of whole moods, with a neutral baseline. Two examples might be “agitated, alert, restrained” and “frustrated, overstimulated, withdrawing.” The definition gives each a stable key and a short description. Store the current key, intensity, last update, perceived cue, appraised cause and encounter focus per body. Appraisal can propose a key and a small intensity change. The engine limits repeated changes from the same stimulus and lets intensity decay toward baseline as time passes, including offline time. No model call is needed just to calm down. Mood influences choices within the NPC's existing remit. The engine still decides whether an action is allowed.

Give routine a read-only summary for the perceived, recognised subject. “Dave Smith; familiar; often brusque” is appropriate only if this NPC has learned the name and has a basis for the impression. A name spoken by a stranger remains an attributed claim. A disguise, revoked source, forgotten note or disabled personal memory should remove the corresponding details from the summary. Start by selecting a couple of existing eligible notes. Defer a separate relationship database until there is a demonstrated need.

### Plans and interruptions

The standing instruction describes *how to behave* across several wakes, for example “Help visitors briefly, then return to preparing the classroom.” The immediate next step is *what to do now*, for example “Bring classroom chalk back from the practice corridor.” Reasoning may also keep one short-term goal and one optional medium-term goal per NPC. Eliza’s short-term goal could be to teach today’s class on contracts. Her medium-term goal could be to prepare apprentices for the moot court. Routine sees her immediate and short-term plans alongside the standing instruction.

The engine associates a routine action with the current plan revision and records its actual result. Starting a move establishes departure. Arrival and possession of an item are visible on a fresh observation. Routine can refer a finished step or a blocker to reasoning, which decides how to revise the plan. The engine keeps the latest autonomous outcome separately so a social reply leaves the errand and its result available on the next wake.

On a scheduled wake, routine and reasoning can see the most recent exchange with a visitor who is still visible in the same room and layer. The exchange expires with the ordinary conversation. If the NPC's last directed reply ended in a question mark, the wake can also report the question and how many seconds the visitor has had to answer. This short-lived reminder can outlast the ordinary session to reach the next scheduled wake, up to 30 minutes. The next admitted remark from that visitor consumes it. Appraisal receives a shorter hint. These observations let the NPC choose to wait, follow up or return to its plan. They use transient state and expire on reboot.

### What each tier remembers

For each admitted tiered wake, the engine loads this body's enabled stores and ranks recollections once. Personal recall requires the NPC to recognise the person in scope. A lone visible player can supply that subject on a quiet wake. A topic match, a visible item, a connection to the active plan, or an encounter associated with the recognised visitor can bring a memory to mind. Equally ranked notes favour recent updates. Irrelevant notes can leave the view empty. Appraisal receives up to one recollection, routine two and reasoning four. Each includes its time and basis. In speech, the NPC relates witnessed events and impressions in the first person. A physical ledger or written source can be mentioned when the NPC actually consulted one. A past handoff describes an exchange. Current custody requires fresh perception.

Two optional reasoning tools use the discoverable memory group. Grant each independently while editing the AI.

```text
ai set memory character on
ai set tools add recall_memory
ai set tools add remember_impression
```

`recall_memory` searches the same scoped notes for a short topic once per turn. An unrelated query returns an empty list. `remember_impression` records or revises a single personal impression of the recognised visitor from a cited observation or statement shown in this turn. The note attributes the judgement to the NPC and includes its basis. It uses the ordinary character note and byte allowance. Either tool consumes an existing tool round.

The default conversation instructions describe personal recollection as lived experience. Builders can tune that voice in the routine, embodied and behaviour prompts. For a reasoning or dialogue reply, personal recollection uses `kind: social` and an empty `sources` array. Grounded documentary lore uses passage handles in the separate `sources` field. The engine validates declared citations independently of the words spoken.

Only appraisal sets mood. When a visitor is present, appraisal can identify that encounter or the surroundings and bodily state as its focus. Adopting a different non-baseline mood starts it at intensity one. A cause attached to a recognised visitor is available in full on an encounter with that person. Elsewhere the feeling can linger with a generic reference to the earlier encounter. Disabling character memory hides personal causes. Clearing the character store also forgets the associated mood evidence while the intensity continues to decay. A separate, lasting judgement can be recalled after the feeling has faded. Saved definitions and effects without the new fields keep their configured stores, grants and baseline.

## Builder configuration and routing

Appraisal receives short descriptions of up to four other visible bodies on the same room layer and up to four visible items in the room or in hand. It receives the NPC's current hunger and thirst categories when it has native needs. A witnessed player entry includes the entrant's appearance to the observer. Appraisal has no action handles or access to another character's intentions. A periodic check can therefore pass an unmet need to routine, while a new arrival can draw attention between two scheduled checks. Arrivals have a separate persisted cooldown using the configured wake interval (one minute when periodic wakes are off). A departed or hidden entrant cannot trigger an outstanding entry turn's action. Only enabled higher levels are offered for escalation. A profile can operate with appraisal and routine alone.

Tiered definitions can also route `item` and `watch`. The first requires a builder-selected item prototype and a perceived player pickup or drop. The second requires a live watch through a permitted exit and a visible player noticed by the native watch check. These wakes use the usual request budgets and can arrive between scheduled checks. The latest four territorial observations in the same room and layer can include the NPC's own completed display or change of position. The history expires on the session timeout, a change of scene or a reboot. It gives appraisal enough information to distinguish a returned item from one that is still in the visitor's hands.

### Editing what a level is told

Use `ai edit <definition>`, then `ai set prompt` to see which sections inherit defaults. For example, to tune a teacher who keeps steering a worried student back to a lesson:

```text
ai set prompt show routine
ai set prompt routine
```

Type `*recall` in the editor to bring in the current template, or enter a replacement directly. Finish with `@` on its own line. Keep the parts you want and add a direction such as “When a visitor sounds frightened, give them your attention. If you have just asked what happened, give them time to answer.” Use `ai set prompt routine <text>` for a complete inline replacement, and `ai set prompt reset routine` to inherit the default again. The edits apply to every NPC using this definition. Clone the definition first if only one teacher should change.

| Section | Where its text goes |
| --- | --- |
| `appraisal` | Full instructions for deciding whether to drop or escalate a stimulus and how to update mood. |
| `routine` | Full instructions for an ordinary reaction, action or escalation. |
| `embodied` | Full instructions for an untiered embodied turn and the base template for a reasoning turn. |
| `reasoning` | Inserted at `{{reasoning}}` during a reasoning turn. Omit that placeholder for an entirely self-contained embodied template. |
| `behaviour` | Full instructions for a dialogue-only decision. |
| `grounding`, `memory` | Guidance inserted at `{{grounding}}` or `{{memory}}` when the corresponding feature is available for this decision. |

The spelling of placeholders is lowercase. Every section can include `{{role}}`, `{{brief_role}}` (the first 400 characters), `{{voice}}`, `{{cue}}`, `{{agenda}}` and `{{speech_limit}}`. The default routine template uses the brief role. Appraisal and routine take at most 240 characters of voice or cue. Fragments can include these fields. Fragments cannot include other fragments. Existing agenda text appears wherever the builder places `{{agenda}}`; the default embodied template includes it. A replacement such as “Speak as a watchful porter” reaches the provider as written. Room, conversation and memory observations travel separately as input data. Tool permissions, speech validation and spending limits still apply to every request.

Offer reusable world profiles with one OpenAI model, supported reasoning effort, input/output ceiling and call allowance for each enabled level. Let an AI definition select a profile and override individual settings within world policy. A featured judge can spend more per reasoning call, while a territorial creature can have all three levels on inexpensive models. Cognitive authority and spending tier are separate builder choices.

A founder can create a reusable profile with the following commands. Replace `<model>` and `<effort>` with values supported by the world's OpenAI project. The final three values are the input ceiling, output ceiling and requests per physical NPC per UTC hour. The NPC and world allowances also apply. Allow enough input for function schemas and tool history on reasoning calls. The engine conservatively estimates the input bound from UTF-8 bytes before reserving a request.

```text
ai agent thinking profile create AcademyTutor
ai agent thinking profile level AcademyTutor appraisal on <model> <effort> 8000 512 12
ai agent thinking profile level AcademyTutor routine on <model> <effort> 16000 768 20
ai agent thinking profile level AcademyTutor reasoning on <model> <effort> 40000 1536 30
```

While editing the embodied definition, choose the profile and define the moods before enabling thinking. The route names describe events the NPC is already configured to receive. To enable periodic work, also set a wake interval. To allow ambient speech, enable ambient attention.

```text
ai set thinking profile AcademyTutor
ai set attention ambient speech on
ai set attention cue Respond to greetings addressed to you by name or as the teacher. Let students talk among themselves.
ai set thinking route ambient appraisal
ai set thinking route direct reasoning
ai set thinking route followup routine
ai set thinking route pc-entry appraisal
ai set thinking route periodic routine
ai set thinking routine tools inspect speak emote move get wait
ai set thinking mood add composed Patient, calm and available to students.
ai set thinking mood add alert Attentive and watchful after a disturbance.
ai set thinking mood baseline composed
ai set thinking on
```

`ai agent status <npc>` shows the most recent route and escalation reason, current mood, standing instruction, goal, immediate step and last plan outcome. `ai agent usage <ai>` reports requests, tokens and total response time separately for each level since boot. Mood intensity ranges from zero to three and decays one point per elapsed hour. Identical immediate stimuli are debounced for 30 seconds. An unchanged periodic scene cannot repeatedly strengthen its last periodic appraisal, including after a reload. A reasoning `plan` call can revise individual fields. An empty field retains its former value and `[clear]` explicitly clears it. A plan saved on an autonomous wake delegates its execution to later wakes.

Use engine event attributes to select the entry level. “Directed speech” is available before a model call. “A difficult question about law” generally requires interpretation. If direct speech enters routine, it can answer a greeting and escalate the law question before speaking. If it enters reasoning, the player skips that extra round trip. A periodic wake routed to routine can go straight to reasoning when both are enabled and the body has neither a standing instruction nor a next step. A simple creature can disable periodic wakes entirely. A disabled or exhausted level ends the turn quietly. The next eligible event or scheduled wake can pick up pending work.

## Execution and cost

- Apply existing perception, opt-in, active-body, duplicate and wake checks before calling any model. Batch repeated ambient stimuli by source and event kind. Preserve addressed speech, distinct speakers and meaningful transitions. A new event need not cancel useful work just because someone else spoke nearby.
- A routine turn that bypassed appraisal can request `reappraise` once. Appraisal can dismiss the event or return it to an enabled acting tier. All these calls share the original deadline and round limit. Pass the original perceived event and native receipts alongside a short reason such as “needs a granted source.” Each level receives a fresh, scoped prompt. A permitted routine action ends its decision. Its receipt can trigger reasoning on a refusal where the configured policy and remaining budget allow it.
- Each level, tool discovery and continuation consumes part of the same six-call budget and turn deadline. On a definition that attends to addressed speech, ambient traffic leaves one slot in each hourly allowance greater than one and ten percent of the NPC's daily token allowance. World limits still apply. The engine restores mood and intent across restart and discards outstanding model responses and execution tickets.
- Routine receives only its granted, currently applicable actions. A routine emote or reply has no fields for changing plans or proposing lasting memories. A successful inspection returns a short description to routine within the same turn. The description expires with the turn. The engine rechecks the applicable permissions and current scene on execution.
- Builders can inspect route, mood, instruction and action outcomes with `ai agent status`, and compare calls, token usage and response time by level with `ai agent usage`.

### Trying a configured NPC

Administrators can inspect a nearby NPC with the following commands. These views read the body's current state and spend no API tokens.

| Command | What to look for |
| --- | --- |
| `ai agent trace eliza` | Follow a turn number from admission through the model and tool to the result. A filtered event gives the gate that stopped it, such as disabled ambient attention. A submitted call lists its model, effort and call number. |
| `ai agent messages eliza` | Read admitted speech as Eliza perceived it and the words she actually spoke, with timestamps and turn numbers. |
| `ai agent mood eliza` | Inspect the active cause, perceived cue, encounter focus, intensity and recovery time. |
| `ai agent recall eliza` | Inspect the last eight submitted tier views and lookups, with their wake and turn numbers, selection reasons, eligible counts and model-facing evidence. |
| `ai agent plan eliza` | Compare her medium-term goal, current goal, immediate step, standing instruction, revision and native action results before and after an interruption. |

The trace retains 48 events and the message view retains 16 messages per loaded body. Each entry displays up to 768 characters. A reload clears the transient history. Saved mood and plan still come from the body's persistent state. On a Debug server, staff can toggle `debug mode` before an interaction to see the full Responses request and result bodies on the existing debug channel. Match the call number to the trace when several NPCs are active. These bodies can include heard speech, private notes, retrieved passages and tool arguments.

For Eliza, use `ai agent status eliza` in her room to identify her definition. From a fresh conversation, try `say Hello Eliza, how are you today?`. The first room greeting needs ambient speech attention and an ambient route, even when it includes her name. Appraisal receives her current name and the builder's cue. `tell eliza Hello` uses the direct route, and a later `say` from the same speaker can use the follow-up route during the session.

On a test world, stand beside the NPC and run `ai agent status <npc>` before speaking. After a scheduled preparation wake, note the goal, next step, standing instruction, plan revision and last plan outcome. Interrupt with an ordinary question such as “Where do I submit this form?” Check the answer against what the NPC can see or knows. Read status again, then wait through another scheduled wake without speaking. A new movement or inventory result on the same plan revision shows that the NPC returned to its errand. Native movement can take the NPC into an adjacent room. Administrators can use `goto <npc name>` to follow.

To exercise appraisal, choose an event routed there and introduce something that matters to this NPC's remit. Check the route, mood and intensity immediately after the response. Appraisal can keep the mood, change it, drop the event or refer it upward. The model chooses the outcome. Use `ai agent usage <definition>` to compare the number of calls and tokens spent on each level.

## Two examples

**Eliza.** On the first preparation wake, reasoning sets a goal and delegates the chalk errand. Routine inspects her hands. It can walk to the store on the next eligible wake. A student interrupts with a question about the registrar. Direct speech wakes reasoning, which retrieves the granted directions and speaks. The errand remains pending. If a cupboard is locked, routine receives the refusal. It can take an already authorised alternative or refer the blocker upward. Picking a different lesson because the supplies are missing belongs to reasoning.

**A lair guardian.** Builders can choose a short mood list, disable reasoning and give routine the tools to observe, warn a visitor and guard a cache. Repeated distant footsteps can raise alertness once and produce no visible action. If a warned visitor keeps hold of the relic, routine may choose native combat. The optional combat route lets the NPC reconsider when the visitor returns the relic or asks for peace. Ordinary dialogue and housekeeping yield during combat. Assign ownership of territorial warnings to one controller. [Embodied combat tools](Embodied_NPC_Controller.md#warning-a-visitor-and-starting-or-ending-a-fight) and [Monster AI territory and warning rules](Monster_AI.md)

## Research and first experiment

Park and colleagues found that observation, planning and reflection each contributed to perceived believability in their simulated town. This supports giving occasional reasoning access to accumulated experience. Their experiment leaves open how frequently an NPC in a MUD should reason. [Generative Agents](https://arxiv.org/abs/2304.03442)

Marsella and Gratch modelled rapid emotional change with a fast appraisal process that could also use slower interpretations. A useful consequence for this design is that one mood owner can incorporate later discoveries. A guardian can calm down after recognising the visitor it initially found threatening. [EMA](https://www.stacymarsella.org/publications/pdf/EMA_Dynamics.pdf)

Chen and colleagues measured cost and accuracy benefits from selectively cascading model calls on language tasks. Those results motivate measuring the escalation policy on our own scenes. A teacher who escalates nearly every question pays for an extra call and makes each student wait. [FrugalGPT](https://arxiv.org/abs/2305.05176)

Start with appraisal and routine as optional additions to the current embodied reasoner. Keep the current single-step controller as the baseline. First replay the same scripted scenes under both policies to verify authority, mood decay, recognition, interruptions, cold restarts, and the absence of duplicate actions. Then compare real model behaviour on a crowded class change, a quiet lesson, an unexpected question and a guardian encounter. Record missed relevant events, unnecessary interjections, unsupported factual answers, completed goals, calls and tokens per scene, and median and tail time to a useful reply. Have players judge continuity and appropriateness without telling them which policy ran. Choose default routes from those results.

## Planning across wakes

Each embodied NPC can hold one optional intention at each horizon. A horizon describes the scope of the objective. It carries no automatic expiry. “Find somewhere else to drink” can survive several moves, a warning to a visitor and a server restart. Individual moves still need fresh observations and the ordinary tool grants.

| Horizon | Who sees it | Who may revise or clear it | Example |
| --- | --- | --- | --- |
| Immediate | Appraisal, routine, reasoning | Routine and reasoning | Search beyond the hollow for water. |
| Short term | Routine and reasoning | Reasoning. Routine automatically inherits this permission when the NPC's configured profile disables reasoning. | Find dependable drinking water within my territory. |
| Long term (the controller's medium horizon) | Reasoning | Reasoning | Establish a reliable range around my den. |

Keep the immediate intention in the embodied NPC's persisted next step. PCs continue to have two plan fields. Use the existing character properties `ICharacter.ShortTermPlan` and `ICharacter.LongTermPlan` as the authoritative text for the other two horizons. Existing character plan displays and other authorised readers then see the same intentions as the controller. Honour the world's existing character plan length limits on new writes. Keep the builder's behavioural bounds and the model's standing instruction distinct.

When upgrading a tiered NPC with older saved intent, preserve any populated character plan. Import the corresponding old goal or medium goal only into an empty field, once, so clearing a plan later stays effective. Keep the current untiered contract. Test reloads and changes made through the character API as well as through controller tools. A pending model decision must detect an intervening character plan edit before applying its result. A temporarily unreachable model or an exhausted budget leaves the configured division of authority in force.

Appraisal selects `review_routine` or `review_reasoning` on its existing `appraise` tool to request a review. Routine can use `review_plan` to ask reasoning. Routine can adapt the immediate intention, or flag a blocker and ask reasoning to reconsider the short goal. A review request supplies an observation and leaves the decision to its recipient. Coalesce repeated requests for the same unchanged problem and plan revision. If the recipient cannot run, keep one pending review for a later eligible wake within normal budgets. Routine can call `plan` once and take a world action in the same wake if budget remains. Its schema offers `next_step` and also `goal` when reasoning is disabled. Empty text retains a horizon, and `[clear]` completes it. A refusal gives routine fresh evidence for the next decision.

Ordinary actions leave intentions in place. A conversation or warning can be handled in the current turn without replacing the errand. For a sustained interruption, the NPC can carry unfinished work into its one short-term plan and replace the immediate intention outright. If the short plan already covers the work, leave it alone. Otherwise its authorised writer decides how to revise it alongside the immediate change. For example, the panther might keep “Return to the eastern hollow to finish searching for water” as its short plan and set “Drive the intruder away from the den” as its immediate plan. When the visitor goes, routine can read the short plan and choose its next immediate intention. There is no suspended-plan slot or automatic restoration. Routine can still respond to an urgent event while seeking a short-plan edit from reasoning.

Appraisal receives a short receipt for the last action taken while pursuing the plan. A room move initially reports that travel started. When native movement crosses or stops at the exit, the receipt records what happened. A stopped NPC can report a closed door it can currently see. Losing sight of a water source at a blocked exit leaves its last observation of the water intact. If a restart interrupts an outstanding movement, the next turn must establish the actor's location from its surroundings.

Check the observed plans and revision before applying an edit or acting on its behalf. A completed immediate objective leaves the longer objectives intact. Keep the last relevant native outcome available after an interruption. Distinguish “the gate was locked” from “I reached the source and found it dry”. The former supplies evidence about access; the latter can change the animal's expectation about the source. A plan expresses what the NPC wants. Fresh perception and personal recollection supply its evidence.

To test this configuration, first verify the request contents, write permissions, independent completion, deferred review, duplicate and stale responses, and cold reload with scripted decisions. Then run the thirsty panther with a familiar dry spring and an unmarked alternative, a visit from Raven, and a restart mid-search. Repeat with the old spring inaccessible, and with reasoning deliberately disabled. Use Eliza's interrupted chalk errand to check that the same plan rules work outside wildlife. Inspect the plan revisions, native outcomes and calls by tier alongside what observers saw in the room.
