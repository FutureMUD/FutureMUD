// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("tag", "Functions / Tools / Foodmaking Tools / Hand Quern", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f661441a11ba0208b9445604fdb3eadc4df63472f2fd8cb76d7de1244153f13d"),
		new("tag", "Functions / Tools / Foodmaking Tools / Kneading Trough", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08ee36935e4b2e86be62b94f002b72dbc0322b61c314853f49ad1289fdd1afef"),
		new("tag", "Market / Lighting", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "31be365ea679c04530a724bb10693a919be60a07995422f4a531fa5617f3ce35"),
		new("tag", "Materials / Food Products / Antiquity Food Commodities / Broth Base Commodity", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4af41f473a01274fc9305816851d957d9f85d1bd38fb3d72b07ec4858cb08f0"),
		new("tag", "Materials / Food Products / Antiquity Food Commodities / Prepared Meat Commodity", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8a952ef59fe2713bfd3e99a84d2e23daffe6839f3f74e113238b174c9c25d43"),
		new("tag", "Materials / Food Products / Antiquity Food Commodities / Vegetable Prep Commodity", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc844ea08a11f736a1d82ebb1caec7aaf76a6fc3fc93a3879fce2b88edad78a2"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c74dca22c9f928e2277269a8b153255bba7c215f393447e155ac6f3c7ee3f500"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Dairy Drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0b377ec4ef61dfd0de11076b8127cf50d7220f22a21ab1f46f062ac4b21ba05"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Egg", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e772a421bce08cf7bd45ff04d1714dad9072da1b084a6c87930c7c60ca33710"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Noodle", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d2a5a4d33216bb8de6996c74f4d39ec4c04bb917733b8ccd13bc0fd36e296b5"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Scope", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d928a371073cbcf0fb6eb93b618ad761dba914747a555bee2e043291fe9ff9f4"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Scope / Medieval", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6a71cf801b7fb603f92731df985713d9bfc9202729c9b1a79c13f901bd9de06"),
		new("tag", "Materials / Liquids / Ritual Offerings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "22fee0e9cb881cbef3e629e0d19cdb1ea36def9fca22d49178509e9011c9a4f0"),
		new("tag", "Materials / Natural Materials / Food / Ready Fruit Crop", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fef3a4c12434e9ac06f07a18168528d9c6533e156c170fbc228ab4916f3e0055"),
		new("vehicle", "vehicle_earlymodern_coastal_schooner", "vehicles", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "38a60112ac4a5949a4f58d7ae85a982b970bb8dffe95e101e720973e26650d81"),
		new("vehicle", "vehicle_earlymodern_coastal_sloop", "vehicles", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2efbf06dc05acfba4144b9a6ab083b3c632feda5e736a1e35229a5abd8e20dcf"),
		new("vehicle", "vehicle_renaissance_artillery_wagon", "vehicles", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a936b4d962ad3177cd367027f558e3a6b295badb6d7bd93fcc6c4299c0e41021"),
		new("vehicle", "vehicle_revolution_canal_inspection_skiff", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "26d18d3280a8e4633d5e006765208f2bf36a6ba2c2c61229bd68c79cbf0a2362"),
		new("vehicle", "vehicle_revolution_river_ferry_boat", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "918d047d4e3165b697bb72b58cca704b87aa975e3055e32d1bfeb786d67d579e"),
		new("vehicle", "vehicle_revolution_river_sailing_barge", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "2796527f095241773af5ec8fa1ffa8f4e89a446a6bb6d16494f718dafd489068"),
	];
}
