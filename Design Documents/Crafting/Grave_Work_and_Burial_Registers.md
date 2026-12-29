# Grave work and burial registers

A grave is a fixed game item with a persistent soil cover and a stable plot reference. A yard has a finite number of places. Digging reserves a place, and a successful craft creates the grave at the work site. The same remains and burial tokens stay in the grave through filling, reopening and restart. Ordinary container commands cannot open, close, fill, empty or retrieve from a grave.

## Player commands

- `craft begin <dig craft>` starts a cut in the current ground.
- `grave show D04` shows its cover and any marker inscription.
- `grave lower corpse D04` lowers the actual remains from the ground, the worker's hands or a local litter. A configured shroud or explicitly dedicated small token may also be lowered.
- `grave dedicate <item> D04` dedicates a small item for that grave. The worker must be able to handle the item and any recorded owner must be the worker.
- `craft begin "fill a grave" at D04` covers the grave after successful completion. An unused empty cut can be backfilled and its place made available again.
- `grave mark D04 <inscription>` records a short plain inscription. A keeper or the person who recorded the burial may change it. Use `clear` to remove it. The register survives changes to the marker.
- `grave warrant D04 <person> <reason>` allows a keeper to issue a one-day warrant to a person present.
- `craft begin "reopen a grave" at D04` requires a valid warrant. Add `illicit` to attempt an open disturbance. A witness must see the worker for the native crime system to receive a report. The account's lawful-action setting remains in force.
- `grave lift D04` lifts the remains from an open grave into the room. Supply an item keyword to lift a token instead. A court hold still prevents removal.
- `grave lodge D04` registers the skeletal remains lifted from D04 at the local ossuary. The keeper of the plot or an officer of the mortuary must be there with the actual bones, on the floor or on an accessible litter. An item keyword also works. Fresh remains, personal effects, disputed custody and ambiguous transfers block the deposit.
- `grave reclaim D04 ossuary` lets a keeper back at the open, empty plot release the place after the deposit. The clerk checks the receipt, the original item and the actual shelves. Lodging alone never releases a place.
- `grave reclaim D04 <destination room id>` verifies a reburial. Where there is an ossuary, the destination must be a different registered grave with the cover closed, even within the same yard. In worlds without an ossuary a verified transfer to the floor of a different room or a recorded grave still qualifies. Carrying the remains or placing them in an ordinary container never qualifies.
- `grave register <group>` reads the public burial entries at a configured desk or public ground in that economic zone. Private grounds are visible only to their keepers. `grave notices` reads the latest scarcity notice at a ground.
- `grave correct <grave item id> <public name>` lets a keeper at the authorised register record a corrected public name. The original entry and the correction history remain in the register.
- `grave permit <person>` lets a keeper grant one day of access to an enclosed ground.

The worker must be physically present at the plot. A used plot remains allocated after exhumation until its keeper records a verified transfer. The grave cannot accept a second corpse. Digging and reopening leave the corpse's normal decay in effect. No supernatural transformation is part of this system.

## Configuration

Administrators configure the room they occupy. Quote group names containing spaces and separate appointment IDs and warning counts with commas.

```text
grave ground set <economic zone> <group> <prefix> <first> <capacity> <keeper clan> <appointment ids|none> <consecrated> <public> [warning counts|none]
grave ground clear
grave fieldpolicy set <economic zone> <physical zone> <soil tag>
grave fieldpolicy clear <physical zone>
grave desk set <economic zone> <group>
grave desk clear
```

Use the same group and prefix for adjoining rows, with non-overlapping number ranges. Warning counts apply to the combined group. Only allocated graves count against the group when a notice is posted. The register shows places available now and live temporary reservations separately. The latest threshold notice is also readable at the corresponding register desk. An idle reservation lasts one game day. A fixed open cut occupies its place until it is backfilled or released. An enclosed ground requires a keeper appointment or a recorded permit. A public desk grants access to the group's public entries within the configured economic zone. A keeper may also read the private entries of grounds they manage.

A field policy allows one grave per suitable unbuilt outdoor room in the selected physical zone. The room or its terrain must carry the configured soil tag. The room must have no property or agriculture field. Field entries remain outside the public yard register.

## Craft and item authoring

Create a `Grave` item component and attach it to a dedicated fixed grave item prototype. Its optional shroud prototype identifies the shroud accepted without a dedication. Do not attach ordinary container components to the same item.

Use the `graveplot` input for a free place and the `gravestate` product with operation `dig` and the grave item prototype. Place the input in phase 1 to reserve the place at the first stroke. Use a `grave` input with state `open` and a `gravestate` product with operation `fill` for covering. Use state `closed` and operation `reopen` for opening a covered grave. A grave craft requires one matching grave-work input, one state product, a configured check trait and no failure products. Keep the craft interruptable when helpers should be able to resume it. A saved workpiece records the exact reservation, target, tool identities and pace. Completion rechecks the site, permission, reservation, tools and contents before changing the cover. Illicit work can only be resumed by its original worker, and the lawful-action setting is checked again.

The configured trait is checked once for the workpiece. Major failure, failure and minor failure multiply duration and stamina by 1.75, 1.50 and 1.25. Minor pass, pass and major pass use 1.00, 0.90 and 0.80. Tool speed also multiplies duration. Every outcome completes the work. A resumed interrupted phase runs its full saved duration again, with its prior tool and stamina charges retained.

The completion product implements the shared `ICraftProductOnSuccessfulCompletion` contract. Its effect runs after the final work phase has elapsed. Grave placement, cover, reservation and register changes share a guarded write with a persistent completion receipt. A repeated completion uses the receipt and does not apply the work again. Generic crafts and tools cannot consume a grave. The grave component rejects ordinary container transfers, and deletion or morphing preserves its contents when a spatial location is available.

## Register and custody

An office can designate one permanent item with the `Ossuary` component using `morgue policy <zone> ossuary <item id>`. See [civil mortuary setup](../Economy/Civil_Mortuary_and_Court_Custody.md#secondary-burial). The component holds the original items through restarts. It accepts no ordinary deposits, withdrawals or emptying. Occupied shelves resist deletion and replacement. A copy of the furniture starts empty.

The register remembers the last body lifted from each plot and the last grave each body left. If two burials took place before either plot was released, the single deposit records the most recent exhumation. A keeper must still visit and verify each empty site. The old entries survive reuse of the plot number. Neither a missing body nor a matching name proves a transfer.

With the optional [return policy](../Economy/Civil_Mortuary_and_Court_Custody.md#death-rites-and-returns), closing and opening the cover affects exposure. The item and its register are authoritative. There is no interior room. A closed grave may give an audible sign. A body rising from an open grave leaves an empty, reserved plot until its eventual resting place is verified.

The register stores a public name supplied by the civil service, the plot reference, grave item ID, date and event. A correction adds an event and changes the name displayed by the public register while retaining the original entry. Actor identity, private warrants and transfer details stay out of the public view. Markers are independent of the register. Reopening requires a warrant unless the worker explicitly selects illicit work. The normal law system can apply the optional Grave Disturbance offence to visible witnesses. The law and its penalties are configured by the world builder.
