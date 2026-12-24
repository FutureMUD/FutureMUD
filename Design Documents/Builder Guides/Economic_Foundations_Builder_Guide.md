---
slug: economic-foundations
category: Economy
summary: Mint a currency, establish a trading jurisdiction, trace a sale through taxation and remittance, and open a bank that can settle a foreign invoice.
---

# Economic foundations

Alderbridge Free Port needs a way to quote a lantern price, pay a dockworker and collect a harbour duty. It can do all three with a mint, an economic zone and a town treasury. Opening a bank later gives residents named accounts, transfers and payment items. Start by deciding which of those experiences you want people to have at the counter.

## How the pieces fit together

| Record | What the builder decides | What someone in the world experiences |
| --- | --- | --- |
| Currency and divisions | The base unit of account, how much each larger unit is worth, how people type an amount and how the game prints it. | A merchant can quote three crowns and six pennies and enter the same price as `42p`. |
| Coins | The physical denominations, descriptions, weights and eligibility for making change. Notes can use the same system. | Someone can carry seven sixpences. A collector can carry a commemorative issue that the mint never hands out as change. |
| Economic zone | The currency and tax rules for its businesses, its financial calendar, custody of its revenue, and its civic offices. The geographic zone supplies a reference clock, calendar and local time. | A cart trading in another street can still belong to the same fiscal jurisdiction. Two ports can use the same coins and impose different duties. |
| Market | Categories of goods and conditions that influence prices. A shop can use fixed prices or participate in a market. | A shortage can raise the lantern's selling price. The economic zone then applies its sales rules to the sale. [Markets, impacts and shoppers](Markets_and_Shoppers_Builder_Guide.md) |
| Bank, account type and account | A bank has a code, branches, managers and reserves. Its account types define eligibility and terms. An individual account has an owner, number, balance and transactions. | The harbour clerk can hold personal savings and also act for the council. Each payment still has a specific owner and account. |

**Decide who holds the money.** A purse contains coin items. A shop can use virtual cash, keep coins in a physical till, or use a bank account. Choose a till when you want someone to be able to take the day's receipts from it. A zone can hold revenue as virtual cash and issue coins when an authorised officer withdraws it. A clan treasury, the zone it controls and a clan bank account are three separately recorded balances. Moving money from one to another is an action someone must take. [Shop cash and tills](Shop_and_Banking_Builder_Guide.md) · [Clan government and treasury](Clan_Builder_Guide.md)

**Decide when money enters circulation.** A starting purse or an authorised `loadcurrency` issues coins. Paying a worker out of an existing town treasury moves money already in the world. Depositing coins exchanges cash in hand for an account balance. A tax assessment records what the merchant owes. The town can spend the proceeds after the merchant remits them. Use these distinctions when setting starting wealth, wages and ordinary prices. For example, if a dockworker earns four crowns a shift, a lantern costing three and a half crowns is a substantial purchase. That relationship will matter at play regardless of the denomination names.

**Separate authority from location.** A senior administrator designs the currency. An administrator configures the jurisdiction and its institutions. A clan officer needs the privilege to manage controlled economic zones. A shop manager acts for the business, a bank manager acts for the bank, and an account user acts for the account owner. Standing in a branch makes its services available. It grants no right to spend somebody else's funds.

## The editors at a glance

| Builder's question | Commands to start with |
| --- | --- |
| What counts as one unit? | `currency list`, `currency new <name> <lowest-division> <lowest-coin>`, `currency edit <currency>`, `currency show`, `currency set adddivision <name> <base-value>`, `currency set division <division> base <value>`. Choose positive values and a smallest spendable unit early. Changing a division changes the meaning of future input and display. |
| How will people enter and read prices? | `currency set division <division> addabbr <regex>` adds an input spelling. `abbr`, `remabbr` and `ignorecase` edit those rules. `currency set addpattern <type>` and `currency set pattern <id> …` control output. Pattern order and an optional Boolean number prog choose an applicable format. Element order, pluralisation, rounding, zero handling, negative prefix and special values control the wording. |
| What goes in a purse? | `coin list`, `coin edit new <currency> <name> <value>`, `coin show`, and `coin set value\|general\|plural\|sdesc\|desc\|weight\|change`. The general form groups coins or notes in pile descriptions. The plural word controls which part of the short description changes. `coin list <currency> change` shows change-making denominations. |
| Who governs trading here? | `ez list`, `ez edit new <geographic-zone> <name>`, `ez edit <which>`, `ez show` and `ez set …`. The zone editor controls currency, time reference, financial periods, taxes, clan custody and civic offices. `clan economiczone` gives privileged officers the fiscal operations available to them. |
| What services will the bank offer? | `bank edit new <name> <code> <economic-zone>`, `bank set branch`, `bank set manager <character>`, `bank set type add <name>`, `bank set type view <name>` and `bank set type <name> …`. The customer sees the product through `bank types` and `bank preview <type>`. |
| Can I account for a payment? | Use the shop's `shop ledger`, the zone's `ez set shop <shop>`, `taxinfo` and `revenue ledger`, or the customer's `bank transactions <account>` according to where the money went. `bank manager balance` shows the bank's position. The administrator's `economy` reports cover the larger world. |

## Mint the Alderbridge crown

Use **one penny as the base unit** and **twelve pennies to the crown**. Mint pennies, sixpences and crowns. The sixpence only needs to be a coin. A customer can hand one over whenever six pennies are due. Adding a sixpence *division* would also let people specify amounts in units of six, which this port does not need.

A senior administrator can create the mint in game.

```text
currency new Alderbridge penny penny
currency set adddivision crown 12
currency show
coin edit new Alderbridge sixpence 6
coin set sdesc a pierced sixpence
coin set plural sixpence
coin set weight 3g
coin show
coin edit new Alderbridge crown 12
coin set sdesc a silver harbour crown
coin set plural crown
coin set weight 6g
coin show
```

`currency edit new` also creates a currency. Creation supplies the first division, its penny coin, input abbreviations and a starting display in each style. The penny already gives change. On each larger coin, read **Use For Change** and use `coin set change` once if it is off. Keep a one-penny change coin so every whole-penny price is payable. For a commemorative piece, make a twelve-penny **Founders Medal** and leave change off. Staff can issue that particular piece with `loadcurrency coins 1 "Founders Medal"` after selecting Alderbridge. Give each coin a full description with `coin set desc` if players should recognise wear, mint or year.

**Make input and output agree.** The default division spellings include their first letters, so `3c 6p` represents 42 base units. To also accept `3cr`, select Alderbridge and use `currency set division crown addabbr ^(-?\d+)\s*cr$`. The first capture is the number. Choose abbreviations that belong to just one division. The regex accepts the customer's input. A display pattern decides what appears on the receipt.

Use the **Long** pattern ID from `currency show` in the commands below. Use the element ID printed by `addelement`. Angle brackets throughout the guide stand for names or IDs in your world.

```text
currency edit Alderbridge
currency set pattern <long-pattern> addelement crown crown {0} crown
currency set pattern <long-pattern> element <crown-element> rounding truncate
currency set pattern <long-pattern> element <crown-element> order 1
currency set pattern <long-pattern> natural
set currency Alderbridge
currencytest convert 3c 6p
```

On the new Long pattern this produces **3 crowns and 6 pennies**. Crowns come first and truncate so that three whole crowns leave a six-penny remainder. Natural aggregation supplies the word “and”. Leave Short in pennies if clerks prefer `42p`. Compare the ShortDecimal, Casual and Wordy styles with `currencytest 42` before tailoring another style. Try 1, 12, 42, zero and a negative balance to hear the singular, exact crown, compound amount, zero and debt forms. `currencytest` is a high-admin diagnostic. At the counter a player can simply `count` the coins. To issue a specific opening purse, staff can use `loadcurrency coins 4 crown`. Loading an amount instead lets the engine choose denominations.

## Open the port for trade

Prepare the port's geographic zone with its calendar, clock and local time zone. A new economic zone takes its time references from that location, begins with a yearly financial period, and initially uses the world's default currency (or the first available currency). Select the new economy explicitly for businesses trading under harbour law. [Clocks, local time and calendars](Time_Skies_and_Weather_Builder_Guide.md)

```text
ez edit new <port-geographic-zone-id> Alderbridge Free Port
ez show
ez set currency Alderbridge 1
ez set time 00:00:00
ez set interval every month on day 1
ez set previous 24
ez set clan <town-clan-id>
ez show
```

The currency multiplier converts outstanding zone balances. Here the new jurisdiction starts empty, so a factor of one is suitable. Before changing the currency in an established port, decide how to convert existing balances and settle outstanding lending business. Set the time before changing the interval because changing the interval closes the current books. Changing the financial calendar requires confirmation and replaces the zone's financial-period history. This also applies when moving its time reference to a geographic zone with a different calendar. Choose the port's calendar before its first trading day.

Place civic services where people will actually use them. In the conveyancer's office use `ez set realty`, in the labour exchange `ez set jobs`, and at the probate counter `ez set probate`. These toggle the current room. Inspect the zone before repeating them. For an estate service, `estates`, `estatediscovery`, `estateclaimperiod`, `estateauctionhouse`, `morgueoffice` and `morguestorage` belong to the same editor. A busy port can have all these services. A quay with a single trader may only need the trader's shop. [Property, conveyancing and estates](Property_and_Conveyancing_Builder_Guide.md) · [Jobs and performance projects](Projects_System_Builder_Workflows.md)

## Take a lantern sale from counter to council

The council sets a 5% Harbour Duty and exempts staple food. Use a tag already applied directly to the staple merchandise's item prototype. In the zone editor, give the tax its **name first, type second**.

```text
ez set salestax add "Harbour Duty" vat
ez set salestax "Harbour Duty" rate 5%
ez set salestax "Harbour Duty" tag <staple-food-tag-id>
ez show
```

The tag command toggles an exemption. A customer pays duty on the lantern and can buy tagged bread duty-free. An applicability prog can narrow a rule further. From a controlling clan, an officer with `CanManageEconomicZones` uses the same tax settings after `clan economiczone <zone-id>`. Give that authority to the office meant to decide rates. The shop manager needs no power to set them.

For small sales you can set three optional limits on a VAT or flat rule. For example, the council could exempt sales under 10p and collect at least 1p on each taxable line, in steps of 1p.

```text
ez set salestax "Harbour Duty" threshold 10p
ez set salestax "Harbour Duty" minimum 1p
ez set salestax "Harbour Duty" increment 1p
```

The threshold compares the pretax price of the requested quantity after discounts and coin rounding. Exactly 10p qualifies. The increment rounds to the nearest multiple, with ties rounded up. The minimum only applies to positive tax. Use `off` in place of an amount to clear a setting. Check the result with `ez set salestax "Harbour Duty" show`. Without these limits, the shop still rounds taxable sales and tax to payable coins. Use `preview` for the exact amount when buying part of a pricing unit.

Stand in the chandlery and use `shop create "Harbour Chandlery" <economic-zone-id>`. Give it a stockroom and an approved lantern, then `shop merch new lantern <lantern-prototype> 40p`, `shop merch close` and `shop stock lantern`. Use `shop open <shop>` and give the shop enough change to break a crown. For this sale use a fixed price, a single applicable tax, and a customer paying cash. If the council wants merchants to remit by hand, inspect the shop's autopay setting and toggle `shop set autopay` if enabled. A shop with autopay enabled can remit before the clerk visits. [Permanent shops, stock, payments and tills](Shop_and_Banking_Builder_Guide.md)

| Moment | What the people involved should see |
| --- | --- |
| Customer uses `list` and `buy lantern` | Price before duty **40p**, Harbour Duty **2p**, customer total **42p**. Four crowns tendered are **48p**, so the customer receives **6p** change. A sixpence gives the mint a single coin of the right value. |
| Manager reads `shop ledger` | The sale records **40p** in revenue and **2p** in tax. `ez set shop <shop-id>` shows the shop's tax position. Until remittance, that 2p is owing. |
| Manager uses `shop paytax all` | The shop pays the outstanding amount from available funds. The shop's debt falls by **2p** and the zone receives **2p**. Read `ez set revenue ledger` for the receipt and `ez set taxinfo` for held and uncollected revenue. |
| Treasurer appropriates the duty | `clan economiczone <zone-id> revenue withdraw 2p` issues coins from held revenue. The officer can deposit them in the clan treasury or its authorised account, for example to fund dock work. Each move has a source and a destination. |

Sell a tagged loaf at **20p** under the same conditions. The customer pays **20p**, and the town receives no Harbour Duty from that sale. If the actual quote differs, check the merchandise tag, other applicable duties, discounts and market effects before changing the currency.

## Close the merchant's first financial period

**Sales tax follows the sale. Profit tax follows the period.** To tax the chandlery's net result at 10%, add the following policy before its first close.

```text
ez set profittax add "Trade Surplus Duty" net
ez set profittax "Trade Surplus Duty" rate 10%
ez set profittax "Trade Surplus Duty" prog AlwaysTrue
```

For a shop profit tax, the applicability prog must return true for the shop to be assessed. The seeded `AlwaysTrue` applies the town's policy to every shop. A more selective Boolean prog can receive the shop, optionally followed by gross revenue and then net profit. For example, the council could exempt the first season's subsistence traders by checking the shop's identity and its receipts.

Suppose the whole month's ledger consists of **100p** of pre-tax sales and a **40p** restocking cost. All sales attract 5% Harbour Duty. The accounts show **100p** in gross sales and **60p** net. The two assessments are **5p** sales tax and **6p** net profit tax. With the 5p already remitted, **6p** is due at close. With no remittance yet, **11p** is due. Depositing a float, withdrawing cash and paying tax do not reduce the recorded net used for this assessment. If lending is enabled, qualifying realised lending profit also contributes to the shop's net figure.

After the period turns, use `shop ledger -1` for the closed trading period, `shop ledger` for current transactions, and `ez set shop <shop-id>` for assessments and credit. The calendar normally closes the period. `ez set endperiod` closes it immediately, including on a partially traded period. Decide on the interval and fixed levies with that consequence in mind.

| Policy choice | Effect |
| --- | --- |
| `salestax … vat` or `flat` | Apply a percentage of the taxable selling price, or a fixed charge. Use the rule's `rate` and review tag exemptions and optional applicability. |
| `profittax … gross`, `net` or `flat` | A 10% gross levy in the example assesses **10p**. A 10% net levy assesses **6p**. A flat levy charges its configured amount to an applicable shop. Multiple rules can apply. Use one when you intend one liability. |
| `ez set permitloss` | Controls whether a negative calculated profit tax can create a shop tax credit. Compare a losing merchant with one whose tax is simply zero. The merchant uses a credit to offset future obligations. |
| `hoteltax … hotelpercent` or `hotelflat` | Put a percentage or a fixed charge on qualifying room rentals. For example, `ez set hoteltax add "Bed Duty" hotelpercent`, then `ez set hoteltax "Bed Duty" rate 5%`. [Hotel rooms, deposits and service](Hospitality_Builder_Guide.md) |
| `profittax … bankinterest` | This specialised rule withholds from realised bank lending interest. Principal repayment and a bank customer's savings balance are different quantities. [Loans, mortgages and pawnbroking](Lending_Builder_Guide.md) |

### Withhold wages and assess hotel profit

Alderbridge can elect to collect part of a salary when it is paid. In the zone editor, run `ez set incometax add "Port payroll" salarywithholding`, then `ez set incometax "Port payroll" rate 20%`. A 10p bank wage costs the employer 10p, credits the worker 8p, and puts 2p in the zone treasury. Compare the worker’s statement or employment payable with `ez set revenue ledger`. The wage activity reports gross compensation. Cash collection rounds withholding down when necessary to give the worker an amount the mint can issue. If no positive withholding leaves payable change, the worker receives the full wage. Bank pay supports fractions of the base unit. This rule covers ordinary jobs and employment-host salaries paid in the zone currency. Clan backpay and independent project claims keep their existing arrangements.

To assess Alderbridge's inns, run `ez set hotelprofittax add "Inn profits" hotelnetprofit` followed by `ez set hotelprofittax "Inn profits" rate 10%`. The rule starts with the first full financial period beginning at or after its effective date. Suppose the Wayfarer earns 100p in room rent and pays a laundry supplier 30p. The manager uses `roomrent expense "Wayfarer Inn" 30p <supplier-bankcode:account> "Guest linen service"`. This command transfers actual funds. At close, the 70p operating profit adds 7p to the hotel’s outstanding taxes. A refundable 20p guest deposit and the room tax collected at checkout contribute nothing to that profit. Completed stays recognise any retained nonrefundable rent. A stay spanning a close contributes only its earned share so far. Use `roomrent taxes "Wayfarer Inn"` to remit the outstanding amount and check the treasury receipt.

## Open Alderbridge Mutual

Choose a short bank code people can recognise on transfer instructions. One institution can serve customers from several branches. Stand in the quay branch to set it up. Stand in the second branch and repeat only `bank set branch` to add that location. The setting toggles the current room.

```text
bank edit new "Alderbridge Mutual" ABM <port-economic-zone-id>
bank set branch
bank set manager <bank-manager>
bank set type add "Harbour Savings"
bank set type "Harbour Savings" canopen character AlwaysTrue
bank set type add "Trade Account"
bank set type "Trade Account" canopen shop AlwaysTrue
bank set type add "Civic Account"
bank set type "Civic Account" canopen clan AlwaysTrue
bank set type view "Harbour Savings"
bank close
```

These eligibility rules admit applicants in their respective owner classes. A restricted civic product can use a Boolean prog accepting a clan and checking its identity. Check the complete product terms before opening accounts. A proprietor or authorised shop manager acts for a shop. A clan member's financial privileges govern what they may do with the clan's account. Deposit-only authority lets a collector pay money in while other officers control spending. [Eligibility progs and typed parameters](FutureProg_Builder_Guide.md) · [Clan finance](Clan_Builder_Guide.md)

**Design the products before pricing the transactions.** Each option below follows `bank set type "<type>"`. Use `canopen character|clan|shop` for eligibility and `canclose` for closure policy. Set `interest` as a daily rate or `interestannual` for an effective annual rate. Review `dailyfee`, `maxoverdraw`, `overdrawnfee` and overdrawn interest together. For deposits, withdrawals and transfers, decide both the flat fee and percentage charge. Interbank transfers have separate `otherbankfee` and `otherbankrate` terms. Start the example with fees and overdraft at zero so the numbers below describe exactly what the customer sees. Give a wage account an annual interest rate only when the town intends to reward holding a balance.

At the branch the dockworker uses `bank types`, `bank preview "Harbour Savings"`, then `bank open "Harbour Savings"`. The chandlery's authorised representative uses `bank openshop "Trade Account" <shop>` and the town officer uses `bank openclan "Civic Account" <clan>`. Each reads the assigned number with `bank accounts`. Opening the account creates a place to hold funds. Deposit cash, route payroll to it, or link the account to an institution to put it to use. [Shop settlement](Shop_and_Banking_Builder_Guide.md) · [Employment and payroll](Employment_Hosts_Builder_Guide.md)

A dockworker arrives with **120p** in earned coin. Use `bank deposit <savings-number> 120p`, then `bank transfer <savings-number> <merchant-number> 30p` to settle a chandlery invoice. If both accounts began empty, the clerk sees **90p** and **30p**. The deposit added **120p** to reserves. The internal transfer changed whose balance the bank owes. A later `bank withdraw <savings-number> 12p` leaves **78p** in savings and reduces reserves by **12p**. Read `bank transactions <account-number>` as an authorised user. At the branch, a bank manager can inspect `bank manager balance`, `bank manager accounts`, `bank manager account <number>` and `bank manager audit`. A manager depositing capital in reserves uses `bank manager deposit <amount>`. A customer bringing savings uses `bank deposit <account> <amount>`.

For card or cheque payments, assign the appropriate approved payment-item prototype with `paymentitem <prototype>` and set the simultaneous issue limit with `numberitems <limit>`. The account holder uses `bank requestitem <account>` at the branch and `bank cancelitems <account>` if an issued item goes missing. [Payment items and retail use](Shop_and_Banking_Builder_Guide.md)

## Pay a supplier in a second port

Across the strait, Saltport uses a currency whose base unit is the **shell**. Give it its own economic zone, a bank with code `SLT` and a supplier account. The Alderbridge merchant now needs an international transfer. Standardise the currency names and bank codes on the invoice so the customer can give the clerk an unambiguous instruction.

1. At the **receiving** bank, the Saltport manager uses `bank manager exchange Alderbridge Saltport 2`, where `Saltport` is the name of the shell currency. One Alderbridge base penny buys two Saltport base shells. The number applies to base units, even if the customer enters the amount in crowns.
2. At Alderbridge Mutual, the merchant with the **30p** balance above uses `bank transfer <merchant-number> SLT:<supplier-number> 2c`. Two crowns are **24p**. With zero fees the source account finishes at **6p**, and the supplier receives **48 shells**. The source bank's penny reserves fall by 24 and the destination bank's shell reserves rise by 48.
3. Check the debit and credit from their respective branches. To offer return payments, set the reverse pair at **Alderbridge Mutual**. A bank can quote its own rate or decline to accept the currency. `currency set conversion` sets the global base-value relationship used for common valuations. The receiving bank's directional exchange table supplies the rate for this transfer.

To charge for foreign payments, edit Alderbridge Mutual and use `bank set type "Trade Account" otherbankfee 1p`. With this fee in place, the same 24p transfer from a starting balance of 30p leaves the merchant with **5p**, and the supplier still receives **48 shells**. A shop's line of credit, a bank overdraft and a term loan are separate arrangements with different owners and repayment rules. [Shop credit](Shop_and_Banking_Builder_Guide.md) · [Loans, collateral and mortgages](Lending_Builder_Guide.md)

## Read the port's economy

A treasurer might ask three different questions after market day. How much money is in Alderbridge tonight? How much business did people do during the day? Can the bank pay everyone who turns up tomorrow? The answers come from different records. Use the same zone, currency and time window throughout each comparison. The following examples use the economic zone named `"Alderbridge Free Port"` and the currency named `Alderbridge`.

### Count what people hold

Start with `economy summary "Alderbridge Free Port"`, then use `economy money "Alderbridge Free Port" Alderbridge details` to see the composition and the largest holdings. The summary expresses totals in the configured display currency. The money table also shows each layer in its native currency. A change to an exchange valuation can move a cross-currency total even when every purse still contains the same coins.

| Layer | How to read it |
| --- | --- |
| Physical cash | Coins in inventories, containers, tills and rooms, including persisted offline holdings. Custody can belong to a character, a shop or a treasury. Loose coins and conflicting claims can appear as unclaimed or ambiguous. A cash pile on the ground can be perfectly intentional. |
| Positive bank deposits | Money customers can spend or withdraw, subject to their account terms. Depositing a purse of 12p normally moves 12p from physical cash into this layer. |
| Virtual balances | Spendable balances held for businesses and institutions, including a shop's virtual cash and the zone's held tax revenue. An assessment still owing appears on the tax books. It becomes part of the treasury balance when paid. |
| Bank reserves | The funds a bank uses to honour withdrawals and settle with other banks. A 12p cash deposit also adds 12p to reserves. Adding reserves to the customer's 12p deposit would count the same purchasing power twice. |
| Debt, receivables and property | An overdraft is a liability. A loan puts a receivable on the lender's side and a debt on the borrower's. Property equity uses the advertised sale reserve when applicable, otherwise the last sale value, divided by ownership share. These figures help explain wealth and solvency. A house cannot supply change at the counter. |

**Broad liquid supply** adds physical cash, positive bank deposits and virtual balances. Use `economy money all Alderbridge details` when a local balance appears to have disappeared. A coin can leave the jurisdiction, or have custody the engine can identify without a single attributable economic zone. The details table lists up to 100 holdings. Its subtotals above the detail rows cover the full selection.

For distribution, use `economy wealth "Alderbridge Free Port" top 10`. The median, top-decile share and Gini describe the directly attributed PC holdings in the report. The median gives a better picture of the typical **holder** than the richest player's balance. Characters with no recorded holdings do not supply a row. Clan, property and shop funds under shared PC control are reported separately. Compare gross PC wealth with wealth after debt in the summary before interpreting an increase in property values as extra spending power.

### Follow one market day's money

At the start of a shift, a dockworker holds 48p, the chandlery has 6p virtual cash for change and the treasury is empty. The shop keeps its starting float as a virtual balance and receives the worker's coins in a till. The shop column combines both holdings. The only levy is the 2p lantern duty.

| Event | Dockworker | Shop | Town | What changed |
| --- | ---: | ---: | ---: | --- |
| Opening | 48p | 6p | 0p | The three holders have 54p between them. |
| Buy the 40p lantern with 2p duty | 6p | 48p | 0p | The buyer spent 42p. The shop ledger shows 40p sale and 2p tax. The shop owes the zone 2p. |
| Shop remits 2p | 6p | 46p | 2p | The liability clears and the treasury receives cash. There is still 54p of liquid money. |
| The worker deposits their remaining 6p | 6p on account | 46p | 2p | The worker's purse falls by 6p, deposits rise by 6p and the bank gains 6p of backing reserves. Total liquid supply is still 54p. |

Run `shop ledger` for the sale and remittance, `ez set shop <shop-id>` for the outstanding assessment, and `ez set revenue ledger` for the tax receipt. At the branch, `bank transactions <account-number>` shows the deposit. If the till balances but the tax figures differ, check the date of remittance and whether the purchase was exempt or refunded. The tax office's held revenue is what the town can withdraw now. Its closed-period assessment measures the taxes that period generated.

For the wider picture use `economy volume mud "Alderbridge Free Port" period Alderbridge`. **Exchange** measures recorded consideration for goods, services and property. The lantern contributes its 40p sale value. **Gross movement** also includes recorded transfers such as a separate remittance, refunds, and recorded sources and sinks. It counts the magnitude of a payment. Adding a refund to a sale gives activity in both directions, not net sales. For this market day the sale contributes 40p to exchange, and the buyer's 42p payment plus the later 2p remittance contribute 44p to gross movement. A cash deposit into one's own account changes the form of a holding and supplies no new sale. The activity breakdown identifies which kinds of event drove the totals. A high movement figure alone tells you neither how much money exists nor how much players earned.

If the town's cash supply rises overnight, start with `economy issuance days 1`. Read **issued**, **retired** and **net** for each currency. Then try `economy issuance days 1 zone "Alderbridge Free Port" details`. A row naming a FutureProg lets you isolate that reward using `prog <id>`. A row naming an account lets you group staff loads across that account's characters with `account <id>`. Use the unfiltered view as well when progs create unplaced piles. The oldest coverage date is printed in the report. New rows appear after save.

If a simulated shopper buys the same lantern, the report shows **42p issued**, the trading report shows **40p exchanged**, and the checkout accounts for **42p of movement**. The unspent part of the shopper's budget never enters the shop. If the same lantern sells to a player using existing coins, the shop still takes 42p and the sale issues nothing. For an individual settlement, start with `economy journal zone "Alderbridge Free Port"` and copy its reference type and numeric ID into `economy settlement <type> <id>`. Both commands show a cursor for older entries.

Use `economy volume real week all Alderbridge` to compare the port with the world over the past seven real days. In-game day and month reports select the zone's current calendar bucket and `period` selects its current open financial period. For a completed shop period, use `shop ledger -1`. Activity history begins when collection starts and only includes instrumented settlements. Cash gifts have a separate, normally disabled setting, `EconomyAnalyticsCashGiftsEnabled`. A working domain ledger can therefore explain a change you cannot reconstruct from the economy volume table alone.

### Judge reserve pressure and household stress

Suppose Alderbridge Mutual has **120p of positive deposits and 90p of reserves**. Coverage is **75%**, a 30p shortfall against simultaneous withdrawal of every positive balance. If a customer withdraws 12p with no fee, the bank has 108p of deposits and 78p of reserves, about 72% coverage. The customer still has the 12p as coins. The lower ratio tells the manager something important even though no purchasing power disappeared.

Start with `economy risks "Alderbridge Free Port"`, then use `bank manager balance` at the affected branch. The warning combines banks in the same zone and currency. One well-funded bank can mask a shortfall at its neighbour. An account statement explains one customer's balance. The manager's balance sheet shows what that institution can deliver. A solvent bank can also refuse a particular cash withdrawal if its change denominations cannot make the exact figure. Try an amount the mint can pay or settle electronically. A same-bank transfer changes who holds a deposit. An interbank transfer moves backing between banks, and a foreign payment also uses the receiving bank's exchange rate. Compare each bank in its own settlement currency.

| Signal | What to compare before changing the world |
| --- | --- |
| Reserves falling or overdrafts growing | Compare `economy trends reserves "Alderbridge Free Port" Alderbridge 10` with deposits in `economy money`. The trend is an **amount**. The summary shows the coverage **ratio**. Check bank fees, interest, transfers and lending activity in the affected institution. |
| Traders say necessities cost more | Inspect the same tagged staple at comparable shops, then `marketpopulation show "Harbour Households"` if that population exists. Needs are priced against effective income and savings. Savings can delay a stress threshold even while food is dear. Compare market influences, shop prices and sales taxes to identify which changed the bill. [Markets, impacts and shoppers](Markets_and_Shoppers_Builder_Guide.md) |
| People have work but cannot afford staples | Use `economy employment "Alderbridge Free Port" details` to compare openings, vacant positions and the available NPC labour pool. Use `economy income real week "Alderbridge Free Port" Alderbridge` for settled job, project and clan pay to ordinary PCs. Posted wages, uncollected clan backpay and the simulated household's income budget answer different questions. [Employment and payroll](Employment_Hosts_Builder_Guide.md) |
| Supply is rising but trade is quiet | Compare `trends supply` with `trends exchange` over matching captures. Inspect the largest balances and compare settled PC income. New starting purses, scripted awards, virtual customers and money accumulating in a treasury are different explanations. Check the issuing system before changing taxes or prices. |
| One institution or family seems unusually rich | Compare direct and shared wealth, then examine the relevant bank, property or shop records. A new property reserve price can increase reported wealth while the owner's bank balance stays flat. [Loans, collateral and repayment](Lending_Builder_Guide.md) |

### Establish a baseline and revisit it

An administrator can run `economy config` to read the collection settings and the start of ledger coverage. A High Admin can select a display currency with `economy config currency Alderbridge`, enable snapshots with `economy config snapshots on`, set a cadence such as `economy config interval 6h`, and capture financial closes with `economy config rollover on`. Periodic captures default to once per real day, with a one-hour minimum. Manual and rollover captures leave the periodic schedule in place.

Before opening a new port, run `economy snapshot "Alderbridge Free Port"`. Take another local snapshot after its first market day. Use `economy trends supply "Alderbridge Free Port" Alderbridge 10` for the history of that currency in that port. Use `economy trends movement all 10` for comparable whole-world captures. Exchange, movement and income snapshot values cover the preceding real day. Currency-filtered supply, wealth and volume series begin with captures that recorded a currency breakdown. Older whole-world totals remain available without a currency filter. Two captures six hours apart overlap. Adding those points would count much of the same day's trading more than once. Reserve and supply points measure what was held at the instant of capture.

Keep the local calendar date, scope, currency and a short note of changes alongside each reading. For example, after introducing a bad-harvest influence, compare staple price, household savings, PC income and shop turnover at the same cadence. If savings fall for two market days before stress rises, the buffer is working. If a trader's till falls while the town's ledger shows a matching receipt, the first explanation is a remittance. Those observations lead to different building decisions.

### Follow a person, clan or prog through the books

An admin investigating a payment can start with either party. `economy search character 42` lists dated receipts for that character across the economic journal, banks, shops and virtual cash. The default is the last 30 UTC calendar days. Each receipt shows its book, local ID, currency and the roles actually recorded. A listed character might have received money, authorised a treasury payment, or owned the account when the bank booked a fee. Read the role before drawing a conclusion.

The search runs in the background. You can keep playing and the result arrives in your current session. Each account gets one search at a time. The world has two slots shared between the game and Discord. If both are busy, try again shortly. For a large investigation, start with a stable ID, one ledger and a short date range. Use the `before` cursor printed with a detail page to continue. A grouped report that reaches its limit tells you to narrow the filters.

From a linked Discord Admin account, choose `/economy search` and enter `clan 7 ledger virtual by counterparty` in the `query` field. The reply is visible only to you. The prefix equivalent is `!economy search clan 7 ledger virtual by counterparty` with the bot's configured prefix. The bot delivers the results by direct message. Anyone who can read the channel can see the prefix command you typed. The game's account permissions and the bot's guild and channel settings apply.

Suppose a dockworker asks where her harbour wages went. Replace the example IDs with the worker and clan in your game.

```text
economy search character 42 with clan 7 from 2026-11-01 to 2026-12-01
economy search character 42 ledger journal activity wage by month
economy search clan 7 ledger virtual by counterparty
economy search character 42 ledger shop min 5 by activity
```

The first search requires both identities on the **same receipt**. The second totals recorded wages in each currency. The third ranks the clan treasury's recorded trading partners by face value within each currency. A posting with no recorded opposite party appears under *Unrecorded*. The fourth groups shop receipts with a pretax face value of at least five base units. Add `currency <currency>` when a threshold should apply to only one denomination. `to` is exclusive, so the first example covers all of November. Repeat a detailed search with its printed `before` cursor to continue through older entries.

A 10p purchase can leave a 10p shop receipt and a corresponding economic journal entry. Those books answer different questions. Grouped results keep each book and currency separate. Amounts are absolute face values, so a deposit and a withdrawal both contribute to bank activity. The bank statement supplies the credits, debits and change in balance. Shop tax has its own column. A journal entry describing a tax payment carries the tax payment itself as its face value.

For staff actions, `account 7` identifies the login account. For a statement, `bankaccount 7` identifies the financial account. New bank receipts retain their owner at booking, even if the account later changes hands. For older receipts, search by bank account ID. Use a stable type and ID for a deleted entity, or search by an exact recorded name for a character, clan, login account or prog. Character lookup uses the stored given name and includes offline characters. A shared name needs an ID.

To investigate a reward prog, compare its individual receipts with the retained issuance totals:

```text
economy search prog 49 ledger journal by activity
economy search prog 49 archives from 2025-01-01 to 2026-01-01
economy search clan 7 archives ledger virtual from 2025-01-01 to 2026-01-01
```

The detail commands search the individual receipts still present, across at most 366 days at a time. The archive command searches whole retained UTC buckets. Daily issuance can identify the recorded prog or admin account. Older monthly journal totals lose that identity. Bank, shop and virtual cash archives identify the statement owner. For a bank archive, supply the bank account ID. An old clan treasury statement can still show money in and out after the names of its customers and authorising officers have expired. A blank result means the selected books have no matching evidence within that range.

### Choose how much history the port keeps

Alderbridge can keep its books without anyone running a cleanup command. With the defaults, staff can trace an individual receipt for 90 real days. For two years they can still see daily totals, including how many crowns a particular reward prog issued. Monthly totals survive for ten years. All three horizons count from the original transaction. If a tax period runs longer than the detail window, the books retain the inputs needed to close it.

Suppose the harbourmaster wants six months to investigate individual payments, three years of daily trends and permanent monthly history. A High Admin can set:

```text
economy config retention 180 3 forever
economy config
```

The status shows recent maintenance for the journal, snapshots and each statement type. It may take several passes for an older world to catch up. Lowering the horizons makes older history eligible on those passes. Raising them protects the detail that still exists. To restore the standard horizons, use `economy config retention 90 2 10`.

To investigate last November, use a UTC date range such as `economy history from 2025-11-01 to 2025-12-01 zone "Alderbridge Free Port"`. The ending date is exclusive. Within daily history you can distinguish individual minting progs. Within monthly history you can still compare total issuance with retirement, but the individual reward and its recipients are no longer recoverable. A historical bank statement can explain a change in balance through opening balance, credits, debits and closing balance. A reserve trend shows the values the engine actually observed. A quiet month with no snapshot supplies no reserve observation.

Use the statement closest to the question. For a dockworker who deposited 10p and withdrew 3p, `bank transactions <account-number>` can still show 10p in credits, 3p in debits and a 7p closing balance after the individual slips expire. Older imported bank slips have no reliable real date or booking currency. They get the full detail window after upgrade and then appear as an undated carry-forward, with unknown currency marked explicitly. Use `shop ledger -1` at the chandlery to inspect the preceding fiscal period’s sales and tax. If the old fiscal boundary falls partway through a retained UTC day or month, the ledger labels its figures as partial. A stored period-close result can still give you the assessed tax. For the port’s virtual treasury, `ez set revenue ledger` shows the recent transfers and retained statements. An archived statement can explain a past change. The current balance remains on the account or treasury itself.

### Follow money across systems

| Movement | Start here |
| --- | --- |
| A virtual shopper buys food, or a prog supplies a starting purse | Read `economy issuance details` for the currency issued. Follow the shopper's purchase in the shop ledger, or filter issuance by the reward prog's ID. A bank withdrawal can explain a new pile of coins without increasing the currency issued. |
| A house sells, changes hands through probate, or receives rent in advance | Open the settlement and distinguish the price paid from the owners' shares. A bond is refundable. Prepaid rent becomes earned as it is applied. A title transferred without consideration has no turnover. A mortgage also has a lending contract. [Property and conveyancing](Property_and_Conveyancing_Builder_Guide.md) |
| Someone posts bail, pays a fine or hires a lawyer | Start with the crime or bond reference, then consult the authority's ledger and any bank statement. A timely return creates a claim. Read the payout separately to learn whether the defendant actually received the money. [Justice and legal services](Justice_System_Builder_Guide.md) |
| Someone collects wages | Compare gross pay with the amount delivered and the zone's withholding receipt. Salary rules apply where the zone has enabled them. Clan paydays and independently funded project claims have their own collection records. |
| An innkeeper reports a busy month | Compare earned room charges and eligible paid expenses with the period's hotel profit assessment. A guest's refundable bond and the tax collected on a room are separate balances. [Hospitality](Hospitality_Builder_Guide.md) |

## Troubleshoot a payment and choose the next system

| Question | Where to look |
| --- | --- |
| Why does a price parse correctly but print oddly? | Use `currencytest convert <amount>` on the selected currency and compare the display styles. Check the applicable pattern, element order and rounding. For a physical shortfall, inspect `coin list <currency> change`. |
| Why can't the mayor spend today's sales tax? | Compare `shop ledger`, `ez set shop <shop-id>`, `ez set taxinfo` and `ez set revenue ledger`. The first shows the sale, the second the liability, and the last the money received. Check clan custody and the officer's privilege before withdrawing. |
| Why was an account or transfer refused? | Check branch, account owner, authority, product eligibility and account status. Include fees in the amount the sender can afford. For a foreign transfer, check the destination bank code and its incoming rate. For a cash withdrawal, inspect reserves as well as the owner's available balance. |
| How much money is circulating, and are people earning it? | An administrator can use `economy summary <zone>`, `economy money <zone> <currency> details`, `economy volume mud <zone> period` and `economy income real week <zone>`. The volume report measures money moving in a game financial period. The income report measures income collected over a real week. Read `economy trends reserves <zone>` over multiple snapshots. Historical metrics start when the engine begins collecting them. |

Once prices need to respond to scarcity or simulated customers, build a [market and shoppers](Markets_and_Shoppers_Builder_Guide.md). To finance the merchant's next warehouse, use [loans and mortgages](Lending_Builder_Guide.md) with [property and conveyancing](Property_and_Conveyancing_Builder_Guide.md). To turn town revenue into work, use [clan budgets](Clan_Builder_Guide.md), [employment hosts](Employment_Hosts_Builder_Guide.md) and [paid projects](Projects_System_Builder_Workflows.md).
