// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch036() =>
	[
		new("item", "earlymodern_jewellery_wa_wreath_480", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7c6f3f167b9a4184ff8c42d7e03cf60b51a95e7dc40aab52e8952614ffd8172"),
		new("item", "earlymodern_joseon_noble_court_headwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa48a4d5b11b4a83025fd2630b70b0801f87c8ebd83c5b661990d3dccd7d76bc"),
		new("item", "earlymodern_maghrebi_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "16134573fdc5c637d437a11272c9b7937263ff165eea626f29c76f75a2f0554d"),
		new("item", "earlymodern_mainlandseasia_noble_male_formal_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c99664990ea68399f379fbffddd01a2b543d45d612f367e2816b8d970838a656"),
		new("item", "earlymodern_medical_cinchona_bark_stock", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "31fd4b476a9807b8a0aef051ad220fadd090eebe220981234b76105445e015fb"),
		new("item", "earlymodern_medical_spring_fleam", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e88ba8bd52c4b93e0b71c0306c7b00836d704b7a5abf2f01e9c9e74692e19802"),
		new("item", "earlymodern_military_accessory_boarding_axe_edge_case_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "090ce573d1c6e52bccbb13d6123ff713776b58c15b1c1dd7ff82151ca6d0d0a3"),
		new("item", "earlymodern_military_accessory_broadsword_scabbard_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b57531c781216c2fd069fecc9c051bacc9fc0667c1276fab5ac49fa8b52e4a9"),
		new("item", "earlymodern_military_accessory_campaign_eating_kit_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6aad7b697bb312590b006d1a89135f73c6d21cad051bd105a3c3d9ff15c59ff4"),
		new("item", "earlymodern_military_accessory_carbine_carrying_sling_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fc8c5c4ff9e23c730025b81da39b0eda2d9237d3ea46a28f81963a046bcffda"),
		new("item", "earlymodern_military_accessory_cartridge_bandolier_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a092cee5f03efb48183ff1c9d179356fafed3fd2982fd54a6d0157c9e800c4a7"),
		new("item", "earlymodern_military_accessory_cavalry_standard_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "425a93daf99d30050db6181c281cb384552fc0680a5e6bc8cc17ac0e821e372a"),
		new("item", "earlymodern_military_accessory_cylindrical_war_quiver_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "30f5583d2141e65dcf0fb62a8143f590db72ece5ef044b61f321e60c17514e59"),
		new("item", "earlymodern_military_accessory_infantry_colour_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "81fe295c14843cb386181d2654bc2d086d41ca7b46142867aa0ea374a89266ba"),
		new("item", "earlymodern_military_accessory_long_gun_carrying_case_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9f863897ac274b6ae34936a9caacd341b887cad356628bf0e8b13b7b6da1247"),
		new("item", "earlymodern_military_accessory_long_gun_stock_cover_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0be3e21e10144222752fb93e20aa63571a7a9c32e21ddb0034363a5c08830e9d"),
		new("item", "earlymodern_military_accessory_soldiers_haversack_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf68d4989c7183623a91cd86731dd1eb5410e2baba49230d59a18954ec148bae"),
		new("item", "earlymodern_military_accessory_tomahawk_sheath_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0d1ef91a161083cb11e75272aa1a7393458d7abe5b494acf0242b4a4a83e834"),
		new("item", "earlymodern_military_ammunition_fired_clay_sling_bullet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a9684c8e0f2972ad9f4e335300744d33e4401158b3e5c3b7b8d762a6a4544c6"),
		new("item", "earlymodern_military_ammunition_paper_cartridge_075", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0b170087346d3e4f3b6ded0d8b8b8105bc5e9478393ff713e56731c3231a21b"),
		new("item", "earlymodern_military_armour_articulated_plackart_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d19b9b2fad8803206e81cb8f8b56c34737ccc58a93489aa80cdc59aa0d049cc"),
		new("item", "earlymodern_military_armour_boiled_leather_peytral_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "de3b3b7298b4030cf102eb654fad68cf3897038347703514ca8f61c6036c2e74"),
		new("item", "earlymodern_military_armour_brigandine_caparison_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8769bcb694e5d211a26940a1a07b36adef03fb2406a6d6408952ae27bf6a0d22"),
		new("item", "earlymodern_military_armour_chichak_helmet_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "35949e7df59f1c317a83e14bb9adb0a52bf7c642bb8b0bd29a2893ba547c9bd8"),
		new("item", "earlymodern_military_armour_cuirassier_buff_coat_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "784806af5cd8523eb1c598dace7715a0ebbffc016ef36ba7d68f4e6b5ddec6eb"),
		new("item", "earlymodern_military_armour_falling_buffe_burgonet_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdde3c9fa86e62969bcedbe652d9415eb7892eed50318cc7ec7466f795cb3e4b"),
		new("item", "earlymodern_military_armour_fingered_plate_gauntlets_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d888ed589085d367b04747bc8a5c598fee0034cbdaee17d884ada5a70725133d"),
		new("item", "earlymodern_military_armour_four_mirror_armour_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d07c44ab1ffb6ed1b17a84839c05f0fa91bd3e956e82575c9c6664f21fb9349"),
		new("item", "earlymodern_military_armour_full_plate_arm_harness_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "983805b404c6e6d37605db7e7cdc4a86730b32c7f5e00dd8b79dc5066cf1291e"),
		new("item", "earlymodern_military_armour_harquebusiers_breastplate_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "69c6dbe51132bd4a04813a0c705db69d968f88f4024a3083acedf2324855b033"),
		new("item", "earlymodern_military_armour_heavy_gambeson_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aad867faaded6b9005c0c5c1afb8a6a0c3c01e80f4369269624b69032b1c2efc"),
		new("item", "earlymodern_military_armour_lamellar_skirt_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "61686a3358f2c3b3f8e880046211f1fab264956e01c239abfa42ce475970e1cd"),
		new("item", "earlymodern_military_armour_leather_gorget_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "53f77d8ba0ccb894ca0fa040f33f32e5f7c537133e8b295adb316accf693ecaf"),
		new("item", "earlymodern_military_armour_metal_scale_helmet_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "553c3d5970441b5914ea46e7f727d25b42cc31a13454cdfa19e0488260fe79b0"),
		new("item", "earlymodern_military_armour_naval_breastplate_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "16ccd44570fb864e0f07cd15bda018775435e6abff16638ee30e2add7abccb4b"),
		new("item", "earlymodern_military_armour_padded_chausses_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8df1ac8e46b50e77a4600be131a9c4a8d07467a6688a0d89a798e6f90d32de11"),
		new("item", "earlymodern_military_armour_padded_fighting_gloves_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "71de74475080a5e5a17e8dd2a6340e8ca84f8bf85b5bed5dfc70758183b325b4"),
		new("item", "earlymodern_military_armour_peascod_breastplate_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9349d406ba7544d2b23c59947bdd7b5170991633aac387ca241f3f63f3cf146c"),
		new("item", "earlymodern_military_armour_pikemans_breastplate_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fdcaaf835d0ea3688aa5015ccdc1620ea88a30136a85fa592d962247db713d8d"),
		new("item", "earlymodern_military_armour_plate_brassarts_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "125907dbbfb31a99fe8f755f2392d267e3517ff3f27010f9fb13d79bcdc28fa0"),
	];
}
