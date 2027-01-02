using MudSharp.Construction;
using MudSharp.GameItems;
using MudSharp.Form.Shape;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.Economy.Employment;

namespace MudSharp.Work.Crafts.Inputs;

public class ConditionRepairInput : BaseInput, ICraftInputOnSuccessfulCompletion
{
    public override string InputType => "ConditionRepair";
    public ITag TargetTag { get; set; }
    public double RepairAmount { get; set; }
	public long? TargetItemId { get; private set; }
	public override bool RefersToItemProto(long id) => TargetItemId == id;

    public override bool RefersToTag(ITag tag)
    {
        return TargetTag?.IsA(tag) == true;
    }

    protected ConditionRepairInput(Models.CraftInput input, ICraft craft, IFuturemud gameworld) : base(input, craft, gameworld)
    {
        XElement root = XElement.Parse(input.Definition);
        TargetTag = gameworld.Tags.Get(long.Parse(root.Element("TargetTagId").Value));
        RepairAmount = (double)root.Element("RepairAmount");
		TargetItemId = (long?)root.Element("TargetItemId");
    }

    protected ConditionRepairInput(ICraft craft, IFuturemud gameworld) : base(craft, gameworld)
    {
        RepairAmount = 1.0;
    }

    public static void RegisterCraftInput()
    {
        CraftInputFactory.RegisterCraftInputType("ConditionRepair", (input, craft, game) => new ConditionRepairInput(input, craft, game));
        CraftInputFactory.RegisterCraftInputTypeForBuilders("repair", (craft, game) => new ConditionRepairInput(craft, game));
    }

    protected override string SaveDefinition()
    {
        return new XElement("Definition",
            new XElement("TargetTagId", TargetTag?.Id ?? 0),
			TargetItemId is { } id ? new XElement("TargetItemId", id) : null,
            new XElement("RepairAmount", RepairAmount)
        ).ToString();
    }

    #region Building
    protected override string BuildingHelpString =>
        @"You can use the following options with this input type:

	#3quality <weighting>#0 - sets the weighting of this input in determining overall quality
	#3tag <id|name>#0 - sets the tag required
	#3prototype <id|name|none>#0 - optionally narrow the target to a single prototype
	#3repair <percentage>#0 - sets how much condition is restored";

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "tag":
            case "item":
                return BuildingCommandTag(actor, command);
			case "prototype":
			case "proto":
				var argument = command.SafeRemainingArgument;
				var proto = Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(argument);
				if (proto is null && !argument.EqualTo("none"))
				{
					actor.Send("Specify a prototype or use " + "none".ColourCommand() + " to remove the restriction.");
					return false;
				}

				TargetItemId = argument.EqualTo("none") ? null : proto.Id;
				InputChanged = true;
				actor.Send(TargetItemId.HasValue
					? $"Repair is restricted to {proto.ShortDescription.ColourObject()} in addition to the tag."
					: "Repair can target any item with the required tag.");
				return true;
            case "repair":
            case "repairamount":
            case "amount":
                return BuildingCommandRepairAmount(actor, command);
            default:
                return base.BuildingCommand(actor, command);
        }
    }

    private bool BuildingCommandTag(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which tag do you want items to have to satisfy this input?");
            return false;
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
                $"Your text matched multiple tags. Please specify one of the following tags:\n\n{matchedtags.Select(x => $"\t[{x.Id.ToString("N0", actor)}] {x.FullName.ColourName()}").ListToLines()}");
            return false;
        }

        ITag tag = matchedtags.Single();

        TargetTag = tag;
        InputChanged = true;
        actor.OutputHandler.Send($"This input will now target items with the {tag.FullName.Colour(Telnet.Cyan)} tag.");
        return true;
    }

    private bool BuildingCommandRepairAmount(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a percentage.");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParsePercentage(actor.Account.Culture, out double value))
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid percentage.");
            return false;
        }

        value = Math.Clamp(value, 0.0, 1.0);

        RepairAmount = value;
        InputChanged = true;
        actor.OutputHandler.Send($"This input will now repair {value.ToStringP2Colour(actor)} condition on the linked item.");
        return true;
    }

    public override bool IsValid()
    {
		return TargetTag is not null && RepairAmount is > 0 and <= 1 &&
		       (TargetItemId is null || Gameworld.ItemProtos.Get(TargetItemId.Value) is not null);
    }

    public override string WhyNotValid()
    {
		return "Set a target tag, a valid optional prototype and a repair percentage above zero and at most 100%.";
    }
    #endregion

    #region Implementation of ICraftInput
    public override string Name
    {
        get
        {
            if (TargetTag == null)
            {
                return $"{RepairAmount.ToString("P2").ColourValue()} repair of an item with {"an unspecified tag".Colour(Telnet.Red)}";
            }

            return $"{RepairAmount.ToString("P2").ColourValue()} repair of an item with the {TargetTag.FullName.Colour(Telnet.Cyan)} tag" + PrototypeDescription(null);
        }
    }

    public override string HowSeen(IPerceiver voyeur)
    {
        if (TargetTag == null)
        {
            return $"{RepairAmount.ToString("P2").ColourValue()} repair of an item with {"an unspecified tag".Colour(Telnet.Red)}";
        }

        return $"{RepairAmount.ToString("P2").ColourValue()} repair of an item with the {TargetTag.FullName.Colour(Telnet.Cyan)} tag" + PrototypeDescription(voyeur);
    }

	private string PrototypeDescription(IPerceiver voyeur)
	{
		if (TargetItemId is not { } id) return string.Empty;
		var (text, showId) = DescribeInputPrototype(id, voyeur, "unknown prototype");
		return showId ? $" ({text} #{id.ToString("N0", voyeur)})" : $" ({text})";
	}

	public override IEnumerable<IPerceivable> ScoutInput(ICharacter character) =>
		character.DeepContextualItems.Except(character.Body.WornItems).Where(x => IsInputForActor(x, character)).ToList();

    public override bool IsRecognisedFor(IPerceivable item, ICharacter actor) =>
        item is IGameItem gi && gi.IsCraftTag(actor, TargetTag);

    public override bool IsInputForActor(IPerceivable item, ICharacter actor) =>
        IsRecognisedFor(item, actor) && item is IGameItem gi &&
        (!TargetItemId.HasValue || gi.Prototype.Id == TargetItemId) && gi.Condition < 1.0;

    public override bool IsInput(IPerceivable item)
    {
        return item is IGameItem gi &&
               (!TargetItemId.HasValue || gi.Prototype.Id == TargetItemId) &&
               gi.Tags.Any(x => x.IsA(TargetTag)) &&
               gi.Condition < 1.0;
    }

    public override double ScoreInputDesirability(IPerceivable item)
    {
        return item is IGameItem gi
            ? (1.0 - gi.Condition)
            : 0.0;
    }

    public override void UseInput(IPerceivable item, ICraftInputData data)
    {
        CompleteInput(item, data);
    }

    public void CompleteInput(IPerceivable item, ICraftInputData data, ICharacter actor = null)
    {
		if (data is EquipmentRepairData equipment)
		{
			equipment.Apply(RepairAmount);
			return;
		}

        if (data is not NonDeletingItemInputData repairData || repairData.RepairApplied)
        {
            return;
        }

        repairData.RepairApplied = true;
        foreach (IGameItem gameItem in repairData.ConsumedItems)
        {
            gameItem.Condition = Math.Min(1.0, gameItem.Condition + RepairAmount);
        }
    }

    public override ICraftInputData ReserveInput(IPerceivable input)
    {
		var item = (IGameItem)input;
		if (EmploymentEquipmentRegister.Registered(item))
		{
			SpellOwnedItemValuePolicy.RequireOrdinaryValue(item, "equipment maintenance");
			return new EquipmentRepairData(item.Gameworld, item.Id, item.Quality);
		}

		return new NonDeletingItemInputData([item]);
    }

    public override ICraftInputData LoadDataFromXml(XElement root, IFuturemud gameworld)
    {
		return root.Element("EquipmentId") is { } id
			? new EquipmentRepairData(gameworld, (long)id, (ItemQuality)(int)root.Element("Quality"))
			{
				Applied = (bool?)root.Element("RepairApplied") == true
			}
			: new NonDeletingItemInputData(root, gameworld);
    }

    #endregion

	// The register controls custody. The workpiece owns only the reference,
	// so deleting or cancelling it cannot delete a signed-out tool or an installed station.
	internal sealed class EquipmentRepairData(IFuturemud world, long itemId, ItemQuality quality) : ICraftInputData
	{
		internal bool Applied { get; set; }
		internal IGameItem Target => world.Items.Get(itemId);
		public IPerceivable Perceivable => (IPerceivable)Target ?? new PerceivableGroup([]);
		public ItemQuality InputQuality => quality;

		public XElement SaveToXml() => new("Data", new XElement("EquipmentId", itemId),
			new XElement("Quality", (int)quality), new XElement("RepairApplied", Applied));

		internal bool Available(ICharacter actor, ICraftInput input, CraftEmploymentSelection selection) =>
			Target is { Deleted: false, Destroyed: false } target && EmploymentEquipmentRegister.Registered(target) &&
			CraftEmploymentSelection.PermitsInput(actor, input, target, selection) &&
			(Applied || input.IsInputForActor(target, actor));

		internal void Apply(double amount)
		{
			if (Applied || Target is not { } target || !EmploymentEquipmentRegister.Registered(target)) return;
			target.Condition = Math.Min(1.0, target.Condition + amount);
			Applied = true;
		}

		public void FinaliseLoadTimeTasks() { }
		public void Delete() { }
		public void Quit() { }
	}

    internal class NonDeletingItemInputData : ICraftInputDataWithItems
    {
        public NonDeletingItemInputData(XElement root, IFuturemud gameworld)
        {
            RepairApplied = bool.TryParse(root.Element("RepairApplied")?.Value, out var repairApplied) && repairApplied;
            foreach (XElement element in root.Element("ConsumedItems").Elements())
            {
                IGameItem item = gameworld.TryGetItem(long.Parse(element.Value));
                ConsumedItems.Add(item);
            }

            ConsumedGroup = new PerceivableGroup(ConsumedItems);
        }

        public NonDeletingItemInputData(IEnumerable<IGameItem> items)
        {
            ConsumeInput(items);
        }

        public XElement SaveToXml()
        {
            return new XElement("Data",
                new XElement("RepairApplied", RepairApplied),
                new XElement("ConsumedItems",
                    from item in ConsumedItems
                    select new XElement("ConsumedItem", item.Id)
                )
            );
        }

        public void ReleaseItemsAtCraftCompletion(IRoom location, RoomLayer layer)
        {
            foreach (IGameItem item in ConsumedItems)
            {
                item.RoomLayer = layer;
                location.Insert(item);
                item.Login();
            }

            ConsumedItems.Clear();
        }

        public void ReleaseItemsAtCraftCompletion(ILocateable source, IRoom location, RoomLayer layer)
        {
            foreach (IGameItem item in ConsumedItems)
            {
                item.RoomLayer = layer;
                item.InsertAtSource(source);
                item.Login();
            }

            ConsumedItems.Clear();
        }

        public void FinaliseLoadTimeTasks()
        {
            foreach (IGameItem item in ConsumedItems)
            {
                item.FinaliseLoadTimeTasks();
            }
        }

        public void ConsumeInput(IEnumerable<IGameItem> items)
        {
			var candidates = items.ToArray();
			foreach (var candidate in candidates) SpellOwnedItemValuePolicy.RequireOrdinaryValue(candidate, "craft repair input reservation");
            foreach (IGameItem item in candidates)
            {
                IGameItem target = item;
                item.InInventoryOf?.Take(target);
                item.Location?.Extract(target);
                item.ContainedIn?.Take(target);
                IConnectable connectable = target.GetItemType<IConnectable>();
                foreach (IGameItem attached in target.AttachedAndConnectedItems)
                {
                    attached.GetItemType<IConnectable>()?.RawDisconnect(connectable, true);
                }

                ConsumedItems.Add(target);
                item.Quit();
            }

            ConsumedGroup = new PerceivableGroup(ConsumedItems);
        }

        public ItemQuality InputQuality =>
            ConsumedItems.Select(x => (x.Quality, (double)x.Quantity)).GetNetQuality();

        public IPerceivable Perceivable => ConsumedGroup;

        public List<IGameItem> ConsumedItems { get; } = new();

        public bool RepairApplied { get; set; }

        IEnumerable<IGameItem> ICraftInputDataWithItems.ConsumedItems => ConsumedItems;

        public PerceivableGroup ConsumedGroup { get; set; }

        public void Delete()
        {
            foreach (IGameItem item in ConsumedItems.ToList())
            {
                item.Delete();
            }
        }

        public void Quit()
        {
            foreach (IGameItem item in ConsumedItems.ToList())
            {
                item.Quit();
            }
        }
    }
}
