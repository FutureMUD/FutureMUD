using Humanizer;
using MimeKit.Cryptography;
using MudSharp.Accounts;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Payment;
using MudSharp.Economy.Property;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using TimeSpanParserUtil;
using static Mysqlx.Notice.Warning.Types;

namespace MudSharp.Commands.Modules;

internal class CrimeModule : Module<ICharacter>
{
    private CrimeModule() : base("Crime")
    {
        IsNecessary = true;
    }

    public static CrimeModule Instance { get; } = new();

	[PlayerCommand("WitnessMemory", "witnessmemory")]
	[CommandPermission(PermissionLevel.Admin)]
	[HelpInfo("witnessmemory", @"Inspect historical witnessing, current recall, pending reports and restoration provenance. Restoring recall does not remove delivered evidence.

	#3witnessmemory <crime id>#0
	#3witnessmemory <crime id> restore <witness number>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void WitnessMemory(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		var crime = long.TryParse(ss.PopSpeech(), out var id)
			? actor.Gameworld.LegalAuthorities.SelectMany(x => x.KnownCrimes.Concat(x.UnknownCrimes).Concat(x.StaleCrimes).Concat(x.ResolvedCrimes)).OfType<Crime>().FirstOrDefault(x => x.Id == id)
			: null;
		if (crime is null) { actor.Send("There is no such incident."); return; }
		if (!ss.IsFinished)
		{
			if (ss.PopForSwitch() != "restore" || !int.TryParse(ss.PopSpeech(), out var index) || index < 1 || index > crime.WitnessMemories.Count)
			{ actor.Send("Specify restore and a witness number from the inspection."); return; }
			crime.RestoreWitness(crime.WitnessMemories[index - 1], actor);
		}
		var sb = new StringBuilder();
		foreach (var (memory, index) in crime.WitnessMemories.Select((x, i) => (x, i + 1)))
		{
			sb.AppendLine($"{index.ToString("N0", actor)}: {memory.Kind.DescribeEnum()} {memory.SourceId.ToString("N0", actor)}; scene {memory.LocationId}; recall {memory.CanRecall(RuntimeClock.UtcNow).ToColouredString()}; permanent {memory.PermanentlyForgotten.ToColouredString()}; suppressed until {memory.SuppressedUntilUtc}; report due {memory.ReportDueUtc}; delivered {memory.ReportDelivered.ToColouredString()}.");
			foreach (var entry in memory.Audit) sb.AppendLine($"\t{entry}");
		}
		actor.Send(sb.Length == 0 ? "No recorded witness sources." : sb.ToString());
	}

    private static bool EnforcerCommandAppearFunc(object och, string cmd)
    {
        if (och is not ICharacter ch)
        {
            return false;
        }

        if (ch.IsAdministrator() ||
            ch.Gameworld.LegalAuthorities.Any(x => x.GetEnforcementAuthority(ch) is not null))
        {
            return true;
        }

        return false;
    }

    [PlayerCommand("Crimes", "crimes")]
    [RequiredCharacterState(CharacterState.UnconsciousOrBetter)]
    [HelpInfo("crimes", @"The #3crimes#0 command is used to view the crimes that you have committed or the crimes that you know someone else has committed. Enforcers can see all reported crimes of an individual even if they didn't witness them.

In some jurisdictions you may not necessarily know that you have committed a crime but you otherwise generally know about all of your own crimes, even if the authorities don't.

The syntax is as follows:

	#3crimes#0 - view all of your own crimes
	#3crimes <target>#0 - view the crimes you know about of a target", AutoHelp.HelpArg)]
    protected static void Crimes(ICharacter actor, string input)
    {
        StringBuilder sb = new();
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            List<(ILegalAuthority Authority, List<ICrime> Known, List<ICrime> Unknown, List<ICrime> Resolved)> legalAuthorities = actor.Gameworld.LegalAuthorities
                                        .Where(x => x.PlayersKnowTheirCrimes)
                                        .Select(x => (Authority: x,
                                            Known: x.KnownCrimesForIndividual(actor).ToList(),
                                            Unknown: x.UnknownCrimesForIndividual(actor).ToList(),
                                            Resolved: x.ResolvedCrimesForIndividual(actor).ToList()))
                                        .Where(x => x.Known.Count > 0 || x.Unknown.Count > 0 || x.Resolved.Count > 0)
                                        .ToList();
            if (!legalAuthorities.Any())
            {
                actor.OutputHandler.Send(
                    "You are a law-abiding citizen and haven't committed any crimes that you know about.");
                return;
            }

            foreach ((ILegalAuthority authority, List<ICrime> known, List<ICrime> unknown, List<ICrime> resolved) in legalAuthorities)
            {
                sb.AppendLine(
                    $"You have committed the following crimes in the {authority.Name.ColourName()} jurisdiction:");
                sb.AppendLine();
                List<ICrime> combined = known
                               .Concat(unknown)
                               .Concat(resolved)
                               .OrderBy(x => x.HasBeenFinalised)
                               .ThenBy(x => x.RealTimeOfCrime).ToList();
                sb.AppendLine(StringUtilities.GetTextTable(
                    from crime in combined
                    select new List<string>
                    {
                        crime.Id.ToStringN0(actor),
                        crime.Name,
                        crime.Victim?.HowSeen(actor) ?? "",
                        crime.TimeOfCrime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short),
                        crime.CrimeLocation?.GetOverlayFor(actor).RoomName ?? "",
                        crime.HasBeenEnforced.ToColouredString(),
                        crime.HasBeenFinalised ? (crime.HasBeenConvicted ? "Convicted" : "Acquitted") : ""
                    },
                    new List<string>
                    {
                        "Id",
                        "Crime",
                        "Victim",
                        "Time",
                        "Location",
                        "Enforced?",
                        "Outcome"
                    },
                    actor,
                    Telnet.Red
                ));
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            if (actor.IsAdministrator() && long.TryParse(ss.Last, out long id))
            {
                target = actor.Gameworld.TryGetCharacter(id, true);
                if (target == null)
                {
                    actor.OutputHandler.Send(
                        $"There is no such character with an ID of {id.ToString("N0", actor).ColourValue()}.");
                    return;
                }
            }
            else
            {
                actor.OutputHandler.Send("You don't see anyone here like that.");
                return;
            }
        }

        if (target.IdentityIsObscuredTo(actor))
        {
            actor.OutputHandler.Send(
                $"You aren't sure who {target.HowSeen(actor)} is, so you can't see their crimes.");
            return;
        }

        List<ILegalAuthority> jurisdictions = actor.Gameworld.LegalAuthorities
                                 .Where(x => x.GetEnforcementAuthority(actor) is not null || actor.IsAdministrator())
                                 .ToList();
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);

        List<(ILegalAuthority Authority, List<ICrime> Known, List<ICrime> Unknown, List<ICrime> Resolved)> crimes = actor.Gameworld.LegalAuthorities
                          .Select(x => (
                              Authority: x,
                              Known:
                              x.KnownCrimesForIndividual(target)
                               .Where(y => jurisdictions.Contains(x) || y.CanWitnessRecall(actorIdentityId))
                               .ToList(),
                              Unknown:
                              x.UnknownCrimesForIndividual(target)
                               .Where(y => jurisdictions.Contains(x) || y.CanWitnessRecall(actorIdentityId))
                               .ToList(),
                              Resolved:
                              x.ResolvedCrimesForIndividual(target)
                               .Where(y => jurisdictions.Contains(x) || y.CanWitnessRecall(actorIdentityId))
                               .ToList()
                          ))
                          .Where(x => x.Known.Count > 0 || x.Unknown.Count > 0 || x.Resolved.Count > 0)
                          .ToList();

        foreach ((ILegalAuthority authority, List<ICrime> known, List<ICrime> unknown, List<ICrime> resolved) in crimes)
        {
            if (!known.Any() && !actor.IsAdministrator())
            {
                continue;
            }

            sb.AppendLine($"The crimes of {target.HowSeen(actor)} in the {authority.Name.ColourName()} jurisdiction:");
            sb.AppendLine();
            List<ICrime> combined = new(known);

            if (actor.IsAdministrator())
            {
                combined.AddRange(resolved);
                combined.AddRange(unknown);
            }
            combined = combined.OrderBy(x => x.HasBeenFinalised)
                                 .ThenBy(x => x.RealTimeOfCrime)
                                 .ToList();

            sb.AppendLine(StringUtilities.GetTextTable(
                from crime in actor.IsAdministrator() ? combined : known
                select new List<string>
                {
                    crime.Id.ToStringN0(actor),
                    crime.Name,
                    crime.Victim?.HowSeen(actor) ?? "",
                    crime.TimeOfCrime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short),
                    crime.CrimeLocation?.GetOverlayFor(actor).RoomName ?? "",
                    crime.HasBeenEnforced.ToColouredString(),
                    crime.HasBeenFinalised ? (crime.HasBeenConvicted ? "Convicted" : "Acquitted") : "",
                    crime.IsKnownCrime.ToColouredString()
                },
                new List<string>
                {
                    "Id",
                    "Crime",
                    "Victim",
                    "Time",
                    "Location",
                    "Enforced?",
                    "Outcome",
                    "Known"
                },
                actor,
                Telnet.Red
            ));

        }

        if (sb.Length == 0)
        {
            actor.OutputHandler.Send($"You don't know about any crimes that {target.HowSeen(actor)} has committed.");
            return;
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Rapsheet", "rapsheet")]
    [RequiredCharacterState(CharacterState.Able)]
    [MustBeAnEnforcer]
    [HelpInfo("rapsheet", @"The #3rapsheet#0 command is a command that enforcers and admins can use to view the criminal history of a target they can see.

The syntax for this command is as follows:

	#3rapsheet <target>#0 - view the rapsheet of a target
	#3rapsheet <character id>#0 - view the rapsheet of a target by id (admin only)", AutoHelp.HelpArgOrNoArg)]
    protected static void Rapsheet(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Whose rap sheet do you want to see?");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            if (actor.IsAdministrator() && long.TryParse(ss.Last, out long id))
            {
                target = actor.Gameworld.TryGetCharacter(id, true);
                if (target == null)
                {
                    actor.OutputHandler.Send(
                        $"There is no such character with an ID of {id.ToString("N0", actor).ColourValue()}.");
                    return;
                }
            }
            else
            {
                actor.OutputHandler.Send("You don't see anyone here like that.");
                return;
            }
        }

        if (target.IdentityIsObscuredTo(actor))
        {
            actor.OutputHandler.Send(
                $"You aren't sure who {target.HowSeen(actor)} is, so you can't lookup their rap sheet.");
            return;
        }

        List<ILegalAuthority> jurisdictions = actor.Gameworld.LegalAuthorities
                                 .Where(x => x.GetEnforcementAuthority(actor) is not null || actor.IsAdministrator())
                                 .ToList();
        if (!jurisdictions.Any())
        {
            actor.OutputHandler.Send("You are not an enforcer in any jurisdictions.");
            return;
        }

        StringBuilder sb = new();
        List<(ILegalAuthority Authority, List<ICrime> Known, List<ICrime> Resolved)> crimes = jurisdictions
                     .Select(x => (Authority: x, Known: x.KnownCrimesForIndividual(target).ToList(),
                         Resolved: x.ResolvedCrimesForIndividual(target).ToList()))
                     .Where(x => x.Known.Count > 0 || x.Resolved.Count > 0)
                     .ToList();

        foreach ((ILegalAuthority authority, List<ICrime> known, List<ICrime> resolved) in crimes)
        {
            if (!known.Any() && !resolved.Any() && !actor.IsAdministrator())
            {
                continue;
            }

            sb.AppendLine($"The crimes of {target.HowSeen(actor)} in the {authority.Name.ColourName()} jurisdiction:");
            sb.AppendLine();
            List<ICrime> combined = known.Concat(resolved).OrderBy(x => x.RealTimeOfCrime).ToList();
            sb.AppendLine(StringUtilities.GetTextTable(
                from crime in combined
                select new List<string>
                {
                    crime.Id.ToStringN0(actor),
                    crime.Name,
                    crime.Victim?.HowSeen(actor) ?? "",
                    crime.TimeOfCrime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short),
                    crime.CrimeLocation?.GetOverlayFor(actor).RoomName ?? "",
                    crime.HasBeenEnforced.ToColouredString(),
                    crime.HasBeenFinalised ? (crime.HasBeenConvicted ? "Convicted" : "Acquitted") : "",
                    crime.HasBeenFinalised ? crime.DescribePunishment(actor) : "",
                },
                new List<string>
                {
                    "Id",
                    "Crime",
                    "Victim",
                    "Time",
                    "Location",
                    "Enforced?",
                    "Outcome",
                    "Known"
                },
                actor,
                Telnet.Red
            ));
        }

        if (sb.Length == 0)
        {
            actor.OutputHandler.Send($"You don't know about any crimes that {target.HowSeen(actor)} has committed.");
            return;
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Report", "report")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("report", @"The #3report#0 command is used to report a crime that you are aware of. You are aware of your own crimes as well as any that you personally witnessed another character commit.

 The syntax is as follows:
  
 	#3report#0 - see a list of crimes you know about that you could report
 	#3report <id>#0 - report a crime that you know about to an enforcer
	#3report gaming#0 - recall recent games where you saw someone take stakes
	#3report gaming <number>#0 - give an account to a local officer in person
	#3report gaming statements [number]#0 - local officers can review delivered accounts and licence history
	#3report gaming fraud [number]#0 - recall or report a completed act of gaming fraud
	#3report gaming fraud statements [number]#0 - local officers can review delivered fraud accounts
 	#3report body <corpse>#0 - report a corpse for morgue collection", AutoHelp.HelpArg)]
    protected static void Report(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.PeekSpeech().EqualTo("gaming"))
        {
            ss.PopSpeech();
            if (ss.PeekSpeech().EqualTo("fraud"))
            {
                ss.PopSpeech();
                actor.OutputHandler.Send(GamingFraud.Report(actor, ss));
                return;
            }

            actor.OutputHandler.Send(GamingStatements.Report(actor, ss));
            return;
        }

        if (ss.PeekSpeech().EqualTo("body") || ss.PeekSpeech().EqualTo("corpse"))
        {
            ss.PopSpeech();
            ReportBody(actor, ss);
            return;
        }

        List<ICrime> accusableCrimes = actor.Gameworld.Crimes
                                   .Where(x => !x.IsKnownCrime && x.CanWitnessRecall(CharacterInstanceIdentityComparer.IdentityId(actor)))
                                   .OrderByDescending(x => x.RealTimeOfCrime)
                                   .ToList();

        if (ss.IsFinished)
        {
            if (!accusableCrimes.Any())
            {
                actor.OutputHandler.Send("You aren't a witness to any unreported crimes.");
                return;
            }

            StringBuilder sb = new();
            actor.OutputHandler.Send("You are a witness to the following unreported crimes:");
            foreach (ICrime accusable in accusableCrimes)
            {
                sb.AppendLine(
                    $"\t[#{accusable.Id.ToString("N0", actor)}] {accusable.CriminalShortDescription ?? "An unknown party".ColourCharacter()} {accusable.DescribeCrime(actor)}");
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        if (!long.TryParse(ss.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                "You must enter a valid ID number of a crime that you are a witness to. See REPORT with no argument for a list of crimes that you can report.");
            return;
        }

        ICrime crime = accusableCrimes.FirstOrDefault(x => x.Id == value);
        if (crime == null)
        {
            actor.OutputHandler.Send(
                "You are not witness to any crime with that ID number. See REPORT with no argument for a list of crimes that you can report.");
            return;
        }

        if (DocumentaryRegistry.Manages(crime.Law))
        {
            actor.OutputHandler.Send("Report this account at the complaints desk. See HELP CASEFILE.");
            return;
        }
        ILegalAuthority authority = crime.LegalAuthority;
        if (actor.Location != authority.PrisonLocation &&
            actor.Location.CharactersInImmediateVicinity(actor)
                 .All(x => !x.AffectedBy<EnforcerEffect>(authority)) &&
            authority.GetEnforcementAuthority(actor) == null)
        {
            actor.OutputHandler.Send(
                $"You must either be an enforcer for that zone, be in the presence of an enforcer, or be at the prison location to report a crime.");
            return;
        }

        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
            $"@ report|reports a {crime.Law.CrimeType.DescribeEnum().Colour(Telnet.BoldMagenta)} crime to the authorities.",
            actor)));
        authority.ReportCrime(crime, actor,
            actor.Dubs.Any(x => x.TargetType == "Character" && x.TargetId == crime.CriminalId), 1.0);
    }

    private static void ReportBody(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which corpse do you want to report?");
            return;
        }

        IGameItem corpseItem = actor.TargetItem(ss.SafeRemainingArgument);
        if (LegalAuthority.ReportCorpseToLocalAuthority(actor.Gameworld, corpseItem, actor, out string errorMessage) == null)
        {
            actor.OutputHandler.Send(errorMessage);
            return;
        }

		if (MortuaryService.ForRoom(actor.Location) is { } office)
		{
			var officeRoom = actor.Gameworld.EconomicZones.Get(office.ZoneId)?.MorgueOfficeRoom;
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ send|sends word to the bearers.", actor)));
			actor.Send($"The desk at {officeRoom?.Name.ColourName()} has the report. Volunteers have " +
			           $"{TimeSpan.FromSeconds(office.VolunteerSeconds).Describe(actor)} to bring the body in with " +
			           $"{"morgue admit corpse".ColourCommand()} before the bearers set out.");
			return;
		}

        actor.OutputHandler.Handle(new EmoteOutput(
            new Emote("@ report|reports a corpse to the authorities.", actor)));
    }

    [PlayerCommand("Accuse", "accuse")]
    [MustBeAnEnforcer]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("accuse", @"Enforcers can lay a charge against someone. The law must apply to the accused and any evidence you supply. The charge is immediately known to the authority.

	#3accuse [<jurisdiction>] <target>#0 - list charges that apply without evidence
	#3accuse [<jurisdiction>] <target> list item <item>#0 - list charges that apply with evidence
	#3accuse [<jurisdiction>] <target> <law> [victim <person>] [item <item>] [reason <statement>]#0
	#3accuse [<jurisdiction>] <keeper> <law> gaming <statement number> [reason <corroboration>]#0
	#3accuse [<jurisdiction>] <player> <fraud law> fraud <statement number> victim <person> [reason <corroboration>]#0
	#3accuse [<jurisdiction>] <keeper> <law> unmanaged reason <account>#0 - only for play outside managed games

Use REPORT GAMING STATEMENTS to review a witnessed wager. Use REPORT GAMING FRAUD STATEMENTS for completed acts of deception. Specify another funded player as victim for fraud. Explain how you identified the accused if the witness only saw a stranger.

Use a law ID, its full name or a unique prefix. Quote names with spaces. Specify the jurisdiction when you serve more than one here. Identify an item you can target and put any statement last. The court retains a record of the item and statement.", AutoHelp.HelpArg)]
    protected static void Accuse(ICharacter actor, string input)
    {
        List<ILegalAuthority> legals = actor.Gameworld.LegalAuthorities
                          .Where(x =>
                              x.EnforcementZones.Contains(actor.Location.Zone) &&
                              (actor.IsAdministrator() || x.GetEnforcementAuthority(actor) is not null)
                          )
                          .ToList();
        StringStack ss = new(input.RemoveFirstWord());

        if (legals.Count == 0)
        {
            actor.OutputHandler.Send("You are not in any enforcement zone for a legal authority.");
            return;
        }

        ILegalAuthority legal;
        if (legals.Count > 1)
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"You are currently in multiple enforcement zones. You must specify which one you want to accuse someone in.\nYour options are {legals.Select(x => x.Name.ColourValue()).Humanize()}.");
                return;
            }

            legal = legals.GetByNameOrAbbreviation(ss.PopSpeech());
            if (legal == null)
            {
                actor.OutputHandler.Send(
                    $"You are not an enforcer in any such zone as {ss.Last.ColourCommand()}.\nYour options are {legals.Select(x => x.Name.ColourValue()).Humanize()}.");
                return;
            }
        }
        else
        {
            legal = legals.First();
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Who do you want to accuse of a crime?");
            return;
        }

        ICharacter who = actor.TargetActor(ss.PopSpeech());
        if (who == null)
        {
            if (actor.IsAdministrator() && long.TryParse(ss.Last, out long id))
            {
                who = actor.Gameworld.TryGetCharacter(id, true);
                if (who == null)
                {
                    actor.OutputHandler.Send(
                        $"There is no such character with an ID of {id.ToString("N0", actor).ColourValue()}.");
                    return;
                }
            }
            else
            {
                actor.OutputHandler.Send("You don't see anyone here like that.");
                return;
            }
        }

        var lawName = ss.IsFinished ? "" : ss.PopSpeech();
        var list = string.IsNullOrEmpty(lawName) || lawName.EqualTo("list");
        var law = list ? null : ResolveAccusationLaw(legal.Laws, lawName);
        if (!list && law is null)
        {
            actor.OutputHandler.Send($"No single law matches {lawName.ColourCommand()} in {legal.Name.ColourName()}. Specify its ID or full name.");
            return;
        }

        ICharacter victim = null;
        IGameItem item = null;
        string reason = null;
        long? statement = null;
        var unmanaged = false;
        var fraud = false;
        while (!ss.IsFinished)
        {
            switch (ss.PopForSwitch())
            {
                case "fraud" when !list && statement is null && !unmanaged:
                    if (!long.TryParse(ss.PopSpeech(), out var fraudAccount) || fraudAccount <= 0)
                    {
                        actor.OutputHandler.Send("Which delivered gaming fraud statement supports this charge?");
                        return;
                    }

                    statement = fraudAccount;
                    fraud = true;
                    break;
                case "gaming" when !list && statement is null && !unmanaged:
                    if (!long.TryParse(ss.PopSpeech(), out var account) || account <= 0)
                    {
                        actor.OutputHandler.Send("Which delivered gaming statement supports this charge?");
                        return;
                    }

                    statement = account;
                    break;
                case "unmanaged" when !list && statement is null && !unmanaged:
                    unmanaged = true;
                    break;
                case "item" when item is null:
                    if (ss.IsFinished || (item = actor.TargetItem(ss.PopSpeech())) is null)
                    {
                        actor.OutputHandler.Send("Which accessible item is your evidence?");
                        return;
                    }

                    break;
                case "victim" when victim is null:
                    if (ss.IsFinished || (victim = actor.TargetActor(ss.PopSpeech())) is null)
                    {
                        actor.OutputHandler.Send("Which person here was the victim?");
                        return;
                    }

                    break;
                case "reason" when !list:
                    reason = ss.SafeRemainingArgument;
                    if (string.IsNullOrWhiteSpace(reason) || reason.Length > 500 || reason.Any(char.IsControl))
                    {
                        actor.OutputHandler.Send("Supply an explanation of up to 500 characters.");
                        return;
                    }

                    ss.PopAll();
                    break;
                default:
                    actor.OutputHandler.Send("Use item <item>, victim <person> and optionally reason <statement> last.".ColourCommand());
                    return;
            }
        }

        var role = legal.GetEnforcementAuthority(actor);
        var admin = actor.IsAdministrator();
        if (list)
        {
            var possible = legal.Laws.ToList()
                .Where(x => !DocumentaryRegistry.Manages(x) && CanLayCharge(x, role, admin, actor, who, victim, item))
                .Select(x => $"#{x.Id.ToString("F0", actor)} {x.Name}")
                .ToList();
            actor.OutputHandler.Send(possible.Count == 0
                ? $"No charges are available against {who.HowSeen(actor)} with that evidence."
                : $"Available charges against {who.HowSeen(actor)} with that evidence: {possible.ListToColouredString()}");
            return;
        }

        if (DocumentaryRegistry.Manages(law))
        {
            actor.OutputHandler.Send("Bring financial charges through the complaints desk. See HELP CASEFILE.");
            return;
        }

        if (fraud)
        {
            if (victim is null || item is not null || statement is not { } fraudId ||
                !legal.Laws.Contains(law) || !legal.EnforcementZones.Contains(actor.Location.Zone) ||
                !GamingFraud.TryAccuse(actor, who, victim, law, fraudId, reason))
            {
                actor.OutputHandler.Send($"You cannot bring a charge of {law.Name.ColourName()} against {who.HowSeen(actor)} with that evidence.");
                return;
            }

            actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ accuse|accuses $1=0 of $2.", actor, actor,
                who, new DummyPerceivable(_ => law.Name))));
            return;
        }

        GamingStatements.Charge gaming = null;
        bool permitted;
        if (statement is not null || unmanaged)
        {
            permitted = item is null && victim is null && law.CrimeType == CrimeTypes.Gambling &&
                        !law.CanBeAppliedAutomatically && !RuntimeSideEffectContext.IsCrimeCreationSuppressed &&
                        (admin || role?.CanAccuseOfCrime(actor, who, law) == true) &&
                        (statement is { } id
                            ? (gaming = GamingStatements.Check(who, law, id, reason)) is not null
                            : !string.IsNullOrWhiteSpace(reason) &&
                              !CardSession.Nearby(who, true).Any(x => x.Table.Game is not null && x.Seat(who) is not null)) &&
                        GamingLaw.Applies(law, who);
        }
        else
        {
            permitted = CanLayCharge(law, role, admin, actor, who, victim, item);
        }

        if (!permitted ||
            !legal.Laws.Contains(law) || !legal.EnforcementZones.Contains(actor.Location.Zone) ||
            !CommandExecutionScope.TryContinue())
        {
            actor.OutputHandler.Send($"You cannot bring a charge of {law.Name.ColourName()} against {who.HowSeen(actor)} with that evidence.");
            return;
        }

        CommandExecutionScope.MarkCommitted();
        if (gaming is not null) reason = $"{gaming.Statement} {reason}".TrimEnd();
        Crime crime = new(who, victim, Enumerable.Empty<ICharacter>(), law, item,
            ManualCrimeEvidence.Capture(item, reason, gaming?.Incident), gaming?.Location, gaming?.When, gaming?.Utc)
        {
            AccuserId = CharacterInstanceIdentityComparer.IdentityId(actor),
            CriminalIdentityIsKnown = true,
            IsKnownCrime = true,
            CrimeLocation = gaming?.Location
        };
        legal.AccuseCrime(crime);
        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ accuse|accuses $1=0 of $2.", actor, actor,
            who, new DummyPerceivable(_ => law.Name))));
    }

#nullable enable annotations
	internal static ILaw? ResolveAccusationLaw(IEnumerable<ILaw> laws, string text)
	{
		if (long.TryParse(text.TrimStart('#'), out var id))
		{
			return laws.Get(id);
		}

		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}

		var candidates = laws.Where(x => x.Name.StartsWith(text, StringComparison.InvariantCultureIgnoreCase)).ToList();
		var exact = candidates.Where(x => x.Name.EqualTo(text)).ToList();
		return exact.Count == 1 ? exact[0] : candidates.Count == 1 ? candidates[0] : null;
	}

	internal static bool CanLayCharge(ILaw law, IEnforcementAuthority? role, bool admin, ICharacter accuser,
		ICharacter accused, ICharacter? victim, IGameItem? item) =>
		(admin || role?.CanAccuseOfCrime(accuser, accused, law) == true) &&
		(law.CrimeType != CrimeTypes.Gambling || item is null ||
		 !CardSession.IsUnlicensedKeeper(item, CharacterInstanceIdentityComparer.IdentityId(accused), law.Id)) &&
		law.IsCrime(accused, victim, item, "manual");
#nullable restore annotations

    [PlayerCommand("Forgive", "forgive")]
    [MustBeAnEnforcer]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("forgive", @"The #3forgive#0 command is used to forgive an active crime (one that has not yet been convicted or acquitted). It is effectively equivalent to deleting a crime as if it never existed; it will not remain on the criminal record of the offender.

The syntax is as follows:

	#3forgive <target> <id>#0 - forgives a target of a crime
	#3forgive <target> all#0 - forgives a target of all crimes
	#3forgive <target>#0 - see all crimes you could forgive a target of

#6Note: Admins can use character ID instead of a target keyword in the above.#0", AutoHelp.HelpArg)]
    protected static void Forgive(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Who do you want to forgive of an active crime?");
            return;
        }

        ICharacter who = actor.TargetActor(ss.PopSpeech());
        if (who == null)
        {
            if (actor.IsAdministrator() && long.TryParse(ss.Last, out long id))
            {
                who = actor.Gameworld.TryGetCharacter(id, true);
                if (who == null)
                {
                    actor.OutputHandler.Send(
                        $"There is no such character with an ID of {id.ToString("N0", actor).ColourValue()}.");
                    return;
                }
            }
            else
            {
                actor.OutputHandler.Send("You don't see anyone here like that.");
                return;
            }
        }

        if (who.IdentityIsObscuredTo(actor))
        {
            actor.OutputHandler.Send(
                $"You aren't sure who {who.HowSeen(actor)} is, so you can't forgive any of their crimes.");
            return;
        }

        List<ILegalAuthority> jurisdictions = actor.Gameworld.LegalAuthorities
                                 .Where(x => x.GetEnforcementAuthority(actor)?.CanForgive == true ||
                                             actor.IsAdministrator()).ToList();
        if (!jurisdictions.Any())
        {
            actor.OutputHandler.Send("You are not an enforcer who can forgive crimes in any jurisdictions.");
            return;
        }

        List<ICrime> crimes = jurisdictions.SelectMany(x => x.KnownCrimesForIndividual(who)).ToList();
        if (actor.IsAdministrator())
        {
            crimes.AddRange(jurisdictions.SelectMany(x => x.UnknownCrimesForIndividual(who)));
        }

        if (!crimes.Any())
        {
            actor.OutputHandler.Send(
                $"{who.HowSeen(actor, true)} does not have any unresolved crimes in any jurisdiction that you are allowed to forgive crimes in.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What crime do you want to forgive {who.HowSeen(actor)} of?\nThey have the following forgivable crimes:\n\n{crimes.Select(x => $"\t{x.Id}) {x.DescribeCrime(actor)}").ListToLines()}");
            return;
        }

        if (ss.PeekSpeech().EqualTo("all"))
        {
            ss.PopSpeech();
            foreach (ICrime crime in crimes)
            {
                crime.Forgive(actor, ss.SafeRemainingArgument);
            }

            actor.OutputHandler.Handle(new QuickEmote("@ forgive|forgives $1=0 of all &1's crimes.", actor, actor, who));
            foreach (ILegalAuthority jurisdiction in jurisdictions)
            {
                jurisdiction.CheckCharacterForCustodyChanges(who);
            }

            return;
        }

        if (!long.TryParse(ss.PopSpeech(), out long value))
        {
            actor.OutputHandler.Send(
                $"You must enter a valid Id of the crime that you wish to forgive, or use the text {"all".ColourCommand()} to forgive all crimes.");
            return;
        }

        ICrime forgivencrime = crimes.FirstOrDefault(x => x.Id == value);
        if (forgivencrime == null)
        {
            actor.OutputHandler.Send(
                $"{who.HowSeen(actor, true)} does not have any unresolved crimes with that Id.\nThey have the following forgivable crimes:{crimes.Select(x => $"\t{x.Id}) {x.DescribeCrime(actor)}").ListToLines()}");
            return;
        }

        forgivencrime.Forgive(actor, ss.SafeRemainingArgument);
        actor.OutputHandler.Handle(new QuickEmote("@ forgive|forgives $1=0 for $2.", actor, actor, who,
            new DummyPerceivable(_ => forgivencrime.Law.Name)));
        forgivencrime.LegalAuthority.CheckCharacterForCustodyChanges(who);
    }

    [PlayerCommand("Plead", "plead")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("plead", @"The #3plead#0 command is used to register a plea of guilty or not guilty in a trial. The engine will direct you when the appropriate time to use this command is.

The syntax is #3plead guilty#0 or #3plead innocent#0.", AutoHelp.HelpArgOrNoArg)]
    protected static void Plead(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        ConsideringPlea pleaEffect = actor.EffectsOfType<ConsideringPlea>().FirstOrDefault();
        if (pleaEffect is null)
        {
            actor.OutputHandler.Send("You are not considering a plea to a criminal charge.");
            return;
        }

        OnTrial trialEffect = actor.EffectsOfType<OnTrial>(x => x.LegalAuthority == pleaEffect.LegalAuthority).FirstOrDefault();
        if (trialEffect is null)
        {
            actor.OutputHandler.Send("You are not on trial.");
            actor.RemoveEffect(pleaEffect);
            return;
        }

        string plea = ss.PopSpeech().ToLowerInvariant().CollapseString();
        PlayerEmote emote = null;
        if (!ss.IsFinished)
        {
            string text = ss.PopParentheses();
            if (!string.IsNullOrEmpty(text))
            {
                emote = new PlayerEmote(text, actor);
                if (!emote.Valid)
                {
                    actor.Send(emote.ErrorMessage);
                    return;
                }
            }
        }

        switch (plea)
        {
            case "guilty":
                actor.OutputHandler.Handle(new MixedEmoteOutput(new Emote("@ plead|pleads guilty", actor)).Append(emote));
                trialEffect.RecordPlea(pleaEffect.Crime, true);
                break;
            case "notguilty":
            case "innocent":
                actor.OutputHandler.Handle(new MixedEmoteOutput(new Emote("@ plead|pleads not guilty", actor)).Append(emote));
                trialEffect.RecordPlea(pleaEffect.Crime, false);
                break;
            default:
                actor.OutputHandler.Send("You must either plead #1guilty#0 or #2not guilty#0.".SubstituteANSIColour());
                return;
        }

        actor.RemoveEffect(pleaEffect);
        trialEffect.LastTrialAction = DateTime.MinValue;
    }

    [PlayerCommand("Argue", "argue")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("argue", @"The #3argue#0 command is used to argue the prosecution or defense case in a trial. You must be appointed as the prosecutor or defense lawyer for the trial to use this command (in some circumstances the defendant can plead their own case).

The syntax for this command is simply #3argue defense#0 or #3argue prosecution#0.", AutoHelp.HelpArg)]
    protected static void Argue(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        OnTrial trialEffect = actor.Location
                                         .CharactersInImmediateVicinity(actor)
                                         .SelectNotNull(x => x.EffectsOfType<OnTrial>().FirstOrDefault())
                                         .FirstOrDefault();
        if (trialEffect is null)
        {
            actor.OutputHandler.Send("There are no trials taking place at your location.");
            return;
        }

        if (!trialEffect.Phase.In(TrialPhase.Case, TrialPhase.ClosingArguments))
        {
            actor.OutputHandler.Send("The current trial is not at the right phase for you to argue a case.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Do you want to argue the #2defense#0 or #1prosecution#0?".SubstituteANSIColour());
            return;
        }

        bool defense = ss.PopSpeech().EqualToAny("defense", "defence");
        if (defense)
        {
            if (trialEffect.Defender != actor)
            {
                actor.OutputHandler.Send("You are not the defense lawyer for this case.");
                return;
            }
        }
        else
        {
            if (trialEffect.Prosecutor != actor)
            {
                actor.OutputHandler.Send("You are not the prosecution lawyer for this case.");
                return;
            }
        }
        trialEffect.HandleArgueCommand(actor, defense);
    }

    internal static bool CanManuallyJudge(ICharacter actor, ICharacter target, ILegalAuthority jurisdiction, out string error)
    {
        error = string.Empty;
        if (!MunicipalService.CanManualJustice(actor, target, jurisdiction, out error)) return false;
        ILegalClass targetClass = jurisdiction.GetLegalClass(target);
        IEnforcementAuthority enforcement = jurisdiction.GetEnforcementAuthority(actor);
        if (enforcement is null)
        {
            if (actor.IsAdministrator())
            {
                return true;
            }

            error = $"You are not an enforcer in the {jurisdiction.Name.ColourName()} jurisdiction.";
            return false;
        }

        if (!enforcement.CanConvict)
        {
            error = $"Your level of enforcement authority in the {jurisdiction.Name.ColourName()} jurisdiction is insufficient to judge people.";
            return false;
        }

        if (!enforcement.AccusableClasses.Contains(targetClass))
        {
            error = $"Your level of enforcement authority does not allow you to judge members of the {targetClass.Name.ColourName()} legal class.";
            return false;
        }

        return true;
    }

    private static bool CanRecordManualJudgement(ICharacter actor, ICharacter target, ILegalAuthority jurisdiction)
    {
        OnTrial trial = target.EffectsOfType<OnTrial>(x => x.LegalAuthority == jurisdiction).FirstOrDefault();
        if (trial is not null)
        {
            if (trial.ManualTrial)
            {
                return true;
            }

            actor.OutputHandler.Send("Your target is already on trial before an NPC judge, and cannot have manual judgements recorded at this time.");
            return false;
        }

        if (target.AffectedBy<OnTrial>())
        {
            actor.OutputHandler.Send("Your target is already on trial in another jurisdiction, and cannot have manual judgements recorded at this time.");
            return false;
        }

        return true;
    }

    private static void ResolveManualJudgementIfComplete(ICharacter target, ILegalAuthority jurisdiction)
    {
        if (jurisdiction.KnownCrimesForIndividual(target).Any(x => x.CanSupportRemand()) ||
            target.EffectsOfType<OnTrial>(x => x.LegalAuthority == jurisdiction)
                .Any(x => x.Crimes.Any(charge => !charge.HasBeenFinalised)))
        {
            // A later charge needs its own hearing and opportunity to answer.
            var finished = target.EffectsOfType<OnTrial>(hearing => hearing.LegalAuthority == jurisdiction).FirstOrDefault(x =>
                x.PresidingInstance > 0 && x.Crimes.All(c => c.HasBeenFinalised));
            if (finished is not null)
            {
                target.RemoveEffect(finished, true);
                if (!target.AffectedBy<AwaitingSentencing>(jurisdiction))
                    target.AddEffect(new AwaitingSentencing(target, jurisdiction, target.Location.DateTime()));
            }
            return;
        }

        target.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == jurisdiction, true);
        target.RemoveAllEffects<OnTrial>(x => x.LegalAuthority == jurisdiction, true);
        target.RemoveAllEffects<InCustodyOfEnforcer>(x => x.LegalAuthority == jurisdiction, true);

        if (target.EffectsOfType<AwaitingExecution>(x => x.LegalAuthority == jurisdiction).Any())
        {
            jurisdiction.SendCharacterToHoldingRoom(target);
            return;
        }

        if (target.EffectsOfType<ServingCustodialSentence>(x => x.LegalAuthority == jurisdiction).Any())
        {
            jurisdiction.SendCharacterToPrison(target);
            return;
        }

        jurisdiction.ReleaseCharacterToFreedom(target);
    }

    [PlayerCommand("Convict", "convict")]
    [RequiredCharacterState(CharacterState.Able)]
    [MustBeAnEnforcer]
    [HelpInfo("convict", @"Use #3convict#0 to record a guilty verdict and select a sentence at a hearing. A defendant may appear voluntarily or be brought to court in custody.

Use #3trial summon#0 for a PC-held trial. An officer may use #3takecustody#0 if a charge permits arrest. Outside a trial a verdict can take effect immediately.

Both you and the criminal need to be in the court room of the legal jurisdiction you're convicting them for.

Note also the #3acquit#0 command which is used to register a finding of not guilty.

A selected fine or jail term below the displayed minimum requires #3accept sentence#0. The confirmed override appears in #3crimeinfo#0.

When the last known charge is finalised in a PC-held trial, the defendant will be released, sent to prison, or sent to holding for execution according to the recorded sentences.

There are the following syntaxes for this command:

	#3convict <target>#0 - see a list of crimes you could convict a target of
	#3convict <target> <crime ID>#0 - see what punishments you could apply for a specified crime
	#3convict <target> <crime ID> <options>#0 - convict them of the crime, and apply the listed punishments

You can combine these options when the law allows them:

	#6death#0 - sentences them to death
	#6jail <time>#0 - sentences them to a custodial sentence
	#6fine <amount>#0 - sentences them to have a fine
	#6goodbehaviour [<length>]#0 - impose a good behaviour bond. Quote a term with spaces. Omitting it uses the full term.
	#6nothing#0 - record a conviction, but apply no punishment (must be only argument)", AutoHelp.HelpArgOrNoArg)]
    protected static void Convict(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        List<ILegalAuthority> authorities = actor.Gameworld.LegalAuthorities.WhereNotNull(x => x.GetEnforcementAuthority(actor))
                               .ToList();
        ILegalAuthority jurisdiction = authorities.FirstOrDefault(x => x.CourtLocation == actor.Location);
        if (jurisdiction is null)
        {
            actor.OutputHandler.Send("You and your target must be in the court room of the legal jurisdiction that you want to convict someone in.");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target is null)
        {
            actor.OutputHandler.Send("You don't see anyone here like that.");
            return;
        }

        if (target == actor)
        {
            actor.OutputHandler.Send("You cannot convict yourself of crimes.");
            return;
        }

        if (!target.ColocatedWith(actor))
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not close enough to be judged by you.");
            return;
        }

        if (!CanManuallyJudge(actor, target, jurisdiction, out string judgementError))
        {
            actor.OutputHandler.Send(judgementError);
            return;
        }

        if (!CanRecordManualJudgement(actor, target, jurisdiction))
        {
            return;
        }

        List<ICrime> crimes = jurisdiction.KnownCrimesForIndividual(target).ToList();
        if (crimes.Count == 0)
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} hasn't committed any crimes in this jurisdiction that you're aware of or that they haven't already been punished for.");
            return;
        }

        if (ss.IsFinished)
        {
            StringBuilder sb = new();
            sb.AppendLine($"You can convict {target.HowSeen(actor)} of the following crimes in the {jurisdiction.Name.ColourName()} jurisdiction:");
            sb.AppendLine();

            crimes = crimes.OrderBy(x => x.RealTimeOfCrime).ToList();

            sb.AppendLine(StringUtilities.GetTextTable(
                from crime in crimes
                select new List<string>
                {
                    crime.Id.ToStringN0(actor),
                    crime.Name,
                    crime.Victim?.HowSeen(actor) ?? "",
                    crime.TimeOfCrime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short),
                    crime.CrimeLocation?.GetOverlayFor(actor).RoomName ?? "",
                    crime.HasBeenEnforced.ToColouredString(),
                },
                new List<string>
                {
                    "Id",
                    "Crime",
                    "Victim",
                    "Time",
                    "Location",
                    "Enforced?"
                },
                actor,
                Telnet.Red
            ));
            sb.AppendLine();
            sb.AppendLine($"Use {"crimeinfo <id>".ColourCommand()} for the details of a charge.");
            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        ICrime targetCrime = crimes.GetByIdOrName(ss.PopSpeech());
        if (targetCrime is null)
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} has not committed any such crime that you know about.");
            return;
        }

        PunishmentOptions options = targetCrime.Law.PunishmentStrategy.GetOptions(target, targetCrime);
        if (ss.IsFinished)
        {
            List<string> optionTexts = new();
            int index = 1;
            if (options.CanBeExecuted)
            {
                optionTexts.Add($"{index++.ToStringN0(actor)}) #1Death#0".SubstituteANSIColour());
            }

            if (options.GoodBehaviourBondLength > MudTimeSpan.Zero)
            {
				var duration = options.MinimumGoodBehaviourBondLength < options.GoodBehaviourBondLength
					? $"{options.MinimumGoodBehaviourBondLength.Describe(actor)} to {options.GoodBehaviourBondLength.Describe(actor)}"
					: options.GoodBehaviourBondLength.Describe(actor);
				optionTexts.Add($"{index++.ToStringN0(actor)}) Good Behaviour for {duration.ColourValue()}");
            }

            if (options.MaximumFine > 0.0M)
            {
                optionTexts.Add($"{index++.ToStringN0(actor)}) A fine of between #2{jurisdiction.Currency.Describe(options.MinimumFine, CurrencyDescriptionPatternType.ShortDecimal)}#0 and #2{jurisdiction.Currency.Describe(options.MaximumFine, CurrencyDescriptionPatternType.ShortDecimal)}#0".SubstituteANSIColour());
            }

            if (options.MaximumCustodialSentence > MudTimeSpan.Zero)
            {
                optionTexts.Add($"{index.ToStringN0(actor)}) Jail for between #2{options.MinimumCustodialSentence.Describe(actor)}#0 and #2{options.MaximumCustodialSentence.Describe()}#0".SubstituteANSIColour());
            }

            if (optionTexts.Count == 0)
            {
                actor.OutputHandler.Send($"There is no punishment for the crime of {targetCrime.DescribeCrimeAtTrial(actor)}, but you can still convict them with a consequence of 'nothing'.");
                return;
            }

            actor.OutputHandler.Send($"For {targetCrime.Law.Name.ColourName()}, you may choose any combination of the following options:\n\n{optionTexts.ListToLines(true)}");
            return;
        }

        PunishmentResult punishment = new();
        PunishmentKind selected = PunishmentKind.None;
        while (!ss.IsFinished)
        {
            switch (ss.PopForSwitch())
            {
                case "nothing":
                    break;
                case "death":
                case "execution":
                case "execute":
                    punishment += new PunishmentResult { Execution = true };
                    break;
                case "fine":
                    if (ss.IsFinished)
                    {
                        actor.OutputHandler.Send("How much of a fine do you want to levy?");
                        return;
                    }

                    string amountText = ss.PopSpeech();
                    if (!jurisdiction.Currency.TryGetBaseCurrency(amountText, out decimal amount))
                    {
                        actor.OutputHandler.Send($"The text {amountText.ColourCommand()} is not a valid amount of {jurisdiction.Currency.Name.ColourValue()}.");
                        return;
                    }

                    if (amount < 0.0m)
                    {
                        actor.OutputHandler.Send("The fine must be zero or greater.");
                        return;
                    }

                    selected |= PunishmentKind.Fine;
                    punishment += new PunishmentResult { Fine = amount };
                    break;
                case "behaviour":
                case "behavior":
                case "goodbehaviour":
                case "goodbehavior":
					if (selected.HasFlag(PunishmentKind.GoodBehaviourBond))
					{
						actor.OutputHandler.Send("Choose only one good behaviour bond for this charge.");
						return;
					}

					var term = options.GoodBehaviourBondLength;
					if (!ss.IsFinished && MudTimeSpan.TryParse(ss.PeekSpeech(), actor, out var chosenTerm))
					{
						ss.PopSpeech();
						term = chosenTerm;
					}

					if (!options.AllowsBondLength(term))
					{
						actor.OutputHandler.Send("That bond term is outside the options for this charge.");
						return;
					}

					selected |= PunishmentKind.GoodBehaviourBond;
					punishment += new PunishmentResult { GoodBehaviourBondLength = term };
                    break;
                case "jail":
                case "goal":
                case "prison":
                case "imprison":
                case "imprisonment":
                    if (ss.IsFinished)
                    {
                        actor.OutputHandler.Send("How long do you want to send them to prison for?");
                        return;
                    }

                    if (!MudTimeSpan.TryParse(ss.PopSpeech(), actor, out MudTimeSpan ts))
                    {
                        actor.OutputHandler.Send($"The text {ss.Last.ColourCommand()} is not a valid timespan.");
                        return;
                    }

                    if (ts < MudTimeSpan.Zero)
                    {
                        actor.OutputHandler.Send("The jail term must be zero or greater.");
                        return;
                    }

                    selected |= PunishmentKind.Custody;
                    punishment += new PunishmentResult { CustodialSentence = ts };
                    break;
                default:
                    actor.OutputHandler.Send($"The text #3{ss.Last}#0 is not a valid punishment. The valid options are #3nothing#0, #3death#0, #3jail#0, #3fine#0 and #3goodbehaviour#0.".SubstituteANSIColour());
                    return;
            }
        }

        if (!ValidateManualSentence(actor, jurisdiction, options, punishment))
        {
            return;
        }

        var belowMinimum = ManualSentenceBelowMinimum(options, punishment, selected);
        if (belowMinimum == PunishmentKind.None)
        {
            ApplyManualSentence(actor, target, jurisdiction, targetCrime, punishment, options);
            return;
        }

        var warnings = new List<string>();
        if (belowMinimum.HasFlag(PunishmentKind.Fine))
        {
            warnings.Add($"the minimum fine of {jurisdiction.Currency.Describe(options.MinimumFine, CurrencyDescriptionPatternType.ShortDecimal)}");
        }

        if (belowMinimum.HasFlag(PunishmentKind.Custody))
        {
            warnings.Add($"the minimum jail term of {options.MinimumCustodialSentence.Describe(actor)}");
        }

        actor.OutputHandler.Send(
            $"This sentence falls below {warnings.ListToString()}. Use {"accept sentence".ColourCommand()} within 60 seconds to impose it and record the override, or {"reject sentence".ColourCommand()} to cancel.");
        actor.RemoveAllEffects<Accept>(x => x.Keywords.Contains("sentence"), false);
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            DescriptionString = $"Confirming a below-minimum sentence for {targetCrime.Name}",
            Keywords = ["sentence", "conviction"],
            AcceptAction = _ =>
            {
                if (!actor.State.IsAble() || actor.Location != jurisdiction.CourtLocation ||
                    !target.ColocatedWith(actor) || targetCrime.HasBeenFinalised ||
                    !jurisdiction.KnownCrimesForIndividual(target).Contains(targetCrime))
                {
                    actor.OutputHandler.Send("The charge can no longer be judged here. Review the case before sentencing again.");
                    return;
                }

                if (!CanManuallyJudge(actor, target, jurisdiction, out string error))
                {
                    actor.OutputHandler.Send(error);
                    return;
                }

                if (!CanRecordManualJudgement(actor, target, jurisdiction))
                {
                    return;
                }

                var currentOptions = targetCrime.Law.PunishmentStrategy.GetOptions(target, targetCrime);
                if (options.MinimumFine != currentOptions.MinimumFine ||
                    options.MinimumCustodialSentence != currentOptions.MinimumCustodialSentence ||
                    options.MaximumFine != currentOptions.MaximumFine ||
                    options.MaximumCustodialSentence != currentOptions.MaximumCustodialSentence ||
                    options.CanBeExecuted != currentOptions.CanBeExecuted ||
                    options.GoodBehaviourBondLength != currentOptions.GoodBehaviourBondLength ||
					options.MinimumGoodBehaviourBondLength != currentOptions.MinimumGoodBehaviourBondLength ||
                    !options.OnPunishHooks.SequenceEqual(currentOptions.OnPunishHooks))
                {
                    actor.OutputHandler.Send("The sentencing options changed. Enter the conviction command again to review the current terms.");
                    return;
                }

                punishment.BelowMinimumOverride = belowMinimum;
                ApplyManualSentence(actor, target, jurisdiction, targetCrime, punishment, currentOptions);
            },
            RejectAction = _ => actor.OutputHandler.Send("You withdraw the proposed sentence."),
            ExpireAction = () => actor.OutputHandler.Send("The proposed below-minimum sentence has expired.")
        }), TimeSpan.FromSeconds(60));
    }

    internal static PunishmentKind ManualSentenceBelowMinimum(PunishmentOptions options, PunishmentResult punishment,
        PunishmentKind selected)
    {
        var belowMinimum = PunishmentKind.None;
        if (selected.HasFlag(PunishmentKind.Fine) && punishment.Fine < options.MinimumFine)
        {
            belowMinimum |= PunishmentKind.Fine;
        }

        if (selected.HasFlag(PunishmentKind.Custody) && punishment.CustodialSentence < options.MinimumCustodialSentence)
        {
            belowMinimum |= PunishmentKind.Custody;
        }

        return belowMinimum;
    }

    private static bool ValidateManualSentence(ICharacter actor, ILegalAuthority jurisdiction, PunishmentOptions options,
        PunishmentResult punishment)
    {
        if (!options.CanBeExecuted && punishment.Execution)
        {
            actor.OutputHandler.Send("That crime does not permit the possibility of a death sentence.");
            return false;
        }

        if (options.MaximumCustodialSentence < punishment.CustodialSentence)
        {
            actor.OutputHandler.Send($"That crime has a maximum custodial sentence length of {options.MaximumCustodialSentence.Describe(actor).ColourValue()}.");
            return false;
        }

        if (options.MaximumFine < punishment.Fine)
        {
            actor.OutputHandler.Send($"The maximum fine for that crime is {jurisdiction.Currency.Describe(options.MaximumFine, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
            return false;
        }

        return true;
    }

    private static void ApplyManualSentence(ICharacter actor, ICharacter target, ILegalAuthority jurisdiction,
        ICrime targetCrime, PunishmentResult punishment, PunishmentOptions options)
    {
        foreach (var hook in options.OnPunishHooks)
        {
            if ((hook.Kinds & punishment.Kinds) != PunishmentKind.None)
            {
                punishment.OnPunishProgIds.Add(hook.ProgId);
            }
        }

        RecordConviction(actor, target, jurisdiction, targetCrime, punishment);
    }

    internal static void RecordConviction(ICharacter actor, ICharacter target, ILegalAuthority jurisdiction, ICrime targetCrime, PunishmentResult punishment)
    {
        if (MunicipalService.ControlsJustice(actor.Gameworld, jurisdiction))
        {
            MunicipalService.StageManualJustice(actor, target, jurisdiction, targetCrime, true, punishment, out var message);
            actor.OutputHandler.Send(message);
            return;
        }
        if (!DocumentaryRegistry.NativeDecision(actor, targetCrime, true, out var refusal))
        {
            actor.OutputHandler.Send(refusal);
            return;
        }
        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ convict|convicts $1=0 of $2 and sentence|sentences &1 to $3", actor,
            actor,
            target,
            new DummyPerceivable(_ => targetCrime.Law.Name, customColour: Telnet.White),
            new DummyPerceivable(x => punishment.Describe(x, jurisdiction), customColour: Telnet.White)
            )));
        targetCrime.Convict(actor, punishment, "Manually convicted");
        ResolveManualJudgementIfComplete(target, jurisdiction);
    }

    [PlayerCommand("CrimeInfo", "crimeinfo")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("crimeinfo", @"The #3crimeinfo#0 command allows you to view detailed information about a crime you have committed or a crime you as an enforcer know about.

The syntax is #3crimeinfo <id>#0.", AutoHelp.HelpArg)]
    protected static void CrimeInfo(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which crime do you want to show information for?");
            return;
        }

        ICrime crime = actor.Gameworld.Crimes.GetById(ss.SafeRemainingArgument);
        if (crime is null ||
        (
            crime.Criminal != actor &&
            crime.LegalAuthority.GetEnforcementAuthority(actor) is null &&
            !actor.IsAdministrator()
        ) ||
        (
            crime.Criminal != actor &&
            !actor.IsAdministrator() &&
            !crime.IsKnownCrime
        ))
        {
            actor.OutputHandler.Send("You aren't aware of any crime like that.");
            return;
        }

        actor.OutputHandler.Send(crime.ShowCrimeInfo(actor));
    }

    [PlayerCommand("Acquit", "acquit")]
    [RequiredCharacterState(CharacterState.Able)]
    [MustBeAnEnforcer]
    [HelpInfo("acquit", @"The #3acquit#0 command is used to manually record a conviction of not guilty to a criminal who is being held in custody. This would be intended to be used by PC or NPC Enforcers when a trial is being roleplayed, in lieu of using the automated systems for these things.

Typically this command would be used on a prisoner who another enforcer has used the #3takecustody#0 command over, or on a defendant in a PC-held trial started with #3trial summon#0. Otherwise, NPC enforcers might drag them back to prison before you're done and any convictions for multiple crimes would be applied immediately rather than at a time of your choosing.

Both you and the criminal need to be in the court room of the legal jurisdiction you're acquiting them of.

Note also the #3convict#0 command which is used to register a finding of guilty.

When the last known charge is finalised in a PC-held trial, the defendant will be released, sent to prison, or sent to holding for execution according to the recorded sentences.

There are the following syntaxes for this command:

	#3acquit <target>#0 - see a list of crimes you could acquit a target of
	#3acquit <target> <crime ID>#0 - acquit a target of a particular crime", AutoHelp.HelpArg)]
    protected static void Acquit(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        List<ILegalAuthority> authorities = actor.Gameworld.LegalAuthorities.WhereNotNull(x => x.GetEnforcementAuthority(actor))
                               .ToList();
        ILegalAuthority jurisdiction = authorities.FirstOrDefault(x => x.CourtLocation == actor.Location);
        if (jurisdiction is null)
        {
            actor.OutputHandler.Send("You and your target must be in the court room of the legal jurisdiction that you want to acquit someone in.");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target is null)
        {
            actor.OutputHandler.Send("You don't see anyone here like that.");
            return;
        }

        if (target == actor)
        {
            actor.OutputHandler.Send("You cannot acquit yourself of crimes.");
            return;
        }

        if (!target.ColocatedWith(actor))
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not close enough to be judged by you.");
            return;
        }

        if (!CanManuallyJudge(actor, target, jurisdiction, out string judgementError))
        {
            actor.OutputHandler.Send(judgementError);
            return;
        }

        if (!CanRecordManualJudgement(actor, target, jurisdiction))
        {
            return;
        }

        List<ICrime> crimes = jurisdiction.KnownCrimesForIndividual(target).ToList();
        if (crimes.Count == 0)
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} hasn't committed any crimes in this jurisdiction that you're aware of or that they haven't already been punished for.");
            return;
        }

        if (ss.IsFinished)
        {
            StringBuilder sb = new();
            sb.AppendLine($"You can acquit {target.HowSeen(actor)} of the following crimes in the {jurisdiction.Name.ColourName()} jurisdiction:");
            sb.AppendLine();

            crimes = crimes.OrderBy(x => x.RealTimeOfCrime).ToList();

            sb.AppendLine(StringUtilities.GetTextTable(
                from crime in crimes
                select new List<string>
                {
                    crime.Id.ToStringN0(actor),
                    crime.Name,
                    crime.Victim?.HowSeen(actor) ?? "",
                    crime.TimeOfCrime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short),
                    crime.CrimeLocation?.GetOverlayFor(actor).RoomName ?? "",
                    crime.HasBeenEnforced.ToColouredString(),
                },
                new List<string>
                {
                    "Id",
                    "Crime",
                    "Victim",
                    "Time",
                    "Location",
                    "Enforced?"
                },
                actor,
                Telnet.Red
            ));
            sb.AppendLine();
            sb.AppendLine($"Use {"crimeinfo <id>".ColourCommand()} for the details of a charge.");
            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        ICrime targetCrime = crimes.GetByIdOrName(ss.PopSpeech());
        if (targetCrime is null)
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} has not committed any such crime that you know about.");
            return;
        }

        RecordAcquittal(actor, target, jurisdiction, targetCrime);
    }

    internal static void RecordAcquittal(ICharacter actor, ICharacter target, ILegalAuthority jurisdiction, ICrime targetCrime)
    {
        if (!DocumentaryRegistry.NativeDecision(actor, targetCrime, false, out var refusal))
        {
            actor.OutputHandler.Send(refusal);
            return;
        }
        if (MunicipalService.ControlsJustice(actor.Gameworld, jurisdiction))
        {
            MunicipalService.StageManualJustice(actor, target, jurisdiction, targetCrime, false, null, out var message);
            actor.OutputHandler.Send(message);
            return;
        }
        actor.OutputHandler.Handle(new EmoteOutput(new Emote($"@ acquit|acquits $1=0 of the charge that #1 $2.", actor,
            actor,
            target,
            new DummyPerceivable(x => targetCrime.DescribeCrimeAtTrial(x), customColour: Telnet.White)
        )));
        targetCrime.Acquit(actor, "Manually acquitted");
        ResolveManualJudgementIfComplete(target, jurisdiction);
    }

    [PlayerCommand("TakeCustody", "takecustody")]
    [RequiredCharacterState(CharacterState.Able)]
    [MustBeAnEnforcer]
    [HelpInfo("takecustody", @"The #3takecustody#0 command is used by an enforcer to place a nearby wanted person, or someone serving a custodial sentence, in their custody. If you enforce more than one applicable jurisdiction, you can name the jurisdiction; otherwise the command selects the most relevant one.

The syntax is:

	#3takecustody <target> [<jurisdiction>]#0

The target must remain close to their custodian. Use #3transfercustody#0 to hand custody to another enforcer, or #3endcustody#0 to release it.", AutoHelp.HelpArgOrNoArg)]
    protected static void TakeCustody(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Who do you want to take custody of?");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.OutputHandler.Send("You don't see anyone like that here.");
            return;
        }

        if (target == actor)
        {
            actor.OutputHandler.Send("You cannot take custody of yourself.");
            return;
        }

        if (!target.ColocatedWith(actor))
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not close enough for you to take custody of them.");
            return;
        }

        if (target.IdentityIsObscuredTo(actor))
        {
            actor.OutputHandler.Send(
                $"You aren't sure who {target.HowSeen(actor)} is, so you can't take custody of them.");
            return;
        }

        List<ILegalAuthority> jurisdictions = actor.Gameworld.LegalAuthorities
                                 .Where(x => x.GetEnforcementAuthority(actor) is not null || actor.IsAdministrator())
                                 .ToList();
        if (!jurisdictions.Any())
        {
            actor.OutputHandler.Send("You are not an enforcer in any jurisdictions.");
            return;
        }

        jurisdictions.RemoveAll(x =>
            (!target.AffectedBy<ServingCustodialSentence>(x) && EnforcementCustodyHelper.SelectArrestableCrime(x, target) is null) ||
            (!actor.IsAdministrator() && x.GetEnforcementAuthority(actor)?.ArrestableClasses.Contains(x.GetLegalClass(target)) != true));
        if (!jurisdictions.Any())
        {
            actor.OutputHandler.Send(
                $"{target.HowSeen(actor, true)} is not wanted for any crimes or serving a custodial sentence in any of your jurisdictions.");
            return;
        }

        ILegalAuthority jurisdiction;
        if (jurisdictions.Count > 1 && !ss.IsFinished)
        {
            jurisdiction = jurisdictions.GetByNameOrAbbreviation(ss.SafeRemainingArgument);
            if (jurisdiction == null)
            {
                actor.OutputHandler.Send($"You are not an enforcer in any jurisdiction by the name of {ss.SafeRemainingArgument.ColourCommand()}.");
                return;
            }
        }
        else
        {
            jurisdiction = jurisdictions.OrderByDescending(x => x.EnforcementZones.Contains(actor.Location.Zone))
                                        .First();
        }

        InCustodyOfEnforcer existing = target.CombinedEffectsOfType<InCustodyOfEnforcer>()
                             .FirstOrDefault(x => x.LegalAuthority == jurisdiction);
        if (existing != null && existing.Enforcer.ColocatedWith(target))
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is already in the custody of {existing.Enforcer.HowSeen(actor)}.\n{"Hint: Ask them to transfer custody to you.".ColourCommand()}");
            return;
        }

        if (existing is null)
        {
            target.AddEffect(new InCustodyOfEnforcer(target, actor, jurisdiction));
        }
        else
        {
            existing.Enforcer = actor;
        }

        actor.OutputHandler.Handle(new QuickEmote("@ take|takes custody of $1.", actor, actor, target));
        target.OutputHandler.Send(
            "You are now in the custody of an enforcer. You could be guilty of a crime if you move away."
                .ColourCommand());
    }

    [PlayerCommand("TransferCustody", "transfercustody")]
    [RequiredCharacterState(CharacterState.Able)]
    [MustBeAnEnforcer]
    [HelpInfo("transfercustody", @"The #3transfercustody#0 command is used by an enforcer who currently has custody of someone to transfer that custody to another present enforcer.

The syntax is #3transfercustody <prisoner> <enforcer>#0.", AutoHelp.HelpArg)]
    protected static void TransferCustody(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Whose custody do you want to transfer?");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.OutputHandler.Send("You don't see anyone like that here.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Who do you want to transfer custody to?");
            return;
        }

        ICharacter newEnforcer = actor.TargetActor(ss.PopSpeech());
        if (newEnforcer == null)
        {
            actor.OutputHandler.Send("You don't see any enforcer like that here.");
            return;
        }

        if (target == actor)
        {
            actor.OutputHandler.Send("You cannot transfer custody of yourself.");
            return;
        }

        if (newEnforcer == actor)
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is already in your custody.");
            return;
        }

        if (newEnforcer == target)
        {
            actor.OutputHandler.Send("You cannot transfer custody to the person in custody.");
            return;
        }

        if (!target.ColocatedWith(actor) || !newEnforcer.ColocatedWith(actor))
        {
            actor.OutputHandler.Send("The prisoner and receiving enforcer must both be close enough to transfer custody.");
            return;
        }

        List<InCustodyOfEnforcer> effects = target.CombinedEffectsOfType<InCustodyOfEnforcer>()
                                                 .Where(x => x.Enforcer == actor || actor.IsAdministrator())
                                                 .ToList();
        if (!effects.Any())
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not in your custody.");
            return;
        }

        List<InCustodyOfEnforcer> transferable = effects
                                                .Where(x => newEnforcer.IsAdministrator() ||
                                                            x.LegalAuthority.GetEnforcementAuthority(newEnforcer)?.ArrestableClasses
                                                                .Contains(x.LegalAuthority.GetLegalClass(target)) == true)
                                                .ToList();
        if (!transferable.Any())
        {
            actor.OutputHandler.Send(
                $"{newEnforcer.HowSeen(actor, true)} is not an enforcer for any jurisdiction in which you have custody of {target.HowSeen(actor)}.");
            return;
        }

        foreach (InCustodyOfEnforcer effect in transferable)
        {
            effect.Enforcer = newEnforcer;
        }

        actor.OutputHandler.Handle(new QuickEmote("@ transfer|transfers custody of $1 to $2.", actor, actor, target, newEnforcer));
        target.OutputHandler.Send(
            $"You are now in the custody of {newEnforcer.HowSeen(target)}. You could be guilty of a crime if you move away."
                .ColourCommand());
    }

    [PlayerCommand("EndCustody", "endcustody")]
    [RequiredCharacterState(CharacterState.Able)]
    [MustBeAnEnforcer]
    [HelpInfo("endcustody", @"The #3endcustody#0 command releases a nearby person from custody that you currently hold. Administrators can release custody held by another enforcer.

The syntax is:

	#3endcustody <target>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void EndCustody(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Who do you want to end the custody of?");
            return;
        }

        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.OutputHandler.Send("You don't see anyone like that here.");
            return;
        }

        if (!target.ColocatedWith(actor))
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not close enough for you to release from custody.");
            return;
        }

        List<InCustodyOfEnforcer> effects = target.CombinedEffectsOfType<InCustodyOfEnforcer>()
                            .Where(x => x.Enforcer == actor || actor.IsAdministrator()).ToList();
        if (!effects.Any())
        {
            actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not in your custody.");
            return;
        }

        foreach (InCustodyOfEnforcer effect in effects)
        {
            target.RemoveEffect(effect, true);
        }

        actor.OutputHandler.Handle(new QuickEmote("@ release|releases $1 from custody.", actor, actor, target));
    }

    [PlayerCommand("Patrols", "patrols")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("patrols", @"The #3patrols#0 command allows you to view active patrols for an enforcement zone. This command can only be used by enforcers and admins.

The syntax is either #3patrols#0 or #3patrols <jurisdiction>#0 if you are an enforcer for multiple jurisdictions.", AutoHelp.HelpArg)]
    protected static void Patrols(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        List<ILegalAuthority> authorities = actor.Gameworld.LegalAuthorities.WhereNotNull(x => x.GetEnforcementAuthority(actor))
                               .ToList();

        if (!authorities.Any())
        {
            if (!actor.IsAdministrator())
            {
                actor.OutputHandler.Send("You are not an enforcer in any legal zones.");
                return;
            }

            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which legal authorities do you want to see patrols for?");
                return;
            }

            ILegalAuthority authority = actor.Gameworld.LegalAuthorities.GetByIdOrName(ss.SafeRemainingArgument);
            if (authority == null)
            {
                actor.OutputHandler.Send("There is no such legal authority.");
                return;
            }

            authorities.Add(authority);
        }

        StringBuilder sb = new();
        foreach (ILegalAuthority authority in authorities)
        {
            sb.AppendLine($"Patrols for the {authority.Name.ColourName()} Legal Authority:");
            sb.AppendLine();
            foreach (IPatrol patrol in authority.Patrols)
            {
                sb.AppendLine(
                    $"\t{patrol.PatrolRoute.Name.ColourName()} - {patrol.PatrolPhase.DescribeEnum().ColourValue()}");
            }
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("PermitWork", "permitwork", "permitworkproperty")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("permitwork", @"The #3permitwork#0 command grants a visible person temporary permission to work in the current area. The #3permitworkproperty#0 form is specifically for a property containing your current location. You must be authorised to grant that access.

The syntax is:

	#3permitwork <target> <duration>#0
	#3permitworkproperty <target> <duration>#0

Durations use ordinary time units such as #3hours#0, #3days#0 or #3weeks#0; months and years are not accepted.", AutoHelp.HelpArgOrNoArg)]
    protected static void PermitWork(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        bool property = ss.PopSpeech().EqualTo("permitworkproperty");
        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.OutputHandler.Send($"You don't see anyone like that to give a permit to work.");
            return;
        }

        if (property && !actor.Gameworld.Properties.Any(x => x.PropertyLocations.Contains(actor.Location)))
        {
            actor.OutputHandler.Send("Your current location is not a part of any property.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"How long do you want to give them a permit to work?");
            return;
        }

        if (!TimeSpanParser.TryParse(ss.SafeRemainingArgument, Units.Hours, Units.Hours, out TimeSpan timespan))
        {
            actor.OutputHandler.Send(
                $"That was not a valid time span.\n{"Note: Years and Months are not supported, use Weeks or Days in that case".ColourCommand()}");
            return;
        }

		var isEnforcer = actor.IsAdministrator() || actor.Gameworld.LegalAuthorities.Any(x =>
			x.EnforcementZones.Contains(actor.Location.Zone) && x.GetEnforcementAuthority(actor) != null);
		var privateEffect = PrivatePropertyAccessService.EffectFor(actor.Location);
		if (privateEffect?.Controller is { } privateController)
		{
			var mayGrant = isEnforcer || privateController switch
			{
				IProperty privateProperty => privateProperty.IsAuthorisedOwner(actor) ||
				                             privateProperty.IsAuthorisedLeaseHolder(actor),
				IEmploymentHost host => host.HasManagerEmploymentAccess(actor),
				_ => false
			};
			if (!mayGrant)
			{
				actor.OutputHandler.Send("You are not authorised to grant work permits for this private property.");
				return;
			}

			target.RemoveAllEffects<PermitWork>(x =>
				x.Room == actor.Location || x.Controller?.FrameworkItemType == privateController.FrameworkItemType &&
				x.Controller.Id == privateController.Id);
			target.AddEffect(new PermitWork(target)
			{
				Room = actor.Location,
				Controller = privateController
			}, timespan);
			actor.OutputHandler.Handle(new EmoteOutput(new Emote(
				"@ authorise|authorises $1=0 to work on private property controlled by $2 for $3.", actor, actor,
				target,
				new DummyPerceivable(privateController.Name, customColour: Telnet.Cyan),
				new DummyPerceivable(perceiver =>
					timespan.Humanize(2, perceiver.Account.Culture, TimeUnit.Year, TimeUnit.Second)))));
			return;
		}

        if (!isEnforcer)
        {
            if (property)
            {
                IProperty localProperty =
                    actor.Gameworld.Properties.First(x => x.PropertyLocations.Contains(actor.Location));
                if (!localProperty.IsAuthorisedLeaseHolder(actor) && !localProperty.IsAuthorisedOwner(actor))
                {
                    actor.OutputHandler.Send(
                        $"You are not an authorised owner or leaseholder for this property, and so cannot permit others to work.");
                    return;
                }

                target.RemoveAllEffects<PermitWork>(x => x.Property == localProperty);
                target.AddEffect(new PermitWork(target) { Property = localProperty }, timespan);
                actor.OutputHandler.Handle(new EmoteOutput(new Emote(
                        "@ authorise|authorises $1=0 to work on the property $2 for $3.",
                        actor,
                        actor,
                        target,
                        new DummyPerceivable(localProperty.Name, customColour: Telnet.Cyan),
                        new DummyPerceivable(perceiver =>
                            timespan.Humanize(2, perceiver.Account.Culture, TimeUnit.Year, TimeUnit.Second))
                    )
                ));
                return;
            }

            actor.OutputHandler.Send("You are not authorised to permit others to work in this location.");
            return;
        }

        target.RemoveAllEffects<PermitWork>(x => x.Room == actor.Location);
        target.AddEffect(new PermitWork(target) { Room = actor.Location }, timespan);
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ authorise|authorises $1=0 to work in this location for $2.", actor, actor, target,
            new DummyPerceivable(perceiver =>
                timespan.Humanize(2, perceiver.Account.Culture, TimeUnit.Year, TimeUnit.Second)))));
    }

    private static MudDateTime BailReturnDueDate(ICharacter actor, ILegalAuthority authority)
    {
        MudDateTime now = authority.EnforcementZones.FirstOrDefault()?.DateTime() ?? actor.Location.DateTime();
        return now + MudTimeSpan.FromSeconds(authority.AutomaticConvictionTime.TotalSeconds);
    }

    private static MudDateTime CurrentLegalTime(ICharacter actor, ILegalAuthority authority)
    {
        return authority.EnforcementZones.FirstOrDefault()?.DateTime() ?? actor.Location.DateTime();
    }

    [PlayerCommand("RequestTrial", "requesttrial")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("requesttrial", @"The #3requesttrial#0 command is used when you are being held in remand for crimes you have committed, and if possible, begins a trial for you so that you can answer for your crimes. In some cases a trial may commence after you've been waiting for a while regardless of whether you request one.

You must be physically held in a remand room and not out on bail to request a trial.

The syntax for this command is simply #3requesttrial#0.", AutoHelp.HelpArg)]
    protected static void RequestTrial(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (!actor.AffectedBy<AwaitingSentencing>())
        {
            actor.OutputHandler.Send("You are not awaiting a trial.");
            return;
        }

        if (actor.AffectedBy<OnBail>())
        {
            actor.OutputHandler.Send("You must return from bail to custody before you are allowed to request a trial.");
            return;
        }

        if (actor.AffectedBy<InCustodyOfEnforcer>())
        {
            actor.OutputHandler.Send("You cannot request a trial while you are in the custody of an enforcer.");
            return;
        }

        List<string> errors = new();
        IEnumerable<AwaitingSentencing> sentences = actor.EffectsOfType<AwaitingSentencing>();
        foreach (AwaitingSentencing effect in sentences)
        {
            ILegalAuthority jurisdiction = effect.LegalAuthority;
            if (MunicipalService.ControlsJustice(actor.Gameworld, jurisdiction))
            {
                errors.Add("the municipal court uses its own docket; answer the charge at the court desk");
                continue;
            }
            if (!jurisdiction.IsInRemandRoom(actor))
            {
                errors.Add($"you are not being held in a {jurisdiction.Name.ColourName()} remand room");
                continue;
            }

            if (jurisdiction.TrialRequestBlocker() is { } courtBlocker)
            {
                errors.Add($"the {jurisdiction.Name.ColourName()} jurisdiction {courtBlocker}");
                continue;
            }

            List<ICrime> crimes = jurisdiction.KnownCrimesForIndividual(actor).ToList();
            if (crimes.Any(DocumentaryRegistry.ManualOnly))
            {
                errors.Add("a documentary charge requires a magistrate to hear your case in person");
                continue;
            }
            actor.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == jurisdiction, true);
            actor.OutputHandler.Handle(new EmoteOutput(
                new Emote(actor.Gameworld.GetStaticString("RequestTrialEmoteOrigin"), actor, actor),
                flags: OutputFlags.SuppressSource));
            actor.OutputHandler.Send(new EmoteOutput(
                new Emote(actor.Gameworld.GetStaticString("RequestTrialEmoteSelf"), actor, actor)));
            actor.Movement?.CancelForMoverOnly(actor);
            actor.RemoveAllEffects(x => x.IsEffectType<IActionEffect>());
            actor.Location.Leave(actor);
            actor.RoomLayer = RoomLayer.GroundLevel;
            jurisdiction.CourtLocation.Enter(actor);
            actor.AddEffect(new OnTrial(actor, jurisdiction, DateTime.UtcNow, crimes));
			jurisdiction.NotifyTrialRequested(actor);
            actor.Body.Look(true);
            actor.OutputHandler.Handle(new EmoteOutput(
                new Emote(actor.Gameworld.GetStaticString("RequestTrialEmoteCourt"), actor, actor),
                flags: OutputFlags.SuppressSource));
            return;
        }

        actor.OutputHandler.Send($"You cannot have a trial right now because {errors.ListToString()}.");
    }

    [PlayerCommand("RequestExecution", "requestexecution")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("requestexecution", @"The #3requestexecution#0 command is used when you are being held in remand while awaiting execution, and asks for your execution to be brought forward to the current time if an execution patrol can carry it out.

You must be physically held in a remand room, not already in an execution patrol, and the jurisdiction must have an execution patrol route available.

The syntax for this command is simply #3requestexecution#0.", AutoHelp.HelpArg)]
    protected static void RequestExecution(ICharacter actor, string input)
    {
        if (!actor.AffectedBy<AwaitingExecution>())
        {
            actor.OutputHandler.Send("You are not awaiting execution.");
            return;
        }

        if (actor.AffectedBy<ExecutionPatrolNoQuit>())
        {
            actor.OutputHandler.Send("Your execution is already underway.");
            return;
        }

        if (actor.AffectedBy<InCustodyOfEnforcer>())
        {
            actor.OutputHandler.Send("You cannot request execution while you are in the custody of an enforcer.");
            return;
        }

        List<string> errors = new();
        foreach (AwaitingExecution effect in actor.EffectsOfType<AwaitingExecution>())
        {
            ILegalAuthority jurisdiction = effect.LegalAuthority;
            if (!jurisdiction.IsInRemandRoom(actor))
            {
                errors.Add($"you are not being held in a {jurisdiction.Name.ColourName()} remand room");
                continue;
            }

            List<IPatrolRoute> routes = jurisdiction.PatrolRoutes
                                                     .Where(x => x.PatrolStrategy.Name == "ExecutionPatrol")
                                                     .OrderByDescending(x => x.Priority)
                                                     .ToList();
            if (!routes.Any())
            {
                errors.Add($"the {jurisdiction.Name.ColourName()} jurisdiction does not have any execution patrols configured");
                continue;
            }

            MudDateTime now = CurrentLegalTime(actor, jurisdiction);
            bool changedDate = effect.BringForwardTo(now);
            IPatrolRoute route = routes.FirstOrDefault(x => string.IsNullOrEmpty(x.WhyCannotBeginPatrol()));
            if (route is null)
            {
                string reasons = routes
                                 .Select(x => x.WhyCannotBeginPatrol())
                                 .Where(x => !string.IsNullOrEmpty(x))
                                 .Distinct()
                                 .ListToString();
                actor.OutputHandler.Send($"You request that your execution be carried out immediately, but no execution patrol can be dispatched right now because {reasons}.");
                return;
            }

            actor.OutputHandler.Send(changedDate
                ? "You request that your execution be carried out immediately."
                : "You repeat your request that your execution be carried out immediately.");

            if (jurisdiction.PatrolController.TryBeginPatrol(route))
            {
                actor.OutputHandler.Send($"An execution patrol from the {jurisdiction.Name.ColourName()} jurisdiction has been dispatched.");
                return;
            }

            actor.OutputHandler.Send($"No execution patrol from the {jurisdiction.Name.ColourName()} jurisdiction could be dispatched immediately, but your execution is now due and will be attempted when patrol resources and configuration allow.");
            return;
        }

        actor.OutputHandler.Send($"You cannot request execution right now because {errors.ListToString()}.");
    }

    [PlayerCommand("BailOut", "bailout")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("bailout", @"The #3bailout#0 command is used to either request bail for yourself when incarcerated or pay for the bail of someone else. A person on bail must return before their bail deadline or their bail is forfeited and they can be charged with violating bail.

You must either be in custody yourself or at the prison location of the jurisdiction to use this command.

The syntax is as follows:

	#3bailout#0 - bail yourself out with cash from your confiscated belongings
	#3bailout me|<target> [<bank account>]#0 - bail yourself or a target with cash or a bank account
	#3bailout list#0 - shows you a list of people who can be bailed out", AutoHelp.HelpArg)]
    protected static void BailOut(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished || ss.Peek().EqualTo("me"))
        {
            ss.PopSpeech();
            // Bail leaves the remand effect in place until the case is heard.
            var effect = actor.EffectsOfType<AwaitingSentencing>().FirstOrDefault(x =>
                x.LegalAuthority.IsInRemandRoom(actor) && !actor.AffectedBy<OnBail>(x.LegalAuthority));
            if (effect is null)
            {
                actor.OutputHandler.Send("You are not being held in custody on remand by any legal authorities.");
                return;
            }

            ILegalAuthority authority = effect.LegalAuthority;
            ICurrency currency = authority.Currency;

			var quote = authority.QuoteBail(actor);
			if (quote.Count == 0)
			{
				actor.OutputHandler.Send("You cannot post bail for these charges at present.");
				return;
			}

            string bailText = string.Empty;
            decimal bail = quote.Values.Sum();
            if (bail > 0.0M)
            {
                if (!ss.IsFinished)
                {
                    (IBankAccount account, string error) = Bank.FindBankAccount(ss.SafeRemainingArgument, null, actor);
                    if (account is null)
                    {
                        actor.OutputHandler.Send(error);
                        return;
                    }

                    if (!account.IsAuthorisedAccountUser(actor))
                    {
                        actor.OutputHandler.Send($"You are not an authorised person for that bank account.");
                        return;
                    }

                    if (account.Currency != authority.Currency)
                    {
                        actor.OutputHandler.Send("That bank account uses the wrong currency to pay bail in this jurisdiction.");
                        return;
                    }

                    (bool truth, string withdrawError) = account.CanWithdraw(bail, false);
                    if (!truth)
                    {
                        actor.OutputHandler.Send(withdrawError);
                        return;
                    }

                    account.WithdrawFromTransaction(bail, "Making bail");
                    account.Bank.CurrencyReserves[authority.Currency] -= bail;
                    account.Bank.Changed = true;
                    VirtualCashLedger.CreditBankOrVirtual(authority, authority.Currency, bail, actor, actor,
                        "BankAccount", $"Bail deposit for {actor.PersonalName.GetName(NameStyle.FullName)}; cases {BailSettlementCases(quote.Keys)}",
                        authority.BankAccount, authority.EnforcementZones.First().DateTime());
                    bailText = $"with funds from the bank account {account.AccountReference.ColourValue()}";
                }
                else
                {
                    IGameItem bundle =
                        effect.LegalAuthority.PrisonerBelongingsStorageLocation.GameItems.FirstOrDefault(x =>
                            x.AffectedBy<PrisonerBelongings>(actor));
                    if (bundle is null)
                    {
                        actor.OutputHandler.Send(
                            $"You do not have enough money in your stored belongings to make bail.\nYou would require {currency.Describe(bail, CurrencyDescriptionPatternType.Short).ColourValue()}.");
                        return;
                    }

                    IContainer container = bundle.GetItemType<IContainer>();
                    List<ICurrencyPile> piles = container.Contents.RecursiveGetItems<ICurrencyPile>(false).ToList();
                    Dictionary<ICurrencyPile, Dictionary<ICoin, int>> found = currency.FindCurrency(piles, bail);
                    decimal value = found.Sum(x => x.Value.Sum(y => y.Value * y.Key.Value));
                    if (value < bail)
                    {
                        actor.OutputHandler.Send(
                            $"You do not have enough money in your stored belongings to make bail.\nYou would require {currency.Describe(bail, CurrencyDescriptionPatternType.Short).ColourValue()} but you only have {currency.Describe(value, CurrencyDescriptionPatternType.Short).ColourValue()}.");
                        return;
                    }

                    decimal change = value - bail;
                    if (!CashPayment.TryPrepareCoins(currency, change, actor, out var changeCoins)) return;

                    foreach (KeyValuePair<ICurrencyPile, Dictionary<ICoin, int>> item in found.Where(item =>
                                 !item.Key.RemoveCoins(item.Value.Select(x => Tuple.Create(x.Key, x.Value)))))
                    {
                        item.Key.Parent.Delete();
                    }

                    if (change > 0.0M)
                    {
                        container.Put(actor,
                            GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency,
                                changeCoins));
                    }

                    VirtualCashLedger.CreditBankOrVirtual(authority, currency, bail, actor, actor, "Cash",
                        $"Bail deposit for {actor.PersonalName.GetName(NameStyle.FullName)}; cases {BailSettlementCases(quote.Keys)}",
                        MunicipalService.ControlsJustice(actor.Gameworld, authority) ? authority.BankAccount : null,
                        authority.EnforcementZones.First().DateTime());

                    bailText = "with cash from your stored belongings";
                }
            }

            RecordPostedBail(quote, actor, authority);
            actor.OutputHandler.Handle(new EmoteOutput(
                new Emote(actor.Gameworld.GetStaticString("BailReleaseSelfInitiatedEmoteOrigin"), actor, actor),
                flags: OutputFlags.SuppressSource));
            actor.OutputHandler.Send(new EmoteOutput(new Emote(
                string.Format(actor.Gameworld.GetStaticString("BailReleaseSelfInitiatedEmoteSelf"), bailText), actor,
                actor)));
            authority.ReleaseCharacterToFreedom(actor);
            actor.OutputHandler.Handle(new EmoteOutput(
                new Emote(actor.Gameworld.GetStaticString("BailReleaseSelfInitiatedEmoteDestination"), actor, actor),
                flags: OutputFlags.SuppressSource));
            actor.AddEffect(new OnBail(actor, authority, BailReturnDueDate(actor, authority), bail, quote));
            MunicipalService.JusticeBailPosted(actor.Gameworld, authority, actor);
            return;
        }

        ILegalAuthority jurisdiction = actor.Gameworld.LegalAuthorities.FirstOrDefault(x => x.PrisonLocation == actor.Location);
        if (jurisdiction is null)
        {
            actor.OutputHandler.Send($"You are not at the prison location of any legal jurisdiction.");
            return;
        }

        List<ICharacter> prisoners = jurisdiction.RoomLocations.SelectMany(x => x.Characters)
                                    .Where(x => x.AffectedBy<AwaitingSentencing>(jurisdiction) &&
                                                !x.AffectedBy<OnBail>(jurisdiction)).ToList();
        string whoText = ss.PopSpeech();
        if (whoText.EqualTo("list"))
        {
            if (!prisoners.Any())
            {
                actor.OutputHandler.Send("There are no prisoners in the cells who are currently eligible for bail.");
                return;
            }

            StringBuilder sb = new();
            sb.AppendLine("Prisoners on Remand:");
            sb.AppendLine();
            foreach (ICharacter prisoner in prisoners)
            {
				decimal prisonerBail = jurisdiction.QuoteBail(prisoner).Values.Sum();
				if (prisonerBail <= 0.0M)
                {
                    sb.AppendLine(
                        $"\t{prisoner.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)} ({prisoner.PersonalName.GetName(NameStyle.FullName).ColourName()}) - {"Not Eligible".Colour(Telnet.Red)}");
                    continue;
                }

                sb.AppendLine(
                    $"\t{prisoner.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)} ({prisoner.PersonalName.GetName(NameStyle.FullName).ColourName()}) - {jurisdiction.Currency.Describe(prisonerBail, CurrencyDescriptionPatternType.Short).ColourValue()}");
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        ICharacter who = prisoners.GetFromItemListByKeywordIncludingNames(whoText, actor);
        if (who is null)
        {
            actor.OutputHandler.Send(
                $"There is no such prisoner eligible for bail currently on remand. Please see {"BAILOUT LIST".MXPSend("bailout list")} for a list of bail-eligible prisoners.");
            return;
        }

		var quoteForPrisoner = jurisdiction.QuoteBail(who);
        decimal calculatedBail = quoteForPrisoner.Values.Sum();
        if (calculatedBail <= 0.0M)
        {
            actor.OutputHandler.Send(
                $"{who.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreCanSee)} is not currently eligible for bail.");
            return;
        }

        string bailActionText;
        if (!ss.IsFinished)
        {
            (IBankAccount account, string error) = Bank.FindBankAccount(ss.SafeRemainingArgument, null, actor);
            if (account is null)
            {
                actor.OutputHandler.Send(error);
                return;
            }

            if (!account.IsAuthorisedAccountUser(actor))
            {
                actor.OutputHandler.Send($"You are not an authorised person for that bank account.");
                return;
            }

            if (account.Currency != jurisdiction.Currency)
            {
                actor.OutputHandler.Send("That bank account uses the wrong currency to pay bail in this jurisdiction.");
                return;
            }

            (bool truth, string withdrawError) = account.CanWithdraw(calculatedBail, false);
            if (!truth)
            {
                actor.OutputHandler.Send(withdrawError);
                return;
            }

            account.WithdrawFromTransaction(calculatedBail, "Paying for someone else's bail");
            account.Bank.CurrencyReserves[jurisdiction.Currency] -= calculatedBail;
            account.Bank.Changed = true;
            VirtualCashLedger.CreditBankOrVirtual(jurisdiction, jurisdiction.Currency, calculatedBail, actor, who,
                "BankAccount", $"Bail deposit for {who.PersonalName.GetName(NameStyle.FullName)}; cases {BailSettlementCases(quoteForPrisoner.Keys)}",
                jurisdiction.BankAccount, jurisdiction.EnforcementZones.First().DateTime());
            bailActionText = $"with funds from the bank account {account.AccountReference.ColourValue()}";
        }
        else
        {
            OtherCashPayment payment = new(jurisdiction.Currency, actor);
            if (payment.AccessibleMoneyForPayment() < calculatedBail)
            {
                actor.OutputHandler.Send(
                    $"You aren't holding enough money to pay {jurisdiction.Currency.Describe(calculatedBail, CurrencyDescriptionPatternType.Short).ColourValue()} in bail for {who.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)}\nYou are only holding {jurisdiction.Currency.Describe(payment.AccessibleMoneyForPayment(), CurrencyDescriptionPatternType.Short).ColourValue()}.");
                return;
            }

            if (!payment.TryTakePayment(calculatedBail)) return;
            VirtualCashLedger.CreditBankOrVirtual(jurisdiction, jurisdiction.Currency, calculatedBail, actor, who, "Cash",
                $"Bail deposit for {who.PersonalName.GetName(NameStyle.FullName)}; cases {BailSettlementCases(quoteForPrisoner.Keys)}",
                MunicipalService.ControlsJustice(actor.Gameworld, jurisdiction) ? jurisdiction.BankAccount : null,
                jurisdiction.EnforcementZones.First().DateTime());

            bailActionText = "with cash";
        }

        who.OutputHandler.Handle(new EmoteOutput(
            new Emote(actor.Gameworld.GetStaticString("BailReleaseExternalPartyEmoteOrigin"), who, who),
            flags: OutputFlags.SuppressSource));
        who.OutputHandler.Send(new EmoteOutput(
            new Emote(actor.Gameworld.GetStaticString("BailReleaseExternalPartyEmoteSelf"), who, who, actor)));
        actor.OutputHandler.Send(new EmoteOutput(new Emote(
            string.Format(actor.Gameworld.GetStaticString("BailReleaseExternalPartyEmoteBailer"), bailActionText),
            actor, actor, who)));
        RecordPostedBail(quoteForPrisoner, actor, jurisdiction);
        jurisdiction.ReleaseCharacterToFreedom(who);
        who.OutputHandler.Handle(new EmoteOutput(
            new Emote(actor.Gameworld.GetStaticString("BailReleaseExternalPartyEmoteDestination"), who, who),
            flags: OutputFlags.SuppressSource));
        who.AddEffect(new OnBail(who, jurisdiction, BailReturnDueDate(who, jurisdiction), calculatedBail, quoteForPrisoner));
        MunicipalService.JusticeBailPosted(who.Gameworld, jurisdiction, who);
    }

	private static string BailSettlementCases(IEnumerable<ICrime> crimes) =>
		string.Join(", ", crimes.Select(x => $"#{x.Id}"));

    private static void RecordPostedBail(Dictionary<ICrime, decimal> quote, ICharacter payer,
        ILegalAuthority authority)
    {
        foreach (var (crime, amount) in quote)
        {
            crime.CalculatedBail = amount;
            crime.BailPosted = true;
            if (amount > 0M)
            {
                payer.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
                    EconomicActivityType.LegalPayment, EconomicVolumeClassification.GeneralTransfer,
                    authority.Currency.Id, amount, null, payer.Id, payer.FrameworkItemType,
                    authority.Id, authority.FrameworkItemType, crime.Id, "Crime",
                    $"Bail posted by {payer.PersonalName.GetName(NameStyle.FullName)} for {crime.Name}; held by {authority.Name}"));
            }
        }
    }

    [PlayerCommand("ReturnBail", "returnbail")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("returnbail", @"The #3returnbail#0 command is used to surrender yourself back to the custody of law enforcement when you are out on bail. You must do this before your bail deadline expires to avoid forfeiting bail and potentially being charged with violating bail.

You must use this command from the jurisdiction's prison location.

Use #3returnbail#0 to surrender. Use #3returnbail claim [<bank account>]#0 at the prison desk to collect a deferred refund. A bank account can receive an amount that cannot be made in coin.", AutoHelp.HelpArg)]
    protected static void ReturnBail(ICharacter actor, string input)
    {
        ILegalAuthority jurisdiction = actor.Gameworld.LegalAuthorities.FirstOrDefault(x => x.PrisonLocation == actor.Location);
        if (jurisdiction is null)
        {
            actor.OutputHandler.Send($"You are not at the prison location of any legal jurisdiction.");
            return;
        }

        var arguments = new StringStack(input.RemoveFirstWord());
        if (!arguments.IsFinished)
        {
            if (!arguments.PopSpeech().EqualTo("claim"))
            {
                actor.OutputHandler.Send("Use returnbail or returnbail claim [<bank account>].");
                return;
            }
            var claim = actor.EffectsOfType<BailRefundDue>().FirstOrDefault(x => x.AuthorityId == jurisdiction.Id);
            if (claim is null)
            {
                actor.OutputHandler.Send("You have no outstanding bail refund here.");
                return;
            }
            IBankAccount account = null;
            if (!arguments.IsFinished)
            {
                var result = Bank.FindBankAccount(arguments.SafeRemainingArgument, null, actor);
                account = result.Item1;
                if (account is null || !account.IsAuthorisedAccountUser(actor) || account.AccountStatus != BankAccountStatus.Active ||
                    account.Currency.Id != claim.CurrencyId)
                {
                    actor.OutputHandler.Send("Specify an active account you control in the currency of the bond.");
                    return;
                }
            }
            PayBailRefund(actor, jurisdiction, claim, account, false);
            return;
        }
        OnBail effect = actor.EffectsOfType<OnBail>(x => x.LegalAuthority == jurisdiction).FirstOrDefault();
        if (effect is null)
        {
            actor.OutputHandler.Send(
                $"You are not on bail in the {jurisdiction.Name.ColourName()} legal jurisdiction.");
            return;
        }

        actor.OutputHandler.Handle(new EmoteOutput(new Emote(actor.Gameworld.GetStaticString("ReturnFromBailEmote"),
            actor, actor)));
        var amount = effect.AmountPosted ?? jurisdiction.KnownCrimesForIndividual(actor).Where(x => x.BailPosted).Sum(x => x.CalculatedBail);
        var currency = effect.CurrencyId.HasValue ? actor.Gameworld.Currencies.Get(effect.CurrencyId.Value) : jurisdiction.Currency;
        BailRefundDue claimDue = null;
        if (amount > 0M)
        {
            var caseAmounts = effect.CaseAmounts?.ToDictionary() ?? jurisdiction.KnownCrimesForIndividual(actor)
				.Where(x => x.BailPosted && x.CalculatedBail > 0M)
				.ToDictionary(x => x.Id, x => x.CalculatedBail);
			if (caseAmounts.Values.Sum() != amount)
			{
				caseAmounts.Clear();
			}
			claimDue = new BailRefundDue(actor, jurisdiction, currency, amount, caseAmounts);
            actor.AddEffect(claimDue);
			if (claimDue.CaseAmounts.Count == 0)
			{
				actor.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
					EconomicActivityType.Refund, EconomicVolumeClassification.None, currency.Id, amount,
					null, jurisdiction.Id, jurisdiction.FrameworkItemType, actor.Id, actor.FrameworkItemType,
					claimDue.SettlementId, "BailRefund", $"Bail refund owed to {actor.PersonalName.GetName(NameStyle.FullName)} by {jurisdiction.Name}; no current case mapping"));
			}
			else
			{
				foreach (var (crimeId, caseAmount) in claimDue.CaseAmounts)
				{
					actor.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
						EconomicActivityType.Refund, EconomicVolumeClassification.None, currency.Id, caseAmount,
						null, jurisdiction.Id, jurisdiction.FrameworkItemType, actor.Id, actor.FrameworkItemType,
						crimeId, "Crime", $"Bail refund settlement #{claimDue.SettlementId} owed to {actor.PersonalName.GetName(NameStyle.FullName)} by {jurisdiction.Name}"));
				}
			}
        }
		var returningToRemand = jurisdiction.KnownCrimesForIndividual(actor).Any(x =>
			x.CanSupportRemand() && !MunicipalService.IsReleasedOnSummons(actor.Gameworld, x));
        if (returningToRemand)
        {
            jurisdiction.IncarcerateCriminal(actor);
        }
        else
        {
            // The underlying charge may have been changed to a summons since the deposit was paid.
            jurisdiction.EndBail(actor);
            actor.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == jurisdiction, true);
        }

        if (claimDue is not null) PayBailRefund(actor, jurisdiction, claimDue, null, returningToRemand);
    }

    internal static void PayBailRefund(ICharacter actor, ILegalAuthority jurisdiction, BailRefundDue claim, IBankAccount account, bool intoBelongings)
    {
        var currency = actor.Gameworld.Currencies.Get(claim.CurrencyId);
        var exact = false;
        var coins = account is null ? currency.FindCoinsForAmount(claim.Amount, out exact) : null;
        if (account is null && !exact)
        {
            actor.OutputHandler.Send("Your bail refund remains payable. Use returnbail claim <bank account> at the prison desk to collect the exact balance.");
            return;
        }
        if (!VirtualCashLedger.Debit(jurisdiction, currency, claim.Amount, actor, actor, "BailRefund",
                "Refund of posted bail", jurisdiction.BankAccount, actor.Location.DateTime(), out var error))
        {
            actor.OutputHandler.Send($"Your bail refund remains payable. Use returnbail claim at the prison desk when funds are available. {error}");
            return;
        }
		if (claim.CaseAmounts.Count == 0)
		{
			actor.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
				EconomicActivityType.Refund,
				EconomicVolumeClassification.GeneralTransfer | EconomicVolumeClassification.Refund,
				currency.Id, claim.Amount, null, jurisdiction.Id, jurisdiction.FrameworkItemType,
				actor.Id, actor.FrameworkItemType, claim.SettlementId, "BailRefund",
				$"Bail refund settlement #{claim.SettlementId} paid to {actor.PersonalName.GetName(NameStyle.FullName)} by {jurisdiction.Name}; no current case mapping"));
		}
		else
		{
			foreach (var (crimeId, caseAmount) in claim.CaseAmounts)
			{
				actor.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
					EconomicActivityType.Refund,
					EconomicVolumeClassification.GeneralTransfer | EconomicVolumeClassification.Refund,
					currency.Id, caseAmount, null, jurisdiction.Id, jurisdiction.FrameworkItemType,
					actor.Id, actor.FrameworkItemType, crimeId, "Crime",
					$"Bail refund settlement #{claim.SettlementId} paid for case #{crimeId} to {actor.PersonalName.GetName(NameStyle.FullName)}"));
			}
		}
        if (account is not null)
        {
            account.DepositFromTransaction(claim.Amount, "Bail refund");
            account.Bank.CurrencyReserves[currency] += claim.Amount;
            account.Bank.Changed = true;
        }
        else
        {
            var money = GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency, coins);
            if (!intoBelongings)
            {
                if (actor.Body.CanGet(money, 0)) actor.Body.Get(money, silent: true);
                else money.InsertAtSource(actor, true);
            }
            else
            {
                IGameItem bundle =
                    jurisdiction.PrisonerBelongingsStorageLocation.GameItems.FirstOrDefault(x =>
                        x.AffectedBy<PrisonerBelongings>(actor));
                if (bundle is not null)
                {
                    bundle.GetItemType<IContainer>().Put(actor, money);
                }
                else
                {
                    bundle = GameItems.Prototypes.PileGameItemComponentProto.CreateNewBundle(new[] { money });
                    actor.Gameworld.Add(bundle);
                    bundle.AddEffect(new PrisonerBelongings(bundle, actor));
                    jurisdiction.PrisonerBelongingsStorageLocation.Insert(bundle, true);
                    bundle.SetEmote(new Emote(
                        $"marked as the property of {actor.CurrentName.GetName(NameStyle.FullWithNickname)}", bundle));
                }
            }
        }
        actor.RemoveEffect(claim);
        actor.OutputHandler.Send(intoBelongings ? "Your refunded bail was added to your stored belongings." : "Your bail refund has been paid.");
    }

    [PlayerCommand("EngageLawyer", "engagelawyer")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("engagelawyer", @"The #3engagelawyer#0 command is used to procure a lawyer to argue for you in a criminal trial. You can also use it to recruit a lawyer for others who are imprisoned.

Once you have engaged a lawyer, they will automatically attend your trial and defend you. The fee paid is taken immediately and cannot be refunded.

You must either be in custody, in one of the jurisdiction's remand cells, or otherwise at the jurisdiction's prison location to use this command.

The syntax is as follows:

	#3engagelawyer list#0 - see a list of people who could have lawyers engaged
	#3engagelawyer me|<target>#0 - see a list of lawyers you could hire
	#3engagelawyer me|<target> <which> [<bank account>] - engage a specific lawyer, paying with either cash, remand belongings cash, or a bank account", AutoHelp.HelpArgOrNoArg)]
    protected static void EngageLawyer(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        ICharacter who = actor;
        List<(INPC NPC, LawyerAI AI)> courtLawyers = actor.Gameworld.Actors
                                    .OfType<INPC>()
                                    .Select(x => (NPC: x, AI: x.AIs.OfType<LawyerAI>().FirstOrDefault()))
                                    .Where(x => x.AI is not null)
                                    .ToList();
        ILegalAuthority jurisdiction;
        if (ss.IsFinished || ss.PeekSpeech().EqualTo("me"))
        {
            who = actor;
            if (!ss.IsFinished)
            {
                ss.PopSpeech();
            }

            if (actor.AffectedBy<HasLegalCounsel>())
            {
                actor.OutputHandler.Send("You already have legal counsel. You must fire your legal counsel before you can engage a new one.");
                return;
            }

            AwaitingSentencing sentencingEffect = actor.EffectsOfType<AwaitingSentencing>().FirstOrDefault();
            OnBail bailEffect = actor.EffectsOfType<OnBail>().FirstOrDefault();
            if (sentencingEffect is null && bailEffect is null)
            {
                actor.OutputHandler.Send("You are not being held in custody on remand by or on bail from any legal authorities.");
                return;
            }

            jurisdiction = sentencingEffect?.LegalAuthority ?? bailEffect!.LegalAuthority;
        }
        else
        {
            jurisdiction = actor.Gameworld.LegalAuthorities.FirstOrDefault(x =>
                x.PrisonLocation == actor.Location ||
                x.IsInRemandRoom(actor));
            if (jurisdiction is null)
            {
                actor.OutputHandler.Send($"You are not at the prison location or in a remand cell of any legal jurisdiction.");
                return;
            }

            List<ICharacter> prisoners = jurisdiction.RoomLocations.SelectMany(x => x.Characters)
                                        .Where(x => x.AffectedBy<AwaitingSentencing>(jurisdiction))
                                        .Where(x => !x.AffectedBy<HasLegalCounsel>())
                                        .ToList();
            string whoText = ss.PopSpeech();
            if (whoText.EqualTo("list"))
            {
                if (!prisoners.Any())
                {
                    actor.OutputHandler.Send("There are no prisoners in the cells who do not have a lawyer engaged.");
                    return;
                }

                StringBuilder sb = new();
                sb.AppendLine("Prisoners on Remand:");
                sb.AppendLine();
                foreach (ICharacter prisoner in prisoners)
                {
                    sb.AppendLine($"\t{prisoner.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)} ({prisoner.PersonalName.GetName(NameStyle.FullName).ColourName()})");
                }

                actor.OutputHandler.Send(sb.ToString());
                return;
            }

            who = prisoners.GetFromItemListByKeywordIncludingNames(whoText, actor);
            if (who is null)
            {
                actor.OutputHandler.Send(
                    $"There is no such prisoner who does not have legal representation currently on remand. Please see {"ENGAGELAWYER LIST".MXPSend("engagelawyer list")} for a list of prisoners needing legal counsel.");
                return;
            }

            if (who.AffectedBy<HasLegalCounsel>())
            {
                actor.OutputHandler.Send($"{who.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreCanSee)} already has legal representation.");
                return;
            }
        }

        List<(INPC NPC, LawyerAI AI)> availableLawyers = courtLawyers.Where(x => x.AI.AvailableForPrivateHire(x.NPC, jurisdiction, who)).ToList();
        if (ss.IsFinished || ss.SafeRemainingArgument.EqualTo("list"))
        {
            if (availableLawyers.Count == 0)
            {
                actor.OutputHandler.Send($"There are no available lawyers who would be willing to defend {(who == actor ? "you" : who.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee))}.");
                return;
            }

            StringBuilder sb = new("The following lawyers are available for hire:");
            sb.AppendLine();
            sb.AppendLine(StringUtilities.GetTextTable(
                from item in availableLawyers
                select new List<string>
                {
                    item.NPC.HowSeen(actor),
                    item.NPC.PersonalName.GetName(NameStyle.FullName),
                    jurisdiction.Currency.Describe(item.AI.FeeProg.ExecuteDecimal(who, item.NPC), CurrencyDescriptionPatternType.ShortDecimal)
                },
                new List<string>
                {
                    "Description",
                    "Name",
                    "Fee"
                },
                actor
                ));
            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        INPC target = availableLawyers.Select(x => x.NPC).GetFromItemListByKeywordIncludingNames(ss.PopSpeech(), actor);
        if (target is null)
        {
            actor.OutputHandler.Send($"There is no such available lawyer. See {(who == actor ? "engagelawyer me list" : $"engagelawyer {ss.Memory.First().ToLowerInvariant()} list").MXPSend()} for a list.");
            return;
        }

        (INPC _, LawyerAI ai) = availableLawyers.First(x => x.NPC == target);
        decimal fee = Math.Truncate(ai.FeeProg.ExecuteDecimal(who, target));
        string actionText;
        IBankAccount lawyerBankAccount = ai.BankAccountProg?.Execute<IBankAccount>(target);
        if (fee < 0M || (fee > 0M && lawyerBankAccount != null && lawyerBankAccount.Currency != jurisdiction.Currency))
        {
            actor.OutputHandler.Send("The lawyer's fee or receiving account is invalid for this jurisdiction.");
            return;
        }
        IBankAccount payingAccount = null;
        if (!ss.IsFinished)
        {
            (IBankAccount account, string error) = Bank.FindBankAccount(ss.SafeRemainingArgument, null, actor);
            if (account is null)
            {
                actor.OutputHandler.Send(error);
                return;
            }

            if (!account.IsAuthorisedAccountUser(actor))
            {
                actor.OutputHandler.Send($"You are not an authorised person for that bank account.");
                return;
            }

            if (account.Currency != jurisdiction.Currency)
            {
                actor.OutputHandler.Send("That bank account uses the wrong currency to pay legal costs in this jurisdiction.");
                return;
            }

            (bool truth, string withdrawError) = fee == 0M ? (true, string.Empty) : account.CanWithdraw(fee, account.Bank == lawyerBankAccount?.Bank);
            if (!truth)
            {
                actor.OutputHandler.Send(withdrawError);
                return;
            }

            if (!ai.AvailableForPrivateHire(target, jurisdiction, who))
            {
                actor.OutputHandler.Send("That lawyer is no longer available to take this private case.");
                return;
            }

            payingAccount = account;
            actionText = $"with funds from the bank account {account.AccountReference.ColourValue()}";
        }
        else
        {
            List<IGameItem> remandBelongings = actor == who && jurisdiction.IsInRemandRoom(actor)
                ? PrisonerBelongingsBundles(jurisdiction, actor).Where(x => x.IsItemType<IContainer>()).ToList()
                : new List<IGameItem>();
            OtherCashPayment payment = CreateLawyerCashPayment(jurisdiction.Currency, actor, remandBelongings);
            decimal accessible = payment.AccessibleMoneyForPayment();
            if (accessible < fee)
            {
                string availableText = remandBelongings.Any()
                    ? "available between your carried cash and your remand belongings"
                    : "holding";
                actor.OutputHandler.Send(
                    $"You don't have enough money to pay {jurisdiction.Currency.Describe(fee, CurrencyDescriptionPatternType.Short).ColourValue()} in legal fees.\nYou are only {availableText} {jurisdiction.Currency.Describe(accessible, CurrencyDescriptionPatternType.Short).ColourValue()}.");
                return;
            }

            if (!ai.AvailableForPrivateHire(target, jurisdiction, who))
            {
                actor.OutputHandler.Send("That lawyer is no longer available to take this private case.");
                return;
            }

            if (fee > 0M)
            {
                if (!payment.TryTakePayment(fee)) return;
            }
            actionText = remandBelongings.Any()
                ? "with cash from &0's carried money or remand belongings"
                : "with cash";
        }

        SettlePrivateLawyerFee(payingAccount, lawyerBankAccount, jurisdiction.Currency, fee,
            $"LegalClient #{who.Id}; {jurisdiction.Name}; lawyer fee");
        actor.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
            EconomicActivityType.LegalPayment, EconomicVolumeClassification.GeneralTransfer,
			jurisdiction.Currency.Id, fee, null,
            payingAccount?.AccountOwnerId ?? actor.Id,
            payingAccount?.AccountOwnerFrameworkItemType ?? actor.FrameworkItemType,
            lawyerBankAccount?.AccountOwnerId ?? target.Id,
            lawyerBankAccount?.AccountOwnerFrameworkItemType ?? target.FrameworkItemType,
            who.Id, "LegalClient", $"Private lawyer contract fee for client #{who.Id} in {jurisdiction.Name}; no crime is attached; look up associated case by client, jurisdiction and event time"));

        if (actor == who)
        {
            actor.OutputHandler.Handle(new EmoteOutput(new Emote($"@ pay|pays to engage {target.PersonalName.GetName(NameStyle.FullName)} as &0's lawyer {actionText}.", actor, actor)));
        }
        else
        {
            actor.OutputHandler.Handle(new EmoteOutput(new Emote($"@ pay|pays to engage {target.PersonalName.GetName(NameStyle.FullName)} as $1=0's lawyer {actionText}.", actor, actor, who)));
            who.OutputHandler.Send(new EmoteOutput(new Emote($"@ pay|pays to engage {target.PersonalName.GetName(NameStyle.FullName)} as your lawyer.", actor, actor, who)));
        }

        target.AddEffect(new Lawyering(target, jurisdiction) { EngagedByCharacter = who });
        who.AddEffect(new HasLegalCounsel(who, target));
    }

    internal static void SettlePrivateLawyerFee(IBankAccount payingAccount, IBankAccount receivingAccount,
        ICurrency currency, decimal fee, string reference)
    {
        if (fee <= 0M)
        {
            return;
        }

        payingAccount?.WithdrawFromTransaction(fee, "Paying for a lawyer");
        receivingAccount?.DepositFromTransaction(fee, reference);
        if (payingAccount?.Bank == receivingAccount?.Bank)
        {
            return;
        }

        if (payingAccount != null)
        {
            payingAccount.Bank.CurrencyReserves[currency] -= fee;
            payingAccount.Bank.Changed = true;
        }

        if (receivingAccount != null)
        {
            receivingAccount.Bank.CurrencyReserves[currency] += fee;
            receivingAccount.Bank.Changed = true;
        }
    }

	private static OtherCashPayment CreateLawyerCashPayment(ICurrency currency, ICharacter actor,
		IReadOnlyList<IGameItem> remandBelongings)
	{
		return remandBelongings.Count > 0
			? new OtherCashPayment(currency, actor, actor.Body.ExternalItems.Concat(remandBelongings),
				remandBelongings[0].GetItemType<IContainer>())
			: new OtherCashPayment(currency, actor);
	}

    private static IEnumerable<IGameItem> PrisonerBelongingsBundles(ILegalAuthority jurisdiction, ICharacter prisoner)
    {
        return jurisdiction.PrisonerBelongingsStorageLocation?.GameItems
                           .Where(x => x.AffectedBy<PrisonerBelongings>(prisoner)) ??
               Enumerable.Empty<IGameItem>();
    }

    [PlayerCommand("PayFine", "payfine")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("payfine", @"The #3payfine#0 command is used to pay fines that you owe in a legal jurisdiction because of crimes you have been convicted of. You must use this command from the prison location of the legal jurisdiction.

The syntax is as follows:

	#3payfine#0 - shows a list of crimes you could pay a fine for
	#3payfine <crime> [<bank account>]#0 - pays a fine for a crime with either cash or a bank account
	#3payfine all [<bank account>]#0 - pays a fine for all owing crimes with either cash or a bank account", AutoHelp.HelpArgOrNoArg)]
    protected static void PayFine(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        ILegalAuthority jurisdiction = actor.Gameworld.LegalAuthorities.FirstOrDefault(x => x.PrisonLocation == actor.Location);
        if (jurisdiction is null)
        {
            actor.OutputHandler.Send($"You are not at the prison location of any legal jurisdiction.");
            return;
        }

        (decimal fine, MudDateTime _) = jurisdiction.FinesOwed(actor);
        fine = Math.Truncate(fine);
        if (fine <= 0.0M)
        {
            actor.OutputHandler.Send("You don't owe any fines in this jurisdiction.");
            return;
        }

        List<ICrime> crimesWithFines = jurisdiction.ResolvedCrimesForIndividual(actor).Where(x => x.FineRecorded > 0.0M && !x.FineHasBeenPaid).ToList();
        List<ICrime> crimes = new();
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send($"You must either specify a crime to pay a fine for, or use {"all".ColourCommand()} to pay all your fines.\nYou have the following crimes with unpaid fines:\n\n{crimesWithFines.Select(x => $"\t#{x.Id.ToStringN0(actor)} - {x.Name.ColourName()} - {jurisdiction.Currency.Describe(x.FineRecorded, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}").ListToLines()}");
            return;
        }

        if (ss.PeekSpeech().EqualTo("all"))
        {
            crimes.AddRange(crimesWithFines);
        }
        else
        {
            ICrime crime = crimesWithFines.GetByIdOrName(ss.PopSpeech());
            if (crime is null)
            {
                actor.OutputHandler.Send($"You don't owe fines on any crime identified by the text {ss.Last.ColourCommand()}.\nYou have the following crimes with unpaid fines:\n\n{crimesWithFines.Select(x => $"\t#{x.Id.ToStringN0(actor)} - {x.Name.ColourName()} - {jurisdiction.Currency.Describe(x.FineRecorded, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}").ListToLines()}");
                return;
            }

            crimes.Add(crime);
        }

        string actionText;
        if (!ss.IsFinished)
        {
            (IBankAccount account, string error) = Bank.FindBankAccount(ss.SafeRemainingArgument, null, actor);
            if (account is null)
            {
                actor.OutputHandler.Send(error);
                return;
            }

            if (!account.IsAuthorisedAccountUser(actor))
            {
                actor.OutputHandler.Send($"You are not an authorised person for that bank account.");
                return;
            }

            if (account.Currency != jurisdiction.Currency)
            {
                actor.OutputHandler.Send("That bank account uses the wrong currency to pay fines in this jurisdiction.");
                return;
            }

            (bool truth, string withdrawError) = account.CanWithdraw(fine, false);
            if (!truth)
            {
                actor.OutputHandler.Send(withdrawError);
                return;
            }

            account.WithdrawFromTransaction(fine, "Paying fines");
            account.Bank.CurrencyReserves[jurisdiction.Currency] -= fine;
            account.Bank.Changed = true;
            actionText = $"with funds from the bank account {account.AccountReference.ColourValue()}";
        }
        else
        {
            OtherCashPayment payment = new(jurisdiction.Currency, actor);
            if (payment.AccessibleMoneyForPayment() < fine)
            {
                actor.OutputHandler.Send(
                    $"You aren't holding enough money to pay {jurisdiction.Currency.Describe(fine, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} in legal fees.\nYou are only holding {jurisdiction.Currency.Describe(payment.AccessibleMoneyForPayment(), CurrencyDescriptionPatternType.Short).ColourValue()}.");
                return;
            }

            if (!payment.TryTakePayment(fine)) return;
            actionText = "with cash";
        }

        actor.OutputHandler.Handle(new EmoteOutput(new Emote($"@ pay|pays {jurisdiction.Currency.Describe(fine, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} in fines {actionText}.", actor, actor)));
        foreach (ICrime crime in crimes)
        {
            jurisdiction.PayFine(actor, crime);
        }

        (fine, MudDateTime date) = jurisdiction.FinesOwed(actor);
        if (fine > 0.0M)
        {
            actor.OutputHandler.Send($"You still owe {jurisdiction.Currency.Describe(fine, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} in fines and must pay by {date.ToString().ColourValue()} to avoid further trouble.");
        }
    }

    private static List<ILegalAuthority> JudgementAuthorities(ICharacter actor)
    {
        return actor.Gameworld.LegalAuthorities
                    .Where(x => x.HasJudgementAuthority(actor))
                    .ToList();
    }

    private static string DescribeTrialDocketStatus(ICharacter defendant, ILegalAuthority authority)
    {
        OnTrial trial = defendant.EffectsOfType<OnTrial>(x => x.LegalAuthority == authority).FirstOrDefault();
        if (trial is not null)
        {
            return trial.ManualTrial ? (trial.PresidingInstance > 0 ? "Manual Trial" : "PC Trial").ColourName() : "NPC Trial".ColourName();
        }

        if (defendant.AffectedBy<OnBail>(authority))
        {
            return "On Bail".ColourValue();
        }

        if (defendant.AffectedBy<AwaitingSentencing>(authority))
        {
            return authority.IsInRemandRoom(defendant)
                ? "Remand".Colour(Telnet.Yellow)
                : "At Large / Bail Revoked".Colour(Telnet.Orange);
        }

        return "Pending".Colour(Telnet.Orange);
    }

    private static string DescribeTrialDocketSince(ICharacter defendant, ILegalAuthority authority)
    {
        OnBail bail = defendant.EffectsOfType<OnBail>(x => x.LegalAuthority == authority).FirstOrDefault();
        if (bail is not null)
        {
            return bail.ReturnDueDate.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short);
        }

        AwaitingSentencing awaiting = defendant.EffectsOfType<AwaitingSentencing>(x => x.LegalAuthority == authority).FirstOrDefault();
        if (awaiting is not null)
        {
            return awaiting.ArrestTime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short);
        }

        return string.Empty;
    }

    private static string DescribeTrialDocketChargeSummary(IEnumerable<ICrime> crimes, IFormatProvider voyeur)
    {
        List<string> summaries = crimes
                                 .GroupBy(x => x.Name)
                                 .OrderByDescending(x => x.Count())
                                 .ThenBy(x => x.Key)
                                 .Select(x => x.Count() == 1 ? x.Key : $"{x.Key} x{x.Count().ToStringN0(voyeur)}")
                                 .ToList();
        if (!summaries.Any())
        {
            return "None";
        }

        List<string> visible = summaries.Take(3).ToList();
        if (summaries.Count > visible.Count)
        {
            visible.Add($"{(summaries.Count - visible.Count).ToStringN0(voyeur)} more");
        }

        return visible.ListToString();
    }

    private static string DescribeTrialDocketCrimeIds(IEnumerable<ICrime> crimes, IFormatProvider voyeur)
    {
        List<string> ids = crimes
                           .OrderBy(x => x.RealTimeOfCrime)
                           .Select(x => $"#{x.Id.ToStringN0(voyeur)}")
                           .ToList();
        if (!ids.Any())
        {
            return "None";
        }

        const int maximumVisibleIds = 8;
        List<string> visible = ids.Take(maximumVisibleIds).ToList();
        if (ids.Count > visible.Count)
        {
            visible.Add($"+{(ids.Count - visible.Count).ToStringN0(voyeur)} more");
        }

        return visible.ListToString();
    }

    private static void TrialDocket(ICharacter actor, StringStack ss)
    {
        List<ILegalAuthority> authorities = JudgementAuthorities(actor);
        if (!authorities.Any())
        {
            actor.OutputHandler.Send("You are not authorised to judge criminal trials in any jurisdiction.");
            return;
        }

        if (!ss.IsFinished)
        {
            ILegalAuthority authority = authorities.GetByIdOrName(ss.SafeRemainingArgument);
            if (authority is null)
            {
                actor.OutputHandler.Send($"You are not authorised to judge criminal trials in any jurisdiction called {ss.SafeRemainingArgument.ColourCommand()}.");
                return;
            }

            authorities = [authority];
        }

        StringBuilder sb = new();
        foreach (ILegalAuthority authority in authorities.OrderBy(x => x.Name))
        {
            List<ICharacter> defendants = authority.KnownCrimes
                                                  .Select(x => x.Criminal)
                                                  .Distinct()
												  .Where(x => CanManuallyJudge(actor, x, authority, out _))
                                                  .Where(x =>
                                                      x.AffectedBy<AwaitingSentencing>(authority) ||
                                                      x.AffectedBy<OnBail>(authority) ||
                                                      x.AffectedBy<OnTrial>(authority)
                                                  )
                                                  .OrderBy(x => x.PersonalName.GetName(NameStyle.FullName))
                                                  .ToList();

            sb.AppendLine($"Trial Docket - {authority.Name.ColourName()}".GetLineWithTitleInner(actor, Telnet.Red, Telnet.BoldWhite));
            sb.AppendLine();

            if (!defendants.Any())
            {
                sb.AppendLine("There is nobody currently awaiting trial in this jurisdiction.");
                sb.AppendLine();
                continue;
            }

            sb.AppendLine(StringUtilities.GetTextTable(
                from defendant in defendants
                let crimes = authority.KnownCrimesForIndividual(defendant).OrderBy(x => x.RealTimeOfCrime).ToList()
                let priors = authority.ResolvedCrimesForIndividual(defendant).Count(x => x.HasBeenConvicted)
                select new List<string>
                {
                    defendant.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee),
                    defendant.PersonalName.GetName(NameStyle.FullName),
                    DescribeTrialDocketStatus(defendant, authority),
                    DescribeTrialDocketSince(defendant, authority),
                    crimes.Count.ToStringN0(actor),
                    DescribeTrialDocketChargeSummary(crimes, actor),
                    priors.ToStringN0(actor)
                },
                new List<string>
                {
                    "Description",
                    "Name",
                    "Status",
                    "Since/Due",
                    "Open",
                    "Charge Summary",
                    "Priors"
                },
                actor,
                Telnet.Red
            ));
            sb.AppendLine();
            sb.AppendLine("Charge IDs by Defendant:");
            foreach (ICharacter defendant in defendants)
            {
                List<ICrime> crimes = authority.KnownCrimesForIndividual(defendant)
                                               .OrderBy(x => x.RealTimeOfCrime)
                                               .ToList();
                sb.AppendLine(
                    $"\t{defendant.PersonalName.GetName(NameStyle.FullName).ColourName()}: {DescribeTrialDocketCrimeIds(crimes, actor)}"
                        .Wrap(actor.InnerLineFormatLength, "\t"));
            }
            sb.AppendLine();
            sb.AppendLine("Use #3crimeinfo <id>#0 for charge details, #3rapsheet <visible target>#0 for full local history, and #3trial summon <target>#0 from the courtroom to begin a PC-held trial.".SubstituteANSIColour());
            sb.AppendLine();
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    private static void TrialSummon(ICharacter actor, StringStack ss)
    {
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Who do you want summoned to court for trial?");
            return;
        }

        ILegalAuthority jurisdiction = JudgementAuthorities(actor).FirstOrDefault(x => x.CourtLocation == actor.Location);
        if (jurisdiction is null)
        {
            actor.OutputHandler.Send("You must be in the courtroom of a jurisdiction where you are authorised to judge trials.");
            return;
        }

        if (jurisdiction.CourtLocation is null)
        {
            actor.OutputHandler.Send($"The {jurisdiction.Name.ColourName()} jurisdiction does not have a courtroom.");
            return;
        }

        string targetText = ss.PopSpeech();
        ICharacter target = actor.TargetActor(targetText);
        List<ICharacter> remandPrisoners = jurisdiction.RoomLocations
                                                       .SelectMany(x => x.Characters)
                                                       .Where(x => x.AffectedBy<AwaitingSentencing>(jurisdiction))
                                                       .ToList();
        target ??= remandPrisoners.GetFromItemListByKeywordIncludingNames(targetText, actor);
        if (target is null)
        {
            actor.OutputHandler.Send($"There is no remand prisoner or present defendant like {targetText.ColourCommand()} in the {jurisdiction.Name.ColourName()} jurisdiction.");
            return;
        }

        TrySummonManualTrial(actor, target, jurisdiction, 0, out var refusal);
        if (refusal.Length != 0) actor.OutputHandler.Send(refusal);
    }

    internal static bool TrySummonManualTrial(ICharacter actor, ICharacter target, ILegalAuthority jurisdiction,
        long presidingInstance, out string refusal)
    {
        refusal = string.Empty;
        if (MunicipalService.ControlsJustice(actor.Gameworld, jurisdiction))
        {
            refusal = "Use municipal justice claim <crime id> to take a municipal hearing.";
            return false;
        }
        if (actor.Location is null || jurisdiction.CourtLocation != actor.Location ||
            !CanManuallyJudge(actor, target, jurisdiction, out refusal))
        {
            if (refusal.Length == 0) refusal = "You are not at the court that hears this case.";
            return false;
        }
        if (target == actor)
        {
            refusal = "You cannot summon yourself to trial.";
            return false;
        }

        if (target.IdentityIsObscuredTo(actor))
        {
            refusal = $"You aren't sure who {target.HowSeen(actor)} is, so you can't summon them to trial.";
            return false;
        }

        List<ICrime> crimes = jurisdiction.KnownCrimesForIndividual(target)
                                          .OrderBy(x => x.RealTimeOfCrime)
                                          .ToList();
        if (crimes.Any(DocumentaryRegistry.ManualOnly) && !DocumentaryRegistry.HumanJudge(actor))
        {
            refusal = "A documentary charge requires a magistrate to preside in person.";
            return false;
        }
        if (!crimes.Any())
        {
            refusal = $"{target.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreCanSee)} has no known unfinalised crimes in the {jurisdiction.Name.ColourName()} jurisdiction.";
            return false;
        }

        if (target.AffectedBy<OnBail>(jurisdiction))
        {
            refusal = $"{target.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreCanSee)} is currently on bail and must return to custody before they can be summoned to trial.";
            return false;
        }

        if (!target.ColocatedWith(actor) && !(jurisdiction.IsInRemandRoom(target) && target.AffectedBy<AwaitingSentencing>(jurisdiction)))
        {
            refusal = $"{target.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreCanSee)} is not present in court or held on remand in this jurisdiction.";
            return false;
        }

        if (target.AffectedBy<OnTrial>())
        {
            refusal = $"{target.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreCanSee)} is already on trial.";
            return false;
        }

        if (jurisdiction.CourtLocation.Characters.Any(x => x.EffectsOfType<OnTrial>(y => y.LegalAuthority == jurisdiction).Any()))
        {
            refusal = $"The {jurisdiction.Name.ColourName()} court is already hearing a trial.";
            return false;
        }

        target.RemoveAllEffects<AwaitingSentencing>(x => x.LegalAuthority == jurisdiction, true);
        target.RemoveAllEffects<InCustodyOfEnforcer>(x => x.LegalAuthority == jurisdiction, true);

        if (target.Location == jurisdiction.CourtLocation)
        {
            target.AddEffect(new OnTrial(target, jurisdiction, DateTime.UtcNow, crimes, manualTrial: true) { PresidingInstance = presidingInstance });
			jurisdiction.NotifyTrialStarted(target);
            actor.OutputHandler.Handle(new QuickEmote("@ call|calls $1 before the court to answer the charges.", actor, actor, target));
            return true;
        }

        target.OutputHandler.Handle(new EmoteOutput(
            new Emote(actor.Gameworld.GetStaticString("FetchCriminalForTrialEmoteCell"), target, target),
            flags: OutputFlags.SuppressSource));
        target.OutputHandler.Send(new EmoteOutput(
            new Emote(actor.Gameworld.GetStaticString("FetchCriminalForTrialEmoteSelf"), target, target)));
        target.Movement?.CancelForMoverOnly(target);
        target.RemoveAllEffects(x => x.IsEffectType<IActionEffect>());
        target.Location.Leave(target);
        target.RoomLayer = RoomLayer.GroundLevel;
        jurisdiction.CourtLocation.Enter(target);
        target.AddEffect(new OnTrial(target, jurisdiction, DateTime.UtcNow, crimes, manualTrial: true) { PresidingInstance = presidingInstance });
		jurisdiction.NotifyTrialStarted(target);
        target.Body.Look(true);
        target.OutputHandler.Handle(new EmoteOutput(
            new Emote(actor.Gameworld.GetStaticString("FetchCriminalForTrialEmoteCourt"), target, target),
            flags: OutputFlags.SuppressSource));
        return true;
    }

    private static string DescribeTrialPlea(OnTrial trial, ICrime crime)
    {
        if (trial.ManualTrial && trial.PresidingInstance == 0)
        {
            return "N/A".Colour(Telnet.Yellow);
        }

        if (trial.PresidingInstance > 0 && trial.Phase > TrialPhase.Plea && !trial.HasPleaBeenEntered(crime)) return "No plea";
        if (!trial.HasPleaBeenEntered(crime))
        {
            return trial.CurrentPleaCrime == crime ? "Awaiting Plea".ColourCommand() : "Pending".Colour(Telnet.Yellow);
        }

        return trial.Pleas[crime] ? "Guilty".Colour(Telnet.Red) : "Not Guilty".Colour(Telnet.Green);
    }

    private static string DescribeTrialArgumentQuality(OnTrial trial, ICrime crime, bool defense)
    {
        if (trial.ManualTrial && trial.PresidingInstance == 0)
        {
            return "Roleplayed".ColourName();
        }

        CheckOutcome result = defense
            ? trial.GetResultDefense(crime)[crime.DefenseDifficulty]
            : trial.GetResultProsecution(crime)[crime.ProsecutionDifficulty];

        if (result.Outcome == Outcome.NotTested)
        {
            return "Pending".Colour(Telnet.Yellow);
        }

        return result.IsAbjectFailure ? "Abject Failure".Colour(Telnet.BoldMagenta) : result.Outcome.DescribeColour();
    }

    private static string DescribeTrialVerdict(OnTrial trial, ICrime crime)
    {
        if (!trial.HasVerdictBeenAnnounced(crime))
        {
            return "Pending".Colour(Telnet.Yellow);
        }

        return (trial.ManualTrial ? crime.HasBeenConvicted || trial.HasGuiltyFinding(crime) : trial.Punishments.ContainsKey(crime))
            ? "Guilty".Colour(Telnet.Red)
            : "Not Guilty".Colour(Telnet.Green);
    }

    private static string DescribeTrialSentence(OnTrial trial, ICrime crime, ICharacter actor)
    {
        if (!trial.HasVerdictBeenAnnounced(crime))
        {
            return "Pending".Colour(Telnet.Yellow);
        }

        if (trial.ManualTrial)
        {
            if (trial.HasGuiltyFinding(crime) && !crime.HasBeenFinalised) return "Awaiting sentence".ColourCommand();
            return crime.HasBeenConvicted ? crime.DescribePunishment(actor) : "None".Colour(Telnet.Green);
        }

        if (!trial.Punishments.TryGetValue(crime, out PunishmentResult punishment))
        {
            return "None".Colour(Telnet.Green);
        }

        if (!trial.HasSentenceBeenAnnounced(crime))
        {
            return "Pending".Colour(Telnet.Yellow);
        }

        string description = punishment.Describe(actor, trial.LegalAuthority);
        return string.IsNullOrWhiteSpace(description.StripANSIColour()) ? "No punishment".Colour(Telnet.Green) : description;
    }

    private static PunishmentResult ManualCrimePunishmentResult(ICrime crime)
    {
        return new PunishmentResult
        {
            Execution = crime.ExecutionPunishment,
            Fine = crime.FineRecorded,
            CustodialSentence = crime.CustodialSentenceLength,
            GoodBehaviourBondLength = crime.GoodBehaviourBond
        };
    }

    private static IEnumerable<PunishmentResult> RevealedTrialPunishments(OnTrial trial)
    {
        if (trial.ManualTrial)
        {
            return trial.Crimes
                        .Where(x => x.HasBeenFinalised && x.HasBeenConvicted)
                        .Select(ManualCrimePunishmentResult);
        }

        return trial.Punishments
                    .Where(x => trial.HasSentenceBeenAnnounced(x.Key))
                    .Select(x => x.Value);
    }

    private static bool HasPendingTrialSentences(OnTrial trial)
    {
        if (trial.ManualTrial)
        {
            return trial.Crimes.Any(x => !x.HasBeenFinalised);
        }

        return trial.Punishments.Any(x => !trial.HasSentenceBeenAnnounced(x.Key));
    }

    private static void AppendTrialProgressTable(StringBuilder sb, ICharacter actor, OnTrial trial)
    {
		if (!trial.ManualTrial && trial.Phase < TrialPhase.Charges) return;
        List<string> headers = ["#", "Charge"];
        bool showPlea = trial.ManualTrial || trial.Phase >= TrialPhase.Plea;
        bool showArguments = trial.ManualTrial || trial.Phase >= TrialPhase.Case;
        bool showVerdict = trial.ManualTrial || trial.Phase >= TrialPhase.Verdict;
        bool showSentence = trial.ManualTrial || trial.Phase >= TrialPhase.Sentencing;

        if (showPlea)
        {
            headers.Add("Plea");
        }

        if (showArguments)
        {
            headers.Add("Prosecution");
            headers.Add("Defense");
        }

        if (showVerdict)
        {
            headers.Add("Verdict");
        }

        if (showSentence)
        {
            headers.Add("Sentence");
        }

        List<List<string>> rows = new();
        foreach (ICrime crime in trial.Crimes)
        {
            List<string> row =
            [
                trial.ChargeNumber(crime).ToStringN0(actor),
                crime.Name.ColourName()
            ];

            if (showPlea)
            {
                row.Add(DescribeTrialPlea(trial, crime));
            }

            if (showArguments)
            {
                row.Add(DescribeTrialArgumentQuality(trial, crime, false));
                row.Add(DescribeTrialArgumentQuality(trial, crime, true));
            }

            if (showVerdict)
            {
                row.Add(DescribeTrialVerdict(trial, crime));
            }

            if (showSentence)
            {
                row.Add(DescribeTrialSentence(trial, crime, actor));
            }

            rows.Add(row);
        }

        sb.AppendLine(StringUtilities.GetTextTable(rows, headers, actor, Telnet.BoldOrange, truncatableColumnIndex: 1));
    }

    private static void AppendTrialConsolidatedSentence(StringBuilder sb, ICharacter actor, OnTrial trial)
    {
        if (!trial.ManualTrial && trial.Phase < TrialPhase.Sentencing)
        {
            return;
        }

        List<PunishmentResult> punishments = RevealedTrialPunishments(trial).ToList();
        bool pending = HasPendingTrialSentences(trial);

        sb.AppendLine();
        if (punishments.Count == 0)
        {
            sb.AppendLine(pending
                ? "Consolidated Sentence: no sentences have been announced yet.".Colour(Telnet.Yellow)
                : "Consolidated Sentence: no sentence.".Colour(Telnet.Green));
            return;
        }

        PunishmentResult result = punishments.Aggregate(new PunishmentResult(), (current, punishment) => current + punishment);
        string description = result.Describe(actor, trial.LegalAuthority);
        if (string.IsNullOrWhiteSpace(description.StripANSIColour()))
        {
            description = "no punishment".Colour(Telnet.Green);
        }

        sb.AppendLine($"Consolidated Sentence{(pending ? " So Far" : "")}: {description}");
    }

    [PlayerCommand("Trial", "trial")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("trial", @"The #3trial#0 command will show you details about any trial currently taking place in your location. Judges can also view the trial docket for their jurisdictions and summon remand prisoners to court for PC-held trials.

The syntax is as follows:

	#3trial#0 - view the active trial in your current location
	#3trial docket [jurisdiction]#0 - view people awaiting trial, their charges and prior convictions
	#3trial summon <target>#0 - summon a remand prisoner to court for a PC-held trial", AutoHelp.HelpArg)]
    protected static void Trial(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (!ss.IsFinished)
        {
            string command = ss.PopForSwitch();
            switch (command)
            {
                case "docket":
                case "list":
                    TrialDocket(actor, ss);
                    return;
                case "summon":
                case "call":
                    TrialSummon(actor, ss);
                    return;
                default:
                    actor.OutputHandler.Send("Do you want to view the trial #3docket#0 or #3summon#0 someone to trial?".SubstituteANSIColour());
                    return;
            }
        }

        List<ICharacter> localCharacters = actor.Location
                                                .CharactersInImmediateVicinity(actor)
                                                .ToList();
        OnTrial trial = localCharacters
                        .SelectNotNull(x => x.EffectsOfType<OnTrial>().FirstOrDefault())
                        .FirstOrDefault();
        if (trial is null)
        {
            actor.OutputHandler.Send("There aren't currently any trials going on at your location.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine("Trial in Progress".GetLineWithTitleInner(actor, Telnet.BoldOrange, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine($"Defendant: {trial.Owner.HowSeen(actor)}");
        ICharacter judge = localCharacters
                         .FirstOrDefault(x =>
                             x.EffectsOfType<PatrolMemberEffect>()
                              .Any(y =>
                                  y.Patrol.LegalAuthority == trial.LegalAuthority &&
                                  y.Patrol.PatrolStrategy.Name == "Judge"
                                  )
                              );
        sb.AppendLine($"Judge: {(trial.PresidingInstance > 0 ? localCharacters.FirstOrDefault(x => x.InstanceId == trial.PresidingInstance)?.HowSeen(actor) ?? "Manual hearing" : trial.ManualTrial ? "PC-held trial".ColourName() : judge?.HowSeen(actor) ?? "Unknown".ColourError())}");
        sb.AppendLine($"Prosecutor: {trial.Prosecutor?.HowSeen(actor) ?? "Unknown".ColourError()}");
        sb.AppendLine($"Defense Lawyer: {trial.Defender?.HowSeen(actor) ?? "Unknown".ColourError()}");
        sb.AppendLine($"Trial Phase: {trial.Phase.DescribeEnum(true).ColourValue()}");
        sb.AppendLine();
        AppendTrialProgressTable(sb, actor, trial);
        AppendTrialConsolidatedSentence(sb, actor, trial);
        actor.OutputHandler.Send(sb.ToString());
    }
}
