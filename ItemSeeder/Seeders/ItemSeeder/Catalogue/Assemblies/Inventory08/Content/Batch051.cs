// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_mediterranean_bronze_box_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "74c30833fa8902a01950fa06cdcdbe6240de30594ba2a64e907dad36696a2c5f"),
		new("item", "medieval_military_broadhead_arrow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfdbbcbc1ad1c9c3d3e46bad861c048c7c450f4b1b09015122db7b1c311f5d57"),
		new("item", "medieval_military_crucible_steel_dagger", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d67246d6570773ca9bb833be5124f4792db7e963e8dc1648ba9c9bbdced49a0b"),
		new("item", "medieval_military_fine_horn_recurve_bow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc743e95d89fdfc37752ba3c542e591c39d5ad36924e14f6b957085b0803fde4"),
		new("item", "medieval_military_fine_lacquered_bowcase", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2d11f71cbe42283829ae075bdcc18ecd545555bb25dcdacfec8cffb455cd312"),
		new("item", "medieval_military_lacquered_lamellar_cuirass", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "df10182746533b9d5bd24980850900c8ac75f2a7234a939cf3b08ee9b995ae94"),
		new("item", "medieval_military_lacquered_wicker_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6163573ccfe39630169b919fdf3c8214378cb2c422f3dff6336772ef57ed9ae1"),
		new("item", "medieval_military_leather_poleyns", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3dfc6c22514e23a3f0a1b44d8a52d7c683860eb6e6af0f340f401ce10ed52435"),
		new("item", "medieval_military_mounted_harness_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa6bf665f6104384af48269d195425c59a4efe3aa1322c383021725aa62d65c2"),
		new("item", "medieval_military_padded_chausses", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "83e75219b4c091c0cb3a5a87740943e447311bd3d92c417dbe496badc49247d3"),
		new("item", "medieval_military_painted_adarga", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b79bfa9f9f683bc9f06ff711d389394503276ac7cae471ed365dc728a519c0f3"),
		new("item", "medieval_military_plain_battle_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0c6f4e58c811a58da740a7596db11358031a7cfbeeee5c261fa60c473e97052"),
		new("item", "medieval_military_plain_leather_knife_sheath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b991b05803162598cfc53993731f5add06ada995d3c678c39a3eee0ea932de36"),
		new("item", "medieval_military_plank_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "47d72ceb93d9d13f807db8f81ee6d57936cfcb92097e3d4fa8570c0784bd6b70"),
		new("item", "medieval_military_riders_side_quiver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "375724b8d8024aba283d915ce6b49097d2f07ef04382df88e056d456fcab85c0"),
		new("item", "medieval_military_training_mattock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "88683e2797d096884fe79dbb22dbf734c297ae53a0f8ef0d7451bba13a7f7a50"),
		new("item", "medieval_military_two_handed_waster", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6fa127f8bc2fd5993f3365368dbca47ccbc96710a365a221917ab1f6a51825f"),
		new("item", "medieval_military_worn_iron_dagger", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8503e28328ab467feebf9a262d3d1cbdb7759b54d6d8cca715d86e5eb4eb6e9"),
		new("item", "medieval_north_indian_rajput_cotton_shoulder_bag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "99f537d07e8fedcd810d98db130562c256f22d49822d959e4ca088398544a11e"),
		new("item", "medieval_pinned_wool_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9bd320f2e112b5b8240cefa00335971d28feab4f70f9da7fe1b8b632d33b1124"),
		new("item", "medieval_religious_incense_cabinet", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca3ac7f5433ba3ec98f17cf62acf6d8d64860bf236962290a57288e5ecdb92d2"),
		new("item", "medieval_religious_long_congregation_bench", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b2f8cb157b5aae549ffa58b78a0c93d88d6346fcc3b78301344bdafe99c8074"),
		new("item", "medieval_repair_composite_bow_repair_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc148730347fa4e1789f5707b2d4315b31238fd44783492386a9d1afbb1573fd"),
		new("item", "medieval_repair_rope_splicing_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5548ae88d8181e20069f1829c8fab86a7577f3b22a21d30c51dbee739776bdd"),
		new("item", "medieval_repair_scriptorium_repair_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bdfe4c6ad5cdde7a854ba084517665c2d06e9acff3d32bc5c4fdb34481b66737"),
		new("item", "medieval_rope_soled_hemp_sandals", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf9260c7f8a4af622ee320bc3fe77499c5eced18e4e90565136e489f111c6586"),
		new("item", "medieval_rus_linen_rubakha", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "741a8c07901543133a5107121830ff26f0614e5e2a5040260b1056a3f2f02eee"),
		new("item", "medieval_shared_fine_brass_warded_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bab6d52d220d64d75a4035d40c9632a3cd4b4e86b499a63bccbe13617e5db169"),
		new("item", "medieval_shared_household_door_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a35c28833578bc79e2e17e825fd3eda9f48cd0e71b26209099f7fbc0327510f3"),
		new("item", "medieval_shared_iron_strike_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "abc2d9f86be5fdff840da03bd487352d3ce51b38523e27c8d7f9998fb27b307d"),
		new("item", "medieval_shared_palisade_gate_dropbar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "36c126f65601412240fc783886da5ef9f93c60fb387ef68252ba1b7816e32f54"),
		new("item", "medieval_shell_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4eada18e6cac1450c4ca99c93d2389df87f89845b3ebbf515ffbaf48ed20e3c4"),
		new("item", "medieval_sober_lecture_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e43a4463644a35f70daa170b9f26ab1d32f3cc58fa98e7403850aed3a658ffa"),
		new("item", "medieval_south_asian_broad_loop_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d24ee0306f44e70c4dc57141828d5e2dd896c0eb2b1b6158a65299704780ef79"),
		new("item", "medieval_south_indian_chola_bamboo_laundry_hamper", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6824e4ae9b5bee838afb328ef426a18e19faaef9646bc11499469143f9d83fb3"),
		new("item", "medieval_steppe_turkic_mongol_leather_horseman_quiver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "220bb0865eeb0edf9f33c91737f9d41625c2630a6d26ab7d79c1fc3f6224e332"),
		new("item", "medieval_tableware_brass_oil_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7dfa06a6bb54fae0ebc26a1112b603c97faa24cf55adb20bd5c1b681a129e0e7"),
		new("item", "medieval_tableware_bronze_ewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a77a7607ab34a696da0848d7cfcb7e73ec945eb31ca208895110c99be0c9c9b8"),
		new("item", "medieval_tableware_bronze_pitcher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b47f925995c932f4be233498e7b32b13458ce9d0be6b68959c8a39091316213"),
		new("item", "medieval_tableware_covered_earthenware_jug", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d6ed37b9bd25a261cc7d3e707a207a88368a17273aeb82e62aa4eeeeabe56d0"),
	];
}
