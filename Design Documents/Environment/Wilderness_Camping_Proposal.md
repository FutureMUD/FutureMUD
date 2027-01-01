# Camps, shelter and wilderness rest

**Proposed engine investigation and implementation · 1 January 2027.** Let travellers set up a physical camp, take shelter, sleep, keep watch and leave again. A builder may separately allow a sheltered traveller to quit in a place where ordinary logout is unavailable. Preserve existing behaviour everywhere until the builder opts in.

## First playable expedition

Two walkers stop in the rain. One pitches a two-person shelter. The other sets down a bedroll and tends a small fire with carried fuel. One lies under the shelter and sleeps. The other watches the approach. A passing stranger sees the camp and the light if perception allows. When the sleepers wake they can extinguish the fire, strike the shelter and pack their gear.

A second site has a permanent lean-to. A traveller can shelter there without carrying a tent. A builder can allow rest at both sites, permit logout only under the lean-to, or leave logout entirely under the existing room policy.

The first deliverable is a working route from equipment to rest to recovery. Keep components independently usable. A fire is useful without a tent. A sheltered character can remain cold, hungry or in danger.

## Prove what the engine already does

Start with generic test objects and ordinary player commands. Record the differences between a packed item, a working shelter, a fire and a bedroll. Build only the missing pieces.

| Existing seam | What to exercise |
| --- | --- |
| [Room precipitation](../../MudSharpCore/Construction/Room.SurfaceLiquid.cs) | A character or item positioned `Under` a larger target can already avoid precipitation. Test size, layer, position changes and gear separately. A packed tent must not offer the deployed benefit. |
| [Solid fuel component](../../MudSharpCore/GameItems/Components/SolidFuelHeaterCoolerGameItemComponent.cs) and [temperature model](../../MudSharpCore/Construction/ThermalSourceTemperatureModel.cs) | The component tracks actual fuel and remaining burn time. The temperature model distinguishes ambient and nearby heat. Prove what still needs connecting to ignition, illumination and cooking. |
| [Position and sleep](../../MudSharpCore/Commands/Modules/PositionModule.cs) and [watching](../../MudSharpCore/Commands/Modules/PerceptionModule.cs) | Keep racial sleep positions, sleep blockers, movement and combat restrictions. Reuse `watch <direction>`, `watch all`, `watch none` and normal perception. |
| [Environmental exposure](Environmental_Exposure_Design.md) and [weather](../World/Weather_System.md) | Separate rain, wet possessions, temperature, wind and dangerous environmental events. A dry bed does not imply breathable air or protection from every hazard. |
| [Voluntary quit](../../MudSharpCore/Commands/Modules/GameModule.cs), [character departure](../../MudSharpCore/Character/Character.cs) and [link loss](../../MudSharpCore/Effects/Concrete/LinkdeadLogout.cs) | Ordinary quit checks the primary logout location and effects. Link loss has a separate expiry path. Test each before changing either. |

## Proposed first version

### A shelter remains a world item

Prefer a deployed state on a normal item in its existing room and layer. Support an already deployed fixed fixture through the same occupancy and inspection rules. Keep a stable physical anchor and avoid creating temporary rooms, exits or an independent inventory. If an interior proves essential, return that decision separately with the evacuation and deletion costs. The [spell shelter lifecycle](../../MudSharpCore/Magic/Lifecycle/SpellOwnedShelterService.cs) illustrates those costs.

- Prototype settings cover portable or fixed, capacity, supported occupant size, shelter effects, setup and packing durations, site eligibility and whether the shelter can ever qualify for conditional logout. Include a builder inspection showing the reason for refusal. Use existing revision and item-state persistence.
- Use an ordinary timed action for pitching and striking. Proposed syntax is `pitch <item>` and `strike <item>`, subject to command registration and alias checks. Reuse a suitable existing verb if available. Allow a configured Survival or equivalent trait check to influence setup time or success. No skill is universally mandatory. A failed or interrupted attempt leaves a usable, recoverable item.
- At completion, recheck custody, access, room, layer, site permission, required tools, available space and competing actions. Do not let two actors deploy one kit or reserve the same last space twice. Block ordinary pickup, packing, trade, stacking or movement of an occupied structure. Preserve normal access to unattended belongings.
- Use ordinary posture and position targets for occupancy where possible. A sleeper on a bedroll must be able to benefit from the canopy. Prove that combination explicitly since a body may already be targeting the bedroll. If a separate occupancy link is needed, derive it from one authoritative relationship and invalidate it on departure, forced movement, collapse or loss of the anchor.
- Admit occupants individually. Presence in the room or party membership alone provides no shelter. Resolve effective distance on routes, or reject deployment there with a clear reason until supported. Apply capacity and weather protection in the same place as exposure, including the existing `Under` shortcut. Never change the room's weather controller, terrain or outdoors type for nearby bystanders.

### A fire has one fuel supply

Use the existing thermal, light, container and ignition contracts where they fit. First demonstrate a builder-configured solid-fuel item. Add only what is needed to give a lit campfire consistent heat, visible light, fuel consumption and extinguishing. A single burn state should drive all outputs. Verify whether an appropriate existing cooking tool or heat requirement can recognise it while lit.

Fuel is physical stock. Reject unsuitable items. Burn a partial load, extinguish, relight and restart without duplicating or resetting fuel. Resolve remaining contents exactly once on destruction. Expose the light and any authored smoke or remains to normal observers. Avoid a new fire-spread, smoke simulation or remote tracking system. Do not grant cooking access simply for standing near an unlit object.

### Rest and logout are separate decisions

Preserve normal sleep, waking, fatigue and recovery. Keep ordinary watches active only while a watcher can perform them. Do not create automatic sentries, offline resource collection, combat immunity or protected storage.

Propose **conditional logout as an independent, default-off capability**. Retain `IRoom.SafeQuit` as the room's ordinary rule. A camp can satisfy only the location part of an otherwise legal voluntary quit. Require both builder permission for the site and a currently qualifying occupied shelter. A missing policy, invalid prog, unpitched item or stale occupant link grants no exception.

| Case | Expected result |
| --- | --- |
| Ordinary safe room | Existing voluntary quit rules remain in force. |
| Unsafe room, eligible occupied shelter, site enabled | Allow the location check for that occupant only. |
| Bystander, invalid site, a blocked quit effect or active restriction | Preserve the refusal and tell the player why. |
| Secondary body is sheltered, primary logout body is elsewhere | Apply the existing primary identity rules. |
| Logout succeeded, shelter is later removed | Resume at the persisted world location under ordinary login rules, without creating equipment or restoring an obsolete claim. |

Use one eligibility query for `survey` and `quit`. Distinguish the room-wide rule from a personal exception in player output. Landmark listings must not promise every visitor a camping exception. Recheck immediately before quitting. Leave disconnect, forced shutdown and administrator paths unchanged. Confirm companion and bodyguard behaviour. A successful voluntary departure releases the live berth and leaves deployed equipment in the world. The proposal does not reserve beds for offline characters.

## Failure cases and qualification

1. Test two occupants and a third arrival, a nearby stranger and someone on another layer. Compare rain exposure, heat and visible light before setup, while occupied, after leaving and after collapse. Verify posture, carried gear, dropped gear and bedroll use.
2. Interrupt setup and packing through movement, competing actors, loss of an input and combat. Destroy an occupied shelter. Retain the people, their belongings and loose contents in valid locations. Remove invalid position and shelter links. Avoid item duplication and stale event subscriptions.
3. Restart with a pitched shelter, a sleeping character and a partly burnt fuel load. Check fuel time, occupancy, reconnect, last occupant leaving, extinguishing, packing and repeated teardown. Verify no permanent reservation and no per-room polling when unused.
4. Exercise each logout row, link loss and reconnection before timeout, timeout expiry and a removed shelter before login. Test with the feature disabled. Use [thermal source](../../MudSharpCore%20Unit%20Tests/ThermalSourceComponentTests.cs), [exposure](../../MudSharpCore%20Unit%20Tests/EnvironmentalExposureIntegrationTests.cs) and [companion lifecycle](../../MudSharpCore%20Unit%20Tests/NpcCompanionLifecycleTests.cs) coverage alongside new camping cases.

Return the audit, supported builder combinations, commands, save format, opt-in defaults, measured effects and ordinary-player evidence including restart. Document any work requiring a separate decision before expanding into temporary topology or changing general logout policy. Local equipment catalogues, named refuges, resource distribution, starting grants and world policy belong to the integrator.
