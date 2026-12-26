using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.FutureProg;
using MudSharp.Menus;
using MudSharp.RPG.ScriptedEvents;

#nullable enable
namespace MudSharp_Unit_Tests;

[TestClass]
public class ScriptedEventSessionTests
{
	[TestMethod]
	public void RetiredSecondaryReturnsToItsLivePrimary()
	{
		var identity = new Mock<ICharacterIdentity>();
		var primary = new Mock<ICharacterInstance>();
		var retired = new Mock<ICharacterInstance>();
		primary.SetupGet(x => x.Identity).Returns(identity.Object);
		primary.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		primary.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		primary.SetupGet(x => x.IsEmbodied).Returns(true);
		primary.SetupGet(x => x.IsControllable).Returns(true);
		primary.SetupGet(x => x.InstanceId).Returns(1L);
		retired.SetupGet(x => x.Identity).Returns(identity.Object);
		retired.SetupGet(x => x.InstanceId).Returns(2L);
		identity.SetupGet(x => x.PrimaryInstance).Returns(primary.Object);
		identity.SetupGet(x => x.Instances).Returns([primary.Object]);

		Assert.AreSame(primary.Object, ScriptedEventMenu.WorldReturnTarget(retired.Object, primary.Object));
		Assert.IsNull(ScriptedEventMenu.WorldReturnTarget(retired.Object, null));
	}

	[TestMethod]
	public void FailedAndHiddenFiltersLeaveOnlyTheActuallySelectableAnswer()
	{
		var character = new Mock<ICharacter>();
		var first = new Mock<IScriptedEventMultipleChoiceQuestionAnswer>();
		var second = new Mock<IScriptedEventMultipleChoiceQuestionAnswer>();
		var third = new Mock<IScriptedEventMultipleChoiceQuestionAnswer>();
		var failed = new Mock<IFutureProg>();
		var hidden = new Mock<IFutureProg>();
		object failureValue = true;
		object hiddenValue = false;
		failed.Setup(x => x.ExecuteWithStatus(out failureValue, It.IsAny<object[]>())).Returns(false);
		hidden.Setup(x => x.ExecuteWithStatus(out hiddenValue, It.IsAny<object[]>())).Returns(true);
		first.SetupGet(x => x.AnswerFilterProg).Returns(failed.Object);
		second.SetupGet(x => x.AnswerFilterProg).Returns(hidden.Object);
		var question = new Mock<IScriptedEventMultipleChoiceQuestion>();
		question.SetupGet(x => x.Answers).Returns([first.Object, second.Object, third.Object]);

		CollectionAssert.AreEqual(new[] { third.Object }, ScriptedEventSession.GetEligibleAnswers(question.Object, character.Object, 1));
	}
}
