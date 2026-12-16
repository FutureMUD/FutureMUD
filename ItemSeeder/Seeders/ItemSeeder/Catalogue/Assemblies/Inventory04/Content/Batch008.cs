// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch008() =>
	[
		new("craft", "Carpentry and joinery/build rosette wood screen door", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_ott_screen_174"], ItemSeederOwnershipPolicy.StockAggregate, "0e51d9f8e0e6b664f1c6f47caf2f27ba41c93bc32f138a6c596a23e744dcdd42"),
		new("craft", "Carpentry and joinery/build rosette wood shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_qing_shutter_290"], ItemSeederOwnershipPolicy.StockAggregate, "a16c7cf6640db6cf411fd94abaafa8ec1c78bdab32d9e4dcae54c73271d00b59"),
		new("craft", "Carpentry and joinery/build shell teak wicket gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_sai_wicket_462"], ItemSeederOwnershipPolicy.StockAggregate, "8dca687c193e37e13d625ebc399e0f23eaaa7c58492c0b31036df096743c5d74"),
		new("craft", "Carpentry and joinery/build shell wood shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_jos_shutter_328"], ItemSeederOwnershipPolicy.StockAggregate, "6dce09e96475a397e4a75ebc7e9ee24edfae87ab66ce6338f0fd92fd67e8caad"),
		new("craft", "Carpentry and joinery/build small joined beech cloak cupboard", "crafts", ["renaissance"], ["item:renaissance_furniture_cen_cloak_cupboard_02"], ItemSeederOwnershipPolicy.StockAggregate, "877df7be66f0e9850e3b1a0cc74619caf8f12604a195956081120936a800c5d1"),
		new("craft", "Carpentry and joinery/build stacked cedar clothing chest", "crafts", ["renaissance"], ["item:renaissance_furniture_japanese_ryukyuan_stacked_clothing_chest"], ItemSeederOwnershipPolicy.StockAggregate, "8df754a34ce1ab4f0872ac0b7d5af0ef4adbf3f6d9ccf856397cd156d34a1927"),
		new("craft", "Carpentry and joinery/build star cedar braced door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_braced_door_58"], ItemSeederOwnershipPolicy.StockAggregate, "5e77180a0b77dd9e762e1af8986b44d97931f508c14e1a345a2b6ec1f03162bf"),
		new("craft", "Carpentry and joinery/build star wrought iron barred barrier", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_barrier_26"], ItemSeederOwnershipPolicy.StockAggregate, "cb93c7894cf3b79fafe91d86e0f5428b4199274e4cd45c2085facae04a9af413"),
		new("craft", "Carpentry and joinery/build sunburst brass metal grille pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ott_grille_182"], ItemSeederOwnershipPolicy.StockAggregate, "df089f3216b97cf9d32b4ec6d55c84f4f66d3c69cb2323918af1cb8d43a7575e"),
		new("craft", "Carpentry and joinery/build sunburst bronze barred barrier", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_barrier_96"], ItemSeederOwnershipPolicy.StockAggregate, "6bbc38f6dce53eb3deb5d8bb83c66ba147feb28fc24b6b666e25726eb3032d53"),
		new("craft", "Carpentry and joinery/build sunburst cedar door leaf", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_spa_panel_door_533"], ItemSeederOwnershipPolicy.StockAggregate, "8145d99153f0f5b885ed0c29fd001493e87a1a282d0f4d8c9e437886ebd3e22f"),
		new("craft", "Carpentry and joinery/build sunburst oak courtyard gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_mrd_courtyard_gate_255"], ItemSeederOwnershipPolicy.StockAggregate, "a555b2093ca8d76f7961cb8001195e9823ef5bcb8e42299dc3f6733a60e6c532"),
		new("craft", "Carpentry and joinery/build sunburst pine braced door pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_braced_door_72"], ItemSeederOwnershipPolicy.StockAggregate, "153060769bba59246e3f93ea3277df01f4f65e8b569f9ceabd6bd94248bb7fe1"),
		new("craft", "Carpentry and joinery/build sunburst pine secure door", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_secure_door_32"], ItemSeederOwnershipPolicy.StockAggregate, "d16ddf0a161d256afe97ac09d3479a0a009b8984162747dba9c6041b8cd74f48"),
		new("craft", "Carpentry and joinery/build sunburst teak courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_courtyard_gate_08"], ItemSeederOwnershipPolicy.StockAggregate, "20413fca43fbfb4dc9557c694e5b37822805c6f7ba7258e5333559701672bdfe"),
		new("craft", "Carpentry and joinery/build sunburst teak wicket gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_nba_wicket_98"], ItemSeederOwnershipPolicy.StockAggregate, "95bfabe27ff2f870ceb7a7d07eda5587b402259e5552b7bde1404b7ae6099051"),
		new("craft", "Carpentry and joinery/build sunburst wood shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_car_shutter_651"], ItemSeederOwnershipPolicy.StockAggregate, "897da26a9d900b25be5bda2ff6b0e5983bfc88c708f82e6aaf2837d3edd8a811"),
		new("craft", "Carpentry and joinery/build tall low bamboo open display shelves", "crafts", ["renaissance"], ["item:renaissance_furniture_jpn_open_display_shelves_01"], ItemSeederOwnershipPolicy.StockAggregate, "acfcf49700e45e8cfa7fe972ee4aae413b8c33d51fda9653ce921cccb2a2f7d5"),
		new("craft", "Carpentry and joinery/build tarred shipboard provision rundlet", "crafts", ["renaissance"], ["item:renaissance_trade_shipboard_purser_provision_rundlet"], ItemSeederOwnershipPolicy.StockAggregate, "49d79b37f27e59fc78a0172a639167c71a71174332ffe69213a1b613b10cc54c"),
		new("craft", "Carpentry and joinery/build vamplated cavalry lance", "crafts", ["renaissance"], ["item:renaissance_military_lance_vamplate"], ItemSeederOwnershipPolicy.StockAggregate, "e2cc66fd9233fb0a2956f47fe5659c93725b34e0e71994be461bcdc494e0877c"),
		new("craft", "Carpentry and joinery/build vine brass metal grille", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_gb_grille_49"], ItemSeederOwnershipPolicy.StockAggregate, "007b0201b285465c185c34d5018d8206fcc9b8ca36a4a2a605397e2f805c1762"),
		new("craft", "Carpentry and joinery/build vine cedar shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ena_shutter_575"], ItemSeederOwnershipPolicy.StockAggregate, "f7189bf124a3899afb75e202b9521eb7ce3dc96b64a2b4e59debd3db037c371e"),
		new("craft", "Carpentry and joinery/build vine teak lockable door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_lockable_door_59"], ItemSeederOwnershipPolicy.StockAggregate, "82b69da383452f681ff0c9f101f7b819bca95a43a1e62320a1f39f72cbb3d4c5"),
		new("craft", "Carpentry and joinery/build vine wood door leaf", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_nba_panel_door_85"], ItemSeederOwnershipPolicy.StockAggregate, "fd43a9fe2d2e6ad3cd35c91f3c6029e2dd0634a6db96bc1c04c4dd3fe7d33669"),
		new("craft", "Carpentry and joinery/build vine wood shuttered opening pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_shutter_75"], ItemSeederOwnershipPolicy.StockAggregate, "44243528a638cba6cefd56929c85567c46df5892863b2cb30040d9bd0ff978d0"),
		new("craft", "Carpentry and joinery/build water-wave wood lockable door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_sic_lockable_door_269"], ItemSeederOwnershipPolicy.StockAggregate, "a1024ab6f4f92cb0717db2f2fc5cbcd6f3eef63e6f74856090ef7c0b3e63c31f"),
		new("craft", "Carpentry/carve acacia household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9f1d7b63d451ac6d88d7885efb4400d26983fbbe7c71b9e8f1c807b7b0aab56"),
		new("craft", "Carpentry/carve ash household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b836b8749a6a069779a05458b6b565c0df5d552dd8e272ef300b0e66f8390abb"),
		new("craft", "Carpentry/carve willow household vessel stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "84c2ea72c9555625e0878d763d00211f56df3b7a648cc58c05cb6c571df52e82"),
		new("craft", "Carpentry/make carved wooden meat platter", "crafts", ["antiquity"], ["item:antiquity_tableware_scythian_wooden_meat_platter"], ItemSeederOwnershipPolicy.StockAggregate, "0c83366f638baa79215478698db11025e847ce7897aa98e09eeece45cb997f9e"),
		new("craft", "Carpentry/make linen-cord clay wire cutter", "crafts", ["antiquity"], ["item:antiquity_wire_cutter"], ItemSeederOwnershipPolicy.StockAggregate, "45eef3412e2d9867c0662ebfbcb21df6a8cb1e8ffa00af41e5688eb9e406af3a"),
		new("craft", "Carpentry/make low display stand", "crafts", ["antiquity"], ["item:antiquity_low_display_stand"], ItemSeederOwnershipPolicy.StockAggregate, "1820c53606ebfa22ae85fd8054dd037ebf3fb3707fc69a65c1e150c89fc269d3"),
		new("craft", "Carpentry/make marked wooden measuring rod", "crafts", ["antiquity"], ["item:antiquity_wooden_measuring_rod"], ItemSeederOwnershipPolicy.StockAggregate, "a16e8401a971573fbbeda8c6eccbb9e0b8cc68e8b2420365970342e39f8017ec"),
		new("craft", "Carpentry/make oak leather stitching clamp", "crafts", ["antiquity"], ["item:antiquity_oak_stitching_pony"], ItemSeederOwnershipPolicy.StockAggregate, "6970711b232c7b2e9c977b1bd45e40c584fa603cfe3d1d819fa2d56155f5888d"),
		new("craft", "Carpentry/make oak shoe last", "crafts", ["antiquity"], ["item:antiquity_oak_shoe_last"], ItemSeederOwnershipPolicy.StockAggregate, "7e558f13389646ae42f3da6fd379322fa6e164124d9d3870956628e36095ff00"),
		new("craft", "Carpentry/make plain storage chest", "crafts", ["antiquity"], ["item:antiquity_plain_storage_chest"], ItemSeederOwnershipPolicy.StockAggregate, "e159ddd91e0e0497bb14e250e62a3028c9c1cc82a9f03009568e3e2a3fc208f1"),
		new("craft", "Carpentry/make set of open document shelves", "crafts", ["antiquity"], ["item:antiquity_document_shelves"], ItemSeederOwnershipPolicy.StockAggregate, "2c5aa99816d6162f07b7b23678b3938d344c17701bc335a57a12337971a2c2fe"),
		new("craft", "Carpentry/make stepped pottery display stand", "crafts", ["antiquity"], ["item:antiquity_pottery_display_stand"], ItemSeederOwnershipPolicy.StockAggregate, "2c34232691f76943397eabd10620c6ce1d2b1368ed38cc99348ff46133c2ac2c"),
		new("craft", "Carpentry/make wooden corpse bier", "crafts", ["antiquity"], ["item:antiquity_wooden_corpse_bier"], ItemSeederOwnershipPolicy.StockAggregate, "96ab25d5723508b37724560a054451f69d998c52e0cd498272792a3736324583"),
		new("craft", "Carpentry/prepare pine furniture timber stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4809e02c60f1ab819beb61b4c88501cc35ebc71fbc462414dcb9e45121cb4229"),
	];
}
