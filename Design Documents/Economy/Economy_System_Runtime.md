# FutureMUD Economy System: Runtime

## Scope
Persisted employment action payloads retain their historical `DestinationCellId` and `RoomCellId` JSON fields while code uses Room names. Craft station version 1 likewise retains `CellId`, including inside craft-v2 reservations; new typed craft location references use `Room:v2`. These spellings preserve saved plans and reservations rather than introducing another live location type.

This document explains the verified current runtime implementation of the FutureMUD economy system.

It focuses on the code centred on `MudSharp.Economy`, but also includes the adjacent runtime surfaces that are required to understand or extend that subsystem:

- interfaces in `FutureMUDLibrary`
- concrete runtime logic in `MudSharpCore`
- persistence models and migrations in `MudsharpDatabaseLibrary`
- loading and scheduling in `MudSharpCore/Framework/FuturemudLoaders.cs`
- command, FutureProg, effect, and game-item integration points

This document is intentionally current-state focused. Where it includes forward-looking guidance, that guidance is called out as inferred rather than presented as existing behavior.

## Layered Shape

### Ongoing jobs and service pay

`jobs` and `job preview` display the starting clan pay scale separately from any direct job wage. A post funded entirely through its rank or appointment shows the clan scale alone. The preview uses the same effective rank and grade as a new hire, shows the next clan payday and explains collection. The clan pays each held position once, including when a member takes another job.

The eligibility prog must return true. Browsing, applying and confirming can each evaluate it. After a successful hire, `ActiveOngoingJob.BeginJob` raises `CharacterStartedJob` on the employee with the employee, listing ID and active job ID. The listing, character and gameworld already hold the new job. Loading a saved job does not run `BeginJob`.

`startjob(character, listingId)` is the immediate hire path for a script that has already obtained consent. It requires a persistent character in one of the listing zone's job finding rooms and a positive integral listing ID. It rejects missing, unposted and archived listings and duplicate active hires, then calls the normal eligibility check and `ApplyForJob`. The hire supplies the same membership, project and start event as a confirmed application. A rejected call returns false.

A job that supplies a clan position uses the effective rank, including an appointment's minimum rank. First hire and rehire take an explicit compatible grade or the lowest paying grade at that rank. An unpaid rank can have no grade. Rehire uses the archived record, retaining debts and payroll history. An existing independent member keeps their original join date and appointments. When several current contracts grant the same membership or appointment, only the last grant ending can remove it. Dismissal by a clan official releases the job's claim over a later independent reinstatement. Archived records confer no active membership or privileges and accrue no new salary or appointment pay. Only the former member can claim their own outstanding balance via `payday`.

Supplementary pay records a debt. For a clan, a successful credit adds a payroll accrual and respects the full backpay cap. For an ongoing job it adds to `BackpayOwed` in the listing currency. The job heartbeat draws available listing funds first, then draws up to the available limit of an active account in that currency. It persists both the reduced funding balance and the worker's reserved `RevenueEarned`. A worker can collect that balance via `job payday` even after leaving. Outstanding debt keeps a completed job on file. Late funding restarts its ordinary collection window without changing the original end date.

### Commercial advances

A permanent shop can opt into employee purchase advances. `CommercialAdvancePolicies` holds one limit, currency, skill and mode per shop. A drawing snapshots currency and skill. The shop and worker can have one unsettled account together. An offer reserves no money. Collection rechecks authority, the deadline, policy and working cash after task reservations. It debits the virtual working balance and places actual currency with the employee or on the floor if necessary. Returning coins credits the working balance. Both use the guarded cash settlement path. Spending the coins is ordinary gameplay.

`CommercialAdvances` stores the revision-checked statement, retained versions, dates and review journal. A sale by another shop in the same currency to that character since collection can supply a slip. Attaching it permanently consumes that sale reference in `CommercialCounterfoils`, even after withdrawal. The value includes transaction tax. The goods label comes from the merchandise listing at attachment. This proves the recorded sale value, not the means of payment, delivery, purpose or ultimate disposition. Free declarations have no supplier record. A submission must reconcile principal to actual returns plus active declarations. Neither filing nor acceptance transfers value or adjusts tax, payroll, lending, stock or trade records.

Ordinary participants see statements and decisions. Staff history also includes private revisions and actor IDs. Alteration and concealment require current employment and positive skill. A saved difficulty prevents repeated examinations by the same reviewer from rerolling the evidence. A discovered hidden slip can be checked against the supplier, including after acceptance. Review creates evidence only. No offence or penalty is generated. Preserve the issuing and supplying shops for historical review. Changing the issuing currency requires staff reconciliation.

### Documentary evidence and repayment

An opted-in [court](Law_System_Runtime.md#documentary-proceedings) can take authenticated extracts from these accounts. `IDocumentaryEvidenceSource` projects the selected public submission and observed comparisons. Signatures preserve the acting character, role, contract where applicable, time and place. A return can have different preparers, signers and messengers. A sale shared by exhibits is a single underlying transaction. A later correction leaves existing exhibits intact. The court cannot read hidden revisions, check difficulty or the staff journal through this interface.

Advances use a stable `advance/<id>` cash reference. A separate till extract checks the debit and all credits against that account, including when the employee never submitted a statement. A genuine cash movement establishes payment only. Older accounts without a verifiable signature or matching cash entries remain readable but cannot supply the missing proof.

After acceptance or a final court order, `advance repay` accepts accessible coin from the recipient at the issuing shop, even after dismissal. Actual returns and repayments share a running credit. The most a final order can recover is the principal less the court's permitted expenses and everything already returned, with a floor of zero. A provisional order moves no money. The cash transfer, change, ledger credit and advance revision share the existing settlement boundary. An embezzlement fine belongs to the legal authority. Tax assessments, credits and payments continue to belong to the shop.

### Sales tax declarations

A zone can use self-assessment for selected permanent shops. The [operator workflow](Economy_System_Workflows_and_Integration.md#filing-and-reviewing-sales-tax-returns) explains enrolment and powers. A null `EconomicZones.SalesTaxOffice` retains immediate assessment. The office stores filing terms, appointment posts, shop policies, contract delegations and due-date allocations. The allocations identify parts of the ordinary outstanding sales balance. Never add them to that balance.

* **Checkout.** An enrolled sale or recognised refund still books its actual consideration and signed tax. The transaction's nullable `SalesTaxEvidence` retains the merchandise wording and classification at checkout. A positive charge is taxable. An available quote distinguishes an exempt sale from an applicable duty rounded to zero. Without that evidence a zero charge is unclassified. The booked amount, including original rounding, is authoritative. The zone defers assessment for participating checkouts. Existing debts, immediate sales and non-sales taxes continue through their usual paths.
* **Close.** In the financial close transaction, copy marked receipts in the same half-open UTC interval into one revision-checked `SalesTaxReturns` row per zone, shop and closing period. Existing sales before enrolment remain immediate. This copy survives transaction summarisation and period pruning. Internal commercial reports retain actual sales tax. Public zone revenue includes assessed duty only. The close creates either a standing honest return or an unfiled draft. A filing window, payment date, review expiry and skill are frozen using the zone's game calendar. Terms apply at close. Due dates are measured from the closing boundary.
* **Filing.** The books stay unchanged. Each filing keeps its preparer, signed schedule, signatory and lodgement. Edits invalidate a signature. Unfiled drafts are superseded by the original figures at the deadline, checked on the calendar day tick, the hourly tax sweep and access. A filing creates an assessment, never a second sale or cash transfer. Each return distinguishes cash remitted, credits applied, duty forgiven and credits issued. A loss credit left after profit tax, or a refund after a shop suspends filing, covers the oldest sales liabilities first. It clears any covered instalments even in a period with no new assessment. The zone saves new allocations with the tax balance and folds them into the return at the next period close. A downward revision cancels unpaid duty and forgiveness before releasing any previously settled value as a credit. A queried correction awaits an explicit decision. An unresolved query does not suspend the existing debt or extend the limitation period.
* **Settlement.** Only the assessment delta changes the ordinary tax balance and a retained revenue summary. Payments use the usual manual, employment and automatic paths. Previous liabilities settle before dated instalments. Downward adjustments extinguish that instalment first, then offset other sales debt and carry remaining credit. They cannot draw money from the zone treasury. A claimed allowance or omitted receipt cannot create a negative assessment beyond a recorded net refund. The sales tax assessment is independent of the shop's existing profit tax computation.
* **Evidence.** Filing versions and private revisions are stored separately from the ordinary civic view. An examiner gets a saved result per submission. Falsification leaves a persistent difficulty per source line. Actual discrepancies are visible after authorised inspection. An advance-linked counterfoil is available at the purchasing shop to an inspecting officer. A mismatch, unanswered request or late payment records no crime. Staff can inspect the private journal.

The issuing zone and shop must remain available to service and review the returns. Suspension stops new deferrals and retains the filing and payment history. Currency conversions, calendar resets, shop moves and destruction are guarded where they would invalidate those records.

### Institutional lending

When loan servicing needs a missing economic zone or currency, the diagnostic identifies the missing record by ID. The engine does not substitute a different zone, calendar or currency.

A bank or shop lends its own available funds through a published product. Each contract records borrower identity, creditor, currency, dated instalments, signed terms and collateral. An application keeps its number through acceptance, repayment and recovery. Refinancing records the replacement number. A unique security key prevents a second pledge. Postings retain each payment's principal and interest allocation.

Loan advances, confirmed repayments, surplus and sale-proceeds withdrawals, purchase mortgage closings, recovery auction completion and loan-related probate servicing settle in a private database transaction. A rejected posting restores the live coin piles, balances, title, pledged-item custody, auction state and participating estate records before the game resumes. Bank history and item notifications become visible after commit. If MySQL loses the reply to COMMIT, the game thread waits for the database and checks the unique posting for that operation before it resumes commands and saves. A server restart loads the outcome recorded by MySQL.

The zone calendar drives simple interest and due dates. A balloon has no interim minimum. Other products can require interest alone or interest plus a fixed principal amount. Each missed instalment keeps its due date and grace deadline. The borrower must accept a proposed pause or replacement schedule.

The bank balance sheet includes loan principal and interest receivable. Economy holdings distinguish receivables, debt and surplus. Advances and repayments are transfer activity. Realised shop interest enters net profit at financial close. A zone can configure the `bankinterest` profit tax to withhold a percentage of realised bank interest. See the [lending design and worked examples](Lending_System.md).

Cash-funded shops can use their virtual float and physical register coins. Account-funded products use the shop's nominated bank account. A foreclosure is held if a pledged property has acquired a hosted business. An estate is created for a deceased borrower whose only remaining asset is collateral already at recovery auction, and finalisation waits for that auction.

Retained goods enter bank assets and economic holdings at their settlement appraisal while the lender owns the item. A shop stocking a retained pawn uses the principal recovered plus funded borrower equity as its cost. This recognises the remaining margin through ordinary sale accounting. Pawn counters accept individually identifiable durable goods. Currency piles, bulk commodities, stacks and filled containers cannot be pledged.

Pawn appraisals convert item condition to 15 significant decimal digits before applying it to the prototype value. For example, a prototype worth 100 base units at 95% condition appraises at exactly 95 when the currency conversion is 1. The same valuation is used when the borrower accepts the offer.

### Currency pile prototypes

The generic currency pile prototype remains an empty, system-created pile. A system-only currency pile prototype may instead store both `DefaultCurrency` (currency ID) and `DefaultAmount` (invariant-culture decimal) in its component definition. These values are validated on load, including exact positive coin representation. Only newly created instances receive the configured coins; loading persisted coin XML and copying an existing item retain their existing contents. Explicit currency pile creation and previews use only their supplied coin counts.

### Commercial appraisal and false quality

Public appraisal of a treatment sample reads the remaining uses and original capacity from one verifiable pool. This read does not run treatment recognition, inspect the medication or change the valuation rules. Unlimited, stacked, multi-pool and unverified supplies have no certifiable finite balance.

[Commercial appraisal](../Builder%20Guides/Commercial_Appraisal_Builder_Guide.md) is opt-in. Commercial check 247 values the selected quantity or weight using a global reference, apparent grade, condition and the observer's currency. The older physical check remains available for seal impressions and calibration. A quick evaluation reuses a remembered assessment. Only deliberate inspection rolls for fresh information. Visible contents count once, with unknown prices omitted from totals.

The saved `AppraisalJudgement` holds a sample, outcome, bias and UTC expiry. A persistent `FalseQuality` effect holds the impression identity, apparent grade, difficulty, creator, time, optional skin revisions and purchase evidence. `RecognisedQuality` records a character's discovery of that impression. These records contain no room references. Functional item quality and ordinary skins continue to govern performance. A configured buyer may adjust its buyback by perceived workmanship before deal and haggling adjustments. An authorised inspector's later discovery of an undisclosed overstatement can invoke a sale-specific callback. Acknowledgement and duplicate suppression use the original purchase reference.

### Optional active haggling

Haggling is a whole-game opt-in (`HagglingEnabled=false`). Shops can opt out independently. `HaggleTraitId` selects a builder/seeder-owned skill; `HaggleCheck` uses its `variable` trait expression with the normal improving Skill Check template. Enabling haggling does not create or grant a skill and requires no NPC shopkeeper.

`HaggleNegotiationScope` defaults explicitly to `Shared`; `PerDirection` supports independent shop-sale and shop-buyback windows. The transient `HaggleNegotiationAction` is a blocking timed action (20 seconds by default). A completed action makes exactly one check at the saved next difficulty. Every result replaces the prior terms, including neutral and adverse outcomes. The next attempt is two difficulty stages harder, capped at Impossible. Attempts at Impossible are refused. Cancellation, disconnect, logout, invalidated eligibility, a mode change during the action, or expiry during a retry produces no roll or durable change. Concurrent negotiations across shops and instances of the same character identity are refused.

Customer identity owns two saving effects: `HaggleShopNegotiationState` and `HaggleShopPriceEffect`, keyed by stable shop ID and scope. Both store the same absolute UTC expiry. They are unscheduled saving effects: UTC comparisons govern applicability and expired records are pruned together on access, or discarded during load. Their serializers are classified in the audited persistence effect inventory; shop IDs and narrative reasons are not room references. Offline time never pauses the window. `HaggleWindowDurationHours=6` is the only duration policy; shops have no duration override. The first completed result (or employee-created terms) starts the window. Retries and employee replacements preserve its original expiry. Mode migration uses the highest surviving difficulty, highest attempt count and earliest surviving expiry, preserving each direction's existing terms until that expiry.

Per-shop `HaggleSettings` persist in `Shops.HagglingConfiguration`; missing configuration loads engine defaults. Bounds default to 10% favourable and 20% adverse in both directions, with Normal difficulty from the global fallback. These are tuning defaults, not recovered setting-specific rules. MajorPass/Pass/MinorPass use 100%/65%/30% of the favourable bound; MinorFail is neutral, Fail/MajorFail use 50%/100% of the adverse bound. Shop merchandise exclusions bypass terms. Settings, explicit ordinary-employee pricing grants, manual replacements and manager clears retain the latest 100 audit entries in shop configuration.

Pricing applies existing deals first, then the signed percentage to the pretax unit (or commodity pricing-weight unit). Negative sale adjustments discount customer purchases; positive buyback adjustments increase customer payouts. Negotiated pricing has a one-base-currency-unit positive floor. With haggling enabled, non-excluded buybacks also remain below the lowest possible tax-exclusive resale price, considering all active merchandise-compatible sale/volume deals, other customers' eligibility, the shop's maximum allowed discount, integer truncation and `HaggleMinimumSpread` (default 5%, constrained positive). If no positive safe buyback remains, the sale is refused. Catalogue prices and global deals are never mutated.

Quotes, affordability, payment, supplier costs and transaction records use the same sale calculation. For ordinary rules, combine applicable taxes per pricing unit and round to the nearest multiple of the smallest positive coin used for change, breaking ties away from zero. For weighed sales, prorate the unit price and tax by the actual weight. For taxable sales round the pretax amount up to a whole multiple of the smallest change coin and the final tax to the nearest multiple. A price of 12 per kilogram with 5% tax and a one-unit coin costs 13 per kilogram. Half a kilogram costs 6 plus 1 in tax. A 310 g portion costs 4 plus zero tax. A currency without change coins retains base-unit rounding of ordinary unit tax and decimal weight proration.

A VAT or flat tax with a threshold, minimum or increment uses its unrounded rate for the whole sale line. Exempt lines below the settled pretax threshold. Round positive tax to the nearest configured increment and enforce the minimum, raising it to a multiple of that increment where needed. The shop adds these assessments before final coin rounding. The final tax goes to the sale record and zone liability, and the customer pays the sum of the settled components. Partial credit deliveries reuse the authorised terms for the quantity released. Buyback rates are separate.

A cash purchase total or buyback payout that the currency's cash denominations cannot represent exactly is refused before item, cash or transaction mutation. Bank and credit payments can still settle fractional untaxed prices and buybacks. Credit-account deal eligibility uses the account owner while terms use the actual customer, including commodity purchases and restaurant orders. Stock, ownership, condition, payment, trading and lawfulness checks remain in their normal paths. `HaggleResult` and `WitnessHaggleResult` expose customer, shop, scope, outcome, both signed adjustments and optional issuer for builder hooks or optional AI responses.

### Replacement costs at checkout

An active or satisfied `profitability` manager goal sets a minimum for each named merchandise line. The shop evaluates the highest applicable minimum after deals and negotiated terms and before calculating sales tax. The same protection covers counted sales, weighed purchases, menu merchandise, employment purchases and virtual shoppers. Buybacks, the catalogue price, automatic reorder costs and the regional market retain their own settings.

Expected unit cost is the fixed cost per attempt plus the supplier bill per attempt, divided by the product of normal batch output and expected yield. Multiply that cost by one plus the target markup. Counted articles round the resulting minimum up to a base currency unit. For bulk goods the target applies to the configured pricing weight and the usual commodity rounding and proration apply. A supplier bill uses the public tax-inclusive quote for the requested count or mass. This includes public volume deals and the supplier’s own protected prices. It assumes no individual bargaining terms, employee discount or credit arrangement.

Quotes bind the currency, merchandise and goods. Changing the output pricing weight requires review. Supplier weights can change because the input records an actual mass. Missing or mismatched sources, cycles and excessive recursion make a protected quote unavailable. Inspect `shop goals show <id>` for the reason. A quote neither orders nor reserves stock. The ordinary purchase path still checks stock and access. [Set a markup on replacement cost](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#protect-the-cost-of-replacing-goods)

### Surplus till cash

A shop can move its registered till coins into its working funds or deposit them into its own linked account. A trading market stall can transfer its own direct cash proceeds while linked to the shop. Merchandise, nested money, protected items and other people's coins stay where they are. The bank destination requires an active account in the same currency. A transfer reduces expected register cash, returns any change to a debited pile, records the transfer and updates either the working ledger or the account and bank reserves. The settlement uses the same transaction for the coin components, expected balance, destination and audit entries. If the commit result is uncertain, the engine checks for the transfer’s unique ledger entry in a fresh transaction. [Manage till cash](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#move-takings-into-working-capital)

FutureMUD's economy is not implemented as a single module with a single entry point. It is a distributed subsystem with one dominant runtime namespace and a supporting ring of contracts, persistence, commands, and item integrations.

| Layer | Current responsibility | Typical locations |
| --- | --- | --- |
| Contracts | Public interfaces and shared value types | `FutureMUDLibrary/Economy`, `FutureMUDLibrary/Economy/Currency`, `FutureMUDLibrary/Economy/Property`, `FutureMUDLibrary/GameItems/Interfaces` |
| Runtime | Concrete logic, editing, pricing, payment, financial periods, scheduling callbacks | `MudSharpCore/Economy`, `MudSharpCore/Commands/Modules/EconomyModule.cs`, `MudSharpCore/Commands/Helpers/EditableItemHelperEconomy.cs` |
| Persistence | EF Core tables for currencies, banks, shops, markets, property, shoppers, and related records | `MudsharpDatabaseLibrary/Models`, related migrations |
| Integration | Boot order, FutureProg registration, item components, effects, player and admin commands | `MudSharpCore/Framework/FuturemudLoaders.cs`, `MudSharpCore/FutureProg/Functions`, `MudSharpCore/GameItems/Components`, `MudSharpCore/Effects/Concrete` |

The design is interface-first in the sense used elsewhere in FutureMUD. Public surfaces such as `ICurrency`, `IEconomicZone`, `IShop`, `IMarket`, `IBank`, and property interfaces live in `FutureMUDLibrary`, while most behavior lives in the `MudSharpCore` implementations.

## Boot and Load Order
The economy system is loaded late in the boot sequence, after the world, future progs, currencies, clans, and item prototypes needed by its integrations are already present.

### Verified current boot order
- `LoadCurrencies()` runs early enough for later economy systems to reference live currencies.
- `LoadClans()` runs before economy because economic zones, banks, and property can refer to clans.
- `LoadEconomy()` runs late, after crafts and before markets, legal, jobs, and world items.
- `LoadMarkets()` runs immediately after `LoadEconomy()`.
- `LoadJobs()` runs after `LoadEconomy()`.
- new character materialisation is explicitly blocked during boot until `LoadNPCs()` begins, so pre-NPC loaders must not force a fresh `TryGetCharacter(...)` from the database.
- economy or other pre-NPC loaders that genuinely need character-dependent resolution must defer that work through `IPostCharacterLoadFinalisable.FinaliseLoading()`, which now runs immediately after `LoadNPCs()`.
- bank accounts load their durable balance and owner references during `LoadEconomy()`, but do not prewarm transaction history. The first player `bank transactions` request loads only its newest-recorded display window of 100 rows, then queues the account for idle-time history hydration. Each idle callback loads at most 100 older rows, returns control, and requeues itself when more remain. Balance-changing operations record only their new transaction and never synchronously hydrate historical rows.

### Verified current scheduled runtime hooks
- market populations receive an hourly heartbeat through the scheduler
- markets refresh their cached category-pricing snapshots on that same hourly cadence before population heartbeats run
- shops run hourly automatic tax payment through `Shop.DoAutopayShopTaxes`
- economic zones schedule financial-period closure using in-game date listeners rather than a fixed real-time scheduler
- approved hotel-room rental state on properties is checked by property-owned heartbeat logic, which completes expired stays and advances unclaimed lost-property bundles toward auction or liquidation

This late-load design matters because much of the economy depends on other loaded data:

- currencies are needed almost everywhere
- future progs gate account eligibility, shopper behavior, markets, and tax filters
- item prototypes are needed for merchandise, payment items, and stocked goods
- clans can own accounts, control economic zones, and hold property
- cells are needed for branches, auction houses, conveyancing, job-finding, probate offices, morgue offices, morgue storage, stockrooms, tills, and shop stalls
- cells are also needed for stables, because each stable is a single advertised location where mounts are lodged and redeemed

## Subsystem Map
### Currency
Currency is the value substrate for the whole system.

The current runtime model is:

- `ICurrency` owns divisions, coins, and description patterns
- `CurrencyDivision` defines unit size and parsing abbreviations
- `Coin` defines minted denominations
- `CurrencyDescriptionPattern` plus `CurrencyDescriptionPatternElement` define how amounts are rendered for different display styles
- `CurrencyGameItemComponent` and `ICurrencyPile` bridge abstract value into physical carried money
- physical currency manipulation selects coins from one legal-owner group and preserves that durable ownership reference on the reconstructed pile

Body currency Get (floor or container), Put, Drop, and Give (living body or corpse) prepare all selected source piles and the exact destination before changing money. Preparation pins denomination maps, legal ownership, native custody and membership, the actor and recipient bodies, open-container state, and the selected hand or compatible merge survivor. The final gate executes authority policy before checking the captured body and spatial snapshots, so a valid policy that moves the actor cannot commit money from the old location or layer. The final commit debits every source and credits one survivor with coherent destination membership before loading hooks, ownership notifications, inventory events or witnesses run. An absorbed candidate carries no coins from that transfer; ordinary merge and Drop `newStack` behavior are retained.

`IBody.TryGiveCurrency` reports whether that prepared cash transfer committed, independently of whether a callback subsequently consumes the destination pile. `cantransfercurrency(currency, amount, from, to)` is the pure ordinary exact held-cash Give preflight; it reserves nothing. `transfercurrency` uses the prepared native Give path, with silent ordinary output and normal events. It transfers existing cash and never mints replacement winnings. Non-positive amounts, missing participants and self-transfers are refused. Exact denomination, ownership, proximity, body and capacity rules still apply. Exceptions from observers can propagate after a committed transfer; they do not undo payment and are not a reason to retry it.

`IBody.TryExchangeItems` and `exchangeitems(giver, offered, partner, requested)` exchange two actual whole held native items without merging. Both ordinary Give checks must pass before either item moves. Native custody, component, quantity, ownership, body and spatial snapshots are revalidated, then both held memberships and holder pointers change before observers run. Native Get/Give notifications describe that committed exchange; later observer actions are not rolled back. Unsupported bodies/items and worn, wielded or contained items are refused. `giveitem(giver, item, recipient)` exposes the existing whole-item `GiveWithoutMerge` action, including ordinary output and events; `targethelditem(owner, viewer, keyword)` performs visible native held-inventory keyword matching. The exchange action has no automatic echo, leaving its business rules and narration to progs.

Currency Can/Why queries use unpublished previews: they do not register items, enqueue persistence, install hooks, execute load programs or notify owners. Committed loading and cleanup finish even if ordered-NPC control expires, while reentrant commands from that original order retain their normal authority checks. Empty-source cleanup removes only the captured membership and rechecks after deletion observers; a refill or new custody claim survives. This is an in-process callback boundary, not a database transaction or crash-recovery guarantee.

Important consequences of the current implementation:

- player-facing parsing is regex-driven through division abbreviations
- display is pattern-driven rather than hard-coded to one notation
- currencies support a global-base conversion factor, so worlds can compare values across multiple currencies without forcing a single in-character denomination
- shops, appraise logic, legal systems, arena finance, chargen roles, and craft products all consume currency data outside the economy namespace

Arena stakes must be repayable in the currency's enabled change denominations. Settlement determines the payable coins before reserving or spending funds. The same value is used for immediate delivery and a deferred claim. See [arena settlement](../Combat/Combat_Arenas_System.md).

### Economic Zones and Financial Periods
`IEconomicZone` is the main administrative hub of the economy runtime.

An economic zone currently owns or exposes:

- a primary currency
- sales taxes, profit taxes, and income taxes
- hotel rental taxes
- outstanding tax state per shop
- total held revenue and historical revenue snapshots
- a current financial period and retained prior periods
- the reference calendar, clock, time, and time zone used for financial periods
- conveyancing cells for property workflows
- job-finding cells for employment workflows
- probate-office cells for estate workflows
- a morgue office cell and morgue storage cell for corpse custody workflows
- a controlling clan
- estate settings, including a master estates-enabled toggle, and estate collection hooks

Financial periods are not passive records. The zone actively closes the current period, computes shop financial results, rolls revenue forward, prunes retained history, and schedules the next closure.

Checkout posts sales tax to the shop's outstanding balance. Closing reports that tax alongside gross sales and net revenue and assesses any profit tax. Remitting before close therefore leaves the sales tax paid. Historical totals include assessed tax, while held revenue and its ledger reflect actual receipts and withdrawals. Persisted shop summaries and zone totals use the successor period's key. Reports resolve that key to the trading period and retain the configured number of closed periods plus the active one.

Founders can also run [periods maintenance](../Core/Server_Maintenance.md) to enforce a lower retention count between closes. It rechecks the locked zone, current period and oldest saved IDs before committing a trim. It never closes a period, assesses taxes or advances the calendar. Turning off this extra schedule leaves the normal close transaction intact.

An early close ends the current period at the local in-game time and replaces its scheduled listener. On startup the calendar processes an overdue close after shops, transactions and tax rules have loaded.

Shop reports use a half-open trading interval in whole UTC seconds. A transaction stamped at the closing second belongs to the successor period. The engine saves pending shop and zone activity before closing the period. The close itself commits the old period's end, the successor, tax balances, shop results and zone revenue in one database transaction. After an interruption the database holds either the previous open period or the completed close. The calendar loads that state on restart and can close a period that is still overdue.

### Taxes
Taxes are zone-owned policy objects rather than global rules.

Current verified structure:

- sales taxes derive from `SalesTaxBase`
- profit taxes derive from `ProfitTaxBase`
- hotel rental taxes implement `IHotelTax`
- wage withholding implements `IIncomeTax`, and hotel profit assessment implements `IHotelProfitTax`
- registered stock types are loaded through `TaxFactory`
- tax applicability can be filtered through FutureProgs

The stock runtime families are:

- `FlatSalesTax`
- `ValueAddedTax`
- `FlatProfitTax`
- `GrossProfitTax`
- `NetProfitTax`
- `HotelPercentageTax`
- `HotelFlatTax`
- `SalaryWithholdingTax`
- `HotelNetProfitTax`

A zone can collect salary withholding when jobs or employment hosts pay wages. It can also assess hotel profit at period close. Creating each policy is a builder decision. See [money flows and settlement records](Economy_System_Workflows_and_Integration.md#money-flows-and-settlement-records) for the taxable amounts, effective dates and remittance rules.

Tax reports sum positive liabilities per shop and show prepaid credit separately. Remittance posts the shop payment and credits the zone treasury once. The payment settles an existing assessment and contributes no further taxable earnings. A shop moving jurisdictions settles its departing zone before changing its accounting currency and zone.

### Banking
Banking is implemented as a fully persisted runtime subsystem rather than a thin abstraction.

`IBankAccount.IsAuthorisedAccountDepositor` defaults to existing full-user authorisation. Clan-owned runtime accounts additionally permit non-archived members with `CanDepositBankAccounts`. Command lookup grants this narrower path only for deposit; account listing, balances, history, withdrawals and management retain full authorisation. No schema change is needed for the appended 64-bit clan privilege.

Current verified banking entities include:

- `Bank`
- `BankAccount`
- `BankAccountType`
- `BankTransaction`
- `BankManagerAuditLog`

Banks currently own:

- branches tied to cells
- a primary currency
- exchange rates and currency reserves
- bank accounts
- bank account types
- manager audit metadata

Account types are especially important because they hold much of the policy:

- open and close permission progs for characters, clans, and shops
- fees, interest, overdraw rules, and payment-item allowances

Banks and bank accounts also register FutureProg variable support, so the system is designed to be scripted as well as built.

Bank transaction history presentation is intentionally bounded at 100 most recently recorded entries. The first player-facing `bank transactions` request starts a demand-driven idle loader that hydrates older persisted records in 100-row database batches and requeues after each batch. The command always renders its bounded display cache rather than sorting the growing hydrated collection, so the command path remains bounded. The presentation window is independent of statement retention. Older detail can be compacted into statement totals by the economy maintenance task.

Cash withdrawals and external payments check available currency backing as well as the account limit and applicable fees. A card purchase or merchant payout between banks moves principal between both reserve pools. Within one bank the principal moves between account balances and the reserve pool stays constant. Legacy job payday also credits backing when it deposits earned wages at a bank. Cash settlement checks the selected tender, the payable amount where coins must be created, and any change before committing debits or clearing claims. Overdraft fees and daily overdraft interest debit the customer.

Ordinary bail refunds draw on the authority’s funds. The quote includes only known, unfinalised charges that support remand. A summons contributes nothing and any remand charge without bail blocks the entire deposit. Each posted amount stays fixed for settlement, including earlier deposits on laws subsequently changed. Only a defendant physically on remand with no active bail in that jurisdiction can receive a deposit. Timely surrender retains a saved claim when a refund cannot settle, and the prison desk accepts a later claim to cash or a same-currency account.

### Retention and settlement history

The analytics service maintains the journal, snapshot series and establishment statements on a real-time schedule. Live financial balances and outstanding claims have independent persistence. The optional snapshot collector and automatic retention have separate schedules. [Retention rules and operations](Economy_System_Workflows_and_Integration.md#automated-retention)

For undated bank history the [statement queue](../../MudSharpCore/Economy/Analytics/EconomicStatementRetention.cs) compares the full UTC adoption instant against the detail window. The summary key uses a whole second to match the persisted MySQL column. A previous partial batch may already have committed the truncated or rounded second. Later batches use that exact stored key. Split or unrelated periods stop the bank queue before it removes more detail. The engine writes `EconomyRetentionBankLegacyAdoptionUtc` in round-trip UTC format. A damaged clock, or a missing clock with existing undated summaries, also fails the queue. Recover the original timestamp from a verified backup before resuming. Replacing it with today's date would change eligibility.

Separate [opt-in history jobs](../Core/Server_Maintenance.md#retention-settings-and-consequences) expire shopper decisions, settled auction results, whole restaurant bills and hospital bookings. The domain owner rechecks custody, claims, live state and the saved record before deleting settled business detail. Character attribution and estate relisting evidence commit with the deletion. Runtime collections drop the affected rows after commit. A conflicting live save, bill, payout or recovery keeps the related history.

### Virtual Establishment Balances and Ledgers
Several economy systems can now operate without a live settlement bank account by using a persisted virtual cash reserve. Player-facing cash remains physical currency items at the character edge; establishment cash is stored as `VirtualCashBalance` rows keyed by owner type, owner id, and currency.

Every successful movement through the generic reserve helper writes a `VirtualCashLedgerEntry` with the real timestamp, optional MUD timestamp, actor, counterparty, currency, signed amount, balance after, source and destination kind, optional linked bank account, optional reference entity, and reason text. Bank-account ledgers remain authoritative for account activity; the virtual ledger records the domain reason and links back to the bank account where a movement used one.

Current users of this shared reserve/ledger path include auction houses, stables, hospitals, hotel rentals, property-owner revenues, clan virtual treasuries, legal-authority fine and bail revenue, economic-zone retained revenue, estate fallback liquidation, active-project payment reserves, and job coffer/audit movements. Arenas keep their existing `VirtualBalance` column but now write virtual-cash ledger rows for arena cash and bank settlement movements.

Active-project payment reserves are funded and withdrawn through physical character cash, but stored as virtual reserve balances while the project is live. Labour payments commit the debit, ledger entry and payable in one project-owned database transaction. The worker later claims the payable as cash or deposits it into an owned bank account. Material contribution payments draw immediately from the same active-project reserve. Paid project work is pay-before-progress: an unfunded paid labour tick is removed before progress is applied, and an unfunded paid material supply is rejected before the item is consumed. Lowering or removing a labour payment rate while workers are active requires an `Accept` confirmation and removes those workers before the new rate applies. A project settles the owner's remaining reserve as a claimable refund before cancellation or final completion. A failed refund leaves the project and reserve available for retry.

Ledger review is intentionally bounded. Command surfaces can request fewer rows, but large requested counts are clamped before database materialisation and text-table generation.

### Private establishments

[Facility security](Facility_Security.md) loads enabled sites and posts after character and employment initialisation. A five-second heartbeat reconciles the board, attendance, incidents and time-limited passes. A private facility can restrict applications for its Jobs to local visitors. Admission supplies a scoped property permission. Door locks, escorts, recognition, other tenants and the ordinary rules for leaving still apply.

An [unlicensed house](../Items/Playing_Cards_Proposal.md#running-a-professional-house) can collect a fixed fee per completed seat. The engine uses the employer's payment reserve, including the property's reserve for a hotel. It refuses employers without a matching virtual cash account type, including combat arenas with their own cash implementation. A house fee is income from the round. A licensed booking fee remains an expense to the host.

### Shops, Merchandise, and Payments

An open [playing-card pack](../Items/Playing_Cards_Proposal.md), its surface and its temporary fans are reserved, including inside another item. Shops check these reservations before accepting or releasing stock. An actual loose card can change hands. Variable-preserving reorder must skip copying individual cards, even inside other goods. A closed pack can be traded with its actual contents. Reordering from a stock prototype prints a fresh set of cards.

The same reservation applies to a physical set of dice during a [defined game](../Items/Playing_Cards_Proposal.md#defining-a-game). Buying the equipment is an ordinary shop transaction. Practice counters exist only for a round and have no exchange, ledger or cash value. [Licensed and unlicensed rounds](Economy_System_Workflows_and_Integration.md#table-game-stakes) reserve held coin independently of the shop or property owning the playing space. [Hosting fees](Economy_System_Workflows_and_Integration.md#hosting-fees) are separate shop expenses. Check `game venue audit <id>` for open work or a fee still due to a host.

Purchase refusals, confirmation rechecks and preview headings use the merchandise's `ListDescription`. This respects a shop's variant label or skin. Individual preview lines still describe the actual stock.

Shops are one of the largest and most integrated pieces of the economy runtime.

The current abstraction is:

- abstract `Shop` implements shared policy
- `PermanentShop` and `TransientShop` provide the two built-in runtime variants
- `Merchandise` represents sale and buyback configuration for a prototype or variant
- `TransactionRecord` captures operational bookkeeping
- `EmployeeRecord` tracks staffing
- `LineOfCreditAccount` supports credit workflows

Verified shop responsibilities include:

- tracking stock and stocked-item locations
- pricing merchandise
- applying sales taxes
- handling buy and sell flows
- exact-stock buy flows for system-authored purchases that must buy preselected stocked items rather than a keyword-selected variant
- recording transactions
- drawing from cash, currency piles, bank accounts, or line of credit
- managing employees, clock-in state, managers, and proprietors
- optional market-linked pricing
- automatic tax payment
- automatic stocking and restocking hooks
- shared employment-host contracts, openings, host staff board, scheduled rules, active tasks, and manager goals through the unified employment dispatcher
- limited support for virtual shoppers

A shop advertises its buying profiles through `list buying`. The player's `sell` uses the matching purchase profile, the shop's normal settlement methods and a whole-stack capacity check. Profiles with sales disabled are excluded from customer checkout, virtual shopping and employee supplier selection.

A nullable merchandise policy separates [physical, usable and saleable inventory](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#sell-and-replenish-perishable-goods). The sale rule governs stock selection, or a receipt-only rule supplies its stage limit for replenishment. Physical reconciliation still counts marked goods that fail a standard. Quotes and checkout rotate eligible units by remaining life, then by item ID. Stale price factors apply to the actual stale units of an item lot. Replacement floors and normal settlement still apply.

The five-minute shop review can retain, withdraw for salvage or discard shop-owned prepared food. The guarded stock change and non-cash receipt commit together. `StockItemId` and `StockQuantity` identify the original lot even after deletion. Spoilage and salvage use the recorded replacement value and are excluded from cash movement, sales and tax. Stock reconciliation takes place after commit.

For commodity merchandise with a positive `MinimumStockLevelsByWeight`, both shop types refill only the shortfall in matching sale stock. The target is independent of the number of physical piles. Sale-triggered refills require `AutoReordering`. Administrative `shop autostock` can refill a saved minimum separately. The shop reconstructs the material, tag and characteristics from the merchandise or preserves matching sold variants up to the deficit. It rechecks the resulting physical stock after insertion, including any merged piles. The restock entry charges `EffectiveAutoReorderPrice` per `CommodityPricingWeight` actually added, with no expense for rejected stock.

For a permanent shop, `buyinputs` orders missing materials into the stockroom and `craftstock` runs a native craft. A permanent shop or a transient stall can use `buystock` for retail goods. For a weighed order the worker buys the lesser of the missing mass and the trip limit. The inventory plan preserves the identities of purchased items during pickup and placement. At a stall the worker must place the batch in the originally approved stall before registering merchandise. Existing display restocking moves goods the shop already owns.

A shop may allow one or two new attempts after confirmed spoilage on a single-recipe stock goal. The default is zero. The shop checks the low retail stock condition, available inputs and approvals again before each task. Linked material orders wait for the current batch to settle and check for a hold again before purchase. See [workshop operations](Employment_Workshop_Logistics.md).

Manager checks use the signed `MudInstant` for the interval between checks, including in worlds dated before the economic zone calendar's epoch. A new order needs both an elapsed interval and a current shortfall. The compatibility timestamp remains available to business conditions, scheduled rules and payroll. See [manager timing and restart](Employment_Restart_and_Recovery.md#manager-goal-timing).

Shop cash, coins in registers and the virtual ledger are separate figures in `shop info`. Employee purchases draw on available business funds, excluding other tasks' reservations. The current order can spend its own reservation once. The sale checks cash, bank or employment payment acceptance before removing stock. A successful employment purchase credits the supplier's bank or virtual balance. An uncertain settlement requires [financial reconciliation](Employment_Restart_and_Recovery.md#operator-workflow).

Converter integration note:

- the RPI Engine Worldfile Converter now maps legacy keeper-attached shop data to `PermanentShop` records
- RPI `shop_vnum` becomes the FutureMUD shopfront cell, and RPI `store_vnum` becomes the permanent shop stockroom cell
- RPI delivery object vnums become fixed-price, auto-reordering `Merchandise` rows when the matching item prototypes were already imported
- live NPC shopkeeper employment/AI attachment, broad legacy buyback categories, and RPI economy flag matrices remain follow-up work rather than new shop runtime behavior

Payment methods are currently separate concrete strategy objects:

- `CashPayment`
- `OtherCashPayment`
- `ShopCashPayment`
- `BankPayment`
- `LineOfCreditPayment`

This separation is important for future extension because shop purchase logic consumes an `IPaymentMethod` rather than assuming one money source.

Runtime safety invariants:

- shop purchases revalidate stock selection and payment authority immediately before removing stock, including delayed confirmation purchases
- permanent-shop public stock comes from shopfront-held items and shallow shopfront/stockroom display paths, not private workshops or deeply nested private containers
- merchandise repricing permits ordinary reductions and rejects unsafe markup multipliers rather than allowing decimal arithmetic to crash command handling
- item preview follows normal container visibility rules; closed opaque containers do not reveal contents through shop preview
- temporary spell-created material, including a temporary child or attachment of ordinary merchandise, is refused by shop stock admission, sale and purchase guards before payment or custody changes; auction listing applies the same value guard
- ordinary and keyword-variant purchase quotes, previews and execution use the same clean-stock selection, excluding contaminated goods without blocking clean goods in that merchandise group; lawful-purchase checks and near-morph confirmation inspect those clean preview goods, and exact purchases reject contaminated selections, including contamination introduced after the quote or preview

Partial stack and commodity retrieval preserve shop display identity. Stock removal resolves that merchandise before generic prototype matching, values the actual split, and does not decrement a residual commodity pile for a split never separately indexed. Read-only commodity previews never enter the world or save queue. Source lawful/access checks run before splitting or debiting. See [Physical Manipulation Audit](../Items/Physical_Manipulation_Audit.md).

`IShop.RegisterStockItemSplit` indexes another portion of existing displayed goods without a stock transaction. Stack quantity remains conserved; commodity splitting adds one pile. `RegisterStockItemMerge` removes absorbed pile identities without recording lost goods, including repeated pickup into a held display pile. Commodity purchases reconcile the indexed pile count they remove, so a held display split does not appear as newly acquired stock.

### Market knowledge

The optional [market knowledge system](../Builder%20Guides/Market_Knowledge_Builder_Guide.md) keeps a single saving `MarketKnowledgeEffect` on the character identity. Each entry holds a versioned `MarketSurvey` with market ID, calendar ID, clock ID, observation ticks and difficulty at observation. The source and the two short-lived assessment results belong to the character. Reports transfer only the survey. The project binding and incomplete ticks belong to the current physical worker. A clock change invalidates incompatible surveys. Expired attempts drop out of the saved effect.

The reader's effective stage is the floor of the observed stage plus elapsed market days multiplied by `MarketKnowledgeDecayStagesPerDay` and the applicable Market Memory multiplier, capped at Impossible. Compare unrounded values when importing reports. A new assessment, a better report or an administrative change regrades the existing roll. Each check uses one set of Standard check results across difficulties for one market hour. A successful result must also be non-abject. Neither check improves or branches traits. Missing or incompatible check definitions fail closed.

The publication index resolves only enabled markets, explicitly linked shops and mapped receiving sites. Local entries require physical presence. A public influence must be active and visible to the reader. The current population band is the simulation's stored state. Enquiries never run a population heartbeat. A category factor, a merchandise factor and a lot's actual price can all differ.

Trade discovery uses stock available for release, projected freshness, native quantity and weight pricing, tax, volume deals and buyer capacity. Public supply and board views apply the reader's own eligibility, priority, funding, expiry and specification checks. Cold shop role checks use saved active contracts without creating a staff board. Commercial standing is cached only for the current enquiry. Taking work and selling goods still use the ordinary local commands and revalidate the terms.

Route comparisons group lines by prototype or commodity material before matching actual goods, including tags, characteristics, required skins and receiving specifications. The search considers requested quantities, order lots, volume breaks and feasible limits. A single purchase can require several separate sales. Only same-currency proceeds and outlay yield a numeric margin. Agency fees, conditional buybacks and cross-currency leads are identified separately. Repeating a page rebuilds the search and reports any truncation.

### Markets, Influences, Populations, and Shoppers

Market category elasticity uses the oversupply setting when supply exceeds demand and the undersupply setting otherwise. The builder commands update those respective fields. Saved field values retain their existing runtime meanings.
The market subsystem models macroeconomic pressure rather than only local shop stock.

Verified current parts:

- `Market`
- `MarketCategory`
- `MarketInfluence`
- `MarketInfluenceTemplate`
- `MarketPopulation`
- `ShopperBase`
- `SimpleShopper`
- `PopulationShopper`
- `WageShopper`

The current model works roughly like this:

- market categories now come in two modes: standalone categories that price themselves directly and combination categories that derive price from weighted child categories
- both standalone and combination categories can still classify goods through tags or category mappings
- a market owns categories and active influences
- market influences adjust prices through typed impact data, which now includes supply pressure, demand pressure, and flat percentage price pressure
- if an influence targets a combination category, the impact is expanded through that category's normalized component weights until it reaches standalone leaf categories
- builder-facing `show` output for market influences and market influence templates now includes a leaf-expansion preview for any combination-targeted impacts, listing the normalized weight and redistributed supply, demand, and flat-price effect for each leaf category
- market influences and influence templates can also target specific market populations with additive and multiplicative income-factor adjustments
- market populations define spending needs, base income, savings reserves, savings caps, stress thresholds, and a hysteresis / flicker threshold for stress-point demotion
- simple shoppers use FutureProg selection rules. Population shoppers use explicit retail lines, a shared visit budget, a unit cap and a reserve per line
- shops can point at a market for pricing purposes

This gives FutureMUD two different but connected economic layers:

- local retail operations through shops
- macroeconomic pressure through markets, populations, and influences

### Property

Administrator creation validates the owner before constructing the property. The constructor creates one `PropertyOwner` with a 100% share. Naming a clan directly stores its ID and type with a null `RevenueAccountId`. Supplying an active bank account stores the account owner's ID and type and nominates that account for revenue. The existing rental revenue fallback still uses virtual property revenue for a missing or wrong-currency account. Title creation is administrator-only in both forms.

Ordinary character and clan purchases validate the price, ownership shares and revenue destinations before taking the buyer's payment. Every seller of a positive-price title must have an active account in the sale currency; any outgoing owner with a nonzero virtual property revenue balance (including another currency) also blocks purchase. This is a fail-closed boundary, not a change to sale-proceeds ownership. Mortgage and auction proceeds use separate existing settlement paths. In general, collecting existing virtual property revenue before any title retirement remains necessary: other ownership transitions are not covered by this ordinary-purchase guard.

`PropertyKey.IsReturned` records custody. Payment for a lease, purchase or stay can change the customer’s ability to hold an item. The office issues only returned keys, and records the change after a successful handover. Guest keys remain available to the active guest at the hotel. A current lease reserves the other keys for the leaseholder even when ownership changes. Issuing, returning and replacing a key schedule a save.

On a non-renewing tenancy with `RekeyOnLeaseEnd` enabled, `PropertyRekeying` groups registered mechanical keys and matching locks by case-insensitive lock type and nonzero pattern. It assigns a fresh pattern per group to the built-in and attached door locks, property-owned fixtures and designated tills in the letting. A door reached from two rooms changes once. Returned copies receive the new cut in place. Issued copies stay where they are and the registry points to new items with the same stamps. Registration IDs, hotel associations and replacement costs survive. Updating the registration date at turnover keeps a later issue out of an outgoing tenant’s bond calculation. Renewal and stale expiry callbacks leave access intact. The renewed term carries the bond and prepaid rent forward. The expired term is marked settled so a refund against it cannot pay twice or replace live keys.

Listed rooms of an approved hotel and active guest rooms keep their own keys. A missing issued key at manual checkout or automatic expiry incurs the existing replacement charge. Only its matching groups in that room change, including their assigned spares. Shared registrations and doors connecting guest rooms require separate access management. A lost registered ring is rebuilt from its remaining keys that fit the premises. Unmatched personal keys are excluded.

For a guest refund, the hotel prepares a reversible coin placement in the guest's inventory. A rejected debit undoes the placement. If the guest cannot carry the coins, both the guest credit and the hotel's funds remain intact. Claimed lost property stays registered until the recipient can take the exact bundle. Checkout excludes every registered furnishing from lost property, so builders should register the entire set of permanent room fittings.

Property is a distinct economy subsystem rather than an afterthought on clans or cells.

Verified current property entities include:

- `Property`
- `PropertyOwner`
- `PropertyKey`
- `PropertyLease`
- `PropertyLeaseOrder`
- `PropertySaleOrder`
- `HotelRoom`
- `HotelRoomRental`
- `HotelLostProperty`

The current implementation ties property to:

- an economic zone
- one or more cells
- ownership records for characters or clans
- sale and lease workflows
- conveyancing cells where player workflows are surfaced
- bank-account or virtual-reserve backed money movement for sale or rent collection
- agriculture field work permissions when a field cell belongs to a property
- approved hotel-room rental workflows through the `roomrent` command

A full divestment removes the surrendered owner from the active ownership list before lease and sale order consent is recalculated. At lease signing the rent portion of the payment is persisted as the opening lease balance. The bond is tracked separately. Renewal carries the existing balance forward. A landlord may terminate for arrears only while the active lease balance is strictly negative, including when accepting a pending termination.

When a property loads, only its active lease schedules rent and expiry. The first rent interval begins at the stored payment time. The next charge must fall after that time and the current game time, and before the lease ends. Reloading skips elapsed intervals. It preserves the balance on record. Replacing a schedule or terminating the lease cancels the pending charge, including a charge due later that day.

Verified load-time constraint:

- property owner consent reconstruction for sale and lease orders matches owners by raw owner id plus owner type, not by dereferencing `PropertyOwner.Owner`

Verified current hotel-room rental behavior:

- hotel-room rental is separate from leasing a whole property but is stored on `Property`
- a property can request, surrender, or hold an approved hotel license through its `HotelLicenseStatus`
- economic-zone managers approve requested hotel licenses
- approved hotel properties can rent listed rooms with either a configured hotel bank account or the property's virtual hotel reserve
- hotel rooms are property cells with their own daily price, security deposit, minimum duration, maximum duration, assigned property keys, and furnishing list
- property owners or authorised clan property managers configure hotel rooms, room keys, furnishing markers, bans, eligibility progs, lost-property retention, and the optional hotel bank account through `roomrent`
- guests pay room rent, security deposit, and calculated hotel taxes up front; proceeds are credited to the hotel bank account when present, otherwise to the property's virtual hotel reserve, and the property tracks outstanding hotel taxes until the manager remits them
- checkout returns held room keys, assesses missing keys and furnishing loss or damage against the deposit, and records any remaining patron balance with the hotel
- a negative patron balance blocks future rentals at that hotel until paid
- non-furnishing items left in the room are bundled into hotel lost property, logged out of the world, and can later be claimed by the patron
- lost-property bundles can be extended or physically released by hotel managers while still held
- unclaimed lost-property bundles are listed on the zone's estate auction house when one exists, otherwise on another zone auction house if available; if no suitable auction path resolves, the bundle is liquidated for inferred intrinsic value and deleted
- hotel lost-property bundles are included in estate asset capture when the owner dies, so inherited bundles can be claimed after estate transfer

Persistence note:

- hotel roots are stored in `Hotels`, with hotel rooms, room keys, furnishings, active rentals, patron balances, bans, and lost-property bundles normalized into dedicated hotel tables rather than the old property XML payload

Property therefore sits at the boundary between economy, clans, law, access control, and building.

### Stables and Mount Lodging
Stables are persisted economy venues for temporarily lodging NPC mounts.

Verified current stable entities include:

- `Stable`
- `StableStay`
- `StableStayLedgerEntry`
- `StableAccount`
- `StableAccountUser`

The current implementation ties each stable to:

- one economic zone and its currency
- one cell, advertised in room description and survey output
- an optional nominated bank account for receipts, with a stable-level virtual cash reserve used when the account is absent
- optional fixed or FutureProg-driven lodge and daily fees
- optional FutureProg access control and failure text
- employee records for proprietors, managers, and employees
- stable-specific accounts, where positive balance is prepaid credit and negative balance is debt up to a credit limit

Lodging a mount creates a `StableStay`, charges the lodge fee immediately, creates a singleton-generated stable ticket item, records a ledger entry, and quits the mount out of the active world. Native registration can also place an existing mount into a stay without a lodge-fee charge and with an optional original depositor; an optional opening debt is recorded as an opening-balance ledger entry. A stay without a depositor accrues the stable's fixed daily fee, while owner-dependent daily fee progs are not evaluated. During boot, NPC loading excludes mount character ids that belong to active stable stays, so stabled mounts remain offline and in stasis until redeem or manager release restores them. Whole-day daily fees accrue against open stays by the economic zone calendar. Fee policy changes assess all open stays before applying the new policy, so older days are not repriced retroactively.

Deleting the original ticket clears the stay's item reference in memory as well as in storage. A later fee assessment or manager release can save the stay without restoring a reference to the destroyed item. A copy has a different physical item ID, so deleting it leaves the original ticket valid.

System-generated ledger entries, including opening debt and daily charges without an actor, retain a null actor identity in memory and persistence. They do not use character ID zero. Entries with an actor retain that character's durable identity.

Player lodging requires an unridden, unhitched mount. The lodge transaction uses one fee for both the charge on the stay and the payment. Redeeming requires the holder to visit the issuing stable and present a valid ticket whose stay id, item id and token match an active stay. The holder may be a different character from the original lodger. They settle outstanding fees by cash, bank-payment item, or an authorised stable account. Cash receipts are credited to the stable reserve if there is no linked bank account. Manager release closes the stay, invalidates existing tickets by changing the token, and logs the mount back into the stable location. Managers can waive outstanding fees or leave debt in the stay history.

Stable and hospital location ownership integrate with property. A stable inside a property is claimed alongside shops when a lease or sale produces a single character controller. A hospital whose waiting, theatre, supply, recovery, or staff-room cells belong to a property is also claimed by the leaseholder or sole character controller as proprietor; clinical staff contracts remain intact, while prior proprietor contracts are replaced. Clan and multi-owner cases remain manual in the same way as shops.

### Hospitals and Medical Services
Hospitals are persisted economy venues for paid medical work, rather than a shop subclass. They expose a shop-like player surface while creating unified employment tasks for NPC medical workers.

Automated bedside selection excludes medicated treatments and items with several independent treatment pools. A delayed action must still belong to the assigned worker, request and active phase. Organic wound applications record the hospital request on the same durable step used for player care. See the [bedside supply guide](../Health/Medical_Supplies_and_Medicated_Treatments.md) for stock, difficulty and recovery rules.

Verified current hospital entities include:

- `Hospital`
- `HospitalLocation`
- `HospitalService`
- `HospitalServiceRequest`
- `HospitalPatientDebtAccount`
- `HospitalBloodStockPolicy`

The current implementation ties each hospital to:

- one economic zone and its currency
- optional bank-account income routing, with the hospital virtual cash reserve used when no matching bank account is present
- waiting-room, operating-theatre, supply-area, recovery-room, and staff-room cell roles
- active service definitions for binding, wound cleaning, wound closing, wound tending, bone relocation, bone setting, configured surgical procedures, implant procedures, blood donation, blood transfusion, and automatically maintained stabilisation and full-treatment requests
- per-service equipment requirements using the employment item-selector model, marked as reusable tools or consumables for supply preparation and manager stock automation, optional recovery routing, configurable blood volume, configured anesthesia drug, target intensity, and optional cannulation procedure for IV drip anesthesia, and optional implant power/interface follow-up procedures
- per-blood-type target stock and paid-donation price policies, with command support for applying a target or price to all blood types at once
- per-patient medical-debt accounts with a maximum debt ceiling; positive account balances are prepaid credit
- shared unified-employment contracts, openings, task boards, scheduled rules, manager goals, staff boards, payroll, and ledgers

Patients use `hospital services`, `hospital service <#|name>`, `hospital request <service> [target <bodypart>|params <procedure args>] [for <target>] [cash|debt|with <payment item>]`, `hospital cancel [<#>]`, `hospital debt [person]`, and `hospital debt pay <amount> [for <target>] [cash|with <payment item>]`. Hospital waiting rooms participate in the central LOOK addendum block and advertise `HOSPITAL SERVICES` when ambient service-location hints are enabled. Hospital managers and proprietors can also use `hospital operations` to review room, theatre, active procedure, staff action, blocker, and reserved-resource status in wrapped multi-line blocks rather than wide operational tables, plus `hospital cash`, `hospital deposit <amount>`, `hospital withdraw <amount>`, and `hospital ledger [count]` to review, fund, withdraw from, and audit the hospital virtual cash balance; `hospital ledger` also uses bounded multi-line ledger blocks. Withdrawals deliberately draw only from virtual cash, not the linked bank account. Patient service lists show a compact table with simple availability, price or donor-payout semantics, and debt permission; stocked-material, unfunded donor-payout, and no-task-capable-medical-NPC failures appear as currently unavailable before any payment is taken, while managers and administrators retain detailed service availability diagnostics. A service request can target the requester or another visible patient. An able patient must accept someone else's offer. The [consent and billing rules](#hospital-security-and-integrity) cover payment methods and services that explicitly permit emergency presumed consent. The requester, patient, managers, proprietors, and administrators can cancel an active request; cancellation cancels the linked employment task and aborts any staged hospital surgery effect, but amounts already paid or charged remain owed and no refund is issued for completed or partially completed work. Payment can be immediate cash, a bank-payment item, waived by authorised hospital staff, or medical debt when the service allows debt and the patient's account limit permits the charge. Debt payments can also create prepaid hospital credit for later account-funded services. Managers, proprietors, and administrators can list all owing debt accounts and forgive part or all of an outstanding hospital debt without creating prepaid credit. Stabilisation and full treatment are shown as usage-billed services rather than fixed-price services and charge the patient's hospital debt account from the actual component services performed unless the request is waived. Blood donation is always non-chargeable: its service price is the default flat donor payout, while a matching per-blood-type stock policy replaces that default with its target-aware per-litre price.

Availability checks count both supply-area stock and equipment already staged in operating theatres, so moving a reusable IV drip or another requirement into its treatment room does not make the service appear unstocked. Blood-donation availability also applies the executor's donor-physiology and safe-minimum-blood checks before creating a task, rather than escorting an ineligible donor into theatre and failing there. A hospital accepts only one active request per patient at a time; the existing request must complete or be cancelled before another can be created, preventing concurrent tasks from moving the same patient between reserved theatres.

Hospital requests accept `target <bodypart>` as the bodypart-focused form of procedure parameters. Blood services validate that target when one is supplied; otherwise routine IV access is restricted to peripheral limb bodyparts. Automatic surgical target selection filters out bodyparts forbidden by the procedure and prefers exposed valid sites. Before a procedure whose phase metadata requires an exposed target begins, the medical worker removes only the worn items needed to expose that site. Those patient belongings remain associated with the request: one item is retained directly, multiple items are combined into the standard temporary item bundle, and the retained item or bundle is delivered to the recovery or waiting room when the patient leaves the theatre after completion or abandonment.

When booking a native `DetailedExamination`, the availability check skips medical employees who cannot reach the patient within their worker AI's path range. An idle doctor in a connected staff room can qualify. Explicit and automatically selected medical examinations check the doctor's knowledge and other procedure requirements at booking. Execution repeats the full check in the patient's room.

A return visit may need no collection step because reusable equipment remains in the theatre. When there is no preparation record, the medical step checks for the required supplies at the selected treatment location. The doctor acknowledges the staged stock on execution. An item elsewhere in the hospital cannot satisfy that check.

The hospital staff room is the idle destination. When a worker arrives at a patient's room or a supply location, the worker waits for the next assigned step before returning to the staff room. This matters because the room arrival event can run before the worker's next task tick. Across employment hosts, `tasks diagnose` uses the next step's authority and AI capabilities when evaluating contracts. Hospital eligibility previews check theatre availability without reserving a room. The full plan remains available through `tasks show`.

A successful request creates a hospital active employment task. Theatre-required services always insert a `HospitalPatientPreparationActionStep`, so a doctor first confirms or reserves a treatment theatre and moves the patient and medical worker into it before supply preparation can block clinical progress. If preparatory supply work is still needed, the task then requeues for `HospitalSupplyPreparationActionStep`, allowing an available orderly to collect configured equipment or implicit `ITreatment` stock while the patient is already in the theatre, and requeues back to a medical worker for `HospitalServiceActionStep` execution. Hospital manager goals can also maintain procedure supplies: `hospitalconsumables` purchases consumable deficits for a configured number of active-service procedure repeats, while `hospitaltools` maintains reusable tool counts and treats supply-room stock, theatre-held tools, and tools held or wielded by active medical staff as available. Theatre-staging goals `hospitaltheatreconsumables` and `hospitaltheatretools`, backed by `hospitaltheatre consumables|tools <procedure-count>`, move existing matching supply-room stock into each configured operating theatre for active-service equipment and implicit wound-care treatment supplies; they generate collection and delivery tasks and defer without blocking when the only problem is temporarily missing supply-room stock. Supply workers need `PrepareMedicalSupplies` and `CanPrepareHospitalSupplies`; doctors with medical and supply authority are fallback candidates only when no active, reachable, unassigned non-medical supply worker can take collection work. Actual supply collection and delivery still require supply authority, but a medical worker can acknowledge already prepared or already staged theatre supplies so the task can advance. The supply step collects the configured items from one hospital supply room and delivers them to the reserved treatment theatre through the task-item custody APIs. Command-routed bedside hospital services without explicit equipment insert the same supply-preparation step only when useful `ITreatment` stock exists and the reserved theatre does not already contain the needed staged supplies. In-progress supply custody is hydrated for the current task step as well as completed earlier steps, and carried transport bundles are tracked by their held-or-wielded wrapper while their contents remain visible to supply matching. Carried bundle contents and relevant supplies already staged in the reserved theatre count as held or prepared task supplies, so the worker does not keep returning to the supply room for items already in the bundle or theatre. The supply step can complete from staged theatre stock after a manual bundle empty or previous delivery attempt. Loose stock in a supply room is not treated as available to the medical step until it has been collected or delivered to the treatment location.

The medical step needs `PerformMedicalServices` and `CanPerformMedicalServices`. A service is not advertised as currently available unless at least one active, able, unassigned medical NPC employee has a task-enabled `EmploymentWorkerAI` with the `CanPerformMedicalServices` capability for that hospital. Theatre-preferring services reserve an empty operating theatre; full-treatment and stabilisation services also force theatre use even if an older service row was saved without the theatre preference flag. Empty means no other active hospital request reserves it and no unrelated non-staff occupant is present. The availability check ignores the same request by request id or linked employment task id, and it treats the request patient as related by character identity so the patient cannot block their own procedure. For theatre-required requests that have a patient-preparation step, the assigned medical worker first paths to the patient and that step transfers both patient and worker into the reserved theatre with source-room, destination-room, and direct patient echoes; otherwise the service step performs the same transfer immediately before treatment. Supply and service execution fail the request gracefully if the patient disappears, dies, enters stasis, leaves configured hospital locations, leaves the reserved theatre after preparation, or becomes unseen by the assigned worker while colocated. If a non-theatre service intentionally treats in place, the worker emits an in-room emote before beginning. If no empty theatre exists for a theatre-required service, the task blocks rather than silently falling back to an occupied room.

Exploration and surgical finalisation resolve the procedure and patient bodypart before payment. Each available treatment room is checked separately against a qualified doctor's carried items, staged phase equipment and the specific bundle an eligible supply worker would deliver. The doctor selected for escort or treatment can differ from the one available at booking. Dispatch checks knowledge and prefers a doctor who can perform the booked work with the available equipment. An explicit target overrides the service default. Automatic exploration chooses an eligible organ-bearing part. Automatic closure requires an outstanding finalisation effect on a permitted part. The hospital reserves the selected theatre at booking when theatre use is enabled.

The request stores `hospital-site-v1:<procedure-id>:<bodypart-id>` in `ProcedureParameters` for these two procedures. Staff see the resolved names. A saved choice must still match the service, doctor and patient at the start of care. Legacy plain arguments remain readable. The runner repeats the native checks on site before starting anaesthesia. Each phase checks its own tools and exposure requirements again. If a staged procedure fails between worker turns, the worker records its clinical reason on the employment step. Staff can see the reason in `hospital failures`. A missing pack can stop work after an earlier phase succeeded.

For [IV anaesthesia](../Builder%20Guides/Hospital_Builder_Guide.md#prepare-iv-anaesthesia-for-closure), the medical step saves an `anaesthesia` order in its operational payload. It identifies the service, patient, doctor, room, operation, insertion and removal procedures, cannula, drip, bag, drug, target, starting volume and concentration. The same order ID appears on the bag's transfer receipt. A zero removal ID means the cannula belonged to the patient before this visit.

| Saved stage | Live work | If the action is lost |
| --- | --- | --- |
| `Preparing` | Insert the line if needed, check the site and equipment, then wait for the measured dose to take effect. | Reconcile the bag and fail the interrupted visit. Never prime twice. |
| `Operating` | The surgical effect checks the patient and the live IV before each phase. | Preserve any completed phases, report the interruption and check the site before booking again. |
| `RemovingAccess` | The operation has finished and the bag has stopped. Only removal of this visit's cannula remains. | Keep the surgical result, release the access and complete recovery without repeating surgery or payment. |

The original fixed booking fee covers this visit. Changes to bag volume are recorded for reconciliation. Neither a tick nor a restart purchases another dose.

The worker waits while the assigned doctor has the request's live surgical effect. A procedure must attach a new effect for this patient so the hospital can track its result. When the callback completes care and routes the patient to recovery, the next worker turn closes the employment step without checking the patient's old theatre or repeating treatment. For a standalone surgical procedure, a saved unfinished service step with no corresponding effect fails on re-entry. Staff must review care and payment before rebooking. The guard relies on the saved step and does not cover a process loss before that checkpoint.

Failed request notes and employment-step diagnostics remain persisted after a procedure leaves the active queue. `hospital operations` reports only genuinely active task counts and includes the five most recent service failures with their reasons; `hospital failures [count]` provides a bounded history view including request history and task diagnostics. The general employment task list also appends the recorded failure diagnostic for failed tasks instead of displaying only `next step none`.

The action runner uses existing health systems rather than a parallel treatment model. Bedside hospital services start the same player command routes used by live characters (`bind`, `suture`, `cleanwounds`, `tend`, and `relocate`) and then leave the employment task in progress while those commands' normal delayed effects, blockers, item plans, room echoes, and restrictions resolve. Stabilisation considers binding and closing. Full treatment also considers cleaning, tending and fracture relocation. Both require an active service that allows combined use for each phase. Sort order, price and then service ID select one definition for equipment and pricing. A phase advances only after the native action reports a normal finish. The worker saves the clinical and supply changes before recording completion on the employment step. If a requested combined service has no valid visible wounds, fractures, or blood-loss need, it fails with that reason rather than completing silently. Completed stabilisation, full-treatment, surgical, and other multi-step hospital procedures emit a procedure-complete echo before any post-treatment routing. Configured surgery or implant services start the selected `ISurgicalProcedure`. When surgery removes target-covering clothing, room placement is idempotent in case removal behavior has already placed the item there, and each item is kept as a distinct stack so its recorded belongings identity remains valid for recovery routing. Surgical services can use a configured injectable anaesthetic when the patient needs to be unconscious. For IV delivery the doctor reuses a free compatible cannula or inserts one, prepares the site and connects the line. The doctor sets the rate and starts the metered drip before drawing any liquid. The operation waits for the patient's actual response. Implant services can create a configured implant prototype, pass it into the install procedure, and then continue through configured implant power and interface procedures before completing the hospital request. Staged surgical requests remain in progress until `SurgicalProcedureEffect` completes or aborts, then the hospital request is completed or failed from the effect callback.

**Implant visits.** The [implant planner](../Builder%20Guides/Hospital_Builder_Guide.md#plan-several-implant-procedures-in-one-visit) builds an ordered list of native installation, removal, power and interface operations. The planner keeps a draft on the player without saving it to the database. A selected target is either an installed item at a specific site or an earlier installation line. A quote pins the service terms, procedure, prototype revision, sites, endpoints and included work. The hospital rechecks the order against its active catalogue and the patient's body, and requires a single doctor and treatment location able to cover the visit. Every consumable counts. Reusable delivery requirements take the largest quantity needed at any one service for the same selector. For in-place visits, dispatch checks the patient's treatment room for those supplies before assigning an orderly.

Confirmation uses the existing booking transaction for the sum of the separately priced services. Included connections add no fee. A request keeps the first service as its database reference and stores a versioned `hospital-implants-v1:` record in `ProcedureParameters`. On load, the record supplies a request-local view of the services, equipment, recovery choice and anaesthesia. Catalogue price changes do not reprice accepted work. A changed procedure, unavailable device or lost access can stop treatment. A previous single-service request with keyword arguments must resolve unambiguously before it can start.

The medical step prepares the selected sites before dosing and uses the same anaesthesia throughout. The doctor creates a supplied device only at its installation line. The request records the start of supply before creating the item. It then records the item ID as well as the last started and completed lines. A removed device travels with the patient's staged belongings, leaving the doctor free to start the next installation. Each native callback must leave the expected physical result before another line can start. The booking transaction covers payment and dispatch. Medical effects, item custody and the surgical site persist through their normal game saves. See [interrupted bookings](Employment_Restart_and_Recovery.md#hospital-bookings) for reconciliation.

**Prosthetic fitting.** A [fitting](../Builder%20Guides/Hospital_Builder_Guide.md#fit-a-carved-hand) uses an existing item held by a qualified employee. The counter checks the patient's visible sever, procedure restrictions and separate phase tools in each candidate treatment room, including configured deliveries. Consent and the fixed-fee transaction bind the same item and fitter. The `hospital-prosthetic-v1:` record in `ProcedureParameters` stores the hospital, service, patient and body, fitter, room, procedure, item ID and revision, function, target and actual sever. An active booking reserves that device. The employee must still have it at handover.

The medical step records when the native action starts. The action must pass and leave the exact component installed on the patient. A failed roll, lost device or missing action after restart ends the attempt. The fixed charge stands. Recovery can take place in the treatment room. An older keyword-only fitting lacks a reliable device identity and needs staff review before a new booking.

[Blood collection and transfusion](../Builder%20Guides/Hospital_Builder_Guide.md#follow-one-bag-from-donor-to-recipient) share the stock checks used by the orderly and doctor. They check the actual connection order from the bag through a free drip to a matching cannula. A bedside visit records the original room in `OperatingTheatreRoomId` with `UsedInPlaceFallback` set. The IV ends if the patient leaves it. Stock return and delayed recovery use that room while it remains part of the hospital. The hospital prefers a compatible drip that also satisfies the service's equipment list. A service has a maximum volume in litres. A collection uses one empty, disconnected bag and can fill a smaller bag. A transfusion uses the smaller of its limit and the recipient's deficit. The hospital checks the entire product in each available bag, preferring an exact type and then compatible donor blood. Only combined care can use a full alternative supply of injectable `BloodVolume` liquid. The manager's stock figure counts physical blood by type in hospital rooms. It includes stock that may be unusable for a particular visit.

The donation service never charges the patient. Its price is a flat reward for a complete collection. A matching blood-stock policy replaces the reward with its per-litre rate on the volume below target, including zero if the target is already met. The hospital checks exact change and available funding at booking and again at the draw. Payment spends hospital cash first. A linked account in the same currency can cover the shortfall. The hospital bears any bank withdrawal fee and the donor gets the full quoted amount. The service display and self-booking give a current estimate. The doctor saves the quote based on stock immediately before drawing. Completing the measured collection earns that amount, even if removal later fails.

The worker saves the collected stock and the `payingdonor` step before releasing the IV receipt. One serializable settlement covers the `BloodDonor` debit referencing the request, an owned currency pile at the donor's location, the payment note and the same task step marked paid. The request records the coin pile ID as part of the same settlement. After commit the donor picks up the pile if able. On a recovery or waiting room escort, staff move that exact pile if it still belongs to the donor and lies loose on the original treatment room floor. This includes recovery after cancellation or on login. Piles in an inventory, a container or another room stay where they are. A lost commit reply is checked against the saved request and step. A retry also checks the matching ledger debit before creating any more coins. An unpaid earned claim keeps the request open. See [recovery](Employment_Restart_and_Recovery.md#blood-collection-and-transfusion).

A separate transfusion uses the ordinary booking fee. Stabilisation and full treatment secure the selected transfusion component once, including when the doctor needs several bags. A refused start releases the reservation. Starting the access procedure or the IV commits the phase. Cancelling later preserves the started charge.

If a service requires recovery, post-treatment routing prefers the first recovery room for all patients and tries to place helpless patients on a suitable bed-like item; the first waiting room is only a fallback when no recovery room is configured. The patient receives a direct completion-and-routing message, and the origin and destination rooms receive movement echoes. If neither recovery nor waiting room is available, the patient remains in place and the request records an audit note. Terminal hospital execution failures mark the service request failed and fail the active employment task so the assigned worker is eligible for other work; recoverable blockers such as missing prepared supplies remain blocked with the reason visible on the task list and detail views.

Terminal failures and aborted staged procedures also emit the recorded failure reason directly to the patient. If the patient is still in the reserved operating theatre, failed-treatment routing moves the patient and any colocated escorting employee to recovery, or to the waiting-room fallback, with source and destination room echoes instead of leaving the patient in theatre.

### Auctions
Auctions are implemented through `AuctionHouse`.

Current verified runtime characteristics:

- an auction house belongs to an economic zone
- it is tied to a specific cell
- it routes proceeds into an optional bank account or its virtual cash reserve
- it is surfaced through economy commands rather than being embedded into shops
- configured flat and percentage auction fees are retained by the auction house, with sellers receiving net proceeds
- auction-house building commands, including revenue-account and fee configuration, are administrator-only and reject non-admin callers before editing state
- bid receipts are retained in the auction house reserve first; refunds and seller payouts draw from virtual cash before falling back to the linked bank account
- standard player auction commands now work for both item and property lots, including estate-liquidation property lots whose names are ordinary property names rather than inventory items
- hotel lost-property bundles can be listed as item lots by the property when their retention period expires
- buyout purchases immediately settle the lot rather than waiting for the normal auction end tick
- player-listed property auctions now sell the listing seller's ownership share in the property, and lot descriptions explicitly call out that they are ownership-share sales rather than sole-control sales
- winning property-share bids transfer the sold share directly at auction completion without requiring a fixed-price property sale order
- persisted active and unclaimed lots now defer seller and payout-target resolution until the post-NPC boot finalisation pass, so auction loading no longer materialises characters before jobs are available

Item lots stay suspended through listing and, when applicable, until the winner claims them. Active-time clocks pause and absolute deadlines are retained. Auction-only items structurally finalise after materialisation. Claim and cancellation place the item before resuming its active interval. See [item lifecycle and clocks](../Items/Item_Lifecycle.md#effects-decay-and-time).

This makes auctions a distinct sales venue with different operational assumptions from ordinary retail.

### Legacy PC-Facing Jobs
Legacy jobs are implemented as a persisted economy subsystem, not as a lightweight clan payroll feature.

Verified runtime parts:

- `JobListingBase`
- `OngoingJobListing`
- `ActiveJobBase`
- `ActiveOngoingJob`
- `JobListingFactory`

Job listings currently include:

- an employer reference
- an economic zone
- an eligibility prog
- pay configuration, including pay currency
- active job records when a character takes the job

The system is integrated with job-finding cells on economic zones and with command workflows in `EconomyModule`. It remains separate from the newer unified employment-host model described below.

### Unified Employment Hosts and Task Dispatch

Automatic rule, manager-goal and payroll work shares a world-thread queue that rotates between pending operations. The dispatcher checks the time between individual decisions and bounded accrual batches. Manual evaluation still returns a complete result synchronously. See [execution limits and measurements](../Core/World_Callback_Execution.md#employment-and-management).

For a step with one destination in a permanent shop’s workshop or stockroom, a worker who cannot yet check the door lock can approach the public counter first. Stock transfers use the receiving shop. Other tasks use their own employer. At the counter the worker must still find a route, use their own keys and reach the actual room before delivery.
Unified employment is the newer host-facing employment and operations layer. It is intentionally independent from `IJobListing`, `IActiveJob`, job-finding cells, job coffers, and the `job` command.

Verified runtime parts include:

- `IEmploymentHost` and host-state shells for shops, auction houses, combat arenas, banks, stables, hospitals, durable hotel roots, and clans
- persisted employment host state keyed by host type and host id
- persisted staff `IBoard` references for host communication, separate from task routing
- employment contracts, job openings, runtime opening revision/application profile guards, applications, compensation terms, payment methods, delegated authority, payroll liabilities, manager goals, scheduled rules, action plans, active tasks, step operational state, employment register rows, and employment ledger rows
- `EmploymentWorkerAI` for NPC application, workplace travel, task claiming, action-step execution, payroll claiming, and arrears-driven resignation. `capability manager` maps to `CanManageEmploymentHost`; that capability is implicitly required by every `Manager` opening, including legacy openings whose stored requirement list predates the capability, and only a manager/proprietor contract with that capability performs worker-driven manager-goal evaluation. Ordinary scheduled-rule, payroll, lifecycle, and assignment-audit evaluation remains available to task-enabled workers. Hospital staff use the same AI: `host hospital|clinic|infirmary` narrows job searching, while `capability doctor|medical` maps to `CanPerformMedicalServices` and `capability orderly|nurse|supplies` maps to `CanPrepareHospitalSupplies`.
- shared `employment` command adapters, including `employment clan <clan> ...`, plus local host aliases on `shop`, `stable`, `hospital`, `bank`, `auction`, `arena`, and `roomrent`
- scheduled-rule authoring and condition catalogues for manual, time, stock, account, item, commodity, shop-account, register-float, tax, and weather conditions
- action catalogues for retrieval, delivery, logistics, planning, authorisation/reservation, board posts, command steps, store-account payment, tax payment, bank/virtual-cash movement, shop/register float, physical task-custody cash, exact-stock shop purchases, and native craft start/resume/output custody, and hospital service or hospital-administration actions

Current operational boundaries:

- task routing uses `IEmploymentTaskBoard`; the staff `IBoard` is only an employee/manager communication surface
- item-backed craft station reservations track capacity without blocking normal pickup or merging. Craft start/resume rechecks the saved station item's accessibility; only current craft inputs and tools receive pickup locks, which cease when their resource phase ends.
- financial actions require delegated authority plus explicit authorisation/reservation state and write employment audit evidence while reusing native finance records where available. Linked-bank transfer tasks require `WithdrawBusinessCash`; `UseStoreAccount` alone cannot debit the employer's bank account. The finance operation rechecks withdrawal authority before moving funds.
- active-task provenance and scoped approval grants persist in a versioned document bound to task, host, correlation and ordered plan. Legacy task approvals and pre-migration rule/goal issuers are not inferred; re-author old automation under an authorised manager for future financial tasks or explicitly approve an already spawned legacy task. Malformed or mismatched approval/step evidence is quarantined. Financial execution rechecks issuer authority and grant expiry/revocation. Managers can inspect, revoke or replace a grant and reconcile uncertain interrupted financial steps through audited commands; reconciliation records an evidence-backed outcome and never repeats the native operation or retries the task. Remaining work persists an explicit-retry requirement across restarts; assignment auditing, worker claims and manual assignment cannot bypass it. An authorised `tasks retry` or `tasks requeue` with a reason acknowledges recovery after all holds are resolved. Executed purchase/physical-float attempts missing durable `SelectedResources`/`LoadedAssets` evidence stay held: native inventory/cash repair cannot clear the task-custody guard, and current commands cannot attach or waive that evidence. See [Employment task restart and recovery](Employment_Restart_and_Recovery.md) for scoped verification and remaining migration/provider limits.
- executable shop-purchase tasks must be completed at a supplier shop location; commodity merchandise stays on the weighted purchase path and is not eligible for count-priced merchandise or item-selector purchases
- payroll accrual expires fixed-term contracts before evaluation, uses explicit schedule windows for hourly guaranteed-hours contracts, rejects unsupported paid cadences until explicit earning records exist, worker resignation uses employee-specific arrears, and settlement validates every accrued payable destination before funds move, debits backed employer funds before cash payables become claimable, and credits employee or specified bank-account payables through native bank transactions; hosts without a native finance adapter must explicitly expose a currency-backed finance surface
- item movement uses inventory plans where possible, with narrow fallbacks for behaviours the inventory-plan API does not model cleanly; physical employment logistics are constrained to the host's work locations and physical cash steps only consume task-custody currency piles
- physical worker task custody is verified through the body held-or-wielded item abstraction rather than hand-slot or inventory internals; host-managed stock and other virtual logistics sources carry an explicit context-managed marker so audits and step hydration do not mistake them for physical custody
- clan employment work locations are all distinct cells in properties where the clan has any ownership share plus admin-managed clan hall cells for non-property workplaces
- clan employment finance uses the clan bank account currency when present, otherwise an existing contract compensation currency where available; paid opening/task/payroll authoring that needs a host currency blocks if neither source exists, and supported clan cash movement uses `VirtualCashLedger` with the clan bank account as optional backing
- worker AI does not autonomously retry active tasks once they enter `Blocked`; blocked logistics tasks preserve any task-item custody for manager review instead of producing repeated delivery attempts
- proprietor contracts cannot be terminated by non-admin managers, and manager goals must require the combined authority of the declared goal, its conditions, and its action plan
- durable hotel roots and hotel room/rental/furnishing/lost-property internals are persisted through normalized hotel tables; hospitals persist their own service, room-role, request, and patient-debt tables
- a world hiring pass runs every five real minutes. It ranks vacancies by currency-normalised hourly pay, payroll arrears and commute distance, and counts pending applications against the available places for automatic matching. Manager approval activates the contract. Workers in employment stasis retain their room and remain eligible for hiring while ordinary NPC simulation is stopped.
- permanent assignments use the existing stored contract duration. They retain payroll liabilities and delegated role authority until an administrator terminates them. Medical workers and hospital orderlies require their respective treatment and supplies AI capabilities during automatic matching and permanent assignment.
- central scheduled-rule evaluation runs once per minute and worker AI can also evaluate its current host before claiming work
- legacy shop/stable employee XML, bank/arena manager lists, and the PC-facing job system are not migrated into the new contracts by default

### Clan Finance, Budgets, and Payroll History
Clan finance is implemented across the clan and economy layers. Clans can nominate a default bank account, use physical treasury rooms, and now maintain per-currency virtual treasury balances for payroll float and appointment-budget drawdowns.

Appointment budgets are persisted as `ClanBudget` rows with:

- a clan
- an assigned appointment
- an optional backing bank account and a currency
- an amount per recurring period
- the current period start, end, and drawdown
- an active flag

Budget drawdowns are persisted as `ClanBudgetTransaction` rows and also write virtual treasury ledger records. Each transaction records the budget, actor, optional backing bank account, currency, amount, MUD time, period window, balance after withdrawal, and audit reason. The runtime rolls the current period forward lazily when a budget is reviewed or used; historical drawdown rows remain available for audit.

Creation validates the persisted budget-name capacity of 200 characters; new budget and drawdown constructors also enforce the name and 1000-character audit-reason invariants before persistence. The draw command validates the full audit reason before changing period or money state. Generated bank withdrawal descriptions are truncated to the 255-character database capacity at whole Unicode text-element boundaries; an otherwise valid draw is not refused because its composed description is longer. The full reason remains in the clan drawdown record and virtual treasury ledger. For the in-repository `BankAccount`, the virtual ledger formats the actual bank-funded amount once before changing funds, then an internal bank helper stores that exact bounded description in transaction history and persistence. Currency formatting is not reevaluated when recording the withdrawal. `IBankAccount`, the two-argument bank withdrawal method, and the twelve-parameter `VirtualCashLedger.Debit` retain their original public signatures; no optional withdrawal interface is required. Fully virtual draws do not format a bank description or withdraw bank funds. Existing bank and virtual ledger mutation order is retained; this path does not make the separate persistence operations atomic.

Clan balance-sheet review is a reporting surface rather than a separate ledger. It aggregates currently loaded economy state from clan-owned bank accounts, virtual treasury balances, owned and leased properties, property lease revenue and commitments, shops tied to clan property or clan bank accounts, controlled economic-zone revenues, payroll commitments, budget commitments, and outstanding backpay.

Clan payroll history is persisted separately from the employment/job subsystem. `ClanPayrollHistory` records nonzero grade and appointment accruals, pay collections and authorised manual adjustments. Each scheduled award still applies the backpay cap, including when the grade pays zero. A zero award creates no new accrual row. Reports use database totals by entry type and currency across the full selection and load only the latest 50 entries by ID. This gives clans an audit trail for their rank, appointment, and individual payroll activity without changing the broader `JobListingBase` / `OngoingJobListing` employment model.

Unified clan employment is separate from this legacy clan payroll history. Clan-host contracts, openings, task boards, scheduled rules, manager goals, employment ledgers, and payroll liabilities live in the unified employment-host model; clan rank/appointment payroll remains the existing clan payday system.

### NPC wages and funded retail

`WageService` adds a standing collection instruction to a named NPC's monthly clan payroll. A game without an approved group keeps its existing payroll and shops. No member can inherit a wage account by obtaining a job, replacing an office holder or sharing an NPC template. The first adapter covers rank and appointment pay in a single zone currency. PC payday, municipal commissions, employment contracts, projects and job listings retain their existing settlement paths.

1. At startup, clans register payday listeners after the civil records and characters have loaded. If a payday falls exactly at startup, the listener can run immediately. It posts each actual increase in native backpay and the corresponding approved wage claim together, once. The approval identifies the member, grade, rate and optional appointment. The usual collection delay still applies, so the award creates no spendable balance. Rewinding the calendar cannot reissue that payroll. A shortfall, a changed grade or a bonus remains visible.
2. The game heartbeat checks only the registered groups and desks. The game calendar determines the delay and daily retry limit. A functioning desk, fixture, authorised banking arrangements and any required chest must still exist. Ordinary claims require a permanent, autonomous NPC. Offstage, stasis, possession and a conflicting lease suspend collection. Frozen estate claims use the recorded identity.
3. Each desk protects the approved floor, relevant budget commitments and other claimants. It projects renewed allowances even when no one has opened the budget. A budget with a separate bank can still draw on shared virtual float, so payroll preserves the exposed float and can use the payroll bank for the difference. It draws treasury coin with exact change, then virtual float, then eligible deposits without a withdrawal fee. It pays older claims first and divides one date's shortage proportionally in spendable units, rotating ties. Existing debt remains attached to the original member through departure. Ordinary payday cannot collect the same earmarked debt.
4. Only an enabled, named income line can generate money. Verified current service qualifies up to the desk's monthly ceiling after measured receipts and previous support. Funds are measured against the last reconciled treasury total. An unexplained drop requires staff review. Older debt, vacancies and frozen accounts cannot use this allowance. A supplement goes straight into the qualifying gross settlement.
5. A payment reduces backpay, records payroll history, handles salary withholding once and credits net pay to the character's virtual balance under `Wage:<zone id>`. Local funds, savings, fractional rounding reserves and exceptional arrears are restrictions on that one balance. Unrepresented domestic costs are an explicit sink. Unused balances do not expire. While a regular payment is overdue, optional shopping stops and essentials may use a limited amount of savings.
6. A `WageShopper` pays the public tax-inclusive price from one eligible household. Each person may buy once per local game day. Staple priority reserves a willing purchaser without removing any stock. Longest wait and a persisted tie cursor determine the buyer. The shop checks the shelf, original priced portion, current quote and reserve again at settlement. A successful transaction consumes one safe item or portion, credits the till once and records the buyer and tax. Replenishment and item cleanup follow commit. No goods, private coins or travel are required of the NPC.

Groups, desk books, household allocations, cursors, immutable receipts, staff amendments and commit markers use the versioned civil registry. The shopper row stores its pairing, interval, appointment, last slot and stress sample. The existing cash ledger owns the money. The guarded settlement saves the affected native records together and verifies an ambiguous commit against an independent read. Staff can retry an interrupted visit on its original game day with `shopper run`. A purchase or recorded skip closes it. Pausing closes outstanding visits. Pairing starts only after a funded collection, leaves the next ordinary appointment in place and alternates at the former cadence. Restoring the ordinary schedule keeps transactions and starts at the first unconsumed date.

An optional [choice list](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#give-a-wage-visit-alternatives) separates the wage buyer's limits from the population budget. The shopper stores the active list and any draft. The group records suspensions and the approved revision due at payday. An interrupted visit finishes on its original terms. The service rechecks and applies all reviewed lists together or retains the existing lists.

Each appointment tries up to four goods, starting with the one the group last bought longest ago. The most recent purchase date for each listing comes from the household accounts, including former members. One stress decision covers the entire visit. The receipt records attempted offers in order. The first successful offer uses the appointment. Only the original essential purchase within its original limits qualifies for arrears relief.

Choice purchases deposit exact coins in a suitable till or linked trading stall when possible. Otherwise the shop receives one credit to its cash balance. Single-line shoppers without a list keep the original cash credit. A [till sweep](#surplus-till-cash) can move eligible coins into working funds for paid replacement orders.

See [the setup and recovery guide](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#fund-purchases-from-npc-wages) and [wage probate](Estate_Probate_and_Item_Ownership.md#household-wages).

### Estates
Estates are now a live persisted subsystem.

Verified current runtime behavior:

- enabled zones open probate for captured assets and qualifying loan obligations
- an optional [race-based probate office](Estate_Probate_and_Item_Ownership.md#optional-human-probate-policy) also records empty cases, links each case to the final death and can cover otherwise unassigned physical zones
- guests never produce estates even though they are characters
- outside civil eligibility, the game-wide `NpcEstateProg` determines NPC eligibility and defaults to false when missing or invalid
- living characters can create zone-local `EstateWill` records in advance and populate them with approved bequests before death
- estates advance from `Undiscovered` to `ClaimPhase` on the zone discovery timer or immediately through `estate open <id>`
- managers can request liquidation with `estate liquidate <id>`. The civil policy blocks unresolved claims and holds, uses available balances first and schedules one eligible sale at a time
- all non-admin player-facing estate interaction is gated to probate-office cells configured on the economic zone
- claims, assessment, liquidation, auction integration, and finalisation all persist through the database layer
- item ownership is part of the runtime path for estate transfer and morgue recovery rather than a missing prerequisite
- approved claims only force liquidation when the claim actually needs cash settlement rather than an in-kind transfer
- unresolved cash distributions to characters are now persisted as estate payouts for later collection at the probate office

The estate system remains intentionally conservative about item capture:

- items already owned by someone other than the deceased are excluded from the estate
- unowned items on the deceased are included as presumed ownership
- known deceased-owned items are included as direct estate assets

Verified current assumed-value rules:

- property uses the current listed reserve price when actively for sale, otherwise the last sold value, and estate value scales by the deceased's ownership share
- bank accounts use their live balance, converted into the estate zone currency when necessary
- items use prototype inherent value first, then the average matching shop sale price in the same economic zone, then the average matching vending-machine sale price in the same economic zone, and finally zero if no price can be inferred

Verified current claim and finalisation behavior:

- claims may target a specific property, bank account, or item instead of only generic cash
- targeted claims default to the current assumed value of the referenced asset
- targeted non-secured claims can be resolved by transferring the claimed asset in kind instead of liquidating the whole estate
- duplicate approved targeted claims against the same asset are blocked
- line-of-credit debt attaches to an existing estate and cannot create one on its own
- partial property ownership held by the deceased is inherited in kind and is not eligible for estate liquidation
- will bequests are represented as pre-approved targeted claims and are revalidated against the real captured asset set at death

### Morgues and Corpse Recovery
Economic zones now expose a two-room morgue model:

- morgue office for public command interaction
- morgue storage for corpse and belongings custody

A [civil mortuary](Civil_Mortuary_and_Court_Custody.md) can assign collection to a pair of civilian bearers in the designated authority's area. Direct intake, volunteer transport and bearer transport share one receipt. Funeral release is independent of estate distribution. Investigative holds and revival review block release.

The default patrol workflow remains available elsewhere.

- `report body <corpse>` creates a legal-authority corpse-recovery job for the local enforcement zone
- patrol dispatch prefers patrol routes configured with the dedicated `CorpseRecovery` strategy when one exists
- corpse pickup now uses a dedicated corpse-recovery patrol strategy rather than the generic investigation strategy
- successful recovery echoes a configurable static string and then ends the patrol immediately
- patrol dispatch picks up the corpse and moves it into morgue storage
- morgue intake only strips possessions into a bundle and opens probate when an estate actually exists
- if no estate exists, the corpse is still stored and its belongings remain on the corpse
- `morgue` commands in the office list releasable corpses and personally owned belongings

Morgue intake refuses a final corpse with an unresolved original body or owner, or a body
different from the owner's current body, before
estate lookup, removal from custody, relocation, effects, stripping or probate changes.
`TryIntakeCorpse` reports custody success separately from the optional estate: a valid
intake without an estate still succeeds. Recovery only emits its success emote and marks
the report completed after successful intake. Refused unresolved remains retain their
location, effects, estate state and assigned recovery report for later resolution.

## Important Runtime Flows
### Currency Parsing and Description
The runtime currently separates money input from money display.

Input path:

- user text is matched against division abbreviation regexes
- matching values are converted into base currency units
- currency piles and carried coins can then be counted or manipulated against those abstract amounts

Output path:

- code asks a currency to `Describe` a value using a pattern type
- the currency selects a description pattern and renders ordered elements
- division conversion and rounding behavior are per-element, not hard-coded globally

This design is why FutureMUD can support very different notation schemes without rewriting higher-level systems.

### Shop Pricing, Taxes, and Transactions
After world items load, `Shop.PostLoadInitialisation` rebuilds each merchandise line's item IDs and quantities from the shop's physical stock. This includes the contents of a linked market stall. Loading saved stock creates no transaction. Subsequent stocktakes compare the observed quantity with that opening count and account for any unexplained gain or loss.

Permanent shops load the existing till and shopfront links before reconciling them by item or room. Saving in a fresh context preserves matching links. Permanent shops, including restaurants, save explicit display designations in `ShopDisplayContainers`. Each row links one shop to one physical game item. Startup loads the IDs with the shop, before it needs to resolve the fixtures. A fixture appears in `DisplayContainers` only while it is a top-level item in a room belonging to that shop. Moving it away temporarily preserves the link. Removing the designation deletes the link, and deleting either the shop or the item cascades to its links. Merchandise preferences and tills retain their separate records.

Shops persist the selected market ID independently of the resolved object. The economy loads before markets, so a shop resolves its market on demand and retains its selection through a save during startup. A merchandise quote checks tags on its prototype and, for a commodity, the tag on the profile. A physical pile also supplies its own commodity tag. Tag matching includes descendants. The highest matching multiplier applies once, including for an empty shelf. A profile with `IgnoreMarketPricing` supplies a neutral multiplier and zero flat adjustment to the shop and employment purchase estimates.

For a commodity sale, the adjusted price of one pricing unit at or above one base currency unit rounds up to a whole base unit before tax. Listing, settlement and volume pricing use that rate. This keeps whole units payable in a currency with a base coin and avoids paying a higher fractional buyback than the sale price solely through truncation. Rates below one unit retain their precision until the requested weight has been priced. Untaxed partial weights and buybacks can still require non-cash payment.

Commodity quotes convert the weight ratio to 15 significant decimal digits before multiplying by the decimal unit price and tax. Market pricing uses the same precision when a formula returns a `double` or when summed flat price pressure enters the decimal multiplier.

The current shop price flow is:

- merchandise provides an effective pre-tax price
- the owning economic zone applies any matching sales taxes
- the selected payment method determines which money source is debited
- the shop updates its balances and transaction records
- the zone later rolls those outcomes into financial-period results and outstanding taxes

Important current detail:

- the shop API already exposes a detailed-price surface and a deals surface
- native `ShopDeal` pricing supports sale and volume deals; employment automation can create, modify, and cancel those shop-owned deals without mutating market influences

### Autopay and Financial Period Closure
Two loops matter operationally:

- hourly autopay of taxes for shops that allow it
- date-driven closing of financial periods inside each economic zone

During financial-period closure, the zone currently:

- finalizes the old period
- creates the next period
- computes gross revenue, net revenue, sales tax, and profits tax per shop
- updates outstanding balances, tax credits, and historical revenue
- prunes old retained periods
- schedules the next close event

### Market Heartbeats and Virtual Shoppers
Markets are not only static price tables.

Verified current active behavior:

- market populations receive a heartbeat on the scheduler
- markets refresh cached prices hourly and invalidate them when pricing inputs change. The first quote at or after a scheduled start or end also refreshes prices using the market's game calendar. An influence takes effect at its start and ceases at its end. Ending an active influence preserves a copy of that instant, even if the calendar advances or staff repeat the action
- populations recalculate stress against configured needs and thresholds
- population stress is now the uncovered budget shortfall after applying both income and any accumulated savings
- populations can accumulate savings when their effective income exceeds current market-adjusted costs, up to a per-population savings cap
- populations consume savings before any remaining shortfall becomes stress. Only the budget heartbeat settles that change. Loading, linking population income impacts and editing a population preview the budget without crediting or spending reserves
- stress thresholds can execute progs on entry or exit
- falling stress uses a per-population hysteresis buffer so a threshold stays active until stress drops below `threshold - flicker threshold`, preventing rapid on/off oscillation around the boundary
- shoppers can choose shops and items according to scripted weights and buy items through the shop-facing virtual shopper path
- an opt-in population shopper checks current stress to limit discretionary units after buying essentials. It reads the population's existing stress without settling savings again. A visit can only use the selected market's shops in the shopper's zone
- the population shopper rechecks eligible physical stock, the reserve and the tax-inclusive quote at checkout. A sale uses the shop's usual virtual sale, tax and restocking records. One-shot visits pause at the appointment even if nothing is bought

An administrator can use `shopper run <id|exact name>` to request one additional simple or population visit. For a wage shopper this command can only retry an interrupted same-day opportunity. The shopper uses its normal eligibility and budget checks. Paused shoppers refuse. The extra visit leaves the scheduled listener, next date, interval and pending one-shot pause intact. The log identifies the staff character. A simple shopper uses the actual total charged for a stack or a whole commodity pile. A population shopper buys one item or one complete priced portion of a commodity at a time. The stored portion must still match the merchandise. A partial sale leaves the remainder of the original pile on display.

### Verified current market-price and income calculation shape
- category price multipliers are now calculated as the market formula result plus the summed flat percentage price adjustments for that category, clamped to zero or above
- standalone categories still calculate supply, demand, and flat-price pressure directly from active influences
- combination categories now read cached per-market weighted averages of their constituent categories rather than recursively querying live child prices on every access
- item market pricing still selects the highest applicable category multiplier, and combination categories participate in that same max-selection logic when their tags match an item
- the stock seeder now demonstrates this with family-level combination categories such as `Medicine`, `Writing Materials`, `Clothing`, `Intoxicants`, `Household Goods`, `Hospitality`, `Entertainment`, `Personal Services`, `Communications`, `Military Goods`, and `Professional Tools`, using non-equal stock weights over the current `UsefulSeeder` direct child tags while leaving more world-specific baskets such as `Nourishment` for builders to tune themselves; the medicine family weights include herbal remedies, treatment supplies, surgical supplies, and prosthetics/mobility, while Clothing includes work, ceremonial, religious, and maritime categories alongside simple, standard, winter, luxury, and military clothing
- seeded sector-wide templates target aggregate combination families for their direct weighted components, and still target deeper standalone descendants under those families so specific categories such as weapon, ammunition, prepared-meal, or service subtypes are not left without baseline external pressure examples
- a population's effective income factor is now `(base income factor + additive impacts) * multiplicative impacts`, clamped to zero or above
- population savings and savings caps are stored as budget-cycle multiples rather than literal time spans

This means the current implementation already supports a light economic simulation layer without requiring every purchase to come from a live player.

## Integration Surfaces Outside `MudSharp.Economy`
### Commands
The economy command surface is broad and split between general economy commands and property-specific commands.

Important command homes:

- `MudSharpCore/Commands/Modules/EconomyModule.cs`
- `MudSharpCore/Commands/Modules/PropertyModule.cs`
- `MudSharpCore/Commands/Helpers/EditableItemHelperEconomy.cs`

The editable-item helper is a particularly important integration seam because it standardizes admin creation and editing for multiple economy object types.

### FutureProg
The economy system is script-aware.

Verified current FutureProg integration includes:

- built-in conversion functions for currencies and banks
- currency utility functions for counting, loading, giving, and taking money
- economy functions for market influences
- item ownership functions for checking direct ownership, property trust, clan-authorised property use, typed shop/bank ownership, generic employment-host ownership, and ownership mutation
- FutureProg variable registration on banks, bank accounts, bank account types, currencies, markets, market categories, shops, and merchandise
- exact FutureProg reference support on properties, property keys, leases, lease orders, sale orders, economic zones, and channels, including persistent variable-register references
- `property(location)` and the `ispropertyowner`, `ispropertyleaseholder`, and `ispropertytenant` queries, which use the existing property access rules
- `sendchannel(channel, character, text)`, which delegates to the normal channel delivery and permission path rather than bypassing membership or speaker checks
- item variable registration for durable `hasowner`, `ownerid`, and `ownertype` metadata; the object-valued `owner` remains available when the owner has a native FutureProg type
- multiple permission and selection hooks in banks, jobs, shoppers, shops, taxes, and market data

This matters because many higher-level world rules are intended to be configured by builders rather than hard-coded into the runtime types.

Property children deliberately have no parallel global registry. Their durable FutureProg and variable-register references resolve through the live property collections; active and retained expired lease records are both addressable by ID. Property mutation remains on the existing consent-aware and transactional command/runtime paths.

### Game Items and Effects
Economy behavior also reaches into the item and effect systems.

Verified current item or effect integrations include:

- `CurrencyGameItemComponent`
- `BankPaymentGameItemComponent`
- `MarketGoodWeightGameItemComponent`
- `ShopStallGameItemComponent`
- `StableTicketGameItemComponent`
- `ItemOnDisplayInShop`
- persisted item ownership metadata on `GameItem`, used by economy commands, estate flows, and property-oriented FutureProg rules
- persistent `PrivatePropertyEffect` cell controllers and shared property/employment-host access decisions used by builder commands, work permits, FutureProg, and automatic trespass checks
- `RestockingMerchandise`
- `ShopStallNoGetEffect`

These integrations are how abstract systems such as currency, payment instruments, weighted market goods, and transient stalls become concrete in the world.

## Extension Seams
### Registered or factory-driven seams
Several extension seams are already designed for type registration rather than switch-heavy modification:

- `TaxFactory` for tax types
- `ShopperBase` loader registration for shopper types
- `JobListingFactory` for listing variants
- `Shop.LoadShop` for shop runtime types

### Builder and clone seams
Many economy objects support cloning or standard editable workflows:

- currencies
- markets and market categories
- market influence templates and influences
- market populations
- shoppers
- many builder-created runtime records through editable-item helpers

This is a strong signal that FutureMUD expects builders to author and duplicate economy content in-world, not only through seed data.

### Inferred design implication
When adding future economy features, the safest path is usually:

1. extend the public interface in `FutureMUDLibrary` if a new capability is genuinely cross-project
2. persist the new state in `MudsharpDatabaseLibrary`
3. hook the runtime type into existing factory or loader patterns where possible
4. expose the feature through builder commands rather than relying on manual database setup

That sequence is inferred from current implementation style rather than enforced by one base class, but it matches the design of the existing subsystem well.

## Admin Economy Analytics Runtime

[Snapshot profiling](../Core/World_Callback_Execution.md#synchronous-persistence-profile) distinguishes the Discord digest check from actual periodic, rollover, manual and baseline captures. It times the holdings census, grouping, rolling volume, employment market and final write separately. The physical cash census resolves each component's root once per scan and reuses it when attributing custody. It skips coin definitions when no currency components exist and skips secondary body lookup when primary bodies account for the whole batch. No custody result survives into the next scan.

The service builds the header and entries outside EF tracking until collection is complete. A nested save through the ambient database context cannot publish the unfinished capture. The service attaches the complete graph at the write stage and updates its last-capture timestamps only after `SaveChanges` returns. A caller's surrounding transaction can still determine the final commit.

`IEconomyAnalyticsService` is the canonical runtime entry point for economy-wide reporting. It deliberately keeps monetary layers separate: physical currency, positive customer bank deposits, overdraft debt, virtual host balances, bank backing reserves, and property equity are separate holding metrics. Bank reserves are backing assets and are never added to broad liquid supply. Starting role allowances enter the physical money supply on delivery, with a source posting for the receiving character. An outstanding allowance is an entitlement and does not increase physical cash. The census counts each zone's spendable `TotalRevenueHeld` once and excludes its mirrored virtual-cash row. Remittance moves value into the jurisdiction even in worlds whose older treasury balances predate the virtual ledger. A shop’s rounding balance, its separate ledger of working funds and its physical take are all counted. Moving cash from the till into working funds changes the distribution between those layers and preserves their combined value.

Holding and ledger records retain native values and contemporaneous global-base values for calculation, filtering, and cross-currency comparison, but reports never expose those raw decimal base units. Native values are rendered through their own `ICurrency.Describe(..., ShortDecimal)` pattern. Cross-currency totals first convert the stored global-base value into the base units of `EconomyAnalyticsGlobalDisplayCurrencyId`, then use that currency's same description path. An unset value of `0`, a missing currency, or a currency with no usable global conversion falls back to the world's first currency; if that legacy currency has a zero conversion, the first usable currency is selected instead. This setting is available through static configuration and through `economy config currency <currency>`; changing it affects presentation only, not stored analytics values.

The physical-currency census reads both current `Currency Pile` and legacy `Currency` components so offline PC inventories remain visible, walks container ancestry to its root, and classifies custody in this order: explicit ownership of the pile, ownership of the outer container, body custody, shop till, clan treasury, property, or unclaimed cell. An ancestry walk fetches only currency piles and their actual parent chains; custody lookups are then restricted to those root items and relevant cells rather than loading the complete item-location tables. Character control is resolved in bounded batches from persisted owner references, so bank-account reporting does not materialise offline characters or issue a query per account. Body-custody attribution excludes archived canonical tombstones and requires a non-null physical body pointer. A loaded currency component overlays its current in-memory value on the persisted row so unsaved coin changes are reflected without counting the same pile twice. Malformed component XML and conflicting treasury/property claims are reported as ambiguous rather than silently assigned.

PC control means effective access by an ordinary account-backed, non-admin-avatar character. Direct character holdings remain individually attributable. Clan, shop, property, leased-property, bodyguard, and controllable-instance paths are reported as shared PC-controlled wealth when their effective access resolves to such a character. Shared organisational wealth is not attributed to a single PC for inequality calculations. Property equity uses an active visible sale reserve or otherwise the last sale value, multiplied by each owner's share; leaseholders control cash in the leased property but do not receive its equity.

`EconomicActivityRecords` is an append-only semantic ledger. Each row stores UTC time, the economic zone, current financial period and zone calendar keys, native value, contemporaneous global-base value, and source/destination control buckets resolved at event time. Exchange volume includes sale/service/property consideration; gross movement adds genuine owner-to-owner transfers, sources, and sinks while excluding internal layer movement. Volume reports aggregate matching rows in SQL and return only the small activity/control summary; they do not hydrate the bounded ledger window into the game process. New installations begin with an empty ledger and report their coverage start rather than treating bounded bank or shop histories as complete backfill data.

Cash-gift ledger collection is independently controlled by `EconomyAnalyticsCashGiftsEnabled`, default `false`. Passing the same coin back and forth therefore cannot grow the activity ledger in a default installation. An operator may opt in through static configuration when individual gift history is useful and accept the storage cost of repeated gifts. With collection off, gross-movement reports omit cash gifts; other activity types and existing history remain available. A living-recipient currency gift is recorded only after denomination and custody changes commit, using the actual coin value rather than the requested amount. Failed transfers and corpse gifts do not record cash-gift activity.

Snapshots are stored as an atomic `EconomySnapshots` header with aggregated `EconomySnapshotEntries`. The runtime takes an initial baseline, then checks the due time from the last successful baseline/periodic capture during the fuzzy-minute heartbeat. The default interval is 24 hours with financial-period rollover snapshots enabled. Manual and rollover snapshots do not move the periodic cadence. Snapshot collection can be disabled entirely without deleting history or disabling the live census and activity ledger. The risk report and Discord digest flag the next scheduled capture once it is more than ten minutes overdue. Disabling snapshots suppresses this alert. The digest checks reserve coverage and the schedule before the heartbeat attempts a catch-up capture.

Staff can inspect durable postings with `economy journal`, follow one reference with `economy settlement`, and summarise native currency sources and sinks with `economy issuance`. An informational row carries no volume. Both foreign settlement legs can be inspected, while the world movement report counts the sending leg once. See [currency issuance, query performance and recovery](Economy_System_Workflows_and_Integration.md#currency-issuance-and-retirement).

### Employment analytics

`IEconomyAnalyticsService.GetEmploymentMarket` combines posted, unarchived legacy job listings with unified host openings that accept applications. Full, suspended, filled and closed host postings are excluded. Vacancies are remaining positions, not posting counts; unlimited legacy listings are shown separately rather than assigned an invented capacity. PC-accessible means the posting does not forbid PCs, not that every PC meets its eligibility requirements.

Employment counts deduplicate character IDs. Active and suspended host contracts and unfinished legacy jobs count as employed. Host and role breakdowns describe unified employment only. The free labour pool consists of loaded, living NPCs with an `EmploymentWorkerAI` whose search is enabled and no current employment anywhere, including outside the queried zone. Hosts/listings are scoped by their economic zone, while free workers are scoped by their current cell. Free capability counts overlap: a worker may be both medically capable and manager-capable. They describe configured capabilities, not a guarantee of eligibility, pay acceptance, pathfinding, schedule or immediate task availability.

Volume aggregation additionally sums payments by currency and activity whose destination is a directly PC-controlled Character. Source-side PC involvement, shared organisational control, NPCs, staff and internal movement do not qualify as PC income. Unified payroll uses its existing settlement boundary (cash made claimable or a bank payment); legacy jobs record wage activity when collected, and clan payroll history records a clan payment on `PayCollected`. Accruals and administrative backpay adjustments are excluded. Project pay remains separately identifiable. Original currencies and contemporaneous global values are retained, including when legacy wages are converted during collection.

The [employment census](../Core/World_Callback_Execution.md#employment-market-reads) uses the same market for live reports and snapshot counts. The eight native employer types expose `IEmploymentHost.HasUnloadedEmployment` while their lazy state is absent. For those hosts the census reads active and suspended contracts and open positions in batches. It skips missing, archived and pending-activation characters. A PC or NPC occupies one position per qualifying contract on its original opening. NPC headcounts count distinct workers. A contract in another zone still removes a jobseeker from the local free pool. Hosts with live state and custom hosts use their own collections. Each report reads again, so hires and changes to openings are visible on the next report.

Each new snapshot records PC-accessible posting count, total NPC employment/free labour, host vacant postings/positions, employed medical workers/managers and free medical/manager capabilities. It also records rolling real-day PC job, project and clan income separately for every convertible currency, including zero values. Count metrics use the existing snapshot entry scalar fields without currency conversion; the required currency foreign key is only a storage anchor. Income metrics retain native and global values. Every world trend uses world snapshot headers only. Zone trends use only that zone's headers. Separate currency-specific supply, wealth, exchange and movement series start at the first capture with a currency breakdown. The legacy total displayed under a snapshot's primary currency continues to serve aggregate history. Filtered reports never attribute a mixed total to that currency. Existing snapshots have no new metric rows and are not backfilled. Per-host and full role/capability breakdowns remain live reports. No EF schema change is required.

## Hospital Security and Integrity

For [combined hospital care](../Builder%20Guides/Hospital_Builder_Guide.md#compare-stabilisation-and-full-treatment), the worker rechecks the patient's visible treatment needs and reachable stock before each phase. The hospital secures the price for the phase's eligible units against the patient's prepaid credit and debt allowance. Cleaning counts each wound once. Ordinary tending and anti-inflammatory treatment count separately. A retry during the same action can consume another supply without a second charge. Waived care keeps the quote without accessing the debt account. A refused debit leaves earlier charges intact.

The account, receipt and employment step share a transaction. A bedside reservation first records `pending=true`. Once the native command attaches a new action to this patient the worker saves its start before letting the action run. A refused start reverses just that reservation. A failed reversal leaves the pending charge for a later release attempt. A committed reversal saves `released=true` in the same transaction so an interrupted worker cannot treat or debit the patient again. A lost commit reply is checked against the request, task, step, exact payload and cumulative amounts. The caller discards superseded tracked rows before saving the next step. Existing count-only records can be reconciled once. Inconsistent paid records stop for review. See [hospital restart checks](Employment_Restart_and_Recovery.md#hospital-bookings). Effects are transient. The engine still dispatches commands and heartbeats synchronously.

`HospitalService.ConsentPolicy` persists either `InformedConsentRequired` or `EmergencyPresumedConsent`. Informed consent is the default. A third party can only request care for an unconscious or helpless patient if the service permits emergency presumed consent. Either policy requires an able patient to accept someone else's offer. Stabilisation is the sole existing service backfilled to emergency presumed consent by `20260816012516_HospitalServiceConsentPolicy`, and managers set the policy with `hospital service set <service> consent informed|emergency`.

An able patient can have one pending hospital offer for two minutes. It is a transient `Accept` effect with `hospital` and `treatment` keywords. Both parties see the service, hospital, effective target or parameters and who pays. `accept ?` lists the original offer, even after an edit. `accept help` shows command help. Decline, timeout and server restart leave no booking or charge.

On acceptance the same requester and patient must still be present together in the original room. The requester must be conscious and able to see the patient. Fighting or hiding prevents booking. The hospital must still serve that location and be open. The same service must still be active and available for standalone requests. The command compares the quoted name, service type, price, currency, consent policy, parameters, theatre and recovery choices, procedure and implant references including the implant revision, anaesthesia and blood volume. It checks the current debt or waiver permission, active requests, staff and supplies before booking. A changed offer requires a new request. The checks bind the offer up to acceptance. They do not version the hospital catalogue for the duration of treatment.

For a fixed charge, cash and bank items come from the requester. Cash selection checks actual tender and exact change. Bank payments require the same authorised item in accessible inventory, the original account, an unchanged withdrawal fee and enough funds for the price and fee. A same-bank payment needs no external reserves. A hospital with no linked account receives virtual cash. A configured receiving account must be active, distinct from the payer's account and in the hospital's currency. Only the requester sees the withdrawal fee. Medical debt uses the patient's account, including any prepaid credit. A waiver and a donor service take no patient payment. The combined-care rules above still apply.

New bookings settle the immediate payment or debt, service request, employment action plan, task, task link and creation register entry in one transaction. The game publishes the request and task after commit. An exhausted bank item loses its authorisation in that transaction. The game removes the item after commit. On a failed save, the game restores in-memory balances, tender and item uses and discards the unpublished work. If the commit reply is lost, a fresh locking read checks the request ID and task GUID before the game confirms or reverses the booking. This uses the existing synchronous settlement guard. If the database cannot answer that check, the game thread waits and retries until it can determine the result. Both players receive the same request ID on success. A later clinical failure or cancellation has its own rules.

Availability calculates the same explicit-equipment, implicit wound-care, and implicit IV/blood supply plan that task creation uses. If those supplies are not fully staged, an able, unassigned worker with both `PrepareMedicalSupplies` and `CanPrepareHospitalSupplies` is required before any cash, debt, request, or task is created. A medical worker may acknowledge an already staged bundle. Edits to equipment used by an Active or Satisfied hospital stock goal additionally require the goal's complete authority set, except for administrators.

Cancellation is exact-request scoped. Hospital-started `SurgicalProcedureEffect` instances carry their originating hospital request id and only matching effects are aborted. Blood cleanup uses the linked task's assigned worker plus its persisted current/used IV container ids; it moves no untracked theatre, container, employee, or cancelling-player bag.

## Restaurant and Cafe Service

During staffed preparation, a reserved plate or package is placed at the employee's layer and route position for the ordinary inventory check and transfer. The whole item must fit. The restaurant puts the filled container on the kitchen pass or returns an unused container to its store. If an inventory callback moves the container elsewhere or takes custody, preparation fails for recovery and leaves the container with its new owner.

When a restaurant sends an employment worker to another room, the worker waits there for the next service tick before resuming idle travel to the shopfront. This lets a server collect food from the kitchen or return an empty plate. The temporary trip belongs to the worker and the active restaurant. It grants no access or duties, and is discarded on restart. The persisted order and physical items determine what service can resume.

Restaurant saves retain room assignments by room and role, table designations by item, and kitchen storage by item within each shop. They update storage roles in place and add or remove only the links that changed. The shop and its configuration share the same save batch.

Automated table and takeaway service remove a prepared item from its kitchen or serving room before delivery. Each order keeps the identity of its dish or package, including when the customer has no free hand. A change of custody during removal prevents a second placement.

`RestaurantMaximumOrderQuantity` defaults to 100 servings per order and is clamped to 1–1,000. Each orderer may have at most 1,000 queued, preparing or ready servings at one restaurant, preventing repeated small orders from bypassing that bound. New requests are validated before menu pricing, payment or persistence. Persisted quantities outside 1–1,000 fail for manager recovery before stock loops, NPC crafting or automated item creation; existing payment records are preserved. Lowering the configured limit does not invalidate already accepted quantities within the hard ceiling. Wait calculations saturate without tick overflow, and ready timestamps saturate at the last valid date.

`IRestaurant` is a specialised `IPermanentShop`, not a parallel payment or tax system. `Restaurant` keeps the normal shop's economic zone, ledger, taxes, tills, virtual cash, bank integration, merchandise, and `EmploymentHostType.Shop` employment host. Its additional durable state is the restaurant configuration, designated physical tables, menu entries, table sessions and participants, orders, order-item provenance, payment/refund records, server cleanup cadence, restaurant service-emote templates, one restaurant-wide outer-takeaway-bag prototype, and physical kitchen storage-role assignments. `FuturemudLoaders.LoadEconomy()` loads that graph with the shop so reboot recovery resumes the same queue rather than inventing a second economy path.

A designated table must be a physical item carrying both `ITable` and `IContainer`, placed in a configured service cell. Restaurant cell roles are `Service`, `Internal`, and `Kitchen`. A diner may move anywhere within the restaurant's configured footprint without being treated as leaving; a kitchen remains part of the shop for staff but is not a customer table-service area. A short persisted abandonment-pending state gives returning participants time to re-enter before a skipping-bill crime is considered. A persisted abandonment marker prevents repeated reports, and each unpaid orderer is considered separately rather than accusing a recipient whose meal was paid for by somebody else. A fully paid session can be closed to new orders while its already-queued service remains deliverable.

Table sessions keep accepted membership for their lifetime. An empty table creates a session with the first character accepted. An occupied table admits a requester automatically only for a current shared party or when an existing, in-scope participant evaluates `participant.IsAlly(requester)` as true. Otherwise the runtime creates transient `Accept` proposals for current accepted participants. Those proposals are deliberately not persisted, expire with the normal acceptance timeout, suppress duplicates, and revalidate table, requester, approver, and location when accepted. Before acceptance a requester cannot order, target a recipient, inspect the bill, pay it, or request a split.

For an NPC chef, a craft-required line is claimed and started through the ordinary `ICraft.BeginCraft` path, then resumed with `ICraft.ResumeCraft` if an interruptible craft pauses. The runtime only accepts the real configured craft output after it appears, so a missing tool, input, failed craft, or wrong output remains an auditable recoverable state rather than becoming simulated food. In a kitchen, workers draw reusable plates, inner containers and bags from their assigned stores when available, and return held craft tools and cleaned serviceware to their corresponding stores. A server retrieves the outermost prepared item using the same native inventory `GET`, `PUT`, and `DROP` pathways used by characters, walks directly from its current location to the designated table, and silently performs the native table placement before emitting the configured service emote. Prepared and cleared serviceware remains resolvable while it is carried by an on-duty restaurant worker, so the next AI tick and reboot recovery do not lose an in-progress handoff. This makes the plate a real visible table item rather than a hidden inventory grant. Empty served plates are checked on the restaurant's configurable, default two-minute cleanup cadence; an NPC server visibly retrieves all eligible empty serviceware, bundles compatible items for the trip, carries the bundle to the kitchen, and unbundles it into servingware storage. If no configured storage can accept an item, it is placed on the kitchen floor rather than retained by the worker. Restaurant-level templates cover chef start, opening, plating, ready, server serving, clearing, and return-to-kitchen moments; invalid persisted text falls back to a neutral visible service emote. Those templates are broadcast locally from the worker's actual cell even for an unpossessed NPC, so diners receive each narrated service step.

Orders progress through durable queued, preparing, ready, served, failed, cancelled, and refunded states. Dine-in orders record an unpaid liability against the orderer; takeaway takes a normal shop payment before entering the queue. Service recognition creates the existing sale and tax ledger entries when goods are delivered, while refunds use an auditable refund transaction. A refund record never silently transfers a bill or makes an already-settled line appear newly unpaid; cancellation and failure clear the customer liability while retaining payment/refund evidence. Chef and server work uses the same queue transitions for PC duties and the optional automated fallback. Real crafting is the default: a chef must provide the configured craft output. Simulated crafting requires both automated service and an explicit simulation configuration option.

Menu fulfilment supports unaltered stock, open-and-bring, craft-and-bring, craft-and-plate, and takeaway packaging. A plate and per-menu inner package are ordinary real container items. The outer bag is configured once for the restaurant, and all compatible ready takeaway roots for a recipient are packed together. Up to 24 roots use an exact packing search with a shared budget of 10,000 candidate steps; exhausted searches retain the complete first-fit plan. Larger collections use next-fit decreasing after sorting, with one placement pass and no recursive search. Small ordinary orders retain optimal packing when found within the budget; difficult or large orders may use extra bags to keep service responsive. Every produced root and packaging layer is persisted against the order so failures, cleanup, and recovery have an auditable trail. Queue estimates combine configured menu preparation, the configured craft's real phase duration, handling time, queued work, quantity, and the batching window. Ready lines are held for related table lines where practical and released when every related line is ready or the configured maximum grouping wait expires.

Restaurant employment hosts can use the native `restaurantingredients` manager goal. Its `restaurantstock` condition derives the inputs for every active craft-backed menu item, checks all configured ingredient stores, and creates ordinary purchase-and-delivery work for enough ingredients to make the configured number of meals. The native planner deliberately blocks and reports unsupported craft-input forms rather than guessing an unsafe stock requirement.

## Prepared currency purchase participants

The additive `IBody.TryGiveCurrency` overload accepts an `ICurrencyTransferParticipant` for a native purchase. `Prepare` performs fallible work before the final cash/custody revalidation; `IsCurrent` checks the prepared goods state. `Commit` publishes goods through callback-free writes after the prepared cash maps and destination membership have been applied. `Notify` runs after both sides commit. The transfer owns disposal on all return paths; participants must make disposal idempotent and release only uncommitted candidates. A postcommit notification exception is retained while ordinary cash finalization completes, then reported without pretending that settlement was reversed. Existing currency calls use the original overload.

Liquid refills and NPC delivery use this contract. It provides in-process ordering with the existing save queues, rather than a new durable cross-entity transaction or shop subsystem.

Prepared purchase participants also support empty-vehicle relocation. Native canonical vehicle location and exterior room membership commit together with payment, followed by docking, spatial, connection and saving notifications. Depot and bearer-ticket validation remain content progs rather than new economy storage entities.


## Merchandise load arguments

`Merchandise.LoadArguments` is persisted text, default empty for existing merchandise. Builders configure it with `shop merch set loadargs <arguments|clear>`. Reloading a profile restores its saved skin. Cloning it copies the skin and both reorder targets. Both permanent and transient shop auto-restocking create replacement items through the shared string-based item factory with this payload and skin. Preserve-variable reordering continues to copy surviving variables/fitting, applying an explicit configured `wearsize` override when present. Target fitting arguments are converted to an invariant fit snapshot at configuration time, so automatic restocking needs no character target context. Listings report actual stocked fit variants, while preview continues to inspect an actual item.


### Paid parcel custody and generic stored-item delivery

`purchasehelditemcustody(buyer, seller, parcel, storage, currency, price)` joins a directly held portable parcel to the existing prepared cash transfer. It preserves the actual item and its contained objects. Loose currency must be enclosed, so the parcel itself cannot also be selected as postage. Worn, wielded, attached and vehicle/dwelling items are refused. Preflight checks physical custody and ordinary rooms; payment and storage membership publish before inventory callbacks. Failure before commit retains both cash and parcel.

The six-argument `purchaseitemdelivery(buyer, seller, item, storage, currency, price)` delivers ordinary stored items without modifying fit; its seven-argument text form additionally applies a concrete wearable fit. Both deliver at the buyer's current room layer, and zero-price delivery retains the same custody checks. The seven-argument boolean overload accepts `requireInventory`: when true, native hand and carrying eligibility must permit direct receipt, otherwise the item remains in storage. This lets postal couriers decline parcels they cannot carry without exposing them on the floor. Caller progs own service authorization and receipts.

### Automatic loan payments

Players enable automatic repayment with `loan autopay <loan id> from <account>`, inspect it with `loan autopay <loan id>`, stop it with `loan autopay <loan id> off`, and request an immediate attempt with `loan autopay <loan id> retry`. The account must be active, use the loan currency and permit the borrower to withdraw. Enabling the mandate authorises future amounts due and applicable bank withdrawal fees, including while the borrower is offline. Balloon loans pay automatically at maturity. Existing loans have autopay off until the borrower enables it.

The game checks enabled mandates approximately once per real minute against the zone calendar. It attempts the full amount currently due, including arrears, through the same guarded settlement as a manual repayment. Failed attempts make no withdrawal and leave the loan due. Automatic retries occur on the next game day or when a new instalment becomes due. A borrower can pay manually, refill or replace the account, or use RETRY sooner. Account authority, currency, fees, balance and bank reserves are checked again on every attempt.

An unresolved failure appears on the statement, when the failure reason changes for an online borrower, and on login while a payment remains due. Paying all arrears clears the failure. Death, probate and collateral recovery stop automatic withdrawals. An accepted refinance carries the mandate onto the replacement loan. Mandates, retry dates and failure reasons are stored with the loan's signed terms and survive restart.

In-game and Discord administrators share two background search slots per game world and one slot per account. The game thread polls for completed work on its second heartbeat and checks the recipient before delivery. Name resolution, receipt queries and aggregation run on the worker's private database connection. Administrative cross-book transaction search uses dated journal, bank, shop and virtual cash receipts. New bank postings capture the owner ID and framework type alongside booking currency and UTC before deferred persistence. The lookup and aggregation contract is documented in [Administrator transaction investigations](Economy_System_Workflows_and_Integration.md#administrator-transaction-investigations).

## Municipal accounts and payroll

A configured [municipal charter](Municipal_Finance_Runtime.md) keeps three institutional accounts and separate court deposits. The payroll service reserves accepted terms and outstanding claims. It transfers collected taxes before assessing any configured background activity. A council appropriation changes the available budget for purchases. A reserve release or levy requires its own recorded approval. The appointed NPC custodian may settle current approvals at the treasury station. The monthly boundary uses the configured day and hour on the economic zone calendar.

Municipal duty directions render the clerk's room or the receiving station for the person handling the paper. A missing or blank title falls back to “the staffed counter” or “the receiving counter”, respectively.

## Independent supply settlement

An approved manager purchase can carry one `PublicSupplyOffer` in the task provenance. Its signed calendar seconds, source clock and calendar, specification, claimant, release and item receipt round-trip with the task. Only pending live options reserve cash and exclude staff dispatch. No separate expiry scheduler is required. Scope is permanent shop purchases with a configured margin. Approved worker plans remain the fallback.

The public payment uses uncommitted working cash. Checkout validates current authority, need, seller, item custody, exact weight or count and condition. A guarded transaction debits the ledger, records a shop purchase, moves the actual item and prepares cash for the seller. Completion stores the accepted item ID. A lost commit response is checked against the locked terminal task before undo. The completed plan represents fulfilled procurement. It has no second employee checkout.

## Commercial accounts

The separate advances ledger stores shop policies, individual advances and supplier counterfoils. A buyer can inspect purchase slips, return surplus coins and submit a statement. Issuing a policy does not grant shop membership. The shop may require a manager's offer for each advance. An employee cannot treat supplier payment as proof of delivery.

A purchase on commission checks the lot before spending. The delivery check applies the same condition and damage standards, including the full number of portions for edible items. A change of stockroom, workshop, counter or merchandise profile can prevent handover after the supplier has been paid. The commission retains the goods and spending record for reconciliation. Virtual and physical purchases both exclude sealed goods and entrusted stock.

When `CommercialContractsEnabled` is true, eligible public purchase tasks can take an account-backed agent or an independent supplier. Both paths use one task and one commission ID. A pending commission excludes worker dispatch even if its calendar is temporarily unavailable. A funded claim replaces the provisional task reservation. The original scheduler may resume unspent work only after the commercial account releases the task. Purchased or disputed goods remain in recovery. Standalone private and institutional calls do not need an employment task.

`CommercialContracts` stores a versioned definition, immutable accepted terms and indexed routing fields with an optimistic revision. `CommercialJournal` records every revision and a commit key. `CommercialCargo` indexes current item claims, `CommercialReceipts` consumes a unique sale, and `CommercialRelationships` keeps one record per principal type, principal ID, character and currency. Receipt validation also checks the existing advances counterfoils. The only simultaneous use is reconciliation of that exact linked advance. After full court restitution, the principal can reconcile a delivered purchase against the original supplier record and permitted expenditure. A disputed loss that fails those checks can be closed with recorded reasons and no purchase fee. Open accounts reload on startup. Closed journals remain queryable.

The game thread publishes account changes after a guarded transaction. A locked journal lookup resolves uncertain commit responses. Supplier payment commits before stock handover. A paid checkout interrupted before custody confirmation enters recovery. Direct purchases preserve item identity. Guarded delivery checks actual title, condition, quantity, original specification and destination, then transfers goods and settles or records the need for review. Sink items remain detached and encumbered until deletion is verified. Removal is retryable without issuing another payment.

The employment minute tick evaluates commercial deadlines first. Offers use the financial calendar and clock IDs, including negative instants. The scheduler skips missed intervals without a catch-up burst. Each call consumes a lot and its maximum authority from the rolling period, including expired or returned calls. A later renewal retains current commitments. A published, renewable automatic schedule can sign one supplier, then reopen on the original terms without creating a second budget. A signed scheduled call is an obligation even offline. A demand-based agreement can instead require an online supplier before giving first refusal.

An optional `recordcommercialdiscovery` FutureProg function acknowledges the same completed shop sale once. Only confirmed, undisclosed overstatement belongs here. A knowing incident holds new work pending a separate manager's recorded resolution. Unwitting incidents influence negotiations. Neither changes the history of any other buyer. See the [commercial contracts guide](../Builder%20Guides/Commercial_Contracts_Builder_Guide.md#review-and-recover) for the handoff and command contract.
