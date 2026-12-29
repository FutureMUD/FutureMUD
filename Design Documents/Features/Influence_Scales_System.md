# Influence scales

An influence scale is an optional, builder-defined number for a character identity, with independent values for places. One world can run a guild reputation, a temperament and a religious scale at the same time. The engine knows about consequences, time and work. The [Sanctity template](../../FutureMUDLibrary/RPG/Influences/Templates/sanctity.json) supplies the moral interpretation.

Use the [builder guide](../Builder%20Guides/Influence_Scales_Builder_Guide.md) to set up a world. The [Damnatio Memoriae commissioning notes](Sanctity_in_Damnatio_Memoriae.md) give the intended settings, recovery routes and play checks. No game receives a scale, site assignment or injury rule by installing the migration alone.

## One reading with several sources

A scout, a watchman and a murderer can look equally afflicted at −45. After 36 minutes on +100 ground, all three read −15. After 54 minutes the scout is clear, a recent killing still weighs on the watchman, and the murderer's bloodguilt remains in full. The distinction is in the source of the change.

| Component | Owner and calculation | What can change it |
| --- | --- | --- |
| Earned | Identity and scale. Initial value or profile default. | One lasting award or loss, bounded by the profile and optional directional limit for that cause. An award with a +40 limit leaves an existing +65 alone. |
| Contributions | Signed amount for each active incident. Sum each configured group, clamp the subtotal, then add ungrouped amounts. | An initial finding, a stronger finding about the same incident, expiry, an authorised transition or a correction. Opposing entries retain their separate histories. |
| Standing | Clamp earned plus contributions to the profile's interval. | Recomputed on demand. |
| Exposure | Signed displacement. Store points multiplied by ticks per real hour, bounded to one full scale width in either direction. | Elapsed time under a motion rule, a cause routed to exposure or a treatment. |
| Present | Clamp standing plus exposure to the profile's interval. | Recomputed on demand. Determines the current band and reaction to ground. Roles can instead use standing or earned. |

Clipping the displayed result does not discard hidden displacement. One occurrence takes exactly one route. A stage flag can block a role even when the numerical requirement passes. Only committed operations can grant a benefit.

## Authoring and validation

[InfluenceDefinition](../../FutureMUDLibrary/RPG/Influences/InfluenceDefinition.cs) is shared authoring data. [InfluenceEditor](../../FutureMUDLibrary/RPG/Influences/InfluenceEditor.cs) edits a candidate by field and validates the whole result before showing the preview. Templates are independent copies. Installing or editing one never rewrites another. A collection key is a stable identifier, distinct from the displayed label. Keep keys when changing player-facing text.

The validator checks intervals and inclusive endpoints, unique fact assignments, equal-priority motion overlaps, conflict overlaps, non-cyclic automatic expiry, stage references and paths out of role exclusions. Runtime validation additionally verifies native references and active commitments. A definition revision with incompatible saved consequences or a changed step under a claim is refused. A builder must resolve the records or explicitly migrate the stored data. Review room coverage and locked sites before confirmation.

In a configured world, the [world service](../../MudSharpCore/RPG/Influences/InfluenceService.cs) owns state on the game loop. The [shared contract](../../FutureMUDLibrary/RPG/Influences/IInfluenceService.cs) separates reports of completed native actions from queries, presence changes and project operations. The service exposed to gameplay is absent in a world with zero definitions. A paused definition keeps its dependent work identifiable. A scale with missing references or invalid stored state is suspended for review. Its injury switch is off. Unaffected scales remain available.

## Presence and motion

The physical location is an `IRoom`. Use explicit room value or disablement, then a configured zone, then the current terrain, then no binding. Temporary rooms have no ground. Hosted vehicle interiors need an explicit value and cannot be permanent settlement sites. An area edit captures a distinct list of room IDs and revisions. A lock or changed claim can reject the entire edit. A time-limited ward changes effective ground only. Expiry uses UTC even while nobody is there.

1. Settle the previous interval with its original ground, equipment and participants before changing any of them. The owning room and body paths refresh presence. A connection alone does not establish presence. Guest, dead, unembodied and stasis instances are excluded. A synchronous room transfer reuses the identity record and carries its exit cue to the destination. A heartbeat clears unused departure cues and releases clean, absent participants.
2. Resolve a motion target for each applicable body. A target of `Standing` means zero displacement. Other targets use a ground, neutral or fixed value bounded by the rule's limits, less its earned or standing reference. Omit the source interval for a location-independent clock. Rates are points per real hour. A proportional rate is multiplied by the absolute distance from the ground to the scale's neutral.
3. Apply the direction filter. Choose the highest priority, then the largest absolute rate at that priority. Break a tie in favour of the primary body, then the lower body ID. Stop at a stronger source's target if crossing it would immediately reverse the motion. One-way sources can still carry a traveller further in the same direction. A rule at its limit still excludes lower priorities. The optional `Primary` policy restricts motion to the primary presence. A live conflict configured to pause movement takes precedence across the identity. Shared age and exposure advance once for concurrent bodies.
4. Split elapsed time at targets, band boundaries, conflict boundaries, deadlines and protection or ward expiry. Stop at the target. A sleeping or disconnected body which remains active in the world counts. Removal from the world stops embodied clocks. A stage can instead use a UTC deadline. A query projects a copy, without posting a reward or delivering damage.

The queue contains participants with work due. Equilibrium has no recurring per-room job. A heartbeat handles at most 256 due identities and a normal save pass writes at most 128 dirty participants. Active motion checkpoints at intervals of up to 30 seconds under normal load. A busy queue can defer delivery. Elapsed time still drives the calculation. Grace and repeat clocks belong to individual bodies. On a delayed tick at most one pending injury is delivered per exposed body, after rechecking presence, suppression, site, current rule and permission to injure. A graceful checkpoint settles current participants and flushes queued changes. Unexpected process failure may lose ambient time since the last save.

## Authoritative actions

The owner of an action reports an occurrence with the responsible identity and any evidence. A report never selects its own points. [The event handler](../../MudSharpCore/RPG/Influences/InfluenceService.Events.cs) resolves a configured cause, rechecks previous findings and commits a candidate. One higher rank within the same classification family replaces the earlier contribution, even if the lesser mark expired. A disputed death is review evidence. There is no automatic inference of murder, motive or justification.

- See [health](../Health/Health_System_Design.md) for intentional wound provenance and voluntary drink episodes. The same encounter and victim share the injury occurrence. A later killing can upgrade it. Legal charges and hearing outcomes remain independent.
- See [arena betting](../Combat/Combat_Arenas_System.md) for accepted wagers. The bet ID identifies the stake. Rolling windows and episode state are stored on the identity. An observed occurrence stays observed if a later retry arrives with the rule live.
- A manual finding requires senior authority, an incident and a reason. Reuse the original incident for reclassification. Use a separate completion key for an authorised transition from the expected stage. A release retains history. A correction removes the still-active contribution or reverses the amount actually credited to earned value, subject to current bounds. Exposure corrections need an audited adjustment because subsequent travel can have changed it.
- [FutureProg queries](../Core/FutureProg_Execution_Runtime.md#influence-queries) read present state, band, role or ground. Keep dynamic callers uncached. A dialogue can react to eligibility without receiving private incident records or a general write function. Builders remain responsible for what their dialogue reveals.

## Ministries

`CharacterMinistry` and `ItemMinistry` bind an ordinary timed rite to an exact local subject and a case supplied by `IInfluenceMinistryRegistry`. They require a school for grouping, a Boolean character condition for access and a positive duration. The definition excludes scale adjustments, costs, supplies, cooldowns and consent prompts. Unbound ministries can be performed on the authority of the office alone. Once a ministry is bound to a school power, the capability and power govern access. Other school rites keep their normal capability checks.

A world implementing [IInfluenceMinistryRegistry](../../FutureMUDLibrary/RPG/Influences/IInfluenceMinistryRegistry.cs) resolves the case at the start, then checks the same target, case and unique completion key at the final response. The registry owns the outcome. No registry means no listed or usable ministry. An unconscious person can receive it without a treatment offer. A person cannot minister to themselves.

The service captures the actual body links, target, scale revision and case when the action begins. It checks presence and permission again at completion. A replaced body, a death during living ministry or a different occupant in the same grave cannot inherit the action. Only a successful completion writes a receipt. In-progress tickets are transient. The [civil office](../Economy/Civil_Mortuary_and_Court_Custody.md#death-rites-and-returns) owns the living crisis and the final death record.

## Treatment, consent and harm

[The rite service](../../MudSharpCore/RPG/Influences/InfluenceService.Rites.cs) checks knowledge, equipment, role, location, layer, condition, site and supply. The identifiable leader initiates an offer. A second participant has a minute to accept. A self-administered rite that spends liquid also requests confirmation. A departure and return invalidates the original presence. Definition, site and committed participant changes invalidate stale proposals. Recheck eligibility, dosage, cooling periods and current effects on acceptance. Only accepted examination discloses its reading to another participant. A refusal before consent must not give away private exposure or eligibility for amends.

A treatment moves displacement towards zero. A surety requires the full benefit and full standing cost, with enough earned value on the paying side of neutral. A temporary grace cannot fund the payment. A [dose](../../MudSharpCore/RPG/Influences/InfluenceDose.cs) comes from a held, open, persistent ordinary liquid container. For a mixture, withdraw total volume times required active volume divided by available active volume. A dedication requires one exact pure measure. Compare the saved vessel with its original state before committing. A successful transaction publishes the replacement mixture before notifying other systems.

Travel protection takes the strongest reduction in each family, multiplies remaining fractions across families and respects the motion cap. A suppression channel at full strength stops that body's reaction clock. Motion pause is configured independently. Record-only conflicts leave an observation on entry or crossing, allow motion and produce no warning or wound clock. With a live conflict and bodily harm switched off, clocks, cues and motion pause still operate. A live pulse uses the normal injury path and a bounded selection of body parts. Ordinary safe movement can warn before entry. Forced entry still encounters the reaction in the destination.

A rite can require a Boolean character `AccessProgId` and a `SchoolId`. Test the same knowledge and permission when listing, proposing and completing the rite. A [ministry power](../Magic/Magic_System_Powers.md#bind-a-ministry) exposes a timed ministry or surety through the native school command. A bound rite also requires the capability and power. The older `rite` input follows that power's visibility and invocation checks. The service rechecks the power on completion or acceptance and owns the sole payment.

A timed ministry takes a copy of its [ritual echoes](../Magic/Magic_System_Powers.md#write-the-ritual-echoes) after the start checks pass. The same interruptible action covers all steps and the original finish time. Each step checks continued presence and eligibility. A delayed server skips superseded steps. Only successful registry completion can play the end echo. Stopping the action or failing a subsequent check prevents further steps and the end echo. A configured cancellation replaces the ordinary stop emote. Private reasons for a refused completion still go to the officiant.

When a service contact rule is enabled, a committed wash tests susceptibility against the original reading. The treatment may help and the dose may still hurt. Other wet contact and ingestion use the exposed quantity without granting treatment. Liquid injury and site conflict injury have independent switches. Pausing or stopping injury disables both.

## Voluntary service and study

An optional [Devotion definition](../../FutureMUDLibrary/RPG/Influences/InfluenceDevotion.cs) links service to one private magic reserve. Records use the identity rather than the active body. The same reserve can fund multiple schools. The current balance, including fractions, is in `Characters_MagicResources`. Recent UTC work times, personal study, pending exercises, unfinished shift contributions and eligible injury evidence live in the influence record. No migration or initial row for every character is required.

- A successful non-employment craft must release one identified, non-stacking product at an issuing site. Its issue receipt starts a real-time expiry. A native handover into the specified container in its assigned room can fill one order for that destination and period. The item remains useful. Neither retrieving it nor offering it elsewhere renews its identity. A rule can reserve credit for the maker.
- A relief shift uses a local project's single unpaid position. Service time is measured in short connected samples at the project site. Long gaps add no time. An absent worker releases the place after the configured interval. Completed work closes the slot even when no single contributor worked the minimum hours.
- An eligible environmental injury must cross the severity threshold under the configured hazardous conditions. A new crossing can occur on an older continuous wound. [Rescue](../../MudSharpCore/RPG/Influences/InfluenceService.Rescue.cs) verifies both sides of the actual movement and the same living unconscious casualty, wound and dragging party. A solo return closes the case. A qualifying crossing commits the case and all distinct eligible helpers together. Repeating the crossing cannot pay again.
- A personal study project checks the pupil, any service prerequisite or accepted prior work, and access to a genuine item by identity. Only explicitly permitted study can count observed time in stasis. A required rehearsal consumes ordinary material. The grant follows the completed lesson, with missing knowledge, merit or skill restored on entry. Losing authority can bar use while preserving the lesson.

The first `FullRateUnits` in the real-time window are worth one each. The next two are worth half each, the following four a quarter each, then eight an eighth each and so on. Each unit of a multi-unit award crosses these bands separately. A full balance closes the obligation without accumulating excess. Expiring work changes future prices. Spending never clears the time history.


## Work and land

Work rules match stable craft or local project IDs, or a numeric agriculture operation. Multiple applicable checks must pass. Ground defaults to durable. Missing ground cannot satisfy a requirement for zero. A temporary ward can help workers survive without qualifying a field.

- [Crafting](../Crafting/Crafting_System_Runtime_and_Extensibility.md) distinguishes start-only eligibility from a maintained, site-bound check. An interruptible workpiece can retain its bound room, pending products and completion progress while awaiting release.
- [Local projects](../Crafting/Projects_System_Overview.md) check their actual site. The work loop must not infer the site from the foreman or a paid worker's location. [Agriculture](../Agriculture/Agriculture_Runtime_Model.md) keeps the field and operation context through a recoverable hold.
- A service project supplies one completion per qualifying identity present on a qualifying unpaid task at completion. It records the eligible outstanding incidents at that time. The contributor chooses one of them. Ownership, donations and paid labour confer no automatic credit. Ordinary people can make amends without buying an indulgence or waiting for a particular player.
- A settlement project reserves its site's stage. Cancellation releases the owner's unfinished claim. Completion makes the claim ready. An eligible participant physically at the site must then make the specified offering to the configured receiver. The operation consumes the claim and liquid, replaces the site with the new durable value and rebinds present identities. It cannot seal the next stage by replaying a completion.

## Storage and recovery

The [scale store](../../MudSharpCore/RPG/Influences/InfluenceStore.cs) uses an independent EF scope. `InfluenceScales` owns the validated definition, revision, activation and harm switches. `CharacterInfluences` and `RoomInfluences` store one revisioned record per participating identity or changed physical room per scale. `InfluenceReceipts` has a unique operation key per scale. The current identity state contains only active marks, remaining clocks, usage windows and values. History stays in receipts, including prior findings after expiry.

Commit affected rows and the receipt together. A two-person payment includes both state changes. A supply transaction includes the vessel's component definition. A lost acknowledgement triggers a fresh read. Publish a confirmed result once. A read of previous versions can race a pending commit. Anything short of positive confirmation suspends the affected scale for investigation. Use the operation, incident, participant, site and revision to reconcile. Do not blindly reissue a reward with a fresh identifier. Native actions which already happened, such as bet payment or wound delivery, are never repeated to repair a missed report.

For a suspected problem, turn harm off, inspect the definition and receipts, and preserve the affected rows before any recovery. A temporary pause retains records and holds dependent work. Repair unavailable world references or restore coherent data before reloading a damaged scale. Disabling an influence does not reverse spent supplies, paid labour or existing wounds. Downgrading the migration removes influence data. Keep backups when changing versions.

## Verification

Run the default unit tests for arithmetic, multiple bodies, restarts, commands, consent, attribution and work. Two additional core checks use the extended test selection.

- [InfluenceStoreMySqlTests](../../MudSharpCore%20Unit%20Tests/InfluenceStoreMySqlTests.cs) exercises a receipt hidden in an uncommitted transaction. Set `FUTUREMUD_INFLUENCE_MYSQL` to a connection string for a dedicated, migrated blank schema named with the prefix `futuremud_is_`. Leave the schema free of game content. The test creates a temporary definition and receipt, verifies suspension before commit and removes its rows.
- [InfluenceServiceTests.CrowdedSite](../../MudSharpCore%20Unit%20Tests/InfluenceServiceTests.cs) exercises a bulk change, scheduled advancement and bounded saving with 512 participants. Its timing sample uses an in-memory provider. Measure the target world's database and game loop before choosing production budgets.
