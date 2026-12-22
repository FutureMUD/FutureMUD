// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("tag", "Era", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "f65ef39161fb7fde8e32eb203ce23381c9973f9c9347dbf91f6c5a06b5338749"),
		new("tag", "Era / Medieval Era", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5a48ff6be2665e387cf980176e0b474bb15311f9a522412c0651642605ff83d"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bea722752ed2fd6ea5b8a20297f6d2c2f31b0ebfb00a77f978adedc2d0005c76"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Scope / Early Modern", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1bb0e251518dd356d6ae1a3564b31e6d6dd066f383ff558d8a01726776c601d"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7921d5a50c1ff9c64e5c29848b1f66050f36b95d9a02a4385fe31912ef8f4c8a"),
		new("tag", "Functions / Animal Equipment", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3e20ec810bfe71d52680f36447c25b676b229707d4b475249de0a6d2cde40b4"),
		new("tag", "Functions / Household Items / Household Religious Items / Incense Fuel", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e52fb6e69bf45b6a8c7d6cbf102c22674aa3f2fa7a4f7fe52e4e639c6159c48d"),
		new("tag", "Functions / Joining / Sewing", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67f81c07ec82898e3823afb1912b58d050343086f43d830fc4cd56485e4f6507"),
		new("tag", "Functions / Material Functions / Hot Fire", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4eb6821d3a943c27531eda88d0e67cf8138e80a34da02a5cda600cd81c80770"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Evaporite Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6510a0f77be037ede1af1279d8bb70474eb5b90cb908826052d9472a938fa631"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Lapis Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e0334fe0fce79c10106f66a11efc796424993d32de6be6e46c794c2cbf59002"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Limonite Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09a79d6864e50d14aa8c3cfe9afd3a582f9cf3f233a38ba5e4e6fe2c552caab3"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Magnetite Sands Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "47ad9a6f26d3a8848766a6c835e6f7d6971fddceb0e3e1c45689b317ada529e8"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Obsidian Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72b131ec6f3a43aaf9fac890dab940c060a54191be0f9291b8c60a89727dd79a"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Slate Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f4bc1624bb440a15067b4f2eabc8b4c558b1503de65baa2976a2c2dae12e229"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Sulfur Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e28f034a8b79556cdcf6cc49674efd6c082a07b713e01906af5467eb09bf51d"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Visible Resource Deposit / Bog Iron Deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ffb46d040adc1464aa865bcffb1f2fa5de422642bfc984757397d40e7e95bd9"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Visible Resource Deposit / Native Copper Deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a56bc51a7e93e288867a5efcd5a687b491c331360f1f2e0a336d413ad333ce60"),
		new("tag", "Functions / Tools / Foodmaking Tools / Salting Trough", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6336fc7d47df3bc8588f4c301033433078515b0e58da48eeb3108c961a2adbb"),
		new("tag", "Functions / Tools / Leatherworking Tools / Awl Punch", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a36819303682b9125e42c07482c5b4a67f5e34f8be1eaf19b9fcf313875e4002"),
		new("tag", "Functions / Tools / Prospecting Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "85f93a10a3ac7aaf08d38c212e2a93e601a46fe0906929a6988680fe5d03d1de"),
		new("tag", "Functions / Tools / Smelting Tools / Smelting Furnace", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f289333ac5815fd3531b5ef81afd06bc7084c0277b7f649498f36979c0b353a"),
		new("tag", "Functions / Tools / Striking Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2af5dc6ad565426998f9c459624da1867392c8f6920b81471fa3af8d6b9529fa"),
		new("tag", "Market / Household Goods / Standard Wares", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "db2774892df3f96675197273596e6e7fdbe4680c7a87e391ed41a717555c5215"),
		new("tag", "Market / Professional Tools / Standard Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e56427a71ced5a0940d6814a1d6a0566361fbe3c692d8b60a135c07695cefd6b"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f18159b27a07e1a03f7c8b36d1f089f7111f380d1d919f3e27d9ad3b17d9c2a"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Preserved", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aafdb77d674c702e9f3b620242d761dba6e5f5ac69ba1bcb7fc84b795b3ce21b"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Sweet", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0489b6cdae994ccca421e1343d109266105393f38418f2f75dcc69088b0b211d"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Flour Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "27dd923080cf14d9cfa7a9020a44f6bd758b350ca0e5732cd124b947f86a8c9f"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Raw Fish Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "69f0f5fcab638c84d5b2b2ae170e2971c1503e3330d2b0c42aab95041208edf6"),
		new("vehicle", "vehicle_renaissance_caravel", "vehicles", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1601017560a0eb721bffc7186bc53698cf5afd37a77b12057047bd41ae8e6258"),
		new("vehicle", "vehicle_revolution_sailing_barge", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c612487d168c96f4966d60fb3ecab58c16ee4a2a23c571cdbff901d115113e9"),
	];
}
