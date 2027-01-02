# Clinical practice and institutional care

**Proposal for player participation in hospital work.** Let an authorised player take a booked bedside task, perform the ordinary action and return responsibility to the hospital. Give supply staff a defensible count of what the establishment still needs. A patient should be able to obtain service when no player clinician is available.

## Start with a functioning hospital

Use the [hospital builder guide](../Builder%20Guides/Hospital_Builder_Guide.md) to set up reception, a treatment room, stores, a funded service, an NPC clinician and an orderly. Use `hospital contracts` and `hospital tasks diagnose`. Establish a successful binding visit before enabling any new participation rule.

| Existing path | Proposed extension |
| --- | --- |
| [Employment](../../MudSharpCore/Commands/Helpers/EmploymentCommandService.cs) already separates medical service, supply preparation and delivery authority. `hospital employ` and `hospital orderly` give direct unpaid contracts. Paid openings and delegated rights exist | Permit an eligible player to signal availability for a defined duty. Preserve the distinction between employment, clinical competence, permission to handle stock and remuneration |
| [HospitalServiceAvailability](../../MudSharpCore/Economy/Hospitals/HospitalServiceAvailability.cs) checks for suitable contracted NPC workers with enabled task capabilities | Offer a bounded opportunity to a present, eligible player without making NPCs impersonate players or treating a salary schedule as clinical availability |
| [Requests](../../MudSharpCore/Commands/Modules/EconomyModule.Hospitals.cs) support consent, pricing, combined care, theatre and recovery workflows. [The service runner](../../MudSharpCore/Economy/Hospitals/HospitalMedicalServiceRunner.cs) tracks actions and treatment effects | Bind a player's specific action to the existing request and phase. A manual bedside action outside the request remains ordinary care |
| [Stock goals](../../MudSharpCore/Economy/Employment/HospitalSupplyStockGoal.cs) purchase against configured service equipment selectors. Theatre goals can stage available supplies for implicit needs | Expose the gap between required applications and available stock. Allow a manager to map a deficit to an approved purchasing line |

## First release — one requested bedside service

A patient uses `hospital request "Trauma binding"` at reception. For a third-party request use the established `for <patient>` form and `accept hospital` where required. The patient sees the proposed service, cost and who will treat them. Preserve the existing rules for refusal, incapacity, emergency authority and consent. A booking never grants general permission to handle a patient.

Proposed player commands are `hospital duty on`, `hospital work`, `hospital claim <request>`, `hospital handover <request>` and `hospital duty off`. Keep these on the existing hospital command surface. Only show work for the current establishment and permitted role. An unclaimed listing needs a service, location and remaining claim time. Keep patient identity, clinical detail and payment information restricted to people who need them.

1. **Offer.** Default to current dispatch. An opted-in service can invite available staff for a short configurable period. Reuse the existing request and task. Never reserve two payments or create competing visits. For the first release require normal fallback coverage before promising availability. Urgent care bypasses a wait for player interest.
2. **Claim.** One worker atomically acquires the active phase. Recheck contract, delegated authority, presence, capability, applicable procedure knowledge, duty, conflicts and the patient's status. The offer can expire. A second worker gets a clear refusal. A supply worker can stage approved goods without receiving authority to treat.
3. **Prepare.** Move real stock through a named handover or controlled store, retaining custody and outstanding reservations. At a shared counter exclude a customer’s holdings and shop display stock, including supplies inside another owner’s bag. Use the existing escort and orderly workflow where applicable. Do not give whoever claimed a visit general keys, bank authority or unrestricted access to patients.
4. **Perform.** The clinician uses the ordinary [bedside command](../../MudSharpCore/Commands/Modules/HealthModule.cs), initially `bind <patient>`. Validate the exact worker, request, patient, site, phase and action before granting any one-command permission. Follow the real timed effect to completion. Starting a command or announcing success is insufficient. A different clinician treating the same wound can make the task obsolete, never an automatic paid success.
5. **Settle.** Preserve the existing billing model for the selected service. Record the clinical outcome, applications spent, unused stock returned, tools checked back in and any recovery routing. Charge a billable step just once. Keep staff wages separate from patient payments. No extra fee for a worker delivering their employer's own supplies.

### Handing over unfinished care

Only release unstarted actions immediately. If treatment is underway, request a handover at a safe boundary. Revalidate consent and authority on each step and on any change of clinician. Respect an immediate stop demanded by the existing care rules. Retain consumed resources and completed phases. Never repeat an irreversible action to reconstruct lost progress.

On disconnect, logout, contract expiry, patient departure, revocation, staff dismissal or restart, reconcile the persisted request, phase, worker, active effect and held stock. Resume a verifiably active step once. Re-offer only outstanding work to another eligible clinician or the existing NPC dispatcher. Escalate an uncertain outcome to a manager and keep the reservation visible. Resolve liabilities under existing cancellation and refund rules. The patient needs a clear current status and an explanation when nobody can continue.

## Supply and follow-up care

Begin with a manager report split by service and stores. Show usable unreserved applications, reserved stock, other confirmed incoming purchases, requested work and unmet need. Count a multi-purpose kit once across competing uses. Keep reusable equipment in a separate availability column. An empty case contributes zero applications. Partially used stock may remain useful internally even where [purchasing terms](../Economy/Commercial_Goods_Acceptance_Requirements_Proposal.md) require full incoming stock.

For example, a target of twelve uncommitted applications with five free, two already reserved for an unrelated visit and four guaranteed incoming leaves a deficit of three. The reserved two were already excluded from the five. A manager can authorise an order for one three-use pack if an approved supplier, budget, receipt standard and storage route exist. Round up to purchasable units only after combining overlapping demand. Reconcile reservations, delivery and stock consumption before ordering again.

Respect existing `hospitalconsumables` and `hospitaltools` purchasing goals and `hospitaltheatreconsumables` and `hospitaltheatretools` staging goals. Start with an explicit mapping and preview. An inferred clinical need alone cannot commit funds. Do not make an unmet request, an issued commission and employee fallback three separate purchases. Use [actual treatment consumption](Medical_Supplies_and_Medicated_Treatments_Proposal.md) to release depleted supplies.

Later, consider scheduled follow-up visits and triage of waiting requests. Require an explicit care plan, responsible staff, a next review time, patient authority and an end condition. Introduce no background assumption that every injured person is a paying patient. Keep surgery handover, recurring billing and automatic admission outside the first release.

## Acceptance

Extend `UnifiedEmploymentDispatchTests`. Use the [consent](../../MudSharpCore%20Unit%20Tests/Economy/Employment/HospitalConsentTests.cs), [usage billing](../../MudSharpCore%20Unit%20Tests/Economy/Employment/HospitalUsageBillingSecurityTests.cs) and [combined care and supply](../../MudSharpCore%20Unit%20Tests/Economy/Employment/HospitalCombinedCareTests.cs) files of that partial class. Filter by `HospitalConsent_`, `HospitalUsageBilling_`, `HospitalCombinedCare_` and `HospitalApothecary_` when running individual cases. Compare an NPC-only visit, an authorised player, an orderly without clinical rights, a skilled outsider, two competing claims and an expired offer. Include refused or withdrawn consent, an existing emergency policy, changing authority during care, a claimant lost during a timed action, depleted stock, paid and waived visits and restart before and after settlement.

Return a transcript from patient, worker and manager perspectives. Reconcile the request and task IDs with each treatment, remaining stock, bill, refund, wage and replenishment order. Prove the establishment still works with player participation disabled.
