# Workshop equipment, transport, repair and sole proprietors

A business can now order counted items and weighed goods and deliver them into a shop or stall. The [builder guide](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#order-goods-by-weight) covers setup. Reusable items have a separate register and optional maintenance goals. The sections on transport and paid repair orders describe future work.

## A proprietor who does the work

**Available now.** Give one NPC an active proprietor contract and one Employment Worker AI. Enable tasking. Include `CanManageEmploymentHost` to evaluate configured manager goals, `CanPurchaseCommodities` to buy and `CanDeliverItems` to carry and stock goods. Add the craft capability and real trade knowledge, skills and tools if that person is also the maker. A manager can use the same arrangement. Do not assign a second contract or a second AI just to make the worker eligible for their own tasks.

The existing goal board supplies priorities, conditions and evaluation cadence. The dispatcher checks eligibility for each step. For a purchaser, grant the necessary stock, delivery and purchase powers. Goal authoring and task assignment have their own permissions. Provide a funded business ledger or account, reachable rooms, keys and free hands. Eligibility to manage does not override these checks. An AI without the management capability can still do eligible work generated elsewhere.

Start with a single approved product and a stock target. Verify a shortage creates one task, the owner takes it, the goods reach the intended destination, and an adequate supply stops further orders. Disable management to check that a worker cannot initiate a new goal evaluation solely by virtue of their title. Check the owner's other obligations, especially a service counter that needs someone physically present.

An owner does not independently invent merchandise, recipes, suppliers, business strategy or opening hours. If a business later needs a rule about leaving the counter, add a configurable availability condition, such as a permitted errands period or a minimum number of staff remaining. Keep manager approval for new employment. The evidence so far does not justify a new proprietor AI.

## Maintain reusable equipment

**Register and custody.** Any employment host can use [equipment requirements and sign-out](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#keep-a-workshop-supplied-with-tools). An unused register has no work or cost. Continue to use ordinary input targets for expendable materials. For equipment, one persistent item ID can satisfy one requirement across all hosts. Register each physical item separately. Keep customer goods, stock for sale, conjured items and stacks outside the register.

The working quantity and spare quantity set the total to keep. A smith with three tongs, one being serviced and two ready still owns the intended three. A second user can take a ready pair while the first is being serviced. Each record carries the custodian, task, last known home or work room, inspection readings, loan and loss timing, service count and most recent successful service. The employment register records actions. A manager can inspect during service without moving the initial condition used to measure the result.

| Observation | Action |
| --- | --- |
| Item at home and serviceable | Available to issue or reserve for work. |
| Issued to an employee or reserved for work | Exclude it from other workers' selections. An overdue loan prompts a recall. |
| Left in a permitted workroom | Recover it and put it in its registered room or bin. |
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
