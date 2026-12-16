// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch046() =>
	[
		new("item", "industrialised_transport_support_spares_0029_compact_chain", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "745725032abef0b4af4242ae540e9d9dc082081e8b258b3e2c05c71cc5297796"),
		new("item", "industrialised_transport_support_spares_0036_heavy_duty_lamp", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ca4fca2edfe02c7410a7d6ee71fc1200e55d00f92b5440624237d0ae8388188"),
		new("item", "industrialised_transport_support_spares_0053_portable_axle", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "22db0e92dbb3edca2e56d84ece526c9d8c8155f923bb11f608183d15b560e15a"),
		new("item", "industrialised_transport_support_spares_0061_workshop_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "670358895cd7db4b4a4e317786c4c05c58914acfaf333cb16a759b4f977afbdf"),
		new("item", "industrialised_transport_support_spares_0069_workshop_chain", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "f95949c62fe1017950f90d7aa711b3aeb5b0dcb6d50181cff0ff4a2778c860cb"),
		new("item", "industrialised_transport_support_spares_0104_precision_bearing", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "496faa7c9216edbeac7c26cf38cf2d0b75cd996e7d5b48012b6786a7dae86a75"),
		new("item", "industrialised_transport_support_spares_0124_lined_bearing", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "def42b21593e686e1f4238bbbb286268eeab7a9323617238153e8eac91f1f1d4"),
		new("item", "industrialised_transport_support_spares_0125_lined_spring", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_transport_support_spares_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "a4abc56a67bd4289760b540cad7a0d1a8be655795af2b9382cb8c75a3eaa94d3"),
		new("item", "industrialised_transport_support_spares_0168_countertop_jack", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0cf086f0e705471d90bdde03bf7cd6931392010e1440e0afc7da152d8247dac"),
		new("item", "industrialised_transport_support_spares_0175_wall_mounted_spring", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_transport_support_spares_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "3889359e1748ecaaa4e34d6368f315b6555cded113e606db55b5e2bd7de3913f"),
		new("item", "industrialised_transport_support_spares_0208_plain_jack", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8124b85c32569bb735167081bdd398c7c00315d3080aaac9c1219e70d000935"),
		new("item", "industrialised_weapons_police_military_0003_plain_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cd42918198df75d527654755ebda5c28853a1de335f9ae155bc2234667ed9b3"),
		new("item", "industrialised_weapons_police_military_0018_reinforced_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0c99ffc78dbaa4a155d6265c306f53fff35b58f03e2eb34553e963bd06c9a60"),
		new("item", "industrialised_weapons_police_military_0027_compact_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "45a9959725b0b902c7b552248325ddd55348b91b7920f78008098c47a66fe052"),
		new("item", "industrialised_weapons_police_military_0035_heavy_duty_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "11f11d93d9cba9600a398a5a9fee5e14cff98833b933e0708f8a7e5c3eb3a271"),
		new("item", "industrialised_weapons_police_military_0041_folding_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "27e28eae4fe5fa32ced9a552ad037e03c48e48874bf58da1eac7676322be18b2"),
		new("item", "industrialised_weapons_police_military_0053_portable_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "398b341e24c998f3352ddd64222539c00664ecaa890f0d8c64e965cbc54dfd7c"),
		new("item", "industrialised_weapons_police_military_0058_portable_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8f4350c385a7a18fb49ecf034ed75a91fd711f62929c3b16c9c6e3c59a9e890"),
		new("item", "industrialised_weapons_police_military_0069_workshop_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "256c419d2288525c7feda55280ee3ee5c3e948f275bd855d3f09bcb02e908516"),
		new("item", "industrialised_weapons_police_military_0073_institutional_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae81182ebbb1d98c3a8d1ed62110709dbf1ba809c1c11d840cb318742658d970"),
		new("item", "industrialised_weapons_police_military_0112_economy_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea94f513807d94d649c38417f285bfb4510cce98f563045e5e42b347a40abe21"),
		new("item", "industrialised_weapons_police_military_0163_countertop_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa77afc547e9cc84c5e50c6ec8c017ed5e9a8a2c7d9c82d8c52e1d1b89e1e536"),
		new("item", "industrialised_weapons_police_military_0176_wall_mounted_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "7daa773759d4ae41bf0e17d48fd36f73a1f24e81e83f9791273e4bddaddb230a"),
		new("item", "industrialised_weapons_police_military_0181_travel_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "193c5cb65c2d74e74c5354c32eaf38f40f85a62a6aa98f9ada32cc60bec60079"),
		new("item", "industrialised_weapons_police_military_0192_utility_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "41a87446e6d58cdcdd288424634eeaa54d29b7be2069909c70a0bd537f731551"),
		new("item", "industrialised_weapons_police_military_0226_compact_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e654bd39878e56f456d0d3371bfa91fdd6d1c776520bc93cfb6a93af1dd94733"),
		new("item", "industrialised_weapons_police_military_0237_heavy_duty_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca81e5b30f6db4f33f21ec81b8603f6915b9b29e2b256ff105e862fd44efe4f5"),
		new("item", "industrialised_weapons_police_military_0239_heavy_duty_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3fb7d30ed25f9cd26e350c44731185857639e9ef0228529bf26839decd4ea80"),
		new("item", "industrialised_weapons_police_military_0244_folding_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "de986b47e6f53f1bf1755e7b7b8d0ce6f3eaff8058c4b42771add90e4bda8ff5"),
		new("item", "industrialised_weapons_police_military_0260_portable_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "9affbb7b332021435e2a5e92d0b70674f4744844cec6b45d92bf902e07280fdd"),
		new("item", "jewellery_bronze_animal_belt_plaques", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8797491d21a1325c9a7bb06870422e0152cf470485050df2f3d79abe065f1a7b"),
		new("item", "jewellery_bronze_coil_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "68918cde585aa0153834f0165e361bfd1e83991fce2f36613fbc64e1f8fc1d98"),
		new("item", "jewellery_bronze_open_armlet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "176cd0e14741435f03db0ebbf4827cd43daaf1b4d860f1d96b1b445551063949"),
		new("item", "jewellery_bronze_tapered_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "62f7b25f02712560023dd40355ccf7d91d46a06b34a7a0fd8525908e1b46174e"),
		new("item", "jewellery_electrum_ankle_rings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c5cb48cc945ac60c1abc1d82a13df64c5f10157dd3b3c537b970ec2419e97bf"),
		new("item", "jewellery_electrum_spiral_bracelets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7938f52aa19eba927ee1007d4e21f880a38380eb7a0f9e75a5be8fcdd71a580b"),
		new("item", "jewellery_gold_cage_ball_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3aa2510b6014a6eb5289d306d286b26605a16dad46aaf99e95de7b5c4e9d8b8"),
		new("item", "jewellery_gold_garnet_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "99536970c053ed29715e6a3bbde58892d1d4d94664002b7ec155e83248e07090"),
		new("item", "jewellery_gold_lapis_hair_pin", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a48cbdb74a3851021778c5198c40750adb75ba9014ea4c6f15b54720b741722"),
		new("item", "jewellery_gold_ram_head_diadem", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1cbc051b6375869d3690933fc1b54e367351645bb4b5b433da26f5025d386610"),
	];
}
