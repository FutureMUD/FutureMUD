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
		new("craft", "Agriculture, forestry and fishing/make folding cotton basket for domestic husbandry [craft_industrialised_agriculture_forestry_fishing_0049_folding_basket]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0049_folding_basket"], ItemSeederOwnershipPolicy.StockAggregate, "8161efa53411363548a5db0000930d32b7f6357839168361ab3b299cf18bb1c3"),
		new("craft", "Agriculture, forestry and fishing/make heavy-duty oak hoe for domestic husbandry [craft_industrialised_agriculture_forestry_fishing_0032_heavy_duty_hoe]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0032_heavy_duty_hoe"], ItemSeederOwnershipPolicy.StockAggregate, "e924eb04d597b1f1129d1adce4e49a0ae273896d75541b2fa4e63f4bd0abd005"),
		new("craft", "Armourcrafting/make bronze muscle cuirass pattern 2", "crafts", ["antiquity"], ["item:antiquity_roman_bronze_muscle_cuirass"], ItemSeederOwnershipPolicy.StockAggregate, "15675613f08a5bda45914b61cc28acab5504375c831ae84357ec155310bdf7b1"),
		new("craft", "Armourcrafting/make bronze scale corselet", "crafts", ["antiquity"], ["item:antiquity_persian_bronze_scale_corselet"], ItemSeederOwnershipPolicy.StockAggregate, "d42f98f8623cdcb28c303c88cb3a15c24738e64607cef089ef9dcf8ad6012ee7"),
		new("craft", "Armourcrafting/make iron lamellar greaves", "crafts", ["antiquity"], ["item:antiquity_persian_lamellar_greaves"], ItemSeederOwnershipPolicy.StockAggregate, "773669a0eaac0ffb7fd6833c3dc3f36ca13ca64973a1e0e88e6fbe3dbd3aeecf"),
		new("craft", "Armourcrafting/make iron mail lorica", "crafts", ["antiquity"], ["item:antiquity_roman_lorica_hamata_mail_shirt"], ItemSeederOwnershipPolicy.StockAggregate, "200e4669adb684ee9c41ada77f2feb176df08e7bc3493e0da4ed158e9ff03bdb"),
		new("craft", "Armourcrafting/make large round aspis", "crafts", ["antiquity"], ["item:antiquity_shield_hellenic_aspis"], ItemSeederOwnershipPolicy.StockAggregate, "d0e2fc409a75d41bf8b2a0e6e3a182b9e4177cd99c266235dac5c68899e1a850"),
		new("craft", "Armourcrafting/make open bronze war helmet", "crafts", ["antiquity"], ["item:antiquity_anatolian_ionian_bronze_helmet"], ItemSeederOwnershipPolicy.StockAggregate, "a148e8176fc6db2a11b82286449dbcae1777d350f129d44bac7e620d273c2c68"),
		new("craft", "Armourcrafting/make round bossed war shield", "crafts", ["antiquity"], ["item:antiquity_shield_celtic_round_bossed_shield"], ItemSeederOwnershipPolicy.StockAggregate, "b3a77e2172f74b5fac1dc179f021c440eec1dfd4bf84aca599ddee12c5c60eba"),
		new("craft", "Armourcrafting/raise wrought iron helmet bowl stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "399568eb88a1ca28774f1583618a62d10eb0e65f1b69b5518752ff4b78fb35f2"),
		new("craft", "Basketry/make merchant contract bundle", "crafts", ["antiquity"], ["item:antiquity_merchant_contract_bundle"], ItemSeederOwnershipPolicy.StockAggregate, "883fe8854baccadbc3929de3e810ac347c6963e2fd0cae49022d5ca4d0ce3852"),
		new("craft", "Blacksmithing/cast bronze vessel blank", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "569bc2e3d6ce24a3b8bf9d14a35cf74a92c9852d1a174a70a17155e606ed42d8"),
		new("craft", "Blacksmithing/cast wrought iron vessel blank", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7b7dd680978579396cff746cb9b82999ae8597a0dc8826e76b6c9099ec89938"),
		new("craft", "Blacksmithing/forge bronze door hardware stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2e7fe876200d2773ce203ec9d04dfcf143cbf302f5ed3b7a5d6078e38a576cd"),
		new("craft", "Blacksmithing/forge wrought iron door hardware stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e82c41db73e7cd888b5fee5e960fd397f4743e45f1f1b81b34bbcaaa32bd3bc"),
		new("craft", "Blacksmithing/make bronze animal headband", "crafts", ["antiquity"], ["item:jewellery_bronze_animal_headband"], ItemSeederOwnershipPolicy.StockAggregate, "59cd28704313cb62aaab583cf026fef3adb10f8a21e6bd27126335926a2c22e5"),
		new("craft", "Blacksmithing/make bronze drop-loop earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_drop_loop_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "b873f87853b3e55532415c4ff93eefe5bca2c7a6465d824251d1df6b7ecc9ff6"),
		new("craft", "Blacksmithing/make bronze leather edge beveller", "crafts", ["antiquity"], ["item:antiquity_bronze_edge_beveller"], ItemSeederOwnershipPolicy.StockAggregate, "fc53fbdc399573757f2422727ac47dceb4c8dec754ad7a78e8a8174c8dc37643"),
		new("craft", "Blacksmithing/make bronze loop earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_loop_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "79b01fb1abfd1a24ccab8de65e60e052d0c6f07e802a2c9bc899b62933d74da1"),
		new("craft", "Blacksmithing/make bronze oracular tripod", "crafts", ["antiquity"], ["item:antiquity_oracular_tripod"], ItemSeederOwnershipPolicy.StockAggregate, "1d9a96dd563a1b665900c1a559c3990a769a63503b81256a259ae47144bd99ed"),
		new("craft", "Blacksmithing/make bronze portable gnomon", "crafts", ["antiquity"], ["item:antiquity_bronze_portable_gnomon"], ItemSeederOwnershipPolicy.StockAggregate, "d768de7bece526c7c613418d0eee6caba2ff4f3cd4471c945fa15878eda7e1ff"),
		new("craft", "Blacksmithing/make bronze sistrum", "crafts", ["antiquity"], ["item:antiquity_sistrum"], ItemSeederOwnershipPolicy.StockAggregate, "e16595427a0328b2c2eb06540428438bf45c7744abb6056b09e854e036858059"),
		new("craft", "Blacksmithing/make bronze tapered anklets", "crafts", ["antiquity"], ["item:jewellery_bronze_tapered_anklets"], ItemSeederOwnershipPolicy.StockAggregate, "22bfa3e7018c5d4f4a65b3f4781aac2c71882af7e682810222008ea2664fe54d"),
		new("craft", "Blacksmithing/make bronze winged fibula", "crafts", ["antiquity"], ["item:jewellery_bronze_winged_fibula"], ItemSeederOwnershipPolicy.StockAggregate, "1cf26a3a7ba51115d8fd22aa84f2a0fcd564363f04903e76cf88f2299a8e4fec"),
		new("craft", "Blacksmithing/make bronze wire ring", "crafts", ["antiquity"], ["item:jewellery_bronze_wire_ring"], ItemSeederOwnershipPolicy.StockAggregate, "34472b5961c9bf873e8993a935d4d000ba3ba02161d3d3894a2615e3f22537eb"),
		new("craft", "Blacksmithing/make bronze workshop chisel", "crafts", ["antiquity"], ["item:antiquity_bronze_workshop_chisel"], ItemSeederOwnershipPolicy.StockAggregate, "92ece026f6bf8d2d424a4282a5a0011770ac4efb947c3f07a9943151408e1816"),
		new("craft", "Blacksmithing/make bronze-clad civic door", "crafts", ["antiquity"], ["item:antiquity_bronze_clad_civic_door"], ItemSeederOwnershipPolicy.StockAggregate, "ca498852beb84dab4f4121c681aeb30036ebc7fff7b2b97892dd14eb8f67f30f"),
		new("craft", "Bonecarving/make bone hair pin", "crafts", ["antiquity"], ["item:jewellery_bone_hair_pin"], ItemSeederOwnershipPolicy.StockAggregate, "58ba78fd098d4d0d91306fa8a1680b5c6e3eb25dd265dbeb413b9db7d67d0e6a"),
		new("craft", "Bookbinding/bind small parchment codex", "crafts", ["antiquity"], ["item:antiquity_parchment_codex"], ItemSeederOwnershipPolicy.StockAggregate, "f0ac6dffdf2d678c2e4589c55f7451f24d0719952f744ac8ebfdeba114e813ba"),
		new("craft", "Carpentry and joinery/build arched-top heavy-framed oak bookcase", "crafts", ["renaissance"], ["item:renaissance_furniture_col_bookcase_01"], ItemSeederOwnershipPolicy.StockAggregate, "f5bcee166f9cec6ac583b8aeddc7dc6712c786980f8f6037ab278288e9c84e89"),
		new("craft", "Carpentry and joinery/build bird cedar lockable door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_stp_lockable_door_395"], ItemSeederOwnershipPolicy.StockAggregate, "6105eab565e32527d0976a151f9a1215a87f51d93cec0273fc8756f4668af96f"),
		new("craft", "Carpentry and joinery/build bird oak courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_jpn_courtyard_gate_288"], ItemSeederOwnershipPolicy.StockAggregate, "58e1fc6fc917b53f9fc98bf01ba828fc80ee0b1eb880e6ba2f4b921de1e87b33"),
		new("craft", "Carpentry and joinery/build bird pine braced door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_qing_braced_door_287"], ItemSeederOwnershipPolicy.StockAggregate, "fc1ff26583651ac810b288fbae936ad1e2199cc9ab72cc206b62c05a80aa1c07"),
		new("craft", "Carpentry and joinery/build braced Andean ceramic-jar stand", "crafts", ["renaissance"], ["item:renaissance_furniture_andean_storehouse_jar_stand"], ItemSeederOwnershipPolicy.StockAggregate, "53cd0234b7fd0a4775816c930e6bbd70a7feb2a1e2f7ce56e4164e00c60e69ff"),
		new("craft", "Carpentry and joinery/build braided cedar courtyard gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_sai_courtyard_gate_456"], ItemSeederOwnershipPolicy.StockAggregate, "660db1035d1ef17458d3e6b028312fa337ae3788483abd00dd4ad45f067999ef"),
		new("craft", "Carpentry and joinery/build braided cedar door leaf pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_aca_panel_door_421"], ItemSeederOwnershipPolicy.StockAggregate, "d9943a044d27d45153bf17b6c323aa9c87ea64f68451d7756bf5344c4a34af53"),
	];
}
