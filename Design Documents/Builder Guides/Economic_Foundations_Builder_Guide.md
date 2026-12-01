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

## Read the books and choose the next system

| Question | Where to look |
| --- | --- |
| Why does a price parse correctly but print oddly? | Use `currencytest convert <amount>` on the selected currency and compare the display styles. Check the applicable pattern, element order and rounding. For a physical shortfall, inspect `coin list <currency> change`. |
| Why can't the mayor spend today's sales tax? | Compare `shop ledger`, `ez set shop <shop-id>`, `ez set taxinfo` and `ez set revenue ledger`. The first shows the sale, the second the liability, and the last the money received. Check clan custody and the officer's privilege before withdrawing. |
| Why was an account or transfer refused? | Check branch, account owner, authority, product eligibility and account status. Include fees in the amount the sender can afford. For a foreign transfer, check the destination bank code and its incoming rate. For a cash withdrawal, inspect reserves as well as the owner's available balance. |
| How much money is circulating, and are people earning it? | An administrator can use `economy summary <zone>`, `economy money <zone> <currency> details`, `economy volume mud <zone> period` and `economy income real week <zone>`. The volume report measures money moving in a game financial period. The income report measures income collected over a real week. Read `economy trends reserves <zone>` over multiple snapshots. Historical metrics start when the engine begins collecting them. |

Once prices need to respond to scarcity or simulated customers, build a [market and shoppers](Markets_and_Shoppers_Builder_Guide.md). To finance the merchant's next warehouse, use [loans and mortgages](Lending_Builder_Guide.md) with [property and conveyancing](Property_and_Conveyancing_Builder_Guide.md). To turn town revenue into work, use [clan budgets](Clan_Builder_Guide.md), [employment hosts](Employment_Hosts_Builder_Guide.md) and [paid projects](Projects_System_Builder_Workflows.md).
