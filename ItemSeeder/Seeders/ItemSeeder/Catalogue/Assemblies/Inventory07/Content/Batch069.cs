// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("prog", "CrUseKPriProHisComWor2TSme-925", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "45091fd6c85e4b63d3653a3ad67c8a20a1674886e8cd6af2d9f067abade0c9cf"),
		new("prog", "CrUseKPunTex10TTai-520", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "94710d833489db1f07ba9c5f3d9501bcef2115a795796035183199e44b5d58d7"),
		new("prog", "CrUseKRenFinIteCra141TGla-1115", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78e381984d6d6ef2e8b12a57c354581324001d9bc2cd3d46b3b24759a44972d9"),
		new("prog", "CrUseKRenandEarModJew140TCar-315", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "978b3dc3c7cfb335db618e82d8d5de2d118ca51cd4959a2b270836647d28a5a4"),
		new("prog", "CrUseKScySarHouCra47TLea-620", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "77e62854f7105898c30ff882b581eec053e3ff9ca9489bfa5e40e3532acc9f00"),
		new("prog", "CrUseKScySarTex14TTai-535", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7089234ac6787e2fd918273c5fae566b8585798be732ec5dded4689b8cf5871"),
		new("prog", "CrUseKScySarTex14TTai-540", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0dc7f09258f5f7a6fd992a4ce0a83fe9d4d1593871b2f589b1e4ccf3eae80c35"),
		new("prog", "CrUseKTheSti105TDis-4430", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "451a4d8210753bd5d7108b10e84070da59f1d457d8ecba69695b43121a34a148"),
		new("prog", "CrUseKToo95TBla-430", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54f0adcbdc292d37457e8adc0c7da78a3e44a830ca3d8ff76b15e6fa0d186880"),
		new("prog", "CrUseKYarandThr72TSpi-1610", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f137ace4fbc443321a7b90e6e03d49a5bba57ca2396ea1efb2577af46141d74e"),
		new("prog", "CrWhyKAnaTex13TTai-530", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "23cd2ae1805271ba6463ed717bb260a2a0bf4616306a90f560e86647dd0380f6"),
		new("prog", "CrWhyKAnaTex13TTai-545", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "22a1c5e08c5ed18b13fb9e8caf19dc0498f1875b88d5c4c6aec0c37f12a44068"),
		new("prog", "CrWhyKAncAgrPro54TCoo-710", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c33fbf547d19c9d98d2aeaff20102b22cbbcd0f770a462743c8b428db384a46"),
		new("prog", "CrWhyKAncComCloCra22TGla-1120", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "df104e035cd23c76ab0729510c008a3cd12a8b50878b5ad337a4ba4449e2e081"),
		new("prog", "CrWhyKAncComCloCra22TTai-525", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf672a8f99ecc47028e6b9d399a12448dc329e7af3f7ae2a6d09901085d78865"),
		new("prog", "CrWhyKAncMetVes39TBla-415", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e52794329dbfde6a4d0e01a100de653ce86acdd20f5fabe1e1fb96b9a8e77ab"),
		new("prog", "CrWhyKAncTexPro3TWea-1510", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0fafd15dd57f54a08d9a154912b48a19035b8ce5f488ba5680fc1623291c4cda"),
		new("prog", "CrWhyKAncWea19TWea-1815", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a03c99ce4d66b533487ce35742d0091f76d6e887881ade6823148b27e717323c"),
		new("prog", "CrWhyKDre130TTai-530", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8d92d4985c4dd392334db6b7d1f0ab462a5fd16138ebc2529443121e75ed80b"),
		new("prog", "CrWhyKHeaSup134TCar-315", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f7f2c50116042cce3f6d17bbe257555d5cea31f8a67d94c4c3f28f61f9dc355"),
		new("prog", "CrWhyKHouGla85TGla-3720", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4697edd0372a7acee5f9d12477f08270d0330f0277188700b96d5792e6269dcc"),
		new("prog", "CrWhyKHouSew75TTai-510", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f6979c2c8eb28f9f907bb72e257195f048fe8090d717ff906ba83a8e724db4e"),
		new("prog", "CrWhyKItaBanCoo126TCoo-735", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "61617081db7b7715d65295c92dc443a83b275ff7103ad75f0233b953025e0bb1"),
		new("prog", "CrWhyKKitPot69TPot-220", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d356942ecd7a53724c44364492f5105bcd8c21cd7d02ea45d7f5c68cf4d40a1"),
		new("prog", "CrWhyKMedFooPro94TBla-420", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5372bd20d2a9472f75fb83e09375bb1b165604960213b5d09de5baf549bfc2c7"),
		new("prog", "CrWhyKMedFooPro94TCoo-2725", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a2c2fe8ba2353853af8ed00686ea4efba7912c0c90eab5fd21381aebff7db05"),
		new("prog", "CrWhyKMedIndFou68TCar-310", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7d33756787d42955cec4c9bb200f22f393b85b62ead319c43a9e5a03c9561e5"),
		new("prog", "CrWhyKMedIndFou68TPap-3325", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d93ff135f2f8ea3c7198bdc97cc1d56afb946a07de029af3c2c76e59100388f"),
		new("prog", "CrWhyKMugCoo144TCoo-735", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f038f017fe850f1e8abbf3dbbd7744c7bdecd862599d0240d990c73eeb5f11e"),
		new("prog", "CrWhyKPerTex11TTai-520", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbd92a8c66a1b1e922805d989bda7242f800f479cb4e8d63d782256db191d5a6"),
		new("prog", "CrWhyKPriProHisComWor2TPai-1315", "crafts", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f33379273bc483ce4a79fb9a460e4fc42f9e2ce3955d6f22d447a9371930808"),
		new("prog", "CrWhyKRagPap133TPap-3315", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c595f0f1b987db0890e87a473d0d4eced5d4c8b84afdfa39d16e3b6b9f7f14e4"),
		new("prog", "CrWhyKRenFinIteCra141TLab-815", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25e4a7f41dd700c2142b413e7f7d8daa6d62158de5245932e44aefe8c68a9bbf"),
		new("prog", "CrWhyKSahCoo111TCoo-710", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4fccd6a7b3609a816202c97c619b90e550650651acdc16b901c971e7b7ea7d41"),
		new("prog", "HasCarpentry", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "02143fcab88ab0411de4035119ca573886d4ec6af1f4f8a7c09b0802d97c9b24"),
		new("prog", "HasForestry", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "2dac62a98334e0cb0880deebc95891ef26cc0cbb5e56b097ddb1f3a455447ae7"),
		new("prog", "HasMilling", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "dc7f1aff8d8fd0752f7cd37559335d9528f009a7552eaab33af36f0695206451"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_pulled_sugar_decoration_ribbon", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f36bd0c0c5caa105415a57fc5b0edac7414a0ae2f262d2d0a4ac0b88274721cb"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_soaking_salt_cod_bundle", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6deb925d6325dd4788d4cdfab4b816641c1cc6f5f2d6f0207ff27624d006af6b"),
		new("prog", "ItemSeederPreIndustrialFood_EarlyModern_Prepared_Condiment_earlymodern_food_company_mango_like_chutney_toast", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6c8390a0ed234aa88155e05ba7b601d932bb811d912e560b27b920ede452644"),
	];
}
