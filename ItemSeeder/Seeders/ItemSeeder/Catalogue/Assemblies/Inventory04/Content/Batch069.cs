// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("prog", "CrApKAncJewCra23TGem-2515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "200ec2364f37baee2b7884227c8ed7a7fd16e5b7c924feef7df233accc732f0f"),
		new("prog", "CrApKAncJewCra23TSil-2435", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "20a2fe3371973a1e647d66350052310a15956b489fb7b845f03cfced8b06336e"),
		new("prog", "CrApKAncMedTreSup30TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f0ce603c3f7dc1a95f34ea975248cd9786fe8301977ccc0377e818f83fb373b"),
		new("prog", "CrApKAncPapMak24TBas-2320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "87c834afbf2e5ade1a8f7e2357859548f654b31b36c5e0c31a7d95fb75d2afea"),
		new("prog", "CrApKAncProandMobAid32TCar-325", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "27e2dd990510baca8653479eb119a6f85343798eed01a42031afffe35b9a8c30"),
		new("prog", "CrApKAncStoBonandHorCar40TMas-1015", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "911cbec94d80e44ffe5f73070e907617adf53a1425b303212c6b3c38973856d1"),
		new("prog", "CrApKAncTexPro3TWea-1510", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f162a03797cd7bcdb9a3024a6455869d120537d8d800e149d9643c2c9133c16d"),
		new("prog", "CrApKAncToo17TLea-614", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "38b4a5d5612f3e12fa275e837fb373e448fc5d108c6bf921ab89be230342958a"),
		new("prog", "CrApKAncToo17TMas-1016", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e12ccf694ea10d9456cf0d489830b87b09c5acd3f05b496063f5a178c723a98"),
		new("prog", "CrApKAncWea19TWea-1820", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9b172372a93aa704c98648a69a12c2892217a5d88860f941524dde0c217eaeb"),
		new("prog", "CrApKAtlExcCoo118TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e555a9ee82de092da72f49db54851c58262f3f348c1ee8188aeccefbdc5e527f"),
		new("prog", "CrApKCapandHoo131TTai-520", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "964f65eb9f28d0ff4bbc8d26af878deae749e51072a0cb0b4500c8dde1bb255b"),
		new("prog", "CrApKCarSma80TScr-2930", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43a7341237b628c9d975f05b2fe0d230e87a0ee9b2415b1a0e21cb6bdf0b297b"),
		new("prog", "CrApKEccSil151TSil-2430", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f41b74a469968af43b145db74a37decabbbe25e31e8e3124f6b70ba7db35749"),
		new("prog", "CrApKFinMet82TSil-2420", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "023715111cab6a58d85f4fb918a32c2954a2945c189de1c70e8a97138f60975b"),
		new("prog", "CrApKGerHouCra49TCar-325", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab0a8e1028daa1e21b4b59c36c8406f4639261fdba6ab715ce7ccffaa6b0ba24"),
		new("prog", "CrApKGerHouCra49TScr-2930", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "aeff9e765ca871c58c5b17a3008f3f0dbc08a6e78de4a9f453da643c0dde6180"),
		new("prog", "CrApKHelTex4TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bd9b420010f2cad95b6b68ccbd6f061c09e33be62a8326c10a68a468f9e5ed6"),
		new("prog", "CrApKHelTex4TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc51622fab03b2aef3684159eb08ce5637f802ee718ddfceeb28931a9ae8e147"),
		new("prog", "CrApKHisWorFou1TLea-615", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a29e49cfd4d7249008868a22c614cdfc34a2da91e96f03a0155a45ba695905f4"),
		new("prog", "CrApKHouJoi67TCar-325", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f79817d77b27c362f339951a515af88c78f6b453e628cbc502d676cd707573d"),
		new("prog", "CrApKHouLea70TLea-615", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6424fdd7b48980abc0912c82984733ea0577eef45d5f26f5bef09bf1c378904"),
		new("prog", "CrApKHouSew75TTai-530", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "098c3ef8676e0fb1bd7842b4fee9b3df4d3e25e8017d7c31a92e9ef5f54e5967"),
		new("prog", "CrApKHouSto87TMas-1020", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aaa8f2644f578e08a2f69f0e94bbc9351d8da081dc8027ad4a6f5900a432fa0c"),
		new("prog", "CrApKKusFoo61", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ea58de353afb05d4b3118d445ea90ce082eb40dff4ec45fb002e91a334b87af"),
		new("prog", "CrApKMedEquCra76TWea-1810", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a536b08d4f94ac1a5a9c60ec0c5d870fbb3876f7fdc7d2427eb1bd28521d98a"),
		new("prog", "CrApKMedFooPro94TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bebe3dfc0dca3429be63e5d84a467c5780f5f5978b60a65da74ee9ad1a365770"),
		new("prog", "CrApKPerTex11TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d03f1158c11b0b28861aaef3d438781cadf40abcd72ea1bae8459ecc376ab6c"),
		new("prog", "CrApKPerTex11TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3bbd95ca103943872df8a6b60ee5aa70192be94915bd480faa8e83381372665d"),
		new("prog", "CrApKPunTex10TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6535f4d8ddb0bd3554ed81db3b82d02d7141f365b26ad1e8cb02d595f5efc559"),
		new("prog", "CrApKRenandEarModJew140TSil-2415", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "773aab8b29c0ceb6eceba7498912a26a482ba71a866dc6404fe2f528b29207ac"),
		new("prog", "CrApKVesandRob132TTai-520", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ee19543c900a3b04b8fe7c41dedba90634016db12fc79f025fb930c94a93164"),
		new("prog", "CrUseKAnaTex13TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec0a6eec95f175155bcfdc0f93f956e3fe8db2fe95839f0189e0aa388b852bfa"),
		new("prog", "CrUseKAnaTex13TTai-545", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae08a2d1363ff26f536636e0a9c5096bc41f4d935aaf13ecc920c97ac83f6fbf"),
		new("prog", "CrUseKAncAgrPro54TDye-1710", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8bf1abbdc2d63d57d626d452fd4ba6ffedcf831ed978997b49ed33e8d817992"),
		new("prog", "CrUseKAncApi53TCar-315", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d805ce70c20281e320f40d04400f1e9e13842e4f2917617601127e5f423c3cb9"),
		new("prog", "CrUseKAncArm20TArm-1930", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "65db20b263113086e798867360bc2f89e0187aa478269802cd3633bcd09be6d2"),
		new("prog", "CrUseKAncComCloCra22TBas-2310", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cefdf950b012241f49233fd197c5d930473ddec28ac28e29e251833b3001739"),
		new("prog", "CrUseKAncComCloCra22TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a36bd259eab053e6eb68ba0111b408fa56ddb10e3e2203d3d9427b32795863a"),
		new("prog", "CrUseKAncHerRem31TMed-2620", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc9f8127c25a91fcc8a3d9a519f0b4c4180a2f975f88cc0de0a83dc2a7b85293"),
	];
}
