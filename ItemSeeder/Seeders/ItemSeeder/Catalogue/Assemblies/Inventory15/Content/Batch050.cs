// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_jewellery_garland_dried_lily_chaplet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6422dad530991eb2e8479021ae0f6c8c5c2e650800eb392b7df0617ab62fed77"),
		new("item", "medieval_jewellery_garland_wilted_flower_neck_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_flower_neck_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "63759d5bc4e7745c6f55920fece80ec9bd5bdf58ac2079a17ab6d87ce31f09fa"),
		new("item", "medieval_jewellery_head_marigold_head_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8a2e40cf46ac85e3a93786137afd7272372889f6b5030ea9ae2245ca99cb4c0a"),
		new("item", "medieval_jewellery_head_pair_of_bead_hung_temple_rings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dce904eb5705f962890cf6a44af948e4a4540ee106475a92c2f54beb15a07040"),
		new("item", "medieval_jewellery_head_pair_of_ivory_hair_combs", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "785e6993c5ce00232960f9c9768e652261b65070429b6485b3af92a61a7b8a8b"),
		new("item", "medieval_jewellery_head_pair_of_jade_hairpins", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3cb428f64e05797e85c5b1de1aa074c741d5c2878ca7ab013e27d60f02c9b29"),
		new("item", "medieval_jewellery_head_pair_of_silver_temple_rings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2f48f115b1470d62f7b32d143c841a9028bf2d95f380feacec4a2bd3c065d64"),
		new("item", "medieval_jewellery_limb_cowrie_shell_anklet_string", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "858b09777f9424e053cb4eaa848478435be10f41cb9eeba6e18531e597dc7cb4"),
		new("item", "medieval_jewellery_limb_glass_bead_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f4a039df0e603f1470e1c86ac3c5cb99ac2dc83378d9cf2e324613ec0cbc45a"),
		new("item", "medieval_jewellery_limb_jade_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "343436a55643e6a48c49e679be39430401ac3bed7f74c87a3ebdb14fd65535fc"),
		new("item", "medieval_jewellery_limb_paired_brass_anklet_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "924d6b9e3355d40771b55e46ad11ede8d8b433be0b007dffa9c56f5daf336fbf"),
		new("item", "medieval_jewellery_limb_paired_silver_toe_ring_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d723f817bc04cbd7cfa8650395833c5c0eb6f6f953a20d67562cea2a74ee7408"),
		new("item", "medieval_jewellery_neck_amber_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f256d2c10f78b2788c53eff23b6c20107ae02b79a4567ce63df025f15e47370f"),
		new("item", "medieval_jewellery_neck_bone_token_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d90ae351d11a39c9f6ff4674ada7c55991d16a412a6fbf0fe3d6cd3f96a94963"),
		new("item", "medieval_jewellery_neck_bronze_neck_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "14c03137cf4e8be6bf523381c7375c280878536de0a9a765f56541f645d93082"),
		new("item", "medieval_jewellery_neck_rock_crystal_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d6df6085ca302e1c094181084cd2aa3d4d82a2c321b719ccffa56a9ba137dff"),
		new("item", "medieval_jewellery_neck_small_pearl_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfef81f73694ee3a81c6caa8c26be6e4de13636fd4036210927ae6df1275ec7a"),
		new("item", "medieval_jewellery_ring_electrum_finger_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0139343cf5446cedebfd5fffa7fd193134b7b695f0f7649ff1fc14687cef98d9"),
		new("item", "medieval_jewellery_ring_motif_copper_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ea0878fd4de42eeea506543315a633b25fd7227d08d11bd230c3d28ef0f3af8"),
		new("item", "medieval_jewellery_ring_noble_signet_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe71588d769a2106f487cbf48e2a6c04130f048b8c55551b36b9534e1caba819"),
		new("item", "medieval_jewellery_waist_enamel_girdle_mount", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f0441abf898f4dc241b6e2a547fd5cf750af76ce248229f7180d2f55d338779"),
		new("item", "medieval_jewellery_waist_pewter_girdle_tag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ed4b793433cb67587d98492d39d2215712dfe3f52953cb61572d6db322b5673"),
		new("item", "medieval_jewellery_waist_silver_girdle_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ea875b24d586da30bf25f1cbf03db1bf4183f032b874132784ffd436a22f2c4"),
		new("item", "medieval_jewish_bimah_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2fdf374a11730aba03caa6166c4a35a00119528a4532a02154f0e94c3bdef7c7"),
		new("item", "medieval_light_glass_window_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "52cde91155b361b9598a3d71fe215e8c3382a613df11aea8ce9cc45203108472"),
		new("item", "medieval_light_oak_hand_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "55335d83a0db6ace759280aa5d8447dd8c57ff3cc48b343501dd0d382859d626"),
		new("item", "medieval_light_steppe_horn_riding_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4cd4ee73a2bed5e399f104a2411c0523eea1b610e7f92447e44d9386d0afc8fa"),
		new("item", "medieval_linen_braies", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "032b48ee9a95750ad2397c870fa61d506572f79c53a9c6c8d295f6d1c550cdaf"),
		new("item", "medieval_linen_laundry_headcloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4efa7eb47fa328d04183d067ccbe57aa21e95b6da089a1d68d5ad2fc4fc040a5"),
		new("item", "medieval_locking_buddhist_sutra_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e213952b65fd35df279b94bef67bf78a3ebbb0acd9ba44b9efeff359a602d9e"),
		new("item", "medieval_locking_religious_reliquary_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "77165c4ae30bee9cc1a88328f808ac17213508a07e82a641a58857bd0f0562fa"),
		new("item", "medieval_locking_religious_scripture_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd205e407a501ab50abc7fbbdcd044f295be8bfcee1bbc4dab148137a66b7582"),
		new("item", "medieval_master_scholar_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ad60c752f899eb73aacf2c23e20d2017c0a633eff0069e7b32517a4d0e351ba"),
		new("item", "medieval_medical_ceramic_apothecary_mortar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc8af9acc753db97e67de392f587904611f89609caae28437a8aaead93b7a8d7"),
		new("item", "medieval_medical_cupping_kit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8ef19a1ea4a18e1f531f9887c128bb26d629fcba1155607890fa9c81af8686c"),
		new("item", "medieval_medical_gut_suture_spool", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7edb379c3b0150b0520dde6d8ec5bd80aaa5520b590a1c2e75eedc3eb83ab4b"),
		new("item", "medieval_medical_silk_suture_card", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "611a210a6c614aecddf611e41dca4835e9175f8ea60bb117d965af0f0013943a"),
		new("item", "medieval_medical_silk_wound_dressing", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d46e58badcce7996ae652e3fcad6ddb456ed209621dde97adf414c0fd2c1aa92"),
		new("item", "medieval_medical_wooden_travois", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "36e57e56758692286bbf933c762bbd33ee7563ff28e1b172f602f8ff032fb0e9"),
		new("item", "medieval_military_bamboo_shortbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "043b032deade1e2f85ead1f5b836b1b4fc16d013921cce868160ff81299fdbe0"),
	];
}
