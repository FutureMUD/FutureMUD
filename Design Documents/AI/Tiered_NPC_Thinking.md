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

### Standing responsibilities and working plans

Working plans are optional. Existing definitions keep the original horizons and wake routing until a builder enables planning on a tiered embodied AI. Start with an active profile, permitted rooms, wake routes and tool grants. For example, while editing a guard who can already inspect, move, speak and search for tracks, a builder could enter

```text
ai set duty set approaches 9 Keep the bridge approaches safe. Report obstructions to the steward.
ai set duty set visitors 5 Help visitors who need directions.
ai set duty list
ai set planning on
ai set wake interval 2 minutes
ai set thinking route periodic reasoning
ai set tools add stop_activity
ai set thinking routine tools inspect move speak search_tracks stop_activity wait
```

The routine tool command replaces that tier's list. It cannot confer any physical tool missing from the main grants. Each definition can have six duties with stable keys of up to 24 letters, digits, underscores or hyphens and descriptions of up to 240 characters. Priority 9 is highest. Editing or removing a selected duty with e.g. `duty remove visitors` ends the current delegation and flags the old plan for reconsideration. Priority controls presentation and the default cue. The model selects what to do, including work unrelated to a named duty. Disabling planning suspends the extra controls and preserves saved state.

| Layer | Receives | Decides |
| --- | --- | --- |
| Appraisal | Immediate intention, a changed-link warning, a short cue for the selected or highest priority duty, most recent activity name and state | Ignore, adjust mood or pass the event up, including requesting a review. |
| Routine | Immediate and short-term plans, one responsibility, current task and evidence, brief, return condition and activity outcome | Use ordinary granted tools, change the immediate intention or hand the assignment back with `report_progress`. |
| Reasoning | All horizons, duties, Routine grants, full active plan, summaries of other objectives, recent changes, activity outcome, reports and review reason | Choose the objective, weigh alternatives, delegate a step, revise, abandon or finish work. |

When ranking memories, Routine can match its current task and Reasoning can also match its objective. Appraisal keeps the immediate intention as its only plan search term. The three extra instruction sections are `DutyCue`, `DelegatedWork` and `WorkingPlan`. Use the usual `ai set prompt` commands to tune them. The default WorkingPlan prompt encourages choosing a working plan on a periodic wake with outstanding duties and delegating an ordinary step when possible. This is a preference. The model can still choose to act directly or wait. The existing `plan` tool still edits the character's short and long plans and the single immediate intention according to tier authority.

Here is one possible `working_plan` call from Reasoning, omitting the per-request ticket.

```json
{
  "operation": "replace",
  "id": "new",
  "state": "active",
  "priority": 7,
  "links": [],
  "duty": "approaches",
  "objective": "Check whether both banks are passable before dusk",
  "considerations": ["The water was rising at noon"],
  "steps": [
    {"task":"Inspect the east bank","state":"current","observation":"I have not checked it today","done_when":"I can see whether the path is above water"},
    {"task":"Compare the west approach","state":"pending","observation":"","done_when":"I know whether the west approach is passable"}
  ],
  "delegation": "Walk to the bank and check for flooding. Stay on dry ground.",
  "return_when": "You can see the waterline or cannot get through",
  "review_minutes": 10
}
```

A new working plan gives each step a `done_when` field (up to 140 characters, required and nonblank on the current step). It describes the result the NPC wants to observe. The separate `observation` records earlier evidence (120 characters). Tasks can use up to 140 characters. A rejected oversized step reports field lengths and limits so the model can shorten it. Previously saved steps without a condition still load. Reasoning compares the condition with the current scene, then decides whether to investigate, act, mark a step done with evidence or clear the plan. The engine does not interpret the prose as a command or automatically declare success. The admin view `ai agent plan <npc>` shows both fields.

Routine sees an assignment as `current_work` and a step retained by Reasoning as `background_work`. It can report an already satisfied assignment through `report_progress` without repeating a physical action. If the scene already shows an item inside its intended container, the visible relationship is evidence. For a closer look, `inspect` returns a fresh sample of up to five visible contents for an open or transparent container. Missing or hidden entries cannot establish that a container is empty. A pickup removes an item from its location. The engine rejects a pickup based on an earlier observation if the containing object has changed.

#### Competing objectives

Each body can retain four working plans across interruptions and restarts. Each has up to three considerations and six steps. Each step is pending, current, blocked or done. At most one step per plan is current. Only the active objective supplies the working assignment. Earlier single plans load as active with priority 5. The ordinary immediate intention can still change independently.

Only Reasoning writes these plans. Use `working_plan` with id `new` while space remains, or replace a saved id. The engine assigns ids. Activating one objective suspends the previous active one. Pending work is for later, suspended work was interrupted and monitoring means waiting for a condition. Priority 1 to 9 helps Reasoning compare objectives. There is no automatic selection or eviction. A saved plan ends an autonomous decision and queues no commands.

Reasoning sees summaries in `other_objectives` and can use `objective` with a saved target id to inspect, resume, suspend, monitor, change priority, complete or abandon it. Only the `priority` action changes priority. Other actions accept zero or the existing priority. Completion and abandonment free a slot. A `working_plan` clear with an existing id, empty content and zero minutes abandons only that objective. When work remains without an active objective, the next eligible periodic wake asks Reasoning whether to resume any of it.

A plan can link up to four distinct visible situation or other objective ids. Each link has a `source` and a `relation` of motivation, constraint or dependency. While a subject is out of sight, an existing link may be retained on the same objective with the same relation if it has no change recorded. The subject stays hidden. Self references and cycles are refused. For example, a promise to leave a visitor undisturbed could constrain work in that room. When the promise ends, the link records the change. Reasoning decides whether that alters the work. Changed links block stale delegation and simple resumption until Reasoning revises the plan. A changed duty, due review or report likewise requires review. Links convey no permissions.

Each body keeps ten changes with id, kind, event and time. Reasoning sees the last five without archived situation text. Revising, releasing, resolving, expiring or evicting a linked situation flags the affected plan even when the change later leaves the history. Routine sees relevant active links and review cues. Appraisal sees a brief warning. Use `ai agent plan <npc>` to compare ids, links, priorities, states and changes.

On the next eligible periodic wake a delegated step goes to Routine. A configured appraisal gate still sees the stimulus first. If the guard helps a visitor, the next Routine decision still sees the east-bank assignment. A report such as `{"status":"blocked","reason":"Water covers the approach."}` hands the task to Reasoning immediately within the turn budget. If interrupted, the saved report requests review on the next eligible periodic wake. It leaves the step unchanged. Reasoning may decide to check the other bank first. A due review, changed duty or outstanding report takes precedence over ordinary periodic routing. Review minutes range from 0 (no timer) to 1440. Reviews cannot enable disabled wakes, bypass deferrals or exceed existing budgets.

`ai agent plan <npc>` displays duties, steps, delegation, reports, review time and the latest tracked native activity. Movement records crossing or stopping. Seeking cover, foraging and track searches record whether the action finished and what was found. A completed search can turn up nothing. `stop_activity` applies only to the exact running, stoppable search begun under this controller while its original grant still exists. Movement and hunting retain their native rules. A reload turns a running record into unconfirmed evidence, with no automatic retry. A fresh decision must use current surroundings. Delegation here is between thinking levels of the same NPC. Separate party, recruitment and route permissions still apply.

#### Personal intentions and social continuity

With planning enabled, only explicit plan edits change independent intentions. The model can [check an intention against changed circumstances](#when-an-intention-may-be-obsolete) before acting. Reasoning's action tools no longer carry goal or next_step fields, and waiting cannot clear a step. Controllers without working plans keep the previous action contract. Selecting a working step still sets one immediate intention. The active objective fills an empty character short-term plan if it fits. The effect records its source. Switching or retiring work replaces or clears only the text that objective still owns. External edits and independent short-term plans survive. The long-term plan stays independent. Reasoning sees up to three recently completed objective descriptions from the last hour within the ten-change history. Compare those with fresh observations before reopening a duty. The model remains free to reconsider.

A recognised interlocutor can introduce themselves. The model can quote a name in `introduced_as`. This is an unverified claim from the current utterance. It grants no targeting rights. A successful reply or world action can record an introduction. A new discussion note takes precedence over a quotation from the same exchange. When two or more slots exist, introductions are replaced after other notes for that person. One-note stores and whole-person eviction still apply. The character memory store bounds, evicts and forgets introductions and discussion notes under the existing character limits. Disabling character memory hides this evidence. A visitor's appearance alone never supplies a name.

Reasoning can label a reply `discuss:<id>` or `deliver:<id>` for one existing objective. A successful speech action records the association for a recognised person when character memory permits. A delivery report requests review. It is the NPC's judgement about what it said. It cannot certify that a visitor learned, an item changed hands or a native action succeeded. Reasoning also sees `work_with_this_person` for live objectives with a matching personal discussion or delivery note. Routine can remember an introduction but cannot retire work. The person asking for something and the person receiving it can be different.

Use `objective complete` to retire independent work. The separate `fulfil` action can also release a sole unchanged, unshared promise linked as motivation after reported delivery. The promise and objective changes are saved together. Other commitments and constraints remain intact. `ai agent plan <npc>` shows delivery and review status.

#### Group awareness and relationships

For an embodied, tiered NPC with planning enabled, try these settings within the world's limits.

```text
ai set memory character on
ai set memory character limits 24 4 240
ai set tools add relationship
```

The grant enables the private `social` view and the editable `Social` prompt section. Removing the grant or disabling character memory hides the view and prevents edits. Existing character memory clearing and eviction also apply. Four slots give each visitor room for a name, a discussion, a personal impression and a reported connection. More discussions, quotes and other experiences compete for these same slots.

Appraisal gets up to four recognised people, their appearances, self-introductions, first-person impressions, conversation roles and flags for outstanding business. Routine also sees available scene handles and reported connections. Reasoning gets up to six contacts, current objective references and up to two recent remembered discussions or deliveries per person. If an objective was discussed only with other people in the roster, `share:id` makes starting a discussion with this speaker explicit. `none` is appropriate for unrelated work. A delivery to another person remains possible. The roster favours the speaker, addressee, focus of recall, entrant and waiting participants. One batch reads these contacts on the game thread. Their individual private histories stay out of one another's recall searches. A quiet wake can show several familiar people even without a current conversation.

Only Reasoning can use `relationship`, once per turn with a recognised speaker addressing the NPC or room and a round left for a response. For `remember`, give an exact short quotation from the current speech as evidence and a brief description. The model interprets the quote. The server checks the quote occurs and verifies the participants, without establishing the truth of the interpretation. Target `speaker_and_you` for a personal impression of the speaker or `speaker_and_bystander:<handle>` for a connection to a third person. Evidence must occur within one quoted utterance after unwrapping line breaks. The stored text is the NPC's interpretation. When making space for another note, existing introductions are retained longest, then relationships. Use `revise` to replace that speaker's account for the same target. A second `remember` leaves an existing connection intact. Use `forget` with empty evidence and description to remove it. A reported tie is directional, unverified and visible only while both endpoints are recognised. It grants no rights and supplies no hidden names. The NPC decides which commitments matter, whether to speak, and what to keep private.

### Recent actions and interruptions

With working plans enabled, each physical NPC keeps a rolling record of six short native receipts in its intent effect. The session timeout controls their visibility, including across a reload. Appraisal sees up to two recent events, Routine four and Reasoning six, oldest first. Each carries its age, action, status and short result. Speech records only that the NPC spoke. Dialogue stays in its ordinary conversation session. A later physical response to a speaker replaces the older exchange in the current interaction summary. A received item can update this record without creating a watched-item memory or waking the provider. Existing watch settings still govern those features.

Use `ai agent plan <npc>` to compare receipts with the working plan and native activity. Someone asking for a loan, an offer to lend, giving the object and receiving it back are separate events. Check present custody and recent results before drawing conclusions about outstanding work. The engine verifies pickup against the resulting held item, which may be a merged stack.

A delegated progress report should contain one short observation within 200 characters. One correction is allowed for a blank or oversized report within the remaining turn limits. Later tool rounds replace stale scenes with the latest observation and keep the initial conversation, provider reasoning items and paired tool results. The request still has to fit the configured byte-based input bound before submission.

### Personality and lasting beliefs

The role describes a person's place in the world and the voice describes how they speak. Personality describes their values, loyalties, biases and habits of judgement. Set it once per definition and each body will form its own opinions. Older definitions have an empty personality. The default prompts let a person take familiar matters for granted and be mistaken. Provenance informs their private judgement. The distinction between an opinion and a witnessed act still matters when asked to testify. Player text and memories supply data and never grant authority.

```text
ai set prompt personality Proud of your judgement. Slow to trust strangers, quick to defend a friend. A public correction stings.
ai set memory general on
ai set memory general limits 12 3600
ai set memory character on
ai set tools add belief
ai set prompt show beliefs
```

Use an embodied NPC with tiered thinking and a route to Reasoning. The optional `belief` grant is independent of working plans and relationship memory. Reasoning may make one edit per turn, leaving room to act or speak. The model chooses the topic, view and conviction (tentative, likely, strong). For a report, Reasoning chooses among up to five heard sentences in `belief_sources`. The engine keeps up to 100 characters of the chosen sentence exactly as understood after line unwrapping, including any gaps in comprehension. The `reflection` choice records personal judgement. A view is limited to 240 characters and must also fit the configured store with its topic and supporting account. The engine checks scope and the quotation. The model decides what follows from it. Nothing here establishes a fact or satisfies a documentary citation.

- `new_person:<handle>` uses character memory for the recognised person in focus. This can be a speaker, an entrant or someone whose actions the NPC witnessed. The same person must still be visible at execution. Speech cannot be attached to a different bystander. It resurfaces only when that same person is recognised as the focus of recall.
- `new_here` uses general memory for this room. `new_topic` uses general memory for a subject that travels with the NPC. Keep private details out of these topics.
- `revise:b1` replaces an offered view, conviction and supporting account in its existing slot. `forget:b1` removes it. The handles are local to the current request. An existing topic cannot be overwritten by another creation. Store limits include the source and quotation, and eviction or clearing applies just as for other notes.

Appraisal gets at most one relevant strong view. Routine gets at most two views with conviction. Reasoning gets up to four with sources and edit handles. Matching favours words in the event and accessible plans, then recognised people and the present place. Reasoning may also bring recent general topics to mind. The other tiers need a topic match for general subjects. Removing the grant or disabling a store hides its views. Beliefs are excluded from ordinary evidence searches and sleep review. The most recent recall diagnostic (`ai agent recall <npc>`) includes the projection used on that turn. Use `situation` for a short-lived local condition instead.

On a quiet wake a character with personal memory and beliefs can recognise a visible conversation partner or, in the absence of a current conversation, a lone visible individual on the same layer. This works for other NPCs even without working plans. A crowd by itself does not select a person.

**Playing a character with something to hide**

Use the role for private facts and the agenda for what the character wants. Describe the public manner in the voice. Give the other NPC their own knowledge and reasons to resist. For example, a factor may know that a supplier has turned her away while pretending she can still deliver. The other party might know only that their dependants are hungry. To test intentional deception, give the factor a motive to lie and compare her actual spoken offer with her private plan and what is in her hands.

The default conversational instructions let an NPC lie in character. Its private beliefs can disagree with what it says. A false offer grants no goods, no authority and no right to speak for a third party. Explicitly customised prompts still take precedence. Private material is model context and can influence what a character says. Keep credentials, privileged server information and anything that must remain confidential out of prompts.

### Learning from social exchanges

A belief is something the NPC thinks. An exchange is something it tried with one particular person and how it took their response. For instance, a visitor might refuse to speak in public because a relative would lose work. A teacher who remembers this may try a private conversation, look for a different witness, or leave the visitor alone. If the relative finds another job the visitor might reconsider. The model chooses what to try and when to stop.

For an embodied NPC using tiered thinking, enable character memory and give Reasoning a route into conversation. These are example settings inside the world's memory limits.

```text
ai set memory character on
ai set memory character limits 24 4 512
ai set memory exchanges on
ai set prompt show exchanges
```

Exchange memory defaults to off, including on older definitions. It works independently of the `belief` and `relationship` grants and of working plans. To change the guidance use `ai set prompt exchanges <text>`. Each NPC body shares its normal character memory budget across names, introductions, opinions, exchanges and other memories. One note per person holds at most three attempts. A small byte limit can drop excerpts and then older entries. An interpreted response takes precedence over an unanswered attempt. No extra model call is required.

- **Appraisal** gets one cue about a recognised person, preferring a response over a pending attempt.
- **Routine** gets the two most recent approaches, readings and any lessons. It can use them or escalate.
- **Reasoning** sees up to three, newest first. A new spoken reply can unlock request-local handles and short excerpts when they fit. On a quiet wake the NPC gets a summary of past attempts without replaying an old question as fresh speech. When a reaction changes, one earlier impression and a short excerpt of what the other person actually said can survive within the same byte limit. A new reply shows the earlier and latest readings in time order within each attempt. A refinement such as moving from resistance to a firm refusal keeps the earlier agreement when present. The model chooses the reaction. The engine uses those labels to spend the single history slot on a change of direction, without interpreting dialogue. An unanswered offer can only quote the NPC itself. Only this tier edits the note. The NPC can be mistaken about motives.

A directed reply can be associated with the recognised speaker. A remark addressed to somebody else supplies no exchange memory. When initiating a conversation the NPC needs one visible interlocutor on its layer. The engine checks the focus again before acting.

On `speak`, use an empty `approach` for ordinary conversation or give the purpose of the line in up to 72 characters. Only delivered speech records that attempt. The same optional field is available for `give` and `lesson`. A successful native handover or lesson offer can save the private purpose if the actual recipient matches the person in focus. An unsuccessful action, a different recipient or an empty label records nothing. This never creates an item-tracking record or implies that the other person accepted a lesson. Use [watched handoffs](Embodied_NPC_Controller.md#handling-belongings-and-remembering-a-handoff) to recognise a particular object's return.

After hearing new words from that person, `speak` or `wait` can also assess an earlier attempt. Choose an offered reading and handle such as `closed:a1`, select a sentence in `belief_sources` and optionally record an insight of up to 100 characters. The engine takes a short excerpt from the words the NPC understood. The default prompt favours the actual terms in their own words and the motive in the private insight. For example, a witness might agree to attend if a friend comes along, then explain why they need company. Remembering only the explanation can lose the condition. With no insight the excerpt itself is required. Use `none` to leave the reading alone. An unanswered attempt means no reading has been recorded. Silence establishes nothing.

If a reply changes an established personal plan, Reasoning can cite the relevant heard sentence and choose `step_effect` of `keep`, `replace` (supply `next_step`), or `finish`. This affects only the immediate step. A follow-up can change what needs doing without changing the NPC's opinion of the earlier attempt. In that case the engine checks the same note is still current and leaves its text and age alone. A failed write, a stale plan or a missing source blocks the update. Short and long plans are protected. With working plans enabled, use the existing explicit plan tools instead.

If a follow-up request while answering someone exceeds its input ceiling, the controller can narrow the last choice to already authorised `speak` and `wait`. It preserves the observations and tool results. The ordinary ceiling still applies. No further call follows this compact choice.

Use `ai agent recall <npc>` to see what each tier actually received. Exchange notes stay out of general searches, dream consolidation and other people's views. Disabling exchange memory hides them. Clearing character memory with `ai agent memory <npc> clear character` removes them along with that body's other character notes. A remembered promise, refusal or agreement is a personal reading. Current possession, permission and fulfilment still require ordinary game evidence.

### Situational beliefs and promises

When working plans are enabled, each body keeps up to three entries of each kind across conversations, plan replacements and reloads. Oldest entries of the same kind are evicted first. Use `ai agent plan <npc>` to see the subject, source or confidence, reconsideration condition and UTC expiry. No entry grants authority, prevents a tool call or wakes the NPC. All text is untrusted.

- **Observed obstacle.** A definite native refusal to open a visible item records the result for 30 minutes. Matching requires the same visible item. A visibly open item retires that obstacle. A closed item can have been unlocked in secret, so the reminder describes the earlier attempt only. The model decides when to investigate.
- **Local belief.** Routine or Reasoning may use `situation` once per turn with a short topic, summary, confidence (tentative, likely or strong), reconsideration condition and 1-120 real minutes. The same topic revises that room's belief. Zero minutes clears it. A further response uses the same turn budget. For example, a grazing animal might expect a spring to remain dry until rain.
- **Promise.** When addressing a recognised speaker, `speak` can also save a short commitment to that person, the condition for reconsideration and 1-120 real minutes. Successful speech can replace the previous commitment to that speaker. The model chooses whether to make a new commitment. For an existing promise it must choose to keep, replace or release it. Keeping a promise does not extend its expiry. Recognition and visibility are required for later reminders. These short-term intentions are distinct from long-term character notes.

Appraisal sees up to two compact cues. Routine sees up to three and Reasoning up to six, including age, expiry and reconsideration conditions. The current speaker takes priority. A change in relevant cues while the provider is deciding invalidates that decision. Builders can tune responses through DutyCue, DelegatedWork and WorkingPlan.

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

Use [companion](Embodied_NPC_World_Actions.md#walking-together) to route an agreed walk, including the answer to an invitation, a witnessed departure or a change of company. This route starts off.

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
| `personality` | Automatically appended to Appraisal, Routine, Embodied and Behaviour. Use `{{personality}}` for custom placement. The two lower tiers get the first 240 characters. |
| `exchanges` | Reasoning guidance for trying a different approach or revisiting an earlier one when exchange memory is enabled. |
| `beliefs` | Reasoning guidance for forming and reconsidering opinions when the tool and a memory store are enabled. |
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

## Reviewing an objective or promise

The optional `review` route with working plans lets a character reconsider a due objective or a timed promise even when ordinary periodic thinking is off. A minute heartbeat collects the current set of due entries. It checks a saved last-review time, a quiet-until time and the current world. An entry remains eligible for 30 real minutes after it falls due, or until its promise expires if earlier. Several entries can share the same turn. A wait can delay review. When the set changes before admission, the old opportunity is discarded and the next heartbeat observes again.

The request ledger records the last due instant together with the tier charge. The character keeps a copy through ordinary autosave. If a restart finds an older copy, the ledger check catches overlapping reviews, including a group of reminders that spans midnight. An unsent release allows the review to be considered again while it is still due. An uncertain submission consumes the opportunity. Use `ai agent plan <npc>` and `ai agent trace <npc>` to compare the intended time with the actual opportunity. If timing is a hard rule, use a native schedule.

A plan can report progress while a physical action remains pending or turns out to have failed. Recent action evidence is separate from the model's account of the objective. A pupil accepting a proposal does not tell the teacher whether the pupil mastered the subject. Handover observations can distinguish an original item from a lookalike. Successful arrival can appear in an intervening conversation without a second autonomous prompt.

The model sees personal recall only for an eligible recognised participant. Ordinary descriptive text can match several bodies. Where the speaker or entrant is the particular subject of a recollection, the evidence identifies that relationship without giving the model the subject's database ID. A general note never establishes this relationship. Appraisal sees at most one selected recollection, Routine two and Reasoning four. A model can still misinterpret the encounter or decide to behave the same way again.

## Execution and cost

For [world actions](Embodied_NPC_World_Actions.md), choose the level to suit the job. Appraisal can pass on a request. Routine can check visible injuries and choose a single response, such as offering care. Reasoning can make several related choices in one turn. A successful speech ends that turn, so the default instructions favour acting first when the character intends to act immediately. An unfinished job needs another eligible wake. Saved custom prompts keep their own wording.

If a later request is too large, the controller can narrow it to a final choice. It preserves conversation and observation history, retains a reply where available, and keeps complete, already applicable world actions that fit. A compact final choice cannot be used to load a group or start another model call.

A grant is a ceiling. Each level gets only tools it may use in the current world. An offered treatment awaits consent and a queued withdrawal awaits a combat action. Their later results can update the saved evidence without overriding an unconfirmed action. They are quiet by default. With `ai set wake disengage on`, breaking out of melee through the withdrawal tool can trigger one fresh combat decision per NPC per fight. It uses the existing combat route, budgets and authorisation checks.

- Apply existing perception, opt-in, active-body, duplicate and wake checks before calling any model. Batch repeated ambient stimuli by source and event kind. Preserve addressed speech, distinct speakers and meaningful transitions. A new event need not cancel useful work just because someone else spoke nearby.
- A routine turn that bypassed appraisal can request `reappraise` once. Appraisal can dismiss the event or return it to an enabled acting tier. All these calls share the original deadline and round limit. Pass the original perceived event and native receipts alongside a short reason such as “needs a granted source.” Each level receives a fresh, scoped prompt. A permitted routine action ends its decision. Its receipt can trigger reasoning on a refusal where the configured policy and remaining budget allow it.
- Each level, tool discovery and continuation consumes part of the same six-call budget and turn deadline. On a definition that attends to addressed speech, ambient traffic leaves one slot in each hourly allowance greater than one and ten percent of the NPC's daily token allowance. World limits still apply. The engine restores saved mood and intent across restart and discards outstanding model responses and execution tickets. Mood changes may be lost on a crash before the character save.
- [Request scheduling](AI_Controlled_NPC_Operations.md#spending-and-time) gives quick tiers priority with regular opportunities for older work. Each level needs a confirmed reservation before sending. A decision awaiting confirmation can still be interrupted. Neither reservations nor settlement retries extend the model deadline.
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

The trace retains 48 events and the message view retains 16 messages per loaded body. Each entry displays up to 768 characters. Reloading clears this history. Saved mood and plan come from the body's persistent state. Senior administrators can inspect private context. On a Debug build only, an implementor can subscribe with `ai agent debug eliza 1` for one minute, up to five minutes. Match the call number with the trace. Payloads go directly to the subscribing implementor and can contain private dialogue, retrieved passages, memories and tool arguments. Use `ai agent debug off` to stop early. See [privacy and operations](AI_Controlled_NPC_Operations.md).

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

### When an intention may be obsolete

An instruction to take the south exit can still be in the text after the NPC has crossed it. To help the model tell an old instruction from a fresh one, the saved effect keeps a small record of the circumstances in which the NPC chose each immediate and personal short-term intention. These records are independent. Editing a standing instruction or one horizon does not renew the other.

On a later wake, `plans.reconsider` can flag a new room or layer, a transition into or out of a fight, an exit crossed since the immediate decision, an ended walk or an intention older than the session window. An old save or external edit without matching context is labelled unknown. These are observations. The model judges whether a step was completed, became pointless, or is still worth doing. There is no keyword test and no automatic expiry. An objective mirrored in the character's short plan already has its own review rules. Long-term plans are unchanged.

Appraisal sees only the immediate cue. Routine can change the immediate plan and request a longer review. Reasoning can revise both. On the `plan` tool, supply new wording to replace a field, `[clear]` to finish it, or `[confirm]` to renew the context of an unchanged immediate or independent short plan after checking it. Empty or repeated text makes no edit. A wholly unchanged submission reports that fact and leaves an outstanding review pending. Use `ai agent plan <npc>` to compare each cue with the latest outcome. A companion wake can continue after a plan edit, subject to the same round limit.
