# Character Description System

## Scope

This document describes FutureMUD's generic character-description system as implemented by:

- `FutureMUDLibrary/Form/Characteristics/IHaveCharacteristics.cs`
- `FutureMUDLibrary/Form/Shape/IEntityDescriptionPattern.cs`
- `FutureMUDLibrary/CharacterCreation/ICharacterTemplate.cs`
- `MudSharpCore/Body/Implementations/BodyPerception.cs`
- `MudSharpCore/Body/Implementations/BodyCharacteristics.cs`

It covers:

- short, possessive, long, and full character descriptions
- the precedence rules between custom text, selected patterns, disguises, obscurers, and runtime addenda
- the generic description-pattern grammar used by sdescs and fdescs
- how alternate body forms can carry their own selected short/full description patterns

Human-seeder specifics live in [Human Seeder Description Patterns](./Human_Seeder_Description_Patterns.md).

## Description Modes

FutureMUD uses the following description modes for characters:

| Mode | Runtime purpose |
| --- | --- |
| `Short` | Nominal sdesc, such as `a short, blue-eyed man` |
| `Possessive` | Possessive version of the short description, such as `your` or `a short, blue-eyed man's` |
| `Long` | Scenic presence text, such as `A short, blue-eyed man is standing here.` |
| `Full` | Detailed look text |

`Contents` and `Evaluate` exist on the enum for other perceivables, but the key character-description authoring targets are `Short`, `Possessive`, `Long`, and `Full`.

## Runtime Rendering Pipeline

### High-Level Precedence

When a character is rendered, the engine applies these layers in order:

1. top-level override effects
2. identity-obscurer overrides, where applicable
3. selected entity description pattern text, if one is chosen
4. raw custom text stored on the body/template
5. characteristic parsing
6. written-language and signed-depiction substitution where that mode uses it
7. spacing, sentence, wrapping, and runtime addenda

### Override Effects

`BodyPerception.HowSeen` checks `IOverrideDescEffect` before the normal description pipeline. If an effect says it overrides the requested description type for that perceiver, and the perceiver can see the target, that override wins immediately.

This sits above normal pattern/custom-text rendering.

### Short Description

For `DescriptionType.Short`, the runtime flow is:

1. visibility checks and corpse redirects happen first
2. the engine chooses the base text in this order:
   - `IObscureIdentity.OverriddenShortDescription`
   - selected short-description pattern
   - stored short-description text
3. the text is parsed through `ParseCharacteristics`
4. the result is passed through `SubstituteWrittenLanguage`, which also resolves `sign{language[,variety][,minskill=value]}{depiction}{fallback}` markup
5. spacing is normalised
6. proper-casing is applied when requested
7. `ProcessDescriptionAdditions` overlays dubs/admin name display and `ISDescAdditionEffect` text

`ProcessDescriptionAdditions` is also where account name-overlay settings and dubs can replace or extend the raw sdesc.

### Possessive Description

For `DescriptionType.Possessive`:

- self-viewers get `your` or `Your`
- everyone else gets the rendered short description, parsed again for characteristics, with `'s` appended

This means possessive mode is built from the short-description pipeline rather than maintained as separate author-authored text.

### Long Description

For `DescriptionType.Long`, the engine builds a scenic sentence from the short description plus context such as:

- current position
- riding / being ridden
- combat state
- `ILDescSuffixEffect` text

In practice this is the line that appears in room listings and look output when a character is present in the scene.

### Full Description

For `DescriptionType.Full`, the runtime flow is:

1. if the viewer cannot see the character, return `You cannot make out their features.`
2. choose the base text in this order:
   - `IObscureIdentity.OverriddenFullDescription`
   - selected full-description pattern
   - stored full-description text
3. run `SubstituteWrittenLanguage`
4. run `ParseCharacteristics`
5. append every applicable `IDescriptionAdditionEffect`
6. adapt an opening `It is ` in surface liquid and residue descriptions to the apparent gender seen by the viewer, or `You are ` for self-inspection. Other openings and item descriptions retain their authored wording.
7. normalise spacing, sentence-case, and wrapping

This order differs slightly from short descriptions: full descriptions run written-language substitution before characteristic parsing.

## Pattern Selection Versus Raw Text

Both chargen templates and live bodies can carry:

- raw stored sdesc/fdesc text
- selected `IEntityDescriptionPattern` references

Current runtime prefers the selected pattern text when present:

- short descriptions use `_shortDescriptionPattern?.Pattern ?? _shortDescription`
- full descriptions use `_fullDescriptionPattern?.Pattern ?? _fullDescription`

That makes pattern selection the effective canonical source once a pattern is chosen.

## Alternate Body Forms

Multi-body characters do not share one global sdesc/fdesc pattern selection. Each body form owns its own selected short and full description patterns plus the raw stored description text associated with those patterns.

Practical consequences:

- switching forms changes the active description-pattern set because the active body changes
- admin form editing and form-related FutureProg mutators can set, clear, or randomise the active body's short/full patterns independently of other forms
- merit- and spell-provisioned forms can specify first-creation short/full description patterns
- when a new form is created without explicit short/full patterns, the runtime attempts to pick a random valid pattern for that form template and only falls back to generic stored text if no valid pattern exists

This avoids alternate forms inheriting invalid human-centric description patterns when their race or anatomy changes dramatically.

## Obscurers and Disguises

Two different systems can change what is shown:

- `IObscureIdentity`
  Replaces the whole short or full description with an override string.
- `IObscureCharacteristics`
  Leaves the description pattern in place, but changes how individual characteristic variables render.

`BodyCharacteristics.GetObscurer` currently returns the last worn visible item whose `IObscureCharacteristics` component says it obscures that definition.

So if multiple worn items obscure the same characteristic, the last applicable one wins.

## Chargen Preview Behaviour

Chargen/template preview uses `ParseCharacteristicsAbsolute`, not the live-body obscurer-aware pipeline.

Important consequences:

- it operates on the selected characteristics passed into the template
- it does not use worn obscurers
- it does not need a live body instance
- it still resolves the same generic grammar

This is why chargen help and preview can show a faithful pattern expansion before the character exists as a live body in the world.

## Generic Pattern Grammar

### Characteristic Variables

The base forms are:

| Form | Meaning |
| --- | --- |
| `$var` | ordinary form |
| `$varbasic` | basic form |
| `$varfancy` | fancy form |

What "ordinary", "basic", and "fancy" mean depends on the specific characteristic value implementation. The generic system does not hardcode the prose; it asks the characteristic value for `GetValue`, `GetBasicValue`, and `GetFancyValue`.

Characteristic-definition regex lookup accepts variable names up to 256 characters and
limits each match to 25 milliseconds. A timed-out pattern is a non-match for that lookup;
the normal missing-variable handling then applies. Authored regex syntax is retained.

### Obscurer-Aware Variable Branches

Form:

```text
$var[visible text][obscured text]
```

Behaviour:

- if the characteristic is not obscured, the first branch is used
- if it is obscured, the second branch is used
- if only one branch is supplied, only that branch exists

Branch placeholders:

| Placeholder | Meaning inside the branch |
| --- | --- |
| `@` | the characteristic text |
| `$` | obscuring item `Name`, lower-cased |
| `*` | obscuring item sdesc |

Examples:

```text
$eyecolour[@ eyes][eyes hidden behind $]
$hairstyle[@ hair][hair hidden beneath *]
```

An explicitly empty branch stays empty: `$eyecolour[][hidden]` emits nothing when visible. This differs from `$eyecolour`, which emits the value directly. Deferred `$!var` forms preserve empty brackets for the later parsing pass. Nested branches retain the caller's `ignoreObscurers` setting.

### Default-or-Missing Checks

Form:

```text
$?var[present text][default-or-missing text]
```

Behaviour:

- if the characteristic is missing or still at its default value, the second branch is used
- otherwise the first branch is used

This is the normal way to gate things like hair style, facial hair, or optional seeded characteristics.

### Bodypart-Count Grammar

Form:

```text
%var[normal][n:text][n-m:text][x:text]
```

This grammar is only meaningful for `IBodypartSpecificCharacteristicDefinition` values.

Behaviour:

- if the owner has the characteristic definition's ordinary bodypart count, the `normal` branch is used
- otherwise up to three alternate branches can be matched by exact count or inclusive range
- if no alternate matches, the normal branch is reused

An exact alternate such as `[1:one eye]` matches only one bodypart. It does not match larger counts. Numeric bounds outside the supported integer range are ignored rather than throwing during rendering.

Branch placeholders inside `%var[...]`:

| Placeholder | Meaning |
| --- | --- |
| `@` | rewrites to `$var` |
| `%` | numeric count |
| `*` | wordy count |

Example:

```text
%eyecolour[$eyecolour eyes][1:one $eyecolour eye][0:no eyes]
```

### Articles

Forms:

```text
&a_an[content]
&?a_an[content]
```

Behaviour:

- `&a_an[...]` always applies `a` or `an` to the expanded content
- `&?a_an[...]` first checks whether the expanded content is grammatically plural; if so it leaves the content alone, otherwise it applies `a` or `an`

Examples:

```text
&a_an[$person]
&?a_an[$ears[%ears[$earsbasic][1:one-eared][0:earless] ][]$person]
```

### Pronoun-Number Alternates

Form:

```text
&pronoun|plural text|singular text&
```

Behaviour:

- plural text is used for indeterminate and non-binary pronoun-number handling
- singular text is used for the standard singular pronoun cases

This is separate from `&he`, `&him`, and similar direct pronoun helpers.

### Extra Variables

The generic parser also supports these extra variables:

| Variable | Meaning |
| --- | --- |
| `&he` | subjective pronoun |
| `&him` | objective pronoun |
| `&his` | possessive pronoun |
| `&himself` | reflexive pronoun |
| `&male` | gender class word |
| `&race` | race name |
| `&culture` | culture name, using the actor's culture when rendering their body |
| `&ethnicity` | ethnicity name |
| `&ethnicgroup` | ethnic group |
| `&personword` | culture person word for the apparent gender, using the actor's culture when rendering their body |
| `&age` | age category |
| `&height` | exact height string via the unit manager |
| `&tattoos` | tattoo summary, or blank |
| `&withtattoos` | alternate tattoo summary, or blank |
| `&scars` | scar summary, or blank |
| `&withscars` | alternate scar summary, or blank |

Important distinction:

- `$height` is the relative-height descriptor characteristic
- `&height` is the exact measured height string

They are not interchangeable.

Helper variable names are case-insensitive, including in chargen previews (`&HE` and `&he` both expand to the subjective pronoun).

### Tattoo and Scar Helpers

The tattoo and scar helpers are generated dynamically from visible marks.

Current runtime:

- checks visible and exposed tattoos or scars
- honours special overrides where a tattoo/scar template provides one
- otherwise falls back to stock summary strings such as "scarred", "heavily scarred", "inked", and their `with...` variants

Special overrides take precedence over stock summaries. Heavy summaries take precedence over lighter summaries: more than ten marks, or more than two marks at least as large as their bodyparts, select the heavy runtime summary. Chargen tattoos use the same size/count criteria; chargen scars use the count thresholds.

Tattoo text copying requires a visible readable item exposing the source writing; closed or sealed items are excluded, and missing or inaccessible writing IDs produce the same refusal. Copying visible writing without understanding it remains supported with the existing skill penalty. Tattoo proposal and completion output resolves text separately for each recipient, preserving language, script and skill checks and showing the alternate text to viewers who cannot read it.

These helpers are useful in sdescs because they compress many visible marks into short readable phrases.

## Advanced Deferred Parsing

The parser also supports a deferred inner form using `!`, such as:

- `$!var[...]`
- `&!a_an[...]`

This leaves part of the markup for a later parsing pass instead of resolving it immediately. It is mostly useful in engine-authored nested templates and is not usually needed for ordinary builder-authored sdescs or fdescs.

## Examples

### Short Description Pattern

```text
&a_an[$haircolourbasic[@-haired ][]$person]
```

Typical expansion:

- `a black-haired man`
- `a grey-haired woman`

### Optional Hair Style

```text
$?hairstyle[&his hair is $haircolourfancy and styled into &?a_an[$hairstylefancy]][&his head is bald]
```

### Relative Height Versus Exact Height

```text
This $person is &height tall and $?height[$height relative to you][about the same height as you].
```

Typical expansion:

- `This woman is 172 cm tall and taller relative to you.`
- or `This man is 5'10" tall and about the same height as you.`

### Bodypart Count

```text
$ears[%ears[&his ears are $earsfancy][1:&he only has one ear, which is $earsfancy][0:&he has no ears]]
```

## Practical Guidance

- Keep sdescs concise. Use basic forms more often there than fancy forms.
- Use fancy forms in fdescs where extra prose pays off.
- Use `$?var[...]` for truly optional details instead of leaving awkward blanks in the sentence.
- Use `%var[...]` whenever the characteristic is tied to a bodypart count that might vary.
- Prefer `&?a_an[...]` when plurality can vary after expansion.
- When documenting or editing a specific seeded family, keep the generic rules here separate from the seeder-specific examples in the human-seeder extension document.


## Race age descriptions and restricted styling profiles

The &age substitution asks the race for its current age description. A nullable AgeDescriptionProgId may select a text(number calendar age) prog, configured with race set age description <prog|none>. Missing/incompatible progs and empty results fall back to the mechanical lifecycle label. Lifecycle categories and FutureProg agecategory remain mechanical; separate descriptive bands do not alter juvenile AI or body-form ageing. Saved race thresholds are inclusive starts; adjacent categories do not share a whole-year endpoint.

Standard characteristic profiles may opt into RestrictStyles=true in their definition XML, or use the restrictstyles builder toggle. Ordinary styling and staged regrowth then remain within the selected body's ethnicity profile for that definition. Existing applicability, growth and cooldown checks still apply, as does deliberate administrator force behaviour. Unconfigured/legacy profiles retain their global styling choices. The opt-in survives profile save/reload and cloning. Armageddon uses it for hairless Dwarf/Mul scalp and facial-hair profiles; shared Human profiles are unchanged.

## Shared-clan forms of address

Full player `look` can append an optional direct-address hint beside an already permitted shared-clan recognition line. `ClanSimilaritiesShowInLook` gates this addition, and `clan set addresslook` controls it per clan. Both memberships must be active; obscured identities and self-look do not disclose clan details through this addition. Forms are resolved from the actual viewer to the subject using the same resolver as the FutureProg address getters.

The MUD-wide static string `ClanFormOfAddressLookFormat` controls the wording; administrators edit it with `editstaticstring ClanFormOfAddressLookFormat`. Tokens are `{address}`, `{clan}`, `{subjective}`, `{objective}` and `{possessive}`. No name or emote expansion occurs, and no form is inserted into room lists or short descriptions. See [Clan forms of address](../Economy/Clan_Forms_of_Address.md) for rule ordering, visibility, suppression and builder commands.
