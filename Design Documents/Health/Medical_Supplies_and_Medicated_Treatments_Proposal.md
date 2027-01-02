# Medical supplies and medicated treatments

**Proposal for bedside care.** A better dressing should affect the roll that treats the wound. A dressing that carries medicine should deliver one configured application when a clinician uses it. Keep the ordinary treatment commands.

## First bedside trial

Give a clinician three compatible dressings. Make the first ordinary, the second two stages better and the third equally good with a harmless test effect. Use `bind <patient>` on equivalent eligible wounds with only the intended example available. Inspect the roll difficulty, wound state, remaining uses and patient exposure. Repeat with all three available. A clinician should be able to choose a plain dressing without inadvertently administering medicine.

## Where the paths diverge

- [ITreatment](../../FutureMUDLibrary/GameItems/Interfaces/ITreatment.cs) exposes an adjustment, remaining uses, supported types and a parameterless `UseTreatment()`. [Binding](../../MudSharpCore/Effects/Concrete/Binding.cs), [Suturing](../../MudSharpCore/Effects/Concrete/Suturing.cs) and [TendingWounds](../../MudSharpCore/Effects/Concrete/TendingWounds.cs) can rank supplies by adjusted difficulty, then pass the raw wound difficulty to the check. [CleaningWounds](../../MudSharpCore/Effects/Concrete/CleaningWounds.cs) also rolls against the wound's difficulty for cleaning and antisepsis.
- [Wound care](Health_Medical_Interactions.md) already gives a supply other significance. In [SimpleOrganicWound](../../MudSharpCore/Health/Wounds/SimpleOrganicWound.cs), major failure at trauma control can return without using the item. Cleaning can use a charge even when it fails. Roll outcome alone cannot decide whether contact occurred.
- A [treatment](../../MudSharpCore/GameItems/Components/TreatmentGameItemComponent.cs) and a [topical](../../MudSharpCore/GameItems/Components/TopicalCreamGameItemComponent.cs) on the same object have independent balances. Either can delete the parent. Spending a dressing need not apply its topical. Applying some topical can leave a full bandaging use. A single-component lookup can also miss a second treatment on the same object.

## Resolve one action against one supply

1. At the actual bedside step recheck the operator, authority, proximity, accessible site, wound eligibility and selected supply. Keep `Impossible` ineligible. A favourable modifier cannot bypass a prerequisite or introduce a treatment type.
2. Compare usable supplies for this wound and type. Apply `GetTreatmentDifficulty` to the raw difficulty once for the chosen item and pass that result to the existing check. Keep bare-hand rules, operator modifiers and skill training in their existing owners. Re-evaluate for the next wound. Avoid a second bonus in the check framework.
3. Preserve each wound's decision to expend material. At that point pass patient, site, treatment type, operator and action identity to a shared consumption operation. A rejected attempt spends nothing. A failed attempt that actually applies material still exposes the patient. A discarded charge without contact spends stock only.
4. For an opted-in supply validate the configured route and recipient before changing the wound. Debit one charge, record the exposure for that use and resolve it through the [existing drug system](../Drugs/Drug_System_Design.md). The recipient can resist the effect. Lack of a visible benefit never refunds a valid application.
5. No prompt, preview or reservation spends a use. Store a disposition keyed to the action step and wound before callbacks or parent deletion can replay it. Persist the debit and exposure together or use a durable pending record with an idempotent recipient operation. A retry recovers the same result. Stop for reconciliation on ambiguous old state. A later wound gets its own identity.

Share this operation with [hospital care](Clinical_Practice_and_Institutional_Care_Proposal.md). Review surgery, fractures and mechanical repairs separately. Keep their existing rules outside these bedside actions. An automated reservation identifies a supply and confers no clinical authority.

## Builder choices and compatibility

The [treatment prototype](../../MudSharpCore/GameItems/Prototypes/TreatmentGameItemComponentProto.cs) already supports `treatment`, `stages`, `uses` and `refill`. Use one component with multiple types for alternative actions sharing a supply. If a packet should allow two independent actions, put two actual supplies in it.

Propose an optional treatment profile with a supported action, compatible contact effect and fixed allocation per use. A builder could link the test effect only to the Trauma action on a single-use dressing. Require deliberate selection or explicit service policy before choosing linked stock. On ambiguity present the clinician's ordinary view of the eligible items. Never reveal a hidden ingredient to distinguish them.

Reject links with an incompatible route, unlimited medicine, independent `apply` access to the same contents or a stack without per-unit accounting. A refill must consume compatible stock and respect the original capacity. Without a supported refill operation the empty case stays empty. Expose read-only capacity and remaining units to [commercial inspection](../Economy/Commercial_Goods_Acceptance_Requirements_Proposal.md) without triggering recognition rolls.

**Rollout decision.** Correct the roll separately from enabling medicine. Inventory existing positive and negative stage values first, particularly large bonuses. Give operators a comparison of old and new outcomes and a compatibility option during tuning. Preserve legacy component data, standalone creams, ordinary unlimited supplies and special-purpose carriers. Flag ambiguous combinations for [catalogue review](../Seeding/Medical_Catalogue_Corrections_Proposal.md). Never infer a dose from an existing pair of components.

## Acceptance

| Trial | Evidence required |
| --- | --- |
| Better, inferior and ordinary supplies, and bare hands | Actual difficulty for `bind`, `cleanwounds`, `suture` and `tend`, including an impossible wound, ties and an operator bonus |
| Trauma failure, failed cleaning, interruption and lost access | The wound decision, charge delta and exposure agree. No premature use or free second attempt |
| Two alternative types, two pieces, several wounds and the final use | Each intended action is reachable. No spent unit acts again |
| Plain topical, linked dressing and refillable kit | Partial application cannot drain linked stock. Save, copy, exchange and refill cannot duplicate medicine |
| Player and hospital working on one patient | One owner commits each action. Retry after debit, exposure or deletion cannot cause a second roll or dose |

Start with `MedicalRuntimeRegressionTests` and `ApothecaryRemedyTests`. For hospital selection and retries, run the `HospitalApothecary_` and `HospitalCombinedCare_` cases in [UnifiedEmploymentDispatchTests](../../MudSharpCore%20Unit%20Tests/Economy/Employment/HospitalCombinedCareTests.cs). Add real wound and reload cases alongside component tests. Return the authoring example, stage comparison, compatibility rules and a player transcript with the stock and exposure records. Update the health and item guides when the behaviour ships.
