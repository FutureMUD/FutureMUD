---
slug: market-knowledge
category: Economy
summary: Enable market scouting, publish local news and trade offers, make dated reports, and set a character's knowledge from staff commands or FutureProg.
---

# Market knowledge and trading journeys

A merchant can spend an afternoon learning the Harbour market, write up the survey and sell it to a miller. The miller can use it to assess shortages, stress and price changes without Appraisal training. To locate a buyer, quote an order or compare the journey to Hillford, a character needs Appraisal and a successful commercial assessment.

A survey belongs to one character and one market. It records **how well the character understood that market at a particular game time**. Every successful enquiry uses today's public news, stock and terms. If another player takes an order, even a perfect report cannot bring it back.

## Set up a first market

1. Install a skill package, [Commercial Appraisal](Commercial_Appraisal_Builder_Guide.md) and the optional **Market Knowledge** package. On an upgraded game apply the engine migrations first. The package binds its personal project, supplies missing checks and enables `MarketKnowledgeEnabled`. A game without the package starts with the feature disabled. Each market starts unpublished.
2. Choose an [existing market](Markets_and_Shoppers_Builder_Guide.md) with a running reference calendar and clock. Locate one trading permanent shop that uses this market for pricing. Note its ID and a category it sells.
3. As an administrator, substitute your market name and shop ID in the example below.

```text
market edit Harbour
market set knowledge on
market set scoutingticks 1
market set publish shop 12 remote
market show
```

The economic zone's timekeeping zone is the default place to scout. Use `market set scoutingzone <zone>` for a different physical district and `market set scoutingzone default` to restore the link. Check the resolved zone, time to Automatic and publication warnings in `market show`. Two markets can share a zone. Each requires its own scouting assignment or report.

For a quick check with a test reader, use `market knowledge Lucia now Automatic` and have Lucia try `appraise market Harbour` and `appraise market prices Harbour`. An empty news section is normal until you publish something. Use `market preview Lucia` to inspect the outlook and prices visible to that reader on a pass. The preview leaves surveys and rolls untouched.

## Decide what travellers may learn

Keep the market selected. Replace IDs with the ones for your own world.

| Command | Effect |
| --- | --- |
| `market set publish population 5 Dockworkers` | Publish that population's current numeric stress and active stress band under the given label. |
| `market set publish influence 14 The ferry has closed.` | Show this wording while the event is active and the event's visibility prog allows the reader to know about it. |
| `market set publish shop 12 remote` | Include eligible public offers, buying terms and stock from a linked permanent shop. Its shopfronts also count as receiving sites. |
| `market set publish room 321 local` | Include calls for delivery to this receiving room only while the reader is there. |
| `market set publish shop 12 off` | Withdraw that listing. Use `off` in place of a label or mode for any publication. |
| `market set knowledge off` | Suspend this market's assessments and scouting. |

Shop and room modes are `remote` and `local`. For a local shop the visitor must be in a shopfront. Assign one receiving room to a single market. Resolve any collisions shown in the editor before relying on that counter. A purchase order belongs to the buying shop. A public commission belongs to the destination, even when its reference supplier is elsewhere.

Use public wording that makes sense in character. The survey cannot reveal a hidden cause, a future event, population reserves or a private invitation. A hidden cause can still change the displayed price. Shop permissions, first refusal, eligibility and funding apply to the reader. Keep visibility and pricing progs free of side effects because an enquiry may call them from another town.

## Scout and maintain a survey

```text
appraise market known
appraise market scout Harbour
appraise market known
project quit <active project id>
```

Scouting uses the ordinary personal project work slot. Start it in the assigned zone with a qualified character. At each labour tick the game checks the worker's physical location, assignment and eligibility. Offline work counts. Moving away pauses progress, keeps incomplete ticks and lets the survey age. Returning resumes from the current assessment. Quitting discards incomplete ticks. A generic project start cannot select a market.

An unfamiliar market starts at **Impossible**. One complete group of ticks earns one easier step, first to Insane and eventually to Automatic. Further groups refresh the survey time. Only a complete group changes the information a merchant can write down. Scouting continuously preserves the earned progression even on a fast clock.

| Market Scouting Ticks Per Progress | First step | Ten steps to Automatic |
| --- | --- | --- |
| 1, the default | 15 minutes | 2 hours 30 minutes |
| 2 | 30 minutes | 5 hours |
| 3 | 45 minutes | 7 hours 30 minutes |

These times assume the default `ProjectTickMinutes` of 15 real minutes and uninterrupted work. The project scheduler sets the next tick. Set `market set scoutingticks 2` for a more complex market. Use positive whole numbers. Changing the requirement never awards progress immediately.

## Age and difficulty

`MarketKnowledgeDecayStagesPerDay` is a game-wide static configuration. The default is **1 stage per complete game day**. Set it to `0.5` for one stage every two days, `2` for two stages per day or `0` to suspend ageing. Use `show staticconfig MarketKnowledgeDecayStagesPerDay` to check the setting and `editstaticconfiguration MarketKnowledgeDecayStagesPerDay` to edit it. Use an invariant decimal point for the stored number.

For a character-specific adjustment, create a [character merit](Merits_Flaws_and_Knowledges_Builder_Guide.md) with `merit edit new "Market Memory" "Long Commercial Memory"` and `merit set multiplier 0.5`. A flaw with multiplier `2` doubles the rate. Give a character one applicable memory modifier. Conflicting modifiers revert to the ordinary rate and notify staff.

Age equals the original difficulty number plus elapsed market days times the game rate times the reader's multiplier. The game compares the full value before dropping the fraction for a check. Ten or more means Impossible. At ordinary rates an Automatic report from three days ago gives Very Easy today. A reader with the half-rate merit gets Trivial after the same three days.

## Read or write a report

A merchant with a usable survey needs a blank sheet of paper, a working writing implement and an appropriate writing language and script. Use the usual writing setup, then try the recipe.

```text
craft preview "market report" for "Hillford"
craft begin "market report" for "Hillford"
get report
read report
appraise market known
```

Preview checks the requirements without rolling. Starting the craft requires a trained pass at the survey's base difficulty. It freezes the market, original survey, writing choices and author. If interrupted, only the original author can resume. Finishing requires the frozen survey to remain usable. The recipe consumes the paper and produces one readable item.

A recipient has to understand the writing with `read report` or `read report 1`. Looking at the cover, taking the item or copying the words into another book grants nothing. Several readers can use the same report. Each uses their own decay rate and keeps the better survey. Rewriting, rereading and reselling preserve the original timestamp. A buyer without Appraisal can assess the outlook and category prices while the survey remains useful.

If the recipe is missing, check the [package prerequisites](../Seeding/Seeders/MarketKnowledgeSeeder.md) for blank paper and writing implements. The package can install scouting and checks first and add the report recipe on a later run.

## Find work and compare trips

| Player command | What the result means |
| --- | --- |
| `appraise market known` | Local and remembered markets, source, survey age, difficulty and the active assignment. |
| `appraise market Harbour` | Visible news, stress and active stress bands. |
| `appraise market prices Harbour grain` | A category factor of ×1.25 means 25% above base. Omit the category for the full list. |
| `appraise market work Hillford` | Eligible public orders, supply calls, purchasing work and agreements, plus local follow-up commands. |
| `appraise market ware Harbour item bolt` | Compare the whole held sample with actual merchandise and order requirements. |
| `appraise market ware all 8kg "cleaned wheat"` | Find sources, buyers and supply work for a particular lot across markets the reader can assess. |
| `appraise market routes Harbour Hillford` | Compare public stock with demand in both directions. |
| `appraise market routes Harbour Hillford 10 paper` | Test that lot explicitly, including any loss. Append `page 2` for another page where available. |

Use a market ID or quote a multiword name. Use `appraise "market"` for an ordinary item called market. Basic information requires a pass at the current base difficulty. Work and ware enquiries require positive Appraisal training and a pass one step harder. Routes require the offer pass and a pass two steps harder at **both** ends. Impossible always blocks the enquiry. The game reuses a set of rolls for one game hour per market and check. A better survey can make the same roll sufficient. Repeating the question does not train a skill or refresh a survey.

Compare the **actual lot**. If a stationer charges 12 coins each or 80 for ten, a buyer paying 10 apiece offers a gross surplus of 20 on ten. A buyer with room for nine cannot make that trip profitable. A category increase may have no effect on an exempt merchandise line. Merchandise pricing, trade terms and ordinary appraisal of an item's value are separate.

Routes show example quantities at current terms. The surplus is how much the trader can spend on freight, labour, spoilage and risk before breaking even. Different currencies show both amounts and an unknown margin. Buyback rates remain subject to inspection and funds. Purchasing work pays a fee and can involve a spending limit or reimbursement. A standing agreement offers future work subject to calls and funding. The game does not reserve stock, claim work or transfer money during an enquiry.

Check the deadline and shelf life before setting off. Use the listed `orders claim`, `commission accept` or `agreement sign` command where the contract allows. If the search reaches its limit, narrow the market or the ware. A new page makes a fresh search and reflects withdrawals and sales since the previous page.

## Set knowledge for a character

Select the market first. The admin command accepts a unique character name or character ID, including an offline ID. Use `now` or a quoted game date and time on that market's calendar. Difficulty accepts a name or a whole number from Automatic (0) to Impossible (10).

```text
market edit Hillford
market knowledge Lucia now "Very Easy"
market knowledge 1427 "1/1/1300 00:04:00" Automatic
market knowledge Lucia now Impossible
```

Replace the sample date with one valid in the game's past. The command confirms the original stage and today's effective stage. Setting Impossible resets the base to the unscouted difficulty.

The same setter is available in [FutureProg](FutureProg_Builder_Guide.md). Each example is a separate Boolean return statement. Supply a Character named `who`, a Market named `market` or use `tomarket`, and a MudDateTime named `surveyed` where shown.

```text
return setmarketknowledge(@who, tomarket("Hillford"), "Very Easy")
return setmarketknowledge(@who, @market, 3)
return setmarketknowledge(@who, @market, @surveyed, "Automatic")
return setmarketknowledge(@who, @market, @surveyed, 0)
```

The short form uses the market's current game time. The long form takes an in-game instant. FutureProg's zero-argument `now()` returns a real-world timestamp. Invalid characters, disabled markets, future or incompatible dates, and invalid stages return false without a write.

The command and prog can deliberately downgrade knowledge. A changed assignment clears that market's incomplete scouting ticks. Repeating an identical timestamp and stage succeeds without further changes. Other markets, issued reports and existing roll windows stay intact. Use the setter in an action such as a contact delivering a tip. Keep it out of visibility, preview and pricing progs.

## Check a new installation

Give a test reader a report, withdraw the shop with `market set publish shop 12 off` and compare the same enquiry before and after. The shop should disappear immediately while the survey date stays the same. If a trained reader can see news but no orders, check the harder assessment, the shop's trading state, publication mode, funding and any first-refusal period. A world without the commercial board can still advertise eligible ordinary public supply orders.
