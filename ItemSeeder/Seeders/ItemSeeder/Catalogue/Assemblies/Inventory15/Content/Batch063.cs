// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch063() =>
	[
		new("item", "renaissance_mesoamerican_spottedhide_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23baec7e25c0b3fe48dfd075b6d044b5f1b5612fd0e47432daf7686f11a6efbd"),
		new("item", "renaissance_military_articulated_gauntlets", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce176d0335a84ff33672e5c11ec6e8eed7955270514087bb75acea1f27f9ac36"),
		new("item", "renaissance_military_artillery_ramrod", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5dc453c4ed493f53b9692c606cd7d43a65468300d46861f52c5fb35d24adfa4e"),
		new("item", "renaissance_military_culverin", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "38c313fa2c8eac02a93144d953980068cbdc980d4f1234daa0459e36c9064294"),
		new("item", "renaissance_military_dhal_four_boss", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "86c3d42dc82a9f79ff7363190602b93628f152e21d6d46e4487d56beab67c3ca"),
		new("item", "renaissance_military_field_gun_six_pounder", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd8261cd19db58c04c2b85e3c46dc2a905def2ee160bb031a636398ba43bf72e"),
		new("item", "renaissance_military_halberd_axe_spike", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e667787c60393eaa1fe392ff2ef0f499bf252b2df409b435dfa6f84a5e0c7831"),
		new("item", "renaissance_military_harness_three_quarter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "51de9c8095a05b1858aeb6968d48d282690a906b2014300133c387c3314bfb53"),
		new("item", "renaissance_military_kabuto_ridged", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eaa6b9bc95aa37e725fdf54b1a8c98973934b47b4714040e64ad05d996ce148a"),
		new("item", "renaissance_military_longgun_shoulder_loop", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "453c01276b1239628efee232616885dd9858fe9d35d6a6d5fa74470315d6ca69"),
		new("item", "renaissance_military_ming_helmet_brimmed", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2749a8d5a7bf30d27b1f871535aec655e4da9c180253c052117d634bd330423"),
		new("item", "renaissance_military_pasguard_plate", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80f6910ceb43b2a762756f2eb785a86cec8d9c3c086ed7ae436e9e97fe7d6fde"),
		new("item", "renaissance_military_peterero_chambered", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cc4e4b3c9bbe7681db5f88e869e391c90d2d80c638312493b43bfd538e69b44"),
		new("item", "renaissance_military_plate_greaves", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2594487abcc6cd0b8dcc5b1be0b041d91ffd43d2801567d9c660ffecc865100f"),
		new("item", "renaissance_military_swivel_gun_pivot", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09d4124b7ff44b13f2a3a38a94fcd95059a8879dfac79382b3c7186e68c55795"),
		new("item", "renaissance_military_vijayanagara_helmet_conical", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef9505fbcd7385fcc7f781db50d9e78b2c2d903d182a5e4e9b6c147ab53e4652"),
		new("item", "renaissance_ming_cloudshoulder_capelet", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b47aeb895a59ce99808f74f0e2883d9e72512569446daf9077af1e46155be62"),
		new("item", "renaissance_ming_straightcollar_openrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "22fe46151cca9acf4a8690591f3cc67be88888ef1c35cbbab22e2bb57fb635ec"),
		new("item", "renaissance_ming_woven_bamboo_rainhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37a66a72592f3b0ad4e9aaff0dc1533a5d1942e99804d40ad37288f8f7b0850d"),
		new("item", "renaissance_ottoman_full_outdoor_overrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2611d46215f216d03b7e43a946be214b45cf0f22dd11825998928784f27f44a9"),
		new("item", "renaissance_personal_andean_storehouse_quipu_satchel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "77287ef6a8f8e42a65d10d36062c09f570300ae5b9b32143ec895b8f2c46afda"),
		new("item", "renaissance_personal_east_asian_literati_seal_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "12b854cc06ecbbc1d84433dc0aa7c54e34f69d0cbeae5fca0ff0fb57a94640f3"),
		new("item", "renaissance_personal_elite_household_portable_writing_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0675bdd5aaf92d1d6f41e27b057506804b6e60fd6e0f8404a349441fdc3f7a31"),
		new("item", "renaissance_personal_japanese_ryukyuan_fan_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4a2375dd9c789de4677dc219d5409316597c1a6a15519c4a7738b541aeea98f"),
		new("item", "renaissance_personal_steppe_caravan_medicine_gourd_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "209ef99deba81ab530f618a87ee6615f7ed83a15567a59a2eaf1a33ebd58dd17"),
		new("item", "renaissance_personal_west_african_court_amulet_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "02ea89a3fdd1f1367edd07ab90d7e07662ca07fadfa9f2eb125638f78eb9e927"),
		new("item", "renaissance_redsea_rawhide_sandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3a8e6362b80a0021fe28d1ea0642097ff056bb71f89080148bfe6f70820a578"),
		new("item", "renaissance_repair_rough_clockwork_repair_kit", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5f91a5cbd5c7b6735958cbadb7a03ed431351efd7f63200bbed3914b5127be5"),
		new("item", "renaissance_sahel_quilted_ridingcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c973bc3b3536168d4363524287f8090b961d6a88a06cf0334bb789ddc3211951"),
		new("item", "renaissance_shared_clothing_cloth_gloves", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "65b6e5c8e55e46b02bfb571ea84a6530943b5defa28e99d0eb2c02f14aba94c2"),
		new("item", "renaissance_shared_clothing_leather_work_skullcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a165329fcc894da4e768927ddb24ec283f9e0e6c7571ca87f68feb348cb72de"),
		new("item", "renaissance_shared_clothing_low_leather_shoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef032960ea4d8a1da36e7691fdf750d91e4b8d7120fb7476876d939febb9cf0f"),
		new("item", "renaissance_shared_clothing_tallcrown_felthat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd42ea25203d27aac7aae47af04d08297d4b6111916a4c97625437380265784e"),
		new("item", "renaissance_southasian_curvedtoe_shoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec6a2dae2651c85889a672757d562b79a7aa87d1126d017047a208e85f7f3844"),
		new("item", "renaissance_southasian_leather_fieldsandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "82630f60898a082fa67a21ec969606c06e12dd7eab27ae5aa1c6e7b1084fc06e"),
		new("item", "renaissance_trade_east_asian_literati_cash_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d16a69ee15df6987a319f8651d48d112791317626e1e7d2b55a94ba717d61150"),
		new("item", "renaissance_trade_elite_household_scent_bottle_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8bf2e10799b3391285851e2dcb38f6b89db5886d54a74275091db3f2a3e26a76"),
		new("item", "renaissance_trade_south_asian_merchant_balance_weight_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a6d1b596d1cafedd2c2d9437416f14953c536173f8686440360bd80212cb167"),
		new("item", "renaissance_trade_tavern_inn_cellar_rundlet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae610937c6c48bacea614fd87326dc9ca8d3484fa75538e7ab2e2f012ac14f6b"),
		new("item", "renaissance_trade_urban_kitchen_spice_measure_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a90e9f11c95546f226805ac97a2719bfa76fd467cac47abdbab16d52800211d8"),
	];
}
