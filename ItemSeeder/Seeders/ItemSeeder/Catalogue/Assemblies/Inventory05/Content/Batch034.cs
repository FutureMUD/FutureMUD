// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch034() =>
	[
		new("item", "earlymodern_mesoamerican_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "832221c3445c4c387b881d7624fb006ce4dfd828c2af89b61aab19a4a2c52869"),
		new("item", "earlymodern_mesoamerican_noble_female_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecd538f2276da3ead6a27c10239fd9b8cda19f5304f228a767f043d979698810"),
		new("item", "earlymodern_military_accessory_armourers_field_chest_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ed49c58ad4575a14e4115b8575de81d947d159345625daadf41ce6a3e6f9cb7"),
		new("item", "earlymodern_military_accessory_armourers_field_chest_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b45d9f93591b24a74409cc015bfd2c3a40288dc51ef3d32abb8d07f835fbb634"),
		new("item", "earlymodern_military_accessory_armourers_field_chest_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b3c76a0caff40c9d1842075f00555acbfe68f0147cf55ee108b5bba48256512"),
		new("item", "earlymodern_military_accessory_belt_pistol_holster_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b555a55ae0909b066f66d94baa5856ec3218425d066d524f118eb271477dd14"),
		new("item", "earlymodern_military_accessory_belt_pistol_holster_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7a09fe6b43ac8d2ef159ecaf8e78645c73a302dc5903881411ff200d6ee5c40"),
		new("item", "earlymodern_military_accessory_belt_pistol_holster_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fdc11c4331206a8189f21b26d1f8e9aead51c36b32a361fe847da5b7a49b228a"),
		new("item", "earlymodern_military_accessory_combined_bowcase_and_quiver_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6a71ae706431d3536eae99ceeeeecc8aece1f0fcb66f725b019bc7f9b5f73c7"),
		new("item", "earlymodern_military_accessory_combined_bowcase_and_quiver_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "efff34d7dacbd167a587077af0792b05f01f7d66a53aeaccb11bc16fce0c045b"),
		new("item", "earlymodern_military_accessory_combined_bowcase_and_quiver_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b81b06c42a5ba5c08c0b8e213a97775513515e34d83701dce0a448666538d3ea"),
		new("item", "earlymodern_military_accessory_folding_field_cup", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "666d3f17d7c802f7994a93d6d627c4810c489702b6d26880451b241c0c22330b"),
		new("item", "earlymodern_military_accessory_helmet_transport_box_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b693207665be5b1285ae7266e58fbfc8e6544c10c00f2b64c6ca16300ca510c9"),
		new("item", "earlymodern_military_accessory_helmet_transport_box_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1329340e2524f0a80442c5f4d16092c879170b126d07d1c6663d6941479982af"),
		new("item", "earlymodern_military_accessory_helmet_transport_box_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "51497d5e91a168def4ac37a5f0c8535aa52e1798e1ae28b181a2811fa5702a6f"),
		new("item", "earlymodern_military_accessory_mail_repair_pouch_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3f7a80858f03c6523baa81dbe43b33f2d38c13eeec81fea92ac90feee6d95a6"),
		new("item", "earlymodern_military_accessory_mail_repair_pouch_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae5ccf10776a5edfa4fa18370f3f2978d8a2123442a9fe1a9157f854b4125b80"),
		new("item", "earlymodern_military_accessory_mail_repair_pouch_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "558c5339fa3ac6dee1c3f1fe62703714c4c46c64d0e0467e24c1b01a01e02af6"),
		new("item", "earlymodern_military_accessory_musket_carrying_sling_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "33d0f05c82779a08dea4397c6c7e7484725fcf1c3c25942e9cb2f139b63a82b9"),
		new("item", "earlymodern_military_accessory_musket_carrying_sling_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5051e13e75e66e11166808e2030b6ba62799bc42387735902b313ad715210e4d"),
		new("item", "earlymodern_military_accessory_musket_carrying_sling_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "18e85037cf69372325cb6303ae22e5a8b6a5dedd63876bcb13dae607a0458d91"),
		new("item", "earlymodern_military_accessory_plug_bayonet_sheath_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc8019c4f27a2749515be09dc521fe5ce54d0a502d8d19a3a4cbe3b354bcf33a"),
		new("item", "earlymodern_military_accessory_plug_bayonet_sheath_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "046a6ca018405e04b0c7cb3e4507e2c2e3bb2bb57e01e1935d042ff76042c2df"),
		new("item", "earlymodern_military_accessory_plug_bayonet_sheath_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9e52da80958182e948db40e775f6799597cb1408cf4bd76fa461d031af3e9cd"),
		new("item", "earlymodern_military_accessory_spare_armour_strap_roll_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d853fee7d3051876804a506f0e0299634975b3292f39f15849463a2a940e931"),
		new("item", "earlymodern_military_accessory_spare_armour_strap_roll_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "282e277b4a28ac7b89e4928d3564db63081e7fdf20e715b074de19371f382bcd"),
		new("item", "earlymodern_military_accessory_spare_armour_strap_roll_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "52eceeecfbeea4fa19dbbc1289232e672a17017c2719af0cbc7d2b49c06e39ec"),
		new("item", "earlymodern_military_ammunition_blunt_small_game_arrow", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0dcd4e6f77e0b893870f12ae5b7218729ae81bd243d0913852af98d49e415f58"),
		new("item", "earlymodern_military_ammunition_buck_and_ball_cartridge_075", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "75c33455e56cb97cc238080016624e39fd20372e240bf8ad8ff33ad1242b6d6a"),
		new("item", "earlymodern_military_ammunition_heavy_broadhead_bolt", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b213923c465022e231b3f40b07338d5658442590b97def671c8e6ab10c5b31c"),
		new("item", "earlymodern_military_armour_brigandine_coat_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec6d88b3dbd5f15342188264228f0413bde7d649d38f1503d934475ae3a45964"),
		new("item", "earlymodern_military_armour_brigandine_coat_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ce133e821b7d0abe441d57dbf438e03657e2fa5a12626e5f89cd16dbceb5290"),
		new("item", "earlymodern_military_armour_brigandine_vest_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b20c2101d7cfc62679484ba10ed847e59217bf2c9211d9dc260e30e5640f3ef"),
		new("item", "earlymodern_military_armour_cavalry_cuirass_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c76cffeba918b01cbfb3ab30fe23224f64b752d5e844dc5ec2db3fd912e6b003"),
		new("item", "earlymodern_military_armour_cavalry_cuirass_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b114d25560273a0753d272b8fe112382a576cf0f41892bae5a3d75a8e98faa5"),
		new("item", "earlymodern_military_armour_conical_banner_helmet_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf43f418ece9395bdafb1a61119144676cabe6972d02bb102ec25cb6ac579bed"),
		new("item", "earlymodern_military_armour_heavy_munition_breastplate_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8a2465d0a554dcc0e5ae6419dd3be99bad7a0cafbdbe2e51612af7658e287040"),
		new("item", "earlymodern_military_armour_heavy_munition_breastplate_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a72c6c4c74161afb44d99e0a9fb6bf4adeb277deb9b25b768a01ac79c43a937"),
		new("item", "earlymodern_military_armour_kettle_helmet_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8917af1e55499680b3c753b7ae785b2ff37b95ee92064cb1ffbcd48b8232146"),
		new("item", "earlymodern_military_armour_kettle_helmet_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "388f1cfc6333a0a263c02eb525d668f75a6c96c99e458fa50d8d6c52f8ae182a"),
	];
}
