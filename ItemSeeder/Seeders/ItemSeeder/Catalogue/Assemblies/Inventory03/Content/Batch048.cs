// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch048() =>
	[
		new("item", "medieval_drug_mint_lozenge_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "56a7b5a1ee57c6ad93a36053a550d56e6f00cf8e4b7867262ea05c4f2ca948f6"),
		new("item", "medieval_drug_soporific_smoke_cone", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e30b67f414e7456512373c892c87b215a4264945c603720719b0bd75b2642bd7"),
		new("item", "medieval_eastern_christian_iconostasis_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c168966550be7a94b474755463752010c43a0d5e67062520dcca5d40929b491c"),
		new("item", "medieval_eastern_christian_prothesis_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b08a206a10fa02a9998a4e3e0bc436345541053cb444dda3aa6508181d7ef593"),
		new("item", "medieval_fine_silk_deel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dedce531f081d3d68baa9ae8d7e12e52ca977ef81987388954b1a006f5fa7d29"),
		new("item", "medieval_food_abbasid_bread_tharid", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd47254bd9ddad0f56589e6278253527356f0559e16f0b67663d26e9b67df7af"),
		new("item", "medieval_food_cameline_sauced_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f784b8423443f5b33dd83419875fa4805dbc778e4647ddcc6ab846eedd2f95a1"),
		new("item", "medieval_food_garrison_wheat_harisa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "736d7968de7cc626dfffdfb9bf3c1a4ebde86dfd42cb3c9762b0ab70728d2152"),
		new("item", "medieval_food_idli_fermenting_batter_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "75d6cbdec098e922860a56359db6f3e93c60faca8ae7d7435e6385e4be4b6dce"),
		new("item", "medieval_food_infirmary_bread_panada", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9bfad2556ec516ed6ac159470d61e0d6e7af31b8e9fde564583d4f1f6c77226e"),
		new("item", "medieval_food_injera_fermenting_batter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3227915da7fb19aa79376739a6e7653af539a83131e9b37c200eeb8f1219b44"),
		new("item", "medieval_food_isfidbaj_white_stew", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c5c163deecf88156049f79ce198fb51fa2c6d883136e2f04c2eca5f3031f229"),
		new("item", "medieval_food_sahel_sour_milk_millet_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "77279454cfa1b83a1b3350adf2ec5a37df61c7fefa613340496b6974b7247358"),
		new("item", "medieval_food_shishbarak_meat_dumplings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "89190c1312f37aa1dbd255a4428181f7fd5ba4bd712cacf5c68e41b7a6dc059a"),
		new("item", "medieval_food_yuan_mutton_wonton_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7f34b0ea51eaf744d9994c4ac7fb555323376297cfe9527e97f6735c75fd50f"),
		new("item", "medieval_fur_earflap_hat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7acca0fc6fd7ba9d2b4e07b56f1c22d2c2bb8ab93fc75e2fe82e1d654373336b"),
		new("item", "medieval_furniture_east_asian_low_dining_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5540293408368a729cbb5967da03afb63743d499996730b4965761683ca028e"),
		new("item", "medieval_furniture_felt_sleeping_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "16e577a8de259aa693074b5383ccd406370220273c2697f867c25d67eadd610b"),
		new("item", "medieval_furniture_heavy_oak_bedstead", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7bdd58c7b1c45451c28213ee787bf369922629b29340b84b90fe5d261f586288"),
		new("item", "medieval_furniture_hemp_sitting_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c439e941182dd5f917325528747ba5fe1f36dcecea1418ed4733c72eeea3920f"),
		new("item", "medieval_furniture_low_round_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5148910a3a36565e7680c69aa5f8632090160511a5aa8a681bd8ce0736693c4e"),
		new("item", "medieval_furniture_mediterranean_folded_chair", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "042b5032205268a19191bad4b9a5102cad0b3101cd0b1ea13e3f81e53af52708"),
		new("item", "medieval_furniture_south_asian_bolster_seat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "230f8dc138ed5bd85ab1c1d1d89af5c37c3ec91c53934d9df29b42e1589d32c0"),
		new("item", "medieval_furniture_square_work_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "255f0078a41d5bab17f2111abb92057021bdeb77eb9a5ec0228155f40e8d034a"),
		new("item", "medieval_furniture_western_padded_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "51640fbdb53659572df82e26c9b5a45a75ee358dfe7248e2d862609a7cfde64f"),
		new("item", "medieval_furniture_western_tall_stool", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d3ac02b31951862d99b28acb883aff12898f1ab55c2a3c47f2197ac2a912426"),
		new("item", "medieval_goryeo_market_chima", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f5a516d02600caff4671ec11e029bd2cfe72e63230352cbdeacef651eca8bfe"),
		new("item", "medieval_goryeo_work_jeogori", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f624064741e4cce9517f0597fdc431cba6cb8e95c6e4223b6ab7c6a1a1d5641"),
		new("item", "medieval_heat_islamicate_charcoal_scent_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1129675e88029d5bc19f266d28704da85238b4f436bd55f569df1f78f39722b"),
		new("item", "medieval_heat_standing_fire_basket", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4e949087a0912637a40b087bbd5c344f45128493008239833f7375273e0cc4c"),
		new("item", "medieval_heavy_cotton_angavastram", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a2dd1fa96e80f2b4dc91158046c9706161b37933e1120623c30119ef7f2ad0a"),
		new("item", "medieval_hindu_abhisheka_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3459a7444e48b32281942f0cb794375d3304611bc7b64e2795ce9662eb643cd8"),
		new("item", "medieval_hindu_incense_burner", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "504d553287ebd04c5c4cb844006cd4704dc33d76c69e82ee01991a9ddd0b56d5"),
		new("item", "medieval_holy_roman_empire_german_heavy_oak_wardrobe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "170334232a918e82d1433ca17c2848cba26cd0f9b1be6d47effbfaaf94f7f0fe"),
		new("item", "medieval_industry_stock_glass_batch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed52e40400490441990f4d189f1b0a601f110d0102a6ab8efd4763725648ead0"),
		new("item", "medieval_islamic_qadi_turban", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5b9fdbaaad529e7831d1fdffc52a53be2585d71d4d03aabb979a00ab262f913"),
		new("item", "medieval_islamic_wooden_minbar_steps", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "569b0dd6e4a40ce9aff65f2ffdd04b71bbf6ae3bcd4fd585de493fe452e6a43d"),
		new("item", "medieval_jewellery_brooch_gilded_copper_disc_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c479a3403e44d12a60e5ce28aaeb38aa03ca590a3ece7496ce78e8a73ffb7254"),
		new("item", "medieval_jewellery_brooch_jet_mourning_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc9b5d641f15e813b3de6f3abf4e59c9fa83bc09499d828b32bae1d5e309162b"),
		new("item", "medieval_jewellery_brooch_niello_inlaid_silver_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a14cc3c1617a1f93206762cf6d6c30215b5b114dce71fa9341f4cc8665a8da2e"),
	];
}
