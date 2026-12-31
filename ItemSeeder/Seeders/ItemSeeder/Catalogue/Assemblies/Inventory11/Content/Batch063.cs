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
		new("liquid", "Atlantic maize-millet beer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bba2434879367b6ae1fc6951aa0b38b12898463e1e4517a892a80bf5c9dc516"),
		new("liquid", "Safavid rosewater coffee", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b45dbc0702f2632622949b47945619455b48af345a874e56ed5cd5b2663b5877"),
		new("liquid", "cultured goat dairy drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "383d493afadf150203943d5a80338ec23ea527dbc82c87c30bd3eb30a473ac14"),
		new("liquid", "fig reduction syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "64744e67dea08780bef3e69a30570d2d5e8cef204c31b5eebee17117c467ea75"),
		new("liquid", "fresh herb broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8512b8f20a2aa51b98d2a3b8c35f923316adf1446e467f7450b724c77002cc8"),
		new("liquid", "green-grape cook's verjuice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1dceb80a62cf692305fd49b094077a4bd7fe610811cdd9083937fb2bd3e25286"),
		new("liquid", "honeyed herb infusion", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c958869b7edf54e7e67f36d7d6b4254e6663935eec2f02a52e37690e8e7004c"),
		new("liquid", "juniper-smoked small beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "863ad110f0fe846ae5e3fa42f23f5fac539c80ab82a165da980ebdf8213145c4"),
		new("liquid", "maize beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ad1d0d650f3d89ebc38f852d6c5ecb1cb21d2edc9d442556cf3439ec3b2a4c9"),
		new("liquid", "meat broth", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bce2d4ece146421d3df3cc574624fd62927e0557b3e636c4104ba09a12216c4"),
		new("liquid", "pear vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4304ca8648f034195b11fc3c46084c8c9f51ba91d8ff9eda9f0b2fc5f94623f"),
		new("liquid", "pressed plum drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fca760399be4275cc1830e65c77427b667acc8e036eef665129c962644533560"),
		new("liquid", "roux-bound brown gravy", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b39d779d41d89c562ee717706f6a0d3c0f10d7e559f2c72a8fbf777fc87f89f4"),
		new("liquid", "rye beer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37a531098e9cd23f73617da3ae612ec49c7d3711aedec319402f4d55fd5ace85"),
		new("liquid", "sorghum water drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8815a0d4e3569b126d61dc11ff429d87d2a092b9405e0bd8bb48b5a809a7c8de"),
		new("liquid", "spiced honey syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d944349e260368f27cef246692b41d33f1bd1f42dae0ee482ff755d99a91c734"),
		new("liquid", "tart citrus pressing", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a5958d01d19a6174894fe5c6b099a6acd1fa331b39bfa8d615aa6c3d636583c"),
		new("material", "clay", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "17d550177f91903e8a6db3618dc1bf8d2ecfde21a7174257623114902e8c1f15"),
		new("material", "copperas", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af219be3cb0d8617ec0fcc50ef6c758fd1ebdb4e64db22dc054f752a9f6c05cd"),
	];
}
