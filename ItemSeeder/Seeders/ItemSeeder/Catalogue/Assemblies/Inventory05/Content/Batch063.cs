// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch063() =>
	[
		new("item", "renaissance_southasian_chintied_ridingturban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "32f1423bbfed37c250e21dbde54125d33788627e740935f191db06c9036c64aa"),
		new("item", "renaissance_southasian_fancrested_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ef99114204e40c8151fdeddceb7d5b8def98e15550a8a95422c9e31e7e58bdd"),
		new("item", "renaissance_southasian_gathered_longskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "515c36e0a61f1ec92236ed68a052d56be53b37ed5bee466c3caccbc5a9100806"),
		new("item", "renaissance_southasian_long_sideslit_tunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "11b8343b762a607aee5d0ed580ee271e0d56554d7a6e73b23a849448bb4cc753"),
		new("item", "renaissance_steppe_quilted_ridingrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2450afb84fb3b7bd94073d89d08c8457d76f223e8cea317eace4dc6ba0c0787"),
		new("item", "renaissance_steppe_sidefastened_furcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2c6d7ca8a834af355d8c3dbcc80645a6c13acc8fad9aa0780571c47fa3355b7"),
		new("item", "renaissance_steppe_soft_highboots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d593c5b8e6dc6d6e9bdb732f82f45dc2a815f9636c6a3f5cb624fb2ebae2ed4f"),
		new("item", "renaissance_trade_civic_guild_civic_till_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e434b6872a82f8800978ba7adcb52355c463b4f603082bb6b98e8f7fe5e4e61"),
		new("item", "renaissance_trade_elite_household_portrait_casket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "34e3ae7c1024ac465fa84ce43a1f0fcb8e6c24cd0139192f35e649558dbbfe3c"),
		new("item", "renaissance_trade_mesoamerican_market_shell_ornament_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e581eaa5003ff6bbba42d366537dd3e3425ff31f93b236576791f7df532b8826"),
		new("item", "renaissance_trade_sahel_redsea_indianocean_ivory_parcel_lockbox", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c67cee65d258f9caaea8e70d50ba9d9ee15d2fad12cfd1f4c399776895ee2750"),
		new("item", "renaissance_trade_shipboard_purser_pursers_till_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f15e556fbc552b984899ce9564b1aa88164ad9768ec40da5dafb7f134a806e63"),
		new("item", "renaissance_trade_south_asian_merchant_cash_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac3ad97f4bf7ce542fe92f8584a71c5f06dca83424069b79cce7f06953974119"),
		new("item", "renaissance_trade_steppe_caravan_coin_weight_casket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "33acb03fe92fac60073832aaecf79680bc3ff6042fbdb79ba2bc5f496ecb5979"),
		new("item", "renaissance_trade_tavern_inn_cask_sample_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0759384f50c8c20e451dfe1e031d7083598c21f5ba724be103e75a6fa987f61c"),
		new("item", "renaissance_western_full_circle_cloak", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "74cf73232b1bfde2766a70085f40518857b925854a1187a753810d04e5e36cae"),
		new("item", "renaissance_western_open_neck_work_shirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f2505d2d36ad122c418f77dcc7a27eaba86f2583577403aa50358e5df3f41ab"),
		new("item", "renaissance_western_paned_trunk_hose", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a02b13f31bd8338d29f59a9975bd33866020d2e111adc4b72c14bdeb30b52e01"),
		new("item", "renaissance_western_sleeveless_doublet", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "da60b4903a1b19c821731619affbf7b51803c3333661b4b6fe6a2ea729797c75"),
		new("item", "renaissance_western_sugarloaf_felthat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8cd9fb2aa758b17db4e7bb37ad7e3ed9999cb16ea6c1d377bd81929353932cc0"),
		new("item", "renaissance_western_work_smock", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc5c693a1707424de510adf3c7cced7cd53ad6a897fcb2f5d546e116d56a6939"),
		new("item", "renaissance_writing_seal_matrix", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "62305840591ca9d8da9c77dfef59d74a846dff9c5d72ab8c177c7d43bc7d16cc"),
		new("knowledge", "Ancient Weaponcrafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "63cc017dbef760d78e7054be81437b9d9ba29065296066167e2f439986f82703"),
		new("knowledge", "Antiquity Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a033e0b46fef80fcba7e4e5ac28e42db6bab6e3a289d46e885e12158c52a5e1d"),
		new("knowledge", "Carved Smallwares", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d405559db2ab90e017ea7bbb1bf7c370d417c868fc9fff958d88c0954a4a1e33"),
		new("knowledge", "Celtic Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b31a54aaca3b93905ffdc056543a166c5997f6bf2145c6b312b73faeda26877a"),
		new("knowledge", "Devotional Beadwork", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c9ce0c882f6db67e6f1901950932cd9915c19731af34e38af98d2f18b0fcad7"),
		new("knowledge", "Fine Metalwork", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "352808443601d8427dc20fa4e4741e684f461e2749107732264bf90f0e2d057b"),
		new("knowledge", "Hellenic Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3729ad785d3781e49d11f0e691450a8d27ab5f00b24d17b09c51c4948a39bd61"),
		new("knowledge", "Italian Banquet Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "97d9d815675a802442e73aa065041eb442a79bd25e05bf57aadbca30d7c9a724"),
		new("knowledge", "Italian Kitchen", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9dc61433bb1e53ca4569b3474836233fcde852db94d592436b79836dd9580b5e"),
		new("knowledge", "Medieval Repair Crafting", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6cb7f1b300143098e9652bc293ff7b01e5946ec6fd5d453c19ab7bd4e79de81"),
		new("knowledge", "Orchard and Vineyard", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b999434d9275537cec17256b7304be527770afca7894084e5cfaf50fa2731ab"),
		new("knowledge", "Sorting Trade Goods", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad7f8bf5ec650796d3c0f5ad4265f553162f43c7fa08033fb15498bd4709148b"),
		new("liquid", "Ming fermented-black-bean cooking liquor", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "52ba38afe77efd267f78180dd3d0074645950559c817ac952b9608bd07239a4d"),
		new("liquid", "achiote-red cacao drink", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a33bd2900ab35bb93feb021813198b12d2c9d4cbce5f4fb08f34f73e9bb8941"),
		new("liquid", "ale-onion pottage liquor", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "53a04749a2cf92c06dbfadda10683b34a1175bc7a368611df29b4cfea68750b7"),
		new("liquid", "apple reduction syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1046f1701002ae17a182229255f2b52b835203b6323aede7a7b2219703a1ddb8"),
		new("liquid", "apple vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9ea3fc4dc0966dba8d1ef0419868b4bd7908802fd46a78c15783171e4606648"),
		new("liquid", "barley water drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9faa0004f2eb29eb18525b051ea328bf64ab8f272d46302fe1a0a1b300d47d4d"),
	];
}
