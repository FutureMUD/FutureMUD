---
slug: traps-and-interactive-fixtures
category: World building
summary: Build portable traps, room fixtures and magical wards. Follow a hunter through deployment and recovery, script a trapped gallery display, and reset a fixture when the area is ready.
---

# Traps and interactive fixtures

A trap template defines what can set a trap off and what happens when it fires. A deployed trap is one instance of that template attached to an **anchor**. For a hunter's bear trap the anchor can be the piece of equipment the hunter carried into the woods. For a gallery display it can be the pedestal that stays in the gallery while someone carries the exhibit away.

Use a trap when discovery, avoidance, disarming, charges or recovery matter. Use an ordinary hook or automation when the fixture should simply respond to an action every time. A museum can use both. The hook tells you *which exhibit was removed from which display*. The trap remembers whether the display can still activate.

## What builders choose

| Choice | What it controls |
| --- | --- |
| Domain | **Mechanical** supports player installation with tagged items, plus preassembled fixtures deployed by a prog or staff. **Magical** supports wards placed by spells and prepared spells as payloads. **Natural** supports hazards placed by an NPC's Natural Trap AI or a prog. |
| Anchor | A room suits room entry. A specific exit side suits movement *from that side*. An item suits opening or approaching a particular object. Proximity requires a spatial anchor such as an item. For a closed container or a shared installed door, the `closeditem` setting binds to the item itself. |
| Trigger | `RoomEntry` responds to arrival, `ExitTraversal` to the start of movement, `Openable` to opening the item, and `Proximity` to crossing into the configured band. `Junked` responds to confirmed junking. `Signal` listens to a compatible signal source. `Manual` lets a prog decide when to fire. Multiple triggers are alternatives. |
| Payload | Payloads run in list order and can have individual delays. Use `Restraint` to hold a character, `CastSpell` for a prepared spell, `EmitSignal` for automation, `GasCloud` or `LiquidDischarge` for substances, or `ExecuteProg` for a scripted consequence. Damage and detonation payloads are also available. Select the triggering character for a personal effect. A cloud is anchored in the world. |
| Counterplay | Set spotting and avoidance difficulties on the trigger. Choose a disarm policy: Safe, Risky (failure can fire the trap), Impossible or Dispellable. A knowledge prog controls who knows how to **lay** the template. Knowing where a particular installed trap is hidden is a separate piece of character knowledge. |
| Lifetime | Charges count activations. Cooldown is the wait between activations while charges remain. Choose an indefinite lifetime, a fixed expiry, or an unstable expiry that fires the trap. A spent one-charge trap needs recovery or replacement. |

Use `traptemplate list` and `traptemplate show <id>` to find an existing design. To build one, start with `traptemplate edit new`, then `traptemplate set name <name>` and `traptemplate set domain <domain>`. Add a trigger and at least one payload. Inspect their options with `traptemplate set trigger 1` and `traptemplate set payload 1`. Set a named option with `traptemplate set payload 1 parameter <name> <value>`. After `traptemplate set validate`, use `traptemplate edit submit <comment>` and the usual review and acceptance workflow. Installed traps keep their original revision. [Revision and review commands](Generic_Editable_Item_Builder_Workflows.md)

For player-laid mechanical traps, use `traptemplate set component add both "<tag>" <recovery-percent>` for one mechanism doing both jobs, or add separate trigger and payload requirements. Put the corresponding tags on the **item prototypes** you supply through shops, crafts or world placement. Tags identify eligible gear. The installed parts are actual item instances whose quality influences performance and recovery. [Item authoring](Item_Authoring_Guidelines.md)

Players can use `trap types` to see designs they know, `traps` for known local installations, `trap inspect <target>` for one installation and `trap pointout <person> <target>` to share a discovery. Staff can use `trap debug <target>` to distinguish a missing installation from one that is armed, cooling down or spent. Forced staff activation bypasses normal trigger checks. Use an ordinary character when you want to observe what walking past the fixture feels like.

## 1. A hunter carries a bear trap into the woods

Start with the seeded **Bear Trap** template. Its trigger is Proximity. Its two payloads apply damage and a 30-second restraint. The same physical part fulfils both requirements. Give the outfitter's portable, holdable trap item the **Bear Trap Mechanism** tag and a keyword such as `beartrap`. Stock the item at the outfitter. The trap seeder supplies the template and the tag; builders choose what item the outfitter sells. Check the jurisdiction covering the woods as well: laying a trap can be a BoobyTrapping offence under local law.

The restraint lasts 30 seconds at standard quality. A higher- or lower-quality mechanism changes that duration. The hunter buys the item, travels to the woodland room and takes the mechanism out of their pack. With it in hand, the hunter uses these commands.

```text
trap types
trap lay "Bear Trap" on beartrap using beartrap
trap inspect beartrap
```

The first `beartrap` names the item to which the trap is attached. The second selects the part to install. They deliberately refer to the same item. Let the timed setup finish. The engine places that item in the room and reserves it for the trap. An animal approaching the anchor can cross the trigger's proximity threshold. Simply entering a large room does not guarantee that it approaches closely enough. The stock design can affect characters as well as animals. Use a trigger filter if only certain NPCs should be eligible.

## 2. The hunter returns to the trap

| What happened in the hunter's absence? | What the hunter does |
| --- | --- |
| Nothing approached, the activation chance failed, or a character successfully avoided the known trap | It is still armed. Leave it working, or use `trap disarm beartrap`, wait for success, then `trap recover beartrap` to pack it up. The stock template has risky disarming. |
| The trap fired and the quarry is still held | The charge is already spent. A caught character can use `trap struggle` and the restraint also has its own duration. Handle the quarry and recover the equipment as separate actions. Recovering the gear does not put an animal in the hunter's inventory. |
| The mechanism fired, but the hunter finds it empty | A quarry that escaped or outlasted the restraint leaves a spent trap. Use `trap recover beartrap` here too. An empty site alone does not tell the hunter whether the trap fired. Inspect its state. |

After successful dismantling, surviving parts are at the installation site. Pick up the recovered item and repeat the original `trap lay` command, here or in another room. Safe dismantling of a disarmed trap returns its surviving parts. Spent recovery rolls once for each distinct part. The seeded mechanism has an **80% base recovery chance**, modified by quality. If it breaks, the hunter needs another mechanism. The stock trigger does not roll a separate “sprung empty” result when a character successfully avoids it.

For a game that also wants the mechanism to spring **without ever catching anyone**, a woodland event prog can find this hunter's installed item, look up `trapat(@mechanism)`, verify its template and armed state, then call `triggertrap(@installation)` without a character argument. For example, a storm event could occasionally disturb an exposed mechanism. Its one charge is spent, but neither of the stock character-targeted payloads has a recipient. The hunter uses the same recovery command the next morning.

## 3. Taking an exhibit from a pedestal

Build a gallery pedestal as a stationary container holding a removable silver mask. In this example, taking the mask closes and locks the gallery's game doors and starts a short-lived cloud of coloured stage fog. Returning the mask and admitting the next group are separate decisions.

1. Give the gallery doors working in-game close and lock controls. Use the door and lock signal sinks described in the automation guide. Configure a close response before the lock response. Give the gallery a separate release control for its curator. [Automation systems](Automation_Systems_Builder_Guide.md)
2. Create a **Mechanical** template named **Gallery Display**, toggle `traptemplate set preassembled`, add a `Manual` trigger and set one charge. Add the `EmitSignal` payloads for the gallery controls in the order they should respond. Each payload's `targetitem` takes the **installed sink item's ID**, not its prototype number. Add a final `GasCloud` payload using the ID of your game's harmless stage fog and a short duration. The result is a temporary cloud in the room. A room echo can announce its first appearance. Validate, submit and approve the design.
3. From the gallery use `trap create "Gallery Display" on pedestal`. Leave the mask free to be picked up. Install the pickup hook on the **mask**. The engine sends `ItemGottenContainer` to the object taken from a container, with the getter, object and original container as arguments.
4. Use `prog edit newevent ItemGottenContainer GalleryMaskTaken`. Give it the body below, replacing **4101** with the actual pedestal item ID and **73** with the approved template ID. Declare `register item GalleryNeedsReset boolean` for the final example. Compile the prog, then use `hook create GalleryMaskPickup GalleryMaskTaken ItemGottenContainer` and `hook install mask GalleryMaskPickup` while the mask is accessible. Place the mask on display.

```text
if (@container.id != 4101)
  return
end if
var installation = trapat(@container)
if (isnull(@installation))
  return
end if
if (@installation.templateid == 73)
  if (triggertrap(@installation, @getter))
    setregister @container "GalleryNeedsReset" true
  end if
end if
```

A mask taken out of someone's backpack also receives this event. Checking the original pedestal avoids activating the gallery from elsewhere. Keep the pedestal dedicated to this fixture because `trapat` returns the first trap on the anchor. For a loose exhibit placed in the room, use `ItemGotten` instead. That event supplies no container, so the prog must identify the gallery and look up the fixed anchor itself. [Events, hooks and scripted interactions](Events_Hooks_and_Scripted_Interactions_Builder_Guide.md)

## 4. A doorway glyph turns the traveller's hair electric violet

Create **Electric Violet** as a value for the actual hair-colour characteristic used by the intended characters. Leave it out of ordinary starting hair profiles if it is available only through magic. Build a spell called **Violet Rinse** with a finite duration and a **target** effect of type `changecharacteristic`. Select that hair-colour definition and the single Electric Violet value. A spell effect lets the traveller's underlying colour show again when the magic expires. Decide how the glyph should treat a traveller who has no applicable hair characteristic. A trigger filter can exclude them before they consume a charge. [Magic foundations](Magic_Foundations_Builder_Guide.md)

For example, with Violet Rinse selected and a characteristic named Hair Colour, enter `magic spell set effect add changecharacteristic "Hair Colour" Electric Violet`. Set its duration to a named duration expression, such as one returning 600 for ten minutes. Create a fresh trap template, name it **Violet Threshold**, and enter the following settings. Replace the spell ID with that of the ready Violet Rinse spell.

```text
traptemplate set domain magical
traptemplate set disarm dispellable
traptemplate set trigger add ExitTraversal
traptemplate set payload add CastSpell
traptemplate set payload 1 target Triggerer
traptemplate set payload 1 parameter spell <Violet Rinse spell ID>
traptemplate set validate
```

Approve the template. From the corridor, a builder can use `trap create "Violet Threshold" on north` if north leads through the doorway. For a player-created ward, give the school a placement spell with an exit trigger and the `createtrap` effect referencing **Violet Threshold**. There are two spells in that version: one places the glyph and Violet Rinse supplies the effect when the traveller starts crossing. The engine uses the recorded creator as caster for the payload, so use a creator the game can resolve when the glyph fires. The far side is a separate binding. A traveller coming back through the doorway only encounters a second glyph if someone placed one on that side too.

## 5. Resetting the gallery when it is ready for visitors

The trap system has a cooldown and a staff `trap reset` command for installations with charges left. Neither replenishes a spent one-charge display. There is also no built-in zone-reset event to subscribe to. A game with a scripted area reset can call a fixture prog from that script. For a gallery with regular opening hours, call the same prog from the scheduler.

For example, let the gallery reset at opening time **only if the display fired, the mask is back on its pedestal, and the gallery is empty**. The pickup hook above sets the pending flag only after successful activation. The curator returns the original mask and releases the doors before reopening. The reset restores the display's trap; it need not create a duplicate mask, move characters or operate the doors.

Create a dynamic, no-argument Void prog called `ResetGalleryDisplay`. Substitute the pedestal and mask **instance IDs** and the Gallery Display **template ID** in this body. A single-use preassembled fixture with immediate payloads has no physical parts to recover. Its spent installation is cleaned up by the engine.

```text
var stand = getexistingitem(4101)
var mask = getexistingitem(4102)
if (isnull(@stand) or isnull(@mask))
  return
end if
if (not(getregister(@stand, "GalleryNeedsReset")))
  return
end if
if (isnull(@stand.location) or isnull(@mask.container))
  return
end if
if (@mask.container.id != @stand.id or @stand.location.characters.count > 0)
  return
end if
if (not(isnull(trapat(@stand))))
  return
end if
var replacement = createtrap(@stand, 73, null("character"))
if (not(isnull(@replacement)))
  setregister @stand "GalleryNeedsReset" false
end if
```

A creatorless installation works here because the display uses signals and a cloud. A `CastSpell` payload needs a caster. To run at 9 am daily on a calendar using January and UTC, use `schedule add ResetGalleryDisplay "every 1 day" 1/january/2026 09:00:00 UTC`, substituting your world's reference date and timezone. If the room is occupied at nine, the flag remains set for the next call. If the intended rule is “as soon as the last visitor leaves after opening time,” call the same conditional reset from the area's departure logic as well. [Prog scheduling](Events_Hooks_and_Scripted_Interactions_Builder_Guide.md)
