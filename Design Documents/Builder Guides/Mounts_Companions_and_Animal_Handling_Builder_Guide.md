---
slug: mounts-companions-and-animal-handling
category: World building
summary: Build rideable animals, issue a courier horse to its buyer, manage authorised riders, train wild horses and hire out a laden pack mule.
---

# Mounts, companions and animal handling

A mount is an NPC that a character can ride. Its Mount AI decides who may get on and who may direct it. A companion is an NPC associated with a player for following and logout. A game can give an animal either or both behaviours. If it also needs an owner, give the **individual animal** a persistent owner identity and decide which services will honour it. Two horses loaded from the same template can belong to different people.

## What each relationship controls

| Relationship | How it is established | What it does |
| --- | --- | --- |
| Rider and passenger | `mount <animal>` or `ride <animal>`. Bare `mount` lists visible riding candidates. | The first rider steers. Others occupy passenger slots. `dismount` ends the riding relationship. |
| Owner and authorised riders | Builder-authored registers and progs on the animal | Records who may administer the animal and who may ride or steer it. Use the character's `identityid` so a change of name or body preserves permission. |
| Follower and leader | `setfollowing(animal, leader)` | Makes the animal follow a colocated character. Passing a null Character stops it. The function refuses cycles. An animal can lead another animal. |
| Companion and handler | The Mount AI's `companion` toggle on a successful player mount, or `setnpccompanion(animal, player)` | Associates the NPC with one living player. With rider-companion behaviour enabled it can resume following after dismount or reunion, provided it has no rider or existing leader. An authorised borrower who mounts can become the current handler. |
| Stable custody | `stable lodge` and `stable redeem` | The stable keeps the animal and charges according to its own rules. The boarding ticket identifies a stay. Decide who may redeem it in the stable's policy. [Stable services](Hospitality_Builder_Guide.md) |
| Cargo and draught | A wearable container on the animal, or a hitch connecting it to a vehicle | A pannier holds actual items. A cart has its own cargo fittings, tow points and laden weight. Rider slots only count people. [Animal-drawn cart](Vehicles_Routes_and_Scheduled_Transit_Builder_Guide.md) |

An owner's riding policy does not automatically grant inventory access, stable redemption or authority over a vehicle. When designing a hire or sale, decide exactly what the customer receives and when each permission ends.

## Building a rideable animal

Start with an approved NPC template of the right race, size and body plan. Check that it can use the intended roads, exits and layers. Use an Animal AI if it should also graze, drink or rest. Choose where an unhandled animal may wander. A pony that wanders out of the hire yard makes a poor choice for a service that promises an animal at the counter. [NPC templates and revisions](NPC_Builder_Guide.md) · [Wildlife and habitats](Wildlife_Habitats_and_Predator_Behaviour_Builder_Guide.md)

Create the behaviour with `ai edit new mount <name>`. A new definition has one rider slot. Both permission progs need setting. The **rider is the first Character parameter and the mount is the second**. Reversing them compiles but tests ownership on the wrong character.

| Mount AI setting | Builder's decision |
| --- | --- |
| `ai set permit <Boolean prog>` | May this rider get on? Keep the prog free of side effects because the engine also calls it when listing candidates. Colocation, the rider's ability to move, relative riding size and available slots still apply. |
| `ai set why <Text prog>` | What should a rider see when permission is denied? Use the same two parameters. A message such as “The courier yard hasn't authorised you to ride this horse” gives the player a way forward. |
| `ai set control <Boolean prog>` | May the primary rider direct this animal? You can allow passengers to mount while reserving control to a handler. Plan who mounts first. |
| `ai set riders <number>` | How many riders fit? Each occupies one slot. Use one for a courier horse. |
| `ai set difficultycontrol <difficulty>`, `ai set difficultybuck <difficulty>` | How difficult is steering, or staying mounted when bucked? Tack modifies checks after permission is granted. A failed control check can provoke a buck. `difficultymount` is the non-consensual mounting difficulty setting. The ordinary ride command still requires a successful permit decision. |
| `ai set companion`, `ai set nearbycompanion` | Both are toggles and start off. The first associates successful player riders and enables follow-on-reunion. The second restricts login/startup reunion to the same room and layer. Use both for a horse that should follow its courier but stay at its own location when separated at logout. |
| `ai set mountemote`, `dismountemote`, `buckemote`, `resistemote` | Set the corresponding action text. In each emote `$0` is the animal and `$1` the rider. |

Read back the settings with `ai show`. On the NPC template use `npc set ai add <name>`, submit the revision and have it approved. For one existing NPC use `ai add <name> <nearby-animal>`. Give each animal one Mount AI. The engine consults the first one for its rider rules. [NPC building](NPC_Builder_Guide.md)

**A permissive riding-school pony.** Create the following dynamic prog and use it for both `permit` and `control` on a Mount AI named `SchoolPonyOpen`. Leave both companion toggles off. Any physically eligible rider can use the pony, and each pupil's ride ends without making the pony their companion. This setup requires no owner field, command hook or rider list.

**OpenPony** · Boolean(Character rider, Character mount)

```futureprog
return true
```

## Tack, handling and persistence

The worn item needs a wear profile that fits the animal's body. The RidingGear component tells the riding system what the tack contributes. A saddle or pack saddle, saddle pad, stirrups and suitable bridle and reins can affect control or stability. A container component supplies storage independently. Read the components on the item prototype before assuming that “a saddle with bags” carries anything. Ordinary riding allows bareback use with the corresponding handling penalties. [Wear profiles](Clothing_Armour_and_Wear_Profiles_Builder_Guide.md) · [Mounted movement and combat](../Combat/Mounted_Combat.md)

For direct handling, use `dress <animal> <held-item>` to fit compatible gear. `put parcel mule pannier` and `take parcel mule pannier` name the animal as the owner of the external container. Here the worn item is “a leather pack pannier”, so its targeting keyword is `pannier`. Use the word your players see on their animal. It must be accessible and open where applicable. A conscious, cooperative pack animal still needs to permit inventory manipulation. Temporary dressing consent also supplies that permission. Riding approval alone supplies neither.

When a nearby companion logs out with its player, the engine clears its riders. Reunion can restore following. The player mounts again to ride. A separated animal with nearby-only reunion stays at its location. Stable boarding is a different reason for an animal to be absent. Avoid population-based replacement for a sold horse or an individually hired mule. A customer may have ridden it out of the zone, lodged it or logged out with it.

## Worked example 1 — the Reedbank courier horse

The courier yard sells a named purchase voucher. Payment takes place in the normal shop. The buyer presents the voucher in the handover yard and receives one horse. The buyer can authorise another courier, revoke permission, or transfer ownership. An administrator can correct the same records through the same command.

### Set up the templates, shop and registers

Approve the **Reedbank Courier Horse** NPC template and give it the unique name `ReedbankCourierHorse`. Create an ordinary holdable, **non-stackable** sale voucher and stock it as merchandise. Use the ordinary merchandise price, currency, tax and stock rules. Use one merchandise profile for the voucher prototype. For example, in a shop that prices in dollars, `shop merch new courservoucher 8101 "$10"` sets a pre-tax price of ten dollars. Use the price notation your shop’s currency accepts. Check the profile and, if enabled, toggle off buyback with `shop merch set willbuy` and variable preservation on reorder with `shop merch set preserve`. Each sale needs a fresh physical ticket. With a voucher present, `shop stock voucher` puts that item into stock. Use its numbered keyword if several identical vouchers are present. [Shop setup and pricing](Shop_and_Banking_Builder_Guide.md)

The numbers below are example world IDs. Replace **24** with the selling shop, **8101** with the courier voucher prototype and **8102** with the mule hire chit prototype from the next example. The input hook for handover goes only on the ground-level room where buyers should receive horses.

```text
register character RBMountOwner number
register character RBMountRiders number collection
register item RBSaleBuyer number
register item RBSaleSerial number
register item RBClaim number
```

The owner defaults to zero and the rider list starts empty. These are properties of each horse. The sale fields belong to each physical ticket. Never use a reusable character name, mount template ID or a single shared template register as the owner of all horses. For the progs below use `prog edit new <name>`, declare the indicated return type and parameters in order, and enter the body via `prog set text`. For an event use `prog edit newevent <event> <name>` to obtain the engine's parameter list. Use `prog set return boolean` on the three conditional input progs. Set up named progs before compiling another prog that calls them. Keep progs that read registers dynamic. [FutureProg authoring](FutureProg_Builder_Guide.md)

### Decide who may ride

**ReedbankRider** · Boolean(Character rider, Character mount)

```futureprog
var owner = getregister(@mount, "RBMountOwner")
return @owner > 0 and (@owner == @rider.identityid or contains(getregister(@mount, "RBMountRiders"), @rider.identityid))
```

```text
ai edit new mount ReedbankCourier
ai set permit ReedbankRider
ai set control ReedbankRider
ai set riders 1
ai set difficultycontrol Easy
ai set companion
ai set nearbycompanion
ai show
ai close
```

Attach `ReedbankCourier` to the courier template. An unissued horse refuses riders until it has an owner. Staff authority to change its owner will come from the management hook. It is independent of the riding policy.

### Stamp the voucher at purchase

**ReedbankStampSale** · Void(Character buyer, Shop shop, Merchandise merchandise, Item Collection actualitems)

```futureprog
if (@shop.id != 24 or not(@buyer.pc))
  return
end if
foreach (ticket in @actualitems)
  if (@ticket.proto == 8101 or @ticket.proto == 8102)
    setregister @ticket "RBSaleBuyer" @buyer.identityid
    setregister @ticket "RBSaleSerial" @ticket.id
    setregister @ticket "RBClaim" 0
  end if
end foreach
```

Create an ordinary `BuyItemInShop` event hook on the **buyer**. It receives the items actually delivered in the sale. A default hook supplies it to future PCs. For its eligibility filter create **ReedbankCustomer** · Boolean(Toon candidate) with body `return @candidate.pc`.

```text
hook create ReedbankSaleStamp ReedbankStampSale BuyItemInShop
hook adddefault character ReedbankSaleStamp ReedbankCustomer
hook reapplydefault pcs ReedbankSaleStamp
accept reapplydefault
```

Reapplying performs a full character load and can take time. For a single existing buyer you can also `hook install <buyer> ReedbankSaleStamp`. A voucher found on the ground, copied from a stamped item or passed to a friend cannot issue a horse to a different buyer. The claim checks the prototype, buyer identity and exact ticket ID.

### Hand over the horse

**ReedbankDrawHorse** · Void(Character ch, Perceivable thing, Text command, Text Collection args)

```futureprog
if (not(@ch.pc) or not(@ch.isawake) or @ch.incombat)
  return
end if
var tickets = @ch.helditems.where(t, @t.proto == 8101 and getregister(@t, "RBSaleBuyer") == @ch.identityid and getregister(@t, "RBSaleSerial") == @t.id and getregister(@t, "RBClaim") == 0)
if (@tickets.count != 1)
  send(@ch, "Hold exactly one unused courier voucher issued to you.")
  return
end if
var ticket = @tickets.first(t, true)
setregister @ticket "RBClaim" -1
var horse = loadnpc("ReedbankCourierHorse", @ch.location)
if (isnull(@horse))
  send(@ch, "The yard needs to check your handover. Keep your voucher.")
  return
end if
setregister @horse "RBMountOwner" @ch.identityid
setregister @ticket "RBClaim" @horse.identityid
deleteitem(@ticket)
send(@ch, "The yard hands over your courier horse.")
```

In the handover yard use `hook create ReedbankDelivery ReedbankDrawHorse CommandInput drawhorse` and `hook install here ReedbankDelivery`. The buyer can now `buy courservoucher`, hold it, and type `drawhorse`. The shop has already charged the buyer. This prog loads an approved template, assigns the recorded buyer and spends the voucher. On the first ride the horse acquires its handler. The voucher supplies the animal. For a courier expected to leave the yard under saddle, provide fitted tack there or sell it alongside the voucher. A bareback buyer can mount successfully and still lose control on the first exit. With the saddle, pad, stirrups, bridle, bit and reins fitted, the buyer can mount, steer with the usual direction commands and dismount at the destination.

A value of −1 on an intact ticket means handover began. A positive claim identifies the animal already issued. The item, NPC and registers save through separate paths. If a template is unavailable, a callback fails or the server stops mid-handover, reconcile the ticket, buyer and existing horse before reissuing. An invalid template can abort `loadnpc` before the next line runs. To stock **a specific individual before sale**, `stockstablemount` creates the NPC in stable custody and puts its bound native ticket in a container. `stabledmount(ticket)` resolves that animal. Its redemption follows the stable's custody and fee rules. Keep those boarding tickets distinct from these shop vouchers.

### One command for authorisation and transfers

Attach one conditional input hook to the **horse template**. Its prog handles all three operations. A player needs no personal hook. When several horses are present each receives the input, and only the animal selected by the player's keyword handles it. The target rider must be a visible local PC on the same layer. Requiring everyone to dismount before editing avoids a rider losing control mid-journey.

**ReedbankMountBook** · Boolean(Character ch, Perceivable thing, Text command, Text Collection args)

```futureprog
var horse = tocharacter(@thing)
if (isnull(@horse) or @args.count == 0)
  return false
end if
if (targetcharacter(@ch, getindex(@args, 0)) != @horse)
  return false
end if
if (not(@ch.pc) or not(@ch.isawake) or @ch.incombat or @ch.layer != @horse.layer)
  return true
end if
if (not(isadmin(@ch)) and getregister(@horse, "RBMountOwner") != @ch.identityid)
  send(@ch, "Only the owner or an administrator can change the horse book.")
  return true
end if
if (@args.count != 3 or @horse.riders.any or @horse.incombat)
  send(@ch, "With the horse standing clear of riders and combat: mountbook <horse> allow|revoke|transfer <person>.")
  return true
end if
var action = lowercase(getindex(@args, 1))
var person = targetcharacter(@ch, getindex(@args, 2))
if (isnull(@person) or not(@person.pc) or @person.layer != @horse.layer)
  send(@ch, "Choose a player character here with the horse.")
  return true
end if
var approved = getregister(@horse, "RBMountRiders")
if (@action == "allow")
  if (not(contains(@approved, @person.identityid)))
    additem approved @person.identityid
    setregister @horse "RBMountRiders" @approved
  end if
  send(@ch, "The rider is authorised.")
  return true
end if
if (@action != "transfer" and @action != "revoke")
  send(@ch, "Choose allow, revoke or transfer.")
  return true
end if
if (@action == "revoke" and getregister(@horse, "RBMountOwner") == @person.identityid)
  send(@ch, "Transfer ownership to change the owner's rights.")
  return true
end if
if (not(setnpccompanion(@horse, null("character"))))
  send(@ch, "Bring the active horse to the yard before changing its handler.")
  return true
end if
setfollowing(@horse, null("character"))
var remaining as number collection
if (@action == "transfer")
  setregister @horse "RBMountOwner" @person.identityid
  send(@person, "You are now the recorded owner of this horse.")
else
  foreach (identity in @approved)
    if (@identity != @person.identityid)
      additem remaining @identity
    end if
  end foreach
end if
setregister @horse "RBMountRiders" @remaining
send(@ch, "The horse book has been updated.")
return true
```

```text
hook create ReedbankHorseBook ReedbankMountBook CommandInput mountbook
hook conditional ReedbankHorseBook on
npc set hook add ReedbankHorseBook
```

Run the last line in the courier horse's NPC template editor and submit the revision. Use `hook install <horse> ReedbankHorseBook` for an existing horse. For example, the owner enters `mountbook chestnut allow Tessa`. Tessa can mount, steer, dismount and become the horse's current handler. Later, `mountbook chestnut revoke Tessa` removes her authority. Revocation and transfer both end the current lead and companion assignment as a handover rule. `mountbook chestnut transfer Rowan` gives Rowan sole authority with an empty rider list. It also removes the former owner's permission. The administrator uses the same commands, including transfer to correct an unowned horse.

### A wild horse that becomes rideable through handling

For a wild version, give the animal its own template, `ReedbankYearling`, and a separate Mount AI. A Boolean flag distinguishes a horse that has begun this training programme from a fresh NPC whose numeric registers default to zero. Start wildness at 100. A quiet grooming session removes 10 points. A successful leading lesson removes 20. The animal can make progress once every ten **real** minutes, regardless of who types the verb. These are local game rules a builder can tune.

```text
register character RBWildStarted boolean
register character RBWildness number
register character RBLastLesson datetime
```

**ReedbankStartWild** · Void(Character horse)

```futureprog
if (not(getregister(@horse, "RBWildStarted")))
  setregister @horse "RBWildness" 100
  setregister @horse "RBWildStarted" true
end if
```

Use this as the wild template's on-load initialiser, or call it from its existing initialiser. Set `permit` and `control` to the following prog. The first handler to make progress becomes the trainer and eventual owner. The stored owner and rider list take effect for riding only when wildness reaches zero.

**ReedbankTrainedRider** · Boolean(Character rider, Character mount)

```futureprog
return getregister(@mount, "RBWildStarted") and getregister(@mount, "RBWildness") == 0 and @ReedbankRider(@rider, @mount)
```

**ReedbankSchoolHorse** · Boolean(Character ch, Perceivable thing, Text command, Text Collection args)

```futureprog
var horse = tocharacter(@thing)
if (isnull(@horse) or @args.count == 0)
  return false
end if
if (targetcharacter(@ch, getindex(@args, 0)) != @horse)
  return false
end if
if (@args.count != 2)
  send(@ch, "Use schoolhorse <horse> groom or schoolhorse <horse> lead.")
  return true
end if
if (not(@ch.pc) or not(@ch.canmove) or not(@ch.isawake) or @ch.incombat or @horse.incombat or not(@horse.isawake) or not(@horse.canmove) or @horse.riders.any or not(isnull(@ch.mount)) or @ch.layer != @horse.layer)
  send(@ch, "You both need to be awake, on foot and free to work together.")
  return true
end if
var owner = getregister(@horse, "RBMountOwner")
if (@owner != 0 and @owner != @ch.identityid)
  send(@ch, "This horse already has a trainer.")
  return true
end if
var wild = getregister(@horse, "RBWildness")
if (not(getregister(@horse, "RBWildStarted")) or @wild <= 0)
  send(@ch, "This horse needs no further lessons here.")
  return true
end if
var action = lowercase(getindex(@args, 1))
if (@action != "groom" and @action != "lead")
  send(@ch, "Choose groom or lead.")
  return true
end if
var last = getregister(@horse, "RBLastLesson")
if (totalminutes(now() - @last) < 10)
  send(@ch, "Give the horse a rest before another lesson.")
  return true
end if
var progress = 10
if (@action == "lead")
  var skill = totrait("Riding")
  if (isnull(@skill))
    send(@ch, "Leading lessons are unavailable here.")
    return true
  end if
  setregister @horse "RBLastLesson" now()
  if (check(@ch, @skill, 5) <= 0)
    send(@ch, "The horse shies away. Give it a rest and try again.")
    return true
  end if
  progress = 20
end if
setregister @horse "RBLastLesson" now()
if (@owner == 0)
  setregister @horse "RBMountOwner" @ch.identityid
end if
if (@progress >= @wild)
  setregister @horse "RBWildness" 0
  send(@ch, "The horse stands quietly and accepts you as its rider.")
else
  var left = @wild - @progress
  setregister @horse "RBWildness" @left
  send(@ch, "The horse settles a little more readily at the end of the lesson.")
end if
return true
```

Create `hook create ReedbankSchooling ReedbankSchoolHorse CommandInput schoolhorse`, then `hook conditional ReedbankSchooling on`. Attach the hook and initialiser to the wild template. Also attach `ReedbankHorseBook` if trained horses should support the courier yard's rider and transfer rules. Use your world's exact riding skill name in `totrait`. A player might groom a mare twice and succeed at four leading lessons. She reaches zero on the sixth session and the ordinary `mount mare` command now admits her trainer. A failed leading lesson consumes the rest period without reducing wildness. A normal reboot should preserve her training. Reinitialising every horse at login would erase it.

## Worked example 2 — a hired pack mule

The Reedbank yard keeps a particular mule, Bracken. A traveller buys one hire chit at the shop, hands it in at the yard and leads Bracken away. The fee buys one trip, ending when the traveller brings the mule and empty panniers back. The yard keeps ownership. While Bracken is away the yard cannot hire out that same animal a second time.

### Prepare Bracken and the yard

1. Give a mule template a body that fits pack tack. The Antiquity catalogue's **pair of mule panniers** combines a saddle wear profile, a pack-saddle RidingGear component and a lidded container. Its separate **leather pack saddle** has no container. Use the panniers as the wearable pack in this example. Choose an accessible capacity and maximum item size for the parcels the service carries. [Item components and revisions](Item_Authoring_Guidelines.md)
2. Give the template a Mount AI named `ReedbankPackMule`. Use a two-Character Boolean prog returning `false` for both rider settings if this is a lead-only animal. Switch on `companion` and `nearbycompanion` once on the new definition so an assigned handler can reunite locally. The hire command below assigns the handler explicitly.
3. Load Bracken once into the hire yard and hold the panniers. To fit them to an awake mule, a visible staff builder can use `force bracken dress me <your-keyword>`, then `dress bracken pannier`. Once they are on, use `force bracken dress me none` to end fitting consent. Give the room its identifier with `room set uniquename reedbank_hire_yard`. Use a non-wandering individual while on duty. Supply the animal's food and water if it uses active needs. Sell a non-stackable **hire chit** (example prototype **8102**) from shop **24** alongside the horse voucher. The same sale hook stamps it. Make clear to customers when the yard has no mule available. A paid chit remains usable for a later hire.
4. Declare `register character RBMuleHirer number`. Zero means available. Set **8120** below to the actual pannier prototype. Attach the following input hook only to the rental mule template or its designated live animals. It gives the hirer a way to renew handling consent during the trip as well as check in at the yard.

**ReedbankPackService** · Boolean(Character ch, Perceivable thing, Text command, Text Collection args)

```futureprog
var mule = tocharacter(@thing)
if (isnull(@mule) or @args.count == 0)
  return false
end if
if (targetcharacter(@ch, getindex(@args, 0)) != @mule)
  return false
end if
if (@args.count != 2)
  send(@ch, "Use packmule <mule> hire, packs, lead or return.")
  return true
end if
if (not(@ch.pc) or not(@ch.canmove) or not(@ch.isawake) or not(@mule.isawake) or @ch.incombat or @mule.incombat or @ch.layer != @mule.layer)
  send(@ch, "You cannot handle the mule just now.")
  return true
end if
var action = lowercase(getindex(@args, 1))
var hirer = getregister(@mule, "RBMuleHirer")
var inyard = @mule.location == tolocation("reedbank_hire_yard")
if (@action == "hire")
  if (not(@inyard) or @hirer != 0 or @mule.riders.any or not(isnull(@mule.following)) or not(@mule.wornitems.any(p, @p.proto == 8120)))
    send(@ch, "The equipped mule must be available at the yard.")
    return true
  end if
  var tickets = @ch.helditems.where(t, @t.proto == 8102 and getregister(@t, "RBSaleBuyer") == @ch.identityid and getregister(@t, "RBSaleSerial") == @t.id and getregister(@t, "RBClaim") == 0)
  if (@tickets.count != 1)
    send(@ch, "Hold one unused hire chit issued to you.")
    return true
  end if
  var ticket = @tickets.first(t, true)
  if (not(setnpccompanion(@mule, @ch)))
    send(@ch, "The mule cannot be assigned. Keep your chit.")
    return true
  end if
  if (not(setfollowing(@mule, @ch)))
    setnpccompanion(@mule, null("character"))
    send(@ch, "The mule cannot take your lead. Keep your chit.")
    return true
  end if
  setregister @mule "RBMuleHirer" @ch.identityid
  setregister @ticket "RBClaim" @mule.identityid
  deleteitem(@ticket)
  send(@ch, "The mule follows you. Use packmule <mule> packs to handle the panniers.")
  return true
end if
if (@hirer != @ch.identityid)
  send(@ch, "Only the current hirer may do that.")
  return true
end if
if (@action == "packs")
  var consent = "dress me " + bestkeyword(@mule, @ch)
  force @mule @consent
  return true
elseif (@action == "lead")
  if (not(isnull(@mule.following)) and @mule.following != @ch)
    send(@ch, "Release the existing lead before taking this one.")
  elseif (not(setfollowing(@mule, @ch)))
    send(@ch, "You cannot take the mule's lead here.")
  end if
  return true
elseif (@action == "return")
  if (not(@inyard) or not(@mule.wornitems.any(p, @p.proto == 8120)) or @mule.wornitems.any(p, @p.contents.any))
    send(@ch, "Bring the mule back to the yard wearing its panniers, with the packs empty.")
    return true
  end if
  if (not(setnpccompanion(@mule, null("character"))))
    send(@ch, "The yard cannot release the current hire yet.")
    return true
  end if
  setfollowing(@mule, null("character"))
  force @mule "dress me none"
  setregister @mule "RBMuleHirer" 0
  send(@ch, "The yard has accepted the mule and ended your hire.")
  return true
end if
send(@ch, "Choose hire, packs, lead or return.")
return true
```

Create `hook create ReedbankMuleHire ReedbankPackService CommandInput packmule`, then `hook conditional ReedbankMuleHire on`. Use `npc set hook add ReedbankMuleHire` on the template or `hook install bracken ReedbankMuleHire` on the live animal.

### Make a delivery

Buy the chit and hold it at the yard. Use `packmule bracken hire`, then `packmule bracken packs`. The second command has the mule grant the hirer ten minutes of ordinary dressing and inventory consent. Open the panniers if necessary, then `put parcel bracken pannier`. Walk to the delivery room with Bracken following. He travels at his own pace. Wait until you can `look bracken` and see his pannier at the destination before moving on. The departure message only says he started walking. Renew `packs` if necessary and `take parcel bracken pannier`. If separated, return to the same room and layer and use `packmule bracken lead`. Back at the yard, `packmule bracken return` checks the panniers and ends the hire, follow, companion and temporary consent. A second traveller can now hire the same mule. Ordinary dressing consent also allows removing gear. The return condition requires the panniers back.

If the yard offers a **cart** as well, add its own approved vehicle, compatible tow point and physical hitch gear. For a cart with shafts, the established vehicle workflow uses `hitch bracken shafts@cart with yoke`, then `unhitch bracken` on return. Give the driver the vehicle and team authority required by that design. A following animal can carry panniers without a vehicle. [Cart building and driving](Vehicles_Routes_and_Scheduled_Transit_Builder_Guide.md)

## When the result surprises a builder

| What the player sees | Where to look |
| --- | --- |
| The horse is present but refuses everyone | Inspect the live NPC's attached AI, the argument order of its permission prog and the horse's owner. On a wild template also inspect initialisation and wildness. A fresh Mount AI starts with no permit prog. |
| Someone can sit on the horse but cannot steer | Check who mounted first, the control prog and its register values. If control is permitted, look at the riding check, tack and whether the animal itself can use the exit. |
| The new owner is right but the horse follows a former rider | Inspect the live handling relationship. An ownership-only register edit does not release a handler. The management command ends the existing assignment and lead on handover. |
| A purchase voucher will not work | Check the shop and prototype IDs, the purchase hook on that buyer, which ticket they actually hold and whether the claim already started. Boarding tickets and hire chits serve different contracts. |
| A hirer cannot take a parcel | Check the ten-minute consent, the actual container component, lid, access, available hands and colocation. Renew `packmule bracken packs` before unloading. |
