// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch060() =>
	[
		new("item", "renaissance_furniture_rse_side_table_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5dfc25c6dff948143433fba9f56c466398e152f7d26c9100568902478bcb0d6"),
		new("item", "renaissance_furniture_sai_slant_front_desk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d944f2785068eeb48a751d4f68c1b9c412540a94ffc3357902b1c0ddc71119ee"),
		new("item", "renaissance_furniture_sai_vessel_display_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e55e22a34ab68db050e9d52695a067d35d9487f4a22014966e2e3ee7866c5bdb"),
		new("item", "renaissance_furniture_sas_large_storage_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "62ff73ebc27a2c511ffbb1587c53b0b05846b4d7b2519046828b3b5d7a09d4e9"),
		new("item", "renaissance_furniture_sas_offering_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9bd98c937cd97f7c9f74fa9fa60f6913c35ac70e84b07d4269cd61df966dcd0"),
		new("item", "renaissance_furniture_sas_scroll_display_cabinet_02_lockable", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "97be3f3fc71328dae2ce4153bdc585503b29e1a2e691c15dc4bfc6a0b13d7d7f"),
		new("item", "renaissance_furniture_sas_tall_drawer_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0712ba3f161ca7ee5c7f0c636a7e785fc5d05c67e74ebdacf844999a33472786"),
		new("item", "renaissance_furniture_shipboard_purser_bottle_cradle_shelves", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f80fd778ab92baeaf414d79ec26817881ed6b6af0ef2f4cd1c5155bc98d5381e"),
		new("item", "renaissance_furniture_shipboard_purser_mess_table", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa444136c88bfb35a99565ece454c7edb371184fcbc6b6e712798fc4021afe95"),
		new("item", "renaissance_furniture_steppe_caravan_bedding_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6653636d28b14291e3d6580c85572fc8deb84cf79abe2c289d79ea7f6368152"),
		new("item", "renaissance_furniture_warehouse_dock_cask_cradle_rack", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c824118cb8d904d9dde987238337d44ae1c985b5a861858ad2f155d31776f52e"),
		new("item", "renaissance_furniture_west_african_court_storage_hamper", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9a6088f032c9750a4593b2b0331dfa495bd0a180401b80e354e3bcaa576bc70"),
		new("item", "renaissance_furniture_western_counting_house_account_cupboard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bcebcef7f69b14967d249734fdc0e7a86ac31a55acd401713746270beeddb557"),
		new("item", "renaissance_iberian_canvas_deck_smock", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4159b1d038062b61b706a9960c628541bc3eedaad8e11b12a137e445c2dfa320"),
		new("item", "renaissance_iberian_full_shipboard_breeches", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb4bfc464a150a0784ff048e2ffbcb9c9242b76a35a3cb08dd03d37c6a59769e"),
		new("item", "renaissance_indianocean_sewn_wrapskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "606e9fd1a756d66e17127c89121d8a06ba32bb65939dbd2543bc653fa4375966"),
		new("item", "renaissance_institution_academic_robe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fcb19a0d1c8bfb1bd16cb3fab371d68f1e78e33cffa2ec6d234e418933aa9ec"),
		new("item", "renaissance_japanese_broad_sedge_travelhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2518190be413faa01ed23b81f4fd6c4dcc6ea477f7ab0fe968895653d39d80c2"),
		new("item", "renaissance_jewellery_aca_belt_ornament_466", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "642c77ed66737d3f69fb4f566e178c0c8bfde503d9c1f7231e6ecdd52c29d702"),
		new("item", "renaissance_jewellery_aca_chain_necklace_455", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f56edda7dfdaa32e01a2fcf00a517f0e682284803b5d7cbdfa088ceab33325c"),
		new("item", "renaissance_jewellery_aca_ring_451", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "571db1fd677f54fbac939076f5eafdaec12a7a856e7953807462a80c46902865"),
		new("item", "renaissance_jewellery_aca_temple_ring_468", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2001ad0436b4647f857a6a3e955e64f0c16e80a362c69e52dd81d1f08a6791d"),
		new("item", "renaissance_jewellery_and_prayer_beads_621", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fdfd46779cf263eba9e38387a99914b2bd8672a979674de8f85669f0a381ccb8"),
		new("item", "renaissance_jewellery_and_torc_619", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2bf5a0463411257ca53889a5fa55c823ff80ecda0592718a1536b9ecb045148"),
		new("item", "renaissance_jewellery_car_armlet_637", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "86562aa9f6736360e84611fef08694b5d7181ddcdb820e84d8cf415102adc033"),
		new("item", "renaissance_jewellery_car_torc_649", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9ea09bb4cf70dc315d1f70527db09d9607553b3ee91f3340df11993bed90cf9"),
		new("item", "renaissance_jewellery_cef_prayer_cord_144", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf5e5d36e8a2db887e3f382109dd70b107105a266f3c1917e3b842e19b5ba214"),
		new("item", "renaissance_jewellery_cen_portable_panel_89", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "957081251ba575c1844b1d7115befdca600a883db1de213160a14598e890cb6f"),
		new("item", "renaissance_jewellery_cen_scripture_box_86", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d03a98beee6140642a8aa239c4c44ea78fc2353ea13ff10bc1304a271d535cd"),
		new("item", "renaissance_jewellery_cen_signet_ring_62", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "71ce80218f6699e6c2c0e162777bc69d331a897287b65137bdfc24a80fac0378"),
		new("item", "renaissance_jewellery_col_badge_707", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09b798603cd5f1669c9f3f9764256839c264a988132ecb574c3106bf569e6fad"),
		new("item", "renaissance_jewellery_common_bracelet_156", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b50b41bcf49a6e0392136735df69fa0f5a777bf143a52df177a09f88077edb3"),
		new("item", "renaissance_jewellery_common_bracelet_66", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "873b492fd65be55e26b2b847c67b0a9f705989caef4b66b2659a15dbb863d6a2"),
		new("item", "renaissance_jewellery_common_brooch_70", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e812977a96076abce01db6cc93ff563ad54b26e26e47095921915b43136cc22"),
		new("item", "renaissance_jewellery_common_chain_necklace_95", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d34118015a04db47de8930766336e56dc6438b4a3bcf3c54ce54393ba7c0cc42"),
		new("item", "renaissance_jewellery_common_hairpin_102", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3951ac146a39cef563cb661f5a76067549088c8a4055682dcef2b7a66168b962"),
		new("item", "renaissance_jewellery_common_pendant_123", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01595e464114139ec9a452a8c72df8cea28d8cb5e427ba86592b9aebed1f2f2f"),
		new("item", "renaissance_jewellery_common_prayer_beads_201", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f346605bbce7865189ef908814f581549db61d978457719b77dc27b29e0a73ff"),
		new("item", "renaissance_jewellery_common_processional_ornament_90", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5be808c3013e25e5b428973984064d0b8bfc05116802f53ff0c320707859d5af"),
		new("item", "renaissance_jewellery_common_temple_ring_198", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9af39ce5181a84b67bf882155811380a0047682cb052aec795ed8f6ac54ab4c"),
	];
}
