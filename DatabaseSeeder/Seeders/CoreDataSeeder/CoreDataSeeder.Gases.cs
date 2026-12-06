#nullable enable

using MudSharp.Database;
using MudSharp.GameItems;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DatabaseSeeder.Seeders;

public partial class CoreDataSeeder
{
	private sealed record StockGasDefinition(
		string Name,
		string Description,
		double Density,
		double BoilingPoint,
		string DisplayColour,
		string SmellText,
		string VagueSmellText,
		double SmellIntensity,
		double OxidationFactor,
		string? CountAsName,
		ItemQuality? CountAsQuality,
		bool Organic,
		IReadOnlyCollection<string> Tags)
	{
		public double ThermalConductivity { get; init; } = 0.0257;
		public double ElectricalConductivity { get; init; } = 0.000005;
		public double SpecificHeatCapacity { get; init; } = 1005;
		public double Viscosity { get; init; } = 15.0;
	}

	private static readonly (string Name, string? Parent)[] StockGasTagDefinitions =
	[
		("Gases", "Materials"),
		("Breathable Atmospheres", "Gases"),
		("Industrial Gases", "Gases"),
		("Elemental Gases", "Gases"),
		("Fuel Gases", "Industrial Gases"),
		("Medical Gases", "Industrial Gases"),
		("Noble Gases", "Elemental Gases"),
		("Refrigerant Gases", "Industrial Gases")
	];

	private static readonly IReadOnlyCollection<StockGasDefinition> StockGasDefinitions = BuildStockGasDefinitions();

	internal static IReadOnlyCollection<string> StockGasNamesForTesting =>
		StockGasDefinitions
			.Select(x => x.Name)
			.ToArray();

	internal static IReadOnlyCollection<string> StockBreathableAtmosphereGasNamesForTesting =>
		StockGasDefinitions
			.Where(x => x.Tags.Contains("Breathable Atmospheres", StringComparer.OrdinalIgnoreCase))
			.Select(x => x.Name)
			.ToArray();

	internal static IReadOnlyCollection<string> StockEconomicGasNamesForTesting =>
		StockGasDefinitions
			.Where(x => !x.Tags.Contains("Breathable Atmospheres", StringComparer.OrdinalIgnoreCase))
			.Select(x => x.Name)
			.ToArray();

	private static IReadOnlyCollection<StockGasDefinition> BuildStockGasDefinitions()
	{
		static StockGasDefinition Gas(
			string name,
			string description,
			double density,
			double boilingPoint,
			string colour = "cyan",
			string smell = "It has no smell",
			string? vagueSmell = null,
			double smellIntensity = 0.0,
			double oxidationFactor = 0.0,
			string? countAs = null,
			ItemQuality? countAsQuality = null,
			bool organic = false,
			params string[] tags)
		{
			return new StockGasDefinition(
				name,
				description,
				density,
				boilingPoint,
				colour,
				smell,
				vagueSmell ?? smell,
				smellIntensity,
				oxidationFactor,
				countAs,
				countAsQuality,
				organic,
				tags);
		}

		static StockGasDefinition Breathable(
			string name,
			string description,
			ItemQuality? countAsQuality,
			double density = 1.205,
			double oxidationFactor = 1.0,
			string smell = "It has no smell",
			string? vagueSmell = null,
			double smellIntensity = 0.0)
		{
			return Gas(
				name,
				description,
				density,
				-200.0,
				"blue",
				smell,
				vagueSmell,
				smellIntensity,
				oxidationFactor,
				name.Equals("breathable atmosphere", StringComparison.OrdinalIgnoreCase) ? null : "breathable atmosphere",
				countAsQuality,
				tags: ["Breathable Atmospheres"]);
		}

		return
		[
			Breathable("breathable atmosphere", "breathable air", null),
			Breathable("fresh breathable atmosphere", "clean, fresh breathable air", ItemQuality.Legendary,
				smell: "It smells clean and fresh", vagueSmell: "It smells fresh", smellIntensity: 0.5),
			Breathable("filtered breathable atmosphere", "filtered breathable air", ItemQuality.Legendary),
			Breathable("pressurized breathable atmosphere", "pressurized breathable air", ItemQuality.Legendary,
				density: 1.5),
			Breathable("humid breathable atmosphere", "humid breathable air", ItemQuality.Heroic,
				density: 1.195, smell: "It smells faintly damp", vagueSmell: "It smells damp", smellIntensity: 0.5),
			Breathable("hot humid breathable atmosphere", "hot, humid breathable air", ItemQuality.Excellent,
				density: 1.12, smell: "It smells warm and damp", vagueSmell: "It smells damp", smellIntensity: 0.7),
			Breathable("cold dry breathable atmosphere", "cold, dry breathable air", ItemQuality.Excellent,
				density: 1.35),
			Breathable("stale breathable atmosphere", "stale breathable air", ItemQuality.Great,
				smell: "It smells stale", vagueSmell: "It smells stale", smellIntensity: 1.5),
			Breathable("polluted breathable atmosphere", "polluted but breathable air", ItemQuality.Good,
				smell: "It smells dirty and chemical", vagueSmell: "It smells polluted", smellIntensity: 2.5),
			Breathable("smoke-tainted breathable atmosphere", "smoke-tainted breathable air", ItemQuality.Substandard,
				smell: "It smells of smoke", vagueSmell: "It smells smoky", smellIntensity: 3.0),
			Breathable("sulfurous breathable atmosphere", "sulfurous but breathable air", ItemQuality.Poor,
				smell: "It has a sharp sulfurous tang", vagueSmell: "It smells sulfurous", smellIntensity: 3.5),
			Breathable("high altitude breathable atmosphere", "thin high-altitude breathable air", ItemQuality.Great,
				density: 0.9),
			Breathable("thin breathable atmosphere", "thin breathable air", ItemQuality.Good,
				density: 0.65),
			Breathable("very thin breathable atmosphere", "very thin breathable air", ItemQuality.Standard,
				density: 0.4),
			Breathable("oxygen-enriched breathable atmosphere", "oxygen-enriched breathable air", ItemQuality.Legendary,
				density: 1.32, oxidationFactor: 1.4),
			Breathable("high-oxygen breathable atmosphere", "high-oxygen breathable air", ItemQuality.Legendary,
				density: 1.45, oxidationFactor: 2.0),

			Gas("hydrogen", "hydrogen gas", 0.0899, -252.9, "white", tags: ["Industrial Gases", "Elemental Gases", "Fuel Gases"]),
			Gas("helium", "helium gas", 0.1785, -268.9, "cyan", tags: ["Industrial Gases", "Elemental Gases", "Noble Gases"]) with { ThermalConductivity = 0.156, SpecificHeatCapacity = 5193, Viscosity = 120 },
			Gas("nitrogen", "nitrogen gas", 1.251, -195.8, "cyan", tags: ["Industrial Gases", "Elemental Gases"]) with { ThermalConductivity = 0.0259, SpecificHeatCapacity = 1040, Viscosity = 15.3 },
			Gas("oxygen", "oxygen gas", 1.429, -183.0, "blue", oxidationFactor: 4.76, tags: ["Industrial Gases", "Elemental Gases", "Medical Gases"]) with { ThermalConductivity = 0.0265, SpecificHeatCapacity = 918, Viscosity = 15.5 },
			Gas("fluorine", "fluorine gas", 1.696, -188.1, "yellow", smell: "It has a sharp chemical smell", vagueSmell: "It smells sharply chemical", smellIntensity: 4.0, oxidationFactor: 3.0, tags: ["Industrial Gases", "Elemental Gases"]),
			Gas("chlorine", "chlorine gas", 3.214, -34.0, "green", smell: "It has a sharp bleach-like smell", vagueSmell: "It smells like bleach", smellIntensity: 5.0, oxidationFactor: 0.8, tags: ["Industrial Gases", "Elemental Gases"]),
			Gas("neon", "neon gas", 0.9, -246.1, "magenta", tags: ["Industrial Gases", "Elemental Gases", "Noble Gases"]) with { ThermalConductivity = 0.049, SpecificHeatCapacity = 1030, Viscosity = 38 },
			Gas("argon", "argon gas", 1.784, -185.8, "cyan", tags: ["Industrial Gases", "Elemental Gases", "Noble Gases"]) with { ThermalConductivity = 0.0177, SpecificHeatCapacity = 520, Viscosity = 14 },
			Gas("krypton", "krypton gas", 3.749, -153.4, "cyan", tags: ["Industrial Gases", "Elemental Gases", "Noble Gases"]) with { ThermalConductivity = 0.0095, SpecificHeatCapacity = 248, Viscosity = 7.4 },
			Gas("xenon", "xenon gas", 5.894, -108.1, "cyan", tags: ["Industrial Gases", "Elemental Gases", "Noble Gases"]) with { ThermalConductivity = 0.0055, SpecificHeatCapacity = 158, Viscosity = 4.2 },
			Gas("ozone", "ozone gas", 2.144, -112.0, "blue", smell: "It has a sharp clean smell", vagueSmell: "It smells sharp and clean", smellIntensity: 2.0, oxidationFactor: 2.0, tags: ["Industrial Gases"]),

			Gas("carbon dioxide", "carbon dioxide gas", 1.977, -78.5, "white", tags: ["Industrial Gases"]) with { ThermalConductivity = 0.0168, SpecificHeatCapacity = 846, Viscosity = 8.3 },
			Gas("carbon monoxide", "carbon monoxide gas", 1.145, -191.5, "white", tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("methane", "methane gas", 0.657, -161.5, "yellow", organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("natural gas", "natural gas", 0.75, -161.5, "yellow", smell: "It has a faint sulfurous odorant smell", vagueSmell: "It smells faintly sulfurous", smellIntensity: 2.0, countAs: "methane", countAsQuality: ItemQuality.Good, organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("ethane", "ethane gas", 1.356, -88.6, "yellow", organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("propane", "propane gas", 1.882, -42.1, "yellow", smell: "It has a faint fuel odorant smell", vagueSmell: "It smells faintly of fuel", smellIntensity: 2.0, organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("butane", "butane gas", 2.489, -0.5, "yellow", smell: "It has a faint fuel odorant smell", vagueSmell: "It smells faintly of fuel", smellIntensity: 2.0, organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("isobutane", "isobutane gas", 2.51, -11.7, "yellow", countAs: "butane", countAsQuality: ItemQuality.Great, organic: true, tags: ["Industrial Gases", "Fuel Gases", "Refrigerant Gases"]),
			Gas("liquefied petroleum gas", "liquefied petroleum gas vapour", 2.1, -42.0, "yellow", smell: "It has a fuel odorant smell", vagueSmell: "It smells of fuel", smellIntensity: 2.5, countAs: "propane", countAsQuality: ItemQuality.Good, organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("acetylene", "acetylene gas", 1.097, -84.0, "yellow", smell: "It has a faint garlic-like smell", vagueSmell: "It smells faintly garlicky", smellIntensity: 2.0, organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("ethylene", "ethylene gas", 1.178, -103.7, "yellow", organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("propylene", "propylene gas", 1.81, -47.6, "yellow", organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("dimethyl ether", "dimethyl ether gas", 1.918, -24.8, "yellow", smell: "It has a faint ether-like smell", vagueSmell: "It smells faintly ether-like", smellIntensity: 1.5, organic: true, tags: ["Industrial Gases", "Fuel Gases", "Refrigerant Gases"]),

			Gas("ammonia", "ammonia gas", 0.769, -33.3, "green", smell: "It has a sharp ammonia smell", vagueSmell: "It smells sharply alkaline", smellIntensity: 5.0, tags: ["Industrial Gases"]),
			Gas("nitrous oxide", "nitrous oxide gas", 1.978, -88.5, "blue", oxidationFactor: 1.4, tags: ["Industrial Gases", "Medical Gases"]),
			Gas("benzoin fumigation smoke", "benzoin fumigation smoke", 1.7, 120.0, "white", smell: "It smells warmly resinous", vagueSmell: "It smells resinous", smellIntensity: 3.0, organic: true, tags: ["Industrial Gases", "Medical Gases"]),
			Gas("hartshorn vapour", "sharp hartshorn vapour", 0.8, -33.0, "white", smell: "It has a sharp ammoniacal smell", vagueSmell: "It smells sharply alkaline", smellIntensity: 5.0, tags: ["Industrial Gases", "Medical Gases"]),
			Gas("nitric oxide", "nitric oxide gas", 1.34, -151.8, "green", oxidationFactor: 0.5, tags: ["Industrial Gases"]),
			Gas("nitrogen dioxide", "nitrogen dioxide gas", 2.05, 21.2, "red", smell: "It has a sharp acrid smell", vagueSmell: "It smells acrid", smellIntensity: 4.0, oxidationFactor: 0.7, tags: ["Industrial Gases"]),
			Gas("sulfur dioxide", "sulfur dioxide gas", 2.927, -10.0, "green", smell: "It smells like burnt matches", vagueSmell: "It smells sharply sulfurous", smellIntensity: 4.0, tags: ["Industrial Gases"]),
			Gas("hydrogen sulfide", "hydrogen sulfide gas", 1.539, -60.3, "green", smell: "It smells like rotten eggs", vagueSmell: "It smells rotten", smellIntensity: 8.0, tags: ["Industrial Gases"]),
			Gas("hydrogen chloride", "hydrogen chloride gas", 1.49, -85.1, "green", smell: "It has a sharp acidic smell", vagueSmell: "It smells acidic", smellIntensity: 4.0, tags: ["Industrial Gases"]),
			Gas("hydrogen fluoride", "hydrogen fluoride gas", 0.922, 19.5, "green", smell: "It has a sharp acidic smell", vagueSmell: "It smells acidic", smellIntensity: 4.0, tags: ["Industrial Gases"]),
			Gas("hydrogen cyanide", "hydrogen cyanide gas", 0.687, 25.6, "green", smell: "It has a faint bitter almond smell", vagueSmell: "It smells faintly bitter", smellIntensity: 1.5, organic: true, tags: ["Industrial Gases"]),
			Gas("sulfur hexafluoride", "sulfur hexafluoride gas", 6.17, -63.8, "cyan", tags: ["Industrial Gases"]),
			Gas("silane", "silane gas", 1.44, -112.0, "yellow", organic: false, tags: ["Industrial Gases"]),
			Gas("phosphine", "phosphine gas", 1.53, -87.7, "green", smell: "It has a garlic-like smell", vagueSmell: "It smells garlicky", smellIntensity: 3.0, tags: ["Industrial Gases"]),
			Gas("chlorine dioxide", "chlorine dioxide gas", 3.09, 11.0, "green", smell: "It has a sharp chlorine smell", vagueSmell: "It smells like chlorine", smellIntensity: 5.0, oxidationFactor: 1.0, tags: ["Industrial Gases"]),
			Gas("phosgene", "phosgene gas", 4.25, 8.2, "green", smell: "It smells faintly of musty hay", vagueSmell: "It smells musty", smellIntensity: 2.0, organic: true, tags: ["Industrial Gases"]),

			Gas("steam", "water vapour", 0.598, 100.0, "white", tags: ["Industrial Gases"]),
			Gas("methyl chloride", "methyl chloride gas", 2.22, -24.2, "green", smell: "It has a faint sweet smell", vagueSmell: "It smells faintly sweet", smellIntensity: 1.5, organic: true, tags: ["Industrial Gases", "Refrigerant Gases"]),
			Gas("methyl bromide", "methyl bromide gas", 3.97, 3.6, "green", smell: "It has a faint sweet smell", vagueSmell: "It smells faintly sweet", smellIntensity: 1.5, organic: true, tags: ["Industrial Gases"]),
			Gas("refrigerant r-134a", "R-134a refrigerant gas", 4.25, -26.3, "cyan", organic: true, tags: ["Industrial Gases", "Refrigerant Gases"]),
			Gas("difluoromethane", "difluoromethane gas", 2.28, -51.7, "cyan", organic: true, tags: ["Industrial Gases", "Refrigerant Gases"]),
			Gas("chlorodifluoromethane", "chlorodifluoromethane gas", 3.66, -40.8, "cyan", organic: true, tags: ["Industrial Gases", "Refrigerant Gases"]),
			Gas("tetrafluoromethane", "tetrafluoromethane gas", 3.72, -128.0, "cyan", organic: true, tags: ["Industrial Gases", "Refrigerant Gases"]),
			Gas("vinyl chloride", "vinyl chloride gas", 2.67, -13.4, "yellow", smell: "It has a faint sweet smell", vagueSmell: "It smells faintly sweet", smellIntensity: 1.5, organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("formaldehyde", "formaldehyde gas", 0.815, -19.0, "green", smell: "It has a sharp resinous smell", vagueSmell: "It smells sharply resinous", smellIntensity: 4.0, organic: true, tags: ["Industrial Gases"]),
			Gas("landfill gas", "landfill gas", 1.0, -160.0, "yellow", smell: "It smells rotten and sulfurous", vagueSmell: "It smells rotten", smellIntensity: 5.0, countAs: "methane", countAsQuality: ItemQuality.Substandard, organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("biogas", "biogas", 1.1, -160.0, "yellow", smell: "It smells earthy and sulfurous", vagueSmell: "It smells earthy", smellIntensity: 3.0, countAs: "methane", countAsQuality: ItemQuality.Standard, organic: true, tags: ["Industrial Gases", "Fuel Gases"]),
			Gas("synthesis gas", "synthesis gas", 1.0, -190.0, "yellow", countAs: "hydrogen", countAsQuality: ItemQuality.Substandard, tags: ["Industrial Gases", "Fuel Gases"])
		];
	}

	internal static IReadOnlyDictionary<string, Gas> EnsureStockGases(FuturemudDatabaseContext context)
	{
		var tags = EnsureStockGasTags(context);
		var gases = context.Gases
			.AsEnumerable()
			.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);
		var nextGasId = context.Gases
			.Select(x => x.Id)
			.AsEnumerable()
			.DefaultIfEmpty(0L)
			.Max() + 1L;

		foreach (var definition in StockGasDefinitions)
		{
			if (!gases.TryGetValue(definition.Name, out var gas))
			{
				gas = new Gas
				{
					Id = definition.Name.Equals("breathable atmosphere", StringComparison.OrdinalIgnoreCase) &&
					     !context.Gases.Any(x => x.Id == 1L)
						? 1L
						: nextGasId++
				};
				if (gas.Id >= nextGasId)
				{
					nextGasId = gas.Id + 1L;
				}

				context.Gases.Add(gas);
				gases[definition.Name] = gas;
			}

			gas.Name = definition.Name;
			gas.Description = definition.Description;
			gas.Density = definition.Density;
			gas.ThermalConductivity = definition.ThermalConductivity;
			gas.ElectricalConductivity = definition.ElectricalConductivity;
			gas.Organic = definition.Organic;
			gas.SpecificHeatCapacity = definition.SpecificHeatCapacity;
			gas.BoilingPoint = definition.BoilingPoint;
			gas.DisplayColour = definition.DisplayColour;
			gas.Viscosity = definition.Viscosity;
			gas.SmellIntensity = definition.SmellIntensity;
			gas.SmellText = definition.SmellText;
			gas.VagueSmellText = definition.VagueSmellText;
			gas.OxidationFactor = definition.OxidationFactor;
			gas.DrugId = null;
			gas.DrugGramsPerUnitVolume = 0.0;
			gas.PrecipitateId = null;
			gas.CountsAsQuality = definition.CountAsQuality is null ? null : (int)definition.CountAsQuality.Value;
		}

		foreach (var definition in StockGasDefinitions.Where(x => !string.IsNullOrWhiteSpace(x.CountAsName)))
		{
			gases[definition.Name].CountAsId = gases[definition.CountAsName!].Id;
		}

		foreach (var definition in StockGasDefinitions.Where(x => string.IsNullOrWhiteSpace(x.CountAsName)))
		{
			gases[definition.Name].CountAsId = null;
		}

		context.SaveChanges();

		foreach (var definition in StockGasDefinitions)
		{
			var gas = gases[definition.Name];
			var existingTagIds = context.GasesTags
				.Where(x => x.GasId == gas.Id)
				.Select(x => x.TagId)
				.ToHashSet();

			foreach (var tag in definition.Tags.Select(x => tags[x]).Where(x => x is not null))
			{
				if (existingTagIds.Contains(tag!.Id))
				{
					continue;
				}

				context.GasesTags.Add(new GasesTags
				{
					Gas = gas,
					GasId = gas.Id,
					Tag = tag,
					TagId = tag.Id
				});
			}
		}

		context.SaveChanges();
		return gases;
	}

	internal static Gas EnsureBreathableAtmosphere(FuturemudDatabaseContext context)
	{
		return EnsureStockGases(context)["breathable atmosphere"];
	}

	private static Dictionary<string, Tag?> EnsureStockGasTags(FuturemudDatabaseContext context)
	{
        return CoreTagCatalogue.Ensure(context).Family("existing_core_gas")
            .ToDictionary(x => x.Key, x => (Tag?)x.Value, StringComparer.OrdinalIgnoreCase);
	}
}
