# Estate Probate and Item Ownership

## Scope

This document describes the current runtime behaviour for estate probate, item ownership, and the connected command surface that was added to the economy subsystem.

The implementation is intentionally zone-local. A deceased character may generate multiple estates, with one estate per economic zone that contains relevant assets.

## Optional human probate policy

An economic zone may opt into a race-based probate policy. Configure a probate
office and enable estates on the economic zone first. Administrators can then
use `estate policy <zone> create <race>`. The selected race includes its
descendants. The policy applies to primary player and non-player characters
and creates a case even when they leave no assets. Guest and secondary
instances are excluded.

The economic zone for the room takes precedence. Use
`estate policy <zone> add <physical-zone>` to include otherwise unassigned
rooms in a physical zone. This fallback assigns personal effects to probate
without granting the economic zone any policing authority. Use `remove` to
remove a physical zone, `human` to change the race, `clan` to select a
fallback inheritor or `none` to use the controlling clan, and `show` to
inspect the policy. `delete` is available after all cases have closed.
The economic zone retains its existing discovery and claim timing settings,
office locations and auction house configuration.

Every case is linked to its final death and, when present, the particular
corpse. Repeated intake reuses the case, including after finalisation. A
revival holds outstanding cases. An authorised manager can release a hold
only after confirming the same death, using `estate releasehold <id> <reason>`.
The original death must still match the corpse. The hold cancels active listings
and refunds the leading bid. Where cancellation cannot complete, the hold
also blocks settlement.

An independent administrator who verifies that the character is alive can
use `estate reconcile <id> <reason>`. An uncomplicated case closes without
distribution. The ruling restores items still titled to the estate and
enables their owners to collect the sealed effects. It never releases the
old body. Pending claims, loans, executed sales or payments, and land
already conveyed to the estate require separate review. A settled estate
keeps its previous awards. Different economic zones retain title to their
own assets.

Civil intake records the inventory and debts in one transaction. An interrupted
older intake remains ineligible for claims, sale and settlement. A manager
reconciles the recorded inventory with `estate declare` and `estate exclude`,
then uses `estate recover <estate> <reason>` to attest to the reconciliation.
Recovery checks existing debt references before adding missing claims and
records the officer, reason and time. It does not search private homes or
shops for belongings. A recovered case receives a fresh claim period if the
previous one had already closed.

## Review and settlement

Public lists and public case summaries use the safe identification supplied
by the civil service. Detailed property, accounts, heirs and other claims
are available to authorised managers. Living wills remain private to their
owner and administrators. Claimants can see their own claim status and receive
private journal notices, including when offline.

An unassessed claim prevents settlement after the claim period ends. A
manager must approve or reject it with a reason. An interested officer must
leave the ruling to another authorised officer. A recorded valuation is
available through `estate value <estate> <asset> <amount> <reason>`.
`estate declare <estate> <item-id> <reason>` records a verified additional
item without moving it. `estate exclude <estate> <asset> <reason>` removes
an incorrectly recorded asset without changing its physical ownership.
`estate setheir <estate> <character|clan> <who> <reason>` records a
replacement when the nominated heir cannot receive the residue. Rulings are
retained with their author and time.

Estate items must be in the matching receipted civic custody before sale or
transfer. The service never extracts goods from another person's inventory
or a remote container. A keeper can accept effects through the mortuary or
the private funeral receipt process. The inventory includes nested items
individually and excludes registered third-party property and court exhibits.
Unassigned assets pass in kind to the nominated heir or the configured
fallback clan. A bequest that still matches the estate is honoured in kind.

For claims requiring cash, probate uses available bank balances first, then
lists one eligible asset at a time as needed. Secured loan collateral retains
its priority. Containers must be empty before listing so their contents
cannot be sold with them accidentally. Partial property shares stay in kind.
An auction rechecks the estate's current eligibility before settlement.
A newly disputed or protected asset is withdrawn with bidder refunds and
returns to estate custody for review. An approved specific award remains
protected from sale.

An unpriced or unsold item is never automatically listed at zero. If a
shortfall remains after eligible sales, a manager can record
`estate resolve <estate> <reason>` to accept it. A failed or unsold lot
returns to custody for review or a deliberate relisting. A held or unresolved
case cannot be finalised.

The original game-wide NPC eligibility prog and the workflow below remain
available for zones without a human probate policy.

## Probate Lifecycle

- At death, a zone with probate enabled can open an estate for captured assets, an outstanding loan claim, a released pledge or a recovery surplus.
- Player characters are always eligible to create estates when assets are captured, but guests never do.
- Outside civil eligibility, NPCs only create estates when the game-wide `NpcEstateProg` static configuration resolves to a valid boolean prog and that prog returns true for the NPC. Invalid or missing configuration falls back to the stock `AlwaysFalse` behavior.
- A separate estate is created for each economic zone that receives captured assets.
- The default workflow reuses an open case for the same character in a zone. A civil office matches the death itself. A later death after revival receives a separate case.
- An eligible borrower's lender can register a claim in the loan's zone even when the character has no other assets there. The contract records the estate and claim IDs. The debt freezes at death. Probate accounts for the pledged asset's realised proceeds before distributing the remaining estate.
- An outstanding pawn ticket brings the original item from lender custody into the estate as the target of that claim. After sale, collateral proceeds pay the lender up to the debt. A recourse shortfall competes with other claims against the general estate. A non-recourse shortfall is written off. Final distribution waits for deferred auction payments to clear.
- Living characters may also create an `EstateWill` in advance with `estate create`, which captures the current asset snapshot for that zone and can hold pre-approved bequests.
- Estates begin in `Undiscovered`.
- After the owning economic zone's `EstateDefaultDiscoverTime` expires, the estate moves to `ClaimPhase`.
- Administrators or authorised zone managers can move an `Undiscovered` estate directly into `ClaimPhase` with `estate open <id>`.
- Morgue intake opens probate immediately rather than waiting for the discovery timer, but only when an estate actually exists for the deceased in that zone.

Morgue intake prevalidates the corpse's original body and owner. If either reference is
unresolved, or the exact corpse body differs from the owner's current body, it returns
refusal before estate processing or custody mutations. Corpse
recovery preserves the assigned report and does not emit a success emote for that refusal;
a resolved intake can complete successfully even when it has no estate.
- For zones without a human probate policy, after the owning economic zone's `EstateClaimPeriodLength` expires:
  - estates with no approved claims finalise directly;
  - estates with approved claims only move to `Liquidating` if at least one approved claim actually requires liquidation.
- Administrators and authorised zone managers can move an estate into `Liquidating` manually with `estate liquidate <id>`.
- Liquidating estates do not finalise until their estate auction lots have completed and there are no active or unclaimed liquidation lots remaining.
- Sold-but-unclaimed estate item lots do not block estate finalisation once the sale has completed and proceeds have been recorded.
- Economic zones now persist both timing values and evaluate estate status progression during their normal calendar day update hook.

## Captured Assets

The current death capture pass collects the following into the relevant zone estate:

- Properties owned by the deceased in that economic zone, including partial ownership shares.
- Bank accounts owned by the deceased whose bank belongs to that economic zone.
- Items on the deceased body when the death occurs in a zone that can be resolved.

Item capture follows conservative ownership rules:

- If an item already has a registered owner and that owner is not the deceased, it is excluded from the estate.
- If an item has no registered owner and is on the deceased, it is added as a presumed-ownership estate asset.
- If an item is known to be owned by the deceased, it is added as a normal estate asset.

Assumed estate values are now derived per asset type:

- properties use the active listed sale reserve price when they are currently for sale, otherwise their last sold price, and estate asset value is scaled by the deceased's ownership share;
- bank accounts use their current balance;
- items use a three-step fallback:
  - the prototype's inherent value when it is set;
  - the average sale price for matching merchandise in shops in the same economic zone;
  - the average sale price for matching vending-machine selections in the same economic zone;
- if no item value can be derived, it still falls back to zero.

### Household wages

An approved wage group requires estates in its zone. Death freezes the original NPC's account and stops new household accrual. A balance or a claim can establish an estate on its own. The claim stays with the original native payroll until recovered. Finalisation draws actual funds once into the normal creditor and residue calculation. Recovered pay is free of further household spending. Later payments follow the recorded beneficiary only when the estate and creditor status permit it.

A held late payment stays on the deceased's statement. After independently resolving the creditor position, a senior administrator can use `wagegroup <id> probate <npc> confirm <reason>` to release those funds to the recorded eligible recipient. This command cannot choose a new heir. Use the civil office's revival procedure where a civil case exists. With ordinary probate, `wagegroup <id> revival <npc> confirm <reason>` can clear a safe case for the original living autonomous NPC. An unresolved transfer, claim or liquidation needs separate attention. A successor or copy receives no mandate.

## Claims

Claims are now first-class persistent records attached to estates.

Each claim records:

- claimant as a generic framework item reference;
- optional target asset reference;
- amount;
- reason;
- secured flag;
- assessment status and optional status reason;
- claim date.

System-generated secured claims are currently created for:

- negative bank account positions and accrued account fees;
- outstanding line-of-credit balances.

Player claims are submitted with the `estate claim` command during the claim phase. Claims can then be approved or rejected by administrators or members of the economic zone's controlling clan who hold the `CanManageEstates` privilege.

For an item whose estate asset ID is private or unknown, a claimant can use
`estate claim <id> evidence <description>` to describe the item and supporting
evidence. The public case summary does not reveal the inventory or balances.
A manager can verify and declare an omitted asset, then use
`estate linkclaim <estate> <claim> <asset> <reason>` to link the evidence to a
new targeted claim. The claimant receives a private notice. The linked claim
requires a separate reasoned approval or rejection. Evidence alone cannot be
approved as a cash claim.

Claims may now either be generic cash claims or targeted asset claims:

- targeted claims store a direct reference to an individual estate property, bank account, or game item;
- targeted claim amounts default to the asset's current assumed value;
- only one approved targeted claim may exist for a given asset at a time;
- targeted claims whose asset has already been transferred, liquidated, or otherwise disappeared can no longer be approved.
- pre-approved bequests created on an `EstateWill` are stored as already-approved targeted claims and are revalidated against the captured asset set when the character dies.
  Bequests for assets absent at death are rejected with a recorded reason.
  Valid beneficiaries receive a private journal notice when the case opens.

## Finalisation

The current finalisation flow behaves as follows:

- If there are no approved claims, estate assets are transferred in kind to the nominated heir.
- If no heir is nominated, the controlling clan of the economic zone is used as the fallback inheritor.
- If there are approved claims that require liquidation, the estate enters `Liquidating`.
- Approved targeted non-secured claims can now be satisfied by transferring the claimed asset in kind instead of forcing liquidation of the whole estate.
- Positive bank balances are withdrawn immediately into the estate liquidation pool and the underlying bank accounts are closed.
- Non-cash assets are listed on the economic zone's configured probate auction house when they are actually eligible for liquidation.
- Administrators and controlling-clan members with `CanManageEstates` can manually list or relist liquidation assets with custom reserve and buyout prices.
- Partial ownership shares in properties are never liquidated by the estate. They always pass in kind to the inheritor or approved targeted claimant.
- If an auction lot sells:
  - sold item lots transfer item ownership to the winning bidder when claimed;
  - sold property lots transfer the auctioned ownership share immediately through a direct ownership-transfer path that does not require a property sale order;
  - sale proceeds are routed automatically into the estate liquidation pool.
- If an auction lot fails to sell, the asset remains with the estate and is eligible for manual relisting or in-kind transfer when liquidation closes.
- When liquidation closes, the estate computes available distributable cash from liquidated assets.
- Approved claims are paid in secured-first order up to the available distributable cash.
- Secured bank-account claims are settled against the underlying bank account debt rather than being routed to generic zone revenue.
- Approved targeted claims that are paid during liquidation are capped to the value realised for the targeted asset where possible.
- Any residual amount is routed to the inheritor where a suitable bank account exists, otherwise character recipients receive a persisted estate payout that can be collected later at the probate office, and only non-character fallbacks reach economic-zone revenue.
- Assets that have not been liquidated are still transferred in kind at finalisation.

## Item Ownership

Game items now have durable generic ownership references.

Supported owners currently include:

- characters;
- clans;
- shops;
- properties;
- auction houses, banks, combat arenas, stables, hotels, and hospitals;
- estates.

Ownership is stamped automatically in these known flows:

- shop purchases set the buyer as the owner;
- selling items to a shop sets the shop as the owner;
- claiming auction items now sets ownership to the winning bidder, or back to the seller if the item was unsold;
- estate transfers set the inheritor as the owner for transferred items.
- foraging, personal crafting, project/agriculture output, magic creation, and outfit-template materialisation set the acquiring character;
- employment purchases, crafts, salvage, and physical cash floats set the commissioning employment host;
- morphs, destruction replacements, stack splits, and commodity splits retain the source ownership reference.

Differently owned stacks, commodities, and currency piles do not merge. This deliberately favours durable title over reducing the number of physical piles.

Ownership inspection is privacy-aware for ordinary players:

- administrators can still see exact owners;
- players can see themselves and clan owners explicitly;
- other character or system owners are intentionally obscured as `someone`.

## Command Surface

### `heir`

Players can manage their nominated heir:

- `heir`
- `heir <character>`
- `heir clan <clan>`
- `heir clear`

Additional runtime notes:

- `heir` with no further arguments reports the currently nominated heir, if any;
- character heirs and character bequest recipients must be nominated through normal present-room targeting, with administrators able to use global lookup;
- clan heirs still use normal clan lookup.

### `ownership`

Players and staff can inspect and manage item ownership:

- `ownership` or `own` shows visible items on the character and in the room, including visible nested contents, and respects closed opaque container visibility rules
- `ownership show <item>`
- `ownership claim <item>` for currently unowned items only
- `ownership claim deep [<possessed item>]` claims all possessed items, or one possessed item, plus contained items recursively when they are currently unowned
- `ownership clan <clan> <item>` for clan-managed public property
- `ownership host <host-type> <host> <item>` for a possessed item and a host managed by the actor
- `ownership property <property> <item>` for a possessed item and a property controlled by the actor
- `ownership clear <item>` admin only
- `ownership set character <character> <item>` admin only
- `ownership set clan <clan> <item>` admin only
- `ownership set property <property> <item>` admin only
- `ownership set host <host-type> <host> <item>` admin only

When ordinary players inspect a specific item or list ownership, exact owners are only shown for themselves and clans they can identify; other owners are reported generically as `someone` unless the viewer is an administrator.

### `estate`

Probate interaction is provided through:

- `estate list`
- `estate show <id>`
- `estate create`
- `estate bequeath <estate> <asset> <character|clan> <who> [<reason>]`
- `estate revoke <estate> <claim>`
- `estate payout [<estate>]`
- `estate claim <id> <amount> <reason>`
- `estate claim <id> asset <asset> <reason>`
- `estate claim <id> evidence <description>`
- `estate linkclaim <estate> <claim> <asset> <reason>`
- `estate recover <estate> <reason>`
- `estate approve <estate> <claim> [reason]`
- `estate reject <estate> <claim> <reason>`
- `estate listasset <estate> <asset> [<reserve>] [<buyout>]`
- `estate relist <estate> <asset> [<reserve>] [<buyout>]`
- `estate open <id>`
- `estate liquidate <id>`
- `estate finalise <id>`

`estate show` now also surfaces liquidation progress, active liquidation lots, unclaimed liquidation lots, completed liquidation results, and a visible error if the economic zone has no probate auction house configured.

`estate create` creates or refreshes a living will for the current probate zone. `estate bequeath` and `estate revoke` manage pre-approved targeted claims on those will estates. `estate payout` collects persisted character cash payouts that could not be delivered directly into a bank account.

All non-admin player use of the `estate` command now requires standing in a probate office configured on the relevant economic zone. LOOK output in those cells includes a reminder that the `ESTATE` command is available there. Administrators and estate managers remain exempt from the location restriction.

## Economic Zone Configuration

Economic zones now persist and expose probate timings through builder commands:

- `estates`
- `probate`
- `morgueoffice <here|none>`
- `morguestorage <here|none>`
- `estatediscovery <time>`
- `estateclaimperiod <time>`
- `estateauctionhouse <which>|none`

`estates` toggles whether the zone creates new estates at all. When disabled, deaths in the zone do not open new probate cases unless an existing open estate is already being reused.

Those values are shown in the economic zone's `show` output and are saved with the zone.

## Morgues and Corpse Recovery

Economic zones can now define both:

- a morgue office cell for player interaction;
- a morgue storage cell for corpse and belongings custody.

Players report bodies with `report body <corpse>`. See [civil mortuary and court custody](Civil_Mortuary_and_Court_Custody.md) for civilian collection, reporting, hand-in and the release of effects.

Under the default policy the legal authority creates a recovery job and dispatches a patrol when resources are available. The enforcer announces the pickup using the configured emote and moves the body into the economic zone's morgue storage room. The patrol then ends. If the deceased has an estate in this zone, the service packs the belongings separately and opens probate immediately. Otherwise the belongings stay on the body.

The default morgue office accepts these commands.

- `morgue list`
- `morgue claim corpse <which>`
- `morgue claim item <which>`

The default office releases a body to an administrator, estate manager or direct inheritor. A character can claim items already marked as theirs. A configured civil office uses its funeral representatives, holds and separate collection permissions instead.

## Persistence

The following persistence changes back the feature:

- `GameItem` now stores a generic owner reference.
- `BankAccount` now stores a generic framework-item owner reference alongside legacy owner columns.
- `Character` now stores a generic estate heir reference.
- `EconomicZone` now stores estate discovery and claim timing values, probate office cells, morgue office/storage cells, and a default probate auction house reference.
- `EconomicZone` now also stores whether estates are enabled for the zone.
- `EstateAsset` now also stores an ownership-share value for share-based property inheritance and valuation.
- New tables/models exist for `Estate`, `EstateAsset`, `EstateClaim`, and `EstatePayout`.
- New tables/models exist for corpse-recovery jobs and probate office locations.
- The migration backfills generic bank-account ownership from legacy character, clan, and shop owner columns.
- A new game-wide `NpcEstateProg` static configuration governs whether NPCs produce estates at all.

## Auction Integration

Auction integration is now estate-aware:

- auction lots can represent either items or properties;
- auction seller identity and payout targets are generic framework-item references rather than character-only references;
- seller proceeds that cannot be paid immediately are persisted as owed balances and retried automatically by the auction house;
- auction XML persists both the new generic seller/asset metadata and legacy item/character attributes for compatibility with existing saved definitions;
- standard auction-house player commands can now preview, bid on, buy out, and cancel property lots using the same lot-selection flow as item lots;
- player-listed property auction lots now represent the seller's current ownership share rather than implying sole control of the property;
- estate liquidation uses the economic zone's probate auction house for automatic liquidation listings, but only for full-property estate holdings;
- ordinary fixed-price property sales still continue to use `PropertySaleOrder` rather than the auction-house subsystem.

## Property Key Reclaiming

Property key reclamation now detaches returned key items from any prior inventory, container, or room location before they are handed back to the claimant or grouped into a bundle. This prevents stale containment references from surviving across saves and triggering duplicate-item protection on reload.
