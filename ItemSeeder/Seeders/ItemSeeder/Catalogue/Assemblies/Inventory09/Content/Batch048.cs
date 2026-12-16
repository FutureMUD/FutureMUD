// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch048() =>
	[
		new("item", "jewellery_copper_wire_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7333deb92618db3b9aa0ee12ae9fe7e93077d0953ae9d22ecb2b17e4dd2d8b78"),
		new("item", "jewellery_gold_carnelian_bracelet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a002b1f6ae6a59a5efb080e895703c6547fac8363ca7b7a7325156b751d40551"),
		new("item", "jewellery_gold_spiral_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "38f455bb025140c9585064d08bb0479a5461b9d53043fe54eda5f613acc65c55"),
		new("item", "jewellery_gold_stag_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "48498a04e029ae99e68de7db44ad38ff21c5ed4ef90f5c4446154096a6005115"),
		new("item", "jewellery_gold_usekh_collar", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "df5ecff982f142d4f55e6c21b326f33627c24a07ac4e04a876c0a493bbb61297"),
		new("item", "jewellery_iron_wire_bracelet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "90ec5b88d288ae691fc7a16541b7ce8a9f62db65bc34a7a9f90126c871403ceb"),
		new("item", "jewellery_shell_copper_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "92b0f79b2dc2cef01e41c2e67e2f264528c039d8dd11331dd1b39dccefd46cf4"),
		new("item", "medieval_amber_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfa7a165f9020bf2c48acd06dcd442c030404fe1e3cf6bfccd5b8b572413b28f"),
		new("item", "medieval_canvas_work_tabard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1789addd956173e26465004d8f739327396edc2db7542b16e3c30c3bc41aad1e"),
		new("item", "medieval_capetian_cotte", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0248facfdf5111e4b201974521348b53089e301cc287d63b52e2a53c89d37728"),
		new("item", "medieval_child_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca2e794c9ff3f094f50ec3608a9fd0cbe40637169bb5447fcc34c8a25d82a9f7"),
		new("item", "medieval_church_baptismal_ewer", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0653ca02c590c5e87b8ed693db877e7dca7935496238521f125ef007abf1bfa"),
		new("item", "medieval_church_sanctuary_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "378e1d078bf982a3ae27938069f78b1451a1e28d6ff5cf3cc8390b491c1a9415"),
		new("item", "medieval_cotton_waist_cord", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b9219520a1b69d9c9a5ea2ea8865b18e2bd364061a59e15564e68c9b942eed6"),
		new("item", "medieval_daoist_bronze_incense_urn", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fd25e39780765f361f52642f3148cf64265930d85eb2ef5203474bb8e8810cd"),
		new("item", "medieval_decor_bed_canopy_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3374f17ffc75a8179f6ee43ebe0d374b350be0ca7f2364ea438cbc683262bb8"),
		new("item", "medieval_decor_ceiling_canopy_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bc2319796d0c278376a4f6f96ff55f5771eacb3d3f6556da34f4bd08c968f90"),
		new("item", "medieval_decor_coarse_wool_floor_rug", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6747ed2df8ef052d37d00a8d05d783633b6e79c1f0ffe0f6997227cf290a85b5"),
		new("item", "medieval_decor_feast_table_runner", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4c9310c6cac235beaa7ffaf0d23ba2b4557d05584d9677349ad9e759f623cd4"),
		new("item", "medieval_decor_islamicate_flatwoven_floor_rug", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "64cb85735a39e282719da15ac4db3cdb76335c612759cfb91b986872df87237c"),
		new("item", "medieval_decor_mediterranean_olivewood_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c17437de3e1d8738949766cf5aa41effefd20d7052a222ef1bf3fb42810ae1f2"),
		new("item", "medieval_decor_painted_screen_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa2aec7297bac165e7603891a09f1c7ea59a8e734be922e4cb92774f99ed7f64"),
		new("item", "medieval_decor_steppe_embroidered_felt_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfe797e08756cac3d47bb790560a7746e123fbffbf38d1b72f677a230353d5ad"),
		new("item", "medieval_decor_willow_plaited_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb83acf7e3902df05a581d03c02c695423cf53a3f5e4095e6f1bec8875d35a3c"),
		new("item", "medieval_decor_window_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e3c66b292a168534fff91526df827874586f95192473576b7e5aa7d173bace5"),
		new("item", "medieval_decor_winter_wall_drape", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bb483cffb7f3eaa4097862f2a31f2999cdaec5cd9c1b80cd01e248ca245bc48"),
		new("item", "medieval_decorated_leather_girdle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7c68891e021aab695904f87493d0682be6d0f34bd52d2eeba4678964b2c4da6"),
		new("item", "medieval_domestic_bed_linen_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef85ec59b41058fc869bf3c21c7baf711bc1d8d5f255f1ff292c38b01c99cb92"),
		new("item", "medieval_domestic_bedside_coffer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cf0438514507cea143d51ff48bd366b91454073cd6f3efb9c194946f07e2030"),
		new("item", "medieval_domestic_canvas_flap_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "15bc1b04e436bcc24584295fbad8efd87f4a59e258a8b708b22714c30984b64a"),
		new("item", "medieval_domestic_cloak_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6836fb5afa72a3e75e3981b6ff0d94e3136615245d3b4ff9f6ece7d458737ca"),
		new("item", "medieval_domestic_cosmetic_sachet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "15396e0b002237154146021a4a332723902fd68b1b96590d7a8ece1dd5cf13c9"),
		new("item", "medieval_domestic_covered_bread_hutch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7467248f833ce3df71d55b4cc166bb843ddc649f93eb9b7c012004c9e948c9cc"),
		new("item", "medieval_domestic_embroidered_alms_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a31094479a221a95180769c9f4184e181caff15e1e62b77162937b70699aabcf"),
		new("item", "medieval_domestic_guest_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2aba1f05ba107c9ae5dedce28a380995b29e10a1843188eb31729327efbb00df"),
		new("item", "medieval_domestic_hemp_work_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b3aa8c8f6bdd2b64e06731678e09ea71642fb705a69f0e055748d73dc529909"),
		new("item", "medieval_domestic_herder_pack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8bdbd70e294e96c4ce4a16a536d612416353f327a6eab004820fe561a87288f3"),
		new("item", "medieval_domestic_large_oak_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b24cae82f1bd151c83ac9886d296ddef87df47b23af3c90b98bd6547932bacbc"),
		new("item", "medieval_domestic_leather_tool_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb1b91cd9a65cba1bf635286d52af31753f4044fefa6c85b38ffbeaf84ff41a9"),
		new("item", "medieval_domestic_leather_travel_pack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad0568e03594864d93dec893c94ac724726cedc17ab42a615a7b42452bb51c88"),
	];
}
