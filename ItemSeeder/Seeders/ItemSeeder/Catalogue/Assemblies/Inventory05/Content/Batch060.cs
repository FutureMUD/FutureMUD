// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch060() =>
	[
		new("item", "renaissance_furniture_car_vessel_display_stand_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3f02b7fa0cc7e7f8d92271254c77e85e0f23526d8be627ad97278fe46ffcda0"),
		new("item", "renaissance_furniture_cef_household_cupboard_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e35a17f3d055da8fcc3704498dd133086f203a5e98b8fd02555a401adffbae7"),
		new("item", "renaissance_furniture_cen_cloak_cupboard_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "614954f5ae396cea7f87bb089ec9ef7319e6ecc295c3f93d83e5f2aa3557bb10"),
		new("item", "renaissance_furniture_cen_specimen_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e142b0f03603dd0418f4f21217967cb475b93a66c8a0e95a9c0d15edb7b4697"),
		new("item", "renaissance_furniture_eal_lock_fitted_cupboard_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "36a0558509a45a69845f00ad15412b8328f0d5562fe49bb0ffb90af277711b8d"),
		new("item", "renaissance_furniture_eal_stepped_plinth_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5ca24c823b970da9c15e042ee00223386465646fd45a31e63e7777edb40e799"),
		new("item", "renaissance_furniture_eal_urn_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ee8184ec81f43daba4f497cec371ea05313af9a223779128216dd4f1cc09064"),
		new("item", "renaissance_furniture_eal_vessel_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "04f9a3e670efe18d46c70e2a0d0f23d3cf8098897d28effd4991549326092ec9"),
		new("item", "renaissance_furniture_east_asian_literati_medicine_cabinet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e964a9918adbb827cb73fb2a0f1c0f2f5a6d99eb724ea6c12022c8851e2ce4e7"),
		new("item", "renaissance_furniture_eon_bookcase_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "baa02783f2cc21028349e593e6bda37189af4c99b7905d2fa252ebd0efd2fe8d"),
		new("item", "renaissance_furniture_eon_open_display_shelves_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e45bc2dfba122750de9da3b8b93d7a953aa0f5f7082de8e446d2d688e7dfb19"),
		new("item", "renaissance_furniture_ind_mail_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d41d24e53ab0f29969ea9e16a2236cc0f3efe0e470c8530a347808b300bd6387"),
		new("item", "renaissance_furniture_ind_side_table_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0efa01e703be7d5638ec3ab6b63942b3c932fa9ac34d60e79403fab25653828c"),
		new("item", "renaissance_furniture_japanese_ryukyuan_tea_utensil_cupboard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "805d8c6f59edf12fe0d7e67d0aa21294072c263a71a0562bd328c66827b3b191"),
		new("item", "renaissance_furniture_jpn_open_display_cabinet_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ec8969dbfffa257f879a8ef473431f94ee173b7844e4ce3f809b7c74d4a9795"),
		new("item", "renaissance_furniture_mar_hanging_cabinet_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eef7998c19c890abab93454139697421e110f33a3c1525e166d29fedb1fc9470"),
		new("item", "renaissance_furniture_nba_chest_of_drawers_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3d3b44117c9a3a262db63cd794640821fbf1a8891428bfa02559de3b7effd8f"),
		new("item", "renaissance_furniture_nba_lock_fitted_weapon_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ec421b79fd86ed74cd177c4ea2db1039519b8aebfc1545b1161570e556948a6"),
		new("item", "renaissance_furniture_nba_secretary_cabinet_01_lockable", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "acb41f08d427aa80e813481ccb7ce1929e9e78b5db4078483815a1ae98ce6ed5"),
		new("item", "renaissance_furniture_ott_lock_fitted_nightstand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "45c4e48517a5d59ead53473fdbb6721261f1057b8f871bd3dd3c7e4becb7c525"),
		new("item", "renaissance_furniture_ott_travelling_wardrobe_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd915dda031988998c9d979fde6839ecb528850ce8debca22f3770deb4e9db8c"),
		new("item", "renaissance_furniture_ott_vessel_display_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "73e70835f376309234583847e16d62bf349e1f41958b35d8fcfb34c869d1f698"),
		new("item", "renaissance_furniture_rse_campaign_desk_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c80ed39cb9a6be7cc3f13778615e20b55483f9a0499c9011720b2f60a60481bd"),
		new("item", "renaissance_furniture_sahel_redsea_indianocean_ceramic_display_shelf", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1e6df79fef7941ecf4fae52fb1edb86542b84cc065c414942806333f86a2356"),
		new("item", "renaissance_furniture_sas_lock_fitted_drawer_chest_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ba44ba702542c7f1c393fe44efadcc659b0a460854824f8837b25de84e99324"),
		new("item", "renaissance_furniture_sas_matchlock_rack_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e24a2fa36b4b453ef5a8b3cc633ca161e969198d4a6a8f4f297932536c547214"),
		new("item", "renaissance_furniture_sem_statue_pedestal_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d16e7c055336c7b0e48562a220c890b507f49584e527f4f8f8d0931341ef348"),
		new("item", "renaissance_furniture_sem_urn_stand_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "effb23855e54599a64fa32d74eecdd258dd497bd100b04ceb72776dcdf61b522"),
		new("item", "renaissance_furniture_south_asian_merchant_vessel_shelf", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01254ebe8c3d9895cf1e9c515f044ae35ed5ae8bafffce3d4833e2a3e8fab0f6"),
		new("item", "renaissance_furniture_wer_two_door_wardrobe_05", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7867c27461845cbabc84939662c252eee33319a44310a7b040ec0ca807c0d29e"),
		new("item", "renaissance_jewellery_aca_bracelet_456", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f883d976c47d25dbc85a6cf52ee56d0f4627b8af7f07e3b5ce313958276440c"),
		new("item", "renaissance_jewellery_aca_brooch_460", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9549d8bfc2b7403133b5f8abfb6e034d73e7a320ce1bb994f6dd8a8f5d93549d"),
		new("item", "renaissance_jewellery_aca_offering_bowl_477", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "824e10d212e70d901983f1c77fcf2216c900cc250e6212d0cab05fed810ea112"),
		new("item", "renaissance_jewellery_aca_processional_ornament_480", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4cf47bdfd221fb5851e749f620a1869688ef9f795b92fd97d5474ffc4157cf3c"),
		new("item", "renaissance_jewellery_and_devotional_medal_622", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7fb804154146d1421368a32fe567b7dce958f4eabc0e63709119ced9c2620af"),
		new("item", "renaissance_jewellery_and_portable_panel_629", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3311124b1c534ab48a9c92636678d9937996eb08b0d746dfbf70cd739a3fd651"),
		new("item", "renaissance_jewellery_car_bead_necklace_634", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8d03d82e4b5ad2f171f6e66a02e2eafef6fbda0c0644a3e4e3b6bbc4d645611"),
		new("item", "renaissance_jewellery_car_chain_necklace_635", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c065dcc0d6e2f5e55732ae0a7dac00a7e877fa7a5a79a3ba0b0e16c4d0ba522"),
		new("item", "renaissance_jewellery_cef_ring_121", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "675667fc2ea1a53ca537cd9b54f239d57cb5ad8ee0885f09a3421c189fecc691"),
		new("item", "renaissance_jewellery_cen_armlet_67", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "42a8a64b0f2d7f2462e623faf8be71431b2ed39f457530761dc822c93484535a"),
	];
}
