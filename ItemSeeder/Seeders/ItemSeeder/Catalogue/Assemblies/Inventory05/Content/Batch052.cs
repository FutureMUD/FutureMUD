// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_trade_beech_nail_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b2c35fa104a31d89b3b6074b298a3890200779b245888e76c98e350384333ab"),
		new("item", "medieval_trade_charcoal_barrel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c3cde62ed470bce24f821d0f711d687a0a605661c97f35e33b5848af1075038"),
		new("item", "medieval_trade_cypress_export_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbadd2198dd05898cffc3fd3cbb8009a0ed724b0296825e1f046308630e8525c"),
		new("item", "medieval_trade_herb_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7caf8c313d3c7d332a45c5a3f488d2b6492faffb702af48517a1e9da43e60b4"),
		new("item", "medieval_trade_oak_plank_coffer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b49462c366e5a4b1949547594b5f7b4d0860f55494f2e0587181be074db13bf8"),
		new("item", "medieval_trade_oak_salted_food_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb958adfb7d8e05d02f236a181543b6886ac608f59668ca0b5d8a649e55d1d40"),
		new("item", "medieval_trade_pine_wool_hamper", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "14f411c9c1aed70aa14a09c4ffb4efee66cd34f1c320af5a87cfa35a32fcc3f2"),
		new("item", "medieval_trade_saffron_sachet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "643f8e97ca70fad59b01354ddf22d63ec5e784e32dd28bebe79b3d3cde952e56"),
		new("item", "medieval_trade_sawdust_barrel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cd91aa1aa84f69a17f59c51d42fec0a86e402e5b784298a03296b39702d74d5"),
		new("item", "medieval_trade_seed_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "926e604e532282d0cfb70400207f1e402d765c6cbff0d19b914d43c8594cb816"),
		new("item", "medieval_water_covered_cistern_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "94db1a5201b67200c9db36cca88638e87b9acd8b6074d0f28170588d6a50c39d"),
		new("item", "medieval_water_oak_wash_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad722f14c32d33c372f27d7635acabf2ea0f529e909f4474e3a4be215b8f2172"),
		new("item", "medieval_water_public_stone_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d9291e930f9292802ff37f63f95e6fe9f90500593724d859b414f30e4381486"),
		new("item", "medieval_water_river_filling_plank", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "37ffbc706ef350c62c6859f8298cf8ec43acf77bb15abccbee926df00078e023"),
		new("item", "medieval_water_saltwater_wash_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2442d58f0d6e86594de157b258b5d115b3a8a41d2fde4ed033c409856ae3cc10"),
		new("item", "medieval_water_stone_bath_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b92bb640a245f3f2b3648230c6a1b9fae4b239f6ebabd1d9dde2a681a5784581"),
		new("item", "medieval_water_western_lavatorium_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "58064431050b4b6edddfde3ec00c6d0f50e65ea42fd223b3ea71599c6c511df1"),
		new("item", "medieval_workshop_rag_beating_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c94439716ec2b957f28d63c97fb3cf179696c12e484ce57c8097953cc6fa588"),
		new("item", "medieval_writing_charcoal_stick", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1607e968020547a4b8b121627da95f915ea8df9ec592e669bb78f10086c98162"),
		new("item", "medieval_writing_clay_document_envelope", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6ed2961a1f90adf773251bacdc64ac091b16d538bad07195bff94b2f86c17a5"),
		new("item", "medieval_writing_clay_seal_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c9abcdb2c678333e675b1d04d0c4242c1dd5483c0da6bf1dc7dd14435dbcfc4"),
		new("item", "medieval_writing_fine_calligraphy_brush", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ec0d64277ea59c910b823cef5593f77efe6f237813310e97909d752dfcb8e2d"),
		new("item", "medieval_writing_iron_pen_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3dd4045ef53f704782e2df4da5bfbb14ad81c1246bde03b0f8d7294833972f5"),
		new("item", "medieval_writing_jade_inkstone", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ad5a44aaa409950bbbe12ae2766a5d21f05515568c01a344634e5b0ae85044e"),
		new("item", "medieval_writing_lead_bulla_blank", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef094be70343f7e37cf2db5c00137936418ef32ca44e0261717165bf083bbc16"),
		new("item", "medieval_writing_locking_archive_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "19eb0d23b373c5f3de8cad882816bb8a2eff64b473fad5dee626ca588e800d29"),
		new("item", "medieval_writing_parchment_label_tag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "129500d9b5f63466ea56b4ec7c5465317ab4bce9ca6599e5fb84afb2b459d69b"),
		new("item", "medieval_writing_parchment_stretching_frame", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c275aebb6857e2440feb03c8247f5783753e6e2b330f0cbb21a4be5dc04e1f5b"),
		new("item", "medieval_writing_scroll_label_tab", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c024a375a94f6858e5e722f1898c48812dccee554571760b1b100090d721c36"),
		new("item", "medieval_writing_sealable_rag_paper_letter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a818d4a35074235f72bae1a49a965fc2cb5fd786672839997bbafeae20647585"),
		new("item", "medieval_writing_slate_roster_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0e3214f2bfaf58aaabe00cb93c9a75a4d21ff781d33bb692273a97382558119"),
		new("item", "medieval_writing_wrapped_paper_manuscript_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24d6575d99fce75677c6d8cf1ae25722742251968a4e083fd428d1ae342bd574"),
		new("item", "preindustrial_door_braced_door_02", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "42fe1ccc448540984ad5b2c862199864949a081a44fbcee3d554df83f8908ca2"),
		new("item", "preindustrial_door_grille_25", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c5a21ff1aabbb8add5058759669cc6c9e3521921f045c9b2da81c8ebc8a2878"),
		new("item", "preindustrial_door_keyring_89", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc24097df6d7f2e3328500e9a237d96f1169f7137f90e4e98eac89973c345d6f"),
		new("item", "preindustrial_door_lattice_gate_35", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a11f4bff40b02fd8c33b6bc3bed4937dc992f30dc1a42cff1bae50b822fc861a"),
		new("item", "preindustrial_door_lockable_door_17", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0898257e790f9846df845236e83710dd1406e16428a1c10b3df9bedb284240e4"),
		new("item", "preindustrial_door_lockable_door_31", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad64f0c5a3ced69c4581311ba6a57fe96bf4cbb9d496decf043aa8170de21449"),
		new("item", "preindustrial_door_shutter_05", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03552ead7b25d5cedb15e7518456e1329cb8bfb363c3756b156f4b5a60ba873f"),
		new("item", "preindustrial_door_warded_lock_76", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81507e94c543b96c309e6f2a5e9775bb8cc75140535be2097591adbcc7c8f0ba"),
	];
}
