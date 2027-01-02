# Commercial acceptance of consumables

**Proposal for shops, orders and contracts.** Let a buyer specify what counts as one acceptable unit. A repair shop may purchase half-used kits. A clinic may require a full kit or a closed bottle containing a stated volume of a particular preparation. Keep both arrangements possible without changing ordinary trade.

## A purchase to reproduce

Set up an item line for a ten-use kit. Fund a trading shop, set its buying limit above usable stock and give the seller an unused kit, a nine-use kit and an exhausted refillable case. Keep condition and workmanship equal. With a full-stock requirement, `list buying` should show the rule and `sell <item>` should pay only for the first. Repeat with an order, two matching bottles containing different liquids, and a jar used after the original offer.

Today's [IsWholeForTrade](../../FutureMUDLibrary/GameItems/Interfaces/IPerishable.cs) checks condition, damage and remaining edible portions. A partly applied cream and an empty refillable treatment can satisfy that predicate. This observation alone cannot establish a successful sale. [Shops](../../MudSharpCore/Economy/Shops/Shop.cs) also check the line, eligibility, condition, price, funds and any configured [freshness requirement](../../FutureMUDLibrary/Economy/MerchandiseFreshnessPolicy.cs). [Contract handover](../../MudSharpCore/Economy/Commerce/CommercialBoard.Handover.cs) checks distinct goods, custody and suitability. [Measure](../../MudSharpCore/Economy/Commerce/CommercialBoard.cs) counts items or commodity weight. Two qualifying bottles still count as two items regardless of what is inside.

## What the buyer specifies

Add an optional contents requirement alongside existing receipt and sale freshness terms. Give it a read-only assessment that accepts an actual item and returns satisfaction, failure or insufficient evidence, with a staff diagnostic and a separate player-safe explanation. Preserve the current whole-item rules. A rule allowing eight uses relaxes only the charge requirement, never ownership, existing condition or food integrity.

| Term | Interpretation per offered unit |
| --- | --- |
| Treatment | Full finite capacity or at least a stated integer of compatible uses. An unlimited or unmeasurable source cannot stand in for a finite kit |
| Topical | Full original supply or at least the requested amount in engine mass units. Use the authoritative remaining amount on the item |
| Liquid | Approved liquid identity and composition, with exact or minimum volume. A full vessel of the wrong liquid fails |
| Closure | Require a closed vessel only where specified. A reclosed bottle can satisfy closure. An unbroken seal requires independently verifiable tamper state |
| Combination | Every required property must hold for the same unit. Two half-filled bottles cannot discharge an order for one full bottle |

Do not confuse a product seal with protected civil custody. An exhibit held by an authority cannot be marketed simply because its seal is intact. Run the existing ownership and custody checks first.

Use read-only component capabilities in the shared library. [ITreatment](../../FutureMUDLibrary/GameItems/Interfaces/ITreatment.cs) now exposes remaining uses, maximum capacity and whether the stock can be verified for [commercial inspection](../Health/Medical_Supplies_and_Medicated_Treatments.md#stock-and-existing-items). [IApply](../../FutureMUDLibrary/GameItems/Interfaces/IApply.cs) exposes application behaviour. Add capacity and remaining-amount reporting where missing. Avoid downcasts to a named component or an implicit call to a mutating use method. A missing capability, invalid maximum, ambiguous charge pools, negative or non-finite values or unsupported stack is a refusal for a strict line. Use native units and a documented rounding tolerance solely for representation noise. Compare each item individually before adding quantities.

Use one content comparison shared with [strict craft inputs](../Crafting/Pharmaceutical_Production_and_Distillation_Proposal.md). Check actual liquid instances, including small constituents absent from the ordinary display. Keep the general [CountsAs](../../FutureMUDLibrary/Form/Material/LiquidMixture.cs) convention for ordinary uses. Matching the vessel, label, apparent tag or colour is insufficient. The initial implementation should defer seal guarantees where no carrier can persist and invalidate them. It must refuse an unsupported promise at configuration.

## Builder and player workflow

Proposed syntax follows the existing [merchandise](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md) and [contract](../Builder%20Guides/Commercial_Contracts_Builder_Guide.md) editors. These examples are separate configurations.

```text
shop merch set contents buy treatment full
shop merch set contents sell treatment minimum 8
commission set 21 contents liquid "blue test water" exact 30ml
agreement set 7 contents closed on
shop merch set contents buy off
```

Validate combinations against the product and show the resulting promise before saving. Display applicable terms in previews, buying lists, drafts, agreements and accepted work. Resolve identities once and store stable references in a versioned optional value. Existing rows and saved jobs with no requirement retain their behaviour. Preserve the distinction between a missing rule and a configured reference that later becomes invalid. Block the latter with an actionable staff diagnostic.

## From offer to settlement

1. Snapshot the accepted order in [CommercialTerms](../../MudSharpCore/Economy/Commerce/CommercialTerms.cs) or [public supply](../../MudSharpCore/Economy/Employment/PublicSupply.cs) provenance, as for freshness. Carry it into employee fallback and each issued agreement call. Conjoin applicable terms. Reject incompatible required identities or amounts at issue. Future edits cannot silently rewrite signed terms. If current receiving policy prevents intake, hold the funded delivery for explicit reconciliation.
2. Filter the actual source lot before reservation or purchase. Re-evaluate the same item IDs, amounts, custody and contents immediately before final handover and payment, including after restart. Preserve the existing checks for altered stacks, duplicate IDs, ineligible property, capacity and exact settlement. No partial acceptance of a multi-item lot unless existing terms permit it.
3. On failure an independent retains the goods and receives no money. A funded courier keeps the principal's property in its governed return path. Preserve `commission return` and settlement of losses without paying the delivery fee or releasing a second budget. A rejected return to ordinary display must still be possible into protected custody for reconciliation.
4. On success move goods and settle once. Persist the committed receipt with the order identity so retry cannot transfer or pay twice. Keep sales, purchase funds, tax, change and stock counters consistent. Verify rejection after a price quote and recovery following an interrupted handover.
5. Distinguish physical inventory, usable stock and stock eligible for sale. Reuse [PerishableStock](../../MudSharpCore/Economy/PerishableStock.cs) and [purchase capacity](../../MudSharpCore/Economy/Shops/Shop.Buying.cs) accounting. Count incoming commitments once. A spent kit on a shelf cannot mask a real supply deficit. A kit validly received and later used in service is governed by the use policy, without retroactively cancelling its purchase.

A guaranteed product is an explicit institutional promise. Give an unauthorised seller a neutral refusal such as “This lot does not meet the order.” Even a neutral refusal can disclose a hidden fact if acceptance depends on it. Treat an unrestricted offer as a public yes-or-no test. If that would spoil the design, restrict inspection to authorised suppliers or require a separate attestation. Never enumerate hidden constituents or grant knowledge through a price enquiry. Where deception is intended, keep a separate [appraisal policy](../Builder%20Guides/Commercial_Appraisal_Builder_Guide.md) or request [documented evidence](../Drugs/Hazardous_Preparations_Proposal.md). No change to default inspection or legal guilt follows from this proposal.

## Delivery and acceptance

First ship full-use treatment and topical rules for direct shop purchases. Extend the same assessment to sale, stock demand, contracts, public supply and employee fallback. Add liquid rules with the shared comparator. Keep arbitrary bulk liquid trading and new pricing models outside this work.

Extend [CommercialContractTests](../../MudSharpCore%20Unit%20Tests/Economy/Commerce/CommercialContractTests.cs), the `CommissionPurchase_` cases in [ShopTests](../../MudSharpCore%20Unit%20Tests/Economy/Commerce/CommercialStockTests.cs) and the `ShopStockOrder_` cases in [UnifiedEmploymentDispatchTests](../../MudSharpCore%20Unit%20Tests/Economy/Employment/ShopStockSourcingTests.cs). Test full, below-threshold, exhausted, mixed, opened, substituted, damaged and legacy items. Include substitution after reservation, a conflicting policy, bad saved data, failed change-making, funded return, replay and two suppliers competing for one place. Return a builder setup and a transaction trace showing the exact objects, owners, balances, stock, journal and payment count before and after a restart.
