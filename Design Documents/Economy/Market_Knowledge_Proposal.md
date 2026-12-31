# Market knowledge for merchants

**Approved design** · Source baseline `be5cd79e7`. The examples use fictional markets and prices. See the [current builder guide](../Builder%20Guides/Market_Knowledge_Builder_Guide.md) for setup, commands and the implemented rules.

A merchant can spend the morning learning a port, buy news of an inland town, and decide which cargo is worth the journey. Give each character one dated assessment per market. A reader can learn the outlook from a report. Appraisal lets them turn that information into a trade. A trader who stays home can make a living selling good information to people willing to travel.

[Scouting and decay](#scouting-and-ageing) · [Reader access](#what-a-reader-can-learn) · [Trade](#wares-orders-and-routes) · [Reports and crafting](#a-report-that-can-be-sold) · [Admin command](#admin-command) · [FutureProg](#futureprog) · [Delivery plan](#implementation-scope)

## A decision worth making

The merchant has scouted Harbour and read a report about Hillford. Both towns use the same currency. The following is an example of a successful comparison.

```text
> appraise market Hillford
The river ferry is out of service. Dockworkers are strained (18% shortfall).

> appraise market prices Hillford
Grain is 25% above base in Hillford. Flour is 10% above base.

> appraise market work Hillford
The Infirmary wants 8 kg of fresh cleaned wheat. Supply the lot for 104 coins.
Apply in Hillford before the order closes in 6 game hours.

> appraise market ware all 8kg "cleaned wheat"
Buy     Harbour   Quay Granary       80 coins including 8 tax
Sell    Hillford  Hill Mill          64 coins for the lot
Supply  Hillford  Infirmary         104 coins for 8 kg of cleaned wheat
        Order b17ad502 · full lot · fresh · closes in 6 game hours

> appraise market routes Harbour Hillford
Harbour surveyed today · Hillford report from 3 days ago
8 kg cleaned wheat · Quay Granary to the Infirmary
Spend 80, collect 104. That leaves 24 coins (30%) before carriage and losses.
The mill would pay 16 less than you spent. The order is still unclaimed.
Check orders show b17ad502 in Hillford. You cannot reserve it from here.
```

The apparently expensive town is a bad place to sell wheat over the counter. One specific buyer makes the trip worthwhile. At 24 coins of additional costs the merchant breaks even. The closed ferry matters because a detour could cost the sale. If the order is taken, the next assessment drops the lead. The ordinary local commands still decide whether anyone can claim, buy or deliver.

## What a player can ask

Keep the existing staff `market` command. Add a branch to [`appraise`](../../MudSharpCore/Commands/Modules/EconomyModule.cs) with its own help. Keep the current item, merchandise, lot, stock and settings paths, including a way to target an item named “market”. Resolve market names from eligible local zones and the character's own records. Allow quoted names. A missing or ambiguous name should lead to a short choice among visible matches.

| Proposed input | Answer |
| --- | --- |
| `appraise market known` | The character's markets, survey dates, source, freshness and current scouting progress. Give a useful next action on an empty list. |
| `appraise market scout Harbour` | Start or resume the personal project in the market's zone. Show ticks towards the next step, the project slot it uses and how to stop with `project quit <id>`. |
| `appraise market Harbour` | Present events the reader can know about and the stress of each visible population. For example, “The ferry is closed. Dockworkers are strained (18% shortfall).” |
| `appraise market prices Harbour [category]` | Multipliers relative to each category's base. For example, “Grain ×0.90 (10% below base), tools ×1.00 (at base).” |
| `appraise market work Hillford` | Open supply orders, public supply commissions and agreements seeking suppliers, with reference, requested lot, terms, conditions, deadline and the local follow-up command. |
| `appraise market ware Harbour item bolt` | Where a visible sample or a comparable lot could be bought, sold or supplied. Distinguish a buyer's advertised terms from a conditional offer for this item. |
| `appraise market ware all 8kg "cleaned wheat"` | Search accessible known markets without already owning the goods. Disambiguate by recognisable product, unit and specification before quoting. |
| `appraise market routes Harbour Hillford [quantity or weight] [ware]` | Rank promising trips in both directions. Omit the ware to discover opportunities. Give costs, proceeds, margin, constraints and age at both ends. |
| `craft begin "market report" for Hillford`, then `read report` | Produce or use a dated report about a single market. |

Personal status, help, local scouting directions and the legible cover of a report are available without a successful market assessment. None discloses economic results. Existing public `list`, `list buying`, `orders`, `commission open` and `agreement open` keep their normal access rules. Run the new branch before the current personal currency guard. A merchant can learn about stress without choosing a currency, and prices should identify the actual tender at each counter.

## Scouting and ageing

### One market per assignment

Use one reusable personal project, **Scout a market**, with an [endless labour role](../../MudSharpCore/Work/Projects/LabourRequirements/EndlessProjectLabour.cs). It uses the character's selected work slot. Show what they would stop doing before they switch. Require the configured Appraisal skill and the merchant check's missing-trait preflight to scout. The work earns knowledge reliably. Roll when the character tries to use it.

- Bind the chosen market ID to the active project and assigned worker. Two markets in the same zone still take two surveys. Starting through the queue or ordinary project commands cannot give credit without that binding. Keep at most one earning assignment per character.
- At each [normal labour tick](../../MudSharpCore/Work/Projects/ConcreteTypes/ActiveProject.cs), a scouting impact checks the assignment, eligibility and **the working character's room zone**. Use the [resolved worker instance](../../MudSharpCore/Work/Projects/ConcreteTypes/ActiveProject.cs), including its [saved location](../../MudSharpCore/Character/CharacterInstances.cs) offline. A connection is unnecessary. A disconnected scout in the right zone earns the same tick as a connected one. A missing location, wrong zone, missing market or ineligible worker earns nothing and refreshes nothing. Check again on every tick.
- Default the physical zone to the market economic zone's `ZoneForTimePurposes`, following the [existing project mapping](../../MudSharpCore/Work/Projects/ProjectPaymentService.cs). Expose an explicit scouting zone override for worlds whose timekeeping zone differs from their trading district. Show the resolved zone to builders. If there is no valid zone, flag the configuration and suspend credit. Do not infer presence from a participating shop or assume an economic zone ID is a room zone ID.
- Count one qualifying tick per actual project tick, independent of productivity and labour bonuses. Use [ordinary project scheduling](../Crafting/Projects_System_Overview.md), including offline work. No attendance timer, connection check or catch-up credit for elapsed wall time. The trade-off is that someone who arrives just before a tick can earn it.

### How long scouting takes

Add **Market Scouting Ticks Per Progress** (`IMarket.MarketScoutingTicksPerProgress`). It is a positive whole number, default **1** on new and existing markets. In the market editor, `market set scoutingticks 2` makes that market take two qualifying ticks per step. Display the value, current [`ProjectTickMinutes`](../../FutureMUDLibrary/Framework/DefaultStaticSettings.cs) and total time to learn it. The default cadence is 15 real minutes. Changing the project cadence changes the time, with no second clock to configure.

An unfamiliar market starts at **Impossible (10)**. Each full group of ticks improves base difficulty by one step on the [engine's difficulty scale](../../FutureMUDLibrary/RPG/Checks/ICheck.cs). The first improvement is **Insane (9)**. There are ten improvements to Automatic. These are nominal durations from a cold start with uninterrupted work.

| Completed steps | Difficulty just earned | 1 tick per step | 2 ticks per step | 3 ticks per step |
| --- | --- | --- | --- | --- |
| 0 | Impossible (10) | 0 | 0 | 0 |
| 1 | Insane (9) | 15 min | 30 min | 45 min |
| 2 | Extremely Hard (8) | 30 min | 1 h | 1 h 30 min |
| 5 | Normal (5) | 1 h 15 min | 2 h 30 min | 3 h 45 min |
| 7 | Very Easy (3) | 1 h 45 min | 3 h 30 min | 5 h 15 min |
| 10 | Automatic (0) | **2 h 30 min** | **5 h** | **7 h 30 min** |

A status line might read “Hillford · Hard · 1 of 2 ticks towards Normal · working in Hillford”. Away from the zone it reads “Paused outside Hillford · 1 of 2 ticks retained”. An incomplete group never changes the dated assessment or the contents of a report.

1. On starting or returning to eligible work, take today's aged base as the starting difficulty. Each completed group earns one step from that starting point, records the new stage and market time, and starts the next group from the earned stage. At Automatic a completed group refreshes the date. Never bank excess work.
2. During uninterrupted scouting keep that progression even if a fast calendar would age the published assessment between groups. Queries and reports always use the last completed assessment with its real age. If a better report arrives while working, use the better starting point for the next improvement. A work tick can never replace better knowledge with worse knowledge.
3. An ineligible tick pauses the work. Retain the partial count on the same assignment, let knowledge age normally and recompute the starting difficulty on return. Logging out alone does not interrupt the sequence. Persist the binding and partial count across a restart, then resume from current knowledge if the project schedule was interrupted. Quitting or changing market discards incomplete work. If a builder changes the tick requirement, cap retained incomplete work at the new requirement minus one. The edit itself awards no credit.

### Game-wide decay and individual memory

Add a single [static configuration](../../FutureMUDLibrary/Framework/DefaultStaticSettings.cs), **`MarketKnowledgeDecayStagesPerDay`**, default **1**. It accepts a finite, non-negative number of stages per in-game day. For example, `0.5` gives two days per stage, `2` gives two stages per day, and `0` suspends ageing under the current rules. Market complexity affects work only.

Save the original survey instant and stage. Use the market's [commercial clock](../../MudSharpCore/Economy/Commerce/CommercialBoard.cs), signed [MudInstant](../World/Time_And_Date_System.md#mudinstant-and-calendar-algorithms) ticks, calendar and clock IDs and the actual length of a day on that clock. Compute fractional elapsed game days on demand, including offline time. Reject a future instant or an incompatible clock. Never subtract dates from different markets.

```text
aged stage = stage at survey + elapsed game days × MarketKnowledgeDecayStagesPerDay × reader multiplier
base       = min(10, floor(aged stage))
```

Round down once, after multiplying. A missing assessment or a base of 10 is Impossible and gives no market results. At 8 and 9 the survey still supports an attempt, however unlikely. Cap harder questions at 10. A merchant returning to a base of 2 reaches Trivial after one full group and Automatic after two. A completely stale survey takes the full ten steps to rebuild.

Add a **Market Memory** merit or flaw with a positive finite multiplier, normally 1. At the default rate, 0.5 means one stage every two days and 2 means one every half day. Allow one applicable modifier per character. Reject conflicting grants at setup and diagnose conflicting saved data with a fallback of 1. Use the reader's current multiplier and the current global setting for the whole elapsed period, including reports. A rules change can therefore revalue old knowledge. Keep the original stamp even when stale. This avoids per-character decay jobs or rate histories. Neither setting affects the roll itself or the ticks a market requires.

## What a reader can learn

Give the report two distinct customers. A miller with no Appraisal can use it to understand a shortage and decide whether to buy grain now. A merchant can use the same survey to find a seller, check a supply order and price the journey. “Merchant” describes the ability to pass the trained check. There is no class or guild requirement.

| Question | Difficulty | Reader without Appraisal | Merchant |
| --- | --- | --- | --- |
| Current influences, population stress and category price modifiers | Base | Ordinary outlook roll with usable knowledge | Trained roll |
| Open supply work, named shops, ware quotes and restrictions | Base + 1 | Requires Appraisal | Trained roll |
| Profitable journeys | Base + 2 at **each** end | Requires Appraisal | Pass the offer and route tiers at both ends |
| Author a report | Base | Requires Appraisal | Trained roll and normal craft requirements |

Reading a report grants the survey once the reader comprehends it. Possession and purchase alone grant nothing. An untrained reader with a valid survey, including one granted by staff or a prog, uses **`MarketOutlookCheck`** for the first row only. Give it a Standard template with no required trait, no branching or improvement and a starting target of 20, the commercial formula at zero skill. A normal failure is possible. Missing Appraisal never makes this check abject. No special permission flag or retained copy of the item is needed. Someone who loses their skill keeps the basic use of a survey.

For a trained reader use **`MarketAppraisalCheck`** tied to the configured Appraisal trait. Never retry a failed trained check as an untrained reader. A public price trend can suggest an idea to any player. Identifying a specific customer, contract, shop rate or margin through this system always requires the trained path, including counts and search suggestions. Existing public commands keep their local rules.

1. Validate the market, knowledge and selected check configuration. [Ordinary appraisal allows untrained use in some games](../../MudSharpCore/Economy/Appraisal/CommercialAppraisal.cs). Keep these gates local to market queries. Verify the returned type because [a missing check resolves to None](../../MudSharpCore/Framework/Futuremud.cs). Never substitute an outlook roll for a broken binding.
2. For the trained path require a possessed positive trait and a Standard template with `FailIfAnyMissing`, no branching and no improvement from queries. Pass the actual required trait. Reject `WouldBeAbjectFailure` before rolling. Require **both** `!result.IsAbjectFailure` and `result.IsPass()` on every disclosure, including Automatic. [IsPass alone only inspects the outcome](../../FutureMUDLibrary/RPG/Checks/CheckEnum.cs). Deny an ineligible query before searching. Give no estimates, matches or existence hints on failure. A successful search with no offers should say so.
3. Use [CheckAgainstAllDifficulties](../../MudSharpCore/RPG/Checks/Check.cs) once per character, market and applicable check type for a rolling game hour. Save failures too. The Standard implementation uses the same rolls across difficulties. Select the relevant outcome again when age or knowledge changes. A comparison reuses both markets' trained outcomes. No additional rolls per shop, ware, filter, page or direction.
4. Keep the attempt window across reading, writing, scouting, staff changes, relogs and restarts. Recheck eligibility, abject failure and current visibility on every use. Never use an outlook result for a trained question. Invalidate incompatible entries on check definition changes. Allow ordinary deliberate item appraisal to train the skill.

Make failure actionable. “You know Harbour well, but your news of Hillford is too thin to pick a cargo. Scout there, get a better report, or reconsider in half an hour.” The merchant can still use simpler questions they passed. Someone able to interpret both shops' terms can always do their own arithmetic.

Use [the commercial base formula](../../FutureMUDLibrary/RPG/Checks/CommercialAppraisalDefaults.cs) and [standard difficulty modifiers](../../DatabaseSeeder/Seeders/Utilities/Skills/SkillSeederBase.cs) for initial balancing. A three-day-old Automatic report at the default rates gives Very Easy for conditions. The untrained reader has a 53% chance at that question. At Appraisal 35 the target starts at 41, giving 74% for conditions, 56% for offers and 41% for routes. With a freshly scouted second market (91% route chance), the merchant spots the route on about 37% of new assessments. Two fully scouted markets give about 83%. These examples follow the [first-roll rule](../../FutureMUDLibrary/Framework/RandomUtilities.cs). Playtest the wait between attempts.

## What a survey tells you about today

**Age changes the difficulty of interpreting current information.** On success, query the market as it stands. Reuse the judgement, then check current visibility and terms every time. A three-day-old report can help someone notice today's opportunity. It cannot resurrect an expired order. This makes remote intelligence useful and avoids keeping a history of everyone's shop visits. The trade-off is that an expert can infer a change that happened since the survey. Limit remote information to public market signals and advertised terms, with no private ledgers, exact shop float, hidden inventory or names of customers.

### Market boundaries and publication

- A market is an [IMarket](../../FutureMUDLibrary/Economy/IMarket.cs) ID. A shop may have [its own pricing market](../../MudSharpCore/Economy/Shops/Shop.cs) or none. Start with explicitly participating permanent shops linked to that market. An unlinked shop, a moving stall or an unrelated shop in the same zone stays out. The ordinary visit still works.
- [Local orders](../../MudSharpCore/Commands/Modules/EconomyModule.Orders.cs) use shopfront room zones. [Public commissions](../../MudSharpCore/Economy/Commerce/CommercialBoard.Lifecycle.cs) use pickup or destination zones and invitations. These rules cannot identify a unique market. Associate shop demand with the purchasing shop. For public institutional calls, let builders map the receiving counter to a market. The reference supplier identifies the goods and may be somewhere else. Skip ambiguous cases and list them for staff.
- Give each market an explicit publication list for shops and receiving sites. Inclusion authorises remote discovery of otherwise public commercial terms in that market. Use the associated site for the geographic part of discovery only. Check the actual reader's access, visibility, priority, eligibility and other restrictions. Keep invitations, drafts, private terms and other people's claims out of the feed. A hidden or indeterminate permission excludes the entry. A known public requirement that still needs acceptance can be labelled “check locally”. Preserve all existing location checks on the verbs that act on an offer. Do not move the actor or impersonate a local customer to run a prog.
- If a world wants to limit remote intelligence further, permit local-only publication per site. A character can still buy a report for the market outlook. Never infer publication from a shared name, currency or economic zone.

### Conditions and prices

Read [active influences](../../MudSharpCore/Economy/Markets/MarketInfluence.cs) using `Applies(null, marketNow)` and `CharacterKnowsAboutInfluence(reader)`. Show approved public wording for known events. Require a valid visibility rule and keep internal names, hidden causes, scheduled events and admin detail out. A concealed shortage can still affect the price people observe. Report visible populations' [CurrentStress and CurrentStressPoint](../../MudSharpCore/Economy/Markets/MarketPopulation.cs) together. The band can persist after the numeric stress falls. Never recalculate it from thresholds, disclose private reserves or run a population heartbeat to answer a question.

Display `(multiplier − 1) × 100%` alongside the multiplier. The basic outlook stops at category modifiers. A trained ware quote can also show the relevant merchandise adjustment. Use [PriceMultiplierForCategory](../../MudSharpCore/Economy/Markets/Market.cs) and [PriceMultiplierForMerchandise](../../MudSharpCore/Economy/Markets/Market.cs) for the right question. This preserves combination weights, flat adjustments, the highest matching category and lines exempt from market pricing. An exempt profile can have a ×1.00 market factor where its category is up 25%. Show that distinction.

Keep three numbers separate. Ordinary appraisal estimates what a good is worth. The market multiplier adjusts a [merchandise base](../../MudSharpCore/Economy/Shops/Merchandise.cs) before other shop terms. The shop charges or pays its own amount. Never calculate a sale price by multiplying the character's ordinary value estimate.

### Wares, orders and routes

Extract small read-only queries from the existing commands so that a merchant, a local customer and the settlement code agree on terms. The market feature owns selection, comparison and presentation.

| Source | Information to use | Limits |
| --- | --- | --- |
| Shop selling to the merchant | Saleable, unrestricted [stock](../../MudSharpCore/Economy/PerishableStock.cs), [lot quote](../../MudSharpCore/Economy/Shops/Shop.Deals.cs), relevant volume deals, stale discounts, replacement floor, applicable taxes and actual rounding. | Check trading and customer access. Exclude unavailable prices, protected stock and insufficient quantity. Use the viewer's ordinary payment basis. Exclude private credit and assumptions about future haggling. Flag any personal terms that may expire. |
| Shop buying from the merchant | [Buying profile, remaining demand, minimum condition and freshness](../../MudSharpCore/Economy/Shops/Shop.Buying.cs), using the [buy direction and weight](../../MudSharpCore/Economy/Shops/Shop.cs) for this lot. | An advertised rate can depend on inspection, available funds and whole stacks. Give a conditional estimate in those cases. Do not perform a hidden [buyer inspection](../../MudSharpCore/Economy/Shops/Shop.cs), reveal false quality, or acquire recognition through a search. |
| Public supply | [Live and funded order](../../MudSharpCore/Commands/Modules/EconomyModule.Orders.cs), actual specification, deliverable quantity, period of first refusal, expiry, promised payment and acceptance window. | Respect [visibility and available roles](../../MudSharpCore/Economy/Commerce/CommercialBoard.Orders.cs). Show competing ways to fulfil a single task together. A locked or taken order is no longer open. |
| Commercial board, when enabled | [Published supply calls, commissions and agreements](../Builder%20Guides/Commercial_Contracts_Builder_Guide.md) with their actual terms, price basis and deadlines. [Quote](../../MudSharpCore/Economy/Commerce/CommercialBoard.Lifecycle.cs) the current value and mark what locks at acceptance. | Separate a standing opportunity to sign from a lot payable now. An agreement's budget is never a guaranteed payout. Respect [eligibility](../../MudSharpCore/Economy/Commerce/CommercialBoard.Finance.cs), [partial delivery and freshness](../../MudSharpCore/Economy/Commerce/CommercialBoard.Handover.cs). Deduplicate a commission and its underlying task. |

**Match the actual goods.** Use [merchandise matching](../../MudSharpCore/Economy/Shops/Merchandise.cs), required skins, characteristics and observable condition. For commodities include material, tag hierarchy, characteristic restrictions and mass. Flour and grain can share a material. A bolt of linen and loose flax can share a shop keyword. Neither pair is interchangeable. Search only visible descriptions, distinguish related goods from valid substitutes, and preserve the contract's own matching rules. A supply contract may allow identical goods bought elsewhere. A directed purchase can require the specified shop and line. Do not produce a pretend matching item or split a real stack to quote.

**Compare like lots.** An explicit count or mass requests that exact comparison. Otherwise build a small set of candidate quantities.

- Test the lots actually requested by open orders. Respect whole-lot and partial delivery rules.
- For ordinary buyers test one item or one pricing weight, the [applicable volume thresholds](../../MudSharpCore/Economy/Shops/Shop.Deals.cs) on both sides, and the largest publicly available lot within the buyer's limit. Include the last feasible amount below a threshold when a deal can worsen the price. Convert weighted thresholds to a common mass using each shop's own pricing weight, then use native weight and quantity rules. Drop duplicates and amounts beyond saleable supply or demand.
- Quote the whole lot on both sides. Never multiply a rounded single-unit quote or scale a fixed fee. A trader paying 12 per unit to sell at 10 loses money on one. If ten units cost 8 apiece the trip earns 20 before other costs. Discover this without requiring the player to know the deal in advance.

Check mandatory lot size, expiry, receipt conditions and current saleability. Indicate spoilage or tight deadlines. Travel time and continued availability cannot be promised. Label the shortlist as examples of profitable lots. Arbitrary quantity-sensitive progs and rounding can make another amount better.

**Rank by gross margin per stated lot** within a currency. Show cash required, amount receivable, absolute surplus, return on outlay when positive, and break-even allowance for unpriced costs. Subtract known mandatory charges once. An agent buying with someone else's money earns a fee. Reimbursement is recovery of outlay. List those separately from independent resale. Show conditional leads separately from positive comparable margins. Omit non-positive trips from the shortlist and explain a loss on a specific ware query. Never use two retail asks as a trade.

Initially compare markets using the same tender. For different currencies show both local amounts and mark the margin unknown. The global accounting factor cannot guarantee an exchange. A later extension can quote an accessible [bank exchange rate](../../FutureMUDLibrary/Economy/IBank.cs), actual charges and availability. List unpriced freight, labour, loss and risk alongside the margin.

Limit the initial comparison to a named pair with a short ranked page, a filter and a continuation. Build candidate groups by market and product identity before pricing. Avoid a global source × buyer scan and evaluating every possible quantity. Check the cost of cold [employment loading](../../MudSharpCore/Economy/Shops/Shop.Employment.cs) before enabling large markets. Use bounded world-thread work and batch unresolved public-order reads if needed. A truncated search must say so. Recheck permissions and freshness when continuing. Never reserve stock, claim work, roll a negotiation, trigger settlement or post a transaction during discovery.

## A report that can be sold

The valuable entry on the report is **when the market was surveyed and how thorough that survey was**. A well-travelled scout can produce several copies to sell. A purchaser need not have been there. A late copy of an old report remains old.

```text
> read report
Hillford · A thorough survey of the grain hall, wharves and trading houses
Surveyed three days ago. Written this morning.
You make sense of the figures and update your knowledge of Hillford.

> appraise market known
Harbour    Scouted today       Automatic
Hillford   Report, 3 days old  Very Easy
```

### A reusable way to pass arguments to crafts

**`for Hillford` is new syntax.** Today [craft begin](../../MudSharpCore/Commands/Modules/CraftModule.cs) looks up the craft name and has a special case for `at <grave> [illicit]`. [Preview](../../MudSharpCore/Commands/Modules/CraftModule.cs) looks up a name. The existing [craft](../../FutureMUDLibrary/Work/Crafts/ICraft.cs), [input](../../FutureMUDLibrary/Work/Crafts/ICraftInput.cs) and [product](../../FutureMUDLibrary/Work/Crafts/ICraftProduct.cs) contracts have no shared way to declare arguments supplied at the start of a craft.

Add a small opt-in facility to the [crafting system](../Crafting/Crafting_System_Runtime_and_Extensibility.md). Each craft type, input or product can declare named arguments. The market report product declares a required `market` argument, introduced by `for`, resolved to a market the author knows. Another craft could use `for` for a recipient or an input could request `from <container>`. Only declarations on that craft give the words meaning. The command parser need not know what a market is.

```text
craft preview "market report" for "Upper Hillford"
craft begin "market report" for Hillford
```

1. Collect declarations when validating a craft revision. Each specifies a key, keyword, value type, resolver, required flag and help text. Merge identical shared declarations, resolve each value once and reject conflicting keys or keywords. Generate the usage hint from the declarations.
2. Share the parser between preview and begin. Preserve existing whole-name matches, quoted names and abbreviations. Use the raw remaining command and [quote-aware tokens](../../FutureMUDLibrary/Framework/StringStack.cs) for argument boundaries. Split only at declared, unquoted keywords after a valid craft name. An ambiguous split should ask for a quoted name. Reject duplicate, missing, unknown or inaccessible arguments before reserving inputs. Preview checks feasibility without a roll, training, a knowledge change or a reservation.
3. Carry immutable, typed values for this run through feasibility, input scouting and reservation, and product creation. Resolve access as the acting character. Save stable IDs and any declared frozen data with the craft revision on the [workpiece](../../MudSharpCore/GameItems/Components/ActiveCraftGameItemComponent.cs). On [resume](../../MudSharpCore/Work/Crafts/Craft.cs) revalidate the saved targets and permissions. Never resolve the old name to a different target.
4. Leave ordinary [craft callers](../../MudSharpCore/Work/Crafts/Craft.cs) with an empty argument set. A job or NPC that cannot supply required values must decline the craft before spending anything. Keep grave targeting, illicit checks, worker restrictions and [saved grave data](../../MudSharpCore/GameItems/Components/ActiveCraftGameItemComponent.cs) compatible. The first release can leave that special case in place. There is no need for a general command language or a rewrite of all existing products.

### Report production and reading

1. Add a `Market Report` product and a non-stackable item prototype with a dedicated readable component. One recipe consumes a blank sheet and uses writing tools. On begin, validate script, language and knowledge, require the **trained** base assessment, and freeze the selected market, original survey instant and original stage before reserving supplies. Use [the blank sheet check](../../MudSharpCore/GameItems/Components/PaperSheetGameItemComponent.cs). Let the craft consume the sheet once. Do not call `ConsumePage` as well or sacrifice an existing document.
2. Save the frozen survey, author and writing choices on the workpiece. Only that author may resume this recipe. Revalidate the author, market, clock and frozen survey on completion. Use the [successful completion hook](../../MudSharpCore/GameItems/Components/ActiveCraftGameItemComponent.cs) to stamp one output once. A normal [phase product](../../MudSharpCore/Work/Crafts/Craft.cs) can exist before success. A preview, interruption, failure or cancellation must yield no usable report. Preserve normal craft input rules and recovery. Learning more while writing never changes the chosen source.
3. Store version, market ID, survey instant with clock identity, starting stage, writing reference and provenance on the item. Show a legible title, date and thoroughness so a buyer can assess its age. A separate issue date is optional. Keep the structured facts immutable. The item can be sold, stolen, transported, reread or destroyed. Any owner may resell the physical copy.
4. Expose one `IWriting` through [IReadable](../../FutureMUDLibrary/GameItems/Interfaces/IReadable.cs). Hook both whole-item and numbered [read](../../MudSharpCore/Commands/Modules/LiteracyModule.cs) after access, seals and [comprehension](../../MudSharpCore/Character/CharacterCommunication.cs) succeed for that writing. Use the existing reading result once. The reader acquires the survey without an Appraisal prerequisite. Later queries use the reader's own checks. Descriptions, shop previews and copies of ordinary writing never grant structured knowledge. Attach the benefit to the original component and writing pair.
5. Compare both assessments at the same market instant, with the same reader rate, using **unrounded** aged stages. Keep the lower number. Equal, expired or worse information leaves the current record untouched. Import the original instant and stage without changing the attempt window. A merchant transcribing another report passes on exactly that source. Only completed scouting advances the date through ordinary play.

An Automatic survey three game days old gives **Very Easy** for a normal reader, **Trivial** at 0.5 decay and **Hard** at 2.0 decay when the global rate is 1. Reading it again tomorrow makes it four days old. Nobody inherits the author's skill, successful rolls, personal discount, secret knowledge or merit. A report from a deleted market, an incompatible clock, a future date or a damaged payload should remain readable as paper with no mechanical benefit.

## Setting a character's market knowledge

Give staff and FutureProg the **same authoritative setter**. It takes a character, a specific market, an observation time and the base difficulty **at that time**. For example, setting Automatic three game days ago gives Very Easy today at ordinary rates. This lets builders prepare a character's history, reward a contact's tip, or model losing a network of informants.

### Admin command

Extend the existing [Admin-only market command](../../MudSharpCore/Commands/Modules/EconomyModule.cs). Use the [market being edited](../../MudSharpCore/Commands/Modules/EconomyModule.cs) to keep the requested syntax unambiguous.

```text
market edit Hillford
market knowledge <target> <timestamp> <difficulty>
market knowledge Lucia now "Very Easy"
market knowledge 1427 "<in-game date and time>" Automatic
market knowledge Lucia now Impossible
```

Accept a unique character name or [character ID, including offline targets](../../MudSharpCore/Commands/Modules/EconomyModule.cs). Require an explicitly selected market. Accept `now` on that market's clock or a quoted [market-local date and time](../../MudSharpCore/Commands/Modules/EconomyModule.cs). Accept named difficulties case-insensitively, including quoted multiword names, or integer stages 0 through 10. Confirm the target, market, time, assigned stage and effective difficulty today. Explain an invalid input without changing anything.

### FutureProg

Register `setmarketknowledge` as a state-changing built-in returning **Boolean**. Supply parameter help and examples. Take an explicit typed market because progs have no editor context. Use the existing [`tomarket` lookup](../../MudSharpCore/FutureProg/Functions/BuiltIn/FrameworkItemLookupFunction.cs) for a name or ID.

| Proposed signature | Effect |
| --- | --- |
| `setmarketknowledge(Character target, Market market, MudDateTime timestamp, Text difficulty)` | Set the stage at a particular game instant. |
| `setmarketknowledge(Character target, Market market, Text difficulty)` | Use the selected market's current time, as with the command's `now`. |

Provide the same two overloads with a whole `Number` for difficulty, consistent with [existing numeric difficulty arguments](../../MudSharpCore/FutureProg/Functions/GameItem/CommercialQuality.cs). Each of these examples is a complete return statement for a Boolean prog with the indicated variables in scope.

```text
return setmarketknowledge(@who, tomarket("Hillford"), @surveyed, "Automatic")
return setmarketknowledge(@who, @market, "Very Easy")
return setmarketknowledge(@who, @market, @surveyed, 3)
```

Use an in-game `MudDateTime` for `@surveyed`. The [zero-argument `now()`](../../MudSharpCore/FutureProg/Functions/DateTime/NowFunction.cs) returns real-world UTC. The short overload avoids needing to look up a calendar. A prog can grant knowledge to a player without granting staff commands. Keep calls in deliberately authored actions, away from read-only eligibility, display and preview progs.

### Shared rules

- Resolve the canonical character and market. Validate the enabled feature and market, clock, timestamp and difficulty before writing. A null or unknown target, missing market, `Never`, mismatched clock or calendar, future date, unknown name, fractional or out-of-range stage fails without mutation. The command reports the reason. The prog returns `false`.
- Deliberately replace an existing assessment, even with worse or older knowledge. Setting Impossible restores the unscouted baseline. If the setter changes the survey, discard partial scouting credit for that market. Any continuing assignment starts from the new base on its next valid tick. Leave other markets, previously issued items and the attempt window alone.
- Persist the same survey data as ordinary scouting. Return `true` for a successful write or an identical assignment. A repeat of the same explicit timestamp and stage has no further effects. No setter rolls a check, teaches Appraisal, reveals hidden information or grants a commercial pass. A character without Appraisal can still try the basic outlook.

For example, a contact gives Lucia a tip about Hillford at noon on Tuesday. A prog that runs at noon on Friday passes Tuesday's game timestamp and `"Automatic"`. At the default rates Lucia has Very Easy knowledge, exactly as if staff had entered that date and difficulty. If the same prog runs again at noon on Saturday with the same timestamp, her knowledge is now Easy. Passing the short overload on Saturday would give her a fresh survey instead.

## Implementation scope

Make the feature optional. Preserve existing Appraisal, trade, projects, reading and builder permissions when disabled. No economic history database, price-observation ledger, forecasting or new settlement system is needed.

| Increment | Deliverable and evidence before moving on |
| --- | --- |
| 1. One market and two ways to set knowledge | Add the market property, global decay, merit, character state, project impact, both checks, outlook and prices. Include the admin command and FutureProg setter from the start so builders can reproduce any age and difficulty. Verify new and upgraded markets, cloning, save/load and the examples below. |
| 2. Reports and argument support | Add declaration and binding support, then the recipe, item and reading hook. Check an input and a product sharing an argument, conflicting declarations, quoted names, ordinary recipes, legacy graves and automated callers. Test failed comprehension, multiple readers, copying, inferior reports, interruption, wrong resumer and restart before and after output release. |
| 3. Local trade | Extract viewer-safe shop and public work queries. Deliver `work` and `ware`. Compare against ordinary lists, checkout and handover for items, weighed goods, mixed quality, ageing stock, taxes and purchase limits. Verify priority, employment restrictions, withdrawn funding, linked calls and a world without commercial contracts. |
| 4. Profitable travel | Add both directions of route discovery. Reproduce the wheat example, then take the order, remove stock, change a tax, hide one end and change currency. With no orders, discover the ten-unit profit above and lose it when the buyer only wants nine. Assert no stale profit, duplicate demand or remote authority. Measure a large cold market and repeated filtered requests on the game loop. |

### Acceptance cases for the knowledge rules

- At two ticks per step, earn one tick, log out in the right zone and receive the second tick offline. Expect Insane and a dated assessment. Move to another zone, log out and verify no progress or date change at the next tick. Return and complete the remaining steps. Verify shared zones, a missing worker location, ordinary project starts, partial progress, a changed tick setting, restart and no double credit.
- Verify the exact boundary before and at each stage, 10 steps from cold, maintenance at Automatic, a non-Earth day, a rapid clock, global rates 0, 0.5, 1 and 2, and the merit and flaw. Verify a three-day-old Automatic report gives the same result as an equivalent direct assignment. Compare two records at 3.25 and 3.75 stages to ensure the better one lasts longer.
- Give a non-merchant a readable report and exercise all three basic results. Deny work, named wares, routes, authorship and scouting even at Automatic. Exercise a failed trained roll, an abject outcome with a passing roll, a missing check, secret influences, stress hysteresis and exempt prices. A failed search must not enumerate hidden entries.
- Exercise both setters at the same market instant with a named difficulty and numeric stage. Compare stored state and effective difficulty after restart. Cover an unselected market, insufficient admin permission, an offline ID, a null prog target, an invalid stage, an incompatible clock, a future date, identical input and an intentional downgrade. Verify no extra roll, accidental refresh or change in a second market.

### Persistence and setup

**Markets.** Extend [IMarket](../../FutureMUDLibrary/Economy/IMarket.cs), the [database model](../../MudsharpDatabaseLibrary/Models/Market.cs) and [runtime market](../../MudSharpCore/Economy/Markets/Market.cs). Plan a migration and snapshot for the non-null integer `Markets.MarketScoutingTicksPerProgress` with database default 1. Cover creation, loading, cloning, editing, showing, saving and upgrading an existing game. Reject zero, negatives and fractions. Keep the global ageing setting out of market rows.

**Characters.** Use a versioned saving effect on the canonical character, following the [saved appraisal judgement](../../MudSharpCore/Effects/Concrete/AppraisalJudgement.cs) pattern. Key each survey and short-lived check result by [identity](../../FutureMUDLibrary/Character/CharacterInstanceIdentityComparer.cs) and market. Use the actual worker or reader for location and comprehension. Save the active project binding, partial ticks and current progression separately from the transferable survey. Prune invalid references and elapsed attempt windows. Keep at most one survey per market, plus one window for each check type. Avoid a timer per character.

**Builders.** Provide an optional setup package alongside [Commercial Appraisal](../../DatabaseSeeder/Seeders/AppraisalSeeder/AppraisalSeeder.cs) with both check definitions, one project and one report recipe. Reuse `AppraiseCommandSkill`. Cover both skill packages and upgrades of already seeded games. Preserve custom checks. A missing paper prototype should leave report crafting pending while the other features remain usable.

Use an opt-in setting and a versioned `MarketKnowledgeRules` definition following the [existing Appraisal rules](../../MudSharpCore/Economy/Appraisal/AppraisalRules.cs). Expose the market's zone override, publication list and public labels through staff editing. Add a preview as a selected viewer that cannot award knowledge. Flag missing references, ambiguous counters and unavailable clocks. Default to no publication until enabled. A single market should work with its existing zone, a linked shop and no scripting. A second market is only needed for travel.

**Where the effort lies.** The outlook and price factors already have authoritative readers. The largest piece is getting safe, comparable trade terms out of the existing local commands. Prove this with one shop, one buyer and one order before building the route search. Independently prove that the craft arguments and frozen assessment survive interruption and restart. No private-world installation is assumed.

**Acceptance plan.** Extend the [market](../../MudSharpCore%20Unit%20Tests/MarketEconomyTests.cs), [appraisal](../../MudSharpCore%20Unit%20Tests/CommercialAppraisalTests.cs), [commodity pricing](../../MudSharpCore%20Unit%20Tests/ShopCommodityPriceTests.cs), [commercial contracts](../../MudSharpCore%20Unit%20Tests/Economy/Commerce/CommercialContractTests.cs), project, craft and seeder suites. Rehearse the two-town journey on a disposable server with two players and a cold restart. Check that the only persistent effects of browsing are the assessor's own judgements.
