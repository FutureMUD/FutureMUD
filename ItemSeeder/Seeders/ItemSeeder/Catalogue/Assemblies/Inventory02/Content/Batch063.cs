// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch063() =>
	[
		new("item", "renaissance_jewellery_nba_circlet_103", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "faf8f77d33e6f6a39c66d29da80d38fdc58013602444a1317deff1f0286d1be2"),
		new("item", "renaissance_jewellery_nba_signet_ring_92", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbd9354d3c2d3d951a1fe49c77aeaf661d2153079206f153d9c16e6b204b08ed"),
		new("item", "renaissance_jewellery_ott_anklet_188", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7972015cc743564ec4209af9597628c353486ddc1b0245efcab9ca4d70d08fc"),
		new("item", "renaissance_jewellery_sai_wreath_500", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b835cc369d08edd90d45e6314b06e91d95a76a2e4a0ad2af63d8931951fedcb5"),
		new("item", "renaissance_jewellery_sem_devotional_medal_382", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd3e96f47e7bdae86ca9b21d2f528230fab95b71899442ea806dcfbffdc5d95e"),
		new("item", "renaissance_jewellery_sem_pin_371", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "049f33f1b90467ff74f0ea4dc6cb02002dbcb701da302156ebab22cc1c7a4a02"),
		new("item", "renaissance_jewellery_sem_signet_ring_362", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a5e6d547ca77b54ec0f84afd721c11f94e6ad7803281815087d2cf23f2cbc11"),
		new("item", "renaissance_jewellery_stp_devotional_badge_443", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd26445110355f2f9f0c1c1e16cfa70523067000577de352acca7ad67bf1d8c7"),
		new("item", "renaissance_jewellery_wer_chain_necklace_05", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19a5d7c0d3e4eeeedfc5aeb5f11ab846a687e1a998a1c7f1c12912e24673f1fb"),
		new("item", "renaissance_joseon_white_leather_courtboots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f319e95c0272a6b5c5770f58629ad45d36fbf1dcd57255748a12c52c56bbf37"),
		new("item", "renaissance_medical_barber_surgeon_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d94126cad0e04fbdd472126c3681941b0c9adeff8efd753ee5ba5482ef8e73c"),
		new("item", "renaissance_medical_casualty_litter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f74785b28d65f3f51731b35c2fc51696dd897e89245bb91f4774e779852d22f"),
		new("item", "renaissance_medical_dental_pelican", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "50d8a3a0eb00a7ac41732e3fe6cdb132be1beb1d045b58ee0f814e5842a171fd"),
		new("item", "renaissance_medical_drag_harness", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "231d1f820997e9eabad4a83c9fdab34ac84f30cd6098e6fdaadeb2418ff0f70f"),
		new("item", "renaissance_medical_horse_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bff29f9e8e2439615c0580144927785b38a9c2327c888ab3a0be9cc0638ba13c"),
		new("item", "renaissance_medical_sassafras_bark_stock", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea9ac3c4b752d9b5dc08a9b5f13f17c489bbf6f72f0ddac32abadc6894b490d4"),
		new("item", "renaissance_medical_senna_leaf_stock", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c0df2ed667b70aff166fbdd7f9c88feb01c427f986fb8ab931918f3b12e3b73"),
		new("item", "renaissance_medical_truss_belt", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f24178d18ab8319e143a9874ff19f53dc56fcbf3634808e22759bab6e984a258"),
		new("item", "renaissance_medical_washable_sickbed_blanket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4168245d78d7b595791b93869c839b5c2434e5bd185a1e6ada4fc8d8c4a5b4bd"),
		new("item", "renaissance_medical_waxed_medicine_vial", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4102fe484f7a824bdd951610228e3816cf071c5ca6d38bbe3288b8beb78fdd01"),
		new("item", "renaissance_mesoamerican_woven_fibresandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a66fe80829cd116c0b500d9aedab869c0b00c060726338f7fce732a4ec8f5b5"),
		new("item", "renaissance_military_artillery_grapeshot_light", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "003d8a91305788a1dc940d55cb7a55665c52aaa8bd8925efd3be43f31ab52a47"),
		new("item", "renaissance_military_barding_chanfron", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4017e8217e0431db96b80a9dd2bf6cb795ac61cdc47e8612c6829021a494b01"),
		new("item", "renaissance_military_buff_leather_jerkin", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8a0eacc7f6b6c46afab6d17d330bc40c910fc9f4abc0ca1c039b2db4288b687"),
		new("item", "renaissance_military_char_aina_mughal", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd2ccd4bc1eca22aedb91f3e14bcd4feae9ee89bfe33e3d80c4c40429d94e228"),
		new("item", "renaissance_military_char_aina_safavid", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9de3de030e32c981d23b831ba7f7bc36f7f843dfb30316e71dfd74750182a5e7"),
		new("item", "renaissance_military_composite_war_bow", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28b68b6b0341932c5accd985d03a96172c61e4244da4cec7bae227cea4af78a2"),
		new("item", "renaissance_military_cuirass_burmese_rattan", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5beff530346b65a1981ffa024b79616a539a2e1e12cd0144130ff8e64dc14a33"),
		new("item", "renaissance_military_cuirass_fluted_parade", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8ad929e3a3ef7e19ed9837da55fc3d2ffdbdb4ff9dd325e4b782ef2023d777a"),
		new("item", "renaissance_military_cuirass_uzbek_lamellar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4cfd2aeaac4c6830096d617c3eb7578932ce6725a73dca54ec5704dcd7e90f0a"),
		new("item", "renaissance_military_hide_oval_shield", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eeb249fe863827fe1c25ddbf71e292d2cfc837f63389e5c9f07819c547683206"),
		new("item", "renaissance_military_hussar_karwasze", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9432ad30fa5fdab1695e74324374463c79ee1f9795349a6301f43c2ab4d6c764"),
		new("item", "renaissance_military_khula_khud_mughal", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80d5f747b2cbc8b338524779605fdd1ecfd4d0b13ad35e2546ef7d524f7e3d6d"),
		new("item", "renaissance_military_mail_shirt_mughal", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29a0855d595b4a521ca0f233261d51fbd4b9b56efdf06ce6a3ed905ef3c7026f"),
		new("item", "renaissance_military_mail_shirt_safavid", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "39b0fd6c265fd9d5cb35c3a0e875269d61015a42e8f41892ecfc5b950060308f"),
		new("item", "renaissance_military_morion_combed", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d904d0d278505123ba1a0a7939a786e816cdc85f10ddd8cdac7c747e01c35d4c"),
		new("item", "renaissance_military_saker_bronze", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ab036093d8f96e2ce86806e79ab6388748df4ebc350d8406cd40e036fd3cae8"),
		new("item", "renaissance_military_shishak_muscovite", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "59a343d1c705161ca7d11d8b43bc5b807c839b919d564fd719da029e7f6b8f3e"),
		new("item", "renaissance_military_shishak_polish", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec56bac91417357e2f7faa991d0b8fe7f7414c52e767fd148b769fd15615fe3f"),
		new("item", "renaissance_military_sode_japanese", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07e19bd11c5955c9a58633b3b9cca9d6bd72f75fa7eba08647e5b2f7975cd428"),
	];
}
