// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch032() =>
	[
		new("item", "earlymodern_german_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "94ee5d4760086c6fc4912b96400576202f5db3fbaa0c5e7aa90655861f1bceb0"),
		new("item", "earlymodern_german_noble_female_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e580abc28c1057138993569e8e99f35a1d9edfaf260981d3ee34f740baea92fb"),
		new("item", "earlymodern_headwear_postilion_leather_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d985a758675d69ccdf21980e952a34aba8e4ba02e07a40ae14605d54b797a16"),
		new("item", "earlymodern_household_scoreboard", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd01b7e58c04fb438c102f3380f7a4c2776354653af5859530f155603af86cad"),
		new("item", "earlymodern_italian_clothing_fine_silk_shawl", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ac056a0d6d5b02d17c421bf9105e572c45208bb4ff66da8958af0f6563cbdc2"),
		new("item", "earlymodern_jewellery_and_belt_ornament_676", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "662103cb724b0f1e55dcc6cbd0de963113d3c562d726cafee33fefcaa237a5f5"),
		new("item", "earlymodern_jewellery_car_torc_699", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d11613530e2c817ddb601dec313025735c85e90404f2c439fe267b8af7c4d3a1"),
		new("item", "earlymodern_jewellery_edo_anklet_368", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2155908c0abb5d3921cecb80e354fd733b92c9fe5eb92cbdeca0a5935025fc00"),
		new("item", "earlymodern_jewellery_edo_bead_necklace_364", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd7cc7657c15ebec1e297bdd607e9a59a570aec0d9402565885617f7609bcc4b"),
		new("item", "earlymodern_jewellery_edo_ring_361", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc7dcb15fd342c44e1fe86158c6c8afd80744902a4ef485480fad30b7f79133e"),
		new("item", "earlymodern_jewellery_ena_brooch_610", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "19b66b579646417159f097de55ac62df7761efa4bf695b021a133eadf98d5d6c"),
		new("item", "earlymodern_jewellery_ena_hairpin_612", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "03737cae189b90529580fae7522b0b602411f6f6f9b1a9803d2206ac812a100f"),
		new("item", "earlymodern_jewellery_ena_waist_chain_615", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aab99b839d3f212bcb253a26b0957ec65f80dfc775a3bf78bfa0cb377139833f"),
		new("item", "earlymodern_jewellery_eth_torc_539", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b47f84ce1403fde54fd63dfb81962ff425135beb4c5746321e582a36b16c6fe2"),
		new("item", "earlymodern_jewellery_fr_circlet_13", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff8cf3e83d2d3e21d09514815e51c76efaa8a071e34cc3935323e76500613278"),
		new("item", "earlymodern_jewellery_fr_torc_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d65919a0c66648dda41ea5b9fa9465ceedfd9de0885b2bcf87385853df23b014"),
		new("item", "earlymodern_jewellery_gb_signet_ring_42", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "df7ef07af053f00e3cf7726f3520f3f23c5c9a2b63766a666fb565a0222eabfe"),
		new("item", "earlymodern_jewellery_gmt_pin_711", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b5cafb5c76a128017eca7ce99d36f2ff41937609b7ae401bd8be14afcd6694b"),
		new("item", "earlymodern_jewellery_hre_badge_97", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f918583a7ef1fddafbfa20ef7186264b72a7304846fb2958a2092334f6eff28f"),
		new("item", "earlymodern_jewellery_hre_belt_ornament_96", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe8b4e1afd3da685cb875dc4fc71889faf06573286807ff17bf31ea1b19de6f3"),
		new("item", "earlymodern_jewellery_hre_temple_ring_98", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "14b00e85bd3fa50e8a07a5540fc9dc0d963536b3505b0efd1c714d9dc1f12bf8"),
		new("item", "earlymodern_jewellery_ias_diadem_454", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "779bea7ba14bd6caeb60167ee1b575ad94db05584592c1ddce04c29203a3d850"),
		new("item", "earlymodern_jewellery_ias_pendant_443", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e90587383f44d062ae62789612d6ffa039a72af8dd463514b6ef9d8909670b8"),
		new("item", "earlymodern_jewellery_ib_bead_necklace_64", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0668c2d5b5315fdf4f46ee8d2ea0a6fdb9df6066b2f9bf128576800273d5967"),
		new("item", "earlymodern_jewellery_ib_pendant_63", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f336585e4870dcb37d253044b5a7b9ca3698fea183e3c4c7d1e0ea0d4f312d53"),
		new("item", "earlymodern_jewellery_ib_pin_71", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c4a4865c392bb2ad4264269537e577242f7a919d56e65c4d7b5195467d4dd69"),
		new("item", "earlymodern_jewellery_ina_armlet_627", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "056bf929b11a2ca6d82eb97ffc536fecf465d7bb890848dce91f765c47caa2bf"),
		new("item", "earlymodern_jewellery_ina_bracelet_626", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a86b0c37eeebe337b98e0c532c2a51ce453de921f064aae4f3e710c404a3c42"),
		new("item", "earlymodern_jewellery_it_circlet_113", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "64df6bb205d9eb39eced436e31c971f33f4feb3db2806a351476f9c24357958d"),
		new("item", "earlymodern_jewellery_it_waist_chain_115", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f44933f834d442fb5d22c9616584e880f2a17bb36515f14efdac4b70d577e49d"),
		new("item", "earlymodern_jewellery_jos_pin_351", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "59c0fdc224a00feac1e4a9d01e41e2e30ab301eb4995c97f2be4e53c2d23bef8"),
		new("item", "earlymodern_jewellery_jos_ring_341", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1283f5d7aa8377794f85210b18ce2d271dc29604162c1d484e296d6c3ba67b6"),
		new("item", "earlymodern_jewellery_mag_temple_ring_218", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f124c573bb1e4b84c72234180c28718740e7d5ed7365890485d7a20f20820a79"),
		new("item", "earlymodern_jewellery_mca_signet_ring_642", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f09421b67f5eeb4ba5ccbed4aeb36f9ae0ac44f64d1b20576995736ac8e7388"),
		new("item", "earlymodern_jewellery_ming_circlet_333", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbd11a98a71ef6ab1f14ce6bc86e9de9530c0e6a1f02f56b6620d7b64842545e"),
		new("item", "earlymodern_jewellery_ming_waist_chain_335", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ac01cec65a62910414042921b802dcb5ab6265390d4da8e51ad487d4e5c82cc"),
		new("item", "earlymodern_jewellery_mrd_pin_271", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e4e152ccf3c8e7c51f56542ef241f6b1785dcd6638b80c87fa9fc3a80a15274"),
		new("item", "earlymodern_jewellery_msea_armlet_427", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e01ce4f04f1999788c22342756ba28a1fd130c70ebb86697d449e9cf33761f1e"),
		new("item", "earlymodern_jewellery_mug_belt_ornament_256", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2201231ed07ffbc6d1dfbcb5f255fae5722a36d67486cf604399c9ed5b90dad2"),
		new("item", "earlymodern_jewellery_mug_temple_ring_258", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "289fd598b3ec820eff7996615c110dfbd2b16a5f3d2e395f323a58c93bfeee6a"),
	];
}
