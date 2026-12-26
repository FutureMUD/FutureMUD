#nullable enable

using System.Text;
using MudSharp.Climate;
using MudSharp.FutureProg.Variables;
using MudSharp.Network;
using MudSharp.RPG.Checks;

namespace MudSharp.Construction;

/// <summary>Optional ambient output. Only an explicitly configured world subscribes to the heartbeat.</summary>
internal sealed class AmbientEchoService(IFuturemud world, TimeProvider clock, Random random)
{
	private readonly Dictionary<long, AmbientEchoCycle> _cycles = [];
	private readonly Dictionary<long, long> _weather = [];
	private readonly List<IWeatherController> _controllers = [];
	private long Now => clock.GetUtcNow().ToUnixTimeSeconds();

	private static Dictionary<long, AmbientZone> Read(IFuturemud game, string? key = null, string? value = null)
	{
		var strings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (var name in game.StaticStringNames.Where(AmbientEchoCatalogue.IsSource))
		{
			if (!strings.TryAdd(name, name.Equals(key, StringComparison.OrdinalIgnoreCase) ? value! : game.GetStaticString(name)))
				throw new FormatException($"Multiple static strings named {name}.");
		}

		var zones = AmbientEchoCatalogue.Parse(strings);
		if (zones.Count == 0) return zones;
		if (game.VariableRegister.GetType(ProgVariableTypes.Zone, AmbientEchoCatalogue.Register) != ProgVariableTypes.Text)
			throw new FormatException($"A text register named {AmbientEchoCatalogue.Register} is required on zones.");
		foreach (var zone in zones.Values)
		{
			if (game.Zones.Get(zone.Id) is null) throw new FormatException($"Unknown zone {zone.Id}.");
			foreach (var id in zone.Areas.Keys)
			{
				if (game.Areas.Get(id) is null) throw new FormatException($"Unknown area {id}.");
			}
		}

		return zones;
	}

	internal static string? CheckEdit(IFuturemud game, string name, string value)
	{
		if (!AmbientEchoCatalogue.IsSource(name)) return null;
		// StaticStrings.Text is a MySQL TEXT field with the three-byte utf8 character set.
		if (Encoding.UTF8.GetByteCount(value) > ushort.MaxValue || value.Any(char.IsSurrogate))
			return "This static string must fit in 65,535 UTF-8 bytes using one to three bytes per character.";
		try
		{
			Read(game, name, value);
			return null;
		}
		catch (FormatException ex)
		{
			return ex.Message;
		}
	}

	internal void Reload()
	{
		if (_cycles.Count > 0)
		{
			world.HeartbeatManager.TenSecondHeartbeat -= Tick;
			foreach (var controller in _controllers) controller.WeatherEcho -= WeatherEcho;
			_controllers.Clear();
			_cycles.Clear();
		}

		Dictionary<long, AmbientZone> zones;
		try
		{
			zones = Read(world);
		}
		catch (FormatException ex)
		{
			world.DebugMessage($"Ambient echoes disabled. {ex.Message}");
			return;
		}

		if (zones.Count == 0) return;
		foreach (var definition in zones.Values)
		{
			var zone = world.Zones.Get(definition.Id);
			var saved = world.VariableRegister.GetValue(zone, AmbientEchoCatalogue.Register)?.GetObject as string;
			_cycles.Add(definition.Id, new AmbientEchoCycle(definition, random, Now, saved));
		}

		foreach (var controller in world.WeatherControllers)
		{
			_controllers.Add(controller);
			controller.WeatherEcho += WeatherEcho;
		}

		world.HeartbeatManager.TenSecondHeartbeat += Tick;
	}

	private void WeatherEcho(IWeatherController controller, string text)
	{
		if (!string.IsNullOrWhiteSpace(text)) _weather[controller.Id] = Now;
	}

	internal void Tick()
	{
		var now = Now;
		if (!_cycles.Values.Any(cycle => now >= cycle.Next)) return;
		// Connected players are the only source of rooms. No world scan or send-to-zone expansion.
		var groups = world.Connections
			.Where(c => c.State == ConnectionState.Open &&
			            c.ControlPuppet is { Closing: false, IsSensitiveInput: false, Actor: { } actor } puppet &&
			            actor.CharacterController == puppet)
			.Select(c => c.ControlPuppet.Actor)
			.OfType<ICharacter>()
			.Where(Listener)
			.DistinctBy(ch => ch.Id)
			.ToLookup(ch => ch.Location.Zone.Id);

		foreach (var cycle in _cycles.Values)
		{
			if (now < cycle.Next) continue;
			cycle.Begin(now);
			var heard = false;
			foreach (var group in groups[cycle.Definition.Id].GroupBy(ch => ch.Location))
			{
				// Match the rooms which receive native weather announcements, including [Outside].
				if (group.Key.CurrentOverlay.OutdoorsType is (RoomOutdoorsType.Outdoors or
				        RoomOutdoorsType.IndoorsClimateExposed or RoomOutdoorsType.IndoorsWithWindows) &&
				    group.Key.WeatherController is { } weather && _weather.TryGetValue(weather.Id, out var last) &&
				    now - last < cycle.Definition.WeatherGap) continue;
				heard |= Offer(cycle, group.Key, group);
			}

			if (heard && !world.VariableRegister.SetValue(world.Zones.Get(cycle.Definition.Id),
				    AmbientEchoCatalogue.Register, new TextVariable(cycle.Save())))
				world.DebugMessage($"Could not save the ambient echo cycle for zone {cycle.Definition.Id}.");
		}
	}

	private static bool Listener(ICharacter ch) =>
		ch.IsPlayerCharacter && ch.SubContext is null && ch.Location?.Zone is not null &&
		ch.RoomLayer == RoomLayer.GroundLevel &&
		ch.State.IsConscious() && ch.State.IsAwake() && ch.State.IsNotInStatis() && ch.Combat is null &&
		ch.Location.GetOverlayFor(ch) == ch.Location.CurrentOverlay;

	private static AmbientSense Senses(ICharacter ch, IRoom room)
	{
		var senses = AmbientSense.Feel;
		if (ch.CanHear(room)) senses |= AmbientSense.Ear;
		if (ch.CanSee(room) && ch.IlluminationSightDifficulty(room) != Difficulty.Impossible)
			senses |= AmbientSense.Eye;
		return senses;
	}

	private static bool Offer(AmbientEchoCycle cycle, IRoom room, IEnumerable<ICharacter> occupants)
	{
		var definition = cycle.Definition;
		var overlay = room.CurrentOverlay;
		var area = room.Areas
			.Select(a => definition.Areas.GetValueOrDefault(a.Id))
			.OfType<AmbientArea>()
			.Where(a => a.Package == 0 || a.Package == overlay.Package.Id)
			.MinBy(a => a.Priority);
		if (area is null) return false;

		var listeners = occupants.Select(ch => (Actor: ch, Can: Senses(ch, room))).ToList();
		var available = listeners.Aggregate(AmbientSense.None, (senses, listener) => senses | listener.Can);
		var weather = room.CurrentWeather(null);
		var site = new AmbientSite(room.Id, overlay.Terrain.Id, overlay.OutdoorsType, room.CurrentTimeOfDay,
			room.CurrentSeason(null)?.Name, weather?.Id, weather?.ObscuresViewOfSky != true,
			weather?.Wind >= WindLevel.OccasionalBreeze, available);
		var line = cycle.Pick(area, site);
		if (line is null) return false;

		var heard = false;
		foreach (var (actor, senses) in listeners)
		{
			if ((senses & line.Sense) != 0) heard |= actor.OutputHandler.Send(line.Text);
		}
		if (heard) cycle.Remember(line);
		return heard;
	}
}
