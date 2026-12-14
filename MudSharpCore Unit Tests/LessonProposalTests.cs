#nullable enable

using System;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Character;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;

namespace MudSharp_Unit_Tests;

[TestClass]
public class LessonProposalTests
{
	[TestMethod]
	public void Teach_IsAvailableForBothNpcTeachersAndPlayers()
	{
		Assert.IsTrue(NPCCommandTree.Instance.Commands.TCommands.ContainsKey("teach"));
		Assert.IsTrue(PlayerCommandTree.Instance.Commands.TCommands.ContainsKey("teach"));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Accept_WhenSeparated_DoesNotRollOrAddFatigue(bool teachingKnowledge)
	{
		var (world, teacher, student, output) = CreateParticipants();
		teacher.Setup(x => x.ColocatedWith(student.Object)).Returns(false);
		LessonProposal proposal = teachingKnowledge
			? new KnowledgeLessonProposal(teacher.Object, student.Object, Mock.Of<IKnowledge>())
			: new SkillLessonProposal(teacher.Object, student.Object, Mock.Of<ISkillDefinition>());

		proposal.Accept();

		output.Verify(x => x.Send("You must be together for the lesson.", true, false), Times.Once);
		AssertNoRollOrFatigue(world, student);
	}

	[TestMethod]
	public void Accept_WhenEligibilityProgSeparatesParticipants_DoesNotRollOrAddFatigue()
	{
		var (world, teacher, student, output) = CreateParticipants();
		var skill = new Mock<ISkillDefinition>();
		skill.Setup(x => x.CanTeach(teacher.Object)).Returns(true);
		skill.Setup(x => x.CanLearn(student.Object)).Returns(() =>
		{
			teacher.Setup(x => x.ColocatedWith(student.Object)).Returns(false);
			return true;
		});
		teacher.Setup(x => x.HasTrait(skill.Object)).Returns(true);

		new SkillLessonProposal(teacher.Object, student.Object, skill.Object).Accept();

		output.Verify(x => x.Send("You must be together for the lesson.", true, false), Times.Once);
		AssertNoRollOrFatigue(world, student);
	}

	[TestMethod]
	public void Accept_WhenStudentAlreadyKnowsTheSubject_DoesNotRollOrAddFatigue()
	{
		var (world, teacher, student, output) = CreateParticipants();
		var knowledge = Mock.Of<IKnowledge>(x => x.Learnable == LearnableType.LearnableFromTeacher);
		teacher.SetupGet(x => x.Knowledges).Returns([knowledge]);
		student.SetupGet(x => x.Knowledges).Returns([knowledge]);

		var lesson = new KnowledgeLessonProposal(teacher.Object, student.Object, knowledge);
		lesson.Accept();

		Assert.IsFalse(lesson.LessonHeld);
		Assert.AreEqual("The student already knows that subject.", lesson.RefusalReason);
		output.Verify(x => x.Send(lesson.RefusalReason, true, false), Times.Once);
		AssertNoRollOrFatigue(world, student);
	}

	[TestMethod]
	public void Accept_WhenBlockedByFatigue_DoesNotRollOrExtendBlock()
	{
		var (world, teacher, student, output) = CreateParticipants();
		var skill = new Mock<ISkillDefinition>();
		skill.Setup(x => x.CanTeach(teacher.Object)).Returns(true);
		skill.Setup(x => x.CanLearn(student.Object)).Returns(true);
		teacher.Setup(x => x.HasTrait(skill.Object)).Returns(true);
		var blockUntil = RuntimeClock.UtcNow.AddMinutes(5);
		var fatigue = new Mock<ILearningFatigueEffect>();
		fatigue.SetupProperty(x => x.BlockUntil, blockUntil);
		fatigue.SetupProperty(x => x.FatigueDegrees, 1);
		student.Setup(x => x.EffectsOfType<ILearningFatigueEffect>(null)).Returns([fatigue.Object]);

		new SkillLessonProposal(teacher.Object, student.Object, skill.Object).Accept();

		output.Verify(x => x.Send("The student is too fatigued for another lesson right now.", true, false), Times.Once);
		Assert.AreEqual(blockUntil, fatigue.Object.BlockUntil);
		Assert.AreEqual(1, fatigue.Object.FatigueDegrees);
		AssertNoRollOrFatigue(world, student);
	}

	[TestMethod]
	public void SavingEffects_RestoreFractionalCreditAndFatigueUnderCommaDecimalCulture()
	{
		var (world, _, student, _) = CreateParticipants();
		var knowledge = Mock.Of<IKnowledge>(x => x.Id == 7 && x.LearnerSessionsRequired == 3);
		var registry = new Mock<IUneditableAll<IKnowledge>>();
		registry.Setup(x => x.Get(7L)).Returns(knowledge);
		world.SetupGet(x => x.Knowledges).Returns(registry.Object);
		var progress = new IncreasedBranchChance(student.Object);
		Assert.IsFalse(progress.KnowledgeLesson(knowledge, 1.9));
		var fatigue = new LearningFatigueEffect(student.Object, false, 1)
		{
			BlockUntil = RuntimeClock.UtcNow.AddSeconds(90.5)
		};
		var culture = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
			var reloadedProgress = new IncreasedBranchChance(progress.SaveToXml([]), student.Object);
			var reloadedFatigue = new LearningFatigueEffect(fatigue.SaveToXml([]), student.Object);
			Assert.AreEqual((knowledge, 1.9), reloadedProgress.GetKnowledges().Single());
			Assert.AreEqual(1, reloadedFatigue.FatigueDegrees);
			Assert.IsTrue((reloadedFatigue.BlockUntil - fatigue.BlockUntil).Duration() < TimeSpan.FromSeconds(2));
		}
		finally
		{
			CultureInfo.CurrentCulture = culture;
		}
	}

	private static (Mock<IFuturemud> World, Mock<ICharacter> Teacher, Mock<ICharacter> Student, Mock<IOutputHandler> Output)
		CreateParticipants()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var room = Mock.Of<IRoom>();
		var output = new Mock<IOutputHandler>();
		var teacher = new Mock<ICharacter>();
		var student = new Mock<ICharacter>();
		foreach (var actor in new[] { teacher, student })
		{
			actor.SetupGet(x => x.Gameworld).Returns(world.Object);
			actor.SetupGet(x => x.Location).Returns(room);
			actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			actor.SetupGet(x => x.Knowledges).Returns([]);
			actor.Setup(x => x.TraitsOfType(TraitType.Skill)).Returns([]);
			actor.SetupGet(x => x.OutputHandler).Returns(new Mock<IOutputHandler>().Object);
		}

		student.SetupGet(x => x.OutputHandler).Returns(output.Object);
		teacher.Setup(x => x.ColocatedWith(student.Object)).Returns(true);
		return (world, teacher, student, output);
	}

	private static void AssertNoRollOrFatigue(Mock<IFuturemud> world, Mock<ICharacter> student)
	{
		world.Verify(x => x.GetCheck(It.IsAny<CheckType>()), Times.Never);
		student.Verify(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()), Times.Never);
	}
}
