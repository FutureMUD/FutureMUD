using MudSharp.Celestial;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.Models;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DatabaseSeeder.Seeders;

public partial class LawSeeder : IFoundationSeeder, ISeederAnswerNormalizer
{
    private static readonly string[] StockAuthorityMarkers =
    [
        "Enforcer",
        "Witness",
        "Assault"
    ];

    public FuturemudDatabaseContext Context { get; private set; } = null!;
    public IReadOnlyDictionary<string, string> QuestionAnswers { get; private set; } = null!;
    public string AuthorityName { get; private set; } = null!;
    public LegalAuthority Authority { get; private set; } = null!;
    public IReadOnlyDictionary<string, LegalClass> Classes { get; private set; } = null!;
    public Dictionary<string, FutureProg> ProgLookup { get; } = new();

    public IEnumerable<(string Id, string Question,
        Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
        Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> SeederQuestions =>
        new List<(string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool>
            Filter, Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)>
        {
            ("name", @"What name do you want to give to this enforcement authority?: ", (context, answers) => true,
                (answer, context) =>
                {
                    if (string.IsNullOrWhiteSpace(answer)) { return (false, "You must give a name to the enforcement authority."); } return (true, string.Empty);
                }),
			("existing",
				@"This authority exists. Preview reports risks and proposed changes without writing them.
Repair only adjusts safety flags on unchanged laws with a recorded stock baseline.
Custom or unverified laws, offices, programs and court settings are preserved.
Choose #3preview#F or #3repair#F. Preview before choosing repair. ",
				(context, answers) => !IsNewAuthority(context, answers),
				(answer, _) => answer.EqualToAny("preview", "repair")
					? (true, string.Empty) : (false, "Choose preview or repair.")),
			("currency", "Which currency should this court use for fines? Enter an ID, name or unique prefix. ",
				IsNewAuthority, (answer, context) => ResolveCurrency(context, answer) is null
					? (false, "Enter an existing currency ID, name or unambiguous prefix.")
					: (true, string.Empty)),
            ("createai", @"Would you like to create a set of generic AI for enforcers to go with this legal authority?

Please answer #3yes#F or #3no#F: ", IsNewAuthority,
                (answer, context) =>
                {
                    if (!answer.EqualToAny("yes", "y", "no", "n")) { return (false, "Please choose yes or no."); } return (true, string.Empty);
                }),
            ("separatepowers",
                @"Would you like to separate the power to accuse someone of a crime and arrest them from the power to convict or pardon a person of a crime?

For example, if you select yes, there will be separate 'police' and 'judge' enforcement roles created. Otherwise, they will be the same.

Please answer #3yes#F or #3no#F: ", IsNewAuthority,
                (answer, context) =>
                {
                    if (!answer.EqualToAny("yes", "y", "no", "n")) { return (false, "Please choose yes or no."); } return (true, string.Empty);
                }),
            ("punishmentlevel",
				@"Choose the initial punishment scheme. All include a non-capital sentence.
#BTiered#F - fines when offenders outrank victims
#BWeregild#F - financial penalties in place of prison
#BWestern#F - fines and prison terms
#BLiberal#F - fines and prison terms with no option for capital sentences
#BTheocracy#F - western penalties with a separate choice of religious laws

Religious offences, execution and lethal arrest each have separate settings.
What is your choice? ", IsNewAuthority,
                (answer, context) =>
                {
                    if (!answer.EqualToAny("tiered", "weregild", "western", "liberal", "theocracy")) { return (false, $"The option '{answer.ToLowerInvariant()}' is not a valid selection."); } return (true, string.Empty);
                }),
            ("classes",
                @"The legal system is driven by the concept of legal classes. All beings must be placed into exactly one legal class, and this legal class determines what crimes someone can commit or be a victim of.

Each of the following legal classes can be created by this seeder:

#BImmune#F - none of the crimes will be able to be commited by this class
#BSovereign#F - only a very limited set of crimes and very restricted enforcement
#BNoble#F - different crimes against lower classes, restricted enforcement
#BOfficer#F - a military officer, with military-specific crimes
#BSoldier#F - a non-officer soldier, with military-specific crimes
#BEnforcer#F - a separate legal class for enforcers, different penalties for crimes against
#BCitizen#F - a standard legal class for regular folk
#BNon-Citizen#F - a lower legal class than citizen
#BSlave#F - someone with very few rights and punishments for others are about fines
#BPet#F - animals with enhanced rights, like domestic pets and higher order animals
#BFelon#F - a felon is someone who has previously been convicted of a serious crime
#BCriminal#F - criminals are people who are currently serving a custodial sentence or held in remand
#BOther#F - everything else - robots, wildlife, aliens...

#3Note: You can rename and customise these. They are just examples, try to pick the ones that are closest to what you want#0

Please enter the classes that you want to be created, separated by spaces. The #BOther#F option is always required and so is included by default.

What is your choice? ", IsNewAuthority,
                (text, context) =>
                {
                    string[] split = text.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string item in split) { switch (item.ToLowerInvariant())
                        {
                            case "immune":
                            case "sovereign":
                            case "noble":
                            case "enforcer":
                            case "citizen":
                            case "non-citizen":
                            case "noncitizen":
                            case "slave":
                            case "criminal":
                            case "felon":
                            case "pet":
                            case "soldier":
                            case "officer":
                                continue;
                            case "other":
                                return (false,
                                    "The option 'other' is included implicitly, you can not explicitly include it.");
                            default:
                                return (false,
                                    $"The option '{item.ToLowerInvariant()}' is not a valid legal class selection.");
                        } } return (true, string.Empty);
                }
            ),
            ("religiouslaws", @"Would you like to include religious laws, for example apostasy, blasphemy, etc?

Please answer #3yes#F or #3no#F: ", IsNewAuthority,
                (answer, context) =>
                {
                    if (!answer.EqualToAny("yes", "y", "no", "n")) { return (false, "Please choose yes or no."); } return (true, string.Empty);
                }),
			("attemptedmurder",
				"Include a manual attempted murder charge? Intent must be established separately. Choose #3yes#F or #3no#F. ",
				IsNewAuthority, (answer, _) => answer.EqualToAny("yes", "y", "no", "n")
					? (true, string.Empty) : (false, "Choose yes or no.")),
			("capitaloffences",
				"Which offences should also allow execution? An automatic judge can impose ALL listed punishments. " +
				"Keep automatic sentencing off for discretionary sentences. " + OffencePrompt,
				(context, answers) => IsNewAuthority(context, answers) && !answers["punishmentlevel"].EqualTo("liberal"),
				ValidateOffences),
			("lethalforce",
				"Which offences should allow lethal force after an arrest warning, regardless of sentence? " + OffencePrompt,
				IsNewAuthority, ValidateOffences),
            ("penaltyunits",
                @"All punishments with fines will have an initial value that is determined by a value you specify called penalty units.

You must enter a numerical value, which is tied to the currency you chose. Assuming you used a currency from the seeder, here are some examples below to help you decide on a value:

#BDollars#F: 1 = 1 cent, 100 = 1 dollar
#BPounds#F: 1 = 1 farthing, 4 = 1 penny, 48 = 1 shilling, 960 = 1 pound
#BFantasy#F: 1 = 1 brass, 10 = 1 copper, 100 = 1 silver, 1000 = 1 gold, 10000 = 1 platinum
#BRoman#F: 1 = 1 uncia, 12 = 1 asarius, 48 = 1 sestertius, 192 = 1 denarius, 4800 = 1 aureus
#BBits#F: The number you enter corresponds 1:1 with the bits
#BGondor#F: 1 = 1 farthing, 4 = 1 penny, 400 = 1 crown

The number that you enter will be multiplied by various amounts between 1 and 100 to arrive at the final fine. 

As an example, the fine for trespassing is going to be #51 * units#0 whereas manslaughter might be #510 * units#0 and treason could run as high as #550 * units#0.

Please enter your penalty unit: ", IsNewAuthority,
                (answer, context) =>
                {
                    if (!uint.TryParse(answer, out var units) || units == 0) { return (false, "Please enter a positive integer."); } return (true, string.Empty);
                })
        };

    public ShouldSeedResult ShouldSeedData(FuturemudDatabaseContext context)
    {
        if (!context.Accounts.Any() || !context.Currencies.Any())
        {
            return ShouldSeedResult.PrerequisitesNotMet;
        }

        return SeederRepeatabilityHelper.ClassifyByPresence(
        [
            .. StockAuthorityMarkers.Select(marker =>
                context.LegalClasses.Any(x => x.Name == marker) ||
                context.EnforcementAuthorities.Any(x => x.Name == marker) ||
                context.Laws.Any(x => x.Name == marker))
        ]);
    }

    private FutureProg EnsureLawProg(
        string functionName,
        string comment,
        ProgVariableTypes returnType,
        string text,
        params (ProgVariableTypes Type, string Name)[] parameters)
    {
        FutureProg prog = SeederRepeatabilityHelper.EnsureProg(
            Context,
            UniqueName(functionName, _progNames, $"Court{Authority.Id}"),
            "Law",
            AuthorityName.CollapseString(),
            returnType,
            comment,
            text,
            false,
            false,
            FutureProgStaticType.NotStatic,
            parameters);
        return prog;
    }

    private FutureProg EnsureAiProg(
        string functionName,
        string comment,
        ProgVariableTypes returnType,
        string text,
        params (ProgVariableTypes Type, string Name)[] parameters)
    {
        return SeederRepeatabilityHelper.EnsureProg(
            Context,
            UniqueName(functionName, _progNames, $"Court{Authority.Id}"),
            "AI",
            "Law",
            returnType,
            comment,
            text,
            false,
            false,
            FutureProgStaticType.NotStatic,
            parameters);
    }

    private ArtificialIntelligence EnsureArtificialIntelligence(string name, string type, string definition)
    {
		var ai = new ArtificialIntelligence { Name = UniqueName(name, _aiNames, $"Court{Authority.Id}") };
		Context.ArtificialIntelligences.Add(ai);
        ai.Type = type;
        ai.Definition = definition;
        return ai;
    }

    private static string NormalizeClassKey(string value)
    {
        return value.ToLowerInvariant() switch
        {
            "non-citizen" => "noncitizen",
            _ => value.ToLowerInvariant()
        };
    }

    private string BuildLawApplicabilityProgName(string lawName, string variantKey)
    {
        return $"LawApplies{AuthorityName.CollapseString()}{lawName.CollapseString()}{variantKey.CollapseString()}";
    }

    private FutureProg EnsureLawApplicabilityProg(string lawName, string variantKey, string comment, string text)
    {
        return EnsureLawProg(
            BuildLawApplicabilityProgName(lawName, variantKey),
            comment,
            ProgVariableTypes.Boolean,
            text,
            (ProgVariableTypes.Character, "criminal"),
            (ProgVariableTypes.Character, "victim"),
            (ProgVariableTypes.Item, "item"),
            (ProgVariableTypes.Number, "lawId"),
            (ProgVariableTypes.Text, "crimeName"));
    }

    private string BuildTierComparisonText(bool offenderOutranksVictim)
    {
        var text = new System.Text.StringBuilder($@"if (isnull(@victim))
  return false
end if
var offenderClass = GetLegalClass(@criminal, ToLegalAuthority({Authority.Id}))
var victimClass = GetLegalClass(@victim, ToLegalAuthority({Authority.Id}))
if (isnull(@offenderClass) or isnull(@victimClass))
  return {(offenderOutranksVictim ? "false" : "true")}
end if
var offenderRank = @offenderClass.Priority
var victimRank = @victimClass.Priority
");
		// Membership priority must select these classes ahead of Citizen. Their social
		// position in stock tiered laws is below Slave and above Pet/Other instead.
		foreach (var (classKey, rank) in new[] { ("felon", 20), ("criminal", 19) })
		{
			if (!Classes.TryGetValue(classKey, out var legalClass)) continue;
			foreach (var side in new[] { "offender", "victim" })
			{
				text.AppendLine($@"if (@{side}Class.Id == {legalClass.Id})
  {side}Rank = {rank}
end if");
			}
		}
		text.Append($@"if (@offenderRank > @victimRank)
  return {(offenderOutranksVictim ? "true" : "false")}
end if
return {(offenderOutranksVictim ? "false" : "true")}");
		return text.ToString();
    }

    private static bool IsTieredVictimBasedCrime(CrimeTypes crime)
    {
        return crime switch
        {
            CrimeTypes.Assault => true,
            CrimeTypes.AssaultWithADeadlyWeapon => true,
            CrimeTypes.Battery => true,
            CrimeTypes.AttemptedMurder => true,
            CrimeTypes.Murder => true,
            CrimeTypes.Manslaughter => true,
            CrimeTypes.Torture => true,
            CrimeTypes.GreviousBodilyHarm => true,
            CrimeTypes.Mayhem => true,
            CrimeTypes.Theft => true,
            CrimeTypes.Fraud => true,
            CrimeTypes.Forgery => true,
            CrimeTypes.Racketeering => true,
            CrimeTypes.CartelCollusion => true,
            CrimeTypes.UnauthorisedDealing => true,
            CrimeTypes.Embezzlement => true,
            CrimeTypes.PossessingStolenGoods => true,
            CrimeTypes.Vandalism => true,
            CrimeTypes.BreakAndEnter => true,
            CrimeTypes.DestructionOfProperty => true,
            CrimeTypes.Arson => true,
            CrimeTypes.Negligence => true,
            CrimeTypes.Libel => true,
            CrimeTypes.Slander => true,
            CrimeTypes.Intimidation => true,
            CrimeTypes.Blackmail => true,
            CrimeTypes.Extortion => true,
            CrimeTypes.Harassment => true,
            CrimeTypes.Bribery => true,
            CrimeTypes.Tyranny => true,
            CrimeTypes.Rape => true,
            CrimeTypes.SexualAssault => true,
            CrimeTypes.Kidnapping => true,
            CrimeTypes.Slavery => true,
            CrimeTypes.AnimalCruelty => true,
            CrimeTypes.Adultery => true,
            CrimeTypes.Sodomy => true,
            CrimeTypes.Fornication => true,
            CrimeTypes.Prostitution => true,
            _ => false
        };
    }

    private LegalClass EnsureLegalClass(
        string name,
        int priority,
        bool canBeDetained,
        FutureProg membershipProg)
    {
        LegalClass legalClass = SeederRepeatabilityHelper.EnsureEntity(
            Context.LegalClasses,
            x => x.LegalAuthorityId == Authority.Id && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase),
            x => x.LegalAuthorityId == Authority.Id,
            () =>
            {
                LegalClass created = new();
                Context.LegalClasses.Add(created);
                return created;
            });

        legalClass.Name = name;
        legalClass.LegalAuthority = Authority;
        legalClass.MembershipProg = membershipProg;
        legalClass.CanBeDetainedUntilFinesPaid = canBeDetained;
        legalClass.LegalClassPriority = priority;
        return legalClass;
    }

    private EnforcementAuthority EnsureEnforcementAuthority(
        string name,
        bool canAccuse,
        bool canForgive,
        bool canConvict,
        int priority,
        FutureProg filterProg)
    {
        EnforcementAuthority authority = SeederRepeatabilityHelper.EnsureEntity(
            Context.EnforcementAuthorities,
            x => x.LegalAuthorityId == Authority.Id && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase),
            x => x.LegalAuthorityId == Authority.Id,
            () =>
            {
                EnforcementAuthority created = new();
                Context.EnforcementAuthorities.Add(created);
                return created;
            });

        authority.Name = name;
        authority.LegalAuthority = Authority;
        authority.CanAccuse = canAccuse;
        authority.CanForgive = canForgive;
        authority.CanConvict = canConvict;
        authority.Priority = priority;
        authority.FilterProg = filterProg;

        foreach (EnforcementAuthoritiesArrestableLegalClasses? existing in authority.EnforcementAuthoritiesArrestableLegalClasses.ToList())
        {
            Context.Remove(existing);
        }

        foreach (EnforcementAuthoritiesAccusableClasses? existing in authority.EnforcementAuthoritiesAccusableClasses.ToList())
        {
            Context.Remove(existing);
        }

        return authority;
    }

    public bool SafeToRunMoreThanOnce => true;
    public int SortOrder => 5000;
    public string Name => "Law Seeder";
    public string Tagline => "Sets up Legal Enforcement, Laws, and some related AI.";

    public string FullDescription =>
        "Create a new court with laws, classes, enforcement roles and optional AI. Choose an existing court to preview or explicitly repair unchanged stock safety settings without reinstalling it.";

    public string SeedData(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> questionAnswers)
    {
        Context = context;
        QuestionAnswers = questionAnswers;
		AuthorityName = questionAnswers["name"].Trim();
		ProgLookup.Clear();
		using var transaction = context.Database.BeginTransaction();
		var matches = ExistingAuthorities(context, AuthorityName);
		_reviewingAuthority = matches.Count > 0;
		if (matches.Count > 1)
		{
			return "Ambiguous legal authority name. No changes made.";
		}

		if (matches.Count == 1)
		{
			Authority = matches.Single();
			var report = ReviewExisting(questionAnswers.GetValueOrDefault("existing", "preview").EqualTo("repair"));
			transaction.Commit();
			return report;
		}

		if (questionAnswers.GetValueOrDefault("existing")?.EqualTo("repair") == true)
		{
			throw new InvalidOperationException("That authority no longer exists. Nothing was repaired.");
		}

		var currency = ResolveCurrency(context, questionAnswers["currency"])
			?? throw new ApplicationException("Select one existing currency by name, unique prefix or ID.");
		_capitalOffences = ParseOffences(questionAnswers.GetValueOrDefault("capitaloffences", "none"));
		_lethalForce = ParseOffences(questionAnswers.GetValueOrDefault("lethalforce", "none"));
		if (_capitalOffences.Count > 0 && questionAnswers["punishmentlevel"].EqualTo("liberal"))
		{
			throw new ArgumentException("The liberal theme excludes execution.");
		}

		var authority = new LegalAuthority();
		context.LegalAuthorities.Add(authority);
        authority.Name = AuthorityName;
        authority.CurrencyId = currency.Id;
        authority.AutomaticallyConvict = false;
        authority.AutomaticConvictionTime = 60 * 60 * 24;
        authority.PlayersKnowTheirCrimes = true;
        context.SaveChanges();
        Authority = authority;
		_witnessNames = context.WitnessProfiles.Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
		_progNames = context.FutureProgs.Select(x => x.FunctionName).ToHashSet(StringComparer.OrdinalIgnoreCase);
		_aiNames = context.ArtificialIntelligences.Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        #region Progs

        FutureProg onreleaseprog = EnsureLawProg(
            $"OnRelease{AuthorityName.CollapseString()}",
            "Executed when a character is released from prison or custody",
            ProgVariableTypes.Void,
            string.Empty,
            (ProgVariableTypes.Character, "ch"));
        authority.OnReleaseProg = onreleaseprog;
        ProgLookup["onrelease"] = onreleaseprog;

        FutureProg onholdprog = EnsureLawProg(
            $"OnIncarcerate{AuthorityName.CollapseString()}",
            "Executed when a character is incarcerated (held in custody)",
            ProgVariableTypes.Void,
            string.Empty,
            (ProgVariableTypes.Character, "ch"));
        authority.OnHoldProg = onholdprog;
        ProgLookup["onhold"] = onholdprog;

        FutureProg onimprisonprog = EnsureLawProg(
            $"OnImprison{AuthorityName.CollapseString()}",
            "Executed when a character is sentenced to a prison term",
            ProgVariableTypes.Void,
            string.Empty,
            (ProgVariableTypes.Character, "ch"));
        authority.OnImprisonProg = onimprisonprog;
        ProgLookup["onimprison"] = onimprisonprog;

        FutureProg bailprog = EnsureLawProg(
            $"BailCalculation{AuthorityName.CollapseString()}",
            "Determines the bail payment for a particular crime",
            ProgVariableTypes.Number,
            @"// This is an example of how you could split up your bail amounts
if (@crime.ismajorcrime)
  return 0
end if
if (@crime.isviolentcrime)
  return 0
end if
if (@crime.ismoralcrime)
  return 0
end if
			return 0",
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Crime, "crime"));
        authority.BailCalculationProg = bailprog;
        context.SaveChanges();
        ProgLookup["bail"] = bailprog;

        FutureProg isongoodbehaviourprog = EnsureLawProg(
            $"IsOnGoodBehaviour{AuthorityName.CollapseString()}",
            "True if a character has a good behaviour bond",
            ProgVariableTypes.Boolean,
            $"return OnGoodBehaviourBond(@ch, ToLegalAuthority({authority.Id}))",
            (ProgVariableTypes.Character, "ch"));
        ProgLookup["isgood"] = isongoodbehaviourprog;

        #endregion

        #region Legal Classes

        List<string> classNames = questionAnswers["classes"].Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizeClassKey)
            .Distinct()
            .ToList();
        classNames.Add("other");
        Dictionary<string, LegalClass> classes = new(StringComparer.OrdinalIgnoreCase);
        SetupClasses(classNames);

        #endregion

        #region Enforcement Classes

        SetupEnforcers();

        #endregion

        #region Witness Profiles

        SetupWitnesses();

        #endregion

        #region Laws

        SetupLaws();

        #endregion

        #region Artificial Intelligence

        if (questionAnswers["createai"].EqualToAny("yes", "y"))
        {
            SetupAI();
        }

        #endregion

        context.SaveChanges();
		RecordLawBaselines();
		context.SaveChanges();
		transaction.Commit();

        return "Successfully set up a legal authority.";
    }

    private void AddWitnessProfile(string name, double reliability, double baseReportChance,
        IEnumerable<TimeOfDay> activeTimes, IEnumerable<string> ignoreOffenders, IEnumerable<string> ignoreVictims)
    {
		name = UniqueName(name, _witnessNames, $" {Authority.Id}");
		var profile = new WitnessProfile();
		Context.WitnessProfiles.Add(profile);
        profile.Name = name;
        profile.MinimumSkillToDetermineBiases = 30;
        profile.MinimumSkillToDetermineTimeOfDay = 30;
        profile.ReportingReliability = reliability;
        profile.BaseReportingChanceMorning = baseReportChance * (activeTimes.Contains(TimeOfDay.Morning) ? 1 : 0.33);
        profile.BaseReportingChanceAfternoon = baseReportChance * (activeTimes.Contains(TimeOfDay.Afternoon) ? 1 : 0.33);
        profile.BaseReportingChanceDawn = baseReportChance * (activeTimes.Contains(TimeOfDay.Dawn) ? 1 : 0.33);
        profile.BaseReportingChanceDusk = baseReportChance * (activeTimes.Contains(TimeOfDay.Dusk) ? 1 : 0.33);
        profile.BaseReportingChanceNight = baseReportChance * (activeTimes.Contains(TimeOfDay.Night) ? 1 : 0.33);
        profile.IdentityKnownProg = EnsureLawProg(
            $"{name.CollapseString()}KnowsIdentity",
            "Determines if VNPC witnesses know the identity of a criminal or only their characteristics",
            ProgVariableTypes.Boolean,
            @"// You could consider checking a character's ethnicity, culture, merits, clan affiliations, skills, reputation (could be stored as a register variable) etc
return true",
            (ProgVariableTypes.Character, "criminal"));
        profile.ReportingMultiplierProg = EnsureLawProg(
            $"{name.CollapseString()}ReportMultiplier",
            "A multiplier to the base reporting chance for an individual",
            ProgVariableTypes.Number,
            @"// You could consider checking a character's ethnicity, culture, merits, clan affiliations, skills, reputation (could be stored as a register variable) etc
return 1.0",
            (ProgVariableTypes.Character, "criminal"),
            (ProgVariableTypes.Character, "victim"),
            (ProgVariableTypes.Crime, "crime"));

        profile.WitnessProfilesCooperatingAuthorities.Add(new WitnessProfilesCooperatingAuthorities
        { LegalAuthority = Authority, WitnessProfile = profile });
        foreach (string item in ignoreOffenders)
        {
            profile.WitnessProfilesIgnoredCriminalClasses.Add(new WitnessProfilesIgnoredCriminalClasses
            {
                LegalClass = Classes[item],
                WitnessProfile = profile
            });
        }

        foreach (string item in ignoreVictims)
        {
            profile.WitnessProfilesIgnoredVictimClasses.Add(new WitnessProfilesIgnoredVictimClasses
            {
                LegalClass = Classes[item],
                WitnessProfile = profile
            });
        }
    }

    private void SetupWitnesses()
    {
        AddWitnessProfile("Always Report Everything", 1.0, 1.0,
            new List<TimeOfDay>
                { TimeOfDay.Morning, TimeOfDay.Dawn, TimeOfDay.Afternoon, TimeOfDay.Dusk, TimeOfDay.Night },
            Enumerable.Empty<string>(), Enumerable.Empty<string>());

        AddWitnessProfile("Compliant Daytime Hours", 1.0, 0.75,
            new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon }, Enumerable.Empty<string>(),
            Enumerable.Empty<string>());
        AddWitnessProfile("Compliant Non-Night Hours", 1.0, 0.75,
            new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk },
            Enumerable.Empty<string>(), Enumerable.Empty<string>());
        AddWitnessProfile("Compliant Night Hours", 1.0, 0.75, new List<TimeOfDay> { TimeOfDay.Night },
            Enumerable.Empty<string>(), Enumerable.Empty<string>());
        AddWitnessProfile("Compliant Non-Day Hours", 1.0, 0.75,
            new List<TimeOfDay> { TimeOfDay.Night, TimeOfDay.Dawn, TimeOfDay.Dusk }, Enumerable.Empty<string>(),
            Enumerable.Empty<string>());
        AddWitnessProfile("Compliant All Hours", 1.0, 0.75,
            new List<TimeOfDay>
                { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk, TimeOfDay.Night },
            Enumerable.Empty<string>(), Enumerable.Empty<string>());

        AddWitnessProfile("Hesitant Daytime Hours", 1.0, 0.38,
            new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon }, Enumerable.Empty<string>(),
            Enumerable.Empty<string>());
        AddWitnessProfile("Hesitant Non-Night Hours", 1.0, 0.38,
            new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk },
            Enumerable.Empty<string>(), Enumerable.Empty<string>());
        AddWitnessProfile("Hesitant Night Hours", 1.0, 0.38, new List<TimeOfDay> { TimeOfDay.Night },
            Enumerable.Empty<string>(), Enumerable.Empty<string>());
        AddWitnessProfile("Hesitant Non-Day Hours", 1.0, 0.38,
            new List<TimeOfDay> { TimeOfDay.Night, TimeOfDay.Dawn, TimeOfDay.Dusk }, Enumerable.Empty<string>(),
            Enumerable.Empty<string>());
        AddWitnessProfile("Hesitant All Hours", 1.0, 0.75,
            new List<TimeOfDay>
                { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk, TimeOfDay.Night },
            Enumerable.Empty<string>(), Enumerable.Empty<string>());

        if (Classes.ContainsKey("noble"))
        {
            AddWitnessProfile("Noble Friendly Daytime Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon }, new[] { "noble" },
                Enumerable.Empty<string>());
            AddWitnessProfile("Noble Friendly Non-Night Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk },
                new[] { "noble" }, Enumerable.Empty<string>());
            AddWitnessProfile("Noble Friendly Night Hours", 1.0, 0.75, new List<TimeOfDay> { TimeOfDay.Night },
                new[] { "noble" }, Enumerable.Empty<string>());
            AddWitnessProfile("Noble Friendly Non-Day Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Night, TimeOfDay.Dawn, TimeOfDay.Dusk }, new[] { "noble" },
                Enumerable.Empty<string>());
            AddWitnessProfile("Noble Friendly All Hours", 1.0, 0.75,
                new List<TimeOfDay>
                    { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk, TimeOfDay.Night },
                new[] { "noble" }, Enumerable.Empty<string>());
        }

        if (Classes.ContainsKey("enforcer"))
        {
            AddWitnessProfile("Enforcer Friendly Daytime Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon }, new[] { "enforcer" },
                Enumerable.Empty<string>());
            AddWitnessProfile("Enforcer Friendly Non-Night Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk },
                new[] { "enforcer" }, Enumerable.Empty<string>());
            AddWitnessProfile("Enforcer Friendly Night Hours", 1.0, 0.75, new List<TimeOfDay> { TimeOfDay.Night },
                new[] { "enforcer" }, Enumerable.Empty<string>());
            AddWitnessProfile("Enforcer Friendly Non-Day Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Night, TimeOfDay.Dawn, TimeOfDay.Dusk }, new[] { "enforcer" },
                Enumerable.Empty<string>());
            AddWitnessProfile("Enforcer Friendly All Hours", 1.0, 0.75,
                new List<TimeOfDay>
                    { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk, TimeOfDay.Night },
                new[] { "enforcer" }, Enumerable.Empty<string>());
        }

        if (Classes.ContainsKey("slave"))
        {
            AddWitnessProfile("Ignore Slave Victims Daytime Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon }, Enumerable.Empty<string>(),
                new[] { "slave" });
            AddWitnessProfile("Ignore Slave Victims Non-Night Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk },
                Enumerable.Empty<string>(), new[] { "slave" });
            AddWitnessProfile("Ignore Slave Victims Night Hours", 1.0, 0.75, new List<TimeOfDay> { TimeOfDay.Night },
                Enumerable.Empty<string>(), new[] { "slave" });
            AddWitnessProfile("Ignore Slave Victims Non-Day Hours", 1.0, 0.75,
                new List<TimeOfDay> { TimeOfDay.Night, TimeOfDay.Dawn, TimeOfDay.Dusk }, Enumerable.Empty<string>(),
                new[] { "slave" });
            AddWitnessProfile("Ignore Slave Victims All Hours", 1.0, 0.75,
                new List<TimeOfDay>
                    { TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Dawn, TimeOfDay.Dusk, TimeOfDay.Night },
                new[] { "slave" }, Enumerable.Empty<string>());
        }

        Context.SaveChanges();
    }

    private void SetupAI()
    {
        FutureProg identifyProg = EnsureAiProg(
            $"IsIdentityKnown{AuthorityName.CollapseString()}",
            "Determines whether an enforcer or judge can tell a character's identity",
            ProgVariableTypes.Boolean,
            @"// You might consider things like how prominent a character is, whether they are disguised, merits/flaws etc
return true",
            (ProgVariableTypes.Character, "enforcer"),
            (ProgVariableTypes.Character, "criminal"));

        FutureProg warnEchoProg = EnsureAiProg(
            $"WarnEcho{AuthorityName.CollapseString()}",
            "A prog that is executed when the enforcer or judge needs to warn someone to surrender",
            ProgVariableTypes.Text,
            @"return ""yellat "" + BestKeyword(@enforcer, @criminal) + "" You are under arrest for the crime of "" + @crime.Name + ""! Your compliance is required. Do not resist.""",
            (ProgVariableTypes.Character, "enforcer"),
            (ProgVariableTypes.Character, "criminal"),
            (ProgVariableTypes.Crime, "crime"));

        FutureProg warnMoveProg = EnsureAiProg(
            $"WarnMoveEcho{AuthorityName.CollapseString()}",
            "A prog that is executed when the enforcer or judge needs to warn someone not to move away from the area",
            ProgVariableTypes.Text,
            @"return ""yellat "" + BestKeyword(@enforcer, @criminal) + "" You must immediately stop and surrender, or you will be resisting arrest!""",
            (ProgVariableTypes.Character, "enforcer"),
            (ProgVariableTypes.Character, "criminal"),
            (ProgVariableTypes.Crime, "crime"));

        FutureProg failToComplyProg = EnsureAiProg(
            $"FailComplyEcho{AuthorityName.CollapseString()}",
            "A prog that is executed when someone fails to comply with an enforcer or judge",
            ProgVariableTypes.Text,
            @"return ""tell "" + BestKeyword(@enforcer, @criminal) + "" Stop resisting arrest! You will be apprehended by force!""",
            (ProgVariableTypes.Character, "enforcer"),
            (ProgVariableTypes.Character, "criminal"),
            (ProgVariableTypes.Crime, "crime"));

        FutureProg throwInRoomProg = EnsureAiProg(
            $"ThrowInCellEcho{AuthorityName.CollapseString()}",
            "A prog that is executed when the enforcer or judge throws someone in a cell",
            ProgVariableTypes.Text,
            @"return ""tell "" + BestKeyword(@enforcer, @criminal) + "" You are being held in remand until a judge hears your case.\nemote opens up a cell door and throws ~"" + BestKeyword(@enforcer, @criminal) + "" into a cell.""",
            (ProgVariableTypes.Character, "enforcer"),
            (ProgVariableTypes.Character, "criminal"),
            (ProgVariableTypes.Crime, "crime"));

        FutureProg lawyerCanHireProg = EnsureAiProg(
            $"LawyerCanHireTemplate{AuthorityName.CollapseString()}",
            "Template prog that determines whether someone can hire this lawyer",
            ProgVariableTypes.Boolean,
            "return true",
            (ProgVariableTypes.Character, "hirer"),
            (ProgVariableTypes.Character, "lawyer"));

        FutureProg lawyerFeeProg = EnsureAiProg(
            $"LawyerFeeTemplate{AuthorityName.CollapseString()}",
            "Template prog that determines the fee for hiring this lawyer",
            ProgVariableTypes.Number,
            "return 0",
            (ProgVariableTypes.Character, "hirer"),
            (ProgVariableTypes.Character, "lawyer"));

        FutureProg lawyerHomeBaseProg = EnsureAiProg(
            $"LawyerHomeBaseTemplate{AuthorityName.CollapseString()}",
            "Template prog that determines where this lawyer goes when not practicing law",
            ProgVariableTypes.Location,
            @"return Null(""Location"")",
            (ProgVariableTypes.Character, "lawyer"));

        FutureProg lawyerBankAccountProg = EnsureAiProg(
            $"LawyerBankAccountTemplate{AuthorityName.CollapseString()}",
            "Template prog that determines which bank account this lawyer uses",
            ProgVariableTypes.BankAccount,
            @"return Null(""BankAccount"")",
            (ProgVariableTypes.Character, "lawyer"));

        Context.SaveChanges();

        EnsureArtificialIntelligence(
            $"Enforcer{AuthorityName.CollapseString()}",
            "Enforcer",
            $@"<Definition>
  <IdentityProg>{identifyProg.Id}</IdentityProg>
  <WarnEchoProg>{warnEchoProg.Id}</WarnEchoProg>
  <WarnStartMoveEchoProg>{warnMoveProg.Id}</WarnStartMoveEchoProg>
  <FailToComplyEchoProg>{failToComplyProg.Id}</FailToComplyEchoProg>
  <ThrowInPrisonEchoProg>{throwInRoomProg.Id}</ThrowInPrisonEchoProg>
</Definition>");

        EnsureArtificialIntelligence(
            $"Judge{AuthorityName.CollapseString()}",
            "Judge",
            $@"<Definition>
  <IdentityProg>{identifyProg.Id}</IdentityProg>
  <WarnEchoProg>{warnEchoProg.Id}</WarnEchoProg>
  <WarnStartMoveEchoProg>{warnMoveProg.Id}</WarnStartMoveEchoProg>
  <FailToComplyEchoProg>{failToComplyProg.Id}</FailToComplyEchoProg>
  <ThrowInPrisonEchoProg>{throwInRoomProg.Id}</ThrowInPrisonEchoProg>
  <IntroductionDelay>15</IntroductionDelay>
  <ChargesDelay>15</ChargesDelay>
  <PleaDelay>30</PleaDelay>
  <CaseDelayPerCrime>30</CaseDelayPerCrime>
  <ClosingArgumentDelay>30</ClosingArgumentDelay>
  <VerdictDelay>15</VerdictDelay>
  <SentencingDelay>15</SentencingDelay>
  <TrialIntroductionEmote><![CDATA[@ tell|tells $1, ""{4}, you stand accused of {6} {7}, being {5}. In this trial we will determine your guilt or innocence.""]]></TrialIntroductionEmote>
  <TrialChargesEmote><![CDATA[@ tell|tells $1, ""I will now proceed to read out the charges in order, and after each you can enter a plea of guilty or innocent.""]]></TrialChargesEmote>
  <TrialPleaEmote><![CDATA[@ ask|asks $1, ""The {10} charge is that on {8} you {9}. How do you plead?""]]></TrialPleaEmote>
  <TrialDefaultPleaEnteredEmote><![CDATA[@ declare|declares, ""By {2} silence, the defendant has entered a plea of guilty to the {10} charge.""]]></TrialDefaultPleaEnteredEmote>
  <TrialCaseEmote><![CDATA[@ say|says, ""I will now hear the cases of the prosecution and defense.""]]></TrialCaseEmote>
  <TrialClosingArgumentsEmote><![CDATA[@ say|says, ""Both parties will now give their closing arguments.""]]></TrialClosingArgumentsEmote>
  <TrialEndArgumentsEmote><![CDATA[@ say|says, ""I have heard enough. We are now ready to move on to the verdict. I will read the verdict for each crime in turn.""]]></TrialEndArgumentsEmote>
  <TrialVerdictGuiltyEmote><![CDATA[@ tell|tells $1, ""On the matter of the {10} charge, that on {8} you {9}, I judge you to be guilty.""]]></TrialVerdictGuiltyEmote>
  <TrialVerdictNotGuiltyEmote><![CDATA[@ tell|tells $1, ""On the matter of the {10} charge, that on {8} you {9}, I judge you to be not guilty.""]]></TrialVerdictNotGuiltyEmote>
  <TrialSentencingEmote><![CDATA[@ tell|tells $1, ""For the {10} crime, I sentence you to {11}.""]]></TrialSentencingEmote>
  <TrialEndFreeToGo><![CDATA[@ tell|tells $1, ""That concludes the trial. You are free to leave the court.""]]></TrialEndFreeToGo>
  <TrialEndRemandedIntoCustody><![CDATA[@ tell|tells $1, ""You will now begin your custodial sentence. Please remand the prisoner into custody.""]]></TrialEndRemandedIntoCustody>
  <TrialEndRemandedAwaitingExecution><![CDATA[@ tell|tells $1, ""You will now be returned to custody until the time of your execution.""]]></TrialEndRemandedAwaitingExecution>
</Definition>");

        EnsureArtificialIntelligence(
            $"Lawyer{AuthorityName.CollapseString()}",
            "Lawyer",
            $@"<Definition>
  <OpenDoors>true</OpenDoors>
  <UseKeys>true</UseKeys>
  <SmashLockedDoors>false</SmashLockedDoors>
  <CloseDoorsBehind>false</CloseDoorsBehind>
  <UseDoorguards>true</UseDoorguards>
  <MoveEvenIfObstructionInWay>true</MoveEvenIfObstructionInWay>
  <CanBeEngagedAsCourtAppointedLawyer>true</CanBeEngagedAsCourtAppointedLawyer>
  <CanBeHiredProg>{lawyerCanHireProg.Id}</CanBeHiredProg>
  <HomeBaseProg>{lawyerHomeBaseProg.Id}</HomeBaseProg>
  <BankAccountProg>{lawyerBankAccountProg.Id}</BankAccountProg>
  <FeeProg>{lawyerFeeProg.Id}</FeeProg>
</Definition>");

        Context.SaveChanges();
    }

    private void SetupEnforcers()
    {
        bool separatepowers = QuestionAnswers["separatepowers"].EqualToAny("y", "yes");
        FutureProg enforcerProg = EnsureLawProg(
            $"IsEnforcer{AuthorityName.CollapseString()}",
            "Determines if a character is an enforcer",
            ProgVariableTypes.Boolean,
            "return false",
            (ProgVariableTypes.Character, "ch"));

        EnforcementAuthority enforcer = EnsureEnforcementAuthority("Enforcer", true, true, !separatepowers, 0, enforcerProg);
        foreach (KeyValuePair<string, LegalClass> legalClass in Classes)
        {
            switch (legalClass.Key)
            {
                case "immune":
                case "sovereign":
                case "noble":
                    continue;
                case "enforcer":
                case "citizen":
                case "non-citizen":
                case "noncitizen":
                case "slave":
                case "criminal":
                case "felon":
                case "pet":
                    enforcer.EnforcementAuthoritiesArrestableLegalClasses.Add(
                        new EnforcementAuthoritiesArrestableLegalClasses
                        {
                            EnforcementAuthority = enforcer,
                            LegalClass = legalClass.Value
                        });
                    enforcer.EnforcementAuthoritiesAccusableClasses.Add(new EnforcementAuthoritiesAccusableClasses
                    {
                        EnforcementAuthority = enforcer,
                        LegalClass = legalClass.Value
                    });
                    break;
            }
        }

        if (separatepowers)
        {
            enforcerProg = EnsureLawProg(
                $"IsJudge{AuthorityName.CollapseString()}",
                "Determines if a character is a judge",
                ProgVariableTypes.Boolean,
                "return false",
                (ProgVariableTypes.Character, "ch"));

            enforcer = EnsureEnforcementAuthority("Judge", false, false, true, 1, enforcerProg);
            foreach (KeyValuePair<string, LegalClass> legalClass in Classes)
            {
                switch (legalClass.Key)
                {
                    case "immune":
                    case "sovereign":
                    case "noble":
                        continue;
                    case "enforcer":
                    case "soldier":
                    case "officer":
                    case "citizen":
                    case "non-citizen":
                    case "noncitizen":
                    case "slave":
                    case "criminal":
                    case "felon":
                    case "pet":
                        enforcer.EnforcementAuthoritiesArrestableLegalClasses.Add(
                            new EnforcementAuthoritiesArrestableLegalClasses
                            {
                                EnforcementAuthority = enforcer,
                                LegalClass = legalClass.Value
                            });
                        enforcer.EnforcementAuthoritiesAccusableClasses.Add(new EnforcementAuthoritiesAccusableClasses
                        {
                            EnforcementAuthority = enforcer,
                            LegalClass = legalClass.Value
                        });
                        break;
                }
            }
        }

        // Military-specific Enforcers
        if (Classes.ContainsKey("soldier") || Classes.ContainsKey("officer"))
        {
            enforcerProg = EnsureLawProg(
                $"IsMilitaryEnforcer{AuthorityName.CollapseString()}",
                "Determines if a character is a military enforcer",
                ProgVariableTypes.Boolean,
                "return false",
                (ProgVariableTypes.Character, "ch"));

            enforcer = EnsureEnforcementAuthority("Military Enforcer", true, true, !separatepowers, 2, enforcerProg);
            foreach (KeyValuePair<string, LegalClass> legalClass in Classes)
            {
                switch (legalClass.Key)
                {
                    case "soldier":
                    case "officer":
                        enforcer.EnforcementAuthoritiesArrestableLegalClasses.Add(
                            new EnforcementAuthoritiesArrestableLegalClasses
                            {
                                EnforcementAuthority = enforcer,
                                LegalClass = legalClass.Value
                            });
                        enforcer.EnforcementAuthoritiesAccusableClasses.Add(new EnforcementAuthoritiesAccusableClasses
                        {
                            EnforcementAuthority = enforcer,
                            LegalClass = legalClass.Value
                        });
                        break;
                }
            }

            if (separatepowers)
            {
                enforcerProg = EnsureLawProg(
                    $"IsMilitaryJudge{AuthorityName.CollapseString()}",
                    "Determines if a character is a military judge",
                    ProgVariableTypes.Boolean,
                    "return false",
                    (ProgVariableTypes.Character, "ch"));

                enforcer = EnsureEnforcementAuthority("Military Judge", false, false, true, 3, enforcerProg);
                foreach (KeyValuePair<string, LegalClass> legalClass in Classes)
                {
                    switch (legalClass.Key)
                    {
                        case "soldier":
                        case "officer":
                            enforcer.EnforcementAuthoritiesArrestableLegalClasses.Add(
                                new EnforcementAuthoritiesArrestableLegalClasses
                                {
                                    EnforcementAuthority = enforcer,
                                    LegalClass = legalClass.Value
                                });
                            enforcer.EnforcementAuthoritiesAccusableClasses.Add(
                                new EnforcementAuthoritiesAccusableClasses
                                {
                                    EnforcementAuthority = enforcer,
                                    LegalClass = legalClass.Value
                                });
                            break;
                    }
                }
            }
        }

        // Noble-specific enforcers
        if (Classes.ContainsKey("noble") || Classes.ContainsKey("sovereign"))
        {
            enforcerProg = EnsureLawProg(
                $"IsNobleEnforcer{AuthorityName.CollapseString()}",
                "Determines if a character is a noble enforcer",
                ProgVariableTypes.Boolean,
                "return false",
                (ProgVariableTypes.Character, "ch"));

            enforcer = EnsureEnforcementAuthority("Noble Enforcer", true, true, !separatepowers, 2, enforcerProg);
            foreach (KeyValuePair<string, LegalClass> legalClass in Classes)
            {
                switch (legalClass.Key)
                {
                    case "immune":
                        continue;
                    case "sovereign":
                    case "noble":
                    case "enforcer":
                    case "soldier":
                    case "officer":
                    case "citizen":
                    case "non-citizen":
                    case "noncitizen":
                    case "slave":
                    case "criminal":
                    case "felon":
                    case "pet":
                        enforcer.EnforcementAuthoritiesArrestableLegalClasses.Add(
                            new EnforcementAuthoritiesArrestableLegalClasses
                            {
                                EnforcementAuthority = enforcer,
                                LegalClass = legalClass.Value
                            });
                        enforcer.EnforcementAuthoritiesAccusableClasses.Add(new EnforcementAuthoritiesAccusableClasses
                        {
                            EnforcementAuthority = enforcer,
                            LegalClass = legalClass.Value
                        });
                        break;
                }
            }

            if (separatepowers)
            {
                enforcerProg = EnsureLawProg(
                    $"IsNobleJudge{AuthorityName.CollapseString()}",
                    "Determines if a character is a noble judge",
                    ProgVariableTypes.Boolean,
                    "return false",
                    (ProgVariableTypes.Character, "ch"));

                enforcer = EnsureEnforcementAuthority("Noble Judge", false, false, true, 3, enforcerProg);
                foreach (KeyValuePair<string, LegalClass> legalClass in Classes)
                {
                    switch (legalClass.Key)
                    {
                        case "immune":
                            continue;
                        case "sovereign":
                        case "noble":
                        case "enforcer":
                        case "soldier":
                        case "officer":
                        case "citizen":
                        case "non-citizen":
                        case "noncitizen":
                        case "slave":
                        case "criminal":
                        case "felon":
                        case "pet":
                            enforcer.EnforcementAuthoritiesArrestableLegalClasses.Add(
                                new EnforcementAuthoritiesArrestableLegalClasses
                                {
                                    EnforcementAuthority = enforcer,
                                    LegalClass = legalClass.Value
                                });
                            enforcer.EnforcementAuthoritiesAccusableClasses.Add(
                                new EnforcementAuthoritiesAccusableClasses
                                {
                                    EnforcementAuthority = enforcer,
                                    LegalClass = legalClass.Value
                                });
                            break;
                    }
                }
            }
        }

        Context.SaveChanges();
    }

    private void SetupClasses(List<string> classNames)
    {
        Dictionary<string, LegalClass> classes = new();
        foreach (string className in classNames)
        {
            FutureProg classProg;
            LegalClass legalClass;
            switch (className)
            {
                case "immune":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Immune",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment =
                            "Determines if a character belongs to the legal class that is immune from all law",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Immune",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = false,
                        LegalClassPriority = 100
                    };
                    break;
                case "sovereign":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Sovereign",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the sovereign legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Sovereign",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = false,
                        LegalClassPriority = 90
                    };
                    break;
                case "noble":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Noble",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the noble legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Noble",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = false,
                        LegalClassPriority = 80
                    };
                    break;

                case "soldier":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Soldier",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the soldier legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Soldier",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 70
                    };
                    break;
                case "officer":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Officer",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the officer legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Officer",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 75
                    };
                    break;
                case "enforcer":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Enforcer",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the enforcer legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = $"return IsEnforcer(@ch, ToLegalAuthority({Authority.Id}))"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Enforcer",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 60
                    };
                    break;
                case "citizen":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Citizen",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the citizen legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Citizen",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 50
                    };
                    break;
                case "noncitizen":
                case "non-citizen":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}NonCitizen",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the non-citizen legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Non-Citizen",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 40
                    };
                    break;
                case "slave":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Slave",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the slave legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Slave",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 30
                    };
                    break;
                case "felon":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Felon",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the felon legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = $"return IsFelon(@ch, ToLegalAuthority({Authority.Id}))"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Felon",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 55
                    };
                    break;
                case "criminal":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Criminal",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the criminal legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText =
                            $"return KnownCrimes(@ch, ToLegalAuthority({Authority.Id})).Any(x, @x.isarrestable or @x.iskillable)"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Criminal",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 54
                    };
                    break;
                case "pet":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Pet",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character belongs to the pet legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return false"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Pet",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 10
                    };
                    break;
                case "other":
                    classProg = new FutureProg
                    {
                        FunctionName = $"IsLegalClass{AuthorityName.CollapseString()}Other",
                        Category = "Law",
                        Subcategory = AuthorityName.CollapseString(),
                        FunctionComment = "Determines if a character does not belong to any other legal class",
                        ReturnType = 4,
                        AcceptsAnyParameters = false,
                        Public = false,
                        StaticType = 0,
                        FunctionText = "return true"
                    };
                    classProg.FutureProgsParameters.Add(new FutureProgsParameter
                    {
                        FutureProg = classProg,
                        ParameterIndex = 0,
                        ParameterName = "ch",
                        ParameterType = (long)ProgVariableTypes.Character
                    });
                    legalClass = new LegalClass
                    {
                        Name = "Other",
                        LegalAuthority = Authority,
                        MembershipProg = classProg,
                        CanBeDetainedUntilFinesPaid = true,
                        LegalClassPriority = 0
                    };
                    break;
                default:
                    continue;
            }

            classProg = EnsureLawProg(
                classProg.FunctionName,
                classProg.FunctionComment,
                (ProgVariableTypes)classProg.ReturnType,
                classProg.FunctionText,
                (ProgVariableTypes.Character, "ch"));
            legalClass = EnsureLegalClass(
                legalClass.Name,
                legalClass.LegalClassPriority,
                legalClass.CanBeDetainedUntilFinesPaid,
                classProg);
            classes[className] = legalClass;
            ProgLookup[$"is{className}"] = classProg;
        }

        Context.SaveChanges();
        Classes = classes;
    }

    private TimeSpan DefaultActivePeriod(CrimeTypes type)
    {
        if (type.IsMajorCrime())
        {
            return TimeSpan.FromDays(3650);
        }

        if (type.IsViolentCrime())
        {
            return TimeSpan.FromDays(730);
        }

        if (type.IsMoralCrime())
        {
            return TimeSpan.FromDays(365);
        }

        return TimeSpan.FromDays(7);
    }

    private int DefaultEnforcementPriority(CrimeTypes type)
    {
        if (type.IsMajorCrime())
        {
            return 1000;
        }

        if (type.IsViolentCrime())
        {
            return 500;
        }

        if (type.IsMoralCrime())
        {
            return 200;
        }

        return 100;
    }

    private static uint TieredFineMultiplier(CrimeTypes type, CrimeContext context)
    {
        if (context.PenaltyUnitMultiplier > 0)
        {
            return context.PenaltyUnitMultiplier;
        }

        if (type.IsMajorCrime())
        {
            return 100;
        }

        if (type.IsViolentCrime())
        {
            return 25;
        }

        if (type.IsMoralCrime())
        {
            return 10;
        }

        return 5;
    }

    private string BuildDefaultApplicabilityComment(string lawName)
    {
        return $"Determines whether the {lawName} law applies";
    }

    private bool UseTieredLawVariants(CrimeTypes type)
    {
        return QuestionAnswers["punishmentlevel"].Equals("tiered", StringComparison.OrdinalIgnoreCase) &&
               IsTieredVictimBasedCrime(type);
    }

    private void CreateLawCore(string name, CrimeTypes type, EnforcementStrategy enforcement, IEnumerable<string> victims,
        IEnumerable<string> offenders, CrimeContext context, FutureProg lawAppliesProg)
    {
        string punishmentStrategy;
        if (context.BondLength > MudTimeSpan.Zero)
        {
            if (context.UseImprisonment && context.MinimumImprisonmentLength > MudTimeSpan.Zero)
            {
                punishmentStrategy =
                    $"<Strategy type=\"hierarchy\"><Member prog=\"{ProgLookup["isgood"].Id}\"><Strategy type=\"jail\"><Minimum>{context.MinimumImprisonmentLength.GetRoundTripParseText}</Minimum><Maximum>{context.MaximumImprisonmentLength.GetRoundTripParseText}</Maximum></Strategy></Member><Member prog=\"1\"><Strategy type=\"bond\"><Length>{context.BondLength.GetRoundTripParseText}</Length></Strategy></Member></Strategy>";
            }
            else if (context.PenaltyUnitMultiplier > 0)
            {
                punishmentStrategy =
                    $"<Strategy type=\"hierarchy\"><Member prog=\"{ProgLookup["isgood"].Id}\"><Strategy type=\"fine\"><DefaultFineAmount>{(long)context.BasePenaltyUnits * context.PenaltyUnitMultiplier}</DefaultFineAmount><MaximumFineAmount>{(long)context.BasePenaltyUnits * context.PenaltyUnitMultiplier * 2}</MaximumFineAmount></Strategy></Member><Member prog=\"1\"><Strategy type=\"bond\"><Length>{context.BondLength.GetRoundTripParseText}</Length></Strategy></Member></Strategy>";
            }
            else
            {
                punishmentStrategy =
                    $"<Strategy type=\"bond\"><Length>{context.BondLength.GetRoundTripParseText}</Length></Strategy>";
            }
        }
        else
        {
            if (context.UseImprisonment && context.MinimumImprisonmentLength > MudTimeSpan.Zero)
            {
                punishmentStrategy =
                    $"<Strategy type=\"jail\"><Minimum>{context.MinimumImprisonmentLength.GetRoundTripParseText}</Minimum><Maximum>{context.MaximumImprisonmentLength.GetRoundTripParseText}</Maximum></Strategy>";
            }
            else if (context.PenaltyUnitMultiplier > 0)
            {
                punishmentStrategy =
                    $"<Strategy type=\"fine\"><DefaultFineAmount>{(long)context.BasePenaltyUnits * context.PenaltyUnitMultiplier}</DefaultFineAmount><MaximumFineAmount>{(long)context.BasePenaltyUnits * context.PenaltyUnitMultiplier * 2}</MaximumFineAmount></Strategy>";
            }
            else
            {
                return; // No punishments set
            }
        }


		if (context.CanBeArrested && _capitalOffences.Contains(type))
		{
			punishmentStrategy = $"<Strategy type=\"multi\"><Member>{punishmentStrategy}</Member><Member><Strategy type=\"execute\"/></Member></Strategy>";
		}

        Law law = SeederRepeatabilityHelper.EnsureEntity(
            Context.Set<Law>(),
            x => x.LegalAuthorityId == Authority.Id && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase),
            x => x.LegalAuthorityId == Authority.Id,
            () =>
            {
                Law created = new();
                Context.Add(created);
                return created;
            });
        law.Name = name;
        law.LegalAuthority = Authority;
        law.CrimeType = (int)type;
        law.CanBeAppliedAutomatically = context.Automatic;
        law.CanBeArrested = context.CanBeArrested;
        law.CanBeOfferedBail = context.CanBeOfferedBail;
        law.DoNotAutomaticallyApplyRepeats = context.NoRepeats || (context.Automatic && type.IsViolentCrime());
        law.EnforcementPriority = DefaultEnforcementPriority(type);
        law.ActivePeriod = DefaultActivePeriod(type).TotalSeconds;
        law.EnforcementStrategy = enforcement.DescribeEnum();
        law.PunishmentStrategy = punishmentStrategy;
        law.LawAppliesProg = lawAppliesProg;
        law.LawAppliesProgId = lawAppliesProg.Id;
        foreach (LawsVictimClasses? existing in law.LawsVictimClasses.ToList())
        {
            Context.LawsVictimClasses.Remove(existing);
        }

        foreach (LawsOffenderClasses? existing in law.LawsOffenderClasses.ToList())
        {
            Context.LawsOffenderClasses.Remove(existing);
        }

        foreach (string @class in victims)
        {
            law.LawsVictimClasses.Add(new LawsVictimClasses
            {
                Law = law,
                LegalClass = Classes[@class]
            });
        }

        foreach (string @class in offenders)
        {
            law.LawsOffenderClasses.Add(new LawsOffenderClasses
            {
                Law = law,
                LegalClass = Classes[@class]
            });
        }
    }

    private void CreateLaw(string name, CrimeTypes type, IEnumerable<string> victims,
        IEnumerable<string> offenders, CrimeContext context)
    {
		var enforcement = !context.CanBeArrested ? EnforcementStrategy.NoActiveEnforcement :
			_lethalForce.Contains(type) ? EnforcementStrategy.LethalForceArrestAndDetain :
			EnforcementStrategy.ArrestAndDetain;
        if (UseTieredLawVariants(type))
        {
            FutureProg standardProg = EnsureLawApplicabilityProg(
                name,
                "Standard",
                $"{BuildDefaultApplicabilityComment(name)} when the offender does not outrank the victim",
                BuildTierComparisonText(false));
            CreateLawCore(name, type, enforcement, victims, offenders, context, standardProg);

            FutureProg inferiorProg = EnsureLawApplicabilityProg(
                name,
                "AgainstInferior",
                $"{BuildDefaultApplicabilityComment(name)} when the offender outranks the victim",
                BuildTierComparisonText(true));
            CreateLawCore(
                $"{name} Against Inferior",
                type,
                EnforcementStrategy.NoActiveEnforcement,
                victims,
                offenders,
                context with
                {
                    UseImprisonment = false,
                    BondLength = MudTimeSpan.Zero,
                    MinimumImprisonmentLength = MudTimeSpan.Zero,
                    MaximumImprisonmentLength = MudTimeSpan.Zero,
                    PenaltyUnitMultiplier = TieredFineMultiplier(type, context),
                    CanBeArrested = false,
                    CanBeOfferedBail = false
                },
                inferiorProg);
            return;
        }

        FutureProg defaultProg = EnsureLawApplicabilityProg(
            name,
            "Default",
            BuildDefaultApplicabilityComment(name),
            type == CrimeTypes.Gambling ? "return gamingkeeper(@criminal, @item, @lawId)" :
            IsContraband(type) ? ContrabandCondition(_contrabandTagId) : "return true");
        CreateLawCore(name, type, enforcement, victims, offenders, context, defaultProg);
    }

	protected void SetupLaws()
	{
		var penaltyUnits = uint.Parse(QuestionAnswers["penaltyunits"]);
		var theme = QuestionAnswers["punishmentlevel"].ToLowerInvariant();
		if (theme is not ("tiered" or "liberal" or "western" or "weregild" or "theocracy") || penaltyUnits == 0)
		{
			throw new ArgumentException("Choose a valid sentencing theme and positive penalty unit.");
		}

		var tagNames = Context.Tags.Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
		var tag = new Tag { Name = UniqueName($"{AuthorityName} Contraband", tagNames, $" Court {Authority.Id}") };
		Context.Tags.Add(tag);
		Context.SaveChanges();
		_contrabandTagId = tag.Id;
		SetupFlatLaws(new CrimeContext(penaltyUnits, QuestionAnswers["religiouslaws"].EqualToAny("yes", "y"),
			theme != "weregild", MudTimeSpan.Zero, MudTimeSpan.Zero, MudTimeSpan.Zero));
		Context.SaveChanges();
	}

    private void SetupFlatLaws(CrimeContext crimeContext)
    {
        List<string> sophontPerps = Classes
            .Select(x => x.Key)
            .Where(x => x.EqualToAny("noble", "enforcer", "criminal", "felon", "citizen", "noncitizen", "slave",
                "soldier", "officer"))
            .ToList();
        List<string> sophontVictims = Classes
            .Select(x => x.Key)
            .Where(x => x.EqualToAny("noble", "enforcer", "criminal", "felon", "citizen", "noncitizen", "slave",
                "soldier", "officer", "immune", "sovereign"))
            .ToList();
        List<string> animalsAndOther = Classes
            .Select(x => x.Key)
            .Where(x => x.EqualToAny("other", "pet"))
            .ToList();
        List<string> soldiers = Classes
            .Select(x => x.Key)
            .Where(x => x.EqualToAny("soldier", "officer"))
            .ToList();
        List<string> nobles = Classes
            .Select(x => x.Key)
            .Where(x => x.EqualToAny("noble", "sovereign"))
            .ToList();

        foreach (CrimeTypes crime in Enum.GetValues(typeof(CrimeTypes)).OfType<CrimeTypes>())
        {
            switch (crime)
            {
                case CrimeTypes.Assault:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(6),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(2),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(6),
                            PenaltyUnitMultiplier = 5
                        });

                    break;
                case CrimeTypes.AssaultWithADeadlyWeapon:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = false,
                            BondLength = MudTimeSpan.FromMonths(6),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(4),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(6),
                            PenaltyUnitMultiplier = 10
                        });
                    break;
                case CrimeTypes.Battery:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(6),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(2),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(6),
                            PenaltyUnitMultiplier = 5
                        });
                    break;
				case CrimeTypes.AttemptedMurder:
					if (QuestionAnswers.GetValueOrDefault("attemptedmurder", "yes").EqualToAny("yes", "y"))
					{
						CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, sophontPerps, crimeContext with
						{
							CanBeArrested = true,
							MinimumImprisonmentLength = MudTimeSpan.FromWeeks(4),
							MaximumImprisonmentLength = MudTimeSpan.FromMonths(12),
							PenaltyUnitMultiplier = 25
						});
					}

					break;
                case CrimeTypes.Murder:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = false,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromMonths(8),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(48),
                            PenaltyUnitMultiplier = 50
                        });
                    break;
                case CrimeTypes.Manslaughter:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(2),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(6),
                            PenaltyUnitMultiplier = 20
                        });
                    CreateLaw("Involuntary Manslaughter", crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = false,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(1),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(3),
                            PenaltyUnitMultiplier = 10
                        });
                    break;
                case CrimeTypes.Torture:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(2),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(6),
                            PenaltyUnitMultiplier = 10
                        });
                    break;
                case CrimeTypes.GreviousBodilyHarm:
                case CrimeTypes.Mayhem:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = false,
                            BondLength = MudTimeSpan.FromMonths(6),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(4),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(6),
                            PenaltyUnitMultiplier = 10
                        });
                    break;
                case CrimeTypes.Theft:
                case CrimeTypes.Fraud:
                case CrimeTypes.Forgery:
                case CrimeTypes.Racketeering:
                case CrimeTypes.CartelCollusion:
                case CrimeTypes.UnauthorisedDealing:
                case CrimeTypes.Embezzlement:
                case CrimeTypes.PossessingStolenGoods:
                case CrimeTypes.TaxEvasion:
				case CrimeTypes.SkippingBill:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            // An accounting discrepancy must never create an automatic financial charge.
                            Automatic = crime is not (CrimeTypes.Embezzlement or CrimeTypes.TaxEvasion),
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(6),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(2),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(6),
                            PenaltyUnitMultiplier = 10
                        });
                    break;
                case CrimeTypes.SellingContraband:
                case CrimeTypes.PossessingContraband:
                case CrimeTypes.TrafficingContraband:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = _contrabandTagId > 0,
                            NoRepeats = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(3),
                            MinimumImprisonmentLength = MudTimeSpan.FromDays(2),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(1),
                            PenaltyUnitMultiplier = 2
                        });
                    break;
                case CrimeTypes.Vandalism:
                case CrimeTypes.BreakAndEnter:
                case CrimeTypes.DestructionOfProperty:
                case CrimeTypes.Arson:
                case CrimeTypes.Negligence:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(6),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(2),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(6),
                            PenaltyUnitMultiplier = 5
                        });
                    break;
                case CrimeTypes.BoobyTrapping:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(6),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(1),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(3),
                            PenaltyUnitMultiplier = 10
                        });
                    break;
                case CrimeTypes.Loitering:
                case CrimeTypes.Littering:
                case CrimeTypes.Trespassing:
                case CrimeTypes.Vagrancy:
                case CrimeTypes.Gambling:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = false,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(1),
                            MinimumImprisonmentLength = MudTimeSpan.Zero,
                            MaximumImprisonmentLength = MudTimeSpan.Zero,
                            PenaltyUnitMultiplier = 1
                        });
                    break;
                case CrimeTypes.Libel:
                case CrimeTypes.Slander:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.Zero,
                            MaximumImprisonmentLength = MudTimeSpan.Zero,
                            PenaltyUnitMultiplier = 5
                        });
                    break;
                case CrimeTypes.Treason:
                case CrimeTypes.Rebellion:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = false,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromYears(10),
                            MaximumImprisonmentLength = MudTimeSpan.FromYears(100),
                            PenaltyUnitMultiplier = 50
                        });
                    break;

                case CrimeTypes.Rioting:
                case CrimeTypes.Conspiracy:
                case CrimeTypes.Sedition:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = false,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(1),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(2),
                            PenaltyUnitMultiplier = 12
                        });
                    break;
                case CrimeTypes.Intimidation:
                case CrimeTypes.Blackmail:
                case CrimeTypes.Extortion:
                case CrimeTypes.Harassment:
                case CrimeTypes.Smuggling:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(12),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(1),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(2),
                            PenaltyUnitMultiplier = 3
                        });
                    break;
                case CrimeTypes.ResistArrest:
                case CrimeTypes.DisobeyLegalInstruction:
                case CrimeTypes.ViolateParole:
                case CrimeTypes.ViolateBail:
                case CrimeTypes.ContemptOfCourt:
                case CrimeTypes.Bribery:
                case CrimeTypes.Perjury:
                case CrimeTypes.ObstructionOfJustice:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = false,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(1),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(2),
                            PenaltyUnitMultiplier = 5
                        });
                    break;
                case CrimeTypes.EscapeCaptivity:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = false,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromYears(5),
                            MaximumImprisonmentLength = MudTimeSpan.FromYears(20),
                            PenaltyUnitMultiplier = 100
                        });
                    break;
                case CrimeTypes.Indecency:
                case CrimeTypes.PublicIntoxication:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = crime != CrimeTypes.PublicIntoxication,
                            NoRepeats = crime == CrimeTypes.PublicIntoxication,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(6),
                            MinimumImprisonmentLength = MudTimeSpan.Zero,
                            MaximumImprisonmentLength = MudTimeSpan.Zero,
                            PenaltyUnitMultiplier = 5
                        });
                    break;
                case CrimeTypes.Immorality:
                case CrimeTypes.Profanity:
                case CrimeTypes.Adultery:
                case CrimeTypes.Prostitution:
                    if (!crimeContext.UseReligiousLaws)
                    {
                        continue;
                    }

                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromYears(1),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(12),
                            MaximumImprisonmentLength = MudTimeSpan.FromYears(2),
                            PenaltyUnitMultiplier = 7
                        });
                    break;
                case CrimeTypes.Blasphemy:
                case CrimeTypes.Apostasy:
                case CrimeTypes.Sodomy:
                case CrimeTypes.Fornication:
                    if (!crimeContext.UseReligiousLaws)
                    {
                        continue;
                    }

                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromYears(1),
                            MaximumImprisonmentLength = MudTimeSpan.FromYears(10),
                            PenaltyUnitMultiplier = 50
                        });
                    break;
                case CrimeTypes.Aiding:
                case CrimeTypes.Abetting:
                case CrimeTypes.Accessory:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims,
                        sophontPerps, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.FromMonths(12),
                            MinimumImprisonmentLength = MudTimeSpan.FromWeeks(1),
                            MaximumImprisonmentLength = MudTimeSpan.FromMonths(2),
                            PenaltyUnitMultiplier = 4
                        });
                    break;
                case CrimeTypes.Tyranny:
                    if (!nobles.Any())
                    {
                        continue;
                    }

                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, nobles, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromYears(10),
                            MaximumImprisonmentLength = MudTimeSpan.FromYears(100),
                            PenaltyUnitMultiplier = 1000
                        });
                    break;
                case CrimeTypes.Rape:
                case CrimeTypes.SexualAssault:
                case CrimeTypes.Kidnapping:
                case CrimeTypes.Slavery:
                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, sophontPerps, crimeContext with
                        {
                            Automatic = crime != CrimeTypes.Kidnapping,
                            CanBeArrested = true,
                            CanBeOfferedBail = false,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromYears(1),
                            MaximumImprisonmentLength = MudTimeSpan.FromYears(10),
                            PenaltyUnitMultiplier = 30
                        });
                    break;
                case CrimeTypes.Desertion:
                case CrimeTypes.Mutiny:
					if (soldiers.Count == 0)
					{
						continue;
					}

                    CreateLaw(crime.DescribeEnum(true), crime, sophontVictims, soldiers, crimeContext with
                        {
                            Automatic = true,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.FromYears(10),
                            MaximumImprisonmentLength = MudTimeSpan.FromYears(100),
                            PenaltyUnitMultiplier = 1000
                        });
                    break;
                case CrimeTypes.AnimalCruelty:
                    CreateLaw(crime.DescribeEnum(true), crime, animalsAndOther,
                        sophontPerps, crimeContext with
                        {
                            Automatic = false,
                            CanBeArrested = true,
                            CanBeOfferedBail = true,
                            BondLength = MudTimeSpan.Zero,
                            MinimumImprisonmentLength = MudTimeSpan.Zero,
                            MaximumImprisonmentLength = MudTimeSpan.Zero,
                            PenaltyUnitMultiplier = 10
                        });
                    break;
            }
        }
    }

    private record CrimeContext(uint BasePenaltyUnits, bool UseReligiousLaws, bool UseImprisonment,
        MudTimeSpan BondLength, MudTimeSpan MinimumImprisonmentLength,
        MudTimeSpan MaximumImprisonmentLength, uint PenaltyUnitMultiplier = 0, bool CanBeArrested = false,
        bool CanBeOfferedBail = false, bool Automatic = false, bool NoRepeats = false);
}
