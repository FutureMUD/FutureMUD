// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch005() =>
	[
		new("component", "PreparedFood_Catalogue_renaissance_food_mughal_stuffed_sweet_flatbread", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "14aa72dbd79aff5d935329ce05a6536eb65f5c6d1fd199001448e84663dd861f"),
		new("component", "PreparedFood_Catalogue_renaissance_food_ottoman_baklava_palace_tray", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0ba12275962a3244670320a658e1fce9ffbcb524a5be484627df6250bb93040"),
		new("component", "PreparedFood_Catalogue_renaissance_food_safavid_fruit_leather_rollups", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6889059cffaac00a90af07f65d47aa3f0f3a1c93a001b0e86d3ac1954b2e7c7c"),
		new("component", "PreparedFood_Catalogue_renaissance_food_songhai_cavalry_meat_grain_cake", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c53adfe4fb4746e53749a1b2e6c3439248ce0d08c8564082a87b75a93d57318b"),
		new("craft", "Agriculture, forestry and fishing/make folding cotton basket for domestic husbandry [craft_industrialised_agriculture_forestry_fishing_0049_folding_basket]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0049_folding_basket"], ItemSeederOwnershipPolicy.StockAggregate, "ec02e8c77ae5b6cbd072fbf96a5cd2a38fa6cc8165e222c9adbab6b8c45013a8"),
		new("craft", "Agriculture, forestry and fishing/make heavy-duty oak hoe for domestic husbandry [craft_industrialised_agriculture_forestry_fishing_0032_heavy_duty_hoe]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0032_heavy_duty_hoe"], ItemSeederOwnershipPolicy.StockAggregate, "e54995c5fc0dc6fc62bfc31f8ec9f63bb91b9a945a8b04c653cd897ce7033d6c"),
		new("craft", "Armourcrafting/make bronze muscle cuirass pattern 2", "crafts", ["antiquity"], ["item:antiquity_roman_bronze_muscle_cuirass"], ItemSeederOwnershipPolicy.StockAggregate, "33ff6b2841613620d6e3f686569ab95edc116e35d6186eb347b8d5c166213266"),
		new("craft", "Armourcrafting/make bronze scale corselet", "crafts", ["antiquity"], ["item:antiquity_persian_bronze_scale_corselet"], ItemSeederOwnershipPolicy.StockAggregate, "17e9b899102ca966c82d93d2d2c8597716d9c75ab703a0d5d9486782b79081b5"),
		new("craft", "Armourcrafting/make iron lamellar greaves", "crafts", ["antiquity"], ["item:antiquity_persian_lamellar_greaves"], ItemSeederOwnershipPolicy.StockAggregate, "75feab88d9923ebb2205ade38f229610bd331583bc1e8aacd6aee015a09f6077"),
		new("craft", "Armourcrafting/make iron mail lorica", "crafts", ["antiquity"], ["item:antiquity_roman_lorica_hamata_mail_shirt"], ItemSeederOwnershipPolicy.StockAggregate, "90988336d463ec68cbe9db3eb060b89ebc6682c4437850a58d4bfa13c5cee904"),
		new("craft", "Armourcrafting/make large round aspis", "crafts", ["antiquity"], ["item:antiquity_shield_hellenic_aspis"], ItemSeederOwnershipPolicy.StockAggregate, "bd2ef02ba6ddf7ac98355b453cb9ca6aba2fa681123145ec9a036d6e9c75607f"),
		new("craft", "Armourcrafting/make open bronze war helmet", "crafts", ["antiquity"], ["item:antiquity_anatolian_ionian_bronze_helmet"], ItemSeederOwnershipPolicy.StockAggregate, "10cf27fd03903e76eb773ef7578220efeeba5ea167d7baa2d40f975724d994d2"),
		new("craft", "Armourcrafting/make round bossed war shield", "crafts", ["antiquity"], ["item:antiquity_shield_celtic_round_bossed_shield"], ItemSeederOwnershipPolicy.StockAggregate, "292093fbad1b195f511bdff0a6692514c5c3cedbb54c6840d5291438d57b7a07"),
		new("craft", "Armourcrafting/raise wrought iron helmet bowl stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "663352ca6a62be416d53b3291e1780d0c7d8fe842ebe0d4a5c199898690a89bb"),
		new("craft", "Basketry/make merchant contract bundle", "crafts", ["antiquity"], ["item:antiquity_merchant_contract_bundle"], ItemSeederOwnershipPolicy.StockAggregate, "d134be6ddd779f0d7667b67b5eddf5ca31bb5fe3579d657ee2798c7225bc8abf"),
		new("craft", "Blacksmithing/cast bronze vessel blank", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5fcfc94f5a085e0876e7f748c56221c09fc96710d3f90169470d5f38dfecf1f"),
		new("craft", "Blacksmithing/cast wrought iron vessel blank", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d59b9a230e9f81189380ad864c87746c4b28095e151627c963d6c57671b34a7b"),
		new("craft", "Blacksmithing/forge bronze door hardware stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9677e521b256cb0d3568f49366bc285efa99e14904db1c87cbe8c4d97e93a1b"),
		new("craft", "Blacksmithing/forge wrought iron door hardware stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce60ae08d813b3e5effe2e9e1a1accc29b5973265321db57547b6149910d3f1f"),
		new("craft", "Blacksmithing/make bronze animal headband", "crafts", ["antiquity"], ["item:jewellery_bronze_animal_headband"], ItemSeederOwnershipPolicy.StockAggregate, "f373e1752c2e17a3203cfa39470667f85398ec1caffa3ca252a3f26efea4a0c7"),
		new("craft", "Blacksmithing/make bronze drop-loop earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_drop_loop_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "14a661c955c2f9c8b8a7e97c4300ad09a50b75f776613e1ad423b8f38305a1eb"),
		new("craft", "Blacksmithing/make bronze leather edge beveller", "crafts", ["antiquity"], ["item:antiquity_bronze_edge_beveller"], ItemSeederOwnershipPolicy.StockAggregate, "f8d18551d41c22d6056d5197c3097fd26221eb17ce751c813e1ad98f80ef4b56"),
		new("craft", "Blacksmithing/make bronze loop earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_loop_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "bc1765d284b3035dd220436d25e067ac6ef03d3275d1d685d476ae3cc5929f47"),
		new("craft", "Blacksmithing/make bronze oracular tripod", "crafts", ["antiquity"], ["item:antiquity_oracular_tripod"], ItemSeederOwnershipPolicy.StockAggregate, "7c227cb4359c5b96fcfaf10c407c9b0d1a0de6cc1f611c69f9d106925ebd224d"),
		new("craft", "Blacksmithing/make bronze portable gnomon", "crafts", ["antiquity"], ["item:antiquity_bronze_portable_gnomon"], ItemSeederOwnershipPolicy.StockAggregate, "22adf1c81af81af9a5a4bfe3dccf99ec23f572d3835644478fccf7de338658b9"),
		new("craft", "Blacksmithing/make bronze sistrum", "crafts", ["antiquity"], ["item:antiquity_sistrum"], ItemSeederOwnershipPolicy.StockAggregate, "2c4d53998e48b957d1d1cc3ea0bb8590cda4067941710732343c04426faed07e"),
		new("craft", "Blacksmithing/make bronze tapered anklets", "crafts", ["antiquity"], ["item:jewellery_bronze_tapered_anklets"], ItemSeederOwnershipPolicy.StockAggregate, "1922f872000509c970e020c7a671287272e4c3764d1842907c3a10ec8094f62c"),
		new("craft", "Blacksmithing/make bronze winged fibula", "crafts", ["antiquity"], ["item:jewellery_bronze_winged_fibula"], ItemSeederOwnershipPolicy.StockAggregate, "f50d059573b804aab8d3760d3b1957357bb471b1d8886170ebe7ee6c73d48530"),
		new("craft", "Blacksmithing/make bronze wire ring", "crafts", ["antiquity"], ["item:jewellery_bronze_wire_ring"], ItemSeederOwnershipPolicy.StockAggregate, "71cdcf0fa2f05c16da0c50aa51b53424cdb4908a7bbed05cced4ebde358f38b2"),
		new("craft", "Blacksmithing/make bronze workshop chisel", "crafts", ["antiquity"], ["item:antiquity_bronze_workshop_chisel"], ItemSeederOwnershipPolicy.StockAggregate, "e686421b0ac4b0961a5d8014ad717969b161ce74c107c744c04ea41933c8d858"),
		new("craft", "Blacksmithing/make bronze-clad civic door", "crafts", ["antiquity"], ["item:antiquity_bronze_clad_civic_door"], ItemSeederOwnershipPolicy.StockAggregate, "243aee76ede876f33082f668740a4c216dfb69d6bd395d7693493e894327c1a5"),
		new("craft", "Bonecarving/make bone hair pin", "crafts", ["antiquity"], ["item:jewellery_bone_hair_pin"], ItemSeederOwnershipPolicy.StockAggregate, "1806cb4f49813a02267a0283600a83f8fa04355d0e31e0c96450ed9332080ebf"),
		new("craft", "Bookbinding/bind small parchment codex", "crafts", ["antiquity"], ["item:antiquity_parchment_codex"], ItemSeederOwnershipPolicy.StockAggregate, "4dc07c82cb8d15259564616e926d861d28c3d99ac3f4033dd3ed1bb641de11d9"),
		new("craft", "Carpentry and joinery/build arched-top heavy-framed oak bookcase", "crafts", ["renaissance"], ["item:renaissance_furniture_col_bookcase_01"], ItemSeederOwnershipPolicy.StockAggregate, "d6f6354796c79fffaccbd3320c0ef5442a87301f4839319336de12c17c53e739"),
		new("craft", "Carpentry and joinery/build bird cedar lockable door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_stp_lockable_door_395"], ItemSeederOwnershipPolicy.StockAggregate, "1448a5f762432eb1c396bd685409657f376d3cda5ad26c679fa441805a7faee2"),
		new("craft", "Carpentry and joinery/build bird oak courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_jpn_courtyard_gate_288"], ItemSeederOwnershipPolicy.StockAggregate, "89b8bd71704a9153cc4cf76ec255896e093604f1ab110f86c1126ec4d5be8934"),
		new("craft", "Carpentry and joinery/build bird pine braced door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_qing_braced_door_287"], ItemSeederOwnershipPolicy.StockAggregate, "8f54c0a4fcd40e0bc8999f2975d6cea1a51f0bcbe03cdc75309fc63578484c9f"),
		new("craft", "Carpentry and joinery/build braced Andean ceramic-jar stand", "crafts", ["renaissance"], ["item:renaissance_furniture_andean_storehouse_jar_stand"], ItemSeederOwnershipPolicy.StockAggregate, "e31a7bd397b0b5602c0ab8b0af300cb1c3f8d4089f9c18b05cbb1359c43144c3"),
		new("craft", "Carpentry and joinery/build braided cedar courtyard gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_sai_courtyard_gate_456"], ItemSeederOwnershipPolicy.StockAggregate, "a1b1cc3a052a927db0a4881b0aa2501d6891ed70990ae7a6a0e56dcd88b5f84f"),
		new("craft", "Carpentry and joinery/build braided cedar door leaf pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_aca_panel_door_421"], ItemSeederOwnershipPolicy.StockAggregate, "ae026552c2b461e7f70b4de5b3c12f9d9268375c8668440ec868025d781a27c0"),
	];
}
