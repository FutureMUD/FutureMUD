#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using ProgVariableTypes = MudSharp.FutureProg.ProgVariableTypes;

namespace MudSharp_Unit_Tests;

[TestClass]
public class UsefulSeederAiPackageTests
{
    private static FuturemudDatabaseContext BuildContext()
    {
        DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new FuturemudDatabaseContext(options);
    }

    private static MudSharp.Models.FutureProg CreateProg(long id, string name, ProgVariableTypes returnType, string text)
    {
        return new MudSharp.Models.FutureProg
        {
            Id = id,
            FunctionName = name,
            FunctionComment = $"{name} test prog",
            FunctionText = text,
            ReturnType = (long)returnType,
            Category = "Tests",
            Subcategory = "UsefulSeeder",
            Public = true,
            AcceptsAnyParameters = false,
            StaticType = 0
        };
    }

    private static void SeedAiPrerequisites(FuturemudDatabaseContext context)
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
        context.FutureProgs.AddRange(
            CreateProg(1, "AlwaysTrue", ProgVariableTypes.Boolean, "return true"),
            CreateProg(2, "AlwaysFalse", ProgVariableTypes.Boolean, "return false"));
        context.SaveChanges();
    }

    private static Dictionary<string, string> BuildAiOnlyAnswers()
    {
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ai"] = "yes",
            ["covers"] = "no",
            ["items"] = "no",
            ["modernitems"] = "no",

            ["autobuilder"] = "no",
            ["hints"] = "no",
            ["dreams"] = "no"
        };
    }

    [TestMethod]
    public void ClassifyAiPackagePresence_NonePartialAndFull_ReturnExpectedStates()
    {
        using FuturemudDatabaseContext context = BuildContext();
        IReadOnlyCollection<string> stockNames = UsefulSeeder.StockAiExampleNamesForTesting;

        Assert.AreEqual(ShouldSeedResult.ReadyToInstall, UsefulSeeder.ClassifyAiPackagePresence(context));

        context.ArtificialIntelligences.Add(new ArtificialIntelligence
        {
            Name = stockNames.First(),
            Type = "Test",
            Definition = "<Definition />"
        });
        context.SaveChanges();
        Assert.AreEqual(ShouldSeedResult.ExtraPackagesAvailable, UsefulSeeder.ClassifyAiPackagePresence(context));

        context.ArtificialIntelligences.RemoveRange(context.ArtificialIntelligences.ToList());
        context.ArtificialIntelligences.AddRange(stockNames.Select((name, index) => new ArtificialIntelligence
        {
            Id = index + 1,
            Name = name,
            Type = "Test",
            Definition = "<Definition />"
        }));
        context.SaveChanges();

        Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, UsefulSeeder.ClassifyAiPackagePresence(context));
    }

    [TestMethod]
    public void SeedData_AiOnlyAnswers_InstallsAllStockExamples()
    {
        using FuturemudDatabaseContext context = BuildContext();
        SeedAiPrerequisites(context);
        var seeder = new UsefulSeeder();
        seeder.SeedData(context, BuildAiOnlyAnswers());
        var installed = context.ArtificialIntelligences.Select(x => new { x.Id, x.Name, x.Type }).ToArray();
        Assert.IsTrue(installed.Any(x => x.Type == "Mount"));
        Assert.AreEqual(installed.Length, installed.Select(x => x.Name).Distinct().Count());
    }

    [TestMethod]
    public void SeedAIExamplesForTesting_InstallsBasicMountRuntimeAi()
    {
        using var context = BuildContext();
        SeedAiPrerequisites(context);
        new UsefulSeeder().SeedAIExamplesForTesting(context);
        var ai = context.ArtificialIntelligences.Single(x => x.Type == "Mount");
        var definition = System.Xml.Linq.XElement.Parse(ai.Definition);
        foreach (var field in new[] { "PermitRiderProg", "PermitControlProg" })
        {
            var progId = (long)definition.Element(field)!;
            Assert.IsNotNull(context.FutureProgs.Find(progId));
        }
        Assert.IsTrue((int)definition.Element("MaximumNumberOfRiders")! > 0);
    }

    [TestMethod]
    public void SeedAIExamplesForTesting_CommandableAuthorizationProgsUseNpcThenCommanderArguments()
    {
        using var context = BuildContext();
        SeedAiPrerequisites(context);
        new UsefulSeeder().SeedAIExamplesForTesting(context);
        MudSharp.FutureProg.FutureProg.Initialise();
        var register = new Moq.Mock<MudSharp.FutureProg.IVariableRegister>();
        register.Setup(x => x.GetType(ProgVariableTypes.Character, "npcownerid")).Returns(ProgVariableTypes.Number);
        var npc = new Moq.Mock<MudSharp.Character.ICharacter>();
        var commander = new Moq.Mock<MudSharp.Character.ICharacter>();
        void Character(Moq.Mock<MudSharp.Character.ICharacter> character, long id)
        {
            character.SetupGet(x => x.Id).Returns(id);
            character.SetupGet(x => x.GetObject).Returns(character.Object);
            character.SetupGet(x => x.Type).Returns(ProgVariableTypes.Character);
            character.Setup(x => x.GetProperty("id")).Returns(new MudSharp.FutureProg.Variables.NumberVariable(id));
        }
        Character(npc, 10);
        Character(commander, 20);
        long ownerId = commander.Object.Id;
        register.Setup(x => x.GetValue(Moq.It.IsAny<MudSharp.FutureProg.IProgVariable>(), "npcownerid"))
            .Returns((MudSharp.FutureProg.IProgVariable item, string _) =>
                new MudSharp.FutureProg.Variables.NumberVariable(ReferenceEquals(item.GetObject, npc.Object) ? ownerId : 0L));
        var clan = new Moq.Mock<MudSharp.Community.IClan>();
        clan.SetupGet(x => x.GetObject).Returns(clan.Object);
        clan.SetupGet(x => x.Type).Returns(ProgVariableTypes.Clan);
        var npcRank = new Moq.Mock<MudSharp.Community.IRank>();
        var commanderRank = new Moq.Mock<MudSharp.Community.IRank>();
        npcRank.SetupGet(x => x.RankNumber).Returns(1);
        commanderRank.SetupGet(x => x.RankNumber).Returns(2);
        var npcMembership = new Moq.Mock<MudSharp.Community.IClanMembership>();
        var commanderMembership = new Moq.Mock<MudSharp.Community.IClanMembership>();
        npcMembership.SetupGet(x => x.Clan).Returns(clan.Object);
        npcMembership.SetupGet(x => x.Rank).Returns(npcRank.Object);
        commanderMembership.SetupGet(x => x.Clan).Returns(clan.Object);
        commanderMembership.SetupGet(x => x.Rank).Returns(commanderRank.Object);
        npc.SetupGet(x => x.ClanMemberships).Returns(new[] { npcMembership.Object });
        commander.SetupGet(x => x.ClanMemberships).Returns(new[] { commanderMembership.Object });
        foreach (var character in new[] { npc, commander })
        {
            character.Setup(x => x.GetProperty("clans")).Returns(new MudSharp.FutureProg.Variables.CollectionVariable(
                new[] { clan.Object }, ProgVariableTypes.Clan));
        }
        var world = new Moq.Mock<MudSharp.Framework.IFuturemud>();
        world.SetupGet(x => x.VariableRegister).Returns(register.Object);
        MudSharp.FutureProg.FutureProg Compile(string name)
        {
            var model = context.FutureProgs.Single(x => x.FunctionName == name);
            var prog = new MudSharp.FutureProg.FutureProg(world.Object, model.FunctionName, (ProgVariableTypes)model.ReturnType,
                model.FutureProgsParameters.OrderBy(x => x.ParameterIndex)
                    .Select(x => Tuple.Create((ProgVariableTypes)x.ParameterType, x.ParameterName)), model.FunctionText);
            Assert.IsTrue(prog.Compile(), prog.CompileError);
            return prog;
        }
        var owner = Compile("IsOwnerCanCommand");
        Assert.IsTrue(owner.ExecuteBool(npc.Object, commander.Object, "test"));
        ownerId = npc.Object.Id;
        Assert.IsFalse(owner.ExecuteBool(npc.Object, commander.Object, "test"));
        var outranks = Compile("OutranksCanCommand");
        Assert.IsTrue(outranks.ExecuteBool(npc.Object, commander.Object, "test"));
        npcRank.SetupGet(x => x.RankNumber).Returns(5);
        Assert.IsFalse(outranks.ExecuteBool(npc.Object, commander.Object, "test"));
    }

    [TestMethod]
    public void SeedAIExamplesForTesting_RerunRestoresMissingExamplesWithoutDuplicates()
    {
        using var context = BuildContext();
        SeedAiPrerequisites(context);
        var seeder = new UsefulSeeder();
        seeder.SeedAIExamplesForTesting(context);
        var missingAi = context.ArtificialIntelligences.First();
        var missingAiName = missingAi.Name;
        var missingProg = context.FutureProgs.First(x => x.FunctionName == "LairScavengerFallbackHome");
        var missingProgName = missingProg.FunctionName;
        context.ArtificialIntelligences.Remove(missingAi);
        context.FutureProgs.Remove(missingProg);
        context.SaveChanges();
        seeder.SeedAIExamplesForTesting(context);
        Assert.AreEqual(1, context.ArtificialIntelligences.Count(x => x.Name == missingAiName));
        Assert.AreEqual(1, context.FutureProgs.Count(x => x.FunctionName == missingProgName));
        Assert.AreEqual(context.ArtificialIntelligences.Count(), context.ArtificialIntelligences.Select(x => x.Name).Distinct().Count());
        Assert.AreEqual(1, context.VariableDefinitions.Count(x => x.Property == "npcownerid"));
        Assert.AreEqual(1, context.VariableDefaults.Count(x => x.Property == "npcownerid"));
    }
}
