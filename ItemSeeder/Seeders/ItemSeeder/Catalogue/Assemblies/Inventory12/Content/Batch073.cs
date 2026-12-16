// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch073() =>
	[
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Sauce", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c9077b17d0891de908600ea9c331b6b0b863efea8293c68e985191d8cf8e7a5"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Vegetable", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9442fac8cd9317317f7571fdfac424c05091155f4895b32ec0c70f7c87469853"),
		new("tag", "Materials / Natural Materials / Food / Fruit Brining Crop", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "be0492458bc82fbd43fa7fe66a1a6a77042aeb82f7063d3d4f2029d1b67dfa6c"),
		new("vehicle", "vehicle_revolution_mail_cart", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e670f4ccb4f4d8aa10d51efcb243392c8510fbd521b30e316df33f7140e5235e"),
	];
}
