# Pharmaceutical production and distillation

**Proposal for measured preparations.** Start with a craft that takes an approved liquid and fills a customer's own vial. Add variable recovery only for processes whose ingredients, losses and outputs the engine can account for. All examples use inert game materials and fictional markers.

## What builders can do now

A perfumer brings a small open vial and a measured supply to a workbench with a still and a heat source. A customer expects the same vessel back. Use the [craft builder workflow](../Builder%20Guides/Crafting_System_Builder_Workflows.md) with a simple vessel input, `craft set input 1 emptyliquid`, a measured liquid input, tagged tools and `craft set product add fillvessel`. Set the product to the matching vessel, liquid and volume. Give the vessel zero input quality weight. Put the vessel reservation before processing and the fill in the last phase.

[FillVesselProduct](../../MudSharpCore/Work/Crafts/Products/FillVesselProduct.cs) requires one matching open, portable, empty, non-stackable vessel with sufficient volume and weight capacity. The original vessel retains its ID, owner and quality. There is one success product and no failure product. Failure returns the empty vessel. Interruption keeps it reserved. Abandoning a personal batch returns the vessel and forfeits committed ingredients. A [liquid product](../../MudSharpCore/Work/Crafts/Products/LiquidProduct.cs) instead creates a new filled item. Choose the appropriate custody model deliberately.

The limits appear when inputs vary. [LiquidUseInput](../../MudSharpCore/Work/Crafts/Inputs/LiquidUseInput.cs) captures and persists the mixture removed. Ordinary [CountsAs](../../FutureMUDLibrary/Form/Material/LiquidMixture.cs) accepts a mixture when at least 95% qualifies. A fixed output constructs the authored liquid. No general rule transfers the reserved constituents into that output. This suits many existing recipes. A preparation promising known contents needs a stricter contract.

## First release — fixed preparations

Share a read-only composition check with [stage 3 of Commercial Goods Acceptance Requirements](../Economy/Commercial_Goods_Acceptance_Requirements_Proposal.md). Offer it on selected liquid inputs, with the existing match as the default. For example, a **proposed** `craft set input 2 composition exact` would require every liquid instance contributing to input 2 to be the named liquid. A later explicit allow-list could accept declared alternatives. Untested substitutes and unrecognised constituents fail strict selection. Keep recognition, visibility and eligibility as independent checks.

- Apply the same rule in candidate search, direct selection and reservation. Filter invalid sources before ranking them so an unsuitable large vessel cannot hide two suitable smaller ones. Evaluate actual selected portions across all contributing containers before withdrawing anything. Recheck after a selection changes. Do not aggregate several candidates to hide a disallowed constituent, compare display names, or discard amounts below a description threshold.
- Store the definition revision and the reserved mixture. On resume validate the reservation, without drawing from the original containers a second time. If the rule or referenced definition is missing, keep custody and provide a recoverable staff diagnostic. Show the player a neutral failure that discloses no hidden constituent.
- Keep recipe authoring responsible for the fixed transformation, including how much product each batch yields. Require a declared output limit and an explicit decision on residues. Until a variable process is supported, reject variable active inputs on a route promising transfer. A strict match cannot turn a fixed recipe into a general purification operation.
- Use ordinary crafts, knowledge gates and tools for this phase. A tag proves the presence of apparatus. A recipe that uses up fuel needs a consumable input or an existing measured fuel debit. Do not infer capacity or continuing heat from a tag.

**Pilot.** Author one batch of blue test water and an ordinary scented item that consumes a measured portion. Start with `craft preview` and `craft begin`, transfer the filled vial, use part of it in the second craft and return it for reuse. Repeat with a mixture just inside the ordinary matching threshold, a lookalike vessel, insufficient capacity, an interrupted phase and a restart. Keep the original recipe as a control.

## Later release — variable batches

Add a revisioned process definition only where the fixed route falls short. It names allowed inputs, the basis for each measured quantity, apparatus limits, a heat or fuel requirement, output fractions, residual material and the policy on interruption. Keep the working record with the active batch. Persist the actual reserved inputs, progress and last accounted interval, spent fuel, apparatus and vessel IDs, recorded outcome and any released output IDs.

| Quantity | Rule |
| --- | --- |
| Material | Balance each conserved quantity against captured input. Distinguish mass from volume and use defined conversions. Never add unlike units |
| Active content and impurities | Track each supported component independently through product, recoverable residue and explicit loss. Refuse an undefined route for protected constituents |
| Concentration | Derive from the remaining amount and current volume. A split allocates proportional content, including a deterministic rounding remainder. A merge sums the amounts before calculating a new concentration |
| Workmanship | Separate craft success, finish, physical yield and effect strength. A better container or higher finish cannot change a dose |
| Capacity | Validate vessel identity, custody, maximum volume and weight before release. Pause a blocked release without duplicating a partial product or silently discarding the remainder |

For a synthetic batch containing ten marker units, six in the product, three in the residue and one lost balances exactly. A recovery bonus can move part of the recoverable loss into the product within its approved limits. It cannot also leave that amount in waste or create more than ten units. If the promised strength would change, recover unmedicated material separately or limit the bonus. For medical products require an explicit strength rule and validate it again before release.

Use a separate process product for multiple outputs. Preserve the one-vessel guarantee of `fillvessel`. Freeze the outcome once, record release by batch and output, and resume outstanding releases only. Commit a stage before its completion callbacks. Never re-roll after reconnect or release a second vessel. If continuing unattended is later allowed, account elapsed time and available fuel once, stop at the earliest missing prerequisite, and use ordinary ownership and access checks for collection or authorised transfer.

### Trade Merits

[CraftSpecialisation](../../MudSharpCore/Work/Crafts/CraftSpecialisation.cs) and its [builder](../../MudSharpCore/RPG/Merits/CharacterMerits/CraftSpecialisationMerit.cs) currently restrict finish to cooked food and recovery to a measured single-input commodity case. Propose a bounded finish option for approved ordinary [simple products](../../MudSharpCore/Work/Crafts/Products/SimpleProduct.cs). It improves a successful, eligible output by one grade up to the configured ceiling, never downgrades better work, never stacks with itself and never improves the customer's vessel. Keep existing food rules and imitation behaviour intact. Support recovery on complex processes only after the conserved quantities above can be proven. Pin each rule to its intended craft revision and product.

## Acceptance and boundaries

Start with `LiquidProductTests`, [CraftInputPersistenceTests](../../MudSharpCore%20Unit%20Tests/Crafts/CraftInputPersistenceTests.cs) and [CraftSpecialisationTests](../../MudSharpCore%20Unit%20Tests/CraftSpecialisationTests.cs). Exercise independently purchased inputs, partial use, transfer, split and recombination, repeated cancellation, changed stock, failure with committed costs, interrupted release and reload. Compare per-constituent totals, container IDs, amounts, ownership and actual effects after consumption. Retain ordinary mixtures and unconfigured crafts as controls.

Return separate evidence for strict matching, bounded finish and any later process model. Publish the authoring limits with the supported commands. [Discovery](Experimental_Research_and_Discovery_Proposal.md) can unlock knowledge of a process. [Investigation](../Drugs/Hazardous_Preparations_Proposal.md) can report on a particular sample. Neither should synthesize its contents or alter the [effect system](../Drugs/Drug_System_Design.md).
