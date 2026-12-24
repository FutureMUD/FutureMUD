---
slug: combat-equipment-attacks-and-messages
category: Combat
summary: Build a watch training staff, shield, target bow, arrows and a hound's bite. Choose ranged components, link attacks and player commands, and write combat messages for the room.
---

# Combat equipment, attacks and messages

A watch instructor calls for a drill. Her staff offers two moves. A recruit carrying a shield can try to block, and a spectator sees an exchange that reads differently depending on the outcome. Building that scene involves three decisions. **What can the combatant do? Which eligible move will they use? What will the room see?** Make those decisions separately and you can give the yard its own equipment and language while the town's service weapons continue to behave as before.

## What a builder is editing

| Record | What belongs here | Where to look |
| --- | --- | --- |
| Item prototype | The particular object the quartermaster issues. Noun, unique name, description, material, mass and approved component revisions. | `item show <id>`, `item edit` |
| Component prototype | What that object can do. A melee component refers to a weapon type. A shield refers to a shield type and a melee type. A bow has both ranged and melee types. | `comp types`, `comp typehelp bow`, `comp show <id>` |
| Combat type | Rules shared by a family of items. For melee these include attack and parry traits, reach, parry cost and legal classification. For shields they include blocking trait, bonus, stamina and armour type. | `weapontype list`, `shieldtype list`, `rwt list`, `ammunition list` |
| Attack or auxiliary action | An individual move. The move type chooses the engine behaviour. The builder supplies its name, availability, costs, checks and effects. | `weaponattack list`, `auxiliary list` |
| Character, race and combat settings | The combatant supplies anatomy, skills, equipment, physical state and preferences. Races can grant natural attacks and auxiliary actions. | `attacks`, `attacks <weapon>`, `combat show <setting>` |
| Manual command and combat message | A command lets someone request a move by name. A message supplies the words for an exchange. Either can refer to an existing move. | `manualcombat list`, `cm list` |

A builder can give two items different descriptions and the same combat component. Changing the shared combat type changes the rules used by both. An item revision records its component references, but it does not freeze a private copy of the combat type, attacks or messages. Start a different family when two sets of equipment need different rules.

The type editors for weapons, shields, ranged weapons and ammunition, and the `manualcombat` editor, require Senior Admin. Attacks, auxiliary actions, cover types, messages and item components use Admin access. The item editor starts at Junior Admin. Capture the IDs shown by the editors. Angle brackets below mark values from your world. Combat-definition edits take effect through their own editors. Component and item prototypes have a separate review step. [Item authoring and revisions](Item_Authoring_Guidelines.md)

## How a move reaches the combatant

**Melee weapons.** A weapon type supplies a repertoire. Each attack belongs to a weapon type through `weaponattack set weapon <type-id>`. Cloning a weapon type copies its attacks, which is useful for a close variant. Creating a fresh type lets you choose a smaller repertoire. Assigning an existing attack to another weapon moves it and removes its racial natural-attack associations. Clone an attack before adapting it for a different family.

**Natural attacks.** The race supplies a link between an attack, an actual external bodypart and a quality. A hound can have a bite through its teeth with empty inventory. The bodypart used by the attacker and the optional bodypart shape selected as a target are different fields. Use the race's actual anatomy when granting a move. An attack intended for a clinch will still need that situation, even on a race that possesses it. [Body prototypes](Body_Prototype_Builder_Guide.md)

**Auxiliary actions.** These give a combatant a special move with its own trait, checks and effects. Inspect a stock action such as Bash with `auxiliary show Bash`. Use `auxiliary new <name>` for a new action and `auxiliary set typehelp` to inspect its available effects. The editor exposes trait, difficulty, stamina, recovery, allowed positions, eligibility prog and effect configuration. `auxiliary natural <race-id> <action-id>` grants the action to a race. This suits a move the character brings to the encounter regardless of which particular staff they carry.

### Eligibility, selection and resolution

1. **Availability.** Inspect the equipped weapon and its attacks. `weaponattack show <id>` gives the move type and its requirements. The editor supports handedness (`any`, `1h`, `2h`, `dual`, `shield`), positions and intentions. A separately wielded shield can make a shield-required move available. A staff attack restricted to two hands needs both hands on the staff. Reach, current engagement and specialised move types can narrow the list further.
2. **Selection.** The strategy and combat settings determine which kinds of action the character considers. Within the eligible choices, attack `weight` is relative. Two otherwise equivalent eligible moves weighted 3 and 1 favour the first. This does not promise three uses in every four exchanges. An unavailable move gets no turn at either weight. Use `combat show <setting>` and `combat config help` to see the character's intentions, preferences and strategy. A requested manual move still checks its prerequisites.
3. **Resolution.** Attack difficulty, defender options, skill checks, stamina, exertion and recovery affect different stages of the exchange. On an attack, `delay` is its base recovery time and `recover` sets recovery check difficulties after success and failure. `damage`, `pain` and `stun` take **existing named trait expressions or their IDs** on a melee attack. Compare the expressions on a stock training move with those on a service move. The Training classification alone does not prevent injury. [Skills, checks and progression](Skills_Checks_and_Progression_Builder_Guide.md)
4. **Defence and armour.** An eligible defender may dodge, parry with a weapon or block with a wielded shield. `weapontype set parry` chooses a parry trait. `shieldtype set trait`, `bonus`, `stamina` and `armour` configure a shield's block and protection. If damage reaches a covered bodypart, the worn armour at that location gets its turn. A shield slung for display and a shield wielded by the recruit describe different equipment states. [Clothing, armour and wear profiles](Clothing_Armour_and_Wear_Profiles_Builder_Guide.md)

**Wrestling throws.** With a `TakedownMove` attack open, `weaponattack set standing` toggles a standing finish. Check the finish with `weaponattack show <id>`. By default both wrestlers go down. With the option enabled, the thrower stays upright on a successful check and follows the opponent down on a failed check. A wrestling contest that scores the first fall can use this distinction. Configure eligibility and damage separately.

### Player commands, progs and narration

Use `manualcombat` when players should be able to ask for a particular move. A verb can bind to one weapon or natural attack, or to one auxiliary action. A queued command still needs a usable source and a valid opponent when resolved. The move's recovery governs when the actor can act again. The command's optional cooldown governs when that verb and its aliases can be used again.

Choose a prog by the question it answers. An attack's `prog` takes attacker, item and target and returns a boolean for **eligibility**. Allow for the missing weapon on a natural attack. Its `onuse` prog fires **when the move is used**. A message prog filters **which text applies**. Set basic attack and message fields first. A drill limited to one yard may need an eligibility prog, while a line specific to a single staff attack can use the ordinary attack selector. [FutureProg for builders](FutureProg_Builder_Guide.md)

A combat message selects a move type, then can narrow by attack, verb, outcome or prog. For an auxiliary message, choose type `AuxiliaryMove` and use `cm set move <auxiliary-id>`. Applicable messages are considered in descending priority. Chance can send selection on to the next row. Keep a broadly applicable line at 100% as a fallback and give special lines a higher priority. Read `cm list &UseWeaponAttack` before choosing the number. A missing ordinary message can expose an engine error string in the room.

Write the attempt so the defence can finish the sentence or supply the next action. “The instructor brings the staff around” can be followed by a block, parry or hit. “The instructor knocks the recruit down” promises a result the attack message cannot know. The engine chooses normal or failure text according to the resolving move. A defender's successful block has its own message. Each emote is rendered for the viewer, so the attacker can see “you”, the recruit can see “you” in the target's place, and a spectator can see both names.

When the defender is target `$1` and becomes the subject of a clause, use `#1 %1|slip|slips clear`. The defender reads “you slip clear”, while other viewers read “he slips clear”, “she slips clear” or “they slip clear”. Use `&1` for an object, as in “past him”. Check both outcomes from the attacker’s and defender’s viewpoints and from the room. [Emote token reference](../Markup/Emote_System.md#engine-authored-tokens)

## Ranged equipment

First choose the kind of item the player will wield. Next choose the ranged type that component accepts. Finally choose what the game must find when the item is loaded. The ranged type owns firing and operating traits, room range, aim difficulty and loss, stamina, delays and accuracy/damage modifiers. The ammunition type owns compatible families, the specific grade, its own effect expressions and hit/miss break chances. The component supplies the item's state, such as whether it is loaded, ready or drawing power.

| Family | Builder choice | What changes in play |
| --- | --- | --- |
| Thrown | Use the thrown weapon component (`comp typehelp thrown`) on the javelin itself. Inspect both its ranged and melee roles. | The wielded item leaves the character. Its own item identity matters when it lands or lodges. |
| Sling | Use a `Sling` component, a Sling ranged type and separate Sling-compatible stones of the matching grade. | The sling stays in hand. One unit of ammunition is used and readiness belongs to the sling. |
| Bow | Use a `Bow` component, a Bow ranged type and a matching arrow. Set the melee type and the component's drawn stamina cost. | Loading and readying are separate states. The character pays the component's stamina cost every five seconds while the bow remains drawn. |
| Crossbow | Use `Crossbow` with its own ranged type and compatible bolts. Inspect its spanning requirements, tool, emplacement and repeat options. | A builder can make spanning part of the item's preparation. The chosen component settings govern whether another shot needs another ready action. |
| Blowgun | Use `Blowgun` and its matching ranged type and darts. | The component checks whether the wielder can use breath when readying. A perfectly matched dart can still be unusable by a particular NPC. The dart type supplies its effects and breakage. |
| Musket | Use `Musket` and a ranged type in the Musket family. | The component owns staged loading, historical attachment compatibility and the text for interruptions and failures. |
| Modern firearm | Choose `Gun`, `InternalMagazineGun` or `BoltAction` and a `ModernFirearm` ranged type. | The component determines what counts as a feed item and how readiness changes. The armoury table below gives stock examples. |
| Laser | Use `Laser` with a compatible `PowerPack`. Its `clip` setting identifies the pack type and `watts` sets the in-game energy cost per shot. | The pack loses charge. Issuing projectile ammunition will leave a laser without a power source. |
| Artillery | Use `ArtilleryPiece` with an Artillery ranged type and an ammunition compatibility profile. Add a compatible mount or removable chamber where the design requires one. | Crew requirements, emplacement and the piece's state belong to the installation. Give the crew a room and the matching game objects as part of the build. |

`Firearm` and `ModernFirearm` are separate ranged-type values. The modern component editor checks for **ModernFirearm** when setting `ranged`. The generic Firearm label will be refused there. The historical Musket component checks for **Musket**. Start by looking at an installed component with the behaviour you want, then inspect the type it references.

### Firearm families in the stock armoury

Use `comp list gun`, `comp list internalmagazinegun`, `comp list boltaction` and `comp list musket`. Stock names below are **component prototypes**. Use their local IDs with `comp show` and read the attached type with `rwt show <id>`. A world can issue its own museum piece or watch sidearm by attaching one of these Current components to a differently described item.

| Stock design or example component | Component and category | Feed represented in game | Cycle and available modes in the stock design |
| --- | --- | --- | --- |
| Historical musket | Musket / Musket | Dedicated musket ammunition and loading state | Historical action. The ignition-family options include matchlock, wheellock, snaphaunce, doglock, miquelet and flintlock. |
| Compact and service pistols (`Pistol_9mm_Service`) | Gun / ModernFirearm | Matching detachable magazine item | Self-loading, single |
| Revolver (`Revolver_44_Magnum`) | InternalMagazineGun / ModernFirearm | Rounds stored on the item | Self-loading in the engine's cycle model, single |
| Pump and semi-automatic shotguns (`Shotgun_12_Gauge_Pump`, `Shotgun_12_Gauge_Semiautomatic`) | InternalMagazineGun / ModernFirearm | Internal ammunition | Manual on the pump profile, self-loading on the semi-automatic profile. Both offer single fire. |
| Submachine gun, compact carbine, select-fire rifle and battle rifle (`SMG_9mm_Select_Fire`, `Rifle_556_Select_Fire`) | Gun / ModernFirearm | Each takes its configured magazine type | Self-loading, single, burst and automatic |
| Magazine-fed bolt-action rifle (`BoltAction_762_Standard`) | BoltAction / ModernFirearm | Matching detachable magazine item | Manual, single |
| Precision and anti-materiel rifles (`Rifle_762_Precision`, `Rifle_50_Anti_Materiel`) | InternalMagazineGun / ModernFirearm | Internal ammunition | Manual, single |
| Light and general-purpose machine guns (`LMG_556_Belt_Fed`, `GPMG_762_Belt_Fed`) | Gun / ModernFirearm | The compatible belt is a feed item represented by an AmmoClip component | Self-loading, single, burst and automatic |
| Underbarrel and shoulder-fired launchers (`Launcher_40mm_Underbarrel`, `Launcher_Anti_Armour_Shoulder`) | InternalMagazineGun / ModernFirearm | One compatible round on the component | Manual, single. A mounted ranged attachment has its own ammunition and aim state. |

**Modes and ammunition are independent.** The component's `cycle` and `mode` options define the choices available on each copy. Manual-cycle designs support single fire. Automatic is a finite authored volley. The command `switch <item> <mode>` chooses among configured modes. By contrast, `ammunition set projectiles <count>`, `scatter` and `spread` describe one unit of ammunition. This lets two stock shotgun loads behave differently in the same item. Multiple projectiles can resolve different obstructions, cover or bystanders in the game world.

**Attachments are items.** Modern components can expose named slots, each with a category and form factor. A matching attachment can have a second component supplying its own behaviour. A watch patrol's mounted light, for example, still needs a working light and power supply. The installed item stays with its host and can be addressed as `attachment@host`. A historical musket uses its own attachment system. [Fire modes, attachment slots and stock examples](../Combat/Modern_Firearms_and_Attachments.md)

**Cover belongs to the scene.** For a yard screen with space for one recruit, use `rcover edit new YardScreen`, `rcover set type hard`, `rcover set extent Partial` and `rcover set max 1`. Inspect `rcover show YardScreen` and choose the highest position the screen should accommodate with `rcover set position <position>`. Create a `Cover` component, link it with `comp set cover <yard-screen-type-id>`, and check whether it provides cover by default. Approve the component and attach it to the screen item. Once the recruit uses `cover screen`, the screen can intercept an incoming game projectile. A painted screen in the room description alone cannot do that.

Compare that cover's highest position with the weapon type's minimum firing position. A screen that requires kneeling can still protect a recruit whose bow requires standing, but they will have to rise or switch weapons before firing back. Use `cover move` to test a provider intended to move with its user, and test a one-person screen with the place already occupied. [Ranged strategy and cover rules](../Combat/Combat_Strategy_Runtime.md#ranged-strategy-settings-and-cover)

## Worked example — the watch training yard

The instructor carries a banded ash staff. Recruits learn to recognise two calls, **Measure** and **Sweep**, while a partner carries a round drill shield. Both moves should be available through the instructor's staff. Visitors who own an ordinary quarterstaff should keep their existing repertoire.

### Build a two-move practice staff

In a world with the stock combat catalogue, inspect `weapontype show "Training Quarterstaff"`, `weaponattack show "Training Quarterstaff Jab"` and `weaponattack show "Training Quarterstaff Sweep"` (use the listed IDs if targeting a multiword name). Record the staff's attack and parry traits, and the source attack IDs. The jab is an ordinary `UseWeaponAttack`, while the sweep uses `UnbalancingBlow`. Starting with those training records preserves their distinct game effects and training expressions. Creating a fresh family also keeps the source type's specialist moves out of this two-call syllabus.

```text
weapontype edit new WatchDrillStaff
weapontype set classification Training
weapontype set skill <staff-attack-trait-id>
weapontype set parry <staff-parry-trait-id>
weapontype set reach 4
weapontype edit
weapontype close
```

Creation reports the ID of a matching Current MeleeWeapon component. Keep both the **type ID** and the **component ID**. Use the type ID when assigning attacks and the component ID when building the actual staff.

```text
weaponattack clone <training-quarterstaff-jab-id>
weaponattack set name Watch Measure
weaponattack set weapon <watch-drill-staff-type-id>
weaponattack set weight 3
weaponattack show
weaponattack close

weaponattack clone <training-quarterstaff-sweep-id>
weaponattack set name Watch Sweep
weaponattack set weapon <watch-drill-staff-type-id>
weaponattack set weight 1
weaponattack show
weaponattack close
```

Record the **two new attack IDs**. `weapontype show WatchDrillStaff` should list Measure and Sweep. Keep each move's source handedness, expressions and defensive difficulties unless the yard calls for different behaviour. For a new move from scratch, `weaponattack new <move-type>` creates the behaviour selected at creation. Changing the displayed verb alone does not turn an ordinary attack into an unbalancing move.

Make the staff an item. Choose a wood from `show materials`. After `item set desc`, enter “Two white bands mark this ash staff as quartermaster's issue. Its inventory number is inked between them.” End the editor with `@` on its own line.

```text
item edit new
item set unique watch_drill_staff
item set noun staff
item set sdesc a white-banded drill staff
item set material <wood-id>
item set size large
item set weight 1kg
item set add <generated-staff-component-id>
item set desc
```

Check `item edit` for Holdable and add a Current Holdable component if needed. Run `item validate`, `item edit submit`, then have a reviewer use `item review <id>` and `accept edit Approved for watch drills`. Inspect the Current item with `item show <id>`. The following issue pieces use this same item workflow.

### Give the recruit a shield

Use `shieldtype list` and `shieldtype show <id>` to find a shield whose blocking rules suit the recruit. The stock **Targe** is one starting point. To change only its appearance, reuse its Current Shield component. For the yard's own blocking rules, clone the shield **type** and build a component that points to it:

```text
shieldtype clone <targe-shield-type-id> WatchDrillShield
shieldtype edit
shieldtype close
comp edit new shield
comp set name WatchDrillShieldComponent
comp set type <watch-drill-shield-type-id>
comp set melee <shield-melee-type-id>
comp edit
comp edit submit
```

Take the melee type from `comp show <stock-shield-component-id>`. It governs using the shield as a melee weapon. The shield type supplies the blocking rules. Check both fields before submission. Have a reviewer use `comp review <id>` and `accept edit Approved for watch issue`; verify Current with `comp show <id>`. Make the Holdable item `watch_drill_shield`, noun `shield`, described as “a round drill shield painted in watch blue”, and attach the approved component. Select its material and physical properties before submitting and reviewing it as for the staff.

### Give the drill its voice and a player command

Use the new **Watch Measure attack ID** for the message. Compare priorities on comparable `UseWeaponAttack` messages and choose one higher than their general-purpose line. Both attack strings below describe an attempt so that a subsequent block or dodge still reads naturally.

```text
cm new
cm set type UseWeaponAttack
cm set attack <watch-measure-attack-id>
cm set chance 100%
cm set priority <chosen-priority>
cm set message @ bring|brings $2 forward toward $1 on the instructor's count
cm set fail @ start|starts late with $2 toward $1, a beat behind the count
cm show
cm close
```

For this staff move, `@` is the source, `$1` the opponent and `$2` the actual weapon. `bring|brings` gives the appropriate verb form. The instructor reads “You bring…”, the recruit sees the staff coming “toward you”, and a spectator sees both people's descriptions. A block is narrated by the defence. For a custom Sweep line, repeat with the Sweep ID **and its own move type**. A cloned attack can already be included on the original attack's message rows. Use `cm list *<new-attack-id>` to inspect those before editing shared wording.

The school calls the deliberate Measure move `yardmeasure`. Pick a free alphabetic verb in your game. While editing the binding, inspect who can use it before toggling `players` or `npcs`.

```text
manualcombat new yardmeasure Yard Measure
manualcombat set action weapon <watch-measure-attack-id>
manualcombat set cooldown 4
manualcombat show
manualcombat close
```

The cooldown is a four-second wait before reusing this verb. It leaves the attack's own recovery rules in place. For an auxiliary alternative, inspect `manualcombat show bash` and `auxiliary show Bash` where stock actions are installed. A binding using `manualcombat set action auxiliary <id>` also needs the action available to the actor's race. Adding a verb alone cannot grant a racial move.

### Put the equipment into service

Load `watch_drill_staff` for the instructor and `watch_drill_shield` for the recruit. Have each wield their own piece in the yard. The instructor can inspect `attacks staff` and the recruit can select `combat defense block` if that preference suits the lesson. For two player characters, run the drill in this order.

1. The instructor enters `spar <recruit>`. The recruit enters `accept spar` before the invitation expires.
2. Once the spar begins, the instructor enters `yardmeasure <recruit>`. A recruit without a usable shield or sufficient stamina may get a different defence. The same drill call can finish with a different response.
3. Either participant can enter `flee` to request an end to the friendly fight. Use `combat status` to confirm it has ended before putting the equipment away. Sparring can still inflict in-game injury.

For a recurring instructor, give an approved NPC template the staff through its outfit and the appropriate combat skills and settings. A sparring partner can use the SparPartner AI. The arena guide covers invitations, registration, staging and ending an event. [NPC equipment and AI](NPC_Builder_Guide.md) · [Combat and arenas](Combat_and_Arenas_Builder_Guide.md)

## Worked example — the archery yard

The quartermaster hires out a bow and sells arrows marked with a blue band. The pieces need different item prototypes so a recruit can borrow the bow, use several arrows and return arrows recovered from the straw target. The yard's arrows have their own ammunition grade to keep hired bows and town issue separate.

### Create the type and ammunition

Find the archery trait in your game (stock **Bows**) and inspect `rwt show Shortbow`. Create a local type with the family and trait supplied at creation. Set the practice range in rooms and use the same grade string on the two records. A unique grade intentionally limits which arrows the bow will accept.

```text
rwt edit new WatchTargetBow Bow <bows-trait-id>
rwt set ammotype YardArrow
rwt set range 2
rwt edit
rwt close

ammunition edit new WatchPracticeArrow Bow
ammunition set grade YardArrow
ammunition set damage 1
ammunition set pain 1
ammunition set stun 1
ammunition set breakhit 0%
ammunition set breakmiss 0%
ammunition edit
ammunition close
```

The three constants set small base effects on this ammunition. The ranged type can add its own damage modifier. For the yard bow, reopen it with `rwt edit WatchTargetBow`, set `rwt set damage 0` to remove that bonus, inspect `rwt edit` and close. These choices keep the example independent of a service arrow's formulas. Using straw targets gives the yard an ordinary practice activity without relying on a character being invulnerable. Zero hit and miss break chances let the quartermaster reuse intact arrows. They can still lodge or land away from the target. Record the automatically generated Current **ammunition component ID**, as well as both type IDs.

### Make and approve the two pieces

Build the launcher component. The bow needs both a ranged type and a **melee** type before it can be submitted. Run `comp list bow`, find a Current shortbow component, and use `comp show <shortbow-component-id>`. Read the name after **melee type**. Find that name in `weapontype list` and use its weapon-type ID in `comp set melee` below. The example's one unit per five seconds is the school's chosen cost for holding a drawn practice bow.

```text
comp edit new bow
comp set name WatchTargetBowComponent
comp set ranged <watch-target-bow-ranged-type-id>
comp set melee <shortbow-melee-type-id>
comp set stamina 1
comp edit
comp edit submit
```

Review the component and confirm Current. Then create the following two item prototypes with the same `item edit new`, `item set`, validation and review sequence as for the staff. Select local materials and give each a mass and size that recruits can carry. The `add` column takes a **component ID**.

| Unique name and noun | Short description and identifying detail | Component to add |
| --- | --- | --- |
| `watch_target_bow`, bow | “a blue-gripped yard bow”. Put the quartermaster's hire mark in the full description. | The approved WatchTargetBowComponent |
| `watch_practice_arrow`, arrow | “a blue-banded practice arrow”. Describe the band in the full description so returned arrows are easy to identify. | The generated WatchPracticeArrow ammunition component |

Make both Holdable. Individual arrows suffice; add a suitable Current Stackable component if stores should handle a bundle by count. For a bow the loaded arrow itself becomes the in-game projectile. A separate cartridge casing or bullet prototype is unnecessary.

### Open the range

Place a targetable straw butt **item** with the keyword `target` in the practice room. A Destroyable component lets the butt take item damage. Load an approved bow and practice arrow, issue them to the recruit and leave enough hands available. With both accessible, the recruit can use:

```text
wield bow
load bow
ready bow
aim bow target
fire
```

Allow time for aim to establish. `fire` uses the current aim. If the bow reports no suitable ammunition, check both the **Bow family** on the ammunition type and its **YardArrow grade**, then check access to the arrow and the hands needed by the loading plan. If aiming cannot find the butt, check the item's visibility, keyword and range. A mention of a target in the room description alone cannot receive a shot.

After a shot, the bow stays with the recruit. For a **loose arrow**, go to the impact room and use `get arrow` once any combat pickup delay expires. A miss can land elsewhere, and cover can intercept the shot before it reaches the butt. For an arrow **lodged in the straw butt**, use `dislodge target arrow`, where `target` is the butt's keyword. If an arrow lodged in a character, wait until they are out of combat and stationary. Use `dislodge <character> arrow` for a visible, removable arrow. Some lodged items require in-game surgery. Even with zero break chances, the quartermaster may have to look beyond the butt to recover an intact arrow. [Surgery and its tools](Health_System_Builder_Guide.md#author-surgery-with-tools-and-phase-effects)

For craft-made arrows, use the same approved item prototype as the craft product so shop stock, crafted stock and recovered stock agree. [Craft products](Crafting_System_Builder_Workflows.md)

## Three shorter builds

### A throwing game beside the sling range

Give the casting lane a distinct Holdable item such as `yard_casting_javelin`. Use a Current throwing component or create one with `comp edit new thrown`, then select its `ranged` type (Thrown) and `melee` type. Approve and attach it to the javelin. The player gives up possession of that very item when it is thrown. A personalised javelin remains recognisable when it is recovered.

For the neighbouring lane build **two** items, a sling and a sling stone. Use a Sling ranged type on the sling component and create a Sling-family ammunition type for the stone. Give the type and ammunition the same grade, attach the generated ammunition component to the stone, and stock replacement stones at the counter. Here the player keeps the sling. To make the same comparison for crossbows, inspect `comp typehelp crossbow`: `spanningtool`, `magazine` and `repeat` let a builder distinguish a simple crossbow from a repeating design. Bolts must still match its family and grade.

### Issue three pieces from the watch armoury

Suppose a later-era watch issues a revolver to a clerk, a service pistol to a patrol officer and a bolt-action rifle to an NPC stores instructor. Look up `Revolver_44_Magnum`, `Pistol_9mm_Service` and `BoltAction_762_Standard` with the component editor. If the stock item catalogue is installed, the corresponding unique item names are `Magnum_Revolver`, `Service_9mm_Pistol` and `Bolt_Action_762_Rifle`.

For the **clerk**, issue compatible ammunition for the revolver's internal store. For the **officer**, include the service pistol's matching magazine item as well as compatible rounds. For the **instructor**, include the magazine specified by the bolt-action component and preserve its manual cycle. A magazine of the right apparent size can still have the wrong game clip type. Confirm the component's clip type and the ammunition grade independently. Give the NPC outfit or shop each required item as its own prototype. A replacement feed item, an empty weapon and loose rounds are three distinct pieces of stock. [NPC loadouts](NPC_Builder_Guide.md) · [Shop merchandise](Shop_and_Banking_Builder_Guide.md)

### Give a kennel hound its own bite

Inspect the hound's race and its base body's external parts. Choose the actual teeth part and an existing ordinary natural bite, such as **Carnivore Bite** in the stock animal catalogue. If the race already has the desired bite, reuse the existing association. For a hound-specific move, clone the bite first, then grant the clone to the intended race and part.

```text
weaponattack clone <carnivore-bite-id>
weaponattack set name Kennel Hound Bite
weaponattack show
weaponattack close
weaponattack natural <hound-race-id> <new-bite-id> <teeth-part> Standard
```

The final argument supplies the quality for this anatomical attack. The move belongs to that race's repertoire. If the kennel uses the same dog race as the rest of town, decide whether all those dogs should have it before making the grant. An existing bite plus a kennel-specific message filter may express the distinction more faithfully.

For unique bite text, create a message for `NaturalWeaponAttack` limited to the new bite ID. For example, use `cm set message @ spring|springs toward $1 with a sharp bark`. This cues the hound's action and lets the defence resolve. Use `cm set fail` to supply the alternate line and inspect a stock bite message for any bodypart placeholders. A natural bite has no staff item to render. `weaponattack natural <race-id> <attack-id> remove <part>` removes that part's association. Omitting the part after `remove` removes all associations for that attack on that race.

## When an encounter reads or plays differently than expected

| What the builder sees | First place to look |
| --- | --- |
| A move is absent from the instructor's repertoire | Inspect the **live item's** prototype and component revision, follow the component to its weapon type, then find the specific attack ID on that type. For a hound, follow the race, part and natural attack link instead. |
| The move exists but never comes up in this lesson | Check wielded hands, position, engagement, intentions, permission prog, stamina and the specialised move type. Only then compare its relative weight with other eligible moves. |
| The manual verb works for one character but not another | Check player/NPC registration, actor eligibility, cooldown, current opponent and access to the bound attack or racial auxiliary. A similarly named attack with a different ID does not fulfil the binding. |
| A shield is visible but never blocks | Check that the recruit wields it, has the blocking trait, can afford the defence and has combat settings that permit it. Inspect the shield's own type before changing the recruit's worn armour. |
| The target receives a different result than the prose suggests | Inspect the move type, effects, expressions, defence and location coverage. Let the attack line describe the attempt and the resolution describe the result. |
| The right move uses an unrelated line | Compare the exact move type, attack or auxiliary ID, verb, outcome, prog, priority and chance. Keep a general line for outcomes outside the special case. |
| The launcher rejects stock or a projectile disappears from inventory | Compare family, grade and feed-item type on the actual components. Check loaded state, the impact room and lodging. Reusing a short description does not make two item prototypes interchangeable. |
