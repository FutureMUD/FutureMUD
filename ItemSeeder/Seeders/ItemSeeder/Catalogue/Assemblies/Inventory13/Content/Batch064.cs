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
		new("liquid", "Mughal almond-cardamom coffee", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2bca8f269cc3909e27f5518e9ddce8e2981b7d57b1a18cbaddf602fcdaaf98e"),
		new("liquid", "Mughal saffron-almond sharbat", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "142a5674671590bac55a05572e84cc6e9b48117d95d05c01826ba4f5f5442d53"),
		new("liquid", "clear bone broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb208032c59b3735f2a51005d3f4a7309e50c054824e70d95ba0899bc357aa09"),
		new("liquid", "clear fruit spirit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d149289f78bd3fba12b9989d1eaa4d8652cc88cb18db95647dc426c541121ee2"),
		new("liquid", "date beer", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f31d9026deb75b27a44694ee85916be7571d4280f1e17af6d55f354d6a202c2"),
		new("liquid", "early tomato-herb cooking sauce", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f6e574bd5b3de21f38da51a50e030a6ad31a3ec661ccbcfb359bd1d21acd8c6"),
		new("liquid", "fermented berry drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "696b3aea27f176c6a64689ce11eb0db570b7277050695a676bad596c833f5695"),
		new("liquid", "garlic herb sauce", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6e4a6ca874ad307f3814ccf0f67cd7ce67b1c8fbaec25c0c1a45093d0a0f964"),
		new("liquid", "grain cooking broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5891909b33d27f7736ab860c5b5cb5c039fc7cb0d54939f678cc18f0e3bda10b"),
		new("liquid", "honey dilution syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f731fc2316a0fd46704000d494da73d6ab151b519f149e8cfc24d8ff861b033"),
		new("liquid", "honeyed grain water", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "62e76445edf545c04ee442f33984e2069822ccca011ee3c7533d94084c4d44e7"),
		new("liquid", "linseed cooking oil", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cb506f08f6ba86c117f2582e4467fe65d6375f12d37c8ecfb8acd463f15fafd"),
		new("liquid", "melon water drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7181e128161ef3b16d856bc9af2fd4fd64c0f3ca53299cdf78354ce432d2bcaa"),
		new("liquid", "mushroom reduction sauce", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f78f4ecfb7433fb50a31729b634aba33566bc01ccceb57b995c9186c5895485"),
		new("liquid", "orange-flower brandy cordial", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "451cd83048e0344a9349236aa2367e1c136856bfa00f454d7af496f87ebd6d8a"),
		new("liquid", "pine-resin grape wine", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1eeeca43d384a4ca69c51ef31b6f41acc2b3a46b9ae7084568d4008cc87f9a02"),
		new("liquid", "shipboard spruce-molasses beer", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3d3f8a46f6b41c1d752951290df6e2be31a178ee441797498c11c54ad19abe9"),
		new("liquid", "spiced honey ferment", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8b095537fdeb43f0c4782859eb76a44f7def2ec69a68bd86567af178bdc1d7c"),
	];
}
