using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.RPG.ScriptedEvents;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ScriptedEventQuestionPathTests
{
	[TestMethod]
	public void FindNextUnanswered_AnsweredLastQuestion_CompletesImmediately()
	{
		var eventData = new Mock<IScriptedEvent>();
		var last = new Mock<IScriptedEventFreeTextQuestion>();
		last.SetupGet(x => x.IsAnswered).Returns(true);
		Assert.IsTrue(ScriptedEventQuestionPath.FindNextUnanswered(eventData.Object, last.Object).Complete);
	}

	[TestMethod]
	public void FindFirstUnanswered_MissingExplicitBranch_IsMalformed()
	{
		var eventData = new Mock<IScriptedEvent>();
		var first = new Mock<IScriptedEventMultipleChoiceQuestion>();
		var answer = new Mock<IScriptedEventMultipleChoiceQuestionAnswer>();
		answer.SetupGet(x => x.NextFreeTextQuestionId).Returns(123);
		first.SetupGet(x => x.ChosenAnswer).Returns(answer.Object);
		first.SetupGet(x => x.IsAnswered).Returns(true);
		eventData.SetupGet(x => x.Questions).Returns([first.Object]);

		Assert.IsTrue(ScriptedEventQuestionPath.FindFirstUnanswered(eventData.Object).Malformed);
	}

	[TestMethod]
	public void FindFirstUnanswered_OverlappingQuestionIdsAcrossTypes_ContinuesToFreeTextQuestion()
	{
		const long overlappingId = 42;
		Mock<IScriptedEventMultipleChoiceQuestion> multipleChoice = new();
		multipleChoice.SetupGet(x => x.Id).Returns(overlappingId);
		multipleChoice.SetupGet(x => x.IsAnswered).Returns(true);
		multipleChoice.SetupGet(x => x.ChosenAnswer).Returns((IScriptedEventMultipleChoiceQuestionAnswer?)null);
		multipleChoice.SetupGet(x => x.ConsequenceState).Returns(0);

		Mock<IScriptedEventFreeTextQuestion> freeText = new();
		freeText.SetupGet(x => x.Id).Returns(overlappingId);
		freeText.SetupGet(x => x.IsAnswered).Returns(false);

		Mock<IScriptedEvent> scriptedEvent = new();
		scriptedEvent.SetupGet(x => x.Questions).Returns(new IScriptedEventQuestion[] { multipleChoice.Object, freeText.Object });
		scriptedEvent.Setup(x => x.ResolveNext(multipleChoice.Object, null)).Returns(freeText.Object);

		ScriptedEventQuestionPathResult result = ScriptedEventQuestionPath.FindFirstUnanswered(scriptedEvent.Object);

		Assert.AreSame(freeText.Object, result.Question);
		Assert.IsFalse(result.Malformed);
	}

	[TestMethod]
	public void FindFirstUnanswered_UncertainChoice_BlocksWithoutReplaying()
	{
		Mock<IScriptedEventMultipleChoiceQuestionAnswer> answer = new();
		Mock<IScriptedEventMultipleChoiceQuestion> question = new();
		question.SetupGet(x => x.Id).Returns(1);
		question.SetupGet(x => x.IsAnswered).Returns(true);
		question.SetupGet(x => x.ChosenAnswer).Returns(answer.Object);
		question.SetupGet(x => x.ConsequenceState).Returns(1);

		Mock<IScriptedEvent> scriptedEvent = new();
		scriptedEvent.SetupGet(x => x.Questions).Returns(new IScriptedEventQuestion[] { question.Object });

		ScriptedEventQuestionPathResult result = ScriptedEventQuestionPath.FindFirstUnanswered(scriptedEvent.Object);

		Assert.IsTrue(result.BlockedByUncertainConsequence);
		Assert.IsNull(result.Question);
		Assert.IsFalse(result.Complete);
	}

	[TestMethod]
	public void FindFirstUnanswered_CyclicAnsweredPath_IsMalformed()
	{
		Mock<IScriptedEventMultipleChoiceQuestion> question = new();
		question.SetupGet(x => x.Id).Returns(1);
		question.SetupGet(x => x.IsAnswered).Returns(true);
		question.SetupGet(x => x.ChosenAnswer).Returns((IScriptedEventMultipleChoiceQuestionAnswer?)null);
		question.SetupGet(x => x.ConsequenceState).Returns(0);

		Mock<IScriptedEvent> scriptedEvent = new();
		scriptedEvent.SetupGet(x => x.Questions).Returns(new IScriptedEventQuestion[] { question.Object });
		scriptedEvent.Setup(x => x.ResolveNext(question.Object, null)).Returns(question.Object);

		ScriptedEventQuestionPathResult result = ScriptedEventQuestionPath.FindFirstUnanswered(scriptedEvent.Object);

		Assert.IsTrue(result.Malformed);
		Assert.IsFalse(result.Complete);
	}
}
