#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.FutureProg;
using LiquidInjectionConsequence = MudSharp.Form.Material.LiquidInjectionConsequence;
using MudSharp.Health;
using MudSharp.Models;
using MudSharp.RPG.Checks;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Drug = MudSharp.Models.Drug;
using DbFutureProg = MudSharp.Models.FutureProg;

namespace MudSharp_Unit_Tests;

[TestClass]
public class HealthSeederTests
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
        context.SaveChanges();
    }

    private static void SeedShouldSeedPrerequisites(FuturemudDatabaseContext context)
    {
        context.Races.Add(new Race
        {
            Id = 1,
            Name = "Organic Humanoid",
            Description = "Organic Humanoid test race",
            BaseBodyId = 0,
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
        context.SaveChanges();
    }

    private static Tag AddFumigationStockTagPath(FuturemudDatabaseContext context, long firstId)
    {
        Tag functions = new() { Id = firstId, Name = "Functions" };
        Tag materialFunctions = new() { Id = firstId + 1, Name = "Material Functions", Parent = functions, ParentId = functions.Id };
        Tag medicalCraftStock = new() { Id = firstId + 2, Name = "Medical Craft Stock", Parent = materialFunctions, ParentId = materialFunctions.Id };
        Tag fumigationStock = new() { Id = firstId + 3, Name = "Fumigation Stock", Parent = medicalCraftStock, ParentId = medicalCraftStock.Id };

        context.Tags.AddRange(functions, materialFunctions, medicalCraftStock, fumigationStock);
        return fumigationStock;
    }

    private static FuturemudDatabaseContext BuildHealthSeederInstallContext()
    {
        FuturemudDatabaseContext context = BuildContext();
        SeedAccount(context);
        context.FutureProgs.Add(new DbFutureProg
        {
            Id = 1,
            FunctionName = "AlwaysTrue",
            FunctionComment = "Always true test prog",
            FunctionText = "return true",
            ReturnTypeDefinition = "Boolean",
            Category = "Test",
            Subcategory = "Test",
            Public = true,
            AcceptsAnyParameters = true,
            StaticType = 0
        });
		DbFutureProg freeKnowledgesProg = new()
		{
			Id = 1000,
			FunctionName = ChargenFreeKnowledgeProgReconciler.ProgName,
			FunctionComment = "Free knowledges test prog",
			FunctionText = "var knowledges as knowledge collection\nreturn @knowledges",
			ReturnTypeDefinition = (ProgVariableTypes.Knowledge | ProgVariableTypes.Collection).ToStorageString(),
			Category = "Chargen",
			Subcategory = "Skills",
			Public = false,
			AcceptsAnyParameters = false,
			StaticType = 0
		};
		freeKnowledgesProg.FutureProgsParameters.Add(new FutureProgsParameter
		{
			FutureProg = freeKnowledgesProg,
			FutureProgId = freeKnowledgesProg.Id,
			ParameterIndex = 0,
			ParameterName = "ch",
			ParameterTypeDefinition = ProgVariableTypes.Toon.ToStorageString()
		});
		context.FutureProgs.Add(freeKnowledgesProg);
        context.Tags.AddRange(
            new Tag { Id = 1, Name = "Arterial Clamp" },
            new Tag { Id = 2, Name = "Bonesaw" },
            new Tag { Id = 3, Name = "Forceps" },
            new Tag { Id = 4, Name = "Scalpel" },
            new Tag { Id = 5, Name = "Surgical Suture Needle" },
            new Tag { Id = 6, Name = "Fumigation Stock" });
        AddFumigationStockTagPath(context, 7);

        BodyProto humanoidBody = CreateBody(1, "Humanoid");
        BodyProto organicHumanoidBody = CreateBody(2, "Organic Humanoid");
        organicHumanoidBody.CountsAs = humanoidBody;
        organicHumanoidBody.CountsAsId = humanoidBody.Id;
        BodyProto quadrupedBody = CreateBody(3, "Quadruped Base");
        context.BodyProtos.AddRange(humanoidBody, organicHumanoidBody, quadrupedBody);

        long nextBodypartId = 100;
        nextBodypartId = AddBodyparts(context, humanoidBody, nextBodypartId,
            "lupperarm", "rupperarm", "lforearm", "rforearm", "lhand", "rhand",
            "lthigh", "rthigh", "lshin", "rshin", "lfoot", "rfoot",
            "lthumb", "rthumb", "lindexfinger", "rindexfinger", "lmiddlefinger", "rmiddlefinger",
            "lringfinger", "rringfinger", "lpinkyfinger", "rpinkyfinger",
            "lbigtoe", "rbigtoe", "lindextoe", "rindextoe", "lmiddletoe", "rmiddletoe",
            "lringtoe", "rringtoe", "lpinkytoe", "rpinkytoe");
        nextBodypartId = AddBodyparts(context, organicHumanoidBody, nextBodypartId,
            "brain", "heart", "liver", "spleen", "stomach", "lintestines", "sintestines",
            "rkidney", "lkidney", "rlung", "llung", "trachea", "esophagus",
            "uspinalcord", "mspinalcord", "lspinalcord", "rinnerear", "linnerear");
        AddBodyparts(context, quadrupedBody, nextBodypartId,
            "ruforeleg", "luforeleg", "rfknee", "lfknee", "rlforeleg", "llforeleg",
            "rfhock", "lfhock", "ruhindleg", "luhindleg", "rrknee", "rlknee",
            "rlhindleg", "llhindleg", "rrhock", "lrhock");

        SeedCarrierLiquids(context);
        context.SaveChanges();
        return context;
    }

    private static void SeedCarrierLiquids(FuturemudDatabaseContext context)
    {
        context.Liquids.AddRange(
            CreateCarrierLiquid(1, "water", 0.0, 1.0, "clear water", "clear water"),
            CreateCarrierLiquid(2, "tea", 0.0, 0.98, "dark tea", "brown"),
            CreateCarrierLiquid(3, "watered red wine", 0.04, 0.90, "watered red wine", "dark red"),
            CreateCarrierLiquid(4, "white wine", 0.11, 0.85, "white wine", "pale yellow"));
    }

    private static Liquid CreateCarrierLiquid(long id, string name, double alcohol, double water, string description, string displayColour)
    {
        return new Liquid
        {
            Id = id,
            Name = name,
            Description = description,
            LongDescription = $"Some {description} is here.",
            TasteText = description,
            VagueTasteText = description,
            SmellText = description,
            VagueSmellText = description,
            TasteIntensity = 1.0,
            SmellIntensity = 1.0,
            AlcoholLitresPerLitre = alcohol,
            WaterLitresPerLitre = water,
            FoodSatiatedHoursPerLitre = 0.0,
            DrinkSatiatedHoursPerLitre = 1.0,
            Viscosity = 1.0,
            Density = 1000.0,
            Organic = true,
            ThermalConductivity = 0.6,
            ElectricalConductivity = 0.0,
            SpecificHeatCapacity = 4.2,
            IgnitionPoint = null,
            FreezingPoint = 0.0,
            BoilingPoint = 100.0,
            CountAsQuality = 0,
            DisplayColour = displayColour,
            DampDescription = "damp",
            WetDescription = "wet",
            DrenchedDescription = "drenched",
            DampShortDescription = "damp",
            WetShortDescription = "wet",
            DrenchedShortDescription = "drenched",
            SolventVolumeRatio = 1.0,
            DrugGramsPerUnitVolume = 0.0,
            InjectionConsequence = (int)LiquidInjectionConsequence.Harmful,
            ResidueVolumePercentage = 0.0,
            RelativeEnthalpy = 0.0,
            LeaveResidueInRooms = false,
            SurfaceReactionInfo = string.Empty
        };
    }

    private static BodyProto CreateBody(long id, string name)
    {
        return new BodyProto
        {
            Id = id,
            Name = name,
            WielderDescriptionPlural = "hands",
            WielderDescriptionSingle = "hand",
            ConsiderString = string.Empty,
            LegDescriptionSingular = "leg",
            LegDescriptionPlural = "legs",
            NameForTracking = name,
            PlanarData = string.Empty
        };
    }

    private static long AddBodyparts(FuturemudDatabaseContext context, BodyProto body, long nextId,
        params string[] aliases)
    {
        foreach (string alias in aliases)
        {
            context.BodypartProtos.Add(new BodypartProto
            {
                Id = nextId++,
                Body = body,
                BodyId = body.Id,
                Name = alias,
                Description = alias,
                SeverFormula = string.Empty
            });
        }

        return nextId;
    }

    private static IReadOnlyList<string> ValidateSeededSurgicalDefinitions(FuturemudDatabaseContext context)
    {
        List<string> issues = new();
        HashSet<long> validBodypartIds = context.BodypartProtos
            .Select(x => x.Id)
            .ToHashSet();

        foreach (SurgicalProcedure procedure in context.SurgicalProcedures.OrderBy(x => x.Name))
        {
            if (string.IsNullOrWhiteSpace(procedure.Definition))
            {
                continue;
            }

            XElement root;
            try
            {
                root = XElement.Parse(procedure.Definition);
            }
            catch (Exception ex)
            {
                issues.Add($"{procedure.Name} has invalid XML in its definition: {ex.Message}");
                continue;
            }

            if (root.Name != "Definition")
            {
                issues.Add($"{procedure.Name} has a {root.Name} root instead of Definition.");
                continue;
            }

            XElement? partsElement = root.Element("Parts");
            if (partsElement is null)
            {
                issues.Add($"{procedure.Name} is missing a Parts element.");
                continue;
            }

            XAttribute? forbiddenAttribute = partsElement.Attribute("forbidden");
            if (forbiddenAttribute is null || !bool.TryParse(forbiddenAttribute.Value, out bool forbidden))
            {
                issues.Add($"{procedure.Name} has a Parts element without a valid forbidden attribute.");
                continue;
            }

            List<XElement> partElements = partsElement.Elements("Part").ToList();
            if (!forbidden && !partElements.Any())
            {
                issues.Add($"{procedure.Name} allows only listed targets, but it does not list any Parts.");
            }

            foreach (XElement partElement in partElements)
            {
                if (!long.TryParse(partElement.Value, out long partId) || !validBodypartIds.Contains(partId))
                {
                    issues.Add($"{procedure.Name} references invalid bodypart id '{partElement.Value}'.");
                }
            }

            foreach (XElement unexpectedElement in partsElement.Elements().Where(x => x.Name != "Part"))
            {
                issues.Add($"{procedure.Name} has unexpected element {unexpectedElement.Name} inside Parts.");
            }

            if ((SurgicalProcedureType)procedure.Procedure == SurgicalProcedureType.OrganStabilisation &&
                root.Attribute("requireunconcious") is XAttribute requiresUnconsciousAttribute &&
                !bool.TryParse(requiresUnconsciousAttribute.Value, out _))
            {
                issues.Add($"{procedure.Name} has an invalid requireunconcious attribute.");
            }

            if ((SurgicalProcedureType)procedure.Procedure == SurgicalProcedureType.Decannulation)
            {
                ValidateOptionalBooleanElement("DestroyCannula");
                ValidateOptionalBooleanElement("RequiresFinalisation");
            }

            void ValidateOptionalBooleanElement(string elementName)
            {
                if (root.Element(elementName) is XElement element &&
                    !bool.TryParse(element.Value, out _))
                {
                    issues.Add($"{procedure.Name} has an invalid {elementName} element.");
                }
            }
        }

        return issues;
    }

    [TestMethod]
    public void ValidateDefaultSurgeryTargetAliasesForTesting_CurrentTargets_HasNoIssues()
    {
        IReadOnlyList<string> issues = HealthSeeder.ValidateDefaultSurgeryTargetAliasesForTesting();
        Assert.AreEqual(0, issues.Count, string.Join("\n", issues));
    }

    [TestMethod]
    public void BuildTargetDefinition_OrganicHumanoid_ResolvesInheritedAndLocalBodyparts()
    {
        using FuturemudDatabaseContext context = BuildContext();
        BodyProto humanoidBody = new()
        {
            Id = 1,
            Name = "Humanoid"
        };
        BodyProto organicHumanoidBody = new()
        {
            Id = 2,
            Name = "Organic Humanoid",
            CountsAs = humanoidBody,
            CountsAsId = humanoidBody.Id
        };

        context.BodyProtos.AddRange(humanoidBody, organicHumanoidBody);
        context.BodypartProtos.AddRange(
            new BodypartProto
            {
                Id = 10,
                Body = humanoidBody,
                BodyId = humanoidBody.Id,
                Name = "lupperarm",
                Description = "left upper arm"
            },
            new BodypartProto
            {
                Id = 11,
                Body = organicHumanoidBody,
                BodyId = organicHumanoidBody.Id,
                Name = "brain",
                Description = "brain"
            });

        string definition = HealthSeeder.BuildTargetDefinition(context, organicHumanoidBody, "lupperarm", "brain");
        long[] targetIds = XElement.Parse(definition)
            .Element("Parts")!
            .Elements("Part")
            .Select(x => long.Parse(x.Value))
            .ToArray();

        CollectionAssert.AreEqual(new long[] { 10, 11 }, targetIds);
    }

    [TestMethod]
    [DataRow("primitive")]
    [DataRow("pre-modern")]
    [DataRow("medieval")]
    [DataRow("modern")]
    public void SeedData_AllTechLevels_ProducesValidSurgicalProcedureDefinitions(string techLevel)
    {
        using FuturemudDatabaseContext context = BuildHealthSeederInstallContext();
        HealthSeeder seeder = new();

        seeder.SeedData(context, new Dictionary<string, string>
        {
            ["techlevel"] = techLevel
        });

        IReadOnlyList<string> issues = ValidateSeededSurgicalDefinitions(context);
        Assert.AreEqual(0, issues.Count, string.Join(Environment.NewLine, issues));

        SurgicalProcedure prostheticFitting = context.SurgicalProcedures
            .Include(x => x.SurgicalProcedurePhases)
            .Single(x => x.Procedure == (int)SurgicalProcedureType.InstallProsthetic);
        Assert.AreEqual((int)SurgicalProcedureType.InstallProsthetic, prostheticFitting.Procedure);
        Assert.AreEqual((int)CheckType.InstallProstheticSurgery, prostheticFitting.Check);
        Assert.IsTrue(prostheticFitting.SurgicalProcedurePhases.Any(x => x.PhaseSpecialEffects == "exposed"));
    }

    [TestMethod]
    public void SeedData_HealthKnowledges_UseSkillSpecificChargenAvailabilityProgs()
    {
        var cases = new[]
        {
            (Mode: "primitive", Knowledge: "Medicine", Prog: "HealthCanPickBroadMedicalKnowledgeAtChargen"),
            (Mode: "pre-modern", Knowledge: "Chiurgery", Prog: "HealthCanPickSurgicalKnowledgeAtChargen"),
            (Mode: "medieval", Knowledge: "Veterinary Medicine", Prog: "HealthCanPickCareKnowledgeAtChargen"),
            (Mode: "modern", Knowledge: "Diagnostic Medicine", Prog: "HealthCanPickDiagnosticKnowledgeAtChargen"),
            (Mode: "modern", Knowledge: "Clinical Medicine", Prog: "HealthCanPickCareKnowledgeAtChargen"),
            (Mode: "modern", Knowledge: "Surgery", Prog: "HealthCanPickSurgicalKnowledgeAtChargen")
        };
        foreach (var group in cases.GroupBy(x => x.Mode))
        {
            using var context = BuildHealthSeederInstallContext();
            new HealthSeeder().SeedData(context, new Dictionary<string, string> { ["techlevel"] = group.Key });
            foreach (var test in group)
            {
            var knowledge = context.Knowledges.Include(x => x.CanAcquireProg).ThenInclude(x => x.FutureProgsParameters)
                .Single(x => x.Name == test.Knowledge);
            Assert.IsNotNull(knowledge.CanAcquireProg);
            Assert.AreEqual(test.Prog, knowledge.CanAcquireProg.FunctionName);
            AssertSkillAvailabilityProgShape(knowledge.CanAcquireProg);
            var free = context.FutureProgs.Single(x => x.FunctionName == ChargenFreeKnowledgeProgReconciler.ProgName);
            StringAssert.Contains(free.FunctionText, $"@{test.Prog}(@ch, @skill)");
            StringAssert.Contains(free.FunctionText, "ToKnowledge(\"" + test.Knowledge + "\")");
            }
        }
    }

	[TestMethod]
	public void SeedData_HigherTierRerun_PreservesPriorHealthKnowledgeGrantsWithoutDuplicates()
	{
		using FuturemudDatabaseContext context = BuildHealthSeederInstallContext();
		HealthSeeder seeder = new();

		seeder.SeedData(context, new Dictionary<string, string> { ["techlevel"] = "primitive" });
		var prior = context.Knowledges.Select(x => x.Name).ToArray();
		seeder.SeedData(context, new Dictionary<string, string> { ["techlevel"] = "modern" });

		DbFutureProg target = context.FutureProgs
			.Single(x => x.FunctionName == ChargenFreeKnowledgeProgReconciler.ProgName);
		foreach (string knowledgeName in prior.Concat(context.Knowledges.Select(x => x.Name)).Distinct())
		{
			Assert.AreEqual(1, target.FunctionText.Split($"ToKnowledge(\"{knowledgeName}\")").Length - 1,
				knowledgeName);
		}

		Assert.AreEqual(1,
			target.FunctionText.Split(ChargenFreeKnowledgeProgReconciler.HealthStartMarker).Length - 1);
	}

	[TestMethod]
	public void ShouldSeedData_SafelyRepairableHealthGrantDrift_ReturnsUpdateWithoutLoopingOnUnsafeBody()
	{
		using FuturemudDatabaseContext context = BuildHealthSeederInstallContext();
		context.Races.Add(new Race
		{
			Id = 1,
			Name = "Organic Humanoid",
			Description = "Organic Humanoid test race",
			BaseBodyId = 2,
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
		context.SaveChanges();
		HealthSeeder seeder = new();
		seeder.SeedData(context, new Dictionary<string, string> { ["techlevel"] = "primitive" });
		DbFutureProg target = context.FutureProgs
			.Single(x => x.FunctionName == ChargenFreeKnowledgeProgReconciler.ProgName);

		target.FunctionText = "var knowledges as knowledge collection\nreturn @knowledges";
		context.SaveChanges();
		Assert.AreEqual(ShouldSeedResult.ExtraPackagesAvailable, seeder.ShouldSeedData(context));

		target.FunctionText = "var knowledges as knowledge collection";
		context.SaveChanges();
		Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(context));
	}

    [TestMethod]
    public void SeederQuestions_MedievalWithoutFumigationStock_IsRejected()
    {
        using FuturemudDatabaseContext context = BuildContext();
        HealthSeeder seeder = new();
        var techQuestion = seeder.SeederQuestions.Single(x => x.Id == "techlevel");

        (bool success, string error) = techQuestion.Validator("medieval", context);

        Assert.IsFalse(success);
        StringAssert.Contains(error, "Fumigation Stock");
    }

    private static void AssertSkillAvailabilityProgShape(DbFutureProg prog)
    {
        Assert.AreEqual(ProgVariableTypes.Boolean.ToStorageString(), prog.ReturnTypeDefinition);
        Assert.AreEqual("Chargen", prog.Category);
        Assert.AreEqual("Knowledge", prog.Subcategory);
        Assert.IsFalse(prog.AcceptsAnyParameters);

        FutureProgsParameter[] parameters = prog.FutureProgsParameters
            .OrderBy(x => x.ParameterIndex)
            .ToArray();
        Assert.AreEqual(2, parameters.Length);
        Assert.AreEqual("ch", parameters[0].ParameterName);
        Assert.AreEqual(ProgVariableTypes.Toon.ToStorageString(), parameters[0].ParameterTypeDefinition);
        Assert.AreEqual("trait", parameters[1].ParameterName);
        Assert.AreEqual(ProgVariableTypes.Trait.ToStorageString(), parameters[1].ParameterTypeDefinition);
    }

    [TestMethod]
    public void SeedDrugDeliveryExamplesForTesting_OnlyCreatesItemsForSupportedVectors()
    {
        using FuturemudDatabaseContext context = BuildContext();
        SeedAccount(context);
        context.Drugs.AddRange(
            new Drug { Id = 1, Name = "IngestedOnly", DrugVectors = (int)DrugVector.Ingested, IntensityPerGram = 1.0, RelativeMetabolisationRate = 0.1 },
            new Drug { Id = 2, Name = "TouchedOnly", DrugVectors = (int)DrugVector.Touched, IntensityPerGram = 1.0, RelativeMetabolisationRate = 0.1 },
            new Drug { Id = 3, Name = "InhaledOnly", DrugVectors = (int)DrugVector.Inhaled, IntensityPerGram = 1.0, RelativeMetabolisationRate = 0.1 },
            new Drug { Id = 4, Name = "BothDrug", DrugVectors = (int)(DrugVector.Ingested | DrugVector.Touched | DrugVector.Inhaled), IntensityPerGram = 1.0, RelativeMetabolisationRate = 0.1 });
        context.SaveChanges();

        HealthSeeder seeder = new();
        seeder.SeedDrugDeliveryExamplesForTesting(context);

        Assert.AreEqual(1, context.GameItemComponentProtos.Count(x => x.Name == "Pill_IngestedOnly"));
        Assert.AreEqual(0, context.GameItemComponentProtos.Count(x => x.Name == "TopicalCream_IngestedOnly"));
        Assert.AreEqual(0, context.GameItemComponentProtos.Count(x => x.Name == "Pill_TouchedOnly"));
        Assert.AreEqual(1, context.GameItemComponentProtos.Count(x => x.Name == "TopicalCream_TouchedOnly"));
        Assert.AreEqual(0, context.GameItemComponentProtos.Count(x => x.Name == "Pill_InhaledOnly"));
        Assert.AreEqual(0, context.GameItemComponentProtos.Count(x => x.Name == "TopicalCream_InhaledOnly"));
        Assert.AreEqual(1, context.GameItemComponentProtos.Count(x => x.Name == "Smokeable_InhaledOnly"));
        Assert.AreEqual(1, context.GameItemComponentProtos.Count(x => x.Name == "Pill_BothDrug"));
        Assert.AreEqual(1, context.GameItemComponentProtos.Count(x => x.Name == "TopicalCream_BothDrug"));
        Assert.AreEqual(1, context.GameItemComponentProtos.Count(x => x.Name == "Smokeable_BothDrug"));
    }

    [TestMethod]
    public void ShouldSeedData_ModernTierInstallWithoutOtherTiers_ReturnsMayAlreadyInstalled()
    {
        using var context = BuildHealthSeederInstallContext();
        SeedShouldSeedPrerequisites(context);
        var seeder = new HealthSeeder();
        seeder.SeedData(context, new Dictionary<string, string> { ["techlevel"] = "modern" });
        Assert.IsTrue(context.Knowledges.Any());
        Assert.IsTrue(context.SurgicalProcedures.Any());
        Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(context));
    }

    [TestMethod]
    public void ShouldSeedData_PrimitiveTierInstallWithoutOtherTiers_ReturnsMayAlreadyInstalled()
    {
        using var context = BuildHealthSeederInstallContext();
        SeedShouldSeedPrerequisites(context);
        var seeder = new HealthSeeder();
        seeder.SeedData(context, new Dictionary<string, string> { ["techlevel"] = "primitive" });
        Assert.IsTrue(context.Knowledges.Any());
        Assert.IsTrue(context.SurgicalProcedures.Any());
        Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(context));
    }
}
