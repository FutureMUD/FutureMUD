#nullable enable

using System;
using System.Linq;
using System.Xml.Linq;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.NPC.AI;

public interface IGamePlayerAI : IArtificialIntelligence
{
	GamePlayerProfile Profile { get; }
}

public enum GamingReportPolicy
{
	Never,
	AfterLoss,
	Always
}

/// <summary>Builder policy only. Per-player decisions and money never live on a shared AI definition.</summary>
public sealed record GamePlayerProfile
{
	public int Ability { get; init; } = 65;
	public int Aggression { get; init; } = 50;
	public int Caution { get; init; } = 50;
	public int Deception { get; init; } = 15;
	public int Sociability { get; init; } = 30;
	public int Patience { get; init; } = 120;
	public int Delay { get; init; } = 3;
	public int Rounds { get; init; } = 8;
	public bool Teach { get; init; } = true;
	public bool Invite { get; init; }
	public bool Illicit { get; init; }
	public GamingReportPolicy Report { get; init; }
	public long Surface { get; init; }
	public long WillPlay { get; init; }
	public long Reaction { get; init; }
	public long Currency { get; init; }
	public decimal UnitLimit { get; init; }
	public decimal LossLimit { get; init; }
	public decimal Keep { get; init; }
	public int PeriodMinutes { get; init; } = 240;
	// Cheating and observation are independent of tactical deception.
	public GameTrick[] PreferredTricks { get; init; } = [];
	public int TrickChance { get; init; }
	public int Risk { get; init; } = 50;
	public int FocusChance { get; init; }
	public int Suspicion { get; init; } = 50;
	public int ChallengeChance { get; init; }
	public int RefusalChance { get; init; }
	public int MemoryMinutes { get; init; } = 30;

	public static bool SupportedTrick(GameTrick trick) =>
		trick is GameTrick.Glimpse or GameTrick.Mark or GameTrick.Switch or GameTrick.Favour;
	public long[] Games { get; init; } = [];

	public bool Allows(long rules) => Games.Length == 0 || Games.Contains(rules);
	public bool WillWager(long currency, decimal unit, bool illicit = false) =>
		(!illicit || Illicit) && currency > 0 && currency == Currency &&
		unit > 0 && unit <= UnitLimit && LossLimit > 0 && Keep >= 0;

	public bool WouldReport(bool lost) => Illicit &&
		(Report == GamingReportPolicy.Always || lost && Report == GamingReportPolicy.AfterLoss);

	public bool Valid => new[] { Ability, Aggression, Caution, Deception, Sociability }.All(n => n is >= 0 and <= 100) &&
		Patience is >= 30 and <= 3600 && Delay is >= 1 and <= 15 && Rounds is >= 1 and <= 100 &&
		new[] { TrickChance, Risk, FocusChance, Suspicion, ChallengeChance, RefusalChance }.All(n => n is >= 0 and <= 100) &&
		MemoryMinutes is >= 1 and <= 1440 && PreferredTricks.All(SupportedTrick) &&
		PreferredTricks.Distinct().Count() == PreferredTricks.Length &&
		Enum.IsDefined(Report) && PeriodMinutes is >= 1 and <= 43200 && Surface >= 0 && WillPlay >= 0 && Reaction >= 0 && Currency >= 0 &&
		UnitLimit >= 0 && Keep >= 0 && LossLimit >= 0 && Games.All(n => n > 0) && Games.Distinct().Count() == Games.Length;

	public XElement ToXml() => new("Definition",
		new XAttribute("ability", Ability), new XAttribute("aggression", Aggression),
		new XAttribute("caution", Caution), new XAttribute("deception", Deception),
		new XAttribute("sociability", Sociability), new XAttribute("patience", Patience),
		new XAttribute("delay", Delay), new XAttribute("rounds", Rounds),
		new XAttribute("teach", Teach), new XAttribute("invite", Invite), new XAttribute("surface", Surface),
		new XAttribute("illicit", Illicit), new XAttribute("report", Report),
		new XAttribute("will", WillPlay), new XAttribute("reaction", Reaction),
		new XAttribute("currency", Currency), new XAttribute("unit", UnitLimit),
		new XAttribute("loss", LossLimit), new XAttribute("keep", Keep), new XAttribute("period", PeriodMinutes),
		new XAttribute("trickChance", TrickChance), new XAttribute("risk", Risk),
		new XAttribute("focusChance", FocusChance), new XAttribute("suspicion", Suspicion),
		new XAttribute("challengeChance", ChallengeChance), new XAttribute("refusalChance", RefusalChance),
		new XAttribute("memoryMinutes", MemoryMinutes),
		Games.Select(id => new XElement("Game", id)),
		PreferredTricks.Select(trick => new XElement("Trick", trick)));

	public static GamePlayerProfile FromXml(XElement element)
	{
		var defaults = new GamePlayerProfile();
		var profile = defaults with
		{
			Ability = (int?)element.Attribute("ability") ?? defaults.Ability,
			Aggression = (int?)element.Attribute("aggression") ?? defaults.Aggression,
			Caution = (int?)element.Attribute("caution") ?? defaults.Caution,
			Deception = (int?)element.Attribute("deception") ?? defaults.Deception,
			Sociability = (int?)element.Attribute("sociability") ?? defaults.Sociability,
			Patience = (int?)element.Attribute("patience") ?? defaults.Patience,
			Delay = (int?)element.Attribute("delay") ?? defaults.Delay,
			Rounds = (int?)element.Attribute("rounds") ?? defaults.Rounds,
			Teach = (bool?)element.Attribute("teach") ?? defaults.Teach,
			Invite = (bool?)element.Attribute("invite") ?? defaults.Invite,
			Illicit = (bool?)element.Attribute("illicit") ?? false,
			Report = Enum.Parse<GamingReportPolicy>((string?)element.Attribute("report") ?? "Never", true),
			Surface = (long?)element.Attribute("surface") ?? 0,
			WillPlay = (long?)element.Attribute("will") ?? 0,
			Reaction = (long?)element.Attribute("reaction") ?? 0,
			Currency = (long?)element.Attribute("currency") ?? 0,
			UnitLimit = (decimal?)element.Attribute("unit") ?? 0,
			LossLimit = (decimal?)element.Attribute("loss") ?? 0,
			Keep = (decimal?)element.Attribute("keep") ?? 0,
			PeriodMinutes = (int?)element.Attribute("period") ?? defaults.PeriodMinutes,
			Games = element.Elements("Game").Select(x => (long)x).ToArray(),
			PreferredTricks = element.Elements("Trick").Select(x => Enum.Parse<GameTrick>(x.Value, true)).ToArray(),
			TrickChance = (int?)element.Attribute("trickChance") ?? defaults.TrickChance,
			Risk = (int?)element.Attribute("risk") ?? defaults.Risk,
			FocusChance = (int?)element.Attribute("focusChance") ?? defaults.FocusChance,
			Suspicion = (int?)element.Attribute("suspicion") ?? defaults.Suspicion,
			ChallengeChance = (int?)element.Attribute("challengeChance") ?? defaults.ChallengeChance,
			RefusalChance = (int?)element.Attribute("refusalChance") ?? defaults.RefusalChance,
			MemoryMinutes = (int?)element.Attribute("memoryMinutes") ?? defaults.MemoryMinutes
		};
		return profile.Valid ? profile : throw new FormatException("Invalid GamePlayer AI settings.");
	}
}
