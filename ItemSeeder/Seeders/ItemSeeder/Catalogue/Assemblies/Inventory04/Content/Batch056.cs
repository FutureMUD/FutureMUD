// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch056() =>
	[
		new("item", "preindustrial_door_portcullis_pawl_69", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8dc412a77c6783a5d5519a33c99e96174f263200ba16678afd483cb02edfed75"),
		new("item", "preindustrial_door_shutter_19", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "91b426c8dba05bfd610da9a709bf69a9b2104304e7d083b52dc05e3498afa66f"),
		new("item", "preindustrial_door_shutter_33", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b5652905a0811e72617cd0db6c90b05efaa72112347505ce6c842af86e1fc31"),
		new("item", "preindustrial_firearms_match_cord_bundle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7742a725e8da6ef5a5b3d3b5dfa2443a1eb46d90c1feca7f34366c643047d098"),
		new("item", "preindustrial_food_aged_cheese_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "460e6d4dd673339299895a779c0b3f83ec1be467384e088111e8343911069568"),
		new("item", "preindustrial_food_ale_braised_beef", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "417c2218ce1c0dc32630b4a1ca58d669b9f6fe2c18b8632e771e3acbb5f65adf"),
		new("item", "preindustrial_food_apple_batter_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfcbf9b1f2ee26f47b2aca16bf5f1367f70aca5f065fbc6ac4172539debfb126"),
		new("item", "preindustrial_food_baked_plum_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "85dda2c6eb88b9b629dfcadd96f5502bc141ee80c62cda26698ef0277340a167"),
		new("item", "preindustrial_food_barley_beef_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "333494828ec000d2b2c1512d13dee9f0aee386398d533786fa46a83bd54cbdc0"),
		new("item", "preindustrial_food_barley_herb_potage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "442db2865d3b914e76800549f797361a0d7859ce1ef275eec025d60d560b3dc3"),
		new("item", "preindustrial_food_barley_root_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f4df47e1554a62126f6724a003a94c68d8755e84906e3fdffaa85c69eea643a"),
		new("item", "preindustrial_food_beef_and_onion_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0bcb660f73513a9aa1c195120935149f73e3466ba9ad7fec588ba7b93aa5b0f7"),
		new("item", "preindustrial_food_beetroot_leaf_parcels", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9fada1185121f7bbb6d2f8fd3a17641f8998ac26593e7b093c8839947c482c8"),
		new("item", "preindustrial_food_boiled_bread_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "12b974b4fb60d805c6e4211f6ee3de5291f26e485935fdabe82c9c910be83ea5"),
		new("item", "preindustrial_food_boiled_feet", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc42cfe9bafb2966f28589d0f4f600f7e107523ecbaec0959e7288513363c50c"),
		new("item", "preindustrial_food_boiled_game_bird", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "435aca886ce76b51ea18512b01730b3762aacd1444ff1828bb935a08b8c902df"),
		new("item", "preindustrial_food_boiled_grain_with_curds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b5583bacfe1d1f8de20a7cb5ff32675d3410e338c6b0b69ed352e25fb1280b9"),
		new("item", "preindustrial_food_boiled_head_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be4882f1e57d8a3aaebfa2197cda37f27efff082db619e46d4240eb198db858d"),
		new("item", "preindustrial_food_boiled_heart", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "17d11c36e1a4b7deef6ebe0b4376c9af7467489fa8a3a6830eaa17de96775392"),
		new("item", "preindustrial_food_boiled_intestines", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "34a584fbda92cc02a2183e4fc62948f32155627b1322de35e2a2ddbc2933bca1"),
		new("item", "preindustrial_food_boiled_venison", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fdde8e6034abd5a8ecd17a8936e258e11bc29ef82348141b2ab009b8faa7f18"),
		new("item", "preindustrial_food_braised_meat_skin", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d2fb6215f9b1153f85929bb824ef047db584bacc0c819e2ea643ce8192c3585"),
		new("item", "preindustrial_food_bread_and_cheese_bake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "14953c9fc5ea0e3ce5aabedd244890eac820f171f131e8f0a4ce28d723d8a311"),
		new("item", "preindustrial_food_bread_stuffed_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37bb86993ce68cf85d2e87cab452043f3fff993d61d50b8d8b290031b1ce06e8"),
		new("item", "preindustrial_food_broad_cut_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "51e0b835cd53faee3bc086c0f5c6d1259726a5c9564737582b31560a76aa5e3b"),
		new("item", "preindustrial_food_broth_sopped_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "145e96dc34484297dced7d3680454c93dfcfeec6976c100df1f58c39b78bf185"),
		new("item", "preindustrial_food_burnt_scrap_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "872f29825e6811e42a736e93018f010b965be6d1d85be1ed7acb6accb3452250"),
		new("item", "preindustrial_food_butter_basted_pancake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc095abab4da90e1e3fae3f5fe3604f6884a0c15872a198ea5a82cd480c20617"),
		new("item", "preindustrial_food_cabbage_braised_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0eadb53eea29325369aca4eea6394ab247fae2a23bbfd46b5cc6157e81a5dfeb"),
		new("item", "preindustrial_food_cabbage_filled_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "747deef3899aea85e0c1897e95248478b74d64b00d6c5aacd2d6646a1780c726"),
		new("item", "preindustrial_food_cabbage_grain_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f2e71b7a3afba301a5de5600b665d6f60f2bf535f3d2c67fa2cdc66b192ceae"),
		new("item", "preindustrial_food_cabbage_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cc86b7b67e495688037711d4193c79bc26d9289c894c89af3263b6005660674"),
		new("item", "preindustrial_food_cacao_spice_relish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0d237faa8ce23d0d917917bdd75aa3bfc206a5e32c48b37c15c63e50494fbb2"),
		new("item", "preindustrial_food_candied_ginger_fruit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e47b7a54f565f87b7b2075261c64edceadd1c761c33f5f4d10483767ebf4589"),
		new("item", "preindustrial_food_carrot_and_pea_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "212baeb4a64968b6a321d7714a381ec1843244e7a76d23394f068ad671d5b0a4"),
		new("item", "preindustrial_food_cheese_in_brine", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8a0fb35c68f5c7109a23006cac9bf2054ebfbcc96e8acfe3471c9cc71b4277e8"),
		new("item", "preindustrial_food_chestnut_honey_paste", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6249f10663c5ce9a41a0942e47159184f12a56cdb1884f77f7d212d759e59f4d"),
		new("item", "preindustrial_food_chickpea_cabbage_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ee52c1c5da8f9fe0d8434810716e875cd3c2647be171e1c9f8005426ea7935e"),
		new("item", "preindustrial_food_crisp_lentil_grain_crepe", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d310b89b56dbd1098bf989f617cfbcd2ffd2cd555935b8f47b253090e4b242c"),
		new("item", "preindustrial_food_cross_marked_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "71907b3c15189d87fba6a774dd7de64e9a5e720bd8c6d0b22896a5b63543f0b7"),
	];
}
