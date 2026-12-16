// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_trade_scribe_document_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8b22c93098789b018f2f384f731495d0f39528ce70425fadf229bc6a625b1a5"),
		new("item", "medieval_water_bronze_laver_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2a4eeb3b628286bd67779e7716d89c34eafd993d54fc15cdd952b270d58ddbd"),
		new("item", "medieval_water_bucket_filling_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd987d8afcc69c4b6093115704ef5d38cf182ff7d9d63b4820154d5d96e6611f"),
		new("item", "medieval_water_large_laundry_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "605e0adde3e81da781407b0afe899a08f32787a6aaed2a4132657ec1f1fb3697"),
		new("item", "medieval_water_steppe_river_draw_frame", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a816d09aca9ed7661f021a093fdd61996331ef30a99104b11ec141d3973ade3d"),
		new("item", "medieval_water_stone_washing_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee89d5e99c0c5458d48fd56cf119d5d7d953996bb57b2c13389c6d635aa17863"),
		new("item", "medieval_wool_trews", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "775ccb2c38146f8337a38b1fde33541e4967139de8da0f6066b3a1b14dd830c3"),
		new("item", "medieval_wool_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea2c5e3bcb527ce2c1301cda0e8b05e0bd56b78cda70c7048fc34fa15f5e0d8d"),
		new("item", "medieval_work_wool_cotte", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "600c669f5e2eb1d79e51852e1381653275c61200cdb07aaef97cabd6f850e41e"),
		new("item", "medieval_workshop_papermakers_vat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7557bac9d82d3027885daad97c4b4d79daff9467c699eae7a0ab824edf735295"),
		new("item", "medieval_workshop_pole_lathe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "74d0c4ea69a02043bf87ced497aee210e75d01c7fb3fbca962023169def81371"),
		new("item", "medieval_writing_birch_bark_account_strip", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2b51191d88bb97b34bc338c35248ac61e6ed96d9cdae604de957284a2cce2d1"),
		new("item", "medieval_writing_bronze_travel_inkwell", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f30c6c994d7684e4269873388923c2e1967a2789efe1433136be205506e48d5e"),
		new("item", "medieval_writing_courier_document_satchel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0905899a2e6a7468bc1ad8a12c467a2f8812906963af629353c5a97996fab284"),
		new("item", "medieval_writing_deed_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "02879b7689a38714584bd5e741683902010c09a6e444b97a74ceef20ee022018"),
		new("item", "medieval_writing_east_asian_account_book", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "894e4d95c9c6b96ddf495cbd978dbecce4465835fb4113a982710688e2c8bbda"),
		new("item", "medieval_writing_fine_east_asian_paper_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8e6c8983d8cda69a7d493d0b1d05d254881f2043d3f298896914ac3beefea3e"),
		new("item", "medieval_writing_fine_rag_paper_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "87dd81967d4f3015d8317fd7c2d2d86c34ee329d2cceb895192c478a6423d32a"),
		new("item", "medieval_writing_gilding_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3c8247f8ca26e553b120e52840c43b7b82fa188054e73d1d84aa80972257f06"),
		new("item", "medieval_writing_gold_leaf_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aea350e40bfd87219c6abc19a9e5dd4a758c940594cd23e321c22263bc192378"),
		new("item", "medieval_writing_inked_palm_leaf_strip", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "97ce3b896d0755248ee3c223fc693cb4a6b40b2a311795664289557ad0b2a8fe"),
		new("item", "medieval_writing_ivory_handled_seal_stamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0193dca359ce8729a9130dcb9c6a1ab8c2b37c4eb749382e982b0f55a1ce388"),
		new("item", "medieval_writing_ivory_stylus", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "445eed53637239160afe1eadec86112640e5ecb4053fe21038e500453b63e3bc"),
		new("item", "medieval_writing_lay_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee93df621bceede0dcd7c22cada19474482c808ac8c665326f948c5624e51ad4"),
		new("item", "medieval_writing_linen_document_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "74460dcfb687d3bda11e2502dbfb4998afc84db3c9c631b7dad209f2a8e1a88c"),
		new("item", "medieval_writing_paper_devotional_codex", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a74b06c27962c2b9bf7b9a105b5c3c13f850460b96b6ce71c3de284707d6b76"),
		new("item", "medieval_writing_parchment_lacing_cord", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8899683766fdd98729d0b52509a720e1e6db3c54c947cb65d8e70e20e190d4cf"),
		new("item", "medieval_writing_parchment_pumice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecbd0ee596733df3b11df8a965d974dc2c84b12a882523fb424273097c93533e"),
		new("item", "medieval_writing_parchment_scraping_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4141d4bf12bf38f669a683ba5163bfda91e5f9fab023e50b2af29f1fa9a96280"),
		new("item", "medieval_writing_print_drying_line", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ba14b4da50180729e970d285dd3a9ecc35c51ef3e9eabc8ed66d4b77c1529ac"),
		new("item", "medieval_writing_registration_pins", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ca2635b4496c8db7aed9702c8aa743c1725f96e912cd90220df6f4ed7f921cc"),
		new("item", "medieval_writing_scholarly_palm_leaf_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5158717663a421746cdc7cbfb47a6b7a00e249e805cceadfffe6dc9c3d58cca"),
		new("item", "medieval_writing_wooden_writing_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "681c27e853e373f8a3548f67fb1b64c4d3425e1636716d910e623016d0c8ce42"),
		new("item", "preindustrial_door_door_latch_81", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc35ae56420ced3b8b4ce25c7eee8f12b73f7288450e3ff680b9c306ed4a4d5c"),
		new("item", "preindustrial_door_escutcheon_90", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3211fcb3e84a486180f918ab8345055f0063d50397c132f8575cfb3867c819f"),
		new("item", "preindustrial_door_hinge_pair_88", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6381a16dc9c1b3babb09211fed34f29e3946d4f09e0458205b5174bbc4c177f"),
		new("item", "preindustrial_door_hook_latch_86", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d72492b4306dac2d26198864f6cdb58da23e2d5e73880288d0dbb722e42873fa"),
		new("item", "preindustrial_door_keyring_74", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb73c0313b67c4b7aff1f6ddfa0e15d45530339130902c5a5b00efb0c7afee72"),
		new("item", "preindustrial_door_lockable_shop_door", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9edd5344bf3c61edb2613224f04688324af3fee6d5167240bba7676f56008ddb"),
		new("item", "preindustrial_door_panel_door_43", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a92020fb90ad47f445c68c46f1452fdde8e02931433daf26d4d8653e04a5539a"),
	];
}
