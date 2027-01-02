// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch057() =>
	[
		new("item", "preindustrial_trade_ventilated_fish_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19f1dbf40edec4384063b58da310e183ebd05aa7bad56d28341099faac9ea934"),
		new("item", "preindustrial_trade_warehouse_strong_chest", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e58caed597775893cd0ed181d61586f2844be0fc66686ea654be12b93c097ad9"),
		new("item", "preindustrial_workshop_bake_oven", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "db91a02410d5e79a4455416e769cbbc7fa7baff18a2a17bc89f507e6eff5d002"),
		new("item", "preindustrial_workshop_bookbinders_sewing_frame", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "331e62496366debe9ecf9ec96f66753acfb9393fc6a77f2ddf0e7379f119d566"),
		new("item", "preindustrial_workshop_lime_kiln", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07f9f4dc6b7046aea023c51cbaec6f43917c20477f7e866e3f49415a45f0410a"),
		new("item", "preindustrial_writing_fine_parchment_bifolium", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "032d2384b31c801d33c429c2e008bc563d51670101e32cb05574502c8ed968b9"),
		new("item", "preindustrial_writing_plain_parchment_codex", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eadbbf9dbb765eefbfed7c387702207e9c9227961ddc5b528dedbe846ddb7af7"),
		new("item", "preindustrial_writing_rag_paper_codex", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e881611b1d43180cd7925b1e97e9fcb6d2626c69910b8ae8424a272cdee048df"),
		new("item", "preindustrial_writing_swan_quill_pen", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5bbc1042a22d03e864a598659759d7acf024046c93fc579b01d067d74b0e735"),
		new("item", "preindustrial_writing_trimmed_reed_pen", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "efba07109778c51c93b1a362bb2201fffdc33c43b302b6ffc016ad609ed889da"),
		new("item", "primary_production_bloomery_furnace", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43d59bc4a3fc504f46e18c35c5625b45b335d35d42371bd47877528b5e77ffcb"),
		new("item", "primary_production_flat_chisel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "38aa2093ed841b4aa0936af27ed7ee64b37cbc13565bf03cbe799dfe1681f583"),
		new("item", "primary_production_slag_skimmer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2df4b6db8817dff1bd895d0eb725dd64a1f56ffdc489f96d4250e408f4ba7c7c"),
		new("item", "renaissance_africancourt_beaded_chestmantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc47dc010e03abf1b5ad60af6f98956e7a31a5f679f32d07fa89e5221bf7d439"),
		new("item", "renaissance_africancourt_broadsleeve_courtrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "230fc3993b32224d8bf6d739ed71bcf546db799049e72ac04feeb963e2912d83"),
		new("item", "renaissance_africancourt_doublelayer_wrapper", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "442f3a7e8d6c532383bcc6fb0c745180f3298ddbca7b98f9f88a22929cef863a"),
		new("item", "renaissance_africancourt_featherwork_shouldermantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fa51de0a7a79261d4589ca6d69f2cf999b2da49e5cafe4e2f7233632c219345"),
		new("item", "renaissance_africancourt_hide_prestigecloak", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "084fed1b06d12df3e55372fe147ca2f0576d94179980ab4580eb07424943b64d"),
		new("item", "renaissance_art_prepared_canvas", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78a963b217ea33bb4ac27075a5b372fe604e3531f5c1fabf695471dc0a80b234"),
		new("item", "renaissance_container_and_trade_document_coffer_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ee0371a6a29dbca6056ff4a18a8666270870164c0f307c49faa8911f5c36b28"),
		new("item", "renaissance_container_cen_liquid_medium_storage_jar_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e10dce84a6a9a1831c534145504089d1306148e1b688716b2aefdccab233cd3"),
		new("item", "renaissance_container_mar_domestic_table_service_box_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a719b86ea5ad8275dae14f5371a645a850f394a82c217b0548b3b270c063a8a"),
		new("item", "renaissance_container_mar_trade_sealable_archive_coffer_07", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5352db89e831fbe5cb171a872f78799d8e765084fe0bcb5fc6dd7ae7c3cbe462"),
		new("item", "renaissance_container_mar_trade_strong_trade_chest_05", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7136c945ff69a6af87b532263190ea1e28bf6ef736db71f93948ad2d2f90cff"),
		new("item", "renaissance_container_mea_liquid_great_storage_vat_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b909ff9793585d2aefa5bc7002b55474caeefcb168b76636906173ddf5fafe5"),
		new("item", "renaissance_container_mes_trade_large_trade_cask_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e901c2b50372c9508349994076f9055c7591ce966cb21fdfa2090e460937428"),
		new("item", "renaissance_container_msea_trade_sealed_transport_jar_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07cd3dda87a4bfc9a30ba864ddf1c5fafca0435d857fe75ae66ffe2bff7f0ecc"),
		new("item", "renaissance_container_nba_personal_shoulder_satchel_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1e01ad13130a3bb85e0ce85bf63dd4bb1e0039c59adf154b1bc638395120d6b"),
		new("item", "renaissance_container_ott_personal_document_wallet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae2a2ec87b85ae41ef8c03a04aa6f880f7915788cfbbb81a8aaf0d03223b180e"),
		new("item", "renaissance_container_ott_trade_segmented_packing_crate_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "33b9fd583a1718314f09dd5dd1e9aded07a45c854e8a08009d6a96ce0ed3eeb8"),
		new("item", "renaissance_container_rse_liquid_stoppered_flask_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "edc98606a8c43701dceac5652e45007701da1aae200ffac395ef8a3edb20ba71"),
		new("item", "renaissance_container_rse_trade_large_trade_cask_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d47eab5897eb019be9694793aba5640e8c54494a0891efd54334350f1ee3d87"),
		new("item", "renaissance_container_rse_trade_strong_trade_chest_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc4312cd034556251b6e22f60a5af67c5f80fadcf3c8442c196d4b81053b1deb"),
		new("item", "renaissance_container_sai_personal_sample_roll_case_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b412824d5b451ca950e274bc5181afed6e216a88548f6f0b979cf59602dcfb9"),
		new("item", "renaissance_container_wer_trade_large_trade_cask_06", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "56acfd118e3977ac75afd6d3999c3c70e6380daf26636e112cb401e3c6fb29ba"),
		new("item", "renaissance_domestic_mesoamerican_market_wooden_platter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6670cb4d4c9aefb92b143fc698725170694192e02b75ec529f586b13b072f10b"),
		new("item", "renaissance_domestic_steppe_caravan_water_bottle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a059a089f1acd4352d77e650239976460851c47b6aa242a484a5277725afa3a"),
		new("item", "renaissance_domestic_urban_kitchen_wash_basin", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "96e1014284dc81cd4c5dff932d16df684477b088a5b73ddca877d48fd122d309"),
		new("item", "renaissance_domestic_west_african_court_gourd_bowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "57c6481efa0635e6c086edc408e9d33dcb95c50046d7ac437b8de7de39b1a270"),
		new("item", "renaissance_door_aca_braced_door_422", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe3902b0ae0656b771c1945fd4633ec289eee8eab93065bf0e2fdbefa0c67715"),
	];
}
