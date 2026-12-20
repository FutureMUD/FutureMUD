// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_military_plain_shoulder_arrow_quiver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d6c551f986d06c747eaa57a42fd439414216ab5498a31a6ad5c4ea46844cab3"),
		new("item", "medieval_military_plain_surcoat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "055173c1fa0256a53fa68ca546c9590f7b06fd00fefa908810e394d28d44c9b4"),
		new("item", "medieval_military_polearm_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e5d990063fb31b067470df5caac00eb889e084684624bdef252dbd4d177721d"),
		new("item", "medieval_military_rawhide_lamellar_cuirass", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f3bbe282062369358161100221ebfd5f641ae67c2d7ea38c6a53fc4a69c345f"),
		new("item", "medieval_military_sleeveless_padded_jack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "26c929a56104843fcffa8a930b553fcc56b0ef72b9967ff608a59dfcdc4b9fcd"),
		new("item", "medieval_military_training_war_hammer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d59a9184c221b43e517bfe89e3a55fc3c91de43808bade125843a3f513f318d9"),
		new("item", "medieval_military_worn_war_hammer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "90fa96bf8e2713d124328343eba26054a8df8cfe77a7c74ed9b199e4a82e877a"),
		new("item", "medieval_norman_split_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5f153071af625afedcc6c2ac15adb9a606b6967ca483630143a1b4dc43a3cd2"),
		new("item", "medieval_northern_blot_offering_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "53e1d462d111bd139be2fb0097110189a0b1ca41218c600c5eb3db648159001d"),
		new("item", "medieval_repair_fine_metal_tool_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "751507434d731df8de296d83d45c2e20166457b6570cf80b77df1fd954461818"),
		new("item", "medieval_repair_metal_tool_repair_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "280eb4443c1260e524280a481759ec3259004a4fe6b1a0b89e1a16f93125c77c"),
		new("item", "medieval_repair_pot_menders_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "432737fd4200bf479f5cb3094a072acd84c969e1c90cdf7b8fd5db693d28238d"),
		new("item", "medieval_rus_poneva", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff00330ed4f5686f817a96c32f443ded8aeca184e607b0e58a2336382d55c541"),
		new("item", "medieval_rus_shuba", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed325c27d48d6de6e9225afe99c30e47fd190d56dc10c9dfc5a7b5c76f0adf6d"),
		new("item", "medieval_rus_sleeveless_overgown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fce21ded7244523f19f2415dafc69ef715f133c73724f193a5b0d9105309f4d9"),
		new("item", "medieval_shared_barrel_bit_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ad61661c107823a5f37003b7f7352618c8ad8e46882dc5379145f14c4f614f9"),
		new("item", "medieval_shared_fine_brass_warded_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c99e23905a6a878c2da499fa12486ccbda535ba366f3893837979145131ddcb"),
		new("item", "medieval_shared_fine_chamber_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe4a40db8fc5d7f469a824ac08ac51deb8e8f6b80a20e06ba89878f971a266e5"),
		new("item", "medieval_shared_large_keeper_keyring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e09f07706a116d7d9c1eb0b6695481d3f32ae10f6a706d52bd65f972b05a88bb"),
		new("item", "medieval_shared_rust_spotted_warded_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7e84bfffd882e9fca1742a8880304ee519c4d8bea6359fe184013d52876efe5"),
		new("item", "medieval_shared_shop_shutter_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "efef282036bbc84a597b66179a5b93619ed5fceb961112c544843719f5db9289"),
		new("item", "medieval_shared_shutter_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "38cfab04029ac8f104d4f232f0bde8c6ccb8e7cb4f12640d542f8fcef9b19863"),
		new("item", "medieval_shared_simple_iron_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f351848c205accfcee497e20f32bf6c8662c25e10c668234631133954407dc1d"),
		new("item", "medieval_shared_small_chamber_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "01c7672f6ab6dfca13bd2a177a28d36a391ee9e008e9b145fe71aecdc4ce9e30"),
		new("item", "medieval_shinto_miko_white_kosode", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfae106c80208b6d91f3313c86248362637870044bd459da70d7311b47dce724"),
		new("item", "medieval_shinto_sake_vessel_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f50307dd4fbd14e6da8180653efff5db18c5fd455870088af2daddef70501c4"),
		new("item", "medieval_simple_bronze_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "85f6cb83dbddf7a136de8c3fe3aef8511d54369f4760b675da61cbb8c4fd1257"),
		new("item", "medieval_song_merchant_headscarf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dcb6f5683fac776e7f35c64c05b3ae7d533b97ea8ba9b61a97240e0660c83cea"),
		new("item", "medieval_tableware_carved_ivory_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc1ef38748f8e74ef61d292d081397fa6045faced3ba2c9934a3fd6bc174569f"),
		new("item", "medieval_tableware_coarse_clay_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b70d260db8c738c8c0f7fa025e129b77f55e7082612b120c1f15cffdbfb909e8"),
		new("item", "medieval_tableware_leather_canteen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aad0914b8f94592a8ab062b25c54612226fa4813048a9b199fb20aa6b4e35fc1"),
		new("item", "medieval_tableware_market_sample_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed7fa0d12dff3dc8e81c587229f9069cf6ae3533efd8136a89c0f1fee4e73f42"),
		new("item", "medieval_tableware_oak_trencher_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b55adb71d67a40c279a6a376ebbf44e837de46f7603a7ef7de7c6c5b3992eb4"),
		new("item", "medieval_tableware_rimmed_earthenware_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "571330ced6b6dee3141384e2b42b45730560dfe8047097838283c2c2d45318a7"),
		new("item", "medieval_tableware_sauce_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "36874516ba04bda269430554cc669c7ba96b4fc349cd0df335ede1f85bfbfc52"),
		new("item", "medieval_tableware_shared_islamicate_urban_date_serving_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d17e5321a094b5eaf21bb0717bb578b60dd7b7f821dd6e62f960e4a9701fa51"),
		new("item", "medieval_tableware_shared_mediterranean_olive_oil_cruet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "52c6612498c98bab91a4e4ce2b695651672e1539895c7d15b5dfac84c3b6691f"),
		new("item", "medieval_tableware_shared_northern_north_sea_horn_feast_set_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d16a38a9a68e31bfa8f71c923a8e765d2c434ae25cc3b2e9073c309a178c1b74"),
		new("item", "medieval_tableware_shared_steppe_and_caravan_hide_waterskin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "12f5d777d44345881e7e77b86839e50f5106e3bb0521b781fce5b88a363874c3"),
		new("item", "medieval_tableware_shared_western_european_manor_wash_set_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "826a6419114b4ef4e4e1be1f3794f4c60bb6f072366d32e3b99392d3db036e82"),
	];
}
