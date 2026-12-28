---
slug: municipal-authority
category: Economy
summary: Set up the charter, staff the counters and verify that the municipality can handle reports, court business and payments when players are away.
---

# Running a municipal authority

A municipality combines existing clans, a legal authority, an economic zone and staffed counters. The council can replace its rotating members and make spending decisions. The permanent staff keep receiving reports, hearing cases, paying debts and fulfilling public orders when no players attend.

## Before commissioning

Use a disposable world with the same calendar, rooms, accounts, laws and officer identities. Inventory the current holders, pending elections, paygrades, legal classes and external controls first. A charter uses stable IDs. Changing a clan name or a room description does not move an office.

The setup surface is a world data package. The engine loads a JSON definition from a `CivilServiceRecords` row with the owning `EconomicZoneId`, kind `Municipality` and the decimal zone ID as `RecordKey`. The commands below operate that charter. They do not create it. An unconfigured world continues to use its existing systems. The service owns its runtime records, including time, commissions, files, reservations and key serials. Keep them when updating a charter.

| Section | Configure and check |
| --- | --- |
| Location | `ZoneId`, `PhysicalZoneId` and `CurrencyId` must agree with the playable area and financial calendar. Set `DeskId`, `CouncilRoomIds`, `PublicName`, `Directions`, `Opens` and `Closes`. Place board items for `BoardId` at each of the `BoardRooms`. |
| Permanent staff | Map each station key in `StaffIds` to one actual NPC and in `Stations` to the expected room. Add local `Substitutes` and `PublicClerks`. Set the named clerk, cashier and runner. A replacement needs the same accessible station. `RetainerIds` controls in-kind support. Exclude private staff and ordinary employees. |
| Succession | Each `Successors` rule identifies a template, sponsors and the rank, appointments, duty variable and hooks the replacement needs. Name only roles that the standing commission can replace. Test the death of a subordinate. A new officer has a new identity. Reserve exceptional succession for staff. |
| Governance | Set the three institutional clan IDs and the `Council` policy. Confirm the native chair election, eligible rank, seat cap and external appointment controls. See [council and appointments](Municipal_Council_Builder_Guide.md). |
| Funds | Supply three compatible accounts, protected balances, a single grant, rates, ceilings, period and settlement officers. Budget for every eligible player slot and the full order and errand allowances. See [municipal finance](../Economy/Municipal_Finance_Runtime.md). |
| Court | Configure `Justice`, the native court, remand, belongings and release rooms, custody kit, legal classes, supported evidence and duty officers. Leave native automatic conviction disabled. See [hearings and custody](../Economy/Law_System_Runtime.md#municipal-hearings-and-custody). |
| Watch | Set `AuthorityId`, `IntakeId`, `ChiefAppointmentId`, `AppointmentId`, `OfficerKeys`, `Routes`, `PatrolSize` and `ShiftSeconds`. Each group in `Coverage` needs an available officer. Keep active players outside the minimum roster. |
| Keys | Each entry in `Keys` gives the issuer's station, box, original key, prototype, locks, eligible appointments and loan seconds. Allocate a distinct serial for each issue. Verify that a returned or lost key no longer opens any affected lock after replacement. |

Check that the route from each counter to its destination is usable by its intended visitors. Rehearse with doors closed, without literacy, during a change of watch and with a relief officer. Publish business hours on the civil clock. The actual light conditions determine which patrol circuit is active.

## Public service

Use `municipal` for directions. At a counter, `municipal read` asks the clerk for an oral reading. `municipal notices` consults the board. `municipal posts` includes qualifications, progress and office terms. Review membership, citizenship and influence implications before accepting a commission.

* Pair the questions and accepted answers in each `Exercises` entry and station its examiner. Use `municipal practice <exercise>`, then repeat the command with the answer. A day of practice counts toward the named qualification. It cannot by itself renew a commission.
* Configure `ErrandStops`, `ErrandAmount` and `ErrandLimit`. The cashier gives a duplicate with `municipal work take`. Get the destination clerk to sign with `municipal work sign`. Return to the cashier for `municipal work finish`, then use `municipal finance claim`. A volunteer run needs `municipal work take volunteer` at the outset.
* For each of the market, provision and works `Lines`, bind the commissioning appointment, buyer, inspector, destination and permissible offers. Each offer needs a shop, merchandise, actual item prototype, price ceiling and purpose. Provide more than one feasible choice. The responsible officer uses `municipal work order <line> <offer>` at the inspection desk and can select a worker with `municipal work award <line> <worker>`. A worker can use `municipal work claim <line>` and `municipal work deliver <line> <held item>`. The receiver takes actual goods. The holder can relinquish the delivery with `municipal work release <line>`. The runner seeks compliant stock when the public window expires. Insufficient stock or funds leave an outstanding need.
* Link each `Duties` entry to its appointment and receiving clerk. `municipal duty petition <matter>` opens a numbered request, and `municipal duty files` shows the caller's accessible papers. The copyist, secretary, messenger and adviser can record their respective steps with `copy`, `audience`, `serve` and `advice` under `municipal duty`. The duty staff resume an unattended file. An audience records consideration of a petition. Spending or a new appointment requires its own authority.
* The receiver can certify collected dues with `municipal duty receipt`. An eligible warden can inspect one unconflicted market offer per game day with `municipal duty inspect <offer>`. This checks available goods and price. It does not decide guilt.

## Watch and custody

At the intake office use `municipal watch status`. An administrator can use `municipal watch on` and `municipal watch off` there. To connect an existing local command, call `municipalwatch(character, action)` with `on`, `off` or `status`. The function checks the administrator, current state and location and returns a boolean. Forced commands retain their normal temporary mortal permissions. Standing down lets active custody handovers finish.

A bailiff uses `municipal watch inspect <report>` at the Chief's intake desk. A commissioned militia captain uses `municipal watch muster <report>` with the communal deputy. The receiver records the duty roll and a signed return once per game day. Filing a return confers no authority to switch patrols. Actual delivery of a prisoner counts only after successful native remand. A supervised handover by a non-officer can fulfil the handover qualification.

To borrow a controlled key, use `municipal key <name>` at its station. Repeat the command there holding the key to return it. A lost or expired loan can require rekeying. Preserve the register and the protected originals.

## Acceptance checks

1. Rehearse commissioning and a second load. Confirm one opening transfer, no new members on restart, a single vote per seated member, and no separate cash pay for supported retainers.
2. Run an empty election and a contested one. Test loss of sponsorship and a chair candidate who holds a judicial commission. Exercise the player qualification, offer, acceptance, leave, resignation and later collection paths.
3. Reconcile real revenue, bounded virtual receipts, the till, deliveries and escrow separately. Simulate a shortfall with outstanding employee claims. A second withdrawal must fail.
4. Walk both beats with native time-of-day routing. Test a summons, remand, a third-party deposit, counsel absence, a disconnected defendant, review, a stayed sale and a final disposition. Check the returned effects and the deposit account.
5. Stop and restart during a vote, a file transfer and a discharge. Measure running timers in server uptime. Elections, sentence dates, evidence windows and pay periods use the game calendar.
