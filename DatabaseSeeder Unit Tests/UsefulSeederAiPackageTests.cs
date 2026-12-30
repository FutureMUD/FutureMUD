#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.NPC.AI;
using System.Xml.Linq;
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

        Assert.AreEqual(ShouldSeedResult.ExtraPackagesAvailable, UsefulSeeder.ClassifyAiPackagePresence(context));
        SeedAiPrerequisites(context);
        new UsefulSeeder().SeedAIExamplesForTesting(context);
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
	public void SeedAIExamples_UpgradeFromVenueOnly_PlansDormantOperationAndPreservesLocalPolicy()
	{
		using var context = BuildContext();
		SeedAiPrerequisites(context);
		var seeder = new UsefulSeeder();
		seeder.SeedAIExamplesForTesting(context);
		context.GamingOperations.Remove(context.GamingOperations.Single(x => !x.Professional));
		context.SaveChanges();
		Assert.AreEqual(ShouldSeedResult.ExtraPackagesAvailable, UsefulSeeder.ClassifyAiPackagePresence(context));
		seeder.SeedAIExamplesForTesting(context);
		var draft = context.GamingOperations.Single(x => !x.Professional);
		Assert.IsFalse(draft.Enabled || draft.AllowNpcs);
		Assert.IsNull(draft.SurfaceId);
		Assert.IsNull(draft.CalendarId);
		Assert.IsNull(draft.LawId);
		Assert.IsNull(draft.KeeperId);
		Assert.AreEqual(0m, draft.MaximumUnit);
		draft.KeeperProgId = 21;
		draft.LawId = 22;
		draft.SurfaceId = 23;
		draft.Enabled = true;
		context.SaveChanges();
		seeder.SeedAIExamplesForTesting(context);
		context.ChangeTracker.Clear();
		var retained = context.GamingOperations.Single(x => !x.Professional);
		Assert.AreEqual(draft.Id, retained.Id);
		Assert.AreEqual(21L, retained.KeeperProgId);
		Assert.AreEqual(22L, retained.LawId);
		Assert.AreEqual(23L, retained.SurfaceId);
		Assert.IsTrue(retained.Enabled);
		Assert.IsFalse(context.TableGameLicences.Any() || context.TableGameWagers.Any() ||
		               context.GamingRounds.Any() || context.GamingObservations.Any());
	}

	[TestMethod]
	public void SeedAIExamples_MissingHouse_DoesNotBindOrResetLocalSecurity()
	{
		using var context = BuildContext();
		SeedAiPrerequisites(context);
		var seeder = new UsefulSeeder();
		seeder.SeedAIExamplesForTesting(context);
		var site = context.SecuritySites.Single();
		Assert.IsFalse(site.Enabled);
		Assert.IsNull(site.HostId);
		Assert.AreEqual(0, site.Orders);
		Assert.IsTrue(site.Posts.Any() && site.Posts.All(x =>
			x.RoomId is null && x.WorkerId is null && x.JobListingId is null && x.Orders == 0));
		var post = site.Posts.First();
		site.HostId = 973;
		post.RoomId = 182;
		post.Name = "Custom door";
		context.GamingOperations.Remove(context.GamingOperations.Single(x => x.Professional));
		context.SaveChanges();
		Assert.AreEqual(ShouldSeedResult.ExtraPackagesAvailable, UsefulSeeder.ClassifyAiPackagePresence(context));

		seeder.SeedAIExamplesForTesting(context);
		context.ChangeTracker.Clear();
		var house = context.GamingOperations.Single(x => x.Professional);
		Assert.IsFalse(house.Enabled || house.AllowNpcs);
		Assert.IsNull(house.SecuritySiteId);
		Assert.IsNull(house.SurfaceId);
		Assert.AreEqual(0M, house.HouseFee);
		Assert.AreEqual(973L, context.SecuritySites.Single().HostId);
		Assert.AreEqual(182L, context.SecurityPosts.Single(x => x.Name == "Custom door").RoomId);
		Assert.IsFalse(context.SecurityRecords.Any());
	}

	[TestMethod]
	public void SeedAIExamples_MissingVenue_IsInertAndPreservesSubsequentBuilderEdits()
	{
		using var context = BuildContext();
		SeedAiPrerequisites(context);
		var seeder = new UsefulSeeder();
		seeder.SeedAIExamplesForTesting(context);
		var venue = context.GamingVenues.Single();
		Assert.IsFalse(venue.Enabled);
		Assert.IsNull(venue.CalendarId);
		Assert.IsNull(venue.ShopId);
		Assert.IsNull(venue.JobListingId);
		Assert.AreEqual(0m, venue.Fee);
		Assert.IsFalse(context.GamingTables.Any());
		Assert.IsFalse(context.GamingBookings.Any());
		venue.LessonPrompt = "Bring your own three dice.";
		venue.Enabled = true;
		venue.Opens = 15;
		context.SaveChanges();

		seeder.SeedAIExamplesForTesting(context);
		context.ChangeTracker.Clear();
		var saved = context.GamingVenues.Single();
		Assert.AreEqual(venue.Id, saved.Id);
		Assert.AreEqual("Bring your own three dice.", saved.LessonPrompt);
		Assert.AreEqual(15, saved.Opens);
		Assert.IsTrue(saved.Enabled);
		Assert.IsFalse(context.TableGameLicences.Any());
	}

	[TestMethod]
	public void SeedAIExamples_AddingOpponentsPreservesCustomisedPoliciesAndNeverGrantsMoney()
	{
		using var context = BuildContext();
		SeedAiPrerequisites(context);
		var seeder = new UsefulSeeder();
		seeder.SeedAIExamplesForTesting(context);
		var opponents = context.ArtificialIntelligences.Where(x => x.Type == "GamePlayer").ToList();
		var watcher = GamePlayerProfile.FromXml(XElement.Parse(opponents.Single(x => x.Name == "WatchfulGamePlayer").Definition));
		Assert.IsTrue(watcher.Valid && watcher.FocusChance > 0 && watcher.Suspicion > 0);
		Assert.AreEqual(0, watcher.TrickChance);
		Assert.IsFalse(watcher.Invite);
		CollectionAssert.AreEqual(new[] { GameTrick.Glimpse }, watcher.PreferredTricks);
		foreach (var opponent in opponents)
		{
			var profile = GamePlayerProfile.FromXml(XElement.Parse(opponent.Definition));
			Assert.IsFalse(profile.WillWager(1, 1));
		}

		var custom = (new GamePlayerProfile { Currency = 7, UnitLimit = 2, LossLimit = 3 }).ToXml().ToString();
		opponents[0].Definition = custom;
		var other = context.ArtificialIntelligences.First(x => x.Type != "GamePlayer");
		other.Definition = "<Custom/>";
		context.ArtificialIntelligences.Remove(opponents[1]);
		context.SaveChanges();
		seeder.SeedAIExamplesForTesting(context);
		context.ChangeTracker.Clear();
		Assert.AreEqual(custom, context.ArtificialIntelligences.Find(opponents[0].Id)!.Definition);
		Assert.AreEqual("<Custom/>", context.ArtificialIntelligences.Find(other.Id)!.Definition);
		Assert.AreEqual(opponents.Count, context.ArtificialIntelligences.Count(x => x.Type == "GamePlayer"));
		Assert.IsFalse(context.TableGameLicences.Any());
		Assert.IsFalse(context.TableGameWagers.Any());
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
    [DataRow(false)]
    [DataRow(true)]
    public void SeedAIExamplesForTesting_RerunRestoresMissingExamplesWithoutDuplicates(bool clearTracker)
    {
        using var context = BuildContext();
        SeedAiPrerequisites(context);
        var seeder = new UsefulSeeder();
        seeder.SeedAIExamplesForTesting(context);
        var installedNames = context.ArtificialIntelligences.Select(x => x.Name).ToArray();
        CollectionAssert.AllItemsAreUnique(installedNames);
        var missingAi = context.ArtificialIntelligences.Single(x => x.Type == "LairScavenger");
        var missingProgId = (long)XElement.Parse(missingAi.Definition).Element("HomeLocationProg")!;
        var missingProg = context.FutureProgs.Single(x => x.Id == missingProgId);
        var missingProgName = missingProg.FunctionName;
        var missingAiName = missingAi.Name;
        context.ArtificialIntelligences.Remove(missingAi);
        context.FutureProgs.Remove(missingProg);
        context.SaveChanges();
        if (clearTracker)
        {
            context.ChangeTracker.Clear();
        }

        seeder.SeedAIExamplesForTesting(context);
        context.ChangeTracker.Clear();

        CollectionAssert.AreEquivalent(installedNames, context.ArtificialIntelligences.Select(x => x.Name).ToArray());
        var restoredAi = context.ArtificialIntelligences.Single(x => x.Name == missingAiName);
        var restoredProg = context.FutureProgs.Single(x => x.FunctionName == missingProgName);
        Assert.AreEqual(restoredProg.Id, (long)XElement.Parse(restoredAi.Definition).Element("HomeLocationProg")!);
        Assert.AreEqual(1, context.VariableDefinitions.Count(x => x.Property == "npcownerid"));
        Assert.AreEqual(1, context.VariableDefaults.Count(x => x.Property == "npcownerid"));
    }
}
