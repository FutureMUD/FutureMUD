// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "medieval_heavy_checked_wool_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "37ab9aaa3602d98a09434c27b012b978747b610677c30bc246fb3f24d385b6d7"),
		new("item", "medieval_heavy_wool_brat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a1bff935edb8242bbff49dcc68d82f0f42c4e924c12edc9055fd193cfbfd057"),
		new("item", "medieval_heian_kamakura_japan_cypress_low_storage_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "345c04043a4f630754f05a78c0bc63a169ed5607bed80b95119bd370a10b5d09"),
		new("item", "medieval_hindu_floor_offering_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c768f31960a7e8f6fc743b99043fa306ac31f13f42bd545ae6859c9750c67ff4"),
		new("item", "medieval_industry_stock_poultice_stock_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2ec1af2c4e8cb35784e116d104d313bf4b9ef9987c88ade514d9a9c522889f9"),
		new("item", "medieval_industry_stock_sheet_metal", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4919b1a394bb5e9acbd8dc80af4c0ef5ec305a90d594496547b5807728e8f88"),
		new("item", "medieval_industry_stock_splint_blank", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "120fce1cb9479fbb94657ce87f15b920e068e2944701c8fdd2a08c833a93958c"),
		new("item", "medieval_irish_gaelic_hide_bound_oak_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "44163bddfd326e62e4f7d09ecd2c6ab4e5646edf0c639f9c58904dc0a20aecc3"),
		new("item", "medieval_islamic_folding_book_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe6b6440d894a163e9ae0553d2f8e46f8cb9640080534e9f2355fea1e8fa7b15"),
		new("item", "medieval_islamicate_courtyard_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b18c69e858847c4f4233bc42f4c7850cb2f31c34899887e658ea84744af7dcc9"),
		new("item", "medieval_japanese_kosode", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f9378ee1182db6ef08e105bd7d4bdd24fb00de1a5af6ab92bee3ed4d5df9bfc"),
		new("item", "medieval_jewellery_badge_pewter_household_badge", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "da5e6d682b5fc718dff587de9ad51b0b52dcc20506555bd0ba4a850dae199dfe"),
		new("item", "medieval_jewellery_brooch_finish_brass_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fb87d1bcf522914e7c7d6059bb07b53731eed250cf764227b572f1451f0bb12"),
		new("item", "medieval_jewellery_ear_pair_of_cowrie_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "17a8930f86cdf4d8fd8820d980f145eb76246f2a3c383764766d358c6883c804"),
		new("item", "medieval_jewellery_ear_pair_of_enamelled_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "862ff9bfced44705e64ef659094008804036185030bf5c7a493b31677bb67b2d"),
		new("item", "medieval_jewellery_ear_pair_of_gold_ear_studs", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "db0640475eacce2a6d77f4de7794a4aa99bb1d7b76c3289a4381afb6c9545c7c"),
		new("item", "medieval_jewellery_ear_pair_of_gold_hoop_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "32c578dd89de9e46e16d0770de62e2034e6f8a3a1cce8906f2c8e8c72127c575"),
		new("item", "medieval_jewellery_elite_garnet_cloison_like_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c80a29d303504f2a3d91b91dd05c6ff9e9402dc7ff8bc6abf31ad40c37be91c"),
		new("item", "medieval_jewellery_elite_jade_court_hairpin_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1abcd626512f78d942108bc171c12580dfd1d74f4d46330dddd8e9ae29b4c76"),
		new("item", "medieval_jewellery_elite_royal_seal_signet_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a0851a31f55dd6ec48bbfa3c14c6e27ff5312ce557e9488a8b53be828b7f789"),
		new("item", "medieval_jewellery_garland_dried_ivy_wreath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a89f74e58b4f57f2ec1911aec8ba7cec3f6cc98e12865012a22d2204c781fd02"),
		new("item", "medieval_jewellery_garland_wilted_lotus_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_lotus_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "afa8f8000355ea02bf59662cf7a92d2c1e4b001a91446996aefea3ac0107976f"),
		new("item", "medieval_jewellery_head_enamelled_diadem", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "380aa558bc91697fce8c67eaa12a2d136ed2e92e4ddfd19e87206f800ca3d40b"),
		new("item", "medieval_jewellery_head_gold_hairpin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f6eba9f2224ca837e394f0a30191c2838a08e534e727f9e60d946cb8620e1cf"),
		new("item", "medieval_jewellery_limb_copper_wire_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80af69151d3a59081cb7726cc4a387442c56f2fc7fa75ed60f53eddab8ddf2d1"),
		new("item", "medieval_jewellery_limb_coral_bead_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c4f00cb49a8296f2eb0ebe248c2b1ee00c70f61bb090a320f12d9d6163d3ed2"),
		new("item", "medieval_jewellery_limb_coral_set_armlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "daafd4c98a798aef03d68bd7ef69f8612481bcfa85a2ac403741c527ec77dae8"),
		new("item", "medieval_jewellery_limb_gilded_bronze_armlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1e9248f8e64965af8ac4a3864f244b22e234fa5001decf1d7f466524df632d4"),
		new("item", "medieval_jewellery_limb_gold_court_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "279ca0e0586fb8479f194ce40b5f6c2dddd1987dc4e6c8ef29fcb94dbf7f43d6"),
		new("item", "medieval_jewellery_limb_paired_bronze_bracelet_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "05e408d9eabb07db443aedb0d6fe5acd92277c91801714fdb6931685782d4524"),
		new("item", "medieval_jewellery_neck_carnelibead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "52400cd3d5bdfed2891c82e72cbfb1ebf39815911ee838cee9c975cbea278d5b"),
		new("item", "medieval_jewellery_neck_cowrie_shell_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5532bf9c7049218066cce94d265116e3e48e79776866302d09a07d5ed6726c4"),
		new("item", "medieval_jewellery_neck_jet_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c504abd58bb6a12d13668d1a6ccb4bfcc48a8e2e55150bed911fc17716e0aefd"),
		new("item", "medieval_jewellery_pin_long_brass_veil_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "866dc7bd238cbc444b38cf32d6018d53a0e6dde2ce7d006f9396b8ff6b3de7ea"),
		new("item", "medieval_jewellery_ring_agate_bead_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "df9ebc4805de19c562bf27543833268c1d1323ac6f2500f3f7d4459ae621ac68"),
		new("item", "medieval_jewellery_ring_double_wire_silver_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "541b5d4fb90fe577fb928d23a992cafef6d8c1873bea354f1fba64f87e8bb862"),
		new("item", "medieval_jewellery_ring_jade_thumb_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0d16cb74baad4282d6ce56c937b425929ee16eb3c8cd074c17d4a881e3488bb"),
		new("item", "medieval_jewellery_ring_motif_silver_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9564f19f28952d7dfc285b4960d97a068ef116eea934ab409bbffc627d2b5158"),
		new("item", "medieval_jewellery_ring_silver_wire_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "51d6817741b6b9ad77e6807aba8a1e424bf3f6952639e9b4cd5b832bf6473202"),
		new("item", "medieval_jewellery_ring_sterling_silver_band", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0d336ee4de30a10413fcf02f2c544f08901d2c12f7f0306f02184b65c8967fe"),
	];
}
