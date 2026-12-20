// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch057() =>
	[
		new("item", "preindustrial_trade_weights_lockbox", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c61336904dbe755cd55c7f400c6cfd9cdb8270ee63eacdda68967ad3677f79fa"),
		new("item", "preindustrial_workshop_glass_glory_hole", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "987f9dbd22931fb96b57a956de1c3586c61b0f7b6beb24401f875692a6385c35"),
		new("item", "preindustrial_workshop_papermakers_vat", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6d363facd8014a609b047f0b584798863e198e06bf413f4d62f6794a579cab6"),
		new("item", "preindustrial_writing_fine_rag_paper_sheet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "419920bffacb1703146e72cfb2aaef03b446a22b99ef23a273711f1d9f37a34a"),
		new("item", "preindustrial_writing_ivory_stylus", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b440c7e576edc58929a5624b875d8e8018b66442ed9c0f9788ab8fd4a1947a7"),
		new("item", "preindustrial_writing_large_parchment_codex", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "57458c759ff48d51bd05ab0ee9503b3831b939d4341cac1a7bdddab0a5b5b3eb"),
		new("item", "preindustrial_writing_merchant_account_ledger", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9e37be86e4b3ef82a1a4f206a9128cbc7cade6606a2967ecbb7782ef4a98116"),
		new("item", "primary_production_azurite_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dddac4764864c414f823a0a89f7023dc03908c637e6dd5473c4a53200c012d2b"),
		new("item", "primary_production_brick_clamp", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9b547809c289d8470b8c36f9da482fc37387e37280ac61f231deedb303bb51a"),
		new("item", "primary_production_shovel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f3f36ee8a3ea613ad81dd398b57e5b78a4187eef07e67067f84fafc1399f50a"),
		new("item", "renaissance_africancourt_sleeveless_straighttunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7cdc290e1f6e3037384fb4f1d8a0917d56ec60d59c053ae1f0f430c652aad88"),
		new("item", "renaissance_africancourt_tall_wovencap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09b523c4873b39b0dc49f40bbf21e3cae5d8f6a93b734f3f292824cce003a5ad"),
		new("item", "renaissance_art_carving_chisel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8826722e8e37271662ee02d4dc19e1ed8bc438faffdf8e62e8501c93e6a0cfca"),
		new("item", "renaissance_art_plaster_cast", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2bd8adc559fdb40fa3d34013a08f6c3575d3b67c4d74c057f33ce923274efa9"),
		new("item", "renaissance_container_eal_liquid_small_drinking_cup_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e16674d93efd73d22f771d46856cfe6bf705cbacc9936ad2f4e727c79af58926"),
		new("item", "renaissance_container_eal_personal_portable_writing_box_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb5312a9e4546fd80c4123bf45401600cf5bbe0f939177dc72d0249bbe6e5af8"),
		new("item", "renaissance_container_ind_personal_back_pack_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b4a11b453d2d5b855a8a699f1ce268258ac42705fe55a8e4205a3f596464f3d"),
		new("item", "renaissance_container_mar_trade_large_trade_cask_09", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1cce9dbb38e5e10c8305a2c09962f7e88954b689b7bb923f3fc69b7979e8c330"),
		new("item", "renaissance_container_mea_personal_portable_writing_box_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5af956eb9c997502016efe7e816c0a97ec5b91bb09144c104d5914c5bf1312c2"),
		new("item", "renaissance_container_mes_personal_document_wallet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88c897a81a7b3be87e658aaafa26b56afd41d1a6630cb9938a86401174337d41"),
		new("item", "renaissance_container_msea_domestic_tea_herb_caddy_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f65f369936fb9f60e2488a69017b83dcf86fe8363c852bea6ed5caac61a0b317"),
		new("item", "renaissance_container_ott_personal_fitted_belt_case_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "49a2253b7100aabd472a036c5ab5c9fe51969b307ab6f94fffb4ace088aaa8fc"),
		new("item", "renaissance_container_ott_trade_large_transport_jar_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "893c4f2355089fe967ed974bf98a3adc3854a39f52a377e3350dd5fa9919959f"),
		new("item", "renaissance_container_pip_personal_shoulder_satchel_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "136a94a91a3e740230dc7c177fc2af39ed93e08846376cb9685c2747b9ac75c7"),
		new("item", "renaissance_container_rse_personal_sample_roll_case_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5defe3e155625800ae734dec671417eb04d096a4d6d19dd6c01a2ed07d35be61"),
		new("item", "renaissance_domestic_apothecary_perfumer_ointment_pot", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "47d17b94876321f4c625c78c19d4425e419f01f5ab2d9f3bdeec6555eeb5563b"),
		new("item", "renaissance_domestic_japanese_ryukyuan_tea_bowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5ed3cb47731a17fca1a9273966d6be9a3b82ce127705aa44e7aeec9fe3435db"),
		new("item", "renaissance_domestic_mesoamerican_market_cacao_cup", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03e5a86cc569b3768df0b9d4f2ac05c10f5c17dbe897af5d565855f082f473a2"),
		new("item", "renaissance_domestic_ottoman_bazaar_long_spouted_ewer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7be4cb7215228b8f2c87f5beca427ddc7a1b20a8b9e402d6fcf902d0013020e0"),
		new("item", "renaissance_domestic_south_asian_merchant_dining_tray", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c53ef0c21ee6a1cf2515f21eb7b03155a84a7eb7b1e11311581bbfd8a64e16d7"),
		new("item", "renaissance_domestic_tavern_inn_pewter_tankard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08ad7ae3c8ec207501b10778ad86fa0c8e67d782f32bc6a05329882336b6ec9f"),
		new("item", "renaissance_domestic_western_counting_house_pewter_plate", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "046319652f04a87ad7510e6f1e55432254ffdfa10df6f5af9f4119afa0feafa4"),
		new("item", "renaissance_door_and_screen_566", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e4d74f7d0053467d4e2421d666f506c8b259834e633eff921baf833cf7fe95e"),
		new("item", "renaissance_door_and_shutter_565", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1944895d017677160f7643fa750c07aacb00f102a71d657099999cb4e02c2928"),
		new("item", "renaissance_door_car_master_warded_lock_606", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00b3bb4450905935e5cec44d41d502bf26cdfb9d826f6ba2db726f380fd09ad7"),
		new("item", "renaissance_door_cef_strike_plate_139", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "32a2068c9d85ed06d7e76d11fb429c89dda2f7828f83adc239a80f1b752be328"),
		new("item", "renaissance_door_col_door_latch_665", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f4104e998b230b7b88334dc9f5d02d9b0b1992186baf6bec73eee48839bf01a"),
		new("item", "renaissance_door_common_courtyard_gate_08", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7d65f9d4c3ff28ec662a52edaee567c2e1da72ebb66d098f91c78dffb4551c0"),
		new("item", "renaissance_door_common_grille_53", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "951c79f0319761ae3a556daca2f5dba601926c84e6d8e345aa55d046175748e9"),
		new("item", "renaissance_door_common_hatch_27", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4fd4b9aad83e6cee7e70be8a846b72ce6f834b98fccf8c9da8af714693be6354"),
	];
}
