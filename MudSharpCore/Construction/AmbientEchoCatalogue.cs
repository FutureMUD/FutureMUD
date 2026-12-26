#nullable enable

using System.Globalization;
using System.IO;
using MudSharp.Celestial;

namespace MudSharp.Construction;

[Flags]
internal enum AmbientSense
{
	None = 0,
	Ear = 1,
	Eye = 2,
	Feel = 4
}

internal readonly record struct AmbientSite(long Room, long Terrain, RoomOutdoorsType Exposure,
	TimeOfDay Time, string? Season, long? Weather, bool Sky, bool Wind, AmbientSense Senses);

internal sealed record AmbientLine(int Id, int Weight, string Motif, AmbientSense Sense, string Text,
	Func<AmbientSite, bool> Matches);

internal sealed record AmbientArea(int Priority, long Package, AmbientLine[] Region, AmbientLine[] Local);

internal sealed record AmbientZone(long Id, int MinimumSeconds, int MaximumSeconds, int WeatherGap,
	int GeneralWeight, int RegionWeight, int LocalWeight, AmbientLine[] General)
{
	internal Dictionary<long, AmbientArea> Areas { get; } = new();
}

/// <summary>Compile the optional static strings on load or edit, never on a heartbeat.</summary>
internal static class AmbientEchoCatalogue
{
	internal const string Index = "AmbientEchoes";
	internal const string Prefix = Index + ".";
	internal const string Register = "ambientcycle";

	internal static bool IsSource(string name) =>
		name.Equals(Index, StringComparison.OrdinalIgnoreCase) ||
		name.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase);

	// Each zone lists its general bank followed by its area memberships. Area order is
	// intentional: the first matching membership wins if two areas share a room.
	internal static Dictionary<long, AmbientZone> Parse(IReadOnlyDictionary<string, string> sources)
	{
		var zones = new Dictionary<long, AmbientZone>();
		if (!sources.TryGetValue(Index, out var index) || index.Trim().Equals("off", StringComparison.OrdinalIgnoreCase))
		{
			return zones;
		}

		var banks = new Dictionary<string, AmbientLine[]>(StringComparer.OrdinalIgnoreCase);
		var ids = new HashSet<int>();
		AmbientLine[] Bank(string name)
		{
			if (banks.TryGetValue(name, out var existing)) return existing;
			if (name.Length == 0 || !sources.TryGetValue(Prefix + name, out var contents))
				throw new FormatException($"Missing bank {Prefix}{name}.");

			var lines = new List<AmbientLine>();
			ReadRows(Prefix + name, contents, fields =>
			{
				if (fields is not [var key, var weight, var motif, var sense, var tests, var text])
					throw new FormatException("Expected ID, weight, motif, sense, conditions and text.");
				var id = Positive(key);
				if (!ids.Add(id)) throw new FormatException($"Duplicate echo ID {id}.");
				if (motif.Length is 0 or > 40 || text.Length is 0 or > 500 ||
				    text.Any(char.IsControl) || text.IndexOfAny(['<', '>', '{', '}']) >= 0)
					throw new FormatException("Use a short motif and a single plain-text line.");
				var sensory = sense.ToLowerInvariant() switch
				{
					"ear" => AmbientSense.Ear,
					"eye" => AmbientSense.Eye,
					"feel" => AmbientSense.Feel,
					_ => throw new FormatException("Expected ear, eye or feel.")
				};
				lines.Add(new AmbientLine(id, Positive(weight, 1000), motif.ToLowerInvariant(),
					sensory, text, CompileConditions(tests)));
			});
			if (lines.Count == 0) throw new FormatException($"Empty bank {name}.");
			return banks[name] = lines.ToArray();
		}

		AmbientZone? zone = null;
		ReadRows(Index, index, fields =>
		{
			switch (fields)
			{
				case ["zone", var key, var min, var max, var gap, var general, var region, var local, var bank]:
					zone = new AmbientZone(Id(key), Positive(min, 86400), Positive(max, 86400),
						Positive(gap, 3600), Positive(general, 1000), Positive(region, 1000), Positive(local, 1000), Bank(bank));
					if (zone.MinimumSeconds < 30 || zone.MaximumSeconds < zone.MinimumSeconds || !zones.TryAdd(zone.Id, zone))
						throw new FormatException("Duplicate zone or invalid inclusive interval (30 to 86400 seconds).");
					break;
				case ["area", var area, var package, var groupBank, var localBank] when zone is not null:
					if (!zone.Areas.TryAdd(Id(area), new AmbientArea(zone.Areas.Count, package == "*" ? 0 : Id(package),
						    Bank(groupBank), Bank(localBank))))
						throw new FormatException($"Duplicate area {area}.");
					break;
				default:
					throw new FormatException("Expected a zone line followed by its area lines.");
			}
		});
		if (zones.Count == 0 || zones.Values.Any(x => x.Areas.Count == 0))
			throw new FormatException("Each configured zone requires an explicit area list. Use off to disable.");
		return zones;
	}

	private static void ReadRows(string name, string source, Action<string[]> add)
	{
		var number = 0;
		using var reader = new StringReader(source);
		while (reader.ReadLine() is { } line)
		{
			number++;
			if (string.IsNullOrWhiteSpace(line)) continue;
			try
			{
				add(line.Split('|', StringSplitOptions.TrimEntries));
			}
			catch (FormatException ex)
			{
				throw new FormatException($"{name} line {number}. {ex.Message}", ex);
			}
		}
	}

	private static int Positive(string raw, int max = int.MaxValue) =>
		int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n > 0 && n <= max
			? n
			: throw new FormatException($"Expected an integer from 1 to {max}.");

	private static long Id(string raw) =>
		long.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n > 0
			? n
			: throw new FormatException("Expected a positive numeric ID.");

	private static Func<AmbientSite, bool> CompileConditions(string source)
	{
		if (source == "-") return _ => true;
		var conditions = new List<Func<AmbientSite, bool>>();
		var keys = new HashSet<string>();
		foreach (var clause in source.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries))
		{
			var pair = clause.Split('=');
			var key = pair[0];
			if (!keys.Add(key)) throw new FormatException($"Repeated condition {key}.");
			if (pair.Length == 1)
			{
				conditions.Add(key switch
				{
					"open" => x => x.Exposure == RoomOutdoorsType.Outdoors,
					"cave" => x => x.Exposure == RoomOutdoorsType.IndoorsNoLight,
					"shelter" => x => x.Exposure == RoomOutdoorsType.IndoorsClimateExposed,
					"sky" => x => x.Exposure == RoomOutdoorsType.Outdoors && x.Sky,
					"wind" => x => x.Exposure == RoomOutdoorsType.Outdoors && x.Wind,
					_ => throw new FormatException($"Unknown exposure {key}.")
				});
				continue;
			}
			var values = pair[1].Split(',');
			if (pair.Length != 2 || values.Any(string.IsNullOrWhiteSpace))
				throw new FormatException("Expected a nonempty comma-separated list.");
			switch (key)
			{
				case "season":
					var seasons = values.ToHashSet(StringComparer.OrdinalIgnoreCase);
					conditions.Add(x => x.Season is not null && seasons.Contains(x.Season));
					break;
				case "time":
					var times = values.Select(v => Enum.TryParse<TimeOfDay>(v, true, out var time) &&
					                                 Enum.IsDefined(time) && time.ToString().Equals(v, StringComparison.OrdinalIgnoreCase)
						? time
						: throw new FormatException($"Unknown time {v}.")).ToHashSet();
					conditions.Add(x => times.Contains(x.Time));
					break;
				default:
					var ids = values.Select(Id).ToHashSet();
					conditions.Add(key switch
					{
						"terrain" => x => ids.Contains(x.Terrain),
						"room" => x => ids.Contains(x.Room),
						"weather" => x => x.Exposure == RoomOutdoorsType.Outdoors &&
						                  x.Weather is { } weather && ids.Contains(weather),
						_ => throw new FormatException($"Unknown filter {key}.")
					});
					break;
			}
		}
		if (conditions.Count == 0) throw new FormatException("Use - for unrestricted lines.");
		return site =>
		{
			foreach (var test in conditions)
			{
				if (!test(site)) return false;
			}
			return true;
		};
	}
}
