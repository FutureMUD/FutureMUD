# FutureMUD engine maturity audit

Findings reviewed on 10 December 2026 against master at `ad2bcc580`, including the F07 and F12 follow-ups delivered with this report. The original source audit was dated 14 November 2026 and used revision `b32228996a95b745a6ad02298d582347b788ce7e`. Test and live-play results retain the scope and date of their original runs.

## Executive summary

FutureMUD has established systems across most of the audited engine. The follow-up work resolved the specific credential, employment approval, dormant-contract, vehicle recovery, electrical and native combat findings. F09 now has a measured execution and recovery contract for scripted events. F12 has verified several builder-to-player workflows, including the funded Wayfarer footbridge.

The F12 payment recovery follow-up puts each project wage or refund in one transaction with its reserve debit and ledger entry. MySQL regression coverage confirms rollback and a clean retry for a rejected payable. The hospital playthrough remains deferred.

## Finding status

**Merged** means the change was already in the reviewed `master` revision. **Delivered with this report** identifies the latest audit changes. **Qualified** applies to the scenarios in the evidence. A dash means the finding has no remaining action in this audit.

| Finding | Status | Evidence | Remaining work |
| --- | --- | --- | --- |
| F01 — Password-change email | **Resolved, merged** | Notifications exclude the password. Existing templates keep a neutral compatibility value. [Account evidence](#account-security-employment-and-documentation) | Real SMTP delivery remains an external-provider check with F05. |
| F02 — Debug support login | **Accepted** | Passwordless support access is intentional in Debug. Public Release uses credential verification. [Account contract](Account_Credentials_and_Notifications.md) | — |
| F03 — Employment approvals and provenance | **Resolved, merged** | Durable grants and audited recovery qualified through MySQL and live Telnet restart. [Recovery contract](../Economy/Employment_Restart_and_Recovery.md) | Physical-custody recovery is a separate workflow limit. |
| F04 — Fatal process exit | **Resolved, merged** | Release subprocesses returned failure on fatal paths and success on documentation export. [Account evidence](#account-security-employment-and-documentation) | — |
| F05 — Credential and recovery policy | **Resolved, merged** | Argon2id migration, expiring one-use recovery and throttle/session policy qualified. [Security verification](../Verification/Account_Security_20261116.md) | Real SMTP delivery and third-party sign-ins remain separate external-provider checks. |
| F06 — Conflicting documentation and status | **Resolved, merged** | Corrected the identified contradictions and consolidated guides, plans and evidence. [Documentation review](Documentation_Review_20261116.md) | Joined builder workflows are tracked in F12. |
| F07 — Dormant throwing contracts | **Resolved, delivered with this report** | Caller and registration review, contract cleanup and legacy-template startup recovery. [Follow-up evidence](#dormant-contracts-older-behaviour-and-world-callbacks) | — |
| F08 — Targeted review of older behaviour | **Targeted fixes merged** | Legacy herd deprecation, language output and masking, craft formula compatibility and fiscal close. [Follow-up evidence](#dormant-contracts-older-behaviour-and-world-callbacks) | Decide whether worlds need civil DST or a distinct policy for non-language audience presentation. |
| F09 — Synchronous callbacks and progs | **Scoped fix merged and qualified** | Bounded scheduler dispatch and cooperative scripted-event limits. [Execution and recovery contract](World_Callback_Execution.md) | Profile another representative authored workflow and define its failure and recovery policy before applying limits there. |
| F10 — Vehicle recovery assurance | **Scoped work merged and qualified** | MySQL rollback/replay and live crash recovery of an occupied train and hitched wagons. [Vehicle evidence](#vehicle-and-power-recovery) | Power ledger replay has provider coverage. A live electrically powered route recovery is optional further qualification. |
| F11 — Grid and equipment lifecycle | **Resolved, merged** | Placed loads, carried connections and health-related implants qualified across power loss, relog and cold restart. [Power evidence](#vehicle-and-power-recovery) | — |
| F12 — Joined builder and player workflows | **In progress** | Scripted events, boards/helpfiles, foraging, stables, teaching and the footbridge walkthrough merged. The project payment recovery follow-up is delivered with this update. [Builder workflow evidence](#builder-and-player-workflows) | Project material and room invalidation remain separate checks. The hospital playthrough is deferred. |
| F13 — Dynamic flooding | **Conditional extension** | Authored terrain layers define terrain states. Dynamic flood simulation is outside that contract. [Baseline finding](#f13-p3--flood-state-is-not-implemented-by-authored-terrain-layers) | Revisit only if dynamic flooding becomes a product requirement. |
| F14 — Messenger application | **Reserved** | The application remains visibly unavailable. [Computer system guide](../Technology/Computer_System.md) | Revisit only if Messenger is commissioned. |
| F15 — Combat response matrix | **Native work through ranged settings and cover merged. Rescue and ally protection delivered with this update.** | Live native NPC encounters cover melee and ranged interruption, saved settings, cover, rescue, projectile interception and RescuerAI. [Combat evidence](#combat-response-matrix) | Custom strategy combinations remain an optional follow-up. |
| F16 — Wound infection TODO | **Closed** | Existing infection checks run in the wound-healing path. The comment concerns balance. [Baseline finding](#f16-p3--wound-infection-todo-is-a-balance-note-not-an-absent-infection-system) | — |
| F17 — MudClient pull request tests | **Resolved, merged** | Dedicated Windows/Linux workflow passed 136 tests per OS and retained TRX artifacts. [Tooling evidence](#client-ci-and-retired-tools) | Browser and deployment campaigns, and coverage collection, are separate assurance work. |
| F18 — Obsolete service projects | **Resolved, merged** | Watcher, Upgrade Service and approved legacy terrain-tool remnants retired. [Retirement record](Retired_Legacy_Tools.md) | Existing external installations fall outside repository retirement. |

## Roadmap

| Order | Work | Completion criteria |
| --- | --- | --- |
| **Queued assurance** | **F09 — Another authored world-loop workflow.** Choose a representative callback path outside scripted events using measured cost and player impact. | Measure normal and slow work, exercise a thrown or interrupted run, and document which side effects commit and what staff can safely retry. |
| **Deferred** | **F12 — Hospital playthrough.** The [worked hospital guide](../Builder%20Guides/Hospital_Builder_Guide.md) is available. | When resumed, exercise treatment, staffing, equipment custody and billing through interruption and restart in one disposable world. |

The finding register lists the F08 policy decisions and optional F10/F15 extensions. Project material and room invalidation remain separate F12 qualification gaps. SMTP, third-party sign-ins and browser or deployment campaigns can be scheduled independently when those environments are in scope.

## Verification evidence

These are the original follow-up results. Each result applies to its tested revision, environment and scenario. The December status review checked the source and repository history.

### Account security, employment and documentation

- **F01, F04 and F05, merged in #868.** Notifications omit the credential. Custom templates retain their content and the legacy `{2}` slot renders a neutral value. Successful Release logins migrate legacy hashes to Argon2id. Recovery codes expire, bind to the credential version and can be consumed only once. Account budgets, source throttles, cooldowns, stale-session rejection and implementor recovery without email are part of the contract. Debug support login never rehashes arbitrary input. The earlier batch at `9cd159efa` recorded 10,709 fast-test passes, three expected Windows skips and three Release subprocess checks. The later security campaign recorded 11,224 fast-test passes, three platform skips, MySQL upgrade/downgrade and snapshot coverage, and 55 live assertions across three Release boots and one Debug boot. The subprocess campaign covered malformed configuration, early startup failure and successful documentation export. [Credential contract](Account_Credentials_and_Notifications.md) · [Security verification](../Verification/Account_Security_20261116.md) · [PR #868](https://github.com/FutureMUD/FutureMUD/pull/868)
- **F03, merged in #871.** Migration `20261117030326_PersistEmploymentTaskApprovals` persists versioned task provenance, scoped approvals and automation approvers. Financial execution checks issuer authority, revocation, expiry, scope and cumulative limits. Legacy tasks require explicit approval. Interrupted attempts require audited reconciliation before an authorised retry. Real-MySQL and Telnet checks preserved single payments and their reconciliation records across restarts. [Employment recovery contract](../Economy/Employment_Restart_and_Recovery.md) · [PR #871](https://github.com/FutureMUD/FutureMUD/pull/871)
- **F06, merged in #870.** The consolidation corrected the identified employment, arena, magic and seeder statements and indexed current guides, proposals and evidence. On `af6ddee82`, 663 Markdown files decoded as UTF-8, 535 design documents were indexed and 3,652 local links and anchors passed. The retained culture validators recorded 4,052 and 6,949 passing data checks, plus 11 package hashes. [Documentation review](Documentation_Review_20261116.md) · [PR #870](https://github.com/FutureMUD/FutureMUD/pull/870)

### Dormant contracts, older behaviour and world callbacks

- **F07, local commit `1cebc4f9e`, 8 December.** Removed unused `IPerceiver.CanSense`, `Body.Listening`, `IBody.ReportCondition` and the orphaned medical proposal. The media sensor retains its concrete sensing helper, and active `vitals` consent uses its existing proposal. A scan of 111 area templates across 18 local schemas found no river groups. A synthetic saved group reproduced the startup failure. The rebuilt server skipped the invalid template and preserved its ID and XML. Builders could neither reuse its reserved name nor overwrite it by renaming. A repaired template loaded under its original ID after a cold restart, and cloned feature groups remained editable by name. The local Debug runs passed 83 focused tests and 9,908 default Core tests. The separate, merged #960 preserves authored terrain features and expands the guide. [Recovering a river feature group](../Builder%20Guides/Autobuilder_Builder_How_To.md#recovering-a-legacy-river-feature-group) · [PR #960](https://github.com/FutureMUD/FutureMUD/pull/960)
- **F08, legacy herd AI.** New `WildAnimalHerdAI` instances and clones are blocked. Existing definitions, assignments and herd effects still load. Animal AI with a Wildlife group policy is the supported path for new herds. [NPC and group AI](../AI/NPC_AI_and_Group_AI_Runtime.md) · [PR #943](https://github.com/FutureMUD/FutureMUD/pull/943)
- **F08, language and playback.** Speech and signing render for the recipient's senses and comprehension. An explicit null observer receives complete words. Structured recordings and relays retain the original language payload for recipient-aware playback, including accentless spoken recordings. The world setting `LanguageWordMask` defaults to `...`. [Spoken language](../Communication/Native_Languages_and_Accents.md#who-understands-speech) · [Signed language](../Communication/Sign_Language_System.md) · [Media runtime](../Technology/Media_System_Runtime_and_Workflows.md) · [PR #945](https://github.com/FutureMUD/FutureMUD/pull/945) · [PR #949](https://github.com/FutureMUD/FutureMUD/pull/949)
- **F08, craft formula.** A read-only scan of 5,586 craft revisions in 17 accessible local schemas found no `ExpressionEngine.Expression` fallback rows. The loader still accepts those rows in older worlds, and save, clone and revision creation preserve the effective quality formula. [Craft quality](../Crafting/Crafting_System_Runtime_and_Extensibility.md#quality-check) · [PR #946](https://github.com/FutureMUD/FutureMUD/pull/946)
- **F08, fiscal close.** A rejected MySQL report insert rolled back the close. A second run stopped during that insert and restarted from the same one-shop, one-zone database. The reports allocated 5 tax to the closing period and 7 to its successor. The shop owed 10 after 2 had been remitted, and the zone reserve and receipt ledger each recorded that 2. [Periods and taxes](../Economy/Economy_System_Runtime.md#economic-zones-and-financial-periods) · [PR #948](https://github.com/FutureMUD/FutureMUD/pull/948)
- **F09, merged in #929.** Scheduler dispatch yields after 1,000 callbacks or 25 ms. The scripted-event path uses cooperative prog limits of 50,000 steps or 50 ms and scans in slices of 32 candidates or 20 ms. The MySQL campaign profiled scripted events and exercised interruption and recovery. Single callbacks, native work, database queries/commits and ordinary progs can still hold the world loop. [Execution and recovery contract](World_Callback_Execution.md) · [PR #929](https://github.com/FutureMUD/FutureMUD/pull/929)

### Vehicle and power recovery

- **F10, merged in #931.** The checkpoint adapter restores the recorded physical instance and updates the legacy character position for primary-body movement. Real-MySQL regressions cover rollback, secondary-body isolation, repeated freeze and idempotent fuel and power ledger replay. Live checks covered two occupied-train restarts with liquid fuel, downtime accounting and topology invalidation, plus the recovery of a hitched wagon pair and its driver. [MySQL regression](../../MudSharpCore%20Unit%20Tests/Vehicles/VehicleRouteMotionRecoveryMySqlTests.cs) · [Vehicle runbook](../World/Vehicle_System_Test_Runbook.md#abrupt-restart-with-an-occupied-train) · [PR #931](https://github.com/FutureMUD/FutureMUD/pull/931)
- **F11, merged in #933.** In a disposable MySQL world, losing one of two 100 W generators kept the 50 W and 30 W lamps lit and queued the 120 W lamp. A total outage preserved the switches. Restored supply returned the 200 W draw, which survived a cold restart. Reconnecting the 120 W lamp restored its demand, and the outlet refused an attempt to feed the grid in reverse. The placed-grid run passed 9,756 Release Core tests. [Grid builder scenario](../Builder%20Guides/Electrical_and_Telecom_Grid_Builder_Guide.md#verify-a-partial-outage)
- **F11, carried equipment and implants in the same merge.** All five lifecycle fixes were exercised or covered by regression tests. In the live walk-through, carried source/lamp and implanted heart connections recovered after quit, relog and cold restart. Equipment activated before the first health tick. Powered login produced no cardiac distress or recovery messages. Cutting power in play caused symptoms and loss of organ function, and reapplying power recovered the implant's contribution. The follow-up passed 9,771 Release Core tests. [Lifecycle findings and evidence](../Items/Electrical_Equipment_Logout_Audit_20261205.md#verification) · [PR #933](https://github.com/FutureMUD/FutureMUD/pull/933)

### Builder and player workflows

| F12 tranche | Scope and verification |
| --- | --- |
| Scripted events, merged | The worked example covers room witnesses and catch-up, approval-time assignment with optional expiry, assigning and previewing events and questionnaires, live notification, in-game entry and resuming. F09 records the scoped interruption and recovery campaign. [Builder guide](../Builder%20Guides/Scripted_Login_Events_Builder_Guide.md) · [PR #928](https://github.com/FutureMUD/FutureMUD/pull/928) |
| Boards and helpfiles, merged | The market crier and help examples cover board presentation, access, search and summaries. Two players and staff checked public and gated posts, draft submission after leaving reach, deletion, and saved topic order and permissions after a cold restart. A read-only quest crier published, updated and removed system posts through FutureProg. A credited character could delete their post, and a BoardPost argument resolved only on the owning board. [Builder guide](../Builder%20Guides/Boards_and_Helpfiles_Builder_Guide.md) · [PR #952](https://github.com/FutureMUD/FutureMUD/pull/952) |
| Foraging and renewable yields, merged | Live item/commodity foraging, direct eating and Land magic debited the expected pools. A passive formula read the stock, a penalty blocked recovery, hourly recovery resumed after restart, and a zone-profile room had independent stock. Character preview at skill 5 and 80 found the herb on 533 and 8,011 of 10,000 draws respectively. It preserved skill, practice and stock and flagged conditional progs. Direct eating and NPC grazing use the stock debit before awarding nutrition. [Builder guide](../Builder%20Guides/Foraging_and_Renewable_Harvesting_Builder_Guide.md) · [PR #953](https://github.com/FutureMUD/FutureMUD/pull/953) |
| Mounts and stables, merged | A player rode and hitched the stock Horse NPC, unhitched and lodged it, and redeemed the same physical instance after cold restart. Wrong-yard, closed-yard, insufficient-cash and still-hitched attempts were refused. Two calendar-day advances produced one charge per day. Two 2d payments reconciled to 4d cash and zero debt. A same-day stay charged the 2d lodge fee. The stable fixture supplied missing stock anatomy group owners before the separate startup fix. [Stable yard guide](../Builder%20Guides/Hospitality_Builder_Guide.md#open-the-stable-yard) · [PR #954](https://github.com/FutureMUD/FutureMUD/pull/954) |
| Stock-animal startup, merged | The fresh install and existing-world fixtures each reached Telnet login twice without manual database edits. The fresh Animal package recorded all 18 Quadruped Base group owners. On the existing-world fixture, startup restored 105 missing owners and preserved 102 part memberships and 425 shape ranges through both boots. The larger Medieval replay timed out after the Animal package completed. [PR #957](https://github.com/FutureMUD/FutureMUD/pull/957) |
| Teaching and progression, merged | A stale lesson was refused without fatigue. A real lesson earned 1.9 of 3 knowledge credit and one fatigue degree, both preserved through relog and cold restart. The apprentice unlocked Pottery, acquired the glaze knowledge, made a clay mug and progressed from 9.5 to 10.5. A second cold restart preserved the mug, skill, knowledge and attribution, and the partial record cleared on acquisition. The fixture used a short block and a guaranteed practice gain. Staff could inspect progress and refusal reasons. [Apprenticeship](../Builder%20Guides/Merits_Flaws_and_Knowledges_Builder_Guide.md#teach-a-guild-glaze-recipe) · [Skills guide](../Builder%20Guides/Skills_Checks_and_Progression_Builder_Guide.md) · [PR #959](https://github.com/FutureMUD/FutureMUD/pull/959) |

The recorded F12 automated runs include 9,919 Core and 910 shared-library passes for the board prog update, then 10 focused tests for character authorship. The filtered Core run with character-based forage preview passed 9,929 tests. The stables run passed 111 focused tests. Teaching passed 9,952 default Core tests before the live campaign and 10 focused tests after its final fixes.

#### Wayfarer footbridge (10 December)

The 10 December walkthrough exercised the native project, crafting and coin systems in disposable MySQL. The player forged 100 nails and got 100d for delivering them. One paid labour tick left 1d payable and 19d in a 120d reserve. A cold restart after normal shutdown preserved the phase, supplied count, labour, payable and ledger. A repeat delivery attempt made no further debit. The fixture used a 15-second real tick for a quarter hour of labour. The first payment attempt preserved the nails when the currency had no coin enabled for change. Enabling its penny through the builder command made the exact payout possible.

Completing the project activated the approved bridge overlay, which persisted through another cold restart. A separate traversal check reached both banks. The completion ledger reconciled 120d as 100d in material payments, 4d of wages and a 16d refund. A second project spent 1d of a 30d reserve on wages before cancellation and returned 29d to the owner. Both reserves reached zero and duplicate claims were refused. A stale staff confirmation reported that the project had ended, and the cancelled bridge stayed closed. The Debug build and 54 focused tests passed.

**Project payment recovery, 11 December.** Before the fix, MySQL rejected a wage payable after its 1d debit and a cancellation refund after its 30d debit. Both ledger entries survived restart without a claimable payable. The fix commits the debit, ledger and payable together. The MySQL regression rejected both insert types, verified rollback and then confirmed exactly one debit and payable on each clean retry. [Payment source](../../MudSharpCore/Work/Projects/ProjectPaymentService.cs) · [Footbridge builder walkthrough](../Builder%20Guides/Projects_System_Builder_Workflows.md#rebuild-the-wayfarer-footbridge) · [Project runtime overview](../Crafting/Projects_System_Overview.md)

In native command replays, a rejected wage left the 30d reserve and labour progress unchanged. A clean tick after restart created one claimable 1d wage. A rejected cancellation refund left the funded project active. Retrying cancellation after restart created one 30d refund. Both payments were collected once, and the claimed state survived another restart.

The native completion replay started one paid tick from the end. A rejected refund kept the bridge closed, the final worker assigned, one 1d wage payable and 29d in reserve. After a cold restart, the next successful refund retry opened the bridge and added one 29d payable without repeating the wage. The player collected both payables once. The default Core Release suite passed 9,987 tests.

### Combat response matrix

The planned native combinations were exercised in disposable Release worlds against native NPCs. The runbook for supported responses, extension handling and cancellation lives with the runtime guide. [Combat strategy runtime](../Combat/Combat_Strategy_Runtime.md)

| Tranche | Live result |
| --- | --- |
| Standing and clinch | The player stood, saw one refusal while posture was blocked, started and broke a clinch, and received feedback when the NPC left during resolution. [PR #935](https://github.com/FutureMUD/FutureMUD/pull/935) |
| Grapple and escape | Initiation, extension, voluntary release and breakout worked, including without a combat target. When the NPC released before queued `breakout` resolved, the player received one message, kept their stamina and both hold effects cleared. [PR #936](https://github.com/FutureMUD/FutureMUD/pull/936) |
| Engage and charge | A queued approach lost its target with one explanation and no stamina charge. A personal charge spent its opening on the first melee strike. In an active skirmisher replay, recovery showed 3.183 seconds remaining after a failed `engage` and 32.031 seconds after a failed `charge`. Mount and wagon charges used their existing impact without a personal opening. A charge between wagon co-occupants used the personal rules. [PR #938](https://github.com/FutureMUD/FutureMUD/pull/938) |
| Wards | The spear NPC held one attack and dodged another after its ward was beaten. Losing the spear selected ordinary defence, while losing the target cancelled the strike with one message. Each rolled ward cost 10 stamina once. [PR #940](https://github.com/FutureMUD/FutureMUD/pull/940) |
| Reaction fire | A standing shot consumed one bolt and 1 stamina while the player reached melee. Skirmish-and-fire kept the defender at range for one bolt and 26 stamina. Losing the weapon kept the bolt and firing stamina. Losing the target incurred only the 25 stamina already spent on skirmishing. [PR #941](https://github.com/FutureMUD/FutureMUD/pull/941) |
| Fire and Advance | The player shot both while reaching melee and while staying at range. Each miss cost a bolt and 21 stamina for the combined actions. A lost weapon or target kept the bolt and cost only the 20 stamina committed to approach. Each interruption produced one short message. Commit `fc67239dd` reached `master` through #941. |
| Flee and pursuit | The NPC stopped a breakaway and kept the player in melee. Staff closed the only door after a second attempt began. The player stayed in place and in combat, saw one closed-door message and completed the crossing once the door reopened. Automated cases cover a failed start, traversal cancellation and a pursuer leaving mid-check. Commit `9464ec428` reached `master` through #941. |

The stock-message pass fixed subject pronouns and verb agreement in skirmish, mounted and vehicle charge, slam, rescue and counter-grapple text, plus sentence breaks in sparse defences. To update an existing world's stock `SkirmishAndFire` message, open it with `cm` and set both `message` and `fail` to `@ {0} $2 at $1 as #0 %0|fall|falls back.` [Combat message guidance](../Builder%20Guides/Combat_Equipment_Attacks_and_Messages_Builder_Guide.md#player-commands-progs-and-narration)

**Ranged settings and cover follow-up, 10 December.** The approach replay had shown that the range command accepted `FullSkirmish` and reloaded it as `StandardRange`. Both preference slots now use their saved-setting rules at entry and accept the displayed names. `FullSkirmish` remains a melee choice. Manual and automatic cover share eligibility checks, and queued manual attempts recheck the original provider and its capacity without charging stamina for a refusal. Ranged attacks enforce the authored minimum firing position before spending ammunition or firing stamina. Regression cases preserve mounted bow use and the selection of one effective cover when a directional vehicle slot and personal cover both apply. [Runtime contract](../Combat/Combat_Strategy_Runtime.md#ranged-strategy-settings-and-cover)

In a disposable MySQL world, an ordinary player kept `Full Skirmish` and `Fire (No Cover)` in their respective slots after relog. Setting `FullSkirmish` in the ranged slot was refused. Stationary sandbags provided cover and moved the player to a kneeling stance. `cover move` refused a stationary-only scene. During a spar with a native NPC, staff removed the selected fallen tree from the terrain after `cover tree` queued. The attempt produced one refusal, left the player standing in the same fight and preserved all 350 stamina. A standing-minimum crossbow refused a kneeling shot and fired one bolt after the player stood.

In a separate incoming shot, a staff-controlled native NPC fired one bolt at the player behind hard sandbag cover. A temporary change to the crossbow check and base aim difficulty made the shot pass its attack check and fail its cover check. The bolt hit the cover and the player remained uninjured. The fixture restored the original check and difficulty after shutdown. The final Release suite passed 9,977 tests.

**Rescue and ally protection follow-up, 10 December.** Manual rescue, guard rescue and RescuerAI require a reachable ally and a melee attacker still targeting that ally. Only an interrupted manual attempt reports the reason by default. Direct and automatic interposition share reach and capacity checks and stop obstructing shots when the protector moves out of reach or enters melee. [Runtime contract](../Combat/Combat_Strategy_Runtime.md#rescue-and-protecting-allies) · [Builder drill](../Builder%20Guides/Combat_and_Arenas_Builder_Guide.md#rehearse-protecting-an-ally)

In disposable MySQL, the player began a rescue before staff moved the ally to another room. The player saw one out-of-reach message and the rescue was cancelled. The forced room transfer also exposed repeated target-switch messages from ordinary combat reacquisition. In a separate encounter, a native NPC fired a practice bolt at the player. The player saw the bolt hit the interposer instead. The fixture controlled the crossbow check and relative sizes to guarantee an interceptable hit and restored those settings after shutdown. In the RescuerAI encounter, the NPC evaluated its friend prog on a scheduled heartbeat, rescued the player and drew the melee attacker onto itself. The final Release suite passed 9,987 tests.

### Client CI and retired tools

- **F17, merged in #869.** The path-filtered MudClient workflow runs the client suite in Release on Windows and Linux. The hosted run at `acab007d4` passed 136 tests per OS with no skips or failures and retained both TRX artifacts. [Workflow](../../.github/workflows/mudclient-tests.yml) · [Hosted run](https://github.com/FutureMUD/FutureMUD/actions/runs/43699242315) · [PR #869](https://github.com/FutureMUD/FutureMUD/pull/869)
- **F18, merged in #867.** Removed the Watcher and Upgrade Service projects, obsolete terrain-tool remnants and their solution/build entries. Solution-load and development-filter checks passed. TerrainPlanner, terrain seeding and the separately retained WPF configuration tool have their own maintenance boundaries. [Retirement record](Retired_Legacy_Tools.md) · [PR #867](https://github.com/FutureMUD/FutureMUD/pull/867)

## Original audit scope and method

This is an engine-wide **source, architecture, documentation, test-inventory and Git-history audit**, with deeper call-chain checks on selected high-value findings. It is not a line-by-line review of every implementation, a penetration test, or a new live-world stability campaign. The census covers all tracked C# files in the main runtime and shared library; thematic assessments also examine persistence, bootstrap/content products, selected tools and their integration surfaces.

For the original audit, no build, automated test suite, MySQL migration, fresh install, live Telnet scenario, external-model call or soak test was run. Test names in the baseline findings identify existing evidence and useful verification seams; follow-up execution is recorded in the verification evidence above. Historical acceptance reports are treated as dated evidence, not current certification.

Remote `master` was fetched and the checkout fast-forwarded from `2d0935518` to `b32228996` on 15 November 2026. The engine now targets `net11.0`. The refresh includes the intervening staged-performance/rites prototype, Armageddon RC1 qualification and startup/prog-consolidation changes. An isolated checkout was used for bounded security/delta review; the full original thematic investigation was not repeated line by line. The source census was recomputed.

## How to read the assessments

**Maturity** describes implementation breadth and integration:

- **Established:** substantial runtime, authoring and persistence paths exist; normal use is supported.
- **Developing:** usable substantial functionality exists, with significant limitations or less qualification.
- **Partial:** an intended capability has explicit missing pieces.
- **Legacy/scaffold:** an older support path or prototype needs a retain/retire decision.

**Completeness is relative to the supported scope**, not every imaginable extension. A linear vehicle system can be complete within its V1 contract while lacking arbitrary 3D navigation. A builder-configurable bank can be complete even when the generic seeder does not create a bank branch in a specific world.

**Stability evidence** is separate:

- **Stronger:** focused behavioral tests and/or dated integration evidence were located for important seams.
- **Mixed:** tests exist, but significant runtime, persistence or cross-system paths still need qualification.
- **Thin:** little focused lifecycle evidence was located for the reviewed feature.

None means “verified stable in this audit.” There are no inferred completion percentages or code-coverage percentages. Directory size, commit count, absence of TODOs and test-file count are not maturity scores.

Findings distinguish **confirmed source behavior**, **documented limitation**, **documentation drift**, and **review risk**. Priorities are recommended work order: P1 important security/reliability or core continuity; P2 targeted qualification/docs; P3 conditional extension or legacy cleanup. No P0 emergency is inferred without deployment evidence. P1 includes reliability and continuity work; it does not automatically mean an exploitable security issue or a reason to hold disclosure. The disclosure assessment below uses the narrower criterion of unauthorized direct access.

## Pre-disclosure security assessment

This is the historical 15 November source review. See the [finding register](#finding-status) for the subsequent remediation status.

The 15 November follow-up uses a narrower security threshold than the general maintenance priorities: an attacker-controlled path that can grant unauthorized account, staff or server access in the supported Release deployment. **No such path was confirmed in the bounded source review.** This is not a penetration-test result or a claim that all possible entry points are safe.

| Surface | Follow-up result | Disclosure disposition |
| --- | --- | --- |
| Release account login and recovery | Release requires password verification; recovery proof is bound to the named account and its current salt. Successful password replacement rotates that salt, invalidating the previously issued code hash even if the old recovery-code column is not cleared. In-flight recovery sessions and token lifecycle remain hardening questions. | No demonstrated anonymous login or completed-reset token replay. Do not describe a non-null old hash alone as a usable credential. |
| Debug support instances | Passwordless access is the owner's deliberate support workflow; Debug builds never form part of public releases. | Accepted behavior; original finding withdrawn. |
| Discord remote operations | Bridge authentication, current linked-account status/authority and published-hook permissions are checked. | No direct low-authority bypass established. Trusted published hooks remain an administrator capability. |
| TerrainPlanner API | Password authentication, account/authority floor, endpoint authorization and cookie-principal revalidation are present. | No anonymous/admin bypass established in the inspected paths. |
| Web client/proxy and publishing API | Proxy upstream is configured rather than client-selected; MUD login remains required. Publishing routes require configured bearer authentication before their handlers. | No direct unauthorized access established in the inspected paths. |
| Newly added performances, stage observation and possession-related delta | Native command/venue authority and output visibility checks were traced. Stage-link FutureProg functions remain trusted scripting capabilities rather than ordinary player commands. | No direct player-to-staff escalation established; keep trusted authored-prog policy explicit. |
| Plaintext password notification, legacy password hashing, strength/expiry/throttling policy | Concrete hardening debt, with credential possession, mailbox/storage access or another precondition needed for the identified access consequences. | The November review classified F01/F05 as hardening work. Both were subsequently resolved in #868. |
| Legacy Watcher and Upgrade Service | The owner confirmed that both are obsolete. Their source projects and solution entries are removed by this review. | Resolved by retirement from the maintained repository. External installations are not modified by repository cleanup. |

The employment reload limitation is fail-closed, and the fatal-exit issue concerns reliability/monitoring. Neither was established as a direct-access exploit. The requested legacy service retirement removes their source and build entries; the later credential hardening is described above. Publishing this report does not extend the source-only security assessment into deployment verification. Real-world deployment exposure remains outside this source-only assessment.

## Thematic feature map at the audit baseline

The map records the maturity and evidence observed in November. Historical priorities in this table identify why work was proposed. Use the [finding register](#finding-status) and [roadmap](#roadmap) for the December assessment and work order.

These are logical ownership boundaries for planning and review. They are not a proposal to turn every row into a separate assembly or service. Commands, effects, persistence and seeders cross these boundaries and must remain part of each feature's acceptance criteria.

### 1. Engine platform and developer foundations

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Game loop, clocks, scheduling and heartbeats — `Framework`, `Server` | **Established; bounded.** Serial world execution, stable schedule heaps and bounded dispatch are implemented. Individual callbacks can still block or fail the loop. | **Stronger** for scheduling seams: `RuntimeSchedulerTests`, `SchedulerTests`; mixed for sustained world load. | Good [runtime guide](Game_Loop_and_Scheduling_Runtime.md). The follow-ups corrected fatal exit status (F04) and qualified a bounded callback workload (F09). |
| TCP/Telnet, connection admission and output — `Network` | **Established.** Async read/write pumps, command backpressure, output bounds, trusted-proxy handling and controlled shutdown exist. TLS termination is external to this transport. | **Stronger** focused network workflow/state tests; no new slow-client or connection-load campaign. | Good runtime guide and [client deployment guide](../../MudClient/DEPLOYMENT.md). **P2:** exercise limits, malformed frames, reconnects and shutdown under load. |
| Saving, lazy loading, persistence and upgrades — `Framework/Save`, `Database`, persistence library | **Established and recently changing.** Deferred saves, failure recovery, migration coordination and backup/restore mechanisms exist. EF provider upgrade is the audited head. | **Stronger** focused `SaveManagerFailureRecoveryTests` and persistence/upgrade suite; real MySQL behavior remains a separate gate. | Good [upgrade coordination guide](Database_Upgrade_Coordination.md). **P1/P2:** qualify upgrades and rollback on realistic databases, and field-level reload contracts. See F03 for the employment recovery result. |
| Effects and event lifecycle — `Effects`, `Events` | **Established.** Saved effects, scheduling, dispatch and many native integration contracts; completeness varies by concrete effect. | **Mixed/stronger** for selected lifecycle and hook tests. Not every registered effect has been round-tripped here. | Distributed through [event contracts](../AI/Event_System_for_AI_and_Hooks.md), health, magic and world docs. **P2:** use registration/load/save/expiry/reentrancy as a common acceptance matrix. |
| FutureProg language and runtime — `FutureProg` in both projects | **Established and extensive.** Types, compilation, lexical scope, recursion protection, collections, persistence and built-ins exist. Some modes intentionally remain uncached. | **Stronger:** runtime, security, documentation and benchmark suites exist. Synchronous execution still limits isolation. | Good [execution](FutureProg_Execution_Runtime.md), [type-system](FutureProg_Type_System.md) and [language](../../FutureMUDLibrary/FutureProg/LANGUAGE_GUIDE.md) references. See F09 for the scripted-event execution budget and the remaining synchronous paths. |
| Expressions and shared framework helpers — `ExpressionEngine`, library `Framework` | **Established.** Small expression adapter and broad reusable formatting/parsing/collection utilities. | **Stronger** focused helper tests and documented benchmarks; two expression test source files do not imply only two cases. | Good [framework contracts](Framework_Extensions.md); expression behavior is mainly code/tests. **P2:** extend behavioral coverage when formula boundaries change; preserve compatibility. |
| Diagnostics, logs, exception reporting and performance monitoring — `Logging`, `Server`, `Framework/Diagnostics` | **Established.** Context-rich reports, queued background notifications and in-memory performance/census tools exist. | **Stronger** formatter/reporting tests; mixed operational evidence. | Good runtime guide. **P1:** F04. **P2:** service-manager behavior, disk-full handling, retention and production monitoring requirements. |
| Builder command platform, revisions, help and documentation export — `Commands`, `Help`, `Documentation` | **Established.** Registrations, permission checks, editable helpers, revision workflows, preflight and export are substantial. Domain commands remain uneven. | **Stronger** command security/help tests; not a substitute for full editor walkthroughs. | Good [generic workflows](../Builder%20Guides/Generic_Editable_Item_Builder_Workflows.md) and [publishing guide](FutureMUD_Website_and_Publishing.md). **P2:** current capability/dependency limitations and documentation discoverability. |

### 2. Accounts, characters and character development

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Accounts, registration, login and recovery — `Accounts`, `Menus` | **Established workflows.** F01 and F05 were subsequently merged and qualified within the scope recorded above. Debug support login is intentional; email-free implementor tools are retained. | **Mixed/thin** for full account lifecycle. A hash-compatibility test does not qualify password security. | Security information is fragmented. Use the [account-security/operations contract](Account_Credentials_and_Notifications.md) and F01/F05 verification. Broader identity/MFA features are separately deferred. F02 is accepted behavior. |
| Character creation, roles, resources and approval — `CharacterCreation` | **Established; broad.** Configurable stages, skippers, skill groups, approval and role integration exist. | **Stronger** focused reorder, skipper, knowledge and group tests; whole application/reconnect/restart flow unrun. | Good [chargen index](../Characters/Character_Creation_Documentation_Index.md), runtime, builder and seeder guides. **P2:** complete end-to-end templates for supported application paths. |
| Identity, character lifecycle and archives — `Character`, `Menus`, related loaders | **Established.** Login/logout, retirement, archives and physical-instance relationships are implemented. | **Mixed/stronger** for lifecycle guards and cleanup; integrated offline/reboot cases still matter. | Split across character/body-form docs and command help. **P2:** join identity, online state, archives and retirement into an operational lifecycle reference. |
| Anatomy, races, culture and physical bodies — `Body`, `Character/Heritage` | **Established and highly configurable.** Body prototypes, traits, movement capabilities and racial content are extensive; some public API contracts are unfinished. | **Stronger** body/template/perception tests; the survey identified dormant API holes (F07). | Good [body builder guide](../Builder%20Guides/Body_Prototype_Builder_Guide.md) and chargen/seeder material. **P2:** supported API contract census; trace or retire unused members. |
| Multiple body forms, simultaneous instances and possession | **Established within a declared V1 scope.** Provisioning, focus, secondary lifecycle, cloning and authority/cleanup safeguards exist. | **Stronger** focused provisioning/lifecycle/policy tests and historical readiness evidence. | Good [forms](../Characters/Multiple_Body_Form_System.md) and [simultaneous-instance design](../Characters/Multiple_Simultaneous_Body_Instances_Design.md). **P2:** cross-system death, combat, vehicle, project and offline identity campaigns. |
| Skills, attributes, learning and knowledges — `RPG`, body traits | **Established mechanics.** Player and staff inspection, skill and knowledge editors, teaching and progression. The F12 follow-up records a live apprenticeship. | Progression, NPC learning, chargen, lesson acceptance and persistence tests. | [Skills and progression](../Builder%20Guides/Skills_Checks_and_Progression_Builder_Guide.md), [guild glaze apprenticeship](../Builder%20Guides/Merits_Flaws_and_Knowledges_Builder_Guide.md#teach-a-guild-glaze-recipe), [role progression](../Characters/Role_Skill_Progression.md), NPC packages and seeder docs. **P2:** F12. |
| Checks, decorators, merits and flaws — `RPG/Checks`, `RPG/Merits` | **Established; broad factory/authoring surface.** Completeness should be judged per registered type. | **Mixed/stronger** check/expression and selected merit behavior tests. | [Check editor guide](../Builder%20Guides/Check_and_Decorator_Editors.md) and [racial merits](../Characters/Intrinsic_Racial_Merits.md) exist; central semantics and general merit catalogue are thinner. **P2:** F12. |

### 3. World structure, navigation and environmental simulation

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Rooms, exits, layers, terrain, zones and spatial ownership — `Construction` | **Established, recently refactored.** Builder-facing Room identities, legacy wire compatibility, layers and spatial ownership are real systems. Dynamic flooding remains an explicit omission. | **Stronger** room/layer/spatial tests; migration and large-world topology are major integration boundaries. | Good [room guide](../Builder%20Guides/Room_Building_Builder_Guide.md), [layer primer](../World/Room_Layer_System_Primer.md). **P2:** older/delegated paths after terminology migration; F13 for water semantics. |
| Autobuilding and terrain planning — `Construction/Autobuilder`, TerrainPlanner | **Established supported types; some legacy placeholders.** Current feature creation supports simple/uniform/road groups; the old river loader branch is not a supported builder feature. | **Mixed/stronger** planning/contract and room tests; invalid persisted templates merit checks. | Good [autobuilder how-to](../Builder%20Guides/Autobuilder_Builder_How_To.md) and [planner/API guide](../Building/Terrain_Planner_and_Engine_API.md). See F07 for the verified legacy-loader recovery. |
| Movement, parties, following, positions and stamina — `Movement`, body/character movement | **Established.** Rich native movement and group behavior; Party exposes some unused proxy-contract stubs. | **Mixed/stronger** movement, posture, stamina and security tests. | [Position states](../World/Position_State_System.md), layer and movement-specific docs; not one consolidated movement guide. **P2:** party/follower cancellation, callbacks and inter-system transitions. |
| Pathfinding, topology and route compilation — construction pathing and spatial services | **Established.** Incremental/live topology and route-aware paths are implemented. | **Stronger** live-mutation and path service tests plus dated acceptance evidence. | Good [pathfinding guide](../World/Pathfinding_System.md). **P2:** large topology mutation/portal invalidation campaigns; avoid replacing this with a second path system. |
| Mounts, riding, stables, hitches and towing — body/commands/vehicle integrations | **Established, with integration debt.** Mount equipment, stables, mixed hitch graph and towing exist; service-level consent/recovery design has unfinished refactoring. | **Mixed/stronger** mounted combat, landing, gear, stable and towing tests. | [Mounted combat](../Combat/Mounted_Combat.md) and [vehicle guide](../World/Vehicle_System.md); mount/stable workflows are spread across sources. **P2:** one builder/player guide and consent/recovery campaign. |
| Vehicles, interiors, routes, services and journeys — `Vehicles` | **Established within V1.** Manual exits, linear RouteCell movement, persistent interiors, services and restart checkpoints exist. Arbitrary 2D/3D navigation is outside V1. | **Stronger** focused tests and [dated live/reboot evidence](../Verification/RouteCell_Vehicle_V1_Acceptance_Evidence.md). The original inspection found less adapter coverage than strategy coverage. | Extensive [system guide](../World/Vehicle_System.md) and [fresh-world runbook](../World/Vehicle_System_Test_Runbook.md). See F10 for the later MySQL adapter and live recovery results. |
| Planes, corporeality, portals and zero gravity — `Planes`, related movement/magic | **Established bounded capabilities.** Visibility, physical state, portal topology and zero-gravity anchors/tethers exist. Collision simulation is outside the stated slice. | **Mixed/stronger** topology and selected security tests; many combinations require integration testing. | Good [planes](../World/Corporeality_and_Planes.md), [zero-gravity](../World/Zero_Gravity_System.md). **P2:** perception/combat/party/item/restart matrix. |
| Time, calendars, astronomy and celestials — `TimeAndDate`, `Celestial` | **Established; explicit civil-time omission.** Custom clocks/calendars and astronomical events are substantial; daylight-saving logic remains TODO. | **Stronger** focused calendrical/celestial tests and authored-celestial receipts. | Good [time/date](../World/Time_And_Date_System.md) and [celestial index](../World/Celestial_System_Overview.md). **P3:** decide whether DST is a supported requirement; F08. |
| Weather, climate and environmental exposure — `Climate`, health/environment integrations | **Established with unusually deliberate simulation verification.** Profiles, forecasting, hazards and exposure have native runtime paths. | **Stronger** dedicated slow climate suite, forecast/hazard tests and environmental verification docs; no new simulation here. | Good [weather](../World/Weather_System.md), [verification](../World/Weather_Verification.md), [exposure](../Environment/Environmental_Exposure_Design.md). **P2:** preserve benchmark-driven climate acceptance and qualify world-specific content. |

### 4. Roleplay presentation, communication and authored stories

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Perception, targeting and output audiences — `PerceptionEngine`, body perception | **Established normal paths; partial legacy contracts.** Visibility/hearing and target routing are extensive; unused generic sensing APIs threw in the reviewed source. | **Mixed/stronger** audio/look/targeting tests; generic API completeness differs from player-command completeness. | Distributed through item, health, world and markup docs. See F07 for the local contract cleanup and F08 for language audience policy. |
| Emotes, descriptions, characteristics and markup — `PerceptionEngine`, `Form` | **Established and recently reviewed/optimised.** Parser, optional targeting, descriptions and substitution machinery exist. | **Stronger** markup/parser tests and [benchmark evidence](../../MudSharp%20Benchmarks/MarkupBenchmarkResults.md), subject to the exact recorded revision. | Good [emote](../Markup/Emote_System.md), [character](../Markup/Character_Description_System.md), [room](../Markup/Room_Description_Markup.md) references. **P2:** mixed audiences and invalid authored content. |
| Languages, accents, speech, signing and radio — `Communication`, output/component integrations | **Established.** Native language/accents and signed language have real runtime and authoring paths. Some presentation policy was hardcoded in the audited source. | **Mixed/stronger** native-language/signing/audio tests; radio/device composition is a separate lifecycle boundary. | Good [languages/accents](../Communication/Native_Languages_and_Accents.md), [signing](../Communication/Sign_Language_System.md). F08 subsequently qualified speech, signing and word masking. |
| Writing, books, literacy and player boards — communication/item/community integrations | **Established basic workflows; uneven qualification.** Persistent written content and boards exist. | **Mixed/thin** for full board posting/edit/delete/permissions/reload lifecycle; `BoardPresentationSecurityTests` covers a narrower concern. | F12 later added a [joined board and helpfile guide](../Builder%20Guides/Boards_and_Helpfiles_Builder_Guide.md) and live verification. |
| Scripted login events and questionnaire content — `RPG/ScriptedEvents`, menus | **Established narrow feature, not a general quest engine.** It presents authored questions and executes related progs in a login/player workflow. | **Thin:** no dedicated scripted-event lifecycle suite located in the reviewed inventory. | F12 later added the [scripted-event guide](../Builder%20Guides/Scripted_Login_Events_Builder_Guide.md). F09 records its operational qualification. |
| Staged performances, rites and audience stage links — `RPG/Performances` | **Developing persisted prototype.** Reusable works, plans, booking, cast/prop/place binding and typed native cues exist. Broad employment-task integration and richer casting policy remain deferred. | **Mixed:** new authoring/booking/action/returns/observation tests and dated rehearsal notes; no new live restart campaign here. | Good [current-state design](Staged_Performances_and_Rites.md), [builder guide](../Builder%20Guides/Staged_Performance_Builder_Guide.md) and seeder guide. **P2:** qualify ordinary-player authority, venue control, interruption/restart and audience visibility. |

### 5. Items, physical interaction and technology

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Item prototypes, components, revisions, skins, groups and templates — `GameItems` | **Established and very broad.** Composition and persistent item lifecycle are core engine strengths. Component completeness is not uniform. | **Stronger** selected registration/exclusivity/ownership/morph/serialization tests; this audit did not inspect all 630 runtime source files in depth. | Good [item overview](../Items/Item_System_Overview.md), runtime, authoring and content workflow set. **P2:** catalogue supported component contracts and verify component clusters, not raw stub counts. |
| Inventory, containers, clothing, connections and manipulation — body/item/command integrations | **Established and recently reviewed.** Physical custody, reach/access, holding/wearing and connection rules are extensively integrated. | **Stronger** focused inventory/manipulation/security tests and [physical-manipulation audit](../Items/Physical_Manipulation_Audit.md). | Good [item runtime model](../Items/Item_System_Runtime_Model.md). **P2:** callbacks, nested custody, offline ownership and cross-plane interactions. |
| Materials, liquids, gases, contamination, food and cooking | **Established.** Constituent mixtures, surfaces, ingestion and crafting/item integrations exist. Stock catalogue coverage is a separate question. | **Mixed/stronger** liquid/surface/food and craft tests; arbitrary authored combinations remain a large state space. | Good item/health/[food guide](../Crafting/Food_and_Cooking_System.md), generated material inventories. **P2:** serialization, quantity conservation and invalid content. |
| Electrical/liquid grids, power distribution and telecom networks — construction grids/components | **Established bounded/legacy implementation.** Membership persistence and power cutout/cutin logic exist; full network physics/topology is not promised. | **Mixed:** `GridSystemTests` covers meaningful producer/component behavior; direct demand-shedding/priority/reconnection tests were not located. | F11 later qualified the allocator and character equipment lifecycle. |
| Electronics, sensors, microcontrollers and access control — components/computers | **Developing to established within the shipped slice.** Service access, signals, automation, credential readers and powered hosts exist. | **Mixed** focused tests plus detailed manual end-to-end scenarios; document existence is not execution evidence. | Good [automation scenarios](../Technology/Automation_End_To_End_Test_Scenarios.md). **P2:** power loss, broken routes, credentials, administrator-vs-player actions and restart. |
| Computers, programs, terminals, storage, mail/FTP/boards and media — `Computers`, components | **Developing; substantial but deliberately bounded.** Persisted programs and built-in applications exist; Messenger is intentionally reserved without an executor. | **Mixed:** workspace, media-app and FTP-backoff tests; broad host/network/process lifecycle remains a review target. | Detailed [computer design](../Technology/Computer_System.md), [media workflows](../Technology/Media_System_Runtime_and_Workflows.md) and scenarios. **P2/P3:** F14, with reserved capabilities clearly labelled. |

### 6. Conflict, health and survival

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Melee, ranged combat, strategies and combat settings — `Combat` | **Established, extensive and actively maintained.** Native strategy/response matrix is broad; defensive throw branches and legacy edge policies deserve targeted review. | **Stronger** simulation, strategy, action-availability, messaging and target-retention tests; not every combination is qualified. | Good [strategy runtime](../Combat/Combat_Strategy_Runtime.md), mounted/ranged/defaults docs. F15 later qualified the planned native responses. Custom strategy combinations remain optional follow-up. |
| Weapons, ammunition, poison, natural attacks and traps — combat/items/`Traps` | **Established scoped features.** Native ranged attacks, generic ammunition damage and trap definitions/activation exist. | **Stronger** natural-ranged, poison and explosive-trap tests plus historical closeout evidence. | Good [natural ranged](../Combat/Natural_Ranged_Attacks_System.md), [trap system](Trap_System.md), firearms and balance docs. **P2:** authored combinations, activation/recovery/restart and NPC selection. |
| Arenas and organised combat — `Arenas` | **Established bounded system.** Scheduling, lifecycle, preparation, observation, finance, betting, ratings and cleanup exist. | **Stronger** dedicated arena tests; no new full live event campaign. | The former Draft plan is consolidated into the [master guide](../Combat/Combat_Arenas_System.md), with current finance/provisioning limits qualified. **P2:** current support/operations guide and restart/refund/inventory campaign; F06. |
| Wounds, damage, healing, infection, physiology and survival — `Health`, body integrations | **Established and deeply integrated.** Strategies, healing, infection, thermal exposure and survival consequences are implemented. | **Stronger** focused health/wound/body tests and damage reports; long elapsed-time/offline scenarios remain useful. | Good [health runtime](../Health/Health_Core_Runtime.md), [damage design](../Health/Damage_System_Design.md), medical and seeder docs. **P2:** balance and interruption/restart qualification; do not infer missing infection from one TODO (F16). |
| Surgery, medicine, drugs, dependence and disfigurement | **Established scope; uneven end-to-end assurance.** Procedures, treatment items, metabolism/dependence and markings are substantial. The survey identified an unused examination proposal, retired in the F07 follow-up. | **Mixed/stronger** drug metadata/runtime/dependence and selected treatment tests; full medical campaigns are not established by those alone. | Good [medical interactions](../Health/Health_Medical_Interactions.md), [drugs](../Drugs/README.md), [disfigurement](../Health/Disfigurement_System_Design.md). The hospital playthrough remains deferred. |

### 7. Society, law and economy

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Clans, ranks, appointments, elections and external control — `Community` | **Established and actively maintained.** Governance and permissions are native systems; organisation-specific policy is configurable. | **Stronger** dedicated election/appointment/recall/address/persistence/security tests. | Good [command/permissions](../Economy/Clan_Command_Surface_and_Permissions.md), [elections/control](../Economy/Clan_Elections_and_External_Control.md). **P2:** complete real governance transitions and offline/restart scenarios. |
| Crime, law, enforcement, custody, trials and sentencing — `RPG/Law`, NPC/commands | **Established.** Arrest/custody, handover, court progression and sentencing paths align with current documentation. No concrete defect established in this pass. | **Stronger** `LegalTrialFlowTests`, `AutomaticSentencingTests`, patrol/docket/handover tests; live case progression unrun. | Good [law runtime](../Economy/Law_System_Runtime.md) and seeder guidance. **P2:** full seeded authority-to-sentence/release campaign. |
| Currency, markets, taxes, shops and trade — `Economy` | **Established.** Native money, market pressures, merchandise, settlement and tax authoring exist. A turnkey world economy is not seeded automatically. | **Stronger** selected purchase, shop, haggle, market and financial-boundary tests; the specific fiscal-close finding was subsequently addressed in F08. | Good [economy runtime](../Economy/Economy_System_Runtime.md), workflows and seeder gaps. See F08 for the one-shop, one-zone cutoff and recovery evidence. |
| Banking, loans, mortgages, pawn and autopay | **Established banking; newer lending extensions need qualification.** Native accounts and optional secured/unsecured lending are implemented at this head. | **Mixed/stronger** dedicated financial tests, with very recent changes; no full loan lifecycle/restart campaign in this audit. | Economy docs and [lending design](../Economy/Lending_System.md) require implementation-vs-proposal status to remain clear. **P2:** default, collateral ownership, interest, precision and restart/retry. |
| Property, rentals/hotels, auctions, estates and probate | **Established, with broad persistence/ownership consequences.** The native features exist and have recent maintenance. | **Mixed/stronger** property/security, auction settlement and estate-focused tests; complete death-to-distribution workflows remain a high-value campaign. | Good economy set and [estate/ownership guide](../Economy/Estate_Probate_and_Item_Ownership.md). **P2:** insolvency, stale owners, duplicated settlement and interrupted transfers. |
| Employment, manager goals, dispatch, worker AI and payroll | **Established runtime.** Host/action/payment matrix, consent, goals, hiring and payroll existed. The baseline kept active-task provenance and grants in memory. | **Mixed/stronger** large functional suite, including an explicit fail-closed grant reload test. It does not prove durable grant continuity. | F03 subsequently established a durable [restart contract](../Economy/Employment_Restart_and_Recovery.md). Autonomous management/QC extensions are separately deferred. |
| Hospitals and institutional services — employment/native health hosts | **Established supported workflows.** Treatment dispatch, rooms, supplies, billing and native medical integration exist. | **Mixed/stronger** billing, room and dispatch tests. The joined live campaign is deferred. | The [hospital builder guide](../Builder%20Guides/Hospital_Builder_Guide.md) covers setup and operation. |

### 8. Work, production and ecology

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Crafting, recipes, tools, analysis and product routing — `Work/Crafts` | **Established and extensible.** Revisioned crafts, input/tool/product factories and analysis exist. An old quality-formula compatibility fallback persists. | **Stronger** input persistence, product routing, tool and analysis tests. | Good [crafting overview](../Crafting/Crafting_System_Overview.md), runtime and builder guides. F08 confirmed quality-formula compatibility. Broader production-chain restart evidence remains separate. |
| Projects, phases, labour, materials and long-running work — `Work/Projects` | **Established.** Personal/local projects, queues, requirements and completion actions exist. Unknown-type factory throws are defensive. | Queue, spatial, labour and worker-AI tests, with footbridge delivery, restart and cancellation recorded in F12. | [Project overview](../Crafting/Projects_System_Overview.md) and [builder workflows](../Builder%20Guides/Projects_System_Builder_Workflows.md). Invalidated materials or rooms and abrupt interruption at payment writes remain separate checks. |
| Agriculture, crops, herds, woodland, apiaries and primary production | **Established scoped runtime; balance/stock qualification varies.** Daily ticks, operations, commodities and organic resource accounting exist. | **Stronger** selected agriculture/native-accounting tests and dated native persistence evidence; no multi-season campaign here. | Good [overview](../Agriculture/Agriculture_System_Overview.md), runtime and builder set. **P2:** seasonal simulation, ownership, ecology and production-chain qualification. |
| Foraging, butchery and renewable-resource harvesting | **Established individual mechanisms.** Integration with fields, native resource stock and authored content varies. | `ForagingRuntimeTests`, `ForageAuditTests`, butchery and native-organic tests. The F12 follow-up records a live woodland lifecycle. | [Foraging guide](../Builder%20Guides/Foraging_and_Renewable_Harvesting_Builder_Guide.md), [Butchering guide](../Crafting/Butchering_System.md) and agriculture, item and seeder notes. |

### 9. Magic and artificial intelligence

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Magic resources, capabilities, generators and native powers — `Magic` | **Established platform; configurable behavior is broader than stock content.** Some metadata has no generic runtime rule; abstract placeholders are not registered features. | **Stronger** focused magic/factory/persistence tests; no all-power live campaign. | Extensive [magic overview](../Magic/Magic_System_Overview.md) and capability/power docs, with specific stale claims (F06). **P2:** current support matrix and authoring examples. |
| Spells, configurable casting, Vancian magic, scrolls and magic items | **Established/developing by slice.** Significant native lifecycle, payment, access and compatibility work exists; optional setting repertoires and balance are separate. | **Mixed/stronger** configurable/Vancian/scroll/owned-object tests and dated acceptance matrices. | Good [configurable casting](../Magic/Configurable_Casting.md), [Vancian runtime](../Magic/Vancian_Magic_Runtime.md), builder/player guides. **P2:** real installed-world cast/payment/save/reload/expiry campaigns on the intended product revision. |
| Environmental magic, gathering and land ecology | **Established scoped implementations.** Land player selection and committed gathering exist; earlier verification notes describe only a predecessor slice. | **Stronger** gathering/land witness/native-accounting tests and dated native evidence. | Good [gathering](../Magic/Magic_Gathering.md), [regional land](../Magic/Regional_Land_Gathering.md), environmental set. **P2:** reconcile historical boundaries (F06); qualify ecological and legal/NPC policy per configured method. |
| Individual NPC AI, group AI, ecology and event hooks — `NPC` | **Established catalogue with legacy exceptions.** Native registries, builders, persistence, pathing and event subscriptions are substantial. `WildAnimalHerdAI` is deprecated for new definitions as of the F08 follow-up. | **Mixed/stronger** selected commandable/sentry/worker/predator/event tests; not every AI type has comparable evidence. | Good [NPC/group runtime](../AI/NPC_AI_and_Group_AI_Runtime.md), predator/monster guides and local authoring instructions. F08 addressed the legacy herd controller's support status. Group behaviour remains a separate acceptance area. |
| AI Storyteller and external text assistance — `NPC/AIStorytellers`, `OpenAI` | **Developing, operationally bounded.** Persisted storytellers, queues, tool loops, memories, pause/cancellation, output limits and game-loop application exist. Provider-backed quality/reliability remain external dependencies. | **Stronger** focused adapter/tool-loop tests; **mixed** external-provider/long-running evidence. | Good [storyteller design](../AI/AI_Storyteller_System.md), implementation plan and [integration guide](../AI/OpenAI_Integration.md). **P2:** controlled provider-backed outage/rate-limit/pause/restart/cost campaign; F09 synchronous tools. |

### 10. Installation, content and companion products

| Area and source ownership | Maturity and completeness | Stability evidence | Documentation and next review |
| --- | --- | --- | --- |
| Database bootstrap, shared foundations and seeder workflow — `DatabaseSeeder`, `SeederFoundations`, `SeederFramework` | **Established.** Dependency/question infrastructure, schema/bootstrap and foundational packages exist. Replay guarantees must remain per package. | **Stronger** dedicated tests; no full fresh-install/rerun matrix here. | Substantial seeder docs and instructions; the older system-gap audit has obsolete product/era descriptions (F06). **P2:** verify maintained baseline and ownership preservation. |
| Optional item catalogue and Primary Production — `ItemSeeder` | **Established product; catalogue acceptance is separate from engine maturity.** Compiled catalogue, manifests and authoring are substantial. | **Mixed/stronger** dedicated product tests; large catalogue size does not prove every item/craft playable. | Extensive catalogue/source/design material, separate solution/workflow. **P2:** functional production chains, stock availability and builder-edit preservation. |
| Optional Armageddon setting and Worldfile installation — `ArmageddonSeeder` | **Release-candidate qualified within a recorded slice.** A substantial setting-specific installer, deliberately outside the generic engine/normal solution graph. | **Mixed** dedicated tests and handoffs; corpus-dependent and live installation paths require their own fixtures. | Extensive dated setting docs, including [RC1 qualification](../Seeding/Armageddon_Release_Candidate_1.0_Qualification_20261113.md) and later startup/prog-consolidation records. Those results belong to their stated candidate revisions, not automatically every later commit. **P2:** use the product's exact acceptance revision and source corpus. |
| Legacy RPI Worldfile Converter | **Partial by declared design.** A conversion tool for already-seeded worlds, not an engine replacement or universal migration. | **Mixed** parser/import fixtures and dedicated suite; import order and target-world assumptions matter. | Dedicated project instructions/mapping docs. **P2:** publish supported import matrix; retain explicit exclusions. |
| Discord bridge and standalone bot — runtime `Discord`, `DiscordBotCore` | **Established scoped integration.** Protocol, authentication, linking and remote/admin operations exist. | **Stronger** protocol/auth/routing tests; one test source file can contain many cases. No live Discord campaign here. | Good [protocol/settings](Discord_Bot_Protocol_and_Settings.md), [remote operations](Discord_Remote_Operations.md). **P2:** live authorization, reconnect, malformed payload and service outage. |
| Web client and WebSocket proxy — `MudClient` | **Established companion deployment.** Proxy, browser client, signed updater and rollback layouts are documented. | **Mixed/stronger** dedicated tests and release gate; F17 added a separate path-filtered PR gate. | Good [deployment guide](../../MudClient/DEPLOYMENT.md). Browser, Telnet, TLS and proxy upgrade qualification is separate from the CI gate. |
| Terrain Planner and engine API — `TerrainPlanner` | **Established companion scope.** Planner contracts, server/client and import/export integrations exist. | **Stronger** dedicated tests in default manifest; actual deployed API/browser workflow unrun. | [Planner/API guide](../Building/Terrain_Planner_and_Engine_API.md), [deployment](../../TerrainPlanner/DEPLOYMENT.md). **P2:** authorization, import compatibility and large plans. |
| Website, documentation publishing and product releases — `FutureMUD.Web`, workflows | **Established infrastructure.** Product manifest, release storage, publishing boundaries and documentation export are explicit. | **Stronger** website tests/security workflow and product release gates; no hosted state verified here. | Good publishing/release docs. **P2:** keep release gates distinct from ordinary runtime tests; audit current deployment separately. |
| Legacy WPF configuration tool | **Legacy; outside this retirement.** The configuration tool still uses .NET Framework 4.8/EF6-era dependencies and needs its own retain/retire decision. The Watcher and Upgrade Service have been removed (F18). | **Thin:** no dedicated current lifecycle suite located; not an active release product. | [Retirement record](Retired_Legacy_Tools.md) distinguishes removed tools from this remaining project. **P2/P3:** assess the configuration tool separately; it was not requested for deletion. |

## Baseline findings and material limitations

These finding titles, priorities and source observations retain the original assessment. The [finding register](#finding-status) gives each finding's current disposition.

### F01 Resolved — Password-change notifications exclude the password

**Classification: confirmed source behavior, high confidence.**

[`LoggedInMenu.CommitPassword`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Menus/LoggedInMenu.cs#L882) saves the new hash/salt, then calls `SendEmail(AccountPasswordChanged, ..., command)` at lines 903–904, passing the confirmation input as a template argument. The stock [`CoreDataSeeder` template](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/DatabaseSeeder/Seeders/CoreDataSeeder/CoreDataSeeder.cs#L427) contains `{2}` in the sentence giving the new password. [`EmailHelper`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Email/EmailHelper.cs#L195) formats those arguments into the message body before queueing it.

This exposes a usable password to the configured mail transport and mailbox. Failed-message storage may also retain that body when enabled. Actual exposure depends on the installed template and enabled transport; custom templates may already omit it, and Debug suppresses delivery. The runtime still supplies the sensitive argument.

**Original closure recommendation:** remove the password from runtime notification inputs and stock templates, with an ownership-safe update path for existing stock templates. Keep a change notification that includes no credential. Verify with a synthetic message and fake transport/failure store; never use a real password. Add a test asserting that notification construction cannot include the replacement password. Both sender and stock template trace to 7 April 2023.

### F02 Accepted — Passwordless Debug support login is intentional

**Classification: accepted product behavior; no fix recommended.**

[`Futuremud.LogIn`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Framework/Futuremud.cs#L238) checks account existence under `#if DEBUG`, while the Release branch additionally verifies the password. This is deliberately used to reproduce player-reported account or character problems in a Debug instance without asking players to disclose passwords. The owner confirms that Debug builds are never included in public releases.

The original audit incorrectly treated this as a defect and recommended changing it. That finding and recommendation are withdrawn. Public-release authentication remains the relevant security boundary for this review.

### F03 P1 — Employment grants and task provenance are runtime-only

**Classification: confirmed persistence limitation and contradictory documentation, high confidence.**

The trace is complete enough to distinguish intended fail-closed behavior from a permission escalation:

1. [`EmploymentActiveTask`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Economy/Employment/EmploymentTaskBoard.cs#L4683) exposes source rule/goal, principals, grant, priority and lifecycle timestamps through `Provenance`.
2. [`SaveActiveTask`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Economy/Employment/EmploymentPersistenceStore.cs#L645) does not write those fields. The [`record model`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudsharpDatabaseLibrary/Models/EmploymentHostState.cs#L311) and active-task mapping in the current snapshot do not provide them.
3. [`ToActiveTask`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Economy/Employment/EmploymentPersistenceStore.cs#L3028) reconstructs without provenance. The loaded-task constructor supplies compatibility HostSystem provenance, zero priority, new timestamps and an empty grant.
4. [`TaskGrantAuthorisesStep`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Economy/Employment/EmploymentTaskBoard.cs#L5045) checks authority, payment source, counterparty and amount limits. Empty compatibility grants fail those checks.
5. Existing [`EmploymentPersistence_LoadedTasksWithoutPersistedGrantFailClosedForFinancialAuthority`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore%20Unit%20Tests/Economy/Employment/UnifiedEmploymentDispatchTests.cs#L6645) deliberately asserts the lost provenance and blocked financial action. This test was inspected, not executed.

The audited [employment roadmap](../Economy/Employment_Roadmap.md) described runtime-only provenance/grants at lines 196–204 and 1600–1611. At the audit baseline, the [2.0 readiness audit](MudSharp_2_0_Release_Readiness_Audit.md) instead called durable provenance/grants complete; that historical overstatement was explicitly corrected during the 16 November documentation review. That narrower code/test contract was authoritative for the audited baseline; PR #871 and the linked current recovery contract supersede it.

**Practical consequence:** a running workflow cannot assume that its task origin, priority, due dates or scoped financial approval survive reload. Financial safety is preserved by refusal, but continuity and audit attribution are reduced. This is not proof that payroll, settled wage ledgers or every employment record is lost; those have separate persistence.

**Original closure recommendation:** agree whether durable grants/provenance are required for the supported restart contract. If yes, implement versioned persistence and round-trip both permitted and denied grants, exact source/priority/timestamps, revocation and old-row compatibility. If runtime-only remains the intended scope, correct readiness wording and clearly expose post-restart blocked-work recovery to builders. Keep the fail-closed regression.

### F04 Resolved — Fatal engine failures return a failure exit status

**Classification: confirmed source behavior, high confidence.**

The Release `Main` catches startup/game-loop exceptions and writes a crash report, then [`finally` calls `Environment.Exit(0)`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Server/Main.cs#L152). Exit zero is also used after normal completion. A supervisor relying on nonzero exit status, such as a failure-only restart policy, may not restart or alert for these crashes. The exact service policy was not inspected or tested.

**Original closure recommendation:** preserve a nonzero fatal exit status and a normal success status, with deliberate service restart policy. Test the published Release executable using an invalid startup configuration or isolated injected failure; assert report creation and process exit code. Do not use a production world to simulate this.

### F05 Resolved — Compatible credential and recovery upgrade

**Classification: confirmed implementation constraints; operational impact needs qualification.**

- [`SecurityUtilities.GetPasswordHash`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/FutureMUDLibrary/Framework/SecurityUtilities.cs#L19) uses one salted SHA-384 operation and decodes the resulting bytes as UTF-8. This is a legacy compatibility representation, not a versioned, deliberately expensive password-storage scheme. [`SecurityUtilitiesTests`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/FutureMUDLibrary%20Unit%20Tests/SecurityUtilitiesTests.cs#L13) explicitly preserves it. A replacement needs a safe migration/rehash-on-login plan.
- Registration enforces eight characters at [`MainMenu.CreateAccountPassword`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Menus/MainMenu.cs#L404); [`EnterNewPassword`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Menus/LoggedInMenu.cs#L874) hashes the supplied value without the same check. Change/recovery can therefore use a weaker policy than registration.
- [`RecoverPasswordSendEmail` and code validation](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Menus/MainMenu.cs#L240) persist a recovery hash but do not record or check expiry in that path; the account model exposes a recovery code without an expiry field. Clearing the code on successful validation has no explicit `SaveChanges` in that method. Completing a password change rotates the salt, so this is not a claim that the same code remains usable after a successful password replacement.
- Main-menu login/recovery paths do not show a per-account attempt budget or recovery-email cooldown. TCP connection/flood limits are a different protection. Logged-in old-password verification has a three-attempt disconnect and an older TODO about a ban; that is not a complete cross-session/account policy.

**Original closure recommendation:** define one supported credential/recovery contract, covering secure hashing migration, consistent strength validation, expiring single-use recovery, throttling and generic responses. Verify state transitions with isolated storage and fake email, including disconnect before completion and concurrent attempts. Retain existing-hash compatibility until migration is intentional. This audit does not certify the rest of authentication or claim an external exploit was reproduced.

### F06 P2 — Historical and current documentation are difficult to distinguish

**Classification: confirmed documentation drift.**

| Source text | Evidence at review | Original documentation action |
| --- | --- | --- |
| [Native Organic Yields Verification](../Magic/Native_Organic_Yields_Verification.md#L83) says Land command is not implemented “by this PR.” | [`MagicModule.Gathering`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Commands/Modules/MagicModule.Gathering.cs#L18) offers the player workflow; [`MagicGatheringService.Land`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Magic/Gathering/MagicGatheringService.Land.cs#L122) implements the commit. | Preserve the historical receipt, but add a prominent current-successor link. Do not report Land gathering as absent. |
| [Capabilities/resources guide](../Magic/Magic_System_Capabilities_Resources_and_Generators.md#L148) cites a prompt-support TODO as current status. | [`Character` prompt construction](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Character/Character.cs#L3104) checks `IncludeMagic` and `ShowMagicResourcesInPrompt`; both classic/full prompt paths exist. | Correct the current guide and remove/update the stale source TODO. |
| Employment roadmap and release-readiness audit disagree about durable grants. | At the audit baseline, F03 identified runtime-only grants and an intentional fail-closed reload test; PR #871 subsequently implemented durable approvals. | Publish one supported restart contract and mark historical completion claims precisely. |
| The retired arena implementation plan said Draft for implementation handoff. | The [arena master guide](../Combat/Combat_Arenas_System.md) now owns the implemented lifecycle and explicit finance/provisioning limits. | Completed plan consolidated on 16 November; retain live restart/refund/inventory qualification as separate work. |
| [DatabaseSeeder system-gap audit](../Seeding/DatabaseSeeder_System_Gap_Audit.md#L25) lists ItemSeeder under DatabaseSeeder and says later eras are unavailable/no-op. | ItemSeeder is now a separate optional product with a compiled catalogue and later-era source. | Mark the old audit's revision and route current readers to the standalone product docs. Do not use it as the current installer roster. |

Documentation is plentiful: 529 tracked Markdown files were found under `Design Documents` before this report. The problem is often status drift and navigation, rather than complete absence. Historical test totals and one-worktree acceptance receipts should not be promoted into current whole-engine assurances.

### F07 P2/P3 — Genuine throwing placeholders mostly belong to dormant contracts

**Classification: confirmed incomplete code, with limited or no established gameplay reachability.**

| Path | Finding and reachability | Disposition |
| --- | --- | --- |
| [`BodyPerception.CanSense`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Body/Implementations/BodyPerception.cs#L77), delegated by `Character.CanSense` | Unconditionally throws. Full source search found declarations/implementations/delegation, but no normal caller. | Incomplete shared API, not a demonstrated broken player sensing command. Implement, deprecate or narrow the contract before new consumers use it. |
| [`Body.Listening`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Body/Implementations/Body.cs#L199), [`ReportCondition`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Body/Implementations/Body.cs#L478) | Throwing members with no current consumers located. | Legacy contract audit; avoid treating the whole perception/health system as unfinished. |
| [`MedicalExaminationProposal`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Health/MedicalExaminationProposal.cs#L85) | Reject/Expire throw, but the class has no construction/registration references. Active medical consent uses other proposal paths. | Orphaned code; retire or integrate deliberately. Not an active surgery rejection bug. |
| [`AutobuilderAreaTerrainRectangleRandomFeatures`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Construction/Autobuilder/Areas/AutobuilderAreaTerrainRectangleRandomFeatures.cs#L64) | XML type `river` throws. Current builder creation supports simple/uniform/road; no river implementation was found. | Improve unsupported/legacy XML diagnostics or remove placeholder support. Not a builder-accessible river generator. |
| `MagicalMeleeAttackPower`, unknown-type project/factory branches | Abstract/nonregistered support base or defensive rejection of invalid persisted types. | Do not count these automatically as missing shipped features. |

### F08 P2/P3 — Older behavior deserves review even when the file was touched recently

**Classification: line-history evidence plus targeted review risks.**

The dated queue below records the actual evidence. Its strongest review concerns are legacy account-policy behavior and legacy AI decision branches; accepted Debug support login is excluded. Time-zone daylight saving, non-language audience presentation, word-mask configuration and the craft quality fallback need product decisions or compatibility review; they are not automatically active defects.

[`WildAnimalHerdAI`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/NPC/AI/WildAnimalHerdAI.cs#L1354) still has TODO/no-op priority handling for Posture/Fight/Flee in the inspected branch. Local AI instructions call this controller advanced/legacy and not normally builder-creatable, while broader historical documentation describes builder support differently. Resolve registration/support status before investing in repairs. Do not infer that all current group/predator AI lacks fighting or fleeing.

### F09 P2 — Synchronous world callbacks and progs remain an operational risk boundary

**Classification: confirmed architecture, workload-dependent risk.**

[`Scheduler.CheckSchedules`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Framework/Scheduling/Scheduler.cs#L78) bounds callback count, not individual callback time, and rethrows callback exceptions. Main-loop saves, clocks, effects and storyteller tools execute within the world loop. [`ForLoop` compilation](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/FutureProg/Statements/ForLoop.cs#L111) leaves standard FutureProg repetition uncapped by its optional iteration limit; other compilation contexts use 10,000. While loops and recursion have their own guards. There is no evidence here of a common elapsed-time budget that preempts arbitrary synchronous work.

This design preserves serial world consistency. It also means a sufficiently costly trusted script/callback can stall the world, and a thrown scheduler callback can reach the process-level failure boundary. Network cancellation cannot interrupt a synchronous storyteller tool already executing.

**Original closure recommendation:** document supported execution budgets, profile representative authored worlds and add deterministic failure/slow-work scenarios. Consider cooperative budget checks where needed, with an explicit transaction/interruption policy; casually moving world mutations to background threads would introduce different correctness problems.

### F10 P2 — Vehicle recovery has real implementation and historical evidence, but uneven adapter-level regression coverage

**Classification: verification gap, not missing restart support.**

[`VehicleRouteMotionPersistence`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Vehicles/VehicleRouteMotionPersistence.cs#L319) freezes interrupted motion at durable checkpoints. At the original audit baseline, several strategy tests substituted `IVehicleRouteMotionPersistence`, and the reviewed inventory lacked a direct automated test of `FreezeInterruptedVehicleMotions`. The [V1 acceptance record](../Verification/RouteCell_Vehicle_V1_Acceptance_Evidence.md) retains the earlier train, platform and wagon results.

**Original closure recommendation:** targeted real-provider tests for interruption, checkpoint loading, idempotent freeze/resume, occupied interiors, and route/topology changes. Keep existing historical evidence and state its revision. Arbitrary coordinate travel, collision, fares/reservations and richer dispatch/signalling are declared V1 exclusions, not hidden implementation failures.

### F11 P2 — Grid allocation and connector policy have weaker focused assurance

**Original classification: test and contract gap.**

At the original audit baseline, [`GridSystemTests`](../../MudSharpCore%20Unit%20Tests/GridSystemTests.cs) covered producer and component drawdown. The reviewed inventory lacked direct grid shedding and reconnection cases. The implementation review found that a large spike could cut every load and report success, and that endpoints waiting on power could report zero demand to the allocator. The [new grid allocation regressions](../../MudSharpCore%20Unit%20Tests/Construction/Grids/ElectricalGridAllocationTests.cs) exercise those cases directly. Socket and outlet receiver hooks stay permissive for ordinary attachments, with manipulation access and compatible free ports checked at connection time.

**Original closure recommendation:** test multiple producers/consumers, equal/unequal draw, failed load, late membership, power loss/reconnection and deletion. State whether generic permission hooks are intentionally permissive or incomplete authoring policy. This is a bounded legacy network model; do not grade it against an unapproved electrical-physics redesign.

### F12 P2 — Several established systems lack an easy current builder/runtime entry point

**Classification: documentation and integration assurance gaps.**

The baseline review found that builders needed to reconstruct workflows from command help, seeded examples and separate runtime guides. It prioritised checks, merits and flaws, skills and knowledge acquisition, scripted events, boards and helpfiles, renewable yields, mounts and stable custody, funded projects, and hospitals. The completed walkthroughs and their scope are recorded in the [builder and player evidence](#builder-and-player-workflows).

### F13 P3 — Flood state is not implemented by authored terrain layers

**Classification: explicit omission/product boundary.**

[`Room`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Construction/Room.cs#L301) still marks room flooding effects TODO in swimming/underwater-layer calculations. Water traversal currently derives from authored layers in those paths. Weather, surface liquids and immersion-related mechanics elsewhere do not by themselves supply a persistent dynamic flood-state system.

**Original closure recommendation:** document this limit. Add flooding only if required by the intended simulation scope, with water level, exits, items, occupants, save/reload and recession semantics. Do not list it as already provided by weather support.

### F14 P3 — Reserved computer applications must remain visibly reserved

**Classification: intentional incomplete capability, already documented.**

[`ComputerBuiltInApplications`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Computers/ComputerBuiltInApplications.cs#L27) contains Messenger. [`ComputerBuiltInApplicationExecutors`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Computers/ComputerBuiltInApplicationExecutors.cs#L37) returns “not implemented yet” when no executor exists; service discovery filters through `IsImplemented`. The [computer design](../Technology/Computer_System.md) explicitly marks Messenger reserved at several points.

This is not an undocumented broken shipped service. Review whether local application lists distinguish reserved entries from runnable apps, then either label/hide the reservation or implement it when desired. Do not infer that working Mail, Boards, FTP or media applications are missing.

### F15 P2 — Combat response assertions warrant a defined extension contract

**Classification: latent edge/extension risk, not a reproduced native combat crash.**

[`ChangePositionMove`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Combat/Moves/ChangePositionMove.cs#L46), [`BreakClinchMove`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Combat/Moves/BreakClinchMove.cs#L96) and parts of [`ClinchStrategy`](../../MudSharpCore/Combat/Strategies/ClinchStrategy.cs) throw for unsupported responses/targets. Deeper tracing found normal native strategy response paths that avoid the first two fallthroughs: movement responses fall through to null, while break-clinch has a specific supported response. Clinch's non-character target case remains a targeted edge question.

**Original closure recommendation:** enumerate registered move/response/strategy pairings and define extension behavior for unsupported responses. Add behavioral matrix tests around viable supported combinations, callback target invalidation and non-character targets. Avoid treating every `NotImplementedException` as a reachable combat feature gap.

### F16 P3 — Wound infection TODO is a balance note, not an absent infection system

**Classification: ruled-out functional-gap candidate.**

[`SimpleOrganicWound.HealingTick`](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharpCore/Health/Wounds/SimpleOrganicWound.cs#L1763) runs infection checks before the later trauma-controlled auto-closure branch with its TODO. Infection calculation already uses configured bleeding/trauma-controlled multipliers, terrain, damage, severity, treatment and resistance. The remaining note around line 2155 concerns an extra penalty or balance decision for that closure path.

Only revisit it with a health-balance requirement and simulation evidence. Do not implement a duplicate infection mechanism based on the comment.

### F17 P2 — Web client tests are missing from ordinary default PR coverage

**Classification: confirmed CI-selection gap at this snapshot.**

[`scripts/unit-test-projects.txt`](../../scripts/unit-test-projects.txt) includes ten projects, including TerrainPlanner and TestReporting, but omits `MudClient/MudClientTests`. The client tests are selected by the [product publishing workflow](../../.github/workflows/publish-products.yml#L159), which runs for product tags/manual publication rather than ordinary PRs. No separate client PR test workflow was located.

**Original closure recommendation:** add a path-filtered client/proxy CI job or explicitly include the suite in an appropriate PR gate, preserving the separate deployment/package tests. The mere presence of `coverlet.collector` in a project does not establish that coverage is collected by the ordinary workflow.

### F18 Resolved — Obsolete service projects retired

**Classification: resolved by owner-requested source retirement on 15 November 2026.**

`MudSharp Watcher` and `FutureMUD Upgrade Service` are obsolete. Their 23 tracked files, solution project/configuration entries and local generated build output are removed. The FutureProg guide no longer recommends the Watcher. See the [retirement record](Retired_Legacy_Tools.md).

The original evidence remains historical:

- The [Watcher implementation at the audited revision](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/MudSharp%20Watcher/UpdateChecker.cs#L84) downloaded an HTTP archive without authenticity verification in that path.
- The [Upgrade Service implementation at the audited revision](https://github.com/FutureMUD/FutureMUD/blob/b32228996a95b745a6ad02298d582347b788ce7e/FutureMUD%20Upgrade%20Service/Controllers/FileController.cs#L77) contained a placeholder checksum and prototype upload/storage behavior.

Neither project is a maintained release product. Removing them resolves the review's conditional recommendation for their source; it does not uninstall any external copies. The current signed web-client updater and authenticated website publishing implementation are separate and remain in place.

Obsolete terrain-tool build remnants, saved local settings and the archived desktop Terrain Planner Tool migration project are also removed with explicit owner approval. The maintained `TerrainPlanner/` product and DatabaseSeeder terrain seeding remain unchanged. Historical release-backfill mappings continue to target their pinned original source revisions. The WPF configuration tool is a separate legacy project and remains outside this deletion scope.

## Historical review queue

This table records the line-history investigation. Its entries include resolved issues and accepted behaviour. The [finding register](#finding-status) identifies current work.

“Last touched” and “last behavior review” answer different questions. The source census found **no runtime C# file whose latest path-level modification was older than two years**, but this is dominated by sweeping work: 1,124 of the 3,580 runtime C# files have latest modification `c3bf6a6a9` (19 July 2026, regenerate seeded data/remove obsolete content). Hundreds more have Room/checkpoint terminology changes as their latest touch. Representative diffs remove usings or change terminology without completing old behavior.

The following line-level evidence is more useful. Dates are the oldest surviving relevant lines/changes in available history, not a claim that no adjacent code has changed. Several lines reach the repository's 7 April 2023 import; development may predate it.

| Feature/branch | History evidence | Reason flagged at the baseline |
| --- | --- | --- |
| Debug support login | Passwordless Debug branch originates in `0790ea9cac`, 2023-04-07; Release performs password verification. | Deliberate accepted support behavior, not an aging-code defect (F02). |
| Plaintext password notification | `LoggedInMenu.cs:903–904` and stock template `CoreDataSeeder.cs:427–433` trace to `0790ea9cac`, 2023-04-07. | Active legacy security policy (F01). |
| Generic `Body.CanSense` | `git blame -w -L 77,81 MudSharpCore/Body/Implementations/BodyPerception.cs`: 2023-04-07. | Incomplete unused contract; new consumers can expose it. |
| `MedicalExaminationProposal` Reject/Expire | Throwing methods date to 2023-04-07; July 2026 diff removed usings. | Orphaned code/support-status decision, not active medical failure. |
| Wild-animal herd priority branches | `git blame -w -L 1380,1392 MudSharpCore/NPC/AI/WildAnimalHerdAI.cs`: Posture/Fight/Flee TODO/no-op branch from 2023-04-07. | Real old incomplete branch in a legacy controller; reconcile registration/docs. |
| Combat position response behavior | `git blame -w -L 24,47 MudSharpCore/Combat/Moves/ChangePositionMove.cs`: 2023-04-07; later callback revalidation exists. | Test extension/fallback response contract, without labelling the entire combat subsystem dormant. |
| Autobuilder river XML placeholder | `git log -S 'case "river"' -- ...RandomFeatures.cs` and blame: 2023-04-07. No current river creation path found. | Invalid/legacy persisted-template hazard (F07). |
| Daylight-saving adjustment | `FutureMUDLibrary/TimeAndDate/MudTimeZone.cs:284` TODO dates to 2023-04-07 despite later edits. | Genuine omitted capability if real-world civil DST is required. |
| Non-language audience speech and word-mask configuration | `LanguageOutput.cs:52,130` and `WordMaskScrambler.cs:8` retain 2023 TODO/policy. | Defined fallback exists, but authored policy/configuration remains unresolved. |
| Tax core | Much of `SalesTaxBase.cs:65–90` dates to 2023; targeted tax changes exist in November 2024 (`9bf3db856`). July 2026 touch is not a full tax review. | Cross-calendar periods, rounding, taxable base and settlement tests. Do not describe all economy code as untouched. |
| Craft quality-formula fallback | `Craft.cs` load/clone code is largely 2023; fallback added 2024-08-12 (`09537c2390`) remains marked temporary. | Determine whether old rows still need it and whether diagnostics are adequate. |
| Watcher archive download/extraction | Key `UpdateChecker.cs:84–99` behavior from `f5203d9d6f`, 2023-05-06; latest project changes are library maintenance. | Old trust/compatibility path (F18). |
| Upgrade Service checksum | `FileController.cs:77–82` placeholder from `f5203d9d6f`, 2023-05-06, despite later dependency changes. | Scaffold still incomplete; determine ownership/use. |

The two removed service entries above are retained as historical evidence and are resolved by F18. This queue deliberately does not label recently developed banking/lending, auctions, employment hiring, clan governance, configurable/Vancian magic, Room/layer integration or weather as abandoned. Their older subpaths may still deserve review.

## Census and assurance appendix

### Source size and unfinished markers

The tracked-source census found **3,580 C# files / 1,035,180 physical lines** under `MudSharpCore` and **1,314 C# files** under `FutureMUDLibrary`. Core contains **114 lexical matches for `throw new NotImplementedException(`** and **295 TODO/FIXME/HACK tokens**. These are search counts, not parsed reachable defects; comments/strings can affect lexical counts. The deeper examples above show why these totals must not become a completion percentage.

Selected runtime directories illustrate breadth and concentration:

| Runtime folder | C# files | Physical lines | Lexical unimplemented throws | TODO/FIXME/HACK tokens |
| --- | ---: | ---: | ---: | ---: |
| GameItems | 630 | 171,191 | 27 | 76 |
| Commands | 148 | 170,659 | 1 | 28 |
| Magic | 417 | 83,280 | 2 | 1 |
| Economy | 140 | 73,379 | 0 | 3 |
| FutureProg | 452 | 58,446 | 0 | 2 |
| NPC | 89 | 44,524 | 0 | 16 |
| Combat | 218 | 42,465 | 31 | 26 |
| Effects | 415 | 42,260 | 0 | 9 |
| Body | 148 | 36,840 | 15 | 32 |
| RPG | 146 | 37,859 | 2 | 16 |
| Work | 87 | 31,367 | 5 | 1 |
| Character | 65 | 31,306 | 1 | 28 |
| Construction | 93 | 29,276 | 7 | 5 |
| Health | 79 | 27,640 | 4 | 25 |
| Framework | 58 | 20,970 | 5 | 7 |
| CharacterCreation | 60 | 20,807 | 2 | 8 |
| Vehicles | 30 | 20,519 | 0 | 0 |
| Computers | 31 | 14,824 | 0 | 0 |

Counts are a workload map. Computers has no lexical TODOs in its own folder but still intentionally reserves an app; Combat has many throws but several are defensive response assertions. Zero markers is not completeness.

The companion [census JSON](Engine_Maturity_Census_20261114.json) records folder counts, raw newest dates, marker definitions and test-source inventory. Generated migration backup/helper projects, local `bin`/`obj`, vendored packages and scratch prototypes are excluded from engine maturity inference. Persistence migration files and catalogue-generated source are not comparable measures of gameplay implementation size.

### Test and workflow evidence

The default manifest contains ten test projects: library, expression, database seeder, runtime, persistence, Discord, converter, website, TerrainPlanner and TestReporting. ItemSeeder and ArmageddonSeeder have separate product workflows; climate has its dedicated weekly/manual workflow; extended integration/benchmark execution is manual. The default gate excludes extended categories. At the baseline, MudClient had release-test selection only. The separate path-filtered PR gate added by F17 is recorded in the [CI evidence](#client-ci-and-retired-tools).

There are 755 tracked C# source files under `MudSharpCore Unit Tests`, 96 under library tests, 45 under persistence tests, 103 under DatabaseSeeder tests, 46 under ItemSeeder tests and 129 under ArmageddonSeeder tests. These totals include fixtures/helpers/partials and must not be reported as test cases, coverage, passing results or equal subsystem assurance.

The [test-quality document](Unit_Test_Suite_Quality_and_Maintenance.md) explicitly records source-coupled-test debt and dated suite totals. The [unit workflow](../../.github/workflows/unit-tests.yml) defines Windows/Linux gates; it does not demonstrate current results without inspecting/running them. No new line/branch coverage or mutation analysis was collected here.

### Reproduction method

1. Record `git rev-parse HEAD` and `git status --short` before review.
2. Use `git ls-files` for tracked source/doc/test inventories. Exclude `bin`, `obj`, `MigrationBackup` and `MigrationModels` from implementation comparisons.
3. Count physical lines with `splitlines()` and lexical markers with `\bthrow\s+new\s+NotImplementedException\s*\(` and `\b(?:TODO|FIXME|HACK)\b`.
4. Collect newest path touches from `git log --format=... --name-only --diff-filter=AM --no-renames` at the audited HEAD. Treat renames/merge simplification and missing history cautiously.
5. Inspect representative commits and use `git blame -w`, `git log -S` and whitespace-insensitive diffs to distinguish old behavior from cleanup/terminology churn.
6. Trace candidate findings through command/caller, implementation, registry, storage model/load/save, tests and current-vs-historical documentation. Downgrade orphaned and defensive code appropriately.
