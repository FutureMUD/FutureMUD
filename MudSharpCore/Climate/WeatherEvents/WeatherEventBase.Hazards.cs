#nullable enable

using System.Globalization;
using MudSharp.Form.Audio;
using MudSharp.Form.Material;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Climate.WeatherEvents;

public abstract partial class WeatherEventBase
{
	internal const string AdditionalHazardHelp = @"#3warning <text|none>#0 - extra hazard in any forecast period containing this event
	#3impact chance <0-1>#0 - chance per exposed character or loose item per game minute
	#3impact damage <type> <damage> <pain> <stun>#0 - set physical impact type and amounts
	#3tremor chance <0-1>#0 - chance of a regional tremor per game minute
	#3tremor difficulty <difficulty>#0 - balance difficulty (automatic for echo only)
	#3resonance chance <0-1>#0 - chance of a regional pulse per game minute
	#3resonance audible|indoors <yes|no>#0 - require hearing or reach protected interiors
	#3resonance volume <volume>#0 - volume for native listening checks, e.g. quiet or loud
	#3resonance trait <trait|none>#0 - resistance trait for a penalty
	#3resonance difficulty <difficulty>#0 - resistance difficulty
	#3resonance penalty <amount> <seconds>#0 - non-stacking activity penalty for 1-3600 real seconds
	#3resonance filter|text <prog|none>#0 - character prog returning boolean eligibility or personal text
	#3impact|tremor|resonance echo <text>#0 - set the personal message";

	protected string HazardShow(ICharacter actor) => $"Forecast: {Hazards.ForecastDescription.ColourValue()}\n" +
		$"Forecast warning: {Hazards.ForecastWarning.ColourValue()}\n" +
		$"Impact per target: {Hazards.ImpactChance.ToString("P4", actor)}, {Hazards.ImpactType.DescribeEnum().ColourName()} damage/pain/stun: {Hazards.ImpactDamage.ToStringN2(actor)}/{Hazards.ImpactPain.ToStringN2(actor)}/{Hazards.ImpactStun.ToStringN2(actor)}\n" +
		$"Impact: {Hazards.ImpactEcho}\n" +
		$"Tremor: {Hazards.TremorChance.ToString("P4", actor)}, {Hazards.TremorDifficulty.DescribeEnum().ColourName()} — {Hazards.TremorEcho}\n" +
		$"Resonance: {Hazards.ResonanceChance.ToString("P4", actor)}, requires hearing: {Hazards.ResonanceAudible.ToColouredString()}, volume: {Hazards.ResonanceVolume.DescribeEnum().ColourName()}, indoors: {Hazards.ResonanceIndoors.ToColouredString()} — {Hazards.ResonanceEcho}\n" +
		$"Resistance: {(Gameworld.Traits.Get(Hazards.ResonanceTraitId)?.Name ?? "None").ColourName()}, {Hazards.ResonanceDifficulty.DescribeEnum().ColourName()}, penalty {Hazards.ResonancePenalty.ToStringN2(actor)} for {TimeSpan.FromSeconds(Hazards.ResonanceSeconds).Describe(actor)}\n" +
		$"Resonance filter/text prog IDs (0 = none): {Hazards.ResonanceFilterId.ToStringN0(actor)}/{Hazards.ResonanceTextId.ToStringN0(actor)}\n" +
		$"Atmosphere: {(Gameworld.Gases.Get(Hazards.AtmosphereGasId)?.Name ?? "Unchanged").ColourValue()}\n" +
		$"Residue: {(Gameworld.Materials.Get(Hazards.ResidueMaterialId)?.Name ?? "None").ColourValue()}; per minute/maximum: {Gameworld.UnitManager.Describe(Hazards.ResiduePerMinute, Framework.Units.UnitType.Mass, actor)}/{Gameworld.UnitManager.Describe(Hazards.ResidueMaximum, Framework.Units.UnitType.Mass, actor)}\n" +
		$"Lightning per minute: {Hazards.LightningChance.ToString("P4", actor)}; atmospheric: {Hazards.AtmosphericLightningChance.ToString("P2", actor)}\n" +
		$"Lightning damage/pain/stun: {Hazards.Damage.ToStringN2(actor)}/{Hazards.Pain.ToStringN2(actor)}/{Hazards.Stun.ToStringN2(actor)}; ground factor: {Hazards.GroundDamageFactor.ToString("P0", actor)}\n" +
		$"Target weights (ground/character/item): {Hazards.GroundWeight}/{Hazards.CharacterWeight}/{Hazards.ItemWeight}; thunder distance: {Hazards.ThunderDistance}\n" +
		$"Flash: {Hazards.Flash}\nThunder: {Hazards.Thunder}";

	private bool BuildingCommandHazard(ICharacter actor, StringStack command, string option)
	{
		var candidate = Hazards;
		if (option == "forecast") candidate = candidate with { ForecastDescription = command.SafeRemainingArgument };
		else if (option is "warning" or "impact" or "tremor" or "resonance")
		{
			var updated = EditAdditionalHazard(actor, command, option);
			if (updated is null)
			{
				actor.OutputHandler.Send(AdditionalHazardHelp.SubstituteANSIColour());
				return false;
			}

			candidate = updated;
		}
		else if (option == "residue")
		{
			var name = command.PopSpeech();
			if (name.EqualTo("none")) candidate = candidate with { ResidueMaterialId = 0, ResiduePerMinute = 0, ResidueMaximum = 0 };
			else
			{
				var material = Gameworld.Materials.GetByIdOrName(name);
				if (material is null || !Gameworld.UnitManager.TryGetBaseUnits(command.PopSpeech(), Framework.Units.UnitType.Mass, actor, out var amount) ||
					!Gameworld.UnitManager.TryGetBaseUnits(command.SafeRemainingArgument, Framework.Units.UnitType.Mass, actor, out var maximum) ||
					!double.IsFinite(amount) || !double.IsFinite(maximum) || amount <= 0 || maximum <= 0)
				{ actor.OutputHandler.Send("Use residue <material> <mass-per-minute> <maximum-mass>, e.g. residue dust 0.1g 5g; or residue none."); return false; }
				candidate = candidate with { ResidueMaterialId = material.Id, ResiduePerMinute = amount, ResidueMaximum = maximum };
			}
		}
		else if (option == "atmosphere")
		{
			var argument = command.SafeRemainingArgument;
			var gas = Gameworld.Gases.GetByIdOrName(argument);
			if (gas is null && !argument.EqualTo("none")) { actor.OutputHandler.Send("Specify a gas or 'none'."); return false; }
			candidate = candidate with { AtmosphereGasId = gas?.Id ?? 0 };
		}
		else
		{
			var setting = command.PopForSwitch();
			if (setting is "flash" or "thunder") candidate = setting == "flash" ? candidate with { Flash = command.SafeRemainingArgument } : candidate with { Thunder = command.SafeRemainingArgument };
			else
			{
				var count = setting is "damage" or "targets" ? 3 : 1;
				var values = new double[count];
				for (var i = 0; i < count; i++)
					if (!double.TryParse(command.PopSpeech(), NumberStyles.Float, actor, out values[i]) || !double.IsFinite(values[i]) || values[i] < 0)
					{ actor.OutputHandler.Send("Supply finite, non-negative numbers."); return false; }
				candidate = setting switch
				{
					"chance" => candidate with { LightningChance = values[0] },
					"atmospheric" => candidate with { AtmosphericLightningChance = values[0] },
					"damage" => candidate with { Damage = values[0], Pain = values[1], Stun = values[2] },
					"targets" => candidate with { GroundWeight = values[0], CharacterWeight = values[1], ItemWeight = values[2] },
					"ground" => candidate with { GroundDamageFactor = values[0] },
					"distance" => candidate with { ThunderDistance = values[0] },
					_ => candidate
				};
				if (setting is not ("chance" or "atmospheric" or "damage" or "targets" or "ground" or "distance"))
				{ actor.OutputHandler.Send("Use lightning chance|atmospheric|damage|targets|ground|distance|flash|thunder."); return false; }
			}
		}
		try { candidate = WeatherHazardSettings.FromXml(candidate.ToXml()); }
		catch (FormatException ex) { actor.OutputHandler.Send(ex.Message); return false; }
		using var change = EnvironmentalExposureService.ChangingDefinitions(Gameworld);
		Hazards = candidate;
		Changed = true;
		WeatherForecastInvalidation.Invalidate(Gameworld, this);
		actor.OutputHandler.Send("Weather hazard settings updated.");
		return true;
	}

	private WeatherHazardSettings? EditAdditionalHazard(ICharacter actor, StringStack command, string option)
	{
		var setting = option == "warning" ? "warning" : command.PopForSwitch();
		var value = command.SafeRemainingArgument;
		if (string.IsNullOrWhiteSpace(value)) return null;
		bool Number(out double result) => double.TryParse(command.PopSpeech(), NumberStyles.Float, actor, out result) &&
			double.IsFinite(result) && result >= 0;
		switch (setting)
		{
			case "warning" when option == "warning":
				return Hazards with { ForecastWarning = value.EqualTo("none") ? "" : value };
			case "chance" when Number(out var chance) && command.IsFinished:
				return option switch
				{
					"impact" => Hazards with { ImpactChance = chance },
					"tremor" => Hazards with { TremorChance = chance },
					_ => Hazards with { ResonanceChance = chance }
				};
			case "echo":
				return option switch
				{
					"impact" => Hazards with { ImpactEcho = value },
					"tremor" => Hazards with { TremorEcho = value },
					_ => Hazards with { ResonanceEcho = value }
				};
			case "damage" when option == "impact":
				if (!command.PopSpeech().TryParseEnum<DamageType>(out var type) ||
					!Number(out var damage) || !Number(out var pain) || !Number(out var stun) || !command.IsFinished) return null;
				return Hazards with { ImpactType = type, ImpactDamage = damage, ImpactPain = pain, ImpactStun = stun };
			case "difficulty" when option != "impact" && value.TryParseEnum<Difficulty>(out var difficulty):
				return option == "tremor" ? Hazards with { TremorDifficulty = difficulty } : Hazards with { ResonanceDifficulty = difficulty };
			case "penalty" when option == "resonance" && Number(out var penalty) && Number(out var seconds) && command.IsFinished:
				return Hazards with { ResonancePenalty = penalty, ResonanceSeconds = seconds };
			case "trait" when option == "resonance":
				if (value.EqualTo("none")) return Hazards with { ResonanceTraitId = 0, ResonancePenalty = 0 };
				var trait = Gameworld.Traits.GetByIdOrName(value);
				return trait is null ? null : Hazards with { ResonanceTraitId = trait.Id };
			case "volume" when option == "resonance" && value.TryParseEnum<AudioVolume>(out var volume):
				return Hazards with { ResonanceVolume = volume };
			case "audible" or "indoors" when option == "resonance":
				if (!value.EqualTo("yes") && !value.EqualTo("no")) return null;
				return setting == "audible" ? Hazards with { ResonanceAudible = value.EqualTo("yes") } :
					Hazards with { ResonanceIndoors = value.EqualTo("yes") };
			case "filter" or "text" when option == "resonance":
				long id = 0;
				if (!value.EqualTo("none"))
				{
					var prog = new ProgLookupFromBuilderInput(actor, value,
						setting == "filter" ? ProgVariableTypes.Boolean : ProgVariableTypes.Text, [ProgVariableTypes.Character]).LookupProg();
					if (prog is null) return null;
					id = prog.Id;
				}
				return setting == "filter" ? Hazards with { ResonanceFilterId = id } : Hazards with { ResonanceTextId = id };
			default:
				return null;
		}
	}
}
