#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace MudSharp.GameItems.Prototypes;

public interface ITableGameRulesPrototype : IGameItemComponentProto
{
	TableGameRules Rules { get; }
}

public enum TableGameScoring
{
	HighTotal,
	LowTotal,
	BestSuit,
	ExactRoll
}

public sealed record GameRank(string Name, int Points);

/// <summary>
/// A portable rules revision. A game keeps the accepted definition, including the expected
/// printing and its values, even when a builder publishes a replacement during play.
/// </summary>
public sealed record TableGameRules(string Title, TableGameScoring Scoring, int MinimumPlayers,
	int MaximumPlayers, int Ante, int Bet, int Seconds, int HandSize, int Packs,
	IReadOnlyList<string> Suits, IReadOnlyList<GameRank> Ranks, int Dice, int Sides,
	bool Clockwise = true, bool RotateLead = true)
{
	public GameHandling Handling { get; init; } = GameHandling.Protected;
	public bool Demonstration { get; init; }
	public GameHandling Opportunities => Handling.ForGame(UsesDice, HandSize, Demonstration);

	public bool UsesDice => Scoring == TableGameScoring.ExactRoll;
	public int Allowance => Ante + Bet;
	public int HighestCall => Dice * Sides;

	public static TableGameRules LastCup() =>
		new TableGameRules("The Last Cup", TableGameScoring.HighTotal, 2, 2, 1, 1, 90, 1, 1,
			[], [], 0, 0).WithPrinting(PlayingCardPattern.Italian());

	public static TableGameRules Flusso()
	{
		var rules = LastCup();
		return rules with
		{
			Title = "Flusso", Scoring = TableGameScoring.BestSuit, HandSize = 3, MaximumPlayers = 4,
			Ranks = rules.Ranks.Select(rank => rank with
			{
				Points = rank.Name switch
				{
					"ace" => 11,
					"knave" or "knight" or "king" => 10,
					_ => rank.Points
				}
			}).ToArray()
		};
	}

	public static TableGameRules Zara() =>
		new("Zara", TableGameScoring.ExactRoll, 2, 6, 1, 0, 90, 0, 0, [], [], 3, 6);

	public TableGameRules WithPrinting(PlayingCardPattern pattern) => this with
	{
		Suits = pattern.Faces.Select(f => f.Suit).Distinct().ToArray(),
		Ranks = pattern.Faces.Select(f => f.Rank).Distinct().Select((name, i) => new GameRank(name, i + 1)).ToArray()
	};

	public string? Error
	{
		get
		{
			if (!Handling.Valid || Handling.FraudLaw != 0 || Opportunities != Handling ||
			    Demonstration && Handling.Mode == GameSupervision.Protected)
			{
				return "Choose compatible handling for this game. One-card glimpses are for demonstrations only.";
			}

			if (!PlayingCardPattern.IsLabel(Title, 60))
			{
				return "Use a short plain title of up to sixty characters.";
			}

			if (MinimumPlayers < 2 || MaximumPlayers > 12 || MinimumPlayers > MaximumPlayers)
			{
				return "Choose a seat range between two and twelve players.";
			}

			if (Seconds is < 10 or > 3600 || Ante is < 1 or > 100 || Bet is < 0 or > 100)
			{
				return "Allow 10 to 3600 seconds, an ante of 1 to 100 counters and a bet of 0 to 100.";
			}

			if (UsesDice)
			{
				return Dice is >= 1 and <= 12 && Sides is >= 2 and <= 100 && Bet == 0 &&
				       HandSize == 0 && Packs == 0 && Ranks.Count == 0 && Suits.Count == 0
					? null
					: "Use one to twelve dice with two to one hundred sides and no cards or extra bet.";
			}

			if (!Enum.IsDefined(Scoring) || Dice != 0 || Sides != 0 ||
			    Packs is < 1 or > 6 || HandSize is < 1 or > 12)
			{
				return "Choose card scoring, one to six packs and one to twelve cards per hand.";
			}

			if (Ranks.Count == 0 || Suits.Count == 0 || (long)Ranks.Count * Suits.Count > PlayingCardPattern.MaximumCards ||
			    Ranks.Any(r => r.Points is < 0 or > 1000 || !PlayingCardPattern.IsLabel(r.Name, 32)) ||
			    Suits.Any(s => !PlayingCardPattern.IsLabel(s, 32)) ||
			    Suits.Distinct(StringComparer.OrdinalIgnoreCase).Count() != Suits.Count ||
			    Ranks.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Ranks.Count)
			{
				return "Use distinct ranks and suits with plain names, 0 to 1000 points per rank and at most 128 faces per pack.";
			}

			return HandSize * MaximumPlayers > Packs * Ranks.Count * Suits.Count
				? "There must be enough cards for a full table."
				: null;
		}
	}

	public XElement ToXml() => new("Definition", new XAttribute("title", Title), new XAttribute("scoring", Scoring),
		new XAttribute("min", MinimumPlayers), new XAttribute("max", MaximumPlayers), new XAttribute("ante", Ante),
		new XAttribute("bet", Bet), new XAttribute("seconds", Seconds), new XAttribute("hand", HandSize),
		new XAttribute("packs", Packs), new XAttribute("dice", Dice), new XAttribute("sides", Sides),
		new XAttribute("clockwise", Clockwise), new XAttribute("rotate", RotateLead),
		Demonstration ? new XAttribute("demonstration", true) : null,
		Handling == GameHandling.Protected ? null : Handling.ToXml(),
		Suits.Select(s => new XElement("Suit", s)),
		Ranks.Select(r => new XElement("Rank", new XAttribute("points", r.Points), r.Name)));

	public static TableGameRules FromXml(XElement root) =>
		new((string)root.Attribute("title")!, Enum.Parse<TableGameScoring>((string)root.Attribute("scoring")!),
			(int)root.Attribute("min")!, (int)root.Attribute("max")!, (int)root.Attribute("ante")!,
			(int)root.Attribute("bet")!, (int)root.Attribute("seconds")!, (int)root.Attribute("hand")!,
			(int)root.Attribute("packs")!, root.Elements("Suit").Select(s => s.Value).ToArray(),
			root.Elements("Rank").Select(r => new GameRank(r.Value, (int)r.Attribute("points")!)).ToArray(),
			(int)root.Attribute("dice")!, (int)root.Attribute("sides")!,
			(bool)root.Attribute("clockwise")!, (bool)root.Attribute("rotate")!)
		{
			Demonstration = (bool?)root.Attribute("demonstration") ?? false,
			Handling = GameHandling.Read(root.Element("Handling"))
		};
}
