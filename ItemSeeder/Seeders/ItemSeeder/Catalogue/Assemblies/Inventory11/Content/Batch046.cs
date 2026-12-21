// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch046() =>
	[
		new("item", "industrialised_transport_support_spares_0118_economy_jack", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "41ad97f183cf94f4b1f8b37547ee7ce3f66ab3ba57cf865e63d49b44842ffd2b"),
		new("item", "industrialised_transport_support_spares_0126_lined_lamp", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "54a69e29f76a539c98b52bb682ffccf478e330a593ad48bf7cec481ac45a7f51"),
		new("item", "industrialised_transport_support_spares_0132_ventilated_wheel", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "5338c2c0bf976891e1bd04f8f83b9bed9e01e746bd137293948b79b6dafb85a7"),
		new("item", "industrialised_transport_support_spares_0145_stackable_spring", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_transport_support_spares_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "bd8a41e64344bf9f2f89bd4255a32bbfc63cb18d8d29132984a00b033d7a1e06"),
		new("item", "industrialised_transport_support_spares_0184_travel_bearing", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "053656853e5d0c8f28b0610929a791fdf10244ae5e1c8585b1d0688159b44fbb"),
		new("item", "industrialised_transport_support_spares_0198_utility_jack", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "9788c224897842412748206ae8447826764dd976d84fe109923d94bff0c4d940"),
		new("item", "industrialised_weapons_police_military_0012_reinforced_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "288b268cca7d42d279d1e422692db02fcf17ab9a1a1ada86f66de665f9eb1a65"),
		new("item", "industrialised_weapons_police_military_0029_compact_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "14b8e95e83caf3f001680cfdbffad1444fc9a1896eeb1d92219debb4a319db05"),
		new("item", "industrialised_weapons_police_military_0031_heavy_duty_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "864659f77bb8ea2c75d37163b06d962087865209a7dff19d3d9d7a6b7ca46df7"),
		new("item", "industrialised_weapons_police_military_0045_folding_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "6e80f657ac0e7d6cf378bf5be114462a7c893825796e5336d05f425ab5d2be24"),
		new("item", "industrialised_weapons_police_military_0067_workshop_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "b940ecb1f70d829d7ac5468282b33f526a91a5971e3f21d6400b8913f9d28191"),
		new("item", "industrialised_weapons_police_military_0098_service_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9a9fa720e599344f8b850e4b639a6ad4c37bb0c9fab864fdb1ad555029857a9"),
		new("item", "industrialised_weapons_police_military_0107_precision_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "78394a46af2eb7dffbbd8f868891c0d487fafc5ce5ba9670601fe8749aef25fa"),
		new("item", "industrialised_weapons_police_military_0124_lined_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ae324ca0697c19ac233c86d96ca3b83b0490d3c22b67bc44adcd5bc74ece697"),
		new("item", "industrialised_weapons_police_military_0160_field_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "4bd29a9df90a60739184a70d153844234bea69cc2a74fd2703d1714cb65bc4fc"),
		new("item", "industrialised_weapons_police_military_0168_countertop_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "a012c8fe1c7e2950a3a35a0b4d0453e40f7a0c57a75655b2c9292dc8441957b3"),
		new("item", "industrialised_weapons_police_military_0177_wall_mounted_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "53aff32784e7c06716bd9658d215e6268a1a506a399f2ca4947d218285d9472b"),
		new("item", "industrialised_weapons_police_military_0185_travel_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "78f31e9a2207cd2b9aba27443517bd34d32bdbe6726e966e072f3d784d413dd4"),
		new("item", "industrialised_weapons_police_military_0249_folding_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b67ed2db7db1cc4cfa9bffb2dbd64dab55366fe26b45656bcf80c9d14aa6f60"),
		new("item", "industrialised_weapons_police_military_0264_workshop_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "b72855b61f0221d030205ec9af86ebf9cb730bfe7e1818239f83b0b5d87473fe"),
		new("item", "jewellery_angular_marked_silver_fibula", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3bed47a933918bdfaa3f64f4f17e4b28962cec3cac7aa4ea21541a08ecbb102"),
		new("item", "jewellery_blue_glass_head_amulet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbac48fd9d3ee1774dc42b6fd80b73c9878f7bb14cae0f7f619363470f2885e3"),
		new("item", "jewellery_bronze_disc_bracelet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8501f4496223f514e1fce0991aada0daac8718d460efd00663365908817e0ab"),
		new("item", "jewellery_electrum_rosette_diadem", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bf4b35e9af8e6e7deee6daeae135c9efd07bbe39046b405ddfe38e212f3b1fc"),
		new("item", "jewellery_electrum_winged_pectoral", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "452bda3f0b0b55a6b0a9372283ec652547047e1248f601c175bde95a8d63e377"),
		new("item", "jewellery_gold_glass_pendant_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f57d7d71fdf97fb7a9e7182c446f53c2bc584207a18af6f7e24007b5bf597da"),
		new("item", "jewellery_gold_inlaid_turquoise_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f627d2d224f1d44c5ef023411cfa9fbb1607966144f548baa0dc9f532cbd8781"),
		new("item", "jewellery_gold_sphinx_fibula", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a5132c26ddb10e6e0112761b3c0858113302cf163c8b4fb45ad708640768a5e"),
		new("item", "medieval_apprentice_canvas_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5fea85448327b10ba83c245e8730729f4c2a33b28c55e256d8017e304a5c49a9"),
		new("item", "medieval_broad_brim_felt_hat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e18369652bbb0b7d9f71b14432c5bffdc3bae700806111e142872343ebd1949e"),
		new("item", "medieval_buddhist_incense_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a1d22bcaae30f7db787e9e2e060f9221f3bf4312d3cc7c46bafcf4675fcee0b"),
		new("item", "medieval_carolingian_frankish_tablet_banded_linen_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7f151f7021292a83e32b8690089487125f7ffe58fe81e51ffe2bc837ecd2a6b"),
		new("item", "medieval_christian_iberian_camisa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4833e2aa4f9b13e30e873284146ef3398e5bc68acfc92201ebbc6c05eaee9c3c"),
		new("item", "medieval_clerk_wool_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3aac26d4ec15efe95423d4b3ae4f0684a565cf50ba1d32d0c6e8898fc5e6a657"),
		new("item", "medieval_daoist_scripture_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "192fdb6cd1a48e5a2db8f52749f26936d795ed6f1f6f734d0dbcb87b8f65cd23"),
		new("item", "medieval_decor_carved_oak_wall_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8eafb103c9f1fc17896e7d35f9ec2ca6e449ff05f1ac802ebfeaaef41f88499c"),
		new("item", "medieval_decor_east_asian_bamboo_window_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d5ef8e16aa47b883fade2907b9b59d20fddc7efe7d3458e18b9f28696477a18"),
		new("item", "medieval_decor_east_asian_paper_room_divider", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8a3161c973d45ec8ab94ae66f0103d5291b8a5cca53a8b7372fd5a42ad609e9d"),
		new("item", "medieval_decor_east_asian_pine_display_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a29f10285a9d8f8fa6b029cf3a9f077b1429a95accd3cf4577769cdcb26e391"),
		new("item", "medieval_decor_glass_wall_mirror", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f2eac178454db113aeb02b3177f169ca90b87e0d3b444b5b1b0514c5b54caa8"),
	];
}
