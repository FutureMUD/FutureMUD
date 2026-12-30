// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "jewellery_gold_turquoise_pendant_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c02dc5dc4db2b8523f1be7c1d4da0ea9991db75918f3677b99cc653045f6871d"),
		new("item", "jewellery_shell_disc_headband", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8dbb4a803483728c1de2227f1a9bd99ab9177a2f8acdd8bc56125b904638ce6"),
		new("item", "jewellery_small_bronze_wire_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f7b5362e5c28f46343590e53caae6a980f91d08ebdf52b5f1504293bb144ca3"),
		new("item", "medieval_abbasid_reed_pen_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "401ccce72f2ce19f3ba812c1b4331610c3ed2c036789d0ee16e21dba7d1af37d"),
		new("item", "medieval_bronze_hairpin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "161a2b342e53d914c37e81b6aad4248d8824fba4265d1f6d100c0cfda88db1cf"),
		new("item", "medieval_buddhist_incense_burner", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a641bc07876ef380dc97b7a7ede6f527b35e9ed54018bb6a4465214a25e0dba3"),
		new("item", "medieval_buddhist_patched_kasaya", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0cdd64a0d5c95b7170a90caa3e14b684dfb0b903ac379fc4465da04bf9215da"),
		new("item", "medieval_byzantine_walnut_display_shelves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b02f23beb00609706d7903d5ac41c5fdaefb24fde9194f27076bbdd3a6d9b69b"),
		new("item", "medieval_church_eagle_lectern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4599a310c30c0204a6ceca73bcf3c0c4051cd9c3ba07e484db9964b9fbe2a2f2"),
		new("item", "medieval_church_reliquary_display_case", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87feeb695dc32ea7dfebd43cef756e3c736e8fc1b6273620d50f8ea459bd5bab"),
		new("item", "medieval_cotton_market_toca", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c494ecfff64b68039e6214f408893067095147ab2d5ea59999ecafd5dfcf5865"),
		new("item", "medieval_daoist_altar_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6e8f2b088737cce01ba2ccbf1a5941cd57a0cd0f83b294aca5c17fff40659ac"),
		new("item", "medieval_daoist_cross_collar_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5a2b06c899f2a3a8f31e5314af49de785ba530180702a6c939c64ae88385e83"),
		new("item", "medieval_daoist_offering_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e16283f11f5a270a40a0d5f5bbbaabbe96eb1cb53adbc416dc74a760c10dd3ad"),
		new("item", "medieval_decor_chest_cover_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dbf8d00ed0dd2e622576eb838690752a0fda96b9e4dc01e4fa7fb4e6877f992"),
		new("item", "medieval_decor_islamicate_cotton_canopy_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f503581d739e7c5f34392e52bb9832ea4a39b2baf7f6723ece2d4d23578eaefb"),
		new("item", "medieval_decor_mediterranean_terracotta_wall_tiles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "37559037a68ad787961d72b594100f070237a22dfab9b971b43a40b85241e004"),
		new("item", "medieval_decor_northern_fur_wall_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "68c2586da3badfda090fbf748a431886ae6e059e4408152644610e3a516818fb"),
		new("item", "medieval_decor_northern_hide_bench_cover", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebcc875a7e599db27aaad2a002f702122f57ad6ec0b9414dcba291916acbf1eb"),
		new("item", "medieval_decor_padded_seat_cover", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8500fbe8427060d80a97d5ae9e9a6e4d770dbfab9c85e0073d2688d9e0b50ec3"),
		new("item", "medieval_decor_silk_table_cover", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2162ff2d4ac55fd669dcf96bb4fd2e30544e2e273ca52f40f17a551cec0730da"),
		new("item", "medieval_decor_steppe_hide_floor_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "986135fab2e714b400cc431e5d644ab2151cca300890ff053f36a6058f1cdf0b"),
		new("item", "medieval_decor_western_embroidered_bed_valance", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24d6e8b1bf0ed5a6a88804c9ed259412dfe91c3dbcf991d257db6606f6bb0794"),
		new("item", "medieval_domestic_bone_needle_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0fdee3a6ce186d186046d9fcc1de9dd57a90808873ccc984f82b30529d627d52"),
		new("item", "medieval_domestic_book_and_tablet_shelves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "552cef3d495129de6e4d6ac4a43fda498205b908278e7f6cf84f297c5b1814ea"),
		new("item", "medieval_domestic_boxwood_pen_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a2edd25517916562c35f3e8998c31a1ce5716684f1b9b3189eb4f1e44bdacd7"),
		new("item", "medieval_domestic_bread_basket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0eebe7a9a153647c0c9b097a755f8d25de7fac904527a40fae06935d8e9abab"),
		new("item", "medieval_domestic_broad_waist_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed5a4cf4e58ccc4c8979bc494e68337a5a4ab7bef9ecbd48e31f54c88eb1442a"),
		new("item", "medieval_domestic_button_and_toggle_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "098793ff175d2b64a6158ff0a3c8ee156914c923df4b1795eb8299155853120f"),
		new("item", "medieval_domestic_childrens_wardrobe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7391568e9c0ac833d2afd6c0ebd065f036753c737719bc0cd3edf336fd830f46"),
		new("item", "medieval_domestic_cup_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e174fce214008e9568e605d65b28b62b3554c859864bcb2f11c7cacc1689ca00"),
		new("item", "medieval_domestic_dyestuff_sachet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "314eba11f7155132e9fcdb320c4f47f76e3984434a7880f8a8a50c69fe86d198"),
		new("item", "medieval_domestic_flat_token_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f27981b1e3948a4af98c2910b9219b8e16cd1e374e625ce1faac6934d0a8eb7a"),
		new("item", "medieval_domestic_folded_cloth_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3ec80e4dc737f1d00dbd8733858b0444d36c6f3dde991f307795c9829ed3b05"),
		new("item", "medieval_domestic_hall_sideboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6f643355af797d0931b7292773dac6d5003be87b5d25d5f04a998047586fb18"),
		new("item", "medieval_domestic_herb_drawer_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4ca78d9e0ec71b6cfe2a7bdf7010969496b431eea6fe859e3a7fc4fcb7c91d6"),
		new("item", "medieval_domestic_large_travel_waterskin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0b2d22b0bd1044390d7673207afc3c1b96fba7281a208149d090007c4343e19"),
		new("item", "medieval_domestic_linen_dresser", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a1aaabca8b2649d344ba47c75df1cd0a0be86d47b178c6c338b5a0931638a5a"),
		new("item", "medieval_domestic_linen_sorting_hamper", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8557d87ba1a6c26fdf3c2094eddef1e1dfe95872a61fdb6987d0ec589d9d2816"),
		new("item", "medieval_domestic_low_bench_surface", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "083ee8cfc4c6c02e394c534935f4eb5f1ed782fb9a9590fd8d20a857d2153d5e"),
	];
}
