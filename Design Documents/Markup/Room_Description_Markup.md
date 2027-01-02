# Room Description Markup

## Scope

This document describes the inline markup language used in room descriptions as implemented by:

- `MudSharpCore/Construction/RoomDescription.cs`
- `MudSharpCore/Construction/RoomProgMarkup.cs`
- `MudSharpCore/Construction/RoomProgExecution.cs`
- `FutureMUDLibrary/Framework/StringUtilities.cs`
- `MudSharpCore/Commands/Modules/RoomBuilderModule.cs`

It covers the text builders can place directly into room names and descriptions. It does not cover character description markup or emote markup.

## Where This Markup Runs

`Room.SubstituteDescriptionVariables` recognises top-level `prog` blocks in authored overlay source. Both the room name and description use the same rules. Ordinary text around the blocks, or the entire field when there are no blocks, follows this order.

1. `environment{...}` weather/light/time substitution
2. ANSI colour substitution
3. `@shop`
4. `check{trait,minvalue}{pass}{fail}`
5. `writing{language,script,...}{readable}{unreadable}`

The renderer joins those spans with each selected result. Inserted text such as a shop name cannot introduce a new prog call. Public rendering uses the existing alternate text for trait and writing blocks.

## Supported Markup

### `prog{Condition}{when true}{when false}`

Put a block anywhere in the overlay name or description, even immediately after a word. The third group is optional. The following two source fields can produce **The Old Crossing (Heron's Ford)** and **A granite pier stands in the shallows. First charted by Mara.**

```text
The Old Crossingprog{RoomHasCustomName}{@RoomCustomName}
A granite pier stands in the shallows.prog{RoomHasBeenDiscovered}{@RoomDiscoveryTagline}
```

- The condition returns scalar Boolean. Its parameters must be exactly `(Location)` or `(Location, Character)`, in that order. The location is the room being described, including a distant landmark. The character is the reader. Public output such as Discord passes a null character, so test `isnull(@reader)` before using the reader.
- Each branch independently holds literal prose or a whole `@TextProg` reference. The text prog must return scalar Text and match the condition's parameters. The example progs supply their own leading spaces, parentheses and punctuation. An empty string is a valid result.
- Only the first character of a branch has special meaning. `@@north` displays `@north`, `meet @ noon` is prose and `@shop` inside a branch means a prog called `shop`. Use `@@shop` for the literal word or place `@shop` outside the block for the existing shop substitution.
- The `prog` keyword and prog names ignore case. Only identifiers are trimmed. Keep the groups flat, adjacent and balanced. Put multiple independent blocks side by side. Neither literal branches nor returned text are interpreted as another directive, colour code or command.
- Each occurrence tests its condition once and runs only the chosen branch. Missing, ambiguous, incompatible, uncompiled, failing or null conditions select false. With an absent or empty false branch the occurrence contributes nothing. If the condition has no usable signature, a unique supported false text prog can still run.
- A broken or null selected text reference displays exactly `**Invalid Text**`. An invalid unselected branch has no effect at render time. The editor checks both branches before saving. Fix a reference or recompile the prog to change the next rendering without resaving the overlay.

Use trusted, read-only progs. Read registers or other facts set by gameplay elsewhere. The engine rejects unsupported operations, including register writes and commands, even in helpers. See the [display restrictions](../Core/FutureProg_Execution_Runtime.md#room-display-progs). Keep each field to 32 blocks or fewer and each text result to 8,192 characters or fewer. A recursive display fails the affected call. Repeated errors for the same room, field and reference are reported to staff at most once a minute.

For an end-to-end example see [building a conditional room](../Builder%20Guides/Room_Building_Builder_Guide.md#conditional-room-text).

### `environment{conditions=text}...{fallback}`

This is the weather/light/time/season selector implemented in `RoomDescription.cs`.

Form:

```text
environment{qualifiers=text}{qualifiers=text}...{fallback}
```

Current runtime supports:

- up to 8 conditional branches
- one optional fallback branch with no `=` inside it
- comma-separated qualifier lists inside each conditional branch

All qualifiers in a branch must match. The first matching branch wins. Spaces around a comma are optional.

Example:

```text
environment{night,dim=Moonlight leaks through the broken roof.}{rain=Rain drips steadily from the beams.}{The roof above is broken in several places.}
```

#### Time Qualifiers

Supported time keywords:

- `day`
- `night`
- `morning`
- `afternoon`
- `dusk`
- `dawn`
- `notnight`

`day` currently means morning or afternoon.

#### Season Qualifiers

Season qualifiers match the internal season name or season group of the zone's weather controller. Names such as `temperate_mid_autumn` and groups such as `leaf-fall` are valid. A separate area or terrain controller may supply the room's weather while its season qualifier still follows the zone.

#### Precipitation Qualifiers

Supported precipitation words are the strings recognised by `PrecipitationFromString`, including:

- `parched`
- `dry`
- `humid`
- `lightrain` / `lrain`
- `rain`
- `heavyrain` / `hrain`
- `torrentialrain` / `torrential` / `torrent` / `train`
- `lightsnow` / `lsnow`
- `snow`
- `heavysnow` / `hsnow`
- `blizzard`
- `sleet`

#### Recent Precipitation

Prefix a precipitation qualifier with `*` to check recent maximum precipitation instead of the current weather event.

Example:

```text
environment{*rain=Everything here still glistens with recent rain.}
```

Current runtime treats this as `highest recent precipitation >= requested level`.

#### Wind

Use `wind:<level>` for the current weather event's wind. For example, `environment{>wind:strongwind=Canvas snaps against the mast.}{wind:breeze=The pennant stirs.}{The pennant hangs slack.}` reads from strongest to weakest. The ordered levels are `none`, `still`, `occasionalbreeze`, `breeze`, `wind`, `strongwind`, `galewind`, `hurricanewind` and `maelstromwind`. A room without a current weather event matches none of the positive wind conditions. The usual `!`, inclusive `>` and exclusive `<` operators work with wind.

#### Negation

Prefix any qualifier with `!` to negate it.

Examples:

```text
environment{!night=Sunlight still reaches the far wall.}
environment{!rain,!snow=The courtyard remains dry.}
```

#### Threshold Checks

Prefix light or precipitation qualifiers with `>` or `<`.

Current runtime semantics are:

- `>qualifier` means `>=` the threshold
- `<qualifier` means `<` the threshold

This applies to:

- precipitation levels
- wind levels
- light descriptions resolved through the light model

Examples:

```text
environment{>dim=Only the broadest outlines can be made out.}
environment{<bright=The corners remain in shadow.}
environment{>rain=Water runs in thin rivulets along the floor.}
```

#### Light Qualifiers

Light text is matched through the current light model, not through a hardcoded list inside `RoomDescription.cs`.

In other words:

- the qualifier strings must match the light model's description names
- `>` and `<` compare against the minimum illumination threshold for that named description

Builder help currently prints the common stock list, but runtime truth comes from the active light model.

### `writing{language,script,...}{readable}{unreadable}`

This is the written-language markup implemented by `StringUtilities.SubstituteWrittenLanguage`.

Form:

```text
writing{language,script,skill=...,style=...,colour=...}{text if readable}{text if unreadable}
```

Language and script can be supplied by:

- numeric id
- name

Recognised attributes are:

- `skill`
- `style`
- `colour`
- `color`

Examples:

```text
writing{english,latin}{The label reads "Poison."}{something written in a familiar script}
writing{english,latin,skill=45,style=block,colour=red}{Danger: Do not drink}{a red warning label}
```

#### Runtime Behaviour

Current behaviour is:

- if the viewer has no language interface, the readable text is returned
- if the language or script entry is malformed or unknown, the readable text is returned
- if the viewer knows both the language and the script and meets the required skill, the readable text is shown
- if the viewer knows the script but not the language, the unreadable text is shown
- if the viewer knows the language and script but lacks the required skill, the unreadable text is shown
- if the alternate text is omitted, the engine uses `DefaultAlternateTextValue`

#### `skill` and `minskill`

Current runtime now supports both attribute names:

- `skill`
- `minskill`

They are treated as aliases and feed the same required-skill threshold.

So both of these work:

```text
writing{english,latin,skill=45}{readable text}{fallback text}
writing{english,latin,minskill=45}{readable text}{fallback text}
```

#### Attribute Operators

The attribute regex allows operators such as `=`, `>`, and `<`, but current implementation only reads the numeric or named value and ignores the operator itself.

So:

- `skill=45`
- `skill>45`
- `skill<45`

all currently end up behaving as though the value is simply `45`.

That is runtime truth, even though it is easy to assume otherwise from the syntax.

### `check{trait,minvalue}{pass}{fail}`

This is the trait-check markup implemented by `StringUtilities.SubstituteCheckTrait`.

Form:

```text
check{trait,minvalue}{text if trait >= value}{text if trait < value}
```

`trait` can be supplied by id or name.

Current runtime behaviour:

- if the viewer does not expose traits, the pass text is returned
- if the trait cannot be found, the pass text is returned
- if the difficulty value cannot be parsed, the pass text is returned
- if the viewer's trait value is `>= minvalue`, the pass text is returned
- otherwise the fail text is returned
- if the fail text is omitted or empty, the failed branch becomes blank

Example:

```text
check{appraisal,35}{You notice the maker's stamp worked into the metal.}{At a glance it looks ordinary.}
```

### `@shop`

`@shop` is a simple literal replacement inside `SubstituteDescriptionVariables`.

Current behaviour:

- if `Room.Shop` is set, it substitutes the shop name
- otherwise it substitutes `An Empty Shop`

Important nuance:

- this inline replacement only checks `Room.Shop`
- later room-description notices also detect shop stalls and other coded room services

So `@shop` and the later "A shop is here..." notice do not use exactly the same detection path.

## Full Room Description Render Order

`RoomFullDescription` builds the visible room output in this order:

1. room short name, already passed through the markup pipeline
2. admin info line for administrators, otherwise a blank spacer line
3. exits
4. processed builder-authored room description text
5. coded illumination, weather addenda, and `IDescriptionAdditionEffect` text
6. coded notices for shop, bank, auction house, property, jobs, estate, and morgue functions
7. trial notice, if applicable

After that broader look output continues elsewhere with characters and items rendered through their own long descriptions.

That means:

- builder-authored room markup controls the room's own name and prose block
- engine-appended notices are a separate later layer
- character and item long descriptions, including pmote/omote influenced output, are not part of the room-markup system itself

## Weather and Light Addenda Versus Builder Text

The base builder-authored room description is processed first. Illumination text, weather addenda, and description-addition effects are appended after that.

Depending on account settings:

- coded additions may appear inline on the same paragraph
- or they may be emitted on fresh lines

So when you are writing a room description, do not assume your text is the final paragraph in the rendered output.

## Examples

### Time and Weather

```text
environment{dawn=Thin gold light spills through the eastern shutters.}{night=The room lies in soft darkness, broken only by starlight.}{The shutters are half-open.}
```

### Literacy and Script

```text
A brass plaque reads writing{english,latin,skill=30}{Property of the Guild Archive}{writing you cannot quite decipher}.
```

### Trait-Gated Detail

```text
check{forensics,55}{You spot a faint brown smear near the skirting board.}{}
```

### Shop Name

```text
The painted board above the door reads @shop.
```

## Practical Guidance

Stand in the room and use `room preview time dusk wind galewind rain dry recentrain rain` to render the selected overlay's name and body once. You can also supply `season <id|internal name>` and `light <lux|band>`. Quote multiword values. Omitted factors retain their live values. Previewing leaves the world and other observers untouched. See the [ferry landing examples](../Builder%20Guides/Time_Skies_and_Weather_Builder_Guide.md#preview-the-ferry-landing-in-different-conditions).

- Use `environment` for genuinely dynamic environmental prose, not for every sentence.
- Use `writing` when the text should be readable only to the right viewers; keep the alternate text natural enough that it still reads well in context.
- Use `check` for small observational details, not for major information gates that should be handled by separate mechanics.
- Prefer short, robust fallback text. Rooms should still read well when none of the specialised branches trigger.
- `skill` and `minskill` are both accepted for written-language thresholds.
