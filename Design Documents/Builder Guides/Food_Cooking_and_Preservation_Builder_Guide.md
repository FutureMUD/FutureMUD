---
slug: food-cooking-and-preservation
category: Crafting and projects
summary: Bake apple or pear pie with one recipe, divide a savoury pie between kitchen stations, measure dry and liquid ingredients, and set shelf life for fresh and preserved food.
---

# Food, cooking and preservation

A customer orders a fruit pie. The baker has pears today, so the pie on the counter should say *pear*, show pear beneath the crust when examined, and taste of pear when eaten. One recipe and one pie prototype can do all three. This guide assumes you can build and approve an ordinary craft. For phase timing, checks, tools and failure products, start with [Crafting System Builder Workflows](Crafting_System_Builder_Workflows.md).

## What belongs to the food, and what belongs to the recipe?

| Builder decision | Where to put it |
| --- | --- |
| What is one serving? How many bites, how filling, how long on the shelf? | The item's **PreparedFood component** supplies the serving profile, nutrition, shelf life and presentation templates. Directly loaded apples or shop stock can use this component without a recipe. |
| What does the cook need, when is it consumed, and what constitutes a failed bake? | The **craft** supplies the inputs, tools, phases and check. A room tool can require an oven. Its presence alone does not check the oven's temperature. |
| Which food should come out and what should it remember? | A **cookedfood product** loads a prepared-food item and records the ingredients committed for it. Use **progcookedfood** when a selector needs to choose different prepared-food items. A single pie whose filling varies needs only the ordinary cookedfood product. |
| What actually went into this batch? | The **ingredient list on the live food** holds descriptions with named roles, such as filling, pastry or seasoning. Default entries on the component are present even on directly loaded stock. The craft adds entries from the selected inputs. |

Set nutrition for the finished serving. Adding flour or doubling a sugar input does not calculate calories or automatically double the hunger relief. The food profile, quality scaling and freshness multipliers govern that result. With `comp set scope whole`, one pie is one serving, even if it takes four bites to finish. Use `scope stack` with a Stackable component when each berry or biscuit in a stack is a serving. Eating the last bite of one unit takes that unit from the stack. Four bites in a pie do not produce four items that can be put on separate plates.

### How ingredient roles reach the customer

On a cookedfood product, `ingredient add <input-number> <role>` maps a consumed input into the food. With no mappings, consumed inputs enter under the generic role `ingredient`. Once you add a mapping, explicitly map every input you want recorded. Use tools for reusable utensils. Give a purchased ingredient and a kitchen-made version compatible roles if the final dish should describe them alike.

| Input | Text the kitchen can carry forward |
| --- | --- |
| Commodity portion | The solid's material description, qualified by any commodity Characteristics and pile tag. A plain untagged portion whose material description is “pear” gives the filling text “pear”. |
| Ordinary item | The source prototype's short description. “A large ripe pear” works on a shelf but reads awkwardly in “a large ripe pear pie”. Choose the input representation with the final sentence in mind. |
| Prepared-food item | The ingredient entries already on that food. Existing non-empty roles survive. An empty ingredient list supplies no fruit name, even if the item is called a pear. |
| Liquid | Entries for the liquids in the consumed mixture, with their descriptions and volumes. The cook uses the liquid and keeps the source vessel. |

The component's `short`, `full` and `taste` templates all understand `{ingredient:filling}`. It returns the distinct descriptions under that role. The builder writes the sensory sentence around those words. Other tokens include `{ingredients}` for the full list, `{additives}` for entries with role `additive`, `{primary}` for the first entry, `{quality}`, `{freshness}`, `{bites}`, `{servings}` and `{var:<definition>}` for a Characteristic on the finished item. An explicit filling role keeps flour or water from becoming the pie's name merely because it was recorded first.

### Read a recipe in the right units

| Kitchen instruction | Builder representation | What is spent |
| --- | --- | --- |
| “Weigh out 200 g of sugar” | `commodity` input, `material <sugar-solid-id>`, `weight 200g` | 200 g from an eligible solid pile. |
| “Stir in one cup of sugar” | Choose a house conversion and write it into the recipe. This bakery defines its cup of dry sugar as 200 g and uses the same commodity input. | 200 g. The engine performs no dry-volume-to-mass conversion. A cup of another solid can have a different recipe weight. |
| “Add 50 mL of water” | `liquid` input, `liquid <water-id>`, `amount 50ml` | 50 mL of qualifying liquid from accessible open vessels. Use `tagliquid` when several tagged liquids should qualify. |
| “Fold in one sheet of pastry” | `simple` input for one specific pastry item or `tag` for several approved equivalents, with `quantity 1` | One item. Its weight does not change the count. |

Use `commoditytag` to accept a family of solid materials. Its `material` setting selects the **material tag**, while `piletag` selects the form of the lot. Untagged stock is a deliberate choice. A measuring jug or scale can be a tool when the kitchen should require one. [Materials, liquids and gases](Materials_Liquids_and_Gases_Builder_Guide.md)

## The market bakery's fruit pie

### Prepare the shelf stock and equipment

Use two local fruit solids whose material descriptions read **apple** and **pear**. Give both solids the same **Pie Fruit** material tag with `material edit <id>` and `material set tag <pie-fruit-tag-id>`. The setting toggles membership, so inspect each material first. Keep their lots untagged for this recipe. A builder can establish opening stock with `loadcommodity 1kg <apple-solid-id>`, and likewise for pear and sugar. Supply water in an open kitchen jug, one sheet of pastry per pie, and an oven item whose prototype carries the **Baking Oven** tool tag. A grown, purchased or crafted supply works the same way once it reaches the kitchen.

### Build the pie the customer will see

Create a component using the following settings. The four bites and shelf lives are this bakery's choices. The pie's own defaults leave the filling role empty until a baker supplies fruit.

```text
comp edit new preparedfood
comp set name MarketFruitPieServing
comp set scope whole
comp set bites 4
comp set hunger 4
comp set quality 0.08
comp set stale 86400
comp set spoil 259200
comp set stalemult 0.5
comp set spoiledmult 0
comp set short a glazed {ingredient:filling} pie
comp set full A crimped crust encloses a layer of {ingredient:filling}. Syrup glistens in the vents.
comp set taste The crust gives way to soft {ingredient:filling} and a little caramelised sugar.
comp edit submit
```

Approve the component with `comp review <component-id>` and `accept edit`. Create an item with `item edit new`, unique name `market_fruit_pie`, noun `pie`, a plain base short description, a suitable food material, size, weight and full description. Attach the Current component with `item set add <component-id>` and give the item Holdable. Run `item validate`, submit with `item edit submit`, then review and approve the item. Use this prototype as a recipe output. A copy loaded straight into a shop has no recipe-supplied filling. If the shop needs to sell the player's actual pear pie, put that cooked item into stock. [Item authoring](Item_Authoring_Guidelines.md) · [Shops and stock](Shop_and_Banking_Builder_Guide.md)

### Write one recipe for either harvest

Replace angle brackets with records in your world. Use a one-character Boolean availability prog such as the stock `AlwaysTrue` for a public recipe. This example uses one pastry sheet, 400 g of one qualifying fruit, the bakery's cup of sugar and 50 mL of water. Each list starts empty on a new recipe.

```text
craft edit new
craft set name Bake fruit pie
craft set category Bakery
craft set blurb Bake a crimped pie with the fruit in season.
craft set action baking a fruit pie
craft set progress a fruit pie in the making
craft set appear <availability-prog>
craft set check 1 <cooking-skill> Normal
craft set threshold Failure
craft set input add simple
craft set input 1 item <pastry-sheet-prototype-id>
craft set input 1 quantity 1
craft set input add commoditytag
craft set input 2 material <pie-fruit-tag-id>
craft set input 2 weight 400g
craft set input add commodity
craft set input 3 material <sugar-solid-id>
craft set input 3 weight 200g
craft set input add liquid
craft set input 4 liquid <water-id>
craft set input 4 amount 50ml
craft set tool add tag
craft set tool 1 tag <baking-oven-tag-id>
craft set tool 1 room
craft set product add cookedfood
craft set product 1 item <market-fruit-pie-prototype-id>
craft set product 1 quantity 1
craft set product 1 ingredient add 1 pastry
craft set product 1 ingredient add 2 filling
craft set product 1 ingredient add 3 sweetener
craft set product 1 ingredient add 4 liquid
craft set phase add 20 "@ line|lines a pie dish with $i1 and fold|folds $i2 into the shell."
craft set phase add 60 "@ moisten|moistens $i3 with $i4, glaze|glazes the crust and slide|slides the pie into $t1."
craft set phase add 0 "@ draw|draws $p1 from $t1." "@ scrape|scrapes a scorched crust from the dish at $t1."
craft set failphase 3
craft show
craft edit submit
```

Approve with `craft review <craft-id>` and `accept edit`. Players can now use `cook list`, `cook view Bake fruit pie`, `cook preview Bake fruit pie` and `cook begin Bake fruit pie`. The cooking list recognises a cooked-food product on the recipe. The category “Bakery” simply helps organise the crafts. If two fruit piles qualify, preview the batch and keep the intended fruit within reach for this order. A single commodity input takes its mass from one qualifying pile. A mixed apple-and-pear pie would need a slot for each fruit.

| Customer's experience | Apple batch | Pear batch |
| --- | --- | --- |
| Sees the pie on the counter | a glazed apple pie | a glazed pear pie |
| Examines the pie | “A crimped crust encloses a layer of apple.” | “A crimped crust encloses a layer of pear.” |
| Takes a bite with `eat pie` | “The crust gives way to soft apple and a little caramelised sugar.” | “The crust gives way to soft pear and a little caramelised sugar.” |

Both pies have the same prototype. Examination also shows the remaining bites and, when applicable, the freshness state. To use whole orchard fruit as prepared items instead, tag the apple and pear **item prototypes**, switch input 2 to a `tag` input with a count, and give their PreparedFood components default entries `ingredient add filling apple` and `ingredient add filling pear` respectively. This keeps the role and all three templates working when fruit later comes from a forager or market stall.

For a menu where each variety has its own tasting note, keep the single recipe and change its product to `progcookedfood`. Give the apple and pear pie prototypes different PreparedFood profiles. The apple profile might say “Tart apple cuts through the buttery crust”, while the pear profile says “Soft pear gives the filling a floral sweetness”. Set the product's `prog` to a selector that reads the fruit in consumed input slot `"2"` and returns a freshly loaded sample of the matching prepared-food prototype. The product takes the prototype from that sample, creates the actual pie, and transfers the mapped ingredients. Use a purpose-loaded sample because the selector's returned item is normally deleted. Keep the original single-profile recipe when substituting the fruit word gives all the variation you need. [Craft product progs and input dictionaries](Crafting_System_Builder_Workflows.md#fulfil-a-pottery-order-with-a-prog-product)

## The savoury pie — one baker or a kitchen brigade

The inn serves a meat pie in brown sauce. It can sell exactly the same finished pie whether a lone baker does the work or the pantry, stove and bakehouse divide the orders. Create a second whole-item PreparedFood component for the finished pie. Give it its own nutrition and shelf life, a short template such as `a deep-crusted meat pie`, and a taste such as `The {ingredient:meat} is tender beneath a savoury crust.` Carry the role **meat** all the way to the plate.

### One craft for a small kitchen

Open a new recipe using the fruit pie's shell. Give it five inputs: **1** flour (250 g commodity), **2** butter (80 g commodity), **3** water (50 mL liquid), **4** chopped beef (200 g commodity), **5** stock (100 mL liquid). Give both the beef and stock descriptions that read naturally in the dish. Use a stove and oven as room tools 1 and 2. Use one `cookedfood` product pointing to the savoury pie, with ingredient mappings `1 pastry`, `2 pastry`, `3 pastry`, `4 meat` and `5 sauce`. On that draft the phases can read:

```text
craft set phase add 20 "@ rub|rubs $i2 into $i1 and use|uses $i3 to bring the pastry together."
craft set phase add 25 "@ brown|browns $i4 in a pan on $t1."
craft set phase add 20 "@ reduce|reduces $i5 in the pan on $t1 to make the sauce."
craft set phase add 60 "@ cover|covers the filling with pastry and slide|slides the dish into $t2."
craft set phase add 0 "@ draw|draws $p1 from $t2." "@ lift|lifts a collapsed, burnt pie from $t2."
craft set failphase 5
```

Here one check decides the baked result. Browning and making the sauce are distinct actions a player sees. The pantry has no browned meat or sauce to sell from this batch. If the baker should be able to leave and resume this job, toggle `craft set interruptable` on the new draft.

### Separate recipes for a staffed inn

Split the job where the business actually hands off stock. Make one approved prototype per intermediate and give each its own PreparedFood profile and useful shelf life. In this version the sauce is a thick, portioned food item that carries its stock ingredient forward. A pourable sauce sold by the bottle would instead use the filled-vessel `liquid` product and a downstream liquid-volume input.

| Recipe and station | Inputs and ingredient roles | Finished stock per batch |
| --- | --- | --- |
| Roll pastry, pantry bench | 250 g flour, 80 g butter and 50 mL water, each mapped to `pastry` | One pastry sheet, also suitable for the fruit recipe. |
| Brown beef, stove | 200 g chopped beef, mapped to `meat` | One browned-beef portion. Its internal `meat` entry will identify the meat in the final pie. |
| Reduce stock, stove | 100 mL stock, mapped to `sauce` | One portion of thick brown sauce. Keep the source vessel available for the next batch. |
| Assemble a meat pie, bench | One sheet, one browned portion and one sauce portion, each a `simple` input for its approved prototype | One unbaked pie. Use a cookedfood product so it receives ingredients from all three intermediates. |
| Bake a meat pie, oven | One unbaked pie as a `simple` input, with the oven as a room tool | One finished savoury pie using the same prototype as the all-in-one recipe. |

At **assembly**, add three `simple` inputs by prototype in the order sheet, browned beef, sauce. Require one of each. The bench worker produces something another player can pick up, store and take to the oven:

```text
craft set product add cookedfood
craft set product 1 item <unbaked-pie-id>
craft set product 1 ingredient add 1 pastry
craft set product 1 ingredient add 2 meat
craft set product 1 ingredient add 3 sauce
craft set phase add 20 "@ lay|lays out $i1, spoon|spoons in $i2 and cover|covers the meat with $i3."
craft set phase add 0 "@ crimp|crimps the edges of $p1 for the bakehouse." "@ gather|gathers up the torn pastry and spilled filling."
craft set failphase 2
```

For example, on the **baking** recipe, after setting its name, availability and skill, enter:

```text
craft set input add simple
craft set input 1 item <unbaked-pie-id>
craft set input 1 quantity 1
craft set tool add tag
craft set tool 1 tag <baking-oven-tag-id>
craft set tool 1 room
craft set product add cookedfood
craft set product 1 item <finished-savoury-pie-id>
craft set product 1 ingredient add 1 pie
craft set phase add 60 "@ slide|slides $i1 into $t1 and close|closes the oven."
craft set phase add 0 "@ take|takes $p1 from $t1." "@ clear|clears the burnt pie from $t1."
craft set failphase 2
```

The input slot is called `pie` here. The unbaked pie already holds `meat`, `pastry` and `sauce` entries, and those names survive this handoff. A plain `simple` **product** at assembly would load the unbaked prototype with its defaults and lose the batch's history. Set the intermediate's nutrition and whether it should be appealing raw deliberately. A prepared-food intermediate is edible.

A brigade can make pastry before the market opens, buy browned meat from another kitchen, or assign a different baker to the oven. Each recipe can fail independently. A burnt final pie costs a stocked unbaked pie, while a failed sauce reduction leaves the separately stocked pastry available. Publish only the routes you want players and employees to use. [Staffing an inn kitchen](Hospitality_Builder_Guide.md)

## Serving size and good meals

Give a prepared food the nutrition of **one full serving**. Eating one quarter delivers one quarter of the serving's water, alcohol and thirst change. Quality and freshness scale its satiation. Two loaves with the same profile can satisfy different amounts of hunger at different grades while both cost the same amount of thirst. A liquid's corresponding values are per litre.

To reward good meals, use `editstaticconfig WellFedMinimumSatiation`. Choose a positive threshold in your world's food points. A useful first trial is a quarter of what a typical character consumes in a local day. Zero disables the feature. Test a fresh Good meal on a character with room to eat. Check `score` and `health`, then compare stamina recovery outside combat. See [Well Fed](../Crafting/Food_and_Cooking_System.md#well-fed) for duration, grade and expiry settings.

## Kitchen techniques

Use `merit edit new "Craft Specialisation" "Pastry Cook"` and inspect the current recipe first. Each technique applies to one revision of the craft. The product number is the position in the recipe's success list, starting at 1. Review the technique after approving a new revision. The following examples use illustrative IDs.

| Example setting | What to check |
| --- | --- |
| `merit set finish 123 1 VeryGood` | The first cooked food rises by one grade up to Very Good. An Excellent result stays Excellent. |
| `merit set recovery 124 1 100g` | The first measured commodity can use up to 100 g of trimming loss. Use one source item and account for every product. A half-condition input caps that recovery at 50 g before allowing for by-products. |
| `merit set kitchen 125` | A cook can combine clean, unbitten partial servings on a weighed food input. Use a single cooked product that keeps the ingredients' effects. Set `StaleIngredientQualityPenalty` to 1 if ordinary stale ingredients should lower a dish by one grade. A kitchen specialist can offset one grade of this loss. |
| `merit set substitute 125 456 457` | If 456 is the permitted portion prototype, a remnant of 457 may contribute to the combined weight. Repeat to remove that alternative. This neither authorises an entire substitute item nor permits spoiled food. |

## Assessing drinks

Try `smell cup`, `assess cup on table` and `taste cup` at an open vessel within reach. Smelling and assessing leave the contents alone. Tasting swallows up to 5 mL, with the usual drinking consequences. Assessment can suggest alcohol strength, dilution or age where the aroma provides evidence. No result guarantees safety.

Set `BeverageAssessmentTrait` to a trait ID to use that skill for trained characters. Others use the ordinary spotting check. Zero selects the fallback for everyone. Configure a `Liquid Sense` merit with `merit set stages 1` for a one-step advantage. Repeating these checks grants no skill training. Supply appropriate detailed and vague smell and taste descriptions on liquids with perceptible traits. A weak trace can yield only a vague description. An imperceptible ingredient stays hidden.

## Shelf life, leftovers and preserved stock

**Yesterday's ingredients in today's pie.** Cooking loads a new prepared-food item with a new age and the output profile's stale and spoiled thresholds. It can carry forward ingredient history and eligible effects. An old pastry sheet does not give the finished pie its age or automatically lower its nutrition. A recipe that must reject stale stock needs an eligibility rule capable of checking the actual ingredient. A simple prototype or commodity material match alone cannot express that policy. Specify known dietary facts on the output where appropriate. A dish name alone establishes neither allergens nor suitability.

**The counter and the cool room.** The fruit pie's `stale 86400` and `spoil 259200` mean one and three days of effective age from creation. A stale pie with `stalemult 0.5` supplies half its normal satiation. A spoiled pie with `spoiledmult 0` gives no satiation. Players can still encounter the item. Adjust nutrition and any stale-eat behaviour separately. Refrigerators can slow effective ageing: on the refrigerator component, `comp set poweredclosed 25%` makes the closed, powered storage rate one quarter of normal. Configure its open and unpowered rates as well. Moving a pie into cold storage slows subsequent ageing.

**A forager's berries and a merchant's ration.** Give the berry prototype Stackable and PreparedFood with `scope stack` and `bites 1`. A harvested stack of six berries can feed six one-bite servings. For travel stock, make a distinct prepared-food product for a drying or baking craft. A ration profile with `stale 604800` and `spoil 2592000` keeps for seven and thirty effective days respectively. The merchant can price that extra shelf life, and the player can tell the durable ration from a fresh berry or pie. Set a plausible input mass, finished weight and yield for the process.

**Choose the prepared-food clock.** Use `editstaticconfig PreparedFoodClock` and save one of the following values. Restart for changes to take effect.

- `RealTime` is the default and includes time while the server is down.
- `RunningTime` counts elapsed server time, including time when the food is unloaded or its owner is offline. Clean shutdown saves progress. A crash can lose progress since the last periodic checkpoint.
- `GameTime 1` follows calendar 1 and its clock. Advancing it ages food. Turning it back cannot restore freshness.

**Choose storage by tag.** In `editstaticconfig PreparedFoodStorageRates`, enter one rule per line and restart. For example, `container "Bread Box" 0.75 Bread` slows tagged bread inside a tagged box. `room Cellar 0.5` halves the rate for food stored there, including in ordinary containers. Use existing tag names or IDs, and omit the final tag to affect all prepared food. The rate ranges from 0 to 100, with 0 pausing ageing and 1 giving ordinary ageing. The nearest applicable container wins. Its own refrigeration settings take precedence at that level, then the first matching tag rule applies. Room rules affect goods left there, excluding items carried through the room. The empty default keeps ordinary container behaviour.

**Check the actual lot.** A FutureProg can read `@item.isperishable`, `@item.freshness` (fresh, stale, spoiled or empty), `@item.wholefood`, `@item.ageingrate`, `@item.freshlife` and `@item.usablelife`. The last two are effective durations and can be null when there is no known deadline. `suitablefood(@items, true)` selects whole, unspoiled food in order of shortest remaining usable life. Use `false` for fresh food only. Limit the candidates to goods the recipient may take before issuing anything. [Shop freshness policies](Shop_and_Banking_Builder_Guide.md#sell-and-replenish-perishable-goods) apply separate sale and receipt limits.

**Raw commodity stores.** A pile of chopped meat uses commodity spoilage rules. Admins can inspect existing rules with `commodityspoilage list`. For a store selling a particular cut, create a rule with `commodityspoilage new ButchersCutSpoilage`, set `material <raw-beef-solid-id>`, `tag <chopped-meat-pile-tag-id>`, `resultmaterial <spoiled-meat-solid-id>`, and `seconds 2 days` using `commodityspoilage set`. Inspect it with `commodityspoilage show ButchersCutSpoilage` and enable it with `commodityspoilage set enabled true`. Set the matching `piletag` on recipes buying that cut. For the untagged beef used earlier, choose stock and rule criteria suited to the wider material match. [Gathering and commodity production](Primary_Production_and_Agriculture_Builder_Guide.md)

## Common kitchen problems

| What the builder sees | What to inspect |
| --- | --- |
| The pie reads “a glazed pie” or has the wrong filling | Inspect the actual input, its ledger role and the product's ingredient mappings. A directly loaded pie has only the component defaults. A prepared pear with an existing role of `fruit` will keep that role through cooking. |
| The cook has sugar but the recipe still asks for it | Check the solid ID, pile tag and mass of a single eligible lot. A stack of sugar packets is an item supply and needs a counted input or an unpacking recipe. |
| The bakery can make the pie but the kitchen cannot list its bottled sauce | `cook` filters by food product. Use `craft` for a recipe whose only result is a filled vessel. |
| The cook loses an ingredient on a failed bake | Check when its input token first appears. If it has already gone into the batch when the check fails, decide what the failure should produce, such as burnt scraps. |
| A kitchen-made pie names the ingredients but feeds someone too little | Check the output serving, bites, quality and freshness multipliers. A detailed ingredient list does not set serving nutrition. |
