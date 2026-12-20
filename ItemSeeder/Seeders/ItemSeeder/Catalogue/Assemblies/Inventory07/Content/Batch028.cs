// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch028() =>
	[
		new("item", "antiquity_folding_curule_stool", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d0891c80f751a19402ea87a08d717b233e01ac9ab1bc0ab92c8010911a669e7"),
		new("item", "antiquity_food_anatolian_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac4413f4a766a01bb8975a9b96cb0b7bcc3d0b28a43828cd92f0ec660e9fb854"),
		new("item", "antiquity_food_celtic_honeyed_pastry", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "60daa1142379462a074d8e45a45365fa456b633432f1e2cf1619a9a4889742ef"),
		new("item", "antiquity_food_celtic_oilseed_cake", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c4495127a39d91ea3c5b6b9e928edae8924303fab84a137300fbe1d05abae95"),
		new("item", "antiquity_food_celtic_sweet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4aa531337d40c8f111b1572a4a577978f09429a83d6ee36a62949a59380d6028"),
		new("item", "antiquity_food_drying_rack", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "72b59f966ad144be237112929833883a0a6a4eca0c4c70aea1fdfbf11ae0aa38"),
		new("item", "antiquity_food_egyptian_fruit_platter", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "59ea8782ffd74909e2fe5912320fb7131ef3713286689b67f3af9fbf4e0fe6fb"),
		new("item", "antiquity_food_etruscan_pulse_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e50a658d1ed257d5734cb81e8e3174acc7cfb558235c44730a8a4e09f5274bbd"),
		new("item", "antiquity_food_fermenting_beer_amphora", "antiquity", ["antiquity"], ["item:antiquity_food_finished_beer_amphora"], ItemSeederOwnershipPolicy.RequiredRelationship, "33a74cccf5929f311662b0a7dd1461161c01d1e08225fcf6126f03ee853232db"),
		new("item", "antiquity_food_hellenic_spiced_meat_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "039165d536dc982aa1081c1e90ab6013650db88abb8dbce6dc5ba941f333c861"),
		new("item", "antiquity_food_kushite_pulse_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "04dbfe2ec98d7e25a47ae47b198ec1ef0e23572846a5e88536de17df5ae69a3e"),
		new("item", "antiquity_food_persian_honeyed_pastry", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "731a6724bccbac7c8e71ff54579a10cce4a3c3b9f50dc55d5f5f7aa83b55b613"),
		new("item", "antiquity_food_persian_oilseed_cake", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe9b76369336edf8afd7d24fcf4419a0fc01c40b5727f1c252072190969c792c"),
		new("item", "antiquity_food_persian_sweet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed10b848baed04fb0acd998d3a1520e526baab3b131c1c427d92b1d0754f6b04"),
		new("item", "antiquity_food_punic_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "de7a9095345252367751f5b1dcecf74e5cf1dec40d65da412bf620f623e8eb7b"),
		new("item", "antiquity_food_roman_pulse_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca06b0ef82ecc56f9ba02653309e2e94cbcee997cbf71e23540c2b21529dd93d"),
		new("item", "antiquity_food_scythian_sarmatian_honeyed_pastry", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "16e8021a2684ff5ff7ebb9aaf986c77dba92106d33e4ea7075f0311801c49274"),
		new("item", "antiquity_food_scythian_sarmatian_oilseed_cake", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "03cbdcc7c3edd5ecb18fd55743cf39bb644aebab66c641766b6394a69bf928dd"),
		new("item", "antiquity_food_scythian_sarmatian_sweet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "02ae414a1489ffdf16072b2623c64568f7cb5d1d8a0e1ff25e3aa7628b878e14"),
		new("item", "antiquity_full_length_wool_peplos", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7acd8e4cc9acb395dcb06f22537906d2a105240f3b7ad35356973fd4df24e003"),
		new("item", "antiquity_fur_lined_forager_bag", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "065f427c8f5e7c07927a22769b197627013ee9db5974dcc90ff1fbc983753ede"),
		new("item", "antiquity_hellenic_bronze_studded_sandals", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "18c139211582f6b367ba9d8eb22b8d738f050b444afa46190b764d4f9513781c"),
		new("item", "antiquity_hellenic_fine_painted_linothorax", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ea79f4460ac09377d7eb723a6ed2327b017700d7aa1c55af5df34ced80de5f3"),
		new("item", "antiquity_herbalist_pouch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9d4185456c4d755d1510eeab71be78329d14e3d7d7f0a9a68126b29bc86b2b4"),
		new("item", "antiquity_household_altar", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "35adcbd9f55335be8fb489deafb4f66ccd42f7c502a3c3a741dcc2c2598d425b"),
		new("item", "antiquity_leather_bridle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f7f62ba63e3775c4d056b7dcd7bb127a4b893d5ad38bf148188af8137d669dd"),
		new("item", "antiquity_leather_repair_kit", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fae627bc58dd80a7c70e1f0964b9713b3351c3f325fa498243126f7718c3ee10"),
		new("item", "antiquity_liquid_anatolian_libation_cup", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "13af5bbb4917a07239c1828a00ce550fd910201e9764d304cb90be5de8435c5b"),
		new("item", "antiquity_liquid_bucchero_water_hydria", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "84466c0ac6acf175b9cc56e403b1a33e53d138d6f5b5e7dbf58dfdd6b672cd1f"),
		new("item", "antiquity_liquid_bucchero_wine_pitcher", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "37eef81ffaf0d0025c8b138d8ccf69dd9849f131cc08eb4e6a3727dd804c700f"),
		new("item", "antiquity_liquid_caravan_waterskin", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0308bd44fe37cdb2140f4f917981e96f9b48df4fff160352e857e3d5465bc14c"),
		new("item", "antiquity_liquid_carved_wooden_cup", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed6dcbdfda91dd9e0c29152eefcd8de6c543a76ae1308edc2485f1bbc3562067"),
		new("item", "antiquity_liquid_horn_drinking_cup", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2921291ddcd8c84b6fbfdbd8c24b1073ddf203bd9c8390b1eb1d7c26beac1bf1"),
		new("item", "antiquity_liquid_kerma_beaker", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7bb51405e7131f19f3a31cbf5ef3964a01c18e2e118d48c715b8c044691f2e25"),
		new("item", "antiquity_liquid_linen_slung_clay_canteen", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9a7200cfc3c0da72b892cee4d00b35631b04e798d3331512c502b4a3dca24fc"),
		new("item", "antiquity_liquid_pitch_lined_storage_jar", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7661c39df3fe0dc9d7c11400086899b335cef762398c5cf4713773e4994874b5"),
		new("item", "antiquity_loose_linen_hood", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e89ccbad3546cedfbb76942776dcda7a224790b44da83a93dd9723ae2fe80d3a"),
		new("item", "antiquity_marver_slab", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "98f1b79ea045f180bb515613d57c581d19cdd2aa0a79816bbd19d99a15427e71"),
		new("item", "antiquity_oak_tanning_paddle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c421c6700f6d6cca1576e4f9e3b5bb0ce1906c85dcfcdb5f645b2e234ad9644f"),
		new("item", "antiquity_pack_travois", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbff1a5578412eaec1a6d79601189d3c63165b7a11b5e20e5b12d5176c2047c5"),
	];
}
