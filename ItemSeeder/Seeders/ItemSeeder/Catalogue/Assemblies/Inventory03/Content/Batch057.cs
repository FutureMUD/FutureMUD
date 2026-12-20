// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch057() =>
	[
		new("item", "preindustrial_kitchen_rolling_pin", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "76d9e9d1745b40f7cb22fc13540aa21d3bccc16f281d73bb77b75c6c1cb44eda"),
		new("item", "preindustrial_kitchen_sauce_jar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25cc625c74fa17d80215516b0b71b933178dd1c4aabf17733f0e9780ff7972a9"),
		new("item", "preindustrial_latin_book_of_hours", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c4451244f079972671d6fd2c45c5bccd056238aaf6d14fbd45a82d0daf45bce9"),
		new("item", "preindustrial_leisure_dice_cup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea3586d0cedf3f42e1dbb8c8eef160e2e006adad94a1a110de3ccc91b19be905"),
		new("item", "preindustrial_military_support_bow_rack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b7a3c1dd71c1adc7fead3be707a38592013d2cd2f1b0711f16106253d19240f"),
		new("item", "preindustrial_military_support_bronze_fitted_sword_scabbard", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ffdfbcee691b8f8b45d9d79b31e2f0e586b6933fde45c3e0d94e6c87cc837a7"),
		new("item", "preindustrial_military_support_iron_armoury_rack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e53fd1f07756b9d72b4256111d0ba50d1a2d16d4b1954a168fcbd23e5497166"),
		new("item", "preindustrial_military_support_riding_weapon_belt", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc8c2dace70f85ec0ad27f5a071e1ca9808d0b978a317817d20a4a161c729cc0"),
		new("item", "preindustrial_military_support_rough_rawhide_knife_sheath", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cef855f4bb2014934099834a0971cdfd9819a5aeb359e2a5723a47041898404"),
		new("item", "preindustrial_military_support_simple_armour_stand", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1548958f468c012a889532ca1af67f4782913baaabd2c73b89419382c17491de"),
		new("item", "preindustrial_printing_chase", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95ee6e1c43715982cbf14321ca6e5b684f11a85fc32b852ff89e846d1b4ea90c"),
		new("item", "preindustrial_time_water_clock", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "199128c33cfbff8decfa0797f3a44efbe9d3a53e86276e31ded6c7eafa69e702"),
		new("item", "preindustrial_tool_charcoal_rake", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fc382e1e56e8f83b7db61a17894d3ab2f99702ad1cdab0ba8358da0c9119331"),
		new("item", "preindustrial_tool_potters_rib", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "79fedf1e4a187ad75137231c7fff80daa7a218c851d646392a56573527e279c7"),
		new("item", "preindustrial_tool_wood_clamp", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b5270a321c2b0137ec6ec903a84ed6cc150d5af367ab5c18d27ab61f9743fc4"),
		new("item", "preindustrial_trade_bowyer_sinew_box", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fecf6daae741fd6c1689c4fe6a225e7631cce811ca8b8c43ccd904bba1ddbf19"),
		new("item", "preindustrial_trade_caravan_cargo_chest", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2b1a5e66680c27e5a1c4f37f07df3ecae1067e0e38f1efa0c533804ac89f620"),
		new("item", "preindustrial_trade_fair_takings_lockbox", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a354488f23472ed78570a7e7b6a20318b0aecf277595136f7a735d88b24bf3a"),
		new("item", "preindustrial_trade_jute_meal_sack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "42357fe85610b2a6b35fb09f2b84ad5979d0f9fc7a0379968de3f1e39f901dd1"),
		new("item", "preindustrial_trade_large_oak_hogshead", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7c253ecbf9eb73cb6859367b1512e9f68e2f77c1af4c802055f40910f175c2b"),
		new("item", "preindustrial_trade_pottery_shard_barrel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc11015eaffb01bd63ac67ef6f0629d058a6aa0c09f63cc65aa2235b486e8b91"),
		new("item", "preindustrial_trade_river_cargo_chest", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fd2659b0c63372e1d660ff257972bf7b8661a9887dd537c6fec45ee6d8fdbf7"),
		new("item", "preindustrial_workshop_lit_smelting_furnace", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:preindustrial_workshop_smelting_furnace"], ItemSeederOwnershipPolicy.RequiredRelationship, "fcc4bdbf100d0a916b5188329fc2c2b7685e306e6743d6a418e90613b53eb538"),
		new("item", "preindustrial_writing_blank_parchment_charter", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bac92dc0b8e04bc68cf7a4aa875f6c84d5fd63899a368dda4f7bfaabd75905c1"),
		new("item", "preindustrial_writing_broad_reed_pen", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c20edd95f1778406a4fe4f28ea10cd0eec50a9ec2c4aba79d111cb5bd6b517a1"),
		new("item", "preindustrial_writing_east_asian_brush", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8768b281fc456c7ceac860c5b2c68fa523a03a1063a1f6d8bd9c1c160c05f85"),
		new("item", "preindustrial_writing_goose_quill_pen", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "da9047e791f2df381fe97349d748e5906f376f11995c4b5e6970fae071101a1e"),
		new("item", "primary_production_bog_iron_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7ae6584f7a0e18815ed3c9357806784adcff6eea774617094ee9f347db83e16"),
		new("item", "primary_production_native_copper_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e555a18c6605a90af5682a0805ab4776985f746fc05f9c8a3f93f70df65d7230"),
		new("item", "primary_production_ore_washing_trough", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d527c07c4f4cc35173d95abfef130cf6f226e3a5e90b56e614e10dffa756ff1a"),
		new("item", "renaissance_andean_pinned_wrapskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29429d7aed05863c0fdd81df4fe5e0d6ae68b3f38e6e74aef98721d8f37a427d"),
		new("item", "renaissance_art_granite_muller", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "438b9a367a6369fb2e93d19668669e02d1e8c37ac9f1a4ab1483b31043b31428"),
		new("item", "renaissance_caribbean_gathered_rawhide_shoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "436a2f20258dfdd66cce52020bfddc791a7561748703d5194571d34e302be739"),
		new("item", "renaissance_contact_broadbrim_sunhood", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "97b446f25d5ab545005640e7f4c6cebf8d5e88f16572ad95011a3ce2187f5ba8"),
		new("item", "renaissance_contact_hybrid_buttoned_wrapjacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "374c29c5ec07f6f14f5346585dcb0c57dabd18b14af836c3ecc8fc30614bca2a"),
		new("item", "renaissance_container_aca_domestic_household_hamper_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a330ffd041a53f4174c87c05c87273dce8b9a918e1dddd3a70862cefa39673c"),
		new("item", "renaissance_container_cen_trade_strong_trade_chest_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f230994a682ecbccabad9f94425c890336932c1adfd309e931dad4f0aeb74c4"),
		new("item", "renaissance_container_eal_liquid_household_rundlet_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca500485ae00f1ac694c8f112090d0a35cebeec073c294cd97d5fe7992ae2517"),
		new("item", "renaissance_container_jpn_liquid_pouring_ewer_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "da4496f910c3864a5ceaa41ad0a78cd867bc36dc4ec4114c4afc4b623e20b7e4"),
		new("item", "renaissance_container_mar_trade_small_trade_keg_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbe3436827d59cab77916cb87919f96e22895f978feea9876d5c643bb15d7fa0"),
	];
}
