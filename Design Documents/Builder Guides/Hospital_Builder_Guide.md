---
slug: hospitals
category: Health and environment
summary: Build a modern hospital with staffed treatment, surgery, recovery and blood services, or a witch healer's cottage with basic surgery and a retail apothecary.
---

# Building hospitals

A hospital sells **care**. A patient requests a service, an employment task assigns the work, and a medical worker uses the game's ordinary wound or surgery system. A shop sells **items**. A person who buys a dressing owns a dressing. A person who pays for binding is asking someone to use one. The distinction matters when you decide which room, employee and stockpile should fulfil each promise.

The first example builds a general hospital. The second builds a witch healer who tends and closes wounds, fits a carved prosthesis and sells remedies over the counter. Both use the treatment items and surgical authoring commands from [Building the health system](Health_System_Builder_Guide.md).

## Harbour General, a modern hospital

### Establish reception, theatre, stores and recovery

As an administrator, stand in reception. Connect reception to a theatre, supply store, recovery ward and staff room. Give the recovery ward a bed suitable for your patients. Use a configured economic zone and a bank account in its currency, or enter `none` to use the hospital's virtual cash ledger. Replace angle-bracket fields throughout. Prices such as `10cr` below assume a currency that accepts credits in that form. Substitute your zone's real amount format and quote multiword amounts.

```text
hospital create "Harbour General" <economic-zone-id> <account-or-none>
hospital close
hospital room add theatre <theatre-room-id>
hospital room add supply <supply-room-id>
hospital room add recovery <recovery-room-id>
hospital room add staff <staff-room-id>
hospital info
```

Creation registers reception as a waiting room and starts the hospital trading. Closing it during setup lets you open a complete service for the first patient. Room roles can overlap. Waiting rooms advertise services, theatres can be reserved for procedures, supply rooms hold physical stock, and recovery rooms receive patients after routed treatment. Check door access from reception to each room as an ordinary character.

### Hire the doctor and the orderly

Use two able NPCs. Give the doctor the knowledge and skill for the procedures you intend to offer. For this example the doctor should know a `DetailedExamination` plus the `Clinic Exploration` and `Clinic Closure` pair from the health guide. Use `giveknowledge <doctor> <knowledge-id>` as staff and test the procedures directly before offering them to patients. An orderly can gather and stage supplies without learning to operate.

Create two worker AIs. A fresh `EmploymentWorker` has tasking enabled and can deliver items. Each `ai set capability` command **toggles** its capability, so inspect existing AIs before changing them. Attach them to nearby loaded NPCs.

```text
ai edit new employmentworker HarbourDoctor
ai set host hospital
ai set currency <zone-currency>
ai set capability doctor
ai show
ai close
ai add HarbourDoctor <doctor-npc>
ai edit new employmentworker HarbourOrderly
ai set host hospital
ai set currency <zone-currency>
ai set capability orderly
ai show
ai close
ai add HarbourOrderly <orderly-npc>
```

Stand in a hospital room with both NPCs. As an administrator or manager with hiring authority, make the contracts and inspect the roster.

```text
hospital employ <doctor-npc>
hospital orderly <orderly-npc>
hospital contracts
hospital tasks diagnose
```

These commands immediately create active, unpaid, indefinite contracts with an any-time schedule. Check for medical-service authority on the doctor and supply-preparation authority on the orderly. Each also needs the corresponding AI capability. For paid recruitment, use `hospital openings create MedicalWorker <hourly-wage> 1` or `HospitalOrderly`, inspect `hospital applications` and accept the relevant application. Configure the AI on NPC templates when future spawned staff should inherit it. [Employment hosts](Employment_Hosts_Builder_Guide.md) · [NPC builder guide](NPC_Builder_Guide.md)

### Build the service menu and stock the rooms

Create the following services as a manager at the hospital. The first field is the treatment family, the second is one currency amount, and the rest is the name patients will see. Use quotation marks when selecting an existing multiword name. Ordinary binding, cleaning, closing and tending call bedside treatment. A surgical family such as `explore` can select a compatible procedure, or you can bind the exact procedure as below.

```text
hospital service add bind 10cr Trauma binding
hospital service add clean 8cr Wound cleaning
hospital service add close 15cr Wound closing
hospital service add tend 12cr Wound tending
hospital service add relocate 20cr Bone relocation
hospital service add triage 5cr Triage
hospital service add detailed 12cr Medical examination
hospital service add explore 120cr Exploratory procedure
hospital service add finalise 35cr Surgical closure
hospital service set "Exploratory procedure" procedure "Clinic Exploration"
hospital service set "Surgical closure" procedure "Clinic Closure"
hospital service "Surgical closure"
```

New services are active and available both individually and as components of combined treatment. `hospital service set "<service>" offering combined` makes a step available only inside combined care. Use `standalone` for individual requests only, or `both` to restore both uses. The game supplies `Stabilisation` and `Full Treatment` automatically. Configure and price the component services they may perform. When binding the clinic procedures, match `explore` to `ExploratorySurgery` and `finalise` to `InvasiveProcedureFinalisation`. The builder command refuses a mismatched family. Surgical-family services default to theatre preference and recovery routing. Inspect those flags before toggling `theatre` or `recovery`.

| Where | Stock for this example | What to check |
| --- | --- | --- |
| Supply store | Loaded Trauma dressings, cleaners, Close packets and Tend supplies | The component must support the named treatment and have uses left. The orderly needs access to both stores and theatre. |
| Theatre | An instrument and two disposable packs matching the exploration and closure **phase tags** | Each procedure uses a pack. Stage a spare where the worker can obtain it for the second request. |
| Recovery | A usable bed and an accessible route back to reception | Expect a patient whose service routes to recovery to arrive here. Waiting-room fallback is available when a recovery room is absent. |

If the service itself should require a separate reusable tool or disposable supply, add an equipment selector. A prototype ID selects copies of that prototype, `&<tag>` selects a category and `*<item-id>` selects a particular live item for reusable equipment. Keep an additional service consumable distinct from a pack already consumed by a procedure phase, or provide enough stock for both.

```text
hospital service set "Exploratory procedure" equipment add 1 reusable <extra-tool-prototype-id>
hospital service set "Exploratory procedure" equipment show
```

Set up anaesthesia for procedures that require it, including closure. Pick a game drug with the `Anesthesia` effect and the `Injected` vector. When no cannulation procedure is assigned, the worker can administer the configured drug directly. For an IV workflow, choose a `Cannulation` procedure the doctor knows, provide its phase tools and stage compatible cannula, drip and a prepared IV bag. The numeric setting below is the game's target intensity.

```text
hospital service set "Surgical closure" anesthesia <drug-id> 1.25
hospital service set "Surgical closure" anesthesia show
```

Test direct care first. To have staff deliver, connect and account for a real bag of game anaesthetic, [prepare IV anaesthesia for closure](#prepare-iv-anaesthesia-for-closure).

### Add blood collection and transfusion

At Harbour General, the hospital pays the donor and charges the recipient for a **separate visit**. Run this walkthrough in a test world. The example uses pence, a humanoid body with an exposed left forearm, and two characters with compatible game blood types. Substitute your own currency, anatomy and procedure IDs.

**Prepare the room and staff**

- Give the doctor usable `Cannulation` and `Decannulation` procedures for the same site. Check the body type, knowledge, usability prog, allowed bodyparts and phase requirements. A doctor can reuse a free cannula already installed at the requested site. For new access, supply a suitable cannula for each visit if removal destroys it.
- Stock a matching drip and two empty, disconnected 15 mL IV bags. Larger bags work too. The example uses small bags to make changes easy to check.
- Check the bag's male `cannula` port fits the drip's female input and the drip has a separate male `cannula` port for the patient's cannula. The engine connects the first compatible pair on each leg. Check the port order if another connector can fit first.
- Stage the drip in theatre and leave the missing stock in one open, reachable supply room for the orderly.

As manager, create the services once. New blood services default to an operating theatre, recovery and informed consent. Deposit held cash for the payouts. A linked bank is optional.

```text
hospital service add donation 10d Blood donation
hospital service add transfusion 20d Blood transfusion
hospital service set "Blood donation" blood 0.5
hospital service set "Blood transfusion" blood 0.004
hospital service set "Blood donation" cannulation <cannulation-procedure-id>
hospital service set "Blood transfusion" cannulation <cannulation-procedure-id>
hospital deposit 300d
hospital cash
hospital bloodstock show
```

The `cannulation` commands pin the insertion procedure. Use `clear` in place of its ID to let a qualified doctor select one. The doctor still needs a removal procedure when installing a new line. Reserve the service names above for the appropriate families. The volume setting is a **maximum in litres**. Here a 0.5 L order can fill one 0.015 L bag. This counts as a complete collection. An interrupted draw does not.

#### Follow one bag from donor to recipient

1. Start without a matching blood-stock policy. At reception the donor uses `hospital service "Blood donation"`, then `hospital request "Blood donation" target "left forearm"`. The estimate should be 0.015 L and 10d. The native name `lforearm` also works on this body. Omit `target` to use the configured site or let the doctor choose an eligible peripheral site.
2. As manager, follow `hospital operations` and `hospital requestshow <id>`. Watch the escort, orderly delivery, doctor handover, IV flow and removal. Wait for completion. Check the donor's coins, `hospital cash`, `hospital ledger`, the filled bag in stores and the patient's recovery room. The donor earns 10d and the reserve falls to 290d. Patient debt and credit stay unchanged.
3. Use a second character with a blood-volume deficit of at least 0.004 L. In the rehearsal the second player prepaid with `hospital debt pay 100d cash` and then donated into the other empty bag. This left the hospital with 280d of the original 300d and the player with 100d credit. Move that second bag outside the hospital. Check the order of the bags first. For example, `get 2.donorbag` took the second matching bag in the test world. Use your own item's keyword. Only the first donor's product should be available for the next check.
4. The second player uses `hospital service "Blood transfusion"` and `hospital request "Blood transfusion" target "left forearm" debt`. Check `hospital debt` for 80d credit after booking. Let the native drip finish. The recipient gains 0.004 L in the absence of other changes. The first donor's bag returns with 0.011 L. Compare the bag itself with `hospital bloodstock show` and check the theatre and staff are free again.

**Allow time for the drip.** With these settings, the 15 mL collection takes about 90 seconds at 10 mL per minute. The 4 mL transfusion takes about eight minutes at 0.5 mL per minute if the deficit lasts. Allow extra time for staff, access and recovery.

**If the donor's hands are full**, the coins land on the ground. Staff bring that specific payment to recovery if it is still loose in the treatment room and belongs to the donor. Look on the floor at the destination. A manager can check the pile ID in `hospital requestshow <id>`.

**If the volumes differ**, check for healing. The donor's usual healing checks run while online. The recipient can recover during the wait or the drip. In the normal-healing rehearsal the patient reached full volume after 1.25 mL of the 4 mL order. The 15 mL bag still contained 13.75 mL and the single 20d booking fee stood. Check the actual bag levels and the order amount separately from the patient's net change. If the recipient reaches full volume, the drip stops early. For a repeatable 4 mL check, use a disposable world with blood regeneration set to zero on its test health strategy, or start with a large enough deficit to last the whole transfer.

**Change the payment policy.** On a separate copy, repeat the first donation so the hospital has 0.015 L of one type in stores. Use that type's name or ID in these commands. The target sets a pricing threshold. It creates no product.

```text
hospital bloodstock set <blood-type> target 0.020
hospital bloodstock set <blood-type> price 1000d
hospital bloodstock show <blood-type>
```

Have a donor of the same type check `hospital service "Blood donation"` and fill the second bag. Only 0.005 L of the 0.015 L collection qualifies for payment, so the donor should receive 5d. The hospital now holds 0.030 L. A new donation at or above the target earns nothing. The matching policy replaces the flat rate. `hospital bloodstock clear <blood-type>` restores the default. The estimate can change while the patient waits. The amount locks when the draw begins. Check that the currency can pay it in exact coins.

**Check refusals and recovery.**

- Remove all empty bags, exhaust the cash of a bankless hospital, or offer only incompatible blood for the recipient. Each case should refuse the affected booking before charging. A recipient at full volume has no transfusion need.
- Put a drip with the wrong connectors in front of the working one. The doctor should still choose a usable set. Remove the working drip and check that booking is refused.
- To try bedside care on a separate copy, use `hospital service set "Blood transfusion" theatre` once and check that the theatre preference is off. Put the IV equipment in the patient's hospital room or within reach of the orderly. The patient needs to stay in that room while the IV is running. The same command toggles theatre use back on.
- Use `hospital cancel <id>` during a partial draw. Check the bag stops filling, the collected blood stays in it, and the donor receives no payout. The next donation needs an empty bag. A standalone transfusion keeps its booking fee on cancellation.
- If funds disappear after collection starts, inspect the original request and ledger. Restore funds and let the worker finish the outstanding payment. The hospital protects an earned claim even if someone tries to cancel it. See [restart and payment recovery](../Economy/Employment_Restart_and_Recovery.md#blood-collection-and-transfusion) and [the live results](../Core/Engine_Maturity_Audit_20261114.md#harbour-general-blood-donation-and-transfusion-13-december).

### Open the doors and follow one patient

Start with the examination before testing the more demanding services. Pick a `DetailedExamination` procedure the doctor knows. To choose it explicitly, use `hospital service set "Medical examination" procedure "<local procedure name>"`. In a world using pounds, for example, the service could cost `12d` and the receipt could show `1/-`.

Run `hospital open` as a manager. Leave the idle doctor in the connected staff room. Use a separate character with the hospital's currency at reception. For examination, exploration and closure the doctor needs a route to the patient. Staff can be in another room at booking. They must reach the patient to begin work.

1. As the patient, run `hospital services`, `hospital service "Medical examination"` and `hospital request "Medical examination" cash`. Note the request number and amount paid. Repeat the request while it is active. Expect a refusal quoting the existing number and no second payment.
2. As the manager, use `hospital requests`, `hospital requestshow <id>` and `hospital operations`. Follow the assigned worker, theatre reservation, staged stock, patient movement and recovery. After the patient reaches recovery, let the worker take another turn. Check `hospital requestshow <id>` again. The request should still be complete and its task should have left the active queue. The examination roll determines what the doctor learns.
3. As the manager, check `hospital ledger` for the payment. As the patient, use `hospital debt` to check your own account. Paying cash alone does not require a debt account.
4. Continue with [exploration and closure](#follow-an-exploration-through-closure) or use [two fresh patients for combined care](#compare-stabilisation-and-full-treatment).

For a stock check, add a reusable equipment requirement to the examination as in the exploration example. Remove every matching item from accessible hospital stock. A refused booking should leave the ledger and request count unchanged. Restore one matching item to stores and watch who collects it and where it ends up. Leave the reusable tool in theatre for a second visit. The doctor should verify it there without sending the orderly to fetch a second copy.

If an old booking is missing, ask a founder to check `maintenance history hospitals`. The [optional history policy](../Core/Server_Maintenance.md#hospital-requests-and-employment) can retire settled requests along with their completed private tasks. Check the employment register and ledgers for surviving entries. Active treatment, debt and unfinished recovery still need the original records.

In a disposable world, restart after completion and compare the request and ledger again. If a restart interrupts a procedure after its start was saved, check `hospital requestshow <id>` and `hospital failures`. The worker may find the patient unavailable on startup or find that the saved examination has no running procedure. Either can end the request with a failure. The original fee may still be on the ledger. Check the patient and the original charge before arranging more care. A new booking can cost money again.

`hospital failures` records failed requests. Use `hospital tasks diagnose` to check who can perform the next step. Look for medical authority during escort, supply authority during collection and medical authority again during treatment. Checking the next step does not book a theatre. The doctor and orderly can keep their separate roles. A menu entry tells you what the hospital offers. The request, task, patient's condition and ledger together tell you what it delivered.

### Follow an exploration through closure

Use the [two clinic procedures](Health_System_Builder_Guide.md#build-an-exploratory-procedure-and-its-closure) and a character whose body has an eligible site. This example uses `abdomen`. Check both procedures allow the part and that the doctor knows them. For closure on an awake patient, configure the game's injectable anaesthetic first. For this first run leave the site uncovered and the instrument and **two** packs loose in the theatre.

1. **Check refusals.** Try `hospital request "Surgical closure" target abdomen cash` before exploration. With no open site it should refuse. Try exploration with a part the procedure excludes. Next move both packs out of reach and try exploration on the correct site. Restore them and repeat with the instrument missing. Check `hospital requests` and `hospital ledger` after each refusal. Expect no booking or charge. Restore all three items.
2. **Book exploration.** Run `hospital request "Exploratory procedure" target abdomen cash` at reception. Note the request number, procedure, bodypart and price. As staff, inspect `hospital requestshow <id>` and `hospital operations`. The booking reserves a usable theatre. Watch the doctor collect the patient, use the instrument and spend one pack. After recovery, look at the patient and the request notes. The examination can be complete while the abdomen still requires surgical closure.
3. **Check the handover.** In a disposable world, save and restart between visits. Compare the site, request, fee and remaining pack. Try closure on a different, unopened part. The hospital should refuse it. Wait until the first task leaves the active queue. A doctor walking back to the staff room can still be moving. If the hospital reports that the doctor or patient is moving, wait for them to stop and try again. A refused request costs nothing.
4. **Book closure separately.** From recovery or reception, run `hospital request "Surgical closure" target abdomen cash`. The second procedure uses the other pack. Check the same site again. A completed attempt can leave an ordinary recovery wound. A major failure leaves the site open for another attempt. Check the request notes before spending another fee. An incapacitated patient goes onto a suitable recovery bed when one is available.
5. **Reconcile the charges.** On the Wayfarer test world an initial 229d covered 120d for exploration and 35d for closure. The patient kept 74d, the hospital had two receipts and the patient owed nothing. Substitute local currency amounts for your own game.

`target` is optional. A service default takes precedence over automatic selection. An automatic exploration needs a permitted organ-bearing part. Automatic closure chooses an eligible open site. The offer to another player names the chosen procedure and part. A changed choice requires a new offer. The paid booking keeps that choice even if the service default changes.

Phase tags alone do not send an orderly to stores. To exercise delivery, put the instrument in stores and add that exact item as a reusable service requirement with `hospital service set "Exploratory procedure" equipment add 1 reusable *<item-id>`. Keep the packs in theatre. Check that an available orderly brings the item selected by the service. Other tools beside it do not travel automatically. After use, check whether the doctor is holding the instrument before restocking.

For an interruption check on a fresh copy, use `hospital cancel <id>` during exploration, or take the remaining packs out of reach after the preparation phase. Compare the cancelled or failed request with the patient's actual condition and the ledger. After a stock failure, `hospital failures` should name the missing supplies as the reason and identify the site still needing closure. The original fee stands. Even interrupted exploration can leave the site open. Staff should check the closure requirement and remaining stock before arranging another visit.

A normal shutdown during preparation exercises a different path. If a worker finds the saved procedure unfinished and its live action missing, expect an interruption report. Check the patient after login. A recorded open site survives, but the hospital cannot decide from a fee or a preparation echo that a new one was opened.

### Prepare IV anaesthesia for closure

Use a separate visit in the [exploration and closure walkthrough](#follow-an-exploration-through-closure). Start with an awake patient who has an open site on the abdomen. The example uses a 35d closure fee. The values below are settings for the game simulation.

**Prepare the stock**

Choose a game drug with normal dose behaviour, a positive `Anesthesia` effect and the `Injected` vector. Use a dedicated liquid. Editing a liquid affects existing supplies that use it. If starting from scratch, an administrator can reproduce the test definitions below. New drugs already have the injected vector. Quote names with spaces and use the IDs shown in your own world.

```text
drug edit new "Harbour IV Anaesthetic"
drug set type intensity Anesthesia 100%
drug set metabolism 20%
drug show
drug close
liquid clone water "harbour iv anaesthetic"
liquid set drug <drug-id>
liquid set drugvolume 1%
liquid set injection benign
liquid edit
liquid close
loadliquid <solution-id> ivbag
```

`loadliquid` fills the remaining capacity of a local container. Start with one empty native IV bag, using its actual keyword in place of `ivbag`. The rehearsal used a 250 mL bag. Stock enough for the initial draw and the operation. The orderly looks for a disconnected, neutral bag. Every liquid in it must have a `Benign` injection consequence. A benign carrier can dilute the solution. Blood and additional drugs disqualify the bag.

Use [the same port arrangement as for blood services](#add-blood-collection-and-transfusion). Leave the drip in theatre and the bag and a spare cannula in one accessible supply room. Let the orderly collect the missing pieces. No extra `equipment add` entries are needed for the IV set.

**Set up the doctor and service**

The doctor needs [insertion and removal procedures](Health_System_Builder_Guide.md#hospital-iv-access) at the same peripheral site, such as the left forearm. Neither should require unconsciousness. Check the tools and consumables for **all three** procedures, including removal. A compatible, free cannula already on the patient avoids the insertion and removal steps. As manager, configure the service and inspect it.

```text
hospital service set "Surgical closure" anesthesia <drug-id> 1.25
hospital service set "Surgical closure" cannulation <insertion-procedure-id>
hospital service "Surgical closure"
```

The hospital uses the same game intensity target as direct injection. The editor accepts numbers above 0 and below 2.5. The dose calculation limits the effective target to 1.0 through 2.45 and uses 1.25 when no target was set. If staff report an invalid IV intensity, check `hospital service set "Surgical closure" anesthesia show` and reset the target with `hospital service set "Surgical closure" anesthesiaintensity 1.25`. Use `hospital service set "Surgical closure" cannulation clear` to restore the direct route. For a new line, check the [removal procedure's disposal setting](Health_System_Builder_Guide.md#hospital-iv-access) before stocking the theatre.

**Follow the patient**

1. Ask the patient to wear something covering the abdomen and another item elsewhere. Use a closure phase with `special exposed`. At reception the patient enters `hospital request "Surgical closure" target abdomen cash`.
2. Watch the orderly's delivery and the doctor's preparation. The operation site and the IV site can differ. Staff should set aside only the necessary clothing before starting the drip. Check `hospital operations` and `hospital requestshow <id>`. The request history records insertion when needed, the wait for the drug to take effect and the start of the main operation. If the hospital inserted the line, look for the operation's result before the separate removal outcome.
3. Allow time for the game drug to take effect. Staff wait up to a minute for the patient to become helpless or unconscious. The drip accounts for what the body is still absorbing. If the patient stays awake, check `hospital failures`, the drug's effect and metabolism, and the amount left in the bag. The closure pack should still be present.
4. After the operation, check the actual site outcome, one fee, one pack used and one return of the patient's belongings. Compare the litres delivered and retained in the request notes with the bag in stores. Use `look <bag>` to check its flow setting has returned to `Neutral` and that it has no remaining connections. A line installed for this visit should be removed. An existing line should be disconnected and left installed.

**Rehearse interruption**

On a fresh visit in a test world, use `hospital cancel <id>` while the drip is running and the doctor is still waiting. Check that the bag stops losing liquid, the drip is disconnected, the unused pack remains and the patient can retrieve their belongings in recovery. The booking fee stands once work has begun. Staff release a line installed for this visit and honour the selected disposal setting even on cancellation.

A manager using `hospital tasks cancel <task> <reason>` needs authority to cancel both the task and the visit. The hospital applies the same visit checks. If only removal remains, the completed operation stands.

To test an interruption after the pack has been spent, edit the one-phase Clinic Closure from the [clinic example](Health_System_Builder_Guide.md#build-an-exploratory-procedure-and-its-closure) on a disposable copy. Keep the pack requirement on the first phase. Add a second phase once, with enough time to observe both steps.

```text
surgery edit <closure-procedure-id>
surgery set phase 1 length 5
surgery set phase add 35 @ attend|attends to the surgical site on $1.
surgery edit
surgery close
```

For the restart checks, use a normal shutdown on each test visit. Give the staff time to deal with the [saved order](../Economy/Employment_Restart_and_Recovery.md) before logging the patient back in. Compare `hospital requestshow <id>`, `hospital ledger`, the patient's location and the actual remaining stock.

| When the server stops | What to check after restart |
| --- | --- |
| Waiting for the drug to take effect | The request reports interrupted preparation. The original draw stands. The worker leaves the closure pack unused. |
| Between two phases of the operation | A pack used in the first phase stays spent. The hospital reports an interruption. Inspect the site before paying for another attempt. |
| During removal of the temporary line | The operation keeps its recorded outcome. Check the access site, the cannula's disposition and recovery. The operation and its fee should each appear once. |

Check the patient's description for an open surgical site even if `health` lists no ordinary wounds. The timer on the site triggers the game's infection check and schedules another check. Waiting does not close the site. If it is still open, request closure on the same part without paying for another exploration.

### Plan several implant procedures in one visit

At Harbour General, a patient wants a power plant, a neural interface, a radio and a refrigerated pocket. The interface, radio and pocket each need a power connection. The patient also wants to control the radio and pocket through the interface. The hospital can book **nine procedures in one visit**.

**Offer the services**

Use active, standalone-capable services. Choose a current, holdable item prototype for each installation. It needs one implant placement component for the patient's body type. A cannula belongs to an IV service. The power source must be an implant power plant. A device receiving power needs an implant power supply. Use a neural link as the interface. Check the bodypart restrictions, available space after organs and other implants, and the power budget. The service supplies the device when the doctor starts that installation.

Give one doctor the knowledge to perform the whole visit. Use the actual procedure and prototype IDs from your world. These are example prices in the local currency.

```text
hospital service add installimplant 40d Power plant
hospital service add installimplant 35d Neural hub
hospital service add installimplant 50d Radio
hospital service add installimplant 45d Refrigerated pocket
hospital service add implantpower 10d Power connection
hospital service add implantinterface 12d Neural connection
hospital service add removeimplant 25d Removal
hospital service set "Power plant" implant <plant-prototype-id>
hospital service set "Power plant" procedure <install-procedure-id>
hospital service set "Power plant" anesthesia <drug-id> 1.25
hospital service set "Power plant" cannulation <insertion-procedure-id>
hospital service set "Power plant" equipment add 1 consumable <pack-prototype-id>
hospital service set "Power connection" procedure <power-procedure-id>
hospital service set "Neural connection" procedure <interface-procedure-id>
hospital service set Removal procedure <removal-procedure-id>
```

Repeat the plant setup with each device's own prototype. Configure the same [anaesthesia](#prepare-iv-anaesthesia-for-closure) for the connections and removal if you want to sell those separately. The hospital can combine services with compatible preparation. Supply enough consumables for all phases, including IV access and removal. If each installation spends one surgical pack and the orderly fetches packs from stores, request one on **each** installation service. Check its selector against the actual pack. The doctor can reuse the same instrument across phases.

For an inclusive price, create another installation service with its own price and prototype. Attach the included connections to that installation. The manager commands reject a supplied device or an included connection on a removal or a connection service.

```text
hospital service add installimplant 80d Connected radio
hospital service set "Connected radio" implant <radio-prototype-id>
hospital service set "Connected radio" procedure <install-procedure-id>
hospital service set "Connected radio" implantpower <power-procedure-id>
hospital service set "Connected radio" implantinterface <interface-procedure-id>
```

Set up the same preparation and supplies. The customer must choose both partners immediately after selecting this radio. Each follow-up appears as `included`. The 80d covers all three lines. Use separate connection services instead if you want the customer to choose whether to buy each one.

**Book the visit**

1. At reception, enter `hospital implants`. Choose a service with `hospital i <number>` and then choose a site from the next screen the same way. A client with MXP can select the displayed numbers. Check the current list at each prompt.
2. Queue the plant, hub, radio and pocket. Pick a site with enough space for each. Each planned item gets a line number. Two radios of the same model can have different connections. An existing implant has its own item number.
3. Choose the power service three times. Select the hub, radio and pocket in turn, each paired with the plant. Choose the neural service twice to link the radio and pocket to the hub. For an installation with included connections, queue the plant and hub first.
4. Check the running total. `hospital i back` leaves a selection or quote. `hospital i undo` drops the last service with its included work. `hospital i remove <line>` drops an earlier service. Remove dependent connections first. `hospital i clear` empties the queue and `hospital i quit` discards the draft. Neither cancels a paid request.
5. Enter `hospital i checkout cash`, `hospital i checkout debt` or `hospital i checkout with <card>`. All services must permit debt to use the patient's account. Review any bank fees. For this example the four installations cost 170d, three power connections cost 30d and two neural connections cost 24d. The total is **224d**. The preview takes no payment and makes no implants. A price, prototype revision or selection change requires a fresh review.
6. Enter `hospital i confirm` once. Check `hospital i status` or `hospital i status <request-id>` for the itemised patient receipt. Staff can use `hospital requestshow <id>` to compare the same lines with the procedure history. Use `hospital i help` to review the controls.

**Check the result**

Check one fee, one request, one linked task and one recovery transfer. Use `implants <patient>` as an administrator to inspect actual installations and connections. The patient may need to switch on the power source before using `implant status`. A connected device still needs sufficient power. Installation opens its site. Removal and connections need access at every affected site. For existing devices, book [exploration and closure](#follow-an-exploration-through-closure) as needed. Several operations at one open site share a closure requirement.

To replace a device, choose removal and select its exact item, then queue the new installation and any connections. The planner credits the space released at that site. Removal disconnects the old device. Check the returned belongings for that item. When clothing and a device travel together, look in the bundle in recovery. Staff can use `locateitem !<item-id>` to verify each item's location before anyone picks it up. In the Harbour General example, `get apron bundle` retrieves the apron without taking the old radio. The new device has a different item number and needs its own connections.

In a disposable rehearsal, have a manager use `hospital cancel <request-id>` during a later procedure. Check the [recovery record](../Economy/Employment_Restart_and_Recovery.md#hospital-bookings) against the patient's devices, the doctor's hands, the remaining packs, the IV gear and the patient's belongings. Completed changes and the fixed fee stand. The queue does not resume on its own.

### Compare stabilisation and full treatment

Use two separate test patients. Give each a visible bleeding wound that the game can bind, close, clean and tend. Check what the doctor can see before booking. The first visit will change what the second service can do if you reuse the same patient.

**Set up the comparison.** Use the four services above. The Wayfarer rehearsal used pence and the following prices. Substitute your own service names and currency. The two combined services already exist.

```text
hospital service set "Trauma binding" price 7d
hospital service set "Wound closing" price 13d
hospital service set "Wound cleaning" price 11d
hospital service set "Wound tending" price 17d
hospital service "Stabilisation"
hospital service "Full Treatment"
```

Leave all four active with offering mode `both` or `combined`. A `standalone` service is excluded. If two eligible services have the same type, the hospital takes the lowest sort order, then lowest price, then lowest service ID. The chosen service supplies both the rate and the equipment requirements. A deliberately free component is valid.

Put one stocked Trauma, Close, Clean and Tend item in the theatre, each with ten uses. Use a doctor who can reach the patients, an empty theatre and a recovery room. For a separate delivery test move some stock to one connected supply room and provide an eligible supply worker. Keep sufficient uses for every expected application. One multi-purpose item with one remaining use cannot cover two phases. To test allocation, put out just a single-use dressing and a single-use kit that can both bind and close. Stabilisation should spend the dressing first and save the kit for closing. Supply returns and retries depend on the ordinary treatment commands. Keep compatible antiseptic and anti-inflammatory stock for patients who need those treatments. Leave transfusion out of this comparison. To add it later, enable a transfusion component for combined care and [stock the IV equipment](#add-blood-collection-and-transfusion). Full treatment considers any deficit. Stabilisation considers a patient below 75% of their game blood volume. A started transfusion is one component charge even when the doctor changes bags.

**Run the visits.** At reception, each patient can use `hospital debt pay 100d cash` to prepay, then `hospital debt` to check the credit. Start with fresh stock for each visit if comparing the counts below. Let the first worker finish and release the theatre.

| Patient command | Successful first attempts for one eligible wound | Total charged | Credit left |
| --- | --- | ---: | ---: |
| `hospital request "Stabilisation" debt` | Bind 7d, close 13d | 20d | 80d |
| `hospital request "Full Treatment" debt` | Bind 7d, close 13d, clean 11d, tend 17d | 48d | 52d |

Check the start messages, `hospital debt` and the remaining uses. In the four-item example the first visit used one dressing and one suture. The second used one of each item. An antiseptic can replace a regular cleaning. Tending and anti-inflammatory care are separate applications when both are indicated. Full treatment can also relocate an eligible fracture when that service is enabled. For example, a patient who needs anti-inflammatory care as well as ordinary tending adds a second 17d application to the full visit. That brings the bill to 65d and leaves 35d credit. The examples assume each command starts and succeeds on the first attempt.

The hospital checks the patient's account before each phase. A positive balance is debt and a negative balance is prepaid credit. Credit is used first, then the available debt allowance. The price locks when that phase starts, even if the builder changes rates before the next worker turn. Repeated attempts during a phase can use more supplies. The patient receives the recorded total when the visit ends, including after an interruption. Use `hospital debt` to distinguish credit left from money owed. As manager, compare `hospital requestshow <id>`, `hospital operations` and the actual patient location after the next worker turn.

**Check interruptions on separate copies.**

- Give a new account a 200d debt limit and 100d credit. Set closing to 300d. After binding, 293d is available. Closing should be refused with 93d prepaid and its stock untouched. Restore the original price after this check.
- Use `hospital cancel <id>` while the doctor is still binding. Expect the action to stop and the started charge to remain. If the timer has not fired, the dressing still has ten uses.
- Save and restart during an active phase. Allow the worker to act before reconnecting the patient. Check `hospital failures`, the receipt, the patient's room and the remaining stock. If the request failed while the patient was offline in theatre, look for `Recovery on return`. The original player should reach recovery on login if still in that theatre. An interrupted phase must not advance or charge again. A saved, normally finished phase can be skipped on the next turn. See [recovery checks](../Economy/Employment_Restart_and_Recovery.md#hospital-bookings).

### Arrange an examination for another patient

Bring two players to reception with the hospital open and a doctor available. Have the requester carry the fee. In this example the price is 12d, which the local currency may display as `1/-`.

1. As the requester, enter `hospital request "Medical examination" for <patient> cash`. Both players should see the hospital, service and payment terms. The patient also sees who made the offer. No request number, account charge or payment exists yet.
2. As the patient, enter `accept ?` to review the offer. Use `accept hospital` or `decline hospital` within two minutes. Only one hospital offer can be pending for you. A decline or timeout ends it without payment.
3. Try changing the price to 18d as a manager with `hospital service set "Medical examination" price 18d` before the patient accepts. The old offer should fail. Restore the original price with `hospital service set "Medical examination" price 12d`. Try again with one person leaving reception before acceptance. Check `hospital requests` and `hospital ledger` for unintended changes.
4. Make a fresh offer and stay together at reception. Accept it once. Both players should receive the same request number. The requester should be down 12d and the patient should have no new debt. A second `accept hospital` should find no matching offer. Staff can follow that number with `hospital requestshow <id>`.
5. Once the examination finishes, try `hospital request "Medical examination" for <patient> debt`. Check that the service permits debt and that the patient has enough prepaid credit or an adequate limit. For a new patient in this example a manager can set `hospital maxdebt 100d` **before** creating the account. Check `hospital debt` as the patient. The charge belongs to the patient even though someone else made the request.

For a bank payment use `hospital request "Medical examination" for <patient> with <item>`. The requester must keep the same authorised item accessible until acceptance. Only the requester sees any quoted withdrawal fee. Changes to the fee or account require a fresh offer. A manager offering `waive` must still have that authority when the patient accepts. A cash payment requires enough accessible coins and exact change.

For other services, include `target <bodypart>` or `params <arguments>` before `for` and check the displayed target. Combined treatment can charge the patient's account as each component starts, with no fixed total. Donation pays only after successful collection under the hospital's stock policy. A helpless patient can be enrolled by someone else only if the service explicitly permits emergency presumed consent. An able patient still gets the offer under either policy.

Pending offers expire on restart. If a booking fails to save, make a fresh offer once the problem is resolved. If either player missed a receipt, have staff check the active requests and payment records first. Cancelling an accepted request is a separate action and can leave charges in place.

### Check the last use of a bank card

This optional test uses a hospital **without** a linked bank account. In a disposable world, create a `BankPayment` component with `comp edit new BankPayment` and `comp set uses 1`. Submit and approve it. Add the approved component and a holdable component to a small item with the noun `card`, then submit and approve the item. Record the item prototype ID. A maximum of zero uses means unlimited.

As an administrator at the test branch, use the hospital's economic zone. The example assumes that zone uses pounds. The branch command toggles the current room. `AlwaysTrue` allows any character to open this type of account, so use your world's eligibility rule outside the test.

```text
bank edit new "Harbour QA Bank" HARBQA <economic-zone-id>
bank set branch
bank set type add "Harbour Personal"
bank set type "Harbour Personal" canopen character AlwaysTrue
bank set type "Harbour Personal" paymentitem <card-prototype-id>
bank set type "Harbour Personal" numberitems 1
bank set type "Harbour Personal" withdrawfee 1d
bank set type view "Harbour Personal"
bank close
```

As the requester, hold enough coins, open an account with `bank open "Harbour Personal"`, then use `bank accounts` to find its number. Run `bank deposit <number> 24d` and `bank requestitem <number>`. Return to reception with the issued card. Offer the 12d examination with `hospital request "Medical examination" for <patient> with card`. Check the extra 1d fee on the requester's screen.

Drop the card before the patient accepts. Verify the refusal and the unchanged account with `bank account show <number>` at the branch. Pick the card up, make a fresh offer and have the patient accept. With these fees the account should have 11d left. Check `bank transactions <number>` for the 12d payment and 1d fee, `hospital ledger` for one 12d credit, and `inventory` for removal of the spent card. See also [bank payment items](Shop_and_Banking_Builder_Guide.md#optional-payment-items).

## The hedge witch's cottage and remedy shop

The cottage needs one healer, one public counter, a private treatment room and a supply cupboard. Give it a small menu of wound care and one **prosthetic-fitting procedure**. A fitted carved hand is a concrete surgical service a low-technology healer can provide without an IV system or follow-up invasive closure. The shelves can sell both a topical pain remedy and a specific antidote. Keep one set of loaded items for treatment and a separate set for sale.

### Offer bedside care and a simple operation

Create a hospital from the counter. In this plan the treatment room also serves as recovery and the healer waits near the public counter between patients. Attach a fresh hospital worker AI to the witch using the doctor example above and grant the `doctor` capability. For this one-worker example, also enable `orderly` on her AI. A medical worker's contract grants authority to deliver care. Grant supply preparation separately so she can fetch her own supplies. Staging all supplies in the treatment room keeps the initial one-worker test simple.

```text
hospital create "Hedge Witch" <economic-zone-id> none
hospital close
hospital room add staff here
hospital room add theatre <treatment-room-id>
hospital room add recovery <treatment-room-id>
hospital room add supply <cupboard-room-id>
hospital employ <witch-npc>
hospital contracts
hospital contracts delegate <witch-contract-id> grant PrepareMedicalSupplies
hospital contracts delegate <witch-contract-id> show
hospital service add bind 3cr Linen binding
hospital service add close 5cr Stitching a wound
hospital service add tend 4cr Herbal aftercare
hospital service add prosthetic 12cr Carved hand fitting
```

Make a [functional wooden hand](Health_System_Builder_Guide.md) for a specific sever location. Give it a description such as `a carved wooden left hand`. The fitter can target it as `carved` because that word appears in the description she sees. Use a distinct word for the right hand. A prototype keyword alone may be absent from the fitter's view.

Choose a medical knowledge the witch can learn. Tag a **separate** holdable tool, such as a wooden fitting clamp. Place it in the treatment room or give it to the witch. A tool in the cupboard needs a matching service equipment requirement and someone able to deliver it. The phase tag by itself does not order a delivery.

```text
surgery edit new InstallProsthetic <body-id> <knowledge-id> "Hedge Medicine" "Hedge Hand Fitting" "fitting"
surgery set trait <surgery-skill-id>
surgery set phase add 15 @ check|checks the fit for $1.
surgery set phase 1 held <fitting-tool-tag>
surgery set phase add 15 @ adjust|adjusts the straps for $1.
surgery set phase 2 held <fitting-tool-tag>
surgery edit
surgery close
giveknowledge <witch-npc> <knowledge-id>
hospital service set "Carved hand fitting" procedure "Hedge Hand Fitting"
hospital open
```

To test a tool change, give a wooden measuring rule its own tag and put it in the treatment room. In the example above, phase two has exactly one inventory action. Replace that action and name each tool in its phase message. Check the action numbers with `surgery show <procedure-id>` before editing an existing procedure.

```text
surgery edit <procedure-id>
surgery set phase 2 removeinv 1
surgery set phase 2 held <measuring-rule-tag>
surgery set phase 1 emote @ check|checks the fitting of $1 using $i1.
surgery set phase 2 emote @ measure|measures the final alignment for $1 using $i1.
surgery edit
surgery close
```

### Fit a carved hand

Use a living patient missing the left hand at the device's attachment point. The sever must be visible and free of obstructing clothing and any existing prosthesis. At the public counter, give the witch the carved hand. She must keep it in hand and have a spare hand for the clamp, or already hold both. The patient can then book one attempt.

```text
hospital services
hospital request "Carved hand fitting" params carved cash
```

The receipt names the item, its ID, its function and the site. The counter uses `carved` to search the fitter's hands. A hand in a cupboard or in the patient's inventory cannot fill this order. If several fitters have matching devices, use a more specific selector. A service can supply a default with `hospital service set "Carved hand fitting" parameters carved`. To pay for someone else, add `for <patient>` before `cash`. A patient asked to consent can use `accept ?` to check the device and price before `accept hospital`.

The fee covers one attempt. After booking, cancellation, a failed check or interruption leaves that charge in place. The fitter can put down a tool from an earlier phase to pick up the next one. A passing fit moves the original device to the patient. No IV access or surgical closure is required. If the treatment room also serves as recovery the patient stays there.

In a disposable world, have a manager check `hospital operations` and `hospital requestshow <id>`. Use `locateitem !<item-id>` to follow the original device. Try each check with suitable starting conditions.

| Check | Expected result |
| --- | --- |
| Offer the right hand to someone missing the left, try an intact site, or remove the only clamp | No charge, request or task. Restore the correct hand and tool before continuing. |
| Leave the clamp in the treatment room and fill the witch's spare hand | The counter refuses the fitting. Free that hand or give the witch the clamp instead. |
| Run `hospital cancel <id>` between phases | The fitter stops. The unattached hand stays with its holder. Check the fee and recovery room again after the final phase would have run. |
| Shut down normally during a new fitting, then restart before the patient logs in | Inspect the stopped order and the patient's recovery on login. No worker repeats the fitting or charges for it again. |
| Complete a fresh fitting, then log out and restart | Check the same item ID on the patient. With a functional hand and no other restrictions, try holding two objects at once. A cosmetic hand changes appearance only. |

For a direct comparison, put a lightweight token in the treatment room. Keep one pile of coins in the remaining hand and try `get token` before and after fitting. Free both hands before using `detach carved`. Return the device to the fitter, pick up the coins and try the token again. The [recorded cottage visits](../Core/Engine_Maturity_Audit_20261114.md#hedge-witch-prosthetic-fitting-14-december) include this check and a second paid fitting.

For ordinary wound care, `hospital request "Stitching a wound" cash` uses the Close treatment on a suitable stabilised wound.

### Open the apothecary counter

The witch can run a hospital and a shop from the same counter. Give the apothecary a separate employment contract with the shop. In this example the hospital keeps its own supply cupboard and a healer. A second NPC makes and buys goods for retail.

Use the health guide to build [Moonleaf salve and Mothberry remedy](Health_System_Builder_Guide.md#make-a-herbal-remedy-a-poison-and-its-antidote) and a [two-use Trauma dressing](Health_System_Builder_Guide.md#build-a-dressing-and-matching-supplies). Approve the components and their holdable prototypes. The dressing at the counter and the one in the hospital can use the same prototype. They must be separate live items.

Stand at the counter. Use your room directions, current prototype IDs and local currency. Here `d` is the cottage's denomination. For a property, arrange the owner or leaseholder's claim as described in [shop setup](Shop_and_Banking_Builder_Guide.md#create-the-shop-and-give-it-a-stockroom).

```text
shop create "Hedge Witch Remedies" <economic-zone-id>
shop extend west stockroom
shop merch new salve <salve-prototype-id> 4d
shop merch set reorder off
shop merch close
shop merch new remedy <remedy-prototype-id> 6d
shop merch set reorder off
shop merch close
shop merch new dressing <dressing-prototype-id> 2d
shop merch set reorder off
shop merch close
```

For an initial test, load one item at a time, stock it and put it down on the shop floor. For example, use `item load <salve-prototype-id>`, `shop stock salve` and `drop salve`. Start with two salves, three remedies and three dressings. Check `shop merch list` and the customer's `list`. Place two more dressings in the hospital cupboard without stocking them for sale.

### Make salve and buy finished remedies

Use the stockroom as the workshop in this small shop. Give it four loose, holdable Moonleaf preparation parcels. Build a [craft](Crafting_System_Builder_Workflows.md) with one parcel input and one product matching the approved salve profile. This recipe assumes each parcel includes its jar. Substitute a skill and visibility prog available in your game.

```text
craft edit new
craft set name Prepare moonleaf salve
craft set category Apothecary
craft set blurb Prepare a jar of moonleaf salve from one preparation parcel.
craft set action preparing moonleaf salve
craft set progress a moonleaf preparation in progress
craft set appear AlwaysTrue
craft set check 1 Herbalism Normal
craft set threshold Failure
craft set input add simple
craft set input 1 item <parcel-prototype-id>
craft set input 1 quantity 1
craft set product add simple
craft set product 1 item <salve-prototype-id>
craft set product 1 quantity 1
craft set phase add 5 "@ carefully blend|blends $i1 into a smooth salve."
craft set phase add 0 "@ finish|finishes preparing $p1." "@ discard|discards the spoiled preparation."
craft set failphase 2
craft show
craft edit submit
```

Review and approve the recipe. Confirm it is Current. In a separate, reachable shop stock four real remedies of the same prototype at 3d each. Disable automatic reordering there too. The apothecary has no recipe for this second line.

Give the [EmploymentWorker](Employment_Hosts_Builder_Guide.md#give-an-npc-the-employmentworker-ai) NPC the ordinary craft skill and access, usable hands, `CanCraft`, `CanDeliverItems` and `CanPurchaseCommodities`. Inspect `shop contracts delegate <contract-id> show` for `ManageCraftRules`, `ManageDeliveryRoutes`, `ManageStockRules` and `ApprovePurchases`. A supervisor can evaluate goals for an ordinary employee. For a single NPC who checks the goals as well as doing the work, use a manager contract with `CanManageEmploymentHost` and tasking enabled. This grants broader authority, so choose the role deliberately. The manager in this example needed an explicit `ApprovePurchases` grant even with the manager capability.

For a fresh AI and an unassigned NPC, the following commands set up that manager. Use the shop currency and a worker who knows the recipe. Check `ai show` first because each capability command toggles a setting. A new employment worker already has `CanDeliverItems`. If the AI is shared by other NPCs, make a separate one for this role.

```text
ai edit new employmentworker ApothecaryWorker
ai set host shop
ai set currency <shop-currency>
ai show
ai set capability manager
ai set capability CanCraft
ai set capability CanPurchaseCommodities
ai set capability CanHandleCash
ai show
ai close
ai add ApothecaryWorker <nearby-npc>
shop contracts assign #<npc-id> manager
shop contracts delegate <contract-id> show
shop contracts delegate <contract-id> grant ApprovePurchases
```

The cash-handling capability is for the optional opening contribution. If the purchasing balance is already funded, skip it. Check the contract again after funding and remove temporary `WithdrawBusinessCash` authority with `shop contracts delegate <contract-id> revoke WithdrawBusinessCash`.

[Fund the shop](Shop_and_Banking_Builder_Guide.md#fund-a-worker-from-a-separate-coin-pile) with 3d of spendable business funds. As a customer, buy a remedy and a dressing. This leaves two of each line for sale. Inspect `shop info` and both shops' counts before creating the two goals.

```text
shop goals draft new craftstock "Keep salves for sale"
shop goals draft cadence 1h
shop goals condition stock merch salve below 3
shop goals condition item <parcel-prototype-id> in <stockroom-id> atleast 1
shop goals step station <stockroom-id>
shop goals step craft <craft-id>
shop goals step stocktransfer to self merch salve destination <counter-id>
shop goals draft show
shop goals draft finalise

shop goals draft new buystock "Keep remedies for sale"
shop goals draft cadence 1h
shop goals condition buystock remedy below 3 from <supplier-shop-id> max 3d
shop goals draft show
shop goals draft finalise
```

The first goal runs one craft when both conditions hold. The last step registers the actual jar for sale. The second buys the whole shortfall from the named shop. To test a refusal, try a separate 2d cap first. Check that the goal reports the excessive price, creates no order and spends nothing. Use `shop goals cancel <test-goal-id>` before authorising the 3d one.

Wait for the manager's normal checks or use `shop goals evaluate` as an authorised player. For a short unattended test, use `1m` in place of `1h` on both goals and leave them to the NPC. Inspect `shop goals show <goal-id>` and `shop tasks show <task-id>`. A successful batch leaves three parcels, three retail salves, three retail remedies and three remedies at the supplier. The purchasing balance falls by 3d and the supplier receives 3d. A further evaluation with full shelves should create no work. [Finished-stock purchasing](Shop_and_Banking_Builder_Guide.md#buy-finished-stock-from-a-supplier) explains the cap, hand space and retry behaviour.

### Check sales and hospital supplies together

Choose plain dressings for automatic wound care. A single component may support multiple actions. A dressing with a medication link requires an explicit choice by a clinician, and the hospital cannot reserve it for automatic treatment. Keep separate supplies for independent actions. The [bedside supply guide](../Health/Medical_Supplies_and_Medicated_Treatments.md) shows how to check the remaining uses and compare treatment difficulty.

1. Record stock, the customer's coins, register contents and both shops' purchasing balances. Save and restart. Wait for another manager check. Verify that the same items remain for sale and the order was paid once. Cancel the craft goal with `shop goals cancel <craft-goal-id>`.
2. To test a shortfall with an empty purchasing ledger and no linked bank funds, buy one remedy for 6d. Leave the purchase goal running for another check. The goal should report insufficient funds. The sale adds 6d to the till, but the supplier should still have three remedies and there should be no new task. Use `shop goals cancel <purchase-goal-id>` before selling the rest.
3. As a customer with a free hand, use `list` and `buy salve`. Apply part with `apply salve self <bodypart> 1g`. A new 10g jar should have 9g left. Verify a bought remedy with `swallow remedy` on a test character affected by the fictional Mothberry Blight. Check the symptom after absorption. Check item identities if older stock sells first.
4. Check that the cottage offers Linen binding individually. The test charged 3d. If you followed the bedside example, adjust the price with `hospital service set "Linen binding" price 3d` in the test currency. If the service is missing, use `hospital service add bind 3d Linen binding`.
5. Leave the customer's dressing at the shared counter and the remaining retail dressings on sale. Save a copy of the test world before introducing the injury. An unattended patient can die while the game runs. As soon as the patient is eligible, use `hospital request "Linen binding" cash`. The healer should fetch a hospital dressing, spend a use on binding and leave both the customer's dressing and the retail stock untouched. Verify the hospital received the service fee separately from shop sales.
6. Save and restart. Check the remaining cream, consumed pill, dressing uses, balances, completed request and task history. See [the recorded cottage run](../Core/Engine_Maturity_Audit_20261114.md#hedge-witch-the-cottage-apothecary-14-december).

### Buy ingredients from players and suppliers

Try this on a copy of the cottage with the counter open, the same recipe and a staffed stockroom workshop. Finish or cancel the earlier goals first. Begin with no salves for sale and no loose parcels in the stockroom. The supplier needs saleable parcels of the recipe's prototype at 1d each. Leave the healer's cupboard alone.

1. Follow [buy workshop supplies from players](Shop_and_Banking_Builder_Guide.md#buy-workshop-supplies-from-players) with a 4d parcel profile, a 50% buy price and `shop merch set maxamount 1`. Set sales off and buying on. Give the shop enough cash to pay 2d. Separately, fund the worker's purchases with 1d for a parcel and, if testing the finished remedy too, another 3d.
2. As a player, hold an eligible parcel. Try `list buying parcel` and `sell parcel`. Verify the player receives 2d and the same item reaches the stockroom. Check `list buying` again. A second `sell parcel parcel` should leave the seller's next parcel and balance unchanged. The parcel must not appear on the sales list.
3. As the manager, set up the following order. Let the worker check it once while the player's parcel is still there. Look for the named profile, its current quantity, the target of one and no supplier charge.

```text
shop goals draft new buyinputs "Keep a parcel ready"
shop goals draft cadence 1m
shop goals condition buyinputs parcel below 1 from <supplier-shop-id> max 1d
shop goals condition stock merch salve below 2
shop goals draft show
shop goals draft finalise
```

4. Set up the craft. It needs both a shortage of finished salve and a parcel in the stockroom.

```text
shop goals draft new craftstock "Make two jars of salve"
shop goals draft cadence 1m
shop goals condition stock merch salve below 2
shop goals condition stock inputs parcel atleast 1
shop goals step station <stockroom-id>
shop goals step craft <craft-id>
shop goals step stocktransfer to self merch salve destination <counter-id>
shop goals draft show
shop goals draft finalise
```

5. Watch `shop goals show <goal-id>` and `shop tasks show <task-id>`. The worker should make the first jar from the player's parcel. Once the replacement parcel has been paid for and delivered, cancel the input goal with `shop goals cancel <input-goal-id>` if you want to test just one order. The shelf condition prevents later replenishment once two jars are on sale. Omit that extra condition and leave the goal active if you want to keep a spare parcel at all times. Check that the second jar uses the supplier's parcel and that the offer to players opens again.
6. To test a finished product the worker cannot make, use the separate `buystock` goal above with `remedy below 1` on an empty shelf. A missing ingredient or a failed craft never authorises a finished purchase by itself. Save, restart and check the same stock and balances after another manager check.
7. With the input order cancelled, sell the previously refused parcel to the cottage. Buy one 4d salve. On the next check the employee can use the player's parcel to replace that jar, even with an empty purchasing ledger. Verify the identity of the jar bought and its replacement. If a craft fails, inspect the work and remaining supplies before repeating the test.

Use a longer cadence for normal play. This example deliberately pays players more than the supplier charges to distinguish the two transactions. Price real offers with resale and travel in mind.

## When a request stalls

| What you see | Where to look |
| --- | --- |
| The counter lists no usable care | Stand in the flagged waiting room, inspect `hospital info` and the service's active and offering settings. Check that the hospital is open. |
| “No medical employee available” | Check the active contract, medical authority, hospital AI capability, tasking flag, current worker state and other assignments. |
| Tools exist somewhere in the building | Check the exact prototype or tag, remaining consumable quantity, room role, worker access, theatre reservations and an eligible employee for supply staging. |
| The surgeon knows the procedure but a request fails | Check body type, target arguments, eligible injury or missing part, medical knowledge, reachable phase tools, and anaesthesia or recovery requirements. Compare with performing the procedure directly. |
| A payer is refused or a cancellation retains a charge | Inspect prepaid credit, the debt ceiling and the request's billing history. Compare a pending request with one that has already received treatment. |
