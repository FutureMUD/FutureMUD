---
slug: staged-performances
category: Performances and rites
summary: Write, cast and rehearse a performance with roles, cues, stage equipment and audience access.
---

# Building and staging a performance

A **work** is the reusable script. Its roles, places, exits and props have names such as `speaker` and `platform`. A **production** uses one published revision of the work and binds those names to people and things in your game. You can rehearse the same script in a different hall by making another production.

## Write a first work

This short address takes one player and one room. An ordinary player can write it, stage it and perform it.

To start from an existing script instead, type `performance work fixtures` to list the three templates. For example, `performance work fixture concert "Friday Concert"` creates a draft for your account. Use `performance work show "Friday Concert"` to inspect its roles and cues, then edit and publish it before binding the venue.

```text
performance work new Evening Address
performance work edit "Evening Address" place add platform
performance work edit "Evening Address" role add speaker pc true platform
performance work edit "Evening Address" cue add speaker platform speak - 0 Welcome to tonight's gathering.
performance work edit "Evening Address" failure speaker The address has been called off.
performance work show "Evening Address"
performance work validate "Evening Address"
performance work publish "Evening Address"
```

Use short, distinct keys. `true` makes the role required. The dash occupies an unused cue argument, and `0` requests no additional pause. Validation checks the script's references. Publication makes the revision available to other organisers. Editing a published work creates a draft revision. Productions that already use an earlier revision keep it.

## Cast it and open the doors

Stand where the address should happen. Substitute the local keyword for the speaker, or use `self` if you are taking the part.

```text
performance plan new "Friday address" "Evening Address"
performance bind place platform here
performance cast speaker self
performance preview
performance call
performance signin "Friday address" speaker
performance start
```

The speaker receives the suggested words privately. Say or emote your own address, then type `performance done` to yield the floor. Use `performance status` to check the outcome. A later `performance call` on the selected production opens a fresh registration. For another staging of the same work, create a new named production.

## Choose roles and cues

| Role mode | What happens at the call |
| --- | --- |
| `npc` | Cast an eligible NPC. A player organiser needs a host with authority to assign that employee. |
| `pc` | The designated player must register at the starting room and layer. A required empty part holds the start. |
| `either` | Cast a PC or NPC. Use `performance cast speaker <player> fallback <npc>` for an understudy who can take over when needed. |

Players can use `performance calls` at a starting mark and `performance volunteer "<production>" <role>` to offer themselves. An organiser can use `performance assign "<production>" <role> <person>` or `performance remove "<production>" <role>` until kickoff. A player can withdraw. Travel and physical cues advance when the action succeeds.

Enter cues in performance order with `performance work edit "<work>" cue add <role|-> <place|-> <verb> <target|-> <seconds> [text]`. Use `performance work show "<work>"` to see cue numbers. Remove a cue by its current number, starting at 1. Append subsequent cues in the intended order.

| Verb | Role, place and target | Final text |
| --- | --- | --- |
| `speak`, `sing`, `emote` | Acting role at its mark, target `-` | Words or emote. An NPC delivers the direction. A PC chooses how to respond. Seconds pace an NPC line. |
| `travel` | Acting role, destination mark, directed exit key or `-` for travel to the mark | Omit |
| `get`, `give` | Acting role, current mark, prop key | For `give`, enter the required recipient's role key. |
| `play`, `stop` | Musician, current mark, instrument prop key | Optional style for `play`. Playing continues across cues until stopped. |
| `trigger` | NPC-only role, current mark, prop key | One word handled by a conditional item command hook. Staff publish and book these works. |
| `guard` | Usher, exit's origin mark, exit key | Omit. Use the audience side to guard the way onto a stage. |
| `stage`, `unstage` | Role `-`, source mark, audience mark | Omit. Add one cue per audience room. |
| `wait` | Role, place and target may all be `-` | Omit. Set the pause in whole seconds. |

## Bind the route and equipment

Define both places before adding an exit with `performance work edit "<work>" exit add <leg> <from> <to>`. After publication, bind the places with `performance bind place <mark> here` or a visible exit direction. From the origin, use `performance bind exit <leg> <direction>`. A return trip in the script needs its own leg if you want to require a particular exit.

Declare a prop on the work, then `performance bind prop <key> <item>` while you can see and target the actual item. Put handheld instruments in the musician's hands. Use a Get cue to borrow a prop from a floor or accessible container. A cast NPC can return borrowed equipment after the show and walk back to the room and layer where they were called. For a ceremonial gift use `performance work edit "<work>" prop cleanup <key> leave`. For an NPC who should resume normal duties where they finish, use `performance work edit "<work>" role cleanup <key> release`.

Players can copy published works and name public role rules that return Boolean and accept a character. Staff can inspect other drafts, select works and compatible role rules by ID, and bind places by room ID. Private eligibility rules require staff publication and staging authority. Conditional bookings always use a public Boolean rule accepting the hosting room. Stand in the appropriate venue when booking. A player staging guard or stage cues needs authority over the relevant premises.

## Cue a prop with its own command

For a bell that already responds to `toll`, a staff builder can add a cue to an unpublished work. Declare the operator as an NPC, the belfry as a place and the bell as a prop.

```text
hook conditional BellRope on
performance work edit "Evening Watch" cue add operator belfry trigger bell 5 toll
```

Bind the bell with exactly one matching conditional `CommandInput` hook. Every attached prog must return Boolean. Check eligibility and access in the prog just as for someone typing the command. Return true when the signal succeeds. The example pauses five real seconds after success.

The operator must be stationary and able to manipulate the prop on the same room layer or in their external inventory. The cue sends the word directly to that one hook. It cannot pass arguments, use a wildcard, invoke a room command or make a player act. A refusal cancels this occurrence immediately, so a partial action cannot repeat on successive ticks. Check the prop and `performance status` before the next call.

## Set up a stage for spectators

For a concert, define a source place such as `platform` and an audience place such as `stalls`. Add a Stage cue where the audience should start receiving public action, and an Unstage cue at the end. For example, with those two places already declared:

```text
performance work edit "Opening Night" cue add - platform stage stalls 0
performance work edit "Opening Night" cue add singer platform sing - 8 The song begins.
performance work edit "Opening Night" cue add - platform unstage stalls 0
```

These three commands assume an existing draft called Opening Night with a singer role. Add another Stage and Unstage pair for each additional audience room. To post an usher before the song, place their travel and guard cues before the Stage cue. The guard uses a directed exit from the audience toward the platform. Spectators receive labelled public output subject to their sight, hearing and language comprehension. Private cues stay with the performer.

High administrators can also open an independent link with `stage open <source> <audience> <label>`. Use `stage list here` at either end to find its handle and `stage close <handle>` to remove it. An independent link has its own lifetime even when a performance uses the same two rooms.

## Rehearse, schedule and troubleshoot

Use `performance preview` before booking. If a bind fails, check the work's symbolic key, then the actual target, exit direction and layer. During a hold, `performance status` names the cue, missing prop or blocked leg. Correct the condition in the world while the grace period is open. A PC-only part needs a player. `performance done` yields an expressive cue after it has been prompted.

Use `performance book once "<local date and time>"` for a future call. Append `every 1 week` for a weekly event. Use `performance book when <public room prog>` for a condition that can turn false and later become true again. Cancellation delivers the failure direction locally where possible. Check status for borrowed equipment requiring a manual return.

The Mass, concert with ushers and procession walkthroughs include complete binding examples and interruption rehearsals. [Worked productions](../Core/Staged_Performances_and_Rites.md#playing-the-prototype)

## Let an audience follow the timetable

Use `performancephase(productionNumber, room)` with a production and one of its bound rooms. A visitor might start walking while the result is `booked` for today and wait while it is `gathering` or `performing`. After a recurring service the result can jump straight to `otherday` because the next booking is already in place. A conditional booking returns `conditional` before its call. One-off runs can return `completed` or `cancelled`. An empty result means the binding or production is unavailable.

Have the local timetable decide which public occasions to visit. Leave the visitor free to come and go, without signing them into a role. `performancecommitted(character)` lets other activities yield to an existing cast assignment, registration or return journey.

## Add local instructions for players

Use a setting help topic to tell parishioners where registration takes place or concertgoers how to reach the gallery. With staff help-editing permission, enter `hedit new "Parish Services" Religion Attendance [tagline]`, replacing `[tagline]` with a short description. Enter the public text in the editor. Include the local meeting place, the exact command a player should type, and what they should expect to see next.

Use `hedit extra add "Parish Services" <staff rule>` to append instructions visible only to readers who pass a Boolean Character prog. Check `help "Parish Services"` as a player and as a staff builder. A setting package can also supply works and local help topics during installation. [Seeder guide](../Seeding/Staged_Performance_Seeder_Guide.md)

## Restricted NPC scenes

Staff can turn a published work into an explicitly armed scene. A player finds
local scenes at the first cue's room and layer, starts one, and answers bounded
questions privately. NPCs perform the ordinary native cues. Players cannot
read the restricted work, copy it, cast themselves into it, or start a staff
callback through ordinary booking commands.

For example, standing at the gate, create a work and bind a local guard:

```text
performance work new Gate conversation
performance work edit "Gate conversation" scene restrict
performance work edit "Gate conversation" place add gate
performance work edit "Gate conversation" role add guard npc true gate
performance work edit "Gate conversation" cue add guard gate speak - 0 Who goes there?
performance work edit "Gate conversation" scene ask gate 30 end What do you say?
performance work edit "Gate conversation" cue add guard gate speak - 0 Very well. I will hear you out.
performance work edit "Gate conversation" scene end
performance work edit "Gate conversation" scene option 2 peace 3 Ask for an audience
performance work edit "Gate conversation" scene option 2 leave end Leave the gate
performance work validate "Gate conversation"
performance work publish "Gate conversation"
performance plan new "Gate conversation run" "Gate conversation"
performance bind place gate here
performance cast guard <local NPC keyword>
performance preview
performance scene arm "Gate conversation run" repeat 300
```

Replace the NPC keyword with a suitable local NPC. Use `performance scene here`
as a player at the mark, then `performance scene start "Gate conversation run"`.
Each option includes a command such as `performance reply a24b80e1-2 peace`.
Use the actual code on screen. It identifies that run and question. The longer
`performance scene answer "<plan>" <run GUID> <cue> <key>` also works.
Use `performance scene status "<plan>"` to repeat an open prompt. The reply
window starts when the prompt appears. Only the initiating player can
answer, using the same focused body at the question's room and layer.
Guests cannot join. If the visitor is absent when a question starts, the
ordinary cue grace period bounds the wait for their return.
The runner checks the cast and props before accepting a reply or taking the
timeout branch. If a required performer or held prop is missing, the visitor
can try again until the question closes. If the problem persists at the
deadline, the scene cancels without firing its outcome. Destinations are one-based
cue numbers or `end` and must move forward. `scene end` stops fall-through
between branches. Remove a question before removing a cue it targets. To name a cue, use
`performance work edit "<work>" scene label <cue> <key>`. Once a label
exists, use it as a destination in `scene option` or change a timeout with
`scene timeout <ask cue> <label|cue|end>`. Labels resolve to cue numbers
when the command is entered. Use `scene label <cue> clear` to remove a label.

Use `performance work edit "<draft>"` before each of the following operations. You can change a question or one option without rebuilding its branches.

- `scene revise 2 gate 45 end Who sent you?` changes the prompt and timing while keeping the label and answers.
- `scene option 2 peace 3 Request a hearing` updates the existing `peace` option in its original position. A new key adds an option. The keys `timeout` and `complete` are reserved for the runner.
- `scene removeoption 2 leave` removes that response. Keep at least two options when publishing. Retarget affected options and timeouts before deleting a destination cue.

Use `performance scene arm "<plan>" once 0` for a single attempt. Repeat cooldowns are
real seconds from start. An attempt consumes the one-shot even if gathering or
a later cue fails. Disarm before changing bindings. Staff can use
`performance scene disarm "<plan>"` and rearm deliberately. An interrupted
run is cancelled on restart and its claims and links follow normal cleanup.
NPCs still obey native action checks. Missing cast or blocked actions wait
for the existing grace period and then cancel.

### Eligibility, outcomes and scheduled starts

The full arm syntax is `performance scene arm "<plan>" once|repeat
<seconds> [eligibility prog|none] [outcome prog|none]`. Quote prog names
containing spaces. The eligibility prog must return Boolean and take one
Character. Choose a Void outcome prog with one of these signatures.

| Parameters in order | Use |
| --- | --- |
| Number, Text | The production ID and final answer key. |
| Number, Text, Text | Also receive the run ID. Store this value when an occurrence should grant a reward only once. |
| Number, Text, Text, Character | Also receive the initiating visitor. Interactive scenes only. The callback requires that body to be available at completion. |

The key is `timeout` if the final question timed out, or `complete` if
there was no question. Use distinct keys for different outcomes. A staff-authored outcome can update registers
or post to a board using existing FutureProg functions. It runs only after
successful completion. A failed or interrupted invocation is marked pending
and blocks further starts. Select the production and use `performance preview` to find the run ID, result key, participant and outcome prog. Check that occurrence against the applied effects before using
`performance scene acknowledge "<plan>"`. Effects already applied are not
rolled back or automatically retried.

For a trusted private FutureProg, obtain the capability with
`performance scene token "<plan>"` after arming. Call
`startnpcscene(planId, character, "token")` to start for a local eligible
player. The token is a secret, so keep it in a private staff-controlled prog
and rotate it by disarming and rearming if exposed. The function returns
Boolean. It uses the same mark, eligibility, cooldown and run checks as the
player command.

For a scheduled ambient scene use `ambient-once 0` or
`ambient-repeat <seconds>` when arming. Ambient works cannot contain
questions or a player eligibility prog. A trusted scheduled prog calls
`startnpcscene(planId, "token")`. The scene does not need a player and
cannot be started through the player command. Schedule the private prog using
the game's existing FutureProg scheduling tools. An unavailable cast, busy
venue, expired authority or cooldown prevents a start.

Inside a Story Area effect, prefer `queuenpcscene(planId, "token")` for
ambient productions. It accepts up to eight distinct plans per effect and
returns false outside the effect, for duplicates, or if a plan is unavailable.
A true return records a request. The story clock checks the scene again and
attempts the start after the prog succeeds, before confirming the step. A
failed effect discards its requests. If an accepted scene cannot start,
staff receive a warning and the story continues. Always provide an independent
notice for players who miss the scene.
