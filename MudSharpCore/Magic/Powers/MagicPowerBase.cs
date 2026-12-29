using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.Magic.Casting;
using MudSharp.Planes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using System.Numerics;
using System.Xml.XPath;

namespace MudSharp.Magic.Powers;

public abstract partial class MagicPowerBase : SaveableItem, IMagicPower
{
	private readonly string _seededIdentity;

    protected MagicPowerBase(Models.MagicPower power, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = power.Id;
        _name = power.Name;
        Blurb = power.Blurb;
        School = Gameworld.MagicSchools.Get(power.MagicSchoolId);
        _showHelpText = power.ShowHelp;
        XElement root = XElement.Parse(power.Definition);
		LoadPowerTags(root);
		LoadPowerAccess(root);
		LoadBodilyCosts(root);
		_seededIdentity = (string)root.Element("SeededIdentity");
        XElement psionicElement = root.Element("IsPsionic");
        if (psionicElement != null && bool.TryParse(psionicElement.Value, out bool psi))
        {
            IsPsionic = psi;
        }
        else
        {
            IsPsionic = false;
        }
        LoadPsionicTraceDefinition(root);
        XElement element = root.Element("CanInvokePowerProg");
        if (element == null)
        {
            throw new ApplicationException(
                $"There was no CanInvokePowerProg in the definition XML for power {Id} ({Name}).");
        }

        CanInvokePowerProg = long.TryParse(element.Value, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(element.Value);

        element = root.Element("WhyCantInvokePowerProg");
        if (element == null)
        {
            throw new ApplicationException(
                $"There was no WhyCantInvokePowerProg in the definition XML for power {Id} ({Name}).");
        }

        WhyCantInvokePowerProg = long.TryParse(element.Value, out value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(element.Value);

        element = root.Element("InvocationCosts");
        if (element != null)
        {
            foreach (XElement verbElement in element.Element("Verbs")?.Elements("Verb") ?? Enumerable.Empty<XElement>())
            {
                string verb = verbElement.Attribute("verb")?.Value ?? throw new ApplicationException(
                    $"There was no verb attribute in the InvocationCosts of a Verb element in the definition XML for power {Id} ({Name}).");
                foreach (XElement sub in verbElement.Elements())
                {
                    string which = sub.Attribute("resource")?.Value;
                    if (string.IsNullOrWhiteSpace(which))
                    {
                        throw new ApplicationException(
                            $"There was no resource attribute in the InvocationCosts in the definition XML for power {Id} ({Name}).");
                    }

                    IMagicResource resource = long.TryParse(which, out value)
                        ? gameworld.MagicResources.Get(value)
                        : gameworld.MagicResources.GetByName(which);
                    if (resource == null)
                    {
                        throw new ApplicationException(
                            $"Could not load the resource referred to by '{which}' in the InvocationCosts in the definition XML for power {Id} ({Name}).");
                    }

                    if (!double.TryParse(sub.Value, out double dvalue) || !double.IsFinite(dvalue) || dvalue < 0)
                    {
                        throw new ApplicationException(
                            $"Could not convert the amount in the InvocationCosts in the definition XML for power {Id} ({Name}).");
                    }

                    InvocationCosts.Add(verb, (resource, dvalue));
                }
            }
        }
    }

    protected MagicPowerBase(IFuturemud gameworld, IMagicSchool school, string name)
    {
        Gameworld = gameworld;
        School = school;
        _name = name;
        IsPsionic = false;
        CreatesPsionicTrace = false;
        PsionicTraceDuration = TimeSpan.FromMinutes(30);
        PsionicTraceReadDifficulty = Difficulty.Normal;
        PsionicTraceDescription = string.Empty;
        CanInvokePowerProg = Gameworld.AlwaysTrueProg;
        WhyCantInvokePowerProg = Gameworld.UniversalErrorTextProg;
    }

    protected void DoDatabaseInsert()
    {
        using (new FMDB())
        {
            MagicPower dbitem = new()
            {
                Name = Name,
                Blurb = Blurb,
                ShowHelp = _showHelpText,
                MagicSchoolId = School.Id,
                PowerModel = DatabaseType,
                Definition = SaveDefinition().ToString()
            };
            FMDB.Context.MagicPowers.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public sealed override string FrameworkItemType => "MagicPower";

    /// <summary>Returns a string that represents the current object.</summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString()
    {
        return $"Magic Power {Id} - {Name}";
    }

	public IEnumerable<ICharacter> AcquireAllValidTargets(ICharacter actor, MagicPowerDistance distance)
	{
		List<ICharacter> targets = new();
		switch (distance)
		{
			case MagicPowerDistance.AnyConnectedMind:
				targets.AddRange(
					actor.CombinedEffectsOfType<ConnectMindEffect>()
					     .Where(x => x.School == School)
					     .Select(x => x.TargetCharacter)
					     .Where(x => TargetIsValid(actor, x)));
				break;
			case MagicPowerDistance.AnyConnectedMindOrConnectedTo:
				targets.AddRange(
					actor.CombinedEffectsOfType<ConnectMindEffect>().Where(x => x.School == School)
					     .Select(x => x.TargetCharacter)
					     .Concat(actor.CombinedEffectsOfType<MindConnectedToEffect>().Where(x => x.School == School)
					                  .Select(x => x.OriginatorCharacter))
					     .Where(x => TargetIsValid(actor, x)));
				break;
			case MagicPowerDistance.SameLocationOnly:
				targets.AddRange(MagicPowerSpatialTargeting
					.AcquireTargets(actor, distance)
					.OfType<ICharacter>()
					.Except(actor)
					.Where(x => TargetIsValid(actor, x)));
				break;
			case MagicPowerDistance.AdjacentLocationsOnly:
				targets.AddRange(MagicPowerSpatialTargeting
					.AcquireTargets(actor, distance)
					.OfType<ICharacter>()
					.Except(actor)
					.Where(x => TargetIsValid(actor, x)));
				break;
			case MagicPowerDistance.SameAreaOnly:
				if (!actor.Location.Areas.Any())
				{
                    goto case MagicPowerDistance.AdjacentLocationsOnly;
                }

				targets.AddRange(actor.Location.Areas
				                      .SelectMany(x => x.Rooms.SelectMany(y => y.Characters))
				                      .Except(actor)
				                      .Where(x => TargetIsValid(actor, x)));
				break;
			case MagicPowerDistance.SameZoneOnly:
				targets.AddRange(actor.Location.Zone.Rooms
				                      .SelectMany(x => x.Characters)
				                      .Except(actor)
				                      .Where(x => TargetIsValid(actor, x)));
				break;
			case MagicPowerDistance.SameShardOnly:
				targets.AddRange(actor.Location.Shard.Rooms
				                      .SelectMany(x => x.Characters)
				                      .Except(actor)
				                      .Where(x => TargetIsValid(actor, x)));
				break;
			case MagicPowerDistance.SamePlaneOnly:
				targets.AddRange(actor.Location.Shard.Rooms
				                      .SelectMany(x => x.Characters)
				                      .Except(actor)
				                      .Where(x => actor.SharesPlaneWith(x))
				                      .Where(x => TargetIsValid(actor, x)));
				break;
			case MagicPowerDistance.SeenTargetOnly:
				targets.AddRange(actor.SeenTargets
				                      .OfType<ICharacter>()
				                      .Concat(actor.Location.Characters)
				                      .Except(actor)
				                      .Where(x => TargetIsValid(actor, x)));
				break;
			default:
				throw new ArgumentOutOfRangeException();
		}

        return targets;
    }

	public ICharacter AcquireTarget(ICharacter owner, string targetText, MagicPowerDistance distance)
	{
		switch (distance)
		{
			case MagicPowerDistance.AnyConnectedMind:
				return owner.CombinedEffectsOfType<ConnectMindEffect>()
				            .Where(x => x.School == School)
				            .Select(x => x.TargetCharacter)
				            .Where(x => TargetIsValid(owner, x))
				            .GetFromItemListByKeyword(targetText, owner);
			case MagicPowerDistance.AnyConnectedMindOrConnectedTo:
				return owner.CombinedEffectsOfType<ConnectMindEffect>().Where(x => x.School == School)
				            .Select(x => x.TargetCharacter)
				            .Concat(owner.CombinedEffectsOfType<MindConnectedToEffect>().Where(x => x.School == School)
				                         .Select(x => x.OriginatorCharacter))
				            .Where(x => TargetIsValid(owner, x))
				            .GetFromItemListByKeyword(targetText, owner);
			case MagicPowerDistance.SameLocationOnly:
				return MagicPowerSpatialTargeting
				            .AcquireTargets(owner, distance)
				            .OfType<ICharacter>()
				            .Where(x => TargetIsValid(owner, x))
				            .GetFromItemListByKeyword(targetText, owner);
			case MagicPowerDistance.AdjacentLocationsOnly:
				return MagicPowerSpatialTargeting
				            .AcquireTargets(owner, distance)
				            .OfType<ICharacter>()
				            .Except(owner)
				            .Where(x => TargetIsValid(owner, x))
				            .GetFromItemListByKeyword(targetText, owner);
			case MagicPowerDistance.SameAreaOnly:
				return owner.Location.Areas.Any()
					? owner.Location.Areas
					       .SelectMany(x => x.Rooms.SelectMany(y => y.Characters))
					       .Except(owner)
					       .Where(x => TargetIsValid(owner, x))
					       .GetFromItemListByKeyword(targetText, owner)
					: owner.Location.Characters
					       .Where(x => TargetIsValid(owner, x))
					       .GetFromItemListByKeyword(targetText, owner);
			case MagicPowerDistance.SameZoneOnly:
				return owner.Location.Zone.Rooms
				            .SelectMany(x => x.Characters)
				            .Except(owner)
				            .Where(x => TargetIsValid(owner, x))
				            .GetFromItemListByKeyword(targetText, owner);
			case MagicPowerDistance.SameShardOnly:
				return owner.Location.Shard.Rooms
				            .SelectMany(x => x.Characters)
				            .Except(owner)
				            .Where(x => TargetIsValid(owner, x))
				            .GetFromItemListByKeyword(targetText, owner);
			case MagicPowerDistance.SamePlaneOnly:
				return owner.Location.Shard.Rooms
				            .SelectMany(x => x.Characters)
				            .Except(owner)
				            .Where(x => owner.SharesPlaneWith(x))
				            .Where(x => TargetIsValid(owner, x))
				            .GetFromItemListByKeyword(targetText, owner);
			case MagicPowerDistance.SeenTargetOnly:
				return owner.SeenTargets
				            .OfType<ICharacter>()
				            .Concat(owner.Location.Characters)
				            .Except(owner)
				            .Where(x => TargetIsValid(owner, x)).GetFromItemListByKeyword(targetText, owner);
		}

        throw new ApplicationException("Unknown MagicPowerDistance in MagicPowerBase.AcquireTarget");
    }

	protected virtual bool TargetFilterFunction(ICharacter owner, ICharacter target)
	{
		return true;
	}

    protected virtual bool TargetIsValid(ICharacter owner, ICharacter target)
	{
		return TargetFilterFunction(owner, target) &&
		       (!IsPsionic || !PsionicTrafficHelper.CrossesDome(owner, target)) &&
		       CanReachTarget(owner, target);
	}

	// Multi-target powers discover recipients after their initial invocation check.
	internal bool CanReachTarget(ICharacter owner, IPerceivable target) =>
		RoomPolicyRules.PowerDenial(this, owner, [target]) is null &&
		MagicInterdictionHelper.GetInterdiction(owner, target, School, false) is null;

	protected static IMindContactConcealmentEffect GetMindConcealment(ICharacter source, ICharacter observer,
		IMagicSchool school)
	{
		return source.EffectsOfType<IMindContactConcealmentEffect>()
		             .FirstOrDefault(x => x.ConcealsIdentityFrom(source, observer, school));
	}

    public bool TargetIsInRange(ICharacter owner, ICharacter target, MagicPowerDistance distance)
    {
        switch (distance)
        {
            case MagicPowerDistance.AnyConnectedMind:
                return owner.CombinedEffectsOfType<ConnectMindEffect>().Any(x => x.TargetCharacter == target);
            case MagicPowerDistance.AnyConnectedMindOrConnectedTo:
                return owner.CombinedEffectsOfType<ConnectMindEffect>().Any(x => x.TargetCharacter == target) ||
                       owner.CombinedEffectsOfType<MindConnectedToEffect>().Any(x => x.OriginatorCharacter == target)
                    ;
            case MagicPowerDistance.SameLocationOnly:
				return MagicPowerSpatialTargeting.IsInRange(owner, target, distance);
            case MagicPowerDistance.AdjacentLocationsOnly:
				return MagicPowerSpatialTargeting.IsInRange(owner, target, distance);
            case MagicPowerDistance.SameAreaOnly:
                return owner.Location.Areas.Any(x => target.Location.Areas.Contains(x)) ||
                       owner.Location == target.Location;
            case MagicPowerDistance.SameZoneOnly:
                return owner.Location.Zone == target.Location.Zone;
            case MagicPowerDistance.SameShardOnly:
                return owner.Location.Shard == target.Location.Shard;
            case MagicPowerDistance.SamePlaneOnly:
                return owner.SharesPlaneWith(target);
            case MagicPowerDistance.SeenTargetOnly:
                return owner.SeenTargets.Concat(owner.Location.Characters.Except(owner).Where(x => owner.CanSee(x)))
                            .Contains(target);
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    #region Implementation of IMagicPower

    public IMagicSchool School { get; protected set; }

    public abstract string PowerType { get; }
    public abstract string DatabaseType { get; }

    protected string _showHelpText;

    /// <summary>
    /// True if this power is considered psionic rather than magical
    /// </summary>
    public bool IsPsionic { get; protected set; }

    public bool CreatesPsionicTrace { get; protected set; }
    public TimeSpan PsionicTraceDuration { get; protected set; }
    public Difficulty PsionicTraceReadDifficulty { get; protected set; }
    public string PsionicTraceDescription { get; protected set; }

    public virtual string ShowHelp(ICharacter voyeur)
    {
        StringBuilder sb = new();
        sb.AppendLine(Name.GetLineWithTitle(voyeur.InnerLineFormatLength, voyeur.Account.UseUnicode, Telnet.BoldMagenta,
            Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine($"School: {School.Name.Colour(School.PowerListColour)}");
        sb.AppendLine($"Blurb: {Blurb.ColourCommand()}");
        sb.AppendLine();
        sb.AppendLine(_showHelpText.SubstituteANSIColour().Wrap(voyeur.InnerLineFormatLength));
        if (InvocationCosts.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Costs to Use:");
            foreach (KeyValuePair<string, List<(IMagicResource Resource, double Cost)>> verb in InvocationCosts)
            {
                if (verb.Value.Any())
                {
                    sb.AppendLine(
                        $"\t{verb.Key.Proper().Colour(School.PowerListColour)}: {verb.Value.Select(x => $"{x.Cost.ToString("N2", voyeur)} {x.Resource.ShortName}".ColourValue()).ListToString()}");
                }
                else
                {
                    sb.AppendLine($"\t{verb.Key.Proper().Colour(School.PowerListColour)}: {"None".ColourValue()}");
                }
            }
        }

        return sb.ToString();
    }

    public abstract void UseCommand(ICharacter actor, string verb, StringStack command);

    protected bool HandleGeneralUseRestrictions(ICharacter actor)
    {
        if (actor.Movement != null)
        {
            actor.OutputHandler.Send("You cannot use that power while you are moving.");
            return false;
        }

        if (!actor.State.IsAble())
        {
            actor.OutputHandler.Send($"You cannot use that power while you are {actor.State.Describe()}.");
            return false;
        }

        if (actor.IsEngagedInMelee)
        {
            actor.OutputHandler.Send("You cannot use that power while you are in melee combat!");
            return false;
        }

        (bool truth, string blocks) = actor.IsBlocked("general");
        if (truth)
        {
            actor.OutputHandler.Send($"You cannot use that power because you are {blocks}.");
            return false;
        }

        return true;
    }

    public (bool Truth, IMagicResource missing) CanAffordToInvokePower(ICharacter actor, string verb)
    {
        List<(IMagicResource Resource, double Cost)> costs = InvocationCosts[verb];
        foreach ((IMagicResource resource, double cost) in costs)
        {
            if (MagicCastingService.IsConfiguredReserve(Gameworld, resource.Id)
                ? !InvocationResourcePayment.CanAfford(actor, resource, cost)
                : actor.MagicResourceAmounts.FirstOrDefault(x => x.Key == resource).Value < cost)
            {
                return (false, resource);
            }
        }

        return (true, null);
    }

    public void ConsumePowerCosts(ICharacter actor, string verb)
    {
		ConsumeBodilyCost(actor, verb);
        foreach ((IMagicResource resource, double cost) in InvocationCosts[verb])
        {
            InvocationResourcePayment.TryPay(actor, resource, cost);
        }
        CrimeExtensions.CheckPossibleCrimeAllAuthorities(actor,
                IsPsionic ? CrimeTypes.UnlawfulUseOfPsionics : CrimeTypes.UnlawfulUseOfMagic,
                null, null, Name);
    }

    public string Blurb { get; protected set; }
    public abstract IEnumerable<string> Verbs { get; }
    public IFutureProg CanInvokePowerProg { get; private set; }
	protected virtual ProgVariableTypes InvocationTargetType => ProgVariableTypes.Character;
    public IFutureProg WhyCantInvokePowerProg { get; private set; }

    public CollectionDictionary<string, (IMagicResource Resource, double Cost)> InvocationCosts { get; } = new(StringComparer.InvariantCultureIgnoreCase);

    protected virtual string SubtypeHelpText { get; }

    public virtual string HelpText => $@"You can use the following options with this magic power:

	#3name <name>#0 - renames the magic power
	#3school <which>#0 - sets the school the power belongs to
	#3blurb <blurb>#0 - sets the blurb for power list
	#3can <prog>#0 - sets a prog that controls if the power can be used
	#3cansee <prog|none>#0 - shows and offers this power only when a character prog permits it
	#3nomagic <allow|deny|default>#0 - controls use in rooms which prohibit magic
	#3why <prog>#0 - sets a prog that controls an error message if prog can't be used
	#3help#0 - drops you into an editor to write the player help file
	#3cost <verb> <which> <number>#0 - sets the cost of using a particular verb
	#3tag <name>#0 - toggles an explicit power activation tag
	#3psionic#0 - toggles whether this power is psionic for crime and policy purposes
	#3trace#0 - toggles durable psionic trace creation
	#3traceduration <timespan|seconds>#0 - sets how long durable traces last
	#3tracedifficulty <difficulty>#0 - sets how hard traces are to read
	#3tracedesc <text>#0 - sets the activity text for traces
	#3bodilycost <base> <skill> <willpower> [verbs]#0 - configures bodily stun activation costs (or none)
	#3stunupkeep <skill> <wisdom> <exemption prog|none> <attempts per minute>#0 - configures stun upkeep (or none)
{SubtypeHelpText}";

    public virtual bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "can":
            case "canprog":
            case "caninvokeprog":
                return BuildingCommandCanInvokeProg(actor, command);
			case "cansee":
			case "canseeprog":
				return BuildingCommandVisibility(actor, command);
			case "nomagic":
				return BuildingCommandNoMagic(actor, command);
            case "why":
            case "whycant":
            case "whycan't":
            case "whycantprog":
                return BuildingCommandWhyCantProg(actor, command);
            case "help":
            case "playerhelp":
                return BuildingCommandHelpText(actor);
            case "blurb":
                return BuildingCommandBlurb(actor, command);
            case "cost":
                return BuildingCommandCost(actor, command);
			case "bodilycost": return BuildingCommandBodilyCost(actor, command, false);
			case "stunupkeep": return BuildingCommandBodilyCost(actor, command, true);
            case "school":
                return BuildingCommandSchool(actor, command);
            case "tag":
                return BuildingCommandPowerTag(actor, command);
            case "psionic":
            case "psi":
                return BuildingCommandPsionic(actor);
            case "trace":
            case "traces":
                return BuildingCommandTrace(actor);
            case "traceduration":
            case "tracetime":
                return BuildingCommandTraceDuration(actor, command);
            case "tracedifficulty":
            case "tracediff":
                return BuildingCommandTraceDifficulty(actor, command);
            case "tracedesc":
            case "tracedescription":
                return BuildingCommandTraceDescription(actor, command);
        }

        actor.OutputHandler.Send(HelpText.SubstituteANSIColour());
        return false;
    }

    protected void EnablePsionicTraceDefaults(string description = "")
    {
        CreatesPsionicTrace = true;
        PsionicTraceDuration = PsionicTraceDuration <= TimeSpan.Zero ? TimeSpan.FromMinutes(30) : PsionicTraceDuration;
        if (!string.IsNullOrWhiteSpace(description))
        {
            PsionicTraceDescription = description;
        }
    }

    private void LoadPsionicTraceDefinition(XElement root)
    {
        PsionicTraceDuration = TimeSpan.FromMinutes(30);
        PsionicTraceReadDifficulty = Difficulty.Normal;
        PsionicTraceDescription = string.Empty;
        XElement trace = root.Element("PsionicTrace");
        if (trace is null)
        {
            CreatesPsionicTrace = false;
            return;
        }

        CreatesPsionicTrace = bool.Parse(trace.Element("Enabled")?.Value ?? "false");
        PsionicTraceDuration = TimeSpan.FromSeconds(double.Parse(trace.Element("DurationSeconds")?.Value ?? "1800"));
        PsionicTraceReadDifficulty = (Difficulty)int.Parse(trace.Element("ReadDifficulty")?.Value ?? ((int)Difficulty.Normal).ToString());
        PsionicTraceDescription = trace.Element("Description")?.Value ?? string.Empty;
    }

    private bool BuildingCommandTrace(ICharacter actor)
    {
        CreatesPsionicTrace = !CreatesPsionicTrace;
        Changed = true;
        actor.OutputHandler.Send($"This power will {CreatesPsionicTrace.NowNoLonger()} leave durable psionic traces.");
        return true;
    }

    private bool BuildingCommandTraceDuration(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How long should traces from this power last?");
            return false;
        }

        TimeSpan newDuration;
        if (!double.TryParse(command.SafeRemainingArgument, out var seconds) || !double.IsFinite(seconds))
        {
            if (!TimeSpan.TryParse(command.SafeRemainingArgument, actor, out var parsed))
            {
                actor.OutputHandler.Send("That is not a valid number of seconds or timespan.");
                return false;
            }

            newDuration = parsed;
        }
        else
        {
            newDuration = TimeSpan.FromSeconds(seconds);
        }

        if (newDuration <= TimeSpan.Zero)
        {
            actor.OutputHandler.Send("Trace duration must be positive.");
            return false;
        }

        PsionicTraceDuration = newDuration;
        Changed = true;
        actor.OutputHandler.Send($"Traces from this power will now last {PsionicTraceDuration.Describe(actor).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandTraceDifficulty(ICharacter actor, StringStack command)
    {
        if (!command.SafeRemainingArgument.TryParseEnum(out Difficulty difficulty))
        {
            actor.OutputHandler.Send($"Valid difficulties are {Enum.GetValues<Difficulty>().Select(x => x.DescribeColoured()).ListToString()}.");
            return false;
        }

        PsionicTraceReadDifficulty = difficulty;
        Changed = true;
        actor.OutputHandler.Send($"Trace reads now use {difficulty.DescribeColoured()} difficulty.");
        return true;
    }

    private bool BuildingCommandTraceDescription(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should traces from this power be described as?");
            return false;
        }

        PsionicTraceDescription = command.SafeRemainingArgument;
        Changed = true;
        actor.OutputHandler.Send($"Trace activity will now be described as {PsionicTraceDescription.ColourValue()}.");
        return true;
    }

    private bool BuildingCommandPsionic(ICharacter actor)
    {
        IsPsionic = !IsPsionic;
        if (IsPsionic && !CreatesPsionicTrace)
        {
            EnablePsionicTraceDefaults();
        }
        Changed = true;
        actor.OutputHandler.Send($"This power is {IsPsionic.NowNoLonger()} considered psionic.");
        return true;
    }

    private bool BuildingCommandSchool(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which magic school do you want to move this power to?");
            return false;
        }

        IMagicSchool school = Gameworld.MagicSchools.GetByIdOrName(command.SafeRemainingArgument);
        if (school is null)
        {
            actor.OutputHandler.Send("There is no such magic school.");
            return false;
        }

        if (Gameworld.MagicPowers.Where(x => x.School == school).Any(x => x.Name.EqualTo(Name)))
        {
            actor.OutputHandler.Send($"There is already a power in the {school.Name.Colour(school.PowerListColour)} named {Name.ColourName()}. Names must be unique per school.");
            return false;
        }

        School = school;
        Changed = true;
        actor.OutputHandler.Send($"This magic power now belongs to the {school.Name.Colour(school.PowerListColour)} magic school.");
        return true;
    }

    private bool BuildingCommandCost(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"Which verb do you want to change the cost for? The available verbs are {Verbs.Select(x => x.ColourName()).ListToString()}.");
            return false;
        }

        string verb = command.PopSpeech();
        if (Verbs.All(x => !x.EqualTo(verb)) && !(this is MagicDefensePower defense && verb.EqualTo(defense.ReactionVerb)))
        {
            actor.OutputHandler.Send($"There is no such verb for this power. The available verbs are {Verbs.Select(x => x.ColourName()).ListToString()}.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which magic resource would you like to alter the cost of?");
            return false;
        }

        IMagicResource resource = Gameworld.MagicResources.GetByIdOrName(command.PopSpeech());
        if (resource is null)
        {
            actor.OutputHandler.Send("There is no such chargen resource.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"How much {resource.Name.ColourValue()} should be expended when using the {verb.ColourCommand()} verb? Use 0 to remove a cost.");
            return false;
        }

        if (!double.TryParse(command.SafeRemainingArgument, out double value) || !double.IsFinite(value))
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid number.");
            return false;
        }

        InvocationCosts[verb].RemoveAll(x => x.Resource == resource);
        Changed = true;
        if (value <= 0.0)
        {
            actor.OutputHandler.Send($"It will no longer cost any {resource.Name.ColourValue()} to use the {verb.ColourCommand()} verb with this power.");
            return true;
        }

        InvocationCosts[verb].Add((resource, value));
        actor.OutputHandler.Send($"It will now cost {value.ToString("N3", actor).ColourValue()} {resource.ShortName.ColourValue()} to use the {verb.ColourCommand()} verb for this power.");
        return true;
    }

    private bool BuildingCommandBlurb(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should the blurb for the school's power list be?");
            return false;
        }

        Blurb = command.SafeRemainingArgument.ProperSentences();
        Changed = true;
        actor.OutputHandler.Send($"You change this power's blurb to: {Blurb.ColourCommand()}");
        return true;
    }

    private bool BuildingCommandHelpText(ICharacter actor)
    {
        if (!string.IsNullOrEmpty(_showHelpText))
        {
            actor.OutputHandler.Send($"Replacing:\n\n{_showHelpText.ProperSentences().Wrap(actor.InnerLineFormatLength, "\t")}");
        }

        actor.OutputHandler.Send("Enter the player help text in the editor below.");
        actor.EditorMode(PostAction, CancelAction, suppliedArguments: [actor]);
        return true;
    }

    private void CancelAction(IOutputHandler handler, object[] args)
    {
        handler.Send("You decide not to edit the player help text.");
    }

    private void PostAction(string text, IOutputHandler handler, object[] args)
    {
        ICharacter actor = (ICharacter)args[0];
        _showHelpText = text.Trim().ProperSentences();
        Changed = true;
        handler.Send($"You set the player help text of this magic power to:\n\n{_showHelpText.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t")}");
    }

    private bool BuildingCommandWhyCantProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What prog should be used to send an error message about why this power can't be invoked?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument, ProgVariableTypes.Text,
            [
                [ProgVariableTypes.Character],
                [ProgVariableTypes.Character, InvocationTargetType],
            ]
        ).LookupProg();
        if (prog is null)
        {
            return false;
        }

        WhyCantInvokePowerProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This power now uses the {prog.MXPClickableFunctionName()} prog to generate error messages about power invocation.");
        return true;
    }

    private bool BuildingCommandCanInvokeProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What prog should be used to control whether this power can be invoked?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument, ProgVariableTypes.Boolean,
            [
                [ProgVariableTypes.Character],
                [ProgVariableTypes.Character, InvocationTargetType],
            ]
        ).LookupProg();
        if (prog is null)
        {
            return false;
        }

        CanInvokePowerProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This power now uses the {prog.MXPClickableFunctionName()} prog to determine whether a power can be invoked.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to this power?");
            return false;
        }

        string name = command.SafeRemainingArgument.TitleCase();
        if (Gameworld.MagicPowers.Where(x => x.School == School).Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send($"There is already a magic power in the {School.Name.Colour(School.PowerListColour)} magic school with the name {name.ColourName()}. Names must be unique per school.");
            return false;
        }

        actor.OutputHandler.Send($"You rename the {Name.ColourName()} power to {name.ColourName()}.");
        _name = name;
        Changed = true;
        return true;
    }

    protected abstract void ShowSubtype(ICharacter actor, StringBuilder sb);

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Magic Power #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitle(actor, School.PowerListColour, Telnet.BoldWhite));
        sb.AppendLine($"Type: {PowerType.ColourValue()}");
        sb.AppendLine($"School: {School.Name.Colour(School.PowerListColour)}");
        sb.AppendLine($"Psionic: {IsPsionic.ToColouredString()}");
		sb.AppendLine($"Power Tags: {PowerTags.Select(x => x.ColourName()).ListToString()}");
        sb.AppendLine($"Leaves Traces: {CreatesPsionicTrace.ToColouredString()}");
        if (CreatesPsionicTrace)
        {
            sb.AppendLine($"Trace Duration: {PsionicTraceDuration.Describe(actor).ColourValue()}");
            sb.AppendLine($"Trace Read Difficulty: {PsionicTraceReadDifficulty.DescribeColoured()}");
            sb.AppendLine($"Trace Description: {(string.IsNullOrWhiteSpace(PsionicTraceDescription) ? "Default".ColourValue() : PsionicTraceDescription.ColourCommand())}");
        }
        sb.AppendLine($"Blurb: {Blurb.ColourCommand()}");
        sb.AppendLine($"Can Invoke Prog: {CanInvokePowerProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
		sb.AppendLine($"Can See Prog: {CanSeePowerProg?.MXPClickableFunctionName() ?? (_visibilityReference is null ? "None" : "Missing".ColourError())}");
		sb.AppendLine($"Usable in No-Magic Rooms: {(AllowInNoMagicRooms ?? IsPsionic).ToColouredString()}{(AllowInNoMagicRooms.HasValue ? "" : " (default)")}");
        sb.AppendLine($"Why Can't Invoke Prog: {WhyCantInvokePowerProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
		sb.AppendLine($"Bodily activation cost: {BodilyCost?.ToString() ?? "None"}");
		sb.AppendLine($"Stun upkeep: {StunUpkeep?.ToString() ?? "None"}");
        ShowSubtype(actor, sb);
        sb.AppendLine();
        sb.AppendLine("Costs:");
        sb.AppendLine();
        foreach (KeyValuePair<string, List<(IMagicResource Resource, double Cost)>> item in InvocationCosts)
        {
            sb.AppendLine($"\t{item.Key.ColourCommand()}: {item.Value.Select(x => $"{x.Cost.ToString("N2", actor)} {x.Resource.ShortName}".ColourValue()).ListToString()}");
        }
        sb.AppendLine();
        sb.AppendLine("Help Text:");
        sb.AppendLine();
        sb.AppendLine(_showHelpText.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t"));
        return sb.ToString();
    }

    public override void Save()
    {
        MagicPower dbitem = FMDB.Context.MagicPowers.Find(Id);
        dbitem.Name = Name;
        dbitem.MagicSchoolId = School.Id;
        dbitem.ShowHelp = _showHelpText;
        dbitem.Blurb = Blurb;
        dbitem.Definition = SaveDefinition().ToString();
        Changed = false;
    }

    protected void AddBaseDefinition(XElement root)
    {
		SaveBodilyCosts(root);
		SavePowerAccess(root);
        if (!string.IsNullOrEmpty(_seededIdentity)) root.Add(new XElement("SeededIdentity", _seededIdentity));
        root.Add(new XElement("IsPsionic", IsPsionic));
		root.Add(new XElement("PowerTags", _powerTags.Order(StringComparer.Ordinal).Select(x => new XElement("Tag", x))));
        root.Add(new XElement("PsionicTrace",
            new XElement("Enabled", CreatesPsionicTrace),
            new XElement("DurationSeconds", PsionicTraceDuration.TotalSeconds),
            new XElement("ReadDifficulty", (int)PsionicTraceReadDifficulty),
            new XElement("Description", new XCData(PsionicTraceDescription ?? string.Empty))
        ));
        root.Add(new XElement("CanInvokePowerProg", CanInvokePowerProg.Id));
        root.Add(new XElement("WhyCantInvokePowerProg", WhyCantInvokePowerProg.Id));
        root.Add(new XElement("InvocationCosts",
            new XElement("Verbs",
                from verb in InvocationCosts
                select new XElement("Verb",
                    new XAttribute("verb", verb.Key),
                    from cost in verb.Value
                    select new XElement("Cost",
                        new XAttribute("resource", cost.Resource.Id),
                        cost.Cost
                    )
                )
            )
        ));
    }

    protected abstract XElement SaveDefinition();

    #endregion
}
