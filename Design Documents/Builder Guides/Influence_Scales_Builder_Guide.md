---
slug: influence-scales
category: World building
summary: Configure lasting deeds, temporary exposure, room values, protective rites, dangerous thresholds and work requirements.
---

# Influence Scales Builder Guide

Use `influence` to create an independent scale such as reputation, temperament or sanctity. One character can participate in several. A place may matter to one scale and have no value on another.

## Five-minute check

Use disposable characters and rooms for these examples. Replace `sanctity` with an unused name if that scale already exists. Administrators create definitions and edit sites. Senior administrators can also inspect individual records, record and correct findings, unlock a site and manage injury.

```text
influence templates
influence new sanctity sanctity
influence sanctity show
influence sanctity show motion
influence sanctity enable
accept influence
influence sanctity bind here 100 lock Trial chapel
accept influence
influence sanctity site
influence sanctity adjust me 0 -30 default Return from an expedition
accept influence
influence sanctity apply me murder trial-1 Verified finding
influence sanctity forecast me 36
influence sanctity inspect me witness
reckoning
```

Expect a reading near −45 immediately after the finding. At +100 the journey clears at 50 points an hour. After 36 minutes the forecast reaches −15 and stops there. The unresolved incident still bars service as a witness. The forecast projects a visit without altering the character or causing wounds. Give a hypothetical ground value as a final argument, for example `influence sanctity forecast me 20 -90`.

A new definition starts paused, with bodily harm off. Creation, `apply` and `resolve` take effect immediately. On changes which display a preview, review the scope and type `accept influence` within one minute. Use `decline influence` to cancel. A changed definition or permission requires a fresh preview.

## Choose a starting point

| Template | Initial behaviour |
| --- | --- |
| `sanctity` | Human neutral 0 on −100 to +100. Negative rooms displace. Safe positive rooms clear displacement. Includes obligations, bands, roles and a dangerous threshold. |
| `reflected` | A reversed example on 0 to 200, neutral 100. Compare its signs, costs and intervals with Sanctity. |
| `reputation` | Guild score from 0 to 100 starting at 50. No room rules. A commission adds seven and a dispute lasts until arbitration. |
| `temperament` | A temporary change that settles with time, independent of location. |
| `resonance` | Room influence at the same rate in either direction. |

```text
influence new guild reputation
influence guild set causes service route Earned amount 4 limit 70
accept influence
influence guild enable
accept influence
influence guild apply me service dock-64 Verified public commission
influence guild inspect me patron
influence new resolve -50 0 50
```

The last command makes a blank scale with a minimum, neutral and maximum. Add rules in dependency order. Use `influence list` for activation state, occupied rooms, scheduled participants and pending saves. Use `influence guild show` for a summary, `influence guild show causes` for fields and entries and `influence guild show causes service` for one rule.

## Edit a rule

```text
influence <name> set scale <field> <value> ...
influence <name> set <section> <key> <field> <value> ...
influence <name> remove <section> <key>
```

Use lower-case keys up to 48 characters, with letters, digits, hyphens or underscores. The scale names `new`, `list` and `templates` are reserved. Quote a multi-word value. Use `yes` and `no` for switches. Durations are seconds. Rates are points per real hour. Supply every required field together when making a rule. The whole definition must be valid after each edit. Confirm each preview separately.

- Nested values use dots, such as `range.min 40 range.max 60 range.includemax no`. Endpoints are inclusive by default. Use `range any` for an unrestricted interval.
- Use `none` to clear an optional value or remove one transition. Lists of flags use commas. A stage transition uses `transitions.<action> <next-stage>`. The reserved next stage `released` ends that incident.
- View existing rules before changing them. Define stages before referencing them in causes or duties. For several stages, work back from the last. An active finding protects its definition against incompatible edits.
- `set scale players yes npcs no` limits a scale to players. `profiles` can narrow bounds or change a start. `npctemplates` maps an NPC template ID to an initial profile. An existing saved participant keeps their current profile.

## Configure places and movement

Numbers used for world content below are examples. Substitute current IDs from your own game. Use `here`, a room ID or `area <id or quoted name>` for a binding. The preview lists room IDs and collisions. Keep locked churches out of a bulk change.

```text
influence sanctity set zones 7 value 15
accept influence
influence sanctity set terrains 32 value -90
accept influence
influence sanctity bind area "Old Town Churches" 100 lock Approved church list
accept influence
influence sanctity bind 207 -30 Staked camp
accept influence
influence sanctity site 207
influence sanctity bind 207 inherit Return to the local default
accept influence
influence sanctity bind 208 off Exclude the practice room
accept influence
influence sanctity set npctemplates 301 profile infernal
accept influence
```

An explicit room value wins over a zone, which wins over the current terrain. `off` suppresses inheritance. An unbound room has no ground. A neutral room has a real ground value. An active ward changes effective ground until expiry. A lock protects both durable and effective ground. Use `influence sanctity unlock 207 <reason>` on a single active locked room before changing it. A claim from a project blocks replacement. Changing sites with live injury requires senior authority.

Use `show motion` to inspect the time rules. A positive rate and `direction` of `Increase`, `Decrease` or `Either` set permitted movement. `target Ground` follows a bound room, `Standing` clears exposure, `Neutral` approaches the scale midpoint you chose and `Constant` needs an explicit `constant` value. An omitted `source` selects a clock rule. A proportional rate needs a source interval and scales with the room's distance from neutral. Higher priority wins. A qualifying rule at its limit still has priority. `reference Earned` lets marks count independently of the exposure limit.

```text
influence resolve set motion attune source any target Ground rate 12 direction Either
accept influence
influence resolve set bands calm range.min -10 range.max 10 label Calm feeling "Your breathing settles."
accept influence
influence resolve set roles mediator range.min -10 range.max 10 refusal "Find a calmer mediator."
accept influence
```

Give bands a `feeling` for the subject, `appearance` for other observers and `groundcue` for rooms. `observerknowledgeid` limits external signs to trained observers. Avoid text that implies a specific crime. A band is a reading of the present.

## Record and resolve a finding

```text
influence sanctity history me
influence sanctity resolve me trial-1 bloodguilt restitution service-104 Verified public labour
influence sanctity inspect me witness
influence sanctity forecast me 480 100
```

The one remaining stage is worth −5 for eight embodied hours. A witnessed rite can release it sooner. The time spent clearing the journey does not settle a debt. Use a fresh completion ID for separate work. Repeating a successful command with the same evidence returns the receipt. When a killing is reclassified, supply the original incident key, including any punctuation. Assigning a new key would describe a different death.

| Operation | Use |
| --- | --- |
| `apply <person> <cause> <incident> <reason>` | Record a finding. A higher rank replaces a lesser finding within the same family on the same incident. |
| `resolve <person> <incident> <expected-stage> <action> <completion> <reason>` | Apply one verified action to the expected stage. |
| `correct <person> <incident> <reason>` | Correct a factual error. Inspect history first. This is separate from making amends. |
| `adjust <person> <earned> <exposure> <profile or default> <reason>` | Set absolute values and a profile. Active contributions remain. |
| `inspect <person> [role]` | Inspect arithmetic, remaining clocks, protection, active marks, movement and role refusal. |
| `history [person]` | Inspect recent receipts, including both sides of surety. |

Prefix each operation with `influence <name>`. Use `me`, a local target or a character ID. Protect history and reasons as staff records. A visible sign alone cannot establish guilt.

A cause chooses exactly one route. `Earned` gives a lasting change. `Exposure` gives a temporary change. `Consequence` points to a stage with a signed amount. A group caps the combined contribution of its stages. A role can require or exclude active flags as well as a numeric interval. The default stage clock is `Embodied`. Use `Deadline` for calendar expiry in real time.

```text
influence guild set stages debt amount -6 flag indebted transitions.repayment released guidance "Return the loan or seek arbitration."
accept influence
influence guild set causes borrow route Consequence stage debt
accept influence
influence guild set roles patron exclude indebted
accept influence
```

In Sanctity, deliberate injury, attributed killing, an accepted arena wager and voluntary intoxication initially record observations. Check history before switching on each cause. For example, `influence sanctity set causes wager recordonly no` enables subsequent accepted bets after confirmation. The service never promotes a recorded observation on retry. Murder is always an explicit finding in this template.

## Make protection and treatment playable

Use `rite <name>` to list known rites. `reckoning` is private. It shows signs, remaining protection, available guidance and qualifying service. An attended rite needs another participant. An offer expires after one minute. A change of location, interrupted presence, lost qualifications, changed rules or inadequate supplies can invalidate it. Confirm a self-treatment that spends supplies. Declining spends nothing.

```text
influence sanctity set rites assay knowledgeid 41 instrumentid 101 available yes
accept influence
influence sanctity set rites water liquidid 15 volume 0.05 available yes
accept influence
influence sanctity set rites cleansing knowledgeid 42 liquidid 15 volume 0.10 available yes
accept influence
influence sanctity set rites blessing knowledgeid 42 available yes
accept influence
influence sanctity set rites conduct knowledgeid 42 available yes
accept influence
influence sanctity set rites reconciliation knowledgeid 43 available yes
accept influence
influence sanctity set rites reliquary liquidid 15 volume 0.05 instrumentid 105 available yes
accept influence
influence sanctity set protections medal channel travel family relic reduction 0.25 wornprototypeid 111
accept influence
```

Volume is in the world's base fluid units. A dose is measured by the required liquid present in the mixture. With only half of that liquid by volume, a dose draws twice as much mixture. The offer shows the actual volume to be drawn. Changing the contents requires fresh consent. Supply it from an open ordinary finite vessel held by the officiant. A treatment that cannot clear any exposure leaves the vessel and cooldown intact. A ward needs an unlocked site. Instruments are held or wielded. A relic protects the wearer while worn.

```text
reckoning
rite sanctity
rite sanctity assay pilgrim
accept rite
rite sanctity water me from flask
accept rite
rite sanctity cleansing pilgrim from cruet
rite sanctity reconciliation pilgrim for trial-1
rite sanctity surety pilgrim
rite sanctity reliquary me from cruet
```

For offers to someone else, the recipient types `accept rite`. Both participants see the terms. Before accepting treatment the patient privately sees whether exposure would remain and whether a configured test threshold would still be dangerous. The game checks those conditions again at acceptance. For surety the officiant must still qualify, pay the full cost from earned standing and give the recipient the full benefit. The Sanctity template requires a reading of at least +85 and no unreconciled death.

Use `influence sanctity forecast me 20 -90` to compare travel preparations. With enough room before the expedition limit a traveller loses 15 points unprotected or 7.5 while blessed. A 25% relic and a 50% blessing together leave 37.5% of the original rate. The strongest item in each family counts.

## Offer a ministry

The civil service supports a living patient's last rites and a commendation over the dead. First configure [the office, officiants and return policy](../Economy/Civil_Mortuary_and_Court_Custody.md#death-rites-and-returns). In the scale's `Rites` dictionary, use the following keys. Replace the sample IDs with the school's ID and the ID of a Boolean prog taking one character. It should check the officiant's current orders.

```json
{
  "lastrites": {
    "Kind": "CharacterMinistry",
    "Description": "Give last rites to a dying person.",
    "SchoolId": 1,
    "AccessProgId": 100,
    "DurationSeconds": 30
  },
  "commend": {
    "Kind": "ItemMinistry",
    "Description": "Commend the dead at their remains or occupied grave.",
    "SchoolId": 1,
    "AccessProgId": 100,
    "DurationSeconds": 60
  }
}
```

With a scale called `sanctity`, use `rite sanctity lastrites <person>` beside a living person in critical danger. An unconscious patient can receive it. For a deceased person use `rite sanctity commend <corpse>` beside accessible remains or `rite sanctity commend <grave>` at their occupied grave. The latter works through the cover. The verbs use ordinary target keywords. The officiant must remain present and able to act. Stopping the rite writes nothing.

Without a power binding, access depends on the prog, any configured knowledge, and the receiving office's clan and ranks. The school groups these duties under `<school verb> rite`. A ministry grants no other power, spends no resource, and needs no response from the patient. Test refusal with a lay character, a healthy patient and a second attempt over the same death. Check `morgue policy <zone> arrivals` as staff after a completed rite and death.

### Bind an existing rite to a school power

A rite may also have a `schoolid` and an `accessprogid`. Use a Boolean character prog to check discovery. Keep the personal `knowledgeid` separate. To present a ministry or surety through the school, use `magic power edit new ministry <school> "<name>" <scale> <key>` and grant the power on the relevant capability. Set `magic power set cansee <prog>` for any extra discovery condition. Check `<school verb> powers`, `<school verb> help <key>` and `<school verb> <key> <target>` before discovery, after discovery alone and after study. The old `rite <scale> <key> <target>` input goes through the same gates. A change of authority before acceptance must block the offer.

Binding a power removes that entry from both ordinary rite lists. Other unbound ministries still work. For access on taking office, edit the capability and use `magic capability set grantrank <clan> <rank>` for each authorised rank. Test against a real case. Stop the rite, move the target, then finish a fresh attempt. Only the last attempt should reach the registry's completion step. Check the spell list separately.

Edit [ritual echoes](../Magic/Magic_System_Powers.md#write-the-ritual-echoes) on the power. Try `magic power set stepecho 10 @ speak|speaks [lang=Old Tongue]"Be at peace."` on a rite longer than ten seconds. Check the template with `magic power show <id>` and listen from another character. Try again as an officiant who does not know the preferred language. Interrupt one attempt after the first step to check that the cancellation replaces the ending.

### Service-backed projects and spells

These optional rules require a [configured service reserve and Devotion definition](../Features/Influence_Scales_System.md#voluntary-service-and-study) in the world data. The field editor supports ordinary rite fields. Install the linked projects, sources, crafts, spells and resource together with the validated definition. Check references on a copy before enabling the scale.

- Use `hasinfluenceservice` to distinguish accepted voluntary work from a paid shift. Use `hasinfluencestudy` with the personal project definition ID to avoid offering finished reading again. Neither query discloses a balance.
- If the lesson requires a practical exercise, keep the original accessible, hold an open vessel of the prescribed liquid and use `rite <scale> rehearse <vessel>`. Confirm that an interruption consumes nothing.
- Use `influence <scale> inspect <person>` with senior authority to compare the balance and recent units with the receipts. Check a normal player's prompt, school status and refusal text separately.


## Connect work and settlement

Check every example ID and use distinct current local projects for service and settlement. `definitionid` is a craft or project definition ID. For agriculture it is the operation number, such as 1 for sowing or 7 for orchard planting.

```text
influence sanctity set work sow kind Agriculture definitionid 1 ground.min 0 refusal "The ground would blacken the roots."
accept influence
influence sanctity set work forge kind Craft definitionid 34 ground.max -40 refusal "The furnace needs infernal ground."
accept influence
influence sanctity set work store kind LocalProject definitionid 71 ground.min -10 refusal "The ground must first be drained."
accept influence
influence sanctity set service relief projectid 72 stage bloodguilt transition restitution minimumhours 2
accept influence
influence sanctity set settlements stake projectid 73 from.max -30 from.includemax no target -30 focusid 121 liquidid 15 volume 0.05 role witness message "The smoke thins around the last stone."
accept influence
```

Rules default to durable ground, maintained throughout the work. Use `effective yes` to count a temporary ward. Use `maintained no` for a start-only rule, including on a craft which cannot be interrupted. A maintained craft keeps its original site. A local project uses its own room even when the labour comes from elsewhere. Attach a role to a craft, a start-only check or the witnessed final offering.

For service, a qualifying contributor on an unpaid final task can use `rite sanctity service 884 for trial-1`. Use the completed active project's ID shown by `reckoning`. A project's definition ID is different. A credit only applies to an eligible incident already present at completion.

For settlement, start the project on a matching plot. The first crew reserves the stage. A completed project leaves a pending dedication. Place the configured offering receiver in that room. A qualified witness uses `libate all from cruet at stone` with exactly one pure measure in the cruet. Verify the resulting durable value with `influence sanctity site`. An ordinary ward can make the journey safer but cannot satisfy a durable farming requirement.

## Operate safely

- `influence sanctity set conflicts rejection recordonly yes` and confirmation record dangerous crossings without warnings, paused recovery or wounds. Switch to `recordonly no` to check warnings and grace with injury still off.
- `influence sanctity harm on` requires senior confirmation. Check on disposable characters first. With a live rejection rule, ordinary safe movement warns before entry. Appending `!` overrides that movement warning. Forced entry still exposes the body.
- `influence sanctity harm contact` requires senior confirmation and an installed contact rule. It enables injury from the specified liquid independently of site reactions.
- `influence sanctity harm off` stops new injuries immediately. Existing wounds and reaction clocks remain. `influence sanctity pause` and confirmation suspend the scale and hold dependent work. Enabling the scale leaves injury off.
- A suspended or inconsistent scale needs staff review. Check `show`, `site` and `history`. Record the incident, operation and site before any repair. A new occurrence ID can create a second reward or penalty.

See the [influence scale reference](../Features/Influence_Scales_System.md) for the calculations and the [FutureProg queries](../Core/FutureProg_Execution_Runtime.md#influence-queries) for dialogue and access checks.
