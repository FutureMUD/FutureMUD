# FutureMUD Health System: Medical Interactions

## Operator capability during treatment

Manual bedside actions check usable manipulators before starting. Binding, cleaning, suturing, tending, CPR, tattooing, butchering, skinning and surgery effects recheck before delayed steps and stop if capability is lost. Item configuration also rechecks target/tool access. `PerformProcedure` rechecks full start feasibility; its ongoing effect checks capability without rerunning preflight for already consumed resources.

Actorful syringe injection and topical application check item access, patient colocation and the target bodypart before dosing. Silent feeding/drinking/swallowing and low-level wound treatment remain result primitives: patients need no working hands to receive care. See [Physical Manipulation Audit](../Items/Physical_Manipulation_Audit.md).

## Scope
This document covers the player-facing and builder-facing interaction surfaces around health:

- health commands in `HealthModule`
- treatment items and treatment types
- wound care flow
- surgery and surgical procedures
- CPR and defibrillation
- drugs, dosing, metabolism, and drug-driven effects
- economy-mediated hospital service requests

## Command Surface
The `HealthModule` command set is the main interaction layer for live medical play.

| Command group | Current commands | Main purpose |
| --- | --- | --- |
| Inspection and assessment | `vitals`, `health`, `wounds`, `wound`, `triage` | Read visible health state, pulse and breathing, or deeper wound information |
| Bedside wound care | `bind`, `cleanwounds`, `suture`, `tend`, `relocate`, `dislodge`, `repair` | Stabilize bleeding, clean or close wounds, tend healing, relocate bones, remove lodged objects, repair robot-like injuries |
| Item-mediated drug delivery | `apply`, `inject` | Use held items such as creams and syringes to deliver drugs through targeted bodypart interactions |
| Surgery and implants | `surgery` | Run formal procedures, robot maintenance procedures, and implant systems |
| Economy-mediated service requests | `hospital` | Procure treatment through hospital employment tasks and paid medical-service requests |
| Rescue medicine | `cpr`, `defibrillate` | Attempt to restore breathing or circulation when a patient is non-responsive |
| Administrative or force tools | `infect`, `cure`, `sever`, `unsever`, `exsanguinate`, `installimplant`, `powerimplant`, `connectimplants`, `implants` | Directly manipulate health state for testing, administration, or special gameplay flows |

## Treatments
### Core model
Treatments are not hard-coded to individual items. Instead, items expose treatment behavior through `ITreatment` and `TreatmentGameItemComponent`.

The [bedside supply guide](Medical_Supplies_and_Medicated_Treatments.md) includes the player commands, a builder example, a stage comparison and the recovery procedure. At runtime a treatment item answers these questions.

- does it support a given `TreatmentType`
- how does it modify the base difficulty
- how many applications remain and how many the component can hold
- whether using this item requires an explicit choice

That allows the same wound logic to work with many item definitions, while builders can vary quality and available treatment modes through component prototypes.

### Treatment matrix
| Treatment type | Supported wound families | Typical player surface | Typical check or item support | Notes |
| --- | --- | --- | --- | --- |
| `Trauma` | `SimpleOrganicWound`, `RobotWound` | `bind`, trauma-oriented procedures | Treatment-capable bandages, tourniquets, trauma kits, `BindWoundCheck` for bedside binding | Controls bleeding or fluid leakage |
| `Clean` | `SimpleOrganicWound` | `cleanwounds` | Cleaning-capable treatment items, `CleanWoundCheck` in stock skill data | Usually blocked while the wound is still bleeding |
| `Antiseptic` | `SimpleOrganicWound` | `cleanwounds` or antiseptic item use | Antiseptic-capable treatment items | Adds antiseptic protection after cleaning succeeds |
| `Close` | `SimpleOrganicWound`, `RobotWound` | `suture`, some surgery phases | Suture items, sealing tools, `SutureWoundCheck` for organic closure | Requires prior stabilization |
| `Tend` | `SimpleOrganicWound` | `tend` | `TendWoundCheck`, tending effects, treatment items that support tending | Improves later healing rather than acting as immediate closure; the timed wound-care flow can also use anti-inflammatory treatment items when the wound qualifies |
| `Remove` | `SimpleOrganicWound`, `RobotWound` | `dislodge` | `RemoveLodgedObjectCheck` | Required before several other treatment types become valid |
| `Relocation` | `BoneFracture` | `relocate` | `RelocateBoneCheck`, `RelocatingBone` effect | Handles relocation of displaced fractures, including when the operator targets an external bodypart that contains the broken bone |
| `Set` | `BoneFracture` | Item-driven immobilization | Splints, casts, or other immobilizing items | Implemented as item support; `BoneFracture.Treat` explicitly rejects direct `Set` calls |
| `SurgicalSet` | `BoneFracture` | Surgery | `SurgicalSetCheck`, surgical procedure support | Reinforces or surgically sets fractures |
| `Repair` | `RobotWound`, item-health paths | `repair` | Repair tools and repair-capable items | Mechanical analogue to organic closure and healing; this is the bedside layer, not the full robot surgery replacement path |
| `Mend` | Organic, fracture, robot, and other wound paths where supported | Usually magical or special recovery effects | Healing checks and non-mundane effects | Represents supernatural or otherwise exceptional recovery |
| `AntiInflammatory` | `SimpleOrganicWound`, `BoneFracture` | `tend` when suitable treatment items are available | Bodypart-scoped `AntiInflammatoryTreatment` effect, anti-inflammatory-capable treatment items, currently resolved with `CleanWoundCheck` quality logic in the wound-care flow | Reduces pain and swelling without closing damage, and persists as a timed saving effect on the treated bodypart |

### Treatment sequencing
The system intentionally enforces medical order of operations.

Common organic sequence:

1. Stop bleeding with `Trauma`.
2. Remove foreign objects if needed.
3. Clean or antiseptically treat the wound.
4. Close the wound if appropriate.
5. Tend the wound to improve healing quality and, when appropriate, apply anti-inflammatory relief to reduce lingering pain.

Common fracture sequence:

1. Relocate the fracture.
2. Immobilize it with `Set`, or surgically reinforce it with `SurgicalSet`.
3. Allow healing ticks to progress.

Immobilisation is derived from actual wear state. A splint or cast only affects fractures whose bones lie beneath its selected wear profile, and taking it off removes the healing benefit. Failed relocation attempts report the failed treatment but do not claim an additional pain effect unless the runtime has actually applied one.

Common robot sequence:

1. Stabilize fluid leakage with `Trauma` or `repair`, depending on what the wound currently allows.
2. Remove lodged debris if needed.
3. Use bedside `repair` for ordinary mechanical damage that does not require opened chassis access.
4. Escalate to robot surgery when the job requires exploratory access, chassis closure, limb detachment or reattachment, or organ extraction and replacement.

That sequencing is one of the main gameplay-design choices in the subsystem.

### Timed bedside actions

Use `using <held item>` with `bind`, `cleanwounds`, `suture` or `tend` to choose a supply. `bind` and `cleanwounds` also accept `noitems`. Ordinary plans can gather replacement supplies between wounds. A specific selection stays pinned to that item. The action rechecks manual ability, authority, patient, site and item access at the bedside and again after the check. A raw `Impossible` never participates. The best compatible adjusted difficulty for that wound enters the ordinary check once. `UseLegacyBedsideTreatmentDifficulty` restores the raw check for tuning.

For a simple organic wound, `BedsideTreatmentStep` records an attempt before rolling. The wound decides whether material was applied. A major failure to bind or close spends nothing, while failed cleaning spends the applied charge. Only contact with the configured action of an explicitly selected linked supply delivers its `Touched` dose. The stock, wound data, disposition and dose are committed together before callbacks or deletion. `refillkit` moves whole uses between compatible supplies. Standalone creams, surgery, fractures and mechanical repair retain their own consumption paths.

Health status recalculation evaluates wounds, updates bodypart and organ damage effects, and then rechecks consciousness and other character state so newly critical organ function is reflected immediately.

### Economy-mediated hospital requests

At a shared counter, automatic wound care uses eligible unowned treatment supplies or ones owned by the hospital. A dressing on sale, one a customer has bought, or one inside a customer's bag cannot satisfy a hospital supply check. The same rule applies when counting supplies, staging a delivery, choosing from held items and repeating a delayed application. The native action retains the hospital identity for supply selection after its temporary patient permission expires. Automated phases exclude linked supplies and items with ambiguous pools. The worker must retain medical authority, the assigned task and its active treatment phase until completion. A reserved supply grants no consent.
The `hospital` command lives on the economy command surface, but it deliberately reuses the health runtime instead of defining a separate medical model. Hospital services can queue employment tasks for binding, wound cleaning, wound closing, tending, bone relocation, bone setting, configured surgical procedures, configured implant procedures, surgical-family procedure services, blood donation, blood transfusion, and automatically maintained stabilisation and full-treatment requests.

Hospital services have an offering mode. Standalone-capable services appear in player service lists and can be requested directly. Combined-only services stay hidden from ordinary patient lists but remain visible to hospital managers and can be used as component services for stabilisation or full-treatment planning and usage billing. Standalone-and-combined services do both. Explicit surgical-family services mirror `SurgicalProcedureType` families such as triage, detailed examination, exploratory surgery, trauma control, organ stabilisation/extraction/transplant, amputation, replantation, surgical bone setting, cannulation, decannulation, invasive finalisation, implant procedures, and prosthetic fitting. These service rows do not need one hand-authored service per organ or bodypart. If no specific procedure is configured, the hospital runner resolves a matching procedure for the patient's body prototype and the doctor's ability, then uses request-specific `hospital request <service> params <target>` arguments or automatic bodypart/organ defaults where possible.

A hospital can book a native medical examination while the doctor is in a reachable staff room. The booking check retains the procedure's knowledge, body and manual-action requirements. The doctor must still reach the patient and pass the normal `CanPerformProcedure` check to start treatment. The procedure outcome and the service status answer different questions. Even a poor examination roll can finish the service and send the patient to recovery.

When a hospital worker executes a queued `hospitalservice` task, bedside services use the same treatment types and command routes described above. Theatre-preferring services make the medical worker path to the patient first; stabilisation and full-treatment services also require an operating theatre even if older service data does not have the preference flag set. When the worker reaches the patient, the hospital flow escorts both of them to the reserved theatre with source-room, destination-room, and direct patient echoes and then starts treatment. Post-treatment recovery or waiting-room routing also echoes in both the origin and destination rooms. Non-theatre services that intentionally treat in place emit an in-room emote before treatment begins. Stabilisation considers `bind` and `suture` in that order. Full treatment then considers `cleanwounds`, `tend` and `relocate`. Each step needs an active component that permits combined use and an eligible patient. A configured combined transfusion is considered separately. Those commands keep their ordinary delays, blockers, item plans, room echoes, and treatment restrictions. If useful treatment stock exists and the reserved theatre does not already contain the needed staged treatment supplies, the hospital can prepare a bundled treatment kit through the supply step before the doctor starts the medical step; later hospital ticks inspect carried bundle contents, delivered bundle contents, and theatre-staged treatment supplies as available supplies rather than sending the worker back to fetch the same treatment items again. Manager theatre-staging goals can pre-deliver reusable tools, explicit service equipment, and implicit wound-care treatment supplies from supply rooms into operating theatres, so urgent services can bypass the service-specific supply step when those items are already present. Treatment stock lying loose in a supply room is not considered usable by the medical step until it is collected, so an assigned worker who has reached the supply room should collect the supplies before returning to the patient. Supply and service execution fail the request cleanly if the patient dies, enters stasis, leaves configured hospital locations, leaves the reserved theatre after preparation, or becomes unseen by the assigned worker while colocated. Regular and antiseptic cleaning are alternative ways to clean one wound. Tending can apply ordinary and anti-inflammatory care separately, switching tools as needed. When a treatment item runs out, the next application looks for fresh stock. The native effect reports a normal finish after its final application. Losing an effect to cancellation, a missing tool or a restart cannot signal success. If a combined request has no valid visible treatment, it fails with that reason. Completed stabilisation, full-treatment, surgical, and other multi-step hospital procedures emit a completion echo before post-treatment routing. Surgery and implant services call the configured `ISurgicalProcedure`; surgery can administer a configured injectable anesthesia drug at a calculated intensity before starting procedures that need an unconscious patient. A configured cannulation procedure selects the [IV route](../Builder%20Guides/Hospital_Builder_Guide.md#prepare-iv-anaesthesia-for-closure) for patients who still need anaesthesia. Implant services can create a configured implant item, pass it as a procedure argument, and then continue through configured implant power and interface follow-up procedures. Staged surgery requests remain open until `SurgicalProcedureEffect` completes or aborts, so hospital completion, failure, and recovery routing reflect the actual procedure outcome rather than the task-start moment.

Hospital surgery now prepares its anatomical target before starting the surgical effect. Automatic selection ignores bodyparts forbidden by the selected procedure and prefers an already exposed valid site. Routine blood donation and transfusion choose only peripheral limb sites unless the request explicitly supplies `target <bodypart>`. When a bodypart-specific procedure has an `exposed` phase requirement, the worker removes only the worn items necessary to expose that site, using the same covering and removal rules as `strip`. Removed patient belongings are retained against the hospital request, bundled with the standard temporary pile item when multiple pieces were removed, and returned to the patient's recovery or waiting room after completion or abandonment. If a staged or immediate theatre procedure then aborts or terminally fails, the patient receives the recorded failure reason and is moved to recovery, or to the waiting room when no recovery room is configured, rather than being left in the operating theatre.

For [hospital exploration and closure](../Builder%20Guides/Hospital_Builder_Guide.md#follow-an-exploration-through-closure), the booked procedure receives the patient's actual bodypart. Exploration needs a permitted part containing an organ. Closure needs an outstanding `SurgeryFinalisationRequired` effect on that particular part. The effect saves its site and current and original difficulty. A major failure leaves the requirement in place and can increase its difficulty by up to three steps from the original, below `Impossible`. A successful closure removes the requirement at the treated site and can leave a recovery wound. The patient's message and staff notes distinguish a finished attempt from a site still needing closure.

**Hospital IV access.** An existing free cannula can serve the requested site. Otherwise one doctor must be able to insert and remove a suitable cannula at the same site. The service's configured cannulation procedure takes precedence for insertion. Both access callbacks return to the IV workflow, including during combined care. A doctor treating the assigned patient can connect the drip to that patient's installed port while the request is in progress. The port exception retains reach, mounting, manipulation and connector checks. Other belongings still require ordinary permission.

**Surgical timing.** The native surgical action takes the first phase's duration as its initial delay and saves the remaining phase delays when the procedure starts. This applies to manual and hospital procedures. Older builds used a fixed ten-second start, shifted later actions by one phase and ignored the last duration. Check the configured timings on existing procedures, especially single-phase operations.

**IV surgery.** An awake patient can receive the configured game anaesthetic through an existing line or one inserted for this visit. The doctor checks that the booked surgical site can be exposed and the procedure can proceed before drawing from the connected bag. The patient grants the doctor permission to remove one selected garment at a time. Every layer at the site affects exposure. At other locations, staff remove only layers that block the required garment. If someone takes an item during a removal event, staff leave it with its new holder.

The initial draw follows the native injection and absorption path. The drip pauses while sufficient drug is active or awaiting absorption and can replace a measured shortfall as the game metabolises it. The doctor waits up to one minute for helplessness or unconsciousness and checks breathing for patients who need it. The operation checks readiness and the live connection before each phase. Failure stops delivery and preserves prior consumption and the actual state of the surgical site. After surgery the doctor stops the drug and removes only a line installed for this visit. Normal waking can occur during that removal. If the removal is interrupted, staff keep the operation's outcome and apply the [disposal setting](../Builder%20Guides/Health_System_Builder_Guide.md#hospital-iv-access) to an unconnected line they installed. The operation still stops if the patient wakes while unconsciousness is required. Movement, death, loss of the patient and changes to the line can still interrupt removal.

**Collection.** The doctor starts an empty IV bag in drain mode. The order is capped at the bag's capacity or the service maximum, whichever is smaller. In game, booking and collection must leave the donor at or above 80% of total volume. Each native bag heartbeat checks the remaining allowance as well as the same patient, equipment, mode and location. The first loss starts the donor's normal health checks, even if the donor has no wounds and stays online. The liquid retains its donor and blood type. Partial collection leaves real product in the bag. Only finishing the order earns the [donor payout](../Economy/Economy_System_Runtime.md#hospitals-and-medical-services).

**Transfusion.** The doctor first selects bags containing only the recipient's blood type, then other bags whose entire contents pass `IBloodtype.IsCompatibleWithDonorBlood`. Untyped blood, incompatible components and mixed blood and non-blood liquids disqualify the whole bag. A standalone visit needs enough compatible blood for the order. Full treatment considers a deficit. Stabilisation considers a patient below 75% of total volume. If compatible blood is insufficient, either combined service can use a complete alternative supply whose non-blood liquids all have injection consequence `BloodVolume`. The selected component sets the volume limit and rate charged. The body's health strategy applies the injected liquid.

**Flow rate.** The hospital sets the native drip numerically in the world's base fluid units. It divides the donation service maximum or transfusion order by 30 minutes and limits the rate to 0.5 through 10 mL per minute. A smaller donation bag shortens the collection. A fractional rate works even in a unit system that displays only whole millilitres. The doctor must still be able to manipulate the drip.

**Measurement and cleanup.** The native bag limits each transfer to the remaining order, including the last partial heartbeat. The doctor reconciles its receipt and volume change. Natural recovery and continuing losses do not count as transfers. A disconnection or restart stops flow. A worker can recognise an already completed bag, but an unfinished neutral bag cannot resume on its own. The doctor disconnects the circuit and removes only hospital-installed access. Disconnected bags tracked for the visit return to the first configured supply room. [Follow one bag at Harbour General](../Builder%20Guides/Hospital_Builder_Guide.md#follow-one-bag-from-donor-to-recipient).

Hospital requests can target a visible patient brought to the hospital. An able patient sees the requester, hospital, treatment, target if specified, and payment terms. They can use `accept ?` to review the offer, then `accept hospital` or `decline hospital` within two minutes. Both people must remain together at the original location for acceptance. Only an explicitly configured emergency service can presume consent for an unconscious or helpless patient. [Arranging care for another patient](../Builder%20Guides/Hospital_Builder_Guide.md#arrange-an-examination-for-another-patient)

For each authorised bedside phase the hospital grants the assigned worker permission only while invoking the ordinary command. It removes that permission as soon as the command returns, including on a refused start. A later command requires its own authority. Payment, prepaid credit, usage billing, cancellation, and medical debt payoff are handled by the economy-side hospital records; the resulting clinical action still flows through the ordinary health system. The requester or patient can use `hospital cancel [<#>]` for an active request, while hospital managers can cancel any active request. Cancellation stops the linked employment task and the matching bedside or surgery action. Charges for started phases remain. See [the combined care walkthrough](../Builder%20Guides/Hospital_Builder_Guide.md#compare-stabilisation-and-full-treatment). Services that require recovery prefer routing patients to a recovery room after completion, using the waiting room only as a fallback when no recovery room is configured; helpless patients are placed on a suitable recovery bed where possible.

Managers and proprietors use `hospital operations` as the live clinical status view for this flow. It ties room roles, theatre reservations, active service requests, assigned employment tasks, current task steps, patient locations, blocker diagnostics, and task-recorded resource reservations into a single hospital command output. Long operational views such as services, requests, ledger entries, and operations are presented as multi-line record blocks so clinical text, patient names, resource reservations, and diagnostics do not depend on very wide terminal tables.

## Surgical Procedures
### Runtime model
Surgery is modeled as first-class content through `ISurgicalProcedure` and concrete procedure classes.

Each procedure can define:

- a procedure type
- medical knowledge requirements
- a check type
- emotes and descriptive text
- multiple timed phases
- inventory plans for required tools or held items
- progs for usability, completion, abort, and special effects
- an opt-in or opt-out bodypart restriction list
- phase-level requirements such as an exposed target bodypart

This makes surgery much more data-driven than ordinary wound treatment.

### Procedure families in current runtime
| Family | Concrete classes | Role |
| --- | --- | --- |
| Diagnosis | `TriageProcedure`, `MedicalExaminationProcedure` | Reveal hidden wound and stability information |
| Wound access and closure | `ExploratorySurgery`, `InvasiveProcedureFinalisation`, `TraumaControlProcedure` | Open, inspect, control trauma, and finalize invasive work |
| Limb surgery | `AmputationProcedure`, `ReplantationProcedure` | Remove or reattach limbs and major bodyparts |
| Bone surgery | `SurgicalSettingProcedure` | Surgically set or reinforce fractures |
| Vascular access | `CannulationProcedure`, `DecannulationProcedure` | Add or remove cannula-based access |
| Organ surgery | `OrganExtractionProcedure`, `OrganStabilisationProcedure`, `OrganTransplantProcedure` | Remove, stabilize, or replace organs |
| Implant surgery | `InstallImplantProcedure`, `RemoveImplantProcedure`, `ConfigureImplantPowerProcedure`, `ConfigureImplantInterfaceProcedure` | Install and configure implant systems |
| Prosthetic fitting | `InstallProstheticProcedure` | Skill-gated fitting of supported prosthetic items to compatible visible severed bodyparts |

### Seeder relationship
Stock surgery content is now authored in two places:

- `HealthSeeder` installs the organic human and veterinary catalogue, including knowledges, procedures, procedure phases, and tech-level variants
- `RobotSeeder` installs robot knowledges and the stock robot maintenance suite for articulated, quadruped, insectoid, and utility robot bodies

The seeded surgery matrix is detailed in [Health Seeder State and Gaps](./Health_Seeder_State_and_Gaps.md).

### Robot maintenance suite
The stock robot procedures are intentionally parallel to the organic surgery model rather than a separate ad hoc repair minigame.

The current seeded robot suite covers:

- diagnostics
- maintenance examination
- exploratory maintenance
- leak control
- chassis closure
- robot organ extraction
- robot organ replacement
- limb detachment
- limb reattachment

These procedures target the robot base bodies installed by `RobotSeeder`. Because the runtime now honours `CountsAs` when matching procedure bodyparts and organs, wheel, track, and similar derived chassis variants can use the intended stock robot procedures without needing duplicate definitions per race.

### Bedside repair versus robot surgery
The stock repo now has a clearer split between robot bedside care and robot surgery:

- `repair` remains the ordinary bedside command for robot wounds and other repair-capable damage states
- robot surgery is for opened-chassis work, formal leak control, diagnostic access, organ swaps, and major assembly changes
- organic surgery definitions do not substitute for robot surgery, and robot procedures target robot-compatible body prototypes rather than the human or veterinary bodies

### Verified partial areas
Current surgery-related observations that matter for design:

- the framework is broad and clearly intended for continued expansion
- stock surgery data now covers a much broader release-ready baseline, including primitive, pre-modern, modern, and basic veterinary tracks
- stock inventory plans for surgical phases are intentionally limited to guaranteed seeded tool tags such as scalpels, bonesaws, forceps, arterial clamps, and surgical suture needles
- procedures now enforce target body prototypes at runtime, which is what allows human and quadruped stock procedures to coexist without accidental cross-body use
- `SurgicalProcedureFactory` has a default `NotImplementedException` path for unsupported procedure types
- `ConfigureImplantInterfaceProcedure` now reports the correct `ConfigureImplantInterface` procedure type
- the player-facing `surgery show` path now exposes richer procedure, requirement, and phase detail rather than relying on a staff-only style summary
- both player and administrator `surgery show` output state the effective bodypart restriction and whether any phase requires the target to be exposed

## CPR and Defibrillation
### CPR
`cpr` is an action-based rescue mechanic, not a one-shot command.

At runtime:

- CPR is gated by the `CPRAllowed` static setting
- the rescuer gains a `PerformingCPR` effect
- the patient gains `CPRTarget`
- CPR consumes stamina and repeats on a timed heartbeat
- successful CPR can add `StablisedOrganFunction`, temporarily restoring enough function for survival

### Defibrillation
`defibrillate` requires a held item that exposes `IDefibrillator`.

The defibrillator component checks for conditions such as:

- available power
- appropriate bodily access, including chest exposure
- whether heart function is in a state where defibrillation can help

This is not a generic revive mechanic. It is a device-based attempt to restore a particular physiological failure mode.

The operator receives a qualitative device report after each valid shock indicating whether the rhythm stabilised or showed no effective change. Chest obstruction reports each blocking garment once even when it covers several heart-bearing locations.

## Drugs
### Core model
Drugs are editable runtime objects via `IDrug` and `Drug`.

Each drug defines:

- allowed delivery vectors through `DrugVector`
- intensity per gram
- relative metabolization rate
- one or more `DrugType` effect families
- extra payload data for drug types that need it, such as magic capabilities, organ types, or neutralized drugs

### Delivery and metabolism
The body distinguishes:

- latent dosages, which are still entering the system
- active dosages, which are already affecting the body

Different vectors move from latent to active at different rates:

- injected doses are fast
- inhaled doses are also fast
- ingested and touched doses are slower

### Topical cream items
`TopicalCreamGameItemComponent` is the stock cream-style item component for bodypart application.

- It is used through the generic `apply <item> <target> <bodypart> [<amount>]` command rather than through `HealthModule`.
- Each cream prototype stores a total quantity plus one or more drug payload definitions, each with grams-per-gram and absorption fraction values.
- Every configured drug must support the `Touched` vector, and successful application doses the target body through that vector.
- Cream prototypes can optionally specify an `OnApplyProg` futureprog. When present, the runtime executes it with the treated character, the applied bodypart description text, and the actual amount of cream applied.
- Prototype persistence lives in the component definition XML, including total quantity, configured drugs, and the optional `OnApplyProg` id. Runtime item state still persists the remaining cream quantity per-instance.

On each drug heartbeat, the body:

1. processes latent doses into active ones
2. sums direct drug effects and drug-like effects from other sources
3. applies resistance merits and neutralization effects
4. creates or updates persistent effects such as analgesia, pacifism, thermal imbalance, or organ-function modifiers
5. metabolizes active drugs down over time

Drug-driven thermal load now feeds the same generic `ThermalImbalance` state that environmental exposure uses, so its symptoms and lethal path are shared with ordinary hypothermia and hyperthermia. If `TemperatureImbalanceEnabled` is disabled in static configs, those drug contributions are skipped entirely.

Adrenaline and paralysis are transient overlays derived from active dosage totals rather than long-term saved treatment state. By contrast, anti-inflammatory bedside care is a saving effect bound to a bodypart and survives persistence until it expires.

### Drug effect coverage
| Drug effect family | Current runtime state |
| --- | --- |
| `Anesthesia` | Implemented in body drug processing |
| `Analgesic` | Implemented in body drug processing |
| `Immunosuppressive` | Implemented in body drug processing |
| `NeutraliseDrugEffect` | Implemented in preprocessing logic |
| `NeutraliseSpecificDrug` | Implemented in preprocessing logic |
| `BodypartDamage` | Implemented |
| `Pacifism` | Implemented |
| `Rage` | Implemented |
| `StaminaRegen` | Implemented |
| `Nausea` | Implemented |
| `HealingRate` | Implemented |
| `MagicAbility` | Implemented |
| `Antibiotic` | Implemented |
| `Antifungal` | Implemented |
| `OrganFunction` | Implemented |
| `VisionImpairment` | Implemented |
| `ThermalImbalance` | Implemented |
| `PlanarState` | Implemented through a drug-driven planar corporeality overlay |
| `Adrenaline` | Implemented through adrenaline rush, heart-support, thermal, and cardiac-stress effects |
| `Paralysis` | Implemented through a drug-driven forced-paralysis effect |

### Builder-facing drug editing
`Drug.BuildingCommand` exposes a rich editing surface:

- rename the drug
- change intensity and metabolism
- toggle delivery vectors
- set effect intensities
- configure bodypart damage targets
- configure magic capability grants
- configure drug neutralization targets
- configure specific-drug neutralization targets
- configure healing-rate modifiers
- configure organ-function targets
- configure planar corporeality state and plane

This is a mature builder-facing surface, and the stock seeding now exercises it with a wider catalogue of herbal remedies, pre-modern compounds, and modern pharmaceuticals.

## Verified Current Behavior Summary
Medical interaction in FutureMUD is a layered system:

- commands choose targets and invoke checks or timed effects
- wound classes decide whether a treatment is valid
- treatment items modify difficulty and availability
- surgeries provide a heavier, knowledge-driven content framework
- rescue mechanics rely on body state and equipment rather than on universal revive commands
- drugs are ongoing system modifiers, not only consumable buffs

## Seeded Defaults Summary
The current stock experience includes:

- bedside commands in `HealthModule`
- treatment-capable low-tech medical items from `ItemSeeder` and `UsefulSeeder`
- stock skills and checks for common treatment and rescue flows
- an enabled `HealthSeeder` that installs tech-level surgery content, including optional mammal veterinary procedures
- formal human prosthetic fitting procedures for the primitive, pre-modern, and modern medical tiers
- a broader stock drug catalogue covering pain control, anesthesia, infection control, healing support, organ support, nausea control, paralysis, adrenaline, and overdose reversal

## Gaps and Extension Pressure
The strongest current extension pressure points are:

- more stock drugs that use the remaining runtime drug framework, including concrete stock examples for rage, magic-facing, and more niche specialist effects
- more complete stock support for implant and defibrillator workflows

## Hospital Security and Integrity

Hospital services explicitly choose informed or emergency presumed consent. A third party cannot enrol a helpless patient in an informed-consent service. Stabilisation is the migration default emergency service. Acceptance rechecks the participants, quoted treatment, price, payment permission and availability of medical and supply staff. The requester pays any immediate cash or bank charge. Medical debt and usage charges belong to the patient. The initial request, task and payment commit together. See [hospital security and integrity](../Economy/Economy_System_Runtime.md#hospital-security-and-integrity).

Only a newly attached surgical effect for the patient can take responsibility for completing a hospital procedure. The worker waits for the effect and acknowledges a completed request even if the patient has already left the theatre. If the task resumes a saved unfinished standalone procedure without its effect, the hospital records a failure for staff review. It cannot infer which phases ran from a payment alone.

Surgical phases load in saved number order. If a phase loses a required item or fails another precondition, the action ends once, runs the procedure's applicable abort consequences and reports the interruption to the hospital without rolling a completion check. Cancelling an active exploration or closure in theatre also routes the patient to recovery or the waiting-room fallback. Neither action erases an open surgical site.

Hospital-staged surgical effects record the originating request ID so cancellation can stop that request's current operation. A [planned implant visit](../Builder%20Guides/Hospital_Builder_Guide.md#plan-several-implant-procedures-in-one-visit) passes exact device and bodypart references to the native procedures. Player-run surgery still accepts keywords. Both ends of a connection require surgical access. The hospital rechecks the selected sites, capacity, item custody and devices as work proceeds. It verifies installation, extraction, the actual power source or the neural link before advancing. A completed procedure may have a poor check outcome and clinical consequences.

Only the current installation can have a pending hospital-supplied item. If preparation fails, the hospital retires an unused device it still holds. If the item changed hands, staff must check its location. A completed installation stays with the patient even if later work stops. Extraction disconnects the removed device's power and neural links, including consumers of a removed plant and devices controlled by a removed interface. Other links remain. In a hospital, the doctor stages the extracted device with the patient's belongings before continuing. A change of custody stops further work for review. Implant procedures at the same open site retain the more difficult closure requirement. The patient still needs a separate closure procedure.

A [prosthetic fitting](../Builder%20Guides/Hospital_Builder_Guide.md#fit-a-carved-hand) uses `InstallProstheticProcedure` with a single held item. The hospital matches a visible sever, checks body and site compatibility, rejects obstructions or a second device at the same site and checks the separate tools. A fitter can exchange a previously used tool between phases while keeping the prosthesis in hand. The native check must pass. The procedure checks custody after the completion prog and again when the fitter releases the item. The hospital verifies the actual attachment before reporting success. The sever remains recorded. A functional device can restore use of the affected part subject to ordinary limb and inventory checks. Fitting leaves no invasive closure requirement.
