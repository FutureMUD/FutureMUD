# Civil mortuary and court custody

Use a civil mortuary when the town wants a public receiving desk, civilian bearers and separate decisions about the funeral and the estate. The court can also keep exhibits apart from a prisoner's ordinary belongings. Both services are optional. A game without civil policies keeps its existing patrol and estate workflows.

## Set up the receiving desk

1. Give the economic zone a public morgue office and a different, secured storage room. Locate both in the same physical zone. Assign one receiving service to that physical zone. The authority must cover the zone.
2. Enable [probate](Estate_Probate_and_Item_Ownership.md#optional-human-probate-policy) for the intended race and set up its claim period, managers, fallback inheritor and auction house. A probate fallback for deaths outside town does not extend the bearers' patrol area.
3. Configure a [public burial ground, grave component and two crafts](../Crafting/Grave_Work_and_Burial_Registers.md). Verify that the shovel meets both tool requirements. Place a two-person drag aid and shovel where the crew can recover them. Stock the configured shroud prototype in storage.
4. Set up the service with the commands below. Supply numeric IDs. Lists take space-separated IDs or `none`. The litter and shovel are individual items. The shroud is a prototype.

```text
morgue policy <zone> create <physical-zone> <authority> <race>
morgue policy <zone> officers <appointments>
morgue policy <zone> judges <appointments>
morgue policy <zone> registrars <appointments>
morgue policy <zone> excluded <rooms>
morgue policy <zone> bearers <leader-npc> <helper-npc> <litter> <shovel>
morgue policy <zone> funeral <ground-room> <dig-craft> <fill-craft> <shroud-prototype>
morgue policy <zone> times <volunteer-seconds> <burial-days> <maximum-route-length>
morgue policy <zone> show
```

The volunteer period uses real seconds. Burial, vigils and judicial holds use the zone's calendar. Keep the two NPCs free to move. Add restricted work areas to the excluded rooms. A crew cannot pass through a closed route, seize a body from someone else or collect from private premises. Use `morgue policy <zone> pause` to remove the automatic crew while leaving the desk open. Reassign the bearers to resume dispatch. A service with receipts cannot be deleted.

## Follow one funeral

- **Discovery.** At the body, use `report body corpse`. The designated authority records the report even where jurisdictions overlap. Volunteers may bring the body to the desk before the bearers set out. Anyone bringing the body to the office can use `morgue admit corpse`. Reports, readmission and restart all match the same death.
- **Collection.** The two bearers walk to the reported location and use the litter to bring the body back. Check `morgue reports` for delays. Resolve the obstruction or missing equipment before using `morgue retry <body-number>`. The crew gains no arrest power or title to the effects.
- **Intake.** At the desk, `morgue list` shows available entries. Use the number in this list for funeral commands. A registrar can record a public identification with `morgue identify <number> <public-name>`. Officers use `morgue history <number>` for private receipts. Corrections preserve earlier entries.
- **Funeral authority.** During life use `morgue nominate <person|none>`. A personal heir, delegate or authorised officer can arrange a funeral. Use `morgue delegate <number> <person>` or `morgue vigil <number> <days>` at the desk. An institution inheriting the residue gains no funeral authority from that inheritance.
- **Investigations.** Use `morgue hold <number> <days> <reason>` and `morgue releasehold <number> <reason>`. Where a court is configured its judicial appointments govern these decisions. A revival suspends further release, burial and estate sales for review. A subsequent death has its own record.
- **Release.** Use `morgue claim corpse <which>` to bring the body to the desk. `morgue shroud <number>` issues one available shroud for the funeral. A private funeral can also start at the graveside. The body and effects must still be accounted for.
- **Belongings.** `morgue claim item <which>` releases proven property separately. A clan representative needs estate or clan property management privileges. The claimant must be authorised for every article in a bundle. Unresolved exhibits stay under court seal.
- **Charitable burial.** After the waiting period, the crew can take an unclaimed body to the designated public ground and perform the dig and fill crafts. A vigil, hold, missing crew, obstruction or full ground can delay the work. When the yard fills, new cuts stop and the desk continues to receive bodies. Normal decay continues.

## Secondary burial

Place a permanent, fixed item with the `Ossuary` component in the receiving service's physical zone. Assign its item ID with `morgue policy <zone> ossuary <item id>`. It cannot be reassigned once it has accepted remains. The room can adjoin a charnel house where attendants sort the tallies and prepare transfers. The ordinary receiving desk and locked storage continue to handle fresh deaths.

Follow the [grave commands](../Crafting/Grave_Work_and_Burial_Registers.md#player-commands) for a warranted exhumation, deposit and release. Where shelves are configured, officers can also act as keepers in the service's public common ground. This grants no access to enclosed grounds. A skeleton without a recorded exhumation is ineligible. The office records the specific bones, last grave, shelf, receiving officer and date. An ossuary deposit ends further collection and burial dispatch for these remains. The original property and probate records remain separate.

## Death rites and returns

This optional policy applies only to new, eligible final deaths recorded at an office. It covers players and NPCs of the office's race. A world without a policy creates no return records. Configure two distinct NPC templates, two distinct races compatible with the original body, an exitless permanent peaceful holding room, and the clan and ranks allowed to officiate.

```text
morgue policy <zone> returns <Hollow template> <race> <Returned template> <race> <holding room> <clan> <rank ids>
morgue policy <zone> returntimes <days> <warning seconds> <maximum walking> <interval seconds>
morgue policy <zone> hollowskills <skill id> <rating> ...
morgue policy <zone> returnedskills <skill id> <rating> ...
morgue policy <zone> arrivals
morgue policy <zone> suspendreturns
morgue policy <zone> resumereturns
```

Use `none` to clear a skill list. The Hollow template needs the [Hollow AI](../AI/NPC_AI_and_Group_AI_Runtime.md#hollow-ai). Provide a compatible combat setting and usable natural attacks. The Returned template must have no AI. Choose needs, breathing and health rules appropriate to the races. Use [influence ministries](../Builder%20Guides/Influence_Scales_Builder_Guide.md#offer-a-ministry) to make the two rites available. A complete living rite follows that body through the current health crisis. A full game day of recovery ends it. A finished commendation or a transferred living receipt protects just one death.

| At the due date | Result |
| --- | --- |
| Rites and a closed consecrated grave | Quiet for as long as the grave stays closed. |
| Rites and a closed unconsecrated grave | The remains stay confined. Witnesses can hear the disturbance. |
| Rites and exposed flesh | A witnessed warning precedes a possible Hollow. Closing the grave or removing exposure interrupts the warning. |
| No rites, including a closed burial | One separate Returned likeness enters the holding room. The remains stay where they were. |
| Only bones remain before issue | No new actor. |

The default delay is 12 game days. Warning and spacing use real time, with defaults of 180 and 1,800 seconds, and at most two walking Hollows per office. The warning needs an able, embodied primary player in the room. A restart starts the warning afresh. Stored, protected, transported and reserved remains cannot rise as a Hollow. The physical checks exclude peaceful rooms, temporary rooms, excluded sites, route coordinates and other zones. A quiet covered burial can become exposed again if someone reopens it before skeletonisation.

Every issued actor has a fresh NPC identity. The service copies physical descriptions and distinguishing marks, leaving the original account, inventory, membership, authority and estate untouched. A Returned retains skills subject to configured minimums. A Hollow receives the configured skills. It borrows the single physical body until defeated, then restores the original remains at its fall. Neither creates a second funeral. Each durable receipt names the precise NPC, so resuming an interrupted appearance cannot create another. Restoration of the original character withdraws their return and places the funeral under review.

Use `arrivals` to inspect the outstanding cases, warnings and issued NPCs. Suspending returns stops new appearances while preserving records and existing actors. The mortuary's separate `pause` action controls collection crews.

## Court and probate

Configure the court as described in the [justice builder guide](../Builder%20Guides/Justice_System_Builder_Guide.md). Choose a separate locked exhibit store, a hearing room, an office, a law, protected classes, eligible gaming equipment, restricted tags, a notice period and a treasury account. Use the [court custody rules](Law_System_Runtime.md#civil-custody-and-forfeiture) for attachment, title disputes and forfeiture. Permission to collect evidence never confers permission to sell it.

If a prisoner dies, reconcile the remand bundle separately from individual exhibits. A pending return to the deceased prevents distribution of the residue. A clerk uses `court collect <receipt>` after the court orders release to send the article directly to the open estate. The receiving inventory and the court receipt identify the same item. A judge's return to a living victim follows the ordinary counter collection process.

The existing auction house handles bidding, escrow, delivery and refunds. Use `auctions`, `auction preview 1` and `auction bid 1 <amount>`. A keyword filter preserves the displayed lot numbers. Use `auction claim` for purchases and `auction refund` for returned bids. The public lot identifies its seller category without revealing private case information. A new objection can withdraw a civic lot and create a bidder refund. A failed payment remains payable to its original recipient. Reconcile payment, pickup and the court receipt separately. The house returns unsold civic and probate items to their respective custodians for review.

## Storage and verification

`CivilServiceRecords` stores each policy and record by economic zone, kind and key. Updates check the previous revision. The game keeps the existing estate, crime, auction, item and craft identities. A locked room provides a physical barrier. A custody seal also protects the item and its contents from ordinary manipulation, even if someone has the key.

Rehearse with a disposable world. Report a body twice, restart during a collection, release it without distributing its effects, and verify that the receipt still refers to the same body. Force a receipt conflict during hand-in or consignment and check the original item, clothing, seals and bid balance before retrying. Test one independent private or lender auction alongside the new institutional sellers.
