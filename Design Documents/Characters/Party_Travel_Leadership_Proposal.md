# Party leadership and travel benefits

**Proposed engine work · 1 January 2027.** Give a party a practical reason to choose an experienced traveller as leader. A builder grants a configurable character Merit. The engine applies its benefits automatically while the holder leads eligible companions. Existing parties work unchanged until a builder opts in.

## Player experience

Three walkers approach a steep ridge. They use the ordinary `party` controls to put their guide in charge. When the guide leads them through the pass, the party spends less stamina. At the cliff the guide can point out holds for companions climbing from the same ledge. If a tripwire crosses the trail, the guide may warn everyone in time to step over it. A companion who leaves to explore a side track loses that help.

No new party command or per-step buff is required. A successful warning should produce a short perceiver-aware message once. Ordinary movement should stay quiet. Show active benefits and why they are unavailable in party inspection or the existing diagnostic surface, without revealing undiscovered hazards, hidden party members or a private Merit name.

## Builder and data contract

Follow the [Merit builder conventions](../Builder%20Guides/Merits_Flaws_and_Knowledges_Builder_Guide.md) and [movement stamina Merit](../../MudSharpCore/RPG/Merits/CharacterMerits/MovementStaminaMerit.cs). Define the shared capability in the library before adding the runtime Merit. Use existing ownership, applicability, grants, clone, show and XML persistence. Do not infer eligibility from a class, a skill name, an employer or a particular terrain ID.

| Proposed setting | Neutral value | Illustrative trial | Meaning |
| --- | --- | --- | --- |
| Walking cost multiplier | 1 | 0.85 | Multiply the eligible traveller's final walking stamina cost once. |
| Climb bonus | 0 | 10 | Flat points on the assisted climb check, including the severe failure comparison. |
| Footing bonus | 0 | 10 | Flat points on eligible environmental balance checks. |
| Trap warning chance | 0% | 20% | One chance to prevent a qualifying accidental trigger for a joint movement. |

The trial values are examples for deterministic tests. Make the fields independently adjustable, reject nonfinite or out-of-range input and require a positive multiplier no greater than one. Keep a real risk of failure. Use a bounded points range consistent with existing Merit checks and a warning chance below certainty. Missing fields load neutrally. Show units, scope and effective values in help and inspection. Do not change existing personal Merits or create default grants.

## Establish eligibility once for each action

- Start from [Party.Leader and membership](../../MudSharpCore/Movement/Party.cs) and the actual participants chosen by [Movement.TryPrepareMovement](../../MudSharpCore/Movement/Movement.cs). Compare physical character instances. A remote body belonging to the same identity cannot guide a trip. Require a conscious, capable, present leader with an applicable Merit and at least one other eligible participant.
- For a joint step, the leader must initiate the actual move. Include the leader and participating voluntary walkers. Exclude anyone left behind, carried, dragged, fighting, fleeing, independently following or otherwise moving outside the step. Start with ordinary travel on foot. Keep riders, passengers, animals bearing riders, vehicles, flight, swimming and supernatural displacement on their existing costs.
- Use the outer movement's leader for a nested party. A second guide contributes nothing. If the leader has multiple matching definitions, take the best single value per field, deduplicated by Merit ID, without multiplying the same benefit. Personal modifiers retain their normal combination rules.
- Determine membership without recursively asking for `ActiveCharacterMembers` inside `CanMove`. That property itself calls `CanMove`. Pass a bounded action context through eligibility and charging. Preview must neither roll a warning nor spend stamina. Pin eligibility for an accepted step so sequential room transfers cannot invalidate later walkers. Recheck at the next step, route interval or independent check. Preserve cancellation, leadership changes, separation and `LeaveNoneBehind` semantics.
- Climbing and weather checks can happen without an active exit movement. For those checks require a capable party leader and participant in immediate supporting range on the same layer, with normal proximity and perception. A leader across a river, on a different ledge or far away in a linear route cannot help. Re-evaluate at each check. Give no solo bonus.

## Integration points

### Stamina

Trace `StaminaForMovement`, eligibility, speed selection and actual spending in [CharacterMovement](../../MudSharpCore/Character/CharacterMovement.cs). The discounted amount must agree at each stage. Ten stamina becomes 8.5 with the example multiplier. If terrain and equipment already raised the charge to twenty, it becomes seventeen. This already rewards careful travel over difficult ground. Avoid a second terrain discount.

Review [LinearRouteMovement.BuildCharges](../../MudSharpCore/Movement/LinearRouteMovement.cs) separately. It bills distance intervals and has a distinct affordability and rollback path. Apply the same rule to supported shared walking intervals, preserving partial travel, interruption and recovery. If an interval has no qualifying joint leader context, leave its charges unchanged. Do not globally alter `SpendStamina` or passive exertion.

### Climbing and footing

[DoClimbMovementCheck](../../MudSharpCore/Character/CharacterMovement.cs) rolls across difficulties and compares a major failure with an easier result before a fall. Add the configured help to the same roll alongside weather and the [strongest eligible climbing aid](../../MudSharpCore/Character/ClimbingAidRules.cs). Do not reroll, charge twice, grant a second improvement opportunity or reduce impact damage after a fall. Keep exhaustion, impossible climbs and ordinary loss of progress meaningful.

Scope the footing modifier to actual wind and tremor checks in [Room](../../MudSharpCore/Construction/Room.cs) and [WeatherHazardService](../../MudSharpCore/Climate/WeatherHazardService.cs). Avoid modifying unrelated combat balance, all uses of a trait or every occurrence of a check enum.

### Movement traps

[TrapEffect.Trigger](../../MudSharpCore/Effects/Concrete/TrapEffect.cs) checks filters and probability, then allows **known** traps to be avoided. Its subsequent spotting attempt is too late to prevent activation. Raising avoidance alone cannot protect an unsuspecting party.

For `ExitTraversal` and `RoomEntry`, add a prevention opportunity before resolution, charge consumption or payload scheduling. Honour existing trigger qualifications, chance, administrator bypass and known-trap avoidance. When a trigger would otherwise proceed, resolve one warning for that trap instance and joint movement. Reuse its success or failure across the relevant party witnesses. A large group must not get a fresh warning roll for every member. A success protects only that passage, leaves the trap armed, informs the party once and grants no permanent disarm or reveal. A failure continues the normal path. Do not alter forced activation, opening containers, proximity, signals or the actions of unrelated travellers.

Carry actual movement attribution into arrival if needed. A room entry without reliable shared movement context gets no benefit. Release temporary decisions on completion or cancellation. See the [trap system](../Core/Trap_System.md) for the remaining lifecycle.

## Acceptance and return

1. Compare the same trip with no Merit, neutral values, a qualified leader, a qualified follower, two leaders in nested parties, an absent or incapacitated leader, a solo traveller and a distinct body of the same identity. Verify party changes between steps.
2. Test a walker who can afford only the discounted step, a failed move, a slower member, cancellation, climbing alone, separation halfway up a cliff, an assisted marginal fall, an unavoidable fall and a weather check. Verify exact costs, modifiers and roll counts.
3. Force both warning outcomes with controlled randomness. Test unknown and known traps, a filtered trigger, a multi-person entry, reverse witness order, two distinct traps and another party immediately afterwards. Assert charges, cooldown, echoes, delayed payloads and unchanged unrelated triggers.
4. Round-trip the Merit through builder edits, cloning and restart. Extend [movement stamina](../../MudSharpCore%20Unit%20Tests/MovementStaminaMeritTests.cs), [linear route](../../MudSharpCore%20Unit%20Tests/LinearRouteMovementTests.cs), [equipment](../../MudSharpCore%20Unit%20Tests/EquipmentBonusesTests.cs) and [weather](../../MudSharpCore%20Unit%20Tests/WeatherHazardTests.cs) coverage and add real party and trap integration cases.

Return the supported movement matrix, builder commands, verified numbers, limitations and a short ordinary-player demonstration. Update the Merit and trap documentation with delivered behaviour. Character packages, regional hazards, trap supply and balance for a particular world remain with the integrator.
