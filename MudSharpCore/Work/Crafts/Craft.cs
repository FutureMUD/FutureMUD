using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Burial;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Products;
using MudSharp.Work.Crafts.Tools;
using System.Text.RegularExpressions;
using TraitExpression = MudSharp.Body.Traits.TraitExpression;

namespace MudSharp.Work.Crafts;

public partial class Craft : Framework.Revision.EditableItem, ICraft
{
    private const string DefaultQualityFormula = "5 + (outcome/3) + (variable/20)";
    private const string LegacyQualityFormulaPlaceholder = "ExpressionEngine.Expression";

    public override string FrameworkItemType => "Craft";

    public Craft(Craft rhs, IAccount newOriginator, string newName) : base(newOriginator)
    {
        Gameworld = newOriginator.Gameworld;
        _id = Gameworld.Crafts.NextID();
        _name = newName;
        Blurb = rhs.Blurb;
        ActionDescription = rhs.ActionDescription;
        ActiveCraftItemSDesc = rhs.ActiveCraftItemSDesc;
        Category = rhs.Category;
        QualityFormula = new TraitExpression(rhs.QualityFormula.OriginalFormulaText, Gameworld);
        FailThreshold = rhs.FailThreshold;
        CheckDifficulty = rhs.CheckDifficulty;
        CheckQualityWeighting = rhs.CheckQualityWeighting;
        InputQualityWeighting = rhs.InputQualityWeighting;
        ToolQualityWeighting = rhs.ToolQualityWeighting;
        FreeSkillChecks = rhs.FreeSkillChecks;
        IsPracticalCheck = rhs.IsPracticalCheck;
        Interruptable = rhs.Interruptable;
        CheckTrait = rhs.CheckTrait;
        CanUseProg = rhs.CanUseProg;
        WhyCannotUseProg = rhs.WhyCannotUseProg;
        OnUseProgCancel = rhs.OnUseProgCancel;
        OnUseProgComplete = rhs.OnUseProgComplete;
        OnUseProgStart = rhs.OnUseProgStart;
        AppearInCraftsListProg = rhs.AppearInCraftsListProg;
        FailPhase = rhs.FailPhase;
        _craftPhases.AddRange(rhs.CraftPhases.Select(x => new CraftPhase(x, this)));
        using (new FMDB())
        {
            Models.Craft dbnew = new();
            FMDB.Context.Crafts.Add(dbnew);
            dbnew.EditableItem = new Models.EditableItem();
            FMDB.Context.EditableItems.Add(dbnew.EditableItem);
            dbnew.EditableItem.BuilderDate = DateTime.UtcNow;
            dbnew.EditableItem.RevisionNumber = 0;
            dbnew.EditableItem.BuilderAccountId = newOriginator.Id;
            dbnew.EditableItem.RevisionStatus = (int)RevisionStatus.UnderDesign;

            dbnew.Id = _id;
            dbnew.RevisionNumber = 0;
            dbnew.Name = Name;
            dbnew.Blurb = Blurb;
            dbnew.ActionDescription = ActionDescription;
            dbnew.ActiveCraftItemSdesc = ActiveCraftItemSDesc;
            dbnew.Category = Category;
            dbnew.Interruptable = Interruptable;
            dbnew.ToolQualityWeighting = ToolQualityWeighting;
            dbnew.InputQualityWeighting = InputQualityWeighting;
            dbnew.CheckQualityWeighting = CheckQualityWeighting;
            dbnew.FreeSkillChecks = FreeSkillChecks;
            dbnew.FailPhase = FailPhase;
            dbnew.FailThreshold = (int)FailThreshold;
            dbnew.CheckDifficulty = (int)CheckDifficulty;
            dbnew.CheckTraitId = CheckTrait?.Id;
            dbnew.QualityFormula = QualityFormula.OriginalFormulaText;
            dbnew.AppearInCraftsListProgId = AppearInCraftsListProg?.Id;
            dbnew.CanUseProgId = CanUseProg?.Id;
            dbnew.WhyCannotUseProgId = WhyCannotUseProg?.Id;
            dbnew.OnUseProgStartId = OnUseProgStart?.Id;
            dbnew.OnUseProgCompleteId = OnUseProgComplete?.Id;
            dbnew.OnUseProgCancelId = OnUseProgCancel?.Id;

            foreach (ICraftPhase phase in _craftPhases)
            {
                dbnew.CraftPhases.Add(phase.CreateDBPhase());
            }

            Dictionary<long, Models.CraftInput> inputMap = new();
            foreach (ICraftInput input in rhs._orderedInputs)
            {
                inputMap[input.Id] = input.CreateNewRevision(dbnew);
            }

            Dictionary<long, Models.CraftTool> toolMap = new();
            foreach (ICraftTool tool in rhs._orderedTools)
            {
                toolMap[tool.Id] = tool.CreateNewRevision(dbnew);
            }
            FMDB.Context.SaveChanges();

            foreach (ICraftProduct product in rhs._orderedProducts)
            {
                product.CreateNewRevision(dbnew, false, inputMap.ToDictionary(x => x.Key, x => x.Value.Id), toolMap.ToDictionary(x => x.Key, x => x.Value.Id));
            }

            foreach (ICraftProduct product in rhs._orderedFailProducts)
            {
                product.CreateNewRevision(dbnew, true, inputMap.ToDictionary(x => x.Key, x => x.Value.Id), toolMap.ToDictionary(x => x.Key, x => x.Value.Id));
            }

            FMDB.Context.SaveChanges();

            LoadCraftChildren(dbnew);
            CalculateCraftIsValid();
        }
    }

    public Craft(Models.Craft craft, IFuturemud gameworld) : base(craft.EditableItem)
    {
        Gameworld = gameworld;
        _id = craft.Id;
        _name = craft.Name;
        RevisionNumber = craft.RevisionNumber;
        Blurb = craft.Blurb;
        Category = craft.Category.Proper();
        ActionDescription = craft.ActionDescription;
        ActiveCraftItemSDesc = craft.ActiveCraftItemSdesc;
        Interruptable = craft.Interruptable;
        ToolQualityWeighting = craft.ToolQualityWeighting;
        InputQualityWeighting = craft.InputQualityWeighting;
        CheckQualityWeighting = craft.CheckQualityWeighting;
        // Older clones could persist the expression type name instead of the formula.
        // Keep their established default quality and write the usable formula on the next save or copy.
        var qualityFormula = craft.QualityFormula == LegacyQualityFormulaPlaceholder
            ? DefaultQualityFormula
            : craft.QualityFormula;
        QualityFormula = new TraitExpression(qualityFormula, Gameworld);
        FreeSkillChecks = craft.FreeSkillChecks;
        IsPracticalCheck = craft.IsPracticalCheck;
        FailThreshold = (Outcome)craft.FailThreshold;
        CheckDifficulty = (Difficulty)craft.CheckDifficulty;
        FailPhase = craft.FailPhase;
        CheckTrait = gameworld.Traits.Get(craft.CheckTraitId ?? 0);
        AppearInCraftsListProg = gameworld.FutureProgs.Get(craft.AppearInCraftsListProgId ?? 0);
        CanUseProg = gameworld.FutureProgs.Get(craft.CanUseProgId ?? 0);
        WhyCannotUseProg = gameworld.FutureProgs.Get(craft.WhyCannotUseProgId ?? 0);
        OnUseProgStart = gameworld.FutureProgs.Get(craft.OnUseProgStartId ?? 0);
        OnUseProgComplete = gameworld.FutureProgs.Get(craft.OnUseProgCompleteId ?? 0);
        OnUseProgCancel = gameworld.FutureProgs.Get(craft.OnUseProgCancelId ?? 0);
        foreach (Models.CraftPhase phase in craft.CraftPhases.OrderBy(x => x.PhaseNumber))
        {
            _craftPhases.Add(new CraftPhase(phase, this));
        }

        LoadCraftChildren(craft);
        CalculateCraftIsValid();
    }

    private void LoadCraftChildren(Models.Craft craft)
    {
        // Multiple rows can share one stored second. Numbered phase references must also agree after a reload or clone.
        foreach (Models.CraftInput input in craft.CraftInputs)
        {
            ICraftInput newInput = CraftInputFactory.Factory.LoadInput(input, this, Gameworld);
            _inputs[newInput.Id] = newInput;
        }

        _orderedInputs.AddRange(_inputs.Values.OrderBy(x => x.OriginalAdditionTime).ThenBy(x => x.Id));

        foreach (Models.CraftTool tool in craft.CraftTools)
        {
            ICraftTool newTool = CraftToolFactory.Factory.LoadTool(tool, this, Gameworld);
            _tools[newTool.Id] = newTool;
        }

        _orderedTools.AddRange(_tools.Values.OrderBy(x => x.OriginalAdditionTime).ThenBy(x => x.Id));

        foreach (Models.CraftProduct product in craft.CraftProducts)
        {
            ICraftProduct newProduct = CraftProductFactory.Factory.LoadProduct(product, this, Gameworld);
            if (product.IsFailProduct)
            {
                _failProducts[newProduct.Id] = newProduct;
            }
            else
            {
                _products[newProduct.Id] = newProduct;
            }
        }

        _orderedProducts.AddRange(_products.Values.OrderBy(x => x.OriginalAdditionTime).ThenBy(x => x.Id));
        _orderedFailProducts.AddRange(_failProducts.Values.OrderBy(x => x.OriginalAdditionTime).ThenBy(x => x.Id));
    }

    protected override IEnumerable<IEditableRevisableItem> GetAllSameId()
    {
        return Gameworld.Crafts.GetAll(Id);
    }

    public Craft(IAccount originator) : base(originator)
    {
        Gameworld = originator.Gameworld;
        _id = Gameworld.Crafts.NextID();
        _name = "unnamed craft";
        Blurb = "This craft has no blurb";
        ActionDescription = "crafting something";
        ActiveCraftItemSDesc = "an item being crafted";
        Category = "general";
        QualityFormula = new TraitExpression(DefaultQualityFormula, Gameworld);
        FailThreshold = Outcome.MajorFail;
        CheckDifficulty = Difficulty.Normal;
        CheckQualityWeighting = 1.0;
        InputQualityWeighting = 1.0;
        ToolQualityWeighting = 1.0;
        FreeSkillChecks = 3;
        IsPracticalCheck = true;
        Interruptable = false;
        using (new FMDB())
        {
            Models.Craft dbnew = new();
            FMDB.Context.Crafts.Add(dbnew);
            dbnew.EditableItem = new Models.EditableItem();
            FMDB.Context.EditableItems.Add(dbnew.EditableItem);
            dbnew.EditableItem.BuilderDate = DateTime.UtcNow;
            dbnew.EditableItem.RevisionNumber = 0;
            dbnew.EditableItem.BuilderAccountId = originator.Id;
            dbnew.EditableItem.RevisionStatus = (int)RevisionStatus.UnderDesign;

            dbnew.Id = _id;
            dbnew.RevisionNumber = 0;
            dbnew.Name = Name;
            dbnew.Blurb = Blurb;
            dbnew.ActionDescription = ActionDescription;
            dbnew.ActiveCraftItemSdesc = ActiveCraftItemSDesc;
            dbnew.Category = Category;
            dbnew.Interruptable = Interruptable;
            dbnew.ToolQualityWeighting = ToolQualityWeighting;
            dbnew.InputQualityWeighting = InputQualityWeighting;
            dbnew.CheckQualityWeighting = CheckQualityWeighting;
            dbnew.FreeSkillChecks = FreeSkillChecks;
            dbnew.IsPracticalCheck = true;
            dbnew.FailPhase = FailPhase;
            dbnew.FailThreshold = (int)FailThreshold;
            dbnew.CheckDifficulty = (int)CheckDifficulty;
            dbnew.CheckTraitId = CheckTrait?.Id;
            dbnew.QualityFormula = QualityFormula.OriginalFormulaText;
            dbnew.AppearInCraftsListProgId = AppearInCraftsListProg?.Id;
            dbnew.CanUseProgId = CanUseProg?.Id;
            dbnew.WhyCannotUseProgId = WhyCannotUseProg?.Id;
            dbnew.OnUseProgStartId = OnUseProgStart?.Id;
            dbnew.OnUseProgCompleteId = OnUseProgComplete?.Id;
            dbnew.OnUseProgCancelId = OnUseProgCancel?.Id;

            FMDB.Context.SaveChanges();
        }
    }

    /// <summary>Tells the object to perform whatever save action it needs to do</summary>
    public override void Save()
    {
        using (new FMDB())
        {
            Models.Craft dbcraft = FMDB.Context.Crafts.Find(Id, RevisionNumber);
            if (dbcraft == null)
            {
                Changed = false;
                return;
            }

            Save(dbcraft.EditableItem);
            dbcraft.Name = Name;
            dbcraft.Blurb = Blurb;
            dbcraft.ActionDescription = ActionDescription;
            dbcraft.ActiveCraftItemSdesc = ActiveCraftItemSDesc;
            dbcraft.Category = Category.Proper();
            dbcraft.Interruptable = Interruptable;
            dbcraft.ToolQualityWeighting = ToolQualityWeighting;
            dbcraft.InputQualityWeighting = InputQualityWeighting;
            dbcraft.CheckQualityWeighting = CheckQualityWeighting;
            dbcraft.FreeSkillChecks = FreeSkillChecks;
            dbcraft.IsPracticalCheck = IsPracticalCheck;
            dbcraft.FailPhase = FailPhase;
            dbcraft.FailThreshold = (int)FailThreshold;
            dbcraft.CheckDifficulty = (int)CheckDifficulty;
            dbcraft.CheckTraitId = CheckTrait?.Id;
            dbcraft.QualityFormula = QualityFormula.OriginalFormulaText;
            dbcraft.AppearInCraftsListProgId = AppearInCraftsListProg?.Id;
            dbcraft.CanUseProgId = CanUseProg?.Id;
            dbcraft.WhyCannotUseProgId = WhyCannotUseProg?.Id;
            dbcraft.OnUseProgStartId = OnUseProgStart?.Id;
            dbcraft.OnUseProgCompleteId = OnUseProgComplete?.Id;
            dbcraft.OnUseProgCancelId = OnUseProgCancel?.Id;

            dbcraft.CraftPhases.Clear();

            foreach (ICraftPhase phase in _craftPhases)
            {
                dbcraft.CraftPhases.Add(phase.CreateDBPhase());
            }

            foreach (Models.CraftInput input in dbcraft.CraftInputs.ToList())
            {
                if (_orderedInputs.All(x => x.Id != input.Id))
                {
                    dbcraft.CraftInputs.Remove(input);
                    FMDB.Context.CraftInputs.Remove(input);
                }
            }

            foreach (Models.CraftTool tool in dbcraft.CraftTools.ToList())
            {
                if (_orderedTools.All(x => x.Id != tool.Id))
                {
                    dbcraft.CraftTools.Remove(tool);
                    FMDB.Context.CraftTools.Remove(tool);
                }
            }

            foreach (Models.CraftProduct product in dbcraft.CraftProducts.ToList())
            {
                if (_orderedProducts.All(x => x.Id != product.Id) && _orderedFailProducts.All(x => x.Id != product.Id))
                {
                    dbcraft.CraftProducts.Remove(product);
                    FMDB.Context.CraftProducts.Remove(product);
                }
            }

            FMDB.Context.SaveChanges();
        }

        Changed = false;
    }

    public ICraft Clone(IAccount originator, string newName)
    {
        return new Craft(this, originator, newName);
    }

    public string Blurb { get; set; }

    /// <summary>
    /// e.g. crafting a sword
    /// </summary>
    public string ActionDescription { get; set; }

    public string ActiveCraftItemSDesc { get; set; }

    public string Category { get; set; }

    public bool Interruptable { get; set; }

    public double ToolQualityWeighting { get; set; }
    public double InputQualityWeighting { get; set; }

    public double CheckQualityWeighting { get; set; }

    public int FreeSkillChecks { get; set; }
    public bool IsPracticalCheck { get; set; }

    private readonly Dictionary<long, ICraftTool> _tools = new();

    public IEnumerable<ICraftTool> Tools => _orderedTools;

    private readonly List<ICraftTool> _orderedTools = new();

    private readonly Dictionary<long, ICraftInput> _inputs = new();

    public IEnumerable<ICraftInput> Inputs => _orderedInputs;

    private readonly List<ICraftInput> _orderedInputs = new();

    private readonly Dictionary<long, ICraftProduct> _products = new();

    public IEnumerable<ICraftProduct> Products => _orderedProducts;

    private readonly List<ICraftProduct> _orderedProducts = new();

    private readonly Dictionary<long, ICraftProduct> _failProducts = new();

    public IEnumerable<ICraftProduct> FailProducts => _orderedFailProducts;

    private readonly List<ICraftProduct> _orderedFailProducts = new();

    public Outcome FailThreshold { get; set; }
    public ITraitDefinition CheckTrait { get; set; }
    public Difficulty CheckDifficulty { get; set; }
    public IEnumerable<string> PhaseEchoes => _craftPhases.Select(x => x.Echo);
    public IEnumerable<TimeSpan> PhaseLengths => _craftPhases.Select(x =>
        TryGetPhaseLength(x.PhaseLengthInSeconds, out var phaseLength) ? phaseLength : TimeSpan.Zero);
    public IEnumerable<string> FailPhaseEchoes => _craftPhases.Select(x => x.FailEcho);
    public int FailPhase { get; set; }
    public ITraitExpression QualityFormula { get; set; }
    public IFutureProg AppearInCraftsListProg { get; set; }
    public IFutureProg CanUseProg { get; set; }
    public IFutureProg WhyCannotUseProg { get; set; }
    public IFutureProg OnUseProgStart { get; set; }
    public IFutureProg OnUseProgComplete { get; set; }
    public IFutureProg OnUseProgCancel { get; set; }

    private readonly DictionaryWithDefault<long, int> _craftInputConsumedPhases = new();
    private readonly DictionaryWithDefault<long, int> _craftProductProducedPhases = new();
    private readonly DictionaryWithDefault<long, int> _craftFailProductProducedPhases = new();
    private readonly DictionaryWithDefault<int, HashSet<long>> _craftToolUsagePhases = new();
    private readonly DictionaryWithDefault<int, HashSet<long>> _craftToolUsageFailPhases = new();

    private static readonly Regex InputInEchoRegex = new(@"\$i(?<id>\d+)", RegexOptions.IgnoreCase);
    private static readonly Regex ToolInEchoRegex = new(@"\$t(?<id>\d+)", RegexOptions.IgnoreCase);
    private static readonly Regex ProductInEchoRegex = new(@"\$p(?<id>\d+)", RegexOptions.IgnoreCase);
    private static readonly Regex FailProductInEchoRegex = new(@"\$f(?<id>\d+)", RegexOptions.IgnoreCase);

    private ItemQuality GetReferenceQuality(ICharacter character, IActiveCraftGameItemComponent component)
    {
        if (component.QualityCheckOutcome == Outcome.NotTested)
        {
            ICheck qualityCheck = Gameworld.GetCheck(CheckType.CraftQualityCheck);
            component.QualityCheckOutcome = qualityCheck.Check(character, CheckDifficulty, CheckTrait);
        }

        Outcome outcome = component.QualityCheckOutcome;

        ItemQuality outcomeQuality = (ItemQuality)Math.Min((int)ItemQuality.Legendary,
            Math.Max(Convert.ToInt32(QualityFormula?.EvaluateWith(character, CheckTrait,
                values: [("outcome", (int)outcome)]) ?? 0), (int)ItemQuality.Terrible));
        ItemQuality netToolQuality = component.UsedToolQualities.Values.GetNetQuality();
        ItemQuality netInputQuality = component.ConsumedInputs
                                       .Select(x => (x.Value.Data.InputQuality, x.Key.InputQualityWeight))
                                       .GetNetQuality();
        ItemQuality finalQuality = new[]
        {
            (outcomeQuality, CheckQualityWeighting),
            (netToolQuality, ToolQualityWeighting),
            (netInputQuality, InputQualityWeighting)
        }.GetNetQuality();
        Gameworld.DebugMessage($@"Craft #{Id:N0} ({Name.ColourName()}) Quality Outcome

	Quality Formula: {outcomeQuality.DescribeEnum().ColourValue()}
	Tool Quality: {netToolQuality.DescribeEnum().ColourValue()}
	Input Quality: {netInputQuality.DescribeEnum().ColourValue()}
	Final Quality: {finalQuality.DescribeEnum().ColourValue()}");
        return finalQuality;
    }

	// Grave work uses the configured craft trait to determine pace and effort. Even a
	// poor result completes the work. The outcome is stored on the workpiece.
	private double GravePace(ICharacter character, IActiveCraftGameItemComponent component)
	{
		if (CheckTrait is null) return 1.0;
		if (component.CheckOutcome is Outcome.NotTested or Outcome.None)
		{
			var check = Gameworld.GetCheck(CheckType.CraftOutcomeCheck);
			component.CheckOutcome = check.Check(character, CheckDifficulty, CheckTrait,
				traitUseType: IsPracticalCheck ? TraitUseType.Practical : TraitUseType.Theoretical);
		}
		return component.CheckOutcome switch
		{
			Outcome.MajorFail => 1.75,
			Outcome.Fail => 1.50,
			Outcome.MinorFail => 1.25,
			Outcome.Pass => 0.90,
			Outcome.MajorPass => 0.80,
			_ => 1.0
		};
	}

    private Outcome HandleSkillCheck(ICharacter character, IActiveCraftGameItemComponent component)
    {
        if (CheckTrait == null)
        {
            return Outcome.NotTested;
        }

        if (component.Phase == FailPhase)
        {
            ICheck outcomeCheck = Gameworld.GetCheck(CheckType.CraftOutcomeCheck);
            CheckOutcome result = outcomeCheck.Check(character, CheckDifficulty, CheckTrait,
                traitUseType: IsPracticalCheck ? TraitUseType.Practical : TraitUseType.Theoretical);
            component.CheckOutcome = result;
            if (FailThreshold >= result.Outcome)
            {
                component.HasFailed = true;
            }

            for (int i = 0; i < FreeSkillChecks; i++)
            {
                outcomeCheck.Check(character, CheckDifficulty, CheckTrait,
                    traitUseType: IsPracticalCheck ? TraitUseType.Practical : TraitUseType.Theoretical);
            }

            return result.Outcome;
        }

        return Outcome.NotTested;
    }

    private readonly List<(string Echo, int Phase, bool Fail)> _invalidEchoReferences = new();

    private void SetupPhaseInformation()
    {
        int phase = 1;
        HashSet<int> phaseNumbers = new();
        _invalidEchoReferences.Clear();
        _craftIsValid = true;
        _craftFailProductProducedPhases.Clear();
        _craftProductProducedPhases.Clear();
        _craftToolUsageFailPhases.Clear();
        _craftInputConsumedPhases.Clear();

        // Scoop when items are required based on when they appear in echoes
        foreach (string echo in PhaseEchoes)
        {
            foreach (Match match in InputInEchoRegex.Matches(echo))
            {
                ICraftInput whichInput = _orderedInputs.ElementAtOrDefault(int.Parse(match.Groups["id"].Value) - 1);
                if (whichInput == null)
                {
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, false));
                    continue;
                }

                if (!_craftInputConsumedPhases.ContainsKey(whichInput.Id))
                {
                    _craftInputConsumedPhases[whichInput.Id] = phase;
                }
            }

            _craftToolUsagePhases[phase] = new HashSet<long>();
            foreach (Match match in ToolInEchoRegex.Matches(echo))
            {
                ICraftTool whichTool = _orderedTools.ElementAtOrDefault(int.Parse(match.Groups["id"].Value) - 1);
                if (whichTool == null)
                {
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, false));
                    continue;
                }

                _craftToolUsagePhases[phase].Add(whichTool.Id);
            }

            foreach (Match match in ProductInEchoRegex.Matches(echo))
            {
                ICraftProduct whichProduct = _orderedProducts.ElementAtOrDefault(int.Parse(match.Groups["id"].Value) - 1);
                if (whichProduct == null)
                {
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, false));
                    continue;
                }

                if (!_craftProductProducedPhases.ContainsKey(whichProduct.Id))
                {
                    _craftProductProducedPhases[whichProduct.Id] = phase;
                }
            }

            foreach (Match match in FailProductInEchoRegex.Matches(echo))
            {
                // Fail products should never appear in regular echoes
                _craftIsValid = false;
                _invalidEchoReferences.Add((match.Value, phase, false));
                continue;
            }

            phaseNumbers.Add(phase++);
        }

        // Check the fail echoes for the same
        phase = 1;
        foreach (string echo in FailPhaseEchoes)
        {
            foreach (Match match in InputInEchoRegex.Matches(echo))
            {
                ICraftInput whichInput = _orderedInputs.ElementAtOrDefault(int.Parse(match.Groups["id"].Value) - 1);
                if (whichInput == null)
                {
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, true));
                    continue;
                }

                if (!_craftInputConsumedPhases.ContainsKey(whichInput.Id))
                {
                    // Unconsumed inputs may not appear in fail phases
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, true));
                }
            }

            if (!_craftToolUsageFailPhases.ContainsKey(phase))
            {
                _craftToolUsageFailPhases[phase] = new HashSet<long>();
            }

            foreach (Match match in ToolInEchoRegex.Matches(echo))
            {
                ICraftTool whichTool = _orderedTools.ElementAtOrDefault(int.Parse(match.Groups["id"].Value) - 1);
                if (whichTool == null)
                {
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, true));
                    continue;
                }

                if (!_craftToolUsageFailPhases[phase].Contains(whichTool.Id))
                {
                    _craftToolUsageFailPhases[phase].Add(whichTool.Id);
                }
            }

            foreach (Match match in ProductInEchoRegex.Matches(echo))
            {
                ICraftProduct whichProduct = _orderedProducts.ElementAtOrDefault(int.Parse(match.Groups["id"].Value) - 1);
                if (whichProduct == null)
                {
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, true));
                    continue;
                }

                if (!_craftProductProducedPhases.ContainsKey(whichProduct.Id))
                {
                    // If a product hasn't been produced in a fail phase, it's an error
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, true));
                    continue;
                }
            }

            foreach (Match match in FailProductInEchoRegex.Matches(echo))
            {
                ICraftProduct whichProduct = _orderedFailProducts.ElementAtOrDefault(int.Parse(match.Groups["id"].Value) - 1);
                if (whichProduct == null)
                {
                    _craftIsValid = false;
                    _invalidEchoReferences.Add((match.Value, phase, true));
                    continue;
                }

                if (!_craftFailProductProducedPhases.ContainsKey(whichProduct.Id))
                {
                    _craftFailProductProducedPhases[whichProduct.Id] = phase;
                }
            }

            phaseNumbers.Add(phase++);
        }

        foreach (long item in _inputs.Keys)
        {
            if (!_craftInputConsumedPhases.ContainsKey(item))
            {
                _craftInputConsumedPhases[item] = 1;
            }
        }

        foreach (long item in _products.Keys)
        {
            if (!_craftProductProducedPhases.ContainsKey(item))
            {
                _craftProductProducedPhases[item] = FailPhase;
            }
        }

        foreach (long item in _failProducts.Keys)
        {
            if (!_craftFailProductProducedPhases.ContainsKey(item))
            {
                _craftFailProductProducedPhases[item] = FailPhase;
            }
        }

        foreach (long item in _tools.Keys)
        {
            if (_craftToolUsagePhases.All(x => !x.Value.Contains(item)))
            {
                foreach (int key in _craftToolUsagePhases.Keys)
                {
                    _craftToolUsagePhases[key].Add(item);
                }
            }
        }

    }

    private EmoteOutput ProduceEmoteOutput(string echo, IActiveCraftGameItemComponent component,
        IEnumerable<InventoryPlanActionResult> results, ICharacter character)
    {
        string emoteText = echo;
        List<IPerceivable> perceivables = new()
        { character };
        int perceiverIndex = 1;
        emoteText = InputInEchoRegex.Replace(emoteText, m =>
        {
            ICraftInput input = _orderedInputs[int.Parse(m.Groups["id"].Value) - 1];
            ICraftInputData inputData = component.ConsumedInputs[input].Data;
            perceivables.Add(inputData.Perceivable);
            return $"${perceiverIndex++}";
        });

        emoteText = ToolInEchoRegex.Replace(emoteText, m =>
        {
            ICraftTool tool = _orderedTools[int.Parse(m.Groups["id"].Value) - 1];
            IGameItem actualTool = results.First(x => x.OriginalReference == tool).PrimaryTarget;
            perceivables.Add(actualTool);
            return $"${perceiverIndex++}";
        });

        if (component.HasFailed)
        {
            emoteText = FailProductInEchoRegex.Replace(emoteText, m =>
            {
                ICraftProduct product = _orderedFailProducts[int.Parse(m.Groups["id"].Value) - 1];
                if (!component.ProducedProducts.ContainsKey(product))
                {
                    throw new ApplicationException(
                        $"Craft {Id}r{RevisionNumber} ({Name}) referenced fail product {product.Id} ({product.Name}) in phase {component.Phase} fail echo {echo}, but it had not yet been loaded.");
                }

                IPerceivable productPerceivable = component.ProducedProducts[product].Perceivable;
                perceivables.Add(productPerceivable);
                return $"${perceiverIndex++}";
            });
        }
        else
        {
            emoteText = ProductInEchoRegex.Replace(emoteText, m =>
            {
                ICraftProduct product = _orderedProducts[int.Parse(m.Groups["id"].Value) - 1];
                if (!component.ProducedProducts.ContainsKey(product))
                {
                    throw new ApplicationException(
                        $"Craft {Id}r{RevisionNumber} ({Name}) referenced product {product.Id} ({product.Name}) in phase {component.Phase} echo {echo}, but it had not yet been loaded.");
                }

                IPerceivable productPerceivable = component.ProducedProducts[product].Perceivable;
                perceivables.Add(productPerceivable);
                return $"${perceiverIndex++}";
            });
        }

        return new EmoteOutput(new Emote(emoteText, character, perceivables.ToArray()));
    }

    private (bool Success, IEnumerable<(ICraftInput Input, IPerceivable Target)> Inputs, Dictionary<int, IInventoryPlan>
        InventoryPlan, IEnumerable<ICraftInput> missingInputs) ScoutToolsAndInputs(ICharacter character,
            IActiveCraftGameItemComponent component, int fromPhase = 1, int toPhase = int.MaxValue,
			CraftEmploymentSelection selection = null, Action<string> toolFailure = null, long? graveTargetId = null,
			IReadOnlyDictionary<string, CraftArgumentValue> arguments = null)
    {
        // Sanity Check Max Phase
        if (toPhase > PhaseEchoes.Count())
        {
            toPhase = PhaseEchoes.Count();
        }

		var activeWork = component as ActiveCraftGameItemComponent;
		selection ??= activeWork?.EmploymentSelection;
		graveTargetId ??= activeWork?.GraveTargetId;
		arguments ??= component?.CraftArguments;
		var plannedTools = new Dictionary<int, IGameItem[]>();
		IEnumerable<IPerceivable> ScoutInput(ICraftInput input) =>
			CraftEmploymentSelection.ScoutInputs(character, input, selection, arguments)
				.Where(x => CanReserve(character, input, x, selection?.Task.Id))
				.Where(x => input is not (SimpleItemInput or CommodityInput or CommodityTagInput) ||
				            !plannedTools.TryGetValue(Math.Max(fromPhase, _craftInputConsumedPhases[input.Id]), out var tools) ||
				            !tools.Any(tool => InputsOverlap(tool, x)))
				.Where(x => input is not GraveInput || graveTargetId is null || x.Id == graveTargetId);
		Dictionary<int, IInventoryPlan> plans = new();
		var spent = new Dictionary<IGameItem, TimeSpan>(ReferenceEqualityComparer.Instance);
		foreach (var phase in fromPhase.GetIntRange(toPhase))
		{
			plans[phase] = PlanTools(character, component?.HasFailed == true, phase, selection, spent, out var blocked);
			if (blocked is not null)
			{
				toolFailure?.Invoke(blocked);
				return (false, [], plans, null);
			}
		}

        if (plans.Any(x => x.Value.PlanIsFeasible() != InventoryPlanFeasibility.Feasible))
        {
            return (false, Enumerable.Empty<(ICraftInput Input, IPerceivable Target)>(), plans, null);
        }

		foreach (var (phase, plan) in plans)
		{
			plannedTools[phase] = plan.ScoutAllTargets()
				.Where(x => x.PrimaryTarget is not null && x.OriginalReference is ICraftTool)
				.Select(x => x.PrimaryTarget).ToArray();
		}

        List<int> phasesChecked = fromPhase.GetIntRange(toPhase);
        List<(ICraftInput Input, IEnumerable<IPerceivable> Options)> scoutedTargets = new();
        List<ICraftInput> missingInputs = new();

        // Next gather a list of the potential options for each input not already consumed in those phases
        foreach (ICraftInput input in Inputs)
        {
            if (component?.ConsumedInputs.ContainsKey(input) == true)
            {
                continue;
            }

            if (_craftInputConsumedPhases[input.Id] < fromPhase)
            {
                List<IPerceivable> makeup = ScoutInput(input).ToList();
                if (!makeup.Any())
                {
                    missingInputs.Add(input);
                    continue;
                }

                scoutedTargets.Add((input, makeup));
                continue;
            }

            if (phasesChecked.All(x => _craftInputConsumedPhases[(int)input.Id] != x))
            {
                continue;
            }

            List<IPerceivable> targets = ScoutInput(input).ToList();
            if (!targets.Any())
            {
                missingInputs.Add(input);
                continue;
            }

            scoutedTargets.Add((input, targets));
        }

        // We missed some options
        if (missingInputs.Any())
        {
            return (false, Enumerable.Empty<(ICraftInput Input, IPerceivable Target)>(), plans, missingInputs);
        }

        // Add back in already consumed options so that they can be excluded as clashes
        foreach (KeyValuePair<ICraftInput, (IPerceivable Original, ICraftInputData Data)> consumed in component?.ConsumedInputs ??
                                 Enumerable
                                     .Empty<KeyValuePair<ICraftInput, (IPerceivable Original, ICraftInputData Data)>>())
        {
            scoutedTargets.Add((consumed.Key, new[] { consumed.Value.Data.Perceivable }));
        }

        // Use the clash solver to pick only one option for each input and make sure it is unique
        OptionSolver<ICraftInput, IPerceivable> clashSolver = new(
            from result in scoutedTargets
            select new Choice<ICraftInput, IPerceivable>(result.Input, result.Options
				.Select(option => new PerceivableOption(option)
				{
					ClashEvaluatorFunc = other => InputsOverlap(option, other)
				}).ToArray())
            {
                OptionScorer = result.Input.ScoreInputDesirability
            }
        );

        (bool Success, List<(ICraftInput Problem, IPerceivable Option)> Solution, List<ICraftInput> UnsolvableChoices) clashResults = clashSolver.SolveOptions();
        if (!clashResults.Success)
        {
            return (false, Enumerable.Empty<(ICraftInput Input, IPerceivable Target)>(), plans,
                clashResults.UnsolvableChoices);
        }

        return (true, clashResults.Solution, plans, null);
    }

	// An item selected as part of a group is unavailable to every other slot,
	// including another group. IsSelf alone only checks one level in one direction.
	internal static bool InputsOverlap(IPerceivable left, IPerceivable right)
	{
		if (ReferenceEquals(left, right)) return true;
		if (left is IPerceivableGroup a) return a.Members.Any(x => InputsOverlap(x, right));
		if (right is IPerceivableGroup b) return b.Members.Any(x => InputsOverlap(left, x));
		if (left is IGameItem first && right is IGameItem second && first.Id > 0 && first.Id == second.Id)
			return true;
		return left.IsSelf(right) || right.IsSelf(left);
	}

	private static bool CanReserve(ICharacter actor, ICraftInput input, IPerceivable target, Guid? taskId)
	{
		if (input is LiquidTagUseInput tagged && target is IPerceivableGroup vessels)
			return tagged.HasEnough(vessels, actor);
		static bool Recognised(ICraftInput candidate, IPerceivable value, ICharacter viewer) =>
			value is IPerceivableGroup group
				? group.Members.All(x => Recognised(candidate, x, viewer))
				: candidate.IsRecognisedFor(value, viewer);
		if (!Recognised(input, target, actor)) return false;
		if (input is not (SimpleItemInput { RequiresInspection: true } or CommodityInput { PortionItem: > 0 }))
			return true;
		if (target is FoodRemnants remnants)
			return input is CommodityInput measured && remnants.CanReserve(actor, measured, taskId);
		if (target is IPerceivableGroup group) return group.Members.All(x => CanReserve(actor, input, x, taskId));
		return target is IGameItem item && actor.CanReachItem(item).Truth &&
		       CanTakeIngredient(item, taskId) && input.IsInput(item);
	}

	internal static bool CanTakeIngredient(IGameItem item, Guid? taskId)
	{
		var access = item.CanGet();
		if (access is ItemGetResponse.CanGet or ItemGetResponse.CanGetStack) return true;
		if (access != ItemGetResponse.NoGetEffect || !taskId.HasValue) return false;
		var locks = item.EffectsOfType<INoGetEffect>().ToList();
		return locks.Count > 0 && locks.All(x => x is EmploymentCraftResourceReservationEffect reservation &&
			reservation.TaskId == taskId && reservation.ExpiresAt > DateTimeOffset.UtcNow);
	}

    public (bool Success, string Error, CraftResourceReservation Reservation) CreateResourceReservation(
        ICharacter character, IActiveCraftGameItemComponent component, int fromPhase = 1, int toPhase = int.MaxValue) =>
		CreateResourceReservation(character, component, fromPhase, toPhase, null);

	internal (bool Success, string Error, CraftResourceReservation Reservation) CreateResourceReservation(
		ICharacter character, IActiveCraftGameItemComponent component, int fromPhase, int toPhase,
		CraftEmploymentSelection selection)
    {
		if (!CraftArgumentService.ValidateWorkpiece(this, character, component, out var argumentError))
			return (false, argumentError, null);
        var actualToPhase = Math.Min(toPhase, PhaseEchoes.Count());
		string toolFailure = null;
        (bool success, IEnumerable<(ICraftInput Input, IPerceivable Target)> inputs, Dictionary<int, IInventoryPlan> plans, IEnumerable<ICraftInput> missingInput) =
            ScoutToolsAndInputs(character, component, fromPhase, actualToPhase, selection, error => toolFailure = error);
        if (!success)
        {
            return (false, toolFailure ?? DescribeScoutFailure(character, plans, missingInput), null);
        }

        var inputReservations = inputs
                                .Where(x => x.Target is not null)
                                .Select(x => new CraftInputReservation(
                                    x.Input.Id,
                                    x.Input.Name,
                                    x.Input.InputType,
                                    x.Target.Id,
                                    x.Target.GetPersistedReferenceType(),
                                    x.Target.HowSeen(character),
                                    _craftInputConsumedPhases.TryGetValue(x.Input.Id, out var consumedPhase) ? consumedPhase : 0,
                                    ItemIdsForReservation(x.Target)))
                                .ToList();

        var toolReservations = plans
                               .SelectMany(x => x.Value.ScoutAllTargets()
                                                 .Where(y => y.PrimaryTarget is not null &&
                                                             y.OriginalReference is ICraftTool)
                                                 .Select(y => (Phase: x.Key, Item: y.PrimaryTarget,
                                                     Tool: (ICraftTool)y.OriginalReference)))
                               .Select(x => new CraftToolReservation(
                                   x.Tool.Id,
                                   x.Tool.Name,
                                   x.Tool.ToolType,
                                   x.Item.Id,
                                   x.Item.HowSeen(character),
                                   x.Phase))
                               .ToList();

        return (true, string.Empty, new CraftResourceReservation(
            Id,
            RevisionNumber,
            Name,
            fromPhase,
            actualToPhase,
            inputReservations,
            toolReservations));
    }

    private static IReadOnlyCollection<long> ItemIdsForReservation(IPerceivable target)
    {
        if (target is IGameItem item)
        {
            return [item.Id];
        }

        if (target is IPerceivableGroup group)
        {
            return group.Members
                        .OfType<IGameItem>()
                        .Select(x => x.Id)
                        .Distinct()
                        .ToList();
        }

        return [];
    }

    private static string DescribeScoutFailure(ICharacter character, Dictionary<int, IInventoryPlan> plans,
        IEnumerable<ICraftInput> missingInput)
    {
        foreach (var plan in plans)
        {
            switch (plan.Value.PlanIsFeasible())
            {
                case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                    return $"You cannot do that craft because you do not have enough {character.Body.Prototype.WielderDescriptionPlural} to hold all the tools you will need.";
                case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                    return $"You cannot do that craft because you do not have enough {character.Body.Prototype.WielderDescriptionPlural} to wield all the tools you will need.";
                case InventoryPlanFeasibility.NotFeasibleMissingItems:
                    return "You cannot do that craft because you are missing some of the necessary tools.";
            }
        }

        return missingInput?.Any() == true
            ? $"You cannot do that craft because you cannot find the materials to do some or all of {missingInput.Select(x => x.Name.Colour(Telnet.Green)).ListToString()}."
            : "You cannot do that craft because the necessary tools or materials could not be reserved.";
    }

    public (bool Success, string Error) CanDoCraft(ICharacter character, IActiveCraftGameItemComponent component,
        bool allowStartOnly, bool ignoreToolAndMaterialFailure) =>
		CanDoCraft(character, component, allowStartOnly, ignoreToolAndMaterialFailure, null);

	internal (bool Success, string Error) CanDoCraft(ICharacter character, IActiveCraftGameItemComponent component,
		bool allowStartOnly, bool ignoreToolAndMaterialFailure, CraftEmploymentSelection selection, long? graveTargetId = null,
		IReadOnlyDictionary<string, CraftArgumentValue> arguments = null)
    {
		if (!CraftArgumentService.Validate(this, arguments ?? component?.CraftArguments ?? new Dictionary<string, CraftArgumentValue>(), out var argumentError))
			return (false, argumentError);
        if (!CharacterState.Able.HasFlag(character.State))
        {
            return (false, $"You can't perform any crafts while you are {character.State.Describe()}.");
        }

        if (character.Combat != null && character.IsEngagedInMelee)
        {
            return (false, "You can't perform any crafts while you are engaged in melee combat!");
        }

        if (character.Movement != null)
        {
            return (false, "You must first stop moving before you can perform any crafts.");
        }

        var influence = InfluenceWorkChecks.Craft(this, character, component is null,
            (component as ActiveCraftGameItemComponent)?.BoundRoomId);
        if (!influence.Allowed) return (false, influence.Reason);

        if (GetCraftAccessRefusal(character) is { } refusal)
        {
            return (false, refusal);
        }

		string toolFailure = null;
        (bool success, IEnumerable<(ICraftInput Input, IPerceivable Target)> _, Dictionary<int, IInventoryPlan> plans, IEnumerable<ICraftInput> missingInput) = ScoutToolsAndInputs(character, component, selection: selection, toolFailure: error => toolFailure = error, graveTargetId: graveTargetId, arguments: arguments);
		if (toolFailure is not null && !ignoreToolAndMaterialFailure) return (false, toolFailure);
        if (success)
        {
            return (true, string.Empty);
        }

        if (allowStartOnly && Interruptable)
        {
            (success, _, plans, missingInput) = ScoutToolsAndInputs(character, component, 1, 1, selection, arguments: arguments);
            if (success)
            {
                return (true, string.Empty);
            }
        }

        if (ignoreToolAndMaterialFailure)
        {
            return (true, string.Empty);
        }

        foreach (KeyValuePair<int, IInventoryPlan> plan in plans)
        {
            switch (plan.Value.PlanIsFeasible())
            {
                case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                    return (false,
                            $"You cannot do that craft because you do not have enough {character.Body.Prototype.WielderDescriptionPlural} to hold all the tools you will need."
                        );
                case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                    return (false,
                            $"You cannot do that craft because you do not have enough {character.Body.Prototype.WielderDescriptionPlural} to wield all the tools you will need."
                        );
                case InventoryPlanFeasibility.NotFeasibleMissingItems:
                    return (false, "You cannot do that craft because you are missing some of the necessary tools.");
            }
        }

        return (false,
            $"You cannot do that craft because you cannot find the materials to do some or all of {missingInput.Select(x => x.Name.Colour(Telnet.Green)).ListToString()}.");
    }

    private bool _craftIsValid;
    public bool CraftIsValid => _craftIsValid;

    private readonly List<ICraftPhase> _craftPhases = new();
    public IEnumerable<ICraftPhase> CraftPhases => _craftPhases;

    public bool CraftChanged
    {
        get => Changed;
        set
        {
            Changed = value;
            CalculateCraftIsValid();
        }
    }

    public void CalculateCraftIsValid()
    {
        SetupPhaseInformation();
        if (_craftIsValid)
        {
            _craftIsValid = Inputs.All(x => x.IsValid()) && Tools.All(x => x.IsValid()) &&
                            Products.All(x => x.IsValid()) && FailProducts.All(x => x.IsValid()) &&
                            _craftPhases.All(x => IsValidPhaseLength(x.PhaseLengthInSeconds)) &&
                            PhaseEchoes.Any() && AppearInCraftsListProg != null &&
                            CraftArgumentService.TryDefinitions(this, out _, out _);
			if (_craftIsValid)
			{
				foreach (var input in Inputs.Where(x => x is SimpleItemInput { RequiresInspection: true } or
				                                      CommodityInput { PortionItem: > 0 }))
				{
					var reserved = _craftInputConsumedPhases[input.Id];
					_craftIsValid &= reserved <= LastPhase && Products.All(p => _craftProductProducedPhases[p.Id] == LastPhase);
				}

				foreach (var pile in Products.Concat(FailProducts).OfType<CommodityProduct>())
				{
					var produced = _craftProductProducedPhases.TryGetValue(pile.Id, out var phase) ? phase : FailPhase;
					if (pile.QualitySource != CommodityProduct.GradeSource.Prototype || pile.YieldInput > 0)
						_craftIsValid &= produced == LastPhase;
					foreach (var number in pile.RequiredInputNumbers)
					{
						_craftIsValid &= _craftInputConsumedPhases[Inputs.ElementAt(number - 1).Id] <= produced;
					}
				}

				foreach (var fill in Products.OfType<FillVesselProduct>())
				{
					_craftIsValid &= _craftInputConsumedPhases[fill.VesselInput.Id] == 1 &&
					                 _craftProductProducedPhases[fill.Id] == LastPhase;
				}
			}
			if (Products.OfType<GraveStateProduct>().ToList() is { Count: > 0 } graveProducts)
			{
				var graveInputs = Inputs.Where(x => x is GraveInput or GravePlotInput).ToList();
				_craftIsValid &= graveProducts.Count == 1 && Products.Count() == 1 && !FailProducts.Any() &&
				                 Inputs.Count() == 1 && graveInputs.Count == 1 && CheckTrait is not null &&
				                 (graveProducts[0].Operation == GraveWorkOperation.Dig
					                 ? graveInputs[0] is GravePlotInput
					                 : graveInputs[0] is GraveInput input &&
					                   input.RequiredOpen == (graveProducts[0].Operation == GraveWorkOperation.Fill));
			}
        }
    }

    private static bool IsValidPhaseLength(double seconds)
    {
        return double.IsFinite(seconds) &&
               seconds >= 0.0 &&
               seconds <= TimeSpan.MaxValue.TotalSeconds;
    }

    private static bool TryGetPhaseLength(double seconds, out TimeSpan phaseLength)
    {
        if (!IsValidPhaseLength(seconds))
        {
            phaseLength = TimeSpan.Zero;
            return false;
        }

        phaseLength = TimeSpan.FromSeconds(seconds);
        return true;
    }

    private static bool TryParsePhaseLength(ICharacter actor, string text, out double seconds)
    {
        if (!double.TryParse(text, out seconds))
        {
            actor.OutputHandler.Send("You must specify a number of seconds for the phase to last.");
            return false;
        }

        if (IsValidPhaseLength(seconds))
        {
            return true;
        }

        actor.OutputHandler.Send(
            $"Phase length must be a finite, non-negative number no greater than {TimeSpan.MaxValue.TotalSeconds.ToString("N0", actor).ColourValue()} seconds.");
        return false;
    }

    private static string DescribePhaseLength(ICraftPhase phase, ICharacter actor)
    {
        return TryGetPhaseLength(phase.PhaseLengthInSeconds, out var phaseLength)
            ? phaseLength.DescribePreciseBrief(actor)
            : "Invalid".ColourError();
    }

    public bool AppearInCraftsList(ICharacter actor)
    {
        return Status == RevisionStatus.Current &&
               _craftIsValid &&
               (actor.IsAdministrator() || AppearInCraftsListProg?.ExecuteBool(actor) == true)
            ;
    }

    public string GetMaterialPreview(ICharacter character) => GetMaterialPreview(character, null);

	internal string GetMaterialPreview(ICharacter character, IReadOnlyDictionary<string, CraftArgumentValue> arguments)
    {
        (bool success, string error) = CanDoCraft(character, null, false, true, null, arguments: arguments);

        (bool _, IEnumerable<(ICraftInput Input, IPerceivable Target)> inputs, Dictionary<int, IInventoryPlan> plans, IEnumerable<ICraftInput> missing) = ScoutToolsAndInputs(character, null, arguments: arguments);
        StringBuilder sb = new();

        sb.AppendLine($"Materials preview for craft {Name.Colour(Telnet.Cyan)}:");
        if (!success)
        {
            sb.AppendLine();
            sb.AppendLine("Note: You cannot currently do this craft because of the below error.".Colour(Telnet.Red));
            sb.AppendLine(error);
        }
        sb.AppendLine();
        sb.AppendLine("Tools:");
        sb.AppendLine();
        IEnumerable<InventoryPlanActionResult> results = plans.SelectMany(x => x.Value.ScoutAllTargets());
        foreach (ICraftTool item in _orderedTools)
        {
            InventoryPlanActionResult result = results.FirstOrDefault(x => x.OriginalReference == item && x.PrimaryTarget != null);
            if (result == null)
            {
                sb.AppendLine($"\t{item.HowSeen(character).Colour(Telnet.Yellow)}: {Telnet.Red}Missing{Telnet.RESET}");
            }
            else
            {
                sb.AppendLine(
                    $"\t{item.HowSeen(character).Colour(Telnet.Yellow)}: {result.PrimaryTarget.HowSeen(character)}");
            }
        }

        sb.AppendLine();
        sb.AppendLine("Inputs:");
        sb.AppendLine();
        foreach (ICraftInput input in _orderedInputs)
        {
            if (missing?.Contains(input) == true)
            {
                sb.AppendLine($"\t{input.HowSeen(character).Colour(Telnet.Yellow)}: {Telnet.Red}Missing{Telnet.RESET}");
            }
            else
            {
                IPerceivable tInput = inputs.FirstOrDefault(x => x.Input == input).Target;
                if (tInput == null)
                {
                    sb.AppendLine(
                        $"\t{input.HowSeen(character).Colour(Telnet.Yellow)}: {Telnet.BoldYellow}Not Checked{Telnet.RESETALL}");
                }
                else
                {
                    sb.AppendLine(
                        $"\t{input.HowSeen(character).Colour(Telnet.Yellow)}: {inputs.First(x => x.Input == input).Target.HowSeen(character)}");
                }
            }
        }

        return sb.ToString();
    }

    public void BeginCraft(ICharacter character) => BeginCraft(character, null);

	public void BeginGraveCraft(ICharacter character, long graveItemId, bool illicit = false) =>
		BeginCraft(character, null, graveItemId, illicit);

	internal void BeginCraft(ICharacter character, CraftEmploymentSelection selection, long? graveTargetId = null, bool graveIllicit = false,
		IReadOnlyDictionary<string, CraftArgumentValue> arguments = null)
    {
		if (graveIllicit && !Products.OfType<GraveStateProduct>().Any(x => x.Operation == GraveWorkOperation.Reopen))
		{
			character.Send("Illicit work is available only when reopening a grave.");
			return;
		}
		if (Inputs.Any(x => x is GraveInput) && graveTargetId is null)
		{
			character.Send("Choose the grave with craft begin <craft> at <grave reference>.");
			return;
		}
		if (Products.OfType<GraveStateProduct>().Any(x => x.Operation == GraveWorkOperation.Reopen))
		{
			var plot = BurialService.Plots(Gameworld).FirstOrDefault(x => x.ItemId == graveTargetId && x.RoomId == character.Location?.Id);
			if (plot is null) { character.Send("Choose a grave in this location."); return; }
			if (!BurialService.CanReopen(character, plot, graveIllicit, out var reason)) { character.Send(reason); return; }
			if (graveIllicit && character.Account?.ActLawfully == true &&
			    AutomaticCrimeExtensions.CheckWouldBeACrime(Gameworld, character, CrimeTypes.GraveDisturbance,
				    target: Gameworld.TryGetItem(plot.ItemId, false), additionalInformation: "openly disturbing a grave"))
			{
				character.Send($"That action would be a crime. {CrimeExtensions.StandardDisableIllegalFlagText}");
				return;
			}
		}
		arguments ??= new Dictionary<string, CraftArgumentValue>(StringComparer.OrdinalIgnoreCase);
		if (!CraftArgumentService.Validate(this, arguments, out var argumentError))
		{
			character.Send(argumentError);
			return;
		}
        var feasibility = CanDoCraft(character, null, true, false, selection, graveTargetId, arguments);
        if (!feasibility.Success)
        {
            character.Send(feasibility.Error);
            return;
        }

        var influence = InfluenceWorkChecks.Craft(this, character, true, null);
        if (!influence.Allowed) { character.Send(influence.Reason); return; }
		if (!CraftArgumentService.Prepare(this, character, arguments, false, out var preparedArguments, out argumentError))
		{
			character.Send(argumentError);
			return;
		}
        ActiveCraftGameItemComponent craftItem = ActiveCraftGameItemComponentProto.LoadActiveCraft(this);
		craftItem.SetCraftArguments(preparedArguments, CraftArgumentService.RequiresAuthor(this) ? character.Id : null);
		craftItem.EmploymentSelection = selection;
		craftItem.EmploymentTaskId = selection?.Task.Id;
		craftItem.GraveTargetId = graveTargetId;
		craftItem.GraveIllicit = graveIllicit;
		craftItem.GraveIllicitWorkerId = graveIllicit ? character.Id : null;
        if (influence.BindSite || Inputs.Any(x => x is GraveInput or GravePlotInput)) craftItem.BoundRoomId = character.Location?.Id;
        craftItem.Parent.RoomLayer = character.RoomLayer;
		if (Inputs.Any(x => x is SimpleItemInput { RequiresInspection: true } or CommodityInput { PortionItem: > 0 }))
		{
			craftItem.ReservedById = character.Id;
			if (Products.OfType<FillVesselProduct>().Any()) craftItem.BoundRoomId = character.Location?.Id;
		}
        craftItem.Parent.InsertAtSource(character);
        craftItem.Parent.Login();
        craftItem.Parent.HandleEvent(EventType.ItemFinishedLoading, craftItem.Parent);
        ActiveCraftEffect effect = new(character)
        {
            Component = craftItem
        };

        effect.SubscribeEvents();
        character.AddEffect(effect, TimeSpan.FromSeconds(5));
        character.OutputHandler.Handle(
            new EmoteOutput(new Emote($"@ begin|begins the craft {Name.Colour(Telnet.Green)}", character)));
        if (graveIllicit && Products.OfType<GraveStateProduct>().Any(x => x.Operation == GraveWorkOperation.Reopen))
		{
			character.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins openly disturbing a grave.", character)));
			var witnesses = character.Location.CharactersInSpatialVicinity(character)
				.Where(x => x != character && x.CanSee(character)).ToList();
			if (witnesses.Count > 0)
				AutomaticCrimeExtensions.CheckPossibleCrime(Gameworld, character, CrimeTypes.GraveDisturbance,
					target: Gameworld.TryGetItem(graveTargetId.Value, false), additionalInformation: "openly disturbing a grave",
					witnesses: witnesses);
		}
		OnUseProgStart?.Execute(character);
    }

    public void PauseCraft(ICharacter character, IActiveCraftGameItemComponent component, IActiveCraftEffect effect)
    {
        effect.ReleaseEvents();
        if (!Interruptable)
        {
            CancelCraft(character, component);
            return;
        }

        effect.Component.CraftWasInterrupted();
    }

    public void CancelCraft(ICharacter character, IActiveCraftGameItemComponent component)
    {
		if (component is ActiveCraftGameItemComponent work && (work.BoundRoomId.HasValue || work.ReservedById.HasValue))
			work.ReturnInputs(character.Location, character.RoomLayer);
		else
			component.ReleaseItems(character.Location, character.RoomLayer);
        OnUseProgCancel?.Execute(character);
        component.Parent.Delete();
    }

    private string GetCraftAccessRefusal(ICharacter character)
    {
        if (CanUseProg?.ExecuteBool(character) != false)
        {
            return null;
        }

        var reason = WhyCannotUseProg?.Execute(character)?.ToString();
        return string.IsNullOrWhiteSpace(reason) ? "You cannot use that craft right now." : reason;
    }

    public (bool Success, string Error) CanResumeCraft(ICharacter character, IActiveCraftGameItemComponent active)
    {
		if (!CraftArgumentService.ValidateWorkpiece(this, character, active, out var argumentError))
		{
			return (false, argumentError);
		}
		if (active is ActiveCraftGameItemComponent { EmploymentTaskId: { } id } job &&
		    job.EmploymentSelection?.Current(character, id) != true)
		{
			return (false, "Resume this work through the original employment task.");
		}

		if (active is ActiveCraftGameItemComponent graveWork && !ValidateGraveWork(character, graveWork, out var graveReason))
			return (false, graveReason);

		if (active is ActiveCraftGameItemComponent { ReservedById: { } worker } && character.Id != worker)
			return (false, "Only the original worker can resume this work.");
		if (active is ActiveCraftGameItemComponent reserved && !reserved.ValidReservedInputs(out var issue))
			return (false, issue + (reserved.EmploymentTaskId is null && reserved.ReservedById.HasValue
				? " You can discard the batch with CRAFT DISCARD." : ""));

		if (active is ActiveCraftGameItemComponent work && !work.HasRepairTargets(character))
			return (false, "Recover the original equipment before resuming this craft.");

		if (active is ActiveCraftGameItemComponent { BoundRoomId: { } roomId } && character.Location?.Id != roomId)
			return (false, "Return to the original work site before resuming.");
        var influence = InfluenceWorkChecks.Craft(this, character, false, (active as ActiveCraftGameItemComponent)?.BoundRoomId);
        if (!influence.Allowed) return (false, influence.Reason);
        if (GetCraftAccessRefusal(character) is { } refusal)
        {
            return (false, refusal);
        }
		if (active is ActiveCraftGameItemComponent { AwaitingRelease: true } or
		    ActiveCraftGameItemComponent { PhaseInProgress: true }) return (true, string.Empty);

		string toolFailure = null;
        (bool success, IEnumerable<(ICraftInput Input, IPerceivable Target)> _, Dictionary<int, IInventoryPlan> plans, IEnumerable<ICraftInput> missingInput) = ScoutToolsAndInputs(character, active, active.Phase, toolFailure: error => toolFailure = error);
		if (toolFailure is not null) return (false, toolFailure);
        if (!success)
        {
            if (Interruptable)
            {
                if (ScoutToolsAndInputs(character, active, active.Phase, active.Phase).Success)
                {
                    return (true, string.Empty);
                }
            }

            foreach (IInventoryPlan plan in plans.Values)
            {
                switch (plan.PlanIsFeasible())
                {
                    case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                        return (false,
                            $"You cannot do that craft because you do not have enough {character.Body.Prototype.WielderDescriptionPlural} to hold all the tools you will need.");
                    case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                        return (false,
                            $"You cannot do that craft because you do not have enough {character.Body.Prototype.WielderDescriptionPlural} to wield all the tools you will need.");
                    case InventoryPlanFeasibility.NotFeasibleMissingItems:
                        return (false, "You cannot do that craft because you are missing some of the necessary tools.");
                }
            }

            return (false,
                $"You cannot do that craft because you cannot find the materials to do some or all of {missingInput.Select(x => x.HowSeen(character).Colour(Telnet.Green)).ListToString()}.");
        }

        return (true, string.Empty);
    }

    public void ResumeCraft(ICharacter character, IActiveCraftGameItemComponent active)
    {
        var feasibility = CanResumeCraft(character, active);
        if (!feasibility.Success)
        {
            character.Send(feasibility.Error);
            return;
        }

        ActiveCraftEffect effect = new(character)
        {
            Component = active
        };

        effect.SubscribeEvents();
        character.AddEffect(effect, active is ActiveCraftGameItemComponent { PhaseInProgress: true } pending
			? pending.PendingPhaseDuration : TimeSpan.FromSeconds(5));
        character.OutputHandler.Handle(
            new EmoteOutput(new Emote($"@ resume|resumes the craft {Name.Colour(Telnet.Green)}", character)));
    }

	internal bool ValidateGraveWork(ICharacter actor, ActiveCraftGameItemComponent work, out string reason)
	{
		reason = string.Empty;
		var product = Products.OfType<GraveStateProduct>().FirstOrDefault();
		if (product is null) return true;
		if (work.BoundRoomId != actor.Location?.Id || work.GraveIllicit &&
		    work.GraveIllicitWorkerId != actor.Id)
		{
			reason = "Return to the original grave work site. Illicit work can only be resumed by its original worker.";
			return false;
		}
		if (work.GraveIllicit && actor.Account?.ActLawfully == true &&
		    AutomaticCrimeExtensions.CheckWouldBeACrime(Gameworld, actor, CrimeTypes.GraveDisturbance,
			    target: work.GraveTargetId is { } id ? Gameworld.TryGetItem(id, false) : null,
			    additionalInformation: "openly disturbing a grave"))
		{
			reason = $"That action would be a crime. {CrimeExtensions.StandardDisableIllegalFlagText}";
			return false;
		}
		var data = work.ConsumedInputs.Values.Select(x => x.Data).OfType<GraveWorkData>().ToList();
		if (data.Count > 1 || data.Count == 1 &&
		    !BurialService.ValidateWork(actor, data[0].Plot, product.Operation, work.GraveIllicit, out reason))
		{
			if (string.IsNullOrEmpty(reason)) reason = "The original grave reservation is unavailable.";
			return false;
		}
		if (data.Count == 0 && product.Operation != GraveWorkOperation.Dig)
		{
			var target = BurialService.Plots(Gameworld).FirstOrDefault(x => x.ItemId == work.GraveTargetId &&
				x.RoomId == actor.Location?.Id);
			if (target is null || product.Operation == GraveWorkOperation.Reopen &&
			    !BurialService.CanReopen(actor, target, work.GraveIllicit, out reason))
			{
				if (string.IsNullOrEmpty(reason)) reason = "The original grave is unavailable.";
				return false;
			}
		}
		if (data.Count == 1 && BurialService.Completed(Gameworld, data[0].Plot, product.Operation)) return true;
		if (work.FinalPhasePending || work.AwaitingRelease)
		{
			foreach (var (toolId, itemId, phase) in work.GraveTools)
			{
				if (!_tools.TryGetValue(toolId, out var tool))
				{
					reason = "A required grave tool is no longer configured.";
					return false;
				}
				var accepts = tool.EvaluateToolFunction(this, phase);
				var action = InventoryPlanAction.LoadAction(Gameworld, tool.DesiredState, 0, 0,
					item => item.Id == itemId && accepts(item), null, 1, tool.ToolFitness, true, tool);
				var plan = new InventoryPlanTemplate(Gameworld, action).CreatePlan(actor);
				if (plan.PlanIsFeasible() != InventoryPlanFeasibility.Feasible)
				{
					reason = "Recover the original tools before finishing this grave work.";
					return false;
				}
			}
		}
		return true;
	}

    public bool HandleCraftPhase(ICharacter character, IActiveCraftEffect effect,
        IActiveCraftGameItemComponent component, int phase)
    {
		if (!CraftArgumentService.ValidateWorkpiece(this, character, component, out var argumentError))
		{
			character.Send(argumentError);
			return false;
		}

		if (component is ActiveCraftGameItemComponent { EmploymentTaskId: { } id } job &&
		    job.EmploymentSelection?.Current(character, id) != true)
		{
			character.Send("This employment assignment is no longer available to you.");
			return false;
		}

		if (component is ActiveCraftGameItemComponent graveWorkItem && !ValidateGraveWork(character, graveWorkItem, out var graveReason))
		{
			character.Send(graveReason);
			return false;
		}

		if (component is ActiveCraftGameItemComponent reserved && !reserved.ValidReservedInputs(out var issue))
		{
			character.Send(issue);
			return false;
		}

		if (component is ActiveCraftGameItemComponent work && !work.HasRepairTargets(character))
		{
			character.Send("Recover the original equipment before continuing this craft.");
			return false;
		}

		if (component is ActiveCraftGameItemComponent { BoundRoomId: { } roomId } && character.Location?.Id != roomId)
		{
			character.Send("Return to the original work site before continuing.");
			return false;
		}
        var influence = InfluenceWorkChecks.Craft(this, character, false, (component as ActiveCraftGameItemComponent)?.BoundRoomId);
        if (!influence.Allowed)
        {
            character.Send(influence.Reason);
            // DoNextPhase invokes the ordinary interrupt path once and keeps the workpiece.
            return false;
        }
        (bool success, IEnumerable<(ICraftInput Input, IPerceivable Target)> inputs, Dictionary<int, IInventoryPlan> plans, IEnumerable<ICraftInput> missing) = ScoutToolsAndInputs(character, component, phase, phase);
        if (!success)
        {
            if (missing != null)
            {
                character.OutputHandler.Handle(new EmoteOutput(
                    new Emote(
                        $"@ stop|stops {ActionDescription} because #0 cannot find some or all of $1.",
                        character, character, new DummyPerceivable(viewer =>
                            missing.Select(x => x.HowSeen(viewer).ColourCommand()).ListToString()))));
            }
            else
            {
                character.OutputHandler.Handle(new EmoteOutput(
                    new Emote(
                        $"@ stop|stops {ActionDescription} because #0 cannot find the tools #0 need|needs.",
                        character, character)));
            }

            return false;
        }

        ICraftPhase craftPhase = _craftPhases[phase - 1];
		var graveWork = Products.OfType<GraveStateProduct>().Any();
		var pace = graveWork ? GravePace(character, component) : 1.0;
		var stamina = craftPhase.StaminaUsage * pace;
        if (stamina > 0.0 && !character.CanSpendStamina(stamina))
        {
            character.OutputHandler.Handle(new EmoteOutput(
                new Emote(
                    $"@ stop|stops {ActionDescription} because #0 $0|are|is too exhausted to continue.",
                    character, character)));
            return false;
        }

        IInventoryPlan plan = plans.Single().Value;
        List<InventoryPlanActionResult> results = plan.ExecuteWholePlan().ToList();
        double phaseLengthSeconds = craftPhase.PhaseLengthInSeconds * pace;
        List<(IGameItem Item, ICraftTool Tool)> tools = results
                    .Select(x => (Item: x.PrimaryTarget, Tool: x.OriginalReference as ICraftTool))
                    .Where(x => x.Tool != null)
                    .ToList();

		void FinishTools()
		{
			if (tools.Any(x => x.Tool is TagTool { ReturnAfterUse: true }))
			{
				plan.FinalisePlanWithExemptions(tools.Where(x => x.Tool is not TagTool { ReturnAfterUse: true })
					.Select(x => x.Item).ToList());
				return;
			}

			plan.FinalisePlanNoRestore();
		}

        foreach ((IGameItem item, ICraftTool tool) in tools)
        {
            phaseLengthSeconds *= tool.PhaseLengthMultiplier(item);
        }

        if (!TryGetPhaseLength(phaseLengthSeconds, out var phaseLength))
        {
			FinishTools();
            character.OutputHandler.Handle(new EmoteOutput(
                new Emote($"@ stop|stops {ActionDescription} because this craft has an invalid phase duration.",
                    character, character)));
            return false;
        }

		if (!CheckToolUsage(tools, phaseLength, new(ReferenceEqualityComparer.Instance), out _) ||
		    tools.Any(x => !CraftEmploymentSelection.PermitsTool(character, x.Tool, phase, x.Item,
			    (component as ActiveCraftGameItemComponent)?.EmploymentSelection)))
		{
			FinishTools();
			character.Send("A reserved tool is unavailable or cannot last through this phase.");
			return false;
		}

		var pending = inputs.Where(x => !component.ConsumedInputs.ContainsKey(x.Input)).ToList();
		var taskId = (component as ActiveCraftGameItemComponent)?.EmploymentTaskId;
		if (pending.Any(x => !CanReserve(character, x.Input, x.Target, taskId) ||
		                     x.Input is SimpleItemInput or CommodityInput or CommodityTagInput && tools.Any(t => InputsOverlap(t.Item, x.Target))))
		{
			FinishTools();
			character.Send("A required ingredient is unavailable or already in use as a tool.");
			return false;
		}

		if (stamina > 0.0)
		{
			character.SpendStamina(stamina);
		}
		if (graveWork && component is ActiveCraftGameItemComponent graveComponent)
			graveComponent.RecordGraveTools(phase, tools.Select(x => (x.Tool.Id, x.Item.Id)));

		character.SetExertionToMinimumLevel(craftPhase.ExertionLevel);
        foreach ((IGameItem item, ICraftTool tool) in tools)
        {
			if (component is ActiveCraftGameItemComponent activeCraft)
			{
				activeCraft.ToolQuality.Record(tool, phase, item.Quality, phaseLength);
				activeCraft.Changed = true;
			}
			else if (tool.ToolQualityWeight > 0)
			{
				component.UsedToolQualities[tool] = (item.Quality, tool.ToolQualityWeight);
			}

            tool.UseTool(item, phaseLength, component.HasFailed);
        }

        FinishTools();

        if (!component.HasFailed)
        {
            foreach (KeyValuePair<long, ICraftInput> input in _inputs.Where(x =>
                         _craftInputConsumedPhases.ContainsKey(x.Key) && _craftInputConsumedPhases[x.Key] <= phase &&
                         !component.ConsumedInputs.ContainsKey(x.Value))
			             .OrderByDescending(x => x.Value is SimpleItemInput { Fill: not null }))
            {
                IPerceivable target = inputs.First(x => x.Input == input.Value).Target;
				try
				{
					if (!CanReserve(character, input.Value, target, taskId))
					{
						character.Send("A required ingredient is no longer available.");
						return false;
					}
					if (target is FoodRemnants remnants && input.Value is CommodityInput measured)
					{
						var portions = remnants.Reserve(character, measured, taskId);
						component.ConsumedInputs[input.Value] = (portions.Perceivable, portions);
					}
					else
					{
						component.ConsumedInputs[input.Value] = (target, input.Value.ReserveInput(target, component.CraftArguments, character));
					}
					if (component is ActiveCraftGameItemComponent workpiece) workpiece.Changed = true;
				}
				catch (InvalidOperationException e) when (input.Value is GraveInput or GravePlotInput or BlankPaperInput or SimpleItemInput or CommodityInput or CommodityTagInput or LiquidTagUseInput)
				{
					character.Send(input.Value switch
					{
						BlankPaperInput => e.Message,
						GraveInput or GravePlotInput => "The grave reservation is no longer available.",
						_ => "An ingredient changed and can no longer be reserved. Check the materials before trying again."
					});
					return false;
				}
            }
        }

        if (!graveWork) HandleSkillCheck(character, component);
        ItemQuality referenceQuality = graveWork ? ItemQuality.Standard : GetReferenceQuality(character, component);

        string echo;
        if (component.HasFailed)
        {
            echo = FailPhaseEchoes.ElementAt(phase - 1);
            foreach (KeyValuePair<long, ICraftProduct> product in _failProducts.Where(x =>
                         _craftFailProductProducedPhases.ContainsKey(x.Key) &&
                         _craftFailProductProducedPhases[x.Key] <= phase &&
                         !component.ProducedProducts.ContainsKey(x.Value)))
            {
                var produced = product.Value.ProduceProduct(component, referenceQuality);
                component.ProducedProducts[product.Value] = produced;
                if (produced is ICraftProductDataWithItems items)
                {
                    ItemOwnershipService.AssignOwner(items.Products, character);
					if (product.Value is SimpleProduct simple) simple.ApplyFinish(character, items.Products);
                }
            }
        }
        else
        {
            echo = PhaseEchoes.ElementAt(phase - 1);
            foreach (KeyValuePair<long, ICraftProduct> product in _products.Where(x =>
                         _craftProductProducedPhases.ContainsKey(x.Key) &&
                         _craftProductProducedPhases[x.Key] <= phase &&
                         !component.ProducedProducts.ContainsKey(x.Value)))
            {
                var produced = CraftSpecialisation.Produce(character, component, product.Value, referenceQuality);
                component.ProducedProducts[product.Value] = produced;
                if (produced is ICraftProductDataWithItems items)
                {
                    ItemOwnershipService.AssignOwner(items.Products, character);
					if (product.Value is SimpleProduct simple) simple.ApplyFinish(character, items.Products);
                }
            }
        }

        effect.NextPhaseDuration = phaseLength;
        character.OutputHandler.Handle(ProduceEmoteOutput(echo, component, results, character));
        return true;
    }

    // Most crafts release at the start of the last phase. Completion products wait for that phase to elapse.
    internal TimeSpan DisplayedDuration => TimeSpan.FromMilliseconds(
        (Products.Any(x => x is ICraftProductOnSuccessfulCompletion) ? PhaseLengths : PhaseLengths.SkipLast(1))
        .Sum(x => x.TotalMilliseconds));

    public string DisplayCraft(ICharacter character)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Craft: {Name?.Colour(Telnet.Cyan) ?? "Unnamed Craft".Colour(Telnet.Red)}");

        sb.AppendLineColumns((uint)character.LineFormatLength, 3,
            $"Category: {Category?.Colour(Telnet.Green) ?? "None".Colour(Telnet.Red)}",
            $"Interruptable: {(Interruptable ? "Yes".Colour(Telnet.Green) : "No".Colour(Telnet.Red))}",
            $"Total Length: {DisplayedDuration.Describe(character).ColourValue()}"
        );
        sb.AppendLineColumns((uint)character.LineFormatLength, 3,
            $"Skill: {CheckTrait?.Name.Colour(Telnet.Green) ?? "None".Colour(Telnet.Red)}",
            $"Difficulty: {CheckDifficulty.Describe().Colour(Telnet.Green)}",
            $"Type: {(IsPracticalCheck ? "Practical" : "Theoretical").ColourValue()}"
        );
        if (CheckTrait is ISkillDefinition sd && !sd.Improver.CanImprove(character, character.GetTrait(sd),
                CheckDifficulty, IsPracticalCheck ? TraitUseType.Practical : TraitUseType.Theoretical, true))
        {
            sb.AppendLine($"Warning: You cannot improve your skill with this craft.".Colour(Telnet.Red));
        }

        sb.AppendLine();
        sb.AppendLine($"Blurb: {Blurb.ColourCommand()}");
        if (Tools.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Required Tools:");
            foreach (ICraftTool tool in Tools)
            {
                sb.AppendLine(
                    $"\t{tool.HowSeen(character).ColourIncludingReset(Telnet.Yellow)} {$"[{tool.DesiredState.Describe()}]".ColourValue()}{(tool.UseToolDuration ? " [Use]".Colour(Telnet.Red) : "")}");
            }
        }

        if (Inputs.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Inputs:");
            foreach (ICraftInput input in Inputs)
            {
                sb.AppendLine($"\t{input.HowSeen(character).ColourIncludingReset(Telnet.Yellow)}");
            }
        }

        if (Products.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Products:");
            foreach (ICraftProduct product in Products)
            {
                sb.AppendLine($"\t{product.HowSeen(character).ColourIncludingReset(Telnet.Yellow)}");
            }
        }

        if (FailProducts.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Fail Products:");
            foreach (ICraftProduct product in FailProducts)
            {
                sb.AppendLine($"\t{product.HowSeen(character).ColourIncludingReset(Telnet.Yellow)}");
            }
        }

        return sb.ToString();
    }

    public TimeSpan DurationForPhase(int phase)
    {
        return PhaseLengths.ElementAt(phase - 1);
    }

    public int LastPhase => PhaseLengths.Count();


    #region Overrides of EditableItem

    public string HelpText => @"You can use the following options with this command:

	#3name <name>#0 - sets the name of the craft
	#3category <category>#0 - sets the category of the craft
	#3blurb <blurb>#0 - sets the blurb that explains what the craft does and how to use it
	#3action <tag>#0 - appended to player's long description while working on the craft
	#3item <ldesc>#0 - the description of the crafting item made to track progress
	#3interupt#0 - toggles whether this craft can be interrupted and resumed
	#3appear <prog>#0 - set the prog that controls appearance in CRAFTS
	#3can <prog>#0 - set the prog that controls whether a player can use the craft
	#3why <prog>#0 - sets the prog that gives error messages about the CAN prog.
	#3onstart <prog>#0 - a prog that fires when the craft begins
	#3onfinish <prog>#0 - a prog that fires when the craft ends
	#3oncancel <prog>#0 - a prog that fires when the craft is cancelled.
	#3check <free rolls> <trait> <difficulty>#0 - sets the check for the craft
	#3practical#0 - toggles whether the skill check is a practical or theory check
	#3threshold <outcome>#0 - sets the minimum outcome required on the check to pass
	#3phase add <seconds> ""<echo>"" [""<failecho>""]#0 - adds a new craft phase
	#3phase edit <number> <seconds> ""<echo>"" [""<failecho>""]#0 - changes an existing phase
	#3phase remove <number>#0 - removes a phase
	#3phase swap <phase1> <phase2>#0 - swaps the order of two phases
	#3phase exertion <phase> <level>#0 - sets the exertion level associated with this craft phase
	#3phase stamina <phase> <stamina>#0 - sets the stamina cost of a craft phase
	#3failphase <number>#0 - sets a phase to be where the check is made
	#3input add <type>#0 - adds a new input of the specified type
	#3input remove <number>#0 - removes an input
	#3input <number> <...>#0 - configures an input. See individual inputs for more info
	#3tool add <type>#0 - adds a new tool
	#3tool remove <number>#0 - removes a tool
	#3tool <number> <...>#0 - configures a tool. See individual tool for more info
	#3product add <type>#0 - adds a product
	#3product remove <number>#0 - removes a product
	#3product <number> <...>#0 - configures a product. See individual product for more info.
	#3failproduct add <type>#0 - adds a fail product
	#3failproduct remove <number>#0 - removes a fail product
	#3failproduct <number> <...>#0 - configures a fail product. See individual product for more info.";

    /// <summary>Handles OLC Building related commands from an Actor</summary>
    /// <param name="actor">The ICharacter requesting the edit</param>
    /// <param name="command">The command they have entered</param>
    /// <returns>True if anything was changed, false if the command was invalid or did not change anything</returns>
    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "practical":
            case "theory":
            case "theoretical":
                return BuildingCommandPractical(actor);
            case "category":
                return BuildingCommandCategory(actor, command);
            case "blurb":
                return BuildingCommandBlurb(actor, command);
            case "action":
                return BuildingCommandAction(actor, command);
            case "item":
            case "progress":
                return BuildingCommandItem(actor, command);
            case "fail":
            case "failphase":
            case "fail_phase":
                return BuildingCommandFailPhase(actor, command);
            case "phase":
                return BuildingCommandPhase(actor, command);
            case "input":
                return BuildingCommandInput(actor, command);
            case "tool":
                return BuildingCommandTool(actor, command);
            case "product":
                return BuildingCommandProduct(actor, command);
            case "failproduct":
            case "fail_product":
            case "fp":
                return BuildingCommandFailProduct(actor, command);
            case "interrupt":
            case "interruptable":
            case "stopable":
            case "stop":
            case "cancel":
            case "interupt":
            case "interuptable":
                return BuildingCommandInterruptable(actor, command);
            case "check":
                return BuildingCommandCheck(actor, command);
            case "threshold":
                return BuildingCommandFailThreshold(actor, command);
            case "appear":
            case "appearprog":
            case "appear_prog":
            case "show":
            case "showprog":
            case "show_prog":
                return BuildingCommandAppear(actor, command);
            case "can":
            case "canuse":
            case "canuseprog":
                return BuildingCommandCanUseProg(actor, command);
            case "why":
            case "whyprog":
            case "whycant":
            case "whycantuse":
            case "whycantuseprog":
            case "whycannot":
            case "whycannotuse":
            case "whycannotuseprog":
                return BuildingCommandWhyCannotUseProg(actor, command);
            case "onstart":
                return BuildingCommandOnStartProg(actor, command);
            case "onfinish":
            case "oncomplete":
            case "onend":
                return BuildingCommandOnFinishProg(actor, command);
            case "oncancel":
                return BuildingCommandOnCancelProg(actor, command);
            default:
                actor.OutputHandler.Send(HelpText.SubstituteANSIColour());
                return false;
        }
    }

    private void RecalculatePhaseNumbers()
    {
        int i = 1;
        foreach (ICraftPhase phase in _craftPhases)
        {
            phase.PhaseNumber = i++;
        }

        CraftChanged = true;
    }

    private bool BuildingCommandPractical(ICharacter actor)
    {
        IsPracticalCheck = !IsPracticalCheck;
        CraftChanged = true;
        if (IsPracticalCheck)
        {
            actor.OutputHandler.Send(
                "The skill check associated with this craft is now practical, rather than theoretical.");
        }
        else
        {
            actor.OutputHandler.Send(
                "The skill check associated with this craft is now theoretical, rather than practical.");
        }

        return true;
    }

    private bool BuildingCommandItem(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                $"What do you want the description of the item created to track progress for this craft to be? Note, it should be a passive construction like {"a sword being forged".Colour(Telnet.BoldCyan)}.");
            return false;
        }

        ActiveCraftItemSDesc = command.SafeRemainingArgument.ToLowerInvariant();
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"That craft now has the active craft item description {ActiveCraftItemSDesc.Colour(Telnet.BoldCyan)}.");
        return true;
    }

    private bool BuildingCommandFailProduct(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "add":
            case "new":
                return BuildingCommandFailProductAdd(actor, command);
            case "remove":
            case "delete":
            case "rem":
            case "del":
                return BuildingCommandFailProductRemove(actor, command);
        }

        if (!string.IsNullOrEmpty(command.Last) && int.TryParse(command.Last, out int value))
        {
            if (_orderedFailProducts.Count < value || value <= 0)
            {
                actor.OutputHandler.Send(
                    $"There are {_orderedFailProducts.Count} fail products for you to edit. You must specify which one.");
                return false;
            }

            return _orderedFailProducts[value - 1].BuildingCommand(actor, command);
        }

        actor.OutputHandler.Send(
            "You must either add a new fail product, delete an existing one, or specify the number of the fail product you want to edit.");
        return false;
    }

    private bool BuildingCommandFailProductRemove(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which product do you want to delete?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send(
                $"There are {_orderedProducts.Count} products for you to edit. You must specify which one.");
            return false;
        }

        if (_orderedFailProducts.Count < value || value <= 0)
        {
            actor.OutputHandler.Send(
                $"There are {_orderedProducts.Count} products for you to edit. You must specify which one.");
            return false;
        }

        ICraftProduct product = _orderedFailProducts[value - 1];
        _failProducts.Remove(product.Id);
        _orderedFailProducts.RemoveAt(value - 1);
        CraftChanged = true;
        actor.OutputHandler.Send($"You delete the {value.ToOrdinal()} fail product, {product.Name}.");
        return true;
    }

    private bool BuildingCommandFailProductAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What type of product do you want to add?\nValid types are: {CraftProductFactory.Factory.ValidBuilderTypes.ListToString()}");
            return false;
        }

        Gameworld.SaveManager.Flush();
        ICraftProduct newProduct = CraftProductFactory.Factory.LoadProduct(command.PopSpeech(), this, Gameworld, true);
        if (newProduct == null)
        {
            actor.OutputHandler.Send(
                $"There is no such product type to add.\nValid types are: {CraftProductFactory.Factory.ValidBuilderTypes.ListToString()}");
            return false;
        }

        _orderedFailProducts.Add(newProduct);
        _failProducts.Add(newProduct.Id, newProduct);
        actor.OutputHandler.Send(
            $"You add a new fail product at position {_orderedFailProducts.Count} (referred to with $f{_orderedFailProducts.Count}).");
        return true;
    }

    private bool BuildingCommandProduct(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "add":
            case "new":
                return BuildingCommandProductAdd(actor, command);
            case "remove":
            case "delete":
            case "rem":
            case "del":
                return BuildingCommandProductRemove(actor, command);
        }

        if (!string.IsNullOrEmpty(command.Last) && int.TryParse(command.Last, out int value))
        {
            if (_orderedProducts.Count < value || value <= 0)
            {
                actor.OutputHandler.Send(
                    $"There are {_orderedProducts.Count} products for you to edit. You must specify which one.");
                return false;
            }

            return _orderedProducts[value - 1].BuildingCommand(actor, command);
        }

        actor.OutputHandler.Send(
            "You must either add a new product, delete an existing one, or specify the number of the product you want to edit.");
        return false;
    }

    private bool BuildingCommandProductRemove(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which product do you want to delete?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send(
                $"There are {_orderedProducts.Count} products for you to edit. You must specify which one.");
            return false;
        }

        if (_orderedProducts.Count < value || value <= 0)
        {
            actor.OutputHandler.Send(
                $"There are {_orderedProducts.Count} products for you to edit. You must specify which one.");
            return false;
        }

        ICraftProduct product = _orderedProducts[value - 1];
        _products.Remove(product.Id);
        _orderedProducts.RemoveAt(value - 1);
        CraftChanged = true;
        product.Changed = false;
        Gameworld.SaveManager.Abort(product);
        actor.OutputHandler.Send($"You delete the {value.ToOrdinal()} product, {product.Name}.");
        return true;
    }

    private bool BuildingCommandProductAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What type of product do you want to add?\nValid types are: {CraftProductFactory.Factory.ValidBuilderTypes.ListToString()}");
            return false;
        }

        Gameworld.SaveManager.Flush();
        ICraftProduct newProduct = CraftProductFactory.Factory.LoadProduct(command.PopSpeech(), this, Gameworld, false);
        if (newProduct == null)
        {
            actor.OutputHandler.Send(
                $"There is no such product type to add.\nValid types are: {CraftProductFactory.Factory.ValidBuilderTypes.ListToString()}");
            return false;
        }

        _orderedProducts.Add(newProduct);
        _products.Add(newProduct.Id, newProduct);

        actor.OutputHandler.Send(
            $"You add a new product at position {_orderedProducts.Count} (referred to with $p{_orderedProducts.Count}).");
        return true;
    }

    private bool BuildingCommandTool(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "add":
            case "new":
                return BuildingCommandToolAdd(actor, command);
            case "remove":
            case "delete":
            case "rem":
            case "del":
                return BuildingCommandToolRemove(actor, command);
        }

        if (!string.IsNullOrEmpty(command.Last) && int.TryParse(command.Last, out int value))
        {
            if (_orderedTools.Count < value || value <= 0)
            {
                actor.OutputHandler.Send(
                    $"There are {_orderedTools.Count} tools for you to edit. You must specify which one.");
                return false;
            }

            return _orderedTools[value - 1].BuildingCommand(actor, command);
        }

        actor.OutputHandler.Send(
            "You must either add a new tools, delete an existing one, or specify the number of the tool you want to edit.");
        return false;
    }

    private bool BuildingCommandToolRemove(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which tool do you want to delete?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send(
                $"There are {_orderedTools.Count} tools for you to edit. You must specify which one.");
            return false;
        }

        if (_orderedTools.Count < value || value <= 0)
        {
            actor.OutputHandler.Send(
                $"There are {_orderedTools.Count} tools for you to edit. You must specify which one.");
            return false;
        }

        ICraftTool tool = _orderedTools[value - 1];
        _tools.Remove(tool.Id);
        _orderedTools.RemoveAt(value - 1);
        foreach (KeyValuePair<int, HashSet<long>> item in _craftToolUsagePhases)
        {
            item.Value.Remove(tool.Id);
        }

        foreach (KeyValuePair<int, HashSet<long>> item in _craftToolUsageFailPhases)
        {
            item.Value.Remove(tool.Id);
        }

        CraftChanged = true;
        tool.Changed = false;
        Gameworld.SaveManager.Abort(tool);
        actor.OutputHandler.Send($"You delete the {value.ToOrdinal()} tool, {tool.Name}.");
        return true;
    }

    private bool BuildingCommandToolAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What type of tool do you want to add?\nValid types are: {CraftToolFactory.Factory.ValidBuilderTypes.ListToString()}");
            return false;
        }

        Gameworld.SaveManager.Flush();
        ICraftTool newTool = CraftToolFactory.Factory.LoadTool(command.PopSpeech(), this, Gameworld);
        if (newTool == null)
        {
            actor.OutputHandler.Send(
                $"There is no such tool type to add.\nValid types are: {CraftToolFactory.Factory.ValidBuilderTypes.ListToString()}");
            return false;
        }

        _orderedTools.Add(newTool);
        _tools.Add(newTool.Id, newTool);
        actor.OutputHandler.Send(
            $"You add a new tool at position {_orderedTools.Count} (referred to with $t{_orderedTools.Count}).");
        return true;
    }

    private bool BuildingCommandInput(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "add":
            case "new":
                return BuildingCommandInputAdd(actor, command);
            case "remove":
            case "delete":
            case "rem":
            case "del":
                return BuildingCommandInputRemove(actor, command);
        }

        if (!string.IsNullOrEmpty(command.Last) && int.TryParse(command.Last, out int value))
        {
            if (_orderedInputs.Count < value || value <= 0)
            {
                actor.OutputHandler.Send(
                    $"There are {_orderedInputs.Count} inputs for you to edit. You must specify which one.");
                return false;
            }

            return _orderedInputs[value - 1].BuildingCommand(actor, command);
        }

        actor.OutputHandler.Send(
            "You must either add a new input, delete an existing one, or specify the number of the input you want to edit.");
        return false;
    }

    private bool BuildingCommandInputRemove(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which input do you want to delete?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send(
                $"There are {_orderedInputs.Count} inputs for you to edit. You must specify which one.");
            return false;
        }

        if (_orderedInputs.Count < value || value <= 0)
        {
            actor.OutputHandler.Send(
                $"There are {_orderedInputs.Count} inputs for you to edit. You must specify which one.");
            return false;
        }

        ICraftInput input = _orderedInputs[value - 1];
        _inputs.Remove(input.Id);
        _orderedInputs.RemoveAt(value - 1);
        CraftChanged = true;
        input.Changed = false;
        Gameworld.SaveManager.Abort(input);
        actor.OutputHandler.Send($"You delete the {value.ToOrdinal()} input, {input.Name}.");
        return true;
    }

    private bool BuildingCommandInputAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What type of input do you want to add?\nValid types are: {CraftInputFactory.Factory.ValidBuilderTypes.ListToString()}");
            return false;
        }

        Gameworld.SaveManager.Flush();
        ICraftInput newInput = CraftInputFactory.Factory.LoadInput(command.PopSpeech(), this, Gameworld);
        if (newInput == null)
        {
            actor.OutputHandler.Send(
                $"There is no such input type to add.\nValid types are: {CraftInputFactory.Factory.ValidBuilderTypes.ListToString()}");
            return false;
        }

        _orderedInputs.Add(newInput);
        _inputs.Add(newInput.Id, newInput);
        actor.OutputHandler.Send(
            $"You add a new input at position {_orderedInputs.Count} (referred to with $i{_orderedInputs.Count}).");
        return true;
    }

    private bool BuildingCommandPhase(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Do you want to #3add#0, #3remove#0, #3edit#0, #3swap#0 or set #3stamina#0 or an #3exertion#0 for a phase?".SubstituteANSIColour());
            return false;
        }

        switch (command.PopSpeech())
        {
            case "add":
            case "new":
                return BuildingCommandPhaseAdd(actor, command);
            case "remove":
            case "rem":
            case "del":
            case "delete":
                return BuildingCommandPhaseRemove(actor, command);
            case "edit":
            case "set":
                return BuildingCommandPhaseEdit(actor, command);
            case "swap":
                return BuildingCommandPhaseSwap(actor, command);
            case "exertion":
            case "exert":
                return BuildingCommandPhaseExertion(actor, command);
            case "stamina":
                return BuildingCommandPhaseStamina(actor, command);
            default:
                actor.OutputHandler.Send("Do you want to #3add#0, #3remove#0, #3edit#0, #3swap#0 or set #3stamina#0 or an #3exertion#0 for a phase?".SubstituteANSIColour());
                return false;
        }
    }

    private bool BuildingCommandPhaseAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a phase length, a phase echo, and optionally a fail echo.");
            return false;
        }

        if (!TryParsePhaseLength(actor, command.PopSpeech(), out double value))
        {
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a phase length, a phase echo, and optionally a fail echo.");
            return false;
        }

        string phaseText = command.PopSpeech();
        string failText = command.IsFinished ? phaseText : command.PopSpeech();
        _craftPhases.Add(new CraftPhase(this, _craftPhases.Count + 1, value, phaseText, failText));
        RecalculatePhaseNumbers();
        CraftChanged = true;
        actor.OutputHandler.Send("You add the specified phase to the craft.");
        return true;
    }

    private bool BuildingCommandPhaseRemove(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which phase do you want to remove?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int value) || value <= 0 || value > LastPhase)
        {
            actor.OutputHandler.Send(
                $"You must specify a valid phase. There are currently {_craftPhases.Count.ToStringN0Colour(actor)} phases.");
            return false;
        }

        _craftPhases.RemoveAt(value - 1);
        RecalculatePhaseNumbers();
        CraftChanged = true;
        actor.OutputHandler.Send($"You remove the {value.ToOrdinal()} phase.");
        return true;
    }

    private bool BuildingCommandPhaseEdit(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which phase do you want to edit?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index) || index <= 0 || index > LastPhase)
        {
            actor.OutputHandler.Send(
                $"You must specify a valid phase. There are currently {_craftPhases.Count} phases.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a phase length, a phase echo, and optionally a fail echo.");
            return false;
        }

        if (!TryParsePhaseLength(actor, command.PopSpeech(), out double seconds))
        {
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must specify a phase length, a phase echo, and optionally a fail echo.");
            return false;
        }

        string phaseText = command.PopSpeech();
        string failText = command.IsFinished ? phaseText : command.PopSpeech();
        _craftPhases[index - 1] = new CraftPhase(this, index, seconds, phaseText, failText);
        RecalculatePhaseNumbers();
        CraftChanged = true;
        actor.OutputHandler.Send($"You edit the {index.ToOrdinal()} phase of the craft.");
        return true;
    }

    private bool BuildingCommandPhaseSwap(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which phase do you want to swap?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int value) || value <= 0 || value > LastPhase)
        {
            actor.OutputHandler.Send(
                $"You must specify a valid phase. There are currently {_craftPhases.Count} phases.");
            return false;
        }


        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which phase do you want to swap it with?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int value2) || value2 <= 0 || value2 > LastPhase)
        {
            actor.OutputHandler.Send(
                $"You must specify a valid phase. There are currently {_craftPhases.Count} phases.");
            return false;
        }

        if (value == value2)
        {
            actor.OutputHandler.Send("You cannot swap a phase with itself.");
            return false;
        }

        _craftPhases.SwapByIndex(value - 1, value2 - 1);
        RecalculatePhaseNumbers();
        CraftChanged = true;
        actor.OutputHandler.Send($"You swap the {value.ToOrdinal()} and {value2.ToOrdinal()} phases.");
        return true;
    }

    private bool BuildingCommandPhaseExertion(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which phase do you want to edit?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index) || index <= 0 || index > LastPhase)
        {
            actor.OutputHandler.Send(
                $"You must specify a valid phase. There are currently {_craftPhases.Count} phases.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"You must specify a valid exertion value.\nValid values are {Enum.GetValues<ExertionLevel>().ListToColouredString()}.");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParseEnum<ExertionLevel>(out ExertionLevel value))
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid exertion value.\nValid values are {Enum.GetValues<ExertionLevel>().ListToColouredString()}.");
            return false;
        }

        _craftPhases[index - 1].ExertionLevel = value;
        CraftChanged = true;
        actor.OutputHandler.Send($"The {index.ToOrdinal().ColourValue()} phase now sets exertion to {value.Describe().ColourValue()}.");
        return true;
    }

    private bool BuildingCommandPhaseStamina(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which phase do you want to edit?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index) || index <= 0 || index > LastPhase)
        {
            actor.OutputHandler.Send(
                $"You must specify a valid phase. There are currently {_craftPhases.Count} phases.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"You must specify a valid stamina cost.");
            return false;
        }

        if (!double.TryParse(command.SafeRemainingArgument, out double value) || value < 0.0)
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid number greater than or equal to zero.");
            return false;
        }

        _craftPhases[index - 1].StaminaUsage = value;
        CraftChanged = true;
        actor.OutputHandler.Send($"The {index.ToOrdinal().ColourValue()} phase now uses {value.ToStringN2Colour(actor)} stamina.");
        return true;
    }

    private bool BuildingCommandFailThreshold(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which outcome do you want to set as the fail threshold? See SHOW OUTCOMES for a list of possible outcomes.");
            return false;
        }

        if (!CheckExtensions.GetOutcome(command.SafeRemainingArgument, out Outcome outcome))
        {
            actor.OutputHandler.Send("That is not a valid outcome. See SHOW OUTCOMES for a list of possible outcomes.");
            return false;
        }

        FailThreshold = outcome;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"This craft will now be considered to have failed it an outcome of {FailThreshold.DescribeColour()} or worse is rolled on the check.");
        return true;
    }

    private bool BuildingCommandFailPhase(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int value) || value < 0 ||
            value > LastPhase)
        {
            actor.OutputHandler.Send(
                "Which phase do you want to do the success check on, and split into pass/failure thereafter?");
            return false;
        }

        FailPhase = value;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"This craft will now do its success check and split into pass/failure on the {FailPhase.ToOrdinal()} phase.");
        return true;
    }

    #region Building SubCommands

    private bool BuildingCommandOnCancelProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog do you want to execute when the craft is cancelled?");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("none"))
        {
            OnUseProgCancel = null;
            CraftChanged = true;
            actor.OutputHandler.Send("This craft no longer uses a prog upon cancellation.");
            return true;
        }

        IFutureProg prog = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.MatchesParameters(new[] { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} does not comply.");
            return false;
        }

        OnUseProgCancel = prog;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"This craft now executes the prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} when cancelled.");
        return true;
    }

    private bool BuildingCommandOnFinishProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog do you want to execute when the craft is finished?");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("none"))
        {
            OnUseProgComplete = null;
            CraftChanged = true;
            actor.OutputHandler.Send("This craft no longer uses a prog upon finish.");
            return true;
        }

        IFutureProg prog = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.MatchesParameters(new[] { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} does not comply.");
            return false;
        }

        OnUseProgComplete = prog;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"This craft now executes the prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} when finished.");
        return true;
    }

    private bool BuildingCommandOnStartProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog do you want to execute when the craft is started?");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("none"))
        {
            OnUseProgStart = null;
            CraftChanged = true;
            actor.OutputHandler.Send("This craft no longer uses a prog upon start up.");
            return true;
        }

        IFutureProg prog = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.MatchesParameters(new[] { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} does not comply.");
            return false;
        }

        OnUseProgStart = prog;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"This craft now executes the prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} when begun.");
        return true;
    }

    private bool BuildingCommandWhyCannotUseProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog do you want to use for sending a message when people can't use this craft?");
            return false;
        }

        IFutureProg prog = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (prog.ReturnType != ProgVariableTypes.Text)
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that returns text. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} instead returns {prog.ReturnType.Describe().Colour(Telnet.Cyan)}.");
            return false;
        }

        if (!prog.MatchesParameters(new[] { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} does not comply.");
            return false;
        }

        WhyCannotUseProg = prog;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"This craft now uses the prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} to get an error message when the craft can't be used.");
        return true;
    }

    private bool BuildingCommandCanUseProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog do you want to use for determining whether a character can use this craft?");
            return false;
        }

        IFutureProg prog = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (prog.ReturnType != ProgVariableTypes.Boolean)
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that returns boolean. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} instead returns {prog.ReturnType.Describe().Colour(Telnet.Cyan)}.");
            return false;
        }

        if (!prog.MatchesParameters(new[] { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} does not comply.");
            return false;
        }

        CanUseProg = prog;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"This craft now uses the prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} to determine whether characters can use it.");
        return true;
    }

    private bool BuildingCommandAppear(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog do you want to use for determining whether this craft should appear in people's craft lists?");
            return false;
        }

        IFutureProg prog = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (prog.ReturnType != ProgVariableTypes.Boolean)
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that returns boolean. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} instead returns {prog.ReturnType.Describe().Colour(Telnet.Cyan)}.");
            return false;
        }

        if (!prog.MatchesParameters(new[] { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter. The prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} does not comply.");
            return false;
        }

        AppearInCraftsListProg = prog;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"This craft now uses the prog {$"{prog.FunctionName}".FluentTagMXP("send", $"href='show futureprog {prog.Id}'")} to determine whether it appears in character craft lists.");
        return true;
    }

    private bool BuildingCommandCheck(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "The syntax for this building sub command is check <free check rolls for improvement> <trait> <difficulty>, e.g. check 3 blacksmithing easy.");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int checks) || checks < 0)
        {
            actor.OutputHandler.Send("You must specify a number of free skill check rolls for improvement.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "The syntax for this building sub command is check <free check rolls for improvement> <trait> <difficulty>, e.g. check 3 blacksmithing easy.");
            return false;
        }

        ITraitDefinition trait = long.TryParse(command.PopSpeech(), out long value)
            ? Gameworld.Traits.Get(value)
            : Gameworld.Traits.GetByName(command.Last);
        if (trait == null)
        {
            actor.OutputHandler.Send("There is no such trait.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "The syntax for this building sub command is check <free check rolls for improvement> <trait> <difficulty>, e.g. check 3 blacksmithing easy.");
            return false;
        }

        if (!CheckExtensions.GetDifficulty(command.SafeRemainingArgument, out Difficulty difficulty))
        {
            actor.OutputHandler.Send("That is not a valid difficulty.");
            return false;
        }

        CheckTrait = trait;
        CheckDifficulty = difficulty;
        FreeSkillChecks = checks;
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"That craft will now give {FreeSkillChecks.ToString("N0", actor).Colour(Telnet.Green)} free skill checks, and uses the trait {trait.Name.Colour(Telnet.Green)} at a difficulty of {CheckDifficulty.Describe().Colour(Telnet.Green)}");
        return true;
    }

    private bool BuildingCommandInterruptable(ICharacter actor, StringStack command)
    {
        Interruptable = !Interruptable;
        CraftChanged = true;
        actor.OutputHandler.Send($"This craft is {(Interruptable ? "now" : "no longer")} interruptable.");
        return true;
    }

    private bool BuildingCommandAction(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                $"What do you want the action description for this craft to be? Note, it should be a gerund like {"milking a cow".Colour(Telnet.BoldCyan)}.");
            return false;
        }

        ActionDescription = command.SafeRemainingArgument.ToLowerInvariant();
        CraftChanged = true;
        actor.OutputHandler.Send(
            $"That craft now has the action description {ActionDescription.Colour(Telnet.BoldCyan)}.");
        return true;
    }

    private bool BuildingCommandBlurb(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What do you want the blurb for this craft to be?");
            return false;
        }

        Blurb = command.SafeRemainingArgument.ToLowerInvariant();
        CraftChanged = true;
        actor.OutputHandler.Send($"That craft now has the blurb {Blurb.Colour(Telnet.Yellow)}.");
        return true;
    }

    private bool BuildingCommandCategory(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What category do you want this craft to be in?");
            return false;
        }

        Category = command.SafeRemainingArgument.ToLowerInvariant().Proper();
        CraftChanged = true;
        actor.OutputHandler.Send($"That craft is now in the {Category.Colour(Telnet.Cyan)} category.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What name do you want this craft to go by?");
            return false;
        }

        string name = command.SafeRemainingArgument;
        if (Gameworld.Crafts.Any(x => x.Id != Id && x.Name.EqualTo(name)))
        {
            actor.Send("There is already a different craft going by that name. Craft names must be unique.");
            return false;
        }

        _name = name.ToLowerInvariant();
        CraftChanged = true;
        actor.OutputHandler.Send($"That craft is now named {_name.Colour(Telnet.Cyan)}.");
        return true;
    }

    #endregion

    public override string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine(EditHeader().GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();

        sb.AppendLineColumns((uint)actor.LineFormatLength, 3,
            $"Name: {Name.Colour(Telnet.Green)}",
            $"Category: {Category.Colour(Telnet.Green)}",
            $"Valid: {(_craftIsValid ? "Yes".Colour(Telnet.Green) : "No".Colour(Telnet.Red))}"
        );
        sb.AppendLine($"Blurb: {Blurb.ColourCommand()}");
        sb.AppendLine($"Status: {Status.DescribeEnum(true).ColourValue()}");
        sb.AppendLine($"Action: {ActionDescription.Colour(Telnet.Green)}");
        sb.AppendLine($"In-Progress Item Desc: {ActiveCraftItemSDesc.Colour(Telnet.Green)}");
        sb.AppendLine();
        sb.AppendLineColumns((uint)actor.LineFormatLength, 3,
            $"Appear Prog: {(AppearInCraftsListProg != null ? $"{AppearInCraftsListProg.FunctionName} (#{AppearInCraftsListProg.Id})".FluentTagMXP("send", $"href='show futureprog {AppearInCraftsListProg.Id}'") : "None".Colour(Telnet.Red))}",
            $"CanUse Prog: {(CanUseProg != null ? $"{CanUseProg.FunctionName} (#{CanUseProg.Id})".FluentTagMXP("send", $"href='show futureprog {CanUseProg.Id}'") : "None".Colour(Telnet.Red))}",
            $"WhyCantUse Prog: {(WhyCannotUseProg != null ? $"{WhyCannotUseProg.FunctionName} (#{WhyCannotUseProg.Id})".FluentTagMXP("send", $"href='show futureprog {WhyCannotUseProg.Id}'") : "None".Colour(Telnet.Red))}"
        );
        sb.AppendLineColumns((uint)actor.LineFormatLength, 3,
            $"OnStart Prog: {(OnUseProgStart != null ? $"{OnUseProgStart.FunctionName} (#{OnUseProgStart.Id})".FluentTagMXP("send", $"href='show futureprog {OnUseProgStart.Id}'") : "None".Colour(Telnet.Red))}",
            $"OnCancel Prog: {(OnUseProgCancel != null ? $"{OnUseProgCancel.FunctionName} (#{OnUseProgCancel.Id})".FluentTagMXP("send", $"href='show futureprog {OnUseProgCancel.Id}'") : "None".Colour(Telnet.Red))}",
            $"OnFinish Prog: {(OnUseProgComplete != null ? $"{OnUseProgComplete.FunctionName} (#{OnUseProgComplete.Id})".FluentTagMXP("send", $"href='show futureprog {OnUseProgComplete.Id}'") : "None".Colour(Telnet.Red))}"
        );
        sb.AppendLineColumns((uint)actor.LineFormatLength, 3,
            $"Trait: {CheckTrait?.Name.Colour(Telnet.Green) ?? "None".Colour(Telnet.Red)}",
            $"Difficulty: {CheckDifficulty.Describe().Colour(Telnet.Cyan)}",
            $"Threshold: {FailThreshold.DescribeColour()}"
        );
        sb.AppendLineColumns((uint)actor.LineFormatLength, 3,
            $"Free Checks: {FreeSkillChecks.ToString("N0", actor).Colour(Telnet.Green)}",
            $"Fail Phase: {FailPhase.ToString("N0", actor).Colour(Telnet.Green)}",
            $"Interruptable: {Interruptable.ToString(actor).Colour(Telnet.Green)}"
        );
        sb.AppendLine($"Check Type: {(IsPracticalCheck ? "Practical" : "Theoretical").ColourValue()}");
        sb.AppendLine($"Quality Formula: {QualityFormula.OriginalFormulaText.ColourCommand()}");
        sb.AppendLine();
        sb.AppendLine("Phases".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();

        StringBuilder sb2 = new();
        List<List<string>> phaseStrings = new();
        foreach (ICraftPhase phase in _craftPhases)
        {
            phaseStrings.Add([
                phase.PhaseNumber.ToStringN0(actor).Colour(Telnet.Cyan),
                DescribePhaseLength(phase, actor),
                phase.StaminaUsage.ToStringN2Colour(actor),
                phase.ExertionLevel.Describe(),
                phase.Echo
            ]);
            if (!phase.Echo.EqualTo(phase.FailEcho))
            {
                phaseStrings.Add([
                    "Fail".ColourError(),
                    "",
                    "",
                    "",
                    phase.FailEcho
                ]);
            }
        }
        sb.AppendLine(StringUtilities.GetTextTable(
            phaseStrings,
            new List<string>
            {
                "Phase",
                "Timespan",
                "Stamina",
                "Exertion",
                "Echo"
            },
            1000,
            true,
            Telnet.Yellow,
            -1,
            actor.Account.UseUnicode
        ));

        //foreach (var phase in _craftPhases)
        //{
        //	sb2.AppendLine();
        //	if (phase.Echo.EqualTo(phase.FailEcho))
        //	{
        //		sb2.AppendLine($"\t{phase.PhaseNumber.ToStringN0(actor)}) {TimeSpan.FromSeconds(phase.PhaseLengthInSeconds).DescribePreciseBrief(actor).ColourValue()} -> \"{phase.Echo.ColourCommand()}\"");
        //	}
        //	else
        //	{
        //		sb2.AppendLine($"\t{phase.PhaseNumber.ToStringN0(actor)}) {TimeSpan.FromSeconds(phase.PhaseLengthInSeconds).DescribePreciseBrief(actor).ColourValue()} -> \"{phase.Echo.ColourCommand()}\"\n\n\t{new string(' ', $"{phase.PhaseNumber.ToStringN0(actor)}) {TimeSpan.FromSeconds(phase.PhaseLengthInSeconds).DescribePreciseBrief(actor).ColourValue()}".RawTextLength() - 4)}{"fail".ColourError()} -> {$"\"{phase.FailEcho}\"".Colour(Telnet.Yellow)}");
        //	}
        //}

        //sb.Append(sb2.ToString().Wrap(actor.InnerLineFormatLength));

        sb.AppendLine();
        sb.AppendLine("Inputs".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        int index = 0;
        sb.AppendLine(StringUtilities.GetTextTable(
            from item in _orderedInputs
            let i = ++index
            select new List<string>
            {
                $"$i{i}",
                item.HowSeen(actor),
                item.InputType,
                _craftInputConsumedPhases[item.Id].ToString("N0", actor)
            },
            [
                "Name",
                "Description",
                "Type",
                "Consumed Phase"
            ],
            actor,
            Telnet.Yellow
        ));

        sb.AppendLine();
        sb.AppendLine("Tools".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        index = 0;
        sb.AppendLine(StringUtilities.GetTextTable(
            from item in _orderedTools
            let i = ++index
            select new List<string>
            {
                $"$t{i}",
                item.HowSeen(actor),
                $"{item.DesiredState.Describe()}{(item.UseToolDuration ? ", UseTool" : "")}",
                item.ToolType,
                _craftToolUsagePhases
                    .Where(x => x.Value.Contains(item.Id))
                    .Select(x => x.Key.ToString("N0", actor))
                    .Concat(
                        _craftToolUsageFailPhases
                            .Where(x => x.Value.Contains(item.Id))
                            .Where(x => x.Key >= FailPhase)
                            .Select(x => $"F{x.Key.ToString("N0", actor)}")
                    )
                    .ListToCommaSeparatedValues(", ")
            },
            [
                "Name",
                "Description",
                "Rules",
                "Type",
                "Used Phases"
            ],
            actor,
            Telnet.Yellow
        ));

        sb.AppendLine();
        sb.AppendLine("Products".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        index = 0;
        sb.AppendLine(StringUtilities.GetTextTable(
            from item in _orderedProducts
            let i = ++index
            select new List<string>
            {
                $"$p{i}",
                item.HowSeen(actor),
                item.ProductType,
                _craftProductProducedPhases[item.Id].ToString("N0", actor)
            },
            [
                "Name",
                "Description",
                "Type",
                "Produced Phase"
            ],
            actor,
            Telnet.Yellow
        ));

        sb.AppendLine();
        sb.AppendLine("Fail Products".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        index = 0;
        sb.AppendLine(StringUtilities.GetTextTable(
            from item in _orderedFailProducts
            let i = ++index
            select new List<string>
            {
                $"$f{i}",
                item.HowSeen(actor),
                item.ProductType,
                _craftFailProductProducedPhases[item.Id].ToString("N0", actor)
            },
            [
                "Name",
                "Description",
                "Type",
                "Produced Phase"
            ],
            actor,
            Telnet.Yellow
        ));

		if (CraftArgumentService.TryDefinitions(this, out var arguments, out var definitionError) && arguments.Count > 0)
		{
			sb.AppendLine(CraftArgumentService.Usage(this, arguments).ColourCommand());
			foreach (var argument in arguments)
			{
				sb.AppendLine($"  {argument.Keyword.ColourCommand()} {argument.Help}");
			}
		}

        if (!_craftIsValid)
        {
            sb.AppendLine();
            sb.AppendLine("Errors".GetLineWithTitle(actor, Telnet.Red, Telnet.BoldWhite));
			if (!string.IsNullOrEmpty(definitionError))
			{
				sb.AppendLine(definitionError.ColourError());
			}
            sb.AppendLine();
            if (FailPhase <= 0 || FailPhase > LastPhase)
            {
                sb.AppendLine("Error: You must set a valid fail phase.".Colour(Telnet.Red));
            }

            if (!PhaseEchoes.Any())
            {
                sb.AppendLine("Error: There must be at least one phase for every craft.".Colour(Telnet.Red));
            }

            if (AppearInCraftsListProg == null)
            {
                sb.AppendLine("Error: You must set an appear prog for every craft.".Colour(Telnet.Red));
            }

            foreach ((string echo, int phase, bool fail) in _invalidEchoReferences)
            {
                sb.AppendLine($"Error: Invalid reference {echo} in {(fail ? "fail echo" : "echo")} for phase {phase}"
                    .Colour(Telnet.Red));
            }

            foreach (ICraftInput item in Inputs.Where(x => !x.IsValid()))
            {
                sb.AppendLine(
                    $"Error: Input {_orderedInputs.IndexOf(item) + 1}: {item.WhyNotValid()}".Colour(Telnet.Red));
            }

            foreach (ICraftTool item in Tools.Where(x => !x.IsValid()))
            {
                sb.AppendLine(
                    $"Error: Tool {_orderedTools.IndexOf(item) + 1}: {item.WhyNotValid()}".Colour(Telnet.Red));
            }

            foreach (ICraftProduct item in Products.Where(x => !x.IsValid()))
            {
                sb.AppendLine(
                    $"Error: Product {_orderedProducts.IndexOf(item) + 1}: {item.WhyNotValid()}".Colour(Telnet.Red));
            }

            foreach (ICraftProduct item in FailProducts.Where(x => !x.IsValid()))
            {
                sb.AppendLine($"Error: Fail Product {_orderedFailProducts.IndexOf(item) + 1}: {item.WhyNotValid()}"
                    .Colour(Telnet.Red));
            }
        }

        return sb.ToString();
    }

    public override IEditableRevisableItem CreateNewRevision(ICharacter initiator)
    {
        using (new FMDB())
        {
            Models.Craft dbnew = new();
            FMDB.Context.Crafts.Add(dbnew);
            dbnew.EditableItem = new Models.EditableItem();
            FMDB.Context.EditableItems.Add(dbnew.EditableItem);
            dbnew.EditableItem.BuilderDate = DateTime.UtcNow;
            dbnew.EditableItem.RevisionNumber = dbnew.RevisionNumber;
            dbnew.EditableItem.BuilderAccountId = initiator.Account.Id;
            dbnew.EditableItem.RevisionStatus = (int)RevisionStatus.UnderDesign;

            dbnew.Id = Id;
            dbnew.RevisionNumber = FMDB.Context.Crafts.Where(x => x.Id == Id).Select(x => x.RevisionNumber)
                                       .AsEnumerable().DefaultIfEmpty(0).Max() + 1;
            dbnew.Name = Name;
            dbnew.Blurb = Blurb;
            dbnew.ActionDescription = ActionDescription;
            dbnew.ActiveCraftItemSdesc = ActiveCraftItemSDesc;
            dbnew.Category = Category;
            dbnew.Interruptable = Interruptable;
            dbnew.ToolQualityWeighting = ToolQualityWeighting;
            dbnew.InputQualityWeighting = InputQualityWeighting;
            dbnew.CheckQualityWeighting = CheckQualityWeighting;
            dbnew.FreeSkillChecks = FreeSkillChecks;
            dbnew.FailPhase = FailPhase;
            dbnew.FailThreshold = (int)FailThreshold;
            dbnew.CheckDifficulty = (int)CheckDifficulty;
            dbnew.CheckTraitId = CheckTrait?.Id;
            dbnew.QualityFormula = QualityFormula.OriginalFormulaText;
            dbnew.AppearInCraftsListProgId = AppearInCraftsListProg?.Id;
            dbnew.CanUseProgId = CanUseProg?.Id;
            dbnew.WhyCannotUseProgId = WhyCannotUseProg?.Id;
            dbnew.OnUseProgStartId = OnUseProgStart?.Id;
            dbnew.OnUseProgCompleteId = OnUseProgComplete?.Id;
            dbnew.OnUseProgCancelId = OnUseProgCancel?.Id;

            foreach (ICraftPhase phase in _craftPhases)
            {
                dbnew.CraftPhases.Add(phase.CreateDBPhase());
            }

            Dictionary<long, Models.CraftInput> inputMap = new();
            foreach (ICraftInput input in _orderedInputs)
            {
                inputMap[input.Id] = input.CreateNewRevision(dbnew);
            }

            Dictionary<long, Models.CraftTool> toolMap = new();
            foreach (ICraftTool tool in _orderedTools)
            {
                toolMap[tool.Id] = tool.CreateNewRevision(dbnew);
            }
            FMDB.Context.SaveChanges();

            foreach (ICraftProduct product in _orderedProducts)
            {
                product.CreateNewRevision(dbnew, false, inputMap.ToDictionary(x => x.Key, x => x.Value.Id), toolMap.ToDictionary(x => x.Key, x => x.Value.Id));
            }

            foreach (ICraftProduct product in _orderedFailProducts)
            {
                product.CreateNewRevision(dbnew, true, inputMap.ToDictionary(x => x.Key, x => x.Value.Id), toolMap.ToDictionary(x => x.Key, x => x.Value.Id));
            }

            FMDB.Context.SaveChanges();
            return new Craft(dbnew, Gameworld);
        }
    }

    public override string EditHeader()
    {
        return "Craft #" + Id + " Revision " + RevisionNumber;
    }

    public override bool CanSubmit()
    {
        return _craftIsValid;
    }

    public override string WhyCannotSubmit()
    {
        return "There are problems with this craft. See the errors at the bottom of CRAFT SHOW for more information.";
    }

    #endregion
}
