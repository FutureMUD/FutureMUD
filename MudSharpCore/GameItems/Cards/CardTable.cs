#nullable enable

namespace MudSharp.GameItems.Cards;

internal sealed record CardSeat(int Number, long Actor, long Body, string Active = "main", DateTime? ReservedUntil = null, long? Admission = null)
{
	internal bool Matches(ICharacter person) => person.InstanceId == Actor && person.Body.Id == Body;
}

internal sealed record PackLink(long Item, long Custodian, long Body, string Stock, int StockOwner = 0);
internal readonly record struct PlacedCard(Guid Id, bool Up = false);

/// <summary>Top is index zero. A private hand can be laid down without changing its contents or controller.</summary>
internal sealed class CardGroup(int owner, string name, bool hand = false)
{
	internal int Owner { get; } = owner;
	internal string Name { get; } = name;
	internal bool IsHand { get; } = hand;
	internal List<PlacedCard> Cards { get; } = [];
	internal string Label => Owner == 0 ? Name : $"{Owner}.{Name}";
	internal string Description => Owner == 0 ? Name : $"{Name} at seat {Owner}";

	internal CardGroup Copy()
	{
		var copy = new CardGroup(Owner, Name, IsHand);
		copy.Cards.AddRange(Cards);
		return copy;
	}

	internal XElement Save() => new("Group", new XAttribute("owner", Owner), new XAttribute("name", Name),
		new XAttribute("hand", IsHand), Cards.Select(x => new XElement(x.Up ? "Up" : "Down", x.Id)));

	internal static CardGroup Load(XElement element)
	{
		var group = new CardGroup((int)element.Attribute("owner")!, (string)element.Attribute("name")!,
			(bool)element.Attribute("hand")!);
		group.Cards.AddRange(element.Elements().Select(x => new PlacedCard((Guid)x, x.Name == "Up")));
		return group;
	}
}

internal sealed class CardTable
{
	internal Guid Id { get; private init; } = Guid.NewGuid();
	internal long Room { get; private init; }
	internal int Layer { get; private init; }
	internal long Surface { get; private init; }
	internal int Dealer { get; set; }
	internal int NextSeat { get; private set; } = 1;
	internal bool ByInvitation { get; set; }
	internal long Dice { get; private init; }
	internal long DiceOwner { get; private init; }
	internal long DiceBody { get; private init; }
	internal PracticeGame? Game { get; set; }
	internal List<PackLink> Packs { get; } = [];
	internal List<CardSeat> Seats { get; } = [];
	internal List<CardGroup> Groups { get; } = [];
	internal CardGroup Stock => Common("stock");
	internal CardGroup Folded => Common("folded");
	internal CardGroup Common(string name) => Groups.Single(x => x.Owner == 0 && x.Name == name);
	internal CardGroup Hand(CardSeat seat) =>
		Groups.Single(x => x.IsHand && x.Owner == seat.Number && x.Name == seat.Active);

	internal bool CanClose(long actor, long body) =>
		Dice != 0 && DiceOwner == actor && DiceBody == body ||
		Packs.Any(p => p.Custodian == actor && p.Body == body) ||
		Seats.Any(s => s.Number == Dealer && s.Actor == actor && s.Body == body && s.ReservedUntil is null);

	// A departed player's stock has already been folded. A new pile with the same name
	// at somebody else's seat must never intercept a loose card returned to that pack.
	internal CardGroup ReturnPile(PackLink pack) =>
		Groups.Find(g => !g.IsHand && g.Owner == pack.StockOwner && g.Name == pack.Stock) ?? Folded;

	internal static CardTable Open(long room, int layer, long surface, long actor, long body, long item, CardPackState pack)
	{
		var table = new CardTable { Room = room, Layer = layer, Surface = surface };
		var founder = table.Join(actor, body);
		table.Dealer = founder.Number;
		table.Admit(founder, item, pack, "stock");
		table.Groups.AddRange([new(0, "centre"), new(0, "waste"), new(0, "folded")]);
		pack.Table = table;
		return table;
	}

	internal static CardTable OpenDice(long room, int layer, long surface, long actor, long body, long item, PracticeGame game)
	{
		var table = new CardTable
		{
			Room = room, Layer = layer, Surface = surface, Dice = item, DiceOwner = actor, DiceBody = body, Game = game
		};
		table.Dealer = table.Join(actor, body).Number;
		game.SetRoster(table);
		return table;
	}

	internal CardSeat Join(long actor, long body)
	{
		if (Seats.Any(x => x.Actor == actor || x.Body == body))
		{
			throw new InvalidOperationException("That seat is already occupied.");
		}

		var seat = new CardSeat(NextSeat++, actor, body);
		Seats.Add(seat);
		if (Dice == 0)
		{
			Groups.Add(new CardGroup(seat.Number, seat.Active, true));
		}
		return seat;
	}

	internal void Admit(CardSeat owner, long item, CardPackState pack, string stock, bool personal = false)
	{
		if (pack.Reservation.HasValue || Packs.Any(p => p.Item == item || p.Stock == stock))
		{
			throw new InvalidOperationException("The pack or its stock is already in play.");
		}

		var group = new CardGroup(personal ? owner.Number : 0, stock);
		group.Cards.AddRange(pack.Cards.Select(x => new PlacedCard(x.Id)));
		Groups.Add(group);
		Packs.Add(new PackLink(item, owner.Actor, owner.Body, stock, group.Owner));
		pack.Reservation = Id;
		pack.HostItemId = Packs[0].Item;
	}

	internal void Leave(CardSeat seat)
	{
		foreach (var group in Groups.Where(x => x.Owner == seat.Number).ToList())
		{
			Folded.Cards.AddRange(group.Cards.Select(x => new PlacedCard(x.Id)));
			Groups.Remove(group);
		}

		Seats.Remove(seat);
		if (Dealer == seat.Number)
		{
			Dealer = Seats.FirstOrDefault()?.Number ?? 0;
		}
	}

	internal void Gather()
	{
		foreach (var pile in Groups.Where(x => x.Owner == 0 && x.Name != "stock"))
		{
			Stock.Cards.AddRange(pile.Cards.Select(x => new PlacedCard(x.Id)));
			pile.Cards.Clear();
		}

		for (var index = 0; index < Stock.Cards.Count; index++)
		{
			Stock.Cards[index] = new PlacedCard(Stock.Cards[index].Id);
		}
	}

	internal bool AccountsFor(IReadOnlyDictionary<long, CardPackState> packs)
	{
		if (Seats.Count == 0 || Seats.All(x => x.Number != Dealer) ||
		    Seats.Any(s => s.Number < 1 || s.Number >= NextSeat) ||
		    Seats.Select(s => s.Number).Distinct().Count() != Seats.Count ||
		    Seats.Select(s => s.Actor).Distinct().Count() != Seats.Count ||
		    Seats.Select(s => s.Body).Distinct().Count() != Seats.Count)
		{
			return false;
		}

		if (Dice != 0)
		{
			return Dice > 0 && DiceOwner > 0 && DiceBody > 0 && Groups.Count == 0 &&
			       Packs.Count == 0 && packs.Count == 0 && Game?.Valid(this, packs) == true;
		}

		if (Packs.Count == 0 || Packs.Count != packs.Count || Packs.Select(x => x.Item).Distinct().Count() != Packs.Count ||
		    Packs.Any(x => !packs.TryGetValue(x.Item, out var pack) || pack.Reservation != Id ||
		                   pack.HostItemId != Packs[0].Item || (x.Item == Packs[0].Item) != (pack.Table?.Id == Id)) ||
		    Seats.Any(s => !Groups.Any(g =>
			    g.Owner == s.Number && g.IsHand && g.Name == s.Active)) ||
		    Groups.Select(g => (g.Owner, g.Name)).Distinct().Count() != Groups.Count ||
		    Groups.Any(g => g.Owner == 0 ? g.IsHand : Seats.All(s => s.Number != g.Owner)) ||
		    new[] { "stock", "centre", "waste", "folded" }.Any(n => !Groups.Any(g => g.Owner == 0 && g.Name == n)))
		{
			return false;
		}

		var missing = new HashSet<Guid>();
		return packs.Values.SelectMany(p => p.Cards).All(c => missing.Add(c.Id)) &&
		       Groups.SelectMany(g => g.Cards).All(c => missing.Remove(c.Id)) && missing.Count == 0 &&
		       (Game is null || Game.Valid(this, packs));
	}

	/// <summary>A free-play cut, flip or freshly opened pack must not identify a previous folded hand by position.</summary>
	internal void CollectPracticeCards()
	{
		foreach (var hand in Groups.Where(g => g.IsHand))
		{
			Folded.Cards.AddRange(hand.Cards);
			hand.Cards.Clear();
		}

		Gather();
		CardMoves.Shuffle(Stock);
	}

	/// <summary>Preserve the actual order within each physical contribution, including substitutions.</summary>
	internal void PackUp(IReadOnlyDictionary<long, CardPackState> packs)
	{
		if (Game is { InProgress: true })
		{
			CollectPracticeCards();
		}

		var order = Groups.OrderByDescending(g => g.Owner == 0 && g.Name == "stock")
			.SelectMany(g => g.Cards)
			.Select((card, i) => (card.Id, Index: i))
			.ToDictionary(x => x.Id, x => x.Index);
		foreach (var pack in packs.Values)
		{
			pack.Cards.Sort((a, b) => order[a.Id].CompareTo(order[b.Id]));
			pack.Release();
		}
	}

	internal CardTable Copy()
	{
		var copy = new CardTable
		{
			Id = Id, Room = Room, Layer = Layer, Surface = Surface, Dealer = Dealer, NextSeat = NextSeat,
			ByInvitation = ByInvitation, Dice = Dice, DiceOwner = DiceOwner, DiceBody = DiceBody, Game = Game?.Copy()
		};
		copy.Packs.AddRange(Packs);
		copy.Seats.AddRange(Seats);
		copy.Groups.AddRange(Groups.Select(g => g.Copy()));
		return copy;
	}

	internal XElement Save() => new("Table", new XAttribute("id", Id), new XAttribute("room", Room),
		new XAttribute("layer", Layer), new XAttribute("surface", Surface), new XAttribute("dealer", Dealer),
		new XAttribute("next", NextSeat), new XAttribute("invite", ByInvitation),
		Dice == 0 ? null : new XElement("Dice", new XAttribute("item", Dice),
			new XAttribute("actor", DiceOwner), new XAttribute("body", DiceBody)),
		Packs.Select(x => new XElement("Pack", new XAttribute("item", x.Item),
			new XAttribute("actor", x.Custodian), new XAttribute("body", x.Body), new XAttribute("stock", x.Stock),
			x.StockOwner == 0 ? null : new XAttribute("owner", x.StockOwner))),
		Seats.Select(x => new XElement("Seat", new XAttribute("n", x.Number), new XAttribute("actor", x.Actor),
			new XAttribute("body", x.Body), new XAttribute("active", x.Active),
			x.Admission is { } venue ? new XAttribute("venue", venue) : null,
			x.ReservedUntil.HasValue ? new XAttribute("until", x.ReservedUntil.Value) : null)),
		Groups.Select(x => x.Save()), Game?.Save());

	internal static CardTable Load(XElement element)
	{
		var table = new CardTable
		{
			Id = (Guid)element.Attribute("id")!, Room = (long)element.Attribute("room")!,
			Layer = (int)element.Attribute("layer")!, Surface = (long)element.Attribute("surface")!,
			Dealer = (int)element.Attribute("dealer")!, NextSeat = (int)element.Attribute("next")!,
			ByInvitation = (bool)element.Attribute("invite")!,
			Dice = (long?)element.Element("Dice")?.Attribute("item") ?? 0,
			DiceOwner = (long?)element.Element("Dice")?.Attribute("actor") ?? 0,
			DiceBody = (long?)element.Element("Dice")?.Attribute("body") ?? 0,
			Game = element.Element("Game") is { } game ? PracticeGame.Load(game) : null
		};
		table.Packs.AddRange(element.Elements("Pack").Select(x => new PackLink((long)x.Attribute("item")!,
			(long)x.Attribute("actor")!, (long)x.Attribute("body")!, (string)x.Attribute("stock")!,
			(int?)x.Attribute("owner") ?? 0)));
		table.Seats.AddRange(element.Elements("Seat").Select(x => new CardSeat((int)x.Attribute("n")!,
			(long)x.Attribute("actor")!, (long)x.Attribute("body")!, (string)x.Attribute("active")!,
			(DateTime?)x.Attribute("until"), (long?)x.Attribute("venue"))));
		table.Groups.AddRange(element.Elements("Group").Select(CardGroup.Load));
		return table;
	}
}
