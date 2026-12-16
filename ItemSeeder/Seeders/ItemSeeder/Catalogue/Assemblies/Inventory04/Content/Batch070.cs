// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("prog", "CrUseKAncHidandLea52TLea-620", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c01775b9fcb2a374b2f7b740d85441a040057104235f5b73cffcbadb52ab07bc"),
		new("prog", "CrUseKAncHouCra38TGla-1115", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "877de50a7450b5e83a0be07bfbd6e0a5b2a4c31582cc2732f941417275dee040"),
		new("prog", "CrUseKAncHouCra38TMas-1015", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7433bf51d636cd452a50d6172c15d45710c1f3b0f94a658fbc0a71467ad807ba"),
		new("prog", "CrUseKAncJewCra23TSil-2415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba00c8ed4add9dd18f658737076815b576ee96043c7dd84e2039cc81e87c3d71"),
		new("prog", "CrUseKAncLigandHea15TCan-2815", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5fdeb6a44899dc88d7518ea4195d4143bfb86629f585134514d1f1b76e0e907"),
		new("prog", "CrUseKAncMedTreSup30TTai-520", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dea64c1ef4089e60167b6ea56d95e439ba802f664d7092ecbab889a21d3e976"),
		new("prog", "CrUseKAncScrImp28TBon-2215", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a75ff2e92dacefa62160757626aae1bdcecdaa4481398b7f7354e4213997a315"),
		new("prog", "CrUseKAncScrImp28TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c5edb47c4bd80f036545fcade82030f5c31f3b775abfecba3ad4d8d76e9cb68"),
		new("prog", "CrUseKAncTexPro3TTai-510", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e1a0e074d90aa3c4a6a75f2304f35ddb9d7aa027a96c439a84d1733f484868b"),
		new("prog", "CrUseKAncWea19TFle-2115", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9a321f096d3c9f3cffc9caf2935db153fac416a72e32cb5a15fa56dc96988dd"),
		new("prog", "CrUseKCelHouCra48TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "249e0111ef625e8dff1285a9097dd8af8bc1266b4ba78c7dd09282d25f109c41"),
		new("prog", "CrUseKCleSup77TScr-3620", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed46fa2d9ed8bedcc2b97a4059e4eac57f725d918be6bd77cc32aabc26c74b81"),
		new("prog", "CrUseKCorandBin86TRop-2015", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b75329f080834054cc4533ecdfdd29c59ef3d425e0622c149751c4563e056770"),
		new("prog", "CrUseKEgyHouCra42TGla-1135", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2603ff14f527688fe5619a4f38a5e9355f6385b16a8a4286a74d376ff536440"),
		new("prog", "CrUseKHelFoo56", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a3d83d6a6b7a20ead2feec60e6744427098e9ce4b0239e66f1f60a62e16095b"),
		new("prog", "CrUseKHouMet81TBla-425", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "165bc9339f8c5ed9f3400a3ee8598e2e15a06a0de4982fb7041a6d47528c1273"),
		new("prog", "CrUseKHouWea73TWea-1530", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "551a9115dd8134e7787278e88625a43c5ad6de669e3eb5aa907daf7bb671401d"),
		new("prog", "CrUseKInfSto90TApo-3815", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cef91aa2c6eeadcce660a60cb5b66308f2dc2de28f8ed8db3e9d31e9adfd25cf"),
		new("prog", "CrUseKItaSwe124TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "31321643aaa9ad938f964dc2b3f82116af8fca680ae831b89b8deaba54260846"),
		new("prog", "CrUseKMedIndFou68TBla-410", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e08d240f5cd041576c8740d31b43187f59f62f6c7cddd3e5f843023944e22f2"),
		new("prog", "CrUseKMedIndFou68TPot-210", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1311f3b6baa872634481cc5441f8ebd2cba36e8a45ec2afccefe210653042f4"),
		new("prog", "CrUseKMedMedandApoCra91TApo-3810", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e04d2efcf4e3ca2e229206836390ef4bcef754da706314584d43af6464826a6"),
		new("prog", "CrUseKOrcandVin102TBre-4120", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5e971e939e122504245fff79d40e18a069d0e09e26e5ce53baa4f403fbe76af"),
		new("prog", "CrUseKPerTex11TTai-520", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd5725ec651041ad7c52461ec0a21a67071db040d2b3d8bf255fdd676460ebec"),
		new("prog", "CrUseKPriProHisComWor2TMas-1020", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2b57d00607a8a203c5b16bcbfb10750425f65ffedb4f7863edcc067c550b46e"),
		new("prog", "CrUseKPunHouCra46TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f6a3bdb928fe6c27d9b11be5075da751f52d01c53333dc901fba684feda8dfb"),
		new("prog", "CrUseKRenandEarModJew140TGla-1115", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c74326354b962038038d51573d3f6b91832caa3296a1fa3457a6c17da25f582"),
		new("prog", "CrUseKRomTex6TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f4836296702dc291d42999be5686f4688c8b414efebde46a26079c4c5b910ae"),
		new("prog", "CrUseKRusandWilWor89TBas-2320", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b7b520505981403006499b613608f9043c8809013b7218c763fa7c569a23fd3"),
		new("prog", "CrUseKScySarHouCra47TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "118d3cda5992f95688d6a259d79c4d7c8caf49f7872fc97ef021c6a46657362c"),
		new("prog", "CrWhyKAnaFoo65", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d18697fdd8bc648bc5231c82399d402912c9a5701e4e59528a748169d4159af4"),
		new("prog", "CrWhyKAnaHouCra43TPot-220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c58c5105c6ce560f26470d87bbc3eea764d6c89ceb7d538da415161c9ff6bb9"),
		new("prog", "CrWhyKAncAgrPro54TDye-1720", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "89b06ebfc1bc2ca0209cc8e70248660d45c4fceba3d8bb8c4a336c9031d540ac"),
		new("prog", "CrWhyKAncHidandLea52TLea-610", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "85b7f86e17b84223cd1c4fcfdc7086441ed3d73098d0bcaaf9cf0fc77d8baac0"),
		new("prog", "CrWhyKAncMetVes39TSil-2415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c601a4d138534135fdb50018d9abf7e82b6f2072f3bc47038706536fe423e204"),
		new("prog", "CrWhyKAncProandMobAid32TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "efead385c78949c1fffb4afc1e5c55ceff18e18d46efcca0cb169eb7f6d6b20d"),
		new("prog", "CrWhyKAncSurIns33TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "01da520cda751b8f76aa60f5cb1f80a80341d05e9bc930178ab623b929781604"),
		new("prog", "CrWhyKAncToo17TCar-316", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "90de26e6ecb6fb0bb8094e2c06d56f813e10e12fe63360b770000e75e39f9400"),
		new("prog", "CrWhyKAncToo17TPot-225", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4166aa39f853c1d24f1d383dd6fb4538ab13c015783b9451882a5ea341e0479"),
		new("prog", "CrWhyKAndCoo109TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "755a7a3cc83879adf189c941dcf0dd037be2d4f26b6ee316fede2f4b5bbe29b8"),
	];
}
