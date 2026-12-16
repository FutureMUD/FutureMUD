// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch062() =>
	[
		new("item", "renaissance_jewellery_ott_waist_chain_195", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e84a8db6ef67841189cb1a92c64fe5e3569a8c9cd63f4b9accbf1ad5c206d60"),
		new("item", "renaissance_jewellery_ott_wreath_200", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c80a3d65a36a18d39ec28ddef8b23613c7d18b27cc973c175c16f7f94a4d8b0"),
		new("item", "renaissance_jewellery_pip_armlet_217", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "052ff6550a0bb9cb2183e5ff48fe701357a5d7db17d1fae63f92781aa0997934"),
		new("item", "renaissance_jewellery_pip_offering_bowl_237", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "026454c1bdd1fe9ec8f6fca7163bca99fa0537f6cc079d5af8a398aef521e4db"),
		new("item", "renaissance_jewellery_rse_armlet_517", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6237df4c793bca331aab793ebbe757e85783292e66c843ea9b8e1107a16684da"),
		new("item", "renaissance_jewellery_rse_bracelet_516", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2295ea60472b763f33f1a9e5db378345d580ed5af9fbd9a7a89dc36d9c6523e3"),
		new("item", "renaissance_jewellery_sai_temple_ring_498", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "39af71a6e351a4a08b46ef8fa1bbcf0704f8382348cef4d0f4fe1c68bd7f66aa"),
		new("item", "renaissance_jewellery_sas_pin_251", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4295fbc2409ae827e478365ccc7750daaa3483d10ea3463e167c86c42d34df7"),
		new("item", "renaissance_jewellery_sas_scripture_box_266", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3913fecfaa06ab9d352f8c216838c1be56339a2d5160834ed4b1db264dcc5f7d"),
		new("item", "renaissance_jewellery_sas_temple_ring_258", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "24cbddad40f04a5b539c278c64ddacc6468e57c5eebd60313931e836547a1ed3"),
		new("item", "renaissance_jewellery_sem_devotional_badge_383", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ad2bc0fdc9e8d8f09dc9be8685097012686475d5d0d2d6a38487673e2fe7cac"),
		new("item", "renaissance_jewellery_sem_prayer_cord_384", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9c02c05aa739344fc70c8270f1ae3399c88591082fb73f12c73f364ccb7a3e9"),
		new("item", "renaissance_jewellery_stp_devotional_medal_442", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a126e35b83e6c07e9d8214b44470d4cdccc2f19bfa7179df91dd54cbdbef424a"),
		new("item", "renaissance_jewellery_stp_pin_431", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "65340c8005c2bfc962bb689cd154741ea77e9a0401eec56dc6d8776ad4d9548d"),
		new("item", "renaissance_jewellery_wer_prayer_beads_21", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d94b9d74728fe074a951ea0e13501f76dea00d4fe878b7537d0af1052f0d9f34"),
		new("item", "renaissance_jewellery_wer_prayer_cord_24", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c11e23952115c6acb2cea97c8870544ca2276ad65e0a7e6a202abf53df9edcc"),
		new("item", "renaissance_medical_alum_stock", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac28d3536f581ef94d841fd384e04893e73e797b65d6a03cdb3b803f18de9572"),
		new("item", "renaissance_medical_corpse_shroud", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "73d51b20b7d5e6dcbc317697d7b85d2e0ab6e625272b4ecc14394b98be674103"),
		new("item", "renaissance_medical_leg_brace", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "896ff98728ad14608b89719124c52bfd98f14a33b3dcf679299e2efed9c6c5cf"),
		new("item", "renaissance_medical_pesthouse_bed_roll", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b43f67b2cd3b3014ef55fb28740e728854193a6184439a7f70d4279488a7e4a5"),
		new("item", "renaissance_medical_pill_tile", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7620bd5f1f7774924f5408e0a0bfc9efe426a66d0b731247a5973d4eb8b181cd"),
		new("item", "renaissance_medical_powdered_pearl_packet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ce56be5c3215d9b7413c7ac6a14728b5fd1f646b716eefb891828a29217cb6b"),
		new("item", "renaissance_mesoamerican_rectangular_blouse", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e77132795b97860a0c05fe2fa5b8b5983c73ceabce7f450e34a072a8e72f36c"),
		new("item", "renaissance_military_buckler_fist_grip", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d7e82f75174472c9892ecd71330805c7de96d4b579f93aabb9ab082b8808abe9"),
		new("item", "renaissance_military_burgonet_cheekpieces", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e3d429994d382e2ba082bb47a11fd6f6f8b56dc6d33ba96c437dc49d6e8a479"),
		new("item", "renaissance_military_cartridge_bandolier", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ddc6dd81256b711cc99e9ca1883fda7453d42e7412efa1e033e01820b240eda3"),
		new("item", "renaissance_military_field_point_bolts", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a47d8b9f915a5146dc83856a7c8fa15d643bde8062db99986cfe79439d3428b"),
		new("item", "renaissance_military_hussar_peytral", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "49c0fc5fc68aac4d34bdef43e2143ee30eadc673e26a96308d8f4cc0444bac40"),
		new("item", "renaissance_military_minion_field_gun", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "672f3ef0c948d11937a177e6fce4992b32502a5cb79cd803f8cc5ab410b58a51"),
		new("item", "renaissance_military_tournament_helm_frogmouth", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09ae4d2e74d576f0d1d53c8d14d26daccfbbf9ed12eeda319ea06f8a76c6ae5a"),
		new("item", "renaissance_northamerican_feathered_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cf4fd6660d907a6cb8233983e978b0215c6272ecd220e02ef3dcd4759592739"),
		new("item", "renaissance_northamerican_fur_robe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6b09b083cdf1dc63343530c3fae546da4edd20c7f24abb2dd8fe9495b392842"),
		new("item", "renaissance_northamerican_furlined_moccasins", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1aef0db1e9cf5431d8b7319249b57f8186f8c91e2ce0e3b54bccc7ae0f194ae"),
		new("item", "renaissance_northamerican_paired_hideleggings", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e205fab482feba1f6b7ec1f1b8d14554c8546361e5b62cd68bcd27d9a6f9e621"),
		new("item", "renaissance_persianate_asymmetric_underrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "48933a1992a987fd2ff60acb3ae6fabed9057972643552443879b756d77c276b"),
		new("item", "renaissance_personal_east_asian_literati_document_wallet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "724f6bb9e906c7135a279bd30f37186a157b67a9144b96c60edd35da0162ebb8"),
		new("item", "renaissance_personal_japanese_ryukyuan_cloth_bundle_bag", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5842fa7a81a3331d666cfb5f76f488ac8afcb760b085d6243a93d23a72abc5c1"),
		new("item", "renaissance_personal_persianate_court_signet_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5450d519c0fae45b4abd3fbd385258fc5003429430db5410f9b9cfde6947e3a7"),
		new("item", "renaissance_sahel_conical_leatherhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "76e11d2340a71d532070c0dc6110b57f4108e7ffcac1f544a55b3773fad42f8d"),
		new("item", "renaissance_seasia_palmleaf_conicalhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd6c13395ec83fc6862e7acd6aafcbab2d34724b8a4faa26cc1ae17d423fa93b"),
	];
}
