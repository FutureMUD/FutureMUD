// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch008() =>
	[
		new("craft", "Carpentry and joinery/build rosette wood screen door", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ott_screen_174"], ItemSeederOwnershipPolicy.StockAggregate, "b8bf6c47b612c595a454d0c2d1f4eb7e617cc15bd77ddaf735141f74545d93e5"),
		new("craft", "Carpentry and joinery/build rosette wood shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_qing_shutter_290"], ItemSeederOwnershipPolicy.StockAggregate, "e1697d6417d590c95b7d11484a06f0ca2408a78632b70726c5f9ac7a2b2d87e0"),
		new("craft", "Carpentry and joinery/build shell teak wicket gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_sai_wicket_462"], ItemSeederOwnershipPolicy.StockAggregate, "08205ca9159935866672e02c9921b8bddb53828d370f49d5703176c98ee6bacc"),
		new("craft", "Carpentry and joinery/build shell wood shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_jos_shutter_328"], ItemSeederOwnershipPolicy.StockAggregate, "4c3e95418c785ddb8715db01e983d211aa29b40541574173895c5ae39825f696"),
		new("craft", "Carpentry and joinery/build small joined beech cloak cupboard", "crafts", ["renaissance"], ["item:renaissance_furniture_cen_cloak_cupboard_02"], ItemSeederOwnershipPolicy.StockAggregate, "6e500dc9da9cb23261833fb60439f40992fdd3a8827f667950095e2697433205"),
		new("craft", "Carpentry and joinery/build stacked cedar clothing chest", "crafts", ["renaissance"], ["item:renaissance_furniture_japanese_ryukyuan_stacked_clothing_chest"], ItemSeederOwnershipPolicy.StockAggregate, "50bbf7e2db51d17c7566d59b14c0fbb6f43d1db99e01e03dd86d537712f2e56a"),
		new("craft", "Carpentry and joinery/build star cedar braced door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_braced_door_58"], ItemSeederOwnershipPolicy.StockAggregate, "068007aa473349242e00702e533506463f109d9de934a5719370ccdf06b1e12b"),
		new("craft", "Carpentry and joinery/build star wrought iron barred barrier", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_barrier_26"], ItemSeederOwnershipPolicy.StockAggregate, "e6eb5c137ccab0a63fb5f773f09f44a1b6ba88ffb30d1f6b8ea0305c0c146d21"),
		new("craft", "Carpentry and joinery/build sunburst brass metal grille pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ott_grille_182"], ItemSeederOwnershipPolicy.StockAggregate, "8733750f2e1f1ea084f289acf2650fa1ec2743ff386466e19ec62c10cbd88a9f"),
		new("craft", "Carpentry and joinery/build sunburst bronze barred barrier", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_barrier_96"], ItemSeederOwnershipPolicy.StockAggregate, "207efeb4ba4ddf690bf60a17d2145ac05e1a92aa35eecbbdbfca8d3230bb233b"),
		new("craft", "Carpentry and joinery/build sunburst cedar door leaf", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_spa_panel_door_533"], ItemSeederOwnershipPolicy.StockAggregate, "542cf6e61e82323fda9678415c0920e222dd685d01aa3a0f7fb22cd6fab2072a"),
		new("craft", "Carpentry and joinery/build sunburst oak courtyard gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_mrd_courtyard_gate_255"], ItemSeederOwnershipPolicy.StockAggregate, "ec096002c29bfc0b9506e8f240d4bb3e02d6fd018696acc4fac2e5817910cc20"),
		new("craft", "Carpentry and joinery/build sunburst pine braced door pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_braced_door_72"], ItemSeederOwnershipPolicy.StockAggregate, "f0165bfdec9bc02ae5d03b74a08de1379fcafa043e9efda57445a57398bd11c6"),
		new("craft", "Carpentry and joinery/build sunburst pine secure door", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_secure_door_32"], ItemSeederOwnershipPolicy.StockAggregate, "52aed472057e70922bb470c4b738d326c2092ed8ce9aff76d036b5b8e8f01915"),
		new("craft", "Carpentry and joinery/build sunburst teak courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_courtyard_gate_08"], ItemSeederOwnershipPolicy.StockAggregate, "1b790167ff4fb9850e888963d7a36f2d2a3730ef02c281edd45965dee393acbc"),
		new("craft", "Carpentry and joinery/build sunburst teak wicket gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_nba_wicket_98"], ItemSeederOwnershipPolicy.StockAggregate, "c07ffd32b0717deb41c34c574d3be5242846cbd8f22bee34d41e5300d54b8973"),
		new("craft", "Carpentry and joinery/build sunburst wood shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_car_shutter_651"], ItemSeederOwnershipPolicy.StockAggregate, "39aa896ef08a90a41dbeda15d835c38aca22abb1558578b1688c90290a20a219"),
		new("craft", "Carpentry and joinery/build tall low bamboo open display shelves", "crafts", ["renaissance"], ["item:renaissance_furniture_jpn_open_display_shelves_01"], ItemSeederOwnershipPolicy.StockAggregate, "4f7a5c911a6a6204a020403a84461311c1e47f6559195c6a772c923bad46feea"),
		new("craft", "Carpentry and joinery/build tarred shipboard provision rundlet", "crafts", ["renaissance"], ["item:renaissance_trade_shipboard_purser_provision_rundlet"], ItemSeederOwnershipPolicy.StockAggregate, "1d211428c56c5c25b62933b3092bec5da2028de8d6e2a61fd84d621df94274dc"),
		new("craft", "Carpentry and joinery/build vamplated cavalry lance", "crafts", ["renaissance"], ["item:renaissance_military_lance_vamplate"], ItemSeederOwnershipPolicy.StockAggregate, "23ebaa78a8e5c5a86dd273c2615fa8fe4a4baec588582b59a42f9dcd18e9a01c"),
		new("craft", "Carpentry and joinery/build vine brass metal grille", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_gb_grille_49"], ItemSeederOwnershipPolicy.StockAggregate, "92bc85247bc6a8f5cc79996781d2ee0fc18ee4afa5c6127d68d8745f162b6fe0"),
		new("craft", "Carpentry and joinery/build vine cedar shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ena_shutter_575"], ItemSeederOwnershipPolicy.StockAggregate, "1c25ad0f5a85012bc33fb1c5c8e2e76119c86a55f6775272b74217fbf29fec17"),
		new("craft", "Carpentry and joinery/build vine teak lockable door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_lockable_door_59"], ItemSeederOwnershipPolicy.StockAggregate, "b1f2dd754cbef9cf8471c57132237ad54b2388a75d974fb4a765bfa6331db8c8"),
		new("craft", "Carpentry and joinery/build vine wood door leaf", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_nba_panel_door_85"], ItemSeederOwnershipPolicy.StockAggregate, "848092461c35213bd6529f9e75697f470da637bcd6f82304ea60603dc4b75fd3"),
		new("craft", "Carpentry and joinery/build vine wood shuttered opening pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_shutter_75"], ItemSeederOwnershipPolicy.StockAggregate, "50682ef9c4fc7ce7b8b3e65d4c5d70fef006aa3f2bd17d4534734954a67b10e3"),
		new("craft", "Carpentry and joinery/build water-wave wood lockable door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_sic_lockable_door_269"], ItemSeederOwnershipPolicy.StockAggregate, "ed48599227df17a212d293a27af484bcd9ad952072635ec15005f3f59a29c0ae"),
		new("craft", "Carpentry/carve acacia household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "74741dcfa4e47b736b5e540409d4f63ea6c2d711b17aa8a9ccf53240bc8b9329"),
		new("craft", "Carpentry/carve ash household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "91db60e7131e83b075535a16b7bb0cf3a579747c72e5f85260306331b920bbab"),
		new("craft", "Carpentry/carve willow household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "658b443814e039d37a63afa07479e28459793bda220a738423f77a7bbe90982a"),
		new("craft", "Carpentry/make carved wooden meat platter", "crafts", ["antiquity"], ["item:antiquity_tableware_scythian_wooden_meat_platter"], ItemSeederOwnershipPolicy.StockAggregate, "8861cdb6c7e297857c5ef3c7c0c3aafca86c427e65a0ae551f5dcb2c4bcf359a"),
		new("craft", "Carpentry/make linen-cord clay wire cutter", "crafts", ["antiquity"], ["item:antiquity_wire_cutter"], ItemSeederOwnershipPolicy.StockAggregate, "63505e3757ff9dcd9212e0e5634b033d95c6cd7711ddf8b116eadf435965e792"),
		new("craft", "Carpentry/make low display stand", "crafts", ["antiquity"], ["item:antiquity_low_display_stand"], ItemSeederOwnershipPolicy.StockAggregate, "3584253d07895c001ffef72fe4ad11ccb04eda857d6fe7beb486354606507ce8"),
		new("craft", "Carpentry/make marked wooden measuring rod", "crafts", ["antiquity"], ["item:antiquity_wooden_measuring_rod"], ItemSeederOwnershipPolicy.StockAggregate, "4f61a78f466a1c1cbd92352654bf15e73c61b322b3c7c5ebb4964077faedebb7"),
		new("craft", "Carpentry/make oak leather stitching clamp", "crafts", ["antiquity"], ["item:antiquity_oak_stitching_pony"], ItemSeederOwnershipPolicy.StockAggregate, "485a9ca7467fda799d98723a7f5147c7e03d27fa5af655773037c20c759dbc4e"),
		new("craft", "Carpentry/make oak shoe last", "crafts", ["antiquity"], ["item:antiquity_oak_shoe_last"], ItemSeederOwnershipPolicy.StockAggregate, "93ae542b7b2ad06a3b0cd840553b0b576d050fdcbbd5073535d337c62bbe8070"),
		new("craft", "Carpentry/make plain storage chest", "crafts", ["antiquity"], ["item:antiquity_plain_storage_chest"], ItemSeederOwnershipPolicy.StockAggregate, "e47d91729b1b48ff5734df805e772ed31326646441b4412bc0f8dddfa997814f"),
		new("craft", "Carpentry/make set of open document shelves", "crafts", ["antiquity"], ["item:antiquity_document_shelves"], ItemSeederOwnershipPolicy.StockAggregate, "08a6cb96b39ddf6dd2330fc9bb78f3877373e0fe02416965e3bb4303ea64356d"),
		new("craft", "Carpentry/make stepped pottery display stand", "crafts", ["antiquity"], ["item:antiquity_pottery_display_stand"], ItemSeederOwnershipPolicy.StockAggregate, "d8bc004014e24eb9405f728be6b157f9d18f418266a28c5776c1d45a3b9ebd75"),
		new("craft", "Carpentry/make wooden corpse bier", "crafts", ["antiquity"], ["item:antiquity_wooden_corpse_bier"], ItemSeederOwnershipPolicy.StockAggregate, "418452e03e150172b012a8b270a44a184cfe79d29ba06f2e14da9cb0a3a60605"),
		new("craft", "Carpentry/prepare pine furniture timber stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "896439d89fba2483fbf1058bb4903cd266cee9e6bd5673facd7ca8d5b7a326cf"),
	];
}
