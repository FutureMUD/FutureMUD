---
slug: commercial-appraisal
category: Economy
summary: Configure appraisal skills, price estimates, counterfeit finishes, shop inspections and reports of undisclosed sales.
---

# Commercial appraisal and false quality

Commercial appraisal lets people judge ordinary worth and sometimes see through a deceptive finish. It is optional. A public asking price, the current bid and a lender's assessment all remain independent of an examiner's opinion.

## Quick start

For dated surveys, public price trends, supply work and trade routes, install [Market Knowledge](Market_Knowledge_Builder_Guide.md) after this package. It uses the same configured skill with separate checks. Ordinary item appraisal still works without it.

Install Core and either skill package. Select **Commercial Appraisal** in DatabaseSeeder once. This binds a skill, enables the feature and preserves the existing skill requirement, any custom check and any custom rules. It grants no character skills. If the world has several plausible traits, set `AppraiseCommandSkill` to the intended skill ID before installing.

Where the stock paper prototype can be identified, the installer creates two non-public paper skins and a disabled **Dress a sheet of paper** example. Inspect the recipe and set its visibility and use progs deliberately. No shop changes its policy automatically.

Existing games can configure the same static settings directly. Keep `AppraisalEnabled` false until the check, costs and optional shop rules are ready. Staff can run `appraise settings` to check the binding, XML, rule counts and discovery handler even before enabling the system.

| Setting | Default | Effect |
| --- | --- | --- |
| `AppraisalEnabled` | false | Opt in to commercial estimates, deceptive finishes and purchase inspections. Disabled worlds retain the existing appraisal command. |
| `AppraiseCommandSkill` | 0 | Skill trait ID used for commercial assessments. Zero leaves the examiner untrained. |
| `AppraiseCommandRequiresSkill` | false | If true, require a positive rating to make monetary estimates. |
| `AppraisalRules` | `<Appraisal />` | XML for ordinary values, aptitude, expertise and purchase policies. |
| `AppraisalDiscoveryProg` | 0 | Optional boolean FutureProg for a purchasing shop that later confirms an undisclosed overstatement. Zero disables reporting. |

## Player commands

| Command | Result |
| --- | --- |
| `evaluate roll` | Workmanship as you perceive it, condition and a rough or remembered value. |
| `appraise` | A quick survey of visible goods. Unknown values stay out of the subtotal. |
| `appraise roll` | Deliberate assessment of the selected item. Visible contents get a quick estimate. |
| `preview linen` or `preview 1kg flour` | The shop quote alongside an ordinary estimate where possible. |
| `appraise merchandise linen` or `appraise merchandise 1kg flour` | Examine purchasable stock under the ordinary shop access rules. A mixed selection gets a survey. |
| `auction preview 1` or `appraise lot 1` | Preview or deliberately assess an item lot at its auction house. Property keeps its own preview. |
| `list buying` | Current offers and demand. A notice identifies shops with quality-sensitive lines. |
| `sell roll disclosed linen` | Tell the shop the item is an imitation. The optional profile follows `disclosed`. Ordinary payment options still apply. |
| `commission sell 23 roll disclosed` | Declare the finish on an entrusted item. The price at its actual grade must still meet the commission minimum. |
| `appraise stock roll` | Inspect stock owned by the local shop as a manager, proprietor or on-duty employee. |
| `inspect seal letter`, `compare seal letter with stamp`, `inspect calibration scales` | Examine an impression, compare marks or assess an instrument at capacity. A match only establishes consistency of marks. |

A quick survey and a normal preview neither roll nor train. Only a deliberate single assessment can reveal new deception or improve Appraisal. The game keeps the outcome and estimate bias for a default six real hours, including time offline. Moving an object, splitting a lot, changing its quantity or requesting another preview cannot buy another attempt. Equivalent ordinary goods share the estimate. A particular disguise has a separate identity. A success or major success teaches that examiner to recognise it permanently, even across a restart. A minor success only raises suspicion. A major failure may accept the apparent workmanship confidently.

Direct inspection of seals and calibration retains the world's physical check (`AppraiseItemCheck`, 162). A trained examiner receives up to 10 extra points plus relevant expertise. An ordinary evaluation gives a cue to inspect. Seal forgery difficulty, exact drift and deliberate bias are staff information. Comparing marks remains deterministic.

For a public treatment sample, look for a line such as `Treatment stock 2 of 3 uses.` It gives the remaining and maximum uses without a treatment recognition check. It does not identify ingredients or certify a price. An unlimited supply, stack, item with multiple treatment pools or uncertain saved balance cannot show a verified finite count. See the [bedside supply guide](../Health/Medical_Supplies_and_Medicated_Treatments.md).

## Configure value and expertise

The following example uses illustrative local IDs. Prices use **global base currency units**. Mass uses the game's base mass units. A currency conversion of two global units per local unit halves the displayed amounts.

```xml
<Appraisal intelligence="3" ceiling="85" expertise="5" hours="6" step="0.10" condition="1">
  <Item prototype="420" value="80" />
  <Item prototype="421" exclude="true" />
  <Commodity material="42" mass="1000" value="12" />
  <Commodity material="42" tag="90" mass="1000" value="18" />
  <Expertise trait="81" material="42" />
  <Expertise trait="82" tag="91" tool="430" />
  <Shop id="12" merchandise="24" minimum="Poor" reference="Standard"
        step="0.10" inspection="35" refuse="true" />
</Appraisal>
```

- A priced prototype uses its base cost per item unless an `Item` rule overrides it. A missing or nonpositive catalogue price means unknown. An explicit reference of zero means known zero. Exclude wrapping, relics or other goods without a defensible ordinary value.
- A commodity requires a matching material rate. An exact commodity tag takes precedence over the material fallback. Multiply by the selected weight once. Currency piles use converted face value.
- Each quality stage relative to the prototype's base grade changes value by `step`, with a minimum multiplier of 0.1. Apply condition loss once using the lower of component condition and damage condition. `condition="0"` ignores this loss and `condition="1"` applies it fully. Both settings take values from 0 to 1. Estimates use outward-rounded ranges. Staff can see the underlying reference.
- Commercial check 247 defaults to `20 + 0.6 * variable`. The variable is the trained skill, or absent for untrained attempts. An optional aptitude adds twice its rating. The strongest applicable professional skill adds one quarter of its value up to `expertise` (0 to 15). Each rule requires a prototype, material or tag. All supplied criteria must match. An optional `tool` requires the specified prototype in hand.
- `ceiling` limits the base target before difficulty adjustments (0 to 100). `hours` accepts 0.05 to 720. The difficulty of a concealed grade falls one stage per three grades of discrepancy, down to Trivial. Automatic and Impossible remain explicit endpoints.
- Use one rule per item, commodity key or shop and line combination. An invalid ruleset prevents ordinary reference estimates and purchase settlement until corrected. There is no partial application.

## Make a deceptive finish

Keep the true item and its ordinary skin. Create separate current skins for that same prototype. Choose a plausible outward description and, optionally, a revealed description of the exposed work. Give them suitable use progs. A missing revealed skin uses the underlying appearance. The creator and staff recognise the work immediately. Other people see the outward skin until they discover it. A counterfeit skin's quality field never changes actual performance, materials, condition or weight.

To finish a newly made simple product, edit a craft and configure its product after setting its prototype.

```text
craft set product add simple
craft set product 1 item 420
craft set product 1 counterfeit VeryGood Normal 31 32
```

To dress an existing workpiece instead, reserve it as a dressing input.

```text
craft set input add dressing
craft set input 1 prototype 420
craft set input 1 counterfeit VeryGood Normal 31 32
```

Supply a single held workpiece. The input rejects stacked goods, stock, money, bulk commodities, already finished items, occupied containers, attachments and protected equipment. The original returns through the ordinary non-consuming input path. Only successful completion applies the finish. Set tools, skill, access progs and phases as usual. Omit both skin IDs for quality alone, or use zero for an omitted skin. `counterfeit clear` removes the setting from a simple product.

For scripts, `setfalsequality(item, creator, grade, difficulty)` also accepts two additional skin IDs. Grades range from Terrible (0) to Legendary (11) and difficulties from Automatic (0) to Impossible (10). `apparentquality(item, observer)` and `recognisesfalsequality(item, observer)` are read-only. `clearfalsequality(item)` refuses shop stock and protected purchase evidence. Goods in sealed custody, entrusted consignments and shop stock cannot be dressed or stripped of a finish. This also applies to cards, dice and furniture in play and to items containing them. None of these functions grants the observer a fresh attempt.

Dressed stacks cannot merge. Real splits carry the same impression and any existing purchase reference. A preview must not create a second purchase.

## Purchase policy and commercial reputation

A `Shop` rule without a merchandise ID covers the shop. A line-specific rule wins. All other lines keep their ordinary terms. The shop assesses the finish consistently for a given impression, even if the seller or payment method changes. `inspection` sets a base chance from 0 to 100. Zero skips detection. Difficulty changes the chance by ten points per stage from Normal. Each extra grade of difference after the first adds five points. An informed buyer values the actual quality and can refuse an undisclosed overstatement with `refuse="true"`. Disclosure bypasses that refusal, while the minimum and ordinary trade restrictions still apply.

The perceived grade must meet `minimum`. Apply the configured percentage per stage from `reference` to the normal buyback basis before deals and haggling. Clamp the multiplier between zero and two. A premium respects the minimum resale spread. Funds, capacity, payment and settlement rules still apply. For example, a base offer of 10 for Standard work with a 10% step gives 8 for Poor and 12 for Very Good before other adjustments.

A completed purchase records a stable reference, actual seller, purchasing shop, both grades and whether the seller already recognised the disguise. A rejected offer never counts. For a consignment sold to a shop, the agent is the seller and the shop records the inspection only after the commission transaction commits. A qualified representative other than the seller must later recognise an undisclosed overstatement in that shop's own stock. Customer curiosity, mere suspicion, understatement and disclosed imitations cannot trigger a report. The optional callback takes these parameters in order.

```text
boolean (text saleReference, character seller, shop buyer, item sold,
         number represented, number actual, boolean knew)
```

Use the grades captured at settlement. A receiver should acknowledge both a newly recorded sale and a retry of the same reference with `true`. Return `false` for a temporary refusal so another inspection can retry. Deduplicate by purchase reference even if portions are sold or inspected separately. Weigh knowing deception more heavily than unwitting resale. The appraisal supplies evidence to the purchasing business. It makes no determination of guilt.

In worlds with the commercial standing function installed, a handler can forward the seven parameters directly.

```text
return recordcommercialdiscovery(@saleReference, @seller, @buyer, @sold, @represented, @actual, @knew)
```
