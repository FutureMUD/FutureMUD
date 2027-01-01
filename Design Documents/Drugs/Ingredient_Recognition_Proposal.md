# Recognising ingredients and preparations

**Proposed engine investigation · 1 January 2027.** Establish how builders can let trained observers recognise a few natural ingredients and their preparations, including fictional poisons, while other observers can still see, carry and exchange them. Prove the existing configuration path first. Implement a generic extension only for a gap demonstrated by the trial.

## What players should be able to do

Two characters inspect the same sample. One sees “a sprig with silver veins”. A character with the relevant knowledge sees “a silver-veined dusk sprig” and a short note explaining what they recognise. Either character can point to the sprig, put it in a bag or hand it over. Their views change immediately if they learn the relevant knowledge. Trading the sample does not transfer expertise.

A second knowledge can permit a character to make a preparation from the sample. A third character can recognise the finished preparation without knowing its recipe. Demonstrate those distinctions with inert test objects, a harmless coloured liquid and a test craft. No setting catalogue, real substances, production recipes or balance values belong in this work.

| Question | Owner |
| --- | --- |
| Can the observer identify this material or prepared product? | Authored appearance, character knowledge and an optional recognition predicate. |
| Can they gather a specimen? | Existing yield, outcome and gathering eligibility. |
| Can they see or attempt a recipe? | Craft list visibility, use permission, tools, inputs and skill requirements. |
| How well do they prepare or handle it? | The configured craft and handling checks. |
| What happens on exposure? | Existing item, liquid, [drug](Drug_System_Design.md) and resistance mechanics. |

A single knowledge need not answer every question. Do not create a universal skill, automatically grant recipes, confer resistance, identify every ingredient in a mixture or change anyone's existing check bindings.

## First prove the native path

1. **Choose the ordinary appearance first.** Use a neutral visible short, long and full description on a generic item prototype. Add a trained observer's conditional short and full description or addendum using [GameItemProto](../../MudSharpCore/GameItems/GameItemProto.cs). Have the Boolean character prog consult the character's effective knowledges or an authored skill threshold. Use a stable predicate. Repeated looks and keyword searches must not roll checks, improve skills or teach knowledge.
2. **Test what each viewer can actually target.** [GameItem.HowSeen and GetKeywordsFor](../../MudSharpCore/GameItems/GameItem.cs) use viewer-dependent descriptions, but skins, long overrides, material substitutions, components and contents have distinct paths. Verify first matching descriptions, full addenda, `look`, `evaluate`, inventory, room display, containers, giving and getting. Ensure each view includes a usable shared noun. Do not make identification depend on guessing an internal prototype name.
3. **Keep recipe access explicit.** Use [craft visibility and CanUseProg](../../MudSharpCore/Work/Crafts/Craft.cs) independently of appearance. Verify the list, direct use by name or ID, missing-input messages and failure reasons. [CraftAnalysis](../../MudSharpCore/Work/Crafts/CraftAnalysis.cs) reports possible known recipes for an output and has its own eligibility checks. Preserve that meaning of `analyse`. It should neither teach a recipe nor become a general chemical identification command.
4. **Verify the handoff to existing effects.** Use the [drug builder guide](../Builder%20Guides/Drug_Builder_Guide.md) and [craft runtime](../Crafting/Crafting_System_Runtime_and_Extensibility.md) to trace a configured preparation from successful craft to its ordinary item or liquid representation. Establish which handling check and failure path the existing engine uses. Confirm an observer's different wording cannot change composition, potency, spoilage, consumption or the result of an exposure. Use existing automated fixtures for effect and resistance behaviour.

If those cases meet the intended presentation with existing tools, return a tested builder pattern and its limits. An implementation thread can finish without adding a new recognition subsystem.

## Where existing descriptions may be insufficient

### Requests for a particular gatherable result

[ResolveSpecificForagable](../../MudSharpCore/Commands/Modules/GameModule.cs) currently matches numeric IDs, result, prototype, material and tag names and can list ambiguous candidates with IDs. [CanForage](../../MudSharpCore/Work/Foraging/Foragable.cs) checks the outcome and optional eligibility prog separately. A gate applied only after matching cannot govern what those candidate messages reveal.

Test a generic result request and a specific request with two similar candidates. Prefer neutral authored result names where sufficient. If the builder needs different searchable labels, confine any change to opted-in results. Match and disambiguate by the requesting character's visible terms. A hidden name or guessed internal ID must not confirm a protected identity. Keep generic gathering of unknown samples possible and keep the normal eligibility check authoritative. Do not roll a harvest, consume a yield or construct temporary live items merely to list matches. No change to resource ecology, depletion or regional setup is required.

### Prepared liquids

[LiquidMixture](../../FutureMUDLibrary/Form/Material/LiquidMixture.cs) builds descriptions from liquid instances without an observer. The [container component](../../MudSharpCore/GameItems/Components/LiquidContainerGameItemComponent.cs) can therefore expose text independently of the vessel's description. Cover an opened container, a transfer to another vessel and a mixture. A special label on the original bottle cannot follow its contents.

First test a neutral liquid description with an authored trained detail. If that fails, propose the smallest viewer-aware rendering path for opted-in liquid definitions. Keep the identity on the underlying definition and pass the viewer through relevant player-facing calls. Preserve ordinary colour, volume, proportions, component selection and physical characteristics. Keep existing defaults for unconfigured liquids and internal computation. Never cache a viewer's result on a shared mixture. An opaque container must remain opaque.

## Constraints on any extension

- Use the narrowest owner of the missing behaviour. Reuse ordered extra descriptions, knowledge and permission progs where possible. A recognition predicate is distinct from permission to possess, use or administer the item.
- Require explicit opt-in with a useful ordinary description. With no eligible viewer, suppressed knowledge, missing references or a failed predicate, use that ordinary appearance. Keep existing builder diagnostics and authoritative identities available to authorised staff. A bad reference must not reveal privileged wording or disable unrelated items.
- Apply the same decision to matching and presentation on the supported surfaces. List any other surfaces that still disclose identity, including shops, craft hints and effects, before describing the feature as concealment. Do not promise perfect secrecy or silently redesign appraisal, trade, magic, law, medical diagnosis or player-authored labels.
- Preserve revisions, clones, reload and stock behaviour. If extra persisted data is genuinely required, set out the owner, compatibility defaults, migration and recovery before widening the work. Keep game-specific grants, names and policy outside the engine.

## Acceptance and return

Use two observers, an observer with recipe access only and an ordinary unconfigured control. Include knowledge gained and lost, repeated viewing in alternating order, an unavailable predicate, deliberate lookups by ID, ambiguous candidates, splitting and merging equivalent stacks, passing a sample, pouring, restart and an unauthorised recipe attempt. Verify unchanged physical quantities, targeting, visibility, actual recipe gates and independent effect checks. Distinguish observer knowledge from labels deliberately written on the vessel.

Start with [item description tests](../../MudSharpCore%20Unit%20Tests/GameItemDescriptionOverrideTests.cs), [craft access tests](../../MudSharpCore%20Unit%20Tests/Crafts/CraftAccessTests.cs) and [forage audit tests](../../MudSharpCore%20Unit%20Tests/Commands/ForageAuditTests.cs). Add observer-specific regressions only where needed. Return a table of observed outputs and allowed actions, a minimal builder recipe for configuration, any engine changes, the tests actually run and remaining limitations. Update the relevant [item](../Items/Item_System_Overview.md), [foraging](../Builder%20Guides/Foraging_and_Renewable_Harvesting_Builder_Guide.md) or drug documentation for delivered behaviour.
