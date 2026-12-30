#nullable enable

using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

/// <summary>Origin is the original printing, not the current custodian. An exchange never rewrites it.</summary>
internal sealed record PlayingCard(Guid Id, Guid Origin, PlayingCardFace Face, string Back, string Mark = "")
{
	internal XElement Save() => new("Card", new XAttribute("id", Id), new XAttribute("origin", Origin),
		new XAttribute("back", Back), Mark.Length == 0 ? null : new XAttribute("mark", Mark), Face.ToXml());

	internal static PlayingCard Load(XElement element) => new((Guid)element.Attribute("id")!,
		(Guid)element.Attribute("origin")!, PlayingCardFace.FromXml(element.Element("Face")!),
		(string)element.Attribute("back")!, (string?)element.Attribute("mark") ?? "");

	internal string Front => Face.Name + (Face.Wear.Length == 0 ? "" : $" ({Face.Wear})");
	internal string Reverse => Back + (Mark.Length == 0 ? "" : $", with {Mark}");
}

/// <summary>
/// A committed pack still owns its actual cards. Only the host stores the layout, which refers to identities.
/// Losing a host cannot consume another pack. An empty saved pack is a perfectly valid pack.
/// </summary>
internal sealed class CardPackState(Guid printing, IEnumerable<PlayingCard> cards)
{
	internal Guid Printing { get; } = printing;
	internal List<PlayingCard> Cards { get; } = [.. cards];
	internal long HostItemId { get; set; }
	internal long ReturnTo { get; set; }
	internal bool Review { get; set; }
	internal Guid? Reservation { get; set; }
	internal CardTable? Table { get; set; }

	internal static CardPackState Print(PlayingCardPattern pattern)
	{
		if (!pattern.IsValid)
		{
			throw new ArgumentException("Invalid playing card pattern.", nameof(pattern));
		}

		var printing = Guid.NewGuid();
		return new CardPackState(printing,
			pattern.Faces.Select(face => new PlayingCard(Guid.NewGuid(), printing, face, pattern.Back)));
	}

	internal CardPackState Copy() => new(Printing, Cards)
	{
		HostItemId = HostItemId,
		ReturnTo = ReturnTo,
		Review = Review,
		Reservation = Reservation,
		Table = Table?.Copy()
	};

	internal void Release()
	{
		HostItemId = 0;
		Reservation = null;
		Table = null;
	}

	internal string Save() => new XElement("Definition", new XAttribute("printing", Printing),
		Review ? new XAttribute("review", true) : null,
		ReturnTo == 0 ? null : new XAttribute("returnTo", ReturnTo),
		Reservation is null ? null : new XAttribute("area", Reservation.Value),
		Reservation is null ? null : new XAttribute("host", HostItemId),
		Cards.Select(card => card.Save()), Table?.Save()).ToString(SaveOptions.DisableFormatting);

	internal static CardPackState Load(string definition)
	{
		var root = XElement.Parse(definition);
		var state = new CardPackState((Guid)root.Attribute("printing")!, root.Elements("Card").Select(PlayingCard.Load))
		{
			HostItemId = (long?)root.Attribute("host") ?? 0,
			Review = (bool?)root.Attribute("review") ?? false,
			ReturnTo = (long?)root.Attribute("returnTo") ?? 0,
			Reservation = (Guid?)root.Attribute("area"),
			Table = root.Element("Table") is { } table ? CardTable.Load(table) : null
		};
		if (state.Printing == Guid.Empty || state.Cards.Any(x => x.Id == Guid.Empty || x.Origin == Guid.Empty) ||
		    state.Cards.Select(x => x.Id).Distinct().Count() != state.Cards.Count ||
		    state.Reservation.HasValue != (state.HostItemId > 0) ||
		    state.ReturnTo < 0 || state.ReturnTo > 0 && state.Reservation.HasValue ||
		    state.Table is not null && state.Table.Id != state.Reservation)
		{
			throw new InvalidOperationException("Contradictory playing card identities or pack reservation.");
		}

		return state;
	}
}
