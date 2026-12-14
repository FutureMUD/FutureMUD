# Embodied NPC controller

An AI Controlled definition can opt a physical NPC into choosing its own next step. The ordinary conversational definition remains available. An embodied NPC shares its model tier, attention classifier, reference grants and memory policy with the conversation system. Its agenda and wake time belong to its individual body. Two NPCs using a single definition can pursue different goals.

Start with the [builder walkthrough](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md) for first setup, including the difference between a definition, a thinking profile and a body. See [tiered thinking](Tiered_NPC_Thinking.md) for level ownership, [operations](AI_Controlled_NPC_Operations.md) for limits and recovery, and [verification](AI_Controlled_NPC_V1_Verification.md) for the tested cases.

## Building a controller

While editing an AI Controlled definition, set its role, allowed rooms, spending limits and activation as described in the [NPC builder guide](../Builder%20Guides/NPC_Builder_Guide.md). The commands below illustrate an archivist who can move between two rooms. Replace the room and knowledge names with records from the game.

```text
ai set agenda Prepare the archive for visitors. Fetch supplies within the archive, help visitors who address you, and return to unfinished preparation.
ai set area add here
ai set area add <archive store room>
ai set tools add inspect
ai set tools add open
ai set tools add get
ai set tools add move
ai set tools add speak
ai set capability speak on
ai set attention direct on
ai set wake interval 5 minutes
ai set embodied on
```

An NPC needs only the tools relevant to its duties. A stationary caretaker can use inspect and emote. A silent actor can work from a periodic wake and an agenda alone. An NPC using `wake interval off` waits for a configured event. `wake pc-entry on` admits a perceived player arrival. The native minute heartbeat checks the earliest allowed scheduled wake. An NPC may defer longer with the wait tool. Reaching the world or individual allowance prevents a provider submission.

For an embodied magistrate, see the [manual courtroom and counsel design](Embodied_Court.md) for the six typed court tools and a builder example.

### Hunger and thirst

Use `ai set needs on` to give attached NPCs the same native metabolism used by production wildlife. The body's food and drink needs then change on the engine heartbeat, including while model calls are paused. The race's aquatic no-thirst setting is respected. The default is off. Turning this setting off stops assigning a metabolism to new bodies. Bodies that already have one retain their needs.

Grant `ai set tools add eat` and `ai set tools add drink` separately. To allow both at the routine level, include them in `ai set thinking routine tools eat drink emote wait`. Each observation marks usable items with their permitted actions. One action consumes up to one bite of prepared food or edible remains, or one normal animal drink from an open vessel. Consumption uses the body's reach, diet, anatomy and available portion checks. A quadruped that cannot pick up a ration may still be able to feed directly on a carcass. Create actual supplies in the world. Describing a spring or a meal in the room text does not supply either.

On a test world, a founder standing beside a visible NPC can run `impdebug npcneeds <npc>` to inspect its current status and food and drink hours. Add `starving` or `satiated` to change food, or `thirsty` or `quenched` to change drink. Each setting uses native fulfilment and reports the before and after values. These commands let you present the same event to the same body under different needs.

### Sleeping and consolidating memories

Attach one Animal AI to the same individual as the embodied controller. In its activity settings choose the active times, enable sleep, and configure a refuge the animal can actually use. The animal needs to be there, free to rest, and fed and watered according to its native strategies. With embodied control enabled on the Animal AI, the controller borrows its sleep check on the minute heartbeat. The native actions lower the animal into its sleeping posture and put it to sleep. An animal with ordinary Animal AI control can also review memories when its existing schedule puts it to sleep. Group-controlled animals are excluded.

For example, on the Animal AI use `ai set activity nocturnal` and `ai set activity sleep on` for an animal that rests by day. Use `ai set refuge den` when the animal has an established den, or `ai set refuge none` to let it rest where it is. An embodied animal using the helper solely for native utilities can use `ai set hunting embodied on` there.

Then configure the AI Controlled definition.

```text
ai set embodied on
ai set resource memory 8
ai set dreaming on
ai set prompt show dream
```

Dreaming defaults to off. It works with periodic decision wakes set to off. Use `ai set prompt dream` to edit what the animal values. On entering eligible sleep the controller reserves one memory review on the physical body. A review with experiences uses a single structured Responses request, charged against the normal limits. With tiered thinking it uses reasoning when enabled, otherwise routine. A routine-only animal reviews sites and journeys. Reasoning and untiered animals can also review existing personal and general notes from their enabled stores, subject to current document grants and the encounter and handoff settings.

The decision is a selection of experiences to retain or forget. An omitted experience keeps its current lifetime. A retained site lasts up to 90 real days from the last observation, within the same site limit. Its age, successful uses and last known condition still come from the animal's observations. Retaining repeated journeys combines them in a separate history of up to eight lasting journeys. Forgetting a journey clears its episode from recall. The animal's separately learned route and builder-taught landmarks keep their ordinary rules. Existing encounter and general notes are already durable. The review can keep or delete them within their original scope.

Staff can see the most recent saved review with `ai agent plan <npc>` and inspect its decision in the agent trace. While the body sleeps it has no world-action tools. Waking ends the review opportunity immediately. If the provider fails or the server restarts after reserving the review, the same sleep will not submit again. When the rest period ends or the animal develops an urgent need, the body wakes through the native wake action once its initial sleep lock expires.

### What a failed search tells the character

A character with a consumption grant sees a short `immediate_supplies` observation for the relevant need. It reflects currently offered portions. Room prose, a remembered source and a builder's directions can all outlast an actual supply. A successful room inspection can leave a short result about what was within reach. That result carries no description or player text. For a body that remembers traversed places, an unsuccessful check can appear for up to 30 real minutes beside a known landmark or a familiar passage to the surveyed place. The two needs are independent. A newly observed usable source supersedes the earlier negative observation. An untried exit never reveals its destination through this mechanism.

A result can report that the body is still hungry after a bite. The model decides whether to eat more, look elsewhere or turn its attention to a visitor. There is no automatic search target or route. Senior staff can rehearse a turn with `ai agent simulate <npc> periodic detail` to see why a visible food or drink was excluded. A periodic route and interval are required for this example.

### Travelling for food and water

A builder can teach a controller up to eight familiar food or water sites. Add the rooms and connecting route to its allowed area first. Teach directions from the animal's perspective. For example, with the den, meadow and spring already allowed:

```text
ai set resource add food 1406 The feeding meadow is east of the den. From the spring, go south to the den first.
ai set resource add water 1407 The spring is north of the den. From the meadow, go west to the den first.
ai set tools add move
ai set tools add graze
ai set tools add drink
ai set thinking routine tools move graze drink wait
```

The last command replaces the routine tool list. Retain any other routine actions the animal should still have. Enable periodic wakes and route them to appraisal or routine so an undisturbed animal can react to changing needs. Use `ai set resource remove water 1407` to forget a site. Editing the same purpose and room replaces its directions. Removing the room from the allowed area also removes its landmarks.

Appraisal sees hunger, thirst and familiar landmarks. Routine and reasoning can choose an exit, travel normally and check what is actually available on arrival. The movement and feeding tools enumerate valid target handles in each request. For example, the model sees the name of the north exit in the scene and selects its current handle to move. The engine rechecks the target before acting. The directions remain familiar when a corpse has decayed or a pasture has been depleted. An NPC can take one of three distinct approaches:

* A carnivore with `eat` takes a bite from reachable remains if its race can eat the material. A familiar feeding ground can be empty.
* A grazer with `graze` can browse a local forage yield that its race digests. The native eating action grants the race's nutrition and consumes up to one bite of the room's stock.
* A gatherer with `forage` can start the game's timed forage for a locally offered category with a potential edible result. It needs usable manipulators. The normal skill check, profile, availability and item creation rules apply. During the search, exits remain visible and movement is unavailable while the native activity blocks it. A later observation reports the outcome briefly. The NPC needs `eat` separately to consume what it finds.

A watering hole can contain a native open water-source item. The NPC uses `drink` at the source. A landmark grants no action or permission of its own.

#### Learning a site from experience

Use `ai set resource memory 8` to let each attached body remember up to eight personally discovered sites (range 0–16, default 0). An existing `eat`, `drink`, `graze` or completed `forage` action records first-hand success at the local source. Carrying food home and eating it there does not turn home into a food site. Add `remember_source` to the granted and routine tools if a comfortable NPC should be able to remember an observed source before using it. The engine supplies the local candidates.

Recall shows at most four relevant places with the NPC's experience and the first direction along a route it personally traversed. Only allowed rooms can participate in the route. A loose meal or vessel ages out after six real hours, a feeding ground or water source after thirty days. Inspecting a familiar location where the source is no longer apparent can cool that memory. Learned sites survive restart with the individual body's intent. A second body sharing that AI has its own discoveries. Staff can review them using the NPC plan display.

With resource memory enabled and movement granted, routine and reasoning also see a short travel history. Each body remembers up to eight crossings or stopped attempts and the openings it saw at up to twelve places. A decision shows the last six journeys and up to three places with openings the NPC remembers seeing but has no memory of travelling through. Returning through a familiar passage is distinguishable from exploring another opening. A failed move leaves a record of the attempt and never teaches the NPC what is on the other side. Remembered places carry no action handles. The model chooses a currently visible exit and the engine rechecks visibility, scope and native movement rules. The memory survives a restart with the body.

On a scheduled wake, appraisal receives the current room and up to four visible untried openings. This lets it recognise unfinished work after a crossing. The cheap tier still only appraises, while routine or reasoning decides whether to move.

See [embodied NPC hunting](Embodied_NPC_Hunting.md) to give a predator explicitly configured prey, native pursuit and a wake when the pursuit ends. [The lair playtest](Lair_Panther_Playtest.md#discovering-a-spring-hunting-rabbits-and-meeting-raven) compares remembered water, a hungry and satiated hunter, and an escaping rabbit followed by a human visitor.

### Handling belongings and remembering a handoff

See [world actions](Embodied_NPC_World_Actions.md) for a builder example, a comparison with player workflows and the limits on movement, doors, clothing, light, filling vessels, care and leaving combat. Grant each operation independently. An NPC that can put something in a cabinet may still need both `open` and `close` to finish putting it away.

Grant `put`, `give` and `drop` individually with `ai set tools add <tool>`. To make them available to routine, include them alongside its existing tools in `ai set thinking routine tools <comma-separated list>`. Each moves a whole item held in a hand. `put` takes an item and an open local container, `give` takes an item and a visible recipient within reach, and `drop` puts the held item down at the NPC's own position. The scene lists usable combinations under `inventory_transfers`. These are possible actions. An item marked `held by you` is still in the NPC's hand. For up to four held items the optional `cannot_give_to_speaker` observation supplies a visible speaker's handle and the game's refusal reason, such as having no free hands. A refused pair never silently redirects a gift to another person. The engine rechecks the pair before transfer, including native capacity, free hands, item restrictions and lawful behaviour when dropping. For example, a keeper with both hands occupied can put its own supplies away before accepting a lantern.

To remember exchanges with a visitor, grant `give`, enable character memory and watch the item's prototype with `ai set wake item add <prototype id>`. After a successful observed transfer, the character memory records the direction of the handoff. Giving the same physical item back can update that visitor's note to a return. Handing back a different item of the same prototype is a separate observation. A loan left outstanding records what the NPC last saw. The visitor's whereabouts and current inventory are unknown until perceived. These observations share the existing per-person note and byte limits.

Optionally set `ai set thinking route handoff routine` (or `appraisal` or `reasoning`) to have an incoming handoff of a watched item wake the keeper. The default route is `off`. An outgoing handoff can update memory without starting another model turn. Builders who want to react to a gift without keeping a permanent record can leave character memory disabled. See the [borrowed lantern playtest](Bridge_Keeper_Lantern_Playtest.md) for a bridge keeper built with these tools.

### Territorial behaviour

Grant `position` to let an NPC adopt a posture its body supports in the room or beside a reachable loose item. Grant `watch` and `stop_watching` to let it monitor a visible exit into another allowed room and end its watch. Movement uses the separate `move` grant. Grant each action to the routine level as well if the creature should be able to do it without reasoning.

For a creature that guards supplies, use `ai set wake item add <prototype id>` and `ai set thinking route item appraisal`. A visible player picking up or dropping a matching item gives the creature an observation. A prototype shared by several kinds of corpse matches all of them. A player standing beside the item has only changed position. A scheduled wake can notice that posture. Enable `ai set thinking route watch appraisal` to let activity perceived through an actual watch trigger an appraisal. Each creature decides how much these events matter to it.

### Concealment, sneaking and reading tracks

Grant `hide`, `unhide`, `sneak`, `stop_sneaking` and `search_tracks` individually with `ai set tools add <tool>`. Grant `move` and the destination rooms separately if the NPC may follow a trail. To give routine access, include the desired names alongside its existing grants in `ai set thinking routine tools <comma-separated list>`. That command replaces the list. Appraisal can see the creature's own state as soon as the definition has a fieldcraft grant.

Hiding takes the ordinary fifteen seconds. The observation distinguishes exposed, seeking cover and hidden. Witnesses can remember the hiding place. Sneaking changes how subsequent native movement runs. The observation gives a yes/no `sneaking` flag and a separate `sneak_mode` for ordinary or subtle sneaking. The `sneak` tool starts ordinary sneaking and `stop_sneaking` ends either mode.

With world tracking enabled and at least one tracking sense, `search_tracks` starts one interruptible search using the game's configured search time. A later wake sees the result under `stealth_and_tracking.last_search` for up to three minutes at the search site. Allow a periodic wake within that window for a creature that should act on its own. Searching adds no model calls by itself. The native search samples one sign it can detect on its layer and within the route search radius. Evidence can include how it was perceived, the type of creature, its approximate age and an incoming or outgoing direction. A turned-back trail is marked. An exit direction is available only for a currently visible, permitted exit. A failed search reports “No sign detected on this pass.” The model can compare the evidence with its own interests and decide whether to move, search again or rest.

### Warning a visitor and starting or ending a fight

Give a territorial NPC a protected item prototype and enable the `combat` thinking route. These commands extend the panther's existing routine grants. The routine tools command replaces the whole list.

```text
ai set tools add warn
ai set tools add engage
ai set tools add truce
ai set combat boundary item
ai set thinking routine tools inspect emote move position watch stop_watching eat drink wait warn engage truce
ai set thinking route combat routine
```

`warn` directs a visible gesture at one player character. The visitor has ten seconds to respond. With the default `item` boundary, one scheduled review checks whether that same visitor is still present and visibly holding a protected item. Returning it or leaving ends that opportunity to attack. A later pickup can also wake the NPC through the item route. With `ai set combat boundary room`, the warning asks the visitor to leave the current room. Staying there empty-handed is enough for the model to consider engagement. Leaving and returning starts a new visit. Warnings expire at the definition's session timeout and are cleared on restart. The model decides whether an eligible confrontation warrants `engage`. The NPC's native engagement restrictions, including peaceful rooms and lawful behaviour, still apply.

The combat engine handles blows, injuries, pursuit and mercy using the body's normal combat settings. Give a lair guardian a personal setting with pursuit disabled if it should let visitors escape. Joining combat, a player opponent requesting a truce, or seeing that opponent return a protected item can wake the NPC to reconsider. A configured periodic interval also permits it to reconsider an ongoing fight. The model can wait or use `truce` to seek peace. An unopposed creature can leave immediately. When opposed, an outstanding offer may need the other side to agree. A player uses `stop` to offer or accept when otherwise unoccupied.

For a creature guarding a cache, grant `stand_down` and omit `truce` from both its definition and its routine tools. Keep the item wake enabled for the protected prototype. A player's `stop` produces a visible gesture. The creature can ease back once it has seen its current opponent return a protected item from this fight and the item remains on the ground. This applies to an ordinary two-party melee in which the creature can freely withdraw or its opponent has offered to stop. The model can still choose to wait. Picking the item back up invalidates the concession. The creature cannot use this tool to propose terms or end a fight with another opponent.

### Managing a fight already in progress

Builders can grant any of these tools independently with `ai set tools add <tool>`. Route `combat` to an enabled thinking level. If using routine, include each permitted tool in `ai set thinking routine tools ...` along with the NPC's other routine grants. A controller with only a read grant can review a fight when it joins or on its configured combat interval.

| Tool | What the NPC can do |
| --- | --- |
| `combat_status` | Check its own melee or ranged engagement, stamina, active strategy and which visible local participants are targeting it. |
| `list_strategies` | Read its current strategy and the stance changes available at that moment. |
| `set_strategy` | Adopt `defend`, `ward`, `clinch` or return to `standard` using the native melee stance transitions. The list reflects range, current stance and the body's configured return behaviour. A fleeing body keeps its escape behaviour. |
| `switch_target` | Turn to another visible, reachable non-ally in the same fight who is actively targeting the NPC. A bystander cannot be selected. The engine checks the offered handle, identity, scope, lawful-action setting and native engagement rules again during execution. |
| `withdraw` | Request one normal attempt to leave, break away from melee or move through an offered exit. The exit case also requires `move` at the acting level and excludes party travel. A queued result can be opposed. Check the next outcome and current encounter before deciding what to do next. |

A successful break from melee can leave a character in the fight at range. Builders can [opt into one more decision](Embodied_NPC_World_Actions.md#giving-a-character-a-chance-to-leave) with `ai set wake disengage on`. This uses the combat route at most once per NPC per encounter. The NPC still needs to choose its next action.

These choices affect the current fight. The body's saved combat settings still determine its defaults, including when native combat reacquires a target. A routine decision can read status and strategies before it chooses an action. Each read uses a tool round under the existing deadline. If a restart leaves a stance change unconfirmed, either read can establish the current stance. An unconfirmed target switch requires a fresh combat status or inspection before another action.

In the disposable panther encounter, Raven and Japheth both engaged the panther. A scripted provider discovered the combat group, checked status, listed strategies and chose full defense. The next observation showed full defense with Raven still its target. It then selected Japheth from the offered opponents. Both players saw the native target switch, and the final status showed Japheth as the panther's opponent and its preferred standard melee stance restored.

### Recognising a returning visitor

Enable `ai set memory character on` for a tiered territorial controller with the `warn` grant. A witnessed response to a directed warning can leave a short character note: the visitor returned a protected item or voluntarily left without fighting. A confirmed engagement with that visitor can leave a separate note. These observations use the same per-body character-memory store, people limit, notes-per-person limit, byte limit and admin clearing commands as conversational memory. A small per-person limit can let a more recent encounter displace an older one.

On entry, or on another wake with a clearly identifiable visitor, the shared recall selection can surface that visitor's witnessed encounters. Appraisal receives at most one evidence entry, routine two and reasoning four across the eligible stores. A quiet periodic wake selects a visitor only when a single player is visible. The engine checks recognition again before using the response. An obscured identity supplies no personal history. The model sees the visitor's local description and observed events; the character's account, database identity and real name are never supplied by this lookup. The facts can inform mood, distance, posture or a warning. The NPC still has to issue a fresh warning and meet the current boundary conditions to engage.

### Conversations between embodied NPCs

Enable `ai set attention peers on` on each participant. Direct speech, follow-up speech and public room speech still use each listener's configured routes. A public remark addressed to somebody else is ambient for a third listener. NPCs receive their own native perception of the words. Their own voice, relayed speech, scripted speech and local provider-failure replies cannot wake them through this setting.

One independent event can lead to at most twelve admitted peer reactions across all listeners and replies combined. Escalation and tools still spend their ordinary turn and token budgets. Further conversation can start from a new independent event. Give periodic wakes a purpose and enough separation for a conversation to finish.

Routine and reasoning can see up to four recent remarks the NPC heard in the same room and layer. The short history includes admitted peer speech, open room speech and the NPC's own contributions to the group. It expires with the conversation timeout or a change of scene. A private exchange with a player stays in that pair's existing history. This lets a pupil who listened quietly remember that a classmate has already asked a question.

A teacher needs the `lesson` tool and a granted teachable knowledge it personally knows. Give an AI pupil `ai set tools add study`. For a routine response, also include `study` in `ai set thinking routine tools <tools...>`. A teacher's native lesson offer can wake an opted-in pupil through its direct route. The pupil can accept, decline or let it expire. The tool only operates on a specific current knowledge offer in reach of its teacher. The normal teaching and learning checks, fatigue and partial progress determine the result.

During conversation the teacher can offer the current speaker a subject. On its own wake, a peer-enabled teacher can also choose a visible opted-in NPC pupil by the recipient shown on the lesson handle. It rechecks that same person and subject before making the offer. A pupil's observations include a bounded sample of teachable subjects they already know. [Reed Academy playtest](Academy_Classroom_Playtest.md)

A teacher can also enable `tools add curriculum` and receive document grants, then enable `tools add lesson` and `lessons add <knowledge>`. A document supplies evidence for a spoken answer. A lesson needs a teachable knowledge the NPC personally knows. The student receives the normal expiring lesson proposal and can accept or decline. With working plans enabled the teacher gets a recent receipt for acceptance, refusal or expiry. Private learning progress remains with the student. The model can distinguish a request for practice from a request for another formal lesson.

The optional `callback <prog>` binding and `tools add callback` expose a typed item assessment. The server supplies the acting character and resolves the selected item in the current scene. Give the FutureProg a Boolean return type, two parameters named `actor` (character) and `target` (item), and the normal non-static execution mode. For example, a builder can define a storage assessment with `return @target.iscontainer and @target.isopenable`. The supported single-line expression can combine up to four terms with `and` or `or`. Its terms can be true, false, or the target's `iscontainer`, `isopenable`, `iswearable` and `isholdable` properties. The model sees the bound assessment's name and predicate and receives its Boolean result or a refusal. Editing its source requires rebinding it. Integrations with world side effects should define their own argument, eligibility and result contracts.

### Leading a reconnaissance patrol

There are two ways to lead an ordinary movement party. Give a **standing order** when the leader should choose the expedition, or an **assigned circuit** when the route itself is part of the job.

#### Standing order

Use `ai set patrol discretionary <here|room> <maximum recruits> <minutes> <order>`. Set the permitted rooms, up to six eligible ordinary NPCs and a limit of one to six simultaneous recruits. The time limit of five to 120 minutes applies to each outing. A definition holds one standing order at a time. Each body can run one outing at a time and can start another without resetting the order. The [complete builder example](../Builder%20Guides/AI_Controlled_NPC_Builder_Guide.md#give-a-leader-an-area-and-a-pool-of-recruits) includes the tools and an optional player invitation.

- Appraisal can notice a change to the party or a perceived event without recruiting, moving or deciding the outcome.
- Reasoning can use `patrol_status`, choose a purpose and return condition, `patrol_begin` with a first recruit and `patrol_enlist` for additional eligible recruits. The leader can invite a player if authorised. There is no compulsory player slot. A candidate being familiar or listed on the roster is insufficient if that person is busy, absent or otherwise ineligible.
- The local rehearsal explains a blocked muster without identifying unavailable candidates. The ability to begin a new outing in the patrol observation follows the offered action for this level. Routine can pass the question up even when the leader and the recruits are together.
- Reasoning or a suitably authorised Routine can use `patrol_cross` for a visible passage. The model can change direction after an obstruction, wait, request a review or go home. The game checks the party, participants, room permissions and deadline again at the crossing. Each leg requires real movement. The bounded trail distinguishes arrival from a failed or unfinished attempt and preserves the rally point as older legs fall out of the recent history.
- The actual outing records the chosen party, objective, return condition, progress, elapsed deadline and account. A working objective can give a reason for the patrol. The model decides when to report, finish or abandon the outing. After at least one completed leg the party must return to muster for completion. The model can abort with a reason. A completed outing is distinct from an order to keep watch.

A restart preserves the outing and rechecks the world. The leader can only reform with its own available recruits. A player must choose to participate again. An old invitation cannot revive after a pause, replacement or reactivation. Revoking authority or reaching the deadline releases only the party that this controller actually created. Ordinary play and unrelated parties remain independent.

#### Assigned circuit

Set the objective and maximum time, add the actual NPC character IDs to the roster, and define one or more circuits through allowed rooms. Every circuit starts and ends at the same muster room. Give the routes the same opening legs up to the place where the leader can choose a detour. This example gives the leader two paths from room 1411.

```text
ai set patrol assignment 45 Check both approaches to the bridge and bring the recruits back to muster.
ai set patrol roster add 4601
ai set patrol roster add 4602
ai set patrol route add main 1410 1411 1412 1411 1410
ai set patrol route add ridge 1410 1411 1413 1411 1410
ai set tools add patrol_status
ai set tools add patrol_muster
ai set tools add patrol_invite
ai set tools add patrol_route
ai set tools add patrol_step
ai set tools add patrol_finish
ai set wake interval 1 minute
ai set embodied on
ai set active on
```

Add each room with `ai set area add <room ID>` before authoring the routes. Attach the definition to the leader. A new `patrol assignment` issues a fresh assignment. A definition supports up to six recruits and four routes of three to twelve waypoints each. Recruits must be visible, able to travel and free to join at the muster point. Only the sergeant needs an embodied controller. The invitation tool offers one visible player a native, optional party proposal at muster, and that player can leave at any time.

In a tiered definition, grant `patrol_status` and `patrol_step` to routine. Route periodic wakes to routine and give routine instructions to escalate when it needs to muster, invite, approve a detour, or close the assignment. Reasoning can do those actions and can also travel. A failed movement supplies the native refusal or the reason the party cannot make the crossing. The leader can change to a route that preserves every leg travelled, wait for a regroup, or abort with a reason. Completion requires returning the roster to muster via the selected circuit.

The leader's saved intent carries the assignment, route, completed legs, and deadline across restart. The leader can reform the native party with the original recruits still present, available and unaffiliated. Players make their own party decisions after reload. A timer releases the runtime party when the assignment expires.

In the disposable reconnaissance playtest, Mara mustered Nell and Ivo and invited Raven, who accepted through the native party proposal. Raven walked to the fork with the patrol and used `party leave`. The engine stopped the eastward crossing at a closed door. After the builder clarified when routine must escalate and when reasoning should treat a stopped crossing as sufficient confirmation, the model selected the approved west circuit and saved it after one leg. After restart, the three NPCs passed through the overlook and returned to muster. Raven stayed at the fork. The model formally closed the assignment after a final routine instruction distinguished returning to muster from dismissing the patrol.

See [personality and lasting beliefs](Tiered_NPC_Thinking.md#personality-and-lasting-beliefs) for optional temperament, private opinions and their memory budgets. Enable `ai set memory exchanges on` with character memory to let a tiered NPC [learn from social exchanges](Tiered_NPC_Thinking.md#learning-from-social-exchanges). Reasoning can remember what it tried with a particular person and reconsider its immediate intention when that person answers. Lower tiers get smaller cues.

## Standing responsibilities and working plans

Tiered NPCs can opt into [working plans and delegation](Tiered_NPC_Thinking.md#standing-responsibilities-and-working-plans). Builders describe continuing responsibilities. Each physical NPC can maintain [up to four objectives](Tiered_NPC_Thinking.md#competing-objectives), choose which one to pursue, link it to promises, beliefs, obstacles or other work, and set steps, delegation and review time. Only Reasoning can switch objectives. A restart preserves unfinished work without replaying actions. See [personal intentions and social continuity](Tiered_NPC_Thinking.md#personal-intentions-and-social-continuity) for character plan ownership, remembered introductions and reporting delivery to a different visitor. Grant `ai set tools add relationship` with character memory to enable [group awareness and relationships](Tiered_NPC_Thinking.md#group-awareness-and-relationships). A plan has no authority over movement, parties, room access or another character. Existing patrol definitions and native patrol tools retain their own limits.

For one visitor and one NPC, [walking together](Embodied_NPC_World_Actions.md#walking-together) supports either person leading and either ending the walk. Each step still requires a permitted exit. Shared travel ends on reload. An NPC with an earlier personal plan can [review it against the current scene](Tiered_NPC_Thinking.md#when-an-intention-may-be-obsolete), keep a longer goal and clear only the step it has finished.

### When to look again

With working plans enabled, use `ai set thinking route review reasoning` to allow a one-time reconsideration of an objective or a timed promise. This works independently of periodic wakes. A minute heartbeat collects due opportunities across the portfolio and current promises. See [tier ownership and review timing](Tiered_NPC_Thinking.md#reviewing-an-objective-or-promise). A new review is an opportunity to observe and decide. It cannot compel a reminder, grant a tool or declare success.

For targeted gestures and departures, route `gesture` or `pc-exit` explicitly. Only eligible, perceived events can wake a character. An item handover also needs a watched prototype. Recording a transfer and authorising one are independent. Use `ai set transfer` to constrain the whole item's contents and attachments, the destination and the recipient, including alternate handover paths such as dropping. The [world action guide](Embodied_NPC_World_Actions.md) covers those limits.

## A decision

1. A configured event is admitted on the game thread. Directed speech can interrupt autonomous work. The persisted agenda remains available. Peer conversation requires explicit participation by both controllers and a bounded shared exchange. A character's own output cannot start a new autonomous conversation with itself.
2. The engine prepares a bounded observation from the NPC's current room, perception and inventory. The decision receives recent relevant dialogue or memory, its saved goal and next step, the wake reason, and the currently available groups. The builder controls the full embodied instruction template with `ai set prompt embodied`. The default incorporates any existing `ai set agenda` text through the optional `{{agenda}}` placeholder.
3. The model selects one named Responses function. It can update its agenda, speak, use a native action, inspect or search, or defer. Grounded lore in a spoken answer requires handles from passages offered during that turn. Small talk and clarification can stand on their own.
4. The game thread checks the returned schema, current ticket, offered tool, target and authority again. Objects stay bound to the original observation. Native rules determine access to a container, movement through an exit and ownership of an item. The controller records its attempted mutation before applying it. A completed action's outcome is available on the next decision. Incomplete or cancelled provider responses produce no game action.
5. The provider receives local results through `function_call_output`. Each follow-up needs another budget reservation, uses the same overall deadline, and refreshes the observation. A successful spoken reply can end the turn. Native movement may outlast the turn and the next wake observes where the character actually ended up. There are at most six model rounds across all thinking levels combined. The last choice omits discovery because there is no round left to use a newly loaded group. A restart restores intent and wake time. Outstanding provider calls, input tickets and executable actions are never restored.

## Growing the tool catalogue

### Choosing capabilities

Run `ai set tools list` on the definition being edited. Use `ai set tools show <tool>` for the purpose, group, grants and combat routing requirement of one tool. The first line shows the grants on that definition. The catalogue underneath groups all builder-selectable tools by purpose. An asterisk means that Routine can use the tool if the builder grants it at both levels. For example, a caretaker can have `inspect`, `get` and `open` while Routine has only `inspect`. Use `ai set tools add <name>` or `ai set tools remove <name>` to change individual grants. Use `ai set thinking routine tools <names>` to replace the Routine subset. Existing names and XML grants carry over unchanged.

The catalogue shows what builders can configure. A decision sees a smaller selection based on the current body, thinking level, grants, location and perceived targets. The controller always permits a quiet end to a turn. Internal controls such as appraisal, escalation, planning and discovery follow the thinking profile and turn budget. Builders cannot grant them as physical actions.

| Group | Capabilities |
| --- | --- |
| Senses and stealth | Inspection, quick scans of other layers, watching, track searches, hiding and sneaking |
| Movement | Exits, posture, pace, taking flight, landing, swimming, climbing, changes of layer and agreed travel together |
| Objects | Getting, putting, giving, dropping, opening, closing, knocking, securing a lock, releasing a lock and filling a vessel |
| Equipment | Putting on and removing clothing, lighting and extinguishing lamps |
| Care | Checking visible injuries and offering or starting timed binding |
| Communication and knowledge | Speech, emotes, reference searches, lesson offers and responses |
| Sustenance and memory | Eating, drinking, grazing, foraging, remembering sources, scoped recall and impressions |
| Combat | Warnings, pursuit, reviewing a fight, choosing a stance or opponent, ending hostilities and attempting withdrawal |
| Court and advocacy | Native hearings and counsel submissions |
| Patrol | Standing orders, assigned circuits, recruitment, party travel, progress and reports |
| Integrations | The bound item assessment |
| Agency | Waiting and internal turn controls |

### How observations and tools fit together

The [capability registry](../../MudSharpCore/NPC/AI/NpcCapabilityRegistry.cs) holds immutable definitions shared by all bodies. [Tool registrations](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Capabilities.cs) declare group, descriptions, allowed levels, strict parameters, effects and handling. A native action supplies its current availability and candidate lookup, execution delegate and any rules for movement tracking, combat access or resolving an unconfirmed action. The per-turn runtime handles conversation, memory and thought controls. Registry entries hold no characters, grants, target handles or ongoing work.

[Observation modules](../../MudSharpCore/NPC/AI/NpcEmbodiedTools.Observations.cs) assemble a fresh view for each decision. Personal observations such as needs can reach Appraisal without creating an actionable scene. Scene modules collect the local targets first, then any applicable specialist observations and choices. The controller checks availability after capture and checks the chosen action again at execution. A simple observer can skip the checks for hearings, lesson offers, party status and transfers. Optional fields without relevant information may be absent. Custom prompts should tolerate absent fields and use only handles offered in the latest scene.

For a new native ability, register a tool with its game rules and add a module only if a new observation is needed. Use the existing bounded targets wherever possible. Classify world changes explicitly so the runtime records an attempt before acting. Supply an appropriate read tool for reconciliation if needed. Keep the choice of objective and sequence of actions with the model. Test the allowed and denied levels, stale handles, a native refusal, and result visibility on the next decision.

When three or fewer tools apply, the full and untiered controllers send their schemas immediately. Larger sets expose immediate controls and a `discover` function restricted to the remaining authorised groups. Loading a group rechecks availability. A group loaded in one turn cannot grant a function in a later turn. Routine receives its small allowed set directly. Appraisal receives only `appraise`.

The Responses integration uses `store: false`, disables parallel calls and sends encrypted reasoning items back unchanged alongside function calls and matching call results. Dynamic discovery is implemented on the game side. A future larger catalogue can use Responses namespaces and deferred loading on supported models. With provider-hosted discovery the engine must still filter the authorised definitions before submission, and with client-executed tool search the game must authorise the load before returning schemas. Either path retains the final native execution check. [Function calling](https://developers.openai.com/api/docs/guides/function-calling) · [Tool search](https://developers.openai.com/api/docs/guides/tools-tool-search)

## Repeating the first autonomous turn

Start with the [fixture instructions](../../scripts/EmbodiedNpcSmoke/README.md) for setup, privacy, fault injection, timing and shutdown. Only run the following example on an isolated test world.

The [scripted Responses provider](../../scripts/EmbodiedNpcSmoke/scripted_responses.py) works with any embodied definition. Run it with `python scripts/EmbodiedNpcSmoke/scripted_responses.py`. Use a disposable database and build the host with `dotnet build MudSharpCore/MudSharpCore.csproj -m:1 -c NpcAcceptance -p:NpcAgentFixture=true`. In that host's environment set `FUTUREMUD_NPC_TEST_RESPONSES_URL=http://127.0.0.1:4507/v1`. A dummy nonempty game credential is sufficient. The fixture adapter sends a fixed test credential. Normal builds use the NPC Responses transport with SDK retries disabled.

For a stationary first test, grant the NPC inspect and emote, allow its room, set a one-minute wake and enable embodied mode. An agenda can give the NPC a starting direction. Before the next wake, submit the following plan to the fixture from PowerShell.

```powershell
$plan = @{
    label = "before-anyone-speaks"
    plan = @(
        @{name="inspect"; arguments=@{target="@find:your inventory"; goal="Prepare for class"; next_step="Check my chalk supply"}},
        @{name="emote"; arguments=@{text="checks the supplies for class"}},
        @{name="wait"; arguments=@{seconds=60; completed=$false}}
    )
}
Invoke-RestMethod http://127.0.0.1:4507/fixture -Method Post -ContentType application/json -Body ($plan | ConvertTo-Json -Depth 5)
```

The script resolves selectors against the newest observation and requests missing tool groups. The game supplies the inventory result and shows the emote to eligible observers. `ai agent status <npc>` shows the saved agenda. Query `http://127.0.0.1:4507/state` to inspect the plan index and request count. To exercise a different NPC, replace the plan and configure that NPC's tools. A character without the necessary tool receives no grant from the script. To exercise a provider failure, use a step such as `{"http_status":400}`; issue a new admitted wake after the backoff to test recovery.

To verify replanning after an ordinary locked-container refusal, follow an `open` step with a conditional step. The script checks the returned result for that specific function call before choosing a response.

```json
{
  "if_result": {"tool": "open", "success": false, "contains": "locked"},
  "then": {"name": "emote", "arguments": {"text": "leaves the cupboard closed", "next_step": "Look for spare chalk"}},
  "else": {"name": "wait", "arguments": {"seconds": 60}}
}
```

## Academy acceptance fixture

The academy run used an isolated game database and a scripted provider. Eliza inspected her empty chalk supply on a scheduled wake, saved a lesson-preparation goal, and answered an interruption about the registrar using a granted directions document. After a cold restart, with player-entry wakes disabled, she walked south, picked up the physical chalk, assessed it with the bound FutureProg, walked north and inspected her inventory. The game recorded her in the classroom with the chalk in her possession.

The same assessment returned true for the classroom locker and false for the chalk. Native opening returned a locked refusal and the scripted alternative left the locker closed. A student declined one civil-law offer and accepted a later one. The accepted lesson produced a native learned-knowledge record. A second NPC, the registrar, answered a permit enquiry from its own document grant using a smaller capability set.

The fixture also interrupted a delayed move before execution, rejected a stale ticket, and recovered after a provider HTTP error. The real OpenAI integration check uses a synthetic archive prompt to verify discovery and tool continuation independently of the scripted academy decisions.
