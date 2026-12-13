using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Database;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.PerceptionEngine;
using MudSharp.PerceptionEngine.Outputs;
using MudSharp.PerceptionEngine.Parsers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CombatSeederMessageStyleHelperTests
{
    private static FuturemudDatabaseContext BuildContext()
    {
        DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new FuturemudDatabaseContext(options);
    }

    [TestMethod]
    public void FormatAttackMessage_SentenceStyle_AddsSingleTerminalFullStop()
    {
        const string raw = "@ plunge|plunges $2 deep into $1's throat";

        Assert.AreEqual(
            $"{raw}.",
            CombatSeederMessageStyleHelper.FormatAttackMessage(raw, SeedCombatMessageStyle.Sentences));
        Assert.AreEqual(
            $"{raw}.",
            CombatSeederMessageStyleHelper.FormatAttackMessage($"{raw}.", SeedCombatMessageStyle.Sentences));
    }

    [TestMethod]
    public void BuildDefenseFailure_CompactStyle_UsesInlineJoiner()
    {
        string message = CombatSeederMessageStyleHelper.BuildDefenseFailure(
            SeedCombatMessageStyle.Compact,
            "#1 %1|attempt|attempts to dodge out of the way",
            "hit on &1's {1}");

        Assert.AreEqual(
            ", and #1 %1|attempt|attempts to dodge out of the way but %1|get|gets hit on &1's {1}",
            message);
    }

    [TestMethod]
    public void BuildDefenseFailure_SparseStyle_UsesSeparateHitLine()
    {
        string message = CombatSeederMessageStyleHelper.BuildDefenseFailure(
            SeedCombatMessageStyle.Sparse,
            "#1 %1|attempt|attempts to parry with $3",
            "hit on &1's {1}");

        Assert.AreEqual(
            ".\n#1 %1|attempt|attempts to parry with $3.\n#1 %1|get|gets hit on &1's {1}",
            message);
    }

    [TestMethod]
    [DataRow(Gender.Male, "He tries to slip clear but fails.", "He gets hit.")]
    [DataRow(Gender.Female, "She tries to slip clear but fails.", "She gets hit.")]
    [DataRow(Gender.NonBinary, "They try to slip clear but fail.", "They get hit.")]
    public void SparseDefenseFailure_RendersSeparateSentencesWithDefenderAgreement(Gender gender,
        string thirdPersonAttempt, string thirdPersonHit)
    {
        var attacker = CreateViewer("the attacker");
        var defender = CreateViewer("the defender");
        var observer = CreateViewer("the observer");
        defender.Setup(x => x.ApparentGender(It.IsAny<IPerceiver>())).Returns(Gendering.Get(gender));

        var attack = CombatSeederMessageStyleHelper.FormatAttackMessage("@ lunge|lunges at $1",
            SeedCombatMessageStyle.Sparse);
        var defense = CombatSeederMessageStyleHelper.BuildDefenseFailure(SeedCombatMessageStyle.Sparse,
            "#1 %1|try|tries to slip clear but %1|fail|fails", "hit");
        var emote = new Emote(attack + defense, attacker.Object, attacker.Object, defender.Object);
        var output = new EmoteOutput(emote, style: OutputStyle.CombatMessage);

        Assert.IsTrue(emote.Valid, emote.ErrorMessage);
        Assert.AreEqual($"You lunge at the defender.\n{thirdPersonAttempt}\n{thirdPersonHit}", Render(attacker.Object));
        Assert.AreEqual("The attacker lunges at you.\nYou try to slip clear but fail.\nYou get hit.", Render(defender.Object));
        Assert.AreEqual($"The attacker lunges at the defender.\n{thirdPersonAttempt}\n{thirdPersonHit}", Render(observer.Object));

        string Render(IPerceiver viewer) => output.ParseFor(viewer).RawText().Replace("\r", "").Trim();

        static Mock<IPerceiver> CreateViewer(string description)
        {
            var viewer = new Mock<IPerceiver>();
            viewer.Setup(x => x.IsSelf(viewer.Object)).Returns(true);
            viewer.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
                It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(description);
            viewer.SetupGet(x => x.InnerLineFormatLength).Returns(120);
            return viewer;
        }
    }

    [TestMethod]
    public void BuildDefenseFailure_BeHitCompactStyle_UsesAndIsHitJoiner()
    {
        string message = CombatSeederMessageStyleHelper.BuildDefenseFailure(
            SeedCombatMessageStyle.Compact,
            "#1 %1|offer|offers no defense",
            "hit on &1's {1}",
            SeedCombatHitVerb.BeHit);

        Assert.AreEqual(
            ", and #1 %1|offer|offers no defense and %1|are|is hit on &1's {1}",
            message);
    }

    [TestMethod]
    public void RepresentativeComposition_NaturalAndRangedMessages_AreGrammatical()
    {
        string natural = CombatSeederMessageStyleHelper.FormatAttackMessage(
            "@ rake|rakes &0's {0} across $1 with @hand precision",
            SeedCombatMessageStyle.Sentences);
        string renderedNatural = string.Format(natural, "claws").Replace("@hand", "left");
        Assert.AreEqual("@ rake|rakes &0's claws across $1 with left precision.", renderedNatural);

        string ranged = string.Format(
            CombatSeederMessageStyleHelper.FormatStandaloneMessage("@ stand|stands and {0} $2 at $1"),
            "fire|fires");
        Assert.AreEqual("@ stand|stands and fire|fires $2 at $1.", ranged);
    }

    [TestMethod]
    public void GetRecordedChoice_CombatSeederHistory_ReturnsLatestRecordedAnswer()
    {
        using FuturemudDatabaseContext context = BuildContext();
        context.SeederChoices.AddRange(
            new SeederChoice
            {
                Id = 1,
                Seeder = "Combat Seeder",
                Choice = "messagestyle",
                Answer = "sentences",
                Version = "1.0.0",
                DateTime = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new SeederChoice
            {
                Id = 2,
                Seeder = "Combat Seeder",
                Choice = "messagestyle",
                Answer = "sparse",
                Version = "1.0.0",
                DateTime = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc)
            },
            new SeederChoice
            {
                Id = 3,
                Seeder = "Animal Seeder",
                Choice = "messagestyle",
                Answer = "compact",
                Version = "1.0.0",
                DateTime = new DateTime(2026, 3, 3, 0, 0, 0, DateTimeKind.Utc)
            });
        context.SaveChanges();

        Assert.AreEqual("sparse", CombatSeederMessageStyleHelper.GetRecordedChoice(context));
    }

    [TestMethod]
    public void MergeQuestionAnswersWithRecordedChoice_MissingMessagestyle_AddsCombatSeederAnswer()
    {
        using FuturemudDatabaseContext context = BuildContext();
        context.SeederChoices.Add(new SeederChoice
        {
            Id = 1,
            Seeder = "Combat Seeder",
            Choice = "messagestyle",
            Answer = "sparse",
            Version = "1.0.0",
            DateTime = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc)
        });
        context.SaveChanges();

        Dictionary<string, string> answers = new(StringComparer.OrdinalIgnoreCase)
        {
            ["model"] = "full"
        };

        IReadOnlyDictionary<string, string> effectiveAnswers = CombatSeederMessageStyleHelper.MergeQuestionAnswersWithRecordedChoice(context, answers);

        Assert.AreEqual("sparse", effectiveAnswers["messagestyle"]);
        Assert.AreEqual("full", effectiveAnswers["model"]);
    }

    [TestMethod]
    public void NonHumanSeederQuestions_MessagestyleFilter_UsesCombatSeederChoiceWhenPresent()
    {
        using FuturemudDatabaseContext context = BuildContext();
        (string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter, Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator) question = NonHumanSeederQuestions.GetQuestions().First(x => x.Id == "messagestyle");

        Assert.IsTrue(question.Filter(context, new Dictionary<string, string>()),
            "Without a recorded combat seeder choice, the non-human seeder should still ask the question.");

        context.SeederChoices.Add(new SeederChoice
        {
            Id = 1,
            Seeder = "Combat Seeder",
            Choice = "messagestyle",
            Answer = "compact",
            Version = "1.0.0",
            DateTime = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc)
        });
        context.SaveChanges();

        Assert.IsFalse(question.Filter(context, new Dictionary<string, string>()),
            "Once the combat seeder has recorded a message style, non-human seeders should reuse it instead of re-asking.");
    }
}
