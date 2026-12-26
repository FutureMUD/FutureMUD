---
slug: story-opinions
category: Builder tools
summary: Schedule an investigation, invite individual responses and reveal a common outcome, even if nobody answers.
---

# Building a timed opinion consultation

An opinion consultation gathers personal responses. The same ending occurs for every answer, a tie, silence or an empty audience. No winner or aggregate is published. Personal responses remain in the character journal and are available to authorised staff.

## Prepare a consultation

Create a dedicated [Scripted Event template](Scripted_Login_Events_Builder_Guide.md) with exactly one multiple-choice question and at least two answers. Remove answer filters and on-choice progs, attendance and chargen assignment. An optional character filter selects the eligible PCs. Include an explicit uncertainty answer when appropriate. The system adds “Keep my counsel.” automatically. It records “I kept my counsel.” in the journal. Leaving the event with `back` keeps the question open for a later reply.

Create a Story Area and queue the template. The two durations are real minutes. For example, given area 1, template 42 and effect prog 103, enter

```text
storyarea queueopinion 1 42 8640 1440 none 103 at 1440 2880 4320 5760 7200
storyarea preview 1 1
storyarea resume 1
```

Use the actual arc ID printed by the queue command for preview. The investigation starts when the area dispatches the arc. The reply window opens six days later and lasts one day. The start effect runs immediately. The five timed effects run at the listed offsets. The finish effect runs when the reply window closes. With zero investigation minutes the consultation opens directly, without a start effect. Use `none` for an optional gate or effect. An investigation requires an effect.

The gate takes no arguments and returns Boolean. The effect returns Void and takes Number arc ID, Text winner, Text step, Text outcome, DateTime deadline. For a consultation the winner argument is always `opinion`. The step is `start`, `step1` through `step32`, or `finish`. The outcome is empty until finish, when it is `opinion`. The deadline is the fixed UTC closing instant. Use the effect to publish observations and a common ending. Consultations never call a resolver. For a public announcement or a scene triggered by an effect, see the [worked example](../Core/Story_Scenes_and_Discord.md#put-the-story-clock-in-charge).

## Operation and recovery

The active PC roll is prepared when the reply window opens, including offline PCs. NPCs, guests, retired and archived characters are excluded. Each included PC gets one personal copy. Players can defer and return through `events`. The first accepted response is final. The server rejects responses at or after the deadline.

Restarting preserves the investigation start, reply window and completed steps. If the server misses the entire reply window it closes the consultation without issuing late copies. If it resumes during the investigation it processes pending steps in order, at most one per clock tick. After the reply window opens, unreleased investigation steps are skipped. At most 32 timed steps may be specified.

Use `storyarea show 1` and `storyarea preview 1 <arc>` to inspect progress. An interrupted effect pauses the area. Check the world and complete any missing work before `storyarea acknowledge 1 <arc> <reason>`. Acknowledgement advances the checkpoint without replaying the effect. Then use `storyarea resume 1`. Pausing dispatch does not stop UTC deadlines.
