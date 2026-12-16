// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch053() =>
	[
		new("item", "medieval_trade_dyers_pigment_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "84099cacb53f0b9dde738380d8af1a2fa03694e7223d7dc5fba2d9ea61af0bd1"),
		new("item", "medieval_trade_grain_cask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a5dff161cfeeb7345effe2b84c24b23803396071c9c6f1f1fb2962f359b0226"),
		new("item", "medieval_trade_lime_cask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "86470858e146245c492e53d5e2de554ffa0fcb8e0918e04fd97560b85002c052"),
		new("item", "medieval_trade_merchant_seal_casket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdf76ea51856097d3cb7dbad43647c3d95cb92c396430a3f01dea81f76911335"),
		new("item", "medieval_trade_willow_market_basket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c2c58837e3fac8af8f6c8ec86dd230889ffeb595f6c517b42c9c87a10a0db87"),
		new("item", "medieval_water_laundry_rinse_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "61c8ee5df0cf6215f826e85960217a897628b57c683301121395ff380f95fd21"),
		new("item", "medieval_water_steppe_camp_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f653f40a5ed821522e0094fbadb5c2d2904568a5b59cde8b46cb74323d2219c2"),
		new("item", "medieval_wide_leather_work_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "810e2d1aed4c14c2eabee716c38ee9da2a2c8336fed2f0e78d544a286f5d2bec"),
		new("item", "medieval_wool_chausses", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "082343000b6d1250cae258cd0cf650261e9da79f8dd0bee82c240ad82cd40e2c"),
		new("item", "medieval_workshop_fermenting_gyle_tun", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b62f95222473701a2cab7f13c3a79b4c4ff158dd3c47f2aad99c4cb2f3f9e66a"),
		new("item", "medieval_workshop_forge", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc64589af5ad05018889c55cf89d7536dc1cd699824a529c5e9c6c6a2b2f3096"),
		new("item", "medieval_writing_agate_inkstone", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c168c533bf4475c16288d8a802e06474378c13ff77727c0e0e1010c0616c9a3b"),
		new("item", "medieval_writing_bamboo_pen_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b51754c16913c72caa09b40c4f5b36e3843494dda20543c180d41bf4c93d7ea9"),
		new("item", "medieval_writing_birch_bark_letter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e74b126ce0d5e674b058a87e739b1afaa10a97320771b15003030358c73e7b25"),
		new("item", "medieval_writing_blank_commentary_gathering", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0378130aed26c14f2453ab9f46079e8c628b1c2949e5376cdca049f9a3ff82d"),
		new("item", "medieval_writing_book_satchel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4897f55758a452868b11159863246acaae9bbefc92e547da460ba825c3c0c1ab"),
		new("item", "medieval_writing_brass_office_seal", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4dfb4ff57b6616dc3d3e8707fb97aeb9896af18551c22a0e5ed001e3f24e74a"),
		new("item", "medieval_writing_endband_needle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f510675c7cdb6a6abf264b236731b7d3bbdc3921ec3af8ccf4836914bfeb96a4"),
		new("item", "medieval_writing_notary_satchel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "51144199b0d195e930e2f98be72cde01346baa0c592fcf891b2a5d30859c115c"),
		new("item", "medieval_writing_plain_quill_pen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f7be791aca3070e0f413502f5b48973512db0910bf669b38a55b4af88796f79"),
		new("item", "medieval_writing_powdered_chalk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9b837dec5bf64e388adaa24bdf3aa14d461b23e96a42aba075b0e7149a39565"),
		new("item", "medieval_writing_ruled_rag_paper_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb41a95ddadd8a61e40ec4af6a87d91d36c9f86b208722f5b0d38519941bd2c2"),
		new("item", "medieval_writing_scroll_seal_cord", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "85feef6cfdfce46fc2d60f056e915c98511fba6f986b27e48890235451a29441"),
		new("item", "medieval_writing_shell_palette", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4fa576a3ea1eaa95861287362fb5cd754a51f6b92eb7a75bb08a1f6e3d2759cb"),
		new("item", "medieval_writing_silk_manuscript_wrapper", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8f093f0668822c275eeec24cc9d7266b94bed3670c1380a3c933caf92fe04d8"),
		new("item", "medieval_writing_wax_diptych", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "47db1100aae86e2233b5415586b3760e6af8e5e5d2de5f80e8a53b653bad3e42"),
		new("item", "preindustrial_door_courtyard_gate_36", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e2316e67b5d9460fc0689535a7ea095eee770dda9abddc6a08e2b4edaf4549c"),
		new("item", "preindustrial_door_courtyard_gate_50", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "173e22bc770febce149547e067de936eb7e7db662dc7c8f969c185a5df091498"),
		new("item", "preindustrial_door_door_bar_68", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "611bcefd871ece22874c376fdf29c324d614d0f288db9f04ec0b0ccc49048554"),
		new("item", "preindustrial_door_garden_gate_52", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d1938772568b5a7abfc88f4784566b5541e55aedb6a8f4f65806eab8fb76771"),
		new("item", "preindustrial_door_lockable_postern_gate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "61b4872c2b0f934bc5f6a3dcac2f15ddc434762c7ec844025f379cd9f6219440"),
		new("item", "preindustrial_door_panel_door_29", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9133f83e968ea4c10702b39d62b14eeecba623cd7b6a5e8f9f5d42087d0e0974"),
		new("item", "preindustrial_food_baked_quince", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a94dab720ae53b6178fb44f431be901c929411ea0b0989421bf3ec740201c1e"),
		new("item", "preindustrial_food_barley_supper_roll", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23baedd2d34353a55a55b36b8203ba5f983c37715b53b554d41185d80332ab6a"),
		new("item", "preindustrial_food_blood_and_onion_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "655a59e1a93912a318fa86065fa0651b0cea0356f77b1dfecb1fd09f0bc693c8"),
		new("item", "preindustrial_food_boiled_carrot_rounds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0190a3d37764d83ce63206c51469a8852e961b340ab3583931f62db372597594"),
		new("item", "preindustrial_food_boiled_eel_coils", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c99387778b6e60d0835808578bd22f2de44adf76bba2687dde89456b28c8bcd"),
		new("item", "preindustrial_food_boiled_garlic_cloves", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d66feadc00cc1eb9a63c6b2c7b75ba88e2654c7851168b48c1000572fb0a328"),
		new("item", "preindustrial_food_boiled_grain_with_greens", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "beef43ea00cb93a6d768b5d45e4f522c0985ee2bd35daf81f5b22a7811bc8e86"),
		new("item", "preindustrial_food_boiled_sorghum", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ad42419be28e1db8f97b387f0030ff719a5648ff6bd3c7e6dfd7babfda3e6eb"),
	];
}
