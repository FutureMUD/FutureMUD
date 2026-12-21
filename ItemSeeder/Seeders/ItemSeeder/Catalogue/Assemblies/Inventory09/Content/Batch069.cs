// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("prog", "CrWhyKHouWea73TWea-1530", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "685ebf8c20160d2d8ec58efd2545d65762dc7de572845530133a6dbc7d0b3241"),
		new("prog", "CrWhyKInfSto90TApo-3815", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b8310e9cc80e6fff14940cd8955dfaf761ec664af0d7d027e58a35ccb19831c"),
		new("prog", "CrWhyKKorCoo117TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b348d7c53ed24536af4e27dabd79502ffaeb4afb4b0eee6d3cd32f907efc65fb"),
		new("prog", "CrWhyKMedIndFou68TPot-210", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f2aaa30c5ad843c9f8805b1603bb5e885f161a595a6fff821bbd171ed7bc8b7"),
		new("prog", "CrWhyKMedIndFou68TPot-225", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c148fad8acf33c6bb75cedbebaa89ce2fec6a5b910912e12a6f4df169c582f81"),
		new("prog", "CrWhyKMinCoo143TCoo-735", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d1decfdc2a147ca233fd4b41a4786c5baa997c0175a732991ef68e1613ea026"),
		new("prog", "CrWhyKPerHouCra51TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "23bc344ce95bee0a906e899459ee32144bc42e52906a2318d136932198183d42"),
		new("prog", "CrWhyKRenandEarModJew140TGem-2515", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c15e44fea8187710f0df53e60babeadd9ddae3eb3bd58c9db736834326ce275"),
		new("prog", "CrWhyKSwaCoo147TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3694e7022b49d8291ec78d8f534077a36a11d5e9b6960980883b127b3120104c"),
		new("prog", "HasBrewing", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "cbb7a5d9a54b1709eb48632c5098aac4cf7a76613ecedfcd5e106b216a0b4223"),
		new("prog", "HasFarming", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "d978654c47bdcd353f67f8c3819c52dbcd7d19c34ff4877fed20b1bb050b243e"),
		new("prog", "HasLocksmithing", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "8a6d63199e2d44ab015d6cfc754fbff410f96b027f08af3d6b8a0724402c5226"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_coffee_biscuit_raw_sheet", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf9a375defcf409445b0ddb618b0870e7be04dbc25e54e5fba7e569996492cf4"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_nixtamal_maize_grinding_mass", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "409ea5828b7e69c4e2fe2ab3d6e0743709c4e3bf7ce88e385b21abbc8739d14e"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Dumpling_earlymodern_food_german_potato_dumplings", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "073504aaf3900440498660b69fad546758b71aa6205f4de26f37b662e76278cc"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Grain_earlymodern_food_british_yorkshire_batter_pudding", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "907b1eecca051e21e84ac281d40b489f30581d628870540c4c404550df494b75"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Grain_earlymodern_food_louisiana_african_rice_fritter", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "46ee0ae82ef45fa59c0ea686f05e27a71078d8d01d9da046877cfd2ff24516ec"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Meat_earlymodern_food_british_minced_tongue_sandwich", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e727a6531a8405a579d089151b67a3b3250ed848b984398fe73ca1077e9ac00c"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Stew_earlymodern_food_benin_plantain_like_meat_pottage", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd82c3e21675342d31bb0d9a05eb1747c8138a809910fff7b1f8710ba9248efb"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Vegetable_earlymodern_food_tea_table_cucumber_like_pickle_toast", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28d3b664e3dc3a8329bf5240ca3cb715f3eb74605c493c2badeab79dcf443c66"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Bread_medieval_food_castle_shaped_bread_subtlety", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7c661273d807da21f73c66d25d4b25bf3b2c701daa96f4797f0773df8d29b5b"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Noodle_medieval_food_buddhist_mushroom_noodle_bowl", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e1ac04dd2daffe7d4190d9b29bdf233b9097dec9eae49fa8fb99e52263c7a7e"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Sweet_medieval_food_byzantine_layered_sesame_pastry", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9912b02a4b42996abe5c552872adeb4371644c080c22e5b9c9501e331f0ef51"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Intermediate_Intermediate_preindustrial_food_boiling_sugar_mass", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "50df0910817e42ad163ef4a6f6c7328e7a91a1d96972204fa785f58b479457dc"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Preserved_preindustrial_food_dried_apple_rings", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a5d29eba6aeb0dcb2ab961a9e04af1fd99dcb0897e1713a9f6f9a1d3dd4e5bc"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Preserved_preindustrial_food_preserved_herb_cake", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "16836741a007ca28553dc30e73e89f197a614b18c6317d2dae236bad49a0f045"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Sweet_preindustrial_food_cacao_sugar_custard", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bffea0fe8b7c5d1843230b4c15deaa68162ac2ba0580e92084b2e8893996fb90"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Sweet_preindustrial_food_honey_cheese_fritters", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "928a07f9a3c6181c44e03213806f298ec4aa026bd83c5b30990cca6c05f4441b"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Coffee", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e42c438456648f9832c8ab73835a4b28de8c2b7d77e8ada3fefe5d3218b6cf9"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Fruit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08d761e4d0cc2a9446da4d983fe1882fea1a60222722ce44c305fb00adbb7542"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Condiment", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "02a171c7c344bb447f9b698a4b3c2369ddb15b2d0c0666f1d4995e67df2cff09"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Dairy", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "849a5226a43c2ede197f3581cc3b3257a948dc75350d0c085aadefbb3536cdd6"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43dc33764d651893c98bd714ceb4c191d4c44ccc7b312833f3bb776558e54fe0"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Scope / Shared", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "24749abb401d8d0f57e27b6145a2f2b7006ddb3d24f32119cee9758ab8f1d6ce"),
		new("tag", "Functions / Joining", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72572357aead921f5a69250cda64995f7206921fae0070efbf345171e539ce7b"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Bitumen Seep Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ae2e6c4227dd271ff6fc3aca68c875de330a82675e143e22d6a96984da053ba"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Ochre Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d18f798c4543d180c7800cdfd0f965ae52d5262fa09858282850a8da1a11325f"),
		new("tag", "Functions / Separation / Shearing", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "219633fd1583d200f8105a90090746038654a72a6e87bf5e92a6f37bc5764310"),
		new("tag", "Functions / Tools / Hauling Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f6e2ca23cc7683b174a3219e0bf9aea9ee6076033c6de9ed2b8f997cc1446c1"),
		new("tag", "Functions / Tools / Metalworking Tools / Forge Tongs", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b64375f4d30b103de9c1e7a531b5a3530a034caaf5d9093e08fbe86b4213fba6"),
	];
}
