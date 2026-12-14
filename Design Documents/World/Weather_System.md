# Weather forecasts and hazardous weather

## Builder and player workflow

`weather` retains its current-conditions output. `weather forecast` presents a narrative outlook; `weather forecast table` presents the same remembered reading as a table. Today is divided into astronomical parts of the day, followed by daily outlooks, approximate temperature ranges, winds, and possible hazards. Older readings identify when they were made and rebase their period labels when recalled.

A new observation requires visible outdoor conditions: outdoors, through windows, or in a climate-exposed interior, above water. A character may recall an existing reading indoors. There is one quality check per character, weather controller, and controller-local game day. Changing views, logging out, restarting, or changing the actual weather does not reroll that reading. A new outdoor observation on a later day replaces it; indoor recall is available within its recorded horizon.

`WeatherForecastCapability` is a static capability check, analogous to exact/vague time knowledge. `WeatherForecast` is the quality check. Standard skill packages install **Meteorology** and bind these checks to it; other skill setups can bind their own trait expressions. Existing installations without these checks load disabled expressions (`0`) so adding the engine feature does not silently grant knowledge. Configure the expressions or install/configure an appropriate skill before enabling forecasts in such a world.

Quality changes the interpretation, not the scheduled weather. Difficulty and uncertainty increase with distance. Failed readings can substitute climate-compatible weather and temperature estimates, so a confidently presented outlook can be wrong. The saved effect contains the resulting interpretation; it never exposes exact transition times, strike targets, or damage rolls.

### Weather transition and flavour text

The climate model's `echoticks` sets the minimum number of unchanged-weather minute ticks between flavour echoes. Once that interval passes, the controller rolls `echochance` each eligible minute. A non-empty flavour echo restarts the interval.

Use `weatherevent set transition <from> <text>` on the arriving event. Quote a source name containing spaces or enter its ID. The text lookup tries the old event, its direct `countas` event, then the arriving event's default. `weatherevent set transition none <from>` removes an override. The climate model sets which transitions can occur and their relative weights. Flavour lines belong to the current event and have their own weights.

## Authoritative schedule

If a scheduled event cannot be resolved and the forecast has no replacement event, forecast generation reports the missing event ID. This check leaves weather sampling and the random sequence unchanged.

New weather controllers adopt the first climate season's celestial and its clock/primary timezone when that celestial exposes a time context. This supports nine-hour templates even when an unrelated 24-hour clock is first in the world. Loaded controllers keep their saved clock and celestial.

Creating a weather controller requires an initial weather event permitted for its current season and local time of day. If the regional climate has no such event, creation returns a builder error without inserting the controller or subscribing it to clock/heartbeat updates. Add a permitted event to the climate before retrying; creation does not override event time restrictions.

For a terrestrial model, use `clm set season <season> initial <event|none>` and `clm set season <season> fallback <event|none>`. Each preference belongs to a weather event with a configured change chance in that season. A new controller tries the initial choice, then the fallback, then the existing weighted draw, skipping time-ineligible choices. A forced change with no permitted outgoing transition tries the fallback before the draw. Ordinary transitions keep their authored weights. Neither preference replaces a saved current event on restart. The analyzer uses the same order. An inaccurate reading samples possible weather independently of both preferences.

The season-event `Transitions` XML root stores optional `initial="true"` and `fallback="true"` attributes. Existing definitions retain weighted selection. Cloning a climate or season copies both preferences. Editing them invalidates future checkpoints without replacing issued readings.

Each weather controller owns a rolling queue of climate-processing checkpoints. `weathercontroller set forecast <days>` configures its horizon from 1 to 30 local game days; the default is 7. Growing the horizon extends the existing future. Shrinking it limits what is shown without discarding an already scheduled future.

Queues are limited to 200,000 checkpoints. Horizon settings that would exceed this limit are rejected. If a later clock or climate-interval edit makes the configured horizon too large, live weather continues one checkpoint at a time and player forecasting remains unavailable until the configuration is reduced.

The controller uses a private, version-stable random stream to select weather and temperature drift. Ordinary minute processing consumes those exact checkpoints. Forecast queries may extend the queue, but never advance clocks, deliver echoes, strike targets, wet items, or invoke world effects. Additional hourly samples describe persistent conditions and daily temperatures when climate checkpoints are far apart.

The queue, random state, current-state validation data and minute anchor are stored in `WeatherControllers.ForecastState` (`LONGTEXT`); the horizon is stored in `ForecastHorizonDays`. Invalid or incompatible queues rebuild from current durable weather. There is no offline tick or damage catch-up. Character readings use the persistent `WeatherForecastReading` effect.

Future astronomy samples the controller's own celestial frame and geography. Physical Sun, PlanetaryMoon, SunFromPlanetaryMoon and PlanetFromMoon frames retain their existing time-of-day authority; authored rail/scripted celestials use their pure future evaluator. Controller timezone, nonstandard day lengths and opposite-hemisphere season shifts remain authoritative. Climate analysis shares weighted selection and supplies its own random stream for temperature drift; authored celestials are also supported by analysis.

Forced weather, freezing/unfreezing, relevant builder changes, authored celestial activation and administrative clock or calendar-date changes invalidate the affected future. Calendar date edits also rebase the daily reading key. Issued readings remain memories of the old prediction. The stock hazard updater clears saved schedules for changed climate models. Tools that directly edit weather definitions in SQL must likewise clear affected `ForecastState` values or use the runtime builder paths.

## Combinable event behaviours

Both `simple` and `rain` events support the optional `Hazards` element in their existing XML. Missing metadata means harmless legacy weather. Rain remains a rain subtype when cloned or saved, including its liquid and normal soaking/puddle behaviour.

Use `weatherevent edit <event>` followed by these settings:

| Setting | Meaning |
| --- | --- |
| `forecast <description>` | Short forecast phrase, such as `thunderstorms` |
| `warning <text|none>` | Extra forecast hazard phrase, including a dangerous rain liquid or another authored risk |
| `impact chance <0..1>` | Independent per-minute probability for each exposed outdoor character and loose item |
| `impact damage <type> <damage> <pain> <stun>` | Crushing, piercing, slashing, chopping or shrapnel with non-negative amounts |
| `tremor chance <0..1>` | Probability of a regional ground pulse each game minute |
| `tremor difficulty <difficulty>` | Balance difficulty, or Automatic for a felt tremor without knockdown |
| `resonance chance <0..1>` | Probability of a regional sensory pulse each game minute |
| `resonance audible <yes|no>` | Require hearing above water (default yes) |
| `resonance volume <volume>` | Use the room hearing profile and native listening check at this volume (default Loud) |
| `resonance indoors <yes|no>` | Also reach protected interiors (default no) |
| `resonance trait <trait|none>` | Set the resistance trait or clear it and disable the penalty |
| `resonance difficulty <difficulty>` | Resistance difficulty, initially Normal |
| `resonance penalty <amount> <seconds>` | Positive magnitude of general activity penalty on failure, lasting 1–3600 real seconds. Zero magnitude for messages only |
| `resonance filter <prog|none>` | Boolean character prog for susceptibility and wards. A missing configured filter or false result excludes the character |
| `resonance text <prog|none>` | Text character prog for a personal message, falling back to the echo |
| `impact echo <text>`, `tremor echo <text>`, `resonance echo <text>` | Direct message to an affected character |
| `atmosphere <gas>` / `atmosphere none` | Temporary ambient gas override |
| `lightning chance <0..1>` | Local-strike probability per outdoor cell per game minute |
| `lightning atmospheric <0..1>` | Flash/thunder probability when no local strike occurs |
| `lightning damage <damage> <pain> <stun>` | Electrical injury channels for a direct hit |
| `lightning targets <ground> <character> <item>` | Relative weights among available target categories |
| `lightning ground <0..1>` | Ground-level splash fraction; zero disables splash |
| `lightning distance <0..100>` | Thunder propagation distance budget |
| `lightning flash <text>` / `lightning thunder <text>` | Configurable echoes |

Lightning uses ordinary electrical wounds and health processing. Direct targets include exposed characters and loose items. Contained/carried items, submerged targets and targets underneath larger shelter are excluded. Protected interiors, including windows and climate-exposed interiors, do not receive direct strikes. A ground hit can injure exposed ground-level occupants/items according to the configured fraction. Visual flashes obey perception; thunder uses the existing bounded topological sound propagation. Hazard ticks run only for the cell's effective controller, preventing inactive area/zone/terrain controllers from applying duplicate effects.

Atmosphere resolution is: applicable explicit atmosphere effect, then exposed weather gas, then the permanent overlay atmosphere. Weather affects outdoors and climate-exposed interiors; windows and sealed interiors retain their atmosphere. Leaving the event or changing controllers restores the underlying atmosphere without rewriting overlays. Submerged breathing still uses the terrain's water fluid, and ambient gas contact excludes underwater layers. Environment/effect transitions settle prior exposure before refreshing affected cells.

### Physical and sensory hazards

The three new probabilities default to zero. Use the same controls on simple and rain events. Falling solids use normal wounds and armour on a random body part. Underwater targets and targets under sufficiently large cover are excluded. Held and contained objects are excluded from independent impacts. Use the existing `residue` setting to leave a material on exposed surfaces. Impacts do not spawn items or change the precipitation history by themselves.

The effective weather controller rolls tremors and resonance once each per game minute, independently of the climate transition interval. The same pulse visits each matching room and each character at most once. These effects are regional, so neighbouring rooms do not relay overlapping echoes. A different local event suppresses them. The local override does not schedule its own pulses.

Ground-level characters feel tremors indoors and outdoors. Flying, swimming, climbing, zero gravity and suspended physical contact exempt a character. Upright recipients check `AvoidFallDueToWind` at the configured difficulty and suffer an ordinary knockdown on failure. Existing posture, mount and vehicle rules handle the displacement.

Resonance reaches outdoor and climate-exposed rooms by default. An audible pulse respects hearing and excludes submerged listeners. A non-audible pulse can represent a supernatural influence. Apply the character filter before sending any message. Author filters and text progs as queries. A nonzero penalty requires a trait for `ResistMagicSpellCheck`. Failed resistance causes temporary disorientation. Repeated pulses neither stack nor extend the active penalty.

Disorientation saves with its remaining scheduled duration. Audible pulses use the room hearing profile and the listener's `GenericListenCheck` at Distant proximity. A failed listening check suppresses both the message and penalty.

Both forecast views collect distinct warnings across **all interpreted samples** in the period, even when the dominant description is calm. They automatically identify lightning, hazardous air, falling debris, ground tremors and unusual resonance. Add `warning` for the specific danger of a rain liquid or other event. The forecast never executes pulse progs, selects victims or rolls for impacts.

## Stock installation and preservation

The Weather Seeder offers `install` for a fresh catalogue and an explicit `hazards` update for an existing world. Fresh installation includes hazard variants automatically. The update builds a disposable in-memory canonical reference, normalizes generated event/season/liquid identities, and adopts only matching legacy stock definitions. It records climate-graph ownership in `SeederManagedRecords`. Custom climate graphs and unowned naming collisions are reported and preserved; controller assignments, regional temperatures and rain/puddle preferences are retained.

Heavy/torrential rain variants receive lightning in non-polar stock climates. Entry weights allocate 8% of eligible transition weight to thunderstorms. In arid B climates, dry strong-wind/gale states allocate 8% to ordinary dust and 1% to choking dust. These variants preserve their base precipitation, wind and temperature values. Stock lightning has a 0.00002 local-strike chance and 0.0005 atmospheric chance per cell per game minute, damage/pain/stun of 150/150/200, target weights 90/5/5 and a 0.2 ground splash fraction. These are gameplay defaults, adjustable per event.

`dusty air` counts as the stock breathable atmosphere and carries the inhaled Weather Dust Irritant drug. `choking dust` does not count as breathable air. Both reuse existing respiratory/drug systems; dust installation requires the stock `Breathable Atmosphere` gas (or legacy `air`). Local respiratory protection and authored material/exposure rules remain separate configuration.

## Verification ownership

Implementor weather-statistics CSV exports encode all text columns and metadata as spreadsheet-safe cells. Formula prefixes, including those after leading whitespace, receive a leading apostrophe; CSV quoting preserves embedded commas, quotes and line breaks. Numeric measurements retain their invariant numeric representation, including negative temperatures. This export protection does not restrict builder names in the game.

Shared XML/RNG contracts belong to `FutureMUDLibrary Unit Tests`; controller playback, persistence, daily readings and lightning routing belong to `MudSharpCore Unit Tests`. Stock hazard adoption and long climate simulations belong to `MudSharpCore Climate Tests`. Seeder workflow/replay and snapshot contracts remain in `DatabaseSeeder Unit Tests`. Native MySQL/Telnet evidence and limitations are recorded in the [weather verification report](Weather_Verification.md).

## Seeder timing and fictional setting climates

Fresh WeatherSeeder installs resolve a supported daylight celestial and its feed clock. Conventional seasons scale with its celestial year, hourly temperatures are periodic samples of day fraction, and multi-day drift periods use the clock's minutes per day. Literal-minute tick intervals remain minutes. The seeder refuses an existing weather catalogue; neither rerun refusal nor the hazards update retimes existing seasons or temperature tables. See the [WeatherSeeder guide](../Seeding/Seeders/WeatherSeeder.md).

The optional [Armageddon setting weather](../Seeding/Seeders/ArmageddonSettingSeeder.md#regional-weather) adds four unassigned fictional climate templates with nine 77-day seasons and nine-hour heating. It uses the existing terrestrial transition model and shared dry/dust events; no persistence or public climate-interface changes are needed.


## Local weather and dry residue

`setroomweather(room, weatherId)` applies one saved local room effect; zero clears it. Local weather supplies current conditions, room addenda, wind, light and exposed atmosphere, without changing the regional controller, forecast or temperature baseline. Regional weather echoes are suppressed while the local effect applies. The effect does not run a separate event scheduler; setting-specific progs supply any periodic work. Events requiring their own five-second work are refused by the prog helper.

Weather events optionally deposit a solid residue through native surface state: `residue <solid> <mass-per-game-minute> <maximum-mass>` (for example `residue dust 0.1g 5g`), or `residue none`. Exposed outdoor/climate-exposed bodies, carried/worn equipment and loose room items receive bounded deposits; underwater or sheltered recipients are excluded. Dry deposition marks the native state changed, preserving existing surface descriptions, weight, persistence and cleaning. Leaving the weather stops deposition but does not clean the recipient. Dust and sand use ordinary native solids with `(dusty)` and `(sandy)` residue descriptions; no new material category or hygiene system is introduced. Fresh stock dust variants use 0.1g per game minute capped at 5g when the core sand material and kilogram unit exist. Existing owned event definitions retain builder customisation.


`depositroomresidue(room, materialId, amount, maximum)` invokes the same dry-deposition routine directly, in base mass units, without requiring a regional controller. The Armageddon source-specific NPC controller uses this action for its moving storms; its local weather event therefore has no automatic residue dose and cannot double-apply from regional processing.
