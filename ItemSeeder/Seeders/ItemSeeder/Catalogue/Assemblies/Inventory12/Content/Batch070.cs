// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("prog", "CrApKDaiWor98TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4fd244f32da57cca43aff3e846ca15a250bcab2addce8ca0a8bb0bc72e5ab5e1"),
		new("prog", "CrApKEngCoo121TCoo-720", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e17505b304fa269186bbc7d59a46c93639cb1cb8747aa5f945d5670f6a8f4a83"),
		new("prog", "CrApKGerCoo113TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "843683df8935ea8ef18454d6c21f5f4545f2ddfdbf13bb92b215abab60c3f44d"),
		new("prog", "CrApKGerTex8TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "aed197cdb0f366617d3bdd4a42b9b289fa5fdfc524ef72d2ef2d042c83180a4c"),
		new("prog", "CrApKGerTex8TTai-545", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc214092c03ac48bf85c549c21feae4c343bf7f46ba5fa813229e09e1f3abf3b"),
		new("prog", "CrApKHouMet81TBla-430", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4071b6e971f75fbf92dc9243dae6e8ecb5a5e3e1df31bc7018962f4e2f760a4e"),
		new("prog", "CrApKHouSun148TPer-4610", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7615db4512396c6f28e43f32af9707f84eeb6fae2eba522e53dd63f569b0a84"),
		new("prog", "CrApKHouWea73TWea-1510", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cd73f8ce179e6e5fab115448bcf2f1745c7229ea3d63d0954162c6005a7fa6d"),
		new("prog", "CrApKItaPasandTor114TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e12b02b3d697ed6e373863d420de5b136a392222f04f8cfcb9266386170ba516"),
		new("prog", "CrApKMedIndFou68TBoo-3425", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "90ce25069a379527396e8ebf907d57230463eea0d37527042ddac4e9c115c5eb"),
		new("prog", "CrApKPorCoo145TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67d4d55e65325f6e5a12654b7c351842eed9010ccdb215515a0b7b5dca9d933c"),
		new("prog", "CrApKPriProHisComWor2TPai-1315", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "32513359dac521bc4d4c0d8ef18e7fb5579e47592b62cdccd4bee5887a45fcac"),
		new("prog", "CrApKPriProHisComWor2TPot-225", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "11c16054e0212390c8b41a2ec815b31ae8c187f32a6a073a2443dd53f352a2dd"),
		new("prog", "CrApKRenFinIteCra141TLab-815", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d72e2ff84bb4e3c1dcfe6b8038b4170a5b469dbd9ef98b43461b44a82a185ffb"),
		new("prog", "CrApKStoandSau100TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f55e4d7dee437e53172aa0a1ba4dfc1cb6143e3a2b9f7004a6b8ca9bbd8ac91"),
		new("prog", "CrUseKAncGla18TGla-1120", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b37b3f46e65d4bc181f2628e7389600a67421580ca20dbd9f2cb6f22df05e3f"),
		new("prog", "CrUseKAncProandMobAid32TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6214561f19ebddc9e4508cdbb0e3cfc62cd68816ac29d53939bb01c4018b4b85"),
		new("prog", "CrUseKAncTabMak26TPot-215", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "37653e77220b5e27ce86bc923b148b06c44d4e9ab48c2cce76e2fe36026228d8"),
		new("prog", "CrUseKAncToo17TBla-415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "918cad5e327dfd7bf2c86d57ab0978656ccf8157865a6fd4332375956ad25e2f"),
		new("prog", "CrUseKAncToo17TPot-215", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c45980d5cf3e9667df97319376ec05723e7067793b0d62c7ea85925dff4a9a32"),
		new("prog", "CrUseKBinSerBoo149TBoo-3430", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1e743c4ca23cd78652c6424e7c69fcceafa79ddb053ad720af7a6759e21b463"),
		new("prog", "CrUseKCelTex7TTai-520", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8aa514e20b1ea49bdb2c8b0480a3094afd9789a0e134b97f0584e0b982f3cc8"),
		new("prog", "CrUseKEasAsiInf125TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "39dd54c48bb35233772dfd143b23e7b22e05aca8af92a183024149552c4647b8"),
		new("prog", "CrUseKFreCoo122TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9895adaf84849fbd319ea80ce9173e7bbadfafd281b724b749bf5921a0569d12"),
		new("prog", "CrUseKGerTex8TTai-510", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "694c85bc8a01412ad55d56f86a29935a871d57a30ee05122381545bda1054897"),
		new("prog", "CrUseKHelTex4TTai-520", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "186dfa0fa2da945483af6d759ec1671ad1f32d5e32f3ee104fec932e4fe9d640"),
		new("prog", "CrUseKHouSew75TTai-525", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1b85c2659777be7960dd805d7730b66e39cb4f20ec7dcdb3f85be2d22c1e1e5"),
		new("prog", "CrUseKKitPot69TPot-215", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6271bc8abb7d0fb76f414e8a8f963723cd163404bb369e904dd83be2ae8491cd"),
		new("prog", "CrUseKKitSta96TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "812ed58a8013b3ffec06f35ef1548e9014028702c1872ac573f176c2dc84598e"),
		new("prog", "CrUseKMayCoo142TCoo-720", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ea98ccfd1f115b58dfbc025fd934abdb34607d81821788210f924a5c3465c7c"),
		new("prog", "CrUseKMedFooPro94TMil-4010", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b14a969831fd11ab693c3f98a46b36069791c8a478fa1d4d886b4cacc4c787a2"),
		new("prog", "CrUseKMedFooPro94TThr-3910", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc8f254c0a3709643eed9c8db0c0df6424f6599d36e046f7734e708e4e2a8633"),
		new("prog", "CrUseKPriProHisComWor2TBla-430", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9076e62ac7d384e781a55739e833f2abd54b2de25bc9e8340bf97954c047597"),
		new("prog", "CrUseKRagPap133TPap-3315", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3813d9f222fbd28b34c7a57f2d51ede91c8e19e64bb09df4badbe45b5f0211fe"),
		new("prog", "CrWhyKAncAgrPro54TCoo-720", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f5f9ee2439d98bde40a40112c04d1de369fc036698db899fa769c244a4c5084"),
		new("prog", "CrWhyKAncArm20TArm-1920", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e85a8318d9f7ceecb56d73ddcc8aa7d1b52db988db7c55e18685e1810a6a2899"),
		new("prog", "CrWhyKAncCerVes16TPot-220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d794ae4b0e260e79d8ce59de9dd4eb308ac1a4ddfd55fe1216006bfd7b85af80"),
		new("prog", "CrWhyKAncHidandLea52TLea-61", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b5c32d237d359cb4191461d6b5c91870aab4a0d46b240703adaaefe7664b52d"),
		new("prog", "CrWhyKAncHouCra38TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c94649c5760793916a6da70ea9443282c48c71f512ee98fe72e830048de3a55"),
		new("prog", "CrWhyKAncJewCra23TBon-2215", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9cb331889402fed51ddfd6e25f425204f9f0ca4a2cb64d4ce9ccad6ed6e5811"),
	];
}
