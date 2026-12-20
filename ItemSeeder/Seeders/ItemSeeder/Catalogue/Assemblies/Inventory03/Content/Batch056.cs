// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch056() =>
	[
		new("item", "preindustrial_food_skin_scrap_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "806c88ad7a0caec6c18f387ffbc0ac09ac387bdd9acc269f382e87d61ded37c0"),
		new("item", "preindustrial_food_smoke_cured_sausage_links", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "20976d6dabc02d1ac7fba28da5732d09614543c9c352d8bae990c59bd77a0565"),
		new("item", "preindustrial_food_smoked_goat_strips", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc474dc0bd0ec7ca6d6a60920c3f40201e145adb39941ed700d2fe4d7f46f482"),
		new("item", "preindustrial_food_smoked_hard_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e24a37f8188bd87bb2d61d4b68815ec1f3182a775a784968b57e810dc9f9bacf"),
		new("item", "preindustrial_food_smoked_mussel_skewer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbb46cfb4970a5ea18795933005d1236088d8093173b9aa12a464ae8869d6d8c"),
		new("item", "preindustrial_food_sorghum_and_onion_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "24d4d3eb679274df9a4dce330386bf89c0ff1a0f46987eeb145bd4e1d9918313"),
		new("item", "preindustrial_food_sour_cured_fish_chunks", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "849005a1c64fc8ceef4f669b93733a040a7783ed1229a9b5870012458e25944c"),
		new("item", "preindustrial_food_sour_dried_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3daf2d503f55bccc194130fe178e1f855865555c93907d071839039356239555"),
		new("item", "preindustrial_food_sour_vegetable_relish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "962e5c916acab684feb7b05150a90144f5ad918b6e174960cf51f2edd46628cb"),
		new("item", "preindustrial_food_spiced_pulse_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "35e94c89ff3743d24f2c47e200009052dd935333d5f49cc8c64da74731251e2b"),
		new("item", "preindustrial_food_sprouted_grain_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c7f013632bb86108bc7f42035ab2a2c0bf26760107275ad96aef9d6a9c17a8b"),
		new("item", "preindustrial_food_stale_bread_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7142f4a18001c804a3859b1c14d9816b2ae67ee43531e0fcbc36591ea24ffe68"),
		new("item", "preindustrial_food_steamed_grain_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b5e0f6fefe2c34c654988652e00d03b259cfe803edec1dc5108146a0fda439b"),
		new("item", "preindustrial_food_steamed_mussel_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8fe805032d4927e9145ed834e00809beccd42f8ada2dc2906ee134b6840c026"),
		new("item", "preindustrial_food_stuffed_bread_dough_blank", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7aea1b33898a754c9244f0adc8859b922f8abd672a3b56fc3f2783c10848e2c"),
		new("item", "preindustrial_food_stuffed_meat_flatbread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8207966fc1a979f66a5be84b487ec380ed96501072830e36a59da7313dafcb96"),
		new("item", "preindustrial_food_stuffed_meat_roll", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5fd7366ec9337c16f0e8970e89819696427988da0e4040e22af3c2e2f9a96a57"),
		new("item", "preindustrial_food_sugar_custard_tart", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d2f13904b87d14223a839c2c974ce34315cf5b9c1a05acbd5a6d14421f34bb8"),
		new("item", "preindustrial_food_sugar_feast_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4088e5577fb8e7062a63fc1594ac955139c4c5b8ef7c64c60f2c23c2fb080954"),
		new("item", "preindustrial_food_sweet_dumpling_filling", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d40fa617779f4ba91c46936378707e809939bc4c70c8f1eae938f231d957a2dc"),
		new("item", "preindustrial_food_tamarind_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "421c4110865608110901705467cbb78b953772b397e739da9a6955f6f6cb68bb"),
		new("item", "preindustrial_food_thick_fish_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "79c6b74db03a2d0af4d5d7b7a64579cc0e89dcba9c26cd979f50ba58d2c2f51c"),
		new("item", "preindustrial_food_tied_raw_meat_roll", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "398fc13557633d6623595724d8f2b494f38c5d109599bf2df3a41b4cb80dcc3b"),
		new("item", "preindustrial_food_toasted_pulse_crumble", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "efe7efece35bdf1e9b6ed9f643efed6375dba29d55330aa719b74e25b0fe32d3"),
		new("item", "preindustrial_food_turnip_greens_with_onions", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2505fd25afb92b2f5d7ce145c92289c2d8ecc36fb78e4cf904d7fdc6b5c55ea"),
		new("item", "preindustrial_food_turnips_with_herbs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6fe5b989351a1fcf5d7e75403b70634f4da128e1030ac31befd2ec4f5cb0f05"),
		new("item", "preindustrial_food_vinegar_mushroom_salad", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f66a0be22f5be27614701f153d5af25e40e84e7442290446446ba999446c452"),
		new("item", "preindustrial_food_whey_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f76ccfcd6f4f33cdc100c34e8defd0b4a4292533977dd0531ccaaebb2692df1"),
		new("item", "preindustrial_food_white_bean_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "622c0296adb1880e45cb934ea7154d29ad43f6407292ec585ad37f2d9230f9c2"),
		new("item", "preindustrial_food_white_sieved_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "254a955313c6649677a40c98499149d8a26ae4b2eaa331214c6fa7efdbd3ebbb"),
		new("item", "preindustrial_food_yeasted_pocket_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44daddfd10ac3176a3523aa1847692a16f6e067f5b41064013acfee8d93d4b6e"),
		new("item", "preindustrial_household_birth_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "68e3b65371a872b0ceebeb178a419aac69b50d519ce7a650a8a4bed36681a054"),
		new("item", "preindustrial_household_linen_sheet", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "070dc5d679558b518f9db1412fa2cde63d27f4944d76763afea7f4a8beffbb2d"),
		new("item", "preindustrial_household_linen_towel", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09ec4194bd2b95c927e5b9cae105833435bd00ca9d592181592c3dc54c412253"),
		new("item", "preindustrial_jewellery_bead_necklace_04", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c081f8ed5c9f698cce1fa5998835fe745947cc0371faede436017d99dab199d"),
		new("item", "preindustrial_jewellery_chain_necklace_05", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "21e665c8e78abb577b83bd8e7c8fecd4db1994026f55eebc5679bc359fc86d83"),
		new("item", "preindustrial_jewellery_diadem_54", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "888fd26e2b7d3e616cd30b64404d75b98dcade657d5f77a22624e3734b8763d5"),
		new("item", "preindustrial_jewellery_pin_51", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "96eeb4319ee7d70f4e35f795e5e73324064ff83d52308f3a891851a61db162a5"),
		new("item", "preindustrial_jewellery_ring_01", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "824b91eb32d589131da464e80c39b8a33b2a99b8b515136ea2054283b4b01d9b"),
		new("item", "preindustrial_jewellery_signet_ring_42", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d1d87c7ec24db2e65760c0fe1ab65d6cf1712505e072c692763bb3bc09d5f06"),
	];
}
