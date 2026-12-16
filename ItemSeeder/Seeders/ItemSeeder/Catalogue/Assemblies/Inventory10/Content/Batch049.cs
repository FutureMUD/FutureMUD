// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "medieval_food_swan_gilded_roast_service", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6f904d72eb68aa1226e5fe32da1c0b1feab3fa17e4be992568e8963b2e3b489"),
		new("item", "medieval_food_sweet_bean_zongzi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d7c971e3f598bb09ac9304a99d6f49ed4e001d19764ab1ab205a05f66a904a8"),
		new("item", "medieval_food_tutmaj_yogurt_noodles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "590a6e22e4feef588d43613f74029765078fddd55e530b9f42eba1568e7c4704"),
		new("item", "medieval_food_unpainted_marchpane_figure", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "052faff7f176d67922078e835f14b094c26c23760a04c642e2de22f9a4f37bac"),
		new("item", "medieval_food_yuan_mutton_baozi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c5d60eed3eba4f1615b19ccd4d67301a6443070fba4878c1e506b2480523218"),
		new("item", "medieval_frankish_knee_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "077c8249dff0ffd96c5d7824da5aad4e74e54a7484beb2d54332a40148a07952"),
		new("item", "medieval_fur_trimmed_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d22ed6f4b1e276b80673b7c01d12d8b12630f511ae894fe25877342a525cf318"),
		new("item", "medieval_furniture_document_sorting_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "221159ff77aaedaf6d48aac899fd9ceb56283cbe3be34d173e06546944eafdd0"),
		new("item", "medieval_furniture_east_asian_cot_frame", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "43c8d2fada71518e30eb29f9c048358c76fb5da97440b07cbd803736ad5dff74"),
		new("item", "medieval_furniture_east_asian_daybed_couch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ffb6f1bfb16cd42689959370e44a1f9c8a21384790650821006461a184801da"),
		new("item", "medieval_furniture_east_asian_round_stool", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8596dac7ec981e8c4a290a380d873109d847919dacb2bdcad2331c822e003bd3"),
		new("item", "medieval_furniture_fur_sleeping_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9fb3be4011655e096e7810ea2aa3b0396fd763a489761a86bad992b255f1b35"),
		new("item", "medieval_furniture_hearth_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f53759267a945a360ea85126076257a15930d25eff028136673f1c226b8e1d1"),
		new("item", "medieval_furniture_islamicate_cushion_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c50012c65ae69aae84ad853456132a62e09d5cce054aa5cb480811bddea1a6b"),
		new("item", "medieval_furniture_large_floor_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a181b1839bcefa947e987de333184cd52025e6664f807ccaeda4389377f36ab"),
		new("item", "medieval_furniture_mediterranean_low_couch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d1d5090689d1605312b5dd54b201ed1a99946b58ee56e79d59525dac311eddc"),
		new("item", "medieval_furniture_plain_writing_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b283fe95f9e7419b41d61d687c84271a116930d77a42c5b7db4a94e4a5de50a3"),
		new("item", "medieval_furniture_simple_rope_bed", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "68571580b3e9801c575d71375c21dd872605f4c4d5a0a80d4eafd4f076f6a43c"),
		new("item", "medieval_furniture_south_asian_chowki_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "93194ee0cebbb498cb16281d6c8825a72b8d4fdbc5cf0175fabf2a5c598f2599"),
		new("item", "medieval_furniture_south_asian_floor_cushion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "22840059758cf5f624940859f966ace017c6588cc9f4e47c009dd4f8f27f145a"),
		new("item", "medieval_furniture_western_refectory_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b89831edb75628c9ee23eb698960cb14b7d653474c16c3b6478090824004bc9e"),
		new("item", "medieval_furniture_window_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e14b1724a86e365f494873843b39e136c6c0459f2f73b5d2513bb4787bd951f2"),
		new("item", "medieval_heat_steppe_portable_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88edb56d80a4f435480c8b7899c17a43ec2d1e1fead86edd51766ec1df8bdd37"),
		new("item", "medieval_heavy_beizi_overrobe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b6487f1fe55d67566d8d70b53a2ab7be46f9fcb3e19f8ef2f73595e82bf58cf"),
		new("item", "medieval_heavy_hooded_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed8bc6146bfb76647de6e431af164d21ed8054ed1d851e737d00ef3a6393c9dd"),
		new("item", "medieval_hindu_stone_offering_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8c2ef8918891280caa2c2288d47a51ae9fa908f743d09a1dd3de95eac5604a0"),
		new("item", "medieval_industry_stock_repair_supply_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "837ab0a9e8cd8aff58c59550ed118a07ead4796cf756cef26ebf30d8f19e6755"),
		new("item", "medieval_industry_stock_weapon_head_blank", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "807a164c81065a31fd320351e47f755b98f87a0c410d81ce118d78cf7e5273a0"),
		new("item", "medieval_jain_white_ascetic_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "009296707cb9b4d53999ef6db5d538755c0dbed90617f401426d351bf892f1cd"),
		new("item", "medieval_japanese_eboshi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "389ae658b054001f80e23edb68b456587fbcb2c7020a94f11dde6d4e76f3f8a1"),
		new("item", "medieval_jewellery_garland_dried_flower_neck_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "da56f9d2a17146aef9f43cfebca1245da4f52101344204042a3d1ad6ecd01c5c"),
		new("item", "medieval_jewellery_garland_dried_lotus_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e839ae2d9e5bec48e89142398f0a5c86a90488d1fc070cfd8b0270040bb72748"),
		new("item", "medieval_jewellery_garland_fresh_chamomile_wrist_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_chamomile_wrist_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "aaf48b700dd35058cdce72e8f47a3bd4956368ea17983a045f32ef2b4aeaf550"),
		new("item", "medieval_jewellery_garland_fresh_daisy_head_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_daisy_head_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "3ca66c4025bf9793846258998dd721c4a2623818a89f3cd8585de3aff86b5c01"),
		new("item", "medieval_jewellery_head_motif_hair_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a2f635cd69959fac69fc42d081ebfde20c6f61afec9fd864ae9c8ff753f8139"),
		new("item", "medieval_jewellery_head_silver_gilt_coronet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa1920f4d517326c5143415d158c28e9db32a666f68ea3f63f3c110123795ef0"),
		new("item", "medieval_jewellery_limb_copper_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "493cf7bf36e6541cf38b20aa99b7826c67592a2630a0ab510dbe51139be9d38e"),
		new("item", "medieval_jewellery_limb_leather_cord_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "353fce313881bb00445b042489df1a02fa227acbc177e2b6c8219fd2447d55f0"),
		new("item", "medieval_jewellery_limb_shell_set_toe_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f990359d1e6b0332ffda32ce4ec2524193b9d2a606fa56b0465260f9ca1b0b5d"),
		new("item", "medieval_jewellery_neck_bone_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd537a5bc8a992de4e20bce18b0ffeba0dc19434bbfc7a514ec36318288ed57f"),
	];
}
