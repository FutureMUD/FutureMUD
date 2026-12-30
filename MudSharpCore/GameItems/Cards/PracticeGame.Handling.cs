#nullable enable

using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

internal enum TrickResult { Planned, Missed, Stopped, Completed, Lost }

/// <summary>Target identity is bound to both the seat and the current body, even across reconnects.</summary>
internal sealed record TrickIntent(GameTrick Kind, int Target, long Actor, long Body, int Position,
	TrickResult Result = TrickResult.Planned)
{
	internal bool Addresses(CardSeat? seat) => seat is not null && seat.Number == Target &&
		seat.Actor == Actor && seat.Body == Body;

	internal XElement Save() => new("Intent", new XAttribute("kind", Kind), new XAttribute("seat", Target),
		new XAttribute("actor", Actor), new XAttribute("body", Body), new XAttribute("position", Position),
		new XAttribute("result", Result));

	internal static TrickIntent Load(XElement x) =>
		new(Enum.Parse<GameTrick>((string)x.Attribute("kind")!), (int)x.Attribute("seat")!,
			(long)x.Attribute("actor")!, (long)x.Attribute("body")!, (int)x.Attribute("position")!,
			Enum.Parse<TrickResult>((string)x.Attribute("result")!));
}

/// <summary>A memory is a past sight, never a live reference into someone else's hand.</summary>
internal sealed record GameSight(int Seat, PlayingCardFace Face, string Source)
{
	internal XElement Save() => new("Sight", new XAttribute("seat", Seat), new XAttribute("source", Source), Face.ToXml());
	internal static GameSight Load(XElement x) => new((int)x.Attribute("seat")!,
		PlayingCardFace.FromXml(x.Element("Face")!), (string)x.Attribute("source")!);
}

internal sealed partial class PracticeSeat
{
	internal bool Decided { get; set; }
	internal bool Disputed { get; set; }
	internal int Focus { get; set; }
	internal TrickIntent? Trick { get; set; }
	internal bool TrickSpent => Trick is not null;
	internal Guid? Sleeve { get; set; }
	internal GameSight[] Sights { get; set; } = [];

	internal XElement? HandlingState()
	{
		if (!Decided && !Disputed && Focus == 0 && Trick is null && !Sleeve.HasValue && Sights.Length == 0)
			return null;
		return new XElement("Handling", new XAttribute("decided", Decided),
			new XAttribute("disputed", Disputed), new XAttribute("focus", Focus),
			Sleeve.HasValue ? new XAttribute("sleeve", Sleeve) : null, Trick?.Save(), Sights.Select(x => x.Save()));
	}

	internal void LoadHandling(XElement? state)
	{
		if (state is null) return;
		Decided = (bool)state.Attribute("decided")!;
		Disputed = (bool)state.Attribute("disputed")!;
		Focus = (int)state.Attribute("focus")!;
		Sleeve = (Guid?)state.Attribute("sleeve");
		Trick = state.Element("Intent") is { } trick ? TrickIntent.Load(trick) : null;
		Sights = state.Elements("Sight").Select(GameSight.Load).ToArray();
	}
}

internal sealed partial class PracticeGame
{
	internal GameHandling Handling { get; private set; } = rules.Opportunities;
	internal bool Demonstration => Rules.Demonstration;
	internal GameTrick Allowed => Handling.Tricks;
	internal int Caster => Rules.UsesDice && Handling.Cast ? Lead : 0;
	internal int Handler { get; private set; }
	internal int CutBy { get; private set; }
	internal bool Discrepancy { get; private set; }
	internal string? Inventory { get; private set; }
	internal PracticeSeat? At(int number) => Players.Find(x => x.Number == number);

	internal void ApplyHandling(CardTable table, GameHandling handling)
	{
		if (Phase != PracticePhase.Forming || !handling.Valid)
			throw new InvalidOperationException("The handling terms are fixed for this hand.");
		Handling = handling;
		SetRoster(table);
	}

	private void AssignHandling(CardTable table)
	{
		var dealer = table.Seats.Find(s => s.Number == table.Dealer);
		Handler = Handling.Deal && dealer is not null && table.Packs.Count > 0 &&
			table.Packs.All(p => p.Custodian == dealer.Actor && p.Body == dealer.Body) ? table.Dealer : 0;
		CutBy = 0;
		Inventory = null;
	}

	internal bool CanFocus(int number, int target) =>
		Handling.Mode != GameSupervision.Protected && Phase == PracticePhase.Forming &&
		number != target && At(target) is not null && At(number) is
			{ Ready: false, Focus: 0, TrickSpent: false };

	internal bool CanAttempt(int number, GameTrick kind, DateTime now)
	{
		if (At(number) is not { TrickSpent: false, Focus: 0, Folded: false, Decided: false } p ||
		    (Allowed & kind) == 0 || !Enum.IsDefined(kind) || InProgress && now >= Deadline) return false;
		return kind switch
		{
			GameTrick.Glimpse => Phase == PracticePhase.Forming && !p.Ready,
			GameTrick.FalseShuffle or GameTrick.SecondDeal => Phase == PracticePhase.Forming && !p.Ready &&
				Handler == number && CutBy == 0 && Players.All(x => !x.Ready),
			GameTrick.Favour => Phase == PracticePhase.Calling && number == Caster && Pending.Contains(number),
			GameTrick.Mark or GameTrick.Switch or GameTrick.Palm or GameTrick.Signal => Turn == number,
			_ => false
		};
	}

	internal bool CanCut(int number) =>
		Phase == PracticePhase.Forming && Handler > 0 && number != Handler && CutBy == 0 &&
		(Allowed & GameHandling.Dealing) != 0 && At(number) is { Ready: false };

	internal bool Cut(int number)
	{
		if (!CanCut(number)) return false;
		CutBy = number;
		return true;
	}

	// A second deal diverts the first card due to a specified seat to the following recipient.
	// A cut is made after any false shuffle. No player gets an oracle for the new top card.
	internal void PrepareStock(CardTable table, Random random)
	{
		var stock = table.Stock;
		var trick = At(Handler)?.Trick;
		if (trick is not { Kind: GameTrick.FalseShuffle or GameTrick.SecondDeal, Result: TrickResult.Completed })
			CardMoves.Shuffle(stock);
		if (CutBy != 0 && stock.Cards.Count > 1)
		{
			var split = random.Next(1, stock.Cards.Count);
			var top = stock.Cards.GetRange(0, split);
			stock.Cards.RemoveRange(0, split);
			stock.Cards.AddRange(top);
		}

		if (trick is { Kind: GameTrick.SecondDeal, Result: TrickResult.Completed } && CutBy == 0)
		{
			var index = Pending.IndexOf(trick.Target);
			if (index >= 0 && index + 1 < stock.Cards.Count)
				(stock.Cards[index], stock.Cards[index + 1]) = (stock.Cards[index + 1], stock.Cards[index]);
		}
	}

	internal bool Conceal(CardTable table, PracticeSeat player)
	{
		if (player.Trick is not { Kind: GameTrick.Palm, Result: TrickResult.Completed } ||
		    Turn != player.Number || table.Stock.Cards.Count == 0 || player.Sleeve.HasValue) return false;
		var card = table.Stock.Cards[0];
		table.Stock.Cards.RemoveAt(0);
		table.Folded.Cards.Add(card);
		player.Sleeve = card.Id;
		return true;
	}

	// A sleeve is held out of the scoring hand. A decision or departure abandons it to the muck.
	internal bool ExchangeSleeve(CardTable table, int number, int index, DateTime now)
	{
		if (Turn != number || now >= Deadline || At(number) is not { Sleeve: { } hidden } player ||
		    player.Decided || index < 0 || index >= Rules.HandSize) return false;
		var slot = table.Folded.Cards.FindIndex(c => c.Id == hidden);
		if (slot < 0) return false;
		var hand = table.Hand(table.Seats.Single(s => s.Number == number));
		table.Folded.Cards[slot] = hand.Cards[index];
		hand.Cards[index] = new PlacedCard(hidden);
		player.Sleeve = null;
		return true;
	}

	internal static bool DuplicateShown(TableGameRules rules, IEnumerable<PlayingCardFace> shown) =>
		shown.GroupBy(x => (x.Rank, x.Suit)).Any(g => g.Count() > rules.Packs);

	// Save a compact fingerprint rather than a second copy of each pack. Only despatch of a
	// successful physical manipulation may reseal a live hand. Seat moves never reauthorise a change.
	private static string Fingerprint(IReadOnlyDictionary<long, CardPackState> packs)
	{
		var text = string.Join("|", packs.OrderBy(x => x.Key).Select(p =>
			FormattableString.Invariant($"{p.Key}/{p.Value.Printing:N}/") +
			string.Concat(p.Value.Cards.OrderBy(c => c.Id).Select(c => c.Save().ToString(SaveOptions.DisableFormatting)))));
		return Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(text)));
	}

	internal void Seal(IReadOnlyDictionary<long, CardPackState> packs)
	{
		if (!Rules.UsesDice && Handling.Mode != GameSupervision.Protected) Inventory = Fingerprint(packs);
	}

	private bool PhysicalIntegrity(IReadOnlyDictionary<long, CardPackState> packs)
	{
		if (Rules.UsesDice || Phase == PracticePhase.Forming) return Inventory is null;
		if (Handling.Mode == GameSupervision.Protected)
			return Inventory is null && packs.Values.All(p => TableGameEquipment.Admits(Rules, p, GameHandling.Protected));
		return packs.Values.All(p => TableGameEquipment.StructurallySound(Rules, p)) &&
			Inventory == Fingerprint(packs);
	}

	private bool ValidIntent(CardTable table, PracticeSeat seat, TrickIntent intent)
	{
		if (!Enum.IsDefined(intent.Kind) || (Allowed & intent.Kind) == 0 || !Enum.IsDefined(intent.Result))
			return false;
		if (intent.Kind is GameTrick.Glimpse or GameTrick.SecondDeal or GameTrick.Signal)
		{
			if (intent.Target <= 0 || intent.Actor <= 0 || intent.Body <= 0 || At(intent.Target) is null ||
			    intent.Target == seat.Number && intent.Kind != GameTrick.SecondDeal) return false;
			var target = table.Seats.Find(x => x.Number == intent.Target);
			// Resolved attempts keep the original target after that person has left.
			if (target is null ? Phase == PracticePhase.Forming : !intent.Addresses(target)) return false;
		}
		else if (intent.Target != 0 || intent.Actor != 0 || intent.Body != 0) return false;

		var planned = intent.Result == TrickResult.Planned;
		return intent.Kind switch
		{
			GameTrick.Favour => seat.Number == Caster && intent.Position >= 1 && intent.Position <= Rules.Sides &&
				(planned ? Phase == PracticePhase.Calling : Phase == PracticePhase.Finished),
			GameTrick.Glimpse => intent.Position == 0 && planned == (Phase == PracticePhase.Forming),
			GameTrick.FalseShuffle or GameTrick.SecondDeal =>
				Handler == seat.Number && (intent.Kind != GameTrick.SecondDeal || intent.Target == Lead) &&
				intent.Position == 0 && planned == (Phase == PracticePhase.Forming) &&
				(CutBy == 0 || planned || intent.Result == TrickResult.Lost),
			GameTrick.Mark or GameTrick.Switch or GameTrick.Signal => !planned &&
				Phase != PracticePhase.Forming && intent.Position >= 1 && intent.Position <= Rules.HandSize,
			GameTrick.Palm => !planned && Phase != PracticePhase.Forming && intent.Position == 0,
			_ => false
		};
	}

	private bool HandlingValid(CardTable table)
	{
		if (Demonstration && Stake is not null || Handling != Rules.Opportunities.Restrict(Handling) ||
		    Discrepancy && Result != PracticeResult.Showdown ||
		    CutBy != 0 && (Handler == 0 || CutBy == Handler || At(CutBy) is null || (Allowed & GameHandling.Dealing) == 0) ||
		    Handler != 0 && (!Handling.Deal || At(Handler) is null) ||
		    Phase == PracticePhase.Forming && Handler != 0 &&
		    (Handler != table.Dealer || table.Packs.Any(x => !table.Seats.Any(s =>
			    s.Number == Handler && s.Actor == x.Custodian && s.Body == x.Body)))) return false;

		foreach (var p in Players)
		{
			if (p.Focus != 0 && (p.Focus == p.Number || At(p.Focus) is null || p.TrickSpent ||
			    Handling.Mode == GameSupervision.Protected)) return false;
			if (p.Trick is { } intent && !ValidIntent(table, p, intent)) return false;
			if (Phase == PracticePhase.Forming && (p.Decided || p.Disputed || p.Sights.Length != 0)) return false;
			if (p.Sleeve.HasValue && (Turn != p.Number || p.Decided ||
			    p.Trick is not { Kind: GameTrick.Palm, Result: TrickResult.Completed } ||
			    !table.Folded.Cards.Any(x => x.Id == p.Sleeve))) return false;
			if (p.Sights.Any(x => x.Seat == p.Number || At(x.Seat) is null ||
			                     (x.Source switch
			                     {
				                     "glimpse" => !Allowed.HasFlag(GameTrick.Glimpse),
				                     "signal" => !Allowed.HasFlag(GameTrick.Signal),
				                     "familiar mark, uncertain" => !Handling.Marked,
				                     _ => true
			                     }) || Rules.Ranks.All(r => r.Name != x.Face.Rank) ||
			                     !Rules.Suits.Contains(x.Face.Suit))) return false;
		}

		return true;
	}
}
