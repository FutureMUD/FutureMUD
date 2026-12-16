// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch034() =>
	[
		new("item", "earlymodern_furniture_mes_cupboard_12", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "61b84dfa2aa4176a92b98d7f6b2863e164096bb7d267097a707a8f10e14777cb"),
		new("item", "earlymodern_furniture_mrd_armoire_08", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc980cd8015dd463d1ef44ad9a0fff2719d7f586fd4c42afe4e1e24f1ec3be01"),
		new("item", "earlymodern_furniture_mrd_bookcase_11", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "94078c7a81064aa41a63a3efffb0832ea536004e14dfb52773a1d683392e1801"),
		new("item", "earlymodern_furniture_mrd_screen_03", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "87eb99e9d9c8add1929c2c84f917dd2325e9d3e236ebaef52f14dbddc5c740fc"),
		new("item", "earlymodern_furniture_mrd_wardrobe_07", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "94df1ae80d136aa95766130d6e1ecb9dc36901c06da33fc6c4e6ba157c3ded46"),
		new("item", "earlymodern_furniture_mug_mirror_case_05", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a51b8a90e0a08cc6fa205966f89a4c559c017926e78ab102668a0d5d3cb7301b"),
		new("item", "earlymodern_furniture_ott_screen_07", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "963ad04a5219b7e3ad9b52db2ed13deadbfda7c32a83fc412d3810c4ac18c324"),
		new("item", "earlymodern_furniture_plh_wardrobe_13", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9402b657df390a3833f8eca2d6722f1053704883ec8253cd37d2e8ea8426b82"),
		new("item", "earlymodern_furniture_ryu_counting_desk_09", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "60988bb451c3ee4a40a98dd995ec0fc13e868e0f3ccb7ffd833cef696ec70e6f"),
		new("item", "earlymodern_furniture_saf_armoire_10", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "805deda448fb374d2f03b2b333b863d6c83e8bb29a7f3fd8d581a667ff9b8eec"),
		new("item", "earlymodern_furniture_saf_display_cabinet_12", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ba08af9cf5bc60a8bebdcb20c6a1dd55cf2b5fe646170c6a8f12b730357df3b"),
		new("item", "earlymodern_furniture_sah_display_plinth_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "86cfe5d14a6f53433fed132dcebaa7dc5938c8cb64281216813c6e4e3060f91e"),
		new("item", "earlymodern_furniture_sea_cupboard_05", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bb7b9295ad655180507e1f2ba521fa67c4796f69728af993e8fb5cae8ef45a4"),
		new("item", "earlymodern_furniture_spa_linen_press_13", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "40240bed3178ae2f8fddeb7cc133a29a2be6fc138f200cc52111c00424f1ca61"),
		new("item", "earlymodern_furniture_spa_mirror_case_08", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "33d6538bea9578a36d4089bf69572a91699c2ec35ea963f9d3f553597295322a"),
		new("item", "earlymodern_furniture_spa_wardrobe_11", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3da9ce13d901b2ef34d6fc7f40d4d7813b5dfcc65ba6dac8e962b0a340cc1ebd"),
		new("item", "earlymodern_furniture_swa_armour_stand_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "29b65b8057159b845b9e69a4d5ae843c42c85820a17b6077230f1c0f5539459a"),
		new("item", "earlymodern_furniture_waf_cupboard_02", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "284d5a5143f5959a9351907ff87cfa67248e6c1b0226850d385331e19d64536a"),
		new("item", "earlymodern_furniture_waf_display_plinth_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "40d56787eedfbe46bca0c95639f185d91a96720ce0eaed7759cedc61357ee677"),
		new("item", "earlymodern_headwear_dutch_winged_linen_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0556aa9a31ea235f88939f698108a795520d9f343f5e587da9f2503551c58f6"),
		new("item", "earlymodern_headwear_ottoman_broad_muslin_headveil", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "39119e044fe1b5f3ab8b8d43ad1fd037f7b3c4b267b73bad830cf88950a4dbda"),
		new("item", "earlymodern_headwear_pinned_riding_hood", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bd154438fd46508780d87d34944163655e250ca7b3c2432b6cb94fb2564da45"),
		new("item", "earlymodern_headwear_squaretop_riding_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "138bd18d5f8ed4158dc490fd63d2738b4c85258aaf2c6c1c3868024f993fa8ba"),
		new("item", "earlymodern_headwear_tied_campaign_wig", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "167d6031fc3b82e2860ef5b8e465fa6390d154dc714b4042db5d5e01dcef37e6"),
		new("item", "earlymodern_household_fire_screen", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "54fdd2e814969e1a6eed77fce44b4acab46834359bcba7244acb03b43659708b"),
		new("item", "earlymodern_household_tea_bowl", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0753ee4b2108df866c480735149ea70fb1415b38df3bb9733779b11263ecc9e"),
		new("item", "earlymodern_iberian_clothing_woven_fibre_sandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "247c85fee05f08bf4a8a12ea5af120e95d83d93daeff154e6d8cd477c9bea3a3"),
		new("item", "earlymodern_italian_clothing_striped_cotton_petticoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "da4807d39eb8a390db3b2b21f4e7cd356695d77b1f369ca80333d51c1fcb45e1"),
		new("item", "earlymodern_jewellery_and_waist_chain_675", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "981d497939f8c7a2ad9b821e93e568d138d1f6a647653778e53d05256effa58d"),
		new("item", "earlymodern_jewellery_bra_belt_ornament_596", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "90c19b078be1f78aa38b40bf0fdcc4313f9cac779500b0e7b97ed6c42dc21128"),
		new("item", "earlymodern_jewellery_bra_pin_591", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3f6a042edfec1ea80c5fed270370a8fb8df88d028371d7d444f2f83b09899d7"),
		new("item", "earlymodern_jewellery_bra_temple_ring_598", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2456da4226f950d2bb5e2be5c1d14906dfc70afd191ae81542d8ad6db9200334"),
		new("item", "earlymodern_jewellery_car_pin_691", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d68de937f3e2d602e0290721312ef7add20cc577724494803b103deb0584f68"),
		new("item", "earlymodern_jewellery_car_signet_ring_682", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6257033712564632ae3ab40daa219b8b19a06395b42ecb19503bf92098f9af4d"),
		new("item", "earlymodern_jewellery_edo_brooch_370", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "15743bb41a0743b082c0f1c0a36be47110d24c559e7b0b52fbf2a09cd5ede5f3"),
		new("item", "earlymodern_jewellery_edo_circlet_373", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "df4e662a893a8692a497e1c0fd1386417ff05a4281981fab12cc1647d8e0c24c"),
		new("item", "earlymodern_jewellery_edo_torc_379", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c0e4468df9888239462965a43755be3a8f00aeb67e7dbc4cdb74fce1a40554a"),
		new("item", "earlymodern_jewellery_ena_anklet_608", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9be36ab4f811fce89a89ca433493b4fc90154aba3c667333b08ecc91a0d39d26"),
		new("item", "earlymodern_jewellery_ena_bead_necklace_604", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c945c52d272441177fe8b6a63196faddf821ba0c8078138696131478472cd42d"),
		new("item", "earlymodern_jewellery_ena_belt_ornament_616", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb573405aae9a05b93fe7b43253ea9885a73ff4bb25c0289416329513a66463b"),
	];
}
