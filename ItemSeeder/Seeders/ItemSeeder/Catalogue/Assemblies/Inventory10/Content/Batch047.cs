// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch047() =>
	[
		new("item", "industrialised_transport_support_spares_0173_wall_mounted_axle", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "65b1b74a43657741df26f33c5d5297476a23f3cd790a250a416f52f17a952f78"),
		new("item", "industrialised_transport_support_spares_0177_wall_mounted_pump", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "6189a6767d6810684eb7f2f3f54998abf16abb020f5049b207816f0dbb289879"),
		new("item", "industrialised_weapons_police_military_0004_plain_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "837c92f988c1f9ba4d67d37211ac12b40e49fd7bc16a5be540d09c1bfdecd358"),
		new("item", "industrialised_weapons_police_military_0007_plain_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "a811b80ef8347a8e9d88e218337f78b08d9373aef73f4751c357eee6fb83c5fd"),
		new("item", "industrialised_weapons_police_military_0016_reinforced_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "57b0bcc55e03ac00da599b60c9370f93c0aa9315f554f3a4e686a2b9c9ee6846"),
		new("item", "industrialised_weapons_police_military_0040_heavy_duty_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "f2d878a0bc8cc24009c122d27e0e817d1e08ff90036534d360d99d8be2f39647"),
		new("item", "industrialised_weapons_police_military_0057_portable_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1a5613f147535a0e8696e3ba51b881a10a7552f7936927c51d43a12ad4f132f"),
		new("item", "industrialised_weapons_police_military_0071_institutional_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e99ee2a93b90430c6d429f1cdad99f17f99ea870e20ff051681d4b1f8f4ad1ff"),
		new("item", "industrialised_weapons_police_military_0074_institutional_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "36c61d5c13aa3391402ae19ba7a0992cfdcb95fb46c1bfbe2fcb374fbb687a92"),
		new("item", "industrialised_weapons_police_military_0075_institutional_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "176c473647a823364f5ecab40ed42cebd117104e7458c572651a7c3391f9f95e"),
		new("item", "industrialised_weapons_police_military_0089_weatherproof_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "4541358577e8f5c854300c9ac7059d2ffd363e25a38a1050f57390012e68415e"),
		new("item", "industrialised_weapons_police_military_0099_service_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "f483e114a4b6bb22436f3375a7ec90dc57945fbc66a54710fc9af3e178d279ee"),
		new("item", "industrialised_weapons_police_military_0116_economy_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "128d9731d40f5c8da3463079a71b37d831c37cf6d78d3079853ceda5a1ac4f24"),
		new("item", "industrialised_weapons_police_military_0159_field_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "5115857dd681edef5d356bcd1a53b03ae846b4bf7f7d0b3ad083fdcdbbc59b0d"),
		new("item", "industrialised_weapons_police_military_0182_travel_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a8bf0b1974610beb584936ee22c99c0a1e89f58f38d1782831bd8c00b3cdbf1"),
		new("item", "industrialised_weapons_police_military_0250_folding_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "a39bf058bf634aba0649cdc57c8ad459eac940a5d2ab1e43ada58b368084e2a2"),
		new("item", "jewellery_bronze_ankle_hoops", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff36afb754a1965b9ed7188515ec1745729615d8d749613091f09c6023fc22b9"),
		new("item", "jewellery_copper_lion_brooch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b4a1e751fd467089ec4aadbe5383f4451a1cc5260881f8da839970dd0ee7271"),
		new("item", "jewellery_cowrie_shell_girdle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fafa23045f1b91bb4487e2cfbebcd5b7251865079aa72b06b1297ee3e8aba452"),
		new("item", "jewellery_glass_tube_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5208ac340f1a93d5e7bf566dfb84a28b8ed9c580e51811070065eb9c4f511d12"),
		new("item", "jewellery_gold_animal_cloak_pin", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "82dcba2a03b61b45ac446397d6681539a7b01fdd06b684262c02c971befdcff7"),
		new("item", "jewellery_gold_rosette_sea_diadem", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bb7a6ea1b6491ed5a4542e60ea0829e331f4cafc9fd8f157c258fa4ea430869"),
		new("item", "jewellery_gold_strap_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee074538f01daea6262954df8dc184506b54c57748fed52fa265612d04227bf2"),
		new("item", "medieval_andalusian_carved_cedar_spice_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3771fdd99b139d816231114ac44b0361a526500abd4774422c6823d6ce5196cb"),
		new("item", "medieval_child_linen_shift", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6c781512ae0610e2578134337eae2c12532a6329b5b2991c71906b3f0295e14"),
		new("item", "medieval_church_choir_stall", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "add568506285dec36dfc5b58187d9888b5db591b3cf33947e2af540e82edc1dd"),
		new("item", "medieval_cotton_dhoti", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a458eec4cb4a055e3cef8ccc30700e323b0cbc8f7cb146445c62c5a64686be5"),
		new("item", "medieval_daoist_altar_lamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8af964c8a99b6e768fd98be594e388a8c85bd4d84aa499120b0f6040c0b463f4"),
		new("item", "medieval_decor_carved_household_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfa44f3e77c1fc8fbd5d3a69cebf3877345d1465ba4f59ef06babb1f8acff607"),
		new("item", "medieval_decor_fleece_floor_rug", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ab58fa80ef3c31f1196d10fe5bd997aa2350342e941f88627b684aea2feee09"),
		new("item", "medieval_decor_islamicate_cotton_window_curtain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fcb911f270b03106d9b17a07d60b874a47621369769e071015bfa3e6f70a2021"),
		new("item", "medieval_decor_padded_floor_throw", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b8026c47befe57f31f910836a4c9bbf1e80d9459399f8d30837b5a6e2f69ea6"),
		new("item", "medieval_decor_steppe_felt_floor_carpet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "07ee98818dea8f7a0492c4a19bb6d36c1ac2fcc309e38996e77e167ff3063d28"),
		new("item", "medieval_decor_western_oak_tracery_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eda4627891d950d512f395eca26fd5a1bbe7e40b873dbddd7b28189aa6108d97"),
		new("item", "medieval_domestic_bed_storage_surface", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "11c1d9b5d4355e1a22ac4156f89314b0d4f4243a94185eb6f81170351f2107f5"),
		new("item", "medieval_domestic_bedside_nightstand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "158a38cc027eaebad47be27d446353195b4c99328feeb4df8c2df2819b35ca23"),
		new("item", "medieval_domestic_blanket_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "95d54dc5da9e6e421d374b7229c2d568010856ea5af803a969e6e0d993411838"),
		new("item", "medieval_domestic_bread_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0940caa56fe7f105cbdeb1581c5dc424bd3f25263ef4b468b9d27799d702b612"),
		new("item", "medieval_domestic_canvas_tool_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a50118c57b426d6cf928af45d6b4f60de24126ddc7a287513faa36aff4228418"),
		new("item", "medieval_domestic_dried_herb_sachet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "be1b1ab018a5198d8f248251993df4b0538b2e7a74b6a9bcbc1b49186ce0ff8d"),
	];
}
