#nullable enable

using MudSharp.GameItems;

namespace DatabaseSeeder.Seeders;

public static partial class Outfits02Stock
{
	public static CatalogueOutfitDefinition RenaissanceOutfitItalianArtisan() => new(
		Metadata: new("renaissance_outfit_italian_artisan", "outfits", ["renaissance"],
			["item:renaissance_shared_clothing_close_cloth_cap", "item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_shared_clothing_low_leather_shoes", "item:renaissance_western_joined_hose", "item:renaissance_western_open_neck_work_shirt", "item:renaissance_western_sleeveless_jerkin"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian workshop artisan",
		Description: "A linen work shirt and sleeveless jerkin leave the forearms free. Joined hose, low shoes and a close cap suit an urban workshop in the first years of the sixteenth century.",
		Items:
		[
			new("renaissance_shared_clothing_drawstring_drawers", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_open_neck_work_shirt", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_joined_hose", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_sleeveless_jerkin", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_close_cloth_cap", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_low_leather_shoes", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianPrinter() => new(
		Metadata: new("renaissance_outfit_italian_printer", "outfits", ["renaissance"],
			["item:medieval_large_linen_work_apron", "item:renaissance_shared_clothing_close_cloth_cap", "item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_shared_clothing_low_leather_shoes", "item:renaissance_western_joined_hose", "item:renaissance_western_open_neck_work_shirt"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian press worker",
		Description: "A shirt with an open throat is tucked into joined hose. A long apron protects the front, and a close cap keeps loose hair out of the press.",
		Items:
		[
			new("renaissance_shared_clothing_drawstring_drawers", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_open_neck_work_shirt", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_joined_hose", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("medieval_large_linen_work_apron", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_close_cloth_cap", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_low_leather_shoes", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianMerchant() => new(
		Metadata: new("renaissance_outfit_italian_merchant", "outfits", ["renaissance"],
			["item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_shared_clothing_leather_gloves", "item:renaissance_western_furred_gown", "item:renaissance_western_gathered_linen_shirt", "item:renaissance_western_hardsole_merchantshoes", "item:renaissance_western_joined_hose", "item:renaissance_western_long_skirted_doublet", "item:renaissance_western_round_bonnet"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian winter merchant",
		Description: "Broad folds of a furred gown fall over a doublet and joined hose. A soft bonnet and leather gloves complete the dress of a prosperous townsman going out on business.",
		Items:
		[
			new("renaissance_shared_clothing_drawstring_drawers", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_gathered_linen_shirt", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_joined_hose", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_long_skirted_doublet", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_furred_gown", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_round_bonnet", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_leather_gloves", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_hardsole_merchantshoes", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianNotary() => new(
		Metadata: new("renaissance_outfit_italian_notary", "outfits", ["renaissance"],
			["item:renaissance_institution_academic_robe", "item:renaissance_institution_academic_squarecap", "item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_shared_clothing_low_leather_shoes", "item:renaissance_western_gathered_linen_shirt", "item:renaissance_western_joined_hose", "item:renaissance_western_padded_doublet"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian civic notary",
		Description: "A dark professional robe and square cap mark the office. Beneath them are a gathered shirt, joined hose, a fitted doublet and low leather shoes.",
		Items:
		[
			new("renaissance_shared_clothing_drawstring_drawers", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_gathered_linen_shirt", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_joined_hose", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_padded_doublet", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_institution_academic_robe", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_institution_academic_squarecap", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_low_leather_shoes", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianTownswoman() => new(
		Metadata: new("renaissance_outfit_italian_townswoman", "outfits", ["renaissance"],
			["item:renaissance_shared_clothing_footed_stockings", "item:renaissance_shared_clothing_sidelaced_townshoes", "item:renaissance_western_netted_caul", "item:renaissance_western_square_neck_chemise", "item:renaissance_western_square_neck_gown"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian townswoman",
		Description: "A square-necked linen chemise shows above the fitted gown. A caul confines the hair. Stockings and low side-laced shoes complete ordinary town dress.",
		Items:
		[
			new("renaissance_western_square_neck_chemise", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_footed_stockings", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_square_neck_gown", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_netted_caul", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_sidelaced_townshoes", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianNoblewoman() => new(
		Metadata: new("renaissance_outfit_italian_noblewoman", "outfits", ["renaissance"],
			["item:renaissance_shared_clothing_fine_velvet_slippers", "item:renaissance_shared_clothing_footed_stockings", "item:renaissance_western_fitted_dress_gloves", "item:renaissance_western_full_circle_cloak", "item:renaissance_western_high_waisted_gown", "item:renaissance_western_netted_caul", "item:renaissance_western_square_neck_chemise"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian woman of a noble household",
		Description: "A high-waisted gown falls over a square-necked chemise, with a netted caul over the hair. A full cloak and fine gloves are ready for the walk to church.",
		Items:
		[
			new("renaissance_western_square_neck_chemise", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_footed_stockings", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_high_waisted_gown", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_netted_caul", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_full_circle_cloak", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_fitted_dress_gloves", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_fine_velvet_slippers", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianChapelSinger() => new(
		Metadata: new("renaissance_outfit_italian_chapel_singer", "outfits", ["renaissance"],
			["item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_western_joined_hose", "item:renaissance_western_pleated_linen_shirt", "item:renaissance_western_round_bonnet", "item:renaissance_western_short_skirted_doublet", "item:renaissance_western_square_toed_shoes"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian chapel singer",
		Description: "A pleated shirt shows at the neck of a short-skirted doublet. Joined hose, a round bonnet and square-toed shoes complete an early sixteenth-century ensemble for a lay musician.",
		Items:
		[
			new("renaissance_shared_clothing_drawstring_drawers", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_pleated_linen_shirt", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_joined_hose", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_short_skirted_doublet", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_round_bonnet", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_square_toed_shoes", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianWinterTraveller() => new(
		Metadata: new("renaissance_outfit_italian_winter_traveller", "outfits", ["renaissance"],
			["item:renaissance_shared_clothing_ankle_boots", "item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_shared_clothing_hooded_cloak", "item:renaissance_shared_clothing_mittens", "item:renaissance_western_cloth_jerkin", "item:renaissance_western_gathered_linen_shirt", "item:renaissance_western_joined_hose"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian winter traveller",
		Description: "A hooded cloak and mittens go over a woollen jerkin and joined hose. Stout leather boots cover the ankles for muddy roads and cold mornings.",
		Items:
		[
			new("renaissance_shared_clothing_drawstring_drawers", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_gathered_linen_shirt", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_joined_hose", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_cloth_jerkin", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_hooded_cloak", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_mittens", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_ankle_boots", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianWardAttendant() => new(
		Metadata: new("renaissance_outfit_italian_ward_attendant", "outfits", ["renaissance"],
			["item:renaissance_shared_clothing_footed_stockings", "item:renaissance_shared_clothing_low_leather_shoes", "item:renaissance_western_linen_coif", "item:renaissance_western_plain_kirtle", "item:renaissance_western_square_neck_chemise"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian hospital attendant",
		Description: "A plain gown and linen coif keep the hair and sleeves clear. Low shoes and woollen stockings suit a long day moving between beds.",
		Items:
		[
			new("renaissance_western_square_neck_chemise", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_footed_stockings", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_plain_kirtle", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_linen_coif", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_shared_clothing_low_leather_shoes", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);

	public static CatalogueOutfitDefinition RenaissanceOutfitItalianCourtier() => new(
		Metadata: new("renaissance_outfit_italian_courtier", "outfits", ["renaissance"],
			["item:renaissance_shared_clothing_drawstring_drawers", "item:renaissance_western_feathered_velvet_bonnet", "item:renaissance_western_gathered_linen_shirt", "item:renaissance_western_joined_hose", "item:renaissance_western_short_cloak", "item:renaissance_western_slashed_doublet", "item:renaissance_western_square_toed_shoes"],
			ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
			"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Outfits02/Content/ItalianDress.cs", []),
		Name: "Italian courtier in slashed sleeves",
		Description: "A fine gathered shirt shows through the openings in a slashed doublet. Close hose, a short cloak and a plumed bonnet dress a courtier of the early sixteenth century.",
		Items:
		[
			new("renaissance_shared_clothing_drawstring_drawers", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_gathered_linen_shirt", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_joined_hose", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_slashed_doublet", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_short_cloak", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_feathered_velvet_bonnet", null, null, null, OutfitTemplateItemPlacement.Worn, null, ""),
			new("renaissance_western_square_toed_shoes", null, null, null, OutfitTemplateItemPlacement.Worn, null, "")
		]
	);
}
