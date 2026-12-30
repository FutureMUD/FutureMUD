// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch035() =>
	[
		new("item", "earlymodern_military_armour_splinted_cuisses_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d531a2d78f3a6ddadf80d6f9b201a53e061cb0b659e2d7d1c4815aef79c9a84"),
		new("item", "earlymodern_military_armour_splinted_cuisses_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5dc7635f6daa6da5104c69bee9d5d872701f99717ef61b40b703a298c159637e"),
		new("item", "earlymodern_military_artillery_ammunition_light_grapeshot_charge", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "493196888f0de21b9905642e2362b2568e8fed8ade39ddf2014f1139816a9e43"),
		new("item", "earlymodern_military_artillery_ammunition_twenty_four_pound_round_shot", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb1aaf9ccaf21cd1e4a483e1002d6fceab6ad5e694a34242c05727ca53b5dd53"),
		new("item", "earlymodern_military_artillery_six_pounder_field_gun_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3b05f0a1fde3b131b1b17a9238682d802c90d5cb4f85b4faa85837a9ffdc6ef"),
		new("item", "earlymodern_military_artillery_swivel_gun_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2543ab91082b0566f7c3faa0c9e47a008f018cb1d634fbb79d73f1cdf7265907"),
		new("item", "earlymodern_military_artillery_swivel_gun_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c3979fb74fa81bcc690150e6d3e607a6187909d0327e37641b5ef313d512df9"),
		new("item", "earlymodern_military_artillery_three_pounder_field_gun_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "004040fbef0e74f8f0ddf5c29ee51e41beccde066fc1efcd3b2f63cc3d6dcca5"),
		new("item", "earlymodern_military_firearm_flintlock_blunderbuss_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb6e00864328e05334805ad678903612d58b917cfe443734348520381d81caf4"),
		new("item", "earlymodern_military_firearm_matchlock_arquebus_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa182a7d7271a170e4ab4db7b684ab38d014f6f35213f8b6268da16e688a53a0"),
		new("item", "earlymodern_military_firearm_matchlock_arquebus_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "00460b78b6fafc7075425603b8ff11674891289dfbb47dfe62524aef5894ee01"),
		new("item", "earlymodern_military_firearm_matchlock_fowling_piece_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e7809ab46b34410ef06a274b3bd71e13c8f555a3d70c9f3753d91febf10be74"),
		new("item", "earlymodern_military_firearm_miquelet_musket_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "07e072842decbfb54fa05503ac3dd5e3c816a001b786141eb049a570b682ca61"),
		new("item", "earlymodern_military_firearm_wheellock_carbine_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "59c7d97a4a3abaf94548e4cb8f0c5e1985ac0dfca92f8c134211652fc48a4353"),
		new("item", "earlymodern_military_firearm_wheellock_carbine_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "367884eebd10d2236240c3dd6cac1c5a1a33a87fa670b33fde85dc24215f0491"),
		new("item", "earlymodern_military_firearms_cavalry_cartridge_box", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "523d0d24926321262d96f4312a5e490e6afd19e3d2bc6f7f8149f9bc939a428f"),
		new("item", "earlymodern_military_firearms_gunflint_packet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cd71f22f5c253a3595b04632fad39270c5b8c5072ba9b7e1ea1fdfa8cfa5974"),
		new("item", "earlymodern_military_melee_ballock_dagger_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "67eccbd83673c47d4bb98adf24c7c2f887782d6410f6a29c3dbd418067078349"),
		new("item", "earlymodern_military_melee_ballock_dagger_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc1f0afd70114a5bbd7da0f270c36076c280def83f241468ee7ebf3053c154e6"),
		new("item", "earlymodern_military_melee_belt_axe_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ed424d56512b2836b75fbb348957e741313287a95d85788d68499f7c4f27c18"),
		new("item", "earlymodern_military_melee_cavalry_broadsword_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e97cee4e75bc8608445a5b9e8be1c18fbf6f138a1f08e68b2c41034857ea21e"),
		new("item", "earlymodern_military_melee_cup_hilt_rapier_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c1056b2970c3948da5fb1adfbe4279c3f6a348c617077c9141d18b5e268d247"),
		new("item", "earlymodern_military_melee_curved_hunting_sword_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d68eb2a5be81074533a4fde7db7359f3557e5967b28be3043bbea55fd378bdf4"),
		new("item", "earlymodern_military_melee_curved_hunting_sword_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "78582f18185b6a2dc57635420da00602f162432cb4b4d0808d92dae4da2065f7"),
		new("item", "earlymodern_military_melee_gunstock_war_club_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b614708444013cfaccfc1ec0ceb22838c5f74f757b6472f3d97175f3871faec"),
		new("item", "earlymodern_military_melee_hussar_sabre_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba4decb329c9159e0ed74e02eb2bdfaf4f48a28dca3f7a41a489200e896e6548"),
		new("item", "earlymodern_military_melee_infantry_half_pike_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "062f2b70d1d1f80eef60ba5105697744dc088ff2034e7477f8db2cacc4077a5b"),
		new("item", "earlymodern_military_melee_infantry_half_pike_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "314e1f3ebae4033e98881293774ea50af77fee5d8d4d875932ff273d90a6c60b"),
		new("item", "earlymodern_military_melee_left_hand_dagger_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b466f3c37641958e2e9474fb21b3b435c9c5a4f6c0af1c73b06b97a971a59954"),
		new("item", "earlymodern_military_melee_mortuary_hilt_sword_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ed2288de94fdd57877ea8692dd9d0d5b20d0ee32122ddd8198f6934b5467d5b"),
		new("item", "earlymodern_military_melee_mortuary_hilt_sword_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c581861f16fe9f7f895e1c45ed6b3ab001c871a614480c01f615a640550a8ce8"),
		new("item", "earlymodern_military_melee_naval_hanger_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2674ec4561a2ccc7a1f9f112c970740df3a2f372eded9ed40ef46f81db822118"),
		new("item", "earlymodern_military_melee_nimcha_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "09305721ac4d60a7ee6faec685f4ae4db3a4a5cd1a9087763785f9a04e5bfe12"),
		new("item", "earlymodern_military_melee_partisan_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "52eedc39fcbab43c8a9abd220560889d40d49078ad3fe4a3e7510288a223dc60"),
		new("item", "earlymodern_military_melee_plain_hilt_rapier_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a389c625d2f2338ac1862ddc3141810c5f58c3719331f4fa0a5625aff7366255"),
		new("item", "earlymodern_military_melee_saif_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc710a62cc1782ae4c0c4decd05c450e67d18b63128c313180ab02bbd89f92e3"),
		new("item", "earlymodern_military_melee_saif_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2a0f763cdc781e7c8336b8a1cd33c10b2aae059cc84cd4fe7cf67399071a392"),
		new("item", "earlymodern_military_melee_staff_of_office", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "185a4e9ce17e157917a395fd9fa25ae35dbfdf41d8ea93f4fabd8f11a6dcc6c6"),
		new("item", "earlymodern_military_melee_state_sword", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "958313bb489d4280c639da45b0f98551993326348dd8aa3824134c14dd98817e"),
		new("item", "earlymodern_military_melee_sword_bayonet_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "67cfbc081b615a4e7a30943c3844cfee127bd06e0aba8b45a94d76ec1b695592"),
	];
}
