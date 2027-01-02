# FutureMUD Economy System: Seeder State and Gaps

## Documentary justice

The Economy package adds **Financial Complaints** only when the topic is missing. The [Law package](../Seeding/Seeders/LawSeeder.md) creates manual embezzlement and tax evasion offences. Existing courts and shops keep their configuration. There are no new installer questions or default enrolments. Builders [select the authority, businesses, laws and deadlines](../Builder%20Guides/Justice_System_Builder_Guide.md#enable-financial-complaints). The register uses the existing civil records and structured commercial journals.

## Sales tax declarations

The `SalesTaxDeclarations` migration adds optional checkout evidence and zone settings plus the `SalesTaxReturns` table. The refreshed installer snapshot includes the migration. Existing shops retain immediate accrual until enrolled. No offices, appointments, tax rates or exemptions are assumed by the engine.

Both skill packages seed improving variable-trait Commercial Examination and Commercial Falsification checks. The Economy package adds missing checks when the standard skill template is present and adds the Sales Tax Returns help topic without replacing builder edits. Select the local skill at the [revenue office](Economy_System_Workflows_and_Integration.md#filing-and-reviewing-sales-tax-returns). The same checks support commercial advances. An upgraded world without the checks keeps a skill-based fallback until configured. No new installer questions or replay selections are required.

## Commercial advances

The Economy package adds the **Commercial Advances** player help topic if absent and preserves edited topics on rerun. The blank snapshot includes the commercial advance migration. No shop is enrolled or funded by default. Choose an existing skill, a funded permanent shop and an appropriate limit using the [employee purchase workflow](Economy_System_Workflows_and_Integration.md#employee-purchase-advances). Existing worlds can apply the migration and configure shops independently of package installation.

## Existing-world accounting coverage

Sales tax limits live in the existing tax definition XML. Older VAT and flat rules load with all three limits off. New shop sales use the currency's change coins without a migration or seeder rerun. Existing transactions, unpaid balances and past remittances retain their original precision. Reconcile them against the original payments before making any historical adjustment.

Starting role allowances use existing role currency definitions and saved character effects. They apply to new approvals. Existing characters receive no inferred balance. Worlds that used an outfitting prog for the same allowance should remove the duplicate payment for future entrants.

The EconomicSettlementRecords migration adds the settlement index and the payroll and hotel accounting fields. Existing worlds can enable either tax policy after upgrade without replaying a seeder. New snapshots distinguish native-currency trends from legacy all-currency totals. Historical captures, bank fees and shop receipts retain their recorded values. An old aggregate gives no reliable split by currency, and gaps in past movement events cannot be filled from a current balance. Operators can take a new baseline after upgrade. [Money flows and settlement records](Economy_System_Workflows_and_Integration.md#money-flows-and-settlement-records)

The retention migration creates empty summary tables and five maintenance queue records. A world uses the default horizons on its first run. Existing journal history is compacted incrementally, with the same rules as later activity. Builders may change the horizons through `economy config retention`. [Automated retention](Economy_System_Workflows_and_Integration.md#automated-retention) The engine creates the default schedule on a writable startup. Founders manage it with [server maintenance](../Core/Server_Maintenance.md).

The one-off backlog and whole-second legacy bank summary key use existing storage. They need no new migration or seeder replay. Preserve the existing `EconomyRetentionBankLegacyAdoptionUtc` setting when resuming a partial bank compaction.

The `MaintenanceHistoryRetention` upgrade and blank snapshot add the policy, attribution, estate evidence and lookup columns and indexes. The engine supplies the disabled defaults without inserting active schedules. On the first writable upgraded load each existing auction house receives a UTC baseline for its legacy results. The first confirmed hospital history passes can index earlier action steps without expiring requests. No catalogue answers or world-specific seeder changes are required.

## Scope

Existing currencies, coins and fiscal periods keep their stored identities. The period-close correction applies to future assessments. A world operator reconciling older sales-tax balances should compare remittances with shop ledgers before making an adjustment. [Economic foundations builder guide](../Builder%20Guides/Economic_Foundations_Builder_Guide.md)

Atomic fiscal close uses the existing period, shop liability and reporting tables and their existing successor-period keys. A modern close records those rows and the active period together. This applies to subsequent closes of worlds installed or upgraded before the change.

Lending starts disabled. The `AddLendingContracts` migration and installer blank snapshot create empty product, contract and posting tables. Builders publish products at individual shops and banks. Fixed caps, collateral coverage and manual approval work in worlds with no lending FutureProgs.

The missing-reference diagnostics for existing loans require no migration or reseeding. Rerunning the installer does not recreate a missing lender, currency or economic zone for a contract.

System currency pile prototypes can optionally seed a fixed positive, exactly representable starting amount through paired `DefaultCurrency` and `DefaultAmount` definition attributes. This supports authored worldfile cash containers without changing generic pile creation or persisted item reloads; it is prototype configuration, not a builder editing surface.

Both skill installers supply the separate commercial appraisal check. The optional [Commercial Appraisal](../Builder%20Guides/Commercial_Appraisal_Builder_Guide.md) package enables it for players, reuses an existing skill or creates one, and adds a disabled paper example where stock materials are present. A world must supply its own commodity references, profession and tool associations, shop purchasing rules, discovery handler and character teaching or starting grants. Appraisal does not change a lender's collateral policy.

Haggle is generic runtime support with opt-in static defaults. SkillPackageSeeder creates the dedicated improving `HaggleCheck` using a variable trait; operators or later content seeders select `HaggleTraitId`. No setting-specific Haggle trait, shopkeeper, retail shop, merchandise exclusions or employee grants are installed automatically. Shop configuration is nullable XML in a dedicated column, preserving existing shop behaviour until whole-game enablement. The accompanying code-first migration and refreshed installer blank snapshot must ship together.

This document explains:

1. what economy content is currently seeded
2. what economy content could be added to the seeder relatively easily from the current implementation
3. what economy content exists in runtime but is a poor seeder candidate without more design work
4. the highest-priority current gaps in the economy subsystem

This document deliberately separates verified current state from recommended future direction.

Industrialised ItemSeeder content pricing is governed separately by the [historical pricing methodology](../Seeding/FutureMUD_Industrialised_Historical_Pricing_Methodology.md) and [clothing production specification](../Seeding/FutureMUD_Industrialised_Clothing_Footwear_Uniforms_Design_Reference.md). Those are approved authoring requirements, not new economy runtime behaviour or certification of existing draft prices. They require local-labour value evidence and independent production-route/period quality reasoning; skins do not introduce a separate inherent price or an automatic repricing system.

## Current Seeder Reality

### Table games

[Kickstart](../Seeding/Seeders/UsefulSeeder.md) offers practice rules, physical equipment components and three optional NPC policies. A fresh database has empty gaming licence and wager tables. A world builder supplies the NPCs and their purses, decides local access and [licenses specific games](../Items/Playing_Cards_Proposal.md#licensing-a-game) if money should change hands. The optional AI examples add one disabled [Example Games Room](../Items/Playing_Cards_Proposal.md#set-up-a-room). It has no furniture, keeper, calendar, employee, shop or fee. Enabling a venue and authorising stakes are separate builder decisions.

The same examples add one disabled [Example Private Game](../Items/Playing_Cards_Proposal.md#configuring-a-private-game) with no active rule, table, law or keeper. A builder can separately permit a player to keep an invitation-only unlicensed game. The seeder leaves all receipts and observations empty.

The optional AI examples also include a disabled `Example Gaming House` and a separate `Example Facility` with civil posts. No post grants power to use force. Employers, contracts, Jobs, property, opening hours, guest rules, surfaces, law and funds are world choices. Follow [facility security](Facility_Security.md) to bind them and test relief before enabling wagers.

### Employment task approval persistence

Automatic employment scheduling uses existing rule, task, approval, wage and register rows. The queue is transient and the contract-period uniqueness constraint already exists. The original queue change needed no migration. It does not backfill historical gaps. See [employment recovery](Employment_Restart_and_Recovery.md#scheduled-tasks-and-wage-accrual).

Migration `20261214041649_ManagerGoalEvaluationInstant` adds nullable `EmploymentManagerGoals.LastEvaluationMudInstant` to store the signed game time of the last manager check. The installer blank snapshot includes the same field. Existing goals keep their compatibility timestamps and approval documents. A goal that previously lost its pre-epoch date can check once on the next eligible pass. No seeder replay is needed.

Employment approval provenance is runtime persistence, not seeded world content. Migration `20261117030326_PersistEmploymentTaskApprovals` adds task provenance, scheduled-rule approver, and manager-goal approval-configuration columns; it does not add economy packages or require setting-specific seed data. The later explicit-retry requirement is an optional field in the existing provenance JSON document and needs no additional schema or seeder change. Existing task rows without provenance and pre-migration rule/goal issuer identities do not gain inferred approval. Re-author legacy automation under an authorised manager for future financial tasks, or explicitly approve an already spawned legacy task. Executed purchase/physical-float steps missing durable `SelectedResources`/`LoadedAssets` custody evidence remain held; native inventory/cash repair alone cannot clear this task-evidence guard. See [Employment task restart and recovery](Employment_Restart_and_Recovery.md) for dated scoped verification and remaining migration/provider limits.

### Verified current state
The economy analytics migration supplies three static configuration defaults, which are also included in the blank database snapshot. Core bootstrap preserves existing mandatory settings and adds missing defaults, so these migration-provided rows do not collide with Core installation.

The current repository has two dedicated economy seeders:

- `CurrencySeeder`
- `EconomySeeder`

`CurrencySeeder` currently provides:

- stock currency packages such as dollars, pounds, fantasy, roman, bits, and Gondor
- stock divisions, coins, description patterns, and parsing abbreviations
- historical compact `£sd` formatting for the stock Pounds package, including sub-shilling `d` notation, slash notation above one shilling, full `£/s/d` notation above one pound, quarter-penny glyph fractions, and `–` zero slots in slash forms
- supporting FutureProg content for some currency pattern applicability
- additive rerun behavior so multiple currencies can coexist

`EconomySeeder` currently provides one stock economy template package per selected era. Each run creates or repairs:

- a new stock `EconomicZone` shell tied to a chosen currency and physical zone
- a stock market attached to that zone
- market categories for every seeded tag beneath the `UsefulSeeder` `Market` tag root, including intermediate and leaf tags such as later-era communications (`Postal Services`, `Printed News`) and personal-service (`Barbering`, `Laundry Services`) needs
- stock combination-category examples for setting-agnostic family baskets such as `Medicine`, `Writing Materials`, `Clothing`, `Intoxicants`, `Household Goods`, `Hospitality`, `Entertainment`, `Personal Services`, `Communications`, `Military Goods`, and `Professional Tools`, each seeded as a deterministic non-equal roll-up of the current `UsefulSeeder` direct child categories with heavier emphasis on common or standard goods; the medicine basket includes herbal medicine, treatment supplies, surgical supplies, and prosthetics/mobility, and the Clothing basket includes work, ceremonial, religious, and maritime clothing as weighted direct components
- a reusable library of external market influence templates grouped by sector family, with substantially broader positive and negative scenario coverage than the first pass
- external market influence templates cover deeper standalone descendants under combination families directly, while the aggregate combination family handles pressure over its direct weighted components
- per-category tariff and subsidy templates for all seeded market categories, using flat percentage price pressure. A flat impact of `0.15` adds exactly `0.15` to the decimal price multiplier.
- dedicated income-focused influence templates for each seeded era, covering wage squeezes, hiring booms, credit crunches, patronage windfalls, and similar household-income shocks
- era-specific market populations, including priestly and monastic households, with later eras now drawing on hospitality, entertainment, communications, personal-service, and related market tags where appropriate
- explicit population income factors and non-zero savings caps so seeded households can accumulate reserves before becoming stressed
- population-stress influence templates and their helper FutureProgs, with stress now reducing lower-priority demand while also contracting supply in the sectors that stressed populations plausibly sustain
- one seeded `SimpleShopper` per seeded population, with user-selected budget scale and seeded expenditures scaled by both era assumptions and the chosen currency package. The seeded item callbacks already use Item, Merchandise and Number (price).

The current stock eras are:

- Classical Age
- Feudal Age
- Medieval Age
- Early Modern Age

Current prerequisites for `EconomySeeder` are:

- at least one account
- at least one currency
- at least one clock and calendar
- at least one physical zone
- the full `UsefulSeeder` stock market-tag vocabulary beneath the `Market` root, not just the root tag itself

The physical zone selects its shard’s lowest-ID calendar, falling back to the oldest calendar. Financial periods and shoppers use that calendar’s feed clock and its zone timezone, then its primary or first available timezone. Shopper hours scale to the clock’s day length. Installation requires a timezone on that clock.

Current rerun behavior for `EconomySeeder` is additive and repair-friendly:

- rerunning the same era refreshes stock-owned categories, templates, populations, shoppers, and helper progs without duplicating them
- reruns also refresh stock-owned XML references for combination-category components, population stress progs, population-income impacts, and shopper behavior progs, so databases seeded with earlier placeholder ID references can be repaired in place
- running a different era installs another stock package alongside the existing one
- deleting a stock-owned asset and rerunning restores it if the canonical seeded name still belongs to the package

### What is not currently seeded as a dedicated economy package
- taxes
- hotel tax presets
- banks
- bank account types
- shops
- stables
- auction houses
- property
- hotel-room rental setups
- employment data

### Practical implication
The runtime implementation is still broader than the seeder coverage. Much of the economy is therefore:

- runtime-ready
- builder-editable
- persistable
- only partially packaged into stock world-generation content

## Seeder Opportunity Matrix
The classifications below are conservative. "Easy" means the current implementation already provides enough structure that seeding the content would be mainly packaging and dependency work, not a new product design problem.

| Candidate | Classification | Why it is seed-friendly or not |
| --- | --- | --- |
| Additional currency packs and pattern packs | Easy | The runtime model is mature, persistence exists, `CurrencySeeder` already establishes the pattern, and currencies are mostly self-contained content |
| Economic-zone templates | Easy | Economic zones already have a stable constructor and persistence model, and their core fields are clear even if world-specific cells still need follow-up tuning |
| Stock tax presets | Easy | Tax creation is factory-driven, stock tax types already exist for shop and hotel rental taxes, and common presets can be seeded as content without changing runtime architecture |
| Bank templates | Easy | Banks already have stable persistence, builder support, and explicit child collections for branches, rates, reserves, and account types |
| Bank account type templates | Easy | Account types have a stable constructor, clear persistence model, and mature builder-facing configuration for fees, interest, and permission progs |
| Stock market categories | Easy | Categories are light-weight, persisted, and intended as reusable classification content |
| Stock market influence templates | Easy | Templates already exist as a separate persisted concept and are a natural seed-data candidate |
| Stock market populations | Easy | The runtime model is already data-driven, with persisted need and stress definitions plus optional progs |
| Stock shopper templates, especially `SimpleShopper` | Easy | Shopper loaders are registered by type, shopper definitions are persisted, and `SimpleShopper` already externalizes its behavior into configured progs |
| Markets tied to seeded economic zones | Easy | A stock baseline now exists through `EconomySeeder`, although builders still need to decide how many zones and markets their live world should ultimately keep |
| Jobs tied to seeded employers or clans | Possible | Runtime support exists, but good stock jobs require seeded institutions, currencies, and reusable eligibility progs |
| Auction houses | Possible | The runtime is ready and can operate bankless with a virtual reserve, but auction houses still depend on chosen cells and commercial geography |
| Stables | Possible | The runtime is ready and can operate bankless with a virtual reserve, but useful stable examples depend on chosen cells, mounted-travel assumptions, local fee/access policy and a manager who can resolve lost tickets |
| Hospitals | Possible | The runtime is ready and can operate bankless or with a settlement account, but useful examples depend on chosen cells, local medical policy, stocked treatment items, procedure catalogues, and debt assumptions |
| Shops | Poor candidate without more design work | The runtime exists, but meaningful shop content depends on cells, stockrooms, tills, merchandise selection, item prototypes, payment items, and world-specific retail design. The RPI Engine Worldfile Converter can now import archived, world-specific permanent shops because those legacy files supply shopfront, stockroom, and delivery data; that side-channel import does not make generic stock shop seeding materially easier. |
| Properties | Poor candidate without more design work | Property is location-specific, owner-specific, and strongly coupled to the world's map and institutions |
| Hotel-room rental setups | Poor candidate without more design work | Runtime support exists and bank accounts are optional, but useful hotel content depends on mapped property cells, keys, furnishings, auction houses, and local licensing policy |
| Estates and morgues | Poor candidate without more design work | The runtime now exists, but setup still depends on world-specific cells, clans, legal authorities, auction houses, and ownership expectations |

## Easy Seeder Candidates in More Detail
### Additional currency packs and pattern packs
This is the clearest economy seeding win because:

- a dedicated seeder already exists
- the data model is explicit and content-heavy rather than behavior-heavy
- currencies are useful in almost every world
- additive install behavior is already normal here

### Economic-zone templates
This is a good candidate for stock presets rather than one canonical answer.

Examples of feasible seed content from the current implementation:

- a no-tax frontier zone
- a simple retail-tax zone
- a zone with short financial periods for fast-moving economies
- a clan-controlled zone template with sane defaults

Why it is seed-friendly now:

- the core state is persisted already
- the constructor already establishes a financial period
- the zone's policy role is clear
- estates can now be explicitly enabled or disabled per zone as part of that policy shell
- builders can reassign the financial-period calendar through the economic-zone builder; the command warns that existing financial periods will be destroyed, waits for explicit acceptance, then rebuilds a new current period on the selected calendar
- cells can be left for builder customization even if the zone shell is seeded

### Stock tax presets
Current runtime support already distinguishes tax family from tax content.

That makes it straightforward to seed examples such as:

- flat retail tax
- VAT-style tax
- gross-profit tax
- net-profit tax
- flat hotel stay tax
- percentage hotel rental tax

Why it is seed-friendly now:

- tax types are factory-registered
- applicability is already prog-gated where needed
- taxes are naturally attached to economic zones as content
- hotel rental tax policies use the same economic-zone tax authoring pattern as shop taxes

### Bank templates and account-type templates
These are practical seeding candidates because the runtime model is already explicit about what a bank needs and what an account type controls.

The one-shot Armageddon Worldfile package now configures fixed branches, zero-balance clan accounts, unfilled Banker management appointments and deposit-only rank permissions, plus native stables with configured lodging fees. Historical mount receipts with valid animal and stable data become native animals, stays and bearer tickets once their source containers load; invalid claims are omitted, and saved per-source-slot guards prevent reissue. These stays have unknown depositors and opening debt, using migration `20261105032015_OptionalStableStayDepositor` and the aligned blank snapshot. It does not import historical bank-account/member balances. See the [worldfile behaviour dispositions](../Seeding/Armageddon_Worldfile_Behaviour_Dispositions.md) for the fidelity boundary and service mappings.

Feasible stock examples:

- high-street bank
- clan treasury bank
- merchant credit bank
- basic checking account
- savings account
- high-fee mercantile account

Why they are seed-friendly now:

- stable constructors exist
- builder-facing abstractions already exist
- persistence is complete
- account-type policy is already data-driven

### Player market knowledge

The `MarketScoutingTicks` migration gives existing and new markets a default `MarketScoutingTicksPerProgress` of 1. Clones copy the requirement. Existing markets acquire no automatic publication permissions. The game-wide decay setting defaults to one stage per market day.

Both skill installers supply the Standard `MarketAppraisalCheck` (248) and `MarketOutlookCheck` (249). The optional [Market Knowledge package](../Seeding/Seeders/MarketKnowledgeSeeder.md) can supply missing definitions on upgrades. It reuses the configured Appraisal trait, binds the personal project, seeds the report craft when its material dependencies are available and enables the game feature on first installation. Builders retain control over publication and can supply local materials or recipes. See [first market setup](../Builder%20Guides/Market_Knowledge_Builder_Guide.md#set-up-a-first-market).

### Stock market categories, influence templates, populations, and shoppers
The market and shopper subsystems are also good seeder targets because they are already designed as configurable data plus progs.

Feasible seed content:

- broad food, seasonings, medicine, writing-material, luxury, industrial, military, logistics, and raw-material categories
- seeded combination categories for the more setting-agnostic family groups, using stock weights that bias toward practical or common current `UsefulSeeder` child categories, plus standalone parent categories where the stock seeder deliberately avoids imposing a world-specific basket definition
- event-style influence templates such as harvest failure, bumper harvest, embargo, caravan surplus, piracy, mining trouble, and war mobilisation
- price-only adjustment templates such as tariffs, duties, and subsidies that should act as flat percentage pressure on final price
- income-focused templates that target specific household archetypes without changing supply or demand
- sample populations representing commoners, merchants, martial households, priestly households, monastic households, literate middling households in later eras, and elites across multiple historical eras
- reusable `SimpleShopper` templates seeded as live stock shoppers with scale-adjusted budgets
- `WageShopper` uses local named salaries and shop lines. It is disabled by default. Configure opted-in monthly rolls, floors, optional income ceilings and shop schedules through [the wage group workflow](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#fund-purchases-from-npc-wages). No new schema, starting cash, default roster or implicit wage schedule is required
- Existing single-line wage shoppers keep their original payment and purchase rules. [Choice lists](../Builder%20Guides/Markets_and_Shoppers_Builder_Guide.md#give-a-wage-visit-alternatives), spending limits, stock reserves and repeat intervals are local settings. They use the existing shopper and civil records and need no seeder rerun.
- the optional `PopulationShopper` is configured after installation against actual local shops and merchandise. Seeding populations does not enable these buyers or change existing simple shoppers into population shoppers. Adding a commodity line captures its pricing weight. Shops also opt into spoilage retries separately on each suitable production goal. Existing goals default to zero retries.

Why they are seed-friendly now:

- categories and templates are reusable content by design
- market category composition is serialized data, so aggregate baskets can be shipped without special code
- a world can combine timed supply reserves with independently removable shortages and stock shops against the resulting prices. Each world's starting deadlines, household budgets, merchant inventories and production losses belong in its local setup. Installing the template does not start a shortage or grant a shop inventory
- market population needs, stress thresholds, and flicker thresholds are already serialized data
- simple shoppers support selection progs. Population and wage shoppers use configured lines, budgets and stock protections

Current stock package limits:

- the seeder creates a template market, not a complete retail economy
- the seeded shopper progs are intentionally broad and tag-driven rather than world-specific retail logic
- the seeded populations are builder-friendly archetypes, not a claim of historical simulation completeness
- seeded money values are intended as builder-facing baselines, not audited historical wage tables; the seeder now normalizes them against era and currency assumptions so stock packages start closer to plausible local price scales
- the new income, savings, and stress-hysteresis fields give builders a better baseline for resilience, but they are still broad tuning defaults rather than researched historical household balance sheets
- some broad parent tags such as `Nourishment` remain standalone on purpose because the right weighted basket is highly setting-dependent; builders are expected to tune or replace those with their own combination categories if the stock example set is not enough

## Possible but World-Dependent Seeder Candidates
### Markets tied to seeded economic zones
The stock template now proves this path is technically straightforward, but live-world adoption still needs a world-level decision about:

- how many economic zones exist
- what categories matter
- what price multipliers feel appropriate

### Jobs tied to seeded employers
Jobs could be seeded effectively if they are bundled with:

- seeded clans or employers
- stock eligibility progs
- default pay currencies

Without that surrounding content, seeded jobs risk becoming disconnected examples rather than useful stock data.

### Auction houses
Auction houses need:

- a real cell
- a decision about whether to seed an opening virtual reserve or attach a real settlement account later
- a clear place in the world's commercial geography

So they are practical only once the seeding workflow can reference world-specific cells safely. A bank account is no longer mandatory, but stock content still should not guess where an auction house physically belongs.

### Hospitals

Existing treatment components remain unmedicated on upgrade. Stock automated services with plain supplies that have one treatment pool. The [bedside supply guide](../Health/Medical_Supplies_and_Medicated_Treatments.md) lists seeded stage values and explains the compatibility setting.

Hospitals need:

- real waiting-room cells, and optionally operating-theatre, recovery-room, and supply-area cells
- a decision about whether income goes to a linked bank account or the hospital virtual reserve, plus starting reserve/debt policy if managers should use `hospital deposit`, `hospital withdraw`, or `hospital ledger`
- service definitions that match the world's medical tech level and available treatment, IV anesthesia, surgical, combined-treatment, and implant content
- equipment requirements that point at stocked treatment items, surgical tools, IV bags, or compatible liquid containers where the service needs them
- [blood donation and transfusion](../Builder%20Guides/Hospital_Builder_Guide.md#add-blood-collection-and-transfusion), including a doctor with matching insertion and removal procedures, a suitable cannula, a drip, empty collection bags, compatible filled IV bags and funds for exact donor payouts. Configure a maximum volume in litres and a default flat donation rate. Optional per-type stock targets and per-litre prices override that rate. The target supplies no liquid. The Harbour General rehearsal used locally configured procedures and equipment.
- medical-debt policy, including whether stock services allow debt and what default account ceiling should apply
- Individual builder-placed staff can receive a permanent role through the admin employment command. The unemployed-stasis toggle belongs to the shared EmploymentWorker AI definition and defaults to off for existing definitions.
- employment openings or seeded NPC workers with `CanPerformMedicalServices` for doctors and `CanPrepareHospitalSupplies` for nurses or orderlies if automated treatment is expected; the existing `EmploymentWorkerAI` can be configured with `host hospital`, `capability doctor`, and `capability orderly|nurse|supplies` aliases. Seeded autonomous manager workers additionally need a `Manager` contract/opening and `CanManageEmploymentHost`, available through `capability manager`, before they can take the opening and perform worker-driven manager-goal evaluation

[Harbour General](../Builder%20Guides/Hospital_Builder_Guide.md#harbour-general-a-modern-hospital) is a builder walkthrough. The Wayfarer example used the world's existing `Crude Physical` procedure and a 12d fee. The [surgical follow-up](../Builder%20Guides/Hospital_Builder_Guide.md#follow-an-exploration-through-closure) used two builder-authored procedures, matching instrument and pack tags, an injectable game anaesthetic and a recovery bed. The [combined care rehearsal](../Builder%20Guides/Hospital_Builder_Guide.md#compare-stabilisation-and-full-treatment) used builder-priced components and stocked treatment items with finite uses. Other worlds need their own procedure, staff knowledge, accessible rooms and currency. No hospital, price or procedure is installed by this walkthrough.

The [IV closure example](../Builder%20Guides/Hospital_Builder_Guide.md#prepare-iv-anaesthesia-for-closure) also needs a normal injectable anaesthetic, a dedicated benign solution, a filled native IV bag, a compatible drip and cannula, and insertion and removal procedures the same doctor can perform. Configure the liquid's injection consequence explicitly. New liquids default to `Harmful`. The builder controls whether removal consumes the cannula.

The [implant visit](../Builder%20Guides/Hospital_Builder_Guide.md#plan-several-implant-procedures-in-one-visit) needs local implant prototypes, a body with suitable space, matched installation, power, neural interface and removal procedures, and standalone service offers. The planner reads those offers at runtime. It adds no stock hospital, device or price. Configure the orderlies' delivery requirements separately from the phase actions that use surgical supplies.

The [cottage hand fitting](../Builder%20Guides/Hospital_Builder_Guide.md#fit-a-carved-hand) needs a locally stocked, holdable prosthesis for a particular sever and an employee who can perform `InstallProsthetic`. Give that employee the actual item. Put the separate tagged fitting tool in the treatment room, in the fitter's spare hand, or in configured supply stock. A new service does not create a prosthesis or a patient with a matching sever.

So hospitals are seedable only once the seeding workflow can safely reference local medical facilities, stocked supplies, blood-product assumptions, anesthetic drug and cannulation choices, implant follow-up procedures, combined-service defaults, and procedure catalogues. Generic service templates may be useful later, but stock content should not guess which cells are public wards, theatres, recovery rooms, or supply areas.

## Poor Candidates Without More Design Work
### Arena timetables and betting desks

Builders choose Betting rooms and recurring registration times for each venue. Existing arenas retain remote betting until a Betting room is configured. The optional `ArenaRefundUnbackedPools` setting defaults to false. These options reuse arena room roles and static configuration without a new database migration.

### Shops
Shops are feature-rich, but good stock shops are not just a matter of creating records.

A useful shop needs:

- a location strategy
- stockrooms and tills
- a supply policy for each merchandise profile. Automatic refills use the existing reorder settings. A positive weight target on commodity merchandise takes precedence over the count. Enabling this remains a world or builder choice and requires no schema or seed data change.
- explicit display fixtures for permanent shops. The `PersistShopDisplayContainers` migration adds an empty link table to existing worlds and the blank snapshot. A merchandise preference alone does not establish that a container is a general display. Recover earlier designations from known builder choices or use `shop display` after inspecting the shop.
- for a transient shop, a linked stall with the opening stock inside it. The engine rebuilds the count from the saved goods on startup, so a seeded delivery belongs in the opening ledger only once
- chosen item prototypes
- merchandise setup
- a player-facing list description for each variable stock line. Purchase messages reuse the supplied label. An unset label still falls back to the skin or prototype
- payment-item policy
- staffing expectations
- optional market linkage

This is all possible, but it stops being "easy seeding" and starts becoming opinionated world construction.

The [cottage apothecary](../Builder%20Guides/Hospital_Builder_Guide.md#open-the-apothecary-counter) is a builder walkthrough. The drugs, item prototypes, recipe, supplier, employee contract and two goals are local world choices. The station reservation setting defaults to one. Existing condition and step data hold the purchasing policy and craft receipts. Apply the manager timing migration above when upgrading an existing game. No new seeder package installs the shop.

### Properties
World builders can establish civic holdings, rent and bonds in game using the [property and conveyancing guide](../Builder%20Guides/Property_and_Conveyancing_Builder_Guide.md). Administrators can assign a new title to an existing clan before setting up banks. This uses the existing nullable revenue account and requires no seed or schema update.

**Sale safety boundary.** Ordinary character and clan purchases reject unsafe revenue destinations and outstanding virtual property revenue before payment, because title transfer retires the outgoing `PropertyOwner` records. Bankless ordinary sale proceeds conservation is an outstanding feature, not implemented by title creation. Mortgage and auction settlement routes already have separate payout mechanisms; existing per-owner virtual revenue must still be collected before other title-retiring transitions until preservation is established for those paths.

Seeded property content would need to answer:

- which cells belong to which property
- who owns them at install time
- what is for sale
- what is for lease
- how keys and access are distributed
- which properties are approved hotels
- which property cells are rentable rooms
- which items count as furnishings for deposit claims
- whether a bank account or opening virtual reserve receives room rent, deposits, and tax remittance
- which auction house should receive abandoned lost-property bundles

For an opening lease, set the property's active lease reference and preserve the payment date, interval and prepaid balance together. Historical leases have no running timers. The engine schedules future rent when it loads the property. It leaves any earlier balance errors for the operator to reconcile against the rent journal.

### Estates and Morgues
Estates and morgues remain a poor seeder candidate, but for a different reason than before: the runtime exists and is operational, yet the configuration is highly institutional and map-specific.

Seed content cannot safely guess:

- which economic zones should expose probate offices
- where morgue offices and storage rooms belong on the map
- which legal authorities should answer corpse-recovery reports
- what clans, auction houses, heirs, and NPC-estate FutureProg rules should sit behind local probate practice

## Major Gaps and Priorities
### Estates are no longer blocked, but still not stock-seed friendly
The current gap is builder packaging, not subsystem existence.

The key blocker is not claim timing or payout mechanics. It is deciding what counts as a deceased character's property with enough fidelity that the game does not produce bad outcomes in ordinary MUD play.

Important adjacent implications:

- clan or organisational ownership of issued items
- crime-system theft detection and property assumptions
- minimizing false positives when players move, borrow, stash, share, or handle items in expected ways

The subsystem is now live enough for ordinary runtime use:

- estate creation can be disabled per economic zone when a world does not want probate at all
- the stock workflow skips empty estates. An enabled [civil probate policy](Estate_Probate_and_Item_Ownership.md#optional-human-probate-policy) records eligible deaths even without assets
- guests are always excluded from estate creation, and NPC estate creation is now controlled by a game-wide static prog setting
- asset valuation now follows current sale state, bank balance, and local market price inference
- claims can target individual estate assets and can sometimes be resolved by in-kind transfer instead of liquidation
- living characters can create wills in advance, pre-approve bequests, and later collect deferred estate cash payouts from a probate office
- corpse recovery can still store bodies in a morgue even when no estate is created

The remaining seeder problem is not runtime viability. It is that probate and morgue setup still depend on world-specific cells, institutions, legal authorities, and auction-house choices.

### Shop prices and transfers need local decisions

The runtime supports volume deals and optional replacement-cost floors. A shop manager chooses the goods, supplier profiles, quantities, batch costs, yields and markup targets. A permanent shop can also set a standing transfer from its tills to working funds or its linked bank account. Neither option is enabled by the economy seeder. Setting a transfer requires a local change reserve and a destination. The seeder makes no assumptions about the shop’s bank arrangements or who can handle cash.

### Seeder coverage is much narrower than runtime coverage
The codebase still contains more economy runtime than stock seeding. That gap matters because:

- builders must hand-author much of the economy even in otherwise seeded worlds
- new economy-dependent features cannot assume stock world support
- documentation and seeding strategy need to stay aligned so this does not look more complete than it is

### Automated test coverage is extremely thin
The current economy test coverage is still light outside shops, but it now also includes targeted coverage for market price pressure, combination-category weighted pricing, influence redistribution through aggregate categories, population income-factor stacking, savings accumulation/depletion, stress hysteresis, and seeded economy package invariants.

There is little or no automated coverage for:

- currency parsing and description behavior
- bank fees, account permissions, and transfers
- tax calculation and financial-period rollover
- broader market, shopper, and influence behavior beyond the new targeted income / savings / flat-price / combination-category tests
- property workflows
- auctions
- job lifecycle behavior

This is a high-priority quality gap because the economy subsystem is heavily stateful and cross-cutting.

### Currency description-pattern persistence needs review
`CurrencyDescriptionPattern.Save()` currently leaves a `TODO` marker after saving the parent record fields.

That does not by itself prove data loss, but it does mark a persistence path that should be reviewed before treating the currency pattern editing surface as fully mature.

## Recommended Documentation Posture
This is inferred guidance for future maintainers.

When extending the seeder side of the economy:

- prefer packaging mature, data-driven economy objects first
- keep additive and repairable behavior for stock-owned economy packages whenever stable names make that safe
- avoid seeding world-specific retail or property content until the seeder has a clean story for cells, items, and institutions
- treat probate and morgue seeding as a world-integration problem rather than a missing runtime feature
- keep the economy design docs updated whenever new seeder support changes the practical setup path

### Shop ingredients

[Buying workshop supplies](../Builder%20Guides/Shop_and_Banking_Builder_Guide.md#buy-workshop-supplies-from-players) uses existing merchandise settings, stock records and employment condition fields. There is no additional migration or automatic seed data. Builders choose the stockroom, profiles, recipe, workers, prices and optional supplier in each world. Weighed orders save material, tag and mass limits in the versioned condition. A stock transfer can save the approved stall item ID alongside its destination room. Existing goals retain their terms. Neither new order type enables a worker or changes automatic merchandise reordering.

### Hospital persistence note

Combined-service usage reservations use the existing task operational payload and request/debt fields; no schema or seeder changes are required. Legacy usage counts are reconciled before further treatment. The phase debit and task checkpoint are saved together before clinical startup rather than relying on the later save queue.

The blank-database snapshot and manifest include migration `20260816012516_HospitalServiceConsentPolicy`. It adds the non-null `HospitalServices.ConsentPolicy` column, defaults services to informed consent, and backfills existing Stabilisation rows to emergency presumed consent. Hospital stock content remains world-specific. Delegate the necessary manager-goal authority alongside service-equipment editing rights when adding stock. The two-minute treatment offer lives only in memory. Booking verification uses the existing `HospitalServiceRequests.Id` and `EmploymentTaskId` fields. It needs no new migration or seed data.

### Restaurant seeding posture

Restaurant room, table and storage edits use the existing composite keys. No migration or reseeding is required for the save fix. Check any setup that was interrupted before a save completed and reapply missing assignments only.

The runtime default registry supplies `RestaurantMaximumOrderQuantity = 100` for fresh and existing worlds without a migration or manual setup. Operators may change it through static configuration; runtime enforcement clamps it to 1–1,000 and separately limits each orderer's unserved quantity at a restaurant to 1,000.

Restaurants are runtime-ready but deliberately have no stock cafe or restaurant package. A useful restaurant needs world-specific cells, physical table furniture, shop merchandise and stock sources, optionally world-specific crafts, plates, containers, bags, staff, payment instruments, service presentation, and legal policy. It should also configure real kitchen containers for ingredients, reusable tools, servingware, inner takeaway containers, and outer takeaway bags as appropriate. Seeding a generic venue would therefore create more misleading content than useful content. The current restaurant workflow migration adds restaurant-wide takeaway-bag configuration and persisted kitchen-storage roles while removing the superseded per-menu bag configuration; a fresh blank snapshot must be refreshed through the standard snapshot workflow after that migration is applied.

### Economy analytics fresh-install state

The [synchronous persistence timings](../Core/World_Callback_Execution.md#synchronous-persistence-profile) start disabled. Operators can collect them on an existing world without seeding data or changing the snapshot interval. The profiling change adds no migration, settings or history rows.

Migration `20261125040236_AddDiscordEconomyRiskDigest` adds a nullable incident record to each Discord account link. New and existing links start opted out.

The Armageddon worldfile package additionally authors command progs for three source gambling games and two carried-item barter traders. These use native cash transfer and whole-item exchange actions, rather than NPC-owned shops. Dice/pebble wagers require a one-stake NPC bankroll; the wheel retains the source five-stake admission requirement and net +3/+2/0/-1 payouts. Initial money comes from the imported NPC cash definition; successful wagers move that actual cash. Halfling zone-39 gifts update the installed Armageddon ecology register only after successful item delivery. These are one-shot setting records and do not import historical balances or player transactions.

Zero-paying clan grades and appointments require no seeder or migration changes. Existing zero accruals remain available for attribution and count toward payroll history. Future zero awards add no rows. Collection events continue to drive income analytics.

No migration or stock project is required for completion bonuses. Existing active jobs read optional `FinalPayAvailable` and `AlreadyHadClanAppointment` attributes on the `Pays` element of `RevenueEarned`. Earlier active contracts lack independent appointment history and keep their previous dismissal rule. Older completed jobs use `JobEnded` until late funding occurs. Review outstanding historical debts before deployment. The engine preserves recorded balances and cannot identify which old accruals were erroneous. It does not infer missing job grades on already active hires or create job markets, paymasters, registers or bonus progs for a world.

`CharacterStartedJob` uses existing event hooks and needs no migration. Games that use recruitment offers supply the eligibility prog and hook. Install the hook on existing employees and prospective recruits as well as in the defaults for new characters.

The engine registers `startjob` without a migration or seeder switch. Each game supplies its own posted listings, hiring locations, consent text, eligibility rules and optional first-entry call. Installing the engine alone leaves existing offers and character starts unchanged.

Employment-market and PC-income analytics extend the existing integer snapshot metrics and semantic activity ledger without a migration, new seeder settings or blank-database snapshot changes. New captures include employment counts and rolling real-day PC job/project/clan income. Existing captures are retained without invented employment history. Legacy job collection and clan payday hooks begin recording on deployment; an older overall ledger coverage date does not establish complete payroll coverage before those hooks were installed. Free specialist counts depend on the world's loaded employment-worker NPCs and their configured capabilities; no generic NPC population is seeded for these reports.

The economic settlement migration adds the reference/time index, nullable net pay for historical host payables, a zero default for withholding, and nullable hotel accounting state. Existing cash, title and tax history is preserved. New detailed issuance coverage begins when analytics first initialises after upgrade. An existing zone acquires a salary or hotel profit policy when a builder creates one.

Migration `20260904111218_AddEconomyAnalytics` creates `EconomicActivityRecords`, `EconomySnapshots`, and `EconomySnapshotEntries` with bounded-query indexes and adds these game-wide defaults:

- `EconomyAnalyticsSnapshotsEnabled = true`
- `EconomyAnalyticsSnapshotIntervalMinutes = 1440`
- `EconomyAnalyticsRolloverSnapshotsEnabled = true`

The runtime default registry additionally exposes `EconomyAnalyticsGlobalDisplayCurrencyId = 0`. It is intentionally content-neutral rather than seeded with a world-specific database ID: `0` makes analytics use the world's first currency, and `economy config currency <currency>` persists an explicit selection when the world operator chooses one. `EconomyAnalyticsCashGiftsEnabled = false` is also supplied by runtime bootstrap for fresh and existing worlds; it requires no migration or manual setup. Operators can explicitly enable individual cash-gift history through static configuration if its usefulness warrants the storage cost.

No economy content package is required. The service creates its first baseline after the world, items, characters, and economy hosts finish loading. The employment census needs no pre-created employment states or boards. A new world can capture its baseline without provisioning these for every employer. Existing boards and saved employment remain in place. The activity ledger starts empty and its reports state their actual coverage start; the seeder does not import or reinterpret old bank/shop histories. Operators that do not want durable trend data can set snapshots off immediately (or after installation) without affecting live reports or future activity-volume collection. Existing snapshot rows are retained indefinitely in this initial version; database-constrained games should disable collection before history growth becomes material.

## Armageddon source vendors

The worldfile importer activates two reset-backed unlimited-water sellers at three bits per 50 mL, prorated and rounded up to a whole bit, and four explicitly populated live-mount catalogues with their 18 assigned source-priced entries. A fifth attached mount seller has no source catalogue and remains inactive; an uninitialised seventh slot in another catalogue is omitted. Imported animals are delivered beside their buyer and mounted only when native rules permit. Wagon storage, tailoring commissions and physical post remain deferred service designs.

The worldfile importer also activates the four attached flat-fee wagon-storage attendants through native progs, exact-instance bearer chits and unconnected storage rooms. The actual vehicle/interior/cargo survives storage. Collection costs 50 bits; occupied wagons are refused and unharnessed animals remain outside. The unattached daily-fee/repair callback remains inactive. Tailoring and physical post are the remaining deferred service designs.


Merchandise load arguments are backed by the `MerchandiseLoadArguments` migration, which gives existing records an empty payload. The blank database snapshot must include that migration. Garment fitting itself uses existing component XML and adds no per-item database rows or size foreign keys.

Economic transaction search requires the participant lookup indexes and nullable bank owner-at-booking fields. The migration preserves unknown owners on existing postings. No seeder choices or historical ownership backfill are required.

## Optional municipal authority

Municipalities require local choices about jurisdiction, clans, office holders, court procedure, on-duty substitutes, public desks, bank accounts and prices. The [municipal authority guide](../Builder%20Guides/Municipal_Authority_Builder_Guide.md) describes the setup. Existing worlds retain their ordinary payroll unless configured. A game that uses background taxation must choose a turnover estimate and a rate. The municipal service only exempts its explicit in-kind roster from cash accrual. Other NPC wage spending remains a separate design decision.

Municipal duty directions use the existing station room IDs. Builders can add [conditional titles](../Builder%20Guides/Room_Building_Builder_Guide.md#conditional-room-text) directly to those rooms without changing the charter or reseeding the counters.

## Perishable stock

Static defaults are `PreparedFoodClock = RealTime` and an empty `PreparedFoodStorageRates`. The schema stores a world age checkpoint and nullable merchandise policies and stock receipt references. The upgrade does not change existing timestamps, stock, active contracts or shop purchasing limits. Choose the [prepared-food clock and storage rates](../Builder%20Guides/Food_Cooking_and_Preservation_Builder_Guide.md#shelf-life-leftovers-and-preserved-stock) for the world and configure each participating merchandise line separately. Any correction to opening stock requires independent evidence of provenance and accrued age.

## Optional public supply

Core static configuration seeds `PublicSupplyFirstMinutes` (60) and `PublicSupplyClaimMinutes` (120) in game minutes, preserving existing values. Zero in either disables new offers. Existing windows keep their stored deadlines. Shops remain employee-only until a builder opts in on an eligible manager goal. World-specific prices, cash transfers, demand, recipients and reserves belong to the game configuration.

## Optional commercial contracting

The core static configuration includes `CommercialContractsEnabled` (false) and `CommercialTemplates`. The eleven starter templates cover purchases, reimbursement, delivery, sale, brokerage, independent supply, preferred supply, purchasing agency, consignment, scheduled supply and carriage. Existing values survive reruns. Templates create no commitments. The blank snapshot includes the contracts, journal, cargo, receipts and relationship tables and their indexes.

World builders supply the shops, eligible authorities, rates, inventory thresholds, lots, locations, coinage, funds and schedules. Use the [commercial contracts guide](../Builder%20Guides/Commercial_Contracts_Builder_Guide.md) to enable and exercise the feature. A virtual payer requires an explicitly authorised clan schedule. The seeder does not simulate end consumers, open an unlimited exchange or authorise automatic warehouse withdrawals.
