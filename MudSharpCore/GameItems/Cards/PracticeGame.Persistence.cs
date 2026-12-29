#nullable enable

using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

internal sealed partial class PracticeGame
{
	internal PracticeGame Copy()
	{
		var copy = new PracticeGame(Definition, Revision, Rules)
		{
			Round = Round, Lead = Lead, Phase = Phase, Deadline = Deadline, Result = Result, Roll = Roll,
			Stake = Stake, Lender = Lender
		};
		copy.Players.AddRange(Players.Select(p => p.Copy()));
		copy.Pending.AddRange(Pending);
		return copy;
	}

	internal XElement Save() => new("Game",
		new XAttribute("id", Definition), new XAttribute("revision", Revision), new XAttribute("round", Round),
		new XAttribute("lead", Lead), new XAttribute("phase", Phase), new XAttribute("result", Result),
		Deadline.HasValue ? new XAttribute("until", Deadline.Value) : null,
		Lender != 0 ? new XAttribute("lender", Lender) : null, Rules.ToXml(), Stake?.Save(),
		Players.Select(p => new XElement("Player", new XAttribute("seat", p.Number),
			new XAttribute("ready", p.Ready), new XAttribute("folded", p.Folded), new XAttribute("bet", p.AddedBet),
			new XAttribute("won", p.Winner), p.Call is null ? null : new XAttribute("call", p.Call),
			p.Score is null ? null : new XAttribute("score", p.Score), p.Shown.Select(id => new XElement("Show", id)))),
		Pending.Select(n => new XElement("Pending", n)), Roll.Select(n => new XElement("Die", n)));

	internal static PracticeGame Load(XElement element)
	{
		var game = new PracticeGame((long)element.Attribute("id")!, (int)element.Attribute("revision")!,
			TableGameRules.FromXml(element.Element("Definition")!))
		{
			Round = (Guid)element.Attribute("round")!, Lead = (int)element.Attribute("lead")!,
			Stake = element.Element("Stake") is { } quote ? StakeTerms.Load(quote) : null,
			Lender = (long?)element.Attribute("lender") ?? 0,
			Phase = Enum.Parse<PracticePhase>((string)element.Attribute("phase")!),
			Result = Enum.Parse<PracticeResult>((string)element.Attribute("result")!),
			Deadline = (DateTime?)element.Attribute("until"), Roll = element.Elements("Die").Select(x => (int)x).ToArray()
		};
		game.Players.AddRange(element.Elements("Player").Select(x => new PracticeSeat((int)x.Attribute("seat")!)
		{
			Ready = (bool)x.Attribute("ready")!, Folded = (bool)x.Attribute("folded")!,
			AddedBet = (bool)x.Attribute("bet")!, Winner = (bool)x.Attribute("won")!,
			Call = (int?)x.Attribute("call"), Score = (int?)x.Attribute("score"),
			Shown = x.Elements("Show").Select(id => (Guid)id).ToArray()
		}));
		game.Pending.AddRange(element.Elements("Pending").Select(x => (int)x));
		return game;
	}

	internal bool Valid(CardTable table, IReadOnlyDictionary<long, CardPackState> packs)
	{
		var seats = table.Seats.Select(s => s.Number).ToHashSet();
		if (Rules.Error is not null || Definition < 1 || Revision < 0 || Round == Guid.Empty ||
		    Stake?.Valid(Rules.Allowance * Rules.MaximumPlayers) == false || Lender < 0 ||
		    Stake?.Unlicensed is { } offer && (!table.ByInvitation || table.Surface <= 0 || Lender != 0 ||
		        offer.House is null && (Players.All(x => x.Number != offer.Seat) ||
		            Phase == PracticePhase.Forming && table.Dealer != offer.Seat)) ||
		    !Enum.IsDefined(Phase) || !Enum.IsDefined(Result) || Rules.UsesDice != (table.Dice != 0) ||
		    packs.Count != Rules.Packs || packs.Values.Any(p => !TableGameEquipment.Matches(Rules, p)) ||
		    Players.Count > Rules.MaximumPlayers || Players.All(p => p.Number != Lead) ||
		    Players.Select(p => p.Number).Distinct().Count() != Players.Count ||
		    !seats.IsSubsetOf(Players.Select(p => p.Number)) ||
		    Pending.Distinct().Count() != Pending.Count ||
		    Pending.Any(n => !seats.Contains(n) || Players.All(p => p.Number != n || p.Folded || p.AddedBet)) ||
		    InProgress != Deadline.HasValue || InProgress != (Pending.Count > 0) ||
		    (Phase == PracticePhase.Finished) != (Result != PracticeResult.None) ||
		    Phase != PracticePhase.Forming && (Players.Count < Rules.MinimumPlayers || Players.Any(p => !p.Ready)))
		{
			return false;
		}

		if (Phase == PracticePhase.Forming)
		{
			return Players.Count == seats.Count && TableGameEquipment.Ready(Rules, table, packs) &&
			       Players.All(p => !p.Folded && !p.AddedBet && p.Call is null && !p.Winner && p.Shown.Length == 0);
		}

		if (Rules.UsesDice)
		{
			if (Players.Any(p => p.Folded || p.AddedBet || p.Score.HasValue || p.Shown.Length != 0 ||
			                     p.Call < Rules.Dice || p.Call > Rules.HighestCall))
			{
				return false;
			}

			return Phase switch
			{
				PracticePhase.Calling => Roll.Length == 0 && Players.Count == seats.Count &&
					Players.All(p => !p.Winner && Pending.Contains(p.Number) == !p.Call.HasValue),
				PracticePhase.Finished when Result == PracticeResult.Cancelled =>
					Roll.Length == 0 && Players.All(p => !p.Winner && p.Call is null),
				PracticePhase.Finished when Result is PracticeResult.Hit or PracticeResult.Miss =>
					Roll.Length == Rules.Dice && Roll.All(n => n >= 1 && n <= Rules.Sides) &&
					Players.All(p => p.Call.HasValue && p.Winner == (p.Call == Roll.Sum())) &&
					Players.Any(p => p.Winner) == (Result == PracticeResult.Hit),
				_ => false
			};
		}

		if (Roll.Length != 0 || Players.Any(p => p.Call.HasValue || p.Folded && p.Winner ||
		                                         p.AddedBet && Rules.Bet == 0))
		{
			return false;
		}

		if (Phase == PracticePhase.Choosing)
		{
			return Players.Count(p => !p.Folded) >= 2 &&
			       Players.All(p => !p.Winner && p.Score is null && p.Shown.Length == 0 &&
			                        (p.Folded || seats.Contains(p.Number))) &&
			       table.Seats.All(s => table.Hand(s).Cards.Count ==
			                           (Players.Single(p => p.Number == s.Number).Folded ? 0 : Rules.HandSize));
		}

		if (Phase != PracticePhase.Finished || Players.All(p => !p.Winner) ||
		    table.Groups.Any(g => g != table.Stock && g.Cards.Count != 0))
		{
			return false;
		}

		if (Result == PracticeResult.Uncontested)
		{
			return Players.Count(p => !p.Folded) == 1 && Players.All(p => p.Shown.Length == 0 && p.Score is null);
		}

		var available = table.Stock.Cards.Select(x => x.Id).ToHashSet();
		return Result == PracticeResult.Showdown && Players.Count(p => !p.Folded) > 1 &&
		       Players.All(p => p.Folded ? p.Shown.Length == 0 && p.Score is null :
			       p.Shown.Length == Rules.HandSize && p.Score.HasValue && p.Shown.All(available.Remove));
	}
}
