# FutureMUD Health System: Core Runtime

## Scope
This document covers the core runtime model for health in FutureMUD:

- `IBody` and the body implementation
- anatomy, organ, bone, blood, and health-state processing
- health strategies
- wound families
- infections
- health-related merits and flaw-like configurations

## Primary Contracts

Trait expressions used by health strategies can bind a live numeric character prog with `{capacity prog=123}` (or a function name). The prog must return Number and accept one Character parameter. Character owners are passed directly; Body owners use their actor. Missing/incompatible progs, non-character owners, non-finite results and recursive calls to the same prog for the same character contribute zero. Existing trait references, including `perception:52` and target references such as `defence:!52`, retain their syntax and behaviour. Bindings are evaluated afresh; numerical-binding capture also invokes these progs. Builders should use value-query progs here rather than actions that modify game state.

This permits editable race registers to supply health calibration without adding setting policy to the HP strategy. Numeric register XML uses invariant decimal parsing, matching its XML serialization, so fractional calibration survives hosts whose display locale uses a comma decimal separator.

| Contract | Role in the runtime |
| --- | --- |
| `IBody` | Central integration point for a character's anatomy, wounds, blood, drugs, breathing, infections, organs, and needs |
| `IHaveWounds` | Shared surface for anything that can take wounds, including characters and game items |
| `IHealthStrategy` | Chooses how damage becomes wounds, how severity is calculated, and how health status is evaluated over time |
| `IDamageProtectionEffect` | Post-armour multiplier and optional finite-hit commitment, resolved once for an incoming damage packet and its internal descendants; see [damage pipeline](./Damage_System_Design.md) |
| `IWound` | Concrete localized injury state, including damage, bleeding, pain, stun, shock, treatment logic, and healing |
| `IInfection` | Secondary complication attached to a wound and bodypart, with its own tick, spread, and damage behavior |

## `IBody` as the Runtime Hub
`IBody` is the single most important health interface. It is the place where FutureMUD stops treating health as abstract hit points and starts treating it as an anatomical simulation.

In current runtime terms, `IBody` owns or exposes:

- current wounds and visible wounds
- bodyparts, bones, and organs
- blood volume and blood-model data
- active and latent drugs
- infections
- breathing state and breathing strategy
- needs model access
- health ticks, healing ticks, and status checks
- severing, corpse relationships, and death-adjacent state

The implementation is spread across `Body.cs` and partials such as `BodyBiology.cs`, `BodyNeeds.cs`, and `BodyDrugs.cs`.

`Character` mostly delegates health-facing interfaces to `Body`. That means the character-level public surface is thin, while the real runtime behavior lives in the body implementation.

## Body Biology and Health Processing
### Anatomy
Health is built on the race and body prototype systems. A race selects:

- a body layout
- organs and organ types
- bones and bone relationships
- bodypart properties such as implant space, infectability, damage multipliers, pain multipliers, and hypoxia sensitivity
- blood model and population blood model
- corpse model
- breathing model

Stock seeded body layouts now use two distinct patterns:

- additive `CountsAs` layering when a derived body should inherit all parent anatomy unchanged
- flattened cloned anatomy when a seeder-built variant needs to remove, replace, or reroute parent bodyparts and limbs

That flattening step must copy the full ancestor chain's bodyparts, organ relationships, limb definitions, and movement data into the concrete body prototype so every external bodypart still resolves to a limb at runtime.

For inherited anatomy, the same arm limb can cover different parts on a parent and a child prototype. Resolve limb membership in the context of the body's prototype when applying injury, numbness, restraint or an equipment restriction. A child-only hand can belong to the inherited arm without becoming part of the parent's anatomy. Contained organs and bones come from the host's location records. Moving an organ's primary location preserves the primary locations of other organs in the same host.
Direct cloned bodies also need to preserve bodypart upstream links so later subtree removals in hybrid seed templates delete the full branch rather than leaving uncovered descendants behind.
- default health strategy

This makes biology highly data-dependent before any wound logic is even reached.

### Damage Routing
For characters, damage handling is not a single subtraction. The body implementation considers:

- natural resistance or armor interaction
- target bodypart
- whether secondary organ or bone damage should occur
- severing rules
- bleeding consequences
- the wound family appropriate to the target and strategy

The resulting wound object stores both original and current damage, plus current pain, stun, shock, bleed status, lodged items, and treatment state.

For the stock robot line, anatomy routing now includes robot-only organ families such as positronic brains, power cores, speech synthesizers, and sensor arrays. Those organs are still routed through the ordinary bodypart graph, which is what lets robot bodies keep humanoid or animal-compatible external shells while replacing the internals.

### Blood and Organ Function
The body runtime continuously tracks more than visible wounds:

- current versus total blood volume
- heart, kidney, liver, spleen, and other organ function
- internal bleeding and other hidden trauma
- consequences of low circulation for prompts, health checks, and death

Unit descriptions retain a smallest describer independently for every measurement type, so zero or sub-unit internal bleeding quantities remain explicit rather than leaving blanks in diagnostics.

Surface-liquid persistence permits blood records whose source race or blood type is no longer available. Those optional references serialize as zero rather than aborting the owning body's save; this is important because a failed body save would also lose unrelated inventory, implant, and cannula state from the same transaction.

Temperature imbalance now participates in this same layer. Mild and moderate stages remain mostly symptomatic, but severe and especially critical hypothermia or hyperthermia apply organ-function penalties through the effect system. That means thermal injury is reversible while exposure is corrected, but can still become fatal if a body is left in critical extremes for long enough.

This is why medical commands such as `vitals`, `triage`, and surgery are meaningful. They are reading and acting on underlying simulated state, not only on visible wound descriptions.

Robot perception now also lives in this same organ-function layer. When a body has one or more `SensorArray` organs, sight and hearing are gated by sensor-array function rather than by eye and ear organ function alone. The external eye and ear bodyparts still matter for targeting, descriptions, and worn-item interactions, but the robot's actual perception pipeline follows the sensor array.

### Health Ticks and Status
Health is advanced over time, not only when a wound is created.

`IHealthStrategy.PerformHealthTick` and `EvaluateStatus` cooperate with `BodyBiology` to produce the major state transitions:

- no change
- paralyzed
- unconscious
- pass out
- dead

Those outcomes depend on aggregate wound state, blood volume, organ performance, breathing status, and sometimes merit or effect modifiers.

Body logout/unload and post-archive runtime release stop health heartbeat subscriptions
without recalculating limb or bodypart damage. Reevaluation belongs to live health
processing: performing it after the unload save boundary can introduce derived effects,
drop items or change posture, including for a cold-loaded dead body whose organ cache has
not been initialized. The gameplay `EndHealthTick` path retains its existing reevaluation;
shutdown uses registration-only teardown, as native death already does.

On login, the body activates its held, worn, contained and implanted equipment before
initializing organ function or starting physiology ticks. Power callbacks during item
activation and suspension defer health processing. The first login check uses the
power actually admitted by the supply. During play, an organ implant gaining or losing
power updates organ function and starts any needed health processing immediately.

For `ComplexLivingHealthStrategy`, temperature exposure is now processed as a staged continuum:

- very mild stages are informational only
- mild and moderate stages slow movement and worsen stamina efficiency
- severe stages begin small organ impairment without being immediately lethal
- critical stages ramp organ penalties over sustained exposure until ordinary brain and heart failure rules can take over

This entire runtime branch is gated by the static configuration `TemperatureImbalanceEnabled`.

The complex living model implements `IThermalLoadStrategy`. An [environmental burning reaction](../Environment/Environmental_Exposure_Design.md#transferring-heat-from-burns) can add heat directly to the saved ambient imbalance. A large pulse can cross several stages, retaining partial progress and excess at critical severity. A milder environment moves progress back toward its target. Progress in the recovery direction cannot increase the critical penalty. A temperate room also dissipates residual progress below the first stage. The normal health heartbeat stays registered while that load remains, including after the final wound heals, a staff member clears wounds with `cure <target> all` or the character logs back in. At equilibrium the ambient effect is removed. Fever and other independently driven effects retain their own lifecycle.

Thermal penalties reduce brain, heart, kidney and liver function according to world settings. They are reversible if normal physiology can recover. Respiratory burns from inhaled gas are separate anatomical wounds. Hypoxia and circulating cellular injury retain individual protection, wound notifications and organ recalculation in anatomical order, with one final health check per simultaneous pulse. Cellular injury retains its existing brain exemption.

Pain tolerance changes during wound callbacks do not each settle the world exposure clock. Actual posture and protection changes retain their own boundaries. When several simple organic wounds finish healing together, scar handling and removal notifications still run per wound. The save manager cancels their pending saves before a single flush and removal of their persisted rows.

## Health Strategies
`IHealthStrategy` is the runtime policy object that decides how an owner experiences damage and healing.

When constructing a body from `ICharacterTemplate`, an explicit `HealthStrategy` becomes that body's override before anatomy initialization and is persisted with the body. A null template strategy continues to use `Race.DefaultHealthStrategy`. NPC templates can therefore select an HP strategy without changing the shared player race's health model.

### Strategy responsibilities
Each strategy is responsible for:

- turning `IDamage` plus a bodypart into one or more `IWound` instances
- rating wound severity
- defining health prompts and condition reporting
- setting maximum health, pain, and stun pools
- deciding healing tick amounts
- performing health evaluation and organ-side effects

### Strategy families in current runtime
| Strategy class | Typical owner type | Current role | Stock seeding status |
| --- | --- | --- | --- |
| `BrainHitpointsStrategy` | Characters | Organic model with a simpler overall survivability frame and strong brain/vital emphasis | Seeded in `HumanSeeder` and `AnimalSeeder` |
| `ComplexLivingHealthStrategy` | Characters | Full organic simulation model for living beings with richer organ and wound interaction | Seeded in `HumanSeeder` and `AnimalSeeder` |
| `GameItemHealthStrategy` | Game items | Damage model for items that can be wounded or broken | Seeded in `CoreDataSeeder` |
| `SimpleLivingHealthStrategy` | Characters | Simpler living-organic runtime alternative | Runtime support only in stock repo |
| `ConstructHealthStrategy` | Characters or entities | Nonliving construct model | Runtime support only in stock repo |
| `BrainConstructHealthStrategy` | Characters or entities | Construct model with brain-style vital targeting | Seeded for stock robot utility constructs |
| `RobotHealthStrategy` | Characters or entities | Mechanical or synthetic model with robot wound semantics | Seeded for the articulated stock robot line |
| `BaseHealthStrategy` | Shared base | Shared implementation infrastructure, not a stock selectable endpoint by itself | Not seeded directly |

`BrainHitpoints` supports independent opt-in controls. `UseStun` tracks stun in HealingSimple wounds, uses configurable `MaximumStunExpression` and `HealingTickStunExpression`, reports the reserve in the HP prompt and produces native unconsciousness at exhaustion. Its default is off. `UseCellularDamage` allows cellular/toxin injury without requiring heart simulation; absent XML retains the former `CheckHeart` behaviour. `SeparateCapacityPenalties` defaults off and honours explicitly marked `ICapacityOnlyHitPointsPenalty` effects as healing ceilings, without counting their negative capacity bonus as additional current-HP loss. Current HP, critical injury, health percentages and wound penalties use consistent accounting. All compatible organic wound damage setters honour `IHitPointHealingCeiling`, preventing hidden healing below a reduced cap and free HP when a penalty expires. Ordinary maximum-HP effects retain their existing semantics.

The builder options are `usestun`, `maxstun`, `healstun`, `usecellulardamage` and `separatecapacitypenalties`. These values survive strategy save/load/clone. The Armageddon worldfile import opts its HP strategies into them; other games retain their existing definitions. Natural stun recovery can be blocked independently through `IPreventNaturalStunRecoveryEffect`; both online and offline paths honour it, while explicit healing is unaffected.

`ICurrentHitPointsStrategy` supplies model-specific current-HP accounting where needed. The shared `IHealthStrategy.CurrentHitPoints(owner)` extension otherwise keeps the native maximum-minus-wounds calculation. FutureProg `healthremaining`, configured item-consequence floors and psionic rejuvenation use this surface, so they agree with prompts and cure eligibility under an optional capacity ceiling. Rejuvenation also caps its target at the actual current healing capacity rather than charging for healing that the ceiling refuses.

### Optional negative HP and critical recovery

`BrainHitpoints` keeps existing death-at-zero behaviour unless `UseNegativeHitPoints` (`negativehp`) is enabled. With it enabled, signed current HP is still calculated from native wounds, without a second HP field. `DeathHitPoints` (`deathhp`), `UnconsciousHitPoints` (`unconscioushp`) and `MortallyWoundedHitPoints` (`mortalhp`) default to -11, 0 and -3. Death takes priority; living characters at or below the unconscious threshold remain natively unconscious. The mortal threshold marks critical injury and the HP prompt. Brain destruction, heart failure, stun and explicit death retain their independent semantics.

`UseCriticalRecovery` (`criticalrecovery`) adds an opt-in active-body minute recovery policy through `ICriticalHealthRecoveryStrategy`. Builders select an attribute with `criticaltrait`, set native difficulty numbers with `criticaldifficulty` / `mortaldifficulty`, and set HP amounts with `criticalhealing` / `criticaldamage`. Each active minute in the configured unconscious HP range makes one native attribute check, healing on success or inflicting direct HP damage on failure. Normal damage healing is suspended throughout that range, including offline healing; stun recovery remains independent. Critical progression itself is not simulated offline. Until a recovery attribute is selected the optional recovery policy is inactive and does not suspend ordinary healing. These settings persist in the strategy definition and clone with it; old definitions remain disabled.

An applicable `IgnoreHitPointUnconsciousness` character merit suppresses HP-based unconsciousness and the older critical-injury knockout, but never changes the HP death threshold or suppresses other causes. Its normal applicability prog can make it conditional. The Armageddon Mul race receives this merit as **Mul Rage**, applicable only while native combat frenzy is active.

FutureProg `adjusthitpoints(character, amount)` supplies explicit nonmagical native HP repair (positive) or direct HP harm (negative). It requires a living character whose strategy exposes signed current HP, honours wound healing ceilings, does not heal stun, and never resurrects. Damage uses the native direct-consequence contract and can kill. It returns false for unsupported/invalid targets. An optional third argument, `adjusthitpoints(character, nonpositiveAmount, nonnegativeStun)`, applies direct HP and stun consequences together. It refuses unsupported channels without partial damage and does not allow healing combined with stun harm. The two-argument overload is unchanged. The same operation powers critical recovery and imported bandaging. The read-only character prog property `isdead` exposes native death state, independently of HP, for treatment eligibility.

### Direct costs with the HP strategy

`BrainHitpoints` implements the existing independent direct-health-cost contract using native `HealingSimpleWound` cellular wounds. Damage is supported universally; stun requires `UseStun`; pain is unsupported. Direct costs bypass combat armour, protection effects and the ordinary `UseCellularDamage` switch. New and existing wounds receive exact native channel amounts, including consequences exceeding the initial bodypart cap. Wound persistence, recovery and consciousness remain native.

Voluntary planning retains bodypart, severity and available-health/stun checks. Punitive item consequences may incapacitate and continue charging stun when health has reached the configured floor. With separate capacity accounting enabled, damage inputs account for any headroom above the visible HP cap so the quoted health loss is exact; this does not grant healing when the capacity penalty expires.

### Builder surface
Health strategies now participate in the ordinary non-revisable editable-item workflow. Builders use `healthstrategy` (alias `hs`) to list, show, edit, create, and clone strategy definitions.

Type discovery is driven by `BaseHealthStrategy` registrations rather than hard-coded command switches:

- `healthstrategy types` lists the registered strategy families with blurbs.
- `healthstrategy typehelp <type>` shows the registered help text for a family before creation.
- `healthstrategy edit new <type> <name>` invokes the registered builder loader for that type.
- `healthstrategy clone <which> <name>` duplicates the strategy definition and clones any linked `TraitExpression` records used by that strategy.

Shared editable commands such as `name` and `lodge` live on `BaseHealthStrategy`. Concrete strategies handle their own subtype-specific builder commands and then fall back to the base implementation.

### Design implication
Health strategies are how FutureMUD keeps one set of command surfaces usable across very different bodies. The same command module can inspect wounds on a human, a robot, or a game item, while the strategy and wound family decide what those actions actually mean.

## Wounds
### `IWound`
`IWound` is a rich contract rather than a label.

An `IWound` can expose:

- the affected bodypart
- a severed bodypart reference
- lodged objects
- bleed status
- original and current damage
- current pain, stun, and shock
- severity
- infection state
- treatment gates through `CanBeTreated`, `WhyCannotBeTreated`, and `Treat`
- healing and exertion behavior

### Wound families in current runtime
| Wound class | Role |
| --- | --- |
| `SimpleWound` | Core wound base behavior shared by multiple concrete wound paths |
| `HealingSimpleWound` | Shared healing-oriented behavior for wounds that naturally tick toward recovery |
| `SimpleOrganicWound` | Main organic character wound model, including bleeding, infection, cleaning, tending, closure, and lodged-object logic |
| `BoneFracture` | Bone-specific injury model with relocation, immobilization, and surgical reinforcement stages |
| `RobotWound` | Mechanical wound model with leakage, sealing, repair, and lodged-object support |

### Wound design considerations
The wound model cares about sequence and local state. Examples:

- Organic wounds usually cannot be cleaned or tended while actively bleeding.
- Wounds with lodged objects block several other treatments until the object is removed.
- Wounds must generally be trauma-controlled before they can be closed.
- Bone fractures must be relocated before non-surgical immobilization is valid.
- A worn immobilising component derives its active fracture association from its actual stored wear locations, rather than re-evaluating a potentially state-dependent wear profile. Removing or changing the worn profile clears that association; another immobiliser can take it over only when it is directly worn over the same fracture, while load-time inventory restoration recomputes it without a separate persistence record.
- Robot wounds use fluid-leak and repair semantics rather than organic infection and antiseptic logic.
- Robot wounds do not contribute pain, while robot status still hinges on organ function, stun, fluid loss, positronic-brain integrity, and power-core integrity.

This gives FutureMUD a deliberately procedural medical game loop instead of a flat "use heal item" mechanic.

## Infections
### Runtime model
An infection can belong to a wound, a particular bodypart, organ or bone, or the whole body. The runtime tracks the following properties.

- a type
- intensity
- virulence and immunity values
- persisted virulence difficulty and virulence multiplier data
- stage progression
- optional spread behavior
- optional direct damage output
- wound-tag reporting for examinations

Infection ticks advance the illness between treatments. The engine queues a new infection for saving and applies its symptoms only once a body or wound accepts it. A wound has one infection slot. Fresh local exposures of a type already present at that location are ignored, including spread back to the source or to an already infected sibling organ. Staff using `infect` receive an explanation if no eligible target is available.

### Saved infections and symptoms

The loader resolves the body's anatomy and wounds before activating saved infections. A whole-body infection has neither a wound ID nor a bodypart ID. An unresolved explicit target, a wound on the wrong part, an incompatible health strategy or a detached item leaves the row inactive. It cannot generate whole-body symptoms. The loader preserves stored rows, including distinct local infections that share a type and target. If several records name a single wound, the first valid row in ID order occupies its slot. Combat simulation copies retain distinct local exposures and map wound infections to the corresponding simulated wounds.

The health report describes a systemic infection as affecting the whole body. The staff command `cure <target> infections` removes the active body and part infections from both memory and storage. Wound infections, detached infections and unresolved records remain untouched.

Nausea and spell symptoms belong to the accepted infection instance. Suspending or removing it releases its own effects. See [severed bodyparts](Health_Adjacencies_and_Items.md#severed-bodyparts) for the transfer rules.

### Implemented infection families
| Infection type surface | Current concrete support | Notes |
| --- | --- | --- |
| `Simple` | `SimpleInfection` | Generic organic infection progression |
| `Gangrene` | `Gangrene` | Specialized severe infection path |
| `Necrotic` | `NecroticInfection` | Infectious spread model plus necrotic damage ticks |
| `Infectious` | `InfectiousInfection` | Simple infection model plus proximity-based spread to other characters |
| `FungalGrowth` | `FungalInfection` | Similar to simple infection, but resisted by antifungal effects rather than antibiotics and accelerated by wet or hot conditions |

### Configured infection definitions

`ConfiguredInfection` is a persistent whole-body illness defined by an Infection drug-effect profile. Its symptom drug is reconciled through the native drug-effect handlers without physical dosing. Definitions select native immune progression or fixed active-play duration, and periodic or symptom-episode-triggered room transmission. The legacy terrain infection selector excludes this family because it requires a particular definition drug, rather than an enum alone. See [drug architecture](../Drugs/Drug_System_Design.md#infection-causing-drugs-and-infection-owned-symptoms) and [builder workflow](../Builder%20Guides/Drug_Builder_Guide.md#configuring-an-infection).

### Infection interactions
Infections currently interact with:

- wound cleanliness and antiseptic treatment
- infection resistance merits
- antibiotics and antifungal resistance effects through the drug system
- triage and examination reporting
- bodypart-specific wound state
- proximity and contact exposure for infectious families
- direct necrotic damage for necrotic families

### Current implementation detail
The infection runtime now includes the previously partial pieces that mattered most to play:

- `Infection` persists both virulence difficulty and virulence multiplier.
- `SimpleInfection` applies and removes a concrete nausea effect as infection intensity changes.
- `InfectiousInfection` uses real local proximities when attempting to spread to nearby characters.
- `NecroticInfection` converts infection intensity into ongoing necrotic damage.
- `FungalInfection` progresses much faster when the affected area is wet or the patient is running hot.

## Health-Related Merits and Flaw-Like Configurations
There is no separate flaw subsystem in the current repository. Health-related disadvantages are represented through the merit system, negative or selective merit data, or ordinary character configuration.

### Relevant merit classes
| Merit class | Health impact |
| --- | --- |
| `AdditionalBodypartMerit` | Adds bodyparts and therefore changes anatomical and wound routing possibilities |
| `AllInfectionResistanceMerit` | Broad resistance to infection |
| `BoneHealthMerit` | Changes fracture resilience or bone-health behavior |
| `DrugEffectResistanceMerit` | Reduces intensity of whole drug-effect families |
| `SpecificDrugResistanceMerit` | Reduces intensity of individual drugs |
| `LiverClearanceMerit` | Multiplies effective liver clearance after organ-function/injury scaling, for alcohol and all active drugs, including beneficial drugs |
| `NeedRateChangingMerit` | Changes hunger, thirst, alcohol, or similar need rates |
| `OrganHitChanceReductionMerit` | Makes organ hits less likely |
| `SurgeryFinalisationMerit` | Modifies invasive procedure closure or recovery support |
| `WillToLiveMerit` | Modifies survivability-relevant thresholds such as hypoxia and vital recovery behavior |
| `FixedBloodTypeMerit` | Locks or constrains blood typing |

`Body.LiverAlcoholRemovalKilogramsPerHour` applies active `ILiverClearanceMerit` factors after organ-function scaling. Active needs and active-drug metabolism consume the same effective clearance; do not also attach an alcohol needs-rate multiplier for the same benefit. A failed liver still clears nothing. This changes clearance rate, not drug effect resistance, latent absorption or direct poison damage.

### Design implication
These merits are not cosmetic. They plug directly into infection resistance, drug intensity adjustment, need decay, wound routing, and survival thresholds. In practice they are part of the health model, not merely part of character flavor.

## Verified Current Behavior Summary
The current health runtime is built around these truths:

- `IBody` is the integration center.
- `IHealthStrategy` defines how damage is interpreted.
- `IWound` stores local injury state and treatment logic.
- `IInfection` is a live secondary system, not just a wound tag.
- Merits materially alter how health systems behave.

## Seeded Defaults Summary
Stock seeders currently bias toward:

- organic character play
- `BrainHitpoints` and `ComplexLiving` strategies
- standard corpses
- broad anatomical detail for humans and animals

Detailed stock surgery and drugs are handled separately and are described in [Health Seeder State and Gaps](./Health_Seeder_State_and_Gaps.md).

## Gaps and Extension Pressure
The current runtime already suggests several extension paths:

- broader stock use and tuning of the now-implemented infection families
- broader stock use of non-organic health strategies
- clearer negative-health templates if a dedicated flaw subsystem is ever added
- broader stock content that actually uses the newer infection, breathing, and recovery runtime hooks

### Direct costs with the HP strategy

`BrainHitpoints` implements the existing independent direct-health-cost contract using native `HealingSimpleWound` cellular wounds. Damage is supported universally; stun requires `UseStun`; pain is unsupported. Direct costs bypass combat armour, protection effects and the ordinary `UseCellularDamage` switch. New and existing wounds receive exact native channel amounts, including consequences exceeding the initial bodypart cap. Wound persistence, recovery and consciousness remain native.

Voluntary planning retains bodypart, severity and available-health/stun checks. Punitive item consequences may incapacitate and continue charging stun when health has reached the configured floor. With separate capacity accounting enabled, damage inputs account for any headroom above the visible HP cap so the quoted health loss is exact; this does not grant healing when the capacity penalty expires.
