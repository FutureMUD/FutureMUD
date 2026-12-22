// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch007() =>
	[
		new("craft", "Carpentry and joinery/build rosette cedar courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_plh_courtyard_gate_141"], ItemSeederOwnershipPolicy.StockAggregate, "7a5e073acb9259d8e1fc7acabd2d014a31461cc2135a7a27ecc08e488a50b0c1"),
		new("craft", "Carpentry and joinery/build rosette cedar warehouse gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_wer_warehouse_gate_09"], ItemSeederOwnershipPolicy.StockAggregate, "792ab640554c0c0cf9953b4904423982291f00afee00f9fec7d859f1a1de833e"),
		new("craft", "Carpentry and joinery/build rosette pine lockable door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_sahel_lockable_door_478"], ItemSeederOwnershipPolicy.StockAggregate, "3292b595b9c6ec0f1921318bbfcf2f54e46894cc0349a31127f6ee834a367b71"),
		new("craft", "Carpentry and joinery/build rosette teak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:preindustrial_door_garden_gate_24"], ItemSeederOwnershipPolicy.StockAggregate, "c495b1826db518949c5f6f2fae02f17f8208850b4f27e3420620eb62378df140"),
		new("craft", "Carpentry and joinery/build rosette teak shuttered opening pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_mes_shutter_537"], ItemSeederOwnershipPolicy.StockAggregate, "a01ab75fa7aee618c11e206d2d3fb68e6365eac9185673f1f9910c092184d620"),
		new("craft", "Carpentry and joinery/build shell cedar courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_it_courtyard_gate_103"], ItemSeederOwnershipPolicy.StockAggregate, "ac490711a1acf93a9dc173b5f28cf842e3447c7b303864dfbdd0fb8255e12624"),
		new("craft", "Carpentry and joinery/build shell cedar warehouse gate", "crafts", ["earlymodern", "renaissance"], ["item:preindustrial_door_warehouse_gate_23"], ItemSeederOwnershipPolicy.StockAggregate, "6cd7e64b53ccc7c4df25de4fbe3ca6599e0e4c226fa8cd2c5f0bfe4d55c62c99"),
		new("craft", "Carpentry and joinery/build shell teak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_jpn_garden_gate_290"], ItemSeederOwnershipPolicy.StockAggregate, "77a1f96694e2a3a9445bd00ae7f776fb755ef716133cfaf762c59745c0d97627"),
		new("craft", "Carpentry and joinery/build slender carved cedar lock-fitted wardrobe", "crafts", ["renaissance"], ["item:renaissance_furniture_rse_lock_fitted_wardrobe_01"], ItemSeederOwnershipPolicy.StockAggregate, "c01a96eae163b55a8670a0744c020872394fbc9be8f839434a40caa6e29e837f"),
		new("craft", "Carpentry and joinery/build star oak door leaf", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_col_panel_door_659"], ItemSeederOwnershipPolicy.StockAggregate, "424453ee1f9dca2c871ae52d273dade2115458adfe3ea2f8163887fa3e2b48bb"),
		new("craft", "Carpentry and joinery/build star teak garden gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_mrd_garden_gate_257"], ItemSeederOwnershipPolicy.StockAggregate, "4de55d8658dcb0e614ba0e6ece24a2edbba70c9d5bce16f0fc7bcd3c5650b6a2"),
		new("craft", "Carpentry and joinery/build sunburst cedar wicket gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_wicket_112"], ItemSeederOwnershipPolicy.StockAggregate, "6561aced411e0bf815c8f7ca494cb97381e324e5362c78f0efd31eaad8c97fb8"),
		new("craft", "Carpentry and joinery/build sunburst oak door leaf pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_eon_panel_door_141"], ItemSeederOwnershipPolicy.StockAggregate, "766e67ee7cdd2cca2fcca16162d8563c8a91a6fbd7afe3d26760f38de172e904"),
		new("craft", "Carpentry and joinery/build sunburst pine lockable door", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_eon_lockable_door_157"], ItemSeederOwnershipPolicy.StockAggregate, "70869bbda41b50b831d208e0e8ef8bded333c48c7864de7a99f55f67d826e628"),
		new("craft", "Carpentry and joinery/build sunburst teak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ena_garden_gate_580"], ItemSeederOwnershipPolicy.StockAggregate, "05abf6471623020a1e2a4039bafa884d9d03420fd8212ce781798606c041dec6"),
		new("craft", "Carpentry and joinery/build tall mirror-inlaid cedar campaign armour tree", "crafts", ["renaissance"], ["item:renaissance_furniture_pip_campaign_armour_tree_03"], ItemSeederOwnershipPolicy.StockAggregate, "a4b0e1d180d3ba5d1bb8daa89b6f4fb0537ff04b073a630a12c5014b3fb0cebb"),
		new("craft", "Carpentry and joinery/build vine oak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_edo_garden_gate_352"], ItemSeederOwnershipPolicy.StockAggregate, "39eb4eaaf53a13c10d2b8ed65a80500ac8d961142696793627967c1cd948f775"),
		new("craft", "Carpentry and joinery/build vine pine service hatch", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_hatch_27"], ItemSeederOwnershipPolicy.StockAggregate, "8a03c2262141d693ea2bbe308c7306c5a840189f1798700a666cc07b72f7269a"),
		new("craft", "Carpentry and joinery/build vine teak door leaf", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_scb_panel_door_115"], ItemSeederOwnershipPolicy.StockAggregate, "d3103ed67f1f6e5b2d9d3abed49771bc2952e2f0a82ff318011b88594f4f8383"),
		new("craft", "Carpentry and joinery/build vine wrought iron lattice gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_mug_lattice_gate_235"], ItemSeederOwnershipPolicy.StockAggregate, "61c631a60d38c5aa78379cd6e29ab954fe95daa7191c42bd50c28743e70c913b"),
		new("craft", "Carpentry and joinery/build water-wave bronze warehouse gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ott_warehouse_gate_177"], ItemSeederOwnershipPolicy.StockAggregate, "29a4666cd3c002e5846ef807bab24926ab31fa8d5a14fa87e388dc6a345814b9"),
		new("craft", "Carpentry and joinery/build water-wave pine door leaf pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ott_panel_door_169"], ItemSeederOwnershipPolicy.StockAggregate, "d2c09ab38e73184c53a335ad1638d1c5297d865f4de04b39bea72e1a7e36956b"),
		new("craft", "Carpentry and joinery/build water-wave wood secure door", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ind_secure_door_508"], ItemSeederOwnershipPolicy.StockAggregate, "d97a268db13113978ced9d51820f2267d3b167c36e4767586245f14f64b9984b"),
		new("craft", "Carpentry and joinery/build water-wave wrought iron metal grille", "crafts", ["earlymodern", "renaissance"], ["item:preindustrial_door_grille_11"], ItemSeederOwnershipPolicy.StockAggregate, "d772f0116350ebf870194688aa3ff6a47ae683bf972c3cd628fc3666ea564b3f"),
		new("craft", "Carpentry and joinery/build wax-sealable manuscript chest", "crafts", ["renaissance"], ["item:renaissance_trade_persianate_court_manuscript_chest"], ItemSeederOwnershipPolicy.StockAggregate, "858a9283558628d93b67f6acb27dbb5a21e191fbdef79e89139b31aa897dcd6f"),
		new("craft", "Carpentry/carve birch household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "48aab58522beab4e12d4eb16bb89d216d160c0cd3f6c8628e065069d2b7e69dd"),
		new("craft", "Carpentry/make fine woven grain sieve", "crafts", ["antiquity"], ["item:antiquity_food_grain_sieve"], ItemSeederOwnershipPolicy.StockAggregate, "b04b0b6de2ec058525103e25a204dde816a0d02dd657c11a6eec8839fa194923"),
		new("craft", "Carpentry/make linen medicine strainer", "crafts", ["antiquity"], ["item:antiquity_medicine_strainer"], ItemSeederOwnershipPolicy.StockAggregate, "774cb5d9ebe56ab8fb0b55c8cee4d98d8ec7eabe4fbe851f17794efc2fa84899"),
		new("craft", "Carpentry/make oak fuller's mallet", "crafts", ["antiquity"], ["item:antiquity_fullers_mallet"], ItemSeederOwnershipPolicy.StockAggregate, "e5808a4d1b6e902c89a560cab7634e37c95f1cb1ae21348c9e807a854df312e7"),
		new("craft", "Carpentry/make oak weapon rack", "crafts", ["antiquity"], ["item:antiquity_oak_weapon_rack"], ItemSeederOwnershipPolicy.StockAggregate, "812b5b9fc20ec1566731efa4598899d996e30d7b3d4b98bd73e64d9bcbe829b0"),
		new("craft", "Carpentry/make small household cupboard", "crafts", ["antiquity"], ["item:antiquity_small_household_cupboard"], ItemSeederOwnershipPolicy.StockAggregate, "e6ef639754c7a5d43d7aa53ced5f44c957807c0a25c3ce41b41f175bfb740ba4"),
		new("craft", "Carpentry/make wooden bead necklace", "crafts", ["antiquity"], ["item:jewellery_wooden_bead_necklace"], ItemSeederOwnershipPolicy.StockAggregate, "bf40083c893c77b0405ab9fff2d2a01007a0125a4bffeb3bb742624e676d9a2c"),
		new("craft", "Carpentry/make wooden drop spindle with a clay whorl", "crafts", ["antiquity"], ["item:antiquity_drop_spindle"], ItemSeederOwnershipPolicy.StockAggregate, "6505c15734c3e790d44785721f3780e101736b900d5e30a2fb19345994fa7f07"),
		new("craft", "Carpentry/make wooden honey press", "crafts", ["antiquity"], ["item:antiquity_honey_press"], ItemSeederOwnershipPolicy.StockAggregate, "b4467ce8fbacca74934230972affae12cca6ac8e599eb2534d4da14967d7e6bc"),
		new("craft", "Carpentry/make wooden pin door lock", "crafts", ["antiquity"], ["item:antiquity_wooden_pin_lock"], ItemSeederOwnershipPolicy.StockAggregate, "32ac49674f9c366dfa63dbbd33b9bbb5d9f921eec90fa57fa79e9293409f8b67"),
		new("craft", "Carpentry/saw cedar furniture panel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "41774679dcce51dea81d1aaf2b48fe81426f64312665a3cd9c5d4fefb38db126"),
		new("craft", "Carpentry/shape cedar weapon shaft stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e2b6dd16cfed6bd7089b1e65049bd89b9357af6af4be6c3e1ef8f12983dceff"),
		new("craft", "Carpentry/shape wood tool blank stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3351e77187ad33957fed63a401a3e9127f5ba36a08ab61c758b8b93dccc119f"),
		new("craft", "Carpentry/shape yew weapon shaft stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "995dbc1cf6f40255453ba4a31b1317238c336ead8aeb11d515d92d202a70299a"),
		new("craft", "Ceramic and glass work/form dark green glass syrup bottle", "crafts", ["renaissance"], ["item:renaissance_domestic_apothecary_perfumer_syrup_bottle"], ItemSeederOwnershipPolicy.StockAggregate, "561dbb54e901a8d34c08af20a7b463fd53409dc48ef4e2f90bc598148ff5767a"),
	];
}
