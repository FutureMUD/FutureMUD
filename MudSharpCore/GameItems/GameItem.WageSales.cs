#nullable enable
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Components;
using MudSharp.Magic;

namespace MudSharp.GameItems;

public partial class GameItem
{
	// Limit unattended consumption to plain retail goods. In particular a basket
	// containing another item, a written page or a filled cup is never destroyed.
	internal bool HouseholdStock()
	{
		if (_id == 0 || Deleted || Destroyed || NativeDeletionInProgress || HasDeletionObservers ||
		    HasSupersedingInstance || SpellCreationOrigin != null || InAuctionEscrow() || IsInProtectedCustody || InInventoryOf != null ||
		    Wounds.Any() || Hooks.Any() || !SurfaceLiquidState.IsEmpty ||
		    Effects.Any(x => x is not ItemOnDisplayInShop) ||
		    ContainedIn is null && DirectLocation is not Room ||
		    ContainedIn is not null && ContainedIn.GetItemType<IContainer>() is not
			    (ContainerGameItemComponent or ShopStallGameItemComponent)) return false;
		foreach (var component in Components)
		{
			if (component is IContainer box && box.Contents.Any() ||
			    component is ILockable lockable && lockable.Locks.Any() ||
			    component is ILiquidContainer { LiquidVolume: > 0 } ||
			    component is PaperSheetGameItemComponent page && page.Readables.Any()) return false;
			if (component is not (HoldableGameItemComponent or StackableGameItemComponent or CommodityGameItemComponent or
			    ContainerGameItemComponent or LiquidContainerGameItemComponent or WearableGameItemComponent or
			    ArmourGameItemComponent or ClothingInsulationGameItemComponent or FoodGameItemComponent or
			    PreparedFoodGameItemComponent or VariableGameItemComponent or DestroyableGameItemComponent or
			    PaperSheetGameItemComponent)) return false;
		}
		return true;
	}

	internal void StageHouseholdConsumption()
	{
		if (!LoanService.GuardingSettlement || !HouseholdStock())
			throw new InvalidOperationException("This stock cannot be consumed automatically.");
		if (ContainedIn?.GetItemType<IContainer>() is GameItemComponent box)
		{
			var restore = box.CaptureCustodyRollback() ??
				throw new InvalidOperationException("The display container cannot stage a transfer.");
			LoanService.OnRollback(() => { restore(); box.Changed = true; });
			if (!box.Take(this)) throw new InvalidOperationException("The item left its display container.");
		}
		else if (DirectLocation is Room room)
		{
			LoanService.OnRollback(((ICustodyRollbackLocation)room).CaptureCustodyMembershipRollback([this]));
			room.SetPreparedCurrencyRoomMembership(this, false);
			room.ContentsChanged = true;
		}
		else throw new InvalidOperationException("The stock has no reversible location.");

		SetLendingPosition(null);
		Changed = false;
		Gameworld.SaveManager.Abort(this);
		var plan = new[] { new NativeDeletionNode(this, null, null, []) };
		using (new FMDB()) StageOrdinaryDeletion(FMDB.Context, plan);
		LoanService.PublishOnCommit(() => PublishOrdinaryDeletion(plan));
		LoanService.AfterCommit(Delete);
	}
}
