// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "medieval_domestic_narrow_oak_shelf_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "014f7884d6a512ac46a75f9500eaa5acf218bad2123d7d80f89137919284658b"),
		new("item", "medieval_domestic_oak_footlocker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ea0727c4a53d15cf2778d3c08b42b137b6c7db5609782f609896c96b4c3aaa6"),
		new("item", "medieval_domestic_pantry_token_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24691ff8edaf69fd627248fd1e9344836dc0a4bd79f5ecc6641bc62100c5ed9d"),
		new("item", "medieval_domestic_paper_pattern_tube", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d74e3906667f2ee92a759449ef5cc64c3524bb52f8bbe6666b4a05597f4dabc9"),
		new("item", "medieval_domestic_personal_account_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "20e7468e091d184c792f90aee0ec155d60e31484a77d874d0f87380ed8602681"),
		new("item", "medieval_domestic_ring_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1a4ebe0cf0a916101ee4d1631a22f25397e540acaacc7c2eddd2d2239cf8fd4"),
		new("item", "medieval_domestic_ring_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "36d62f3813688b93e67920e732dcec8a49fc54ff53fcfdfb054687d3e0d4e6b3"),
		new("item", "medieval_domestic_servant_linen_hamper", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd197a7792a011b8355617f2d965679b54c4121baf29e8765d7596b8f015bc63"),
		new("item", "medieval_domestic_shoe_carry_bag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3426ce5b4e31154df35db1e17d323aa196230f65758613bd7400ccf7a5adf572"),
		new("item", "medieval_domestic_small_prayer_book_satchel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ecccf7c4ecb243192d50e7d3b6615f97381628689c4f2c7abc580f8aac08d9f"),
		new("item", "medieval_domestic_small_table_surface", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d881bc5f12436db5707dece17a940af658b7a7cdd387e7eb1a0cf6f98a377ee1"),
		new("item", "medieval_domestic_tinder_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9c1c17188027361e11829c6beca3d6b442ea0b844c72675a730572ccf39f953"),
		new("item", "medieval_domestic_wide_cellar_shelves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e074feda0976f10a0e3ed804de1be92dddaf9d0e3d461536b9ed89703b768b36"),
		new("item", "medieval_door_religious_chapel_door", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "32f9ab73440b26837fc24319bceea26c080a92d27d9e89da960660a22ca43397"),
		new("item", "medieval_door_shared_poultry_yard_gate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "668bd5ab0be1fbb396c1943749344aefd9c38fe0c856143eeff6d12071e340e7"),
		new("item", "medieval_door_shared_wool_doorway_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e24fc0848b9ec913baf40536b79fe07debfbbce512da172fad846545b967a6f7"),
		new("item", "medieval_drug_henbane_fumigation_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "117f327205cb897ff3ab7985b12df54140099c726ae24d6d7aa72e7fa61a1b1d"),
		new("item", "medieval_drug_mint_infusion_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d84c9c1f0e11edbababa2986383e87a51d4c967c863c80846aa7a462af7f4d86"),
		new("item", "medieval_drug_resin_herb_fumigation_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6be33b757a4694829463686dd8fcf9e7636f9857477aa8e9cfacd6330bf76bd6"),
		new("item", "medieval_drug_yarrow_styptic_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a636befba8b0d14be2cf1e129c212b5f9649949e5824a3b2e870a6346b01ece"),
		new("item", "medieval_eastern_black_klobuk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fccf83ae011ecb868bf6dc4e38d4d8421f28635ac5ff0f1caf94d412eeb13bf5"),
		new("item", "medieval_fine_cotton_dhoti", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "19d2e14415ab8b6907cc57c9a69fb3085c2041e51409d570e95e89a9ec25c676"),
		new("item", "medieval_food_appam_fermented_bowl_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a6a307452ab7f54c374108b358fbac79c361a0a38eda2df58d6aa4e121084a7"),
		new("item", "medieval_food_bird_filled_battalia_pie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e39c22ae929aaad12c3c99a7f43c8b7836311fc41705061048db15f9bff2c35a"),
		new("item", "medieval_food_boars_head_ceremonial_service", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0727fd073c8a9fee62b5569bb63d6bee1ed19265170e195dfb5c133406fe4f2a"),
		new("item", "medieval_food_byzantine_fish_roe_spread", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4341c3a5edbf5d543fcde2f7ea036677488dfeb93e712ed77586ba4c240974f"),
		new("item", "medieval_food_byzantine_monastic_lentil_paste", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c920522807f3e079678009cbc3915b0182488aac88f748f270f164982ba61b2"),
		new("item", "medieval_food_chicken_rice_blancmanger", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6948bc266193bb09b7409019604f2f12828e54b8231a76f7c60cb41d95fbc84a"),
		new("item", "medieval_food_gilded_marchpane_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d06e300bfc246e4e207ecb3d7b9ad40f88375c0a4295c8e0d3d8e8a1649410e8"),
		new("item", "medieval_food_korean_mandu_broth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "397b62a9944b1065bb2dc1910dec665195b460b8e0640d62647a88f363cf407e"),
		new("item", "medieval_food_monastic_plain_khichri", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd1622d913c6cc834ae2ae108bd56ff11be2b18643ecf7bcab8e5dd802807a15"),
		new("item", "medieval_food_rose_lauzinaj_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0928277465da794d4d7e1f2e1b7dfeff341c3caf12c44e90a740e3ac7f9b5018"),
		new("item", "medieval_food_royal_betel_spice_sweet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "62a31a004bec83b004f015a9f96c650c438f723fe3fa9616aca7814d7437fa27"),
		new("item", "medieval_food_saffron_milk_rice_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c3ab23cc7bf241305e12abc94034b0b82bf9fde8d6e2a65f6d6b1557a8152a9"),
		new("item", "medieval_food_sahelian_army_millet_meat_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "31ded582294fe12717eeb983bc91f04d83ae3584f02a74c8bb7797ac081d506d"),
		new("item", "medieval_food_sanbusak_meat_triangles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf42c61336236dab73807944170d9e76b647ccc567748e5b12b68bd4181fd5c3"),
		new("item", "medieval_food_sultanate_spiced_meat_skewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e387a3674acca0c3470313a90d38dd1c63beffd00b3fa9208ea38f6d9978cc6c"),
		new("item", "medieval_food_temple_ghee_rice_offering", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd234f2fe9a709e719e4d5389b1f805ccebf055d01a27a4833a9da0449a93a17"),
		new("item", "medieval_furniture_dyer_sorting_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c0678a5c75b126fa6dcd34f9a8cf2f265bdf5c3f34d0749e25ab10278758b77"),
		new("item", "medieval_furniture_east_asian_silk_cushion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf3da01c452894e2ca849e7278e3695185ea409d73fc202746e5a992112b088e"),
	];
}
