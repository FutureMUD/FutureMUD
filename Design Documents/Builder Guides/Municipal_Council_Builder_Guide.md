---
slug: municipal-council
category: Economy
summary: Configure council seats, elect a chair and let citizens seek appointments while permanent officers keep the town running.
---

# Municipal council and appointments

The optional council charter adds a public roll, co-option, petitions for offices, recorded motions and a route to an elected chair. It uses existing clans, appointments, ranks and elections. Municipal administration continues through designated NPC officers while seats and applications are open to players.

## Configuration

Attach a `Council` object to the municipality. IDs refer to existing native objects. The example uses illustrative IDs and omits the other local roles. The four continuing NPCs are ordered deputy, notary, artisan and merchant. The rotating list contains the eight replaceable incumbents in the order they may yield. Keep these lists disjoint and configure the native seat capacity and rank requirements to match the charter.

```json
{
  "Council": {
    "SeatCapacity": 12,
    "OrdinaryQuorum": 4,
    "ExtraordinaryThreshold": 8,
    "SeatServiceDays": 2,
    "DecisionDays": 4,
    "ApplicationExpiryDays": 30,
    "WarningDays": 7,
    "CommissionIdleDays": 14,
    "SeatIdleDays": 28,
    "SeatId": 701,
    "ChairId": 679,
    "DeputyId": 680,
    "NotaryId": 681,
    "CivicRankId": 560,
    "CouncillorRankId": 561,
    "LegalAuthorityId": 1,
    "CitizenClassId": 3,
    "ContinuingNpcIds": [101, 102, 103, 104],
    "RotatingNpcIds": [105, 106, 107, 108, 109, 110, 111, 112],
    "Roles": {
      "market-warden": {
        "ClanId": 98,
        "AppointmentId": 703,
        "RankId": 560,
        "AppointerId": 679,
        "FallbackAppointmentId": 680,
        "AppointerStaffKey": "Camerlengo",
        "FallbackStaffKey": "Deputy",
        "DeskId": 247,
        "Capacity": 1,
        "PcCapacity": 1,
        "Qualification": "inspection",
        "RequiredDays": 2,
        "AdditionalQualification": "",
        "AdditionalDays": 0,
        "Reserved": false,
        "RequiresCouncilVote": false
      }
    }
  }
}
```

Configure `CouncilRoomIds`, the public `DeskId`, the local role desks, `StaffIds` and `RetainerIds` on the municipality. Staff keys refer to designated NPC identities, whose duties depend on their physical presence at the configured station. Set native appointment limits, ranks, privileges, election rules and external commissions before enabling the charter. A role marked `Reserved` cannot be claimed by a player. A role marked `RequiresCouncilVote` is commissioned through a council motion. Other roles use the named appointer, with the fallback permitted after the decision period. An applicant must be present to accept an office.

The role keys are `market-warden`, `provisioner`, `master-of-works`, `secretary`, `messenger`, `receiver`, `deputy-podesta`, `bailiff`, `privy-councillor` and `militia-captain`. Qualification strings used by the municipal exercises include `inspection`, `provision`, `works`, `scribe`, `delivery`, `receipts`, `court-practice`, `watch-drill` and `advice`. Required days count distinct game days of the named activity. Configure the deputy judge with two days of `court-practice` and one `judgment` exercise, and bailiffs with `watch-drill` plus `handover`. The messenger requires `delivery`. Additional qualifications are optional for other roles.

See [Running a municipal authority](../Builder%20Guides/Municipal_Authority_Builder_Guide.md) for the public counters, watch, filing and startup checks.

## Using the roll

At the public desk, use `municipal council status` to see seats, openings, applications and motions. The following commands work at the desk or an appropriate configured office desk.

- `municipal council apply seat` petitions for co-option. A citizen needs two days of public service by default, or sponsorship from a seated councillor. Use `municipal council sponsor <application>` to sponsor another candidate.
- `municipal council apply <office>` files for a commission. The appointer uses `municipal council appoint <application> <reason>` or `municipal council refuse <application> <reason>`. A designated NPC appointer can decide after the published period, in filing order.
- `municipal council result <application>` privately shows your decision. An offer lasts four game days by default. Accept at the appropriate desk with `municipal council accept <application>`. Rights and pay start only on acceptance. Qualification, authority, capacity and funding are checked again.
- `municipal council review application <number> <reason>` requests one review of a refusal. An officer who made the original refusal cannot decide its review. Seat reviews return to the co-option ballot.
- `municipal council withdraw <application>` withdraws a pending request or outstanding offer. `municipal council resign <office>` relinquishes a commission. Use `seat` or `chair` to resign those positions where permitted.
- `municipal council review roll <finding>` records a seated councillor's daily review of the roll.

Co-option takes four game days by default. The motion names an eligible incumbent to yield, where a replacement is needed. The outgoing councillor abstains. A successful motion offers the seat to the named candidate, who must accept in person before the incumbent yields. A candidate and the chair are protected from displacement. Continuing NPC seats remain reserved. An available NPC reserve can be co-opted again after a vacancy. The chair is chosen through the native secret election. NPCs nominate a caretaker and vote when there is no player candidate. When a player stands, NPCs abstain.

## Motions and mandates

A seated councillor may file `municipal council motion priority market|provision|works`. Ordinary motions need four participants, including abstentions, and more yes than no by default. Use `municipal council vote <motion> yes|no|abstain` before the deadline. A tie or insufficient quorum leaves the prior priority in place. NPCs abstain on discretionary ordinary motions.

A commission requiring a vote uses `municipal council motion captain <application>`. Financial motions use `motion levy <targetClanId>:<wholeBaseUnits>`, `motion reserve <sourceClanId>:<targetClanId>:<wholeBaseUnits>` or `motion budget <sourceCategory>:<targetCategory>:<wholeBaseUnits>`. The first two require an extraordinary majority of eight affirmative votes by default. Budget is an ordinary motion. Use the purchase lines for these transfers. The errand line is reserved for runners. A passed financial motion authorises the exact reference once, subject to the finance checks at execution. An appointed NPC custodian on duty can execute all three kinds of financial motion automatically until the next payday. A priority is advisory and does not authorise spending.

Staff may record a public endorsement on an open extraordinary motion with `municipal council endorse <motion> <public reference>`. The endorsement is recorded with the staff identity and game time. NPC support for an extraordinary motion depends on that endorsement. This mechanism does not record or replace any separate story decision.

After eight approvals under the default threshold, the current seated chair signs with `municipal council commission <motion>` at the council desk. The NPC chair may sign under the same mandate. Replacing a captain retains the previous appointee until the successor accepts. The service rechecks the chair and the outgoing appointment. A change requires a new warrant.

A deputy judge may vote as a seated councillor. Nomination for the executive chair requires relinquishing the judicial commission. A sponsored applicant must still qualify when the seat is offered and accepted. Loss of the only qualifying sponsorship closes the failed application and releases the queue.

## Continuity and safeguards

The charter records applications, votes, reviews and commissions persistently. A player commission runs for up to three calendar months, subject to funded pay and inactivity rules. Earned pay remains collectible after departure. A term with relevant service can be offered again if funding permits. A council-voted commission requires a fresh vote. The private reminder appears at the roll after seven running days without relevant service, a commission can lapse after fourteen, and a seat receives a recorded review after twenty-eight. A seat holder may resume relevant service before the vote closes. The automatic review leaves that day’s roll filing available to the holder. A chair, deputy, notary or active candidate is protected from seat removal through the inactivity rule.

Use `municipal council leave <office> <days> <reason>` to request private leave for up to fourteen running days. The authorised officer can inspect it with `leave-review <number>` and decide with `leave-decide <number> approve` or `leave-decide <number> refuse <reason>`. The holder can use `leave-end <number>` to return early. Approved leave pauses the inactivity clock for the recorded interval and routes duties to cover. A running day is 24 hours of server uptime. Office death closes the tracked commission before estate processing.

The public procedure controls managed clan appointments. Generic clan appointment, dismissal, recall and resignation commands cannot bypass it. Native chair elections remain responsible for nomination, secret voting and installation. A vacancy does not confer the chair's powers on an unappointed player. Existing designated NPCs and fallback officers continue their authorised duties.
