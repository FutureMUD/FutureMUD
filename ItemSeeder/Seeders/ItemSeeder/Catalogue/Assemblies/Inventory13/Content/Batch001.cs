// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Reed_Pen", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "645d9ea6adc816b45c2496b7c47ad2238af77c3f7d7408eee17c0b682ba8a671"),
		new("component", "Antiquity_Wooden_Block_Surface", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "92c02fa0ca9334c288a74ba3960cd373e8addb66b1d8e0e434cc100ecf72b65f"),
		new("component", "PreparedFood_Antiquity_BrinedFruit", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e35986ca7efd8033aebbfa4d9010df95208c3e1e24b36471617084802ea272d"),
		new("component", "PreparedFood_Antiquity_LuxuryStew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8262492c0ae40a3d77775b1020bffcd9f88b6d968933cf01aea2b8eef5dbed7"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_cape_pickled_fish_curry", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4ef05b6693c539a5b5d718144dfb6aa2e9a43f5a923a949448e3f0887730e56"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_almond_macaron_pair", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "73d5d8fa0657890587cafa33c0820d752d0339d9b5524aea24a29f3914f8f515"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_german_potato_pancakes", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "183342a11e30814307c3932a0c71a6ca8de5c6333308325f66bcbeb4dc486f02"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_lowcountry_enslaved_rice_peas", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd602365c20f5a4888f35699a5e7bf789a4031b147e1852aa1fb0c682f76ac54"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mexican_candied_sweet_potato", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fdac1c23b313cef171d5ccf0e57253254682d02e8998522b5aedd67036bae385"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_jalebi_yogurt_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "718c913d201fc767c85f448531cf91cc7a805d714288f5f5466b9665d8845a46"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_tea_egg_plate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d6a417f3e8a15c5161b598ef65b6d431c72c348beb302f378892181115e3701"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_herb_plum_meat_stew", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4fb248db393599290405defa3829980a3d082a1945d4058413cdd4260e4d351"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_rose_nut_nougat", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "49ca6f45b4a80587cbd0b60504c36f3f897b290d9c5a591d57700c5da031d050"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_slave_ship_coarse_bean_ration", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5de7da25502fc3c4c8b06a6bef01cc236ad16536b214f256e86d6d91606e845b"),
		new("component", "PreparedFood_Catalogue_medieval_food_bread_bound_venison_mortrews", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5e2cbeff39e4638fc7b834d571b2a58f20daec58e35a21434bf2446919f2085"),
		new("component", "PreparedFood_Catalogue_medieval_food_cameline_sauced_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a804e2f079371cec070aaeef9d7a5149f9714241beb4a7be3fc88e0c8b3303f"),
		new("component", "PreparedFood_Catalogue_medieval_food_castle_shaped_bread_subtlety", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a3f593003fc83ac83ea09b400a8853451a215ad18954411e9491dd4dbdf1523"),
		new("component", "PreparedFood_Catalogue_medieval_food_festival_rice_flour_fritter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9436681ad648ca819338e8c58f3a520cb04aae78289c838095e845f56224584d"),
		new("component", "PreparedFood_Catalogue_medieval_food_garrison_wheat_harisa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "97a90d6c4970232ea3b91c74467391af7ccff4a5c395427fc12ba40c0204c29a"),
		new("component", "PreparedFood_Catalogue_medieval_food_guild_feast_pottage", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5cac725b9f909b3c05955036b5be4b5651778b29c63e55847edf976428d8c018"),
		new("component", "PreparedFood_Catalogue_medieval_food_kanem_court_sorghum_meat_pudding", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7671196eb7cd650435cf85c8a166fa4ecbeb4bcbb6dd5f5fcf92a409073f3229"),
		new("component", "PreparedFood_Catalogue_medieval_food_narbaj_pomegranate_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6acd26cf0327bb38ee802a3572adea4d802a79aac923de8f63bb6e531316b19e"),
		new("component", "PreparedFood_Catalogue_medieval_food_raised_meat_coffin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d38f35022729a687d254fb2e8585efdee37530477e5af5a3bd5a325281517e5"),
		new("component", "PreparedFood_Catalogue_medieval_food_sahel_royal_roasted_meat_powder", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f41a4fb7f288dbf3a763d99adaf0a882c230346db390438d20bb58c492ee8eb3"),
		new("component", "PreparedFood_Catalogue_medieval_food_sikbaj_fish_fast_variant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c44ea4001e7222cdb09c8aa5530540812795a793cb6fe46c2f0bde7f356e08c7"),
		new("component", "PreparedFood_Catalogue_medieval_food_sultanate_spiced_meat_skewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a745ba18031b0452d17e6f641639736844208f9c807195ad2df603a765913e71"),
		new("component", "PreparedFood_Catalogue_medieval_food_temple_ghee_rice_offering", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d51ce6abf1c9a2f8ab8231b511f17f49eb6ae0b919857d11b1ff97fb03ba46e"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_acrid_burnt_grain_ration", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7396946ab68dbd03d8cca87b2c78a7ee0b63e7c85fdcbc1d24d8440a76d369e"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_amaranth_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1889caa9026829ae29420c11caacb9ed383a4e85b1a7e3a3cea14a3914978dee"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_anise_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09f3f4b68a11c103723c597e7886ef9cd5d4eac75303eb36681de6c064f209de"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_and_leek_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b1f1c07214cc507330e8fec55b71e21d647921b07959d36d77bc4f5dd6320d1"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_cabbage_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "efa0f441ee8bad6f696a4a162e1884d5bb5ddffd25b3906d8e5a971eddd7ad06"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_filled_steamed_bun", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00d1c6ee1c5bda5a249c4377260aa48f51ceccd1ac75eabd4481eabd1e582eed"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beet_greens_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2dceaa7775a2f9e8f3ef9b4bb9a96f6387e72d11a8f85add1f3b0d40dff2c3c4"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_barley_potage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e001e4e6f7af8c078333751ee890d9f064606a19fac8d1603dfc5a8214b52aa9"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_greens_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5a8e04d8a5c959d80ac09f6ecf65a769f98ed33f18d535ac25765341b9365ab"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_berry_drop_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2b5a7f9056367ae0255975f29e15eca2b0a190ba1dea5da37e44b50f76039e1"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_chickpeas", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "078ec0fe871ea4634e49dd3af0426d8f620c549201cb86c07daa6583a53dbd7a"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_fish_roe", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2c6af52cebcfaab63bdf36e6ee90c5c229d15cf5f88365777fb82f4a5d7bbd2"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_goat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "973ebb2102fe18e1a3db3581c1a5cd90b454e2af746d40c6ed75a2612c0fdeb4"),
	];
}
