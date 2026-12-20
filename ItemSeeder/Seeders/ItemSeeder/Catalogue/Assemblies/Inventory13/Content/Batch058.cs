// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch058() =>
	[
		new("item", "preindustrial_writing_toll_ledger", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c848940b9670c0655f8e3a2aa6bde1f9dc5692e225571e15ed6d7ece9ccf99b2"),
		new("item", "primary_production_chalcopyrite_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "431b25586033b094b02808e6628dc854d88c29595fb4c4b6ccb0b59becb9ffa6"),
		new("item", "primary_production_obsidian_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecdbf40124ec06aaffab7cdd8723ba31e2da3e204a1212c8f83c73656d15d895"),
		new("item", "primary_production_pitch_kettle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "211b34c8529f3aa7807a562fe0dba651f3837916e394fb338c1590c739aa00ea"),
		new("item", "renaissance_art_painter_easel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dffd0d59140b8e967f325cd6a3a47cf222f91d22a51080a05c6e260086a04f58"),
		new("item", "renaissance_caribbean_cotton_loinapron", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eea19e083a134b440b8b6ad0b6dc0c62a0490c96a860a7bb007556ab112868bd"),
		new("item", "renaissance_contact_hybrid_lacedtunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f9305243504fa4e46e6a7beddd6b871436c6c7b9919049df6b23aa20d18a5b4"),
		new("item", "renaissance_container_eal_trade_document_coffer_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "206a9fbd11eb55c0994d315300441f5cbbb3dffb35da2f1b8f12a47cf3c0c594"),
		new("item", "renaissance_container_ind_liquid_medium_storage_jar_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb5bc98c79e9039faa1813e7001ed0fa9d2aaf7af3540dbfc9ecdc4c54991b7d"),
		new("item", "renaissance_container_nac_liquid_pouring_ewer_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "117a32a36890871548c5bc49f30b124aab48bcb76205a7554a17e4dd831ef17f"),
		new("item", "renaissance_container_pip_personal_back_pack_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6875517e1bfb4b3d4377ee1510d40abe8e5deeca383c4c313b0b24390364af3a"),
		new("item", "renaissance_container_pip_trade_deep_trade_hamper_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "73fb9e456978665d148e2b4174d9d03573b0880b7f1b969f90f093ffba07f675"),
		new("item", "renaissance_container_wer_liquid_drinking_beaker_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e118e64ab8133168afd5f17eedcbd2403f6ab00614cfac1cf4858ae776c2afc"),
		new("item", "renaissance_container_wer_liquid_pouring_ewer_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88637f13ae61cb83576708a883c7f12a7ef6d2cd8858caa6485edc0aac6ee943"),
		new("item", "renaissance_domestic_atlantic_contact_carved_wooden_bowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4febb37f34d8acbfd715e41e34b07b5f38864cac61727501d90eaa320870cfc3"),
		new("item", "renaissance_domestic_east_asian_literati_storage_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "57297aafeb433f1abb3e91fdb35214b6c12985417febce6086998557167ff69c"),
		new("item", "renaissance_domestic_elite_household_export_bowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7acf8b74ad7d26b5aa730532722af41bf0423eb437ea89edeeb98b7e5f38ac00"),
		new("item", "renaissance_domestic_persianate_court_engraved_ewer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a53fb92a7a8568d2454a07777c47be484f03b1098e47fd13411c8b508d19913"),
		new("item", "renaissance_domestic_persianate_court_lustre_bowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2d24e894f0a5f2b8cf0993b189d5af46c12fd026821dfca2942be31e1057204"),
		new("item", "renaissance_domestic_tavern_inn_stoneware_mug", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19e24c2aee4c14ac1adb08851e1e63de57ad89f7f0c306062103a120f076c854"),
		new("item", "renaissance_domestic_western_counting_house_merchant_salt_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c61541bd55683b24d4c84c67328c19d4a302e48f62a9d157a28f2607dd0677bd"),
		new("item", "renaissance_door_aca_barrier_432", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c320dd0b3d51d766c6338d8f4551d57c2325f9a8df4e16fbe06795cfb6a6a8a"),
		new("item", "renaissance_door_aca_lockable_door_437", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "517da1bc00232c43e5ada16814f019524a544f239caa824407153fd9399a2b65"),
		new("item", "renaissance_door_and_door_bar_583", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9d90f90563225a32d005e580d1f2f3c93f0ff623e5c2a8bde537a75c6d1ba0b"),
		new("item", "renaissance_door_car_hatch_601", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1cea8fca914d9e1d219b24e9e8799b5703d8f0232546c94f9110e289aad68cd5"),
		new("item", "renaissance_door_cef_braced_door_128", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54abdc8fbe20114464b9d0d924531215bb59c2db66e12a9a30b6911d4889514b"),
		new("item", "renaissance_door_col_lockable_door_647", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f5fb3278ae37e1bbe03ed0ec23fb29d0bdbae48594044e520b82503f8174137"),
		new("item", "renaissance_door_col_lockable_door_661", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "977f1ad90da8f3a6c4ac4e178e93fd0c5835591dfa52167df05590cfc2ccc919"),
		new("item", "renaissance_door_col_warehouse_gate_653", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d01c458ad0dbc71e66638ca4553805cf5a58fbacb4c8124854e322b2cf5ccb4a"),
		new("item", "renaissance_door_common_barrier_96", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b26c697fb37ea85c0f65129828b41af380aca78d385eebafef6b6a3e7cb2d2ad"),
		new("item", "renaissance_door_common_door_latch_201", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c742fc71f215ecd6ad5f28f7b6452e027599b4789b36ef70c97a0e5bce4dcf0f"),
		new("item", "renaissance_door_common_escutcheon_225", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "622a73efff3bc09390568400421f65c85873377cf4d22aab77712b5e306bbac0"),
		new("item", "renaissance_door_common_gate_dropbar_172", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95526c51409fc3805981952dd3a7b9b92509ac7fc5f4615b2bd6687f38a53ec1"),
		new("item", "renaissance_door_common_good_warded_lock_212", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "060057d65af99e7e852ff815d424082f2903c8e67ca965179248f0c903963cf0"),
		new("item", "renaissance_door_common_grille_67", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef490ff79bb9380cef576164e057fdc0f0c1b37d78748d53d53dbc2d46e814ed"),
		new("item", "renaissance_door_common_hatch_125", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87062ee9be368b2bf24e7ee37bf3f67f30afa62c2033d78de0661ae7f50607b0"),
		new("item", "renaissance_door_common_hatch_13", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb2b80eb3432f62af7a3abb94e0cc38b85265ce2ee76dff513f5c9eaf4f6f8ac"),
		new("item", "renaissance_door_common_hook_latch_161", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3bdf029eb174945697302e48ffa140b87a310a07de724f73eadafd39ed9fb98"),
		new("item", "renaissance_door_common_lattice_gate_105", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd8a7d6eb0bf2d58d026d9753bebb85987d33b6a0316ece01fc86f3191a7764b"),
		new("item", "renaissance_door_common_lockable_door_59", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f76984e811691e7c5be2c86b1e1ef271d290c504d4164bee1adaa49367b3b15c"),
	];
}
