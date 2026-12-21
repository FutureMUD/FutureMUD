// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch048() =>
	[
		new("item", "industrialised_weapons_police_military_0147_stackable_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "088b6153061075afd044212ae432f96d2e6c50cd096ebe04bf116a24b5895c13"),
		new("item", "industrialised_weapons_police_military_0149_stackable_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "c76054ec8e0ce77aca82346c53f8a74eba17b1803d69825433a3f80399ce5793"),
		new("item", "industrialised_weapons_police_military_0158_field_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "4668b898d306edf03e25d9f75e7cdccf0a195f6fa7d18eb92b9dd31a5da54337"),
		new("item", "industrialised_weapons_police_military_0198_utility_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e42eec188e2df4dff17ae3086cb75d24fea3d3b098fc922c189ac49ebcf390b8"),
		new("item", "industrialised_weapons_police_military_0202_plain_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "112e5997135e65eb51279dee6d2b938af3d0aeb59d599dc054cd65b5cab63a01"),
		new("item", "industrialised_weapons_police_military_0208_plain_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa43a22a12a0f4b6e3cfcbaa4b8458e69a36101252376c2c390740b9bd48d772"),
		new("item", "industrialised_weapons_police_military_0220_reinforced_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "abde394448de0a9d097711be4e49b1e104f4271c29558c393828d2e08ceb35b0"),
		new("item", "industrialised_weapons_police_military_0221_compact_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9e0deaa4af0029f8e15e39de00fce55c24f8a954a461c553229a207b5213f9c"),
		new("item", "industrialised_weapons_police_military_0225_compact_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "334dcc0534cc70454d1c70d2645a6a38ec4db4befc9192854c367e3bbb21ab00"),
		new("item", "industrialised_weapons_police_military_0247_folding_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4722471a396e2d509f59f4dcffa5bb9c1f22b599f30b9f73930988b65bac146"),
		new("item", "industrialised_weapons_police_military_0261_workshop_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "d891b3f0e8a1dcdf54f28015f0afa397c93904b0793d07d18177c4cc31a359cb"),
		new("item", "industrialised_weapons_police_military_0265_workshop_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "e4cfc57fe26660d84e0e3b9486c12b0c4351cd02959aee3b27f9729e0e8ff2ba"),
		new("item", "jewellery_blue_glazed_ceramic_bracelets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9be24b03c0a6b97aa0e00edcdf199ab88fcfc89de52ed8dc858e88d5f25c191"),
		new("item", "jewellery_bone_and_amber_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce9b7e27a6a3e1099dbf678deb839eaf9ed1ef81d9f258d7ce0d8156d622f713"),
		new("item", "jewellery_bronze_heavy_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec223b8d25e0919a7ebba2b3e102abecab2c414d665ff1a46467aa02e0db3e94"),
		new("item", "jewellery_bronze_square_seal_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "740892847e8db27955089ad308bb0931ccb72171acde0362e633bb6e964e7501"),
		new("item", "jewellery_copper_ankle_rings_valley", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3403c630f4dec10f6a2050b338f12773f002f19be9f5a1b76f5d623fbbeec7a2"),
		new("item", "jewellery_gold_lapis_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "312f178dd98353581a59fabddc2a184fa0c5947a39d2900e03aa8c38950e1d56"),
		new("item", "jewellery_gold_pearl_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2d9d1b43c63bcbb8f21edca33c293dc5ae94e8f5b29a049aef070f63b7b54fc"),
		new("item", "jewellery_gold_rosette_plate_diadem", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a39238a99a8cdf7e226ad8b9634360cf95de45da9e2d14d6347671731ef4a834"),
		new("item", "jewellery_gold_serpent_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b887a1dba87dfe71de8c911379234866b344b573ab0762d78a75371c8a3d97cf"),
		new("item", "medieval_buddhist_black_monastic_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "85dd42280554c4c58dcde353f04a7d3fcb7a0c9255808325ecdfea20254381c0"),
		new("item", "medieval_buddhist_sutra_lectern", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1b1137131e21624466b56377e9f3d29b7ee0981fd77913bd4e032dcd175ccd7"),
		new("item", "medieval_church_gospel_book_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54b0af4db74607f40f51c3fc522a54b0989a99d40d8c6f13e05221d8aabcc124"),
		new("item", "medieval_cotton_head_veil", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a38bce17cfbb00e89c3fa29f07469d3f7ccf73d9d5fd2591c91d9868784d1db1"),
		new("item", "medieval_decor_household_wall_banner", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b700e6cfb43a9a871332a82b993dc2fea425363c213b294eacf224a3bf6c9a3c"),
		new("item", "medieval_decor_islamicate_brass_wall_mirror", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8d28d9e24093999188e6dc2be37c5467a6aeaa478a2e746739ee4906b2d3cb7"),
		new("item", "medieval_decor_mediterranean_bright_floor_carpet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4b6c231c6dfa550009abe53704efceec9a063c78b531f87790a81a1430089b0"),
		new("item", "medieval_decor_mediterranean_linen_courtyard_curtain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2233423cd36095be2ee3ce085559a41c57ce4dd120e99eac4cbedad0b8ad779b"),
		new("item", "medieval_decor_northern_antler_wall_piece", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6b6351ff88e9a3ae6201b1077560706fbad3d1f0d50d7021af1608a38aa6996"),
		new("item", "medieval_domestic_belt_quiver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "700c556c8c2adbb5b78df4e270521c357d3b1ee88deb4ef571d7bfaedf072b0d"),
		new("item", "medieval_domestic_bench_surface_storage", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "660307e07e7134802a2b6c84e32644c87fc54470e1f9c056eca55e2bf848c04d"),
		new("item", "medieval_domestic_boot_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfe0e5549379fc0af38f2da7a20e49b90dc03eeee69a8f483b43922f0ce60105"),
		new("item", "medieval_domestic_cot_surface_storage", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c633ab67a7ffa2ecefed95c9f64ea9ba2921c576931064f44e0994ca3d1dc9ad"),
		new("item", "medieval_domestic_counter_surface", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cc6dda8f69b8a4400bf0956846061a644768a1794d7208b9d8740e2779da0fa"),
		new("item", "medieval_domestic_fine_vessel_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fc4c3e11a829ddc8d97512e2bcbf947a5663a430457a7b7731038967d49eca4"),
		new("item", "medieval_domestic_folded_linen_carrier", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8815d1703af9af1e5cbf50db14904b30250a6935b66e3a9876c44bd5cc147780"),
		new("item", "medieval_domestic_hanging_garment_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5b01c7d87589344bdff41caed9df60f05c4248dabe124c195089d2a299cbc72"),
		new("item", "medieval_domestic_ivory_comb_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4e7c692ae8ede4983eb322bdd785b25c3282c3eaa37f00597cc9889c8c20d6a"),
		new("item", "medieval_domestic_large_bedding_ark", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3c4ae1f83f5f651d4af38369e7fed1deaf8e42ccb1a09620af9baa08aaf3921"),
	];
}
