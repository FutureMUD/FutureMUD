#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.GameItems.Prototypes;

public interface IPlayingCardPackPrototype : IExclusiveGameItemComponentPrototype<IPlayingCardPack>
{
	PlayingCardPattern Pattern { get; }
}

public interface IPlayingCardPrototype : IExclusiveGameItemComponentPrototype<IPlayingCard>
{
}

/// <summary>Printing instructions only. No suit, rank or duplicate carries an implied game value.</summary>
public sealed record PlayingCardFace(string Rank, string Suit = "", string Wear = "")
{
	public string Name => Suit.Length == 0 ? Rank : $"{Rank} of {Suit}";

	public XElement ToXml() => new("Face",
		new XAttribute("rank", Rank),
		Suit.Length == 0 ? null : new XAttribute("suit", Suit),
		Wear.Length == 0 ? null : new XAttribute("wear", Wear));

	public static PlayingCardFace FromXml(XElement element) =>
		new((string?)element.Attribute("rank") ?? "", (string?)element.Attribute("suit") ?? "",
			(string?)element.Attribute("wear") ?? "");
}

public sealed record PlayingCardPattern(string Back, IReadOnlyList<PlayingCardFace> Faces)
{
	public const int MaximumCards = 128;

	public static PlayingCardPattern Italian() =>
		FromSuits("a pattern of blue knots", ["cups", "swords", "batons", "coins"],
			["ace", "two", "three", "four", "five", "six", "seven", "knave", "knight", "king"]);

	public static PlayingCardPattern French() =>
		FromSuits("a red lattice", ["hearts", "diamonds", "clubs", "spades"],
			["ace", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "jack", "queen", "king"]);

	private static PlayingCardPattern FromSuits(string back, string[] suits, string[] ranks) =>
		new(back, suits.SelectMany(suit => ranks.Select(rank => new PlayingCardFace(rank, suit))).ToArray());

	public XElement ToXml() => new("Definition", new XAttribute("back", Back), Faces.Select(x => x.ToXml()));

	public static PlayingCardPattern FromXml(XElement element) =>
		new((string?)element.Attribute("back") ?? "", element.Elements("Face").Select(PlayingCardFace.FromXml).ToArray());

	public bool IsValid => Faces.Count is > 0 and <= MaximumCards && IsLabel(Back, 80) &&
		Faces.All(face => IsLabel(face.Rank, 32) && (face.Suit.Length == 0 || IsLabel(face.Suit, 32)) &&
		                  (face.Wear.Length == 0 || IsLabel(face.Wear, 80)));

	// Printed text can be read in a room echo. Keep emote, colour and format tokens out of the pattern.
	public static bool IsLabel(string value, int limit) =>
		value.Length <= limit && value.Any(char.IsLetterOrDigit) &&
		value.All(c => char.IsLetterOrDigit(c) || " -'.,()".Contains(c));
}
