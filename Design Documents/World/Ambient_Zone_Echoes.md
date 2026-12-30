# Ambient zone echoes

An optional ambient cycle gives an occupied location one brief observation at a time. Configure a zone, its participating areas and three levels of text. A large common collection can serve many districts without making the local details rare. The service reuses the normal game heartbeat, static strings, perception checks and zone variable register. A world without the index has no ambient heartbeat subscription.

Use a scheduled FutureProg for a dated occurrence, a discovery with side effects or a scripted exchange. Use a weather controller for changes in weather and the controller's own flavour text. Ambient observations grant nothing, run no progs and make no changes to a location.

## Provisioning a world

A private content package can supply the following through the existing static string and registered variable stores. No new database tables or migrations are required.

1. Register a **text** variable named `ambientcycle` on **zone**, with empty text as the default. Reserve it for this service.
2. Add one static string for each bank. A bank called `Coast` is stored as `AmbientEchoes.Coast`. Use short names without spaces or pipes, leaving room for the prefix in the 50-character key. Each value must fit in the database text column.
3. Add the static string `AmbientEchoes` with `off` as its value until the banks are ready. Create these keys in the world package before startup. The in-game editor replaces existing keys.
4. Activate the index with the real zone, area and room overlay package IDs. Treat filter IDs and season names as game data. Check them against the target world as part of the package rehearsal.

For example, suppose the coast is zone 11 and its two harbour areas use the current overlay package 41. Give the index these three lines.

```text
zone|11|360|660|30|20|30|50|Coast
area|17|41|Harbour|Pier
area|18|41|Harbour|Beach
```

| Row | Fields in order |
| --- | --- |
| `zone` | Zone ID, minimum seconds, maximum seconds, weather gap in seconds, general weight, regional weight, local weight, general bank |
| `area` | Area ID, package ID or `*`, regional bank, local bank |

Each zone must have at least one area. Start another zone with another `zone` row. A room must belong to that zone and a listed area. The **first matching area** wins, including its package check. A package ID permits all revisions of that package. Use a separate package to retire the old ambience during a landscape replacement. Use `*` only if the area should sound the same across packages. Observers previewing an overlay other than the current one are excluded.

The interval is an inclusive integer range from 30 to 86,400 real seconds. The gap is 1 to 3,600 seconds. Each weight is an integer from 1 to 1,000. The three tier weights need not sum to 100.

## Authoring the banks

Store one observation per line. The fields are a stable numeric ID, weight, motif, sense, conditions and the actual sentence. Here are four small example bank values. Split them as shown. Supply many more entries for normal play.

**AmbientEchoes.Coast**

```text
1|1|swell|ear|-|A low roll of sound comes up out of the sea.
2|2|horizon|eye|sky time=dawn,dusk|A pale strip separates the water from the sky.
3|1|swell|feel|-|A slow pulse passes through the ground.
```

**AmbientEchoes.Harbour**

```text
4|1|timber|ear|-|A deep creak travels the length of the waterfront.
5|2|rigging|ear|wind|The wind finds a high note in the rigging.
```

**AmbientEchoes.Pier**

```text
6|1|timber|eye|open|Salt picks out the grain of the boards.
7|1|swell|ear|-|Water slaps the underside of the landing.
```

**AmbientEchoes.Beach**

```text
8|2|sand|eye|open season=summer|Dry sand lies in pale ripples above the tide mark.
9|1|swell|ear|-|A long hush of shingle follows the retreating wave.
```

- IDs are positive 32-bit integers, unique across distinct referenced banks. The same bank may appear in many rows. Keep its IDs stable when changing wording. Give a different observation a new ID.
- Motifs are case-insensitive labels up to 40 characters. Use the same label for related ideas across banks. Weights are relative within the eligible part of a bank.
- `ear` requires hearing. `eye` requires vision and usable illumination. `feel` is reserved for pressure or vibration that any awake ground-level listener could notice. There is no separate smell or contact test. Keep each line to a single sense.
- Use a single plain-text sentence or short passage of at most 500 characters. Pipes divide fields. Control characters, angle brackets and braces are rejected. Do not include colour codes, replacement tokens or emotes. Blank lines are ignored.
- `-` means no additional conditions. Otherwise separate clauses by spaces. **All** clauses must match. Commas within a value allow alternatives. Each key may appear only once. Use numeric IDs for terrain, weather and room.

| Condition | Meaning |
| --- | --- |
| `open` | Outdoors |
| `cave` | Indoors with no natural light |
| `shelter` | Climate-exposed interior |
| `sky` | Outdoors and the current weather does not obscure the sky |
| `wind` | Outdoors with at least an occasional breeze |
| `time=dawn,morning,afternoon,dusk,night` | Any listed room time of day. Choose the relevant subset |
| `season=summer,autumn` | Controller season name, compared without case |
| `weather=7,8` | Outdoors and the actual current weather event matches, including a room override |
| `terrain=12,15` | Terrain on the current overlay |
| `room=31,38` | Only the named room IDs within the bank's coverage |

Sky visibility does not ensure daylight or line of sight to a distant feature. Combine it with the appropriate time, terrain or room. Weather names in a description do not create conditions. Do not assume a particular item, actor or event is present. Test the least permissive combinations, including an obscured sky, covered rooms and a listener relying on hearing alone.

## In-game maintenance

Use `show staticstring AmbientEchoes` to inspect the index and `show staticstring AmbientEchoes.Pier` to inspect a bank. A high administrator can use `editstaticstring AmbientEchoes.Pier` to replace the bank. End the editor with `@` on a line by itself. Keep a copy of the previous text. Use `editstaticstring AmbientEchoes` with the single word `off` to suspend all zones.

An edit checks the proposed configuration before saving. Structural errors report the affected bank and row where available. Enabling the index checks referenced banks, the register, zones and areas. An unreferenced bank can be prepared while disabled. Filter names and numeric IDs can describe future content and receive syntax checks only. A malformed active configuration supplied outside the editor disables the service on load and emits a diagnostic. Saving a valid configuration reloads the service, including weather subscriptions. Reload after adding a new weather controller.

## Delivery, persistence and verification

The ten-second heartbeat compares UTC deadlines. The first check on or after a deadline makes one attempt per due zone. Only connected player characters supply locations. There is no scan of all rooms or NPCs. A player must be awake, conscious, out of stasis and combat, on the ground layer, in the active controller and outside an editor, other subcontext or sensitive input. Each occupied eligible room selects one line using the available senses. Only occupants who can perceive that line receive it. A missed message is discarded.

The zone draws a weighted order of the three tiers without replacement. It tries them in that order, sharing already chosen lines with other compatible rooms during the same pulse. Within a tier, line weights apply after filtering. Selection excludes the preceding pulse and avoids up to eight recent entries per bank where alternatives allow. Motifs from the latest two entries of each applicable bank are avoided when possible. The history is shared by the zone, bounded to 256 line IDs. It does not track individual players or promise that everyone in a region receives a message.

A controller weather announcement suppresses the next ambient attempt in rooms that normally receive it for the configured gap. The gap is local, looks back at announcements and cannot predict the next weather event. Rooms that receive no outside messages retain their own ambience. Weather suppression is transient. On successful delivery the existing save path records the next Unix deadline, size of the last pulse and recent IDs. Empty attempts do not dirty the register. A valid future deadline resumes on load. New, corrupt, expired or implausibly distant deadlines start with a fresh interval. A crash before a save can lose the latest change. There is no catch-up broadcast.

For a disposable rehearsal, use a 30-second fixed interval, an ordinary player pair in a participating room and a third listener outside the zone. Check shared delivery, sleep, changed area, an invalid edit, suspension and reactivation. Repeat with ordinary timing, save and restart before a future deadline, then check the time and history. Keep the accelerated settings out of the delivery package.

The relevant source is [the catalogue parser](../../MudSharpCore/Construction/AmbientEchoCatalogue.cs), [selection and saved state](../../MudSharpCore/Construction/AmbientEchoCycle.cs), [runtime delivery](../../MudSharpCore/Construction/AmbientEchoService.cs) and [the focused tests](../../MudSharpCore%20Unit%20Tests/AmbientEchoTests.cs).
