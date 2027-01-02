# FutureMUD Law System Runtime

Finalized crime attribution may reference a spell-owned archived NPC. The canonical
ID and recorded descriptions remain, while the criminal cache uses a weak reference and
history display/trial victim names can use the immutable archive without loading a body or
AI. Every unfinished criminal crime retains the physical graph, including stale crimes that
can be reported again by a surviving witness. The archival boundary and its held
dependencies are documented in [Spell-owned lifecycle](../Magic/Spell_Owned_Lifecycle.md).

## Purpose

This document records the current runtime behavior of the legal authority, sentencing, and patrol systems. It is intended as a builder-facing and implementer-facing reference for the coded law system rather than a setting-specific legal guide.

For a [conditional room title](../Markup/Room_Description_Markup.md#progconditionwhen-truewhen-false), personal crime reports use the reader's title. Shared court filings and trial announcements use the public title with a null reader. A judge omits the place in an emote if the generated title could introduce emote syntax or quotation marks. The charge still records the room ID.

## Physical access and lawful transfers

Physical capability and reach checks do not record crimes. Item-specific `CanTake` restrictions and existing action-specific crime handling remain authoritative. Currency collection filters actual source piles consistently for feasibility and execution. Quantity and weight collection validate the original source, including pickup reservations, before transfer; actorful `Empty` preflights all contents before mutation. A split or batch cannot bypass a closed or lawfully restricted source.

Weighted `drop` requires a positive finite amount and checks lawful-action protection against the original held item before splitting a commodity pile. A refused drop therefore leaves the original pile intact.

Splits preserve `ItemOnDisplayInShop` for existing shoplifting hooks. Shop split and merge notifications preserve the stock index without recording newly acquired or lost goods. Stock loss values the portion removed and preserves the count of a residual commodity pile; purchases reconcile the actual number of indexed piles removed. Covert transfers retain their intentional consent bypass and crime handling; ordinary manipulation still requires the inventory owner's permission. This audit does not introduce new crime categories. See [the full ledger](../Items/Physical_Manipulation_Audit.md).

## Authoring a new jurisdiction

See [Building the justice system](../Builder%20Guides/Justice_System_Builder_Guide.md) for the Alderbridge walkthrough. Create a legal class with `legalauthority set class add <name> <prog>`. Quote a class name containing spaces, and supply a Boolean prog that accepts one Character. New laws start with no punishment, no active enforcement and automatic application disabled. Choose and inspect the law's punishment strategy before enabling the law in play. Newly created laws and legal classes are immediately available to global lookups. Changing a law's crime type refreshes the authority's automatic crime lookup immediately. Membership evaluates higher-priority legal classes first and uses ascending ID for ties.

## Civil custody and forfeiture

See [civil mortuary and court custody](Civil_Mortuary_and_Court_Custody.md#court-and-probate) for the transfer of a deceased recipient's exhibits and the independent funeral record.

A configured court can receive an exact item from a defendant's remand bundle or from an officer holding an item titled to that defendant. `court custody <crime> <item> <reason>` records the source, title, quantity and contents, then moves the item to the court store. A receipt gives the court custody without transferring ownership. A separate case can attach its own hold with `court attach <receipt> <crime> <reason>`. Clearing one case leaves every other hold in place. Attaching a case to a listed exhibit withdraws the lot and records the bidder's refund claim before the new hold is created.

Officers at the court use `court return`, `court restitute`, and `court hold` with a receipt and reason. Restitution names the identified victim. Holds have a review date and remain in force until reviewed. Acquittal clears that case's hold, and the recorded recipient can use `court collect` at the office once all holds on the item permit the same release. A clan recipient needs a representative with estate-management authority. A missing item or conflicting claim stays in custody for review. Returning an unmarked item restores possession without assigning title. A claimant can object to a presumed unmarked item at the office. A judge can use `court uphold <receipt> <content-ids|none> <reason>` to recognise the objector's title. Supply comma-separated IDs only for unmarked contents whose ownership was established. Existing titles remain intact. The finding is applied when the authorised claimant collects the item after all holds permit release.

Forfeiture requires a final conviction under the configured law, a specific eligible item and an explicit `own-gaming` finding. The court checks the defendant's title, nested contents, restricted tags, keys, remains and other holds. The configured senior judge alone may rule on a protected legal class. The notice is published at the office and auction house. `court notices` shows public entries without the case file. An objection suspends the sale, including a listed lot with bids. The judge must resolve the objection before making a fresh order. `court consign` requires the notice period to have elapsed and a positive reserve. It creates an ordinary timed auction with no buyout and a treasury payout. The deciding and consigning officers cannot bid. An unsold or cancelled lot returns to the store for a recorded decision. If the store cannot receive it, the house retains it for `court recover <receipt>` after the problem is resolved. Deferred payments remain in the auction's payment queue until the treasury accepts them.

Administrators configure courts with `court configure help`. The configuration identifies the zone, authority, auction house, office, court, separate secure store, treasury, law and notice period. Configure appointment IDs for the `seize`, `consign`, `clerk`, `judge` and `senior` roles. These may belong to a separate court or legal clan. The treasury must still belong to the zone's controlling clan. Configure protected legal classes, restricted tags and eligible gaming tags or prototypes with `court configure ids`. Without an eligible gaming tag or prototype, forfeiture is unavailable. Temporary staff appointments require `court appoint <zone> <character> <role> <days> <reason>` and can be revoked with a recorded reason. Appointed officers still need the appropriate legal authority to judge, except for explicitly appointed administrators. Changes to court locations and treasury require all active receipts to be resolved first.

See [Building the justice system](../Builder%20Guides/Justice_System_Builder_Guide.md) for setup and verification.

## Documentary proceedings

The optional [financial complaints office](../Builder%20Guides/Justice_System_Builder_Guide.md#enable-financial-complaints) works with a native court or the matching municipal court. Its policy, receipts and charge index use the existing civil register. Each complaint covers one account. Giving a statement, submitting a document, referring a filing, finding a discrepancy and recording a private settlement all leave the criminal record unchanged.

* **Disclosure.** The [commercial desk](Economy_System_Workflows_and_Integration.md#reporting-a-disputed-account) checks the holder's current rights when projecting an extract. The bench can name one independent officer to obtain one record at the specified shop before expiry. The latest version is fixed at issue. A successful production consumes the order and preserves the issuer, grounds, investigator and extract. A reporter sees their own evidence. The instructed court notary, competent officers, defendant and representatives can inspect the relevant file. Defence challenges and alternate extracts remain on the receipt.
* **Charge.** An independent officer cites an exhibit, individual, permitted law and grounds. The legal class and manual law checks still apply. The engine stores the attested time and room of the underlying act, a distinct report time and the real accuser. It creates no fictional witness. The new crime and links commit together before publication. The index blocks repetition by zone, account, individual and law across versions and receipts, including after forgiveness. Another individual or a separately justified related offence requires a separate complaint. No secondary charge is implied.
* **Deadlines.** A lodged return uses the original period close. An advance uses the first submitted account, or the actual collection if no account was submitted. An inspection or later amendment cannot renew the window. The boundary is exclusive, on the source calendar. The usual law activity and hearing clocks are separate.
* **Finding.** NPC trial selection, automatic sentencing, embodied court rulings, the duty bench and automated appellate review cannot determine guilt on these matters. A player magistrate or staff-controlled judicial NPC needs independent corroboration even after an admission. A relevant verified counterfoil, matching inspection or independent till evidence of an unaccounted disbursement can establish facts. Duplicates and mere assessments add no proof. Intent remains a question for the bench. The normal municipal custody, evidence, provisional judgment, conflict and appeal safeguards remain in force.
* **Recovery.** An embezzlement order records permitted expenditure on the account. A municipal order is stayed through review and lapses on acquittal or reversal. A native-only bench can record one order after conviction. The [payment path](Economy_System_Runtime.md#documentary-evidence-and-repayment) credits earlier returns and repayments. Neither outcome changes a shop's assessment or adds a second tax debt.

## Manual accusations and evidence

Use `accuse [<authority>] <target> list [victim <person>] [item <item>]` to test the facts. Replace `list` with the law ID, quoted name or an unambiguous prefix to charge someone. An officer needs authority over that defendant. The listing and the actual accusation both evaluate `Law.IsCrime` with the supplied victim and object and the context `manual`, even for administrators. A missing item is null. A condition can require positive evidence, such as an item with a designated tag. Turning automatic checks off still permits an authorised complaint.

An officer may add `reason <statement>` last. The statement can contain up to 500 characters. The charge records the accuser, victim and evidence reference. When the officer supplies an item or statement, the crime's additional information also preserves the item ID, prototype ID and revision, noun and statement as available. `crimeinfo` can show that snapshot after the object changes or disappears. The statement is recorded after the applicability check and cannot satisfy the prog by itself. `Custom` gives a setting its own offence name for manual proceedings without borrowing an unrelated automatic event.

### Gaming complaints

For [unlicensed play](../Items/Playing_Cards_Proposal.md#keeping-an-unlicensed-table) choose a manual Gambling law. The standard five-argument law prog returns `gamingkeeper(@criminal, @item, @lawId)`. It checks the actual keeper and law for a funded unlicensed hand. During a lawful-play check or a validated officer inquiry the engine supplies that specific keeper and law without requiring the original item. A free hand, another player's wager, an invitation, nearby equipment and the absence of a licence by themselves confer no liability. A law's normal offender and applicability rules still apply.

At a [professional house](../Items/Playing_Cards_Proposal.md#running-a-professional-house), the keeper is the person actually supervising acceptance. They have no seat. The first player, employer, landlord and guards incur no automatic keeper liability. The funded receipt and a witness's opportunity to identify that keeper survive a change of staff. [Facility reports](Facility_Security.md#from-a-complaint-to-an-intervention) are internal accounts. They do not file a gaming complaint or grant authority to arrest. An assault during an intervention is independently actionable.

The financial receipt, observations and accusations have distinct lifetimes.

1. On successful funding, [GamingEvidence](../../MudSharpCore/GameItems/Cards/GamingEvidence.cs) records what each direct observer could see. Both licensed and unlicensed rounds can be observed. A spectator can describe the keeper, game, location and time. A seated guest may give the terms they accepted. Verified identification requires an existing unobscured identity dub and an unobscured keeper at the time. One witness retains one account per sitting, keeper and authority.
2. `report gaming` lists up to 25 unreported accounts from the last 30 real days. `report gaming <number>` requires an officer of the proper authority in person. A local officer can submit their own account. [GamingStatements](../../MudSharpCore/GameItems/Cards/GamingStatements.cs) delivers the account once. Reporting creates no charge. Officers can use `report gaming statements [number]` to check delivered accounts and whether a licence covered the original hand. They cannot use this command to inspect unreported witnesses, hidden cards or escrow.
3. `accuse [<authority>] <keeper> <law> gaming <number> [reason <corroboration>]` checks the delivered statement, keeper, historical funding mode, authority, jurisdiction, active period and normal officer powers. A description without recognition needs a reason explaining identification. The charge records the original place and time. Repeated reports or rematches in the same sitting cannot multiply a charge against that keeper. Closing the table, withdrawing permission or revoking a licence leaves the historical evidence intact.
4. For a roleplayed incident outside a managed game, use `accuse [<authority>] <keeper> <law> unmanaged reason <account>`. This requires an explicit officer allegation. It is unavailable while the accused is seated in a managed game. Use the statement route for a managed hand.

## Automatic Crime Application

Automatic enforcement is opt-in per law. A law only applies from coded hooks when `law auto` is enabled, the offender and victim legal-class filters pass, and the optional law prog returns true. `law repeat` controls whether repeated automatic applications against the same law, target, object, and location are suppressed for the short repeat window. Violent victim-targeted automatic crimes are additionally treated as encounter repeats for the same offender and victim during that window, so a single fight does not create fresh assault or grievous-bodily-harm counts for every blow, weapon, or room transition.

Automatic crime hooks now pass a context text string to the crime record and to law progs that opt into the extended signatures. Existing law prog signatures continue to receive the crime name as their text argument. Builders can use the extended `text text` signatures to receive both the crime name and the automatic context.

Currently supported automatic hooks include:

- `Murder`: applied when a character dies with recent qualifying wounds from another character. Each responsible attacker is checked separately. By default the wound must be at least `Severe`, no more than `7200` real-time seconds old, have a recorded wound time, and not be a friendly-combat wound. Builders can tune this with `AutomaticMurderMinimumWoundSeverity`, `AutomaticMurderWoundAttributionWindowSeconds`, and `AutomaticMurderIncludeFriendlyWounds`. Context includes victim id, wound count, maximum wound severity, damage type, bodypart, wound age, friendly status, and whether the accused was present at the death scene.
- `GreviousBodilyHarm`: applied when a wound caused by another character meets or exceeds `AutomaticGreviousBodilyHarmMinimumSeverity`, defaulting to `Grievous`. Context includes victim id, severity, damage type, and bodypart. The wound's friendly-combat flag excludes it by default. Set `AutomaticGreviousBodilyHarmIncludeFriendlyWounds` to opt in. The death setting is independent.
- `AttemptedMurder` checks a coup de grâce only after a usable attack has been selected. Lawful protection previews the act without making a record. Preparing the attack invokes the recording check once.
- `Kidnapping` on dragging skips allies, a prisoner moved by their own custodian and an unconscious person without an active restraint. A witness can still report an abduction. A restraint on an unconscious person makes the automatic check possible.
- `SellingContraband` checks a sale to a shop. `PossessingContraband` checks items bought from a shop. A protected transaction can evaluate temporary preview items before the completed trade checks actual goods. A policy for purchases must handle that difference. Neither hook scans possessions generally.
- `Trespassing`: applied when a character enters a property cell without owner, leaseholder, tenant, hotel-room, or `PermitWork` authorisation and the property has criminal-code enforcement enabled. Context includes property and cell ids.
- `Gambling`: applied after an arena wager validates, collects the stake, persists the bet, and credits the arena. Lawful-action protection blocks the wager before money changes hands. Context includes arena id, event id, stake, and betting model.
- `TrafficingContraband`: applied when a character enters a legal-authority enforcement zone from outside that authority while carrying an item that satisfies a `TrafficingContraband` automatic law. The enum spelling is preserved for compatibility. Context includes item, origin cell, destination cell, and actor ids.

Automatic movement hooks evaluate voluntary movers before the movement begins, so a party member with lawful-action protection can block the whole movement before they enter. Dragged movement targets are not charged for automatic entry crimes. For contraband, both preview and recording consider only the authorities newly entered on that journey. A continuing jurisdiction cannot charge an import when someone enters an overlapping one. The inventory walk includes nested contents and visits each item once.

Crime records retain the raw automatic context for administrator diagnostics. `crime info` presents non-admin judges and enforcers with a summarised automatic-evidence block instead of raw context ids, for example an automatic murder record shows the death-investigation source, wound basis, injury details, timing, scene presence, any implement, and a note that this is mechanical evidence rather than an automatic guilty verdict.

Builder customisation remains data-driven: use legal authority enforcement zones for jurisdiction, property `lawful` settings and authorisations for trespass policy, the murder and grievous-wound static settings for injury thresholds, and law progs for venue, route, item, victim, offender, or circumstance-specific exceptions.

## Video-Derived Witnesses

A powered video camera whose sensor can see the offender at the crime location records a typed reference to the newly created crime. The reference carries no transcript, verdict, or copied legal state; it is durable provenance linking that point in the stream to the authoritative crime record. It remains attached through live monitors, computer recording and file transfer, network feeds, VHS-style physical media, and later playback.

Characters are added to `Crime.WitnessIds` when they actually view that video evidence, not merely because a camera or recorder exists. Ambient monitor viewers must be able to see the display and linkdead player bodies are excluded; opt-in monitors apply only to active watchers who can see it, and a five-second stored still applies only crime references represented by that still interval. Audio-only sinks never add witnesses. Viewing raises the normal `WitnessedCrime` event and witness additions mark the crime dirty for persistence. The offender is never added as their own witness and repeated playback is idempotent.

## Death Sentences

Automatic conviction snapshots the eligible criminal list before resolving crimes. After the last sentence, execution cases remain in custody, custodial cases transfer to `jailentry` (or `prison` if no jail entry is set), and fine/bond-only cases use the normal release path, returning belongings. Fine severity interpolates from the configured standard amount at severity zero to the maximum at severity one; equal amounts give a fixed fine, including for automatic conviction.

A `bond` strategy has a `Length` and an optional `MinimumLength`. With no minimum, the full term is fixed. Set the length first, then the minimum for a range. A manual judge can select a term inside the inclusive bounds with `goodbehaviour "2 months"`. Omitting the term and automated sentencing both use the full length. Out-of-range bonds are rejected.

Manual sentencing prompts for `accept sentence` when an explicitly selected fine or jail term is below the displayed minimum. Acceptance rechecks jurisdiction, authority, the pending charge and sentencing options. The crime record retains which minimums were overridden so `crimeinfo` can show the decision after restart or edits to the law. Same-kind fine and jail ranges are additive in compound strategies. When multiple punishments are combined, the execution flag is preserved alongside fines, custodial sentences, and good-behaviour bonds.

Punishment strategies may bind a Void `onpunish` callback taking the defendant Character and optionally the law name as Text. Conviction runs the applied children and parent once per charge, after the sentence is recorded. Automated trials persist selected hook IDs with their otherwise-pending results. Previewing a sentence only calculates its options.

Death sentences are represented by `PunishmentResult.Execution`.

When a legal authority applies a result with `Execution = true`, the condemned character receives an `AwaitingExecution` effect for that authority. The existing sentencing path sets the execution date one in-game day after sentence application. Execution patrols only select loaded, living characters whose execution date has arrived. A condemned character who is physically held in a remand cell can use `requestexecution` to bring their execution date forward to the current legal time and request an immediate execution-patrol dispatch.

## Execution Patrols

The `ExecutionPatrol` patrol strategy is responsible for carrying out due death sentences. It is a normal patrol-route strategy, but it owns its own state machine instead of using the generic enforcement patrol loop. This keeps execution work focused on the condemned character and prevents the patrol from being distracted by ordinary warrant or crime processing.

The first node on the patrol route is the execution location. Builders should add the execution room as the first patrol node, set the route strategy to `execution`, configure the strategy, assign the required enforcement numbers, and mark the route ready.

Execution patrols require:

- at least one due `AwaitingExecution` effect for the route's legal authority
- a configured execution location from the first patrol node
- enough available enforcers for the patrol route
- no other active execution patrol for the same legal authority
- a complete execution-method configuration

The primary executioner is the patrol leader. Other selected patrol members act as supporting guards. Guards help retrieve equipment, subdue resistance, drag the prisoner, and participate in firing squads when that method is used.

## Door Duties Patrols

The `DoorDuties` patrol strategy is a stationary enforcer strategy for locations where doors are expected to be locked and unlocked by posted guards, such as prison entrances, jail foyers, cell blocks, or secure checkpoints.

The first node on the patrol route is the duty location. During preparation, patrol members travel to the legal authority preparation room and the patrol leader tries to retrieve the patrol's required key set for the locks on doors attached to that duty location. Key matching uses the same lock/key checks as ordinary character movement, so builders must provide compatible key items in the preparation room or on the patrol leader. If all selected enforcers are already at the duty location and the leader already has the required keys, the patrol can begin there without returning to preparation.

While stationed at the duty location, patrol members who have the relevant duty-door keys receive a patrol-managed door-guard mode effect. This makes them eligible for `DoorguardAI` door-opening and door-closing behavior without relying on a builder to manually toggle the NPC-only `doorguard` command. The patrol-managed effect is removed when the patrol leaves door duty, completes, aborts, or switches into active enforcement. Manually configured `DoorguardMode` effects are left alone.

Door Duties has a strategy-specific access mode. `normal` preserves the assigned `DoorguardAI` will-open rules, such as a clan-brother check. `enforcers` opens for characters who have enforcement authority for the same legal authority as the patrol. `everyone` opens for anyone. All modes still require the posted guard to be able to perform the configured open/close behavior and to hold the duty-door keys required by the patrol effect.

Legal-patrol and enforcer fallback movement use the shared full-friendly `FollowingPath` movement policy: open doors, use held or accessible keys, interact with eligible doorguards through movement, socials, or knocks, and close doors behind the moving enforcer when possible. Waiting on a key unlock or delayed doorguard response keeps the path alive so multi-room patrol routes can continue after the door interaction completes.

For a preparation room behind several doors, test the complete return trip after the last officer closes and relocks the passage. The [door planning check](../World/Pathfinding_System.md) can consider a key the officer already carries before the officer reaches the next room. It grants no key or entry right. If the key is issued at a desk, arrange collection before enabling the route and verify that the officer can return the key after standing down.

## Builder Configuration

Strategy-specific settings are edited through the patrol route `config` command after selecting the execution strategy.

Execution patrol options:

- `method cdg|drug|firing`: selects coup de grace with a weapon, administered drug, or firing squad.
- `equipment here|<room>|none`: sets the room used to collect tools. `none` falls back to the legal authority preparation room.
- `keys [on|off]`: controls whether the execution patrol must collect keys for the condemned prisoner's retrieval route before leaving the equipment room.
- `drug <id|name>`: selects the drug used by the administered-drug method.
- `dose <grams>`: sets the administered amount per attempt.
- `vector injected|ingested|inhaled|touched`: sets the drug delivery vector.
- `window <seconds>`: sets how long the prisoner has to use `HELPLESS` or surrender before guards begin subduing them.
- `lastwordsdelay <seconds>`: sets the last-words window after the last-words emote.
- `scriptdelay <seconds>`: sets the delay between scripted execution emotes.
- `confirmdelay <seconds>`: sets how long to wait between execution attempts while confirming death.
- `attempts <number>`: sets how many execution attempts are made before the patrol aborts.

Door Duties options:

- `access normal|enforcers|everyone`: selects whether patrol-managed doorguards use normal `DoorguardAI` access rules, open only for enforcers of the patrol legal authority, or open for everyone.

Custom emotes:

- `emote retrieve <emote>`: sent when the prisoner is contacted.
- `emote resist <emote>`: sent before guards subdue resistance.
- `emote arrival <emote>`: sent at the execution room.
- `emote restrain <emote>`: sent after restraints are secured.
- `emote lastwords <emote>`: sent before the last-words window.
- `emote drug <emote>`: sent when administering the configured drug.
- `emote firing <emote>`: sent when ordering the firing squad.
- `emote complete <emote>`: sent when the sentence is completed.

Script steps are ordered emotes run after the last-words window and before the killing method. Builders can use `script add`, `script delete`, `script swap`, and `script clear`.

Execution emotes use the executioner as `$0` and the condemned prisoner as `$1` outside quoted speech. Quoted speech is parsed before ordinary emote targets, so execution patrols also support named spoken placeholders: `%condemned%`, `%prisoner%`, and `%target%` for the condemned person's visible name, and `%executioner%` for the executioner.

## Runtime Flow

The execution patrol progresses through these stages:

1. Select a due condemned character and apply `ExecutionPatrolNoQuit`.
2. Move the patrol leader to the equipment room, with other members regrouping on the leader before preparing equipment.
3. Collect restraints, method-specific tools, and, when configured, keys for the prisoner's retrieval route.
4. Move the leader to the prisoner and send the retrieval emote.
5. Give the prisoner the configured compliance window to use `HELPLESS` or submit to the guards.
6. If the prisoner resists, guards switch to control-oriented combat settings where available and attempt to subdue them.
7. Drag the helpless or submitted prisoner to the execution location. If another character is already dragging the condemned prisoner, the execution patrol clears that conflicting drag state and takes over custody rather than bouncing indefinitely between subdual and transport.
8. Secure the prisoner for execution. A prisoner is secured if they are already helpless, remain submitted as the patrol's drag target, are under enough grapple or restraint control to be helpless, or can be made helpless by the guards. Ordinary partial restraints, such as hand bindings that do not actually make the target helpless, are not by themselves enough to proceed.
9. Offer the configured last-words window.
10. Play each configured execution script step.
11. Carry out the configured execution method.
12. Confirm death, retrying up to the configured attempt limit if necessary.
13. Mark execution-punishment crimes as served, remove `AwaitingExecution`, remove the no-quit effect, report any final corpse to the corpse-recovery queue when a morgue is configured, and complete the patrol.

If required rooms, tools, keys, paths, or targets become unavailable for too long, the patrol aborts and removes only the execution-specific no-quit effect. The `AwaitingExecution` effect remains so a later patrol can try again.

Every execution tick rechecks that the selected prisoner still has a due `AwaitingExecution` effect for the patrol's legal authority. Removing or postponing that sentence aborts the execution. All patrol abort and completion paths release execution drag/no-quit state and reset the strategy's cached target and ceremony progress before the route is reused.

If the patrol reaches the configured execution-attempt limit without killing the condemned prisoner, it announces the failed execution, releases any execution drag and no-quit state, delays the `AwaitingExecution` date by at least one in-game day from the current legal clock, sends the prisoner back to a holding cell, and then aborts the patrol. This keeps the sentence active but prevents an immediate silent relaunch loop.

## Trials and PC Judges

Trials are represented by the `OnTrial` effect for the relevant legal authority. NPC judges drive ordinary `OnTrial` effects through the automated plea, argument, verdict, and sentencing phases. PC-held trials use the same effect as a court-session marker, but set the manual-trial flag so NPC judge AI will not advance or finalise the case.

Automated trial effects persist their current phase, manual-trial flag, remaining per-charge queue, pleas, argument outcomes, and punishment results. If the game reboots mid-trial, the resumed `trial` view continues revealing only the charges, pleas, verdicts, and sentences that had actually been reached before the reboot.

The automated trial progress table stays hidden until the Charges phase. Manual trials retain their charge table immediately for the PC judge's roleplayed proceeding.

Automated trials use separate judge and prosecutor roles. The judge AI can read charges, collect pleas, move phases, announce verdicts, and sentence, but it does not argue the prosecution case. A prosecutor patrol member in the court claims the prosecution role and presents prosecution arguments; if no valid prosecutor patrol member is present, the trial waits rather than having the judge fill both roles.

In a RouteCell, courtroom participation is coordinate-local rather than cell-wide. Judges, prosecutors, defenders, defendants, and characters using `argue` or viewing the active proceeding must be within Immediate proximity on the same layer. The court cell itself remains the legal venue for docket, availability, and single-active-trial checks; sharing that potentially long cell does not allow a participant to conduct the hearing from kilometres away.

Lawyer AI pathing targets the active defendant's effective spatial position, so a lawyer already elsewhere in the same RouteCell travels longitudinally to the hearing rather than treating cell identity as arrival. A configured RouteCell home or court without a perceivable target resolves to that cell's authored default coordinate; ordinary-cell lawyer paths retain their exit-only behavior.

While a defendant has an `OnTrial` effect, the trial is treated as courtroom custody: the defendant cannot voluntarily quit or walk out of the proceeding. Trial start paths apply the effect only after the defendant has arrived in court so automated remand-to-court transfers do not trip the movement blocker. If a lawyer or prosecutor disappears during automated case arguments, the judge waits instead of advancing with a missing role. After the grace period, a missing defender is cleared and the defendant falls back to self-defense; a missing prosecutor is cleared so the next valid prosecutor patrol member can reclaim the role.

A PC judge is any enforcer whose enforcement authority has `CanConvict` for the jurisdiction and whose authority can judge the defendant's legal class.

Judge-facing trial commands:

- `trial`: shows the active trial in the current room. The active-trial view includes a per-charge progress table. Automated trials reveal coded details as the judge reaches each phase: charges, pleas, prosecution and defense argument quality, verdicts, and then announced sentences. During sentencing, a consolidated sentence summary appears below the table and grows only as individual sentences are announced. PC-held trials use the same table, but plea and argument quality are marked as roleplayed/manual surfaces and verdict/sentence columns reflect recorded `convict` and `acquit` results.
- `trial docket [jurisdiction]`: lists defendants awaiting trial whom the actor may manually judge in their jurisdictions, including remand/bail/trial status, open charge counts, a compact charge-name summary, wrapped charge ID details, and prior local convictions. Each defendant must pass the same enforcement `CanConvict` and `AccusableClasses` checks as a manual judgement before their name or case details are rendered; the existing administrator judgement rules also apply.
- `trial summon <target>`: from the jurisdiction courtroom, calls a remand prisoner or present defendant before the court and begins a PC-held trial.
- `convict <target> <crime> <sentence>`: records a guilty verdict and sentence for one charge.
- `acquit <target> <crime>`: records a not-guilty verdict for one charge.

`trial summon` uses the same court-transfer mechanics and player-facing emotes as the sheriff's automated trial fetch. It clears remand and enforcer-custody state for that jurisdiction, creates a manual `OnTrial`, and moves the defendant to the court if they are being held in a remand cell. Defendants on bail or at large after bail revocation must first return to custody.

`trial docket` keeps the main table compact by showing the number of open charges and a short grouped charge summary. Charge IDs are printed below the table by defendant and wrapped to the judge's output width, so defendants with many charges do not force the table beyond the terminal.

While any `OnTrial` exists in the court for a legal authority, sheriff patrols will not fetch a new automatic trial for that authority. NPC judge AI also ignores manual trials, so a PC-held trial will not be taken over by the automated judge. Once the PC judge has finalised all known charges with `convict` or `acquit`, the manual trial state is removed and the defendant is released, sent to prison, or sent to holding for execution according to the recorded sentences.

A builder can give an embodied NPC a native conviction rank and specific [manual court tools](../AI/Embodied_Court.md). Its summons records the physical presider on the manual trial. It invites actual pleas, seats ordinary lawyers and hears their separate legal checks. A guilty finding on a charge remains pending until its native sentence is recorded. A qualified human judge can still use the manual judgement commands if the presider is unavailable.

## Arrest, remand and summons

An arrest strategy requires the law's arrest permission. If either is missing the law cannot support detention. The law editor shows the effective result and warns on mismatched settings. Patrols, enforcers, custody commands, wanted checks and law prog properties use the effective strategy. `KillOnSight` remains a separate policy with no remand path.

A manual hearing can include a summons and a remand charge together. A person with only summonses can appear voluntarily in court. The sheriff's automated collection and the authority's no-judge conviction check both require charges eligible for automatic conviction that can support remand. A summons cannot hold a person after the last custodial basis is resolved.

On each legal heartbeat, an authority with a release room and belongings store checks its occupied remand rooms before automatic sentencing. If a law edit removes the last basis for remand, the prisoner leaves remand and the charges stay open. The check respects bail, current trials, custodial sentences and execution orders. It also runs in manual courts.

## Bail and Automatic Trials

Bail follows an arrest-first policy. A defendant on bail is not eligible for automatic court pickup, no-judge automatic sentencing, defendant-initiated `requesttrial`, or PC judge `trial summon`. They must return to remand custody before any trial path can proceed.

Both payment paths take the same set of known, unfinalised charges that can support remand. The set must be nonempty. Every such charge must permit bail and have no bail already posted. An existing deposit on a remand charge blocks a second quote even if the character’s bail effect is missing. Check eligibility before running any pricing prog. Calculate and store a deposit for each of those charges only. A summons adds nothing, cannot block another charge's deposit and remains available at a manual hearing. Existing recorded deposits still count for return and forfeiture if the law subsequently changes.

When bail is posted, the `OnBail` effect records a return deadline. The deadline uses the legal authority's automatic-conviction timeframe from the current jurisdiction time. The original remand effect remains on the character. Both self-payment and payment by another person require a defendant in that authority's remand cells with no active bail for that authority. This prevents a second deposit against a prisoner already released on bail.

On release, the authority moves the prisoner's marked bundle from the belongings store to the release room before checking whether the prisoner can pick it up. If both locations are the same, the bundle stays in place for that check. A prisoner who can carry the bundle receives it in hand. Otherwise it remains in the release room for collection.

When the return deadline expires, the bail heartbeat attempts to record a `ViolateBail` crime, revokes the bail effect, and forfeits the recorded bail on the pending crimes. The defendant becomes arrestable again through ordinary enforcement because the underlying crimes are no longer marked as bailed, but the system does not teleport, summon, try, or convict them while they are at large.

The `trial docket` command distinguishes active bail from bail-revoked at-large defendants so PC judges can see why a person is not currently summonable.

Prisoners can engage legal counsel while physically held in a remand cell, and advocates can hire counsel for remand prisoners from a remand cell as well as from the legal authority's prison location. `engagelawyer list` only lists remand prisoners who do not already have counsel. When a remand prisoner hires counsel for themselves without specifying a bank account, the cash payment can draw from their carried cash and from the prison-belongings bundle stored for that legal authority, allowing legal fees to be paid from money confiscated during remand intake. Any change from this combined payment returns to the stored belongings bundle, including when the original coin pile is exhausted or the bundle is over capacity; it remains in custody until release.

`score` includes legal status addenda for characters on remand, on bail, serving a custodial sentence, or awaiting execution. Execution status uses the more precise time display so condemned characters can see the scheduled execution time.

Room `look` descriptions include yellow command hints when a character can surrender to legal authorities in that room. Characters on bail see a `RETURNBAIL` prompt at the jurisdiction's prison location, and characters warned by an enforcement patrol see a `SURRENDER` prompt while an accepting patrol member is present.

## Patrol Route Diagnostics

Inactive patrol-route output reports both whether the route should begin and, when it should not, the first blocking reason. Reasons include routes not marked ready, missing patrol nodes, crime-targeted or corpse-recovery routes waiting for a trigger, strategy-specific configuration or target blockers, a false start prog, no required enforcers, no enforcement zones, or a current time of day outside the route schedule.

The `showenforcers [authority|zone]` admin command reports the enforcer roster for a legal authority or any authority that enforces a specified zone. It includes on-duty state, patrol-pool eligibility, enforcement-authority match, current location, active patrol assignment, and the first reason a listed enforcer cannot be selected for patrol dispatch. The patrol pool requires an NPC with an `EnforcerAI`, an active `EnforcerEffect` for that legal authority, a currently matching enforcement authority, and no active patrol assignment.

On-duty enforcers also report visible final-character-death corpses through the same local-authority corpse-report mechanism used by the player `REPORT CORPSE` command. The report is only queued when the corpse is visible, belongs to a zone with a responding legal authority, has an economic-zone morgue configured, and does not already have a pending or assigned recovery report.

Active patrol enforcers immediately hand an arrestable active-enforcement target over to the patrol custody loop when the target becomes helpless. Patrols can begin active enforcement for identity-known wanted characters, or for identity-unknown crimes when the currently visible character is the same physical actor recorded on the crime. The patrol leader must be able to see the character before the warning state is applied, but identity-obscuring clothing or equipment does not by itself block enforcement when the crime still applies to that visible actor. If a patrol member is already dragging the wanted character, the patrol can recover that active target and continue the normal prison path instead of treating the drag as unrelated custody. Kill-on-sight enforcement does not use this custody recovery path.

On-duty enforcers who are not currently assigned to a patrol can still take immediate custody of a helpless nearby criminal when the legal authority has a known, unfinalised, arrestable crime for that person. The enforcer begins dragging the criminal, clears any enforcer-side grapple or clinch state used to subdue them, paths to the authority prison location, and then uses the normal incarceration flow. This fallback is intentionally limited to arrestable detention cases; kill-on-sight enforcement and ordinary active fights remain patrol/combat behavior.

Patrol awareness and visible-corpse reporting use bounded spatial queries in RouteCells. General enforcement and visible reporting use the configured local perception range, while taking, transferring, releasing, restraining, and dragging custody require Immediate proximity. Legal authority cells, remand-cell lists, court/prison locations, patrol nodes, and evidence-storage rooms remain topology identities rather than proximity tests.

## Legal Status Diagnostics

The `legal status [authority]` admin command and the player-facing `legalstatus [authority]` / `lawstatus [authority]` command report legal-system setup health. Administrators can view every legal authority, or their currently edited authority when using `legal status` with an editor open. PC enforcers can view only authorities for which they currently have an enforcement authority.

The status report separates setup issues from ordinary runtime waiting. For example, a patrol route waiting for a crime trigger, corpse report, due condemned prisoner, active-patrol slot, or allowed time of day is not treated as broken setup. Missing route nodes, unready routes, missing required enforcers, missing enforcement zones, incomplete strategy configuration, and failed strategy-specific enforcer selection are reported as setup problems.

Routes with a known setup blocker report that reason without running staffing selection. Startable routes and routes waiting for an ordinary runtime condition still receive staffing checks. Door-duty selection returns no enforcers when its route has no duty node; valid routes still prefer enforcers already at the duty node before selecting from the remaining pool.

The report also checks the common legal-system stock failures:

- execution patrols using coup de grace need a suitable melee weapon in the equipment room
- execution patrols using administered drugs need a valid configured drug and an injector item
- firing-squad patrols need ranged weapons in the equipment room
- execution routes warn when no restraint items are stocked in either the equipment room or execution room
- execution routes with retrieval keys enabled check stocked keys against locked prison, jail, and prisoner-route doors
- door-duty routes check accessible stocked preparation-room keys against locked doors at the duty location, requiring one compatible key set per patrol rather than duplicate keys for every assigned enforcer

Trial coverage diagnostics flag missing Judge, Sheriff, or Prosecutor patrol routes when the authority has a conviction-capable enforcement authority. Execution coverage diagnostics flag missing execution patrol routes when at least one law can produce an execution sentence.

## Alerts and Enforcer Response

The `ALERT` command sends a loud non-language emote in the origin room and a direction-aware audible echo to nearby rooms. The distant echo must include `{0}`, which is replaced with relative direction and distance text such as "to the east" or "far away to the north". Alert delivery is gated by ordinary hearing checks, including local audio difficulty, listener hearing, deafness, and other hearing-profile effects. Characters receive `CharacterAlertHeard` only when they actually hear the alert.

Alert emotes resolve in this order:

- a character's stored custom alert emote
- an NPC AI override from `IOverrideAlertEmote`
- a race-level default alert emote
- the global static setting default

The same order applies independently to the distant alert echo. Race and AI defaults are nullable overrides; clearing them falls back to the next layer.

On-duty NPC enforcers, meaning enforcers with an active `PatrolMemberEffect`, respond to heard alerts by pathing toward the alert origin when they are generally able to move, not already in combat, and not already pursuing an active enforcement target. If they arrive at a room where another enforcer from the same legal authority is already fighting, they attempt to engage that enforcer's current combat target. Enforcers also emit their own `ALERT` when they enter combat, allowing nearby on-duty enforcers who hear the alert to converge.

Inside RouteCells, alert responders path to the alerter's effective layer and longitudinal coordinate through the typed spatial-path system. Merely sharing the alert's RouteCell is not treated as arrival. Ordinary-cell alerts continue using the same friendly door-aware exit traversal policy.

## Scheduled circuits and recall

Dispatch checks personal availability before forming a patrol. An officer must be present, able to act and free of movement, combat, stasis, paused AI, existing patrol duty, restraints, grappling and dragging. A current warning, trial, remand, custodial sentence or personal custody also excludes the officer. An enforcer holding a prisoner in the same room stays with that prisoner. These checks apply alongside eligibility, AI and enforcement mode for the jurisdiction.

An ordinary circuit using `RouteStrategyBase` observes the time of day in the same enforcement zone that dispatch uses. When its shift ends or staff clear readiness, it finishes any current enforcement action, cancels the outward path and returns to muster. It can be recalled before the party forms. At muster the leader waits for separated officers to return. A member who cannot path back can cause an abort after the return timeout. A new shift cannot reverse a return already in progress.

Phase and route progress are saved as the circuit advances. Saving an unchanged roster retains its membership rows. Reopening a route permits future dispatch and leaves the existing appointments and officer modes under separate control.

## Crime-Driven Patrol Dispatch

Most patrol routes are scheduled from their route readiness, time-of-day, priority, and enforcer-number requirements. Crime-driven patrol strategies use the same route and enforcer configuration, but the patrol controller only dispatches them when a matching reported crime exists. These patrols are not launched as ordinary scheduled patrols.

Crime-driven routes still require:

- a ready patrol route
- at least one patrol node
- required enforcer numbers
- current time of day matching the route
- the reported crime location to be within the strategy coverage radius of at least one patrol node

Coverage is measured with weighted room-equivalent spatial paths when a RouteCell lies between the patrol node and crime location. Because v1 crime records identify a cell but do not persist an exact longitudinal crime-scene coordinate, a RouteCell crime location resolves to its authored default coordinate. Arrival requires reaching that coordinate; entering or already sharing the RouteCell is not sufficient.

The patrol remembers the reported crime as its runtime target. This target is transient patrol state, matching existing active-enforcement state; if a patrol is reloaded without that target, the crime-driven strategy concludes rather than enforcing an unknown target.

### Reactive Patrols

The `ReactivePatrol` strategy dispatches to recent reported violent crimes. It is intended to represent increased police presence after violence in an area. The first patrol destination is the crime location, after which the patrol cycles through nearby configured patrol nodes within the route's coverage radius until its configured duration expires. While deployed, it uses the same enforcement scan as ordinary enforcer patrols and can warn, subdue, arrest, or apply lethal-force enforcement according to the laws involved.

Reactive patrol configuration:

- `radius <rooms>` controls how far from a patrol node a violent crime can be and still dispatch the route.
- `window <timespan>` controls how recent the reported violent crime must be.
- `duration <timespan>` controls how long the increased-presence patrol remains active.

Violent-crime classification includes assaults, deadly assaults, battery, murder-family offences, torture, grievous bodily harm, intimidation, resisting arrest, arson, extortion, sexual violence, kidnapping, slavery, animal cruelty, mayhem, and rioting.

When a patrol is actively enforcing a known crime, patrol members are treated as acting under that enforcement authority only against the active target. Assault, battery, and grievous bodily harm reporting is suppressed for arrest-capable enforcement; deadly-force, attempted-murder, murder-family, and mayhem reporting is suppressed only when the active law's enforcement strategy permits lethal force. Execution patrols receive the same protection against their condemned target while the execution no-quit escort is active. This is deliberately narrow: unrelated targets, stale patrol fights, and off-duty enforcer violence still pass through the ordinary automatic crime hooks.

### Investigation Patrols

The `InvestigationPatrol` strategy dispatches to reported crimes whose trial evidence is still weak: crimes with an unknown criminal identity or incomplete recorded suspect characteristics. The patrol travels to the crime scene, spends its configured search time there, records investigative evidence, and returns.

Investigation evidence updates existing crime metadata used by trials:

- `CriminalIdentityIsKnown` can be confirmed when the investigator can directly see the suspect at the scene.
- recorded criminal characteristics are filled in according to the strategy's reliability.
- prosecution difficulty now reflects identity certainty, witness count, physical/third-party evidence, crime-scene location, and collected characteristic evidence.

Investigation patrol configuration:

- `radius <rooms>` controls how far from a patrol node a reported crime can be and still dispatch the route.
- `reliability <0.0-1.0>` controls how accurately suspect characteristics are recorded.
- `search <timespan>` controls how long the patrol searches the scene before recording evidence.

## Equipment and Method Notes

For coup de grace, the leader looks for a wielded melee weapon with a usable coup-de-grace fixed-bodypart attack. If no suitable weapon is held, the leader tries to retrieve one from the equipment room.

For administered drugs, the configured drug is dosed directly into the condemned body using the configured vector and grams. The leader also tries to obtain an injector from the equipment room when preparing.

For firing squads, patrol members try to wield, load, ready, and fire ranged weapons. The method succeeds for the tick if at least one available shooter fires.

Restraints are collected from the equipment room and then applied in the execution room when useful. The patrol first prefers guards already holding valid restraints, but can also use restraint items available locally in the execution room. Restraints are treated as a securing aid rather than a magic execution flag: if the applied restraint does not actually make the condemned helpless, guards return to subduing or rely on an existing voluntary submission/drag state before the killing method proceeds.

For RouteCells, configured equipment and execution cells resolve to the cell's authored default coordinate on the mover's layer. Execution patrols use typed spatial paths to converge on that coordinate and use the condemned character's exact effective coordinate while retrieving them. Loose restraints and restraint targets must remain within Immediate proximity of the restrainer, and ceremony/killing readiness requires both the executioner and condemned prisoner to have reached the configured execution coordinate and remain colocated. Corpse-recovery patrols likewise follow a typed spatial path to the reported corpse's exact effective coordinate; sharing the same long RouteCell is neither treated as arrival nor grounds for failing the recovery.

## Player Constraint

The condemned receives `ExecutionPatrolNoQuit` while the execution is being carried out. Its no-quit reason explains that the character cannot quit while law enforcement is carrying out the death sentence. The effect is removed when the patrol completes or aborts.

## Witness recall and delayed virtual reports

Crime witness memory now separates historical witnessing from current recall and delivered reports. Character sources use stable identity; virtual sources use the incident and witness-profile identity. Existing witness IDs load as available recall without fabricating historical virtual identities. `CanWitnessRecall` is the gameplay reporting query. Delivered evidence remains valid after forgetting.

`VNPCWitnessReportDelaySeconds` defaults to zero, preserving immediate reporting. An opt-in value of 120 supports pre-report psychic intervention. Successful pending reports retain their due time, identity knowledge and reliability; suppression defers delivery, permanent forgetting prevents it, and restart delivery checks prevent duplicates. Resolved or removed incidents stop pending work.

Staff inspect `witnessmemory <crime id>` and restore with `witnessmemory <crime id> restore <witness number>`. Restoration is audited. Permanent forgetting requires explicit restoration. These mechanics do not depend on `EnablePsychometricImpressions`. See [Psychic Powers, Impressions and Witness Memory](../Magic/Psychic_Powers_Impressions_and_Witness_Memory.md).


## Prog-authored witnessed offences and prisoner handover

`ILegalAuthority.ReportWitnessedCrime` records a specific applicable law even when it has no automatic hooks. The law must belong to that authority, the crime must be within jurisdiction, and a distinct colocated witness must see the accused. Normal law applicability, repeat suppression and crime-creation suppression apply. The native crime is registered and reported before event/media/storyteller callbacks; reporting does not automatically reveal the criminal's identity. This supports authored searches without enabling generic automatic possession/boundary offences. The `reportcrime(law, criminal, witness, victim, item, context)` prog function returns the crime or null; victim/item may be null.

`enforceablecrime(character, authority)` returns the native patrol helper's highest-priority arrestable crime, including its physical-identity/finalisation/bail rules. It does not introduce a parallel wanted flag or expiry clock.

`issubduedby(target, holder)` requires the holder's attached native grapple and the target's reciprocal under-control effect. Merely dragging, restraining or knocking someone unconscious is insufficient. `handovercriminal(holder, target, receiver, authority)` requires that physical control, a colocated conscious noncombat receiver with authority over the target's legal class, an arrestable crime and configured native remand/belongings facilities. It releases applicable physical controls through their native cleanup, rechecks body/scene and receiver permission, emits one handover echo, and invokes `IncarcerateCriminal` for belongings/remand. It does not implement a second belongings store or prison system. A callback may interrupt cleanup; refusal before commitment preserves custody, while an interruption after cleanup begins does not restore already released effects.


## Municipal hearings and custody

An optional municipal justice policy can commission a separate hearing process for one legal authority. Authorities without a valid policy continue to use the native court and sentencing workflow. Native automatic conviction remains disabled in the commissioned authority. The duty bench may make a reasoned provisional finding only with independent evidence, an explicit answer from a player defendant, and the required staff physically at court. An NPC defendant receives notice and must attend. Unsupported or disputed cases can close without penalty after the evidence period. A case with an established finding that lacks attendance or a lawful supported sentence remains open.

### Configuration

The following is an example of the `Justice` policy inside a municipality definition. Set the IDs to the actual local law, legal class and appointment records before enabling the policy.

```json
{
  "AuthorityId": 1,
  "CourtRoomId": 263,
  "IntakeRoomId": 269,
  "RemandRoomIds": [274],
  "JudgeAppointmentId": 706,
  "SeniorJudgeAppointmentId": 682,
  "RegentAppointmentId": 678,
  "ProtectedLegalClassIds": [2],
  "SignorialReviewLawIds": [23, 60],
  "AutomaticVerdictLawIds": [9],
  "ReviewSeconds": 900,
  "DischargeSeconds": 3600,
  "EvidenceDays": 8,
  "AppealDays": 4,
  "ClaimSeconds": 600,
  "AutomaticExhibitReserve": 0,
  "NoticeDays": 2,
  "AdvocatePracticeDays": 2,
  "AdvocateQualificationProgId": 0,
  "ReserveCanHearProtected": true
}
```

The policy uses the station roles `Judge`, `ReserveJudge`, `Presenter`, `Advocate`, `ReserveAdvocate`, `Escort`, `CourtNotary`, `Chief` and `Regent`. The station staff must be present and fit for duty. The reserve jurist receives a case-specific commission for absence, conflict or appeal. Protected cases require the senior appointment, or the named reserve when the senior officer has a recorded conflict. A deputy cannot hear a protected case. Signorial review records a referral from the Regent and does not grant power to decide the verdict.

The allowlist named `AutomaticVerdictLawIds` controls duty-judge consideration of objective engine events, independently of the native automatic conviction setting. The current event forms are shoplifting with a recorded item, restaurant bill evasion and private property entry. Each also requires independent evidence and the notice period. An explicit admission may be considered with independent evidence for other laws. Unsupported event forms, disputed evidence, capital sentences and below-minimum overrides require further human review or remain unresolved until the evidence period ends. The normal punishment strategy supplies the least-severity result for a duty finding. The municipal bench does not impose a death sentence.

### Duty bench and exhibits

A qualified player deputy present in court gets one running minute to claim a ready matter. The staff judge resumes after an unanswered invitation. A judge who disconnects during a claim has up to two running minutes to return, within the original claim limit. Incapacity or loss of eligibility returns the file to the bench. None of these timers extends a custody deadline. Remand follows the received physical instance even if another body shares the identity.

The service excludes the parties, witnesses, recorded investigators, direct interests in the article or exhibit, objectors and co-proprietors of a party's shop. Record other interests, including kinship, through the recusal procedure. A name alone is insufficient to infer a relationship.

`AutomaticExhibitReserve` defaults to zero. A positive amount in base currency units enables standing orders for the associated court office's eligible equipment. The convicted owner must have admitted use and the charge must identify the actual article. After the finding becomes final, the duty judge can issue notice for a still-undecided exhibit after one running minute. The chief may consign after the full notice period. Existing restrictions on title, protected contents, pending reviews, objections and bids apply. Staff handle any disputed case or unsold lot. This setting never takes an item out of a person's inventory.

### Using the docket

- `municipal justice docket [crime id]` displays the cases available to the participant at the court desk.
- `municipal justice answer <crime id> admit|acknowledge|dispute` files the defendant's answer in person.
- `municipal justice testify <crime id> support|dispute <statement>` records one statement from an actual witness who still recalls the event. Supporting identification requires known identity.
- `municipal justice claim <crime id>` reserves a case for an eligible judge in court. A claim expires after ten running minutes without renewal. `municipal justice reasons <crime id> <reason>` records grounds and renews the claim. Use the native `convict` or `acquit` command after claiming and recording reasons.
- `municipal justice release <crime id>` relinquishes the claim. `municipal justice recuse <crime id> self <reason>` records a judge's conflict. The stationed court notary may record another judge's conflict by ID. Witnesses, accusers, victims and recorded investigators are excluded automatically. Relatives, business partners and parties with an interest in goods must disclose their conflicts for the record.
- `municipal justice appeal <crime id> <reason>` stays a provisional finding. `municipal justice review <crime id> affirm|reverse <reason>` is available to a different qualified judge. The reserve waits one claim period before taking an appeal. If no independent review is available by the review deadline, the finding is withdrawn.
- `municipal justice signoria <crime id> approve <reason>` records an authorised Regent's referral from the court or council rooms.
- `municipal justice offer <crime id> defend|present` offers representation in court. The defendant, victim or accuser may accept the relevant offer with `municipal justice accept <crime id> defend|present`. Either party or the representative can use `withdraw` to end the arrangement. Offers expire after one claim period. Protected cases retain the senior bench’s presentation.
- A representative must be free of case, bench and enforcement conflicts. Qualification requires the configured number of distinct court-practice days or an affirmative optional character prog. The NPC-led practice route supplies these days. A completed appearance credits the participating player through the municipal service register.

Custody begins on native incarceration. Within fifteen running minutes a separate eligible officer must review the remand grounds and assign independent counsel. If they are unavailable, the prisoner is discharged on summons. Sixty running minutes is the maximum pretrial custody period. Discharge preserves the charge and bars another arrest on the same unchanged charges. A new charge can justify new custody. Bail remains available where the law permits it. A finding is provisional for four game days and an appeal has a further four game days for review. The evidence period is eight game days. Running seconds use persisted server uptime, while game days use the local financial reference clock.

### Reports and oral complaints

In a configured court, a reporter can also use the [documentary process](#documentary-proceedings) to submit commercial papers without claiming to be an eyewitness. When a reporter refers the complaint or supplies an extract, authorised investigators can inspect that file at the desk.

Use `municipal justice incidents` to list incidents you personally witnessed and still recall. At a staffed public counter or court clerk, `municipal justice report <incident id> [statement]` records a witness report even when the incident is already known. The clerk refers the genuine witness report through the native legal authority. A statement in a receipt does not itself establish guilt.

Anyone may give an ordinary oral complaint with `municipal justice complaint <statement>` at a staffed counter. Use `municipal justice complaints` to list your receipts and `municipal justice receipt <number>` to read one. The clerk requests particulars when the complaint cannot be linked to an incident. Use `municipal justice supplement <receipt> details <text>` to add information or `municipal justice supplement <receipt> <incident id>` to link an incident you witnessed. The clerk never creates a charge from free text alone. Receipts and statements are private to the reporter and the sitting bench. Public hearing and receipt emotes do not repeat statements or evidence.

Docket and custody records persist through restart. A sentenced transfer is reconciled after the native sentence is recorded. Property orders remain held during an open hearing, provisional finding or appeal. Sale still requires a separate lawful forfeiture order and the usual notice and objection process. Acquittal follows the court's existing exhibit-return workflow.

## Gaming fraud complaints

A completed, observed act of deception in a funded managed game can generate a first-hand witness account when the game has an eligible manual fraud law configured. The account records the room, game time, visible act, and whether the witness recognised the player. A description alone does not establish identity. Counters, suspicion, interrupted attempts and irregular equipment do not establish a gaming fraud charge.

A witness uses `report gaming fraud` to recall recent accounts and `report gaming fraud <number>` in the presence of an officer of the relevant authority to give one. Accounts may be reported for 30 running days. Local officers use `report gaming fraud statements [number]` to review delivered accounts. Delivery preserves the statement and does not create a charge.

An officer may use `accuse <player> <fraud law> fraud <statement number> victim <person> [reason <corroboration>]`. Specify a different player who funded the same round. If the witness described a stranger, the officer must provide an explanation of how the player was identified. The officer retains discretion and must have the usual authority to accuse. The manual fraud law must apply to the accused and victim, including its legal classes and applicability prog. The crime must fall within the authority's enforcement zone and the law's active period. The stored round and funded seat receipts must agree with the account. Multiple witnesses to the same player's act in one round cannot produce duplicate charges.

This process is separate from a complaint against the keeper for unlicensed gaming. It does not change the game's settlement or automatically award restitution. Ordinary manual fraud laws and documentary proceedings retain their existing rules.
