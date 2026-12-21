// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch033() =>
	[
		new("item", "earlymodern_maritimeseasia_noble_female_court_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b0bcef353d397fd19bfeffb2707e4d4526937c605508bbc5712de1407947142"),
		new("item", "earlymodern_military_accessory_armour_oil_flask_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b50b832f4242b4e6d47868acf070f7b932825e5bddb7ad83e0c64b37647f774a"),
		new("item", "earlymodern_military_accessory_armour_polishing_kit_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9babf799751aefc4e4734b0b22e19f77975f6cfd569e9228451fe13856a13901"),
		new("item", "earlymodern_military_accessory_armour_rivet_pouch_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "617256fc697f7eb1b19376d337a61d615573f4f510aa95e8e4514edfd9ddf955"),
		new("item", "earlymodern_military_accessory_backsword_scabbard_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d4a19f4b1376ba2451cb1939a351d508179d68c70e9a210a246727d4baabd2a"),
		new("item", "earlymodern_military_accessory_gun_lock_weather_cover_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "871f4050cb2dce62d8f97741d8147e4d78936c1726a767772f710d6ebb343de2"),
		new("item", "earlymodern_military_accessory_horn_bow_carrying_case_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "314f36cf8c17bb66db28d1f43db2291c5720aee160b15c0d508efd46af169329"),
		new("item", "earlymodern_military_accessory_long_gun_weapon_loop_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba2984ff3c70efeb56e22787f2489665d5b662368ae71b3bc69e2d5334abedb2"),
		new("item", "earlymodern_military_accessory_longbow_sleeve_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f779816af4beb6e45a9e33df78855af3f1f7c92f35eabd49f4feb897e55bc771"),
		new("item", "earlymodern_military_accessory_naval_dirk_sheath_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0830615c14bca56513f2257994e5bf6dedc007a6a272ddd52d67db0e30537638"),
		new("item", "earlymodern_military_accessory_naval_ensign_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5bdd53e0a8d9e3b8ca1ef76d68faeae2be82a52f3c260cd9c30ab4d5b1d51cb"),
		new("item", "earlymodern_military_accessory_pistol_lanyard_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "37cc786cb37225728346e9132cd61a1f6534f5ea47774c2d234405b3ef2b1d55"),
		new("item", "earlymodern_military_ammunition_broad_hunting_bolt", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "617da5393b5e295febe3cff2c69aac1a3a1dae2a5cd59454697b0ff43a3d2f7b"),
		new("item", "earlymodern_military_ammunition_padded_drill_arrow", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "acd80024c3c6c073f878d303b81a61c88887a6f7176f00e11e8047eb3429c119"),
		new("item", "earlymodern_military_ammunition_reed_hunting_arrow", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "de75cc23f874ba2dd6421ddac96396b1da03e4f7e12352f76a5ea4162ee7b7ab"),
		new("item", "earlymodern_military_ammunition_wrought_iron_sling_bullet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a587f56738104da60bd986ed98cdae4ab93ee2a0385546c9c87b88756d4723f7"),
		new("item", "earlymodern_military_armour_cotton_quilted_coat_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fd65057c8fa80300c3fc3edcb016f98d7303b0e8a11a8f6bb879ebd4662a92b"),
		new("item", "earlymodern_military_armour_cuirassiers_closed_helmet_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f8a54189d07e2e11b66f28ae2c5a4b9560660c88ed70a209fb52d2b011bee5c"),
		new("item", "earlymodern_military_armour_cuirassiers_cuirass_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "539ba4d5b22adedf13b6a3cbc12c17c100c1ce1d679048d09a3154f2db8a9130"),
		new("item", "earlymodern_military_armour_felt_war_coat_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4646b23eb6c318d3e33dbb0d77c26db418765d232de2ba63037830c8e53e3229"),
		new("item", "earlymodern_military_armour_full_plate_leg_harness_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b37056cafddffbe2c1931caac085eed0e7b3127ed4763d34549e33d22a50ccb"),
		new("item", "earlymodern_military_armour_lamellar_chanfron_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6b399f86a53c3abda00ff30fe730aa01f9b3e911947be627844a4c60e59c096"),
		new("item", "earlymodern_military_armour_lamellar_war_coat_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fce60ee606c6afcb27a0cd1c84af3ee17385e378bf0cbc9606a9c6a4f5fd420"),
		new("item", "earlymodern_military_armour_lamellar_war_coat_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8ae75bd10e2a23f4786791b994d586693a0db094e1df24e55dd8ddafffcba1c"),
		new("item", "earlymodern_military_armour_lance_rest_breastplate_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "59c9356d37676f8ec9fca7271bfcb292abee8f12413b499550e3779c9ab7db14"),
		new("item", "earlymodern_military_armour_leather_bracers_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe23c6fb83f2f2eb40dcc993beeb89d0261c60a66133c3e7f34349cafd8b7586"),
		new("item", "earlymodern_military_armour_leather_scale_vest_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2691a7addf79a762ae703519575b18cdb8aacff1db90bc59d1f972a4783c9054"),
		new("item", "earlymodern_military_armour_leather_scale_vest_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3139c75803672ba9acc8b1d59e170da59f5a22a75fe130f90cf66f19af8eb747"),
		new("item", "earlymodern_military_armour_light_backplate_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dce98a8a18b367274cdafa9e22d4ac5c833a30725372d098f3487625cdc58edf"),
		new("item", "earlymodern_military_armour_long_mail_coat_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3bc76a8453a0c3abad3056c8d4059eb374e90e2ef2784c740c949870ffdc0aed"),
		new("item", "earlymodern_military_armour_mail_chausses_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "303e5848db79e85578908a1ac7a8cb9a23cfcbc2d84a6fd4d19d2e1fa9bb865d"),
		new("item", "earlymodern_military_armour_mail_chausses_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f01c7027ba07aa796c31c0a2b70d18d3c41815940a4c92b5c64078606182aaa1"),
		new("item", "earlymodern_military_armour_metal_scale_skirt_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0738313dc5680408971b8398da6806c9200041c5527f753fa900e15e6d94d06"),
		new("item", "earlymodern_military_armour_officers_breastplate_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "28236f3dfa2bd2d6b0bbe54e75ec948965254ccf6f244dfa3113d39ecd51e7fc"),
		new("item", "earlymodern_military_armour_officers_breastplate_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9169f0edeeffbde859a457785c07a180191e7a415add9f31a4f7c34fda8f9646"),
		new("item", "earlymodern_military_armour_padded_neck_guard_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2519e4ac50b1c51977ca2cbcbf0f75ca485e9e8ef49be5e7eca8ef740b30c11"),
		new("item", "earlymodern_military_armour_plate_and_mail_torso_harness_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8073eca33bb6b137daa7fb31e581d93999c069300a5cff5fc87a9b01f5632346"),
		new("item", "earlymodern_military_armour_plate_and_mail_torso_harness_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "97d02953028112d66325fc43c19bc861bcd48637bf8c5616f6f76c89328e7b96"),
		new("item", "earlymodern_military_armour_plate_culet_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4bd4516e92ea8a420aed4e6338574ea7cc69a7270d8a0580ef1c7bafec40969"),
		new("item", "earlymodern_military_armour_plate_tassets_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2344e508327234baff2c17b68cf6c9b6831d7c78c0012e4ec51713d71dea910c"),
	];
}
