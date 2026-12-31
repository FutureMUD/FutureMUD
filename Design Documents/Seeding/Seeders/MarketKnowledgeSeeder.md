# MarketKnowledgeSeeder

## Purpose

The optional **Market Knowledge** package enables scouting, market outlook and commercial discovery. Install Commercial Appraisal first so its `AppraiseCommandSkill` binding identifies an existing character skill. The Core account and AlwaysTrue and AlwaysFalse progs are required.

## Installed content

The package creates missing Market Appraisal and Market Outlook checks with Standard templates, no branching and no trait improvement. Existing checks are preserved. The trained check fails when its required trait is missing. The outlook check permits a reader with a valid survey to understand conditions, population stress and category prices.

The private **Scout a market** personal project has one mandatory endless labour with a MarketScouting impact. It is hidden from ordinary project listings and may be initiated through the market scouting command. Its labour uses the configured Appraisal skill. The project ID is saved in `MarketScoutingProjectId`.

Installation enables `MarketKnowledgeEnabled`. It supplies `MarketKnowledgeDecayStagesPerDay` at 1 and an empty `MarketKnowledgeRules` definition when those settings are missing. Builders must enable individual markets and configure public commercial sites before remote discovery is available. No character receives a skill grant.

When unambiguous stock A4 paper and a writing implement are available, the package creates a non-stackable market report prototype and the **Market Report** recipe. The recipe consumes blank paper and uses a writing tool. It requires a market argument and a successful trained assessment through the report product. Begin it with `craft begin "market report" for Hillford`. If the stock catalogue has a pencil component but no pencil prototype, the package can create a writing pencil from a wood material.

## Reruns

The installation marker preserves builder-owned settings, checks, projects and recipes on later runs. When paper and a writing implement are installed later, rerunning the package can add the missing report recipe. Conflicting names are preserved for manual review. An invalid configured project ID or a conflicting scouting project name stops installation before any changes.

The Debug foundation profiles select this package after Commercial Appraisal. The Armageddon profiles inherit that foundation inventory.
