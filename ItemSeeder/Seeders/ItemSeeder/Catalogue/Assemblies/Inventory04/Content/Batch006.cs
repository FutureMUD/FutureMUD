// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch006() =>
	[
		new("craft", "Blacksmithing/make broad bronze butcher's knife", "crafts", ["antiquity"], ["item:antiquity_food_butchers_knife"], ItemSeederOwnershipPolicy.StockAggregate, "f084d12748ee9172a76ea49451da8274b3c539593ae646860d40ff4eb39ca462"),
		new("craft", "Blacksmithing/make bronze clay knife", "crafts", ["antiquity"], ["item:antiquity_clay_knife"], ItemSeederOwnershipPolicy.StockAggregate, "26535fcca4fe10c6a2a6ca311a818207888f4dc125e9466889f2543f32a78684"),
		new("craft", "Blacksmithing/make bronze disc earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_disc_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "51ea8ec820515114f2ca1c369fe8cd2f98afe80fc7ac39954dfa8e956841f02a"),
		new("craft", "Blacksmithing/make bronze drop earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_wire_drop_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "c19204e6de271fbd2a29622049471eb51f7831e2eb0769c53bb85022788d0834"),
		new("craft", "Blacksmithing/make bronze hoop stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e40148990b9350cb9df0ef2304edfdf8132e1457d76cd1d46baa750ded287b16"),
		new("craft", "Blacksmithing/make bronze leather gouge", "crafts", ["antiquity"], ["item:antiquity_bronze_leather_gouge"], ItemSeederOwnershipPolicy.StockAggregate, "f46ed8d8e0bab84817954d2e9aefb549e22978030e3192b76739fa88e7aa7d5d"),
		new("craft", "Blacksmithing/make bronze lidded cista", "crafts", ["antiquity"], ["item:antiquity_bronze_cista_box"], ItemSeederOwnershipPolicy.StockAggregate, "47f6e6757469b5864af4b05bd17f6b5121325a5c55bfb717e421280843f9a35f"),
		new("craft", "Blacksmithing/make bronze oil-lamp shrine", "crafts", ["antiquity"], ["item:antiquity_oil_lamp_shrine"], ItemSeederOwnershipPolicy.StockAggregate, "7d18e14f92cc95dc72490d0e6a18fe7af987856d2007a67f7f7c03bf0734e834"),
		new("craft", "Blacksmithing/make bronze tripod stand", "crafts", ["antiquity"], ["item:antiquity_bronze_tripod_stand"], ItemSeederOwnershipPolicy.StockAggregate, "7cdb6a45915212dae7f9d015a7a3742c4f88362a75f2be55f124e9eb349c4d21"),
		new("craft", "Blacksmithing/make bronze warded door lock", "crafts", ["antiquity"], ["item:antiquity_bronze_warded_door_lock"], ItemSeederOwnershipPolicy.StockAggregate, "50f209c7f2f2673cc94236a21f1ad9f67cd9cbdd6e4a8ee06b47d31f83eed122"),
		new("craft", "Blacksmithing/make copper bell anklets", "crafts", ["antiquity"], ["item:jewellery_copper_bell_anklets"], ItemSeederOwnershipPolicy.StockAggregate, "f56f9514505e26b5f9bb9cfd6965811930f7cb01152cdb322836d36a1acd5b86"),
		new("craft", "Blacksmithing/make copper seal ring", "crafts", ["antiquity"], ["item:jewellery_copper_seal_ring"], ItemSeederOwnershipPolicy.StockAggregate, "ff9bc2bda199e7df7d4672f20e97648bcfd19ec4b7105461804fd8601192cc27"),
		new("craft", "Blacksmithing/make cord of guard keys", "crafts", ["antiquity"], ["item:antiquity_guard_key_cord"], ItemSeederOwnershipPolicy.StockAggregate, "6aae76a7219144fb89e8320e9e1b7217e18e9da7a7e98a20032449b97d519223"),
		new("craft", "Blacksmithing/make forge tongs", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:historic_forge_tongs"], ItemSeederOwnershipPolicy.StockAggregate, "a896d702a654e10c391ace47e473d47cc49330edb77849573d837c262d9a5309"),
		new("craft", "Blacksmithing/make iron signet ring", "crafts", ["antiquity"], ["item:jewellery_iron_signet_ring"], ItemSeederOwnershipPolicy.StockAggregate, "d4117960c3fad5e8bfaa1e4aaec4f5fe1901d18bb35898f70cf0953a893b6e6a"),
		new("craft", "Blacksmithing/make locksmith's installation kit", "crafts", ["antiquity"], ["item:antiquity_lock_installation_kit"], ItemSeederOwnershipPolicy.StockAggregate, "447b8455c3c77d1ef2794a3806af676e456bf438684dad5fd545624768681d95"),
		new("craft", "Blacksmithing/make long iron gate key", "crafts", ["antiquity"], ["item:antiquity_large_gate_key"], ItemSeederOwnershipPolicy.StockAggregate, "07271aba1130db4a07905c90b4f3d4b12b709ec6f46cf2b65c35113405248a89"),
		new("craft", "Blacksmithing/make massive barred gateway", "crafts", ["antiquity"], ["item:antiquity_massive_barred_gateway"], ItemSeederOwnershipPolicy.StockAggregate, "7aac076c927f18623222ab9b93feb7daad4049fc88774c9de68846f02129088b"),
		new("craft", "Blacksmithing/make polished bronze burnisher", "crafts", ["antiquity"], ["item:antiquity_bronze_burnisher"], ItemSeederOwnershipPolicy.StockAggregate, "7510ebb6b68d118c503baf8e068c2b4272154bb2ee018c11d5e86a2a9b6ff3d9"),
		new("craft", "Blacksmithing/make round bronze camp kettle", "crafts", ["antiquity"], ["item:antiquity_liquid_steppe_bronze_kettle"], ItemSeederOwnershipPolicy.StockAggregate, "cc107ae961f8d2c44534530ad0263a8b8877c69c859c2a981e1824af8836caf5"),
		new("craft", "Blacksmithing/make shallow bronze libation bowl", "crafts", ["antiquity"], ["item:antiquity_liquid_bronze_libation_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "5f0d4523668a1365d1d4f7298021a18ec7bfd4e795abdb75fac2628296b7ff80"),
		new("craft", "Bonecarving/make bone and amber necklace", "crafts", ["antiquity"], ["item:jewellery_bone_and_amber_necklace"], ItemSeederOwnershipPolicy.StockAggregate, "5f152e5d9f6a2b1bc8799aef8b3013525a699259f1564e08ad8ad19d4a1c6a33"),
		new("craft", "Candlemaking/make pitch-soaked torch", "crafts", ["antiquity"], ["item:antiquity_pitch_soaked_torch"], ItemSeederOwnershipPolicy.StockAggregate, "547c21dfe98e91fecaf8519c937c955cf655d2f5ede4d2435c647f9a72c6fc1f"),
		new("craft", "Candlemaking/purify beeswax candlemaking stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "287d71d4736f38a6541badc928fc4227b1d8268f6d7b6de67bdd55ac84f65e4a"),
		new("craft", "Carpentry and joinery/build asymmetrical cedar textile drawers", "crafts", ["renaissance"], ["item:renaissance_furniture_jpn_textile_drawers_03"], ItemSeederOwnershipPolicy.StockAggregate, "26a0470932fba1c9794290d9229d7abcadbff95372587551a5df6e88f787cfea"),
		new("craft", "Carpentry and joinery/build bird cedar secure door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_rus_secure_door_156"], ItemSeederOwnershipPolicy.StockAggregate, "64d15fb1b2816270ee57b0f499df56f45eee5f39ae4b4bc2282b61e29bf21b18"),
		new("craft", "Carpentry and joinery/build bird teak braced door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_msea_braced_door_401"], ItemSeederOwnershipPolicy.StockAggregate, "b5f50dc2002052abc317c0e21e0d7fd29e98b70a51c82ecf7b66917eb3a7d6b8"),
		new("craft", "Carpentry and joinery/build bird wrought iron metal grille pattern 4", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_stp_grille_403"], ItemSeederOwnershipPolicy.StockAggregate, "46e07054dc15f96dd72c900d7ab8f64587c039b39ae57f48eb9c57a7da31fd7c"),
		new("craft", "Carpentry and joinery/build brass-faced wood textile drawers", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_textile_drawers_01"], ItemSeederOwnershipPolicy.StockAggregate, "e0f14bbb97cab382ad613ac0875f405b68ba1a1b65cde9c7d9f8b63e4042e3b3"),
		new("craft", "Carpentry and joinery/build broad cedar carpet chest", "crafts", ["renaissance"], ["item:renaissance_furniture_persianate_court_carpet_chest"], ItemSeederOwnershipPolicy.StockAggregate, "3a007aef63e1c681c60e8fc6c565faf8a3fd05066c3a10db49daff148f3e57a2"),
		new("craft", "Carpentry and joinery/build broad oak serving counter", "crafts", ["renaissance"], ["item:renaissance_furniture_tavern_inn_bar_counter"], ItemSeederOwnershipPolicy.StockAggregate, "e44919148d5afe3919f7111126c1967aeb6861dc48a8d56f6542e21ecaef1d92"),
		new("craft", "Carpentry and joinery/build broad shell-inlaid teak low drawer chest", "crafts", ["renaissance"], ["item:renaissance_furniture_msea_low_drawer_chest_01"], ItemSeederOwnershipPolicy.StockAggregate, "287d3732c9872a2a7e88483eb5743216bc9ca9e594ba2f2f528aa9b51a672be3"),
		new("craft", "Carpentry and joinery/build carved cedar household serving tray", "crafts", ["renaissance"], ["item:renaissance_container_col_domestic_serving_tray_02"], ItemSeederOwnershipPolicy.StockAggregate, "8be2f54a474c53ae1f6353fadada4555ea10f94d64acd55bff60bd4a693122ba"),
		new("craft", "Carpentry and joinery/build cedar salt-sample large trade cask", "crafts", ["renaissance"], ["item:renaissance_container_rse_trade_large_trade_cask_02"], ItemSeederOwnershipPolicy.StockAggregate, "d1b30d7b16f2baea4d6dbe2a4eb26ef861525e40b7c810a1fe9d77c69958b1a3"),
		new("craft", "Carpentry and joinery/build checker bronze warehouse gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_eth_warehouse_gate_503"], ItemSeederOwnershipPolicy.StockAggregate, "946a37eb7d43c17b90587407f1aa8f8af3bbdbd9de5141d19da23daf9817af3c"),
		new("craft", "Carpentry and joinery/build checker oak lattice gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_msea_lattice_gate_371"], ItemSeederOwnershipPolicy.StockAggregate, "768b80dc659a4fb913ade47f6bb8abaf3b42d1cc13552ac4d705ac6017b670b5"),
		new("craft", "Carpentry and joinery/build checker pine braced door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_braced_door_142"], ItemSeederOwnershipPolicy.StockAggregate, "6397181fd4ffdcbe9ec1187e5f7aff7bb71aee2a0bf1069dcb667bbc7dc250b8"),
		new("craft", "Carpentry and joinery/build compact slatted bamboo household cupboard", "crafts", ["renaissance"], ["item:renaissance_furniture_jpn_household_cupboard_01"], ItemSeederOwnershipPolicy.StockAggregate, "0b2dfbfa9f06d657a487341643132eaed04f567a40b9a22439fb95573e69b484"),
		new("craft", "Carpentry and joinery/build compartmented mission supply chest", "crafts", ["renaissance"], ["item:renaissance_trade_atlantic_contact_mission_supply_chest"], ItemSeederOwnershipPolicy.StockAggregate, "1f8e9b6188acf7c1ce00b63cdcb6eed1d282fcafb6ce8dedadfa366bb3bc9e02"),
		new("craft", "Carpentry and joinery/build deep pale-boarded oak counting desk", "crafts", ["renaissance"], ["item:renaissance_furniture_nba_counting_desk_02"], ItemSeederOwnershipPolicy.StockAggregate, "7eee973e1a09f09282c549a8cf806e8fefac07a3ad69f30e72e1f999f154dac6"),
	];
}
