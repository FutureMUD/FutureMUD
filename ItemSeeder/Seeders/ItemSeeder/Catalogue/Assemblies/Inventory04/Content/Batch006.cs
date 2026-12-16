// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch006() =>
	[
		new("craft", "Blacksmithing/make broad bronze butcher's knife", "crafts", ["antiquity"], ["item:antiquity_food_butchers_knife"], ItemSeederOwnershipPolicy.StockAggregate, "4400a1d1dbdd27e73602c88c5c3a8743378e2f36d559c7e4bad420a4b2167634"),
		new("craft", "Blacksmithing/make bronze clay knife", "crafts", ["antiquity"], ["item:antiquity_clay_knife"], ItemSeederOwnershipPolicy.StockAggregate, "458f030727c00d884da56282abddf6b7e3c28275f237f11a3695d5c16d49af8f"),
		new("craft", "Blacksmithing/make bronze disc earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_disc_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "6744a6d76cdf5477b01fa46fc3fef6041fc53169622f20edfe4ab1fd7070bdb3"),
		new("craft", "Blacksmithing/make bronze drop earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_wire_drop_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "99262e8cf142cbb989496ba3e1c03b0648a33880297f692fde4f4b27a4d17c51"),
		new("craft", "Blacksmithing/make bronze hoop stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea20a6ac067925f59b90e436c0a4259d6f93bd9fd7214f899ea0b6a9802cef9d"),
		new("craft", "Blacksmithing/make bronze leather gouge", "crafts", ["antiquity"], ["item:antiquity_bronze_leather_gouge"], ItemSeederOwnershipPolicy.StockAggregate, "3601ba657b1d481eca608cc636dd2d8663c3c460d8637bc4f3279cd6d3733e91"),
		new("craft", "Blacksmithing/make bronze lidded cista", "crafts", ["antiquity"], ["item:antiquity_bronze_cista_box"], ItemSeederOwnershipPolicy.StockAggregate, "8a6852544c64d597f4e604ffabaf02ac9ed873b860944b313600905165ee24ad"),
		new("craft", "Blacksmithing/make bronze oil-lamp shrine", "crafts", ["antiquity"], ["item:antiquity_oil_lamp_shrine"], ItemSeederOwnershipPolicy.StockAggregate, "b5c37b5edaf5312f1226ac0f7128997ff70649b7afbe9d1b967e5b9e2fcf7107"),
		new("craft", "Blacksmithing/make bronze tripod stand", "crafts", ["antiquity"], ["item:antiquity_bronze_tripod_stand"], ItemSeederOwnershipPolicy.StockAggregate, "ea89bd24d8e69bdab346aeabb3a9c077960b6d06993527c0eebac69c2876db84"),
		new("craft", "Blacksmithing/make bronze warded door lock", "crafts", ["antiquity"], ["item:antiquity_bronze_warded_door_lock"], ItemSeederOwnershipPolicy.StockAggregate, "b3ce235d9c4f88d417d56b4718d5f675e1572b112dd78e7c26629fdd441bf9f6"),
		new("craft", "Blacksmithing/make copper bell anklets", "crafts", ["antiquity"], ["item:jewellery_copper_bell_anklets"], ItemSeederOwnershipPolicy.StockAggregate, "bfb9070fa97ae7cb60f3f05021b303cb314bf530f210419207103633d04e583e"),
		new("craft", "Blacksmithing/make copper seal ring", "crafts", ["antiquity"], ["item:jewellery_copper_seal_ring"], ItemSeederOwnershipPolicy.StockAggregate, "49a3c24e94676aaea91cfa0c6a6c14faa952851067338fb5ec8ad22fda1b3a0d"),
		new("craft", "Blacksmithing/make cord of guard keys", "crafts", ["antiquity"], ["item:antiquity_guard_key_cord"], ItemSeederOwnershipPolicy.StockAggregate, "2e87964eb1a49453fb76bd9cd9797bf7af50254e09607a9a216f8d352faa0c8a"),
		new("craft", "Blacksmithing/make forge tongs", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:historic_forge_tongs"], ItemSeederOwnershipPolicy.StockAggregate, "79adaff2788bed81f54b75bb25fdd921e4ff36ad34d4f2f176934c16d589b4dd"),
		new("craft", "Blacksmithing/make iron signet ring", "crafts", ["antiquity"], ["item:jewellery_iron_signet_ring"], ItemSeederOwnershipPolicy.StockAggregate, "4290fbdc3b30e4f12e469830290f514761bfce9aa5f27691220d0ee7ab5ad128"),
		new("craft", "Blacksmithing/make locksmith's installation kit", "crafts", ["antiquity"], ["item:antiquity_lock_installation_kit"], ItemSeederOwnershipPolicy.StockAggregate, "1712cc18c1431ac29d05755234dd718835be83183534e55570d62bca4610dd13"),
		new("craft", "Blacksmithing/make long iron gate key", "crafts", ["antiquity"], ["item:antiquity_large_gate_key"], ItemSeederOwnershipPolicy.StockAggregate, "b9b5666369c219d77c03d3edb481dc19febff4ae39b03ac1bada3fefe0e73614"),
		new("craft", "Blacksmithing/make massive barred gateway", "crafts", ["antiquity"], ["item:antiquity_massive_barred_gateway"], ItemSeederOwnershipPolicy.StockAggregate, "60347cfec7d891b536c208d479f84fba03fb708fd1b60f40e4927a9d585a9e29"),
		new("craft", "Blacksmithing/make polished bronze burnisher", "crafts", ["antiquity"], ["item:antiquity_bronze_burnisher"], ItemSeederOwnershipPolicy.StockAggregate, "1f07997efd95c99c31c5ce42b28cdc0a38c328ec6d056b3ed83e22f1415ab48b"),
		new("craft", "Blacksmithing/make round bronze camp kettle", "crafts", ["antiquity"], ["item:antiquity_liquid_steppe_bronze_kettle"], ItemSeederOwnershipPolicy.StockAggregate, "45f1bbae11e3b9601c7bd841cab47a0f32ee9cce40ca8cb47831fe8d1304ce9f"),
		new("craft", "Blacksmithing/make shallow bronze libation bowl", "crafts", ["antiquity"], ["item:antiquity_liquid_bronze_libation_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "db5d5374b83495003d6936948e937cc9e94b86eefe8300d57a21e12adbc9c68e"),
		new("craft", "Bonecarving/make bone and amber necklace", "crafts", ["antiquity"], ["item:jewellery_bone_and_amber_necklace"], ItemSeederOwnershipPolicy.StockAggregate, "0d47c135abb38f66b9dc6b538fd5c1d91fc39f16df672afaf66f66705a17c0db"),
		new("craft", "Candlemaking/make pitch-soaked torch", "crafts", ["antiquity"], ["item:antiquity_pitch_soaked_torch"], ItemSeederOwnershipPolicy.StockAggregate, "ac13a1caa9b86a7f222b982324a54d08fdcdfa8a13b34e6069d83ef17293b942"),
		new("craft", "Candlemaking/purify beeswax candlemaking stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c638cad2af0a3520618e961753317464578c2acc723cbb8ad945889ce372f97c"),
		new("craft", "Carpentry and joinery/build asymmetrical cedar textile drawers", "crafts", ["renaissance"], ["item:renaissance_furniture_jpn_textile_drawers_03"], ItemSeederOwnershipPolicy.StockAggregate, "d1f71c73365b2e3fa23510fc6abebcfcc20638d45596dab82124d1f8eb9f2cf0"),
		new("craft", "Carpentry and joinery/build bird cedar secure door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_rus_secure_door_156"], ItemSeederOwnershipPolicy.StockAggregate, "467d3cafa426fb4b702538bca1246c6376068140db986d39cd7dbc5bf1e2caf2"),
		new("craft", "Carpentry and joinery/build bird teak braced door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_msea_braced_door_401"], ItemSeederOwnershipPolicy.StockAggregate, "2dcbb551e1dc2e16905a3b3d298f635d0d86938ee76714a5e6df0e4cd2a3cb4c"),
		new("craft", "Carpentry and joinery/build bird wrought iron metal grille pattern 4", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_stp_grille_403"], ItemSeederOwnershipPolicy.StockAggregate, "424742a20bbc89f8d84d9474f05a563d39c5b9b0411aca1eba2c4d1b8fd6e0c2"),
		new("craft", "Carpentry and joinery/build brass-faced wood textile drawers", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_textile_drawers_01"], ItemSeederOwnershipPolicy.StockAggregate, "5639fe3a2c66f994421802739e5934c280aee85d7dc356aea81bb05351bbf5a2"),
		new("craft", "Carpentry and joinery/build broad cedar carpet chest", "crafts", ["renaissance"], ["item:renaissance_furniture_persianate_court_carpet_chest"], ItemSeederOwnershipPolicy.StockAggregate, "864c5cbf58f8bb383f9f7786bf871275eb746b6b2d264aa8a586a71bec6c5695"),
		new("craft", "Carpentry and joinery/build broad oak serving counter", "crafts", ["renaissance"], ["item:renaissance_furniture_tavern_inn_bar_counter"], ItemSeederOwnershipPolicy.StockAggregate, "5dfda9a886e4d8831deb03739a382cd8622792c6b1e4cd174b668f8307ffdd06"),
		new("craft", "Carpentry and joinery/build broad shell-inlaid teak low drawer chest", "crafts", ["renaissance"], ["item:renaissance_furniture_msea_low_drawer_chest_01"], ItemSeederOwnershipPolicy.StockAggregate, "dc6ebd57910f4cca604451f4521b4e7081c7646e2281fa60621492ea38d25eb7"),
		new("craft", "Carpentry and joinery/build carved cedar household serving tray", "crafts", ["renaissance"], ["item:renaissance_container_col_domestic_serving_tray_02"], ItemSeederOwnershipPolicy.StockAggregate, "ddffc1a02d26eff5ac753d3fdf1967d15ab1dd271d669b6a5eb3a0ec7dbd2922"),
		new("craft", "Carpentry and joinery/build cedar salt-sample large trade cask", "crafts", ["renaissance"], ["item:renaissance_container_rse_trade_large_trade_cask_02"], ItemSeederOwnershipPolicy.StockAggregate, "716fc1758631b2dedb788f2de261b9f3338baad0074899af65c73bd8c624cb6d"),
		new("craft", "Carpentry and joinery/build checker bronze warehouse gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_eth_warehouse_gate_503"], ItemSeederOwnershipPolicy.StockAggregate, "ccf9dd38a2e9c265aa3b3ae626cdf990fd45f9c63288bfdd169964bd4baa5634"),
		new("craft", "Carpentry and joinery/build checker oak lattice gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_msea_lattice_gate_371"], ItemSeederOwnershipPolicy.StockAggregate, "ce0666006a5d7035e497a7214e7c2be73b3d2cd62a2c59173ac850f2d41ccdc4"),
		new("craft", "Carpentry and joinery/build checker pine braced door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_braced_door_142"], ItemSeederOwnershipPolicy.StockAggregate, "6fa57f3c2183bced3394fac567325339757d33de794504714d82ec9093c68d04"),
		new("craft", "Carpentry and joinery/build compact slatted bamboo household cupboard", "crafts", ["renaissance"], ["item:renaissance_furniture_jpn_household_cupboard_01"], ItemSeederOwnershipPolicy.StockAggregate, "74d111780a27406c39c827253685b7ddb20ba3734e54ae75bd75198e80f611ea"),
		new("craft", "Carpentry and joinery/build compartmented mission supply chest", "crafts", ["renaissance"], ["item:renaissance_trade_atlantic_contact_mission_supply_chest"], ItemSeederOwnershipPolicy.StockAggregate, "9fc89f794e6ab85ebf1f193fd7cbef7272f9687467ab66dc767eca041501751d"),
		new("craft", "Carpentry and joinery/build deep pale-boarded oak counting desk", "crafts", ["renaissance"], ["item:renaissance_furniture_nba_counting_desk_02"], ItemSeederOwnershipPolicy.StockAggregate, "76f804a91beff4bb4f944b513f3c19791e6aa1659fde91eb02b64aa30cacad21"),
	];
}
