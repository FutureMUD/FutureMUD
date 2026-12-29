// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_jewellery_garland_wilted_ivy_wreath", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_ivy_wreath"], ItemSeederOwnershipPolicy.RequiredRelationship, "ee51ff61275eb5445eef732d3fb0a7481296707bc5ab6c9c61ab6fcedd122f8f"),
		new("item", "medieval_jewellery_head_court_crown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "098cc0d8c4e42106731ffec60cf764e30c1fa512cf5cfdc5f0a7e43987830678"),
		new("item", "medieval_jewellery_head_pair_of_bronze_temple_rings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "383e377d3c356d60f9e0b3aa036ecdd7a2ed2fa46032d5579b81e42954834408"),
		new("item", "medieval_jewellery_limb_copper_toe_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7d73c64e68b20917373e22cf610339c4475fa675617e2f56e50456602f810dd"),
		new("item", "medieval_jewellery_limb_horn_armlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "88633d9389dd11980a7178d34c230d065f366563a508ed120750a0840e713f02"),
		new("item", "medieval_jewellery_limb_jet_bead_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d141dd8d3ebba060915126876f64c6a30da29b9c00645541693011a24d10519b"),
		new("item", "medieval_jewellery_limb_paired_gold_bangle_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "59a8e4a97a730ab36b354db201b9cdba1df643ffe6a445580ac4f633797d5e4c"),
		new("item", "medieval_jewellery_limb_paired_silver_bracelet_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd1b5ad199aebd542f0989d337afaa4405b2a7e67352661db07d25bbaeffad0a"),
		new("item", "medieval_jewellery_neck_black_jet_choker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e59844e166f657f2458e3ed7f72593f71584d839d8ffb47f3ab0979a5ebe39ce"),
		new("item", "medieval_jewellery_neck_jasper_bead_string", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce0a19a8e002d075c24ffc09cb2e45822eead9855c4305501dc0220c5ec5a785"),
		new("item", "medieval_jewellery_neck_silver_close_collar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8bb6c837cf3eb9e7ac9309fee3ae71b3b6702eaaec62f1276b9d96dfe4c362c"),
		new("item", "medieval_jewellery_pin_glass_headed_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "50379487885025c8846af3f257f2f83e473019613c475975747eefd79d13277f"),
		new("item", "medieval_jewellery_pin_narrow_ivory_hair_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f22fde9940ccd0328f720f3fa4b8c72e9a9b65a8b017bc3b4abc31e07b2ff83"),
		new("item", "medieval_jewellery_pin_pearl_headed_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "823c3ec119975ce394e750690b868c81a526721385668f0560a219f0b87bb74b"),
		new("item", "medieval_jewellery_waist_coral_hung_waist_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "98fecd7d5774c2d371d84f1e17b15a3c2b58beb51bb2eecb45b409f7d03f3226"),
		new("item", "medieval_jewellery_waist_finish_bronze_waist_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24fd4057b0eefc879ac065080ac97f101b03ac06d5dff298d0b988d222af205e"),
		new("item", "medieval_jewellery_waist_leather_waist_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8b4afc06f000519a6e02da80311fdceb085e6fed6e20d0f8a9e9fae46e1d62a"),
		new("item", "medieval_jewish_skullcap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "15b2b645c480d3cffca56b661cff48ccc18328348d2200ff4a06814e089b95cc"),
		new("item", "medieval_latin_amice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed7191ca945f993247864906c85885c8a4199fb1deb99223f7170edde8f8785a"),
		new("item", "medieval_latin_black_clerical_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "09b4f484a07df672073cb9e1d6ebd861254f777f2776f79af0e4631a97efe6ae"),
		new("item", "medieval_latin_black_monastic_habit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f3308b4e0ddb548952d4423d8c19faf2f03d6d15367f1fc14769ec646aff15d"),
		new("item", "medieval_latin_friar_grey_habit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cd05bb74bc0e3094c40bd75071504a019e8bdee658ecaa7388899f6cc3b09c8"),
		new("item", "medieval_light_beech_wall_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0f049d9e6820570a0d69ada07d2d3d95e7ea7861747d449ea75b51700a7929d"),
		new("item", "medieval_light_candle_storage_rack", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e68a04bc049248a0ce98b995d2be244d02f425b08480d08dc7dad0d4c6f6aa0b"),
		new("item", "medieval_light_east_asian_paper_candle_shade", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "584baabe158bc23a694a4351328fdae953f0bf4ab15f816ed07933e41800f9c5"),
		new("item", "medieval_light_hanging_lamp_frame", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8329fb2f15a96ee0b774de97c7d3e7a517f09b79763612c2f0981e75010f820"),
		new("item", "medieval_light_mediterranean_clay_window_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b6f32052de0bae5d8087f0e687da96dc9f5832d335dff8776aa6538bcb9d6b6"),
		new("item", "medieval_light_oak_torch_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "046c0fa6ea5c19a811ed0eed92609c4869cc7a2d7a29f9f31047edd8988bf53c"),
		new("item", "medieval_light_short_beeswax_taper", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb81df52f10b26611c68acae9d8ceaaa63fc51b18fbffa22f759b64b6cb74fc0"),
		new("item", "medieval_light_western_iron_cresset", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e407cc68c6637b619f70016bb0473915adb436227adaa505cb47a044ceccad7f"),
		new("item", "medieval_linen_coif", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "895d08a42f74b922f929331071f7f8cc78dd80a996b582d9bcb9f5024da734e5"),
		new("item", "medieval_linen_headband", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6119aa8881e44c6f59e2b675ccab72091ea968ce69108dc369e6c94a1e307fe6"),
		new("item", "medieval_linen_sleeve_guards", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "34e7bd478206af729abe16a80cd731568aa447d41a30ca615282629bba25a6d9"),
		new("item", "medieval_linen_undertunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1c5f047064ebfbaf73d94c5d271156cfe628d72ca8001ccff8dce34fd5af15b"),
		new("item", "medieval_locking_domestic_guesthouse_strongbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "36d3921d2de4034e9ebbe5590100a3480142711c8f07f4994c60edab50b6eb25"),
		new("item", "medieval_locking_domestic_mediterranean_cypress_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2e48bc41f40a43729ce4ffbba5ad45b76852d1b2b2707b78a88747999f4a1e4"),
		new("item", "medieval_locking_domestic_oak_locking_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "954c56fea0eec7bec68bcd8780e141d1b5e215dd452da763bbebc54a5ebab168"),
		new("item", "medieval_locking_personal_cypress_document_casket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8d2f3f6d71b88df7ee2d748aae1b4155d9a4ff8d4cb7cc0e6c3121c6bb308b4"),
		new("item", "medieval_locking_personal_seal_casket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7610a271b6df515a08d8a2256e9eb459bc2b00317db4523092463d2cbab9f375"),
		new("item", "medieval_locking_trade_warehouse_strong_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4767e924abcafe87cae69c8e85ca330c71f779e5c3f69134aa8b9a23e1e585fc"),
	];
}
