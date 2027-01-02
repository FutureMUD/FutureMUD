# Hazardous preparations and evidence

**Proposal for restricted game content and investigation.** A lawful trade can supply a dangerous fictional preparation. A character who recognises the packaging, another who knows its uses and a third who can examine the actual sample may reach different conclusions. Let builders configure those abilities independently. No profession, substance list, real preparation instructions or universal offence is part of this design.

## A playable dispute

Supply two visually similar bottles of inert test liquid. The first carries a fictional amber marker. The second carries a different marker. Give both the same ordinary noun and let someone put the same written description on both. A customer disputes a delivery. A trained examiner can test an authorised sample, report what the method detected and keep a record of the item examined. A witness can challenge whether the examined portion came from the delivered bottle. A later pour cannot change the earlier finding.

Use a harmless game-only effect in a separate test to prove the exposure path. The disputed sale, the recipient's condition and the examiner's finding are three pieces of evidence. None identifies the maker, establishes intent or proves guilt by itself.

## Existing boundaries to preserve

| Question | Existing owner and limit |
| --- | --- |
| What can the observer recognise? | [Recognition](Ingredient_Recognition_Proposal.md) and [RecognitionRule](../../MudSharpCore/Framework/RecognitionRule.cs) use authored knowledge and predicates for observer-dependent wording and craft tags. Seeing a familiar item does not identify every constituent |
| What can they sense? | [BeverageAssessment](../../MudSharpCore/Form/Material/BeverageAssessment.cs) and the player `smell`, `assess` and `taste` actions provide clues. Tasting consumes a portion. A failed observation cannot certify safety |
| What could make this object? | [Craft analysis](../../MudSharpCore/Work/Crafts/CraftAnalysis.cs) considers possible recipes accessible to that character. Preserve `analyse` for this purpose. It cannot establish batch history |
| What happens on contact? | [Drug definitions](Drug_System_Design.md), actual carriers, [body state](../../MudSharpCore/Body/Implementations/BodyDrugs.cs) and [existing combat delivery](../../MudSharpCore/Combat/WeaponPoisonDeliveryHelper.cs) own fictional exposure and its consequences. The examination feature must not create a second dose |
| What is recorded legally? | [ManualCrimeEvidence](../../MudSharpCore/RPG/Law/ManualCrimeEvidence.cs) can preserve item and prototype identity, revision, name and a statement. [Existing jurisdiction and evidence rules](../Economy/Law_System_Runtime.md) govern reporting, accusation and adjudication |

Keep privileged drug inspection and any special character senses in their present permission boundaries. A general examination must never delegate to a staff command. Reuse current seal inspection only for facts a real seal implementation can establish. A label, colour or descriptive wax impression cannot establish custody.

## Configure the legitimate and restricted uses

Use the [drug builder guide](../Builder%20Guides/Drug_Builder_Guide.md) for a fictional effect and valid carrier. Choose an ordinary appearance, optional recognition rule, acquisition and teaching conditions, craft visibility and use progs, required handling skill and a player-safe refusal. Test direct craft access by name and ID as well as the list. Keep manufacturing knowledge separate from recognition, application, access to a store, clinical authorisation and any right to administer a preparation.

Start with no new global licence or automatic knowledge. A builder may offer supervised study for a restricted recipe while leaving legitimate recognition widely teachable. Use existing ownership, shop, authority and consent rules at the relevant action. Where unauthorised conduct is intentionally playable, decide locally what can be witnessed or reported. Never reveal hidden properties to everyone through a permission error or automatically grant immunity to the producer.

## First release — examine one sample

1. **Select.** Configure a revisioned test craft, an allowed class of sample, a fictional marker, apparatus, consumable test material and an authorised reporting route. Prefer `craft preview` and `craft begin`. A proposed test-result product can share [experimental completion](../Crafting/Experimental_Research_and_Discovery_Proposal.md) semantics. A one-off test does not require the examiner to learn a new general fact.
2. **Collect.** Require physical access and lawful custody or the applicable in-game authority. Check container access and the selected amount. A sealed exhibit may require a witnessed opening. Refuse unsupported sampling without consuming the item. A successful withdrawal reduces the real quantity and records its source. An interrupted committed sample cannot be returned as an untouched original.
3. **Resolve.** Bind the evaluation to the reserved material and method revision. Persist its outcome before releasing a report. Distinguish “marker detected”, “marker not detected by this test” and “inconclusive”. Define invalid controls and insufficient samples explicitly. Preserve ordinary uncertainty without turning repeated previews into free attempts. No close inspection, report, failed action or retry can silently taste the contents or apply a dose.
4. **Report.** Store a stable examination ID, examiner, time, method revision, sampled item and revision, source link where supportable, amount, condition of the seal, permitted observation and any custody gaps. Give the examiner a legible result and witnesses a suitable scene message. Stored hidden identities are for authorised diagnostics. A public report contains only what the method supports. Keep readable copies distinct from an authenticated original.
5. **Transfer.** For protected exhibits, record custody events at actual transfer, opening, sampling, return and destruction. A split creates a new sample reference. Mixing or an unrecorded transfer breaks any claim to uninterrupted origin. Keep historical statements readable if the original is gone. A copied or reissued result retains its first examination ID and adds no independent proof.

Use existing evidence permissions for an authorised officer to attach a result reference and contemporaneous statement to a manual accusation. Preserve the ordinary `report` and `accuse` paths. A positive marker must never create an automatic offence, select a culprit or move property. Apply normal case access and retention. Keep only the minimum durable record needed by active work or a referenced case. Defer a wider custody register until one real investigation demonstrates the need.

## Interactions and acceptance

A [stage 3 commercial contents rule](../Economy/Commercial_Goods_Acceptance_Requirements_Proposal.md) may guarantee a product, but its refusal must not disclose a confidential analysis. A concealed substitution can remain possible on a different line using ordinary inspection. A [changed preparation](../Crafting/Pharmaceutical_Production_and_Distillation_Proposal.md) needs new evidence. [Clinical staff](../Health/Clinical_Practice_and_Institutional_Care_Proposal.md) must examine a patient through existing authority. A marker in a container proves neither exposure nor the cause of a condition.

Test an untrained observer, a qualified examiner, a witness, an unauthorised claimant and an officer. Exercise lookalikes, guessed IDs, mixed liquids, altered labels, insufficient material, interrupted work, swapped samples, loss of authority, duplicated reports, broken custody, deletion and restart. Compare inventory and recipient effects before and after each observation. Show that existing game exposure still occurs exactly once through its own carrier.

Start with `RecognitionPersistenceTests`, `LiquidRecognitionTests`, `CraftAnalysisTests`, `BeverageAssessmentTests`, `ScriptedWeaponPoisonTests`, `LawPolicyTests` and `CrimeReportingAndHandoverTests`. Return a builder example, two observer transcripts and an evidence history identifying what a decision-maker can and cannot infer. Leave detailed regulation, new offences and specific preparation content to each world.
