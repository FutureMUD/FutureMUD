# Experimental research and discovery

**Proposal for learning from physical samples.** A character can discover a property through repeatable work, record a result and teach a conclusion. Separate what a character has seen from what they know how to do. An observer looking at an unfamiliar item should always be able to use its ordinary noun.

## An experiment a builder can try

Give two lookalike inert test materials the same ordinary description. One produces a blue mark on an authored test card. A second experiment distinguishes it from a similar material. A collector gives two samples to a researcher. The researcher consumes one portion in each experiment and sees a description of the actual mark. A failed comparison can leave an inconclusive result. After both required observations, the researcher can learn to recognise the material. A third knowledge can govern manufacturing with it.

The collector can see the card, discuss it, trade another specimen and later reach the same conclusion independently. Neither transfer nor presence in the room gives anyone the researcher's progress. A builder can open a previously unavailable line of study through a world condition without granting its discovery to everyone.

## First prove the existing route

- Use [recognition](../Drugs/Ingredient_Recognition_Proposal.md) for appearance and effective craft tags. Keep predicates deterministic and free of side effects. [Analyse](Analyse_Capability.md) finds possible known recipes for a carried item. It cannot establish what produced a particular batch.
- Configure an ordinary test craft with tools, consumable samples, visibility and permission checks, a comprehensible failure and a visible result. [BloodTypingProduct](../../MudSharpCore/Work/Crafts/Products/BloodTypingProduct.cs) demonstrates a product inspecting the material actually used. Keep private observations separate from scene output.
- For a longer study, try a personal [project](Projects_System_Overview.md) with material requirements, labour, completion and an explicit owner. A single fixed objective can award existing knowledge through a validated completion prog. Use this route when repeatable evidence and distinct observations add no player choice.
- For a record of what someone claims to have observed, use a book, `write` and `read`. For a lesson use [ordinary knowledge and teaching](../Builder%20Guides/Merits_Flaws_and_Knowledges_Builder_Guide.md). A character may copy the text without acquiring the skill or conclusion.

The missing capability is a durable, personal record of distinct findings tied to consumed evidence, reusable across several experiments. Begin with one subject and two independent findings. No general laboratory object, universal research skill, public discovery ranking or automatic invention of new game rules is required.

## Proposed experiment definition

Attach a success product to a revisioned craft. It identifies an authored subject and method, one or more contributing input positions, an observation key, viewer-safe outcome text, a repeat rule and an optional conclusion. Select the subject from the reserved inputs, never from a typed name or an observer's label. A comparison can require two different inputs. Reject invalid positions, unsupported sample forms, cyclic prerequisites, duplicate keys or a missing knowledge before approval.

A builder might configure the following through the craft editor. This table describes proposed fields, not command syntax.

| Test | Evidence source | Credited result | Conclusion |
| --- | --- | --- | --- |
| Make a test card | Actual portion from the selected sample | Colour observation | None |
| Compare two impressions | A second portion and a known control | Comparison observation | Both distinct observations plus current eligibility permit recognition |
| Learn a preparation | Separately authored lesson or study | Its own requirements | Craft knowledge only when explicitly awarded |

Use `craft preview` and `craft begin` to present the tools, consumed amount and ordinary action. Proposed `research notes` lists only the reader's own recorded observations. `research show <entry>` shows the observation, date and next visible line of enquiry. A guessed ID, a missing prerequisite or a failed experiment must not enumerate hidden subjects. Let a result be useful even before the character knows its true name.

## Completion and persistence

1. Bind a researcher and method revision when starting work. Default to the original authorised worker. Helpers receive ordinary participation feedback. A future group study would need explicit recipients, qualifying contributions and consent. Moving a workpiece does not transfer credit.
2. Store the reserved sample evidence, outcome and unique completion identity with the work. Use [successful product completion](../../FutureMUDLibrary/Work/Crafts/ICraftProductOnSuccessfulCompletion.cs) for credit. [ActiveCraftGameItemComponent](../../MudSharpCore/GameItems/Components/ActiveCraftGameItemComponent.cs) can also invoke `OnUseProgComplete` after a completed failure branch and passes only the actor. That callback by itself cannot establish success or sample identity.
3. Credit an eligible method and observation once per completion. Count distinct methods or observations as configured. Splitting, relabelling or passing around one specimen cannot satisfy an independent-source requirement. Offer that requirement only for inputs with durable origin information. Otherwise require distinct methods. Fresh repeats may consume more material without increasing credit.
4. Keep bounded facts per character, subject and compatible definition version. Store method, result key, acquisition time and just enough source identity for replay and diagnostics. A deleted sample need not remain alive. A changed rule must explicitly accept older evidence or preserve it as historical only. A restart after recording the last observation must finish the same grant without another cost or reward.
5. Recheck the conclusion's conditions at grant. Reuse [CharacterKnowledge](../../MudSharpCore/RPG/Knowledge/CharacterKnowledge.cs) with an acquisition description. Check owned records for duplication and effective knowledge for use. Suppression must not create a second record. Removing a grant must not cause automatic regrant on login. Require an explicit eligible new attempt or staff reconciliation.

## Publication, teaching and investigation

Retain ordinary [teaching](../../MudSharpCore/RPG/Knowledge/KnowledgeProposal.cs) eligibility, acceptance, fatigue and learning progress. If a structured report is needed later, use [authored reports](../../MudSharpCore/Work/Crafts/Products/MarketReportProduct.cs) as a precedent for binding an observation to its author and readable record. Require actual access and comprehension. A copied report may provide a lead or an explicitly permitted study credit. It cannot attest to a second physical sample. Never publish the hidden subject key. A discovery proves a general rule within the game. [A particular item's examination](../Drugs/Hazardous_Preparations_Proposal.md) has a different evidentiary purpose.

## Acceptance and delivery

Demonstrate two observers, two lookalikes, a wrong control, repeated work, failure, interruption, owner change, sample depletion, reload between record and grant, a revised experiment, a removed or suppressed knowledge and two independent discoveries. Check recognition immediately before and after learning. Verify that an unqualified reader, a witness and the recipient of a traded sample learn no hidden facts. Use `CraftAnalysisTests`, `CraftRecognitionTests`, `RecognitionPersistenceTests`, `LessonProposalTests`, `ProjectCompletionTests` and `MarketKnowledgeTests` for regression coverage.

Return the smallest working builder example, its persistence and privacy rules, a transcript for researcher and observer, and the limits of the native route. Defer group credit and structured publication until the two-method example works through ordinary play.
