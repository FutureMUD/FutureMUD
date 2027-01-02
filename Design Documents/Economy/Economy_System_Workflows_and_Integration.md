# FutureMUD Economy System: Workflows and Integration

`builderrefs banktype <id|name>` reports loaded accounts using an account type; `builderrefs prog <id|name>` includes concrete bank account closing progs among its stated providers. These partial reports do not enable account-type deletion or replace account/transaction lifecycle checks. Bank/property/auction helper `capabilities` now reports actual supported operations, and helper lists accept page/limit/count/sort/CSV output options. See the [shared builder guide](../Builder%20Guides/Generic_Editable_Item_Builder_Workflows.md).

## Filing and reviewing sales tax returns

Use independent player characters to test the controls. Staff have broader access.

1. At the public filing counter an administrator uses `revenue setup <zone> <skill> 7 14 6` to set the accounting skill, filing window in game days, payment deadline in game days and review period in calendar months. The payment deadline is an arrears marker. An assessed amount is immediately payable, including by enabled autopay.
2. At each office, use `revenue post <zone> <appointment> <role>`. Choose an appointment of the zone's controlling clan. Use `register` to read filings, `audit` to examine, query and inspect with consent, `inspect` to inspect without consent and compare buyer evidence, `assess` to decide ordinary assessments or `senior` for all duties. Roles are checked at the office, except during visits. Use `none` to remove a post.
3. Use `revenue enrol <zone> <shop> standard` or `senior` for a permanent business using the zone currency. Senior review restricts decisions on that firm's returns. Check `revenue policy <zone>`. Use `off` to suspend participation. Already accrued sales still go through close.
4. At the counter the proprietor can `shop return grant <employee> books|sign|both|none`. Delegation depends on the active contract. A signatory can `shop return mode next` to take personal responsibility for the upcoming close, `manual` for continuing control, or `standing` for automatic honest filing. The default is standing. A missed personal filing is assessed automatically from the original books.
5. Use `shop returns` and `shop return show <id>`. Compare `shop return books <id> [page]` with `shop return schedule <id> [page] [version]`. Use `prepare`, then `sign` at the business. A current signatory uses `shop return file <id>` at the filing room. A grant to keep the books alone cannot bind the business. A manager can pay with `shop paytax all`. Before the deadline a new prepared and signed version can correct a filing that has not already been decided.
6. The draft permits an `allowance` for an additional amount of duty claimed back. Give a reason. Use `remove` for a mistaken claim. A trained bookkeeper may `omit` a sale, `classify` a taxed sale as exempt or rework a supporting `copy`. A copy alone does not change duty. Use `restore` to recover the original sale. None of these actions edits a sale or issues a real refund.
7. At the civic office use `revenue returns`, `overdue`, `show`, `history`, `schedule` and `examine`. A desk examiner can `revenue request <id> books`. The business may `shop return disclose <id> yes` or withdraw consent with `no`. Use `revenue inspect <id>` at the seller and `revenue compare <id> <sale>` at a purchasing business with an independent commercial advance counterfoil.
8. Use `revenue query <id> <reason>` to request a revision. Use `revenue accept <id> <reason>` for the latest submission or `revenue assess <id> "<total duty>" <reason>` to make an explicit decision. Give the full revised amount, including `0` to waive it. After inspection, `books` uses the recorded figure. An increase above the filed sum needs an inspection of that version. Officials cannot decide their own business. The review deadline ends ordinary amendments and reassessments. It does not forgive unpaid taxes.

See `shop return help` and `help revenue` for the command lists.

## Employee purchase advances

1. At the permanent shop the proprietor or administrator uses `advance setup "<limit>" <skill> manual` or `standing`. Choose an exact coin amount. Standing authorises all current shop employees to `advance draw <purpose>` for the full limit for seven game days. A manager can instead `advance issue <employee> "<amount>" <days> <purpose>` for 1–90 days. The employee uses `advance collect <id>`. An uncollected offer can be cancelled. `advance off` stops new payouts.
2. After shopping, use `advance purchases <id>`. At the employer attach a sale with `advance receipt <id> <sale>` or declare an unsupported expense with `advance expense <id> "<amount>" <details>`. Deliver the goods separately. Use `advance show <id>`, `advance return <id> "<amount>"` and `advance submit <id>`. Leaving employment or passing the due date does not clear the balance.
3. Use `amend` to correct a declaration, `void` to withdraw it visibly, and `restore` to recover the supplier version. `alter` changes the presented slip and amount. `conceal` suppresses an entry. Neither erases the journal. See `help advance` for argument order.
4. Management may `advance assign <id> <employee>` for independent review. Examine with `advance audit <id>` at the employer and `advance verify <id> <line>` at the supplier. Management uses `advance query <id> <reason>` for corrections or `advance accept <id> <reason>` for final settlement. No one decides their own statement. Retain the number for `advance history <id>` after closure.

## Reporting a disputed account

Use the [court setup guide](../Builder%20Guides/Justice_System_Builder_Guide.md#enable-financial-complaints) first. Keep the complaint receipt, the advance or return number and any eventual crime number separate.

1. Report a concern at the desk with `casefile complaint <statement>`. At a municipal counter the usual clerk takes the complaint. Use `casefile refer <receipt>` to refer an oral complaint or attach a record to begin an investigation.
2. For an advance, use `casefile attach <receipt> advance <id> [version]`. A manager or authorised auditor can attach `till <id>` to document payment. After checking a slip at its supplier, attach `verification <id> <line> [version]`. A borrower can provide their own statement even after dismissal.
3. At the appropriate revenue post, an independent examiner, assessor, inspector or senior officer can `revenue refer <id> <grounds>`. This forwards a personal filing and its recorded findings. Standing and default assessments cannot be referred this way. A registered reader has no referral power. Use `casefile attach <receipt> return <id> [version] [sale]`, `assessment <id> [version]`, `inspection <id> [version]` or `comparison <id> <sale> [version]` for additional exhibits you are authorised to provide.
4. Use `casefile list` and `casefile show <receipt> [exhibit]`. A complainant may `casefile settle <receipt> <reason>` before charge. An independent investigator may `casefile decline <receipt> <reason>`. The record retains the decision. Pay separately with `advance return <id> "<sum>"` on an open advance or `advance repay <id> "<sum>"` after acceptance or a final order.
5. After charge the defence can inspect exhibits, `casefile challenge <receipt> <exhibit> <explanation>` and attach contrary records while evidence remains open. Use the normal court process to answer, appoint counsel and appeal. Reassess duty with the revenue commands whether the court convicts or acquits.

## Money flows and settlement records

If a loan diagnostic names a missing zone, currency or lender, check the stored contract against that record before retrying the operation. A missing reference does not authorise a replacement lender or a currency conversion.

The following traces identify which questions an operator can answer today. The accounting boundary is the completed payment. A quote, a reservation, an assessment, an escrow liability and a completed remittance can all refer to the same coins.

| Payment | Custody and domain evidence | Economic reporting and tax treatment |
| --- | --- | --- |
| Physical or virtual shop sale | Customer pays gross, shop records pretax sale and tax, jurisdiction accrues a shop liability. A virtual shopper supplies its trip budget without a persistent customer purse. | Retail consideration counts as exchange. The tax collected at sale and the merchant's later remittance are different movements. The zone's held balance increases on remittance. |
| Restaurant and hotel | A restaurant tracks order payments, recognition and refunds. A hotel collects rent, security and rental tax, records the guest's claim and remits hotel tax separately. | A refund of recognised restaurant revenue reverses net sales and the allocated tax. For a coin-aligned order the tax share is rounded cumulatively, so multiple partial coin refunds reverse exactly the original tax on a full refund. The first refund receipt records the tax unit in its reference. An older first refund without that marker keeps proportional allocation for the rest of the order. Gross turnover for a gross-based shop tax still counts the original sale. Hotel exchange uses the room charge. Deposit and tax movements have separate records. An optional hotel profit policy assesses earned room rent less eligible paid expenses at financial close. |
| Bank deposit, transfer and withdrawal | A deposit turns coin into a customer claim and backing reserves. A same-bank transfer changes liabilities. An interbank transfer also debits payer reserves and credits receiving reserves at the agreed rate. Fees affect the customer's account. | Bank statements reconcile individual debits, credits and fees. A cross-currency transfer records the two native amounts, applied rate and fees. Copy its ForeignExchangeTransfer reference from the journal to see both legs. Cross-zone reports count each local leg, while world movement counts principal once. |
| Loans, auctions and estates | A loan separates principal, interest, security and recoveries. Auctions hold bids, settle proceeds and owe refunds. A probate distribution can change ownership without a cash sale. | Loan principal is a balance-sheet transfer. The zone can tax realised lending interest. A successful auction sale and a bidder refund serve different reporting purposes. An inherited house changes wealth without generating sale consideration. |
| Bail | For both payers, check physical remand, absence of existing bail and at least one charge supporting remand. All such charges must allow bail. Omit summonses from both the eligibility check and the amount. A voluntary return creates a refund claim and debits the authority before paying it. A cash denomination problem or empty treasury leaves the saved claim collectible at the prison desk. | The authority’s ledger records receipts and paid refunds. Case and refund references connect the receipt, liability and payout. Forfeiture releases the authority's obligation without bringing new cash into its treasury. |
| Payroll | Legacy jobs, employment hosts, projects and clan paydays have different funding and claim points. | PC income measures settled or collected job, project and clan pay. An advertised wage or an adjustment to backpay is insufficient. Zones can enable withholding for job salaries and employment-host wages. Independently funded project claims and clan backpay retain their own collection rules. |

### Table game stakes

[Licensed card and dice games](../Items/Playing_Cards_Proposal.md#playing-for-coin) use player-funded pots. `TableGameLicences` identifies the room, surface, published rules and revision, currency, cap, invitation requirement, eligibility prog and keeper. The keeper is a display name and receives no commission. Funding requires everyone to confirm their maximum for that hand. An NPC's rolling exposure is checked against its own wager rows.

The serialized layout and each tendered pile are compared with their saved state. [WagerWrite](../../MudSharpCore/GameItems/Cards/WagerWrite.cs) debits the held coins and creates one `TableGameWagers` row per seat in the same transaction as the deal. Each subsequent decision updates the committed amount. Settlement records all returns with the result. Guest awards plus any earned house fees equal the total reserved. Until collection, each outstanding return is owed to the character. `game collect` credits a held pile with a receipt in one transaction. Unavailable grip or carrying capacity leaves the claim outstanding. A confirmed receipt prevents a second payment.

An optional [private table](../Items/Playing_Cards_Proposal.md#configuring-a-private-game) uses a versioned `GamingOperations` record. A circle keeper stakes personal coin as a player. A professional keeper supervises from outside the seats. The wager's `LicenceId` is null for both unlicensed paths. Each newly funded hand writes a `GamingRounds` receipt with the original equipment, place, rules, time and terms. It records the licence or the operation version, accountable keeper, law and authority. Older licensed saves keep their positive licence ID. The same transaction stores [direct observations](Law_System_Runtime.md#gaming-complaints) before any public funding notice. Failed funding leaves no receipt, statement or debit. A report cannot alter an award.

For reconciliation count held coin plus reserves from open rounds plus uncollected positive awards from closed rounds. Committed stakes are already part of the reserves. Use [audit and orphan recovery](../Items/Playing_Cards_Proposal.md#recovery-and-custody) if equipment is destroyed. Withdrawal of permission for future games leaves existing funded rounds and collection rights intact.

### Professional house fees

The [house quote](../Items/Playing_Cards_Proposal.md#running-a-professional-house) pins the keeper, site revision, shift, supported employer payee, currency and per-player fee. Funding repeats the checks against the current operation and [watch](Facility_Security.md) before debiting. The fee stays in the reserve while play continues. It cannot be spent on wages until earned.

Settlement writes `GamingRounds.HouseEarnings`, the guest awards and any employer credit in one transaction. A null value on a house round means unsettled. Zero records a completed refund, including orphan recovery. A positive amount credits the original beneficiary using [VirtualCashLedger](../../MudSharpCore/Economy/VirtualCashLedger.cs). The round key identifies the receipt. Include earned house credits when reconciling a professional game. Changing the current operator or restarting cannot transfer or repeat that credit.

### Hosting fees

A [gaming venue](../Items/Playing_Cards_Proposal.md#gaming-establishments) links actual furniture and available games to a keeper, a calendar and optionally a shop and regular Job. Its licence still controls the exact round. A host can introduce a guest and explain terms without occupying a betting seat.

[GamingDuty](../../MudSharpCore/GameItems/Cards/GamingWork.cs) authorises a PC through their active Job on the configured listing, or an NPC through an active, on-duty contract at the configured shop. An introductory PC lesson is the sole exception. Work grants no payroll role, keys, till authority, betting money or clan membership. A Job with zero periodic pay can advertise the separate fee. Ordinary payroll and contract pay keep their own schedules.

For a PC booking, subtract existing employment task reservations from the shop's virtual balance before promising exact change. Under a serializable transaction, `GamingBookings` and the shop debit share the booking key. Unique slot, introductory and active host keys enforce the limits. An NPC duty has no fee or paid slot. Unfinished work expires at the close of its window or when the associated employment ends. Cancellation or expiry returns the debit and releases the keys. Staff may release an unfinished booking without closing a game.

[Hand evidence](../../MudSharpCore/GameItems/Cards/GamingWork.Hands.cs) records the checked round, host and distinct guest. A changed line-up, changed price, timeout or loss of the physical game cancels the check. A PC can check a fresh hand on the same booking. A requested NPC is free to take another assignment. The decision that settles the hand writes its evidence alongside the saved layout. Closing witnessed work converts the reservation to an earned fee. Collection credits a physical pile and writes its unique receipt together. For reconciliation, count the shop balance plus active reservations plus earned uncollected fees plus coin delivered to workers. Link each shop debit and release by its booking reference. Exclude these amounts from player stakes and from periodic wage calculations.

### Arena wagers

Arena wagers use the venue's currency and require a stake that can be refunded in change. A configured Betting room restricts new wagers at that venue. A player can cancel a wager before Live and can collect a deferred claim away from the counter. The event keeps its betting model if staff later change the template. See [arena wagers and cancellation](../Builder%20Guides/Combat_and_Arenas_Builder_Guide.md#wagers-and-a-cancelled-fixture).

### Currency issuance and retirement

Staff can run `economy issuance` to see issued, retired and net amounts for each native currency over the last seven real days. Use `days <1–365>`, `zone "<name>"`, `account <id>` or `prog <id>` to narrow the report. The account identifies the responsible account across its staff characters. The prog identifies the function's immediate caller, including a reward helper invoked by a quest. Stored IDs remain useful when the name changes or the object disappears.

| Operation | Amount and attribution |
| --- | --- |
| Starting role allowance | Face value actually delivered from the approved entitlement, attributed to its recipient character. Pending amounts are outside the money supply. |
| Staff `loadcurrency` | Face value of the coins created, attributed to the staff account. |
| Prog `loadcurrency`, `loadcoins`, `givecurrency` | Face value created, attributed to the executing FutureProg. A numeric reward in `givecurrency`, including a literal, is expressed in base currency units. A pile created without a destination may have no economic zone. |
| Prog `takecurrency` or `deleteitem` | Value taken less change actually returned, or value of currency destroyed with the item. |
| Staff `purge` or player/staff `junk` | Value of the piles actually destroyed. Junk hooks and confirmations run before destruction is counted. The acting account identifies the junk operation. An accountless character uses its character ID. |
| Virtual shopper | The completed sale and checkout tax both carry the source flag. The shopper and shop identify the parties. An unspent budget has no effect. |

Adding `details` shows up to 50 saved entries. Repeat the same command with the displayed `before <id>` cursor to continue. `economy journal [zone "<name>"]` also includes ordinary settlements for the last seven real days. Use the reference type and ID printed on a row with `economy settlement <type> <id>` to retrieve the linked entries, including older ones. Transfers between holders, combining coin piles and making change move existing money. A snapshot also contains kinds of money, such as outstanding bank deposits, whose changes need their own explanation.

### Following a settlement

- **Conveyancing.** Follow a sale order or title-transfer reference to its consideration and ownership distributions. The distributions explain how that principal was split. An inheritance without consideration has a zero-value title entry. A lease reference groups signing, prepaid rent, bond, interval charges and repayments over that lease. Applying an advance recognises rent for exchange reporting with no second cash movement.
- **Rent after a restart.** For an annual lease signed on 19 January with two periods prepaid, the balance remains two periods through signing day. The following 19 January, at the agreed time, one period comes off the balance. A restart later that day leaves the remaining period intact. Check the lease reference for a single rent accrual.
- **Justice.** Fines and bail posted identify the crime. A saved refund claim records the authority's obligation until the desk pays it. Forfeiture of bail already held is an informational entry. For a lawyer fee, look up `LegalClient <character-id>` and match the jurisdiction and payment time. Hiring counsel identifies the client even outside a particular crime.
- **Banking.** A payment of 24 pennies for 48 shells records both quantities at an applied rate of two. The originating and receiving banks retain their own statement amounts and fees. Each port can measure movement in its currency. The receipt is excluded from the world principal count.
- **Taxes.** The two new policies require explicit creation by a zone builder. Salary withholding splits the employer's gross cost between net pay and the jurisdiction. Hotel profit assessment increases the hotel's outstanding tax at close. A later remittance transfers cash to the jurisdiction. Conveyance duty and taxes on private rental income remain policy options for a future change.

Zone builders can use `incometax add <name> salarywithholding` and `hotelprofittax add <name> hotelnetprofit` in the zone editor. The salary rule starts at zero and applies to job and employment-host payments in the zone currency. Bank settlement keeps the decimal assessment. Cash collection reduces the deduction if the mint cannot deliver the net wage exactly. The payable retains gross, net and withheld amounts. Period totals include withholding receipts. Clan payroll and independent project payables have separate settlement paths.

The hotel rule applies from its saved effective date, initially the scheduled beginning of the next fiscal period. Each property carries a small XML balance of earned room rent, the active stays' recognition watermarks and the last period assessed. A closed stay drops its watermark. Removing the last policy active in the current period clears unassessed earnings and watermarks. Previously assessed tax remains payable. Surrendering a hotel's licence leaves its earned revenue eligible for the closing assessment. A licensed hotel deducts paid supplier expenses recorded by `roomrent expense` during the assessed period. A grouped ledger query totals expenses for the participating hotels. Period close assesses positive profit, and `roomrent taxes` remits it alongside room tax. A default world has neither optional policy.

### Persistence, recovery and capacity

To reconcile a shop across fiscal close, compare the shop's taxable transactions with its closed-period report. Use the transaction's stored UTC second at the cutoff. Compare remittances separately with the shop's outstanding tax and the zone's held revenue. Close carries the existing sales-tax liability forward and records the assessment in the report. If a close was interrupted, check the current period and the committed reports after restart. The open period can be closed normally once the database is available.

The engine appends to `EconomicActivityRecords` using the established currency, zone, financial period, participant and reference fields. UTC and row ID give detail pages a stable order even when entries share a timestamp. Aggregation and filtering run in MySQL. The game resolves display names only on the page being shown. A saved deployment timestamp identifies the start of issuance coverage. Existing worlds retain their historical activity with its original classifications.

The settlement joins an existing EF transaction when one is active. Rolling it back rolls back its journal entries. Ordinary item operations use the game's deferred save manager. The issuance report reads committed rows, so a recently loaded pile may take a save cycle to appear. An abrupt stop between item persistence and activity persistence can leave an unmatched item or entry. The engine cannot reconstruct that missing history from a balance snapshot. A repeat flush after a successful save does not duplicate rows.

Five warm query runs on a disposable MySQL 8.0 instance gave the following median wall times. The 100,000-row fixture covered about 18 days and the million-row fixture 180 days. Both included a frequently invoked prog. These figures describe the fixture and are useful for comparing index choices on the same data.

| Rows and indexes | Seven-day totals | Busy prog, first page | Busy prog, second page | Selective prog totals |
| --- | ---: | ---: | ---: | ---: |
| 100,000, original | 55.81 ms | 1.61 ms | 2.04 ms | 56.90 ms |
| 1,000,000, original | 32.77 ms | 1.71 ms | 1.87 ms | 27.20 ms |
| 1,000,000, with reference index | 33.07 ms | 0.66 ms | 0.65 ms | 0.55 ms |

The composite index on reference type, reference ID, UTC and row ID reduced the selective query's estimate from 77,708 candidates to 30. At one million rows the InnoDB table and indexes used about 363 MB combined. The new index accounted for about 46 MB. Two C# runs queued 1,000 events in 3–6 ms and drained the save manager to MySQL in 155–303 ms. Pending rows use a hash set for removal on ID registration. These measurements describe the detailed journal. Summary size depends on the number of active zones, currencies, transaction categories and statement owners per period.

### Administrator transaction investigations

`economy search` reads four books in a single repeatable-read database snapshot. Each typed subject must appear in a recorded role on the receipt. `with` intersects two subjects on that same row. Journal roles include source, destination, reference, zone and financial period. Shop roles include shop, the character supplied to the transaction and merchandise. Virtual cash records owner, actor, counterparty, linked bank account and reference. Bank postings identify their account and, for new postings, the owner at booking. The owner may later change. Joining an old posting to present-day ownership would change its meaning.

The game and the Discord bridge admit at most one search per account and two searches per world. A busy request returns immediately. Accepted searches resolve names and run SQL on private worker connections. The heartbeat only collects finished work. Connections allow three seconds to open and each SQL command allows five seconds. A search still running at the 30-second heartbeat deadline returns a timeout privately. Its slot becomes available when the worker exits. Discord waits up to 45 seconds for the engine reply. Receipt queries use the subject's recorded roles and bounded UTC range. On a 100,000-row MySQL journal, an activity grouping for one character read 100 source and 84 destination index entries, with no reference matches. The database grouped the 184 matching receipts. Equivalent character searches on 100,000 postings per statement book used the bank owner-at-booking index, the shop third-party index and an index merge across recorded virtual-cash roles. The cost of a group still depends on how many receipts the selected subject has.

Name resolution uses nonunique indexes on the character name, account name, clan name and alias, and prog function name. Account and character names can contain up to 4,000 characters. InnoDB indexes their first 191 characters and checks equality against the full value. In a 10,000-clan lookup, MySQL went from reading the entire clan table to finding a single candidate through the name and alias indexes.

A detail page merges bounded per-book queries by UTC timestamp, book and local receipt ID. Its cursor remains usable when the previous page's final receipt has expired. Grouped queries compute counts, absolute recorded amounts and shop tax in the database before applying the display limit. A payment can appear in several books. All groups preserve book and currency, and a counterparty group requires an identifiable opposite party. Archived searches use attributed daily issuance and the owner totals of complete statement buckets. Categories and overall statement rows cannot both contribute to the same sum.

### Automated retention

The [engine maintenance service](../Core/Server_Maintenance.md) runs the `economy` task independently of snapshot collection. Each pass uses a separate database session and one bounded transaction for each of five queues covering the journal, snapshots, bank statements, shop statements and virtual cash. A locked queue row serialises workers. Each transaction records the summary, source removal and successful check together. A rollback leaves the input eligible for retry. Late receipts enter the same summary when eligible. Unfinished hospital donor payment receipts stay available to recovery.

The built-in schedule checks each minute while busy and hourly when caught up. A change in retention policy wakes that schedule. An explicit founder schedule follows its configured interval, including a decision to disable automatic runs. Use `economy config` for the five queue checks and retention horizons. Use `maintenance show economy`, `maintenance history economy` and `maintenance run economy` for timing, recent results and a manual pass. For an initial catch-up, use `maintenance backlog economy` and confirm. It checks all five queues until they are quiet, a limit is reached or a pass fails. A partial result identifies queue failures. An exception while refreshing live caches after commit pauses automatic runs for investigation.

The default `EconomyHistoryRetention` setting is `90 2 10`. The first number retains detailed receipts for 90 real days, the second retains daily totals up to two real years from the original event, and the third retains monthly totals up to ten real years. Use `forever` in the third position for permanent monthly totals. Cutoffs use UTC. Only complete months move beyond the daily tier or expire. Changing a horizon affects future work; increasing a horizon cannot reconstruct details already removed.

- Journal totals retain recorded native amounts, recorded global values, event counts and movement classifications. Daily issuance keeps the responsible admin account or FutureProg. Monthly totals drop that attribution. The current fiscal period and live game-calendar windows can keep the daily breakdown they require.
- Snapshot history retains observed closing, low and high values for each reporting series. A reserve balance is an observation. Movement and income snapshots each cover a trailing window. Historical summaries preserve observed values, without adding overlapping windows. A gap in collection remains a gap. The latest capture and the latest scheduled capture retain their headers for restart scheduling.
- Bank statements and virtual funds preserve credits, debits and balance boundaries. Shops retain activity categories, net activity and taxes by booking currency. A historical shop ledger includes whole UTC buckets inside the requested fiscal period and identifies partial coverage at the edges. The saved assessed period-close result has a separate lifetime. Rows used by an unclosed financial period stay available to its calculation. Current holdings, loan servicing records, property title and outstanding obligations have their own persistence.
- Historical bank postings which predate real-time booking stamps have no trustworthy real date. Their retention starts at adoption and their statement identifies their date as unknown. The full adoption timestamp determines eligibility. All batches reuse one whole-second legacy summary period. If stored periods conflict with adoption, inspect the bank queue and existing summaries before retrying. An ordinary statement with a recorded booking time uses that time.

Maintenance reduces retained rows and allows InnoDB to reuse space. The on-disk high-water mark can exceed the size of the active data. No automatic database rebuild runs during gameplay.

The builder-facing worked reconciliation and monitoring commands are in [Economic foundations](../Builder%20Guides/Economic_Foundations_Builder_Guide.md#read-the-ports-economy).

### Opt-in business history

The [maintenance catalogue](../Core/Server_Maintenance.md#retention-settings-and-consequences) gives founders separate real-day policies for `shopperlogs`, `auctions`, `restaurants` and `hospitals`. All four start off. Changing `economy config retention` affects the accounting queues only. For example, use `maintenance retain restaurants 270`, confirm it, then use `maintenance preview restaurants` to review the bills and refunds at stake. A manual run is destructive even while scheduling is off.

Consult the estate markers and current lots together before relisting. A deleted restaurant order can no longer be refunded. The hospital pass may retire a completed booking's private employment task with the request. Inquiries requiring an individual order, treatment record, task approval or auction price need to finish before expiry. Ledger history, physical goods and debt settlement continue under their own rules.

## Scope

When quoting a purchase use `TotalPrice` and `IncludedTax` for the requested quantity. For commodities use the weight quote for the actual mass. Multiplying a displayed unit quote can miss coin rounding and the line-level `minimum`, `increment` and `threshold` options on VAT and flat sales taxes. A shop's tax payment settles its existing balance without applying those rules a second time.

The [Economic foundations builder guide](../Builder%20Guides/Economic_Foundations_Builder_Guide.md) walks through minting coins, writing display patterns, establishing a fiscal jurisdiction and settling a foreign invoice. Both `currency new` and `currency edit new` create a mint. In the economic zone editor, use `salestax add <name> <type>`, `profittax add <name> <type>` or `hoteltax add <name> <type>`. For VAT and flat sales tax the `tag` option exempts merchandise bearing a selected tag.

This document explains how builders and engine contributors work with the current economy system in practice.

It is written for a mixed audience:

- builders and admins who need to stand up or tune an economy
- contributors who need to add new economy features without bypassing existing patterns

Where guidance is based directly on current command and runtime behavior, it is presented as verified current state. Where guidance describes the safest extension path for future work, it is presented as inferred implementation guidance.

## Offering and using loans

An administrator sets `LoansEnabled` to true with `editstaticconfig LoansEnabled`. At a branch or shop counter, its manager creates a draft product, sets its policy, then publishes it. At a shared counter, qualify the creditor with `loan manage bank <id>` or `loan manage shop <id>` before the action. Substitute the ID returned by the creation command in the following example.

```text
loan manage product new "Pawn ticket" pawn
loan manage product edit 1 set interval every 1 week
loan manage product edit 1 set periods 4
loan manage product edit 1 set rate 5%
loan manage product edit 1 set minimum none
loan manage product edit 1 set recourse false
loan manage product edit 1 set coverage 1.25
loan manage product edit 1 set securedeligibility PawnbrokerAccepts
loan manage product edit 1 set securedmaximum PawnbrokerLimit
loan manage product edit 1 set automatic true
loan manage product enable 1
```

The two FutureProgs are optional. Each receives a Character followed by three Numbers in the zone's base currency units. They represent the requested advance, collateral appraisal and the borrower's existing principal with that institution, in that order. Eligibility returns Boolean. The maximum returns Number. Use `none` to clear either prog. The unsecured equivalents are `unsecuredeligibility` and `unsecuredmaximum`. Offering and accepting both require the current checks to pass, including a manager-issued offer. A missing or failing configured prog declines the application.

`maxsecured` and `maxunsecured` set each advance limit. `exposuresecured` and `exposureunsecured` set the total principal the borrower may owe the lender after taking that product. `mincollateral` sets a minimum appraised value worth accepting. Coverage of 1.25 requires collateral worth 125 for each 100 advanced. A 200 appraisal supports up to 160 before the other limits apply. On mortgages the lower of the appraisal and purchase price counts. Set `auctionhouse <id>` to recover by sale, or `auctionhouse none` to retain at the agreed appraisal. A shop can choose `funding account` for a shop-owned bank account.

Players can type `loan offers` at the counter, `loan pawn ring`, or `loan ask <product> <amount>`. A purchase mortgage begins with `loan buy "South Warehouse" with 200 crowns`. The buyer closes the approved mortgage with `property buy "South Warehouse" loan 28` at the conveyancer. `loans` lists personal references anywhere. `loan 28` shows the terms and payoff, and `loan pay 28 all` quotes a payment for confirmation. Staff issue a named offer with `loan manage offer <borrower> <product> <amount>`.

If a payment fails to save, repeat the payment quote and confirm it. If a mortgage closing fails to save, the approved offer and sale listing remain available for another attempt. A successful retry pays the sellers and registers the lien once.

A character selling without an active revenue account can collect financed sale proceeds at a conveyancer with `property proceeds withdraw <amount>`. A clan finance manager uses `property proceeds clan <name> withdraw <amount>`. A bank selling for its own account receives the proceeds in its currency reserves. A shop selling in its own currency receives them in its cash balance. Existing tenants keep their keys. The new owner of an unleased property can claim returned keys through the existing property command.

Managers can select public underwriting progs. Administrators can also assign private progs. For example, an eligibility prog can check the borrower's clan standing, while a maximum-amount prog can cap a qualifying member at 50 crowns. If that member pledges collateral worth 40 crowns under 125% coverage, the most the lender can offer is 32 crowns.

## Discord administration

The Discord economy command group calls IEconomyAnalyticsService without creating or controlling a character. Reports and manual captures require a verified Admin account; configuration changes require HighAdmin and an expiring confirmation. Reports preserve coverage dates, native currencies, configured global conversion, and real versus economic-zone MUD windows. Detailed holdings remain private and explicitly requested. See [Discord Remote Operations](../Core/Discord_Remote_Operations.md) for deployment, account binding and execution recovery.
## Working With the Economy Today
Currency piles used as authored system defaults can carry both `DefaultCurrency` and `DefaultAmount` attributes in their prototype `<Definition>`. Seed only an exactly representable positive amount. Omitting both attributes preserves the generic empty pile; supplying only one or invalid configuration fails prototype loading. Persisted piles are never replenished during load or copy, and normal pile factories add only their explicitly requested coins.

The current economy implementation is rich and only partially seed-driven. In practice, builders combine stock seed packages with admin commands, editable-item workflows, and ordinary world-building content such as cells, items, progs, and clans.

### Primary command surfaces

Employment analytics remove terminal control characters from legacy player-authored job names before reporting them. Plain names and persisted listings retain their existing meaning.

| Surface | Current responsibility |
| --- | --- |
| `EconomyModule` | currencies, coins, banks, shops, auctions, jobs, markets, market influences, market categories, market populations, shoppers, player-facing buy and sell operations |
| `PropertyModule` | property sale, lease, ownership, keys, short-term hotel room rental, and conveyancing-facing workflows |
| `ClanModule` | clan bank-account assignment, appointment budgets, clan balance-sheet review, and clan payroll history |
| `EditableItemHelperEconomy` | standardized admin creation and editing flows for property, auction houses, banks, coins, and shoppers |

### Practical implication

See the [common builder workflow](../Builder%20Guides/Generic_Editable_Item_Builder_Workflows.md) for selection, persistence, revision review and catalogue filtering. Market lists accept IDs and positive/negative keywords; `market list zone <id|name>` and `mi list market <id|name>` / `template <id|name>` narrow related records. Bank/property/auction lists reject unsupported custom filters instead of silently ignoring them.

Bank account inspection uses operational bank commands at a branch, not `bank set accounts` or `bank set account`: `bank accounts` lists accessible accounts; authorised managers can use `bank manager accounts` and `bank manager account <account>`. Bank account-type deletion remains unsupported because accounts and transaction history refer to their types. Property declared tenants currently support individual characters; clan/shop tenant addition is unsupported and reports that limitation with the individual-tenant alternative.

Clan privilege `CanDepositBankAccounts` authorises deposits into clan-owned accounts without account-management rights. It does not grant account listing, balance, transaction history, withdrawals, transfers or payment-item access. Full `CanManageBankAccounts` permission retains its existing access. Deposit receipts identify the paid amount and account alias without disclosing the balance.

Builder clone syntax includes both source and destination: `mit clone "Seasonal Supply" "Winter Supply"`, `mi clone <source> <new name>`, and `mc clone <source> <new name>`. Quote multiword source names. Bank cloning is unsupported; create a bank with `bank edit new <name> <code> <economiczone>` and configure it explicitly. Customer accounts, balances and branches are not copied.

Administrators use `property edit new <name> <economiczone> <value>` followed by one of two owner forms. Quote multiword arguments.

- `property edit new "South Warehouse" "Port District" "100 crowns" PORT:123` gives the active account's character or clan owner full title and nominates that account for same-currency revenue.
- `property edit new "South Warehouse" "Port District" "100 crowns" clan "Harbour Council"` gives the existing clan full title without a revenue account. The name, full name or alias must match exactly one non-template clan. An authorised officer can later use `property setbank "South Warehouse" PORT:123` at conveyancing.

An outright character or clan purchase rejects unsafe seller payout destinations before accepting cash or debiting a buyer account. For a positive-price title, all seller revenue accounts must be active and in the sale currency. Outstanding virtual revenue in any currency blocks ordinary title transfer until collected; the mortgage workflow retains its separate settlement route.

Use `marketpopulation` (or `mp`) for population definitions, including `marketpopulation edit <id|name>` and `marketpopulation set ...`; `market` edits the market itself. Shop account limits consume the account and quoted user separately from the currency amount: `shop account userlimit "Trade Credit" "Ada Smith" 100 crowns`. Zero retains the existing unlimited-user convention. `shop account close <account>` changes nothing until its proposal is accepted. Restaurant `credit "Trade Credit"` payment selection resolves the complete account name once, including accounts later in the catalogue.

Most economy content is authored as world data, not hard-coded content. The engine supplies the abstractions and workflows, and builders connect them to a specific world through:

- chosen currencies
- cells
- item prototypes
- clans
- FutureProgs
- market category tags
- bank accounts and payment items

Player and administrator `bank transactions` requests show the 100 most recently recorded entries for the selected account. The first request also starts demand-driven idle hydration of older records in 100-row batches; each batch yields back to the game loop and requeues only when more remain. The cap is deliberate: command output never hydrates or renders an unbounded ledger synchronously.

The current stock seeder path now covers two useful starting points:

- `CurrencySeeder` for currencies, divisions, coins, and parsing/description patterns
- `EconomySeeder` for a template economic zone shell, one market, market categories derived from `UsefulSeeder` market tags, seeded weighted combination-category examples for setting-agnostic family baskets, stock influence templates, broader era-specific populations including priestly and monastic households, and matching `SimpleShopper` records

## Minimum Viable Economy Setup
### Examining and representing goods

Follow the [commercial appraisal guide](../Builder%20Guides/Commercial_Appraisal_Builder_Guide.md) to configure the skill and reference rates, add a finish to a craft or require a particular grade on an incoming merchandise line. `appraise merchandise` uses current purchasable stock. `appraise lot` uses the local auction house's active items. Neither alters settlement or creates a bid.

Customers can declare an imitation with `sell <item> disclosed [<profile>]`. For later inspection use `appraise stock <item>` under the purchasing shop's employment permissions. Bind `AppraisalDiscoveryProg` only to an idempotent receiver that accepts the sale reference, original seller, shop, item, represented grade, actual grade and seller knowledge. A disclosed sale is ineligible. Evidence of a discrepancy alone does not establish criminal responsibility.

### Enabling and authoring Haggle

Set `HaggleTraitId` to a real skill, then opt in with `HagglingEnabled`. The dedicated `HaggleCheck` is seeded for new worlds and automatically created with a `variable` formula for existing worlds. Armageddon or another content package can bind its own trait without an engine dependency on that package. `HaggleDefaultDifficulty=Normal`, `HaggleActionDurationSeconds=20`, `HaggleWindowDurationHours=6`, `HaggleNegotiationScope=Shared`, and `HaggleMinimumSpread=0.05` are game-wide configuration. Only the global duration controls expiry.

Customers use `haggle` in Shared mode, or `haggle buy` / `haggle sell` in PerDirection mode. Buy/sell in command syntax always describe the customer's action. `haggle status` displays signed terms, next difficulty and UTC expiry. `stop` cancels before completion. Both buying and selling are blocked during a negotiation.

Proprietors/admins use `shop set haggle show`, `toggle`, `difficulty <name|default>`, `limits <sale-discount> <sale-markup> <buy-bonus> <buy-penalty>`, `exclude <merchandise-id>`, `pricing <present-employee>`, and `audit`. Limits accept nonnegative percentages; discount/penalty cannot exceed 99%, markup/bonus 1000%. Exclude and pricing commands toggle explicit IDs. Managers/proprietors/admins inherently have pricing authority; ordinary employees require an explicit grant and current employment.

Pricing-authorised employees use `haggle terms <customer> <both|buy|sell> <sale-percent> <buyback-percent> <reason>`. Shared mode requires `both`; PerDirection requires `buy` or `sell`. Both percentage arguments are always supplied; the uncovered side is ignored. Values outside the shop's corresponding limits are rejected. Replacement records issuer/reason and uses the same price effects as a skill result, preserving retry difficulty and expiry. With no window, it starts one at base difficulty with zero completed attempts. `haggle clear <customer> <reason>` requires manager/proprietor/admin authority and removes both terms and retry history. Editing or clearing a customer with a pending negotiation is refused.

Optional responses use `HaggleResult` on the customer or `WitnessHaggleResult` on local event handlers. Payload order is documented by `show event`; outcome is `NotTested` for an employee replacement and issuer is null for a skill result. The mechanic and transaction remain valid without any event consumer or NPC.

The current runtime supports a lot of optional depth, but the minimum viable path is smaller.

### Recommended build order
1. Seed or create at least one currency.
2. Seed `UsefulSeeder` market tags if the world wants the stock economy template package.
3. Run `EconomySeeder` if a builder-facing template market, populations, and shoppers would save setup time.
4. Review the seeded economic zone, market categories, populations, and shoppers and adjust them to fit the world's real geography, item tags, and intended simulation depth.
5. Add any initial sales or profit taxes to each live economic zone.
6. Create a bank if the world needs account-backed payments, bank-payment items, interest/fees, or formal account ownership; auction, hotel, stable, property, clan, and legal settlement can now fall back to virtual cash reserves when no account exists.
7. Add bank account types before expecting players, clans, or shops to use accounts meaningfully.
8. Assign clan bank accounts if clans should use bank-backed payroll float or budgets; otherwise fund the clan virtual treasury with `clan treasury`.
9. Create at least one shop or other money sink/source if the world needs day-to-day commerce.
10. Create stables in cells where players should be able to lodge mounts, if the game uses mounted travel.
11. Point relevant shops at a market if pricing should reflect macroeconomic pressure rather than fixed local pricing only.
12. Add job-finding cells, legacy jobs, and legacy employers if the world will use the PC-facing `job` system.
13. Add unified employment openings, worker AI definitions, and scheduled rules if the world will use NPC employees, host task dispatch, manager goals, or automated operations.
14. Add conveyancing cells and property data if the world will use formal property ownership, sale, or leasing.
15. For hotel-style short stays, configure property-backed hotel rooms after banks and properties exist, then add hotel taxes to the economic zone if rentals should be taxed.
16. Decide whether estates are enabled for each zone, then add probate offices if players should interact with estates in the zone.
17. Add morgue office and morgue storage cells if the world will use corpse recovery and morgue claim workflows.

### Why this order fits the current implementation
- currencies are prerequisites for almost every downstream object
- economic zones are the tax and time hub
- the stock economy package depends on `UsefulSeeder` market tags plus the earlier time and currency layers
- banks unlock payment instruments, interest/fee policy, and account administration, but most establishment-facing settlement systems can now run bankless with virtual reserves
- clan budgets and payroll float can draw from physical treasury rooms, clan virtual treasury balances, and then the default clan bank account when present
- markets, shoppers, legacy jobs, and unified employment openings all assume earlier layers already exist
- property and auctions depend heavily on cells, banks, and world-specific content
- agriculture fields can use property ownership and leaseholder controls for who may work a field in a mapped property cell
- stables depend on mount-supporting cells and stable fee policy; a stable bank account is optional if managers use the stable reserve
- hotel room rentals depend on property cells, property keys, optional bank accounts, auction houses for lost-property disposal, and optional estate setup for inherited claims

## What Builders Still Need To Hand-Build
Even with the existing abstractions, much of the economy remains world-authored content rather than ready-made stock configuration.

### Currently hand-built in most worlds
- tax regimes
- hotel tax regimes
- banks and account types
- exchange rates and currency reserves
- shops and their staffing
- merchandise catalogs
- payment-item prototypes and bank-payment items
- live economic-zone layout and market assignment strategy
- world-specific market populations and stress-threshold tuning
- shopper selection and item-choice progs beyond the stock tag-driven templates
- auction houses
- property portfolios and location mapping
- stables, stable fee policy, and stable access rules
- hotel rooms, optional hotel bank accounts, furnishings, and lost-property retention rules
- jobs, employers, worker AI definitions, and eligibility logic

### Why hand-building still dominates
The runtime is generic by design. Most of these systems depend on world-specific choices that the engine cannot safely assume:

- which cells matter
- which clans exist
- which items are sold
- who can open what account
- what counts as demand in a specific setting
- how much simulation depth the world actually wants

## Builder Workflow by Subsystem
### Currencies and Coins
Builders can:

- seed stock currencies through `CurrencySeeder`
- seed a stock economy template package through `EconomySeeder`
- create new currencies and coins through economy admin commands
- edit divisions, abbreviations, and description patterns
- set global-base conversion so cross-currency comparisons remain possible

Practical note:

- currency design is not only cosmetic
- regex abbreviations determine what players can type successfully
- description patterns determine how values are surfaced all across the engine
- the stock Pounds package now seeds historical compact `£sd` notation, using `d` forms below one shilling, slash forms from one shilling to less than one pound, full `£/s/d` forms above one pound, quarter-penny glyphs (`¼`, `½`, `¾`), and `–` for zero slots in slash notation

Stealth command integration:

- `palm` and `steal` use the same currency parsing and physical `CurrencyGameItemComponent` piles as ordinary get/put flows, so exact or inexact loose money can move through character inventory and container state without adding a separate economy ledger path

### Economic Zones and Taxes
Builders use economic zones to define:

- the local administrative currency
- the financial-period cadence
- tax policy
- hotel rental tax policy
- whether the zone creates estates at all
- the cells used for conveyancing, job-finding, probate, and morgue workflows
- the clan, if any, that controls the zone

Tax creation is type-driven through the registered tax families, so the current builder workflow is already aligned with the factory pattern in the runtime. In addition to sales and profit taxes, economic zones can now create hotel rental taxes with `hoteltax` builder commands.

Economic-zone managers can also use `revenue deposit <amount>`, `revenue withdraw <amount>`, and `revenue ledger [count]` from the economic-zone builder or clan-controlled economic-zone command path to manage held revenue as a virtual cash treasury. This is the cash-backed route for bankless tax, estate, and liquidation proceeds.

Legal authorities follow the same reserve pattern for fine and bail revenue. Their builder command supports `bankaccount none` plus `revenue deposit <amount>`, `revenue withdraw <amount>`, and `revenue ledger [count]`; bank-account ledgers still record bank movements when a linked account exists.

### Banks and Bank Account Types
Banks are a natural early investment if the world intends to use:

- shops with bank-backed balances
- bank payment items
- property ownership or rent collection
- hotel room rental proceeds, deposits, and tax remittance
- auctions
- clan finances

Current builder-facing bank work includes:

- creating the bank itself
- adding branches
- configuring exchange rates and reserves
- creating account types
- attaching open and close permission progs
- tuning fees, interest, and payment-item limits

NPC templates can create character-owned bank accounts as load-time additions for newly created NPCs. The template stores the account type, optional account name, and opening balance; the live account is created after the NPC has a registered character id. Account-type eligibility progs are checked at load time, and invalid or drifted account types are skipped with warnings. Opening balances are applied as fee-free account credits because they represent authored starting state rather than an in-world deposit transaction.

### Clan Finance
Clan finance depends on the clan system plus the bank/property/economic-zone layers. Builders can create or select a clan-owned bank account with `clan set bankaccount <account>`, or clear it with `clan set bankaccount none` and operate from the clan's physical and virtual treasuries.

Current player/admin-facing clan finance workflows include:

- `clan budget <clan> list|view|audit|create|draw|close` for appointment budgets
- `clan balance <clan>` or `clan balance sheet <clan>` for a cross-system balance sheet
- `clan payroll <clan> [member|rank|appointment <which>]` for payroll audit history
- `wagebill <clan>` for a treasury member's view of an approved NPC household payroll. Senior administrators can [configure collection and funded purchases](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#fund-purchases-from-npc-wages) through `wagegroup` and the shopper editor
  - For a funded visit with [alternative goods](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#give-a-wage-visit-alternatives), review the draft with `wagegroup <id> preview 120`. Check the individual offers with `wagegroup <id> visits 1` and compare the selected sale with the till or cash account. The paired population budget stays unchanged.
- `clan treasury <clan> balance|ledger|deposit|withdraw` for virtual treasury review and cash movements

Budget creation and closure require the clan `CanCreateBudgets` privilege. Budget, balance-sheet, and payroll-history review require `CanViewTreasury`. Budget drawdown can also be performed by someone who holds or controls the budgeted appointment, so builders can give an office practical spending authority without exposing the whole treasury.

Budget names are limited to 200 characters and drawdown reasons to 1000 characters. A bank-funded draw retains the full audit reason in the clan record, while its automatically composed bank transaction description is shortened at a whole Unicode text-element boundary to fit the bank's 255-character field.

Practical note:

- appointment budgets are recurring-period allowances, not separate bank accounts
- a drawdown issues cash to the actor and funds it from the clan virtual treasury first, then the default clan bank account when present
- every drawdown stores an audit reason, actor, period window, amount, and balance after withdrawal, and also writes a virtual treasury ledger row
- names must fit 200 characters and audit reasons 1000, with oversized direct inputs rejected before any debit or period rollover; generated bank withdrawal descriptions are truncated at whole Unicode text-element boundaries to fit 255 characters, while the clan record keeps the full audit reason
- `clan payroll` shows the 50 newest matching entries. Totals include older entries. Adjustments affect the accrued total and collections appear as positive payments. Zero-paying grades still apply the backpay cap without generating a payday entry. Employment and job records are separate.

### Pay for a completed shift

Check `job preview` as a recruit. A clan salary follows the clan's calendar. Check its rate, date and pay office separately from the listing's own payment terms. `jobs` labels the two amounts when both apply.

For a job offered by invitation, check the invitation in a read-only eligibility prog. `jobs` can evaluate that prog even if the player never applies. Check the listing ID in a `CharacterStartedJob` hook on the employee and clear the invitation there. Declining an application or losing the vacancy then leaves the invitation intact. Use the active job ID if the hook needs to distinguish a later rehire.

If a player signs during character creation, show the duties, pay and membership before they confirm. Put the corresponding start in a job finding room. In its commencement prog, verify that choice and call `startjob(@worker, 42)` once for listing 42. Check the result before issuing property or announcing employment. On failure explain how to check the offer with the clerk. A general login hook could rehire someone who resigned. Keep ordinary offers on the `job apply` and acceptance path.

Use a [finite personal project](../Builder%20Guides/Projects_System_Builder_Workflows.md#pay-for-each-completed-shift) for optional duties. Put the ordinary wage in one place. A job that grants a paid clan rank can set its own regular pay to zero. Choose one debtor for each supplement.

| Debtor | How to credit the worker | Funding and collection |
| --- | --- | --- |
| Clan | `addclanbackpay(worker, clan, currency, amount)` | `payday` uses the clan treasury and configured float at an administration room. Include the required paymaster at every advertised counter. |
| Job listing | `addjobbackpay(worker, listingId, amount)` | The listing settles from its own funds and compatible bank account. Reserve may be partial. Use `job payday` for the funded portion. |

A successful award records the debt. Collection is a separate event. If the same shift also drives a performance formula or an award from the other ledger, the character can earn two payments.

### Markets, Categories, Influences, Populations, and Shoppers

Follow [Market knowledge and trading journeys](../Builder%20Guides/Market_Knowledge_Builder_Guide.md) to opt into player-facing intelligence. With a market selected, staff set `knowledge`, `scoutingticks`, `scoutingzone` and `publish`. The player entry point is `appraise market`. Surveying uses the personal project slot. Reading a crafted report grants its original assessment after comprehension. A reader without Appraisal can use the basic outlook and category prices. Work, individual wares, route comparisons, scouting and authorship require training.
The market system becomes useful when the world wants more than fixed shop pricing.

Current builder steps usually include:

- optionally start from the seeded template market created by `EconomySeeder`
- review or extend the generated market categories that follow `UsefulSeeder` market tags
- decide whether each category should remain standalone or become a combination category built from weighted child categories
- create one or more markets per economic region
- add market influence templates or live influences
- define or tune market populations and their spending needs, base income factor, current savings, savings cap, and stress flicker threshold
- create or tune shoppers, usually `SimpleShopper`, with scripted selection behavior. For item selection and weighting, author Item first and optionally add Merchandise and Number (price). Older saved item callbacks with a Shop first parameter receive the selected shop.
- for predictable demand on named lines, [configure a population shopper](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#schedule-a-population-shopper). Choose the population, shops and listed items, set a total budget and unit cap, and leave a reserve on each line. Preview the quotes and request one scheduled visit before enabling repeat purchases
- point relevant shops at a market for pricing purposes

Population thresholds and simple shopper filters can call FutureProgs. A population shopper needs no selection prog. Its purchases affect retail stock and proceeds. The market heartbeat retains responsibility for household savings and stress.

For a `wage` shopper, `shopper run` retries only an outstanding opportunity on its scheduled game day. A completed or missed visit and its original stress decision are final.

To test simple or population demand without advancing the clock, [run an extra visit](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#run-an-extra-visit). Compare the shopper log, stock and takings before and after. A visit can consume real stock and trigger restocking. It leaves the regular appointment in place.

Practical note on the stock seeder package:

- the seeded market is a starting template, not a claim that the world should only have one market
- the seeded external templates are intended to be balanced examples and can be reused or edited
- the seeded population stress hooks already demonstrate the begin/end influence pattern through stock FutureProgs
- market influence templates and live influences can now express both flat percentage price pressure and direct income pressure on named populations
- combination categories let builders create higher-level sectors such as staple foods or luxury baskets without duplicating direct pricing data on the aggregate category itself
- combination-targeted influences are applied to the constituent standalone categories in normalized proportion, so builders can target a broad basket while still moving the underlying goods
- `mit show` and `mi show` now expose a leaf-expansion preview for those combination-targeted impacts, so builders can inspect the normalized leaf-category supply, demand, and flat-price effects before applying the template more broadly
- the stock seeder now uses that pattern directly for family categories such as `Medicine`, `Writing Materials`, `Clothing`, `Intoxicants`, `Household Goods`, `Hospitality`, `Entertainment`, `Personal Services`, `Communications`, `Military Goods`, and `Professional Tools`; medicine rolls up simple, standard, high-quality, herbal, treatment-supply, surgical-supply, and prosthetics/mobility tags, while Clothing rolls up simple, standard, work, winter, luxury, military, ceremonial, religious, and maritime tags
- seeded sector-wide external and stress templates now target either those aggregate family categories or the remaining standalone families, so builders can inspect working examples of combination-aware influence authoring
- when a combination family also has deeper descendant tags, the seeded sector-wide external templates keep those deeper standalone descendants covered directly while leaving the family's direct weighted components to the aggregate basket expansion
- tariff and subsidy style templates now model flat percentage price adjustments rather than trying to fake those effects through supply or demand alone
- the seeded populations assume medicine is a universal household need and now use seasonings tags such as `Salt` and `Spices`, writing-material tags such as `Wax Tablets`, `Papyrus`, `Parchment`, `Paper`, `Ink`, `Clay Tablets`, `Writing Implements`, document containers, scrolls, and codices, plus hospitality / entertainment / communications / personal-service tags in later eras where appropriate
- seeded stress templates now model both demand contraction and some supply contraction tied to the sectors a stressed population plausibly anchors
- seeded populations now start with explicit income factors, non-zero savings caps, and a default `1%` stress flicker threshold so the savings mechanic and population hysteresis are visible without additional builder setup
- seeded money values are scaled against the selected currency package and a simple era baseline so builders start closer to plausible local price magnitudes
- the seeded shopper progs assume goods are tagged with the same market tags used by the generated categories

### Shops, Merchandise, Line of Credit, and Payment Methods
Shops are one of the most configuration-heavy economy subsystems.

Practical builder work currently includes:

- choose permanent versus transient shop behavior
- assign the economic zone and optional market
- set up bank accounts if the shop should hold money outside loose cash
- define merchandise rows and their pricing behavior
- set the merchandise list description for each named variant. `buy` refusals and `preview` headings use the same description as `list`, even when a prototype contains unexpanded characteristic markup
- configure stocking, display containers, and restock behavior
- for automatic supply of a commodity, set a weight target with `shop merch set reorder <cost-or-percentage> 1 <weight>`. Test a partial sale and a sale of the remaining stock. Check the restored mass in `list` and the proportional expense in `shop ledger`. A stall needs room for the refill.
- keep public sale stock in shopfront/stockroom display paths; workshops are private operational spaces, and deeply nested private container contents are not public purchase candidates
- use `shop reprice` for normal adjustments only; very large repricing multipliers are rejected, and bulk historical repricing should be handled as deliberate data maintenance
- configure line-of-credit accounts if credit sales should be allowed
- decide what payment methods the world wants players to use

To check a stocked stall across a restart, record the quantities and the last entries in `shop ledger` before shutdown. After startup, run `list` twice at the stall and compare the ledger. Both lists should show the saved stock and neither should book a delivery. A genuine delivery or stock loss after startup should still appear once.

Shops now expose the shared unified employment surface. Managers can use host aliases to create openings, accept or reject applications, delegate authority, compose active tasks, schedule rules, inspect task diagnostics, and manage staff-board communication. Shop purchase tasks use the native shop sale flow with employer-backed payment authorisation, and item-selector or commodity-selector purchases hand exact resolved stock items to the shop so the NPC does not rely on keyword selection. The host communication board remains separate from task routing.

Current payment methods already support:

- physical cash
- other cash handling paths
- bank-payment items backed by bank accounts
- line of credit

RPI converter workflow:

- run `apply-items` and `apply-rooms` before `apply-shops`
- `apply-shops` imports legacy keeper-attached shops as permanent shops, using `shop_vnum` for the shopfront and `store_vnum` for the stockroom
- delivery vnums become auto-reordering merchandise where imported item prototypes exist
- shops imported this way still need builder review for tills, display containers, bank accounts, staffing, taxes, and any market/category-specific pricing

### Stables and Mount Lodging
Stables are cell-based economy venues for NPC mounts.

Builders need:

- a cell for the stable service point
- an economic zone
- an optional bank account in the zone currency
- fixed lodge and daily fees, or FutureProgs that return those fees from `(mount, owner)`
- optional access and rejection-text FutureProgs using `(customer, mount)`
- managers or proprietors if non-admin characters should operate the stable

Player workflows are surfaced through `stable`, `stable quote`, `stable lodge`, `stable redeem`, `stable accountstatus`, and `stable payaccount`. Dismount and unhitch the horse before lodging it. Lodging issues a system-generated stable ticket and removes the mount from the active world. Native callers can register an existing mount with an optional depositor and opening debt without charging a lodge fee. Ownerless stays accrue the fixed daily fee. Active stays suppress the lodged mount's normal NPC boot load. To redeem, take the original ticket to the issuing stable and settle any outstanding fees. The stable checks the ticket's stay id, item id and token before returning the mount. [Stable yard walkthrough](../Builder%20Guides/Hospitality_Builder_Guide.md#open-the-stable-yard)

FutureProg `stockstablemount(templateId, stableRoom, container, depositor, openingDebt)` places a native ticket in the container using the trusted stock-placement path, creates the NPC, registers its stay in native custody and binds the ticket. Refused container placement creates neither an animal nor a stay. It returns the ticket item or null when inputs or placement are invalid. An unknown depositor is valid and remains unknown; the function does not invent ownership or create a recurring source. Each call creates a new stay and ticket, so content that should persist across restarts must guard reissue in its source logic. `stabledmount(ticket)` returns the animal for a valid active ticket, or null for invalid/closed claims.

If a ticket is destroyed, the mount stays lodged and continues to accrue fees. A manager can inspect the stay and use `stable release <stayId>` to return the mount. Losing a ticket grants the depositor no additional redemption rights.

Manager workflows include active/history lists, stay inspection, ticketless release, fee setup, account setup, filtered account triage, employee management, bank-account assignment, open/close state, access-prog setup, and reserve `deposit`, `withdraw`, and `ledger` commands. `stable account list [<filters>]` accepts composable filters for routine account operations: `suspended`, `active`, `overlimit` or `over limit`, `owing`, `prepaid` or `credit`, `owner <text>`, `name <text>`, `user <text>`, and `search <text>`. A property sale or lease can claim stables and hospitals in the property for the single character controller in the same operational style as property shops.

### Hospitals and Medical Services
Hospitals are cell-role economy venues for NPC-delivered medical services.

For automated wound care, stage plain supplies with one identifiable charge pool. The assigned doctor must still have medical authority, access to the patient and control of the active phase when each timed step runs. A reservation alone cannot authorise treatment. If another clinician has already done all the work before the first application, the hospital action stops without recording completion. Each organic treatment step has its own receipt, separate from the billing reservation. See the [bedside supply guide](../Health/Medical_Supplies_and_Medicated_Treatments.md).

Builders need:

- one or more waiting-room cells where players can find and interact with the hospital
- optional operating-theatre cells for theatre-preferring services, optional recovery-room cells for helpless patients after treatment, optional supply-area cells for equipment preparation, and optional staff-room cells where off-task NPC employees idle
- an economic zone and optional bank account in the zone currency
- service definitions with prices, debt policy, offering mode, operating-theatre preference, optional recovery routing, optional equipment requirements marked as reusable tools or consumables, and, where relevant, a configured surgical procedure, implant prototype, implant power/interface follow-up procedure, anesthesia drug/intensity, and cannulation procedure for IV drip anesthesia; stabilisation and full-treatment services are automatically maintained and bill from the actual component treatments performed, while a blood-donation service price is a default flat donor payout rather than a patient charge
- surgical-family services for triage, detailed examination, exploratory surgery, trauma control, organ stabilisation/extraction/transplant, amputation/replantation, surgical bone setting, cannulation/decannulation, invasive finalisation, implant procedures, and prosthetic fitting when builders want the hospital to resolve a procedure by family instead of binding the service to one exact procedure row
- configured blood volume for blood donation or transfusion services, defaulting to 0.5L, plus IV-capable blood bags, cannulas, drips, compatible prepared blood products, optional `BloodVolume` injectable substitutes for combined emergency care, per-blood-type stock targets, and paid-donation prices that override the service's flat payout for matching blood types
- managers or proprietors if non-admin characters should configure services, debt ceilings, room roles, and employees
- doctors whose delegated authority and AI capabilities include `PerformMedicalServices` and `CanPerformMedicalServices`
- nurses or orderlies whose delegated authority and AI capabilities include `PrepareMedicalSupplies` and `CanPrepareHospitalSupplies` when services require stocked equipment
- autonomous manager NPCs whose role is `Manager` and whose `EmploymentWorkerAI` includes `CanManageEmploymentHost` (builder shortcut `capability manager`); Manager openings require that capability automatically and only such manager/proprietor workers evaluate manager goals
- optional hospital manager goals `hospitalconsumables` and `hospitaltools`, backed by `hospitalstock consumables|tools <procedure-count> [from <shop|any>] [max <amount>]`, to keep procedure supplies stocked through generated purchase and delivery tasks
- optional theatre-staging manager goals `hospitaltheatreconsumables` and `hospitaltheatretools`, backed by `hospitaltheatre consumables|tools <procedure-count>`, to keep operating theatres stocked from existing supply-room inventory

Player workflows are surfaced through `hospital`, `hospital services`, `hospital service <#|name>`, `hospital request <service> [target <bodypart>|params <procedure args>] [for <target>] [cash|debt|with <payment item>]`, `hospital cancel [<#>]`, `hospital debt [person]`, and `hospital debt pay <amount> [for <target>] [cash|with <payment item>]`. Hospital waiting rooms add a LOOK room hint for `HOSPITAL SERVICES` alongside the shared shop, bank, stable, and other service-location prompts. Patient-facing service lists use a compact table with service name, simple availability, price, and whether debt is permitted; detailed unavailability reasons stay on the manager/admin service view. Blood donation and transfusion availability requires IV access stock rather than any generic liquid container: an IV-capable container with the right drain or drip mode, a drip, and a cannula when the patient does not already have one. Donation only needs compatible spare capacity in the IV container, because the draw can end at bag capacity before the configured target volume. Patient-facing service lists only show standalone-capable services; combined-only component services stay out of ordinary patient choice but are still visible in manager service views. Conscious third-party patients must accept the treatment proposal; unconscious or otherwise helpless patients are presumed to consent. The requester or patient can cancel an active request, and managers, proprietors, or administrators can cancel any active request from the hospital command; cancellation stops the linked task and aborts any staged hospital surgery effect, but it deliberately does not refund amounts already paid or charged for completed or partially completed work. Debt requests charge a per-patient hospital account only when the service allows debt and the account remains within its limit; debt payments can also create positive prepaid credit. Stabilisation and full-treatment requests use debt-style usage billing by default, because the final price is calculated from the actual bindings, wound cleanings, wound closings, tendings, fracture work, and transfusions performed.

For bodypart-focused work, `hospital request <service> target <bodypart>` is the readable alias of `params <procedure args>`. Routine blood access uses that exact permitted site when supplied; without it, the runner chooses a procedure-permitted peripheral limb rather than a torso or internal target. Hospital surgery strips only clothing that blocks a procedure target marked as requiring exposure. Removed clothing is placed in the theatre only when removal has not already done so, and remains a distinct stack so its exact item identity can be tracked safely. Removed belongings are tracked against the request, combined into the engine's temporary bundle when more than one item must be removed, and placed with the patient in recovery or the waiting-room fallback after either completion or abandonment. Both staff and player `surgery show` views expose the effective bodypart restriction and whether an exposed target is required. Terminally failed or aborted theatre procedures tell the patient why they stopped and route them to recovery or the waiting-room fallback with room echoes.

A patient can build a [multi-procedure implant visit](../Builder%20Guides/Hospital_Builder_Guide.md#plan-several-implant-procedures-in-one-visit) with `hospital implants`. The numbered choices bind exact sites and device pairs. Review with `hospital i checkout cash`, `hospital i checkout debt` or `hospital i checkout with <item>`. Only `hospital i confirm` submits the order. The patient can check `hospital i status [request-id]` without seeing staff notes or another patient's receipt. Managers see the individual lines and supplied IDs through `hospital requestshow`. The ordinary `hospital request` route still supports an unambiguous single service and its configured follow-ups, including third-party consent. A changed selection invalidates that consent offer.

For [prosthetic fitting](../Builder%20Guides/Hospital_Builder_Guide.md#fit-a-carved-hand), `hospital request "Carved hand fitting" params carved cash` selects a physical item the fitter is holding. Use a dedicated `prosthetic` service or bind `InstallProsthetic` to general surgery. The active order reserves one device and directs both escort and treatment to its fitter. The hospital can fetch configured tools from stores. The fitting consumes no implant stock and needs no IV or closure. The fee pays for one attempt, including an unsuccessful one.

Manager workflows include `hospital open|close`, `hospital maxdebt`, `hospital room add|remove <waiting|theatre|supply|recovery|staff> [here|<direction>|<#>]`, `hospital service add`, `hospital service set offering`, `hospital service set recovery`, `hospital service set blood`, `hospital service set anesthesia`, `hospital service set cannulation`, `hospital service set <service> implant|implantpower|implantinterface`, `hospital service set equipment add|remove|clear|show`, `hospital bloodstock show|set|clear <bloodtype|all>`, `hospital cash`, `hospital deposit`, `hospital withdraw`, `hospital ledger`, `hospital requests`, `hospital requestshow`, `hospital cancel`, `hospital operations`, `hospital debt list`, `hospital debt forgive <account #|patient> <amount|all> [reason]`, direct `doctor` and `orderly` employment shortcuts, `hospital openings create <MedicalWorker|HospitalOrderly> <hourly rate> [positions]`, `hospital applications accept|reject <#> [reason]`, and the shared `hospital tasks`, `hospital tasks diagnose`, `hospital board`, `hospital register`, `hospital employmentledger`, and `hospital goals` surfaces. Managers, proprietors, and administrators can list all currently owing patient debt accounts and forgive a whole balance or a partial amount without creating prepaid credit. Room role editing defaults to the current cell, can target a visible exit direction or explicit cell id, and can infer the hospital from exactly one adjacent existing hospital cell when the manager is standing in an unclaimed neighbouring cell. If a hospital sits inside a leased property, `property claimshops` also gives the leaseholder proprietor control of that hospital while preserving existing doctor and orderly contracts.

Use the same quoted name for `hospital service "Medical examination"` and `hospital request "Medical examination" cash`. The reply identifies the queued request and any immediate payment or account charge. A repeat request for the same patient while it is active returns the existing number before taking payment. Staff can use `hospital requestshow <id>` to reconcile that number with the employment task and `hospital ledger`. Check the final status after recovery and the next worker turn. If a reusable tool remains staged, repeat the booking and check that the doctor verifies it in theatre without a second collection. See [Harbour General](../Builder%20Guides/Hospital_Builder_Guide.md#open-the-doors-and-follow-one-patient).

For [exploration and closure](../Builder%20Guides/Hospital_Builder_Guide.md#follow-an-exploration-through-closure), a paid theatre booking already holds the selected room. An offer names the resolved procedure and bodypart. Acceptance checks the choice again before taking money. Each visit has its own request, price and pack. Check for the actual outstanding closure at that site before ordering the next service. A completed request describes the attempt and its outcome.

Hospital service requests become active employment tasks. Theatre-required services that also need preparatory supplies receive `hospitalprep <request id>`, then `hospitalsupply <request id>`, then `hospitalservice <request id>`; the first step confirms or reserves the theatre and moves the patient and medical worker into it before supply readiness can delay treatment. The task handoff logic requeues between steps when the next step needs a different worker, so an orderly can collect configured equipment or useful implicit treatment stock after the doctor escorts the patient, and a doctor can reclaim the task for the medical service step once supplies are delivered. Doctors only do supply fallback work when no active, reachable, unassigned non-medical supply employee is available. Manager theatre-staging goals can pre-deliver reusable tools, explicit service equipment, and implicit wound-care treatment supplies into each theatre from supply-room stock, short-circuiting the service-specific supply step when enough relevant items are already present. Blood service supply prep also stages generated IV requirements: cannula if needed, drip, empty drain-capable IV blood container with spare capacity for donation, compatible drip-capable blood containers for transfusion, or `BloodVolume` substitute containers for combined emergency care when compatible blood is insufficient. Carried or delivered task bundles and relevant supplies already staged in the reserved theatre are inspected for their treatment contents on later ticks, including when the supply step is still in progress, so the worker does not loop back to the supply room for supplies already collected or staged. The supply-preparation step can also complete from theatre-staged stock after a manual bundle empty or previous delivery attempt. Loose supply-room stock still has to be collected before it satisfies the medical step, including when the assigned doctor has already walked into the supply room. Theatre-preferring services reserve an empty theatre, and stabilisation/full-treatment services are theatre-required even if legacy service data lacks the preference flag. If no separate patient-preparation step exists, the medical worker still paths to the patient first, then transfers the patient and worker to the reserved theatre with echoes when the worker executes the service step from the patient's location. Supply and service steps fail the request and active task cleanly if the patient dies, enters stasis, leaves the hospital, leaves the reserved theatre after preparation, or can no longer be seen by the assigned worker while colocated. Non-theatre services that treat in place emit an in-room treatment-location emote rather than silently beginning in a lobby or ward. NPC hospital workers idle in a configured staff room when one exists, otherwise in the waiting room. Managers can use `hospital operations` to see each theatre's reservation state, active request and patient, assigned staff member, current task step, blocker diagnostics, patient location when they are not yet in the theatre, non-theatre room occupancy, supply-room inventory counts, and any selected, loaded, or reserved resources recorded on the active task. These status surfaces now favour per-record multi-line blocks for long patient, room, resource, and diagnostic fields rather than wide tables. Bedside hospital wound care runs through the ordinary player command routes and their delayed effects, so treatment echoes, command blockers, item plans, and consent/permission checks stay aligned with live player treatment. Combined care reserves one theatre with staged stock or a delivery from a single accessible supply room. Preparation accounts for the selected component services, the patient's needs, finite stock and treatment that will become possible after binding. The doctor rechecks the next phase at the bedside. A missing item or credit refusal stops that phase before charging. A normal completion callback advances the saved work. An interrupted action fails with a reason and the hospital routes an eligible patient to recovery.

[Blood services](../Builder%20Guides/Hospital_Builder_Guide.md#add-blood-collection-and-transfusion) follow the same handover. Booking tests the chosen room plus at most one reachable supply room. The doctor needs a free installed port at the requested site or a suitable cannula and both access procedures. An orderly can bring the missing pieces to a staged drip. A closed container or a connected bag cannot supply the visit. Each patient can inspect their estimate with `hospital service "<name>"`.

The native IV bag measures the draw or delivery. A completed donation pays the donor from hospital funds. A separate transfusion charges at booking, while a combined visit secures one component charge regardless of bag count. Each bag must be wholly suitable. Only combined care can use a complete supply of `BloodVolume` substitutes when compatible blood is insufficient. Disconnected bags tracked for the visit return to hospital stores on completion, failure or cancellation. Check the [recovery rules](Employment_Restart_and_Recovery.md#blood-collection-and-transfusion) before rebooking.

Surgical-family services resolve procedures by family, body prototype, doctor capability, and optional request parameters before falling back to automatic bodypart or organ targets. An awake patient whose operation needs unconsciousness can receive a configured game anaesthetic. With a cannulation procedure selected, the [IV route](../Builder%20Guides/Hospital_Builder_Guide.md#prepare-iv-anaesthesia-for-closure) selects compatible equipment and checks phase stock across insertion, operation and removal. The orderly can deliver missing equipment from one accessible store. A suitable installed line skips both access procedures. The doctor prepares the booked site before the first draw, waits for the actual drug effect and checks the patient and the connection throughout surgery. Without a configured insertion procedure the doctor can use direct injection. Implant services can continue through configured power/interface follow-up procedures before the hospital request completes. Requests that start staged surgery remain in progress until the surgical effect completes or aborts, after which recovery routing moves patients to recovery rooms or the waiting-room fallback where possible. If a hospital request is terminally failed during execution, the active employment task fails rather than remaining blocked and assigned to the worker; recoverable waits such as missing prepared supplies still block with a visible task reason.

Request creation enforces one active request per patient at each hospital, so duplicate or competing procedures cannot reserve separate theatres and displace an in-progress patient. Availability checks recognise applicable stock already staged in operating theatres as well as supply-room stock, matching the manager theatre-staging workflow, and blood-donation requests test the actual collection volume against the game donor minimum before any theatre workflow is created. Terminal service failures remain reviewable through the recent-failure section in `hospital operations` and the detailed `hospital failures [count]` history command; both combine persisted request notes with linked employment-step diagnostics.

### Auctions
Auction houses currently fit worlds that want formal auction spaces separate from ordinary shops.

Builders need:

- a cell for the auction house
- an economic zone
- an optional settlement account, or a funded auction-house virtual reserve

Practical estate note:

- probate liquidation can proceed without a configured auction house, but non-cash estate assets will then need manual handling because automatic liquidation listing has nowhere to post them

Current player-facing capability note:

- auction houses can now host both item lots and property-share lots, and ordinary character-listed property auctions sell whatever ownership share the listing character currently owns in that property
- auction-house settlement keeps the configured flat plus percentage fee and pays the seller the net proceeds from the virtual reserve first, then from the linked bank account if needed
- sellers can choose a bank payout target or `cash`; cash seller proceeds are claimed from the auction house through the same cash-claim path as bidder refunds
- administrators can use `auction set bank none`, `auction set deposit <amount>`, `auction set withdraw <amount>`, and `auction set ledger [count]` to run or inspect a bankless auction house; the auction-house builder path rejects non-admin callers before opening or changing auction-house state
- buyout purchases complete the auction immediately and move item lots into the normal claim workflow

Contributor note:

- boot-time auction reconstruction now resolves seller and payout references in a post-character finalisation pass rather than in the constructor path

### Property and Employment

A recurring employment rule can create a task over several scheduler passes along with other rules for the same host. Inspect the active task, its approval and the creation register entry before intervening. If wage accrual is interrupted, re-evaluate after fixing the cause and check each period against its register entry. Follow [employment recovery](Employment_Restart_and_Recovery.md#scheduled-tasks-and-wage-accrual) for the separate financial reconciliation path.

For a personal or clan lease, the signing payment includes the bond and two periods of rent. The rent is credited to the owners by share and recorded as prepaid on the lease. Subsequent rent charges consume that balance. See the [property and conveyancing guide](../Builder%20Guides/Property_and_Conveyancing_Builder_Guide.md) for the market-hall example and the transfer, arrears and probate workflows.

`property claimshops` and automatic shop handovers use an active proprietor contract. The property operator receives unpaid, indefinite proprietor authority. An existing active appointment continues, and permanent appointments and ordinary worker contracts survive the transfer. For keys left at conveyancing after payment use `property claimkeys <property>`. A guest at the hotel can use `roomrent claim here` for a key held against an active booking.

Use `property autorekey <property>` on the lease order for premises that should change locks between tenants. Test the shop, private rooms and till separately with an ordinary character. A renewal leaves all three groups working. After an unrenewed letting, check the new tenant’s keys against each group and try the outgoing tenant’s keys again. For an inn, test both returning the key and losing it. Only loss of an issued key should change a guest room’s lock.

Employment host task approvals survive restart as versioned, plan-bound provenance and scoped grants. Managers can inspect them with `tasks approval show <task>`, then use the exact task ID, grant ID and revision shown for `revoke`, `replace` or evidence-backed `reconcile`. Mutations require task assignment authority and all authority required by the original plan, plus a reason. A replaced approval does not run work; uncertain financial steps remain held until reconciled against native records. Reconciliation with remaining work persists an explicit-retry requirement; use `tasks retry <task> <reason>` or `tasks requeue <task> <reason>` with task assignment authority after all holds are resolved. This decision survives server restart and cannot be acknowledged by assignment auditing, worker claiming or manual assignment. The commands preserve approval limits and completed steps. Diagnostics show the actual task-bound approval/recovery blocker and the interrupted step number. Missing legacy task approvals and pre-migration rule/goal issuers are never inferred: re-author old automation under an authorised manager for future financial tasks or explicitly approve an already spawned legacy task. Executed purchase/physical-float steps missing durable `SelectedResources`/`LoadedAssets` custody evidence cannot be cleared by native inventory/cash repair; current commands cannot attach the missing evidence or waive its guard. See [Employment task restart and recovery](Employment_Restart_and_Recovery.md) for syntax, scoped verification and remaining migration/provider limits.

Property, legacy jobs, and unified employment all depend strongly on world layout and institutions.

Property builders need:

- cells mapped into properties
- an economic zone
- owners or ownership rules
- sale or lease setup
- conveyancing cells so the player-facing workflow is discoverable
- clan ranks or appointments that should use clan-owned property items need the `Use Clan Property` privilege in addition to any broader management privileges

Hotel-room rental builders additionally need:

- a property with one or more rooms mapped to property cells
- an optional hotel bank account, set with `roomrent bank <account>` or cleared with `roomrent bank none`
- a requested and approved hotel license, using `roomrent request` and `roomrent approve`
- listed hotel rooms with daily prices, security deposits, and min/max stays through `roomrent room`
- property keys assigned to each rentable room through `roomrent key`
- furnishing markers for deposit checks through `roomrent furnish`
- optional bans and an optional can-rent FutureProg through `roomrent ban` and `roomrent prog`
- an auction house in the zone if unclaimed lost-property bundles should be auctioned rather than eventually liquidated

Operational hotel commands:

- guests use `roomrent list`, `roomrent rent`, `roomrent checkout`, `roomrent claim`, and `roomrent pay`
- managers use `roomrent lost` to view, extend, or release held bundles before automatic auction or liquidation
- managers use `roomrent deposit`, `roomrent withdraw`, and `roomrent ledger` to manage the hotel virtual reserve
- managers use `roomrent taxes` to remit accumulated hotel rental taxes from the hotel reserve and optional bank funds to the economic zone

Property-aware FutureProgs can resolve `property`, `propertykey`, `propertylease`, `propertyleaseorder`, and `propertysaleorder` records, inspect their typed dot properties, and retain them in variable registers. `property(location)` finds the mapped property, while `ispropertyowner`, `ispropertyleaseholder`, and `ispropertytenant` evaluate the existing access rules. Scripts do not gain direct ownership, lease, or consent mutation: those changes stay on the existing command and runtime transaction paths.

Contributor note:

- sale-order and lease-order consent loading must compare property owners by stored owner id and owner type rather than dereferencing `PropertyOwner.Owner` during boot
- hotel-room rental state now persists through normalized hotel tables, so room, key, furnishing, rental, patron balance, ban, and lost-property changes should update those tables through the property/hotel save path rather than reintroducing XML payload state
- hotel room names are bounded to the normalized database column size, and room prices/deposits must be zero or positive so rental and refund flows cannot create value from negative charges
- in-game virtual-reserve ledger commands show bounded recent history; use external reporting or database tooling for bulk audit exports

Job builders need:

- an employer
- a zone with job-finding cells
- pay currency and pay model
- an eligibility prog

Unified employment builders additionally need:

- a host that exposes `IEmploymentHost` such as a shop, stable, hospital, bank, auction house, arena, approved durable hotel root, or clan
- a manager or proprietor contract with delegated authority to create openings, accept applications, assign tasks, create scheduled rules, or approve finance as appropriate
- an `EmploymentWorkerAI` definition with a currency-bound reservation wage, accepted payment methods, host filters, AI capabilities, path range, search cadence, and tasking/payroll settings
- employment openings whose required AI capabilities line up with the tasks the worker is expected to perform; hospital doctors can use `EmploymentWorkerAI` with `host hospital` and `capability doctor`, while orderlies/nurses can use `capability orderly` or `capability supplies`
- scheduled rules using `tasks conditions` and action plans using `tasks actions`, rather than long helpfile-embedded catalogues
- explicit authorise/reserve/release steps before financial task steps that spend or move employer money
- task item selectors using prototype id by default, `*<id>` for live item id, `&<id|name>` for verified tags, and visible keywords for room-targeted items
- enough physical world layout for worker pathing, inventory plans, stockrooms, shopfronts, tills, containers, workstations, delivery cells, and for clan hosts either clan-owned property cells or admin-managed clan hall cells

To keep unemployed NPCs out of the world while they await work, edit their EmploymentWorker AI and use `ai set stasis`. This toggle applies to every NPC using the definition and defaults to off. With search enabled, the hiring pass still submits applications on their behalf. Managers can accept these through the usual applications command.

For build-time staff, use `employment <host type> <host> contracts assign <npc or #character-id> <role> [hourly pay]`. For example, `employment hospital 3 contracts assign #420 MedicalWorker` assigns an unpaid doctor. Give the AI `capability doctor` first. Use `HospitalOrderly` with `capability orderly`, or `Manager` with `capability manager`. A character ID also selects a worker in employment stasis. Omit the wage for an unpaid role or enter a positive amount in the host currency. Administrators can release staff with `contracts fire <contract-id>`.

Paid project builders additionally need:

- live local projects with current-phase labour or material requirements, not just approved catalogue definitions
- project owners or administrators to choose the payment currency with `project pay <project> currency`, fund reserves with `project fund`, set rates with `project pay`, and reclaim unspent cash with `project withdraw`
- enough project reserve cash in the project's payment currency to cover worker ticks and immediate material contribution payouts
- project workers to use `project claim` for owed labour pay, or `ProjectWorkerAI` with `claim` and optional `deposit` enabled for autonomous collection
- bank account types if project-worker NPCs should automatically open deposit accounts rather than collecting cash

If reserving a wage fails, the shift stops before awarding progress and the worker can rejoin later. A refund failure leaves cancellation available to retry. A project with all final requirements met retries completion on a later project tick. Lowering or clearing a labour pay rate while workers are active creates an `Accept` confirmation. If accepted, everyone currently working that labour is removed before the lower rate applies, so workers do not silently continue under reduced pay.

NPC project workers are intentionally lower priority than players. A qualified player can join a full project labour by displacing an NPC worker in that same role, while NPC workers still require genuinely free slots and cannot displace each other.

Current unified-employment operating notes:

- `employment <host type> <id|name> ...` is the explicit command surface; `employment clan <clan> ...` resolves by clan id, name, full name, or alias. Local host aliases such as `shop tasks ...`, `stable tasks ...`, `bank tasks ...`, `auction tasks ...`, `arena tasks ...`, and `roomrent tasks ...` resolve the current local host as shorthand.
- `tasks actions [all|category|action]` and `tasks conditions [all|category|condition]` are the canonical discovery surfaces for action and scheduled-rule syntax.
- `return container` only operates on a real container already carried in task custody or previously registered by that task's load workflow. A reachable container in an assigned work location is not automatically eligible for return.
- scheduled rules are AND-composed in this slice; OR expressions, reusable named predicates, and grouped expressions remain future work.
- host staff boards are communication only. Scheduled rules, active tasks, and manager goals live on employment-host services and do not propagate through board posts.
- hotels have durable root `Hotel` rows for employment ownership and finance, and hotel room/rental/furnishing/lost-property state is normalized into hotel-specific EF tables; hospitals have durable root `Hospital` rows plus service, request, room-role, and debt-account tables.
- clan hosts use any-share clan-owned property cells plus `clan hall <clan>` cells as workplaces. A clan bank account supplies the preferred employment currency and optional backing account; otherwise existing contract compensation currency can supply the currency for continuing operations.

## Integration Guidance for Future Features
This section is inferred implementation guidance based on current patterns.

### Adding a New Tax Type
Safest current pattern:

1. extend the appropriate tax base or interface
2. persist any new fields in database models and migrations
3. register the type in `TaxFactory`
4. surface it through the existing economic-zone builder flow

Why this fits the current design:

- economic zones already create taxes by registered type name
- taxes are already treated as policy objects rather than hard-coded branches

### Make or buy finished merchandise

Set one sourcing policy per merchandise line. In the [cottage apothecary](../Builder%20Guides/Hospital_Builder_Guide.md#open-the-apothecary-counter) the employee makes salve from workshop stock and buys finished remedies from another shop. A `craftstock` plan needs a recipe, an input check and a final `stocktransfer`. A `buystock` condition names the external supplier and sets a total spending cap per order. Counted orders cover the deficit. Weighed orders can cap each trip. The engine generates that order and its transfer. Each policy waits for its own conditions. A failed craft gives no authority to buy a substitute. A maker can opt into a limited number of fresh attempts after a spoiled batch. Give the corresponding material order the same retail shortage check and cap every purchase. Check the [recovery record](Employment_Restart_and_Recovery.md#shop-production-and-purchasing) before authorising further work.

For [player-supplied materials](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#buy-workshop-supplies-from-players), enable buying and disable sales on a stockroom item profile. Check `list buying` as a player and sell a parcel. The player's receipt is a shop purchase. A worker uses business funds for the remaining shortage only when the manager has authorised a `buyinputs` goal. The matching `stock inputs` condition gates the recipe. Check both sources against the physical stockroom before and after a craft.

For [weighed procurement](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#order-goods-by-weight), compare physical mass before and after a partial delivery. Use a commodity condition for the workshop. A transient shop can order sale stock into its linked stall. Direct stock transfers between a workshop and a stall require authority at both ends and do not pay a supplier. Use a purchase for a sale between independent businesses.

Keep replenishment separate from automatic reordering on merchandise and from moving existing stock to display. Commission each goal with a single missing unit, verify the physical item and both parties' balances, then check that full stock produces no further task.

### Shopkeeper display restocking

Use `shop display <container>` to toggle a local fixture as a shared display. Verify the designation in `shop info` after a restart. An empty display needs no assigned merchandise to survive a restart. Setting or clearing a preferred container on one merchandise profile leaves the shared display list unchanged.

A paid or virtual shopper sale can request that an on-duty Shopkeeper AI move already-stocked goods from a permanent shop stockroom to a display. Native pathing and inventory operations handle pickup and delivery. The route carrying merchandise must stay within shop rooms. Inaccessible stock or a temporarily blocked route leaves the request available to retry. An empty stockroom releases the shopkeeper to handle later sales. This movement is separate from the reorder and employment systems that acquire or produce stock.

### Adding a New Shopper Type
Safest current pattern:

1. subclass `ShopperBase`
2. register database and builder loaders through the existing loader registration mechanism
3. keep shopper-specific configuration self-contained in the shopper definition payload
4. reuse existing market and shop abstractions rather than embedding direct purchase logic elsewhere

### Adding a New Payment Method
Safest current pattern:

1. implement or extend `IPaymentMethod` handling in the runtime
2. wire the new payment path into shop command parsing and validation
3. add an item component if the method needs a physical in-world instrument
4. keep shop logic consuming the abstract payment method instead of special-casing one venue

Current examples to emulate:

- `BankPayment`
- `CashPayment`

### Adding Pre-NPC Economy Loads That Reference Characters
Safest current pattern:

1. keep persisted references as raw ids and framework-item types during constructor load
2. do not call `TryGetCharacter(...)` in any loader that runs before `LoadNPCs()`
3. if the object must resolve character-backed references during boot, implement `IPostCharacterLoadFinalisable` and perform that work in `FinaliseLoading()`
4. keep the deferred finalisation idempotent so repeated calls are harmless during tests or recovery code
- `LineOfCreditPayment`

### Adding New Market Influence or Template Types
There are two current extension strategies:

- stay within the existing market influence data model and add new content through builder workflows
- extend runtime influence behavior only if the current impact model is genuinely insufficient

In both cases, preserve the separation between:

- reusable templates
- live influences applied to a market

Current practical guidance:

- use flat price pressure for tariffs, duties, subsidies, and other fees that should directly move the final multiplier
- use supply and demand pressure when the world event should still flow through the market formula
- use population income impacts when the event changes what households can spend rather than what goods cost
- use combination categories when builders want a tagged roll-up sector whose price should track a weighted basket of more concrete underlying categories
- combination categories cache derived prices per market. Data changes invalidate the cache, and the next quote across a scheduled start or end refreshes the whole basket. The regular hourly refresh also remains in place
- to model a supply interruption with finite reserves, use separate open-ended negative influences and dated positive influences on the relevant input categories. Keep the effects on distinct instances so ending one leaves the other dates intact. Check a direct price and a dependent finished good before and after expiry
- for commodities sharing a pile prototype, give each distinct profile a suitable commodity tag. Confirm the profile's market, buy and sell flags, pricing weight and tax with a test purchase. Budget stress does not consume physical shop inventory

### Adding New Currency Patterns
Currency extension should generally stay pattern-driven.

Safest current pattern:

- add or tune divisions and regex abbreviations
- add or tune description patterns and elements
- keep display logic inside currency pattern objects rather than scattering formatting code into consumers

### Adding Shop-Adjacent or Property-Adjacent Systems
If a future feature touches commerce, ownership, or taxation, it should usually integrate with the existing economy hub instead of inventing a parallel flow.

Good current integration anchors are:

- economic zones for time, tax, and locality
- bank accounts for stored value and settlement
- shops for retail movement and transaction records
- property for formal location ownership
- property hotel state for short-stay room rental, deposits, furnished-room checks, and lost-property handling
- FutureProg for permission and selection policies
- item ownership metadata and item ownership FutureProg helpers for portable property, estate assets, and clan-owned equipment
- `cell private property <property>` or `cell private host <type> <host>` for a single persistent private-location controller; use `cell private show|clear` to inspect or remove it

Private-property access is evaluated independently of criminal law. Property controllers recognise owners, leaseholders, their trusted allies, tenants, active room guests, and timed permits. Employment-host controllers recognise all active employment contracts and timed permits. The automatic crime system then asks the local legal authority whether an unauthorised entry is trespassing; `ActLawfully` only blocks movement when that authority says it is a crime.

## Verified Current Limits That Matter During Integration
These are not hypothetical concerns. They affect how safe it is to integrate new features right now.

### Check sale terms and replacement costs together

Volume deals use the actual order quantity. A [replacement-cost goal](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#protect-the-cost-of-replacing-goods) can limit the resulting discount. Compare the final net price with the supplier bill including tax. Allow for the expected batch yield. Decide separately how much change to leave before [transferring till receipts](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#move-takings-into-working-capital) to fund the next order.

### Estates and morgues are zone-shaped workflows
Current economy-world setup now needs to account for both probate and morgue access points:

- economic zones can now opt out of creating new estates entirely with the `estates` toggle
- probate offices expose the player-facing `estate` command surface
- morgue offices expose the player-facing `morgue` command surface
- morgue storage rooms are back-room custody spaces and should not be used as public traffic cells
- [civil probate](Estate_Probate_and_Item_Ownership.md#optional-human-probate-policy) includes primary characters of the configured race and its descendants, even for empty cases. Other NPCs use `NpcEstateProg`. Guests are always excluded

The underlying workflow is intentionally split across economy and legal systems:

- the economic zone owns the probate and morgue locations
- the designated authority owns the report queue. A [civil mortuary](Civil_Mortuary_and_Court_Custody.md) uses civilian bearers and accepts physical hand-in. Other authorities can use the existing patrol response
- estate claim timing is opened either by the normal discovery timer or by morgue intake/admin action
- corpses can still be recovered into morgue storage even when no estate is created, in which case belongings remain on the corpse
- patrol recovery prefers patrols configured for the dedicated corpse-recovery strategy
- probate offices are also where characters create will estates, manage bequests, and collect persisted cash payouts that could not be delivered straight into bank accounts

### Seeder depth is narrow
If a new feature depends on the broader economy existing out of the box, it will probably still need either:

- new seeder work
- a builder workflow that can tolerate a mostly manual economy setup

## Suggested Contributor Checklist
This is inferred workflow guidance, but it matches the current implementation well.

When extending the economy:

1. decide whether the new behavior belongs in an existing bounded context or a new one
2. add or adjust interfaces only when the capability is genuinely cross-project
3. update persistence and migrations for new runtime state
4. integrate with existing factories, loaders, or editable-item helpers where possible
5. expose builder-facing workflows rather than requiring raw database edits
6. update the economy design docs when runtime behavior or command surface changes

## Hospital Security and Integrity Workflow

For [stabilisation and full treatment](../Builder%20Guides/Hospital_Builder_Guide.md#compare-stabilisation-and-full-treatment), check the component rates in `hospital service "<name>"` and available credit in `hospital debt`. Consent and booking explain that each phase uses the rate in effect at its start. The patient sees a receipt for each started bedside phase and a total when the visit ends, including after interruption or cancellation. Starting a phase consumes prepaid credit before increasing debt. The account and request preserve the cost of earlier phases if a later one cannot start. Waived requests bypass the account. Cancellation removes the matching action and retains charges for work already started.

Configure every service's consent policy with `hospital service set <service> consent informed|emergency`. The default informed policy requires an accepting conscious patient and prohibits a third party from enrolling a helpless patient. Emergency presumed consent permits that request. The migration classifies only Stabilisation this way by default.

For an able patient, try `hospital request "Medical examination" for <patient> cash`. The patient can inspect the two-minute offer with `accept ?` and answer with `accept hospital` or `decline hospital`. The requester pays cash or presents an authorised bank item. A `debt` request charges the patient's account. Changing the fee or target, removing the card or leaving the original room can invalidate an offer. A payment and linked task appear only after successful acceptance and booking. Both players receive the same number. Follow [the two-player walkthrough](../Builder%20Guides/Hospital_Builder_Guide.md#arrange-an-examination-for-another-patient) to check each side.

Before billing, hospital availability validates the complete supply action plan. Loose explicit equipment, implicit treatment items, and IV/blood supplies require an available orderly or another worker with both supply authority and the hospital-supply capability. A doctor can progress a fully staged theatre bundle without that capability. Equipment mutation remains a hospital-manager operation, but a manager must also hold the combined authority required by each affected Active or Satisfied automated stock goal.

On terminal completion or cancellation, resource cleanup is derived from the persisted request task, not the cancelling player. Only request-recorded IV container ids return to storage. Likewise, cancellation terminates only staged surgical effects tagged with the exact request id, never a different request or ordinary surgery for the same patient.

## Restaurant Builder and Service Workflow

After changing a kitchen or dining area, save and check the restaurant again after a restart. Confirm every room role, designated table and storage assignment. Changing a storage role should leave the other roles on that container intact.

Create a restaurant with `restaurant create <name> <economic zone>` in an otherwise unassigned cell. It is a shop immediately, so finish the ordinary shop setup first: currency, merchandise, stock or stockroom, taxes, tills or virtual cash, and any bank account/payment-item configuration the establishment needs. Then configure its service footprint with `restaurant cell add|remove <service|internal|kitchen> [here|<cell>]`. Mark bathrooms and similar in-house areas `internal`; they remain within the service boundary without becoming table-service spaces.

Place real furniture in a service cell and register only items that have both `Table` and `Container` components: `restaurant table add <item>`. Add existing shop merchandise to the menu with `restaurant menu add <merchandise>`. Toggle a menu entry inactive with `restaurant menu set <item> active` before changing `mode`, `prep`, `craft`, `plate`, `package`, `dinein`, `takeaway`, or `desc`, then toggle it active again once its compatibility validation succeeds. The outer bag is not a menu-item choice: set it once with `restaurant set takeawaybag <prototype|none>`. Configure physical containers in a kitchen cell with `restaurant storage add|remove <ingredients|tools|servingware|takeawaycontainers|takeawaybags> <container>`; a container can have more than one role. Activation validates the configured craft output, opening capability, and each required real container. `restaurant set handling|batchwait|cleanup <timespan>` tunes ETA, coordinated service, and the default two-minute empty-plate sweep. `restaurant set automation` and `restaurant set simulate` are administrator-only toggles; enabling both is the explicit opt-in for non-real crafting fallback.

Assign chefs and servers through ordinary shop employment, or use the restaurant shortcuts `restaurant chef <target>` and `restaurant server <target>`. A clocked-in employee uses `restaurant service list` to find queue ids; a chef uses `restaurant service prepare <order> [with <crafted item>]`; a server uses `restaurant service serve <order>` and `restaurant service clear <table>`. Managers can record `restaurant service cancel <order>` and refund a present orderer with `restaurant service refund <order> <amount> [payment]`; cancelled and failed lines waive customer liability but retain their prepayment/refund audit. NPC worker AI and PC employees act through this same persisted queue: a capable chef walks to the kitchen, starts/resumes the real craft, supplies its actual output, and puts reusable craft tools away in assigned tool storage. In the kitchen, staff reuse configured servingware, inner packaging, and bags where available. A capable server moves directly to the table, silently performs the native `PUT`, and then emits the configured serving emote so observers do not receive a duplicate placement message. On cleanup it gathers all eligible empty plates, bundles compatible ones, carries the bundle back to the kitchen, and unbundles it into servingware storage; items that do not fit are dropped on the kitchen floor. Restaurant service templates are emitted locally from the chef or server's actual cell, including for unpossessed NPC staff. A plate being carried remains part of the recoverable service state, so the next AI tick can finish that handoff rather than treating it as missing. If automation is disabled or no appropriate worker exists, queued orders stay visible with their revised ETA rather than being silently completed.

Use `restaurant emote list` to inspect the restaurant's visible service templates. A manager may use `restaurant emote <chefstart|chefopen|chefplate|chefready|serverserve|serverclear|serverreturn> <emote>` to theme a venue, or use `default` as the final argument to restore one. The normal emote grammar applies: `@` is the current chef or server and `$0`, `$1`, `$2` are the relevant dish/container, recipient, and table where that moment supplies them. Use this for polished service language, a house catchphrase, or deliberately rough presentation without duplicating the NPC service logic.

Players use `menu` to inspect merchandise-type menu groups, service method, availability, price, and current estimate. `order table <table>` starts a new session or requests entry to an occupied session. `order <item> [quantity] [for <participant>]` is dine-in and charges the placing character's liability; `order takeaway <item> [quantity] [cash|credit <account>|with <payment item>]` is prepaid. `bill`, `bill pay mine`, `bill pay all`, `bill pay <amount>`, and `bill split equal` handle visibility and settlement. Once the entire bill is paid, `bill close` prevents any further orders at that table but leaves queued food deliverable. Participants may move throughout the restaurant's configured cells without losing service; only leaving the restaurant ends participation. An equal split is advice only; it never rewrites the recorded orderer/debtor. Ready takeaway items for the same recipient are packed into their restaurant-wide outer bags as one delivery. Packing searches have fixed size and work limits; large or difficult deliveries may use additional bags while preserving every item and respecting bag capacity.

A restaurant manager can maintain crafting inputs with `goals draft new restaurantingredients <description>`, then `goals condition restaurantstock <meal-count> [from <shop|any>] [max <amount>]`, followed by the normal goal finalisation. This native goal owns its generated purchase and delivery steps: it derives requirements from active craft-backed menu entries and puts acquisitions into configured ingredient storage. Configure ingredient storage before activating the goal, and correct any reported unsupported craft-input types instead of adding manual steps to the goal.

Orders accept at most `RestaurantMaximumOrderQuantity` servings, default 100; the setting is clamped to 1–1,000. A customer must finish or cancel existing orders before their unserved quantity at the restaurant can exceed 1,000. Managers should review failed legacy orders with unsafe quantities and refund preserved prepayments through the normal recovery workflow.

## Admin Economy Analytics Workflow


Administrators use `economy` as the reporting umbrella:

- `economy` with no subcommand displays help and never starts a live census. The help warns that live reports include persisted offline holdings and can take noticeable time on very large worlds, keeping an exploratory or accidental command from running the most expensive report on the game loop.
- `economy summary [<zone>|all]` explicitly requests current broad supply, PC-controlled share, last-day exchange and movement, snapshot state, trend direction, coverage, warning count, PC-accessible job postings, employed/free NPC totals and last-day PC employment income.
- `economy employment [<zone>|all] [details]` reports open PC-accessible jobs across legacy listings and host openings, finite vacancies and unlimited postings, unique employed NPCs, free job-seeking NPCs and host vacancy totals. Role rows cover host employment; free-worker capability rows can overlap. `details` adds up to 100 hosts and 100 openings, including employer, role, system, posting ID, applicant restrictions and remaining positions. A free worker is a loaded, living NPC configured to search for work with no current job; it does not mean every employer can hire them immediately.
- The staff employment report also counts queued, assigned or running, and blocked shop tasks. Shops needing review have a blocked task or a failed or blocked manager goal. A past spoiled batch can already have a replacement, so historical failed tasks do not contribute. The first ten affected shops appear by default. Use `details` for up to 100 shops with outstanding work, with affected shops first. Goal IDs are local to a shop. Use `employment shop <id> goals show <goal>` and `employment shop <id> tasks diagnose` to investigate. A failed goal can remain after the last task has ended.
- Staff reports use the current boards for loaded shops and read persisted statuses in batches for unopened shops. Taking a snapshot or producing a background digest does not scan shop boards for these warnings.
- `economy income real <day|week|month> [<zone>|all] [<currency>]` and `economy income mud <zone> <day|week|month|period> [<currency>]` use the existing volume windows and show PC job pay, project pay, clan paydays and their total. These are collected/settled payments, including host cash wages made claimable, rather than projected salary or unpaid accruals. Amounts count direct PC recipients, not PC-controlled employers or institutions. MUD windows mean the current calendar day, seven-day year bucket, month or financial period, as with `volume`.
- Additional `economy trends` metrics are `jobincome`, `projectincome`, `clanincome`, `pcjobs`, `employed`, `free`, `vacancies`, `positions`, `doctors`, `managers`, `freedoctors` and `freemanagers`. Income points are rolling real-day totals; count points are current census values. `pcjobs` counts PC-accessible postings, `vacancies` counts host postings and `positions` counts host vacant positions. `doctors` means the MedicalWorker role; free specialists use the corresponding medical/manager AI capabilities. Count trends reject currency filters. Global employment/income trends use only global snapshots; a zone requires snapshots taken for that zone. These metrics begin with new captures and have no historical backfill.
- `economy money [<zone>|all] [<currency>] [details]` reports each money layer and control bucket; `details` adds the largest custody records and malformed/ambiguous entries.
- `economy volume real <day|week|month> [...]` uses UTC ranges. `economy volume mud <zone> <day|week|month|period> [...]` uses persisted zone calendar and financial-period keys and therefore requires a zone.
- `economy trends <supply|exchange|movement|pcwealth|reserves> [...]` reads durable snapshots. When collection is disabled it still displays retained history and explicitly reports the disabled state.
- `economy wealth [...] [top <count>]` keeps directly attributable PC wealth separate from shared PC-controlled institutions/property and reports median direct wealth, top-decile share, and the Gini coefficient.
- `economy risks [<zone>|all]` flags reserve shortfalls, overdraft liabilities, ambiguous/unclaimed physical cash, stale history, and disabled collection. It and the warning count in `economy summary` include a single `shop-work` warning if any shops in scope need review.
- Linked Admins can use `/economy digest enabled:true` in Discord for private alerts on reserve shortfalls, restored coverage and overdue scheduled snapshots. See [Discord Remote Operations](../Core/Discord_Remote_Operations.md#economy-risk-digest).
- `economy snapshot [<zone>|all]` takes a labelled manual snapshot only while collection is enabled.
- Checking employment or taking a snapshot leaves unused employers uninitialised. An employer without saved employment records still appears with zero jobs. A staff board can be created later when gameplay first needs the full employment state.
- To investigate a slow snapshot, a senior administrator can run `debug performance on`, take one manual snapshot and read `debug performance`. Compare `SnapshotHoldings`, `SnapshotVolume`, `SnapshotEmployment` and `SnapshotWrite` with `SnapshotManual`. Use `debug performance reset` before repeating with the same scope, then `debug performance off`. Each manual capture writes history. To observe automatic work without adding a manual row, leave monitoring on until the scheduled capture and check `SnapshotPeriodic`. A digest check alone does not indicate a capture. See [how to read the timings](../Core/World_Callback_Execution.md#synchronous-persistence-profile).

All reported money is currency-formatted rather than shown as raw base units. A row's native amount uses that row's currency description pattern. Aggregated global values are converted into and described by the configured global display currency, so changing the display currency never rewrites snapshots or ledger records.

Reports and manual snapshots require Admin. `economy config` is readable by Admin, while `economy config snapshots <on|off>`, `economy config interval <timespan>`, `economy config rollover <on|off>`, and `economy config currency <currency>` require High Admin. The interval rejects values below one hour, and the display-currency command rejects currencies with a zero global-base conversion factor. Changes persist immediately in static configuration and require no reboot. `EconomyAnalyticsGlobalDisplayCurrencyId` defaults to `0`, which selects the world's first currency until an administrator explicitly chooses one; a legacy zero-conversion first currency is skipped for the first currency that can actually represent a global value. Turning collection off prevents baseline, periodic, rollover, and manual writes while preserving old snapshots; turning it back on creates a baseline only if no history exists, otherwise the previous periodic cadence remains authoritative.

Live-census commands remain synchronous because they combine current in-memory economy state with persisted offline currency. Their database work is bounded to relevant currency ancestry/custody rows, bank-owner classifications are batched without loading character objects, ledger volume is aggregated server-side, and summary risk analysis reuses the report's existing census. Durable trend queries order and limit their grouped SQL result before constructing runtime points so they remain provider-translatable.

Business operations should call `IEconomyAnalyticsService.RecordActivity` once at their semantic completion boundary. Shop sale/purchase/refund/tax records are captured centrally by `IShop.AddTransaction`; bank account transfers record one transfer after settlement. Living-recipient currency gifts record at the prepared currency commit boundary only when `EconomyAnalyticsCashGiftsEnabled` is enabled. This static setting defaults to `false` so repeated coin exchanges cannot generate unlimited gift rows by default; enabling it accepts that storage cost and includes gifts in gross-movement reports. Other activity collection is unaffected. New services, rent, property, auction, wage/project, clan, tax, legal-payment, source, and sink paths must use the same entry point rather than inferring volume from paired bank or virtual-cash ledger legs.

## FutureProg Reference Conversions

For scripted wagers, inspect `cantransfercurrency(currency, amount, from, to)` before play, then settle the net amount with `transfercurrency`. Both use actual held cash and native exact-denomination/capacity rules. Preflight is not a reservation; settlement can still refuse if participants changed. Announce payment only after settlement succeeds. Never replace a refused transfer with `givecurrency`, which creates new money.

For scripted barter, select real held stock with `targethelditem(owner, viewer, keyword)` and call `exchangeitems(giver, offered, partner, requested)`. Both custody changes commit together before native callbacks. Put eligibility, valuation and source dialogue in the command prog, then emit its exchange echo after success. Gifts can use `giveitem`; no shop or merchandise record is required for one-for-one barter. Post-commit callback exceptions must not trigger an automatic retry of either cash or item actions.

Builders can resolve shops, markets, market categories, properties and economic zones using `toshop`, `tomarket`, `tomarketcategory`, `toproperty` and `toeconomiczone` with an ID or name. `tobankaccounttype` accepts a global ID or a bank followed by an ID/name; `tomerchandise` similarly takes a shop for scoped lookup. Property keys, leases, lease orders and sale orders have numeric-only `To` aliases. Missing lookups return null of the declared type. These are read-only reference lookups with no persistence or transaction changes.

See [Reference Conversion Functions](../Core/FutureProg_Type_System.md#reference-conversion-functions) for the complete conversion audit and characteristic overload contracts.

## Manual FutureProg economy values

`setmarketknowledge(character, market, [muddatetime,] difficulty)` returns a Boolean and shares the validation and persistence of `market knowledge <target> <timestamp> <difficulty>`. Use a named difficulty or an integer from 0 through 10. Omit the MudDateTime to use the market's current time. A backdated assignment ages from the supplied instant. This is an explicit state change, suitable for authored rewards or penalties. See [staff and prog examples](../Builder%20Guides/Market_Knowledge_Builder_Guide.md#set-knowledge-for-a-character).

The [shared argument resolver](../Core/FutureProg_Type_System.md#shared-manual-argument-resolution) resolves bank accounts in the caller's gameworld by global account ID or bank name/code plus account number. Bank-code prefixes must be unambiguous; inactive accounts remain valid references for inspection and scripting. Explicit `null` is distinct from a failed lookup. This performs no banking transaction and changes no banking persistence.

## Prog-authored liquid and animal vendors

For a container with capacity 1 and volume 0.95, a refill priced at 3 per 0.05 volume costs 3. A volume of 0.9499999999 needs slightly more liquid and costs 4.

Use `liquidrefillcost` to display a full-refill quote and `purchaseliquidrefill` to repeat validation and settle the same purchase through native held cash. Prices use native currency base units; choose the source unit volume explicitly. Refill prices round the final prorated amount up to a whole base unit. The seller supplies unlimited configured liquid through this helper, so finite-stock content needs a different supply workflow.

Use `purchasenpc` for an explicitly priced approved simple NPC template and inspect its returned character before further actions. It delivers an animal beside the buyer; native mounting, permissions and size rules remain separate. It creates no ownership record or replenishing population spawner. These prog interactions supplement ordinary permanent shops without creating NPC-owned shops.

## Prog-authored wagon depots

Wagon depots can use ordinary unconnected rooms, persistent item registers and physical bearer tickets. The Armageddon import records the exact wagon and depot on its chit and the exact chit on the wagon; it checks both references and the stored location on collection. `purchasevehicletransfer` joins native held-cash settlement to empty-vehicle relocation. The imported fee is 50 bits on collection, with no fee on lodging, daily charge or repair service. Occupants, including offline compartment residents, block storage; draft animals are unhitched and remain at the frontage.

### Automatic loan payments

Players enable automatic repayment with `loan autopay <loan id> from <account>`, inspect it with `loan autopay <loan id>`, stop it with `loan autopay <loan id> off`, and request an immediate attempt with `loan autopay <loan id> retry`. The account must be active, use the loan currency and permit the borrower to withdraw. Enabling the mandate authorises future amounts due and applicable bank withdrawal fees, including while the borrower is offline. Balloon loans pay automatically at maturity. Existing loans have autopay off until the borrower enables it.

The game checks enabled mandates approximately once per real minute against the zone calendar. It attempts the full amount currently due, including arrears, through the same guarded settlement as a manual repayment. Failed attempts make no withdrawal and leave the loan due. Automatic retries occur on the next game day or when a new instalment becomes due. A borrower can pay manually, refill or replace the account, or use RETRY sooner. Account authority, currency, fees, balance and bank reserves are checked again on every attempt.

An unresolved failure appears on the statement, when the failure reason changes for an online borrower, and on login while a payment remains due. Paying all arrears clears the failure. Death, probate and collateral recovery stop automatic withdrawals. An accepted refinance carries the mandate onto the replacement loan. Mandates, retry dates and failure reasons are stored with the loan's signed terms and survive restart.

## Municipal warrants and receipts

Use [the council roll](../Builder%20Guides/Municipal_Council_Builder_Guide.md) to decide which exact transfer is authorised. After the vote closes, the treasury checks the approving motion, the current pay period, the unspent allocation or reserve, and the receipt. Both the appointed custodian on duty and authorised players use the same financial checks. An expired resolution cannot shadow a later one with the same terms. See [municipal finance](Municipal_Finance_Runtime.md) for the order, payroll and tax flows.

When a messenger collects a duplicate with `municipal duty serve <number>`, the directions name the receiving station. A prompt to check a paper's next step names the clerk's location. Both use the [room title visible to that reader](../Markup/Room_Description_Markup.md#progconditionwhen-truewhen-false), even when the counter is in another room.

## Public purchase requests

Use [workshop logistics](Employment_Workshop_Logistics.md#public-first-refusal) for authoring. An independent supplier claims a local order, obtains the goods at their own expense and returns to the buyer. Ordinary customer prices, negotiation and taxes still govern sourcing. The advertised payment stays fixed while the claim is valid. No purchase advance, salary, reimbursement or delivery deposit is generated. Use `list buying` and `sell` for ordinary finished goods buybacks.

## Commercial work and ongoing supply

See [commercial contracts](../Builder%20Guides/Commercial_Contracts_Builder_Guide.md) for worked examples. `orders` shows available local procurement, `orders commissions` lists published one-off work, and `orders agreements` lists standing policies. A personal supply claim transfers a matching lot for the agreed payment. An account-funded agency purchase uses the principal's reserved funds at a named supplier and pays a separate fee. A commissioned transaction does not create a salaried job.

A [freshness requirement](../Builder%20Guides/Commercial_Contracts_Builder_Guide.md#freshness-at-handover) combines the stricter limits of a new purchase task and its commercial terms. The same effective hours apply in supplier selection and on delivery. A paid lot that falls short stays accountable. Returning it to a shop for review gives the principal the physical goods off display. The return and the reasoned loss settlement are separate journal events. Rejection alone creates neither a new spending authority nor a successful delivery.

A standing shop policy intercepts matching requirements only. A preferred opportunity passes to the public when its window expires or all eligible preferred contractors become unavailable. Only then can the public window expire into the existing employee plan. An explicitly scheduled institution creates a bounded commitment of its own. Delivery can place goods in a room, consume them, recognise an abstract reserve or split physical goods from consumption. A recorded completion can invoke a game-specific FutureProg after commit.

Use the commission journal and related shop sale, advance or employment reference when reconciling an interruption. An expired claim with paid goods does not issue another purchase. A worker holding commissioned goods can still deliver or return them for review. A failed or missing handover must be resolved separately from a cash advance. Only a recorded loss releases the hold on a missing paid lot.
