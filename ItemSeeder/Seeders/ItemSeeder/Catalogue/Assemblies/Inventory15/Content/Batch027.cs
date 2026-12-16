// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "household/preindustrial_latin_altar_bell", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_altar_bell"], ItemSeederOwnershipPolicy.StockAggregate, "57f29f6270511ed5244d588f3de98819b69c944acad5d2965b7c448240c92cbe"),
		new("craft", "household/preindustrial_latin_coral_rosary", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_coral_rosary"], ItemSeederOwnershipPolicy.StockAggregate, "0fad16470941138bf57743c6b2bd48f2a095f11a58d2577fcfd5b2e2ea8cbc76"),
		new("craft", "household/preindustrial_latin_corporal", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_corporal"], ItemSeederOwnershipPolicy.StockAggregate, "770bf37902d171674a04317ebfa33a33bcb81244b0f77b7cee71598d3a1f2792"),
		new("craft", "household/preindustrial_latin_pax_brede", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_pax_brede"], ItemSeederOwnershipPolicy.StockAggregate, "c399ee3645eb18908d5053aa65881ef30a06663805f7e017b732701aa295ac99"),
		new("craft", "household/preindustrial_latin_pilgrim_badge", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_pilgrim_badge"], ItemSeederOwnershipPolicy.StockAggregate, "1e5a365963635b7b77db414a61048b637b8dc80aa05402ecd59c43df7196836f"),
		new("craft", "staples/famine_husk_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_famine_husk_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "15e5a31f92906971908cbd34871bd380ae41c75b3a71001bab3801bb69fac441"),
		new("craft", "staples/grilled_fish_fillet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_grilled_fish_fillet"], ItemSeederOwnershipPolicy.StockAggregate, "580a716ae5bb624b425a4288b52f7da4e45ee4e4e21f65fe9abcecc4ea7809da"),
		new("craft", "staples/lentil_and_mushroom_stew", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_lentil_and_mushroom_stew"], ItemSeederOwnershipPolicy.StockAggregate, "7aa9b7b2be129bd6cbd57768172e70f398561a9b55715712a2fd04018afb67d9"),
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
		new("item", "antiquity_food_finished_red_wine_amphora", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b0a2c19e5ce277d1fa78df7f03d8dc77c08d1c0ead0269f9d06ecff4fee241f"),
		new("item", "antiquity_food_germanic_fish_sauce_relish", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "163e91d88bc12f3ef2280387c84e1a9c55be9837ec0a10f1f632654cb873c7c6"),
	];
}
