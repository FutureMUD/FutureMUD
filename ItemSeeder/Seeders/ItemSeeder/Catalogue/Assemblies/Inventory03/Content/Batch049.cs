// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "medieval_jewellery_brooch_gilded_copper_disc_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c479a3403e44d12a60e5ce28aaeb38aa03ca590a3ece7496ce78e8a73ffb7254"),
		new("item", "medieval_jewellery_brooch_jet_mourning_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc9b5d641f15e813b3de6f3abf4e59c9fa83bc09499d828b32bae1d5e309162b"),
		new("item", "medieval_jewellery_brooch_niello_inlaid_silver_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a14cc3c1617a1f93206762cf6d6c30215b5b114dce71fa9341f4cc8665a8da2e"),
		new("item", "medieval_jewellery_brooch_simple_bone_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "75ffbf3765c2a66735218acbe6438296532f57d30b5c22aa777853920358f164"),
		new("item", "medieval_jewellery_common_braided_hemp_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb5d541ca5c2e4e0041fef69600176258f78a9adfb31d2af1bcab89ce3155f2e"),
		new("item", "medieval_jewellery_ear_copper_nose_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea25f279479c0d21d402fa87d91791b15193970c10771f0b4fa22b51e2705be7"),
		new("item", "medieval_jewellery_ear_motif_silver_nose_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "440a0cbe485db4d2930815f14e3543362ff602a9df738cb69c5fe6768044a487"),
		new("item", "medieval_jewellery_ear_pair_of_glass_bead_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8473bbdfa788d05863b67dc9db324be790a28d06a512caec3ab33ec9d97fd117"),
		new("item", "medieval_jewellery_ear_pair_of_shape_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a4d611e9612026be195f912439f01bf077b100da573fc234496936a4ba36f40"),
		new("item", "medieval_jewellery_elite_jewelled_gold_court_collar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1b1b89a7b7e2f8f29e1ac007f351644ef3d149bb6120a0da0cab1d336659045"),
		new("item", "medieval_jewellery_elite_tortoiseshell_court_comb", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2be7cee66569ee849ad3d03b2ef04d8395ff3053ec24b37dad42872e10ede08"),
		new("item", "medieval_jewellery_garland_fresh_lily_chaplet", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_lily_chaplet"], ItemSeederOwnershipPolicy.RequiredRelationship, "e49f97b3e4042ab8b0d4b93802b86bc50e6bdf7ca5c79d41eaf7fa73ee4bc23d"),
		new("item", "medieval_jewellery_garland_wilted_rose_chaplet", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_rose_chaplet"], ItemSeederOwnershipPolicy.RequiredRelationship, "5218d56c440912341c6d676a11baa3d7b27a4cf80b9f25a0ef8f32dd1859b56e"),
		new("item", "medieval_jewellery_garland_wilted_violet_wrist_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_violet_wrist_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "247007c447e6223c3767ca5438cd13c952ce6c5a3d49f3bad0ea985b88a56bb0"),
		new("item", "medieval_jewellery_head_dried_flower_wreath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "056149ab8d8bb0cc4140bdf6f370669d71243b0754c19037fccff95959e6e9f2"),
		new("item", "medieval_jewellery_head_lacquered_bamboo_hair_comb", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4473be4ef16760fffe42d2a89283abb087c32b32b9dd0f7fd854e3048f54e8a"),
		new("item", "medieval_jewellery_head_mother_of_pearl_comb", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5fe0008aa49757e0cb5ca51d3ca9bc59b1c2cddc5f148640c78ff51a1c1ff0e3"),
		new("item", "medieval_jewellery_head_pair_of_wire_temple_rings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa229e8209ef571592cee29f80f645ffd91ea27b88632f6c9745ad7d762d23c6"),
		new("item", "medieval_jewellery_head_silver_circlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ce4d023d8c765635559f3a9b417e95755617f0fc6c622d31f6028c74fb2983d"),
		new("item", "medieval_jewellery_head_tortoiseshell_hair_comb", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7e7659f071730ec8f1dbfefcc938fbd7f3e72ebd6c7c9f5549ee5f9eaecb938"),
		new("item", "medieval_jewellery_limb_braided_hemp_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7701545392474ad38dda8511c8d5e2f35a79ff129934c695f602e52327153700"),
		new("item", "medieval_jewellery_neck_chalcedony_bead_string", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "82a3c642816cc24ca9ac033740290a3a151ef522739fa34daa76ee40edd53f5d"),
		new("item", "medieval_jewellery_neck_faience_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3da4363e94ff32b0b4aa94414eac34c8c79e476ca3b501ae569699e2d995dea8"),
		new("item", "medieval_jewellery_neck_heavy_court_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a35e2603c5e3526939da0eac4abfe1416ebd161f0cfc869c948c0d6506ff8b21"),
		new("item", "medieval_jewellery_neck_heavy_gold_torc", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5634c5a3ce5f1063c8aef101035839e63855dc17a6ef94c704bf9d0840776748"),
		new("item", "medieval_jewellery_ring_gilded_copper_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1337d91a1205cc5cdf245e1fb9cde03988a023f5badcb99619489d22a1071fa"),
		new("item", "medieval_jewellery_ring_turquoise_brass_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9d0891a126c1c58fa9a8ae38c498c1f252377257373ee8c8d44b6963af1d8b5"),
		new("item", "medieval_jewellery_waist_silver_belt_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a8304b17cbbe36ca68b4cae417f85c4940b919f77ab55c89558acc5fdad7b29"),
		new("item", "medieval_jewish_genizah_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd0f09cd453a3f7ca811913f70fe8db51b77b96238fa2ec0485f2e73f377c595"),
		new("item", "medieval_jewish_ner_tamid_lamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "67eb58afa03f4fc4adaae472658f3c4f4c43379e2ec89b90b8a0889c2a66e464"),
		new("item", "medieval_latin_white_friar_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c86f88f806120e2fc0043a32acd98adcc2c3fec13533020d1c5bc3bf4506f3c"),
		new("item", "medieval_latin_white_monastic_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9394b8285f0ac83541dfd70af0eee53d350d07da16a294649ad615543b33559f"),
		new("item", "medieval_leather_hawking_glove", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecbf8da6fac6e13abdb4f996c6373a5eddfad5e7bcc5db783ababfc90f39319c"),
		new("item", "medieval_light_gatehouse_cresset_torch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f84fcbdb67b6b50d2b7eecf267d0d2701af295aebc129aa6f78fe532068c0688"),
		new("item", "medieval_light_lidded_oil_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c97871a2dc86354ded5596f3174139fe469361186bf2f2479893fb761f673e8"),
		new("item", "medieval_light_pine_pitch_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa1b557fbedf451215b4275ea56eadf501fab38363d57dcd20f2f137b0c345f5"),
		new("item", "medieval_light_south_asian_brass_cup_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad90fd35b0c8542171bc91fad70b4b2465199ec55b257d8898a1dc6618a570c6"),
		new("item", "medieval_light_south_asian_teak_lamp_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf366813ae3dff40606b4f27d97c82d0f51bd4134953dc48572f575acf26f091"),
		new("item", "medieval_lined_scholars_hood", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "146cc0a1d04822f45611cf61d8a9e4cd92d5b498ee8b9e15f629e939d02fa781"),
		new("item", "medieval_linen_breastband", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2675762e20c6d4e8ee5b54a50a7eb1b1ea397a6f7f640ec82580db3c54f699b6"),
	];
}
