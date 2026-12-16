// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch035() =>
	[
		new("item", "earlymodern_military_firearm_toradar_matchlock_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1383bcef49d17e494ed82f7f47b1fdbd03802b00819288737bed2af7187c008e"),
		new("item", "earlymodern_military_firearm_wheellock_long_gun_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d22643b9dd6d1107c9583850b98e0fbc9a7e755901f7f1d1dcfe825b464474f8"),
		new("item", "earlymodern_military_firearm_wheellock_pistol_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c154ff2b76f671163f16ba42e5702dd3f835caf9108147c48aa8d5f5e8096f0d"),
		new("item", "earlymodern_military_firearms_belly_cartridge_box", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d84ef76d2deb07fbc2f878b15bc24c987893638caeae197909d01f4688b18c88"),
		new("item", "earlymodern_military_firearms_gun_turnscrew", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f10430867624f085ae046e7f5599e22bc7282abe40aa433348dae9f6fbedbb2"),
		new("item", "earlymodern_military_firearms_match_cord_tin", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "96f9c085cc9ac45fa5f560fc07b24f2b37341ecd89a379054139b07055c4f185"),
		new("item", "earlymodern_military_melee_ball_headed_mace_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "50ce062b7255789f76c165ef36b8af2f702e8987661b1bccafbec30550237b43"),
		new("item", "earlymodern_military_melee_broad_battle_axe_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a8e3718b2ebaad09c84de2b173e71b682c878aa696f6947d9e153703a2131e3"),
		new("item", "earlymodern_military_melee_corseque_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "74aedab3264bcc1cf2375bcbc7041d825cd30655d5ade75d87bf0649501181ff"),
		new("item", "earlymodern_military_melee_corseque_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c286a69df3f2dd07462b7e55c26a93d013a1242a30cb1233ced407bb3446219"),
		new("item", "earlymodern_military_melee_cross_bar_hunting_spear_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "daf95168da879cec0778ac4abcaaff4de30dee927865d814ed4a973027a75298"),
		new("item", "earlymodern_military_melee_flanged_cavalry_mace_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a79873a61471cb34712b07db1e1efa84eda7ddc92849f8a10a356fdadc16dc1"),
		new("item", "earlymodern_military_melee_flanged_cavalry_mace_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3378ab9d76224f1a9cc67792d253e50224d1aae1f5625f0e87ef7d55f3f392fd"),
		new("item", "earlymodern_military_melee_guisarme_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c3b33ed65d21d327a9ea2cb80757c9b937275ddbc1cee46c4e61af4b6477a0e"),
		new("item", "earlymodern_military_melee_guisarme_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ac44b9ae5a2afa3bfa38df04dd3df99391be867aca614540bcb87b701657779"),
		new("item", "earlymodern_military_melee_heavy_two_handed_axe_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "60e2cafe70212788a1478003e0f43a6e62a4ee283c76b6f4589208da1c1ba3dc"),
		new("item", "earlymodern_military_melee_light_cavalry_lance_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa0a3217e5969940097774b0c7def3276ad6b2907008d186a9a3947a976cdc20"),
		new("item", "earlymodern_military_melee_light_cavalry_lance_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "857fbe6f72dd699ac19bc5dcb3027a9edc33889135551f50e59769ebfeb43e83"),
		new("item", "earlymodern_military_melee_military_smallsword_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e60afae7ffc9f004fe74737cfb9de891b273a7a799011b5f55d6572bf78d32d"),
		new("item", "earlymodern_military_melee_naval_dirk_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "102f6937ea83a01c3924f74b5a41950e32f7ba094e79d5ebdab115fca79ba903"),
		new("item", "earlymodern_military_melee_naval_dirk_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e11a7a1fecb6dac47838b7957ce6bfc7e6134d956785eb3534d862e5ae1f059"),
		new("item", "earlymodern_military_melee_presentation_smallsword", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7088f0e906f58260dcf0afaccb962022facb0d845e6032a26779b1d8e93e09b5"),
		new("item", "earlymodern_military_melee_shotel_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4372ba90c55f287bf530e4d461076bf126e26b6b19b431bab017daa6bfd4ff9"),
		new("item", "earlymodern_military_melee_shotel_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "abce51d4f6c5831f427721e66afda8fd8683ed001f30a6b9c94729cdebcce2ce"),
		new("item", "earlymodern_military_melee_straight_backsword_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f9a8f7922b1a4801d1e63544bd538befef12cfdbaa4d7c153add40f2465dd74"),
		new("item", "earlymodern_military_melee_straight_backsword_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "892eca068cad6699b813231d8dc62a9130c702c9048bce4cda14dba312d18bf7"),
		new("item", "earlymodern_military_melee_tiger_fork_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f883670218b26df08fad6e54624904ae6e03c6ae8f01633f5e3e9a3246d0bea0"),
		new("item", "earlymodern_military_melee_winged_hussar_sabre_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2c2ecda53646fd2cdcfe947331caea88c8f6609b0de6b509bf67ac942a620fa"),
		new("item", "earlymodern_military_melee_winged_hussar_sabre_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2fafd10bb5839ef21a2416732bd4bacb2dfe918bf4c05c3230a1539988b54afe"),
		new("item", "earlymodern_military_naval_shot_locker_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6df44f79582de5a63ffaacefbb87397b3ecf8bbb4c9e5db50a07ade3be3f7093"),
		new("item", "earlymodern_military_naval_shot_locker_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca457f10cb70c956f43202430bcf1c905a775de3cabfd2e1777d2ad4ac31b484"),
		new("item", "earlymodern_military_ranged_chakram_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "79bc667843fdcf9cf6f618392203ac82cb93df825bfdc4c422d771786c91cc34"),
		new("item", "earlymodern_military_ranged_francisca_throwing_axe_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "60fbb83d043ef7100644b6b7d44f01040511930bdfd8805aae42d42a44af5361"),
		new("item", "earlymodern_military_ranged_francisca_throwing_axe_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "714ec3199eb3f36f5c2ee55ee7d415454d9215a835457ccf38634a49b3af950f"),
		new("item", "earlymodern_military_ranged_hunga_munga_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "322bd504bc302abd722dd3ba2867f1de49e138e215269367046be77847367159"),
		new("item", "earlymodern_military_ranged_hunga_munga_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6307b0c42ecb6af66de08e27760305c1305fb53b84a702cb14958b447830026"),
		new("item", "earlymodern_military_ranged_japanese_yumi_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "03abdd4f3a3b2ce3e06705a41d35b9e7efa978b0f6765f8c2427a21074dc666d"),
		new("item", "earlymodern_military_ranged_japanese_yumi_service", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b06e6102ef67ed0ba504b61cdcc2f293f8e3525a0737d0344e5c002058ef9d02"),
		new("item", "earlymodern_military_ranged_ottoman_composite_bow_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8b5a4ac9220a7b08be5401354ca05a21e8cc004b89133a8d4111fc9f30f5136"),
		new("item", "earlymodern_military_ranged_straight_throwing_knife_fine", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a6c1cd628af32de9573878e540750d37342b88a153c55b8d4209a749882f844"),
	];
}
