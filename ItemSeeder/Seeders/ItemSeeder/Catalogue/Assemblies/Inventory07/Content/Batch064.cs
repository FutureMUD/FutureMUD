// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch064() =>
	[
		new("item", "renaissance_ottoman_broad_sleeve_outerrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8271c4135f2720629176e52d810aaa5f4e430fc81f424a9ad1d90260d29fd0d"),
		new("item", "renaissance_ottoman_broad_sleeveless_vest", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f0d9b846a77ef85e64597b5acb7bccc4a7883fa8f4bb2dbdffd692604632735"),
		new("item", "renaissance_ottoman_narrow_riding_trousers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "34312d9dc5103e06a144ed16457e85d0069ff460397ee8c4f016ad010e7fcfdd"),
		new("item", "renaissance_persianate_domed_courtcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "574e9aa9c288b146ff5375c23412aed8d5c38f0eddd58232fef4fa8fec7ee912"),
		new("item", "renaissance_persianate_short_fitted_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd286022a5785bb772ed42459d98a1bc16d5f308dce1888d945c562c6f663157"),
		new("item", "renaissance_personal_atlantic_contact_shell_bead_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "94ac652b1eeedc6797c9dbbf452a86dafafd9990daa9aeed9d69aaff0278f7d5"),
		new("item", "renaissance_personal_urban_kitchen_shopping_tote", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "70415b104a5f5891cefb1ec05c2c44c65aed97b733d85282fbdee685922f3694"),
		new("item", "renaissance_repair_rough_scientific_instrument_repair_kit", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5f361a32b69ad47efe1a190899e95aab2dfe1746e7518c1f0b56418c432d938"),
		new("item", "renaissance_sahel_broad_rectangular_robe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5258bb0c65fa751cf40f35a4574e1336999e1f9d0050c3b34c00e7c0139b4132"),
		new("item", "renaissance_science_armillary_sphere", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8fb8093f66793954f23b41e49b0a166ae2e4eadc624ed372ab5a034eb29ee34"),
		new("item", "renaissance_seasia_structured_headclothcrown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8df7b047eaf3885a2035f88ca12e3441c962e64a67654415727acea547e7f380"),
		new("item", "renaissance_shared_clothing_front_opening_long_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d51f880d0d94f4651a017a9d215430311b4e38905cfc465e5e37a8e02c45f0d"),
		new("item", "renaissance_shared_clothing_quilted_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb31201999409d5a9a21078746943b93b4d12f059ec39048bd657f56db74e80f"),
		new("item", "renaissance_shared_clothing_soft_slippers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0086cd4d749ddc08098d2efa2fc7ec7d61222c18f4caa0ec11ec63eb5b68367e"),
		new("item", "renaissance_southasian_flat_wound_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e6198f8d48c4dbe3c2ad65a669ba1200f7d14b16201e98354c25df6cb579a9a"),
		new("item", "renaissance_trade_andean_storehouse_chicha_vessel_cradle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "30517fe27f7a361fa11d9f0df59230fe894a08325beb31db5a17845b7359f6eb"),
		new("item", "renaissance_trade_ottoman_bazaar_oil_merchants_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8ab54c42972622189ce683566154ecb324c966659c9642e89c26813f8b82c98"),
		new("item", "renaissance_trade_persianate_court_manuscript_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f96a35d50c991ec0704f7a4cfba33d1df5b2f3e803f019d124e108406bf09f1"),
		new("item", "renaissance_trade_sahel_redsea_indianocean_caravan_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "950d9a36553bfdae52a9a59d2ede2f13a8b20de7d2fc25294daf66d07f9bc7c8"),
		new("item", "renaissance_trade_urban_kitchen_grocers_till_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e7ad22e299b6d9cae8ba8a0aacfd2367145cededefc7d0ee4f56d53c69f01e4"),
		new("item", "renaissance_western_broad_plumed_ridinghat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b8d7aba7fe6f74b812c0c43bcee74cc26dc867d5e24485560219815ee6aeb6f"),
		new("item", "renaissance_western_french_hood", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d0d22e72d10c49d09983b1e2f4771885dbb8eed580bb3ae5bbcfdccb9b2fac6"),
		new("item", "renaissance_western_full_petticoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0208a288a28417cca48c39f343b86a0205d172a22581f8918d28a016087411e9"),
		new("item", "renaissance_western_long_skirted_doublet", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a73b6baaf26f6e28659c8c4dbb80c4d785c89335c10e47da178ebffc61983f9a"),
		new("item", "renaissance_western_square_neck_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3562307517954ef97c93c11331437418d647da46f5008b60dc47bab85a2f0f1"),
		new("item", "renaissance_western_square_toed_shoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbb7d5d0d44a5164dde479cf128cd703a0b6be6ce87df2ded25d1d53206e9bc0"),
		new("knowledge", "Anatolian Textilecraft", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ee618a13a758ef71c1873f8de9a287fe0a6610443b2063bae8d01df878cf0ae"),
		new("knowledge", "Ancient Herbal Remedies", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c1ea4f276cd7d50834a8f2bd94a527d984d1083f4183db94906f66be5e8aafe"),
		new("knowledge", "Ancient Surgical Instruments", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d09e96b9683bc6bb3fed444c418ad6cd9596ec69cf3bcb55294de76c9c19d42"),
		new("knowledge", "Central Mexican Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c28676b3358cc9ff2f9d4f24f184c77cd081ae105f29ee002cb582289f2290c"),
		new("knowledge", "Dressmaking", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78e721cf584d8eab9c4b02eb7527ee79f2b4d0b3e5517dcb2d9bb8b13f82a1f7"),
		new("knowledge", "Etruscan Textilecraft", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf9c3aa46242edc4525a7530599eca70482c6deb5827717a279a42c18d13b2f2"),
		new("knowledge", "Germanic Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2af082a860f035de757061181eb4bfbaafeb203df5e0cbe17132cf5f4c8e0db"),
		new("knowledge", "Household Sewing", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72df427b59cf680317649cbccfe931f5c8fa5f8ffe88eea6959cf92b179615bf"),
		new("knowledge", "Iberian Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8feba0430c7a97a2500f1f8408e9a77e647673631cb4faabb2df9bb223cf00a8"),
		new("knowledge", "Italian Sweetmeats", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b168c781f819a24decdfc3d8d0b9185cc95f2c4f388a1d19208269acc91b8ed9"),
		new("knowledge", "Persian Cookery", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f58539ca0256615ab932d49512841fa770e50bc01b81dd0e85d677ea4497152"),
		new("knowledge", "Scythian-Sarmatian Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8859db9791960f28f5d962ff6a101ef334081a61cad6fb5fd7c7472a94af247c"),
		new("knowledge", "Stocks and Sauces", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c9aee7053ef76d26bf8b6fad8301dccf44070a0de7f911e510c47a6b2c89f01"),
		new("knowledge", "The Stillroom", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df6151f00e5a00ca6cdc076695646e713f7079b1311614824a7281516f0630dd"),
	];
}
