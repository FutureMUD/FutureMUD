#nullable enable

using MudSharp.Construction;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Lending;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

/// <summary>In-place, identifiable remains. A bone tally is never a replacement for
/// the saved item. The only normal admission path is an authorised register entry.</summary>
public sealed class OssuaryGameItemComponent : ContainerGameItemComponent
{
	public OssuaryGameItemComponent(OssuaryGameItemComponentProto proto, IGameItem parent, bool temporary)
		: base(proto, parent, temporary) => IsOpen = true;

	public OssuaryGameItemComponent(Models.GameItemComponent component, OssuaryGameItemComponentProto proto,
		IGameItem parent) : base(component, proto, parent) => IsOpen = true;

	// Never duplicate remains, including when an administrator copies the furniture.
	public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false) =>
		new OssuaryGameItemComponent((OssuaryGameItemComponentProto)Prototype, newParent, temporary);

	public override bool PreventsRepositioning() => true;
	public override string WhyPreventsRepositioning() => "The bone shelves form part of the building.";
	public override bool PreventsMerging(IGameItemComponent component) => true;
	public override bool CanPut(IGameItem item) => false;
	public override int CanPutAmount(IGameItem item) => 0;
	public override void Put(ICharacter? putter, IGameItem item, bool allowMerge = true) { }
	public override WhyCannotPutReason WhyCannotPut(IGameItem item) => WhyCannotPutReason.NotCorrectItemType;
	public override bool CanTake(ICharacter taker, IGameItem item, int quantity) => false;
	public override IGameItem Take(ICharacter taker, IGameItem item, int quantity) =>
		throw new InvalidOperationException("These remains are held in the ossuary.");
	public override bool Take(IGameItem item) => false;
	public override void Empty(ICharacter emptier, IContainer intoContainer, IEmote? playerEmote = null) { }
	public override bool InstallLock(ILock theLock, ICharacter? actor = null) => false;
	public override void Open() { }
	public override void Close() { }

	public override void Delete()
	{
		if (_contents.Count != 0) throw new InvalidOperationException("The ossuary still holds registered remains.");
		base.Delete();
	}

	public override bool HandleDieOrMorph(IGameItem newItem, IRoom location)
	{
		if (_contents.Count != 0) throw new InvalidOperationException("The ossuary still holds registered remains.");
		return base.HandleDieOrMorph(newItem, location);
	}

	public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
		bool colour, PerceiveIgnoreFlags flags) => type is DescriptionType.Full or DescriptionType.Evaluate
		? description + "\n\n" + (_contents.Count switch
		{
			0 => "The tally pegs are bare.",
			1 => "One tally hangs from a peg.",
			_ => $"{_contents.Count.ToString("N0", voyeur)} tallies hang from the pegs."
		})
		: description;

	internal void Lodge(ICharacter actor, GameItem body)
	{
		if (!LoanService.GuardingSettlement || Parent is not GameItem rack || actor.Location != Parent.Location ||
		    body.GetItemType<ICorpse>()?.Decay != DecayState.Skeletal || !base.CanPut(body))
			throw new InvalidOperationException("The ossuary cannot take these remains.");

		body.EnlistLendingCustody();
		rack.EnlistLendingCustody();
		MortuaryService.StopDragging(body);
		using var permit = CivilProtection.AuthoriseTransfer(body);
		if (body.ContainedIn is GameItem source && source.GetItemType<IContainer>() is { } litter)
		{
			source.EnlistLendingCustody();
			litter.Take(actor, body, 0);
		}
		else ((IGameItem)body).Get(null);
		if (!ComponentItemTransfer.IsDetached(body) || actor.Location != Parent.Location)
			throw new InvalidOperationException("The remains could not be transferred.");
		base.Put(actor, body, false);
		if (!ReferenceEquals(body.ContainedIn, Parent) || !_contents.Contains(body))
			throw new InvalidOperationException("The remains did not reach the ossuary.");
	}
}
