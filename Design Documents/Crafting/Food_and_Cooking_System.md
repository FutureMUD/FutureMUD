# FutureMUD Food And Cooking System

## Scope
This document describes the current new-style food system centred on `PreparedFood`, recipe-initialised prepared foods, and the `cook` command facade over crafts.

The legacy `Food` component still exists for old content. It is intentionally not mutated by the prepared-food implementation.

## Runtime Model
`IPreparedFood` extends `IEdible` and is implemented by the `PreparedFood` item component. The same component is used for:

- directly loaded food items such as apples, berries, summoned bread, shop stock, and forageable prototype yields
- foods created by crafts through `CookedFoodProduct`
- prepared foods later used as ingredients in another cooking craft

Direct foods are complete as soon as their ordinary item prototype is loaded. They store base nutrition, bites, serving scope, taste/short/full templates, a default ingredient ledger, default drug doses, quality scaling, shelf life, stale/spoiled behaviour, and liquid absorption limits on the component prototype.

Recipe-created foods still load an ordinary prepared-food item prototype. The craft product then appends ingredient ledger entries, drug doses, liquid contributions, and approved transferable effects from the craft inputs. The product is an initializer, not a second food implementation.

`CookedFoodProduct` can optionally remove input drugs and transferable food effects while still recording the consumed ingredients. This is intended for processes such as boiling, filtering, or otherwise purifying food and liquids before they become the final prepared food. The flag is off by default so ordinary recipes preserve ingredient doses and effects.

## Serving Scope
Prepared food has two serving scopes:

- `WholeItem`: one item is one food serving, such as one apple, one loaf, or one muffin.
- `PerStackUnit`: each stack unit is one serving, such as berries, nuts, mushrooms, roots, or ration pieces.

The eating path allows `PerStackUnit` prepared foods to be eaten from a stack without first splitting off a single item. Nutrition, bites, drug dose delivery, and serving depletion are per stack unit. When the current unit is fully eaten, the stack quantity is decremented and the next unit starts with a fresh bite count.

### What a portion does

Eating uses the consumed bites divided by the original bite count. Quality and freshness multiply **satiation**. Water and alcohol measure the portion's contents, and thirst relief or salt cost belongs to the serving. None of these three scales with grade or age. An inedible remnant earns no meal credit. The `GeneralBonusLevel` settings for hunger, thirst and intoxication are penalty magnitudes. The engine subtracts their absolute values independently, including for older worlds that stored negative penalties. Ordinary check staging still applies after combining bonuses and penalties.

### Well Fed

Set `WellFedMinimumSatiation` above zero to enable the benefit. The default is zero. Both ordinary and silent eating credit the lesser of the served satiation and the actual increase accepted by the character. Only fresh prepared food graded Good or above qualifies. Each portion has its own `WellFedMealHours` window, one local game hour by default. Stomach overflow, a drink or an extra bite after the character is full cannot complete a meal.

The highest grade that supplies the entire threshold wins. For example, a half share of Good and a half share of Great qualify at Good. A successful meal spends the accumulated credit and starts a single effect visible in `score` and `health`. The Good, Very Good and Great or higher defaults are four, six and eight game hours respectively, configured with `WellFedGoodHours`, `WellFedVeryGoodHours` and `WellFedGreatHours`. A further meal can extend the remaining time. Bonuses never stack. The default `WellFedStaminaBonus` of 0.10 gives 10% extra stamina recovery outside combat. Entering combat suppresses the multiplier.

Both portion credit and the benefit are saved effects. A local clock sets their real-time duration. With a matching calendar, login also checks elapsed game time against the original deadline. The usual saved timer applies in a world without that calendar.

## Freshness
Prepared food stores `CreatedAt`, optional stale and spoiled timers, stale/spoiled nutrition multipliers, and stale/spoiled drug doses. Freshness is evaluated lazily at consumption and display time.

`FreshnessAssessment` reports the current stage, remaining effective fresh and usable durations and the current ageing rate. Equality with a stage boundary enters the new stage. A known profile without a deadline has no upper limit. A missing assessment cannot fulfil an explicit promise. For composites, use the worst stage and earliest applicable deadlines. Existing commodity spoilage deadlines and owned liquid mixtures keep their native clocks and transformations. Biological decay maps Fresh to fresh, Recent to stale and later stages to spoiled. Its unpredictable lifetime cannot establish a positive minimum.

Prepared food persists accumulated `effectiveAgeSeconds` and an `ageClockTicks` anchor in component XML. Legacy saves use the last UTC resolution as the anchor and preserve accrued age. Splits copy it and compatible merges keep the older age. Resolve the elapsed interval at the old rate before a change in storage. The [clock and storage settings](../Builder%20Guides/Food_Cooking_and_Preservation_Builder_Guide.md#shelf-life-leftovers-and-preserved-stock) apply only to prepared food.

The world clock starts on the UTC tick scale. A single `FoodAgeCheckpoints` row persists progress for running-time and calendar worlds, periodically and at clean shutdown. A calendar high-water mark prevents charging the same interval twice after a backward adjustment. Returning to real time includes downtime from the saved checkpoint. Selecting running time cannot reconstruct historical uptime or reverse past deterioration. Audit opening stock separately before changing clocks.

A cooked product starts at the age of its newly created output. Cooking a prepared ingredient carries its ingredient entries forward, including their existing non-empty roles. Its accumulated age and stale/spoiled timers do not transfer to the new dish.

By default, stale food is less useful nutritionally and spoiled food can be made nutritionally worthless. Builders can make stale or spoiled food actively harmful by configuring stale drug doses or a stale-eat FutureProg.

## Taste And Description Templates
Prepared food renders taste, short-description, and full-description templates lazily against the live item. This matters for direct `loaditem`, spell-created items, shop stock, and FutureProg-created variants because item variables may be applied after component construction.

Supported template tokens include:

- `{quality}`
- `{freshness}`
- `{primary}`
- `{ingredients}`
- `{additives}`
- `{ingredient:<role>}`
- `{var:<definition name>}`
- `{bites}`
- `{servings}`

The `{var:...}` token reads the parent item's `IVariable` component at render time.

## Drugs And Liquids
Prepared food can carry ingested drug doses from three sources:

- default profile doses authored on the component prototype
- recipe-propagated doses from prepared-food or liquid inputs
- later liquid exposure absorbed by the prepared food

Food and liquid drinking both use the shared ingested-dose helper. Only drugs that support the `Ingested` vector are delivered by eating or drinking.

Liquid exposure is handled before ordinary surface contamination. Prepared food absorbs up to its configured limit and turns absorbed liquid into ingredient ledger entries and ingested-capable drug doses. Any overflow continues through the item's `SurfaceLiquidState`, which is also the source for transferable liquid and residue entries consumed by recipe-created foods.

Cooking recipes that enable `CookedFoodProduct` purification omit propagated drug doses from prepared-food and liquid inputs and suppress `IIngredientTransferEffect` transfer from consumed item inputs, including the transient surface-contamination transfer adapter. The output prototype's own default profile doses and stale doses are still honoured.

## Cooking Crafts
Cooking uses the existing craft system. `CookedFoodProduct` is a craft product type that loads a prepared-food item prototype and initializes the same runtime component from consumed craft inputs.

`ProgCookedFoodProduct` extends that contract for generalized recipes. Its FutureProg receives the same consumed item and liquid dictionaries as `ProgProduct`, returns one or more prepared-food items, and uses each returned prototype as the target for the normal cooked-food ledger transfer. The pre-industrial catalogue uses this product to group rows by scope, kind, family, and source material, reducing craft count without losing a craftable path for any prepared-food row. The selector may return a scalar item for ordinary household work or a collection when one craft deliberately creates several prepared servings; each selected result receives the same ingredient, liquid, and transferable-effect handling.

`LiquidProduct` is the companion craft product for recipes that should create an item and fill its liquid-container component with a concrete liquid at completion time. It is used by stock beverage, broth, and condiment crafts where the product is an amphora or similar vessel already containing beer, wine, broth, or sauce. It validates that the target item has a liquid container, the target liquid exists, and the configured volume can fit.

Builders can use:

- `cook list`
- `cook <recipe>`
- `cook begin <recipe>`
- `cook resume <progress item>`
- `cook view <recipe>`
- `cook preview <recipe>`

The `cook` command only filters and dispatches cooking crafts. Tools, phases, echoes, checks, availability progs, and interruption behaviour remain ordinary craft behaviour.

### Measured ingredients and changes of wrapper

A whole-item prepared food may supply an exact-material commodity input when a builder explicitly identifies a matching `portion` prototype. By default one item must cover the requested weight. Consumable mass is prototype mass times remaining servings. Surface liquid is apportioned separately. The source and the reserved cut keep their respective fractions, quality, effective age and ingredient information. A saved limit prevents a partial serving from refilling to the original number of bites. Taking a bite makes that piece ineligible for further clean cuts. Spoiled pieces are rejected even if they spoiled during a pause.

An intact fresh or stale prepared serving passes `wholefood` and the FutureProg item property `iswholefood`. Damage, a cut, a bite or spoilage disqualifies it. A simple `preservefood` product may rewrap an intact serving with the same food component and weight. This carries the original recipe and effective age. A separate mode opens one undamaged timed package into an equal weight of perishable food. Its expiry follows the shorter of the package's remaining life and the normal life of the contents. Neither operation assigns a newly rolled grade. Ordinary cooking continues to start the resulting dish's own ageing clock.

### Specialising in selected crafts

The [merit editor](../Builder%20Guides/Merits_Flaws_and_Knowledges_Builder_Guide.md#action-magic-and-special-purpose-rules) binds each Craft Specialisation to the current craft revision. A revision change requires the builder to review the grant. Product techniques also store the selected success product ID. They run when a successful final phase creates its products.

- Finish raises a specified cooked food by one grade up to a ceiling. Better results retain their grade.
- Recovery increases a measured commodity yield from a single item, bounded by remaining input mass after the normal yields and by-products. Damage reduces the possible recovery. Duplicate techniques cannot multiply the allowance.
- Kitchen offsets one grade of stale loss on eligible cooked food. `StaleIngredientQualityPenalty` is zero by default. A positive setting lowers a dish once when stale food is used. It does not penalise every stale cut separately.

For a single non-purifying cooked product, a kitchen specialist can meet a measured ingredient requirement with several unbitten partial servings of the primary prototype and explicitly allowed alternatives. Every source must be reachable, usable and available for the same job. Reservations name every source and save each cut separately. The unneeded remainder stays behind. Spoiled or bitten pieces cannot be used. The input keeps the active doses at its current freshness and the proportion taken from each source. A cooked batch shares inherited doses across its output servings, including a collection selected by a prog.

### Inspecting a drink

`smell` and `assess` use smell. `taste` uses taste and swallows up to 5 mL using the ordinary drink path. See the [builder guide](../Builder%20Guides/Food_Cooking_and_Preservation_Builder_Guide.md#assessing-drinks) for access and settings.

## Foraging And Direct Creation
Forageable item yields do not need a new forage process. Point the `Foragable` at a prepared-food item prototype, and the normal forage item-loading path produces usable food. Foragables can also produce commodity piles by specifying a material, optional commodity tag, and weight expression; this is useful for raw harvested foodstuffs that should enter craft and spoilage chains as commodities instead of full item prototypes.

Likewise, FutureProg `loaditem`, spell `createitem`, shop prototype loading, and direct builder load all work with prepared food because the item prototype itself owns a complete food profile.

## Stock Data
`CookingSeeder` installs starter content:

- direct prepared-food component profiles
- direct apple, berry, mushroom, muffin, and baked-apple item prototypes
- stackable per-unit berry and mushroom examples
- stock cooking and forageable food tags
- a sample `bake apple` craft with `CookedFoodProduct`

The package is idempotent and tracks its own records by stable component names, item short descriptions, tags, and recipe names.

The antiquity food and beverage package is intentionally not in `CookingSeeder`. It runs through the `ItemSeeder` rework path and assumes `AnimalButcherySeeder` output tags are already present. That package seeds grain, pulse, fruit, oilseed, meat, preservation, broth, beverage, condiment, and culture-gated foodway chains using commodity tags and `PreparedFood` recipe products. The culture foodway suite includes both staple dishes and luxury preparations that require spices, honey, oil, brined fruit, garum-style sauce, broth, or multi-stage cooking. The twelve culture dish families use one `ProgCookedFoodProduct` selector craft each; the selector chooses the culture-specific prepared-food prototype and the inherited `CookedFoodProduct` logic transfers the consumed ingredient ledger and effects. The two shared fruit dishes remain direct cooked-food recipes, while culture beverage amphorae remain explicit morph-vessel crafts. It also seeds builder-owned `CommoditySpoilageRule` rows so raw and prepared meat commodities can spoil into rotten-food commodities without requiring static JSON configuration.


## Magical substance integration

Prepared food retains magical liquid ingredients independently of ordinary drug doses. Consumption uses the bite fraction; cooked-food output distributes inherited magic across the output quantity. Removing drugs and food effects also removes magical ingredients. See [Magical Substances](../Magic/Magical_Substances.md).
