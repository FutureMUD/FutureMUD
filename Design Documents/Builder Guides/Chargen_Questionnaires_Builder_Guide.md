---
slug: chargen-questionnaires
category: Characters and bodies
summary: Build branching questions for different stages of character creation. Give answers lasting consequences, configure journal entries and check what a character chose.
---

# Character creation questionnaires

Use a questionnaire to ask what happened to an applicant or how they chose to respond. The same decision can establish a story for later play, open another question, change an ordinary chargen choice and leave a journal entry. A game with no enabled questionnaires uses its existing screens unchanged.

Senior administrators build them with `questionnaire` and `cquestion` (also `chargenquestion`). Administrators can read approved answers with `chargenanswers`. Both authoring commands have independent editing selections. Use `list`, `show`, `edit` and `close` on each. Quote names containing spaces. Use IDs in progs if builders might rename things.

## Build a first questionnaire

This example asks about the condemnation of Mirandola. All the names and prose are game content. The engine supplies no setting-specific questions.

```text
chargen overview
questionnaire new "The Condemnation" after SelectCulture
questionnaire set introduction Think back to the night the bells fell silent.
questionnaire set completion You can now decide what you have made of that night.
questionnaire set journaltitle The last evening
questionnaire set consolidate yes
cquestion new Reaction
cquestion set priority 100
cquestion set question When Mirandola was condemned to hell, what was your immediate reaction?
cquestion set answer add Prayer
cquestion set answer Prayer tagline I prayed for forgiveness.
cquestion set answer Prayer description I knelt in the street and begged God to spare me.
cquestion set answer Prayer followup By the time you rose, the square was empty.
cquestion set answer add Family
cquestion set answer Family tagline I ran home.
cquestion set answer Family description I went to make sure the people I loved were safe.
cquestion set answer Family followup You reached your door just before it was barred.
cquestion set answer add Profit
cquestion set answer Profit tagline I saw an opportunity.
cquestion set answer Profit description I took advantage of the confusion to enrich myself.
cquestion set journal yes
cquestion set enabled yes
questionnaire preview "The Condemnation"
questionnaire validate
questionnaire set enabled yes
chargen overview
```

Both a new questionnaire and its questions start disabled. A new questionnaire without an explicit placement defaults to before `SelectNotes`. Set the prompt, taglines and descriptions before enabling a question. Omit the text on a prompt, description, follow-up, introduction or completion command to use the editor. Use `none` to clear optional prose.

Question names are unique throughout the game. Answer names are unique within a question. A question belongs to one questionnaire. Use `cquestion set questionnaire <name or ID>` to move the edited question, or `cquestion clone <which> <new name> [destination]` to create a separate draft with its own IDs. `questionnaire clone <which> <new name>` copies settings only. Retire a definition with `questionnaire retire <which>` or `cquestion retire <which>`. Disable a live question before adding unfinished choices. `cquestion set answer <which> remove` retires the option. Retired names remain reserved so that old references cannot accidentally point at a new choice.

## Place a second decision between different screens

A questionnaire can go on either side of an ordinary screen. Put one before Skills to give a free skill. Put another after Skills to ask how the applicant used it.

```text
questionnaire edit "The Condemnation"
questionnaire set consumer SelectSkills
questionnaire new "At the Gate" after SelectSkills
questionnaire set dependency "The Condemnation"
cquestion new Shelter
cquestion set type text
cquestion set limits 10 500
cquestion set question Where did you take your family for shelter?
cquestion set journal yes
```

Create a Boolean FutureProg named `ShelterForFamily` with one **Chargen** parameter named `ch`. Its body can be as short as

```text
return haschargenanswer(@ch, "Reaction", "Family")
```

Then complete the second questionnaire.

```text
cquestion set prog ShelterForFamily
cquestion set enabled yes
questionnaire set enabled yes
questionnaire validate
chargen overview
```

An applicant who selected Family will enter the editor. An applicant who chose Prayer or Profit will pass through At the Gate without a prompt. Use `cquestion set answer <answer> prog <prog>` to filter individual answers. Supply `none` to remove a filter. Every eligible question is considered. There is no random draw to refresh.

- `questionnaire set place before|after <stage>` moves the selected questionnaire. An after placement requires its anchor to be complete. A before placement can use earlier stages as explicit prerequisites.
- `questionnaire set order <integer>` puts lower numbers first at the same position. The previous screen's after list precedes the next screen's before list. Ties go to the lower questionnaire ID.
- `questionnaire set dependency <ordinary stage or questionnaire>` toggles a prerequisite. Use `questionnaire set consumer <stage>` to identify an ordinary screen that must wait for these answers. Declare what custom progs depend on. The engine cannot deduce every indirect read. Every earlier questionnaire must also be complete.
- `chargen reorder` moves the ordinary stage and its attached questionnaires together. Conflicts in the active route block the edit. Move the prerequisite or change its dependent first.
- Within a questionnaire, higher `cquestion set priority <integer>` values come first. Ties go to the lower question ID. Lower `cquestion set answer <answer> order <integer>` values appear first, with answer ID breaking ties.

## Configure the response

| `cquestion set type` | Player action | Constraints |
| --- | --- | --- |
| `single` | Choose one answer and confirm it | The default. A sole eligible answer still needs a choice. |
| `multiple` | Toggle selections, then type `done` | Use `cquestion set limits 1 3` for one to three selections. Stored in display order. |
| `ranked` | Select in preference order and finish with `done` | Use `cquestion set limits 2 3`. Ranks start at one. Select again to remove a pick. |
| `text` | Type `write`, finish the editor with `@`, then confirm | Set the minimum and maximum trimmed character count with `limits`. |
| `numeric` | Enter a bounded number and confirm | `cquestion set limits -5 5 0.25 2` sets minimum, maximum, step and decimal precision. Steps start at the minimum. |

For numeric consequences, add answer options with descriptions and `cquestion set answer <name> range <lower> <upper>`. These ranges include both ends and must not overlap. A number may fall outside all bands and still be a valid response. The matched band supplies its own outcomes. Put unconditional outcomes on the question itself.

Filters see the confirmed answers before this question, including earlier answers in the same questionnaire. All options in one response see the same starting state. A false question filter, a choice question with no eligible answers or an impossible minimum skips that question. Staff receive a diagnostic for a failed filter or an impossible positive minimum with some eligible answers. Write filters as observations. They can run during review, preview and validation as well as during play. A filter that mutates the world cannot be safely undone.

Players can use `info <answer>`, enter a number or answer name and confirm with `yes`. They acknowledge a follow-up before moving on. The completion screen accepts `edit <number>` when review is enabled. `cancel` preserves the confirmed response. `menu` and `questions <name or ID>` return to an individual questionnaire. A saved application resumes confirmed progress. Unconfirmed edits must be entered again.

Set `questionnaire set summary yes|no` and `questionnaire set review yes|no` to control summaries and edits. When the screen offers editing, it shows the numbered responses needed to choose an edit. Ordinary application review still contains submitted answers. A linked Discord account can inspect the current question and eligible choices. Written responses, hidden consequences and unacknowledged outcomes stay in game.

## Add results

The following commands apply to the currently edited question. Insert `answer <name>` before `benefit`, `journal`, `followup` or `creationprog` to make that result conditional on a selected answer. Question results run first. For multiple selections, ordered results follow the stored answer order. This matters for registers.

| Command ending after `cquestion set` | Meaning |
| --- | --- |
| `answer Family benefit skill <skill ID> 15` | Add a free skill with a minimum starting value of 15. Normal picks remain available. |
| `answer Prayer benefit adjustskill <skill ID> -2` | Apply a signed change only if the character has this skill. |
| `answer Profit benefit attribute <attribute ID> -1` | Adjust the final value without changing the ordinary allocation. |
| `benefit merit <ID>` | Grant a character merit or flaw outside the normal pick and balance limits. A granted flaw gives no resource refund. |
| `benefit knowledge <ID>` | Grant knowledge at no cost. |
| `benefit role <ID>` | Waive the base price. Normal eligibility, role type, population, approval and location constraints still apply. Starting-location roles belong on the location screen. Removing an answer that filled a required role can reopen that choice. Valid selections in other categories remain. |
| `benefit register piety add -3` | Change a declared numeric Character register. Other operations are `set`, `subtract`, `minimum` (floor) and `maximum` (ceiling). |
| `benefit register temporary witnessed set true` | Set a declared Boolean register during chargen only. Text and Boolean registers support `set`. |
| `benefit currency <currency ID> 12` | Combine a positive allowance with starting role currency. The amount must be payable exactly with coins enabled for change. Check those denominations before enabling the question. |
| `benefit item <prototype ID> 1` | Give items from a current prototype on first entry. Use a whole quantity between 1 and 1,000. |
| `benefit outfit <template ID>` | Materialise the outfit template at entry. Check all template warnings first. |
| `journal yes` | Write the recorded question, answer and follow-up to the character's journal at approval. |
| `followup <text>` | Wait for the player to acknowledge this text. |
| `creationprog <prog>` | Call a compiled Void prog with a single Character parameter after approval. |

Inspect the numbered benefits with `cquestion show`. Change the first benefit on a ranked answer with `cquestion set answer Family benefit rank 1 2` to require **second** place. Rank zero removes the restriction. `cquestion set answer Family benefit remove 1` removes that benefit. A skill grant establishes a floor, signed adjustments add together and the result is clamped to the legal range. A duplicate grant does not buy the same skill twice. A previously paid choice retains its ownership if a later answer changes. If a later answer covers a paid selection, the menu offers a review of the released skill pick. A later award cannot qualify the applicant retroactively for an earlier skill group. A new language can require an accent choice.

Benefits are hidden from the player by default. Set `questionnaire set showbenefits yes` for the whole questionnaire or `cquestion set answer Family benefit visible 1 yes` for one entry. Use `no` or `default` to hide it or restore inheritance. A change in available options or a character's abilities can still reveal an effect. Staff can see the benefit list.

Use `questionnaire set consolidate yes` to group journalled responses from that questionnaire. `questionnaire set journaltitle <title>` overrides its name as the subject. The journal subject must fit the database's three-byte character set. If the questionnaire name contains a four-byte character, choose a different journal title. Entry bodies and written answers support four-byte text. Journal settings have no effect on permanent staff history.

## Read answers and diagnose mistakes

The following FutureProg calls accept either a Chargen or a Character as the first parameter. The other parameters are text. Use a name or a decimal ID in quotes. Character lookups use the names and IDs recorded at approval, even if a builder has since changed the wording. Use stable IDs when a prog must span renames.

| Expression | Result |
| --- | --- |
| `hasansweredchargenquestion(@ch, "Reaction")` | Boolean presence check |
| `haschargenanswer(@ch, "Reaction", "Family")` | Boolean membership, including a matched numeric band |
| `chargenanswer(@ch, "Reaction")` | First selected answer name, or empty text |
| `chargenanswers(@ch, "Reaction")` | Collection of answer names in stored order |
| `chargenanswerrank(@ch, "Priorities", "Family")` | One-based rank, or zero if unranked |
| `chargennumericanswer(@ch, "Distance")` | Number, or zero if missing. Check presence before interpreting zero. |
| `chargentextanswer(@ch, "Shelter")` | Written answer, or empty text |
| `getregister(@ch, "piety")` | Declared Character register type. In chargen this is a read-only calculation over the declared default and applicable operations. |

Only persistent register operations transfer to the character. The engine applies them before calling the creation progs. A creation prog can therefore use the same answer lookups on its Character parameter. There is no on-selection effect prog.

Use `questionnaire preview <name> <application ID>` or `cquestion preview <name> <application ID>` to evaluate filters against a representative application. Omit the ID to inspect all the prose. Previewing a disabled questionnaire uses its planned position. A preview issues no rewards. Test both a matching and a non-matching application after changing a filter or priority.

Run `questionnaire validate` and inspect `chargen overview`. The validator checks signatures, bounds and benefit targets. It can warn about literal lookups of missing or later answers and possible register overwrites. Computed names and nested calls still need a play test. Use `cquestion dependencies` for the same check.

A draft is checked again as the applicant advances, reconnects and submits. Changed questions may need fresh answers. If a result changes after the applicant reads the final submission prompt, they must review the application again. A submitted application keeps its recorded payload. If a creation prog changes before approval, return the application for review instead of executing different code silently. Existing approved histories survive retirement.

After approval, use `chargenanswers <character ID or name> [question ID or name]` even when the player is offline. Duplicate names require an ID. `complete` records a finished delivery. Treat `started` or `check` as an uncertain attempt. Verify actual effects before correcting them manually. If approval is interrupted before an action starts, login can complete the unstarted work. The engine does not automatically retry a prog marked as started. A changed creation prog or a failed action blocks the remaining creation progs until staff investigate. Currency can be claimed later with `claimallowance` if the player could not carry it at entry.

See [the character creation workflow](Character_Creation_Builder_Workflows.md) and [runtime and storage details](../Characters/Character_Creation_Runtime.md#named-questionnaires).
