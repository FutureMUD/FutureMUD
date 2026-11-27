#nullable enable
namespace MudSharp.Effects.Concrete;

/// <summary>A private snapshot and a turn-local handle. Only the description and retention are sent to the model.</summary>
internal sealed record NpcDreamMemory(string Handle, string Experience, bool Lasting, object Evidence);

internal sealed partial class NpcResourceRecollections
{
	private string DescribeTravel(Travel x) => x.Crossed
		? $"From {PlaceName(x.Passage.From)} I went {x.Passage.Direction} to {PlaceName(x.Passage.To)}."
		: $"At {PlaceName(x.Passage.From)} I tried {x.Passage.Direction} and stopped before crossing.";

	internal int FreeJourneySlots => TrailLimit - _lastingTravel.Count;

	internal bool FitsJourneyMemory(IEnumerable<(NpcDreamMemory Memory, bool Keep)> choices)
	{
		var retained = _lastingTravel.ToHashSet();
		foreach (var (memory, keep) in choices)
		{
			if (memory.Evidence is not Travel journey) continue;
			if (keep) retained.Add(journey);
			else retained.Remove(journey);
		}
		return retained.Count <= TrailLimit;
	}

	internal IEnumerable<NpcDreamMemory> DreamMemories(IReadOnlyCollection<long> allowed, int capacity, DateTime now, bool journeys = true)
	{
		if (capacity <= 0) yield break;
		int i = 0;
		foreach (var site in Recall(allowed, capacity, now))
			yield return new($"s{++i}", $"{site.Place}: {site.RememberedSource}. Used {site.Uses} times. " +
				(site.Missing ? "Absent at last check." : site.Dry ? "Empty at last check." : "Seen on my last visit."), site.Lasting, site);
		if (!journeys) yield break;
		i = 0;
		foreach (var journey in _trail.Concat(_lastingTravel).Distinct().Where(x =>
			allowed.Contains(x.Passage.From) && allowed.Contains(x.Passage.To)))
			yield return new($"j{++i}", DescribeTravel(journey), _lastingTravel.Contains(journey), journey);
	}

	internal void CommitDream(IEnumerable<(NpcDreamMemory Memory, bool Keep)> choices, Action persist)
	{
		var sites = _sites.ToArray();
		var recent = _trail.ToArray();
		var lasting = _lastingTravel.ToArray();
		try
		{
			foreach (var (memory, keep) in choices) ApplyDream(memory, keep);
			persist();
		}
		catch
		{
			_sites.Clear();
			_sites.AddRange(sites);
			_trail.Clear();
			_trail.AddRange(recent);
			_lastingTravel.Clear();
			_lastingTravel.AddRange(lasting);
			throw;
		}
	}

	private void ApplyDream(NpcDreamMemory memory, bool keep)
	{
		switch (memory.Evidence)
		{
			case Site site:
				var index = _sites.IndexOf(site);
				if (index < 0) break;
				if (keep) _sites[index] = site with { Lasting = true };
				else _sites.RemoveAt(index);
				break;
			case Travel journey when _trail.Contains(journey) || _lastingTravel.Contains(journey):
				_trail.RemoveAll(x => x == journey);
				_lastingTravel.Remove(journey);
				if (keep)
				{
					_lastingTravel.Add(journey);
				}
				break;
		}
	}
}
