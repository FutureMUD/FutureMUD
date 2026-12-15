# TimeSeeder

## Start here to add content

Edit [TimeSeeder.Calendars.cs](../../../DatabaseSeeder/Seeders/TimeSeeder/TimeSeeder.Calendars.cs): **SetupGregorian or the owning calendar-family builder**. This is an authored C# seam unless the data-source section below identifies linked/embedded inputs or generated outputs. Do not edit emitted database rows or exported inventories as a substitute for the source definition.

## Purpose, operator choices and prerequisites

Sets up Calendars and Clocks.
Baseline availability: **Enabled**. The entrypoint is [TimeSeeder.cs](../../../DatabaseSeeder/Seeders/TimeSeeder/TimeSeeder.cs); `SeederQuestions`, `SeedData` and `ShouldSeedData` define operator filtering/validation, execution and legacy readiness. No manual Program registration is needed.

Operator question IDs: `secondsmultiplier`, `mode`, `clocks`, `startyear`, `ardaage`. Exact accepted values, conditional visibility and defaults are defined in the linked `SeederQuestions`; the trace below explains the relevant choice path.

Metadata prerequisite descriptions from [SeederMetadataRegistry](../../../DatabaseSeeder/SeederMetadataRegistry.cs):

- The Core seeder must have created at least one account.

These predicates supplement concrete `ShouldSeedData` and helper preflights; declared ordering types are listed in the [dependency map](Dependency_Map.md).

## Choosing clocks

Enter one or more clock names separated by spaces or commas. The first distinct selection feeds a new calendar. For a Julian calendar with a civic clock and church bells, enter `italian ecclesiastical`. Each clock gets its own timezone and links on each shard and zone. The `time` command includes clocks that do not feed a calendar.

| Selection | Behaviour |
| --- | --- |
| `default` | UTC for ordinary calendars, Decimal for `republicain` and Armageddon for `armageddon` |
| `utc` | 12-hour display with UTC primary, plus AEST (+10) and AEDT (+11) |
| `ecclesiastical` | ECT uses fixed offices starting at 00:00 Matins, 05:00 Lauds, 06:00 Prime, 09:00 Terce, 12:00 Sext, 15:00 None, 18:00 Vespers and 21:00 Compline |
| `italian` | IT shows hour 24 at sunset in the lowest-ID zone at installation. Use `clock edit Italian` and `clock set sunset here` from the desired zone to change the reference. The fallback is 18:00. |
| `italian-fixed` | IFT shows hour 24 at 18:00 year-round. For another convention use `clock edit Italian-Fixed` and `clock set sunset fixed 17:30`. |

The UTC package adds missing offsets without enabling daylight saving in any zone. Reruns preserve existing timezone offsets, base assignments and saved switch rules. See [daylight saving](../../Builder%20Guides/Time_Skies_and_Weather_Builder_Guide.md#daylight-saving) for a worked example.

The two special calendars always install their native feed clock first. Explicit selections add clocks alongside it. UTC is optional for every mode. Existing calendars retain their feed clock even if the first selection changes. A new 24-hour clock starts at the current time of the oldest compatible civil clock when available. Existing clocks keep their times and builder settings. Different day lengths can drift at the same rate.

Celestial Seeder creates the sun separately. Assign it to the reference zone’s shard as described in the [builder guide](../../Builder%20Guides/Time_Skies_and_Weather_Builder_Guide.md#italian-and-ecclesiastical-hours). Until then the automatic clock uses its fallback.

The [clock definitions](../../../DatabaseSeeder/Seeders/TimeSeeder/TimeSeeder.Clocks.cs) use normal civil hours for scheduling and date changes. See [sunset displays](../../World/Time_And_Date_System.md#sunset-displays) for solar requirements and fallback behaviour.

## Adding calendars

Run Time Seeder once for each calendar option you want. For example, choose `julian` and then `latin-7day` to install both with the same first clock selection. Each of the four Gregorian display and era combinations is also a separate calendar. Selecting an installed calendar again preserves its ID, XML, current date and feed clock. The starting year applies only to new calendars. The alternative spellings `korean-modern` and `japanese-modern` still select the Dangi and Koki calendars respectively.

The installer asks for `secondsmultiplier` only when it cannot find a usable clock rate. New clocks inherit the current positive, finite rate of UTC, or the oldest clock with a usable rate if UTC is unavailable. This includes fractional rates set in game. Existing clocks keep their individual speeds. Debug replay profiles still supply the first-install answer.

New Gregorian and Latin variants use the menu option as their alias. Existing calendars with a shared `gregorian` or `julian` alias keep it. The seeder recognises the Gregorian variant by date order and era, and the Latin variants by month aliases and week length. If a Latin calendar already uses `julian`, the English Julian calendar is added as `julian-english`. A calendar overwritten by a previous release can be added again, but its lost date and customisations cannot be reconstructed by the seeder.

## Armageddon option

Choose `Armageddon` for a nine-hour Zalanthan clock, ZST timezone, eleven-day week and Descending Sun / Low Sun / Ascending Sun months of 231 days each. On first installation, enter speed `6` for the historical ten-real-minute hour. Starting year defaults to `1` for this mode; it remains an ordinary configurable positive canonical year. Starting-year and speed answers must fit the runtime's positive signed 32-bit integer fields; values beyond that range are rejected at the question.

`TimeSeeder.Armageddon.cs` supplies all 77 pre-combined year names as literal stock data in the reusable named year cycle. No runtime possessor/quality lists or combination algorithm are installed. Date masks render the name, year within the cycle and King's Age number while dates retain a continuous numeric year. The epoch is always year 1; a later selected starting year does not reset the cycle.

This path creates the Armageddon clock directly, without an unused 24-hour UTC clock. First install adds the normal shard/calendar/clock and zone/timezone links. Reruns preserve the existing calendar definition/date, clock definition/current time, timezone data and established bindings. Missing clock/calendar/timezone members are added where their canonical identities can be resolved; a calendar with an unresolved feed-clock ID is rejected rather than rebound silently.

See [named year cycle authoring](../../World/Time_And_Date_System.md) and [source evidence and sky adaptation](../../Armageddon/Armageddon_Time_And_Celestial_Proposal.md). `ArmageddonTimeAndSkyTests` covers runtime loading, calendar boundaries, all names, clock conversion and preservation.

## Inputs, representative trace and practical authoring guide

For `gregorian-us`, `ResolvePrimaryCalendarAlias` selects the existing legacy alias when appropriate, otherwise `gregorian-us`. `SetupGregorian` builds the XML definition with American date order, AD era and Gregorian leap rules. `EnsureCalendar` adds the new row only if the alias is absent. `SyncShardAndZoneTimeBindings` adds missing links for the primary calendar and all selected clocks without replacing existing zone assignments.

For a separately selectable calendar, add the choice to the prompt, validator and dispatch switch. Use a distinct alias and recognisable display names. Register the alias in `StockCalendarAliases` and adjust `ResolvePrimaryCalendarAlias` if the option and primary alias differ. Test installation alongside a related variant and repeat the selection in [TimeSeederTests.cs](../../../DatabaseSeeder%20Unit%20Tests/TimeSeederTests.cs).

For a new single calendar family, `BuildCalendarDefinition` in the partial accepts alias, display labels/description, three formatting masks, era text, epoch/year/weekday values, weekday and `MonthSpec` sequences, algorithm XML, and day-boundary XML. It serializes child entries (`BuildMonthElement` writes alias, short/full names, nominal order, normal days and empty intercalary/special/nonweekday containers). A new family can reuse that builder when its calendar is expressible with those fields; leap, lunisolar, or special-day rules need the appropriate XML structure/algorithm and likely a dedicated `Setup...` as the existing special calendars demonstrate. After builder creation, caller must derive a syntactically valid current `Date` matching month aliases.

## Declared rerun and ownership contract

Metadata declares `Idempotent / RepairExisting`. Each distinct variant can be installed once. Reruns can complete missing time records and bindings. Existing dates and clock rates are preserved. The [shared executor](README.md#shared-execution-contract) handles exceptions and answer persistence.

## Armageddon verification result

The complete DatabaseSeeder suite passed 2,204 cases with three Unix-only launcher permission cases skipped on Windows; the library passed 811 and core passed 8,388. Debug/Release seeder builds and the Debug-only replay metadata boundary passed. Native MySQL run `run-37bf80360bf1` verified saved answers, fresh-context reload and preservation of changed calendar/clock/timezone data through the shared executor. See [the full evidence and climate-template limitation](../../Armageddon/Armageddon_Time_And_Celestial_Proposal.md#implementation-verification). Game-server startup/Telnet and climate calibration were not run.

## Verification and related references

This guide was checked by static source reading; its addition recipe was not executed. No build, database or runtime result is claimed. For a future content change, add focused source/loader/serialization or selected-path first-install/rerun regression checks as appropriate, following the [verification map](../../../.codex/references/verification-and-docs.md). A source invariant is not proof of installed gameplay behavior.

See [repeatability strategy](../DatabaseSeeder_Repeatability_Strategy.md), [coverage and reviewed evidence](Coverage_and_Evidence.md), and the relevant linked test/source references above.
