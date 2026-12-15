# Terrain hazard trials

These are observations from isolated local test worlds on 15 December 2026. They give builders a starting point for tuning. No particular time to collapse or death is guaranteed.

## How the trials ran

A seeded development world and a separate copy used `EnvironmentalExposureMode Enabled` and the natural and fantasy exposure catalogues. A loopback Telnet session exercised builder commands, movement prompts, climbing, room output and visibility. An instrumented local server created subjects, placed them at controlled starting points and sampled the running game on its main thread. A restart checked saved settings. The instrumentation and temporary fixtures are separate from the engine.

Timing subjects were non-administrator human NPCs made from a seeded human template with the full living health model, 175 nominal hit points, a pain limit of 200 and no metabolic needs. The trials used normal game time, exposure, wounds and heartbeat processing. Actors differed in natural protection and recovery. Teleportation established the starting condition or isolated a single effect. Where a swimmer escaped, the subject used a normal movement command. No player reaction time was added.

## Lava

Two shallow pools used the stock `lava` and `infernal lava` liquids. A third used `shallowwatercave` with infernal lava. The flesh reactions apply heat damage and pain at full-area rates of 12 and 18 per second respectively. The standing water surface leaves part of the body clear. Both liquids persist until removed.

### Before heat transfer

Three pairs of initially unwounded humans started swimming at the surface. Times below are the first observation of unconsciousness in elapsed seconds, rounded to the nearest second. Each pair had one subject in each liquid.

| Trial | Lava | Infernal lava | Infernal pool |
| --- | ---: | ---: | --- |
| 1 | 49 | 31 | Open |
| 2 | 52 | 33 | Cave |
| 3 | 48 | 30 | Open |

In a separate uninterrupted open-pool trial, a human lost consciousness at about 27 seconds, sank at 31 seconds, showed hypoxia by 4 minutes and died at about 17 minutes 51 seconds. Both burns and oxygen deprivation were present. The nominal hit point figure alone cannot predict the time of death in this health model.

A repeat on the original Release engine gave a similar result. The swimmer collapsed at 24.3 seconds, sank at 29.7 seconds and died at 1,069.7 seconds. At 90 seconds the swimmer already had about 784 points of external burn wounds, yet both brain and heart still operated at full function. The first hypoxia wounds appeared around four minutes. The external wounds did not supply a systemic thermal load.

### With heat transfer

The trials kept the existing contact damage and pain rates. Managed tissue reactions supplied **30 thermal progress points per point of burn damage actually received**. A new copy of the seeded world was upgraded twice. The first pass updated both liquids and the second left their reaction XML unchanged. The dry-run command `liquid set reaction test flesh` showed the new coefficient. A builder command rejected a negative heat value. A change to 12.5 persisted through restart with the infernal flesh damage rate still at 18 per second. The test then restored the coefficient to 30.

Six fresh pairs swam continuously in breathable air at 25°C. Times are seconds from placement to the first observed state. Trials 1 and 2 exercised the initial heat implementation. Trials 3 to 5 ran sequentially and left their corpses in the pools. Pair 6 started with these bodies still present after a restart. These balance trials preceded the final change to avoid formatting unseen staff reports.

| Pair | Lava collapse | Lava death | Infernal collapse | Infernal death | Infernal pool |
| --- | ---: | ---: | ---: | ---: | --- |
| 1 | 35.2 | 112.2 | 24.1 | 86.3 | Open |
| 2 | 66.5 | 133.6 | 29.8 | 83.6 | Cave |
| 3 | 36.1 | 113.9 | 24.8 | 86.9 | Open |
| 4 | 49.2 | 127.2 | 30.3 | 84.2 | Cave |
| 5 | 50.1 | 151.3 | 50.1 | 88.8 | Open |
| 6 | 46.8 | 168.0 | 29.9 | 84.3 | Open |
| Median | 48.0 | 130.4 | 29.8 | 85.3 | |

The median interval from collapse to death was 78 seconds for ordinary lava and 54 seconds for infernal lava, calculated separately for each subject. Collapse varied with protection, pain and the phase of the healing heartbeat. These observations leave time for intervention. They do not guarantee that a rescuer can reach, extract and cool a particular swimmer.

All twelve deaths occurred at critical hyperthermia with no hypoxia wounds. Brain function fell to zero, heart function was about 32% and 44–81% of breath remained. The slowest ordinary-lava subject accumulated an average of 4.46 burn points per second, compared with 6.57 in the fastest trial. They died with approximately 749 and 737 burn points respectively. The model reduced organ function without adding burn wounds to distant organs. Existing injuries, other organ support, heat resistance, a different health strategy or another world's configuration can change the outcome.

In this world five hotter stages of 1,800 points each lead to critical heat. Severe heat applies 10% of the configured maximum penalty. Excess critical heat increases this to the maximum over another eight thresholds. With a maximum brain penalty of 1.1, an otherwise healthy human reaches zero brain function at roughly 21,945 accumulated points, or 732 points of transferred burn damage before cooling. The observed totals were 735–752. A temperate room dissipates ten points each ten seconds. These values are game calibration. They do not represent body temperature in degrees.

### Hot air and inhalation

On dry ground, the stock `hot volcanic fumes` at 80°C burned both lungs and the trachea on the first sampled breath. Breathable air at 80°C and the same fumes below the rule threshold at 65°C produced no respiratory burns. Surface heat could still injure exposed skin. A non-breathable atmosphere also affected oxygen supply. Later ticks without airflow did not add another inhalation dose.

Two additional pairs started in infernal lava at 80°C. The open and cave pools exchanged atmospheres for the second trial. Respiratory burns followed the fumes in both trials. Each pair used different subjects, with different protection and recovery. No timing advantage or disadvantage can be attributed to the gas from two pairs.

| Atmosphere | First collapse / death (s) | Second collapse / death (s) |
| --- | ---: | ---: |
| Breathable air | 22.0 / 73.0 | 25.8 / 78.0 |
| Hot volcanic fumes | 42.1 / 89.2 | 15.8 / 95.0 |

Two fliers started over separate infernal pools in breathable air at 80°C. They suffered external heat damage while dry, with no respiratory burns. At the same temperature, switching the atmosphere to `hot volcanic fumes` in one room and `steam` in the other produced burns to the trachea and both lungs. Both fliers lost consciousness and fell into the liquid. This was one trial per gas.

Use fumes selectively when breathing the atmosphere should be dangerous even above the liquid. Tune general pool lethality through the tissue reaction. A pool alone does not replace the room atmosphere.

### Getting out and removing the liquid

With heat transfer enabled, one swimmer moved north, reached shore at 10.6 seconds and used `spill flask self`. By 14.3 seconds the retained film was water. Runoff still caused some injury until controlled relocation at 23.3 seconds. Wound damage then held at 81.99 before healing. The swimmer stayed conscious. After restart the surviving wounds and elevated temperature were still present.

Another swimmer was extracted after losing consciousness. Controlled removal of residual liquid stopped further burns. Brain function remained around 70% initially and the subject subsequently woke up. A separate restart check confirmed ongoing cooling after the last wound healed. Advancing the remaining health ticks under test control cleared the thermal effect and allowed the heartbeat to stop. A rinse removes the source. Full recovery from severe heat can take hours at the tested settings.

In breathable air at 25°C a flier stayed dry and uninjured above infernal lava for 55 seconds. After `land !`, a brief swim left 45.21 burn points and residual heat below the first visible stage. In the original staff-cure path, removing the remaining 46 wounds stopped cooling for the full 75 seconds observed. After the fix, the same wound-free subject cooled after restart. A fresh subject continued cooling after `cure <target> all` removed 107 wounds. Both lost their temperature effects and stopped ticking when the remaining health cycles were advanced under test control.

Earlier trials before the heat transfer change also checked movement, runoff and rinsing.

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

## Performance and limits

The original paired trials included a minute healing heartbeat of 6.81 seconds and an observation gap of 7.16 seconds. The long single-subject replay showed repeated advances of the entire exposure clock when pain tolerance changed during organ wound callbacks. A separate controlled removal of the whole-body coating also advanced exposure between individual parts. Its largest observation gap fell from 6.39 to 0.56 seconds after settling the delivery once. These are distinct reproductions. The original 6.81-second pause has no stack trace establishing an identical cause.

The following local Release measurements compare the original engine with the tuned build. They are per-operation medians, using elapsed time and bytes allocated on the game thread. Allocation measures temporary work as well as retained data. The first four rows replay the original liquid rules so the new mortality path cannot shorten the workload. Single-body exposure steps each advance one simulated second. The fixed-clock health check holds exposure time constant. The running-clock check allows elapsed time during the callback to reach the exposure service.

| Operation | Samples | Original ms | Tuned ms | Original MiB | Tuned MiB |
| --- | ---: | ---: | ---: | ---: | ---: |
| Surface exposure | 23 | 62.71 | 36.81 | 66.1 | 20.2 |
| Submerged exposure | 66 | 54.41 | 29.12 | 100.9 | 28.9 |
| Low oxygen, fixed clock | 6 | 40.04 | 1.86 | 85.8 | 2.0 |
| Low oxygen, running clock | 12 | 558.81 | 1.80 | 1,004.3 | 2.0 |
| Four immersed corpses | 40 | 197.46 | 49.35 | 402.5 | 102.9 |

The first 23 surface and 66 submerged steps ended with identical injury values on both builds, including 140 wounds, 785.00 burns and 1,080.98 pain. Six fixed-clock low-oxygen pulses also matched on wound count, burn damage, pain, hypoxia, brain and heart function. The running-clock comparison includes the cost of the original reentrant exposure work. The slower callbacks allowed extra wall-clock burns during that test. Both builds produced the same hypoxia and organ impairment. The corpse replay restored the same four bodies with 933 wounds, warmed up for eight advances and measured forty more. Startup and shutdown could add small amounts of real-time exposure outside the measured interval.

A second snapshot held 14 characters including the dead and 3,927 wounds. Comparing only the change that avoids preparing unseen armour reports, the median of 40 advances fell from 228.63 to 120.49 ms and allocation from 243.3 to 211.2 MiB. A Telnet observer received detailed reports with `debug mode` enabled and none after turning it off. The first exposure tick after restoring this snapshot still took 1.25 seconds on the tuned engine. The steady-state results exclude that startup cost.

### Integration resolution

The default one-second service interval was held constant. Each run restored the four-corpse snapshot, used eight warm-up advances and measured forty simulated seconds.

| `EnvironmentalExposureSubstep` in seconds | Median ms per simulated second | Median MiB allocated |
| ---: | ---: | ---: |
| 0.25 (default) | 49.35 | 102.9 |
| 0.50 | 24.44 | 51.3 |
| 1.00 | 12.76 | 25.5 |

A repeat at the default resolution measured 47.85 ms and 102.3 MiB. In the same three configurations a fresh unarmoured human with the same ID and starting conditions spent 23 simulated seconds at the surface and 45 submerged. All three finished the scripted sequence with 148 wounds, 679.63 burns, 660.83 pain, critical heat, about 11% brain function and 39% heart function. Only the exposure clock advanced during each sequence. This comparison used an unlimited reservoir and fixed intervals. It cannot establish identical behaviour for thin films, soaking, short-lived effects or callback-sensitive reactions. Keep the default for an untested world. Try half-second substeps in a copy of a busy world and repeat the rescue and equipment scenarios before adopting them.

For a final real-time check, two fresh copies of the same world used identical character IDs and commands. The only setting changed was the substep. The infernal swimmer also used the same ID as the original 1,069.7-second replay.

| Substep (s) | Infernal collapse / death (s) | Ordinary collapse / death (s) | Third swimmer ashore / rinsed (s) | Peak burn after escape |
| ---: | ---: | ---: | ---: | ---: |
| 0.25 | 24.0 / 86.1 | 35.0 / 111.1 | 10.6 / 14.5 | 85.08 |
| 0.50 | 23.6 / 85.6 | 34.5 / 110.6 | 10.5 / 14.6 | 85.39 |

Both escape attempts used `north !` and `spill flask self` with a full 236 mL flask. After controlled relocation away from runoff at about 24 seconds, both survivors remained conscious for the full 90-second observation. Both were still cooling. This is one matched comparison with bare skin. It does not establish an optimum interval for other hazards or equipment.

Sampling gaps stayed below one second for all six timed pairs. During the sequential balance trials, the server logged individual exposure ticks over 300 ms with several bodies in the world. Corpses continue to receive normal wound processing. There is no production throughput estimate or guarantee for crowded rooms. Check elapsed time and memory pressure for the intended population, outfits and hardware before deployment.

## Follow-up

For a new world, start with the [terrain and room workflow](../Builder%20Guides/Room_Building_Builder_Guide.md), the [ground contact settings](../Builder%20Guides/Environmental_Exposure_Builder_Guide.md#ground-contact) and [liquid entry warnings](../Builder%20Guides/Materials_Liquids_and_Gases_Builder_Guide.md#liquid-entry-warnings). Repeat the trials with that world's actual races, health models, clothing, gear damage profiles and travel times before fixing rates.
