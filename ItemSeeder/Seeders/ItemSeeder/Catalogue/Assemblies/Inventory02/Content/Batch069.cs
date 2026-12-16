// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("prog", "CrUseKShoandPat129TLea-630", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "417abf93a678ab617a51303330ea0ff743bb74a6eb93ac4408b74a6e13f63535"),
		new("prog", "CrUseKTabBre136TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eebbc06e45c91dbedc94ad0c4472bbdbe2839dec0558bd0acabba2e12f203d63"),
		new("prog", "CrWhyKAncCoo35TBla-415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "73431ba08e68e83bfe922c75d31a238711b957657a91c54f68386c4bc33c3eed"),
		new("prog", "CrWhyKAncHidandLea52TLea-645", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "42ba9a8844d07353a03fcf57fd182da523265f8cbd056bc0fe813ba94cc6c836"),
		new("prog", "CrWhyKAncInkandPigMak27TPot-215", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "02b55f5158246959ede56d29746dc4583706b66b162c0ffbeb44e644de5ac213"),
		new("prog", "CrWhyKAncJewCra23TGem-2525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e48c7818622eebe4b51b12bb67497933f82fa039c3610b3f73e3970aa4126129"),
		new("prog", "CrWhyKAncTexPro3TFar-141", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "05ce36778cb6fcbd962643ce26778cc595a4c6f93b32cb5bccf51cce23b2df55"),
		new("prog", "CrWhyKAncToo17TPot-216", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "763cfb8a70d34fdb0693e38fa431737f3cae88fd59b4b2986938c361c405d970"),
		new("prog", "CrWhyKAncToo17TTai-512", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "28c6984fff40381d0b1d2649f058f67555963679d69fcb5bbe065855b745f646"),
		new("prog", "CrWhyKAtlExcCoo118TCoo-720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c210a73ca1c33e79edd07d7cc0bce933fd8c36ce2da4f8ec2370ceffe013f9e"),
		new("prog", "CrWhyKBinSerBoo149TBoo-3435", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecbb70a1ba88cdfb3959ae4104901a69c51df787416966b7cbf692276bfeb934"),
		new("prog", "CrWhyKCelTex7TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c744a26354da95a95d61d066ed2bcdc212d2384bd298bde2886e9a87bf29b6e"),
		new("prog", "CrWhyKEccSil151TSil-2440", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "785b0a98a9c127ec314782d070d31206e3f967dc1205b9ca48e5c55477c46a17"),
		new("prog", "CrWhyKEtrTex12TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "987f6ebb4051f36888280e500a721badab638d1790039fe97fe171aff437255c"),
		new("prog", "CrWhyKGerCoo113TCoo-735", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "82c22b1e494157f4a137b562d0939242190432330475483598e66ccb83fc0eb6"),
		new("prog", "CrWhyKHelTex4TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1de16257b5b11f469703c7d366c8449028f8ca5a5a77b02a1074d4bc5fcf5c26"),
		new("prog", "CrWhyKHouMet81TBla-435", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a04629774a367ba1eb9c18d09c992c06d16a4a8958c3b35f09322fb4972e6f5c"),
		new("prog", "CrWhyKHouOrn79TGem-2530", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "593a5e3ba47949cdf911cff6f0fd6cfd7942c49caceabfcaf56ad7630e221900"),
		new("prog", "CrWhyKInfSto90TApo-3810", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd8c1a0d81ba5d76801ed241645dcf50636a7fdaed5c8424248edb51270ae49d"),
		new("prog", "CrWhyKKorCoo117TCoo-720", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d685481fad84bfb84afdc40afdae89e44e8a4e2866393c73ee63f48ed2538ee"),
		new("prog", "CrWhyKMedIndFou68TMas-1025", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a60445fea9b4b298fe2957ba73de38f66f45716ed9ffe9b4c8b8ac20684f5da"),
		new("prog", "CrWhyKMedJewandDevCra92TGol-3510", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "73dd29106f379eea399079ad83e6de60e8c527eb9b0054c007b1b75e7845c98c"),
		new("prog", "CrWhyKPriProHisComWor2TGla-1125", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cde6c7c17539c712ddd72a732c1b53f939ca3a399c78c18807bb42eac24aae2"),
		new("prog", "CrWhyKRomTex6TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "41970af6cd216102667abc8a4cc2f3db4589161729d830a773c4894190ae92cc"),
		new("prog", "CrWhyKScySarHouCra47TBla-425", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ec80254eb229c529dfb1e21026815106a39dc61011843bce3ccc0c3bc34fa9a"),
		new("prog", "CrWhyKScySarTex14TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d11e6c869c7bf91a85e95a3b4b4ae24d7c6eefdc3ef04f085af3784860248e8"),
		new("prog", "CrWhyKSorTraGoo88TLab-810", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad114d27b5396ebdfc110478252c8afae51814c5b7122ab6c251aba13368d3ed"),
		new("prog", "CrWhyKSwaCoo147TCoo-720", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "454187061de845b9041febc2ffcd7ece38d1a89d36f461d89af2746075d34750"),
		new("prog", "ItemSeederAntiquityFood_pulse_stew", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d260d67bf1b480128d8e78ffe9f46e4ccee898b1426f72074fd2070a2cbfec8"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Grain_earlymodern_food_caribbean_enslaved_cornmeal_ration", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c71b474b33358adbac6e71fefca60bf025daab09869a04e259e47d0050d63c7"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Grain_earlymodern_food_joseon_royal_gujeolpan", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af7ddd4d9a45a9ed7b87631bc2fc183e86a0bd4378fd09a5cab039529d38e4fc"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Preserved_earlymodern_food_dutch_shipboard_cheese_ration", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "491dc02fa65c15f27a03730b6e9aac0eae4069931d49356802cfa7e39da98542"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Grain_medieval_food_ethiopian_royal_layered_injera", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "11ce79abc9c882e4d7a6e33d38873c45d3bdf202417c8b8f4ea552cdca3f56c4"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Vegetable_medieval_food_buddhist_mock_duck_roll", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b894c80862747fc5ce9e7f1578394f6fc682a0d95940bee87ea5e956e6af732"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Intermediate_Intermediate_preindustrial_food_brining_cheese_wheel", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8e3b1787a3a0ab090ce19fb864e4ee2a208f57bb593892e3c222ffdb8d5ff65"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Intermediate_Intermediate_preindustrial_food_maize_dumpling_dough", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "412122584b59c70c5052d0181acfc17bb61dc954d16d5c9f28a76dfb9616c8bf"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Dairy_preindustrial_food_buttered_grain", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a39bf838cf644cfdeb8e5e1d9cea2d53dd9cf387cb01ae9a2b11c50228b520d"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Fish_preindustrial_food_barley_crusted_fried_fish", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "567ccdaff8037573d1d79435080bb327814f93e166333b03c1c06042d1e9cebd"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Grain_preindustrial_food_army_grain_ration_disc", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "150ea840cd99540b35553ddc155aed5115e89a762b201e623638964f105a00e2"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Soup_preindustrial_food_yoghurt_and_greens_broth", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c220e2b2a6b5ff33d0cf5c37540942de7c236626bbd02a886f59acfe6dc18767"),
	];
}
