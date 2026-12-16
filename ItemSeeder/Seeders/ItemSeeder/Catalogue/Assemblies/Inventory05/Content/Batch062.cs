// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch062() =>
	[
		new("item", "renaissance_jewellery_sai_belt_ornament_496", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "05ced86c4218a3377995c9b4495963dff71e402d027c0d7c6c58bf69ee3dc3ff"),
		new("item", "renaissance_jewellery_sas_devotional_medal_262", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "79464aec10d0f0f2b9fb0948c7827a448996ce46523881f17bda5ead5cee9013"),
		new("item", "renaissance_jewellery_sas_portable_panel_269", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b09de0c6524fec3bf08de28a15a4f56267da4b7ba5fd7c6f08ad09c2e1ac9d6"),
		new("item", "renaissance_jewellery_sem_processional_ornament_390", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7cabdebedba4061b1a6754bd826a1f500913fd9e370aaa23a151bc01dd38bf84"),
		new("item", "renaissance_jewellery_stp_scripture_box_446", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6a6d6d9e86c00e205499550799de1078adf74f8ed14967a09cb99dfac370d89"),
		new("item", "renaissance_jewellery_wer_devotional_badge_23", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00ac5be463261693eed3706f5030322bf4b56eb2939a39f9d382cfaad0bdf3ce"),
		new("item", "renaissance_joseon_long_crossfront_underrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a521e64e74057d7ef4acddba33b867e4f814bf92da939159595031b6131bf23"),
		new("item", "renaissance_maritime_loose_decktrousers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc2b53b724947842e5d131d7a25aadb06ad199c6e66ac364752126346f857c44"),
		new("item", "renaissance_medical_apothecary_mortar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "592b8543b689b650d708c35f9533dcdd7da926d0fc42419dbc10cd16af205037"),
		new("item", "renaissance_medical_arm_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbcff7b97308867e3d51a9b16a3b9a712afda326f518ffa8999d10d778922884"),
		new("item", "renaissance_medical_sympathetic_powder_vial", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "543e1c1faae6332befafe39361bb82b4bf739695e114891f53c0bd7e9f0b1e12"),
		new("item", "renaissance_mesoamerican_painted_barkclothcape", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e60310ad48f475aa67cf1eae00a1a63a1fb21236fdf25a26db10dc1b3129900"),
		new("item", "renaissance_military_artillery_case_shot_three_pound", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea3e6fad18489db886f280523a0c6dc6a8c6e92eefdb05a5a64648e26d0f789d"),
		new("item", "renaissance_military_barding_caparison_brigandine", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a8a8612c767d275a8e1c48538274416ce6b9ebc6dfaeb3f987ee18ddd0dcf56"),
		new("item", "renaissance_military_breastplate_milanese", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8774ebb30e36673d3a66898bfb33e0ae880207124b3d350d32e591bc67f721d"),
		new("item", "renaissance_military_caparison_japanese", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c9a8e5e34e2e770a1e5d34fd13567e48497ef7c75b39a45fd6fb788da87ea16"),
		new("item", "renaissance_military_cuisses_articulated", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc3ab480470003bcf819fa1e4a5065c19cb10769158400ee23da15f362954897"),
		new("item", "renaissance_military_gorget_two_piece", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "91f9513c95c2963f6ad04f96e7649633da6d60de96d4072373a143dbfa74fae9"),
		new("item", "renaissance_military_hussar_chanfron", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc9acef278c4cf413f3933c19ae5301dd0944be891a1071d1bc242c5be9f4170"),
		new("item", "renaissance_military_kris_wavy_blade", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc606262fc5bd2ac4c0477fae8a6b217ada4964810280ed9a93b979c1c5fa29d"),
		new("item", "renaissance_military_mail_shirt_ethiopian", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b01c8a5135038e145114739fd1f7e7bcc4abbb1bdc4f60d352132e1a6bb38542"),
		new("item", "renaissance_military_matchlock_pistol", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b52b96646bc288171cc95ff76d20ee75d79263e2ef3f2885ed750124bb090fdc"),
		new("item", "renaissance_military_targe_bossed", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "61cc3be200eb3985bf29bc1b5c010b15dda6cc78c41810725be60ab2d1888d31"),
		new("item", "renaissance_ming_roundcollar_longrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81666ef4676314eb9ef0f3cc967c5c23b74fff5af326f816d9d368db3b6a51e9"),
		new("item", "renaissance_northamerican_hide_breechcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "711c25480a050a6964241a09bd159a2fd56c0b2a7d5477723cc63d9173dadc9d"),
		new("item", "renaissance_ottoman_long_entari_robe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a03baf100ef209d759c15f2cca813220cde56616f13e915a09b4030081fbb56a"),
		new("item", "renaissance_persianate_wide_pleated_trousers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6184605258ef3380a3d9c53dcc419f1a26c030a84abce4696451960d34cd8d04"),
		new("item", "renaissance_personal_ottoman_bazaar_document_satchel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "94f19e7316911e50b417deae1112f1dd6822f2f602d6b3bad7031f1df69b861f"),
		new("item", "renaissance_personal_tavern_inn_score_wallet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3eb66def6b7937332d8eaaf85fff4a9a626684c8b1de338ca26bbcdfcac401f"),
		new("item", "renaissance_redsea_narrow_cotton_tunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac91a64733d00ce3e5dc5e7690175cb64e2447247af280ca17d0ad70a05501da"),
		new("item", "renaissance_repair_medical_instrument_repair_kit", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5b398b8acfc25bd3473c00fea72248effa4b4cdc57d884827a9f755fd7854df"),
		new("item", "renaissance_sahel_leather_ridingcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "49412d16b7a322f36e63d4e39c746e27697b1c49841e452c4a16cd55bb83c069"),
		new("item", "renaissance_science_sector_rule", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a347cdbf8af35634a84b42dee8a2b4c4b9a1203af9fb0d6b279a5b1ff3ff860d"),
		new("item", "renaissance_shared_clothing_chincord_ridinghat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44b40539af28e4cda89db502f790b907e933226fa33e38a90962304e4bb24f39"),
		new("item", "renaissance_shared_clothing_footed_stockings", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "281338d0887e77cdf7973b95f0c5d93f6b92692cd9af7392a34ecdd470e700c0"),
		new("item", "renaissance_shared_clothing_latchet_walkingshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c013ef29408fd80f107c2a7da27a959bbbb5d3ead9897c760d837d1d36cbc82"),
		new("item", "renaissance_shared_clothing_long_undershirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "833a38ba7b76cd9fe2e7768e9531a5c7be448a49b14a02fd27c5584661f921c6"),
		new("item", "renaissance_shared_clothing_soft_brimless_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b79f197c00f727c5ca3aee5867958a9189045cb8927dac713357464f789901b"),
		new("item", "renaissance_shared_clothing_straight_underrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3bfd3400557683205f724dab5622c9a58dacb3bdf452f169f362861e218d59f7"),
		new("item", "renaissance_southasian_chintied_ridingturban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "32f1423bbfed37c250e21dbde54125d33788627e740935f191db06c9036c64aa"),
	];
}
