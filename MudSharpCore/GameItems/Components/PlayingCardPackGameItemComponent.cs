#nullable enable

using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

internal sealed class PlayingCardPackGameItemComponent : CardComponent, IPlayingCardPack
{
	private PlayingCardPackGameItemComponentProto _prototype;

	internal PlayingCardPackGameItemComponent(PlayingCardPackGameItemComponentProto proto, IGameItem parent, bool temporary)
		: base(parent, proto, temporary)
	{
		_prototype = proto;
		State = CardPackState.Print(proto.Pattern);
	}

	internal PlayingCardPackGameItemComponent(Models.GameItemComponent row, PlayingCardPackGameItemComponentProto proto,
		IGameItem parent) : base(row, parent)
	{
		_prototype = proto;
		State = CardPackState.Load(row.Definition);
	}

	private PlayingCardPackGameItemComponent(PlayingCardPackGameItemComponent original, IGameItem parent, bool temporary)
		: base(original, parent, temporary)
	{
		_prototype = original._prototype;
		// A physical copy of a closed pack gets its own printing, including wear and any actual shortage.
		var printing = Guid.NewGuid();
		State = new CardPackState(printing, original.State.Cards.Select(x =>
			x with { Id = Guid.NewGuid(), Origin = printing }));
	}

	internal CardPackState State { get; private set; }
	internal CardSession? Session { get; set; }
	internal void Publish(CardPackState state) => State = state;
	public override IGameItemComponentProto Prototype => _prototype;
	internal override long ReturnTo => State.ReturnTo;
	public bool InPlay => InDoubt || State.Reservation.HasValue || WaitingForLender;
	public int CardCount => State.Cards.Count;
	protected override string SaveToXml() => State.Save();
	protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto) =>
		_prototype = (PlayingCardPackGameItemComponentProto)newProto;
	public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false) =>
		new PlayingCardPackGameItemComponent(this, newParent, temporary);
	public override bool PreventsMerging(IGameItemComponent component) => true;
	public override bool PreventsRepositioning() => InPlay;
	public override string WhyPreventsRepositioning() => WaitingForLender
		? " is waiting for its lender." : " is in play. Close the card table first.";
	public override bool PreventsMovement() => InPlay;
	public override string WhyPreventsMovement(ICharacter mover) => WaitingForLender
		? "That pack is waiting for its lender." : "That pack is in play. Close the card table first.";
	public override void ForceMove()
	{
		Session?.Disband();
		ReleaseLoan();
	}

	public override bool DescriptionDecorator(DescriptionType type) => type == DescriptionType.Full;
	public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
		bool colour, PerceiveIgnoreFlags flags)
	{
		var note = WaitingForLender ? "This pack is waiting for its lender." :
			InPlay ? "This pack is in play. Use cards table to see the layout." :
			"Hold the pack and use cards count pack to check it, or cards open pack here to start playing.";
		return $"{description}\n{note}";
	}

	public override void FinaliseLoad()
	{
		base.FinaliseLoad();
		if (State.Reservation.HasValue)
		{
			// Other packs, occupants and the surface may not yet have been loaded.
			Gameworld.HeartbeatManager.SecondHeartbeat -= Recover;
			Gameworld.HeartbeatManager.SecondHeartbeat += Recover;
		}
	}

	private void Recover()
	{
		Gameworld.HeartbeatManager.SecondHeartbeat -= Recover;
		if (!Parent.Deleted && InPlay && Session is null)
		{
			CardSession.Recover(this);
		}
	}

	public override void Delete()
	{
		Gameworld.HeartbeatManager.SecondHeartbeat -= Recover;
		Session?.Disband(this);
		base.Delete();
	}

	public override void Quit()
	{
		Gameworld.HeartbeatManager.SecondHeartbeat -= Recover;
		Session?.Disband();
		base.Quit();
	}
}
