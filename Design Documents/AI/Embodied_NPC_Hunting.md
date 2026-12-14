# Embodied NPC Hunting

AnimalAI can delegate prey selection to an opt-in AI Controlled NPC while retaining its native prey checks, movement, combat, pursuit timeouts and carcass production.

Builders should keep API-controlled hunters out of native wildlife Group AIs. A wildlife group can issue its own movement and hunting orders to its members. The embodied hunting setup assumes one decision maker per animal. Group membership is a builder convention and the engine does not enforce this separation.

## Setup

In embodied mode the attached AnimalAI executes the pursuit chosen by the controller and yields its ordinary autonomous ecology decisions, including feeding, wandering and responding to visitors outside that pursuit. The body still metabolises normally. Configure the AnimalAI attached to the same NPC:

```text
ai set hunting on
ai set hunting embodied on
ai set hunting opening Direct
ai set hunting followup Fight
ai set prey people Never
ai set prey include Rabbit
```

Use the actual prey race name. Add the AnimalAI hunting commands through its normal AI editor. `Embodied` makes this AnimalAI stop acquiring prey and automatically eating witnessed prey deaths. The embodied controller must hold the `hunt` capability, have a currently enabled model tier, and allow the NPC's current room and every pursuit destination. The model sees the NPC's actual hunger and thirst and decides whether to start a hunt. Starvation adjusts the existing native assessment threshold.

Configure the AI Controlled NPC definition and its allowed territory:

```text
ai set area add Den
ai set area add Meadow
ai set area add Burrow
ai set tools add move
ai set tools add hunt
ai set tools add abandon_hunt
ai set tools add eat
ai set thinking routine tools inspect move hunt abandon_hunt eat wait
```

The routine list replaces the previous routine tools. Include any other actions needed by the NPC. Native route knowledge may come from observed exits, tracks or the controller's remembered places. An eligible visible animal target is marked `can_hunt` and the model selects its current scene handle. Human player characters are never offered as prey. The AnimalAI must include a prey race explicitly. Other built-in prey protections, race lineages, size limits, group trust, attack permissions and assessment rules continue to apply.

The controller's allowed area is captured on the hunt effect. The native AnimalAI continues movement and combat for that pursuit, but each step and flee exit is checked against both the captured territory and the controller's current allowed rooms. If the prey leaves that territory, the hunt is abandoned. Revoking the hunt grant or disabling the controller also abandons it. In combat, the existing AnimalAI pursuit tactic attempts to withdraw under native combat rules. No commands, prey choices or attacks replay after restart. The durable pursuit intent is revalidated before it can resume.

`hunt` starts only from a current target accepted by native AnimalAI rules. `abandon_hunt` applies to the pursuit started by that embodied controller. A completed kill leaves normal remains. Eating them is a separate `eat` action, allowing the controller to decide whether to feed, pursue something else or return to its lair.

Use a disposable world to compare a satiated animal against a starving one, then verify that prey leaving the allowed area ends pursuit and that a player visitor still receives the NPC's ordinary territorial response.

Use `ai set thinking route hunt routine` to allow an end-of-pursuit wake. Observed death, loss of the pursuit or its timeout can wake the hunter. The normal wake interval, outstanding-turn and budget rules still apply. Periodic wakes provide a later opportunity when an immediate wake is deferred.
