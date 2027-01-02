// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Papyrus_Scroll_Surface", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3079f03bd52c228f59d64f901c9799132880860e0caa29add29dd2d1b03c57f"),
		new("component", "Antiquity_Parchment_Codex", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1189f0edfdfa982428d1e233a38c82919cd3a05433bbaebcea031ea40e83273"),
		new("component", "Container_PreIndustrial_OpenBasket", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "35c0adcc537c0ec33435ecd36738a5f3d5ed9dbf09c5933bf89d0f1d5d28653f"),
		new("component", "PreIndustrial_Warmer", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdf9549dca54e0344966866e70dc27b75dd41746b0a1f143a68d3d480767f8a5"),
		new("component", "PreparedFood_Antiquity_Bread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9ddfe928feead4363871809cbd847f1960bb3f92e5b977f767c9701ffa03949"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_minced_tongue_sandwich", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "05456d9e94ff9e357c8b6f72ca63daf3fb93c3fd4e2096728e9790c50b32127b"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_naval_pease_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5de14fcb85a6b9628779b0ed409e6e6f06a520f8e7634b5a8b1f214ab4c9d84"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_yorkshire_batter_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e1e2cfcc1d395b557ebf1cd70b1acb7ffc72b694c0b9d2ee395bece9fdc0b6d"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_caribbean_molasses_tamarind_sweet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fcf3a45cbaa5ccc35e98103529134d01f283015a920db7ba10fd21470e64d09"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_company_ship_curry_pie", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "67f822f706f119804bba0285fa8533311876e0eb5efb7984cc05bc37a7397abc"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_bechamel_baked_fish", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "198d33369a0abcb3ffd62bd8dd937c59a1286c73272f0271bdbe20a307562348"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_entremet_spinach_custard", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fed4dc93fdda6588184ca65c420646e2a6eeadd930d4846945a9ad12c1e715c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_goan_vindaloo_like_pork", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "95a7cddb64a1ae9babcc445c18d54a9306c8d63df06cac0b747a1799eb8e8188"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_louisiana_african_rice_fritter", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "166144227bd4bdcc5dcaccacbaf84bbcb055538cd2bd351efb279c1e05d7bd77"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_hunkar_style_aubergine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "89cc95fc76c48cbac1a8b6e944ba2bce835ef19de4023b0138ffc8db59834ffa"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_beggars_chicken", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7b34e2ab007392b5e8d0209808c976e017b8eb107367e65381ab05e5a159c55"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_chile_oil_noodles", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0c3915f0735cd8ffe6d5ca80b02241ec87193bfc6d51768d8d3648475e1240e"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_tempura_assortment", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b471eca3f6f0d9d65f3c4232437527c10edbf573e25a4ae0730d961a74891ab9"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_viennese_coffee_house_nut_crescent", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f169d0555be0fa790987f3e19d53d510eda9b666f6fd1a256be9c0f1746d46e"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_layered_sesame_pastry", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e13765d5206e3c3105bfd6abd5c6099128235d90c65a3b463d481392c2594dd1"),
		new("component", "PreparedFood_Catalogue_medieval_food_egg_and_fruit_fast_pie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "31323eaf389706f9307ef7a954f820ccc4baa16d7097cd51bdf8985cc24989de"),
		new("component", "PreparedFood_Catalogue_medieval_food_fish_mortrews_for_fast_day", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e14988c74566b406512922b8646f1e4b3d52bbbbb91ec28fdae1950368a1bda8"),
		new("component", "PreparedFood_Catalogue_medieval_food_galantine_of_fish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fae09f0179c706b26ac03ad8828543ad0b46424cad7843de9d0ed38b1cdf7133"),
		new("component", "PreparedFood_Catalogue_medieval_food_itriyya_meat_broth_noodles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e95be38b8ba4ceb170502c89a3003c00caa208c6f7288e6bca985c8194d1bc7"),
		new("component", "PreparedFood_Catalogue_medieval_food_judhab_layered_chicken_bread", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c5b073774cad5c33b21d3f7974987d3dde0ef0878cf78e78d6baf00612ba622"),
		new("component", "PreparedFood_Catalogue_medieval_food_lenten_almond_wafer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "111587363deef2fbdd9324a0b0286fee21e5538984c28d57cb61d958061e4542"),
		new("component", "PreparedFood_Catalogue_medieval_food_monastic_fasting_pease_pudding", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "07581d4b07bab8ddc92ef5f2cbd93399017632c9dd35d017a6942231e6254a19"),
		new("component", "PreparedFood_Catalogue_medieval_food_raised_game_pie_with_jelly", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d960408d5e6b83098c044611193efcca62d659e46f2d793ec32262e8659c1221"),
		new("component", "PreparedFood_Catalogue_medieval_food_rose_sugar_preserve_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a6c57450744936dd5e82c6388b8b7a15b49462545bd25b2c3c3ba5654b79dbc"),
		new("component", "PreparedFood_Catalogue_medieval_food_song_cold_sesame_noodles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c063c973c1f0a8a3eb13ce093a980c033f2e641cbf312b009bbece994d9d9cf"),
		new("component", "PreparedFood_Catalogue_medieval_food_temple_black_gram_vada", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b12c5804837bd831f10c6966c90f0534e62d94139b2293370f22df5165423c11"),
		new("component", "PreparedFood_Catalogue_medieval_food_west_african_honey_bean_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f00bf6a1dfc6042baa221d5e2946e78eb8103ce9dff7c150c698909b580b52ef"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_apple_filled_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a222e8706d648d7f8115b4e0ab731bb0ace809f8ae738a8084b8c5797ea2c82e"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_apple_fruit_paste", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "329231ff67922ee1a6253d5c823357cf537600f5d5f1ae439aa4d32a4e21120c"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_quince", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad838d09444312864f5a2a1564615c2546da26c061acf1f0b3f2cd3d96abc138"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_yoghurt_dish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ff36bc40764e96ba71d3748f048e627ce2b9959a825084f0720300ecc35a2f4"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_vegetable_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d5e066bc67f5e7ee2514ab81feac187817242ba6da2e3cd0532949b93a782ec"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_cabbage_wedges", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3475c08021516a9dd920e2b345c65513bcf26d42cf236995815aa83ea528f6e8"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_chestnut_bowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2db7dc88bff63b6981684c9d683f62df05bd7811f5995a7e1ceacb4caa364e3e"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_braised_leeks", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac1840f0f6694f9086b1e338dd451dad6fb1e9b8a556bef9d515c2ae30c53442"),
	];
}
