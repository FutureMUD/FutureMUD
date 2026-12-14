---
slug: ai-controlled-npcs
category: NPCs and AI
summary: Give an NPC a purpose, choose what it notices and which actions it can take, then rehearse its behaviour and diagnose slow or missing replies.
---

# Building an AI Controlled NPC

Use an AI Controlled definition when you want an individual character to decide how to pursue a purpose. A builder chooses what the character knows, what can attract its attention, where it can act and which actions it may try. The model chooses its intentions, priorities, words and next action. The game checks the character's senses, authority and physical circumstances and reports what actually happened.

An NPC might believe that a visitor returned a borrowed lantern, lend it again, refuse a loan or lie. Only a successful transfer changes hands. A duty to protect the keys can influence judgement. A transfer restriction prevents giving them away.

**Start in game with `ai agent setup`.** It reads the current world settings and prints a checklist. You can create, attach, check and rehearse a definition with the service off and without a provider key. There is no external request until both the world service and the definition are active and an eligible event occurs.

## Pick a starting point

Create an empty definition with `ai edit new aicontrolled <name>`, then apply **one** starter. A starter sets ordinary editable values on a fresh definition. Changing the profile later updates all definitions using it. The profile sets models and limits. It gives no permission to act.

| Use | Command | What can happen initially |
| --- | --- | --- |
| A clerk who answers only when addressed | `ai set starter quiet` | A directed remark reaches the decision model. The clerk may answer or wait. No shared thinking profile required. |
| A conversational specialist | `ai set starter conversational village` | Appraisal screens nearby speech. Direct speech and follow-ups reach Reasoning. |
| Someone with independent work | `ai set starter worker village` | A player arrival reaches Routine. Direct speech reaches Reasoning. Working plans, speech, inspection, emotes and waiting are available. |
| A quiet creature | `ai set starter creature village` | A player arrival reaches Appraisal. Routine can inspect, emote or wait. This can run with Reasoning disabled. |

The last three examples use a profile called `village`. Use `ai agent thinking profile list` to find a real one. `quiet village` uses the profile's Reasoning level for direct speech. Each starter begins with personal knowledge. None adds a periodic timer, motion, gifts, persistent character notes or general notes. Shared profiles and world limits need an implementor.

## First conversation

Use an ordinary nearby NPC with a unique keyword. Here the NPC is Meri and the shared definition is VillageClerk. Stand in the permitted room.

```text
ai edit new aicontrolled VillageClerk
ai set starter quiet
ai set role You keep the village records and help visitors find their way.
ai set voice Brisk, curious and easily distracted by local news.
ai set area add here
ai agent check
ai add VillageClerk Meri
ai agent check Meri
ai agent simulate Meri
ai agent simulate Meri direct Is the office open?
```

Check the name, room, model, limits and tools. A local simulation shows a possible request. It will never tell you what an NPC will decide. For a test with someone else, use `ai agent simulate Meri direct from Raven Is the office open?` while both can see Raven. If a builder is invisible, choose a visible speaker. Exact definition names and IDs win over nearby keywords for `check`.

Read the result in this order.

1. Check the event, level, model and input bound. Compare the bound with the level's limit.
2. `Loaded tools` are ready in this request. `Discover` groups list further actions the model can request this turn. Another request costs time and tokens.
3. `Outside this level's grants` means the action belongs to a different thinking level or has no grant here. Check `ai set tools show <tool>` and the Routine list.
4. `Granted but unavailable here` means changing the list alone may have no effect. Check the character, location, participant, equipment or current activity. Senior staff can add `detail` before the example speech to inspect the scene.

If the output says **deferred**, a native check depends on a game script that could have side effects. A partial example omits those actions and their context. The real request may be larger. If even the scene requires the script, no draft is shown. Verify that case in a disposable game. Senior staff see which FutureProg needs checking.

When the operator is ready for paid traffic, enable this definition. If the service is off, an implementor must also enable it. Turning on the world can start work for **all** active definitions.

```text
ai edit VillageClerk
ai set active on
ai close
tell Meri Is the office open?
ai agent status Meri
```

`tell` here means **spoken, directed language**. `say` is room speech and the quiet starter ignores it. Players use their ordinary speech commands, language and accent. An NPC may decide against answering. A fallback line is a local response to unavailability, never a promise that another answer is coming.

### Which thing am I changing?

| Command | Scope |
| --- | --- |
| `ai edit VillageClerk`, `ai show VillageClerk`, `ai set` | Shared behaviour. Changes affect every attached body. |
| `ai add VillageClerk Meri`, `ai remove VillageClerk Meri` | The live attachment. `ai npclist VillageClerk` shows users of a definition. |
| `npc set ai add VillageClerk` | Future loads from the edited NPC template. Submit and approve as usual. |
| `ai agent pause Meri`, `ai agent resume Meri` | The selected physical body. Senior staff can hold it across restarts. |
| `ai agent policy show` | World models, concurrency and spending limits. |
| `ai agent thinking profile show village` | Shared thinking models, efforts and per-level ceilings. |

One AI Controlled definition per character. Avoid multiple owners for movement, pursuit or feeding. Use `ai agent check Meri` with the actual NPC present. Resolve competing AIs before activation. Group AI control is outside the supported setup. You can keep specific helpers such as an ordinary lawyer's appointment mechanism or an Animal AI configured for embodied control.

## Personality, duties and decisions

Write **who** in `role`, **how they sound** in `voice`, and **what they care about** in `prompt personality`. Give them particular loyalties, weaknesses and ways of making up their mind. Use `agenda` for broader guidance and `duty` for standing responsibilities. A description, a mood or an order grants no access to the world.

For example, with a worker definition open in a classroom, try the following.

```text
ai set role You teach civil law and keep the lecture room ready for the next class.
ai set voice Dry humour. Speak as you would over a shared desk.
ai set prompt personality You love a good objection. You are fond of shy students and rather vain about your handwriting.
ai set duty set students 8 Help visitors with their studies and find time for those you have kept waiting.
ai set duty set supplies 5 Keep writing supplies ready and see that borrowed supplies come back.
ai set duty set welcome 3 Help new arrivals find the right office.
ai set tools add open
ai set tools add get
ai set tools add put
ai set thinking routine tools inspect emote speak wait open get put
ai set thinking route periodic reasoning
ai set wake interval 10 minutes
ai set thinking route review reasoning
ai set thinking route gesture appraisal
ai set thinking route pc-exit appraisal
```

Up to six duties use priorities 1 through 9, with 9 highest. These are responsibilities the model weighs. It can address one, leave another open, change its mind or wait. No duty creates a scripted sequence. `ai set duty list` shows them. `ai set duty remove supplies` withdraws that responsibility and flags linked work for reconsideration.

**Periodic wakes cost tokens even in an empty room.** Start with the timer off if the character need only respond to visitors. A periodic wake needs both an interval and a route on a tiered controller. A timed review needs planning and a usable `review` route. It can run without periodic wakes. A review gives the model a chance to reconsider. It cannot force an action, bypass a delay, wake an unconscious body, promise an exact time or override a budget.

| Level | Typical input | What it may decide |
| --- | --- | --- |
| Appraisal | Event, temperament, mood, immediate intention and small relevant cues | Ignore, adjust mood, request reconsideration or escalate. No world actions. |
| Routine | Current scene, recent outcomes, immediate and short plans, available instructions, selected memories | Perform an allowed step, speak, wait, edit immediate intent or ask for help. May own the short plan when Reasoning is disabled. |
| Reasoning | Broader context, responsibilities, available knowledge, commitments, personal plans and unfinished work | Choose and revise goals, weigh competing aims, delegate, resume or abandon work and use its authorised tools. |

The immediate intention has one slot. Short and medium intentions use the character's short and long plan fields where applicable. A working objective, a personal ambition and an activity under way are distinct. For instance, lending chalk can finish a delivery while leaving a promise to get it back. Moving through a door can be interrupted even if the plan remains.

`ai set tools list` groups the catalogue. `ai set tools show put` explains one action. Grant the action to the definition first. Give Routine a subset with `ai set thinking routine tools ...`. **That command replaces the list.** Only currently relevant choices can be loaded or used. Perception, ability, location, target identity and the current grants are rechecked by the game.

`ai set prompt` lists the editable sections. Inspect a section with `ai set prompt show routine`, edit with `ai set prompt routine` and restore the current engine default with `ai set prompt reset routine`. The full templates are powerful. Try role, voice, personality and examples before replacing an entire tier. A custom template takes precedence over future default wording.

## Add only the abilities the job needs

Each fragment below extends an appropriate starter. Replace names, room IDs, knowledge and item prototypes with records from your world. Change one thing at a time and run `check` and `simulate` again. Leave the definition inactive during setup if the service is already in use.

### Teach a subject and help visitors

Start with `conversational village`. Set a role, voice, allowed classroom and an attention cue such as `ai set attention cue Notice your name, a raised hand and questions from the class.` A source document and a teachable game knowledge are different things. In this example the curriculum has the keywords `contracts` and `evidence`, and the actual knowledge is called `Academy Civil Law`. Substitute a term and a subject from your game. A senior administrator opens the reference document with `aisr edit <id>` and grants read access to this definition. An administrator can then configure the teacher.

```text
aisr set npc allow AcademyTutor
aisr set npc list
aisr close
ai edit AcademyTutor
ai set tools add curriculum
ai set knowledge grounded
ai set tools add lesson
ai set lessons add Academy Civil Law
ai agent preview AcademyTutor What evidence establishes a contract?
```

Look for the curriculum under **Matching Granted References**. If nothing matches, check `aisr set npc list` on the edited document, its keywords and the question. In the example, asking about registering an appeal matched nothing. An empty search says nothing about whether the teacher can offer a game lesson.

With the definition attached, try `ai agent simulate <teacher> direct Can you teach me?`. If the lesson is unavailable, the **Teaching** line distinguishes missing subject grants, a teacher who lacks a teachable subject and an unavailable offer.

Grounding is useful for syllabus facts. The NPC can still greet a visitor or give a personal opinion. A lesson needs the teacher's actual teachable knowledge and a suitable pupil. The player accepts or declines the normal proposal. A held lesson and a pupil actually acquiring knowledge are separate outcomes. For NPC students, use `ai set attention peers on` on both sides and grant the student `study`. See the [academy example](../AI/Academy_Teacher_Implementation_Plan.md).

To offer to guide a visitor, add each route room to the area. Grant `move`, `offer_to_guide` and `end_travel`. Set `ai set thinking route companion reasoning`. For the other walking role grant `join_as_follower` and `follow` alongside `move` and `end_travel`. Allow the corresponding tools on Routine if it will handle the crossing. The player chooses whether to go. Leaving a journey has a native effect. A spoken request to pause is something the character has to understand. See [walking together](../AI/Embodied_NPC_World_Actions.md#walking-together).

### Lend a lantern and keep a key

Start with `worker village` and add the keeper's room. The keeper needs a direct route to Reasoning and an enabled Routine level for the return. Suppose lanterns use prototype 914 and keys use 905. Set limits before granting transfers.

```text
ai set transfer items only 914
ai set transfer protect 905
ai set transfer recipients speaker
ai set tools add give
ai set wake item add 914
ai set thinking route handoff routine
ai set memory character on
ai set planning on
ai agent simulate keeper direct as reasoning from Raven detail May I borrow a lantern?
ai agent simulate keeper handoff as routine from Raven detail lantern
```

A watched prototype controls attention and memory. The transfer rules actually protect possessions. The items list, protection list and recipient rule are separate settings. Each list replaces the corresponding old one. Use up to 24 prototype IDs separated by spaces. Protection wins. Packing the key inside an allowed bag cannot get it out. Connected items count too. Overly large item trees are refused.

`recipients` accepts `any`, `players`, `npcs`, `allies` or `speaker`. A restricted recipient policy also blocks public drops and limits putting items away to the NPC's own inventory. Use `items any` to remove the positive list and `protect none` to remove protection. These settings limit voluntary transfers by this controller. They cannot prevent theft, loss or changes made by other game systems.

Use the two rehearsals at different points. For the loan, have the keeper hold the lantern and key, with Raven visible and able to receive the lamp. The senior-only `detail` view shows why the key was excluded. For the return, Raven must hold a visible watched lantern. The simulation supplies the handover cue to Routine and leaves the lantern with Raven. After a real exchange use `ai agent recall keeper` to compare what actually happened with what the keeper remembers.

### Give a leader an area and a pool of recruits

Start with `worker village`. Grant the rally room and every permitted approach. Use the loaded primary NPC **character IDs** for the roster. This example allows a choice from three recruits. It gives the leader no pre-written route.

```text
ai set area add here
ai set area add 121
ai set area add 122
ai set patrol discretionary here 2 30 Watch the approaches to the bridge. Bring your party back and report anything unusual.
ai set patrol roster add 301
ai set patrol roster add 302
ai set patrol roster add 303
ai set tools add patrol_status
ai set tools add patrol_begin
ai set tools add patrol_enlist
ai set tools add patrol_cross
ai set tools add patrol_finish
ai set tools add patrol_invite
ai set thinking routine tools inspect emote speak wait patrol_status patrol_cross
ai set thinking route periodic reasoning
ai set wake interval 2 minutes
ai agent check
```

An order can be fully configured while no outing can start. Put the leader and at least one free, ordinary recruit together at the rally point. Run `ai agent simulate <leader> periodic`. Look for `patrol_begin` under the available patrol tools. If it is missing, read the **Muster** line and check the roster, room and other controllers. An assigned circuit needs everyone on its roster. A standing order only needs one eligible recruit to start.

The leader chooses the objective, a return condition, a first recruit, whether to take a second and which visible exit to try. A player can decline or leave. Omit `patrol_invite` for NPCs only. An expedition has 30 minutes here. Allow enough opportunities for mustering, travel, delays and returning. The order persists after an outing. A changed order or an expired outing requires fresh choices.

Use `ai agent plan <leader>` to compare the actual trail with the leader's report. A refused crossing is evidence of an attempt. Returning to the rally point alone does not report success. For a fixed beat use the separate assignment and route commands under `ai agent help patrol`. See [patrol behaviour](../AI/Embodied_NPC_Controller.md#leading-a-reconnaissance-patrol).

### Feed and rest without a second decision maker

Start with `creature village` and set a role and the permitted rooms. This example uses the lower two levels. The animal can walk without waiting for a visitor. It knows one familiar place and can learn others.

```text
ai set thinking override reasoning off
ai set needs on
ai set planning on
ai set tools add move
ai set tools add position
ai set tools add drink
ai set tools add eat
ai set tools add remember_source
ai set thinking routine tools inspect emote wait move position drink eat remember_source
ai set resource memory 8
ai set resource add water 1415 The spring is north of the den.
ai set thinking route periodic routine
ai set wake interval 5 minutes
ai agent check
```

Grant `graze` for a grazer. Grant `forage` and `eat` for a gatherer with the appropriate skill. Include the chosen tools in the Routine list. Put real, usable supplies and forage profiles in the game. A landmark is a recollection. A room description can be out of date. An inspection reports what was in reach at that moment. The model can still make a poor choice or persist with an unproductive search.

For sleep or [native hunting support](../AI/Embodied_NPC_Hunting.md), configure an individual Animal AI with `ai set hunting embodied on` while **editing the Animal AI**. Set its activity hours, sleeping and refuge. On the **AI Controlled definition**, use `ai set dreaming on` for a single review opportunity each eligible sleep. An idle period, unmet needs or an unsuitable refuge can affect native sleep. Routine alone can consolidate spatial experience. Deeper personal notes require the corresponding level and memory grants.

Turning external decisions off leaves the ordinary metabolism running. Arrange care or explicit native intervention during an outage. See [food, water and sleep](../AI/Embodied_NPC_Controller.md#hunger-and-thirst).

### Give someone a private motive

A boastful keeper, cautious student or deceptive stranger can use the same speech and memory configuration. Give each character a different reason to care and a boundary they might test. Keep secrets in the right character's instructions and watch who can read each reference. A model can choose to repeat or reveal information given to it.

```text
ai set memory character on
ai set memory character limits 12 3 320
ai set memory exchanges on
ai set memory general on
ai set memory general limits 8 1600
ai set tools add belief
ai set tools add recall_memory
ai set tools add relationship
```

Use tiered thinking and planning for the full set. The character store is limited by people, notes per person and bytes per note. The general store is limited by notes and total bytes. A world ceiling can further restrict them. Exchanges take a character note. A character may form a false belief. Its recollection of a promise, a person's statement and a witnessed action remain distinct.

### Other jobs

- [A manual court](../AI/Embodied_Court.md) needs actual appointments, a legal authority and a docket. An AI grant never confers judicial authority. Have a qualified human available to finish a stalled case.
- [World actions](../AI/Embodied_NPC_World_Actions.md) covers movement, equipment, health, fieldcraft, communication and the limits of the current catalogue.
- `ai set callback <prog>` and `ai set tools add callback` bind a narrow Boolean assessment of a visible item. Only the approved, non-static character/item predicate form is accepted. Rebind after edits. The model cannot name an arbitrary program to execute.

## Diagnose a silent character

| Symptom | Check first | What to look for |
| --- | --- | --- |
| Nothing happens | `ai agent check Meri` | Right definition, attached body, enabled definition and service, provider configured, eligible room and usable trigger. |
| Directed speech works but greetings do not | `ai agent simulate Meri ambient Hello Meri` | Ambient speech and its route. Quiet starters listen only to directed speech. Appraisal can deliberately ignore the event. |
| Wrong action or no tool | `ai set tools show give` then `ai agent simulate Meri direct from Raven detail May I borrow it?` | Definition grant, Routine subset, permitted group, speaker, visible target, access and hands. `detail` needs senior staff. |
| A step was repeated | `ai agent plan Meri` and `ai agent trace Meri` | Check the actual receipt, ongoing activity, objective, last revision and next wake. A description or promise alone proves no physical change. |
| A visitor has been forgotten | `ai agent memory Meri status` and `ai agent recall Meri` | Recognition, available notes, selected memories, relevant grants and limits. Senior staff can inspect the actual recall. |
| A turn is stuck on `Reserving` | `ai agent status Meri` and `ai agent health` | The NPC is waiting for its budget check to commit. A failed settlement pauses new submissions while the game retries. Watch `Settling` and the failure counts. |
| A turn was late or too large | `ai agent health Meri` and `ai agent simulate Meri` | Queue time, world and body allowances, input bound, level ceiling and output reservation. A turn may require several requests. |
| Staff need to intervene | `ai agent pause Meri` | Check the actual room, any agreed travel, party or hearing. Resume only once control is clear. |

Use `ai agent help` for the topic list. For operating limits, privacy, outages, evidence and deployment checks, see the [operator guide](../AI/AI_Controlled_NPC_Operations.md).
