#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

/// <summary>An existing venue or monetary authority must opt in explicitly. Never consult it to rescore a hand.</summary>
internal static class SupervisedPlay
{
	internal const string Syntax = "protected | observed [glimpse] [marked] | handled [glimpse] [mark] [switch] [signal] [palm] [deal] [shuffle] [second] [cast] [favour] [marked] [mixed] [loaded] [passive]";

	internal static GameHandling Decode(string? text)
	{
		if (string.IsNullOrWhiteSpace(text)) return GameHandling.Protected;
		try
		{
			return GameHandling.Read(XElement.Parse(text));
		}
		catch (Exception ex) when (ex is FormatException or InvalidOperationException or OverflowException
			or ArgumentException or System.Xml.XmlException)
		{
			return GameHandling.Protected;
		}
	}

	internal static GameHandling At(CardTable table, PracticeGame game)
	{
		if (game.Rules.Opportunities.Mode == GameSupervision.Protected ||
		    table.Surface == 0 && game.Stake is null) return game.Rules.Opportunities;
		using (new FMDB())
		{
			return At(table, game, FMDB.Context);
		}
	}

	internal static GameHandling At(CardTable table, PracticeGame game, FuturemudDatabaseContext db)
	{
		var policy = game.Rules.Opportunities;
		if (policy.Mode == GameSupervision.Protected) return GameHandling.Protected;
		if (table.Surface > 0 &&
		    db.GamingTables.AsNoTracking().SingleOrDefault(t => t.SurfaceId == table.Surface) is { } place)
		{
			policy = policy.Restrict(Decode(place.Handling));
		}

		return game.Stake switch
		{
			{ Licence: { } id } => policy.Restrict(Decode(db.TableGameLicences.Find(id)?.Handling)),
			{ Unlicensed: { } claim } => policy.Restrict(Decode(db.GamingOperations.Find(claim.Operation)?.Handling)),
			null => policy,
			_ => GameHandling.Protected
		};
	}

	internal static GameHandling? Parse(StringStack input, bool law = false)
	{
		var mode = input.PopSpeech().ToLowerInvariant();
		var result = mode switch
		{
			"protected" => GameHandling.Protected,
			"observed" => GameHandling.Observed,
			"handled" => new GameHandling(GameSupervision.Handled),
			_ => null
		};
		if (result is null || mode == "protected" && !input.IsFinished) return null;
		while (!input.IsFinished)
		{
			var flag = input.PopSpeech().ToLowerInvariant();
			result = flag switch
			{
				"glimpse" => result with { Tricks = result.Tricks | GameTrick.Glimpse },
				"mark" => result with { Tricks = result.Tricks | GameTrick.Mark },
				"switch" => result with { Tricks = result.Tricks | GameTrick.Switch },
				"favour" => result with { Tricks = result.Tricks | GameTrick.Favour },
				"shuffle" => result with { Tricks = result.Tricks | GameTrick.FalseShuffle },
				"second" => result with { Tricks = result.Tricks | GameTrick.SecondDeal },
				"palm" => result with { Tricks = result.Tricks | GameTrick.Palm },
				"signal" => result with { Tricks = result.Tricks | GameTrick.Signal },
				"marked" => result with { Marked = true },
				"mixed" => result with { Mixed = true },
				"deal" => result with { Deal = true },
				"cast" => result with { Cast = true },
				"loaded" => result with { Loaded = true },
				"passive" => result with { Intervene = false },
				"fraud" when law && long.TryParse(input.PopSpeech(), out var id) && id > 0 =>
					result with { FraudLaw = id },
				_ => null
			};
			if (result is null) return null;
		}

		return result.Valid ? result : null;
	}

	internal static string Receipt(PracticeGame game) => new XElement("Agreement",
		new XAttribute("dealer", game.Handler), new XAttribute("caster", game.Caster),
		new XAttribute("cut", game.CutBy), game.Handling.ToXml()).ToString(SaveOptions.DisableFormatting);

	internal static string Name(GameTrick trick) => trick switch
	{
		GameTrick.FalseShuffle => "false shuffle",
		GameTrick.SecondDeal => "second deal",
		_ => trick.DescribeEnum().ToLowerInvariant()
	};

	internal static string Describe(GameHandling policy, bool dice)
	{
		if (policy.Mode == GameSupervision.Protected)
			return "Protected play. No managed tricks. Use game list for other rules.";
		var terms = new List<string> { policy.Mode.DescribeEnum() + " play." };
		if (dice)
		{
			terms.Add(policy.Cast ? "The lead player casts." : "The cup is neutral.");
			terms.Add(policy.Loaded ? "Fairness is not guaranteed." : "Fair dice required.");
		}
		else
		{
			terms.Add(!policy.Deal ? "Neutral deal." : (policy.Tricks & GameHandling.Dealing) == 0
				? "A custodian may deal." : "A custodian may deal. Another player may cut.");
			if (policy.Marked) terms.Add("Worn or marked cards accepted.");
			if (policy.Mixed) terms.Add("Mixed packs accepted.");
			terms.Add("Exposed hands score as played.");
		}

		if (policy.Tricks != GameTrick.None)
		{
			terms.Add("Possible handling includes " + Enum.GetValues<GameTrick>()
				.Where(x => x != GameTrick.None && policy.Tricks.HasFlag(x))
				.Select(Name).ListToString() + ".");
		}

		terms.Add(policy.Intervene ? "Close watchers may intervene." : "Watchers can raise concerns only.");
		terms.Add("A dispute cannot stop play or change the result.");
		return string.Join(" ", terms);
	}
}
