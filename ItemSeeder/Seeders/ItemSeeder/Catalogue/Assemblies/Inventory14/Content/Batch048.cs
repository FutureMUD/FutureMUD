// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch048() =>
	[
		new("item", "industrialised_weapons_police_military_0001_plain_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "105afe4c36317ff55a2c358bde61c1927c783362dc5a55ce40cf7d3b9fb077e4"),
		new("item", "industrialised_weapons_police_military_0017_reinforced_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "df6b99f856fe6473134fea70743e993427efe6e53b6a0c375b4c557703b62fab"),
		new("item", "industrialised_weapons_police_military_0043_folding_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "036e8ec1545400b2381a3ee83216d572eb4f99ef71c52ea96a3255bce697ef27"),
		new("item", "industrialised_weapons_police_military_0048_folding_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3b0ed05e58f49204da77cfca1931341b8d024c3dbea612b9a3fa72c45bf7662"),
		new("item", "industrialised_weapons_police_military_0051_portable_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ffd679ebd0fee2ff3827bd3d6018763281db3b29ac1bbf8ddd56dd12bb32a4f"),
		new("item", "industrialised_weapons_police_military_0068_workshop_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fdf5b0423ad238d9d687a05b9ed4277234368884501a5c02b554b1e7d41c5fe"),
		new("item", "industrialised_weapons_police_military_0084_weatherproof_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "59fe40df818ab530cb745afcafd4198d794f6735ff3dbeffcdd491744202d594"),
		new("item", "industrialised_weapons_police_military_0110_precision_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "46a1d9392092d2e9c82723fc68fb93b1e74b1f9ac9e945ba8152dbd7e19ed144"),
		new("item", "industrialised_weapons_police_military_0130_lined_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "fe2b3a88b26e7389effbfbc1c34a5548525ed947614cd4c1f339ec39a0511d1f"),
		new("item", "industrialised_weapons_police_military_0139_ventilated_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a6d587b337854d370dfe638ec1b4695f00452c3fdbd254358207a4f01a3dbd0"),
		new("item", "industrialised_weapons_police_military_0156_field_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "116082e92a073bde3ef980990dc42847071c62cec203d0d8f288dc0327424911"),
		new("item", "industrialised_weapons_police_military_0200_utility_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "62296758ae4e182a36e8c682123098ff986f20a468855c77d6669c64341a32d6"),
		new("item", "industrialised_weapons_police_military_0223_compact_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "59a997caca05e1505c89134cd95562bf907e50456928768535d2526243f56246"),
		new("item", "industrialised_weapons_police_military_0238_heavy_duty_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed1d974968abc200b580e4900aa97ba08dae284757db583710b6f3a920c1df81"),
		new("item", "industrialised_weapons_police_military_0242_folding_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "68a022b13f3f8ab24755872383c6e6db726a8b7c4d4de715ceb09a7d120df90c"),
		new("item", "industrialised_weapons_police_military_0254_portable_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "254bb25b7f6f04cddc7cdbc34074c9bc55e1beb5e360817234444d882f1b08fa"),
		new("item", "industrialised_weapons_police_military_0259_portable_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc74030e2a928bdf2af486a7dbb407a4df4f0349a28ac7f0019967a86918b764"),
		new("item", "industrialised_weapons_police_military_0263_workshop_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "98ebb778c186b7b4d8a9af1f11efea0bd79d826b2ca78a20e84aa0511b5eb1a7"),
		new("item", "jewellery_bronze_disc_browband", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "15e756adfac98dbe23423ba43d151a6f12600a7cd96d3a097a6ed68c891e76fa"),
		new("item", "jewellery_gold_amber_drop_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfe175d908c9a0175ba96d4ec8ffb1f42a930323d4f904dd6febfacc7beb3d68"),
		new("item", "jewellery_gold_carnelian_bracelets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "715b408b2a2056b9474f29c678b1543a6af4a7bc897a729020a1f21fc96cbaa6"),
		new("item", "jewellery_gold_serpent_bracelets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "795b5272f5a2b56507446b6d5ea73e3cdf295ae738b52d5612b3dcf8024c809c"),
		new("item", "jewellery_gold_studded_fibula", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b100357a9937bf260dfa5d7de7f4a6a3b2d6f0628d8eb818c09706e853b6a71"),
		new("item", "jewellery_shell_and_bone_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f6d87473b189ed53400422c86e5b721b074f56f425e248bf3cc154665ea46fd"),
		new("item", "medieval_annular_bronze_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c3eb204aef0997b3f4951cdeab74b956a515e18bf230c48bb79a94fb48bec7e"),
		new("item", "medieval_bronze_armlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "65d00852895dc1e606e6ca2fd060dd2cb5a41f6f944dacb6538f140dbd7c6d11"),
		new("item", "medieval_buddhist_memorial_tablet_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb8c6680939a753381dcc0a55f2401d33212030f4817c0622b43dde6826a8981"),
		new("item", "medieval_buddhist_nun_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d68a2d50dcc91d0fdaa12e587f7acf405cf607e89c9c71aaca50ae23c2d4b4f6"),
		new("item", "medieval_capetian_french_moulded_walnut_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9e5c3900f7bcd2a7e5ea458c5b7657e714b4eb24fee955791c4532c0506a3be"),
		new("item", "medieval_carolingian_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1bbf82a19bd930574a9a51e1bfd5a6d8befe321b3310824cf5b2692f01ab280"),
		new("item", "medieval_church_bronze_thurible", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8a94127de7b501052e0b84127dddba79b95f0efaf9cfe4f6d8b885a9044c52d4"),
		new("item", "medieval_church_funeral_bier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb97d19474d8cffddb480f52da981f7e55fde988cbb2ae26e02784e3bc85b232"),
		new("item", "medieval_church_oak_pew", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1d73c12a7cc25c9c15d9d0b25275d55daa6244d37bdf75a10b915b5d22e3cb3"),
		new("item", "medieval_church_pulpit", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8723e5a959966a69c91f2e95429270674e76b2584b50fb0c537fba61be4f82bf"),
		new("item", "medieval_clean_linen_coif", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3f9495d3ac1a9aa3c0b36e8b5a2a1b966ccb05d61f9cf52ed157555bffab689"),
		new("item", "medieval_cotton_sirwal", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cef81c65ebdf608efa28cc082383bc58fae1ffee11b39dab53907aebf1945b8"),
		new("item", "medieval_decor_ceramic_tile_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b086f433af24d644d033130ae306dd2967b7c9998d974ffbe5694ab246b2949"),
		new("item", "medieval_decor_cotton_floor_spread", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "30152ec93ab54c1971b4fbb5ee24f3f593fb175939fc97cc95482d8806d5d5f9"),
		new("item", "medieval_decor_islamicate_cedar_lattice_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d0182ba96e830fa4dfb449e902f32ee06305959dd26e604199bb226e54023ec"),
		new("item", "medieval_decor_linen_wall_curtain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "43245e6cdd8e612ed5582a506625fbb637b48200c1b969936c97b9fe31b8f343"),
	];
}
