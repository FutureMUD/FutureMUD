// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43dc33764d651893c98bd714ceb4c191d4c44ccc7b312833f3bb776558e54fe0"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Scope / Shared", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "24749abb401d8d0f57e27b6145a2f2b7006ddb3d24f32119cee9758ab8f1d6ce"),
		new("tag", "Functions / Joining", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72572357aead921f5a69250cda64995f7206921fae0070efbf345171e539ce7b"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Bitumen Seep Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ae2e6c4227dd271ff6fc3aca68c875de330a82675e143e22d6a96984da053ba"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Ochre Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d18f798c4543d180c7800cdfd0f965ae52d5262fa09858282850a8da1a11325f"),
		new("tag", "Functions / Separation / Shearing", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "219633fd1583d200f8105a90090746038654a72a6e87bf5e92a6f37bc5764310"),
		new("tag", "Functions / Tools / Hauling Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f6e2ca23cc7683b174a3219e0bf9aea9ee6076033c6de9ed2b8f997cc1446c1"),
		new("tag", "Functions / Tools / Metalworking Tools / Forge Tongs", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b64375f4d30b103de9c1e7a531b5a3530a034caaf5d9093e08fbe86b4213fba6"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Fermented Drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2077339eb2171baeedd6836b3d99b5e556f3cbea77e149f5a2e5df691f15b160"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ca2fc0e531ad84f1608f298334e9aac31ec758cf387efd81a728fe783b28a01"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6b5a757465f7f990adeb1f576580b46d1a28fda3f898d911b9fc71184d21aac"),
		new("vehicle", "vehicle_medieval_market_cart", "vehicles", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "decdf9b3fcbc9f488b4d28f4d5574bdecfadb90fca0a5dff04e69ccba3d7b8dc"),
		new("vehicle", "vehicle_renaissance_galleon", "vehicles", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ca711bad48a4b5cc1843dc02a2e79821b2458cf271e54ecb0224bdedee8a532"),
		new("vehicle", "vehicle_revolution_coastal_sloop", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "027ee1a57c130ccd33c5a165db838633a56a7240d1113607407dc351f16870bb"),
	];
}
