#nullable enable

using System.Xml.Linq;
using MudSharp.Movement;

namespace MudSharp.Effects.Concrete;

/// <summary>Personal observations and a bounded graph of directed crossings made by this body.</summary>
internal sealed partial class NpcResourceRecollections
{
	internal sealed record Site(long Room, string Kind, string Source, string Place, DateTime Seen, int Uses, bool Missing, long SourceId, bool Dry = false, bool Lasting = false)
	{
		// A drinkable item's former short description may still mention its contents.
		public string RememberedSource => Dry ? "a water source I saw empty" : Source;
	}
	private sealed record Crossing(long From, long To, string Direction, long Exit);
	private readonly List<Site> _sites = [];
	private readonly List<Crossing> _crossings = [];
	private const int MaxCrossings = 48;
	private WeakReference<IMovement>? _lastMovement;

	internal static string Purpose(string kind) => kind is "water source" or "drinking vessel" ? "water" : "food";
	private static bool ValidKind(string kind) => kind is "water source" or "drinking vessel" or "food" or "carcass" or "pasture" or "forage";
	private static string Short(string value) => new(value.RawText().Where(c => !char.IsControl(c)).Take(100).ToArray());

	internal bool Cross(long from, long to, string direction, long exit = 0, IMovement? movement = null)
	{
		if (from <= 0 || to <= 0 || from == to || string.IsNullOrWhiteSpace(direction)) return false;
		// Enter and the two room movement registrations can report one native crossing.
		if (movement is not null)
		{
			if (_lastMovement is not null && _lastMovement.TryGetTarget(out var previous) && ReferenceEquals(previous, movement))
				return false;
			_lastMovement = new(movement);
		}
		var edge = new Crossing(from, to, Short(direction), exit);
		if (exit > 0) RecordTravel(edge, true);
		else if (_crossings.Contains(edge)) return false;
		RememberEdge(edge);
		return true;
	}

	private void RememberEdge(Crossing edge)
	{
		_crossings.RemoveAll(x => x.From == edge.From && x.To == edge.To && (x.Exit == edge.Exit || x.Exit == 0));
		_crossings.Add(edge);
		if (_crossings.Count > MaxCrossings) _crossings.RemoveAt(0);
	}

	private static bool Recent(Site site, DateTime now) => site.Seen <= now &&
		now - site.Seen <= (site.Lasting ? TimeSpan.FromDays(90) : site.Kind is "water source" or "pasture" or "forage" ? TimeSpan.FromDays(30) : TimeSpan.FromHours(6));

	internal void Observe(long room, string place, string kind, string source, bool used, int capacity, DateTime now, long sourceId = 0)
	{
		if (capacity is < 1 or > 16 || room <= 0 || !ValidKind(kind)) return;
		if (Purpose(kind) == "water") RecordLook(room, null, true, now);
		else if (kind != "forage" || used) RecordLook(room, true, null, now);
		_sites.RemoveAll(x => !Recent(x, now));
		var previous = _sites.Find(x => x.Room == room && x.Kind == kind);
		if (previous is not null) _sites.Remove(previous);
		var label = Short(source);
		var sameSource = previous is not null && (sourceId > 0 ? previous.SourceId == sourceId : previous.Source == label);
		var uses = sameSource ? previous!.Uses : 0;
		_sites.Add(new(room, kind, label, Short(place), now, Math.Min(99, uses + (used ? 1 : 0)), false, sourceId, Lasting: sameSource && previous!.Lasting));
		while (_sites.Count > capacity)
		{
			var expendable = _sites.FindIndex(0, _sites.Count - 1, x => !x.Lasting);
			_sites.RemoveAt(Math.Max(0, expendable));
		}
	}

	internal bool Miss(long room, string kind)
	{
		var index = _sites.FindIndex(x => x.Room == room && x.Kind == kind && !x.Missing);
		if (index < 0) return false;
		_sites[index] = _sites[index] with { Missing = true, Dry = false };
		return true;
	}

	internal bool CheckWater(long room, long sourceId, bool empty, DateTime now)
	{
		var index = _sites.FindIndex(x => x.Room == room && x.Kind == "water source" && sourceId > 0 && x.SourceId == sourceId);
		if (index < 0 || _sites[index].Dry == empty && !_sites[index].Missing) return false;
		_sites[index] = _sites[index] with { Missing = false, Dry = empty, Seen = now };
		return true;
	}

	internal IEnumerable<Site> Recall(IReadOnlyCollection<long> allowed, int capacity, DateTime now) =>
		_sites.Where(x => allowed.Contains(x.Room) && Recent(x, now)).TakeLast(Math.Clamp(capacity, 0, 16));

	// No world pathfinder or reverse-edge inference. A crossing must have been experienced in this direction.
	internal string? NextDirection(long here, long destination, IReadOnlyCollection<long> allowed)
	{
		if (here == destination || !allowed.Contains(here) || !allowed.Contains(destination)) return null;
		var seen = new HashSet<long> { here };
		var frontier = new Queue<(long Room, string? First)>();
		frontier.Enqueue((here, null));
		while (frontier.TryDequeue(out var node))
		{
			foreach (var edge in _crossings.Where(e => e.From == node.Room))
			{
				if (!allowed.Contains(edge.To) || !seen.Add(edge.To)) continue;
				var first = node.First ?? edge.Direction;
				if (edge.To == destination) return first;
				frontier.Enqueue((edge.To, first));
			}
		}
		return null;
	}

	internal XElement? Save() => _sites.Count == 0 && _crossings.Count == 0 && _places.Count == 0 && _trail.Count == 0 && _lastingTravel.Count == 0 ? null : new XElement("Resources",
		_sites.Select(x => new XElement("Site", new XAttribute("room", x.Room), new XAttribute("kind", x.Kind),
			new XAttribute("name", x.Source), new XAttribute("place", x.Place), new XAttribute("seen", x.Seen),
			new XAttribute("sourceId", x.SourceId), new XAttribute("uses", x.Uses), new XAttribute("missing", x.Missing),
			new XAttribute("lasting", x.Lasting), new XAttribute("dry", x.Dry))),
		_crossings.Select(x => new XElement("Crossing", new XAttribute("from", x.From), new XAttribute("to", x.To),
			new XAttribute("exit", x.Exit), x.Direction)), SaveExploration());

	internal void Load(XElement? xml)
	{
		if (xml is null) return;
		foreach (var x in xml.Elements("Site").Take(16))
		{
			string kind = (string?)x.Attribute("kind") ?? "";
			if (!ValidKind(kind) || !long.TryParse((string?)x.Attribute("room"), out var room) || room <= 0 ||
			    !DateTime.TryParse((string?)x.Attribute("seen"), System.Globalization.CultureInfo.InvariantCulture,
				    System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out var seen)) continue;
			long.TryParse((string?)x.Attribute("sourceId"), out var sourceId);
			int.TryParse((string?)x.Attribute("uses"), out var uses);
			bool.TryParse((string?)x.Attribute("missing"), out var missing);
			_sites.Add(new(room, kind, Short((string?)x.Attribute("name") ?? ""), Short((string?)x.Attribute("place") ?? ""),
				seen, Math.Clamp(uses, 0, 99), missing, Math.Max(0, sourceId), (bool?)x.Attribute("dry") == true, (bool?)x.Attribute("lasting") == true));
		}
		foreach (var x in xml.Elements("Crossing").Take(MaxCrossings))
			if (long.TryParse((string?)x.Attribute("from"), out var from) && from > 0 &&
			    long.TryParse((string?)x.Attribute("to"), out var to) && to > 0 && from != to && !string.IsNullOrWhiteSpace(x.Value))
				RememberEdge(new(from, to, Short(x.Value), Id(x, "exit")));
		LoadExploration(xml);
	}
}
