# Workshop equipment, transport, repair and sole proprietors

A business can now order counted items and weighed goods and deliver them into a shop or stall. The [builder guide](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#order-goods-by-weight) covers setup. Reusable items have a separate register and optional maintenance goals. The sections on transport and paid repair orders describe future work.

## A proprietor who does the work

**Available now.** Give one NPC an active proprietor contract and one Employment Worker AI. Enable tasking. Include `CanManageEmploymentHost` to evaluate configured manager goals, `CanPurchaseCommodities` to buy and `CanDeliverItems` to carry and stock goods. Add the craft capability and real trade knowledge, skills and tools if that person is also the maker. A manager can use the same arrangement. Do not assign a second contract or a second AI just to make the worker eligible for their own tasks.

The existing goal board supplies priorities, conditions and evaluation cadence. The dispatcher checks eligibility for each step. For a purchaser, grant the necessary stock, delivery and purchase powers. Goal authoring and task assignment have their own permissions. Provide a funded business ledger or account, reachable rooms, keys and free hands. Eligibility to manage does not override these checks. An AI without the management capability can still do eligible work generated elsewhere.

Start with a single approved product and a stock target. Verify a shortage creates one task, the owner takes it, the goods reach the intended destination, and an adequate supply stops further orders. Disable management to check that a worker cannot initiate a new goal evaluation solely by virtue of their title. Check the owner's other obligations, especially a service counter that needs someone physically present.

For direct workshop delivery, combine a low retail stock condition with an input shortage at the workshop. Authorise and reserve a capped amount, purchase one parcel, release unused funds and deliver it to the workroom. Gate the craft on the inputs being present there. When a key is only usable near the shop, the worker can approach the front before retrying the route to its workshop or stockroom. The worker still needs a valid key and a traversable route. A manager can retry a blocked final delivery of this paid order with the original buyer and intact recorded parcel. Do not place another order for the same goods.

When the shop also buys the finished article from players, align the buying limit with the retail target. A pending craft batch counts against that limit when the order ends with a stock transfer to this shop and line. This includes a worker waiting to take the batch or blocked partway through it. Buying raw materials alone leaves the offer open. The workshop’s low retail stock conditions count the pending batch when deciding whether to buy more materials or begin another craft. A stocktake still shows only goods already for sale. At startup, the engine records which shops have unfinished tasks. Checking a player offer can then account for those orders without creating staff boards in shops with no work. Review stalled batches with `shop tasks diagnose`.

Use a [replacement-cost goal](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#protect-the-cost-of-replacing-goods) to cover ingredients, failed attempts and any allowance for labour or wear. Check the actual yield and the supplier’s current public prices. A [till transfer](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#move-takings-into-working-capital) can fund later orders. Leave change and allow for taxes. The proprietor needs `CanHandleCash` and the corresponding grants to carry out a standing sweep.

### Deterioration in stock or in transit

Configure [sale and receipt standards](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#sell-and-replenish-perishable-goods) on the receiving line. A purchase goal snapshots its receipt requirement on the new task. Public claimants and fallback employees share that task. The supplier must have enough qualifying stock, and the receiving shop checks the actual parcel again. A blocked paid transfer retains the original parcel and expenditure. Diagnose it before authorising any replacement. Deterioration of a completed product is separate from a failed workshop attempt and does not consume a craft retry.

### Spoiled batches

For simple retail production, set `shop goals draft risk spoilage 1` or `2` before approval. Allow one active task. Use a retail shortage, an input requirement, an optional station, a single craft and a stock transfer back to the same shop. The default of zero leaves a failed task for a manager.

The worker must first finish collecting the result and return borrowed tools. Only a confirmed loss without salvage, outstanding assets or uncertain payment can lead to a fresh task. Each new task checks the current conditions. Material orders with a matching retail shortage wait while the maker works and stop at the retry limit. Their purchases need individual caps. An earlier receipt stays on the original task. A completed delivery resets the allowance.

With retries enabled, a maker also waits for matching deliveries and for any other production goal using the same workshop input to finish. For example, two stationery recipes cannot both start on the same sheet of paper. Check outstanding tasks before buying more. An order that is still unpaid checks the hold again at checkout. A payment or custody hold pauses new work without cancelling unrelated approvals. If an input disappears while a job is still unassigned and has no recorded work, the maker withdraws that queue entry on the next evaluation. The supplier can then cover the shortfall under its normal cap. This does not use a spoilage retry.

An owner does not independently invent merchandise, recipes, suppliers, business strategy or opening hours. If a business later needs a rule about leaving the counter, add a configurable availability condition, such as a permitted errands period or a minimum number of staff remaining. Keep manager approval for new employment. The evidence so far does not justify a new proprietor AI.

## Maintain reusable equipment

**Register and custody.** Any employment host can use [equipment requirements and sign-out](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#keep-a-workshop-supplied-with-tools). An unused register has no work or cost. Continue to use ordinary input targets for expendable materials. For equipment, one persistent item ID can satisfy one requirement across all hosts. Register each physical item separately. Keep customer goods, stock for sale, conjured items and stacks outside the register.

The working quantity and spare quantity set the total to keep. A smith with three tongs, one being serviced and two ready still owns the intended three. A second user can take a ready pair while the first is being serviced. Each record carries the custodian, task, last known home or work room, inspection readings, loan and loss timing, service count and most recent successful service. The employment register records actions. A manager can inspect during service without moving the initial condition used to measure the result.

| Observation | Action |
| --- | --- |
| Item at home and serviceable | Available to issue or reserve for work. |
| Issued to an employee or reserved for work | Exclude it from other workers' selections. An overdue loan prompts a recall. |
| Left in a permitted workroom | On completion the worker returns a tool put down in its home room to its assigned bin, subject to normal access and handling. Recover other misplaced tools through the register. |
| Due for maintenance | Offer a matching approved condition repair. A serviceable item remains usable until the withdrawal threshold. |
| Withdrawn or physically damaged | Exclude from production. Service wear, or request a repair kit for damage. |
| Unaccounted for | Record the first absence. A manager must confirm the loss after the grace period. |
| Fewer recorded articles than the target | Check the approved seller and line, current quotation, spending authority, funds and delivery site. Buy one at a time. |

Only an enabled `equipment` goal (`MaintainEquipment`) creates these tasks. There can be one outstanding task per requirement. Its approval is bound to that version of the rule. Return work precedes maintenance, then a confirmed shortfall can justify a purchase. A replacement is registered in the buyer's custody when paid for and goes directly to equipment storage. A disabled supplier is useful planning information and grants no permission to buy.

For a verification run, issue a tool, check that a second worker cannot take it, then put it through repeated production. Confirm wear on the selected tool, the same ID after maintenance, and continued production with the spare. Repeat with a failed service, an absent tool and an unfunded purchase. [Restart checks](Employment_Restart_and_Recovery.md#workshop-equipment) cover recovery.

## Move larger loads

**Available now.** A batch limit reduces the size of each walking trip. Checkout and placement still need enough hands and room. Employment already supports task-scoped vehicle and driver assignments and cargo capacity checks. The [vehicle system](../World/Vehicle_System.md) supplies vehicles, cargo and hitching. A tool named “wheelbarrow” has no cargo or movement powers unless its components provide them.

**Proposed sequence.** First support an existing handcart or wheelbarrow with a suitable vehicle or movable-container definition. Bind the host, operator, departure point, approved route and return point. Reserve the actual asset, check access and capacity on both legs, load the purchased items, travel, unload and return the asset. Keep ordinary shops and paths subject to their normal door, size and terrain restrictions. Reserve a direct handoff to the cargo space before paying for a load that exceeds hand capacity. A capacity estimate alone cannot make checkout safe.

Then add acquisition or hire with a separate capital limit and confirmation policy. A cart and its draught animal are distinct requirements. An animal needs ownership or a hire agreement, a qualified handler, compatible tack, a route it can traverse, safe stabling, feed, water, rest and care. A pack animal can use panniers without a cart. Reuse stable and vehicle actions where available. Give staff an explicit recovery path for a missing animal, abandoned load or interrupted hire.

Accept the first transport slice when a load too heavy to carry reaches a shop by cart, a second worker cannot take the assigned cart, and restarting midway preserves both the cargo and the return obligation. Test a locked door and an unavailable animal before authorising a sale. Allow smaller walking trips only when that fallback is enabled and practical.

## Keep tools serviceable

**Available now.** Items can opt into condition loss. A matching native repair craft can reserve a worn item, retain its identity and restore condition on success. Wound damage uses the repair-kit path. A builder must choose the right kind of repair. Restoring one kind of damage does not imply that the other has been repaired.

**Local service.** The initial thresholds are 50% for service and 20% for withdrawal. Builders can change both values. An employee must have the right craft, skills, materials and tools. A successful condition repair can restore full condition. Service only improves the original item when the recipe succeeds. An unsuccessful repair that consumed supplies may need an inspection and further work. Nothing reconditions an idle tool.

**Future work.** For outside work, introduce a service ticket open to a player artisan or NPC workshop. Record the owner, item ID, damage type, agreed result, provider, quote, spending ceiling, deposit if any, custody, deadline and collection point. Use the ordinary business ledger and reserve only the agreed amount. Handoff grants custody and a limited right to repair. Ownership stays with the customer. Verify the agreed result on the same item before settlement and return. Route extra charges, failed work, loss and disputed condition to explicit review. A substitute item requires separate agreement.

Test refusal of an excessive quote, a crash after handoff, partial repair, failed work, cancellation, collection by the wrong party and repeated settlement. The invariant is one item, one open ticket and at most one payment for that result.

## Suggested order

1. Use existing proprietor tasking with capped purchases when a business is ready for staffing.
2. Set the working and spare quantities, register the tools and try a local maintenance craft. Verify a physical return before enabling replacement spending.
3. Prove a handcart trip using an existing asset. Add paid repair tickets and vehicle acquisition as separate policies.
4. Extend transport to animals only where the world can provide handlers and care.

These are independent builder choices. A small shop can continue to rely on player deliveries and walking trips indefinitely.

## Public first refusal

A permanent shop can offer an approved purchase to independent players before dispatching a worker. Use `shop goals draft risk public <fee>` on a materials or purchased-stock draft. The fee is a maximum margin per lot in the shop currency. Set it to `off` to keep future work with employees. Leave urgent or bespoke runs on employee service.

For material supply use the standard authorise, reserve, purchase, release and direct workshop delivery plan. Check both the shortage of finished goods and the absence of the required input. For purchased stock use the native supplier rule and a destination line with walk-in buying disabled. Counted public restocks default to one article at a time. With commercial contracting enabled, a configured count batch permits several articles on one order. Weighed orders use the shortfall up to the configured batch. Avoid automatic reordering on the receiving line.

A positive supplier quote plus the fee must fit the approved ceiling. The fee shrinks to fit. No margin, no exact cash settlement or insufficient working funds means no public offer. Fund the employment ledger separately from counter cash. Check the till sweep can move receipts back to working funds before stock runs out.

The player supplies one owned lot at the shopfront. Delivery uses the actual item and moves it to the workshop or onto sale stock. A claimed workshop input protects one place in the corresponding finished goods buyback limit. Shared commodity bins defer competing material goals. Staff resume the same task after release or timeout, with an outstanding-need check before spending. A public sale is final, and an independent supplier bears the cost of any goods they keep.

Before committing funds, check that the supplier has a complete, undamaged lot. If a paid delivery stops, inspect the receiving counter, the goal's merchandise and its original storage location. A stockroom assigned to a different business or an input line changed to retail stock needs review before the handover can proceed. Restore the agreed destination or reconcile the original commission before ordering again.

### Bulk procurement

For `buystock` and `buyinputs` use `below <target> batch <lot> reorder <threshold> from <supplier> max <amount>`. A batch can be a count or weight. The reorder point must leave room for the entire batch. For example, a target of 15 kg with a 5 kg lot and 10 kg reorder point waits until stock is at or below 10 kg and orders 5 kg. Omitting the point keeps the original shortfall behaviour. Check storage, transport, available hands and working capital for the whole trip. Existing task plans keep their original amounts.

For workshop input plans, set the trigger on the stored material and the actual batch weight on the purchase step. Keep the maker's minimum at the amount consumed by one craft. A maker with sufficient inputs can continue while someone replenishes the reserve. Shared bins still have one incoming purchase at a time. The approval, purchase and reserve ceilings must cover the larger lot and any fee.

See [commercial contracts](../Builder%20Guides/Commercial_Contracts_Builder_Guide.md) for account funding, standing priority and the rules after the buyer has paid.
