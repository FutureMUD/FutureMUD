#nullable enable

using System.Globalization;
using System.Text.Json;
using MudSharp.Form.Material;
using MudSharp.Health;

namespace MudSharp.Construction;

public partial class Terrain
{
	private Dictionary<RoomLayer, string> _layerNames = new();
	public GroundHazard? GroundHazard { get; private set; }

	public string? LayerName(RoomLayer layer) =>
		_terrainLayers.Contains(layer) ? _layerNames.GetValueOrDefault(layer) : null;

	private void LoadSurfaceSettings(Models.Terrain terrain)
	{
		_layerNames = terrain.LayerNames is null ? new() :
			JsonSerializer.Deserialize<Dictionary<RoomLayer, string>>(terrain.LayerNames) ?? new();
		GroundHazard = terrain.GroundHazard is null ? null :
			JsonSerializer.Deserialize<GroundHazard>(terrain.GroundHazard);
		if (GroundHazard?.IsValid() == false ||
		    _layerNames.Any(x => !Enum.IsDefined(x.Key) || !ValidLabel(x.Value)))
		{
			throw new FormatException($"Invalid surface settings for terrain #{terrain.Id}.");
		}
	}

	internal static void SaveSurfaceSettings(ITerrain source, Models.Terrain terrain)
	{
		var names = source is Terrain concrete ? concrete._layerNames :
			source.TerrainLayers.Where(layer => source.LayerName(layer) is not null)
				.ToDictionary(layer => layer, layer => source.LayerName(layer)!);
		terrain.LayerNames = names.Count == 0 ? null : JsonSerializer.Serialize(names);
		terrain.GroundHazard = source.GroundHazard is null ? null : JsonSerializer.Serialize(source.GroundHazard);
	}

	private static bool ValidLabel(string? label) =>
		!string.IsNullOrWhiteSpace(label) && label.Length <= 80 &&
		label.All(c => char.IsLetterOrDigit(c) || " -'’,.".Contains(c));

	private void ShowSurfaceSettings(StringBuilder sb, ICharacter actor)
	{
		foreach (var (layer, phrase) in _layerNames.OrderBy(x => x.Key))
		{
			sb.AppendLine($"Layer {layer.DescribeEnum().ColourName()}: {phrase.ColourValue()}" +
			              (_terrainLayers.Contains(layer) ? "" : " (inactive)".ColourError()));
		}

		sb.AppendLine(GroundHazard is { } hazard
			? $"Ground hazard: {hazard.Type.DescribeEnum().ColourName()}, " +
			  $"{hazard.RestRate.ToString("G", actor).ColourValue()}/s at rest, " +
			  $"{hazard.MovingRate.ToString("G", actor).ColourValue()}/s moving"
			: "Ground hazard: none");
	}

	private bool BuildingCommandLayerName(ICharacter actor, StringStack command)
	{
		var argument = command.PopSpeech();
		var phrase = command.SafeRemainingArgument.Trim();
		if (!argument.TryParseEnum<RoomLayer>(out var layer) || !Enum.IsDefined(layer) ||
		    !_terrainLayers.Contains(layer) && !_layerNames.ContainsKey(layer))
		{
			actor.OutputHandler.Send($"Choose a layer from {_terrainLayers.Select(x => x.ToString().ColourName()).ListToString()}.");
			return false;
		}

		if (phrase.EqualTo("none"))
		{
			_layerNames.Remove(layer);
			actor.OutputHandler.Send($"The {layer.DescribeEnum().ColourName()} layer now uses its default wording.");
		}
		else
		{
			if (!ValidLabel(phrase) || !_terrainLayers.Contains(layer))
			{
				actor.OutputHandler.Send("Supply a plain label of up to 80 characters on an active layer, or use none to clear it.");
				return false;
			}

			_layerNames[layer] = phrase;
			actor.OutputHandler.Send($"The {layer.DescribeEnum().ColourName()} layer will display as {phrase.ColourValue()}.");
		}

		Changed = true;
		return true;
	}

	private bool BuildingCommandGroundHazard(ICharacter actor, StringStack command)
	{
		var argument = command.PopSpeech();
		GroundHazard? hazard = null;
		if (!argument.EqualTo("none") || !command.IsFinished)
		{
			if (!argument.TryParseEnum<DamageType>(out var type) ||
			    !double.TryParse(command.PopSpeech(), NumberStyles.Float, actor, out var rest) ||
			    !double.TryParse(command.PopSpeech(), NumberStyles.Float, actor, out var moving) ||
			    !command.IsFinished || !new GroundHazard(type, rest, moving).IsValid())
			{
				actor.OutputHandler.Send("Choose burning, freezing, slashing, piercing or chemical followed by rates at rest and moving (0 to 1,000,000 per second, at least one positive), or none.");
				return false;
			}

			hazard = new GroundHazard(type, rest, moving);
		}

		using var change = EnvironmentalExposureService.ChangingDefinitions(Gameworld);
		GroundHazard = hazard;
		Changed = true;
		actor.OutputHandler.Send(hazard is null ? "Ground contact damage cleared." :
			$"Ground contact now causes {hazard.Type.DescribeEnum().ColourName()} damage at " +
			$"{hazard.RestRate.ToString("G", actor).ColourValue()}/s at rest and {hazard.MovingRate.ToString("G", actor).ColourValue()}/s while moving.");
		return true;
	}
}
