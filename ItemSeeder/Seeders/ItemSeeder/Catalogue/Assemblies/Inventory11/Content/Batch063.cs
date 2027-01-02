// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch063() =>
	[
		new("item", "renaissance_trade_mesoamerican_market_tribute_textile_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "75ee5eab95c870c20829d78e487be63551201a5338e0d13d668ed68ac9450526"),
		new("item", "renaissance_trade_sahel_redsea_indianocean_customs_seal_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72cef01bef2bf41665e3347058775d199f596c611302d46afa64f1ca59dfd230"),
		new("item", "renaissance_trade_shipboard_purser_provision_rundlet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f99dffe43b1ca100f0667a39d9aca0bd0e8d26c17d48534115108c7a1549a473"),
		new("item", "renaissance_trade_tavern_inn_tavern_till_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c12f3df72da80659b187c48d68b86d7ba0006179b968255308eabc107e168f8"),
		new("item", "renaissance_trade_west_african_court_ivory_trade_casket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4b25fd3316e85fba5b2c0a5df3f0b62a778cf377c6c110d2b116ace7eda8303"),
		new("item", "renaissance_trade_west_african_court_textile_sample_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df5f394e589c690bd53840aada11b346885a4e75202b9fd90bfdf9709dfe120f"),
		new("item", "renaissance_western_fitted_dress_gloves", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "48699d3e1fe91780bc97a7fac1219ff860ce4324cf3396dfbb69d040ee42c18a"),
		new("item", "renaissance_western_high_collar_shirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee4e5b16aa3f9ed7a2456003d203e8fcf9c788c0bac37eee54be1c6617e079f4"),
		new("item", "renaissance_western_joined_hose", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7b7aef96eb4a6a5e0d27474f0e92679d1aec461e6cc238609ccbd30e48eb5df"),
		new("item", "renaissance_western_pleated_linen_shirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b61687f860db24582aefb168e703a51030ecd2e05203df1d39aa59540e4b485"),
		new("item", "renaissance_western_pluderhosen", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "52b2079bf4d411c785dd0e103b25741249575c0063e25488753d2febf9a49180"),
		new("item", "renaissance_western_short_skirted_doublet", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00954cafaa44e0c0f0fe3c849cfce73801d01ea4f23bbb3757a64ea182d64afa"),
		new("item", "renaissance_western_shortcuff_ridingboots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88450bcf91f82df9954e8a6da66da0746262252659f9e9638cce58e5c98de0ab"),
		new("knowledge", "Anatolian Household Crafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "52d7ab88915d71b3f3b60b6a8e51d6f8df43f27ac60c623a96a2bf3fad12cea6"),
		new("knowledge", "Ancient Textile Production", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe880c6b438e4520c79874febd6e42e1f230e5b4222de9a1e9a8aecb3ebdc65b"),
		new("knowledge", "Bread and Pastry", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb88463e28153de6376ecb377d0c6dad560c2f62ecd0f2d002a3b933242aa26e"),
		new("knowledge", "Cacao and Coffee", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81ea459b564ab03d9b396538b262f1704a1992b0e46ac790a83e6a3ec8e9f63e"),
		new("knowledge", "Etruscan Household Crafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a116986405a2ac550f3900db3a378b221acee429751700c944a7c8e7e159710e"),
		new("knowledge", "German Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d5aca868d3990c0e6ff6ee8ba2afe1c2bb561db7caa1f8ef80f0c75875fe401"),
		new("knowledge", "Persian Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "aeb7aa3aeeea3969d230f378386d89c61434ea658b1359af801cc0d439681726"),
		new("knowledge", "Table Bread", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f35646622d506feb7f288173732da134f1c4d04746b3b888909fa925ad56fbd"),
		new("liquid", "Atlantic maize-millet beer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3d785f8e512b3c980a026fb51b93be8c1b6e615dc4ac6b727b5a64a438429d9"),
		new("liquid", "Safavid rosewater coffee", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d325920a44f9b56a54bcdb5f0fd3d53d0fa9121fff54b3cd9e1ba01fddd979ff"),
		new("liquid", "cultured goat dairy drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6d5c56d86670f1f6add83385d65be9c65b6dcd2ecfd9dcc35d44620cba6a900"),
		new("liquid", "fig reduction syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3caaaf3949205d80bd10db7c25ee25985752a4ba637cc2f8f9eac2950321f3f3"),
		new("liquid", "fresh herb broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "64e809cef1911c49f9d614d84f16db146a9516b80608a20f14449ddcce2c5944"),
		new("liquid", "green-grape cook's verjuice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "32d1ec60a88ea6b98fea9c7699b8d97bf68a6d97f40bede5d43fff31f025fe1d"),
		new("liquid", "honeyed herb infusion", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd55671a2f7a8b75029583b839d578fa31128421c878dc59a185690db0f406df"),
		new("liquid", "juniper-smoked small beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbdca34aad575ba8068ff37ba797bd7232812a51058068876d23017eb0242439"),
		new("liquid", "maize beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "079402d800871dc6098f60eaed70b93814081b2a8a800a82f09c2c37e1ea2fa2"),
		new("liquid", "meat broth", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bce2d4ece146421d3df3cc574624fd62927e0557b3e636c4104ba09a12216c4"),
		new("liquid", "pear vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd7e1e1a1405c319a95ca50d1c60b1844709bafc167deb36dcc43d0827053a7c"),
		new("liquid", "pressed plum drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a8141ccb173170863d0e8fe3aad6720630ae740bbccc30737a4280cce865e03"),
		new("liquid", "roux-bound brown gravy", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a4917c25eaf8bca49c6a3080a1c028a603e3ca930c31a2e87c931014f8aba8f"),
		new("liquid", "rye beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c6dbb3e265067e2e85372fac41c0958aedcf68f0c5468c9465954655b550d3c"),
		new("liquid", "sorghum water drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "51bea6ebbd7aac9fd7e3c7c5438d61111b5719a410071ad320884f9b3bb7d277"),
		new("liquid", "spiced honey syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c9401e73d417dec8e3b7916ae1e58e6f08c2c024cec379cbbdec30dd709ff47"),
		new("liquid", "tart citrus pressing", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4941cf48a49622d4dd57a8820de8976f475235af4b1c009068f82156290a9bea"),
		new("material", "clay", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "17d550177f91903e8a6db3618dc1bf8d2ecfde21a7174257623114902e8c1f15"),
		new("material", "copperas", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af219be3cb0d8617ec0fcc50ef6c758fd1ebdb4e64db22dc054f752a9f6c05cd"),
	];
}
