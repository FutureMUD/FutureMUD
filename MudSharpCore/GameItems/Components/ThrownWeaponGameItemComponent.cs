using MudSharp.Combat.Moves;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;

namespace MudSharp.GameItems.Components;

public class ThrownWeaponGameItemComponent : GameItemComponent, IRangedWeapon, IMeleeWeapon, IConditionDegradingComponent
{
	public IEnumerable<DamageType> ProjectileDamageTypes => _prototype.MeleeWeaponType.Attacks
		.OrderByDescending(x => x.Weighting).Take(1).Select(x => x.Profile.DamageType);
    protected ThrownWeaponGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;
    public bool ConditionDegradesOnUse => _prototype.ConditionMaintenance.ConditionDegradesOnUse;
    public int ItemQualityStages => _prototype.ConditionMaintenance.QualityPenaltyStages(Parent);

    public void UseCondition(ItemConditionUseContext context)
    {
        _prototype.ConditionMaintenance.UseCondition(Parent, context);
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new ThrownWeaponGameItemComponent(this, newParent, temporary);
    }

    #region Implementation of IDamageSource

    public IDamage GetDamage(IPerceiver perceiverSource, OpposedOutcome opposedOutcome)
    {
        throw new NotImplementedException();
    }

    #endregion

    #region Implementation of IUseTrait

    public ITraitDefinition Trait => _prototype.RangedWeaponType.FireTrait;

    #endregion

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (ThrownWeaponGameItemComponentProto)newProto;
    }

    protected override string SaveToXml()
    {
        return new XElement("Definition", new XElement("Wielded", PrimaryWieldedLocation?.Id ?? 0)).ToString();
    }

	private Damage BuildThrownDamage(ICharacter actor, IPerceiver target, IBodypart bodypart,
		OpposedOutcome defenseOutcome, IReadOnlyList<IMagicProjectilePayloadEffect> payloadEffects)
	{
		var shotValues = new (string Name, object Value)[]
		{
			("quality", (int)Parent.Quality + (int)Math.Round(payloadEffects.Sum(x => x.ProjectileQualityBonus))),
			("degree", (int)defenseOutcome.Degree), ("degrees", (int)defenseOutcome.Degree),
			("range", actor.DistanceBetween(target, 10)), ("inmelee", actor.MeleeRange ? 1 : 0),
			("pointblank", ReferenceEquals(actor, target) ? 1 : 0)
		};
		var weaponDamage = _prototype.RangedWeaponType.DamageBonusExpression.EvaluateWith(actor,
			_prototype.RangedWeaponType.FireTrait, values: shotValues);
		var secondaryValues = shotValues.Append(("damage", (object)weaponDamage)).ToArray();
		return new Damage
        {
            ActorOrigin = actor,
            ToolOrigin = Parent,
            Bodypart = bodypart,
            DamageAmount = Math.Max(0.0, weaponDamage + payloadEffects.Sum(x => x.ProjectileDamageBonus)),
            DamageType = _prototype.MeleeWeaponType.Attacks.FirstMax(x => x.Weighting).Profile.DamageType,
            PainAmount = Math.Max(0.0, (_prototype.RangedWeaponType.PainBonusExpression?.EvaluateWith(actor,
				_prototype.RangedWeaponType.FireTrait, values: secondaryValues) ?? 0.0) + payloadEffects.Sum(x => x.ProjectilePainBonus)),
            StunAmount = Math.Max(0.0, (_prototype.RangedWeaponType.StunBonusExpression?.EvaluateWith(actor,
				_prototype.RangedWeaponType.FireTrait, values: secondaryValues) ?? 0.0) + payloadEffects.Sum(x => x.ProjectileStunBonus)),
            LodgableItem = Parent
        };

	}

    #region Implementation of IRangedWeapon

    public bool CanBeAimedAtSelf => false;
    public string FireVerbForEchoes => "throw|throws";
    IRangedWeaponType IRangedWeapon.WeaponType => _prototype.RangedWeaponType;
    IWeaponType IMeleeWeapon.WeaponType => _prototype.MeleeWeaponType;
    WeaponClassification IRangedWeapon.Classification => _prototype.RangedWeaponType.Classification;
    WeaponClassification IMeleeWeapon.Classification => _prototype.MeleeWeaponType.Classification;
    public Difficulty AimDifficulty => _prototype.RangedWeaponType.BaseAimDifficulty;
    public Difficulty BaseBlockDifficulty => Difficulty.Easy;
    public Difficulty BaseDodgeDifficulty => Difficulty.Hard;

    private IWield _primaryWieldedLocation;

    public IWield PrimaryWieldedLocation
    {
        get => _primaryWieldedLocation;
        set
        {
            _primaryWieldedLocation = value;
            Changed = true;
        }
    }

    public bool AlwaysRequiresTwoHandsToWield => _prototype.RangedWeaponType.AlwaysRequiresTwoHandsToWield;

    /// <inheritdoc />
    public bool CanWield(ICharacter actor)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


        return _prototype.CanWieldProg?.ExecuteBool(false, actor, Parent) ?? true;
    }

    /// <inheritdoc />
    public string WhyCannotWield(ICharacter actor)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return string.Empty;


        return _prototype.WhyCannotWieldProg?.ExecuteString(actor, Parent) ?? "You can't wield that for an unknown reason.";
    }

    public bool ReadyToFire => true;

    public int LoadStage => 0;

    public IEnumerable<IGameItem> MagazineContents => Enumerable.Empty<IGameItem>();
    public IEnumerable<IGameItem> AllContainedItems => MagazineContents;

    public bool IsLoaded => true;

    public bool IsReadied => true;

    public bool CanUnload(ICharacter loader)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return false;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return false;
        }

        return false;
    }

    public string WhyCannotUnload(ICharacter loader)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return string.Empty;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

        return "That is not something that can be unloaded. What would you do, just drop it?";
    }

    public IEnumerable<IGameItem> Unload(ICharacter loader)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return [];


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return [];
        }

        return Enumerable.Empty<IGameItem>();
    }

    public bool CanLoad(ICharacter loader, bool ignoreEmpty = false, LoadMode mode = LoadMode.Normal)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return false;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return false;
        }

        return false;
    }

    public string WhyCannotLoad(ICharacter loader, bool ignoreEmpty = false, LoadMode mode = LoadMode.Normal)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return string.Empty;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

        return "That is not something that needs to be loaded! Just throw the thing!";
    }

    public void Load(ICharacter loader, bool ignoreEmpty = false, LoadMode mode = LoadMode.Normal)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            loader?.OutputHandler.Send(manipulationReason);
            return;
        }

        // Do nothing
    }

    public bool CanFire(ICharacter actor, IPerceivable target)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


        if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
        {
            return false;
        }

        return actor.Body.CanUnwield(Parent);
    }

    public string WhyCannotFire(ICharacter actor, IPerceivable target)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return string.Empty;


        if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

        if (!actor.Body.CanUnwield(Parent))
        {
            return actor.Body.WhyCannotUnwield(Parent);
        }

        throw new NotImplementedException(
            "Unknown WhyCannotFire reason in ThrownWeaponGameItemComponent.WhyCannotFire");
    }

    public void Fire(ICharacter actor, IPerceiver target, Outcome shotOutcome, Outcome coverOutcome,
        OpposedOutcome defenseOutcome, IBodypart bodypart, IEmoteOutput defenseEmote, IPerceiver originalTarget)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;


        if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
        {
            actor?.OutputHandler.Send(manipulationReason);
            return;
        }

        var completion = new ProjectileCustodyCompletion(actor, Parent, target, awaitDetach: true);
        var impact = completion.CaptureImpact(target);
        try
        {
            actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ hurl|hurls $1 at $0.", actor, target, Parent),
                style: OutputStyle.CombatMessage));
            if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;
            if (defenseEmote != null)
            {
                originalTarget.OutputHandler.Handle(defenseEmote);
            }

            if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;
            actor.Body.Take(Parent);
            completion.ArmAfterDetach();
            if (!completion.IsUnclaimed) return;
			MudSharp.NPC.AI.CommandExecutionScope.MarkRangedShotCommitted(actor);
			MudSharp.Effects.Concrete.UnseenCombatOpening.Consume(actor, (originalTarget ?? target) as ICharacter);
            void FinishDetachedThrow() => completion.Finish();
            void PlaceThrownProjectile(bool preventPickup = false)
            {
                completion.PlaceAt(impact, allowMerge: true);
                if (preventPickup && completion.IsAt(impact) &&
                    MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) && actor.Combat != null)
                    Parent.AddEffect(new CombatNoGetEffect(Parent, actor.Combat), TimeSpan.FromSeconds(20));
            }
            if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) { FinishDetachedThrow(); return; }
            actor.Aim = null;
            if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) { FinishDetachedThrow(); return; }
            IEnumerable<IRoomExit> path = actor.PathBetween(target, 10, false, false, true);
            string dirDesc = path.Select(x => x.OutboundDirection).DescribeDirection();
            string oppDirDesc = path.Select(x => x.OutboundDirection).DescribeOppositeDirection();
            foreach (IRoom room in actor.RoomsUnderneathFlight(target, 10).ToArray())
            {
                if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) || !completion.IsUnclaimed) return;
                room.Handle(
                    room.OutdoorsType(null) == RoomOutdoorsType.Outdoors
                        ? new EmoteOutput(new Emote(
                            $"@ fly|flies overhead from the {oppDirDesc} towards the {dirDesc}", Parent))
                        : new EmoteOutput(
                            new Emote($"@ fly|flies through the area from the {oppDirDesc} towards the {dirDesc}",
                                Parent)));
            }

            if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) || !completion.IsUnclaimed) return;
            if (actor.Location != target.Location)
            {
                target.OutputHandler.Handle(
                    new EmoteOutput(new Emote($"$1 $1|fly|flies in from the {oppDirDesc}.", target, target, Parent)));
            }
            else if (actor.RoomLayer != target.RoomLayer)
            {
                target.OutputHandler.Handle(new EmoteOutput(
                    new Emote(
                        $"$1 $1|fly|flies in from {(target.RoomLayer.IsHigherThan(actor.RoomLayer) ? "below" : "above")}.",
                        target, target, Parent), style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            }

            if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) || !completion.IsUnclaimed) return;
            var payloadEffects = new List<IMagicProjectilePayloadEffect>();
            foreach (var payload in Parent.EffectsOfType<IMagicProjectilePayloadEffect>().ToArray())
            {
                if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) { FinishDetachedThrow(); return; }
                var applies = payload.AppliesToProjectileAttack(actor, target, Parent);
                if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) { FinishDetachedThrow(); return; }
                if (applies && Parent.EffectsOfType<IMagicProjectilePayloadEffect>().Contains(payload)) payloadEffects.Add(payload);
            }
			var damage = BuildThrownDamage(actor, target, bodypart, defenseOutcome, payloadEffects);
            if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) { FinishDetachedThrow(); return; }
            UseCondition(new ItemConditionUseContext(ItemConditionUseKind.RangedFire, shotOutcome,
                (int)(defenseOutcome?.Degree ?? OpposedOutcomeDegree.None)));

            if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) || !completion.IsUnclaimed) return;
            List<IWound> wounds = new();
			var effectiveCover = target is ICharacter targetCharacter
				? VehicleCombatService.Instance.ResolveEffectiveRangedCover(actor, targetCharacter)
				: null;
			var cover = effectiveCover?.Cover ?? target.Cover?.Cover;
			var coverItem = effectiveCover?.Provider ?? target.Cover?.CoverItem?.Parent;
			if (shotOutcome.IsPass() && coverOutcome.IsFail() && cover is not null)
            {
                // Shot would've hit if it wasn't for cover
				bool strikeCover = cover.CoverType == CoverType.Hard || shotOutcome == Outcome.MajorPass ||
                                  coverOutcome == Outcome.MinorFail;
                if (strikeCover)
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote($"The {Parent.Name} strikes $?1|$1, ||$$0's cover!", target, target,
							coverItem)));
                    actor.Send("You hit your target's cover instead.".Colour(Telnet.Yellow));
					if (effectiveCover?.IsVehicleCover != true)
					{
						completion.SetFallback(impact);
						wounds.AddRange(coverItem?.CommandSufferDamage(damage) ?? Enumerable.Empty<IWound>());
                        completion.PreserveWoundClaim(wounds);
					}
                    wounds.ProcessPassiveWounds();
                    defenseOutcome = new OpposedOutcome(OpposedOutcomeDirection.Opponent, OpposedOutcomeDegree.Total);
                }
            }

            if (defenseOutcome.Outcome == OpposedOutcomeDirection.Opponent)
            {
                target.OutputHandler.Handle(
                    new EmoteOutput(new Emote(
                        $"The {Parent.Name} {(shotOutcome.IsPass() ? "narrowly misses @!" : "misses @ by a wide margin.")}",
                        target, Parent)));
                if (!actor.ColocatedWith(target))
                {
                    actor.Send("You missed your target.".Colour(Telnet.Red));
                }

                if (wounds.All(x => x.Lodged != Parent))
                {
                    PlaceThrownProjectile(preventPickup: true);
                }

                return;
            }

            if (!target.ColocatedWith(actor))
            {
                actor.Send("You hit your target.".Colour(Telnet.BoldGreen));
            }

            if (target is ICharacter targetChar)
            {
                if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) || !completion.IsUnclaimed) return;
                completion.SetFallback(impact);
                wounds.AddRange(targetChar.Body.CommandSufferDamage(damage));
                completion.PreserveWoundClaim(wounds);
                if (!wounds.Any())
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(
                            new Emote(
                                $"$1 hit|hits $0 on &0's {bodypart.FullDescription()} but bounces right off without causing any damage!",
                                target, target, Parent)));
                    PlaceThrownProjectile(preventPickup: true);

                    return;
                }

                if (wounds.Any(x => x.Lodged == Parent))
                {
                    IWound lodgedWound = wounds.First(x => x.Lodged == Parent);
                    if (lodgedWound.Parent == targetChar)
                    {
                        target.OutputHandler.Handle(
                            new EmoteOutput(
                                new Emote(
                                    $"$0 lodges in $1's {lodgedWound.Bodypart.FullDescription()}!",
                                    target, Parent, target)));
                    }
                    else
                    {
                        target.OutputHandler.Handle(
                            new EmoteOutput(new Emote($"$0 lodges in $1's !2!", target, Parent, target,
                                lodgedWound.Parent)));
                    }

                    wounds.ProcessPassiveWounds();
					if (MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) WeaponPoisonDeliveryHelper.DeliverFromWeapon(actor, Parent, wounds);
                    return;
                }

                PlaceThrownProjectile();
                if (!completion.IsAt(impact) || !MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor))
                {
                    wounds.ProcessPassiveWounds();
                    return;
                }
                target.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote($"$0 strikes $1's {bodypart.FullDescription()}, and then falls to the ground!", target,
                            Parent, target)));
                wounds.ProcessPassiveWounds();
				if (MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) WeaponPoisonDeliveryHelper.DeliverFromWeapon(actor, Parent, wounds);
                return;
            }

            if (target is IGameItem targetItem)
            {
                if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) || !completion.IsUnclaimed) return;
                completion.SetFallback(impact);
                wounds.AddRange(targetItem.CommandSufferDamage(damage));
                completion.PreserveWoundClaim(wounds);
                if (!wounds.Any())
                {
                    target.OutputHandler.Handle(
                        new EmoteOutput(new Emote("$1 hit|hits $0 but bounces right off without causing any damage!",
                            targetItem, targetItem, Parent)));
                    PlaceThrownProjectile(preventPickup: true);

                    return;
                }

                if (wounds.Any(x => x.Lodged == Parent))
                {
                    target.OutputHandler.Handle(new EmoteOutput(new Emote($"$0 lodges in $1!", actor, Parent, target)));
                    wounds.ProcessPassiveWounds();
                    return;
                }

                PlaceThrownProjectile();
                if (!completion.IsAt(impact) || !MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor))
                {
                    wounds.ProcessPassiveWounds();
                    return;
                }
                target.OutputHandler.Handle(
                    new EmoteOutput(new Emote($"$0 strikes $1, and then falls to the ground!", actor, Parent, target)));
                wounds.ProcessPassiveWounds();
                return;
            }

            throw new NotImplementedException("Unknown target type in Fire.");
        }
        finally
        {
            completion.Finish();
        }
    }

    public bool CanReady(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return false;


        if (!ItemManipulationGuard.CanManipulate(readier, out var manipulationReason, Parent))
        {
            return false;
        }

        return false;
    }

    public string WhyCannotReady(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return string.Empty;


        if (!ItemManipulationGuard.CanManipulate(readier, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

        return $"{Parent.HowSeen(readier, true)} is not something that needs to be readied. Just throw the thing!";
    }

    public bool Ready(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return false;


        if (!ItemManipulationGuard.CanManipulate(readier, out var manipulationReason, Parent))
        {
            return false;
        }

        readier.Send(WhyCannotReady(readier));
        return false;
    }

    public bool CanUnready(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return false;


        return false;
    }

    public string WhyCannotUnready(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return string.Empty;


        return $"{Parent.HowSeen(readier, true)} is not something that needs to be unreadied.";
    }

    public bool Unready(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return false;


        readier.Send(WhyCannotUnready(readier));
        return false;
    }

    #endregion

    #region Constructors

    public ThrownWeaponGameItemComponent(ThrownWeaponGameItemComponentProto proto, IGameItem parent,
        bool temporary = false)
        : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public ThrownWeaponGameItemComponent(MudSharp.Models.GameItemComponent component,
        ThrownWeaponGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    private void LoadFromXml(XElement root)
    {
        PrimaryWieldedLocation =
            Gameworld.BodypartPrototypes.Get(long.Parse(root.Element("Wielded")?.Value ?? "0")) as IWield;
    }

    public ThrownWeaponGameItemComponent(ThrownWeaponGameItemComponent rhs, IGameItem newParent,
        bool temporary = false) : base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    #endregion

    #region Overrides of GameItemComponent

    /// <summary>
    ///     This property indicates whether this IGameItemComponent acts as a decorator for the IGameItem's description
    /// </summary>
    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Evaluate;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        if (type == DescriptionType.Evaluate)
        {
            IMeleeWeapon mw = (IMeleeWeapon)this;
            IRangedWeapon rw = (IRangedWeapon)this;
            return
                $"This is a throwing weapon of type {rw.WeaponType.Name.Colour(Telnet.Cyan)}.\nIt uses the {rw.WeaponType.FireTrait.Name.Colour(Telnet.Green)} skill when thrown.\nThis is also a melee weapon of type {mw.WeaponType.Name.Colour(Telnet.Cyan)}.\nIt uses the {mw.WeaponType.AttackTrait.Name.Colour(Telnet.Green)} skill for attack and {(mw.WeaponType.ParryTrait == mw.WeaponType.AttackTrait ? "defense" : $"the {mw.WeaponType.ParryTrait.Name.Colour(Telnet.Green)} skill for defense")}.\nIt is classified as {rw.WeaponType.Classification.Describe().Colour(Telnet.Green)}.";
        }

        return description;
    }

    #endregion
}
