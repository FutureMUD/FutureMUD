// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch034() =>
	[
		new("item", "earlymodern_furniture_sca_side_table_07", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b100805d49018db1dde03c12fb65a36239cee1a90a9e906e7401c979c2168b89"),
		new("item", "earlymodern_furniture_sca_wardrobe_14", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "18d1658179e6a4f0614a4bb4bce57388f9d2e5289ed3c881ecba596be969f261"),
		new("item", "earlymodern_furniture_sea_side_table_12", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd9e2102fab85611ea131529d57f5f019da88a63204d81d5ba300acbe5d44da4"),
		new("item", "earlymodern_furniture_sea_weapon_rack_10", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "76fc417d9603e9eaab05ad436d821d8830fa82de2e211397905b6a294bc3c158"),
		new("item", "earlymodern_furniture_sic_clock_case_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbbeb1a2885d6c4fb6a2554fbcd8b6719161b0d232b56e9aa1051968052bf6a1"),
		new("item", "earlymodern_furniture_sic_mirror_case_03", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b68d52dea006a7a7be9ca68d4ff25625d802f9fa36bff89b70b679ccd3cf17d3"),
		new("item", "earlymodern_furniture_spa_clock_case_09", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "59c44282c6e3ac5a3f4fde7b1d6266a24a75d019267a338674bddc51cf2bfa7a"),
		new("item", "earlymodern_furniture_spa_weapon_rack_02", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "301ffa0d6b81d4862f30172488eadd9a22e6876a3cd38586eef7b01b2b76f080"),
		new("item", "earlymodern_furniture_waf_bench_11", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c12fbe60e43050007820ac59ef59fdff92a4042dd15f8ac47ebe8f88e6af42a4"),
		new("item", "earlymodern_globalmaritime_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "96b722940b67075cfb90fbb0690037a9410812b2b8e8aef7016dec0341864033"),
		new("item", "earlymodern_globalmaritime_officer_tropical_company_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5a8023d872b93223e386e129ed84d987a0731bb8d2c23434e40e942fec7e0d6"),
		new("item", "earlymodern_headwear_physicians_round_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9ffb7d13412e1531528ad720e2c52fa7ab88a1fe7de330555d86ec062d854e4"),
		new("item", "earlymodern_household_account_box", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ba105690d0febbeb2acca093d026476e32adb4e228635a01bcf0914c32300d0"),
		new("item", "earlymodern_household_coffee_cup", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d48a6d29a67a4387a4b8e9dc93fc4cbed0d44a873048e7b0d51931d6b2e54d3a"),
		new("item", "earlymodern_jewellery_and_armlet_667", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "056a0919932480a128cb655ce7b5ef711fa76ee1518ac78fd629fa2a0c828335"),
		new("item", "earlymodern_jewellery_and_hairpin_672", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2096d4ab280311ea731756fa4d80a272d1fbbc5839faace28b4d7dd51444f2f3"),
		new("item", "earlymodern_jewellery_bra_bead_necklace_584", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a4e3b5c0e5507d2b90cde434ed666b6de864e831a1c6ab85b2ee8fc9812da48"),
		new("item", "earlymodern_jewellery_car_ring_681", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fce9e80da694935ffbb32d3f728ce07f986b9a5cd0b071830879cee877db0c41"),
		new("item", "earlymodern_jewellery_car_temple_ring_698", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b6f1111ce9128c012e012f9132f3db08ffa335e5437782a7eb939bd2980eb1e"),
		new("item", "earlymodern_jewellery_edo_hairpin_372", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "191f3fe41cd4d4323ac26d33803cf2199010a92730af3e22cac757c057462158"),
		new("item", "earlymodern_jewellery_ena_diadem_614", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "48f025302902bbd53801a2af8dbc07af656ebdbd6ec7a54d8964d43f2a0a0da8"),
		new("item", "earlymodern_jewellery_eth_diadem_534", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a654f1b9501e38dc098a484e23501a1465125986b71d216d7e214c0ee28b1bb8"),
		new("item", "earlymodern_jewellery_fr_ring_01", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d944fc6665d3eda73e51587fbe42a21a1b705d3dbeb424d31931f84de29fa35"),
		new("item", "earlymodern_jewellery_fr_temple_ring_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e60573d0ce7dd5c49742a4f2d10a231445062bdaab3ca83936211e95a652fec9"),
		new("item", "earlymodern_jewellery_gb_torc_59", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a5e27494fb4489ea22395ef0569c9484957524f7df02e5feb1da3e8098c1722"),
		new("item", "earlymodern_jewellery_gmt_hairpin_712", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "80f4d1d4a3aba2d6b63fa6e866458c46789d77b12ad5041f6c8d01a7fbce80a4"),
		new("item", "earlymodern_jewellery_gmt_torc_719", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c58d1c9c1db553496aa49a689ddb41a05d0ddd3cc13016b3d43d1971204e6ca9"),
		new("item", "earlymodern_jewellery_gmt_waist_chain_715", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4526de12e8038b371cff5eb3e79ff326cb4efb7a15283ad780efff964babf3d3"),
		new("item", "earlymodern_jewellery_hre_circlet_93", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f83764ad44f0065759b9c5559cd3f4f04e00ec257e052d315086600e17551c80"),
		new("item", "earlymodern_jewellery_ias_earrings_449", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f721dd8873629c1e7705ffc62f5215e5868e944a6567c9a241ddc5a4b77b1ea4"),
		new("item", "earlymodern_jewellery_ias_torc_459", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "43633e19824e85f7a4a5b424d777dd534d4d6c051f47fac3a4e973eba81d75a6"),
		new("item", "earlymodern_jewellery_ina_badge_637", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7951561584129edfbb3c7e1cafad6c9a19341988ed47985a03e4a92761ecf1ea"),
		new("item", "earlymodern_jewellery_jos_hairpin_352", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bfc0aab581b871504da1da74266198ea72b5cac4da927e35d561da4e27683f0"),
		new("item", "earlymodern_jewellery_kongo_pendant_483", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b45eaabaa995a87382199cceb06f6ee5f3f09f73caef980590a17b7f06cb1f8b"),
		new("item", "earlymodern_jewellery_mca_armlet_647", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "60de023a0b335dbedfda9b84a4ef052bbcd7e2ea41eac23ebd00b8458029095a"),
		new("item", "earlymodern_jewellery_mrd_bracelet_266", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac85c2b511cf376da4d8a7728613c5763100dafa5dbce4def89779301563de5b"),
		new("item", "earlymodern_jewellery_ott_badge_197", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b576b5dc6f74eb04d7fc376068e7754b48f7b8bad37bc6114fe89393c551ffd2"),
		new("item", "earlymodern_jewellery_ott_diadem_194", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "68aee81c8f91212f1b626e68c3facc3ddd98c9b6713d41e42285d628281922bb"),
		new("item", "earlymodern_jewellery_qing_anklet_308", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff870a50a971e5efb9b0e89199d5fad233d8c1f3e9f5cd0758e212a44a9717e0"),
		new("item", "earlymodern_jewellery_qing_badge_317", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "084db292c89f90ce24f1b13645b16d60061e5f30e5c04c28edef85ff24af92bf"),
	];
}
