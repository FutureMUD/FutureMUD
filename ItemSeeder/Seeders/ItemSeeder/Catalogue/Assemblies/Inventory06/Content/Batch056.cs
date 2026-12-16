// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch056() =>
	[
		new("item", "preindustrial_food_steamed_bread_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8cdc4973364f78fd46f69daba4007101f50bbda5212091fd5c937436f67aec87"),
		new("item", "preindustrial_food_sugar_crusted_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb9309e8f096e713ca7bf08552adb212f7039869593d0c1ca103b866e449eabd"),
		new("item", "preindustrial_food_thick_mutton_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d72435408f2df574c75700336930a8a829b193c70fdea8fd65937dab06bf1ca5"),
		new("item", "preindustrial_food_thin_ration_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d202fb92a0aaf4776013503e1ed1970d7076900a019335118640afd728e6e715"),
		new("item", "preindustrial_food_torn_dough_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ed849874822a370c6892801f733e8869dddcf6bd1068d7b617573074bf46325"),
		new("item", "preindustrial_food_trimmed_meat_for_drying", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df99a245ada4162e2a06b7736fecd8150fe13c7e15c2124512cf386859ad9a50"),
		new("item", "preindustrial_food_vegetable_egg_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "56f5d6f61f95c5f36e5f66aaba7e2dc023530d8015b3fe9a1c4eaf8025059062"),
		new("item", "preindustrial_food_vinegar_carrot_salad", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e022f766d90e16b678486374f2d3a18cf0259e26355f589b07f078d5ee2d458b"),
		new("item", "preindustrial_food_vinegar_glazed_turnips", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb1e76633536404a2cf3ae12b8004c7beb82add599783c43bdf5b4865cc80070"),
		new("item", "preindustrial_food_vinegar_sopped_ration", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec268d0dae25d0ee4d561d4392dcec746c93a6a6f9ff9a6c80e382d3dbab7e6d"),
		new("item", "preindustrial_food_wheat_berry_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf23a2d6af3a340e3300ed3e731694f359073d744d942d260e29d210e7a170e6"),
		new("item", "preindustrial_food_white_bean_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00f5006357a0e056fae82c4f0ef7f58d47b406ec9d8ba508fc50413930e4e125"),
		new("item", "preindustrial_food_wine_braised_mutton", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5fb48d76f80ae3521777c04f339d80cef9749a019f8f4c17c631db01bfc1182e"),
		new("item", "preindustrial_jewellery_armlet_47", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f9d26ac4965a413a6821dc7179016672dfdeca5f5ebeee1e361b7b5888d0cc2"),
		new("item", "preindustrial_jewellery_torc_19", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba25a2a0747f675efd048345e16c3c7e2d468ffb0a90b60cc0730412a07211df"),
		new("item", "preindustrial_kitchen_screw_press", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3c018e27ab96c0bbdb521c0f48c1d774522529dc27d938d48f3d5df9a043429"),
		new("item", "preindustrial_latin_paten", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07ad3291a7f38b1c5f7a79953bb59113710865308ab2dbc86337288d2a1c7cb3"),
		new("item", "preindustrial_latin_pilgrim_badge", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "811b04449c58aee0127a2e418ed22b319114d2ed996e12acfba13335d830eafa"),
		new("item", "preindustrial_leisure_draughts_board", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea2e7b4b3a57a79a3c0a7649538eb7a0d15911527c229132178e33de7c0d98b9"),
		new("item", "preindustrial_military_support_fine_display_armour_stand", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c09600309f0849d0b77e5281ab9ca0f3cae462cd433b21832d71eaf32cb922ab"),
		new("item", "preindustrial_military_support_plain_arming_belt", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ab7c4ffc421e151fb0b9b826e8c025356fa123ccff2bd7c42aef41ef923da1e"),
		new("item", "preindustrial_printing_broadside_sheet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e65f641ba38287bc7044bd1ba3c2f4ce3cc4ec323b65ab00dba4e2766b86dcf"),
		new("item", "preindustrial_printing_printed_map_sheet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80b4f0d8a9498797a7c1da3517387d139a9f32dd971cc5410e41e471596570bf"),
		new("item", "preindustrial_tool_adze", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebc539237a2ba6728f3de7d0d6a183f9424d1fceea7a7a0b71f5fa2794afbfdc"),
		new("item", "preindustrial_tool_ball_stake", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "39a0008f4afd8ff1eab10bd2575ec0700ec28aa13bb0de0b0d8a4cbd069fa50b"),
		new("item", "preindustrial_tool_coopers_adze", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "35702b3eb4d69162c94cce97b15ad93fa09313a77e2f20700584d66348343420"),
		new("item", "preindustrial_tool_felling_axe", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a641ab9177d3ded2959ac3476726d4648f0d19a989e6b9d8f6b2d5171587bd8"),
		new("item", "preindustrial_tool_press_mold", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d74935ea2aaad5aa7456cf0bdea823d36ea36fc5ab58a5c9ad1be39d8b80739"),
		new("item", "preindustrial_tool_slag_skimmer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bdacaaf188016f72d76ad5a2c88ae46ebaab7f4492563ed98f4d888018427577"),
		new("item", "preindustrial_trade_ash_lime_bin", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f74b9e5625ee1fc3ec57a6d83d533160f43d14473f174c7e6a5bf3ae6cbd644"),
		new("item", "preindustrial_trade_cedar_trade_tub", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d57a8a4f487e68e9579140f41a67d0624ca7a7ad9bfc0c959ade5c434c373440"),
		new("item", "preindustrial_trade_nail_keg", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d663b1cf88418b2fedb5cf6ee6654fff66ec6eb515fb57f733df6986741dfea"),
		new("item", "preindustrial_trade_oak_plank_coffer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08230a6666c4cf1319ce456305d0718099f7b7cbe71e5ffad9c6bbb75e12e915"),
		new("item", "preindustrial_trade_pine_wool_hamper", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1c73ef4b94f9c7715c2ba915f1ef22a26395032710859d9302b216df18e4118"),
		new("item", "preindustrial_trade_rope_coil_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a854e3033cf60a1f56623cb1db7105d20256761e236fe97af5d789acf531879f"),
		new("item", "preindustrial_trade_rope_maker_hemp_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b772aade3266aedfecd679d2d34afb466c32607519a5b398428c05c1f7074f60"),
		new("item", "preindustrial_trade_spice_sample_lockbox", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "115cb57bc91d3b604feb4355b8564c4a6acb3bc0246b2bb639d131882d63db84"),
		new("item", "preindustrial_trade_wax_block_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6103a1ed62111e466d75a9579c57df41e00cec7dd6e55c34774d6710bddceaca"),
		new("item", "preindustrial_trade_waxed_canvas_spice_sack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8fca5ed0d44260b3deeb4965b21734843ee8b41444382f27abb86b32b2d2367f"),
		new("item", "preindustrial_trade_weights_lockbox", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c61336904dbe755cd55c7f400c6cfd9cdb8270ee63eacdda68967ad3677f79fa"),
	];
}
