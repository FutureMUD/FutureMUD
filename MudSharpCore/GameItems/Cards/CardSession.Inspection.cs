#nullable enable

using MudSharp.Effects;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

/// <summary>Recognise a design and mark, never a hidden identity or printing number.</summary>
internal sealed class KnownCardBack : Effect
{
	internal string Back { get; }
	internal PlayingCardFace Face { get; }

	internal KnownCardBack(ICharacter viewer, PlayingCard card) : base(viewer)
	{
		Back = card.Reverse;
		Face = card.Face;
	}

	private KnownCardBack(XElement xml, IPerceivable viewer) : base(xml, viewer)
	{
		var sight = xml.Element("CardBack")!;
		Back = (string)sight.Attribute("back")!;
		Face = PlayingCardFace.FromXml(sight.Element("Face")!);
	}

	public static void InitialiseEffectType() =>
		RegisterFactory("KnownCardBack", (root, owner) => new KnownCardBack(root, owner));
	protected override string SpecificEffectType => "KnownCardBack";
	public override bool SavingEffect => true;
	protected override XElement SaveDefinition() => new("CardBack", new XAttribute("back", Back), Face.ToXml());
	public override string Describe(IPerceiver voyeur) => "Remembers a mark on a playing card.";
}

internal sealed partial class CardSession
{
	internal static void RememberBack(ICharacter viewer, PlayingCard card)
	{
		if (card.Mark.Length == 0) return;
		var known = viewer.EffectsOfType<KnownCardBack>().ToList();
		if (known.Any(x => x.Back == card.Reverse && x.Face == card.Face)) return;
		if (known.Count >= 48) viewer.RemoveEffect(known[0]);
		viewer.AddEffect(new KnownCardBack(viewer, card));
	}

	internal static PlayingCardFace? Recognise(string back, IEnumerable<string> seenBacks,
		IEnumerable<(string Back, PlayingCardFace Face)> memories)
	{
		if (seenBacks.Count(x => x == back) != 1) return null;
		var known = memories.Where(x => x.Back == back).Select(x => x.Face).Distinct().Take(2).ToArray();
		return known.Length == 1 ? known[0] : null;
	}

	private void ReadBacks(CardTable layout, ICharacter viewer, PracticeSeat player)
	{
		var memories = viewer.EffectsOfType<KnownCardBack>().Select(x => (x.Back, x.Face)).ToList();
		if (memories.Count == 0) return;
		var visible = layout.Seats.Where(s => Player(s.Number) is { } guest && CanObserve(viewer, guest, Anchor))
			.SelectMany(s => layout.Hand(s).Cards.Select(c => (s.Number, Actual: Card(c.Id))))
			.Where(x => x.Actual.Mark.Length > 0)
			.Select(x => (x.Number, Back: x.Actual.Reverse)).ToList();
		foreach (var (number, back) in visible.Where(x => x.Number != player.Number))
		{
			if (Recognise(back, visible.Select(x => x.Back), memories) is not { } face ||
			    !Table.Game!.Rules.Ranks.Any(r => r.Name == face.Rank) || !Table.Game.Rules.Suits.Contains(face.Suit))
				continue;
			player.Sights = [..player.Sights, new GameSight(number, face, "familiar mark, uncertain")];
		}
	}

	internal bool WantsInspection => Table.Game is { } game &&
		(game.Discrepancy || game.Players.Any(p => p.Disputed));

	internal ICharacter? Custodian(IGameItem item)
	{
		var link = Table.Packs.Find(x => x.Item == item.Id);
		var seat = Table.Seats.Find(s => s.Actor == (link?.Custodian ?? Table.DiceOwner) &&
		                                s.Body == (link?.Body ?? Table.DiceBody));
		return seat is null ? null : Player(seat.Number);
	}

	internal bool NpcInspection(ICharacter actor)
	{
		if (!ReadyToHandle(actor) || Table.Game is not { InProgress: false }) return false;
		var finding = false;
		foreach (var pack in _packs.Values.Where(p => Custodian(p.Parent) == actor).ToArray())
		{
			if (pack.Prototype is not IPlayingCardPackPrototype print || !actor.CanSee(pack.Parent)) continue;
			var result = Examine(actor, pack.State, print.Pattern, true);
			if (Inspect(actor, pack.Parent, "faces") is null) finding |= result.Irregular;
		}

		if (Dice is not null && Custodian(Anchor) == actor)
			return Inspect(actor, Anchor, "dice", out var irregular) is null && irregular;
		return finding;
	}

	internal static (string Text, bool Irregular) Examine(IPerceiver viewer, CardPackState pack,
		PlayingCardPattern pattern, bool faces)
	{
		string Count(int n) => n.ToString("N0", viewer);
		var report = $"You count {Count(pack.Cards.Count)} of {Count(pattern.Faces.Count)} expected cards.";
		if (!faces)
		{
			var different = pack.Cards.Count(c => c.Back != pattern.Back);
			var marks = pack.Cards.Where(c => c.Mark.Length > 0).GroupBy(c => c.Mark)
				.Select(x => $"{Count(x.Count())} with {x.Key}").ToList();
			return (report + $" {Count(different)} with different backs. " +
				(marks.Count == 0 ? "No visible marks." : marks.ListToString() + ".") +
				" The faces remain hidden.", different != 0 || marks.Count > 0 || pack.Cards.Count != pattern.Faces.Count);
		}

		// Compare visible ranks and suits against this actual pack's declared pattern.
		// Neither a wear description nor a matching back is proof of origin.
		var balances = pattern.Faces.GroupBy(x => x.Name).ToDictionary(g => g.Key, g => g.Count());
		foreach (var card in pack.Cards) balances[card.Face.Name] = balances.GetValueOrDefault(card.Face.Name) - 1;
		var differences = balances.Where(x => x.Value != 0).Select(x => x.Value > 0
			? $"missing {Count(x.Value)} {x.Key}" : $"extra {Count(-x.Value)} {x.Key}").ToList();
		return (report + " " + (differences.Count == 0 ? "Every expected face is present." :
			"The inventory shows " + differences.ListToString() + ".") +
			" This cannot establish who handled the pack.", differences.Count > 0);
	}

	internal string? Inspect(ICharacter custodian, IGameItem item, string part, ICharacter? requester = null) =>
		Inspect(custodian, item, part, out _, requester);

	private string? Inspect(ICharacter actor, IGameItem item, string part, out bool irregular, ICharacter? requester = null)
	{
		irregular = false;
		if (Table.Game is not { InProgress: false } || !ReadyToHandle(actor) || Custodian(item) != actor ||
		    !CanObserve(actor, actor, item) || !actor.CanManipulateItem(item).Truth)
			return "The custodian must be present with the equipment between hands.";

		var examiner = requester ?? actor;
		if (examiner != actor && (!ReadyToHandle(examiner) || !CanObserve(examiner, actor, item) ||
		    !examiner.CanManipulateItem(item).Truth))
			return "The person asking to examine the equipment must still be at the table.";

		if (part == "dice" && Dice is { } set && item == Anchor)
		{
			// Consent offers the dice for a test. The examiner gets their own appraisal.
			examiner.OutputHandler.Send(set.ExamineBalance(examiner, out irregular));
			Announce(v => v == examiner ? "You examine the balance of the dice." :
				$"{examiner.HowSeen(v, true)} examines the balance of the dice.");
			return null;
		}

		if (part is not ("faces" or "backs") || !_packs.TryGetValue(item.Id, out var pack) ||
		    pack.Prototype is not IPlayingCardPackPrototype print)
			return "Choose a pack to examine.";
		var faces = part == "faces";
		irregular = Examine(actor, pack.State, print.Pattern, faces).Irregular;
		if (faces && pack.State.Review)
		{
			var edit = Edit();
			edit.Packs[item.Id].Review = false;
			if (!edit.Commit()) return NotSaved;
		}

		ShowInspection(actor, item, pack.State, print.Pattern, faces);
		return null;
	}

	internal static void ShowInspection(ICharacter actor, IGameItem item, CardPackState state,
		PlayingCardPattern pattern, bool faces)
	{
		foreach (var viewer in actor.Location.LayerCharacters(actor.RoomLayer).Where(v =>
			         Connected(v) && CanObserve(v, actor, item)).ToArray())
		{
			var subject = actor == viewer ? "You lay out" : $"{actor.HowSeen(viewer, true)} lays out";
			viewer.OutputHandler.Send($"{subject} the {(faces ? "faces" : "backs")} of {item.HowSeen(viewer)}. " +
				Examine(viewer, state, pattern, faces).Text);
		}
	}
}
