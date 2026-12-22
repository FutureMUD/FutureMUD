// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("prog", "CrWhyKPriProHisComWor2TSme-930", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9fba84f1f7968f202dd4f1db64f3101b75a61f274eb757619a9fe290633d9be"),
		new("prog", "CrWhyKPunHouCra46TPot-220", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4df9b3c8f8d7f5a0cb281530501f321a9d018aa190c1293633c3c565c391518"),
		new("prog", "CrWhyKPunTex10TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac7a8bf02ca529c31a7805f6ae9437d06dab6dfbf3f8c834aedff160b73f34ea"),
		new("prog", "CrWhyKRenandEarModLoc139TBla-415", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "640aaca233ca98958b26ed7da3a96fa6309d8c15411ad35b98dd40b1b47eefb3"),
		new("prog", "CrWhyKScySarFoo66", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ba5a6700511cd23f07cb0f7527b0017a4331e735117f18b12acf56e33560a0e"),
		new("prog", "CrWhyKToo95TBla-430", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "127130b23fedf6b0dfc09882b2efef6e2fbaca86128cf4087865719fbe6e63f6"),
		new("prog", "CrWhyKVesandRob132TTai-510", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbfcd15e20c53851ccf6053dbb6af5255db93c67cc91013f0c4ccbb4481e2087"),
		new("prog", "CrWhyKWesAfrCoaCoo115TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "297554043c31fd6a4e1c4a2c2bfaa27afb63d13c02306807e56bf33fee13607b"),
		new("prog", "HasConstruction", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "121aff88f59ca33dbeeedbbf76e5f4453453788ab30ac8d51d7ab837f1d329af"),
		new("prog", "ItemSeederAntiquityFood_flatbread", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e58408ec48981aaff167c7b48abdeab66b8b610108e554bbee32bfc2bd3b69e2"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_cassava_detox_press_cake", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4369f89991f94aae46f7046535d5760c6919435e1cc46f17dbac69afd003979e"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Dairy_earlymodern_food_french_cheese_gougere_puffs", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1726794da2fcaff6750be3083b2c273118cef8ec4690fa9b193736a92c78fadf"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Meat_earlymodern_food_qing_imperial_manhan_platter", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "59481ff9a6472838844d2aebeee84140ffd1b2cff445b1ecee5ac32d56731b22"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Soup_earlymodern_food_qing_bird_nest_like_soup", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5abedab1ea93ea4440e7b1781465147ce33fe7538f9ca55b1a539ad186520eaa"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Intermediate_Intermediate_medieval_food_injera_fermenting_batter", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2337a718f088f935954488f9c4378fb8876b638d23ed9f740025352b6624d4a"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Egg_medieval_food_egg_and_fruit_fast_pie", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b81d47857faf03ae830d0908605e2c0a1fdddcab2bc738907130a789c7566093"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Poultry_medieval_food_judhab_layered_chicken_bread", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "101d868f2c8de2ea02487138af565a1d846bd48b10de497edf379d2ee4bb37c0"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Pulse_medieval_food_byzantine_monastic_lentil_paste", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28d774d205e9cafdf04aeed54de1522179a0174d44c4f492bc62a8acc062006c"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Stew_medieval_food_guild_feast_pottage", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "26806d342bb1d39ce1ba1ad1de7caaa0d8bd3d7e8b42071ada51b1ec0ff0eca8"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Sweet_medieval_food_almond_rice_muhallabiya", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bab969c776d91036c26231fd3d2f7bb7becbc9003490ede8dba6393ed2422a3a"),
		new("prog", "ItemSeederPreIndustrialFood_Medieval_Prepared_Sweet_medieval_food_apricot_judhab_pudding", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1cfda29e4efb7c425879171e017d81c8f932b45d5115d386ad2eaffca837a2f"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Bread_preindustrial_food_fermented_sorghum_flatbread", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "33f907c0949274b5b47cf9abc4b35f9b202cd3269740f086e8b799b0031d5f3b"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Condiment_preindustrial_food_meat_herb_spread", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "790491800da42cf3641c49477a72c8120d97a1af80f57cebf9cd2b72ed11d3ad"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Dumpling_preindustrial_food_cassava_dumplings", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7510b81bcf9d5bbc8dd11b401aec6c050a4898f0e15b11b10243b4bd9aac7aea"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Porridge_preindustrial_food_barley_porridge", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1f19565838e6d932f40668179cbb53234ee29d206f66b94298c5b16a5a64834"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Porridge_preindustrial_food_black_rice_porridge", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "713c22ba8710ab3e66988dba8c40f0877d7012457b000ce6e09c8e1845dcc0a2"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Soup_preindustrial_food_clear_clam_broth", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe65384d86976fe222bf8d8ad67c182a3c869b775a88f2a49a81af5eed84a059"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Soup_preindustrial_food_sorghum_and_onion_broth", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f704e5ced5044df21094a9a1669887b1714a6a9d9ca69e81711b368d8e2907db"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Sweet_preindustrial_food_apple_oat_cake", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdb9d3cd466b2f98ee5057cbbd66f8fe3b10a83749a76dd6327e5583001c755b"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Sweet_preindustrial_food_honey_millet_cake", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aaaf241d0c04a26d2c4981156f2ff62e77facd1be484b258b076f46969f4897a"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Sweet_preindustrial_food_pear_rye_cake", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e18e28537cf8c6f75c07e6437b965cea23494730d11cd7dc6ed9bfd9190f5148"),
		new("prog", "WhyCantDoConstructionCooldown", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "e75a722c0dcbad67c09b8ff9b6dc4963d45b4274f409cfb3c86a1b8a77d32454"),
		new("tag", "Era / Antiquity Era", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "798ab81a78d9f835cc24933d7c4c32b7d618099829780eef0d2528f1cf621ca5"),
		new("tag", "Era / Renaissance Era", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "eeb3b9517ad810dc862cf5156789fe9a695c3fa90c39ebeddf603e8cb11cadd7"),
		new("tag", "Food and Drink / Food Liquids", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed1e827e938549cafbeaf9ea892991abbd65f614d1af85e4c773419402268de5"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb48b96ef9e76afc23a8a45077d9717b7d3c72f2c454a37a272e0745094d72ec"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01ca8195fc8f92f20f1244043711443fb6c91b709187e2a7e6f201ad54d78ccd"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Poultry", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de05431368bede24a8c4bb9ba398706181d5c3373ea4b0ddfef57f4f0335dfbe"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9d71a0271bf21e84ee6dab7bc7c15dca30d8bc6fe882b5a078b0a3c29b305ea"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Shellfish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "73e851d69b0354622d5a2ff627314519cba9562db19c0dcc92fda7ba7c9586d7"),
	];
}
