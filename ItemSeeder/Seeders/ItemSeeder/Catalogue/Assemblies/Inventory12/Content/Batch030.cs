// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch030() =>
	[
		new("item", "earlymodern_andean_noble_female_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c49fb2e7ecd1815491209d965201195748d361f372845e8b67776f65990baf4f"),
		new("item", "earlymodern_brazil_noble_court_headwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0b1fec57771a107e0df7146eafb9754bf51354c0d6ce26049094f09e643dc8d"),
		new("item", "earlymodern_british_clothing_linen_mob_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ae0d444cd264238d3e4d00cf1a188aca0b1adaa1286637e6bf5a6caa067644c"),
		new("item", "earlymodern_centraleuropean_clothing_leather_knee_breeches", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6da08c74c262d91ed3b21175a7eb4a083de4ccdbe04ca3350e12031c83a3ef4"),
		new("item", "earlymodern_container_car_coffee_pot_27", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "52115291c27457f2a5cc486b235e23e41c678e8e2df0cf62d8182e97a9d53c76"),
		new("item", "earlymodern_container_car_tankard_31", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c214cfd5bca42af676d64083810eb8bc5eb2e3fa62827d1cf2930db07a91649"),
		new("item", "earlymodern_container_car_tea_bowl_28", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "749eeef121476fedb4122b9273f600393b89d7c659295ce73a1da6e580e9e9d2"),
		new("item", "earlymodern_container_cna_document_case_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac506afa1e443d3a1fe3523f9ff9d0924661a620e8c95f06fb8200e5f1539ce0"),
		new("item", "earlymodern_container_cna_travel_coffer_25", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "568884b869735b1446324443d826006851c90367e6bd46df65098e5a03f9194d"),
		new("item", "earlymodern_container_dut_ewer_32", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1e143f25ddbac249bda7bc5307dfb2e63ed99df3c5fc97c62200be2a05493f9"),
		new("item", "earlymodern_container_dut_lockbox_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1b6dbf4f2c580fa7ae27a2948763904239cf2852b905d6d0a25c459660479d6"),
		new("item", "earlymodern_container_edo_document_case_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0d9d5cf96cb196346fbac4d794da4c3da8185ed86d932fec5063328c8664420"),
		new("item", "earlymodern_container_edo_tea_caddy_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d023c2f35403a5d0805a26197dfaec2d351a6f3369161429d78adbbbc711a4e6"),
		new("item", "earlymodern_container_eng_account_box_33", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0694f04e8fa5b7b65946ec8485fea9d18f93fa47443914eebade6f1186621dc"),
		new("item", "earlymodern_container_eng_coffee_pot_25", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "26a236ec301d243cf604a04d4c694882836f99f0c42cda1fc59ef5ca6f713277"),
		new("item", "earlymodern_container_eng_tea_bowl_26", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c6a74f61b07d9967e6f6ddbd3ff044ed7287796b6e7ee8b7b23b12f6b9cd3ec"),
		new("item", "earlymodern_container_eth_spice_basket_14", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "72cce3e5d2750375fcd51ef8c2cf3b055ac4b830b67f05bc72cc8b3bc98391f3"),
		new("item", "earlymodern_container_eth_tea_pot_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "14982bf5c4ce0caa9bac18b305562ec5024df29cdd0196b608e4007489b5e182"),
		new("item", "earlymodern_container_frb_coffee_pot_27", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "62fc73039c5cbf377c4298d6ff0a1384700c1ab909fdd8c1db7d583799814d16"),
		new("item", "earlymodern_container_frb_ewer_33", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5cc17142f2892d741474fb0a3fe46376fa4be04618b5170973d6b788a5998776"),
		new("item", "earlymodern_container_frb_tankard_31", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "75d707db9d0f029bc84fdb485f6103af52b70f2766ca6dfdd5be420084332e55"),
		new("item", "earlymodern_container_frb_tea_bowl_28", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1db0fdb6647971480c448e28479f0b7e91537c4e463500fee028112ab81022a"),
		new("item", "earlymodern_container_ger_tea_caddy_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0c013f71f3ed15d226e3805620289d4b65cc8d8a1e0036dee769a044a97f8e1"),
		new("item", "earlymodern_container_ina_lockbox_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0af948404dc01bf7d657aff730e38da4546c80987c820592d7a60b37b66bfdc"),
		new("item", "earlymodern_container_ina_storage_jar_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "323db2143daa591535ecc18ad88704c427ee1adc6e381f3861cfd66ff453ff4a"),
		new("item", "earlymodern_container_jos_storage_jar_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "23bea2c6ab87f20dbb6b88efc45a787e68fd957a7c605a0d83025602a7ac7738"),
		new("item", "earlymodern_container_lmg_tankard_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "29a435a155b4fbbea81d86a4c7ac187b6e790ae799ca54f48b2d08d56320da96"),
		new("item", "earlymodern_container_lmg_tea_caddy_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ff05599f41dac9d1520dab4c552bc4a4c90a3502e87893f2cbc530066666f20"),
		new("item", "earlymodern_container_mrd_lockbox_24", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "85da263d9e4512a524db28d3af49bd9977daef28ca12b5014de6a9969719aaeb"),
		new("item", "earlymodern_container_mse_linen_hamper_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae7e750f18152459e8cf0c63df86c2b1ec4fd025b705c9f4b7d2b8c58dac7242"),
		new("item", "earlymodern_container_mse_purse_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d118f3cf2eb48cd846920c53897af37ff6a6946c062ba86cc3941fc7b3e0ee46"),
		new("item", "earlymodern_container_mse_travel_coffer_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "89fa350bf6330c705717faddbdfba8d89d4016f8fb6e008e7aece9bfcc7e9b06"),
		new("item", "earlymodern_container_mug_bottle_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae4965d049223a630b8bec82ad0f38bfa04500606d5ed6c5654731c2228b54ea"),
		new("item", "earlymodern_container_mug_document_case_24", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4e0ed80c6642ab6bbe607367f111d7fc5cbc0ee33c880a2296690b8236e4202"),
		new("item", "earlymodern_container_mug_punch_bowl_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8626cd7897eba4c151c84447952f97b25f43abf3996d049926df42a09f81a26b"),
		new("item", "earlymodern_container_rus_travel_coffer_30", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "35977c38b95786ab0387bfa0ed941a3d38e9ce0010f5be0c66535eced03415f9"),
		new("item", "earlymodern_container_ryu_lockbox_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8556485095a5d0c24426fd7bee14c25a05e8fbe5d83b2a423e3d9265b7eeba0c"),
		new("item", "earlymodern_container_saf_coffee_pot_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "eec485d136c4e58732b843a255be93c719580d4bcd4cbc57a376dd0768710a3d"),
		new("item", "earlymodern_container_saf_sample_case_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b04406942b6058fcbb0b725b48effe7e36dd6859814d5482fa6519d444177da"),
		new("item", "earlymodern_container_saf_tea_pot_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "397ccf7d9ff137b8b3cb432bd4b9627c2c72c23e87513c0f86b3cef99e3474bc"),
	];
}
