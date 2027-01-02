// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch071() =>
	[
		new("vehicle", "vehicle_revolution_hearse", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c5ceb18da332c0afeee95dcb905d92ac65c8872616b036f1f6cafe02d1a1286"),
		new("vehicle", "vehicle_revolution_lifeboat", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "62b4055fcbf865739664fa9c3d44a3868cf1a3d3c27d95d05cb2cbe47f37ab11"),
		new("vehicle", "vehicle_revolution_pilot_cutter", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "8934ccca8a36ff783b7724a7c8d75dccc9445ec44a7cf580703c9bf7ff0e81ae"),
	];
}
