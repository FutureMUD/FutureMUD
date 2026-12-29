using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Climate;
using MudSharp.Combat;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Form.Audio;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.RPG.Checks;
using System.Reflection.Metadata.Ecma335;

namespace MudSharp.GameItems.Components;

public class MusketGameItemComponent : GameItemComponent, IJammableWeapon, IBelt, IMeleeWeapon, IEmplaceableRangedWeapon,
    IConditionDegradingComponent
{
    protected MusketGameItemComponentProto _prototype;
	private static readonly FirearmFireMode SingleShot = new(FirearmFireModeType.Single, 1, 0.0, 0.0, 0.0);
    public override IGameItemComponentProto Prototype => _prototype;
    public bool ConditionDegradesOnUse => _prototype.ConditionMaintenance.ConditionDegradesOnUse;
    public int ItemQualityStages => _prototype.ConditionMaintenance.QualityPenaltyStages(Parent);

    public void UseCondition(ItemConditionUseContext context)
    {
        _prototype.ConditionMaintenance.UseCondition(Parent, context);
    }

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (MusketGameItemComponentProto)newProto;
    }

    #region Constructors
    public MusketGameItemComponent(MusketGameItemComponentProto proto, IGameItem parent, bool temporary = false) : base(parent, proto, temporary)
    {
        _prototype = proto;
		IgnitionStrikesRemaining = 0;
    }

    public MusketGameItemComponent(Models.GameItemComponent component, MusketGameItemComponentProto proto, IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public MusketGameItemComponent(MusketGameItemComponent rhs, IGameItem newParent, bool temporary = false) : base(rhs, newParent, temporary)
    {
		_prototype = rhs._prototype;
		// A copied item must not share physical barrel contents or attached items with its source.
		IsReadied = false;
		NeedsCleaning = rhs.NeedsCleaning;
		IsJammed = rhs.IsJammed;
		LoadStage = 0;
		TapLoaded = false;
		MatchLit = false;
		WheelWound = false;
		IgnitionStrikesRemaining = 0;
		IsBlankLoad = false;
		IsEmplaced = rhs.IsEmplaced;
		PrimaryWieldedLocation = rhs.PrimaryWieldedLocation;
    }

    protected void LoadFromXml(XElement root)
    {
        IsReadied = bool.TryParse(root.Element("IsReadied")?.Value, out var isReadied) && isReadied;
        NeedsCleaning = !bool.TryParse(root.Element("NeedsCleaning")?.Value, out var needsCleaning) || needsCleaning;
        IsJammed = bool.TryParse(root.Element("IsJammed")?.Value, out var isJammed) && isJammed;
        LoadStage = int.TryParse(root.Element("LoadStage")?.Value, out var loadStage) ? loadStage : 0;
		TapLoaded = bool.TryParse(root.Element("TapLoaded")?.Value, out var tapLoaded) && tapLoaded;
		MatchLit = bool.TryParse(root.Element("MatchLit")?.Value, out var matchLit) && matchLit;
		WheelWound = bool.TryParse(root.Element("WheelWound")?.Value, out var wheelWound) && wheelWound;
		IgnitionStrikesRemaining = Math.Max(0, int.TryParse(root.Element("IgnitionStrikesRemaining")?.Value, out var strikes) ? strikes : 0);
		IsBlankLoad = bool.TryParse(root.Element("IsBlankLoad")?.Value, out var isBlankLoad) && isBlankLoad;
		IsEmplaced = bool.TryParse(root.Element("IsEmplaced")?.Value, out var isEmplaced) && isEmplaced;
        PrimaryWieldedLocation = Gameworld.BodypartPrototypes.Get(long.Parse(root.Element("Wielded")?.Value ?? "0")) as IWield;
        foreach (XElement element in root.Element("Magazine")?.Elements("Item") ?? [])
        {
            var item = RestoreOwnedChild(element);
            if (item is null)
            {
                continue;
            }

            item.LoadTimeSetContainedIn(Parent);
            _magazineContents.Add(item);
        }

        IGameItem connectedItem = Gameworld.TryGetItem(long.Parse(root.Element("Bayonet")?.Value ?? "0"), true);
        if (connectedItem?.IsItemType<IBeltable>() == true)
        {
            _bayonet = connectedItem.GetItemType<IBeltable>();
            connectedItem.GetItemType<IBeltable>().ConnectedTo = this;
        }

        connectedItem = Gameworld.TryGetItem(long.Parse(root.Element("Sights")?.Value ?? "0"), true);
        if (connectedItem?.IsItemType<IBeltable>() == true)
        {
            _sights = connectedItem.GetItemType<IBeltable>();
            connectedItem.GetItemType<IBeltable>().ConnectedTo = this;
        }

        connectedItem = Gameworld.TryGetItem(long.Parse(root.Element("Ramrod")?.Value ?? "0"), true);
        if (connectedItem?.IsItemType<IBeltable>() == true)
        {
            _ramrod = connectedItem.GetItemType<IBeltable>();
            connectedItem.GetItemType<IBeltable>().ConnectedTo = this;
        }

        connectedItem = Gameworld.TryGetItem(long.Parse(root.Element("CleaningRod")?.Value ?? "0"), true);
        if (connectedItem?.IsItemType<IBeltable>() == true)
        {
            _cleaningRod = connectedItem.GetItemType<IBeltable>();
            connectedItem.GetItemType<IBeltable>().ConnectedTo = this;
        }

		_matchCord = RestoreOwnedChildSlot(root, "MatchCord");
		_matchCord?.LoadTimeSetContainedIn(Parent);
		_ignitionStone = RestoreOwnedChildSlot(root, "IgnitionStone");
		_ignitionStone?.LoadTimeSetContainedIn(Parent);
		if (_matchCord is null)
		{
			MatchLit = false;
		}
		if (_ignitionStone is null)
		{
			IgnitionStrikesRemaining = 0;
			WheelWound = false;
		}
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new MusketGameItemComponent(this, newParent, temporary);
    }
    #endregion

    #region Saving
    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("IsReadied", IsReadied),
            new XElement("LoadStage", LoadStage),
            new XElement("NeedsCleaning", NeedsCleaning),
            new XElement("IsJammed", IsJammed),
            new XElement("TapLoaded", TapLoaded),
			new XElement("MatchLit", MatchLit),
			new XElement("WheelWound", WheelWound),
			new XElement("IgnitionStrikesRemaining", IgnitionStrikesRemaining),
			new XElement("IsBlankLoad", IsBlankLoad),
			new XElement("IsEmplaced", IsEmplaced),
            new XElement("Wielded", PrimaryWieldedLocation?.Id ?? 0),
            new XElement("Bayonet", _bayonet?.Parent.Id ?? 0),
            new XElement("Sights", _sights?.Parent.Id ?? 0),
            new XElement("Ramrod", _ramrod?.Parent.Id ?? 0),
			new XElement("CleaningRod", _cleaningRod?.Parent.Id ?? 0),
			SaveOwnedChildSlot("MatchCord", _matchCord?.Id),
			SaveOwnedChildSlot("IgnitionStone", _ignitionStone?.Id),
            new XElement("Magazine",
                from item in _magazineContents
                select new XElement("Item", item.Id),
                AmbiguousLegacyChildClaims("Item")
            )
        ).ToString();
    }
    #endregion

    public override double ComponentWeight => AllContainedItems.Sum(x => x.Weight);

    public override double ComponentBuoyancy(double fluidDensity)
    {
		return AllContainedItems.Sum(x => x.Buoyancy(fluidDensity));
    }

    public override void Quit()
    {
        base.Quit();
        foreach (IGameItem item in MagazineContents.ToArray())
        {
            item.Quit();
        }
        _bayonet?.Parent.Quit();
        _ramrod?.Parent.Quit();
		_cleaningRod?.Parent.Quit();
        _sights?.Parent.Quit();
		_matchCord?.Quit();
		_ignitionStone?.Quit();
    }

    public override void Delete()
    {
        base.Delete();
        foreach (IGameItem item in MagazineContents.ToList())
        {
            item.ContainedIn = null;
            item.Delete();
        }
        _bayonet?.Parent.Delete();
        _ramrod?.Parent.Delete();
		_cleaningRod?.Parent.Delete();
        _sights?.Parent.Delete();
		_matchCord?.Delete();
		_ignitionStone?.Delete();
    }

    public override void Login()
    {
        foreach (IGameItem item in MagazineContents)
        {
            item.Login();
        }

        _bayonet?.Parent.Login();
        _ramrod?.Parent.Login();
		_cleaningRod?.Parent.Login();
        _sights?.Parent.Login();
		_matchCord?.Login();
		_ignitionStone?.Login();
    }

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Full || type == DescriptionType.Evaluate;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        if (type == DescriptionType.Full)
        {
            StringBuilder sb = new();
            sb.AppendLine(description);
            sb.AppendLine();
            switch (LoadStage)
            {
                case 0:
                    sb.AppendLine($"It is not loaded.");
                    break;
                case 1:
                    sb.AppendLine($"It has been cleaned but not yet loaded with any shot or powder.");
                    break;
                case 2:
					sb.AppendLine(IsBlankLoad
						? "The blank charge still needs wadding."
						: "The powder is in place. The load still needs a ball and wadding.");
                    break;
                case 3:
					sb.AppendLine("The charge still needs tamping.");
                    break;
                case 4:
					sb.AppendLine(IsBlankLoad ? "It is fully loaded with a blank charge." : "It is fully loaded.");
                    break;
            }
			if (_prototype.IgnitionFamily == MusketIgnitionFamily.Matchlock)
			{
				sb.AppendLine(_matchCord is null
					? "There is no match cord fitted."
					: $"The match cord is {(MatchLit ? "lit" : "unlit")} and the lock is {(IsReadied ? "ready" : "unready")}.");
			}
			else
			{
				sb.AppendLine($"The firing hammer {(IsReadied ? "is" : "is not")} in a position to fire.");
			}
            if (IsJammed)
            {
                sb.AppendLine($"It is jammed and needs to be unjammed before being used.");
            }
            return sb.ToString();
        }

        if (type == DescriptionType.Evaluate)
        {
            IMeleeWeapon mw = (IMeleeWeapon)this;
            return
                $@"This is a muzzle-loading firearm of type {WeaponType.Name.Colour(Telnet.Cyan)}.
It uses the {WeaponType.FireTrait.Name.Colour(Telnet.Green)} skill for firing and the {WeaponType.OperateTrait.Name.ColourValue()} skill for operation.
It takes musket balls of a bore equal or less than {$"{_prototype.BarrelBore.ToString("N2", voyeur)}in".ColourValue()}.
This is also a melee weapon of type {mw.WeaponType.Name.Colour(Telnet.Cyan)}.
It uses the {mw.WeaponType.AttackTrait.Name.Colour(Telnet.Green)} skill for attack and {(mw.WeaponType.ParryTrait == mw.WeaponType.AttackTrait ? "defense" : $"the {mw.WeaponType.ParryTrait.Name.Colour(Telnet.Green)} skill for defense")}.
It is classified as {WeaponType.Classification.Describe().Colour(Telnet.Green)}.";
        }

        return base.Decorate(voyeur, name, description, type, colour, flags);
    }

    #region Implementation of IWieldable

    private IWield _primaryWieldedLocation;

    public IWield PrimaryWieldedLocation
    {
        get => _primaryWieldedLocation;
        set
        {
            _primaryWieldedLocation = value;
            Changed = true;
        }
    }

    /// <inheritdoc />
    public bool AlwaysRequiresTwoHandsToWield => WeaponType.AlwaysRequiresTwoHandsToWield;

    /// <inheritdoc />
    public bool CanWield(ICharacter actor)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


        return _prototype.CanWieldProg?.ExecuteBool(false, actor, Parent) ?? true;
    }

    /// <inheritdoc />
    public string WhyCannotWield(ICharacter actor)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return string.Empty;


        return _prototype.WhyCannotWieldProg?.ExecuteString(actor, Parent) ?? "You can't wield that for an unknown reason.";
    }

    #endregion

    #region Implementation of IDamageSource

    /// <inheritdoc />
    public IDamage GetDamage(IPerceiver perceiverSource, OpposedOutcome opposedOutcome)
    {
        throw new NotImplementedException();
    }

    #endregion

    #region Implementation of IUseTrait

    /// <inheritdoc />
    public ITraitDefinition Trait => _prototype.RangedWeaponType.FireTrait;

    #endregion

    #region Implementation of IRangedWeapon

    /// <inheritdoc />
    public string FireVerbForEchoes => "fire|fires";

    /// <inheritdoc />
    public bool CanBeAimedAtSelf => true;

    /// <inheritdoc />
    IWeaponType IMeleeWeapon.WeaponType =>
        _bayonet?.Parent.GetItemType<IMeleeWeapon>()?.WeaponType ?? _prototype.MeleeWeaponType;

    /// <inheritdoc />
    public WeaponClassification Classification => _prototype.RangedWeaponType.Classification;

    /// <inheritdoc />
    public IRangedWeaponType WeaponType => _prototype.RangedWeaponType;

    /// <inheritdoc />
    public bool ReadyToFire => IsLoaded && IsReadied;

    /// <inheritdoc />
    /// 0 - not loaded, 1 - clean, 2 - powder, 3 - musketball, 4 - ramrod
    public int LoadStage { get; set; }

    /// <inheritdoc />
    public bool IsLoaded => LoadStage >= 4;

    /// <inheritdoc />
    public bool IsReadied { get; set; }

    private bool _isJammed;

    public bool IsJammed
    {
        get => _isJammed;
        set
        {
            _isJammed = value;
            Changed = true;
        }
    }

    /// <inheritdoc />
    public bool CanUnjam(ICharacter actor)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


        if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
        {
            return false;
        }

        if (!IsJammed)
        {
            return false;
        }

		IInventoryPlan plan = CreateBoundPlan(actor, _prototype.UnjamTemplate);
        if (plan.PlanIsFeasible() != InventoryPlanFeasibility.Feasible)
        {
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    public string WhyCannotUnjam(ICharacter actor)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return string.Empty;


        if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

        if (!IsJammed)
        {
            return $"You cannot unjam {Parent.HowSeen(actor)} because it is not jammed.";
        }

		IInventoryPlan plan = CreateBoundPlan(actor, _prototype.UnjamTemplate);
        switch (plan.PlanIsFeasible())
        {
            case InventoryPlanFeasibility.NotFeasibleMissingItems:
                return $"You cannot unjam {Parent.HowSeen(actor)} because you do not have a suitable tool.";
            case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                return $"You cannot unjam {Parent.HowSeen(actor)} because you don't have enough free, working {actor.Body.WielderDescriptionPlural}.";
            case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                return $"You cannot unjam {Parent.HowSeen(actor)} because you don't have enough free, working {actor.Body.WielderDescriptionPlural}.";
        }

        throw new ApplicationException("Unknown WhyCannotUnjam reason in MusketGameItemComponent.WhyCannotUnjam");
    }

    /// <inheritdoc />
    public bool Unjam(ICharacter actor)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


        if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
        {
            return false;
        }

        if (!CanUnjam(actor))
        {
            actor.OutputHandler.Send(WhyCannotUnjam(actor));
            return false;
        }

		IInventoryPlan plan = CreateBoundPlan(actor, _prototype.UnjamTemplate);
		var plannedTool = plan.ScoutAllTargets()
			.First(x => x.OriginalReference?.ToString() == "ramrod")
			.PrimaryTarget;
		var restoreToolAttachment = IsAttachedToThisWeapon(plannedTool);
		var results = plan.ExecuteWholePlan();
		var ramrod = results.FirstOrDefault(x => x.OriginalReference?.ToString() == "ramrod")?.PrimaryTarget;
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) || ramrod is null ||
		    !actor.Body.HeldOrWieldedItems.Contains(ramrod))
		{
			plan.FinalisePlanWithExemptions([Parent]);
			return false;
		}

		var effect = new UnjammingGun(actor, this, ramrod,
			plan.AssociatedEffects.FirstOrDefault(x => x.TargetItem == ramrod)?.DesiredState ?? DesiredItemState.Held)
		{
			OnStopAction = _ =>
			{
				plan.FinalisePlanWithExemptions([Parent]);
				RestoreToolAttachment(actor, ramrod, restoreToolAttachment);
			}
		};
		actor.AddEffect(effect, UnjammingGun.EffectDuration(actor, this, ramrod));
        return true;
    }

    public string StartUnjamEmote => _prototype.StartUnjamEmote;
    public string FinishUnjamEmote => _prototype.FinishUnjamEmote;
    public string FailUnjamEmote => _prototype.FailUnjamEmote;

    public bool NeedsCleaning { get; set; }
    public bool TapLoaded { get; set; }
	public bool IsEmplaced { get; private set; }

	public bool Emplace(ICharacter actor, out string reason)
	{
		using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
		reason = string.Empty;
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


		if (!ItemManipulationGuard.CanManipulate(actor, out reason, Parent))
		{
			return false;
		}

		if (!_prototype.RequiresRest)
		{
			reason = $"{Parent.HowSeen(actor, true)} does not require a rest or emplacement.";
			return false;
		}
		if (Parent.InInventoryOf is not null || Parent.Location != actor.Location)
		{
			reason = "You must place that musket in the room before emplacing it on a rest.";
			return false;
		}
		IsEmplaced = true;
		Changed = true;
		reason = string.Empty;
		return true;
	}

	public bool Limber(ICharacter actor, out string reason)
	{
		using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
		reason = string.Empty;
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


		if (!ItemManipulationGuard.CanManipulate(actor, out reason, Parent))
		{
			return false;
		}

		if (!IsEmplaced)
		{
			reason = $"{Parent.HowSeen(actor, true)} is not emplaced on a rest.";
			return false;
		}
		if (IsReadied || IsLoaded)
		{
			reason = "You must unready and unload that musket before removing it from its rest.";
			return false;
		}
		IsEmplaced = false;
		Changed = true;
		reason = string.Empty;
		return true;
	}
	public bool MatchLit { get; private set; }
	public bool WheelWound { get; private set; }
	public int IgnitionStrikesRemaining { get; private set; }
	public bool IsBlankLoad { get; private set; }

    private readonly List<IGameItem> _magazineContents = new();
	private IGameItem _matchCord;
	private IGameItem _ignitionStone;

    /// <inheritdoc />
    public IEnumerable<IGameItem> MagazineContents => _magazineContents;

    public IEnumerable<IGameItem> AllContainedItems => MagazineContents
		.Concat(_matchCord is null ? [] : new[] { _matchCord })
		.Concat(_ignitionStone is null ? [] : new[] { _ignitionStone });

    /// <inheritdoc />
    public Difficulty AimDifficulty => WeaponType.BaseAimDifficulty;

    /// <inheritdoc />
    public Difficulty BaseBlockDifficulty => Difficulty.Insane;

    /// <inheritdoc />
    public Difficulty BaseDodgeDifficulty => Difficulty.Impossible;

    /// <inheritdoc />
    public bool CanLoad(ICharacter loader, bool ignoreEmpty = false, LoadMode mode = LoadMode.Normal)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return false;
        if (LoadStage == 0 && _magazineContents.Count > 0) return false;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return false;
        }

		if (IsJammed)
		{
			return false;
		}
		if (!BlackPowderWeaponEnvironment.CanHandlePowder(loader))
		{
			return false;
		}

        switch (LoadStage)
        {
            case 0:
				if (mode.In(LoadMode.NoClean, LoadMode.TapNoClean) || !NeedsCleaning)
				{
					goto case 1;
				}
                switch (mode)
                {
                    case LoadMode.Blank:
                    case LoadMode.Normal:
                    case LoadMode.Tap:
						return CreateBoundPlan(loader, _prototype.LoadTemplateClean).PlanIsFeasible() == InventoryPlanFeasibility.Feasible;
                }

                goto case 1;
            case 1:
                // Try Cartridges first
				if (mode != LoadMode.Blank &&
					CreateBoundPlan(loader, _prototype.LoadTemplateLoadCartridge).PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
                {
                    return true;
                }

				if (BlackPowderWeaponEnvironment.CanHandleExposedPowder(loader) &&
					CreateBoundPlan(loader, _prototype.LoadTemplateLoadPowder).PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
                {
                    return true;
                }

                return false;
            case 2:
				return ShotBundleFeasibility(loader, IsBlankLoad) == InventoryPlanFeasibility.Feasible;
            case 3:
				return CreateBoundPlan(loader, _prototype.LoadTemplateLoadRamrod).PlanIsFeasible() == InventoryPlanFeasibility.Feasible;
            default:
                return false;
        }
    }

    /// <inheritdoc />
    public string WhyCannotLoad(ICharacter loader, bool ignoreEmpty = false, LoadMode mode = LoadMode.Normal)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return string.Empty;
        if (LoadStage == 0 && _magazineContents.Count > 0) return "You must finish unloading the retained barrel contents before loading it.";


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

		if (IsJammed)
		{
			return $"You must unjam {Parent.HowSeen(loader)} before loading it.";
		}
		if (!BlackPowderWeaponEnvironment.CanHandlePowder(loader))
		{
			return "You cannot load a black-powder weapon while it is submerged.";
		}

        switch (LoadStage)
        {
            case 0:
				if (mode.In(LoadMode.NoClean, LoadMode.TapNoClean) || !NeedsCleaning)
				{
					goto case 1;
				}
                switch (mode)
                {
                    case LoadMode.Blank:
                    case LoadMode.Normal:
                    case LoadMode.Tap:
						switch (CreateBoundPlan(loader, _prototype.LoadTemplateClean).PlanIsFeasible())
                        {
                            case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                            case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                                return $"You don't have enough {loader.Body.WielderDescriptionPlural} to carry out that action.";
                            case InventoryPlanFeasibility.NotFeasibleMissingItems:
							return $"You don't have a cleaning rod that you can use to clean your weapon.";
                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                }

                goto case 1;
            case 1:
                // Try Cartridges first
				if (mode != LoadMode.Blank)
                {
					switch (CreateBoundPlan(loader, _prototype.LoadTemplateLoadCartridge).PlanIsFeasible())
					{
						case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
						case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
							return $"You don't have enough {loader.Body.WielderDescriptionPlural} to carry out that action.";
						case InventoryPlanFeasibility.NotFeasibleMissingItems:
							break;
						default:
							throw new ArgumentOutOfRangeException();
					}
                }
				if (!BlackPowderWeaponEnvironment.CanHandleExposedPowder(loader))
				{
					return "The precipitation is too heavy to pour an exposed loose-powder charge safely.";
				}

				switch (CreateBoundPlan(loader, _prototype.LoadTemplateLoadPowder).PlanIsFeasible())
                {
                    case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                    case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                        return $"You don't have enough {loader.Body.WielderDescriptionPlural} to carry out that action.";
                    case InventoryPlanFeasibility.NotFeasibleMissingItems:
                        return $"You don't have either gunpowder or a cartridge that you could use to load your weapon.";
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            case 2:
				switch (ShotBundleFeasibility(loader, IsBlankLoad))
                {
                    case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                    case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                        return $"You don't have enough {loader.Body.WielderDescriptionPlural} to carry out that action.";
                    case InventoryPlanFeasibility.NotFeasibleMissingItems:
						return IsBlankLoad
							? "You don't have tagged musket wadding for the blank charge."
							: "You need both a compatible musket ball and tagged musket wadding.";
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            case 3:
                switch (CreateBoundPlan(loader, _prototype.LoadTemplateLoadRamrod).PlanIsFeasible())
                {
                    case InventoryPlanFeasibility.NotFeasibleNotEnoughHands:
                    case InventoryPlanFeasibility.NotFeasibleNotEnoughWielders:
                        return $"You don't have enough {loader.Body.WielderDescriptionPlural} to carry out that action.";
                    case InventoryPlanFeasibility.NotFeasibleMissingItems:
                        return $"You don't have a ramrod that you can use to tamp the ammunition into your weapon.";
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            default:
				return IsLoaded
					? $"{Parent.HowSeen(loader, true)} is already fully loaded."
					: $"{Parent.HowSeen(loader, true)} cannot be loaded from its current state.";
        }
    }

    /// <inheritdoc />
    public void Load(ICharacter loader, bool ignoreEmpty = false, LoadMode mode = LoadMode.Normal)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            loader?.OutputHandler.Send(manipulationReason);
            return;
        }

        void AddEffect()
        {
			if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;
			var (result, _) = FirearmOperation.Check(loader, this, CheckType.LoadMusket);
			if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;
            loader.AddEffect(new LoadingMusket(loader, this, mode), TimeSpan.FromSeconds(
                LoadStage switch
                {
                    1 => 10.0 + (result.Outcome.CheckDegrees() * -2.0),
                    2 => 10.0 + (result.Outcome.CheckDegrees() * -2.0),
                    3 => mode.In(LoadMode.Tap, LoadMode.TapNoClean) ?
                        4.0 + (result.Outcome.CheckDegrees() * -1.0) :
                        10.0 + (result.Outcome.CheckDegrees() * -1.5),
                    _ => 1.0
                }
            ));
        }

		if (!CanLoad(loader, ignoreEmpty, mode))
        {
			loader.Send(WhyCannotLoad(loader, ignoreEmpty, mode));
            return;
        }

        IInventoryPlan plan;
        IEnumerable<InventoryPlanActionResult> results;
        IGameItem ramrod;
        switch (LoadStage)
        {
            case 0:
				if (!NeedsCleaning || mode.In(LoadMode.NoClean, LoadMode.TapNoClean))
                {
					LoadStage = 1;
                    goto case 1;
                }

                switch (mode)
                {
                    case LoadMode.Blank:
                    case LoadMode.Normal:
                    case LoadMode.Tap:
						plan = CreateBoundPlan(loader, _prototype.LoadTemplateClean);
						var plannedCleaningRod = plan.ScoutAllTargets()
							.First(x => x.OriginalReference?.ToString() == "cleaning rod")
							.PrimaryTarget;
						var restoreCleaningRodAttachment = IsAttachedToThisWeapon(plannedCleaningRod);
						results = plan.ExecuteWholePlan();
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;
						var cleaningRod = results.First(x => x.OriginalReference?.ToString() == "cleaning rod").PrimaryTarget;
						loader.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.LoadEmoteClean, loader, loader, Parent, cleaningRod), flags: OutputFlags.InnerWrap));
						plan.FinalisePlanWithExemptions([Parent]);
						RestoreToolAttachment(loader, cleaningRod, restoreCleaningRodAttachment);
                        LoadStage = 1;
                        NeedsCleaning = false;
                        Changed = true;
                        AddEffect();
                        return;
                }

                goto case 1;
            case 1:
                // Try Cartridges first
				plan = CreateBoundPlan(loader, _prototype.LoadTemplateLoadCartridge);
				if (mode != LoadMode.Blank && plan.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
                {
                    results = plan.ExecuteWholePlan();
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;
					IGameItem cartridgeSource = results.First(x => x.OriginalReference?.ToString() == "cartridge").PrimaryTarget;
					IGameItem cartridge = TakeOnePhysicalItem(loader, cartridgeSource);
					if (!ContainLoadedItem(cartridge)) return;
                    loader.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.LoadEmoteCartridge, loader, loader, Parent, cartridge), flags: OutputFlags.InnerWrap));
                    plan.FinalisePlanWithExemptions([cartridge, Parent]);
                    LoadStage = 3;
					IsBlankLoad = false;
                    Changed = true;
                    AddEffect();
                    return;
                }

				plan = CreateBoundPlan(loader, _prototype.LoadTemplateLoadPowder);
				results = plan.ExecuteWholePlan();
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;
				IGameItem powderSource = results.First(x => x.OriginalReference?.ToString() == "gunpowder").PrimaryTarget;
				IGameItem powder = ComponentItemTransfer.TakeByWeight(loader, powderSource, _prototype.PowderVolumePerShot);
				if (!ContainLoadedItem(powder)) return;
                loader.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.LoadEmotePowder, loader, loader, Parent, powder), flags: OutputFlags.InnerWrap));
				plan.FinalisePlanWithExemptions([powder, Parent]);
                LoadStage = 2;
				IsBlankLoad = mode == LoadMode.Blank;
                Changed = true;
                AddEffect();
                return;
            case 2:
				if (!LoadShotBundle(loader)) return;
				AddEffect();
                return;
            case 3:
                if (mode.In(LoadMode.Tap, LoadMode.TapNoClean))
                {
					plan = CreateBoundPlan(loader, _prototype.LoadTemplateFinishLoading);
                    results = plan.ExecuteWholePlan();
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;
                    loader.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.LoadEmoteTap, loader, loader, Parent), flags: OutputFlags.InnerWrap));
                    plan.FinalisePlanWithExemptions([Parent]);
                    LoadStage = 4;
                    TapLoaded = true;
                    Changed = true;
                    return;
                }
				plan = CreateBoundPlan(loader, _prototype.LoadTemplateLoadRamrod);
				var plannedRamrod = plan.ScoutAllTargets()
					.First(x => x.OriginalReference?.ToString() == "ramrod")
					.PrimaryTarget;
				var restoreRamrodAttachment = IsAttachedToThisWeapon(plannedRamrod);
				results = plan.ExecuteWholePlan();
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;
                ramrod = results.FirstOrDefault(x => x.OriginalReference?.ToString() == "ramrod").PrimaryTarget;
                loader.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.LoadEmoteRamrod, loader, loader, Parent, ramrod), flags: OutputFlags.InnerWrap));
                plan.FinalisePlanWithExemptions([Parent]);
				RestoreToolAttachment(loader, ramrod, restoreRamrodAttachment);
				plan = CreateBoundPlan(loader, _prototype.LoadTemplateFinishLoading);
                results = plan.ExecuteWholePlan();
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return;
                plan.FinalisePlanNoRestore();
                LoadStage = 4;
                TapLoaded = false;
                Changed = true;
                return;
            default:
                return;
        }
    }

	private static IGameItem TakeOnePhysicalItem(ICharacter actor, IGameItem source) =>
		ComponentItemTransfer.TakeOne(actor, source);

	private bool IsAttachedToThisWeapon(IGameItem item)
	{
		return item?.GetItemType<IBeltable>()?.ConnectedTo == this;
	}

	private void RestoreToolAttachment(ICharacter actor, IGameItem tool, bool shouldRestore)
	{
		using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;


		if (!shouldRestore || tool is null || tool.Destroyed ||
		    tool.GetItemType<IBeltable>() is not { } beltable || beltable.ConnectedTo == this)
		{
			return;
		}

		beltable.ConnectedTo?.RemoveConnectedItem(beltable);
		actor.Body.Take(tool);
		AddConnectedItem(beltable);
		if (beltable.ConnectedTo == this)
		{
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ attach|attaches $0 to $1.", actor, tool, Parent)));
		}
	}

	private InventoryPlanFeasibility ShotBundleFeasibility(ICharacter loader, bool blank)
	{
		var handoffPlan = CreateBoundPlan(loader, _prototype.LoadTemplateLoadWad);
		var feasibility = handoffPlan.PlanIsFeasible();
		if (feasibility != InventoryPlanFeasibility.Feasible || blank)
		{
			return feasibility;
		}

		var shotPlan = CreateBoundPlan(loader, _prototype.LoadTemplateLoadBall);
		return shotPlan.ScoutAllTargets().Any(x => x.OriginalReference?.ToString() == "ball" && x.PrimaryTarget is not null)
			? InventoryPlanFeasibility.Feasible
			: InventoryPlanFeasibility.NotFeasibleMissingItems;
	}

	private bool LoadShotBundle(ICharacter loader)
	{
		var sources = CreateBoundPlan(loader,
			IsBlankLoad ? _prototype.LoadTemplateLoadWad : _prototype.LoadTemplateLoadBall).ScoutAllTargets().ToList();
		var wadSource = sources.FirstOrDefault(x => x.OriginalReference?.ToString() == "wad")?.PrimaryTarget;
		var ballSource = IsBlankLoad ? null : sources.FirstOrDefault(x => x.OriginalReference?.ToString() == "ball")?.PrimaryTarget;
		if (wadSource is null || (!IsBlankLoad && ballSource is null) || ReferenceEquals(wadSource, ballSource))
		{
			return false;
		}

		var floor = ComponentUnloadCompletion.PrepareFloorDestination(loader, loader);
		if (floor is null) return false;
		var wad = ExtractOnePhysicalItem(wadSource);
		if (wad is null) return false;
		IGameItem ball = null;
		try
		{
			if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return false;
			ball = ballSource is null ? null : ExtractOnePhysicalItem(ballSource);
			if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader) ||
			    !ComponentItemTransfer.IsDetached(wad) || (ballSource is not null && ball is null)) return false;

			var bundle = PileGameItemComponentProto.CreateNewBundle(ball is null ? [wad] : [ball, wad]);
			Gameworld.Add(bundle);
			bundle.RoomLayer = loader.RoomLayer;
			bundle.InsertAtSource(loader, true);
			var plan = CreateLoadingBundlePlan(loader, bundle);
			try
			{
				var results = plan.ExecuteWholePlan();
				if (!results.Any(x => ReferenceEquals(x.PrimaryTarget, bundle) && x.ActionState == DesiredItemState.Held) ||
				    !UnpackLoadingBundle(loader, bundle, wad, ball)) return false;
				if (!ContainLoadedItem(wad)) return false;
				if (ball is not null && !ContainLoadedItem(ball))
				{
					// An interrupted handoff leaves an unloadable residue. Never add a second wad on retry.
					LoadStage = 0;
					Changed = true;
					return false;
				}

				LoadStage = 3;
				Changed = true;
				var shot = (IPerceivable)ball ?? new DummyPerceivable("the blank charge");
				loader.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.LoadEmoteBall, loader, loader,
					Parent, shot, wad), flags: OutputFlags.InnerWrap));
				return true;
			}
			finally
			{
				plan.FinalisePlanWithExemptions([Parent, bundle]);
				if (ComponentItemTransfer.IsDetached(bundle)) floor(bundle);
			}
		}
		finally
		{
			if (ComponentItemTransfer.IsDetached(wad)) floor(wad);
			if (ball is not null && ComponentItemTransfer.IsDetached(ball)) floor(ball);
		}
	}

	internal static bool UnpackLoadingBundle(ICharacter loader, IGameItem bundle, IGameItem wad, IGameItem ball)
	{
		// Taking one child makes a normal pile swap its last item into the free hand.
		// Detach and dissolve the exact handoff bundle instead, including a one-wad blank.
		var pile = bundle.GetItemType<PileGameItemComponent>();
		bool Intact() => pile is not null && pile.Contents.Count() == (ball is null ? 1 : 2) &&
			pile.Contents.Any(x => ReferenceEquals(x, wad)) && ComponentUnloadCompletion.OwnedBy(wad, bundle) &&
			(ball is null || (pile.Contents.Any(x => ReferenceEquals(x, ball)) && ComponentUnloadCompletion.OwnedBy(ball, bundle)));
		if (!Intact() || !loader.Body.HeldOrWieldedItems.Any(x => ReferenceEquals(x, bundle)) ||
		    !ReferenceEquals(TakeOnePhysicalItem(loader, bundle), bundle)) return false;
		if (!Intact()) return false;
		pile.DissolveUnissuedBundle();
		return ComponentItemTransfer.IsDetached(wad) && (ball is null || ComponentItemTransfer.IsDetached(ball));
	}

	private static IGameItem ExtractOnePhysicalItem(IGameItem source)
	{
		if (source.GetItemType<IStackable>() is { Quantity: > 1 })
		{
			return ComponentItemTransfer.SplitOne(source);
		}

		if (source.ContainedIn is { } container) container.Take(source);
		else if (source.InInventoryOf is { } holder) holder.Take(source);
		else if (source.Location is not null) source.Get(null);
		return ComponentItemTransfer.IsDetached(source) ? source : null;
	}

	private IInventoryPlan CreateLoadingBundlePlan(ICharacter loader, IGameItem bundle)
	{
		return new InventoryPlanTemplate(Gameworld, new[]
		{
			new InventoryPlanPhaseTemplate(1, new[]
			{
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
					item => item == Parent, null, originalReference: "musket"),
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
					item => item == bundle, null, originalReference: "loading bundle")
			})
		}).CreatePlan(loader);
	}

	private IInventoryPlan CreateBoundPlan(ICharacter actor, IInventoryPlanTemplate template)
	{
		// Free the supporting hand of a two-handed gun before fetching its cord, tools or ammunition.
		return new InventoryPlanTemplate(Gameworld, template.Phases.Select(phase =>
			new InventoryPlanPhaseTemplate(phase.PhaseNumber, phase.Actions
				.OrderByDescending(action => action.OriginalReference?.ToString() == "musket")
				.Select(CreateBoundAction)))).CreatePlan(actor);
	}

	private IInventoryPlanAction CreateBoundAction(IInventoryPlanAction action)
	{
		if (action is not InventoryPlanAction inventoryAction)
		{
			throw new ArgumentException("Musket inventory plans must use standard inventory-plan actions.", nameof(action));
		}

		var primarySelector = action.OriginalReference?.ToString() == "musket"
			? (Func<IGameItem, bool>)(item => item == Parent)
			: inventoryAction.PrimaryItemSelector;
		var primaryTagId = action.DesiredTag?.Id ?? 0;
		var secondaryTagId = action.DesiredSecondaryTag?.Id ?? 0;
		return action switch
		{
			InventoryPlanActionHold hold => new InventoryPlanActionHold(Gameworld, primaryTagId, secondaryTagId,
				primarySelector, inventoryAction.SecondaryItemSelector, hold.Quantity)
			{
				QuantityIsOptional = hold.QuantityIsOptional,
				UseRetrievedItemAsResult = hold.UseRetrievedItemAsResult,
				PrimaryItemFitnessScorer = inventoryAction.PrimaryItemFitnessScorer,
				ItemsAlreadyInPlaceOverrideFitnessScore = inventoryAction.ItemsAlreadyInPlaceOverrideFitnessScore,
				OriginalReference = action.OriginalReference
			},
			InventoryPlanActionWield wield => new InventoryPlanActionWield(Gameworld, primaryTagId, secondaryTagId,
				primarySelector, inventoryAction.SecondaryItemSelector)
			{
				Options = wield.Options,
				PrimaryItemFitnessScorer = inventoryAction.PrimaryItemFitnessScorer,
				ItemsAlreadyInPlaceOverrideFitnessScore = inventoryAction.ItemsAlreadyInPlaceOverrideFitnessScore,
				OriginalReference = action.OriginalReference
			},
			_ => throw new ArgumentException($"Unsupported musket inventory-plan action {action.GetType().Name}.",
				nameof(action))
		};
	}

	private bool ContainLoadedItem(IGameItem item)
	{
		var contents = _magazineContents.ToArray();
		return ComponentItemTransfer.ContainPrepared(item, Parent,
			() => _magazineContents.Count == contents.Length && _magazineContents.Zip(contents).All(x => ReferenceEquals(x.First, x.Second)),
			() => { _magazineContents.Add(item); Changed = true; },
			() => { if (_magazineContents.Remove(item)) Changed = true; });
	}

    /// <inheritdoc />
    public bool CanReady(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return false;
        if (LoadStage == 0 && _magazineContents.Count > 0) return false;


        if (!ItemManipulationGuard.CanManipulate(readier, out var manipulationReason, Parent))
        {
            return false;
        }

		if (IsReadied || !IsLoaded || !BlackPowderWeaponEnvironment.CanHandlePowder(readier))
		{
			return false;
		}
		if (_prototype.RequiresRest && !IsEmplaced)
		{
			return false;
		}
		if (_prototype.IgnitionFamily == MusketIgnitionFamily.Matchlock &&
			(!BlackPowderWeaponEnvironment.CanSustainOpenFlame(readier) ||
			 (_matchCord is null && !HasMatchCord(readier))))
		{
			return false;
		}
		if (_prototype.IgnitionFamily is not MusketIgnitionFamily.Matchlock && IgnitionStrikesRemaining <= 0)
		{
			return false;
		}
        if (WeaponType.RequiresFreeHandToReady &&
            readier.Body.FunctioningWieldingLocationsAvailableFor(Parent).Count() < 2)
        {
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    public string WhyCannotReady(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return string.Empty;
        if (LoadStage == 0 && _magazineContents.Count > 0) return "You must finish unloading the retained barrel contents before readying it.";


        if (!ItemManipulationGuard.CanManipulate(readier, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

		if (IsReadied)
		{
			return $"{Parent.HowSeen(readier, true)} is already readied.";
		}
		if (!IsLoaded)
		{
			return $"{Parent.HowSeen(readier, true)} must be fully loaded before it can be readied.";
		}
		if (!BlackPowderWeaponEnvironment.CanHandlePowder(readier))
		{
			return "You cannot ready a black-powder weapon while it is submerged.";
		}
		if (_prototype.RequiresRest && !IsEmplaced)
		{
			return $"You must emplace {Parent.HowSeen(readier)} on a rest before readying it.";
		}
		if (_prototype.IgnitionFamily == MusketIgnitionFamily.Matchlock &&
			!BlackPowderWeaponEnvironment.CanSustainOpenFlame(readier))
		{
			return "A match cord cannot remain lit here; it needs a gaseous atmosphere and reasonably dry weather.";
		}
		if (_prototype.IgnitionFamily == MusketIgnitionFamily.Matchlock && _matchCord is null && !HasMatchCord(readier))
		{
			return $"{Parent.HowSeen(readier, true)} needs a length of match cord before it can be readied.";
		}
		if (_prototype.IgnitionFamily is not MusketIgnitionFamily.Matchlock && IgnitionStrikesRemaining <= 0)
		{
			return $"{Parent.HowSeen(readier, true)} needs a fresh {(_prototype.IgnitionFamily == MusketIgnitionFamily.Wheellock ? "pyrite" : "flint")} before it can be readied.";
		}
        if (WeaponType.RequiresFreeHandToReady &&
            readier.Body.FunctioningWieldingLocationsAvailableFor(Parent).Count() < 2)
        {
            return
                $"You need at least one free {readier.Body.WielderDescriptionSingular} to ready {Parent.HowSeen(readier)}.";
        }

        throw new ApplicationException("Unknown WhyCannotReady reason in ready MusketGameItemComponent.");
    }

    /// <inheritdoc />
    public bool Ready(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return false;


        if (!ItemManipulationGuard.CanManipulate(readier, out var manipulationReason, Parent))
        {
            return false;
        }

        if (!CanReady(readier))
        {
            readier.Send(WhyCannotReady(readier));
            return false;
        }

		switch (_prototype.IgnitionFamily)
		{
			case MusketIgnitionFamily.Matchlock:
				if (_matchCord is null)
				{
					InstallMatchCord(readier);
					if (_matchCord is null || !MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier))
					{
						return false;
					}
				}
				MatchLit = true;
				break;
			case MusketIgnitionFamily.Wheellock:
				WheelWound = true;
				break;
		}
		readier.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.ReadyEmote, readier, readier, Parent),
			flags: OutputFlags.InnerWrap));
        IsReadied = true;
        Changed = true;
        return true;
    }

    /// <inheritdoc />
    public bool CanUnready(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return false;


		return IsReadied;
    }

    /// <inheritdoc />
    public string WhyCannotUnready(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return string.Empty;


		return $"{Parent.HowSeen(readier, true)} is not readied.";
    }

    /// <inheritdoc />
    public bool Unready(ICharacter readier)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(readier);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(readier)) return false;


        if (!CanUnready(readier))
        {
            readier.Send(WhyCannotUnready(readier));
            return false;
        }

        readier.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.UnreadyEmote, readier, readier, Parent),
            flags: OutputFlags.InnerWrap));
        IsReadied = false;
		MatchLit = false;
		WheelWound = false;
        Changed = true;
        return true;
    }

    /// <inheritdoc />
    public bool CanUnload(ICharacter loader)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return false;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return false;
        }

        if (IsJammed)
        {
            return false;
        }
		if (IsReadied)
		{
			return false;
		}

        if (_magazineContents.Count == 0 && LoadStage <= 1)
        {
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    public string WhyCannotUnload(ICharacter loader)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return string.Empty;


        if (!ItemManipulationGuard.CanManipulate(loader, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

        if (IsJammed)
        {
            return $"{Parent.HowSeen(loader, true)} is jammed and the jam must be cleared first.";
        }
		if (IsReadied)
		{
			return $"You must unready {Parent.HowSeen(loader)} before unloading it.";
		}

        if (_magazineContents.Count == 0 && LoadStage <= 1)
        {
            return $"{Parent.HowSeen(loader, true)} is already unloaded.";
        }

        throw new ApplicationException("Unknown reason in MusketGameItemComponent.WhyCannotUnload");
    }

    /// <inheritdoc />
    public IEnumerable<IGameItem> Unload(ICharacter loader)
    {
		using var execution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(loader);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return [];
		var canUnload = CanUnload(loader);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return [];
		if (!canUnload)
		{
			var reason = WhyCannotUnload(loader);
			if (MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) loader.Send(reason);
			return [];
		}
		var snapshot = _magazineContents.ToArray();
		var detached = new List<IGameItem>();
		// Create the carrier without publishing its lifecycle or claiming barrel contents.
		IGameItem bundle = snapshot.Length > 1 ? PileGameItemComponentProto.ItemPrototype.CreateNew() : null;
		var pile = bundle?.GetItemType<PileGameItemComponent>();
		var finishedBundle = false;
		try
		{
			var bundleCompletion = bundle is null ? null : ComponentUnloadCompletion.PrepareFloor(loader, bundle, loader);
			if (bundle is not null && (pile is null || bundleCompletion is null)) return [];
			var announced = false;
			foreach (var item in snapshot)
			{
				if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) break;
				if (!_magazineContents.Any(x => ReferenceEquals(x, item)) || !ComponentUnloadCompletion.OwnedBy(item, Parent)) continue;
				var floor = ComponentUnloadCompletion.PrepareFloor(loader, item, loader);
				if (floor is null || !MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) break;
				if (!announced)
				{
					IPerceivable removed = snapshot.Length > 1 ? new PerceivableGroup(snapshot) : item;
					loader.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.UnloadEmote, loader, loader, Parent, removed)));
					announced = true;
				}
				if (!_magazineContents.Any(x => ReferenceEquals(x, item)) || !ComponentUnloadCompletion.Detach(loader, item, Parent, () =>
				{
					_magazineContents.RemoveAll(x => ReferenceEquals(x, item));
					TapLoaded = false;
					IsReadied = false;
					// Stage zero with retained physical contents means interrupted unload residue.
					LoadStage = 0;
					IsBlankLoad = false;
					Changed = true;
				}, () => _magazineContents.Any(x => ReferenceEquals(x, item)))) break;
				detached.Add(item);
				if (pile is not null && !bundle.Deleted && !bundle.Destroyed && ComponentItemTransfer.IsDetached(item))
					pile.PutPreparedUnload(item);
				// A deleted/relocated carrier never steals custody back. Complete just this item.
				if (ComponentItemTransfer.IsDetached(item)) floor();
			}
			if (snapshot.Length == 0 && MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader))
			{
				loader.OutputHandler.Handle(new EmoteOutput(new Emote(_prototype.UnloadEmote, loader, loader, Parent, new DummyPerceivable("nothing"))));
				if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader)) return [];
				MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted(loader);
				LoadStage = 0;
				IsBlankLoad = false;
				TapLoaded = false;
				IsReadied = false;
				Changed = true;
			}
			if (bundle is not null && !bundle.Deleted && !bundle.Destroyed && pile.Contents.Any())
			{
				// Publish the pre-created carrier only with actually committed participants.
				bundle.Login();
				if (!bundle.Deleted && !bundle.Destroyed) bundle.HandleEvent(EventType.ItemFinishedLoading, bundle);
				bundleCompletion();
				finishedBundle = true;
				if (!bundle.Deleted && !bundle.Destroyed && MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader))
					bundle.SetPosition(PositionUndefined.Instance, PositionModifier.Behind, loader, null);
				return [bundle];
			}
			var single = detached.FirstOrDefault();
			if (single is not null && !single.Deleted && !single.Destroyed && MudSharp.NPC.AI.CommandExecutionScope.TryContinue(loader))
				single.SetPosition(PositionUndefined.Instance, PositionModifier.Behind, loader, null);
			return detached;
		}
		finally
		{
			// Never delete contents acquired through a callback or a published carrier.
			if (!finishedBundle && bundle is { Deleted: false, Destroyed: false } && pile is not null && !pile.Contents.Any()) bundle.Delete();
		}
    }

    /// <inheritdoc />
    public bool CanFire(ICharacter actor, IPerceivable target)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


        if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
        {
            return false;
        }

		return ReadyToFire &&
               !IsJammed &&
			   BlackPowderWeaponEnvironment.CanHandlePowder(actor) &&
			   (!_prototype.RequiresRest || IsEmplaced) &&
			   (_prototype.IgnitionFamily != MusketIgnitionFamily.Matchlock || MatchLit) &&
			   (_prototype.IgnitionFamily != MusketIgnitionFamily.Matchlock ||
				BlackPowderWeaponEnvironment.CanSustainOpenFlame(actor)) &&
			   (_prototype.IgnitionFamily != MusketIgnitionFamily.Wheellock || WheelWound) &&
			   (_prototype.IgnitionFamily == MusketIgnitionFamily.Matchlock || IgnitionStrikesRemaining > 0) &&
               _bayonet?.Parent.GetItemType<IBayonetAttachment>()?.BlocksFiring != true;
    }

    /// <inheritdoc />
    public string WhyCannotFire(ICharacter actor, IPerceivable target)
    {
        using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
        if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return string.Empty;


        if (!ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent))
        {
            return manipulationReason;
        }

        if (IsJammed)
        {
            return $"You cannot fire {Parent.HowSeen(actor)} because it is jammed.";
        }

        if (!IsLoaded)
        {
            return $"You cannot fire {Parent.HowSeen(actor)} because it is not loaded.";
        }

        if (!IsReadied)
        {
            return $"You cannot fire {Parent.HowSeen(actor)} because it has not been readied.";
        }

		if (!BlackPowderWeaponEnvironment.CanHandlePowder(actor))
		{
			return "You cannot fire a black-powder weapon while it is submerged.";
		}

		if (_prototype.RequiresRest && !IsEmplaced)
		{
			return $"You must emplace {Parent.HowSeen(actor)} on a rest before firing it.";
		}

        if (_bayonet?.Parent.GetItemType<IBayonetAttachment>()?.BlocksFiring == true)
        {
            return $"You cannot fire {Parent.HowSeen(actor)} while its plug bayonet is seated in the muzzle.";
        }

		if (_prototype.IgnitionFamily == MusketIgnitionFamily.Wheellock && !WheelWound)
		{
			return $"You must wind the wheel of {Parent.HowSeen(actor)} before firing it.";
		}

		if (_prototype.IgnitionFamily == MusketIgnitionFamily.Matchlock && !MatchLit)
		{
			return $"You must light the match of {Parent.HowSeen(actor)} before firing it.";
		}

		if (_prototype.IgnitionFamily == MusketIgnitionFamily.Matchlock &&
			!BlackPowderWeaponEnvironment.CanSustainOpenFlame(actor))
		{
			return $"The exposed match of {Parent.HowSeen(actor)} cannot burn in this atmosphere or precipitation.";
		}

		if (_prototype.IgnitionFamily is not MusketIgnitionFamily.Matchlock && IgnitionStrikesRemaining <= 0)
		{
			return $"{Parent.HowSeen(actor, true)} needs a fresh ignition stone before it can fire.";
		}
        throw new ApplicationException(
            "Unknown WhyCannotFire reason in MusketGameItemComponent.WhyCannotFire");
    }

    private double EvaluateFaultChance(ITraitExpression expression, ICharacter actor, IMusketCartridge cartridge,
        bool wadUsed)
    {
        return expression.EvaluateWith(actor, WeaponType.FireTrait, TraitBonusContext.MusketMisfire,
            ("operate", actor.TraitValue(WeaponType.OperateTrait)),
            ("skipclean", NeedsCleaning ? 1.0 : 0.0),
            ("precipitation", BlackPowderWeaponEnvironment.PrecipitationIntensity(actor)),
            ("gunquality", (int)Parent.Quality),
            ("cartridgeused", _magazineContents.Count == 1 && cartridge is not null ? 1.0 : 0.0),
            ("cartridgequality", _magazineContents.Count == 1 && cartridge is not null
                ? (int)cartridge.Parent.Quality
                : (int)ItemQuality.Standard),
            ("condition", Parent.Condition),
            ("wadused", wadUsed ? 1.0 : 0.0),
            ("wetpowder", _magazineContents.Any(x => x.SurfaceLiquidState.IsWet) ? 1.0 : 0.0),
            ("taploaded", TapLoaded ? 1.0 : 0.0));
    }

	internal static Outcome ShotProjectileOutcome(Outcome shotOutcome, int projectileIndex, double spreadPenalty) =>
		FirearmMath.ProjectileOutcome(shotOutcome, SingleShot, 0, projectileIndex, spreadPenalty, 1.0);

    /// <inheritdoc />
    public void Fire(ICharacter actor, IPerceiver target, Outcome shotOutcome, Outcome coverOutcome, OpposedOutcome defenseOutcome, IBodypart bodypart, IEmoteOutput defenseEmote, IPerceiver originalTarget)
	{
		using var execution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;
		var canManipulate = ItemManipulationGuard.CanManipulate(actor, out var manipulationReason, Parent);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;
		if (!canManipulate) { actor?.OutputHandler.Send(manipulationReason); return; }
		var canFire = CanFire(actor, target);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;
		if (!canFire)
		{
			var reason = WhyCannotFire(actor, target);
			if (MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) actor.Send(reason);
			return;
		}

		var prototype = _prototype;
		var snapshot = _magazineContents.ToArray();
		var remaining = snapshot.ToList();
		var expectedStage = LoadStage;
		var expectedBlank = IsBlankLoad;
		var wasBlank = IsBlankLoad;
		var expectedReadied = IsReadied;
		var expectedCleaning = NeedsCleaning;
		var expectedTap = TapLoaded;
		var expectedJam = IsJammed;
		var expectedWheel = WheelWound;
		var expectedStrikes = IgnitionStrikesRemaining;
		var expectedStone = _ignitionStone;
		var weaponBody = Parent.InInventoryOf;
		var weaponContainer = Parent.ContainedIn;
		var weaponRoom = ComponentItemTransfer.DirectLocationOf(Parent);
		var weaponBelt = Parent.GetItemType<IBeltable>()?.ConnectedTo;
		var launch = RouteSpatialService.Instance.GetEffectiveLocation(actor);
		bool CurrentLoad() => !Parent.Deleted && !Parent.Destroyed && ReferenceEquals(_prototype, prototype) &&
			ReferenceEquals(Parent.InInventoryOf, weaponBody) && ReferenceEquals(Parent.ContainedIn, weaponContainer) &&
			ReferenceEquals(ComponentItemTransfer.DirectLocationOf(Parent), weaponRoom) &&
			ReferenceEquals(Parent.GetItemType<IBeltable>()?.ConnectedTo, weaponBelt) &&
			LoadStage == expectedStage && IsBlankLoad == expectedBlank && IsReadied == expectedReadied &&
			NeedsCleaning == expectedCleaning && TapLoaded == expectedTap && IsJammed == expectedJam &&
			WheelWound == expectedWheel && IgnitionStrikesRemaining == expectedStrikes &&
			ReferenceEquals(_ignitionStone, expectedStone) && _magazineContents.Count == remaining.Count &&
			_magazineContents.Zip(remaining).All(pair => ReferenceEquals(pair.First, pair.Second)) &&
			remaining.All(item => ComponentUnloadCompletion.OwnedBy(item, Parent));
		bool Continue() => MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor) && CurrentLoad();
		if (!Continue()) return;

		// Native ignition is an actual accepted participant, before the later fault formula.
		if (prototype.IgnitionFamily is not MusketIgnitionFamily.Matchlock)
		{
			if (expectedStrikes == 1 && expectedStone is not null)
			{
				var stone = expectedStone;
				if (!ComponentUnloadCompletion.Detach(actor, stone, Parent, () =>
				{
					_ignitionStone = expectedStone = null;
					IgnitionStrikesRemaining = expectedStrikes = 0;
					if (prototype.IgnitionFamily == MusketIgnitionFamily.Wheellock) WheelWound = expectedWheel = false;
					Changed = true;
					MudSharp.NPC.AI.CommandExecutionScope.MarkRangedShotCommitted(actor);
				}, CurrentLoad)) return;
				// Consume only this detached spent stone; a callback's replacement/custody wins.
				if (ComponentItemTransfer.IsDetached(stone)) stone.Delete();
			}
			else
			{
				if (!Continue()) return;
				IgnitionStrikesRemaining = expectedStrikes = Math.Max(0, expectedStrikes - 1);
				if (prototype.IgnitionFamily == MusketIgnitionFamily.Wheellock) WheelWound = expectedWheel = false;
				Changed = true;
				MudSharp.NPC.AI.CommandExecutionScope.MarkRangedShotCommitted(actor);
			}
			if (!Continue()) return;
		}

		var misfire = false;
		var wadUsed = false;
		var cartridge = snapshot.FirstOrDefault()?.GetItemType<IMusketCartridge>();
		if (!Continue()) return;
		IAmmo ammunition = null;
		IGameItem ball = null;
		IGameItemProto bulletPrototype = null;
		IAmmunitionType ammunitionType = null;
		IGameItem FindPowder()
		{
			foreach (var item in snapshot)
			{
				if (!Continue()) return null;
				var commodity = item.GetItemType<ICommodity>();
				var isPowder = commodity is not null && commodity.Material == prototype.GunpowderMaterial;
				if (!Continue()) return null;
				if (isPowder) return item;
			}
			return null;
		}
		IGameItem FindWad()
		{
			if (prototype.WadItemTag is not { } tag) return null;
			foreach (var item in snapshot)
			{
				if (!Continue()) return null;
				var isWad = item.IsA(tag);
				if (!Continue()) return null;
				if (isWad) return item;
			}
			return null;
		}
		if (wasBlank)
		{
			var powder = FindPowder();
			if (!Continue()) return;
			var wad = FindWad();
			if (!Continue()) return;
			misfire = snapshot.Length != 2 || powder is null || wad is null;
			wadUsed = !misfire;
			if (misfire) Gameworld.DebugMessage("Musket blank misfired due to unexpected or missing physical barrel contents");
		}
		else if (snapshot.Length == 1)
		{
			misfire = cartridge is null;
			if (cartridge is not null)
			{
				ammunitionType = cartridge.AmmoType;
				if (!Continue()) return;
				bulletPrototype = cartridge.BulletProto;
				if (!Continue()) return;
				wadUsed = cartridge.IncludesWad;
				if (!Continue()) return;
				ammunition = cartridge;
			}
			else Gameworld.DebugMessage("Musket misfired due to unexpected item in barrel (count 1)");
		}
		else if (snapshot.Length is 2 or 3)
		{
			var powder = FindPowder();
			if (!Continue()) return;
			foreach (var item in snapshot)
			{
				var ballComponent = item.GetItemType<MusketBallGameItemComponent>();
				if (!Continue()) return;
				if (ballComponent is null) continue;
				ball = item;
				ammunition = ballComponent;
				ammunitionType = ballComponent.AmmoType;
				if (!Continue()) return;
				bulletPrototype = ballComponent.BulletProto;
				if (!Continue()) return;
				break;
			}
			var wad = FindWad();
			if (!Continue()) return;
			misfire = powder is null || ball is null || (wad is null && snapshot.Length == 3);
			wadUsed = wad is not null;
			if (misfire) Gameworld.DebugMessage("Musket misfired due to unexpected or missing item in barrel (count 2 or 3)");
		}
		else
		{
			misfire = true;
			Gameworld.DebugMessage("Musket misfired due to unexpected item in barrel (count >3)");
		}
		if (!Continue()) return;
		var potentiallyExplosive = 0;
		foreach (var item in snapshot)
		{
			var dangerous = item.IsItemType<MusketBallGameItemComponent>() ||
				item.IsItemType<IMusketCartridge>() || item.IsItemType<CommodityGameItemComponent>();
			if (!Continue()) return;
			if (dangerous) potentiallyExplosive++;
		}
		var catastrophe = potentiallyExplosive > 2;
		if (!misfire)
		{
			var chance = EvaluateFaultChance(prototype.MisfireChance, actor, cartridge, wadUsed);
			if (!Continue()) return;
			var roll = RandomUtilities.DoubleRandom(0.0, 1.0);
			Gameworld.DebugMessage($"Musket misfire chance #2{chance:P3}#0 rolled {roll:P3}");
			misfire = roll < chance;
		}
		if (!Continue()) return;

		// An accepted attempt consumes readiness. Retained physical residue stays explicit.
		LoadStage = expectedStage = 0;
		IsBlankLoad = expectedBlank = false;
		NeedsCleaning = expectedCleaning = true;
		IsReadied = expectedReadied = false;
		Changed = true;
		MudSharp.NPC.AI.CommandExecutionScope.MarkRangedShotCommitted(actor);
		MudSharp.Effects.Concrete.UnseenCombatOpening.Consume(actor, (originalTarget ?? target) as ICharacter);
		var isJam = false;
		if (misfire && !catastrophe)
		{
			// Preserve native jam inputs: NeedsCleaning is already true at this point.
			var chance = EvaluateFaultChance(prototype.JamChance, actor, cartridge, wadUsed);
			if (!Continue()) return;
			var roll = RandomUtilities.DoubleRandom(0.0, 1.0);
			Gameworld.DebugMessage($"Musket jam chance #2{chance:P3}#0 rolled {roll:P3}");
			isJam = roll < chance;
		}
		if (!Continue()) return;
		var source = ammunition?.Parent;
		var projectileCount = 1;
		var spreadPenalty = 0.0;
		var scatterType = ammunitionType?.ScatterType;
		if (!Continue()) return;
		if (!misfire && !wasBlank)
		{
			if (source is null || ammunitionType is null) return;
			if (bulletPrototype is not null) projectileCount = Math.Clamp(ammunitionType.ProjectileCount, 1, 32);
			if (!Continue()) return;
			spreadPenalty = ammunitionType.SpreadPenalty;
			if (!Continue()) return;
		}
		if (!RouteSpatialService.Instance.TryValidateLocation(launch, out _) || !Continue()) return;
		void FinishSourceAtLaunch()
		{
			if (!ComponentItemTransfer.IsDetached(source)) return;
			if (source is GameItem native)
			{
				if (!native.TryDropPrepared(launch)) return;
			}
			else source.MoveTo(launch);
			if (source.Deleted || source.Destroyed || source.InInventoryOf is not null || source.ContainedIn is not null ||
				source.GetItemType<IBeltable>()?.ConnectedTo is not null ||
				!ReferenceEquals(ComponentItemTransfer.DirectLocationOf(source), launch.Room) || source.RoomLayer != launch.Layer ||
				(launch.Room.RouteDefinition is not null && source.RoutePositionMetres != launch.RoutePositionMetres)) return;
			if (!launch.Room.GameItems.Any(item => ReferenceEquals(item, source))) launch.Room.Insert(source);
		}
		var sourceDetached = false;
		var sourceDispatched = false;
		try
		{
			var propagates = BlackPowderWeaponEnvironment.CanPropagateSound(actor);
			if (!Continue()) return;
			if (propagates && !(misfire && catastrophe))
			{
				actor.Location.HandleAudioEcho("A gun shot can be heard {0}.", AudioVolume.ExtremelyLoud, Parent,
					actor.RoomLayer, true, "gunshot");
				if (!Continue()) return;
			}
			var fireEmote = misfire && catastrophe ? prototype.FireEmoteCatastrophy :
				isJam ? prototype.FireEmoteJam : misfire ? prototype.FireEmoteMisfire : prototype.FireEmote;
			actor.OutputHandler.Handle(new EmoteOutput(new Emote(fireEmote, actor, actor,
				target ?? (IPerceivable)new DummyPerceivable("the air"), Parent),
				style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
			if (!Continue()) return;
			if (isJam)
			{
				IsJammed = expectedJam = true;
				Changed = true;
			}
			// Detach actual ammunition before fuel/wad; keep its live metadata until Fire returns.
			var participants = !misfire && !wasBlank && source is not null
				? new[] { source }.Concat(snapshot.Where(item => !ReferenceEquals(item, source))).ToArray()
				: snapshot;
			foreach (var item in participants)
			{
				if (!Continue()) return;
				if (!ComponentUnloadCompletion.Detach(actor, item, Parent, () =>
				{
					_magazineContents.RemoveAll(x => ReferenceEquals(x, item));
					remaining.RemoveAll(x => ReferenceEquals(x, item));
					Changed = true;
				}, CurrentLoad)) return;
				if (ReferenceEquals(item, source) && !misfire && !wasBlank)
				{
					sourceDetached = true;
					if (!ComponentItemTransfer.IsDetached(item)) return;
				}
				else if (ComponentItemTransfer.IsDetached(item)) item.Delete();
				if (!Continue()) return;
			}
			if (misfire && catastrophe)
			{
				if (!Continue()) return;
				if (propagates)
				{
					actor.Location.HandleAudioEcho("An explosion can be heard {0}.", AudioVolume.ExtremelyLoud,
						Parent, actor.RoomLayer, true, "explosion");
					if (!Continue()) return;
				}
				var damages = new List<IDamage>();
				foreach (var damageType in new[] { DamageType.Shrapnel, DamageType.Shockwave, DamageType.Burning })
				{
					if (!Continue()) return;
					var amount = prototype.CatastrophyDamageFormula.EvaluateDouble();
					if (!Continue()) return;
					damages.Add(new Damage { DamageType = damageType, DamageAmount = amount, PainAmount = amount, StunAmount = amount });
				}
				var explosion = new ExplosiveDamage(damages, 0.0, Parent.Size, Proximity.Immediate, false, null);
				if (!Continue()) return;
				var wounds = actor.Body.InventoryExploded(Parent, explosion).ToList();
				// Wounds already dealt must complete their native processing even after refusal.
				if (Continue()) wounds.AddRange(Parent.PassiveSufferDamage(explosion, Proximity.Intimate, Facing.Front));
				wounds.ProcessPassiveWounds();
				return;
			}
			if (misfire || wasBlank) return;
			for (var projectileIndex = 0; projectileIndex < projectileCount; projectileIndex++)
			{
				if (!Continue() || !ComponentItemTransfer.IsDetached(source)) break;
				var projectile = bulletPrototype?.CreateNew() ?? ball;
				if (projectile is null) continue;
				// Only this newly materialized projectile can finish custody after callback refusal.
				var completion = new ProjectileCustodyCompletion(actor, projectile, null, launch);
				try
				{
					if (!Continue() || !ComponentItemTransfer.IsDetached(source) || !completion.IsUnclaimed) return;
					if (projectileIndex == 0)
					{
						projectile.HandleEvent(EventType.ItemFinishedLoading, projectile);
						if (!Continue() || !ComponentItemTransfer.IsDetached(source) || !completion.IsUnclaimed) return;
						projectile.Login();
						if (!Continue() || !ComponentItemTransfer.IsDetached(source) || !completion.IsUnclaimed) return;
						if (ball is not null)
						{
							WeaponPoisonDeliveryHelper.CopyPoisonCoating(ball, projectile);
								if (!Continue() || !ComponentItemTransfer.IsDetached(source) || !completion.IsUnclaimed) return;
						}
					}
					projectile.Login();
					if (!Continue() || !ComponentItemTransfer.IsDetached(source) || !completion.IsUnclaimed) return;
					var projectileOutcome = ShotProjectileOutcome(shotOutcome, projectileIndex, spreadPenalty);
					var projectileBodypart = projectileIndex == 0 ? bodypart :
						(target as IHaveABody)?.Body?.RandomBodyPartGeometry(Orientation.Centre, Alignment.Front, Facing.Front) ?? bodypart;
					if (!Continue() || !ComponentItemTransfer.IsDetached(source) || !completion.IsUnclaimed) return;
					var weaponType = WeaponType;
					if (!Continue() || !ComponentItemTransfer.IsDetached(source) || !completion.IsUnclaimed) return;
					// Ammo.Fire owns the wound/impact receipt; do not later reclaim a lodged projectile.
					completion.PreserveExternalClaim();
					if (ReferenceEquals(projectile, source)) sourceDispatched = true;
					ammunition.Fire(actor, target, projectileOutcome, coverOutcome, defenseOutcome, projectileBodypart,
						projectile, weaponType, projectileIndex == 0 ? defenseEmote : null,
						new RangedFireContext(projectileIndex, projectileCount, scatterType));
				}
				finally { completion.Finish(); }
			}
		}
		finally
		{
			if (sourceDetached && !sourceDispatched && ComponentItemTransfer.IsDetached(source))
			{
				// Separate projectile sources are an already-detached spent load participant.
				if (bulletPrototype is not null || !ReferenceEquals(source, ball)) source.Delete();
				else FinishSourceAtLaunch();
			}
			if (Continue()) UseCondition(new ItemConditionUseContext(ItemConditionUseKind.RangedFire, shotOutcome,
				(int)(defenseOutcome?.Degree ?? OpposedOutcomeDegree.None)));
		}
	}

	/// <summary>
	/// Installs one physical gunflint or pyrite piece and restores the lock's strike reserve.
	/// The item must be a stackable source of the correct material; a one-unit split remains in the lock.
	/// </summary>
	public bool TryInstallIgnitionStone(ICharacter actor, IGameItem stone, out string reason)
	{
		using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
		reason = string.Empty;
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return false;


		if (!ItemManipulationGuard.CanManipulate(actor, out reason, Parent))
		{
			return false;
		}

		if (_prototype.IgnitionFamily == MusketIgnitionFamily.Matchlock)
		{
			reason = "Matchlocks use match cord rather than an ignition stone.";
			return false;
		}
		if (stone == Parent || stone.GetItemType<IStackable>() is null ||
		    _prototype.IgnitionSourceTag is null || !stone.IsA(_prototype.IgnitionSourceTag))
		{
			reason = "You must use a stackable physical item tagged as an ignition source.";
			return false;
		}

		var requiredMaterial = _prototype.IgnitionFamily == MusketIgnitionFamily.Wheellock ? "pyrite" : "flint";
		if (stone.Material?.Name.EqualTo(requiredMaterial) != true)
		{
			reason = $"{Parent.HowSeen(actor, true)} requires {requiredMaterial.ColourName()}.";
			return false;
		}

		var stack = stone.GetItemType<IStackable>()!;
		var installed = stack.Quantity > 1 ? stack.Split(1) : stone;
		if (installed == stone)
		{
			actor.Body.Take(stone);
		}
		else
		{
			installed.Login();
			installed.HandleEvent(EventType.ItemFinishedLoading, installed);
		}
		if (_ignitionStone is not null)
		{
			_ignitionStone.ContainedIn = null;
			_ignitionStone.InsertAtSource(actor);
		}
		installed.ContainedIn = Parent;
		_ignitionStone = installed;
		IgnitionStrikesRemaining = 100;
		WheelWound = false;
		Changed = true;
		reason = string.Empty;
		return true;
	}

	private bool HasMatchCord(ICharacter actor) =>
		CreateBoundPlan(actor, _prototype.MatchCordTemplate).PlanIsFeasible() == InventoryPlanFeasibility.Feasible;

	private void InstallMatchCord(ICharacter actor)
	{
		using var orderedComponentExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(actor);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;

		InstallMatchCord(actor, CreateBoundPlan(actor, _prototype.MatchCordTemplate));
	}

	internal void InstallMatchCord(ICharacter actor, IInventoryPlan plan)
	{
		if (plan.PlanIsFeasible() != InventoryPlanFeasibility.Feasible)
		{
			return;
		}
		var floor = ComponentUnloadCompletion.PrepareFloorDestination(actor, actor);
		if (floor is null) return;
		IGameItem installed = null;
		try
		{
			var result = plan.ExecuteWholePlan().FirstOrDefault(x => x.OriginalReference?.ToString() == "matchcord");
			if (result?.ActionState != DesiredItemState.Held ||
			    !MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;
			installed = TakeOnePhysicalItem(actor, result.PrimaryTarget);
			if (installed is null) return;
			if (!ComponentItemTransfer.ContainPrepared(installed, Parent, () => _matchCord is null,
				() => { _matchCord = installed; Changed = true; },
				() => { if (ReferenceEquals(_matchCord, installed)) { _matchCord = null; Changed = true; } })) return;
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ fit|fits $1 into the match holder of $0 and light|lights its exposed end.",
				actor, Parent, installed)));
		}
		finally
		{
			try
			{
				if (installed is null) plan.FinalisePlan();
				else plan.FinalisePlanWithExemptions([installed]);
			}
			finally
			{
				// Splitting can trigger a callback that invalidates the lock before adoption.
				if (ComponentItemTransfer.IsDetached(installed)) floor(installed);
			}
		}
	}

    #endregion

    #region Implementation of IBelt

    /// <inheritdoc />
    public SizeCategory MaximumSize => Parent.Size;

    /// <inheritdoc />
    public int MaximumNumberOfBeltedItems => 4;

    /// <inheritdoc />
    private IBeltable _bayonet;

    private IBeltable _ramrod;
    private IBeltable _cleaningRod;
    private IBeltable _sights;
    public IEnumerable<IBeltable> ConnectedItems
    {
        get
        {
            if (_bayonet is not null)
            {
                yield return _bayonet;
            }

            if (_ramrod is not null)
            {
                yield return _ramrod;
            }

            if (_cleaningRod is not null)
            {
                yield return _cleaningRod;
            }

            if (_sights is not null)
            {
                yield return _sights;
            }
        }
    }

    public void AddConnectedItem(IBeltable item)
    {
        item.ConnectedTo?.RemoveConnectedItem(item);
        if (item.Parent.IsItemType<IBayonetAttachment>())
        {
            _bayonet = item;
        }
		else if (_prototype.RamrodTag is { } ramrodTag && item.Parent.IsA(ramrodTag))
        {
            _ramrod = item;
        }
		else if (_prototype.CleaningRodTag is { } cleaningRodTag && item.Parent.IsA(cleaningRodTag))
		{
			_cleaningRod = item;
		}
        else if (_prototype.SightTag is not null && item.Parent.IsA(_prototype.SightTag))
        {
            _sights = item;
        }
        else
        {
            return;
        }

        item.ConnectedTo = this;
        Changed = true;
    }

    public void RemoveConnectedItem(IBeltable item)
    {
        if (_bayonet == item)
        {
            _bayonet = null;
        }

        if (_ramrod == item)
        {
            _ramrod = null;
        }

		if (_cleaningRod == item)
		{
			_cleaningRod = null;
		}

        if (_sights == item)
        {
            _sights = null;
        }

        item.ConnectedTo = null;
        Changed = true;
    }

    public IBeltCanAttachBeltableResult CanAttachBeltable(IBeltable beltable)
    {
        if (beltable.Parent.Size > MaximumSize)
        {
            return IBeltCanAttachBeltableResult.FailureTooLarge;
        }

        var bayonet = beltable.Parent.GetItemType<IBayonetAttachment>();
        if (bayonet is not null)
        {
            if (!bayonet.FitsBore(_prototype.BarrelBore))
            {
                return IBeltCanAttachBeltableResult.NotValidType;
            }

            return _bayonet is null
                ? IBeltCanAttachBeltableResult.Success
                : IBeltCanAttachBeltableResult.FailureExceedMaximumNumber;
        }

		if (_prototype.RamrodTag is { } ramrodTag && beltable.Parent.IsA(ramrodTag))
        {
            if (_ramrod is not null)
            {
                return IBeltCanAttachBeltableResult.FailureExceedMaximumNumber;
            }

            return IBeltCanAttachBeltableResult.Success;
        }

		if (_prototype.CleaningRodTag is { } cleaningRodTag && beltable.Parent.IsA(cleaningRodTag))
		{
			return _cleaningRod is null
				? IBeltCanAttachBeltableResult.Success
				: IBeltCanAttachBeltableResult.FailureExceedMaximumNumber;
		}

        if (_prototype.SightTag is not null && beltable.Parent.IsA(_prototype.SightTag))
        {
            return _sights is null
                ? IBeltCanAttachBeltableResult.Success
                : IBeltCanAttachBeltableResult.FailureExceedMaximumNumber;
        }

        return IBeltCanAttachBeltableResult.NotValidType;
    }

    #endregion
}
