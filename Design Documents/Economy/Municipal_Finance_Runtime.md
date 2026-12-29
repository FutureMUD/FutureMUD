# Municipal finance

The optional municipal finance service funds a charter's institutional accounts, paid appointments and civic orders. It runs in the economic zone's calendar and currency. An unconfigured charter retains the ordinary clan payroll and banking behaviour.

## Configuration

The charter's `Finance` object is persisted with the municipality in the civil register. IDs refer to existing clans, accounts and appointments. The three accounts must be distinct, active, owned by their respective clans, in the charter currency and at the same bank. They must have no outstanding monthly fees or interest. Municipal accounts do not accrue normal account fees or interest. Configure a fee-free withdrawal type. The service refuses to commission if the opening balances after the commissioning transfer do not cover the protected balances.

Amounts are integral base currency units. The following is an illustrative fragment for a charter whose institutional clans are 101, 102 and 103. Replace all IDs and amounts with those of the world being configured.

```json
{
  "Enabled": true,
  "LordshipAccountId": 201,
  "CivicAccountId": 202,
  "CourtAccountId": 203,
  "CommissionTransfer": 1000,
  "VirtualTaxableTurnover": 100000,
  "VirtualTaxRate": 0.05,
  "ReserveMonths": 3,
  "ReserveTransferCap": 500,
  "LevyCap": 500,
  "WarrantAppointmentId": 301,
  "CustodianDutyKey": "Treasury",
  "BudgetExecutorAppointmentIds": [302, 303],
  "ProtectedBalances": { "101": 2000, "102": 3000, "103": 1500 },
  "PayDay": 1,
  "PayHour": 9,
  "Rates": [
    { "ClanId": 101, "AppointmentId": 304, "MonthlyAmount": 100, "Slots": 1 },
    { "ClanId": 102, "AppointmentId": 305, "MonthlyAmount": 80, "Slots": 2 }
  ],
  "OrderCaps": { "market": 100, "provision": 200, "works": 300, "errand": 100 }
}
```

The charter's `RetainerIds` identifies the NPCs supported in kind. They do not accrue cash backpay. A paid appointment is available to PCs up to its configured number of slots. Unlisted appointments remain unpaid. Use the normal charter setup and appointment workflows to populate the charter and designate staff.

## Accounts and reviews

The first successful pulse moves the commissioning grant from the Lordship account to the Court account and records the commission once. The grant is a transfer of existing funds. It is not repeated after restart. Protected balances reserve existing funds against discretionary transfers. Actual payroll and civic orders may use the accounts. Outstanding salary, claims and pending orders remain committed.

On the configured monthly payday, the service reviews real tax receipts and allocates available revenue to current shortfalls. It then assesses tax on the configured offstage turnover only for the remaining shortfall. The monthly ceiling is turnover multiplied by the rate, less measured real tax and tax already assessed. A levy shares that ceiling and also has its own cap. The service does not create money for vacant posts. Missed reviews are not backfilled as separate monthly assessments.

The real tax measure includes shop, hotel, salary withholding and lending tax credits in the zone's virtual cash ledger. Commissioning starts the watermark at the current ledger entry. Tax credits are registered when posted, so their amounts survive ledger detail retention. A receiver can receipt new entries without moving money. The next review or a funded appointment can allocate the held tax. Each transfer is recorded in the bank and virtual cash ledgers.

A paid PC appointment reserves its configured number of calendar months. Earnings are prorated by calendar time and booked at the monthly boundary, on departure or at term end. A departed holder can collect earned pay at the public desk. Death freezes earnings and transfers uncollected pay into the appropriate estate during finalisation. Failed settlement leaves the credit available for retry. Opening a funded term may use unallocated real tax or unused monthly offstage tax headroom. It fails when the term cannot be funded.

## Orders and warrants

Civic orders reserve an exact amount against their category's monthly allocation and the civic account. An independent verifier settles a completed order. Cancellation releases a pending reservation. A settled order cannot be paid again. Supplier purchases debit the civic treasury and credit the named shop before the shop releases stock. An interrupted handover retains its paid receipt for staff reconciliation.

A passed council motion can authorise a single exact warrant. The treasury custodian executes reserve transfers and levies. The custodian, council chair or deputy can execute a budget transfer between order lines. An appointed NPC custodian on duty at the designated station automatically attempts all three kinds of passed warrants in motion order. They use the same authorisation, period, balance and receipt checks as a player. A warrant that cannot be funded can be retried during its period. Older expired approvals cannot block a new motion for the same amount. Transfers cannot exceed uncommitted source funds or the configured cap. Budget transfers move unspent allocation between purchase lines without increasing the total. The separate errand fee allocation cannot be moved into or out of a purchase line. A levy requires an actual shortfall and uses the remaining tax ceiling. Warrants expire at the end of the period in which they passed.

## Commands

- `municipal finance status` shows balances, commitments, protected balances, order allocations and recent warrants.
- `municipal finance tax` shows the current period's tax and transfer totals.
- `municipal finance claim` collects the actor's earned credits at the public desk.
- `municipal finance budget <source line>:<target line>:<base units>` executes a passed budget motion.
- `municipal finance reserve <source clan>:<target clan>:<base units>` executes a passed reserve motion.
- `municipal finance levy <target clan>:<base units>` executes a passed levy motion.

The warrant reference must match the passed motion exactly. Ordinary bank withdrawals, account ownership changes, closure and fees cannot bypass the municipal treasury controls. A deposit or incoming auction payment can still credit an account.

## Verification

Exercise commissioning twice and across restart, including an invalid opening balance. Check the review with real receipts, no receipts, exhausted headroom and an idle town. Appoint and dismiss a PC midperiod, collect the prorated balance twice, and finalise an estate with an outstanding claim. Check the in-kind NPC roll for backpay. Test failed bank settlement, a repeated supplier reference, an interrupted handover and a cancelled reservation. Pass and execute each warrant once, attempt an expired warrant, and confirm that a budget transfer cannot spend an already reserved allocation. Check ordinary bank commands against all three treasuries and verify incoming deposits still work.
