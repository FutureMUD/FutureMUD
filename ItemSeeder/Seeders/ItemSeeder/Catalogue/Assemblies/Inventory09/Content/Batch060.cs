// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch060() =>
	[
		new("item", "renaissance_food_iberian_escabeche_shellfish", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de1fc3b9fe039334278e1af8053d9a5cdc3dffdf27afb0b1af9e07847433dd0d"),
		new("item", "renaissance_food_iberian_first_turkey_pie", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7feea372969be930a6f1ca389beb3b8a3804234ea1abadcb2c8fb254550bcd3a"),
		new("item", "renaissance_food_iberian_lenten_manjar_blanco", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e929c0e7f0847f81d63db0a4be3fbf8c0c51dd5e1e73a683a52e991bb197e412"),
		new("item", "renaissance_food_italian_candied_citrus_peel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e68cc9d5924cfed76626d2420117c2c06e0d974b490cb11ceea808961ea19e8"),
		new("item", "renaissance_food_italian_cream_snow", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0109c02a44cdc997a3fb20a49f454b2cc129c78218b6eea232274103e8cec414"),
		new("item", "renaissance_food_italian_iced_fruit_snow", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01e2b54970990b62fc6fbf56860a0f8d5892c00ce8bd27265da14c1d079f1fa0"),
		new("item", "renaissance_food_ming_duck_skin_pancake_service", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee76e5df50bafd83344c0b5042034dc5bf02d97b8acf87eef22f58832030d20e"),
		new("item", "renaissance_food_ming_eight_treasure_rice", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cdd191c587027cab7370d9c6c9dc6601cbe3ce381c5c519b04886ace24e4a14"),
		new("item", "renaissance_food_ottoman_almond_milk_fish", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef46061dfe38c192cfd7edcbab535142d07489080910bc89cd53c17dbb7f76f7"),
		new("item", "renaissance_food_ottoman_imaret_charity_pilav", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f55d9408143ab7dacfbe76cc7a7288fb3e1f62b9ea2a8a7f84cf32c2ad6f567"),
		new("item", "renaissance_food_ottoman_new_maize_pilav", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e07e77ec59df5bc0151c3558faa8adf6ebc14c662cc8df394040578f5f920e89"),
		new("item", "renaissance_food_ottoman_stuffed_aubergine_dolma", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0bff166c73b43620efc968f060dcf6eba04b026d97dc77fe9fcaefc26f5b820"),
		new("item", "renaissance_food_safavid_pomegranate_fowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4e95b508996e7f03e0c13b0baa02fb4b483364f3788787b1ab9e8dc4dcec028"),
		new("item", "renaissance_frontier_close_buttoned_longcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c2458aa628c5aab761f4b2e6f6fe45416f705c5357d1132b9246418a7d3d89c"),
		new("item", "renaissance_frontier_split_skirt_riding_boots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "803faef47f8935bda269a64d0b3972159f859198854f4eea18bce01b3a6860fc"),
		new("item", "renaissance_furniture_and_lattice_display_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbe1ebaf0e3f311c1232956a94cd33f40e6e87914aa5ada269b3713dd8807647"),
		new("item", "renaissance_furniture_andean_storehouse_raised_storage_shelf", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6154dc687d80b52c8ba9245651335224a2231d57248fa428d1cd006cc41fdcb"),
		new("item", "renaissance_furniture_apothecary_perfumer_maceration_vat", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "46d097ef3aa6cc80a03004cf787badc427b889b9e49fb172a6ac53a5eedfb7ba"),
		new("item", "renaissance_furniture_atlantic_contact_trade_counter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b42fb6eeeb82a7bcba5cd399190524a01d7df2127339ae8809867abe26bb9d3"),
		new("item", "renaissance_furniture_car_urn_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a25a82c6ddc5ce2420bcca7387dea454fdde9a463ea27bf576ec713e27e79bb8"),
		new("item", "renaissance_furniture_cef_spear_rack_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8141a9c36f2906cb1b437a4f69d18341853418fdc5490ec043d564db2647365"),
		new("item", "renaissance_furniture_civic_guild_counting_table", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "db264225f2868487bcf9e7060b5f41fbd2a490e2e58e23c0b2df1e6bc0b659bf"),
		new("item", "renaissance_furniture_col_vessel_display_stand_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6078bbb61f7bfc3dd6990736eebdc04c10405776fc8798a0797ecfc03c0ddfd1"),
		new("item", "renaissance_furniture_eal_lattice_display_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "02e90c3f2fdc7c0f8c6536e7909afd803eb3ec88713c9388712aecd51f95a930"),
		new("item", "renaissance_furniture_eal_linen_press_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7dcc1bdcc129dcaddef27fb91eb0c5462950ad00479d7fc778b8d4623bba125f"),
		new("item", "renaissance_furniture_eal_map_desk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c42e5869341167629a561ff6918da5b88e50da1d8e26e6547ea5918b09f5be7"),
		new("item", "renaissance_furniture_iba_slant_front_desk_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "13106c8a5891b69e0b909da03f1c94869827bee47ad77f246b75afc6bf72f8fb"),
		new("item", "renaissance_furniture_ind_harness_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e8ed34f1312457e9d33789d0503f9d344a0f31fb459d31642dc138c3d6cd686"),
		new("item", "renaissance_furniture_jpn_armour_tree_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "143405d44e57e0847772adcc5341cb20661505382bc81ee9880ff5bb1320510d"),
		new("item", "renaissance_furniture_jpn_document_drawers_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cde2918a936b42408ae1d14d94c04eef1cce624fdc942d1d480769f3a594d64"),
		new("item", "renaissance_furniture_jpn_textile_drawers_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "012ea06e91bf5622472a6630409287e86ed9809118ba6af39223d88f4e1d51ab"),
		new("item", "renaissance_furniture_mar_open_display_cabinet_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8543e7a43e7c285dc4a510f1848a4fcac008a5f1cb71d2bb37a8d42b7feb0aa"),
		new("item", "renaissance_furniture_mar_writing_desk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ea0941778938a67e0b8e30803895c2ab4b0f690cd33d9a3b8b7d1e22c4b52a5"),
		new("item", "renaissance_furniture_mea_scroll_display_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a722034aad3dd48b103b1fd4d7f00a7c0f8f8e0a1b92eaa19359a042ff45ad76"),
		new("item", "renaissance_furniture_msea_drawer_nightstand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "930a91e039f8168302ea4269294a9cd30d2b621f90eadcec0dbb683cb82a982d"),
		new("item", "renaissance_furniture_msea_folding_display_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb08004535d1a60f6db9784a1cca3eb606b605a11803b4af823c4a12a779252c"),
		new("item", "renaissance_furniture_msea_hanging_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7b73cfe7996c2a4e99bbbb0d8d252d531bcf702bd440864be5e97da05163971"),
		new("item", "renaissance_furniture_msea_harness_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19cd6e2e8fbb44af700cfa25e39315684db8f1694f6a209870e403392970b94d"),
		new("item", "renaissance_furniture_msea_two_door_wardrobe_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37c0d6f53cd1c2e6ec58059e090bfc1254582ea0f909eecef85f2fee7ed78f48"),
		new("item", "renaissance_furniture_nac_open_display_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b50d0bc28154c1c0cfc0fe1063c5a13150614bb80156c0e8f9c0484c5d12a77"),
	];
}
