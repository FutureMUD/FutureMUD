// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "household/preindustrial_household_winter_blanket", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_winter_blanket"], ItemSeederOwnershipPolicy.StockAggregate, "708165c33b50effa68f9776a0ceee9601aff93eb5287abda5a31a972630fb1c7"),
		new("craft", "household/preindustrial_latin_altar_bell", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_altar_bell"], ItemSeederOwnershipPolicy.StockAggregate, "cc4392c5dfc5cd89a491c540c709e69d9f85581285ccccfd6567f69dac4a538b"),
		new("craft", "household/preindustrial_latin_coral_rosary", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_coral_rosary"], ItemSeederOwnershipPolicy.StockAggregate, "cac87f125fc16b7b67cfc42df24a63c78fd01853d67b3f2e4fa2db3b247ab9e8"),
		new("craft", "household/preindustrial_latin_corporal", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_corporal"], ItemSeederOwnershipPolicy.StockAggregate, "7e42b80ca0bd5ac24d3ae07590ac137d9a923357f86404baab2317dc3d60b587"),
		new("craft", "household/preindustrial_latin_pax_brede", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_pax_brede"], ItemSeederOwnershipPolicy.StockAggregate, "ed004d3c280c7a515a7dd8939c0fd0b62c8cbb89e7be001eeadeaf982fdc0e55"),
		new("craft", "household/preindustrial_latin_pilgrim_badge", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_pilgrim_badge"], ItemSeederOwnershipPolicy.StockAggregate, "92ef3ee1915778177ef69f20d6b0c88800f8aafc606d59b4206c39b23ca02749"),
		new("craft", "maintenance/wood_chisel", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "12ca03a201464b0c7d64241ca7d43a8b2f8ff3d661e4eeb099ef2bfd095f4fce"),
		new("craft", "staples/famine_husk_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_famine_husk_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "1e571b0e0c858649e7d50ddd90b29de8d4dd4f0b540858d62122e9ca1e39c5ac"),
		new("craft", "staples/grilled_fish_fillet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_grilled_fish_fillet"], ItemSeederOwnershipPolicy.StockAggregate, "6493cacc3f392ce9d2fb782fd2888c5dce7ce87bce60545012e84e6818f5a047"),
		new("craft", "staples/lentil_and_mushroom_stew", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_lentil_and_mushroom_stew"], ItemSeederOwnershipPolicy.StockAggregate, "dee84450f8ef92f88d406e66858b44da4859e4324baac7d5d65fff093c1643ef"),
		new("item", "adjacent_antiquity_banded_leg_wraps", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c87a3e092d4c2924a5e63c91de43ffb412ba37b8211ee30eae7cfaa99a4ed54"),
		new("item", "adjacent_antiquity_fine_banded_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "886538dfa20eb8519d870c4817b21c410c36feffe43b062dba2a7080751470ea"),
		new("item", "adjacent_antiquity_fine_patterned_wool_robe", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2d94ac290b0371ee62de3d066ec4c2aee59b2634eb224a0b2252024cac954a2"),
		new("item", "adjacent_antiquity_patterned_riding_trousers", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "20f4fb693c1797dddc6d6d319aff2175e3e94cadee74ca66c443c5b6fc22051b"),
		new("item", "adjacent_antiquity_wool_wrapped_skirt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3251c37cabd1f8ef2bcdf6a84f0bbfb3bb15c65b8379f56bffc4da6968d0753"),
		new("item", "antiquity_accessory_celtic_decorated_sword_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e96c7afd0d7bb154f2cc419ff516355c0365632e69ec5ca0f307bc5ed05bf6f0"),
		new("item", "antiquity_accessory_hellenic_xiphos_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfe905b5273523c17797ff6b5c00efdce17606afe167decb47f415c08199507a"),
		new("item", "antiquity_accessory_persian_gorytos_quiver", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d7e8062ca9ab8ee276537bad6b998b73cce89d4808218259ae87fae364f58f60"),
		new("item", "antiquity_ammo_kushite_cane_arrow", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "00b7e14ace9142f97a57d55cc4a7ea7ea002ec06dfe2add551c7bf25a8f7c5f4"),
		new("item", "antiquity_basket_knife", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ce4627623f47cd5d91e94470aa0034b6d82364b2f01790722f434306f79316e"),
		new("item", "antiquity_bookbinders_needle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "37f9f594746482aeaf492a81d59819c6ad813643a336741f3815b956390f12d8"),
		new("item", "antiquity_bronze_household_figurine", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e31cddfa79d90e939bb3219f6ded537e73f417ac8d45e5d251df8d158303a8e9"),
		new("item", "antiquity_bronze_leather_gouge", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "82be41209c37b27cdb09f4e14b3e69acd66cb2a1f3de0c936b3d95dd574f4231"),
		new("item", "antiquity_carved_prosthetic_foot", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d62c12ca02b02919c7970606c6ab9477ac681df7c9f3cd57ec5e14636fceb32f"),
		new("item", "antiquity_cedar_scribe_box", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a98d333ee371650d4cf50c8c797ab0b657def8961412d2b48a037910a2f32c4"),
		new("item", "antiquity_cedar_trade_casket", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f446a63e2f9e8dd5d178770f0d21ab2539f086519e9d79745ae923c6ca2a207"),
		new("item", "antiquity_celtic_fur_lined_war_boots", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "505a121cbf912b1c109bb6e3fa7752246934a1e7085d2d331076b84c46277680"),
		new("item", "antiquity_celtic_leather_war_bracers", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "93b31ff024c4bb2d1b1fa24aac7560793e6345c1b9918914dcfd616b3e69e415"),
		new("item", "antiquity_cylinder_seal", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "33dc82cc9a4e863fc6b1885befb49ed391c60185933b47f9691777b06034e17f"),
		new("item", "antiquity_drawered_desk_chest", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "80bda20c5a3115761328839b56268d413699542334494ddbd9c54c04cebe22af"),
		new("item", "antiquity_egyptian_linen_corselet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3071c7bde6a426fdd83cc7adde14bb5d78ae27edea1b6890ed5b6f9e3488da9a"),
		new("item", "antiquity_felt_nomad_bundle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a019277146c409d60329856b411325f85c33a4de3ef3efb559ee732333107129"),
		new("item", "antiquity_fine_banquet_couch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "833ddfe9bcff6a9af9ef60bf4a01afefd164e9cd883d68eff6e038d1820b14cb"),
		new("item", "antiquity_fine_embroidered_hanging", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d371929f531bd07f7fa8bcd750593e363c315512750680d522b5537bcd85fd9"),
		new("item", "antiquity_fine_full_wool_himation", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1fab54dec6f84b968d149ce77fe5bd7b83013a58cdf3e102f81a4886fa261e2"),
		new("item", "antiquity_fine_pleated_court_gown", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f375d3491f1b9db10bbec7f64cba68c35bfbbb617f656f48056eafbbf42c3a1"),
		new("item", "antiquity_fine_pleated_kalasiris", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c12b1587c5d175c69b13d53e779c6ef48bf1899d7195a4a55c60f0e4821c354c"),
		new("item", "antiquity_fine_ritual_wool_peplos", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "03493f0d056b376588c6b4ad840e974b16fc3db283ccc6df2094823c6d743fdc"),
		new("item", "antiquity_food_egyptian_pulse_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f39c85fff61b2715467db17c6fb151ed07d3869e78c6109c5025a08fcbaa639"),
		new("item", "antiquity_food_etruscan_fruit_platter", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0948e5f9b6dc51b696f05f508ca5b9a2f8434709080fd3e8a55d60e639790a9d"),
	];
}
