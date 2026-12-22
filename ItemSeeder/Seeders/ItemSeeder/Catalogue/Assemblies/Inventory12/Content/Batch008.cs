// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch008() =>
	[
		new("craft", "Carpentry and joinery/build vine teak courtyard gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_car_courtyard_gate_596"], ItemSeederOwnershipPolicy.StockAggregate, "c661aca7095395424a0265654dd0fd9e1d6e818c576d9bb521cdc7088c87f57e"),
		new("craft", "Carpentry and joinery/build water-wave brass barred barrier", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ind_barrier_516"], ItemSeederOwnershipPolicy.StockAggregate, "1cdcc016bdeb0b0009241c612181f2bd06f00887dc3b73c40ccbdc59f30f4792"),
		new("craft", "Carpentry and joinery/build water-wave pine lockable door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_stp_lockable_door_409"], ItemSeederOwnershipPolicy.StockAggregate, "76f8f2786aa1fce11cadbf1cff5181b65fb7a15a503af72c92e8296d17c144e4"),
		new("craft", "Carpentry and joinery/build water-wave teak lattice gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_nl_lattice_gate_26"], ItemSeederOwnershipPolicy.StockAggregate, "f889194578556617e77fe29916f675d0d9f71a5ad7ff8ba953bda1090f5b5fd8"),
		new("craft", "Carpentry and joinery/build water-wave wrought iron garden gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_rus_garden_gate_162"], ItemSeederOwnershipPolicy.StockAggregate, "52f334af700fe0bb6e015b399c54585ff1d8f022338833c0d3e1992d959f6aa3"),
		new("craft", "Carpentry and joinery/build wax-sealable coastal account chest", "crafts", ["renaissance"], ["item:renaissance_trade_south_asian_merchant_coastal_account_chest"], ItemSeederOwnershipPolicy.StockAggregate, "65073790b8ec8dff7bc803e23a9dd9e1dbfcb0f49d147f5c073450bb032f3979"),
		new("craft", "Carpentry/carve pine household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d4e99ccd5f3767a150d3296da1207149651461c36328833ee309dde631a9ba7"),
		new("craft", "Carpentry/make ash armour stand", "crafts", ["antiquity"], ["item:antiquity_ash_armour_stand"], ItemSeederOwnershipPolicy.StockAggregate, "b1d0b4e01138a889a742c5f03b75ee57f2dccfd442f003db1ab299b7fde838c3"),
		new("craft", "Carpentry/make bronze-bound chest", "crafts", ["antiquity"], ["item:antiquity_bronze_bound_chest"], ItemSeederOwnershipPolicy.StockAggregate, "b8e80b01d65668525d20c1b728b919a0e79016ca83296e3e4bbc374b67961c0a"),
		new("craft", "Carpentry/make cedar scribe's box", "crafts", ["antiquity"], ["item:antiquity_cedar_scribe_box"], ItemSeederOwnershipPolicy.StockAggregate, "613dc3646e3d5b761de01c3034964a15622c72f20b3296b52dd66d0944ceb4e5"),
		new("craft", "Carpentry/make fine lacquerer's brush", "crafts", ["antiquity"], ["item:antiquity_lacquer_brush"], ItemSeederOwnershipPolicy.StockAggregate, "d712259ae75c63dc0b4ea71192e2b9fe277b5cd6df8b8b31d1016590a67b150d"),
		new("craft", "Carpentry/make flat wooden carrying tray", "crafts", ["antiquity"], ["item:antiquity_flat_wooden_carrying_tray"], ItemSeederOwnershipPolicy.StockAggregate, "43692def55e87ffcc4dfc930daa175c9b7359f2e06084839bb5ffc79187f2ebb"),
		new("craft", "Carpentry/make hide tanning rack", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:historic_tanning_rack"], ItemSeederOwnershipPolicy.StockAggregate, "c9b581d30df06294aeb96b9522879edaa688af4d3c97b50c159e19dc63c61d8d"),
		new("craft", "Carpentry/make large feasting table", "crafts", ["antiquity"], ["item:antiquity_large_feasting_table"], ItemSeederOwnershipPolicy.StockAggregate, "c0b3463196966ed4dab3957976d2b50bc8bab4db52a8f433d4cca85843a88d1e"),
		new("craft", "Carpentry/make linen dye strainer", "crafts", ["antiquity"], ["item:antiquity_linen_dye_strainer"], ItemSeederOwnershipPolicy.StockAggregate, "f9fe2fa4903a9e9faaf834e6929ba30b9176d96fd81f6062abec22121e931b26"),
		new("craft", "Carpentry/make lockable acacia courtyard door", "crafts", ["antiquity"], ["item:antiquity_lockable_acacia_courtyard_door"], ItemSeederOwnershipPolicy.StockAggregate, "4f7a12d632a6bdf302c51f0f6715eacc424cf44dd633f6776ba64d7b70d352c3"),
		new("craft", "Carpentry/make lockable merchant counter chest", "crafts", ["antiquity"], ["item:antiquity_market_counter_chest"], ItemSeederOwnershipPolicy.StockAggregate, "fd5f38429c7fb89ca7725cd4e81382f80c8ed32d6914562d71af356c9e749054"),
		new("craft", "Carpentry/make oak cloth tenter frame", "crafts", ["antiquity"], ["item:antiquity_tenter_frame"], ItemSeederOwnershipPolicy.StockAggregate, "059c5ff6483dc799926e832cd006bcefa068cebcfe29c9e61594f70141d9e8da"),
		new("craft", "Carpentry/make oak fuller's trough", "crafts", ["antiquity"], ["item:antiquity_fullers_trough"], ItemSeederOwnershipPolicy.StockAggregate, "9bacdb551067d9558204590b81327855d68babb6efa7e6c49a91176492ace69c"),
		new("craft", "Carpentry/make oak tanning paddle", "crafts", ["antiquity"], ["item:antiquity_oak_tanning_paddle"], ItemSeederOwnershipPolicy.StockAggregate, "0533e9e0e62a33843fe15452e17790d84bd9f65d5025256b5f41da0f4253f6e2"),
		new("craft", "Carpentry/make oak weaver's sword", "crafts", ["antiquity"], ["item:antiquity_weavers_sword"], ItemSeederOwnershipPolicy.StockAggregate, "dd8ca65df4091820e7079a591bbeb077dd963bb9eb96434ba87827786713021b"),
		new("craft", "Carpentry/make padded household daybed", "crafts", ["antiquity"], ["item:antiquity_padded_daybed"], ItemSeederOwnershipPolicy.StockAggregate, "63501364829bad3c205424f107057775d823bd8949e0f3fb78c825b4701a103d"),
		new("craft", "Carpentry/make wooden kithara", "crafts", ["antiquity"], ["item:antiquity_kithara"], ItemSeederOwnershipPolicy.StockAggregate, "0e065ea6bc474d230e576a94b40c4de84dda2870bed1db2ee8c961861fa4cab5"),
		new("craft", "Carpentry/make wooden parchment stretching frame", "crafts", ["antiquity"], ["item:antiquity_parchment_stretching_frame"], ItemSeederOwnershipPolicy.StockAggregate, "f7ae610923bbb12884f48a960152fa65321f4e24675e4ef01e620437401ace2c"),
		new("craft", "Carpentry/make wooden pin-lock key", "crafts", ["antiquity"], ["item:antiquity_wooden_pin_lock_key"], ItemSeederOwnershipPolicy.StockAggregate, "5110f21f931f1ddc69f7b41a43bfd402711daaf371db1f8150416d0d9334d38d"),
		new("craft", "Carpentry/prepare acacia furniture timber stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd9691bc5f611cb478d32843a3e02b37bf304984f3242bf0e3fb700cb555f52c"),
		new("craft", "Carpentry/prepare ash furniture timber stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "86e747befd0e3ab5b7e2dcaeb5dad7b5d0dd15136e712358bbc1d4ece8025801"),
		new("craft", "Carpentry/prepare willow furniture timber stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbd5dcf9a75e854b062ae13bac394ad031819eb4f7041e8eb641b581ab7bd58f"),
		new("craft", "Carpentry/saw ebony furniture panel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b42bbe4bc3f27a1219bc0a21d955b70f1e669be2cc53fce5a7303aae7b6c297"),
		new("craft", "Carpentry/saw oak furniture panel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3104c84a33138da514626576028775494dd2d428ae1c7bfd2f04e3047e06963b"),
		new("craft", "Carpentry/shape oak tool blank stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b202a61fe9dd10ae86c72717785206d61f01bbb54307d571d002868847427e7"),
		new("craft", "Ceramic and glass work/form glass sherbet medium storage jar", "crafts", ["renaissance"], ["item:renaissance_container_ott_liquid_medium_storage_jar_02"], ItemSeederOwnershipPolicy.StockAggregate, "5d2cd90c5271e0b41afd15ef23f0a778a0a0c65de80234fd611856a49cc4bfa4"),
		new("craft", "Ceramic and glass work/form joined double ceramic serving bowl", "crafts", ["renaissance"], ["item:renaissance_domestic_andean_storehouse_double_serving_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "0a72d6bf0e4b39dcfdf1646334e6ce03cc559607815560a55ca2749965495f65"),
		new("craft", "Ceramic and glass work/form lustre-painted faience serving bowl", "crafts", ["renaissance"], ["item:renaissance_domestic_persianate_court_lustre_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "9a77d9ef0d8268dd80b5c6be4d47d74a49b14a47ba860d566cd8ac4b89a0a316"),
		new("craft", "Ceramic and glass work/form porcelain tea medium storage jar", "crafts", ["renaissance"], ["item:renaissance_container_eal_liquid_medium_storage_jar_02"], ItemSeederOwnershipPolicy.StockAggregate, "e0ad28807c9e81fbdb6c054a35c3e6cff6f1a09301a3c4c09b2d72585aa54523"),
		new("craft", "Ceramic and glass work/form tall earthenware port water jar", "crafts", ["renaissance"], ["item:renaissance_domestic_southeast_asian_port_water_jar"], ItemSeederOwnershipPolicy.StockAggregate, "9a9249cfb94c606731a73cb0579794b3d999f5a76f6e51675f96f37d780a603a"),
		new("craft", "Cleaning and personal care/make folding cotton comb for domestic hygiene [craft_industrialised_cleaning_personal_care_0043_folding_comb]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_cleaning_personal_care_0043_folding_comb"], ItemSeederOwnershipPolicy.StockAggregate, "56af9538d95b2315aede23a97b38bce5a4d99f3d8cb185174cd44e5f0bbea7bb"),
		new("craft", "Cleaning and personal care/make portable ceramic comb for domestic hygiene [craft_industrialised_cleaning_personal_care_0053_portable_comb]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_cleaning_personal_care_0053_portable_comb"], ItemSeederOwnershipPolicy.StockAggregate, "cc4d6ce6fc1ce24b1f96bf87d33a5b32160b8c6c6c9a95b4483f6672c281c416"),
		new("craft", "Cleaning and personal care/make reinforced ceramic comb for domestic hygiene [craft_industrialised_cleaning_personal_care_0013_reinforced_comb]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_cleaning_personal_care_0013_reinforced_comb"], ItemSeederOwnershipPolicy.StockAggregate, "a1c1363446a5eaba72caef938a747528551d67eb2ec86cb4c6f44eebc495724c"),
		new("craft", "Clothing, footwear and uniforms/make compact cotton vest for domestic wear [craft_industrialised_clothing_footwear_uniforms_0043_compact_vest]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_clothing_footwear_uniforms_0043_compact_vest"], ItemSeederOwnershipPolicy.StockAggregate, "8496723abc24828fc78577962876babfb02b56052586a5c4fa0514220b029344"),
	];
}
