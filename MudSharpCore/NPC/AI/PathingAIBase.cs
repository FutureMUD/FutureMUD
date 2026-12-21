#nullable enable annotations

using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.NPC.AI.Strategies;
using System.Collections;

namespace MudSharp.NPC.AI;

public abstract class PathingAIBase : ArtificialIntelligenceBase
{
    #region Constructors and Initialisation

    protected PathingAIBase(Models.ArtificialIntelligence ai, IFuturemud gameworld) : base(ai, gameworld)
    {
        LoadFromXML(XElement.Parse(ai.Definition));
    }

    protected PathingAIBase(IFuturemud gameworld, string name, string type) : base(gameworld, name, type)
    {
    }

    protected PathingAIBase()
    {

    }

    protected virtual void LoadFromXML(XElement root)
    {
		LoadCommonPathingOptions(root);
		LoadDoorSmashDelayProg(root);
	}

	protected void LoadCommonPathingOptions(XElement root)
	{
        OpenDoors = bool.Parse(root.Element("OpenDoors")?.Value ?? "false");
        UseKeys = bool.Parse(root.Element("UseKeys")?.Value ?? "false");
        SmashLockedDoors = bool.Parse(root.Element("SmashLockedDoors")?.Value ?? "false");
        CloseDoorsBehind = bool.Parse(root.Element("CloseDoorsBehind")?.Value ?? "false");
        UseDoorguards = bool.Parse(root.Element("UseDoorguards")?.Value ?? "false");
        MoveEvenIfObstructionInWay = bool.Parse(root.Element("MoveEvenIfObstructionInWay")?.Value ?? "false");
    }

    protected void LoadDoorSmashDelayProg(XElement root)
    {
        DoorSmashDelayProg = long.TryParse(root.Element("DoorSmashDelayProg")?.Value, out var progId) && progId > 0
            ? Gameworld.FutureProgs.Get(progId)
            : null;
    }

    protected override string PrepareDefinitionForSave(string definition)
    {
        var root = XElement.Parse(definition);
        root.SetElementValue("DoorSmashDelayProg", DoorSmashDelayProg?.Id ?? 0L);
        return root.ToString();
    }

    #endregion

    public bool MoveEvenIfObstructionInWay { get; protected set; }

    public bool OpenDoors { get; protected set; }

    public bool UseKeys { get; protected set; }

    public bool SmashLockedDoors { get; protected set; }

    public bool CloseDoorsBehind { get; protected set; }

    public bool UseDoorguards { get; protected set; }

    public IFutureProg? DoorSmashDelayProg { get; protected set; }

    public override string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Artificial Intelligence #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine($"Type: {AIType.ColourValue()}");
        sb.AppendLine();
        sb.AppendLine($"Open Doors: {OpenDoors.ToColouredString()}");
        sb.AppendLine($"Use Keys: {UseKeys.ToColouredString()}");
        sb.AppendLine($"Smash Doors: {SmashLockedDoors.ToColouredString()}");
        sb.AppendLine($"Close Doors: {CloseDoorsBehind.ToColouredString()}");
        sb.AppendLine($"Use Doorguards: {UseDoorguards.ToColouredString()}");
        sb.AppendLine($"Move Even If Blocked: {MoveEvenIfObstructionInWay.ToColouredString()}");
        sb.AppendLine($"Door Smash Delay Prog: {DoorSmashDelayProg?.MXPClickableFunctionName() ?? "None".ColourError()} (milliseconds)");
        return sb.ToString();
    }

    protected override string TypeHelpText => @"	#3opendoors#0 - toggles AI using doors
	#3usekeys#0 - toggles AI using keys
	#3useguards#0 - toggles AI using doorguards
	#3closedoors#0 - toggles the AI closing doors behind them
	#3smashdoors#0 - toggles the AI smashing doors it can't get through
	#3forcemove#0 - toggles the AI moving even if it can't get through
	#3smashdelay <prog|none>#0 - sets an optional Number(Character, Exit) delay callback in milliseconds";

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "opendoors":
                return BuildingCommandOpenDoors(actor);
            case "usekeys":
                return BuildingCommandUseKeys(actor);
            case "smashdoors":
                return BuildingCommandSmashDoors(actor);
            case "closedoors":
                return BuildingCommandCloseDoors(actor);
            case "usedoorguards":
            case "useguards":
            case "doorguards":
                return BuildingCommandUseDoorguards(actor);
            case "forcemove":
                return BuildingCommandForceMove(actor);
            case "smashdelay":
                return BuildingCommandSmashDelay(actor, command);
        }
        return base.BuildingCommand(actor, command.GetUndo());
    }

    private bool BuildingCommandSmashDelay(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which Number (Character, Exit) prog should schedule native door-smash attempts, or none to clear it?");
            return false;
        }

        if (command.PeekSpeech().EqualTo("none"))
        {
            command.PopSpeech();
            DoorSmashDelayProg = null;
            Changed = true;
            actor.OutputHandler.Send("This AI will use the legacy native door-smash cadence.");
            return true;
        }

        var prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Number,
            [new[] { ProgVariableTypes.Character, ProgVariableTypes.Exit }]).LookupProg();
        if (prog is null)
        {
            return false;
        }

        DoorSmashDelayProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This AI will use {prog.MXPClickableFunctionName()} to schedule native door-smash attempts in milliseconds.");
        return true;
    }

    private bool BuildingCommandForceMove(ICharacter actor)
    {
        MoveEvenIfObstructionInWay = !MoveEvenIfObstructionInWay;
        Changed = true;
        actor.OutputHandler.Send($"This AI will {MoveEvenIfObstructionInWay.NowNoLonger()} move if an obstruction is in the way that it can't easily get passed, like a closed door or someone guarding an exit.");
        return true;
    }

    private bool BuildingCommandUseDoorguards(ICharacter actor)
    {

        UseDoorguards = !UseDoorguards;
        Changed = true;
        actor.OutputHandler.Send($"This AI will {UseDoorguards.NowNoLonger()} interact with doorguards to open locked doors.");
        return true;
    }

    private bool BuildingCommandCloseDoors(ICharacter actor)
    {
        CloseDoorsBehind = !CloseDoorsBehind;
        Changed = true;
        actor.OutputHandler.Send($"This AI will {CloseDoorsBehind.NowNoLonger()} close doors after it goes through them.");
        return true;
    }

    private bool BuildingCommandSmashDoors(ICharacter actor)
    {
        SmashLockedDoors = !SmashLockedDoors;
        Changed = true;
        actor.OutputHandler.Send($"This AI will {SmashLockedDoors.NowNoLonger()} try to smash through locked doors if it can't open them.");
        return true;
    }

    private bool BuildingCommandUseKeys(ICharacter actor)
    {
        UseKeys = !UseKeys;
        Changed = true;
        actor.OutputHandler.Send($"This AI will {UseKeys.NowNoLonger()} try to use keys to open doors if it has them available.");
        return true;
    }

    private bool BuildingCommandOpenDoors(ICharacter actor)
    {
        OpenDoors = !OpenDoors;
        Changed = true;
        actor.OutputHandler.Send($"This AI will {OpenDoors.NowNoLonger()} try to open closed doors in its path.");
        return true;
    }

    protected virtual bool IsPathingEnabled(ICharacter character)
    {
        return true;
    }

    public override bool HandleEvent(EventType type, params dynamic[] arguments)
    {
        ICharacter ch = null;
        switch (type)
        {
            case EventType.FiveSecondTick:
            case EventType.CharacterEnterRoomFinish:
            case EventType.LeaveCombat:
            case EventType.CharacterStopMovementClosedDoor:
            case EventType.CommandDelayExpired:
            case EventType.MinuteTick:
            case EventType.CharacterEnterRoom:
            case EventType.NPCOnGameLoadFinished:
                ch = (ICharacter)arguments[0];
                break;
        }

        if (ch is null)
        {
            return false;
        }

        if (ch.State.IsDead() || ch.State.IsInStatis() || !ch.State.IsAble())
        {
            RemoveOwnedPathingEffects(ch);
            return false;
        }

        switch (type)
        {
            case EventType.NPCOnGameLoadFinished:
                CheckPathingEffect(ch, true);
                return false;
            case EventType.FiveSecondTick:
                FiveSecondTick(ch);
                return false;
            case EventType.CharacterEnterRoomFinish:
            case EventType.LeaveCombat:
                CheckPathingEffect(ch, true);
                return false;
            case EventType.CharacterStopMovementClosedDoor:
                ClosedDoor((ICharacter)arguments[0], (IRoomExit)arguments[2]);
                return false;
            case EventType.CommandDelayExpired:
                return HandleCommandDelayExpired((ICharacter)arguments[0], (IEnumerable<string>)arguments[1]);
            case EventType.CharacterEnterRoom:
                CheckCloseDoor((ICharacter)arguments[0], (IRoomExit)arguments[2]);
                return false;
            case EventType.MinuteTick:
                CheckPathingEffect(ch, true);
                return false;
        }

        return false;
    }

    public override bool HandlesEvent(params EventType[] types)
    {
        foreach (EventType type in types)
        {
            switch (type)
            {
                case EventType.FiveSecondTick:
                case EventType.CharacterEnterRoomFinish:
                case EventType.LeaveCombat:
                case EventType.CharacterStopMovementClosedDoor:
                case EventType.CommandDelayExpired:
                case EventType.CharacterEnterRoom:
                case EventType.MinuteTick:
                case EventType.NPCOnGameLoadFinished:
                    return true;
            }
        }

        return false;
    }

    protected virtual bool FiveSecondTick(ICharacter ch)
    {
        if (ch.State.HasFlag(CharacterState.Dead))
        {
            return true;
        }

        if (ch.Movement != null || ch.Combat != null)
        {
            return true;
        }

        var focus = ch.EffectsOfType<BreakDownDoor>().FirstOrDefault(Owns);
        if (focus is not null)
        {
            if (!IsPathingEnabled(ch))
            {
                RemovePathingEpisode(ch, focus.PathingEpisode);
                return true;
            }

            CheckSmash(ch);
            return true;
        }

        if (ch.AffectedBy<UnlockDoor>() || ch.AffectedBy<LockDoor>())
        {
            return true;
        }

        CheckPathingEffect(ch, false);
        return false;
    }

    protected IInventoryPlan GetHoldPlanForItem(ICharacter ch, IGameItem item)
    {
        InventoryPlanTemplate template = new(ch.Gameworld, new[]
        {
            new InventoryPlanPhaseTemplate(1, new[]
            {
                new InventoryPlanActionHold(ch.Gameworld, 0, 0, x => x == item, null)
            })
        });
        return template.CreatePlan(ch);
    }

	private IInventoryPlan GetWieldPlanForItem(ICharacter ch, IGameItem item)
	{
		InventoryPlanTemplate template = new(ch.Gameworld,
		[
			new InventoryPlanPhaseTemplate(1,
			[
				new InventoryPlanActionWield(ch.Gameworld, 0, 0, candidate => candidate == item, null)
			])
		]);
		return template.CreatePlan(ch);
	}

    protected void CheckCloseDoor(ICharacter ch, IRoomExit exit)
    {
        if (ch.State.HasFlag(CharacterState.Dead))
        {
            return;
        }

        if (exit is null)
        {
            return;
        }

		// FollowingPath closes after the whole movement has resolved. Closing here would happen while
		// other members of the same movement may still be crossing the threshold.
		if (ch.EffectsOfType<FollowingPath>().Any(x => x.CloseDoorsBehind))
		{
			return;
		}

        if (CloseDoorsBehind)
        {
            FollowingPath.CloseDoorBehind(ch, exit, UseKeys);
        }
    }

    protected virtual bool Smash(ICharacter ch, IRoomExit exit)
    {
        if (ch.State.HasFlag(CharacterState.Dead))
        {
            return false;
        }

        List<INaturalAttack> unarmedSmashes = ch.Race
                               .UsableNaturalWeaponAttacks(ch, exit.Exit.Door.Parent, false,
                                   BuiltInCombatMoveType.UnarmedSmashItem)
                               .ToList();
        if (!ch.Race.CombatSettings.CanUseWeapons)
        {
            if (!unarmedSmashes.Any())
            {
                return false;
            }

            INaturalAttack attack = unarmedSmashes.GetWeightedRandom(x => x.Attack.Weighting);
            if (ch.Combat == null)
            {
                UnarmedSmashItemAttack nmove = new(attack.Attack)
                { Assailant = ch, Target = exit.Exit.Door.Parent, ParentItem = null, NaturalAttack = attack };
                nmove.ResolveMove(null);
                ch.SpendStamina(nmove.StaminaCost);
                ch.AddEffect(
                    new CommandDelay(ch, "Smash",
                        onExpireAction: () => { ch.Send("You feel as if you could smash something again."); }),
                    TimeSpan.FromSeconds(10));
            }
            else
            {
                ch.TakeOrQueueCombatAction(
                    SelectedCombatAction.GetEffectSmashItemUnarmed(ch, exit.Exit.Door.Parent, null, attack));
            }

            return true;
        }

        List<IMeleeWeapon> weapons = ch.Body.HeldOrWieldedItems
                        .Concat(ch.Body.ExternalItems.SelectNotNull(x => x.GetItemType<ISheath>())
                                  .SelectNotNull(x => x.Content?.Parent))
                        .SelectNotNull(x => x.GetItemType<IMeleeWeapon>()).ToList();
        List<Tuple<IMeleeWeapon, IEnumerable<IWeaponAttack>>> weaponSmashes = weapons.Select(x => Tuple.Create(x,
                                       x.WeaponType.UsableAttacks(ch, x.Parent, exit.Exit.Door.Parent,
                                           ch.Body.WieldedHandCount(x.Parent) == 1
                                               ? AttackHandednessOptions.OneHandedOnly
                                               : AttackHandednessOptions.TwoHandedOnly, false,
                                           BuiltInCombatMoveType.MeleeWeaponSmashItem)))
                                   .Where(x => x.Item2.Any()).ToList();

        List<Tuple<Tuple<IMeleeWeapon, IEnumerable<IWeaponAttack>>, IInventoryPlan>> options = new();
        while (weaponSmashes.Any())
        {
            Tuple<IMeleeWeapon, IEnumerable<IWeaponAttack>> action = weaponSmashes.GetRandomElement();
			IInventoryPlan plan = GetWieldPlanForItem(ch, action.Item1.Parent);
            weaponSmashes.RemoveAll(x => x.Item1 == action.Item1);
            if (plan.PlanIsFeasible() != InventoryPlanFeasibility.Feasible)
            {
                continue;
            }

            options.Add(Tuple.Create(action, plan));
        }

        if (!options.Any())
        {
            if (unarmedSmashes.Any())
            {
                INaturalAttack attack = unarmedSmashes.GetWeightedRandom(x => x.Attack.Weighting);
                if (ch.Combat == null)
                {
                    UnarmedSmashItemAttack nmove = new(attack.Attack)
                    { Assailant = ch, Target = exit.Exit.Door.Parent, ParentItem = null, NaturalAttack = attack };
                    nmove.ResolveMove(null);
                    ch.SpendStamina(nmove.StaminaCost);
                    ch.AddEffect(
                        new CommandDelay(ch, "Smash",
                            onExpireAction: () => { ch.Send("You feel as if you could smash something again."); }),
                        TimeSpan.FromSeconds(10));
                }
                else
                {
                    ch.TakeOrQueueCombatAction(
                        SelectedCombatAction.GetEffectSmashItemUnarmed(ch, exit.Exit.Door.Parent, null, attack));
                }

                return true;
            }

            return false;
        }

        Tuple<Tuple<IMeleeWeapon, IEnumerable<IWeaponAttack>>, IInventoryPlan> weaponoption = options.GetWeightedRandom(x => x.Item1.Item2.Sum(y => y.Weighting));
        weaponoption.Item2.ExecuteWholePlan();
        weaponoption.Item2.FinalisePlanNoRestore();

        IWeaponAttack option = weaponoption.Item1.Item2.GetWeightedRandom(x => x.Weighting);
        if (ch.Combat == null)
        {
            MeleeWeaponSmashItemAttack nmove = CreateMeleeWeaponSmashMove(ch, exit.Exit.Door.Parent,
                weaponoption.Item1.Item1, option);
            nmove.ResolveMove(null);
            ch.SpendStamina(nmove.StaminaCost);
            ch.AddEffect(
                new CommandDelay(ch, "Smash",
                    onExpireAction: () => { ch.Send("You feel as if you could smash something again."); }),
                TimeSpan.FromSeconds(10));
        }
        else
        {
            ch.TakeOrQueueCombatAction(SelectedCombatAction.GetEffectSmashItem(ch, exit.Exit.Door.Parent, null,
                weaponoption.Item1.Item1, option));
        }

        return true;
    }

    internal static MeleeWeaponSmashItemAttack CreateMeleeWeaponSmashMove(ICharacter assailant, IGameItem target,
        IMeleeWeapon weapon, IWeaponAttack attack)
    {
        return new MeleeWeaponSmashItemAttack(attack)
        {
            Assailant = assailant, Target = target, ParentItem = null, Weapon = weapon, Attack = attack
        };
    }

    protected bool HandleCommandDelayExpired(ICharacter ch, IEnumerable<string> commands)
    {
        if (commands.Contains(""))
        {

        }

        if (!commands.Contains("smash"))
        {
            return false;
        }

        return CheckSmash(ch);
    }

    protected virtual DateTime UtcNow => DateTime.UtcNow;

    protected bool CheckSmash(ICharacter ch)
    {
        var focus = ch.EffectsOfType<BreakDownDoor>().FirstOrDefault(Owns);
        if (focus is null)
        {
            return false;
        }

        if (!IsPathingEnabled(ch))
        {
            RemovePathingEpisode(ch, focus.PathingEpisode);
            return true;
        }

        IRoomExit exit = focus.Exit;

        if (exit.Origin != ch.Location)
        {
            RemoveOwnedDoorFocus(ch, focus);
            CheckPathingEffect(ch, false);
            return true;
        }

        if (exit.Exit.Door?.IsOpen != false)
        {
            RemoveOwnedDoorFocus(ch, focus);
            CheckPathingEffect(ch, false);
            return true;
        }

        if (OpenDoors && ch.Body.CanOpen(exit.Exit.Door))
        {
            ch.Body.Open(exit.Exit.Door, null, null);
            RemoveOwnedDoorFocus(ch, focus);
            CheckPathingEffect(ch, false);
            return true;
        }

		if (!CanSmashDoor(ch, exit))
		{
			RemovePathingEpisode(ch, focus.PathingEpisode);
			CheckPathingEffect(ch, true);
			return true;
		}

        if (DoorSmashDelayProg is not null && focus.NextSmashAttemptUtc is null)
        {
            focus.NextSmashAttemptUtc = NextDoorSmashAttempt(ch, exit);
        }

        if (ch.Effects.Any(x => x.IsBlockingEffect("general") ||
                                x.GetSubtype<ICommandDelay>()?.IsDelayed("smash") == true))
        {
            return false;
        }

        if (DoorSmashDelayProg is not null)
        {
            if (UtcNow < focus.NextSmashAttemptUtc)
            {
                return true;
            }
        }

		if (!Smash(ch, exit))
		{
			RemovePathingEpisode(ch, focus.PathingEpisode);
			CheckPathingEffect(ch, true);
			return true;
		}

		if (DoorSmashDelayProg is not null)
        {
            focus.NextSmashAttemptUtc = NextDoorSmashAttempt(ch, exit);
        }

        return true;
    }

	protected virtual bool CanSmashDoor(ICharacter ch, IRoomExit exit)
	{
		var door = exit.Exit.Door;
		if (door?.IsOpen != false || !door.CanPlayersSmash ||
		    door.Parent.GetItemType<IDestroyable>() is null)
		{
			return false;
		}

		if (ch.Race.UsableNaturalWeaponAttacks(ch, door.Parent, false,
			    BuiltInCombatMoveType.UnarmedSmashItem).Any())
		{
			return true;
		}

		if (!ch.Race.CombatSettings.CanUseWeapons)
		{
			return false;
		}

		return ch.Body.HeldOrWieldedItems
		         .Concat(ch.Body.ExternalItems
		                   .SelectNotNull(x => x.GetItemType<ISheath>())
		                   .SelectNotNull(x => x.Content?.Parent))
		         .SelectNotNull(x => x.GetItemType<IMeleeWeapon>())
		         .Any(weapon =>
		         {
			         if (!weapon.WeaponType.UsableAttacks(ch, weapon.Parent, door.Parent,
				             ch.Body.WieldedHandCount(weapon.Parent) == 1
				             ? AttackHandednessOptions.OneHandedOnly
				             : AttackHandednessOptions.TwoHandedOnly,
				             false, BuiltInCombatMoveType.MeleeWeaponSmashItem).Any())
			         {
				         return false;
			         }

			         return GetWieldPlanForItem(ch, weapon.Parent).PlanIsFeasible() ==
			                InventoryPlanFeasibility.Feasible;
		         });
	}

    private DateTime NextDoorSmashAttempt(ICharacter ch, IRoomExit exit)
    {
        var milliseconds = Math.Max(0.0M, DoorSmashDelayProg?.ExecuteDecimal(ch, exit) ?? 0.0M);
        var now = UtcNow;
		var remainingTicks = DateTime.MaxValue.Ticks - now.Ticks;
		var maximumMilliseconds = remainingTicks / (decimal)TimeSpan.TicksPerMillisecond;
		var delayTicks = (long)(Math.Min(milliseconds, maximumMilliseconds) * TimeSpan.TicksPerMillisecond);
		return now.AddTicks(delayTicks);
    }

    protected void ClosedDoor(ICharacter ch, IRoomExit exit)
    {
        if (ch.State.HasFlag(CharacterState.Dead))
        {
            return;
        }

        CheckPathingEffect(ch, false);
    }

    protected void CheckPathingEffect(ICharacter ch, bool createIfNotPathing)
    {
        if (ch.State.HasFlag(CharacterState.Dead) || !ch.State.IsAble())
        {
            return;
        }

        FollowingPath path = ch.EffectsOfType<FollowingPath>().FirstOrDefault(Owns);
        if (path is not null && !IsPathingEnabled(ch))
        {
            RemovePathingEpisode(ch, path);
            return;
        }

        if (ch.Movement != null || ch.Combat != null ||
            ch.Effects.Any(x => x.IsBlockingEffect("movement") || x.IsBlockingEffect("combat-engage")))
        {
            return;
        }

        if (!WouldMove(ch))
        {
            return;
        }

        if (path == null)
        {
            if (createIfNotPathing && IsPathingEnabled(ch))
            {
                CreatePathingEffectIfPathExists(ch);
            }

            return;
        }

        FollowPathAction(ch, path);
    }

    protected Func<IRoomExit, bool> GetSuitabilityFunction(ICharacter ch, bool requireSuccess = true)
    {
        List<IKey> keys = UseKeys
            ? ch.Body.ExternalItems.SelectNotNull(y => y.GetItemType<IKey>())
                .Concat(
                    ch.Body.ExternalItems
                      .SelectNotNull(y => y.GetItemType<IContainer>())
                      .Where(y => (y.Parent.GetItemType<IOpenable>()?.IsOpen ?? true) ||
                                  y.Parent.GetItemType<IOpenable>().CanOpen(ch.Body))
                      .SelectMany(y => y.Contents.SelectNotNull(z => z.GetItemType<IKey>()))
                ).ToList()
            : new List<IKey>();

        return x =>
        {
            if (ch.CanCross(x).Success && ch.CanMoveForPathPlanning(x))
            {
                return true;
            }

            if (OpenDoors && x.Exit.Door?.IsOpen == false)
            {
                if (x.Exit.Door.CanOpen(ch.Body))
                {
                    return true;
                }

				if (UseKeys && CanUnlockDoor(ch, x.Exit.Door, keys))
				{
					return true;
				}
            }

			if (SmashLockedDoors && CanSmashDoor(ch, x))
            {
                return true;
            }

            if (!requireSuccess && MoveEvenIfObstructionInWay)
            {
                return true;
            }

            return false;
        };
    }

	internal static bool CanUnlockDoor(ICharacter actor, IDoor door, IReadOnlyList<IKey> keys)
	{
		var locked = false;
		foreach (var doorLock in door.LocksIncludingBuiltIn())
		{
			if (!doorLock.IsLocked)
			{
				continue;
			}

			if (!keys.Any(key => doorLock.CanUnlock(actor, key)))
			{
				return false;
			}

			locked = true;
		}

		return locked;
	}

    protected virtual void OnBeginPathing(ICharacter ch, IRoom target, IEnumerable<IRoomExit> exits)
    {
        // Do nothing unless overridden
    }

    protected bool CreatePathingEffectIfPathExists(ICharacter ch)
    {
        if (ch.State.HasFlag(CharacterState.Dead) || ch.Corpse != null)
        {
            return false;
        }

		(IRoom? target, IEnumerable<IRoomExit> pathEnumerables) = GetPath(ch);
		var path = pathEnumerables.ToList();
		var shouldTrySpatialPath = target?.RouteDefinition is not null || path.Count == 0;
		if (shouldTrySpatialPath)
		{
			var (spatialTarget, spatialPath) = ResolveSpatialPath(ch, target);
			if (spatialTarget is not null && spatialPath is not null && spatialPath.Steps.Count > 0 &&
				RequiresSpatialFollowing(spatialPath))
			{
				var spatialEffect = CreatePathingEffect(ch, spatialPath);
				spatialEffect.PathingOwner = this;
				ch.AddEffect(spatialEffect);
				OnBeginPathing(ch, spatialTarget, spatialPath.TraversedExits);
				FollowPathAction(ch, spatialEffect);
				return true;
			}
		}

		if (target is null || path.Count == 0 || target.RouteDefinition is not null)
		{
			return false;
		}

		FollowingPath effect = CreatePathingEffect(ch, path);
		effect.PathingOwner = this;
		ch.AddEffect(effect);
		OnBeginPathing(ch, target, path);
		FollowPathAction(ch, effect);
		return true;
    }

    protected virtual FollowingPath CreatePathingEffect(ICharacter ch, IEnumerable<IRoomExit> path)
    {
        return new FollowingPath(ch, path);
    }

	protected virtual FollowingPath CreatePathingEffect(ICharacter ch, ISpatialPath path)
	{
		return new FollowingPath(ch, path, exit => GetSuitabilityFunction(ch)(exit));
	}

	/// <summary>
	/// Gives route-aware AIs a typed fallback after their existing exit-only search cannot produce a path.
	/// Ordinary paths continue through <see cref="GetPath"/> and the legacy FollowingPath queue.
	/// </summary>
	protected virtual (IRoom? Target, ISpatialPath? Path) GetSpatialPath(ICharacter ch)
	{
		return (null, null);
	}

	private (IRoom? Target, ISpatialPath? Path) ResolveSpatialPath(ICharacter ch, IRoom? legacyTarget)
	{
		var specialised = GetSpatialPath(ch);
		if (specialised.Target is not null && specialised.Path is not null)
		{
			return specialised;
		}

		if (ch.CombatTarget is IPerceivable combatTarget &&
		    (ch.Location.RouteDefinition is not null || combatTarget.Location?.RouteDefinition is not null))
		{
			var exactTarget = RouteSpatialService.Instance.GetEffectiveLocation(combatTarget);
			if (TryFindSpatialPath(ch, exactTarget, 50.0, GetSuitabilityFunction(ch), out var combatPath))
			{
				return (combatTarget.Location, combatPath);
			}
		}

		if (legacyTarget is not null &&
		    (ch.Location.RouteDefinition is not null || legacyTarget.RouteDefinition is not null) &&
		    TryFindSpatialPath(ch, legacyTarget, 50.0, GetSuitabilityFunction(ch), out var path))
		{
			return (legacyTarget, path);
		}

		return (null, null);
	}

	protected bool TryFindSpatialPath(
		ICharacter ch,
		IRoom target,
		double maximumRoomEquivalentCost,
		Func<IRoomExit, bool> suitabilityFunction,
		out ISpatialPath? path)
	{
		path = null;
		if (ch.Location is null || target is null ||
			!double.IsFinite(maximumRoomEquivalentCost) || maximumRoomEquivalentCost <= 0.0)
		{
			return false;
		}

		var origin = RouteSpatialService.Instance.GetEffectiveLocation(ch);
		var destination = new SpatialLocation(
			target,
			origin.Layer,
			target.RouteDefinition?.DefaultPositionMetres);
		return TryFindSpatialPath(
			ch,
			destination,
			maximumRoomEquivalentCost,
			suitabilityFunction,
			out path);
	}

	/// <summary>
	/// Finds a typed path to an exact spatial destination. Unlike the room overload, this preserves
	/// the target's RouteRoom coordinate and layer rather than resolving to the room default.
	/// </summary>
	protected bool TryFindSpatialPath(
		ICharacter ch,
		SpatialLocation destination,
		double maximumRoomEquivalentCost,
		Func<IRoomExit, bool> suitabilityFunction,
		out ISpatialPath? path)
	{
		path = null;
		if (ch.Location is null || destination.Room is null ||
			!double.IsFinite(maximumRoomEquivalentCost) || maximumRoomEquivalentCost <= 0.0 ||
			!RouteSpatialService.Instance.TryValidateLocation(destination, out _))
		{
			return false;
		}

		var origin = RouteSpatialService.Instance.GetEffectiveLocation(ch);
		ISpatialPathfinder pathfinder;
		try
		{
			pathfinder = ch.Gameworld.ExitManager.SpatialPathfinder;
		}
		catch (NotSupportedException)
		{
			return false;
		}

		return pathfinder.TryFindPath(
			origin,
			destination,
			suitabilityFunction,
			false,
			maximumRoomEquivalentCost,
			out path) && path is not null;
	}

	protected static bool RequiresSpatialFollowing(ISpatialPath path)
	{
		return path.Origin.Room.RouteDefinition is not null ||
		       path.Destination.Room.RouteDefinition is not null ||
		       path.Steps.Any(x => x is ILinearRoutePathStep);
	}

    public void FollowPathAction(ICharacter ch, FollowingPath path)
    {
		path.PathingOwner ??= this;
		if (!Owns(path))
		{
			return;
		}

        path.OpenDoors = OpenDoors;
        path.UseKeys = UseKeys;
        path.SmashLockedDoors = SmashLockedDoors;
        path.UseDoorguards = UseDoorguards;
        path.CloseDoorsBehind = CloseDoorsBehind;
        path.FollowPathAction();
    }

	private bool Owns(FollowingPath path)
	{
		return ReferenceEquals(path.PathingOwner, this);
	}

	private bool Owns(BreakDownDoor focus)
	{
		return focus.PathingEpisode is not null && Owns(focus.PathingEpisode);
	}

	private static void RemoveOwnedDoorFocus(ICharacter ch, BreakDownDoor focus)
	{
		ch.RemoveEffect(focus);
	}

	private void RemoveOwnedDoorFoci(ICharacter ch)
	{
		ch.RemoveAllEffects<BreakDownDoor>(Owns);
	}

	private void RemovePathingEpisode(ICharacter ch, FollowingPath? path)
	{
		if (path is null || !Owns(path))
		{
			return;
		}

		ch.RemoveAllEffects<BreakDownDoor>(x => ReferenceEquals(x.PathingEpisode, path));
		ch.RemoveEffect(path);
	}

	private void RemoveOwnedPathingEffects(ICharacter ch)
	{
		RemoveOwnedDoorFoci(ch);
		ch.RemoveAllEffects<FollowingPath>(Owns);
	}

    protected abstract (IRoom? Target, IEnumerable<IRoomExit>) GetPath(ICharacter ch);

    protected virtual bool WouldMove(ICharacter ch)
    {
        return true;
    }
}
