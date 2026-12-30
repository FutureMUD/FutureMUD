---
slug: events-hooks-and-scripted-interactions
category: Builder tools
summary: Choose a hook and its recipient, look up event signatures by system, give every PC a custom command and build a repeatable lost-lantern quest.
---

# Events, hooks and scripted interactions

An **event** is a named notification the engine sends when something happens in the game. Each event type defines who receives it and what information it carries. For example, when a character receives an item, the engine sends that character an event identifying the giver, the receiver and the item.

A **hook** subscribes a character, item or room to a specific engine event. It defines what happens when that object receives the event, usually by running a **FutureProg**.

A **default hook** is a rule that installs a hook automatically when the game creates a character, item or room. A filter prog decides which new objects receive the hook. For example, a rule can give every new PC a custom command. Use `hook reapplydefault pcs <hook>` to apply the rule across existing PCs, including those who are offline.

Builders use hooks to respond to game actions, add custom commands and schedule recurring checks. For example, an NPC can run a prog when it receives an item. A command hook installed on a PC makes a verb available wherever that PC goes. A command hook installed on a room makes the verb available there. A heartbeat hook on an active NPC runs at regular intervals without player input.

The [hook types](#hook-types-and-command-handling) and [installation options](#where-to-install-a-hook) explain how to attach behaviour to objects. For timed behaviour, see [the prog scheduler](#the-prog-scheduler) and [when to use a heartbeat or a schedule](#when-to-use-a-heartbeat-or-a-schedule). The [event reference](#event-reference) lists each event, its recipients and its arguments. The worked examples show how to build [a command available to every PC](#give-every-pc-a-harbour-command) and [a repeatable lost-lantern quest](#build-the-lost-lantern-quest). For the prog editor, types and registers, see [FutureProg for builders](FutureProg_Builder_Guide.md).

## How an event reaches a prog

**When does the event fire?** Each event has a name and a specific point at which the engine sends it. Starting a move, entering the destination room and finishing the move are separate events. If a prog requires the character to be in the destination room, use the entry event. A move can be cancelled after it starts.

**Who receives it?** Each event has defined *recipients*. When a character gives someone an item, the engine sends separate events to the giver, the receiver, the item and eligible witnesses. Depending on the event, a witness can be a character, a room or a piece of equipment. If a reaction requires sight, hearing or comprehension, check which conditions the event enforces.

**What does the prog receive?** Each event defines the types and order of the arguments passed to the prog. This is its *signature*. The giver and receiver events both supply the giver, receiver and item, in that order. To make the receiver respond, install a hook for `CharacterGiveItemReceiver` on that character. In a signature, `location` means a playable room, `perceivable` can represent a character, item or room, and a collection is a list of values.

**What runs?** The hook *definition* specifies the event and the prog or progs to run. An *installation* attaches that definition to one recipient. Several objects can share a definition, so editing its prog affects all of them. Local variables last for one call. To retain a value between calls, store it in a register on the character, item or other object it belongs to.

**Can the prog affect the original action?** Most events report a change that has already happened. A give event fires after the item changes hands, so returning false from its prog cannot cancel the transfer. To control whether an action is allowed, use the relevant system’s eligibility prog where it provides one. To handle a typed command before normal command processing, use an input hook. For a questionnaire or story that a player reads at login, use [scripted login events](Scripted_Login_Events_Builder_Guide.md).

## Hook types and command handling

| What you want to build | Kind of hook | How it behaves |
| --- | --- | --- |
| `CharacterStartedJob` | Employee on starting an ongoing job, after any clan grant. Use the listing for the post and the job ID for this hire. | `character employee, number listingid, number jobid` |
| A reaction to an action, a state change or a heartbeat | Ordinary event hook (`FutureProgHook`) | On its configured event it runs each attached prog with the event arguments. A Void prog is the normal choice. Its return value does not decide whether the hook handled the event. |
| A personal verb, available wherever its user travels | Input hook (`HookOnInput`) on `SelfCommandInput` | The actor receives the input first. The prog gets the actor, verb and list of arguments. Install on the characters who should have the verb. |
| A verb supplied by a room, another character or an item | Input hook (`HookOnInput`) on `CommandInput` | The prog also gets the object offering the command as `thing`. A portable device can take its command with it, while a room can keep a command local. |
| An extension to an existing verb or an input rule that sometimes declines | Either input hook in conditional mode | All attached progs must return Boolean. The first true handles the input. If every prog returns false, dispatch continues with the original words and quoting intact. |
| Automatically attach a definition to future objects that meet a rule | Default hook (`hook adddefault`) | Its Boolean eligibility prog runs at object creation. A successful filter installs the chosen ordinary or input hook. Each subsequent event runs that hook’s payload. |

### What happens to a typed command

The engine offers a command to the actor’s self hook, then to the actor’s external items, other characters on the same room layer, items on that layer, and finally the room. If none handles it, normal command resolution continues. A command on a PC can therefore take precedence over one on a nearby console. If two fixtures offer the same verb, give the player a way to specify which fixture they mean and let the others decline.

An ordinary input hook matches its configured verb case-insensitively, runs its payloads and consumes the command. This is a good fit for a new, distinct verb. The actor’s arguments come through as a text collection, with a quoted phrase kept as one argument. The prog supplies usage messages, eligibility and any intended restriction on combat, consciousness or permission.

Use `hook conditional <hook> on` when the verb already has other meanings. A prog that declines should check its arguments **before** speaking, moving anything or writing state: another handler can still act on the same input. A conditional hook whose configured verb is `*` sees **every** command offered to its recipient, with the original line in the command parameter. Use `commandname(character, input)` when a rule needs to recognise a native verb including its abbreviations. Prefer an exact verb for a single custom command.

### Other hook names a builder may encounter

An existing world's hook list can include a fixed-command hook (`CommandHook`) or a prog-generated command hook (`CommandHookFutureProg`). These work in the opposite direction from an input hook. An event makes a designated participant *execute* a command. The first stores the command text, and the second obtains it from a Text-returning prog. When the participant is a staff PC, the forced command runs with player permissions. The in-game `hook create` command creates ordinary event or input hooks. To author a new event-driven NPC response in-game, an ordinary event prog can issue a specific command with `force`. The engine also contains a `GPTHook` record type with no implemented event action or in-game creation workflow.

## Where to install a hook

| Intended audience | Installation | Lifetime and effect |
| --- | --- | --- |
| One existing room, item or character | `hook install here <hook>` or `hook install <target-keyword> <hook>` | That object starts listening. Use `hook remove <target> <hook>` to detach just that installation. |
| New copies of an NPC template | `npc set hook add <hook>` on the template | NPCs created from the approved revision receive it. Install the hook separately on an existing NPC if needed. |
| Future characters, rooms or items selected by a rule | `hook adddefault <type> <hook> <filter-prog>` | Use Boolean(Toon) for `character`, Boolean(Location) for `room`, and Boolean(Item) for `item`. The Toon filter can distinguish a PC from an NPC at creation time. For existing characters, use the population command below. |
| Existing characters selected by the current character defaults | `hook reapplydefault <population> <hook>` | After confirmation, installs the hook on characters who qualify and removes it from those who no longer qualify. |
| Objects selected as play unfolds | `addhook(target, "HookName")` and `removehook(target, "HookName")` in a prog | A true result means the attachment changed. Persistent objects save the change with their normal save. Repeating the same operation returns false. |

Choose the narrowest recipient that owns the consequence. If one handover should issue one reward, put it on the one intended recipient. Several people and their equipment may qualify as witnesses. Similarly, define one recurring clock for a shared activity. An NPC template that gives a heartbeat to fifty NPCs creates fifty opportunities to run it.

### Reapply a default hook to existing characters

Use `hook reapplydefault <population> <hook>` after adding or changing a character default. Choose `pcs` for ordinary player characters, `npcs` for NPCs, or `characters` for both plus guest avatars. Each persistent character identity is considered once, including offline, retired or deceased characters that can still be loaded. Archived identities are excluded.

The engine evaluates the named hook’s character filters against each character as they are now. If any filter matches, the character gets the hook. If all filters return false, the character loses it, even if a builder installed it manually or an NPC template supplied it. If a filter fails and none returns true, the review skips that character. Loading an offline character can still install other qualifying defaults through the normal load process.

The command warns that it will **fully load the selected population and can take a long time**. Type `accept reapplydefault` within two minutes to start, or `decline reapplydefault` to cancel. The review runs in batches and reports added, removed, unchanged and skipped counts. After correcting a filter or an interrupted run, you can repeat the command. Characters who already have the right attachment need no change.

## Authoring and maintaining a hook

Hook administration requires **Senior Admin** permission. The following steps apply across event families.

1. Use `show events` for the installed engine’s event names and `show event <event>` for its description and arguments. Decide who will receive the event before writing the prog.
2. Create `prog edit newevent <event> <prog-name>`. This creates a Void prog with the correct parameter types, names and order. Use `prog set return boolean` for a conditional command. Enter the body with `prog set text`, submit with `@` on a line by itself and inspect it with `prog show <prog-name>`. Keep progs that read changing state or act on the world non-static.
3. Use `hook create <name> <prog> <event>`. For either input event append the command word. Use `hook conditional <hook> on` before installing a conditional hook, then install the definition on its intended recipients.
4. Use `hook list <event-type>` or `hook list *<prog>` to find a definition and its payloads. `hook defaults` lists automatic installation rules. `hook category <hook> <category>` groups related hooks, `hook rename <hook> <name>` changes a definition’s name, and `hook command <hook> <verb>` changes the word matched by an input hook.
5. `hook prog <hook> <prog>` toggles a payload on the ordinary and input hooks. Keep steps that must all run in a single definition. Separate hooks handling the same event on one object can short-circuit once a handler claims it. Prefer a single prog when later steps require an earlier one to succeed.

Use `hook remove` to withdraw a single installation. Plan a global removal separately. `hook remdefault <type> <hook> <filter-prog>` also removes saved attachments for that hook and object type, including manually installed ones. The command recommends a reboot to reconcile loaded objects. Keep independent features on separate hook definitions.

## The prog scheduler

The **prog scheduler** runs a FutureProg at recurring dates and times on an in-game calendar and clock. A schedule belongs to the game and can run while the room it affects is empty. It calls the prog with no arguments. If the prog rings a bell in a room, for example, the prog must look up that room itself.

An Admin can create a schedule with `schedule add <prog> "<interval>" [<reference date and time>]`. Use a compiled prog with no parameters. A prog configured to accept any parameters also works, but the scheduler still supplies none. Create the schedule in a room that uses the intended calendar and clock. Put the whole interval in quotes. The reference supplies the time of day and anchors the recurrence. If you omit it, the command uses the room’s current in-game date and time. When you give an explicit time, include the timezone if you want one other than the clock’s primary timezone.

These commands illustrate three different duties. They assume a Gregorian calendar with Monday as its first weekday, a 24-hour clock with a timezone named UTC, and existing no-argument progs with the names shown. Substitute your own progs, calendar dates and timezone.

| Duty | Builder command | When it runs |
| --- | --- | --- |
| Ring the afternoon bell daily at 3 pm | `schedule add AfternoonBell "every 1 day" 6/january/2026 15:00:00 UTC` | At 15:00 each game day. A faster game clock shortens the real time between bells. |
| Change the watch every other Tuesday at midnight | `schedule add ChangeWatch "every 2 weekdays 1" 6/january/2026 00:00:00 UTC` | The reference is a Tuesday. Counting from 6 January, the following duties fall on 20 January and 3 February. The final `1` selects Tuesday because weekday indices start at zero on this Monday-first calendar. |
| Open the council roll on the second Tuesday **of each month** at midnight | `schedule add OpenCouncilRoll "every month on the 2nd Tuesday" 1/january/2026 00:00:00 UTC` | The calendar finds the second Tuesday separately in each month. In this example the dates are 13 January and 10 February. Use the weekday name defined by your calendar. |

Use `schedules` to check the schedule ID, prog, interval and **next time**. A reference in the past lets the scheduler find the next upcoming occurrence. For rules involving short months, `"every month on the 5th Tuesday"` skips months without one, while `"every month on the 5th or last Tuesday"` uses the last Tuesday in those months. Schedules are saved across restarts. To change a rule, remove the old schedule with `schedule remove <id>` and add its replacement. The [time and calendars guide](Time_Skies_and_Weather_Builder_Guide.md#give-the-harbour-office-a-fixed-hour) includes a complete bell prog.

The first saved time is the first future occurrence. A future reference can be that first occurrence. Restarting before it leaves the schedule waiting. The server pauses an entry already due at startup, including an old reference that might have been the creation time. It also pauses interrupted, failed and over-budget runs. Check **Status** in `schedules`. For a paused row, **Next Time** identifies the disputed occurrence.

**Recover a paused schedule**

1. Check what actually happened. For example, compare the payroll ledger with the expected payments. Fix any partial effects and the cause of the failure. Changing the prog alone leaves the schedule paused.
2. To keep the schedule, enter `schedule acknowledge 12 Checked the ledger and paid the remaining clerk` with the correct ID and your own reason. The game records the reason on your account and skips to the next future occurrence. It never repeats the disputed run or catches up missed periods.
3. Check `schedules` again for **Ready** and the expected time. Use `schedule remove <id>` to retire a schedule instead. Removal does not reverse prior effects or cancel a separate delayed call.

If the server cannot confirm a write, verify the saved row and the actual effects with the operator before replacing the schedule. Invalid or unrecognised records require investigation before removal or repair. See [calendar recovery](../Core/World_Callback_Execution.md#recurring-calendar-progs-p1).

## When to use a heartbeat or a schedule

Use a **heartbeat hook** when an active NPC needs to check a condition repeatedly. For example, `TenSecondTick` gives a porter a chance about every ten real seconds to check whether there is work to collect. The prog receives the porter as its argument, so several porters can use the same definition and check their own assignments. Choose the slowest tick that gives an acceptable response time.

Use a **prog schedule** when the rule specifies an in-game date or time. One schedule can ring the town bell every day at 15:00 or open the council roll on its appointed Tuesday. The schedule is independent of how many NPCs are present. Checking the clock on each NPC’s heartbeat could ring the same bell several times or miss the scheduled minute between checks.

The [lost-lantern quest](#build-the-lost-lantern-quest) has a different timing rule. Its 30 **real** minutes start when someone returns the lantern. The receive hook records that time and a `MinuteTick` on the lamplighter checks whether the wait has elapsed. If the design called for the lantern to reappear at 15:00 **game time**, a daily scheduled prog could check the quest’s saved state then and place a lantern only if none was outstanding.

## Event reference

Use these tables to choose the event and the object to install it on. The final column gives the prog arguments **in call order**, using the names from `prog edit newevent`. For a two-character signature the names matter just as much as the types. The event list on your own server reflects its installed engine version.

- [Command input and orders](#command-input-and-orders) · [Startup, heartbeats and weather](#startup-heartbeats-and-weather) · [Possessions, containers and ownership](#possessions-containers-and-ownership)
- [Equipment, doors and locks](#equipment-doors-and-locks) · [Travel, mounting and concealment](#travel-mounting-and-concealment) · [Routes and vehicle services](#routes-and-vehicle-services)
- [Speech, signing, socials and sound](#speech-signing-socials-and-sound) · [Combat and targeting](#combat-and-targeting) · [Damage, incapacity and death](#damage-incapacity-and-death)
- [Eating, swallowing and needs](#eating-swallowing-and-needs) · [Commerce and law](#commerce-and-law) · [Offerings, magic, telephones and traps](#offerings-magic-telephones-and-traps)

### Command input and orders

Use input events to introduce a verb or extend one local use of a native command. An order has a different audience: the character being commanded. A delay expiry reports which verbs the delay covered so an NPC can decide whether to resume an activity.

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `SelfCommandInput` | Actor entering a verb, checked first. | `character ch, text command, text collection args` |
| `CommandInput` | Nearby object, character or room offered the actor’s input. | `character ch, perceivable thing, text command, text collection args` |
| `CommandIssuedToCharacter` | Controlled character receiving an order through the command system. | `character commandee, character commander, text commandtext` |
| `CommandDelayExpired` | Character whose command delay has expired. | `character person, text collection commands` |

### Startup, heartbeats and weather

Choose startup for initialisation, a tick for work that becomes due over time, and a weather change for a reaction to a transition. An active NPC can subscribe to any of the four real-time ticks through a hook alone. A room or item can own the state the NPC consults. Use a durable timestamp for deadlines that must survive a restart, and the slowest tick that gives the desired response time.

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `CharacterEntersGame` | Character entering play. | `character person` |
| `NPCOnGameLoadFinished` | NPC at completion of game load or on a creation path that sends the startup event. | `character person` |
| `LocationOnGameLoadFinished` | Loaded room after world loading and NPC startup events finish. | `location location` |
| `ItemFinishedLoading` | Newly materialised item at the end of its creation path. | `item item` |
| `FiveSecondTick` | Active subscribed NPC, every five real seconds. | `character person` |
| `TenSecondTick` | Active subscribed NPC, every ten real seconds. | `character person` |
| `MinuteTick` | Active subscribed NPC, every real minute. | `character person` |
| `HourTick` | Active subscribed NPC, every real hour. | `character person` |
| `WeatherChanged` | Recipient in the affected location as its weather changes. | `perceivable witness, weatherevent oldweather, weatherevent newweather` |

### Possessions, containers and ownership

Getting an object from the ground, getting it from a container, putting it away and handing it over each have their own events. In the container families, the item event belongs to the object being moved. The container is an argument. Physical possession and recorded ownership are separate facts. A change of legal or recorded owner has its own event.

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `CharacterGotItem` | Character picking up a loose item. | `character getter, item gotten` |
| `CharacterGotItemWitness` | Witness to the pickup. | `character getter, item gotten, perceivable witness` |
| `ItemGotten` | Object picked up from the ground. | `character getter, item gotten` |
| `CharacterDroppedItem` | Character dropping an item. | `character dropper, item dropped` |
| `CharacterDroppedItemWitness` | Witness to the drop. | `character dropper, item dropped, perceivable witness` |
| `ItemDropped` | Object dropped. | `character dropper, item dropped` |
| `CharacterGotItemContainer` | Character taking an item out of a container. | `character getter, item gotten, item container` |
| `CharacterGotItemContainerWitness` | Witness to the removal. | `character getter, item gotten, item container, perceivable witness` |
| `ItemGottenContainer` | Object taken from the container. | `character getter, item gotten, item container` |
| `CharacterPutItemContainer` | Character putting an item in a container. | `character putter, item put, item container` |
| `CharacterPutItemContainerWitness` | Witness to the placement. | `character putter, item put, item container, perceivable witness` |
| `ItemPutContainer` | Object placed inside the container. | `character putter, item put, item container` |
| `CharacterGiveItemGiver` | Character who gave the item. | `character giver, character receiver, item given` |
| `CharacterGiveItemReceiver` | Character who received the item. | `character giver, character receiver, item given` |
| `CharacterGiveItemWitness` | Witness to the handover. | `character giver, character receiver, item given, perceivable witness` |
| `ItemGiven` | Object given. | `character giver, character receiver, item given` |
| `ItemOwnershipChanged` | Item whose recorded owner changed. Owner type and ID distinguish people and clans. | `item item, text oldownertype, number oldownerid, text newownertype, number newownerid` |
| `ItemAboutToBeJunked` | Item immediately before a permitted, confirmed junk action destroys it. | `character actor, item item` |

### Equipment, doors and locks

Choose which object carries the behaviour. A sheath can respond to anything put into it, an individual item can respond to being sheathed, and a door can react to a knock from either side. An installed lock has its own identity. Check actor and key before using them because a lock can change state without either.

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `ItemWielded` | Item being wielded. | `item item, character wielder` |
| `ItemWieldedWitness` | Witness to the item being wielded. | `item item, character wielder, perceivable witness` |
| `CharacterUnwieldedItem` | Character putting a wielded item out of use. | `character unwielder, item item` |
| `ItemUnwielded` | Item the character unwielded. | `character unwielder, item item` |
| `CharacterUnwieldedItemWitness` | Witness to the unwielding. | `character unwielder, item item, perceivable witness` |
| `ItemWorn` | Item being worn. | `item item, character wearer` |
| `ItemWornWitness` | Witness to someone putting it on. | `item item, character wearer, perceivable witness` |
| `CharacterWornItemRemoved` | Wearer whose item was removed. The remover can be someone else. | `character wearer, character remover, item item` |
| `ItemRemovedFromWear` | Item removed from the wearer. | `character wearer, character remover, item item` |
| `CharacterWornItemRemovedWitness` | Witness to the removal. | `character wearer, character remover, item item, perceivable witness` |
| `CharacterSheatheItem` | Character sheathing an item. | `character sheather, item item, item sheathe` |
| `CharacterSheatheItemWitness` | Witness to the sheathing. | `character sheather, item item, item sheathe, perceivable witness` |
| `ItemSheathed` | Item put into the sheath. | `character sheather, item item, item sheathe` |
| `ItemSheathItemSheathed` | Sheath receiving the item. | `character sheather, item item, item sheathe` |
| `CharacterOpenedItem` | Character opening an item. | `character opener, item item` |
| `ItemOpened` | Item being opened. | `character opener, item item` |
| `CharacterOpenedItemWitness` | Witness to the opening. | `character opener, item item, perceivable witness` |
| `CharacterClosedItem` | Character closing an item. | `character closer, item item` |
| `ItemClosed` | Item being closed. | `character closer, item item` |
| `CharacterClosedItemWitness` | Witness to the closing. | `character closer, item item, perceivable witness` |
| `CharacterDoorKnockedSameSide` | Witness on the knocker’s side, including eligible external items. | `character knocker, location origin, exit exit, perceivable witness` |
| `CharacterDoorKnockedOtherSide` | Witness on the far side of the door. | `character knocker, location origin, exit exit, perceivable witness` |
| `DoorKnocked` | Door item being knocked on. | `character knocker, location origin, exit exit, item door` |
| `ItemLocked` | Lock item as it locks. | `item lock, character actor, item key, perceivable target` |
| `ItemLockedWitness` | Witness to locking. | `item lock, character actor, item key, perceivable target, perceivable witness` |
| `ItemUnlocked` | Lock item as it unlocks. | `item lock, character actor, item key, perceivable target` |
| `ItemUnlockedWitness` | Witness to unlocking. | `item lock, character actor, item key, perceivable target, perceivable witness` |

### Travel, mounting and concealment

Movement has several moments. A traveller can begin, leave one room, enter the next, and finish moving there. Awarding an arrival benefit at the start also pays travellers whose journey stops. The inventory variants go to external items carried or worn by the mover. The proximity event follows changes relative to a particular counterpart, even when room membership stays the same.

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `CharacterBeginMovement` | Character starting to move. | `character mover, location origin, exit exit` |
| `CharacterBeginMovementWitness` | Witness at the start of the move. | `character mover, location origin, exit exit, perceivable witness` |
| `CharacterBeginMovementItems` | External item on the mover at the start. | `character mover, location origin, exit exit, item item` |
| `CharacterLeaveRoom` | Character leaving the origin room. | `character mover, location origin, exit exit` |
| `CharacterLeaveRoomWitness` | Witness to the departure. | `character mover, location origin, exit exit, perceivable witness` |
| `CharacterLeaveRoomItems` | External item on the mover at departure. | `character mover, location origin, exit exit, item item` |
| `CharacterEnterRoom` | Character entering the destination. | `character mover, location destination, exit exit` |
| `CharacterEnterRoomWitness` | Witness to entry at the destination. | `character mover, location destination, exit exit, perceivable witness` |
| `CharacterEnterRoomItems` | External item on the mover at entry. | `character mover, location destination, exit exit, item item` |
| `CharacterEnterRoomFinish` | Character finishing the move in the destination. | `character mover, location destination, exit exit` |
| `CharacterEnterRoomFinishWitness` | Witness to the end of the move. | `character mover, location destination, exit exit, perceivable witness` |
| `CharacterStopMovement` | Mover when movement stops. | `character mover, location origin, exit exit` |
| `CharacterStopMovementWitness` | Witness when movement stops. | `character mover, location origin, exit exit, perceivable witness` |
| `CharacterStopMovementClosedDoor` | Defined for a mover stopped by a closed door. The ordinary movement path does not emit this specialised event. | `character mover, location origin, exit exit` |
| `CharacterStopMovementClosedDoorWitness` | Defined for a witness to a closed-door stop. Use the general stop events for ordinary movement. | `character mover, location origin, exit exit, perceivable witness` |
| `CharacterCannotMove` | Mover whose attempted movement fails a movement check. | `character mover, location origin, exit exit` |
| `LayerChangeBlockExpired` | Character whose layer-change blocking effect expired. | `character person` |
| `CharacterMounted` | Rider on mounting. | `character rider, character mount` |
| `CharacterMountedWitness` | Witness to mounting. | `character rider, character mount, perceivable witness` |
| `CharacterDismounted` | Rider on dismounting. | `character rider, character mount` |
| `CharacterDismountedWitness` | Witness to dismounting. | `character rider, character mount, perceivable witness` |
| `CharacterHidden` | Character who successfully hides. | `character character` |
| `CharacterHidesWitness` | Witness to hiding. | `character character, perceiver witness` |
| `PerceivableProximityChanged` | Registered recipient whose proximity to the counterpart changed. | `perceivable receiver, perceivable counterpart, number previousproximity, number currentproximity, text cause` |

### Routes and vehicle services

A traveller can advance along a route without entering another room. Use the movement operation ID to connect start, checkpoint and finish for one journey along that route. Scheduled service events go to the vehicle exterior and use numeric journey, route, service and vehicle IDs. A stop coordinate of −1 denotes an ordinary room. [Vehicles, routes and scheduled transit](Vehicles_Routes_and_Scheduled_Transit_Builder_Guide.md)

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `RouteMovementBegin` | Mover (character or vehicle exterior) starting travel along a route room. | `perceivable mover, location routecell, number originmetres, number destinationmetres, text direction, number speedmetrespersecond, text operationid` |
| `RouteMovementProgress` | Mover at a checkpoint that advanced its durable position. | `perceivable mover, location routecell, number previousmetres, number currentmetres, number destinationmetres, text direction, number speedmetrespersecond, text operationid` |
| `RoutePositionChanged` | Mover whose exact route coordinate changed at a checkpoint. | `perceivable mover, location routecell, number previousmetres, number currentmetres, text operationid` |
| `RouteMovementComplete` | Mover reaching its route destination. | `perceivable mover, location routecell, number originmetres, number destinationmetres, text direction, text operationid` |
| `RouteMovementCancelled` | Mover stopping short, with a reason. | `perceivable mover, location routecell, number originmetres, number currentmetres, number destinationmetres, text direction, text reason, text operationid` |
| `VehicleJourneyDeparted` | Vehicle exterior departing a service stop. | `item vehicle, number journeyid, number routeid, number serviceid, number vehicleid, location stopcell, number stoppositionmetres, text message` |
| `VehicleJourneyArrived` | Vehicle exterior arriving at a service stop. | `item vehicle, number journeyid, number routeid, number serviceid, number vehicleid, location stopcell, number stoppositionmetres, text message` |
| `VehicleJourneyDelayChanged` | Vehicle exterior whose journey delay changed. | `item vehicle, number journeyid, number routeid, number serviceid, number vehicleid, timespan delay, text message` |
| `VehicleJourneyCancelled` | Vehicle exterior whose journey was cancelled. | `item vehicle, number journeyid, number routeid, number serviceid, number vehicleid, text reason` |
| `VehicleJourneyFaulted` | Vehicle exterior whose journey faulted. | `item vehicle, number journeyid, number routeid, number serviceid, number vehicleid, text reason` |

### Speech, signing, socials and sound

Decide whether the response belongs to the speaker, the addressee, a local witness or a distant listener. Witness delivery alone does not establish that someone understood the words or signs. Sound has two particularly useful observation points: the origin room receives one emission, while each character reached by structured noise can receive a separate event. [Languages, accents, signing and literacy](Languages_Accents_Signing_and_Literacy_Builder_Guide.md)

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `CharacterSpeaks` | Speaker addressing the room. | `character character, text volume, language language, accent accent, text message` |
| `CharacterSpeaksWitness` | Witness to speech in the room. | `character character, perceivable witness, text volume, language language, accent accent, text message` |
| `CharacterSpeaksDirect` | Speaker addressing a specific target. | `character character, perceivable target, text volume, language language, accent accent, text message` |
| `CharacterSpeaksDirectTarget` | Addressee of directed speech. | `character character, perceivable target, text volume, language language, accent accent, text message` |
| `CharacterSpeaksDirectWitness` | Witness to directed speech. | `character character, perceivable target, perceivable witness, text volume, language language, accent accent, text message` |
| `CharacterSpeaksNearbyWitness` | Listener receiving carried or relayed speech. An untargeted call can have no target. | `character character, perceivable target, perceivable witness, text volume, language language, accent accent, text message` |
| `CharacterSigns` | Signer addressing the room. | `character signer, signedlanguage language, signedvariety variety, text message, number outcome` |
| `CharacterSignsWitness` | Visible witness to undirected signing. | `character signer, perceivable witness, signedlanguage language, signedvariety variety, text message, number outcome` |
| `CharacterSignsDirect` | Signer addressing a particular target. | `character signer, perceivable target, signedlanguage language, signedvariety variety, text message, number outcome` |
| `CharacterSignsDirectTarget` | Addressee of directed signing. | `character signer, perceivable target, signedlanguage language, signedvariety variety, text message, number outcome` |
| `CharacterSignsDirectWitness` | Visible witness to directed signing. | `character signer, perceivable target, perceivable witness, signedlanguage language, signedvariety variety, text message, number outcome` |
| `CharacterSocialWitness` | Witness to a social that did not target them. | `character ch, text social, perceivable collection targets, exit exit, perceivable witness` |
| `CharacterSocialTarget` | Target of a social. The exit argument can be empty. | `character socialite, text social, perceivable target, exit exit` |
| `CharacterAlertHeard` | Character reached by an alert, with its origin, direction and range. | `character alerter, perceivable witness, location origin, text direction, number range, text emote` |
| `NoiseEmitted` | Origin room when a non-silent noise is emitted. | `location origin, perceivable source, number volume, text type, text echo` |
| `CharacterNoiseReceived` | Character reached by a structured noise. Reception alone does not establish a successful hearing check. | `character listener, location origin, perceivable source, number volume, number proximity, text type, text direction, text echo` |

### Combat and targeting

Joining combat, selecting a target, resolving an attack, escaping through an exit and ending the combat are distinct moments. For a reaction to a surviving target after an ordinary melee or natural attack, inspect the success flag. For a room announcement when the encounter ends, install the room event once. [Combat and arenas](Combat_and_Arenas_Builder_Guide.md)

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `EngageInCombat` | Aggressor engaging a target. | `character aggressor, perceiver target` |
| `EngagedInCombat` | Target being engaged. | `character aggressor, perceiver target` |
| `EngagedInCombatWitness` | Witness to an engagement. | `character aggressor, perceiver target, perceivable witness` |
| `TargettedInCombat` | Target selected by the aggressor. | `character aggressor, perceiver target` |
| `NoLongerTargettedInCombat` | Former target when the aggressor changes or clears targets. | `character aggressor, perceiver target, perceiver newtarget` |
| `JoinCombat` | Combatant joining a fight. | `character person` |
| `LeaveCombat` | Combatant leaving a fight. | `character person` |
| `NoNaturalTargets` | Combatant attempting to act without a natural target. | `character person` |
| `NoLongerEngagedInMelee` | Combatant leaving melee range. | `character person` |
| `SparInvitation` | Recipient of a spar invitation. | `character inviter, character invitee` |
| `TruceOffered` | Opponent targeting the person offering a truce. At delivery the first argument is the notified opponent, the second is the person offering. | `character trucer, character target` |
| `TargetIncapacitated` | Combatant whose target is incapacitated. | `character attacker, character target` |
| `TargetSlain` | Each combatant targeting the character who died. The first argument alone does not establish who struck the killing blow. | `character killer, character victim` |
| `FireGunEmpty` | Character trying to fire an empty gun. | `character person, character target, item gun` |
| `ReadyGunEmpty` | Character trying to ready an empty gun. | `character person, item gun` |
| `LostAim` | Shooter losing an aim target. | `character shooter, perceiver target, item weapon` |
| `CharacterCombatAttackResolved` | Attacker after an ordinary melee or natural attack resolves with a surviving target, including a miss. | `character attacker, character target, boolean successful` |
| `CharacterEscapedCombat` | Escaping character after a combat flee actually traverses an exit. The collection can include bystanders left in the origin. | `character actor, location origin, character collection leftbehind` |
| `CombatEndedHere` | Location notified when a combat ends there. | `location location` |

### Damage, incapacity and death

A damage event supplies the harmed object and, where available, the weapon and aggressor. A bleed tick instead reports litres lost. Incapacity and death are separate transitions. A witness reaction may run on several recipients, so keep a personal consequence on the victim's own event. [Health system](Health_System_Builder_Guide.md)

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `ItemDamaged` | Damaged item. | `item item, item weapon, character aggressor` |
| `ItemDamagedWitness` | Witness to damage to an item. | `item item, item weapon, character aggressor, perceivable witness` |
| `CharacterDamaged` | Injured character. | `character character, item weapon, character aggressor` |
| `CharacterDamagedWitness` | Witness to injury. | `character character, item weapon, character aggressor, perceivable witness` |
| `BleedTick` | Bleeding character during a tick that reports blood loss. | `character person, number litres` |
| `WitnessBleedTick` | Witness to the reported blood loss. | `character person, number litres, perceivable witness` |
| `CharacterIncapacitated` | Character becoming incapacitated. | `character victim` |
| `CharacterIncapacitatedWitness` | Witness to incapacity. | `character victim, perceiver witness` |
| `CharacterDies` | Character who died. | `character victim` |
| `CharacterDiesWitness` | Witness to the death. | `character victim, perceiver witness` |

### Eating, swallowing and needs

Eating can take multiple bites. Check the remaining bites if a consequence should happen only as the food is finished. Swallowing an item has a separate event family. The hunger and thirst events mark entry into a named state. They let an NPC ask for water once on becoming thirsty without polling every minute.

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `CharacterEat` | Character taking bites of food. | `character character, item food, number bites, number remaining` |
| `CharacterEatWitness` | Witness to eating. | `character character, perceivable witness, item food, number bites, number remaining` |
| `ItemEaten` | Food being eaten. | `character character, item food, number bites, number remaining` |
| `CharacterSwallow` | Character swallowing the item. | `character character, item swallowed` |
| `CharacterSwallowWitness` | Witness to swallowing. | `character character, item swallowed, perceivable witness` |
| `ItemSwallowed` | Swallowed item. | `character character, item swallowed` |
| `CharacterHungry` | Character entering the hungry state. | `character character, location location` |
| `CharacterInRoomHungry` | Local witness to the character becoming hungry. | `character character, location location, perceivable witness` |
| `CharacterStarving` | Character entering the starving state. | `character character, location location` |
| `CharacterInRoomStarving` | Local witness to starvation onset. | `character character, location location, perceivable witness` |
| `CharacterThirsty` | Character entering the thirsty state. | `character character, location location` |
| `CharacterInRoomThirsty` | Local witness to thirst onset. | `character character, location location, perceivable witness` |
| `CharacterParched` | Character entering the parched state. | `character character, location location` |
| `CharacterInRoomParched` | Local witness to the character becoming parched. | `character character, location location, perceivable witness` |

### Commerce and law

Shop purchases expose the actual items sold. Haggling reports the negotiation independently of a later purchase. A restock request goes to on-duty employees in turn and stops at the first handler that claims it. Installing an ordinary notification hook there can therefore affect which employee gets the work. For crimes, put personal consequences on the victim and witness reactions on eligible witnesses.

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `BuyItemInShop` | Buyer completing a shop purchase. | `character buyer, shop shop, merchandise merchandise, item collection actualitems` |
| `WitnessBuyItemInShop` | Witness to a shop purchase. | `character buyer, perceiver witness, shop shop, merchandise merchandise, item collection actualitems` |
| `HaggleResult` | Customer after a completed price negotiation. The issuer can be empty for skill-based negotiation. | `character customer, shop shop, text scope, number outcome, number saleadjustment, number buyadjustment, character issuer` |
| `WitnessHaggleResult` | Local witness to a negotiation result. | `character customer, perceivable witness, shop shop, text scope, number outcome, number saleadjustment, number buyadjustment, character issuer` |
| `ItemRequiresRestocking` | On-duty employee offered a merchandise restocking request. | `character employee, shop shop, merchandise merchandise, number quantity` |
| `WitnessedCrime` | Character witnessing a crime. | `character criminal, character victim, character witness, crime crime` |
| `VictimOfCrime` | Character victim of the crime. | `character criminal, character victim, crime crime` |

### Offerings, magic, telephones and traps

An offering focus receives solid, burned and liquid offering events. A telephone can react to in-call keypad digits. A trap can react to an addressed automation signal, while the trap creator can receive a separate notification after prey is caught. These events let builders add local behaviour alongside the native systems. [Automation systems](Automation_Systems_Builder_Guide.md)

| Event | Recipient and timing | Prog arguments in order |
| --- | --- | --- |
| `OfferingReceived` | Offering focus receiving a solid offering. | `item focus, character actor, item offering` |
| `OfferingReceivedWitness` | Witness to the focus receiving an offering. | `item focus, character actor, item offering, perceivable witness` |
| `OfferingBurned` | Offering focus when an offering is burned. | `item focus, character actor, item offering` |
| `OfferingBurnedWitness` | Witness to the burning. | `item focus, character actor, item offering, perceivable witness` |
| `LiquidOfferingReceived` | Focus receiving a liquid offering, with source vessel, mixture and amount. | `item focus, character actor, item source, liquidmixture liquid, number amount` |
| `LiquidOfferingReceivedWitness` | Witness to a liquid offering. | `item focus, character actor, item source, liquidmixture liquid, number amount, perceivable witness` |
| `CharacterBeginsLandMagicGatheringWitness` | Local witness when a validated Land magic gathering action starts. Previews, refusals, foraging and other gathering methods do not trigger it. | `character actor, perceivable witness, location location, magiccapability capability, text method, number amount, text operation` |
| `TelephoneDigitsReceived` | Receiving item during a telephone call. The source phone is passed with the keypad digits. | `item source, text digits` |
| `TrapSignalReceived` | Trap owner object receiving an addressed automation signal. | `perceivable owner, number value, perceivable source` |
| `TrapCaughtPrey` | Trap creator after a restraint actually catches prey. Check that the creator can perceive the prey before acting. | `character creator, character prey, text trapid` |

## Following an interaction through the game

| Symptom | Where to look |
| --- | --- |
| The prog compiles but nothing reacts | Start with the normal player action. Check that it reached the point named by the event, then identify which object received it. Check the definition with `hook list <event>` and the installation on that particular object. A template change affects new copies. |
| The effect happens several times | Count the recipients. A witness event or a heartbeat on many NPCs can run the same prog many times. Pick a single owner for one-off payments, spawns or announcements. |
| The wrong character or item reacts | Compare the signature with `show event <event>`. Use the supplied giver, receiver, item or witness rather than searching the room by keyword. Two adjacent arguments may have the same type. |
| The new verb takes over an ordinary command | Check the recipient order and the configured word. If some input should reach another handler, make the hook conditional and return false before changing anything on that path. |
| Timing changes when an NPC goes inactive | Keep the deadline on a persistent object. Let the next active heartbeat compare it with the clock. For an immediate response to a handover, listen for the handover itself. |
| Running the prog manually gives a different result | `prog execute` supplies only the arguments you provide. It neither installs the hook nor reproduces the action that generated the event. If the prog pays, deletes or moves something, running it manually does so as well. |

## Worked examples

Both examples can be built in a running game using the commands shown. The first gives each pilot an individual licence. The second has one shared quest state no matter how many people take part.

### Give every PC a harbour command

A pilot types `harbourpass` anywhere to read their licence status. At the harbour office they can hold their personally issued credentials and type `harbourpass apply`. The harbourmaster enters the licence on that character's record. Two pilots can apply independently, and applying twice leaves the original licence in place.

Attach the `SelfCommandInput` hook to the pilot so `harbourpass` travels with them. Later the office will supply its own local help through `CommandInput`.

#### Write the licence command

Use one awake, accessible harbourmaster in an ordinary office. The application checks for the harbourmaster, so the service follows them if they move. Replace **427** with that NPC's **character ID** and **6201** with the **prototype ID** of the credentials. Issue the credentials with the pilot as their recorded owner, as in the [outfitting example](FutureProg_Builder_Guide.md#issue-a-starting-outfit). The licence itself is a Boolean register on the pilot. Another harbour service can read the same value to admit licensed pilots.

```text
register character HarbourPilotLicensed boolean
prog edit newevent SelfCommandInput HarbourPassCommand
prog set text
```

**HarbourPassCommand** · Void(Character ch, Text command, Text Collection args)

```futureprog
if (not(@ch.pc))
  return
end if
if (@args.count == 0)
  if (getregister(@ch, "HarbourPilotLicensed"))
    send(@ch, "Your name is on the harbour roll. Your pilot's licence is current.")
  else
    send(@ch, "You have no pilot's licence. Hold your credentials at the harbour office and type HARBOURPASS APPLY.")
  end if
  return
end if
if (@args.count != 1 or lowercase(collectionfirst(@args)) != "apply")
  send(@ch, "Use HARBOURPASS to read your status or HARBOURPASS APPLY to present your credentials.")
  return
end if
if (getregister(@ch, "HarbourPilotLicensed"))
  send(@ch, "You already hold a pilot's licence.")
  return
end if
if (not(@ch.isawake) or @ch.incombat)
  send(@ch, "You need a quiet moment to present your credentials.")
  return
end if
if (not(@ch.location.characters.any(c, @c.id == 427 and @c.layer == @ch.layer and @c.isawake and cansee(@c, @ch))))
  send(@ch, "Present yourself to the harbourmaster at the office.")
  return
end if
if (not(@ch.helditems.any(i, @i.proto == 6201 and isowner(@i, @ch))))
  send(@ch, "Hold the pilot's credentials issued in your own name.")
  return
end if
setregister @ch "HarbourPilotLicensed" true
send(@ch, "The harbourmaster enters your name on the roll and stamps your credentials.")
```

Submit the body, then bind and install it on one PC at the counter. The final word on the creation command is what the player types.

```text
hook create HarbourPass HarbourPassCommand SelfCommandInput harbourpass
hook category HarbourPass Harbour
hook install <pilot-keyword> HarbourPass
```

The player can now type `harbourpass`. The ordinary input hook consumes that exact verb, case-insensitively, including when the prog prints usage or refuses an application. Pick a distinctive verb. Native command abbreviations, automatic help and permission checks do not materialise for a custom command. Put eligibility in the prog and include the spelling in an in-game help entry or an office notice. Here the licence can be inspected anywhere, while applying requires the issuing NPC and the applicant's own papers.

#### Roll it out to new and existing PCs

Create **HarbourPlayerOnly** with `prog edit new HarbourPlayerOnly`, `prog set return boolean`, `prog set parameter add candidate toon` and `prog set text`.

```futureprog
return @candidate.pc
```

Then install the creation rule.

```text
hook adddefault character HarbourPass HarbourPlayerOnly
hook defaults
```

New PCs now receive the command at creation. To give the existing player population the same command, enter the first line below, read the full-load warning, then enter the second line to confirm.

```text
hook reapplydefault pcs HarbourPass
accept reapplydefault
```

A pilot who received the hook during setup keeps a single installation. Offline PCs also receive it, ready for their next login. The NPC population is outside this review. If you later restrict the filter to harbour clan members, repeat the same command to remove the verb from former members and grant it to new ones.

#### Let a native command continue

The harbour office can add a local help topic while leaving the rest of the game's help system available. From the office, create `prog edit newevent CommandInput HarbourDeskHelp`, set `prog set return boolean`, then enter this body with `prog set text`. The supplied arguments are the actor, the receiving object, the verb and the tokens after it.

```futureprog
if (@args.count != 1)
  return false
end if
if (lowercase(collectionfirst(@args)) != "pilot roll")
  return false
end if
send(@ch, "Hold your own credentials and enter HARBOURPASS APPLY. Use HARBOURPASS anywhere to check your entry.")
return true
```

```text
hook create HarbourOfficeHelp HarbourDeskHelp CommandInput help
hook conditional HarbourOfficeHelp on
hook install here HarbourOfficeHelp
```

Here `help "pilot roll"` sends the office instructions and consumes the command. `help give` falls through to normal help, with its arguments intact. Without the quotes, `pilot roll` arrives as two tokens and also falls through. Set conditional mode **before** installing a hook that shares a native verb. An ordinary input hook consumes every spelling match regardless of the prog's return value. Every payload on a conditional hook must return Boolean. A wildcard verb (`*`) in conditional mode receives the whole input line as its command parameter. Prefer an exact verb for a single custom command.

If an established pilot still receives “unknown command”, check the eligibility prog, `hook defaults`, and the completion report for the PC review.

### Build the lost-lantern quest

Nell, the quay lamplighter, has lost her brass watch lantern. One lantern is in circulation for the whole game. Whoever returns **that lantern** gets the reward. Thirty real minutes after a successful return, the lantern can appear somewhere else along Lantern Walk. Leaving it in a pack, handing it to another player or logging out with it keeps the same round open.

Use two hooks on **Nell**. A `MinuteTick` checks whether a new round is due. A `CharacterGiveItemReceiver` handles the handover when it happens. A minute tick is a periodically delivered event, so the lantern appears on the first eligible tick at or after the deadline. Comparing real UTC time avoids counting pulses or tying the wait to the game's calendar. Nell needs to be loaded and active to receive the ticks. A heartbeat hook supplies its own subscription.

#### Prepare the walking route and the reward

1. Create the named Area with `area new "Lantern Walk"`. Select it with `area edit "Lantern Walk"`, walk to each eligible quay, stair or alley, and use `area add`. Check the membership with `area show "Lantern Walk"`. Include rooms where a loose ground-level item makes sense and players can reach it. Keep Nell's office separate if finding the lantern there would spoil the search.
2. Give a takeable, non-stackable lantern prototype the unique name **LostWatchLantern**. Approve a manually loadable revision. Use a simple lantern with no storage or valuable attachments, since the hand-in consumes the item. A similar shop lantern must remain an ordinary item.
3. Use a persistent, speaking NPC who keeps a hand free for gifts. Use an existing currency called **Harbour Scrip**, or substitute the exact currency name in the receipt prog. The example pays **5 base units**. Choose an amount your currency can make exactly in coins. `givecurrency` creates the reward, so each successful round introduces that money into the economy. [Currency and reserves](Economic_Foundations_Builder_Guide.md)
4. Declare two registers on the **Area**. The values belong to this particular Lantern Walk, so replacing Nell does not reset the quest. Use a unique Area name and update both lookups if you rename it.

```text
register area LostLanternId number
register area LostLanternReturned datetime
```

| Stored state | Meaning |
| --- | --- |
| ID unset or 0, no previous return | The first lantern is due on the next tick. |
| ID greater than 0 | That exact item is out in the world. The heartbeat leaves it alone. |
| ID is -1 | A handover is being settled. Pause spawning and inspect this state if it persists. |
| ID is 0 and a return time is stored | Wait until 30 real minutes have elapsed since that handover. |

#### Spawn one lantern when the round is due

Create the prog with `prog edit newevent MinuteTick LostLanternReset` and `prog set text`.

**LostLanternReset** · Void(Character person)

```futureprog
var walk = toarea("Lantern Walk")
if (isnull(@walk))
  return
end if
var issued = getregister(@walk, "LostLanternId")
if (not(isnull(@issued)) and @issued != 0)
  return
end if
var lastreturn = getregister(@walk, "LostLanternReturned")
if (not(isnull(@lastreturn)))
  if (totalminutes(now() - @lastreturn) < 30)
    return
  end if
end if
var rooms = @walk.rooms
if (@rooms.count == 0)
  return
end if
var destination = collectionat(@rooms, random(0, @rooms.count - 1))
var lantern = loaditem("LostWatchLantern")
if (put(@lantern, @destination))
  setregister @walk "LostLanternId" @lantern.id
else
  deleteitem(@lantern)
end if
```

`loaditem` creates the object. `put` puts it in the selected room. The inclusive random roll uses zero-based room indices. An empty Area creates nothing. Once issued, the saved **number** identifies the copy even if it is no longer loaded. Scanning the Area for a lantern every minute would issue a duplicate as soon as somebody walked out carrying it.

#### Accept the issued lantern and decline everything else

Create the prog with `prog edit newevent CharacterGiveItemReceiver LostLanternReceive` and `prog set text`. The generated inputs are `giver`, `receiver` and `given`. Use those values directly. Searching Nell's inventory by the word “lantern” could select another item.

**LostLanternReceive** · Void(Character giver, Character receiver, Item given)

```futureprog
var walk = toarea("Lantern Walk")
var wanted = false
if (not(isnull(@walk)))
  var issued = getregister(@walk, "LostLanternId")
  if (not(isnull(@issued)))
    wanted = @issued == @given.id
  end if
end if
if (not(@wanted))
  force @receiver "say That isn't my watch lantern. I'll leave it here for you."
  if (not(drop(@receiver, @given, "")))
    send(@giver, "The lamplighter could not set your gift down.")
  end if
  return
end if
var reward as number
reward = 5
var scrip = tocurrency("Harbour Scrip")
if (isnull(@scrip))
  force @receiver "say The reward purse hasn't arrived. Keep the lantern for now."
  drop(@receiver, @given, "")
  return
end if
var handover = now()
setregister @walk "LostLanternId" -1
if (not(givecurrency(@scrip, @reward, @giver, true)))
  setregister @walk "LostLanternId" @given.id
  force @receiver "say I couldn't pay you. Take the lantern and try me again."
  drop(@receiver, @given, "")
  return
end if
if (deleteitem(@given))
  setregister @walk "LostLanternReturned" @handover
  setregister @walk "LostLanternId" 0
  force @receiver "say My brass lantern! I can light the quay tonight. You've earned those coins."
end if
```

Nell speaks through the ordinary `say` command. The money goes to the **giver**. With normal get rules enabled, the engine can place coins at the giver's feet if they cannot carry them. Nell pays before consuming the lantern so a failed reward can leave it available to try again. The short-lived -1 state keeps another event from starting a round during that handover. Register updates, coins and item deletion follow their own save paths. If the game stops partway through, reconcile the physical item and reward before clearing a stuck claim.

For unwanted gifts, `drop(@receiver, @given, "")` uses the normal drop action. Keep Nell's hands free of stackable stock. If a gift merges with a stack she already holds, the event supplies the resulting stack, with no separate argument for the donated quantity. A dedicated quest NPC avoids dropping part of her own inventory along with the refused gift.

#### Bring the quest into play

Create and categorise the hooks, then install the receiver **before** the heartbeat on the existing lamplighter.

```text
hook create NellLanternGift LostLanternReceive CharacterGiveItemReceiver
hook create NellLanternClock LostLanternReset MinuteTick
hook category NellLanternGift Harbour
hook category NellLanternClock Harbour
hook install nell NellLanternGift
hook install nell NellLanternClock
```

For a replacement Nell loaded from an NPC template, also add both hooks to that template with `npc set hook add NellLanternGift` and `npc set hook add NellLanternClock`, then submit and approve the revision. Keep one designated quest giver. A different NPC template needs neither hook. [NPC templates and revisions](NPC_Builder_Guide.md)

A finder uses the ordinary `give lantern nell` command. The finder should hear Nell's thanks and receive the coins. A second player offering a shop lantern hears her refusal and can pick it back up. Both players share the same thirty-minute wait, even if the server restarts between the return and the next round.

If the lantern fails to appear, check Nell is active, the prototype is current and the named Area contains rooms. Inspect the Area’s ID and return time with a read-only prog using `getregister`. A positive ID identifies the outstanding copy, including one carried by a logged-out player. If the item was genuinely destroyed, or a handover stopped at −1, reconcile the item and reward first. Once the old copy cannot still be redeemed, `setregister area "Lantern Walk" LostLanternId 0` reopens the round subject to the usual cooldown.
