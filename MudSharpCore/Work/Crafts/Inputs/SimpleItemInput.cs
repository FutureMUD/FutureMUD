using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Work.Crafts.Products;

namespace MudSharp.Work.Crafts.Inputs;

/// <summary>
/// A simple input looks for a specified quantity of a specifically identified item, and consumes that item on conclusion
/// </summary>
public class SimpleItemInput : BaseInput, ICraftInputConsumesGameItemGroup
{
    public override string InputType => "SimpleItem";

    public long TargetItemId { get; set; }
    public int Quantity { get; set; }
    public bool RequireEmptyLiquidContainer { get; set; }
	public bool RequireWholeFood { get; set; }
	public double MinimumCondition { get; private set; }
	internal static double UsableFraction(IGameItem item) => Math.Clamp(Math.Min(item.Condition, item.DamageCondition), 0.0, 1.0);
	internal FillVesselProduct Fill => RequireEmptyLiquidContainer
		? Craft.Products?.OfType<FillVesselProduct>().FirstOrDefault(x => x.ProductProducedId == TargetItemId)
		: null;

    /// <inheritdoc />
    public override bool RefersToItemProto(long id)
    {
        return TargetItemId == id;
    }

    protected override string SaveDefinition()
    {
        return new XElement("Definition",
            new XElement("TargetItemId", TargetItemId),
            new XElement("Quantity", Quantity),
            new XElement("RequireEmptyLiquidContainer", RequireEmptyLiquidContainer),
			MinimumCondition > 0 ? new XElement("MinimumCondition", MinimumCondition) : null,
			RequireWholeFood ? new XElement("RequireWholeFood", true) : null
        ).ToString();
    }

    #region Implementation of ICraftInput

	internal bool RequiresInspection => RequireWholeFood || MinimumCondition > 0 || Fill is not null;

    public override IEnumerable<IPerceivable> ScoutInput(ICharacter character)
    {
        int foundQuantity = 0;
        List<IGameItem> foundItems = new();
        List<IPerceivable> returnItems = new();
        foreach (IGameItem item in ConsumableItems(character)
                                      .Where(IsInput).Where(x => !RequiresInspection || character.CanReachItem(x).Truth))
        {
            foundItems.Add(item);
            if ((foundQuantity += item.Quantity) >= Quantity)
            {
                returnItems.Add(new PerceivableGroup(foundItems));
                foundItems.Clear();
                foundQuantity = 0;
            }
        }

        return returnItems;
    }

    public override bool IsInput(IPerceivable item)
    {
        return item is IGameItem gi && gi.Prototype.Id == TargetItemId &&
			   (!RequiresInspection || !gi.IsInProtectedCustody && !gi.Deleted && !gi.Destroyed) &&
			   (MinimumCondition <= 0 || UsableFraction(gi) >= MinimumCondition) &&
			   PreservedFood?.CanPreserve(gi) != false &&
			   (!RequireWholeFood || PreparedFoodGameItemComponent.IsWholeFood(gi)) && (Fill?.CanFill(gi) ?? true) &&
               (!RequireEmptyLiquidContainer || gi.GetItemType<ILiquidContainer>() is { } liquid &&
                   (liquid.LiquidMixture is null || liquid.LiquidMixture.TotalVolume <= 0.0));
    }

	private SimpleProduct PreservedFood => RequireWholeFood || MinimumCondition > 0
		? Craft.Products?.OfType<SimpleProduct>().FirstOrDefault(x => x.PreserveFood)
		: null;

	internal bool NeedsPackageTimer => !RequireWholeFood && PreservedFood != null;

    public override void UseInput(IPerceivable item, ICraftInputData data)
    {
        data.Delete();
    }

    public override double ScoreInputDesirability(IPerceivable item)
    {
        return 1.0;
    }

    public override ICraftInputData ReserveInput(IPerceivable input)
    {
		var items = ((PerceivableGroup)input).Members.OfType<IGameItem>().ToList();
		if (RequiresInspection &&
		    (items.Sum(x => x.Quantity) < Quantity || !items.All(IsInput)))
		{
			throw new InvalidOperationException("The selected ingredient or vessel is no longer suitable.");
		}

		if (Fill is not null) return new ReservedVessel(items.Single());
		return new SimpleItemInputData(items, Quantity, MinimumCondition > 0 ? items.Min(UsableFraction) : null,
			RequiresInspection && Quantity == 1 ? items[0].Quality : null);
    }

    public override ICraftInputData LoadDataFromXml(XElement root, IFuturemud gameworld)
    {
		return root.Element("VesselRoom") is null
			? new SimpleItemInputData(root, gameworld)
			: new ReservedVessel(root, gameworld);
    }

    protected override string BuildingHelpString =>
        @"You can use the following options with this input type:

	#3quality <weighting>#0 - sets the weighting of this input in determining overall quality
	#3item <id>#0 - sets the item required
	#3quantity <amount>#0 - sets the amount required
	#3condition <percent>#0 - sets minimum condition, including damage (zero disables)
	#3wholefood#0 - toggles requiring an intact, unspoiled prepared food
	#3emptyliquid#0 - toggles requiring an empty liquid container";

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
			case "condition":
				if (!command.SafeRemainingArgument.TryParsePercentage(actor.Account.Culture, out var minimum) ||
				    !double.IsFinite(minimum) || minimum is < 0 or > 1)
				{
					actor.Send("Choose a minimum condition between 0% and 100%.");
					return false;
				}
				MinimumCondition = minimum;
				InputChanged = true;
				actor.Send($"This input requires at least {minimum.ToString("P1", actor)} condition.");
				return true;
			case "wholefood":
				RequireWholeFood = !RequireWholeFood;
				InputChanged = true;
				actor.Send($"This input {(RequireWholeFood ? "now requires" : "no longer requires")} whole, unspoiled food.");
				return true;
            case "emptyliquid":
                RequireEmptyLiquidContainer = !RequireEmptyLiquidContainer;
                InputChanged = true;
                actor.OutputHandler.Send($"This input {(RequireEmptyLiquidContainer ? "now requires" : "no longer requires")} an empty liquid container.");
                return true;
            case "item":
                return BuildingCommandItem(actor, command);
            case "quantity":
            case "amount":
            case "number":
            case "num":
                return BuildingCommandQuantity(actor, command);
            default:
                return base.BuildingCommand(actor, command);
        }
    }

    private bool BuildingCommandQuantity(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !int.TryParse(command.PopSpeech(), out int value) || value <= 0)
        {
            actor.OutputHandler.Send("You must enter a valid amount of this item for this input to consume.");
            return false;
        }

        Quantity = value;
        InputChanged = true;
        actor.OutputHandler.Send($"This input will now consume {Quantity} of the target item.");
        return true;
    }

    private bool BuildingCommandItem(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What item prototype should this item input consume?");
            return false;
        }

        IGameItemProto proto = Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(command.SafeRemainingArgument);
        if (proto == null)
        {
            actor.OutputHandler.Send("There is no such item prototype.");
            return false;
        }

        TargetItemId = proto.Id;
        InputChanged = true;
        actor.OutputHandler.Send(
            $"This input will now target item prototype #{TargetItemId.ToString("N0", actor)} ({proto.ShortDescription.ColourObject()}).");
        return true;
    }

    public override bool IsValid()
    {
        return TargetItemId != 0 && Quantity > 0 && MinimumCondition is >= 0 and <= 1 && (!RequireWholeFood ||
			!RequireEmptyLiquidContainer && Gameworld.ItemProtos.Get(TargetItemId)?.IsItemType<IPreparedFoodPrototype>() == true);
    }

    public override string WhyNotValid()
    {
		if (!(MinimumCondition is >= 0 and <= 1)) return "Choose a condition between zero and one.";
		if (Quantity <= 0) return "Choose a positive quantity.";
		if (RequireWholeFood) return "Choose a prepared food and turn off the empty container requirement.";
        return "You must first set a target item.";
    }

    #endregion

    protected SimpleItemInput(CraftInput input, ICraft craft, IFuturemud gameworld) : base(input, craft, gameworld)
    {
        XElement root = XElement.Parse(input.Definition);
        TargetItemId = long.Parse(root.Element("TargetItemId").Value);
        Quantity = int.Parse(root.Element("Quantity").Value);
        RequireEmptyLiquidContainer = (bool?)root.Element("RequireEmptyLiquidContainer") ?? false;
		RequireWholeFood = (bool?)root.Element("RequireWholeFood") ?? false;
		MinimumCondition = (double?)root.Element("MinimumCondition") ?? 0;
    }

    protected SimpleItemInput(ICraft craft, IFuturemud gameworld) : base(craft, gameworld)
    {
        Quantity = 1;
    }

    public static void RegisterCraftInput()
    {
        CraftInputFactory.RegisterCraftInputType("SimpleItem",
            (input, craft, game) => new SimpleItemInput(input, craft, game));
        CraftInputFactory.RegisterCraftInputTypeForBuilders("simple",
            (craft, game) => new SimpleItemInput(craft, game));
    }

	private string Requirement => (MinimumCondition > 0 ? $" (minimum condition {MinimumCondition:P0})" : "") +
		(RequireWholeFood ? " (whole and unspoiled)"
		: Fill is not null ? " (open and empty, returned after use)"
		: RequireEmptyLiquidContainer ? " (empty liquid container)" : "");

    public override string Name =>
        $"{Quantity}x {Gameworld.ItemProtos.Get(TargetItemId)?.ShortDescription ?? "an unspecified item".Colour(Telnet.Red)}{Requirement}";

    public override string HowSeen(IPerceiver voyeur)
    {
		var (text, showId) = DescribeInputPrototype(TargetItemId, voyeur, "an unspecified item".ColourError());
		var id = showId ? $" (#{TargetItemId.ToString("N0", voyeur)})" : string.Empty;
		return $"{Quantity}x {text}{id}{Requirement}";
    }
}
