---
slug: body-prototypes
category: Characters and bodies
summary: Build anatomy, positions and movement, then safely revise an occupied body with private change packages and item displacement policies.
---

# Body Prototype Builder Guide

See the [common builder workflow](Generic_Editable_Item_Builder_Workflows.md) for selection, closing, help discovery and persistence conventions.

The `bodyproto` command creates, inspects, and edits body prototypes in game. Body prototypes define the anatomy available to races, including bodypart roles, limbs, positions, movement speeds, and wearable sizing.

## Create or derive a prototype

Use `bodyproto create <name> size <wear-rule-id>` to create a standalone prototype. The wearable-size rule is required and can be selected from the existing rule catalogue by ID. A new standalone prototype begins with no bodyparts or limbs; add these before assigning it to a race.

Use `bodyproto create <name> size <wear-rule-id> from <parent>` to create a prototype that inherits anatomy from another prototype. `bodyproto clone <source> as <new-name>` is shorthand for a derived prototype using the source's wearable-size rule. Inherited parts retain their original IDs and remain owned by their original prototype. `bodyproto set parent none` removes inheritance when no instantiated body in the affected descendant tree would be changed.

## Build a standalone anatomy

Use `bodyproto part add <template-part> <new-name>` while editing the destination prototype to create an owned part using an existing part as a template. The copy has its own ID and retains the template's settings and functional type. A wrist copied from a joint behaves as a joint, and a wing copied from a wing can contribute to flight once its limb is set up. The copy starts without count-as, upstream, internal-organ, bone-coverage, or limb references. Rebuild those relationships against the destination anatomy using `bodypart edit <body> <part>` and the part's normal building commands.

Every bodypart belongs to one prototype. The `bodyproto set part role <part> core|male|female|extra` command changes role membership only for parts owned by the body being edited. `bodyproto set part remove <part>` can exclude an inherited part from this prototype; `restore` removes that exclusion. To change an inherited part's definition, edit it on its owner. The command refuses structural changes when a race or instantiated body references the edited prototype or one of its descendants. The existing `bodypart` builder also refuses cloning or structural part edits in an affected tree; names affect which parts replace inherited parts, and shapes determine where clothing can attach, so both are protected. Descriptions and scalar tuning remain editable.

Create limbs after their external parts with:

```text
bodyproto set limb add <name> type <limb-type> root <part> parts <id,id,...> [spine <id,id,...>] [damage <multiplier>] [pain <multiplier>]
```

The root and every listed limb member must be external parts in the edited prototype's anatomy; inherited parts retain their source IDs. The root is included automatically. Spinal references are separate internal spine parts in that anatomy. Limb types are `Arm`, `Leg`, `Appendage`, `Head`, `Wing`, `Torso`, and `Genitals`. Part IDs are shown by `bodyproto show` and `bodypart show`. In-progress anatomy can be inspected before its limbs are complete.

### Placing organs and bones

On an unused prototype with an owned chest and heart, select the heart with `bodypart edit <body> heart`. Use `bodypart set inside chest 25%` to set its hit chance there, then `bodypart set primary chest` to make that its primary location. A lung can also have the chest as its primary location. Each organ and each bone has its own primary location. When moving a primary, add the new location first, select it as primary, then use `bodypart set removeinside <old-location>` if that secondary location should also disappear.

## Positions, movement, and sizing

To outfit a body, use its part names when a garment needs a particular side and its shapes when several locations are interchangeable. A left-wrist bracer and a ring for any finger illustrate both choices. [Clothing, armour and wear profiles](Clothing_Armour_and_Wear_Profiles_Builder_Guide.md)

For paired wings, give the left and right wing their own limbs. The flight check counts distinct functional limbs that have a usable wing part. Two wing parts on the same limb contribute one working wing. A wing can attach upstream to the torso while belonging to its own wing limb.

When a part has no explicit limb membership, its upstream connections can place it on an existing limb. For example, a child prototype's extra finger can belong to the inherited arm while its parent keeps its ordinary hand. An explicit wing limb lets the courier use that wing independently of the torso. Changing an upstream attachment preserves explicit limb assignments.

`bodyproto set position add|remove <position>` controls valid position states; at least one position must remain. Add movement with:

```text
bodyproto set speed add <position> <alias> <rate> <stamina-rate> <1st-person-verb> <3rd-person-verb> <participle>
bodyproto set speed edit <speed-id> <alias> <rate> <stamina-rate> <1st-person-verb> <3rd-person-verb> <participle>
```

Add at least one speed for each position the body should use for movement. Speeds load in ascending database ID order, so the first speed for a position is the deterministic default; a separate default selection is not stored. Editing preserves the speed ID and inherited speeds must be edited on their owner. `bodyproto set wearSize <rule-id>` changes the selected wearable-size rule. The rule must already exist. `bodyproto set smashing <part>` selects the default external bodypart for unarmed door smashing.

## Editing and validation

`race set body` selects the template for new bodies of that race. Existing residents and saved alternate forms keep their own prototype IDs. Accepting the change recalculates loaded characters of that race and its descendants. Plan a new people's anatomy before assigning their race to it.

`bodyproto list`, `show`, `edit`, and `close` follow the usual builder pattern. While editing, `bodyproto edit` shows the current prototype and `bodyproto set` changes its parent, tracking/consider text, singular/plural wielder and leg labels, standing-leg and flying-wing thresholds, default smashing part, wearable-size rule, part roles/exclusions, positions, speeds, and limbs. `bodyproto show` reuses the prototype's detailed runtime display.

Parent changes reject self-inheritance and cycles. Part-role changes check the owner. Limb creation checks the membership and type of roots, members and spinal parts. Once a race or saved body uses this prototype or a descendant, use an anatomy package for structural changes, movement thresholds, speed edits and wearable-size rules.

## Revising an occupied body

A package gives one builder a private workspace. It persists when you log out. Players continue using the published anatomy while you edit, close, or reopen it. Use `bodypackage diff` for draft values. `bodyproto show` and `bodypart show` describe the published world. One package can include edits to several owning prototypes. Changes to an inherited definition can reach all of its owner's descendants.

### Move a courier's wrist without losing the post bag

The courier people have a left wrist attached to the upper arm. You want the forearm to sit between them. There are already couriers holding bags and wearing wrist guards. One has a wound on the wrist. Keep the existing wrist and change its attachment so that equipment and wounds can continue to refer to the same part ID.

Find the owning prototype and confirm the wrist and forearm names with `bodyproto show Courier`. In this example their builder names are `lwrist` and `lforearm`.

```text
bodypackage new "Courier wrist attachment"
bodypart edit Courier lwrist
bodypart set upstream none
bodypackage diff
bodypart set upstream lforearm
bodypackage diff
bodypackage validate
bodypackage impact
```

The first difference shows the temporary detachment. The second shows one change from the published attachment to the forearm. Nobody experiences the intermediate step. The impact report arrives asynchronously and checks saved bodies, including characters who are offline. Review any reported body, injury or item before proceeding. Use `bodypackage impact 2` to read the next page of a longer report. A wrist moved below an already-severed forearm needs different treatment from the same edit on an intact arm.

If the courier prototype has no forearm yet, create it in the same draft. Suppose the courier is prototype 14, part 310 is a suitable core external forearm template, and the existing upper arm is named `lupperarm`. Run `bodypackage add 14 part 310 lforearm upstream lupperarm`. If the command returns draft ID `-1`, select the existing wrist and run `bodypart set upstream -1`. The upper arm, new forearm and original wrist will take their final arrangement together. The wrist keeps its saved ID.

When the completed edit passes and the impact is acceptable, submit it with `bodypackage submit`. A high administrator opens its numerical ID from `bodypackage list`, checks the submitted difference and impact, then queues it.

```text
bodypackage edit 27
bodypackage diff
bodypackage impact
bodypackage approve
bodypackage queue
```

Use the ID returned by your game in place of 27. Queuing schedules the next server startup. At that startup the engine checks the current world again. `bodypackage status` then shows **Applied** or **Blocked** and the result. An ordinary compatible edit keeps item IDs, owners, wounds and surviving part IDs. `bodypackage unqueue` withdraws a queued revision before startup. To change a submitted or blocked revision, the author uses `bodypackage reopen`. If another builder has changed its published baseline, inspect the difference and use `bodypackage rebase`. Undo and restage a field if its own published value has changed. Startup processes packages in ID order. If two packages edit the same anatomy, the first can change the baseline of the second. Review the blocked package against the now-published anatomy before queueing it again.

### Decide what happens to equipment that loses its location

Suppose a courier subspecies inherits a ceremonial spur. A brass ring has a direct wear profile that **requires** the spur. The city retires the spur from this subspecies. Select the subspecies with `bodyproto edit`, then use `bodyproto set part remove <spur-id>` in a **new** package. This excludes the inherited part for that branch of the family. An owned part uses the `extra` role instead. Run `bodypackage impact` with the default policy first. It identifies equipment the proposed anatomy would displace.

| Policy | What the builder is choosing |
| --- | --- |
| `block` | Keep the published anatomy when a worn item would lose its required location. A player may remove or move the item before the next review. |
| `inventory` | Keep the item on that body and clear its worn or wielded assignment. Existing inventory has priority. On the next body load, the ordinary pickup rules try to hold it. If the body cannot hold it, the ordinary load-time fallback places it at the character's location. |
| `drop` | Place the affected item in the room and layer occupied by the affected body. An independently located character instance can be in a different room from the character's primary body. Check the reported destination for an offline or dormant form. The item keeps its legal owner. |
| `delete` | Permanently remove a positively identified displaced item. Contents or other dependent records can block deletion. Choose this policy only when losing those particular items is intended. |

For the brass ring, choose `bodypackage policy inventory`. Check the impact, submit, then run **impact again on the submitted revision**. Wait for the report before approving. The high administrator queues it with `bodypackage queue force inventory`. Substitute `drop` or `delete` in both commands to select one of those outcomes. If the affected items or their destinations change after review, startup blocks the revision for another review. An item policy does not authorise erasing a wound, an implant or a saved amputation. A report that cannot establish safe handling names the blocker. After a successful startup, use `bodypackage receipt` to see which item IDs were moved or deleted, their former bodies and any destination rooms and layers. Use `bodypackage receipt 2` for the next page.

A held item has a saved body assignment, but the database does not record which hand holds it. If the change takes away a hand, the inventory policy can retry the affected body's held or wielded items and lists them by ID. Drop and delete require the engine to identify which item actually loses its slot. For example, removing one of two hands does not tell the engine which hand held a lantern. Have the courier put the lantern away before review if the intended outcome requires that distinction.

You can also replace one wear location with another in the same package. Suppose a glove requires two locations of a particular shape. Add a core external part of that shape and retire one old location. The preview evaluates the final number of usable locations on each body, including saved amputations. A ring requiring the exact old part calls for a separate equipment decision.

### A sclorpian's yargle, including offline residents

Every sclorpian using the same prototype shares its published definition. A saved body remembers which prototype it uses and which items and injuries belong to it. There is no anatomy version to catch up on at login. A private draft can sit for weeks while everyone plays with the published yargle.

Suppose the yargle can wield an item and should become a wear location. Open a new package. Use the owning prototype and part IDs from your world in these commands. Here they are 24 and 396.

```text
bodypackage set 24 396 part-type Wear
bodypackage diff
bodypackage impact
```

Leave the policy on **block**. One resident has a blade drawn and another is empty-handed. The saved inventory link identifies the blade and its wielder. It does not list every hand involved in wielding it. The inspector conservatively reports a possible conflict, even if another hand could wield the blade. If you submit, approve and queue the package with that conflict outstanding, the next startup records **Blocked**. Both residents still have the wielding yargle, including anyone who was offline for the entire change. Stowing the blade in a sheath or leaving it in the room clears this particular conflict. If the yargle also loses its ability to hold items, check the preview for loose items still in hand. The author must reopen and resubmit the blocked package, and a reviewer must approve and queue it again. A successful startup publishes the wear location for both residents together. Ordinary logins do not scan the package history.

**If the seeder proposes a change.** On an established world the installer can report a package number for a change to shared anatomy. The affected transaction has rolled back. A high administrator can use `bodypackage edit <id>`, `bodypackage diff`, then `bodypackage adopt` to take responsibility for a private draft. Review, submit and queue it in the usual way. After it applies, rerun the installer to finish that installation step. If a builder already has a yargle draft, it remains separate. Publishing either package first can invalidate the other's baseline. Review that conflict before queueing again. When the installer reports a structural change it cannot represent, the report identifies the change for a builder to resolve.

### Editing other anatomy in a package

Use `bodypackage fields` for the field names and arguments. `bodypackage set <body-id> <target-id> <field> <value>` edits the selected package. Use target 0 for prototype settings, positions and speeds. For example, `bodypackage set 14 0 minimum-wings-to-fly 2` changes the flight threshold on prototype 14. The ordinary `bodyproto set wings 2` does the same thing with that prototype selected. To undo one entry, use `bodypackage undo <body-id> <target-id> <field>`. To leave the package available for later, use `bodypackage close`.

Internal locations, bone protection and limb membership identify both ends of the relationship. For example, on body 14, `bodypackage set 14 310 internal-location:325 30|true|chest` makes external part 310 the primary host for internal part 325, with a hit chance of 30 percent and proximity group `chest`. If the organ already has a primary host, set that host's entry to non-primary in the same draft. Omit the value to remove the relationship completely. `bodypackage validate` checks the finished set of edits together.

To add parts, limbs or speeds, use `bodypackage add` or the corresponding `bodyproto part add`, `bodyproto set limb add` and `bodyproto set speed add` forms inside a draft. A new definition receives a **negative ID scoped to the package**. You can use a new part as another new part's attachment or as the root of a new limb in the same package. Use `bodypackage revise <body-id> <negative-id> part|limb|speed <definition>` to change it while preserving links from other draft definitions. Its permanent ID is allocated when the package applies. Use `upstream <part>` on a new external part or `host <part>` on a new organ or bone.

Prototype reparenting and changing a part's count-as identity can change the meaning of many existing references. These operations have no package setter. The ordinary in-use guard applies. To introduce a different lineage, build a separate prototype and use the race default for future bodies.
