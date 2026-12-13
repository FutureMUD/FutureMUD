#nullable enable

using System.Globalization;
using MudSharp.Character;

namespace MudSharp.Effects.Concrete;

public sealed partial class NpcEmbodiedIntentEffect
{
	// A change of surroundings is evidence for the author to consider. We cannot
	// infer what a sentence means or whether a longer journey is over from it.
	private sealed record PlanContext(string Text, DateTime At, long Room, int Layer, bool Fighting,
		bool Crossed, bool Travelling, bool TravelEnded)
	{
		internal XElement? Save(string key, string current) => Text != current ? null :
			new XElement(key, new XAttribute("at", At.ToString("O", CultureInfo.InvariantCulture)),
				new XAttribute("room", Room), new XAttribute("layer", Layer), new XAttribute("fighting", Fighting),
				new XAttribute("crossed", Crossed), new XAttribute("travelling", Travelling),
				new XAttribute("travelEnded", TravelEnded));

		internal static PlanContext? Read(XElement? element, string text)
		{
			if (element is null || text.Length == 0 ||
			    !long.TryParse(element.Attribute("room")?.Value, out var room) ||
			    !int.TryParse(element.Attribute("layer")?.Value, out var layer)) return null;
			var at = ReadUtc(element.Attribute("at")?.Value);
			bool Flag(string name) => bool.TryParse(element.Attribute(name)?.Value, out var value) && value;
			// A saved plan can survive a restart. Permission to travel together cannot.
			return at == DateTime.MinValue ? null : new(text, at, room, layer, Flag("fighting"),
				Flag("crossed"), false, Flag("travelEnded") || Flag("travelling"));
		}
	}

	private PlanContext? _immediateContext;
	private PlanContext? _shortContext;
	private bool _travelling;

	private PlanContext? ContextFor(string text, DateTime now) =>
		text.Length == 0 || Owner is not ICharacter npc ? null :
			new(text, now, npc.Location?.Id ?? 0, (int)npc.RoomLayer, npc.Combat is not null, false, _travelling, false);

	internal const string TravelOffered = "You offered to travel together. Wait for their choice.";
	private const string TravelAccepted = "They agreed to travel together.";
	private const string TravelEnded = "The travel arrangement ended. Walking together again requires fresh agreement.";

	// Resolve only our own pending receipt. A later action may already be in progress.
	internal void ResolveTravelOffer(bool accepted)
	{
		var outcome = accepted ? TravelAccepted : TravelEnded;
		if (LastOutcome is TravelOffered or TravelAccepted || PlanOutcome is TravelOffered or TravelAccepted)
			Version++;
		if (LastOutcome is TravelOffered or TravelAccepted) LastOutcome = outcome;
		if (PlanOutcome is TravelOffered or TravelAccepted) PlanOutcome = outcome;
		RefreshSavedEffect();
	}

	internal void TravelChanged(bool travelling)
	{
		_travelling = travelling;
		PlanContext? ChangedContext(PlanContext? old, string text) =>
			old is null || old.Text != text ? null : old with { Travelling = travelling, TravelEnded = old.TravelEnded || !travelling };
		_immediateContext = ChangedContext(_immediateContext, NextStep);
		_shortContext = ChangedContext(_shortContext, Agenda);
		Changed = true;
	}

	internal string? ReconsiderPlan(bool immediate, DateTime now, TimeSpan session)
	{
		var text = immediate ? NextStep : Agenda;
		if (text.Length == 0 || Owner is not ICharacter npc || !immediate && MirrorsWork) return null;
		var context = immediate ? _immediateContext : _shortContext;
		if (context is null || context.Text != text)
			return "No original circumstances recorded. Check against the current scene.";
		var changes = new List<string>();
		if (context.Fighting != (npc.Combat is not null))
			changes.Add(context.Fighting ? "you are no longer fighting" : "you are now in a fight");
		if (context.TravelEnded) changes.Add("the travel arrangement ended");
		if (context.Room != (npc.Location?.Id ?? 0)) changes.Add("you are in a different room");
		else if (context.Crossed && immediate) changes.Add("you have crossed an exit since then");
		if (context.Layer != (int)npc.RoomLayer) changes.Add("you changed layer");
		if (session > TimeSpan.Zero && now - context.At >= session)
			changes.Add("this intention predates the current session window");
		return changes.Count == 0 ? null : "Since you decided this, " + string.Join(", ", changes) + ".";
	}
}
