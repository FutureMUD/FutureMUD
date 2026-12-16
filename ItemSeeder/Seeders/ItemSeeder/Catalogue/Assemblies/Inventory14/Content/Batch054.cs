// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch054() =>
	[
		new("item", "medieval_writing_book_plough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "94ea0b7ac1b3a9d05f2f0b7be4c986483c7f07aaf2033e59b25b49ee626048e7"),
		new("item", "medieval_writing_bookbinders_punch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e04d8acf05f8a984e438a315be4c3a9cfa23a242fd3bc62fe71856c955eb2d1c"),
		new("item", "medieval_writing_charcoal_stick_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a5d2ef9dc074238b4db4a5253f8ea7494c1a87600ca54577a01ca404bed009b"),
		new("item", "medieval_writing_cypress_book_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7efd47fd972a47b6cebb96b52a898d68c499887bc09595ef100ede103dca71cd"),
		new("item", "medieval_writing_east_asian_paper_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "562e9241755b733a5773de9371210c30775a4b7abaedb6d3045b4b8f1c8b0cc0"),
		new("item", "medieval_writing_fine_qalam", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4de80c6cab92a6a335a486a1ade64a32eeff4dba43e19ab6ae3223f5e0c24cde"),
		new("item", "medieval_writing_impression_spoon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "313a058013cba2b32264df20a80d436bce2e76178a60d828e7f46872874ec768"),
		new("item", "medieval_writing_ink_and_pen_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "662860ddd98672c9c260e334e8a362bc4d4dba1c551c328ca3869746811dac41"),
		new("item", "medieval_writing_lead_seal_tag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2f7a19299fbb216a8e8f6285795b2b20f12f4c01ecaad985f2d7d07f17c1e8b"),
		new("item", "medieval_writing_mediterranean_papyrus_letter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cde1aab6b3198fbf2d4e17a2e9e7b77d70487612828ea129ffa4634d18cc5a56"),
		new("item", "medieval_writing_merchant_roster_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f939fae8a71d637cbc75662fa38fbb6221888d2bab6662eb144a61281b08d39"),
		new("item", "medieval_writing_papermaker_mould_deckle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a56dee501fffc544e4c996d6a01560912f3a73510e818cbe1eb1faa8d91407d0"),
		new("item", "medieval_writing_parchment_deed_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af4e566daac73ab3b2e8010aca465c1be86b6e690e13280f38541f402a3e7efc"),
		new("item", "medieval_writing_prayer_codex", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c85881cfdb279bfba80e2956b21fed35d2b03e7606d4ed03b2d14f1b26269a10"),
		new("item", "medieval_writing_printing_paper_stack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6dcc5ed366bc0b03d4200bb2779d69b3a95acce76f70d7b8ea0b65ec48900f1a"),
		new("item", "medieval_writing_red_wax_seal_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a875130e70d8c4153d8b86a2c942345590f4cacdc1631b13e9ccc14419814e61"),
		new("item", "medieval_writing_ruled_parchment_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fbc79761dac135e54565ab7c2fee678e99933b36fd958a9a7794b07cb30f355"),
		new("item", "medieval_writing_scroll_tie_ribbon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "02d654b9e0b4be097ba9c5fadf8949e87e2def157ccef25ad05afc44ecacdfff"),
		new("item", "medieval_writing_seal_office_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aaeb1ee02a9e1e20b24b5aa98f0e6495444ace893cd39cac54505d191da1196c"),
		new("item", "medieval_writing_sealable_paper_envelope", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "443dc34edacb14af3d309255bcd8134da573b6e21315c05b3973c636b00f5666"),
		new("item", "medieval_writing_small_manuscript_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a075f5f889033de53085e02c601a5c2f2f9bd52a838173f6f4322764a360a983"),
		new("item", "medieval_writing_swan_quill_pen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dcb8efb1bfa41f9b2f61b98e2de7938906a29b0e4b29a811cd2139363e82ad7d"),
		new("item", "preindustrial_artillery_fuse_bundle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ac6a29ebc87169d10863f0e118214bf1406034486fdf1b6f18eba4276802c4c"),
		new("item", "preindustrial_clothing_plain_leather_belt", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "53ec58e15f6e31d96aedeb9d54ccf7a269742d26f4339b90c6f07811bd13e437"),
		new("item", "preindustrial_door_barn_door", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "920a41235ce0d8964fe78cb42d4bbff95436e9994dfc62a69e29bfc13255f0c8"),
		new("item", "preindustrial_door_hasp_85", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d3ee3f242c469724a1e52bc4176c0d9c9c2c4f9e8add6ae921d2e06c08f2e98"),
		new("item", "preindustrial_door_lattice_gate_49", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "17db12fb978243e6fe464dca8bea0bc5fb26a03660587d1ade392d74b57b3ab9"),
		new("item", "preindustrial_door_lockable_door_45", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d3351270a72e8ed750e1dd6a56888d707ba586348f848dbcc01bb6c669af91f"),
		new("item", "preindustrial_door_ring_key_65", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "acedd3178a746c31df9123e57ff9a2074366b78a6502da609792aa80b3da6ca2"),
		new("item", "preindustrial_door_screen_34", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "baaf9167616e822905d0c5c868bac93b1eb889408a3528274ff6f5719b0d225a"),
		new("item", "preindustrial_door_secure_door_32", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4e7f61671e477d05b8454ce20545fb144fb60c3b964a19ddac258c150d19a3f"),
		new("item", "preindustrial_door_strike_plate_57", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a809ff88ead1e2c8c449da713c9ad93bc80b62e56ff1d576dcf23d2d57c17f80"),
		new("item", "preindustrial_door_warehouse_gate_37", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e23bba136d18fd9b845cd737beca74f2e3896c9211e2bee299e5cefba4ec242a"),
		new("item", "preindustrial_door_warehouse_gate_51", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0274e1bdf1d1701b600a3d848e351cc0e3d3c90a734cc55290d1633de295d1a"),
		new("item", "preindustrial_door_wicket_28", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec789aa55f358512f169602b6194a863057aa85b77034a4feb81c62275783c87"),
		new("item", "preindustrial_food_asparagus_with_peas", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44ac73965736a8348ae065081c136b033e7216223ed48393da2e1c1829e3e127"),
		new("item", "preindustrial_food_baked_berry_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5b59849afab9127e5aef59a688218138feb71e3becd45ba6258161fe843e2d8"),
		new("item", "preindustrial_food_barley_garlic_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f9831f1dba08aabaaa751c76b2545b252453d7ccde1be6e4a59fd48945f6c24"),
		new("item", "preindustrial_food_bean_and_carrot_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c3ff88e0795069e9ea45012b5afd0b374894cc7fa79a0185bc32f7f2c2eb0c9"),
		new("item", "preindustrial_food_beef_and_barley_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbcba56d303a6aacd38c1bf1f1c16520e1cff26522280068d0ee4b9d756bada1"),
	];
}
