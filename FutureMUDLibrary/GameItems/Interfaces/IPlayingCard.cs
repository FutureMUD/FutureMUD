#nullable enable

namespace MudSharp.GameItems.Interfaces;

/// <summary>The inventory object representing a pack. Hands and pile order are private to its play area.</summary>
public interface IPlayingCardPack : IGameItemComponent
{
	bool InPlay { get; }
	int CardCount { get; }
}

/// <summary>A real detached card, or a temporary grip on a private hand. A grip never owns any cards.</summary>
public interface IPlayingCard : IGameItemComponent
{
	bool IsFan { get; }
}
