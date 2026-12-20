// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "medieval_jewellery_brooch_horn_cloak_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff8a1f8baf1d4e98117cf989253bd55810f237e4aabfdb755be502d86417385c"),
		new("item", "medieval_jewellery_brooch_paired_silver_brooch_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "02d1698a1121144bdf5cbf483c80776604077cbb6ccf1d87b83dcb2da7bacee8"),
		new("item", "medieval_jewellery_common_knotted_wool_wristband", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1f432333c2c0015ab1c55f0e27472bd99c0c4714e6918a2828adb9354842a4d"),
		new("item", "medieval_jewellery_ear_pair_of_mother_of_pearl_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b604dd69f1c6198660f4f5d701c4177155ff3706acd5089a833dfcf4614922c"),
		new("item", "medieval_jewellery_ear_tiny_turquoise_nose_stud", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c56ba667612e5662cc51663bbe8f006687ec60108e8c98a308f9af885c742d89"),
		new("item", "medieval_jewellery_garland_dried_chamomile_wrist_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0aedb7f278ca4ae5e793cdc77db888a1b401026b8ec43aae820c92ff5996bc34"),
		new("item", "medieval_jewellery_garland_fresh_marigold_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_marigold_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "ae17336cdf9739742eec701a3e38c1d76b76bbacfa32221992ab4b8897649951"),
		new("item", "medieval_jewellery_head_pair_of_silver_hairpins", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe18f9d38423ac77fc120ce2be7d041c7745b431595c2d22c121f9e0b3e747ab"),
		new("item", "medieval_jewellery_head_silver_hair_plaque", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c67ae7bf1a56ca2e8d0775c516a40561d88c517199433329e8a04c0d2c50292"),
		new("item", "medieval_jewellery_limb_brass_toe_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b61864beb3f4c4311fed04512ba494675f0183d8ab89a709bdcdd27af6843c5"),
		new("item", "medieval_jewellery_limb_glass_bead_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5a8e029ea35fc3ce96d8a7cc9dbe78377c12278e5ec78c72f57b934ae9bf2ee"),
		new("item", "medieval_jewellery_limb_gold_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80b8fb51eb95e2512445299b82eb280ff1103e49c5a0923767e4b3ec077c6c29"),
		new("item", "medieval_jewellery_neck_carved_amber_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "db84bb2e833161a8d8ba501f2b54bf2458b088d05d9e6a8be4734cdd5c242933"),
		new("item", "medieval_jewellery_neck_silver_crescent_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8fcb216d84ee45fe3a61fb63ab1fbf52a21b257e8495c9e1ce34baeee070c92f"),
		new("item", "medieval_jewellery_ring_child_sized_copper_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d6c92c2ac0dc8da32f338daeed9e52774ca13cbf044b4974302e6c5177a2e8f"),
		new("item", "medieval_jewellery_ring_coral_set_silver_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "30f68b6a1d31546ac120eab583bf5f0b4f2f40fc42ef400de87235452eebccc1"),
		new("item", "medieval_jewellery_ring_emerald_court_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f749bf92599cc6ae161384c3c7b168d1c7e86acdbc37635b232ef986463a1f0"),
		new("item", "medieval_jewellery_ring_hammered_bronze_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa4b8fb2857b5d019fd2a25b89faad396db0c89a94f8a60d1f7c02a945e4e116"),
		new("item", "medieval_jewellery_ring_knotwork_love_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f805aafba92b8ea6bbc17bfd06a1a440edd1d8f81e938a982f0a82722b71af24"),
		new("item", "medieval_jewellery_ring_lapis_signet_like_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2587794bf52f29cde9dd5fd537e4148525faa44a78120dbc0f9454caf983b19d"),
		new("item", "medieval_jewellery_ring_motif_gold_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4c3dda913beeb7c9ea0c2b35b474dfa87964e0afc6e927faf0bc49d526a4205"),
		new("item", "medieval_jewellery_ring_personal_seal_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80bb067b11f7719abd1409511c235194fa8b4b23f01156467aec9b6478d901ce"),
		new("item", "medieval_jewellery_waist_gold_girdle_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7a802a22b45452a1a0f0e2a86a8ffee095566edc02752018bd95ea17b17d5d5"),
		new("item", "medieval_jewellery_waist_set_of_bronze_belt_plaques", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfad76689eb64e432b5ea6c866186d31ea795cad1bc837c908f1f707a1732292"),
		new("item", "medieval_latin_simple_nun_habit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "461ab9209b8d24bd4d6db873904747992c89198a9215ddd88d967068fc37fa93"),
		new("item", "medieval_latin_white_friar_habit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eff9448f517e69f81867e07409412767e998eb63950227d9833e58b0fdfe3a31"),
		new("item", "medieval_leather_work_gloves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1dfc919d894c4ff8640a8a7377eb7bbc346860702ed3a51f9ed9ba16b637ba4d"),
		new("item", "medieval_light_ash_watch_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f287cd9072111bb56e5fc1d3e5c750033d5416e49124f131c1e01dd36ea7f0d"),
		new("item", "medieval_light_east_asian_bamboo_paper_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "074a03e1a99893da77ee02d8b065f4fdff4899ee94f23b1bc21fa1a53a2a6474"),
		new("item", "medieval_light_east_asian_bronze_oil_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c21761c4023e693d02276a034f106c1560060927fffc299df4c487e5ca8ca5bc"),
		new("item", "medieval_light_east_asian_cypress_frame_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bf7b195eba42d3d063cf9181a5591bf796f38d498ff9ac42247b40194dabc22"),
		new("item", "medieval_light_east_asian_pine_lamp_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5f6e54c88af092807c40d12135aa0306ecde5509cd683e308095863c12c5699"),
		new("item", "medieval_light_fired_clay_pinched_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb97ec291bba08e12c6b641a4a22e8d389222a25301fc090cd63bd7882c1b3cf"),
		new("item", "medieval_light_horn_window_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c4ddec7adc849399467e9e55abb2440a7036edf720ed9174355f94d7297cd51"),
		new("item", "medieval_light_iron_candle_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1483ed10bb41ef929be24fbdc5612a16e22aae34ae07999af5009cf8e41573a0"),
		new("item", "medieval_light_mediterranean_brass_pierced_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e679fc9efb9c50490b7bee196ebb014336c562ccc9c21e42e11e4faacf1822e"),
		new("item", "medieval_light_northern_horn_stable_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a06d4f69c602a3c5357ec2da688a7cc4875f8b8008949c962b46360d6c774f75"),
		new("item", "medieval_light_plain_dipped_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e38fb622ba0b03082a228ea280726210e7d03536c2b92d35433761c8a726adce"),
		new("item", "medieval_light_south_asian_bronze_standing_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60dfb0bd76149233d5529ab266875df3f4a656cd5fda9d20867ec0334f229708"),
		new("item", "medieval_light_steppe_bronze_camp_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eddebddaf81fb18a39d4ed383922c7b1648626f71136dba9746257a7124a2e35"),
	];
}
