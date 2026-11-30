---
slug: vehicles-routes-and-scheduled-transit
category: World building
summary: Build a bicycle, petrol motorbike, horse-drawn cart, electric car, crew-rowed ferry and scheduled train. Match the seats, propulsion and route to each journey.
---

# Vehicles, routes and scheduled transit

A ferryman can wait for a late passenger, ask for another pair of hands and choose when to push off. A station passenger expects to find a departure time, enter a carriage and step onto the right platform at the far end. Both journeys use a real vehicle. The difference is who directs its movement, where its passengers physically are, and what makes a departure possible.

Start with [the vehicle](#what-you-are-building), [the ground it travels over](#rooms-track-and-platforms) and [the timetable](#routes-services-and-journeys). For ordinary roads, try the [bicycle](#a-couriers-bicycle), [petrol motorbike](#a-petrol-motorbike), [horse-drawn cart](#a-horse-drawn-market-cart) or [electric car](#an-electric-city-car). The [Reedbank ferry](#the-crew-operated-reedbank-ferry) adds a working crew and the [two-stop train](#the-two-stop-scheduled-train) adds a walkable interior and timetable.

## What you are building

The **vehicle prototype** is the design. It specifies the exterior item, compartments, occupant roles, movement profiles and any equipment the design calls for. A **live vehicle** is one particular ferry or train, with a location, condition, occupants and equipment of its own. `vehicleproto show <prototype-id>` shows the design. `vehicle show <vehicle-id>` shows the live craft. Approving a new design leaves earlier craft on their original revision.

The **exterior** is the item people see and target. Give it a distinctive noun, short description, material, believable dimensions and weight. Exterior size matters at narrow exits. `vehicleproto set exterior` attaches the linking component to a dedicated item prototype. Create the finished craft with `vehicleproto create`. The vehicle factory makes and links the exterior and its fittings together. For the item commands and review workflow, see [Item authoring](Item_Authoring_Guidelines.md).

| Scale | What a passenger experiences | When to use it |
| --- | --- | --- |
| ItemScale | They occupy a place on a visible item in the outside room. | The saddle of a bicycle or motorbike, or the driver's bench on a cart. |
| RoomContainer | They occupy a named seat, thwart or station. The compartments organise places and equipment. Occupants still share the exterior room and layer. | An enclosed car with passenger doors and seats, or a ferry whose crew and passengers see the same river. |
| RoomScale | Each hosted compartment is a persistent room. People can walk between compartments and leave things aboard. The exterior moves while these rooms keep their identities. | A train where passengers can sit in the carriage while the driver works in a different room. |

A **slot** names a role and its capacity. A passenger bench with capacity eight is one slot definition with eight places. A **station** ties controls to a driver slot. The first station becomes primary. The eligible driver who boards it can gain control automatically. `releasecontrol` and `vehiclecontrol` support a handover. A **crew** slot can contribute propulsion if the prototype enables that setting. Merely naming a seat “rower” gives it no such ability.

An **access point** belongs to a compartment and has a projected item such as a hatch, door or ramp. A **docking** connects a RoomScale access point to the outside world. While boarding is open, passengers have a temporary way between platform and carriage. They can use the normal exit or use `embark` to take a place aboard. Someone who simply walks inside is physically aboard, but occupies no slot. The occupied-places count reports assigned places. Use room descriptions to convey the experience inside and the exterior item's descriptions to convey what an observer sees from shore.

Vehicle permissions apply to individual live vehicles. With no grants the normal access policy is permissive. Once there are grants, plan the passenger list as well as the crew list. For a private launch, `vehicle access <vehicle-id> grant <character> board 1` permits boarding and `vehicle access <vehicle-id> grant <character> control 2` grants operational control. Service, repair and hitch operations have their own level-two grants. Use `vehicle access <vehicle-id> list` to check the result. A permission grant does not unlock a physical hatch.

## Rooms, track and platforms

A map answers two independent questions. Where can the hull go, and where can someone get on or off? Build the hull's path first, then place the passenger approaches.

**Room-exit movement** carries the craft through an ordinary exit. The pilot chooses a direction. The vehicle needs a compatible environment, working propulsion, available crew and room to pass. A river crossing can be as short as two connected surface-water rooms. On a world with manual Pilot proficiency enabled, the helmsman also needs the configured skill. Rowing determines the rowers' contribution separately.

A **RouteRoom** represents a length of world within one room. A **coordinate** is a distance along it, measured from zero. The positive and negative directions can have local names. A **landmark** names a point. An **exit band** covers the stretch where a particular ordinary exit can be used and specifies where someone coming through it arrives. Passing a band does not take the exit. Room-equivalent distance sets how this geography compares to ordinary rooms. [Room building](Room_Building_Builder_Guide.md)

A **stop** identifies the vehicle's actual room, layer and, on track, coordinate. A **platform binding** identifies the room where passengers wait, the train's access-point **prototype** ID, and how close the exterior must be to the stop. This distinction lets the train occupy the track while a passenger waits in a separate station room. A track landmark or ordinary pedestrian exit alone cannot board a passenger into the train.

## Routes, services and journeys

| Record | Builder's decision |
| --- | --- |
| Route | In what order does the vehicle call? Add stops, their platform bindings and dwell durations. Compile a directed leg for every consecutive pair. Preview the distance, direction and exit steps before approval. |
| Service | Which live vehicle runs which approved route revision? Choose a reference departure on the game calendar, a recurrence, an operator mode, and how long the service may hold. A new service starts disabled. |
| Journey | One occurrence of the service. The game tracks its current stop, next stop, boarding state, scheduled and expected time, any delay and the reason for a hold. |

In **automatic** mode, an automatic-capable powered Route profile supplies the driver function. The service opens and closes its bound doors itself. Other required crew, damage restrictions, locks and any authored fuel, power or equipment requirements still apply. In **onboard** mode, provide a controller and have the crew operate the door with `vehicleaccess open <name>` and `vehicleaccess close <name>`. An ordinary manually driven crossing needs neither a route record nor a service.

A controller can also use a RouteRoom without a timetable. `drive forward 100m` advances along the positive direction; `drive to <landmark>` approaches a named point; `drive stop` ends the movement. `drive route <approved-route>` follows the compiled steps, including authored portal traversals. Use this for a charter, a works train or a crew learning the line.

The reference time and recurrence use the game clock. At the due occurrence the journey opens boarding at its origin and waits the origin dwell before attempting to move. Dwell, retry, maximum hold and the travel time calculated from metres per second are elapsed durations. On an accelerated clock, a timetable spaced at half-hour game intervals can leave much less than thirty real minutes between trains. Allow for boarding, both directions of travel and a turnaround margin. [Clocks and calendars](Time_Skies_and_Weather_Builder_Guide.md)

## Small vehicles on ordinary roads

Choose two adjoining street rooms with an exit wide enough for the exterior. Each example below starts a fresh vehicle prototype and uses ordinary directional travel. Prepare a separate, approved exterior item for each design. The item's noun is the word a rider will use in commands, such as `bicycle` or `cart`. Set its weight carefully, especially for the cart, whose team must move the loaded vehicle.

As you build, use `vehicleproto show <prototype-id>` to read back the numbered parts. In the examples, `<road>` is **this vehicle's room-exit movement profile ID**. A propulsion row such as `<pedals>`, a compartment and a slot each have their own ID. When you finish each design, submit it with `vehicleproto submit <comment>`, have a reviewer use `vehicleproto approve <prototype-id> <comment>`, then stand where the vehicle belongs and use `vehicleproto create <prototype-id>`. This makes the exterior and its built-in fittings. Supply any removable engine, battery or hitch gear separately.

### A courier's bicycle

Give the exterior the noun `bicycle` and describe the chain, pedals and narrow saddle. The saddle holds one rider. Making it the driver slot puts the person paying the stamina cost in control of the handlebars.

```text
vehicleproto new Courier Bicycle
vehicleproto set scale itemscale
vehicleproto set exterior <bicycle-item-proto>
vehicleproto set barrierexposure exposed
vehicleproto set compartment add Frame
vehicleproto set slot add <frame> driver 1 Saddle
vehicleproto set station add <saddle> Handlebars
vehicleproto set movement room
vehicleproto set movement propulsion add <road> riderpowered
vehicleproto set movement propulsion multiplier <pedals> 0.85
vehicleproto set movement propulsion terrain <pedals> <paved-street-terrain-id> 0.60
```

The default pedalling calculation uses the departure terrain's stamina cost, the rider's encumbrance and the bicycle's multiplier. The exact terrain setting replaces the general multiplier, so on paving the rider pays 60% of the terrain-and-load cost. A heavier courier spends more stamina on the same street. The exposed setting lets damaging exit barriers reach the rider. At the kerb, use `embark bicycle saddle`, then `drive east`. The rider spends stamina when the bicycle sets off. After arrival, `disembark` leaves it in the street.

### A petrol motorbike

The rider still sits astride an ItemScale exterior. Here the engine supplies the effort, and a pillion passenger can travel without taking control. Use `motorbike` for the exterior noun.

```text
vehicleproto new Dispatch Motorbike
vehicleproto set scale itemscale
vehicleproto set exterior <motorbike-item-proto>
vehicleproto set barrierexposure exposed
vehicleproto set compartment add Frame
vehicleproto set slot add <frame> driver 1 Saddle
vehicleproto set slot add <frame> passenger 1 Pillion
vehicleproto set station add <saddle> Handlebars
vehicleproto set movement room
vehicleproto set movement enginepower <road> 12000
vehicleproto set movement propulsion add <road> engine
vehicleproto set installpoint add none engine propulsion true Cradle
vehicleproto set movement role <road> propulsion
```

**Build the removable engine.** Give a holdable item the noun `engine` and attach three approved components. Their settings do different jobs.

| Component | Settings for the dispatch bike |
| --- | --- |
| Vehicle Installable | Start with `comp edit new vehicle installable`. Set `comp set mount engine` and `comp set role propulsion`. These match the cradle's mount type and required role. |
| Combustion Engine | Start with `comp edit new combustion engine`. Use `comp set formfactor engine`, `comp set output 15000` and `comp set fuel <petrol-liquid-id> 2 litres`. The motor supplies up to 15,000 mechanical watts against a 12,000-watt minimum and burns two litres per running hour. |
| Liquid Container | Use a petrol tank component sized for the bike, for example eight litres. Fit it to the engine item itself so the combustion component can draw from it. |

Submit and review the components and engine item through the [item authoring workflow](Item_Authoring_Guidelines.md). At the workshop, hold the finished engine, open the tank and petrol can if fitted with closures, then use `fill engine can`, `switch engine on` and `install engine motorbike cradle`. The rider uses `embark motorbike saddle`, a companion uses `embark motorbike pillion`, and the rider uses `drive east`. A full petrol can in somebody's inventory cannot feed a dry tank. Fuel burns while the engine is running even at a standstill, so use `switch engine@motorbike off` when parked.

### A horse-drawn market cart

The driver holds the reins from the box. The horse remains a character in the street, hitched to the cart. Make a `cart` exterior and a separate item with the noun `yoke`. For the latter, use a HitchGear component with the Yoke role. On a new `comp edit new hitchgear` component, `comp set role yoke` enables that role. Fit the approved component to the yoke item.

```text
vehicleproto new Market Garden Cart
vehicleproto set scale itemscale
vehicleproto set exterior <cart-item-proto>
vehicleproto set compartment add Cart Bed
vehicleproto set slot add <cart-bed> driver 1 Box
vehicleproto set station add <box> Reins
vehicleproto set movement room
vehicleproto set movement propulsion add <road> externallypulled
vehicleproto set tow add none yoke towed 600000 pull 6 Shafts
```

The shafts accept an incoming hitch of type `yoke`. The number `600000` is the point's maximum towed weight in engine base weight units. The separate `pull 6` multiplies the team's drag capacity at that point. Size the cart and its usual load against the animals your market gardeners actually keep. For working freight, make a dedicated item with a Container component and add it before approval with `vehicleproto set cargo add <cart-bed> none <crate-item-proto> Produce Crate`.

Bring the horse, cart and physical yoke together. A driver with authority over the horse holds the yoke and uses `hitch horse shafts@cart with yoke`, then `embark cart box` and `drive east`. The horse walks through the exit with the cart and its occupants. If a laden cart stays put, check the horse's ability to use the exit, the weight it can draw, and the driver's authority over it. Consent to attach a hitch alone does not give the driver control of the team. At the market, use `disembark` and `unhitch horse` before leading it away.

### An electric city car

Choose **RoomContainer** for a car whose occupants sit inside while it remains an item in the street. The cabin organises its driver and passenger seats. Opening the door lets people board those seats, and closing it readies the car for travel. Everyone moves with the exterior and shares its world room and layer. Use RoomScale when the design needs a cabin people can walk around as a separate room.

Prepare an exterior with the noun `car` and a dedicated door item with the noun `door`. Worlds with the optional vehicle catalogue can use its **Electric City Car** and matching drive module. To build a compatible car of your own:

```text
vehicleproto new Port Electric Car
vehicleproto set scale roomcontainer
vehicleproto set exterior <car-item-proto>
vehicleproto set compartment add Cabin
vehicleproto set slot add <cabin> driver 1 Driver Seat
vehicleproto set slot add <cabin> passenger 3 Passenger Seats
vehicleproto set station add <driver-slot> Steering Wheel
vehicleproto set access add <cabin> door <door-item-proto> Door
vehicleproto set installpoint add none electric_drive propulsion true Bay
vehicleproto set movement room
vehicleproto set movement enginepower <road> 41400
vehicleproto set movement propulsion add <road> engine
vehicleproto set movement role <road> propulsion
```

**Choose the drive and its supply.** The catalogue's sealed electric vehicle drive module has a Vehicle Installable component with mount `electric_drive` and role `propulsion`, an Electric Engine of the same form factor, and a `BatteryPowered_1xCarBattery` component on the module. It takes one charged car battery. For a custom module, use `comp edit new electric engine` and set `formfactor electric_drive`, mechanical `output` in watts and continuous electrical `wattage` with `comp set`. Give it a player-operated switch and parent-item power for the battery arrangement. Match the bay and installable component as on the motorbike. The catalogue module draws 90,000 electrical watts while running and provides up to 180,000 mechanical watts. The car checks the available mechanical output against its 41,400-watt minimum.

At the garage, hold the drive module, open its battery compartment if needed, use `put battery module` and close the compartment. Use `switch module on` and `install module car bay`. At the kerb, `open door@car` opens this car's door. The driver uses `embark car driver via door` and each passenger uses `embark car passenger via door`. Close it with `close door@car` and use `drive east`. At the destination, open the door and `disembark`. Switch off the parked module to conserve its charge. An installed module with a flat battery can fill the bay while supplying no propulsion. The driver's `vehiclepropulsion` readout helps distinguish that from an open door.

## The crew-operated Reedbank ferry

Give Reedbank two **water landings**, West Landing and East Landing, connected east–west. Both are water-surface rooms on `GroundLevel`; a dry quay can adjoin each landing. Use navigable surface-water terrain on both ends of the crossing. Very shallow water is also supported in worlds using that terrain surface. Passengers board this open ferry from its exterior room and layer. Describe the water landing as such and give disembarking passengers a practical way back to dry land. A passenger stepping off into swimming water enters the water.

For a public wading landing, choose a `veryshallowwater` terrain with an immersion size appropriate to the people using it. It supplies a supporting bottom at ground level. At a deeper landing a heavily laden traveller can sink below the ferry before boarding. The boat's protected exposure begins once they are aboard. [Very shallow water and silt](../World/Very_Shallow_Water_and_Silt.md)

**Prepare the hull and sweeps.** Make a dedicated exterior item with noun `ferry` and short description “a flat-bottomed reed ferry”. Give it a full description that an approaching traveller would recognise, such as tarred seams, low gunwales and long sweeps resting on iron pins. Approve the item. If your world has the optional vehicle catalogue, `vehicleproto list` can also lead you to the existing **Ferry Barge** design.

For an oar, use a holdable item fitted with the **Vehicle Oar** component. If your world needs one, start with `comp edit new vehicleoar`, use `comp set efficiency 1.0`, submit and review the component, then attach its Current ID to the sweep with `item set add <component-id>`. Review the sweep and supply one to each working rower. Its efficiency and physical condition affect its contribution. Choose the skill your world uses for this exertion, for example Rowing, Athletics or Swimming.

**Lay out the boat.** In these examples, angle brackets stand for your world's IDs or names. Keep the ID printed by `vehicleproto new`. Use `vehicleproto show <ferry-proto>` after adding each group of definitions to collect the compartment, slot, movement profile and propulsion IDs. These IDs are separate.

```text
vehicleproto new Reedbank Ferry
vehicleproto set scale roomcontainer
vehicleproto set exterior <ferry-hull-item-proto>
vehicleproto set compartment add Open Hull
vehicleproto set slot add <hull-compartment> driver 1 Tiller
vehicleproto set slot add <hull-compartment> crew 2 Rowing Thwarts
vehicleproto set slot add <hull-compartment> passenger 8 Cross Benches
vehicleproto set station add <tiller-slot> Steering Sweep
vehicleproto set slot propulsion <rowing-thwarts-slot>
vehicleproto set movement room
vehicleproto set movement environment <room-profile> surfacewater
vehicleproto set movement waterexposure <room-profile> protected
vehicleproto set movement propulsion add <room-profile> rowed
vehicleproto set movement propulsion trait <rowed-propulsion-id> <rowing-trait-id>
vehicleproto set damage add 100 1 50 100 true hull
vehicleproto submit Reedbank crossing service
vehicleproto approve <ferry-proto> Ready for the West Landing
```

The helmsman steers. Either thwart can provide the rowing effort. The benches carry eight passengers who contribute no strokes. Protected exposure represents the dry floorboards of an intact hull. The hull is the single damage zone here, with movement disabled at 50 damage and destruction at 100. This design leaves the gunwale open, so it needs no separately operated hatch.

**Make the crossing.** Stand on the water surface at West Landing and use `vehicleproto create <ferry-proto>`. The helmsman uses `embark ferry tiller`. Each rower holds or wields a sweep and uses `embark ferry rowing thwarts`. A traveller uses `embark ferry cross benches`. From the tiller:

```text
vehiclepropulsion
vehiclestatus
drive east
```

The controller chooses the exit. The engine checks the able rowers with ready oars and sufficient stamina in the contributing slot, then resolves their strokes. One ready rower can get underway; a second can change performance. Shore observers see visible riders with the craft. At East Landing wait for movement to finish, let passengers `disembark`, then `drive west` when the return party is aboard. If the ferry refuses to cast off, read the controller's readiness line first. An oar in a bag, a rower on a passenger bench and a dry destination are three different problems.

## The two-stop scheduled train

Build the **Quayside Local**, a single carriage and cab serving Quay and Market. The railway company provides traction as part of the setting. This version uses a powered profile with zero metered draw, so a builder can run a public timetable without supplying batteries. A resource-managed railway can instead specify a positive `movement route power <watts>` and install a working power producer able to meet the route's draw. In both versions the train still occupies the track, takes time to travel and must be fit to depart.

### Lay out the railway

Make two ordinary station platform rooms and an empty room for a kilometre of track. In the track room, before creating any exits, give the line its geometry. Keep the three room IDs. The station and track can now have their own descriptions, lighting and use by other characters.

```text
room set route create 1km
room set route direction positive marketbound
room set route direction negative quaybound
room set route roomequivalent 100m
room set route landmark add 0m "Quay buffers"
room set route landmark add 1km "Market buffers"
```

Link Quay platform to the west end of the track and Market platform to its east end using your ordinary room exits. From the track side, anchor each exit. Use its actual exit keyword if the west and east exits in your world have different names.

```text
room set route exit west band 0m 2m arrival 0m
room set route exit east band 998m 1km arrival 1km
room set route validate
room set route map
```

A person who enters the track from Quay is now at zero. The railway's **stops** will both be on the track; passengers use the platform rooms. The train travels the whole kilometre between them.

### Build the carriage and cab

Prepare two dedicated, approved item prototypes, one for the train exterior (noun `train`) and one for the passenger doors (noun `doors`). A plain door projection is sufficient. Adding the access point supplies the vehicle access component. Choose an indoor terrain available in your world. As with the ferry, take IDs from `vehicleproto show <train-proto>` between steps.

```text
vehicleproto new Quayside Local
vehicleproto set scale roomscale
vehicleproto set exterior <train-exterior-item-proto>
vehicleproto set compartment add Driving Cab
vehicleproto set compartment add Passenger Carriage
vehicleproto set compartment interior <cab> <indoor-terrain-id> indoors
vehicleproto set compartment interior <carriage> <indoor-terrain-id> windows
vehicleproto set compartment description <cab> A brass regulator sits within reach of the driver's stool. Two narrow panes overlook the rails.
vehicleproto set compartment description <carriage> Varnished benches face across a narrow aisle. Brass luggage racks run beneath the arched roof, and a bell cord hangs beside the platform doors.
vehicleproto set compartment link add <cab> <carriage> aft forward "the passenger carriage" "the driving cab"
vehicleproto set slot add <cab> driver 1 Driver's Stool
vehicleproto set station add <driver-slot> Regulator
vehicleproto set slot add <carriage> passenger 20 Bench Seats
vehicleproto set access add <carriage> door <door-item-proto> Platform Doors
vehicleproto set movement route
vehicleproto set movement route speed 10m/1s
vehicleproto set movement route propulsion powered
vehicleproto set movement route power 0
vehicleproto set movement route automatic
vehicleproto submit Quayside passenger stock
vehicleproto approve <train-proto> Cleared for the Quayside line
```

The compartment text becomes the description of each newly generated room. The two quoted labels describe where the **outgoing** and **return** passages lead. Connect the public door to the passenger carriage so a new arrival can find the seats and return to the same door. The open internal passage allows people to visit the cab; design access separately if it should be restricted.

Enter the track from Quay and use `vehicleproto create <train-proto>` at zero metres on `GroundLevel`. Record the **live train ID**. Find the Platform Doors **access-point prototype ID** in `vehicleproto show <train-proto>`. Those two numbers serve different purposes below. Keep the doors unlocked.

### Give the train an outward and a homeward run

```text
vehicleroute edit new Quay to Market
vehicleroute set stop add "Quay" <track-room> GroundLevel at 0m
vehicleroute set stop platform add "Quay" <quay-platform-room> <platform-doors-proto> 2m
vehicleroute set stop dwell "Quay" 30s
vehicleroute set stop add "Market" <track-room> GroundLevel at 1km
vehicleroute set stop platform add "Market" <market-platform-room> <platform-doors-proto> 2m
vehicleroute set leg compile "Quay" "Market"
vehicleroute preview
vehicleroute validate
vehicleroute submit Outbound Quayside line
vehicleroute approve <outward-route-id> Open to passenger traffic
```

The preview should show a linear step from 0 to 1,000 metres. At 10 m/s that is about 100 seconds underway, plus the departure boarding window. The two-metre tolerance allows docking near the stop. It does not shorten the journey or move a distant train to the buffers.

The outward run ends at Market with the platform available for passengers to alight. Recurrence alone cannot bring the train home. Give Market its own departing service using the same train. Create a **new route** so both directions have independent IDs and can stay in service together.

```text
vehicleroute edit new Market to Quay
vehicleroute set stop add "Market" <track-room> GroundLevel at 1km
vehicleroute set stop platform add "Market" <market-platform-room> <platform-doors-proto> 2m
vehicleroute set stop dwell "Market" 30s
vehicleroute set stop add "Quay" <track-room> GroundLevel at 0m
vehicleroute set stop platform add "Quay" <quay-platform-room> <platform-doors-proto> 2m
vehicleroute set leg compile "Market" "Quay"
vehicleroute preview
vehicleroute validate
vehicleroute submit Homeward Quayside line
vehicleroute approve <homeward-route-id> Open to passenger traffic
```

### Put both runs on the timetable

For a clock with 60-minute hours running at real time, use 08:00 at Quay and 08:15 at Market, repeating each half-hour. Choose a date in your world's calendar and replace the two bracketed departure fields with full dates and times, for example `1/Jan/42 08:00:00` and `1/Jan/42 08:15:00` on a calendar that recognises January. On a faster world clock, widen the spacing to fit the actual boarding and trip durations. The vertical bars in these commands are literal separators.

```text
vehicleservice new Marketbound Local | <outward-route-id> | <live-train-id> | <date at 08:00> | every 30 minutes
vehicleservice set operator automatic
vehicleservice set retry 30s
vehicleservice set maxhold 5m
vehicleservice audit "Marketbound Local"
vehicleservice set enabled true
vehicleservice new Quaybound Local | <homeward-route-id> | <live-train-id> | <date at 08:15> | every 30 minutes
vehicleservice set operator automatic
vehicleservice set retry 30s
vehicleservice set maxhold 5m
vehicleservice audit "Quaybound Local"
vehicleservice set enabled true
```

Set the first marketbound occurrence to fall before the first quaybound one while the train is waiting at Quay. The return service reuses the very same carriage, with anything passengers left aboard. A departure due while another journey still has the train is skipped. For a more frequent service, allow more time or assign enough rolling stock, giving each train a schedule that returns it to its own next origin.

### Ride from Quay to Market

At Quay platform, `transit services Market` finds the line and `transit departures Market` shows its local departure. Use `transit status "Marketbound Local"` for the service's live state. When the doors open, `embark` lists the docked train. `vehiclestatus train` shows occupied places and door state. Take a seat with `embark train passenger`, or use `embark "Quayside Local" passenger` to select the named train. Look around from a bench to see the carriage description you authored.

During the trip, `vehiclestatus` reports the journey from an occupied slot. The passengers remain inside the same carriage as the exterior advances. People aboard hear movement announcements; observers outside perceive movement near their own position along the track. At Market the platform doors open again. From the passenger carriage, `disembark` brings the rider out onto Market platform. Someone who walked into the cab should return through the internal passage to the compartment with the public door.

## Keeping a line in service

| What someone sees | Where to look and what to change |
| --- | --- |
| A service is listed, but the local departures board is empty. | Check the direction, whether this station is the origin of the next run, and whether the viewer is on the bound platform or within the stop tolerance. A train already underway is no longer a local departure. |
| The train is visible on the track but nobody can board at the station. | Use `vehicleservice audit "<service>"`. Match the track room, layer and coordinate to the live train. Check the binding's platform room and the prototype ID of its door, then check the live door's lock, damage and open state. |
| A train is held at departure. | Read `transit status "<service>"` and `vehicle show <train-id>`. Restore the missing crew, power, usable module or access as indicated. A train held before its first boarding retries the doors and gives passengers their boarding window once the obstruction clears. A fault on arrival needs staff attention; check the destination docking before sending another run. |
| Yesterday's line stopped working after track edits. | The approved route pins the topology it was compiled against. Edit a new route revision, recompile the affected legs, validate, submit and approve. Disable the service, finish or cancel its active journey, assign the approved revision with `vehicleservice set route <route-id>r<revision>`, audit and re-enable. Repeat for the other direction. |
| The train missed a departure during downtime. | Check the service's next game-clock occurrence. Missed runs are skipped. An interrupted active journey recovers from its saved position and records delay. Inspect its current stop and location before moving any rolling stock. |

### Give the operator more to do

- **Handle freight.** Give the projected hold item a Container component. Add it with `vehicleproto set cargo add <compartment-id> <access-id> <hold-item-proto> Forward Hold`. Passengers target fittings on a particular craft with `thing@vehicle`, for example `open hatch@ferry`. Binding the hold to a hatch lets the crew control access to the cargo.
- **Maintain traction.** An installation point specifies a mount type, an optional module role and whether a working installation is required for movement. The actual installed item's components supply its capabilities. A powered railway can draw from usable installed producers. A line that burns fuel can specify `vehicleproto set movement route fuel <liquid-id> <volume>/<distance>` and carry the right liquid in an installed container. A separate `enginepowered` Route profile requires running mechanical engine output and an onboard operator. Use `vehicle audit <vehicle-id> resources` to identify the installation or supply that is holding up a departure.
- **Run the station.** A public timetable supplies travel and boarding. Fares, reservations and a ticket clerk's rules are separate decisions for your game. FutureProg can respond to departures, stop arrivals, delays, cancellations and faults, for example to ring the station bell. For signs, announcements and a manifest the crew can actually read, see the bilingual port example. [FutureProg](FutureProg_Builder_Guide.md) · [Languages, accents, signing and literacy](Languages_Accents_Signing_and_Literacy_Builder_Guide.md#worked-example-the-bilingual-ferry-port)
