using MudSharp.Body.Position;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;
using MudSharp.Work;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;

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
	public long? CraftArgumentAuthorId { get; private set; }
	public bool HasInvalidCraftArguments { get; private set; }
	public IReadOnlyDictionary<string, CraftArgumentValue> CraftArguments { get; private set; } =
		new Dictionary<string, CraftArgumentValue>(StringComparer.OrdinalIgnoreCase);
	internal void SetCraftArguments(IReadOnlyDictionary<string, CraftArgumentValue> arguments, long? authorId)
	{
		CraftArguments = arguments;
		CraftArgumentAuthorId = authorId;
		Changed = true;
	}

    public long? BoundRoomId { get; set; }
	internal Guid? EmploymentTaskId { get; set; }
	internal CraftEmploymentSelection EmploymentSelection { get; set; }
	internal long? GraveTargetId { get; set; }
	internal bool GraveIllicit { get; set; }
	internal long? GraveIllicitWorkerId { get; set; }
	private readonly HashSet<long> _completedProducts = new();
	internal bool AwaitingRelease { get; private set; }
	internal bool FinalPhasePending { get; private set; }
	internal bool PhaseInProgress { get; private set; }
	internal TimeSpan PendingPhaseDuration { get; private set; }
	private readonly List<(long ToolId, long ItemId, int Phase)> _graveTools = new();
	internal IReadOnlyList<(long ToolId, long ItemId, int Phase)> GraveTools => _graveTools;
	internal void RecordGraveTools(int phase, IEnumerable<(long ToolId, long ItemId)> tools)
	{
		foreach (var (toolId, itemId) in tools)
		{
			_graveTools.RemoveAll(x => x.ToolId == toolId);
			_graveTools.Add((toolId, itemId, phase));
		}
		Changed = true;
	}
	private readonly HashSet<long> _completedInputs = new();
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
		CraftArguments = rhs.CraftArguments.ToDictionary(x => x.Key,
			x => x.Value with { Data = x.Value.Data is null ? null : new XElement(x.Value.Data) }, StringComparer.OrdinalIgnoreCase);
		CraftArgumentAuthorId = rhs.CraftArgumentAuthorId;
		HasInvalidCraftArguments = rhs.HasInvalidCraftArguments;
        BoundRoomId = rhs.BoundRoomId;
		EmploymentTaskId = rhs.EmploymentTaskId;
		GraveTargetId = rhs.GraveTargetId;
		GraveIllicit = rhs.GraveIllicit;
		GraveIllicitWorkerId = rhs.GraveIllicitWorkerId;
		_completedProducts.UnionWith(rhs._completedProducts);
		AwaitingRelease = rhs.AwaitingRelease;
		FinalPhasePending = rhs.FinalPhasePending;
		PhaseInProgress = rhs.PhaseInProgress;
		PendingPhaseDuration = rhs.PendingPhaseDuration;
		_graveTools.AddRange(rhs._graveTools);
		_completedInputs.UnionWith(rhs._completedInputs);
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
		HasInvalidCraftArguments = !CraftArgumentService.TryLoad(root.Element("CraftArguments"), out var arguments, out var authorId);
		CraftArguments = arguments;
		CraftArgumentAuthorId = authorId;
		EmploymentTaskId = Guid.TryParse(root.Element("EmploymentTask")?.Value, out var taskId) ? taskId : null;
		GraveTargetId = (long?)root.Element("GraveTargetId");
		GraveIllicit = (bool?)root.Element("GraveIllicit") ?? false;
		GraveIllicitWorkerId = (long?)root.Element("GraveIllicitWorkerId");
		foreach (var id in root.Elements("CompletedProduct")) _completedProducts.Add((long)id);
		AwaitingRelease = (bool?)root.Element("AwaitingRelease") ?? false;
		FinalPhasePending = (bool?)root.Element("FinalPhasePending") ?? false;
		PhaseInProgress = (bool?)root.Element("PhaseInProgress") ?? FinalPhasePending;
		PendingPhaseDuration = TimeSpan.FromTicks((long?)root.Element("PendingPhaseTicks") ?? 0);
		foreach (var tool in root.Elements("GraveTool"))
			_graveTools.Add(((long)tool.Attribute("tool")!, (long)tool.Attribute("item")!, (int)tool.Attribute("phase")!));
		foreach (var id in root.Elements("CompletedInput"))
			_completedInputs.Add((long)id);
		foreach (var stored in root.Elements("Produced"))
		{
			var product = Craft.Products.Concat(Craft.FailProducts).Single(x => x.Id == (long)stored.Attribute("id"));
			ProducedProducts[product] = product.LoadDataFromXml(stored.Element("Data"), Gameworld);
		}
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
			EmploymentTaskId.HasValue ? new XElement("EmploymentTask", EmploymentTaskId.Value) : null,
			GraveTargetId.HasValue ? new XElement("GraveTargetId", GraveTargetId.Value) : null,
			GraveIllicit ? new XElement("GraveIllicit", true) : null,
			GraveIllicitWorkerId.HasValue ? new XElement("GraveIllicitWorkerId", GraveIllicitWorkerId.Value) : null,
			HasInvalidCraftArguments ? new XElement("CraftArguments", new XAttribute("invalid", true)) :
				CraftArguments.Count > 0 || CraftArgumentAuthorId.HasValue
					? CraftArgumentService.Save(CraftArguments, CraftArgumentAuthorId) : null,
			_completedProducts.Select(x => new XElement("CompletedProduct", x)),
			AwaitingRelease ? new XElement("AwaitingRelease", true) : null,
			FinalPhasePending ? new XElement("FinalPhasePending", true) : null,
			PhaseInProgress ? new XElement("PhaseInProgress", true) : null,
			PhaseInProgress ? new XElement("PendingPhaseTicks", PendingPhaseDuration.Ticks) : null,
			_graveTools.Select(x => new XElement("GraveTool", new XAttribute("tool", x.ToolId), new XAttribute("item", x.ItemId), new XAttribute("phase", x.Phase))),
			_completedInputs.Select(x => new XElement("CompletedInput", x)),
			BoundRoomId.HasValue || AwaitingRelease || CraftArguments.Count > 0
				? ProducedProducts.Select(x => new XElement("Produced", new XAttribute("id", x.Key.Id), x.Value.SaveToXml()))
				: null,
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
		EmploymentSelection = null;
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

		ReturnInputs(location, layer);
		ProducedProducts.Clear();
	}

	internal void ReturnInputs(IRoom location, RoomLayer layer)
	{
        foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> item in ConsumedInputs.ToList())
        {
            if (item.Value.Data is ICraftInputDataWithItems icidwi)
            {
                  icidwi.ReleaseItemsAtCraftCompletion(Parent, location, layer);
            }
        }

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

	internal bool HasRepairTargets(ICharacter actor) => ConsumedInputs.All(x =>
		x.Value.Data is not ConditionRepairInput.EquipmentRepairData repair ||
		repair.Available(actor, x.Key, EmploymentSelection));

    public (bool Success, bool Finished) DoNextPhase(IActiveCraftEffect effect)
    {
		if (HasFinished) return (true, true);
		var actor = effect.CharacterOwner;
		if (PhaseInProgress)
		{
			PhaseInProgress = false;
			Changed = true;
		}
		if (FinalPhasePending)
		{
			// The scheduled final phase has now elapsed. A resumed workpiece schedules
			// the full saved duration again before reaching this point.
			FinalPhasePending = false;
			AwaitingRelease = true;
			Changed = true;
		}
		if (!AwaitingRelease)
		{
			if (!Craft.HandleCraftPhase(actor, effect, this, Phase))
			{
				effect.CancelEffect();
				return (false, false);
			}
			var deferred = !HasFailed && Craft.Products.Any(x => x is ICraftProductOnSuccessfulCompletion);
			if (deferred)
			{
				PhaseInProgress = true;
				PendingPhaseDuration = effect.NextPhaseDuration;
			}
			if (Phase < Craft.LastPhase)
			{
				Phase++;
				Changed = true;
				return (true, false);
			}
			if (deferred)
			{
				FinalPhasePending = true;
				Changed = true;
				return (true, false);
			}
			AwaitingRelease = true;
			Changed = true;
		}

		// A product or input can execute game code. A hold here must never replay paid work.
		bool CanRelease()
		{
			if (!HasRepairTargets(actor))
			{
				actor.Send("The original equipment must still be in your custody or at its installed work site.");
				effect.CancelEffect();
				return false;
			}

			if (EmploymentTaskId.HasValue && EmploymentSelection?.Current(actor, EmploymentTaskId) != true)
			{
				actor.Send("The employment assignment must be reconciled before this work can be released.");
				effect.CancelEffect();
				return false;
			}

			if (Craft is MudSharp.Work.Crafts.Craft concrete &&
			    !_completedProducts.Any() && !concrete.ValidateGraveWork(actor, this, out var graveReason))
			{
				actor.Send(graveReason);
				effect.CancelEffect();
				return false;
			}
			var check = InfluenceWorkChecks.Craft(Craft, actor, false, BoundRoomId);
			if (check.Allowed) return true;
			Changed = true;
			actor.Send(check.Reason);
			effect.CancelEffect();
			return false;
		}

		if (!HasFailed)
		{
			foreach (var (input, value) in ConsumedInputs)
			{
				if (input is not ICraftInputOnSuccessfulCompletion completion || _completedInputs.Contains(input.Id)) continue;
				if (!CanRelease()) return (false, false);
				completion.CompleteInput(value.Input, value.Data, actor);
				_completedInputs.Add(input.Id);
			}
		}

		if (!CanRelease()) return (false, false);
		if (!HasFailed)
		{
			foreach (var (product, data) in ProducedProducts)
			{
				if (product is not ICraftProductOnSuccessfulCompletion completion || _completedProducts.Contains(product.Id)) continue;
				if (!CanRelease()) return (false, false);
				if (!completion.CompleteProduct(actor, this, data, out var reason))
				{
					actor.Send(reason);
					effect.CancelEffect();
					return (false, false);
				}
				_completedProducts.Add(product.Id);
				Changed = true;
			}
		}
		var notify = effect.OnProductsReleased;
		var registered = !HasFailed && !EmploymentTaskId.HasValue && Gameworld.Influences?.TracesProducts(Craft.Id) == true;
		var released = notify is null && !registered ? null : new List<IGameItem>();
		ReleaseItems(actor.Location, actor.RoomLayer, released);
		HasFinished = true;
		try
		{
			if (registered) Gameworld.Influences.RecordProducts(Craft.Id, actor, released);
			Craft.OnUseProgComplete?.Execute(actor);
		}
		finally
		{
			notify?.Invoke(released);
		}

		return (true, true);
    }

    #region Overrides of GameItemComponent

    public override void FinaliseLoad()
    {
		foreach (var data in ProducedProducts.Values) data.FinaliseLoadTimeTasks();
        foreach (KeyValuePair<ICraftInput, (IPerceivable Input, ICraftInputData Data)> input in ConsumedInputs.ToArray())
        {
            input.Value.Data.FinaliseLoadTimeTasks();
        }
    }

    #endregion
}
