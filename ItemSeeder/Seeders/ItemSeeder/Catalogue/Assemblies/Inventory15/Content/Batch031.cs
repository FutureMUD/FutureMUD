// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch031() =>
	[
		new("item", "earlymodern_door_plh_master_warded_lock_151", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "38f9bbdbb8b81f34f60bdcf9b6fda4006e4dc24bef685f56ec7b2304db3965d4"),
		new("item", "earlymodern_door_plh_panel_door_134", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c29fd485e286140acf9e61780a3740840bb4595f8b061f568707d2fa66cf97cb"),
		new("item", "earlymodern_door_qing_screen_291", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9befd4bbeb12dc5c079dfb386f5435b53286ab25a4795d5afbbb56c53bb783e9"),
		new("item", "earlymodern_door_rus_lattice_gate_159", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c1c7d15f8f45ea3e651c8b6fd088feeaaa360ff3e94541d5fe01f1d2befcd14"),
		new("item", "earlymodern_door_ryu_courtyard_gate_369", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6b4649fc66c1365e5e54547e80668287ba583b7e51a08dc55ccba47a98be4f4"),
		new("item", "earlymodern_door_ryu_good_warded_lock_378", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e520a5d67b01d8cb3854ce3468dd8abdaf4496a0c5e6c93c509d74b74f96b8ee"),
		new("item", "earlymodern_door_sahel_braced_door_477", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "70210cf89931d15b425353bdc85201b05bc9a16c4ddcad100841121581df0814"),
		new("item", "earlymodern_door_sea_master_warded_lock_398", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e34895c7f75970eb6f2030da05c78d9df839872868d665f7cbc5858ddee515e3"),
		new("item", "earlymodern_drug_senna_infusion_flask", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3dc75d9f43e86edceb141562878a790c34e875b52bf332c70ed86e9125915d04"),
		new("item", "earlymodern_drug_tartar_emetic_solution_bottle", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1413b14c928ce16f123a6ba1fa859f9b728447726e0ea01cc1ae4e234748fd45"),
		new("item", "earlymodern_dutch_noble_male_court_garment", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c877702923097f0897f26fba83d7459e0ca568700a4c5b7424e4993d712172b2"),
		new("item", "earlymodern_edo_clothing_wide_woven_obi", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25aa0a39a7ce6066a61970501f3189a5e259167364f29ae4403888085738b8bd"),
		new("item", "earlymodern_food_british_caraway_seed_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "229b3b9a23eec931e7d9e19d13e259cdf6850b47f1e36409700fd247371786ad"),
		new("item", "earlymodern_food_british_steak_kidney_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "56e4e580feb9b0f72561ba4397b12a40ac19d831c8a9ac5efd57196248127a93"),
		new("item", "earlymodern_food_french_coffee_biscuit", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bc9f3074e6e4be9a23a30c7312e5abf953d357140637fe9b28e121eac521633"),
		new("item", "earlymodern_food_french_petit_four_selection", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "076b95209e34f02d6db10693f4babbe1c4b8dbbfdc1f0bf5690f3b51b197aed8"),
		new("item", "earlymodern_food_mediterranean_tomato_aubergine_bake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "371c9e3cea79826e8d2eab07e45cbb8528f95caaf547a219b469fce168e1cd6c"),
		new("item", "earlymodern_food_mexican_candied_sweet_potato", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "51bacf820860752cba62758b39a611cf445195b98c3af76838d70643a6d0ca10"),
		new("item", "earlymodern_food_mughal_mango_like_ice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "390a50dd92a4dca9b10a75963859c331052abf0be707c01f113cd90fbe8a540c"),
		new("item", "earlymodern_food_nixtamal_maize_grinding_mass", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a1978920d3413238ad0c1667ca4ce540973ccf28fd23f35ff93843b2c3f9d15"),
		new("item", "earlymodern_food_ottoman_imaret_meat_rice_ration", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "769822b5a3cb3f0b018cab3ab38dd9852f18dda8e98eb2845d36d668f4bdcaba"),
		new("item", "earlymodern_food_qing_maize_millet_relief_porridge", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "790198e098a097c5170767843c7d46715980a5d57672abc51079d345baa9cf6c"),
		new("item", "earlymodern_food_qing_tea_egg_plate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "432db2d7f9eaeefdcd0b43dbc44b4985bbed048306a2c35fd6bd4de117a745dc"),
		new("item", "earlymodern_food_safavid_crisp_rice_crust_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2793894e496603c3bd51486ab553958f82f10782919607f2c5a793c81dd48bff"),
		new("item", "earlymodern_food_safavid_pomegranate_nut_fowl", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "84b21af31430f82e7ae73e1ff50c5922fa065dc97877fc05e8dbaebeadd86581"),
		new("item", "earlymodern_food_sushi_vinegar_rice_cooling", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "32640f9a8620fe73e68507879b3145f760b825ca89655a8f14fe378cde4e9ae9"),
		new("item", "earlymodern_footwear_silkcovered_latchet_shoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0af9f016486c0d980c3d62a016339fb4c1d62e958256e4573c2cfdd101f2c674"),
		new("item", "earlymodern_french_clothing_lace_trimmed_day_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "375865342a34fe764c99b7312b5b162ca0f3e4e96299e6c168254deb8ef82471"),
		new("item", "earlymodern_french_noble_female_court_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "02da19b8e81b533f7156831375ce5753c8ae9f8724ceb0409768fcc73880900f"),
		new("item", "earlymodern_french_noble_female_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d7329bb1f596cef19725aab9750cdce3af5bdf17b08014b991e1f4c6bf3f3848"),
		new("item", "earlymodern_furniture_and_bookcase_10", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c52694d5981c08e2d689bae7dedc31951ed8a570b1a73e2f91d059b8ee8075ac"),
		new("item", "earlymodern_furniture_and_cupboard_11", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "812caaa4d5a6c04b453e059bd54792e179080ba3db7bc138d9bcfbeccc152f26"),
		new("item", "earlymodern_furniture_and_screen_02", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "52167bafc450a14cfb8788df8dbacccb2fec3b15e2a930cda7e8110da4dad09a"),
		new("item", "earlymodern_furniture_and_wardrobe_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "87ad62598a6f10406aa6a8f9f93c364cad1f557410de2e4e0fbebebc3df29c80"),
		new("item", "earlymodern_furniture_bra_writing_desk_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f9ee14d5694675c9f470b9a4f366ece68fc43dd5137357fc0bb15bc60f84a3f"),
		new("item", "earlymodern_furniture_car_armoire_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f20852ebf3e0447d0028f1834557d89f396b461165de34d5d5c1c043b00eba67"),
		new("item", "earlymodern_furniture_car_display_cabinet_08", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6421d19eabfdb1f4a4b16fafcb67b002e1af86666a1791bd3b9bccfdd2ecd15"),
		new("item", "earlymodern_furniture_cna_bookcase_13", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "855c91e80b98ab701d259d8a2ba137c4b020afbe3801e876aa3c5a861cd5caf8"),
		new("item", "earlymodern_furniture_cna_wardrobe_09", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0d9e1c1752428621cdc9a3af56f58a3c2fff6840c027cb60edf6b400c0051b5"),
		new("item", "earlymodern_furniture_cna_writing_desk_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "71844f35b5f8e47fd4f73628df5a4b8cfde1aebaf20bdf94a760283febc537b3"),
	];
}
