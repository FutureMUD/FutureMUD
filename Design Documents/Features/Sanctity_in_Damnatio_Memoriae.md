# Sanctity in Damnatio Memoriae

Use the [Sanctity template](../../FutureMUDLibrary/RPG/Influences/Templates/sanctity.json) as a starting definition on the [influence scale system](Influence_Scales_System.md). The [builder guide](../Builder%20Guides/Influence_Scales_Builder_Guide.md) shows how to bind it to local content. The map, item catalogue, projects, priestly knowledge and decisions about intent require local authoring. This document records a proposed campaign configuration. It does not describe the state of a live server.

## At the gate

A scout, a watchman and a murderer return together. Smoke leans towards each of them. The sexton sees three people in need of help. He cannot tell who owes restitution.

| Traveller | Earned | Outstanding deed | Exposure | At the door | 36 minutes inside | 54 minutes inside |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Scout | 0 | 0 | −45 | −45 | −15 | 0 |
| Watchman | 0 | −5 | −40 | −45 | −15 | −5 |
| Murderer | 0 | −15 | −30 | −45 | −15 | −15 |

They enter together on +100 ground just after the acts. A killing weighs on the watchman for four embodied hours. The murderer owes restitution. Neither obligation is affected by the length of the visit. A witness who earned +70 and lost 15 on the road recovers +70 in eighteen minutes. Camping in church cannot take that witness to +71.

### What people can see

The human starting value is zero. Negative readings have four bands beginning at −15, −40, −60 and −85. The positive bands begin at +15, +40, +60 and +85. A copper taste can warn the traveller before companions notice smoke bending towards them. At the other end, candles steady, warmth gathers in the hands and light rests like a mantle. Ground has its own cues. A builder can restrict an external cue to observers who know what to look for. Use private `reckoning` for a route out of trouble. Let the player choose whether to describe that route to anyone else.

An assay compares the traveller and ground, and can forecast whether a chosen sanctuary would reject the traveller without protection. It requires consent when performed on someone else. The reading is evidence of present danger. It cannot distinguish exposure from a journey, a killing in defence and an outstanding murder with the same total.

## Build a way home first

| Place | Durable ground | Effect or purpose |
| --- | ---: | --- |
| Mirandola street | +15 | Clear 7.5 points of exposure per real hour. Safe access to aid. |
| Church | +100, locked | Clear 50 per hour if safe. Unholy entrants face rejection. |
| Outside clinic | +15 | A reachable place for the sick, the penitent and the priest. Keep its approaches below +60. |
| Typical unsettled plot | −65 | Lose 32.5 per hour, down to −65 before outstanding marks. |
| Deep Gaap | −90 | Lose 45 per hour, down to −80 before outstanding marks. |
| Breach | −100 | Lose 50 per hour, with the same −80 expedition limit. |

Treat these as starting assignments. Bind the city with a zone default, then identify and lock individual churches. Leave a path around each church. Use terrain defaults only where a zone value will not hide them. Configure a fresh infernal NPC through the `infernal` profile, which starts at −90 and cannot rise above −60. It uses the same rejection and damage rules as a player. Keep an ordinary human on the default profile.

At −90 a clean neutral human has 80 minutes before reaching the −60 danger line. A recent killing shortens that to 73 minutes 20 seconds. Each outstanding murder from neutral costs twenty minutes until amends. Only earned standing and exposure determine when the expedition limit is reached. A timed mark cannot absorb a portion of the journey and leave its owner cleaner once it expires.

### Rejection

At present Sanctity of −60 or below on ground of +60 or above, warn a traveller with ordinary safe movement. An explicit override, an administrative movement override, a forced move or a change underfoot can put someone inside. The body has 20 seconds before the first pulse. Repeat every 15 seconds, with 60 seconds on safe ground required for a fresh grace period. A short exit or reconnection cannot supply fresh grace. Safe conduct suspends the burn for two active minutes. No passive recovery occurs during rejection, including an escorted crossing.

Start with injury off. The sample pulse requests two points of Eldritch damage and four of pain on one exposed body part. Actual injuries depend on biology and ordinary defences. Check humans, native creatures, the unconscious, short exits, rescue and return from link loss before permitting live injury. Preserve a safe return route even after settlement changes the map.

## Deeds and obligations

| Evidence or decision | Example effect | Limit or end |
| --- | ---: | --- |
| Service at a burial or a costly rescue | +4 or +6 earned | Ordinary service stops awarding at +40. |
| A difficult vow fulfilled | +10 earned | Require a distinct, verified fulfilment. |
| Vigil | +10 temporary grace | Once per 24 active hours, lasting 24 active hours. |
| Intentional injury, then a qualifying killing in that encounter | −2, replaced by −5 | One hour or four hours. The ordinary violence subtotal stops at −15. |
| An explicit finding of murder | −15 per incident | Replaces the lesser finding for the same incident. No automatic expiry or ordinary violence cap. |
| Accepted wager | −1 | Up to three per hour, each lasting an hour. |
| Voluntary intoxication | −2 | Two hours, with a return to sobriety before another episode. |
| A pact | −12 | Release by verified discharge. |

Reports of injury, killing, wagers and drink start in observation mode. Compare each with actual play before enabling its consequence. Staff adjudicate intent. Use the same incident reference as the lesser finding where one exists. An arrest, several wounds or several legal jurisdictions cannot on their own decide murder. A rescue, vigil, qualifying burial, pact or fulfilled vow needs a trusted finding. Require a real cost and the same reference on every retry.

A murderer at +80 reads +65 and can still look holy. Both outstanding bloodguilt and subsequent amends bar service as a witness or surety. Restitution for the named death replaces −15 with −5. A witnessed reconciliation or eight more embodied hours then releases the mark. There is no need for a victim's player to return. Offer an unpaid public project alongside the staff-verified route of supporting dependants or returning property. A service completion is worth one transition on one qualifying incident. It cannot also fund a burial award.

Four murders from zero put someone at −60 with no exposure at all. A dose should cost them nothing because there is nothing to wash away. Making amends for one brings them to −50. With a further −30 from Hell, that same act instead leaves them at −80. An attended cleansing of 20 brings them to the still-dangerous −60. A separate dose of ten gets them to −50. Their remaining obligations are unchanged.

## Teach the response over time

| Story milestone | What to make available | What it teaches |
| --- | --- | --- |
| The first returns | Private signs, a safe street, an attendant and matched tapers for an assay. | Recognise risk before crossing. People with the same signs can recover differently. |
| A working infirmary | Measured blessed water clearing up to 10 and attended cleansing clearing up to 20. Each has its own hourly patient cooldown. | A diluted supply yields fewer doses. A priest can help someone reach safety without absolving a death. |
| Expedition planning | A 90-minute travelling blessing reducing loss by 50% and a worn relic reducing it by 25%. | Different families combine to admit 37.5% of the usual loss. Two relics in the same family give only the stronger benefit. Travel reduction is capped at 75%. |
| Rescue parties | Two minutes of safe conduct, plus a field reliquary moving effective ground 20 towards zero for an hour. | Buy time and a place to work. Neither measure can sanctify land or confer a witness's qualifications. |
| New foundations | A +60 witness, an eligible crew and supplies at a fixed offering stone. A +85 surety can give up 15 earned points to clear 15 exposure from another. | A public duty can demand real sacrifice. The payer must be able to spend earned standing and the recipient must benefit fully. |

The template has surety available. Bind the remaining rites to local knowledge, instruments and supplies before making them available. The setting can reveal a practice by teaching its knowledge through existing lessons, by discovering a new supply, or by placing a new project in reach. These are commissioning choices. The scale does not create the objects or teachers.

## Which plot should the company save?

Survey first. A guild with a reliable tester can map dangerous routes and identify a profitable infernal workshop. Its neighbour may want that very room for an orchard. Require durable ground of −40 or lower for one infernal recipe. A successful settlement can close the workshop. Preserve some dangerous ground by choice.

| Step | Lasting result | What the company gains |
| --- | ---: | --- |
| Survey and drive the boundary stakes | −30 | A camp. A fresh traveller bottoms out at −30 before marks. A more afflicted traveller gains no passive relief here. |
| Drain, wash and defend the soil | −10 | A place to test resistant crops or work with a temporary ward. |
| Establish a holding | 0 | Ordinary sowing can pass its lasting-ground requirement. The site supplies no passive recovery yet. |
| Maintain a local refuge | +15 | A route home and a place to administer care. |
| Consecrate a chosen chapel | +60 | A sanctuary with a dangerous threshold. Only choose a location with an alternative route. |

For each step, author a local project and its allowed starting interval. Place a permanent offering receiver and supply one measured pure offering. The crew completes the work. A qualified witness seals it at the stone. Keep the focus, knowledge, final target and text configurable for each stage. Prove the first step unlocks the next, a rival cannot claim the same ground twice, and cancellation releases only its own claim. A ward on the −10 plot can bring the effective reading to zero. Roots still need the durable holding.

## Before opening the route

1. Reproduce the three arrivals and the returning +70 witness. Save during a visit and compare the forecast with actual embodied time. Check both orders of restitution and cleansing.
2. Send a human and an infernal NPC through a chapel, with and without conduct. Test the warning before a voluntary crossing, an override, the clock on a short exit and the emergency switch. Record wounds on disposable bodies.
3. Have a priest offer help to someone with no exposure, then to a traveller with an outstanding duty. Confirm privacy, expiry, refusal, dilution, actual cost, separate cooldowns and a route to safety with no priest online.
4. Ask players to explain what a visible sign proves, how much longer they would stay out, and what they would do at the gate. If they infer guilt from a sign, improve the presentation before changing the numbers.
5. Compare a warded plot with a permanent settlement. Hold and resume an interrupted craft, pause a field before completion, check wages and materials, and verify that the final offering happens only once. Repeat after a restart.
