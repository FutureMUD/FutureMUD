using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.Magic.Environment;
using MudSharp.Effects.Interfaces;
using MudSharp.Effects.Concrete;

namespace MudSharp.Effects;

public class EffectHandler : IEffectHandler
{
    private bool _hasSaveableScheduledEffects;

    public EffectHandler(IPerceivable parent)
    {
        Parent = parent;
    }

    public bool EffectsChanged
    {
        get => Parent.EffectsChanged;
        set => Parent.EffectsChanged = value;
    }

    #region IEffectHandler Members

    public IPerceivable Parent { get; set; }

    public IFuturemud Gameworld => Parent.Gameworld;

    #endregion

    #region IHaveEffects Members

    private readonly List<IEffect> _effects = new();
    public IEnumerable<IEffect> Effects => _effects;

    public IEnumerable<T> EffectsOfType<T>(Predicate<T> predicate = null) where T : class, IEffect
    {
        return predicate == null ? _effects.OfType<T>() : _effects.OfType<T>().Where(x => predicate(x));
    }

    public bool AffectedBy<T>() where T : class, IEffect
    {
        return _effects.Any(x => x.IsEffectType<T>());
    }

    public bool AffectedBy<T>(object target) where T : class, IEffect
    {
        return _effects.Any(x => x.IsEffectType<T>(target));
    }

    public bool AffectedBy<T>(Predicate<T> predicate) where T : class, IEffect
    {
        return _effects.OfType<T>().Any(x => predicate(x));
    }

    public bool AffectedBy<T>(object target, object thirdparty) where T : class, IEffect
    {
        return _effects.Any(x => x.IsEffectType<T>(target, thirdparty));
    }

	// Pain tolerance changes on individual wound notifications. It controls passing out, never
	// contact, posture or protection. Settling the entire world here replays exposure between
	// organs of one hypoxia tick. Any resulting posture change has its own settlement boundary.
	private IDisposable ExposureChange(IEffect effect) =>
		effect is PainTolerance ? null : MudSharp.Form.Material.EnvironmentalExposureService.Changing(Parent);

    public void AddEffect(IEffect effect)
    {
		using var atmosphereChange = Parent is MudSharp.Construction.IRoom room && effect is IAffectAtmosphere or IRoomWeatherEffect
			? MudSharp.Form.Material.EnvironmentalExposureService.ChangingEnvironment(room) : null;
		using var exposureChange = ExposureChange(effect);
        if (!_effects.Contains(effect))
        {
            _effects.Add(effect);
			if (Gameworld is not null && effect is IPossessedBodyEffect or ILiveBodyPossessionEffect or ICorpsePossessionEffect)
				MudSharp.Character.PossessionEffectIndex.For(Gameworld).Add(Parent, effect);
			if (effect is RoomTemplateInstance && Parent is MudSharp.Construction.IRoom instanceRoom)
				MudSharp.Construction.RoomTemplateInstanceIndex.For(Gameworld).Refresh(instanceRoom);
        }
#if DEBUG
        else
        {
            throw new ApplicationException("An effect was added twice.");
        }
#endif
        effect.InitialEffect();
        if (effect is IPauseAIEffect or IPossessedBodyEffect or ILiveBodyPossessionEffect or ICorpsePossessionEffect)
        {
            var character = Parent as MudSharp.Character.ICharacter ??
                            (Parent as MudSharp.Body.IBody)?.Actor;
            if (character is not null) MudSharp.NPC.AI.NpcAgentRuntime.Invalidate(character);
        }
        if (effect.SavingEffect)
        {
            EffectsChanged = true;
        }
		NotifyCastingInputChange(effect);
		NotifyNauseaInputChange(effect);
    }

	/// <summary>Reconciles runtime inputs after a mutable effect's values change in place.</summary>
	public void NotifyEffectUpdated(IEffect effect)
	{
		if (!_effects.Contains(effect)) return;
		NotifyCastingInputChange(effect);
		NotifyNauseaInputChange(effect);
	}

    public void AddEffect(IEffect effect, TimeSpan duration)
    {
        AddEffect(effect);
        if (duration >= TimeSpan.Zero && duration != TimeSpan.MaxValue)
        {
            Gameworld.EffectScheduler.Reschedule(effect, duration);
            if (effect.SavingEffect)
            {
                _hasSaveableScheduledEffects = true;
            }
        }
    }

    public void RemoveEffect(IEffect effect, bool fireRemovalAction = false)
    {
		using var atmosphereChange = Parent is MudSharp.Construction.IRoom room && effect is IAffectAtmosphere or IRoomWeatherEffect
			? MudSharp.Form.Material.EnvironmentalExposureService.ChangingEnvironment(room) : null;
		using var exposureChange = ExposureChange(effect);
        if (fireRemovalAction || effect is ILandRejuvenationEffect ||
			effect is IMagicSpellEffectParent parent && parent.SpellEffects.OfType<ILandRejuvenationEffect>().Any())
        {
            effect.RemovalEffect();
        }

		var removed = _effects.Remove(effect);
		if (removed)
		{
			if (Gameworld is not null && effect is IPossessedBodyEffect or ILiveBodyPossessionEffect or ICorpsePossessionEffect)
				MudSharp.Character.PossessionEffectIndex.For(Gameworld).Remove(effect);
			if (effect is RoomTemplateInstance && Parent is MudSharp.Construction.IRoom instanceRoom)
				MudSharp.Construction.RoomTemplateInstanceIndex.For(Gameworld).Refresh(instanceRoom);
		}
		if (removed && effect is IEffectRemovalNotification notification) notification.OnRemovedFromOwner();
		NotifyCastingInputChange(effect);
		NotifyNauseaInputChange(effect);
        Gameworld.EffectScheduler.Unschedule(effect);
        if (effect.SavingEffect)
        {
            EffectsChanged = true;
        }

        if (_hasSaveableScheduledEffects &&
            !_effects.Any(x => x.SavingEffect && Gameworld.EffectScheduler.IsScheduled(x)))
        {
            _hasSaveableScheduledEffects = false;
        }
		if (removed && effect is IHealthCheckAfterRemovalEffect healthCheckEffect &&
		    Parent is MudSharp.Character.ICharacter { Body: not null } character &&
		    healthCheckEffect.ShouldCheckHealthAfterRemoval(character))
		{
			character.CheckHealthStatus();
		}
    }

    public void RemoveAllEffects()
    {
        var effects = _effects.ToList();
		using var capacityChange = DeferAttributeCapacityChanges(effects);
        foreach (IEffect effect in effects)
        {
            RemoveEffect(effect);
        }
    }

	// Only a retirement adapter that has checked every exact effect and committed
	// row removal may use this. Its scheduler has already been deregistered.
	internal void ForgetCommittedRetirementEffects()
	{
		foreach (var effect in _effects) MudSharp.Character.PossessionEffectIndex.For(Gameworld).Remove(effect);
		_effects.Clear();
		if (Parent is MudSharp.Construction.IRoom room) MudSharp.Construction.RoomTemplateInstanceIndex.For(Gameworld).Refresh(room);
		_hasSaveableScheduledEffects = false;
	}

	private void NotifyNauseaInputChange(IEffect effect)
	{
		if (effect is not ICauseDrugEffect cause || !cause.AffectedDrugTypes.Contains(MudSharp.Health.DrugType.Nausea)) return;
		var body = Parent as MudSharp.Body.IBody ?? (Parent as MudSharp.Character.ICharacter)?.Body;
		body?.RefreshNausea();
	}

	private void NotifyCastingInputChange(IEffect effect)
	{
		var physicalInput = effect is ISilencedEffect or IBodypartIneffectiveEffect or ILimbIneffectiveEffect or IForceParalysisEffect;
		var capacityInput = effect is ITraitBonusEffect or MudSharp.Health.IMaximumHitPointsBonusEffect or MudSharp.Health.IMagicResourceCapacityBonusEffect or MudSharp.Effects.Concrete.PsychicSuppressionEffect or MudSharp.Magic.IEquippedItemBonusEffect;
		if (!physicalInput && !capacityInput) return;
		var actor = Parent as MudSharp.Character.ICharacter ?? (Parent as MudSharp.Body.IBody)?.Actor ??
			(Parent as MudSharp.GameItems.IGameItem)?.InInventoryOf?.Actor;
		if (actor is null) return;
		if (effect is MudSharp.Magic.IEquippedItemBonusEffect && actor.Body is MudSharp.Body.Implementations.Body body)
			body.ReconcileEquippedSpellBonuses();
		if (physicalInput) Gameworld.MagicCasting?.NotifyPracticeInputsChanged(actor);
		if (capacityInput) Gameworld.MagicCasting?.NotifyCapacityChange(actor);
	}

#nullable enable annotations
	private IDisposable? DeferAttributeCapacityChanges(IEnumerable<IEffect> effects)
#nullable restore annotations
	{
		if (!effects.Any(x => x is ITraitBonusEffect or MudSharp.Health.IMaximumHitPointsBonusEffect or MudSharp.Health.IMagicResourceCapacityBonusEffect or MudSharp.Effects.Concrete.PsychicSuppressionEffect ||
			x is IMagicSpellEffectParent parent && parent.SpellEffects.Any(child =>
				child is ITraitBonusEffect or MudSharp.Health.IMaximumHitPointsBonusEffect or MudSharp.Health.IMagicResourceCapacityBonusEffect or MudSharp.Effects.Concrete.PsychicSuppressionEffect or MudSharp.Magic.IEquippedItemBonusEffect))) return null;
		var actor = Parent as MudSharp.Character.Character ??
			(Parent as MudSharp.Body.IBody)?.Actor as MudSharp.Character.Character;
		return actor?.DeferCastingCapacityReconciliationForMutation();
	}

    public void RemoveAllEffects(Predicate<IEffect> predicate, bool fireRemovalAction = false)
    {
        var effects = _effects.Where(x => predicate(x)).ToList();
		using var capacityChange = DeferAttributeCapacityChanges(effects);
        foreach (IEffect effect in effects)
        {
            RemoveEffect(effect, fireRemovalAction);
        }
    }

    public bool RemoveAllEffects<T>(Predicate<T> predicate = null, bool fireRemovalAction = false) where T : IEffect
    {
        List<T> effects = (predicate != null ? _effects.OfType<T>().Where(x => predicate(x)) : _effects.OfType<T>())
            .ToList();
		using var capacityChange = DeferAttributeCapacityChanges(effects.Cast<IEffect>());
        foreach (T effect in effects)
        {
            RemoveEffect(effect, fireRemovalAction);
        }

        return effects.Any();
    }

    public void Reschedule(IEffect effect, TimeSpan newDuration)
    {
        Gameworld.EffectScheduler.Reschedule(effect, newDuration);
        EffectsChanged = true;
    }

    public void RescheduleIfLonger(IEffect effect, TimeSpan newDuration)
    {
        Gameworld.EffectScheduler.RescheduleIfLonger(effect, newDuration);
        EffectsChanged = true;
    }

    public TimeSpan ScheduledDuration(IEffect effect)
    {
        return Gameworld.EffectScheduler.RemainingDuration(effect);
    }

    public void AddDuration(IEffect effect, TimeSpan addedDuration)
    {
        if (!Gameworld.EffectScheduler.IsScheduled(effect))
        {
            return;
        }

        Gameworld.EffectScheduler.Reschedule(effect,
            Gameworld.EffectScheduler.RemainingDuration(effect) + addedDuration);
        EffectsChanged = true;
    }

    public void RemoveDuration(IEffect effect, TimeSpan removedDuration, bool fireRemovalActionIfRemoved = false)
    {
        if (!Gameworld.EffectScheduler.IsScheduled(effect))
        {
            return;
        }

        TimeSpan remaining = Gameworld.EffectScheduler.RemainingDuration(effect);
        if (remaining - removedDuration < TimeSpan.Zero)
        {
            RemoveEffect(effect, fireRemovalActionIfRemoved);
            return;
        }

        Gameworld.EffectScheduler.Reschedule(effect, remaining - removedDuration);
        EffectsChanged = true;
    }

    public PerceptionTypes GetPerception(PerceptionTypes type)
    {
        List<IEffect> effects = _effects.Where(x => x.Applies()).ToList();
        PerceptionTypes granting = effects.Aggregate(PerceptionTypes.None,
            (current, effect) => current | effect.PerceptionGranting);
        PerceptionTypes denying = effects.Aggregate(PerceptionTypes.None,
            (current, effect) => current | effect.PerceptionDenying);
        return (type | granting) & ~denying;
    }

    public bool HiddenFromPerception(PerceptionTypes type, PerceiveIgnoreFlags
        flags = PerceiveIgnoreFlags.None)
    {
        return _effects.Where(x => x.Applies()).Aggregate(type, (prev, effect) => prev & ~effect.Obscuring) !=
               PerceptionTypes.None;
    }

    public bool HiddenFromPerception(IPerceiver voyeur, PerceptionTypes type,
        PerceiveIgnoreFlags flags = PerceiveIgnoreFlags.None)
    {
        return _effects.Where(x => x.Applies(voyeur, flags))
                       .Aggregate(type, (prev, effect) => prev & ~effect.Obscuring) !=
               PerceptionTypes.None;
    }

    #endregion
}
