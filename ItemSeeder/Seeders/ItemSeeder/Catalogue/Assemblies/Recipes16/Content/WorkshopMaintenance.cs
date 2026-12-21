#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;
using System.Collections.Generic;
using System.Globalization;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes16Stock
{
	public static IReadOnlyList<CatalogueRecipeDefinition> WorkshopMaintenance() =>
	[
		Service("anvil", Difficulty.Easy, "dress a workshop anvil", "dressing a workshop anvil",
			"Anvil", "Metalcraft", [Tool("Hammer")],
			[Stock("sand", 60)], "Dress down raised edges and scour the flat face of an anvil.",
			"$0 tap|taps down the raised lips of $i1 with $t1 and scour|scours the face with $i2.",
			"$0 wipe|wipes the grit away from the level surface.", "A raised lip still runs along the edge."),
		Service("awl", Difficulty.ExtremelyEasy, "hone an awl punch", "honing an awl punch",
			"Awl Punch", "Hideworking", [Tool("Sharpening")],
			[], "Restore the taper of an awl and smooth the sides of its point.",
			"$0 roll|rolls the point of $i1 along a groove in $t1.",
			"$0 check|checks the taper of the point.", "The taper is uneven and the point still snags."),
		Service("basket", Difficulty.VeryEasy, "mend a willow basket", "mending a willow basket",
			"Open Container", "Basketmaker", [Tool("Awl Punch")],
			[Stock("willow", 55)], "Splice fresh willow into the worn rim of a market basket.",
			"$0 open|opens the weave of $i1 with $t1 and thread|threads in strips cut from $i2.",
			"$0 tuck|tucks the ends beneath the rim and check|checks the handle.", "A split runs along the rim of the basket.",
			"medieval_trade_willow_market_basket"),
		Service("bellows", Difficulty.Easy, "patch workshop bellows", "patching the leather of a bellows",
			"Bellows", "Hideworking", [Tool("Awl Punch"), Tool("Sewing Needle")],
			[Stock("leather", 65), Stock("flax", 4)], "Patch the folded leather and stitch the patch down with flax thread.",
			"$0 pierce|pierces the edges of $i2 with $t1 and stitch|stitches it to $i1 using $t2 and $i3.",
			"$0 close|closes the boards and test|tests the patch for leaks.", "Air escapes along the new seam."),
		Service("drawknife", Difficulty.VeryEasy, "sharpen a drawknife", "sharpening a drawknife",
			"Drawknife", "Woodcraft", [Tool("Sharpening")],
			[Water(35)], "Work the stone along the full length of the drawknife edge.",
			"$0 wet|wets $t1 with $i2 and pass|passes it along the edge of $i1.",
			"$0 check|checks the edge from one handle to the other.", "The edge still catches in the middle."),
		Service("hammer", Difficulty.Normal, "dress a hammer face", "dressing a hammer face",
			"Forge Hammer", "Metalcraft", [Tool("Hammer"), Tool("Anvil", DesiredItemState.InRoom), Tool("Hot Fire", DesiredItemState.InRoom)],
			[], "Heat the hammer head and dress its battered face with a second hammer.",
			"$0 heat|heats the head of $i1 at $t3 and work|works the face flat on $t2 with $t1.",
			"$0 test|tests the dressed face against the flat of the anvil.", "The hammer face is still uneven."),
		Service("hammer_haft", Difficulty.VeryEasy, "replace a hammer haft", "replacing a hammer haft",
			"Forge Hammer", "Woodcraft", [Tool("Wood Chisel")],
			[Stock("beech", 185)], "Cut and wedge a new beech haft for a workshop hammer.",
			"$0 shave|shaves $i2 with $t1 to fit the eye of $i1.",
			"$0 drive|drives a small wedge into the end of the new haft.", "The new haft splits at the wedge."),
		Service("needle", Difficulty.ExtremelyEasy, "repoint a sewing needle", "repointing a sewing needle",
			"Sewing Needle", "Textilecraft", [Tool("Sharpening")],
			[], "Restore the point of a sewing needle without roughening the shank.",
			"$0 turn|turns $i1 between two fingers against the fine face of $t1.",
			"$0 check|checks the straightness of the point.", "The point is still crooked."),
		Service("planishing", Difficulty.VeryEasy, "polish a planishing hammer", "polishing a planishing hammer",
			"Planishing Hammer", "Metalcraft", [Tool("Sharpening")],
			[Water(20)], "Remove shallow scoring from a planishing face with a wetted stone.",
			"$0 dampen|dampens $t1 with $i2 and polish|polishes the face of $i1.",
			"$0 check|checks the face for scratches.", "A score remains on the polished face."),
		Service("satchel", Difficulty.VeryEasy, "mend a document satchel", "mending a leather document satchel",
			"Document Containers", "Hideworking", [Tool("Awl Punch"), Tool("Sewing Needle")],
			[Stock("leather", 35), Stock("flax", 3)], "Reinforce the leather at the strap and restitch the split seam.",
			"$0 pierce|pierces $i2 with $t1 and sew|sews the patch onto $i1 using $t2 and $i3.",
			"$0 pull|pulls on the strap to check the stitching.", "The stitches pull through the worn leather.",
			"medieval_writing_document_satchel"),
		Service("saw", Difficulty.Normal, "set and sharpen a hand saw", "setting the teeth of a hand saw",
			"Hand Saw", "Woodcraft", [Tool("Sharpening"), Tool("Anvil", DesiredItemState.InRoom)],
			[], "Dress the teeth and reset the alternate points against an anvil.",
			"$0 rest|rests $i1 on $t2 and dress|dresses the points of the teeth with $t1.",
			"$0 sight|sights along the blade to check the set of the teeth.", "Several teeth remain out of line."),
		Service("scales", Difficulty.Normal, "service balance scales", "servicing a pair of balance scales",
			"Measurement Tools", "Metalcraft", [Tool("Planishing Hammer")],
			[Stock("brass", 8)], "Straighten the beam, set the brass pivot and check the balance with empty pans.",
			"$0 tap|taps the beam of $i1 straight with $t1 and fit|fits a small pivot made from $i2.",
			"$0 check|checks that both pans come to rest at the same height.", "One empty pan hangs lower than the other.",
			"preindustrial_science_balance_scales"),
		Service("sewing_chest", Difficulty.Easy, "repair a sewing chest", "repairing a wooden sewing chest",
			"Container", "Woodcraft", [Tool("Hammer")],
			[Stock("oak", 90), Stock("wrought iron", 12)], "Fit a small oak cleat and fasten it with iron nails.",
			"$0 fit|fits $i2 inside $i1 and drive|drives small nails made from $i3 with $t1.",
			"$0 check|checks that the lid sits square on the chest.", "The joint opens under pressure.",
			"medieval_domestic_sewing_chest"),
		Service("shears", Difficulty.Easy, "sharpen and adjust shears", "sharpening textile shears",
			"Shears", "Textilecraft", [Tool("Sharpening")],
			[Water(25), Stock("beeswax", 2)], "Hone the inside edges of both blades and adjust the spring.",
			"$0 dampen|dampens $t1 with $i2 and hone|hones both blades of $i1 before rubbing the spring with $i3.",
			"$0 close|closes the blades slowly from heel to tip.", "A gap remains between the blades."),
		Service("sieve", Difficulty.VeryEasy, "remesh a grain sieve", "remeshing a grain sieve",
			"Grain Sieve", "Textilecraft", [Tool("Sewing Needle")],
			[Stock("linen", 45), Stock("flax", 5)], "Stretch fresh mesh over the frame and secure the hem with flax.",
			"$0 stretch|stretches $i2 across $i1 and stitch|stitches the hem with $t1 and $i3.",
			"$0 test|tests the tension across the centre of the sieve.", "The mesh sags across the frame."),
		Service("spindle", Difficulty.VeryEasy, "true a drop spindle", "truing a drop spindle",
			"Drop Spindle", "Textilecraft", [Tool("Wood Chisel")],
			[Stock("beech", 15)], "Fit a new wooden peg and centre the whorl on its spindle.",
			"$0 pare|pares a peg from $i2 with $t1 and fit|fits it to $i1.",
			"$0 spin|spins the shaft and watch|watches the whorl run true.", "The spindle still wobbles."),
		Service("square", Difficulty.Easy, "true a mason's square", "truing a wooden square",
			"Mason's Square", "Woodcraft", [Tool("Wood Chisel")],
			[Stock("oak", 20)], "Refit the corner joint and pare the outer edge square.",
			"$0 shave|shaves a wedge from $i2 with $t1 and fit|fits it into the joint of $i1.",
			"$0 check|checks both faces of the right angle.", "The corner is still out of square."),
		Service("tongs", Difficulty.Easy, "service forge tongs", "servicing forge tongs",
			"Forge Tongs", "Metalcraft", [Tool("Hammer"), Tool("Anvil", DesiredItemState.InRoom), Tool("Hot Fire", DesiredItemState.InRoom)],
			[Stock("wrought iron", 15)], "Fit a fresh pivot and bring the jaws of the tongs back into line.",
			"$0 heat|heats $i2 at $t3 and rivet|rivets the joint of $i1 on $t2 with $t1.",
			"$0 close|closes the jaws together and check|checks their alignment.", "One jaw still slips past the other."),
		Service("whetstone", Difficulty.VeryEasy, "true a sharpening stone", "truing a sharpening stone",
			"Sharpening", "Stonecraft", [],
			[Stock("sand", 40), Water(30)], "Lap the sharpening face flat with wet sand on a level surface.",
			"$0 mix|mixes $i2 with $i3 and rub|rubs the face of $i1 flat in the wet grit.",
			"$0 wipe|wipes away the grit and check|checks the surface.", "A hollow remains in the sharpening face."),
		Service("wood_chisel", Difficulty.VeryEasy, "hone a wood chisel", "honing a wood chisel",
			"Wood Chisel", "Woodcraft", [Tool("Sharpening")],
			[Water(25)], "Wet the stone and hone both the bevel and the flat back of the chisel.",
			"$0 wet|wets $t1 with $i2 and work|works the bevel of $i1 along the stone.",
			"$0 turn|turns the blade over and take|takes the burr off the back.", "A burr remains on the cutting edge."),
	];

	private static CatalogueRecipeDefinition Service(string key, Difficulty difficulty, string name, string action,
		string tag, string skill, CatalogueRecipeTool[] tools, CatalogueRecipeInput[] materials,
		string blurb, string work, string success, string failure, string? target = null)
	{
		const string inspect = "$0 examine|examines $i1 for wear.";
		// A repair narrowed to a specific medieval prototype needs that exact item installed.
		string[] eras = target?.StartsWith("medieval_", System.StringComparison.Ordinal) == true
			? ["medieval"] : ["medieval", "renaissance"];
		var restriction = target is null ? "" : $" (@{target})";
		return new CatalogueRecipeDefinition
		{
			Metadata = new($"maintenance/{key}", "crafts", eras,
				target is null ? [] : [$"item:{target}"], ItemSeederOwnershipPolicy.StockAggregate,
				CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/WorkshopMaintenance.cs", []),
			RequiredAnyEra = eras,
			UseExplicitStableReference = true,
			PreserveAuthoredText = true,
			Name = name,
			Category = "Workshop Maintenance",
			Blurb = blurb,
			Action = action,
			ActiveCraftItemSdesc = $"work in progress on {action}",
			Gate = new CatalogueTraitRecipeGate(skill, 5),
			Trait = skill,
			Difficulty = difficulty,
			Threshold = Outcome.Fail,
			FreeChecks = 5,
			FailPhase = 3,
			Interruptable = true,
			Phases = [
				new(8, inspect, inspect, ExertionLevel.Stasis, 0),
				new(32, work, work, ExertionLevel.Stasis, 0),
				new(10, success, failure, ExertionLevel.Stasis, 0)
			],
			Inputs = [
				new CatalogueConditionRepairRecipeInput(tag, 1, target)
					{ Compatibility = new($"100% repair of an item with the {tag} tag{restriction}", []) },
				.. materials
			],
			Tools = tools,
			// ConditionRepair restores the input itself. Creating a product would duplicate it.
			Products = [],
			FailProducts = []
		};
	}

	private static CatalogueTagRecipeTool Tool(string tag, DesiredItemState state = DesiredItemState.Held) =>
		new(tag, state) { Compatibility = new($"{state} - an item with the {tag} tag", []) };

	private static CatalogueCommodityRecipeInput Stock(string material, int grams) =>
		new(grams, material, null, CatalogueCharacteristicMode.Any, [])
		{
			Compatibility = new($"{grams.ToString(CultureInfo.InvariantCulture)} grams of {material}", [])
		};

	private static CatalogueLiquidRecipeInput Water(int millilitres) =>
		new("water", millilitres / 1000.0)
		{
			Compatibility = new($"{millilitres.ToString(CultureInfo.InvariantCulture)} millilitres of water", [])
		};
}
