// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("prog", "CrWhyKPriProHisComWor2TPai-1320", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d170a871e409b0f53164a9a189b0c195eee7e6a531b240f4d386b3cc3f264f28"),
		new("prog", "CrWhyKPriProHisComWor2TSme-920", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "013f63648d98fa676ce4bd6aaa590aee2ca716486c5d4c499de465d4646419f3"),
		new("prog", "CrWhyKPunTex10TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "98099e693a103c3da98d3a597dcb7fb5ac080db4b488a9fdb89a22a24ba04c4a"),
		new("prog", "CrWhyKRenFinIteCra141TBoo-3415", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c86ae5fdb7ea89dd736034a20b177e815b69133ca6006c26a527a1ee543c1e70"),
		new("prog", "CrWhyKRenFinIteCra141TWea-1515", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b676607ca617398009e1c9d8d5fe2e451bfddbd8fff6914118ae637b310c169"),
		new("prog", "CrWhyKRenandEarModJew140TSil-2415", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "92e6142a78b79e6b6c70d5145dde75d96b228e628e17ce16ee551b28ebe8e87d"),
		new("prog", "CrWhyKRenandEarModJoi138TCar-315", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b7673b3fc6bf587b56e7bf65c4b49027dc71d4b5c49b9a551032f49ac5fe70c"),
		new("prog", "CrWhyKTabBre136TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d009e30e8e2cf6a9a7f4da5a9dccd8a64a8929c52e140768b865fe48fb6d22d"),
		new("prog", "CrWhyKToo95TBla-420", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd8d18162161e11ea9f5c4cc2d4053052a14cff54330581b447cbd14f250cff8"),
		new("prog", "HasThreshing", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "02168a39505f6583e06abc379f433352946d7c18badfbefb1e4a9bf22328ab3e"),
		new("prog", "ItemSeederAntiquityFood_fish_sauce_relish", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cecbb29d19ea7808e12bbf028981db897f049f33f09b4474f558cbed21b8683"),
		new("prog", "ItemSeederAntiquityFood_porridge", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "23e9f5be60333c641255eccb3bcecd6b5c200a445a6ab5569860c0896517dcc7"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Fish_earlymodern_food_brazilian_cassava_fish_pirao", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5fddda61ef2143b0b0f0385c8fe9f46ca5de48677e2c440809dfd4025ce1a58"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Sweet_earlymodern_food_british_bath_sugar_bun", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fedc8129fb7a453d988bebc8cd1b7a30fcf030ae13309da7e664705681922e48"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Preserved_medieval_food_sahel_royal_roasted_meat_powder", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95e71d29762d7a35ea2370ce42b38d849471c7ea12e12f52dbf1d1841f932edb"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Sweet_medieval_food_court_spice_wafer_roll", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e18e1698ed82c2c2f185ad924ff48ce53756d748689df984c5e71aff2bbee48"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Vegetable_medieval_food_song_braised_gluten_mock_meat", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1f0f83441795e5a224705b27cd540133c7e0c3c5dbb6b42a15316bec1559f90"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Intermediate_Intermediate_preindustrial_food_mushroom_filling_portion", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b54aff7914e3db7b181c5fc96df19149584ba3147d7a5a87e54943bfec74ca7"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Meat_preindustrial_food_bread_meat_sops", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d56952e24dc0c1509fd32b5844ca2135bdf30436c46a2c7c914dbf7140e32eb1"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Nut_preindustrial_food_fruit_nut_pastry", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce1bd159dcee397e66147a559afed11c6f4d94f61d07c5c53d78bc3f1cd822c8"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Preserved_preindustrial_food_dried_yoghurt_cakes", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a541fcb66271781005bc291778570e735db12c89277872b8ebe48b923ad5df5d"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Soup_preindustrial_food_rye_and_cabbage_soup", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "698245c49a67058effaccacd0b0a0e4d2e6866650945ceff8df06c3bce44e093"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Sweet_preindustrial_food_apple_fruit_paste", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "56467406b7a0e50206b2e4d359402ddd2ef469d41218446db10249016fa1b038"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Sweet_preindustrial_food_berry_barley_cake", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8b43a3247b4f61094a7c90289dcd6bdb2df97a709dab15dafce963f1fded1d2"),
		new("tag", "Era / Modern Era", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "a953d059a2843dd8c3b8e8ae77062df1428d77e51830dfc829f48a2b607b9c5e"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Oil", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "45b7c496895d85aedc129bf52016ea93e071ba10528cea8db79bf41e1abf1567"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ee0f0b4527f67dbd5103561b0f5cec774e0327e83ee7579cdf9575b793b811a"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Intermediate", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d50109e284b4ed8de983733385846e891aebabb28b9a9af12cbee12cd2e5e1ae"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Scope / Medieval", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "98d9321e8060d51ed2128285dc8bc415b3819c12f8917f79f25dd7fa01eb76ad"),
		new("tag", "Functions / Civic Fixtures", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "85abfa0e746ba10d376a47a3ee6713d573716f1d6f70345d30291782feee0fc7"),
		new("tag", "Functions / Household Items / Household Religious Items", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6b07e6739b76c2f1c0f52149db921f5b095fae010e4ef2955a6bff415011665"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Copper Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6de88f3e706db69f6e357630dcafaf50f3a21e494f3fd37f37a2a94b04e219a"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Stone Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "631ca35521a9c7eb0d4f2c30c72b2796b1f51c82fbd286d75ec319866897ef81"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Visible Resource Deposit / Vitriol Copperas Deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "16e83774ac1d6a5baf8dd7ac8f78c3173bf3bf6a0da1aade5779883f145b8e4c"),
		new("tag", "Functions / Tools / Foodmaking Tools / Bake Oven", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "472e5169e5a72d6e093de23daf134d1cb509c054b72c92519fa3d817bd59899c"),
		new("tag", "Functions / Tools / Kiln Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "56429ea6d80843b00b5af445319ad16558b0d62be647edbf40cde8f8d29ce5a5"),
		new("tag", "Functions / Tools / Smelting Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "16409f817a649c4165ca7e9ac8199b3a089fb019716531a0d5d7eccc200529aa"),
		new("tag", "Functions / Tools / Textilecraft Tools / Dyeing Tools / Dye Vat", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e671472cf452d3404afa77e72b4ce756b0510dbe655e1c195cdf7c5cbaee183"),
		new("tag", "Functions / Tools / Textilecraft Tools / Weaving Tools / Hand Loom", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3aff63c12f7bbc086ae0fbf883d6eb8217ae1d9893e8c72248b8f22335c1694f"),
		new("tag", "Functions / Vehicles / Vehicle Equipment", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7445a84ee21a7045373ae3ddea3456658f5f4671a84bedb5398483fdf0ac310"),
	];
}
