using MudSharp.Communication.Language;
using MudSharp.Construction.Boundary;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Strategies.BodyStratagies;

#nullable enable annotations

namespace MudSharp.Body.Implementations;

public partial class Body
{
    #region Properties

    #region Local

    public new Gendering Gender { get; protected set; }

    #endregion

    #region Strategies

    public IBodyCommunicationStrategy Communications =>
        // TODO - merits, effects etc that might impact on this
        Race.CommunicationStrategy;

    #endregion

    #endregion

    #region ICommunicate

    public void Emote(string emote, bool permitSpeech = true, OutputFlags additionalConditions = OutputFlags.Normal)
    {
		var executor = Actor;
		using var execution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(executor);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(executor)) return;
        if (CurrentLanguage == null)
        {
            permitSpeech = false;
        }

		var communications = Communications;
		if (!ReferenceEquals(Actor, executor) || !MudSharp.NPC.AI.CommandExecutionScope.TryContinue(executor)) return;
        communications.Emote(this, emote, permitSpeech, additionalConditions);
    }

    public void Say(IPerceivable? target, string message, IEmote? emote = null)
    {
        if (CurrentLanguage == null)
        {
            Actor.OutputHandler.Send(
                "You are not currently speaking any language. You must set a language before you can speak.");
            return;
        }

        Communications.Say(this, target, message, emote);
    }

	public void Sign(IPerceivable target, string message, IEmote? emote = null)
	{
		if (CurrentSignedLanguage == null)
		{
			Actor.OutputHandler.Send(
				"You are not currently using any signed language. Use the signlanguage command to select one.");
			return;
		}

		Communications.Sign(this, target, message, emote);
	}

    public void Talk(IPerceivable? target, string message, IEmote? emote = null)
    {
        if (CurrentLanguage == null)
        {
            Actor.OutputHandler.Send(
                "You are not currently speaking any language. You must set a language before you can speak.");
            return;
        }

        Communications.Talk(this, target, message, emote);
    }

    public void Transmit(IGameItem target, string message, IEmote? emote = null)
    {
        if (CurrentLanguage == null)
        {
            Actor.OutputHandler.Send(
                "You are not currently speaking any language. You must set a language before you can speak.");
            return;
        }

        Communications.Transmit(this, target, message, emote);
    }

    public void Whisper(IPerceivable? target, string message, IEmote? emote = null)
    {
        if (CurrentLanguage == null)
        {
            Actor.OutputHandler.Send(
                "You are not currently speaking any language. You must set a language before you can speak.");
            return;
        }

        Communications.Whisper(this, target, message, emote);
    }

    public void Shout(IPerceivable? target, string message, IEmote? emote = null)
    {
        if (CurrentLanguage == null)
        {
            Actor.OutputHandler.Send(
                "You are not currently speaking any language. You must set a language before you can speak.");
            return;
        }

        Communications.Shout(this, target, message, emote);
    }

    public void LoudSay(IPerceivable? target, string message, IEmote? emote = null)
    {
        if (CurrentLanguage == null)
        {
            Actor.OutputHandler.Send(
                "You are not currently speaking any language. You must set a language before you can speak.");
            return;
        }

        Communications.LoudSay(this, target, message, emote);
    }

    public void Yell(IPerceivable? target, string message, IEmote? emote = null)
    {
        if (CurrentLanguage == null)
        {
            Actor.OutputHandler.Send(
                "You are not currently speaking any language. You must set a language before you can speak.");
            return;
        }

        Communications.Yell(this, target, message, emote);
    }

    public void Sing(IPerceivable? target, string message, IEmote? emote = null)
    {
        if (CurrentLanguage == null)
        {
            Actor.OutputHandler.Send(
                "You are not currently speaking any language. You must set a language before you can speak.");
            return;
        }

        Communications.Sing(this, target, message, emote);
    }

    #endregion

    #region IManipulator

    public bool CanOpen(IOpenable openable)
    {
        var manipulation = Actor.CanManipulateItem(openable.Parent);
        if (!manipulation.Truth)
        {
            WhyCannotOpen = " " + manipulation.Message;
            return false;
        }

        if (HoldLocs.All(x => CanUseBodypart(x) != CanUseBodypartResult.CanUse))
        {
            WhyCannotOpen = $" you do not have any undamaged {WielderDescriptionPlural.ToLowerInvariant()}.";
            return false;
        }

        // TODO - check for things like damage, effects
        if (openable.CanOpen(this))
        {
            return true;
        }

        switch (openable.WhyCannotOpen(this))
        {
			case WhyCannotOpenReason.AccessDenied:
				WhyCannotOpen = " access is denied.";
				break;
            case WhyCannotOpenReason.AlreadyOpen:
                WhyCannotOpen = " is already open.";
                break;
            case WhyCannotOpenReason.Jammed:
                WhyCannotOpen = " is jammed shut.";
                break;
            case WhyCannotOpenReason.Locked:
                WhyCannotOpen = " must be unlocked before it can be opened.";
                break;
            case WhyCannotOpenReason.NotOpenable:
                WhyCannotOpen = " is not something that can be opened.";
                break;
            case WhyCannotOpenReason.AlternateMechanism:
                WhyCannotOpen = " has an alternate mechanism for opening, such as a button or automatic control.";
                break;
            default:
                WhyCannotOpen = " is not something that can be opened at this time.";
                break;
        }

        return false;
    }

    private void HandleCharacterItemEvent(EventType characterEvent, EventType itemEvent, EventType witnessEvent,
        IGameItem item)
    {
        Actor.HandleEvent(characterEvent, Actor, item);
        item.HandleEvent(itemEvent, Actor, item);
        foreach (IHandleEvents witness in Location.EventHandlersFor(Actor))
        {
            witness.HandleEvent(witnessEvent, Actor, item, witness);
        }
    }

    public void Open(IOpenable openable, ICharacter openableOwner, IEmote playerEmote, bool useCouldLogic = false)
    {
		var executor = Actor;
		var guardChallenge = HostileGuardChallenge.CurrentItem;
		using var execution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(executor);
		bool CanContinue() => ReferenceEquals(Actor, executor) && MudSharp.NPC.AI.CommandExecutionScope.TryContinue(executor);
		if (!CanContinue()) return;
        if (!(useCouldLogic ? CouldOpen(openable) : CanOpen(openable)))
        {
            CanOpen(openable);
            OutputHandler.Send($"You cannot open {openable.Parent.HowSeen(Actor)} because{WhyCannotOpen}");
            return;
        }

        if (useCouldLogic)
        {
			if (!CanContinue()) return;
            WhyCannotOpenReason why = openable.WhyCannotOpen(this);
            switch (why)
            {
                case WhyCannotOpenReason.Locked:
                    ILockable lockable = openable.Parent.GetItemType<ILockable>();
                    if (lockable == null)
                    {
                        return;
                    }

                    var locks = LocksToUnlock(lockable);
                    List<IGameItem> keysRequired = new();
                    foreach (IKey key in ExternalItems.SelectMany(x => x.ShallowAccessibleItems(Actor))
                                                     .SelectNotNull(x => x.GetItemType<IKey>()))
                    {
                        if (locks.RemoveAll(x => x.CanUnlock(Actor, key)) > 0)
                        {
                            keysRequired.Add(key.Parent);
                        }

                        if (!locks.Any())
                        {
                            break;
                        }
                    }

                    IInventoryPlan plan = InventoryPlanFactory.CreatePhaseForEachItem(Actor, keysRequired, DesiredItemState.Held,
                        "key");
                    if (plan.PlanIsFeasible() != GameItems.Inventory.InventoryPlanFeasibility.Feasible)
                    {
                        return;
                    }

                    while (!plan.IsFinished)
                    {
						if (!CanContinue()) return;
						var phase = plan.ExecutePhase();
						if (!CanContinue()) return;
						var key = phase.FirstOrDefault(x => x.OriginalReference.Equals("key"))?.PrimaryTarget?.GetItemType<IKey>();
						if (key is null) return;
                        foreach (ILock theLock in lockable.Locks.ToArray())
                        {
                            if (!theLock.IsLocked || !theLock.CanUnlock(Actor, key))
                            {
                                continue;
                            }

							if (!CanContinue()) return;
							MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted(executor);
                            theLock.Unlock(executor, key, lockable.Parent, null);
                        }
                    }

                    return;
            }
        }

		if (!CanContinue()) return;
        if (openableOwner == null)
        {
            OutputHandler.Handle(
                new MixedEmoteOutput(new Emote("@ open|opens $0", this, openable.Parent)).Append(playerEmote));
            IDoor door = openable as IDoor;
            door?.InstalledExit?.Opposite(Location)
                .Handle(new EmoteOutput(new Emote("@ is opened from the other side.", door.Parent)));
        }
        else
        {
            OutputHandler.Handle(
                new MixedEmoteOutput(new Emote("@ open|opens $1's !0", this, openable.Parent, openableOwner)).Append(
                    playerEmote));
        }

		if (!CanContinue()) return;
		if (guardChallenge is not null &&
		    (!CanOpen(openable) || !guardChallenge.CanCommitItemAction(executor, openable.Parent, null, GuardChallengeAction.Open))) return;
		MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted(executor);
        openable.Open();
		guardChallenge?.Dispose();
        HandleCharacterItemEvent(EventType.CharacterOpenedItem, EventType.ItemOpened,
            EventType.CharacterOpenedItemWitness, openable.Parent);
    }

	private static List<ILock> LocksToUnlock(ILockable lockable) =>
		lockable is IDoor door
			? door.LocksIncludingBuiltIn().Where(x => x.IsLocked).ToList()
			: lockable.Locks.ToList();

    public bool CouldOpen(IOpenable openable)
    {
        if (!Actor.CanManipulateItem(openable.Parent).Truth)
        {
            return false;
        }

        if (CanOpen(openable))
        {
            return true;
        }

        WhyCannotOpenReason why = openable.WhyCannotOpen(this);
        switch (why)
        {
            case WhyCannotOpenReason.AlreadyOpen:
                return true;
            case WhyCannotOpenReason.Locked:
                ILockable lockable = openable.Parent.GetItemType<ILockable>();
                if (lockable == null)
                {
                    return false;
                }

                var locks = LocksToUnlock(lockable);
                if (lockable is IDoor && locks.Count == 0)
                {
                    // A lock override can block the door independently of any keys.
                    return false;
                }

                foreach (IKey key in ExternalItems.SelectMany(x => x.ShallowAccessibleItems(Actor))
                                                 .SelectNotNull(x => x.GetItemType<IKey>()))
                {
                    locks.RemoveAll(x => x.CanUnlock(Actor, key));
                    if (!locks.Any())
                    {
                        break;
                    }
                }

                return !locks.Any();
        }

        return false;
    }

    public string WhyCannotOpen { get; protected set; }

    public bool CanClose(IOpenable openable)
    {
        var manipulation = Actor.CanManipulateItem(openable.Parent);
        if (!manipulation.Truth)
        {
            WhyCannotClose = " " + manipulation.Message;
            return false;
        }

        if (HoldLocs.All(x => CanUseBodypart(x) != CanUseBodypartResult.CanUse))
        {
            WhyCannotClose = $" you do not have any undamaged {WielderDescriptionPlural.ToLowerInvariant()}.";
            return false;
        }

        if (openable.CanClose(this))
        {
            return true;
        }

        switch (openable.WhyCannotClose(this))
        {
            case WhyCannotCloseReason.SingleUse:
                WhyCannotClose = " it cannot be closed once open.";
                break;
            case WhyCannotCloseReason.AlreadyClosed:
                WhyCannotClose = " it is already closed.";
                break;
            case WhyCannotCloseReason.Jammed:
                WhyCannotClose = " it is jammed open.";
                break;
            case WhyCannotCloseReason.Locked:
                WhyCannotClose = " it must be unlocked before it can be closed.";
                break;
            case WhyCannotCloseReason.NotOpenable:
                WhyCannotClose = " it is not something that can be closed.";
                break;
            default:
                WhyCannotClose = " it is not something that can be closed.";
                break;
        }

        return false;
    }

    public void Close(IOpenable openable, ICharacter? openableOwner, IEmote? playerEmote)
    {
        if (!CanClose(openable))
        {
            OutputHandler.Send($"You cannot close {openable.Parent.HowSeen(Actor)} because{WhyCannotClose}");
            return;
        }

        if (openableOwner == null)
        {
            OutputHandler.Handle(
                new MixedEmoteOutput(new Emote("@ close|closes $0", this, openable.Parent)).Append(playerEmote));
            if (openable is IDoor door)
            {
                IEnumerable<IRoomExit> allExit = Gameworld.ExitManager.GetAllExits(Location);
                door.InstalledExit?.Opposite(Location)
                    .Handle(new EmoteOutput(new Emote("@ is closed from the other side.", door.Parent)));
            }
        }
        else
        {
            OutputHandler.Handle(
                new MixedEmoteOutput(new Emote("@ close|closes $1's !0", this, openable.Parent, openableOwner)).Append(
                    playerEmote));
        }

        openable.Close();
        HandleCharacterItemEvent(EventType.CharacterClosedItem, EventType.ItemClosed,
            EventType.CharacterClosedItemWitness, openable.Parent);
    }

    public string WhyCannotClose { get; protected set; }

    public bool CanConnect(IConnectable connectable, IConnectable other)
    {
        if (!ItemManipulationGuard.CanManipulate(Actor, out _, connectable?.Parent, other?.Parent))
        {
            return false;
        }

        if (connectable == null || other == null)
        {
            return false;
        }

        return HoldLocs.Any(x => CanUseBodypart(x) == CanUseBodypartResult.CanUse) &&
               connectable.CanConnect(Actor, other);
    }

    public bool Connect(IConnectable connectable, IConnectable other, IPerceivable ownerConnectable = null,
        IPerceivable ownerOther = null, IEmote? playerEmote = null)
    {
        if (!CanConnect(connectable, other))
        {
            OutputHandler.Send(WhyCannotConnect(connectable, other));
            return false;
        }

        connectable.Connect(Actor, other);
        OutputHandler.Handle(
            new MixedEmoteOutput(new Emote("@ connect|connects $0$?2| on $2||$ to $1$?3| on $3 ||$", Actor,
                    connectable.Parent, other.Parent, ownerConnectable, ownerOther))
                .Append(playerEmote));
        return true;
    }

    public string WhyCannotConnect(IConnectable connectable, IConnectable other)
    {
        if (!ItemManipulationGuard.CanManipulate(Actor, out var manipulationReason, connectable?.Parent, other?.Parent))
        {
            return manipulationReason;
        }

        if (HoldLocs.All(x => CanUseBodypart(x) != CanUseBodypartResult.CanUse))
        {
            return
                $"You do not have any undamaged {WielderDescriptionPlural.ToLowerInvariant()} with which to connect anything.";
        }

        return connectable?.WhyCannotConnect(Actor, other) ?? "You cannot connect that.";
    }

    public bool CanDisconnect(IConnectable connectable, IConnectable other)
    {
        if (!ItemManipulationGuard.CanManipulate(Actor, out _, connectable?.Parent, other?.Parent))
        {
            return false;
        }

        if (connectable == null || other == null)
        {
            return false;
        }

        return HoldLocs.Any(x => CanUseBodypart(x) == CanUseBodypartResult.CanUse) &&
               connectable.CanDisconnect(Actor, other);
    }

    public bool Disconnect(IConnectable connectable, IConnectable other, IPerceivable ownerConnectable = null,
        IPerceivable ownerOther = null, IEmote? playerEmote = null)
    {
        if (!CanDisconnect(connectable, other))
        {
            OutputHandler.Send(WhyCannotDisconnect(connectable, other));
            return false;
        }

        connectable.Disconnect(Actor, other);
        OutputHandler.Handle(
            new MixedEmoteOutput(new Emote("@ disconnect|disconnects $0$?2| on $2||$ from $1$?3| on $3 ||$", Actor,
                connectable.Parent,
                other.Parent, ownerConnectable, ownerOther)).Append(playerEmote));
        return true;
    }

    public string WhyCannotDisconnect(IConnectable connectable, IConnectable other)
    {
        if (!ItemManipulationGuard.CanManipulate(Actor, out var manipulationReason, connectable?.Parent, other?.Parent))
        {
            return manipulationReason;
        }

        if (HoldLocs.All(x => CanUseBodypart(x) != CanUseBodypartResult.CanUse))
        {
            return
                $"You do not have any undamaged {WielderDescriptionPlural.ToLowerInvariant()} with which to disconnect anything.";
        }

        return connectable?.WhyCannotDisconnect(Actor, other) ?? "You cannot disconnect that.";
    }

    #endregion
}
