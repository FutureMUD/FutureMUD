// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "medieval_furniture_simple_cradle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "918032204acee1227ac003646c509febbfd37e5bc206eb3bb53651a5e78fb6d9"),
		new("item", "medieval_furniture_three_legged_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "acbd9cd7a9b0cf49956e66f5a1100c6245f516d34cea532f87f7ee5105de1e49"),
		new("item", "medieval_furniture_western_joined_armchair", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e70410731c8dbbeecca65e692963c7c3664c703898444dfd09066fe3253f9f45"),
		new("item", "medieval_heat_cast_iron_room_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf47a6a171ad6dd819c14406e4fe5d0ea503d1c08e98e3110deaac265a163a4b"),
		new("item", "medieval_heavy_sagion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "26667e4ab03f7b842c0e06f9b7f2f3d16f5a5f22be57c25c38cd7ea10dceaf14"),
		new("item", "medieval_hemp_work_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9066158882725120f8952a3356505dfabdcd051f86a32f349ef7cb7fd0a7927"),
		new("item", "medieval_industry_stock_clay_body_lump", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8dc65008b4654d9ec21d9abab3091efb324390b98454ab252b8cb279aa96c066"),
		new("item", "medieval_industry_stock_leather_strap_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "277b77a9e0127ffe724c104c6c5f9c0a34db21e8d0d22c8d66ba66c5a9804a81"),
		new("item", "medieval_industry_stock_nail_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "928c5a98be77a4d06f1a8bef76d2f5cee119cbd4b4b08667fa5ef7e619b1ac7e"),
		new("item", "medieval_industry_stock_plank_bundle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "53db6412ec3bc6faabac26677322192d75e78829c2f87093d07730d82b50b76d"),
		new("item", "medieval_industry_stock_seal_wax_stick", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7fb09f199e955835b4d9d4665ea503074c03696e636adbb5bfbb9f91377bf3eb"),
		new("item", "medieval_iron_buckled_leather_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f3eec251d60e91e7adc54e994bdd923f8f8939d7a066448489fecfdd43f73e4"),
		new("item", "medieval_islamic_ablution_ewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bae16fde4b9aaa6a1e8c67d870215e725df99a3ab6c11f1c902cb16b116edbc1"),
		new("item", "medieval_islamic_mihrab_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2904313ebbe0a36d3aea9cf181aab45b670f2579774b05a177bd6fe3f95ed5d1"),
		new("item", "medieval_japanese_work_kosode", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "98b6d0b55b739e745759fea2b0baa0cce2051beda23deae562bd3ccdf2fe6496"),
		new("item", "medieval_jewellery_brooch_broad_silver_cloak_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "91527183ed2171c18b288021bc25c83e38059804ebdb74dbc422f9cdbe8459e9"),
		new("item", "medieval_jewellery_brooch_fine_gold_court_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "716336517964aed78487bfbe8f2512236923632dc9f36cfcea70c5defd51c50a"),
		new("item", "medieval_jewellery_common_little_shell_child_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3b963f8fbf505822ae5bfd9ab5f614aff5878e0e004d8bf9a936cc1a4ceeb8b"),
		new("item", "medieval_jewellery_common_twisted_copper_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4f8acb5edc4e7008d29bab7b7a2b4a47d287d63b83200e40622829b00116af9"),
		new("item", "medieval_jewellery_elite_pearl_and_gold_collar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f633438f921eb9a086ecfefdde93ce020d259ace07eb60136e7047bff9f3f5fa"),
		new("item", "medieval_jewellery_elite_pearl_forehead_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7050f3ef39c3d915adffcf12d08aa6c67a267ff060675d543465733db3313097"),
		new("item", "medieval_jewellery_elite_sapphire_diadem", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "99dc83e2b93bb1b7a58db7bd55101b6c2e0505f2cdd17760c554f37562a261c8"),
		new("item", "medieval_jewellery_elite_silver_gilt_noble_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0eab2f33597c11e7b5a492912d52103266adfa30e5142e5ee12abfee23142022"),
		new("item", "medieval_jewellery_head_flower_head_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e1cfa7e064bb8b51c301e3da3b3d98f7b519bff011a6bf9ad622c30ddfd16a8"),
		new("item", "medieval_jewellery_head_laurel_festival_wreath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e58f728d029c4454ad12a1c1c21dd0655b882e00634ad4857c29d19e244c3ad"),
		new("item", "medieval_jewellery_limb_bronze_upper_arm_armlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c475beed3e04375f818ce6cdaef3ef5ca5dc44a68cdcbd006b7a548da8cd4944"),
		new("item", "medieval_jewellery_limb_conch_shell_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a81fbca38fa30c2689154efe417e5444037ee31f36cdc7732020ede00bde02e"),
		new("item", "medieval_jewellery_limb_heavy_bronze_arm_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "64cc9cccd507913c288389d697406c22c9dc009caec2463f9111fb5cf79565cd"),
		new("item", "medieval_jewellery_limb_motif_brass_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d18b08a11d3ed9e6be3535ffaea28ab1f14950c7d16d182f0632226d0ef57636"),
		new("item", "medieval_jewellery_limb_narrow_glass_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e503b782809130bea4d7adc812f19268b2a1f21bae0925ea9e7e12dc12ebb235"),
		new("item", "medieval_jewellery_limb_paired_conch_bangle_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8309a3ab5b1e6d878aa41d1c42c489583529c824cdcee0a4d6ad6c7a3e556e6a"),
		new("item", "medieval_jewellery_neck_agate_bead_string", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "62fbd31b04bcdee988ec57091298edb50b78fa05313b9e73642f092b19c4f723"),
		new("item", "medieval_jewellery_neck_double_strand_silver_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f27098be0d4e4c7365cb73168c9ec5b20494b69aa697d3460e48a3bc56b658dc"),
		new("item", "medieval_jewellery_pin_bone_garment_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "34c08df841cd15751a5a364f306afae64e097526581a3f785f88adf0a70c953c"),
		new("item", "medieval_jewellery_ring_amethyst_court_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "70b8c11e397b43ba2ce63f13f93c98a0fb6c0e244efc76b33f685aa33a8d96ee"),
		new("item", "medieval_jewellery_ring_paired_courtship_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2244b826d39361aac9cbe12bf9badcc1715c4d0e7d7b8665fcfd81f5dcce6a37"),
		new("item", "medieval_jewellery_waist_brass_girdle_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "747b472e1cf79ce67ba6f039cfef98784a75ffb5bf028f5723c9cf92754df659"),
		new("item", "medieval_jewellery_waist_set_of_gilded_belt_plaques", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b774952ece45bb04694c755ebfc3635079fa89008ccd72b14b3dc7ac014119b0"),
		new("item", "medieval_jewellery_waist_shape_belt_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "40f80fe205912af3bde11b4a189a67e5ec3b065aa6cb8d3792beff063110efe3"),
		new("item", "medieval_jewish_tallit_gadol", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "570846d0253c17a28acf9533d6154077df81da1c8c025074e70b822c5c4dfac4"),
	];
}
