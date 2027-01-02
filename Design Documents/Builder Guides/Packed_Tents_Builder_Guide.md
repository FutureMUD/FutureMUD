---
slug: packed-tents
category: Items
summary: Give travellers a kit they can pitch, sleep in and pack away. Set campsite and logout rules, and test what happens when someone else packs the tent.
---

# Pitching and packing tents

A traveller holds a rolled kit and types `set up tent`. A pitched tent appears with an entrance to a private room. When the last traveller has left and taken their belongings, `pack up tent` leaves one kit on the ground.

This example combines two item prototypes, a **Dwelling** component, one room template and two [conditional command hooks](Events_Hooks_and_Scripted_Interactions_Builder_Guide.md). The two commands become available to characters who receive the hooks. Component editing requires Admin access, item editing requires Junior Admin or higher, and hook administration requires Senior Admin access. Arrange for review of the room package, component and item revisions.

## Choose where people can camp

Use ordinary single-layer outdoor rooms as campsites. The example permits one tent per site. Anyone with the hooks who can see and reach the empty tent can pack it. Each swap makes a fresh item. Use plain, non-stackable items without contents, custom markings or condition that needs to carry over. For valuable kits, decide who can pack them and how to preserve their state before offering them to players.

In a working overlay package, make a disconnected, permanent [template room](Room_Building_Builder_Guide.md) with `room new`. Give it a name and description, ground-level terrain, light and breathable air. Set the terrain before `room set type indoors`. Check the existing logout flag before using the `room set safequit` toggle. Approve the package. Keep the template isolated because a dwelling built this way copies connected, non-temporary rooms up to ten exits away.

**Logout is a room rule.** With `SafeQuit` enabled, ordinary `quit` can work inside while the campsite outside still forbids it. Ordinary logout restrictions still apply. A character who quits inside returns there if the tent stays up. An offline player leaves no reservation. If someone packs the tent, the character returns to the original campsite, even if the kit has moved. A bedroll left inside still blocks packing.

## Build the two items

Replace `100` with the template room ID. Check that `comp edit` reports exactly one room before submitting. The door size limits who fits through the opening. It imposes no limit on how many people sleep inside. Leave the entrance doorless.

```text
comp edit new dwelling
comp set name CanvasTent
comp set desc A pitched canvas tent with a single sheltered room.
comp set entry 100
comp set keyword tent
comp set entrancedesc the tent
comp set door none
comp edit
comp edit submit
```

Follow the [item authoring guide](Item_Authoring_Guidelines.md) to approve the component and build two separate prototypes.

| Item | Components and checks |
| --- | --- |
| A rolled tent kit | Include **Holdable** and the word `kit` in its short description. Leave Dwelling off the kit. |
| A pitched canvas tent | Add **CanvasTent**. Remove any automatic **Holdable** with `item set remove <holdable-component-id>`. Confirm that `get tent` and `drag tent` both fail. |

Approve both item revisions. The packed kit travels in inventory. The pitched item must stay on the ground at its entrance.

## Add the two commands

Use `prog edit newevent SelfCommandInput SetUpTent`, `prog set return boolean` and `prog set text`. Submit the body with `@` on a line by itself. Repeat with `PackUpTent`. Keep the generated `ch`, `command` and `args` parameters, leave both progs non-static and check each with `prog show <name>`. Replace the example site IDs **101** and **102**, pitched item prototype **201** and packed kit prototype **202** consistently. Use the actual enter and leave verbs of your world's `DefaultNonCardinalExitForDwellings` template.

**SetUpTent**

```futureprog
if (@args.count != 2)
 return false
end if
if (lowercase(collectionfirst(@args)) != "up" or lowercase(collectionlast(@args)) != "tent")
 return false
end if
if (not(@ch.isawake) or @ch.incombat or not(@ch.canmove))
 send(@ch, "You cannot do that right now.")
 return true
end if
if (@ch.location.id != 101 and @ch.location.id != 102)
 send(@ch, "This is not a campsite.")
 return true
end if
if (@ch.location.exits.any(e, @e.keyword == "tent") or @ch.location.items.any(i, @i.proto == 201))
 send(@ch, "There is already a tent here.")
 return true
end if
var kits = @ch.helditems.where(i, @i.proto == 202)
if (@kits.count != 1)
 send(@ch, "Hold one packed tent kit.")
 return true
end if
var kit = collectionfirst(@kits)
var shelter = loaditem(201)
if (put(@shelter, @ch.location))
 if (deleteitem(@kit))
  send(@ch, "You pitch the tent.")
  return true
 end if
end if
deleteitem(@shelter)
send(@ch, "You cannot pitch the tent here.")
return true
```

**PackUpTent**

```futureprog
if (@args.count != 2)
 return false
end if
if (lowercase(collectionfirst(@args)) != "up" or lowercase(collectionlast(@args)) != "tent")
 return false
end if
if (not(@ch.isawake) or @ch.incombat or not(@ch.canmove))
 send(@ch, "You cannot do that right now.")
 return true
end if
if (@ch.location.id != 101 and @ch.location.id != 102)
 send(@ch, "This is not a campsite.")
 return true
end if
var tents = @ch.location.items.where(i, @i.proto == 201 and @i.layer == @ch.layer and cansee(@ch, @i))
if (@tents.count != 1)
 send(@ch, "You need a single visible tent here.")
 return true
end if
var shelter = collectionfirst(@tents)
if (not(canpackdwelling(@shelter)))
 send(@ch, "Clear the tent and its entrance first.")
 return true
end if
var kit = loaditem(202)
if (put(@kit, @ch.location))
 if (canpackdwelling(@shelter) and deleteitem(@shelter))
  send(@ch, "You pack the tent.")
  return true
 end if
end if
deleteitem(@kit)
send(@ch, "You cannot pack the tent right now.")
return true
```

Use conditional hooks so unrelated arguments continue to the ordinary command handlers. Install on one test character first. For wider rollout, use the [default character hook workflow](Events_Hooks_and_Scripted_Interactions_Builder_Guide.md#roll-it-out-to-new-and-existing-pcs).

```text
hook create SetUpTent SetUpTent SelfCommandInput set
hook conditional SetUpTent on
hook create PackUpTent PackUpTent SelfCommandInput pack
hook conditional PackUpTent on
hook install <character> SetUpTent
hook install <character> PackUpTent
```

## Try a night under canvas

Give a test player a bedroll and put a kit on the ground at a designated site. Use ordinary player permissions and movement speed.

```text
get kit
set up tent
enter tent
drop bedroll
rest on bedroll
sleep
```

After the usual sleep delay, use `wake`, `stand`, `get bedroll`, `leave tent`, `pack up tent` and `get kit`. Someone can stay outside to watch the approaches. A brazier outside and a lamp inside retain their own fuel, light and heat rules. The interior is a separate room, so a fire outside does not automatically warm the sleepers.

Have a second player try `pack up tent` during entry, while someone is inside and with only the bedroll left inside. Each attempt should leave the entrance in place. After a successful pack, try again and confirm there is still only one kit. Try another use of `set` to check unrelated input reaches its usual handler.

| Symptom | What to check |
| --- | --- |
| The verb goes to its usual handler | Check both hooks are installed on the character, marked conditional and bound to the exact verbs `set` and `pack`. |
| The player cannot pitch the tent | Confirm the site ID, a single kit held in hand, the two prototype IDs and the absence of another tent or exit named `tent`. |
| The tent cannot be packed | Retrieve all gear, remove any installed door and wait for travellers to finish leaving. Check for another link or a changed interior overlay. Shared world rooms cannot be packed. |
| Players cannot quit | Check the interior template's flag and normal quit restrictions. Changes to the template apply when a new tent is pitched. |
