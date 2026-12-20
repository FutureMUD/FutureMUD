// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch033() =>
	[
		new("item", "earlymodern_edo_clothing_tied_cotton_headcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7b5a50c3d2d9a26bd0839bdae66317e77c16fa9944f770b9679b8d00037b3c7"),
		new("item", "earlymodern_edo_noble_jewellery", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac3460ff6c2c32ea00b0afe203096903e65059e6ebd5cc2d0e334f23dd9c311f"),
		new("item", "earlymodern_edo_noble_regalia", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd5851855d2145084036a0bef05c47bf1f0abdd539953b3702c38afbf04fe481"),
		new("item", "earlymodern_food_brazilian_sugar_egg_convent_sweet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d94a6da0f3602580accbea2bbe609da6924df818100261d02192a8944ad1b544"),
		new("item", "earlymodern_food_british_bath_sugar_bun", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b532bd3ec141ebacfb9825727e92aa14e2198609e2dcb4ec38ae98e1106dd9b"),
		new("item", "earlymodern_food_cape_malay_spiced_meat_pie", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d7be87ca9b018aedc43958fbe5633c86a02ee16d81c4d9dd32e54a7e7fa17298"),
		new("item", "earlymodern_food_cassava_detox_press_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "60c0ab65b58c37eccbda8bdddb3b5d70d0d628c87e54d82f6eb274a2bf7ccc9b"),
		new("item", "earlymodern_food_gold_coast_maize_kenkey_like", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "75559a1d4aa57f51212b1532337425a69e610d090dbd6fa804b359cb9dff75f7"),
		new("item", "earlymodern_food_joseon_chile_cabbage_kimchi", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "270682b97f4764700fcba8e2f2f53518b4fcf14c2f3f7d2b65ebaf2a3156e55d"),
		new("item", "earlymodern_food_mughal_chile_lamb_skewers", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a17200b149a55ab769e0d7cfc84c53d051d2128f4ac14d4bbfb6f8e769f5f45"),
		new("item", "earlymodern_food_mughal_silver_leaf_barfi", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c82a20fd28fb10fb11a9158df79484a61641d75a86b358eec9a4fca108304206"),
		new("item", "earlymodern_food_ottoman_tea_sesame_biscuit", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fe4506be41bd2a99b0d15c37c151d13f5369522ef7b735c94f55a10ca3d7455"),
		new("item", "earlymodern_food_qing_peking_duck_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d330a88c4ba6f22e516d6dc1f94167559ab0458747eb6d48ba2d6406a793afd9"),
		new("item", "earlymodern_food_safavid_jeweled_fowl_rice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0bf4ad315fff6ce19bd349aa7b5159e979479b4aaa4eaa7f1baa02497f9ff5a7"),
		new("item", "earlymodern_food_safavid_stuffed_fruit_platter", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "26262ab68882cd950709536a57609536aaa7aa3bb83b4e352af0f52bf52b04f0"),
		new("item", "earlymodern_food_tokugawa_miso_pickled_fish", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff48196849c071ce8608d286e356ab9d4237ca4c1b91ca11493743ad8f3f76c5"),
		new("item", "earlymodern_footwear_tarred_deck_shoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0dc2a2181c64ee3b43ffd72b77a4d4a85beff344418e0436f3e83fbbb3c0ce18"),
		new("item", "earlymodern_french_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "47a8bbf4ba766724430d94397a6ef37d7223980593d6654e8ef6423a6c00f930"),
		new("item", "earlymodern_furniture_and_bench_01", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "07db38fb47ab1234e68dcc741386e05563c2cc3f4716fd8b50a00b1bedcb80fd"),
		new("item", "earlymodern_furniture_cna_mirror_case_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0ade437173ae5a04cf11538764ea9d6503db648263a0a2f3a38edf793436f50"),
		new("item", "earlymodern_furniture_edo_archive_wall_01", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "78d1aca9b6679adc8260cf0601463865572e8a1ec10d2b0644421a7d45981174"),
		new("item", "earlymodern_furniture_edo_display_plinth_11", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce8f5ee3742a6f01026e3da03a8e28138c17deb67e9ee361e76d910288989a63"),
		new("item", "earlymodern_furniture_edo_linen_press_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c20c3334373132299b44062179218c8fab5fa03c61c3e2388495e20ae3e6aa20"),
		new("item", "earlymodern_furniture_edo_wardrobe_02", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bb60b882b50bf00b0499cfe7b10f74c1c38e7bd3d5d8720ce727e50e50d44f3"),
		new("item", "earlymodern_furniture_eng_bench_13", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f5bfe44bce106c1d8eab07036ab9722da870e7209fec93e1b3d2013589026a2"),
		new("item", "earlymodern_furniture_eth_clock_case_11", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b511bdbf7089332ec8a176c45e30515b9c2f855945e9a2b277ed6dedc3de5ca1"),
		new("item", "earlymodern_furniture_frb_armour_stand_12", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "87f631fb3b7b36dc268c79f0839eb794482cf5561f5b189379f392f095fc3502"),
		new("item", "earlymodern_furniture_frb_bench_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ef2798a5a0c82a6934ec49a32c6dba935333ea66110d964ffee539eccd432ac"),
		new("item", "earlymodern_furniture_ger_cupboard_02", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c24a60dd70b8b2dcc557a0627eb7e26ffd3765ba37607d272036585bc87cc642"),
		new("item", "earlymodern_furniture_ger_display_plinth_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9bcbb054e87af5a2247f668c7cca1ba758e73bcd8c0299f603abd48a23b25f1c"),
		new("item", "earlymodern_furniture_gmt_display_plinth_13", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "19e7be6840d130b2e1e1b40947f7220fec1d406eaa4e5f8d5debb6b624d84382"),
		new("item", "earlymodern_furniture_gmt_linen_press_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3dc57c605491c895391f906e7a94e404a01a51079ed6dcc8948d4c8dd1385926"),
		new("item", "earlymodern_furniture_gmt_wardrobe_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c5e4a56f0b253dc0e4fc3c6a06b7038ed48e89eed6722628be5b90e71101ec7"),
		new("item", "earlymodern_furniture_ias_writing_desk_05", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b56ce7fff815ab8150109d06bba8e7144a5052e96a3850e46ab9938c91a4918c"),
		new("item", "earlymodern_furniture_ibe_archive_wall_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ccccbf2642e5f420a019b9d6cf7919d8db2024814ad1d16880621f8ed193a08"),
		new("item", "earlymodern_furniture_ita_armoire_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa450199ab230ca61009cf8c45165482e3e1f6ae8c23272aa087157f4cdbe78e"),
		new("item", "earlymodern_furniture_ita_side_table_08", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff58f7778ca5c878c71183ef507c59ad5556837566914bbd5b5e05c6f98c0df7"),
		new("item", "earlymodern_furniture_kon_armour_stand_07", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2167db7450770f5afda068562665523584ffbb249446bf7884da4d0b04f1ce1e"),
		new("item", "earlymodern_furniture_lmg_linen_press_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "37eaddd12bfbeebee36073b07b492315b92fdbf3eda8926482c5424cd5af3e7b"),
		new("item", "earlymodern_furniture_lmg_wardrobe_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "95ef1fef5f753c2597b68c49554cb3ec20c2d6dbe8a3e4d050d795348519c09a"),
	];
}
