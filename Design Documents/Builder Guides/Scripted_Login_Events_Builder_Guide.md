---
slug: scripted-login-events
category: Builder tools
summary: Give witnesses an epilogue and absent characters a catch-up event. Preview the audience and their choices, branch a questionnaire, and follow a saved answer back to the character journal.
---

# Scripted login events

When the harbour chain goes up, the people on the quay see who ordered it. Someone who returns to town tomorrow hears the bells and the rumours. A storyteller can give each audience its own account of the same night. Each player gets a personal copy which they can answer at login or open while playing.

## Choose the audience

A junior administrator can use `scriptedevent` or `sevent`. Create a template for the witnesses. Replace `<quay-room-id>` with the numeric ID of the playable room. Use the actual beginning and end of the scene in UTC.

```text
scriptedevent new The Harbour Chain – Witnesses
scriptedevent set template
scriptedevent set filter AlwaysTrue
scriptedevent set attendance room <quay-room-id> include between 2026-12-03T08:00:00Z and 2026-12-03T08:30:00Z
```

A character who was playing in that room for any part of the window counts, even if they watched quietly. A character who left at the start or arrived at the end is outside the window. Someone whose character was saved on the quay while they were logged out counts as absent. Room attendance establishes location during play. It cannot tell you whether someone saw through darkness, heard particular words, or took part in the action.

Immediately after a scene you can also use `scriptedevent set attendance room <quay-room-id> include last 30 minutes`. This takes the previous 30 real minutes **at the time you set the rule**. Read the UTC bounds back from the preview and use those same bounds for the catch-up template. `scriptedevent set attendance clear` removes the room condition. A character filter prog can further narrow either audience, for example to members of the town.

Attendance history covers up to 30 real days after the engine starts recording. An older time, or an interval with an uncertain departure following a crash, can leave attendance unknown. Check the recipient preview before distributing the event. A missing record from before tracking began cannot establish that someone missed the scene.

## Write the witness questionnaire

Stay on the witness template and run these commands in order. Each question opens the text editor. Type the prompt and finish it with `@` on its own line. Adding an answer opens two editors in succession. The first text is the player's option, and the second describes what follows after they choose it.

| Command | Example content |
| --- | --- |
| `scriptedevent set addmulti` | “The watch asks what you remember of the closure. Will you make a statement?” |
| `scriptedevent set multi 1 addanswer` | Option “Give the watch your account.” Result “The clerk opens the deposition book.” |
| `scriptedevent set multi 1 addanswer` | Option “Keep what you saw to yourself.” Result “The clerk rules a line through the empty space.” |
| `scriptedevent set addfree` | “What did you see or hear on the quay?” |
| `scriptedevent set addmulti` | “May the clerk put your name to this account?” Add “Sign it” and “Leave it unsigned” using `set multi 2 addanswer`. |
| `scriptedevent set branch 1 2 end` | A witness who declines finishes immediately. A witness who agrees continues to the written statement and then the signature. |

`scriptedevent show` gives the overall sequence. `set multi` and `set text` edit a question within its own type. `set move <question> <position>` and `set branch <question> <answer> <destination>` use positions in the overall sequence. A destination can be a later question number, `end`, or `default` to continue in order. Set the route after arranging the questions. The event must still have a valid forward route after an edit.

An answer filter has the signature **Boolean(Character)**. Use `scriptedevent set multi 1 answer 1 filter <prog>` if, for example, only sworn harbour officers may offer official testimony. Keep at least one unconditional option for ordinary witnesses. An optional consequence has the signature **Void(Character)** and attaches with `scriptedevent set multi 1 answer 1 choice <prog>`. The before/after text already conveys the narrative result. Use a consequence when the world itself should change. Keep filters observational because the engine evaluates them when previewing and when checking a player's choice. [FutureProg for builders](FutureProg_Builder_Guide.md)

## Preview and distribute both versions

1. While editing the witness template, use `scriptedevent preview as <character>` to inspect that person's choices and routes. Previewing does not submit an answer or run its on-choice consequence.
2. Use `scriptedevent set preview` to inspect the **recipients**. Check a known witness, a known absentee, and anyone already assigned this template. To assign to the eligible group, run `scriptedevent set autoassign` and review the confirmation. For one eligible PC use `scriptedevent assign <character-id>`.
3. Create a second template called **News of the Harbour Chain**. Set its filter and use `scriptedevent set attendance room <quay-room-id> exclude between <same-start-UTC> and <same-end-UTC>`. Add the question “Who do you turn to when you hear the harbour has closed?” Give it an answer about the watch and another about the boatmen. Describe what each contact knows. Absentees now make a meaningful choice without being asked to remember an event they never attended.
4. Preview the catch-up recipients and distribute that template separately. For a delayed epilogue, set `scriptedevent set earliest <date>` before distributing it. Review its displayed due time.

Assignment copies the questionnaire. Edit the template to change what future recipients receive. Use `scriptedevent list assigned` and `scriptedevent show <id>` to inspect an individual copy. A repeated assignment of the same template to the same character is skipped, including after they finish it. Copies created before the attendance upgrade have no recorded source template. Check old assignments before distributing an existing campaign again. Use a new template for a separate episode.

Preview and bulk assignment check recipients over several game-loop passes. You can keep playing while the scan runs. Wait for the result or confirmation message. If the template's audience changes or you disconnect before assignment completes, start the preview again. A failed or over-budget filter excludes the character or answer it was checking. Staff can identify the prog by ID with `debug performance`. [Callback limits and recovery](../Core/World_Callback_Execution.md)

## Give new characters an event after chargen

On the **News of the Harbour Chain** template, use `sevent set chargen on` to give later arrivals the catch-up story. The engine evaluates each newly approved player character with their final chargen choices. Someone who matches the character filter and the room exclusion receives one personal copy. The original 30-day history limit still applies. For a lasting town introduction, use a separate template with a town-membership filter and no historical room condition.

For an introduction everyone should receive, enable chargen on a completed template with no audience restrictions. A due event appears at first login. A future-dated event waits for its configured earliest time. `sevent show` displays the setting. `sevent set chargen off` stops future assignments. Existing characters can receive the same template through `sevent set autoassign`; turning chargen on by itself only affects future approvals. Cloned templates start with chargen assignment off.

If the harbour chain comes down on 10 December at 18:00 in your account’s time zone, use `sevent set chargen on until 2026-12-10 18:00`. A character approved at 17:59 receives the catch-up and can finish it on a later login. A character approved at 18:00 or afterwards skips it, even if they submitted their application earlier. Staff can still assign the template manually.

For a two-week campaign, use `sevent set chargen on until 14 days`. The deadline is fixed when you enter the command. `sevent show` displays the cutoff in your time zone and marks it expired once it passes. Use plain `sevent set chargen on` to return to open-ended assignment.

## Take the event as a player

A player in the world receives a short notice when a ready event is assigned. They can keep playing. For a future-dated event, the notice gives its availability time and a player who is still online also receives a notice when it becomes due. At or after the earliest time, `events` lists what they can answer, `events <number>` opens the listed event, and `events id <id>` selects a particular assignment. Due events also appear during login.

Choose the number beside the answer you want. Read its result and type `done`. For a written response, finish with `@` on its own line. At a choice or result, use `back` to leave. In the text editor, use `*cancel` to discard the current draft. Previously submitted answers stay with the character. Reopening it resumes the questionnaire. Finishing from the world returns control to your character in place. The completed questions and their answers appear together in a character journal entry.

### Let players continue in Discord

A linked account can read the same current question with `/events list` and `/events show`. Players select an option or write a reply in the private form, then confirm. The typed `/events answer` command accepts an assignment ID, prompt code and reply. `/events alerts` controls optional private reminders. See the [slash and prefix examples](../Core/Discord_Remote_Operations.md#private-scripted-events).

The engine claims each response against its saved assignment and current question. A stale editor cannot replace an answer from the other client. The ordinary character journal and staff recovery paths still apply. Test consequences with an offline character. Progs that depend on a live controller, current room audience or immediate player interaction need a suitable fallback.

## Recover an interrupted consequence

The engine records a choice before starting its on-choice prog. If the process stops mid-prog, restarting that prog could apply a payment or another world change twice. Inspect the assigned copy with `scriptedevent show <id>` and check the affected world state. Correct any incomplete effect through the owning system. Then edit the assigned copy and use `scriptedevent set acknowledge <question-number> <reason>` to record what you verified. The player can continue from the recorded answer.

## Run a series of timed decisions

For an investigation where the response records a personal belief and everyone reaches the same ending, use a [timed opinion consultation](Story_Opinion_Builder_Guide.md). A [worked example](../Core/Story_Scenes_and_Discord.md) combines NPC scenes, scheduled developments, a notice board and private invitations.


An Admin can use `storyarea` to give a group a sequence of timed decisions. Each area runs independently. A ballot chooses one undertaking, which runs for a fixed time. At its end a prog can determine the outcome. The next eligible ballot opens automatically. All durations are **real minutes**. An area starts disabled.

### Rehearse a short ballot

Create a dedicated Scripted Event template with one multiple-choice question and at least two answers. Put the question, stakes and alternatives in the prompt. Use the template's character filter for the electorate. Leave answer filters at their unconditional default and omit answer consequences. The system adds abstention. Leave chargen assignment and room attendance off. Do not manually assign the template.

Suppose template 42 asks which repair to fund. Its first answer backs roads and its second backs mills. Run this example in a test world. Replace the example IDs with the area and arc IDs you receive.

```text
storyarea new Public Works
storyarea list
storyarea queue 1 42 3 4 none none none roads 6 mills 8
storyarea show 1
storyarea preview 1 1
storyarea resume 1
```

The vote lasts three minutes. Roads gets six minutes of work, mills gets eight and the caretaker response gets four. For a week of voting use `10080`. The three `none` arguments omit the eligibility, resolution and effect progs. This lets you test assignment and timing before writing story consequences. Queue a second ballot before resuming to test automatic progression.

The engine takes the first eligible queued arc in ID order. It skips ineligible entries and tries them again when selecting the next ballot. Queue specific branches before general fallbacks. If nothing qualifies the area pauses. Check `storyarea list` for the reason, add content or correct the condition and resume. Use `storyarea remove 1 2` to withdraw a queued arc before it opens.

Each queue entry captures the wording, answer keys in template order, durations and prog IDs. Editing the original template affects future queue entries. Referenced progs remain live, so give changed behaviour a new prog ID when older arcs must keep their rules. A new queue entry may reuse the same template. Each gets a separate roll.

### Cast and count votes

The roll includes active player characters, including those offline, who satisfy the template filter. No filter admits all active PCs. Guests, retired and archived characters and NPCs are excluded. The engine scans in batches and publishes the copies together. A failed filter pauses the area. Later membership changes wait for the next ballot.

Use `events` to open a ballot and `back` to defer. The area name appears before the template title so players can distinguish simultaneous ballots. The prompt gives the closing time in the player's local time, including seconds. The first accepted answer is final. It completes the ballot and creates a journal entry. Typing `done` or `back` on the result screen just closes it. The server rejects submissions at or after the closing instant, including from open menus. Expired ballots disappear from login and `events`. Normal Scripted Events keep their usual availability. Individual choices are accessible to staff.

The option with most votes wins. Ties favour the first listed of the leaders. No substantive votes, including an empty roll, selects `caretaker`. Use unique keys of up to 64 ASCII letters, digits, hyphens or underscores. The keys `caretaker` and `abstain` are reserved.

### Weight a consultation

Each response normally counts once. To give different characters different influence, use an unfiltered template and add `weight <prog id>` after the last choice, before any `at` offsets.

```text
storyarea queue 1 42 10080 1440 none none none roads 1440 mills 1440 weight 104
```

Here prog 104 returns a Number for one character. Use a read-only prog. Return 1 for ordinary support and, for example, 2 for someone with relevant experience. Return 0 to exclude a character. Put any eligibility checks in this prog. A negative, fractional or missing value, a value over 2,147,483,647 or a failed callback pauses opening for repair.

Each included PC gets one question. The engine saves the points with the opening roll. Reboots and later changes of standing do not alter them. `storyarea preview` identifies the weighted electorate and `storyarea show` reports points, including abstentions separately. The highest total wins under the same tie and caretaker rules. Explain the influence rule in the prompt and use the effect to announce who issues the resulting order.

### Connect work and consequences

```text
storyarea queue 1 42 10080 10080 101 102 103 roads 20160 mills 30240 at 7200 14400
```

Here 101, 102 and 103 are example prog IDs. Replace any optional slot with `none`. The template's character filter is separate from the gate.

| Slot | Signature | Purpose |
| --- | --- | --- |
| Gate | Boolean() | Read settled world conditions to decide whether the ballot can open. |
| Resolver | Text(number arc, text winner, datetime deadline) | Return an ending key of 1 to 120 characters. Without this prog the ending is `complete`. |
| Effect | Void(number arc, text winner, text step, text outcome, datetime deadline) | Apply the selected changes. The outcome is empty until `finish`. |

Keep the gate and resolver observational. The effect receives `start` after the tally, `step1` and `step2` at the specified offsets from the start of work, and `finish` after resolution. Offsets must increase and require an effect prog. Only offsets before the winning deadline can fire. Work that has already expired proceeds directly to resolution. Cast and compare times in UTC using `now()`. The arc number identifies this occurrence across restarts.

Use the start effect to publish [a board notice](Boards_and_Helpfiles_Builder_Guide.md) and store the arc ID, winner and deadline in registers. [Project hooks](Projects_System_Builder_Workflows.md) can then restrict initiation, bind a job to the arc and record timely completion. Check the stored deadline in those hooks so late work cannot change the result. The resolver can read that evidence. Use the finish effect to apply rights, retire temporary access and post the result. These actions are authored separately. A bare ballot makes no automatic changes to projects or knowledge.

### Pause and recover

The game checks areas at startup and approximately every ten seconds. If downtime crosses the voting deadline, work receives its full duration from when the tally runs. `storyarea pause 1` suspends dispatch. Existing deadlines and voting continue. `storyarea resume 1` re-enables dispatch.

The engine saves the winning branch or ending before invoking a world-changing effect. An interrupted start, development or finish pauses its area for review. Use `storyarea show 1` and `storyarea preview 1 2` to identify the arc and step. Check the actual world state and complete any missing effects through the owning systems. Only then use `storyarea acknowledge 1 2 Verified the repair notice and access`. This logs your account and reason and advances past that effect without replaying it. Resume separately. An interrupted effect cannot be rolled back automatically.
