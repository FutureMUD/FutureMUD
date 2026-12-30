# Combat Strategy Runtime

Physical melee accuracy and active physical defences use the shared [blind-fighting check](Blind_Fighting.md) when current sight is inadequate. Defence chance previews apply the same formula cap and difficulty floor without learning. Existing target acquisition and move eligibility remain authoritative.

Magical defense selection runs after the ordinary strategy response. Active eligible powers compete with mundane choices; preference takes priority and mundane defense wins ties. Dedicated ranged magic uses ranged defense selection, while melee magic retains melee defense selection. Manual powers queue selected combat actions and both manual and automatic attacks revalidate before charging. See [Magical and Psychic Combat Powers](../Magic/Magic_Combat_Powers.md) for reaction modes, targeting and player controls.

Successful magic attacks can deliver a separately configured attack-context spell, including caster effects. Full magical interception prevents that payload. Magical item smashes use selected combat actions without introducing a character defensive response for the item; their costs, target validity and payload compatibility are checked again at resolution.

Native melee target damage retains both the attacker and exact weapon item as its actor/tool origins, including ordinary dodge/helpless-defense resolution with weapon wear enabled or disabled. Persisted wounds can therefore identify the actual causing weapon. This provenance does not alter damage, pain, stun or weapon-wear formulas.

Natural, worn and spell armour preserve the incoming tool origin on absorbed and passed-through packets. Armour calculations continue to apply their configured dissipation, absorption and type transformations; they do not replace the identity of the causing weapon with the armour item.

Saved `CombatTempoStatus` effects multiply a character's native recovery delay after the recovery expression and global speed multiplier. FutureProg creates them with `addcombattempoeffect(character, multiplier)`, accepting finite multipliers from 0.1 through 10. An identical multiplier is not added twice; distinct applicable multipliers multiply. They do not alter movement, attributes or damage. Armageddon's starting Slow flag adds a multiplier of 2 alongside its separate movement-delay effect; Godspeed retains its movement-only adaptation.

`CombatFrenzyEffect` is a saved, timed, body-scoped effect for reusable rage-like states. FutureProg creates, queries and removes it with `addcombatfrenzyeffect(character, seconds, offenceBonus, defenceBonus, meleeDamageBonus, hungerMultiplier)`, `hascombatfrenzyeffect(character)` and `removecombatfrenzyeffect(character)`. Its configurable check bonuses distinguish offensive and defensive checks; fixed damage bonuses apply to physical armed and natural melee, and its need modifier applies to hunger only. While active, it implements the native rage restrictions (no flee/truce), blocks sitting, lying down and sleeping, enables no-mercy behavior, and prevents stun unconsciousness without preventing pain pass-out or death. The effect expires when its duration ends or the owning character reaches zero stamina, and does not apply after switching away from its source body.

## Scope

This document describes the current runtime behaviour of the built-in `ICombatStrategy` implementations. It is intended as a practical reference for maintainers and AI agents auditing combat behaviour, especially around cases where a strategy may otherwise choose no move.

The strategy contract lives in `FutureMUDLibrary/Combat/ICombatStrategy.cs`. Concrete strategies live in `MudSharpCore/Combat/Strategies`.

## Shared Contract

Ordinary automatic melee weapon selection can also offer a configured [Dual Wield double attack](./Dual_Wield_Double_Attacks.md). The frozen pair attacks one target, uses each weapon's skill and a fresh defence per strike, stages both attack difficulties with one coordination check, charges only executed children and schedules one recovery. Existing dual-only profiles remain single-hit attacks. Upgraded worlds stay disabled until their dedicated coordination check is bound and the feature is enabled.

Every strategy exposes:

- `Mode`: the `CombatStrategyMode` represented by the strategy.
- `ResponseToMove`: a defensive or reactive move against another combat move.
- `ChooseMove`: the active move to perform on the combat tick.
- `WillAttack` and `WhyWontAttack`: policy gates around attacking helpless, critically injured, or disarmed targets.

`StrategyBase.ChooseMove` runs the shared active-move pipeline:

1. Core blockers: blocking combat effects, missing combat settings, active movement, unconsciousness, and paralysis.
2. Obligatory moves: wake from sleep, execute selected manual combat action, automatic standing when the combat setting prefers being upright, rescue setup, and rescue moves.
3. Vehicle-boundary action: board an occupied surface-water craft or select an aquatic hull assault when the target is aboard and the attacker is an unsupported swimmer.
4. Inventory moves: retrieve or wield preferred weapons and shields when inventory automation permits.
5. Combat movement: break clinches and perform strategy-specific movement.
6. Attacks: strategy-specific attack selection.

Returning `null` intentionally idles the combatant for a short combat tick. The audit goal is to reserve that for genuine blockers, manual-control decisions, or fully unavailable actions rather than missed fallback logic.

When two characters accept a spar, their initial distance and strategies follow the same rules as mutual engagement. A colocated pair begins in melee unless both prefer a ranged start and neither has a hold on the other. Each uses their own preferred strategy for that distance. In melee, either participant can retain aim only at the opponent with a weapon that can fire in melee.

Target acquisition can raise `NoNaturalTargets` and end a spar immediately through an NPC truce response. Status checks return false when the character has left that combat. The original turn must not remove a participant twice, use a replacement target for cleanup, or schedule another turn for a departed character.

Automatic position management uses `ICharacterCombatSettings.PreferToStandOverAttacking`, which defaults to `true`. When true, a combatant who can stand and afford the standing move does so before automatic attack selection. When false, the shared strategy pipeline tries the strategy's normal attack selection first; a real attack is used from the current position, while no attack or a `TooExhaustedMove` falls back to standing. If standing is unavailable, the normal attack pipeline still runs. Manual position management disables both automatic standing choices. Builders and players configure this with `combat config upright <true|false>`.

A deliberate `stand` or other posture change in combat takes a turn. If the fight ends before the action, or the action is blocked by opposition, injury, movement, or exhaustion, the player gets one explanation. Automatic position selection stays quiet when it cannot proceed. An absent, helpless, or exhausted response leaves the move unopposed. An active response from an opponent still in the fight prevents the change. An aborted posture change costs no stamina.

## Surface-Water Vehicle Boundaries

An unsupported swimmer at the water surface cannot use an ordinary contact attack, clinch, grapple, charge, or move-to-melee action against an occupant of an intact surface-water vehicle. Ranged attacks remain legal and resolve the occupant slot's directional vehicle cover. Occupants of the same vehicle bypass its cover and contact boundary.

The shared AI action depends on `PreferTerrestrialCombat`:

- `true` attempts a normal, stationary-vehicle boarding preflight and uses a two-second combat boarding move costing 5 stamina. The move revalidates before boarding and does not charge stamina when that revalidation fails.
- `false` considers only an authored `AquaticVehicleAttack` natural attack for this boundary. The attack targets the exterior item, makes one natural-attack roll, inflicts no hull damage, ignores slot cover, and gives every current occupant an independent boat-stability check.

Players who use `embark` during combat queue the same boarding move, including any explicitly selected slot or access point. Out-of-combat boarding remains immediate. An authored aquatic assault can likewise be selected through a manual combat command targeting an occupant; resolution redirects the move to that occupant's vehicle exterior.

Boat-stability difficulty is authored per occupant slot. Successful unbalance, knockdown, push, pull, throw/takedown, and aquatic hull-assault effects stage that check from the causing move's success. Failure force-disembarks the occupant into the craft's cell and layer, clears close-contact state, and uses swimming posture. Passing an exit- or layer-forced-movement stability check keeps the occupant aboard and suppresses the otherwise independent relocation. A fresh MUD seeds `BoatStabilityCheck` as equal parts Dodge and Athletics; upgraded worlds whose automatically created dedicated check still has a constant, parameterless expression explicitly fall back to `GenericSkillCheck` with Dodge/Dodging/Athletics when available.

Ranged cover is independently authored for attacks from the same level, above, and below. A surface swimmer attacking an occupant is classified as below even though both use `GroundLevel`. When personal and vehicle cover both apply, only the stronger cover is used; equal difficulty prefers hard over soft cover, and an exact tie preserves personal cover. Vehicle cover intercepts use the exterior as the narrative provider but never transfer damage to the hull in this slice.

## Shared Defensive Behaviour

`StandardMeleeStrategy` is the broadest defensive implementation. It can respond to:

- melee and natural weapon attacks with block, parry, dodge, desperate versions, or helpless defense;
- ranged weapon attacks with shield block, ranged dodge, exhaustion, or helpless defense;
- clinch attempts, break-clinch attempts, grapples, and magic attack powers;
- movement into melee by allowing the move unless a derived strategy overrides it.

The racial `CanDefend` flag suppresses ordinary defensive reactions but does not bypass strategy-specific
responses to an opponent's `BreakClinchMove`. A standard melee strategy still answers that move with a
helpless defense, preserving the former uncontested escape behaviour, while a clinch strategy may contest
the escape when its existing posture, stamina, mounting, consciousness, and blocking-effect checks allow it.
The contest continues to use the normal `ResistBreakClinch` check, so a low or zero defensive trait makes the
holder weak without being an absolute substitute for the standard strategy's helpless response.

`RangeBaseStrategy` handles ranged defenses, receive-charge opportunities, and ranged-natural defenses. It delegates melee magic power attack defense to `StandardMeleeStrategy`; ranged magic uses ranged block/dodge coverage. Ranged strategies normally rely on the melee-range setter to switch them to their preferred melee strategy once melee range is established.

`WardStrategy` tries a ward before standard defense. Starting a clinch, melee weapon and natural strikes, and melee magic attack powers can draw a ward from a defender with stamina and a usable warding weapon or unarmed ward attack. The temporary `WardBeaten` effect suppresses another ward during the same exchange. The Combat Seeder supplies general `WardDefense` and `WardCounter` messages. Attack-specific messages remain eligible for their linked attack.

The exchange keeps the same attacker, defender and bodies in reach. A holding ward ends the strike. A beaten or unusable ward can hand off once to a valid defense from the same defender. Losing the warding weapon removes the ward and its counter from the rest of the exchange. Losing the target ends the exchange with one short message. The defender pays one response cost. A rolled ward takes that cost even when the exchange continues to a fallback. If the ward becomes unavailable before its roll, the fallback supplies the cost. A fallback block following a rolled ward carries no additional stamina surcharge. The existing free ward counter uses the same weapon and reach checks.

## Shared Attack Behaviour

Melee-family strategies select active attacks through this order:

1. Fixed combat actions such as coup de grace or fixed move-type effects.
2. Stamina gate via `MinimumStaminaToAttack`.
3. Weighted attack-mode roll: weapon, natural weapon, magic, psychic, then auxiliary.
4. Weapon/natural/magic attack selection constrained by combat settings, allowed classifications, preferred/forbidden intentions, stamina, target type, and current melee or clinch state.

Natural attacks use their authored required position states as the authority for whether they are usable. The configured attack bodypart must also still be present on the current body and usable; severing a limb therefore removes attacks bound to its downstream parts. The automatic melee strategy does not add an upright-only eligibility restriction, so a prone or sprawled combatant can use attacks explicitly authored for that position. Whether that attack is preferred over first standing is controlled by `PreferToStandOverAttacking`; the default preserves upright-first combat while attack-first settings support creatures that are intended to fight effectively from the ground.

A weapon-associated attack may optionally specify a target bodypart shape. Such an attack is usable only against a body with an externally hittable part of that shape, and attack resolution selects one of those matching parts. Attack and defense checks, armour, damage, and recovery otherwise resolve normally.

`SwordAndBoardOnly` is the engine's existing handedness term for weapon-and-shield fighting. A one-handed melee weapon can now select `SwordAndBoardOnly` attacks when the attacker also has a separately wielded shield, and ordinary `OneHandedOnly` attacks remain available in the same loadout. This is what lets shield-line spear attacks coexist with the normal spear thrust suite instead of replacing it.

Auxiliary moves are selected by shared strategy code through `AttemptUseAuxilliaryAction`. The move list comes from the attacker's race combat actions and is filtered by position, intention requirements, forbidden intentions, usability prog, target, and stamina. If the selected channel has authored moves but the actor is too exhausted to pay for any of them, the strategy returns `TooExhaustedMove`.

Weapon attacks, natural attacks, and auxiliary actions with `MaximumTargets` greater than one are wrapped by `MultiTargetCombatMove`. Ordinary melee secondaries must be hostile combatants currently targeting the assailant at melee range; ranged-natural secondaries may ignore melee spacing but must be visible and within the authored range. Each victim receives an independent defense and effect resolution while the attacker pays stamina and recovery once. `PullToMelee` and `PullToMeleeUnarmed` are the intentional spacing exception for colocated hostile targets and are considered by ranged strategies when closing contact. A successful pull hit must also win an opposed `ForcedMovementCheck` versus `OpposeForcedMovementCheck` at the attack's resist difficulty before it establishes melee range.

`StandardMeleeStrategy` now includes `AuxiliaryPercentage` in the normal weighted roll while keeping the old melee fallback: if no weighted channel produces a move, it may still try an auxiliary move before idling. This preserves older custom combat settings that left auxiliary probability at zero but relied on auxiliary moves as a last resort. Ranged-family strategies also include `AuxiliaryPercentage` in their weighted roll, but they retain the ranged no-move fallback when no ranged, natural, magic, psychic, or auxiliary channel is selected.

Ranged-family strategies select active attacks through:

1. Weighted attack-mode roll.
2. Ranged weapon firing, aiming, readying, reloading, or loading when ranged automation permits.
3. Ranged natural attacks when configured or when fallback-to-unarmed is enabled.
4. Optional shift to `FullAdvance` when the combat setting says to move to melee if no ranged engagement is possible.

Ranged-natural candidates are filtered against their authored `RangeInRooms` before selection. The same
range contributes to the opponent-threat calculation used when deciding whether a combatant can freely
leave combat. Natural attacks can resolve against supported character or item combat targets, and
`SwooperStrategy` only begins a breath swoop when it can make a bounded one-exit ingress or a legal layer
transition; it restores the starting cell and layer after resolution.

Ranged firing normally reveals a hidden firer when out-of-combat fire engages the target. The exception is explicit weapon capability: `IRangedWeapon.CanFireWhileHidden` defaults false, and only weapons such as blowguns opt in. When that flag is true, `fire` passes `preserveHide` through `Engage` and `JoinCombat`, which skips removing `IHideEffect` while still removing other combat-start effects. This does not make the firer permanently undetectable; blowgun output uses the normal obscured-emote path and observers can still identify the firer if their perception allows it. Blowguns only reach this path if the component can ready/fire normally, which includes having active breath and an uncovered mouth.

## Condition Maintenance In Combat

Combat equipment can opt in to shared condition maintenance through its component prototype. Legacy XML and new prototypes default off. When enabled, melee weapons, shields, armour, thrown weapons, bows, crossbows, slings, blowguns, lasers, firearms, internal-magazine firearms, bolt-action firearms, and muskets lose a small formula-driven amount of `IGameItem.Condition` after a resolved combat use.

Use-loss is applied after resolution, so the attack, block, parry, shot, warding counterattack, or absorption event uses the item's pre-use effective quality. Low condition lowers effective `GameItem.Quality` through `IAffectQuality`; it is not a combat-only quality side channel. This means damage formulas, ranged accuracy formulas, armour absorption quality, musket jam/misfire formula inputs, and other quality-aware systems all observe the same degraded quality on later uses.

The default use-loss formulas are small: `0.00025` for melee attacks, parries, warding weapon uses, and armour absorption events; `0.0005` for ranged firing and shield blocks. Hybrid weapon and shield profiles branch on `usekind`, so a bow, gun, thrown weapon, or shield used in melee consumes the melee default rather than the ranged or block default. Armour loses condition only when it participates in absorbing damage, not merely because it is worn.

Muskets still evaluate their direct `condition` jam and misfire formulas before the shot's condition loss is applied. Modern firearms only receive the shared effective-quality degradation in this slice; no new jamming or misfire mechanic is introduced for them.

## Manual Combat Commands

After a manual action initiates engagement, the actor must still have a combat session containing the target. If the session has ended or the target has left it, resolution refuses the action before selecting a move.

The explicit `backstab [target]` command selects a weighted, usable weapon or natural backstab attack against a rear-facing target or through an unused unseen opening. That opening is captured at encounter start before concealment removal and is consumed by the first actual attack attempt, including a miss. Backstabs use normal attack defenses and damage formulas; optional victim resistance, reel, advantage, penetration, and worn-armour bypass settings are authored on the attack. See [Backstab Attacks](./Backstab_Attacks.md) for builder syntax and resolution details.

Manual combat commands are builder-authored `ManualCombatCommand` rows that register verbs such as `kick` or `bash` without hardcoding a command method per move. The loader brings them in after weapon attacks, auxiliary actions, FutureProgs, and dynamic magic verbs are available. Startup registration validates the primary verb and aliases against existing command trees and already-claimed manual words; invalid or colliding aliases are skipped with console warnings instead of preventing command loading.

The player and NPC syntax is `<verb> [target]`. Version 1 is combat-only, targets characters only, rejects self-targeting, and uses the actor's current combat target when no explicit target is supplied. `CombatModule.ManualCombatGeneric` pre-validates the request with `ManualCombatCommandResolver` and then queues a `SelectedCombatAction`; the selected action resolves the binding again at execution time so race actions, stamina, target state, position, and usability progs are checked against the live combat state.

`ManualCombatActionKind.AuxiliaryAction` requires the actor's race to currently expose the bound auxiliary action through `UsableAuxiliaryMoves`, then queues an `AuxiliaryMove` or its multi-target wrapper. `ManualCombatActionKind.WeaponAttack` scans ordinary melee weapon, active implant, active prosthetic, and natural attack sources in the combat setting's melee attack order, then creates the matching move through `CombatMoveFactory`. Direct-damage manual commands such as `kick` therefore use existing weapon or natural attack machinery, while knockdown or target-delay commands such as `bash` use auxiliary effects like `positionchange` and `targetdelay`.

The move's existing `BaseDelay` remains the actor's combat recovery. Manual command cooldowns are optional command-delay effects only; they block the configured primary verb and aliases for a repeat attempt but do not replace combat scheduler timing. Victim delay, knockdown, stamina drain, and other target-side consequences remain data on the bound auxiliary action or weapon attack.

Manual auxiliary commands require a visible, colocated target on the same room layer and a current melee engagement between attacker and target. The resolver checks this before queuing. Auxiliary move execution rechecks physical melee reach before applying effects, including secondary targets; existing engaged melee combat can continue after sight is lost. A target leaving reach while a command is queued cannot receive a remote bash or other auxiliary control effect.

NPC strategy integration does not add another percentage bucket. Existing weapon, natural, and auxiliary percentages still decide the action category. When a candidate action has one or more NPC-usable manual command bindings, the underlying action's normal weighting is multiplied by the highest applicable manual-command multiplier. The default comes from `ManualCombatCommand.DefaultAiWeightMultiplier`, and per-style overrides are persisted in `CharacterCombatSettings_ManualCombatCommands` through `combat config manual <verb> <multiplier|off|clear>`. A missing override row means the command's default multiplier applies.

## Facility escorts

A [facility officer](../Economy/Facility_Security.md#from-a-complaint-to-an-intervention) ordered to escort someone uses normal engagement, positioning, stamina, initiative and defence. The NPC can try one opposed shove at the designated public exit. A successful shove also tells the displaced character what moved them. A blocked or resisted attempt gives no automatic displacement.

Elsewhere, or after an unsuccessful shove, the guard closes to melee, clinches, initiates a grapple and extends it until control is complete. Control-only selection avoids a takedown or an unrelated damaging attack. Grapple size adjustments use the two participants and their world settings. Once out of melee the guard converts the hold into an ordinary drag and moves one exit at a time. A guest can resist or escape. Closed doors, movement policy, the ability to cross and the guard's hauling limits still matter.

Release the drag at the public boundary. Stop on surrender, withdrawal, expiry or an invalid route. A withdrawing guard must not reacquire the guest and resume ordinary attacks in the same encounter. Deliberate punishment and armed defence are separate, explicitly permitted orders limited to the identified opponent.

## Rescue and protecting allies

Use `rescue <ally>` to try to draw one nearby melee attacker onto yourself, or `rescue none` to stop. You can join your ally's fight from nearby. Resolution checks that you are standing and can act, that the ally is still within reach in the same fight, and that the chosen attacker is still attacking them in melee. A manual attempt that becomes impossible ends with one brief reason. A successful rescue turns that attacker onto you and keeps the existing brief restriction on targeting the ally again.

Use `guard <ally>` to try to rescue an ally automatically while fighting alongside them. `guard interpose` toggles automatic ranged protection for your guarded allies. For direct protection, `interpose <target>` shields that target from ranged fire and repeating the target removes that protection. Automatic interposition checks the same reach and capacity as direct interposition. It also requires the original guard order and an incoming ranged threat. When you step away, can no longer act, or enter melee, the associated ranged obstruction stops applying. Changing a guard order only clears protection from that order.

The NPC Rescuer AI uses its configured friend prog to choose an ally in melee danger and starts the same rescue attempt. Automatic attempts that lose their opportunity end quietly.

## Ranged strategy settings and cover

Use `combat config melee` and `combat config range` to list the choices for each slot. Both accept the displayed names and the strategy identifiers. The same slot rules apply to saved settings. `Full Skirmish` is a melee preference and can be selected with `combat config melee Full Skirmish`. Older invalid selections still load as the standard strategy for that slot.

`cover` picks suitable nearby cover, `cover move` requires cover that can be used while moving, and `cover <target>` selects a specific nearby provider. Automatic cover strategies use the same availability, capacity and posture checks. They can prefer cover high enough to use their ranged weapons. A manually queued attempt keeps the selected provider and rechecks it when the action resolves. If it is gone, full, or the character cannot use it, the player gets a short reason and spends no stamina. Automatic cancellations stay quiet.

A weapon's configured minimum firing position applies to `fire`, including a queued shot. A rider counts as upright for firing, so a stock bow still works from the saddle. If the character has taken cover below the weapon's minimum position, they must rise high enough or switch weapons. A shot refused for posture spends no ammunition or firing stamina. The [vehicle cover rules](#surface-water-vehicle-boundaries) determine the effective protection when both personal and slot cover apply.

## Closing to melee

`engage [<target>]` is a controlled approach with normal defences and the lower stock stamina cost. A personal `charge [<target>]` uses 85% of the approacher's calculated pursuit time against a skirmisher and spends the charge stamina cost. A skirmisher who escapes or a braced weapon that wounds the charger stops a personal charge and gives it Hard recovery with a base delay of 1.5. A defensive shot and the approach have their own outcomes.

A successful personal charge gives the next melee strike against the charged opponent the `OffensiveAdvantageFromCharge` attack-check bonus, which defaults to 6. The strike uses it even on a miss. The opening ends if the attacker changes targets, leaves melee, or leaves the fight. A further charge replaces any existing personal opening. Mounted, vehicle, and authored behemoth impact charges use their existing impact rules as the payoff. A personal charge between two occupants of the same vehicle works like an on-foot charge.

The queued commands keep the opponent chosen at entry. The approach checks that the same participants, combat, physical reach, and mount or vehicle roles still apply before changing melee range. If the approach is cancelled before it starts, the player gets one explanation and spends no stamina. If a skirmisher keeps their distance, the move displays its failure message and both stay at range. Unavailable automatic attempts stay quiet.

Stand-and-fire and skirmish-and-fire resolve a shot against the character who approached. The approach can succeed even if the shot misses, and a skirmisher can keep their distance even if their shot is interrupted. `engage` allows the approacher their normal ranged defence. `charge` exposes the approacher to the shot without that defence.

The defender pays the weapon's normal firing cost once the weapon commits to the shot, including a miss. A defender who attempts to skirmish also pays the ordinary skirmish cost, whether or not the approacher catches them. If the defender loses the selected weapon or a clear shot before firing, they receive a brief message. They keep the ammunition and only pay for any skirmish they already attempted.

With Fire and Advance, the approaching character takes the shot. The strategy selects the move when the character can afford the configured `FireAndAdvanceToMeleeStaminaCost` movement cost and the readied weapon's firing cost. A skirmisher can contest the approach, then defend against the shot if they can afford both responses. Reaching melee and landing the shot are separate outcomes. Falling short can still leave a valid shot, and losing the shot after advancing preserves the movement already resolved. The character pays the firing cost and uses ammunition only when the weapon commits. An interrupted shot gives the approaching character one lost-shot message. The game reports falling short or reaching melee if that still describes the encounter.

## Fleeing and pursuit

The stock escape and pursuit checks use the runner's movement skill plus half their Veterancy score. Mounted and unmounted movement checks both run at Normal difficulty. In `CombatMovementSpeedExpression`, `baseSpeed` is an elapsed time and `degree` ranges from −3 to +3. With the default formula a major success takes 70% of the original time and a major failure takes 130%. Faster pursuers can make the separate melee breakaway harder. Duration alone does not settle that contest.

`flee` toggles the intent to escape. In a friendly spar it requests a truce. In a hostile fight, an opponent still in melee can stop a breakaway. Breaking away clears the melee and clinch relationship. The character may still be fighting at range and can attempt a further retreat on a later turn.

The game counts an exit retreat once movement actually starts. Crossing the exit uses the normal movement checks, so a door closed during the crossing can still stop it. An actual traversal reports `CharacterEscapedCombat`; the usual combat range and pursuit rules determine when opponents disengage. Retreat inside a route room can create distance within that room. Pursuers can follow a retreat through the chosen exit according to their combat settings. An opponent set to stop only can contest the melee breakaway.

If a pursuer stops the attempt or there is no usable exit, the player gets a brief explanation. The escape intent stays active so it can retry when the situation changes. The same obstacle does not repeat the explanation on every combat turn. A blocked crossing uses the normal movement message for its cause.

## Strategy Rundown

### StandardMelee

The general melee strategy. It handles automatic weapon and shield loadout, normal melee attacks, natural attacks, weighted auxiliary attacks, fixed attacks, coup de grace, legacy auxiliary fallback, and fallback between normal melee and clinch when only one range has viable attacks.

Expected active no-move cases: no target, combat policy refuses the target, stamina below minimum, fully manual inventory or movement, no viable attack and no fallback.

### Ward

A melee strategy that prioritises reach control. It uses standard melee active attacks but attempts `WardDefenseMove` before ordinary defense where possible. Its weapon fitness prefers weapons with ward-free attacks.

Expected active no-move cases mirror `StandardMelee`.

### Clinch

A melee strategy that tries to enter and fight in clinch range. It starts a clinch when upright, not cooling down, and able to clinch the target. Once clinching, it rolls between clinch weapon attacks and unarmed clinch attacks. It suppresses the base clinch-breaking behaviour because clinch is the desired state.

`clinch` toggles the stance. `clinch start` makes one attempt against the current melee target and adopts clinch stance if it succeeds. `clinch break` makes one attempt to get free, choosing the current target if they are a clinch partner. A successful escape also takes the character out of clinch stance. A queued attempt keeps the selected opponent and reports once if the opponent leaves reach or another blocker prevents the attempt. The regular stance waits quietly between opportunities.

Starting a clinch supports unopposed, helpless, dodge, ward, and magical responses. Beating a ward also beats the mundane follow-up to a clinch attempt. A magical follow-up can still contest it. Breaking a clinch supports unopposed, helpless, magical, and a clinch-strategy response that contests the escape. An unsupported or mismatched response cancels the attempt safely. Clinch resolution rechecks the captured opponent through defensive responses and combat-message progs before applying effects. Cancellation before a contest consumes no stamina and does not apply a clinch or cooldown.

Clinch attempts and contests use the world's combat messages when available. They have built-in narration for worlds that lack a matching message.

Each pairwise clinch expires when either linked participant leaves combat, including departure caused by death or incapacitation. Every direct clinch-removal path also runs the effect removal lifecycle so that both participant event subscriptions detach immediately. Other clinches in a multi-holder combat remain independent.

If it discovers it has no viable clinch attacks but has viable normal melee attacks, it switches back to `StandardMelee`.

### GrappleForControl

A clinch strategy that attempts `InitiateGrapple` and then extends the grapple across available limbs. Once multiple limbs are controlled, it may attempt takedowns unless trip intentions are forbidden.

Takedowns normally bring both combatants down. A `TakedownMove` attack with a standing finish releases the attacker's hold before a successful throw so the target's fall does not pull the thrower down. A failed check still brings both down. Target displacement, damage, costs and arena rules are unchanged. The optional `Standing` value in the attack's `AdditionalInfo` survives edits and cloning. Missing or unrecognised values retain the standard finish.

`grapple` toggles the grappling stance and `grapple control` selects it explicitly. Starting and extending grapples support helpless or absent responses, dodge, counter-grapple, and magical defense. The move checks that the opponent is still within reach and that the same hold and any selected limb are still available before it applies control. An unusable response or interruption cancels that attempt. Automatic grappling stays quiet when a move cannot go ahead.

`breakout` queues an attempt against the holds in place when the player gives the command. `struggle` also keeps the grapple it was queued against. A held character can take either escape action during their combat turn without selecting an opponent. If none of the original holds remains by their turn, the player gets one explanation and the cancelled attempt spends no stamina. `release` ends the holder's grip. Removing either effect clears its paired effect and event subscriptions. A valid grapple may continue outside combat, including after the grappler has subdued the opponent.

Fresh stock checks give the captive a minimum base target of 10 for `struggle` and `breakout`. Difficulty, stamina, strength and the opponent still matter. Initiating, extending or defending a hold uses the configured grappling skill without that minimum.

Breakout strength uses `BreakoutAttackerStrengthExpression` and `BreakoutDefenderStrengthExpression`. The runtime reads the legacy stock attacker formula with its missing closing parenthesis repaired in memory. Builder-authored formulas keep their configured values. A formula with a syntax error cancels the attempt before stamina is spent.

### GrappleForIncapacitation

Extends `GrappleForControl`. As more limbs become controlled, it increasingly prefers wrenching grappled non-head limbs over extending control.

### GrappleForKill

Extends `GrappleForIncapacitation`. As control improves, it prefers lethal grapple follow-ups such as wrenching or strangling when the matching limb state exists.

### MeleeShooter

A melee strategy that can fire melee-capable ranged weapons before falling back to normal melee. It only considers ranged weapons whose weapon type is fireable in melee.

### MeleeMagic

A melee strategy that attempts configured magic or psychic attack powers when those weighted channels are selected. If no legal power exists, it falls back to weapon attacks.

### FullDefense

A melee strategy that keeps standard defensive reactions and obligatory/inventory/movement handling, but performs no active attacks. It currently does not attempt auxiliary defensive actions.

### Skirmish

A melee-range avoidance strategy. It skirmishes in response to `engage` and `charge`. A defender with a readied weapon already in hand can also shoot if they can afford both the movement and the shot. On its own turn, if engaged in melee or threatened by a melee attacker, it flees from melee range unless super-raging.

### FullSkirmish

Currently inherits `Skirmish` behaviour directly. The distinction is mostly exposed to movement resolution, where full skirmish is harder to catch.

### Flee

A strategy that tries to leave combat or break melee contact. It will not flee while rage effects are present, while grappled, or while being dragged. It still uses standard defensive reactions and skirmishes against incoming melee approaches when possible.

### StandardRange

A cover-seeking ranged strategy. It prefers a ranged weapon loadout, seeks usable cover when not in melee, stands only when needed for the selected ranged weapon, and uses the ranged attack pipeline.

### FireNoCover

A ranged strategy that fires without seeking cover. It can stand-and-fire against a charge and otherwise uses the ranged attack pipeline.

### CoveringFire

Currently a plain `RangeBaseStrategy` with no cover-seeking or special covering-fire active behaviour beyond the shared ranged pipeline.

### FullCover

A cover-seeking ranged strategy that seeks cover and otherwise inherits the ranged attack pipeline. Despite the name, it may still attack if its combat settings include attack percentages.

### FireAndAdvance

A ranged-to-melee strategy. It may aim or fire while advancing, moves across cells toward the target, changes layers to reach a target in the same cell, fires-and-advances into melee when possible, then charges or moves into melee.

### CoverAndAdvance

A cover-seeking ranged-to-melee strategy. It requires moving cover, manages body position around cover, moves across cells or layers toward the target, and moves into melee without charging because charging would leave cover.

### FullAdvance

A pure movement strategy for closing distance. It ignores ranged weapon use, changes position as needed, moves across cells or layers toward the target, then charges or moves into melee. It performs no active ranged attacks.

### MountedCharge

A shock-combat strategy for primary riders and controlled-vehicle occupants. At range it selects the normal charge move, which becomes a domain-aware opposed mounted charge when a valid conveyance context exists. Controlled vehicles can initiate this colocated charge without requiring the seated controller to pass the ordinary walking-position gate. Against an incoming mounted charge, a mounted defender attempts a counter-charge; otherwise it inherits the usual receive-charge and melee defenses.

### MountedSkirmish

A mounted ranged strategy derived from `Skirmish`. Against an incoming mounted charge it uses an opposed mounted evasion while it still controls a mount or vehicle. Winning preserves ranged separation and defensive advantage; losing lets the attacker establish melee and resolve its mounted impact. When no mounted context exists, it falls back to ordinary skirmish behaviour.

### MountedHitAndRun

A repeated-pass strategy derived from `MountedCharge`. It charges while at range, then attempts `MountedDisengageMove` once in melee. That disengage opposes the conveyance's domain charge check against the target's mounted-charge defense; success clears mutual melee range without ending combat, while failure leaves the combatant committed and gives the target offensive advantage.

The full domain, check, attack, and seeder contract is documented in [Mounted Combat](./Mounted_Combat.md).

### Swooper

A ranged-family strategy for flying creatures. It can take flight automatically when movement management permits, change layers toward a same-cell target, skirmish against incoming melee approaches while airborne, and prefer breath swoop attacks when flying and offset from the target by room or layer. Otherwise it falls back to the shared ranged attack pipeline.

### Drowner

A melee-family predator strategy for aquatic ambushers. It behaves as `StandardMelee` against targets that innately do not need to breathe or can breathe the relevant local water fluid. Against air-breathers, it looks for authored forced-movement attacks that can pull or shove the target into an underwater layer in the same cell or through an exit into adjacent water. Once the target is underwater, it delegates to `GrappleForControl` so the victim is held there rather than repeatedly repositioned.

Expected active no-move cases: standard melee blockers, no local underwater layer or adjacent water exit, no authored forced-movement attack for the current range and destination type, or hard movement rules rejecting the destination.

### Dropper

A melee-family flying predator strategy. It behaves as `StandardMelee` unless the combatant has current flight capability, can lift the target and both participants' carried equipment, and is colocated with the target. Already-airborne predators remain eligible. It attempts to establish a controlled grapple, then uses authored forced layer-pull attacks to carry the target to the next higher viable layer. Each carry uses the authored move's stamina cost and rechecks control, burden, flight and movement blockers. When no higher viable layer exists, or carrying becomes impossible, it releases the grapple so the existing fall system handles the drop.

It retains its clinch while establishing control. A controlled victim shares the capable carrier's support against falling; releasing the grip removes that support without granting the victim a flying or climbing posture. Tree and water pulls set the carrier's appropriate posture. Both `Dropper` and `Drowner` are also valid approach modes, so saved stock settings survive loading before melee starts.

Both strategies approach before making ordinary melee attacks and reject stale melee contact across layers, while retaining the existing standard fallback for item targets. A flying dropper descends in flight through intervening tree layers. Relocation passes the requested layer to cell entry for the carrier, victim and any accompanying riders; a held victim's posture refresh preserves a flying, climbing or swimming carrier's posture.

Expected active no-move cases: standard melee blockers, inability to fly or lift the target, no controlled grapple yet and grappling cannot progress, no higher viable layer, or no authored pull-layer attack for the current grapple range.

### PhysicalAvoider

A melee-range avoidance strategy that tries to create distance without leaving the room. When engaged, it prefers pushback attacks, then trip or stagger style physical control, then withdraws only to ranged distance if the opponent cannot meaningfully oppose. If it is already at range and not being pressed by a melee attacker, it does not flee merely because combat is ongoing.

Expected active no-move cases: already safely out of melee, no viable pushback/trip/stagger attack, target can still oppose a withdrawal, or standard melee blockers.

### Subdue

A melee hostage-taking and arrest strategy. It keeps the standard melee defensive, inventory, fixed-action, and movement pipeline, but its active attack preference looks first for allowed weapon attacks that trip, stagger, stun, disarm, hinder, draw attention, or otherwise create advantage before falling back to ordinary melee selection while the target is still fully resisting. Combat setting percentages still gate the weapon, auxiliary, and natural channels. If authored auxiliary control actions are available, they are part of the same preference pool; natural control attacks are used as a fallback so unarmed or naturally armed creatures can still participate.

Once the target is already grappled by the subduer, is focusing on another combatant, has negative offensive or defensive advantage, is helpless, is not upright, is staggered, is critically injured, has active wound pain/stun/shock/damage, or has pain/damage limb-ineffective effects, `Subdue` attempts only the clinch and grapple-control portion of `GrappleForControl`. If no control move is legal in that state, it falls back to the subdual-priority attack pool rather than ordinary melee. This lets secondary enforcers move straight to restraint and lets a primary subduer use weapon pressure until there is a realistic opening for control.

Expected active no-move cases: standard melee blockers, no target, no legal attack or auxiliary control action, no legal grapple/clinch path and no subdual-priority attack when the target is ready for control, or combat policy refusing attacks.

## Movement and Layer Considerations

The ranged advance strategies handle three spatial cases:

- different cells: path to the target and move through the first exit when automatic movement is enabled;
- same cell but different layers: attempt layer movement by swimming, flying, climbing, diving, landing, or descending;
- same cell and same layer but not melee: charge, move, or fire-and-advance into melee depending on strategy.

The shared path filter rejects impossible and fall exits. It rejects swim-only exits for characters who would abjectly fail swimming, while allowing swim-capable characters to path through water. It also rejects fly-only exits unless the character is already flying or can take flight.

Zero-gravity movement is enforced by `CanMove(exit, ...)` and movement helpers. Combat strategies should prefer normal movement APIs rather than bypassing them.

## Forced Positioning Moves

Animal hunting can select a tactic move after mandatory combat actions but before ordinary strategy movement and attacks. The effect receives the resolved move result after the normal combat pipeline. In particular, venom withdrawal begins only on a positive injection receipt; it does not infer delivery from a successful swing. [Predator Hunting](../AI/Predator_Hunting.md) describes policy and configuration. `AmbushAttack` combines a legal layer transition with a defended natural strike and an optional opposed initial grapple; fuller control takes subsequent actions.

Pushback attacks are authored weapon or natural attacks (`Pushback`, `PushbackUnarmed`, and `PushbackClinch`). They perform the normal attack roll and then an opposed `PushbackCheck` versus `OpposePushbackCheck`. On success they clear melee, clinch, and grapple contact between the attacker and target, remove the target from melee range for all combatants currently pressing them, and apply an outcome-scaled combat delay before the target can charge or otherwise re-engage. On a near miss, the target may still receive a smaller delay.

Inside a RouteCell, successful pushback also displaces the target's coordinate away from the attacker by `RouteCellPushbackMetresPerSuccessDegree` (default `1m`) for each success degree, with a minimum of one degree and endpoint clamping. An exact-coordinate overlap resolves toward the farther endpoint, with the positive endpoint winning a midpoint tie. A surface-water vehicle's existing stability result takes precedence: a successful stability check absorbs coordinate displacement, while a fall-overboard result follows the established disembark path. Ordinary-cell pushback remains unchanged.

Forced movement attacks are authored as `ForcedMovement`, `ForcedMovementUnarmed`, or `ForcedMovementClinch` and store their configuration in `WeaponAttack.AdditionalInfo`. Builders choose the supported destination type (`Exit`, `Layer`, or both), supported verb (`Shove`, `Pull`, or both), required range (`Melee`, `Clinch`, or `Grapple`), and resist difficulty. Manual commands and strategies select only attacks that match the current verb, destination type, and range.

During friendly combat, the target must participate in the same combat. Command admission, attack selection and resolution range validation enforce that membership so a bystander cannot be pulled into the bout by a forced-movement attack.

Shove moves only the victim. It breaks melee, clinch, and grapple contact and then lets fall logic resolve unsafe air or tree placements. Pull moves both attacker and victim. It preserves melee range, clinch, and existing grapple effects where the underlying movement remains valid, which is what allows crocodile-style dragging and dropper-style carrying to maintain control.

Forced exit movement still enforces hard movement rules: the target-side exit must exist in the target's current location and layer, fall exits are rejected, zero-gravity movement must be possible, size limits apply, fly/climb-only exits require matching capabilities, and `CanCross` must approve the transition. Victim safe-movement warnings are ignored so hostile forced movement can pass through destinations a voluntary mover would sensibly avoid; hard impossibility is not ignored.

Forced layer movement requires the destination layer to exist in the current terrain. Pulling requires the attacker to be able to transition to that layer. Shoving can place the victim in layers such as water, trees, or air even if they could not voluntarily transition there, but the existing floating and fall checks run immediately afterwards.

## Auxiliary Move Effects

Auxiliary combat actions are non-attack combat moves stored as `CombatAction` records with `MoveType = AuxiliaryMove`. Their effect configuration remains in `CombatActions.AdditionalInfo` XML, so adding or changing effect types does not require a database migration.

The current effect types are:

- `attackeradvantage`: applies offensive and defensive advantage or penalties to the attacker from an opposed defense check.
- `defenderadvantage`: applies offensive and defensive advantage or penalties to the defender from an opposed defense check.
- `targetdelay`: delays the target's next combat action. The stock default is 1.5 seconds plus 0.5 seconds per opposed success degree, capped at 6 seconds.
- `facing`: improves or worsens combat facing for the attacker or target. The stock default improves the attacker's position one step toward flank or rear.
- `targetstamina`: drains target stamina. The stock default is 3 stamina plus 1 per opposed success degree, capped at 10.
- `positionchange`: changes combat position. The stock default uses the existing combat knockdown flow and delays the target by 1.5 seconds plus 0.5 seconds per opposed success degree, capped at 5 seconds.
- `disarm`: knocks a wielded item from the target's hands. The stock default chooses the best disarmable wielded weapon and applies the existing `CombatNoGetEffect` / `CombatGetItemEffect` recovery flow for 90 seconds.

The new state-changing effect types share an opposed-resolution configuration: defense trait, defense difficulty, minimum opposed outcome degree, flat amount, per-degree amount, maximum cap, and optional success/failure echoes. Builders can inspect effect syntax with `auxiliary set typehelp <effect>` and edit individual effects from the auxiliary action builder with commands such as `trait`, `difficulty`, `minimum`, `amount`, `perdegree`, `max`, `successecho`, `failureecho`, and `clearecho`. Effect-specific commands add the remaining knobs, for example `facing subject`, `facing direction`, `positionchange knockdown`, `positionchange position`, and `disarm selection`. The auxiliary action builder is an Admin-level combat builder command because these actions can be attached to races and can persistently alter global combat behaviour. Numeric opposed-effect amount fields reject non-finite values and values outside Â±86,400 to keep configured delays, stamina drains, and similar calculated effect amounts in a bounded runtime range. Legacy XML values outside that range are sanitised when loaded rather than propagated into combat scheduling.

State-changing auxiliary effects apply only when the move has a character target. Item or other perceivable targets are safely ignored by these effects rather than trying to mutate character-only combat state.

## Audit Notes

The first audit pass focuses on these robustness concerns:

- inverted stamina or capability predicates that turn viable action into helpless defense;
- ranged strategies losing defensive coverage against attack move families they can plausibly receive;
- path filters that reject viable movement or accept unsafe movement;
- strategy fallbacks that set a better strategy mode but idle for a tick instead of immediately choosing the new strategy's move;
- weighted attack rolls where a selected channel has no legal move but another configured channel does.

Implemented fixes from this pass:

- `StandardMeleeStrategy` now dodges start-clinch attempts when standing and able to afford the stamina, rather than treating that viable state as helpless.
- `StandardMeleeStrategy` now applies the same "cannot dodge while mounted" predicate to magic power attacks that it already applies to ordinary weapon attacks.
- `RangeBaseStrategy` delegates melee magic power defenses to the standard melee implementation, while ranged magic follows ranged defenses.
- `RangeBaseStrategy` now immediately asks `FullAdvance` for a move after switching to it because no ranged attack is possible.
- `RangeBaseStrategy.GetPathFunction` now correctly rejects swim-only paths for abject swim failures and rejects fly-only paths for non-flying characters who cannot fly.
- `CombatStrategyMode.Swooper` is now described and classified as both a valid melee-mode and ranged-mode strategy, preserving persisted preferred strategy settings.
- `SwooperStrategy` now uses layer/flight movement and airborne skirmish responses instead of only attacking when it already happens to be in a valid swoop position.
- Pushback and forced-movement authored moves now give strategies and manual commands explicit tools for separating targets from melee, dragging or shoving targets through exits, and moving targets between terrain layers without bypassing zero-g, swimming, flying, exit, size, or fall mechanics.
- `Drowner`, `Dropper`, and `PhysicalAvoider` strategies now cover the principal predator/avoidance behaviours that previously required bespoke NPC scripting or could idle when movement layers became involved.

Remaining follow-up candidates:

- `CoveringFire` is still behaviourally identical to plain ranged fire. If suppression or ally-cover semantics are intended, it needs its own active behaviour.
- `FullCover` still attacks according to normal ranged attack percentages despite its name. That may be desired builder flexibility, but it is worth a naming or setting review.
- Weighted attack selection still may idle when the selected channel has no legal move but another configured channel could act. A broader change here should be made carefully because it changes combat pacing and probability semantics.

### Authority of queued NPC orders

An ordered SelectedCombatAction checks its immutable accepted controller/grant and current command policy before constructing a move. The original native move is tagged with ephemeral authority without wrapping or changing its type. CombatBase rechecks before defender selection and after defender callbacks, immediately before resolution. Multi-target moves pass authority to each child and recheck before each defender and after its response. An ordered composite with no resolved children charges no stamina; completed earlier children retain their ordinary result/cost.

Exact physical combat membership is checked before and after authority callbacks and move resolution. A retired or removed participant cannot recreate idle effects or schedules through rejection fallback. Selected-action consumption still removes combat subscriptions. Queued actions and grant snapshots are never persisted or replayed at reload. Ordinary direct moves keep their existing native types and behavior.

Ordered selected actions and their unchanged native moves also retain the exact combat context. Pure participation checks surround the executable policy, so leaving or replacing combat cannot transfer an old selected action into another fight or authorize a child resolution after a callback.

The outer CombatBase gate does not cover callbacks invoked later inside ResolveMove. RetrieveItemMove, StandMove, ChangePositionMove and RepositionMove snapshot internal response targets and recheck immutable command authority plus exact combat participation after each response and immediately before mutation. Retrieve additionally checks after removing no-get effects. Rejected moves return Irrelevant and charge no action stamina; valid direct commands retain their existing behavior. Magic-defense selection snapshots effects before eligibility Progs and discards effects removed by those callbacks, allowing actual combat departure to finish without a collection-enumeration exception.

This is a bounded correction. Remaining attack/manual/message/defence-Prog callback gaps and independent-defender boundaries are explicit in [the callback audit](../Armageddon/Magic/QueuedCommand_Callback_Audit.md); comprehensive queued-command authority remains open.


## Optional emotional combat hooks

SimpleMeleeCombat and ProgCombat provide prepared selective cessation while preserving ordinary ICombat/LeaveCombat APIs. Admitted attack notification is opt-in and occurs at supported native attack/component boundaries, including misses. Native mutation generations protect exact captured fields from ABA and callback-created replacements. See [the API, caller scope and bounded qualification](../Armageddon/Magic/Emotional_Combat_Hooks.md). Actual stock Fury/Calm activation remains pending.


An exact firearm admission refusal reaches the ranged wrapper before Aim loss and returns Irrelevant with no uncommitted attack stamina. Execution-local shot commitment preserves an earlier committed shot's normal wrapper result/cost. The [corrective evidence](../Magic/Armageddon_EmotionalShotRefusal_Verification.json) qualifies actual CombatAction replacement ammunition; a native multi-round matrix remains unqualified.
