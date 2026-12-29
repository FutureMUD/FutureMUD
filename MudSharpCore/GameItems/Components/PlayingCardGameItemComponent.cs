#nullable enable

using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

internal sealed class PlayingCardGameItemComponent : CardComponent, IPlayingCard, ITransientItemPolicy,
	IItemInteractionPermissions
{
	private PlayingCardGameItemComponentProto _prototype;

	internal PlayingCardGameItemComponent(PlayingCardGameItemComponentProto proto, IGameItem parent, bool temporary)
		: base(parent, proto, temporary)
	{
		_prototype = proto;
	}

	internal PlayingCardGameItemComponent(Models.GameItemComponent row, PlayingCardGameItemComponentProto proto,
		IGameItem parent) : base(row, parent)
	{
		_prototype = proto;
		Card = XElement.Parse(row.Definition).Element("Card") is { } card ? PlayingCard.Load(card) : null;
	}

	internal PlayingCard? Card { get; private set; }
	internal Guid? Area { get; private set; }
	internal int Seat { get; private set; }
	internal string? Hand { get; private set; }
	internal void Bind(Guid area, CardSeat seat)
	{
		Area = area;
		Seat = seat.Number;
		Hand = seat.Active;
	}

	internal void Publish(PlayingCard? card) => Card = card;
	internal static string Save(PlayingCard? card) =>
		new XElement("Definition", card?.Save()).ToString(SaveOptions.DisableFormatting);

	public override IGameItemComponentProto Prototype => _prototype;
	protected override string SaveToXml() => Save(Card);
	protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto) =>
		_prototype = (PlayingCardGameItemComponentProto)newProto;
	public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false) =>
		new PlayingCardGameItemComponent(_prototype, newParent, temporary) { Card = temporary ? Card : null };

	// An empty shell is also safe to retire after interruption on either side of a loose-card transfer.
	public bool IsFan => Card is null;
	public bool RetireOnLoad => IsFan;
	public bool RetireOnLogout => IsFan && !InDoubt;
	public long RetirementPlaneId => 0;
	public ItemRetirementTrigger Triggers => IsFan && !InDoubt
		? ItemRetirementTrigger.BulkDrop | ItemRetirementTrigger.EtherealTransition |
		  ItemRetirementTrigger.TransientBodyDeath | ItemRetirementTrigger.HostBodyChange
		: ItemRetirementTrigger.None;
	public ItemInteractionRestriction Restrictions => InDoubt ? ItemInteractionRestriction.Pickup |
		ItemInteractionRestriction.Give | ItemInteractionRestriction.Drop | ItemInteractionRestriction.Put |
		ItemInteractionRestriction.Sheathe : IsFan && Area.HasValue
		? ItemInteractionRestriction.Pickup | ItemInteractionRestriction.Put | ItemInteractionRestriction.Give |
		  ItemInteractionRestriction.Sheathe | ItemInteractionRestriction.RoomListing
		: ItemInteractionRestriction.None;
	public void SetPermission(ItemInteractionRestriction interaction, bool permitted) { }
	public bool HandlePickupAttempt(ICharacter actor) => !Area.HasValue;
	public override bool PreventsMerging(IGameItemComponent component) => true;
	public override double ComponentWeightMultiplier => IsFan ? 0 : 1;

	public override bool DescriptionDecorator(DescriptionType type) => type is DescriptionType.Short or DescriptionType.Full;
	public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
		bool colour, PerceiveIgnoreFlags flags)
	{
		if (Card is not { } card)
		{
			return type == DescriptionType.Short ? "a fan of playing cards" :
				"The faces of the cards are turned towards their holder.";
		}

		if (type == DescriptionType.Short)
		{
			return "a loose playing card";
		}

		return voyeur is ICharacter viewer && viewer.Body.HeldItems.Contains(Parent)
			? $"This is the {card.Front}. The back shows {card.Reverse}."
			: $"The back of this playing card shows {card.Reverse}.";
	}
}
