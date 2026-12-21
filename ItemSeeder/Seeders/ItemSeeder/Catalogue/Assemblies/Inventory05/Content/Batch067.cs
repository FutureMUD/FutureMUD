// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch067() =>
	[
		new("prog", "CrApKIndOceSpi103TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c4d74f68e4b9b4aaefa71cb80a78efb3f2a9f4b283c82b5ca1c6d3bffabc2a8"),
		new("prog", "CrApKInfSto90TApo-3810", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d5866341c0e87805e1b273a690ac5bf6577d1909458ac8e1cc64f7040f62649"),
		new("prog", "CrApKInkandSea83TScr-3620", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbf71d69ed4d27f9d112deee1919d783d2fb632c33d3ab0790ca7f2d515e5bff"),
		new("prog", "CrApKKitPot69TPot-210", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce5a80f06009ea7c595fb78c7eb564f365c1a95508dba8b7562b3e10a58981d1"),
		new("prog", "CrApKKonCoo123TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e625e747efa10a9ea61c838b68d739bf4488cdb5fbe1d754dd5e614f2b8a3594"),
		new("prog", "CrApKKorCoo117TCoo-720", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b2019b618ce65b566972f64afff77299b2a0d2e6586685630065719ce1b3fe2"),
		new("prog", "CrApKMedFooPro94TBre-4115", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "736048e4607d97106a1ba71929b187bcbcb4a3281d823c4fde17dec1306a0255"),
		new("prog", "CrApKMedResStoCra128TCoo-2710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "647db63caad8505a041340d4ee4f32967999afdaed0f54b5da17e114bd0f4574"),
		new("prog", "CrApKMedResStoCra128TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72c266e397957059deead987961b4e849264cbca8d4fa255027f0160c8288ac6"),
		new("prog", "CrApKMedResStoCra128TFle-2110", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "852d3aad2c1defc21d681388b2125c75b106c3a405bc255224b8d0f6b82a757a"),
		new("prog", "CrApKPriProHisComWor2TGla-1125", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "36f4ef8f49e4a839d34fac94518121fb60429604c0af3657f1c385852cbe435d"),
		new("prog", "CrApKPriProHisComWor2TSme-925", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa50ab56624b9c37c31cd0cca03215e52edd841a9151999c5791cdc4f572989c"),
		new("prog", "CrApKPunTex10TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c941f38c04cc9b42ac44887294b325beae00a1507a0a4811bf09f770035482f9"),
		new("prog", "CrApKRenFinIteCra141TArm-1915", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be685edbfec888d369148d633313537b974812e78411053a82b6ab6a388a9904"),
		new("prog", "CrApKRenandEarModJew140TCar-315", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a90afb5f115aff9f90746c5eea4d7cbd178fbe9e2c347b3797559b48c1cdf786"),
		new("prog", "CrApKRomTex6TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "43c59ba879d521cc99f2731507b228aed56642ff2dd5923a66efe43d7b0c9c8f"),
		new("prog", "CrApKScySarHouCra47TLea-620", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "becddee896054aaf745b0badc0ada6dfd3316ba4204007bb7dcb95a6ba0fe727"),
		new("prog", "CrUseKAnaTex13TTai-515", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9afe7a3117a4ef668dde7c6ac23355c36ea7ef9a4b566ea902e8b3622438d5e"),
		new("prog", "CrUseKAncArm20TArm-1915", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6703813cbfedfc6f87ef523942e41feab74758a7ee28afd0e303788653a958d"),
		new("prog", "CrUseKAncHidandLea52TLea-61", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd9fb40c8d7bc40d20d4b833dcfb3dd63db1058fb01c9052bbbdad00d53ade20"),
		new("prog", "CrUseKAncJewCra23TCar-315", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8bfe89dbef5e11fd7230747cbbac50efd2015c852051a6786c9bebefc6ea0d9e"),
		new("prog", "CrUseKAncJewCra23TGla-1125", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c000e1bb9cb417f28fb0ee1300689b6c0942c2d659261acd32d449ed7ab18afa"),
		new("prog", "CrUseKAncMedTreSup30TMed-2615", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "59fa893052cb035d098ba84cb8f54674b5446b5c03ab228307f253f4fd28faee"),
		new("prog", "CrUseKAncSurIns33TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "99224cde04a8acf20d467fbe09e0e59aa5801a80bd58523d60e48016eefaaa27"),
		new("prog", "CrUseKAncToo17TPot-216", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9072c9aef605c3f52b40ff099aff628124448ca82908544faceec8efa0992539"),
		new("prog", "CrUseKAncWea19TWea-1810", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "07ff6005798b695283c4d1684425f121b4c2982e06f67beb0159ccfbf6e7ae16"),
		new("prog", "CrUseKAncWooandJoi34TCar-320", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e8f795502c60eae7e49ee4f5f90dcc9502c3fd6d1a74008ec34609c55d20776"),
		new("prog", "CrUseKAntFoo55", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8c1936ffb5625b477b163db6fa818814c49f031fa28aaa69327d338fd2eaeac"),
		new("prog", "CrUseKAtlExcCoo118TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f0ca396e12427f9c8ff59d04ed7a2e38df9ff9f6b267b12fdf2707350b76962"),
		new("prog", "CrUseKCelHouCra48TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c0df18bd0404ef749af1b5f259ec1a0c69c72531b4cc2a869ed23af84883285"),
		new("prog", "CrUseKCelHouCra48TScr-2930", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "736c1199070f8f51f391cbb63bf4849b056447d3d7b01d6a7a00b7f9af2e66bd"),
		new("prog", "CrUseKCelTex7TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8d77a38542c0bbe1f846afffc1a02f389b272f17ffae8288fb6e81a83b6b9ae"),
		new("prog", "CrUseKDaiWor98TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa4b6738b52ee7e9a8c7ed543950f99b73cd14498628f39e8ee4acc860b691fb"),
		new("prog", "CrUseKEgyFoo57", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae33561809aa0badec0248d61b2a9e252401d538c87358dc884c4b4be0742a29"),
		new("prog", "CrUseKEtrTex12TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba3742ed45aa3d646767455444eab17b71843da2fd429479978f4cf3a1b12fa8"),
		new("prog", "CrUseKHelTex4TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d56b7397381a0869cc3b1cd68bacbd823dc436e3b4128954da00fbe877499c9"),
		new("prog", "CrUseKItaSwe124TCoo-735", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "804909452f5aaebf90edf2eef56807143d2957555bd9603991c07faafa301404"),
		new("prog", "CrUseKJapCoo110TCoo-720", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "68fe4e32d50d8e748ae24217b866ac94a7f3e193f437272af00e0542a251bf92"),
		new("prog", "CrUseKKusTex9TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd20fc60fb7a159e7dde53d42fc726ff991c0107bef6101c77aa11b392d91daf"),
		new("prog", "CrUseKMedResStoCra128TArm-1910", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b668eb7b0630f75271f737975235042e403752a665ff86839294eb9cd101e95"),
	];
}
