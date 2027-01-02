---
slug: foraging-and-renewable-harvesting
category: Agriculture
summary: Configure room-based wild forage stocks, weighted item and commodity finds, edible yields, and safe builder checks for woodland gathering.
---

# Foraging and Renewable Harvesting

This guide builds a woodland forage system from its resource pool to the output a character carries away. Start by deciding what is renewable and what the player should find. A profile describes rules that several rooms can share. Each room keeps its own stock. A foragable describes one possible item or commodity output, and several finds can draw on the same resource pool.

## Lookalike results

For [protected results](../Drugs/Ingredient_Recognition_Proposal.md), choose a plain, searchable short description with a shared noun. Specific requests use visible terms. Unrecognised results omit internal names and numeric IDs from matching and ambiguity messages. If two samples look identical, try a generic request for the yield. Usual gathering permissions and stock checks still apply.

## Concepts before commands

### The profile owns the room's resource pools

A **foragable profile** names one or more yields and gives each a maximum stock and hourly recovery. The yield key identifies a pool used by players or other systems, such as `greens`, `wood` or `herbs`. A profile can have a yield with no item output. Animals can graze from it and a race may be configured to eat it directly.

The effective profile resolves in this order:

1. A profile set on the room.
2. If none is set there, the zone's profile.
3. If neither is set, the room terrain's default.

The profile is shared configuration. Stock is held separately by each room, so one clearing's harvest does not debit another clearing even when both use the same profile. The profile's hourly recovery is the base amount restored on each live hourly heartbeat, up to that room's capacity. Large sets of depleted rooms [recover in groups](../Core/World_Callback_Execution.md#agriculture-and-ecology), so neighbouring rooms can update at different moments. A room depleted for the first time during a pass waits for the next hourly heartbeat. The server resumes from saved stock after a restart without replaying an interrupted pass.

### Foragables define outputs

A **foragable** is an output definition linked to a profile. Its `types` must include the profile yield key it belongs to. It can produce either:

- An item prototype, with a quantity expression and optional on-forage behavior.
- A commodity, with a solid material, optional pile tag, and fixed or outcome-aware weight.

Each result has a relative selection weight, forage difficulty, and allowed check outcome or inclusive outcome range. Weight is compared only among results eligible for the requested yield and the character's check outcome. A `CanForage` prog can restrict eligibility further. It receives the character and the foragable ID. `OnForage` runs after a result is gathered.

`consumption` is the fraction of one yield point charged for a successful find, regardless of item quantity. A result costing 25% charges 0.25 point whether its quantity is one or six. Set it to zero only when that output should not deplete the pool. Keep the result quantity, cost, pool capacity and recovery rate in balance with the desired pace of play.

### Direct eating, animal grazing and magic are separate consumers

An edible item found by `forage` uses an ordinary item prototype and its edible component. Directly eating a room yield is a different path: the yield must exist on the effective profile, and the character's race must define that yield as edible with its hunger/thirst benefit and emote. In the race editor, `yield add <yield type> <hunger hours> <thirst hours> <emote>` adds it; the current example uses `race set yield add greens 2 0 $0 nibbles at the low growth.` Then a character that can eat it can use `eat yield greens` or `eat all yield greens`. This consumes room stock directly and does not create an item.

Animal grazing also draws from the room's edible yield pool through the shared eating path. Use the same yield key when humans and wildlife should compete for one resource. Check the [race and character builder guide](Character_Creation_Builder_Workflows.md) for race yield setup.

Magic can inspect a forage yield as a passive input for an environmental mana formula. That read is observational: it does not recover, debit or authorize draining the forage pool. A land-gathering method needs an explicit forage source declaration, for example `magic capability set gather land <method> source add forage greens <units-per-mana>`. Treat that configured gather source as a separate consumer with its own authorisation and cost. See [Environmental Magic Builder Guide](Environmental_Magic_Builder_Guide.md) and [Magic Gathering](../Magic/Magic_Gathering.md).

Butchery and cultivated agriculture have their own resource owners and workflows. For meat from a corpse, follow [butchery](../Crafting/Butchering_System.md). For managed fields, crop, pasture and woodland work, follow [agriculture](Primary_Production_and_Agriculture_Builder_Guide.md#3-fields-and-agriculture). Those systems do not become forage outputs merely because the resulting item or material is edible or renewable.

## Build a woodland forage profile

This example gives a woodland room a `greens` pool, yields sorrel as a stackable item and fallen branches as a measured commodity, and allows the local animals to graze from the greens pool. Replace the example prototype, material and tag IDs with the approved records in your world.

### 1. Prepare the outputs

Create and approve a stackable sorrel item prototype first. Give it an edible component if players should pick it up and eat it later, and add the ingredient tag expected by local recipes. Then create the forage result:

```text
foragable edit new
foragable set name Woodland Sorrel
foragable set types greens
foragable set proto <sorrel-prototype-id>
foragable set quantity 1
foragable set chance 10
foragable set consumption 25%
foragable set difficulty Easy
foragable set outcome MinorPass MajorPass
foragable edit submit
```

For fallen branches, create a separate output on the `wood` yield. Use commodity output when the branches should be measured and passed to bulk recipes or shops instead of existing as individual objects:

```text
foragable edit new
foragable set name Fallen Branches
foragable set types wood
foragable set commodity material <wood-solid> tag <firewood-tag> weight 250g
foragable set chance 5
foragable set consumption 50%
foragable set difficulty Normal
foragable set outcome MinorPass MajorPass
foragable edit submit
```

The `set types` keys must match profile yields exactly. Item results use `set proto` and `set quantity`. Commodity results use `set commodity material ... weight ...`. An outcome-aware commodity weight can use `foragable set weight variable <expression>` with `outcome` available. The two output definitions can have separate eligible ranges, costs and weights.

If a result has a character-specific restriction, attach `foragable set canforage <prog>` and validate the prog's contract before submitting. Use `foragable set onforage <prog>` for deliberate post-gather effects. The builder preview flags results with an eligibility prog and leaves them out of the weighted draws.

A reviewer runs `foragable review <result-id>` followed by `accept edit <comment>` for each submitted result. Use `foragable list +sorrel` to search result names and `foragable show <result-id>` to inspect the yield keys on a matching result.

### 2. Configure the pools and link outputs

Create a profile and define maximum stock and hourly recovery for each yield in yield points. Here the room can hold 6 points of greens and 4 points of wood, with the configured base recovery per hour.

```text
fp edit new
fp set name North Copse Forage
fp set yield greens 6 1
fp set yield wood 4 0.5
fp set foragable Woodland Sorrel
fp set foragable Fallen Branches
fp edit submit
```

A reviewer runs `fp review <profile-id>` followed by `accept edit <comment>`. Once the profile and both results are current, stand in the woodland room and open an editable room overlay package before assigning the profile.

```text
room package open <package-id>
room set forage <profile-id>
```

Alternatively, set a zone default with `zone set <which> forage <id|name>` or a terrain default with `terrain set forage <id|name>`. A room override wins over the zone default, and the zone wins over terrain. Prefer defaults when many rooms share a biome, then override only exceptional rooms.

### 3. Inspect before play

In a room with the effective profile, use:

```text
fp show <profile>
fp stock
fp stock greens
fp preview here greens MajorPass
fp preview here greens MajorPass 1000
fp preview here greens character me 10000
fp preview here greens character <active-character-id>
fp preview editing wood MinorPass 1000
```

`fp stock [<yield>]` reports the effective room profile, projected stock, capacity, configured base gain per hour, and number of linked finds for each selected yield. It is a snapshot for the room you are standing in. Check another room separately even if it uses the same profile.

`fp preview <profile|here|editing> <yield> <outcome> [<trials>]` considers `MajorFail` through `MajorPass` as the supplied outcome. It applies that same outcome at every output's configured difficulty, filters by yield, outcome range and positive relative weight, then reports each option's eligibility and relative share. The optional trial count accepts 1 through 10,000 and uses a fixed seed for repeatable weighted draws. The preview uses only the supplied outcome and the authored weights. A result with a `CanForage` prog is marked conditional because eligibility depends on the character.

Use `fp preview <profile|here|editing> <yield> character <target> [<trials>]` to use a character's current traits and check bonuses. Target yourself with `me`, a character in the room with their targeting keyword, or an active character by ID. The simulation uses the ordinary `forage <yield>` check, each result's difficulty and outcome range, and the relative weights of eligible results. It defaults to 1,000 attempts and reports both finds and attempts with no result. The preview leaves stock, skills and items untouched. Results with eligibility progs are flagged and excluded from the counts. Read the rates as selection odds with available stock and valid output quantities.

Use these commands before the live check to spot empty pools, mismatched yield keys, zero weights, impossible outcome ranges and surprising weighted shares.

### 4. Exercise the player paths

In the room, `forage` lists available yield keys. Test both broad and specific selection and, if configured, placement into a reachable container:

```text
forage greens
forage greens for Woodland Sorrel
forage wood for Fallen Branches into <container>
eat yield greens
```

The character-facing `forage <yield> [into <container>]` and `forage <yield> for <specific result> [into <container>]` commands use check outcomes and the current effective room profile. Specific-result searches still need that result linked to the current profile and matching the requested yield when the forage action resolves.

For direct eating, configure the race yield first. Try `eat yield greens` for one bite and `eat all yield greens` for the remaining edible stock. Quote a yield name that contains spaces, such as `eat yield "wild greens"`. Check that eating reduces the same stock that gathering uses when the keys match. Eating a sorrel item consumes the item you already gathered.

## Verify recovery and persistence in your world

For a production profile, record a room's starting stock with `fp stock`, gather or eat a known-cost result, and check the amount left. Compare a second room that shares the profile; its stock should remain independent. Then wait across a configured recovery interval and inspect again. Test at least one room with a room-level profile and one using the zone or terrain fallback so the intended precedence is visible.

Check that changed stock survives a normal save and a cold restart, and that recovery after restart remains bounded by capacity. In a disposable world, a founder can use `impdebug flush` to save and `impdebug heartbeat hour` to trigger the hourly recovery without waiting an hour. That heartbeat also runs other hourly game processes. If you explicitly authorised the source for magic gathering, test a controlled gather and separately check that a passive magic formula read leaves forage stock unchanged. For broader resource chains, see [Primary Production and Agriculture](Primary_Production_and_Agriculture_Builder_Guide.md), [Butchery](../Crafting/Butchering_System.md), and [Environmental Magic](Environmental_Magic_Builder_Guide.md).
