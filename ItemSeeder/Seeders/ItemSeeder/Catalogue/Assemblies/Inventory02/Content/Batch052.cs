// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_military_plain_infantry_tower_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8a6bc3c4d168bab0d0f8ba5da5467daf7edc7af17f9265abe94d1cb91f29c0b"),
		new("item", "medieval_military_plain_iron_mace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa761b70934edc84a3c833e1b6cebd33a8f06ce156e02ffa6affdef9896b25db"),
		new("item", "medieval_military_plain_wooden_buckler", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4864f4ba36035eafda533f52337e13e63a3db1ddf98fc467c7be3e0c4c7172c1"),
		new("item", "medieval_military_reinforced_siege_pavise", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "48854f69447d1f40023f625a3b289973ae266a492f1972df24a0faf359495c35"),
		new("item", "medieval_military_rough_throwing_hatchet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5c4258c3b0d43a41ba71f95695e14ccf6ae5a9e1b1d139fd09fc5a0e70b4979"),
		new("item", "medieval_military_scale_chanfron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "252dc73f8ccc4b18ddce00bb255bf66d88361f120ec690334c292c5425de2cb5"),
		new("item", "medieval_military_scale_greaves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c81ca9e1e4c4d47b3eb4b93d104667192baf6f1ffb5f5a5e603854763f2d50e9"),
		new("item", "medieval_military_spearhead_rawhide_cover", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc5856a51b34ffad9307785989446b267ac440924b6a31f313356ab036bae4fd"),
		new("item", "medieval_military_splinted_leather_vambraces", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "559d4c24b0776635d92019f9ca9cc7a2657657d3586fb0fa841c91cabc25faa8"),
		new("item", "medieval_military_tall_rawhide_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a1d6f7713dc849dd1e07f2841570482c25d0ccfc19cc417d340d32c8c911243"),
		new("item", "medieval_military_tempered_bodkin_arrow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "28342716780c551e8c531a2aa7381de6280a8d471c09810ff5f0900919e04a48"),
		new("item", "medieval_military_wicker_arrow_quiver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9710604aa7e2c10bc3ecb5ed03390404615b8dc09ef0b7cb36e5bb97b102543a"),
		new("item", "medieval_military_wootz_war_sword", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bcac13b33e83cab64de7d8e9d0a9ef5cf165ec684c3377891bc4f6ce6aa1e6ad"),
		new("item", "medieval_military_worn_mail_byrnie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c036ee469739122d3f02ce25a39f06a1b429e47563ed997c421cfafbab4a3fc"),
		new("item", "medieval_military_worn_small_targe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae2d44713e8f4bb0c4a54e732fa5d362892e04d6a5cf61848c81fdbbb8f26ae9"),
		new("item", "medieval_military_yew_longbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e5ff77ebeb519e2e3baf212f3323fb8ea2464689381ae64851673ab3e36f34a"),
		new("item", "medieval_physician_wool_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80028ffb6f5481a25c2c8e6892711d6458d32a349c7e18f6a059267924d0670c"),
		new("item", "medieval_plain_leather_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "17bf8bc9a950bb432be93527391359e1185eef0e6f802453de23b4ce5ee1217f"),
		new("item", "medieval_religious_hanging_oil_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "79fc2c3079f862516566d306123b8e98b7fffd7c5ad2358c0398d5cae14b5bd1"),
		new("item", "medieval_religious_lustral_water_bucket", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2be066d45ad3ffd2fdd010ed542f3a36722a422e938d86d43242236a1b2fe6ff"),
		new("item", "medieval_religious_stone_offering_basin", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "51cc504a756a5fe1c844f1245dcdf7f24ffbab9f1cb7de85b1b8888f3389159f"),
		new("item", "medieval_repair_glass_menders_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbdb15a398e79250626aee0d33ee568205f5887df3ee999b9f0d5513e14d2f2c"),
		new("item", "medieval_rus_fur_hat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54b851f06d87334e11e4ecd80a9e2c457fba79fa928077728424691ff85f2ea7"),
		new("item", "medieval_shared_bar_keeper_brackets", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "92af7cff3b059cd7ee4cb9e95c02ade6bf88648b85c4990e8465d3c7a8ea3dc7"),
		new("item", "medieval_shared_drawbolt_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "41855ba12a6f66575020734c18ab41002b17840e19bbbe72be99b4abb0bc5320"),
		new("item", "medieval_shared_long_warded_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7031016a58f47f36bac4653756976eb3ac7db1b262a6d145313f6381e8fa57fc"),
		new("item", "medieval_shared_portcullis_pawl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d98b4942edc168c2149be59c7248b995309cfbff3dd7c0713c135bc0b878e9b"),
		new("item", "medieval_shared_repaired_warded_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5310b9e36a9941832f6fdab8043308e0147aa2870eed781802a0d87c2b675738"),
		new("item", "medieval_shinto_miko_red_hakama", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4674197081591c6bf3fe617c94e03e5f402b7e520138d97dac7ecf49e5c00a7"),
		new("item", "medieval_shinto_shrine_donation_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1839a24abc0c0695ca32526bfca92cb1594766084a462d9fffb51291e3ad3b02"),
		new("item", "medieval_short_cotton_work_qamis", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2fe6777e035daaf4ee165e0c513e7f636f8e6d26019c2379e1e6e6ae184ad16e"),
		new("item", "medieval_short_wool_work_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "312cb46b55854ea53910c7f83873d3187b84adc63b07d4b96387fc246c0304b3"),
		new("item", "medieval_short_work_caftan", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8fb683d669c1ce8151e3f4007013c834fc813202907b99655bb04a1c43676a9a"),
		new("item", "medieval_short_work_sagion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebb63e87d57b3de1c684058f5597bcf6f23f2eda1591414fec0467104866d033"),
		new("item", "medieval_south_asian_brass_courtyard_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6ea9fb86037ff9ff07ebed088ac80625453df48f6e72666aeef521547202ffc"),
		new("item", "medieval_tableware_ash_trencher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb0ced8837b0a92201dc79076ae955d869a5c84e1ced153294ce5a6a58f2d807"),
		new("item", "medieval_tableware_brass_beaker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af03ae9f65eb8390eef1e5af1810c7def90410fc660a6f8efd4cc54c0bf26f71"),
		new("item", "medieval_tableware_bronze_drinking_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "48f1b067d59d621350165e2ff0c95bcbe526e66d19cd54baca657a77a16b8fbc"),
		new("item", "medieval_tableware_earthenware_dinner_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0f65678aa16d59a3f547f37fe266f287eacf37b83e55f7d677fc1abf1819093"),
		new("item", "medieval_tableware_fine_ceramic_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e07f18700400ccd214e8e98e367d976e8fd86512dbd78cbd03376efca8c2c76"),
	];
}
