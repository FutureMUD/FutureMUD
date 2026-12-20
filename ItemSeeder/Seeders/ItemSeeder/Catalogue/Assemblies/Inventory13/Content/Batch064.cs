// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch064() =>
	[
		new("item", "renaissance_trade_southeast_asian_port_palm_leaf_document_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5898ab90cf9247324e50883d532f9be85a84b26f8a5c1854a938c10a15b0e650"),
		new("item", "renaissance_trade_steppe_caravan_saddle_caravan_coffer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ec625a7fdee46e46aeb87ac54f8a3aaca1a24074e81d049b8716ff2728c6c25"),
		new("item", "renaissance_trade_warehouse_dock_bottle_sample_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea015bf7ac97d8808a28de2c34fb514a1b8fd3d500e0e8bf5ac87104e7e26991"),
		new("item", "renaissance_western_heeled_courtshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "66a519323792241fbdc99cef9e1c1fe02fc9572f300084a5e7baff7eeb8c6ab2"),
		new("item", "renaissance_western_hobnailed_fieldshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ceda8cc76dc2233c5e3528e09ff6c5310da05668170413db463a0069323333b"),
		new("item", "renaissance_western_long_shift", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3777c7121af4947d938f8f6b7e15c41f3ec09d35137beac1f5d5b2c31a54bc5f"),
		new("item", "renaissance_western_long_skirted_jerkin", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "46caad7d54287b46c0779925274e57091ad69659787bcacbce30a88a0edd20dd"),
		new("item", "renaissance_western_loose_house_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "519712ca305699cf38cd9b9c90d2842bb56fb5ba49647ff213dd8057d050b2b8"),
		new("item", "renaissance_western_wheel_farthingale", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be79f43a450e3e7c1a96cadc9500380f7906817d13f74393c4a64f31303cb3e0"),
		new("knowledge", "Ancient Armourcrafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5406c6a63362d4357d2fb82591ead51ccdb62334376d4e51c2336713d8afc7f2"),
		new("knowledge", "Ancient Ink and Pigment Making", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4352e96f1ea156bb41939034dfeca9b36fa2fccce825188524f876b87d47d9a7"),
		new("knowledge", "Cords and Bindings", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cce5bfa60191aef2b098525c25644339929ead95e224e0976cffa99ffab5ddb2"),
		new("knowledge", "French Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e478ae30aaf91937720d580c22adfa979958c5a82e811386379415d8f75d37f9"),
		new("knowledge", "Historic Workshop Foundations", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c55413a64bdf0617b582ff4d4d934e95004bc16b03514de66c2497185fb15b7"),
		new("knowledge", "Household Ornaments", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "26186fa81e5b06971773bd17c266ebc6c7d8a7a87f1c1dcad402fbbf76ae8870"),
		new("knowledge", "Italian Pasta and Torte", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b798312232b276ba7b4516e20b82a2d4005472f016552208f2f267cbc0e7abff"),
		new("knowledge", "Kushite Household Crafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "add84e7171c92a6eb0fb6898f2bd57281287d20ade6136db6cd72d9227b1fbf6"),
		new("knowledge", "Kushite Textilecraft", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fd2a20a7c19d30711e4b43654534803be8b1089525ba7730c90bb8648b7bdf4"),
		new("knowledge", "Maya Cookery", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7365c7c1dd3c0f3d8af968d9b1a39d4a4f9701ab4692f88be665b121e3b44bdb"),
		new("knowledge", "Medieval Residual Stock Crafting", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce0e9b79ce212d1dfb33f19ab95979c9526f9a5210c68d7f38964c5d4d60eb26"),
		new("knowledge", "Ottoman Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "719ff9a69eed3b2cfbcaeb52543c23076888ca2cc8fd500def30617377a98927"),
		new("knowledge", "Renaissance and Early Modern Jewellery", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "70f8f88de118b8e928ffdbbda0367a999c58436b171a8fba72ccc7e053b7d4cd"),
		new("liquid", "Mughal almond-cardamom coffee", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f20ff30f018f90bbc1e15d2567e6cb8127745d588965fd66b17f104ba059d866"),
		new("liquid", "Mughal saffron-almond sharbat", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f0e041cf097dd1138c62cfdde71e1bbd83857d3c412731ba119b69fd1882888"),
		new("liquid", "clear bone broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7990a60495c12c8c9cc76e8d67355523db92d347a70afbb7cfcee4c0657d6df5"),
		new("liquid", "clear fruit spirit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "627ace9e28001edefcba0be5d40aa5844ecdc38ca140e74bec3c940432cc9ccd"),
		new("liquid", "date beer", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "28f946a79cb3f3a3cd9b680dcc13cd7c09d37db567081c519997fa3176e72a54"),
		new("liquid", "early tomato-herb cooking sauce", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "79d24e4c46c4fce0f657092f3f0895e5713257294e3d36b360775c6d7eb58194"),
		new("liquid", "fermented berry drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18af4507e4242e94cb4bec5ebb22e5af862c70130a9e0501084139e5777f5cd3"),
		new("liquid", "garlic herb sauce", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "990b0c0f65741792d5f23d0326d773f55c839a51c616b9ad29973954a79e962a"),
		new("liquid", "grain cooking broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e56ee101c5878f82193fd00ba30131639f6202d7b0e8471f8d0cbf85e4be3a9"),
		new("liquid", "honey dilution syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "91016a9fec34857fefa43874f2c232bf01ebbc7ac321be6258513da202fe5157"),
		new("liquid", "honeyed grain water", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ce100668103201ce42531f123bf77510e448743055d0bb390850c5a52f45f7f"),
		new("liquid", "linseed cooking oil", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f5f5c6b94cbe43806976979e6a9f17c022f2d514597b6b60f08e80c9c850ad2"),
		new("liquid", "melon water drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "832e7829777d586f5e0cb91a60fdfc1cd7553fbb105d2ade6997dcd91d7362c1"),
		new("liquid", "mushroom reduction sauce", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "584ecb50a6910625d9844117ba6e85da3301e95a87bcb3ad84b7954ac2ed5230"),
		new("liquid", "orange-flower brandy cordial", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "03f058ccfe2c52b42e2f18888e837e9a7f19d6939bb83341536b2cfab26dccec"),
		new("liquid", "pine-resin grape wine", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "639af7a9c153ef56d03aa993d07348071aa8df1d6f3d1ff25fe1fe9022bb5f5c"),
		new("liquid", "shipboard spruce-molasses beer", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b68b0a5731edb4c120022e4c9eeb8461b6ccd5b7b47d4aaca973259b88e0f32d"),
		new("liquid", "spiced honey ferment", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ee0f9d7f56cbe8cadd525a2c1c9a61df0a8ab05d52ec7a47ed13481284c0170"),
	];
}
