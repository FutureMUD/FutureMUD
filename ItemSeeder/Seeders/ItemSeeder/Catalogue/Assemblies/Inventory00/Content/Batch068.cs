// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch068() =>
	[
		new("tag", "Functions / Tools / Metalworking Tools / Forge Hammer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2438ef3f57ad5dedb6dccd49a5d9955df759275c1fef5d22895c4ecca86d54a"),
		new("tag", "Functions / Tools / Pigment Processing Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "591a5f12a1149596895f8e222567b08fbcff10db4efcb17fd5de5a0947dd2d1a"),
		new("tag", "Functions / Tools / Striking Tools / Hammer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1af81c0d8be0080abdb07b84814ec2f41f366f7142c8cca50e36305084ca510"),
		new("tag", "Functions / Vehicles / Aquatic Vehicles", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "5943e649b0441a0af294b6f1df4e263c754ccc8196687950a80fffa9ff41a3b6"),
		new("tag", "Functions / Vehicles / Projection Items", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "a469664fac67a7d93bad18bc8b5308b2f25f90dccf9e7ee450d61c29bf086bc7"),
		new("tag", "Materials / Food Products / Antiquity Food Commodities / Bone Stock Commodity", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "94e1f3e211b400f7a17372a962de039185bb4ff505eb9ab11b5745eb793b7bbe"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Cleaned Grain Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a9808a6e1272b472f34e80ccc6edbc3e063eeb8986558fb3b07c7ef464f3279"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Dairy", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e565078b83b0c9db12a44c7d87e48e78482181a69cd7cd7e781ef6f9fb46ee1"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "889d68a1fa512227f6c5fca4aa9226c928c5e5cc6b8430f37fb73fd2871802a1"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Wine", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "222e87252343c45fdef0018fbd3e63e5199eb6a355089c4c19d43efd7cb4214c"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Oilseed Cake Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8704151f947346a3d956744ca931690f1ad63f93d898399c5d61ac74a1699072"),
		new("tag", "Materials / Natural Materials / Food / Grain Crop", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c3fc6c56e7ee8acaac86311d31d362055edb944b98ad029ecabc99123c36c54"),
		new("vehicle", "vehicle_medieval_river_wherry", "vehicles", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ccac9bb6c6e71febc457ecc409ee77a1d576854d09d4aecc068649e73d29d0ac"),
		new("vehicle", "vehicle_preindustrial_dugout_canoe", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "378f349543d65dab82d5e7f4c9d8b06913f8633726c5725d9611fe3b8342f371"),
		new("vehicle", "vehicle_preindustrial_river_cargo_barge", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "89be64f26f3ee374245a19774638367d127b90393d172416a0c9ea9bf41c7894"),
		new("vehicle", "vehicle_revolution_harbour_tender", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fb1e7ca36034c113a201525e7d6b5206f349df4f7775a7ed16ba2494e4bcaaa"),
		new("vehicle", "vehicle_revolution_horse_tram", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "22d96a766ba98f7648ba6cb6a85406c041575fdcfc642ae44b3f508f04d8a28a"),
		new("vehicle", "vehicle_revolution_rail_brake_van", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "67d5f5cc9dfd524f5b4bec30f32459a1e14c631fdf6cc4d040a8083a165ab587"),
	];
}
