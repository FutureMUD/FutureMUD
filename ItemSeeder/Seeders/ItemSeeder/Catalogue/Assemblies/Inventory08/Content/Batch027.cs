// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "staples/barley_porridge", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_barley_porridge"], ItemSeederOwnershipPolicy.StockAggregate, "817fd9d565dd33665567fb83def631ea4c5443fa15b5c2d23dd0129814f3a2a5"),
		new("craft", "staples/fried_fish_fillet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_fried_fish_fillet"], ItemSeederOwnershipPolicy.StockAggregate, "ebf1c669a4be08d21ca86aaa1e5c4fee28082ead9957c70cc3d4532eaeaa71b2"),
		new("craft", "staples/salted_fish_side", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_salted_fish_side"], ItemSeederOwnershipPolicy.StockAggregate, "da8bb4e570bedcd70e97f8e1b4fdf8e9933037b8d96f374def5f86a1002a6fac"),
		new("item", "adjacent_antiquity_belted_wool_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f29d9d6c8864075c7c73bc711e095b250fea3633a83df9961f113fb13d479619"),
		new("item", "adjacent_antiquity_heavy_felt_winter_cap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5943a2b93a38084b5aecee2849f83c0a6ba7a5da738bd94b4c9557685730898f"),
		new("item", "adjacent_antiquity_priestly_linen_veil", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a084707333abc2ba459aa070f64ef93bb40b23771ead9b216962dcf94c7cd0ce"),
		new("item", "antiquity_acacia_linen_chest", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5fa09d9aee14dccee28fdb24d121967cbd989151bece65e734703a83a9d7223b"),
		new("item", "antiquity_accessory_etruscan_dagger_sheath", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "92720e539ae7beb69f31be709df1488e04e778d21c4cd5892ac742d177cdd3de"),
		new("item", "antiquity_aloe_burn_salve_pot", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "523405b143b5ea6644516b0a37272b844e2d60ce1c9979068a83181122dcbb19"),
		new("item", "antiquity_bronze_arterial_clamp", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "479cfbc0029dd65213c48e31d4ec200dfe8b9b9334d8956ec54ad1800af30a99"),
		new("item", "antiquity_bronze_cautery_iron", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d846581ae50d0d8331ffabfb79f7c1c760609b9ba45cc59f09c72f66f5ed247"),
		new("item", "antiquity_bronze_wood_chisel", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e261415e3635cfa2db7317217ccac365e47e60cc03767b7e575976223044f1a"),
		new("item", "antiquity_casting_sticks", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9aa0ea1ff03987fcbae300d175aca4773cb8c679c0224bb57f9c7ab2d4f3f7e5"),
		new("item", "antiquity_charcoal_writing_stick", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b72bbc7c934c5ac0e455a4058afe10f11caf56df47c659eaf0b611eaf5aab83"),
		new("item", "antiquity_checked_wool_belt_pouch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7fa87f92b5b19e0904d11a544d41df616201a3550a159490a33f74bdd52a6d8f"),
		new("item", "antiquity_checked_wool_market_bag", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "32687e6ae59141b221a42e612796863ad606c995d5eddebe7a45776a4d2d8c45"),
		new("item", "antiquity_etruscan_bronze_studded_sandals", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbc4c70fb3d47df04bac9686142093a13d0811a55e44b206444c68ddb45ddb89"),
		new("item", "antiquity_etruscan_pair_bronze_greaves", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5c4358ba39d3aa6145e0922b798d1e461ed03f6f1e5cacc3b2a64bcf7db2f1b"),
		new("item", "antiquity_fibre_hackle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f547dbc59e0dcfca37d1140491f00ffb19bcbcadc76e4657b300807d7e6d678"),
		new("item", "antiquity_fine_conical_felt_cap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1df2b33190e0644299354f0be5000ecb06064a2454ae11a9ec8b464582a557f8"),
		new("item", "antiquity_fine_full_linen_gown", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "64b4e7b49ea899b1098b29e9deedcc90d0234ae11ad743dc1528957e157490c3"),
		new("item", "antiquity_fine_long_linen_tunica", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbbd569e5f85b0d645f730ddf5da8291a1beb0d073b168624bd6226b7b3d6076"),
		new("item", "antiquity_fine_sarapis_linen_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a075bccfb565466bad8746d7d0bd327be69edef7e66a17064e67cc23ffc087b7"),
		new("item", "antiquity_fine_toga_praetexta", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "74dfcaeef7a0279dd497752ca221512fa06acd6d3fc1aab671b36162f6f6c499"),
		new("item", "antiquity_food_anatolian_sweet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "436385dffe497c031ad1dc7c0d6d35d495917bbe7afe59092258eea4f5446b2d"),
		new("item", "antiquity_food_egyptian_fish_sauce_relish", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f60ccc21290a0264366ccf2be504b20eedaa349a8cc0af6a96619a871ec3db9a"),
		new("item", "antiquity_food_egyptian_spiced_meat_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "09a136997c75f891ba8657ac70e68999deba90eb200cc99866215f1c890628e7"),
		new("item", "antiquity_food_etruscan_honeyed_pastry", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ad038bbedfe7c97f1aea09d2aa6a49dfe1713801f56eebd87a507c0a0e22715"),
		new("item", "antiquity_food_etruscan_oilseed_cake", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "63c11e6582964074173aa65648fa8a89f1e6b9fee23e2b06c552f3f2992ac40f"),
		new("item", "antiquity_food_fermenting_red_wine_amphora", "antiquity", ["antiquity"], ["item:antiquity_food_finished_red_wine_amphora"], ItemSeederOwnershipPolicy.RequiredRelationship, "cb767c4f09aff9d45795f3770d162b9e5144a336c42360af3302def1e235b3f8"),
		new("item", "antiquity_food_finished_spiced_kumis_amphora", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1121877c4534b3f50154048d4bf842af17b3ed72577866e05cdf742ec92aa7b8"),
		new("item", "antiquity_food_hellenic_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "128a5f98a1cafba745d93d6a62340839d3b335a9a515b026b9eff1bad64dcacd"),
		new("item", "antiquity_food_hellenic_pulse_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5593ceb642554c4ddd9f56e5aac5df8ec2fe0e40ce8f689b3abf18ab6228d1e"),
		new("item", "antiquity_food_kushite_honeyed_pastry", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5cde662f890e87b7ce6666bb8664a56d98f44ee298992f4fd16a97952d2a7455"),
		new("item", "antiquity_food_kushite_oilseed_cake", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1da04f01e42b04a5ba62da00989179b56e4009a8cbb248b1b78ee804e697115d"),
		new("item", "antiquity_food_prepared_fruit", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d05a8d5b00ec9a444606411080bc3a0a8813da8843d7d54f8d10972afb54fe4"),
		new("item", "antiquity_food_punic_sweet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e820d0f76ffa58efd2781cecba85eef3f982a882382c651c23600e22cf14466"),
		new("item", "antiquity_food_roman_honeyed_pastry", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "41e346d7060611c020b7b8d44f1f6a7cc1335c88d61ed8ae35d8a12a2893533c"),
		new("item", "antiquity_food_roman_oilseed_cake", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "502664c90fcf9a5a9c39e5fa511ee3d6e433bb005d4e2a8ce7e01fdc9c652eea"),
		new("item", "antiquity_food_salting_trough", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "67cd9e483e1219b15ba50ba5b359b081e0e16c87b4863f96d885b1736fe852d6"),
	];
}
