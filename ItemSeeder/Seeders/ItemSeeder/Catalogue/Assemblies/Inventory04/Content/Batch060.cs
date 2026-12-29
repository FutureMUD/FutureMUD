// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch060() =>
	[
		new("item", "primary_production_turf_knife", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f87ec6a1036500434e168020cf3117607bec7c0081363cf4832e072d25ca3b69"),
		new("item", "renaissance_africancourt_beadwork_ceremonialapron", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ef4ebf25432164a0d75cda974caffebfb93822a80e5ff8da2d78c4787801598"),
		new("item", "renaissance_africancourt_raffia_shouldercape", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ffbe528b5013a3b25a9bb07f551cae7c65747a2ec1ec688e9b49cf69ef8210f"),
		new("item", "renaissance_andean_straight_sleevelesstunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf5ce6a9b1e483cae5fd5f0bfbcadb91796da404f481b797f2f9f98be7dde1db"),
		new("item", "renaissance_andean_woven_earflapcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2afb5b833e765058b971c92c7d7a355a5096258e584e0971551a94d4372081e9"),
		new("item", "renaissance_caribbean_cotton_wrapskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6907144188e29ce220fbf0b8c4c428b475e4e785b157140b967335f1cf36b18d"),
		new("item", "renaissance_container_col_trade_segmented_packing_crate_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b50d840a93ec784c7d84ca0e04da7f17991e1277071ffc6db53d552590d5a9f"),
		new("item", "renaissance_container_iba_domestic_household_platter_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d26bc23e23ab847e27f5c92522b7d438fd51b50180b98e8445f3d6372964b81"),
		new("item", "renaissance_container_jpn_trade_transit_trunk_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "10aef02ae9914a253b70cb2d093fc0cbf09d124833d2459cb5e4cf09b5207bcd"),
		new("item", "renaissance_container_mar_liquid_small_drinking_cup_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ed4fd328056bd0d3d6c3ef59cc9fbef885996c0ed74786880b6744bb2b53865"),
		new("item", "renaissance_container_mar_personal_sample_roll_case_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "792939ddbac3b984bca5df676d6afe9056f50eaf19107c5404c7f1ee60cb6550"),
		new("item", "renaissance_container_mea_personal_shoulder_basket_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "789c7d6a6c118931072242665505451de023c7c3f38b8bafd2509d69ddbcb184"),
		new("item", "renaissance_container_mes_personal_scroll_case_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7dcb576de04b4a2cd6cd2dbc07dd736045cbd642fb09913a9e374d3ed3d6c024"),
		new("item", "renaissance_container_msea_domestic_condiment_box_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfae7b53e36124902b19cee238f298b12e1a955770df8a33e0030aeace349cae"),
		new("item", "renaissance_container_msea_personal_belt_pouch_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5847e2aecd08ca5402403de4a11db7186fa440cca272872c399611f93811db68"),
		new("item", "renaissance_container_msea_trade_large_transport_jar_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2db62c2a2d661b885923f8e5a11c07f867bcaee436522828946592fd378af4bf"),
		new("item", "renaissance_container_sem_personal_portable_writing_box_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "68584f9229ca702024195c893c59df69593afc05a84540cda0d216b96c352ca8"),
		new("item", "renaissance_domestic_apothecary_perfumer_mixing_basin", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d29824116139bdd89d816eabac5a21bc7fe808ebbc91aba58abdc69bc6eee5a"),
		new("item", "renaissance_domestic_japanese_ryukyuan_freshwater_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95348c57de66d2d7edf16b92ec829c45ee2add01740b44acd412f121379ee4b0"),
		new("item", "renaissance_domestic_shipboard_purser_sailors_tankard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8656a90241ba34a84cda000f92cb4667666404ecf155863fdda227f2a152267a"),
		new("item", "renaissance_domestic_steppe_caravan_food_basket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8db617337e519cc4141bd490b875554506e8161205c0aee8382c5900e586eef0"),
		new("item", "renaissance_domestic_west_african_court_wooden_cup", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9057642ae2da1d7d29547323fc629b3e5c3aa01afe11fd4120d353e39a6f3328"),
		new("item", "renaissance_domestic_western_counting_house_counting_room_tray", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "342a3b51385c0e64c227c340b53e8d0863448c43a04691e4b1ad213b6f9afbf0"),
		new("item", "renaissance_door_aca_warded_key_439", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef8cf50985d34bfd1afc0d80d9393d92e41e57bc6bddfe4f35334791acd9ce5f"),
		new("item", "renaissance_door_and_barrier_572", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9aa75be93b0e9ebe2df14edf18d1a84e0431173441871b34f7a0c09150f03e4"),
		new("item", "renaissance_door_and_braced_door_562", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cb4c988ca5285c6574abb50ed1821a1a73ccb8e4b53cc3f7afe65d469aae3f9"),
		new("item", "renaissance_door_and_ring_key_580", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72f4e845bda5b3b30d0f2e595eb626195fc20d564a426368055f2c577a1e6c27"),
		new("item", "renaissance_door_car_shutter_593", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "edd2ac59e04eb7d56aecc843307c636308a89a95f2fa5f98fd9ae57bfb7bd737"),
		new("item", "renaissance_door_cef_garden_gate_122", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "56cf6cea6f2382125500e0ce548d5b28ac50afd50733437fee297bdd8c292f58"),
		new("item", "renaissance_door_cef_lockable_door_129", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "92f9bf83d887c646699a56dea0833fee58eb2f4e14935bfcf1b33d7f2e9988bd"),
		new("item", "renaissance_door_cef_shutter_117", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "911e92197e3f813f0a680f9e16e8553e89625175cd2e171cdacb7eb9282296b4"),
		new("item", "renaissance_door_col_braced_door_660", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "35f3e15d6bb9a760c7ff3d9102e35fa8f04ea21787518f5e9050928039ed723a"),
		new("item", "renaissance_door_col_lattice_gate_651", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8db22740b0b3500b45a0d635275976571cbc136dd464dddd3306cb6e6a548c45"),
		new("item", "renaissance_door_common_barrier_68", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "02aaa8a280c65ce383fe1f477db5ae40b64bbff101e02533afcfa7fd53fd8d38"),
		new("item", "renaissance_door_common_courtyard_gate_64", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eba24e5489ebda70ca0ca4dabafc69351ad092961fd8f75b874afa73ca99fd30"),
		new("item", "renaissance_door_common_escutcheon_165", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce69395824884489661a078bfd892e64d5950e848c0ef3326b37e2f0bea6f4b4"),
		new("item", "renaissance_door_common_garden_gate_66", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e38764b2c8ef392cb9a918a78277d60b5298ccb8eac58c7bfc527f54f95a9a9d"),
		new("item", "renaissance_door_common_grille_11", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9234ce77eedf859fbeb93088450358fe2033af6565062ca4de2347eabe4c0ddf"),
		new("item", "renaissance_door_common_lockable_door_115", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "369a65e70262e785a0b9a74ef8d614d7b6c92c3b5b2b6647a2994460f7c4acd6"),
		new("item", "renaissance_door_common_lockable_door_45", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3450953cea610613cce1b27f9633591e4c77106f90faf885c328a7d580467866"),
	];
}
