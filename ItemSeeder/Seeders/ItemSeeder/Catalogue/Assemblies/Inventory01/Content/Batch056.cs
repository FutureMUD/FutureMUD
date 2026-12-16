// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch056() =>
	[
		new("item", "preindustrial_food_steamed_fruit_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cba9ed06ca1f1344e21b352100d81b936d24f381e190785df21aa980754ce3c"),
		new("item", "preindustrial_food_sugar_confection_base", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c52e0d7fc780c3c42ab96712e2251b506cc87f150a75ab9642b5b6c29079fe9"),
		new("item", "preindustrial_food_syrup_preserved_fruit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce79feae0f3d739bbdb82fec680f0b9ed75ce26e5a270a7078fd2b69095efbbc"),
		new("item", "preindustrial_food_thin_onion_water", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c34536ef98ede02e63ec653b21dc7df97115f1b8ca6878b140c16c70a3a606b1"),
		new("item", "preindustrial_food_thin_wheat_cracker", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "04dcf7127aa428b9fef5eae206e9e23b3b7d75d5d7ef644c8c2350e105f0f98e"),
		new("item", "preindustrial_food_tied_smokehouse_meat_joint", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "385149a2728770087c27c8c824046bb49ddf45057030377ea8d55b562acf65ba"),
		new("item", "preindustrial_food_turnip_and_lentil_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a0c5410459751ae83e86556b1d3f3f06b6c0fd8883ef26f4c39f86449ff928b"),
		new("item", "preindustrial_food_twisted_pasta_dough_shapes", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "261e93da93661836c63ce08975535e208adb9cecfc83e27e1c2d9485e4159527"),
		new("item", "preindustrial_food_wheat_herb_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c8d61366df1b68b63d90d0d42807ca7adff97e07b139ad0981643d5fa62260f"),
		new("item", "preindustrial_household_tinder_box", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2100f91f94859f19231e240bb8394bc3270b47b423138fe876280772b62563cc"),
		new("item", "preindustrial_jewellery_bead_necklace_24", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de98213510820176d2b5dc005aa4a2abd055eb61ff18b66c7d9892da1c6b63e0"),
		new("item", "preindustrial_jewellery_pendant_23", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "15d8781b5bf06d92ba56d5ccf2bebe3c47f2ad881e4f8ba4cb6960a880997b92"),
		new("item", "preindustrial_kitchen_alembic", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cec557ffab8c00618905579d7f6d84db2044a16f43757d4daca2ce91d76cb212"),
		new("item", "preindustrial_kitchen_chopping_board", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac53e97e54654e31b1c2cfcf45c2413816411f50a2677a384a1e14132325d29e"),
		new("item", "preindustrial_kitchen_ewer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "944a19e686780f4dfd9b911e5d08cd4b65c03e603cafc92a5cc36d97cb03a1fd"),
		new("item", "preindustrial_kitchen_mixing_bowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d9ea843097b0aec7c28d1650fab2a1643237d6801a176742750b66fa9341224"),
		new("item", "preindustrial_kitchen_stew_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "874e1fed925737c0043c7bc28ee4115dfdf8be0e006437904bbdd1d7eb80d547"),
		new("item", "preindustrial_latin_antiphonary", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "10f47ab55b1b411fc9e065bbceb8029f698b963e606fc79a47ddad4b446ed06e"),
		new("item", "preindustrial_latin_missal", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "13639e7f56edb312b665bbbac3397902d8bf8453f2a75d206235b34c307dab4b"),
		new("item", "preindustrial_leisure_nine_mens_morris_board", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "42fd990d675a06e2e9dcdc01103ae02e0462725e0981ab0228262e2e923e5fd8"),
		new("item", "preindustrial_military_support_fine_dyed_sword_scabbard", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "170593bfee88c243f5b22c67639effc9763af667e7cbf80e0d7dac3a72009307"),
		new("item", "preindustrial_military_support_fine_sword_belt", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c61ea050d364e5dd4b65a9c50366f9519422d7d400e7edb70a82ff4a2dbe9c95"),
		new("item", "preindustrial_military_support_leather_bound_short_sword_scabbard", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2699d1d1642e565b4bdab06b16ba2c009594b99cec30bce6e58e80bc36e991c0"),
		new("item", "preindustrial_military_support_reinforced_large_weapon_sheath", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b42a209a078593311e39110d18588f24c012b17fd244bad17a8d95f446e95c7"),
		new("item", "preindustrial_optics_spectacles", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23cadfb7751c1efcd3973fd5e7321239c8e3e7ab02c2f36ee6bef149e10efe9c"),
		new("item", "preindustrial_printing_composing_stick", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7db0f85c3aa395db0b3d22481dfc3ddbc931afbce8eb68bd3c1489d761bf48e3"),
		new("item", "preindustrial_surveying_measuring_chain", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "12e867d00300030b3f688b6a4e5f1a0601bad787fd5b0642f7786a1bd5b1da07"),
		new("item", "preindustrial_time_marked_watch_candle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "471b42f6c942d2993d67664b82fa0d3159f1bc543a749369ffa0aa450b6ce40c"),
		new("item", "preindustrial_tool_masons_square", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7def8d86ba087c98e2828e809bfd56a8aa1eb7940cfd830c2e8d027453d4d8d"),
		new("item", "preindustrial_tool_potters_wheel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbd0772bb00576ad93092ac3c557543798723b403aff8f6e50d4be7a520d7bfb"),
		new("item", "preindustrial_tool_tap_rod", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "55320788e0d3b9d494058d86c70b6f666b24deede0b3a5f9e72b6f35d68ea9a3"),
		new("item", "preindustrial_trade_bazaar_cash_box", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5062dc28bec8921542b70cd767d8ac2bc7cdc7bcf381d74ac9bde9b686dd3b63"),
		new("item", "preindustrial_trade_egg_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b79bcf12210c5232cdaad7ced4fd914a12901c6ed78ab0ee67738b99ff558f7f"),
		new("item", "preindustrial_trade_glassware_packing_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe7dd44509bcaec72723823bdfa10407d65e22f6f2ab8c6892186121127dbef1"),
		new("item", "preindustrial_trade_jeweller_parcel_lockbox", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fed1883a42f2d89234ff6b84fc921c9794d9c384a7ed35a8fce63871f625a9fd"),
		new("item", "preindustrial_trade_open_felt_wagon_bin", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df0858bd197b39e7c0ca62f2fa94ea17d5fcac7dc9f816ef04ad7282e2da44cd"),
		new("item", "preindustrial_trade_porcelain_packing_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "384af2b06e4ac8b3f7b05b00bc969b8f9b0e93080bdf82f2a6338cd23d635a40"),
		new("item", "preindustrial_trade_silk_sample_bag", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d794639c2ef37646fe82ee57162e96687d27c0290d47795bd81260dbbc982e6d"),
		new("item", "preindustrial_trade_waxed_trade_barrel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4e3f4406f5737626e2ba1fd8d21774794e28f368d39ef7400ac1ebf252754e2"),
		new("item", "preindustrial_trade_wool_fleece_sack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebbd06f719e8661ab81f507a96bca9be987629ad0b0b878b44dd136eab404cbc"),
	];
}
