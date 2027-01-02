// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Papyrus_Sheet_Surface", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00979c72f12241a00dafc127b9a3a8f5c902a44a9a57b33f248c9bc4d6c77daa"),
		new("component", "Antiquity_Wax_Diptych_Surface", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "529b0acca26c18eebafc33013d52e51d8ca15a90f0ea9a0b7dbc6df5463c5ab3"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_caraway_seed_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb58b3983d7068c5a3a5e060b7d36126ac91f2419b309820e0ff527f49adebd2"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_petit_four_selection", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "df87bbb4fa621c70cbfb1fdc396eb49c122879c7415f389646fd6e340d7e938d"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_roux_veloute_fowl", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0796892dade0708fba1ced0a4daf6d8a0e726457b3ed5f6c76b8be8f170abf58"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_german_spiced_chocolate_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "06d06f400f3ffbdf2faf5bc5e6b2dfdaf473df053b1253752b9dfe5dcc2d19bf"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_joseon_royal_fruit_punch_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "76ff3ce4bc27c278e683ecf9fc86265c0653191de743968fd9d2f10cf6d615d5"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_joseon_tteokguk_ritual_soup", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "146945f832611c7b6e0b20f0422b01c96cd14763541101b690c538584a345b21"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_kongo_maize_groundnut_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "16b90120c43c837053fce7a3436d5af583610c86e8b758366256ddb1940d9f10"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mediterranean_maize_cheese_porridge", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa61f63330bcf1a6a935eaa8b785824addaba5f89e8a3d72f8b824654b9a11ea"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_naval_salmagundi_platter", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c67963940c1bd20404fea547d15c4df78b0236bedc4bf81c66a198ffa3c8473c"),
		new("component", "PreparedFood_Catalogue_medieval_food_abbasid_bread_tharid", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "df34f258310c6007c585ed199417c67a01c048ea585c3907566036c81093f581"),
		new("component", "PreparedFood_Catalogue_medieval_food_bird_filled_battalia_pie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "11c4c433e7e411a3f4fd63ad6efd2ea3124e782bcc5a2454247bb6b469b995d4"),
		new("component", "PreparedFood_Catalogue_medieval_food_egredouce_meat_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f8876abab12807e8321beffa80434755bb4263d46007bb01bbda19266684709"),
		new("component", "PreparedFood_Catalogue_medieval_food_ethiopian_royal_layered_injera", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab31f564493a5e72caf26fc92bb483feb70e9825d04f4af22db06a2d627051eb"),
		new("component", "PreparedFood_Catalogue_medieval_food_isfidbaj_white_stew", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "34c0f0777fb5fdcd5d46651579c614f144e7007b73ad6f09ed51c15579c333b6"),
		new("component", "PreparedFood_Catalogue_medieval_food_lenten_fish_rissoles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd637e7e18445e01fca80a99068c2b70e4c89f50c7daa72e026254b2795565dd"),
		new("component", "PreparedFood_Catalogue_medieval_food_persianate_sour_cherry_rice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "443ac66574f5c6f25729e7a2055f8d29ad3a5a79ffffbdde57c7a334e1779bdd"),
		new("component", "PreparedFood_Catalogue_medieval_food_royal_betel_spice_sweet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "21a4be76654217f288d91bd1ef37bdc36e56f2d9162a92e0c62023e39dc96baf"),
		new("component", "PreparedFood_Catalogue_medieval_food_royal_chicken_tharid", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3be57e8f27eaf26a9b1ead143781cab52e50b247b84c626f08e031232e0c974"),
		new("component", "PreparedFood_Catalogue_medieval_food_sahelian_army_millet_meat_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5dd0c842d82cea92f35b3eae64ead0ca67da12388754c6936275e1960c1691dd"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_ash_baked_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0de0278691fbb6e6767772f7352fe7ec374ea62f3388e96ffe6764fda9e6afb9"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_asparagus_and_herb_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "334b197eb89f66ef6b76961f01a49a0ff33dfec26f63ec6ee850397572b67192"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_aubergine_and_lentil_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8ee47c5d2a9f3c096f9a315a6225db326e485aad494df161cf498fd65fb4e3c"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_gruel_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87ecdbfba495fc7a3155d00892b10f3d9fd1b3be5f7b9e62cc3e5e2eb5969f67"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_mushroom_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b94fe31f225cabf47b996fb07e8d586de02df9b5fad708826f78fbb07f3aa6b7"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_onion_hash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "380561a2285c55db151bb5341e9a75611237c26fcc79a7c9ab3c897985291be8"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beef_mushroom_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01477c73f597d661124be12bcf06ac1bc521c49655170f2019f6f91a3abc87e3"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_garlic_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8293b0f1a3352e9fa3d3c36e9a60409372e5c42152abe13f05358acbf7c250f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_gourd_pieces", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d34955051c55e2e125cf752962c92eee1c90b11c0a968684922d21c27dba0f0f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_grain_with_onions", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ea94be4691fb9fbb81e07a9e4ac875c85b8a29c2e2839a9354a306fcbf749cf"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_parsnip_batons", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a37ad9c1370091853f268e43df8a46872b05bd05d9a96ffa3472ba2a15311f06"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_spleen", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0b9115add8db884122ad813f310c197f8612f9df9fa81ecd17f083c43315078"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bone_marrow", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3bd4f909c4d4b756edbafd1d436204def43299f0f2a98570e8a3b3446c052564"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_braided_fish_fillet", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc8afd1ad1f4cb7e56d45b1d392b997b226d1d2cc159d24f804391245e575442"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_brown_barley_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d7b05cf89f4e5bf3a72a33a5c734a012200b2fbd03942b8a31df4bfd06c9ec7"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cabbage_herb_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fa76360994999e9d3e41827fc124a2cd2732f83d492026391d2a4d30ee04ae7"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cacao_sugar_custard", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "71b151cb6776b4586f287eccc5cd3b090514a976d2d7b5ea0971fc77e3410305"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_charred_summer_squash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d039ea30c260e980d0297d3adafc336b32d1ac5c25b093eec9cea158390f4a48"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cheese_and_onion_bake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "393ffe18129672f817241e65a23081918efd933ec624b24dd0804f96fc601bac"),
	];
}
