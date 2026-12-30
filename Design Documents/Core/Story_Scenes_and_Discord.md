# Story scenes, personal events and Discord

Give a player who was present a scene to take part in. Leave a public account for people who missed it. Ask each affected character any personal questions through Scripted Events. The three can disagree in character. They share the same underlying game state.

## What to build where

| Builder need | Existing system | Addition |
| --- | --- | --- |
| Have two NPCs demonstrate something in a room | A published [performance work](../Builder%20Guides/Staged_Performance_Builder_Guide.md) and a production binding actual people, places and props | Protected local triggers, a bounded choice and forward branches for interactive scenes |
| Let a player intervene | Normal roleplay, explicit commands, hooks and FutureProg | Accept one in-room response at the right cue. Take a fallback path on silence. |
| Make an intervention matter after the cast leaves | Registers, physical actions, authored board posts and gated story arcs | A guarded outcome on a successful run, with an identifiable occurrence |
| Ask for a personal opinion before a common revelation | The [story clock](../Builder%20Guides/Scripted_Login_Events_Builder_Guide.md), offline distribution, individual copies and journals | A timed investigation, one private answer and a common ending with no winning doctrine |
| Reach absent players | Verified Discord links, the authenticated bridge, private responses and confirmation buttons | Opt-in due alerts and a private event inbox using the engine's own questions and consequence handling |
| Announce public news off game | Ordinary [board posts](../Builder%20Guides/Boards_and_Helpfiles_Builder_Guide.md) and Discord channels | Explicit one-way publication of new posts on selected public boards |

## A production from beginning to end

A harbour official has a sealed manifest. A porter recognises a false mark. Players can ask to see it before the ship sails. If nobody asks, the ship can still sail. The manifest remains available as evidence. Keep the civic decision on its own clock so a missing porter cannot freeze the campaign.

Stand at the quay with both NPCs present. Substitute their visible keywords for `clerk` and `porter`. Staff create and restrict a work, add named stage positions, then bind a production to real people and places. The question is cue 3. Silence and `leave` jump to cue 6. Choosing `ledger` reaches cue 4. The end at cue 5 prevents the two responses from running together.

```text
performance work new The Harbour Seal
performance work edit "The Harbour Seal" scene restrict
performance work edit "The Harbour Seal" place add quay
performance work edit "The Harbour Seal" role add clerk npc true quay
performance work edit "The Harbour Seal" role add porter npc true quay
performance work edit "The Harbour Seal" cue add clerk quay speak - 3 The ship has leave to sail.
performance work edit "The Harbour Seal" cue add porter quay speak - 3 Since when has the seal had six stars?
performance work edit "The Harbour Seal" scene ask quay 45 end Do you want a closer look?
performance work edit "The Harbour Seal" cue add clerk quay speak - 2 Fetch the old ledger.
performance work edit "The Harbour Seal" scene end
performance work edit "The Harbour Seal" cue add clerk quay speak - 2 Then let her sail.
performance work edit "The Harbour Seal" scene label 6 depart
performance work edit "The Harbour Seal" scene timeout 3 depart
performance work edit "The Harbour Seal" scene option 3 ledger 4 Ask for the ledger
performance work edit "The Harbour Seal" scene option 3 leave depart Let the ship go
performance work validate "The Harbour Seal"
performance work publish "The Harbour Seal"
performance plan new "Quay reading" "The Harbour Seal"
performance bind place quay here
performance cast clerk clerk
performance cast porter porter
performance preview
performance scene arm "Quay reading" repeat 300
```

A player uses `performance scene here` and `performance scene start "Quay reading"`. They have 45 seconds from the prompt to enter a displayed command such as `performance reply a24b80e1-3 ledger`. A different run has a new code. The production can start again after five minutes and cleanup. To grant a unique discovery, attach an outcome prog with the visitor parameter and check their existing knowledge or register before granting it.

### Put the story clock in charge

For an unattended announcement, make a separate restricted production with speech and action cues only. Arm it using `performance scene arm "Quay announcement" ambient-once 0`. Obtain its plan ID and trigger token with `performance scene token "Quay announcement"`. Keep the token in a private staff-controlled FutureProg. Rearming replaces the token.

For example, a private Boolean helper called `SoundTheBell`, with no parameters, can contain the following line. Replace both example values.

```vb
return queuenpcscene(42, "private-token-from-the-armed-production")
```

A [timed consultation](../Builder%20Guides/Story_Opinion_Builder_Guide.md) can run that helper on the finish step. A Void effect takes Number `arc`, Text `winner`, Text `step`, Text `result` and DateTime `deadline`. Here the public notice is the fallback for anyone who missed the announcement. Replace 17 with a dedicated public board ID.

```vb
if (@step == "finish")
    var requested = @SoundTheBell()
    var notice = addboardpost(toboard(17), "The harbour inquiry", "The clerk has filed the manifest at the quay.")
end if
```

Here a true return means the story effect accepted the request. The clock attempts the start on the game thread after the effect succeeds and before it confirms the step. It checks the token, authority, cast and venue again. Restricted scenes enforce the world script limits for visitor, performer and understudy eligibility. A failed or over-budget rule makes that person ineligible. Report successful completion from the production’s outcome callback. A missing performer, a blocked action or a restart can interrupt it. Keep the independent story deadline and the fallback report useful in all cases. For a local visitor, call `startnpcscene(42, @visitor, "private-token")` from an appropriate [event hook](../Builder%20Guides/Events_Hooks_and_Scripted_Interactions_Builder_Guide.md).

Keep typed cues. Speech goes through language and perception, movement through exits, and props through inventory. A response selects a branch. It cannot make a PC speak, consent to a transfer or perform a physical act. A failed action uses the performance hold and cleanup rules. A restart interrupts the performance. Do not repeat an uncertain side effect. A later notice must describe what happened, including cancellation when relevant.

## Which audience hears what

- **Present.** Public action uses ordinary sight, hearing and language. Use stage links only for intended audience rooms. Room attendance can establish that a character was playing there during a window. It cannot establish what they perceived.
- **Absent.** Publish a brief report with a lead and a place to investigate. Let players hear it in the game without needing Discord. Reserve personal events for the invitation, decision and lasting result. Four new clues need not mean four interruptions at login.
- **Private.** The player opens a private inbox, chooses a character’s assignment, then selects an option or writes a reply. They can review the full answer before confirming. The bot requests each question for a verified account. Only the engine resolves the character, evaluates filters, saves a response, runs a consequence and chooses the following question. Private results never go to an announcement channel.
- **Public.** Use a dedicated unrestricted board. Mirroring publishes a new post's title and body. Treat this as publication outside the game. Keep witness lists, investigation flags, staff notes, private reports and personal answers out of the post. A Discord reader cannot write back through the mirror.

## Release checks

1. Rehearse an intervention, silence, simultaneous responses, missing cast and a restart during a scene. Verify cleanup and a single lasting result. A guest or a spectator in a remote audience room must not seize the response.
2. Cross a clue release and the opinion deadline offline. Check timely answers, uncertainty, abstention and an empty roll. Confirm identical public outcomes and personal journals.
3. Open an event in game and through Discord. Change the available choices, race two replies, defer a text editor and try an expired confirmation. Verify the chosen answer, consequence count and journal. Repeat with an offline character and a failed prog.
4. Disable notifications, unlink an account and withdraw board access while delivery is pending. Check that nothing private becomes public. Disconnect and reconnect the bot. Rehearse duplicate acknowledgements, a missing channel and blocked DMs without delaying game progression.

Use the [Discord operations guide](Discord_Remote_Operations.md) for account linking and the [protocol guide](Discord_Bot_Protocol_and_Settings.md) for deployment. The engine must remain usable throughout a Discord outage.
