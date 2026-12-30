---
slug: commercial-commissions-and-standing-agreements
category: Economy
summary: Set up funded purchasing, independent supply, delivery, consignment, brokerage, recurring contracts and scheduled institutional demand.
---

# Commercial commissions and standing agreements

A shop needs cloth. A supplier can buy it on their own account and keep the margin. A purchasing agent can use the shop's money and earn a fee. A porter can carry cloth that someone else already owns. All three trades use the same goods, ownership and shop systems. None requires a class, salaried job or special organisation membership unless the terms say so.

## Enable contracting

Apply the commercial advances and commercial contracts migrations. Install or refresh the core static settings. Set `CommercialContractsEnabled` to `true` and restart. Set up at least one economic zone with a currency, financial calendar and clock. Choose a permanent reference shop with a merchandise line in that currency. Even a private delivery uses a reference line so the game can check the item, skin, material, tag and required characteristics.

`CommercialTemplates` contains JSON starter terms. Look at `commission templates` and `agreement templates` in game. A template gives a draft its work type, funding, price basis, delivery window, duration, interval and allocation method. Each principal must still choose actual goods, sites, prices and limits. No shop starts issuing work just because the feature is enabled. End outstanding work and settle accounts before disabling it.

The examples below use illustrative record numbers, quantities and currency abbreviations. Use the IDs returned in your own game. Quote prices, names and measures that contain spaces. Times are game minutes or game days on the buyer's calendar. A rate of `12` or `12%` means twelve percent.

## Start with a shop order

1. Configure an approved direct workshop or purchased stock requirement using [public first refusal](../Economy/Employment_Workshop_Logistics.md#public-first-refusal). Fund the shop's working ledger. Give the supplier stock and ensure an employee can finish the same trip.
2. In the same zone run `orders` and `orders show a1234567`. The short reference is the business task. A local purchase may offer both choices below.
3. Use `orders claim a1234567` for independent supply. Hold your own intact matching goods, then use `orders deliver a1234567 linen` at the buyer's counter. You keep the difference between the locked price and your sourcing cost.
4. Alternatively use `commission accept a1234567`. Take the returned commission number to the named shop. Use `commission buy 21` to buy the exact lot there. Return to the agreed counter and use `commission deliver 21 linen`. The usual account-funded route requires no personal capital. Check signed terms for reimbursement, fees or a warrant requirement.
5. Use `commission show 21` for the locked amount and deadline. `commission history 21` shows the journal to the parties. A leading `#` distinguishes a numeric contract number from an eight-character order reference.

A claimant may hand over multiple distinct items together by listing held keywords or item numbers. Use `commission deliver 21 345 346` for two separately held items. Purchased goods remain the principal's property. Leave time to collect change, free a hand, or make several trips with a multi-item purchase. A purchase does not confer any other spending rights.

`orders release a1234567` and `commission surrender 21` release unspent work. An unclaimed or expired public window lets staff take over the same task. An order involving money already spent or goods in custody stays blocked until delivery, return or reconciliation.

## Freshness at handover

On a draft, use `commission set 21 freshness fresh 24` for whole goods that must still have at least 24 effective hours before they go stale. Use `agreement set 7 freshness usable 0 12` to allow stale goods with at least 12 effective hours before spoilage. Omitted minima are zero. `freshness off` removes that draft's requirement. A positive minimum needs a known shelf life or a product with no such deadline. Items with no freshness assessment cannot satisfy a freshness requirement.

The shop's incoming standard and the contract must both be met. Review `orders show` and `commission show` before accepting. Each new call takes its agreed limits with it. A later edit to the source policy leaves existing work intact. Refrigeration slows ageing but does not increase the effective hours available on handover.

An independent supplier keeps a rejected lot. For a funded purchase, check the goods at source and leave enough time to travel. If paid goods fall short, take the actual items to the buyer and use `commission return 21 345 346`. The receiving shop keeps them off display. The principal reviews the account and can use `commission settle 21 insufficient shelf life on return` to record a loss. A rejected lot earns no delivery fee. The original task holds the purchasing authority until reconciliation.

## Draft and issue work

Use `commission new <template> private`, `commission new <template> shop` at a shop you manage, or `commission new <template> clan <clan> [appointment]` as staff. The appointment permits current holders to administer that organisation's work. Private principals deposit coins. Shop and clan principals spend available working funds. Use `commission set <id> pickup here` and `commission set <id> destination here` at the agreed places. Staff may also specify room IDs.

For an account-funded purchase of one kilogram with a savings incentive, a shop manager could enter the following at the receiving counter.

```text
commission new purchase shop
commission set 22 goods 7 31 1kg
commission set 22 price costplus 200b
commission set 22 fee 10b 30b 0 0% 25% 200b
commission set 22 total 210b
commission set 22 minutes 240
commission show 22
commission publish 22
```

This authorises line 31 from shop 7. If checkout costs 180 coins, the agent earns 10 plus a quarter of 20. The principal bears 195 and recovers the unused 15. The fee order is fixed amount, maximum, per unit or kilogram, percentage of net, share of savings or sale surplus, then benchmark. The game rounds cumulative fees down in base currency units and enforces both caps. Set the total **after** price and fee. Setting either recomputes the default total. A shop uses its actual tax-inclusive checkout price and any applicable negotiated price.

Use `commission offer 22 lucia` for an invitation in person. Otherwise use `commission publish 22`. The other party checks `commission open` or their own `commission` list, reads `commission show 22`, then uses `commission accept 22` or `commission decline 22` for an invitation. Only a draft with no lodged goods can be edited. Review before making goods or money available.

| Template | How to fulfil it |
| --- | --- |
| `purchase` | Buy the specified lot with `commission buy` and return it to the destination. The principal can require an existing physical document with `set <id> warrant <held item>`. Give that particular item to the agent. |
| `reimbursement` | Bring personal funds. Use `commission buy` or make a matching ordinary cash purchase after acceptance. For a witnessed cash sale, submit `commission receipt <id> <sale>` with the exact unmerged goods in your possession. |
| `supply` | Deliver your own goods at the agreed fixed, posted or market price. The reference shop identifies the specification. You can source the goods elsewhere. |
| `delivery` | Set a fee, pickup and destination. Optionally set `recipient <person>` to require a named recipient to be present. Lodge goods before publication. The carrier collects and delivers them. |
| `sale` | Set the price as the minimum proceeds, set the fee and lodge the goods. The agent can sell at an eligible buying shop or arrange a private sale. |
| `brokerage` | Set a maximum purchase price and a fee. The broker finds a supplier. Payment is due only when that supplier delivers. |

### Employee advances

At a permanent shop, the proprietor or a staff member can use `advance setup "<limit>" <skill> manual` to require separate approval for each draw. A manager uses `advance issue <employee> "<amount>" <days> <purpose>` and the employee uses `advance collect <id>`. Set the policy to `standing` only when every active employee may draw up to that limit. Use `advance off` to stop new advances. Open statements remain on file.

For an **employee advance linked to a commission**, start a shop purchase draft, set `funding advance`, and use a purchase ceiling within the shop's standing advance policy. An eligible employee uses `commission advance <id>` at the shop. If collection fails, inspect the linked advance before retrying. Shop authority pays only the fee reserve at issue. The employee spends the actual advanced coins. Account for the sale using `advance receipt <advance> <sale>`, return surplus through `advance return`, then `advance submit`. Reconcile both accounts. Ordinary settlement requires an accepted statement and the same verified counterfoil. A different advance or commission cannot reuse the sale. A warrant requires the dedicated purchase command.

### Entrusted goods and private sales

Lodge the items with `commission lodge 23 cloth` at pickup while the sale or delivery is a draft. This places physical goods at the collection point. Choose a secure location. The custody record prevents ordinary splitting, merging, pawning or resale. Goods are still physical objects and may be lost. After acceptance use `commission collect 23` once per item. A carrier must hand over the actual articles. Set `partial yes` for divisible consignments before lodging, and supply separate articles for each part.

For a private sale use `commission bid 23 lucia 30b cloth`. The customer uses `commission agree 23` while both parties and the goods are present. Alternatively use `commission sell 23 cloth` at an independent shop buying that article. With commercial appraisal enabled, use `commission sell 23 cloth disclosed` to declare an imitation. The shop assesses its actual grade. Its ordinary buying rules and available working funds apply. The minimum price applies proportionally to each sale. A private principal can collect proceeds at pickup or destination using `commission withdraw 23`. A business receives a ledger credit. With `review yes` the shares stay in escrow until approval.

A broker uses `commission propose 24 marco 75b` and Marco accepts with `commission agree 24`. Marco supplies his own goods with `commission deliver 24 flour`. The broker never has to carry them. Use `commission withdraw 24` to collect money owed to an absent party.

## Make an arrangement repeat

Use `agreement new` with `preferred` or `agency` for a shop's recurring requirements. Use `scheduled` for an independent delivery on a calendar, `carriage` for already owned cargo, or `consignment` for repeated sales. The same draft commands apply with `agreement` in place of `commission`. A published policy can accept named agreements. A directly offered agreement binds only the invited party on signature.

```text
agreement new preferred shop
agreement set 25 goods 7 31 1kg
agreement set 25 price posted 105b 18%
agreement set 25 schedule 30 0 30 10kg 1050b
agreement set 25 allocation preferred online 120 60 100 yes
agreement set 25 limits 1 3
agreement set 25 policy yes yes 2 22% Haggle
agreement publish 25
```

This shop accepts up to two regular suppliers with at least one completed job and a limit of three concurrent obligations. Each signed term lasts 30 days. A zero interval waits for matching shop demand. The authority covers at most ten kilograms and 1,050 coins per 30 days. The order's exact lot, supplier, merchandise, receiving counter, currency, calendar and spending approval must also agree. A standing arrangement cannot raise a task's authority.

- `open` leaves work public. `preferred` reserves a window for signed suppliers. `allocated` selects a stable percentage of requirements. `exclusive` reserves ordinary work for the signed contractor through the term.
- `online` skips absent contractors. `always` preserves the window offline. The example reserves 120 game minutes, then permits public claims for 60. The final `yes` permits an empty shop or workshop to bypass priority. Accepted work stays binding after logout.
- The policy arguments mean automatic handling, renewable, supplier places, highest negotiable premium and optional skill. An applicant uses `agreement propose 25 20% 30`. This creates an individual proposal. The principal can `agreement sign` or `agreement counter <proposal> <premium> <days>`. Automatic policies offer terms within their limits using the chosen skill and the applicant's history. Read and sign the returned proposal number.
- For a market reference, use `price market <ceiling> <premium%> [floor]`. A negative premium gives a discount. A posted reference uses the supplier's effective price. The quote rounds up and stays within the floor and ceiling. Fixed prices and authorised cost plus fees are also available. The individual call locks its price on acceptance, including automatic assignment.
- Use `agreement renew <id>` during the final quarter. Manual agreements require a renewal offer from the principal. Renewal does not refresh the current period's spending authority.

### Institutional consumption

Staff can represent a recurring share of demand with a specific budget. At the receiving room, for example, create a seven-day supply call for a clan and designate the appointment that will monitor it.

```text
agreement new scheduled clan "Town Hospital" "Keeper of Stores"
agreement set 26 goods 7 31 2kg
agreement set 26 price market 200b 15% 90b
agreement set 26 schedule 56 7 28 8kg 800b
agreement set 26 minutes 2880
agreement set 26 policy yes yes 1 18% Haggle
agreement set 26 disposition consume yes
agreement show 26
agreement publish 26
```

The first call is due at publication. Each subsequent call uses the original cadence. A missed interval produces at most one new call per evaluation. Outstanding work, budget and quantity caps still apply. A signed contractor is responsible for scheduled work even while offline. A continuing automatic public policy resumes at its original price after the contractor's term, preserving the call calendar and expenditure. Ending a parent leaves existing calls to be reconciled.

`disposition` selects `physical` for real storage, `consume` for logged removal, `reserve` for an abstract stockpile or `divide` for physical and consumed lots. Supply the physical amount as a final argument for `divide` and deliver that separate exact share first in the same handover. The yes/no argument grants virtual funding or requires actual organisational funds. Only staff can create or edit virtual budgets. Only the scheduler can use them. An institution still receives actual goods and a real player receives payment. Virtual budgets never replenish a treasury or bypass quantity limits.

Use `agreement call` for authorised manual requisitions on eligible non-virtual arrangements. Use `agreement fund` for the next private calls. A scheduled carriage or consignment creates a draft for lodging the actual goods. Issue the draft before its deadline or the unused reserve is released.

## Review and recover

Use `agreement standing <id>` or `commission standing <id>` for your record with the named principal. A manager may add `agent` or a person present. Holds, performance, advances and turnover are local to the parties. `limits` sets prior completions and concurrent exposure. Staff may set a boolean character eligibility prog and a completion prog taking a character and a numeric commission ID. Completion runs after commit.

Use `commission reject <id> <reason>` to record a requested correction. Use `commission dispute <id> <reason>` for a contested account. Return actual goods or deliver late cargo for review. Use `commission approve <id>` to settle a completed handover once the advance is accepted. After full court restitution the principal can approve a completed purchase if the original counterfoil matches the commission and the court allowed enough expenditure. If either check fails, the principal can record a dispute and settle the loss with a reason even after delivery. This releases the unused reserve without awarding a purchase fee. To record a loss, the principal must first put the account in recovery or dispute and then use `commission settle <id> <reason>`. Check receipts, physical custody and statements before writing off a loss. The system imposes no automatic personal debt.

An optional shop appraisal integration can call `recordcommercialdiscovery(text, character, shop, item, number, number, boolean)` on confirmed discovery of a completed, undisclosed overstatement. Pass the stable sale reference, seller, buyer, goods, represented quality, actual quality and whether the seller knew. Retry with the same reference until acknowledged. A disclosed imitation must never invoke the hook. An unwitting sale affects negotiating history. A knowing sale also blocks new work at that shop until an independent manager uses `commission resolve <incident> <reason>`. The original evidence remains available through history.
