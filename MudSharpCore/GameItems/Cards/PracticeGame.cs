#nullable enable

using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

internal enum PracticePhase { Forming, Choosing, Calling, Finished }
internal enum PracticeResult { None, Showdown, Uncontested, Hit, Miss, Cancelled }
internal enum PracticeMove { Check, Bet, Match, Fold, Guess }

internal sealed partial class PracticeSeat(int number)
{
	internal int Number { get; } = number;
	internal bool Ready { get; set; }
	internal bool Folded { get; set; }
	internal bool AddedBet { get; set; }
	internal int? Call { get; set; }
	internal int? Score { get; set; }
	internal Guid[] Shown { get; set; } = [];
	internal bool Winner { get; set; }

	// The face references are assigned once at showdown and never mutated.
	internal PracticeSeat Copy() => (PracticeSeat)MemberwiseClone();
}

/// <summary>Shares stay exact even for a five-counter pot split three ways. No currency or balance is involved.</summary>
internal readonly record struct CounterShare(int Numerator, int Divisor);

/// <summary>
/// All decisions operate on the same detached layout as the physical pieces. A rejected edit cannot
/// publish a deal, a result or a private choice. The table owns the pieces, this object owns only rules and turns.
/// </summary>
internal sealed partial class PracticeGame(long definition, int revision, TableGameRules rules)
{
	internal long Definition { get; } = definition;
	internal int Revision { get; } = revision;
	internal TableGameRules Rules { get; } = rules;
	internal Guid Round { get; private init; } = Guid.NewGuid();
	internal StakeTerms? Stake { get; private set; }
	internal bool Funded => Stake is not null && InProgress;
	internal long Lender { get; set; }
	internal int Lead { get; private set; }
	internal PracticePhase Phase { get; private set; }
	internal PracticeResult Result { get; private set; }
	internal DateTime? Deadline { get; private set; }
	internal List<PracticeSeat> Players { get; } = [];
	internal List<int> Pending { get; } = [];
	internal int[] Roll { get; private set; } = [];
	internal int? Turn => Phase == PracticePhase.Choosing && Pending.Count > 0 ? Pending[0] : null;
	internal bool Betting => Players.Any(p => p.AddedBet);
	internal bool InProgress => Phase is PracticePhase.Calling or PracticePhase.Choosing;
	internal bool Awaiting(int number) => Phase == PracticePhase.Calling ? Pending.Contains(number) : Turn == number;
	internal int Pot => Phase == PracticePhase.Forming ? 0 :
		Players.Count * Rules.Ante + Players.Count(p => p.AddedBet) * Rules.Bet;
	internal int Unmatched => Players.Count(p => p.AddedBet) == 1 ? Rules.Bet : 0;

	internal CounterShare Balance(PracticeSeat player)
	{
		if (Result is PracticeResult.Cancelled or PracticeResult.Miss)
		{
			return new(Rules.Allowance, 1);
		}

		var reserve = player.AddedBet ? Unmatched : Rules.Bet;
		var shares = Players.Count(p => p.Winner);
		return player.Winner ? new(reserve * shares + Pot - Unmatched, shares) : new(reserve, 1);
	}

	internal PracticeGame Rematch(CardTable table)
	{
		var next = new PracticeGame(Definition, Revision, Rules) { Stake = Stake, Lender = Lender };
		var oldOrder = Players.Select(p => p.Number).ToList();
		var newLead = Rules.RotateLead
			? Order(oldOrder, Lead, Rules.Clockwise).Skip(1).FirstOrDefault(n => table.Seats.Any(s => s.Number == n))
			: Lead;
		next.SetRoster(table, newLead);
		return next;
	}

	internal void Quote(StakeTerms? terms, CardTable table)
	{
		if (Phase != PracticePhase.Forming || Demonstration && terms is not null || terms?.Valid(Rules.Allowance * Rules.MaximumPlayers) == false)
		{
			throw new InvalidOperationException("Only a valid offer before play can change the stakes.");
		}

		Stake = terms;
		SetRoster(table);
	}

	internal void SetRoster(CardTable table, int preferredLead = 0)
	{
		if (Phase != PracticePhase.Forming)
		{
			throw new InvalidOperationException("A hand already in play cannot change seats.");
		}

		// Every change of opponents requires fresh consent.
		if (Stake?.Unlicensed is { House: null } offer && table.Dealer != offer.Seat)
		{
			// The dealer's successor has never agreed to keep an unlicensed table.
			Stake = null;
		}

		Players.Clear();
		Players.AddRange(table.Seats.Select(s => new PracticeSeat(s.Number)));
		var preferred = preferredLead == 0 ? Lead : preferredLead;
		Lead = Players.Any(p => p.Number == preferred) ? preferred : table.Dealer;
		AssignHandling(table);
	}

	internal static IEnumerable<int> Order(IReadOnlyList<int> seats, int first, bool clockwise)
	{
		var start = 0;
		while (start < seats.Count && seats[start] != first)
		{
			start++;
		}

		if (start == seats.Count)
		{
			yield break;
		}

		for (var i = 0; i < seats.Count; i++)
		{
			yield return seats[(start + seats.Count + (clockwise ? i : -i)) % seats.Count];
		}
	}

	private IEnumerable<int> From(int seat) => Order(Players.Select(p => p.Number).ToArray(), seat, Rules.Clockwise);

	internal bool Ready(int number, CardTable table, IReadOnlyDictionary<long, CardPackState> packs, DateTime now,
		decimal? acceptedMaximum = null, bool acceptedIllicit = false, bool acceptedHouse = false, Action? beforeDeal = null)
	{
		if (Demonstration && Stake is not null || acceptedHouse != (Stake?.Professional == true) ||
		    acceptedIllicit != (Stake is { Illicit: true, Professional: false }) ||
		    Stake?.Unlicensed is { } offer && (!table.ByInvitation || offer.House is null && table.Dealer != offer.Seat) ||
		    acceptedMaximum != Stake?.Maximum(this) || Phase != PracticePhase.Forming || Players.Count < Rules.MinimumPlayers ||
		    Players.Count > Rules.MaximumPlayers || Players.Find(p => p.Number == number) is not { Ready: false } player ||
		    table.Seats.Any(s => s.ReservedUntil.HasValue) || !TableGameEquipment.Ready(Rules, table, packs, Handling))
		{
			return false;
		}

		player.Ready = true;
		if (Players.Any(p => !p.Ready))
		{
			return true;
		}

		Pending.AddRange(From(Lead));
		if (Rules.UsesDice)
		{
			Phase = PracticePhase.Calling;
		}
		else
		{
			table.Gather();
			beforeDeal?.Invoke();
			PrepareStock(table, Random.Shared);
			var hands = Pending.Select(n => table.Hand(table.Seats.Single(s => s.Number == n))).ToList();
			if (!CardMoves.Deal(table.Stock, hands, Rules.HandSize))
			{
				return false;
			}

			Phase = PracticePhase.Choosing;
		}

		Seal(packs);
		ResetClock(now);
		return true;
	}

	internal void ResetClock(DateTime now) => Deadline = InProgress ? now.AddSeconds(Rules.Seconds) : null;

	internal IReadOnlyList<PracticeMove> Actions(int number)
	{
		if (Phase == PracticePhase.Calling && Pending.Contains(number))
		{
			return [PracticeMove.Guess];
		}

		if (Turn != number)
		{
			return [];
		}

		if (Betting)
		{
			return [PracticeMove.Match, PracticeMove.Fold];
		}

		return Rules.Bet > 0 ? [PracticeMove.Check, PracticeMove.Bet] : [PracticeMove.Check];
	}

	internal bool Decide(int number, PracticeMove move, CardTable table,
		IReadOnlyDictionary<long, CardPackState> packs, DateTime now)
	{
		return Decide(number, move, table, packs, now, false);
	}

	private bool Decide(int number, PracticeMove move, CardTable table,
		IReadOnlyDictionary<long, CardPackState> packs, DateTime now, bool expired)
	{
		if (move == PracticeMove.Guess || !Actions(number).Contains(move) || !expired && now >= Deadline)
		{
			return false;
		}

		var player = Players.Single(p => p.Number == number);
		player.Decided = true;
		player.Sleeve = null;
		Pending.RemoveAt(0);
		switch (move)
		{
			case PracticeMove.Bet:
				// A check is not an answer to a subsequent bet. Revisit all other eligible seats once.
				Pending.Clear();
				Pending.AddRange(From(number).Skip(1).Where(n => Players.Any(p => p.Number == n && !p.Folded)));
				player.AddedBet = true;
				break;
			case PracticeMove.Match:
				player.AddedBet = true;
				break;
			case PracticeMove.Fold:
				player.Folded = true;
				Muck(table, number);
				break;
		}

		Continue(table, packs, now);
		return true;
	}

	internal bool Guess(int number, int total, DateTime now, Func<int> cast)
	{
		if (Phase != PracticePhase.Calling || total < Rules.Dice || total > Rules.HighestCall ||
		    now >= Deadline || !Pending.Remove(number))
		{
			return false;
		}

		var caller = Players.Single(p => p.Number == number);
		caller.Call = total;
		caller.Decided = true;
		if (Pending.Count != 0)
		{
			return true;
		}

		Roll = Enumerable.Range(0, Rules.Dice).Select(_ => cast()).ToArray();
		if (Roll.Any(face => face < 1 || face > Rules.Sides))
		{
			Roll = [];
			Cancel();
			return true;
		}

		var sum = Roll.Sum();
		foreach (var player in Players)
		{
			player.Winner = player.Call == sum;
		}

		Finish(Players.Any(p => p.Winner) ? PracticeResult.Hit : PracticeResult.Miss);
		return true;
	}

	private static void Muck(CardTable table, int number)
	{
		var seat = table.Seats.Single(s => s.Number == number);
		var hand = table.Hand(seat);
		table.Folded.Cards.AddRange(hand.Cards.Select(card => new PlacedCard(card.Id)));
		hand.Cards.Clear();
	}

	private void Continue(CardTable table, IReadOnlyDictionary<long, CardPackState> packs, DateTime now)
	{
		var remaining = Players.Where(p => !p.Folded).ToList();
		if (remaining.Count > 1 && Pending.Count > 0)
		{
			ResetClock(now);
			return;
		}

		if (remaining.Count == 1)
		{
			remaining[0].Winner = true;
			Finish(PracticeResult.Uncontested);
		}
		else
		{
			var faces = packs.Values.SelectMany(pack => pack.Cards).ToDictionary(c => c.Id, c => c.Face);
			foreach (var player in remaining)
			{
				var hand = table.Hand(table.Seats.Single(s => s.Number == player.Number));
				player.Shown = hand.Cards.Select(c => c.Id).ToArray();
				player.Score = TableGameEquipment.Score(Rules, player.Shown.Select(id => faces[id]));
			}

			Discrepancy = DuplicateShown(Rules, remaining.SelectMany(p => p.Shown).Select(id => faces[id]));
			if (Discrepancy)
			{
				foreach (var pack in packs.Values) pack.Review = true;
			}

			var best = Rules.Scoring == TableGameScoring.LowTotal ? remaining.Min(p => p.Score) : remaining.Max(p => p.Score);
			foreach (var player in remaining)
			{
				player.Winner = player.Score == best;
			}

			Finish(PracticeResult.Showdown);
		}

		table.CollectPracticeCards();
	}

	private void Finish(PracticeResult result)
	{
		foreach (var seat in Players)
		{
			seat.Sleeve = null;
			if (seat.Trick is { Result: TrickResult.Planned } pending)
			{
				seat.Trick = pending with { Result = TrickResult.Lost };
			}
		}

		Result = result;
		Pending.Clear();
		Phase = PracticePhase.Finished;
		Deadline = null;
	}

	private void Cancel()
	{
		foreach (var player in Players)
		{
			player.Call = null;
		}

		Finish(PracticeResult.Cancelled);
	}

	internal void Depart(CardSeat seat, CardTable table, IReadOnlyDictionary<long, CardPackState> packs, DateTime now)
	{
		if (Phase == PracticePhase.Calling)
		{
			Cancel();
		}
		else if (Phase == PracticePhase.Choosing && Players.Find(p => p.Number == seat.Number) is { Folded: false } player)
		{
			var wasTurn = Turn == seat.Number;
			var previous = Deadline;
			player.Sleeve = null;
			player.Folded = true;
			Muck(table, seat.Number);
			Pending.Remove(seat.Number);
			if (player.AddedBet && Unmatched > 0)
			{
				// The only bettor left before anyone matched. Nobody else has a call to answer.
				Pending.Clear();
			}

			Continue(table, packs, now);
			if (!wasTurn && InProgress)
			{
				Deadline = previous;
			}
		}

		table.Leave(seat);
		if (Phase == PracticePhase.Forming)
		{
			SetRoster(table);
		}
	}

	internal bool Expire(CardTable table, IReadOnlyDictionary<long, CardPackState> packs, DateTime now)
	{
		if (!InProgress || !(Deadline <= now))
		{
			return false;
		}

		if (Phase == PracticePhase.Calling)
		{
			Cancel();
			return true;
		}

		// Only the system timeout can advance an expired turn. It can never commit extra counters.
		var fallback = Betting ? PracticeMove.Fold : PracticeMove.Check;
		return Decide(Turn!.Value, fallback, table, packs, now, true);
	}
}
