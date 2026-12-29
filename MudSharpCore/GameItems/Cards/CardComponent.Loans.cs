#nullable enable

using MudSharp.GameItems.Components;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

public abstract partial class CardComponent
{
	private bool _retrieving;
	internal virtual long ReturnTo => 0;
	internal bool WaitingForLender => ReturnTo > 0 && !_retrieving;

	public override void FinaliseLoad()
	{
		base.FinaliseLoad();
		if (ReturnTo > 0)
		{
			Gameworld.HeartbeatManager.TenSecondHeartbeat -= Retrieve;
			Gameworld.HeartbeatManager.TenSecondHeartbeat += Retrieve;
		}
	}

	public override void Quit()
	{
		if (ReturnTo > 0) Gameworld.HeartbeatManager.TenSecondHeartbeat -= Retrieve;
		base.Quit();
	}

	public override void Delete()
	{
		if (ReturnTo > 0) Gameworld.HeartbeatManager.TenSecondHeartbeat -= Retrieve;
		base.Delete();
	}

	internal void ReturnLoan()
	{
		if (ReturnTo == 0) return;
		Gameworld.HeartbeatManager.TenSecondHeartbeat -= Retrieve;
		Gameworld.HeartbeatManager.TenSecondHeartbeat += Retrieve;
		Retrieve();
	}

	// Closing the layout persisted the lender on the actual, now closed item. Retain custody while
	// the lender is absent, unconscious or has no grip, including if the server is restarted.
	private void Retrieve()
	{
		if (Parent.Deleted || ReturnTo == 0)
		{
			Gameworld.HeartbeatManager.TenSecondHeartbeat -= Retrieve;
			return;
		}

		if (_retrieving || InDoubt) return;
		if (Parent.InInventoryOf?.Actor.InstanceId == ReturnTo)
		{
			ReleaseLoan();
			return;
		}

		if (Parent.Location is not { } room ||
		    room.LayerCharacters(Parent.RoomLayer).FirstOrDefault(p => p.InstanceId == ReturnTo) is not { } npc ||
		    GamePlayerAI.Active(npc) is null || !npc.ColocatedWith(Parent))
		{
			return;
		}

		_retrieving = true;
		try
		{
			if (!npc.CanManipulateItem(Parent).Truth || !room.CanGet(Parent, npc) || !npc.Body.CanGet(Parent, 0) ||
			    npc.Body.GetWithoutMerge(Parent, silent: true, triggerEvents: false) != Parent ||
			    Parent.InInventoryOf != npc.Body)
			{
				return;
			}

			// The physical handover must survive a reboot before the protection is removed.
			Gameworld.SaveManager.Flush();
			if (Parent.InInventoryOf != npc.Body || !ReleaseLoan()) return;
		}
		finally
		{
			_retrieving = false;
		}

		npc.OutputHandler.Handle(new EmoteOutput(new Emote("@ gather|gathers up $0.", npc, Parent),
			flags: OutputFlags.SuppressObscured));
		var bag = npc.Body.ExternalItems.FirstOrDefault(item => item != Parent &&
			item.IsItemType<IContainer>() && item.GetItemType<IOpenable>()?.IsOpen != false &&
			npc.Body.CanPut(Parent, item, null, 0, allowLesserAmounts: false));
		if (bag is not null)
		{
			npc.Body.Put(Parent, bag, null, silent: true, allowLesserAmounts: false);
		}
	}

	internal bool ReleaseLoan()
	{
		if (ReturnTo == 0 || Parent.Deleted) return false;
		CardPersistence.Change release;
		if (this is PlayingCardPackGameItemComponent pack)
		{
			var next = pack.State.Copy();
			next.ReturnTo = 0;
			release = CardPersistence.Update(pack, next);
		}
		else if (this is DiceGameItemComponent dice)
		{
			release = CardPersistence.Update(dice, null);
		}
		else
		{
			return false;
		}

		if (!CardPersistence.Commit([release])) return false;
		Gameworld.HeartbeatManager.TenSecondHeartbeat -= Retrieve;
		return true;
	}
}
