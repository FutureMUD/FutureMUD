# Terrain hazard trials

These are observations from isolated local test worlds on 15 December 2026. They give builders a starting point for tuning. No particular time to collapse or death is guaranteed.

## How the trials ran

A seeded development world and a separate copy used `EnvironmentalExposureMode Enabled` and the natural and fantasy exposure catalogues. A loopback Telnet session exercised builder commands, movement prompts, climbing, room output and visibility. An instrumented local server created subjects, placed them at controlled starting points and sampled the running game on its main thread. A restart checked saved settings. The instrumentation and temporary fixtures are separate from the engine.

Timing subjects were non-administrator human NPCs made from a seeded human template with the full living health model, 175 nominal hit points, a pain limit of 200 and no metabolic needs. The trials used normal game time, exposure, wounds and heartbeat processing. Actors differed in natural protection and recovery. Teleportation established the starting condition or isolated a single effect. Where a swimmer escaped, the subject used a normal movement command. No player reaction time was added.

## Lava

Two shallow pools used the stock `lava` and `infernal lava` liquids. A third used `shallowwatercave` with infernal lava. The flesh reactions apply heat damage and pain at full-area rates of 12 and 18 per second respectively. The standing water surface leaves part of the body clear. Both liquids persist until removed.

Three pairs of initially unwounded humans started swimming at the surface. Times below are the first observation of unconsciousness in elapsed seconds, rounded to the nearest second. Each pair had one subject in each liquid.

| Trial | Lava | Infernal lava | Infernal pool |
| --- | ---: | ---: | --- |
| 1 | 49 | 31 | Open |
| 2 | 52 | 33 | Cave |
| 3 | 48 | 30 | Open |

In a separate uninterrupted open-pool trial, a human lost consciousness at about 27 seconds, sank at 31 seconds, showed hypoxia by 4 minutes and died at about 17 minutes 51 seconds. Both burns and oxygen deprivation were present. The nominal hit point figure alone cannot predict the time of death in this health model.

### Getting out and removing the liquid

- One swimmer immediately moved north and reached shore in about seven seconds. Roughly 122 mL of infernal lava remained. The swimmer lost consciousness about 31 seconds after first contact, on land.
- Another reached shore in about seven seconds, finished moving at eight seconds and used `spill flask self` at about twelve seconds. The open flask held 236 mL of clean water. By thirteen seconds the retained liquid was water. After controlled relocation clear of the runoff at fourteen seconds, recorded wound damage stayed at 86.15 through the end of the 70-second observation. An arriving bystander on the contaminated beach also received burns.
- In a separate controlled wash, moving a contaminated subject into clean water and allowing the normal pool refresh to run replaced the retained lava. Damage then stayed unchanged through 90 seconds. Immediate immersion and the next refresh need not coincide.
- The player command accepted `spill flask self 50ml` and left 78.81% of a full 236 mL flask. A zero dose and a closed vessel were refused. `clean self` directed a wet character to the rinse command.

An escape route should lead to clean water and a place to move away from runoff. Allow for impaired movement, other held items, clothing layers, and the delay before a player reacts. The observed full-flask rinse was on bare skin. Test the actual outfits players are likely to wear.

## Ground and equipment

| Test | Observed outcome |
| --- | --- |
| `terrain set groundhazard burning 3 3` | In about eleven seconds, exposed standing feet took 0.35 damage in one trial. A prone subject took 15.61 in a separate trial with the same rates. Flying clear of the ground caused no injury. |
| Ordinary leather boots | The wearer took 0.29 damage on the hot ground and the boots took none. The stock material transmitted heat fully and the clothing damage profile gave burning zero weight. |
| Test boots made from felt | With 0.7 thermal transmission and a burn-susceptible clothing profile, the wearer took 0.19 and the boots took 0.55 on the same ground. These were different subjects. |
| `terrain set groundhazard slashing 0 8` | A stationary subject took no damage. A barefoot crossing caused 0.20 damage after natural armour converted the injury to crushing. An intact pair of boots took 0.29 and its wearer took none. |

These are small individual samples. Check both the material's transmission and the item's damage profile. Inspect the resulting wounds because armour can change the final damage type. Re-test prone, incapacitated and supported postures before placing a hazard on a mandatory route.

## Adaptation and flight

A body-scoped [Exposure Resistance merit](../Builder%20Guides/Environmental_Exposure_Builder_Guide.md#exposure-resistance-merits) on the test race selected `LiquidContact,GroundContact`, category `heat` and multiplier `0`. Heat from ground and liquid caused no injury. The wearer still carried liquid and still took physical injury on sharp ground. The configured burn-susceptible boots failed after about 18 seconds in infernal lava while the wearer remained uninjured. The grant survived a server restart. Removing it restored ordinary contact injury.

One standing human made four visits of approximately twelve seconds each to the same `burning 3 3` ground. Additional wound damage was 0.319 before the grant, 0.161 with multiplier `0.5`, zero with multiplier `0` and 0.317 after removing the grant. The subject returned to a safe room between visits.

A flying subject crossed the surface under its own movement and stayed free of liquid and damage for more than 30 seconds. `land` warned of the hazardous liquid. `land !` allowed entry and the adapted subject acquired a film. Heat resistance alone offers no protection against drowning.

A separate trial reproduced a swimming prompt during low flight between two adjacent liquid surfaces. After correcting the transition, an unprotected flier crossed from water to infernal lava and back without a prompt, wetness or damage. On a second pass, `land !` changed flight to swimming and burns began. The subject swam west to clean water in about nine seconds from landing. The retained lava was replaced by water about fourteen seconds after arriving, with no further injury over the remainder of the observation.

## Movement, perception and warnings

- A custom liquid warning appeared when entering a murky current from ordinary water. An automatically detected hazard warned before entering lava. Confirmation allowed the move. A supported shallow ford used wading and deeper water used swimming.
- On `talltrees` terrain, `climb trees`, `climb up` and the descent used the normal layers. Room titles and scans displayed authored phrases such as `among the pillars` and `atop the pillars`.
- Opaque `silt Small opaque norun` slowed a running traveller to a wade. Prone and standing postures worked. A small dropped item was concealed from an ordinary observer and became visible when the opaque setting was removed. Privileged sight can bypass this test.

## Limits and follow-up

The samples capture local server behaviour. They do not establish production throughput or a balanced population distribution. In one paired trial a minute healing heartbeat took 6.81 seconds and the longest sampling interval was 7.16 seconds. The other two pairs had maximum gaps under 1.7 seconds. The earlier repeated exposure advances during a single immersion refresh were corrected and have a regression test. Heavy wound processing remains a separate performance consideration.

For a new world, start with the [terrain and room workflow](../Builder%20Guides/Room_Building_Builder_Guide.md), the [ground contact settings](../Builder%20Guides/Environmental_Exposure_Builder_Guide.md#ground-contact) and [liquid entry warnings](../Builder%20Guides/Materials_Liquids_and_Gases_Builder_Guide.md#liquid-entry-warnings). Repeat the trials with that world's actual races, health models, clothing, gear damage profiles and travel times before fixing rates.
