// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_heat_bedchamber_ember_pot", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb0f66f6693e3a2aa01fa6cdc13e3618d88d576dcdfbf0196425f8d08acf22d5"),
		new("item", "medieval_heian_kamakura_japan_cypress_document_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "75607576389e3ee513650f7e0951b46aab590d344a0525fea5a09867255d228d"),
		new("item", "medieval_high_leather_boots", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2af3d1a03c7d4ce6cce8c2ae20115c543e6505f959ea20b1e58b044c4d1ba22"),
		new("item", "medieval_hindu_multi_wick_lamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd35da777684d1522748c5dc447988b6301a913bdf2e029749a76b0c3b4e1dea"),
		new("item", "medieval_hindu_puja_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dca58ef500a1fb45145e6378d1a091e31950004a2e8de2d73fad564db315e749"),
		new("item", "medieval_industry_stock_armour_ring_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "291f61130d42b63a841be2de5a0a4c7f6e5386a2767dac61fe1ae0d7b7fdc47b"),
		new("item", "medieval_islamic_reed_mat_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d18b5cde692ff58b071e9f867586bddd7791b41ec6c2fc75169797d996d00ec3"),
		new("item", "medieval_jewellery_badge_gilded_bronze_badge", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7459a8196c344c99f83fe24627974b0b2198af6c42860dc2f6ca96428a8aa1c6"),
		new("item", "medieval_jewellery_brooch_brass_ring_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "537b58b929b7af6eddaae461b16f593a407f5461816fe2e663ae3b0b7e00c4c8"),
		new("item", "medieval_jewellery_brooch_glass_inlaid_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "56ab49fb7b24035cfd55f0b2442b8e41be8628e6d72eeee995b4c61cd6c84279"),
		new("item", "medieval_jewellery_brooch_rock_crystal_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b301cd51a5d0e65512a3b205cd16e5822149b4076943ca6ce964b750e0b269a3"),
		new("item", "medieval_jewellery_common_cowrie_shell_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "08851d2ce9252242d930ec21fc23d5d7e53e17b23911b592d0ec77186bfd1336"),
		new("item", "medieval_jewellery_common_leather_token_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f76ef0b902a26683ca16fa35c4fc2dc986000c598c79083ee2010ba60082bf6"),
		new("item", "medieval_jewellery_garland_dried_laurel_wreath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d9258b0dbdbcf95a502053dbe5a64d0b709f2c7995c3c113797bee807010f59"),
		new("item", "medieval_jewellery_head_silver_hairpin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "93ea9513a50ed240f3599092c436af689bc2a0e0503f2513d1d55cb3dfdaf15b"),
		new("item", "medieval_jewellery_head_small_gold_coronet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "87775634ce36eb469204b535dc529e512900b7d3a93a808c193cbdb0c820664a"),
		new("item", "medieval_jewellery_limb_paired_glass_bangle_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "57b8476094063f612f4a0a15454bc724ddf2092bb1fb9c677e8da3689e6fd14a"),
		new("item", "medieval_jewellery_limb_silver_armlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5507e043d60645c6f83daffbe3613c0b59bf1d848895e448fffcb13f412a66e"),
		new("item", "medieval_jewellery_limb_silver_gilt_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b705171d714fdeedcb2f3630663baa69bc1130f546f87526f348350bbfa71f9"),
		new("item", "medieval_jewellery_neck_gold_bead_choker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ff7d43078d227b733c98c97761093f59d3bb4f94763b9ecdee9a9acf36cd468"),
		new("item", "medieval_jewellery_neck_niello_inlaid_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fed80921fa08c65e5b6f797a17be519f3418eac294072838a766f899e93b251e"),
		new("item", "medieval_jewellery_pin_silver_cloak_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e50c80ad412d78c8e254531ef57485f2b7c680a67c14a6141675a7b113bdef87"),
		new("item", "medieval_jewellery_ring_bronze_household_signet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "59c948cb13befb138a56e3b1047c28c1e6f3d14562322e3e8182f42a8f5b066b"),
		new("item", "medieval_jewellery_ring_dark_jet_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc9d13e28bf786946942b751e428afbe7ff2b14013ebf8c3c023085921797237"),
		new("item", "medieval_jewellery_ring_gilded_bronze_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6ed136051b4cf697f5262ae39ffe3fd4a486e3371b16329dc11aa64e4b562ae"),
		new("item", "medieval_jewellery_ring_mother_of_pearl_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "67400e715dd943093468fde9f5f8210f9e88a7593a820beec7b07046c89e881c"),
		new("item", "medieval_jewellery_ring_motif_silver_gilt_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b715a8369454d534da9320c84ebdb9fc8377691fa9f9093d04dc4ae308224953"),
		new("item", "medieval_jewellery_ring_plain_merchant_signet_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "81c89101478d986006d34f8d93a46beebbbb67f0a55dd16c4e21132795a7a473"),
		new("item", "medieval_jewellery_ring_rock_crystal_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b863da61ee52f13ad2b3ef037723731773cc8e86f5c93edc16982ef00c9257d"),
		new("item", "medieval_jewellery_ring_rose_quartz_love_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "85c94997ca022fb5b740f8351939f59adbdf1fd5ff6f0170ce86adf2b3c0e32b"),
		new("item", "medieval_jewellery_waist_steppe_belt_plaque_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "97bedcbe6cc745477085c4cb78647b53c2e1cc760abd4548c18f7765591168e3"),
		new("item", "medieval_latin_chasuble", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e904563023fea48ca1d1c7b266a0ecc54c9fbee29791405b85d8f8a53d812234"),
		new("item", "medieval_latin_nun_wimple_veil", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2902bb28d5eeb5da79bba7d1327becb72c38487d486fad390967490fe755e0a"),
		new("item", "medieval_light_cup_wax_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ead868ba33f97e93864ec3d7fbf90229787926166f8be4d66c5f4dd55ccee2a"),
		new("item", "medieval_light_rolled_wax_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67436750acbc9c98998eaf5e196558b924b9d98ff75a434b382d14a241d8526f"),
		new("item", "medieval_light_rushlight_holder", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac6a91801d651003c80551101c9c47e6ec536b6846f4d5398187a0cf69720aa8"),
		new("item", "medieval_light_terracotta_spouted_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9683644feb1d2bf724e0a5c7094155837376741876d74423cb6b4c21dd066341"),
		new("item", "medieval_light_wrought_iron_oil_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb9f6938744d682792eb05e74522fe4bb61ef696fc1b215110c1a55b9eca661e"),
		new("item", "medieval_lined_kosode", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d0ef17858762ec0fbad310fb2687950152fd3d6af9fca33355a7f27f4018504"),
		new("item", "medieval_linen_shop_wimple", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "02bab3d12a616870c835134fb05f7ff801eb9ced7955a41bfb24cd51cad4b977"),
	];
}
