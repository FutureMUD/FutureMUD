# FutureMUD Health System: Adjacencies and Items

## Scope
This document covers health-adjacent systems that are tightly coupled to the body and medical runtime:

- breathing
- needs
- corpses and severed bodyparts
- game items that directly participate in health
- cross-cutting effects that glue long-running behavior together

## Breathing
### Core model
Breathing is a strategy-driven subsystem exposed through `IBreathingStrategy`.

Breathing matters because it directly participates in:

- whether a character can stay conscious and alive
- held-breath timing
- hypoxia and suffocation damage
- the value of rebreathers and breathable environments
- organ-function dependencies such as lung, trachea, and heart performance

### Strategy families
| Strategy | Current role | Stock seeding status |
| --- | --- | --- |
| `LungBreather` | Standard lung-based breathing with support for breathable fluids, organ checks, and rebreathers | Seeded for humans and many animals |
| `GillBreather` | Water or fluid-breathing model | Seeded through animal race setup |
| `BlowholeBreather` | Specialized aquatic or semi-aquatic breathing model | Seeded through animal race setup |
| `NonBreather` | Bodies that do not breathe | Runtime support present; can be assigned by race configuration |
| `PartlessBreather` | Bodies without the normal organ-part assumptions of a lung breather | Runtime support present; can be assigned by race configuration |

### Current implementation notes
`LungBreather` currently considers:

- whether the environment provides breathable fluid
- lung, heart, and trachea function
- internal bleeding implications
- anesthesia and related impairment
- `IStopBreathing` effects that can forcibly prevent breathing
- gas support from any `IProvideGasForBreathing` source, not only rebreathers

The breathing heartbeat first respects the body's effective `NeedsToBreathe` property. An immortal administrator whose body suspends physical contact therefore does not invoke its breathing strategy, receive held-breath text, accumulate held-breath time, or begin hypoxia ticks. While breathing is exempt, any stale held-breath timer is cleared so removing the exemption resumes ordinary breathing cleanly.

### Breathing rate, elapsed time, and finite supplies
`BreathingVolumeExpression` is configured in **litres per real minute**, as advertised by race building. `Race.BreathingRate(body, fluid)` returns that expression multiplied by the race's breathing multiplier for the fluid. It remains a rate; consumers convert it to a volume:

```text
base volume = BreathingRate(body, fluid) * elapsed.TotalMinutes / UnitManager.BaseFluidToLitres
```

Gas supply volumes and filter capacities use world base fluid units at one atmosphere. For example, an expression of `7`, a fluid multiplier of `1`, and one litre per base unit require `7/6` litres over ten seconds and `7` litres over one minute. If a base unit is one millilitre (`BaseFluidToLitres = 0.001`), the same ten seconds require `1166.666...` base units. The fluid multiplier is applied once, inside `BreathingRate`.

`Body.DoBreathing` measures elapsed active time with the ambient runtime clock's monotonic timestamps. Stamina startup still invokes its immediate callback, but a new breathing subscription has zero elapsed time and incurs no withdrawal or held-breath advance. A global heartbeat arriving two seconds after startup charges two seconds. Repeated callbacks without time passing charge nothing. Delayed callbacks process the actual interval, rather than assuming ten seconds. Stopping stamina ticking retains any unprocessed active fraction in memory; restarting settles that fraction once and excludes time while stopped. Pending time is not persisted across server shutdown or body reload. Exertion, equipment and fluid are sampled when the callback runs; this correction does not add continuous equipment-history accounting.

Lung, gill, blowhole and partless strategies advance or recover held-breath time by the supplied elapsed duration. Non-breathers do nothing. The one-argument strategy `Breathe(body)` entry point remains available for an explicit ten-second simulation step; production body callbacks use `Breathe(body, elapsed)`.

Only the lung strategy currently withdraws wearable gas supplies. Rebreathers forward the already-converted volume to their connected gas tank; breathing filters subtract that volume divided by their configured filter capacity from cartridge condition. A withdrawal that exactly empties a tank, or exhausts a cartridge, is judged using the gas delivered before depletion changes the device's gas. Insufficient tanks retain the existing whole-interval policy: preflight fails, no partial withdrawal occurs, and held-breath time increases for the interval. An empty tank no longer supplies gas; an exhausted filter passes the ambient gas. Gill, blowhole and partless strategies retain their existing ambient-fluid selection and do not gain equipment support.

Magical gas-carrier exposure and liquid respiratory sample volumes also convert the rate to an elapsed base volume. Environmental injury timing retains its separate existing sampling and ten-second cap.

This is an intentional runtime correction with **no race-expression, seeder-data, item-capacity, migration, or existing-world database update**. With default units and multiplier `1`, finite tanks and filters now last six times as long under regular ten-second callbacks: `7` previously drained `42 L/min`, whereas it now drains `7 L/min`. Startup no longer adds an extra ten-second charge. Worlds whose expressions were manually tuned around the old overconsumption should review those custom settings separately. Sweat rates are outside this correction.

## Needs
### Core model
Needs are separated from wounds but still participate in health because they alter long-term survival and body-state management.

`INeedsModel` is the contract that controls ongoing hunger, thirst, alcohol, water, and related fulfillment or decay behavior.

Race data controls both the rate and capacity of hunger and thirst. `HungerRate` and `ThirstRate` multiply the active heartbeat decay speed, while `MaximumFoodSatiatedHours` and `MaximumDrinkSatiatedHours` cap how many positive satiation hours a character of that race can store. The player-facing labels scale from these caps: food becomes peckish/full/absolutely stuffed at 25/50/75% of the food limit, and drink becomes not thirsty/sated at 50/75% of the drink limit. Builders edit these through the race-building `hunger`, `thirst`, `hungerlimit`, and `thirstlimit` options.

Entering the `Hungry`, `Starving`, `Thirsty`, or `Parched` category fires a self event and a matching local witness event after the needs model commits the transition. Heartbeat updates that remain within the same category do not fire; witness handlers and the actor's location are snapshotted before self callbacks. FutureProg character properties expose `foodsatiatedhours`, `drinksatiatedhours`, `waterlitres`, `hungerstatus`, `thirststatus`, and race capacity hours. No-needs food/drink reserves are represented by the largest number FutureProg can store. `fulfilneeds` applies explicit finite additions through the native model; `satisfyneeds` raises selected hunger/thirst to their comfortable 50% race-capacity thresholds and drink water to half of native body water capacity.

### Needs model families
| Needs model | Current behavior | Current stock usage |
| --- | --- | --- |
| `NoNeedsModel` | No active need decay | Explicitly used for some defaults, chargen settings, and all dead characters |
| `PassiveNeedsModel` | Supports change when something acts on the needs directly, but does not drive active decay in the same way as the full model | Runtime support present |
| `ActiveNeedsModel` | Full ticking hunger, thirst, alcohol, and water behavior with merit and effect modifiers | Runtime support present |
| `ActiveNoThirstNeedsModel` | Full ticking hunger, satiation reserve, and alcohol behavior while thirst remains permanently sated and water loss does not decay | Fully aquatic stock wildlife |

Needs models persist their stable `ModelName` discriminator. `ActiveNoThirst` is the persisted token for the aquatic model. The seeded race register `UseActiveNoThirstNeeds` takes precedence over `UseActiveNeeds` in `WhichNeedsModel`; the rerunnable Animal and Wildlife Catalogue seeders repair that register, its false default, the FutureProg, and stock aquatic race values. Fully aquatic fish, sharks, crustaceans, jellyfish, cephalopods, pinnipeds, and cetaceans use it; amphibians and waterfowl do not.

### Health interaction
Needs influence health indirectly rather than by creating `IWound` objects.

They matter because:

- some bodies should temporarily ignore needs, especially dead characters
- drug and alcohol state interacts with the needs model
- `NeedRateChangingMerit` modifies the speed of needs
- `DelayedNeedsFulfillment` and related effects delay or smooth out need resolution

When a character dies, `CharacterHealth` explicitly switches the character to `NoNeedsModel`. When resurrected, the needs model is reloaded from chargen or configured defaults.

## Corpses and Severed Bodyparts
### Death flow
When a character dies:

- the character state becomes dead and deceased
- the race's corpse model is consulted
- if the model is configured to create corpses, a corpse item is created through `CorpseGameItemComponentProto.CreateNewCorpse`
- the body is transitioned to dead state
- the player-facing dead character is pushed to `NoNeedsModel`

This means death is both a character-state change and a world-item creation event.

### Corpse model support
Current runtime corpse model types:

| Corpse model | Role | Stock seeding status |
| --- | --- | --- |
| `StandardCorpseModel` | Decaying corpse model with terrain-based decay and decay-state descriptions | Seeded in stock human and animal content |
| `NonDecayingCorpseModel` | Static corpse description model with no decay progression | Runtime support present; not broadly stock seeded |

`StandardCorpseModel` sentence-cases its own description template before inserting character descriptions. This preserves the intended lowercase continuation at visual line wraps already present in those inserted descriptions.

### Severed bodyparts
Severed parts are part of the same conceptual system as corpses. Wounds can reference severed bodyparts, corpse models can describe severed remains, and cleanup or restoration flows may need to manage them explicitly.

When a body loses a part, its local infections stop affecting the donor. `Infections.SeveredItemId` identifies the exact item holding an infection from a removed part, organ or bone. A wound that travels with the item retains its existing wound link. An organ that remains on the donor keeps its active infections. Organ excision still removes the organ's wounds, while local infections follow the excised organ.

Replantation and transplantation check the donor identity, the stored wound or item link, and the recipient's resulting anatomy before moving tissue. An unresolved claim stops the procedure and retains the item. Successful surgery transfers the same infection records to the recipient before consuming the item. Regrowth or a replacement with the same prototype cannot claim them. Discarding an item deletes the infections still bound to it through the item or its wounds.

The migration leaves old item links empty. It does not infer a historical transfer from matching anatomy or delete ambiguous rows. See [saved infections and symptoms](Health_Core_Runtime.md#saved-infections-and-symptoms).

## Game Items in the Health System
### Items as wound owners
FutureMUD does not reserve health logic only for characters. `GameItem` implements `IHaveWounds`.

That means game items can:

- have a health strategy
- accumulate wounds
- use wound severity logic
- be repaired or destroyed through wound processing

Stock item content uses the `GameItem` health strategy seeded in `CoreDataSeeder`.

### Health-adjacent item component families
| Interface or component | Role in health play |
| --- | --- |
| `ITreatment` and `TreatmentGameItemComponent` | Reports actions, difficulty, capacity and remaining stock. A [linked treatment](Medical_Supplies_and_Medicated_Treatments.md) delivers one contact dose with a configured bedside action |
| `ICorpse` and `CorpseGameItemComponent` | Turns items into corpses and severed remains with owner and decay context |
| `ICannula` and `CannulaGameItemComponent` | Supports vascular access and cannulation procedures |
| `IVBagGameItemComponent` | Supports infused liquids and IV-style medical logistics |
| `IImmobilise` and `ImmobilisingGameItemComponent` | Associates a worn splint or cast with fractures beneath its active wear profile |
| `ICrutch` and `CrutchGameItemComponent` | Lets a correctly side-aligned held or wielded mobility aid substitute for an unusable leg |
| `IProvideGasForBreathing` and `RebreatherGameItemComponent` | Supplies breathable gas to bodies that need it |
| `BreathingFilterGameItemComponent` | Modifies the breathing stream through equipment |
| `IDefibrillator` and `DefibrillatorGameItemComponent` | Equipment-gated electrical rescue support |
| `IExternalOrganFunction` and `ExternalOrganGameItemComponent` | External artificial-organ support for body systems |
| `IImplant` and `ImplantBaseGameItemComponent` | Core implant behavior shared by specialized implant types |
| Implant computer host, storage, terminal, and A/V recorder | Powered cybernetic computer peripherals; peer assignment is restricted to implants in the same body on the same powered neural interface |
| `IOrganImplant` and `ImplantOrganGameItemComponent` | Implanted artificial organs and organ augmentation |
| `ImplantPowerPlantGameItemComponent`, `ImplantPowerRouterGameItemComponent`, `ImplantPowerSupplyGameItemComponent` | Power infrastructure for advanced implants |
| `ImplantRadioGameItemComponent`, `ImplantTraitChangerGameItemComponent`, container-style implant components | Advanced implant payloads that sit adjacent to the health framework |
| Prosthetic component prototypes in seeders | Replacement limbs and eyes that restore compatible severed functionality; functional exact-target prostheses do not disable their replacement bodypart |

### Design implication
The item system makes health extensible without constantly adding new commands. Once the correct interfaces and components exist, bodies, surgeries, breathing, and treatment code can discover and use those items through shared contracts.

## Cross-Cutting Effects
Effects are the main glue layer that turns health actions into ongoing states.

### Key effect groups
| Effect group | Concrete effects | Runtime role |
| --- | --- | --- |
| Wound-care actions | `CleaningWounds`, `TendingWounds`, `RepairingWounds`, `RelocatingBone`, `AntisepticProtection`, `AntiInflammatoryTreatment`, `SupressWoundMessages` | Timed treatment actions, antiseptic persistence, bodypart-scoped pain relief, and output control |
| Rescue and circulation | `PerformingCPR`, `CPRTarget`, `StablisedOrganFunction` | Tracks who is performing CPR, who is receiving it, and whether organ function has been temporarily restored |
| Drug-driven modifiers | `HealingRateDrug`, `ThermalImbalance`, `DrugThermalImbalance` (legacy load path), `DrugInducedMagicCapability`, `PacifismDrug`, `OrganFunctionDrugEffect`, `VisionImpairmentDrugEffect`, `AdrenalineRush`, `AdrenalineHeartSupportEffect`, `DrugInducedParalysis`, `InfectionNausea` | Converts drug totals and infection state into persistent character-state changes, including shared staged hypo or hyperthermia consequences |
| Long-term health modifiers | `HealingRateEffect`, `LimbMissingBoneEffect`, `SurgeryFinalisationRequired` | Connects wounds, missing structure, and surgery follow-up to the wider effect system |
| Need timing | `DelayedNeedsFulfillment` | Delays or stages need resolution instead of resolving it instantly |

### Why effects matter
Without effects, health would be mostly instant command resolution. Effects let FutureMUD represent:

- ongoing CPR instead of a one-line revive
- staged wound cleaning and tending
- lingering antiseptic protection
- temporary organ stabilization
- active drug states that continue to matter between commands

That is one of the main reasons the health system feels integrated into the rest of the engine rather than like a separate minigame.

## Verified Current Behavior Summary
The adjacent systems are not optional extras. In current FutureMUD they are part of health proper:

- breathing determines whether a body can remain viable
- needs determine whether a body has long-term upkeep pressure
- corpses and severed parts persist death and injury into the world state
- items are active participants in treatment, life support, and replacement anatomy
- effects carry long-running medical state between commands

## Seeded Defaults Summary
Stock content currently provides:

- breathing model setup through race seeders
- standard corpse models
- low-tech prosthetics, bandages, splints, sutures, and cannula items
- IV and prosthetic component prototypes

By contrast, many higher-tech medical item systems are present in runtime but are not broadly seeded by default.

## Gaps and Extension Pressure
The clearest extension paths in this area are:

- broader stock use of advanced implant and external-organ systems
- stock defibrillator and rebreather item content
- more worlds taking advantage of passive and active needs outside the current default paths
