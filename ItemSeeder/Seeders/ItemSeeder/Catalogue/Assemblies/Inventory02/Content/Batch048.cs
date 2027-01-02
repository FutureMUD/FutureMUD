// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch048() =>
	[
		new("item", "industrialised_transport_support_spares_0119_economy_chain", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "1359aa1074634d16b38bf9763f7168b00d8de74f9c8dc7bd26b4fcd6c2abfe26"),
		new("item", "industrialised_transport_support_spares_0139_ventilated_chain", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ffd654aeb9ab1d57a77f762b6a9c4689cbad8188c60f2d601ad2703b2d3cc1a"),
		new("item", "industrialised_transport_support_spares_0199_utility_chain", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "716c7fe2204e0062f61d0f7c3cb7478f47d6667e817ce605e7eae7548a6dbe48"),
		new("item", "industrialised_transport_support_spares_0201_plain_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8c71a5cc0d86662463f5f84376f10ec5ed1ff100eb3070d62affb8cdf69017e"),
		new("item", "industrialised_weapons_police_military_0032_heavy_duty_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "698b68d489133bac4f09c9ac6de4fd09397710df2c985bd7b5b9c97d0d48f506"),
		new("item", "industrialised_weapons_police_military_0033_heavy_duty_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce3dc81cf166a12d3abdaf67149b42d8f6c12a6b3828a559054c74eb053b41f0"),
		new("item", "industrialised_weapons_police_military_0077_institutional_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "18bddb1c9804ff9b9bb08814c0bc4fbdbf353ceda83639ed70305f1cd11c960e"),
		new("item", "industrialised_weapons_police_military_0102_precision_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb0578ce0427313be1f8701a2b27263507a68f7cbc93510e2a953ae7fe007770"),
		new("item", "industrialised_weapons_police_military_0122_lined_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "12f55ecaa3a486f7282bc287ff43faf7168481c109019f487363b7cbe3ff2b27"),
		new("item", "industrialised_weapons_police_military_0134_ventilated_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f94665a0b4b71f0c2164d1dcd41c31de4f7515611217004f4d1b5963f2deb46"),
		new("item", "industrialised_weapons_police_military_0150_stackable_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "261b0ecc0c1379db50e9792cdc23174cd1bade1d439f394cdd18dc22e06f9cd2"),
		new("item", "industrialised_weapons_police_military_0167_countertop_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1ac138a0a62cb10885eb83d15745adcc9b3d801f5fd5d50507c6faf816874ab"),
		new("item", "industrialised_weapons_police_military_0183_travel_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e77d3b82b4d500099272bc9afbe4e612275dbf7202eade20b0491678b2802cb1"),
		new("item", "industrialised_weapons_police_military_0196_utility_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "f599a825657c2b376d3a499bba318258711d77bff4533d3e6d33192364acab83"),
		new("item", "industrialised_weapons_police_military_0209_plain_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5f56a50e9d44d40fd06bb87b1c18644caa582f1cd624f261dce39e367810695"),
		new("item", "industrialised_weapons_police_military_0214_reinforced_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f2cd3cd21b112866f2f6e84ba398f76d6433b3028655275f0c66064babac3eb"),
		new("item", "industrialised_weapons_police_military_0219_reinforced_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "03dec2e7504fbd2cc90ed905cac817fe3a7f799d46805e62e36c77b6a08e9b3e"),
		new("item", "jewellery_bone_tooth_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b5204eb2747eb1e5e75db60a170fa25a55f04667b1bed53f6152367b277770b"),
		new("item", "jewellery_bronze_animal_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8444d13f15aab8917d7c0b53745a473428e5c9deed7433a30bec5c8e7eebbffd"),
		new("item", "jewellery_bronze_hollow_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2531dece860a4c167ba11a6115713cedd70a40fd821f1142df2c783f89fe80b"),
		new("item", "jewellery_bronze_rounded_armlet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6524baae2cdfe162d134ea30cee00dff5533ce77b7be4f5efc11707df01d3ade"),
		new("item", "jewellery_gold_amber_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2381632b3ebcc665d397065133a12b3f3fb6d93ab43032d89f989868da905126"),
		new("item", "jewellery_gold_animal_plaque_headband", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dada753a983391dc8ac7a9ce7870fd3133578a80c6f58d258cf84c8d2a4ae7cb"),
		new("item", "jewellery_gold_emerald_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ebaed2a914d29b4170447ee5de63e4681effa455632175038a842fe3f4ee4b2"),
		new("item", "jewellery_gold_falcon_bracelets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "27c7194b87a6beb1c1e23e6abdbd10fa958a7bf4f1240491c956cd32f268b684"),
		new("item", "jewellery_gold_pearl_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5441250e018bd29ec6497d0035ffdc73197ead30eb5e27bacc12209dc585520b"),
		new("item", "jewellery_gold_ribbon_bracelet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5da74954c021571ac96f0725eea140023a3c7b4c65221129f157f4064fafe742"),
		new("item", "jewellery_gold_scarab_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "18b877e1d6c9d7d2111eb18827680a99b2f35848c50edbaebfbda457c452f29d"),
		new("item", "jewellery_wooden_bead_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f926e08f59c744112b64686d7549b546b78e915a3b64ec8011c8b7f09d918d29"),
		new("item", "medieval_brooched_wool_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b6d5624d607362759ad67f5708af3c12d58fbe2c518fda49aee58c0a23672bd"),
		new("item", "medieval_buddhist_formal_kesa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6eb96ecb89c58ae68eb6342012b90277bc410cc2150ce817d1298d09b4b35eca"),
		new("item", "medieval_church_incense_boat", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f6efa899d586dca7b88b2d513d000c83e95c4bcf07ee1aee2c71a37b3c54c59"),
		new("item", "medieval_clean_town_wool_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "56664035a461ac36ed6417cee7e7897f0755077b0b67f3b871388370f9aef1e0"),
		new("item", "medieval_cotton_work_waistcloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24428d75710bbd834eef63f16d7dc1abd541feb2d29ec67e96e211958385220e"),
		new("item", "medieval_daoist_tablet_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0875ffb8c16e10136700c339d2f9070c2d357ad03d9ad7fbf431f265b01ababe"),
		new("item", "medieval_decor_bordered_valance", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2784ea772bdcea5bcbf06178117e68960a6e99dcb713968f0b473cff1b82578e"),
		new("item", "medieval_decor_brass_wall_mirror", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "81475236770e5d06f4a665e516d4931d39b6339e881479a8bd284fc1debe8081"),
		new("item", "medieval_decor_ivory_inlay_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "84e3595e11f1a81d3efb9ec92cfe84e2c616dc785b632251de1cadc8d31605e8"),
		new("item", "medieval_decor_polished_bronze_wall_mirror", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c10a57d2a0052c650df898bff607f30b059161ca860814e07eb83c2b8c6d8aee"),
		new("item", "medieval_domestic_basket_backpack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eec3ef98f3f37ac6c5d5c6528457c047c2debd82c3bddbed6d4fa24444d1c110"),
	];
}
