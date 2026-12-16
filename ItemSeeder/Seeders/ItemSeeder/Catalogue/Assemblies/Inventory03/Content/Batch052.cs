// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_trade_lime_powder_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0b80938d747e1443f8cc4412790f2bc01be627eeaf6290512173661838117db"),
		new("item", "medieval_trade_scroll_shipping_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3dcea016e9434c9b7cf6b96f51484772f517e3585192b86756759875bcbe0c7"),
		new("item", "medieval_trade_spice_display_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d38018e00594507cc9288bbe047c7ad8a9fe412df872bb3faf414ab35eb3c61"),
		new("item", "medieval_trade_wax_block_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "78ada9ad89a7783ce9f03f16e8242fac0596d58f9a16c42b6bc34695c53a3c44"),
		new("item", "medieval_travel_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc6044e230ecf5b0523fbd93a1a78bfc4986b7a486050abd2b5d515e9c19fa72"),
		new("item", "medieval_water_east_asian_bamboo_spring_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c10121a2d8b2cdce82dfe06589c530fa5ee15bffb6eaa7f994ea7f809ed41875"),
		new("item", "medieval_water_islamicate_ablution_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0672c8273a7ea116244799f0693e3f4beaea1d493c85eb0fcccdf710fbc46ba"),
		new("item", "medieval_water_islamicate_sabil_cistern", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6113e1afaa4b3cad5566a73d66311fd6b0ae631ef51068453871c963209199c"),
		new("item", "medieval_water_oak_bath_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "14de89786483984d62f46851f7661f6e598a51e39183e45f7339180993615d81"),
		new("item", "medieval_water_pine_plank_bath_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "77bde81fd3c4ba3eddddd51e2dac2fa75ceef235451d657d35660ea0c94891ac"),
		new("item", "medieval_water_timber_spring_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d6afac31ba9f84d8a360adc10e2f6fd393b4b6c58298d400972c88aaaefdbd3"),
		new("item", "medieval_wool_brat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b23771af85a9980359cca161721587547d0b9f65300f814f759aaaddfeb7dd0d"),
		new("item", "medieval_wool_work_pellote", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eee3c384ce5724b1bf6a3584e2279c8350b33c2dcc7ab111b0e51577ff7c4872"),
		new("item", "medieval_writing_blank_parchment_writ", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "928728377eb5800bc24cfd9ec7b1f6c8c1f8e1fb8c0ba371ddaed875548ca7f5"),
		new("item", "medieval_writing_bronze_pen_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "42b6baf353fbb0c48a6a4bdca56e638a4e351953148efcc1549d8f1fe15fafd8"),
		new("item", "medieval_writing_loose_scroll_label_tabs", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa913aa182e51e274c1fcb31ea0fb4477ea27fa1a96130c00010db4c2e0bd65e"),
		new("item", "medieval_writing_parchment_pounce_bag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1b21422ea97b1d609b67de0b5ddddc1ee1ade33d7e4a62102a8bbdeda5556e9"),
		new("item", "medieval_writing_plastered_ostracon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbc526a73aa21225ff56f1b6a173e2680422c84a94643ca52012a800b5c26734"),
		new("item", "medieval_writing_qalam", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "66c92e4de86598631dccb454cb4358a2e70bf21ea6112b52e64f4c44bfdd1e53"),
		new("item", "medieval_writing_rag_paper_quire", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b496d0614973480353df37bf728900b9ec213a3340ae76dc4b0c8e11ad86275"),
		new("item", "medieval_writing_scribes_sloped_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c94264672af03adfb5891c9a57f3233ebea914280481381ac966ba99b084119"),
		new("item", "medieval_writing_sealable_archive_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "876ee80ef3ccccd05cd7c3a9a5e3fed8c1066eaa810211f6bf49e725154fd157"),
		new("item", "medieval_writing_sealable_palm_leaf_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "424e3139aab2f2e9b8eaf8d9cdd3531b452f7a4026be24db4adf50bf5467202a"),
		new("item", "medieval_writing_sealable_parchment_charter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6175e7f59325cc026251809929d89077334cdb88f24793e8c802d8e6d60aef02"),
		new("item", "medieval_writing_small_archive_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fef0ac6b1ab242ba2f3cdb60a40800e6d77107f46fcadf26b3eb13921cf884c9"),
		new("item", "medieval_writing_watermark_wire", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4959a7280eebeba6c12ae2c92f33389261a4cd518fd4d6ecb9ee35b651ac17a"),
		new("item", "medieval_writing_wax_sealable_document", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2b8423d6c6bc7ae01185b3a43d950bd89cd9b23e15f77e2e6c87612935136e8"),
		new("item", "preindustrial_door_hook_latch_71", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3948f3f43ecd7ffcb11b8ea6c17fc3eb74d45e4e5d4c932202287f7643a622f"),
		new("item", "preindustrial_door_ring_key_80", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f8b556371f2dfc21467dbdcd6602f42fc3bc22b8d7c338680e4adea1a82ebeb"),
		new("item", "preindustrial_door_screen_20", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a307a3faf54329c4c5b41495ef7d78dba8fd89cd9a94c0e8e84e11be55b2247"),
		new("item", "preindustrial_door_shutter_47", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bba121493e0db0bb073568f99f5d9f80cbfd18aaad40ae666bbbc5506fedaa48"),
		new("item", "preindustrial_door_strike_plate_87", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a07ca50876cd11e6dd874bc7351b9b2e1c6fc7418af058bbd46f2ebaf6cad429"),
		new("item", "preindustrial_food_acrid_burnt_grain_ration", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a80be3ddae23a861437e9366087c98160e1c0d20f8ca1ea9b3d3577bf721da7"),
		new("item", "preindustrial_food_ale_soaked_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "db5c417a5af3f17d8e84404e048e799132c3a50934c9d6803b0c670518a0163b"),
		new("item", "preindustrial_food_asparagus_and_herb_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cde1d380c0e8b56af7f7aa395326841323d220b0d8b4b6f0caa3d33d17ba6569"),
		new("item", "preindustrial_food_baked_squash_halves", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4edb7d972468d1be15d3797f723fb6615521645795aa44b2c97e159641136b2"),
		new("item", "preindustrial_food_barley_garden_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "225eb85cc9ada1c65b1d2bb408e6ca7d86b3a155488a375547d8b9b4f48d9d18"),
		new("item", "preindustrial_food_bean_and_cabbage_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "63261168b59f77c63ebff0529fb4994de2099d6b63a275d63745faa208de609f"),
		new("item", "preindustrial_food_beer_mash_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd0b00a481e9e314323e4f8fe94cf22c8c419fdfdd6547899d8d9086af4b0145"),
		new("item", "preindustrial_food_beet_greens_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a70fc23f13b8c804f32033d9542a2af181b457028a9ddfc359a9ee5aaa1e4cb4"),
	];
}
