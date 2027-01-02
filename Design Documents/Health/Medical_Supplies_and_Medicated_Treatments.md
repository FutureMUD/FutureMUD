# Medical supplies and medicated treatments

A player can use the same four wound-care commands with a plain supply or a dressing that delivers a contact drug. No existing dressing acquires a drug on upgrade. Supply quality affects the check by default, even in worlds that never author a medicated item.

## Choose a supply

| Command | What the clinician does |
| --- | --- |
| `bind [patient] [using <held item>\|noitems]` | Control visible bleeding. Omit the patient for self-care. |
| `cleanwounds [patient] [minimum severity] [using <held item>\|noitems]` | Clean accessible wounds. Give the patient explicitly before a severity, as in `cleanwounds self moderate`. Antiseptic supplies can also protect a clean wound. |
| `suture [patient] [using <held item>]` | Close a stabilised wound with a suitable tool. |
| `tend [patient] [using <held item>]` | Tend eligible wounds. An anti-inflammatory supply can also relieve eligible pain. |
| `refillkit <kit> from <donor> [uses]` | Move whole applications between two compatible held supplies. |

An unqualified command uses the ordinary inventory plan. It looks for plain supplies again at each step. The best usable difficulty for the current wound and action wins. With only an anti-inflammatory available, `tend` can still relieve pain. Ties preserve the normal inventory ordering. Bare hands are allowed for binding and ordinary cleaning. Use `noitems` to request them explicitly.

A linked supply requires a deliberate choice. Hold it and type, for example, `bind self using 2.dressing`. When a choice is needed the game shows ordinary visible descriptions and hand numbers. `bind self using #1` refers to the first visible item in hand, including any unrelated items in the numbering. The list does not identify drugs. Check the item you intend to use. An explicit selection stays with that item. When the last use is spent with wounds still needing care, the action stops. Start a new action to choose another supply.

For another character, the patient must permit treatment or accept the specific offer. A change in the operator, patient body, reachable site, standing permission or service assignment can stop the action. The same consent rule now covers binding. An accepted offer permits that specific action. Starting, cancelling before the roll, and inspecting an item spend nothing.

## Build a medicated dressing

This example uses **Moonleaf**, a fictional test drug with no configured effects. Use a disposable world for testing. Existing drugs must allow `Touched`. The `touch` command toggles that route, so first inspect a drug you did not just create.

```text
drug edit new Moonleaf
drug set touch
drug show
component edit new treatment
component set name TrialStripBlue
component set desc A blue edged dressing for the bedside trial.
component set treatment trauma
component set stages 2
component set uses 1
component set medication trauma Moonleaf 0.125
component edit submit
```

Review and approve the submitted component. Add it to a holdable, unstacked item. Give the item an ordinary description and finish any other local authoring requirements. For example, these commands created the test item in the [recorded trial](Medical_Supplies_Verification_20270102.md).

```text
item edit new
item set noun dressing
item set sdesc a blue-edged linen dressing
item set unique BedsideBlue
item set material linen
item set weight 10g
item set size tiny
item set add TrialStripBlue
item edit submit
```

After approval, `item load BedsideBlue` supplies a test copy. To create a plain counterpart, make a separate treatment component and omit the medication line. Use `stages 0` for ordinary quality or `stages -1` for an inferior dressing.

- `component set treatment <type>` toggles a supported action. Several actions share **one** balance. For two independent actions, put two actual supplies in a packet.
- `component set medication <type> <drug> <grams>` sets **one** link. The action must already be enabled and must be Trauma, Clean, Antiseptic, Close, Tend or AntiInflammatory. Only that action delivers the drug. All uses of the linked item require explicit selection, including its other actions.
- Use a positive finite allocation in grams. A link cannot deliver an infection or a drug that triggers symptom onset on every dose. Those immediate changes require their existing delivery mechanisms. Ordinary drugs whose symptoms develop during later processing are eligible. A fixed-dose drug requires its exact configured dose. `component set medication clear` removes the link. Clear it before disabling its action or changing to unlimited stock.
- A linked component requires positive finite `uses`. Its item cannot also carry an independent `apply` action, a stack or a second treatment pool. A temporary spell carrier cannot supply these doses. Standalone creams and purpose-built magical carriers keep their own rules.
- `component set refill` toggles refilling. For example, use capacity 3 and enable refill before submission. With a nearly empty kit in the first hand and an identical donor in the second, `refillkit #1 from #2 1` moves exactly one use. Omit the count to transfer as many as fit. An excessive explicit amount is refused.

## Compare stages before rollout

The previous bedside checks used the raw wound difficulty even when quality influenced item choice. The default now passes each selected supply's adjustment to the check once. On a raw **Normal** wound the following results apply before the character's own bonus, merits and other normal modifiers.

| Stages | Previous check | New check | Seeded treatment prototypes | Item catalogue references |
| ---: | --- | --- | ---: | ---: |
| −1 | Normal | Hard | 1 | 1 |
| 0 | Normal | Normal | 1 | 0 |
| +1 | Normal | Easy | 5 | 20 |
| +2 | Normal | Very Easy | 6 | 24 |
| +3 | Normal | Extremely Easy | 2 | 13 |
| +4 | Normal | Trivial | 1 | 4 |
| +5 | Normal | Automatic | 1 | 0 |

The [health components](../../DatabaseSeeder/Seeders/UsefulSeeder/UsefulSeeder.ItemComponents.Health.cs) and [additional supplies](../../DatabaseSeeder/Seeders/UsefulSeeder/UsefulSeeder.ItemComponents.ToolsAndUtilities.cs) define 17 prototypes. The [catalogue](../../ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies) has 62 references across 54 items. These counts describe the checked-in content. A particular world can have different revisions. Check `Bandage_Poor` (−1), `Bandage_Great` (+4) and the unlimited `Treatment_AdminUnlimited` (+5) in particular. Automatic is a difficulty passed to the normal check. An ineligible wound stays ineligible regardless of quality.

To retain the previous roll during tuning, a high administrator can use `editstaticconfiguration UseLegacyBedsideTreatmentDifficulty` and enter `true` followed by `@` on its own line. Set `false` to resume adjusted checks. The option changes the difficulty passed into the check. It leaves selection, eligibility, consent, debit and exposure rules in force. There is no automatic medication conversion or hospital opt-in.

## Understand a use

The [timed action](../../MudSharpCore/Effects/Concrete/BedsideCareAction.cs) chooses a compatible supply for the actual wound. The [wound](../../MudSharpCore/Health/Wounds/SimpleOrganicWound.cs) decides whether the material reached the patient.

| What happens | Finite stock | Linked contact dose |
| --- | ---: | --- |
| Prompt, reservation, preview, lost access or rejected action | Unchanged | None |
| Major failure to bind or close | Unchanged | None |
| Material applied, including a failed cleaning | −1 | One allocation if the action matches |
| Material discarded without contact | −1 | None |
| Bare-handed work or ordinary unlimited supplies | No debit | None |

A successful ordinary cleaning can leave a wound eligible for antisepsis. A hospital cleaning phase uses one cleaning application per wound. A genuine later effort, such as the next scheduled attempt after a failed binding, pays the full delay and has a new step number. Replaying an already resolved step reuses its result.

A linked supply can only be used on an accessible external `SimpleOrganicWound` on the patient's current physical body. Contact runs through [native drug processing](../Drugs/Drug_System_Design.md). An exposure can be resisted, ignored by the drug's repeat-dose policy, or absorbed and metabolised before inspection. None of those outcomes refunds the use. No medication is inferred from wound state, success, flavour text or a cream on the same item.

Hospitals share the ordinary timed actions. Only eligible plain supplies with one identifiable pool can be staged. A reservation cannot confer medical authority. The assigned employee must still have permission to perform medical services and own the active request and task phase at the bedside. Current services have no policy authorising linked stock. Surgery, fracture-specific procedures, mechanical repair and standalone `apply` keep their separate rules.

## Stock and existing items

A new authored supply starts at its configured capacity. A refillable kit remains empty at zero until compatible stock is transferred. The donor and receiver must have the same treatment component ID and revision, finite capacity, matching profile and verifiable balances. The transfer saves both balances together. A copy, replacement, newly attached component or change of medication cannot replenish a linked supply. An ordinary exchange of custody moves the same item with its existing balance.

Legacy plain components keep their counts, including −1 for unlimited supplies. The engine can select a second compatible plain component on an old item. Exhausting one pool leaves other usable treatment pools intact. A separate cream still has its own consumable balance and parent lifetime. Avoid creating more mixed items. The [catalogue review](../Seeding/Medical_Catalogue_Corrections_Proposal.md) remains separate.

Commercial inspection can read capacity and remaining uses without executing treatment recognition or disclosing the ingredient. An unlimited, stacked, ambiguous or unverified balance cannot be certified as finite stock. Rules for accepting a kit at sale or handover are covered by the separate [Commercial Goods Acceptance Requirements proposal](../Economy/Commercial_Goods_Acceptance_Requirements_Proposal.md).

## Investigate an interrupted step

Migration `20270102070631_BedsideTreatments` adds the [treatment journal](../../MudSharpCore/Health/BedsideTreatmentJournal.cs). Each organic attempt has a unique `(ActionId, Step)` key, its wound and site, operator, patient and body, any hospital request and supply IDs, both difficulties, outcome, stock change and any contact allocation. The identifiers survive healing and deletion. The journal uses UTC.

Before rolling, a committed claim protects the wound and component. The result transaction writes the disposition, changed wound data, finite balance, any earned antiseptic protection or anti-inflammatory relief and any accepted latent contact dose together. The engine then publishes those changes to the live body and deletes exhausted non-refillable supplies. Further absorption and metabolism belong to the ordinary drug system. A committed result survives the loss of the delayed action. A restart does not schedule another attempt.

| Disposition | Meaning |
| ---: | --- |
| 0 | Claimed. The outcome is unresolved. |
| 1 | No material spent, including bare hands. |
| 2 | Contact. Inspect `DrugId` and `ContactGrams` for a linked exposure. |
| 3 | Discarded without contact. |
| 4 | Interrupted and closed without expenditure. |

If the server loses the database reply during a commit, it reads the exact receipt again on a fresh connection. Refilling checks both saved balances. As with other atomic transfers, an unreachable database at that point pauses the game thread until the outcome can be verified. This prevents the ordinary save queue from overwriting a successful debit with a stale live balance. A failed result write leaves the original claim in place.

For an unresolved application, stop using that wound or supply. Inspect the exact record and compare `Wounds.ExtraInformation`, `GameItemComponents.Definition`, the component revision, `Bodies.EffectData`, any remaining `Bodies_DrugDoses` and the service request. This read-only query locates open claims.

```sql
SELECT ActionId, Step, StartedUtc, OperatorId, PatientId, BodyId, WoundId,
       BodypartId, HospitalRequestId, ItemId, ComponentId, UsesBefore
FROM BedsideTreatments
WHERE Disposition = 0
ORDER BY StartedUtc;
```

Preserve a backup and the original evidence for staff reconciliation. A missing parent or a dose that has already metabolised is insufficient evidence to repeat an application. Invalid or ambiguous stored counts and links remain unavailable. Never reset a balance to capacity, delete an unresolved claim or retry the dose on that evidence alone.
