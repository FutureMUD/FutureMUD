// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch059() =>
	[
		new("item", "renaissance_food_spanish_cacao_spice_tablet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "93d9b966109898d02dd2afd16ad14f4c5100fb61973aedbc3c8d951dfefeadae"),
		new("item", "renaissance_frontier_fur_brimmed_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0277b0bc4f0b6866464ca422f8e99c0efcfc8fbeb82abbc0dc483d6e74b94ed4"),
		new("item", "renaissance_frontier_knitted_northern_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ab61faf6d49240c8a265bcf427be4207b8cf64008ec854970bf2a9d22803ddd"),
		new("item", "renaissance_furniture_and_lattice_display_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "177f9f249877c1642bb700c2e9461245cddc7d5f2242291c4a252baf8dc8804c"),
		new("item", "renaissance_furniture_cef_lock_fitted_wardrobe_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a92e97b9b30ce3de835e68797fe7158fd8364bbc15756f793df8e5b26055c98b"),
		new("item", "renaissance_furniture_col_robe_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "262fbbaed39c5ede4052be60089a15a5f8317ffaf5a4cf63502d918fc2464421"),
		new("item", "renaissance_furniture_eal_folding_display_stand_05", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc811af1350692bb776a3f860480ba3f86ca156294e00c215e6566c7aa8b101a"),
		new("item", "renaissance_furniture_eon_cloak_cupboard_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "20451f31e5694ba04caa0c88fedbdc6495ed48b1bc613a592e1f771d23f71bdd"),
		new("item", "renaissance_furniture_eon_counting_desk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8045cd17bd691741afc1fd434c28fac3b25aa791b6cc6495117cba25ad9cca2b"),
		new("item", "renaissance_furniture_iba_travelling_wardrobe_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc29649587c66770b908631ef420d60ab85a05896aaa670fd5e1d4d7367d23f9"),
		new("item", "renaissance_furniture_jpn_armour_tree_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eda07eb99a8a51afb082f276ac320c017a8ef1e6735e6f96809dfbba6557dad4"),
		new("item", "renaissance_furniture_mar_freestanding_weapon_rack_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "836a840d11605032a19754880e16c1e5fe9e7a39f2b01960dcfde751313b79d3"),
		new("item", "renaissance_furniture_mar_lock_fitted_display_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a72ab89d2090e4a132e2feb7ea564d8fcb31c47775e5db445341212264d1aeac"),
		new("item", "renaissance_furniture_mar_lock_fitted_wardrobe_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "50dcf6a9dfebdea593454d309d57f918573314c5ba33494cd456fb74a0b6b441"),
		new("item", "renaissance_furniture_mea_chest_of_drawers_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a0923ced0a621010b0758dbd8947af569f8e0cd11a360fe6f66fbf5b2e37f66"),
		new("item", "renaissance_furniture_mea_scroll_display_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72d0d4feda2f5dd2faceb0662e70abf8ebbb50156a58f6094a79f8014acb3fe1"),
		new("item", "renaissance_furniture_mea_writing_desk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "53d6afa4f4a6d628741380d891cc4665c637540a8704b013f4776dae259a3640"),
		new("item", "renaissance_furniture_msea_folding_display_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a110bbed638cc29705fa4fa01948777c5fd8889b24980fc4f4895d4800454919"),
		new("item", "renaissance_furniture_msea_spear_rack_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df822b4905e285af499aee38d3d04d0d326f056cf35aea58e0bf170f5b4a975f"),
		new("item", "renaissance_furniture_nac_open_display_shelves_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "56f4049bca0e0bdbaa44f87a67b33e72c925fde4bc5f3a347ac4b3b6259ce643"),
		new("item", "renaissance_furniture_nba_many_drawer_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a3c6fe8b1cd222e126bbd2ab7121736b744c7a9dd5c43b0b8c5225a4bbba0e0"),
		new("item", "renaissance_furniture_ott_porcelain_display_cabinet_06", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d2bd3239ae79d563d922f7701812f02ae813686bac3fd73475b7e2f2f97f092"),
		new("item", "renaissance_furniture_ottoman_bazaar_dye_mixing_vat", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78972612d2c80e4ed17c9b7bf25c6e586e3b6639a9a4565e5557f72030592a33"),
		new("item", "renaissance_furniture_persianate_court_niche_display_cabinet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "963e79bd3fc089cae018cb394408b27c48b11404066b0aeb2a5775eb39365db1"),
		new("item", "renaissance_furniture_pip_bedside_table_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d542173e5a75ed2e8609aa7b2f4cb2973e31f3209c268ced17affdd60268d287"),
		new("item", "renaissance_furniture_rse_lock_fitted_wardrobe_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3bbb5d050862806a06e5e476b52d37f488bb8a0d4045dfb904af7722ad6c0710"),
		new("item", "renaissance_furniture_shipboard_purser_water_butt", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7378ec37308cb40510f94b9229e332b63197cf70e7c5f6e98bbe1c4158156c83"),
		new("item", "renaissance_furniture_steppe_caravan_felt_storage_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e2f81d5b7fef93fa042e3267ac34ac44e5d87495781a46a123c6ef21c614d04"),
		new("item", "renaissance_furniture_urban_kitchen_flour_meal_bin", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "daa1b0b7c48521e500500d2e6856920caea8ef69fc6a1d7e3cc1a9ee0207f3fe"),
		new("item", "renaissance_furniture_wer_harness_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f81002b0fc4cf030d34af01c18000c5b0b3cbf9274164313dc1eaca437b5617d"),
		new("item", "renaissance_furniture_wer_lock_fitted_weapon_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2ee27db810b41d66b9469790bc0dd805697c467baabdb500593f0bbc25403b4"),
		new("item", "renaissance_furniture_wer_specimen_cabinet_03_lockable", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "39aaf3bf6c72501ee53c1d49801001ead7bd31f812c5121916351cdb52f7c88c"),
		new("item", "renaissance_furniture_west_african_court_brassware_shelf", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9653991640cf531a33503c19ae941e95243542b1dac74737edc768f6636ffee"),
		new("item", "renaissance_japanese_straw_raincape", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3dea935ebf3e712ca86825164e8fb8b1c73ff55b7bd8f6d63e059db4bda4133a"),
		new("item", "renaissance_jewellery_aca_badge_467", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4813e8ed632c964b19e9a7b59e0c4793de1ef2046773e7f82fc5cf43cb1dcce0"),
		new("item", "renaissance_jewellery_and_hairpin_612", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "75cd387599b7f9589c14711ccfa8c3848369a0cc27dc29a729587e444078aa38"),
		new("item", "renaissance_jewellery_car_incense_holder_658", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c3f865915ad34d2761d1a07c36e07678542e5bf1474f7b7bfaf8293b9f68888"),
		new("item", "renaissance_jewellery_car_offering_bowl_657", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7cb03ef3ed8aa6b5bce4aee2e98d6b48099d05117f0a815bcf104da7dbf78490"),
		new("item", "renaissance_jewellery_car_prayer_beads_651", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "285f69500e9f333e76757fce509f252ec8acd7778acc59db0f364e68f1d200f2"),
		new("item", "renaissance_jewellery_cef_devotional_badge_143", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80f1bc56daa58cfc45c24738c5ade7fcc837180db8cfec9f8634580fcd9502bb"),
	];
}
