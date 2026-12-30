# Facility security

A facility can employ a doorman, floor staff, a patrol or a response team without operating a game. A table watcher or keeper also needs a particular table. A guard has ordinary senses, movement and combat abilities. A posting confers no police powers, key or immunity from prosecution.

## A first watch

The optional [Kickstart AI package](../Seeding/Seeders/UsefulSeeder.md) supplies a disabled example. You can also start with `security site new River House`. Use `security site list` and `security site show <number>` to find the numbers. The following example assumes site 4, an employer clan 18, its tenant property 7, calendar 1, street 201, reception 202, inner room 203 and two existing Jobs belonging to that employer. Substitute your own numbers. The tenant can instead be the named principal. Omit the property binding for a site without real estate.

Stand at reception with the principal and a contracted worker. A public facility can omit the introduction rule. A private one needs a door post, a recognisable introduction or a member of staff to vouch. A boolean introduction prog takes one character.

```text
security site employer 4 clan 18 Ada
security site property 4 7
security site entry 4 201 private
security site hours 4 1 20 3
security site introductions 4 HouseIntroductions
security site orders 4 escort defend
security site post 4 Reception door
security site route 4 Reception 203
security site profile 4 Reception required escort defend
security site worker 4 Reception Bert
security site job 4 Reception 41
```

In room 203, beside the table, configure its two distinct duties. A present NPC principal can keep their own table. A PC keeper must explicitly take responsibility. A manager can also assign a particular contracted NPC. A required post suspends new admissions and house wagers when uncovered.

```text
security site post 4 Dealer keeper table
security site profile 4 Dealer required civil
security site post 4 Observer table table
security site profile 4 Observer optional civil
security site job 4 Observer 42
security site show 4
security site enable 4
```

Use `security site disable 4` before changing the site. An edit changes the revision and invalidates old assignments and invitations. Use `security site deletepost 4 Observer` to remove a post. Under `security site post`, the other duties are `floor`, `response` and `patrol`. For a patrol, supply up to 32 room numbers with `security site route 4 Patrol 202 203`. The worker attempts each waypoint in order and returns to the station. All assigned rooms need a way back to reception without climbs or falls. Keep the public boundary outside the duty rooms. A site bound to property loses its authority when neither its employer nor its named principal holds the current lease or, while unlet, title.

## Taking a shift

| Person | How to take the post | What the employer pays |
| --- | --- | --- |
| PC | Ask locally with `security jobs`, use `security apply <number>`, accept the Job and report to the station. Use `security take Observer` for a vacancy or `security relieve Reception` to replace an NPC who is still on station. Add `confirm` to accept the keeper's potential liability. | The Job's existing pay terms. Attendance is logged. Accusations and force earn no bonus. |
| NPC | The worker needs an approved active [Employment Host contract](Employment_System.md), a matching schedule, tasking enabled and the `CanStandWatch` capability on EmploymentWorker AI. The AI editor accepts `capability watch`. | Existing contract and payroll. The duty cannot hire a worker, mint wages or authorise a payment. |
| Manager | A principal or employee with task assignment authority can use `security assign Reception Bert` on a contracted NPC present, `any` for an eligible worker or `off` to suspend claims. A keeper must be individually designated. | Assignment changes who can work. It creates no contract. |

A Job reserved for a post disappears from the public vacancies and application paths. Keep it dedicated to local hiring. Both the application and acceptance check the site, location, eligibility and guest access. Ordinary Jobs can outlast a shift. Employers remain responsible for ending employment when the work ends.

`security duty` gives the employee their instructions. `security roster` identifies uncovered posts and `security log` shows local reports. Use `security off` to hand the post back. A player chooses what to do with a call. The AI chooses and executes actions for NPCs only.

[StandWatch](../../MudSharpCore/Economy/Employment/Security/StandWatchActionStep.cs) uses one task key per post, site revision and calendar shift. Equal opening and closing hours cover the full clock. An overnight watch keeps its original window after midnight. The worker must reach the station. Assignment or a blocked journey alone supplies no cover. Relief returns the live task to the board. Manager cancellation lasts for the remainder of the shift. Other work cannot claim the same worker during the watch. An occupied watch and its guard effect are reconstructed from people actually present after a restart. PC employees sign on again.

## At the door

- Use `security introduce` in reception while the doorman can see you. An admitted visitor who also qualifies for an introduction, staff or a manager can use `security vouch <person>` with the visitor present. A vouched guest gains no right to sponsor a third person merely by entering.
- A PC on the door decides on requests using `security admit <guest>`. Pending sponsorship expires after two real minutes. Admission lasts for the current shift with a one-real-day upper bound. An invitation to sit at a game is separate.
- `security bar <guest>` withdraws service for one real day. `security readmit <guest>` lifts that exclusion and allows a fresh request. Recognition can fail under disguise. Existing claims remain payable.
- The worker guards the specified inward passage. A physical guard can miss someone and cannot watch the door from another room. Reception and the admitted route have limited property access. Private rooms outside the route and locked doors keep their ordinary protections. The route out remains available.

## From a complaint to an intervention

`security call <person> [reason]` attracts attention. Staff in the same room or within hearing through one open exit can respond. A responder goes to the reported room and has to find the right people there. A complaint cannot establish guilt. A watcher beside the relevant surface can receive a cue from the normal free-card stealth check. Only a clear sighting of an actual change can identify a person for a handling report. The watcher gets no second roll or access to hand contents. Use `security inspect <pack>` on a closed pack held in view to count it and examine backs. A missing card or mark cannot identify the culprit.

Before a [managed hand](../Items/Playing_Cards_Proposal.md#honesty-and-handling), a keeper or table watcher on duty at that surface can use `security focus <person>`. Choose one visible guest. The command reveals no private roster or cards. A seated player uses `game focus <seat>` instead. The worker must still have the post, be present, be able to see the person handling the equipment and be able to intervene. Movement breaks attention.

A clear sighting can interrupt an attempt when the terms allow it. Only a clear sighting of a completed physical manipulation can supply handling evidence for a sanction. A glimpse, a signal, a failed attempt, a dispute or an irregular count cannot. An accusation cannot stop the game clock or undo an award. Use `security call` to bring a distant guard to the scene.

Use `security leave <person>` to end service. An already funded hand can finish. Once a safe route is available the guest can walk away, acknowledge with `security comply` or explicitly decline with `security refuse`. Refusal can call a guard. The issuer can retry with `security remove <person>` if help was unavailable. Silence never authorises force. The issuer or a manager can use `security standdown <person>`. A guest can use `surrender <guard>` during an intervention. This stops the guard's response without creating custody.

Both the site and the individual post must allow an action. Choose `civil` alone for conversation, or specify one or more orders.

| Order | Limit |
| --- | --- |
| `escort` | After a valid refusal, attempt a [contested removal](../Combat/Combat_Strategy_Runtime.md#facility-escorts). Stop at the public boundary. |
| `defend` | Intervene to control an attacker during a witnessed assault. |
| `injure` or `kill` | Separate permissions. A manager present needs recent, first-hand identification by an available staff witness of committed handling and must issue `security order <person> injure confirm` or `security order <person> kill confirm`. A sighting expires after two real minutes and an accepted order consumes it. |
| `lethaldefence` | Allows lethal defence during a witnessed armed attack. A standing defence order alone does not authorise punishment. |

The last two rows require `security site willing <site> <prog>`. Supply a boolean prog taking worker, target and response text. It may refuse a particular intervention. Keep it side-effect free because willingness is rechecked. Violence can be a crime. Loss of authority or sight, surrender, a blocked route, a target leaving the premises or expiry can stop the intervention. The response limit is four real minutes for a resisting escort and two for other calls. A timeout cannot raise the level of force. Calls and immediate orders end on restart. Staff reports survive independently of [formal witness statements](Law_System_Runtime.md#gaming-complaints).

## Adding an unlicensed house

Once the site works, configure [a professional table](../Items/Playing_Cards_Proposal.md#running-a-professional-house). The house needs a supported employer reserve, an actual keeper, a separate rules revision and a local manual law. A facility can run without any of these gambling features.
