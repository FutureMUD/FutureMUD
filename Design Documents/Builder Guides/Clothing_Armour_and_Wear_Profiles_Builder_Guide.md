---
slug: clothing-armour-and-wear-profiles
category: Items
summary: Build garments that fit and layer, choose where armour protects, and equip a town watch recruit. Compare a ring for any finger with a bracer made for the left wrist.
---

# Clothing, armour and wear profiles

A quartermaster needs to answer three questions about a recruit's mail shirt. Where does it hang on the body? Can the recruit put it on over a padded jack? What happens when a blow lands on one of the places it covers? FutureMUD gives each question a separate setting. The same linen shirt can therefore fit several recruits, two shirts can share a cut but offer different protection, and a helmet can cover the forehead while leaving the chin exposed.

## Start with the body and the garment

| Builder record | What it decides |
| --- | --- |
| Body prototype and its wearable locations | Which anatomical parts exist, which can carry worn items and what shape each has. Inspect the intended body with `bodyproto show <body>`. |
| Wear profile | One arrangement on the body. It identifies locations, what each location does, and how the arrangement reads in inventory. Several garments can share it. |
| Wearable component | Which profiles an item offers, which it tries first, how much space it takes at each location, whether it is bulky, and whether individual copies need fitting. |
| Armour component and armour type | Whether the worn item takes part in protection, and how it handles different kinds of incoming damage. |
| Item prototype and live item | The prototype gives the piece its noun, descriptions, material, physical size, mass and components. A live copy has its own wearer, current arrangement, fit and condition. |

Begin with `show wears`, `comp list wearable`, `show armours` and `comp list armour`. The wear-profile editor (`wearprofile` or `wp`) requires High Admin. The component and armour-type editors require Admin. Junior Admin can use the item editor. Use the IDs from your game wherever an example has angle brackets. [Building items and equipment](Item_Authoring_Guidelines.md) · [Body prototypes](Body_Prototype_Builder_Guide.md)

## Choose named locations or a shape and count

A **direct profile** names individual parts on its designed body. A left wrist can be mandatory and the adjacent left forearm optional. The engine looks for a wearable location that counts as each named part on the wearer. This lets related anatomies use the same cut where the parts correspond. Choose direct when the side matters or when an edge such as a cuff, hem or helmet rim needs its own rule.

A **shape profile** asks for a number of locations of a particular shape. A ring can request one finger, a pair of cuffs two wrists. The engine takes matching locations with the fewest items already worn there first. A ring might land on a different finger the next time it is put on. If players should choose the left or right ring finger by name, give the wearable two direct profiles, one for each arrangement.

**Mandatory** means the item needs that part, or the full count for that shape, to be worn. **Optional** means the garment covers the matching locations available. A shirt can require the torso but still dress a wearer missing a hand. Optional coverage still consumes layer space wherever it lands. For a pair of cuffs that genuinely needs both wrists, make the count of two mandatory. Give every design a meaningful required attachment.

Use `wearprofile list part +shirt` for direct profiles matching “shirt”, `wearprofile list shape +ring` for shape profiles whose name or description mentions rings, and `wearprofile show Helmet` to inspect one. Read the location table, including its flags. The profile name alone cannot tell you whether a helmet covers the cheeks.

### Scoping the role of each location

| Flag in the profile | When to use it |
| --- | --- |
| Mandatory | The item needs this anchor to fit. A left-hand bracer needs its left wrist. |
| Prevent Removal | An outer item at this location must come off before a covered item can be removed. A close-fitting sleeve can block a shirt cuff. |
| Transparent | Allows an item underneath to remain visible through this location. A narrow shoulder strap can leave a shirt visible while still occupying the shoulder. |
| No Armour | Excludes the location from this item's worn-armour calculation. A fastening strap can occupy a location that the protective panel does not cover. |
| Covers Sever | Conceals the visible absence of a severed part. Consider a long, closed sleeve separately from a bare cuff. |

The commands are `wearprofile set add <part-or-shape>`, `wearprofile set remove <part-or-shape>`, and `wearprofile set set <part-or-shape> <flag> true|false`. The second `set` selects the entry inside the profile. The flag names are `mandatory`, `preventsremoval`, `transparent`, `noarmour` and `hidessevered`. Shape entries also accept `count <number>`. A newly added entry starts optional, opaque, armour-allowing and removal-preventing. Set the intended values and read them back with `wearprofile show`.

For a new arrangement use `wearprofile new direct|shape <name>`, then `wearprofile set body <body-id>` before adding locations. Creation also supplies a Current wearable component named `Wear_<name>` with spaces replaced by underscores. Give the profile a useful `description`. The `inv` phrase starts the inventory line, while `action1st`, `action3rd` and `affix` supply phrases such as “strap”, “straps” and “on”. `empty` toggles whether a container must be empty to wear it in this arrangement. Check the result with `wearprofile show` and finish with `wearprofile close`.

Wear profiles are shared and edited directly. An item revision does not give its profile a private copy. For a different cut of an issued garment, give the cut a fresh profile, put it on a separate wearable component, then revise the item that should use it. Changes to the underlying anatomy have their own impact preview and startup workflow. [Safely changing a body already in use](Body_Prototype_Builder_Guide.md)

## Layering, bulk and what people see

Dress from the skin outwards. Each item goes on top of what is already worn at its locations. The engine adds up each garment's **layer weight** independently at each part. A shirt, jack and mail shirt might consume 0.5, 1 and 1.5 units at the same shoulder, for a total of 3. A helmet on the scalp uses a separate allowance. See the world's limit with `show staticconfig MaximumLayerWeight` (stock setting 4). `comp set weight 0.5` on a Wearable sets this layer cost. `item set weight 350g` sets the physical mass carried by the wearer.

**Bulky** adds a second restriction. Two bulky items cannot occupy a location that is mandatory for both, even if their weights fit under the limit. Making the padded jack non-bulky lets it sit under bulky mail. Give it a realistic layer cost so several padded garments still take up space.

A wearable can offer alternatives. While editing the component, use `comp set add <profile-id>` for each arrangement, `comp set default <profile-id>` for the usual one, and `comp set remove <profile-id>` to withdraw one. A player holding the item uses `wear <item>` to try the default, then other available profiles if needed. To request one explicitly, use `wear <item> <profile>` with a distinctive lower-case single-word name or leading prefix. `inventory` shows the resulting arrangement. A covering garment can hide an inner item, and its Prevent Removal flags decide whether the inner piece can come off while it is covered. Leave a hand free for `remove <item>`.

`comp set hidden` toggles the garment's own display when looking at the wearer. Profile transparency controls what can be seen underneath. To let damage change the garment's behaviour, give the item a Destroyable component. On its Wearable, `comp set damage 0.25` then lets underlying items show when 25% or less of its hit points remain. `comp set waterproof 75%` keeps it waterproof while 75% or more remain. Without Destroyable, a waterproof garment stays waterproof.

For a magical or ceremonial restriction, `comp set prog <prog>` accepts a boolean eligibility prog taking character and item. Supply a matching text prog with `comp set failprog <prog>` to explain a refusal. An ordinary uniform can use normal wear rules even if only watch members can obtain it from stores.

## Decide whether individual pieces need fitting

An item's physical size is useful for carrying and storage. Garment fit is a separate value on each copy. Check `show staticconfig EnableWearableSizing`. With this world setting enabled, turn fitting on for a specific wearable using `comp set sizing on`. Shared belts and issue rings can keep sizing off while tailored uniforms use it.

| Intended stock | Wearable settings or issuing command |
| --- | --- |
| A new jack fitted to its first wearer | `comp set sizing firstwear` and `comp set sizing initial unfitted`. The first successful wear records the fit. Avoid trying on a new recruit's issue yourself. |
| A rack of garments in standard sizes | `comp set sizing fixed` and, for one cut, `comp set sizing initial height 175cm weight 75kg`. Set measurement tolerances with `comp set sizing tolerance 15% 30%` (height first). |
| A game using numbered clothing sizes | `comp set sizing scalar <prog>` selects a character-to-number prog. `comp set sizing scalartolerance <divisor> <flat>` allows a difference of the wearer's size divided by the divisor, rounded down, plus the flat allowance. Use a numeric initial fit for fixed stock. |
| Issue one piece for a named recruit | Staff can use `resize <item> for <recruit>`. Players can `tailor <held garment> for <recruit>` with the configured Tailoring trait, a separate held sewing tool with the configured tag, and the recruit's consent where required. |

A **universal** fit skips measurement restrictions. An **unfitted** piece in first-wear mode takes a measurement. Both still need usable wear locations and room in the layers. For shops, crafts or NPC provisioning that supply a known fit when creating an item, the load-string option is `wearsize=`, for example `wearsize="height 175cm weight 75kg"`. [Garment sizing commands and loading](../Items/Item_System_Content_Workflows.md#garment-sizing-commands-and-loading)

## Decide what a protective piece does

A garment participates in worn-armour resolution when it has an **Armour** component and the selected wear profile covers the struck part with **No Armour** clear. A steel item description, bulky flag or opaque surface cannot supply an armour type. Conversely, a transparent location can still protect if its No Armour flag is clear. This matters for brows under an open helmet and straps around a guard's wrist.

For ordinary hits that consult worn armour, the engine works from the last item worn at the struck part inwards. Each applicable layer can be penetrated, stop the hit or pass damage on to the next layer. The item's actual material and quality can enter the type's calculations. Use `armour show Chainmail` to inspect an installed type. The following settings belong to the type.

| Armour-type setting | What to decide |
| --- | --- |
| `penetration <outcome>` | Minimum outcome for a successful penetration comparison to bypass the layer. |
| `dissipate <channel> <damage-type> <formula>` | Amount remaining in each channel after dissipation. If all three reach zero the hit stops here. The remainder can damage the armour item itself. |
| `absorb <channel> <damage-type> <formula>` | What leaves this layer in each channel. Read the output as the amount passed inward. Compare two damage types on an established armour type before writing formulas. |
| `transform <from> <to> <severity>` | Converts the outgoing damage type at or below the specified severity. `transform <type> none` clears it. |
| `difficulty <bonus>` and `stacked <bonus>` | Difficulty contribution when the piece is uncovered or covered, respectively, if its Armour component applies penalties. |

These options follow `armour set` while editing an armour type. Choose `damage`, `stun` or `pain` for the channel. Reuse a Current Armour component from `comp list armour` when its type and penalty policy suit the item. To keep a type but change the component policy, create a component with `comp edit new armour`, give it a name, and use `comp set type <armour-type-id>`. Inspect `comp edit` before toggling `comp set penalties`. Optional maintenance uses `comp set condition on` and the component's `condition use` and `condition quality` formulas. Give repairers an appropriate in-game repair workflow if the setting expects equipment to wear out. A genuinely new protection model can start from `armour clone <type-id> <new-name>` or `armour edit new <name>`. Review its per-damage-type rules before issuing gear. [Combat and arenas](Combat_and_Arenas_Builder_Guide.md) · [Item damage and repair](Item_Authoring_Guidelines.md)

## Worked example — issue a town watch uniform

The watch issues a linen shirt for daily wear. Before patrol the recruit pulls on a quilted jack, a short mail shirt and an open-faced helmet. The quartermaster wants the padding and mail to work together, the recruit's face to remain visible, and the linen shirt to remain useful off duty.

### Choose the cuts and protection

Inspect the stock human profiles with `wearprofile show Shirt`, `wearprofile show Haubergeon` and `wearprofile show Helmet`. Compare the helmet with `wearprofile show Greathelm`. The stock Helmet requires scalp, back of head, forehead and both temples. The brows are optional and transparent. Cheeks, nose and chin are outside this profile. Read your local records if the game has customised them.

| Issue piece | Wear profile | Layer weight / bulky | Armour type | Item material |
| --- | --- | --- | --- | --- |
| Linen shirt | Shirt | 0.5 / no | Wearable alone | Linen |
| Padded jack | Shirt, using the same cut for the lining and sleeves | 1 / no | Heavy Clothing | A quilted textile or the game's heavy cloth |
| Mail shirt | Haubergeon | 1.5 / yes | Chainmail | Iron or steel |
| Open-faced helmet | Helmet | 1 / yes | Platemail | Steel |

The numbers are choices for this uniform. Its shared torso locations use 3 layer units, leaving 1 under the stock limit. The helmet and mail can both be bulky because their mandatory locations are separate. The jack and linen shirt share a profile but need different wearable components for their layer costs.

### Make the wearables and approve the items

Create the jack's wearable component. If `show staticconfig EnableWearableSizing` is enabled, include the three sizing lines below so each new jack takes its recruit's measurements on first wear. In a world without garment fitting, skip those three lines.

```text
comp edit new wearable
comp set name WatchJackWear
comp set add Shirt
comp set weight 1
comp set sizing on
comp set sizing firstwear
comp set sizing initial unfitted
comp edit
comp edit submit
```

The first profile added becomes the default. Read the profile, layer weight and bulky flag on `comp edit`. Review with `comp review <jack-wearable-id>` and `accept edit Approved for the recruit jack` on a reviewing account. Create `WatchShirtWear`, `WatchMailWear` and `WatchHelmetWear` with the profiles and weights from the table. Include sizing only on pieces the quartermaster fits individually. On the mail and helmet, use `comp set bulky` once on the new component. If a Current component matches all the settings, use its ID directly.

Find a Current Heavy Clothing Armour component using `comp list armour` and `comp show <id>`. Build the jack with the two component IDs. Use `show materials` for a solid material that exists in your game.

```text
item edit new
item set unique watch_padded_jack
item set noun jack
item set sdesc a blue quilted watch jack
item set material <cloth-material-id>
item set weight 2kg
item set size normal
item set add <approved-jack-wearable-id>
item set add <heavy-clothing-armour-component-id>
item set desc
```

In the editor enter “Rows of blue stitching hold the padding snug against the lining. The town badge is picked out in white thread on the left sleeve.” Finish with `@` on its own line. Check for a Current Holdable component and attach one if needed. Use `item validate`, `item edit submit`, `item review <id>` and `accept edit Approved for watch issue`. Check the Current revision with `item show <id>`.

Repeat the item sequence for the other three pieces. For the mail shirt and helmet, run `comp list armour` and inspect each candidate with `comp show <id>`. Look for armour type **Chainmail** for the mail shirt and **Platemail** for the helmet. Attach each Current Armour component with `item set add <component-id>` alongside that piece's Wearable. The linen shirt needs only its Wearable and Holdable. Give each piece a distinct noun and lookup name so the quartermaster can issue the right one even when the wearer owns two “shirts”.

| Unique name | Noun | Short description | Example physical mass |
| --- | --- | --- | --- |
| `watch_linen_shirt` | shirt | a plain linen watch shirt | 350 g |
| `watch_mail_shirt` | haubergeon | a short watch haubergeon | 7 kg |
| `watch_open_helmet` | helmet | an open-faced watch helmet | 2 kg |

### Dress and provision the recruit

Issue one copy of each Current prototype with `item load <unique-name>`, or stock them with the quartermaster. Have the recruit hold and wear each piece in turn.

If the jack uses first-wear fitting, have the recruit type `evaluate jack` while holding the newly issued copy. It should say “It has not been fitted.” Immediately after `wear jack`, evaluate that same jack again, before putting on the mail. It should now show the stored height and weight and tell the recruit whether it fits. If the jack is handed on later, the next recruit can evaluate it against their own measurements.

```text
wear shirt
wear jack
wear haubergeon
wear helmet
inventory
```

The mail is the outer torso layer. To change the shirt after a shift, free a hand, remove and stow the haubergeon, then the jack, then the shirt. The helmet can stay on because it shares none of those locations. If the mail refuses to go on, compare both components' bulky flags, their mandatory locations and the total layer cost where they overlap. Changing the item's mass will only change the load the recruit carries.

For a character who owns the kit, `outfit edit new WatchDuty` followed by `outfit set addworn` records what they are wearing. Do this while wearing just the issue pieces you want in the outfit. For a recruit **NPC template**, build a reusable outfit template. Create a fresh template and enter the pieces in dressing order.

```text
outfittemplate new WatchPatrolIssue
outfittemplate set item add shirt <linen-shirt-prototype-id> worn
outfittemplate set item add jack <padded-jack-prototype-id> worn
outfittemplate set item add mail <mail-shirt-prototype-id> worn
outfittemplate set item add helmet <helmet-prototype-id> worn
```

Attach it while editing the recruit with `npc set outfit add WatchPatrolIssue`, then submit and review the NPC revision. Use this four-piece outfit as the recruit's uniform in place of any existing coat-only issue that would add another layer. The same item prototypes can be sold as replacements or produced by an armourer's craft. [NPC outfits and recruits](NPC_Builder_Guide.md) · [Shop merchandise](Shop_and_Banking_Builder_Guide.md) · [Craft products](Crafting_System_Builder_Workflows.md)

## Smaller example — a ring for any finger

A watch member receives a silver service ring. The stock human `Ring` shape profile requires **one finger**, with transparent coverage. It leaves other items on that finger visible. Inspect with `wearprofile show Ring`. For a ring that everyone can share, use a Current Wearable with that profile and sizing off, or make a lightweight one as follows.

```text
comp edit new wearable
comp set name WatchServiceRingWear
comp set add Ring
comp set weight 0.1
comp edit submit
```

Approve it and build a Holdable silver item with noun `ring`, short description “a silver watch service ring” and this wearable. Give it the unique name `watch_service_ring` and submit and approve it as for the jack. With the ring held, `wear ring` uses one of the least occupied finger locations. A recruit missing one finger can still wear it on another. For a ring that must occupy the left ring finger, make a direct profile with `lringfinger` required instead.

## Smaller example — a bracer for the left wrist

The watch clerk wears a narrow leather bracer with a stiff panel over the left wrist and a fastening higher on the forearm. The panel protects the wrist. The strap occupies the forearm, leaves the sleeve visible and lets damage through there. A shape request for one wrist could choose the right wrist. Make a direct profile and identify the intended body's ID and part names with `bodyproto show <body>`. On the stock humanoid these are `lwrist` and `lforearm`.

```text
wearprofile new direct WatchLeftBracer
wearprofile set body <body-id>
wearprofile set description A left wrist guard with a narrow forearm fastening
wearprofile set add lwrist
wearprofile set set lwrist mandatory true
wearprofile set add lforearm
wearprofile set set lforearm transparent true
wearprofile set set lforearm noarmour true
wearprofile set set lforearm preventsremoval false
wearprofile set action1st strap
wearprofile set action3rd straps
wearprofile set affix on
wearprofile set inv strapped to
wearprofile show
wearprofile close
```

For a ceremonial guard with the same cut, use `wearprofile clone WatchLeftBracer ParadeBracer`. You are now editing ParadeBracer. Its body, locations, flags and inventory wording start as independent copies. Use `wearprofile set inv buckled over` to change the parade version. Attach its own generated wearable to the parade item. Use `wearprofile show WatchLeftBracer` to see the original wording on the service version.

Put the generated `Wear_WatchLeftBracer` and a Current Armour component using **Boiled Leather** on a Holdable leather item with noun `bracer`. Submit and review it as for the jack. Before issuing it, check both the profile and the finished piece.

1. Run `wearprofile show WatchLeftBracer`. The left wrist should show **Mandatory yes, No Armour no**. The forearm should show **Mandatory no, Transparent yes, No Armour yes, Prevent Removal no**. This lets the panel protect the wrist and the strap occupy the forearm without protecting it.
2. Run `item show <bracer-prototype-id>` and check that the Current revision carries `Wear_WatchLeftBracer` and the intended Armour component. Use `comp show <armour-component-id>` to confirm its type is **Boiled Leather**.

The clerk can now `wear bracer`. Someone without a matching left wrist cannot fasten it on the right. A right-wrist counterpart can be built with its own direct profile if the clerk's shop sells both.

When a finished piece behaves unexpectedly, start with the question it failed. **Wrong side or coverage** points to the active profile and actual anatomy. **Fits by itself but cannot be layered** points to bulk and layer units. **Another recruit cannot wear the same copy** points to its recorded fit. **Looks right but offers no protection** calls for checking the Current item's Armour component, its type, and the No Armour flag on the exact location.
