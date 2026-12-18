using MudSharp.Body.Position;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;
using MudSharp.Work.Crafts;

namespace MudSharp.GameItems.Components;

public class ActiveCraftGameItemComponent : GameItemComponent, IActiveCraftGameItemComponent
{
    protected ActiveCraftGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    public Dictionary<ICraftInput, (IPerceivable Input, ICraftInputData Data)> ConsumedInputs { get; } = new();
    public Dictionary<ICraftProduct, ICraftProductData> ProducedProducts { get; } = new();
    public Dictionary<ICraftTool, (ItemQuality Quality, double Weight)> UsedToolQualities { get; } = new();

    public Outcome QualityCheckOutcome { get; set; } = Outcome.NotTested;

    public ICraft Craft { get; set; }

    public long? BoundRoomId { get; set; }
    private int _phase = 1;

    public int Phase
    {
        get => _phase;
        set
        {
            _phase = value;
            Changed = true;
        }
    }

    private bool _hasFailed;

    public bool HasFailed
    {
        get => _hasFailed;
        set
        {
            _hasFailed = value;
            Changed = true;
        }
    }

    private Outcome _checkOutcome = Outcome.NotTested;

    public Outcome CheckOutcome
    {
        get => _checkOutcome;
        set
        {
            _checkOutcome = value;
            Changed = true;
        }
    }

    public bool HasFinished { get; private set; }

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (ActiveCraftGameItemComponentProto)newProto;
    }

    public override void Delete()
    {
        if (!HasFinished)
        {
            foreach (KeyValuePair<ICraftProduct, ICraftProductData> item in ProducedProducts)
            {
                item.Value.Delete();
            }
        }

        foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> item in ConsumedInputs)
        {
            item.Value.Data.Delete();
        }
    }

    public override void Quit()
    {
        foreach (KeyValuePair<ICraftProduct, ICraftProductData> item in ProducedProducts.ToArray())
        {
            item.Value.Quit();
        }

        foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> item in ConsumedInputs.ToArray())
        {
            item.Value.Data.Quit();
        }
    }

    #region Constructors

    public ActiveCraftGameItemComponent(ActiveCraftGameItemComponentProto proto, IGameItem parent,
        bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public ActiveCraftGameItemComponent(MudSharp.Models.GameItemComponent component,
        ActiveCraftGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public ActiveCraftGameItemComponent(ActiveCraftGameItemComponent rhs, IGameItem newParent, bool temporary = false) :
        base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
        Craft = rhs.Craft;
        BoundRoomId = rhs.BoundRoomId;
        _phase = rhs.Phase;
        _checkOutcome = rhs._checkOutcome;
        _hasFailed = rhs._hasFailed;
        foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> input in rhs.ConsumedInputs)
        {
            ICraftInputData data = input.Key.LoadDataFromXml(input.Value.Data.SaveToXml(), Gameworld);
            ConsumedInputs[input.Key] = (data.Perceivable, data);
        }
    }

    protected void LoadFromXml(XElement root)
    {
        int revision = int.Parse(root.Element("CraftRevision")?.Value ?? "-1");
        if (revision >= 0)
        {
            Craft = Gameworld.Crafts.Get(long.Parse(root.Element("Craft").Value), revision);
        }
        else
        {
            Craft = Gameworld.Crafts.Get(long.Parse(root.Element("Craft").Value));
        }

        BoundRoomId = long.TryParse(root.Element("BoundRoomId")?.Value, out var roomId) ? roomId : null;
        _phase = int.Parse(root.Element("Phase").Value);
        foreach (XElement item in root.Element("Consumed").Elements())
        {
            ICraftInput input = Craft.Inputs.First(x => x.Id == long.Parse(item.Attribute("inputid").Value));
            XElement data = item.Element("Data") ?? item.Element("Input");
            if (data != null)
            {
                ICraftInputData loadedData = input.LoadDataFromXml(data, Gameworld);
                ConsumedInputs[input] = (loadedData.Perceivable, loadedData);
            }
        }

        XElement element = root.Element("CheckOutcome");
        if (element != null)
        {
            _checkOutcome = (Outcome)int.Parse(element.Value);
        }

        XElement failedElement = root.Element("HasFailed");
        _hasFailed = failedElement != null
            ? bool.Parse(failedElement.Value)
            : _checkOutcome != Outcome.NotTested && _checkOutcome != Outcome.None && Craft.FailThreshold >= _checkOutcome;
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new ActiveCraftGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("Craft", Craft.Id),
            new XElement("CraftRevision", Craft.RevisionNumber),
            new XElement("Phase", Phase),
            BoundRoomId.HasValue ? new XElement("BoundRoomId", BoundRoomId.Value) : null,
            new XElement("CheckOutcome", (int)CheckOutcome),
            new XElement("HasFailed", HasFailed),
            new XElement("Consumed",
                from item in ConsumedInputs
                select new XElement("Input",
                    new XAttribute("inputid", item.Key.Id),
                    item.Value.Data?.SaveToXml() ?? new XElement("NoData")
                )
            )).ToString();
    }

    #endregion

    #region Overrides of GameItemComponent

    /// <summary>
    ///     This property indicates whether this IGameItemComponent acts as a decorator for the IGameItem's description
    /// </summary>
    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Short || type == DescriptionType.Full;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        if (type == DescriptionType.Short)
        {
            return Craft.ActiveCraftItemSDesc;
        }

        if (type == DescriptionType.Full)
        {
            return
                $"This item is {Craft.ActiveCraftItemSDesc.Colour(Telnet.Green)}, and represents a craft in progress; specifically, the craft {Craft.Name.Colour(Telnet.Green)}. This craft is current at phase {Phase} of {Craft.LastPhase}. It has consumed {ConsumedInputs.Values.Select(x => x.Data.Perceivable.HowSeen(voyeur)).ListToString().IfEmpty("nothing".Colour(Telnet.Green))}. It has produced {ProducedProducts.Values.Select(x => x.Perceivable.HowSeen(voyeur)).ListToString().IfEmpty("nothing".Colour(Telnet.Green))}.";
        }

        return base.Decorate(voyeur, name, description, type, colour, flags);
    }

    #endregion

    public void CraftWasInterrupted()
    {
        // Probably do nothing for now
    }

    public void ReleaseItems(IRoom location, RoomLayer layer) => ReleaseItems(location, layer, null);

    private void ReleaseItems(IRoom location, RoomLayer layer, List<IGameItem> released)
    {
        foreach (KeyValuePair<ICraftProduct, ICraftProductData> item in ProducedProducts.ToList())
        {
            if (released is not null && item.Value is ICraftProductDataWithItems products)
            {
                released.AddRange(products.Products);
                products.ReleaseProducts(Parent, location, layer, newStack: true);
            }
            else
            {
                item.Value.ReleaseProducts(Parent, location, layer);
            }
        }

        foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> item in ConsumedInputs.ToList())
        {
            if (item.Value.Data is ICraftInputDataWithItems icidwi)
            {
                  icidwi.ReleaseItemsAtCraftCompletion(Parent, location, layer);
            }
        }

        ProducedProducts.Clear();
    }

    public bool GameItemIsPartOfCraft(IGameItem item)
    {
        foreach (KeyValuePair<ICraftProduct, ICraftProductData> product in ProducedProducts)
        {
            if (product.Value is not ICraftProductDataWithItems icpdwi)
            {
                continue;
            }

            if (icpdwi.Products.Contains(item))
            {
                return true;
            }
        }

        foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> input in ConsumedInputs)
        {
            if (input.Value.Data is not ICraftInputDataWithItems icidwi)
            {
                continue;
            }

            if (icidwi.ConsumedItems.Contains(item))
            {
                return true;
            }
        }

        return false;
    }

    public (bool Success, bool Finished) DoNextPhase(IActiveCraftEffect effect)
    {
        if (Craft.HandleCraftPhase(effect.CharacterOwner, effect, this, Phase))
        {
            if (Phase++ < Craft.LastPhase)
            {
                Changed = true;
                return (true, false);
            }
            else
            {
                if (!HasFailed)
                {
                    foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> input in ConsumedInputs)
                    {
                        if (input.Key is ICraftInputOnSuccessfulCompletion completionInput)
                        {
                            completionInput.CompleteInput(input.Value.Input, input.Value.Data);
                        }
                    }
                }

                var notify = effect.OnProductsReleased;
                var released = notify is null ? null : new List<IGameItem>();
                ReleaseItems(effect.CharacterOwner.Location, effect.CharacterOwner.RoomLayer, released);
                HasFinished = true;
                try
                {
                    Craft.OnUseProgComplete?.Execute(effect.CharacterOwner);
                }
                finally
                {
                    notify?.Invoke(released);
                }

                return (true, true);
            }
        }

        effect.CancelEffect();
        return (false, false);
    }

    #region Overrides of GameItemComponent

    public override void FinaliseLoad()
    {
        foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> input in ConsumedInputs.ToArray())
        {
            input.Value.Data.FinaliseLoadTimeTasks();
        }
    }

    #endregion
}
