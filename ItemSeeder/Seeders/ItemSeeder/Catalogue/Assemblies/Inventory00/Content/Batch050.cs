// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_military_fine_field_point_arrow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f57c9d1ab46933da23da08dafc19fb579233433a5120bb01be7852bcdcdeac7e"),
		new("item", "medieval_military_fine_horn_nocked_longbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b757c97d5e32a8025b7d65685be26326beb83e80ce5f90e31377eb4f1b386d86"),
		new("item", "medieval_military_hunting_crossbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aaf6fcd2d1d8c0d12c09abdbdbbeff34638c29933d6ac0d0c4fd02de525b9e28"),
		new("item", "medieval_military_iron_shod_flail", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebd883436c31fa6de6a889b22820fd3466e7c1f96391ecde2699d503d9ecd79f"),
		new("item", "medieval_military_leather_faced_buckler", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "705a7a561f28760e55aae0a294964c27b67a98d4a733fc70db559d87e04f0e46"),
		new("item", "medieval_military_light_horsemans_hide_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "63e592861dcb0e2f4d9a38d5b26a156a51aab7a3f859aa37919e6fd6ba469189"),
		new("item", "medieval_military_light_javelin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "462717e45df3d206c98e957f263513d4c11249903c6a4049951f9cdccbfc5a42"),
		new("item", "medieval_military_mail_flanchards", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dba92ad956c0169397d1a053ad0b24870c3f0985b1a3930f9c4d1ee776dfac9a"),
		new("item", "medieval_military_nasal_helm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "63d2da123df683cc10b794051978c95a5cb5bf1d2432c58bdf81e249fd2c9c0d"),
		new("item", "medieval_military_plain_axe_headed_polearm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb460ab3a04180235aa41b34746a5985104961178a202b33fb9129c52c0ee71d"),
		new("item", "medieval_military_plain_war_bridle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae767e4497433cf5fc03db898c3f79edd1d651ac4ef84095d49fa0643a05b01d"),
		new("item", "medieval_military_reed_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5f826c82ec0705f048b070e0f3ea149be05618abbf27e9dde8fd6fd00194087"),
		new("item", "medieval_military_reinforced_large_weapon_sheath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "909de5d3ef5931de49df6ccebb2662ea726cc8b1cb6c7a2fec7b79cef7cfd8b0"),
		new("item", "medieval_military_round_shield_cover", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c550bb78cbf630b46624bc6a616c2a9b53599923e3dfa1d5540f0ce1cb7cbaa7"),
		new("item", "medieval_military_simple_armour_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f2a062b02eecbf9fe8fa416995e0e518184776afc8d7abc5d9c4ff0c68f5702"),
		new("item", "medieval_military_spare_crossbow_string", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c5172db3a1ee8faa1cd5036c0ab0cbf3c43444ae2c33ac1b10bee16c3b22f73"),
		new("item", "medieval_military_training_military_pick", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3d2279cf1f2530bb6e28ee5dcd9f308f1219283c84faf25bb718fbaea4c333c"),
		new("item", "medieval_military_training_spear", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b78ec1a0570a66caf47bccdef0c8b2e4a9ec32d496e8cfaa943ddbd2b6d8115"),
		new("item", "medieval_military_wall_spear_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "79acc33b7308ff63b686dc8c22731fb454bb6e6dd8c8b94ced35e258d4a03932"),
		new("item", "medieval_military_wooden_practice_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "76d9d098f43ab9526391c9569ed7bb052a7b1bffcc02f2d5a70c72a02a302926"),
		new("item", "medieval_military_worn_kite_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e43ecfe76238a48f984a3cc443c06eb88023129fcd57a070848825d1d9f0f84b"),
		new("item", "medieval_military_worn_military_pick", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a752946721c59a3328428c197fc92a5786eceea8fdcde1d98cf80dcbc356900b"),
		new("item", "medieval_neat_wool_town_hood", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af40c3409e62f49cca424d3947145ffe00a7e93b0f6cc76bfda52257001aa09a"),
		new("item", "medieval_religious_bronze_offering_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d9df719c00479f9c055fd095976a6bb0317f4f5faa4b51080a7e3cae1edb861"),
		new("item", "medieval_repair_simple_wood_repair_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d71ad78ec07c024362b2c410b0deac7b40aa1a0c29efe6a8a1cc7b5bfb6f9a57"),
		new("item", "medieval_rus_novgorod_pine_winter_storage_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b602f5624912a8bb03a1af4e4d562bae293ba8da5663e786646df3591d09e25"),
		new("item", "medieval_shared_bronze_keyring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7338090029464a6c3f2767ccc42aa0a334674e2df9216e509c28211c5141f9e8"),
		new("item", "medieval_shared_drop_bar_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3e45697ffc0ebd7c4a3bed63d20230b3e9b8153b64d433a6a422ad909b44f6b"),
		new("item", "medieval_shared_hook_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f5117169af5a9e88d19e9594b3e3c0ed4143d288c669fc57983a2770b7fb979"),
		new("item", "medieval_shared_strongbox_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f77e633ab460b2fd489f45288a8e67482b3acd2fa0c834c16bc32ca10675f283"),
		new("item", "medieval_shinto_priest_eboshi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6e936c0e5c0d41ba963adacf440c4b847da5b5186a21846401b820bfd754ce2"),
		new("item", "medieval_soft_campagi_shoes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "91b0ba2ba0be7d6b474e84d35e075e8c7a4a388d12b26fcb4a58fbd29225b74d"),
		new("item", "medieval_song_official_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d52e54e98cbe4fee06910442ad0671af5e061fbbaff7a875a3acff4d452c1c31"),
		new("item", "medieval_steppe_felt_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "82bc2d740c597c1a22cb65b227fc15fe6ac809d507032a767c0e0daaf30e1a11"),
		new("item", "medieval_steppe_travel_coffer_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "70787f348c211cb98444e97bc3724d999c6b926424e950a05da1014b4fde577c"),
		new("item", "medieval_tableware_breakfast_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f8df0f8406643c7853f15c5e7b83b9405a7452d28268a16efb859f163c59ccc"),
		new("item", "medieval_tableware_cheese_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ea82374cfb1310bb6c21e1c172ef9c3af292ee82a4de3ab258d0ccec84d2e7d"),
		new("item", "medieval_tableware_communal_mazer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d3619466e9e5b77c8b0ae9de3517855a518904bded2bf5addd54077a032e969"),
		new("item", "medieval_tableware_earthenware_drinking_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5842fedfa615ba1b2dd3f2bbadeb065e64ec683cfe232e544308fdf45b92089f"),
		new("item", "medieval_tableware_earthenware_wash_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1eccf8fd087b2309cfd1a1fb2a76210d63aec1570d0faefcfe827d5a555a505d"),
	];
}
