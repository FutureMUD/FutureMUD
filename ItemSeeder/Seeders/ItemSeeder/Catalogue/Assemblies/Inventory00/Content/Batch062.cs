// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch062() =>
	[
		new("item", "renaissance_western_split_hose", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd166cb3b0c9879e9d5a3f26f219d9e8bafd6d19ab987c41d36735379cb6e48a"),
		new("item", "renaissance_western_square_neck_bodice", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95cb739fa3156546a250202c6585bb28aa65cde15f79521c8c83750275178516"),
		new("item", "renaissance_western_square_neck_chemise", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29cd4f2312e73d4fce5f92f114b8c4b3f29bfb2773c7b8ae268e2c5aa1aa9fb1"),
		new("item", "renaissance_western_standing_ruff", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbef8fa4eed7eb39d3cbdeb29b9a1a3684a72236100fe0767922868380a09720"),
		new("item", "renaissance_western_wired_linen_coif", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cd8005e8f455832b2809e7338963e7db3d4f531c81862a22b4e14062c9e8ddd"),
		new("item", "renaissance_writing_courier_satchel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25389275c4105939f098611649f76c4a6ec2f1cc955bf82fcb42cc1d4b105fdc"),
		new("item", "vehicle_preindustrial_heavy_team_harness", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "72d0a2d2112d9656379a427fd7c334cf0a06c060dd23aec419998b32b124bd4d"),
		new("item-skin", "renaissance_skin_venetian_senatorial_red_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_western_furred_gown"], ItemSeederOwnershipPolicy.StockAggregate, "254ff93c609ed2bbac119eafe19fd5bfd2cc00f9107d269023676dc96b8ec5bd"),
		new("knowledge", "Ancient Basketry", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb13741871f11f71f17ecdc350960653680666ab6e67e8c7e0e1e0dd25328346"),
		new("knowledge", "Ancient Ceramic Vesselmaking", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8fc74f65e88371b7e5748520042616d1f076f0b33f8b8c6da0c766335a17562c"),
		new("knowledge", "Ancient Scribing Implements", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "978f842505d07e8ab9951a1a9b23f947a64b84045bfa7d1bb55eacbc3c9a64fb"),
		new("knowledge", "Ancient Stone Bone and Horn Carving", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9a8e4785a64fd43dbace8757faa004d18828531a91b55cac803f076d06e6f30"),
		new("knowledge", "Household Stonework", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d63fda5aef90f1e68280c7a327eb837bbe09997c8a30c1626f898e0d6961f643"),
		new("knowledge", "Kitchen Pottery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "767017a0557057e67b7a7c4048dad22e2f3d5a17e26f6d00f0684f5dce00b817"),
		new("knowledge", "Medieval Medical and Apothecary Crafting", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe32cbd3ad6f3fe61e12170eb16c03fd8447cb01bc45e4e7f0cda18e98b3e469"),
		new("knowledge", "Ming Cookery", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cbeb747f806327dba06b00134216822992d16a5ddc95cfb465a34850654a5fc"),
		new("knowledge", "Rag Papermaking", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9f0b6ec747ae30303bb6683ac211d8f5dd998b28d64f12b95778639f00301fe"),
		new("knowledge", "Roman Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd3cb868ea5dcdf40da74992b137ba1755ad711fecdc1cfbcbc6880f19253601"),
		new("knowledge", "Toolsmithing", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "500afef98e4dbfe41f689e578e2aff8f393057c776780a757d0fd88bd9a97d3a"),
		new("liquid", "Ottoman clove coffeehouse liquor", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a010379913486c8192d9badcc425cba8201188d4043bda2e70a7047cd98e181f"),
		new("liquid", "amber grape wine", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "445a92e8918755aa07d0303ca83ac251549ec6b6fe1a23577d6a8dea3af76f6e"),
		new("liquid", "coconut cooking oil", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "45d8ed1a8eeae64840f8e274691ef37fc0ca8c9601f1e269722edb09c7db3f6c"),
		new("liquid", "garum sauce", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "35a02be5c87524d3581b9916d5d322715278732d2e01ad227869076fc1031c96"),
		new("liquid", "mare's milk kumis", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "96f214c5c34f98cdf76623b15cee4a866989fb9fc20c39ce5695e483bcf401c2"),
		new("liquid", "onion cooking stock", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "da4cb0ae24becebfcc9a7e462562d54929fd539de6accda3f2c6dff9c89d5257"),
		new("liquid", "smoked-malt strong beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e2ce675833415e7ee1865c45ec71aa685b0b115084f5c2ef718b820585c472a"),
		new("liquid", "soured whey drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aec5ecbc877e37f12cb667bda7efdd5396f104dadeacbe605fbfb64737bcee5a"),
		new("liquid", "spiced coffee infusion", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a9a48c1448fd032a5ea8804b965f22cacfc7df0df74d072a548f30847a4eded"),
		new("liquid", "yoghurt sauce", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f7418a341cee1b5bcaef3d52e41758f35db21cccfa2abc2458642565fd70820"),
		new("material", "bog iron ore", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3507d041435b1ff1524bfbcd6ebd4d77194b8a4da5c5d7e60b6bd332e7770019"),
		new("material", "lapis lazuli", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4da13f909978d1de769ec2d8577a49c305e4a575ae3a365d556bfe84e91686de"),
		new("material", "natron", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b60aefbd8be13094d495f7a98145f4e37439b0c06f721a16ce9d37550de6ed5d"),
		new("material", "papyrus", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8bb8860f465b9781d21f942e2081ac15f253b254120f8939783cee90a5187328"),
		new("material", "peat", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f241700be94e8bcfa01d69f54666cff8763da1655457cb615e97c84fd3ee4c3"),
		new("material", "shell", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe28c011b748fbacbad803d03fbaa775c8bf2b937c712b14b4ef5944b52541da"),
		new("outfit", "antiquity_outfit_0003", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:antiquity_broad_wool_mantle", "item:antiquity_linen_breastband", "item:antiquity_long_sleeved_wool_tunic", "item:antiquity_plain_leather_belt", "item:antiquity_soft_leather_shoes", "item:antiquity_wool_wrap_skirt"], ItemSeederOwnershipPolicy.StockAggregate, "6856746b4eeadc794de7100bda1c334251d1e0167547994b121dbd8799aae0fb"),
		new("outfit", "antiquity_outfit_0010", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:antiquity_fine_leather_sandals", "item:antiquity_fine_linen_tunica", "item:antiquity_linen_loincloth", "item:antiquity_wool_toga"], ItemSeederOwnershipPolicy.StockAggregate, "ad08f6541c6076b5a667810ffe41985b447f8dcdc1f7709952d2a34d56a8d066"),
		new("outfit", "antiquity_outfit_0029", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:antiquity_fine_linen_headcloth", "item:antiquity_fine_papyrus_sandals", "item:antiquity_fine_pleated_kalasiris", "item:antiquity_fine_sheer_linen_cape", "item:antiquity_glass_usekh_collar", "item:antiquity_linen_breastband"], ItemSeederOwnershipPolicy.StockAggregate, "4493b8ffd9486b4f11a3175f2db3974c716a7f13732bd816f541d8e433411555"),
		new("outfit", "earlymodern_outfit_0005", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:earlymodern_western_clothing_buckled_leather_shoes", "item:earlymodern_western_clothing_cocked_felt_hat", "item:earlymodern_western_clothing_fine_broadcloth_waistcoat", "item:earlymodern_western_clothing_knee_breeches", "item:earlymodern_western_clothing_linen_neckcloth", "item:earlymodern_western_clothing_long_broadcloth_coat", "item:earlymodern_western_clothing_plain_linen_shirt", "item:preindustrial_clothing_iron_buckled_leather_belt", "item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_shared_clothing_footed_stockings"], ItemSeederOwnershipPolicy.StockAggregate, "182639ce5426010c76897703ad8dde79bd98ac2c43565aea4473c571f4805bba"),
		new("outfit", "earlymodern_outfit_0012", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:earlymodern_dutch_clothing_full_canvas_breeches", "item:earlymodern_dutch_clothing_short_wool_work_jacket", "item:earlymodern_western_clothing_plain_linen_shirt", "item:earlymodern_western_clothing_plain_wool_waistcoat", "item:preindustrial_clothing_iron_buckled_leather_belt", "item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_shared_clothing_felt_brimmed_hat", "item:renaissance_shared_clothing_footed_stockings", "item:renaissance_shared_clothing_low_leather_shoes"], ItemSeederOwnershipPolicy.StockAggregate, "4bfc0629869e9aac9e2365a6c2818fad58415308d25737e54f1e1093c42f4daa"),
	];
}
