#nullable enable

using System;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Climate;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace FutureMUDLibrary_Unit_Tests;

[TestClass]
public class WeatherForecastContractTests
{
	[TestMethod]
	public void HazardXml_OptionalPulses_PreserveStockShapeAndRoundTrip()
	{
		var legacy = WeatherHazardSettings.FromXml(new XElement("Hazards"));
		foreach (var name in new[] { "Impact", "Tremor", "Resonance", "Warning" })
			Assert.IsNull(legacy.ToXml().Element(name));
		var configured = legacy with
		{
			ImpactChance = 0.5, ImpactDamage = 7, ImpactType = DamageType.Piercing, ImpactStun = 1, ImpactPain = 6,
			ImpactEcho = "Ice & grit!", TremorChance = 1, TremorDifficulty = Difficulty.Hard, TremorEcho = "A rumble.",
			ResonanceChance = 0.1, ResonanceDifficulty = Difficulty.Easy, ResonanceTraitId = 17, ResonancePenalty = 4,
			ResonanceSeconds = 15, ResonanceIndoors = true, ResonanceAudible = false, ResonanceEcho = "A ringing.",
			ResonanceVolume = MudSharp.Form.Audio.AudioVolume.Faint, ResonanceFilterId = 44, ResonanceTextId = 45, ForecastWarning = "corrosive rain"
		};
		Assert.AreEqual(configured, WeatherHazardSettings.FromXml(XElement.Parse(configured.ToXml().ToString())));
	}

	[TestMethod]
	[DataRow("Impact", "damage", "-1")]
	[DataRow("Impact", "type", "Hypoxia")]
	[DataRow("Resonance", "volume", "Silent")]
	[DataRow("Impact", "chance", "NaN")]
	[DataRow("Tremor", "chance", "1.001")]
	[DataRow("Tremor", "difficulty", "42")]
	[DataRow("Resonance", "penalty", "5")]
	[DataRow("Resonance", "seconds", "0")]
	[DataRow("Resonance", "seconds", "3601")]
	[DataRow("Resonance", "filter", "-1")]
	public void HazardXml_InvalidPulseSettings_Reject(string group, string key, string value)
	{
		var xml = new XElement("Hazards", new XElement(group, new XAttribute(key, value)));
		Assert.ThrowsExactly<FormatException>(() => WeatherHazardSettings.FromXml(xml));
	}

	[TestMethod]
	public void WeatherRandom_SavedState_ReplaysRemainingSequence()
	{
		var random = new WeatherRandom(12345);
		for (var i = 0; i < 77; i++) random.NextDouble();
		var restored = new WeatherRandom(random.State);
		CollectionAssert.AreEqual(Enumerable.Range(0, 100).Select(_ => random.NextDouble()).ToArray(),
			Enumerable.Range(0, 100).Select(_ => restored.NextDouble()).ToArray());
	}

	[TestMethod]
	public void HazardXml_MissingDefinition_IsHarmlessAndConfiguredDefinitionRoundtrips()
	{
		var legacy = WeatherHazardSettings.FromXml(null);
		Assert.AreEqual(0, legacy.LightningChance);
		Assert.AreEqual(0L, legacy.AtmosphereGasId);
		var configured = legacy with { LightningChance = 0.02, AtmosphericLightningChance = 0.4, Damage = 125,
			AtmosphereGasId = 19, GroundDamageFactor = 0, ForecastDescription = "a choking dust storm", ThunderDistance = 4 };
		configured = configured with { ResidueMaterialId = 12, ResiduePerMinute = 0.1, ResidueMaximum = 5 };
		Assert.AreEqual(configured, WeatherHazardSettings.FromXml(configured.ToXml()));
	}

	[TestMethod]
	[DataRow("Lightning", "1.01")]
	[DataRow("AtmosphericLightning", "-1")]
	[DataRow("GroundDamageFactor", "2")]
	[DataRow("ThunderDistance", "101")]
	[DataRow("Damage", "NaN")]
	[DataRow("Atmosphere", "-1")]
	public void HazardXml_InvalidValues_AreRejected(string field, string value)
	{
		Assert.ThrowsExactly<FormatException>(() => WeatherHazardSettings.FromXml(new XElement("Hazards", new XElement(field, value))));
	}
}
