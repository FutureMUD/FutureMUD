// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch062() =>
	[
		new("item", "renaissance_jewellery_iba_wreath_50", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5806ac08e6e0f688b7306d13307f2fe8b977aa2eef2faf79c5c8fdde66a8b38"),
		new("item", "renaissance_jewellery_ind_devotional_badge_563", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "31716e2ebfe37d5cd0422cfe3b3967256a171ad35bae2829420632639e088b14"),
		new("item", "renaissance_jewellery_ind_prayer_cord_564", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a786450d3031ddcad44b50dbb61031caabf1451ef96bf9a01edd9cc304555494"),
		new("item", "renaissance_jewellery_ind_processional_ornament_570", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9ee5b9b16b7a35af56352fe1025b9ad04257d2c90b92219da4c06b05ac61f55"),
		new("item", "renaissance_jewellery_ind_torc_559", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0f626600b5ab0aa9ed535a5d2ef8e84daa79306be26933a040ee799952e9abd"),
		new("item", "renaissance_jewellery_jpn_anklet_308", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d99a03d3897e45d2e5cb160cc5634f1f95cbef0939b27f7793d8377dcd79f8ef"),
		new("item", "renaissance_jewellery_jpn_bead_necklace_304", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb8eb4d478fdda1db027dcb3c5f73bef9feb301e8fc8ac999e3808057f45f61d"),
		new("item", "renaissance_jewellery_jpn_chain_necklace_305", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa41b885519a7a53a370f898c788f15811712d61ef4b3246793782f1ad246315"),
		new("item", "renaissance_jewellery_mea_anklet_338", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd07e736289ba43c272226826349af7ec1e11f4fc2c2b99d68b18b72698b3ea1"),
		new("item", "renaissance_jewellery_mea_belt_ornament_346", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "564a2a7b2b056bdfef746cbe142f3f69f5edd4f6cff842f87aef865db41a9c79"),
		new("item", "renaissance_jewellery_mea_pin_341", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "483e0452a9bfaac7b8f248533801ab2681e3f885446d06e12cbbd1618ff8d568"),
		new("item", "renaissance_jewellery_msea_diadem_404", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "30842737d096ff875b97c93f933f086485b1b43bf5c9952a0dd49f96189edee6"),
		new("item", "renaissance_jewellery_msea_earrings_399", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e76d0b91d17a78f29248a05fe91a3d933ece21404b70dedc11f8c1c28a6f7a6"),
		new("item", "renaissance_jewellery_msea_portable_panel_419", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "04776f03162e83d9a8714d5f18258f86c97cec646ca0183f6c63702daa660697"),
		new("item", "renaissance_jewellery_pip_incense_holder_238", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25450b962c2daa9ca1b7dce09190967f8fb3d209ee7b776cc6c39b3f4560f994"),
		new("item", "renaissance_jewellery_sas_anklet_248", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "585036fff88747e357606fc06ceda24372dffc553156cdc7c90ae8fda35608ad"),
		new("item", "renaissance_jewellery_sas_pendant_243", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "36930a4cf5e051e0bd3636be494c63f3c9f5ae22786984006c2c8d521b9e279e"),
		new("item", "renaissance_jewellery_sem_hairpin_372", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6b0d8214c10fa0ff977ef4574c0d5951a770cd5e10c6f8a96512c39bd2734b8"),
		new("item", "renaissance_jewellery_sem_waist_chain_375", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d53b2c16a7a00d24007e9279435ae512c84338232406da2d847ca9ee4c81920d"),
		new("item", "renaissance_jewellery_stp_anklet_428", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c17faa9f383f20730efea11f730163c3abaa524f484959f5adc49e1d5d35f8e7"),
		new("item", "renaissance_jewellery_stp_chain_necklace_425", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09e4cb6955af6b11ffad9bfd67ca05332f271e3942f63319975d7442f5b17b7b"),
		new("item", "renaissance_jewellery_wer_processional_ornament_30", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00ac25a3a91691d0551947b893a35dfb840f8ae3c9faee9c17e599c11aee60d3"),
		new("item", "renaissance_jewellery_wer_votive_token_25", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ae37c885601681f8b5a6ac809849dfad75943b7c206e592353085878fa847a4"),
		new("item", "renaissance_joseon_broadsleeve_scholaroverrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a82e284b332d0b87ffd7120a0d0e869d3a1af30ec1b40f1b6cee933e98503913"),
		new("item", "renaissance_medical_aromatic_vinegar_cloth", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e32cbd848f6be53cd992505128d9ecb790b698e6df6e5b89123fd6aafd7eba6a"),
		new("item", "renaissance_medical_bone_saw", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "10e6a3dfbf1849edefc51d37766098a6fb099663fc5ddffa969ed720d21b0028"),
		new("item", "renaissance_medical_distillation_alembic", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c5d54dbad9927590df0b0da0cdd4739e72d801b89d7c56451d8bdbf599c2155"),
		new("item", "renaissance_medical_enema_syringe", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c1d2caf06dc414170d8d50c14f991b1607fa89f62895d2ff2df3fafb85c260e"),
		new("item", "renaissance_medical_powder_paper", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9daa85d2818e18d3f5450769b4669c60b8f7ffde86ba3ae03cd58fde8e37929"),
		new("item", "renaissance_medical_sickroom_chamber_pot", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f6a6a170f4d973b26d6b5031d525b468b69f14acff692273e8c968039bbfa80"),
		new("item", "renaissance_mesoamerican_tied_cotton_headcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fa276ad2381be6922e39ccd99dea4eab5070e573ffa5a4894bfb9845673c80b"),
		new("item", "renaissance_military_armet_italian", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfe1296b5188212dfe6b20db2067c8e2bd1e026f4650561ee32d149e1f6c5265"),
		new("item", "renaissance_military_arming_cap_padded", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e177113a5d4c5fe79b5213503a98fb70e5a3702a7038886e44b8b0732e6bd912"),
		new("item", "renaissance_military_artillery_stone_shot_light", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "36eed474202e83be7e82ad8d4fff82e37d37297a58209e57b3dc462f739e6433"),
		new("item", "renaissance_military_carbine_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c057ca608ea8ec29c8f0563ede8ba4745ded68d19260fa4276666cf4478c068"),
		new("item", "renaissance_military_demi_culverin", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3253d0ed148a2d50ad4bcd77cca2433df6577415b55df27409426150b01786f9"),
		new("item", "renaissance_military_helmet_burmese_lacquered", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "48d657a8805d66e6d27398b182751e1dad46f3012aad9db81730a07a24be8dba"),
		new("item", "renaissance_military_helmet_uzbek_lamellar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c22ffd5ba4d92e17da997def00c0469955651a38d8fe61ffae1515592344a10"),
		new("item", "renaissance_military_mail_plate_shirt_ottoman", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "11c5e10f131acfa7c8ac4368c55c00afe6d91d91c22e367ef993426ce84173b3"),
		new("item", "renaissance_military_matchlock_heavy_musket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07bb8b104e154f7a75fc147dff7afbf6dc9f5b99c6e3f075c1246e3c0ae87cd5"),
	];
}
