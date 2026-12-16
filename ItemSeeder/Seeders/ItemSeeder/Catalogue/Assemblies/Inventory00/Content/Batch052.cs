// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_writing_carbon_ink_stick", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb071d9d816dbdbdc1714dcf9c57e15bd48aefc46e245074a806158bb30028a2"),
		new("item", "medieval_writing_cedar_writing_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "07daf4202a22fa820a39943524fc09dbc6175c45f28e7ef846b8795ade708f19"),
		new("item", "medieval_writing_chancery_strong_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c2ec2caa31300c242faf637103b02333b06bad1de540798a87939e7cd9a11c5"),
		new("item", "medieval_writing_document_sorting_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8a03beca342234e7d0f421eba360cca7de55f4e11095b13181606e329da30e0"),
		new("item", "medieval_writing_double_ceramic_inkwell", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7946c204e9833da218b4e6fe57bd08297a32599e7e3add1726e62dfd2a2080e"),
		new("item", "medieval_writing_east_asian_official_slip", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "81815d38b5f4ecea6312fe6fae6f22b9e87f88a65376b6b93842c37888c04505"),
		new("item", "medieval_writing_gold_leaf_cushion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d00bd3ef5fa89953437c4b9aff7ec3b6112fe413f48ad53095f3b389029aa6e"),
		new("item", "medieval_writing_green_pigment_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d41c21f47cfe9225fa8d49088cf4de025328c0aa2d8b0339168068532353d6f0"),
		new("item", "medieval_writing_labeling_brush", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "66ff31848673a0dc2c2d9cc40265ed402fcc6859bc526858e065f0fbcae9fc62"),
		new("item", "medieval_writing_locking_document_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d16e57bdc412f0cf7a8b3f1dbf2bfed5d4c8efe654c2904d0739bf644fd39c54"),
		new("item", "medieval_writing_potsherd_ostracon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c07a3c913aee696b3ac3ae9941be588018bb6c4164741ffd4538377eb7e0626a"),
		new("item", "medieval_writing_quill_curing_sand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ac3287fc4bb67c01c8322bc6257bd70cb1fc433cb3792db1dbb846fd04f2e8b"),
		new("item", "medieval_writing_rag_paper_petition_leaf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4b8b95d209d91dc0ec5f545683c241109ae9d6e67c60188edcbac1ee2882b96"),
		new("item", "medieval_writing_school_tablet_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c88684a70b9fa06eea99a1aa0a4d965e70c4bf2015da638f6f34f140a6453af4"),
		new("item", "medieval_writing_scribe_tool_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa769a7c94e5aa070426d4b0ce0abc9fe4d57c06d86cdeed35b983a481b5a045"),
		new("item", "medieval_writing_small_wax_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "15301d5bfc57b4fac1ff1cfb766b73b5f2c9941c9f4bb6ab9ad42a172f0324b5"),
		new("item", "medieval_writing_wax_tablet_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6496716ca9ee8bbbd8e9f88fe5de2c67efa64383aa0cf8fa7e3f4c6efc289369"),
		new("item", "medieval_writing_wooden_account_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80f1e61b71a3fc8a2856e4db9c6954236dca6db24df5dacf4dbc7efecc0ac1cb"),
		new("item", "preindustrial_door_bone_bead_doorway_hanging", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "220d6b2a524bb7716e48c398e984efefdd00fc668c6f58bcb5d54b8b21adf1e7"),
		new("item", "preindustrial_door_courtyard_gate_22", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f259e2d190e1e43928abfa5c0175d8af1ad74cd4cbd50c4b17137c5f84059f8c"),
		new("item", "preindustrial_door_escutcheon_75", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5da7a14c48841565141f54f31d04c792acd283600e7998531848f919111033de"),
		new("item", "preindustrial_door_garden_gate_24", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d021ac697a756cd6b3a351cfdcd86e2ff0eb9d92c6d9f84663d11986b8cbc2d0"),
		new("item", "preindustrial_door_grille_53", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6ce17b04d73dbb86debc3ad9e7f1bc364b369b7782608421259bf373edda0a5"),
		new("item", "preindustrial_door_hook_latch_56", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "69952d65ed20df9d3214cf3552a4b3f9ae232007bd22b97708718b9d8d79c5d6"),
		new("item", "preindustrial_door_lockable_door_03", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "94aef745e30b56d58bca37f03ee9109ba4f401d1a1126a27b8042a25038ad4dc"),
		new("item", "preindustrial_door_lockable_warehouse_door", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8d293149dec21dc1b607d0428bf25ba415df0ec0751808485554dd7206a0a88"),
		new("item", "preindustrial_door_master_warded_lock_63", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6046441e2bb2015863d7f638bab54672d53b8a7f6143aea15877131f71e17f6c"),
		new("item", "preindustrial_door_warded_key_79", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ef5f3f9728e41b4d6ace93c7bd67b56dc68dc906d851614dc2b5c2c852cea56"),
		new("item", "preindustrial_firearms_ramrod", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ec0a3d26149c33316942bcd8efae578668f1c7d6ff7f570c27af5546c88cbe9"),
		new("item", "preindustrial_food_ash_buried_flatbread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f85c4f936f0a570405ac38e9c76db7758f8e2874eafebde76dcc46a5e9e840ba"),
		new("item", "preindustrial_food_baked_fresh_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb9441e740575a66fa9506a8a0394b18aeff90442d301afe6e52a8882716bbed"),
		new("item", "preindustrial_food_baked_noodle_dish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a2a3a848acd5429814aa77840a47957f1015cf23e24eb59265e0cc98b98d1d1"),
		new("item", "preindustrial_food_barley_campaign_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d09cda0fe160e68cf9abad6c492ed3ed07a1bc760080cb1f62384b39c5eaa45"),
		new("item", "preindustrial_food_barley_salt_cracker", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "68912104b98b76aa2c78f27ed8e0c2db946af4a8cada15ba5fde79d3ecd17e07"),
		new("item", "preindustrial_food_bean_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fbb68dabf2dbf3c041f1fa1b48ee04a19abb0126339d8a26c502f61d9e05bfd"),
		new("item", "preindustrial_food_bean_meat_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "17597dfc91519bd4dd151a0440fee7b3bf5098444ef157f76e3c726760ffb119"),
		new("item", "preindustrial_food_beetroot_and_cabbage_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f075221be4c3d1b31554536b1235fd5fedfc34038f68fd14c8d3bdfcc450e9f6"),
		new("item", "preindustrial_food_blue_maize_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25ca22a668d7e9d228f5be4e59c63e85e52cfcacda13a0c4cb8edc0e0bf065dd"),
		new("item", "preindustrial_food_boiled_cowpeas", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "47196acf644f831965bc284bd2bdd1296b650ac56f453307b3f54d26f5df1774"),
		new("item", "preindustrial_food_boiled_onions_with_herbs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eab8fdd7286d189a1810f1b84617100a84ac25dca43b52ac3aabb82479725d1e"),
	];
}
