#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.CharacterCreation;
using MudSharp.Combat;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.RPG.Merits;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using ProgVariableTypes = MudSharp.FutureProg.ProgVariableTypes;
using PlanarInteractionKind = MudSharp.Planes.PlanarInteractionKind;

namespace MudSharp_Unit_Tests;

[TestClass]
public class StockMeritsSeederTests
{
    private static FuturemudDatabaseContext BuildContext()
    {
        DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new FuturemudDatabaseContext(options);
    }

    private static void SeedAccount(FuturemudDatabaseContext context)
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
    }

    private static FutureProg CreateProg(long id, string name, ProgVariableTypes returnType, string text)
    {
        return new FutureProg
        {
            Id = id,
            FunctionName = name,
            FunctionComment = $"{name} test prog",
            FunctionText = text,
            ReturnType = (long)returnType,
            Category = "Tests",
            Subcategory = "StockMeritsSeeder",
            Public = true,
            AcceptsAnyParameters = false,
            StaticType = 0
        };
    }

    private static TraitDecorator CreateTraitDecorator(long id)
    {
        return new TraitDecorator
        {
            Id = id,
            Name = "Test Decorator",
            Type = "Basic",
            Contents = "<Decorator />"
        };
    }

    private static TraitDefinition CreateTraitDefinition(long id, string name, string traitGroup, int type)
    {
        return new TraitDefinition
        {
            Id = id,
            Name = name,
            Type = type,
            DecoratorId = 1,
            TraitGroup = traitGroup,
            DerivedType = 0,
            ChargenBlurb = $"{name} blurb",
            BranchMultiplier = 1.0,
            Alias = name.ToLowerInvariant(),
            TeachDifficulty = 0,
            LearnDifficulty = 0,
            ValueExpression = "0",
            DisplayOrder = (int)id,
            DisplayAsSubAttribute = false,
            ShowInScoreCommand = true,
            ShowInAttributeCommand = true
        };
    }

    private static BodyProto CreateBodyProto(long id, string name)
    {
        return new BodyProto
        {
            Id = id,
            Name = name,
            ConsiderString = string.Empty,
            LegDescriptionPlural = "legs",
            LegDescriptionSingular = "leg",
            WielderDescriptionPlural = "hands",
            WielderDescriptionSingle = "hand",
            NameForTracking = name
        };
    }

    private static void SeedPrerequisites(FuturemudDatabaseContext context, params string[] omittedTraitNames)
    {
        HashSet<string> omittedTraits = new(omittedTraitNames, StringComparer.OrdinalIgnoreCase);
        SeedAccount(context);
        context.FutureProgs.Add(CreateProg(1, "AlwaysTrue", ProgVariableTypes.Boolean, "return true"));
        context.Races.Add(new Race
        {
            Id = 1,
            Name = "Human",
            Description = "Human test race",
            BaseBodyId = 1,
            AllowedGenders = "Male Female Neuter NonBinary",
            DiceExpression = "1d100",
            CorpseModelId = 0,
            DefaultHealthStrategyId = 0,
            BreathingModel = "Simple",
            CommunicationStrategyType = "HumanoidCommunicationStrategy",
            HandednessOptions = "Left,Right",
            MaximumDragWeightExpression = "100",
            MaximumLiftWeightExpression = "100",
            EatCorpseEmoteText = "@ eat|eats $0.",
            BreathingVolumeExpression = "1",
            HoldBreathLengthExpression = "1"
        });
        context.TraitDecorators.Add(CreateTraitDecorator(1));
        context.TraitDefinitions.AddRange(
            CreateTraitDefinition(1, "Strength", "attribute", 0),
            CreateTraitDefinition(2, "Constitution", "attribute", 0),
            CreateTraitDefinition(3, "Perception", "attribute", 0),
            CreateTraitDefinition(4, "Willpower", "attribute", 0));
        foreach (TraitDefinition trait in context.TraitDefinitions.Local.ToList())
        {
            if (omittedTraits.Contains(trait.Name))
            {
                context.TraitDefinitions.Remove(trait);
            }
        }

        BodyProto body = CreateBodyProto(1, "Humanoid");
        context.BodyProtos.Add(body);
        context.MoveSpeeds.AddRange(
            new MoveSpeed
            {
                Id = 1,
                BodyProto = body,
                BodyProtoId = body.Id,
                Alias = "run",
                FirstPersonVerb = "run",
                ThirdPersonVerb = "runs",
                PresentParticiple = "running",
                PositionId = 1,
                Multiplier = 1.0,
                StaminaMultiplier = 1.0
            },
            new MoveSpeed
            {
                Id = 2,
                BodyProto = body,
                BodyProtoId = body.Id,
                Alias = "sprint",
                FirstPersonVerb = "sprint",
                ThirdPersonVerb = "sprints",
                PresentParticiple = "sprinting",
                PositionId = 1,
                Multiplier = 1.0,
                StaminaMultiplier = 1.0
            });

        context.ChargenScreenStoryboards.Add(new MudSharp.Models.ChargenScreenStoryboard
        {
            Id = 1,
            ChargenStage = (int)ChargenStage.SelectMerits,
            ChargenType = "MeritPicker",
            Order = 1,
            StageDefinition = "<Definition stage=\"select-merits\" />",
            NextStage = 0
        });
        context.SaveChanges();
    }

    [TestMethod]
    public void ShouldSeedData_WithPrerequisitesAndNoStockPackage_ReturnsReadyToInstall()
    {
        using FuturemudDatabaseContext context = BuildContext();
        SeedPrerequisites(context);
        StockMeritsSeeder seeder = new();

        Assert.AreEqual(ShouldSeedResult.ReadyToInstall, seeder.ShouldSeedData(context));
    }

    [TestMethod]
    public void SeedData_RerunDoesNotDuplicateStockMeritsOrHelperProgs()
    {
        using FuturemudDatabaseContext context = BuildContext();
        SeedPrerequisites(context);
        StockMeritsSeeder seeder = new();
        seeder.SeedData(context, new Dictionary<string, string>());
        var merits = context.Merits.OrderBy(x => x.Id).Select(x => new { x.Id, x.Name }).ToArray();
        var progs = context.FutureProgs.OrderBy(x => x.Id).Select(x => new { x.Id, x.FunctionName }).ToArray();
        Assert.IsTrue(merits.Any() && progs.Any());
        Assert.AreEqual(merits.Length, merits.Select(x => x.Name).Distinct().Count());
        Assert.AreEqual(progs.Length, progs.Select(x => x.FunctionName).Distinct().Count());
        seeder.SeedData(context, new Dictionary<string, string>());
        CollectionAssert.AreEqual(merits, context.Merits.OrderBy(x => x.Id).Select(x => new { x.Id, x.Name }).ToArray());
        CollectionAssert.AreEqual(progs, context.FutureProgs.OrderBy(x => x.Id).Select(x => new { x.Id, x.FunctionName }).ToArray());
    }

    [TestMethod]
    public void SeedData_MissingPerceptionAttribute_SkipsInapplicableTraitMeritAndStillCountsAsInstalled()
    {
        using var baseline = BuildContext();
        SeedPrerequisites(baseline);
        new StockMeritsSeeder().SeedData(baseline, new Dictionary<string, string>());
        var perception = baseline.TraitDefinitions.Single(x => x.Name == "Perception").Id;
        var dependent = baseline.Merits.AsEnumerable()
            .Where(x => (long?)XElement.Parse(x.Definition).Attribute("trait") == perception)
            .Select(x => x.Name).ToArray();
        Assert.IsTrue(dependent.Any());
        using var context = BuildContext();
        SeedPrerequisites(context, "Perception");
        var seeder = new StockMeritsSeeder();
        seeder.SeedData(context, new Dictionary<string, string>());
        Assert.IsFalse(context.Merits.Any(x => dependent.Contains(x.Name)));
        Assert.IsTrue(context.Merits.Any());
        Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(context));
    }

    [TestMethod]
    public void SeedData_DoesNotAlterExistingChargenMeritStoryboard()
    {
        using FuturemudDatabaseContext context = BuildContext();
        SeedPrerequisites(context);
        StockMeritsSeeder seeder = new();
        MudSharp.Models.ChargenScreenStoryboard storyboard = context.ChargenScreenStoryboards.Single();
        string originalStageDefinition = storyboard.StageDefinition;
        string originalChargenType = storyboard.ChargenType;
        int originalCount = context.ChargenScreenStoryboards.Count();

        seeder.SeedData(context, new Dictionary<string, string>());

        Assert.AreEqual(originalCount, context.ChargenScreenStoryboards.Count());
        Assert.AreEqual(originalChargenType, context.ChargenScreenStoryboards.Single().ChargenType);
        Assert.AreEqual(originalStageDefinition, context.ChargenScreenStoryboards.Single().StageDefinition);
    }
}
