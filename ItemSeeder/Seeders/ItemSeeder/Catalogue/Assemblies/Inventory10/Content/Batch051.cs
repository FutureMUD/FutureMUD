// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_military_fine_throwing_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbce2a29d4e9d342e09a327e9d93c7152870586fda4b65c14b28cf227da72ec6"),
		new("item", "medieval_military_flanged_steel_mace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff9c81260ff94a07b0b4eea185f65421f25d296ee7d5a701b46c2ba28c7fdacc"),
		new("item", "medieval_military_flat_topped_greathelm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e345395aeb0ccee8fbcdbc20abc8f7dde9f135fdd572e598d1ddf5e224bde96"),
		new("item", "medieval_military_heavy_padded_coif", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc7f5f06b2541f95b77aabb77e9f16d4d76c91d3ca59ac17045a7458248d2481"),
		new("item", "medieval_military_light_riders_throwing_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b41506bc1b8148904889e49b2882bbc27959134f610c639c8f4805cb4954cc4b"),
		new("item", "medieval_military_light_riding_spear", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c3483ae3462a7a6ef382af6c410191b4766b2b2907c8e3da7c41fefe7fede56"),
		new("item", "medieval_military_mail_backed_gauntlets", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "65b5ed8429a0e175a5d9e6d496fc19a360ff848968c1e80199f8996b26dba1fd"),
		new("item", "medieval_military_mail_mufflers", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1f134e46246e95a76b13a035eb41bd8c736e3d52c2475ed5a62e4ada6deeac5"),
		new("item", "medieval_military_nasal_spangenhelm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e18934ffb6a606d7131b078f06453e6b663560f9ee0ab91efc37d9862325cef5"),
		new("item", "medieval_military_painted_hide_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7807b7aa187f4dbed5896ff6a9525875b71de38e0daf9463983cb149e57f31b1"),
		new("item", "medieval_military_plain_long_gripped_war_sword", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d0b7892d904e74a113bb213348a0f6b35188a51bcb0c724b97c4cc97229d72f"),
		new("item", "medieval_military_plain_military_pick", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "be5633c2b57646235dc566ccdce9b57486a0b3293ff143446783078441b38d89"),
		new("item", "medieval_military_practice_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c60418cbaba44bf9be6cd4986c1cc12203f736b317e14d1555001dfca7bdb9b"),
		new("item", "medieval_military_rattan_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "339ec53540ff76f883e8e4bb9740a2f1820eceef1a92bf312aaf542cd9f22f86"),
		new("item", "medieval_military_rawhide_dhal", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8828d1bf37cd3c4ac3a846d2b158f0ab1e8cc3026a456dc6983794c491735576"),
		new("item", "medieval_military_riding_weapon_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9f29c44d789ded64e76ff4c3216d3fbe57628d98cc0fdf2e74c87799cd30726"),
		new("item", "medieval_military_rough_rawhide_knife_sheath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "853ba98644b24c736c734a3b96b05b4da509e464e1b1a34414b30aff27bcb141"),
		new("item", "medieval_military_simple_breastplate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9badbd058a9bbc42739a06ccf7bcd93c41f95a57e3693ff210f168c25849ae57"),
		new("item", "medieval_military_training_axe_headed_polearm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "de78cad15fb67e0a0bcee4517b36c2a983722678ca36a9fcd22058ff7116c0c9"),
		new("item", "medieval_northern_stave_door_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "404deb4a2c4e7b4d21f1520bd8ce66ee2bb8c3d0be504cdfedd658092f9988b5"),
		new("item", "medieval_patched_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d2241ef690042d8e3ca5bf0652c118c4885ae7d3163043b9895a094a7d3aa54"),
		new("item", "medieval_plain_service_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "22941e0ef559c5e873e7ecb131ef5f0f3b8620268d49919a17c1dc6abf322652"),
		new("item", "medieval_religious_oil_cruet", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "706f9304f22c97f368539aa994044c27e22302fed9eb0b281760af0525df6dde"),
		new("item", "medieval_rus_town_rubakha", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cf75f1ebf08d39befa9c49c33264f4f438cc57421f4257888ed0900e5deaac7"),
		new("item", "medieval_shared_plain_warded_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "73ac674c39834f2a2c8a597c5545fbcd6e4b98609a7ea6d91cfec69098196b6c"),
		new("item", "medieval_shared_small_iron_keyring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "518c5210444f867d0e8609782dda275a6ad44b7a1867341cc69806b7eed6cf25"),
		new("item", "medieval_shinto_votive_tablet_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1cdc927f721a90df81a13c5e4e94f33da6957e9012384a90497e457015f21360"),
		new("item", "medieval_silk_robe_sash", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c6f504093330c88c58efa2a13987176c8d81d6ac8e28b6e9b932af65fa7e32c"),
		new("item", "medieval_silver_hairpins", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "31dbb7eec46f55b21bf133b54218a00be9def53df82d82651e833a70ef0e65d8"),
		new("item", "medieval_sufi_coarse_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fcce6acce249f0f6c985bc3d283bb09bd7d702c1d3f1a2ca6b3554c86d480a70"),
		new("item", "medieval_tableware_almond_milk_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d17e2badd3b1bd38c69dddc9913b3c3a3489f9f9c6523621833ee0f417fb8648"),
		new("item", "medieval_tableware_bronze_goblet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7c4e4bdec7e5892bbda6c3a85c07cb7c1eaf4ef2f4e228dd8e178a5cecd4062"),
		new("item", "medieval_tableware_ewer_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "842f85f19e12b73ab25260a3f5c4d491188a7292a0e78df30e3e5bed7f43953e"),
		new("item", "medieval_tableware_glass_drinking_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f0d83a44b529225e5b327730217c89692caba0b0ac1d93eda4b11de9c773135"),
		new("item", "medieval_tableware_plain_wooden_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0d533250d0a909f62a8361f1732290512ca485c732ac408b64950757e8def22"),
		new("item", "medieval_tableware_shared_east_asian_rice_wine_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b1cb140a0f67e405bc4b27fbda8e13dfa26365c3e7d1fbf869311375b5756c4"),
		new("item", "medieval_tableware_shared_east_asian_soy_cruet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "86e892a54c8ca22cf99c3cc353959ddc80f2b46418d3fc76177fcdf2cd47fffd"),
		new("item", "medieval_tableware_shared_south_asian_thali_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "adbf428972f0dea91450037e337fd5a5140f49cd41deee83140a65a13bc0d3c5"),
		new("item", "medieval_tableware_shared_western_european_gilded_court_goblet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f97eb7b168d5d21827179163d480835ccfac72f542ade78c557b97ef7248ee66"),
		new("item", "medieval_tableware_shot_sized_medicinal_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "219fed60094e19ce0b19c0aa0a9ab24ad36829494c6be9cfb0e856cd2ce449b2"),
	];
}
