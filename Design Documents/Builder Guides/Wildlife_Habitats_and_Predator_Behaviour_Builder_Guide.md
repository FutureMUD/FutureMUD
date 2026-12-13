---
slug: wildlife-habitats-and-predator-behaviour
category: World building
summary: Build grazing herds, hunting packs and simpler wandering animals. Give wolves and deer usable habitat and replenish each live group with its own NPC spawner.
---

# Wildlife, habitats and predator behaviour

A wildlife population needs somewhere to live, individuals that can use that habitat, and a rule for replacing losses. A social species can also have a live Group AI that coordinates its members. Decide what a player should be able to observe. A wolf guarding a dangerous road can work with a simple target rule. Wolves that follow deer between feeding grounds need prey, usable routes and a reason to hunt.

## Which system decides what?

| Builder's choice | Configure it on |
| --- | --- |
| What can this animal eat, perceive and physically do? | Its race, body, diet, natural attacks and movement capabilities. |
| What sort of individual enters play? | An approved NPC template with its race, age, sex, characteristics, combat settings and attached AI. A variable template can generate a fresh individual on each arrival. |
| When does it forage, flee, pursue or rest? | The individual Animal AI. Enable production needs and give it food, drinking water and a usable movement layer. Hunger, threat recognition and ability to reach a target are separate decisions. |
| What do members do together? | A Group AI **template** defines shared policy. A **live group** has its own members, leadership, alertness and current action. Two packs can share one policy and have independent rosters. |
| When and where do replacements arrive? | An NPC spawner. A Group spawner counts the living roster of one named live group. Simple and Multi spawners count matching NPCs in monitored zones. |
| Does the farm produce milk or wool? | An agricultural field herd manages livestock as field stock. Wild NPC membership has no farm yield or automatic breeding cycle. [Fields and livestock](Agriculture_Builder_Workflows.md) |

Give each movement decision one owner. A pack using the Wildlife group's movement policy can still use individual Animal behaviour in the areas the group leaves to it. Adding a separate Wanderer to the same animals can send members away while the pack is trying to assemble. Monster AI provides a different primary controller and cannot join a Wildlife group. [NPC templates, AI and groups](NPC_Builder_Guide.md)

## Food, cover and movement

A room described as lush needs a foragable profile with the yield the animal's race can eat. The room has its own remaining yield and recovery rate. Sharing the profile between two meadows gives both the same rules and independent food supplies. If foragers and deer consume the same yield, heavy harvesting changes where grazing is worthwhile. [Primary production and agriculture](Primary_Production_and_Agriculture_Builder_Guide.md)

Place an accessible drinking source for a drinking animal. A stream mentioned in the description supplies scenery. A reachable container holding drinkable water supplies a resource. Preferred terrain can attract an animal, tolerated terrain can permit passage and excluded terrain can separate a den from its prey. Walk the connecting exits at the animal's layer. A wolf that can see across a river may still have no way to cross it.

## What makes a predator hunt or prey flee?

For a hunting Animal AI, configure eligible prey, its policy towards people and the assessment it makes before committing. The hunter can take account of visible injuries, posture, size and danger, its own condition, and support. It can reject an eligible target. A hunting pack can share a focus while its members still need to perceive and reach the quarry. Set the race's natural attacks and the NPC's combat settings so that the selected opening and follow-up are physically possible. [Predator hunting](../AI/Predator_Hunting.md) · [Combat settings](Combat_and_Arenas_Builder_Guide.md)

For prey, decide what it recognises as threatening, how far it can detect that threat and where it can flee. A timid herd can stop feeding and move together. A lone, skittish animal can retreat independently. Give it a reachable refuge if that should be the outcome. A room that only the predator can leave is a very different encounter from an open meadow.

## Replenishing a live group

Bind the spawner to the live group by name or ID. It counts living members by **NPC template ID**, including manual additions, wandering members outside the arrival zone and living members in stasis. An unrelated animal of the same template contributes nothing. A missing group suspends recruitment. Renaming the group preserves the binding. A spawner clone copies the population rules and arrival rooms and needs its own group assignment. Use the group ID or its exact name. To hand the herd to a different spawner, release its existing assignment with `npcspawner set group none`.

| Setting under `npcspawner set` | Meaning |
| --- | --- |
| `member "<template>" <minimum> <target>` | Start a refill when living membership falls strictly below the minimum. Continue towards target across later checks and server restarts. Members above target remain. Use `member "<template>" remove` to stop maintaining that type. |
| `when <prog>` and `member "<template>" when <prog>` | A Boolean prog taking a Number (live group ID) and a Character Collection (living roster). False defers arrivals for the group or just that template. Use `none` to clear it. Write these as side-effect-free questions because preview also evaluates them. |
| `active <prog>` | The ordinary no-argument Boolean switch for the spawner. Use a false prog to pause it without changing the roster. |
| `batch <number>` and `interval <minutes>` | Maximum arrivals shared across all rows on a five-real-minute population check, and minimum real minutes between successful batches. Eligible rows take turns. A zero interval permits a batch on each check. |
| `cell <room-id or here>` | Toggle an authored arrival room. The recruits enter here even if the group has travelled elsewhere. Give them a traversable route to their group. |
| `visible on/off` | Off by default. Any PC in an arrival room excludes that room for the current arrival. If all are occupied, wait for another check. |
| `survivor on/off` | Off permits a completely empty, existing group to recover. On requires at least one living member of the group, of any template. A builder can reintroduce a founder with `group addmember`. |

A fawn entry counts NPCs generated from the fawn template. A birthday, a change of group leader or a coat-colour change does not move an NPC to another quota. If the design calls for an age census, use a different rule. If you only need an approximate sex or age distribution, use one variable deer template and one population range.

## Worked example — wolves return to the Reedbank meadows

### Establish the herd and its habitat

Build a lower meadow, an upper meadow and a woodland edge linked to both. Place water by the lower meadow. Put the same approved greens forage profile on both meadow rooms with `room set forage <profile-id>`. On the deer race, inspect the inherited diet before adding `race set yield add greens 2 0 $0 crops the meadow grass.` and `race set yield greens bite 0.25`. With those settings a quarter-point bite contributes half an hour of food and no water. If the deer are already grazing in your world, start with their existing diet. [Full meadow and water setup](NPC_Builder_Guide.md)

Prepare and approve three templates named **Reedbank Doe**, **Reedbank Buck** and **Reedbank Fawn**. Give each a fitting age and sex and one locally tuned Animal AI based on **Wildlife - Timid Ground Forager**. Give the fawn template a genuinely young age so the group can treat it as a juvenile. Clone the stock herd policy if the Wildlife Catalogue is installed. For a herd that flees wolves, create a Boolean prog `ReedbankHerdThreat(character target)` with the body `return @target.race == torace("Wolf")`. Use the actual name of the wolf race in your world. This recognises wolves from any pack that uses that race, so a lone wolf can alarm the herd too.

```text
gait clone "Wildlife Group - Timid Grazing Herd" ReedbankHerdPolicy
gait edit ReedbankHerdPolicy
gait set scope Movement,Feeding,Threats,Activity,Senses
gait set threat ReedbankHerdThreat
gait close
group new ReedbankHerdPolicy "Reedbank Deer"
```

If your world has the Group AI system but lacks the Wildlife Catalogue, create the policy with `gait edit new ReedbankHerdPolicy` and `gait set type wildlife Female Herd Timid Crepuscular`. Then apply the same scope and threat prog and create the live herd. For the individual deer, start from an Animal AI with `movement ground`, `feeding forager`, `feeding needs active` and `water drink`. Check the actual terrain IDs and habitat progs for your world. Keep the deer active during at least part of the wolves' hunting period.

### Set the deer population

Stand in the woodland-edge room. Substitute the actual upper-meadow room ID for the placeholder.

```text
npcspawner edit new Reedbank Deer Arrivals
npcspawner set strategy group
npcspawner set group "Reedbank Deer"
npcspawner set member "Reedbank Doe" 3 5
npcspawner set member "Reedbank Buck" 1 2
npcspawner set member "Reedbank Fawn" 2 4
npcspawner set cell here
npcspawner set cell <upper-meadow room ID>
npcspawner set batch 2
npcspawner set interval 30
npcspawner set active AlwaysTrue
npcspawner preview
```

Starting with three does leaves that row satisfied. If the herd loses one, refill starts and continues towards five. Two eligible arrival slots go to different deficient rows if both need animals. A third doe does not cancel an unfinished refill, but manually restoring the fifth satisfies it. Walk away from the arrival rooms to let the animals appear unobserved.

For seasonal fawns, declare `register location ReedbankFawningSeason boolean` and give the lower meadow a stable room identifier `reedbank_lower_meadow`. Create a dynamic Boolean prog `ReedbankFawnsDue(number groupId, character collection members)`. Its body reads the meadow's flag.

```futureprog
var meadow = tolocation("reedbank_lower_meadow")
if (isnull(@meadow))
  return false
end if
return getregister(@meadow, "ReedbankFawningSeason")
```

Use `npcspawner set member "Reedbank Fawn" when ReedbankFawnsDue`. In the lower meadow, `setregister location here ReedbankFawningSeason true` opens the season. Set it false to close it, or schedule those changes on the local calendar. The adult rows can refill throughout the year. [Registers](FutureProg_Builder_Guide.md) · [Scheduling](Events_Hooks_and_Scripted_Interactions_Builder_Guide.md)

### Establish the wolves

Place a den beyond the woodland edge and give the pack a wooded route to the grazing grounds. Clone the stock **Wildlife - Ground Stalking Predator** individual policy for the wolf template. Review its hunting, permitted prey, people-prey policy, minimum confidence and pursuit range. Include the deer race, and choose whether sheep, dogs or travellers elsewhere in the valley are eligible. For example, edit the cloned individual definition and enter the following settings. Replace the deer race ID with the one used by all three Reedbank templates. Inspect existing inclusions and exclusions before toggling the deer entry. Choose `Never` for people here so a hungry pack is still a wildlife encounter rather than a road ambush.

```text
ai clone "Wildlife - Ground Stalking Predator" ReedbankWolfHunter
ai edit ReedbankWolfHunter
ai set hunting on
ai set prey people Never
ai set prey include <deer race ID>
ai set prey selection Safest
ai set assessment balanced
ai set hunting range 5
ai show ReedbankWolfHunter
```

Attach this AI in place of the wolf template's existing primary creature AI with `npc set ai add ReedbankWolfHunter`. Approve the template and use its actual ID in the spawner if its displayed name differs from **Reedbank Wolf**.

```text
gait clone "Wildlife Group - Cursorial Hunting Pack" ReedbankPackPolicy
group new ReedbankPackPolicy "Reedbank Wolves"
npcspawner edit new Reedbank Wolf Arrivals
npcspawner set strategy group
npcspawner set group "Reedbank Wolves"
npcspawner set member "Reedbank Wolf" 2 4
npcspawner set cell <den room ID>
npcspawner set batch 1
npcspawner set interval 1440
npcspawner set survivor on
npcspawner set active AlwaysTrue
```

To build the pack policy without the catalogue, replace the clone step with `gait edit new ReedbankPackPolicy` and `gait set type wildlife Female Pack Hunting Crepuscular`, then create the live pack as above. A locally built individual wolf needs an Animal AI with ground movement, predator feeding and active needs before you add the hunting settings.

Introduce a founder at the den with `npc load ReedbankWolf` if that is the template's unique name, then `group addmember "Reedbank Wolves" <live wolf ID>`. Alternatively, start with survivor off and switch it on after the pack forms. With a founder, the pack can grow towards four, one arrival per real day. Losing the last wolf now makes extinction local and lasting until someone reintroduces it. The herd can still recover independently. Replenishment supplies new NPCs; it does not simulate mating, pregnancy or inheritance.

If a wolf passes a deer, start with `group show "Reedbank Wolves"`. Is it travelling, feeding on a carcass or already pursuing prey? Inspect the wolf's individual AI and needs, its ability to perceive the deer, the prey filter, hunting assessment and the route. If the problem is **missing wolves**, use `npcspawner preview "Reedbank Wolf Arrivals"`: an occupied den, a survivor requirement and an unfinished daily interval call for three different builder changes.

## Smaller alternatives for traditional wandering mobs

### An aggressive wolf on the quarry road

Put a `Wanderer` and an `Aggressor` on a road-wolf template. The Wanderer controls its route. The Aggressor chooses whom to engage. Name two connected rooms `quarry_lower_road` and `quarry_upper_road` and author these Boolean progs.

| Prog and parameters | Body |
| --- | --- |
| `QuarryRoadRoom(character wolf, location destination)` | `return @destination == tolocation("quarry_lower_road") or @destination == tolocation("quarry_upper_road")` |
| `QuarryWolfTarget(character wolf, character target)` | `return @target.pc` |

On the Wanderer, choose the wolf’s body prototype with `ai set body <prototype>` and one of that body’s movement speeds with `ai set speed <speed>`. Set `ai set room QuarryRoadRoom` and `ai set delay 1d30+30` for a wandering delay of 31–60 seconds. On the Aggressor, set `ai set attackprog QuarryWolfTarget` and `ai set range 0` for same-room encounters. Attach both to the road wolf, submit and approve the template, and give it a combat setting that lets it act independently. Use a Simple spawner with the road's zone, a road arrival room, minimum 1 and target 1.

This makes a dependable encounter with few dependencies. Players can learn the route, and builders can decide exactly who attracts aggression. A well-fed wolf will still try to engage an eligible traveller. Use this approach when that predictability suits the setting.

### Wimpy wandering prey at the village boundary

Give a rabbit a solitary Animal AI. Supply a patch of scrub with linked exits and cover it can reach. Create a Boolean prog `ScrubRabbitThreat(character rabbit, character candidate)` with body `return @candidate.pc or @candidate.race == torace("Wolf")`. Set the following on the rabbit's AI.

```text
ai set movement ground
ai set movement chance 25%
ai set awareness wimpy
ai set awareness threat ScrubRabbitThreat
ai set awareness range 1
ai set threat flee
```

Here the rabbit can wander on quiet minutes and retreat when it detects a traveller or wolf. Give it a tolerated-habitat prog if the scrub connects to places rabbits should never enter. A Simple spawner supplies replacements. This costs little to author and allows individual rabbits to scatter. If the experience depends on animals staying together or responding collectively to danger near their young, use the herd setup.

**Choosing between them.** Use the road wolf when the player's question is “can I get past this encounter?” Use a solitary animal when individual reactions supply enough activity. Use the Reedbank arrangement when you want players to discover where animals drink, follow a particular pack, or see a herd change after hunting pressure. The herd and pack take more work because their food, water, routes, perception, activity windows and population rules all have to agree.
