// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch063() =>
	[
		new("item", "renaissance_military_padded_jack", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d3b40df1cee81a0e0c27b5a01bef87d12ca0942dc3c05e4adc5252fefb911ef"),
		new("item", "renaissance_military_tassets_scrolled", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae9990f6390623d467c9200c39692bd2681f1a69319f6e7d6125e4af0fa954d7"),
		new("item", "renaissance_ming_horseface_panelskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "db402044c00a716577d996832b90c16eebe73ed08a2a09333e384bb7d1ad3724"),
		new("item", "renaissance_ottoman_dolman_riding_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41213d02da03bfd3a164a8e3cd184d368782efe7b30bdb5f44fb065fef645dff"),
		new("item", "renaissance_ottoman_sleeveless_kaftan", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ac1674c64bd98a736afc17bd3db26df11807d2d99c4978842a8a747b7bc3547"),
		new("item", "renaissance_persianate_fur_edged_longcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44a919a0144aa56aa518f67778ac438eb6fbab5d3cd5372f1c258b1b2b3894bb"),
		new("item", "renaissance_personal_apothecary_perfumer_herb_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60cd400ecc7dab340edb9dfee06fea6f3a3f8ea1b1d4a3ecae3a65b8e4f3954e"),
		new("item", "renaissance_personal_warehouse_dock_warehouse_key_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1835d7c9cd235a7419fa446bc2a49ada387ae633f146fc3903d0cc11d353e668"),
		new("item", "renaissance_redsea_leather_highlandcloak", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9dbe8d6b1cb7279dcb6dc93186e89ab1ad89f2a1673f067de2d03cbc7cab41b0"),
		new("item", "renaissance_repair_rough_medical_instrument_repair_kit", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8ddcb68d5335454536c3e6d6894e260832acd93c34289c917c32ed2d8f7ff66"),
		new("item", "renaissance_science_horizontal_sundial", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "253442753b5382253cdf5b862fefaa8b5197d91ca4ee272acc3dd6c48e1b7602"),
		new("item", "renaissance_seasia_split_riding_waistcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3bc3de6fa5aacc18714fa84bd590734fee5377c00ed170bf95cc196f489cd4d5"),
		new("item", "renaissance_shared_clothing_neck_kerchief", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd06bc1bb5668fc8f8507f83ae64c354cddda1e416295c238a1bdb129a1f0110"),
		new("item", "renaissance_shared_clothing_quilted_nightcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "378922cf41beea8ba299aeaa839505754fef6bc2468ca079a061e0fcfa226a11"),
		new("item", "renaissance_shared_clothing_sidelaced_townshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e2750bce3696571b1460681ade034622405bee26a8d43473c80dcba0d60d770"),
		new("item", "renaissance_shared_clothing_tarred_canvas_deckcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0313896446e6e04c291f5d6487b460496bebe3593eed38c1892f8566261e9cae"),
		new("item", "renaissance_shared_clothing_wrap_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "070e4d5a8049da85bf203d47ab82cd53503dd69f3e6deeeedf83a7183312a4c2"),
		new("item", "renaissance_steppe_short_split_ridingcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b441b672e1b6702ba397e061b80aecfe96469f5e6ff9c3ac9549393ce55ff8ed"),
		new("item", "renaissance_trade_ottoman_bazaar_perfume_casket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01a25b347b9b705eb608180cf9c70b505b7fa43767bffff17e62a111dc785c8c"),
		new("item", "renaissance_trade_ottoman_bazaar_textile_sample_coffer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b9240a6cd629d81ef34e67178783b73d72eafbb22e3ec48dda486154b1d6993"),
		new("item", "renaissance_western_fine_latchet_shoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2c59e06072d2ad323739cb996602b90be7a9fb876f6af5af1ed75611970083a"),
		new("item", "renaissance_western_hardsole_merchantshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bdc2de4bdfed5541c84be9f312b97c8913f30b140e88d46c018f4a9c5def997d"),
		new("item", "renaissance_western_high_neck_bodice", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4168ad9cc389aae1034482b34b98d114b63922c76b21bfa085d13bb0452ea3ea"),
		new("item", "renaissance_western_leather_jerkin", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "237e6f81cad2ecc9a0370061caa41011e3a6b6bb94a15641043a637f6ef83da4"),
		new("item", "renaissance_western_peascod_doublet", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed1dd7173c4c2ab0289551ae56d95cf6196c7ba6dd277bc1369e81fee053354c"),
		new("item", "renaissance_writing_sketchbook", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0bc34c3487629a0096f66f0c7f7a358e20152e4bbf84287685d08949e0df3846"),
		new("knowledge", "Ancient Agricultural Processing", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5bf02e2b84189d3d6d5ff10cda9fb02a5468763f57866755b52d7dc70dd8101"),
		new("knowledge", "Dairy Work", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de2108b0eed2e1abf82fd2d677ae44feb63d9bdc6a7187eaa818927cd3c38081"),
		new("knowledge", "Egyptian Household Crafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b00959163fddf3ee3bc269ba328659bc5a4e0a1dbae47292354ee1fcfac0cfc8"),
		new("knowledge", "Punic Textilecraft", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d65aa6b651f98fcc21346e42491637a50a85276aaf6cce1a4076b291b8652adb"),
		new("liquid", "Batavia arrack punch", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "124b3b5859ca041c381c4d4c18db3614c92ce1fe2bf5b75c507d3d848da17de3"),
		new("liquid", "Japanese whisked tea liquor", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f36b4ed11bd6cffba88ed414330685228e59515617538c21325fbab3efd78af4"),
		new("liquid", "Joseon omija-cinnamon punch", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4159aa0a16a1700be3dac1821a340636ab9fd78eb1b223c5ab421ffe7f140d81"),
		new("liquid", "Lenten almond draught", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d2e416ac9eac35e63811880d5e1d82c2af91e9f30d7b609917cff677909876b"),
		new("liquid", "Ottoman cardamom coffee liquor", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb62e2ace9a5092d5d124309b8493628f5d61f9c29b0001254ad1d73d7e94039"),
		new("liquid", "Vernon naval rum-water", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "50ce48f38117acc44690b3c9cb2d7f5a280ec7de0b736c95b16cf8b1adccdb9d"),
		new("liquid", "anchovy-lemon table essence", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fa0b09eea5c332ab30b253bcddd0822ef97c1e4bdba9f83082be8ceec318bd7"),
		new("liquid", "honeyed grape wine", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c37e2f1430ddf62c3ffe11687bb8c9081f25a301021d2e5c131c7386187e1bef"),
		new("liquid", "honeyed pomegranate table draught", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff9bb2eae0a2308939a3bbd2f2e57ba706faff2d480a6771ff1b09631702b9d9"),
		new("liquid", "marrow-rich broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a53f230ebfa0a068f434e011d8d69a9de2875360600d34aa28b455d32b9ebd4"),
	];
}
