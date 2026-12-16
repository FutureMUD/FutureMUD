// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch060() =>
	[
		new("item", "renaissance_food_iberian_tuna_empanada", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8cfaeb3af443bbc2c4ff03dc735646a753a9476a3c5f54b9dd18a8edc18efdd2"),
		new("item", "renaissance_food_italian_buttered_macaroni", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b78ae344194e199a4d0e42363eff0c1062858035ad7231a5a8eb81b4af3cc2ff"),
		new("item", "renaissance_food_italian_fish_jelly_medallions", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e3eab131c12b93402ad28202f6f2748d3eddb2fa4d41248f74d890d428a95a0"),
		new("item", "renaissance_food_italian_greens_tortelli", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "90cc83a88d6cd77db8c42b79d5f08679652eb8ba5a10edecc1b266d625b4c376"),
		new("item", "renaissance_food_italian_revested_capon_showpiece", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b205b5b8247b081d0320307677c74fe0ea79683cc6828c219cc8b8e00912383c"),
		new("item", "renaissance_food_italian_rice_flour_gnocchi", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb79c32b8451a0123285de951042d70700f21c2257049e38d1de16dd7a24ba0c"),
		new("item", "renaissance_food_italian_spinach_ricotta_torta", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbd50e8a9d2922649febe3fa90b575bdd563046cbd3f6297367e6aad48a078da"),
		new("item", "renaissance_food_japanese_grilled_miso_rice_cake", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c36bac842c2cfec9e7feb617a2c2abd59eeea5d543df7b60efe2a6264377e1f"),
		new("item", "renaissance_food_ming_sesame_paste_noodles", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "75166212b2d2d0939c7d168e65ea7f0a42ae3ba6aef3755fd08e5631f268a272"),
		new("item", "renaissance_food_ming_sweet_bean_pastry", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "75331a4eb25df2d31b47915a193de6c1c397cf2bd10b11938dcf4263e45a68c8"),
		new("item", "renaissance_food_ming_tea_house_soup_dumplings", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cf62802b81b8156a8049b0299c8383d80616e9a8a49d7e5dd713db0de284011"),
		new("item", "renaissance_food_mughal_mango_like_fruit_pickle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44f790f45578dfbb66df0433f68b6066729e9f245c29e19440719586ce6cb13a"),
		new("item", "renaissance_food_mughal_royal_haleem", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "db193c755859afb7f2267f816fa011699705971e2bff61fae924098e8e97df4f"),
		new("item", "renaissance_food_mughal_stuffed_sweet_flatbread", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1566b869e2e045c76a2cff6cd596b203b945b64ecdb094e46b48490bf77801a6"),
		new("item", "renaissance_food_ottoman_borek_meat_coils", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8488a6c76fcc9acca4e6dc2e6e5164847bb8626ce19d38ce50fcf201ba5f69c6"),
		new("item", "renaissance_food_ottoman_kadayif_nut_nest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "61ee9968cb7402c5c7be6369d85d928fef0ef29cff390960ef6c46ff1b173a98"),
		new("item", "renaissance_frontier_muscovite_long_caftan", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec0c11428edf3c1c1d311e11cc5781bc298fa3a0fa96689c70f55b7fa1989d22"),
		new("item", "renaissance_furniture_aca_glass_front_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "172b4cdbcd13ee5df68848472e838ebef03680d28b81a64b986110d65b901af3"),
		new("item", "renaissance_furniture_and_freestanding_weapon_rack_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e50c353d103ad80674ad8fba18633b9900fc0d59bdc5c3b9588479690b2dd014"),
		new("item", "renaissance_furniture_and_shield_rack_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67d0aad3970c32e12617fca5671e98e861f2dfc08b1a5a6cd309983cf4778b61"),
		new("item", "renaissance_furniture_car_stepped_display_shelves_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba9dba67286c370fa6489c6488dce42c2e28db471f0ad65bc5dc2a4f55ffc760"),
		new("item", "renaissance_furniture_cef_lock_fitted_weapon_cabinet_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "77d9f068757a98a85a1941873d6c174c800ea6bea8fecf21e153e7688d87ab4f"),
		new("item", "renaissance_furniture_cef_tall_wardrobe_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "70684777a2d1493aadc9b43829fcc281822d3a6ba8a93d86e49dcb6e937ef058"),
		new("item", "renaissance_furniture_cen_chest_of_drawers_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "39213abf267d5dea6d2a33b8668eaf5754449308a94e9c6e5a29afb97ab8fc7c"),
		new("item", "renaissance_furniture_cen_low_drawer_chest_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "caeedccbec09db0ace13f22542a53aaf3db51186f451f88e29cee0a5aab50ebc"),
		new("item", "renaissance_furniture_cen_secretary_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f76bd305891edccd3168ee81a0b240a295280d247285f4a1b4f9cec997c90311"),
		new("item", "renaissance_furniture_col_end_table_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed6b194c2535fa290cf99e4dc0038d5447e0a3c42addef13d681fff3184188ae"),
		new("item", "renaissance_furniture_elite_household_bridal_cassone", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7bd84c5a58243d3eb0272384689da4ee431a5dc1c9940b16bda6114021c9b3b2"),
		new("item", "renaissance_furniture_iba_cloak_cupboard_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cc75591f41676a47bfb92d9ffab0958faf54736677f53c2a17f40e9873da031"),
		new("item", "renaissance_furniture_ind_harness_stand_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "97b257fa8f4f194607122f9e11a549051e9f6d42ddc6452e8ad636c31a4d4647"),
		new("item", "renaissance_furniture_ind_travelling_wardrobe_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fce7e6c07e565984d24d5e46e9c7ec72225598ea03a3509ff92126024bd5843"),
		new("item", "renaissance_furniture_jpn_household_cupboard_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "34a34bb58e08b590ffa768228f732251a53c7bbfc313fdb2af5c4e3c2a5379fc"),
		new("item", "renaissance_furniture_mar_helmet_cuirass_stand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2ee2153eefdcb7523b82911a99583a9224a1350f6dc1b5588571e3e2e1aef56"),
		new("item", "renaissance_furniture_mar_lock_fitted_wardrobe_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b785de7dc6e0dab13b214a3ad5a9623c2ad65c129c3ff8c8d8e928dbec1b7c84"),
		new("item", "renaissance_furniture_mar_matchlock_rack_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cae4356cfe53fdd9d96aecaeaa9b3c6389276a20a85f3dd3b600dce34017838"),
		new("item", "renaissance_furniture_mar_writing_desk_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "563f3a33a4128c43c263bf9f01df4f4d8892c18e6879abd4fb1172b645cf6e86"),
		new("item", "renaissance_furniture_mea_lamp_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e23741c28cf9532b54a0429b5b224ca9b0d00d3aaedbd3772b50d6a2198e7a8a"),
		new("item", "renaissance_furniture_mea_lock_fitted_cupboard_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8db8af1637a21086c9fe8cc07a54905b13b9f8dfaa47866dde5e0488b33f6420"),
		new("item", "renaissance_furniture_mes_campaign_weapon_rack_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0d9ce6651b849931b12735b217e4ba4c553f4359824be6e6cea59b88c1671ef"),
		new("item", "renaissance_furniture_mes_sword_rack_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba9cd6739b08b5d3a01477ef4eb8eaf5bf6b38bba5f3239d534b946ebda2a9eb"),
	];
}
