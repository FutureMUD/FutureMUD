// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch068() =>
	[
		new("prog", "CrUseKAncToo17TTai-512", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "31681bb3a7950b35f29eda44760e859c635c8e95dc80a768e1d387faff2661a8"),
		new("prog", "CrUseKDre130TTai-520", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2937899aec4d2c6348f21bb607a444329924b293d6ba98b253654ce3d55e774"),
		new("prog", "CrUseKEtrTex12TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "101bb4e1c9730096cbbb7fcf2ba4aa1ea06705434f774c991c0bc7617f360dd4"),
		new("prog", "CrUseKGerCoo113TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "293a1e155eafc585dea0e4bfe24fa59fa57a691fa749a210a76332838166aa63"),
		new("prog", "CrUseKHouLea70TLea-610", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d402b2ec90eb4c0049c7387c1648ed94680ba5253bb969f118132a380275778"),
		new("prog", "CrUseKHouMet81TBla-435", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6541e0a07f63720c555bbef5e7e5785d757724342f26f710ca1f1009794ed3a"),
		new("prog", "CrUseKHouSun148TPer-4615", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bcf3e3ad5eeacf48dfc49eda80412d0bd1406dfe801b1129b6192852c8a84740"),
		new("prog", "CrUseKInfSto90TApo-3830", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b460c5e349da9b0a646f27cd8af9c0acf1f29fcf9c9c521aeaeba3e355ad69a0"),
		new("prog", "CrUseKKorCoo117TCoo-735", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29223b7da29d79140e4f00b1881d727b5ece7b6334299ca7729d41a41df5ed7a"),
		new("prog", "CrUseKMedFooPro94TBut-4210", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be500da4505781a1240e439c2f6c4c91f2fe968cc49bd8c318d6e5ad437e8f2f"),
		new("prog", "CrUseKMedIndFou68TCar-320", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "feb664f835374064b18398ec64fd87d6dea1ef70e1deef8db25fa726b0d5fc3a"),
		new("prog", "CrUseKMedIndFou68TSme-910", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "89f91591bf89de404697e93f5f40dc72a8223b9cabf077902ad019d7356cb63b"),
		new("prog", "CrUseKMedJewandDevCra92TGol-3510", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0386d88d4cb9695c4d6af393bb84ab9483049761b0d66fedf060ecc5f4ff2963"),
		new("prog", "CrUseKPerCoo146TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4681255fd5a3a883a24c5294c759fe3a96cb1a03b3884b5e3a93030fc008d0f"),
		new("prog", "CrUseKPerTex11TTai-545", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbd2712ae3584fa66f33ae72bc52d023635791f6ff2747c6c85ea6c6e8695128"),
		new("prog", "CrUseKPriProHisComWor2TSur-1215", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "672f6bb0a0d86ad3f3ca451a162e567bc532ecdee28acf9e5666e2d9edc2ff89"),
		new("prog", "CrUseKRenandEarModLoc139TBla-415", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "db20016c7efcecdc732e7efe42c43cdfdb1a056a4848415c95f2be6f66d222e5"),
		new("prog", "CrUseKRomHouCra50TPot-220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b309ef8febc7a9eb585af0979a455acb9d735216b4d203285200cef1e63dfa6e"),
		new("prog", "CrUseKScySarHouCra47TSil-2440", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "128beb2fbaa707eaa44cb90de44f13e4d76da67715758a5dd84b45089d26b4d5"),
		new("prog", "CrWhyKAncComCloCra22TBas-2310", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "75ac00a828c781f7da9db6280981bf980177c66fc47bc923db4ffdb8daabb663"),
		new("prog", "CrWhyKAncHidandLea52TLea-640", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "648b4abee321530b49b711ad696dac9dbef33e43b862111223361b43b823e7d3"),
		new("prog", "CrWhyKAncHouCra38TSil-2415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9312e0055dae73cd26bd2a50ac94a8244796ef22d64ff019334cc605eb92be0f"),
		new("prog", "CrWhyKAncJewCra23TGem-2515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e6afe10e8276afbfae9f1563c736369b08c71fac20c15b7ae397003cf750082"),
		new("prog", "CrWhyKAncMedTreSup30TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc8647449f0a34548129c89beb97323a2fe50707a1aba599921ecdf39b4e5117"),
		new("prog", "CrWhyKAncScrImp28TCar-315", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "31aacc0631f8e25f509094690c701835a093ba94a2813475c09c8510064f93ef"),
		new("prog", "CrWhyKAncScrImp28TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "aac9aec27535a69de6a5171b391cda28371e78fea3b4cbd3422165782c9b7e0d"),
		new("prog", "CrWhyKAtlExcCoo118TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "905b1c2aaec297c29e29195861e7d5f2bf25030c126827bf9b163c5f5e864acc"),
		new("prog", "CrWhyKBinSerBoo149TBoo-3430", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54c273acaa778badcd588078b0dd082b080817d27d5bea479960a6d521d54058"),
		new("prog", "CrWhyKCelFoo59", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5d7ea7709b2f917762e63d6340c8595c99956fbc0b6527ab385768c45ce5478"),
		new("prog", "CrWhyKCelTex7TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3423f0f412752ff85fa892e54ae5563c1ab989ad5240f89eb7df0d73d0f4912"),
		new("prog", "CrWhyKCelTex7TTai-520", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8fa9dfe76a79e81b497b4f306fd03a6498c5eab77985be930a7c908292adf22"),
		new("prog", "CrWhyKDevBea150TGem-2520", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de80b3c41c55e5b5c72a1a2acc5a7c4b529723b257bbf755b83ac25f8efe2942"),
		new("prog", "CrWhyKEtrHouCra44TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "24a17ef7cc9914a616f6c7d2bbfaa553ccacad99b437cb648866981c1acde7b2"),
		new("prog", "CrWhyKEtrTex12TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f7a94d177c78ea2f78070adf767a487360e9f0fbfc610ac638f3a3c848c2214"),
		new("prog", "CrWhyKHelTex4TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0657ad0d417a9ac8db94348a5be4d494276e3507a8bbdd544966d2550bb6f47"),
		new("prog", "CrWhyKHelTex4TTai-520", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9bbe99f260fb0d98f67bde6965b17587ae59991c634746affc7d4f09d8bfcc70"),
		new("prog", "CrWhyKHouMet81TBla-430", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2042588d7aad31a11065f4f74c4e35a6076a82f8c1c5cc57a84a4b44f5be244"),
		new("prog", "CrWhyKHouWea73TWea-1530", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "685ebf8c20160d2d8ec58efd2545d65762dc7de572845530133a6dbc7d0b3241"),
		new("prog", "CrWhyKInfSto90TApo-3815", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b8310e9cc80e6fff14940cd8955dfaf761ec664af0d7d027e58a35ccb19831c"),
		new("prog", "CrWhyKKorCoo117TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b348d7c53ed24536af4e27dabd79502ffaeb4afb4b0eee6d3cd32f907efc65fb"),
	];
}
