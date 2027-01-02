# Bedside supply verification, 2 January 2027

These trials used the implementation based on `a3d676ab94da71ca999897a1716c2a050545830b`. The [supply guide](Medical_Supplies_and_Medicated_Treatments.md) gives the builder commands, the stage comparison and the compatibility switch. Moonleaf was a fictional contact drug with no configured effects. The trial measures game behaviour only.

## Setup and scope

The local Telnet server ran a Debug build against a disposable MySQL database. The original demonstration database had a 116-migration history and some tables from later releases. Direct migration of its copy stopped on an existing `Shoppers` table. The test world used a clean schema at that history point and copied data for the matching original tables only. The server then applied migrations through `20270102070631_BedsideTreatments`. The original database was untouched. This exercises the upgrade from the matching historical schema. It does not qualify an arbitrary partially upgraded database.

The initial trials used one character treating their own visible wounds. A later trial put the kit in the hands of another clinician. Staff commands prepared the character and fresh wounds between cases. The comparison used First Aid 90 and `wound self lforearm slashing 26 0 0`. Each listed bleeding wound was eligible at raw difficulty 8, Extremely Hard. Other injuries from the wound command were excluded from the comparison. These individual rolls do not estimate success rates. Text below omits prompts, intervening room messages and line wrapping. Stock and exposure observations came from database reads. The existing [player save command](../../MudSharpCore/Commands/Modules/PlayerOnlyModule.cs) only sends confirmation text. New items could still be awaiting the ordinary save pass when it returned.

## A single linked dressing

```text
> wounds self
You have the following wounds:
A very severe gash (bleeding) on your left forearm.
> bind self
Choose the supply you intend to use.
using #1 a blue-edged linen dressing
> bind self using #1
You begin tending to your own bleeding wounds.
A blue-edged linen dressing (blood drenched) has been completely used up!
Your efforts with a blue-edged linen dressing (blood drenched) have stopped the bleeding from a very severe gash on your left forearm.
You have finished binding all of your own visible bleeding wounds.
> wounds self
You have the following wounds:
A very severe gash (bound) on your left forearm.
```

The journal kept action `1718ce6b-f1fe-40e4-894b-140d69f4415a`, step 1, wound 3, patient body 1, site 43, item 1 and component 2. Difficulty went from 8 to 6. The result was a minor pass with contact. Uses fell from 1 to 0. The receipt recorded drug 1 and 0.125 g. The parent disappeared. The next observation of `Bodies_DrugDoses` showed 0.11875 g still latent on vector 8, Touched. After a restart the parent was still absent, the same receipt remained and the latent amount was 0.107171875 g. The dose can change between observations as the drug heartbeat runs.

In a separate lower-skill trial, two timed attempts on wound 4 both produced major failures. They share action `b7d1d044-a6db-4b2c-9a5b-1f2e9b757be0` and have distinct steps 1 and 2. Item 2 retained its one use. Neither step recorded drug contact. The wound still bled when the character typed `stop`.

## Like-for-like comparison

Only the intended supply was available in each of the first four rows. Each attempt bound the wound. The numeric difficulties come from the actual attempt records before operator modifiers.

| Wound | Supply | Item / component | Stages | Raw → roll | Result | Uses | New exposure |
| ---: | --- | --- | ---: | --- | --- | --- | --- |
| 5 | White | 3 / 6 | 0 | 8 → 8 | Major pass | 1 → 0 | None |
| 6 | Green | 4 / 8 | +2 | 8 → 6 | Major pass | 1 → 0 | None |
| 8 | Grey | 5 / 10 | −1 | 8 → 9 | Major pass | 1 → 0 | None |
| 10 | Blue, explicitly selected | 6 / 12 | +2 | 8 → 6 | Major pass | 1 → 0 | 0.125 g |
| 12 | `bind self noitems` | — | — | 8 → 8 | Minor pass | — | None |

## Three supplies available

White was on the floor, with Green and Blue in hand. Blue was linked. Before and after the two prompts the receipt count was eight and items 7, 8 and 9 each had one use. The prompt used the ordinary item descriptions.

```text
> bind self
Choose the supply you intend to use.
using #1 a green-edged linen dressing
using #2 a blue-edged linen dressing
> bind self using dressing
Choose the supply you intend to use.
using #1 a green-edged linen dressing
using #2 a blue-edged linen dressing
> bind self using #1
You begin tending to your own bleeding wounds.
A green-edged linen dressing (bloody) has been completely used up!
Your efforts with a green-edged linen dressing (bloody) have stopped the bleeding from a very severe cut on your left forearm.
You have finished binding all of your own visible bleeding wounds.
```

Wound 15 recorded item 8, component 16, difficulty 8 → 6, uses 1 → 0 and no drug. Items 7 and 9 still had one use each. A later unqualified `bind self` with White in hand and a fresh Green on the floor selected Green, item 10, for wound 16 at difficulty 6. It also recorded no drug.

## Refill and legacy difficulty

The gold kit held three uses and linked Trauma to Moonleaf. Its first application on wound 17 spent one use at difficulty 8 → 6 and recorded 0.125 g. The second kit was full. The two ambiguous names and then an excessive explicit amount left items 11 and 12 at two and three uses.

```text
> refillkit dressing from dressing
Use refillkit <kit> from <supply> [uses] with two held supplies. To distinguish similar items, use refillkit #1 from #2.
> refillkit #1 from #2 2
You cannot transfer those uses. Check the items, their capacity and the amount available.
> refillkit #1 from #2 1
You transfer 1 use to a gold-edged linen dressing (blood drenched).
```

Both immediately and after restart the receiver had three uses and the donor had two. The transfer created no contact. The high administrator set `UseLegacyBedsideTreatmentDifficulty` to `true` through the editor. On wound 18 the same receiver rolled at 8 → 8, spent one use and recorded 0.125 g. The administrator then restored `false`.

## One kit, several actions

The silver kit had eight shared uses, +2 stages and four enabled actions (`clean`, `antiseptic`, `close`, `tend`). Only Antiseptic was linked. The player used item 13, component 26.

```text
> cleanwounds self using #1
You begin cleaning your own wounds.
You have finished cleaning a very severe laceration on your left forearm with a silver-edged linen dressing (bloody).
You have finished cleaning all of your own visible wounds.
> suture self using #1
You cannot see any wounds that would benefit from this treatment.
> tend self using #1
You begin tending to your own wounds.
You have finished tending to a very severe laceration on your left forearm with a silver-edged linen dressing (bloody).
```

The first sequence expected three applications. Wound 19 changed from bound to closed between cleaning and the suture command, consistent with the [healing tick](../../MudSharpCore/Health/Wounds/SimpleOrganicWound.cs). That attempt had no roll or debit. After restart the kit still held six uses and the body still had timed `AntisepticProtection` on site 43. To test closure independently, staff shortened `SuturingEffectDurationDiceExpression` from `1d10+35` to `1d1+4` in the disposable world and bound a fresh bleeding wound. The original duration was restored and checked after the trial.

```text
> suture self using #1
You begin suturing your own wounds.
Your efforts with a silver-edged linen dressing (blood drenched) have closed a very severe cut on your left forearm.
You have finished suturing all of your own visible wounds.
```

| Wound | Application | Raw → roll | Uses | Exposure | Evidence |
| ---: | --- | --- | --- | --- | --- |
| 19 | Antiseptic | 3 → 1 | 8 → 7 | 0.125 g | Cleaned, antiseptic treated and 6,000,000 ms of protection on first read |
| 19 | Tend | 5 → 3 | 7 → 6 | None | Tended outcome 7 |
| 20 | Close | 5 → 3 | 6 → 5 | None | Closed and shown as sutured |

## A rejected result and a restart

A temporary MySQL check constraint in the disposable world allowed the claim for component 28 and rejected its result update. This forced a real transaction failure during `bind self using gold`. The test removed the constraint immediately afterwards and confirmed it was gone. The game reported the following.

```text
Treatment stopped. Check the wound and supplies before continuing. An unresolved application needs staff review.
```

The only new row was action `e40c8f28-ce47-415c-acaf-4c3832e4652c`, step 1, wound 22. It had disposition 0, `UsesBefore = 3`, and no outcome, final count or drug allocation. Item 14 retained all three uses and the wound was still bleeding. The patient's previously administered Moonleaf continued to metabolise. Its latent balance fell from 0.126602 g to 0.114258 g.

The server restarted without the test constraint. A bare-handed attempt on wound 22 stopped at the unresolved claim. Attempting the same kit on a fresh wound 23 also stopped. The journal stayed at 18 records, one unresolved claim and five contact allocations. The kit still held three uses.

The separate lost-reply test simulates the database being unreachable on the first confirmation read. It covers committed and rolled-back transactions and an ordinary queued save from an earlier native use. The test checks that a saved debit cannot be refunded or a contact dose repeated by a stale live instance.

## Transfer between clinicians and consent

A later trial used a gloved trial orderly created with `npc make` in the same disposable world. Staff lit the dark room, created the wounds, and directed the NPC's ordinary commands with `force`. The player was a staff character and could treat the NPC directly. The NPC needed the player's consent. The excerpt shows the player view.

```text
> bind orderly using gold
You begin tending to a gloved trial orderly's bleeding wounds.
Your efforts with a gold-edged linen dressing (bloody) have stopped the bleeding from a very severe cut on a gloved trial orderly's left forearm.
> give gold orderly
You give a gold-edged linen dressing (bloody) to a gloved trial orderly.
A gloved trial orderly offers to bind your wounds with a gold-edged linen dressing (bloody).
> accept bind
A gloved trial orderly begins tending to your bleeding wounds.
A gloved trial orderly (blood drenched)'s efforts with a gold-edged linen dressing (blood drenched) have stopped the bleeding from a very severe cut on your left forearm.
> wounds self
You have the following wounds:
A very severe cut (bound) on your left forearm.
```

| Wound | Operator → patient | Item / component | Raw → roll | Uses | Exposure |
| ---: | --- | --- | --- | --- | --- |
| 24 | Player 1 → orderly 2 | 15 / 30 | 8 → 6 | 3 → 2 | 0.125 g on body 2 |
| 26 | Orderly 2 → player 1 | 15 / 30 | 8 → 6 | 2 → 1 | 0.125 g on body 1 |

After restart the orderly still held item 15 with one use. Both bodies had a latent contact row for drug 1. The next offer used a fresh wound. The player declined, leaving the wound bleeding and the number of receipts unchanged.

```text
A gloved trial orderly (blood drenched) offers to bind your wounds with a gold-edged linen dressing (blood drenched).
> decline bind
You decline a gloved trial orderly (blood drenched)'s offer to bind your wounds.
```

The first return attempt used a numeric target that the [give command](../../MudSharpCore/Commands/Modules/InventoryModule.cs) did not accept. The orderly retained the item. After another restart, using the player's visible keyword returned the same kit.

```text
A gloved trial orderly (blood drenched) gives a gold-edged linen dressing (blood drenched) to you.
> inventory
<held in right hand>               a gold-edged linen dressing (blood drenched)
```

The saved holder of item 15 was now body 1. Component 30 still had one use. The journal stayed at 20 receipts. Staff restored the original lighting.

The staff command `force orderly bind #1 using gold` produced an unrelated display error. [Force](../../MudSharpCore/Commands/Modules/StorytellerModule.cs) interpolated the target token `#1` into its own emote and reported a missing perceivable. The NPC still executed the command and the player received the offer shown above.

## Catalogue review

The source inventory matched treatment prototype names in the two UsefulSeeder definitions against the component lists in [catalogue content](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies). It counts each assignment once. The [stage table](Medical_Supplies_and_Medicated_Treatments.md#compare-stages-before-rollout) includes the five additional prototypes in ToolsAndUtilities. The historical test world had only the twelve older treatment definitions before trial content was added.

Seven [medieval items](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Historical05/Content/Batch008.cs) have several treatment components. The table omits the common `medieval_medical_` prefix. Check which uses should be shared and which should be separate physical items before changing those entries.

| Stable name suffix | Independent treatment pools |
| --- | --- |
| `field_bandage_packet` | Bandage_Simple, Tend_Single |
| `monastic_dressing_packet` | Bandage_Good, Clean_Single |
| `travel_tending_roll`, `caravan_medicine_roll` | Tend_Kit, Clean_Kit |
| `field_surgeon_roll` | FieldMedkit, Suture_Kit |
| `battlefield_medkit` | FieldMedkit, Clean_Kit, Tend_Kit |
| `horse_physick_kit` | Tend_Kit, Bandage_Good |

Fifteen other catalogue definitions combine a treatment and a topical cream. Review the following together with [medical catalogue corrections](../Seeding/Medical_Catalogue_Corrections_Proposal.md). No link or dose was inferred from these combinations.

| Stable name prefix | Suffixes |
| --- | --- |
| `antiquity_` | `honeyed_linen_dressing`, `yarrow_styptic_pad`, `honey_antiseptic_kit` |
| `medieval_medical_` | `honeyed_linen_dressing`, `yarrow_styptic_pad`, `alum_styptic_pad`, `aloe_burn_dressing`, `herbal_burn_dressing`, `apothecary_folded_dressing`, `plastered_poultice_pad`, `honey_vinegar_antiseptic_kit`, `burn_care_box` |
| `medieval_drug_` | `yarrow_linen_styptic_roll`, `alum_wool_pressure_pad`, `honey_aloe_burn_dressing` |

## Regression and database evidence

[MedicalSupplyTests](../../MudSharpCore%20Unit%20Tests/MedicalSupplyTests.cs) uses actual organic wound and component instances. It controls check outcomes and uses a fresh in-memory database for persistence cases. These cases include a stop after the result write and before publication, loss of a supply or authority during the roll, retries after parent deletion and competing clinicians. [Combined care tests](../../MudSharpCore%20Unit%20Tests/Economy/Employment/HospitalCombinedCareTests.cs) cover the service runner's employee, request and phase checks. The competing clinicians and the loss of a commit reply were simulated. The SQL constraint failure and the two-character exchange ran in the local game. There was no live multi-client race or process kill during a commit.

The focused Debug run passed 373 cases with no skips. It included 84 medical supply cases, 5 medical runtime regressions, 6 apothecary remedy cases and 55 combined care and hospital apothecary cases, as well as consent, billing, NPC care, custody, action echoes and commit verification. Two automatic-selection cases initially lacked the tag collection used by inventory planning. The rerun used a populated test-world registry with an empty tag collection.

A regression case started with 0.5 g from a distinct runtime source on the same contact route and added a 0.125 g dressing. The first run restored just 0.125 g. Matching each saved row to one live dose preserved all 0.625 g through a second save and removed only the spent dose when it cleared.

The migration model compiler check and EF pending-model check passed. The seeder regenerated the blank database snapshot. A separate MySQL import recorded 341 migrations through `20270102070631_BedsideTreatments` with zero treatment receipts. The fresh migration, SQL import and upgraded game returned identical `SHOW CREATE TABLE BedsideTreatments` definitions. The final 20 live receipts comprised 14 contacts that spent 14 uses, five attempts without material and the deliberately unresolved claim. Seven contacts recorded Moonleaf, totalling 0.875 g.
