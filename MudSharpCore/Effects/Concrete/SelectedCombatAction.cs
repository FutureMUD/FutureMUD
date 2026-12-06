using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.GameItems;
using MudSharp.Vehicles;
using MudSharp.NPC.AI;

namespace MudSharp.Effects.Concrete;

public class SelectedCombatAction : CombatEffectBase, ISelectedCombatAction
{
	internal sealed class BackstabAction(BackstabChoice choice, ICharacter target) : CombatActionType
	{
		public override ICombatMove GetCombatMove(ICharacter actor)
		{
			if (BackstabCombat.Validate(actor, target, choice, out var error)) return choice.CreateMove(actor, target);
			actor.OutputHandler.Send(error);
			return null;
		}
		public override string Describe(IPerceiver voyeur) => $"backstabbing {target.HowSeen(voyeur)}";
	}
	internal static SelectedCombatAction GetEffectBackstab(ICharacter actor, ICharacter target, BackstabChoice choice) =>
		new(actor, new BackstabAction(choice, target));

	internal class MagicSmashAction : CombatActionType
	{
		public required Magic.Powers.IMagicSmashPower Power { get; init; }
		public required IGameItem Target { get; init; }
		public override ICombatMove GetCombatMove(ICharacter actor) => new MagicPowerSmashItemMove(actor, Target, Power);
		public override string Describe(IPerceiver voyeur) => $"smashing {Target.HowSeen(voyeur)} with {Power.Name}";
	}
	public static SelectedCombatAction GetEffectMagicSmash(ICharacter actor, IGameItem target, Magic.Powers.IMagicSmashPower power)
		=> new(actor, new MagicSmashAction { Power = power, Target = target });
	internal class MagicAttackAction : CombatActionType
	{
		public required Magic.Powers.MagicAttackPower Power { get; init; }
		public required ICharacter Target { get; init; }
		public override ICombatMove GetCombatMove(ICharacter actor) => Power.CreateMove(actor, Target);
		public override string Describe(IPerceiver voyeur) => $"using {Power.Name} against {Target.HowSeen(voyeur)}";
	}
	public static SelectedCombatAction GetEffectMagicAttack(ICharacter actor, ICharacter target, Magic.Powers.MagicAttackPower power)
		=> new(actor, new MagicAttackAction { Power = power, Target = target });
    internal abstract class CombatActionType
    {
        public abstract ICombatMove GetCombatMove(ICharacter actor);
        public abstract string Describe(IPerceiver voyeur);
		public virtual string CombatEndedMessage => null;
		public virtual bool CanResolveWithoutTarget => false;
    }

	internal sealed class ClinchAction(ICharacter target, bool breaking) : CombatActionType
	{
		public override string CombatEndedMessage => ClinchCombat.TargetLost;

		public override ICombatMove GetCombatMove(ICharacter actor)
		{
			var reason = breaking ? ClinchCombat.WhyCannotBreak(actor, target) : ClinchCombat.WhyCannotStart(actor, target);
			if (reason is not null)
			{
				actor.Send(reason);
				return null;
			}

			return breaking
				? new BreakClinchMove(actor, target) { IsManual = true }
				: new StartClinchMove(target) { Assailant = actor, IsManual = true };
		}

		public override string Describe(IPerceiver voyeur) => breaking ? "break the clinch" : $"clinch with {target.HowSeen(voyeur)}";
	}

	internal static SelectedCombatAction GetEffectClinch(ICharacter actor, ICharacter target, bool breaking) =>
		new(actor, new ClinchAction(target, breaking));

    internal class StruggleAction(IBeingGrappled hold) : CombatActionType
    {
        public override string CombatEndedMessage => hold is null ? null : GrappleCombat.FightEndedMessage;
		public override bool CanResolveWithoutTarget => hold is not null;

        public override string Describe(IPerceiver voyeur)
        {
            return $"struggle free from their impairment.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new StruggleMove { Assailant = actor, CapturedHold = hold };
        }
    }

    internal class BreakoutAction(IBeingGrappled[] holds) : CombatActionType
    {
        public override string CombatEndedMessage => GrappleCombat.FightEndedMessage;
		public override bool CanResolveWithoutTarget => true;

        public override string Describe(IPerceiver voyeur)
        {
            return "break free of the grapple";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new BreakoutMove(actor, holds);
        }
    }

    internal class ChargeAction(MeleeApproachSelection selection) : CombatActionType
    {
        public override string CombatEndedMessage => MeleeApproachSelection.FightEnded;
		public override bool CanResolveWithoutTarget => true;

        public override string Describe(IPerceiver voyeur)
        {
            return $"charge into melee with {selection.Target.HowSeen(voyeur)}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new ChargeToMeleeMove { Assailant = actor, Selection = selection };
        }
    }

    internal class MoveToMeleeAction(MeleeApproachSelection selection) : CombatActionType
    {
        public override string CombatEndedMessage => MeleeApproachSelection.FightEnded;
		public override bool CanResolveWithoutTarget => true;

        public override string Describe(IPerceiver voyeur)
        {
            return $"move into melee with {selection.Target.HowSeen(voyeur)}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new MoveToMeleeMove { Assailant = actor, Selection = selection };
        }
    }

    internal class BoardVehicleAction : CombatActionType
    {
        public IVehicle Vehicle { get; init; }
        public IVehicleOccupantSlotPrototype Slot { get; init; }
        public IVehicleAccessPoint AccessPoint { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return $"board {Vehicle.ExteriorItem.HowSeen(voyeur)}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new BoardVehicleCombatMove(actor, Vehicle, Slot, AccessPoint);
        }
    }

    internal class GetAction : CombatActionType
    {
        public IGameItem TargetItem { get; init; }

        public IEmote PlayerEmote { get; set; }

        public override string Describe(IPerceiver voyeur)
        {
            return $"get {TargetItem.HowSeen(voyeur)}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new RetrieveItemMove(actor, TargetItem);
        }
    }

    internal class DrawAction : CombatActionType
    {
        public IWieldable TargetItem { get; init; }

        public IWield SpecificHand { get; init; }

        public IEmote PlayerEmote { get; set; }

        public ItemCanWieldFlags Flags { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return
                $"draw {TargetItem.Parent.HowSeen(voyeur)}{(SpecificHand != null ? $" into their {SpecificHand.FullDescription()}" : "")}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new DrawAndWieldMove
            { Assailant = actor, Weapon = TargetItem, SpecificHand = SpecificHand, Flags = Flags };
        }
    }

    internal class WieldAction : CombatActionType
    {
        public IWieldable TargetItem { get; init; }

        public IWield SpecificHand { get; init; }

        public IEmote PlayerEmote { get; init; }

        public ItemCanWieldFlags Flags { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return $"wield {TargetItem.Parent.HowSeen(voyeur)}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new WieldMove
            {
                Assailant = actor,
                Item = TargetItem,
                SpecificHand = SpecificHand,
                PlayerEmote = PlayerEmote,
                Flags = Flags
            };
        }
    }

    internal class TakeCoverAction : CombatActionType
    {
        public CombatantCover Cover { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return
                $"take cover {(Cover.CoverItem != null ? $"behind {Cover.CoverItem.Parent.HowSeen(voyeur)}" : $"using {Cover.Cover.DescriptionString}")}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            if (!actor.CanSpendStamina(TakeCover.MoveStaminaCost(actor)))
            {
                return new TooExhaustedMove { Assailant = actor };
            }

            return new TakeCover
            {
                Assailant = actor,
                Cover = Cover
            };
        }
    }

    internal class RemoveItemAction : CombatActionType
    {
        public IGameItem Item { get; init; }
        public IEmote PlayerEmote { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return $"removing {Item.HowSeen(voyeur)}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new RemoveItemMove
            {
                Assailant = actor,
                Item = Item,
                PlayerEmote = PlayerEmote
            };
        }
    }

    internal class WearItemAction : CombatActionType
    {
        public IGameItem Item { get; init; }
        public IEmote PlayerEmote { get; init; }
        public string SpecificProfile { get; init; }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new WearItemMove
            {
                Assailant = actor,
                Item = Item,
                PlayerEmote = PlayerEmote,
                SpecificProfile = SpecificProfile
            };
        }

        public override string Describe(IPerceiver voyeur)
        {
            return $"wearing {Item.HowSeen(voyeur)}.";
        }
    }

    internal class AimItemAction : CombatActionType
    {
        public IPerceiver Target { get; init; }
        public IRangedWeapon Weapon { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return $"aim {Weapon.Parent.HowSeen(voyeur)} at {Target?.HowSeen(voyeur) ?? "the sky"}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            if (Target == null)
            {
                var aim = new AimInformation(null, actor, Enumerable.Empty<IRoomExit>(), Weapon);
                if (!CommandExecutionScope.TryContinue(actor)) { aim.ReleaseEvents(); return null; }
                actor.Aim = aim;
                return new AimRangedWeaponMove(actor, null, Weapon);
            }

            if (actor.Aim == null)
            {
                if (actor.Location == Target.Location)
                {
                    var aim = new AimInformation(Target, actor, Enumerable.Empty<IRoomExit>(), Weapon);
                    if (!CommandExecutionScope.TryContinue(actor)) { aim.ReleaseEvents(); return null; }
                    actor.Aim = aim;
                }
                else
                {
                    List<IRoomExit> path = actor.PathBetween(Target,
                        Weapon.WeaponType.DefaultRangeInRooms,
                        false, false, true).ToList();
                    if (!path.Any())
                    {
                        actor.Send("Your no longer have a valid aim to your target.");
                        return null;
                    }

                    var aim = new AimInformation(Target, actor, path, Weapon);
                    if (!CommandExecutionScope.TryContinue(actor)) { aim.ReleaseEvents(); return null; }
                    actor.Aim = aim;
                }
            }

            return new AimRangedWeaponMove(actor, Target, Weapon);
        }
    }

    internal class FireItemAction : CombatActionType
    {
        public IPerceiver Target { get; init; }
        public IRangedWeapon Weapon { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return $"firing {Weapon.Parent.HowSeen(voyeur)} at {Target?.HowSeen(voyeur) ?? "the sky"}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new RangedWeaponAttackMove(actor, Target, Weapon);
        }
    }

    internal class LoadItemAction : CombatActionType
    {
        public IRangedWeapon Weapon { get; init; }
        public required LoadMode LoadMode { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return $"loading {Weapon.Parent.HowSeen(voyeur)}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new LoadRangedWeaponMove { Assailant = actor, Weapon = Weapon, Mode = LoadMode };
        }
    }

    internal class ReadyItemAction : CombatActionType
    {
        public IRangedWeapon Weapon { get; init; }

        public override string Describe(IPerceiver voyeur)
        {
            return $"readying {Weapon.Parent.HowSeen(voyeur)}.";
        }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new ReadyRangedWeaponMove { Assailant = actor, Weapon = Weapon };
        }
    }

    internal class SmashItemAction : CombatActionType
    {
        public IGameItem Target { get; init; }
        public IGameItem ParentItem { get; init; }
        public IMeleeWeapon Weapon { get; init; }
        public IWeaponAttack Attack { get; init; }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new MeleeWeaponSmashItemAttack(Attack)
            {
                Assailant = actor,
                Target = Target,
                ParentItem = ParentItem,
                Weapon = Weapon
            };
        }

        public override string Describe(IPerceiver voyeur)
        {
            return
                $"smashing {Target.HowSeen(voyeur)}{(ParentItem != null ? $"on {ParentItem.HowSeen(voyeur)}" : "")} with {Weapon.Parent.HowSeen(voyeur)}.";
        }
    }

    internal class SmashItemUnarmedAction : CombatActionType
    {
        public IGameItem Target { get; init; }
        public IGameItem ParentItem { get; init; }
        public INaturalAttack Attack { get; init; }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new UnarmedSmashItemAttack(Attack.Attack)
            {
                Assailant = actor,
                Target = Target,
                ParentItem = ParentItem,
                NaturalAttack = Attack
            };
        }

        public override string Describe(IPerceiver voyeur)
        {
            return
                $"smashing {Target.HowSeen(voyeur)}{(ParentItem != null ? $"on {ParentItem.HowSeen(voyeur)}" : "")} with {Attack.Bodypart.FullDescription()}.";
        }
    }

    internal class RepositionAction : CombatActionType
    {
		public override string CombatEndedMessage => "The fight ended before you could change position.";
        public IPositionState TargetState { get; init; }
        public PositionModifier TargetModifier { get; init; }
        public IPerceivable TargetTarget { get; init; }
        public IEmote TargetEmote { get; init; }
        public IEmote Emote { get; init; }

        #region Overrides of CombatActionType

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            return new RepositionMove
            {
                Assailant = actor,
                TargetState = TargetState,
                TargetModifier = TargetModifier,
                TargetEmote = TargetEmote,
                TargetTarget = TargetTarget,
                Emote = Emote
            };
        }

        public override string Describe(IPerceiver voyeur)
        {
            return $"{TargetState.DefaultDescription()}";
        }

        #endregion
    }

    internal class ForcedMovementAction : CombatActionType
    {
        public ICharacter Target { get; init; }
        public IForcedMovementAttack Attack { get; init; }
        public IMeleeWeapon Weapon { get; init; }
        public INaturalAttack NaturalAttack { get; init; }
        public ForcedMovementVerbs Verb { get; init; }
        public IRoomExit Exit { get; init; }
        public RoomLayer? Layer { get; init; }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            if (!CommandExecutionScope.TryContinue(actor)) return null;
            actor.CombatTarget = Target;
            if (Exit is not null)
            {
                return new ForcedMovementMove(actor, Target, Attack, Verb, Exit)
                {
                    Weapon = Weapon,
                    NaturalAttack = NaturalAttack
                };
            }

            return new ForcedMovementMove(actor, Target, Attack, Verb, Layer!.Value)
            {
                Weapon = Weapon,
                NaturalAttack = NaturalAttack
            };
        }

        public override string Describe(IPerceiver voyeur)
        {
            return Exit is not null
                ? $"{Verb.DescribeEnum().ToLowerInvariant()} {Target.HowSeen(voyeur)} through {Exit.OutboundDirection.Describe()}."
                : $"{Verb.DescribeEnum().ToLowerInvariant()} {Target.HowSeen(voyeur)} {Layer.Value.LocativeDescription()}.";
        }
    }

    internal class ManualCombatCommandAction : CombatActionType
    {
        public IManualCombatCommand Command { get; init; }
        public ICharacter Target { get; init; }
        public ManualCombatActionContext? Context { get; init; }

        public override ICombatMove GetCombatMove(ICharacter actor)
        {
            ManualCombatMoveResolution result = ManualCombatCommandResolver.TryResolve(actor, Command, Target, true, Context);
            if (!result.Success)
            {
                actor.Send(result.Error);
                return null;
            }

            return result.Move;
        }

        public override string Describe(IPerceiver voyeur)
        {
            return $"{Command.PrimaryVerb} {Target.HowSeen(voyeur)}{(Context is null ? string.Empty : $" {Context.Selection}")}.";
        }
    }

    public static SelectedCombatAction GetEffectStruggle(ICharacter actor)
    {
        return new SelectedCombatAction(actor, new StruggleAction(actor.CombinedEffectsOfType<IBeingGrappled>().FirstOrDefault()));
    }

    public static SelectedCombatAction GetEffectBreakout(ICharacter actor)
    {
        return new SelectedCombatAction(actor, new BreakoutAction(actor.CombinedEffectsOfType<IBeingGrappled>().ToArray()));
    }

    public static SelectedCombatAction GetEffectGetItem(ICharacter actor, IGameItem target, IEmote playerEmote)
    {
        return new SelectedCombatAction(actor, new GetAction
        {
            TargetItem = target,
            PlayerEmote = playerEmote
        });
    }

    public static SelectedCombatAction GetEffectDrawItem(ICharacter actor, IWieldable target, IWield specificHand,
        IEmote playerEmote, ItemCanWieldFlags flags)
    {
        return new SelectedCombatAction(actor, new DrawAction
        {
            TargetItem = target,
            SpecificHand = specificHand,
            PlayerEmote = playerEmote,
            Flags = flags
        });
    }

    public static SelectedCombatAction GetEffectWieldItem(ICharacter actor, IWieldable target, IEmote playerEmote,
        IWield specificHand, ItemCanWieldFlags flags)
    {
        return new SelectedCombatAction(actor, new WieldAction
        {
            TargetItem = target,
            PlayerEmote = playerEmote,
            Flags = flags,
            SpecificHand = specificHand
        });
    }

    public static SelectedCombatAction GetEffectTakeCover(ICharacter actor, CombatantCover cover)
    {
        return new SelectedCombatAction(actor, new TakeCoverAction
        {
            Cover = cover
        });
    }

    public static SelectedCombatAction GetEffectRemoveItem(ICharacter actor, IGameItem item, IEmote playerEmote)
    {
        return new SelectedCombatAction(actor, new RemoveItemAction
        {
            Item = item,
            PlayerEmote = playerEmote
        });
    }

    public static SelectedCombatAction GetEffectWearItem(ICharacter actor, IGameItem item, IEmote playerEmote,
        string specificProfile)
    {
        return new SelectedCombatAction(actor, new WearItemAction
        {
            Item = item,
            PlayerEmote = playerEmote,
            SpecificProfile = specificProfile
        });
    }

    public static SelectedCombatAction GetEffectAimItem(ICharacter actor, IPerceiver target, IRangedWeapon weapon)
    {
        return new SelectedCombatAction(actor, new AimItemAction
        {
            Target = target,
            Weapon = weapon
        });
    }

    public static SelectedCombatAction GetEffectFireItem(ICharacter actor, IPerceiver target, IRangedWeapon weapon)
    {
        return new SelectedCombatAction(actor, new FireItemAction
        {
            Target = target,
            Weapon = weapon
        });
    }

    public static SelectedCombatAction GetEffectLoadItem(ICharacter actor, IRangedWeapon weapon, LoadMode mode)
    {
        return new SelectedCombatAction(actor, new LoadItemAction
        {
            Weapon = weapon,
            LoadMode = mode
        });
    }

    public static SelectedCombatAction GetEffectReadyItem(ICharacter actor, IRangedWeapon weapon)
    {
        return new SelectedCombatAction(actor, new ReadyItemAction
        {
            Weapon = weapon
        });
    }

    public static SelectedCombatAction GetEffectSmashItem(ICharacter actor, IGameItem target, IGameItem parent,
        IMeleeWeapon weapon, IWeaponAttack attack)
    {
        return new SelectedCombatAction(actor, new SmashItemAction
        {
            Weapon = weapon,
            Target = target,
            ParentItem = parent,
            Attack = attack
        });
    }

    public static SelectedCombatAction GetEffectSmashItemUnarmed(ICharacter actor, IGameItem target, IGameItem parent,
        INaturalAttack attack)
    {
        return new SelectedCombatAction(actor, new SmashItemUnarmedAction
        {
            Target = target,
            ParentItem = parent,
            Attack = attack
        });
    }

    public static SelectedCombatAction GetEffectCharge(ICharacter actor, ICharacter target)
    {
        return GetEffectCharge(actor, new MeleeApproachSelection(actor, target));
    }

	internal static SelectedCombatAction GetEffectCharge(ICharacter actor, MeleeApproachSelection selection) =>
		new(actor, new ChargeAction(selection));

    public static SelectedCombatAction GetEffectMoveToMelee(ICharacter actor, ICharacter target)
    {
        return GetEffectMoveToMelee(actor, new MeleeApproachSelection(actor, target));
    }

	internal static SelectedCombatAction GetEffectMoveToMelee(ICharacter actor, MeleeApproachSelection selection) =>
		new(actor, new MoveToMeleeAction(selection));

    public static SelectedCombatAction GetEffectBoardVehicle(ICharacter actor, IVehicle vehicle,
        IVehicleOccupantSlotPrototype slot, IVehicleAccessPoint accessPoint)
    {
        return new SelectedCombatAction(actor, new BoardVehicleAction
        {
            Vehicle = vehicle,
            Slot = slot,
            AccessPoint = accessPoint
        });
    }

    public static SelectedCombatAction GetEffectReposition(
        ICharacter actor, IPositionState state, PositionModifier modifier, IPerceivable target, IEmote emote,
        IEmote pmote)
    {
        return new SelectedCombatAction(actor, new RepositionAction
        {
            Emote = emote,
            TargetEmote = pmote,
            TargetModifier = modifier,
            TargetState = state,
            TargetTarget = target
        });
    }

    public static SelectedCombatAction GetEffectForcedMovementExit(
        ICharacter actor, ICharacter target, IForcedMovementAttack attack, ForcedMovementVerbs verb, IRoomExit exit,
        IMeleeWeapon weapon, INaturalAttack naturalAttack)
    {
        return new SelectedCombatAction(actor, new ForcedMovementAction
        {
            Target = target,
            Attack = attack,
            Verb = verb,
            Exit = exit,
            Weapon = weapon,
            NaturalAttack = naturalAttack
        });
    }

    public static SelectedCombatAction GetEffectForcedMovementLayer(
        ICharacter actor, ICharacter target, IForcedMovementAttack attack, ForcedMovementVerbs verb, RoomLayer layer,
        IMeleeWeapon weapon, INaturalAttack naturalAttack)
    {
        return new SelectedCombatAction(actor, new ForcedMovementAction
        {
            Target = target,
            Attack = attack,
            Verb = verb,
            Layer = layer,
            Weapon = weapon,
            NaturalAttack = naturalAttack
        });
    }

    public static SelectedCombatAction GetEffectManualCombatCommand(
        ICharacter actor, IManualCombatCommand command, ICharacter target,
        ManualCombatActionContext? context = null)
    {
        return new SelectedCombatAction(actor, new ManualCombatCommandAction
        {
            Command = command,
            Target = target,
            Context = context
        });
    }

    private readonly CombatActionType _action;
    private readonly CommandExecutionAuthority _commandAuthority;
	private bool _removed;
	internal bool CanResolveWithoutTarget => _action.CanResolveWithoutTarget;

    private SelectedCombatAction(ICharacter owner, CombatActionType action, IFutureProg applicabilityProg = null) :
        base(owner, owner.Combat, applicabilityProg)
    {
        _action = action;
        _commandAuthority = CommandExecutionAuthority.CaptureSelected(owner);
		if (_action.CombatEndedMessage is not null) owner.OnLeaveCombat += OwnerOnLeaveCombat;
    }

	private void OwnerOnLeaveCombat(IPerceivable participant) => ExpireEffect();

	public override void ExpireEffect()
	{
		var message = _removed ? null : _action.CombatEndedMessage;
		base.ExpireEffect();
		if (message is not null) Owner.OutputHandler?.Send(message);
	}

	public override void RemovalEffect()
	{
		_removed = true;
		if (_action.CombatEndedMessage is not null) ((ICharacter)Owner).OnLeaveCombat -= OwnerOnLeaveCombat;
		base.RemovalEffect();
	}

    public ICombatMove GetMove(ICharacter actor)
    {
        if (_commandAuthority is not null && !_commandAuthority.MayExecute(actor)) return null;
        using var execution = CommandExecutionScope.EnterFactory(_commandAuthority, actor);
        var move = _action.GetCombatMove(actor);
        if (!CommandExecutionScope.TryContinue(actor)) return null;
        _commandAuthority?.Bind(move);
        return move;
    }

	internal ICombatMove Consume(ICharacter actor)
	{
		actor.RemoveEffect(this, true);
		return GetMove(actor);
	}

    public bool ShouldRemove(CharacterState state)
    {
        return !CharacterState.Able.HasFlag(state);
    }

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return $"Choosing to manually {_action.Describe(voyeur).Colour(Telnet.Cyan)}.";
    }

    protected override string SpecificEffectType { get; } = "SelectedCombatAction";

    #endregion
}
