// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch068() =>
	[
		new("prog", "CrUseKMedResStoCra128TArm-1910", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b668eb7b0630f75271f737975235042e403752a665ff86839294eb9cd101e95"),
		new("prog", "CrUseKMedResStoCra128TGla-1110", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b75ea88157a36d2b9e7f0c7d60fd4e1bbe40392efc7df193025b5f2a86f883c0"),
		new("prog", "CrUseKMedResStoCra128TWea-1810", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "716459ca284f9937e200fa800b353962f93436e33cf1d1db0594f4abd8186606"),
		new("prog", "CrUseKMinCoo143TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c45204e2ef98c10b70c95147d283962dfac9c0f74db145b133dbf2ab0feb0b8"),
		new("prog", "CrUseKRenFinIteCra141TCoo-2715", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37b493ee2128121a60665bdb7f0084409879d4b39a418f3cb86f3b4f7b7dddf5"),
		new("prog", "CrUseKRomTex6TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd1c88f5165871849aa152e657dcaf2a9317ea112cc416be4f5a9abfc0f4d1e9"),
		new("prog", "CrUseKScySarHouCra47TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e040f56b7e3bbef89bec073c2615f787629e8b8425b653a7701bb8d3485a0e4"),
		new("prog", "CrWhyKAncApi53TBas-2315", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e84399601a247697b2985aa5253df90c75af30f4a1a9fb704522f3a40a639d04"),
		new("prog", "CrWhyKAncApi53TBla-420", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "50df88a0d9241c101869be740e81c6ebdf1d500241a4dd6d2c6bf8d9511a0bd0"),
		new("prog", "CrWhyKAncArm20TArm-1930", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "365bfce65d625363a7328a618b6882ee24f8369c847660c291318eeb7fe8dbb4"),
		new("prog", "CrWhyKAncArm20TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a823c213aa7948bad9e98e992c2bba065fb5773add0156c2187f0d1a862db9a"),
		new("prog", "CrWhyKAncEquCra21TBla-415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f087f973407075e8b9ba32fe2a87904d96f57f670959d9027e975e839c3d4ded"),
		new("prog", "CrWhyKAncGla18TGla-1115", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6b94b246bb39653a6d807fb3c368ce66565ae4d8c91b6d982f8bfdf76d5be19"),
		new("prog", "CrWhyKAncHidandLea52TLea-635", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a671a767b08aed9709aaae0840f418ff2ea600e0877b86a8bf42aced7dcd803f"),
		new("prog", "CrWhyKAncHouCra38TDye-1715", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b789c5357bbfd0af6f167faa31506e88a8d9969b3f1bf9276c2a36492368b195"),
		new("prog", "CrWhyKAncLigandHea15TSur-125", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fefba955f20036a9d2b2bc895a8f3095bb2142ebfd013fb33b625ae4f65d8a95"),
		new("prog", "CrWhyKAncPapMak24TBas-2315", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "deb16be841bf3732ec586acfa8a7b33f4d76e15c643ff58c81402ae496d9f7ba"),
		new("prog", "CrWhyKAncProandMobAid32TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7503b8c0659edbe044af7205260b3cee714c098a1b8511d0faeeaba8900efa11"),
		new("prog", "CrWhyKAncScrandCodBin29TLea-620", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9567f3c7a76dadfa18ab4bac5ea038f2682abf4e28433c9139d5d937edf4e371"),
		new("prog", "CrWhyKAncTabMak26TPot-220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c01da862be0516d47ef6072795594f23d5ad606f4b748722c124111245b8ce11"),
		new("prog", "CrWhyKBreandPas97TBak-4320", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "16059a85d00fc1da814445ae9a660bcf3a724b9bb5b0834ada069dfd3bb57762"),
		new("prog", "CrWhyKCleSup77TScr-3620", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd06cf2c7c641f204a1b0e5258570be3350b56439d8624eb2a941d9f94f00473"),
		new("prog", "CrWhyKDre130TTai-510", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54e4f80c62af5698c96b102da699efa11d412aaaf0518d30fa565b16d7b450d3"),
		new("prog", "CrWhyKFreCoo122TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1209b4fd3aaa9afa368ec620563cf6d2f7cfa8d5e2bd5c69fbb64fe89333adf4"),
		new("prog", "CrWhyKGerTex8TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5179eea47e6900dd0713dec03812422cc83074450f56d99456cdd664f93a1d2"),
		new("prog", "CrWhyKHouSew75TTai-530", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4c0dc44c41d546d516984acbbfc31b084603819802738266eefb98b026264c7"),
		new("prog", "CrWhyKIbeCoo120TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41391943df39949b04b9dd97f3cea6e9beb3232236983012486a80e7c102c38e"),
		new("prog", "CrWhyKKusFoo61", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f70f4e9f0f16731a883806489154fd8efaadfd87dd6200058d4b7265d71e7cf"),
		new("prog", "CrWhyKMedIndFou68TBla-410", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d14b3c3dbbe7d9ff146f708b65406528d3bac27febde69b66b2515eceda6c74"),
		new("prog", "CrWhyKMedResStoCra128TLac-3010", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "74d1f82f0dfd86c494eecdf4ff41183e0494eef2023d2deb42338fb3b24f12fa"),
		new("prog", "CrWhyKOrcandVin102TBre-4120", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "451cbc0a5fcb74beed55398ec09c756a34482a97cbad624f4e29fd89396d6b00"),
		new("prog", "CrWhyKPerHouCra51TSil-2440", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed373902349109f1da5d7814beca51685d4b7182521f7e99abad094ca76fd31f"),
		new("prog", "CrWhyKPunHouCra46TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1303650153d836bd0ebee085a188c09f371888a4e41cea1f109b5b2e29bf8b3e"),
		new("prog", "CrWhyKPunTex10TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b55499774852239ba459c52edd2e942fdf2b3ce56c5073577fa37fa222695e5"),
		new("prog", "CrWhyKRenFinIteCra141TApo-3815", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "75151a35bd5fd11fe039d4013a023cc53998cda02d6cc205771c8f0f369a3a82"),
		new("prog", "CrWhyKRenFinIteCra141TBla-415", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d3cc11a308bafbe5c604cdad5bb96ffd33eeed1ffb8893cef13f1b4b93eb127"),
		new("prog", "CrWhyKRenFinIteCra141TPap-3315", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1181eb774708dfd7308bb262ea8ddb994ea07ea92932f5045b55ccb6f55c862"),
		new("prog", "CrWhyKRusandWilWor89TBas-2320", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18ca59a87bc1bdcc52d6f37f91f1d4a0482cd555d290ea00d7269fda6fcd5391"),
		new("prog", "CrWhyKScySarTex14TTai-545", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d75d1d74387b4ec5f9b9c33c62906107c2927317a05020b407c4a211dbcc733"),
		new("prog", "CrWhyKShoandPat129TLea-630", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "11f3aedd44f366471e83c82b1b29c3df8fbba6760ecbbff4f0886c8946f9883e"),
	];
}
