---
slug: autobuilder
category: World building
summary: Build and link rooms for hand description, paint a river valley with the seeded wilderness templates, and use feature tags for road directions, scenery, mining sites and nearby landmarks.
---

# Autobuilder and Terrain Planner

The autobuilder creates game rooms and the exits between them. You can use it to lay out a building and write every room yourself, or to generate a landscape with terrain-specific names and descriptions. Terrain Planner is the map editor for the second kind of work. You paint against your game's terrain and tag catalogue, then use an in-game command to turn the plan into rooms.

## What the builder decides

An **area template** decides which rooms exist, how they connect, and which arguments the build command accepts. Some area templates also assign features once the exits exist. A **room template** decides what each room is called and what players see. Depending on its type, it can also set light, indoor or outdoor behaviour, and a forage profile. You can use the same rectangle with a blank room template for a hand-written barracks, or with a descriptive template for open country.

A **terrain** gives a room its underlying kind, such as Meadow, Broadleaf Forest or Dirt Road. A **feature** is a label supplied to the room template during generation. A room can have several: a forest room might have a fallen log, a mineral seam, or both. A **framework tag** is a persistent game record with an ID. It can be attached to the room and queried later. These distinctions matter when deciding how much to build:

| What should happen? | What to author |
| --- | --- |
| A fallen trunk appears in the description. | A feature and a matching description element. To let players sit on, search or harvest the trunk, also provide an item or an interaction. |
| The road description gives its directions. | A road feature group on the **area** to examine connected road terrains, and a road description element on the **room** to express the result. |
| Prospectors can start work here. | A persistent room tag and a craft or project permission prog. Store the remaining ore separately if the deposit can run out. |
| Travellers can see a statue one room away. | An adjacent feature on the statue room and description elements for its neighbours. The builder decides which neighbours have the view. |

Generated descriptions are stored on the rooms. Later edits to the template or planner project affect future builds. Edit an existing room's overlay to change its prose. Running the import again creates another area.

## Choose the pairing and export

| Build | Area template | Room template and input |
| --- | --- | --- |
| A courtyard, floor or straight run of rooms | `Rectangle` or `Rectangle Diagonals` | `Blank`, height, width and optionally one terrain. A one-room-wide rectangle makes a corridor. |
| A flat painted map | `Terrain Rectangle` | A room template plus the terrain mask. The stock diagonal variant also links touching corners. |
| A flat map with individually painted features | `Feature Rectangle` | A room template plus **both** the terrain mask and the tag-ID mask. Also available with diagonals. |
| A landscape with generated features and road directions | `Seeded Terrain Wilderness Grouped Features` | Pair with `Seeded Terrain Wilderness Grouped Description` and supply the **terrain mask only**. The area generates its own feature labels. |
| Separate levels joined by stairs, ladders or shafts | A template of type `terrain stack` | A room template and the Planner's **stack export**. This imports painted tags and vertical links. It uses a different area template from the seeded wilderness generator. |

Use `show autoareas` and `show autorooms` to see what your game has installed. Use `autoarea show "<name>"` or `autoroom show "<name>"` for details. Core supplies the blank room and the rectangle family. The two named wilderness templates come from the Useful seeder with its terrain catalogue. A custom world may have different templates or terrain names.

**Template settings.** Use `autoarea edit <name>` or `autoroom edit <name>` to change a template. To make a setting-specific version, use `autoarea clone "<source>" "<new name>"` or `autoroom clone "<source>" "<new name>"`. Inspect the selected template with `autoarea show` or `autoroom show`; use `set summary <text>` under the appropriate command to say what the template builds. In a random description template, ordinary elements compete by weight, mandatory elements always contribute when their conditions match, and a group can choose among variants of the same feature. Terrain overrides can supply their own base description and sentence count.

**Where the rooms go.** Stand in the intended zone and use `room package new "<name>"` or reopen an under-design package with `room package open <id>`. Generation creates rooms in that zone using the open overlay package and moves you to the first generated room. The template connects rooms within the new layout. You choose the entrances that join it to the existing world. Record the existing entrance's room ID with `room show` before you begin.

**Initialising new rooms.** If every ore site needs a starting reserve, you can supply a post-build prog immediately after the area name, as in `room new "Feature Rectangle" prog=InitialiseOre 1 3 "Quarry Approach" <terrain-mask> <tag-ID-mask>`. A prog taking one location runs once per generated room and can check its tags. A prog taking a collection of locations receives the whole build in one call.

**Publishing a layout.** While the package is open, walk the entrances in both directions, use `map` to inspect the connections, and read the rooms with `look`. Submit with `room package submit "<what changed>"`. A reviewer uses `room package review <package-id>` and `accept edit "<review comment>"`. Activate the approved overlays with `room package swap <package-id>`. Review an expansion before opening it to traffic; swapping overlays and deleting rooms are different operations. [Room building and overlay packages](Room_Building_Builder_Guide.md)

## Worked example 1 — lay out a hand-written coaching yard

The west entrance opens onto an existing street. The yard needs six places: a gate, a mounting block and a farrier's bay along its southern edge, with the stable doors, pump and feed store to the north. A plain rectangle supplies all seven two-way links, while leaving the six descriptions to the builder.

```text
room show
room package new "Westgate Coaching Yard"
room new Rectangle 2 3 Blank
map
```

Height comes first: two rows north–south, three columns east–west. You arrive at the southwest corner. With **west** free here and **east** free on the street, connect the gate to the street ID you recorded. Substitute that ID for the bracketed argument.

```text
room link west <street-room-id>
room set name The Westgate Mounting Gate
room set desc
Two worn grooves cross the cobbles from the street to the mounting block. A bell rope hangs beside the stable doors to the north.
@
east
room set name The Mounting Block
room set desc
Three broad steps rise beside the turning space. The farrier's awning shades the cobbles to the east.
@
```

Give the other four rooms their own names and descriptions. Set the terrain and `room set type indoors`, `outdoors` or `shelter` as appropriate for each space. If a bay should have a solid wall instead of an internal exit, use `room exit remove <direction>` in the open package and inspect both sides. Use `room link` to connect two existing rooms; `room dig` creates another room. Finish by walking in from the street and back out. For an open parade ground where someone really should be able to cross a corner directly, use `room new "Rectangle Diagonals" 2 3 Blank` when laying it out.

## Worked example 2 — paint and build the Greywater valley

Two hamlets share a market road. The road runs along the floodplain, bends north beside a wood, and has a spur from the quarry. Paint the features that must be in a particular place as **terrain** first. Let the seeded templates supply local variation for the many rooms between the named places.

1. **Open your world's Terrain Planner.** Sign in with a registered, unsuspended FutureMUD account with Admin authority or higher. The Planner reads terrain and tag IDs from that world. Create any new catalogue entries in game. On smaller screens, **Palette** opens the brushes and **Map details** opens the Map, Cell and Export sections. Keep a portable copy under **Export → Portable project JSON → Copy JSON**. Use **Import JSON** to reopen it with its levels and tags intact.
2. **Lay out the land.** In **Map**, resize the grid to **24 wide by 16 high** on level 0. Use **Pan** to move around without painting and **Fit** to see the whole valley. On the Terrain layer, select Meadow and use **Fill** on the empty map. Use **Paint** for the river and the market road, or **Rectangle** for a block of woodland. Paint a band of Flood Plain along the south, then a Shallow River with Riverbank along its edge. Use Broadleaf Forest for the wood. Leave positions that should have no room set to **Blank**. Erasing a terrain to zero also clears that position's tags. A river terrain creates a playable water room; a hole leaves no crossing there.
3. **Paint the road as a connected line of Dirt Road terrain.** For a concrete layout, start at (2,5), run east to (18,5), then north to (18,12). Add a quarry spur from (10,5) north to (10,8). Reserve three entrances by painting **Blank** at (1,5), (18,13) and (10,9). This leaves the west end of the road open to one hamlet, the north end open to the other, and the north end of the spur open to the quarry path. With cardinal links, (8,5) has west and east road neighbours, (18,5) has west and north, and (10,5) has west, east and north. The surrounding meadow remains accessible on foot. A road describes a route through open country; it need not be the only traversable exit.
4. **Export the selected level.** Use **Export → Copy terrain mask**. If clipboard access is unavailable, select the text under **Mask text and import**. The first entry represents the southwest corner (0,0). Entries run east across the southern row, then east across each successive row to the north. A 24-by-16 map has **384 entries**, including a zero for every hole. Flat terrain rectangles accept up to 50 rows and 50 columns. For a larger region, plan adjoining sections and link their boundary rooms explicitly. In the command below, replace the final argument with the complete comma-separated export on one line.
5. **Build it in game.** Stand in the valley's intended zone and run:

```text
room package new "Greywater Valley"
room new "Seeded Terrain Wilderness Grouped Features" 16 24 "Seeded Terrain Wilderness Grouped Description" <terrain-mask>
```

The area creates and links occupied rooms, then assigns terrain-appropriate features. The room template combines a terrain introduction with primary and secondary physical detail for the supported stock terrains. Sound, smell and resource details can vary between rooms. For roads, the area counts actual exits to neighbours with a terrain recognised by the same road group. Two opposing directions produce a straight, two non-opposing directions a bend, three a tee, and four cardinal directions a crossroads. An isolated road room and an end each have their own feature. A strip painted one room wide gives predictable road descriptions.

The area supplies the base label `Dirt Road`, a topology label such as `Dirt Road Bend`, and, for a bend, a version carrying the connecting directions. A road description element uses the topology label as its first selector and can expand `$directions`, `$thedirections` or `$dashdirections`. At (18,5), the road text can describe west and north even though the room has other exits. Painting a `Dirt Road Bend` tag in the Planner only supplies an ID; the direction list comes from the road feature group.

Walk the market road to the bend and back along the quarry spur. At its northern end, (10,8), use `room show` and keep the room ID for the quarry approach. Give the hamlet entrances individual names and connect them to their destinations with `room link`. If the supposed bend reads as a tee, inspect the third connected road terrain on the plan. For an already-built valley, correct the affected room descriptions and terrain in the package; also correct the saved plan for future use.

### Stacked terrain plans

When the valley extends underground, plan the quarry floor and its lower gallery together. Use signed Z levels in the Planner. All levels share the same width and height. Occupied cardinal neighbours connect on one level; occupied rooms at the same XY on consecutive levels also connect vertically. Suppress a vertical link where solid rock separates rooms, or configure a climb, its difficulty and a fall toward the lower room. A fall link without a climb requires flight to go up. Gaps between levels are never bridged.

Create a stack area template once, or reuse one already listed:

```text
autoarea edit new "Quarry Levels" terrain stack
room new "Quarry Levels" "Seeded Terrain Wilderness Grouped Description" editor
```

Choose **Copy editor paste**, paste the wrapped payload, and submit `@` on a line by itself. Use `*cancel` to abandon the editor. For a token shorter than 8,000 characters, **Copy token** and put the entire `FMS1:…` token in place of `editor`. This build imports the painted terrains and tags across all levels. The grouped wilderness **area** pass only runs when you select that area template. Use separate builds and link their entrances if the surface needs generated road prose and the quarry needs a stack.

A stack supports up to 200×200 per level, 32 levels, 200,000 grid positions and 40,000 occupied rooms. Resolve missing catalogue entries before export. The importer checks the payload and referenced IDs before creating rooms and takes you to the first occupied room ordered by Z, then Y, then X. Planner coordinates determine connectivity within the build; they do not assign permanent world coordinates. Each Z position is a separate room. A river's surface and underwater layers within one room are a different system.

## Worked example 3 — give the quarry approach scenery, work and a landmark

Three places along the valley need different treatment. A fallen tree should be visible in one particular room. A seam of exposed iron should both appear in the description and let miners start work. A statue on the common should be visible from its approaches, with the direction changing according to where the traveller stands.

### Paint the fallen log and ore seam

Use `tag list` to find the framework tags `Fallen Log` and `Ore Node`. Reuse suitable existing tags. If your world needs new ones, use `tag new "Fallen Log"` and `tag new "Ore Node"`. You can append a parent tag ID to place each in your world's hierarchy. Record the two resulting IDs and select those same entries in the Planner.

Create a room template for the three-room approach. Give it a base description that makes sense in **every** room. Make the two feature sentences mandatory so a traveller can rely on seeing the clue wherever the feature is painted.

```text
autoroom edit new "Quarry Approach" random
autoroom set roomname The Quarry Path
autoroom set outdoors
autoroom set desc
A narrow cart track follows the foot of the quarry face. Pale grit crunches underfoot.
@
autoroom set expression 0
autoroom set element add simple
autoroom set element 1 tag "Fallen Log"
autoroom set element 1 text A fallen alder spans the drainage ditch, its bark rubbed smooth where people cross.
autoroom set element 1 mandatory
autoroom set element add simple
autoroom set element 2 tag "Ore Node"
autoroom set element 2 text A dark band of iron ore cuts through the exposed rock beside the track.
autoroom set element 2 mandatory
```

With a sentence budget of zero, the generator selects no optional sentences. Eligible mandatory sentences still appear. Each `tag` command toggles the quoted label on that element. If you give a simple element two labels, both must be present. Description selectors match labels regardless of capitalisation. A new `random` template applies matching framework tags to rooms by default. On other templates `autoroom set applytags` toggles that behaviour. Leave it enabled here so the miner's permission check can find the ore.

In the Planner, make a strip three rooms wide and one room high. Paint terrain on all three positions. Switch to the **Tags** layer. Leave the western room untagged, paint **Fallen Log** on the middle room, and **Ore Node** on the eastern room. Select **Copy terrain mask** and **Copy tag-ID mask**. Pass both to `Feature Rectangle` in that order. For example, if the local terrain IDs are 31 and 44 and the tag IDs are 501 and 502, the command is:

```text
room new "Feature Rectangle" 1 3 "Quarry Approach" 31,31,44 ,501,502
```

Keep the leading comma. It represents the western room's empty tag entry. To give the eastern room **both** features, the tag-ID mask would be `,501,501|502`. The player would then see both sentences there. The masks and the numbers in the prog below must use **your game's IDs**. From the new western path room, use `room link south <quarry-spur-room-id>`. The return exit uses the north opening you reserved at (10,8). Explicit mask IDs distinguish tags with the same name on different branches of the catalogue. The stock wilderness template also has explicit bindings for generated labels. Some labels, such as `Physical Primary`, are used only to select prose.

### Make the seam available to a craft or project

Use the persistent **Ore Node** tag for the work rule. Create a boolean prog named `CanWorkOre` taking one character named `actor`. With the example ore tag ID its complete body is:

```text
return istagged(@actor.location, 502)
```

Create a text prog named `WhyCannotWorkOre` with the same character parameter:

```text
return "Look for a band of iron exposed in the quarry face."
```

While editing the mining craft, bind the two progs with `craft set canuse CanWorkOre` and `craft set whycannotuse WhyCannotWorkOre`. For a local excavation project, use `project set can CanWorkOre` and `project set why WhyCannotWorkOre`. Now the western track, the alder crossing and the exposed seam all read differently, and only the seam qualifies for mining. A project can restrict work to this room even if the design never mentions iron in the room name.

A site tag answers “can ore occur here?” For a finite deposit, record the remaining quantity separately, and check it again when awarding the output so overlapping jobs cannot both take the last ore. The same distinction applies to the alder. Add a forage yield, harvestable item or craft if players can collect wood. [Primary Production and Agriculture](Primary_Production_and_Agriculture_Builder_Guide.md) · [Crafting](Crafting_System_Builder_Workflows.md) · [Projects](Projects_System_Builder_Workflows.md)

### Show a colossal statue from neighbouring rooms

The common is a three-by-three square with **Grove** in the centre and **Meadow** everywhere else. Its area template will place one statue in the grove and mark the approaches during generation. This lets you place one landmark and describe several views of it. Start a new area template:

```text
autoarea edit new "Monument Square" random features
autoarea set group add simple Monument
autoarea set group Monument feature add adjacent Colossal Statue
autoarea set group Monument feature 1 terrain Grove
autoarea set group Monument feature 1 min 1
autoarea set group Monument feature 1 max 1
autoarea set group Monument feature 1 adjacenttag Statue View
```

The terrain restriction leaves a single eligible site. The minimum and maximum request exactly one placement there. The centre receives `Colossal Statue`. By default, adjacent rooms with exits from the centre receive `Statue View` plus a directional label. The direction runs **from the statue to the observer**. The room north of the statue receives `Statue View n`, so someone standing there sees the statue **to the south**.

Give the square its own room template. Use mandatory elements with the relevant label just as you did for the fallen alder:

```text
autoroom edit new "Monument Views" random
autoroom set roomname The Common
autoroom set outdoors
autoroom set desc
Gravel paths run between low clipped hedges.
@
autoroom set expression 0
autoroom set element add simple
autoroom set element 1 tag "Colossal Statue"
autoroom set element 1 text A colossal bronze ferryman towers over the grove, one hand raised above the trees.
autoroom set element 1 mandatory
autoroom set element add simple
autoroom set element 2 tag "Statue View"
autoroom set element 2 text The ferryman's green bronze hand is visible above the hedges.
autoroom set element 2 mandatory
autoroom set element add simple
autoroom set element 3 tag "Statue View n"
autoroom set element 3 text To the south, the folds of his cloak sweep down between the trees.
autoroom set element 3 mandatory
```

Add the other approaches by repeating `element add simple`, `element <number> tag "<label>"`, `element <number> text <sentence>` and `element <number> mandatory` for each row:

| Element | Label on the viewing room | Sentence |
| --- | --- | --- |
| 4 | `Statue View s` | To the north, sunlight catches the clasp of the ferryman's cloak. |
| 5 | `Statue View e` | To the west, the ferryman's oar rises edge-on above the grove. |
| 6 | `Statue View w` | To the east, the broad blade of the ferryman's oar shows above the trees. |

Build the square with a terrain mask and no painted tag mask. If Meadow is 7 and Grove is 19 in your catalogue:

```text
room new "Monument Square" 3 3 "Monument Views" 7,7,7,7,19,7,7,7,7
```

With cardinal exits, the centre describes the statue itself, the four approaches describe the view inward, and the four corners have the ordinary common description. If all eight neighbours should see over the hedges regardless of exits, `autoarea set group Monument feature 1 ignoreexits` toggles placement by neighbouring coordinates. The generic view sentence also works from the corners; add diagonal elements if each needs a distinct view. This rule reaches one room in each direction. Place an actual statue item in the centre if players should be able to examine or use it independently of the room prose.
## Recovering a legacy river feature group

Feature group names survive saving and cloning. Older groups without saved names receive numbered names such as `Group 1`. Use the name shown by `autoarea show <template>` when editing a group.

A saved random-feature template containing a `river` group is unavailable until repaired. At startup, the server logs its name and ID, leaves its XML intact, and loads the other templates. The saved name stays reserved. `show autoareas` lists the templates available to build with.

Back up the affected row in `AutobuilderAreaTemplates` and edit its saved `Definition` while the server is stopped. Remove the group marked `type="river"` under `Groups`, or replace it with a valid simple, uniform, or road group. Keep the surrounding `Groups` element, even when it is empty. Restart and use `autoarea edit <id>` to check the recovered template before building.
