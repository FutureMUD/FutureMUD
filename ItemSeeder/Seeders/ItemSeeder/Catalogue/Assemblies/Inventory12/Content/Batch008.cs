// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch008() =>
	[
		new("craft", "Carpentry and joinery/build vine teak courtyard gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_car_courtyard_gate_596"], ItemSeederOwnershipPolicy.StockAggregate, "ed2d053ad588cb413e0ea571ac06b090a4c7272df33caa84749fb60af31bc5f0"),
		new("craft", "Carpentry and joinery/build water-wave brass barred barrier", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ind_barrier_516"], ItemSeederOwnershipPolicy.StockAggregate, "80afe420eafd9b126229c703197cb58aa896019497507c54ae7d4bb3338e53d0"),
		new("craft", "Carpentry and joinery/build water-wave pine lockable door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_stp_lockable_door_409"], ItemSeederOwnershipPolicy.StockAggregate, "179100654bc05361836abee9975cb3eacc9ca30a6c80d8227ea81b9a9bf01040"),
		new("craft", "Carpentry and joinery/build water-wave teak lattice gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_nl_lattice_gate_26"], ItemSeederOwnershipPolicy.StockAggregate, "45f545c117b625c3cbe325f3a1af7695ac27d682933b9bc63d28342b7606db2f"),
		new("craft", "Carpentry and joinery/build water-wave wrought iron garden gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_rus_garden_gate_162"], ItemSeederOwnershipPolicy.StockAggregate, "dd87dd697069474e73aee0ef06ea0633aff4b6872ad13759fe99666e38933234"),
		new("craft", "Carpentry and joinery/build wax-sealable coastal account chest", "crafts", ["renaissance"], ["item:renaissance_trade_south_asian_merchant_coastal_account_chest"], ItemSeederOwnershipPolicy.StockAggregate, "4c369ead6fd98ea93e387038bd524585b5ed08405c3c0a29a68299e9d1f306dd"),
		new("craft", "Carpentry/carve pine household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0f48f8158c6fabef07c980912bbd73d33a6d5b4f075b6275747b64624337b8e"),
		new("craft", "Carpentry/make ash armour stand", "crafts", ["antiquity"], ["item:antiquity_ash_armour_stand"], ItemSeederOwnershipPolicy.StockAggregate, "f06e51ea855e4b34fd7c3051db59f17e86b66a2696f8bfd1dbdda429e2e3dbb6"),
		new("craft", "Carpentry/make bronze-bound chest", "crafts", ["antiquity"], ["item:antiquity_bronze_bound_chest"], ItemSeederOwnershipPolicy.StockAggregate, "972699056d409480573437c25e46a0c0b06f3c4e80d4f8a5fbae349587232196"),
		new("craft", "Carpentry/make cedar scribe's box", "crafts", ["antiquity"], ["item:antiquity_cedar_scribe_box"], ItemSeederOwnershipPolicy.StockAggregate, "d8a7ed5efe96557dbad1520a0eebafcbea559bfd61c9bd8ba584a4dcb7363722"),
		new("craft", "Carpentry/make fine lacquerer's brush", "crafts", ["antiquity"], ["item:antiquity_lacquer_brush"], ItemSeederOwnershipPolicy.StockAggregate, "6599b140821b1a58d836d1f560ddb9ea35797944447c9a8863e6780e031f67f9"),
		new("craft", "Carpentry/make flat wooden carrying tray", "crafts", ["antiquity"], ["item:antiquity_flat_wooden_carrying_tray"], ItemSeederOwnershipPolicy.StockAggregate, "d1062be1319d7e87458c5cac7633a715b2a2949efb12c1edc83dd8c80f3768e8"),
		new("craft", "Carpentry/make hide tanning rack", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:historic_tanning_rack"], ItemSeederOwnershipPolicy.StockAggregate, "48967c2d7a5c69eba05e81447a7922760019b1b12883cacbb895f93bd50e2f89"),
		new("craft", "Carpentry/make large feasting table", "crafts", ["antiquity"], ["item:antiquity_large_feasting_table"], ItemSeederOwnershipPolicy.StockAggregate, "3deb4131ce79a90bed86857b38d670aba6d11adfe92f29f376c0088a8cd31679"),
		new("craft", "Carpentry/make linen dye strainer", "crafts", ["antiquity"], ["item:antiquity_linen_dye_strainer"], ItemSeederOwnershipPolicy.StockAggregate, "4705dd58ff3a24d88bfdff366886d59031516594c3f71826be534f941ea0f14e"),
		new("craft", "Carpentry/make lockable acacia courtyard door", "crafts", ["antiquity"], ["item:antiquity_lockable_acacia_courtyard_door"], ItemSeederOwnershipPolicy.StockAggregate, "83448f61527e88715d5237e7390176c6b7ece2dee6511e96d884b9971c76b4df"),
		new("craft", "Carpentry/make lockable merchant counter chest", "crafts", ["antiquity"], ["item:antiquity_market_counter_chest"], ItemSeederOwnershipPolicy.StockAggregate, "2a1c527133fb59fbbd35b423573ce85b658f1834b8cc9d69648eed2c67b13cc8"),
		new("craft", "Carpentry/make oak cloth tenter frame", "crafts", ["antiquity"], ["item:antiquity_tenter_frame"], ItemSeederOwnershipPolicy.StockAggregate, "0cb6a4fcba8c34763e642ce42edc753e5d2d4cc7ff398d0ffbede3a27824f78f"),
		new("craft", "Carpentry/make oak fuller's trough", "crafts", ["antiquity"], ["item:antiquity_fullers_trough"], ItemSeederOwnershipPolicy.StockAggregate, "e9b439ca3a520509cc33afd8bd5ae39b8ab1e9e6486c3a8cb13cdbb10539bd04"),
		new("craft", "Carpentry/make oak tanning paddle", "crafts", ["antiquity"], ["item:antiquity_oak_tanning_paddle"], ItemSeederOwnershipPolicy.StockAggregate, "838abdd34152723056290226852e99a4376d3f84f801fc46bdc4afe8d0cfc660"),
		new("craft", "Carpentry/make oak weaver's sword", "crafts", ["antiquity"], ["item:antiquity_weavers_sword"], ItemSeederOwnershipPolicy.StockAggregate, "ad38d3ad71e3e98a70f36acde4036be5ed0fc1a88df8e2909a1a8bd53e3f0b73"),
		new("craft", "Carpentry/make padded household daybed", "crafts", ["antiquity"], ["item:antiquity_padded_daybed"], ItemSeederOwnershipPolicy.StockAggregate, "86ad6e7cd6d200f86763bd6f53f8d4d00d3cb57d063c1963bd2898744675fcde"),
		new("craft", "Carpentry/make wooden kithara", "crafts", ["antiquity"], ["item:antiquity_kithara"], ItemSeederOwnershipPolicy.StockAggregate, "166e3a04c2554f3d606fb7a165b7e764271958adac7e4a3afbb923d172468917"),
		new("craft", "Carpentry/make wooden parchment stretching frame", "crafts", ["antiquity"], ["item:antiquity_parchment_stretching_frame"], ItemSeederOwnershipPolicy.StockAggregate, "46c93a33c86f8d500da04727941317a0392cdd83768c12d677806505038d0ab1"),
		new("craft", "Carpentry/make wooden pin-lock key", "crafts", ["antiquity"], ["item:antiquity_wooden_pin_lock_key"], ItemSeederOwnershipPolicy.StockAggregate, "f80539fc3a1e1cc7637e8140012c871bba219b69230c6b80cc75273654e33669"),
		new("craft", "Carpentry/prepare acacia furniture timber stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "88168ead940f42439eb1ddc9c88d7a6ae81d3b267b31649cd29d0c6580fa126b"),
		new("craft", "Carpentry/prepare ash furniture timber stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "17ffd507721b9ad813c8cdc073b41812f095aaf049ef08a56cfd3588033fd5b5"),
		new("craft", "Carpentry/prepare willow furniture timber stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8406ea55e429984d57b1ebfdf940ecdd0bbd83c85379bbf6f8297efcd8cb5b24"),
		new("craft", "Carpentry/saw ebony furniture panel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0fda51e2394a19d3a89ee3161233dd451f5a941f08b8794773e49b0cf81cd819"),
		new("craft", "Carpentry/saw oak furniture panel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6ee40bf53668738c499582fcd8969e7be5b663d7e14698e35f2fe4481d7147d"),
		new("craft", "Carpentry/shape oak tool blank stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f58f5d005d3b436f9dad1155a899b7d557bf5f4ef2a86f99021764aea9baa31"),
		new("craft", "Ceramic and glass work/form glass sherbet medium storage jar", "crafts", ["renaissance"], ["item:renaissance_container_ott_liquid_medium_storage_jar_02"], ItemSeederOwnershipPolicy.StockAggregate, "7bebc25335f16982dcb4ed56043c09fa66e808eaf59bf5077656de72ccc23b9e"),
		new("craft", "Ceramic and glass work/form joined double ceramic serving bowl", "crafts", ["renaissance"], ["item:renaissance_domestic_andean_storehouse_double_serving_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "5f21f6c63d2a0bebaf40cf8071423f12a326a09d8349155ce917c2e84bfef395"),
		new("craft", "Ceramic and glass work/form lustre-painted faience serving bowl", "crafts", ["renaissance"], ["item:renaissance_domestic_persianate_court_lustre_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "d4ae0a04fd230eb1fea85253929e7b824ae94232561b600f12a476c504351429"),
		new("craft", "Ceramic and glass work/form porcelain tea medium storage jar", "crafts", ["renaissance"], ["item:renaissance_container_eal_liquid_medium_storage_jar_02"], ItemSeederOwnershipPolicy.StockAggregate, "687bfd06ea24f88b8d57444c516bd5972651fa6911947d3797ae65b589e47ce8"),
		new("craft", "Ceramic and glass work/form tall earthenware port water jar", "crafts", ["renaissance"], ["item:renaissance_domestic_southeast_asian_port_water_jar"], ItemSeederOwnershipPolicy.StockAggregate, "113e255dd03850e02aa24aaa1d1675aff4ce76dee2b87fd83f9fd5912a5055e8"),
		new("craft", "Cleaning and personal care/make folding cotton comb for domestic hygiene [craft_industrialised_cleaning_personal_care_0043_folding_comb]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_cleaning_personal_care_0043_folding_comb"], ItemSeederOwnershipPolicy.StockAggregate, "ec0cc8c5fe9fd72849a617eb045069f8ab755aaa37ed024df306226ca1a1fad5"),
		new("craft", "Cleaning and personal care/make portable ceramic comb for domestic hygiene [craft_industrialised_cleaning_personal_care_0053_portable_comb]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_cleaning_personal_care_0053_portable_comb"], ItemSeederOwnershipPolicy.StockAggregate, "a56b86f77d703ce588412125aa995324de8793f5e5410bc47d0d81f03d28886f"),
		new("craft", "Cleaning and personal care/make reinforced ceramic comb for domestic hygiene [craft_industrialised_cleaning_personal_care_0013_reinforced_comb]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_cleaning_personal_care_0013_reinforced_comb"], ItemSeederOwnershipPolicy.StockAggregate, "7be29d3fe241ca1d04fc42aeb6831b0b677079757815dcf4a8ec07dfbcc9d028"),
		new("craft", "Clothing, footwear and uniforms/make compact cotton vest for domestic wear [craft_industrialised_clothing_footwear_uniforms_0043_compact_vest]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_clothing_footwear_uniforms_0043_compact_vest"], ItemSeederOwnershipPolicy.StockAggregate, "3229163dc8731559999a550b78ac4919096da5f9134ce03561fa44e18893d1d7"),
	];
}
