# Embodied NPC world actions

An AI-controlled NPC acts through a small set of named abilities. The builder decides which abilities the character has and where it can use them. The model decides what it wants to do, chooses a target and responds to what happens. Ordinary game rules still decide whether it succeeds.

Start with [building a controller](Embodied_NPC_Controller.md#building-a-controller) and [tiered thinking](Tiered_NPC_Thinking.md). The examples below assume an active embodied definition, a suitable NPC body, an enabled world profile and at least one permitted room. They add grants to the definition open for editing. They do not turn on the world service.

## Giving an NPC a job it can finish

A caretaker needs to fetch, use and put away the same physical object, including when an object has moved since a previous visit. A caretaker could start with these grants.

```text
ai set tools list
ai set tools show close
ai set tools add inspect
ai set tools add get
ai set tools add open
ai set tools add put
ai set tools add close
ai set tools add give
ai set tools add fill
ai set tools add speak
ai set tools add wait
ai set thinking routine tools inspect get open put close give fill speak wait
ai set thinking route direct reasoning
ai set thinking route periodic routine
ai set wake interval 2m
```

Skip grants that are already present. The Routine command **replaces** the subset for that level. Include anything the body should retain there. Each tool must also be present on the definition. Use `ai set tools show <name>` to check both grants, the tool's purpose and any combat route requirement. A grant makes the tool eligible. The live scene determines whether it is offered.

Give the caretaker a responsibility such as “Leave borrowed things where their owners can find them, and keep the common room ready for visitors.” Supply a reason for caring about the room, a voice and room boundaries. Supply the physical objects in the game. The controller has no concept of a school, a particular cupboard or an expected sequence.

* Appraisal can notice relevant events and hand them on. It has no world actions.
* Routine can inspect, adjust its immediate plan and make **one** practical response on a wake. It needs a later wake for another action. Periodic wakes work well for ongoing chores. A quiet character can have the interval off and respond only to events.
* Reasoning can discover a group, take several actions and talk, within the shared deadline and call budget. Speaking ends a successful turn. Native travel that has started also ends the action loop. A character can move silently or decline to help. A promise alone has no effect on the world.

For a one-off request involving several operations, route the event to Reasoning or enable a route that can resume the task. If a task competes with an existing plan, check which goal the NPC is pursuing first. A teacher with a standing intention to leave a room may walk away from a request for help even when treatment is available. A plan by itself does not schedule a wake. Use `ai agent plan <npc>`, `ai agent status <npc>` and `ai agent trace <npc>` to compare the intention, the most recent result and the actual decisions. Check the world from the other side of the interaction as well.

## Check authority before offering work

Use `ai agent check <npc>` to check the controller, room, competing behaviour and routes. Rehearse an event with `ai agent simulate <npc> <event>`. Senior staff can add `detail` for local exclusions. These commands do not request a model decision. Observations are limited to the current scene and the relevant thinking level. Each action must pass its own live checks. A pending lesson or invitation can become invalid before the player agrees. Disabling the service, changing the controller or pausing the actor can cancel permission even if the original settings are restored before acceptance.

Use `ai set transfer` to constrain `give`, `put` and `drop` independently of which items a character remembers. A protected item inside a bag can block transfer of the bag. A restricted recipient group also prevents a public drop or depositing the item outside the NPC's own inventory. With no transfer policy, existing grants retain their normal scope. See the [lending example](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md) before granting custody of an important object.

## Walking together

A guide and a visitor can agree to walk together. Give the guide a reason to help and the local knowledge a person in that job would have. Allow the rooms in which they may operate. The model chooses a destination and each individual exit. The controller supplies no route, destination lookup or teleport.

For an existing tiered NPC, this example enables both roles. Keep the normal speech routes and make sure the chosen level is enabled in the world profile.

```text
ai set tools add move
ai set tools add end_travel
ai set tools add offer_to_guide
ai set tools add join_as_follower
ai set tools add follow
ai set thinking route companion reasoning
ai set tools show offer_to_guide
```

A guide needs `move`, `end_travel` and `offer_to_guide`. A follower needs `move`, `end_travel`, `join_as_follower` and `follow`. Omit the roles you do not want. The companion event is off by default. It can go to Appraisal, Routine or Reasoning. If Routine is to act, include its role's grants in `ai set thinking routine tools` along with the other actions it may use. This command replaces the current list. Routine can take one practical action and may ask for a review. Appraisal sees the role and whether the travellers are together, without any action handles.

* **NPC leads.** `offer_to_guide` offers a walk. The player can use `accept travel` or `decline travel`. Acceptance starts ordinary, voluntary following. Each guide step needs a fresh, visible and permitted exit. Both bodies attempt the crossing separately at their own speeds. The next observation pairs the promised destination with the room as seen by the guide and marks the visible return through the same passage. The model decides whether to go on, turn back or end the walk. An offer alone never starts movement.
* **Player leads.** `join_as_follower` asks to come along. Once accepted, a witnessed departure can make `follow` available for one exit for up to 45 seconds. The NPC keeps its intended stopping point and sees which exit it witnessed the guide take. It still decides whether to go. If the player has gone farther, the NPC sees no trail beyond the witnessed step.
* **Either can stop.** Use `stop travel` as the player or `end_travel` as the NPC. A player following a guide can also use `follow self`. These release only this agreement. Each uncompleted shared crossing rechecks consent. People who already reached the other side stay there. Saying goodbye leaves an agreement in place until someone ends it or it expires.

Each offer lasts one minute. An accepted walk is limited to ten minutes and twelve NPC crossings. This first version supports one player and one NPC on room exits, with no existing party, mount, rider, drag, competing follow or patrol. There is no automatic route travel. A change of controller, disabling the service or reloading the world releases the agreement. A saved intention to help someone can survive the agreement. A fresh offer and acceptance are needed to walk together again.

The `companion` event reports acceptance, separation, arrival together, refusal or an ended walk. It leaves a pause for the slower walker and a chance to stop. It works with the periodic timer off. A direct conversation with the companion includes the pending arrival, so a second level does not act on that same arrival after replying. When follow-up speech is enabled, the pair can keep talking in the next room. An in-character request to pause is for the model to interpret. The player can always end the agreement with `stop travel`. Events coalesce and share the normal queue, deadline, model and token limits. Check `ai agent plan <npc>` for the active agreement and `ai agent trace <npc>` for the signals and actual selections. A decision to wait can leave a character waiting for speech, a change during the walk or the next configured periodic wake. A companion wake can lead to another action after a plan edit. See [checking an intention against the scene](Tiered_NPC_Thinking.md#when-an-intention-may-be-obsolete).

## Action reference

Each name in backticks is a separate grant. Entries in the scene describe what the actor can currently perceive. A visible lock can be reported beside the door or container. Seeing no lock does not prove the way is clear. The pace choices show whether each change would speed up or slow down that posture. A visible option can fail when attempted. A locked cupboard, an empty lamp or a hand that became occupied are useful information for the next decision.

| Group | Tools | What changes and what can stop it |
| --- | --- | --- |
| Senses | `inspect`, `watch`, `stop_watching`, `search_tracks` | Look at the room, visible objects, accessible contents or inventory. Watch a visible adjacent exit or start a timed search. Inspection does not take things out of storage. |
| Senses | `scan_layers` | Spend a check looking at other heights or depths in the same room. The player quick scan determines the visible sample of people and loose items. No adjacent rooms, remote action handles or ranged targets. A missed sighting does not prove someone left. |
| Objects | `get`, `put`, `give`, `drop` | Move a whole item. Putting and giving use offered item and destination pairs. A recipient's ability to accept the item matters. Getting something from a container removes it. |
| Objects | `open`, `close` | Operate a reachable lid or a door on a visible permitted exit. Closing leaves the contents inside. A permanently open vessel has no close action. |
| Objects | `fill` | Pick a vessel and source pair from `fill_options`. The NPC holds the empty open vessel. Draw up to capacity from a reachable open ordinary vessel or water source on the ground or in the NPC’s hands. This excludes projection-only supplies, scripted draws, mixing and other people’s equipment. Visible appearance gives no guarantee about the liquid. |
| Objects | `knock`, `unlock`, `lock` | Knock on a closed door without crossing it. Try one installed lock by normal access or an applicable key already in hand. Unlocking leaves a door closed. Opening, crossing, closing and securing it each need their own decision. |
| Equipment | `wear`, `remove` | Wear a held item using its normal profile or take off an exposed garment into a free hand. Fit, layers and body restrictions still apply. |
| Equipment | `light`, `extinguish` | Change a reachable lamp's actual lit state. The light component decides if this can work without another ignition item. An empty lamp can refuse. |
| Movement | `move`, `position`, `pace` | Use a visible permitted exit, take a supported posture in the room or beside a loose object, or choose an actual speed for a particular posture. A speed change selects the character’s pace for that posture. Check it again after a reload. It does not start travel. |
| Movement | `offer_to_guide`, `join_as_follower`, `follow`, `end_travel` | [Agree on a walk](#walking-together), lead with `move`, take a witnessed exit as a follower, or part ways. The other person retains control. |
| Movement | `fly`, `land`, `swim`, `ascend`, `descend`, `climb_up`, `climb_down` | The body's capabilities, current posture and local terrain matter. Go one layer at a time. A room boundary requires a separate exit action. These tools exclude mounted or carried travel and forced high-altitude landings. |
| Care | `check_health` | Look for injuries on self or a visible person within reach. Only self gets stamina. Use a glance at others during combat. Concealed wounds, internal diagnoses and administrator reports are unavailable. |
| Care | `bind` | Begin ordinary timed care for visible, treatable bleeding outside combat. Existing medical permission or self-care allows a start. Otherwise the patient gets a 30-second `accept bind` or `decline bind` proposal. Consent, the start, subsequent checks and the final outcome are distinct. Skill and supplies matter. |
| Combat | `combat_status`, `list_strategies`, `set_strategy`, `switch_target`, `truce`, `stand_down` | Review a current encounter and respond through ordinary combat. Current stance options, valid opponents and the specific evidence for standing down still apply. |
| Combat | `withdraw` | Ask for one ordinary attempt to leave a fight. A free exit from combat or disengagement from melee uses `here`. At range the model selects an offered exit. Crossing needs `move` on the same tier, an allowed destination and a solo character. An action can be queued, opposed, overtaken by events or followed by pursuit. It makes no lasting strategy change. |

Combat decisions need an enabled combat wake route such as `ai set thinking route combat routine` and at least one fight review tool. Add the relevant grants to that tier. A combat wake offers a restricted set of actions for the current encounter. See the [territorial behaviour](Embodied_NPC_Controller.md#territorial-behaviour) and [hunting](Embodied_NPC_Hunting.md) guides for entry into an encounter. Neither of those roles is required to withdraw.

## What the model sees and what actually happens

Reasoning receives a list of permitted groups and applicable names. Asking to discover `objects` once exposes the available operations on a door as its state changes. Unlocking and opening still require separate grants. An open door can offer `close` on the next call even if that tool was unavailable on the first. Equipment and movement stay separate. This matters under the six-call ceiling. A slow crossing might take exactly six choices, including discovery.

| Call | Example choice | What the next decision can rely on |
| --- | --- | --- |
| 1 | Discover movement | The paces available to this body for its postures. |
| 2 | Choose a slower standing pace | Which pace was selected. No crossing has started. |
| 3 | Discover objects | Door and container actions in this scene. |
| 4 | Unlock the door | One lock released, or a refusal. There may be other locks. |
| 5 | Open it | Whether the door opened. |
| 6 | Move through the exit | Movement started or was refused. A later crossing or stop event supplies the result. |

On an oversized continuation the game can offer one last choice. It keeps the scene, the call history, speech if already offered, and waiting. It fits as many currently authorised physical actions as it can, starting with the most recently used group and the smallest schemas in each set. A character can still choose to speak or wait. No hidden tool, earlier target or extra request becomes available. If the request still cannot fit, dispatch refuses it.

This table illustrates one possible sequence. The model can change the order, give up, ask for help or do something else. Each observation has fresh handles. Supplying a description, ID, old handle, another NPC's target, arbitrary command or ungranted tool does not give authority to act. A new wake can start partway through a job.

An animal can choose to move above a visitor and look back down. Add `climb_up`, `climb_down` and `scan_layers` individually. If Routine is to do this, include them in its grant list as well. The ordinary target list is local to the current layer. Looking across layers costs a tool call and a native perception check. Each turn can use the scan once even across changes of thinking level. A refreshed view makes no scan roll. A scan reports sightings only, so an observer must get back within reach and obtain fresh targets to interact.

In deep water the character can feel whether it can breathe. This is available to Appraisal, Routine and Reasoning even if hunger and thirst are disabled. The cue uses the current body's breathing rules, including bodies that breathe water or need no air. At the surface, a character with posture controls can see that lying down ends swimming and can lead to sinking. It can still choose to do so. Swimming and rising are separate decisions. Permission to swim does not grant ascent.

Swimming, climbing and flying can impose a short recovery, even after a failed attempt. During an autonomous multi-action turn, the controller can wait for that particular restriction to clear before looking again. An interruption or the original deadline can end the turn. This adds no wakes or provider calls to the allowance and never repeats the action. A conversation can still continue during recovery. Routine still gets only one practical action. Recovery does not make a periodic wake an emergency response. A character can sink between wakes or while a request is in flight.

The posture and combat strategy tools list only the choices offered by this observation. They can narrow the built-in vocabulary. The game rechecks the chosen option, including whether the body can use it, before acting. During flight, neither a posture change nor swimming substitutes for landing. Ordinary solo exit, posture and height changes are unavailable while riding, carrying a rider, dragging or grappling.

The scene fields `handling`, `fill_options`, `travel`, `care` and `combat` are conditional. For example, a granted keeper can see a lit lamp and the current extinguish option. It cannot infer fuel from an unlit lamp. `visible_bleeding` lists what the actor can see. A blank list gives no assurance that everyone is healthy. `withdraw_targets` and `action_pending` distinguish an available attempt from a choice that is already queued.

An accepted request and a finished action have different consequences.

* The engine verifies the body, place, current grants and observed targets again before changing the world. An object changing hands, a replacement door, a change of combat or a lost grant can invalidate an apparently legal action. The model can use a refusal to reconsider its next step. It receives no permission to bypass the check.
* Binding can wait for someone else to consent. A decline or timeout can reach the same NPC later. The game rechecks the participants when consent arrives and while the timed work runs. An actor can see someone across planes and still be unable to touch them. Treatment requires the planes to permit medical interaction. For a planning NPC, the activity and recent experience fields can carry a later completion or interruption. Give it `stop_activity` if it may abandon its own stoppable work.
* A withdrawal queued for the next combat action can fail. The later result can record a failed attempt, leaving melee, leaving the encounter or the start of a move. A move still needs a crossing. Neither the queue nor a consent callback survives a reboot as instructions to act again. An unresolved mutation keeps its reconciliation requirement.
* By default a delayed result only updates the evidence for later decisions. The model chooses any change of plan.

### Giving a character a chance to leave

Breaking away from melee can leave a character in the same room, still in combat. A long periodic interval can miss the opportunity to escape. Use these commands on an embodied definition with a combat route and the appropriate tier grants.

```text
ai set tools add withdraw
ai set tools add move
ai set tools show withdraw
ai set wake disengage on
```

This optional wake is off by default, including on existing definitions. It permits one extra review per NPC per fight after its own successful `withdraw` from melee. It uses the combat route and normal debounce, deadline and budgets. A failed attempt, a free departure and someone else moving away do not qualify. The review lapses if the fight ends or melee resumes before the NPC can act. It does not renew on another break in the same encounter.

The model observes the current situation and decides again. It may wait, leave combat freely when allowed or attempt a crossing if the same tier has `move`. Crossing into another room can still leave both participants in combat at range. Check the current fight before treating the character as safe. The wake never chooses an exit or forces a crossing. Use `ai set wake disengage off` to rely on ordinary combat or periodic events alone.

## Review against player workflows

The review covered 162 command registrations in the seven files linked below. Several are staff commands or cover many operations. A command count does not measure how many jobs an NPC can complete. The table uses examples of jobs, what can be done with today's grants, and what still requires a player or another native system. It also considers [perception](../../MudSharpCore/Commands/Modules/PerceptionModule.cs) and [riding](../../MudSharpCore/Commands/Modules/RidingModule.cs) where they affect a job. Specialist partial modules and other gameplay systems are outside this inventory.

| Player surface | Usable combinations | Important gaps |
| --- | --- | --- |
| [Inventory](../../MudSharpCore/Commands/Modules/InventoryModule.cs) | Take a visible loose item, wear it, remove it, return it to a person or store it. Look in an open container without unloading it. | Stack amounts, hand selection, swapping, outfits, dressing others and nested inventory management. |
| [Manipulation](../../MudSharpCore/Commands/Modules/ManipulationModule.cs) | Use an existing key, open a way, close up, fetch water in an empty cup, light or put out a lamp, eat and drink. | Precise quantities, pouring or emptying, mixed liquids, refuelling, hauling and dragging, operating devices, attaching and installing components. |
| [Movement](../../MudSharpCore/Commands/Modules/MovementModule.cs) and [route travel](../../MudSharpCore/Commands/Modules/MovementModule.RouteTravel.cs) | Choose pace and individual exits, check above and below, observe interruptions, use location memories and continue a plan. A player may agree to a shared walk with the NPC in either role. A [patrol leader](Embodied_NPC_Controller.md#leading-a-reconnaissance-patrol) can muster a team and travel a prescribed circuit or choose exits under a standing order. | Finding distant landmarks, travelling a measured distance along a route, mounts, vehicles and party-wide decisions. |
| [Position](../../MudSharpCore/Commands/Modules/PositionModule.cs) | Assume one of ten supported postures, position beside a loose item, fly, swim or climb where physically possible. Animal sleeping schedules have their own rules. | Seats and tables, tethering, general sleep on demand and assisted movement. |
| [Health](../../MudSharpCore/Commands/Modules/HealthModule.cs) | Notice visible injury, offer care, wait for an answer and attempt timed binding. | Detailed examination, a broader range of treatment and coordinated rescue. Staff diagnosis and direct changes to a character’s health are deliberately unavailable. |
| [Combat](../../MudSharpCore/Commands/Modules/CombatModule.cs) | Review an encounter, change among available stances, switch between valid opponents, call a truce, stand down under defined circumstances or attempt to leave. | General sparring and surrender, protecting a companion, additional stance choices and coordinating multiple participants. The native combat system still resolves exchanges. |

### Which gaps matter most?

The files contribute 20 inventory, 58 manipulation, 4 general movement, 1 route travel, 16 position, 24 health and 39 combat registrations. Ten of the health registrations explicitly require administrative permission. Several entries open large submenus. The review counted a registration once regardless of aliases or subcommands.

| Player goal | Limit that matters to a model | Useful next test |
| --- | --- | --- |
| Find a landmark or reunite with a lost companion | A witnessed step gives no knowledge of a wider route or a missing person's location. | Have a guide go beyond the first turn and change direction out of sight. Require a new sighting or directions. |
| Share a supply, compare two objects or set the table | The current inventory tools take whole items. A partial pour needs units, a visible destination, a known effect on the remaining supply and protection against duplicate transfers. A seat is a relationship to furniture and has capacity. | Ask for half of a limited supply, then interrupt delivery. Verify both containers and the amount remaining. |
| Rest, take someone home or assist an injured person | A timed activity has a start, a possible cancellation and a result. Giving assistance can require another person's consent. Pulling a second character along as a side effect of a solo action would defeat that boundary. | Ask for help getting home after care. Let the patient change their mind along the way. Verify the NPC stops and remembers any unfinished promise. |
| Guard or support a companion, or agree to a practice bout | The encounter tools focus on an existing fight, territorial defence and hunting. Other participants have their own intentions. A general invitation or protective role needs an identified person, scope and an end condition. | Change the party or withdraw consent. Check that the previous agreement confers no continuing authority. |

Keep verbs small, return observable consequences and let the model decide whether to continue. The current `callback` grant assesses an item with a Boolean FutureProg. It gives no authority to perform these jobs through a script.

## Implementation and regression checks

Start with [registrations](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Capabilities.cs) and [scene modules](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Observations.cs). The small operations live in [handling](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Handling.cs), [liquid transfer](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Liquids.cs), [travel](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Travel.cs), [care](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Care.cs) and [withdrawal](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Withdrawal.cs). Keep world mutations behind native game methods, including the ones shared with player commands. Keep in-world text as data and keep any callback explicitly bound.

The [travel tools](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Companions.cs) operate on one [voluntary walk](../../MudSharpCore/NPC/AI/NpcCompanionJourney.cs). [Companion wakes](../../MudSharpCore/NPC/AI/NpcAgentRuntime.Companions.cs) relay changes to the selected tier. [Companion tests](../../MudSharpCore%20Unit%20Tests/NpcEmbodiedToolsTests.Companions.cs) cover both roles, proposal and movement races, revocation and loss of sight. A player can decline, stop in the corridor and accept a new invitation for the remaining leg. Verify each room from both characters' positions and check that the walk has ended when the guide releases it.

[World action tests](../../MudSharpCore%20Unit%20Tests/NpcEmbodiedToolsTests.World.cs) cover grants, available choices, stale inputs and native results. [Protocol tests](../../MudSharpCore%20Unit%20Tests/NpcEmbodiedProtocolTests.cs) check discovery and response tickets. [Saved intent tests](../../MudSharpCore%20Unit%20Tests/NpcEmbodiedIntentPersistenceTests.cs) cover receipt and restart behaviour.
