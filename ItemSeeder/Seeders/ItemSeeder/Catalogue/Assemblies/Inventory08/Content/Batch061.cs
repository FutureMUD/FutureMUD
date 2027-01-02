// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch061() =>
	[
		new("item", "renaissance_furniture_pip_freestanding_weapon_rack_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41db9efadd8e3f179d110f69fe469785c641155c0095eacefdd621a04457b9a1"),
		new("item", "renaissance_furniture_shipboard_purser_chart_cupboard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aadf37ed1b7a8a9bc294cb7e5bba43874e8c0d0eecf93e0b0503d22781aeedbb"),
		new("item", "renaissance_furniture_steppe_caravan_low_folding_table", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c48f7959965fcc686cf96974ea1b6abe297bbb276c15ad46f5014fd43357395"),
		new("item", "renaissance_furniture_stp_armour_tree_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "361d3847b9eeaefd14362d93a03327b933481578f4d0cdbf0c60e96c59b9ae1f"),
		new("item", "renaissance_furniture_stp_mail_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f3259c95307a070bf966239078ece2afc3cc57b8ab5c42f086253fff7e91149"),
		new("item", "renaissance_furniture_urban_kitchen_dresser", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "92243a8f7ae12703f8e88b03f5c244095a0303e5ee558025b446b7189280da69"),
		new("item", "renaissance_furniture_wer_secretary_cabinet_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e044180029096bd83c97a813335828441c5cf2ce85b0ed3ea1e92e1b032b1a87"),
		new("item", "renaissance_furniture_wer_urn_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78b09a850615042b04db645ecc444bbcb96df62892fe483234d14a11a9469edb"),
		new("item", "renaissance_furniture_west_african_court_serving_table", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ec391bb778a44acc9ad48beabbfbbe478b7fbe91f6389a12f73cf440ff9472a"),
		new("item", "renaissance_iberian_high_sea_boots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4e84c7ff82eba30ffb9d55bc2895e46d5d2ffbc646aa514c0118c142e8a3cdc"),
		new("item", "renaissance_iberian_short_sailor_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c251182263203d5f637a84059af601e6be8b8eef142fba368ea38cb5710bfac"),
		new("item", "renaissance_institution_liturgical_alb", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aba8cea44345fb6fe52872a30f786bdb8e52f1e452662ab85120beb32065eddf"),
		new("item", "renaissance_japanese_tied_straw_travelsandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "149015a5c0d587fe3575878f4007d7f9e1c33bf13da04f08c78e89097a0a9178"),
		new("item", "renaissance_jewellery_aca_portable_panel_479", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8c3495179337c929c48c03e2f6455a51fbfad805b20280eee5298c0eba7bb6e"),
		new("item", "renaissance_jewellery_car_earrings_639", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cde3c8c802daf2f8ff29073c53c493f323eeb830621048bdd97ea8b1aea601f"),
		new("item", "renaissance_jewellery_cen_belt_ornament_76", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "79c9dd684d2f66d3016f14eb4df05600d834ac6e2de52fcf757ccdc6641dcdfd"),
		new("item", "renaissance_jewellery_cen_devotional_medal_82", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "86ec94e374b878d6d0c92d0c56860479f659d70a3f128a4a4ca0e7cf29c7bd8a"),
		new("item", "renaissance_jewellery_cen_temple_ring_78", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dab596af66d4a7e6648ae2f4c14ca69aa69fd59f537f86db78d967ca33e9c745"),
		new("item", "renaissance_jewellery_col_diadem_704", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d24bff848b94377f3ceabbb00767fc270291c358d88cc63d8a8fbbe02a741235"),
		new("item", "renaissance_jewellery_col_pin_701", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60a56f2a5491d15d424e9803dc60a696fa8490eb67c6fa5b27eb5243788c4fbb"),
		new("item", "renaissance_jewellery_col_temple_ring_708", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ee61400bc5146027879d8308aae3b91c876885bb91d521a42050a545bdbffa2"),
		new("item", "renaissance_jewellery_common_belt_ornament_46", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1d1a8976e880ca7f5fe4a2d6fde510372a19d5a9c2d388403648de039b0e320"),
		new("item", "renaissance_jewellery_common_incense_holder_178", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7fe70fe8948f44eb259b2a0b47e6aa0e388027202314bde1706ceeadc98a21f"),
		new("item", "renaissance_jewellery_common_prayer_cord_174", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb757f7e4a37379a523ff796977c322bf6b228e368fa12e91c4c7e8626cb18cb"),
		new("item", "renaissance_jewellery_common_ring_211", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e38dc0f6b84c1a07c73f38285b421c1c93687fb7ced77e2e6d246543135e3c9a"),
		new("item", "renaissance_jewellery_common_scripture_box_56", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df929f4c284f2ab86c31ee92a4030e539cd949c37139aa12bd544f6c52a314e7"),
		new("item", "renaissance_jewellery_common_torc_79", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f44d5fe352b61eaf61084abe6d379d46ddc756ac23e26f2228f14bf59ad7753"),
		new("item", "renaissance_jewellery_common_votive_token_205", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d93601166379dcd1f939952c36a86debab3da673204c21e2e1273253975b9b1f"),
		new("item", "renaissance_jewellery_common_votive_token_85", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5e91bd9e79969c41b735567f09a47a1e263e80f0482f6d22b8d7fa4ab7e930c"),
		new("item", "renaissance_jewellery_common_waist_chain_15", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e07b636010d80aaef6fd97d4a52cf1cb47473249fad6fed276d69f42318138d2"),
		new("item", "renaissance_jewellery_eon_pendant_153", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9e7b4265f066d30818c54fa6427e0d286e1d999655b4011c7206b8dbecface6"),
		new("item", "renaissance_jewellery_eon_pin_161", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "abf73990b38826dc6cf1d6743a2044dea45c650526e0d3e3e14ef75f887087fd"),
		new("item", "renaissance_jewellery_eon_portable_panel_179", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc00385f12105e246b0fb146e09ccd20d3212408a65f49250bc665626e6454ff"),
		new("item", "renaissance_jewellery_iba_brooch_40", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c16459fb90417d74c57441b4ee5dada140e0114bccb9aa1a1f0687fd6cc71e0"),
		new("item", "renaissance_jewellery_ind_scripture_box_566", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab7b33e1be66c17e763558847c4b44198995f181ef73ad2e2515d19f2b436865"),
		new("item", "renaissance_jewellery_ind_signet_ring_542", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8259b22b820f26b04f48a9f20acc28723af4a2a5e2c3435fb7b1a6b3bf193941"),
		new("item", "renaissance_jewellery_jpn_armlet_307", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b58f6d1b7ed57f62e078c117da3c688b59a432af79efdc4c5118d47877e0fe8"),
		new("item", "renaissance_jewellery_jpn_votive_token_325", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2365497e2e424d51b05d98c1981af0c8fda9771fe7ec3b7e76e5753a17fa14af"),
		new("item", "renaissance_jewellery_mea_armlet_337", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "74563a6a5d279c2803038f8f525f4a63c0118457d5e757055ec72077e8331a02"),
		new("item", "renaissance_jewellery_mea_offering_bowl_357", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d53f9fea4cb921963aed72b5e618b02d98f0760100806f155c4970025f30290"),
	];
}
