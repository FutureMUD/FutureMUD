# Character Creation Runtime

## Purpose
The character creation runtime is the staged application pipeline that players use to create, price, submit, and later review a character application.

It lives primarily in `MudSharpCore/CharacterCreation` and is assembled around a single `Chargen` object plus one storyboard screen per `ChargenStage`.

## Core Runtime Model

Generic skill-selection groups add a shared mandatory/group/open phase to all four skill screens. See [Chargen Skill Selection Groups](./Chargen_Skill_Selection_Groups.md) for claims, eligibility, allocation, resume, pricing and generated-template contracts.

Optional [role skill progression](./Role_Skill_Progression.md) projects complete-role roots and standalone grants into that same mandatory phase, recomputes opening floors before approval, and snapshots one-time deferred overlap claims only when creating a new character.

### `Chargen`
- `Chargen` is the mutable application state.
- It stores the current stage, completed stages, selected race/culture/ethnicity, notes, roles, traits, merits, skill boosts, disfigurements, descriptions, and starting location.
- It serialises the entire in-progress application to XML through `SaveToXml()` and reloads that XML through `LoadFromXml()`.
- It recalculates application costs by asking each completed screen, plus the active screen, for `ChargenCosts`.

The server resolves `ChargenNeedsModelProg` during chargen setup and refreshes it before each minute's externally approved applications. Approval immediately after startup uses the configured model. A world without the setting uses the normal `NoNeeds` fallback. This affects the creation of new characters and leaves existing characters' stored needs models alone.

### `ChargenStoryboard`
- `ChargenStoryboard` is the global chargen graph loaded from `ChargenScreenStoryboards`.
- It resolves exactly one active storyboard implementation for each `ChargenStage`.
- It tracks:
  - screen order
  - default next-stage routing
  - per-stage dependencies
  - the current storyboard type for each stage
- Builders can reorder stages, add or remove dependencies, and swap screen implementations for stages that support more than one screen type.

### `ChargenScreenStoryboard`
- Each storyboard owns the builder-facing configuration for one stage.
- Each storyboard type knows how to:
  - load its XML definition
  - save its XML definition
  - show builder information
  - create a live `IChargenScreen` for a player
  - report chargen costs for the current application

### `IChargenScreen`
- A live screen handles one player-facing stage interaction.
- It renders the prompt for the current stage and processes input until that stage is complete.

## Stage Graph
The default stock graph is seeded as one canonical row per ordinary `ChargenStage`. Enabled questionnaires expand that graph at runtime.

Important stages in the stock flow are:
- welcome
- special application mode
- role and heritage selection
- handedness, birthday, height, and weight
- name
- disfigurements
- merits or quirks
- attributes
- skills
- accents and knowledges
- characteristics and descriptions
- starting location
- notes
- submit
- menu

Not every stage has only one possible screen type. The most important alternatives are:
- `SelectMerits`: `MeritPicker`, `QuirkPicker`, or `QuirkSkipper`
- `SelectAccents`: `AccentPicker` or `AccentSkipper`
- `SelectDisfigurements`: `DisfigurementPicker` or `DisfigurementSkipper`
- `SelectAttributes`: `AttributeOrderer` or `AttributePointBuy`
- `SelectSkills` supports `SkillPicker`, `SkillCostPicker`, `SkillSkipper` and `SkillBoostSkipper`.
- `SelectKnowledges` supports `KnowledgePickerBySkill` and `KnowledgeSkipper`.
- `SelectNotes` supports `NotePicker` and `NoteSkipper`.
- `SelectCharacteristics`: `CharacteristicPicker`, `SimpleCharacteristicPicker`, or `RerollableCharacteristicPicker`
- `SelectDescription`: `DescriptionPicker` or `CustomDescriptionPicker`; the latter always requires custom short and full descriptions
- `SpecialApplication`: the same stage can be configured to auto-short first-account applications

`RerollableCharacteristicPicker` rolls values from the selected ethnicity's characteristic profiles when the stage opens. Players can accept the roll, reroll unlocked values, lock an exact value, lock a basic value while varying its specific form, or customise any individual value. A manual choice retains its existing lock. The screen requires a selected value for every characteristic before it completes. Locks belong to the active screen session; accepted values become the chargen's selected characteristics.

Characteristic pattern lookup accepts at most 256 characters and gives each regex match
25 milliseconds. A timeout behaves as a non-match, allowing the normal invalid-selection
response. Existing regex syntax, including backreferences, remains supported. Runtime
characteristic lookups and description parsing use the same bounded matcher.

For races without characteristic definitions, all three characteristic picker types complete with an empty selection. `DescriptionPicker` then uses custom description entry regardless of its pattern setting, and an otherwise complete application can be submitted without selected characteristics. Races with definitions retain the configured characteristic picker and normal submission requirement.

### Automatic Accent, Quirk and Disfigurement Stages

`AccentSkipper`, `QuirkSkipper` and `DisfigurementSkipper` complete silently on skipped applications. When `PickForSpecialApplications` is enabled on the disfigurement skipper, special applications use the interactive picker and its resource costs. Skipper hooks run only on the silent path. Existing skipper definitions default to skipping every application type. See [builder configuration and function signatures](../Builder%20Guides/Character_Creation_Builder_Workflows.md#skipping-optional-selection-screens).

`NoteSkipper` completes immediately and preserves any notes already entered. A completed notes stage can satisfy submission with zero notes. A completed `SkillSkipper` can likewise submit with zero granted skills after the ordinary skill-group checks.

AccentSkipper resets accents and invalid native-language choices, applies the picker's automatic single-accent grants, then adds distinct known-language accents from `GiveAccentsProg`. Unassigned known languages use `LanguageAcquisition` fallback among chargen-available accents. QuirkSkipper clears selected merits before applying distinct character merits from `GiveQuirksProg`. DisfigurementSkipper initializes all disfigurement lists, preserves existing choices, and normalizes legacy tattoo tuples into selected tattoos before executing `MissingBodypartsProg`, `GiveProsthesesProg`, `GiveScarsProg`, and `GiveTattoosProg` in that order. Disfigurement hooks return void and modify the application through `AddChargenMissingBodypart`, `AddChargenProsthesis`, `AddChargenScar` and `AddChargenTattoo`. The helper functions reject invalid or duplicate grants; hook authors must keep other side effects repeatable.

These storyboards charge no resources for their automatic grants, following the existing skipper convention. Picker-specific limits and manual availability gates are not used for prog grants. Stage dependencies, persistence of selections, subsequent stage progression and character materialization remain the normal chargen paths.

### Knowledge Selection
`KnowledgePickerBySkill` iterates the selected skill traits and offers only knowledges that are marked `LearnableAtChargen`, are not already selected, and whose `CanPickChargenProg` returns true for the current chargen application plus the current skill trait.

The screen treats free and earlier picks as already selected. It only shows the "already have" section when that list is non-empty, and available knowledge options are rendered as wrapped numbered rows so long medical or craft knowledge descriptions remain readable within the account line width.

### Suggested Skill Selection
`SkillPicker` can optionally execute a `SuggestedSkillsProg` with the signature `(chargen) -> collection of traits` when the screen opens. This is intended for earlier selections such as profession roles to recommend an initial skill package without granting those skills for free.

Returned traits are considered in prog order. The screen ignores duplicates, free skills, hidden traits, non-skill traits, and skills that are not currently available in chargen, and evaluates the normal skill-pick limit afresh for each suggestion. It also revalidates that limit when the player finishes the screen, so a dynamic limit prog cannot leave an over-limit selection. Accepted suggestions are ordinary selections: they count toward costs and the pick limit and can be removed or replaced by the player. A missing or zero prog leaves the existing manual-selection behaviour unchanged.

## Named questionnaires

Use the [questionnaire builder guide](../Builder%20Guides/Chargen_Questionnaires_Builder_Guide.md) for commands and a worked example. `ChargenStage.ChargenQuestions` is stage 26. `ChargenState` continues to describe the application lifecycle. An ordinary storyboard remains unique per stage. Each `ChargenQuestionsStoryboard` instead has its own ID, revision, settings, ordinary anchor, side and sibling order.

`ChargenRoute` checks ordinary order, links and prerequisites and inserts enabled questionnaire steps, keyed by `ChargenStepKey`. Menu and ConfirmQuit remain control states. Each after list precedes the following before list. Siblings sort by ascending order and ID. Questions within one step sort by descending priority and ascending ID. Completion of one questionnaire never completes another. A questionnaire with no applicable questions advances silently, but a lone eligible choice still requires confirmation. A world without enabled questionnaires retains its ordinary navigation.

`Chargen.Questions.cs` replays confirmed responses in route order. A filtered question uses a detached application with only earlier answers and applicable ordinary inputs. A multi-selection or ranking is committed as one response. An invalid application type leaves the applicant on that screen, keeping questionnaires anchored after it locked. A pending answer can suspend later responses while keeping them available for revalidation. Previewing an edit never applies it. A confirmed change preserves completion of still-valid questionnaires. A follow-up must be acknowledged before continuing. Consumers whose inputs changed may need review. Rebuilding a projection removes only contributions owned by previous answers. The ordinary XML retains base attributes and independent acquisitions, which avoids compounding adjustments on reload.

Builder definitions live in `ChargenQuestionnaires`, `ChargenQuestions` and `ChargenAnswers`. Names are unique per questionnaire definition and per question definition across the world. Answer names are unique under one question. Versioned content includes configured prompts, filters, outcomes and grants. Retiring an entry keeps its identity. A draft reconciles changes against live definitions. Submitted applications use their own text, IDs, benefit order, journal options and creation prog fingerprints. Rejection makes the application editable again. Old application XML and NPC templates can have empty responses.

The optional `Questionnaires` element in `Chargens.Definition` stores JSON progress. This includes the current questionnaire and question, completion stamps, pending reviews, suspended responses and unacknowledged follow-ups. The `CurrentStage` and `CompletedStages` elements retain their ordinary meaning. An empty completed instance has a stamp and no responses. The two migrations create the questionnaire tables and enlarge `Chargens.Definition` and `AccountNotes.Text` to `longtext` using `utf8mb4`. A downgrade can lose history, truncate long content or reject four-byte characters. Back up and inspect the data first.

## Application Types
Chargen tracks `ApplicationType` explicitly:
- `Normal`
- `Simple`
- `Special`

Important notes:
- `Simple` is the short-form mode used by the special-application screen when first-account auto-short mode is enabled.
- `Special` is the explicit staff-reviewed mode that builders can reference in chargen FutureProg logic.
- The older `IsSpecialApplication` flag still exists for legacy compatibility, but the runtime now keeps it aligned with `ApplicationType`.

## Costs and Resources
Chargen costs are screen-driven.

Each storyboard can contribute one or more `(resource, cost)` pairs through `ChargenCosts`.

The runtime aggregates those costs by:
1. looking at completed stages plus the active stage
2. asking each storyboard for its current contribution
3. summing by `IChargenResource`

This means cost displays, submit validation, and review displays all come from the same screen-owned logic.

## Advice Aggregation
`Chargen.AllAdvice` is the combined advice stream for the current application.

It now aggregates advice from:
- selected race
- selected ethnicity
- selected culture
- selected roles

That makes chargen advice behave like a cross-cutting guide layer instead of a single-screen feature.

## Merits and Traits
Chargen implements `IHaveMerits` and `IHaveTraits`.

Practical implications:
- merits can be added and removed directly from the chargen model
- selected attributes and skill values present as traits for downstream logic
- FutureProg and runtime systems can interrogate chargen selections before a character exists in the world proper

### Merit-provided alternate forms
The chargen-selected merit list can now provision reusable alternate body forms through coded merits such as `Additional Body Form`.

Runtime behavior is:

- the merit contributes a first-creation `ICharacterFormSpecification`
- on character materialisation, character load, and live `AddMerit`, the runtime ensures the specified form exists
- if the character already has a sourced form mapping for that merit, the existing body is reused
- if no sourced mapping exists, the runtime first tries to adopt exactly one existing matching form before creating a new dormant body
- removing and later re-adding the merit reuses the cached form rather than deleting and recreating it
- the merit can optionally auto-transform the character into the form whenever the merit becomes applicable
- auto-transforming merits reuse the merit's normal `ApplicabilityProg` as the condition source and reevaluate on login, movement, merit changes, and an optional fuzzy heartbeat cadence

The merit's first-creation defaults can specify:

- race
- optional ethnicity
- optional gender
- initial alias
- initial sort order
- initial trauma mode
- initial voluntary-switch toggle
- initial voluntary can-switch and why-cant progs
- initial owner-visibility prog
- initial transformation echo
- initial short-description pattern
- initial full-description pattern

The merit's ongoing forced-transformation behavior can additionally specify:

- whether applicability should force a transformation
- forced-transformation priority band
- forced-transformation priority offset
- applicability recheck cadence for online characters

If no explicit short or full description pattern is supplied, the runtime tries to choose a random valid pattern for the target race/body configuration and only falls back to generic text when no valid pattern exists.

After a form exists, its per-character metadata is authoritative. Editing that form later through admin tools or FutureProg mutators does not get overwritten by the originating merit, including later edits to visibility, voluntary-switch rules, transformation echo, or description patterns.

When more than one forced transformation source is active at the same time, the runtime resolves them centrally by priority band, then priority offset, then source recency or id tie-breakers. The stock precedence order is:

- merit or intrinsic
- drug or chemical
- spell or power
- admin forced

While any mandatory transformation is active, the runtime keeps a saved baseline body id so it can revert through intermediate spell and merit layers cleanly when the higher-priority source ends.

## Review and Submission
Once an application is submitted:
- the current XML snapshot is stored in the database
- minimum approval authority is calculated from selected roles
- the review surface uses the same chargen object model to present the final application

The Discord review path also uses the same chargen runtime, rather than a separate export model.

All approval entry points recheck questionnaire consequences before character construction. Numeric operations must fit both the chargen and persistent register values. A starting allowance with a questionnaire contribution must be payable in the available change denominations after combining it with role grants. Missing targets, role conflicts, failed requirements or a changed creation prog require review. Approved answers and selected journal entries are saved with approval. `CharacterQuestionnaireHistories` is keyed by character identity with a unique application ID. The stored response snapshots are independent of current builder definitions. Staff and FutureProgs can read them after retirement.

The approval callback transfers persistent register operations before invoking the recorded Character progs. It records an attempt before a side effect and flushes the result on success. The ledger distinguishes a completed action from one requiring staff investigation. First entry can finish unstarted work from an interrupted approval. It skips completed actions and leaves uncertain attempts for staff. A direct prog's source hash protects against edits to that prog. It cannot freeze changes in called progs or external state. Arbitrary prog side effects cannot be guaranteed transactional. Character entry materialises outfit and item grants once. A loose item that cannot be carried is placed at the recipient's feet with a message.

Approval combines positive role and answer currency grants by currency into a saved character effect. First entry runs the selected starting-location commencement prog with or without an introduction, then attempts each currency in full. Players can retry pending amounts with `claimallowance`. Established characters receive no retrospective grant.

Successful automatic, staff, and external approvals evaluate opted-in scripted event templates against the newly created character. All templates use the same UTC approval timestamp. A template with an assignment cutoff accepts approvals strictly before that instant. The approval and matching personal copies are committed together before first login. Players can finish their copies after the cutoff. See the [scripted login events guide](../Builder%20Guides/Scripted_Login_Events_Builder_Guide.md#give-new-characters-an-event-after-chargen) for the storyteller commands and a worked example.

## Persistence Notes
The chargen XML includes:
- current stage
- completed stages
- all selected appearance, heritage, role, note, and trait data
- selected skill boosts
- selected merits
- selected knowledges
- selected disfigurements, scars, tattoos, and prostheses
- selected starting location
- application type
- prior rejection history
- optional questionnaire progress and submitted snapshots

## Builder-Facing Runtime Entry Points
The main in-game admin command surface is `chargen`.

Important commands include:
- `chargen overview`
- `chargen types`
- `chargen typehelp <type>`
- `chargen show <id|name>`
- `chargen edit <id|name>`
- `chargen set ...`
- `chargen reorder <stage> <after-stage>`
- `chargen changetype <stage> <new type>`
- `questionnaire`, `cquestion` and `chargenanswers` for separately placed questionnaires and permanent history

## Operational Guidance
- Treat storyboard XML as builder-owned once it has been customised for a real game.
- Prefer changing screen type in game with `chargen changetype` rather than rerunning the seeder to force a type conversion.
- Lock chargen before large graph changes so players do not sit inside screens that are being rebuilt.

## Structured Naming and Encoding

NamePicker resolves the selected ethnicity's name culture for the selected gender first, then the selected culture's fallback. Optional `NameCultureOptionsProg` XML references a prog returning a name-culture collection for a chargen. When more than one style is available, `/style <number>` restarts name entry with that style; ordinary entry proceeds without an extra mandatory question. This changes only the personal name, not race, ethnicity or upbringing. Completion rechecks eligibility and uses the chosen name culture; its existing personal-name XML culture ID survives save/resume. With no configured prog, existing selection behavior remains. An element with a maximum count of one may contain a multiword name. An optional element accepts an empty answer and contributes no extra spaces to the rendered name.

Name-culture XML may opt into `<PreserveNameCase>true</PreserveNameCase>`. This preserves reviewed element casing in NamePicker and PersonalName rendering; existing definitions retain their previous casing behavior when the element is absent. All existing name styles and personal-name XML remain supported. Random-name dice set to zero require no pool and emit no placeholder element.

`ExactRandomProfileGender` defaults false, retaining the legacy Indeterminate/NonBinary wildcard profiles. Opting in requires a profile's stored gender to match exactly, allowing distinct male/female/shared-union pools without wildcard leakage in chargen or NPC generation. `AllowTypographicPunctuation` defaults false; opting in admits U+2019 apostrophe and U+2010 hyphen alongside existing punctuation, still rejecting consecutive mixed punctuation. The separate storyboard Unicode setting applies. Case-preserving random-profile builder operations match exact display forms and retain the stored spelling while changing weight. Optional opaque `CuratedNamingDefinition` XML is retained through native load/save/clone; it does not create executable name usages or random pools.

NamePicker only requests suggestions from random-name profiles that contain entries for the element currently being selected. Optional elements with a zero dice expression and no corresponding pool therefore remain selectable without displaying examples or interrupting character creation.

Input is normalized to NFC before NamePicker validates letters and its existing Unicode-off setting. Latin-1 output also normalizes the complete string before encoding, uses reviewed fallback mappings and independent encoder buffers, and emits a visible diagnostic for unsupported scalars. Output fallback does not relax the input policy.
