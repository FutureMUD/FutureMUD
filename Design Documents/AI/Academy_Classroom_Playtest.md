# Reed Academy classroom playtest

Eliza teaches Academy Civil Law. Nell Vale, a ferry ledger clerk, wants to help her aunt challenge a disputed entry. Ivo Reed wants to earn his instructor's respect, yet worries about putting his name to a claim he cannot defend. These are three separate embodied AI definitions. Their goals give them reasons to disagree even when all three have heard the same evidence.

## Try the saved classroom

Connect to `127.0.0.1:4409` and use `goto 1403` as an administrator. The disposable world has its own academy and its own AI policy. An implementor can start model calls with `ai agent policy active on` and pause them with `ai agent policy active off`. Periodic wakes let the class act between player remarks.

Try bringing a new problem with a practical consequence. For example, tell the class a ferryman will lose a day's wages if the date is wrong, then ask who would amend the ledger today. Let the pupils speak for themselves. Use `ai agent plan nell` and `ai agent plan ivo` before and after the exchange to see whether either changed their next step.

## What we tried in prompt replays

The replay used the same model (`gpt-6-luna`, reasoning effort `none`) and opening situations for each prompt revision. Each character made its own speak-or-wait choice. One visitor disputed the written account of a locked hall. Another asked to sit quietly without explaining why. A further paired run supplied a narrower fact about the west door and an uncertain date. These calls tested dialogue choices independently of MUD perception, ownership of knowledge and native teaching checks.

| Revision | What changed | What happened |
| --- | --- | --- |
| 1 | Role, voice and motive, with a direction to respond in character | All three characters solicited witness information. Eliza asked for the name and exact wording again. A source code appeared in speech. |
| 2 | Attend to the last specific detail. Respect a request for quiet. | Eliza acknowledged the upset visitor and the students gave them space. During the dispute, the students still repeated the evidence principle. Ivo confused Nell's aunt with the visitor's grandmother. |
| 3 | Require a new contribution or direct invitation before joining. | Both students yielded in the dispute. Eliza also failed to acknowledge the visitor's first appeal. |
| 4 | Give the person addressed room for a brief acknowledgment. Let a pupil volunteer a practical implication, objection or concession, then yield. | In the west-door variant, Nell wanted to compare the original entry with evidence of its date. She then stayed quiet. Ivo yielded too. This run demonstrated restraint but gave little evidence of Ivo's independent initiative. |

The replays used 60 provider calls and 63,677 reported tokens. A single sampled conversation per condition can expose a failure mode. It cannot establish how often it will occur.

## In the MUD

The classroom runs in Reed Academy Lecture Room (#1403) on a disposable copy of the academy. Eliza uses AI #24, Nell uses AI #27 with template #80, and Ivo uses AI #28 with template #81. The two students started without Academy Civil Law (#14). Only Eliza had the subject and the grant to offer it. A visitor observing the room spoke as themselves. The students' and teacher's lines and tool choices came from the provider.

**First scene.** Before a visitor spoke, Ivo saved a plan to learn a civil-law principle and acknowledge correction. The visitor then described conflicting recollections of whether a crossing happened on Friday or Saturday. Ivo wanted the original entry and dated supporting records. Nell cautioned him to keep the ledger date separate from recollection. Ivo admitted he couldn't yet name the Academy standard. The exchange went astray when both pupils started asking what subject they were studying. Eliza returned to her familiar chronicle invitation and no lesson was offered. The actors could answer individuals, but a quiet bystander had little context about what a *different* classmate had just said.

**Second scene.** We gave Nell a decision about amending an entry and Ivo one about signing a statement. We removed instructions that would have kept them permanently ignorant after learning. When the visitor clarified that Friday and Saturday were two *other* people's reports, Eliza distinguished what the visitor heard from firsthand recollection. Nell raised the possibility of a copied or altered entry. Ivo asked whether the question was about an alteration or about trusting the date. In a follow-up, the observer asked Nell to ask Eliza for a lesson on the conflict. Eliza chose to offer Academy Civil Law. Nell's first attempt used a stale target, the engine refused it, and she retried through reasoning. She accepted a current native proposal and learned the subject through the teaching rules. Her knowledge record identified Eliza as her teacher. Ivo had heard the same discussion and still had no record for the subject.

**After restart.** The three bodies retained their individual plans. Ivo was given a draft that described secondhand information as something he had seen himself. He refused to sign that version and asked for the principle that would govern it. Nell was more interested in who made the entry and when. The signature was an authored dilemma; the tool and the words were Ivo's choice. On autonomous wakes Eliza sometimes revised the same plan or consulted the curriculum again before acting. We changed the reasoning guidance to distinguish *taking a due step* from *writing a new plan*.

A later scheduled wake exposed a separate error: the teacher could offer Nell the formal course again even though Nell already knew it. Nell accepted again and received no second knowledge record. The formal NPC-to-NPC lesson tool now omits subjects that pupil already knows and rechecks mastery at execution. The characters can still revisit the subject in dialogue.

On the corrected build Ivo said he wanted a sourced principle and Nell also asked for instruction. Eliza tried the lesson for Nell, received `That lesson is unavailable.`, and switched to discussing what evidence would support the entry. The engine preserved Nell's single knowledge record. Ivo still wanted instruction and received no formal lesson in this exchange. Choosing which pupil gets the floor remains a weakness when two people ask at once.

**An off-topic request.** A visitor asked for a quiet minute without having to explain why. We added guidance to Eliza's reasoning prompt so that her next scheduled wake could honour that agreement, too. In the final exchange she told the visitor, “Of course. Take the quiet minute; you needn’t explain.” On her next wake she asked the room about evidence. Nell offered a dated copy, a tally and independent testimony. Eliza addressed her follow-up directly to Nell. The visitor could sit out, although the class remained audible and Eliza soon asked another similar question. In a busy class, disengaging from one person and letting a topic rest are distinct behaviours.

Across the live classroom runs the disposable world recorded 305 submitted calls, with 477,204 input tokens and 25,280 output tokens reported. Five calls had no recorded token count. Including the separate dialogue replays, the known total was 566,161 tokens.

## Tuning a character

The disposable classroom's [builder prompt commands](Academy_Classroom_Prompts.txt) contain the actual saved roles, voices, attention cues, agendas and per-level overrides. They apply to the three existing definitions by name. Use `ai set prompt show <section>` to read an inherited section. Editing a shared definition invalidates its in-flight turns.

Write the role around a choice the character might make today. For Nell, whether she would change an entry in her own ledger is more useful than describing her as “practical.” For Ivo, whether he would sign a statement after hearing one witness gives ambition and intellectual honesty a chance to pull in different directions. Give Eliza an interest beyond answering questions, and let her decide when a student needs the floor more than a correction.

Use `ai set prompt routine` for quick social reactions and `ai set prompt embodied` plus `ai set prompt reasoning` for decisions that can change a longer plan. A private motive can determine which detail matters without the character announcing that motive. In a group, inspect the recent room remarks before asking another person to repeat information. Preserve who said what and which facts the speaker actually witnessed.

Inspect the physical NPC with `ai agent messages <npc>`, `ai agent mood <npc>` and `ai agent plan <npc>`. Compare a character's words with their stored next step and the actions they have actually taken. Verify native knowledge separately from anything said in conversation.
