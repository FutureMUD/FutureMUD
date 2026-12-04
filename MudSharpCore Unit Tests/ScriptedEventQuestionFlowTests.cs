using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.RPG.ScriptedEvents;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ScriptedEventQuestionFlowTests
{
	[TestMethod]
	public void ResolveNext_UnbranchedQuestion_UsesNextMixedTypeQuestion()
	{
		IScriptedEventMultipleChoiceQuestion first = MultipleChoiceQuestion(10).Object;
		IScriptedEventFreeTextQuestion second = FreeTextQuestion(20).Object;
		IScriptedEventMultipleChoiceQuestion third = MultipleChoiceQuestion(30).Object;
		IScriptedEventQuestion[] questions = [first, second, third];

		Assert.AreSame(second, ScriptedEventQuestionFlow.ResolveNext(questions, first));
	}

	[TestMethod]
	public void ResolveNext_AnswerBranch_SkipsToLaterQuestion()
	{
		IScriptedEventMultipleChoiceQuestion first = MultipleChoiceQuestion(10).Object;
		IScriptedEventFreeTextQuestion second = FreeTextQuestion(20).Object;
		IScriptedEventMultipleChoiceQuestion third = MultipleChoiceQuestion(30).Object;
		Mock<IScriptedEventMultipleChoiceQuestionAnswer> answer = Answer();
		answer.SetupGet(x => x.NextMultipleChoiceQuestionId).Returns(30);
		IScriptedEventQuestion[] questions = [first, second, third];

		Assert.AreSame(third, ScriptedEventQuestionFlow.ResolveNext(questions, first, answer.Object));
	}

	[TestMethod]
	public void ResolveNext_AnswerBranch_CanTargetLaterFreeTextQuestion()
	{
		IScriptedEventMultipleChoiceQuestion first = MultipleChoiceQuestion(10).Object;
		IScriptedEventFreeTextQuestion second = FreeTextQuestion(20).Object;
		Mock<IScriptedEventMultipleChoiceQuestionAnswer> answer = Answer();
		answer.SetupGet(x => x.NextFreeTextQuestionId).Returns(20);

		Assert.AreSame(second, ScriptedEventQuestionFlow.ResolveNext([first, second], first, answer.Object));
	}

	[TestMethod]
	public void ResolveNext_EndBranch_EndsEvent()
	{
		IScriptedEventMultipleChoiceQuestion first = MultipleChoiceQuestion(10).Object;
		IScriptedEventFreeTextQuestion second = FreeTextQuestion(20).Object;
		Mock<IScriptedEventMultipleChoiceQuestionAnswer> answer = Answer();
		answer.SetupGet(x => x.EndsEvent).Returns(true);

		Assert.IsNull(ScriptedEventQuestionFlow.ResolveNext([first, second], first, answer.Object));
	}

	[TestMethod]
	public void ResolveNext_InvalidBackwardBranch_FailsClosed()
	{
		IScriptedEventMultipleChoiceQuestion first = MultipleChoiceQuestion(10).Object;
		IScriptedEventFreeTextQuestion second = FreeTextQuestion(20).Object;
		Mock<IScriptedEventMultipleChoiceQuestionAnswer> answer = Answer();
		answer.SetupGet(x => x.NextMultipleChoiceQuestionId).Returns(10);

		Assert.IsNull(ScriptedEventQuestionFlow.ResolveNext([first, second], second, answer.Object));
	}

	[TestMethod]
	public void ValidateBranchOrder_RejectsBackwardAndMissingTargets()
	{
		Mock<IScriptedEventMultipleChoiceQuestion> source = MultipleChoiceQuestion(10);
		Mock<IScriptedEventFreeTextQuestion> later = FreeTextQuestion(20);
		Mock<IScriptedEventMultipleChoiceQuestionAnswer> answer = Answer();
		answer.SetupGet(x => x.NextMultipleChoiceQuestionId).Returns(10);
		source.SetupGet(x => x.Answers).Returns(new[] { answer.Object });

		Assert.IsFalse(ScriptedEventQuestionFlow.ValidateBranchOrder([source.Object, later.Object], out _));

		answer.SetupGet(x => x.NextMultipleChoiceQuestionId).Returns((long?)null);
		answer.SetupGet(x => x.NextFreeTextQuestionId).Returns(99);
		Assert.IsFalse(ScriptedEventQuestionFlow.ValidateBranchOrder([source.Object, later.Object], out _));
	}

	[TestMethod]
	public void ValidateBranchOrder_AcceptsForwardMixedTypeTarget()
	{
		Mock<IScriptedEventMultipleChoiceQuestion> source = MultipleChoiceQuestion(10);
		Mock<IScriptedEventFreeTextQuestion> target = FreeTextQuestion(20);
		Mock<IScriptedEventMultipleChoiceQuestionAnswer> answer = Answer();
		answer.SetupGet(x => x.NextFreeTextQuestionId).Returns(20);
		source.SetupGet(x => x.Answers).Returns(new[] { answer.Object });

		Assert.IsTrue(ScriptedEventQuestionFlow.ValidateBranchOrder([source.Object, target.Object], out string error), error);
	}

	private static Mock<IScriptedEventMultipleChoiceQuestion> MultipleChoiceQuestion(long id)
	{
		Mock<IScriptedEventMultipleChoiceQuestion> question = new();
		question.SetupGet(x => x.Id).Returns(id);
		return question;
	}

	private static Mock<IScriptedEventFreeTextQuestion> FreeTextQuestion(long id)
	{
		Mock<IScriptedEventFreeTextQuestion> question = new();
		question.SetupGet(x => x.Id).Returns(id);
		return question;
	}

	private static Mock<IScriptedEventMultipleChoiceQuestionAnswer> Answer()
	{
		Mock<IScriptedEventMultipleChoiceQuestionAnswer> answer = new();
		answer.SetupGet(x => x.Id).Returns(40);
		return answer;
	}
}
