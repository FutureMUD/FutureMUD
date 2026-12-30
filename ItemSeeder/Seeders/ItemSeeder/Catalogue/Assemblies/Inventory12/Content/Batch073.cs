// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch073() =>
	[
		new("tag", "Functions / Tools / Foodmaking Tools / Pressing Tools", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "37621185eb42f084cfc4d69594ee591d5a1567916db512fbcc4c294b6cbfdcfc"),
		new("tag", "Functions / Tools / Pottery Tools / Kiln / Lit Kiln", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6deb053fbf116f6aca6f38fb1a8808ce9f60d76eed06c29229bd2f2632e09e54"),
		new("tag", "Functions / Tools / Tanning Tools / Tanning Rack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "27db88aa6eb382cb9d195510dc4960a3c277f77eff8896dde843e8b008ee9faa"),
		new("tag", "Functions / Tools / Textilecraft Tools / Sewing Needle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3e9a9057a79eb778711745edf24d5852a72a544bdba75bfccfcf00ce4c052a9"),
		new("tag", "Functions / Tools / Textilecraft Tools / Spinning Tools / Drop Spindle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6573a7b94b13a8a457601d862a2c450d78cefa53df91f01179450143b29ee9dc"),
		new("tag", "Functions / Tools / Textilecraft Tools / Weaving Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ae1851acec6c92e0d594d2a9c302d0651ff0d94d9e81bcb404d58b80d082233"),
		new("tag", "Market / Transportation", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "103ba6a5c8406cb171039dcc9b491d1b00201a9dc0cc5e853157bb8bdba78b9c"),
		new("tag", "Market / Writing Materials", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "364e0f3af1dba813ec4034eb9779764a4fdc76de6a09b830e4362398f129dd43"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Dried Meat Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c125eed8352e8e3506e3f2887cb45dfe0d6f5c64dd41519e9a9ace835238ecde"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Nut", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6de844a3e34ff0e965c86defd1bb627229119d94334233db8a9c2a0ea97107bd"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Sauce", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c9077b17d0891de908600ea9c331b6b0b863efea8293c68e985191d8cf8e7a5"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Vegetable", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9442fac8cd9317317f7571fdfac424c05091155f4895b32ec0c70f7c87469853"),
		new("tag", "Materials / Natural Materials / Food / Fruit Brining Crop", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "be0492458bc82fbd43fa7fe66a1a6a77042aeb82f7063d3d4f2029d1b67dfa6c"),
		new("vehicle", "vehicle_revolution_mail_cart", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e670f4ccb4f4d8aa10d51efcb243392c8510fbd521b30e316df33f7140e5235e"),
	];
}
