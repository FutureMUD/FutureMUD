# Conditional FutureProg text in room names and descriptions

**Implemented · 1 January 2027.** A builder can change a fragment of a room title or description according to the room and the observing character. A landmark can acquire a customary name and a credit line without editing its overlay each time the underlying information changes. See the [markup reference](Room_Description_Markup.md) and [worked example](../Builder%20Guides/Room_Building_Builder_Guide.md#conditional-room-text).

## Builder contract

Use the same grammar in both fields. The third group is optional. Both result groups independently accept literal text or a call to a text prog.

```text
prog{Condition}{when true}
prog{Condition}{@TrueText}
prog{Condition}{when true}{when false}
prog{Condition}{@TrueText}{when false}
prog{Condition}{when true}{@FalseText}
prog{Condition}{@TrueText}{@FalseText}
```

For example, a builder stores these two fields on an overlay.

```text
The Old Crossingprog{RoomHasCustomName}{@RoomCustomName}
A granite pier stands in the shallows.prog{RoomHasBeenDiscovered}{@RoomDiscoveryTagline}
```

| Stored state | Visible name | Visible description |
| --- | --- | --- |
| Neither fact recorded | The Old Crossing | A granite pier stands in the shallows. |
| Discovery recorded | The Old Crossing | A granite pier stands in the shallows. First charted by Mara. |
| Discovery and name recorded | The Old Crossing (Heron's Ford) | A granite pier stands in the shallows. First charted by Mara. |

Here `RoomCustomName` returns ` (Heron's Ford)` including the leading space. `RoomDiscoveryTagline` supplies its own leading space and punctuation. Changing the name must be visible on the next rendering. A builder who wants a complete replacement can write `prog{RoomHasCustomName}{@RoomCustomName}{The Old Crossing}` and have the text prog return the whole title.

A viewer-dependent example is `prog{CanReadSeal}{@SealInscription}{A worn seal closes the door.}`. Both progs take the displayed room and the reader. Looking at a distant landmark must pass that landmark's room, even when the reader is elsewhere.

## Resolution and failure behaviour

1. Recognise `prog{` case-insensitively anywhere, including directly after a word. Resolve named FutureProgs case-insensitively. Trim identifiers only. Retain literal spaces, newlines and punctuation. An omitted or empty false group expands to nothing.
2. Require a scalar Boolean condition with exactly `(Location)` or `(Location, Character)`, in that order. Location is the FutureProg type for a room. Require scalar Text for a referenced branch with the same ordered parameters as the condition. Reject ambiguous matches, unrelated types, catch-all signatures and implicit truth or text conversions.
3. Only a leading `@` in the result group denotes a whole text prog reference. An ordinary embedded `@` is prose. Reserve `@@` at the start for a literal leading `@`. Keep existing `@shop` outside the construct working. Explain the distinction in builder help.
4. Evaluate the condition once per occurrence, then evaluate **only the selected branch**. A missing, incompatible, uncompiled, throwing, unsuccessful or null condition means false. If the condition no longer has a usable signature, a false text reference may still run if it resolves unambiguously to one of the two supported signatures. A missing condition must not prevent an authored fallback from working.
5. A selected text reference that is missing, ambiguous, incompatible, uncompiled, unsuccessful, throwing or null emits the exact plain characters `**Invalid Text**`. An intentional empty string is valid. Neither an error nor an empty value selects the other branch. An invalid unselected branch cannot spoil a valid rendering.

```text
**Invalid Text**
```

Preserve the current [FutureProg execution semantics](../Core/FutureProg_Execution_Runtime.md). Use status-aware execution such as [ExecuteWithStatus](../../MudSharpCore/FutureProg/FutureProg.cs) and handle thrown failures at the rendering boundary. Never accidentally accept stale compiled code or a previous viewer's value. With no character, use the room-only form normally and supply a null character to the two-argument form. Document that viewer-dependent predicates must handle null safely. Never substitute an administrator or an unrelated live character.

For example, given `prog{SealIntact}{@ReadSeal}{@BrokenSeal}`, an invalid `SealIntact` should still display the result of a valid `BrokenSeal`. If `BrokenSeal` also fails, show `**Invalid Text**`. With the shorter `prog{SealIntact}{@ReadSeal}`, a broken condition contributes nothing and never calls `ReadSeal`.

## Implementation boundaries

- Extend [Room.SubstituteDescriptionVariables](../../MudSharpCore/Construction/RoomDescription.cs). Share evaluation across short names, full prose, `room preview`, processed landmark details and public rendering. Honour the existing visibility decision, chosen overlay, terrain layer, plane and preview conditions. Weather overrides govern the existing environment markup. A prog querying the world sees live state.
- Preserve the ordering and output of [existing room markup](Room_Description_Markup.md) for unmodified input. A practical first version supports multiple adjacent top-level occurrences alongside `environment`, colours, `@shop`, `check` and `writing`. Define flat groups for this version and diagnose nested or unbalanced groups in the editor. Never run a partial reference. Leave malformed legacy source recoverable without swallowing the remainder of the room. Avoid a parser that scans every rendered name repeatedly.
- Treat returned names and lines as display data. Do not parse generated text as new room directives, formatting instructions or commands. Keep existing output safety and channel escaping. Guard direct and indirect recursion if a prog requests the room's rendered name. Bound work and report the offending reference without revealing code to players.
- In [RoomBuilderModule](../../MudSharpCore/Commands/Modules/RoomBuilderModule.cs), protect markup from `RoomEditName` title casing. Preserve ordinary title casing outside tokens. Validate both branches without executing them, respect existing [builder prog access](../../MudSharpCore/FutureProg/ProgLookupFromBuilderInput.cs), and explain the expected signature, field and faulty reference. Retain the previous field on rejected input. Cover builder help, editor submission, overlay clone, preview and reload. Avoid persisting evaluated output.
- Use trusted, side-effect-free display progs. Ordinary FutureProg can mutate state. Rendering, listing and previewing must never be the point at which discovery, reward or naming is granted. Keep existing inspection and permission guards. If an ordinary content author can introduce unauthorised calls through a template or import, close that path before enabling markup there. Rate-limit repeated staff diagnostics by room, field and reference.
- In [LANDMARKS](../../MudSharpCore/Commands/Modules/GameModule.cs), filter candidates by existing visibility and sphere first. Match exact, prefix and substring against the viewer's rendered plain title in that order. Reuse each rendered title within the command. Both “Old Crossing” and “Heron's Ford” should find the combined title. A false branch, hidden name or prog identifier must not become a search key. Keep raw `Room.Name`, IDs, stable builder references and source exports intact.
- Preserve [Discord visibility](../../MudSharpCore/Effects/Concrete/LandmarkEffect.cs) and [public descriptions](../../MudSharpCore/Discord/DiscordRemoteReports.cs), including existing public alternatives for trait and writing markup. An inline condition controls prose only. It never admits a hidden landmark or replaces its applicability prog.

### Visibility regression to cover

The former nullable applicability call followed by `!= false` treated a lost reference like an intentionally unrestricted landmark. [Effect](../../MudSharpCore/Effects/Effect.cs) retains the saved prog ID. Distinguish an unconfigured filter (ID zero) from a configured filter that cannot resolve or execute. In the latter case omit the entry from player `landmarks`, lookup and `who` meeting-place output **before** evaluating its name. Keep authorised staff inspection available. Cover both states after reload and verify that repairing the filter restores the entry. This correction is confined to landmark visibility. An invalid inline condition on an otherwise visible room still selects its false branch.

No new landmark alias field, discovery table, knowledge grant, input hook, naming policy or game-specific prog is required. The caller owns the facts and the language of both branches.

## Acceptance and return

Extend [environmental narration](../../MudSharpCore%20Unit%20Tests/EnvironmentalNarrationTests.cs), [landmark](../../MudSharpCore%20Unit%20Tests/LandmarkEffectTests.cs) and [Discord](../../MudSharpCore%20Unit%20Tests/DiscordRemoteServiceTests.cs) coverage as appropriate.

- Exercise all four literal and prog pairs for both signatures and both outcomes. Include omitted and empty branches, adjacent tokens, case, punctuation, an escaped leading `@` and an unselected text prog that would fail if invoked.
- Change, rename, break and repair a referenced prog after saving the room. Test a mismatched signature, a null result, recursion and generated text containing another directive. Verify exact fallback output and isolation of neighbouring prose.
- Alternate two readers and a public caller. Verify different names and search results, denied landmarks, no raw-source matching, no disclosure through preview or Discord, and no cross-viewer cache. Check ordinary markup output with no `prog` tokens.
- Demonstrate the example through ordinary room building, preview, `look`, `landmarks`, name lookup and restart. Return the tested source strings, signatures, changed code paths, evidence and any limitations. Update the [markup reference](Room_Description_Markup.md) and [room building guide](../Builder%20Guides/Room_Building_Builder_Guide.md) when implemented.
