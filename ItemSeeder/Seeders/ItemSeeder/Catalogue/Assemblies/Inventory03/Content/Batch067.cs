// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch067() =>
	[
		new("prog", "CrApKMedResStoCra128TMas-1010", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3324d98205baf537745cd13bcb080d7c096d8eb196a4ccc15e19fe6155ca170"),
		new("prog", "CrApKMedResStoCra128TWea-1810", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "182dd2eddf8125611284e1dcfd1335fae45fe061680a0e7d5473dc32809721c1"),
		new("prog", "CrApKMinCoo143TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a5bba1febfce4e08931d08a0d219d54ef1382d8d3c3d78ff4a5b837bfbfbb38"),
		new("prog", "CrApKOttCoo112TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b42288a69744e333cfbab5b87f8578d6df757d1f190f178531082d1a705d4ed3"),
		new("prog", "CrApKPriProHisComWor2TPot-220", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8922d704aaab045277ee5c35319cb20322c3db3368e508cd1a1a4a3f25036c2"),
		new("prog", "CrApKRenFinIteCra141TLab-810", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e29a7f5774f3c259b5ea69ec090040d1fe682f5c01c9b8e182896e212ef0a40"),
		new("prog", "CrApKRenFinIteCra141TLea-615", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "017d98862451f118d77bb160aef7aa50207d087444a8dbe203dc9384418a6424"),
		new("prog", "CrApKRenandEarModLoc139TBla-415", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ef629f646aab267d33de68bd5530fc70d097ae59bab695091896e3e4330d084"),
		new("prog", "CrApKRomHouCra50TPot-220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4faf0516e2a5c4e93013d6522f6a65599d8832020a49bb9de160063d9697f214"),
		new("prog", "CrApKScySarHouCra47TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "04103c1ac5d14a429fb30343ea02ec26a311f6f0473de2a20fffecbfa46e254f"),
		new("prog", "CrApKScySarHouCra47TSil-2440", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "954df0a2121a11aff748d57d9fd2384dc21d2c571aa3950ba67f28d71ac0b6e4"),
		new("prog", "CrApTMas-105", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "12438aff2a7d4ea03bab03ddf4680da1192957cf40474a8c93b7eb44504a996d"),
		new("prog", "CrUseKAnaFoo65", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b29070fdec2f95b0e9e1361ee98c38f70c049d9798e3efbf4833b2d2b70293da"),
		new("prog", "CrUseKAncApi53TFar-1415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1fe272795460f1aa031d040d286392e40e2aa592d4a20947f1164db474a7d63"),
		new("prog", "CrUseKAncArm20TLea-615", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6aa3b54c4e68e29fc80bc47deb1fb7f28e9856ac58698cc49e01b1b30328b91"),
		new("prog", "CrUseKAncJewCra23TBla-420", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "164ed331ce8c83abadfecfd3a2c5f8afc9bbbbd7fcb27b1deff952399c4e2382"),
		new("prog", "CrUseKAncJewCra23TBon-2215", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a609f3e05adef198fba6de49b1094c33bc2a51893c9bc6c05009dc1f1794788f"),
		new("prog", "CrUseKAncLeaCon37TLea-620", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "51485420728e480b1e6c2cad515932b02b320f2aab57c3efad7e0ab9f6d92e2b"),
		new("prog", "CrUseKAncStoBonandHorCar40TScr-2915", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "679539c55730e5eaf373cdf01f763ba198314c93fac0cb52477ae89af720045c"),
		new("prog", "CrUseKAncToo17TGla-1115", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8bb6c9d778ff2e02f7d85fa559b66f1400b328ca81a423395616325b32dd85ef"),
		new("prog", "CrUseKAncToo17TScr-2916", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "13a1433f15b8184de1252770614c17a91190cdede639699d8af4186058c0c48e"),
		new("prog", "CrUseKAncWea19TRop-2015", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3efe4a00483456085aa23afa715b1a3fe48c7bcae07bdcc758aed4e28697cce"),
		new("prog", "CrUseKBinSerBoo149TBoo-3435", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2755dc9c1454d2f5520e4ea8be1fffbfa99c3e817006e5c6de7e00363ffa6bf2"),
		new("prog", "CrUseKBinSerBoo149TBoo-3440", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "433958915a56390f9fedc176c07d54f0cf910169189294ae05ec3b8f9696f979"),
		new("prog", "CrUseKCanandWic74TCan-2825", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e79106f325a65a4125d2bb8d1d4eba093cd765a54ba7292c8abbe2cdb8e6157"),
		new("prog", "CrUseKCelTex7TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "821e99ec8f135ba4bf30988b1987d4a65371ef27f5b6101ab77f8d162af7484e"),
		new("prog", "CrUseKEurPreandDri108TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23f8d78917279146469395bc225944ab70f0d3080d098377fd93337a19b8efcf"),
		new("prog", "CrUseKGerTex8TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a458c8e68df6cfe98d5607951f0ddfbacf5b1431a7e374d374cedd1d6790587"),
		new("prog", "CrUseKGunManCorBlaPow137TPow-4525", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5fe811f433c70cac503501828838544c9a7076328e45212b6d782fa916be94cc"),
		new("prog", "CrUseKHarPre99TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a14668abc0208805d62a06b8d7a65bc530c5ea75175a17aa8841f6bc7fbe35e"),
		new("prog", "CrUseKHelTex4TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0a983ea38fcfe40de9869b8b825c484401db67f603104c6cd8ca54990ad9079"),
		new("prog", "CrUseKHisWorFou1TTai-515", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60e194b2db7bcaf56e20dbae582e3f80051ad360592bb65aad9c95c2dfaf1601"),
		new("prog", "CrUseKHouSew75TTai-520", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b58689afc7cb9d631cbd0e9c1f84ede67d5581a2adb6118e911b17cfd097d7c"),
		new("prog", "CrUseKHouSto87TMas-1030", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3735ec15e3f5894d44d8d40e296cf9bf269e735d6cbff34bd8ab3a8574eed320"),
		new("prog", "CrUseKIbeCoo120TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7566c947536478189e43e706f0253fd6a10779b46f860d083af15a9c9e5f40f0"),
		new("prog", "CrUseKItaKit119TCoo-710", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43b8a188f63690a586773cfa3c566e1aa5197d7d303d0f4df7d6b5b0d8d133c1"),
		new("prog", "CrUseKKitInf101TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a959ccd300efd7e0ac068f2ff0da388123e18a772945d138f0cd01ebc703c66"),
		new("prog", "CrUseKKitPot69TPot-210", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3886c50098ed95f2e9039335a0807b24e5d9e0b2a412f3e17c55abf8b793f3f"),
		new("prog", "CrUseKKonCoo123TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4549766eaeed2547014eb846fea506422f6295f7f8809ff6aaf1dc40e8093a7"),
		new("prog", "CrUseKMedFooPro94TBre-4115", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "20bbc2a6e8850dce3cde291871e5bb040b9cfda99b1bd3cb8cfb6a5ec972ba1f"),
	];
}
