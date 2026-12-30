---
slug: shops-currencies-and-banking
category: Economy
summary: Configure permanent shops and mobile stalls, apply zone taxes, and choose how to handle cash, ownership and banking.
---

# Shops, currencies and banking

To create the currency a shop accepts, set the jurisdiction’s tax rules or establish its bank, start with [Economic foundations](Economic_Foundations_Builder_Guide.md).

An **economic zone** supplies the currency and tax rules for a shop. The zone determines which sales taxes apply to a purchase and at what rates. It also sets any profit taxes assessed on the shop over a financial period. A **merchandise profile** tells a shop what it sells and how to price it. **Stock** is the actual merchandise available for a customer to buy.

Start with an existing zone and review its currency and taxes together. A new currency needs denomination, coin and amount-parsing rules before you can test checkout.

## Choose a permanent shop or a mobile stall

| Type | When to use it | How it works |
| --- | --- | --- |
| **Permanent shop** | A storefront, workshop or other business with a fixed address | `shop create <name> <zone>` starts the shop in your current room. Use `shop extend` to add adjoining shopfronts, a stockroom or a workshop. Include the premises in a property if you want ownership or leasing to govern who can run the shop. |
| **Mobile stall** | A market trader who sets up in different places | `shop createstall <name> <zone>` creates the business. Use `shop setupstall <stall> <shop>` to link a visible ShopStall item while the stall is closed. Open it in the trading room with `shop open <shop>`. Use `shop close <shop>` before moving the stall. The business's economic zone still governs its currency and taxes after a move. |

Use a stall prototype that can be moved if the trader needs to travel with it. Test opening, closing and relocating the stall with the intended stock before opening it to players. An open stall cannot be picked up.

## Choose how the shop stores money

A shop can hold and spend a **virtual cash balance** in its zone's currency without a physical till or a linked bank account. Managers and administrators can inspect it with `shop info`. A shop loan, for example, can fund that balance. A linked bank account has its own balance and transaction history.

Ordinary player coin checkout puts physical coins into a till or stockroom. For a permanent shop without a till, give it a stockroom to receive those payments. A virtual balance can fund payouts, but it does not give coin receipts a place to go.

Add a physical till if you want coins to be accessible in the shop and theft from the till to be part of play. Prefer a `CashRegister` item, or `LockingCashRegister` if staff should be able to lock access to the contents. Use `comp typehelp cashregister` to inspect the component and `shop till <register-keyword>` to designate the placed register. The same container cannot serve as the shop's display cabinet and till. Check who can open the register and reach its contents in the room.

## Put a permanent shop on a property

For a permanent shop, put the premises inside a property in the same economic zone. The shop is associated with the property through their shared rooms. Open the property's builder editor with `property edit <property>`, stand in a shop room that is missing from the property, and use `property set room` to add it. This command toggles membership, so check the property's rooms before repeating it.

At one of the property's economic zone conveyancing locations, an authorised owner or leaseholder can run `property claimshops <property>`. While a lease is active, the leaseholder has the right to claim. Claiming installs the claimant as proprietor and replaces the current staff roster, so check the associated businesses and arrange any handover before issuing it. The same command also claims associated stables and hospitals.

## Sell a scarf in a permanent shop

Use a disposable retail room that belongs to no shop, an adjoining test room for a stockroom, an approved scarf prototype and a player character with test coins. Have a second character available to act as proprietor for the banking part. Replace every angle-bracket argument with a value from your game.

### Check the zone, taxes and currency

```text
ez list
ez show <test-zone>
currency show <zone-currency>
```

Record the currency, amount format, and sales taxes that apply to the scarf. Check any merchandise tags or other eligibility rules used by the zone's taxes. The merchandise command takes a pre-tax price. Check the final price in the shop listing and give the tester coins for that amount. Review profit taxes separately when you inspect the shop's finances over a period.

### Create the shop and give it a stockroom

As an administrator, stand in the retail room and create the shop.

```text
shop create "Workshop Market" <test-zone>
shop extend <direction-to-stockroom> stockroom
shop info
```

A new permanent shop starts trading. This setup directs the physical coin receipts to the stockroom. To test a one-room shop with a till instead, place a register in the retail room and designate it with `shop till <register-keyword>`.

The new shop has no staff by default. For property-backed ownership, add the premises to the property and have the intended owner or leaseholder claim the business. In a disposable room with no property, use `shop proprietor <character-keyword>` as an administrator and confirm with `accept`. The role command toggles, so inspect the existing role before repeating it.

### Add a merchandise profile and one item in stock

As a builder, create the profile by item prototype ID or unique name. A shop manager without Admin privileges can use a visible or held item to select its prototype when creating a profile. Quote an amount with spaces so the merchandise command treats it as one price.

```text
shop merch new scarf workshop_wool_scarf <pre-tax-price>
shop merch show scarf
shop merch close
item load workshop_wool_scarf
shop stock scarf
shop merch list
```

Use your own Current prototype in place of `workshop_wool_scarf` if you built something else. `shop stock` targets a live item in the room or your hands and marks it as shop-owned merchandise. If the loaded scarf is in your hands, put it where customers or staff should find it. Where two profiles could match, supply the merchandise keyword after the item target. [Building items and equipment](Item_Authoring_Guidelines.md)

### Buy as a player and trace the sale

Before the sale, inspect `shop economy` as an administrator and record the shop's physical cash and stock. Have the customer stand in the trading room with enough of the correct physical coins.

```text
count
list
buy scarf
inventory
count
```

Expect one scarf to leave stock, the purchaser to receive it, and the coins to go into the stockroom or designated register. Using exact coins on the first test separates buying from change-making. Check `shop ledger` as a manager or administrator and `shop economy` as an administrator. Compare the stock, sale, recorded tax and physical cash balance. Repeat with no stock or with insufficient coins to check that the failure gives the customer a useful reason and leaves stock and cash as they were.

## Stock existing goods

### Stock one item or stack

Bring the goods into the shop and create a matching merchandise profile first. An employee or administrator can stock a local or held item. The first argument selects the item and the optional second argument selects its merchandise profile. For a stackable item this stocks the selected stack, including its quantity.

```text
shop stock <item-keyword>
shop stock <item-keyword> <merchandise-keyword>
```

Use the first form when the default profile is correct. Use the second when the same item could match several profiles, such as different finishes or skins. These are alternative commands for an item. `shop dispose <item-keyword>` takes an item out of the shop's stock. Check the final location as well as the stock counts when moving goods.

### Stock a whole delivery and check the count

Place all saleable goods on the shop premises or inside the linked stall, as appropriate. Clear personal goods from those spaces first. As a shop employee, run `shop autostock` to scan for unstocked items that match the merchandise profiles. For a permanent shop the scan includes items inside containers across the shop rooms. For a stall it scans the stall's contents. Review the items the command says it added.

```text
shop autostock
shop merch list
```

`shop merch list` is a manager or administrator view showing each profile's **On Display** and **In Store** counts. Compare both columns with the delivery and use ordinary `list` to confirm what a customer sees. If a match was skipped, stock it explicitly and choose the intended profile.

Administrator use of `shop autostock` also creates replenishment stock up to the configured minimums before scanning existing items. To register a physical delivery without generating replacements, run the bulk command as a regular shop employee or use `shop stock` on individual items as an administrator. The order matters if unmarked stock is already on the premises.

## Sell and replenish perishable goods

Managers and proprietors can set different standards at the counter and at delivery. For a line called bread, use the following commands.

```text
shop merch edit bread
shop merch set freshness sell fresh
shop merch set freshness buy fresh 24
shop merch set freshness spoiled discard
shop merch stocktake
```

This shop sells whole fresh loaves and requires at least 24 effective hours of fresh life when buying. The two optional numbers after `fresh` or `usable` are minimum hours left fresh and unspoiled, in that order. `sell usable 0 12` allows stale loaves with at least twelve hours before spoilage. `sell off` or `buy off` removes one standard. `shop merch set freshness off` clears the entire policy. Unconfigured lines keep their existing behaviour. The separate `shop merch set decay` switch pauses or resumes the item's morph timer. Prepared food still ages according to its [clock and storage](Food_Cooking_and_Preservation_Builder_Guide.md#shelf-life-leftovers-and-preserved-stock).

The stocktake counts physical merchandise, including deteriorated goods still on display. Usable stock drives replenishment. Saleable stock must be available for customer checkout. An incoming minimum does not keep generating demand as accepted stock ages past it. Check `list` and `preview 2 bread` to see the next eligible goods. The earliest applicable expiry comes first. Stale goods are labelled. With stale sales enabled, `shop merch set freshness staleprice 50%` discounts the stale units in an item purchase. Replacement costs, other price rules and tax still apply.

Both stale and spoiled goods default to `retain`. Use `shop merch set freshness stale salvage` to withdraw stale food from sale while leaving it in place under shop ownership. `discard` destroys the eligible stock. These actions apply only to ordinary, unencumbered prepared food owned by this shop. Consignments, collateral and goods held for a commission require separate handling. Spoilage and salvage records identify the lot and quantity and carry no cash or tax. The stocktake includes recent receipts.

Review runs about every five minutes. `shop merch review` applies the configured actions immediately, including eligible automatic replenishment. Inspect with `shop merch stocktake` first. Existing staff orders, public work and production goals retain control of their own supply.

## Reorder automatically after a sale

An administrator can configure auto-reordering on a merchandise profile. For the scarf, use a minimum of five and a reorder cost of 50% of the selling price.

```text
shop merch edit scarf
shop merch set reorder 50% 5
shop merch show scarf
shop merch close
```

You can supply a fixed cost in the shop currency in place of `50%`. Quote a price with spaces. For counted items, the minimum quantity sets the number to keep in stock.

For a commodity sold by weight, use `shop merch set reorder 50% 1 10kg` to keep 10 kg for sale. The command requires a positive count. The weight target takes precedence for this profile, even when several piles remain. If a customer buys 250 g from a full bin, the shop replaces 250 g. With a pricing unit of 1 kg, the expense is one quarter of the reorder cost. An empty bin can be refilled from the profile's material, tag and specified characteristics. If the profile requires a characteristic without specifying its value, enable preservation to reuse the sold variety or supply a concrete value.

A single order still needs enough stock on hand. Replenishment happens after checkout. A market can change the selling price while stock returns to the same target.

Stock the initial five scarves manually or run `shop autostock` as an administrator to fill the configured minimum. Then buy one as a test customer. With reorder enabled, an ordinary sale that reduces stock below the minimum generates replacements from the authored merchandise. Check the counts with `shop merch list` and look for the restock expense in `shop ledger`. This is built-in replenishment and runs independently of the shopkeeper AI.

New copies normally use the merchandise's configured prototype and load arguments. `shop merch set preserve` toggles copying from items just sold when available. Use this deliberately when variants need to carry forward. Check the replacement's appearance or fit and where it landed, especially if the preferred display container is full or the shop is a stall.

Use `shop merch set reorder off` to stop sale-triggered reordering. The saved minimum remains available to an administrator running `shop autostock`. For a shop supplied entirely by players, keep sale-triggered reordering off and use the manual delivery workflow.

## Run a sale or volume discount

Shop managers, proprietors and administrators can configure deals while inside the shop. A sale applies whenever its conditions are met. A volume deal also requires a minimum purchase quantity of at least two. Create deals while the shop is closed to customers. A new deal starts as an active, cumulative 10% discount on all merchandise, so set its target before reopening.

This example gives 15% off scarves for two in-game days.

```text
shop deals new "Workshop Scarf Sale"
shop deals set target merchandise scarf
shop deals set type sale
shop deals set applies sell
shop deals set adjustment -15%
shop deals set expiresin 2 days
shop deals show "Workshop Scarf Sale"
shop deals close
```

`sell` means the shop sells to the customer. `buy` means the shop buys from the customer. For a promotion across several products, use `shop deals set target tag <tag>` to match the merchandise prototypes by tag, or `shop deals set target all` for the whole shop. Use `shop deals set prog <prog>` to add an eligibility rule. The rule returns Boolean and accepts Character, Shop, Merchandise, Number and MudDateTime in that order. [FutureProg for builders](FutureProg_Builder_Guide.md)

For merchandise sold by weight, use `preview 310g barley` to see the total including tax before using `buy 310g barley`. The shop checks available stock without taking payment or splitting the pile. Coin rounding and tax limits can make the result differ from multiplying the displayed unit price by the fraction ordered.

For a bulk discount, edit the deal and use `shop deals set type volume 3`. Stock enough scarves to compare `preview 2 scarf` and `preview 3 scarf` after reopening. `deals scarf` shows the active offers, while `preview` shows the selected purchase and its price. The zone calculates applicable sales tax on the adjusted price.

Cumulative adjustments are added together. If several eligible deals are marked non-cumulative, the shop picks the best one for the customer in the direction of trade and adds it to any cumulative deals. Inspect `shop deals show <deal>` before using `shop deals set cumulative`, which toggles stacking. Set expiry deliberately and use `shop deals list` to check the result. To end an offer early, select it with `shop deals edit <deal>`, then run `shop deals delete` and confirm.

## Offer a shop line of credit

A line of credit belongs to one shop and lets authorised characters charge purchases up to an outstanding balance limit. It has its own balance and is managed from the shop. Use the shop manager's account commands in the premises of a permanent shop.

### Give an individual an account

Have the customer in the shop so the manager can target them.

```text
shop account create "Tailor Credit" <customer-keyword> <account-limit>
shop account show "Tailor Credit"
```

The account owner is automatically authorised. Set a limit in the shop currency. Have the customer buy one stocked item and check the balance, then make a cash payment towards what they owe.

```text
buy scarf credit "Tailor Credit"
shop accountstatus "Tailor Credit"
shop payaccount "Tailor Credit" <payment-amount>
shop accountstatus "Tailor Credit"
```

Expect the balance to rise by the purchase price, including applicable sales tax, then fall by the payment amount. The shop needs its normal cash receiving setup for repayments. Test a purchase that would exceed the remaining account limit and confirm it is refused.

### Give a clan's buyers access to one account

Shop credit uses a character as the account owner. Nominate the clan's treasurer or quartermaster as owner and authorise each buyer by character. The name can identify the clan, while spending authority comes from the account's user list.

```text
shop account create "River Guild Supplies" <quartermaster-keyword> <account-limit>
shop account authorise "River Guild Supplies" <purchaser-keyword> <per-purchase-limit>
shop account show "River Guild Supplies"
```

Give each buyer an explicit positive per-purchase limit in the shop currency. Each purchase must fit within that amount and the remaining shared account credit. Have one authorised buyer use `buy scarf credit "River Guild Supplies"` and verify that an unauthorised character is refused. `deals "~River Guild Supplies" scarf` lets an authorised user inspect account-eligible offers. Include the tilde inside the quotes for a multiword account name. When an authorised buyer charges the account, shopper eligibility for deals uses the account owner's identity.

Use `shop account userlimit <account> <user-name> <amount>` to change a buyer's limit, `shop account deauthorise <account> <user-name>` to remove a buyer, and `shop account suspend <account>` to toggle new charges for the whole account. Review the authorised users whenever clan purchasing duties change. A clan-owned bank account created with `bank openclan <type> <clan>` is a separate banking arrangement.

## Set up a shopkeeper NPC

The `Shopkeeper` AI is intended to react to sales in permanent shops and move **existing, already stocked goods** from the stockroom to the shopfront. It looks for a preferred merchandise container or other designated display space. It also checks display placement on the hourly tick. It relies on the shop's employment state, physical access and available stock. Ordinary `buy` and `sell` commands handle checkout, and merchandise auto-reordering controls creation of replacement stock.

### Build and assign a test shopkeeper

Use a disposable permanent shop with a shopfront, an adjoining stockroom and a container that has room for the example merchandise. Stand in the shopfront to designate a local cabinet and optionally choose it for this merchandise.

Check `shop info` first. `shop display` toggles a cabinet on or off and the choice survives a restart, even for an empty cabinet. A till cannot also be a display. The preferred container for an individual merchandise line is a separate setting. To retire a cabinet completely, check which lines still prefer it. If upgrading a world that used in-memory display designations, register any missing cabinets once.

```text
shop display <cabinet-keyword>
shop merch edit scarf
shop merch set container <cabinet-keyword>
shop merch close
```

Load a Current NPC template with free hands and usable exits between the shopfront and stockroom. Give the NPC an active shop employment contract. An administrator can offer `shop employ <npc-keyword>` while both characters are in the shop, use `possess <npc-keyword>` to run `accept employ` as the NPC, then `return` to their staff character. Verify the contract with `shop contracts`. The AI uses the active employee list, so a separate clock-in step is unnecessary.

As an administrator, create the AI and attach it to the live NPC.

```text
ai typehelp shopkeeper
ai edit new shopkeeper WorkshopShopkeeper
ai close
ai add WorkshopShopkeeper <npc-keyword>
ai npclist WorkshopShopkeeper
```

This configures one live test NPC. To add it to future copies, use `npc set ai add WorkshopShopkeeper` while editing the template, then submit and review the revision. Future copies still need their own employment setup. The standard AI editor does not expose custom greeting or purchase callbacks for this type. [NPC templates, spawners and AI](NPC_Builder_Guide.md)

### Check what the current AI can do

First, stock a scarf near the cabinet and observe whether the employed NPC can put it on display. Check that the NPC can reach, hold and place the item, and that the container has space. Hourly display placement uses the employee's current room.

After a sale the shopkeeper takes the sold quantity from stocked merchandise in the stockroom and brings it to a shopfront. It prefers the merchandise's display container, then another usable display container in that room, then the shopfront floor. Give it a route between those rooms that stays within the shop so it can carry the stock without leaving the premises. If the trip pauses, check the employee's hands, the stockroom's available stock and the doors on the route. A blocked trip can resume when access is restored. If the stockroom is empty, another sale can request a new trip after you replenish it.

## Run a shop with employment hosts

Use `EmploymentWorker` for planned shop work such as buying ingredients, crafting sale goods, delivering stock, counting inventory and administering prices. Start with a permanent test shop. The examples use the local `shop` shortcuts. You can also target the shop explicitly with `employment shop <shop-id-or-name>`. [Employment hosts](Employment_Hosts_Builder_Guide.md)

### Prepare the workshop, supplier and worker

1. Use a reachable workshop room with the required tools. Add it to the premises with `shop extend <direction> workshop` if it adjoins the shop. Decide where raw inputs are delivered and where sale stock is displayed. A separate input shelf or container makes counts easier to check.
2. Prepare a Current craft that consumes one identifiable input, such as a bundle of wool, and produces one scarf that matches the `scarf` merchandise profile. Use that recipe's actual prototype and craft IDs in the following commands. Check the craft with a character at the workshop before delegating it. Enable stock generation by crafting only after checking any existing merchandise auto-reorder settings. Two separate replenishment systems can both act on the same shortage. [Crafting workflows](Crafting_System_Builder_Workflows.md)
3. Stock an ordinary supplier shop with the exact input in the same currency. The example orders five units in one stack. With separate items, reduce the quantity to fit the worker's free hands and adjust the cap. Check its trading status, price including tax, stock and path from your shop. Use the exact supplier ID for the first run. Check that your own shop has enough accessible funds.
4. Give the NPC an active `crafter` contract and `EmploymentWorker` AI with tasking enabled. Check for `CanCraft`, `CanDeliverItems` and `CanPurchaseCommodities`. The purchase capability also covers discrete items. The NPC needs the craft's normal skills, hands and equipment. Use `shop contracts delegate <contract-id> show` to review its grants. The worker needs `ManageCraftRules` and `ManageDeliveryRoutes` for production and delivery, and `ApprovePurchases` and `ManageStockRules` to buy goods and manage the task's funds reservation. Grant spending access only to the employees who need it.

For a disposable fixture, an administrator can attach and configure the AI, then assign the NPC directly with `shop contracts assign #<npc-id> crafter`. Confirm the actual worker's role, capability and employment authority before finalising a task. If nothing claims it, `shop tasks diagnose` shows why.

### Protect the cost of replacing goods

A shop manager with `CreateManagerGoals` and `AdjustPrices` can set a minimum selling price on selected lines. First decide what one production attempt consumes, how many goods a successful batch produces and how often it succeeds. Include paid labour or tool wear in the fixed cost if you want these covered.

Suppose a scarf workshop uses two bundles of yarn and 100 g of cloth per attempt. It adds 2d for labour and expects four of every five attempts to succeed. Each successful batch yields two scarves. The example uses a different markup for a second line, a cap bought for a fixed 6d. Substitute your sale lines, supplier shop, input lines, currency and weight units.

```text
shop goals types profitability
shop goals draft new profitability "Workshop prices"
shop goals condition margin scarf 50% batch 2 yield 80% cost 2d
shop goals condition input scarf 22 yarn 2
shop goals condition input scarf 22 cloth 100g
shop goals condition margin cap 25% cost 6d
shop goals draft show
shop goals draft finalise
```

Use exact names or IDs. Quote names and amounts that contain spaces. Enter each input once with the full amount per attempt. The supplier must be another shop using the same currency. Use a whole count for articles or a mass for weighed material. If you omit `batch` and `yield` they default to one sale unit and 100%. On a weighed output, one sale unit means its configured pricing weight.

If the yarn and cloth together cost 14d including tax, each attempt costs 16d. Two scarves at 80% yield give an average of 1.6 scarves per attempt. Expected cost is 10d each. A 50% markup sets a minimum of 15d before the shop’s own sales tax. A higher ordinary price stays in place. A sale or negotiated discount can bring it down to 15d.

The shop applies these terms as soon as you finalise. Supplier prices update at checkout. The goal uses the highest applicable minimum and leaves base prices and player buyback settings alone. It never orders supplies. If a supplier line disappears or the quotes depend on each other in a loop, the affected sale stops. Check `shop goals show <id>` for the current costs and minimum. Use `shop goals cancel <id> <reason>` to remove the policy. The older `pricemargin` goal is available for specific base-price edits and deal actions.

### Test one materials purchase and delivery

Choose a small cap in your shop currency that covers the total price of five inputs, including tax. Use it for `authorise`, `reserve` and the purchase's `max`. Finalising under the proper authority issues the plan's bounded approval. During execution, the reservation sets aside funds for the purchase and `release all` frees any unused part of that task's reservation. Check the approval and source funds before running the plan.

```text
shop tasks draft new "Buy workshop wool"
shop tasks step authorise <batch-cap> for workshop wool
shop tasks step reserve <batch-cap> for workshop wool
shop tasks step purchase 5 item <wool-input-prototype-id> from <supplier-shop-id> max <batch-cap>
shop tasks step release all
shop tasks step deliver to <workshop-room-id>
shop tasks draft show
shop tasks draft finalise
```

The worker uses the native shop purchase and takes the purchased items into the task's custody. The delivery step places them in the workshop. If crafts look for inputs inside a particular bin, use `deliver to <workshop-room-id> container *<bin-item-id>` and check capacity and access. Verify the supplier's sale, the buyer's employment ledger and the exact goods in the workshop. `shop tasks show "Buy workshop wool"` shows the steps, supplier, financial reference and delivery evidence. See `shop tasks actions purchase` for exact live item, tag and weighted commodity selector forms.

### Test one craft and register the output for sale

Use a separate task so the only carried item at the final step is the intended sale output. The craft runs once and uses the usual input, tool, position and permission checks. The craft step records the items that this run produced. A similar item on the workshop floor cannot replace a missing output. `stocktransfer to self` delivers them to your own shop and registers them under the specified merchandise profile. A plain `deliver` is useful for inputs and other goods that should simply be placed in the room.

```text
shop tasks draft new "Make a scarf for stock"
shop tasks step station <workshop-room-id>
shop tasks step craft <scarf-craft-id>
shop tasks step stocktransfer to self merch scarf destination <shopfront-room-id>
shop tasks draft show
shop tasks draft finalise
```

You can add `container *<display-container-id>` to the stock transfer. Use a workshop ID that resolves to a room and a destination belonging to this shop. Use one recipe whose successful outputs all belong to the same merchandise profile. The transfer works on the task's carried items, so inspect custody before reusing the plan for a recipe with mixed outputs. Failed craft salvage needs inspection before any retry.

Check `shop tasks show "Make a scarf for stock"`, then `shop merch list` and customer `list`. Expect the raw input to be consumed, the job to complete, and the scarf to appear as sale stock at the chosen destination. Try one purchase as a player and compare the resulting sale and stock count. Keep physical overflow and storage access in mind when commissioning a larger batch.

### Maintain materials and finished stock automatically

Give each goal one job. The materials goal orders inputs when workshop supply drops. The finished-stock goal runs the craft when the shop is short of scarves and an input is available. Both use the one-off plans you have already checked. Start with a named supplier, a bounded budget and a conservative cadence. Use an authorised issuer and inspect the drafted conditions and steps before finalising.

```text
shop goals draft new craftmaterials "Keep workshop wool supplied"
shop goals draft cadence 1h
shop goals draft budget <batch-cap>
shop goals condition item <wool-input-prototype-id> in <workshop-room-id> below 2
shop goals step authorise <batch-cap> for workshop wool
shop goals step reserve <batch-cap> for workshop wool
shop goals step purchase 5 item <wool-input-prototype-id> from <supplier-shop-id> max <batch-cap>
shop goals step release all
shop goals step deliver to <workshop-room-id>
shop goals draft show
shop goals draft finalise
```

```text
shop goals draft new craftstock "Keep scarves in stock"
shop goals draft cadence 30m
shop goals condition stock merch scarf below 3
shop goals condition item <wool-input-prototype-id> in <workshop-room-id> atleast 1
shop goals step station <workshop-room-id>
shop goals step craft <scarf-craft-id>
shop goals step stocktransfer to self merch scarf destination <shopfront-room-id>
shop goals draft show
shop goals draft finalise
```

If you switched to a specific input bin or display cabinet in the one-off test, carry that selector into the goal's conditions and steps. The two conditions on the scarf goal are both required by default. The quantity ordered and the production recipe are authored explicitly. This setup makes one scarf per craft task. The cadence and repeated stock checks control when it makes more.

To allow an occasional lost batch, add `shop goals draft risk spoilage 2` before finalising the scarf goal. The first attempt and up to two retries can each consume fresh wool. Keep one active task, include the input check and set a spending cap on each purchase in the matching supply goal. The same retail shortage condition ties the two goals together. An order waits for the current batch to finish.

Use `0` to keep the default or `1` for a single retry. When a confirmed loss leaves no products or equipment outstanding, the shop may authorise a fresh task if the shelf is still short. A successful delivery restores the allowance. After the last loss, or if there is salvage, uncertain payment or missing property, check `shop goals show <id>` and `shop tasks diagnose`.

If another approved batch already needs the same input, the maker waits and checks stock again after that batch. Allow a free hand for each loose item or stack bought on an errand. For example, a stationer can collect one sheet per order until there are four sheets in the workshop.

Use `shop goals show` with the goal's ID or name to inspect both goals. `shop goals evaluate` evaluates the host's goals, so check what else is active before using it. Verify a low-material evaluation produces a capped order and that delivery makes the craft condition eligible. Verify the finished-stock goal stops producing work once the shelf threshold is met. Inspect `shop tasks`, `shop register` and `shop employmentledger` alongside the native merchandise and supplier records. The budget limits the generated work. Review repeated orders over time when deciding which cadence and quantities the business can afford.

When a supplier cannot satisfy the order, inspect the blocked task before replacing it. Change to `from any` only if the goal is meant to shop across eligible reachable suppliers. Keep the maximum price and material selector. Use `shop tasks actions supplier` or the action catalogue to find the supplier-selection preview your build exposes. If a payment was interrupted, reconcile it from the real ledger and custody evidence before retrying. [Employment task approvals and recovery](Employment_Hosts_Builder_Guide.md#approve-spending-and-handle-interruptions)

### Buy workshop supplies from players

Use an **item** profile on a permanent shop with a stockroom. Set the stockroom up as the worker's craft station. For example, a cottage can pay 2d per preparation parcel up to a limit of three. Replace the prototype and currency for your world. Start with a new profile. If you already have one, inspect it first because `willsell` and `willbuy` toggle their settings.

```text
shop merch new parcel <parcel-prototype-id> 4d
shop merch set reorder off
shop merch set willsell
shop merch set willbuy
shop merch set markdown 50%
shop merch set mincond 80%
shop merch set maxamount 3
shop merch show parcel
shop merch close
```

Check that the shop buys the parcel and has sales disabled for it. `markdown` is the fraction of the effective price paid to the seller. Half of 4d is 2d before any further adjustments. The item must meet the minimum condition. `maxamount` limits the quantity the shop will take from players. Zero means unlimited. Use prices you can pay in the local coinage. Check the shop's available funds and minimum float before opening.

At the counter, a player can check demand and sell a held item.

```text
list buying
list buying parcel
sell parcel
```

The list shows a one-unit offer, the minimum condition and the quantity still wanted. Deals and quantity can change the final price. If more than one offer matches, use `sell <held-item> <profile>`, for example `sell parcel parcel`. Quote names containing spaces. If a profile name also appears in the description of another offer, the exact name takes priority. An ineligible named profile is refused. Split a stack first if it exceeds the remaining demand. The shop accepts the whole held stack or declines it. Cash is the default. Append `credit <account>` or `with <card>` where supported.

Check the seller's funds, the shop's purchase record and the actual goods in the stockroom. A purchase for internal use goes straight there. It should be absent from the sales list and unavailable through `preview` and `buy`. If the shop is full, a second seller keeps the goods. The offer opens again as the workshop uses stock.

For a shop that sells the same item, set a purchase limit before inviting player suppliers. Suppose you want two chisels, one is in stock and the smith has only gone to buy iron. The offer still wants one. When an active craft order ends with a transfer back to this line, its expected batch counts against the limit. Both `list buying` and `sell` check it. A successful craft reserves the actual items on the way to the counter. Spoiled work and cancelled orders free the space. An order with no limit can still buy any quantity.

### Order only the missing workshop inputs

The same shop can order the shortfall from a named supplier. Follow the [purchase authority and funding checks](#buy-finished-stock-from-a-supplier) first. Keep `willbuy` off if the supplier is the sole source. Keep `willsell` off in either case. For a stockroom target of three parcels and a supplier price of 1d each, try the following.

```text
shop goals draft new buyinputs "Keep preparation parcels in store"
shop goals draft cadence 1h
shop goals condition buyinputs parcel below 3 from <supplier-shop-id> max 3d
shop goals draft show
shop goals draft finalise
```

The cap covers the **whole order**. With two eligible parcels in store the worker buys just one. If the full shortage is unavailable or unaffordable, the manager waits. The delivery goes to the stockroom. Keep the supplier target at or below the walk-in limit if both sources should share a ceiling. An order reserves room for its batch. Before payment, a player sale also cannot displace the approved quantity. The player offer and supplier cap set separate prices.

For the associated `craftstock` goal, use `shop goals condition stock inputs parcel atleast 1` and `shop goals step station <stockroom-id>`. Count loose matching units there, including player purchases and supplier deliveries. Keep ingredients out of containers. Goods on sale, in a worker's hands or owned by another character do not meet this condition. Choose a recipe that consumes the intended item. Use the [hand-authored materials goal](#maintain-materials-and-finished-stock-automatically) for a different workshop, a bin or a fixed batch. Avoid running both procurement plans for the same supply.

### Buy finished stock from a supplier

Use `buystock` at a permanent shop or linked stall when you sell something the workshop does not make. Choose one sale line. The following example uses counted items. Give the worker `CanPurchaseCommodities` and `CanDeliverItems` and check the contract for `ManageStockRules`, `ManageDeliveryRoutes` and `ApprovePurchases`. Check the issuer's authority as well. Choose a different trading shop in the same currency and verify that it really stocks the right prototype and variant.

Suppose you have two remedies across the counter and the stockroom. The supplier charges 3d for one. Replace the ID and price with local values.

```text
shop goals types buystock
shop goals draft new buystock "Keep remedies for sale"
shop goals draft cadence 1h
shop goals condition buystock remedy below 3 from <supplier-shop-id> max 3d
shop goals draft show
shop goals draft finalise
```

The target is three **in total**. The 3d limit covers the **whole order**, including tax. With one missing, the worker can buy one. If two are missing at 3d each, the same cap refuses the 6d order. A single supplier offer must cover the shortage, and the worker needs enough usable hands for the separate items or stacks. A closed supplier, missing stock, an excessive quote or insufficient business funds leaves the goal waiting for the next evaluation. The worker stays available for other tasks. Read `shop goals show <id>` after the next evaluation.

If a named supplier closes after a capped stock or material order is issued, the unpaid order can wait for reopening. The worker can take another job. The original spending limit and any funds already reserved still apply. Check `shop tasks` before creating a replacement. If the supplier has closed permanently, review and cancel the outstanding order before switching suppliers.

The shop generates an authorisation, a reservation for the quote, a native purchase and a stock transfer to the first shopfront or the approved stall. Leave the steps to the goal. A price increase or a smaller shortfall while the worker is travelling needs another check before payment. If an item goes missing after payment, inspect the existing task and recover the goods before ordering again.

Use a separate `craftstock` goal for goods you make. The maker waits for ingredients. A failed craft normally needs attention unless you allowed a retry for spoilage. The shop buys only the lines you explicitly approve. Turn off automatic merchandise reordering on those profiles while testing.

### Order goods by weight

Choose a commodity merchandise profile with the intended material, pile tag and any required characteristics. The profile's price unit controls the quote. The **target** is the mass to keep on hand. The optional **batch** is the most to fetch in one trip. The **maximum** covers tax and the entire trip's purchase. Choose local units and currency and replace the example supplier ID.

For example, keep two kilograms of unsold linen in the permanent shop's stockroom. Turn off sales and automatic merchandise reordering on that line. Keep the supplies loose in the stockroom.

```text
shop goals draft new buyinputs "Keep linen for sewing"
shop goals draft cadence 1h
shop goals condition buyinputs linen below 2kg batch 750g from 22 max 3s
shop goals draft show
shop goals draft finalise
```

With 1.6 kg in store the worker orders 400 g. With 100 g in store the worker orders 750 g and waits for another evaluation after delivery. Omit `batch` to request the full missing weight. The employee checks the remaining need at checkout. If a delivery has reduced it below the agreed batch, review the order before paying. A separate commodity condition can gate a craft by the mass at its station. Counting piles loses information when a craft takes part of one.

For goods sold by weight, use a sale profile and `buystock` in both commands, for example `shop goals condition buystock flour below 5kg batch 1kg from 22 max 2s`. The sale price and cap are separate. Check the supplier's quote at the planned amount. Sufficient cash does not guarantee enough free hands for multiple piles.

For a locked stockroom, give the worker the right key and check access from the shopfront. When a worker cannot plan the last part of the journey from the supplier, they approach the counter and try the door locally. A locked door still requires a usable key.

### Keep a workshop supplied with tools

Use `shop equipment help` at the business or `employment <host type> <host> equipment help` from the shared employment command. A requirement describes the tools to keep. Each registration names one actual item. A requirement alone cannot give the business ownership of an item. Use equipment the business already owns, clear any sale listing, and put it in its home room or designated bin before registration.

For example, a stationer keeps a working chisel and a spare. Substitute the local prototype, room, craft and game item numbers. Omit creation and registration when these already exist.

```text
shop equipment new chisel proto 738 1 1 561
shop equipment set chisel function tool
shop equipment set chisel thresholds 50 20
shop equipment set chisel sites 562
shop equipment set chisel crafts 2077
shop equipment register chisel 3454
shop equipment register chisel 3455
shop equipment inspect chisel
```

Use `tag` instead of `proto` to allow equivalent items. A minimum quality is optional. Use `function container 10kg` for the minimum carrying capacity of a basket or `function liquidcontainer 5L` for a bucket. Volume is the capacity of an empty vessel. Its contents can supply liquid to a recipe. Use `bin <item id>` for a business-owned chest in the home room or `installed yes` for fixed equipment serviced in place. Keep that chest accessible and empty the actual repair target before service.

An employee goes to the workshop and uses `shop equipment issue 3454`, undertakes normal work and uses `shop equipment return 3454` at the home location. For manual maintenance, sign out the worn article with `shop equipment service 3454`, issue any registered hand tools needed for the work, and use `craft preview "hone a wood chisel"` followed by `craft begin "hone a wood chisel"`. Return both the article and the tools. A returned chisel keeps the same item number. A repair kit is needed for physical damage.

Sign out one article for service at a time. The repair craft selects that article ahead of a matching personal tool, even when the personal tool is more worn. Return it before using it in production again. If the craft finds multiple service targets from different employers, return the others first.

#### Enable management when the business is ready

A register works without a goal, AI, purchasing or a bank account. Setting stock policy requires `ManageStockRules`. Approving service recipes also requires `ManageCraftRules`. To allow replacement orders, have someone with purchase authority configure `shop equipment set chisel source 14 145 4s` before creating the goal. Supply a trading shop, matching merchandise line and maximum cost for one item in the supplier's currency. Use `source none` to clear it. Review the proposed spending authority on the draft. Cancel the existing goal and finish any outstanding work before changing policy.

```text
shop goals draft new equipment "Keep the chisels sharp"
shop goals draft cadence 1h
shop goals condition equipment chisel
shop goals draft show
shop goals draft finalise
```

The goal has a single equipment condition and generates its own steps. Create a separate goal for each requirement. Start with `shop goals show 1`, `shop tasks`, `shop tasks show 1` and `shop tasks diagnose`, substituting the actual numbers. The last command checks worker eligibility, authority, capabilities and why a worker cannot take the next step. Give the worker the actual skill, recipe, supplies, access, light and free hands for the job. A sole proprietor can manage and work on the same contract.

A worker using a registered tool from a bin may put it down at the end of a craft. The worker picks the same tool up and returns it to the bin before collecting the goods. Keep the bin accessible and leave a hand free. If the return is blocked, inspect the task and restore access before retrying it. A personal sign-out stays with the employee.

If equipment is missing, inspect the register, check the last custodian and search the permitted workrooms. A late loan alone cannot be confirmed lost. After the configured grace period, an authorised manager can use `shop equipment lost 3454`. If the original turns up, bring it home and use `shop equipment review 3454` to reconcile it. Review also clears a service hold after inspection. If the article still needs maintenance, the existing goal can schedule another attempt. Check the supplies and the previous failure first. Use `release` to stop tracking a returned item or confirmed loss. Ownership remains unchanged. See [workshop rules](../Economy/Employment_Workshop_Logistics.md#maintain-reusable-equipment) and [recovery after a restart](../Economy/Employment_Restart_and_Recovery.md#workshop-equipment).

### Stock a linked stall

A stall can buy sale goods by count or weight. It has no separate workshop store. Set up the linked stall on the ground, open it and check its capacity. A `buystock` order automatically targets that stall. For goods the business already controls, finish a task with `shop tasks step stocktransfer to self merch baskets`. A nearby workshop can use `stocktransfer to <stall-shop-id> merch baskets` when the issuer has delivery rights at both businesses. Omit the container option. The receiving stall is the container.

Check `list` and the physical contents after delivery. A direct transfer records a movement of goods with no payment. Use a supplier order to pay a separate merchant. A closed, replaced, moved or full stall blocks handoff. Restore access and verify the buyer still has the whole parcel. For either type of shop, use `shop tasks retry <task> <reason>` to resume a blocked final delivery with that buyer. The purchase stays complete. See [interrupted purchases](../Economy/Employment_Restart_and_Recovery.md#shop-production-and-purchasing).

### Move takings into working capital

A permanent shop can leave change in its registered tills and move surplus coins to its working funds. A stallholder can use the same commands for shop-owned coins directly in the linked, trading stall. The sweep leaves private money, sale goods, protected items and coins inside other containers alone. It waits while the stall is closed. Fixed register fills still require permanent premises. Check the till contents, tax liability and change needed at the counter. Preview first.

```text
shop float
shop float preview 20d above 40d to funds max 50d
shop float sweep 20d above 40d to funds max 50d
```

With 90d in the tills this transfers 50d and leaves 40d. At 40d or less it moves nothing. The first amount is the total change to keep across all tills. Omit `above` to use the same amount as the trigger. Omit `max` to move the entire surplus. Use `0` only when you intend to leave no change. Quote amounts containing spaces. The shop must be able to make exact change.

The default destination is `funds`. Use `to bank` to deposit into the shop’s own active linked account in the same currency. There is no fallback to another destination if the account link changes. A manual transfer is available to the proprietor, an administrator or an employee with `ApprovePurchases` and `WithdrawBusinessCash`. A delegated bank transfer also needs `DepositBusinessCash`. The register and employment ledger show the latest 25 entries in reverse booking order. In a game set before the calendar epoch, some stored dates have lost their time. These entries show `Time unavailable`. Use the shop and virtual transaction searches for dated receipts.

Use `shop empledger` to distinguish a transfer to working funds (`TillToWorkingFunds`) from a deposit into a linked account (`BankDeposit`). `TillFunding` records money put into the tills. Older ledger entries retain their original labels. Check the destination and the matching cash records before counting a transfer as bank activity.

For repeat transfers, choose **one** of the following rules.

```text
shop float auto 20d above 40d to funds
shop float auto 20d above 40d to bank max 50d
```

This creates an hourly manager goal. Its issuer needs `CreateManagerGoals` and the relevant cash permissions. A manager evaluates the rule and a worker with `CanHandleCash` and the proper grants carries out the approved transfer. The proprietor can do both jobs. No immediate transfer occurs on creation. The worker checks the surplus again and cannot exceed the approved amount. Inspect `shop tasks`, `shop empledger` and `shop info`. A manager with `ModifyManagerGoals` can use `shop float off` to stop the rule, including an unexecuted transfer. Cancel it before changing terms.

For a different cadence, use `shop goals draft new sweepfloat "Bank takings"`, `shop goals draft cadence 4h` and `shop goals condition sweep 20d above 40d to bank max 50d`. Review and finalise the draft. The goal generates its own approval and transfer steps.

#### Delegate a fixed amount

An authorised manager can still create a one-off task for a worker. For example, a shop with at least 16d to spare could issue the following order.

```text
shop tasks draft new "Move sales proceeds into workshop funds"
shop tasks step authorise 16d for workshop inputs
shop tasks step float skim 16d
shop tasks draft show
shop tasks draft finalise
```

The skim takes coins from matching tills and returns any exact change there. It reduces expected register cash and credits the virtual ledger by the same amount. It needs payment approval and sufficient physical cash. A reserve of existing ledger funds is unnecessary for a skim. Filling a till in the other direction still requires reserved funds. Compare the new balances in `shop info` and check the actual coin pile before authorising another transfer.

### Fund a worker from a separate coin pile

Check `shop info`. The **Virtual Cash Ledger**, shop cash balance and physical register contents are separate. Verify funds for the order in the business ledger or linked bank account. If the shop has neither, a worker with `CanHandleCash`, `CanDeliverItems`, `ManageDeliveryRoutes` and `WithdrawBusinessCash` can settle a designated contribution into the ledger. Use an exact, separate business-owned pile in a shop room. Keep customer purses and the register float separate.

```text
shop tasks draft new "Fund opening capital"
shop tasks step authorise 3d for opening capital
shop tasks step getid 1 *<live-coin-pile-id> from <stockroom-id>
shop tasks step physicalfloat settle 3d
shop tasks draft show
shop tasks draft finalise
```

The asterisk selects that live pile. The settlement itself provides the funds, so omit a prior `reserve`. Check that the physical amount fell once and the virtual balance rose by the same amount. Revoke temporary cash-handling authority when commissioning is over. Use [the cottage example](Hospital_Builder_Guide.md#make-salve-and-buy-finished-remedies) to test both ways of filling the shelves.

### Delegate store management

Use native shop commands for the initial premises, property association, merchandise, till or stockroom, and credit setup. Then use employment tasks for the routines the manager or worker should carry out. The examples below are action clauses to add with `shop tasks step` or `shop goals step`. Use `shop tasks actions <action>` to see its actual permissions and capability requirements.

| Routine | Start with |
| --- | --- |
| Count stock or move a delivery onto sale stock | `stocktake all` or `stocktake merch scarf` records the observed counts or weight. `stocktransfer` moves carried task stock to a permanent shop and registers it under the chosen merchandise. Check differences before any write-off. |
| Set prices or manage a promotion | `price merch scarf <amount>` changes that shop's base price. `sale create "Market day scarves" target merchandise scarf adjustment -10% type sale applies sell` creates a native deal. Add an expiry for a temporary offer. The same action family can modify or cancel the deal. |
| Review cash and maintain a till | `cashreconcile opening float` compares cash and the expected float and records the result. Use the float goals and actions only where the shop has an appropriate physical register. Bank balance work uses its separate host cash and bank actions. |
| Pay taxes or a supplier's store account | `paytax <amount>` and `storepay <supplier-shop-id> account <account-name> amount <amount>` use their native payment records. Give the plan an approval and reserve the funds before the payment step, as in the purchase example. |
| Manage staffing and wages | Use `shop contracts`, `shop openings`, `shop applications` and `shop payroll`. The `staffing` goal and `jobopening` action can manage openings. A manager role still needs the delegated financial and task authorities used by its plans. |
| Review outcomes and recover work | Read the task's step states, `shop register` and `shop employmentledger`. Reconcile those with the shop's own sale, stock or tax records. Use the shared recovery workflow for blocked finance or uncertain custody. |

Try one management action before scheduling it. For example, use `shop tasks create "Count the shop" stocktake all` and inspect the resulting evidence in `shop tasks show "Count the shop"`. Use the `pricemargin`, `taxes`, `accounts`, `staffing` and cash or bank balance goal types when their condition and action catalogues fit the business policy. Keep the staff board for messages and use live tasks to carry instructions to NPC workers.

## Connect a shop bank account

You need a branch whose bank uses the same currency and an account type allowing shop owners. Reuse an existing branch and type if available. At a branch, inspect `bank types` and `bank preview <type>`. Review fees before you use the type for the first deposit.

To create a test bank, stand in the room you want to register as its branch. Use Admin authority to configure it.

```text
bank edit new "Workshop Bank" WORKSHOP <test-zone>
bank set branch
bank set type add "Workshop Trade"
bank set type "Workshop Trade" canopen shop AlwaysTrue
bank set type view "Workshop Trade"
bank close
```

The branch command toggles your current room as a branch. A shop-opening prog must return Boolean for one Shop argument, or accept any parameters. `AlwaysTrue` makes the type available to all shops and is appropriate for this isolated example. Use a narrower policy on a shared bank. Creating a type alone does not supply a shop eligibility rule. [FutureProg for builders](FutureProg_Builder_Guide.md)

At the branch, switch to the shop proprietor and open the account on the shop's behalf. Use the resulting account number, and use the currency name and amount format you checked earlier.

```text
set currency <zone-currency>
bank openshop <account-type> "Workshop Market"
bank accounts
bank deposit <account-number> <amount>
bank account show <account-number>
bank transactions <account-number>
```

For the deposit, the proprietor needs to be holding the actual coins. Inspect the account history for the deposit and any fees. At the shop, link the account as the authorised proprietor or an administrator with access to the account.

```text
shop bank WORKSHOP:<account-number>
shop info
```

Replace `WORKSHOP` with the bank's actual code. The account belongs to the shop. A manager can open it on the shop's behalf. Changing the link requires proprietor or administrator authority and access to the account.

Run another cash sale and compare the ledger, physical cash and bank transactions. The coin payment goes into the stockroom or till. A bank deposit is a separate authorised action at a branch. When diagnosing the shop's ability to pay out, inspect its virtual cash, physical cash and any linked bank account.

## Optional payment items

If the game enables `KeycardPaymentsEnabled` and the bank issues appropriate payment items, test `buy scarf with <payment-item>` with freshly stocked merchandise. The buyer needs an authorised item tied to an account in the shop currency. The shop also needs a compatible linked bank account. The account type controls the payment-item prototype and number that can be issued. Use `bank requestitem <account-number>` at the branch and inspect the resulting transaction on the authorised accounts.

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| The price is refused or cash payment cannot settle | Use the zone currency's amount format. Check the final price after tax, actual coin denominations, and the shop's ability to make change. |
| The item is visible in the room but absent from `list` | A merchandise profile alone is a price rule. Stock an actual matching item with `shop stock`. Inspect the active profile if several match. |
| Checkout says the shop is closed | Check trading status in `shop info`. An authorised employee or administrator can use `shop open <shop>`. |
| Checkout cannot place cash | Check that a till or stockroom is configured and available. The virtual balance is a separate source of funds. |
| The final price differs from the merchandise price | Check the economic zone's applicable sales taxes as well as shop pricing rules. |
| An expected promotion is missing | Check merchandise or tag, direction of trade, volume threshold, eligibility and in-game expiry. |
| A buyer cannot charge a clan's account | Check the character is on the authorised list and verify the per-purchase limit, remaining account credit and suspension status. |
| The property claim is refused | Use a conveyancing location in the correct zone and check the property's rooms and current lease. During an active lease, the authorised leaseholder can claim. |
| Bank refuses to open the account | Confirm the character manages the shop, the bank has the requested type, and the type's Shop policy accepts this shop. |
| A deposit or payment item is refused | Verify branch, account status, authorisation, and currency. For deposits, hold the actual coins. For payment items, check the setting, the issued item and the shop's bank link. |

For region-wide setup, markets and other services, see the [economy workflows](../Economy/Economy_System_Workflows_and_Integration.md). Use the [command reference](https://futuremud.com/docs/commands) for the broader shop and banking command surfaces.

## Independent supply orders

Use `orders` in the buyer's zone and `orders show <id>` to inspect a lot. Use `orders claim <id>`, then bring the exact quantity in a held lot to the buyer's counter and use `orders deliver <id> <item>`. Bring your own goods in perfect condition. Partly eaten food is refused. The suggested supplier is optional. You receive the advertised cash on successful delivery. A failed inspection leaves your claim available until its deadline. Use `orders release <id>` to return the job to staff immediately. Expiry also returns it to staff. You keep any purchases.

For setup see [public first refusal](../Economy/Employment_Workshop_Logistics.md#public-first-refusal). Check both the supplier's tax-inclusive quote and the buyer's budget. Test the maximum discounts in both directions before enabling buybacks. Check customer spending caps against seasonal prices, preserve protected stock and count any overlapping wage purchases only once.

With commercial contracting enabled, eligible orders also offer an account-funded purchase and support multiple held articles. Use [commercial contracts](Commercial_Contracts_Builder_Guide.md) for agent fees, receipts, private sales, recurring work and institutional demand. An expired order with paid cargo goes to recovery before a replacement purchase can be authorised.
