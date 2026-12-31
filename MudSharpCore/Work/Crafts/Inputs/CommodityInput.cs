using MudSharp.Accounts;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.Work.Crafts.Products;
using MudSharp.PerceptionEngine.Lists;

#nullable enable
#nullable disable warnings

namespace MudSharp.Work.Crafts.Inputs;

public class CommodityInput : BaseInput, ICraftInputConsumesGameItem, IVariableInput
{
    internal class CommodityInputData : ICraftInputData
    {
        public CommodityInputData(XElement root, IFuturemud gameworld)
        {
			_originalId = (long)root.Element("Original");
			_sourceQuality = (ItemQuality?)(int?)root.Element("SourceQuality");
			_consumedId = (long)root.Element("Consumed");
            ConsumedInput = gameworld.TryGetItem(_consumedId, true);
            Weight = (double)root.Element("Weight");
        }

        public CommodityInputData(IGameItem item, double weight)
        {
            OriginalItem = item;
			_originalId = item.Id;
            Weight = weight;
            if (!item.DropsWholeByWeight(weight)) _sourceQuality = item.Quality;
            ConsumeInput();
            _consumedId = ConsumedInput.Id;
        }

        public XElement SaveToXml()
        {
            return new XElement("Data",
                new XElement("Original", _originalId),
                new XElement("Consumed", _consumedId),
				_sourceQuality.HasValue ? new XElement("SourceQuality", (int)_sourceQuality.Value) : null,
                new XElement("Weight", Weight)
            );
        }

        public void FinaliseLoadTimeTasks()
        {
            ConsumedInput?.FinaliseLoadTimeTasks();

        }

        public double Weight { get; set; }

        private readonly ItemQuality? _sourceQuality;
        private readonly long _consumedId;

        public ItemQuality InputQuality => _sourceQuality ?? ConsumedInput?.Quality ?? ItemQuality.Standard;

        public IPerceivable Perceivable => (IPerceivable)ConsumedInput ?? new PerceivableGroup([]);

        public IGameItem ConsumedInput { get; set; }

		private readonly long _originalId;
		private IGameItem OriginalItem { get; }

        public void ConsumeInput()
        {
            ConsumedInput = OriginalItem.DropsWholeByWeight(Weight)
                ? OriginalItem
                : OriginalItem.GetByWeight(null, Weight);
            MudSharp.Economy.Shops.ShopIngredientStock.WithdrawForCraft(ConsumedInput);
            OriginalItem.InInventoryOf?.Take(ConsumedInput);
            OriginalItem.Location?.Extract(ConsumedInput);
            OriginalItem.ContainedIn?.Take(ConsumedInput);
            IConnectable originalConnectable = ConsumedInput.GetItemType<IConnectable>();
            foreach (IGameItem attached in ConsumedInput.AttachedAndConnectedItems)
            {
                attached.GetItemType<IConnectable>()?.RawDisconnect(originalConnectable, true);
            }
        }

        public void Delete()
        {
            ConsumedInput?.Delete();
        }

        public void Quit()
        {
            ConsumedInput?.Quit();
        }
    }

    public override string InputType => "Commodity";

    public ISolid Material { get; set; }
	public long PortionItem { get; private set; }
    public ITag? CommodityPileTag { get; set; }
    public CommodityCharacteristicRequirement CharacteristicRequirements { get; } = new();

    public double Weight { get; set; }

    protected CommodityInput(Models.CraftInput input, ICraft craft, IFuturemud gameworld) : base(input, craft,
        gameworld)
    {
        XElement root = XElement.Parse(input.Definition);
        Material = Gameworld.Materials.Get(long.Parse(root.Element("Material")?.Value ?? "0"));
        CommodityPileTag = Gameworld.Tags.Get(long.Parse(root.Element("CommodityPileTag")?.Value ?? "0"));
        Weight = (double)root.Element("Weight");
        CharacteristicRequirements.LoadFromXml(root.Element("Characteristics"), Gameworld);
		PortionItem = (long?)root.Element("PortionItem") ?? 0;
    }

    protected CommodityInput(ICraft craft, IFuturemud gameworld) : base(craft, gameworld)
    {
    }

    public static void RegisterCraftInput()
    {
        CraftInputFactory.RegisterCraftInputType("Commodity",
            (input, craft, game) => new CommodityInput(input, craft, game));
        CraftInputFactory.RegisterCraftInputTypeForBuilders("commodity",
            (craft, game) => new CommodityInput(craft, game));
    }

    protected override string SaveDefinition()
    {
        return new XElement("Definition",
            new XElement("Material", Material?.Id ?? 0),
            new XElement("CommodityPileTag", CommodityPileTag?.Id ?? 0),
            new XElement("Weight", Weight),
			PortionItem == 0 ? null : new XElement("PortionItem", PortionItem),
            CharacteristicRequirements.SaveToXml()
        ).ToString();
    }

    public override bool IsValid()
    {
		return Material != null && double.IsFinite(Weight) && Weight > 0.0 &&
		       (PortionItem == 0 || ValidPortion);
    }

	private bool ValidPortion => CharacteristicRequirements.IsWildcard && CommodityPileTag is null &&
		FoodPortion.Suitable(Gameworld.ItemProtos.Get(PortionItem), Weight) &&
		!Craft.FailProducts.Any() && Craft.Products.ToList() is [var output] &&
		(output is CookedFoodProduct cooked ? cooked.CanUsePortion(Id) :
			output is LiquidProduct { Quantity: 1 } ||
			output is SimpleProduct { Quantity: 1 } && output.GetType() == typeof(SimpleProduct));

	public override bool RefersToItemProto(long id) => PortionItem != 0 && id == PortionItem;

	private string PortionDescription => PortionItem == 0 ? "" :
		$" or a weighed portion of {Gameworld.ItemProtos.Get(PortionItem)?.ShortDescription ?? "an unspecified food"}";

    public override string WhyNotValid()
    {
        if (Material == null)
        {
            return "You must first set a material for this input to consume.";
        }

        if (Weight <= 0.0 || !double.IsFinite(Weight))
        {
            return "You must set a positive weight of material for this input to consume.";
        }

		if (PortionItem != 0 && !ValidPortion)
			return "Use an untagged, unrestricted material with a large enough non-stackable food, one simple, food or liquid output and no failure products. Include the portion once in the food ingredients.";
        throw new ApplicationException("Unknown WhyNotValid reason in CommodityInput.");
    }

    public override string Name
    {
        get
        {
            if (Material == null)
            {
                return "An unspecified amount of an unspecified material".Colour(Telnet.Red);
            }

            return
                $"{Gameworld.UnitManager.DescribeExact(Weight, Framework.Units.UnitType.Mass, DummyAccount.Instance).Colour(Telnet.Green)} of {Material.Name.Colour(Material.ResidueColour)}{(CommodityPileTag is not null ? $" {CommodityPileTag.Name.Pluralise().ColourName()}" : "")} {CharacteristicRequirements.Describe()}{PortionDescription}";
        }
    }

    public override string HowSeen(IPerceiver voyeur)
    {
        if (Material == null)
        {
            return "An unspecified amount of an unspecified material".Colour(Telnet.Red);
        }

        return
            $"{Gameworld.UnitManager.DescribeExact(Weight, Framework.Units.UnitType.Mass, voyeur).Colour(Telnet.Green)} of {Material.Name.Colour(Material.ResidueColour)}{(CommodityPileTag is not null ? $" {CommodityPileTag.Name.Pluralise().ColourName()}" : "")} {CharacteristicRequirements.Describe()}{PortionDescription}";
    }

    private bool MatchesCommodityTag(ICommodity item)
    {
        return (CommodityPileTag is null && item.Tag is null) ||
               (item.Tag?.IsA(CommodityPileTag) == true);
    }

    public override IEnumerable<IPerceivable> ScoutInput(ICharacter character)
    {
		return ScoutInput(character, null);
	}

	internal IEnumerable<IPerceivable> ScoutInput(ICharacter worker, CraftEmploymentSelection? selection)
	{
		var items = ConsumableItems(worker).ToList();
		var ordinary = items.Where(IsInput).Where(x => PortionItem == 0 || worker.CanReachItem(x).Truth);
		if (PortionItem == 0) return ordinary;
		return ordinary.Cast<IPerceivable>().Concat(FoodRemnants.Scout(this, Craft, worker, items, selection));
    }

    public override bool IsInput(IPerceivable item)
    {
		if (item is not IGameItem gi || PortionItem != 0 && gi.IsInProtectedCustody) return false;
		if (PortionItem != 0 && gi.Prototype.Id == PortionItem) return FoodPortion.CanCut(gi, Weight);

		return gi.GetItemType<ICommodity>() is ICommodity ic &&
               ic.Material == Material &&
               (PortionItem == 0 || ic.SpoilageTime is null || ic.SpoilageTime > DateTime.UtcNow) &&
               MatchesCommodityTag(ic) &&
               CharacteristicRequirements.Matches(ic) &&
               ic.Weight >= Weight && GameItem.CanTransferWeight(ic.Weight, Weight);
    }

    public override void UseInput(IPerceivable item, ICraftInputData data)
    {
		data.Delete();
    }

    public override double ScoreInputDesirability(IPerceivable item)
    {
        return item is FoodRemnants ? 0.9 : 1.0;
    }

    public override ICraftInputData ReserveInput(IPerceivable input)
    {
		if (PortionItem != 0 && input is GameItem source && source.Prototype.Id == PortionItem)
			return new FoodPortion(source, Weight);

        return new CommodityInputData((IGameItem)input, Weight);
    }

    public override ICraftInputData LoadDataFromXml(XElement root, IFuturemud gameworld)
    {
		return root.Element("FoodPortion") is not null
			? new FoodPortion(root, gameworld)
			: new CommodityInputData(root, gameworld);
    }

    protected override string BuildingHelpString =>
        @"You can use the following options with this input type:

	#3quality <weighting>#0 - sets the weighting of this input in determining overall quality
	#3material <material>#0 - sets the target material
	#3portion <item>|none#0 - also accept this prepared food by weight
	#3piletag <tag>|none#0 - sets or clears the commodity tag the pile must have
	#3characteristic any|none|<definition> any|<definition> <value>|<definition> remove#0 - sets commodity characteristic requirements
	#3weight <weight>#0 - sets the required weight of material";

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
			case "portion":
				var name = command.SafeRemainingArgument;
				if (name.EqualTo("none")) PortionItem = 0;
				else
				{
					var proto = Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(name);
					if (!FoodPortion.Suitable(proto, Weight))
					{
						actor.Send("Which non-stackable prepared food should supply this weight?");
						return false;
					}

					PortionItem = proto.Id;
				}

				InputChanged = true;
				actor.Send(PortionItem == 0 ? "This input will only take a commodity." : "This food can also supply the input by weight.");
				return true;
            case "tag":
            case "piletag":
                return BuildingCommandTag(actor, command);
            case "material":
                return BuildingCommandMaterial(actor, command);
            case "characteristic":
            case "characteristics":
            case "char":
            case "variable":
            case "var":
                return CharacteristicRequirements.BuildingCommand(actor, command, "craft input", () => InputChanged = true);
            case "weight":
            case "amount":
            case "quantity":
                return BuildingCommandQuantity(actor, command);
            default:
                return base.BuildingCommand(actor, command);
        }
    }

    private bool BuildingCommandTag(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which secondary tag did you want this input to require commodity piles to have?");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("none"))
        {
            CommodityPileTag = null;
            InputChanged = true;
            actor.OutputHandler.Send("This craft input will now require un-tagged raw commodity piles.");
            return true;
        }

        List<ITag> matchedtags = actor.Gameworld.Tags.FindMatchingTags(command.SafeRemainingArgument);
        if (matchedtags.Count == 0)
        {
            actor.OutputHandler.Send("There is no such tag.");
            return false;
        }

        if (matchedtags.Count > 1)
        {
            actor.OutputHandler.Send(
                $@"Your text matched multiple tags. Please specify one of the following tags:

{matchedtags.Select(x => $"\t[{x.Id.ToString("N0", actor)}] {x.FullName.ColourName()}").ListToLines()}");
            return false;
        }

        ITag tag = matchedtags.Single();
        CommodityPileTag = tag;
        InputChanged = true;
        actor.OutputHandler.Send(
            $"This input now requires commodities with a secondary tag of {tag.FullName.Colour(Telnet.Cyan)}.");
        return true;
    }

    private bool BuildingCommandQuantity(ICharacter actor, StringStack command)
    {
        if (Material == null)
        {
            actor.OutputHandler.Send("You must first set a material before you set a weight.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How much of the material do you want this input to consume?");
            return false;
        }

        double amount = Gameworld.UnitManager.GetBaseUnits(command.SafeRemainingArgument, Framework.Units.UnitType.Mass,
            out bool success);
        if (!success)
        {
            actor.OutputHandler.Send("That is not a valid weight.");
            return false;
        }

        Weight = amount;
        InputChanged = true;
        actor.OutputHandler.Send(
            $"This input will now consume {Gameworld.UnitManager.DescribeExact(Weight, Framework.Units.UnitType.Mass, actor).Colour(Telnet.Green)} of {Material.Name.Colour(Material.ResidueColour)}.");
        return true;
    }

    private bool BuildingCommandMaterial(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which material did you want this input to consume?");
            return false;
        }

        ISolid material = long.TryParse(command.PopSpeech(), out long value)
            ? Gameworld.Materials.Get(value)
            : Gameworld.Materials.GetByName(command.Last);
        if (material == null)
        {
            actor.OutputHandler.Send("There is no such material.");
            return false;
        }

        Material = material;
        InputChanged = true;
        actor.OutputHandler.Send(
            $"This input will now consume the {Material.Name.Colour(Material.ResidueColour)} material.");
        return true;
    }

    public bool DeterminesVariable(ICharacteristicDefinition definition)
    {
        return CharacteristicRequirements.DeterminesVariable(definition);
    }

    public ICharacteristicValue GetValueForVariable(ICharacteristicDefinition definition, ICraftInputData data)
    {
		if (data is not CommodityInputData pile) return null;
		var commodity = pile.ConsumedInput.GetItemType<ICommodity>();
        return commodity is null ? null : CharacteristicRequirements.GetValueForVariable(definition, commodity);
    }
}
