#nullable enable

using System;
using System.Xml.Linq;

namespace MudSharp.GameItems.Prototypes;

[Flags]
public enum GameTrick
{
	None = 0,
	Glimpse = 1,
	Mark = 2,
	Switch = 4,
	Favour = 8,
	Signal = 16,
	FalseShuffle = 32,
	SecondDeal = 64,
	Palm = 128
}

public enum GameSupervision { Protected, Observed, Handled }

/// <summary>The rules set the ceiling. A venue and then an authorisation can each restrict the offer.</summary>
public sealed record GameHandling(GameSupervision Mode = GameSupervision.Protected,
	GameTrick Tricks = GameTrick.None, bool Intervene = true, bool Marked = false, bool Mixed = false,
	bool Loaded = false, bool Deal = false, bool Cast = false, long FraudLaw = 0)
{
	public const GameTrick Dealing = GameTrick.FalseShuffle | GameTrick.SecondDeal;
	public const GameTrick Cards = GameTrick.Glimpse | GameTrick.Mark | GameTrick.Switch |
	                               GameTrick.Palm | GameTrick.Signal | Dealing;
	public const GameTrick All = Cards | GameTrick.Favour;
	public static GameHandling Protected { get; } = new();
	public static GameHandling Observed { get; } = new(GameSupervision.Observed, GameTrick.Glimpse);
	public static GameHandling Handled { get; } = new(GameSupervision.Handled,
		GameTrick.Glimpse | GameTrick.Mark | GameTrick.Switch | GameTrick.Favour, Marked: true, Cast: true);

	public bool Valid => FraudLaw >= 0 && (Tricks & ~All) == 0 && Mode switch
	{
		GameSupervision.Protected => Tricks == GameTrick.None && !Marked && !Mixed && !Loaded && !Deal && !Cast,
		GameSupervision.Observed => (Tricks & ~GameTrick.Glimpse) == 0 && !Mixed && !Loaded && !Deal && !Cast,
		GameSupervision.Handled => (!Loaded || !Tricks.HasFlag(GameTrick.Favour)) &&
			((Tricks & Dealing) == 0 || Deal) && (!Tricks.HasFlag(GameTrick.Favour) || Cast),
		_ => false
	};

	public GameHandling ForGame(bool dice, int handSize, bool teaching)
	{
		var actions = Tricks & (dice ? GameTrick.Favour : Cards);
		if (!dice && handSize == 1 && !teaching)
		{
			actions &= ~GameTrick.Glimpse;
		}

		return this with
		{
			Tricks = actions, Loaded = dice && Loaded, Marked = !dice && Marked, Mixed = !dice && Mixed,
			Deal = !dice && Deal, Cast = dice && Cast
		};
	}

	public GameHandling Restrict(GameHandling limit)
	{
		if (!Valid || !limit.Valid || Mode == GameSupervision.Protected || limit.Mode == GameSupervision.Protected)
		{
			return Protected;
		}

		var result = new GameHandling((GameSupervision)Math.Min((int)Mode, (int)limit.Mode),
			Tricks & limit.Tricks, Intervene && limit.Intervene, Marked && limit.Marked,
			Mixed && limit.Mixed, Loaded && limit.Loaded, Deal && limit.Deal, Cast && limit.Cast,
			limit.FraudLaw > 0 ? limit.FraudLaw : FraudLaw);
		return result.Valid ? result : Protected;
	}

	public XElement ToXml() => new("Handling", new XAttribute("v", 1), new XAttribute("mode", Mode),
		new XAttribute("tricks", (int)Tricks), new XAttribute("intervene", Intervene),
		new XAttribute("marked", Marked), new XAttribute("mixed", Mixed), new XAttribute("loaded", Loaded),
		new XAttribute("deal", Deal), new XAttribute("cast", Cast), new XAttribute("fraud", FraudLaw));

	public static GameHandling Read(XElement? element)
	{
		if (element is null) return Protected;
		if ((int?)element.Attribute("v") != 1 ||
		    !Enum.TryParse<GameSupervision>((string?)element.Attribute("mode"), out var mode))
			throw new FormatException("Unknown table supervision.");
		var result = new GameHandling(mode, (GameTrick)(int)element.Attribute("tricks")!,
			(bool)element.Attribute("intervene")!, (bool)element.Attribute("marked")!,
			(bool)element.Attribute("mixed")!, (bool)element.Attribute("loaded")!,
			(bool)element.Attribute("deal")!, (bool)element.Attribute("cast")!, (long)element.Attribute("fraud")!);
		return result.Valid ? result : throw new FormatException("Contradictory table supervision.");
	}
}
