// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch066() =>
	[
		new("outfit", "renaissance_military_armour_outfit_elizabethan_pikeman", "renaissance", ["renaissance"], ["item:renaissance_military_articulated_gauntlets", "item:renaissance_military_brigandine_livery_vest", "item:renaissance_military_corselet_breast_and_back", "item:renaissance_military_gorget_two_piece", "item:renaissance_military_morion_combed", "item:renaissance_military_plate_greaves", "item:renaissance_military_vambraces_fluted"], ItemSeederOwnershipPolicy.StockAggregate, "471b4818b6933b7a1ef7262c8a71eb620caacc4509835fdfde9087d1382c5c31"),
		new("outfit", "renaissance_military_armour_outfit_iberian_rodelero", "renaissance", ["renaissance"], ["item:renaissance_military_articulated_gauntlets", "item:renaissance_military_buff_leather_jerkin", "item:renaissance_military_cabasset_ridged", "item:renaissance_military_gorget_two_piece", "item:renaissance_military_padded_jack", "item:renaissance_military_plate_greaves", "item:renaissance_military_vambraces_fluted"], ItemSeederOwnershipPolicy.StockAggregate, "d28e38f3ad01f9ce5a2b1519ea1cc999a97085adb4f523d40543790e2374428b"),
		new("outfit", "renaissance_military_armour_outfit_muscovite_boyar", "renaissance", ["renaissance"], ["item:renaissance_military_articulated_gauntlets", "item:renaissance_military_hussar_karwasze", "item:renaissance_military_hussar_mail_shirt", "item:renaissance_military_kuyak_muscovite", "item:renaissance_military_shishak_muscovite", "item:renaissance_military_sipahi_greaves_lamed"], ItemSeederOwnershipPolicy.StockAggregate, "8407bb158241f524a5fb0c93e6f5dd61e7e50229c4e08c29f5ed0ce1361afcb4"),
		new("outfit", "renaissance_military_armour_outfit_ottoman_janissary", "renaissance", ["renaissance"], ["item:renaissance_military_articulated_gauntlets", "item:renaissance_military_bazubands_ottoman", "item:renaissance_military_janissary_vest_plated", "item:renaissance_military_sipahi_greaves_lamed", "item:renaissance_military_turban_helmet_ottoman"], ItemSeederOwnershipPolicy.StockAggregate, "ca5d5fa1f3af1e34b17315bd596cbfb8de95ba5ddc3064c489ab8fb51d7389a5"),
		new("outfit", "renaissance_military_armour_outfit_polish_infantryman", "renaissance", ["renaissance"], ["item:renaissance_military_articulated_gauntlets", "item:renaissance_military_gorget_two_piece", "item:renaissance_military_kuyak_muscovite", "item:renaissance_military_padded_jack", "item:renaissance_military_plate_greaves", "item:renaissance_military_zischagge_hungarian"], ItemSeederOwnershipPolicy.StockAggregate, "9dbc7c3ab9a95ae0bd847801fd840b77d14e42eb60e74bf116a60eca80b87265"),
		new("outfit", "renaissance_outfit_african_court_atlantic_status", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_africancourt_broadsleeve_courtrobe", "item:renaissance_africancourt_broad_waistwrapper", "item:renaissance_africancourt_longsleeve_sideslit_tunic", "item:renaissance_africancourt_raffia_shouldercape", "item:renaissance_africancourt_raised_woodensandals", "item:renaissance_africancourt_structured_crownheadcloth"], ItemSeederOwnershipPolicy.StockAggregate, "7878fd8760fdd6bdb82c2f7e44fcb3c9c1e8fd80458314a005d22362b63f052b"),
		new("outfit", "renaissance_outfit_overlay_guard_servant", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_ottoman_collarless_inner_shirt", "item:renaissance_ottoman_full_salwar_trousers", "item:renaissance_ottoman_short_cavalry_jacket", "item:renaissance_ottoman_short_fitted_vest", "item:renaissance_ottoman_small_court_turban", "item:renaissance_shared_clothing_ankle_boots"], ItemSeederOwnershipPolicy.StockAggregate, "5fb1775c2b362253cfd7beb0ce4c72e83c6f561a09caf0d041912e031c013b5c"),
		new("outfit", "renaissance_outfit_steppe_ordinary", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_shared_clothing_long_undershirt", "item:renaissance_steppe_pointed_feltcap", "item:renaissance_steppe_short_split_ridingcoat", "item:renaissance_steppe_soft_highboots", "item:renaissance_steppe_wide_ridingtrousers"], ItemSeederOwnershipPolicy.StockAggregate, "50a36b1da5db97ed3dbaca3cb1c98e3320014e2c79cd311d98a0601b7ed42863"),
		new("prog", "CrApKAnaTex13TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "515934839fd2efcf44bc0e68af01b1ffe01b507229f526eaf40fead7c84726fc"),
		new("prog", "CrApKAncCoo35TBla-415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0441a57ca35545c4f23bfc8c54c566cb7c3452f5c0cc26766f6a98371a208c9b"),
		new("prog", "CrApKAncHidandLea52TLea-630", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3a30521eccfbbb4ba3fd614772bc0c07e3cdd20c0edc313b98b6beaebe0c675"),
		new("prog", "CrApKAncHidandLea52TLea-645", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "51db3acb60fd2d3f14924f19b14177933f768d414ad15f210191903f2bf6ba41"),
		new("prog", "CrApKAncHouCra38TLac-3035", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d479e3447228de47571b904e459af5a05a765734f47f69171f716edba48bf486"),
		new("prog", "CrApKAncJewCra23TCar-315", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3215c53def53a8d9b58961396335e746f55c71bcb41b09bed20b2ad0e3455eb9"),
		new("prog", "CrApKAncJewCra23TGla-1125", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b6d317e2fb2de8165abff7e9c3ff58916c7cdd3e5ab1f05b07ce2235c2a9895"),
		new("prog", "CrApKAncMedTreSup30TMed-2615", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "91cbf4a66d2632c5749401c6804f8b8f952c7d7c6a3ee9d26bc265adadee84a1"),
		new("prog", "CrApKAncProandMobAid32TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1da2457b9e88d3f02e73c1b7c3d8d225ae4deac11dee4cb2a887466e65fa38ff"),
		new("prog", "CrApKAncTexPro3TWea-1515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e36e6c5dc670477d664792af29fd4c90e43f8a538b9462fff3b940a338a15300"),
		new("prog", "CrApKAncWea19TCar-315", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f14904155452fc1e29d79704d1eb5d91e7aaadbbe97bcfcc6cee70f62585aeed"),
		new("prog", "CrApKAncWea19TWea-1825", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f8e739c1d32130423ec2c2f32eb50de24ec70554a568246c9ae08d91940df0b"),
		new("prog", "CrApKBreandPas97TBak-4310", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0a4751faec06805e16b3dc47c652ea0e3cd486eb3f63b62e87d052d4e60f69e"),
		new("prog", "CrApKEccSil151TSil-2440", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ceaf6e57d7d15dd92a29b4cc8d8c59cfbce98b9896c0550d4d446be43272a50"),
		new("prog", "CrApKEtrFoo64", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bf9f3f8bcacc0e4882b7928fb66bf88fd0ceaa570dd0aee94925bbb0a0be2a4"),
		new("prog", "CrApKGerHouCra49TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5d0be6a9f22fa130e9919be461a4fb1a6fa6b10976dc53aa5d4e965cfc7c091"),
		new("prog", "CrApKHelTex4TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8de6395ab5350718f49159a25dda544d0901e9a1c2886c1f64e06794fa3ab151"),
		new("prog", "CrApKHelTex4TTai-545", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0461ac1b0ee8eee78dc58be3174d060a42a55830e8c4fae8300063f2ae546da0"),
		new("prog", "CrApKHouJoi67TCar-320", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "304baaee2bb913035bfa286ff61945b5c37a1d2dbab5e7dcb8d3439384e9f7e5"),
		new("prog", "CrApKHouLea70TLea-610", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6fdc9263fa0ac836b8ab7db8d6d3e9b1d6a92fb014185aec90a9fdb8c46cd25"),
		new("prog", "CrApKHouSto87TMas-1025", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d1e26cc0141f7f78e82a682f91b2784c0eedc70d91d57bd638f99e038dff961"),
		new("prog", "CrApKMedFooPro94TCoo-715", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bdce1d0d076c40e72d8a6c46debf72b8cc9f3e3a032ffb44131ce336fa433cb"),
		new("prog", "CrApKMedIndFou68TCar-320", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b94ef418126f2a6492762318ff1bde0210ec16f4b9cd0c3d4c2333fd4308dc0"),
		new("prog", "CrApKPerTex11TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7f3e9e3071fac04594a399cd4d2ebd6a0da20870599ac7c88eb4a3150cd071f"),
		new("prog", "CrApKPerTex11TTai-545", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "59d0ca87a387c6d1fff0044f99113cb34fbd43c853e1fbb64b528b6a1623df81"),
		new("prog", "CrApKPunTex10TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec07392ff9138fc257fdc7dc9ab90bc7a6d36f1d589bdc3fdf8c1571d5c3359c"),
		new("prog", "CrApKPunTex10TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "debd01fdbe8f7db712a120a8771cfa6a8a4319da23c55cd3cac1ae624a6d8fe4"),
		new("prog", "CrApKRenandEarModJew140TScr-2915", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "50d175a0d04d6f6f4a7d81e5af1dacbd7f21f4e204f022ee68e8532053ba5dea"),
		new("prog", "CrApKRomTex6TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0d1639b76d7c6a613160e2ee783734433488f618fa689716ce611aa07f4b16a"),
		new("prog", "CrUseKAnaTex13TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2533283caa7276952df494f120f7867ee0e65e7e594366141785bab615d91087"),
		new("prog", "CrUseKAncHidandLea52TLea-625", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9767af2dfc5afa189e1692e68da979f863dde2d94a2f49e1101452fda6a5a03a"),
		new("prog", "CrUseKAncLigandHea15TCan-2810", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf175e608490b63b5c8b6e62020635a8d8771f71ca7e85756af29a4efcd83b2a"),
	];
}
