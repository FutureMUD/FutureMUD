// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch059() =>
	[
		new("item", "renaissance_food_iberian_cream_filled_fritters", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b96c1b23eddf8299d4fe9aeb704f5cce3fc41f105b0fd3949b9640952eb8512c"),
		new("item", "renaissance_food_iberian_shipboard_escabeche_pie", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ce6ad4a50b0a5f5167fde0f63e2497186e6e7b0f705008b18cf4e47d92d60b8"),
		new("item", "renaissance_food_italian_artichoke_torta", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "891b92201bd4dd8218996ca1c7e08e7cb1ffa8669eefcb5d4b9f810f90ae5fb8"),
		new("item", "renaissance_food_italian_baked_vermicelli_torte", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9aab840f2ef23052406ba1c3cb06c1f71a7650361584f10f4ff383bf158b436f"),
		new("item", "renaissance_food_italian_quince_mostarda", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e9db5365cefe75d61c9a7b4457013911ed1ab14abee5bde1ff0c4d8bc25e1c2"),
		new("item", "renaissance_food_japanese_tea_ceremony_wagashi", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd65d6a89da6ac4e3219de9f567b2381ccbf6ecd75b5b63eccb5a0792ce88403"),
		new("item", "renaissance_food_japanese_warrior_rice_ration_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6182e654b2a2872a73a950ebcef389159ea1f9e5035ae8895e1c9445ba883171"),
		new("item", "renaissance_food_maya_cacao_honey_tamales", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "734b8fc536ce46790027b06924da580a3d977a1bde68379723bd7ce852bef11c"),
		new("item", "renaissance_food_ming_knife_shaved_noodles", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0783f4ac66f0982c17ef717ff0502d1e39d6ddda14db1da1c496d4c9d5dbfd01"),
		new("item", "renaissance_food_ming_lotus_root_stuffed_rice", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecd20338a0b18638331541cc456ce5cdc0bff79f362093abea76769d08368e29"),
		new("item", "renaissance_food_mughal_silvered_almond_sweet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23cf9bea3918e7cea1f465000e8023d4bb04201681fb594c3a8276faa55f9cdf"),
		new("item", "renaissance_food_unbaked_torta_shell", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01e1a9b090dc8d5e7a901e8fec1085be5bb014a93d9247e49e21b82381966e9e"),
		new("item", "renaissance_furniture_aca_textile_drawers_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0be2d88531d26259afbf8b58dfb6f63b0702517745d1ed774d469b1c4b2f325"),
		new("item", "renaissance_furniture_and_folding_side_table_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a6d53c6c84bda8db90a68cc30485e94392197214d2907ef8d3513362642e175"),
		new("item", "renaissance_furniture_and_shield_rack_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "31fb8b93d663ecf56651f40d3a59b74b42f8f384b658199353b2ac146ebbb422"),
		new("item", "renaissance_furniture_car_stepped_display_shelves_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af1309de67f374797f648f302989c1323beacf6e85217e6d65496ded3152907f"),
		new("item", "renaissance_furniture_cef_lock_fitted_armoire_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "89dc24d3b1b252071f98ad10cfef2a4d00c2a8eea30c99f03191b51bb119eaaf"),
		new("item", "renaissance_furniture_cen_plate_hutch_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce89b8f137955162c47508e62066588ebd43d4f98b7092caa8e436eec7002d75"),
		new("item", "renaissance_furniture_eal_side_table_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "34c4670f193aadd6808762e913748d0d5f1f559511bad1b78c4dc157ff89df17"),
		new("item", "renaissance_furniture_iba_clerks_desk_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "85dc9ce87c94dbdfedc9c03f4d0a92869ac20dadf339013c254fe2195d3d0cd9"),
		new("item", "renaissance_furniture_ind_many_drawer_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "50b0801a15caa2e3afe952cf778942ad34d109b48acfd472b6689277fd467a7c"),
		new("item", "renaissance_furniture_japanese_ryukyuan_display_shelf", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "15c1520872e899f51e37de72d31654efea012063b9b451a082c66c4be548a9d5"),
		new("item", "renaissance_furniture_mes_folding_display_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "64df5da1800bae8e13a5a013f4b71f931ed6e0d2093c0cdb13df0cdcfc7edee2"),
		new("item", "renaissance_furniture_mesoamerican_market_tribute_bin_wall", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb00118ce8d989df5a9ce93754b494dce6a41280e5eb2228ec87e3ec239a5ece"),
		new("item", "renaissance_furniture_ottoman_bazaar_low_service_table", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9e8539d8bc5f05530e151db0c13456f4b6445a451949e03f21646012909f708"),
		new("item", "renaissance_furniture_pip_vessel_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0939c8904e353c74c66991f3e6a70338805c71cae4398db3a7179783be0b60a0"),
		new("item", "renaissance_furniture_sahel_redsea_indianocean_merchant_counter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "171ead1281b1c72d97a541a08212885401ddf5b50b2029433811674c64f6e168"),
		new("item", "renaissance_furniture_sas_compact_garment_cabinet_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5233e8eddcfd2e32311567333be5841c2e117b372ba7ee7f03699316bfe3e845"),
		new("item", "renaissance_furniture_south_asian_merchant_dining_table", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6328b7ebc528cac8072b291247124a750c0339ac9ef1fc7c643feed76dff874"),
		new("item", "renaissance_furniture_stp_end_table_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2aa07db78320d04e4fdcaf5fe294200fd020418d834e950dc938d8f387aae740"),
		new("item", "renaissance_furniture_tavern_inn_settle_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb330ffe83e7ce1b43e4ab5ab4ad48c2701a34428fe5a7335873d05cb63fe82f"),
		new("item", "renaissance_furniture_tavern_inn_tankard_washing_vat", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72c0bcd1b2c2cd5783688f9bb5073ce6516f98ccec3344316c36f41776397268"),
		new("item", "renaissance_furniture_wer_lock_fitted_wardrobe_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2b0a71b345d8eef31fc39d5e8bbd216a4dddaa86f1070db9b32838974ac4155"),
		new("item", "renaissance_furniture_western_counting_house_sample_display_shelves", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e645db5b89e08e5f7d77afec8f1bf380ca684b14bc97497f6dc98fe99405b7b6"),
		new("item", "renaissance_institution_monastic_scapular", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "afc8490ac59c4e833e61c12cc12ccbd34664e97528cc405fc2f2c81443b6e8f0"),
		new("item", "renaissance_japanese_wooden_clogs", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41b981a02fa3448a7a61fa33b2942fa10c192c6185ab8ccee47ca38dde6f89a7"),
		new("item", "renaissance_jewellery_aca_anklet_458", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3123522df486d4d70be5eedc0e4e19481e1c48cad7471c62fa9b87c466abfb1b"),
		new("item", "renaissance_jewellery_aca_pendant_453", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c67a4168a704dcaec734d405f09925e9da1bd021660a5b51e06c835c87b6b2b"),
		new("item", "renaissance_jewellery_aca_pin_461", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95efce79bbf81fa9e5aec7a81d998480a68fe26a417186c4a60eb14c9c366f4a"),
		new("item", "renaissance_jewellery_aca_wreath_470", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "321d346f07865178c70d7c0486660e3f818a8964aec079071a7f2c10fb44f7ea"),
	];
}
