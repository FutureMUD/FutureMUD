// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_layered_uchigi_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a7240bdcd26bd82fc8dcfa1c45770ceca0cbc82bea712936e6e185c6091d0f7"),
		new("item", "medieval_light_birch_bark_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b112117a904da43335559828a696347f7faa1ce0157b1c591ae1146fe38e55f8"),
		new("item", "medieval_light_clay_saucer_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa62813abb3e05df9b5d1d038e934cd4f70b936a48991dea553ec402f20a76e4"),
		new("item", "medieval_light_east_asian_porcelain_table_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1eaee4458ecb1bf6e5df551c23403792069b730d335fed247fbd1c330ae3658c"),
		new("item", "medieval_light_islamicate_cedar_lamp_shelf", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d0b7f443403698316f5ed56d366d27e7740975d11765b6385736aa9a14b8cf5"),
		new("item", "medieval_light_pricket_candlestick", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cee3fa487ae5f129c67dc0145e96ec34252948bca0087d1695d5dd5f836d2dd9"),
		new("item", "medieval_light_travel_oil_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb544856fb56754261174e0d6e6e0d507128a7e94f02d0fc63701ba2cf8a9abf"),
		new("item", "medieval_linen_izar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1e7cb44df7e1f2eb28f61d2711c20f9103ed9f86d99be3f8de0731a230d2e77"),
		new("item", "medieval_locking_domestic_medicine_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "736f8df36b10e52f9cbc3ddf255afd74b36a9cf208b25a8ecabc9c5332cb5c78"),
		new("item", "medieval_locking_religious_treasury_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cb0ca80afda29d0a4f028f4ab2a301db0ea3577a9655f4e227601cee7bc56fe"),
		new("item", "medieval_locking_trade_customs_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "29321c70feea18b6667962240fd94b5b74a7cd0cc5dd74f58a8ebfe6bb59d0ee"),
		new("item", "medieval_locking_trade_dockside_bond_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c67fc8622b28347c7c25a5b7ed7b6b38ba61a97480aba2dbd76ca375b37f2d1"),
		new("item", "medieval_locking_trade_teak_spice_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b747d80e38d8c9d51acf75776da7a9807a5a2d6cb3bcbfbf90c134cc497b7e2a"),
		new("item", "medieval_locking_trade_weights_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "44ca2620deb44a4a87188549e60f3268c12142a3f20dd6944f1d1d28c42373b2"),
		new("item", "medieval_medical_battlefield_medkit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9745980f3f272da5d68bb64309984657e6923de9e104434d1120dc9dd43e44ec"),
		new("item", "medieval_medical_bronze_forceps", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3857f12a754bf4e720554f0e3c960e83b278b3fd37618be80cfb0028b136475"),
		new("item", "medieval_medical_clay_cupping_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e0096a205bc2e72de7dc1083e4ba41fff8528ed6f1d1b931c550cb79f203e44"),
		new("item", "medieval_military_cavalry_adarga", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7dadcce28dba922658fa010ce29932f2d600f39fe818dd4f66ba84e5a05cf6c2"),
		new("item", "medieval_military_compact_heater_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f562fedd3a0692d30ebe25b8cd6bd78df0851a0d8d3dc7360396f99372f967f"),
		new("item", "medieval_military_field_point_bolt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "60d264d0e554ff17f8feb427379805e057aa60a5b3e7c65aef3f04f8a861c5f5"),
		new("item", "medieval_military_fine_hand_crossbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2de5919a27735e2c1d60096042882b1a603ce60ee93c18350e4a45cbbaecfc11"),
		new("item", "medieval_military_guarded_leather_gloves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ed75b590eee612ab1ee2b18b780cad61360d88a97d1645733e4a01d5eb856e4"),
		new("item", "medieval_military_laced_hip_plates", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3bbf78a0ae83be43373322873fb65dbc126a0e677dfa4b4e3dde28244d905c5d"),
		new("item", "medieval_military_lamellar_croupiere", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "308f0e1a4426d1d2817b54a8250f96a87225e332e9462128102181c0d124194f"),
		new("item", "medieval_military_laminar_cuirass", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0dfe8c2854434662d63bab590302dbeca77b161e86564ae3e397d3ff92e7b202"),
		new("item", "medieval_military_leather_faced_tower_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "415e493214f5c4317fefa05f8d61899d203aa89af09cd3ba18c562643da76543"),
		new("item", "medieval_military_long_cavalry_kite_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "995734b027de28f1a833a2272e32d69ddf9a4c5438c1685d882c76dd1e03e3fa"),
		new("item", "medieval_military_padded_arming_doublet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0e89798ce7eb4b145990867f927203c214b6a2429c7ebb9b489f7b18729e820"),
		new("item", "medieval_military_painted_standing_pavise", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "82c183e922b29ca906901415719943360aa88294df69bfbe9ca0a4d1c7110f52"),
		new("item", "medieval_military_plain_arming_sword", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c179e0a0aa393e1ee5ad4c2cbb522dc52445f91fc75df7a10f852c95a4e33d81"),
		new("item", "medieval_military_plain_caparison", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b20f4673fabed9302b6dee02a1aca43a192c021d108bf63aceee3f3403ecb13d"),
		new("item", "medieval_military_plain_round_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "78c705133f0d1119726e974573b0932b3a6548d3cf6096f45467afc572983dd2"),
		new("item", "medieval_military_plain_spangenhelm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfa5a5c021192ac67ca66c7d59d48d3253fa31380b86b5c22cfdfe7fcda24691"),
		new("item", "medieval_military_plain_war_saddle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2711294e0942089af5a1c8153aee56f2dca6a9e19238efbae8ba34c947c7e932"),
		new("item", "medieval_military_rough_field_point_arrow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1cacbe1af3f96914120a60e4f060a891fc4fbba63cc11d4730706ee6fe64056c"),
		new("item", "medieval_military_scale_bracers", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80175336caf2cf7f66e785c9d920cf8508b6c5c7553a9dfdd688b470caa5e57b"),
		new("item", "medieval_military_short_sword_waster", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ecfd6afea61b8afeba236a834094a5347a71188daf2cf3b599fd0ab3ea8e56b"),
		new("item", "medieval_military_sinew_bowstring_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e630a64c8cf210398472c7139e0b2681ab2841d2d68c6b1c842392b205457b1"),
		new("item", "medieval_military_spiked_steel_flail", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f0001863872d7c512c652926837d08a6a0fdd73e3a7eb3b1b7b05c62ec850c3"),
		new("item", "medieval_military_training_mace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eea4786b6d6e684e48e85660669e99cf48cac80263ecf4445330b0de5752a665"),
	];
}
