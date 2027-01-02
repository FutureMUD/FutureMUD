# Medical catalogue corrections for ItemSeeder

**Proposal for the generic catalogue.** A craft should use the tools and materials needed for the object it describes, and the finished object should support the advertised action. Prove that contract from the authored definition through a player using the result. Preserve each world's catalogue selection, local changes and existing possessions.

## Implemented catalogue and upgrade procedure

The typed batches under [Catalogue/Assemblies](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies) own the stock. Recipes02, 04, 07, 16 and 18 mark the affected crafts with `MedicalSupply`. The original 45 Infirmary Stores keys remain, within a review set of 177 crafts and 106 changed item definitions. Authored03, Historical05 and Medical supply the affected physical items and apparatus. Stable keys can preserve an old craft or kit name even when the player-facing name changes.

| Product | What a player gets |
| --- | --- |
| Dense wool pressure compress | Cut wool with shears and fold it into a pad. The compress has one Tend use. |
| Field and monastic packets | Choose Trauma or Tend for the field packet, Trauma or Clean for the monastic packet. Both choices draw on one use. Field packets consume clean linen dressing stock. |
| Honey, aloe and rose preparations | Use the named ingredients. Distil rose and water with a heated still for the compress. Apply topical stock separately from ordinary wound treatment. |
| Antiquity oral remedies | Press the specific prepared plant stock into one bolus and wrap it in linen. Swallow it as a solid dose. Old keys mentioning vials, brews or tea are retained for ownership. |
| Wrapped chamomile | Dry and weigh the plant, then wrap in paper. The packet is stock for storage or sale. It does not unpack into the full mass of fresh plant. |
| Cases, chests and rolls | Manufacture empty storage, then use `put` to stock it with real supplies. A suture needle used as a tool remains available. The container reports its current contents when examined. Its fixed description should describe the case without claiming it is empty. |
| Pot, vial and flask | A packaged topical consumes an empty vessel as casing. Drinkable recipes using `FillVessel` fill the original empty vessel on success. Existing prefilled stock keeps its prototype. Smokeable preparations act through smoking. A burner requires compatible fuel. Room prose grants no dose. |
| Padded splint | Wear on one forearm or shin. Each `Support_<location>` profile selects one Humanoid wear location. The engine checks the bones covered there. Arm slings, leg braces, neck supports and finger splints have narrower choices. Veterinary props and trusses have no generic fracture effect. |

### Preview and reconcile

Run the built ItemSeeder executable from the checkout. Both commands require a new output file. Protect installed reports as world data.

```powershell
ItemSeeder --medical-manifest proposed.json --eras "medieval renaissance"
ItemSeeder --medical-manifest installed.json --installed
```

The source report follows the supplied era answer or `collection:<name>`. Its program and component identifiers are symbolic capture values. The installed report reads the existing selection and ownership from the world named by `FUTUREMUD_ITEM_MANIFEST_CONNECTION_STRING`. Debug also accepts a local database name at the prompt. Compare the installed IDs, component revisions, gate programs, stock, shop lines, contracts and unfinished work against the proposed graph. Inspect unresolved orders manually. Preview never installs a package.

1. Take a restorable backup with the server stopped. Preview and rehearse the normal Items rerun on a restored copy, retaining the same selection. Check custom, retired, unowned and conflicting identities before proceeding.
2. Finish outstanding crafts that need changed child rows. Keep old stock in service until the builder chooses a transition. A component change with live copies or merchandise blocks the transaction. Resolve orders and withdraw affected lines first. Exhaust old consumables normally or preserve their old revision and possessions separately. Never convert a remaining charge into a full new packet.
3. Rerun Items, preview again and compare stable keys, revisions and access. Restock approved lines with the intended new goods. Roll back by restoring the complete pre-upgrade database before reopening the world. The catalogue provides no automatic conversion of live balances.

The following inventory and acceptance criteria describe the original proposal.

## Establish the working set

At revision `5db9a6b35` the compiled catalogue source contains 45 recipe definitions with `Category = "Infirmary Stores"`. The following is a source inventory, independent of any one era selection.

| Recipe assembly | Definitions | Review first |
| --- | ---: | --- |
| [Recipes04](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes04/Content) | 24 | Dressings, treatment packets, sutures and the broad horse wound bandage |
| [Recipes16](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content) | 4 | Balm, tincture, compress and fumigant. Each currently lists only a quill |
| [Recipes18](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes18/Content) | 17 | Wrapped stock, a splint and public health supplies |

Across those definitions 18 ask for a construction ruler and shears, 14 for a ruler alone, seven for a mixing bowl and shears, four for a quill alone and two for shears alone. Recount by stable craft key before changing anything. Expand by actual product and component references to find other-era equivalents and cases, needles, tools and kits made by other trades. Avoid a global replacement of ruler or quill tags.

Follow the [unified catalogue](ItemSeeder_Unified_Catalogue_Completion_Results.md) path. For example, craft key `Medical and Apothecary/prepare honeyed linen wound dressing` in [Recipes04](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes04/Content/Batch002.cs) points at `medieval_medical_honeyed_linen_dressing` in [Historical05](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Historical05/Content/Batch008.cs). Later supplies live in the [medical definitions](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Medical/Content/Batch001.cs). Follow these typed definitions, their call sites, [trade gates](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Contracts/TradeKnowledge.cs), [validation](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/CatalogueValidator.cs) and [recipe writer](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/CatalogueRecipeWriter.cs). Old source strings and inventory fingerprints are provenance. Changing them alone cannot repair an item.

## Authoring decisions

| Family | Proposed correction | Acceptance |
| --- | --- | --- |
| Cloth, squares, sutures and packing | Use cutting tools for cutting. Keep measuring requirements only where the work calls for them. Preserve plain intermediates and their existing consumers | A worker can cut a wool compress using suitable shears. It supports Tend. Clean strips still feed downstream crafts |
| Simple stock and wrapped botanicals | Distinguish drying, grinding, wrapping and record keeping. Require the right rack, mortar, weighing tool or wrapping material at the relevant step | A packet can be stored, sold or used in a declared preparation. Counting the wrapper or drying loss as recoverable contents cannot create extra material |
| Named preparations | Reconcile ingredient, description and carrier. Resolve generic herb producing an aloe dressing, linen alone producing honey medicine, and a rosewater compress using plain water and generic herb | A wrong substitute fails before consumption. If the era lacks the named supply, admit a genuinely generic alternative or omit the dependent recipe |
| Pots, vials and splints | Use a real compatible empty vessel when the craft requires one. Require the described solid support for a padded splint. Account for mass, casing and remainder | An already filled vial cannot be destroyed as free packaging. A returned vessel retains its identity. Verify actual immobilisation |
| Apparatus | Compare the later alembic, rack, mortar and spatula with the earlier working equivalents. Assign functional tool tags deliberately and check inherited tags | An admitted tool satisfies the exact action. Similar furniture and decorative props do not. Test without importing another era |
| Dressings and kits | Give a shared-use packet a single multi-type treatment. For independent uses provide separate supplies. Separate manufacture of an empty case from stocking it | A case made from structural materials starts empty. Filling consumes real supplies. An ordinary needle does not silently disappear unless designed as a consumable |
| Delivery method | Distinguish a topical, a drinkable liquid, a smokeable and fuel for a compatible burner | The expected recipient gets the intended game effect. A passive item or room description alone cannot deliver medicine |

The [medieval reference](FutureMUD_Medieval_Treatment_Drugs_Repair_Kits_Design_Reference.md) requires one treatment component per item. Compatibility with a topical component does not couple their use. Review the field and monastic packets as well as older multi-use kits. Depend on [linked treatments](../Health/Medical_Supplies_and_Medicated_Treatments_Proposal.md) where both actions must occur together. Until then keep plain dressings and standalone applications available separately. Do not create a duplicate medicine by converting a live partly used object. For Renaissance and later stock compare the [medical and repair reference](FutureMUD_Renaissance_EarlyModern_Medical_Repair_Design_Reference.md) and distinguish the [earlier suite](Antiquity_Medical_Crafting_Suite.md).

## Selection, upgrade and handoff

1. Build the manifest from the selected catalogue. For every affected identity record kind, stable key, era and module, admission, old and proposed definitions, ownership, dependencies and change rationale. Include item components, support progs, tools, product keys and existing downstream consumers. Use a shareable noun and retain the item's stable reference. Resolve IDs against the target world.
2. Validate the complete selected graph before writing. Check actual tool suppliers, accessible materials, compatible input forms, success and failure products, phase references after changing tools, and agreement between list, use and refusal progs. [Trait aliases](../../ItemSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.cs) and configured skill choices must continue to resolve. Leave local class entitlements and regional scarcity to builders.
3. Use normal owned-stock reconciliation for untouched definitions. Preserve the identity and referential behaviour promised by the installer. Report custom, ambiguous, unowned or retired records separately. Do not convert an ambiguity into a new stock entry or force a new era. Preview affected live copies and work in progress. Where a revision change would replace balances, finish or preserve the old work and offer an explicit migration with rollback.
4. For a split kit or changed carrier, report consequences for old stock, shop lines, active orders and component revisions. Keep existing content usable until builders select a transition. Offer a stable-key manifest for already installed worlds. A new catalogue does not update a running game by itself.

## Proof before closing

Use [ItemSeederUnifiedCatalogueTests](../../ItemSeeder%20Unit%20Tests/ItemSeederUnifiedCatalogueTests.cs), `ItemSeederCatalogueBindingTests`, `ItemSeederMedievalProductionCraftTests` and `ItemSeederReplayTests` as starting points. Test a fresh selection, a staged era extension, an existing untouched installation, local edits, incompatible prerequisites and an unchanged second run. Compare IDs, revision bindings, ownership, component state, support progs and complete recipe graphs. A rejected graph must leave no partial writes.

In a disposable game use `craft preview` and `craft begin` for a plain dressing, wrapped stock, an empty case and one supported carrier. Demonstrate a missing tool, wrong material, failure, handoff to another character, depletion, restart and a second attempt. Return the reconciliation manifest, changed authority files and the product-level results. Keep [buyer requirements](../Economy/Commercial_Goods_Acceptance_Requirements_Proposal.md), [variable production](../Crafting/Pharmaceutical_Production_and_Distillation_Proposal.md) and world-specific installation independent.
