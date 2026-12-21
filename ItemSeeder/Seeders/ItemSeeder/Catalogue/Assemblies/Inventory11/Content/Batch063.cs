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
		new("liquid", "Atlantic maize-millet beer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "86057210ef6abc9cbf9c27e6bfeb8563afa4408b9760d27e8e9ec375b3e38a91"),
		new("liquid", "Safavid rosewater coffee", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c16ed3f6173aa43c3dc43f1c191ac55c88d0e5260c9820e6666ebdb06b03d2fd"),
		new("liquid", "cultured goat dairy drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6d85217f0b49283e3d7605c60ac8a60b5b15cf1c2074c43fc9c1eddc757e34c"),
		new("liquid", "fig reduction syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e2b8224d6c776cec421eacc14e346082d6e032c8e4f7b8a0e4d83cadc91695f"),
		new("liquid", "fresh herb broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef1729865aa9e9a040141f1e55336c88186e62e75cc0669aef848b0f5478d5ef"),
		new("liquid", "green-grape cook's verjuice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "430891847773c5a6d827aa78dd9877220d1a75c1146f10e148bf8812886ae01f"),
		new("liquid", "honeyed herb infusion", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "57a638c88b257fb4318e54ff290713e9a394b0366d6d0d3a2bd91ecc022be9a2"),
		new("liquid", "juniper-smoked small beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfdb9df0e30f2d32d0cdd5054b0610c88daa6e35977e664abefc9f65e30a3a1a"),
		new("liquid", "maize beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b9922e0048d94ae595a3798a0f73b761ddffcb38c6ddbd82fe4cdac5bf75e88"),
		new("liquid", "meat broth", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab869afe84707a6f516aa283035f3c8b5ab15ab9949e17d334d1dc9852a5e96a"),
		new("liquid", "pear vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d8bd34e18612bf6e84fcc60997dab8d1411109222f0229989b2e1b32bb112d3"),
		new("liquid", "pressed plum drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d47843f6c2d8450c9752c097a35111a64c6645ce467e7bf65a9d79325921c82"),
		new("liquid", "roux-bound brown gravy", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5fd76377b9785d46ad7fd0bb962d14df84b966ecfabcee8d85ab83522bd9e700"),
		new("liquid", "rye beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce364f1f565451e4fbbddb2b390d01bf488b7c89194483a68ec881b39f770997"),
		new("liquid", "sorghum water drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bd3ad7f65555f8ada0ce9c0870c4da222d15346583c60214cdf8e91e96e4a39"),
		new("liquid", "spiced honey syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d7ba8c5d9e847f0dc939c39ab2a8f72bb2708963b4c1c35a5251b8788b7a24d"),
		new("liquid", "tart citrus pressing", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bf949d96075a50717379c2f5052fff9892d71aa410057eef11e9e5cf12b6863"),
		new("material", "clay", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "17d550177f91903e8a6db3618dc1bf8d2ecfde21a7174257623114902e8c1f15"),
		new("material", "copperas", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af219be3cb0d8617ec0fcc50ef6c758fd1ebdb4e64db22dc054f752a9f6c05cd"),
	];
}
