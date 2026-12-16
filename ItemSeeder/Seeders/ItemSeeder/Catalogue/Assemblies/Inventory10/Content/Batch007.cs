// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch007() =>
	[
		new("craft", "Carpentry and joinery/build rosette cedar courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_plh_courtyard_gate_141"], ItemSeederOwnershipPolicy.StockAggregate, "787673d6332a988de9f092b9b3611e81eaf83abf99aeb12ac0f67571992d8656"),
		new("craft", "Carpentry and joinery/build rosette cedar warehouse gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_wer_warehouse_gate_09"], ItemSeederOwnershipPolicy.StockAggregate, "a8c40ff8283f2466872b7bb3ebebcf66921f10457802eb42c3e303da7f882eb1"),
		new("craft", "Carpentry and joinery/build rosette pine lockable door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_sahel_lockable_door_478"], ItemSeederOwnershipPolicy.StockAggregate, "b57dbfcfa65b51f6b4a5427202971ef49f1b812012e9603d3019ddd27d4c063c"),
		new("craft", "Carpentry and joinery/build rosette teak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:preindustrial_door_garden_gate_24"], ItemSeederOwnershipPolicy.StockAggregate, "6676cb364f99d504f7104bb904f59fc6ead5ec0951d608c8ba8a9bae783623cd"),
		new("craft", "Carpentry and joinery/build rosette teak shuttered opening pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_mes_shutter_537"], ItemSeederOwnershipPolicy.StockAggregate, "a6a73e62cb55fa8836acfc4cfd6e9cd0b903b9e29e9dea1d3df1a66d3a428acb"),
		new("craft", "Carpentry and joinery/build shell cedar courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_it_courtyard_gate_103"], ItemSeederOwnershipPolicy.StockAggregate, "2caa13e5af2ec63750c89fc4c551ec189b29e359004f71bffc25f1aad139430e"),
		new("craft", "Carpentry and joinery/build shell cedar warehouse gate", "crafts", ["earlymodern", "renaissance"], ["item:preindustrial_door_warehouse_gate_23"], ItemSeederOwnershipPolicy.StockAggregate, "d97674725276bf9b2d11ee456b61cb8e465a8847bad889c471b1548e22278015"),
		new("craft", "Carpentry and joinery/build shell teak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_jpn_garden_gate_290"], ItemSeederOwnershipPolicy.StockAggregate, "4cc9d96a66943d9738e6de322fd70e3dd3953e0a1f525e1302cd4a4083b522c4"),
		new("craft", "Carpentry and joinery/build slender carved cedar lock-fitted wardrobe", "crafts", ["renaissance"], ["item:renaissance_furniture_rse_lock_fitted_wardrobe_01"], ItemSeederOwnershipPolicy.StockAggregate, "3a81ad53448ee90c629bc22a5be1103b42dc487468e085b20cab55baba59a6ed"),
		new("craft", "Carpentry and joinery/build star oak door leaf", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_col_panel_door_659"], ItemSeederOwnershipPolicy.StockAggregate, "04b7382eaf2d4000d7d1fa4a6f933011c748686a795d142eb866dd9bd0f9f050"),
		new("craft", "Carpentry and joinery/build star teak garden gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_mrd_garden_gate_257"], ItemSeederOwnershipPolicy.StockAggregate, "b1854e74c0e542e612f7675c295d79a7d74c9073511117f6081a32273407ca7c"),
		new("craft", "Carpentry and joinery/build sunburst cedar wicket gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_wicket_112"], ItemSeederOwnershipPolicy.StockAggregate, "2d1afe7ef478fccb78b474cb99ea1977d36c4e1f4585b225b58650973afbfd9d"),
		new("craft", "Carpentry and joinery/build sunburst oak door leaf pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_eon_panel_door_141"], ItemSeederOwnershipPolicy.StockAggregate, "37b01ff2b3b783575bf64718efcbca480e46ab4a7a0ed8dca1842f835ccb32c2"),
		new("craft", "Carpentry and joinery/build sunburst pine lockable door", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_eon_lockable_door_157"], ItemSeederOwnershipPolicy.StockAggregate, "649a1533260d560fc62535cd18d36f09fe835e157de28beec2a85d59edb1ba58"),
		new("craft", "Carpentry and joinery/build sunburst teak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ena_garden_gate_580"], ItemSeederOwnershipPolicy.StockAggregate, "21b73aa2d62f3ea9ead194ed61489dae9abc882beaa83d0bea6374b09ba62e88"),
		new("craft", "Carpentry and joinery/build tall mirror-inlaid cedar campaign armour tree", "crafts", ["renaissance"], ["item:renaissance_furniture_pip_campaign_armour_tree_03"], ItemSeederOwnershipPolicy.StockAggregate, "8a9af2500a7eed0e03eb9c3b5b1d438358fff69aaae503f3edfe92c464b46d84"),
		new("craft", "Carpentry and joinery/build vine oak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_edo_garden_gate_352"], ItemSeederOwnershipPolicy.StockAggregate, "174d966cf841e59976bcdfbd32f8110474623a6d6bda1cc5233524879634effa"),
		new("craft", "Carpentry and joinery/build vine pine service hatch", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_hatch_27"], ItemSeederOwnershipPolicy.StockAggregate, "1a2f5c4268dca71c0d1c1d514cfac637cfe127a8db2b4e8a4a37a9dbc13d675f"),
		new("craft", "Carpentry and joinery/build vine teak door leaf", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_scb_panel_door_115"], ItemSeederOwnershipPolicy.StockAggregate, "461c2545082806f92769821ce835e0b5f18905709c9bce0732b2cf502cbb8555"),
		new("craft", "Carpentry and joinery/build vine wrought iron lattice gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_mug_lattice_gate_235"], ItemSeederOwnershipPolicy.StockAggregate, "33ba99aa77b3ebf3e6656e3e26bcd999bc3e883233032cc8263b42f0a9907a4d"),
		new("craft", "Carpentry and joinery/build water-wave bronze warehouse gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ott_warehouse_gate_177"], ItemSeederOwnershipPolicy.StockAggregate, "ede57f48d6b0324a9d88760829143e65bc681320b082533d0b1afc70c9d66f39"),
		new("craft", "Carpentry and joinery/build water-wave pine door leaf pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ott_panel_door_169"], ItemSeederOwnershipPolicy.StockAggregate, "4a1772056d60997edbd246cf297aae37b79569d35ef5c66c61835ebfc5f40ca9"),
		new("craft", "Carpentry and joinery/build water-wave wood secure door", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ind_secure_door_508"], ItemSeederOwnershipPolicy.StockAggregate, "4c4aaf7212e295b4e5b3c74dfe41ff0bf18a7f21291f42fdd677a17c77c5ac86"),
		new("craft", "Carpentry and joinery/build water-wave wrought iron metal grille", "crafts", ["earlymodern", "renaissance"], ["item:preindustrial_door_grille_11"], ItemSeederOwnershipPolicy.StockAggregate, "f0b3e1cdf00c0b609bdd9ae4c77af5d02275b2ddb0ce08b8f14873d5b54e2e30"),
		new("craft", "Carpentry and joinery/build wax-sealable manuscript chest", "crafts", ["renaissance"], ["item:renaissance_trade_persianate_court_manuscript_chest"], ItemSeederOwnershipPolicy.StockAggregate, "ea621b1ded534d983d6f453506e0847bbd10a7e206165fa617411f0f932869a7"),
		new("craft", "Carpentry/carve birch household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b71f38e4cd0b064796d975ceaf6057ace0287e90aaf6ea6a1623ae26470fc6ff"),
		new("craft", "Carpentry/make fine woven grain sieve", "crafts", ["antiquity"], ["item:antiquity_food_grain_sieve"], ItemSeederOwnershipPolicy.StockAggregate, "efc6167de9d49c1563edcce9051cb7675dd7992735a32f5b623204c9d80849f4"),
		new("craft", "Carpentry/make linen medicine strainer", "crafts", ["antiquity"], ["item:antiquity_medicine_strainer"], ItemSeederOwnershipPolicy.StockAggregate, "e11202549cb2c3409aee55891c456dbb136139bab1b3298ad47476fcc4babc05"),
		new("craft", "Carpentry/make oak fuller's mallet", "crafts", ["antiquity"], ["item:antiquity_fullers_mallet"], ItemSeederOwnershipPolicy.StockAggregate, "d1f823c4f47ea1cdebe390e26400db10ff444bff97c0693e4a9e8d7d70fb4953"),
		new("craft", "Carpentry/make oak weapon rack", "crafts", ["antiquity"], ["item:antiquity_oak_weapon_rack"], ItemSeederOwnershipPolicy.StockAggregate, "74847d251fabb6b3b540c062873c82748680e5b7bb1ce893e4b1daae0eb52528"),
		new("craft", "Carpentry/make small household cupboard", "crafts", ["antiquity"], ["item:antiquity_small_household_cupboard"], ItemSeederOwnershipPolicy.StockAggregate, "c21e205e5427db94c99827e07b38093b7faa33bf44fd973031f362b7cfd90bb7"),
		new("craft", "Carpentry/make wooden bead necklace", "crafts", ["antiquity"], ["item:jewellery_wooden_bead_necklace"], ItemSeederOwnershipPolicy.StockAggregate, "a6896ab6858707b121819c9929f747fd5ace8de4c901024ab5df5b5b0b6ad34c"),
		new("craft", "Carpentry/make wooden drop spindle with a clay whorl", "crafts", ["antiquity"], ["item:antiquity_drop_spindle"], ItemSeederOwnershipPolicy.StockAggregate, "2ae5a7c8c627c14ca67938d82cf629d9d02e0ecc5c22ec37c14880e4ea5acf81"),
		new("craft", "Carpentry/make wooden honey press", "crafts", ["antiquity"], ["item:antiquity_honey_press"], ItemSeederOwnershipPolicy.StockAggregate, "3c4747142c20cdbefe56af2df120ff5cadc7af69c35777640340fa291868996d"),
		new("craft", "Carpentry/make wooden pin door lock", "crafts", ["antiquity"], ["item:antiquity_wooden_pin_lock"], ItemSeederOwnershipPolicy.StockAggregate, "198456b9ae1bedf1649b1d0b5e58ced5516e13fb5ae60ad1e398189a5f77593e"),
		new("craft", "Carpentry/saw cedar furniture panel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4b5256c85d888c8c6ddae5d31529be0cbd8485f05234d332934444c63d4d1e8"),
		new("craft", "Carpentry/shape cedar weapon shaft stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e384ad7f12ca67dbf102f22f1c71b66fa065c9dfcd9f04740b560e8146f9d2d"),
		new("craft", "Carpentry/shape wood tool blank stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3f02e8c6b1d35ee123f8c9522146dd7fdaa46cb518622d405d19e720d220036"),
		new("craft", "Carpentry/shape yew weapon shaft stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8896085da576756bf7595e78762102a299ef38fd59b9e6d777440a9addb9539d"),
		new("craft", "Ceramic and glass work/form dark green glass syrup bottle", "crafts", ["renaissance"], ["item:renaissance_domestic_apothecary_perfumer_syrup_bottle"], ItemSeederOwnershipPolicy.StockAggregate, "1a18a5ae1ea8aada0d8a681d5e008ac960766b947b631f31b6063f0b0a4d55d5"),
	];
}
