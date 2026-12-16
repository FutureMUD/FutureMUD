// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_military_wooden_crossbow_bolt_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "98c5f80e38b330d8e71f4e42740b71b2fd886e0efdb331e26ee0a421752dba1c"),
		new("item", "medieval_military_worn_hand_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca256b6fa86c5c102263a4a94b736c585fce39f6fdffcd1648a1baefccbd9530"),
		new("item", "medieval_mounted_trader_coat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae42c228eb03fadb60920458e276def7d69229e708591b045536f61a5fb511ee"),
		new("item", "medieval_north_indian_rajput_teak_clothes_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "04bd92860c0fe25b43e0a16cbf6dcecd9808e55e50c0d957fc9a1ca41d8ab873"),
		new("item", "medieval_religious_wall_shrine_shelf", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9748596b622d4b3e7d703c3bec5a80570f1bc0c7bd8d7ec2e97deee531099f25"),
		new("item", "medieval_repair_cloth_mending_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dadc1cc0c0e5b1062cef17f76a569bc10f5dfc62e0d3bcb5ab423f454085b7c5"),
		new("item", "medieval_repair_fine_hard_organic_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf1b1f58fb9333dee33ea9f6819272faa89cf5b75bdc2be6cb552f9632904291"),
		new("item", "medieval_repair_leather_repair_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9c9aa9a522eaa51ec3e0d061a858f9fb79b8ce4a54fb92d21ca3c98427695ae"),
		new("item", "medieval_repair_woodworker_repair_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "adfea2229f2ce2da0fbb51a4f9586f4793bad0bf9b2bcc716f43ecf6a4352aed"),
		new("item", "medieval_seljuk_ayyubid_mamluk_tooled_chest_for_wares", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba138f7ba6e948bba36b923937036707a8321c8aee906bb70a02e1b0f94b4911"),
		new("item", "medieval_shared_excellent_bronze_warded_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4308494996c82e2eed619ec2f847105c0afc0276eed363180c988396a61d75c1"),
		new("item", "medieval_shared_large_keepers_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e6472558aeaef3ee99a335cfff0aa7677bffc535e63fc453c99f2de7a0f66fd"),
		new("item", "medieval_shared_lock_straps", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c585ecd1a2d0a2d4f7f9ff4d3008f03ca5594ab2370cf368df5f23b1e1d63563"),
		new("item", "medieval_shared_reinforced_iron_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "519d2285bf3df6c8b83607a64b237d75814d880813a9760ce82a12c54baa9b14"),
		new("item", "medieval_shared_storehouse_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6798a4f3927ff9603d4246f5270e170e89295dad0af0f49dfd9e83b9c1a56b0"),
		new("item", "medieval_shinto_kamidana_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8cb09c12d6f1ddc674118e16e09e97fbcdf2dcec0a4b9e587770b7432366ae2d"),
		new("item", "medieval_song_changqun_skirt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "306867f7c82c84b856b9bb51550d38ac450e1c6f79f574b7b61d42174727d26a"),
		new("item", "medieval_song_cross_collar_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fb5c33f30c69f061dce398ee8c7f35fa429badf7719f4b8f3520484050d4b07"),
		new("item", "medieval_song_headscarf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae2a027bf8621823b7a592d898219d38bbc314b45905e0048b295f5293763ed0"),
		new("item", "medieval_south_indian_angavastram", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c15b2c9baa921d3726027c7aa83776b26e9c2bfc9880cebd285f40aa778efb7e"),
		new("item", "medieval_south_indian_chola_teak_document_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b44323daf16cc1d44eeef2899eb2cc3dc9fb046f2e09448a80ac90f517c30d49"),
		new("item", "medieval_tablet_banded_wool_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ac4c652f2d80cc5c4ee0ecfbfa9f121a995649f77d0049733a9bff518beef99"),
		new("item", "medieval_tableware_brass_pitcher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e07cb3d509e84566d27c47ed3645aea29ca339047c9e519a9f2b7ec550613daa"),
		new("item", "medieval_tableware_glass_decanter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5eb2507176da461904362456e3c258b85cb88107ee1a69204096a9a0d2ad2c10"),
		new("item", "medieval_tableware_horn_drinking_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b19a6aa13a606f23d7a2664a6b867038a78868d04063e4aec877bca33ecd04f"),
		new("item", "medieval_tableware_leather_drinking_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "054dc922d3b7532e7dc2562497725bc18c691af40cbe545eb918e676969e0485"),
		new("item", "medieval_tableware_raised_edge_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e43609428bc7090e2a5d99485d5bea633fe78a7392fd139760ad1dd017057d4a"),
		new("item", "medieval_tableware_shared_islamicate_urban_lusterware_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "48f0a6019edfbadab8f23e3ac3c2137b0bef440cdb777257d1e25989c8a94754"),
		new("item", "medieval_tableware_shared_mediterranean_wine_mixing_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "128627316e8c9b973bf92b71f2b8ac4b61fe63ab476bc433d2707fee9f7cf227"),
		new("item", "medieval_tableware_shared_northern_north_sea_birch_bark_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80fa408d8474796a75dd986453df58a63c735859640d19a547d44141bb8a3095"),
		new("item", "medieval_tableware_shared_northern_north_sea_flat_oatcake_trencher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d78191a1570c79492fd2120e53cc5dc3e8dbe6d23dc364990bcd9e089ee7574d"),
		new("item", "medieval_tableware_shared_south_asian_copper_lota", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a2a4c90e03d28eb819bf77463377c8a1e0999945c3415210ff797c01ed1e779"),
		new("item", "medieval_tableware_small_mazer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "697a23d3ea9ce6e3efb0e5a271751f5f64f246f6a671b8c82ac613dbe0e1c169"),
		new("item", "medieval_tableware_tavern_carry_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e6d5f3e52efeeaae8306442dc80d6e1c9bb38f99d4d51214d551e35e330d35a"),
		new("item", "medieval_tableware_whiteware_wine_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "34ff54b329dcf3909390c13157b182e546540fe5c51589c3f4aa4dff39cd6600"),
		new("item", "medieval_tool_napping_shears", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf0c6b8d72b28fcd9e1f6230d76804c01d515664554257419708c1b463177058"),
		new("item", "medieval_tool_oil_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b321f1377acc464b6669906df87137d394fcc9cc17df5a40c83bec57540d35c"),
		new("item", "medieval_tool_weaving_reed", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b444c08dd346bfd37a26d14af6dfc93b6aba5dfb65882f2248a8d1b27304eb91"),
		new("item", "medieval_tool_wood_file", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54e9ca24bfb72e7407ee58be916ef45a13190fd3490e803a5f3aa97d94a727c1"),
		new("item", "medieval_trade_folded_cloth_bale", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e09f4dfe2d46c78743151c2650f040d4579a7341a9837009ae51014374545b4c"),
	];
}
