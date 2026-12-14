#nullable enable

using System.Xml.Linq;

namespace MudSharp.Effects.Concrete;

internal sealed partial class NpcResourceRecollections
{
	internal sealed record SeenExit(long Exit, long To, string Direction);
	private sealed record Place(long Room, string Name, SeenExit[] Exits, DateTime? NoBite, DateTime? NoDrink);
	private sealed record Travel(Crossing Passage, bool Crossed);
	private readonly List<Place> _places = [];
	private readonly List<Travel> _trail = [];
	private readonly List<Travel> _lastingTravel = [];
	private const int PlaceLimit = 12;
	private const int TrailLimit = 8;
	private const int ExitLimit = 12;

	// Only exits observed by this body are supplied. To is retained for identity and scope
	// checks; the destination of an untried exit is never part of a model observation.
	internal bool Survey(long room, string name, IEnumerable<SeenExit> visible)
	{
		if (room <= 0) return false;
		name = Short(name);
		var exits = visible.Where(x => x.Exit > 0 && x.To > 0 && !string.IsNullOrWhiteSpace(x.Direction))
			.Take(ExitLimit).Select(x => x with { Direction = Short(x.Direction) }).ToArray();
		var prior = _places.Find(x => x.Room == room);
		if (prior?.Name == name && prior.Exits.SequenceEqual(exits)) return false;
		if (prior is not null) _places.Remove(prior);
		_places.Add(new(room, name, exits, prior?.NoBite, prior?.NoDrink));
		if (_places.Count > PlaceLimit) _places.RemoveAt(0);
		return true;
	}

	// Preserve what a bounded inspection failed to find, never the contents
	// of a distant room. A different need may not have been checked at all.
	internal bool RecordLook(long room, bool? bite, bool? drink, DateTime now)
	{
		var i = _places.FindIndex(x => x.Room == room);
		if (i < 0) return false;
		var place = _places[i];
		var updated = place with
		{
			NoBite = bite is null ? place.NoBite : bite.Value ? null : now,
			NoDrink = drink is null ? place.NoDrink : drink.Value ? null : now
		};
		if (place == updated) return false;
		_places[i] = updated;
		return true;
	}

	internal string? LastLook(long room, string purpose, DateTime now)
	{
		var place = _places.Find(x => x.Room == room);
		var when = purpose switch { "water" => place?.NoDrink, "food" => place?.NoBite, _ => null };
		if (when is null || when > now || now - when > TimeSpan.FromMinutes(30)) return null;
		var minutes = (int)(now - when.Value).TotalMinutes;
		var ago = minutes switch { 0 => "just now", 1 => "one minute ago", _ => $"{minutes} minutes ago" };
		return $"You saw no ready {(purpose == "food" ? "food" : "drink")} there {ago}.";
	}

	internal void Stopped(long from, long to, long exit, string direction)
	{
		if (from > 0 && to > 0 && exit > 0)
			RecordTravel(new(from, to, Short(direction), exit), false);
	}

	private void RecordTravel(Crossing passage, bool crossed)
	{
		_trail.Add(new(passage, crossed));
		if (_trail.Count > TrailLimit) _trail.RemoveAt(0);
	}

	private string PlaceName(long id) => _places.Find(x => x.Room == id)?.Name ??
		_sites.Find(x => x.Room == id)?.Place ?? "somewhere I visited";

	private bool KnownPassage(long from, SeenExit way) => _crossings.Any(x =>
		x.Exit > 0 && x.Exit == way.Exit && ((x.From == from && x.To == way.To) || (x.From == way.To && x.To == from)));

	private bool RemembersLegacyDirection(long from, SeenExit way)
	{
		// Older crossings saved DescribeFor, whose optional suffix reflects the door at the time.
		static string Direction(string label)
		{
			var suffix = label.IndexOf(" (", StringComparison.Ordinal);
			return suffix >= 0 && label.EndsWith(')') ? label[..suffix] : label;
		}
		return _crossings.Any(x => x.Exit == 0 && x.From == from && x.To == way.To &&
			Direction(x.Direction).EqualTo(Direction(way.Direction)));
	}

	private Travel? LastAttempt(long from, SeenExit way)
	{
		return _trail.FindLast(Matches) ?? _lastingTravel.FindLast(Matches);

		bool Matches(Travel x) => x.Passage.From == from && x.Passage.To == way.To && x.Passage.Exit == way.Exit;
	}

	internal bool Untried(long from, SeenExit way) => way.Exit > 0 && !KnownPassage(from, way) &&
		!RemembersLegacyDirection(from, way) && LastAttempt(from, way) is null;

	internal string PassageContext(long here, SeenExit way, DateTime now)
	{
		if (LastAttempt(here, way) is { Crossed: false }) return "Last time you tried this way you stopped before getting through.";
		if (!KnownPassage(here, way)) return RemembersLegacyDirection(here, way)
			? "You remember travelling in this direction. Your earlier journey did not identify the exact opening."
			: "You have no memory of travelling through this opening.";
		var last = _trail.LastOrDefault(x => x.Crossed)?.Passage;
		var arrival = last?.Exit == way.Exit && last.To == here && last.From == way.To;
		var prefix = arrival ? "You last remember arriving here from" : "You remember this passage connecting here to";
		var dry = _sites.Any(x => x.Room == way.To && x.Dry && Recent(x, now));
		var food = LastLook(way.To, "food", now);
		var drink = LastLook(way.To, "water", now);
		return $"{prefix} {PlaceName(way.To)}." +
			(food is null ? "" : $" {food}") +
			(dry ? " You last found the water source there empty." : drink is null ? "" : $" {drink}");
	}

	internal object? ExplorationView(long here, IReadOnlyCollection<long> allowed)
	{
		if (!allowed.Contains(here)) return null;
		var recent = _trail.Where(x => allowed.Contains(x.Passage.From) && allowed.Contains(x.Passage.To))
			.TakeLast(6).Select(x => x.Crossed
				? $"{PlaceName(x.Passage.From)} → {x.Passage.Direction} → {PlaceName(x.Passage.To)}"
				: $"{PlaceName(x.Passage.From)} → {x.Passage.Direction}: stopped before crossing").ToArray();
		var openings = _places.AsEnumerable().Reverse().Where(p => allowed.Contains(p.Room))
			.Select(p => new { place = p.Name, here = p.Room == here,
				openings = p.Exits.Where(e => allowed.Contains(e.To) && Untried(p.Room, e))
					.Select(e => e.Direction).Take(4).ToArray() })
			.Where(p => p.openings.Length > 0).OrderByDescending(p => p.here).Take(3).ToArray();
		var lasting = _lastingTravel.Where(x => allowed.Contains(x.Passage.From) && allowed.Contains(x.Passage.To))
			.Select(DescribeTravel).ToArray();
		return recent.Length == 0 && openings.Length == 0 && lasting.Length == 0 ? null :
			new { lasting_journeys = lasting, recent_travel_oldest_first = recent, seen_openings_without_a_remembered_journey = openings };
	}

	private XElement SaveExploration() => new("Exploration",
		_places.Select(p => new XElement("Place", new XAttribute("room", p.Room), new XAttribute("name", p.Name),
			p.NoBite is { } food ? new XAttribute("noBite", food) : null,
			p.NoDrink is { } water ? new XAttribute("noDrink", water) : null,
			p.Exits.Select(e => new XElement("Way", new XAttribute("exit", e.Exit), new XAttribute("to", e.To), e.Direction)))),
		_trail.Select(t => SaveTravel("Travel", t)), _lastingTravel.Select(t => SaveTravel("LastingTravel", t)));

	private static XElement SaveTravel(string name, Travel t) => new(name, new XAttribute("from", t.Passage.From), new XAttribute("to", t.Passage.To),
			new XAttribute("exit", t.Passage.Exit), new XAttribute("crossed", t.Crossed), t.Passage.Direction);

	private static long Id(XElement element, string attribute) =>
		long.TryParse((string?)element.Attribute(attribute), out var value) && value > 0 ? value : 0;

	private static DateTime? ReadTime(XElement xml, string name) =>
		DateTime.TryParse((string?)xml.Attribute(name), System.Globalization.CultureInfo.InvariantCulture,
			System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out var time)
			? time : null;

	private void LoadExploration(XElement resources)
	{
		if (resources.Element("Exploration") is not { } xml) return;
		foreach (var p in xml.Elements("Place").Take(PlaceLimit))
		{
			var room = Id(p, "room");
			Survey(room, (string?)p.Attribute("name") ?? "", p.Elements("Way").Take(ExitLimit)
				.Select(e => new SeenExit(Id(e, "exit"), Id(e, "to"), e.Value)));
			if (ReadTime(p, "noBite") is { } food) RecordLook(room, false, null, food);
			if (ReadTime(p, "noDrink") is { } drink) RecordLook(room, null, false, drink);
		}
		foreach (var t in xml.Elements("Travel").Take(TrailLimit).Concat(xml.Elements("LastingTravel").Take(TrailLimit)))
		{
			var passage = new Crossing(Id(t, "from"), Id(t, "to"), Short(t.Value), Id(t, "exit"));
			if (passage.From > 0 && passage.To > 0 && passage.Exit > 0 &&
			    bool.TryParse((string?)t.Attribute("crossed"), out var crossed))
			{
				if (t.Name == "LastingTravel") _lastingTravel.Add(new(passage, crossed));
				else RecordTravel(passage, crossed);
			}
		}
	}
}
