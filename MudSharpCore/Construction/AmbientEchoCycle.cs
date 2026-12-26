#nullable enable

using System.Globalization;

namespace MudSharp.Construction;

/// <summary>One clock per zone, irrespective of how many of its rooms are occupied.</summary>
internal sealed class AmbientEchoCycle
{
	// At most 256 positive Int32 IDs, commas and a timestamp fit in a 4,000 character register.
	private const int SavedHistory = 256;
	private const int BankHistory = 8;
	private readonly List<int> _recent = [];
	private readonly HashSet<int> _lastPulse = [];
	private int _delivered;
	private readonly Dictionary<int, (AmbientLine[] Bank, AmbientLine Line)> _byId = [];
	private readonly Dictionary<AmbientLine[], List<AmbientLine>> _played = [];
	private readonly Dictionary<AmbientLine[], List<AmbientLine>> _previous = [];
	private readonly Random _random;
	private readonly int[] _order = [0, 1, 2];

	internal AmbientEchoCycle(AmbientZone definition, Random random, long now, string? saved)
	{
		Definition = definition;
		_random = random;
		foreach (var bank in definition.Areas.Values.SelectMany(a => new[] { a.Region, a.Local })
		                               .Append(definition.General).Distinct())
		{
			foreach (var line in bank) _byId.Add(line.Id, (bank, line));
		}

		var fields = (saved ?? "").Split(',');
		// A single pulse can use different entries in the same bank in different rooms.
		// Keep that boundary across restarts so all of those entries get a rest.
		if (fields.Length > 1 && int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out var count))
			_delivered = Math.Min(count, SavedHistory);
		foreach (var raw in fields.Skip(2).Take(SavedHistory))
		{
			if (int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var id) &&
			    _byId.ContainsKey(id) && !_recent.Contains(id))
				_recent.Add(id);
		}

		// No catch-up after downtime. A valid unelapsed deadline survives a clean restart.
		Next = long.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out var next) &&
		       next > now && next <= now + definition.MaximumSeconds
			? next
			: NextTime(now);
	}

	internal AmbientZone Definition { get; }
	internal long Next { get; private set; }

	private long NextTime(long now) =>
		now + _random.Next(Definition.MinimumSeconds, Definition.MaximumSeconds + 1);

	internal string Save() => string.Join(",", _recent.Select(x => x.ToString(CultureInfo.InvariantCulture))
		.Prepend(_delivered.ToString(CultureInfo.InvariantCulture))
		.Prepend(Next.ToString(CultureInfo.InvariantCulture)));

	internal void Begin(long now)
	{
		Next = NextTime(now);
		_lastPulse.Clear();
		_lastPulse.UnionWith(_recent.Take(_delivered));
		_delivered = 0;
		_previous.Clear();
		_played.Clear();
		foreach (var id in _recent)
		{
			var (bank, line) = _byId[id];
			if (!_previous.TryGetValue(bank, out var history)) _previous[bank] = history = [];
			if (history.Count < BankHistory) history.Add(line);
		}

		// Draw the tier before choosing the line. A large catalogue must not drown out a local bank.
		Span<int> weights = [Definition.GeneralWeight, Definition.RegionWeight, Definition.LocalWeight];
		var total = weights[0] + weights[1] + weights[2];
		for (var i = 0; i < _order.Length; i++)
		{
			var ticket = _random.Next(total);
			for (var j = 0; j < weights.Length; j++)
			{
				ticket -= weights[j];
				if (ticket >= 0) continue;
				_order[i] = j;
				total -= weights[j];
				weights[j] = 0;
				break;
			}
		}
	}

	internal AmbientLine? Pick(AmbientArea area, AmbientSite site)
	{
		var banks = new[] { Definition.General, area.Region, area.Local };
		bool Eligible(AmbientLine line) => (site.Senses & line.Sense) != 0 && line.Matches(site);
		bool RecentMotif(AmbientLine line) => banks.Any(b =>
			_previous.TryGetValue(b, out var history) && history.Take(2).Any(x => x.Motif == line.Motif));

		foreach (var index in _order)
		{
			var bank = banks[index];
			// Share the same event across compatible rooms, even when their sensory filters differ.
			if (_played.TryGetValue(bank, out var prior) && prior.FirstOrDefault(Eligible) is { } shared) return shared;

			var candidates = bank.Where(x => !_lastPulse.Contains(x.Id) && Eligible(x)).ToList();
			if (candidates.Count == 0) continue;
			if (_previous.TryGetValue(bank, out var history))
			{
				// Retain at least half of the remaining options even for very narrow filters.
				var exclude = history.Where(candidates.Contains).Take(candidates.Count / 2).ToArray();
				candidates.RemoveAll(exclude.Contains);
			}
			if (candidates.Count == 0) continue;
			if (candidates.Any(x => !RecentMotif(x))) candidates.RemoveAll(RecentMotif);
			var ticket = _random.Next(candidates.Sum(x => x.Weight));
			foreach (var candidate in candidates)
			{
				ticket -= candidate.Weight;
				if (ticket < 0) return candidate;
			}
		}

		return null;
	}

	internal void Remember(AmbientLine line)
	{
		var bank = _byId[line.Id].Bank;
		if (!_played.TryGetValue(bank, out var chosen)) _played[bank] = chosen = [];
		if (chosen.Contains(line)) return;
		chosen.Add(line);
		_delivered = Math.Min(SavedHistory, _delivered + 1);
		_recent.Remove(line.Id);
		_recent.Insert(0, line.Id);
		if (_recent.Count > SavedHistory) _recent.RemoveAt(SavedHistory);
	}
}
