#nullable enable

using System;
using System.Xml.Linq;
using MudSharp.Form.Audio;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Climate;

/// <summary>Optional, combinable hazards. Defaults leave legacy weather harmless.</summary>
public sealed record WeatherHazardSettings
{
	public string ForecastDescription { get; init; } = "";
	public string ForecastWarning { get; init; } = "";
	public double ImpactChance { get; init; }
	public DamageType ImpactType { get; init; } = DamageType.Crushing;
	public double ImpactDamage { get; init; }
	public double ImpactPain { get; init; }
	public double ImpactStun { get; init; }
	public string ImpactEcho { get; init; } = "Falling debris strikes you!";
	public double TremorChance { get; init; }
	public Difficulty TremorDifficulty { get; init; } = Difficulty.Normal;
	public string TremorEcho { get; init; } = "The ground shakes beneath you.";
	public double ResonanceChance { get; init; }
	public Difficulty ResonanceDifficulty { get; init; } = Difficulty.Normal;
	public double ResonancePenalty { get; init; }
	public double ResonanceSeconds { get; init; } = 30;
	public bool ResonanceAudible { get; init; } = true;
	public AudioVolume ResonanceVolume { get; init; } = AudioVolume.Loud;
	public bool ResonanceIndoors { get; init; }
	public long ResonanceFilterId { get; init; }
	public long ResonanceTraitId { get; init; }
	public long ResonanceTextId { get; init; }
	public string ResonanceEcho { get; init; } = "A disorienting vibration washes over you.";
	public long AtmosphereGasId { get; init; }
	public long ResidueMaterialId { get; init; }
	/// <summary>Residue weight in the engine's base mass unit per exposed recipient per game-minute tick.</summary>
	public double ResiduePerMinute { get; init; }
	public double ResidueMaximum { get; init; }
	public double LightningChance { get; init; }
	public double AtmosphericLightningChance { get; init; }
	public double Damage { get; init; } = 100;
	public double Pain { get; init; } = 100;
	public double Stun { get; init; } = 100;
	public double GroundWeight { get; init; } = 90;
	public double CharacterWeight { get; init; } = 5;
	public double ItemWeight { get; init; } = 5;
	public double GroundDamageFactor { get; init; } = 0.2;
	public string Flash { get; init; } = "A brilliant flash of lightning splits the sky!";
	public string Thunder { get; init; } = "A tremendous crack of thunder shakes the air.";
	public double ThunderDistance { get; init; } = 10;

	public XElement ToXml() => new("Hazards",
		// Omit unset extensions so existing stock weather ownership signatures remain stable.
		string.IsNullOrEmpty(ForecastWarning) ? null : new XElement("Warning", ForecastWarning),
		ImpactChance == 0 && ImpactType == DamageType.Crushing && ImpactDamage == 0 && ImpactPain == 0 &&
		ImpactStun == 0 && ImpactEcho == Defaults.ImpactEcho ? null :
			new XElement("Impact", new XAttribute("chance", ImpactChance), new XAttribute("type", ImpactType),
				new XAttribute("damage", ImpactDamage), new XAttribute("pain", ImpactPain), new XAttribute("stun", ImpactStun), ImpactEcho),
		TremorChance == 0 && TremorDifficulty == Difficulty.Normal && TremorEcho == Defaults.TremorEcho ? null :
			new XElement("Tremor", new XAttribute("chance", TremorChance), new XAttribute("difficulty", TremorDifficulty), TremorEcho),
		ResonanceChance == 0 && ResonanceDifficulty == Difficulty.Normal && ResonancePenalty == 0 &&
		ResonanceSeconds == Defaults.ResonanceSeconds && ResonanceAudible && !ResonanceIndoors && ResonanceVolume == Defaults.ResonanceVolume &&
		ResonanceFilterId == 0 && ResonanceTraitId == 0 && ResonanceTextId == 0 && ResonanceEcho == Defaults.ResonanceEcho ? null :
			new XElement("Resonance", new XAttribute("chance", ResonanceChance), new XAttribute("difficulty", ResonanceDifficulty),
				new XAttribute("penalty", ResonancePenalty), new XAttribute("seconds", ResonanceSeconds),
				new XAttribute("audible", ResonanceAudible), new XAttribute("indoors", ResonanceIndoors),
				new XAttribute("volume", ResonanceVolume),
				new XAttribute("trait", ResonanceTraitId), new XAttribute("filter", ResonanceFilterId), new XAttribute("text", ResonanceTextId), ResonanceEcho),
		new XElement("Forecast", ForecastDescription), new XElement("Atmosphere", AtmosphereGasId),
		new XElement("ResidueMaterial", ResidueMaterialId), new XElement("ResiduePerMinute", ResiduePerMinute), new XElement("ResidueMaximum", ResidueMaximum),
		new XElement("Lightning", LightningChance), new XElement("AtmosphericLightning", AtmosphericLightningChance),
		new XElement("Damage", Damage), new XElement("Pain", Pain), new XElement("Stun", Stun),
		new XElement("GroundWeight", GroundWeight), new XElement("CharacterWeight", CharacterWeight), new XElement("ItemWeight", ItemWeight),
		new XElement("GroundDamageFactor", GroundDamageFactor), new XElement("Flash", Flash), new XElement("Thunder", Thunder),
		new XElement("ThunderDistance", ThunderDistance));

	private static readonly WeatherHazardSettings Defaults = new();

	public static WeatherHazardSettings FromXml(XElement? element)
	{
		if (element is null) return new();
		var impact = element.Element("Impact");
		var tremor = element.Element("Tremor");
		var resonance = element.Element("Resonance");
		static double Amount(XElement? group, string name, double max = double.MaxValue, double fallback = 0)
		{
			var value = (double?)group?.Attribute(name) ?? fallback;
			if (!double.IsFinite(value) || value < 0 || value > max)
				throw new FormatException($"Invalid weather {group?.Name} {name}.");
			return value;
		}

		static T Choice<T>(XAttribute? attribute, T fallback) where T : struct, Enum
		{
			if (attribute is null) return fallback;
			if (!Enum.TryParse<T>(attribute.Value, out var value) || !Enum.IsDefined(value))
				throw new FormatException($"Invalid weather {attribute.Name}.");
			return value;
		}

		var seconds = Amount(resonance, "seconds", 3600, Defaults.ResonanceSeconds);
		var filter = (long?)resonance?.Attribute("filter") ?? 0;
		var text = (long?)resonance?.Attribute("text") ?? 0;
		var trait = (long?)resonance?.Attribute("trait") ?? 0;
		var penalty = Amount(resonance, "penalty");
		var impactType = Choice(impact?.Attribute("type"), Defaults.ImpactType);
		if (impactType is not (DamageType.Crushing or DamageType.Slashing or DamageType.Piercing or DamageType.Shrapnel or DamageType.Chopping))
			throw new FormatException("Use crushing, slashing, piercing, shrapnel or chopping for falling solids.");
		var volume = Choice(resonance?.Attribute("volume"), Defaults.ResonanceVolume);
		if (volume == AudioVolume.Silent) throw new FormatException("Choose a non-silent volume or set audible to no.");
		if (trait < 0 || penalty > 0 && trait == 0) throw new FormatException("Set a resonance resistance trait before enabling a penalty.");
		if (seconds < 1 || filter < 0 || text < 0) throw new FormatException("Invalid resonance duration or prog ID.");
		var atmosphere = (long?)element.Element("Atmosphere") ?? 0;
		if (atmosphere < 0) throw new FormatException("Invalid weather atmosphere gas ID.");
		var residue = (long?)element.Element("ResidueMaterial") ?? 0;
		if (residue < 0) throw new FormatException("Invalid weather residue material ID.");
		double Number(string name, double fallback, double max = double.MaxValue)
		{
			var value = (double?)element.Element(name) ?? fallback;
			if (!double.IsFinite(value) || value < 0 || value > max) throw new FormatException($"Invalid weather hazard {name}.");
			return value;
		}
		return new()
		{
			ForecastWarning = (string?)element.Element("Warning") ?? "",
			ImpactChance = Amount(impact, "chance", 1), ImpactType = impactType,
			ImpactDamage = Amount(impact, "damage"), ImpactPain = Amount(impact, "pain"), ImpactStun = Amount(impact, "stun"),
			ImpactEcho = impact?.Value ?? Defaults.ImpactEcho,
			TremorChance = Amount(tremor, "chance", 1), TremorDifficulty = Choice(tremor?.Attribute("difficulty"), Difficulty.Normal),
			TremorEcho = tremor?.Value ?? Defaults.TremorEcho,
			ResonanceChance = Amount(resonance, "chance", 1), ResonanceDifficulty = Choice(resonance?.Attribute("difficulty"), Difficulty.Normal),
			ResonancePenalty = penalty, ResonanceTraitId = trait, ResonanceSeconds = seconds,
			ResonanceAudible = (bool?)resonance?.Attribute("audible") ?? true, ResonanceIndoors = (bool?)resonance?.Attribute("indoors") ?? false,
			ResonanceVolume = volume, ResonanceFilterId = filter, ResonanceTextId = text, ResonanceEcho = resonance?.Value ?? Defaults.ResonanceEcho,
			ForecastDescription = (string?)element.Element("Forecast") ?? "", AtmosphereGasId = atmosphere,
			ResidueMaterialId = residue, ResiduePerMinute = Number("ResiduePerMinute", 0), ResidueMaximum = Number("ResidueMaximum", 0),
			LightningChance = Number("Lightning", 0, 1), AtmosphericLightningChance = Number("AtmosphericLightning", 0, 1),
			Damage = Number("Damage", 100), Pain = Number("Pain", 100), Stun = Number("Stun", 100),
			GroundWeight = Number("GroundWeight", 90), CharacterWeight = Number("CharacterWeight", 5), ItemWeight = Number("ItemWeight", 5),
			GroundDamageFactor = Number("GroundDamageFactor", 0.2, 1), ThunderDistance = Number("ThunderDistance", 10, 100),
			Flash = (string?)element.Element("Flash") ?? "A brilliant flash of lightning splits the sky!",
			Thunder = (string?)element.Element("Thunder") ?? "A tremendous crack of thunder shakes the air."
		};
	}
}
