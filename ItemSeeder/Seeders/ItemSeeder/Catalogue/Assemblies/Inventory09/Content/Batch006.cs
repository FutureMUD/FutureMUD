// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch006() =>
	[
		new("craft", "Blacksmithing/make bronze hoop earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_hoop_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "5306b40914d31c29d2c8dfdbfba08c12e9165d1306df763b7fc43b54e68be7ad"),
		new("craft", "Blacksmithing/make bronze incense censer", "crafts", ["antiquity"], ["item:antiquity_bronze_incense_censer"], ItemSeederOwnershipPolicy.StockAggregate, "21d569ff93845c321c2cf6ebbb12a58887c70a63aa9e75709cdbcc9937f72ac6"),
		new("craft", "Blacksmithing/make bronze leather awl punch", "crafts", ["antiquity"], ["item:antiquity_leather_awl_punch"], ItemSeederOwnershipPolicy.StockAggregate, "e42f6548004a38dd087bfd8a95203828ddcfd625cd7038c9694a0691c7fe18fa"),
		new("craft", "Blacksmithing/make bronze papyrus strip knife", "crafts", ["antiquity"], ["item:antiquity_papyrus_strip_knife"], ItemSeederOwnershipPolicy.StockAggregate, "78af1163febd17da7cfa1c2a0dfbb21054aaad5dc189d490a2d3cb2eaf70cd89"),
		new("craft", "Blacksmithing/make bronze textile shears", "crafts", ["antiquity"], ["item:antiquity_bronze_textile_shears"], ItemSeederOwnershipPolicy.StockAggregate, "db69bc8e2686b8158e47f075a2f11424d2d5b0c421b2f55b70626f8ed8db52a2"),
		new("craft", "Blacksmithing/make bronze wood chisel", "crafts", ["antiquity"], ["item:antiquity_bronze_wood_chisel"], ItemSeederOwnershipPolicy.StockAggregate, "c45fb1b4125e318d59d86609ac47389c03a85569095e65771e5eaf09b3318fc4"),
		new("craft", "Blacksmithing/make copper ankle rings pattern 2", "crafts", ["antiquity"], ["item:jewellery_copper_ankle_rings_valley"], ItemSeederOwnershipPolicy.StockAggregate, "209cf5ecb4dd66d5c0bf57c90ab1a4a7cb24e3edae6efc700a300643a01de0cf"),
		new("craft", "Blacksmithing/make curule-style bronze stool", "crafts", ["antiquity"], ["item:antiquity_folding_curule_stool"], ItemSeederOwnershipPolicy.StockAggregate, "c8f337fda658579f2a6a2d88d05250848923fb427434543fe8a1e457951739e4"),
		new("craft", "Blacksmithing/make false weight set", "crafts", ["antiquity"], ["item:antiquity_false_weight_set"], ItemSeederOwnershipPolicy.StockAggregate, "f851a899820ab7c4cac7fcdcfd85b593c485d1530ba62aede5d67356b9f40da3"),
		new("craft", "Blacksmithing/make iron wire bracelet", "crafts", ["antiquity"], ["item:jewellery_iron_wire_bracelet"], ItemSeederOwnershipPolicy.StockAggregate, "c22148f20040f67249caa965bb1ebbd65ce7c5383990cf90d92c2dd42b13e16c"),
		new("craft", "Blacksmithing/make low bronze workshop anvil", "crafts", ["antiquity"], ["item:antiquity_bronze_anvil"], ItemSeederOwnershipPolicy.StockAggregate, "06702ca8e0114adb0fcabd4d691f305224da859052784b74f56b9d1e6c392681"),
		new("craft", "Blacksmithing/make shallow bronze phiale", "crafts", ["antiquity"], ["item:antiquity_tableware_hellenic_phiale"], ItemSeederOwnershipPolicy.StockAggregate, "cad20a07a9e5e197da8638c9f802f35c58e3309497838b8cc8b9a6feb7025928"),
		new("craft", "Blacksmithing/make small bronze belt flask", "crafts", ["antiquity"], ["item:antiquity_liquid_bronze_belt_flask"], ItemSeederOwnershipPolicy.StockAggregate, "d083015291184a4a7832c97c2c088b9498d08c248890e38cf1ad3184dcb9f6ae"),
		new("craft", "Blacksmithing/make tall bronze lamp stand", "crafts", ["antiquity"], ["item:antiquity_tall_lamp_stand"], ItemSeederOwnershipPolicy.StockAggregate, "2003c5b42b5f9e95bfcc1c1551b6568262a8e40a6f5506f433136d0135d038ab"),
		new("craft", "Blacksmithing/make wine measure cup", "crafts", ["antiquity"], ["item:antiquity_wine_measure_cup"], ItemSeederOwnershipPolicy.StockAggregate, "ec2cf2a703cd374d8c4dd4adf7d8c773eba35661ebdcba443a1b50220cc70114"),
		new("craft", "Bonecarving/make carved ivory bangle", "crafts", ["antiquity"], ["item:jewellery_carved_ivory_bangle"], ItemSeederOwnershipPolicy.StockAggregate, "ede651c5251ecbaad7cffe77e02088349444d6878f8509804654541fdb94360b"),
		new("craft", "Bookbinding/prepare codex binding stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "478c4456ea8d1bac9e967f3180d2defe38ee00ad55006064a944c849ebce5d6e"),
		new("craft", "Carpentry and joinery/build $colour strapped pattens", "crafts", ["renaissance"], ["item:renaissance_western_pattens"], ItemSeederOwnershipPolicy.StockAggregate, "3d58bbd5a5f9906a593f01313060a67f46a789c292da06aeb882f7c2b65b8f46"),
		new("craft", "Carpentry and joinery/build $colour wooden-soled overshoes", "crafts", ["renaissance"], ["item:renaissance_shared_clothing_wooden_soled_overshoes"], ItemSeederOwnershipPolicy.StockAggregate, "8e6ccf0768ea105113abbb838b7191ed0863a194a0fed4c3ac0645f991d89671"),
		new("craft", "Carpentry and joinery/build bird bronze lattice gate", "crafts", ["earlymodern", "renaissance"], ["item:preindustrial_door_lattice_gate_21"], ItemSeederOwnershipPolicy.StockAggregate, "f1c5927bf214fbc36662af9110de784a9fef28444987199bd2c4c452e371edb7"),
		new("craft", "Carpentry and joinery/build bird oak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ib_garden_gate_67"], ItemSeederOwnershipPolicy.StockAggregate, "affa544af16b58984847a5f4fa74d914b24d457e487a6e75978146b3d2fc5b66"),
		new("craft", "Carpentry and joinery/build bird pine secure door pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_kongo_secure_door_460"], ItemSeederOwnershipPolicy.StockAggregate, "a43daf409af6294a1929409700d7878bdbb878a47c357cd6a41e122a3ed84cb8"),
		new("craft", "Carpentry and joinery/build bolted ship's mess table", "crafts", ["renaissance"], ["item:renaissance_furniture_shipboard_purser_mess_table"], ItemSeederOwnershipPolicy.StockAggregate, "ca0e0a004dcb4adf33cf68ef9acd8f92bf1ef428c94833640b4bb6d93cf5d65a"),
		new("craft", "Carpentry and joinery/build braided teak courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_mca_courtyard_gate_616"], ItemSeederOwnershipPolicy.StockAggregate, "85b7a25c0326cb860428b0f0e7e0194bd7e9561ae835dd265fcb02b6aed6b23a"),
		new("craft", "Carpentry and joinery/build braided teak screen door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ming_screen_310"], ItemSeederOwnershipPolicy.StockAggregate, "1a67c36ecf54f54b5627b1ec7fa0701d4cc0f3bbd8f44a0ec44c3bdf6250ec2f"),
		new("craft", "Carpentry and joinery/build brass-faced bazaar till chest", "crafts", ["renaissance"], ["item:renaissance_trade_ottoman_bazaar_till_chest"], ItemSeederOwnershipPolicy.StockAggregate, "c2a1cf35f4608aa7d59892341970a9d5edc5beb456b6ab7f49b29f84e07ed793"),
		new("craft", "Carpentry and joinery/build broad slotted cedar large storage cabinet", "crafts", ["renaissance"], ["item:renaissance_furniture_mar_large_storage_cabinet_02"], ItemSeederOwnershipPolicy.StockAggregate, "4415ffa10f1466296b9c2ccf0314b6a09a8d112ef056f52946a0b93799db42eb"),
		new("craft", "Carpentry and joinery/build broad slotted oak nightstand", "crafts", ["renaissance"], ["item:renaissance_furniture_mar_nightstand_02"], ItemSeederOwnershipPolicy.StockAggregate, "fa879d11a787a95898690e0647940b027787d0d9f55477b6e2eb376813d3cd43"),
		new("craft", "Carpentry and joinery/build checker cedar courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_courtyard_gate_22"], ItemSeederOwnershipPolicy.StockAggregate, "e09212f691f1dcec23992ed3f5c8d846f04a54a1327e1e2e816a46a97fbdd912"),
		new("craft", "Carpentry and joinery/build checker cedar screen door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_gb_screen_44"], ItemSeederOwnershipPolicy.StockAggregate, "d5a7ff56c2ebb06e7df4e8d3cc7937ea29a94efdaca112ff9e3a194e0f2364dd"),
		new("craft", "Carpentry and joinery/build checker pine lockable door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_gmt_lockable_door_668"], ItemSeederOwnershipPolicy.StockAggregate, "bc451e610be1c41c0db47ee9e7c306f29332d7f103e85aea14f4c7c0abaef083"),
		new("craft", "Carpentry and joinery/build cloud pine secure door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_bra_secure_door_555"], ItemSeederOwnershipPolicy.StockAggregate, "4c965957348f11a52d7a9a80ff138f6ac35c3c23dcbf3e7cff44eafb61fae73d"),
		new("craft", "Carpentry and joinery/build cloud teak wicket gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_pip_wicket_210"], ItemSeederOwnershipPolicy.StockAggregate, "c7953d012c6f2cfaae332bac9fdec200113563aae8cd4c9dbf9d91b149545de1"),
		new("craft", "Carpentry and joinery/build cloud wood secure door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_secure_door_60"], ItemSeederOwnershipPolicy.StockAggregate, "f6bd349d9f5d71fea996e363b12417ab3656e50de4d9f116c8322a5f5bb874b6"),
		new("craft", "Carpentry and joinery/build cloud wood shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_saf_shutter_214"], ItemSeederOwnershipPolicy.StockAggregate, "76554e0ff6e8eb94ade247722445204bf98188b33425932ae967319ada6eb166"),
		new("craft", "Carpentry and joinery/build deep brass-vessel shelf stand", "crafts", ["renaissance"], ["item:renaissance_furniture_south_asian_merchant_vessel_shelf"], ItemSeederOwnershipPolicy.StockAggregate, "6601534281b9d24ea6e3bb28941d6c8da2803f4c41bd263f3930a09eeb87ce8a"),
		new("craft", "Carpentry and joinery/build fitted brassweight trader's box", "crafts", ["renaissance"], ["item:renaissance_trade_west_african_court_brassweight_box"], ItemSeederOwnershipPolicy.StockAggregate, "6f4711ccc5d249cb1caf6079813f8196b13b32408d790b2ea26cd733236ab07f"),
		new("craft", "Carpentry and joinery/build fixed tankard-washing vat", "crafts", ["renaissance"], ["item:renaissance_furniture_tavern_inn_tankard_washing_vat"], ItemSeederOwnershipPolicy.StockAggregate, "cd54be99faffa862ec0efcda940298413c6c177afa7ce28e122f15b2b3cd7669"),
		new("craft", "Carpentry and joinery/build flower-head cedar secure door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_plh_secure_door_137"], ItemSeederOwnershipPolicy.StockAggregate, "e75430596eff29db14d0dce4bae842349885967c15cee10218e155a1ff938e6e"),
		new("craft", "Carpentry and joinery/build flower-head oak lockable door pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_kongo_lockable_door_459"], ItemSeederOwnershipPolicy.StockAggregate, "8c3dc6eb6d7ab74e56047db1d82a1195808ffae81a2e7890453f63401b999136"),
	];
}
