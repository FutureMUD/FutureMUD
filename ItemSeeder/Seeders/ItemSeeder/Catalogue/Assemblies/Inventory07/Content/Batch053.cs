// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch053() =>
	[
		new("item", "medieval_tableware_shared_mediterranean_painted_table_amphora", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ad82972446e1424a07bd7d7d6aa114d89ef622211d66edb60effb0b61cf48e7"),
		new("item", "medieval_tableware_shared_northern_north_sea_ship_carved_drinking_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "775fab5113244fc49e88bb517d74ae29fa29ed170d9c03a0df749c32e0753e2e"),
		new("item", "medieval_tableware_small_cordial_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f4ba219527d221a36ff9338c6ce44e743229eef02d63de493b48f3036e83ec3"),
		new("item", "medieval_tableware_small_table_amphora", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "37f8d38a9a058aaa2adc47164cdd59e86408d604bbcbee17e886e615d65aaccc"),
		new("item", "medieval_tableware_stoneware_bottle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "da2fdae5e180ee1b6620f1e8a97d7c98ec233243bdaeb3a83836df6c54206f10"),
		new("item", "medieval_tableware_two_handled_serving_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "12b4fe6b0e7d28c876b4ed3c9239f0a094bdd7ff457722c341ff6409f5930c8b"),
		new("item", "medieval_tableware_wide_table_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "08c9a4a84a284209a9b8f829654c24e5455e7a783f36e8dfca070e0e5a8717cb"),
		new("item", "medieval_tool_armourers_pliers", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bdfb0429f18773d34c45fa5acf8799bce4c820344f77b99f49e3758bea36e04d"),
		new("item", "medieval_tool_basket_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af588e70d3a0d40441d1757bee16e1edd0475769ed154c89936e10d631c213ae"),
		new("item", "medieval_tool_bookbinders_needle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c25e16620fef5ec3dbe7c24c005bec4603224a17ba2a1b099e7ea0cc079aa8d"),
		new("item", "medieval_tool_drawplate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bec98bcac3ef4eb2f2aa1e0fc691d1026c0e9296c294fd15672c4767441fd68"),
		new("item", "medieval_tool_lay_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24e61fdf264f1dde39da92b2aeb89be4913e2645e90cf9560dbb46e1c61218ff"),
		new("item", "medieval_tool_locksmithing_fabrication_kit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b408d78392df13d53dfe13061554de4a4d0201d3c488bcb1e512df4092d46b9a"),
		new("item", "medieval_tool_marlinespike", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "40ed12718d987cbfefda496c5cc245fe94a7f2e85ccb124ef3acaab8c8fbf3b0"),
		new("item", "medieval_tool_mould_and_deckle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "423bed812814e265aa4d9ad5a7933eb8f1273589a95368ef9a6fe3f60f2aa918"),
		new("item", "medieval_tool_pontil_rod", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe19cc2d80dbb48fdbc7a90495bffb82c2513f77bf9931b6b06bf42aa8588ff9"),
		new("item", "medieval_tool_printing_baren", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c9d57bbacd5bee9f885fb6ef116ce761932ad6a77c98122fc09c22115377d94"),
		new("item", "medieval_tool_reed_splitter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "86eb78895397a6b0169e2e8c94ac351fa1defb34ba5120bcfafea9af3e0f7d90"),
		new("item", "medieval_tool_rope_top", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "adbab58843388e72aa6cce520183c28bf19a5a1bf14808976889ec9e96b4cffe"),
		new("item", "medieval_tool_skein_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f3cb7e12cba977c4ccd474aa47258c86668b20295bc95f1371451c13bbf213a"),
		new("item", "medieval_trade_brass_spice_canister", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d27fd0feb638135a186751e5ba26e75626306f182e5713d3cfa3df41c205264b"),
		new("item", "medieval_trade_candle_stock_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5cfd9ba829827274cef92f2170ddd33989ccce795cb2437938d10d171a36125"),
		new("item", "medieval_trade_cedar_trade_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7151b0348e1ede2acaff1e27bb223693a5cc79d586aff740ca5140f29382cd14"),
		new("item", "medieval_trade_cooper_stave_bin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "99318346f791c5a197cb77b22254ad591858d3174d0ca39d0d1764d4ce25b886"),
		new("item", "medieval_trade_linen_tally_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "48348cd7c4ad6ab4276febe6c84cf7279b0ad73d9004b70d15c6f4f107ca1db2"),
		new("item", "medieval_water_mediterranean_marble_bath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "86856f7b671ae23b22e96eea5de2305682129b83933eb83be92a739c84abb051"),
		new("item", "medieval_water_river_wash_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ae7c6fb7c81948557544850f8bc89f763511ac2b82acd837ba94b375c8ba759"),
		new("item", "medieval_water_swamp_drain_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5533e40a00a39d564437358716c63ee376837462fe26f939ca59adbdb8cee12c"),
		new("item", "medieval_water_village_hand_pump", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "113261b5be26338d4a99e06c6de765d362a8686b7d43729a85ed32e397ad0b6a"),
		new("item", "medieval_wool_dalmatic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "815bb141e2a2b5172b51ae661f06bcaf1bacd923057a4bbc850a6909bb3cc2b2"),
		new("item", "medieval_wool_hangerok", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8f2a0e1a34b0c905d314b832e8ceff1b7efe4c4642a0d62d31c1834a71def7b"),
		new("item", "medieval_writing_blue_pigment_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "efc58c0384f4f341a074442c0af970678b07d9ff85741f090d320d7927302b76"),
		new("item", "medieval_writing_clerk_writing_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6303216b79964117bd7d4483054a4f5d7d9871564149d0228495dd2ff07cf2cd"),
		new("item", "medieval_writing_couching_blanket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad4a1036f2ce249f8a2c6339bfbfc896b201730cbd7363598e5df72364bd2fd0"),
		new("item", "medieval_writing_east_asian_poetry_scroll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb66218d23f2a4d6c3f2a1254d2f67bf3c2517f0a4d453724fe2b7c7066a99b3"),
		new("item", "medieval_writing_lacquered_book_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "28c699a88edcb9344c7da36eb5ba33cd1d5ef7b58a079b6cabfbbd43dad94d31"),
		new("item", "medieval_writing_lampblack_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a94ac2f2c929b9afa7a8f19d7c29e1e45f93decfc383df11d31e6027a8d11c7f"),
		new("item", "medieval_writing_large_parchment_codex", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d7c1a1b558a1b4a4771ddceb20bebb01d251345b3754ab6d1465eff67c1f5e3"),
		new("item", "medieval_writing_leather_scroll_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f414ddb407109e6ae9b518c3108f4d34fac0bdb265fc7c1e66cfb52c1aa19bc"),
		new("item", "medieval_writing_locking_deed_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6941e99df2b903fb22589130846cebfbb54cc08925109b2f13f2ae7ea1034619"),
	];
}
