// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch032() =>
	[
		new("item", "earlymodern_jewellery_it_earrings_109", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4efc64f5d6653b95f0f1366c12072c0af0747dc4b1e31dadfa20ad40a6335ba9"),
		new("item", "earlymodern_jewellery_jos_pendant_343", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dcd4b7bce3cc44e0e9e5e04a504b0ab861cd43701ebb3de985dd94a65402bec5"),
		new("item", "earlymodern_jewellery_kongo_brooch_490", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "347fbad7c9167b20c1a1a178305978ce1c606a187c6e8dc2195101be9f2acb24"),
		new("item", "earlymodern_jewellery_mag_chain_necklace_205", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae91901b640cf82ead009c4ef2adda5e410e08103ad4d6accb12297ed26d97c8"),
		new("item", "earlymodern_jewellery_mag_ring_201", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdcb3d62b040e5af6f93f02a69f5fce8577d7267b2b5cdfdc299cb5b805bc44a"),
		new("item", "earlymodern_jewellery_mag_wreath_220", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc0d31655f026a053d782aaecf2963c9dfe70844f41e5d42cd384fb0ef95dd51"),
		new("item", "earlymodern_jewellery_mrd_pendant_263", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "665bee22ff66b5b5aca3f27b7bfa80ee76d8fb0e52263f353e6a0923522c4a0c"),
		new("item", "earlymodern_jewellery_msea_earrings_429", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "594f9754c7a536d9e9330feb092cc734fd36150367d40139f0960d53ba02e344"),
		new("item", "earlymodern_jewellery_msea_hairpin_432", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2282f4ded5d84f8dd29c5377316f85ae73b91b720a8842cd51a4bf4231d603e"),
		new("item", "earlymodern_jewellery_mug_diadem_254", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a966f2d9c4417850f3e5022c3f247ed78e22bc0e08267f3bad58400f46e003bd"),
		new("item", "earlymodern_jewellery_mug_ring_241", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b164ef879f4708a78333fe20dcac17605bd2b3b67e811437587f88015efefc35"),
		new("item", "earlymodern_jewellery_nl_brooch_30", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f7781545a37e9f49780d71c0d7612074e193d965a1bbe9543ddacb337f67ccb"),
		new("item", "earlymodern_jewellery_nl_earrings_29", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1b76d772d14395c4aef78cc45acfec641509e87ca7af7e2595ba89006335469"),
		new("item", "earlymodern_jewellery_nl_hairpin_32", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8707eea2358f6fac20fe29a0476675f3d07b65a983a91267bb68d84cd4235d52"),
		new("item", "earlymodern_jewellery_ott_hairpin_192", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1c4491f297d8d46f6cedf971c7a1f5efe1e2e72c9f159db671b805d3217e268"),
		new("item", "earlymodern_jewellery_plh_chain_necklace_145", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad2e39dba45dd72391847ca9dd0f87469b34bdfd4e67abd6e395c6aa7ef4cd01"),
		new("item", "earlymodern_jewellery_plh_wreath_160", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "713adf14b699f6fa1b02753107c4887475e6523752d9299d7c149ff8acf8031f"),
		new("item", "earlymodern_jewellery_qing_hairpin_312", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb55bf061d2e81de95f488733f6238d327fa929f256715f0126d67203224bcac"),
		new("item", "earlymodern_jewellery_rus_anklet_168", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf3e7fa12eb90ac69823fee211cd255f331f3e46eab699a3f68d3c915d38a638"),
		new("item", "earlymodern_jewellery_rus_belt_ornament_176", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c5228d7dbba82889dfd84cd4288430e1ccebef4411b2129d509424299419eaa"),
		new("item", "earlymodern_jewellery_rus_diadem_174", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d1d320ed5513e410c2ac65bd2792c6b99a26709b3b27052c54c574a9d3640e9"),
		new("item", "earlymodern_jewellery_rus_ring_161", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d17909e188da8b2137cea5c1346d43ea190b8b3b92fde65fc631424237cfebe"),
		new("item", "earlymodern_jewellery_ryu_badge_397", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8333044835906bf5b05f044c11d2519b473c42e70599c163b518d5481c8b177b"),
		new("item", "earlymodern_jewellery_ryu_pendant_383", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8551baac6985c38fd91bffc67104976c32c2d2416b8af63dbdf203764ca6d43"),
		new("item", "earlymodern_jewellery_saf_brooch_230", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "75c55361f6e288b13c6370c441b715301b2319b0062b43b2005cad8e7f28fa8a"),
		new("item", "earlymodern_jewellery_saf_torc_239", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "522e3db89ecd259b2815632f3ce7fabeadfff02a3e03455ef6a8a07fdd26f62d"),
		new("item", "earlymodern_jewellery_scb_badge_137", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa121757f1101739ebfe809f97c8d9394ee44ba082756aaab521d540dd148f8b"),
		new("item", "earlymodern_jewellery_sic_pin_291", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2264f6171c620aebbbfb8c1fce009a329c4994af0f74fff73ff210cb339f2732"),
		new("item", "earlymodern_jewellery_sic_signet_ring_282", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "60113d36387cc502d580f5a261e2e14020de6eeaf2b5c69068222d75e72a936e"),
		new("item", "earlymodern_jewellery_spa_chain_necklace_565", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3e5b4df0c0a55a3bfb89a3a2e6d5130e65451563f051de9351c0237b9e3c0b1"),
		new("item", "earlymodern_jewellery_spa_temple_ring_578", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ece0cd83b5146ec747dcf130d76fa1d80847b7aa02fd254437b314e22922da6e"),
		new("item", "earlymodern_jewellery_spa_wreath_580", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1fccf513989ed0c03651009b80f8b9eade22f5aaeb911a2cc18f5862af7ae15"),
		new("item", "earlymodern_jewellery_swa_hairpin_552", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "51b2681c4fb0b51d2df54937fa7ee86fa695c6fc44c38b4139c449eb4691edf9"),
		new("item", "earlymodern_kongo_noble_female_court_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9d1da54335197533671cddcc0c9f2f4280b3ab348c32fd9d3084567bbdf4eda"),
		new("item", "earlymodern_maghrebi_clothing_short_fitted_caftan", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "15b6e74967afec95a05bf16d1f6f9c56658eeaa7f34537422ff218b1d0ae11c5"),
		new("item", "earlymodern_maghrebi_clothing_sleeveless_gandoura", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5a1da984ad310405cdf92bf6282ee42901482dc39a16c3fe8be6968f5baa10a"),
		new("item", "earlymodern_maritimeseasia_clothing_patterned_sarong", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5273199d16938944732f98a43d719d1c76e4dcc8c98fb7b1e7c5e59516be5726"),
		new("item", "earlymodern_maritimeseasia_noble_female_court_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b0bcef353d397fd19bfeffb2707e4d4526937c605508bbc5712de1407947142"),
		new("item", "earlymodern_military_accessory_armour_oil_flask_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b50b832f4242b4e6d47868acf070f7b932825e5bddb7ad83e0c64b37647f774a"),
		new("item", "earlymodern_military_accessory_armour_polishing_kit_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9babf799751aefc4e4734b0b22e19f77975f6cfd569e9228451fe13856a13901"),
	];
}
