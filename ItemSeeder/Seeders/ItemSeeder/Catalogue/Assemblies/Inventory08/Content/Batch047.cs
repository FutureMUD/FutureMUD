// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch047() =>
	[
		new("item", "industrialised_weapons_police_military_0251_portable_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ae2f213be71b24b7cdcd9be63dda4deaa2316dcde55652a9f79d5d24ad99f05"),
		new("item", "industrialised_weapons_police_military_0268_workshop_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "39b0bf2e5912a817e1fd5ead1a6e9479042091dc19c1ef33f46e561985c9303c"),
		new("item", "jewellery_agate_bead_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "edcaab103fbd3c9855ba489047097938e87dfc102d18cc938f0205f884ef898e"),
		new("item", "jewellery_bronze_crossbar_fibula", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "74be3f6009308e9bbaaa166cc0adcb49f4a0f7f78d331722f7dd5be13fc288fa"),
		new("item", "jewellery_bronze_disc_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6726e40446473dcf644638a38283437b127fa60b4414ab6a2b01cc71b83f9122"),
		new("item", "jewellery_bronze_dress_fibula", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9c9f7a9360fc827087e1d27b030f0f2b272e78d4da071940cf1be863da29e47"),
		new("item", "jewellery_bronze_wire_drop_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "876e1620613dc8b2fa5e446a86f9cf13818e983bf3dd3987f76d73f0ce18c725"),
		new("item", "jewellery_gold_carnelian_bead_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b12fa69654cb3de734431bd9654d2f717daf9f2b10741eb7d140da6922910531"),
		new("item", "jewellery_gold_crescent_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb4a6d2a6754f04b91cad13ada46f88325b2375ea759ac6897325ad3ef24b77c"),
		new("item", "jewellery_gold_palmette_diadem", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9082febdc93fd4ce25727462c6ed17f7657e5ce2a9acefb2a28c123dac336ece"),
		new("item", "jewellery_gold_rosette_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4fc45b849a450284ef1d23c560a9167d7212c062223c840e8e80c32b37591c45"),
		new("item", "jewellery_gold_rosette_sea_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "18c680a6d108ec552beb075f965ec5ae0d94dba7d648bd372eb79720bc005487"),
		new("item", "jewellery_red_inlaid_silver_torc", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b74c9434a9cfbde8b976c6e69165c02624d276c71035ec4331d49f15dde88c4d"),
		new("item", "jewellery_shell_bead_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "66afc2819138d77c19665e9b7e2f9122dd589e7dbafdf4657833f9263084c735"),
		new("item", "jewellery_silver_bell_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9436f69050585e5e372518810151db018a11a279c6b7ca0490eeb8a3f47b1303"),
		new("item", "medieval_buddhist_travelling_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "255f8ffc5545dae7c0c52759902c625f1d523a40aeb117d40894eca333864a6c"),
		new("item", "medieval_decor_checked_wool_rug", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e274065ca2140454f202918321fb60aaabb8792d516a2d45d3dadc35abbc51e"),
		new("item", "medieval_decor_east_asian_porcelain_screen_tile", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9dd24198f4df7cb8b5045b2b35c944552fc8b0ec7199f7c0d022c1aca7c5b866"),
		new("item", "medieval_decor_hemp_floor_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "353071dfa2febbcb9acba14161906552aafc865fb308c84e8c2b80af8fce38a1"),
		new("item", "medieval_decor_linen_floor_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0fb4a09a09fe06d1abcb1ed996dac869c7a16fc22ad72d7d364ba559e0306e12"),
		new("item", "medieval_decor_room_divider_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ed9731ced5f250e82a637a5002864230f135af39f2a25cc35f6cfe3e2fc26c2"),
		new("item", "medieval_decor_south_asian_painted_wall_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bba705b222a38f643cef2f6ea12648dcd5138c596d6300b3e87616cc9ad54c7"),
		new("item", "medieval_domestic_alms_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8ab600cbd978dcc91fb12a2c128732fbc61174301c8dc930edeaf4a799ed2db"),
		new("item", "medieval_domestic_candle_end_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "095d59f986eb1e38b6d15ce8a88c5fa9a35dab05c8bae45701b032cfd1865d32"),
		new("item", "medieval_domestic_cedar_bookcase", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca48855b61f668eb952ccc23e2cd914ae0d3ba27a7abc1eb060f1792ebfd135a"),
		new("item", "medieval_domestic_cedar_cloak_wardrobe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "00fc5b772be76d6948e7877647c51af84e756006e8556ccd262db8fb3518b000"),
		new("item", "medieval_domestic_childrens_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "52cb91734a0e550c2cc9803ed3a4901e334df2e30bf4b197824f858f85784c30"),
		new("item", "medieval_domestic_clasped_tablet_wallet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f00e987af57d85c787db2ba7578c6db6ea0315565eb0898d4b352ce1f016d39"),
		new("item", "medieval_domestic_cloth_scrap_basket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "76b8738b2c88a330af00298e415e4b466758539b6b0e30fe37cc2b5b9a8449b4"),
		new("item", "medieval_domestic_cupboard_hutch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3ce171bfab1fa64b284231dda5cc768f510d2a08bdd3ae3f01f575d8d869c46"),
		new("item", "medieval_domestic_double_strap_waterskin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e720f4a9d97f870d59f74fc7d0769b59061d9cbca783f8f1b79374764e7ebf87"),
		new("item", "medieval_domestic_fleece_lined_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba3897c1f528118c776e9d41568abfe02d3cf9a0e945ba41b2837a0803012e91"),
		new("item", "medieval_domestic_fruit_basket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6196362ff74236db6e0a3f2349189cda9666b4c305935cc4b151f95af155656a"),
		new("item", "medieval_domestic_horn_powder_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d06237cd65d37d8c8119b791e52cd2aa52182dd2a8729cfbb51b7c0b06eea20d"),
		new("item", "medieval_domestic_key_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0964f3ec33d5e1707fa86d7c8f382eb0de884ad25568b27e5ca6272888d0e4ba"),
		new("item", "medieval_domestic_kitchen_errand_pack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "45c93f02761e2737fe4150b642ca16fefe2dd8f31c6f9565e7d7ea057c82175f"),
		new("item", "medieval_domestic_linen_press_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6581034a80841f373ddfe7c49c8dfaf0a820c5226c322a50d303865e70b72298"),
		new("item", "medieval_domestic_linen_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff01a7c744addfdc3648873d31f4ce9d1e38b094c53b14d279be20739886e08d"),
		new("item", "medieval_domestic_low_book_shelves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5505cb905826ba64c0cac3abdb0a1b7729a9a27b89d00c3af49d71f20dcafa7"),
		new("item", "medieval_domestic_narrow_spice_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aaf53322dedfb2422165fdd9b73f4583c7009d60547e8eb0bd6fbe15b255dd4e"),
	];
}
