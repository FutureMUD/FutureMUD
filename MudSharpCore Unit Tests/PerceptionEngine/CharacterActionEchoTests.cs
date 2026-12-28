#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.PerceptionEngine.Outputs;

namespace MudSharp_Unit_Tests.PerceptionEngine;

[TestClass]
public class CharacterActionEchoTests
{
	private sealed class TestAction(ICharacter actor, ICharacter patient)
		: CharacterActionWithTarget(actor, patient, _ => { }, "binding", "@ stop|stops binding $1=0's wounds.",
			"", "general", "")
	{
		public string? Cancellation { get; private set; }

		protected override EmoteOutput GetCancelEmote(string emoteString)
		{
			Cancellation = emoteString;
			return base.GetCancelEmote(emoteString);
		}
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void StateChange_SelfOrPatient_ReportsOneLowercaseReason(bool self)
	{
		var actor = new Mock<ICharacter>();
		var patient = self ? actor : new Mock<ICharacter>();
		var action = new TestAction(actor.Object, patient.Object);
		patient.SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		patient.Raise(x => x.OnStateChanged += null, patient.Object);

		actor.Verify(x => x.RemoveEffect(action, true), Times.Once);
		Assert.AreEqual(self
			? "@ stop|stops binding $1=0's wounds because #0 are|is now unconscious."
			: "@ stop|stops binding $1=0's wounds because $1 $1|are|is now unconscious.", action.Cancellation);
	}
}
