using ExpressionEngine;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Checks;
using Org.BouncyCastle.Asn1.Bsi;

namespace MudSharp.Magic.Capabilities;

public partial class SkillLevelBasedMagicCapability : SaveableItem, IMagicCapability, IMagicGatheringCapability, IMagicCastingCapability
{
    public virtual IMagicCapability Clone(string newName)
    {
        return new SkillLevelBasedMagicCapability(this, newName);
    }

    protected SkillLevelBasedMagicCapability(IFuturemud gameworld, string name, IMagicSchool school, ITraitDefinition trait)
    {
        Gameworld = gameworld;
        School = school;
        PowerLevel = 1;
        ConcentrationTrait = trait;
        _name = name;
        ShowMagicResourcesInPrompt = true;
        ConcentrationCapabilityExpression = new TraitExpression("1", Gameworld);
        ConcentrationDifficultyExpression = new TraitExpression("5", Gameworld);
        using (new FMDB())
        {
            Models.MagicCapability dbitem = new()
            {
                Name = Name,
                MagicSchoolId = School.Id,
                PowerLevel = PowerLevel,
                Definition = SaveToXml(),
                CapabilityModel = "skilllevel"
            };
            FMDB.Context.MagicCapabilities.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    protected SkillLevelBasedMagicCapability(SkillLevelBasedMagicCapability rhs, string name)
    {
        Gameworld = rhs.Gameworld;
        School = rhs.School;
        PowerLevel = rhs.PowerLevel;
        ConcentrationTrait = rhs.ConcentrationTrait;
        _name = name;
        ShowMagicResourcesInPrompt = rhs.ShowMagicResourcesInPrompt;
		// Leave _grantingRankIds empty so a draft clone cannot give office holders new powers.
        foreach ((ITraitDefinition Trait, double MinValue, IMagicPower Power) power in rhs._skillPowerMap)
        {
            _skillPowerMap.Add((power.Trait, power.MinValue, power.Power));
        }
        ConcentrationCapabilityExpression = new TraitExpression(rhs.ConcentrationCapabilityExpression.OriginalFormulaText, Gameworld);
        ConcentrationDifficultyExpression = new TraitExpression(rhs.ConcentrationDifficultyExpression.OriginalFormulaText, Gameworld);
        _resourceRegenerators.AddRange(rhs._resourceRegenerators);
		CloneGatheringMethodsFrom(rhs);
		CloneCastingFrom(rhs);
        using (new FMDB())
        {
            Models.MagicCapability dbitem = new()
            {
                Name = Name,
                MagicSchoolId = School.Id,
                PowerLevel = PowerLevel,
                Definition = SaveToXml(),
                CapabilityModel = "skilllevel"
            };

            FMDB.Context.MagicCapabilities.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    protected string ConfigurationLoadError { get; private set; }

    protected SkillLevelBasedMagicCapability(Models.MagicCapability capability, IFuturemud gameworld, bool tolerateIncomplete = false)
    {
        Gameworld = gameworld;
        _id = capability.Id;
        _name = capability.Name;
        PowerLevel = capability.PowerLevel;
        School = gameworld.MagicSchools.Get(capability.MagicSchoolId);
		XElement root = null;
		try
		{
        root = XElement.Parse(capability.Definition);
        ShowMagicResourcesInPrompt = (bool?)root.Element("ShowMagicResourcesInPrompt") ?? true;
		foreach (var rank in root.Elements("GrantRank"))
		{
			if (!long.TryParse(rank.Value, out var id) || id <= 0 || !_grantingRankIds.Add(id))
			{
				throw new FormatException("GrantRank entries must be distinct positive rank IDs.");
			}
		}
        foreach (XElement item in root.Elements("Power"))
        {
            _skillPowerMap.Add((gameworld.Traits.Get(long.Parse(item.Attribute("trait").Value)),
                double.Parse(item.Attribute("minvalue").Value),
                gameworld.MagicPowers.Get(long.Parse(item.Attribute("power").Value))));
        }

        ConcentrationTrait = gameworld.Traits.Get(long.Parse(root.Element("ConcentrationTrait").Value));
        ConcentrationCapabilityExpression =
            new TraitExpression(root.Element("ConcentrationCapabilityExpression").Value, gameworld);
        ConcentrationDifficultyExpression = new TraitExpression(root.Element("ConcentrationDifficultyExpression").Value, Gameworld);
        _resourceRegenerators.AddRange(root.Element("Regenerators")?.Elements().SelectNotNull(x =>
                           long.TryParse(x.Value, out long value)
                               ? gameworld.MagicResourceRegenerators.Get(value)
                               : gameworld.MagicResourceRegenerators.GetByName(x.Value)).ToList() ??
                       Enumerable.Empty<IMagicResourceRegenerator>());
		}
		catch (Exception ex) when (tolerateIncomplete)
		{
			ConfigurationLoadError = ex.Message;
			_grantingRankIds.Clear();
			_skillPowerMap.Clear(); _resourceRegenerators.Clear();
			ConcentrationCapabilityExpression = new TraitExpression("0", gameworld);
			ConcentrationDifficultyExpression = new TraitExpression(((int)Difficulty.Impossible).ToString(), gameworld);
		}

		if (root is not null)
		{
			LoadGatheringDefinition(root);
			LoadCastingDefinition(root);
		}
    }

    public virtual string SaveToXml()
    {
        XElement root = new("Definition",
            new XElement("ShowMagicResourcesInPrompt", ShowMagicResourcesInPrompt),
			_grantingRankIds.Order().Select(id => new XElement("GrantRank", id)),
            new XElement("ConcentrationTrait", ConcentrationTrait.Id),
            new XElement("ConcentrationCapabilityExpression", ConcentrationCapabilityExpression.OriginalFormulaText),
            new XElement("ConcentrationDifficultyExpression", ConcentrationDifficultyExpression.OriginalFormulaText),
            new XElement("Regenerators",
                from regenerator in Regenerators
                select new XElement("Regenerator", regenerator.Id)
            ),
            from power in _skillPowerMap
            select new XElement("Power",
                new XAttribute("trait", power.Trait.Id),
                new XAttribute("minvalue", power.MinValue),
                new XAttribute("power", power.Power.Id)
            )
		);
		SaveGatheringDefinition(root);
		SaveCastingDefinition(root);
		return root.ToString();
    }

    public static void RegisterLoader()
    {
        MagicCapabilityFactory.RegisterLoader("skilllevel",
            (capability, gameworld) => new SkillLevelBasedMagicCapability(capability, gameworld));
        MagicCapabilityFactory.RegisterBuilderLoader("skilllevel", (game, builder, args, name) =>
        {
            if (args.IsFinished)
            {
                builder.OutputHandler.Send("You must specify a magic school for this capability to belong to.");
                return null;
            }

            IMagicSchool school = game.MagicSchools.GetByIdOrName(args.PopSpeech());
            if (school is null)
            {
                builder.OutputHandler.Send($"The text {args.Last.ColourCommand()} is not a valid magic school.");
                return null;
            }

            if (args.IsFinished)
            {
                builder.OutputHandler.Send("Which trait should this capability use for concentration checks?");
                return null;
            }

            ITraitDefinition trait = game.Traits.GetByIdOrName(args.PopSpeech());
            if (trait is null)
            {
                builder.OutputHandler.Send($"The text {args.Last.ColourCommand()} is not a valid trait.");
                return null;
            }

            return new SkillLevelBasedMagicCapability(game, name, school, trait);
        });
    }

    #region Overrides of Item

    public override string FrameworkItemType => "MagicCapability";

    #endregion

    #region Implementation of IMagicCapability

    public IMagicSchool School { get; set; }
    public int PowerLevel { get; set; }
    public TraitExpression ConcentrationCapabilityExpression { get; set; }
    public TraitExpression ConcentrationDifficultyExpression { get; set; }
    public ITraitDefinition ConcentrationTrait { get; set; }
    public bool ShowMagicResourcesInPrompt { get; set; } = true; // TODO

    private readonly List<(ITraitDefinition Trait, double MinValue, IMagicPower Power)> _skillPowerMap = new();
	private readonly HashSet<long> _grantingRankIds = [];
	public IReadOnlyCollection<long> GrantingRankIds => _grantingRankIds;

    public virtual IEnumerable<IMagicPower> InherentPowers(ICharacter actor)
    {
        List<IMagicPower> powers = new();
        foreach ((ITraitDefinition trait, double minvalue, IMagicPower power) in _skillPowerMap)
        {
            if (!MudSharp.Effects.Concrete.PsychicSuppressionEffect.Suppresses(actor, "skill", trait.Id) && (actor.GetTrait(trait)?.Value ?? 0.0) >= minvalue)
            {
                if (!powers.Contains(power))
                {
                    powers.Add(power);
                }
            }
        }

        return powers;
    }

    public IEnumerable<IMagicPower> AllPowers => _skillPowerMap.Select(x => x.Power);

    public virtual double ConcentrationAbility(ICharacter actor)
    {
        return ConcentrationCapabilityExpression.Evaluate(actor, ConcentrationTrait);
    }

    public Difficulty GetConcentrationDifficulty(ICharacter actor, double concentrationPercentageOfCapability,
        double individualPowerConcentrationPercentage)
    {
        return (Difficulty)(int)Math.Round(Math.Max(0,
            Math.Min((int)Difficulty.Impossible, ConcentrationDifficultyExpression.EvaluateWith(actor,
                ConcentrationTrait,
                values: [("total", concentrationPercentageOfCapability),
                    ("power", individualPowerConcentrationPercentage)]))));
    }

    private readonly List<IMagicResourceRegenerator> _resourceRegenerators = new();
    public IEnumerable<IMagicResourceRegenerator> Regenerators => _resourceRegenerators;

    #endregion


    public const string HelpText = @"You can use the following options with this command:

	#3name <name>#0 - renames this capability
	#3level <##>#0 - sets the power level of this capability
	#3trait <which>#0 - sets the trait that is used with concentration checks
	#3regenerator <which>#0 - toggles a regenerator being given by this capability
	#3power <which> <trait> <minvalue>#0 - gives a power when the character has the trait above the value
	#3power <which>#0 - removes an existing power given by this capability
	#3grantrank <clan> <rank>#0 - toggles automatic access for active members holding exactly that rank
	#3showpower#0 - toggles showing magic resources in the prompt
	#3gather list|add|remove|show|set#0 - configures optional timed self and gentle gathering methods
	#3casting#0 - configures optional explicit spell admissions, traits and reserves

The following options have some more complex inputs:

	#3conpoints <formula>#0 - sets the formula for concentration points.

	This is a trait expression. See #3TE HELP#0 for a comprehensive list of options. 
	Uses the concentration trait from above as the variable with name #6variable#0.

	#3concentration <formula>#0 - sets the formula for concentration points

	This is a trait expression. See #3TE HELP#0 for a comprehensive list of options.
	Uses the concentration trait from above as the variable with name #6variable#0.
	Uses the variable #6total#0 for a range 0.0 - 1.0 showing what percentage of total existing powers are being sustained
	Uses the variable #6power#0 for a range 0.0 - 1.0 showing what percentage of total power is used by just this power";

    public virtual bool BuildingCommand(ICharacter actor, StringStack command)
    {
		if (command.PeekSpeech().EqualTo("casting"))
		{
			command.PopSpeech();
			return BuildingCommandCasting(actor, command);
		}
        switch (command.PopForSwitch())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "trait":
                return BuildingCommandTrait(actor, command);
            case "regenerator":
            case "generator":
            case "regen":
                return BuildingCommandRegenerator(actor, command);
            case "showpower":
            case "show":
                return BuildingCommandShowPower(actor);
            case "concentration":
            case "con":
            case "concentrationdifficulty":
            case "condifficulty":
                return BuildingCommandConcentrationDifficulty(actor, command);
            case "concentrationpoints":
            case "points":
            case "conpoints":
                return BuildingCommandConcentrationPoints(actor, command);
            case "power":
                return BuildingCommandPower(actor, command);
			case "grantrank":
				return BuildingCommandGrantRank(actor, command);
            case "level":
            case "powerlevel":
                return BuildingCommandPowerLevel(actor, command);
			case "gather":
			case "gathering":
				return BuildingCommandGathering(actor, command);
            default:
                actor.OutputHandler.Send(HelpText.SubstituteANSIColour());
                return false;
        }
    }

    private bool BuildingCommandPowerLevel(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send("You must enter a valid power level.");
            return false;
        }

        PowerLevel = value;
        Changed = true;
        actor.OutputHandler.Send($"This capability now has a power level of {PowerLevel.ToString("N0", actor).ColourValue()}.");
        return true;
    }

	private bool BuildingCommandGrantRank(ICharacter actor, StringStack command)
	{
		var clan = Gameworld.Clans.GetByIdOrName(command.PopSpeech());
		if (clan is null || command.IsFinished || clan.Ranks.GetByIdOrName(command.SafeRemainingArgument) is not { } rank)
		{
			actor.OutputHandler.Send("Specify a clan and one of its ranks.");
			return false;
		}

		var added = _grantingRankIds.Add(rank.Id);
		if (!added)
		{
			_grantingRankIds.Remove(rank.Id);
		}

		Gameworld.RefreshMagicCapabilityRanks();
		Changed = true;
		actor.OutputHandler.Send($"The rank {rank.Name.ColourName()} in {clan.Name.ColourName()} {(added ? "now grants" : "no longer grants")} this capability.");
		return true;
	}

    private bool BuildingCommandPower(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which power do you want to add or remove?");
            return false;
        }

        IMagicPower power = Gameworld.MagicPowers.GetByIdOrName(command.PopSpeech());
        if (power is null)
        {
            actor.OutputHandler.Send("There is no such power.");
            return false;
        }

        if (command.IsFinished)
        {
            if (_skillPowerMap.Any(x => x.Power == power))
            {
                _skillPowerMap.RemoveAll(x => x.Power == power);
                Changed = true;
                actor.OutputHandler.Send($"This capability will no longer give the {power.Name.Colour(power.School.PowerListColour)} power.");
                return true;
            }

            actor.OutputHandler.Send("What trait should be used to determine whether a character has this power?");
            return false;
        }

        if (School != power.School)
        {
            actor.OutputHandler.Send($"You can't add powers of the {power.School.Name.Colour(power.School.PowerListColour)} school to this capability as it is of the {School.Name.Colour(School.PowerListColour)} school.");
            return false;
        }

        ITraitDefinition trait = Gameworld.Traits.GetByIdOrName(command.PopSpeech());
        if (trait is null)
        {
            actor.OutputHandler.Send("There is no such trait.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What value does that trait need to be over to qualify?");
            return false;
        }

        if (!double.TryParse(command.SafeRemainingArgument, out double value))
        {
            actor.OutputHandler.Send("That is not a valid number.");
            return false;
        }

        _skillPowerMap.RemoveAll(x => x.Power == power);
        _skillPowerMap.Add((trait, value, power));
        Changed = true;
        actor.OutputHandler.Send($"This capability now gives the {power.Name.Colour(power.School.PowerListColour)} power when {trait.Name.ColourValue()} is at or above {value.ToString("N2", actor).ColourValue()} ({trait.Decorator.Decorate(value).ColourValue()}).");
        return true;
    }

    private bool BuildingCommandConcentrationDifficulty(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What formula do you want to use to arrive at final concentration difficulty?");
            return false;
        }

        TraitExpression formula = new(command.SafeRemainingArgument, Gameworld);
        if (formula.HasErrors())
        {
            actor.OutputHandler.Send(formula.Error);
            return false;
        }

        ConcentrationDifficultyExpression = formula;
        Changed = true;
        actor.OutputHandler.Send($"This capability now uses the formula {command.SafeRemainingArgument.ColourCommand()} to determine concentration difficulty.");
        return true;
    }

    private bool BuildingCommandConcentrationPoints(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What formula do you want to use to arrive at total concentration points?");
            return false;
        }

        TraitExpression formula = new(command.SafeRemainingArgument, Gameworld);
        if (formula.HasErrors())
        {
            actor.OutputHandler.Send(formula.Error);
            return false;
        }

        ConcentrationCapabilityExpression = formula;
        Changed = true;
        actor.OutputHandler.Send($"This capability now uses the formula {command.SafeRemainingArgument.ColourCommand()} to determine total concentration points.");
        return true;
    }

    private bool BuildingCommandShowPower(ICharacter actor)
    {
        ShowMagicResourcesInPrompt = !ShowMagicResourcesInPrompt;
        Changed = true;
        actor.OutputHandler.Send($"This capability will {ShowMagicResourcesInPrompt.NowNoLonger()} cause magic resources to be shown in the prompt.");
        return true;
    }

    private bool BuildingCommandRegenerator(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which regenerator do you want to toggle for this capability?");
            return false;
        }

        IMagicResourceRegenerator regenerator = Gameworld.MagicResourceRegenerators.GetByIdOrName(command.SafeRemainingArgument);
        if (regenerator is null)
        {
            actor.OutputHandler.Send("There is no such regenerator.");
            return false;
        }

        if (_resourceRegenerators.Remove(regenerator))
        {
            Changed = true;
            actor.OutputHandler.Send($"This capability will no longer give the {regenerator.Name.ColourName()} regenerator.");
            return true;
        }

        _resourceRegenerators.Add(regenerator);
        Changed = true;
        actor.OutputHandler.Send($"This capability will now give the {regenerator.Name.ColourName()} regenerator.");
        return true;
    }

    private bool BuildingCommandTrait(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"Which trait should this capability use to determine spell concentration?");
            return false;
        }

        ITraitDefinition trait = Gameworld.Traits.GetByIdOrName(command.SafeRemainingArgument);
        if (trait is null)
        {
            actor.OutputHandler.Send("There is no such trait.");
            return false;
        }

        ConcentrationTrait = trait;
        Changed = true;
        actor.OutputHandler.Send($"This capability will now use the {trait.Name.ColourValue()} {(trait is ISkillDefinition ? "skill" : "attribute")} to determine concentration.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to this capability?");
            return false;
        }

        string name = command.SafeRemainingArgument.TitleCase();
        if (Gameworld.MagicCapabilities.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send("There is already a capability with that name. Names must be unique.");
            return false;
        }

        actor.OutputHandler.Send($"You rename this capability from {Name.Colour(School.PowerListColour)} to {name.Colour(School.PowerListColour)}.");
        _name = name;
        Changed = true;
        return true;
    }

    public virtual string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Magic Capability #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitle(actor, Telnet.Magenta, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine($"Type: {"Skill Level Based".ColourValue()}");
        sb.AppendLine($"School: {School.Name.Colour(School.PowerListColour)}");
        sb.AppendLine($"Power Level: {PowerLevel.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Concentration Trait: {ConcentrationTrait.Name.ColourValue()}");
        sb.AppendLine($"Show Resources in Prompt: {ShowMagicResourcesInPrompt.ToColouredString()}");
		if (_grantingRankIds.Count > 0)
		{
			var grants = Gameworld.Clans.SelectMany(clan => clan.Ranks)
				.Where(rank => _grantingRankIds.Contains(rank.Id))
				.Select(rank => $"{rank.Clan.Name.ColourName()} - {rank.Name.ColourName()} (#{rank.Id.ToString("N0", actor)})");
			sb.AppendLine($"Granted by rank: {grants.ListToString()}");
		}
        sb.AppendLine();
        sb.AppendLine("Regenerators:");
        sb.AppendLine();
        foreach (IMagicResourceRegenerator regenerator in _resourceRegenerators)
        {
            sb.AppendLine($"\t#{regenerator.Id.ToString("N0", actor)} ({regenerator.Name.ColourName()}): {regenerator.GeneratedResources.Select(x => x.Name.ColourValue()).ListToString()}");
        }
        sb.AppendLine();
        sb.AppendLine("Powers:");
        sb.AppendLine();
        foreach ((ITraitDefinition Trait, double MinValue, IMagicPower Power) power in _skillPowerMap.OrderBy(x => x.Trait.Name).ThenBy(x => x.MinValue).ThenBy(x => x.Power.Name))
        {
            sb.AppendLine($"\t{power.Trait.Name.ColourName()} >= {power.MinValue.ToString("N2", actor).ColourValue()}: {power.Power.Name.Colour(power.Power.School.PowerListColour)}");
        }
		AppendGatheringShow(sb, actor);
		AppendCastingShow(sb, actor);
        return sb.ToString();
    }

    public override void Save()
    {
        Models.MagicCapability dbitem = FMDB.Context.MagicCapabilities.Find(Id);
        dbitem.Name = Name;
        dbitem.PowerLevel = PowerLevel;
        dbitem.MagicSchoolId = School.Id;
        dbitem.Definition = SaveToXml();
        Changed = false;
    }

    #region Implementation of IFutureProgVariable

    public ProgVariableTypes Type => ProgVariableTypes.MagicCapability;
    public object GetObject => this;

    public IProgVariable GetProperty(string property)
    {
        switch (property.ToLowerInvariant())
        {
            case "name":
                return new TextVariable(Name);
            case "id":
                return new NumberVariable(Id);
            case "powerlevel":
                return new NumberVariable(PowerLevel);
            case "school":
                return School;
            case "concentrationtrait":
                return ConcentrationTrait;
        }

        throw new ApplicationException("Invalid property requested in MagicCapability.GetProperty");
    }

    private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
    {
        return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "name", ProgVariableTypes.Text },
            { "id", ProgVariableTypes.Number },
            { "school", ProgVariableTypes.MagicSchool },
            { "powerlevel", ProgVariableTypes.Number },
            { "concentrationtrait", ProgVariableTypes.Trait }
        };
    }

    private static IReadOnlyDictionary<string, string> DotReferenceHelp()
    {
        return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "name", "The name of the magic capability" },
            { "id", "The Id of the magic capability" },
            { "school", "The school that this capability belongs to" },
            { "powerlevel", "The power level of this capability" },
            { "concentrationtrait", "The trait used for concentrating on sustained spells" }
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.MagicCapability,
            DotReferenceHandler(), DotReferenceHelp());
    }

    #endregion
}
