// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch064() =>
	[
		new("item", "renaissance_ming_soft_scholarcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a01471de371b341d7d67ee895735f7dd3086c34774ea75e02dad98abf872c1bd"),
		new("item", "renaissance_ottoman_quilted_undercoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "408fefc26646fff7846b272ed94c49f2ebf645fc17c0abcb736f3907c2d01936"),
		new("item", "renaissance_ottoman_short_fitted_vest", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e99e5828702a7d131a2f1ff046baf4c24964b947bdc3c33e6687cca55362cf17"),
		new("item", "renaissance_persianate_long_inner_shirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3f85b14f1a12fdab14035e06343b7feaa64854aa16a5e7460b067d7db87192f"),
		new("item", "renaissance_personal_andean_storehouse_coca_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "68b1b53474eabb298024c30fe49101394aaf45d211afaba0cd05008566d607de"),
		new("item", "renaissance_personal_andean_storehouse_gourd_bottle_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67e2d63b79c1e6159c2c0b85ef7effb46d4d23284108d293bd589d54801693f9"),
		new("item", "renaissance_personal_atlantic_contact_birchbark_document_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "68f0f2bc260ff32d51c2984556da343ff441b7562aad17fa2afc68867a371cf2"),
		new("item", "renaissance_personal_sahel_redsea_indianocean_rolled_document_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1d0c0c1824c772edde3eb1a83cf53154667b677b1a5d5187a4868fdcdfb71f2"),
		new("item", "renaissance_personal_urban_kitchen_recipe_wallet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5298a13649cd7334d06692f3c043953447deb0dddd0ec682f7d9b779fa5d5629"),
		new("item", "renaissance_personal_urban_kitchen_waterskin", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "58c6a3ccc84f218474a0311a30a39387e7a761990c5fb8e95679d4dd29a9cefd"),
		new("item", "renaissance_personal_west_african_court_bead_merchants_bag", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7cc6211e9c94fbacd21a8df065f3cb340bac545bb2a8a6ac7f6f5a4c652e6794"),
		new("item", "renaissance_repair_fine_clockwork_repair_kit", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac861a65a6a48186a5fb59c2eccafd2d6280ab6fcc014bcb68e87644a22331be"),
		new("item", "renaissance_repair_optical_instrument_repair_kit", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a784d62f2a5866dd03275060c391f76eea6da429204799540e900152f95c1c26"),
		new("item", "renaissance_sahel_embroidered_necktunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b8679375b3c3c75ea143f172d8f7013b9047fa0aaa88124e66509298967d2a9"),
		new("item", "renaissance_seasia_fitted_dancebodice", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9492331d68e671c585025feec50d41a0e2b892767464f2bb642758a5e202b6ef"),
		new("item", "renaissance_shared_clothing_breast_wrap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87b45a00d6154675bd7551d4c725c66f591b35dff62d842f3985f49bf1bd6f20"),
		new("item", "renaissance_shared_clothing_face_veil", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d3b7941202eec81cf3bc66b0941fa70f4edf41f2e19ca7ed2811d965b796dc9"),
		new("item", "renaissance_shared_clothing_gathered_skirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d7391d9f3c7e390650332b448b24be5cf2898948b91e584d9e7e2dc0c0b2f24"),
		new("item", "renaissance_shared_clothing_high_riding_boots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18e446bce839d23d2434d84f37b8b0b01cbf304c9a278296a045519b8b68229f"),
		new("item", "renaissance_shared_clothing_low_ridingshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8caae2afa517276a6a91407cde2c7be8de5c75fa978ee1c423e53f41b7e3be4a"),
		new("item", "renaissance_shared_clothing_mittens", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "663258dd46bc6bb94bf35fd95137a23411ece7e9e9bae92f7972059fdccd5585"),
		new("item", "renaissance_shared_clothing_side_slit_tunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0870649ecf9040d49387f589f02e51ff7a2e35e191963107688726cd2e5ed03"),
		new("item", "renaissance_shared_clothing_straight_tunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9af25e3f2ef4a54ed4fe9ce19669409e928752b99c462444b1c66d9e68aa2392"),
		new("item", "renaissance_southasian_stitched_loindrawers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "98ff2362d95b0f064c41af7eac36a2a06e11b9bdadb0185c445e86346fddd40a"),
		new("item", "renaissance_trade_atlantic_contact_mission_supply_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c797575f6a148bd868de534e9b19dfb40247d60d2996bbb587fec00f9935596"),
		new("item", "renaissance_trade_japanese_ryukyuan_shell_faced_export_casket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1915a0ab3b4f14e2bd23da0c6f3178c0b4cdba56a316d1307e0a63ea8ba8a043"),
		new("item", "renaissance_trade_ottoman_bazaar_spice_sample_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a1f4f7b3407a3607bd4fffb61cd025b931a6ad3547c70880a48160e98e75565"),
		new("item", "renaissance_trade_urban_kitchen_dairy_pail", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3194ad4bd2efbcbadb563d38077e5312a8706591c04246b7b64c920012885de6"),
		new("item", "renaissance_trade_western_counting_house_coin_weight_casket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac80c5cfdd62ebbe2ea28b84c5ee2ea145e92661ba05211b54e9bc5f0ef8a6e6"),
		new("item", "renaissance_trade_western_counting_house_merchant_till_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "13f0ee220d929bc2d3707c3f053a8f725e661e5a80eb5120ec3fdc583cb4ee78"),
		new("item", "renaissance_western_back_laced_bodice", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "958329ae04a0a16f0040678cf6e4e4a06a885ed83e85e54cd78485b28e7b9783"),
		new("item", "renaissance_western_side_laced_bodice", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5983aedb4fb08fb300e1976b0d39f837eae395cbb144fb5b055b2dc5e88b170"),
		new("item", "renaissance_writing_archive_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3df5331dfbe86bd3b66ad06be4846898efb91f4a1633cf548133f59a090a1c4"),
		new("item", "renaissance_writing_notarial_instrument", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be5e1287b340c051c93b1a65349cf506b6b534f6f9fd94810723c60b59f313cb"),
		new("item", "renaissance_writing_printed_prayer_book", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6335fd3e8efdc82bbb0cbf97e662254ccbbe02f28721a28eeb9fdb73c104980f"),
		new("knowledge", "Ancient Household Crafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b46d9ac7fd5d3f668f6efb43f33d70223ffefd16abc8a2fdeb14971ae78d8e87"),
		new("knowledge", "Ancient Parchment Making", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6674171bce16e833a2c312e079348c1b7cfb644f48303e3c7360787422bc9f82"),
		new("knowledge", "Atlantic Exchange Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5278c98c3ff18f7d6aed1e8a210511b27776158dfa3d8a2bb332660afa3ce601"),
		new("knowledge", "Ink and Seals", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d08436f9f84d8e40408d66aa5ffb6e2cddfc4045ea84eebf64d71cc88a352fe"),
		new("knowledge", "Japanese Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c56ea4162baa9b408a7d58ed5e40b709eedf888aa19e498bfac41d783698fa6"),
	];
}
