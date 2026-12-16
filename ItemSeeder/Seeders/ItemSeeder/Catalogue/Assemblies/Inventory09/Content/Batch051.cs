// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_latin_dalmatic_vestment", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7394108ab539a69918531ebaa93602986c319b0c425470fc771aec526724cfd"),
		new("item", "medieval_light_bright_work_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9be4989f94ad13b035e5b828e075a4eb4f7778bc27cf98ca5d8952f73f05d71"),
		new("item", "medieval_light_bronze_lamp_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae0ff263ab50132803d2e20b48f1a48c023e9f1d4e9eb54865cd82475e117f0b"),
		new("item", "medieval_light_bronze_table_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "22e2f112688afb4fcc922c27b11f30b5f63663a06ef142ceaa26a00da20d571f"),
		new("item", "medieval_light_islamicate_brass_cresset", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87e6a557f9689734e05ac00c7b1574dfa839d45803f089e03ed7f2b7797d27f0"),
		new("item", "medieval_light_mediterranean_terracotta_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9bfe5bc0b322d3561dfab3bd45f842fd0a407599a77b3eddedc7f2758ee87354"),
		new("item", "medieval_light_northern_soapstone_grease_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "129541cff88149e0bb68b247835137f9ea507ed90374dbfe2a90269a67f5c992"),
		new("item", "medieval_light_tarred_rope_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f272ec93ec395f99a3dc9423ac8f0877f0be877b63b71b66508dc0f0f2c071bc"),
		new("item", "medieval_light_western_glazed_chamber_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f15d065f6fc3ffc5ec10b56c63d2f7c3f036cda3decc49c76ceea27ad78513ac"),
		new("item", "medieval_light_western_oak_torch_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4859d4722a3bae4154bc66793c0f6d06823f03a1fb226c29ae544316702bb2a3"),
		new("item", "medieval_linen_baker_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdef6058d7ac9244b74007f7a4eb0de4c7bafb46f1ed59096fc26e9767ea9af9"),
		new("item", "medieval_linen_veil", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb833470388eeaa99487a88b41496faa502fdb5bcfeb26d1a057c59ba01be118"),
		new("item", "medieval_locking_hindu_sandalwood_store_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cad500d5682eaa93da351b861aa893eb86303701e8b1188de001369cc867b26e"),
		new("item", "medieval_locking_trade_cedar_merchant_casket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9594c3f0ba5146f1f9cd1ec72081da785f5cfe0c3d34881e5a06e3ac86f4ab7c"),
		new("item", "medieval_medical_apothecary_folded_dressing", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "416479fc8f386ad176e4e09574eb7159da19294a9a72585bdad1cfb71c10ecb8"),
		new("item", "medieval_medical_bamboo_travel_splints", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9f5505c8d709aa7ff636db028e50a73109297fcfd37e34638e69c90b75513c2"),
		new("item", "medieval_medical_infirmary_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "71ca609a97c1b2a39b4b3817f550821b088a0850d0bab6d1332e46047ee0e5fa"),
		new("item", "medieval_medical_left_lower_leg_prosthesis", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "055aac7dd06a7d3c46ebc7fc7b44a255c8c965eee2c2ead3fdbc57d2dd26b2f8"),
		new("item", "medieval_medical_surgical_needle_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f542143647ce963bba50893829f9659bedf4feffffc765974f1534049f1545f6"),
		new("item", "medieval_medical_willow_splint_blank_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "49ea56260b89c4efd36b375b711fac77e6a321d3a6642b179cbfa67f0cbd1dad"),
		new("item", "medieval_military_bodkin_bolt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "528703840c9319db252524a26e407ad2c9594be33d397287f4f602cfc3ec90bc"),
		new("item", "medieval_military_bordered_surcoat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1cf27fa6fcd1c171ef501914180bb03fa237e5eddd072d6fa0f6b41092168b2"),
		new("item", "medieval_military_double_hanger_sword_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd6f6993765a57ddadcd4b4ae2baa3c46f3de50846131e07bc65f6ef4af43415"),
		new("item", "medieval_military_heart_shaped_adarga", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "38a391f1ab46221f4eccdea12acaf2211900f37aabb65e552322679ecd01312a"),
		new("item", "medieval_military_leather_greaves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "deb27798ae165d67611c41c89f5547fb1d539ecd98b3f55152d4e4805bd26454"),
		new("item", "medieval_military_leather_spaulders", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec98c9f56e941dac57596ec470e97a33cc6ef66005aee065e38cde8d1f8bcc9f"),
		new("item", "medieval_military_light_aketon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1597ba8ee65a056a91b22c02d1d81310b1e57e5d20edc74647737e6c1ed3bce3"),
		new("item", "medieval_military_painted_heater_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a303a4490402a7794bfbfefda42b5d744213098c936cfec3d32b02f8cd5fe66a"),
		new("item", "medieval_military_plain_arming_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "88002828e1cf81d6bd065d4374e9741eb7e02a6517a73b77a13bb0851fe44e83"),
		new("item", "medieval_military_rough_self_longbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "89df9f20b73aa2608fd74ffef5436fd995d2dafba2e09c5b93b7ef9166304018"),
		new("item", "medieval_military_selected_sling_stone", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7cfc3b3c87de222fe5067bc2301858ce2418382fd2826849c21e41bc5fac14be"),
		new("item", "medieval_military_short_throwing_spear", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c5af8aa6e0c397573f6adc6ecba28f067381fded4337a4797983faca76d8b3c"),
		new("item", "medieval_military_splinted_cuisses", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2556725f631ace8179aa6596b95de2dd32cb77e7fcbed730e6ebb0d040a79df"),
		new("item", "medieval_military_sword_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b5455456b36f0e6464a75563d616209846e23db2f845a64585525bd662fe687"),
		new("item", "medieval_military_tooled_leather_knife_sheath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "797d72e663b4c6fc1b27e03336588c92fe254e7bb28706fc2fad224fd5730224"),
		new("item", "medieval_padded_po_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2058b46e5b38edbee4d8390df6a3ceade3fc7048513f779c5f95d6f7bab21a40"),
		new("item", "medieval_padded_wool_jubba", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f772d7e985ecbf15a738c95971c2b27745d7b274eca17ca45c09c8ff350c6c8"),
		new("item", "medieval_plain_wool_shop_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1eac96b8649ef336f9fcae1177a90e0788b1e8ff0a0943bbcbcd50e4932a8d3e"),
		new("item", "medieval_regional_christian_iberian_olivewood_saffron_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8e9d28db991c512d87f62a8d570fa96a8a0441f1f817406fa49139682e1acc1"),
		new("item", "medieval_regional_early_anglo_saxon_ash_tally_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b383a82fb0c49dbe7aab9602fb27d9263a22c8a9e3974c078b20509d9946f09"),
	];
}
