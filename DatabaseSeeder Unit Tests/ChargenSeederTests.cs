#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.CharacterCreation;
using MudSharp.Database;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using ProgVariableTypes = MudSharp.FutureProg.ProgVariableTypes;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ChargenSeederTests
{
	private static FuturemudDatabaseContext BuildContext()
	{
		DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
			.Options;
		return new FuturemudDatabaseContext(options);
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
			Subcategory = "ChargenSeeder",
			Public = true,
			AcceptsAnyParameters = false,
			StaticType = 0
		};
	}

	private static void SeedAccount(FuturemudDatabaseContext context, long id)
	{
		context.Accounts.Add(new Account
		{
			Id = id,
			Name = $"SeederTest{id}",
			Password = "password",
			Salt = 1,
			AccessStatus = 0,
			Email = $"seeder{id}@example.com",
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

	private static void SeedHumanRace(FuturemudDatabaseContext context)
	{
		context.FutureProgs.Add(CreateProg(1, "AlwaysTrue", ProgVariableTypes.Boolean, "return true"));
		context.BodyProtos.Add(new BodyProto
		{
			Id = 1,
			Name = "Humanoid",
			ConsiderString = string.Empty,
			LegDescriptionPlural = "legs",
			LegDescriptionSingular = "leg",
			WielderDescriptionPlural = "hands",
			WielderDescriptionSingle = "hand",
			NameForTracking = "Humanoid"
		});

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
	}

	private static void SeedPrerequisites(FuturemudDatabaseContext context, params long[] accountIds)
	{
		foreach (long accountId in accountIds.DefaultIfEmpty(1L))
		{
			SeedAccount(context, accountId);
		}

		SeedHumanRace(context);
		context.SaveChanges();
	}

	private static Dictionary<string, string> BuildAnswers(
		string attributeMode = "order",
		string skillMode = "picker",
		string meritsMode = "merit",
		string roleFirst = "race",
		string rpp = "no",
		string bp = "no",
		string classMode = "no",
		string customDescriptions = "no")
	{
		Dictionary<string, string> answers = new()
		{
			["rpp"] = rpp,
			["bp"] = bp,
			["class"] = classMode,
			["role-first"] = roleFirst,
			["attributemode"] = attributeMode,
			["skillmode"] = skillMode,
			["merits"] = meritsMode,
			["customdescs"] = customDescriptions
		};

		if (string.Equals(rpp, "yes", StringComparison.OrdinalIgnoreCase) ||
			string.Equals(rpp, "y", StringComparison.OrdinalIgnoreCase))
		{
			answers["rppname"] = "Roleplay Point/RPP";
		}

		if (string.Equals(classMode, "yes", StringComparison.OrdinalIgnoreCase) ||
			string.Equals(classMode, "y", StringComparison.OrdinalIgnoreCase))
		{
			answers["subclass"] = "no";
		}

		return answers;
	}

	private static MudSharp.Models.ChargenScreenStoryboard GetStage(FuturemudDatabaseContext context, ChargenStage stage)
	{
		return context.ChargenScreenStoryboards.Single(x => x.ChargenStage == (int)stage);
	}

	private static void SeedHealthKnowledgeForChargenIntegration(FuturemudDatabaseContext context)
	{
		FutureProg gate = CreateProg(1000, "HealthCanPickBroadMedicalKnowledgeAtChargen",
			ProgVariableTypes.Boolean, "return @trait.Group == \"Medical\"");
		gate.Category = "Chargen";
		gate.Subcategory = "Knowledge";
		gate.Public = false;
		gate.FutureProgsParameters.Add(new FutureProgsParameter
		{
			FutureProg = gate,
			FutureProgId = gate.Id,
			ParameterIndex = 0,
			ParameterName = "ch",
			ParameterTypeDefinition = ProgVariableTypes.Toon.ToStorageString()
		});
		gate.FutureProgsParameters.Add(new FutureProgsParameter
		{
			FutureProg = gate,
			FutureProgId = gate.Id,
			ParameterIndex = 1,
			ParameterName = "trait",
			ParameterTypeDefinition = ProgVariableTypes.Trait.ToStorageString()
		});
		context.FutureProgs.Add(gate);
		context.Knowledges.Add(new Knowledge
		{
			Id = 1000,
			Name = "Medicine",
			Description = "Medicine",
			LongDescription = "Medicine",
			Type = "Medicine",
			Subtype = "Human",
			LearnableType = 0,
			LearnDifficulty = 0,
			TeachDifficulty = 0,
			LearningSessionsRequired = 0,
			CanAcquireProg = gate,
			CanAcquireProgId = gate.Id
		});
		context.SaveChanges();
	}

	[TestMethod]
	[DataRow("role", "neither", "QuirkSkipper", "SkillSkipper", "KnowledgeSkipper")]
	[DataRow("race", "quirk", "QuirkPicker", "SkillPicker", "KnowledgePickerBySkill")]
	[DataRow("race", "merit", "MeritPicker", "SkillPicker", "KnowledgePickerBySkill")]
	public void SeedData_InstallsScreensForActiveAnswers(string order, string merits, string meritType, string skillType, string knowledgeType)
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		var seeder = new ChargenSeeder();
		var answers = BuildAnswers(roleFirst: order, meritsMode: merits);
		var questions = seeder.SeederQuestions.ToDictionary(x => x.Id);
		Assert.IsTrue(questions["merits"].Validator(merits, context).Success);
		Assert.AreEqual(order == "race", questions["skillmode"].Filter(context, answers));
		if (order == "role") answers.Remove("skillmode");

		seeder.SeedData(context, answers);
		Assert.AreEqual(meritType, GetStage(context, ChargenStage.SelectMerits).ChargenType);
		var skills = GetStage(context, ChargenStage.SelectSkills);
		Assert.AreEqual(skillType, skills.ChargenType);
		Assert.AreEqual("ChargenFreeSkills", XElement.Parse(skills.StageDefinition).Element("FreeSkillsProg")?.Value);
		var knowledge = GetStage(context, ChargenStage.SelectKnowledges);
		Assert.AreEqual(knowledgeType, knowledge.ChargenType);
		Assert.AreEqual("ChargenFreeKnowledges", XElement.Parse(knowledge.StageDefinition).Element("FreeKnowledgesProg")?.Value);
		var disfigurements = GetStage(context, ChargenStage.SelectDisfigurements);
		Assert.AreEqual("DisfigurementSkipper", disfigurements.ChargenType);
		Assert.IsTrue((bool)XElement.Parse(disfigurements.StageDefinition).Element("PickForSpecialApplications")!);
		Assert.AreEqual("SimpleCharacteristicPicker", GetStage(context, ChargenStage.SelectCharacteristics).ChargenType);
		Assert.AreEqual("NoteSkipper", GetStage(context, ChargenStage.SelectNotes).ChargenType);
	}

	[TestMethod]
	public void ShouldSeedData_WithPrerequisitesAndNoChargenPackage_ReturnsReadyToInstall()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context, 7);
		ChargenSeeder seeder = new();

		Assert.AreEqual(ShouldSeedResult.ReadyToInstall, seeder.ShouldSeedData(context));
	}

	[TestMethod]
	public void ShouldSeedData_WithOnlyHelperRecords_ReturnsReadyToInstall()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context, 7);
		long nextProgId = 10;
		foreach (string progName in ChargenSeeder.AlwaysRequiredChargenProgNamesForTesting)
		{
			context.FutureProgs.Add(CreateProg(nextProgId++, progName, ProgVariableTypes.Number, "return 1"));
		}

		context.StaticConfigurations.AddRange(
			new StaticConfiguration
			{
				SettingName = ChargenSeeder.SpecialApplicationCostStaticConfiguration,
				Definition = "0"
			},
			new StaticConfiguration
			{
				SettingName = ChargenSeeder.SpecialApplicationResourceStaticConfiguration,
				Definition = "0"
			});
		context.SaveChanges();
		ChargenSeeder seeder = new();

		Assert.AreEqual(ShouldSeedResult.ReadyToInstall, seeder.ShouldSeedData(context));
		Assert.AreEqual(SeederAssessmentStatus.ReadyToInstall, ((IDatabaseSeeder)seeder).AssessSeedData(context).Status);
	}

	[TestMethod]
	public void SeedData_RerunDoesNotDuplicateChargenStagesOrDefaultStartingLocationRole()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context, 7);
		ChargenSeeder seeder = new();
		ChargenStage[] requiredStages =
		[
			ChargenStage.Welcome,
			ChargenStage.SpecialApplication,
			ChargenStage.SelectRole,
			ChargenStage.SelectRace,
			ChargenStage.SelectEthnicity,
			ChargenStage.SelectGender,
			ChargenStage.SelectCulture,
			ChargenStage.SelectHandedness,
			ChargenStage.SelectBirthday,
			ChargenStage.SelectHeight,
			ChargenStage.SelectWeight,
			ChargenStage.SelectName,
			ChargenStage.SelectDisfigurements,
			ChargenStage.SelectMerits,
			ChargenStage.SelectAttributes,
			ChargenStage.SelectSkills,
			ChargenStage.SelectAccents,
			ChargenStage.SelectKnowledges,
			ChargenStage.SelectCharacteristics,
			ChargenStage.SelectDescription,
			ChargenStage.SelectStartingLocation,
			ChargenStage.SelectNotes,
			ChargenStage.Submit,
			ChargenStage.Menu
		];

		seeder.SeedData(context, BuildAnswers(attributeMode: "order", skillMode: "picker", meritsMode: "merit", roleFirst: "race"));
		var notes = GetStage(context, ChargenStage.SelectNotes);
		notes.ChargenType = "NotePicker";
		const string customNotes = "<Stage><Note Name='History'><Blurb>Your history</Blurb><Prog>AlwaysTrue</Prog></Note></Stage>";
		notes.StageDefinition = customNotes;
		Assert.IsFalse(context.ChargenScreenStoryboards.Any(x => x.ChargenStage == (int)ChargenStage.ChargenQuestions));
		Assert.IsFalse(context.ChargenQuestionnaires.Any());
		const string placement = """{"Id":11,"Name":"Origins","Revision":3,"Enabled":true,"Before":true,"Anchor":9}""";
		const string prompt = """{"Id":21,"QuestionnaireId":11,"Name":"Shelter","Prompt":"Where did you go?"}""";
		const string option = """{"Id":31,"QuestionId":21,"Name":"Home","Tagline":"I returned home."}""";
		context.ChargenQuestionnaires.Add(new() { Id = 11, Name = "Origins", Revision = 3, Definition = placement });
		context.ChargenQuestions.Add(new() { Id = 21, QuestionnaireId = 11, Name = "Shelter", Definition = prompt });
		context.ChargenAnswers.Add(new() { Id = 31, QuestionId = 21, Name = "Home", Definition = option });
		context.SaveChanges();
		seeder.SeedData(context, BuildAnswers(attributeMode: "points", skillMode: "boosts", meritsMode: "quirk", roleFirst: "role", rpp: "yes"));

		foreach (ChargenStage stage in requiredStages)
		{
			Assert.AreEqual(1, context.ChargenScreenStoryboards.Count(x => x.ChargenStage == (int)stage),
				$"Expected a single storyboard for {stage}.");
		}

		Assert.AreEqual(1, context.ChargenRoles.Count(x =>
			x.Type == (int)MudSharp.CharacterCreation.Roles.ChargenRoleType.StartingLocation &&
			x.Name == "Default Starting Location"));
		Assert.AreEqual(7L, context.ChargenRoles.Single(x => x.Name == "Default Starting Location").PosterId);
		Assert.AreEqual("NotePicker", GetStage(context, ChargenStage.SelectNotes).ChargenType);
		Assert.AreEqual(customNotes, GetStage(context, ChargenStage.SelectNotes).StageDefinition);
		Assert.IsFalse(context.ChargenScreenStoryboards.Any(x => x.ChargenStage == (int)ChargenStage.ChargenQuestions));
		Assert.AreEqual(placement, context.ChargenQuestionnaires.AsNoTracking().Single(x => x.Id == 11).Definition);
		Assert.AreEqual(prompt, context.ChargenQuestions.AsNoTracking().Single(x => x.Id == 21 && x.QuestionnaireId == 11).Definition);
		Assert.AreEqual(option, context.ChargenAnswers.AsNoTracking().Single(x => x.Id == 31 && x.QuestionId == 21).Definition);
		Assert.AreEqual("SkillPicker", GetStage(context, ChargenStage.SelectSkills).ChargenType);
		Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(context));
	}

	[TestMethod]
	public void SeedData_AfterHealthContent_ReconcilesFreeKnowledgesAndPreservesBodyOnRerun()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		SeedHealthKnowledgeForChargenIntegration(context);
		ChargenSeeder seeder = new();

		seeder.SeedData(context, BuildAnswers());

		FutureProg target = context.FutureProgs
			.Include(x => x.FutureProgsParameters)
			.Single(x => x.FunctionName == ChargenFreeKnowledgeProgReconciler.ProgName);
		StringAssert.Contains(target.FunctionText, ChargenFreeKnowledgeProgReconciler.HealthStartMarker);
		StringAssert.Contains(target.FunctionText,
			"@HealthCanPickBroadMedicalKnowledgeAtChargen(@ch, @skill)");
		Assert.AreEqual(ProgVariableTypes.Chargen.ToStorageString(),
			target.FutureProgsParameters.Single().ParameterTypeDefinition);

		target.FunctionText = target.FunctionText.Replace(
			"return @knowledges",
			"// Builder-authored rule survives Chargen reruns\nreturn @knowledges",
			StringComparison.Ordinal);
		context.SaveChanges();
		seeder.SeedData(context, BuildAnswers(attributeMode: "points", skillMode: "picker"));

		StringAssert.Contains(target.FunctionText, "// Builder-authored rule survives Chargen reruns");
		Assert.AreEqual(1,
			target.FunctionText.Split(ChargenFreeKnowledgeProgReconciler.HealthStartMarker).Length - 1);
		Assert.AreEqual(1, target.FunctionText.Split("ToKnowledge(\"Medicine\")").Length - 1);
	}

	[TestMethod]
	public void ShouldSeedData_MissingSingleChargenStage_ReturnsExtraPackagesAvailable_AndRerunRepairsIt()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		ChargenSeeder seeder = new();

		seeder.SeedData(context, BuildAnswers());
		MudSharp.Models.ChargenScreenStoryboard submitStage = GetStage(context, ChargenStage.Submit);
		context.ChargenScreenStoryboards.Remove(submitStage);
		context.SaveChanges();

		Assert.AreEqual(ShouldSeedResult.ExtraPackagesAvailable, seeder.ShouldSeedData(context));

		seeder.SeedData(context, BuildAnswers());

		Assert.AreEqual(1, context.ChargenScreenStoryboards.Count(x => x.ChargenStage == (int)ChargenStage.Submit));
		Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(context));
	}

	[TestMethod]
	public void ShouldSeedData_AttributePointBuyWithoutHelperProg_ReturnsExtraPackagesAvailable_AndRerunRepairsIt()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		ChargenSeeder seeder = new();

		seeder.SeedData(context, BuildAnswers(attributeMode: "points", skillMode: "picker", bp: "yes"));
		FutureProg maximumBoostsProg = context.FutureProgs.Single(x => x.FunctionName == "MaximumAttributeBoosts");
		context.FutureProgs.Remove(maximumBoostsProg);
		context.SaveChanges();

		Assert.AreEqual(ShouldSeedResult.ExtraPackagesAvailable, seeder.ShouldSeedData(context));

		seeder.SeedData(context, BuildAnswers(attributeMode: "points", skillMode: "picker", bp: "yes"));

		Assert.AreEqual(1, context.FutureProgs.Count(x => x.FunctionName == "MaximumAttributeBoosts"));
		Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(context));
	}

	[TestMethod]
	public void SeedData_SetsSpecialApplicationStaticConfiguration_AndFallsBackFromBoostsWithoutResources()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		ChargenSeeder seeder = new();

		string result = seeder.SeedData(context, BuildAnswers(attributeMode: "points", skillMode: "boosts", rpp: "no", bp: "no"));

		Assert.IsTrue(result.Contains("free-only mode", StringComparison.OrdinalIgnoreCase));
		Assert.IsTrue(result.Contains("simpler skill picker", StringComparison.OrdinalIgnoreCase));
		Assert.AreEqual("0", context.StaticConfigurations.Single(x => x.SettingName == "SpecialApplicationCost").Definition);
		Assert.AreEqual("0", context.StaticConfigurations.Single(x => x.SettingName == "SpecialApplicationResource").Definition);
		Assert.AreEqual("SkillPicker", GetStage(context, ChargenStage.SelectSkills).ChargenType);

		XElement attributeDefinition = XElement.Parse(GetStage(context, ChargenStage.SelectAttributes).StageDefinition);
		Assert.AreEqual("0", attributeDefinition.Element("MaximumExtraBoosts")?.Value);
		Assert.AreEqual("0", attributeDefinition.Element("BoostResource")?.Value);
	}

	[TestMethod]
	public void SeedData_UsesConfiguredChargenResourceForSpecialApplicationAndSkillBoostScreens()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		ChargenSeeder seeder = new();

		seeder.SeedData(context, BuildAnswers(attributeMode: "points", skillMode: "boosts", rpp: "yes", bp: "no"));

		ChargenResource rppResource = context.ChargenResources.Single(x => x.Alias == "rpp");
		Assert.AreEqual("2", context.StaticConfigurations.Single(x => x.SettingName == "SpecialApplicationCost").Definition);
		Assert.AreEqual(rppResource.Id.ToString(), context.StaticConfigurations.Single(x => x.SettingName == "SpecialApplicationResource").Definition);
		Assert.AreEqual("SkillCostPicker", GetStage(context, ChargenStage.SelectSkills).ChargenType);

		XElement skillDefinition = XElement.Parse(GetStage(context, ChargenStage.SelectSkills).StageDefinition);
		Assert.AreEqual(rppResource.Id.ToString(), skillDefinition.Element("BoostResource")?.Value);
		Assert.AreEqual("1", skillDefinition.Element("FreeBoostResource")?.Value);

		context.FutureProgs.Remove(context.FutureProgs.Single(x => x.FunctionName == "ChargenSkillBoostCost"));
		context.SaveChanges();
		var roleFirst = BuildAnswers(roleFirst: "role", rpp: "yes");
		roleFirst.Remove("skillmode");
		seeder.SeedData(context, roleFirst);
		Assert.AreEqual("SkillCostPicker", GetStage(context, ChargenStage.SelectSkills).ChargenType);
		Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(context));
	}
}
