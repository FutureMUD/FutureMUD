#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Communication.Language;
using MudSharp.Construction;
using MudSharp.Form.Audio;
using MudSharp.Framework;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SpokenLanguageUnderstandingTests
{
	[TestMethod]
	[DataRow(false, false, Proximity.Distant)]
	[DataRow(false, true, Proximity.Intimate)]
	[DataRow(true, false, Proximity.Immediate)]
	[DataRow(true, true, Proximity.Intimate)]
	public void FullyUnderstoodBy_WhisperUsesLocalSoundSourceAndRecipientProximity(
		bool relayed, bool addressed, Proximity expected)
	{
		var language = new Mock<ILanguage> { DefaultValue = DefaultValue.Mock };
		var speaker = Mock.Of<IPerceivable>();
		var proxy = Mock.Of<IPerceivable>();
		var source = relayed ? proxy : speaker;
		var listener = new Mock<ILanguagePerceiver>();
		var room = new Mock<IRoom>();
		listener.SetupGet(x => x.Location).Returns(room.Object);
		listener.Setup(x => x.IsSelf(listener.Object)).Returns(true);
		listener.Setup(x => x.CanHear(source)).Returns(true);
		listener.Setup(x => x.GetProximity(speaker)).Returns(Proximity.Distant);
		listener.Setup(x => x.GetProximity(proxy)).Returns(Proximity.Immediate);
		room.Setup(x => x.LocalAudioDifficulty(listener.Object, AudioVolume.Quiet, expected))
			.Returns(Difficulty.VeryHard);
		var listening = new Mock<ICheck>();
		listening.SetReturnsDefault(CheckOutcome.SimpleOutcome(CheckType.LanguageListenCheck, Outcome.MajorFail));
		listener.Setup(x => x.Gameworld.GetCheck(CheckType.LanguageListenCheck)).Returns(listening.Object);
		var speech = new SpokenLanguageInfo(language.Object, Mock.Of<IAccent>(), AudioVolume.Quiet,
			"Wait here.", Outcome.Pass, speaker, addressed ? listener.Object : Mock.Of<IPerceivable>(),
			relayed ? proxy : null);

		Assert.IsFalse(speech.FullyUnderstoodBy(listener.Object));
		room.Verify(x => x.LocalAudioDifficulty(listener.Object, AudioVolume.Quiet, expected), Times.Once());
		var call = listening.Invocations.Single(x => x.Method.Name == nameof(ICheck.Check));
		Assert.AreEqual(Difficulty.VeryHard, call.Arguments[1]);
		Assert.AreSame(source, call.Arguments[2]);
	}

	[TestMethod]
	public void InlineLanguage_LabelsOnlyIntelligibleMarkedPhrases()
	{
		var language = new Mock<ILanguage> { DefaultValue = DefaultValue.Mock };
		language.SetupGet(x => x.Name).Returns("Common");
		language.SetupGet(x => x.UnknownLanguageSpokenDescription).Returns("an unfamiliar tongue");
		var speaker = Mock.Of<IPerceivable>();
		var listener = new Mock<ILanguagePerceiver>();
		listener.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		var check = new Mock<ICheck>();
		check.SetReturnsDefault(CheckOutcome.SimpleOutcome(CheckType.None, Outcome.MajorPass));
		listener.Setup(x => x.Gameworld.GetCheck(It.IsAny<CheckType>())).Returns(check.Object);
		EmoteSpokenLanguageInfo Phrase(bool marked) =>
			new(language.Object, null, AudioVolume.Decent, "Be at peace.", Outcome.Pass, speaker, null)
				{ ShowLanguage = marked };
		string Heard(bool marked = true) => Phrase(marked).ParseFor(listener.Object).RawText();
		StringAssert.Contains(Heard(), "cannot hear");
		listener.Setup(x => x.CanHear(speaker)).Returns(true);
		listener.SetupGet(x => x.Languages).Returns([]);
		var unfamiliar = new Mock<ICheck>();
		unfamiliar.SetReturnsDefault(CheckOutcome.SimpleOutcome(CheckType.SpokenLanguageHearCheck, Outcome.MajorFail));
		listener.Setup(x => x.Gameworld.GetCheck(CheckType.SpokenLanguageHearCheck)).Returns(unfamiliar.Object);
		StringAssert.Contains(Heard(), "unfamiliar tongue");
		Assert.IsFalse(Heard().Contains("Common"));
		listener.SetupGet(x => x.Languages).Returns([language.Object]);
		listener.Setup(x => x.Gameworld.GetCheck(CheckType.SpokenLanguageHearCheck)).Returns(check.Object);
		Assert.AreEqual("in Common, \"Be at peace.\"", Heard());
		Assert.AreEqual("\"Be at peace.\"", Heard(false));
	}

	[TestMethod]
	[DataRow(false, Outcome.Pass, Outcome.Pass, false, 0, 0)]
	[DataRow(true, Outcome.MajorFail, Outcome.Pass, false, 1, 0)]
	[DataRow(true, Outcome.MinorFail, Outcome.Pass, false, 1, 1)]
	[DataRow(true, Outcome.Pass, Outcome.MinorFail, false, 1, 1)]
	[DataRow(true, Outcome.Pass, Outcome.MajorFail, false, 1, 1)]
	[DataRow(true, Outcome.Pass, Outcome.Pass, true, 1, 1)]
	public void FullUnderstanding_RequiresHearingAndCompleteComprehensionWithoutRerolling(
		bool audible, Outcome listen, Outcome hear, bool expected, int listenCalls, int hearCalls)
	{
		var language = new Mock<ILanguage> { DefaultValue = DefaultValue.Mock };
		language.SetupGet(x => x.LanguageObfuscationFactor).Returns(0.2);
		var speaker = Mock.Of<IPerceivable>();
		var target = new Mock<ILanguagePerceiver>();
		target.Setup(x => x.CanHear(speaker)).Returns(audible);
		target.Setup(x => x.IsSelf(target.Object)).Returns(true);
		target.SetupGet(x => x.Languages).Returns([language.Object]);
		target.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		var listening = new Mock<ICheck>();
		listening.SetReturnsDefault(CheckOutcome.SimpleOutcome(CheckType.LanguageListenCheck, listen));
		var comprehension = new Mock<ICheck>();
		comprehension.SetReturnsDefault(CheckOutcome.SimpleOutcome(CheckType.SpokenLanguageHearCheck, hear));
		target.Setup(x => x.Gameworld.GetCheck(CheckType.LanguageListenCheck)).Returns(listening.Object);
		target.Setup(x => x.Gameworld.GetCheck(CheckType.SpokenLanguageHearCheck)).Returns(comprehension.Object);
		var info = new SpokenLanguageInfo(language.Object, Mock.Of<IAccent>(), AudioVolume.Decent,
			"Where is the well?", Outcome.Pass, speaker, target.Object);

		Assert.AreEqual(expected, info.FullyUnderstoodBy(target.Object));
		Assert.AreEqual(listenCalls, listening.Invocations.Count(x => x.Method.Name == nameof(ICheck.Check)));
		Assert.AreEqual(hearCalls, comprehension.Invocations.Count(x => x.Method.Name == nameof(ICheck.Check)));
	}
}
