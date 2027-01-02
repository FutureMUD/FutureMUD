// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch058() =>
	[
		new("item", "preindustrial_workshop_lit_forge", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:preindustrial_workshop_forge"], ItemSeederOwnershipPolicy.RequiredRelationship, "3b3caad17e53e6fca42f3bc2115c43c2bef2711ad141bd29e8f0211a9f7e77ea"),
		new("item", "preindustrial_writing_fine_quill_pen", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18c6395ddafaa1540ac54fa2f1119098718f62e2aef744deb3d5c5d9bca3906a"),
		new("item", "preindustrial_writing_ruled_rag_paper_sheet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "55e8e1d698f4159603e51e1e0eb19f7e6dc92a4547694ce1a009f62765f3d371"),
		new("item", "primary_production_charcoal_clamp_site", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c724caff4fd3e19447baf91f1fc5a1e757598b34702380cd94cf5181486ddd1"),
		new("item", "primary_production_furnace_bellows", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f883747194490e47f450971d3f044fd6642b4c45b471d8221670a9a882a7d2a"),
		new("item", "primary_production_glass_furnace", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6126fe877f26541e6f721913d73ef3a14ac0810cee11cf69b9551488bae9f78"),
		new("item", "primary_production_kaolin_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5eddd3759c047667934ec09c1ad299747b8f85c239568854bcdb452c78c45327"),
		new("item", "primary_production_limestone_outcrop", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f405a275da1003f3ee2a9c4bb511a637c27b5dcf908578834628f88e7783b01"),
		new("item", "primary_production_peat_bog", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd0bce835aac31c573ffd4151fcc8212c83b1ba14fdb8ce87958f546f854e2c2"),
		new("item", "primary_production_placer_gold_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "32ceed47ba82afa298da5025c9322e9fd0dfec580060e169f5d03b37b5e4f109"),
		new("item", "primary_production_point_chisel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "58f36d6718d96d10bf7eec7e52deb34fab9566d8610a023c2d35d2853d20f337"),
		new("item", "primary_production_rock_salt_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cbfa80e6cfe92b72f5f12262508295d4982b5e66b640e578df1fdb2d50815cc"),
		new("item", "renaissance_africancourt_raised_woodensandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f098412364586fb32745f46d1120293c186c2a7ca5efa34ba15b712dd6e6c0ec"),
		new("item", "renaissance_africancourt_structured_crownheadcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "287a5ca149a2d954ae3005aecd1e8d573e13b189c0e90143a4a590415b4c2198"),
		new("item", "renaissance_container_iba_trade_marked_commodity_sack_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01d617cfd14f2b20dcacb254c7a6cdb73ee71c6a72ecd450ca7b4c031556e189"),
		new("item", "renaissance_container_mar_trade_large_trade_cask_10", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88cf32be9d0d669e19c588fcaac198ad0c40ad4907b59d7d0f1aefd9113d06f7"),
		new("item", "renaissance_container_msea_trade_transit_trunk_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad06fea4b95d2e96067aeed94167a27029f48b95ea7a2e83eed0b22633111042"),
		new("item", "renaissance_container_rse_trade_sample_lockbox_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5b04c59e95ae9b3cff618a490803c9bfd8b089af8cdc6d42e913da268ab7ecd"),
		new("item", "renaissance_container_sai_domestic_table_service_box_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2d582aea4cf471496eb64f77219dd18b30f37a488c5e773849c58192ff92c7f"),
		new("item", "renaissance_container_sas_trade_large_transport_jar_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc7fc25ce0d8579636215b76a016eaea7a50e4953300e8f400325728f85c8ae4"),
		new("item", "renaissance_container_sem_liquid_stoppered_flask_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2c65283f7350ecaf33cd14bd15ffd5a59d76022c2ce78e3afd694d4da3aaf7f"),
		new("item", "renaissance_container_stp_personal_waist_purse_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2afc3cac5feb95f1abcfe6dead1b351f21635f8c2eca621b5d8eba2cadbb2e3e"),
		new("item", "renaissance_domestic_andean_storehouse_cooking_pot", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0bf560a786b6b5f8aa4a0aac0a1457621fd390785661e223068ee03fd161004"),
		new("item", "renaissance_domestic_apothecary_perfumer_syrup_bottle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4924db3f63464839af1bb035c5e89bfdbfa9f0b98aa0ed7f642d5e8cb2301e0"),
		new("item", "renaissance_domestic_atlantic_contact_caribbean_gourd_cup", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e6f09d36c522c4ff47499a1875718fae5817e680c3936922f9c4bd089e3cade"),
		new("item", "renaissance_domestic_civic_guild_tankard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c3e237c9d7d7d65605eb88582dca966dbe0e7504c54eb7253a698d22fe5a0b8"),
		new("item", "renaissance_domestic_elite_household_crystal_goblet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28d4078045be90f29fda2165a4df160575e8a77954c20b480dcc788e91a45abd"),
		new("item", "renaissance_domestic_mesoamerican_market_gourd_cup", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d04212387eb36f20e3930ddef9937340a20e28300298a3e7afe7822235c156e6"),
		new("item", "renaissance_domestic_sahel_redsea_indianocean_brass_ewer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d23d915c4869b4f0c91d3a88e69d48d462ab0505f61ede580365fda711bd90fa"),
		new("item", "renaissance_domestic_southeast_asian_port_rice_basket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3349ccbc0a1e20b23e1b94e4bfc79fdd1313c94b8efc5e9f600f0a0a7030f18"),
		new("item", "renaissance_domestic_warehouse_dock_mess_trencher", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c582e7180e015e8c9fdd06af42424995508cf56d898629210c7a60a4881011f"),
		new("item", "renaissance_door_aca_lattice_gate_427", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7f785e91757ac30efaf6fa74d55e377eb72be570a476c3bd5bdb89f2c98d453"),
		new("item", "renaissance_door_aca_lockable_door_423", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "35c21d4c365d177cbd4cc33336246e1daa929367f00b1f477d17dd8e6ef32918"),
		new("item", "renaissance_door_and_door_latch_581", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9c482a98094b9ef2a78c30c87daac8d1ef72ffbf158d1d9e403d0ff66220f86"),
		new("item", "renaissance_door_and_panel_door_561", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "886debe88bfcf6ab04468c652bc4cfeb78ebbbd698359227130e8cfb0692a6c5"),
		new("item", "renaissance_door_car_ring_key_608", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a82914655c4e8c9505ebcf925e8d2e843f09ed292a05550071a978a12bb932d2"),
		new("item", "renaissance_door_car_secure_door_592", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9dc6b760221513adce527e53bb470e072bba34e41937750cf279502068662e33"),
		new("item", "renaissance_door_car_warded_key_607", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ac4640aa75dcce0d939549f1ee474984313e63106f748a0240063fdb7e3033a"),
		new("item", "renaissance_door_cef_ring_key_132", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa19179f1e97748543172caa964665c5b93b266f7b633907afc37f7caa9cf27e"),
		new("item", "renaissance_door_cen_hinge_pair_84", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4acdcd3a5f1216ab7d7ad0bd13b0c13c0e1d642854181c47896a742a559abdab"),
	];
}
