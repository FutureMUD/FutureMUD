---
slug: merits-flaws-and-knowledges
category: Characters and bodies
summary: Build merits, flaws and teachable knowledges, choose how characters acquire them, and find the merit type that implements your rule. Recreate stock quirks, a LabMUD combo and a potters’ guild apprenticeship.
---

# Merits, flaws and knowledges

A guild potter can know a glaze recipe, be skilled enough to fire it well, and work particularly well outdoors. Build those as three separate decisions. A **knowledge** records that the potter learned the recipe. A **skill** measures Pottery, which the craft can check to determine quality. A **merit** can change the potter's effective abilities while a condition holds. Teaching the recipe opens the craft to a novice. The novice can still spoil the firing.

| When designing a character feature | Choose | What to expect in play |
| --- | --- | --- |
| “Have they learned this particular thing?” | Knowledge | An acquired fact, script, professional technique or secret. A craft, script, procedure or prog must actually use the knowledge for it to unlock anything. |
| “How well can they do it?” | Skill and check | A value, practice and a chance of different outcomes. Set these on the skill and the activity. [Skills, checks and progression](Skills_Checks_and_Progression_Builder_Guide.md) |
| “What rule works differently for this person or body?” | Merit or flaw | Pick an implemented behaviour, then configure its targets and magnitude. There can be many named merits of the same type. |
| “Does this person have a story distinction our own progs can recognise?” | `Simple Character` | Give it a name and description and have the interested system read the distinction. For a teachable secret, a knowledge already supplies lessons and a learner's record. |

**Merit**, **flaw** and **quirk** describe how a game presents choices. A quirk selection screen can offer both merits and flaws. The underlying behaviour is a separate choice. For example, the same `All Check Bonus` type can supply both a reliable character's bonus and a distracted character's penalty. Mark the second definition as a flaw *and* enter a negative bonus. Changing the label alone leaves the arithmetic alone.

Three questions govern most design decisions:

1. **Who owns it?** A character-scoped merit follows the person across body changes. A body-scoped merit belongs with a particular body. A race can also supply a body-scoped merit to bodies of that race and its descendants. Knowledge belongs to the character.
2. **How do they acquire it?** A choice at character creation, an NPC template, an inherited racial grant and a later story award have different audiences and lifetimes. Use a lesson or an explicit award when people should be able to join a profession during play.
3. **When does it operate?** The chargen availability prog answers whether an applicant can pick the merit. The applicability prog answers whether an owned merit takes effect in the current circumstances. A forester can still *have* Wilderness Instincts inside town while its wilderness bonus is inactive.

Use the [merit type catalogue](#merit-type-catalogue) to choose a behaviour. The worked builds cover [stock merits and flaws](#build-merits-and-flaws-from-the-stock-catalogue), [a combo from LabMUD](#build-a-combo-from-labmud) and [the guild's glaze knowledge](#teach-a-guild-glaze-recipe).

## Author a merit definition

With builder access, use `merit types` for the installed types and `merit typehelp All Check Bonus` for a type's settings. `merit list` lists named definitions already present. `merit show <id or name>` inspects one. Use `merit edit new "<type>" "<unique name>"` to start a definition, `merit edit "<name>"` to resume, or `merit clone "<existing name>" "<new name>"` to make a local variant. `merit show` displays the current edit and `merit close` leaves it. These edits update the definition used by existing holders. For a new version that only future pupils should receive, create a distinct definition and change the grant.

| Setting after `merit set` | Decision |
| --- | --- |
| `name <name>`, `type` | Name the individual record. `type` toggles its merit/flaw classification. To change the coded behaviour, create a record of the desired implementation type. |
| `scope body` or `scope character` | Choose the owner before issuing it. A direct racial grant requires body scope. |
| `blurb <text>`, `description <emote>` | The blurb explains the choice to an applicant. The description is what people see when inspecting merits. Use an emote such as `$0 have\|has a steady presence.` so it reads correctly for the viewer. With no text, `blurb` opens the editor. |
| `chargenprog <prog>` | Boolean taking the chargen application. A newly built character merit starts unavailable for manual selection. Set the intended policy explicitly. |
| `applies <prog>` | Usually a Boolean taking the character. Some check types also accept a target. Use the type's help and the command's signature prompt. A terrain condition belongs here if the benefit should come and go as the holder moves. |
| `cost <resource> <amount>`, `cost <resource> spend` | Set the amount, then inspect the entry. The `spend` toggle changes whether the account spends it or merely needs to possess it. Zero removes the entry. The selection screen also has its own pick limits and balance rules. |
| `parent <combo>`, `parent none` | From a child definition, attach it to a named combo or detach it. Keep a child dedicated to one package. See the [LabMUD example](#build-a-combo-from-labmud) before deciding how to award a bundle. |

## How a character gets a merit or flaw

| Route | How to build it | Who receives the result |
| --- | --- | --- |
| A player chooses at chargen | Set the definition's `chargenprog`, blurb, cost or requirement. Configure the `SelectMerits` stage. `MeritPicker` can balance merit and flaw counts and limit total picks. `QuirkPicker` offers a combined selection. | An eligible applicant who selects the entry. Hiding a merit from this picker still allows an intentional role, template or staff award. |
| The game assigns chargen quirks | Use a `QuirkSkipper` with a `quirks` prog returning a collection of merits. Without a prog the screen supplies an empty selection. | Applications using that flow. Put the eligibility policy in the selecting prog. The skipper bypasses manual pick limits, availability and cost. |
| A starting role guarantees a feature | Edit the role and `role set merit <merit>`. This toggles membership, so inspect the role before repeating it. | New characters created with that role. This suits an occupational background where everyone should receive the same feature. [Character creation](Character_Creation_Builder_Workflows.md) |
| A named NPC or a population | On a simple template use `npc set merit <merit>`. On a variable template the same command toggles a member of the eligible pool. Set `nummerits`, `numflaws` and/or `numquirks` with `npc set`. A quirk draw may use either classification. | Newly generated NPCs after template approval. Give the master potter a fixed merit. Give the town's general population a curated pool with enough distinct entries of each kind. `npc set merit all` can include rare gifts, flaws and combo children. [NPCs and AI](NPC_Builder_Guide.md) |
| A staff member awards one during play | `givemerit <visible-character> <merit>` and `removemerit <visible-character> <merit>`. The command uses the definition's scope to select the person or their present body. | That individual. Use this for a story consequence or a correction. Changing the template affects future instances. |
| A prog grants a story reward | `givemerit(@ch, tomerit("Guild Fellow"))` or `removemerit(@ch, tomerit("Guild Fellow"))` for a **character-scoped** merit. Look up the merit first when its existence is uncertain. A missing lookup is an error if passed into the function. | The character passed by the quest, project or other caller. The Boolean result tells the caller whether the assignment changed. Repeating a grant is not another rank. These functions operate on the character's explicit merits. Use a racial grant or the body-aware staff command for a body feature. |
| A race supplies a physical feature | Set the definition to `scope body`, edit the race and use `race set merit <merit>`. Inspect `race show` for direct and inherited grants. | Bodies of that race, including existing bodies, and descendants that inherit it. The race link supplies the effective merit dynamically. Remove the grant at its source. A separately granted copy or an inherited parent-race grant can still supply the same feature. [Playable peoples](Character_Creation_Builder_Workflows.md) · [Multiple bodies](Multiple_Body_Forms_and_Instances_Builder_Guide.md) |

The player's `merits` command is a good first look at the result. For a prog, `@ch.merits` answers whether a definition is held, including effective body merits. `@ch.applicablemerits` narrows the list to those that apply in the current context. Use the first when checking an award, and the second when the rule should respect conditions such as being outdoors. A check that supplies a specific target can also have a target-dependent outcome.

For a starter fatigue advantage, for example, set `merit set scope body` and grant it through the race if every body of that people should have it. A guild fellow's standing should usually stay with the person when they change form. A `Simple Character` merit granted by the guild's admission prog can represent that distinction when a clan rank or an appointment is unnecessary.

## Build a knowledge and its learning paths

A knowledge is a named record with a brief description, a longer account of what the holder knows, and free-text type and subtype labels. Acquisition gives the character that record. Lesson **progress** and **ownership** are different states. Until the student earns the knowledge, a gate checking ownership stays closed. The teacher can subsequently teach the same knowledge to another character if teaching is enabled.

Begin with `show knowledges` or `knowledge list` to browse. For example, `knowledge list name "Kiln Glazing" teacher` searches the name and requires the teaching route. Add `chargen` to require that acquisition route too. Use `knowledge edit new "<name>"` to create, `knowledge edit "<name>"` to resume, `knowledge show` to inspect and `knowledge close` to finish. As a player, use `knowledges` for your own list and `knowledge "<name>"` for an entry you hold.

| Setting after `knowledge set` | What it controls |
| --- | --- |
| `name`, `desc`, `ldesc`, `type`, `subtype` followed by text | Identity, player-facing explanation and catalogue grouping. Choosing the type “Pottery” does not itself link the knowledge to that skill. |
| `learnable LearnableFromTeacher` | Toggles the teaching route. A teacher must already know the subject. Their `teach <student> "*<knowledge name>"` offers a lesson. The student uses `accept teach`. The asterisk inside the quotes disambiguates a knowledge from a skill. |
| `sessions <positive whole number>`, `teachdifficulty <difficulty>`, `learndifficulty <difficulty>` | Set a progress target and the difficulties for the teacher and student. The outcomes of `KnowledgeTeachCheck` and `KnowledgeLearnCheck` determine lesson credit. Three units can take a different number of meetings. Learning fatigue can raise the difficulty or block progress. `learn` reports credit and fatigue, including after logging back in. Administrators can use `learn <visible character>`. |
| `learnprog <prog>` | Boolean accepting the prospective student as a character. Set this for a lesson prerequisite. With no prog the lesson has no additional prog restriction. |
| `learnable LearnableAtChargen`, `chargenprog <prog>`, `resource <resource> <amount>` | Enable an elective, set a Boolean taking a toon and the current trait, and optionally set an account-resource cost. Zero removes the cost. The skill-based picker needs a selected skill matching that policy and a pick allowance. A sole eligible free choice can be added automatically. The screen's `free` collection prog can grant guaranteed schooling. |
| `learnable LearnableAtSkillUp` | This flag is exposed by the editor. Ordinary skill improvement currently has no matching automatic knowledge-award path. For a curriculum, use lessons, the chargen picker or an explicit award in the activity that earns the knowledge. |

For a fixed teacher, use `npc set knowledge <knowledge>` on the simple NPC template. For a variable template set `npc set knowledge "<knowledge>" 100%` if every graduate needs it, or use a lower chance for an optional speciality. This supplies the NPC's knowledge. An authored interaction can have the NPC issue `teach`, or staff can use `force <npc> teach <student> "*<knowledge name>"` to exercise the same offer in a test. The student still accepts the lesson.

Staff can use `giveknowledge <character> <knowledge>` or `removeknowledge <character> <knowledge>`. A prog uses `giveknowledge(@ch, toknowledge("Kiln Glazing"))` or `removeknowledge(@ch, toknowledge("Kiln Glazing"))`. Both functions expect a valid knowledge and return whether the operation changed anything. These routes award or withdraw the knowledge directly, without a lesson roll. A linked script or a surgical procedure can use a knowledge directly. For a custom craft, read the character's knowledges in the craft's own access prog. [Languages and literacy](Languages_Accents_Signing_and_Literacy_Builder_Guide.md) · [Building the health system](Health_System_Builder_Guide.md)

## Merit type catalogue

Each row gives the exact type name accepted by `merit edit new`, a reason to choose it, and the settings that make it useful. Quote multiword types when another argument follows. Settings in the right column follow `merit set`. This is the catalogue of builder-creatable types. All of them describe characters or their bodies. Items such as glasses can participate through their own components.

### Checks, traits and learning

| Type | When to choose it and how to configure it |
| --- | --- |
| `All Check Bonus` | A broad tendency such as steadiness. Set `bonus` to a signed number added to rolls that use check bonuses. Affects more activities than changing one skill. |
| `Market Memory` | Changes how quickly [market surveys and reports](Market_Knowledge_Builder_Guide.md#age-and-difficulty) age for the reader. Set `multiplier 0.5` for half speed or `multiplier 2` for double speed. Use one applicable modifier per character. |
| `Specific Check Bonus` | Change one activity, such as hiding. Set `check <CheckType>` and `bonus <number>`. Find the engine's check names with `show checks`. |
| `Multi Check Bonus` | One adjustment shared by a hand-picked list of activities. Toggle each `check` and set the common `bonus`. Two checks using the same skill can thereby receive different treatment. |
| `Check Category Bonus` | Affect an engine-defined family. Set `bonus` and toggle the desired `healing`, `friendly`, `hostile`, `active`, `language` or `perception` categories. “Hostile” classifies the check itself. For a condition on the actor's location or state, use `applies`. |
| `Scaled Check Category Bonus` | Use the same category switches when the amount varies. Set `bonus <number-returning prog>`. It can use the actor and optionally the target. Enable at least one category and give the prog a nonzero result under the intended conditions. |
| `All Skill Bonus` | Improve effective skill values across the board, perhaps only on familiar ground. Set a signed `bonus` and an applicability condition. This gives an aptitude while the merit applies. It does not permanently train every skill. |
| `Specific Trait Bonus` | Adjust one trait, including an attribute. Choose `trait`, `bonus` and `context all` or selected trait-use contexts. Useful when a particular use of Strength should benefit. |
| `Multi Trait Bonus` | Give several named traits the same adjustment. Toggle each `trait`, set `bonus` and choose the permitted `context` values. Use this for a coherent group such as Strength and Constitution. |
| `Skill Learning` | Change how readily skills improve or branch. Set `learning` and `branching` percentages, `min` and `max` difficulties, and use `group` to select skill groups. This changes future learning opportunities rather than granting points immediately. |
| `Role Skill Progression` | Compose skill progression from a primary role and secondary role associations. Supply validated XML with `rules` and use the role/skill IDs from your own world. Suitable for a background that changes which branches a profession can pursue. [Role skill progression rules](../Characters/Role_Skill_Progression.md) |
| `Project Labour Contribution` | Let the same worker contribute differently to different projects. Set `prog` to a Number(Character, Project) returning a multiplier, e.g. 1.25 for recognised guild work and 1.0 otherwise. The Boolean property `@project.agriculture` identifies a phase with an agriculture operation. A contribution bonus does not grant land access or multiply paid attendance hours. [Project labour](Projects_System_Builder_Workflows.md) |

### Movement, exertion and rest

| Type | When to choose it and how to configure it |
| --- | --- |
| `All Speed Multiplier` | Give the holder a generally different travel pace. Set the `multiplier` percentage. Compare two travellers using the same movement speed and terrain. |
| `Specific Speed Multiplier` | Change only named movement speeds, such as a particular body's walk. Toggle eligible `speed` records and set the common `multiplier`. |
| [`Party Travel`](../Characters/Party_Travel_Leadership_Proposal.md) | Help a group while leading it. Set `walking 85%` for the final shared walking cost, `climb 10` and `footing 10` for flat check points, and `warning 20%` for one chance per movement trap per passage. All four settings start neutral. |
| `Movement Stamina Multiplier` | Change the cost of moving in particular ways. Set `multiplier` and choose `movetype` flags such as upright or climbing. An 85% cost leaves an upright traveller more stamina after a journey. |
| `Swimming Stamina Multiplier` | Change swimming exertion with `multiplier`. Useful for an aquatic adaptation where the character's land endurance should stay the same. |
| `Flying Stamina Multiplier` | Change the stamina cost of flight with `multiplier`. The body still needs the means to fly. |
| `Stamina Capacity` | Increase or decrease the size of the stamina reserve. Set a flat `bonus` and a `multiplier`. Additions are applied before multipliers. Useful for a body with more reserve even at the same movement cost. |
| `SecondWind` | Supply an additional second wind. Set the activation `emote`, `duration` in seconds before reuse, and the `recovery` message. |
| `RestedBonus` | Change how much benefit the holder gets from being well rested. Set `multiplier` on the existing rested check bonus. This is useful for a character whose performance benefits particularly from a good night's sleep. |
| `ExitSize` | Change the apparent size used for passage through constrained exits. Set `bonus` to a signed count of size steps. The stock Tunnel Rat uses −1. The character keeps their ordinary body size and garment fit. |

### Anatomy, health and perception

| Type | When to choose it and how to configure it |
| --- | --- |
| `Additional Bodyparts` | Add or suppress particular bodyparts. Use `addpart` or `rempart` with a part and optional gender/race restrictions. Check the affected body's wear locations, wielders and organ relationships. [Body prototypes](Body_Prototype_Builder_Guide.md) |
| `Additional Body Form` | Provision a whole alternate body. Choose the `race`, optional `ethnicity`, `gender`, description patterns and `alias`. Set voluntary access, visibility and refusal progs, the `trauma` policy and any automatic transformation priority and recheck interval. [Body forms](Multiple_Body_Forms_and_Instances_Builder_Guide.md) |
| `BoneHealth` | Change how much damage bones can take before breaking. Set `multiplier`, e.g. 85% for brittle bones. This adjusts a part of the injury model independently of a character's general health. |
| `All Infection Bonus` | Adjust the initial difficulty of infections on supported wounds/fractures. `bonus` is an integer number of difficulty steps. The stock Robust Immune System uses +2. |
| `Scar Chance` | Change the likelihood of scarring. Select `wounds` and/or `surgery`, filter `damage` types, then set the `flat` and `multiplier` percentages. Useful for a tendency to scar even after otherwise successful treatment. |
| `Surgery Finalisation` | Give a practitioner's patients a different prospect of recovery when the procedure uses surgical finalisation. Set `bonus` in degrees on the surgeon. Keep the procedure's knowledge requirement and operative skill separate. |
| `Organ Hit Reduction` | Change the chance that an eligible wound hits an organ. Choose `organ` types, `min` and `max` severities, and a `chance` formula using the incoming `chance`. Forced organ hits can bypass it. Current persistence saves the minimum into the maximum field, so a multi-severity interval does not survive reload intact. |
| `Will To Live` | Support a body under physiological stress. Set `heart` and `brain` function bonuses and the `hypoxia` damage multiplier. Its effects depend on a health strategy that uses those mechanisms. |
| `IgnoreHitPointUnconsciousness` | Keep a character conscious through the hit-point unconsciousness condition in strategies that consult it. The type has no extra settings. Other causes of incapacitation still matter. |
| `FixedBloodtype` | Make a particular compatible blood type part of character generation. Set `blood <type>` and grant it before the starting blood type is selected. Use it for predictable donor or family backgrounds. |
| `Needs Rate Change` | Change baseline rates with `hunger`, `thirst` and `drunk` percentages. Choose this for a constant physiological difference. |
| `Environmental Needs` | Make rates conditional on the person's environment. `hungerprog`, `thirstprog` and `waterprog` return numeric deltas from a character, with water loss measured in litres per game hour. `maxhunger` and `maxthirst` can cap rates. Eating and drinking still fulfil needs normally. |
| `Exposure Resistance` | Scale environmental injury with `routes`, `category` and `multiplier`. Defaults to body scope. Use `race set merit <id>` for inherited adaptation. See [heat adaptation and route selection](Environmental_Exposure_Builder_Guide.md#exposure-resistance-merits). |
| `Liver Clearance` | Set `clearance` as a percentage of effective liver clearance after injury scaling. This changes how alcohol and active drugs clear over time. |
| `Specific Drug Resistance` | Adjust the effect of an individual game drug. Use `resist <drug name or ID> <percentage>` for each named drug. Use it when another drug with a similar effect should retain its usual strength. |
| `Drug Effect Resistance` | Adjust a whole effect class, e.g. `resist Analgesic 25%`. Positive resistance reduces that portion of the effect. A negative value models sensitivity. |
| `Darksight` | Set `difficulty` for sight in poor light. The stock Low-Light Vision uses Easy and Moonlit Eyes uses Automatic. This changes what the observer can perceive in the dark. |
| `Myopia` | Give the holder poor distance vision. Toggle `glasses` if compatible corrective eyewear should compensate. |
| `Mute` | Restrict vocal speech. Set `option` to a supported speech replacement such as `LanguageIsMuffling`. The body's communication strategy determines what listeners hear. Signed communication has its own prerequisites. |

### Action, magic and special-purpose rules

| Type | When to choose it and how to configure it |
| --- | --- |
| `Ambidextrous` | Remove the ordinary off-hand penalty. Grant the merit for equal hand use. The body still supplies the usable hands. |
| `Blind Fighting` | Change the difficulty of fighting without sight. Set signed `stages` from −10 to +10. Negative values make the affected check easier. |
| `Craft Specialisation` | Bind a technique to a current recipe. Use `finish <craft id> <product number> <ceiling>`, `recovery <craft id> <product number> <mass>`, or `kitchen <craft id>`. Use `substitute <craft id> <original proto> <alternate proto>` to toggle an allowed kitchen remnant and `forget <craft id>` to clear that recipe. See [kitchen techniques](Food_Cooking_and_Preservation_Builder_Guide.md#kitchen-techniques). |
| `Liquid Sense` | Make `smell`, `assess` and `taste` checks easier with `stages <1-3>`. One step is the default. Only the strongest applicable benefit counts. A successful check still depends on the drink's perceptible qualities. |
| `Combat Recklessness` | Use for a character who refuses a truce. The current combat handler checks this merit when attempting to truce. Give it player-facing text describing that restriction. |
| `Natural Attack Quality` | Adjust effective quality for natural attacks using `boosts` in quality steps. The editor accepts a `verb`, but the current quality calculation applies the boost across natural attacks without filtering by that verb. |
| `Scatter Chance` | Set `multiplier` on the chance for a game ranged attack to scatter where its ammunition or power pack uses scatter. It changes scatter separately from the attack roll. |
| `Magic Capability` | Grant access to one or more existing magic capabilities with `capability <which>`. The capability, school, spells and resources supply the actual magic system. [Magic foundations](Magic_Foundations_Builder_Guide.md) |
| `Elemental Affinity` | Declare descriptive elemental associations with `affinity <label>` and clear them with `affinity clear`. Use them as story or rules inputs. Learning a spell requires its own grant. |
| `Planar State` | Give the holder an ongoing corporeality overlay. Use `planar corporeal` or `planar noncorporeal` with the intended plane, or `planar xml` for a fuller definition. Choose `priority` and `override` deliberately if several sources change presence. |
| `Simple Character` | Mark a distinction with no built-in numeric effect, such as recognition by a guild. Supply the public wording and have the relevant prog check whether the person holds it. |
| `Combo` | Present several existing definitions as one named choice. Set the parent on each child and decide how the package will enter play. [Worked combo](#build-a-combo-from-labmud) |

## Build merits and flaws from the stock catalogue

These examples reproduce mechanical settings from the Database Seeder. `merit show "Steady Presence"` and the corresponding stock names let you inspect the originals if they are installed. The commands below use distinct local names so they work alongside them. The stock definitions in these examples are character-scoped and available at chargen. For an award-only variant, keep the default false chargen prog.

### Steady Presence and Chronic Distractibility

The stock pair uses `All Check Bonus` with +1 and −1. Build the positive definition, then clone it to see which decisions the flaw actually changes.

```text
merit edit new "All Check Bonus" "Guild Steadiness"
merit set bonus 1
merit set blurb You keep your attention on the work even when the workshop is busy.
merit set description $0 remain|remains steady under pressure.
merit set chargenprog AlwaysTrue
merit show
merit close
merit clone "Guild Steadiness" "Wandering Attention"
merit set type
merit set bonus -1
merit set blurb Nearby conversations and movement readily draw your attention away.
merit set description $0 are|is easily distracted.
merit show
merit close
```

The first line that changes the clone makes it a **flaw** for the picker. The next gives it its penalty in play. Each is a signed roll modifier. Neither entry teaches a skill. If you put a cost on an original, inspect the clone's resource entries separately before offering it.

### Brittle Bones and Dense Bones

The stock Brittle Bones flaw uses **85%** of the normal bone-health value. Its Dense Bones counterpart uses **115%**. This is a good example of a flaw whose mechanical argument is positive. Enter the desired multiplier as a percentage.

```text
merit edit new BoneHealth "Fragile Bones"
merit set type
merit set multiplier 85%
merit set blurb Your bones fracture more readily than most people's.
merit set description $0 have|has unusually fragile bones.
merit set chargenprog AlwaysTrue
merit show
merit close
```

To build the counterpart, create another `BoneHealth` definition, leave its classification as merit, and use `merit set multiplier 115%`. The stock pair represents individual chargen choices. For a game where bone structure belongs to an entire playable people, make a separate definition, set `scope body` and leave `chargenprog AlwaysFalse`. On the intended race use `race set merit <new merit ID>`. A character entering another body then takes the bone properties of that body.

### Wilderness Instincts and Out of Your Element

These two stock choices use the same Boolean applicability prog, `StockMeritsIsNaturalTerrain`. It returns false if the character lacks a location or terrain, otherwise it checks the **terrain's** `Wild` tag. The stock merit adds 1 to skills there. The stock flaw subtracts 1 there. Both remain visible character choices when the character visits town.

```text
merit edit new "All Skill Bonus" "Woodland Instincts"
merit set bonus 1
merit set applies StockMeritsIsNaturalTerrain
merit set chargenprog AlwaysTrue
merit set blurb Familiar wild country brings out your best work.
merit set description $0 are|is at home in the wild.
merit show
merit close
```

If the stock helper is absent, create a Boolean prog with one Character parameter named `ch` and use its name with `merit set applies`. Its body is:

```futureprog
if (isnull(@ch.location))
    return false
end if
if (isnull(@ch.location.terrain))
    return false
end if
return istagged(@ch.location.terrain, "Wild")
```

To build Out of Your Element, use the same type and prog, toggle a fresh record to flaw, and set `bonus -1`. Walk from a room with a Wild-tagged terrain into one without it. The holder keeps the merit or flaw in both places. Only its effect on skill use should follow the terrain. If an urban park behaves unexpectedly, inspect the terrain actually assigned to the room and its tags. [FutureProg for builders](FutureProg_Builder_Guide.md)

## Build a combo from LabMUD

**Mutant Freak** is an actual LabMUD combo. In the 25 November 2026 world snapshot, the parent (#75) describes a character with wings, a prehensile claw and a ravenous appetite. The mutation tells one story, but it changes two independent game rules. **Wing and Claw** (#76, `Additional Bodyparts`) supplies the anatomy. **Ravenous** (#77, `Needs Rate Change`) is a flaw that doubles the base hunger rate. The parent and both children are **character-scoped**. All three have `AlwaysFalse` for chargen availability in that world.

### Assemble the three definitions

On a world which already has these names, inspect them with `merit show`. The following builds their equivalent on a world without them. Start with a body prototype that has the intended right wing, left wing, left pincer and original left hand available as bodypart definitions. Use `bodyproto show` and `bodypart show` to identify parts on the right body plan. Replace the angle brackets with your IDs. The snapshot's part IDs were 377 (`rwing`), 378 (`lwing`), 380 (`lpincer`) and 3 (`lhand`). A name such as `lhand` can exist on several body plans. Wings also need suitable limb definitions and movement support if the character is meant to fly. [Body prototype guide](Body_Prototype_Builder_Guide.md)

```text
merit edit new Combo "Mutant Freak"
merit set description $0 have|has leathery wings, a prehensile claw and a ravenous appetite.
merit set blurb The mutation replaces your left hand with a pincer, gives you wings and doubles the rate at which you go hungry.
merit set chargenprog AlwaysFalse
merit close

merit edit new "Additional Bodyparts" "Wing and Claw"
merit set addpart <right-wing-id>
merit set addpart <left-wing-id>
merit set addpart <left-pincer-id>
merit set rempart <original-left-hand-id>
merit set parent "Mutant Freak"
merit set chargenprog AlwaysFalse
merit show
merit close

merit edit new "Needs Rate Change" Ravenous
merit set type
merit set hunger 200%
merit set parent "Mutant Freak"
merit set chargenprog AlwaysFalse
merit show
merit close
merit show "Mutant Freak"
```

The final display should list both children. `rempart` marks the original left hand for removal from the effective anatomy. `hunger 200%` means hunger accrues twice as quickly with active needs. Thirst and drunkenness retain their default 100%. To remove one component from this design, edit that **child** and `merit set parent none`. A combo cannot itself be another combo's child.

### Decide who receives the whole package

For a population of mutated dockworkers, put `npc set merit "Mutant Freak"` on a **simple** template and approve it. A newly created dockworker receives the parent and both children. The same character-scoped parent can be supplied by a chargen role with `role set merit "Mutant Freak"`. These are ways to deploy the design in your own game. The LabMUD snapshot does not show a role assigning this combo.

For a player-selectable version, make the **parent** available to eligible applicants. Leave the children's individual `chargenprog` false so a player cannot buy the wings separately and skip the drawback. The builder can inspect each child. The ordinary player's `merits` display presents the package through the parent. The anatomy and the needs system provide the observable consequences.

**Awarding it mid-story takes a different path.** Character creation expands a combo one level and assigns its child records. On an existing character, `givemerit` and the corresponding prog function grant only the named record. A parent-only award does not install both mechanics. An explicit live award or removal must account for the parent and each child, and an in-use anatomy change needs its own plan for body recalculation and held or worn gear. For a character who should transform and return on demand, an alternate body form gives that transition its own rules. [Multiple body forms and instances](Multiple_Body_Forms_and_Instances_Builder_Guide.md)

## Teach a guild glaze recipe

The potters' guild wants apprentices to see the cider-mug recipe from their first day. They can practise ordinary Pottery immediately. For the guild glaze they must first learn to recognise the right firing colour. An experienced potter who joins the game with that schooling can use the same recipe on day one.

### Give the workshop something to teach

```text
knowledge edit new "Kiln Glazing"
knowledge set type Trade
knowledge set subtype Pottery
knowledge set desc You know the guild's firing sequence for its cider glaze.
knowledge set ldesc You can judge the kiln colour, recognise a glaze that has matured and time the cooling stage for the guild's cider mugs.
knowledge set sessions 3
knowledge set teachdifficulty Normal
knowledge set learndifficulty Easy
knowledge set learnable LearnableFromTeacher
knowledge show
knowledge close
```

On the simple master potter template, use `npc set knowledge "Kiln Glazing"` and submit the revision. A master who is already in the workshop can receive `giveknowledge master "Kiln Glazing"`. A player who knows the recipe can teach it too. The teacher uses `teach apprentice "*Kiln Glazing"` and the apprentice uses `accept teach`. Both must still be present and able to take part. A refusal, such as the teacher leaving or the student trying again while blocked by fatigue, leaves lesson credit and fatigue alone. A lesson that goes ahead can cause fatigue even when the rolls award no credit. Between sessions, `learn` shows progress and fatigue. Once acquired, `knowledge "Kiln Glazing"` displays the explanation you wrote.

### Offer the same schooling at character creation

Create `GuildGlazeAtChargen(applicant toon, skill trait) → boolean`. Its body can be as simple as `return @skill.name == "Pottery"`. For an exclusive school, add a condition on the applicant's background. Then edit the knowledge:

```text
knowledge edit "Kiln Glazing"
knowledge set chargenprog GuildGlazeAtChargen
knowledge set learnable LearnableAtChargen
knowledge close
```

Configure the `KnowledgePickerBySkill` screen after skill selection. Give the Pottery group enough picks if there are several recipes on offer. If every graduate receives this one automatically, return it from the screen's `free` prog and reserve the elective slots for other techniques. The knowledge is the same whichever route the character took.

### Connect the knowledge to the mug craft

Create a Boolean prog named `KnowsGuildGlaze` with one Character parameter named `ch`. In `prog set text` enter:

```futureprog
return contains(@ch.knowledges, toknowledge("Kiln Glazing"))
```

Create `ExplainGuildGlaze(ch character) → text` with the body `return "Learn the guild glaze from a potter before firing these mugs."`. On the editable mug craft revision, set:

```text
craft set appear AlwaysTrue
craft set canuse KnowsGuildGlaze
craft set whycannotuse ExplainGuildGlaze
```

Submit and approve the craft revision. An apprentice can now see the work, discover why it is unavailable, find a teacher and return to the same recipe. The gate applies to whoever starts or resumes a batch, so a qualified potter can pass a half-finished batch to another qualified potter. When the apprentice acquires the knowledge, the gate opens and the craft's Pottery check contributes to the quality of the mug. [Cider-mug craft](Crafting_System_Builder_Workflows.md)

## When a feature is missing in play

| What the builder or player sees | Where to look |
| --- | --- |
| A chargen choice is missing | Check merit versus flaw, the screen in use, `chargenprog`, required resources and pick limits. For a knowledge, also inspect `LearnableAtChargen`, the skill the picker is processing, and the two-parameter knowledge prog. |
| A holder appears to get no bonus | Check which body they occupy, the applicability condition, the selected check or trait, its category or context, and whether that subsystem consults this merit type. A prog looking for ownership answers a different question from one looking for an active effect. |
| A player has the requisite skill but still cannot start work | Inspect the specific knowledge or other condition bound to the craft's `canuse` prog. Have its refusal text name the teacher or next action. |
| A pupil attends lessons without learning | Check the teacher's knowledge, teaching flag, student's `learnprog`, both lesson difficulties and `learn` fatigue. Compare the accumulated progress with the required sessions. |
| A racial feature persists after a personal grant is taken away | Inspect the active body's race and ancestors as well as explicit grants. If the parent race still supplies it, the body still has it. |
| A package shows up by name but its benefits are absent | Check how it was granted, which children were actually assigned, their scopes and applicability, and what appears after a fresh creation from the intended role or template. |
