---
slug: combat-and-arenas
category: Combat
summary: Choose combat settings for players and NPCs, build a weekly novice tournament, and use spars, staff diagnostics and accelerated simulations to explain a fight.
---

# Combat and arenas

A town wants its novice fighters to make their own choices in the ring. It also needs a reserve who can fight a whole bout when only one player turns up. Both can use the same drill staff and know the same moves. The difference is who decides when to draw it, close the distance, stand up or stop attacking.

Start with the [combat settings](#choose-who-makes-each-decision). Then [build the weekly tournament](#build-the-weekly-novice-tournament), [investigate a fight with staff tools](#investigate-a-fight-with-staff-tools), or [diagnose a particular symptom](#troubleshooting).

## Choose who makes each decision

A **combat setting** is a reusable set of instructions for one fighter. Its melee and ranged strategies govern what the fighter tries at different distances. Its automation options govern which decisions the engine can make between commands. An NPC's AI can decide *when and whom* to fight, while its combat setting handles the exchanges once engaged. A global combat template, an NPC template and an arena event type are three different records. They describe a fighting style, a person to load, and the rules for a bout respectively.

Think through one exchange. Can the fighter engage that opponent here? Which moves does their body, wielded equipment or magic supply? Which does their setting allow or favour? Can they perform one now, given their stance, reach, stamina and target? The defender then has their own available responses. A preference for parrying cannot supply a usable weapon. A 100% weapon weighting cannot give a staff an attack its type lacks. Use `attacks` or `attacks <weapon>` on the wielder to see the moves and their costs. For building the staff, shield, natural attacks or messages themselves, see [Combat equipment, attacks and messages](Combat_Equipment_Attacks_and_Messages_Builder_Guide.md).

### Find, copy and assign a setting

Use `combat list` to see available settings and the Global column. `combat show <id or name>` inspects one, `combat set <id or name>` adopts it, and `combat show` displays your current one. `combat config` edits that **current** setting. To make a variant, clone first. The clone is personal and becomes current immediately. A later edit to the source does not update personal copies.

For a player's first staff bout, start from the seeded `Melee` setting. If your game uses different names, substitute the matching ID from `combat list`. These commands run as the novice.

```text
combat show Melee
combat clone Melee My Yard Practice
combat config auto_inventory no_discard
combat config auto_move manual
combat config auto_ranged manual
combat config movetotarget false
combat show
```

The novice keeps ordinary melee exchanges and defences. They decide where to move and whether to start shooting, and automatic inventory management can still ready equipment without discarding it. `combat defense dodge` expresses a preference for an available dodge. `combat defense none` clears that preference. To return to the original style, use `combat set Melee`. Guests cannot clone settings, and a game's configurable limit applies to personal copies.

An Admin can turn a prepared clone into a **global template** with `combat config global`. It is a toggle. Check `combat show` before using it, especially when editing a shared setting. `combat config availprog <prog>` accepts a Boolean prog with one Character parameter to control who can use the template. `combat config priorityprog <prog>` accepts a Number prog with one Toon parameter to rank available globals. Use `clear` to remove either prog. For example, restrict an arena reserve's template to the intended NPCs if players should never see it among their choices.

A valid saved choice takes precedence. When the character needs a default, the engine tries the **NPC template's default**, then the **race's default**, then the **highest-priority available global**. Missing priority counts as zero, and lower setting ID wins a tie. An unavailable explicit default falls through. With the relevant record open, use `npc set combatsetting <global setting>` or `race set combatsetting <global setting>`. Use `none` to clear that assignment. An NPC-specific style belongs on its template when other members of the race should fight differently. Changing the default leaves an existing valid saved selection in effect.

### Set the degree of automation

| Decision | Controls after `combat config` | Builder choice |
| --- | --- | --- |
| What to do at the current distance | `melee`, `range`, `auto_melee` | Choose a strategy for each distance. `auto_melee` toggles closing to melee when ranged engagement is unavailable. Consider how a melee-only fighter reaches their opponent. |
| What to do with equipment | `auto_inventory auto`, `no_discard`, `retrieve_only` or `manual` | Let a reserve manage its kit. A player may want help drawing or retrieving gear while retaining control over what leaves their hands. |
| Whether to move | `auto_move auto`, `cover_only`, `keep_range` or `manual`, plus `movetotarget` and `skirmish` | Moving within an exchange, chasing to another room and skirmishing out of one are separate choices. Decide which are appropriate for a ring fighter or a guard with a post. |
| Whether to fire | `auto_ranged auto`, `continue_only` or `manual`, plus `aim` | Choose who initiates ranged fire and what aim the automatic shot requires. `continue_only` suits someone who wants to initiate the shooting themselves. |
| Whether to stand up | `auto_position` and `upright` | With this command, `auto_position false` allows automated posture changes and `true` means the fighter manages posture manually. Read the confirmation. With automation allowed, `upright true` prioritises standing, while `false` first tries an attack usable from the current position. |
| What moves to consider | `weapon`, `natural`, `auxiliary`, `magic`, `psychic`, `fallback`, `stamina` | Set attack proportions, decide whether a disarmed fighter may fall back to unarmed attacks, and choose a stamina reserve. Review the displayed proportions after an edit because changes rebalance them. |
| Which moves and opponents fit the role | `require`, `prefer`, `forbid`, `classifications`, `attack_helpless`, `attack_critical` | Required and forbidden intentions can rule out every usable attack. A preferred intention weights an eligible move. `show combatflags` lists intentions. Decide explicitly when a novice opponent should be left alone. |

### Three fighters using the same yard

**The PC novice** uses the personal setting above. The seeded `Melee` itself already allows automatic inventory management without discarding, seeking cover, and continuing ranged fire. The fully manual movement in the clone is one player's choice. Another can leave cover-seeking enabled. Use a short spar to let them feel the difference.

**The NPC reserve** has nobody entering commands each exchange. Start with the seeded `Melee (Auto)`, which automates movement, inventory and ranged management. Give the reserve a wielded practice staff on its NPC template. Build the shared setting below as an Admin. On the reserve's NPC template revision, use `npc set combatsetting Yard Reserve`, submit and approve the revision, then load it. The settings select actions once fighting starts. The participant or an appropriate AI still needs to initiate the bout. [NPC templates and AI](NPC_Builder_Guide.md)

```text
combat clone "Melee (Auto)" Yard Reserve
combat config attack_helpless false
combat config attack_critical false
combat config auto_position false
combat config upright true
combat show
combat config global
```

**The gate sentry** shows why some NPCs need *less* automation. If its AI owns movement and pursuit orders, give it a separate clone. Set `auto_move manual`, `movetotarget false` and `skirmish false`. Leave ordinary attacks, inventory and standing automated if the AI expects them. Inspect `auto_melee` separately. The sentry should still be able to respond to an opponent within reach, while its posting and AI determine whether it leaves the gate. If you give that profile to a tournament reserve, decide who will close the opening distance.

**Try the settings in a spar.** Stand together, use `spar <partner>`, then `accept spar` on the other character. `combat status` shows the resulting fight. In friendly combat, `flee` requests its end. A spar can still cause wounds. To make the yard instructor accept invitations, create a `SparPartner` AI with `ai edit new sparpartner YardInstructor`, inspect its Will Spar prog and response delay, then attach it to the instructor's NPC template. `ai add YardInstructor <live-npc>` attaches it to one existing NPC. A spar is particularly useful for comparing what the **player** had to do after a disarm or knockdown.

## Rehearse protecting an ally

Start with a rescuer, an ally, and a native NPC attacker. When the NPC is attacking the ally in melee, use `rescue <ally>` from nearby. A successful attempt draws that attacker onto the rescuer. For an interruption drill, have the ally leave before the rescuer's turn. The player should receive one short reason, and the rescue should end without redirecting the attacker.

Use `guard <ally>` to set up automatic rescue while fighting alongside them. `guard interpose` adds automatic ranged protection for guarded allies. To test it directly, use `interpose <ally>`, fire a practice shot at the ally, then repeat after the interposer steps away. Keep everyone within reach for the first shot. Interposition depends on relative size, so use a larger guard or repeat the shot if necessary.

To test a dedicated NPC rescuer, use `ai edit new rescuer YardRescuer`, `ai set friend <prog>` and `ai add YardRescuer <live-npc>`. The friend prog takes two character arguments, the rescuer followed by the candidate, and returns a boolean. Use a non-static prog when the answer depends on either character. Give it one known ally and check that the NPC comes to their aid when a melee attacker threatens them. [Runtime rules](../Combat/Combat_Strategy_Runtime.md#rescue-and-protecting-allies)

## Build the weekly novice tournament

Each Saturday, Reedbank holds a two-person staff bout. Anyone can enter while their **Reedbank Novice** rating is at most 1550. The first entrant knocked down or conceding loses, and the marshal keeps a time limit. Competitors bring the practice kit issued in the yard. A reserve waits behind the ring in case a seat goes unfilled. The town can run one match each week with a single recurring event type. A bracket with several rounds would need separate matches and someone to arrange the winners' next pairings.

### Give the venue rooms and a manager

Prepare a muster room, a ring, a gallery, an infirmary, an NPC ready room and a dressing room. Assign an economic zone and currency appropriate for the town. The **arena** owns the rooms, finances, roster and manager appointments. The **combatant class** decides who may enter and which rating follows them. The **event type** defines the rules reused every Saturday. The **event ID** identifies this week's entrants, wagers and result.

As an Admin, replace the angle brackets with values from your world. The venue command calls a room a `cell`. Assign a player character as marshal so they can operate the schedule and manage the event at the venue. [Room building](Room_Building_Builder_Guide.md)

```text
combatarena edit new "Reedbank Yard" <economic-zone-id> <currency-id>
combatarena set cell Waiting add <muster-room-id>
combatarena set cell ArenaFloor add <ring-id>
combatarena set cell Observation add <gallery-id>
combatarena set cell Infirmary add <infirmary-id>
combatarena set cell NpcStables add <ready-room-id>
combatarena set cell AfterFight add <dressing-room-id>
combatarena set manager add <marshal-character-id>
combatarena show "Reedbank Yard"
combatarena close
```

The Waiting and ArenaFloor assignments are required for hosting. Observation gives spectators a place to follow the action. NpcStables can be a room for *people* such as reserve entrants. AfterFight is the usual return destination for PCs on the floor or in the muster room. Put treatment and staff within reach of the dressing room. Giving a room the Infirmary role does not treat an injury. [Hospitals and medical services](Hospital_Builder_Guide.md)

### Define entry, scoring and surrender

Use the optional Arena seeder's `ArenaAlwaysEligible` or create a Boolean prog called `ReedbankOpenEntry` with one Character parameter and the body `return true`. The town welcomes new entrants, so the class is open. The **rating limit on each side** supplies the novice restriction. Ratings begin at 1500 for a new entrant in the class and are updated for completed bouts. This admits a newcomer while giving successful regulars a reason to move up. If the town also requires guild membership, put that rule in the class eligibility prog. [FutureProg for builders](FutureProg_Builder_Guide.md)

```text
combatantclass edit new "Reedbank Yard" "Reedbank Novice" ReedbankOpenEntry
combatantclass set description A novice entered in the weekly Reedbank staff bout.
combatantclass close
arenaeventtype edit new "Reedbank Yard" "Saturday Staff Bout" 2
arenaeventtype set side 1 capacity 1
arenaeventtype set side 2 capacity 1
arenaeventtype set side 1 rating max 1550
arenaeventtype set side 2 rating max 1550
arenaeventtype set registration 15m
arenaeventtype set preparation 2m
arenaeventtype set timelimit 5m
arenaeventtype set elimination knockdown
arenaeventtype set side 1 autofill
arenaeventtype set side 2 autofill
arenaeventtype show "Saturday Staff Bout"
arenaeventtype close
```

Substitute `ArenaAlwaysEligible` for `ReedbankOpenEntry` if using the seeded prog. A freshly created type includes the venue's existing classes on each side, allows NPC signup and surrender, starts with BYO equipment and has autofill off. The two `autofill` lines above turn it on once. If adapting an existing venue, check each side and toggle any unwanted class with `arenaeventtype set side <side> class "<class>"`. An extra unrestricted class gives entrants another rating under which to qualify. Inspect existing values before using toggles such as `byo`, `surrender` and `autofill`.

**What counts as a win?** In this format, falling out of an upright position can count as a knockdown. A surrender in the live bout eliminates the entrant. With one opponent left, the arena can resolve the result. Use a staff with an appropriate unbalancing move and start both entrants upright. There is still in-game injury, and the arena does not impose a practice-weapon rule just because its name says “staff bout.” Have the marshal issue or inspect gear. BYO tracks entrants' directly carried, worn and wielded items at preparation for return after the bout. For a venue that supplies kit instead, turn BYO off and use each side's `outfit` prog to equip its participants while their normal gear is set aside.

**A points variant.** For a second weekly format, clone the type with `arenaeventtype clone "Saturday Staff Bout" "Novice Points Bout"`. Edit the copy, set `scoringprog ArenaBoxingScoring` and *then* `elimination points`. This stock scorer, if installed, gives the attacker's side one point for a landed, undefended hit to head or torso. It counts qualifying hits independently of how many wounds they make. The live points check can resolve as soon as one side leads. If the rule you want is “first to three,” use a scoring prog that withholds a unique winner until the threshold is reached. Review the cloned type's schedule before enabling a second fixture.

### Supply reserve entrants and set the schedule

In Reedbank's ready room, load one or two approved reserves with `npc load <reserve-template-id>`. Give them the Yard Reserve global setting through their NPC template, usable kit and an AI that leaves them available there. A manager standing at the arena can inspect the roster with `arena manager stable`. An NPC must be able, eligible for the class and rating range, and available to this bout. A player who signs up first gets the seat. At preparation, autofill first looks in the stables for empty seats and can then call a side's optional `npcloader` prog for the remaining places. No loader is needed for a ready reserve. After backfill, a contest with several sides needs entrants on at least two of them. Otherwise the arena calls it off and returns the stakes before issuing kit.

For a recurring fixture, the **player marshal** stands at the venue and enters the following. Supply a real Saturday date and time in the marshal's account format. The reference anchors registration at a fixed interval of seven real days. With ten minutes of registration and one minute of preparation, a meeting at 19:49 gives a live start of 20:00. `arena events` shows the live start in the viewer's time zone. An Auto row becomes a numbered fixture when registration opens.

```text
arena manager autoschedule "Saturday Staff Bout" every 7d from <Saturday date and time>
arena manager autoschedule "Saturday Staff Bout" show
arena events
```

To open advance registration for a separately planned inaugural match, an Admin can use `arenaevent edit new "Reedbank Yard" "Saturday Staff Bout" <future date and time>` and `arenaevent close` ahead of time. Use the following Saturday as the first recurring reference if the opening match is already booked. `arena manager autoschedule "Saturday Staff Bout" off` stops future creation. An existing fixture has its own event ID and lifecycle.

#### Starting at the same in-game hour

For a daylight bout choose `game` and give the local **fight start** on the venue's economic-zone calendar. The following examples are alternatives for a manager at the yard and an admin editing the event type. Replace the date with one on your calendar.

```text
arena manager autoschedule "Saturday Staff Bout" game every 7 days from 19/january/1511 09:00

arenaeventtype edit "Saturday Staff Bout"
arenaeventtype set autoschedule game every 7 days from 19/january/1511 09:00
arenaeventtype close
arena events
```

Give two formats an interval of two days each and first dates one day apart to alternate them. With a clock running at four times real speed, ten real minutes of registration and one minute of preparation, a 09:00 fight opens at 08:16 and closes entries by 08:56. Both places can fill earlier. A three-minute bout ends by 09:12. The interval must leave room for the entry and preparation windows.

Set the schedule before registration is due. The arena skips missed openings and those when the venue is in use. `arena events` marks the local game date and time with `(game)`. After a restart the next opening still follows that calendar. A bout already open for entries keeps its number and wagers. A restart after preparation begins cancels an unfinished fight and returns unsettled stakes. Changing the template affects future bookings only.

### Follow a Saturday from registration to results

1. **The novice enters.** At the venue use `arena events`, then `arena signup <event-id> 1 "Reedbank Novice"`. A second player can take side 2, or the stable reserve can fill the vacancy when registration closes. `arena withdraw <event-id>` withdraws an entry while withdrawal is allowed. Full sides can move to preparation early.
2. **The marshal stages the bout.** Preparation handles backfill and inventory, then the fighters muster and are placed on the floor for staging. Let the timers run. For an attended fixture, `arena manager phase <event-id> RegistrationOpen` or `arena manager phase <event-id> Live` can advance it through intervening phases. Check `arena events` first. Advancing early can close registration on someone still signing up.
3. **The gallery watches.** From the observation room use `arena observe list`, `arena observe begin <event-id>` and, afterwards, `arena observe stop <event-id>`. The observer remains in the gallery. Once the bout is Live, the entrants engage under the venue's rules. A PC may initiate the exchange, or the NPC's AI may do so. Simply reaching Live does not order an idle NPC to attack. A fighter conceding uses `arena surrender <event-id>` while actually fighting in that bout.
4. **The result is settled.** A knockdown or concession gives the remaining side the win. At the time limit a bout without a winner can draw. Resolving handles the result and wagers. Cleanup disengages fighters, returns tracked equipment, routes PCs to their after-fight room and returns reserves to the stables when configured. A combatant class can separately enable stable recovery or NPC resurrection. Neither policy heals the PC novice. Entrants can use `arena ratings "Reedbank Novice"` and the marshal can use `arena manager ratings` to follow the season.

### Wagers and a cancelled fixture

To sell tickets at specific rooms, edit the arena and use `combatarena set cell Betting add <room id>` for each counter or gallery. An observation room can also take bets. Removing the last Betting role with `combatarena set cell Betting remove <room id>` restores remote betting. Cancellation and collection work away from the counter.

If nobody backed the winning side or a draw, the house normally keeps the pool. Set `editstaticconfiguration ArenaRefundUnbackedPools` to `true` to return stakes in this case at every pari-mutuel venue in the world. The result still counts. Fixed-odds bets are unaffected.

A fighter conceding a points bout gives the win to the last remaining side, regardless of the score so far. The time-limit scorecard still decides a bout that goes the distance. A spectator who decides to fight must cancel any wager on that event before signing up. Opening another body for the same character leaves that restriction in place.

The clerk accepts stakes that can be refunded in the arena's change coins. Winnings are rounded down to payable coin amounts, with the original winning stake guaranteed. The arena keeps the remainder. The same payable amount applies to immediate cash, blocked payouts and collection after a restart.

Fixed odds quote a price when the bet is placed. Pari-mutuel bets share a pool whose return depends on the distribution of stakes. Choose with `arenaeventtype set betting fixed` or `arenaeventtype set betting parimutuel`. Before Live, a spectator can use `arena bet odds 1 <event-id>`, then `arena bet place 1 "<amount in local currency>" <event-id>`. The stake is collected immediately. An entrant cannot bet on their own bout. Keep funds available for winning bets. Managers can deposit physical cash with `arena manager deposit <amount>`, and bettors can inspect `arena bet list`, `arena bet history` and `arena bet collect <event-id>` for money owed. [Economic foundations](Economic_Foundations_Builder_Guide.md)

Suppose flooding closes the yard after two entrants register. The marshal can use `arena manager phase <event-id> Aborted`. This ends that fixture, clears participant and observation effects and runs participant and equipment cleanup. It leaves the weekly recurrence in place. If next week's meeting must also be suspended, turn the schedule off separately.

A bettor can withdraw their wager with `arena bet cancel <event-id>` until the bout goes Live. If the marshal aborts the bout before settlement, the arena automatically refunds the full stake on every remaining wager. A bettor who withdrew earlier receives their stake only once.

After a server restart, a scheduled fixture or one still open for registration can continue. The arena calls off any bout interrupted during preparation, staging or play and refunds outstanding wagers. If settlement had already finished when the server stopped, the winnings and losses stand. A bettor who was offline or could not receive the coins can use `arena bet list` to find the event ID, then `arena bet collect <event-id>` from anywhere outside combat.

## Investigate a fight with staff tools

Start with the smallest question the builder is trying to answer. A live spar reveals whether a PC likes deciding when to close. A bodypart report explains why a particular blow mostly reaches the upper body. Replaying an automated contest across several seeds shows whether an NPC's behaviour persists across lucky and unlucky rolls.

### Look at one live exchange

On the fighter, use `combat show`, `combat targets`, `combat status`, `inventory` and `attacks staff`. A listed attack tells you what the wielder can bring to an exchange. Its reach, target, posture, stamina and the current strategy still matter when the turn comes. Admins can also use `combat status <visible fighter>` to inspect another character's fight. For a clinch, distinguish entering close contact (`clinch start`) from leaving it (`clinch break`). For a grapple, check the body's natural attacks for initiating and extending the hold. `grapple control`, `release`, `struggle` and `breakout` let the partners experience both sides.

A **Senior Admin** can use `debug hitchance <visible target>` for the body's distribution of potential hit locations. Supply a weapon attack and facing to ask a more specific question, for example `debug hitchance <reserve> <staff-attack-id> front`. Compare against `back`, `left` or `right` if orientation matters. The report describes **where** that attack can land. It does not predict the chance of beating the defender or winning the bout.

### Compare two reserve builds with the staff simulator

The town has two equally skilled reserve templates with the same approved staff and kit. One automatically closes from range. The other has the sentry profile and waits for movement orders. To find out whether the second reserve can bring its staff into play, start them at range in a copy of the ring. Senior Admins and above can run the simulator. Use a development world. `debug combatsim` runs ordinary combat code with an accelerated clock, occupies the game loop while running, and can execute authored on-load progs with external side effects.

```text
debug combatsim new <ring-room-id>
debug combatsim add template <yard-reserve-template-id> team Yard range ranged
debug combatsim add template <sentry-template-id> team Gate range ranged
debug combatsim set seed 41
debug combatsim show
debug combatsim validate
debug combatsim run
debug combatsim report
debug combatsim transcript 1 80
```

Preflight can flag manual controls or an on-load prog. Read the reason, correct an unintended setting or loadout, and use `run force` only when the warning is part of the comparison. Production additionally requires `confirm-production` on each run. A simulation can use a copy of a loaded character with `add character <character> team <team>`. It cannot supply that player's decisions or reproduce every external relationship. It starts everyone in combat, so use a live scene for “why didn't the sentry initiate?” and the simulator for “what did it do once engaged?”

Read the **first movement and first usable attack** before the winner. If Yard did all the closing, a staff hit from Gate shows that Gate could fight once reached. It tells you nothing about whether Gate would advance on its own. Pair it with a stationary opponent to isolate that question. If both wait for input, the no-progress result is an explanation worth keeping. A weapon merely held or carried by a template may also produce a different fight from one wielded at the outset.

For a broader comparison, measure the reserve against the same opponent before and after changing one setting. Keep the source health, gear, room and starting range the same. After changing a template, approve the revision and restage the intended matchup. Run the same sequence in both configurations.

```text
debug combatsim batch 10 seed 41 step 1
debug combatsim batchreport
debug combatsim batchreport runs 1 10
debug combatsim clear
```

Compare wins, stalemates and duration together. A run that stops at a guard limit is different from a decisive finish. Individual runs retain a transcript. A batch retains compact results, so replay an interesting seed as a single run to read its exchanges. The simulator measures combat behaviour. Use the actual arena to exercise signups, scoring, surrender, cleanup or bets.

## Stop a fight or protect a room

A **Junior Admin** or above can use `peace`. Choose the command according to what should happen *after* staff leave.

| Situation | Command | Effect |
| --- | --- | --- |
| Stop a fight now | `peace` | Ends every combat with at least one fighter in the current room. That ends the whole combat, including participants in another room. A new fight can start afterwards. |
| Protect the infirmary | `peace permanent` | Adds a saved room effect checked when someone tries to engage. If a fight is already underway, use `peace` as well. |
| Allow only particular encounters | `peace permanent <prog>` | Use a Boolean prog taking Location, Perceiver attacker and Perceiver target. **True applies the peace restriction. False lets this particular room effect allow the attempt.** The engagement check considers peace at both ends. |
| Reopen the room to ordinary combat | `peace off` | Removes the room's peaceful effects. Other restrictions on engaging still apply. |

For an always-protected infirmary, stand inside it and issue `peace permanent` once. For a room that alternates between public use and supervised bouts, supply a prog that returns true whenever fighting should be blocked. Name it after the question it answers, such as `BlockYardCombatNow`. Remove an existing unconditional restriction with `peace off` before installing the conditional one. An unconditional effect would otherwise continue blocking every attempt.

Use `arena surrender` for a competitor conceding and the manager's phase command for cancelling a fixture. `peace` stops the combat itself. It does not declare an arena winner, cancel the event or settle a wager.

## Troubleshooting

| What you see | What to inspect first |
| --- | --- |
| A reserve gets a different setting from the one on its template | Check the saved selection, the template's current approved revision, the setting's availability prog and then the race/global fallback. If the character has no usable setting, use `combat list` and `combat set <id>` to select an available one. |
| Two entrants reach the ring and nobody engages | Check the event phase, the AI or player responsible for initiating, `combat targets` and peace effects in both rooms. Being on opposing sides supplies arena eligibility, not an attack order. |
| A fighter engages but spends every turn waiting | Inspect `combat status` for range and `combat show` for movement, posture, stamina threshold and attack weights. Use `attacks` with the actual loadout. Check required and forbidden intentions. In a sim, see whether preflight predicted missing manual input. |
| The sentry chases, or the reserve stays at the gate | Check who controls cross-room movement, pursuit behaviour in the selected strategy and the NPC's own AI. Inspect an actual instance. A profile appropriate for holding a post can leave an unattended entrant waiting. |
| A fighter drops kit, declines to shoot, or stays down | Inspect `auto_inventory`, `auto_ranged`, the aim threshold and `auto_position` on their active setting. Check what they can wield and whether any authored attack works from their current posture. |
| A favourite defence or staff sweep never appears | Check that the attack and defence are available for this equipment, position and incoming move, and that the fighter has stamina. The text in `attacks staff` and the simulator's first exchange are more informative than the final result. |
| A novice cannot sign up or a reserve seat stays empty | Check the player's room, phase, side capacity, class and rating cap. Check the reserve is an able, eligible NPC in the configured stables, its slot is vacant, and autofill is enabled on that side. Use `arena manager stable` to inspect who is there. |
| The gallery sees nothing, or a surrender is refused | Start observation from a registered Observation room and select the current event. For surrender, verify that the event is Live, surrender is enabled and the entrant is fighting in that arena bout. |
| The timetable is present but nobody can register | A projected recurrence has no participants yet. Look for a real event ID, a ready venue with Waiting and ArenaFloor rooms, and the RegistrationOpen phase. Another active fixture may be using the same venue. |
| The marshal stopped the fight but the event or a wager is still open | Distinguish `peace`, surrender, resolution and abort. Inspect the event phase, then the bettor's active stakes and recorded payouts. See [wagers and cancellation](#wagers-and-a-cancelled-fixture). |
