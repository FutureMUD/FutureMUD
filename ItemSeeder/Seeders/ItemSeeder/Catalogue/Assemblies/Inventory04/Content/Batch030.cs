// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch030() =>
	[
		new("item", "antiquity_food_egyptian_preserved_meat", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4649a1e726081e42aa9d36141b35531de8d511044650ed00d6053cf9c552295"),
		new("item", "antiquity_food_persian_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6dd829bc39bb5125576abe6f0153c813b3f626e66fce35cdc6b7263288861025"),
		new("item", "antiquity_food_punic_porridge", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c7b2a6fed5fd8b4456559d03f21039fc491008cf2a657b570c061ac9fb37e3d"),
		new("item", "antiquity_food_scythian_sarmatian_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3c0c4bd329202afa486639c7217af739e95555dedb71226f46179c6f68525a7"),
		new("item", "antiquity_glass_shears", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce0db6a49bf68e7b2b9e9c76fe9169a00b43ce317ac907f0e066a64f6faf4b27"),
		new("item", "antiquity_honey_poultice_pot", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dad78d9abe95dd350e746627b793d0b64e14d9f1765f0ffbec9fff3ea73c686d"),
		new("item", "antiquity_honeyed_linen_dressing", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c21289a7dae974f5d447f7bdcbf8090b93f0af659e8b9648be7ed2e1bd6b394"),
		new("item", "antiquity_linen_loincloth", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "709f77490c20e9fc16512961d3863def885e267108084275fbd2ed092c2b25e3"),
		new("item", "antiquity_liquid_punic_oil_flask", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7201088cff2bdfa2d2fcdf2e95e85c96cb3dd91f49189692736bc006910ef8b2"),
		new("item", "antiquity_liquid_silver_tipped_belt_flask", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9821ce68dbfcc387fa3ce54d18a066b44f1e95041458a488eb789d42f0734375"),
		new("item", "antiquity_long_burning_torch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b80b1ff9dcf1ec2c0340cf0af67ad2b442a683b527101ecb872ec9bf1597ba40"),
		new("item", "antiquity_long_linen_inner_robe", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ba40ba7c46d02a13525e046fd292c47d11e0782e19b4043b9dcc17e46d5f727"),
		new("item", "antiquity_long_straight_wool_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "91080be7371688f68ed9d02e44d9ec2e043c02d525cc95602efc43b72124574e"),
		new("item", "antiquity_loop_tool", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c8f98116bcfa34df442f15c853241604e443c8ae649409995d3ac1a541a4752"),
		new("item", "antiquity_loose_parchment_sheet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0624f90907fbd4ee799aaf40302ed1c44f2004f118c19926a11f09e38709763"),
		new("item", "antiquity_low_clothing_coffer", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "19b3389d25e5a9c20fc2a71be3205d656b9b4aa313165c52c78ad86ec017e683"),
		new("item", "antiquity_one_shoulder_wool_mantle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "33c517a1a389e7ac2d6da3038ac16c1d85e7eb8e1982c2ff769321e79067e235"),
		new("item", "antiquity_plain_trestle_table", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "382a114bcca115a8facd01221be95fe6127ef2165bd2f255809ce8f0212a07b9"),
		new("item", "antiquity_poppy_latex_draught", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c96746281fb37d71cf9b05aead19eca279278c6b52d39926b00605fcb94443d"),
		new("item", "antiquity_rectangular_wool_cloak", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7cb38176ee328c381bf24c691f409929f9de79647acb49b6c6f95544fc49379f"),
		new("item", "antiquity_roman_aproned_military_belt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4921c73103b77ab9934a8631095852bd38b5e84e95889baae2452a34c4cb0feb"),
		new("item", "antiquity_roman_imperial_gallic_iron_helmet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "76df58419032286dc04914255b06ebb091e88da4ec453586bcce67f87d28def9"),
		new("item", "antiquity_roman_intercisa_iron_ridge_helmet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "be0a2acf19d259d2c8e5e85447d945468bc8fe17fe75f2f419acb8145d261a51"),
		new("item", "antiquity_sarmatian_lamellar_greaves", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f93c014c7b053e6bdbbb1fa5ef051e74e1e553b1b31144b8db9f3630a85fd44"),
		new("item", "antiquity_scroll_pigeonhole_shelves", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dccf5febd23b29b46d2784e9340ed16d47aa10e489ee15a9b60c5943aef9dc2a"),
		new("item", "antiquity_scythian_conical_scale_cap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce3856e45f2e14e2b73e4c23dd27736205e24654f23c15f83ead5dd5227c17f7"),
		new("item", "antiquity_shield_common_round_wooden_shield", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "442180a4fea2dfed89228030db5ee9b48dec76899ef240dd16efa91315fc2bc1"),
		new("item", "antiquity_shield_hellenic_thureos", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "817088987b7cef8c8b75baa7ff0af7c2b566db7559a53299880bbcee0ab983d4"),
		new("item", "antiquity_short_sleeved_linen_overblouse", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a0d6628a2191d90ba69ab2a0625be0847d6031e656c0a5897aae952f2d729f8"),
		new("item", "antiquity_simple_linen_shendyt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "978a7d6de7b23816bffe8dadc0e93eb0f3887ec6b66eca887d0236d805e72c17"),
		new("item", "antiquity_smoked_hide_meat_bag", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca5fac208e1e875c14722e52d2548c5824df4afed069ec4adb850964349f72b8"),
		new("item", "antiquity_stone_mortar_and_pestle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8073cc5fbfdbf88c4107235fc46294f761cd4c77581aa28042e1bbbf970a6695"),
		new("item", "antiquity_tableware_anatolian_animal_rhyton", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8f4ce36dc55bdf0a73d61eebdb70f538758fb261e86412cc0cf6734279482e1"),
		new("item", "antiquity_tableware_egyptian_palmwood_offering_tray", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9bba2bf109f0a11c5e829145623d08eed7c163cc6656283403ce6d2679f9f07"),
		new("item", "antiquity_tableware_persian_shallow_gold_bowl", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3691cdde60ee5b219fee1e64882cadaf3d76615b5ebb190127d4847e2d7776c0"),
		new("item", "antiquity_tableware_persian_silver_charger", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f9516d1b647a2e63d120bfd01544b86014a357609a2a4d2bbe14ab77c3c4a12"),
		new("item", "antiquity_tableware_scythian_gold_mount_platter", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "11a43847f5f3662d0289904d1a654bf999400466f601c34d827330defc6ee3c7"),
		new("item", "antiquity_weapon_anatolian_light_javelin", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "15c042051122f66d68d0c6d6da8a7e7d246f7a404ce3e8cd21d7ac5d74a280d8"),
		new("item", "antiquity_weapon_egyptian_bronze_war_axe", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "42efd1e0c4ff28eb0604614a9940ee7030711684505e4903ce812927dc9e54eb"),
		new("item", "antiquity_weapon_germanic_throwing_axe", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc2b7edbeb40a92d6584798a10653a019541ca17d9cd0359dd93dff21ee4487f"),
	];
}
