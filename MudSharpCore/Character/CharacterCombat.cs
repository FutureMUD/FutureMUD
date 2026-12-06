using MudSharp.Body;
using MudSharp.NPC.AI;
using MudSharp.Combat;
using MudSharp.Combat.Simulation;
using MudSharp.Combat.Moves;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.Models;
using MudSharp.Planes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using MudSharp.RPG.Merits.Interfaces;
using LegalAuthority = MudSharp.RPG.Law.LegalAuthority;

namespace MudSharp.Character;

public partial class Character
{
    private ICharacterCombatSettings _combatSettings;
    private bool _combatSettingsNeedsIdRevalidation;

    private void SetCombatSettingsInternal(ICharacterCombatSettings value, bool markChanged)
    {
        _combatSettings = value;
        if (Combat != null && value != null)
        {
            CombatStrategyMode = MeleeRange ? value.PreferredMeleeMode : value.PreferredRangedMode;
        }

        if (markChanged)
        {
            Changed = true;
        }
    }

    public override ICharacterCombatSettings CombatSettings
    {
        get => _combatSettings;
        set => SetCombatSettingsInternal(value, true);
    }

    protected void SetCombatSettingsProvisional(ICharacterCombatSettings value)
    {
        SetCombatSettingsInternal(value, false);
        _combatSettingsNeedsIdRevalidation = true;
    }

    protected virtual ICharacterCombatSettings ResolveCombatSettingsAfterInitialisation()
    {
        return CharacterCombatSettingsResolver.ResolveFallback(this);
    }

    protected void RevalidateCombatSettingsAfterInitialisation()
    {
        if (!_combatSettingsNeedsIdRevalidation)
        {
            return;
        }

        _combatSettingsNeedsIdRevalidation = false;
        ICharacterCombatSettings resolved = ResolveCombatSettingsAfterInitialisation();
        if (ReferenceEquals(resolved, _combatSettings))
        {
            return;
        }

        CombatSettings = resolved;
    }

    public int CombatBurdenOffense { get; set; }
    public int CombatBurdenDefense { get; set; }

    // TODO - anything other than race factoring in here (effects, magic, etc)
    public double TrackingAbilityVisual => Race.TrackingAbilityVisual;
    public double TrackingAbilityOlfactory => Race.TrackingAbilityOlfactory;

    protected bool HandleCombatEvent(EventType type, params dynamic[] arguments)
    {
        if (type == EventType.CharacterEnterRoomFinish && Combat != null &&
            CombatStrategyMode == CombatStrategyMode.Flee)
        {
            if (Combat.Combatants.All(x =>
                {
                    if (x.CombatTarget != this)
                    {
                        return true;
                    }

                    return x is ICharacter character &&
                           (character.State.HasFlag(CharacterState.Sleeping) ||
                            character.State.HasFlag(CharacterState.Unconscious) ||
                            character.State.HasFlag(CharacterState.Paralysed));
                }))
            {
                Combat.TruceRequested(this);
                return true;
            }
        }

        if (type == EventType.ReadyGunEmpty)
        {
            if (EffectsOfType<FirearmNeedsReloading>().Any(x => x.Firearm == arguments[1]))
            {
                return false;
            }

            AddEffect(new FirearmNeedsReloading(this, arguments[1]), TimeSpan.FromSeconds(300));
            return true;
        }

        if (type == EventType.TargetIncapacitated)
        {
            if (Account.AutoReacquireTargets && !CombatSettings.AttackCriticallyInjured && !CombatSettings.AttackHelpless)
            {
                CombatTarget = null;
                AcquireTarget();
                return true;
            }
        }

        return false;
    }

    #region Implementation of ICombatant

    private DefenseType _preferredDefenseType = DefenseType.None;

    public override DefenseType PreferredDefenseType
    {
        get => _preferredDefenseType;
        set
        {
            _preferredDefenseType = value;
            Changed = true;
        }
    }

    public override ICombatMove ResponseToMove(ICombatMove move, IPerceiver assailant)
    {
        return MagicDefenseMove.Select(this, move, CombatStrategyFactory.GetStrategy(CombatStrategyMode).ResponseToMove(move, this, assailant));
    }

    public override ICombatMove ChooseMove()
    {
        return CombatStrategyFactory.GetStrategy(CombatStrategyMode).ChooseMove(this);
    }

    private void ForceAcquireTargetCheckForOpponents()
    {
        if (Combat != null)
        {
            foreach (IPerceiver combatant in Combat.Combatants.Where(x => x.CombatTarget == this).ToList())
            {
                combatant.AcquireTarget();
            }
        }
    }

    public override void AcquireTarget()
    {
        if (Combat == null)
        {
            return;
        }

        if (!State.IsAble())
        {
            return;
        }

		if (Combat is ICombatTargetingPolicy targetingPolicy)
		{
			var policyTarget = targetingPolicy.AcquireTargetFor(this);
			if (policyTarget is not null)
			{
				CombatTarget = policyTarget;
				if (policyTarget.CombatTarget == this)
				{
					EngageMutually();
				}
				else
				{
					EngageAlreadyEngaged();
				}

				return;
			}
		}

        if (CombatTarget != null)
        {
            if (!ColocatedWith(CombatTarget) && MeleeRange)
            {
                MeleeRange = false;
            }

            if (!ColocatedWith(CombatTarget) && CombatTarget.CombatStrategyMode == CombatStrategyMode.Flee)
            {
                if (CombatStrategyMode.IsMeleeDesiredStrategy() &&
                    !CombatTarget.DistanceBetweenLessThanOrEqual(this, 1))
                {
                    CombatTarget = null;
                    return;
                }

                int maxRange =
                    Body.WieldedItems.Select(
                            x => (int?)x.GetItemType<IRangedWeapon>()?.WeaponType.DefaultRangeInRooms ?? 0)
                        .DefaultIfEmpty(0)
                        .Max();
                // TODO - natural ranged attacks
                if (!CombatTarget.DistanceBetweenLessThanOrEqual(this, (uint)maxRange))
                {
                    CombatTarget = null;
                    return;
                }
            }
        }

        List<IPerceiver> targetingMe = Combat.Combatants
            .Where(x => x.CombatTarget == this && CanEngage(x))
            .Where(x => x is not ICharacter ch || ch.State.IsAble())
            .ToList();
        if (targetingMe.Any())
        {
            if (targetingMe.Any(x => x.ColocatedWith(this)))
            {
                IPerceiver newTarget = targetingMe.Where(x => x.ColocatedWith(this)).GetRandomElement();
                Engage(newTarget, false);
                CombatTarget = newTarget;
                return;
            }

            Engage(targetingMe.GetRandomElement(), false);
            return;
        }

        HandleEvent(EventType.NoNaturalTargets, this);
    }

    public override bool CheckCombatStatus()
    {
        if (Combat == null)
        {
            return false;
        }

        if (State == CharacterState.Dead)
        {
            return false;
        }

        if (CombinedEffectsOfType<IFearEffect>().Any(x => x.Applies()))
        {
            CombatStrategyMode = CombatStrategyMode.Flee;
        }

        if (CombatTarget == null && Combat.Combatants.All(x => x.CombatTarget != this))
        {
            MeleeRange = false;
            if (State.HasFlag(CharacterState.Sleeping) || State.HasFlag(CharacterState.Unconscious) ||
                State.HasFlag(CharacterState.Paralysed))
            {
                return false;
            }
        }

        if (CombatTarget != null && !CombatTarget.ColocatedWith(this) && MeleeRange)
        {
            MeleeRange = false;
        }

        foreach (IPerceiver combatant in Combat.Combatants
                                        .Where(x => x.CombatTarget == this && !x.ColocatedWith(this) && x.MeleeRange)
                                        .ToList())
        {
            combatant.MeleeRange = false;
        }


        // TODO _ should we check if we have a combat shcedule here and create one if not?

        if (CombatTarget == null || !WillAttackTarget(true))
        {
            if (CombatTarget == null && Combat.Combatants.All(x => x.CombatTarget != this))
            {
                return false;
            }

            AcquireTarget();
            if (CombatTarget == null)
            {
                // Incapacitated or controlled opponents may be unable to acquire a target while
                // somebody is still attacking them. They cannot end that opponent's combat turn.
                return !Combat.CanFreelyLeaveCombat(this);
            }
        }

        if (CombinedEffectsOfType<IFearEffect>().Any(x => x.Applies()))
        {
            CombatStrategyMode = CombatStrategyMode.Flee;
        }

        return true;
    }

    public override ItemQuality NaturalWeaponQuality(INaturalAttack attack)
    {
        // todo - effects that modify natural weapon quality
        return
            Merits.OfType<INaturalAttackQualityMerit>()
                  .Where(x => x.Applies(this))
                  .Aggregate(attack.Quality, (x, y) => y.GetQuality(x));
    }

    private bool WillAttackTarget(bool ignoreTemporary)
    {
        if (CombatTarget == null)
        {
            return false;
        }

        if (Body.EffectsOfType<IPacifismEffect>().Any(x => x.IsSuperPeaceful))
        {
            return false;
        }


        ICharacter charTarget = CombatTarget as ICharacter;
        if (!CombatSettings.AttackDisarmed)
        {
            if ((charTarget?.Race.CombatSettings.CanUseWeapons ?? false) &&
                charTarget.Body.HeldOrWieldedItems.All(
                    x => !x.IsItemType<IMeleeWeapon>() && !x.IsItemType<IRangedWeapon>()))
            {
                return false;
            }
        }

        if (!CombatSettings.AttackHelpless)
        {
            if (charTarget?.IsHelpless == true)
            {
                return false;
            }

            if (charTarget?.PositionState.Upright == false && !ignoreTemporary)
            {
                return false;
            }
        }

        if (!CombatSettings.AttackCriticallyInjured && charTarget?.HealthStrategy.IsCriticallyInjured(charTarget) == true)
        {
            return false;
        }

        return true;
    }

    public override bool CanTruce()
    {
        // TODO - Merits, Effects, etc
        return !Merits.Any(x => x is ICombatRecklessnessMerit && x.Applies(this)) &&
               EffectsOfType<IRageEffect>().All(x => !x.IsRaging) && base.CanTruce();
    }

    public override string WhyCannotTruce()
    {
        // TODO - Merits, Effects, etc
        if (Merits.Any(x => x is ICombatRecklessnessMerit && x.Applies(this)))
        {
            return "Never give up, never surrender!";
        }

        if (EffectsOfType<IRageEffect>().Any(x => x.IsRaging))
        {
            return "You are filled with too much rage to consider a cease to hostilities.";
        }

        return base.WhyCannotTruce();
    }

    public override Facing GetFacingFor(ICombatant opponent, bool reset = false)
    {
        if (opponent == null)
        {
            return Facing.Front;
        }

        if ((opponent.CombatStrategyMode == CombatStrategyMode.Flee ||
             opponent.CombatStrategyMode == CombatStrategyMode.FullSkirmish) &&
            !CombatSettings.ForbiddenIntentions.HasFlag(CombatMoveIntentions.Flank))
        {
            return Facing.Rear;
        }

        IFixedFacingEffect returnValue = Effects.OfType<IFixedFacingEffect>().FirstOrDefault(x => x.AppliesTo(opponent));
        if (returnValue != null)
        {
            Facing value = returnValue.Facing;
            if (reset)
            {
                EffectHandler.RemoveEffect(returnValue);
            }

            return value;
        }

        return Facing.Front;
    }

    public override bool CanEngage(IPerceiver target)
    {
#if DEBUG
        if (!Location.Characters.Contains(this))
        {
            throw new ApplicationException("Ghosting NPC");
        }
#endif
        if (target == this)
        {
            return false;
        }

        if (target == CombatTarget)
        {
            return false;
        }

        if (!this.CanInteractPlanar((IPerceivable)target, PlanarInteractionKind.Combat))
        {
            return false;
        }

        if (Location.EffectsOfType<IPeacefulEffect>().Any(x => x.Applies(this, target)))
        {
            return false;
        }

        if (target.Location.EffectsOfType<IPeacefulEffect>().Any(x => x.Applies(this, target)))
        {
            return false;
        }

        if (Body.EffectsOfType<IPacifismEffect>().Any(x => x.IsPeaceful))
        {
            return false;
        }

        if ((Combat?.Friendly ?? false) && (target.Combat == null || target.Combat != Combat))
        {
            return false;
        }

        if (CombinedEffects()
            .Any(x =>
                (x.IsBlockingEffect("combat-engage") || x.IsBlockingEffect("general")) &&
                !x.CanBeStoppedByPlayer))
        {
            return false;
        }

        if (ShouldFall())
        {
            return false;
        }

        return !EffectsOfType<IRecentlyRescuedTargetEffect>()
            .Any(
                x =>
                    x.Rescued == target && x.Rescuer.Combat == Combat &&
					x.Rescuer.ColocatedWith(this) && CharacterState.Able.HasFlag(x.Rescuer.State));
    }

    public override string WhyCannotEngage(IPerceiver target)
    {
        if (target == this)
        {
            return "You cannot engage yourself in combat.";
        }

        if (target == CombatTarget)
        {
            return $"You are already engaged with {target.HowSeen(this)}.";
        }

		if (Location?.RouteDefinition is not null && ReferenceEquals(Location, target.Location) &&
			GetProximity(target) == Proximity.Unapproximable)
		{
			return $"{target.HowSeen(this, true)} is too far away along the route for you to engage.";
		}

        if (!this.CanInteractPlanar((IPerceivable)target, PlanarInteractionKind.Combat, out var planarMessage))
        {
            return planarMessage;
        }

        if (Location.EffectsOfType<IPeacefulEffect>().Any(x => x.Applies(this, target)))
        {
            return "This location is too peaceful for any fighting to occur";
        }

        if (target.Location.EffectsOfType<IPeacefulEffect>().Any(x => x.Applies(this, target)))
        {
            return "Your target's location is too peaceful for any fighting to occur";
        }

        if (Body.EffectsOfType<IPacifismEffect>().Any(x => x.IsPeaceful))
        {
            return "You are feeling much too peaceful to fight anyone. Why can't we all just get along?";
        }

        if ((Combat?.Friendly ?? false) && (target.Combat == null || target.Combat != Combat))
        {
            return "You cannot engage people outside your friendly bout, they must join willingly.";
        }

        if (CombinedEffects()
            .Any(x =>
                (x.IsBlockingEffect("combat-engage") || x.IsBlockingEffect("general")) &&
                !x.CanBeStoppedByPlayer))
        {
            return
                $"You cannot engage in combat until you stop {CombinedEffects().Where(x => (x.IsBlockingEffect("combat-engage") || x.IsBlockingEffect("general")) && !x.CanBeStoppedByPlayer).Select(x => x.BlockingDescription("general", this)).ListToString()}.";
        }

        if (ShouldFall())
        {
            return "You cannot engage in combat while you're tumbling through the air!";
        }

        return EffectsOfType<IRecentlyRescuedTargetEffect>()
            .Any(
                x =>
                    x.Rescued == target && x.Rescuer.Combat == Combat &&
					x.Rescuer.ColocatedWith(this) && CharacterState.Able.HasFlag(x.Rescuer.State))
            ? $"You cannot switch back to {target.HowSeen(this)} so soon after they were rescued from you, at least while their rescuers are still here."
            : "You cannot initiate combat for an unknown reason.";
    }

    public override bool Engage(IPerceiver target, bool ranged, bool preserveHide = false)
    {
		using var execution = CommandExecutionScope.EnterBodyOperation(this);
		if (!CommandExecutionScope.TryContinue(this)) return false;
        if (!CanEngage(target))
        {
            return false;
        }
        if (!CommandExecutionScope.TryContinue(this)) return false;
		var unseenOpening = target is ICharacter && !target.CanSee(this);
		if (!CommandExecutionScope.TryContinue(this)) return false;
		using var openingCapture = target is ICharacter openingTarget
			? UnseenCombatOpening.Capture(this, openingTarget, unseenOpening) : null;
		RemoveAllEffects<MudSharp.Effects.Concrete.AttentionSuppressionEffect>();

        ICombat combat;

        // Friendly fights automatically end when a non-friendly engagement occurs
        if (Combat != target.Combat && (target.Combat?.Friendly ?? false))
        {
            foreach (IPerceiver person in target.Combat.Combatants)
            {
                person.Send(
                    $"{HowSeen(person, true, DescriptionType.Possessive)} unfriendly attack has ended your friendly bout.");
            }

            target.Combat.EndCombat(true);
        }

        if (!CommandExecutionScope.TryContinue(this)) return false;
        bool ambush = target.CanSee(this);
        if (!preserveHide)
        {
            RemoveAllEffects(x => x.IsEffectType<IHideEffect>());
        }

        if (!CommandExecutionScope.TryContinue(this)) return false;
        OutputFlags engageFlags = preserveHide ? OutputFlags.SuppressObscured : OutputFlags.Normal;

        // Merge/Create combats and ensure both assailant and target are in the same fight
        if (Combat != null && target.Combat != null)
        {
            if (Combat != target.Combat)
            {
                Combat.MergeCombat(target.Combat);
            }

            combat = Combat;
            OutputHandler.Handle(new EmoteOutput(new Emote("@ switch|switches target to $0!", this, target),
                flags: engageFlags));
        }
        else
        {
            OutputHandler.Handle(
                new EmoteOutput(new Emote("@ engage|engages $0 in combat!", this, target), flags: engageFlags));
            if (!CommandExecutionScope.TryContinue(this)) return false;
            target.HandleEvent(EventType.EngagedInCombat, this, target);
            if (!CommandExecutionScope.TryContinue(this)) return false;
            HandleEvent(EventType.EngageInCombat, this, target);
            foreach (IHandleEvents witness in Location.EventHandlersFor(this).ToArray())
            {
                if (!CommandExecutionScope.TryContinue(this)) return false;
                witness.HandleEvent(EventType.EngagedInCombatWitness, this, target, witness);
            }

            combat = target.Combat ?? new SimpleMeleeCombat(Gameworld);
        }

        if (!CommandExecutionScope.TryContinue(this)) return false;
        CommandExecutionScope.MarkCommitted(this);
        combat.JoinCombat(this, ranged ? Difficulty.Automatic : Difficulty.Easy, preserveHide);
        if (!CommandExecutionScope.TryContinue(this)) return false;
        combat.JoinCombat(target, ambush ? Difficulty.ExtremelyHard : Difficulty.Normal);

        if (!combat.Friendly)
        {
            if (target is ICharacter tch)
            {
                if (!this.IsLawfulEnforcementActionAgainst(tch, CrimeTypes.Assault))
                {
                    CrimeExtensions.CheckPossibleCrimeAllAuthorities(this, CrimeTypes.Assault, tch, null, "");
                }
            }
            else if (target is IGameItem item)
            {
                CrimeExtensions.CheckPossibleCrimeAllAuthorities(this, CrimeTypes.DestructionOfProperty, null, item,
                    "");
            }
        }

        if (!CommandExecutionScope.TryContinue(this)) return false;
        // Handle target changes
        IPerceiver oldTarget = CombatTarget;
        CombatTarget = target;
        oldTarget?.CheckCombatStatus();
        target.HandleEvent(EventType.TargettedInCombat, this, target);
        if (oldTarget != target)
        {
            oldTarget?.HandleEvent(EventType.NoLongerTargettedInCombat, this, oldTarget, target);
        }

        if (!CommandExecutionScope.TryContinue(this)) return false;
        if (target.CombatTarget == this && target.MeleeRange)
        {
            EngageAlreadyInMelee();
        }
        else
        {
            if (target.CombatTarget == null)
            {
                target.CombatTarget = this;
            }

            if (target.CombatTarget == this)
            {
                EngageMutually();
            }
            else
            {
                EngageAlreadyEngaged();
            }
        }

        if (!CommandExecutionScope.TryContinue(this)) return false;
        EffectHandler.RemoveAllEffects(x =>
            x.GetSubtype<Rescue>()?.RescueTarget == CombatTarget ||
            (x.GetSubtype<GuardCharacter>()?.Targets.Contains(CombatTarget) ?? false));
		if (target is ICharacter guardedTarget) SpellNpcGuardian.NotifyEngagement(this, guardedTarget);
		if (!CommandExecutionScope.TryContinue(this)) return false;
        return true;
    }

    private void EngageAlreadyInMelee()
    {
        MeleeRange = true;
        CombatStrategyMode = CombatSettings.PreferredMeleeMode;
        if (Aim != null && (Aim.Target != CombatTarget || !Aim.Weapon.WeaponType.FireableInMelee))
        {
            Aim?.ReleaseEvents();
            Aim = null;
        }
    }

    private void EngageAlreadyEngaged()
    {
        bool ranged = false;
        if (!CombatTarget.ColocatedWith(this))
        {
            ranged = true;
        }
        else if (CombatSettings.PreferredRangedMode.IsRangedStartDesiringStrategy())
        {
            ranged = true;
        }

        if (ranged)
        {
            MeleeRange = false;
            CombatStrategyMode = CombatSettings.PreferredRangedMode;
        }
        else
        {
            MeleeRange = true;
            CombatStrategyMode = CombatSettings.PreferredMeleeMode;
            if (Aim != null && (Aim.Target != CombatTarget || !Aim.Weapon.WeaponType.FireableInMelee))
            {
                Aim?.ReleaseEvents();
                Aim = null;
            }
        }
    }

    private void EngageMutually()
    {
        bool grappling = EffectsOfType<IGrappling>().Any(x => x.Target == CombatTarget) ||
                        EffectsOfType<IBeingGrappled>().Any(x => x.Grappling.Owner == CombatTarget);
        bool ranged = false;
        if (!CombatTarget.ColocatedWith(this))
        {
            ranged = true;
        }
        else if (!grappling && CombatSettings.PreferredRangedMode.IsRangedStartDesiringStrategy() &&
                 CombatTarget.CombatSettings.PreferredRangedMode.IsRangedStartDesiringStrategy())
        {
            ranged = true;
        }

        if (ranged)
        {
            MeleeRange = false;
            CombatTarget.MeleeRange = false;
            CombatStrategyMode = CombatSettings.PreferredRangedMode;
            CombatTarget.CombatStrategyMode = CombatTarget.CombatSettings.PreferredRangedMode;
        }
        else
        {
            MeleeRange = true;
            CombatTarget.MeleeRange = true;
            CombatStrategyMode = CombatSettings.PreferredMeleeMode;
            CombatTarget.CombatStrategyMode = CombatTarget.CombatSettings.PreferredMeleeMode;
            if (grappling && CombatTarget is ICharacter chTarget)
            {
                AddEffect(new ClinchEffect(this, chTarget));
                chTarget.AddEffect(new ClinchEffect(chTarget, this));
            }

            if (Aim != null && (Aim.Target != CombatTarget || !Aim.Weapon.WeaponType.FireableInMelee))
            {
                Aim?.ReleaseEvents();
                Aim = null;
            }

            if (CombatTarget.Aim != null && (CombatTarget.Aim.Target != CombatTarget ||
                                             !CombatTarget.Aim.Weapon.WeaponType.FireableInMelee))
            {
                CombatTarget.Aim?.ReleaseEvents();
                CombatTarget.Aim = null;
            }
        }
    }

    public override bool TakeOrQueueCombatAction(ISelectedCombatAction action)
    {
        if (!CommandExecutionScope.TryContinue(this))
        {
            action.RemovalEffect();
            return false;
        }
        if (AffectedBy<IdleCombatant>())
        {
            action.RemovalEffect();
            Combat?.CombatAction(this, action.GetMove(this));
            return false;
        }

        AddEffect(action);
        return true;
    }

    #region Overrides of PerceiverItem

    private bool _meleeRange;

    public override bool MeleeRange
    {
        get => _meleeRange;
        set
        {
            if (!CommandExecutionScope.TryContinue(this)) return;
            if (_meleeRange != value && CombatStrategyMode != CombatStrategyMode.Flee)
            {
                CombatStrategyMode = value ? CombatSettings.PreferredMeleeMode : CombatSettings.PreferredRangedMode;
            }

            if (value)
            {
                Movement?.CancelForMoverOnly(this);
                if (!CommandExecutionScope.TryContinue(this)) return;
                QueuedMoveCommands.Clear();
                EffectHandler.RemoveAllEffects(x => x.IsEffectType<IRemoveOnMeleeCombat>(), true);
                if (!CommandExecutionScope.TryContinue(this)) return;
                Body.RemoveAllEffects(x => x.IsEffectType<IRemoveOnMeleeCombat>(), true);
                if (!CommandExecutionScope.TryContinue(this)) return;
                Cover?.ReleaseEvents();
                Cover = null;
            }
            else
            {
				if (_meleeRange) RemoveAllEffects<ChargeOpening>();
                HandleEvent(EventType.NoLongerEngagedInMelee, this);
            }

            if (!CommandExecutionScope.TryContinue(this)) return;
            _meleeRange = value;
            CombatMutationVersion++;
        }
    }

	// Selective cessation publishes the captured state before any leave notification.
	internal void ClearMeleeRangeForCessation() => _meleeRange = false;
	internal long CombatInstanceIdentity => _instanceId != 0 ? _instanceId : _id;

    #endregion

    #endregion

    #region IHaveAllies Implementation

    public bool IsAlly(ICharacter person)
    {
        return _allyIDs.Contains(person.Id);
    }

    public bool IsTrustedAlly(ICharacter person)
    {
        return _trustedAllyIDs.Contains(person.Id);
    }

    public void SetTrusted(long id, bool trusted)
    {
        if (_allyIDs.Contains(id))
        {
            if (trusted)
            {
                _trustedAllyIDs.Add(id);
            }
            else
            {
                _trustedAllyIDs.Remove(id);
            }
        }

        AlliesChanged = true;
    }

    public void SetAlly(ICharacter person)
    {
        _allyIDs.Add(person.Id);
        AlliesChanged = true;
    }

    public void SetAlly(long id)
    {
        _allyIDs.Add(id);
        AlliesChanged = true;
    }

    public void RemoveAlly(ICharacter person)
    {
        _allyIDs.Remove(person.Id);
        _trustedAllyIDs.Remove(person.Id);
        AlliesChanged = true;
    }

    public void RemoveAlly(long id)
    {
        _allyIDs.Remove(id);
        _trustedAllyIDs.Remove(Id);
        AlliesChanged = true;
    }

    public IEnumerable<long> TrustedAllyIDs => _trustedAllyIDs;
    private readonly HashSet<long> _trustedAllyIDs = new();
    public IEnumerable<long> AllyIDs => _allyIDs;
    private readonly HashSet<long> _allyIDs = new();

    public bool AlliesChanged
    {
        get => _alliesChanged;
        set
        {
            if (value)
            {
                Changed = true;
            }

            _alliesChanged = value;
        }
    }

    private bool _alliesChanged;

    public void SaveAllies(MudSharp.Models.Character dbchar)
    {
        foreach (Ally ally in dbchar.AlliesCharacter.Where(x => !AllyIDs.Contains(x.AllyId)).ToList())
        {
            dbchar.AlliesCharacter.Remove(ally);
        }

        foreach (long ally in AllyIDs.Where(x => dbchar.AlliesCharacter.All(y => y.AllyId != x)).ToList())
        {
            dbchar.AlliesCharacter.Add(new Ally
            {
                AllyId = ally,
                CharacterId = CharacterInstanceIdentityComparer.IdentityId(this)
            });
        }

        foreach (Ally ally in dbchar.AlliesCharacter)
        {
            ally.Trusted = TrustedAllyIDs.Contains(ally.AllyId);
        }

        AlliesChanged = false;
    }

    #endregion

    private readonly List<IMortalPerceiver> _seenTargets = new();
    public IEnumerable<IMortalPerceiver> SeenTargets => _seenTargets;

    public void SeeTarget(IMortalPerceiver target)
    {
        if (!_seenTargets.Contains(target))
        {
            _seenTargets.Add(target);
            target.OnQuit += Target_OnQuit;
            target.OnDeleted += Target_OnQuit;
            target.OnLocationChanged += Target_OnLocationChanged;
            target.OnDeath += Target_OnDeath;
        }
    }

    private void Target_OnDeath(IPerceivable owner)
    {
        ICorpse corpse = (owner as ICharacter)?.Corpse;
        if (corpse == null)
        {
            Target_OnQuit(owner);
            return;
        }

        IMortalPerceiver mp = (IMortalPerceiver)owner;
        LoseTarget(mp);
        SeeTarget(corpse.Parent);
    }

    private void Target_OnLocationChanged(ILocateable locatable, IRoomExit exit)
    {
        CheckTarget((IMortalPerceiver)locatable);
    }

    private void Target_OnQuit(IPerceivable owner)
    {
        LoseTarget((IMortalPerceiver)owner);
    }

    public void LoseTarget(IMortalPerceiver target)
    {
        _seenTargets.Remove(target);
        target.OnQuit -= Target_OnQuit;
        target.OnDeleted -= Target_OnQuit;
        target.OnLocationChanged -= Target_OnLocationChanged;
        target.OnDeath -= Target_OnDeath;
    }

    public void CheckTarget(IMortalPerceiver target)
    {
        if (!this.DistanceBetweenLessThanOrEqual(target, MaximumPerceptionRange))
        {
            LoseTarget(target);
        }
    }

    private void CheckAllTargets()
    {
        // TODO - perhaps consider keeping targets in some circumstances, for now let's not do something computationally expensive.
        foreach (IMortalPerceiver target in SeenTargets.ToList())
        {
            LoseTarget(target);
        }
    }

    public uint MaximumPerceptionRange => 5; // TODO
}
