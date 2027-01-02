# Wilderness camping beyond packed tents

For a working example, start with [Pitching and packing tents](../Builder%20Guides/Packed_Tents_Builder_Guide.md). It uses an ordinary Dwelling, a portable kit, conditional command hooks and a template room. The [dwelling lifecycle](../Items/Item_Lifecycle.md#private-dwelling-rooms) covers occupants, movement, offline characters and cleanup. A fixed refuge can use an ordinary room. Both use the usual sleep and quit rules.

The original camping proposal covered several independent ideas. The tent example needs no new player command module or logout exception. The following questions remain separate from the tent work. Revisit each only if a game needs that behaviour.

## A kit that keeps its history

The example swaps two plain items immediately. A personalised or damaged tent may need continuity of ownership, condition, repairs and appearance across deployments. Start with a specific item and identify which state must survive. Check for duplication on interruption, repeated packing and restart. For timed or skill-based setup, recheck the site, actor, kit and space at completion.

## Sleeping under a canopy in the same room

A separate room puts watchers outside and sleepers inside. If the two groups need to see each other directly, first test the existing [protection from precipitation](../../MudSharpCore/Construction/Room.SurfaceLiquid.cs) with a person lying on a bedroll, another standing beside it and loose gear on the ground. Compare their exposure while the shelter is pitched and after it is removed. Check capacity, size, room layer and route distance before adding another occupancy rule.

## A fire for heat, light and cooking

Start with an ordinary [solid-fuel heater](../../MudSharpCore/GameItems/Components/SolidFuelHeaterCoolerGameItemComponent.cs) and the [temperature model](../../MudSharpCore/Construction/ThermalSourceTemperatureModel.cs). Test ignition, light, heat, cooking access, extinguishing, relighting and restart against one supply of fuel. An outdoor fire and an indoor tent occupy different rooms. Any heat transfer between them needs an explicit decision and evidence.

## More restrictive logout

Use the template's `SafeQuit` flag when everyone inside may log out. If eligibility has to depend on the occupant or camp conditions, define that policy separately. Check the [voluntary quit command](../../MudSharpCore/Commands/Modules/GameModule.cs), primary logout location, combat restrictions, link loss and any companion behaviour before changing the general rules.
