// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch065() =>
	[
		new("item", "renaissance_medical_mummy_powder_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9969dd919df5322901af751f8060d1aa7d77bcb61db35a053461a4abccdc770d"),
		new("item", "renaissance_medical_neck_support", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0455222dc194abac854bc30fc7013080f2931f2162c394d75b1c20253c841bec"),
		new("item", "renaissance_medical_sarsaparilla_root_stock", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b33c0f56c978d5085eca2964c96f1062cd971624dd04d1e2834f790358e2518"),
		new("item", "renaissance_medical_stable_eye_wash", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "653b55ff8316134892eea97bd5585e506c1b410899b2e9fb85226b2d1b7dd179"),
		new("item", "renaissance_mesoamerican_featheredge_crown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c64df7a04dbff8e88d28771818d90fa0102f2bee8dea51825c15b1ee2ff5a3d"),
		new("item", "renaissance_mesoamerican_featherwork_tunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1d7c0991b3ca4c17e42c173ad9e3efa0525a77904c4df5c33172c2e152b60aa"),
		new("item", "renaissance_mesoamerican_long_wrapskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b3c422eb712b021aafdb9d54ad3ddb6a2302167311136113a3ad0258f02fcda"),
		new("item", "renaissance_mesoamerican_panelled_loincloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ea993273039efccfbd3878db10d19ba90bfbe024bfa9ef62fa4b0627487264b"),
		new("item", "renaissance_mesoamerican_woven_headcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5720c9d5b67d50db752948628b00865b8084c1a82b872466e4c1d6b2f2f4a5ab"),
		new("item", "renaissance_military_bazubands_safavid", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7be091f3d59310416b9287590a0ccf86b0bd9204dabefed894e8986a780bd843"),
		new("item", "renaissance_military_jousting_breastplate_reinforce", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e08a3d93947c8c022386565fe9d1199e0b2da9f2ccd0b885e93976889465e5f9"),
		new("item", "renaissance_military_menpo_japanese", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95efacd0ec66ed7b17a59ded2ea6c6371f7693f723f6058e25fac783cf701070"),
		new("item", "renaissance_military_rajput_coat_quilted", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf4134f090c1e8127e8d13ddfa0d8e4a9edfd02d75c6ad2ece9cf78e8e8b0920"),
		new("item", "renaissance_military_rapier_swept_hilt", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d9e737ab024ef7b5c9e96c274c8f953d3de18f3c151015642baefc1dc4980b0"),
		new("item", "renaissance_military_rattan_vest_siamese", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a25e7dcc0e2f8a75ad9daf061997c611c97e9a956967738ac951cd013778155d"),
		new("item", "renaissance_military_takouba_straight_blade", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e0c61be92bce078fec22355daf9734b61d573f85b0c2d13b8a829195b5b4d69"),
		new("item", "renaissance_military_zischagge_hungarian", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "457e86caf1f9612a22594870cfd0e8e5478fd1c1cc2828f51d7fb87c9ca15a40"),
		new("item", "renaissance_ming_long_sidefastened_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fabe1fc2742648274d3a39da82f71d5408a3e74ec1843ef3633780e2ba68a91"),
		new("item", "renaissance_ming_winged_officialhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00dd3744a0117a1628e07aad59c0b8f7d8b08e3bcc34eb4c488e0f5e245620c9"),
		new("item", "renaissance_northamerican_soft_hide_winterhood", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd7b69a85ece91ba38518c3432e397f6ab9ac64fba9315233a34fd69c600ffc5"),
		new("item", "renaissance_ottoman_collarless_inner_shirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0330663d962f0ed7a604318e7acc1c61603b8c86af46969f222fc66767707a26"),
		new("item", "renaissance_ottoman_dervish_wool_cloak", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f2ccc6fb6bfd4b0052518508b6f7f4a078d0fabfc9a379185b723b98faddaeb"),
		new("item", "renaissance_ottoman_full_salwar_trousers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "84bc4dd516d20e2764643bba9da6a1eaeaf51200ec41de7674c2073b849bfa79"),
		new("item", "renaissance_ottoman_small_court_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bc7044aaf954839b7759b28abee679609c1ae69d0924861f10685e4b360cd75"),
		new("item", "renaissance_persianate_hardsole_ridingshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbd19eb46f535ee5d0df9ac4df9dc045ba7c888dbbbbe297789581d2730deefb"),
		new("item", "renaissance_personal_elite_household_fan_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6c60a8b7d4952bc0ac048a155151ff9d407a739757e0943d8470705e6f2946c"),
		new("item", "renaissance_personal_japanese_ryukyuan_brush_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8387472a2dc0cea4e6a64838925a8f2be7c83e071ec86b698360c546ade24342"),
		new("item", "renaissance_personal_persianate_court_perfume_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d3e89c756d308be25aae7a00bdcd2debda14371a56237aa4997a724a528d7b2"),
		new("item", "renaissance_personal_persianate_court_shoulder_bag", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b9ae94abc3fa0e5a31521a322b91f2510aac9ab520d91f829540256205cac37"),
		new("item", "renaissance_personal_sahel_redsea_indianocean_manuscript_satchel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c3e1114eb4c1904dee43b513e0ffc1f34b61046a020bab6d293a0ac3abe98af"),
		new("item", "renaissance_personal_south_asian_merchant_betel_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c17cfed212a1016d617a07bdb1632d632a3d97af38bd350aeb22ecf40effea2c"),
		new("item", "renaissance_personal_steppe_caravan_felt_shoulder_bag", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54a11b7c8557484486dabc56fe685cafe11ee36112a9867ab2c96fa700f40581"),
		new("item", "renaissance_personal_tavern_inn_servers_tote", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4fe021ba58f8beadfd1b9715035423ae4aa94491a3ae254e1f2fb115a188c1f2"),
		new("item", "renaissance_personal_urban_kitchen_market_purse", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e600b90428a6e604c1dfdab7881d3f801f4288bb8de018ade0ca84eb9e232dc"),
		new("item", "renaissance_personal_western_counting_house_cashiers_purse", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8409055846c47d7d4a5db58eedfbf1987b63a9ed00c110d152e46cefa380f22"),
		new("item", "renaissance_ryukyu_pleated_wrapskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "65197294eb2933406287faa6d22d3279d1bfc2bf98870d732cc9b9768ac10adf"),
		new("item", "renaissance_sahel_narrow_longtunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cca6bf90713e58cd71f915c5be02906e6a0f0b134bd5386c8518a32cba69e8b"),
		new("item", "renaissance_sahel_soft_ridingboots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8e258f39fab193923b089502bfc4e62e14860aef543a42ab18eb1d55d1a0f30"),
		new("item", "renaissance_seasia_full_ceremonialskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "36478dc47cc2ad6241906ada51f0a11da71210624328f8d07b61af93f99f6cff"),
		new("item", "renaissance_seasia_short_collarless_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee9e747db99f55d6140d26dc9b7d4274078d1bbc60df4a262ff886ca6cd0d74a"),
	];
}
