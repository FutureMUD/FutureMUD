// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch068() =>
	[
		new("prog", "CrUseKPerFoo63", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9d01d30878429d7ac31876bd7d07f36ff269572abe5dd6e339e24bccfcfba8e"),
		new("prog", "CrUseKPerHouCra51TSil-2440", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "46cc25dd2ab73def6386fd59c8ab9c7777e11eea01a6aea95b0170c545c888d9"),
		new("prog", "CrUseKPriProHisComWor2TPot-225", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b12f5d8aed012d45ee10f97f9e9b85030f04999aea6227df6ca9a5c21a0200a7"),
		new("prog", "CrUseKPriProHisComWor2TSme-935", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "652b8da018cd1ae27529c3537f2b609226840b987ae65fd26304a744c3fc941f"),
		new("prog", "CrUseKRenFinIteCra141TCar-315", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "186838f2f2c78c6b3b8d03446fd9cae34e7478f792a92561c5f35447d87d7f3f"),
		new("prog", "CrUseKRenFinIteCra141TScr-2915", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b9284c20331945ddb4999834cfef5f2255232a78c9afb6b72abd934807ce7ab"),
		new("prog", "CrUseKScySarTex14TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7fc25195fa6f87eef2aeba2d27f5b1891cbad4e9dbd340ce5e0f602d8e8ccc60"),
		new("prog", "CrUseKStoandSau100TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "36bdb3d7f53b86d7cda827e272a8cfe9e977556abd0f08bc1aa3fd786410deb4"),
		new("prog", "CrUseKVesandRob132TTai-520", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c23e458285191b51548e3762666ea993b7a246990b6a82d487dffc89694bb15"),
		new("prog", "CrWhyKAncJewCra23TGla-1125", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4db3cc9cb5c6d08cc97e54078fd0a68e177569a6940cb0a94ea7e69f3e6aaa0"),
		new("prog", "CrWhyKAncToo17TLea-615", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "279da93d64f0dd870268c3e344047bb7d0293635f23f9d35c95ea3a7b04fcdd1"),
		new("prog", "CrWhyKAncWea19TCar-315", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c01531a483ec6020d9a609a93f2010de2b17e46e59fa22dda5f3620170867be9"),
		new("prog", "CrWhyKAntFoo55", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b02063c2a43f71461a70489b7e94d5ee760b9af73fb305eb06a66a39a82d4228"),
		new("prog", "CrWhyKCapandHoo131TTai-510", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "31f72f90fdfaba386a638b3a5b7db06a201fbb4db89a2da510258a5fd5bcd318"),
		new("prog", "CrWhyKCarSma80TScr-2915", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7165c964595a67ac5cfd6bebc7f9b0e1b36533313e75e021837fa3fc5cb986a3"),
		new("prog", "CrWhyKCarSma80TScr-2920", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "30ed76438118b5f60e4c7e5cfb621f1ff85f67beb2d04342fb19c42dd83a465a"),
		new("prog", "CrWhyKDaiWor98TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "379eb3e149f2f2ae1a7293f288f1cde764eafbc59ce80ebadcb2606f7786d16e"),
		new("prog", "CrWhyKEgyHouCra42TPot-220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5cd2768229cd02e8a23876c6de9577ccb97bdf03d679bce0c88ebc6f6c58b911"),
		new("prog", "CrWhyKEgyTex5TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ceed87885f81eb3471cf24a9c1a75c34a77d7c731c9fd5a9881d8d01ca3d6cc"),
		new("prog", "CrWhyKEtrFoo64", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "14aa351f9057ab2ced797dd0a2922dad6129773619d562a44d0baec20abcc454"),
		new("prog", "CrWhyKEurPreandDri108TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "235ce35cd3c869d123814a1570d3a385b9f3752af2467a03ed7afddd270f551a"),
		new("prog", "CrWhyKGunManCorBlaPow137TPow-4525", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a1e8a96be2a571c52b981594aeec475c78269279ebe2fedaff328a974be0afa"),
		new("prog", "CrWhyKHelHouCra41TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "555242144223221ada924a93f194235d63e15ef1680361d7f175472227454cbc"),
		new("prog", "CrWhyKHouJoi67TCar-315", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac13bc4ad1e63e05df233a7850cb1af0fa0dc7b861c406b42efc97c12ea1d24c"),
		new("prog", "CrWhyKHouJoi67TCar-320", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "13bd3e765927eddd8f92dd9071a5522a5ee54720268ac3d5240bb902ceafc2b9"),
		new("prog", "CrWhyKHouLea70TLea-610", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6dbc73c8c7ba86a34910b9d4b3c46a2c8e23088fbc64ca245885881f50b21f8a"),
		new("prog", "CrWhyKHouSun148TPer-4615", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd57c5a1cd2984501cb837120cac7a3516003f26f5afc8d404d5877a4de2cc5b"),
		new("prog", "CrWhyKItaSwe124TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb07dab36e3d227eb12ec32a38ad8dc542bbc7d1cf6454e7202713e50127af8c"),
		new("prog", "CrWhyKKonCoo123TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f154317c7cf3f6750a6862adfd67037f6ea0f61f240b9b0bb3b82864190cd7a"),
		new("prog", "CrWhyKKusHouCra45TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e3d5f967dde69b8fdb15a3dcc0734dcdd9678b0ed7d542c71e31a2ee697d83e"),
		new("prog", "CrWhyKKusTex9TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6087a649958420b73058b0f13b955ca9863e9e84e1bd8199892ffdf436564b78"),
		new("prog", "CrWhyKMedFooPro94TBut-4210", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23a8f5d3437e12f3064d73ec7d0f0c22a3a7ff9136d618ce16cf554ee9eac41d"),
		new("prog", "CrWhyKMedFooPro94TCar-310", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "02e40b2e5f5ef6f3fbd7d63fc8c85b23422e3b0d87282e41e6214034cfc44756"),
		new("prog", "CrWhyKMedFurandConCra93TCar-310", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a97ee4d470756cc09a8f08fd0b539dcb18db5591f658b93dc85a8c64c1fa0efd"),
		new("prog", "CrWhyKMugCoo144TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "61c2e6e5b89816dba7da0348ebd0b390b08aa0829968b409f319f9015baf4cea"),
		new("prog", "CrWhyKOttCoo112TCoo-735", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7548d6cd540a39907e36e6e53b501d8518c2e3d6f99452b7b77bfcf700d8e3b2"),
		new("prog", "CrWhyKPerTex11TTai-545", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b547fae64b74fdb74150c00ea05d137092b0123ce4bb3d0b6eb219f18fad6d1f"),
		new("prog", "CrWhyKPriProHisComWor2TMas-1025", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bf51eea9e556d16b17b65fd6bb138c0f77178fcc61dbaa46eaea965236e3f81"),
		new("prog", "CrWhyKPriProHisComWor2TPot-215", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5c79bef31289721d662777480a7e7522938ad6568848cf3aa89f6a99a61f40b"),
		new("prog", "CrWhyKPriProHisComWor2TPot-220", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19b8b9c047f8c34ba2cbc5b5c0d5ac141c4d6cb7ebd2e6a421f83a5b97756211"),
	];
}
