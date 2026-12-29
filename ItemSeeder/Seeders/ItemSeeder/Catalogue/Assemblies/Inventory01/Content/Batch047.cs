// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch047() =>
	[
		new("item", "industrialised_weapons_police_military_0093_service_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "4856b3b9e42bed2118069cb3d76e27d0563fe2e7f22f8334ec91645d67ca1c4f"),
		new("item", "industrialised_weapons_police_military_0101_precision_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "78cc328f494de30e9f49c08b47c7e21026227bad10694e49242fe6854600ae42"),
		new("item", "industrialised_weapons_police_military_0121_lined_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "67c7feacc5688d55db75045bf2dc0b5aab43818eaefd2d48ab056cc32f0e8327"),
		new("item", "industrialised_weapons_police_military_0138_ventilated_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "f13a91601b30ad03958b47e4ec5df20cd2a62e96230babea343203c542a84ac8"),
		new("item", "industrialised_weapons_police_military_0141_stackable_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "036b9f3ebe32c4297faf82e86bfb6dd568c73c7fefd3ecc6fb44fdccb904a9a1"),
		new("item", "industrialised_weapons_police_military_0187_travel_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "12693d8d81928eee227b66591199c3eab89650e848c8e5d5f0c51036eb404b70"),
		new("item", "industrialised_weapons_police_military_0210_plain_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "edab59afa43f86b2dbea2eedaef2374e56c49f8e51355b8a4f3b698c0ffe4b63"),
		new("item", "industrialised_weapons_police_military_0235_heavy_duty_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "0bf8c335f620229ec4afcfb3711353567e3319462b5ba36e3ea4987164001cdd"),
		new("item", "industrialised_weapons_police_military_0245_folding_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "ada94888d3083916da17004f9abf93268da8ac26f88106be68d19d11c84c9540"),
		new("item", "jewellery_bone_belt_plaque", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5841ee36601eefe0c838b5a1e160adc2e859091f43a7f5f2a2cbad6265a131ff"),
		new("item", "jewellery_bronze_animal_headband", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0a8fc0c81d8f8925586be8db69c4a3c49c6fb7b667b063204004677b1520b61"),
		new("item", "jewellery_bronze_bead_headband", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fcbf1f1362318681f2f6e8da31eff180c8610bba2f8be3d5e6663b3d69b5f504"),
		new("item", "jewellery_bronze_chain_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "73fd0773f5dd93e8e866ccce9074e09f36a67884bee45f26fb97f5b8350b2abc"),
		new("item", "jewellery_bronze_cloak_pin", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba9a28793fa2f35606beb512ace7687863f18e6c896843da5497186f3a7b75f9"),
		new("item", "jewellery_bronze_loop_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6f467fd548a1a174504d63d254e330ff9a9f851196037ec9cde49868782f64f"),
		new("item", "jewellery_bronze_rosette_headband", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e7cabc2ebaea2ac35d5342cbf96852a754b9d99e383599043ae7a4223f13d78"),
		new("item", "jewellery_copper_ram_bracelet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "61024c61482be553c25ee6c0effe3dad07c25c0560cc878a73524a81eeba622a"),
		new("item", "jewellery_gold_carnelian_broad_collar", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8d32ac5714170705202061f73dc89bccabc9d288667ed49e334b264de000ad5"),
		new("item", "jewellery_granulated_gold_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9bbd704963b25d3fc188a328a4a156cea561b03e183cd9a27eed5fe2b083b803"),
		new("item", "jewellery_shell_carnelian_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "45d7549f43b0c4ca0a87dd7dbde8619c108d806b93ed62a6316305b9dc2977d0"),
		new("item", "medieval_abbasid_cedar_document_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7113549452a281bf5faa6c151c7d6c0390133d0f0636993d298d373e59c014b5"),
		new("item", "medieval_andalusian_embroidered_silk_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d760f0882ef5402f3798c3ea63382cb229c4e85c12078c1ec43f09b49b98db8"),
		new("item", "medieval_apprentice_work_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f3ea81494979060762071487770893500f175603d3c808c76c5c97c44134b2d"),
		new("item", "medieval_buddhist_altar_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec04f98224a1125fb7162e03e99c989bb499723f312e93e1f105c908f86d896d"),
		new("item", "medieval_church_stone_baptismal_font", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "70a3fbe6e89932f42b092c959238c2d7ecbbd15a7bfbada10e9b9b463cc94e30"),
		new("item", "medieval_cotton_qamis", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cac43ce018ddb4731383ff4654ad6f0dbdf2666cb63e98b4495323bb4203853f"),
		new("item", "medieval_decor_steppe_felt_wall_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8a02b45f4e0cf81bc940560027e25e9897fd6e39449a51861990437e2dddbd75"),
		new("item", "medieval_decor_western_stained_glass_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbde76ab9554215947d64e9532383eb400c9f9c88eb2b40f5b4bd224a5c93e25"),
		new("item", "medieval_domestic_fine_walnut_armoire", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c15161bd94340f709a0afeff043c33fc388eaad90960a6a7d479f4bfb48d8c54"),
		new("item", "medieval_domestic_fisher_net_bag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfd5c5ae58d1b142999557c4401028a2ea9c96b1c610a97ba1aa1077ffea25ae"),
		new("item", "medieval_domestic_linen_coin_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e25989f6bc44700aab070b6743986cd380c40fc8ed1bdd5bffb0ed4ce938f3f"),
		new("item", "medieval_domestic_narrow_beech_cup_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "240d783fb503a9555202b28060bed78895cf6cbb9b2f73cc95f6eb96001d868e"),
		new("item", "medieval_domestic_oak_household_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a49a42a753437d95acc72125c8b403653f7eef401307e840a421339dc6dde206"),
		new("item", "medieval_domestic_oak_small_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "466cc056d763f30e3f2e6e50da205c3d27270240878cb078211bf3492385a0f6"),
		new("item", "medieval_domestic_painted_small_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b34b52104a948099aa221dfb08f803b12540b5346454b6dc09dc998f34610028"),
		new("item", "medieval_domestic_pantry_packet_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b3bc3b9b31cabe5ae0fdf034bcaf3af6b90cf1ac9f6adb4cdcfe9650bb4b069"),
		new("item", "medieval_domestic_powder_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c590041d8cc7f707cd6a894f63d15a82503b145de15aaa39ce3166956af23805"),
		new("item", "medieval_domestic_serving_sideboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4cb0ce0f39b470e1147b96d5fc9104cf026411893abd7b27c923fd52153f33c8"),
		new("item", "medieval_domestic_shoe_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2361000fd927751d1dbe6f96dfa78c454b4bdf77d8804d14fbc9d3970e08d933"),
		new("item", "medieval_domestic_split_leather_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cf1088051bf6f2f0a51bf150aa695d5684d06437d93076d967c1d7230041d8e"),
	];
}
