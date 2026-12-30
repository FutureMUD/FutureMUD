// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch058() =>
	[
		new("item", "renaissance_container_mar_domestic_lidded_food_basket_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "76fa4491558424a8486a8f05f98d4e45f8a78bba6e4eab9afe656e4a2783ca76"),
		new("item", "renaissance_container_mar_trade_segmented_packing_crate_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cd04c64a282be5a7d4b0de9232547a1bc60288f9b68e2c7c0d45acbe8ed756f"),
		new("item", "renaissance_container_nba_domestic_bread_basket_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "339a7cb9990b6efb9c8dac1ba36fb7aaec47cc0eeeeaa169ce00224d11bc5c8b"),
		new("item", "renaissance_container_nba_liquid_large_pitcher_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81ef03b11b001069077bbbdfbe3c1669953d3d7674ceff3f65c90b4f79d36014"),
		new("item", "renaissance_container_sai_trade_liquid_transport_rundlet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7032040fd443ace01927df1b00d07128e69d884b6223e2e50533616570c4d9c"),
		new("item", "renaissance_domestic_andean_storehouse_wooden_platter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "82370df2bb9569d9e796751bcd45248b3610c9f4484abd1291010b3c0d58a386"),
		new("item", "renaissance_domestic_atlantic_contact_colonial_pitcher", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f652078d4c3e50f4509febbcc97976049adaedbf5d007e2ca80432a5a8b3bfb8"),
		new("item", "renaissance_domestic_atlantic_contact_mission_plate", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "342fcd44d17cd458b294154dcc15b16ebd5cb838d0135005ad2fafa784a8b0f9"),
		new("item", "renaissance_domestic_civic_guild_pewter_charger", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a793ffae83fdf83fee80b27e77bcef2abf8054ce423ac3ded0829d8e50275e19"),
		new("item", "renaissance_domestic_sahel_redsea_indianocean_palm_fibre_basket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cba14d6f1ab7ffc812d63b3ab8d0de2bdfab062515a26adf9a4948faa52ef582"),
		new("item", "renaissance_domestic_southeast_asian_port_water_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08e3f1ed3b961de2cbdfe3d9d175abc3486b30bdb12bdd17b2d221b91b61ead3"),
		new("item", "renaissance_domestic_tavern_inn_wine_glass", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c75890dbb1285323130581d7fcdd07c72c38ffdcfee8ce3ad8796af77432a136"),
		new("item", "renaissance_domestic_urban_kitchen_pitcher", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9c04345bc181ab2f969a3bab233c57bc7643b4cc501af4a783a42b985867f64"),
		new("item", "renaissance_door_aca_panel_door_421", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3b646cce725e0c9df428e10288614924b8ac3892696dd7e4d6f2e4f1f8a5604"),
		new("item", "renaissance_door_and_grille_571", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "02724a31dafbb825b99c9d9c9241498fe3e7445c0f3ccbc4e7bde656ddf51efa"),
		new("item", "renaissance_door_and_hasp_585", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfb808ccbc666698fd91f637b4f98c83341fc1d97d517b32808a7fca083f1204"),
		new("item", "renaissance_door_and_lattice_gate_567", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "008c87e2d496ab27219f8aa7b6b485db71560b81fde9d0b0a667bf29d0e60d85"),
		new("item", "renaissance_door_and_lockable_door_563", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebf20954b0623ddde6aedd663ef8459561d3ac981a95018619803bb73d1e717a"),
		new("item", "renaissance_door_and_panel_door_575", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "70ba76d09c54928a73875c4bbdda85d6bcc0471ffdba5d983f7d25ac6d403fa4"),
		new("item", "renaissance_door_and_warded_key_579", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23ee391ba57f05573aee0af642171710f2ee8a45d0315b7a5daa646106ffac7c"),
		new("item", "renaissance_door_car_lattice_gate_595", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e84196f16cc30f530f32b18a4eef1ee4150a32afcfc01b991cbb261daa5cc998"),
		new("item", "renaissance_door_car_strike_plate_615", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d793a24434193195144b8c687b458dd736802f8831bfd58721d3f50d5134f93"),
		new("item", "renaissance_door_cef_door_bar_135", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cd39bca80af23aa8dc30f3d2d085b7082b87e6fdd67ba26e7c45d76c48e52b3"),
		new("item", "renaissance_door_cef_lattice_gate_119", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d47160ceb11cb81f05cca7c260eb2f0df780219da6eed3ce61915bda76b1fb3b"),
		new("item", "renaissance_door_cen_barrier_68", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72477545944ad71dde3eafca6e99173ed98cf3873ba8013cd3315167d1c85875"),
		new("item", "renaissance_door_cen_braced_door_58", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a828b4fa98ae2e178ec8391709cdcc0ae94f839fcffd98828d1c09ac50772db"),
		new("item", "renaissance_door_cen_braced_door_72", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf7e68fff2eab723b805a205e423e4e20943c4138469390588c94798038354e5"),
		new("item", "renaissance_door_cen_garden_gate_66", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "27625271130da04444948a738260515a8daed23f159d8a30946f9146469e2e6b"),
		new("item", "renaissance_door_cen_gate_dropbar_78", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "66da64b57ec71d7414f732028faef7e58583c45b47212cbd4f5ff4a922ab7a77"),
		new("item", "renaissance_door_cen_hatch_69", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "69ad6925c2d96a248fde990b796f72b841da18fa5dbe17379999fe8c5541c696"),
		new("item", "renaissance_door_cen_panel_door_57", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "55fe043f809de3690a1a44a7d3cf10295999007eaecd87a5d54bcec4af953dc5"),
		new("item", "renaissance_door_common_barrier_12", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b80bfd1559e82dfd8ecb1e5e58d736184b06c41fd2d11ccf6660c5d09c796557"),
		new("item", "renaissance_door_common_courtyard_gate_78", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "32af369ba12b6d5b890752a01758efc495623682ce1fbbdb6a7043ae6554bbfb"),
		new("item", "renaissance_door_common_good_warded_lock_227", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "541ec4bb62ec121af264fa704366a16bc25dba1ca3ff1e4659d224c8e7c96100"),
		new("item", "renaissance_door_common_grille_81", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2b731e3eec8a27fdc4ef06a1805ca61258749e7ed9222be31f2cd2678a38cf2"),
		new("item", "renaissance_door_common_hatch_97", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "923e53ad6b13a5448ea04fb2cd8dc3ff2781c352aaed00fa48b1fae77c42ada7"),
		new("item", "renaissance_door_common_hinge_pair_178", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a86b32a0a98178e0f7f70cbffd3ad16f8f21da2932f3269d7d2989ad0c6b5e69"),
		new("item", "renaissance_door_common_keyring_164", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b09862ddb927cce70f9678f44f984dfff0c553fd6140178171e4f6e275c0d6b7"),
		new("item", "renaissance_door_common_keyring_209", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3dcfd3f2877564d2009d55f574e34ba5b1218ad5099f013c9db545da14fa3c2"),
		new("item", "renaissance_door_common_lattice_gate_77", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1a1ac0506b58fc6c831f838c406ab7fe2fd2ce0eae6fc86423dd5d8f2fd4b8b"),
	];
}
