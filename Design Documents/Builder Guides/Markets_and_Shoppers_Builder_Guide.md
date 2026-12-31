---
slug: markets-impacts-and-shoppers
category: Economy
summary: Connect tagged goods and shop prices to a regional market, stage a grain shortage, and schedule a virtual shopper with a budget.
---

# Markets, impacts and shoppers

If this is the region's first market, establish the currency and the shop's tax jurisdiction first. [Economic foundations](Economic_Foundations_Builder_Guide.md)

A **market** sets price multipliers for categories of goods. A **market influence** changes the supply, demand or price inputs for a period of in-game time. A **shopper** is a scheduled virtual customer with a budget. It can remove stock and generate a sale at a trading shop. Set up pricing first so you can measure a shortage without a shopper buying your test stock in the meantime.

## Connect one product to a market

Once pricing works, [Market knowledge and trading journeys](Market_Knowledge_Builder_Guide.md) explains how to let scouts publish reports and discover offers at selected counters. A shop's pricing market alone grants no remote access.

Use an Admin character, a test economic zone, and a permanent shop that already sells a single unstacked, tagged item, such as a sack of grain. Have a customer run `list` at the shop and record its ordinary price. For an easy comparison, use one sale item, a fixed base price and no promotional deal. Record the shop, zone and existing grain tag IDs. [Shop setup and merchandising](Shop_and_Banking_Builder_Guide.md)

Create a category for the grain and a market in the shop's economic zone. These are separate records. Creating a category needs an existing item tag. For ordinary goods, use `item set tag <tag-id>` on an item revision if needed, approve it, and check the actual goods you stock.

For commodities such as grain, flour and bran that use the same pile prototype, set the relevant tag on each commodity profile and stock piles with the corresponding tag. The market checks the profile tag even when the shelf is empty. A broad tag on the shared prototype can apply to every pile. `shop merch set marketprice` toggles a listing's exemption. Check **Ignore Market Pricing** before toggling it.

If a commodity tag is solely for pricing, set its visibility prog to `AlwaysFalse`. The short and full descriptions will show the material without the internal tag name. Tags with a visibility prog are shown only to characters who pass it. Pile matching, crafting and prices still use the tag.

```text
mc new <grain-tag-id> Harbour Staples
mc set eunder 50%
mc set eover 50%
mc close
market new <economic-zone-id> Harbour Market
market set category Harbour Staples
market show Harbour Market
market close
```

`market set category` toggles membership, so check the market before repeating it. At the shop, use `shop set market Harbour Market` and `shop info`. Have the customer check `list` again. With the default formula and no applicable influence, supply and demand are both 1, giving a multiplier of 1. A shop needs an explicit pricing market even if it shares the market's economic zone.

For a wider family such as provisions, a category can use `mc set type combination` and `mc set component <category> <weight>`. Inspect the constituent categories and weights before applying a shortage to the family. If several categories match an item, the market takes the highest matching price multiplier. An item with no match receives 1.

## Stage a grain shortage

Make a reusable influence template and then start an instance in Harbour Market. The template describes the effect. The instance supplies the affected market and dates. With no dates on `mi begin`, the instance starts now on the economic zone's reference calendar.

```text
mit new Harbour Grain Shortage
mit set impact "Harbour Staples" -20% 0% 0%
mit close
mi begin "Harbour Market" "Harbour Grain Shortage"
mi set duration 1.00:00:00
mi list market "Harbour Market"
market show Harbour Market
```

The three percentages are changes to supply, demand and the flat price adjustment, in that order. Here supply becomes 0.80 and demand stays 1.00. Under the default formula and the two 50% elasticity settings, the multiplier is **1.125**. The shortage relative to the smaller quantity is `(1.00 - 0.80) / 0.80 = 0.25`, then `1 + 0.50 × 0.25 = 1.125`. For a base price of 80, expect 90 before taxes, deals and currency rounding. Compare customer quotes on a tagged product and an untagged control.

Use `eunder` for shortages, when demand exceeds supply, and `eover` for gluts, when supply exceeds demand. If you tuned the values in an older build, inspect `mc show <category-id>` and use the reported oversupply and undersupply values to decide whether to retune the category.

A flat price impact adds to the computed multiplier. For example, `mit set impact "Harbour Staples" 0% 0% 10%` describes a ten-percentage-point adjustment with neutral supply and demand. Each setting replaces the impact row for that category. Use distinct templates for events you want to overlap. Check the market's actual `formula` before using the example arithmetic in a customised economy.

For a future event, use `mi begin <market-id> <template-id> "<start date and time>" "<end date and time>"` with dates valid in the zone. To edit a running instance select it with `mi edit <influence-id>`. Use `mi set impact` on that instance, `mi set until` to change its expiry, or `mi end <influence-id>` to end it early. Confirm the proposal and verify the baseline quote returns when no other active influence applies. The start is inclusive and the end is exclusive. A quote at the boundary uses the new prices even between hourly updates.

For a town living on reserves, keep the interruption and the reserves separate. Put an open-ended supply reduction on grain and add two smaller positive supply influences with different end dates. Add flour as a weighted combination of grain and milling, then use flour in a bread category. Tag the loaves with the bread category. Compare the prices for grain, flour and bread as each reserve expires. Ending one interruption leaves all the other instances alone. These influences change prices. A merchant still needs physical stock.

## Model household pressure

A market population describes households' category needs and the effect of prices on their budget. It has its own income factor, savings and stress thresholds. A virtual shopper has its own spending budget and schedule. Create each when you want both price pressure on households and actual sales at shops.

```text
marketpopulation new "Harbour Market" Harbour Households
marketpopulation set scale 250
marketpopulation set income 1
marketpopulation set savingscap 6
marketpopulation set savings 2
marketpopulation set need "Harbour Staples" <amount-in-zone-currency>
marketpopulation show Harbour Households
marketpopulation close
```

The need is an expenditure in the zone currency. Savings are measured in budget cycles. The hourly budget update adds to or draws on savings. Restarting the server or editing the population previews its current budget without spending another cycle. To model lost wages during an event, edit the live influence and use `mi set popimpact <population-id> -10% 1`. This applies a negative additive income impact with a neutral multiplier. Check the population's effective income and stress as its budget updates. Use `marketpopulation set stress add <threshold> <name> <start-prog-or-none> <end-prog-or-none>` when crossing a threshold should trigger a response. `set flicker` on the population configures the margin for leaving a stress state.

## Give a virtual shopper one shop and one purchase

For a predictable first trip, give the test shop just one eligible, unstacked item. Restrict the shopper to the shop's ID. A shopper selects from **trading, ready shops across its economic zone**. Several markets can share that zone.

Create a Boolean FutureProg with one Shop parameter named `candidate`. Use `prog edit new HarbourGrocerOnly`, `prog set return boolean`, `prog set parameter add candidate shop` and `prog set text`. Enter `return @candidate.id == 123`, replacing 123 with your shop ID, finish the editor with `@` and confirm compilation. [FutureProg for builders](FutureProg_Builder_Guide.md)

```text
shopper typehelp simple
shopper edit new simple <economic-zone-id> "Harbour Weekly Buyer"
shopper set shop HarbourGrocerOnly
shopper set budget <amount-in-zone-currency>
shopper set interval every 1 week
shopper set next <local-date> <local-time>
shopper show "Harbour Weekly Buyer"
shopper close
```

Choose a budget at least as large as the quoted price, and set the next trip a little ahead of the local game clock. New simple shoppers start with a zero budget, accept-all selection progs, equal weighting, and empty-shop skipping enabled. The `shop` and `item` progs decide eligibility. `shopweight` and `itemweight` return numbers for weighted random selection. Start with the default item progs. For a custom item filter, use a Boolean prog taking Item. For an item weight, use a Number prog taking Item. Both can also take Merchandise as the second parameter and the quoted price as a Number third parameter. Older saved item progs declared with Shop first receive the selected shop until you replace them.

The [optional shopper history job](../Core/Server_Maintenance.md#shopper-and-staff-investigations) can trim older diagnostic entries. A founder can inspect its age and per-shopper minimum with `maintenance show shopperlogs`. The latest `noshop` and `skipped` entries survive. Shop sales and accounting records have independent lifetimes.

After the trip, run `shopper log "Harbour Weekly Buyer"`. Look for the selected shop, a `buy` line for the item, and `finish`. Check the shop's sale record, stock count and proceeds. A virtual purchase consumes the sold item or reduces a stack, and the native sale can trigger merchandise auto-reorder. With reorder enabled, a full shelf after the trip can coexist with a completed sale.

| Observation | What to inspect |
| --- | --- |
| The influence appears but the quoted price stays level | Dates on the live instance, the shop's selected market, the product's tags, category membership, elasticity, and competing active influences. |
| Another shop gets the sale | The shopper's economic zone and Boolean shop-selection prog. A market's name is not a shop selector. |
| The shopper logs `noshop` | Check whether the shop is trading, ready, eligible and stocked. After correcting a failed run, inspect the next scheduled time and use `shopper set next` to schedule another trial. |
| A shop is selected but there is no `buy` entry | Inspect its available merchandise, shopper budget, quoted prices, and item selection or weighting progs. Test a single unstacked item first. |
| Cash changes but population stress does not | Inspect the population's own needs, savings, effective income and thresholds through `marketpopulation show`. Shopper spending and household budget evaluations run independently. |

## Schedule a population shopper

The optional `population` shopper buys only the merchandise you list. Choose a market population and shops in the same economic zone. Each shop must also use that population's market for pricing.

```text
shopper edit new population <zone-id> "Harbour Household Buyer"
shopper set population <population-id>
shopper set budget <amount-in-zone-currency>
shopper set units 3
shopper set line <shop-id> <merchandise-id> essential 5
shopper set line <other-shop-id> <other-merchandise-id> discretionary 2
shopper set preview
shopper set interval every 1 day
shopper set next <local-date> <local-time>
shopper show "Harbour Household Buyer"
shopper close
```

The budget is a maximum for the entire visit, in the zone currency. The unit cap is also shared across all lines. A new shopper has a zero budget and no lines, so it cannot buy until configured. A line's final number is the minimum number of retail units to leave in that line. For example, a reserve of 5 permits a purchase from a stock of 6 and stops at 5. Registered equipment is never purchased. Use `shopper set line` again to replace the classification or reserve for the same shop and merchandise IDs. Use `shopper set remove <shop-id> <merchandise-id>` to remove a line.

For goods sold by weight, one unit is the pricing weight shown when you add the line. If onions are priced per 250 g, a reserve of 3 protects 750 g in whole portions. A visit can take one portion from a 1 kg pile, leaving 750 g. The portion must fit in one pile. Check the saved weight with `shopper show <id>`. If a builder changes how much a unit weighs, review the budget and reserve and set that line again before purchases resume.

Essentials are considered first, in configured order. The remaining unit allowance for discretionary goods is reduced by the population's current stress. At 25% stress, for example, four remaining units give an allowance of three. A fractional allowance is rounded up with that fraction's probability, so a single discretionary unit still has a 75% chance at 25% stress. At 100% stress or above, discretionary purchases stop. Essentials still obey the budget, unit cap and stock reserve. The shopper does not draw population savings or apply another population or price multiplier.

`shopper set preview` reports the maximum possible visit using current stock and quotes. It does not buy, advance the schedule or draw the discretionary random roll. Actual visits can differ as prices and stock change. A scheduled visit with no eligible stock makes no purchase and retries at the next interval. Inspect `shopper log <shopper>` and the shop's transactions after a visit. For a visit with no purchases, the log and preview explain any stock reserve, price, availability or stress limit that blocked the order. Only a real visit can report a checkout refusal. Use `shopper set pause` to suspend purchases and `shopper set resume` to resume recurring visits. For one trial, set the next date with `shopper set next <local-date> <local-time>`, then use `shopper set once`. The shopper pauses before purchasing on that visit, even if no stock is available. Resume or arm another trial explicitly. A restart during a visit can skip its remaining purchases, and the persisted appointment prevents replaying the visit.

## Fund purchases from NPC wages

Use a `wage` shopper when a named NPC should spend part of a real monthly clan salary. Every buyer in a group selects from the same roster. Each household has a separate balance. A new group or cloned shopper cannot spend money until authorised.

Enable estates in the economic zone. Choose a monthly clan payroll using its calendar and currency, a working administration room with a paymaster item, and a permanent NPC with the paid rank or office. A personal paymaster, custom payday prog, capped backpay, other unaccounted duties or an outstanding native balance needs review first. Record all the member's paid sources on that roll. The appointment number identifies the job and the NPC number identifies the recipient. Replacing the holder requires a new approval.

Administrators can inspect `wagegroup`. Senior administrators manage money. In this example replace the placeholders, including the ID returned by the first command. Use the local currency syntax for amounts, with quotes around multi-word sums. All periods and delays use game time.

```text
wagegroup new <zone> "Harbour wages"
wagegroup <id> period 1 7 5
wagegroup <id> desk <clan> <room> <protected-amount> 0
wagegroup <id> cashbox <clan> <chest-item-id>
wagegroup <id> exclude <clan> <controlled-shop> on
wagegroup <id> enrol <npc> clan <clan> office <appointment>
wagegroup <id> policy local 10 save 10 target 50
shopper edit new wage <zone> "Household grain"
shopper set group <id>
shopper set pair <population-shopper>
shopper set staple
shopper set preview
shopper close
wagegroup <id> preview 30
wagegroup <id> approve confirm Reviewed the roster and treasury
```

- The period begins on the first day at 07:00. Collection is due five game minutes after each native payday. The account period becomes fixed on approval. For rank pay replace `office <appointment>` with `rank`. Use `cashbox` only when a particular treasury container must be present. Exclude any additional controlled outlets explicitly.
- The zero income ceiling leaves the desk on finite reserves. To allow new money, enter a positive cap and an income name after the protected amount, then use `wagegroup <id> income on` before approval. Each desk has its own limit. Genuine net treasury increases reduce the available allowance. Check receipts and withdrawals separately if both occur between observations.
- The sample policy allows up to 10% of net receipts for local buying and 10% for savings, with a savings target of half a normal month's gross pay. The rest covers unrepresented household costs. Excess arrears are held separately. Inspect any real lease before setting this up.
- Pair only a running, recurring daily population schedule with one line and a one-unit cap. The first paid household activates the split. Both schedules then repeat at twice the former interval. The next appointment stays ordinary. For a standalone buyer, replace the pair instruction with `shopper set line <population> <shop> <merchandise> essential <reserve> <price-cap>` and configure its own interval and next visit. Use `discretionary` for a stress-sensitive line and omit the staple toggle. Use `shopper set gap 30` for a personal 30-day minimum between purchases of one line.
- Compare `wagegroup <id> preview 30`, `wagegroup <id> statement <npc>`, `wagegroup <id> audit`, `shopper log <shopper>` and shop transactions. Preview gives an upper bound at the proposed cadence. Stock floors, price caps, eligibility and actual funds can all prevent a sale. `wagebill <clan>` gives authorised treasury members the employer's position without disclosing private purchases.

### Give a wage visit alternatives

A household may buy one ordinary item or one priced weight per appointment. A choice list can include the original line and up to three alternatives. A higher price limit on a wage choice leaves the paired population buyer's budget alone. Keep the original merchandise, unit and reserve somewhere in the list. An empty list uses the original price and personal gap.

With a choice list, a shop takes exact payment in its registered till or trading stall when possible. A deposit can enter a locked register. The shop uses its own coins or receives a new pile, subject to size and weight limits. A shop with no usable register, or a price it cannot make in coins, receives the same amount in its abstract cash balance. The original single-line shopper without a list keeps paying that balance. Only physical receipts can enter a till sweep. Check the change reserve, sweep rule, worker authority and available working funds before raising an order limit.

For example, keep the original flour reserve of two priced units. Let a household buy grain every five days or bread every two, with at least seven days between bread purchases by the group. The example uses placeholders for local IDs and currency amounts.

```text
shopper edit <wage-shopper>
shopper set choice set 1 2 5 0 <flour-limit>
shopper set choice add <bakery> <bread> 3 2 7 <bread-limit>
shopper set preview
shopper close
wagegroup <id> preview 120
```

The numbers after the position or merchandise ID give the **reserve**, **personal gap** and **group gap**, in that order. Gaps use whole game dates. Use zero to turn off a gap. The final amount includes sales tax. For a commodity each unit is the shop's pricing weight. Three units of a product priced per 250 g protect 750 g. Changing that weight requires review. A shop must belong to the same economic zone and pricing market and use the local currency. Each listed good needs a safe ordinary unit for approval. Keep each choice on a single wage schedule in the group.

The first choice tried is the one the group bought least recently. Untried goods come first, with ties in list order. Use `shopper set choice move 2 1` to change that order or `shopper set choice remove 2` to remove an alternative. A held line, a recent purchase, a high price, unavailable stock or a lack of eligible buyers lets the shopper try the next choice. A discretionary visit gets one stress check for the whole list. A successful sale ends the visit. The preview uses the highest single limit for each visit.

A household can buy at most once per game day. Among eligible buyers the shopper prefers the person who has waited longest for that good and rotates ties. A due staple can keep a buyer available later in the day. Alternatives use the ordinary local purse. When pay is overdue, only the original essential purchase within its original price, personal gap and relief allowance may draw on savings.

For a new group, include the choices in the ordinary approval. For a running group, editing creates a draft. Check the current and draft lists, the stock and the total exposure before a senior administrator approves the change.

```text
wagegroup <id> choices approve confirm Reviewed prices and stock
wagegroup <id> visits 1
wagegroup <id> purchases 30
```

The revision takes effect on the first collection check at or after the next employer payday. An interrupted visit keeps its rules until it closes or its day ends. If a reviewed line or its partner fails validation, the whole revision is rejected and the earlier choices stay in force. Inspect `wagegroup <id> audit`. Use `wagegroup <id> choices cancel confirm <reason>` to unlock a pending draft. In the shopper editor, `choice discard` drops unapproved changes and `choice reset` proposes returning to the original single line. Neither operation reverses a sale.

Use `visits` to inspect offers in order, including refusals, quoted prices and the shop receipt for a sale. Use `purchases` for the last 1 to 366 game days including today. Compare purchases with gross household pay actually collected in that window. A household may also have a balance from an earlier period. Sales include tax. The total excludes population purchases, supplier orders and background funding.

If stock repeatedly reaches the reserve, use `wagegroup <id> hold <merchandise-id> confirm <reason>`. Check the supplier's offer, order budget, assigned worker, materials, craft results and display before using `release` in place of `hold`. This leaves ordinary customers, pay and the other choices available.

### Pausing and reconciling pay

Append `confirm <reason>` to each action below. Check the preview afterwards.

| Action after `wagegroup <id>` | Effect |
| --- | --- |
| `pause purchases` or `pause all` | Close unused visits. The first keeps paying wages. The second also stops automatic collection and cancels a pending shopping review. Stopping before the first funded collection returns the mandate to editing and clears unapproved lists. Native pay can still accrue. |
| `resume` | Recheck and resume an approved, paused plan. |
| `close <clan>` or `open <clan>` | Suspend or resume one desk. |
| `separate <clan> <npc> <excess>` | Identify an exact extra amount such as a verified bonus on a held payroll. It remains owed outside the household. This step changes no balances. |
| `reconcile <clan>` | Accept inspected funds when native amounts agree and forgo background income for the rest of this period. |
| `restore` | Stop the plan and restore the ordinary buyers' cadence. Keep all money, stock movements, claims and receipts. Edit, preview and approve again before restarting. |
| `retire <npc> <clan> <appointment-or-0>` | After restoring, end the named instruction. Existing pay remains owed to the original person. |

For a death or revival, use the [probate procedure](../Economy/Estate_Probate_and_Item_Ownership.md#household-wages). Never copy a balance to a replacement.

## Run an extra visit

An administrator can test a simple or population shopper immediately. With a wage shopper this command only retries an interrupted visit on the original game day. It cannot add a budget, reroll stress or reopen a completed or skipped visit. An affordable staple keeps priority over ordinary household purchases while its interrupted visit can still be retried that day. This sets aside an eligible buyer, leaving the goods available to players. Virtual shoppers exclude goods in protected custody from both purchases and stock reserves. Use its ID or exact name. Check the appointment and stock first.

```text
shopper show "Harbour Household Buyer"
shopper run "Harbour Household Buyer"
shopper log "Harbour Household Buyer"
shopper show "Harbour Household Buyer"
```

This makes real purchases. It changes stock, takings, tax and normal restocking where a purchase succeeds. Each simple or population invocation gives the shopper its normal per-visit budget. A population shopper still checks protected stock, unit limits and stress. A simple shopper still uses its selection progs. The report shows the outcome and next scheduled visit. The log records the requesting staff character.

The command leaves the clock, interval and next appointment alone. A one-shot appointment stays armed, and a paused shopper refuses the extra visit. Use `shopper set preview` on a population shopper for a read-only estimate. To inspect the resulting workshop orders, use `shop goals evaluate` and `shop tasks` at the shop with the appropriate authority. A manager evaluation still respects its cadence and outstanding work.
