# FutureMUD test audit, 26 December 2026

The baseline was the freshly fetched master merge of #1000, `adc2bb83d16f659907cfe31da5d6aaa03fbd8232`. The measured revision is `a393c3c8e`. The evidence files are a snapshot for [PR #1004](https://github.com/FutureMUD/FutureMUD/pull/1004).

## Comparison

| Measurement | Before | After |
| --- | ---: | ---: |
| Serial round median | 20m34.54s | 19m58.52s |
| Total over ten rounds | 12,584.24s | 12,450.83s |
| .NET passed per round | 15,579 | 15,313 |
| .NET failed per round | 17 | 0 |
| .NET skipped per round | 133 | 131 |
| Python passed per round | 28 | 31 |
| Python errors per round | 3 | 0 |
| Timed cases per round including skips | 15,760 | 15,475 |

Median local wall time fell by 36.02s (2.9%). Total elapsed time fell by 133.41s (1.1%). The final first round took 1,523.89s including 168.8s for the initial shared-library build. Both series include the first round. Build and machine variance matter at this scale.

| Stage median in seconds | Before | After |
| --- | ---: | ---: |
| Broad extended | 219.28 | 217.13 |
| Item Seeder | 127.57 | 127.63 |
| Armageddon Seeder | 631.31 | 625.99 |
| Climate restore | 1.40 | 1.75 |
| Climate | 232.49 | 208.46 |
| MudClient | 4.78 | 4.71 |
| In-place updates | 12.09 | 11.93 |
| Build architecture | 3.17 | 3.18 |
| Python discovery | 0.66 | 0.15 |

Stage medians need not sum to the median round. All 90 final stages exited successfully. Within each series, .NET class, method, display name, outcome and multiplicity matched across all ten rounds. Python counts and failure names were stable. No confirmed flakes or runner failures appeared in either series. Ten repetitions cannot rule out rare races. The skipped cases do not count as passes.

The overall inventory fell from 15,790 to 15,505 cases including supplemental checks. We deleted 119 methods covering 145 cases and removed eight no-op rows from another test. Other changes include smaller parameter sets, consolidations and new coverage. Two previously skipped cases now execute with synthetic inputs.

## Coverage decisions

We reviewed the test bodies, helpers and inputs in batches, including skipped and parameterized cases. The inventory combines the baseline native results, source declarations, Python tests and three Release-only engine cases. Source reconciliation found 10,139 methods covering 15,790 cases. The final source has 10,011 methods. A combined method can still run every original scenario.

| Baseline methods | Keep | Trim or replace | Delete |
| --- | ---: | ---: | ---: |
| All | 9,059 | 961 | 119 |
| Initially kept despite a trim recommendation | 81 | 222 | 0 |
| Initially kept despite a delete recommendation | 5 | 7 | 5 |

All 320 disputed methods (650 cases) received a second review. The earlier decision was frozen before reconsideration. We compared each proposal with the checks it would leave, including other tests of the same paths. [The decision record](overrides.tsv) lists the proposal and the loss or replacement individually. For example, a supplied timeout in 924 cannot detect a wrong default in 946. Direction and twilight in 2908 cannot detect incorrect irradiance. We kept the numerical regression vectors. For 3462, the cause of refusal and preservation of opening reserves matter across all 13 property scenarios. The full wording does not. For 7914, five concrete resolutions now check typed results and identities. The rest of the type sweep detects unsupported dispatch or silent failure. It cannot prove every lookup succeeds. For 8561, a seated caster exercises the configured restriction alongside the separate standing and missing-position cases.

The cuts remove type reflection, obsolete syntax checks, duplicate bodies, counts and literal catalogue values. The replacements use controlled inputs, relationships, pre/post identities, actual command outcomes and persistence. A quantity or literal can still express a financial invariant, an input to a parser, a compatibility rule or the boundary of an algorithm. Several structural tests remain where a helper test would leave callers unguarded. They establish wiring only. Deleted source checks for board title colour, attachment dispatch and aim cleanup did not establish runtime behavior. The audit makes no claim of end-to-end coverage there.

### Reading the evidence

* [Methods](methods.tsv) assigns every original declaration an ID, file, baseline line, number of cases, action and rationale. A good-test fix marks an observed product regression. A blank fix makes no historical claim.
* [Cases](cases.tsv) identifies each baseline row by method ID, ordinal and the first 16 hex digits of SHA-256 over its UTF-8 test display name. Names are hashed to avoid publishing fixture data. Same name records identity, not identical assertions. Reworked rows refer to changed parameter sets. Eight explicit-null rows previously exited without checking anything. [Replacements](replacements.tsv) maps renamed and consolidated tests to original IDs or explains new coverage.
* [Local failure analysis](history.tsv) records distinct reported names and partial names, with the first observed date. [Hosted evidence](hosted.tsv) lists Actions runs. Count distinct run IDs because one mixed run has two findings. [Timings](timing.tsv) contains each stage in elapsed seconds. Raw local logs, test output and session identifiers stay private.

## Regression history

The observation window covers the 30 days ending 26 December 2026 at 13:46 UTC. We inspected FutureMUD failure output from 1,894 relevant local sessions. A name match alone did not qualify. Of 350 distinct markers, 52 mapped to demonstrated product failures and corresponding fixes, 56 to fixtures, 6 to stale expectations, 5 to infrastructure, 25 to truncated evidence and 206 remained unresolved. These are markers, not independent incidents. Two forms of the thermal recovery name identify the same test. Together with the hosted inventory failure this gives **52 distinct good tests**. None was deleted. The two trims retain the influence tie and tick-size comparison (1311) and compare the actual saved election IDs across both load orders and vacancy modes (3613). The movement cancellation and arrival cases (6738) were also rerun individually in the focused suite.

The hosted PR sample covers 365 workflow runs on 98 heads. Excluding 28 cancellations, 26 of 337 failed (7.7%) on 16 heads. The 73 Website Security runs passed. Among test workflows the rate was 26 of 264 (9.8%).

* **25 of 337 (7.4%) were avoidable, reproducible noise.** Twelve runs froze catalogue totals and twelve omitted charge colocation. The repairs are in `07b0ac238`. The remaining replacement-cost fixture needed an exact weighed quote, corrected in `2587f81f7`.
* The [mixed run](https://github.com/FutureMUD/FutureMUD/actions/runs/46999840202) caught the missing StaffMapSpan inventory entry on Windows, fixed in `994e96ffa`. Linux saw an unexpected file-not-found exception in concurrent uploads. Its cause remains unresolved. Neither the Linux result nor the fixture failures establish a random flake. No runner-only failure was confirmed among the 26.
* One PR cannot establish a new 30-day failure rate. The history labels describe the available evidence. A truncated trace or an unresolved report does not demonstrate a pass.

## CI wall time

Use workflow creation to final completion including queue time. Across 71 successful PR heads with Unit Tests, Item Seeder Tests and Armageddon Seeder Tests, the median span of all three was 35m17s. On #1000 it was [40m57s](https://github.com/FutureMUD/FutureMUD/actions/runs/51950803507). The corresponding master push took [35m43s](https://github.com/FutureMUD/FutureMUD/actions/runs/51955653006). The last Linux job spent 848s building Debug and 867s building Release before 386s of tests. The seeder workflows now run Release builds concurrently with Debug and tests on both operating systems. Four additional jobs incur checkout and restore overhead. Both configurations still build with serial MSBuild. Test selection, failure gates and report uploads remain in place.

On revision a393c3c8e, [Unit Tests](https://github.com/FutureMUD/FutureMUD/actions/runs/52026294948) took 21m18s, [Item Seeder](https://github.com/FutureMUD/FutureMUD/actions/runs/52026294931) 16m53s and [Armageddon Seeder](https://github.com/FutureMUD/FutureMUD/actions/runs/52026294961) 26m17s. [MudClient](https://github.com/FutureMUD/FutureMUD/actions/runs/52026294930) and [Website Security](https://github.com/FutureMUD/FutureMUD/actions/runs/52026294914) also passed. The overall span was 26m17s, 9 minutes (25.5%) below the historical PR median and 14m40s below #1000's PR. Windows Armageddon Debug and tests finished last. These are elapsed observations on shared runners. They do not establish an equivalent reduction in billed runner minutes.

## Reproduction

On Windows with SDK 11.0.101 each timed series used ten rounds with the same commands in order. Each direct test invocation wrote its own TRX and each reporting command had a separate results directory. Elapsed time includes restore, build and runner startup. The baseline started in a fresh checkout. Later runs reused build outputs. The native reporter schedules multiple hosts after serial builds. Summing their individual case durations would overstate wall time.

```powershell
./scripts/test-unit.ps1 -IncludeExtended -OutputMode Json
dotnet test "ItemSeeder Unit Tests/ItemSeeder Unit Tests.csproj" -c Debug -m:1 -p:IncludeExtendedTests=true -p:RestoreBuildInParallel=false
dotnet test "ArmageddonSeeder Unit Tests/ArmageddonSeeder Unit Tests.csproj" -c Debug -m:1 -p:IncludeExtendedTests=true -p:RestoreBuildInParallel=false
dotnet restore "MudSharpCore Climate Tests/MudSharpCore Climate Tests.csproj" -m:1 -p:RestoreBuildInParallel=false -p:NuGetAudit=false
./scripts/test-unit-climate.ps1 -OutputMode Json
dotnet test MudClient/MudClientTests/MudClientTests.csproj -c Release -m:1 -p:RestoreBuildInParallel=false
python scripts/test-in-place-updates.py
python scripts/test-build-architecture.py
python -B -m unittest discover -s scripts/tests
```

Separately ran the Release engine process tests, Python discovery in the authored sky, Fury Calm and prepared seeder harness directories, and the embedded prepared campaign tests. Those 3 .NET and 27 Python cases are in the inventory and outside the timed loop. The suite used no live game database. Missing private data and other skipped prerequisites are outside the passing evidence.

The baseline's 17 .NET failures repeated every round. Two psionics fixtures confused school and capability names. Fourteen Armageddon cases relied on an old prefix and another retired its reserve before any spell could commit. Resolve by ownership and school IDs and exercise loss both before and during the batch. Three Python checks used outdated outfit inputs. Exercise the renderer directly and prevent the legacy generator from overwriting the maintained selection view. The strengthened magic round trip also exposed a missing Mind Say skill difficulty in saved XML, now preserved.

Intermediate development runs are separate from the comparison. An earlier ten-round variant took 12,985.9s. A later superseded build completed one 1,708.8s round before the next round was stopped for the second review. Focused development runs caught fixture and harness mistakes. Corrected checks were rerun. The timing table includes every complete round from the two stated revisions.
