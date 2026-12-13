using JetBrains.Annotations;
using MudSharp.Character.Heritage;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.GameItems;
using MudSharp.Movement;

namespace MudSharp.Effects.Concrete;

public class PassiveInterdiction : Effect, IRangedObstructionEffect, IRemoveOnMovementEffect
{
    public class PassivelyInterceding : Effect, IRemoveOnMeleeCombat, IRemoveOnStateChange, IRemoveOnMovementEffect,
        ILDescSuffixEffect, IScoreAddendumEffect
    {
        public static string WhyCannotInterpose(ICharacter interposer, IPerceivable target)
        {
            if (interposer == null || target == null)
            {
                return "You cannot interpose for that target.";
            }

            if (interposer.State.HasFlag(CharacterState.Dead) || !CharacterState.Able.HasFlag(interposer.State))
            {
                return "You must be able to act to interpose.";
            }

            if (interposer.IsEngagedInMelee)
            {
                return "You cannot interpose while engaged in melee.";
            }

            if (CharacterInstanceIdentityComparer.SamePhysicalInstanceOrBody(interposer, target))
            {
                return "You cannot interpose for yourself.";
            }

            if (!interposer.ColocatedWith(target))
            {
                return "You must be beside the target to interpose for them.";
            }

            if (interposer.EffectsOfType<PassivelyInterceding>().Any(x => x.Target == target && x.ProtectionActive))
            {
                return "You are already interposing for that target.";
            }

            if (!CanInterpose(interposer, target))
            {
                return $"You are already interposing with too many or too large targets to effectively shield {target.HowSeen(interposer)}.";
            }

            return null;
        }

        public static bool CanInterpose(ICharacter interposer, IPerceivable target)
        {
            List<PassivelyInterceding> effects = interposer.EffectsOfType<PassivelyInterceding>()
                .Where(x => x.ProtectionActive)
                .ToList();
            if (!effects.Any())
            // Can always interpose at least one target, even if it's bigger than you
            {
                return true;
            }

            int interposerSize = (int)interposer.CurrentContextualSize(SizeContext.RangedTarget);
            decimal Weight(IPerceivable protectedTarget)
            {
                int targetSize = (int)((protectedTarget as IHaveContextualSizeCategory)?.CurrentContextualSize(SizeContext.RangedTarget) ??
                                       interposer.CurrentContextualSize(SizeContext.RangedTarget));
                return 1.0M / Math.Max(1, interposerSize - targetSize + 1);
            }

            decimal score = effects.Sum(x => Weight(x.Target));
            return score + Weight(target) <= 1.0M;
        }

        public ICharacter CharacterOwner { get; }
        public PassiveInterdiction AssociatedEffect { get; }
        public IGuardCharacterEffect GuardSource { get; }
        private bool _removed;

        public PassivelyInterceding(ICharacter owner, IPerceivable target, IGuardCharacterEffect guardSource = null) : base(owner, null)
        {
            Target = target;
            GuardSource = guardSource;
            CharacterOwner = owner;
            AssociatedEffect = new PassiveInterdiction(Target, owner, this);
        }

        public override void InitialEffect()
        {
            CharacterOwner.OnQuit += ParticipantGone;
            CharacterOwner.OnDeleted += ParticipantGone;
            CharacterOwner.OnDeath += ParticipantGone;
            Target.OnQuit += ParticipantGone;
            Target.OnDeleted += ParticipantGone;
            if (Target is ICharacter ally) ally.OnDeath += ParticipantGone;
            Target.AddEffect(AssociatedEffect);
        }

        internal static bool HasValidGuard(ICharacter owner, IPerceivable target, IGuardCharacterEffect guard) =>
            guard is null || (owner.EffectsOfType<IGuardCharacterEffect>().Contains(guard) &&
                              guard.Interdicting && guard.Targets.Contains(target as ICharacter) && guard.Applies());

        internal bool ProtectionActive =>
            !_removed && !CharacterOwner.State.IsDead() && CharacterState.Able.HasFlag(CharacterOwner.State) &&
            !CharacterOwner.IsEngagedInMelee && CharacterOwner.ColocatedWith(Target) &&
            HasValidGuard(CharacterOwner, Target, GuardSource);

        public IPerceivable Target { get; }

        private void ParticipantGone(IPerceivable participant)
        {
            if (!_removed) CharacterOwner.RemoveEffect(this, true);
        }

        public override string Describe(IPerceiver voyeur)
        {
            return $"Passively interceding in attacks made on {Target.HowSeen(voyeur)}.";
        }

        protected override string SpecificEffectType => "PassivelyInterceding";

        public bool ShouldRemove(CharacterState newState)
        {
            return newState.HasFlag(CharacterState.Dead) || !CharacterState.Able.HasFlag(newState);
        }

        public override void RemovalEffect()
        {
            base.RemovalEffect();
            RemoveProtection(removeObstruction: true);
        }

        private void RemoveProtection(bool removeObstruction)
        {
            if (_removed) return;
            _removed = true;
            CharacterOwner.OnQuit -= ParticipantGone;
            CharacterOwner.OnDeleted -= ParticipantGone;
            CharacterOwner.OnDeath -= ParticipantGone;
            Target.OnQuit -= ParticipantGone;
            Target.OnDeleted -= ParticipantGone;
            if (Target is ICharacter ally) ally.OnDeath -= ParticipantGone;
            if (removeObstruction) Target.RemoveEffect(AssociatedEffect, true);
        }

        internal void RemoveAfterObstruction()
        {
            if (_removed) return;
            RemoveProtection(removeObstruction: false);
            CharacterOwner.RemoveEffect(this, true);
        }

        bool IRemoveOnMovementEffect.ShouldRemove()
        {
			if (Owner.ColocatedWith(Target))
            {
                return false;
            }

            if (CharacterOwner.Movement != null && CharacterOwner.Movement == (Target as IMove)?.Movement)
            {
                return false;
            }

            return true;
        }

        #region Implementation of ILDescSuffixEffect

        public string SuffixFor(IPerceiver voyeur)
        {
            return
                $"interposing {Owner.ApparentGender(voyeur).Reflexive()} between {Target.HowSeen(voyeur)} and any ranged attacks";
        }

        public bool SuffixApplies()
        {
            return ProtectionActive;
        }

        #endregion

        #region Implementation of IScoreAddendumEffect

        public bool ShowInScore => ProtectionActive;
        public bool ShowInHealth => false;

        public string ScoreAddendum =>
            $"You are interposing yourself between ranged attacks against {Target.HowSeen(CharacterOwner)}.";

        #endregion
    }

    public ICharacter Intercessor { get; set; }

    private readonly PassivelyInterceding _pairedIntercession;

    protected PassiveInterdiction(IPerceivable owner, ICharacter intercessor, PassivelyInterceding pairedIntercession = null) : base(owner, null)
    {
        Intercessor = intercessor;
        _pairedIntercession = pairedIntercession;
    }

    protected override string SpecificEffectType => "PassiveInterdiction";

    public override string Describe(IPerceiver voyeur)
    {
        return $"Being passively protected by the intercession of {Intercessor.HowSeen(voyeur)}.";
    }

    public override bool Applies(object target)
    {
        return IsObstructedFrom(Owner, Intercessor, target as IPerceivable);
    }

    public IPerceivable Obstruction => Intercessor;

    public bool IsObstructedFrom(IPerceivable target, IPerceivable intercessor, [CanBeNull] IPerceivable attackOrigin)
    {
        if (_pairedIntercession?.ProtectionActive == false ||
            intercessor != Intercessor || target != Owner || attackOrigin == Intercessor ||
            attackOrigin == target)
        {
            return false;
        }

        if (target is ICombatant c1 && attackOrigin is ICombatant c2 &&
            (c1.CombatTarget == c2 || c2.CombatTarget == c1) && c1.IsEngagedInMelee &&
            c2.IsEngagedInMelee)
        {
            return false;
        }

        SizeCategory targetSize = (target as IHaveContextualSizeCategory)?.CurrentContextualSize(SizeContext.RangedTarget) ??
                         GameItems.SizeCategory.Normal;
        SizeCategory intercessorSize =
            (intercessor as IHaveContextualSizeCategory)?.CurrentContextualSize(SizeContext.RangedTarget) ??
            GameItems.SizeCategory.Normal;
        int diff = (int)targetSize - (int)intercessorSize;
        double chance = 0.0;
        if (diff <= -2)
        {
            chance = 1.0;
        }
        else
        {
            switch (diff)
            {
                case -1:
                    chance = 0.9;
                    break;
                case 0:
                    chance = 0.75;
                    break;
                case 1:
                    chance = 0.5;
                    break;
                case 2:
                    chance = 0.33;
                    break;
                case 3:
                    chance = 0.1;
                    break;
            }
        }

        return RandomUtilities.Roll(1.0, chance);
    }

    bool IRemoveOnMovementEffect.ShouldRemove()
    {
		if (Owner.ColocatedWith(Intercessor))
        {
            return false;
        }

        if (Intercessor.Movement != null && Intercessor.Movement == (Owner as IMove)?.Movement)
        {
            return false;
        }

        return true;
    }

    public override void RemovalEffect()
    {
        base.RemovalEffect();
        _pairedIntercession?.RemoveAfterObstruction();
    }
}
