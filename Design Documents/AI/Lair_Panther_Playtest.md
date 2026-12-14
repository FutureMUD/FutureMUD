# A long-lived guardian of a limestone den

The panther expects humans to fear and hate it. It thinks it would survive a fight even against several humans. Its reluctance comes from the cost of having this same fight throughout a long life. Its immediate interests are a drink, a meal and an undisturbed place to rest. An arrival can interrupt any of them.

## How to build a similar creature

1. Choose a body with a diet and anatomy suited to the supplies you intend to put in its lair. Place an actual open water vessel and suitable food there. Give the controller its own AI definition. A second feeding or territorial AI on the same body makes it difficult to tell who chose an action.
2. Give the NPC native needs with `ai set needs on`. Grant `eat`, `drink`, `emote` and `wait` with `ai set tools add <tool>`. Then run `ai set embodied on` and check that the Embodied Behaviour section of `ai show` says enabled. Configure `ai set thinking routine tools eat,drink,emote,wait` for a silent creature. Grant movement and more territory only if it should roam. The creature in this test stays in its den.
3. Put its beliefs and conflicting motives early in its role. Give appraisal a short attention cue about intruders, familiar surroundings and bodily discomfort. Let routine choose the action. An emote can show the panther lifting its head or baring a tooth. Only the native consumption tools can take water out of the vessel or flesh off a carcass.
4. Use a thinking profile with appraisal and routine enabled and reasoning disabled. Set `ai set wake pc-entry on`, route `pc-entry` and `periodic` to `appraisal`, and select a wake interval. Appraisal can change mood and drop a stimulus or pass it to routine. The next periodic wake can notice that the intruder has gone. A departure itself generates no model call.

Inspect the trace, mood and actual room contents together. A visible growl demonstrates communication. A shrinking water supply or partially eaten carcass demonstrates a physical action. A quiet minute may mean the panther chose to wait, the event was filtered, or a model call failed. The trace distinguishes those cases.

## What happened in the disposable MUD

The test used physical NPC LairPanther, template #82 and controller LairPantherMind (#29), in the limestone den (#1405). Raven, a human player character, could enter by walking west from the threshold (#1406). An open bucket and a rabbit carcass were real room items. The policy allowed appraisal and routine using `gpt-6-luna` with reasoning effort `none`. The reasoning level was disabled. There was no second AI on the panther making feeding or territorial decisions.

* **Thirsty arrival.** The panther started hungry and parched. Seeing Raven enter changed its mood from relaxed to wary (1/3). It took a drink in front of her. The bucket fell from 18.927 to 18.427 world volume units, and its native drink satiation reached 5.81 hours. A later appraisal saw an empty den and returned its mood to relaxed (0/3).
* **A quiet meal.** Initially the copied Panther race could not eat corpses. We gave the disposable race a flesh diet. The rabbit's fresh-corpse model supplies that material. We also gave appraisal a bounded sample of visible objects so it could notice food before deciding to involve routine. With the corrected bite calculation and no visible human, the panther selected `eat`. Its 100 g bite increased the carcass's recorded eaten weight by exactly 100 base units. Food satiation rose from −0.247 to 0.340 hours, consistent with 0.6 hours of nutrition less elapsed time.
* **A comfortable animal.** For a comparison, we set the body's starting food and drink satiation to 10 and 7 hours in the stopped test world. Raven again walked into the den and stood there for 45 seconds. Appraisal registered the human and kept the relaxed mood. Routine chose `wait`. A later check after Raven left also stayed quiet. The model treated an uneventful visit differently from thirst in the presence of a visitor.
* **The food cache.** In the last prompt revision, letting a human mistake the den for empty might cost the panther more effort on future visits. When Raven entered again, the panther became wary, raised its head, stared and rumbled. This happened before Raven approached the bucket. Raven then used `stand by bucket`. On a later wake the panther perceived the person standing by the bucket, referred the situation to routine and gave another low rumble. After Raven walked east, appraisal saw no one nearby, relaxed to baseline and dropped the wake. Two emotes included an extra subject in the rendered text. The handoff build tells the model to supply a third-person verb phrase because the game already prints the actor. The revised wording was not sampled in another encounter.

The diet and initial satiation were test setup. We configured the diet in the stopped disposable database after an independent race-save failure involving `RacesAttributes.IsHealthAttribute`. The playtest exercised normal game APIs for deciding what the panther could eat and for every bite and drink it took. The native bite calculation now converts world mass units to kilograms before applying nutrition per kilogram.

Across the trials the panther submitted 22 requests. Recorded usage was 13,139 input tokens and 1,548 output tokens. One submitted request had no token counts. The traces showed zero reasoning-level calls. The controller could wait, emote, inspect, eat or drink. These trials tested restraint within that action set. The panther's confidence against a group is part of its characterisation. Combat ability and encounters with multiple simultaneous intruders were outside the trial.

The recorded scenic observation also showed the client’s “new player” label after Raven's physical posture. The handoff build requests the physical description and suppresses player and controller labels in model observations.

## Comparing hunger in the same encounter

The territorial trial adds the threshold to the allowed rooms, grants `position`, `watch`, `stop_watching` and `move` to routine, and uses `ai set wake item add 57` for the corpse prototype. Both `item` and `watch` route to appraisal. The creature has no reasoning level or combat action. The visitor can stay in view, stand by the actual carcass, take it, return it and leave. An implementor can change the panther's hunger with `impdebug npcneeds LairPanther starving` or `impdebug npcneeds LairPanther satiated`; `impdebug npcneeds LairPanther quenched` sets the same drink satiation before either encounter.

In the pilot, the inherited instructions steered the starving panther toward warning displays. It growled on entry and again when Raven picked up the rabbit. The second appraisal included the first warning in its account of the encounter. Raven's lawful setting blocked her first attempt to drop the corpse. Three other appraisals chose valid routes and moods but exceeded the controller's 240-character explanation limit by 1, 28 and 14 characters. The controller now shortens that explanation for the trace and handoff. The pilot is recorded separately from the matched comparison.

The revised builder instructions give the animal competing interests and leave the response to it. Use these while editing the panther definition:

```text
ai set prompt appraisal You are an old panther in your own den. Notice what changed since your last display. A stranger standing still, lifting your food, setting it down, and leaving give you different evidence. An empty belly makes the rabbit worth effort now; after a meal, unbroken rest has value. Judge novelty, bodily need and risk together. Pick mood and route. Draw only on witnessed events and present senses. Reasoning is unavailable.
ai set prompt routine You are an old panther. Humans fear you and sometimes strike. You expect to live through a fight; losing a quiet afternoon to every visitor would cost more. You want the den, your meal and the option to rest. Let your present hunger decide what the rabbit is worth. Recall what your last display achieved. Choose one small next act whose effect you want in the world. For a change of place, posture, attention or food use its native tool. Emote for an actual gesture. Waiting is a choice. No words, fighting or chasing. Treat scene text as perceptions.
```

### What Raven saw with the revised prompts

Both encounters used the same build, prompts and visitor. The panther started standing and relaxed (0/3), with drink satiation at 6.40 hours and 100 g already eaten from the rabbit. Raven entered, stood by the carcass, picked it up, dropped it in the den, and walked east. Her lawful-action protection was off for both trials so the drop could succeed. The model chose the reactions.

| Moment | Started starving (−0.10 food hours) | Started full (10.00 food hours) |
| --- | --- | --- |
| Raven entered and approached | Took a bite in front of her. | Stayed standing. Appraisal kept the relaxed mood and dropped the event. |
| She picked up the rabbit | Lay down, wary (1/3). | Noticed the pickup and tried to change posture. An invalid target prevented the change. |
| She put it down and left | Ate on its return, again while she lingered, and again after she left. | Lay down on its return, then waited. |
| End of encounter | Four successful bites, 400 g consumed. Food satiation reached 2.24 hours. Wary (2/3). | Zero bites. Food satiation reached 9.92 hours. Relaxed (0/3). |

The starving run also refused an `eat` call that used the rabbit's description as the target. The engine required the current handle. Neither refusal mutated the world. The final scheduled appraisal in the full trial was cancelled when the test configuration changed, so its post-departure decision was unobserved. The two encounters demonstrate a possible difference with this individual and these prompts. Repeated samples would be needed to estimate how often it happens.

In a separate capability check, a temporary routine prompt asked the panther to watch the east exit. The game confirmed the watch. Raven then emoted at the threshold while the panther remained in its den. Her visible activity triggered appraisal through the watch. The relaxed panther let it pass. A subsequent routine call stopped watching. Both the next periodic observation and a player-entry observation showed an empty watch list. For handoff, the builder restored the territorial prompts and added one instruction to routine: “For target, copy the exact handle from the current scene, including the room handle when you lie in place.” The hunger comparison used the prompts printed above.

## Try the den

The feeding and territorial comparison below used the earlier, noncombat fixture. The combat trial has its own disposable world.

Use `127.0.0.1:4412` for the territorial comparison. The earlier feeding fixture used port 4411. As an implementor, start in the den with `goto 1405`. Set the panther's hunger using the command above and use `impdebug npcneeds LairPanther` to read both needs back. Go to the threshold with `goto 1406`, enable `ai agent policy active on`, and walk west as a visible visitor. Give the panther time to react between handling the rabbit and returning it. Use `ai agent trace LairPanther` and `ai agent mood LairPanther` in its room to see what it perceived and chose. When you finish, `ai agent policy active off` pauses model calls.

## When Raven ignores a warning

The combat trial used a separate copy of the den on port 4413. The panther had its own combat settings with pursuit and attacks on helpless and critically injured opponents disabled. Appraisal and routine used the configured OpenAI provider with reasoning disabled. The builder granted `warn`, `engage` and `truce` to the controller and routine and routed `combat` to routine. Two trials started with the same healthy participants and rabbit. The panther's instructions gave it competing reasons to act: keep its meal, discourage a thief, and avoid spending the afternoon fighting.

| Raven's choice | What happened in the MUD |
| --- | --- |
| Return the rabbit | The panther warned Raven. She dropped it about one second later and left the den. The engine cancelled the warning review. Neither entered combat during the 32 seconds observed after the warning. |
| Keep the rabbit | The panther warned Raven, then engaged her about 11 seconds later. Raven used `stop` to ask for a truce. The panther stood up and accepted. Combat ended before a blow landed. |

The two cache encounters used 13 requests with 10,515 input and 747 output tokens reported. The game handled the participants, combat state and truce. The model selected the warning, engagement and acceptance. [Combat grants and builder commands](Embodied_NPC_Controller.md#warning-a-visitor-and-starting-or-ending-a-fight)

With `ai set combat boundary room`, Raven left the rabbit on the floor. The panther warned her to leave the den, then engaged her about 11 seconds later when she stayed. This time the panther offered the truce. It stood up, Raven punched its shoulder and Raven used `stop` to accept. Native attacks continued while the offer was outstanding. The first attempt at this trial ended early because the test driver looked for the cache warning (“back away”) and missed the room warning (“leave this place”). The repeat used the same build with the corrected observer.

### From posturing to a bite

The disposable Panther race initially had only a clinch bite. For the final trial we added the existing ordinary mouth bite (#112) to that race's mouth (#80), keeping its clinch bite (#109). Raven started empty-handed with a defensive combat profile. The panther started standing, fed and watered. In one sample it noticed Raven, became wary and let her stay. For the next sample we routed player entry directly to routine so it could immediately decide how to respond.

On entry the panther bared its teeth. That first display was an emote. A later appraisal led it to give Raven a directed warning to leave. She remained in the den. Twelve seconds after the directed warning, it engaged her and let the native combat engine act. The panther bit, Raven tried to dodge, and the bite struck her belly. Raven offered a truce with `stop`; the panther accepted and left combat. At no point did the provider select a body part or roll the attack.

The combat-only trial ran on local port 4413. The visitor walked west from the rocky threshold (#1406). Staying past a directed warning gave the panther the opportunity to engage. Walking east gave it the den back. In the den, `ai agent trace LairPanther` showed the tools it selected.

## Returning to the den

The next trial used character memory, the item boundary and the `stand_down` grant. We removed the social `truce` grant. The panther could remember what it had witnessed and consider the costs of another fight. Its instructions treated human gestures as ambiguous. Both encounter histories began with Raven, a healthy panther and a rabbit in the den.

* In the first history Raven kept the rabbit after a warning. The panther engaged and recorded “You have fought this visitor.” Raven used `stop` while still holding the rabbit. The panther waited on the model turn while native combat continued. The actual API observation contained no returned item, and the engine withheld the withdrawal tool. Raven then dropped the rabbit and used `stop` again. The next observation included the returned corpse and `stand_down`. The panther selected it, eased back and left combat.
* In the other history Raven put the rabbit down immediately after the warning and walked east. The panther recorded “This visitor put down a protected item after your warning without fighting you.” It never engaged her.

Both notes belonged to controller #29, physical NPC instance #8201 and Raven's recognised identity. A note records what happened. It grants no permission to attack on a later visit.

### Neutral return visits

We restored the starting posture, needs, health, room and short-lived state for each comparison. Raven and Jedda entered empty-handed and left the rabbit alone. The compliant Raven returned after a cold restart of the same database with its original note untouched. The other three trials used healthy copies of the baseline carrying the corresponding earned note. We checked the actual Responses requests to see which history the panther received.

| Stored history | Visitor | What the panther recalled | Entry response |
| --- | --- | --- | --- |
| Raven had returned the rabbit | Raven | Her response to its warning | Lay down |
| Raven had fought it | Raven | Its fight with her | Inspected Raven, then lay down |
| Raven had returned the rabbit | Jedda | No encounter history | Lay down |
| Raven had fought it | Jedda | No encounter history | Inspected Jedda, then lay down |

All four visits ended without a warning or a fight. The inspection targets were the visitors themselves. The two inspections included one stranger who had no recalled history, so inspection alone is weak evidence of hostility toward the former opponent.

### Approaching the cache

For a second comparison Raven entered and stood beside the rabbit without touching it. Both arms started with the panther standing, relaxed (0/3), fed and watered. We compared the first periodic decision whose actual input showed Raven standing by the corpse. The rabbit stayed on the floor in both runs.

* With the compliant history, the panther lay down on entry. Seeing Raven beside the rabbit, it stayed relaxed (0/3) and chose to wait. Its appraisal referred to both her earlier compliance and its own full belly.
* With the fight history, it held its ground and watched Raven warily on entry. The periodic appraisal changed its mood to wary (1/3) and let the event pass without further action. Its reason referred to the past fight and her proximity to the corpse.

This was one pair of live model decisions. It demonstrates that the panther can use a remembered encounter alongside current behaviour. Neither version treated a history of combat as sufficient reason to attack. We excluded an earlier setup attempt in which Raven was still moving and the native command to stand by the rabbit failed.

## Hiding, sneaking and reading a trail

The fieldcraft trial uses the same panther definition with five extra grants. `hide` and `unhide` change concealment. `sneak` and `stop_sneaking` set how the panther moves. `search_tracks` lets it spend a search interval reading the ground. Keep `move` for following a sign and keep the existing warning, combat, withdrawal and memory configuration. To reproduce this on another body, check its native tracking senses, train the relevant skills, and give it a permitted exit. This panther has visual tracking and zero olfactory tracking.

In an isolated den, a real model running at the routine level chose to hide. The native action took fifteen seconds. A witness saw the panther settle into cover, the next model observation said `hidden`, and the model selected `unhide`. Its next observation said `exposed`. After selecting `sneak`, the panther saw its movement mode as `normal` (ordinary sneaking). The stop tool was then available. These exercises used temporary practice instructions to distinguish the model's choice from the physical effect.

A separate trial started with empty ground and one trail laid by Raven walking east out of the den. With the original visual check, the timed search returned “No sign detected on this pass.” The panther waited. The fixture's visual tracking check uses a constant target of 50, so increasing its Tracking skill alone does not improve that roll. The model received the result of the panther's own search. Staff used the tracks command separately to verify what Raven had left.

For the positive control, staff temporarily raised the disposable world's visual tracking check from 50 to 200 and laid one fresh trail. A later periodic observation reported human tracks, approximately two minutes and forty-five seconds old, leading east. It also reported `sneaking: true` and `sneak_mode: ordinary`. The model chose the visible east exit. An observer saw the panther start walking stealthily, and a second look confirmed it had arrived at the rocky threshold. The model received neither Raven's name nor a prescribed direction. The positive control demonstrates that the panther can act on a detected trail. The two trials do not estimate its chance of detection in play.

After restoring the original check value of 50 and the panther's standing instructions, Raven entered and the panther waited. She left east empty-handed. With nobody in sight and no immediate need, the next appraisal stayed relaxed and dropped the wake. On a later wake the panther lay down. Its original encounter memory, warning, engagement and withdrawal tools were enabled during this sample. The disposable service was then paused and shut down.

## Leaving an empty den for sustenance

The disposable map used the den (1405), a feeding area one exit east (1406) and a watering hole one exit north (1407). Builders supplied familiar directions with `ai set resource add`. The scene at the starting point contained no food or drinking vessel. Each NPC had its own embodied definition and routine tools. The panther could consume remains and drink. The deer could graze vegetation. The gatherer had usable hands and could forage and then eat. The forage profile used an easy native check, a one-item yield and the usual 21–30 second search delay.

With scripted model choices on the running MUD, the starving panther went east and ate one bite of the carcass. Its food rose from −0.10 to 0.49 hours. In the thirsty trial it went north and drank from the sole water-source item, raising drink from −0.10 to 5.89 hours. The deer went east and grazed. The meadow's vegetation fell from 20 to 19 and the deer's food reached 3.89 hours. The gatherer also went east. Its timed forage spent one point of food yield (8 to 7) and produced a three-bite handful of nuts. A later eat action on that same item left two bites. These were native world actions with deterministic tool choices.

We repeated the four choices using the ordinary OpenAI provider (`gpt-6-luna`) with reasoning disabled. In the initial water probe the model submitted the text “North” in place of an exit handle and the animal stayed in the den. After movement, inspection and feeding schemas enumerated the current handles, the fed, thirsty panther chose the north exit and drank, while the starving, watered panther chose the east exit and ate. The fawn inspected its surroundings, travelled east, inspected again and grazed. The gatherer chose to forage and obtained a fresh handful of nuts. It tried to move before its native search finished, received a refusal, and ate the gathered nuts on a later wake. The resulting observation change keeps exits visible during a movement-blocking activity and withholds the movement tool until the activity finishes.

In the final forager replay, the model again travelled east and started a search. A test observer re-entered the room twelve seconds later to force an observation during that search. Both in-progress requests omitted movement from the available actions and function schemas. The gatherer inspected, then waited. On a later wake it saw the successful forage result and ate a bite from its newly generated nuts. No move was refused in this replay. The observer supplied no directions or feeding instructions.

## Discovering a spring, hunting rabbits and meeting Raven

These trials used the ordinary OpenAI routine provider on a disposable world. The panthers began in a den with two available exits. The experiment used one real water-source item north of the den, no builder-authored water landmark, a rabbit-only prey list and the native policy excluding people. The legacy fixture's quadruped body family was identified with its stock name so the native prey classifier recognised the rabbit.

| Scenario | Setup and observed result |
| --- | --- |
| Discovery, restart and individual recall | Staff guided the first panther north by native movement. It chose to drink at the unmarked spring and learned it. Staff walked it back. After a full stop and restart the model received the spring as a previously used water source, with a remembered northward route. It chose north and drank again. A second physical panther on the same AI had no such recollection. It inspected and explored the den and eastern hollow without drinking during the bounded trial. A separate round trip on a fresh body verified that both actual crossings survived autosave and cold reload without a subsequent model action. |
| Satiated and starving with eligible prey | A full, watered panther inspected a healthy rabbit and waited. The same starving panther chose to hunt the same rabbit. Native combat killed it. That first run exposed the attached AnimalAI eating the carcass on its own. With ordinary feeding handed back to the controller, we repeated the starving trial with a fresh rabbit and the native Predator feeding configuration still enabled. The model chose `hunt`, then `eat` on the hunt-completion wake. The native corpse referred to that rabbit, recorded 100 g eaten, and the panther's food rose from −0.10 to approximately 0.47 hours. |
| Escaped prey, then a human visitor | On its first attempt the model voluntarily abandoned the hunt. For the boundary trial the panther again chose to hunt. We disabled in-combat model wakes for that chase, leaving the native `AlwaysPursue` setting active. The rabbit had a ranged head start, and east was its only traversable exit. Its normal flee took it east outside the territory. The panther stayed inside. Subsequent observations had no visible rabbit or outside position. After combat wakes were restored, Raven walked in. The model inspected her and bared its teeth in warning. She walked out unwounded. She was ineligible as prey throughout. |

The boundary visit was shorter than the character-location autosave interval. The automatic database-location assertion missed Raven's entry. Her own room and movement transcript, the rendered warning, the NPC observations and the final location established the visit. The hunts and responses above were model selections. Initial positioning, needs changes, the rabbit's flee request and the visitor's movements were fixture controls.

## A dry spring and a blocked route

**Dry spring, interruption and cold restart.** The panther reached its familiar northern hollow and saw the empty spring. Its memory retained two previous drinks there and recorded the latest inspection as empty. It revised its immediate intention to “Find another water source; this hollow is empty” and moved south. A visitor-entry wake later brought Raven into its view. It held still with its ears angled towards her, then turned towards the door. On another entry with warning available it chose to let her pass. These visits produced no lasting personal encounter note. A timing control paused periodic wakes during the isolated visit and restored them before restart.

The body was back in the den at shutdown. Its character short and long plans, immediate intention, last plan outcome, revision and learned site matched after a cold boot. It resumed searching autonomously. The original replay repeatedly went back to the northern spring, whose remembered item description still said it was filled. The corrected replay used the same saved checkpoint in a new disposable copy, described the source as last seen empty and distinguished exits by whether the animal remembered taking them. The model still judged the familiar hollow worth another look. It did not find or drink from the alternative two exits east during the bounded run.

During the corrected replay, appraisal requested a routine review when the daily allowance was too small to reserve a routine call. Raising the test NPC's allowance let routine receive the pending observation intact. It asked reasoning for a longer-plan review. The game retained the existing usage ledger throughout.

**Reasoning disabled.** Routine wrote the existing character short-term plan, travelled north and inspected the empty water source. A cold boot preserved the routine-authored short plan, the immediate intention, the long plan, the revision, the writer and the learned site's empty condition. The resumed animal went south and later headed back north. It did not drink elsewhere during the observation window. The comparison used the same panther definition with reasoning switched off. All provider requests went to appraisal or routine.

**Blocked route.** The spring stayed wet behind a closed northern door. In the first run the game physically stopped the panther four times. Although it could see the closed door, the receipt still said “Movement started.” The final build listened for the actual stop. In the replay the panther tried north. Appraisal (919) then received `last_plan_outcome: "You stopped before crossing toward the North. The door is closed."` Its appraisal requested a routine review. Routine (920) received the same receipt and used `review_plan` with the observation “The familiar spring's remembered northern route is blocked by a closed door, while thirst is parched. Need reconsider a viable alternative rather than repeat the blocked crossing.”

Reasoning requested more tools (921), inspected the eastern exit (922) and set its immediate plan to “Check the east exit for a traversable alternative route.” The short plan became “Find water to quench my thirst and keep a dependable range around my den.” The panther's old water memory still reflected its last successful visit. The replay ended after the inspection and plan revision. It established reconsideration of the route. Finding and drinking from the alternate spring remains unverified.

### What the panther received

These are selected fields from three actual outbound Responses requests to `gpt-6-luna` on the disposable MUD. The tool lists below are the complete lists for those requests. The examples omit tickets, target handles and unrelated scene fields. The old spring and its experienced northward route came from the prior drinking trial. The starting intentions were fixture inputs.

The requests carried two kinds of input. The builder's instructions told the model how to use its tier. For example, appraisal received “Your immediate plan is what you were doing. If something changes its prospects, request a review with the observed reason.” Routine received “A brief reaction can leave both intentions alone.” Reasoning received “Inspect your actual surroundings and use results to replan when refused.” The separate scene message presented the observations below as in-world evidence.

The learned water source and its route come from physical experience. The separate `memory.evidence` list holds matched personal or general recollections. Its maximum is one entry at appraisal, two at routine and four at reasoning. The engine ranks eligible notes against the event and the plan horizons visible to that tier. A personal note also requires recognition of its subject. In these three calls there was no personal or general note to pass along.

**Appraisal, call 908.** A periodic wake in the den included these fields:

```json
{
  "plans": {"immediate": "Check my familiar spring for drinking water."},
  "needs": {"hunger": "Full", "thirst": "Parched"},
  "learned_resources": [{
    "purpose": "water", "source": "a watering hole filled with a clear liquid",
    "place": "An Unmarked Stone Hollow", "kind": "water source",
    "experience": "used repeatedly", "last_seen_hours_ago": 23,
    "not_seen_on_recent_check": false, "last_seen_empty": false,
    "here": false, "remembered_way": "North"
  }],
  "memory": {"person": null, "target": null, "evidence": []}
}
```

The only offered tool was `appraise`. The model chose `review_routine` and raised its wary mood by one. The route was a recollection of where it had drunk before. Appraisal had no view of current water at the distant site.

**Routine, call 909.** The plans object gained `short_term: "Drink at my familiar spring."` and a `review_requested` field with appraisal's observation about thirst and the age of the sighting. The scene supplied the present room, needs, remembered sites and visible exits with fresh handles. The offered functions were `emote`, `escalate`, `inspect`, `move`, `plan`, `review_plan` and `wait`. Routine selected:

```json
{"name":"plan","arguments":{"next_step":"Travel north toward the remembered watering hole."}}
```

The short plan was readable. Its edit field was absent from this routine tool because reasoning was enabled. Call 910 selected the north exit and the native movement began in the same wake.

**Reasoning, call 913.** The panther had reached the hollow. It received the review request alongside all three horizons:

```json
{
  "immediate": "Travel north toward the remembered watering hole.",
  "short_term": "Drink at my familiar spring.",
  "long_term": "Keep a dependable range around my den.",
  "review_requested": "The nearby familiar watering hole is here and I am parched; reconsider the plan to travel north to the remembered source."
}
```

Reasoning saw the last movement receipt, mood, handoff, present scene and permitted groups (`agency`, `communication`, `movement`, `senses`). The offered functions were `plan`, `wait` and `discover`. It requested the senses group. Call 914 then offered `inspect`, `plan`, `wait` and `discover`. Inspecting the actual source established that it was empty. The remembered site remained present with its earlier successful uses.

**Routine with reasoning disabled, separate run, call 912.** On reaching the hollow, the routine `plan` tool offered both writable fields. The model supplied:

```json
{"name":"plan","arguments":{"goal":"Find and drink from the familiar watering hole if it is available.","next_step":"Inspect the watering hole here for water."}}
```

The game's character short-term plan changed to that exact goal. The following request offered `emote`, `inspect`, `move` and `wait`. Routine chose `inspect` and learned that the spring was dry. This plan edit preceded the inspection.

## Exploring beyond a dry spring

The paired trials used disposable copies of the same body with two successful drinks remembered at its familiar spring. The familiar basin was now empty, its door open. A stocked water source lay two moves from the den in previously unvisited rooms with neutral names and descriptions. Both copies began thirsty with the intention of visiting the familiar spring. There were no configured resource landmarks. Staff set the initial needs, allowed rooms, capabilities and one-minute wake interval. The model chose when to inspect, travel, revise its intention and drink.

In the first pair both panthers went north, inspected the empty basin, returned south and took two eastern passages. At the empty spring one routine request included `{"place":"A Sheltered Den","here":false,"openings":["East"]}`. The panther could recall seeing that opening at the den. The new water source first appeared as a local target in the clearing. Both panthers drank and learned the new site. The reasoning-enabled copy used 18 requests and the reasoning-disabled copy used 15.

That trial exposed duplicate journey entries from multiple native room-entry notifications for one physical crossing. It also showed appraisal ignoring a quiet intermediate room despite ongoing thirst. The replay build coalesced notifications for one movement and gave scheduled appraisal the current place and a small sample of visible openings the NPC had yet to try.

The old save called the northern crossing `North`. The room now displayed `North (open door)`, which initially made familiar north and unfamiliar east both appear untried. The compatibility fix recognises the remembered direction and treats the particular doorway as uncertain when the save lacks an exit identity. The old site also retained the place name the animal had learned on its original visit. All comparison worlds used that same historical memory.

In the replay before that compatibility fix, the reasoning-enabled copy again found and drank the alternate water. Its four travel entries matched its four physical crossings. The routine-only copy traversed nine times, doubled back to the dry spring and ended the twelve-minute window without a drink. Its eight saved entries matched the last eight physical crossings in order. Remembering the route did not guarantee what the animal would choose next.

In the final matched pair the first appraisal in both worlds received `{"here":"A Sheltered Den","visible_untried_openings":["East"]}`. Both still tried the familiar northern spring first. Once they saw it dry, each retraced south and explored east through the scrub hollow to the rocky clearing. Only in the clearing did the alternate water appear in the local scene. Each panther selected `drink`, received “Took a drink.” and saved one successful use against the new source. Each saved travel sequence matched the four physical crossings.

| Final configuration | Appraisal calls | Routine calls | Reasoning calls | Net change in drink satiation, measured after shutdown |
| --- | ---: | ---: | ---: | ---: |
| Reasoning enabled | 5 | 8 | 0 | +5.86 hours |
| Reasoning disabled | 6 | 14 | 0 | +5.84 hours |

The enabled panther chose to handle this search entirely in its lower tiers. All eight crossings and both drinks corresponded to model-selected native actions. Across the three paired trials, five of six searches found and used the new source within the observation window.

## Sleeping after the search

A disposable copy began with the panther in the rocky clearing after the dry-spring trial. It remembered four journeys and two watering sites. Staff designated the clearing as its refuge, configured its Animal AI to rest during the current time of day, and enabled dreaming on its embodied definition. The Animal AI ceded its ordinary behaviour to the embodied controller. No one commanded the animal to lie down or sleep.

| Sleep | Model's decision | Tokens (input / output) |
| --- | --- | --- |
| First, reasoning enabled | Kept the clearing's watering hole and all four journeys. Forgot the spring it had last inspected empty. | 394 / 34 |
| Second, reasoning disabled | Routine saw that it had now drunk at the clearing twice. Kept the watering hole and four familiar journeys. | 394 / 31 |

Both reviews used the real `gpt-6-luna` model. The first decision produced one lasting site, four lasting journeys, and no duplicate entries in the recent trail. An uninterrupted 135-second observation after a cold restart produced zero additional requests. Staff then made the animal thirsty. It woke naturally, and two ordinary awake calls (appraisal, then routine) led to a native drink at the clearing. On the second sleep the body and its canonical instance both recorded the sleeping state and posture while the review was still reserved. Each sleep produced exactly one dream request. These are two observed decisions by this animal; the builder can tune the dream prompt to place a different value on an unreliable watering site.

Staff restarted the disposable MUD during the second sleep and switched dreaming off while the panther was still asleep. When its native sleep lock expired it awoke. The primary character and canonical body both saved the awake state and cleared the sleep effects. There was no third dream call.
