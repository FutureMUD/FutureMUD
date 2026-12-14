using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Models;
using MudSharp.RPG.Law;

namespace MudSharp.NPC.AI;
#nullable enable
public class LawyerAI : PathingAIBase
{
    public static void RegisterLoader()
    {
        RegisterAIType("Lawyer", (ai, gameworld) => new LawyerAI(ai, gameworld));
        RegisterAIBuilderInformation("lawyer", (game, name) => new LawyerAI(game, name), new LawyerAI().HelpText);
    }

    protected LawyerAI(ArtificialIntelligence ai, IFuturemud gameworld) : base(ai, gameworld)
    {
        XElement root = XElement.Parse(ai.Definition);
        OpenDoors = bool.Parse(root.Element("OpenDoors")!.Value);
        UseKeys = bool.Parse(root.Element("UseKeys")!.Value);
        SmashLockedDoors = bool.Parse(root.Element("SmashLockedDoors")!.Value);
        MoveEvenIfObstructionInWay = bool.Parse(root.Element("MoveEvenIfObstructionInWay")!.Value);
        UseDoorguards = bool.Parse(root.Element("UseDoorguards")!.Value);
        CanBeEngagedAsCourtAppointedLawyer = bool.Parse(root.Element("CanBeEngagedAsCourtAppointedLawyer")!.Value);
        CanBeHiredProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("CanBeHiredProg")!.Value))!;
        FeeProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("FeeProg")!.Value))!;
        HomeBaseProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("HomeBaseProg")!.Value));
        BankAccountProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("BankAccountProg")!.Value));
    }

    private LawyerAI()
    {
    }

    private LawyerAI(IFuturemud gameworld, string name) : base(gameworld, name, "Lawyer")
    {
        CanBeEngagedAsCourtAppointedLawyer = true;
        CanBeHiredProg = Gameworld.AlwaysTrueProg;
        FeeProg = Gameworld.AlwaysOneProg;
        OpenDoors = true;
        UseKeys = true;
        SmashLockedDoors = false;
        MoveEvenIfObstructionInWay = true;
        UseDoorguards = true;
        DatabaseInitialise();
    }

    /// <inheritdoc />
    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("OpenDoors", OpenDoors),
            new XElement("UseKeys", UseKeys),
            new XElement("SmashLockedDoors", SmashLockedDoors),
            new XElement("CloseDoorsBehind", CloseDoorsBehind),
            new XElement("UseDoorguards", UseDoorguards),
            new XElement("MoveEvenIfObstructionInWay", MoveEvenIfObstructionInWay),
            new XElement("CanBeEngagedAsCourtAppointedLawyer", CanBeEngagedAsCourtAppointedLawyer),
            new XElement("CanBeHiredProg", CanBeHiredProg.Id),
            new XElement("HomeBaseProg", HomeBaseProg?.Id ?? 0),
            new XElement("BankAccountProg", BankAccountProg?.Id ?? 0),
            new XElement("FeeProg", FeeProg.Id)
        ).ToString();
    }

    public bool CanBeEngagedAsCourtAppointedLawyer { get; private set; }
    public IFutureProg FeeProg { get; private set; } = null!;
    public IFutureProg CanBeHiredProg { get; private set; } = null!;
    public IFutureProg? HomeBaseProg { get; private set; }
    public IFutureProg? BankAccountProg { get; private set; }

    protected override bool WouldMove(ICharacter ch)
    {
        return !IsAssignedToPatrol(ch);
    }

    protected override bool IsPathingEnabled(ICharacter character)
    {
        return !IsAssignedToPatrol(character);
    }

    private static bool IsAssignedToPatrol(ICharacter character)
    {
        return character.CombinedEffectsOfType<PatrolMemberEffect>().Any(x => x.Patrol is not null);
    }

    public bool AvailableForPrivateHire(ICharacter lawyer, ILegalAuthority authority, ICharacter defendant)
    {
        return IsAvailable(lawyer, authority) && AcceptsPrivateClient(defendant, lawyer);
    }

    public bool AvailableForCourtAppointment(ICharacter lawyer, ILegalAuthority authority)
    {
        return CanBeEngagedAsCourtAppointedLawyer && IsAvailable(lawyer, authority);
    }

    internal bool AcceptsPrivateClient(ICharacter defendant, ICharacter lawyer)
    {
        return CanBeHiredProg?.ExecuteBool(defendant, lawyer) == true;
    }

    private bool IsAvailable(ICharacter ch, ILegalAuthority authority)
    {
        if (authority.CourtLocation is null || ch.AffectedBy<Lawyering>())
        {
            return false;
        }

        if (ch.Location == authority.CourtLocation)
        {
            return true;
        }

        if (!ch.PathBetween(authority.CourtLocation, 50, GetSuitabilityFunction(ch)).Any() &&
            ch.Location.RouteDefinition is null &&
            authority.CourtLocation.RouteDefinition is null)
        {
            return false;
        }

        if ((ch.Location.RouteDefinition is not null || authority.CourtLocation.RouteDefinition is not null) &&
            !TryFindSpatialPath(
                ch,
                authority.CourtLocation,
                50.0,
                GetSuitabilityFunction(ch),
                out _))
        {
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    protected override (IRoom? Target, IEnumerable<IRoomExit>) GetPath(ICharacter ch)
    {
        Lawyering? lawyering = ch.EffectsOfType<Lawyering>().FirstOrDefault();
        if (lawyering is null)
        {
            IRoom? home = HomeBaseProg?.Execute(ch) as IRoom;
            if (home is null)
            {
                return (null, []);
            }

            List<IRoomExit> path = ch.PathBetween(home, 50, GetSuitabilityFunction(ch)).ToList();
            return path.Count == 0 ? (null, []) : (home, path);
        }

        if (lawyering.LegalAuthority.CourtLocation is null)
        {
            return (null, []);
        }

        ICharacter? defendant = TrialDefendant(lawyering);
        if (defendant is not null)
        {
            List<IRoomExit> path = ch.PathBetween(defendant.Location, 50, GetSuitabilityFunction(ch)).ToList();
            return path.Count == 0 ? (null, []) : (defendant.Location, path);
        }

        return (null, []);
    }

    protected override (IRoom? Target, ISpatialPath? Path) GetSpatialPath(ICharacter ch)
    {
        Lawyering? lawyering = ch.EffectsOfType<Lawyering>().FirstOrDefault();
        if (lawyering is null)
        {
            IRoom? home = HomeBaseProg?.Execute(ch) as IRoom;
            return home is not null &&
                   TryFindSpatialPath(ch, home, 50.0, GetSuitabilityFunction(ch), out ISpatialPath? homePath)
                ? (home, homePath)
                : (null, null);
        }

        ICharacter? defendant = TrialDefendant(lawyering);
        if (defendant is null)
        {
            return (null, null);
        }

        SpatialLocation destination = RouteSpatialService.Instance.GetEffectiveLocation(defendant);
        return TryFindSpatialPath(
            ch,
            destination,
            50.0,
            GetSuitabilityFunction(ch),
            out ISpatialPath? path)
            ? (destination.Room, path)
            : (null, null);
    }

    private static ICharacter? TrialDefendant(Lawyering lawyering)
    {
        if (lawyering.EngagedByCharacter is not null)
        {
            return lawyering.EngagedByCharacter.AffectedBy<OnTrial>(lawyering.LegalAuthority)
                ? lawyering.EngagedByCharacter
                : null;
        }

        return lawyering.LegalAuthority.CourtLocation?.Characters.FirstOrDefault(x =>
            x.AffectedBy<OnTrial>(lawyering.LegalAuthority));
    }

    /// <inheritdoc />
    protected override bool FiveSecondTick(ICharacter ch)
    {
        if (base.FiveSecondTick(ch))
        {
            return true;
        }

        Lawyering? lawyering = ch.EffectsOfType<Lawyering>().FirstOrDefault();
        if (lawyering?.LegalAuthority.CourtLocation is null)
        {
            return false;
        }

        OnTrial? trial = lawyering.EngagedByCharacter is null
            ? ch.Location
                .CharactersInImmediateVicinity(ch)
                .SelectMany(x => x.EffectsOfType<OnTrial>())
                .FirstOrDefault()
            : lawyering.EngagedByCharacter
                .EffectsOfType<OnTrial>(x => x.LegalAuthority == lawyering.LegalAuthority)
                .FirstOrDefault();
        if (trial is null)
        {
            return false;
        }

        if (ch.Location != lawyering.LegalAuthority.CourtLocation)
        {
            return false;
        }

        if (!ch.ColocatedWith(trial.CharacterOwner))
        {
            return false;
        }

        if (trial.Phase.In(TrialPhase.Case, TrialPhase.ClosingArguments) &&
            NpcEmbodiedTools.AdvocateController(ch, trial) is null && Dice.Roll(1, 3) == 1)
        {
            if (trial.PresidingInstance == 0)
                trial.HandleArgueCommand(ch, true);
            else if (trial.Defender == ch || trial.Prosecutor == ch)
                trial.HandleArgueCommand(ch, trial.Defender == ch);
        }
        return true;
    }

    #region Building Commands
    public override string Show(ICharacter actor)
    {
        StringBuilder sb = new(base.Show(actor));
        sb.AppendLine($"Can Be Court Appointed: {CanBeEngagedAsCourtAppointedLawyer.ToColouredString()}");
        sb.AppendLine($"Fee Prog: {FeeProg.MXPClickableFunctionName()}");
        sb.AppendLine($"Can Be Hired Prog: {CanBeHiredProg.MXPClickableFunctionName()}");
        sb.AppendLine($"Home Base Prog: {HomeBaseProg?.MXPClickableFunctionName() ?? "None"}");
        sb.AppendLine($"Bank Account Prog: {BankAccountProg?.MXPClickableFunctionName() ?? "None"}");
        return sb.ToString();
    }

    /// <inheritdoc />
    protected override string TypeHelpText => $@"{base.TypeHelpText}
	#3court#0 - toggles being able to be hired as a court appointed lawyer
	#3fee <prog>#0 - sets the prog for determining the fee for hiring
	#3hire <prog>#0 - sets the prog for determine whether a person can hire
	#3home <prog>#0 - sets the prog for the home base when not on duty
	#3bank <prog>#0 - sets the prog for specifying a bank account where the fee goes";

    /// <inheritdoc />
    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "court":
            case "courtappointed":
                return BuildingCommandCourtAppointed(actor, command);
            case "fee":
            case "feeprog":
                return BuildingCommandFee(actor, command);
            case "hire":
            case "hireprog":
            case "hired":
            case "hiredprog":
            case "canhire":
            case "canhireprog":
                return BuildingCommandCanHireProg(actor, command);
            case "home":
            case "homebase":
            case "homeprog":
            case "homebaseprog":
            case "baseprog":
            case "base":
                return BuildingCommandHomeBaseProg(actor, command);
            case "bankaccount":
            case "bankaccountprog":
            case "bank":
            case "bankprog":
                return BuildingCommandBankAccountProg(actor, command);
        }
        return base.BuildingCommand(actor, command.GetUndo());
    }

    private bool BuildingCommandBankAccountProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog do you want to use to specify a bank account for this lawyer's fee?");
            return false;
        }

        IFutureProg? prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.BankAccount, [ProgVariableTypes.Character]).LookupProg();
        if (prog is null)
        {
            return false;
        }

        BankAccountProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This AI will now use the prog {prog.MXPClickableFunctionName()} to determine its bank account.");
        return true;
    }

    private bool BuildingCommandCourtAppointed(ICharacter actor, StringStack command)
    {
        CanBeEngagedAsCourtAppointedLawyer = !CanBeEngagedAsCourtAppointedLawyer;
        Changed = true;
        actor.OutputHandler.Send($"This AI can {CanBeEngagedAsCourtAppointedLawyer.NowNoLonger()} be appointed as a court appointed lawyer.");
        return true;
    }

    private bool BuildingCommandHomeBaseProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog do you want to use to specify where this AI returns when it isn't practicing law?");
            return false;
        }

        IFutureProg? prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Location, [ProgVariableTypes.Character]).LookupProg();
        if (prog is null)
        {
            return false;
        }

        HomeBaseProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This AI will now use the prog {prog.MXPClickableFunctionName()} to determine its home base.");
        return true;
    }

    private bool BuildingCommandCanHireProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog do you want to use to determine whether this AI accepts a private client (defendant, optionally lawyer)?");
            return false;
        }

        IFutureProg? prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Boolean,
            [
                [ProgVariableTypes.Character],
                [ProgVariableTypes.Character, ProgVariableTypes.Character]
            ]
            ).LookupProg();
        if (prog is null)
        {
            return false;
        }

        CanBeHiredProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This AI will now use the prog {prog.MXPClickableFunctionName()} to determine whether it will accept a private client.");
        return true;
    }

    private bool BuildingCommandFee(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog do you want to use to determine the fee for hiring this AI?");
            return false;
        }

        IFutureProg? prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Number,
            [
                [ProgVariableTypes.Character],
                [ProgVariableTypes.Character, ProgVariableTypes.Character]
            ]
        ).LookupProg();
        if (prog is null)
        {
            return false;
        }

        FeeProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"This AI will now use the prog {prog.MXPClickableFunctionName()} to determine the fee for hiring it.");
        return true;
    }
    #endregion
}
