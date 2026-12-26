# FutureMUD Time And Date System

Timezone built-in help publishes concrete, prerequisite-labelled examples that the regression suite replays through registered command dispatch and delegated setters. The shared `timezone undo` operation applies only to the last alias/name-identity change, with current-state and collision checks; display-name edits have no generic undo. See the [shared builder guide](../Builder%20Guides/Generic_Editable_Item_Builder_Workflows.md).

## Scope
This document describes the verified current implementation of FutureMUD's in-game time and date system.

It covers the shared value types in `FutureMUDLibrary/TimeAndDate`, the concrete runtime classes in `MudSharpCore/TimeAndDate`, and the integration points that make time useful to the rest of the engine:

- clocks, time zones, and clock advancement
- calendars, years, months, intercalaries, weekdays, and date display
- `MudDate`, `MudTime`, `MudDateTime`, and `MudTimeSpan`
- temporal listeners and recurring intervals
- FutureProg date/time support
- player, builder, seeder, persistence, and boot integration

The document is intentionally current-state focused. Future work is listed separately near the end.

## Design Goals
The system exists to let worlds define fictional time models without hard-coding Earth Gregorian assumptions into game logic.

The important design goals are:

- support multiple clocks and calendars in the same game
- support non-standard clocks, such as decimal time or non-24-hour days
- support non-standard calendars, including unusual week lengths, leap days, intercalary months, and named special days
- keep builder-facing display and parsing driven by clock/calendar definitions
- provide stable value objects for scheduling, FutureProg, economy, clans, weather, celestial objects, and world presentation
- allow player-facing precision to depend on character knowledge and perception rather than always showing exact machine time

## Layered Shape
The subsystem is split between shared contracts/value objects and concrete runtime implementation.

| Layer | Responsibility | Typical locations |
| --- | --- | --- |
| Contracts and value objects | Interfaces, `MudDate`, `MudTime`, `MudDateTime`, `MudTimeSpan`, calendar parts, intervals | `FutureMUDLibrary/TimeAndDate` |
| Runtime implementations | `Calendar`, `Clock`, `MudTimeZone`, listeners, interval listener adapters, builder editing | `MudSharpCore/TimeAndDate` |
| Persistence | EF models for calendars, clocks, time zones, shard links, zone time zones, and scheduled FutureProgs | `MudsharpDatabaseLibrary/Models` |
| Builder/player commands | `time`, `calendar`, `clock`, `timezone`, shard/zone clock and calendar assignment | `MudSharpCore/Commands/Modules` and `MudSharpCore/Commands/Helpers` |
| Seeding | stock clocks, time zones, and calendar definitions | `DatabaseSeeder/Seeders/TimeSeeder/TimeSeeder.cs` |
| Automation | temporal listeners, recurring intervals, and FutureProg schedules | `MudSharpCore/TimeAndDate/Listeners`, `MudSharpCore/TimeAndDate/Intervals`, `MudSharpCore/FutureProg/ProgSchedule.cs` |

## Boot And Runtime Advancement
Clocks and calendars are early world infrastructure.

During boot:

- clocks load before calendars, celestials, listeners, world cells, and climate
- calendars load after clocks because each calendar has a feed clock
- celestials, weather, shards, zones, clans, economy, jobs, and player-facing world presentation can then resolve time references safely
- `ClockManager.Initialise()` runs near the end of boot and starts real-time advancement unless the `TimeIsFrozen` static configuration is set

`ClockManager` keeps an in-memory dictionary of each loaded clock and the next real-world UTC instant at which that clock should tick. On each engine update it advances a clock by one in-game second while the stored next-tick time is in the past, then moves the next-tick time forward by:

```text
1000ms / clock.InGameSecondsPerRealSecond
```

The implementor commands can freeze and unfreeze time. Freezing clears the manager's tick dictionary and persists `TimeIsFrozen=true`; unfreezing rebuilds tick state for all loaded clocks and persists `TimeIsFrozen=false`.

`IClock.BeginTimeChange()` marks an explicit time adjustment; nested scopes raise `TimeChanged` once after the outer adjustment completes. Primary `MudTime.SetTime`, bulk minute/hour changes, `Clock.SetTime` and the implementor advance command use this scope. Existing minute notifications remain available to established consumers; authored celestials suppress scheduled echoes during the scope and silently refresh at its end. Calendar date replacement also silently refreshes its authored celestials. Normal consecutive clock minutes still deliver their authored events exactly once. Pure date/time value conversions do not advance live objects.

Authored celestial calendars use the underlying clock date for their canonical instant, preventing astronomical day-boundary recursion. Sunrise/sunset boundaries include a crossing exactly at midnight while public event queries remain strictly-next. An owning calendar rejects a switch to an incompatible feed clock without changing either clock identity property. See [Authored Celestials](Authored_Celestials.md).

## Persistence Model
Time definitions are persisted separately from their current positions.

### Clocks
The `Clocks` table stores:

- `Definition`: XML defining clock display strings, units, hour intervals, crude time intervals, and rate
- `Hours`, `Minutes`, `Seconds`: current position in the primary time zone
- `PrimaryTimezoneId`: the default time zone for the clock

Each clock has one or more `Timezones` rows. A time zone stores:

- `Name`: the alias used in parsing and display
- `Description`: the long display name
- `OffsetHours` and `OffsetMinutes`
- `ClockId`

### Calendars
The `Calendars` table stores:

- `Definition`: XML defining calendar names, display masks, eras, weekdays, months, intercalary rules, and feed clock
- `Date`: current date as parseable calendar text
- `FeedClockId`: the clock normally used for current date/time combinations

### World Links
Shards own available clocks and calendars through shard link tables. Zones choose one time zone per relevant clock, so the same clock can be displayed differently in different areas.

Economic zones, clans, boards, weather controllers, celestials, and FutureProg schedules also persist references to clocks, calendars, time zones, or `MudDateTime` round-trip strings.

### Stored Value Fallbacks
Builder edits to clocks and calendars can make old round-trip strings invalid. Runtime database and XML load paths therefore use explicit stored-value helpers rather than builder/player parsing:

- `MudDateTime.TryParseStored(...)`
- `MudDateTime.FromStoredStringOrFallback(...)`
- `ICalendar.GetStoredDateOrFallback(...)`
- `IClock.GetStoredTimeOrFallback(...)`

These helpers are only for trusted stored engine data. Interactive builder/player input still uses strict parsing and returns explanatory errors.

Fallback policies are chosen by owner semantics:

- active scheduling and cadence state normally falls back to the owning calendar or clock's current date/time
- optional expiry, closed, end, and "not scheduled" values fall back to `MudDateTime.Never` or `null` where the owning code supports null
- historical/audit records fall back to current in-game date/time so displays remain stable
- character birth or join dates fall back to the relevant current calendar date
- celestial epoch values fall back to the first valid date in the epoch year so movement remains deterministic
- saved FutureProg `muddatetime` variables fall back to `MudDateTime.Never`
- calendar current date falls back to the first valid generated date for the current or epoch year

Every fallback attempts to notify admins through `DiscordConnection.NotifyAdmins`. The notification includes the bad stored string, value type, calendar name/id, clock name/id where applicable, owner type/id/name, affected field, fallback value, and parse failure reason. If Discord is unavailable or notification fails, the same payload is written through the server console utility and the load continues.

## Clock Model

Clock and calendar lists accept an ID, `+keyword` or `-keyword`; unsupported or empty filters return guidance. `timezone list [clock]` retains its clock-scoped catalogue. `timezone edit <id|alias|clock:alias>` opens the ordinary editor. The legacy multi-argument form `timezone edit <clock> <alias> "<name>" <hours> [minutes]` performs a direct update; `timezone update` is an alias for that form. Quote names containing spaces.
`IClock` defines a configurable clock rather than assuming Earth time.

New clocks start with one full-day crude time range named `day`, which builders can customise. The first database insert already contains the complete clock definition, so creating a clock does not temporarily persist an empty definition or produce empty crude intervals that fail to reload.

Important properties include:

- `SecondsPerMinute`
- `MinutesPerHour`
- `HoursPerDay`
- `InGameSecondsPerRealSecond`
- fixed digit settings for hours, minutes, and seconds
- `NumberOfHourIntervals`
- short interval names such as `am` and `pm`
- long interval names such as `in the morning`
- crude time ranges such as `night`, `morning`, `afternoon`, and `evening`
- display masks for short, long, and superuser output

`Clock.DisplayTime` turns a `MudTime` into player-facing text using a mask or a display type:

- `Short`
- `Long`
- `Immortal`
- `Vague`
- `Crude`

The player `time` command chooses exact, vague, or crude display depending on checks such as `ExactTimeCheck` and `VagueTimeCheck`, and can also display visible timepiece items.

### Sunset displays

A 24 × 60 × 60 clock can store a `Sunset` XML element. Its `minutes` attribute specifies a fixed civil minute of the day. With a `zone` ID it instead supplies the fallback when the zone or a suitable sunset is unavailable. Zone zero resolves to the lowest-ID zone. The reference uses the first solar body on that zone’s shard, the zone geography and the solar calendar’s current civil day. Authored suns use their declared sunset events. A missing event for that day or incompatible solar clock uses the fallback. The clock caches the result for that solar day.

The display subtracts this reference from a copy of the time. A single hour interval with `nozero true` and `$j` gives hours 1–24. For a 17:15 sunset, 17:15 reads 24:00 and 18:15 reads 1:00. Crude time bands still describe civil time. The clock position, time input, stored times, calendar boundaries, intervals and scheduler continue to use civil time. A time without a date uses the current day's reference. Set the calendar boundary separately if the date should change at sunset.

The player `time` command uses the same precision check for calendar readings and any remaining local clocks. Named-hour clocks with a long mask of `$i` also use the interval name for vague readings.

## Time Zones And MudTime
`MudTime` represents a time-of-day on a specific clock and time zone. It stores:

- seconds
- minutes
- hours
- time zone
- clock
- `DaysOffsetFromDatum`
- whether it is the primary clock time

The primary clock time is the canonical advancing time for a clock. When a primary `MudTime` crosses a day boundary, it raises the clock's day advancement event. Non-primary times instead record day rollover in `DaysOffsetFromDatum`, so callers can apply the rollover to a `MudDate` when building a full `MudDateTime`.

There are two important construction patterns:

- `MudTime.CreatePrimaryTime(seconds, minutes, hours, timezone, clock)` creates the authoritative feeder time for a clock.
- `MudTime.FromPrimaryTime(seconds, minutes, hours, timezone, clock)` converts a primary/datum time into a timezone-local time.
- `MudTime.FromLocalTime(seconds, minutes, hours, timezone, clock, daysOffset)` creates a local wall time already expressed in that time zone.
- `MudTime.ParseLocalTime(text, clock)` and `MudTime.TryParseLocalTime(text, clock, out time, out error)` parse builder/player-entered local wall time.
- `MudTime.CopyOf(time, resetDaysOffsetFromDatum)` copies a time without preserving primary-clock behavior.

The named factories centralize component validation, time-zone ownership checks, and the distinction between datum conversion and local wall time. `Clock.GetTime(string)` remains as a facade over `MudTime.ParseLocalTime`.

`MudTime.GetTimeByTimezone` converts between time zones on the same clock and preserves any day rollover through `DaysOffsetFromDatum`.

### Zone timezone switches

`Zones_Timezones.TimezoneId` remains the base assignment. The nullable `TransitionRules` JSON column on each binding holds a list of `ZoneTimeRule` records. Migration `20261215053851_ZoneTimeZoneTransitions` leaves existing bindings fixed. Each rule identifies a calendar, a target timezone on the same clock and a primary-time pattern. The builder converts an explicit source offset once. For annual dates the converted hour can fall on the preceding or following primary day, so the pattern retains a signed day adjustment. One-off dates are stored directly in primary time. Changing a source timezone's offset later does not reinterpret saved patterns.

`IZone.TimeZone` resolves the latest switch at or before the current primary reading. `TimeZoneAt` does the same for a supplied `MudInstant`. Rules use the underlying clock date even if a religious day boundary occurs at sunset. Resolution caches generated dates by calendar year, including adjacent years for southern summers and switches across New Year. It skips excluded weekdays. At an exact tie a one-off wins over an annual rule, then earlier list order wins. If the rule calendar disappears or the target is unavailable, the zone uses the base assignment. `IEditableZone.TimeZones` exposes only the base assignments for saves and area transfers.

A transition changes local readings without advancing the clock, firing a second tick or moving a saved deadline. Rooms inherit the zone's reading. `zone.now` follows its first calendar locally. A combined location date/time consumes the midnight rollover once. Exact `time` readings distinguish repeated hours by alias. Property and celestial event displays use the timezone at the event instant. A timepiece, a weather controller, an economic period and a recurring schedule retain their explicitly stored timezones. Use named offsets to distinguish ambiguous local inputs. See the [builder example](../Builder%20Guides/Time_Skies_and_Weather_Builder_Guide.md#daylight-saving).

## Calendar Model
`ICalendar` defines a named calendar, its feed clock, display masks, eras, weekdays, month definitions, and intercalary months.

A calendar definition includes:

- alias, short name, full name, and description
- display masks for short, long, and wordy date display
- plane text
- feed clock id
- epoch year and first weekday at epoch
- ancient and modern era strings
- ordered weekday names
- base month definitions
- intercalary month definitions
- optional regnal period definitions

The concrete `Calendar` creates generated `Year` instances as needed. Generated years are cached by year number. Calendar day counts, weekday counts, days-between-year counts, and first-weekday calculations are also cached.

Regnal periods are calendar-local metadata layered on top of ordinary dates. They are persisted in optional calendar XML under `<regnalperiods>` with immutable keys, editable short/full display names, a required start date, and an optional end date. Missing XML loads as an empty regnal-period list so legacy calendars keep their existing behavior.

A regnal period does not replace the calendar year. Dates are still stored and compared as ordinary `MudDate` values, and regnal display is recalculated from the base date each time. This lets a future projected regnal input such as `RY20 @charles-iii` convert to an ordinary date first, then later redisplay under a different current regnal period or as an ordinary year if later builder edits close the original period early.

Regnal period XML uses this shape:

```xml
<regnalperiods>
  <regnalperiod key="charles-iii" short="Charles III" full="King Charles III" start="15/march/1200" end="14/march/1208" />
  <regnalperiod key="arthur" short="Arthur" full="King Arthur" start="15/march/1208" />
</regnalperiods>
```

The first weekday of a year is computed from:

- the epoch year
- the first weekday at epoch
- the count of weekday-counting days between the target year and epoch
- the actual number of weekdays in the calendar, not an assumed seven-day week

This is what allows calendars with five-day, six-day, eight-day, or other custom week lengths to work correctly.

## MudInstant And Calendar Algorithms
`MudInstant` is the absolute mud-time value used when a caller needs an ordered, storage-safe instant rather than a calendar-relative string. It stores a versioned epoch plus clock-second ticks from the owning calendar's epoch year and, when available, its source calendar and clock identity. It round-trips as:

```text
mudinstant:v1:<calendar-id>:<clock-id>:<ticks>
```

`MudInstant.FromLegacyState(calendar, clock)` back-calculates the current absolute instant from an existing calendar's current date and feed clock time. This is the boot/backfill path for existing worlds: no database migration or seeder rerun is required, and old `MudDate`, `MudTime`, `MudDateTime`, recurring intervals, and stored strings remain authoritative. `MudInstant.ToMudDateTime(calendar, clock, timezone)` projects an instant back through the selected calendar algorithm and clock. A source-context instant is never reinterpreted through a different clock; that incompatible conversion returns `MudDateTime.Never`. `MudInstant.Never` is canonical and remains `Never` under arithmetic helpers.

Calendar XML now has optional algorithm and day-boundary metadata:

```xml
<algorithm type="fixed-months" />
<dayboundary type="ClockMidnight" />
```

Missing `algorithm` or `dayboundary` elements preserve the legacy behavior: fixed authored months/intercalaries and clock-midnight day starts. The runtime currently supports these algorithm types:

- `fixed-months`: legacy authored month and intercalary rules
- `tabular-lunar`: alternating 30/29 day lunar months with a deterministic 30-year leap-day cycle
- `calculated-hebrew`: calculated Hebrew month generation with Metonic leap years, postponement-derived year lengths, Heshvan/Kislev variation, and Adar I/II handling
- `solar-equinox`: deterministic solar/equinox approximation, including Old Persian/Zoroastrian-style epagomenal days
- `astronomical-lunar`: deterministic mean-lunation calendars, including Hijri-style and Babylonian regulated variants
- `east-asian-lunisolar`: deterministic East Asian lunisolar approximation with mean new moons and a predictable leap-month placement rule

The algorithm object owns generated-year shape. Calendar metadata still owns display masks, aliases, eras, weekdays, authored month names, and builder presentation.

### Day Boundaries And Authority Locations
Calendar day starts are separately configured through `CalendarDayBoundaryType`.

Supported boundary types are:

- `ClockMidnight`
- `FixedClockTime`
- `SunsetAtAuthorityLocation`
- `SunriseAtAuthorityLocation`

`AstronomicalEvent` remains a reserved enum value, but generic astronomical-event boundaries are deliberately not a persisted or builder-selectable mode: no event parameter schema exists. Use the supported sunrise or sunset modes instead.

Legacy calendars default to `ClockMidnight`. Sunrise and sunset boundaries use the calendar's authority location and the first available solar capability (a physical ephemeris or authored sun) when present; otherwise they fall back to clock midnight so old worlds keep booting. Authority locations are stored as `GeographicCoordinate` values in calendar XML and can be inspected or edited by builders.

## Months, Intercalaries, And Weekdays
`MonthDefinition` is the authored month template. `Month` is the generated month for a specific year.

A month definition contains:

- alias
- short name
- full name
- nominal order
- normal day count
- special day names
- non-weekday day numbers
- intercalary day rules

Intercalary days can:

- insert extra days into a month
- add special day names
- remove special day names
- add non-weekday dates
- remove non-weekday dates

Intercalary months are separate month definitions that appear only when their intercalary rule matches the generated year.

`MudDate.SetWeekday` uses the generated year's first weekday, the weekday-counting days in earlier generated months, and the current month's non-weekday list. Dates marked as non-weekdays have an empty weekday string and `WeekdayIndex = -1`.

## MudDate
`MudDate` represents a date in a calendar. It stores:

- calendar
- day
- month
- year number
- generated `Year`
- weekday string and weekday index
- whether it is the primary calendar date

Primary dates update the owning calendar when advanced. Copied or parsed dates are non-primary value objects.

`MudDate` supports:

- day, month, and year advancement
- forward and backward weekday seeking
- conversion to another calendar by day difference from each calendar's current date
- date difference and year difference operations
- round-trip parse text
- lookup of the active regnal period and computed regnal year through the owning calendar
- display through calendar masks

`MudDate.AdvanceToNextWeekday` is exclusive of the current date. A positive occurrence count moves forward; a negative count moves backward; zero is a no-op.

`DaysDifference` remains the legacy absolute day-distance API. `SignedDaysDifference` returns a signed result, positive when the receiver is later. Date subtraction uses that signed contract. `YearsDifference` counts completed calendar years (and is signed when its receiver is earlier); this is the age calculation contract used by birthday selection.

## MudDateTime
`MudDateTime` combines a `MudDate`, `MudTime`, and `IMudTimeZone`.

It is the main value type for in-game scheduling and FutureProg mud date/time operations. It supports:

- parsing from player input
- parsing from round-trip storage text
- display through calendar and clock display modes
- time-zone conversion
- calendar conversion
- comparison across time zones
- addition and subtraction of `MudTimeSpan` or `TimeSpan`
- non-mutating `StartOfMonth()` and `EndOfMonth()` month boundaries
- FutureProg dot references

### Never
`MudDateTime.Never` is a sentinel value represented by a null date, time, and time zone.

Current behavior treats `Never` as less than all real mud datetimes and equal to other `Never` values. Copying, comparison, round-tripping, calendar conversion, object equality, and the FutureProg `midnight` property preserve the sentinel.

Callers should check `Date == null` or use the FutureProg `isnever` dot reference rather than assuming all `MudDateTime` values have live date/time components.

### Parsing
The actor-facing parser accepts:

- `never`
- `now`
- `soon`
- dates in the supported calendar parse forms
- regnal date forms such as `regnal:charles-iii:20:may:3`, `May 3rd RY20 @charles-iii`, and `3 May RY20 @charles-iii`
- times such as `3:15pm`, `15:15:00`, and `15:15:00 UTC`
- optional clock hour interval text
- optional time-zone aliases

When a time zone is specified, the parsed time is treated as local wall time in that time zone. Unknown time zones or meridian/period text are rejected cleanly.

Regnal parsing accepts the canonical `RY<number> @key` form for unambiguous round-tripping. Natural period names may be accepted only when the text uniquely resolves to one configured period. Regnal parsing is allowed to project beyond a period's current end date so future-written text can still be converted to an ordinary date; display only uses a regnal period when the resulting base date falls within the period's actual bounds.

`ToMudDateFunction` in FutureProg uses this parser and returns `MudDateTime.Never` for invalid text, missing calendars, missing clocks, or empty input.

## MudTimeSpan
`MudTimeSpan` is the engine's in-game duration type. It can represent:

- years
- months
- weeks
- days
- hours
- minutes
- seconds
- milliseconds

Years and months are calendar-like duration components. Weeks are interpreted relative to the target calendar's weekday count when applying a span to `MudDateTime`. Smaller components are stored as milliseconds.

Years, months, weeks, and milliseconds are structural components: addition, subtraction, negation, equality, hashing, and `GetRoundTripParseText` preserve them rather than collapsing them into approximate days. Conversion to `TimeSpan` and ordering use the documented 365-day year, 30-day month, and 7-day week projection; a structural tie-breaker prevents two non-equal spans from comparing equal. Text parsing is anchored, checked, and invariant-culture. Mixed-sign values and zero round-trip exactly.

Important property conventions:

- `Seconds`, `Minutes`, and `Hours` are total duration values.
- `SecondComponentOnly`, `MinuteComponentOnly`, and `HourComponentOnly` are component remainders.
- `DayComponentOnly` is the day component carried by the millisecond portion.
- `TotalSeconds`, `TotalMinutes`, `TotalHours`, and `TotalDays` expose double totals.

When applying a `MudTimeSpan` to `MudDateTime`, time components adjust the `MudTime`, any day rollover is applied to the date, then week/month/year components are applied to the date.

## Recurring Intervals
`RecurringInterval` is a compact recurrence description used by clans, economy, property, shoppers, jobs, and FutureProg schedules.

It supports interval types:

- minutely
- hourly
- daily
- monthly
- ordinal day of month
- ordinal weekday of month
- specific weekday
- weekly
- yearly

The parser accepts text like:

```text
every 3 days
every 1 month
every weekday 4
every month on day 15
every 2 months on the 15th
every month on last day
every month on the 5th Wednesday
every month on the 5th or last Wednesday
every 3 months on the 12th or last Marketday
```

For `SpecificWeekday`, `Modifier` is the weekday index in the calendar. For other interval types, `Modifier` is usually zero.

For ordinal month intervals:

- `OrdinalDayOfMonth` uses `Modifier` as the target day. `-1` means the last day of the month.
- `OrdinalWeekdayOfMonth` uses `Modifier` as the ordinal occurrence and `SecondaryModifier` as the calendar weekday index.
- `OrdinalFallbackMode.ExactOnly` skips months where the requested weekday occurrence does not exist.
- `OrdinalFallbackMode.OrLast` uses the requested occurrence when present, otherwise the last matching weekday in that month.

Day-of-month recurrences clamp to the last valid day in shorter months. Ordinal weekday recurrences accept any positive ordinal; the search uses generated calendar months and weekday names, so non-seven-day weeks and long fictional months are supported. The search is bounded and throws if no valid occurrence can be found inside the conservative month-search horizon.

Interval amounts, day numbers, and weekday ordinals must fit a positive 32-bit signed integer (1 through 2,147,483,647). `TryParse` returns `false` with an error for oversized numeric inputs rather than throwing; omitted amounts still default to one, and leading zeros do not change a representable value.

Recurring intervals can:

- describe themselves in player-facing text
- find the next date/time after the current game time
- find the last date/time relative to current game time
- find adjacent date/times around current game time
- create listeners through the `IntervalExtensions` helpers

Weekday intervals use the owning calendar's weekday list and support both forward and backward movement.

Fixed-length minutely, hourly, daily, and weekly recurrences fast-forward from the current instant arithmetically. Variable calendar recurrences retain generated-calendar correction around months, years, weekday cycles, and ordinal occurrences, preserving the existing next/last and `ProgSchedule` restart semantics without replaying every historical interval.

### Interval Persistence
Persistent recurring interval owners store the primary recurrence type, amount, modifier, secondary modifier, fallback mode, and reference date/time needed to recreate runtime listeners.

Current interval persistence includes:

- `ProgSchedules.IntervalOtherSecondary` and `ProgSchedules.IntervalFallback`
- `EconomicZones.IntervalOther` and `EconomicZones.IntervalFallback`
- `Clans.PayIntervalOtherSecondary` and `Clans.PayIntervalFallback`

The new fields default to `0`, so existing rows continue to load with legacy recurrence semantics. String and XML interval persistence still round-trips through `RecurringInterval.ToString()` and `RecurringInterval.Parse`.

## Temporal Listeners
Temporal listeners are in-memory callback objects that subscribe to clock or calendar events.

The main listener types are:

- `DateListener`
- `TimeListener`
- `WeekdayListener`
- `WeekdayTimeListener`

`ListenerFactory` is the normal construction surface. It creates listeners for absolute date/time targets, offsets, weekday targets, and combined date/time targets.

Listener repeat counts follow the existing one-shot convention:

- `repeatTimes = 0` means fire once and unsubscribe after the successful payload.
- `repeatTimes = 1` also fires once and unsubscribes after the successful payload.
- values above one fire that many successful payloads.

The shared listener trigger path invokes the payload, decrements the repeat count, unsubscribes when exhausted, and removes the listener from the gameworld.

Listener IDs are monotonic and thread-safe. Cancellation and completion are idempotent, including when a payload cancels its own listener. Clock catch-up calculates overdue ticks from a deadline, replays listener-visible second updates in order, and reports slow catch-up through game logging rather than standard output.

Listeners are not themselves the long-term persistence model. Persistent behaviors such as FutureProg schedules store their recurrence/reference data and recreate listeners on load or after each fire.

## FutureProg Integration
FutureProg exposes three related date/time surfaces:

- real-world UTC `DateTime`
- real-world `TimeSpan`
- in-game `MudDateTime`

`MudDateTime` dot references include:

- `second`
- `minute`
- `hour`
- `day`
- `month`
- `year`
- `isnever`
- `midnight`
- `calendar`
- `clock`
- `timezone`
- `mudinstant`

Important built-in Date/Time functions include:

- `now()` for real-world UTC `DateTime`
- `now(calendar)`, `now(calendar, clock)`, and `now(calendar, clock, timezone)` for in-game `MudDateTime`
- `todate(text, mask)` for real-world `DateTime`
- `todate(calendar, clock, text)` for in-game `MudDateTime`
- `totext(...)` overloads for date/time text output
- `nextweekday(...)` and `lastweekday(...)` for real-world and mud date/time values
- `between(...)` for `TimeSpan`, `DateTime`, and `MudDateTime`
- `daysbetween(start, end)` for signed mud calendar-day distance; cross-calendar values use the live current-date anchor and `Never` is an execution error
- `monthstart(value)` and `monthend(value)` for the opening boundary and final representable in-game second of a mud month
- `weekdayname(value)` for a calendar weekday name, or empty text for `Never` and non-weekday intercalary dates
- arithmetic operators for date/time plus or minus spans
- `GameSecondsPerRealSeconds(clock)` for clock speed introspection

Celestial event FutureProg functions return `MudDateTime` values projected from `MudInstant` event searches:

- `nextsunrise(location|zone, celestialId, calendar[, occurrence])`
- `nextsunset(location|zone, celestialId, calendar[, occurrence])`
- `nextsolarlongitude(location|zone, celestialId, calendar, longitudeDegrees[, occurrence])`
- `nextnewmoon(location|zone, moonId, calendar[, occurrence])`
- `nextfullmoon(location|zone, moonId, calendar[, occurrence])`
- `nextvisiblecrescent(location|zone, sunId, moonId, calendar[, occurrence])`

The optional `occurrence` parameter is the nth next matching event. These functions return `MudDateTime.Never` when the zone, calendar, celestial ephemeris, or bounded event search cannot produce a deterministic result.

FutureProg schedules persist a recurrence, a reference `MudDateTime`, and the target FutureProg. Boot preserves that persisted reference, so a due occurrence remains due after a restart; newly created schedules explicitly advance their supplied reference to their first occurrence. When a listener fires, the schedule executes the FutureProg, computes the next future reference time, creates the next listener, and marks itself changed.

Before deciding whether a target is already due or creating a clock `TimeListener`, `ListenerFactory.CreateDateTimeListener(MudDateTime, ...)` normalises the target to its clock's primary time zone. This makes non-primary local targets compare against the advancing clock in the same time zone and prevents a future local time from firing immediately just because its wall-clock hour is numerically earlier than the primary clock's hour.

## Player And Builder Surfaces
### Player-Facing
Players primarily interact with time through:

- `time`: current perceived time, date, season, celestial information, and visible timepiece items
- `calendar`: calendar definition or generated year view
- object interactions such as timepieces

The `time` command intentionally routes exactness through checks. A character may receive exact time, vague time, or crude time depending on game mechanics.

### Builder/Admin-Facing
Current builder/admin surfaces include:

- `clock`: list, new/create, edit/open, clone, close, show, and set commands
- `timezone`: list, new/create, edit/open, clone, close, show, and set commands
- `calendar`: list, new, edit/open, clone, close, show, preview, validate, and set commands
- `shard set <shard> clocks <clock...>`
- `shard set <shard> calendars <calendar...>`
- `zone set <zone> timezone <clock> <timezone>`
- `zone set <zone> dst <clock> list|add|remove|clear`
- `show clocks`
- `show calendars`
- `show timezones [clock]`

Clock, calendar, and mud time-zone editing all use `IEditableItem` and `EditableItemHelperTime.cs`, so they share the standard `list/new/edit/show/set/close/clone` workflow used by other builder-managed engine objects. The legacy `timezone list/create/edit` syntax remains as a compatibility alias, but the generic editing workflow is the canonical surface.

Clock editing supports metadata, display masks, clock units, in-game speed, fixed digit settings, zero-hour behavior, hour intervals, primary time-zone selection, current-time setting through local-time parsing, and crude time interval add/remove/clear.

Time-zone editing supports name/alias, description, and offset hours/minutes. Existing time zones cannot be moved between clocks; builders should clone to the target clock instead.

Calendar editing supports metadata, display masks, feed clock, current date, epoch year and first weekday, era display text, weekday and month editing, normal special/non-weekday days, intercalary days/months, generated-year preview, validation, algorithm selection, day-boundary selection, authority-location editing, and regnal-period editing. Structural edits clear generated-year caches, normalize the current date, and mark the calendar changed.

Calendars may also have one optional **named year cycle**: a display name, an integer epoch year, and an ordered list of unique, nonblank year names. The epoch is year one of cycle one. Names wrap in both directions using floor division; the year immediately before the epoch is the last named year of cycle zero. Arithmetic uses a widened year difference, including extreme integer years. This is display metadata: canonical years remain continuous, date parsing and recurrence arithmetic retain their existing numeric-year semantics, and no name-combination rules are part of the model.

The optional XML is `<namedyearcycle name="Great Age" epochyear="1"><year>First Light</year><year>Long Night</year></namedyearcycle>`. Old calendars load with no cycle, and saving/cloning preserves configured cycles. Its date masks are `$yn` (year name), `$yi` (one-based year within cycle), `$ya` (cycle number) and `$yc` (cycle display name). They expand to empty text without a cycle and work alongside regnal conditional branches.

Use `calendar set yearcycle create 1 "Great Age" "First Light" "Long Night"`, quoting names containing spaces. `yearcycle add <name>`, `set <number> <name>`, `remove <number>`, `epoch <year>`, `name <name>`, `show` and `clear` edit it through the normal calendar workflow. Year numbers are one-based. Invalid mutations leave the existing cycle intact; removing the last year is refused (use `clear`). Removing an earlier year shifts later indices and changes the cycle length deliberately. These metadata edits do not change the live date.

Calendar display masks support ordinary date tokens plus regnal tokens:

- `$rk`: regnal key with `@`, such as `@charles-iii`
- `$rs`: regnal short name
- `$rf`: regnal full name
- `$rn`, `$rN`, `$rt`, `$rT`: numeric, wordy, ordinal, and wordy ordinal regnal year
- `$rq`: canonical regnal reference, such as `RY20 @charles-iii`; outside a regnal period this falls back to ordinary year/era text
- `$rp`: readable regnal phrase, such as `20th year of King Charles III`; outside a regnal period this falls back to ordinary ordinal year/era text

Masks can branch on whether the displayed date is inside a regnal period with `$ir{<regnal text>}{<fallback text>}`. Branch contents may contain ordinary tokens, regnal tokens, and plain text, for example `$ir{$rt year of $rf}{$yo $EE}`. Nested conditionals are not supported; malformed blocks are left literal.

Regnal period builder commands live under `calendar set regnal ...`:

- `regnal list`
- `regnal add <key> "<short>" "<full>" <start> [<end>|open]`
- `regnal close <key> <end>`
- `regnal name <key> short|full <text>`
- `regnal start <key> <date>`
- `regnal end <key> <date|open>`
- `regnal remove <key>`
- `regnal preview <date>`

Period edits use the normal live-calendar structural confirmation path and validate the full period set before applying.

Admin time displays now expose the current `MudInstant`, calendar algorithm type, day-boundary type, authority location when set, and celestial ephemeris support. Admins can preview deterministic astronomical events with:

```text
time instant
time event sunrise <sun> [occurrence]
time event sunset <sun> [occurrence]
time event solarlongitude <sun> <degrees> [occurrence]
time event newmoon <moon> [occurrence]
time event fullmoon <moon> [occurrence]
time event visiblecrescent <sun> <moon> [occurrence]
```

Builders changing live calendars or clocks should preview and validate before closing the edit session, then watch for Discord fallback notifications after reboot/load cycles. Those notifications identify affected saved objects so humans can repair data that was made invalid by the definition change.

## Seeder Support
`TimeSeeder` installs the selected clocks and calendar package. Conventional packages default to UTC, with AEST and AEDT available for optional zone switches. Armageddon uses a nine-hour Zalanthan clock and ZST.

It asks for:

- in-game seconds per real second
- the calendar mode/package
- one or more clocks
- starting year
- additional package-specific choices, such as Middle-earth age selection

The `Armageddon` mode installs eleven weekdays, three 231-day months and a literal ordered list of 77 year names in the generic named year cycle. Year 1 begins on Ocandra, day 1 of Descending Sun, in Jihae's Anger, Year 1 of King's Age 1. The starting year is configurable (interactive default 1). Its clock has nine named hours, 60 minutes/hour and 60 seconds/minute; select speed 6 to reproduce ten real minutes/hour and 90 real minutes/day. The preset does not synchronise dates to Unix time. Unlike the legacy repair paths, its reruns preserve existing definitions, clock state, date and bindings, adding missing package members only. See [the source and adaptation](../Armageddon/Armageddon_Time_And_Celestial_Proposal.md).

The seeder includes stock calendars such as Gregorian, Julian, Roman, Tranquility, French Republican, Mission, Seasonal 360, and several Tolkien-inspired calendars.

The English Julian calendar anchors 1 January 2010 Julian on Thursday (index 3 in the Monday-first week). For example, 19 January 1511 Julian falls on Sunday. Earlier installations may use index 4. The seeder preserves installed calendars on rerun. Before correcting a matching legacy anchor, check local weekday rules and recurring events. Changing the anchor changes weekday labels without moving stored dates or advancing the clock.

It also includes deterministic astronomical and historical approximation packages:

- Islamic Hijri
- Hebrew
- Old Persian
- Babylonian
- Chinese Minguo
- Chinese lunisolar
- Korean modern/Dangi
- Korean lunisolar
- Japanese modern/Koki
- Japanese lunisolar

Those packages use Latin1-safe romanised aliases and descriptions. The lunisolar and historical packages are deterministic approximations for engine repeatability; they do not implement manual observation ledgers, local weather-dependent official decisions, or historically variable human authority rulings.

The seeder is repair-capable for canonical stock time data. When a later rerun installs another calendar package, it adds the selected clock/calendar links to existing shards without removing older shard calendar assignments; zone time-zone links are reconciled per clock. Other seeders rely on at least one clock and calendar being present.

Seeder regression tests cover all stock `TimeSeeder` modes, including XML shape, runtime loading of generated clock/calendar rows, non-seven-day week packages, decimal clocks, Middle-earth multi-calendar output, idempotent reruns, and additive calendar/clock package reruns against existing shard/zone bindings.

## Integration Points
The time and date system is used broadly across FutureMUD:

- rooms, zones, and shards expose local calendars, clocks, and time zones
- celestial objects use calendars and clocks for sky positions and cycles
- climate and weather controllers use clocks and time zones for weather progression; manual clock/date changes invalidate affected future weather schedules and rebase their daily reading keys without rewriting issued character forecasts (see [Weather forecasts](Weather_System.md))
- economies use calendars, clocks, and time zones for financial periods and recurring policy events
- clans use calendars and recurring intervals for pay cycles and elections
- shoppers, jobs, property leases, hotels, stables, and estate systems use recurring intervals and mud datetimes
- effects can schedule expiration or behavior with date/time listeners
- FutureProg schedules use recurring intervals and persistent `MudDateTime` references
- player presentation uses clocks, calendars, timepieces, and perception checks

## Invariants And Implementation Notes
These are important rules to preserve when changing the system:

- Clocks must load before calendars.
- Calendars should use their feed clock for current `MudDateTime` unless a caller explicitly supplies another clock.
- Non-primary `MudTime` day rollover must be applied to `MudDate` exactly once.
- A parsed time with an explicit time zone is local wall time in that time zone.
- `MudDateTime.Never` must be safe to copy, compare, convert, display, and use in FutureProg dot references.
- Calendar weekday math must use `Weekdays.Count`, not a hard-coded seven-day week.
- Intercalary non-weekday additions and removals must match both generated month behavior and yearly weekday counts.
- `MudDate` copies must preserve generated-year weekday state.
- `MudTime` construction should go through the named factories so datum conversion and local wall-time construction remain explicit.
- Temporal listener target values must be normalised to the clock's primary time zone before due-time comparisons or clock listener creation.
- Temporal listeners consume repeat counts only after successful payload firing.
- Ordinal recurrence calculations must use generated calendar data rather than Gregorian month/week assumptions.
- Persistent scheduling should store recurrence/reference data and recreate listeners rather than expecting listeners themselves to persist.
- Stored-value fallback helpers must be used for persisted round-trip strings that may have been invalidated by builder edits.
- Fallback reporting must be no-throw; bad telemetry should never prevent the owning object from loading.
- Missing calendar algorithm/day-boundary XML must continue to load as fixed-month, clock-midnight calendars.
- `MudInstant` must remain additive over existing calendar/clock state; existing persisted mud date/time strings stay valid and are not replaced in-place.
- Calculated and astronomical calendar algorithms must produce deterministic generated years from authored metadata without storing generated years or observation ledgers.
- Regnal period keys are immutable calendar-local identifiers. Display names can change without invalidating canonical `RY<number> @key` input.
- Regnal periods may have no gaps or overlaps after the first regnal period starts. At most one period may be open-ended, and an open-ended period must be last.
- Regnal year one begins on the period start date. Later regnal years begin on that same calendar month/day anniversary where the generated year supports it.
- Regnal display must fall back to ordinary year display whenever a base date is outside every configured regnal period.

## Test Coverage
The normal unit-test suites now include focused coverage for:

- `MudTime` factory validation, parsing, copy behavior, and primary-time day rollover
- `MudDate`, `MudDateTime`, `MudTimeSpan`, calendar weekday math, intercalary weekday edits, and `Never` safety
- recurring interval parsing, descriptions, round-trip text, forward/backward search, high ordinal weekdays, exact-month skipping, and "or last" fallback
- runtime listeners, including future non-primary-timezone targets, interval extension helpers, and FutureProg date/time helper functions
- clock, time-zone, and calendar builder command paths for high-value edits
- `MudInstant` storage, ordering, conversion, and legacy backfill
- legacy calendar XML loading without an algorithm element
- regnal period XML loading/saving, legacy empty-period loading, display fallback, `$ir{}` branch behavior, canonical parser forms, future projection, and builder continuity validation
- fixed, calculated, and astronomical calendar algorithm generation
- astronomical event solver nth-next behavior and supported solar/lunar/visible-crescent events
- FutureProg celestial event function registration with nth-next overloads
- stored-value fallback behavior and Discord admin notification payloads
- every seeded clock/calendar package produced by `TimeSeeder`, including runtime loading and idempotent reruns for the new astronomical/historical modes

## Current Limitations
The system is flexible, but there are areas where current support is incomplete or intentionally narrow:

- calendar editing is broad but still deliberately command-oriented; there is no graphical calendar designer or bulk import/export workflow
- individual timezones have fixed offsets. Annual zone rules have no start or end year. Use dated switches to model limited historical periods.
- recurring interval text is richer than the legacy compact form, but it remains a focused recurrence grammar rather than a general cron system
- listeners are in-memory runtime helpers, so persistence must be implemented by the owning subsystem
- cross-calendar conversion is based on each calendar's current date anchor, which is useful for live worlds but should be treated carefully for historical absolute chronology
- `MudTimeSpan` month and year components are calendar-like approximations until applied to a concrete `MudDateTime`
- major structural edits rely on fallback notification and human repair rather than a bulk migration wizard
- astronomical calendars currently use deterministic approximations rather than observational or jurisdiction-specific historical calendars
- visible crescent detection is geometric and deterministic; it deliberately ignores manual sightings and weather

## Future Work
Useful extensions include:

- builder-facing calendar import/export tooling for XML definitions
- additional recurrence validation previews and builder-facing schedule explanation tools
- a schedule inspection command that shows active listener state alongside persistent recurrence state
- more FutureProg helper functions for calendar math, such as `daysbetween`, `monthstart`, `monthend`, and `weekdayname`
- stronger validation for calendars linked to shards, zones, celestials, weather controllers, economies, and clans before deletion or major edits
- an admin repair/report command that enumerates stored time strings that would currently trigger fallbacks

## Calendar precision and deferred design

All six algorithm families exist: fixed months, tabular lunar, calculated Hebrew, solar-equinox, astronomical-lunar and East Asian lunisolar. Their names do not all imply ephemeris-driven calculations. The [calendar algorithms](../../MudSharpCore/TimeAndDate/Date/CalendarAlgorithms.cs) currently implement `solar-equinox` leap years using a deterministic 33-year cycle; `TargetLongitude` is stored/displayed metadata, not an event-solver year boundary. `astronomical-lunar` uses the mean 29.530588853-day synodic period. East Asian lunisolar uses mean month lengths with fixed Metonic leap-year/month placement, rather than winter-solstice/principal-solar-term evaluation. The independent event solver supports queries and sunrise/sunset boundaries; it does not change those month/year algorithms into ephemeris-based ones.

The completed calendar-refactor plan is consolidated here with its unfinished precision requirements preserved: ephemeris-derived solar year/lunar month starts, East Asian solstice/principal-term leap-month determination and jurisdiction-specific observation/confirmation ledgers remain deferred. Persisted builder boundaries support midnight, fixed clock time, sunrise and sunset; the reserved `AstronomicalEvent` boundary value is not available for builder persistence. A future observation ledger should record or override deterministic predictions, not make official dates depend on ambient weather. These are outstanding designs, not delivered accuracy guarantees.
