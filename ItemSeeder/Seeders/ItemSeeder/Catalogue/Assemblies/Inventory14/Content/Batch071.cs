// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch071() =>
	[
		new("vehicle", "vehicle_revolution_survey_cutter", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "042136dbca90a409b760d43fac786e66559b75cece631064060138bad4c43381"),
	];
}
