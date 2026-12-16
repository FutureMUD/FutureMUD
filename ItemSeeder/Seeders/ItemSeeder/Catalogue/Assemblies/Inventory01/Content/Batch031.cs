// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch031() =>
	[
		new("item", "earlymodern_door_qing_shutter_290", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee977ff5ad58cabb0a816290d2f7ac2ca9944163ca67fdc57ed4f485d68f1866"),
		new("item", "earlymodern_door_saf_escutcheon_224", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5916ab452c7156616241f6293aa09378403b2df2d71a2ac154b689e70e69932"),
		new("item", "earlymodern_door_saf_garden_gate_219", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "64c1861f9b6e95805e6feb0f8fe62f68ca3d3d5e7e5fbdd22d3dd6b4054910f0"),
		new("item", "earlymodern_door_sahel_lattice_gate_482", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "613c815aa188770e838182cc3aace5062d6dae73ba5c42f9c3e57bdd67ec3634"),
		new("item", "earlymodern_door_sahel_master_warded_lock_493", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9bd89c1bb73840feed83f77d40aeeb340170bc0fe864ac8dc5f3310c4830a70"),
		new("item", "earlymodern_door_sea_escutcheon_395", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6eddcaafad00ffd4572c51681563e724f60a276582e0a7d6d72c1cbd9886316f"),
		new("item", "earlymodern_door_sea_lattice_gate_387", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d558505a1ad6fc4a09a54da7a2b13ad7f2d1b11d39be7a500f81ee9e53a1026"),
		new("item", "earlymodern_door_sic_good_warded_lock_283", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "76dfc9721516668e9c2629e8db4ec8afdeed5b3cc9955c494534f7ae846492ac"),
		new("item", "earlymodern_door_swa_escutcheon_528", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "39ba0c8d056e4ccb11d9b99b6ae7daf55219b576d531a15c1769dc2763665a97"),
		new("item", "earlymodern_door_swa_grille_524", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "de6a306670da6bd613aed356aad84e2b404f4d746b1bcc47d3133793e13f35de"),
		new("item", "earlymodern_drug_jesuit_bark_tonic_flask", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "17ffbdf4117d2e1a5cfb3c8ad731a3643b93a6c33642daa7af0ec1f08b494459"),
		new("item", "earlymodern_dutch_clothing_full_canvas_breeches", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ffa856b86da39a9b772a659564a472183145f1432d2fd101d6998f3c2b7f9ad"),
		new("item", "earlymodern_ethiopian_noble_court_headwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0dcb7b7e30a844a527e135d1c76c6636d51d3b4088166e063eec53b8295ee30"),
		new("item", "earlymodern_ethiopian_noble_regalia", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8712ceafb6ea0388495b37bf4d7e4e82dbfab08706d423447a18626b52489dbb"),
		new("item", "earlymodern_food_british_cloth_boiled_plum_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2db92868a3e09ee0f3b428f3007265a4e28e9d8c3e5b2ddceeb3fb6db7b8e154"),
		new("item", "earlymodern_food_british_pound_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7796b92ff9c8b36e0e009d3e1e1a6bf14812a70fbb2eed1337e230bbeffb1914"),
		new("item", "earlymodern_food_company_madras_curry_plate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "46e2ebfd28bf4231cc14a8e07547857e59437320faf1efa06532a7dd65122ea4"),
		new("item", "earlymodern_food_french_bechamel_baked_fish", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f929855800499aae17579ff6308839cfb8b46c56f983e862872aca536602bdad"),
		new("item", "earlymodern_food_kongo_cassava_leaf_packet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b15f9f7d215726521591b6af67ee757bd7a323e1e4447d68f0da6b7b68a1ad2"),
		new("item", "earlymodern_food_ottoman_coffee_house_lokma", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "981c53fe1e7d7240c41d9bdc391512bc77ba538a9898483b00d1c30d1e42daa4"),
		new("item", "earlymodern_food_qing_mooncake_salted_yolk", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b504a16761cccfaaffb963c224af47b5703e916982306b44c7ae633662b3134f"),
		new("item", "earlymodern_food_safavid_sour_fruit_leather_soup", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b1d2bb7535d588c0d9cea2fbba88b1383debe00c6f45915d940d65577d75195"),
		new("item", "earlymodern_food_swahili_clove_meat_pilau", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "66bb28f600b3bc117ba32eb1610f475c2b50c360ee3a8b366c88c3d2bde52a81"),
		new("item", "earlymodern_food_tokugawa_tempura_assortment", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b33fb6ce7403415f6ffe5d4a69bedd34b9f2b8cceb02daf115e9018ee18050b"),
		new("item", "earlymodern_food_west_african_rice_bean_feast", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4783556ad3b52d8d581ffc7937d14f536c15793c456dd83b73233d7c03b078c"),
		new("item", "earlymodern_footwear_closed_monastic_slippers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0da4f1ab67474a4308d71c18213399c05a96b659d4cea7d0d3991ce7059e96c"),
		new("item", "earlymodern_footwear_persian_heeled_ridingshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdd81ba4e7dae957ecadbf159a3aee3b9b2e263ef2481210e67a2a618260260b"),
		new("item", "earlymodern_footwear_redsea_stitched_highland_shoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9099d72f6c3e52296af0ea2fb596a5fff01139f426f65589bc248e8bbf509d37"),
		new("item", "earlymodern_footwear_velvet_house_slippers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bd42bc1a94688a7e96ff0fc1b44d42647311507111087de371e654b5654d5a6"),
		new("item", "earlymodern_frontier_noble_court_headwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3e0bff1e52f0def66a0c18f8c5d0982f8dfd144e43760f1a8529aa849efa506"),
		new("item", "earlymodern_frontier_noble_regalia", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "929df324c0d2bbb932a0a45cdaafef9653629e9f172b415abbc0c042cc927681"),
		new("item", "earlymodern_furniture_and_armoire_07", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2afc5e768929f9bd63916515b049b572e18517022b5e89b6a526da675cafffc7"),
		new("item", "earlymodern_furniture_and_display_cabinet_09", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "20104c9c12c0cc1b83f924966fe60b5d87955d2238ab7f8ed5a7a421afbf0d3a"),
		new("item", "earlymodern_furniture_and_linen_press_08", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ffbf0d74ba4e9739d4aac00d30938347da77cd6b476e4584808f8256956030dd"),
		new("item", "earlymodern_furniture_bra_drawer_chest_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b416f1f3821a38db6a498b56f717c6c3b9a6e4389cc1db0306162803b928da18"),
		new("item", "earlymodern_furniture_cna_display_plinth_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aacc35e26fa001894a096d032a9ab6a23c1a761ea2ce03c7880ba741086d84ad"),
		new("item", "earlymodern_furniture_edo_writing_desk_09", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e117e2602891f6b0298b3175b5a608460febdbac1da4b86ba3bb3f80395351f"),
		new("item", "earlymodern_furniture_eth_armour_stand_05", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1347cd9cfe629454ee55cc170ec827eba525712f01afbf419a8c41281c647092"),
		new("item", "earlymodern_furniture_eth_weapon_rack_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "82e1d4447cac50481b53a1399bab5c5d463c1e6c6b19ca84ba2f8465f4ce368c"),
		new("item", "earlymodern_furniture_frb_wardrobe_01", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e2b4aaf2ff72c9b0128a592c8402ddabbf11be4c5d9bf51c552946640847443"),
	];
}
