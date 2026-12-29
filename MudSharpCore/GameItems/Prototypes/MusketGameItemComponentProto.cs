using ExpressionEngine;
using Microsoft.VisualBasic;
using MudSharp.Accounts;
using MudSharp.Body.Traits;
using MudSharp.Climate;
using MudSharp.Combat;
using MudSharp.Form.Material;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Units;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using System.Management;

#nullable enable annotations

namespace MudSharp.GameItems.Prototypes;

public class MusketGameItemComponentProto : GameItemComponentProto, IJammableWeaponPrototype, IBeltPrototype, IMeleeWeaponPrototype, IEmplaceableRangedWeaponPrototype, IConditionDegradingComponentPrototype
{
	private const string DefaultStartUnjam = "$0 work|works at the jam in $1 with $2.";
	private const string DefaultFailUnjam = "$0 fail|fails to dislodge the blockage in $1 and try|tries again.";

	public const string GunpowderMaterialName = "gunpowder";
	public const string WadTagName = "Musket Wadding";
	public const string RamrodTagName = "Musket Ramrod";
	public const string CleaningRodTagName = "Musket Cleaning Rod";
	public const string UnjammingToolTagName = "Musket Unjamming Tool";
	public const string MatchCordTagName = "Match Cord";
	public const string IgnitionSourceTagName = "Ignition Source";

	public ISolid? GunpowderMaterial =>
		Gameworld.Materials.Get(Gameworld.GetStaticLong("GunpowderMaterialId")) ??
		Gameworld.Materials.GetByName(GunpowderMaterialName) as ISolid;

	public ITag? WadItemTag => ResolveTag("WadItemTagId", WadTagName);
	public ITag? RamrodTag => ResolveTag("MusketRamrodTag", RamrodTagName);
	public ITag? CleaningRodTag => ResolveTag("MusketCleaningRamrodTag", CleaningRodTagName);
	public ITag? MusketUnjammingToolTag => ResolveTag("MusketUnjammingToolTag", UnjammingToolTagName);
	public ITag? MatchCordTag => ResolveTag("MusketMatchCordTag", MatchCordTagName);
	public ITag? IgnitionSourceTag => ResolveTag("MusketIgnitionSourceTag", IgnitionSourceTagName);

	private ITag? ResolveTag(string setting, string fallbackName)
	{
		return Gameworld.Tags.Get(Gameworld.GetStaticLong(setting)) ?? Gameworld.Tags.GetByName(fallbackName);
	}

    public override string TypeDescription => "Musket";

    #region Constructors
    protected MusketGameItemComponentProto(IFuturemud gameworld, IAccount originator) : base(gameworld, originator, "Musket")
    {
        MeleeWeaponType = gameworld.WeaponTypes.Get(gameworld.GetStaticLong("DefaultMusketMeleeWeaponType"));
        RangedWeaponType = gameworld.RangedWeaponTypes.FirstOrDefault(x => x.RangedWeaponType == Combat.RangedWeaponType.Musket);

        LoadEmoteBall = "$0 push|pushes $2$?3| wrapped in $3||$ into $1.";
        LoadEmoteCartridge = "$0 bite|bites open $2 and pour|pours a small amount of the charge into the priming pan of $1, close|closes the frizzen, rest|rests the whole gun butt-first on the ground and shove|shoves the cartridge down into the barrel.";
        LoadEmotePowder = "$0 pour|pours a small amount of charge into the priming pan of $1, close|closes the frizzen, rest|rests the whole gun butt-first on the ground and pour|pours $2 down the barrel.";
        LoadEmoteClean = "$0 push|pushes the worm-end of $2 into the barrel of $1 and remove|removes any remaining debris from previous shots.";
        LoadEmoteRamrod = "$0 push|pushes the ram-end of $2 into the barrel of $1, tamping down on the loaded shot.";
        LoadEmoteTap = "$0 hit|hits the butt-end of $1 on the ground, using gravity to force the shot into place.";
        ReadyEmote = "$0 pull|pulls the cock into the fire position on $1.";
		UnloadEmote = "@ empty|empties the barrel of $1 and recover|recovers $2.";
        UnreadyEmote = "$0 gently lower|lowers the cock of $1 out of the firing position.";
		StartUnjamEmote = DefaultStartUnjam;
        FinishUnjamEmote = "$0 successfully dislodge|dislodges the blockage in the barrel of $1, and discard|discards the debris.";
		FailUnjamEmote = DefaultFailUnjam;
        FireEmote = "@ squeeze|squeezes the trigger on $2 and it lets off a thundering blast towards $1.";
        FireEmoteJam = "@ squeeze|squeezes the trigger on $2 and it lets off a thundering blast towards $1, with a larger than usual kick.";
        FireEmoteMisfire = "@ squeeze|squeezes the trigger on $2 and it misfires, discharging its ammunition harmlessly and ineffectively with a thunderous blast of smoke.";
        FireEmoteCatastrophy = "@ squeeze|squeezes the trigger on $2 and it catastrophically explodes in &0's face!";

        PowderVolumePerShot = 6.5;
        BarrelBore = 0.8;
        MisfireChance = new TraitExpression("Max(0, sqrt(max(0, 70-operate))*0.075 + taploaded*0.1 + skipclean*0.1 + if(precipitation<3,precipitation,pow(precipitation,1.5))+(5-gunquality)*0.03+cartridgeused*(5-cartridgequality)*0.03+(1-sqrt(condition))*0.5-wadused*0.2+wetpowder*0.5)", gameworld);
        JamChance = new TraitExpression("0.1+cartridgeused*0.1+(1-condition)*0.5+taploaded*0.3", gameworld);
        CatastrophyDamageFormula = new ExpressionEngine.Expression("10+1d40");
    }

    protected MusketGameItemComponentProto(Models.GameItemComponentProto proto, IFuturemud gameworld) : base(proto, gameworld)
    {
    }

    protected override void LoadFromXml(XElement root)
    {
        LoadEmoteBall = root.Element("LoadEmoteBall").Value;
        LoadEmoteCartridge = root.Element("LoadEmoteCartridge").Value;
        LoadEmotePowder = root.Element("LoadEmotePowder").Value;
        LoadEmoteClean = root.Element("LoadEmoteClean").Value;
        LoadEmoteRamrod = root.Element("LoadEmoteRamrod").Value;
        LoadEmoteTap = root.Element("LoadEmoteTap").Value;

        ReadyEmote = root.Element("ReadyEmote").Value;
        UnloadEmote = root.Element("UnloadEmote").Value;
        UnreadyEmote = root.Element("UnreadyEmote").Value;
		StartUnjamEmote = root.Element("StartUnjamEmote")?.Value switch
		{
			null or "$0 push|pushes the worm-end of $2 into the barrel of $1, laboriously attempting to remove the jam." => DefaultStartUnjam,
			var custom => custom
		};
        FinishUnjamEmote = root.Element("FinishUnjamEmote")?.Value ?? "$0 successfully dislodge|dislodges the blockage in the barrel of $1, and discard|discards the debris.";
		FailUnjamEmote = root.Element("FailUnjamEmote")?.Value switch
		{
			null or "$0 fail|fails to dislodge the debris in the barrel of $1, but continue|continues with &his efforts." => DefaultFailUnjam,
			var custom => custom
		};

        FireEmote = root.Element("FireEmote").Value;
        FireEmoteJam = root.Element("FireEmoteJam").Value;
        FireEmoteMisfire = root.Element("FireEmoteMisfire").Value;
        FireEmoteCatastrophy = root.Element("FireEmoteCatastrophy").Value;

        _powderVolumePerShot = double.Parse(root.Element("PowderVolumePerShot").Value);
        _barrelBore = double.Parse(root.Element("BarrelBore").Value);
		IgnitionFamily = root.Element("Ignition")?.Value.TryParseEnum<MusketIgnitionFamily>(out var ignition) == true
			? ignition
			: MusketIgnitionFamily.Flintlock;
		IsRifled = (bool?)root.Element("Rifled") ?? false;
		RequiresRest = (bool?)root.Element("RequiresRest") ?? false;

        MisfireChance = new TraitExpression(root.Element("MisfireChance").Value, Gameworld);
        JamChance = new TraitExpression(root.Element("JamChance").Value, Gameworld);
        CatastrophyDamageFormula = new ExpressionEngine.Expression(root.Element("CatastrophyDamageFormula").Value);

        CanWieldProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("CanWieldProg")?.Value ?? "0"));
        WhyCannotWieldProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("WhyCannotWieldProg")?.Value ?? "0"));
        SightTag = Gameworld.Tags.Get(long.Parse(root.Element("SightTag")?.Value ?? "0"));
        ConditionMaintenance.LoadFromXml(root);

        _rangedWeaponType = Gameworld.RangedWeaponTypes.Get(long.Parse(root.Element("RangedWeaponType").Value));
        XElement element = root.Element("MeleeWeaponType");
        if (element != null)
        {
            MeleeWeaponType = Gameworld.WeaponTypes.Get(long.Parse(element.Value));
        }
        else
        {
            MeleeWeaponType = Gameworld.WeaponTypes.Get(Gameworld.GetStaticLong("DefaultMusketMeleeWeaponType"));
        }

        CalculateLoadTemplates();
    }
    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("LoadEmoteClean", new XCData(LoadEmoteClean)),
            new XElement("LoadEmoteCartridge", new XCData(LoadEmoteCartridge)),
            new XElement("LoadEmotePowder", new XCData(LoadEmotePowder)),
            new XElement("LoadEmoteBall", new XCData(LoadEmoteBall)),
            new XElement("LoadEmoteRamrod", new XCData(LoadEmoteRamrod)),
            new XElement("LoadEmoteTap", new XCData(LoadEmoteTap)),
            new XElement("ReadyEmote", new XCData(ReadyEmote)),
            new XElement("UnloadEmote", new XCData(UnloadEmote)),
            new XElement("UnreadyEmote", new XCData(UnreadyEmote)),
            new XElement("StartUnjamEmote", new XCData(StartUnjamEmote)),
            new XElement("FailUnjamEmote", new XCData(FailUnjamEmote)),
            new XElement("FinishUnjamEmote", new XCData(FinishUnjamEmote)),
            new XElement("FireEmote", new XCData(FireEmote)),
            new XElement("FireEmoteJam", new XCData(FireEmoteJam)),
            new XElement("FireEmoteMisfire", new XCData(FireEmoteMisfire)),
            new XElement("FireEmoteCatastrophy", new XCData(FireEmoteCatastrophy)),
            new XElement("RangedWeaponType", RangedWeaponType?.Id ?? 0),
            new XElement("MeleeWeaponType", MeleeWeaponType?.Id ?? 0),
            new XElement("PowderVolumePerShot", PowderVolumePerShot),
            new XElement("BarrelBore", BarrelBore),
			new XElement("Ignition", IgnitionFamily),
			new XElement("Rifled", IsRifled),
			new XElement("RequiresRest", RequiresRest),
            new XElement("MisfireChance", MisfireChance.OriginalFormulaText),
            new XElement("JamChance", JamChance.OriginalFormulaText),
            new XElement("CatastrophyDamageFormula", CatastrophyDamageFormula.OriginalExpression),
            new XElement("CanWieldProg", CanWieldProg?.Id ?? 0),
            new XElement("WhyCannotWieldProg", WhyCannotWieldProg?.Id ?? 0),
            new XElement("SightTag", SightTag?.Id ?? 0),
            ConditionMaintenance.SaveToXml()
        ).ToString();
    }

    #endregion

    #region Component Instance Initialising Functions
    public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false)
    {
        return new MusketGameItemComponent(this, parent, temporary);
    }

    public override IGameItemComponent LoadComponent(Models.GameItemComponent component, IGameItem parent)
    {
        return new MusketGameItemComponent(component, this, parent);
    }
    #endregion

    #region Initialisation Tasks
    public static void RegisterComponentInitialiser(GameItemComponentManager manager)
    {
        manager.AddBuilderLoader("Musket".ToLowerInvariant(), true, (gameworld, account) => new MusketGameItemComponentProto(gameworld, account));
        manager.AddDatabaseLoader("Musket", (proto, gameworld) => new MusketGameItemComponentProto(proto, gameworld));
        manager.AddTypeHelpInfo(
            "Musket",
            "A musket is a muzzle-loaded firearm with a matchlock, wheellock or flintlock.",
            BuildingHelpText
        );
    }

    public override IEditableRevisableItem CreateNewRevision(ICharacter initiator)
    {
        return CreateNewRevision(initiator, (proto, gameworld) => new MusketGameItemComponentProto(proto, gameworld));
    }
    #endregion

    #region Core Properties

    private void CalculateLoadTemplates()
    {
		bool HasTag(IGameItem item, ITag? tag) => tag is not null && item.IsA(tag);

        LoadTemplateClean = new InventoryPlanTemplate(Gameworld, new[]
            {
                new InventoryPlanPhaseTemplate(1, new[]
                {
					InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
						item => HasTag(item, CleaningRodTag), null, 1, originalReference: "cleaning rod"),
                    InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
                        item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
                })
            });
        LoadTemplateLoadPowder = new InventoryPlanTemplate(Gameworld, new[]
        {
                new InventoryPlanPhaseTemplate(1, new[]
                {
					new InventoryPlanActionHold(Gameworld, 0, 0, item =>
						item.GetItemType<ICommodity>() is { } commodity &&
						commodity.Material == GunpowderMaterial &&
						commodity.Weight >= PowderVolumePerShot, null, 0)
					{
						OriginalReference = "gunpowder",
						QuantityIsOptional = true,
						ItemsAlreadyInPlaceOverrideFitnessScore = true
					},
                    InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
                        item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
                })
            });
		LoadTemplateLoadBall = new InventoryPlanTemplate(Gameworld, new[]
		{
			new InventoryPlanPhaseTemplate(1, new[]
			{
                    InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0, item =>
                    {
                        MusketBallGameItemComponent ball = item.GetItemType<MusketBallGameItemComponent>();
                        if (ball is null)
                        {
                            return false;
                        }

                        if (ball.BulletBore > BarrelBore)
                        {
                            return false;
                        }

                        return true;
					}, null, 1, originalReference: "ball", useRetrievedItemAsResult: true, fitnessscorer: item =>
                    {
                        MusketBallGameItemComponent ball = item.GetItemType<MusketBallGameItemComponent>();
                        if (ball is null)
                        {
                            return 0.0;
                        }

						return int.MaxValue - BarrelBore + ball.BulletBore;
					}),
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
					item => HasTag(item, WadItemTag), null, 1, originalReference: "wad", useRetrievedItemAsResult: true),
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
                        item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
			})
		});
		LoadTemplateLoadWad = new InventoryPlanTemplate(Gameworld, new[]
		{
			new InventoryPlanPhaseTemplate(1, new[]
			{
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
					item => HasTag(item, WadItemTag), null, 1, originalReference: "wad", useRetrievedItemAsResult: true),
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
					item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
			})
		});
        LoadTemplateLoadCartridge = new InventoryPlanTemplate(Gameworld, new[]
        {
                new InventoryPlanPhaseTemplate(1, new[]
                {
                    InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0, item =>
                    {
                        return IsCompatibleCartridgeForLoading(item.GetItemType<IMusketCartridge>());
					}, null, 1, originalReference: "cartridge", useRetrievedItemAsResult: true, fitnessscorer: item =>
                    {
                        IMusketCartridge cartridge = item.GetItemType<IMusketCartridge>();
                        if (cartridge is null)
                        {
                            return 0.0;
                        }

                        return int.MaxValue - BarrelBore + cartridge.BulletBore;
                    }),
                    InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
                        item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
                })
            });
        LoadTemplateLoadRamrod = new InventoryPlanTemplate(Gameworld, new[]
        {
                new InventoryPlanPhaseTemplate(1, new[]
                {
					InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
						item => HasTag(item, RamrodTag), null, 1, originalReference: "ramrod"),
                    InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
                        item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
                })
            });
        LoadTemplateFinishLoading = new InventoryPlanTemplate(Gameworld, new[]
        {
            new InventoryPlanPhaseTemplate(1, new[]
            {
                InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Wielded, 0, 0,
                    item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
            })
        });
        UnjamTemplate = new InventoryPlanTemplate(Gameworld, new[]
        {
            new InventoryPlanPhaseTemplate(1, new[]
            {
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
					item => HasTag(item, MusketUnjammingToolTag), null, 1, originalReference: "ramrod"),
                InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
                    item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
            })
        });
		MatchCordTemplate = new InventoryPlanTemplate(Gameworld, new[]
		{
			new InventoryPlanPhaseTemplate(1, new[]
			{
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
					item => HasTag(item, MatchCordTag), null, 1, originalReference: "matchcord", useRetrievedItemAsResult: true),
				InventoryPlanAction.LoadAction(Gameworld, DesiredItemState.Held, 0, 0,
					item => item.GetItemType<IRangedWeapon>()?.Prototype == this, null, originalReference: "musket")
			})
		});
    }

    internal bool IsCompatibleCartridgeForLoading(IMusketCartridge? cartridge)
    {
        return cartridge is not null &&
               cartridge.AmmoType.RangedWeaponTypes.Contains(Combat.RangedWeaponType.Musket) &&
               cartridge.AmmoType.SpecificType.EqualTo(RangedWeaponType.SpecificAmmunitionGrade) &&
               cartridge.BulletProto is not null &&
               cartridge.BulletBore <= BarrelBore &&
               (cartridge.PowderMass is null ||
                Math.Abs(cartridge.PowderMass.Value - PowderVolumePerShot) <= 0.000001);
    }

    private IRangedWeaponType _rangedWeaponType;

    public IRangedWeaponType RangedWeaponType
    {
        get => _rangedWeaponType;
        set
        {
            _rangedWeaponType = value;
            CalculateLoadTemplates();
        }
    }

    private IWeaponType _meleeWeaponType;

    public IWeaponType MeleeWeaponType
    {
        get => _meleeWeaponType; set => _meleeWeaponType = value;
    }
#nullable enable
    public IFutureProg? CanWieldProg { get; private set; }
    public IFutureProg? WhyCannotWieldProg { get; private set; }
    public ITag? SightTag { get; private set; }
#nullable restore
    public IInventoryPlanTemplate LoadTemplateClean { get; set; }
    public IInventoryPlanTemplate LoadTemplateLoadPowder { get; set; }
    public IInventoryPlanTemplate LoadTemplateLoadBall { get; set; }
	public IInventoryPlanTemplate LoadTemplateLoadWad { get; set; }
    public IInventoryPlanTemplate LoadTemplateLoadCartridge { get; set; }
    public IInventoryPlanTemplate LoadTemplateLoadRamrod { get; set; }
    public IInventoryPlanTemplate LoadTemplateFinishLoading { get; set; }
    public IInventoryPlanTemplate UnjamTemplate { get; set; }
	public IInventoryPlanTemplate MatchCordTemplate { get; set; }

    public string LoadEmoteClean { get; set; }
    public string LoadEmoteCartridge { get; set; }
    public string LoadEmotePowder { get; set; }
    public string LoadEmoteBall { get; set; }
    public string LoadEmoteRamrod { get; set; }
    public string LoadEmoteTap { get; set; }

    public string ReadyEmote { get; set; }

    public string UnloadEmote { get; set; }

    public string UnreadyEmote { get; set; }
    public string StartUnjamEmote { get; set; }
    public string FinishUnjamEmote { get; set; }
    public string FailUnjamEmote { get; set; }
    public string FireEmote { get; set; }
    public string FireEmoteJam { get; set; }
    public string FireEmoteMisfire { get; set; }
    public string FireEmoteCatastrophy { get; set; }

    private double _powderVolumePerShot;

    public double PowderVolumePerShot
    {
        get => _powderVolumePerShot;
        set
        {
            _powderVolumePerShot = value;
            CalculateLoadTemplates();
        }
    }

    private double _barrelBore;

    public double BarrelBore
    {
        get => _barrelBore;
        set
        {
            _barrelBore = value;
            CalculateLoadTemplates();
        }
    }

    public ITraitExpression MisfireChance { get; set; }
    public ITraitExpression JamChance { get; set; }
    public ExpressionEngine.Expression CatastrophyDamageFormula { get; set; }
	public MusketIgnitionFamily IgnitionFamily { get; private set; } = MusketIgnitionFamily.Flintlock;
	public bool IsRifled { get; private set; }
	public bool RequiresRest { get; private set; }
    public ConditionMaintenanceProfile ConditionMaintenance { get; } = new(ConditionMaintenanceProfile.DefaultRangedOrMeleeUseExpression);

    #endregion

    public const string BuildingHelpText = @"A musket is a physical muzzle-loading firearm. Loose loads consume a measured gunpowder commodity, tagged wadding, and a typed musket ball; cartridges remain physical packaged ammunition. Cleaning, ramming, unjamming, match cord, and ignition stones likewise use real items.

The functional tool tags are installed by the Useful Seeder. This component controls weapon profile, charge, bore, ignition family, attachment slots, condition, and the echoes for each drill step.

	#3ranged <ranged type>#0 - sets the ranged weapon type; see #3show ranges#0
	#3melee <melee type>#0 - sets the weapon's melee profile
	#3powder <mass>#0 - sets the required gunpowder commodity mass per shot
	#3bore <number>#0 - sets the largest accepted ball or cartridge bore
	#3ignition <family>#0 - sets the lock family
	#3rifled#0 - toggles rifling
	#3rest#0 - toggles whether the weapon must be emplaced
	#3canwield <prog|none>#0 - sets or clears the wield permission prog
	#3whycantwield <prog|none>#0 - sets or clears its failure-message prog
	#3condition <option>#0 - configures condition degradation
	#3sighttag <tag|none>#0 - configures the reserved sight slot
	#3loadclean|loadpowder|loadball|loadcartridge|loadramrod|loadtap <emote>#0 - sets a loading-step echo
	#3unload|ready|unready <emote>#0 - sets the corresponding handling echo
	#3unjamstart|unjamfail|unjamfinish <emote>#0 - sets unjamming echoes
	#3fire|firejam|firemisfire|firecatastrophy <emote>#0 - sets firing-result echoes
	#3misfire|jam <formula>#0 - sets the corresponding probability formula
	#3catastrophy <formula>#0 - sets catastrophic damage";

    public override string ShowBuildingHelp => BuildingHelpText;

    #region Building Commands

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "ranged":
            case "ranged type":
            case "rangedtype":
            case "type":
                return BuildingCommandType(actor, command);
            case "loadclean":
                return BuildingCommandLoadEmoteClean(actor, command);
            case "loadcartridge":
                return BuildingCommandLoadEmoteCartridge(actor, command);
            case "loadpowder":
                return BuildingCommandLoadEmotePowder(actor, command);
            case "loadball":
                return BuildingCommandLoadEmoteBall(actor, command);
            case "loadramrod":
                return BuildingCommandLoadEmoteRamrod(actor, command);
            case "loadtap":
                return BuildingCommandLoadEmoteTap(actor, command);
            case "unload":
                return BuildingCommandUnloadEmote(actor, command);
            case "ready":
                return BuildingCommandReadyEmote(actor, command);
            case "unready":
                return BuildingCommandUnreadyEmote(actor, command);
            case "unjamstart":
            case "unjambegin":
                return BuildingCommandStartUnjamEmote(actor, command);
            case "unjamfinish":
            case "unjamend":
            case "unjam":
                return BuildingCommandFinishUnjamEmote(actor, command);
            case "unjamfail":
                return BuildingCommandFailUnjamEmote(actor, command);
            case "fire":
                return BuildingCommandFireEmote(actor, command);
            case "firejam":
                return BuildingCommandFireEmoteJam(actor, command);
            case "firemisfire":
                return BuildingCommandFireEmoteMisfire(actor, command);
            case "firecatasrophy":
			case "firecatastrophy":
			case "firecatastrophe":
                return BuildingCommandFireEmoteCatastrophy(actor, command);
            case "melee":
            case "meleetype":
            case "melee type":
            case "melee_type":
                return BuildingCommand_Melee(actor, command);
            case "powder":
                return BuildingCommandPowder(actor, command);
            case "misfire":
                return BuildingCommandMisfire(actor, command);
            case "jam":
                return BuildingCommandJam(actor, command);
            case "catastrophy":
			case "catastrophe":
                return BuildingCommandCatastrophyDamage(actor, command);
            case "bore":
                return BuildingCommandBore(actor, command);
			case "ignition":
				return BuildingCommandIgnition(actor, command);
			case "rifled":
				IsRifled = !IsRifled;
				Changed = true;
				actor.Send($"This musket is now {(IsRifled ? "rifled" : "smoothbore").ColourValue()}.");
				return true;
			case "rest":
			case "requiresrest":
				RequiresRest = !RequiresRest;
				Changed = true;
				actor.Send($"This musket {(RequiresRest ? "now requires" : "no longer requires").ColourValue()} a rest or emplacement.");
				return true;
            case "canwield":
            case "canwieldprog":
                return BuildingCommandCanWieldProg(actor, command);
            case "whycantwield":
            case "whycantwieldprog":
            case "whycannotwield":
            case "whycannotwieldprog":
                return BuildingCommandWhyCannotWieldProg(actor, command);
            case "condition":
                return ConditionMaintenance.BuildingCommand(actor, command, () => Changed = true);
            case "sighttag":
            case "sight tag":
            case "sights":
                return BuildingCommandSightTag(actor, command);
            default:
                return base.BuildingCommand(actor, command);
        }
    }

    private bool BuildingCommandSightTag(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which tag identifies attachable sights? Use {"none".ColourCommand()} to disable the sight slot.");
            return false;
        }

        if (command.SafeRemainingArgument.EqualToAny("none", "clear"))
        {
            SightTag = null;
            Changed = true;
            actor.OutputHandler.Send("This musket no longer accepts a tagged sight attachment.");
            return true;
        }

        var tag = long.TryParse(command.SafeRemainingArgument, out var value)
            ? Gameworld.Tags.Get(value)
            : Gameworld.Tags.GetByName(command.SafeRemainingArgument);
        if (tag is null)
        {
            actor.OutputHandler.Send("There is no such tag.");
            return false;
        }

        SightTag = tag;
        Changed = true;
        actor.OutputHandler.Send(
            $"This musket now accepts items tagged {SightTag.Name.ColourName()} in its sight slot.");
        return true;
    }

    private bool BuildingCommandCanWieldProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"You must either specify a prog, or the keyword #3none#0 to remove one.".SubstituteANSIColour());
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("none"))
        {
			WhyCannotWieldProg = null;
            Changed = true;
            actor.OutputHandler.Send($"This item will no longer use a prog to determine if it can be wielded.");
            return true;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Boolean,
            [
                [ProgVariableTypes.Character],
                [ProgVariableTypes.Character, ProgVariableTypes.Item]
            ]
        ).LookupProg();
        if (prog is null)
        {
            return false;
        }

        CanWieldProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This item will now use the {prog.MXPClickableFunctionName()} prog to determine if it can be wielded.");
        return true;
    }

    private bool BuildingCommandWhyCannotWieldProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"You must either specify a prog, or the keyword #3none#0 to remove one.".SubstituteANSIColour());
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("none"))
        {
            CanWieldProg = null;
            Changed = true;
            actor.OutputHandler.Send($"This item will no longer use a prog to generate an error message if it cannot be wielded.");
            return true;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Text,
            [
                [ProgVariableTypes.Character],
                [ProgVariableTypes.Character, ProgVariableTypes.Item]
            ]
        ).LookupProg();
        if (prog is null)
        {
            return false;
        }

        WhyCannotWieldProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This item will now use the {prog.MXPClickableFunctionName()} prog to generate an error message if it cannot be wielded.");
        return true;
    }

    private bool BuildingCommandStartUnjamEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for starting to unjam the musket?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket, $2 is the ramrod.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        StartUnjamEmote = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used when starting to unjam this musket:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandFinishUnjamEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for finishing unjamming the musket?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket, $2 is the ramrod.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        FinishUnjamEmote = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used when finishing unjamming this musket:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandFailUnjamEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for failing to unjam the musket?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket, $2 is the ramrod.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        FailUnjamEmote = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used when failing to unjam this musket:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

	private bool BuildingCommandIgnition(ICharacter actor, StringStack command)
	{
		if (!command.PopSpeech().TryParseEnum<MusketIgnitionFamily>(out var ignition))
		{
			actor.Send($"You must specify one of {Enum.GetValues<MusketIgnitionFamily>().Select(x => x.DescribeEnum()).ListToString()}.");
			return false;
		}

		IgnitionFamily = ignition;
		Changed = true;
		actor.Send($"This musket now uses {IgnitionFamily.DescribeEnum().ColourName()} ignition.");
		return true;
	}

    private bool BuildingCommandBore(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should be the bore (or gauge) or the balls this musket takes?");
            return false;
        }

        if (!double.TryParse(command.SafeRemainingArgument, out double value) || value <= 0.0)
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid bore.");
            return false;
        }

        BarrelBore = value;
        Changed = true;
        actor.OutputHandler.Send($"This musket now has a barrel bore of {value.ToStringN2Colour(actor)} and requires musket balls that match.");
        return true;
    }

    private bool BuildingCommandMisfire(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should be the formula for a misfire for this gun?");
            return false;
        }

        TraitExpression te = new(command.SafeRemainingArgument, Gameworld);
        if (te.HasErrors())
        {
            actor.OutputHandler.Send(te.Error);
            return false;
        }

        MisfireChance = te;
        Changed = true;
        actor.OutputHandler.Send($"The misfire chance for this musket is now a percentage defined by the formula {command.SafeRemainingArgument.ColourCommand()}.");
        return true;
    }

    private bool BuildingCommandJam(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should be the formula for a jam for this gun?");
            return false;
        }

        TraitExpression te = new(command.SafeRemainingArgument, Gameworld);
        if (te.HasErrors())
        {
            actor.OutputHandler.Send(te.Error);
            return false;
        }

        JamChance = te;
        Changed = true;
        actor.OutputHandler.Send($"The jam chance when misfiring for this musket is now a percentage defined by the formula {command.SafeRemainingArgument.ColourCommand()}.");
        return true;
    }

    private bool BuildingCommandCatastrophyDamage(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should be the damage done by this weapon when it explodes catastrophically?");
            return false;
        }

        Expression expr = new(command.SafeRemainingArgument);
        if (expr.HasErrors())
        {
            actor.OutputHandler.Send(expr.Error);
            return false;
        }

        CatastrophyDamageFormula = expr;
        Changed = true;
        actor.OutputHandler.Send($"The catastrophic explosion damage from this musket is now given by the formula {command.SafeRemainingArgument.ColourCommand()}.");
        return true;
    }

    private bool BuildingCommandPowder(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How much powder should be required per shot?");
            return false;
        }

        if (!Gameworld.UnitManager.TryGetBaseUnits(command.SafeRemainingArgument, UnitType.Mass, actor, out double value) || value <= 0.0)
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid mass of gunpowder.");
            return false;
        }

        PowderVolumePerShot = value;
        Changed = true;
        actor.OutputHandler.Send($"This musket now requires {Gameworld.UnitManager.DescribeExact(value, UnitType.Mass, actor).ColourValue()} of gunpowder per shot.");
        return true;
    }

    private bool BuildingCommand_Melee(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("Which melee weapon type do you want to set for this component?");
            return false;
        }

        IWeaponType type = long.TryParse(command.PopSpeech(), out long value)
            ? actor.Gameworld.WeaponTypes.Get(value)
            : actor.Gameworld.WeaponTypes.GetByName(command.Last);
        if (type == null)
        {
            actor.Send("There is no such melee weapon type.");
            return false;
        }

        MeleeWeaponType = type;
        Changed = true;
        actor.Send(
            $"This component will now use the melee weapon type {MeleeWeaponType.Name.TitleCase().Colour(Telnet.Green)}.");
        return true;
    }

    private bool BuildingCommandLoadEmoteClean(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for the cleaning loading step?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket, $2 is the ramrod.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        LoadEmoteClean = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used when this musket is cleaned during the loading steps:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandLoadEmotePowder(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for the powder loading step?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket, $2 is the powder, $3 is the powder container.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        LoadEmotePowder = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used for the powder loading step of this musket:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandLoadEmoteBall(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for the ball loading step?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket, $2 is the ball, $3 is the wad (but can be null).".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable(), null);
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        LoadEmoteBall = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used for the ball loading step of this musket:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandLoadEmoteCartridge(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for the cartridge loading step?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket, $2 is the cartridge.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        LoadEmoteCartridge = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used for the cartridge loading step of this musket:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandLoadEmoteRamrod(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for the ramrod loading step?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket, $2 is the ramrod.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        LoadEmoteRamrod = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used for the ramrod loading step of this musket:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandLoadEmoteTap(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What emote do you want to set for the tap loading step?");
            actor.OutputHandler.Send("Hint: $0 is the loader, $1 is the musket".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        LoadEmoteTap = emoteText;
        Changed = true;
        actor.OutputHandler.Send($"The following emote will now be used for the tap loading step of this musket:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandReadyEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What emote do you want to set for when people ready this gun?");
            actor.Send("Hint: $0 is the loader, $1 is the gun.".Colour(Telnet.Yellow));
            return false;
        }

        ReadyEmote = command.RemainingArgument.Fullstop();
        Changed = true;
        actor.Send($"The following emote will now be used when this gun is readied:\n\n{ReadyEmote}\n");
        return true;
    }

    private bool BuildingCommandUnloadEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What emote do you want to set for when people unload a clip from this gun?");
            actor.Send("Hint: $0 is the loader, $1 is the gun, $2 is the clip.".Colour(Telnet.Yellow));
            return false;
        }

        UnloadEmote = command.RemainingArgument.Fullstop();
        Changed = true;
        actor.Send($"The following emote will now be used when this gun is unloaded:\n\n{UnloadEmote}\n");
        return true;
    }

    private bool BuildingCommandUnreadyEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What emote do you want to set for when people empty the chamber on this gun?");
            actor.Send("Hint: $0 is the loader, $1 is the gun, $2 is the round in the chamber.".Colour(Telnet.Yellow));
            return false;
        }

        UnreadyEmote = command.RemainingArgument.Fullstop();
        Changed = true;
        actor.Send(
            $"The following emote will now be used when the chamber of this gun is emptied:\n\n{UnreadyEmote}\n");
        return true;
    }

    private bool BuildingCommandFireEmote(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What emote do you want to set for when people fire this musket?");
            actor.Send("Hint: $0 is the loader, $1 is the musket, $2 is the target.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        FireEmote = emoteText;
        Changed = true;
        actor.Send($"The following emote will now be used when this musket is fired:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandFireEmoteJam(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What emote do you want to set for when people fire this musket but it jams?");
            actor.Send("Hint: $0 is the loader, $1 is the musket, $2 is the target.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        FireEmoteJam = emoteText;
        Changed = true;
        actor.Send($"The following emote will now be used when this musket is fired but jams:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandFireEmoteMisfire(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What emote do you want to set for when people fire this musket but it misfires?");
            actor.Send("Hint: $0 is the loader, $1 is the musket, $2 is the target.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        FireEmoteMisfire = emoteText;
        Changed = true;
        actor.Send($"The following emote will now be used when this musket is fired but misfires:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandFireEmoteCatastrophy(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("What emote do you want to set for when people fire this musket and get a catastrophic failure?");
            actor.Send("Hint: $0 is the loader, $1 is the musket, $2 is the target.".Colour(Telnet.Yellow));
            return false;
        }

        string emoteText = command.SafeRemainingArgument.Fullstop();
        Emote emote = new(emoteText, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable(), new DummyPerceivable());
        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return false;
        }

        FireEmoteCatastrophy = emoteText;
        Changed = true;
        actor.Send($"The following emote will now be used when this musket is fired with a catastrophic failure:\n\n{emoteText.ColourCommand()}\n");
        return true;
    }

    private bool BuildingCommandType(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                $"What Ranged Weapon Type do you want to use for this musket? See {"show ranged".Colour(Telnet.Yellow)} for a list of ranged weapon types.");
            return false;
        }

        IRangedWeaponType type = long.TryParse(command.PopSpeech(), out long value)
            ? actor.Gameworld.RangedWeaponTypes.Get(value)
            : actor.Gameworld.RangedWeaponTypes.GetByName(command.Last);
        if (type == null)
        {
            actor.Send("There is no such ranged weapon type.");
            return false;
        }

        if (type.RangedWeaponType != Combat.RangedWeaponType.Musket)
        {
            actor.Send("You can only give muskets a ranged weapon type that is suitable for them.");
            return false;
        }

        RangedWeaponType = type;
        actor.Send(
            $"This musket will now be of type {RangedWeaponType.Name.TitleCase().Colour(Telnet.Green)}.");
        Changed = true;
        return true;
    }

    #endregion

    public override string ComponentDescriptionOLC(ICharacter actor)
    {
        return string.Format(actor, @"{0} (#{1:N0}r{2:N0}, {3})

This item is a muzzle-loading musket and uses the {4} ranged weapon type.
It has a barrel bore of {5} and uses {6} of gunpowder per shot.
It is also a melee weapon with type {7}.
The CanWield prog is {27} and the WhyCannotWield prog is {28}.
{29}
Misfire formula: {8}
Jam formula: {9}
Catastrophy Damage: {10}

Load Emote (Clean): {11}
Load Emote (Powder): {12}
Load Emote (Ball): {13}
Load Emote (Cartridge): {14}
Load Emote (Ramrod): {15}
Load Emote (Tap): {16}
Unload Emote: {17}
Ready Emote: {18}
Unready Emote: {19}
Start Unjam Emote: {20}
Finish Unjam Emote: {21}
Fail Unjam Emote: {22}
Fire Emote: {23}
Fire Emote (Misfire): {24}
Fire Emote (Jam): {25}
Fire Emote (Catasrophy): {26}",
            "Musket Game Item Component".Colour(Telnet.Cyan),
            Id,
            RevisionNumber,
            Name,
            RangedWeaponType.Name.ColourValue(),
            $"{BarrelBore.ToString("N2", actor)}in".ColourValue(),
            Gameworld.UnitManager.DescribeExact(PowderVolumePerShot, UnitType.Mass, actor).ColourValue(),
            MeleeWeaponType.Name.ColourValue(),
            MisfireChance.OriginalFormulaText.ColourCommand(),
            JamChance.OriginalFormulaText.ColourCommand(),
            CatastrophyDamageFormula.OriginalExpression.ColourCommand(),
            LoadEmoteClean.ColourCommand(),
            LoadEmotePowder.ColourCommand(),
            LoadEmoteBall.ColourCommand(),
            LoadEmoteCartridge.ColourCommand(),
            LoadEmoteRamrod.ColourCommand(),
            LoadEmoteTap.ColourCommand(),
            UnloadEmote.ColourCommand(),
            ReadyEmote.ColourCommand(),
            UnreadyEmote.ColourCommand(),
            StartUnjamEmote.ColourCommand(),
            FinishUnjamEmote.ColourCommand(),
            FailUnjamEmote.ColourCommand(),
            FireEmote.ColourCommand(),
            FireEmoteMisfire.ColourCommand(),
            FireEmoteJam.ColourCommand(),
            FireEmoteCatastrophy.ColourCommand(),
            CanWieldProg?.MXPClickableFunctionName() ?? "None".ColourError(),
            WhyCannotWieldProg?.MXPClickableFunctionName() ?? "None".ColourError(),
            ConditionMaintenance.Describe(actor)
            );
    }
}
