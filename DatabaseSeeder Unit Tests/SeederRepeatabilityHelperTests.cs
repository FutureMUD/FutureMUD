#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.FutureProg.Variables;
using MudSharp.Celestial;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CrimeTypes = MudSharp.RPG.Law.CrimeTypes;
using EnforcementStrategy = MudSharp.RPG.Law.EnforcementStrategy;
using ProgVariableTypes = MudSharp.FutureProg.ProgVariableTypes;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SeederRepeatabilityHelperTests
{
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void EnsureProg_ReloadedSignature_ReconcilesParametersByIndex(bool lazyLoading)
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.UseLazyLoadingProxies(lazyLoading)
			.Options;
		static FutureProg Seed(FuturemudDatabaseContext context, params (ProgVariableTypes Type, string Name)[] parameters)
			=> SeederRepeatabilityHelper.EnsureProg(context, "FixtureProg", "Tests", "Repeatability",
				ProgVariableTypes.Boolean, "Fixture", "return true", true, false,
				MudSharp.FutureProg.FutureProgStaticType.NotStatic, parameters);

		long id;
		using (var initial = new FuturemudDatabaseContext(options))
		{
			var prog = Seed(initial, (ProgVariableTypes.Number, "amount"), (ProgVariableTypes.Text, "note"));
			initial.SaveChanges();
			id = prog.Id;
		}

		using (var rerun = new FuturemudDatabaseContext(options))
		{
			Assert.AreEqual(id, Seed(rerun, (ProgVariableTypes.Character, "actor")).Id);
			rerun.SaveChanges();
		}

		using (var reader = new FuturemudDatabaseContext(options))
		{
			var parameter = reader.FutureProgsParameters.Single();
			Assert.AreEqual(id, parameter.FutureProgId);
			Assert.AreEqual(0, parameter.ParameterIndex);
			Assert.AreEqual("actor", parameter.ParameterName);
			Assert.AreEqual(ProgVariableTypes.Character, (ProgVariableTypes)parameter.ParameterType);
		}

		using (var clear = new FuturemudDatabaseContext(options))
		{
			Seed(clear);
			clear.SaveChanges();
		}

		using var final = new FuturemudDatabaseContext(options);
		Assert.IsFalse(final.FutureProgsParameters.Any());
		Assert.AreEqual(id, final.FutureProgs.Single().Id);
	}

    private sealed class WitnessProfileGuardContext : FuturemudDatabaseContext
    {
        public WitnessProfileGuardContext(DbContextOptions<FuturemudDatabaseContext> options)
            : base(options)
        {
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            AssertNoIncompleteWitnessProfiles();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override int SaveChanges()
        {
            AssertNoIncompleteWitnessProfiles();
            return base.SaveChanges();
        }

        private void AssertNoIncompleteWitnessProfiles()
        {
            WitnessProfile? incompleteProfile = ChangeTracker.Entries<WitnessProfile>()
                .Where(x => x.State == EntityState.Added)
                .Select(x => x.Entity)
                .FirstOrDefault(x => x.IdentityKnownProg is null || x.ReportingMultiplierProg is null);
            if (incompleteProfile is null)
            {
                return;
            }

            throw new AssertFailedException(
                $"Witness profile '{incompleteProfile.Name}' was saved before both required progs were assigned.");
        }
    }

    private static FuturemudDatabaseContext BuildContext()
    {
        DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new FuturemudDatabaseContext(options);
    }

    private static FuturemudDatabaseContext BuildWitnessProfileGuardContext()
    {
        DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new WitnessProfileGuardContext(options);
    }

    private static void SetSeederProperty<T>(LawSeeder seeder, string propertyName, T value)
    {
        typeof(LawSeeder)
            .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .GetSetMethod(true)!
            .Invoke(seeder, [value]);
    }

    private static void AddLawSeederPrerequisites(FuturemudDatabaseContext context)
    {
        context.Accounts.Add(new Account
        {
            Id = 1,
            Name = "SeederTest",
            Password = "password",
            Salt = 1,
            AccessStatus = 0,
            Email = "seeder@example.com",
            LastLoginIp = "127.0.0.1",
            FormatLength = 80,
            InnerFormatLength = 78,
            UseMxp = false,
            UseMsp = false,
            UseMccp = false,
            ActiveCharactersAllowed = 1,
            UseUnicode = true,
            TimeZoneId = "UTC",
            CultureName = "en-AU",
            RegistrationCode = string.Empty,
            IsRegistered = true,
            RecoveryCode = string.Empty,
            UnitPreference = "metric",
            CreationDate = DateTime.UtcNow,
            PageLength = 22,
            PromptType = 0,
            TabRoomDescriptions = false,
            CodedRoomDescriptionAdditionsOnNewLine = false,
            CharacterNameOverlaySetting = 0,
            AppendNewlinesBetweenMultipleEchoesPerPrompt = false,
            ActLawfully = false,
            HasBeenActiveInWeek = true,
            HintsEnabled = true,
            AutoReacquireTargets = false
        });
        context.Currencies.Add(new Currency
        {
            Id = 1,
            Name = "Bits",
            BaseCurrencyToGlobalBaseCurrencyConversion = 1.0m
        });
        context.SaveChanges();
    }

    private static Dictionary<string, string> BuildLawSeederAnswers(
        string punishmentLevel = "western",
        string createAi = "no",
        string classes = "noble citizen enforcer")
    {
        return new Dictionary<string, string>
        {
            ["name"] = "TestAuthority",
            ["currency"] = "1",
            ["createai"] = createAi,
            ["separatepowers"] = "yes",
            ["punishmentlevel"] = punishmentLevel,
            ["classes"] = classes,
            ["religiouslaws"] = "no",
            ["penaltyunits"] = "100"
        };
    }

    private static string SeedLawSeeder(
        FuturemudDatabaseContext context,
        string punishmentLevel = "western",
        string createAi = "no",
        string classes = "noble citizen enforcer")
    {
        LawSeeder seeder = new();
        return seeder.SeedData(context, BuildLawSeederAnswers(punishmentLevel, createAi, classes));
    }

    [TestMethod]
    public void EnsureEntity_UsesScopedClientEvaluation_ForCaseInsensitiveMatches()
    {
        using FuturemudDatabaseContext context = BuildContext();
        context.Timezones.Add(new Timezone
        {
            Id = 1,
            Name = "utc",
            Description = "Existing timezone",
            ClockId = 42,
            OffsetHours = 0,
            OffsetMinutes = 0
        });
        context.SaveChanges();

        bool created = false;
        Timezone timezone = SeederRepeatabilityHelper.EnsureEntity(
            context.Timezones,
            x => x.ClockId == 42 && string.Equals(x.Name, "UTC", StringComparison.OrdinalIgnoreCase),
            x => x.ClockId == 42,
            () =>
            {
                created = true;
                Timezone entity = new()
                {
                    Id = 2,
                    Name = "UTC",
                    ClockId = 42
                };
                context.Timezones.Add(entity);
                return entity;
            });

        Assert.IsFalse(created);
        Assert.AreEqual(1L, timezone.Id);
        Assert.AreEqual(1, context.Timezones.Count());
    }

    [TestMethod]
    public void EnsureNamedEntity_ReusesExistingRecord_IrrespectiveOfCase()
    {
        using FuturemudDatabaseContext context = BuildContext();
        context.Currencies.Add(new Currency
        {
            Id = 1,
            Name = "bits",
            BaseCurrencyToGlobalBaseCurrencyConversion = 1.0m
        });
        context.SaveChanges();

        bool created = false;
        Currency currency = SeederRepeatabilityHelper.EnsureNamedEntity(
            context.Currencies,
            "Bits",
            x => x.Name,
            () =>
            {
                created = true;
                Currency entity = new()
                {
                    Id = 2,
                    Name = "Bits",
                    BaseCurrencyToGlobalBaseCurrencyConversion = 1.0m
                };
                context.Currencies.Add(entity);
                return entity;
            });

        Assert.IsFalse(created);
        Assert.AreEqual(1L, currency.Id);
        Assert.AreEqual(1, context.Currencies.Count());
    }

    [TestMethod]
    public void TimeSeeder_SeedData_ReusesExistingTimezoneWithDifferentCase()
    {
        using FuturemudDatabaseContext context = BuildContext();
        context.Accounts.Add(new Account
        {
            Id = 1,
            Name = "SeederTest",
            Password = "password",
            Salt = 1,
            AccessStatus = 0,
            Email = "seeder@example.com",
            LastLoginIp = "127.0.0.1",
            FormatLength = 80,
            InnerFormatLength = 78,
            UseMxp = false,
            UseMsp = false,
            UseMccp = false,
            ActiveCharactersAllowed = 1,
            UseUnicode = true,
            TimeZoneId = "UTC",
            CultureName = "en-AU",
            RegistrationCode = string.Empty,
            IsRegistered = true,
            RecoveryCode = string.Empty,
            UnitPreference = "metric",
            CreationDate = DateTime.UtcNow,
            PageLength = 22,
            PromptType = 0,
            TabRoomDescriptions = false,
            CodedRoomDescriptionAdditionsOnNewLine = false,
            CharacterNameOverlaySetting = 0,
            AppendNewlinesBetweenMultipleEchoesPerPrompt = false,
            ActLawfully = false,
            HasBeenActiveInWeek = true,
            HintsEnabled = true,
            AutoReacquireTargets = false
        });
        context.Clocks.Add(new Clock
        {
            Id = 1,
            Definition = "<Clock><Alias>utc</Alias></Clock>",
            Seconds = 0,
            Minutes = 0,
            Hours = 0
        });
        context.Timezones.Add(new Timezone
        {
            Id = 1,
            Name = "utc",
            Description = "Existing timezone",
            ClockId = 1,
            OffsetHours = 0,
            OffsetMinutes = 0
        });
        context.SaveChanges();

        TimeSeeder seeder = new();
        seeder.SeedData(context, new Dictionary<string, string>
        {
            ["secondsmultiplier"] = "2",
            ["mode"] = "gregorian-uk",
            ["startyear"] = "2010"
        });


        Assert.AreEqual(1, context.Timezones.Count(x => x.ClockId == 1 && x.Name.ToUpper() == "UTC"));
        Assert.AreEqual("UTC", context.Timezones.Single(x => x.Id == 1).Name);
        Assert.IsTrue(context.Timezones.Any(x => x.ClockId == 1 && x.Name == "AEST"));
        Assert.IsTrue(context.Timezones.Any(x => x.ClockId == 1 && x.Name == "AEDT"));
        Assert.AreEqual(1L, context.Clocks.Single(x => x.Id == 1).PrimaryTimezoneId);
    }

    [TestMethod]
    public void EconomySeeder_ResolutionHelpers_AreCaseInsensitive()
    {
        using FuturemudDatabaseContext context = BuildContext();
        context.Currencies.Add(new Currency
        {
            Id = 1,
            Name = "Bits",
            BaseCurrencyToGlobalBaseCurrencyConversion = 1.0m
        });
        context.Zones.Add(new Zone
        {
            Id = 1,
            Name = "Test Zone",
            ShardId = 1,
            Latitude = 0.0,
            Longitude = 0.0,
            Elevation = 0.0,
            AmbientLightPollution = 0.0
        });
        context.SaveChanges();

        Currency? currency = (Currency?)typeof(EconomySeeder)
            .GetMethod("ResolveCurrencyOrNull", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, [context, "bits"]);
        Zone? zone = (Zone?)typeof(EconomySeeder)
            .GetMethod("ResolveZoneOrNull", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, [context, "test zone"]);

        Assert.IsNotNull(currency);
        Assert.AreEqual(1L, currency.Id);
        Assert.IsNotNull(zone);
        Assert.AreEqual(1L, zone.Id);
    }

    [TestMethod]
    public void LawSeeder_CurrencyValidator_AcceptsCaseInsensitivePrefixes()
    {
        using FuturemudDatabaseContext context = BuildContext();
        context.Currencies.Add(new Currency
        {
            Id = 1,
            Name = "Bits",
            BaseCurrencyToGlobalBaseCurrencyConversion = 1.0m
        });
        context.SaveChanges();

        Func<string, FuturemudDatabaseContext, (bool Success, string error)> validator = new LawSeeder().SeederQuestions.Single(x => x.Id == "currency").Validator;
        (bool Success, string error) result = validator("bit", context);

        Assert.IsTrue(result.Success);
        Assert.AreEqual(string.Empty, result.error);
    }

    [TestMethod]
    public void LawSeeder_AddWitnessProfile_DoesNotFlushIncompleteWitnessProfiles()
    {
        using FuturemudDatabaseContext context = BuildWitnessProfileGuardContext();
        LegalAuthority authority = new()
        {
            Id = 1,
            Name = "Test Authority"
        };
        context.LegalAuthorities.Add(authority);
        context.SaveChanges();

        LawSeeder seeder = new();
        SetSeederProperty(seeder, nameof(LawSeeder.Context), context);
        SetSeederProperty(seeder, nameof(LawSeeder.Authority), authority);
        SetSeederProperty(seeder, nameof(LawSeeder.AuthorityName), authority.Name);
        SetSeederProperty(
            seeder,
            nameof(LawSeeder.Classes),
            new Dictionary<string, LegalClass>(StringComparer.OrdinalIgnoreCase));

        typeof(LawSeeder)
            .GetMethod("AddWitnessProfile", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(
                seeder,
                [
                    "Always Report Everything",
                    1.0,
                    1.0,
                    new[] { TimeOfDay.Morning, TimeOfDay.Afternoon },
                    Array.Empty<string>(),
                    Array.Empty<string>()
                ]);

        context.SaveChanges();

        WitnessProfile profile = context.WitnessProfiles.Single();
        Assert.IsNotNull(profile.IdentityKnownProg);
        Assert.IsNotNull(profile.ReportingMultiplierProg);
        Assert.AreNotEqual(profile.IdentityKnownProg.Id, profile.ReportingMultiplierProg.Id);
        Assert.IsNotNull(context.FutureProgs.Find(profile.IdentityKnownProg.Id));
        Assert.IsNotNull(context.FutureProgs.Find(profile.ReportingMultiplierProg.Id));
    }

    [TestMethod]
    public void LawSeeder_SeedData_WithCreateAi_SeedsAuthorityAiAndRerunsIdempotently()
    {
        using FuturemudDatabaseContext context = BuildContext();
        AddLawSeederPrerequisites(context);

        SeedLawSeeder(context, createAi: "yes");
        SeedLawSeeder(context, createAi: "yes");




        Assert.AreEqual(1, context.ArtificialIntelligences.Count(x => x.Name == "EnforcerTestAuthority"));
        Assert.AreEqual(1, context.ArtificialIntelligences.Count(x => x.Name == "JudgeTestAuthority"));
        Assert.AreEqual(1, context.ArtificialIntelligences.Count(x => x.Name == "LawyerTestAuthority"));
        Assert.AreEqual(1, context.FutureProgs.Count(x => x.FunctionName == "LawyerCanHireTemplateTestAuthority"));
        Assert.AreEqual(1, context.FutureProgs.Count(x => x.FunctionName == "LawyerFeeTemplateTestAuthority"));
        Assert.AreEqual(1, context.FutureProgs.Count(x => x.FunctionName == "LawyerHomeBaseTemplateTestAuthority"));
        Assert.AreEqual(1, context.FutureProgs.Count(x => x.FunctionName == "LawyerBankAccountTemplateTestAuthority"));

        ArtificialIntelligence judgeAi = context.ArtificialIntelligences.Single(x => x.Name == "JudgeTestAuthority");
        ArtificialIntelligence lawyerAi = context.ArtificialIntelligences.Single(x => x.Name == "LawyerTestAuthority");
        FutureProg identifyProg = context.FutureProgs.Single(x => x.FunctionName == "IsIdentityKnownTestAuthority");
        FutureProg feeProg = context.FutureProgs.Single(x => x.FunctionName == "LawyerFeeTemplateTestAuthority");
        FutureProg homeProg = context.FutureProgs.Single(x => x.FunctionName == "LawyerHomeBaseTemplateTestAuthority");
        FutureProg bankProg = context.FutureProgs.Single(x => x.FunctionName == "LawyerBankAccountTemplateTestAuthority");
        FutureProg hireProg = context.FutureProgs.Single(x => x.FunctionName == "LawyerCanHireTemplateTestAuthority");

        StringAssert.Contains(judgeAi.Definition, $"<IdentityProg>{identifyProg.Id}</IdentityProg>");

        StringAssert.Contains(lawyerAi.Definition, $"<CanBeHiredProg>{hireProg.Id}</CanBeHiredProg>");
        StringAssert.Contains(lawyerAi.Definition, $"<FeeProg>{feeProg.Id}</FeeProg>");
        StringAssert.Contains(lawyerAi.Definition, $"<HomeBaseProg>{homeProg.Id}</HomeBaseProg>");
        StringAssert.Contains(lawyerAi.Definition, $"<BankAccountProg>{bankProg.Id}</BankAccountProg>");
    }


	[TestMethod]
	[DoNotParallelize]
	[DataRow("western")]
	[DataRow("tiered")]
	public void LawSeeder_ContrabandRequiresTheCourtsOwnItemTag(string theme)
	{
		using var context = BuildContext();
		AddLawSeederPrerequisites(context);
		context.Tags.Add(new MudSharp.Models.Tag { Name = "TestAuthority Contraband" });
		context.SaveChanges();
		var original = context.Tags.Single().Id;
		SeedLawSeeder(context, theme);
		var restrictionId = context.Tags.Single(x => x.Id != original).Id;
		Assert.AreEqual(0, context.Set<GameItemProtosTags>().Count());
		var gates = context.Laws.AsEnumerable().Where(x => (CrimeTypes)x.CrimeType is
			CrimeTypes.SellingContraband or CrimeTypes.PossessingContraband or CrimeTypes.TrafficingContraband).ToList();
		CollectionAssert.AreEquivalent(new[] { CrimeTypes.SellingContraband, CrimeTypes.PossessingContraband, CrimeTypes.TrafficingContraband },
			gates.Select(x => (CrimeTypes)x.CrimeType).Distinct().ToArray());
		MudSharp.FutureProg.FutureProg.Initialise();
		var world = new Mock<IFuturemud>();
		var restriction = new Mock<ITag>();
		restriction.SetupGet(x => x.Id).Returns(restrictionId);
		var tags = new All<ITag> { restriction.Object };
		world.SetupGet(x => x.Tags).Returns(tags);
		var item = new Mock<MudSharp.GameItems.IGameItem>();
		item.SetupGet(x => x.GetObject).Returns(item.Object);
		item.SetupGet(x => x.Type).Returns(ProgVariableTypes.Item);
		var marked = false;
		item.Setup(x => x.IsA(restriction.Object)).Returns(() => marked);
		foreach (var law in gates)
		{
			Assert.IsTrue(law.CanBeAppliedAutomatically && law.DoNotAutomaticallyApplyRepeats);
			var model = law.LawAppliesProg;
			var prog = new MudSharp.FutureProg.FutureProg(world.Object, model.FunctionName,
				(ProgVariableTypes)model.ReturnType, model.FutureProgsParameters.OrderBy(x => x.ParameterIndex)
					.Select(x => Tuple.Create((ProgVariableTypes)x.ParameterType, x.ParameterName)), model.FunctionText);
			Assert.IsTrue(prog.Compile(), prog.CompileError);
			Assert.AreEqual(false, prog.Execute<bool?>(null, null, null, law.Id, law.Name));
			marked = false;
			Assert.AreEqual(false, prog.Execute<bool?>(null, null, item.Object, law.Id, law.Name));
			marked = true;
			Assert.AreEqual(true, prog.Execute<bool?>(null, null, item.Object, law.Id, law.Name));
		}
	}

	[TestMethod]
	public void LawSeeder_SafeDefaultsAndSeparateCapitalLethalAndReligiousOptions()
	{
		using var context = BuildContext();
		AddLawSeederPrerequisites(context);
		SeedLawSeeder(context, "theocracy", classes: "enforcer citizen slave pet other");
		var first = context.LegalAuthorities.Single();
		var defaults = context.Laws.Where(x => x.LegalAuthorityId == first.Id).ToList();
		Assert.IsFalse(defaults.Any(x => (CrimeTypes)x.CrimeType is CrimeTypes.Blasphemy or CrimeTypes.Apostasy
			or CrimeTypes.Desertion or CrimeTypes.Mutiny));
		Assert.IsTrue(defaults.All(x => !x.PunishmentStrategy.Contains("execute") &&
			!x.EnforcementStrategy.Contains("Lethal")));
		foreach (var law in defaults)
		{
			System.Xml.Linq.XElement.Parse(law.PunishmentStrategy);
		}

		foreach (var type in new[] { CrimeTypes.Kidnapping, CrimeTypes.AttemptedMurder, CrimeTypes.PublicIntoxication })
		{
			Assert.IsFalse(defaults.Single(x => x.CrimeType == (int)type).CanBeAppliedAutomatically);
		}

		Assert.IsTrue(defaults.Single(x => x.CrimeType == (int)CrimeTypes.PublicIntoxication).DoNotAutomaticallyApplyRepeats);
		var choices = BuildLawSeederAnswers("tiered", classes: "noble officer soldier citizen enforcer slave other");
		choices["name"] = "Test Authority";
		choices["religiouslaws"] = "yes";
		choices["capitaloffences"] = "murder";
		choices["lethalforce"] = "Treason";
		choices["attemptedmurder"] = "no";
		var seeder = new LawSeeder();
		var validate = seeder.SeederQuestions.Single(x => x.Id == "lethalforce").Validator;
		Assert.IsFalse(validate("1", context).Success);
		Assert.IsFalse(validate("none, murder", context).Success);
		Assert.IsTrue(validate("treason, Murder", context).Success);
		seeder.SeedData(context, choices);
		var selected = context.Laws.Where(x => x.LegalAuthorityId != first.Id).ToList();
		Assert.AreEqual(context.Tags.Count(), context.Tags.Select(x => x.Id).Distinct().Count());
		Assert.IsTrue(context.WitnessProfiles.AsEnumerable().All(x => x.WitnessProfilesCooperatingAuthorities.Count == 1));
		Assert.IsTrue(context.WitnessProfiles.Any(x => x.WitnessProfilesCooperatingAuthorities.Any(y => y.LegalAuthorityId == first.Id)));
		Assert.AreEqual(context.FutureProgs.Count(), context.FutureProgs.Select(x => x.FunctionName).Distinct().Count());
		Assert.IsTrue(selected.Any(x => x.CrimeType == (int)CrimeTypes.Blasphemy));
		Assert.IsFalse(selected.Any(x => x.CrimeType == (int)CrimeTypes.AttemptedMurder));
		var capital = selected.Single(x => x.PunishmentStrategy.Contains("execute"));
		Assert.AreEqual((int)CrimeTypes.Murder, capital.CrimeType);
		StringAssert.Contains(capital.PunishmentStrategy, "type=\"jail\"");
		Assert.AreEqual(EnforcementStrategy.ArrestAndDetain.DescribeEnum(), capital.EnforcementStrategy);
		Assert.AreEqual((int)CrimeTypes.Treason, selected.Single(x => x.EnforcementStrategy.Contains("Lethal")).CrimeType);
		foreach (var type in new[] { CrimeTypes.Desertion, CrimeTypes.Mutiny })
		{
			var service = selected.Single(x => x.CrimeType == (int)type);
			CollectionAssert.AreEquivalent(new[] { "Officer", "Soldier" },
				service.LawsOffenderClasses.Select(x => x.LegalClass.Name).ToList());
		}

		foreach (var type in new[] { CrimeTypes.Rape, CrimeTypes.SexualAssault, CrimeTypes.Slavery, CrimeTypes.Kidnapping })
		{
			var personal = selected.First(x => x.CrimeType == (int)type);
			Assert.IsTrue(personal.LawsOffenderClasses.Any(x => x.LegalClass.Name == "Citizen"));
		}
	}

	[TestMethod]
	public void LawSeeder_RepairPreservesMovedRenamedDeletedAndEditedRowsAndOffices()
	{
		using var context = BuildContext();
		AddLawSeederPrerequisites(context);
		var answers = BuildLawSeederAnswers();
		answers["religiouslaws"] = "yes";
		var seeder = new LawSeeder();
		seeder.SeedData(context, answers);
		var original = context.LegalAuthorities.Single();
		var second = new LegalAuthority { Name = "Other court", CurrencyId = original.CurrencyId };
		context.LegalAuthorities.Add(second);
		original.AutomaticallyConvict = true;
		context.EnforcementAuthorities.First().Name = "Custom bench";
		context.Laws.First(x => x.CrimeType == (int)CrimeTypes.Blasphemy).LegalAuthority = second;
		var renamed = context.Laws.Single(x => x.Name == "Murder");
		renamed.Name = "Homicide";
		context.Laws.Remove(context.Laws.First(x => x.CrimeType == (int)CrimeTypes.AttemptedMurder));
		var item = context.Laws.First(x => x.CrimeType == (int)CrimeTypes.PossessingContraband);
		item.LawAppliesProg.FunctionText = "return false";
		item.DoNotAutomaticallyApplyRepeats = false;
		var unknown = context.Laws.First(x => x.CrimeType == (int)CrimeTypes.Kidnapping);
		unknown.CanBeAppliedAutomatically = true;
		context.SeederManagedRecords.Remove(context.SeederManagedRecords.Single(x => x.LogicalId == unknown.Id));
		context.SaveChanges();
		context.ChangeTracker.Clear();
		var repair = new Dictionary<string, string> { ["name"] = " TESTAUTHORITY ", ["existing"] = "repair" };
		seeder.SeedData(context, repair);



		context.ChangeTracker.Clear();
		Assert.IsNotNull(context.LegalAuthorities.Find(second.Id));
		Assert.IsTrue(context.LegalAuthorities.Find(original.Id)!.AutomaticallyConvict);
		Assert.IsTrue(context.EnforcementAuthorities.Any(x => x.Name == "Custom bench"));
		Assert.AreEqual(second.Id, context.Laws.Single(x => x.CrimeType == (int)CrimeTypes.Blasphemy).LegalAuthorityId);
		Assert.AreEqual("Homicide", context.Laws.Find(renamed.Id)!.Name);
		Assert.IsFalse(context.Laws.Any(x => x.CrimeType == (int)CrimeTypes.AttemptedMurder));
		Assert.IsFalse(context.Laws.Find(item.Id)!.DoNotAutomaticallyApplyRepeats);
		Assert.AreEqual("return false", context.FutureProgs.Find(item.LawAppliesProgId)!.FunctionText);
		Assert.IsTrue(context.Laws.Find(unknown.Id)!.CanBeAppliedAutomatically);
		Assert.IsTrue(context.Tags.Any(x => x.Name == "TestAuthority Contraband"));
	}

	[TestMethod]
	public void LawSeeder_ExecutionService_PreviewAndHighImpactOptionsDoNotOverwriteAnswerHistory()
	{
		using var context = BuildContext();
		AddLawSeederPrerequisites(context);
		IDatabaseSeeder seeder = new LawSeeder();
		var questions = seeder.Questions.ToList();
		var answers = BuildLawSeederAnswers();
		answers["capitaloffences"] = "Murder";
		answers["lethalforce"] = "Treason";
		var version = new Version(1, 0);
		var install = SeederExecutionService.Execute(context, seeder, questions, answers, version);
		Assert.IsTrue(install.Success, install.Exception?.ToString());
		var history = context.SeederChoices.Count();
		Assert.IsGreaterThan(0, history);
		foreach (var key in new[] { "existing", "capitaloffences", "lethalforce" })
		{
			var question = questions.Single(x => x.Id == key);
			Assert.IsFalse(question.PersistAnswer);
			Assert.IsFalse(context.SeederChoices.Any(x => x.Choice == key));
			Assert.AreEqual(key == "existing" ? "preview" : "none",
				SeederAnswerMemory.GetRememberedAnswer(context, seeder, question, answers));
		}

		var preview = SeederExecutionService.Execute(context, seeder, questions,
			new Dictionary<string, string> { ["name"] = "TestAuthority", ["existing"] = "preview" }, version);
		Assert.IsTrue(preview.Success, preview.Exception?.ToString());
		Assert.AreEqual(history, context.SeederChoices.Count());
		StringAssert.Contains(preview.Message!, "Preview for TestAuthority");
	}

	[TestMethod]
	public void LawSeeder_RepairRequiresExplicitSelectionAndExactBaseline()
	{
		using var context = BuildContext();
		AddLawSeederPrerequisites(context);
		var seeder = new LawSeeder();
		var answers = BuildLawSeederAnswers();
		seeder.SeedData(context, answers);
		var charge = context.Laws.Single(x => x.CrimeType == (int)CrimeTypes.PublicIntoxication);
		var record = context.SeederManagedRecords.Single(x => x.LogicalId == charge.Id);
		// Simulate a previous installer owning the unsafe defaults.
		var fields = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(record.SeedBaseline!)!;
		fields["automatic"] = "True";
		fields["suppress"] = "False";
		SeederManagedRecordReconciler.Reconcile(record, fields, fields, true, new List<string>());
		charge.CanBeAppliedAutomatically = true;
		charge.DoNotAutomaticallyApplyRepeats = false;
		context.SaveChanges();
		context.ChangeTracker.Clear();
		CollectionAssert.AreEquivalent(new[] { "name", "existing" },
			seeder.SeederQuestions.Where(x => x.Filter(context, answers)).Select(x => x.Id).ToList());
		seeder.SeedData(context, answers);
		Assert.IsTrue(context.Laws.Find(charge.Id)!.CanBeAppliedAutomatically);
		answers["existing"] = "repair";
		seeder.SeedData(context, answers);
		context.ChangeTracker.Clear();
		Assert.IsFalse(context.Laws.Find(charge.Id)!.CanBeAppliedAutomatically);
		Assert.IsTrue(context.Laws.Find(charge.Id)!.DoNotAutomaticallyApplyRepeats);
		seeder.SeedData(context, answers);
		Assert.IsFalse(context.Laws.Find(charge.Id)!.CanBeAppliedAutomatically);
		Assert.IsTrue(context.Laws.Find(charge.Id)!.DoNotAutomaticallyApplyRepeats);
	}
    [TestMethod]
    public void LawSeeder_SeedData_AssignsLawAppliesProgToEverySeededLaw()
    {
        using FuturemudDatabaseContext context = BuildContext();
        AddLawSeederPrerequisites(context);

        SeedLawSeeder(context);

        Assert.IsTrue(context.Laws.Any());
        Assert.IsTrue(context.Laws.All(x => x.LawAppliesProgId != null && context.FutureProgs.Any(p => p.Id == x.LawAppliesProgId)));

        Law murderLaw = context.Laws.Single(x => x.Name == "Murder");
        FutureProg murderApplicabilityProg = context.FutureProgs.Single(x => x.Id == murderLaw.LawAppliesProgId);
		Law boobyTrappingLaw = context.Laws.Single(x => x.CrimeType == (int)CrimeTypes.BoobyTrapping);

        Assert.IsFalse(string.IsNullOrWhiteSpace(murderApplicabilityProg.FunctionText));
		Assert.IsTrue(boobyTrappingLaw.CanBeAppliedAutomatically);
		Assert.IsTrue(boobyTrappingLaw.CanBeArrested);
		Assert.IsTrue(boobyTrappingLaw.CanBeOfferedBail);
    }

    [TestMethod]
    public void LawSeeder_SeedData_AutomaticViolentLawsSuppressRepeats()
    {
        using FuturemudDatabaseContext context = BuildContext();
        AddLawSeederPrerequisites(context);

        SeedLawSeeder(context);

        CrimeTypes[] violentCrimeTypes =
        [
            CrimeTypes.Assault,
            CrimeTypes.GreviousBodilyHarm,
            CrimeTypes.Murder
        ];

        foreach (CrimeTypes crimeType in violentCrimeTypes)
        {
            List<Law> laws = context.Laws
                                    .Where(x => x.CrimeType == (int)crimeType)
                                    .Where(x => x.CanBeAppliedAutomatically)
                                    .ToList();

            Assert.IsTrue(laws.Any(), $"Expected at least one automatic law for {crimeType}.");
            Assert.IsTrue(laws.All(x => x.DoNotAutomaticallyApplyRepeats),
                $"Expected automatic {crimeType} laws to suppress repeated applications.");
        }
    }

	[TestMethod]
	[DoNotParallelize]
	public void LawSeeder_FinancialChargesRequireDeliberateAccusation()
	{
		using var context = BuildContext();
		AddLawSeederPrerequisites(context);
		SeedLawSeeder(context);
		foreach (var type in new[] { CrimeTypes.Embezzlement, CrimeTypes.TaxEvasion })
		{
			var laws = context.Laws.Where(x => x.CrimeType == (int)type).ToList();
			Assert.IsTrue(laws.Count > 0 && laws.All(x => !x.CanBeAppliedAutomatically));
		}
		Assert.IsTrue(context.Laws.Any(x => x.CrimeType == (int)CrimeTypes.Theft && x.CanBeAppliedAutomatically));
	}

	[TestMethod]
	[DoNotParallelize]
	public void LawSeeder_TieredApplicability_DoesNotPromoteCriminalMembershipToSocialRank()
	{
		using var context = BuildContext();
		AddLawSeederPrerequisites(context);
		SeedLawSeeder(context, punishmentLevel: "tiered", classes: "noble citizen noncitizen enforcer slave felon criminal pet other");
		MudSharp.FutureProg.FutureProg.Initialise();
		var authority = new Mock<MudSharp.RPG.Law.ILegalAuthority>();
		var authorityId = context.LegalAuthorities.Single().Id;
		authority.SetupGet(x => x.Id).Returns(authorityId);
		authority.SetupGet(x => x.GetObject).Returns(authority.Object);
		authority.SetupGet(x => x.Type).Returns(ProgVariableTypes.LegalAuthority);
		var authorities = new All<MudSharp.RPG.Law.ILegalAuthority>();
		authorities.Add(authority.Object);
		var classes = new Dictionary<string, MudSharp.RPG.Law.ILegalClass>();
		foreach (var model in context.LegalClasses)
		{
			var legalClass = new Mock<MudSharp.RPG.Law.ILegalClass>();
			legalClass.SetupGet(x => x.Id).Returns(model.Id);
			legalClass.SetupGet(x => x.GetObject).Returns(legalClass.Object);
			legalClass.SetupGet(x => x.Type).Returns(ProgVariableTypes.LegalClass);
			legalClass.Setup(x => x.GetProperty("id")).Returns(new NumberVariable(model.Id));
			legalClass.Setup(x => x.GetProperty("priority")).Returns(new NumberVariable(model.LegalClassPriority));
			classes.Add(model.Name, legalClass.Object);
		}
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.LegalAuthorities).Returns(authorities);
		var offender = new Mock<MudSharp.Character.ICharacter>();
		var victim = new Mock<MudSharp.Character.ICharacter>();
		offender.SetupGet(x => x.GetObject).Returns(offender.Object);
		offender.SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
		victim.SetupGet(x => x.GetObject).Returns(victim.Object);
		victim.SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
		var normal = context.Laws.Single(x => x.Name == "Murder");
		var inferior = context.Laws.Single(x => x.Name == "Murder Against Inferior");
		MudSharp.FutureProg.FutureProg Compile(Law law)
		{
			var model = context.FutureProgs.Single(x => x.Id == law.LawAppliesProgId);
			var prog = new MudSharp.FutureProg.FutureProg(world.Object, model.FunctionName, (ProgVariableTypes)model.ReturnType,
				model.FutureProgsParameters.OrderBy(x => x.ParameterIndex).Select(x => Tuple.Create((ProgVariableTypes)x.ParameterType, x.ParameterName)), model.FunctionText);
			Assert.IsTrue(prog.Compile(), prog.CompileError);
			return prog;
		}
		var normalProg = Compile(normal);
		var inferiorProg = Compile(inferior);
		foreach (var (offenderName, victimName, outranks) in new[]
		{
			("Criminal", "Citizen", false), ("Felon", "Citizen", false),
			("Criminal", "Non-Citizen", false), ("Felon", "Non-Citizen", false),
			("Criminal", "Slave", false), ("Noble", "Citizen", true),
			("Citizen", "Felon", true), ("Felon", "Criminal", true), ("Criminal", "Felon", false)
		})
		{
			authority.Setup(x => x.GetLegalClass(offender.Object)).Returns(classes[offenderName]);
			authority.Setup(x => x.GetLegalClass(victim.Object)).Returns(classes[victimName]);
			Assert.AreEqual(!outranks, normalProg.ExecuteBool(offender.Object, victim.Object, null, 1m, "Murder"), $"Normal: {offenderName} -> {victimName}");
			Assert.AreEqual(outranks, inferiorProg.ExecuteBool(offender.Object, victim.Object, null, 1m, "Murder"), $"Inferior: {offenderName} -> {victimName}");
		}
		Assert.IsTrue(context.LegalClasses.Single(x => x.Name == "Criminal").LegalClassPriority > context.LegalClasses.Single(x => x.Name == "Citizen").LegalClassPriority);
	}

    [TestMethod]
    public void LawSeeder_SeedData_Tiered_SplitsVictimBasedCrimesAndLeavesVictimlessCrimesFlat()
    {
        using FuturemudDatabaseContext context = BuildContext();
        AddLawSeederPrerequisites(context);

        SeedLawSeeder(context, punishmentLevel: "tiered");

        Law murderLaw = context.Laws.Single(x => x.Name == "Murder");
        Law murderAgainstInferiorLaw = context.Laws.Single(x => x.Name == "Murder Against Inferior");
        FutureProg murderApplicabilityProg = context.FutureProgs.Single(x => x.Id == murderLaw.LawAppliesProgId);
        FutureProg murderAgainstInferiorApplicabilityProg =
            context.FutureProgs.Single(x => x.Id == murderAgainstInferiorLaw.LawAppliesProgId);

        Assert.AreEqual(EnforcementStrategy.ArrestAndDetain.DescribeEnum(), murderLaw.EnforcementStrategy);
        Assert.AreEqual(EnforcementStrategy.NoActiveEnforcement.DescribeEnum(), murderAgainstInferiorLaw.EnforcementStrategy);
        Assert.IsFalse(murderAgainstInferiorLaw.CanBeArrested);
        Assert.IsFalse(murderAgainstInferiorLaw.CanBeOfferedBail);
        StringAssert.Contains(murderAgainstInferiorLaw.PunishmentStrategy, "type=\"fine\"");
        Assert.IsFalse(murderAgainstInferiorLaw.PunishmentStrategy.Contains("type=\"jail\""));
        Assert.IsFalse(murderAgainstInferiorLaw.PunishmentStrategy.Contains("type=\"execute\""));
        Assert.AreNotEqual(murderApplicabilityProg.Id, murderAgainstInferiorApplicabilityProg.Id);

        Law theftAgainstInferiorLaw = context.Laws.Single(x => x.Name == "Theft Against Inferior");
        StringAssert.Contains(theftAgainstInferiorLaw.PunishmentStrategy, "type=\"fine\"");
        Assert.AreEqual(EnforcementStrategy.NoActiveEnforcement.DescribeEnum(), theftAgainstInferiorLaw.EnforcementStrategy);

        List<Law> gamblingLaws = context.Laws.Where(x => x.CrimeType == (int)CrimeTypes.Gambling).ToList();
        Assert.AreEqual(1, gamblingLaws.Count);
        Assert.AreEqual(0, context.Laws.Count(x => x.Name == "Gambling Against Inferior"));

        FutureProg gamblingApplicabilityProg =
            context.FutureProgs.Single(x => x.Id == gamblingLaws.Single().LawAppliesProgId);
        Assert.IsFalse(gamblingLaws.Single().CanBeAppliedAutomatically);
        StringAssert.Contains(gamblingApplicabilityProg.FunctionText, "gamingkeeper(@criminal, @item, @lawId)");
        Assert.AreEqual(EnforcementStrategy.ArrestAndDetain.DescribeEnum(), gamblingLaws.Single().EnforcementStrategy);
    }
}
