// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch067() =>
	[
		new("outfit", "renaissance_military_armour_outfit_polish_winged_hussar", "renaissance", ["renaissance"], ["item:renaissance_military_articulated_gauntlets", "item:renaissance_military_hussar_cuirass_ridged", "item:renaissance_military_hussar_karwasze", "item:renaissance_military_hussar_mail_shirt", "item:renaissance_military_plate_greaves", "item:renaissance_military_sabatons_lamed", "item:renaissance_military_shishak_polish"], ItemSeederOwnershipPolicy.StockAggregate, "cd1868f168a0bda01353fd6c785193361cd5e55e12eee0d771211f67212cebb9"),
		new("outfit", "renaissance_military_armour_outfit_portuguese_seaman", "renaissance", ["renaissance"], ["item:renaissance_military_articulated_gauntlets", "item:renaissance_military_buff_leather_jerkin", "item:renaissance_military_gorget_two_piece", "item:renaissance_military_morion_combed", "item:renaissance_military_padded_jack", "item:renaissance_military_plate_greaves"], ItemSeederOwnershipPolicy.StockAggregate, "779aa3f2feb858c135491fa3d327213da6513975131fe41df205adc012f7e2d2"),
		new("outfit", "renaissance_military_armour_outfit_venetian_marine", "renaissance", ["renaissance"], ["item:renaissance_military_arming_cap_padded", "item:renaissance_military_articulated_gauntlets", "item:renaissance_military_barbute_open", "item:renaissance_military_brigandine_coat", "item:renaissance_military_brigandine_livery_vest", "item:renaissance_military_gorget_two_piece", "item:renaissance_military_plate_greaves", "item:renaissance_military_vambraces_fluted"], ItemSeederOwnershipPolicy.StockAggregate, "ded4c14fd5fb2ff829467b2fb57cd6f56db57c9b0ea5fee39d0562390fe80d4e"),
		new("outfit", "renaissance_outfit_east_asian_literati_ordinary", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_ming_black_cloth_scholarshoes", "item:renaissance_ming_crosscollar_innerrobe", "item:renaissance_ming_long_sidefastened_jacket", "item:renaissance_ming_soft_scholarcap", "item:renaissance_ming_wide_drawstring_trousers"], ItemSeederOwnershipPolicy.StockAggregate, "900ecfb35f21ef063163c0157bd4413f473a17103c0ef3365686d9b1395df1f6"),
		new("outfit", "renaissance_outfit_italian_courtier", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_western_feathered_velvet_bonnet", "item:renaissance_western_gathered_linen_shirt", "item:renaissance_western_joined_hose", "item:renaissance_western_short_cloak", "item:renaissance_western_slashed_doublet", "item:renaissance_western_square_toed_shoes"], ItemSeederOwnershipPolicy.StockAggregate, "a8eee8f7d7e59a2ea39cc80aa15037e9417d37aace0454ca198d8efc1e9f6abe"),
		new("outfit", "renaissance_outfit_japanese_ordinary", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_japanese_field_trousers", "item:renaissance_japanese_lacquered_conicalhat", "item:renaissance_japanese_smallsleeve_wraprobe", "item:renaissance_japanese_splittoe_socks", "item:renaissance_japanese_wooden_clogs"], ItemSeederOwnershipPolicy.StockAggregate, "e3151266c8e90e3100cca90dfbe9574372bf96a2eb37e9050d1bc706ad34ae44"),
		new("outfit", "renaissance_outfit_maritime_east_asian_ordinary", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_ryukyu_pleated_wrapskirt", "item:renaissance_ryukyu_short_wrapjacket", "item:renaissance_ryukyu_widesleeve_summerrobe", "item:renaissance_shared_clothing_cloth_headwrap", "item:renaissance_shared_clothing_textile_sandals"], ItemSeederOwnershipPolicy.StockAggregate, "a75e633fe75e30d44516b61c7d254e704b3f5388f6a4a12e79440027ffe09b05"),
		new("prog", "CrApKAnaFoo65", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f771291ad3147781514cdc0ec456ecfed3966e51f53f1d193102716df8d4f927"),
		new("prog", "CrApKAncAgrPro54TDye-1720", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "49a66e6a7d74d108ffb32f66f30185cedaa7f9fd0bfcd1e7f3d626ac02e2e32a"),
		new("prog", "CrApKAncArm20TLea-615", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7639bc9f5bcc65ab8f269774bc060d4c9c952e31405dbd9d891eb49b77c1fbe6"),
		new("prog", "CrApKAncJewCra23TBla-420", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b7b3b5eb097c3a8759836dd7818d68b0ed0d4a8a934096e4d8c863a3c16a5aa"),
		new("prog", "CrApKAncJewCra23TBon-2220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4afdaef2159ebd51ec632841ff102545a3e519e9344c7d5d77246db4156e8ea0"),
		new("prog", "CrApKAncStoBonandHorCar40TScr-2915", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0f643d8fb82768d5010acf201110796d945f92051fb6eb4558a779f45bfd000"),
		new("prog", "CrApKAncToo17TGla-1115", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e85f2b1051382f834963ec172f19e5f642d1443950a6559f46071a95df3b726"),
		new("prog", "CrApKAncToo17TMas-1015", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1e4659c1cbaad486428d27c37953cff3bdf0d08ce56dc1b5883d70a3684a053"),
		new("prog", "CrApKAncToo17TPot-225", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "47000b5be5d5838c3be74c3489fb9e15a9422fba79bfdba4593fec0847749efd"),
		new("prog", "CrApKAncWea19TRop-2015", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "53baf84b06a343e43794f606a64df48a1ec79c7dd231b1e0d4f2f8b0f60a9bec"),
		new("prog", "CrApKAndCoo109TCoo-735", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d676d921b03a7420b7834a914683de98e30b2e79a4751b3681e4ca486591118"),
		new("prog", "CrApKCapandHoo131TTai-530", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "57171f5ce3bad14bbe3f956d00214b76dd5c33ce34bd9fe06f81863bec2ec02a"),
		new("prog", "CrApKCarSma80TScr-2920", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2be2c1ddb76a16ec6d74cd7a9a8c2dedf9cc8c39b5ece9190131a17f26ce09db"),
		new("prog", "CrApKCenMexCoo116TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce47c4bcc1e7dfc9b6839a6fa6f090cbd733699127006fcd57f625d5816d00de"),
		new("prog", "CrApKCleSup77TScr-3610", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b91030b0a9e9e29a9d2fe4ad77ad05a79133de81c01414193f5311da71192ae7"),
		new("prog", "CrApKEgyTex5TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5699767a058585d4b7501ba75fd15dab0598c375e045a458b383b6d7c4aa2b6"),
		new("prog", "CrApKEtrHouCra44TPot-220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "71c31b6d58d1d75611b679151676f57d1c426dbeb40535666d7a521f8f6039c4"),
		new("prog", "CrApKFinMet82TSil-2430", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ede7ae78c7453689b1af5fef287be617bbb4e00a903e294c89b4c4ab11b43bf"),
		new("prog", "CrApKGerCoo113TCoo-735", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3787b7a5e78670ef7d8344930b83e7e5cdb915fb310429136f04b41b3de53565"),
		new("prog", "CrApKGerTex8TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b81c48ac7472f6a988ee749c7ce197b393b1008dc06e83ced253ecffbfee92d"),
		new("prog", "CrApKHelHouCra41TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f400ea9cc5ebbe726d83a0fe5a805827582a0fef19e54a580c67db584a1a63d"),
		new("prog", "CrApKHisWorFou1TCoo-710", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43bc863ab2ec8e573b16806550999e6baee58e33643fccf3f327b68fff67a069"),
		new("prog", "CrApKHouMet81TBla-415", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87d290e7a9364dc6c2910c149641cbdce85ddd38dceae2d8bfa892e6143d2148"),
		new("prog", "CrApKHouSew75TTai-520", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "92a7b8e5ef3eadcb4797684715fd5373fdb19f18c4ffdb9ecb81871f27b14e1f"),
		new("prog", "CrApKHouSto87TMas-1030", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1363cb8e1e64242696afc40a6e277cacd862aa4dab1b8734b6223fd223c3e34"),
		new("prog", "CrApKIbeCoo120TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3eab31a512b3761f382bb204e180909a595ee3a9474d320497ec5789d1c5ef8"),
		new("prog", "CrApKKitPot69TPot-225", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "24da198e77d4f563d99f3e3d9a8f227a553c77a7cb5f91c78c7b9e73c8d97b87"),
		new("prog", "CrApKKusHouCra45TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c4abbd50b847b35b0c678072038f048161573bbdcee3752e4d5b47bcbcaaeef7"),
		new("prog", "CrApKMedFooPro94TBre-4120", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3fb61109b73ec2e0dc291cc80545b12013f90eed7818d20c6716297d2ef3aa7"),
		new("prog", "CrApKMedFooPro94TCar-310", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2c493a6cef02801a19f93044de9a897d3134a6728e55d2453f18b000c846017"),
		new("prog", "CrApKMedFooPro94TMil-4015", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a2475cfe1489589103492ba46782c80cddebbb5d2cba941ca2b53ebb537d214"),
		new("prog", "CrApKMugCoo144TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1712a5de47c5cd5447bdd983598475a3c3bb064d840407a39ead1228b7f99f2d"),
		new("prog", "CrApKPriProHisComWor2TMas-1025", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f641f868ea7d4835020d942e265040a6f5c7bdfb5cbe866dea5569f4cebd6c3"),
	];
}
