#nullable enable

using System;
using System.Linq;
using System.Xml.Linq;
using MudSharp.Health;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder
{
	// These stock components are installed on demand for the items that use them.
	private static bool IsHistoricalComponent(string name) =>
		SupportLocations(name).Length > 0 || name is "Container_PreIndustrial_OpenBasket" or "PreIndustrial_Censer" or "PreIndustrial_Warmer" or "PreIndustrial_Brazier"
			or "Dice_Pair_d6" or "Dressing_Bandage_Tend" or "Dressing_Bandage_Clean";

	private void EnsureHistoricalComponent(string name)
	{
		if (SupportLocations(name) is { Length: > 0 } locations)
		{
			EnsureMedicalSupport(name, locations);
			return;
		}

		switch (name)
		{
			case "Dressing_Bandage_Tend":
			case "Dressing_Bandage_Clean":
				if (!IsManifestAggregateRegistered("component", name))
				{
					var definition = new XElement("Definition",
						new XElement("MaximumUses", 1),
						new XElement("Refillable", false),
						new XElement("DifficultyStages", 1),
						new XElement("TreatmentType", (int)TreatmentType.Trauma),
						new XElement("TreatmentType", (int)(name == "Dressing_Bandage_Tend" ? TreatmentType.Tend : TreatmentType.Clean)));
					UpsertPreIndustrialComponent(name, "A single dressing shared between two treatment options.",
						"Treatment", definition.ToString(SaveOptions.DisableFormatting));
				}
				break;
			case "Dice_Pair_d6":
				if (!IsManifestAggregateRegistered("component", name))
				{
					var faces = Enumerable.Range(1, 6);
					var definition = new XElement("Definition", new XAttribute("DicePerItem", 2),
						new XElement("Faces", faces.Select(i => new XElement("Face", i))),
						new XElement("Weights", faces.Select(i => new XElement("Weight",
							new XElement("Face", i - 1), new XElement("Probability", 1)))));
					UpsertPreIndustrialComponent(name, "A pair of independently rolled six-sided dice.", "Dice",
						definition.ToString(SaveOptions.DisableFormatting));
				}
				break;
			case "Container_PreIndustrial_OpenBasket":
				if (!IsManifestAggregateRegistered("component", name))
				{
					UpsertPreIndustrialComponent(name, "An open basket or small hamper.", "Container",
						"""<Definition Weight="12000" MaxSize="5" Preposition="in" Closable="false" Transparent="true" />""");
				}
				break;
			case "PreIndustrial_Censer":
				EnsureSolidFuelProfile(name, "A small incense burner.", "Functions / Household Items / Household Religious Items / Incense Fuel",
					60, 40, 0.0, 1.5, 0.5, 0.1, 0.0, 0.0,
					"A fragrant thread of smoke rises from the bowl.", "The bowl is cold.",
					"@ begin|begins to give off a thin curl of smoke.", "The last wisp of smoke fades from @.");
				break;
			case "PreIndustrial_Warmer":
				EnsureSolidFuelProfile(name, "A portable pan for hot coals.", "Functions / Material Functions / Primary Production / Primary Production Fuel",
					500, 4, 0.2, 5.0, 2.0, 0.5, 0.0, 0.0,
					"Heat radiates from a few glowing coals.", "The pan is cool to the touch.",
					"A deep red glow spreads across the coals in @.", "The glow fades from @.");
				break;
			case "PreIndustrial_Brazier":
				EnsureSolidFuelProfile(name, "A brazier for solid fuel.", "Functions / Material Functions / Primary Production / Primary Production Fuel",
					4000, 2.5, 3.0, 12.0, 8.0, 4.5, 2.0, 0.8,
					"A bed of glowing coals gives off a steady heat.", "The fire bowl is cold.",
					"The coals in @ begin to glow.", "The last coals in @ go dark.");
				break;
		}
	}

	private void EnsureSolidFuelProfile(string name, string description, string fuelPath, int grams, double secondsPerGram,
		double ambient, double intimate, double immediate, double proximate, double distant, double veryDistant,
		string active, string inactive, string light, string extinguish)
	{
		if (IsManifestAggregateRegistered("component", name)) return;
		if (!_tagsByFullPath.TryGetValue(fuelPath, out var fuel) && !_manifestCaptureOnly)
		{
			throw new InvalidOperationException($"Install Database Seeder's core tags before Items. Missing {fuelPath} for {name}.");
		}

		var definition = new XElement("Definition",
			new XElement("AmbientHeat", ambient),
			new XElement("IntimateHeat", intimate),
			new XElement("ImmediateHeat", immediate),
			new XElement("ProximateHeat", proximate),
			new XElement("DistantHeat", distant),
			new XElement("VeryDistantHeat", veryDistant),
			new XElement("ActiveDescriptionAddendum", new XCData(active)),
			new XElement("InactiveDescriptionAddendum", new XCData(inactive)),
			new XElement("SwitchOnEmote", new XCData(light)),
			new XElement("SwitchOffEmote", new XCData(extinguish)),
			new XElement("FuelTag", fuel?.Id ?? 0),
			new XElement("MaximumFuelWeight", grams),
			new XElement("SecondsPerUnitWeight", secondsPerGram));
		UpsertPreIndustrialComponent(name, description, "SolidFuelHeaterCooler", definition.ToString());
	}
}
