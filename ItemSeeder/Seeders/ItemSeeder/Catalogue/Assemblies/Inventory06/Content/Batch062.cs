// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch062() =>
	[
		new("item", "renaissance_medical_hospital_screen", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d1574618bc63e0a6d668eaca725869c16220213a667e4313ebbdf8943ea4870"),
		new("item", "renaissance_medical_leech_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb2bef3415c2dc5bfe7c9febf25e9b9d007da7dc8f85e61affec44a168f7a88e"),
		new("item", "renaissance_medical_peg_leg", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6fbf4a3c5fd268fc24cd3082722aac2b4ba82c16ceecdc245fe321ddd21be50"),
		new("item", "renaissance_medical_travelling_medicine_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b22531ab7edb880d5e1cb151838260303df2217f884ab02cfb55dda1dacb42b"),
		new("item", "renaissance_military_bazubands_ottoman", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "058b32f2cf72c36c231768d3da816dbe3f925c02d632f0c5f161bad9122674df"),
		new("item", "renaissance_military_cuirass_andean_rawhide", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bb8efc191a1391777a5d00b9367a6379abb98a527518da638c1dedb1536973c"),
		new("item", "renaissance_military_ichcahuipilli_mesoamerican", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "16c58710464bb7f2dc5bd29950f9f90e692ecfc8b25f1a1999e0c2fddc2d46ae"),
		new("item", "renaissance_military_joseon_helmet_brimmed", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7df9b6cf07acf12b190d198b824db32734b7a6628f323d5e723486f4774cca1"),
		new("item", "renaissance_military_matchlock_caliver", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb4841382220b17a8d4d28ec5a9ccd7c45d196028bd99740557de4dca665c658"),
		new("item", "renaissance_military_ming_brigandine_panelled", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c28d452680ca9a7e5ecf8f86c8d90c4402e6dc66f86b4b05d4dafa2d6edb37b"),
		new("item", "renaissance_military_ming_leg_guards", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "69c4086ab31bd607a9cd44d3b891dfd38a124a74e3bca1af1f6d07a6ab54c5e9"),
		new("item", "renaissance_military_paper_cartridge_055", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ecc3a6a9c9c3f6286961eb0dd8500dce4617a848d743cca8059d8b24061bb02"),
		new("item", "renaissance_ming_gauze_officialhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "17810bf47b318cdd297ee2c06847e513531b40d679e4ad9ed60db17fb729c429"),
		new("item", "renaissance_ming_short_sidefastened_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6573b7a9ae83dfebf9e6f46ec3e5ce55a98329dd7b7ed756dffde30f485d4d82"),
		new("item", "renaissance_ming_wide_drawstring_trousers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d28319d971b8d0a40da39ad2b1de894651baee480c94597ebc4aedc8d80843e"),
		new("item", "renaissance_ottoman_loose_kaftan", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88f76ea2eb5c8b1c4dfaa1bc7cde46b7ef2770476179c9742c5f458e7aefd5fe"),
		new("item", "renaissance_persianate_furedge_domedcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed03ede8c657b1228470bf1838405097b19ea9f91b42fa8e01f70a35f5f5aba1"),
		new("item", "renaissance_persianate_sleeveless_longvest", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1107d6111cecb8ec8a1998ac36d459b8ba7b0f889b7dc4bee1b93cfa6bfeac6c"),
		new("item", "renaissance_personal_japanese_ryukyuan_tiered_medicine_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eaf31cd5c184ccd200772865b916f2381e1004703c8a85a45da50c7fbc166a4b"),
		new("item", "renaissance_personal_ottoman_bazaar_urban_waterskin", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88934ed821f89991679ace93bbef8b681ca23e30cd53238a2b7ffabb0126cb4d"),
		new("item", "renaissance_personal_southeast_asian_port_betel_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ffacf4b5955443bc1608ea7ce4d1fadf312f8cf45ea8478be51b43d42e9f535"),
		new("item", "renaissance_repair_fine_scientific_instrument_repair_kit", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3c3ba1ba33de2635955fdb62d987683295cd804fb421f940e709597d453c06c"),
		new("item", "renaissance_ryukyu_formal_courtcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9099a4ce20354e5dc0aff2a1b96d6dc70e147dc5172c39e962899a04579be42b"),
		new("item", "renaissance_seasia_embroidered_silk_courtshoes", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "13a0817c6edbe80e9dcaea96d78afdf9eaf9f49a16c74000acd168785703f723"),
		new("item", "renaissance_shared_clothing_half_mask", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7bc622fd4c3d532d8351226ebce8f3f051ee28e72d833803b7fb6d2122b2882"),
		new("item", "renaissance_shared_clothing_rectangular_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2766cdcfd03e6a073a36af5ab2f596903890b4d8a60f3df0cfbf19f2b671c494"),
		new("item", "renaissance_shared_clothing_travelling_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3449c7d07bbf30b612891fc6bd1af9abc699f1e67f2b0a37bc75efcf11e53d7"),
		new("item", "renaissance_trade_atlantic_contact_shell_bead_trade_coffer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1ad8b40d84b9483ca1cbed383ce3e77435e13bba5ad73ac87f0f4cbe5f4ba75"),
		new("item", "renaissance_trade_civic_guild_seal_register_coffer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03e2e19c85c398e9d647cf2c0af98ffa760302e6cc4d455eb412aca68c0fe648"),
		new("item", "renaissance_trade_east_asian_literati_seal_chop_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03bfb43808468fa0a8b96d625e7245960eda0135f0072085b7d0bd751d7a235c"),
		new("item", "renaissance_trade_west_african_court_coastal_document_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2fed77e288382de60fbf4c860f29da4c32b7b74ae3339abc5fb061b7e3356b47"),
		new("item", "renaissance_western_furred_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e11142a3275ff304e3b153d590fadc79cca865cb43fcba15ebfbef763c4bc21"),
		new("item", "renaissance_western_gathered_linen_shirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "05e8b91ec6f54ffa1603da0a2bbfebc817d998e7891ad0dfe06c903a76c07692"),
		new("item", "renaissance_western_padded_doublet", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d2ef53ee0b2cc8168204caee74ea1b258b3184631f27e09da6a4a2621e1b9ec"),
		new("item", "renaissance_western_partlet", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "604d9958c0c03ddbaa7f1b174c9644f1ac8ae010ed2328e20cf925346113fa24"),
		new("item", "renaissance_western_spanish_farthingale", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb8610385f888120bfedaadee92f64427b1dedd5fdaf63c683217f2d50bf5b84"),
		new("item", "renaissance_western_trunk_hose", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fbbc7051d0a570148f4457cb90135667982c7553200cb62e0f3bcac759c9f11"),
		new("item", "renaissance_writing_port_customs_register", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bed1414ec7548bf9da2ff467dc97f6e37014763ced659d6530f145da30dd7c92"),
		new("knowledge", "Ancient Hide and Leatherworking", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ce16dff9fc8405f7b9d1d1727cc9e5364549abb158ff2d3350269320dccd8cf"),
		new("knowledge", "Ancient Prosthetics and Mobility Aids", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f89abcc5a5774fd9f75e1f1bb7d84d5e71b5a29e3684bffb5339844612861b3e"),
	];
}
