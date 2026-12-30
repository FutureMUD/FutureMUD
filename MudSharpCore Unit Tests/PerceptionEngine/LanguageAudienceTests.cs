#nullable enable

using System;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Communication.Language;
using MudSharp.Communication.Language.DifficultyModels;
using MudSharp.Communication.Language.Scramblers;
using MudSharp.Computers;
using MudSharp.Construction;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Audio;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.PerceptionEngine;
using MudSharp.PerceptionEngine.Outputs;
using MudSharp.PerceptionEngine.Parsers;
using MudSharp.Planes;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests.PerceptionEngine;

[TestClass]
public class LanguageAudienceTests
{
	private const string Words = "Meet at the eastern gate.";

	[TestMethod]
	[DataRow("Old Tongue", true, true)]
	[DataRow("42", true, true)]
	[DataRow("old tongue", true, false)]
	[DataRow("Old Tongue", false, false)]
	[DataRow("Old", true, true)]
	public void PreferredSpeech_ResolvesEachQuoteWithoutChangingSpeak(string requested, bool learned, bool usable)
	{
		var common = Languages().Spoken.Object;
		var local = Mock.Of<IAccent>(x => x.Language == common);
		var old = Languages().Spoken;
		old.SetupGet(x => x.Id).Returns(42);
		old.SetupGet(x => x.Name).Returns("Old Tongue");
		var first = Mock.Of<IAccent>(x => x.Language == old.Object);
		var preferred = Mock.Of<IAccent>(x => x.Language == old.Object);
		old.SetupGet(x => x.Accents).Returns([first, preferred]);
		var speaker = new Mock<ICharacter>();
		speaker.SetupGet(x => x.CurrentLanguage).Returns(common);
		speaker.SetupGet(x => x.CurrentAccent).Returns(local);
		speaker.SetupGet(x => x.Languages).Returns(learned ? [common, old.Object] : [common]);
		speaker.SetupGet(x => x.Accents).Returns(usable ? [local, first, preferred] : [local]);
		speaker.Setup(x => x.PreferredAccent(old.Object)).Returns(preferred);
		var check = LanguageCheck();
		speaker.Setup(x => x.Gameworld.GetCheck(CheckType.SpokenLanguageSpeakCheck)).Returns(check.Object);
		var template = $"@ call|calls [lang={requested}]\"{Words}\" and add|adds \"Before sunset.\"";
		var emote = new PlayerEmote(template, speaker.Object);
		Assert.IsTrue(emote.Valid, emote.ErrorMessage);
		var speech = emote.LanguageTokens.Select(x => (EmoteSpokenLanguageInfo)x.LanguageInfo).ToList();
		Assert.HasCount(2, speech);
		var useOld = learned && usable && requested != "Old";
		Assert.AreSame(useOld ? old.Object : common, speech[0].Language);
		Assert.AreSame(useOld ? preferred : local, speech[0].Accent);
		Assert.IsTrue(speech[0].ShowLanguage);
		Assert.AreSame(common, speech[1].Language);
		Assert.AreSame(local, speech[1].Accent);
		Assert.IsFalse(speech[1].ShowLanguage);
		var canonical = emote.ParseFor(null).RawText();
		StringAssert.Contains(canonical, $"in {(useOld ? "Old Tongue" : "Common")}, \"{Words}\"");
		Assert.IsFalse(canonical.Contains("[lang=", StringComparison.OrdinalIgnoreCase));
		var fixedSpeech = new FixedLanguageEmote(template, speaker.Object, common, local);
		Assert.IsTrue(fixedSpeech.LanguageTokens.All(x => x.LanguageInfo.Language == common));
		Assert.IsFalse(speaker.Invocations.Any(x => x.Method.Name is "set_CurrentLanguage" or "set_CurrentAccent" or
			"SetPreferredAccent" or "LearnAccent" or "LearnLanguage"));
	}

	[TestMethod]
	public void PreferredSpeech_RespectsLanguageRestrictionsAndNeverLeaksUnvoicedWords()
	{
		var speaker = new Mock<ICharacter>();
		var template = $"@ call|calls [lang=Common]\"{Words}\"";
		var voiceless = new Emote(template, speaker.Object);
		Assert.IsEmpty(voiceless.LanguageTokens);
		Assert.IsFalse(voiceless.ParseFor(null).RawText().Contains(Words, StringComparison.Ordinal));
		var common = Languages().Spoken.Object;
		speaker.SetupGet(x => x.Languages).Returns([common]);
		var rejected = new Emote(template, speaker.Object, PermitLanguageOptions.LanguageIsError);
		Assert.IsFalse(rejected.Valid);
		var muffled = new Emote(template, speaker.Object, PermitLanguageOptions.LanguageIsMuffling);
		Assert.IsTrue(muffled.Valid, muffled.ErrorMessage);
		var observer = new Mock<IPerceiver>();
		observer.Setup(x => x.CanHear(speaker.Object)).Returns(true);
		Assert.IsFalse(muffled.ParseFor(observer.Object).RawText().Contains(Words, StringComparison.Ordinal));
		Assert.AreEqual(PermitLanguageOptions.LanguageIsMuffling, muffled.LanguageTokens.Single().PermitLanguageOptions);
		speaker.Verify(x => x.Gameworld.GetCheck(CheckType.SpokenLanguageSpeakCheck), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void LanguageOutputs_DistinguishNullObserverFromARealObserverWithoutLanguage(bool signed)
	{
		var speaker = new DummyPerceiver("a traveller");
		var languages = Languages();
		var info = Language(signed, speaker, languages, Mock.Of<IAccent>());
		var action = new Emote(signed ? "@ sign|signs" : "@ say|says", speaker);
		var gesture = new Emote("with a wave", speaker);
		IRecordableLanguageOutput[] outputs =
		[
			new LanguageOutput(action, info, gesture),
			new PriorLanguageOutput(action, info, gesture)
		];
		var observer = new Mock<IPerceiver>();
		foreach (var output in outputs)
		{
			observer.Setup(x => x.CanHear(speaker)).Returns(false);
			observer.Setup(x => x.CanSee(speaker, PerceiveIgnoreFlags.None)).Returns(false);
			StringAssert.Contains(output.ParseFor(observer.Object), signed ? "cannot see clearly" : "cannot hear");
			observer.Setup(x => x.CanHear(speaker)).Returns(!signed);
			observer.Setup(x => x.CanSee(speaker, PerceiveIgnoreFlags.None)).Returns(signed);
			var perceived = output.ParseFor(observer.Object);
			Assert.IsTrue(perceived.Contains("with a wave", StringComparison.OrdinalIgnoreCase));
			StringAssert.Contains(perceived, "cannot understand");
			Assert.IsFalse(perceived.Contains(Words, StringComparison.Ordinal));
			var canonical = output.ParseFor(null);
			StringAssert.Contains(canonical, signed ? $"«{Words}»" : $"\"{Words}\"");
			Assert.IsTrue(canonical.Contains("with a wave", StringComparison.OrdinalIgnoreCase));
			StringAssert.Contains(output.RawString, Words);
		}
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void PlayerEmote_UsesTheSameAudiencePolicyForSpeechAndSigning(bool signed)
	{
		var languages = Languages();
		var speaker = new Mock<ICharacter>();
		speaker.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		speaker.SetupGet(x => x.CurrentLanguage).Returns(languages.Spoken.Object);
		speaker.SetupGet(x => x.CurrentSignedLanguage).Returns(languages.Signed.Object);
		speaker.SetupGet(x => x.CurrentSignedLanguageVariety).Returns(languages.Variety.Object);
		languages.Signed.Setup(x => x.EvaluateArticulation(speaker.Object.Body))
			.Returns(SignedLanguageArticulationResult.Success());
		var world = new Mock<IFuturemud>();
		speaker.SetupGet(x => x.Gameworld).Returns(world.Object);
		var check = LanguageCheck();
		world.Setup(x => x.GetCheck(It.IsAny<CheckType>())).Returns(check.Object);
		var emote = new PlayerEmote(signed ? $"signs `{Words}`" : $"says \"{Words}\"", speaker.Object);

		Assert.IsTrue(emote.Valid, emote.ErrorMessage);
		var observer = new Mock<IPerceiver>();
		observer.Setup(x => x.CanHear(speaker.Object)).Returns(!signed);
		observer.Setup(x => x.CanSee(speaker.Object, PerceiveIgnoreFlags.None)).Returns(signed);
		var rendered = emote.ParseFor(observer.Object).RawText();
		StringAssert.Contains(rendered, "cannot understand");
		Assert.IsFalse(rendered.Contains(Words, StringComparison.Ordinal));
		StringAssert.Contains(emote.ParseFor(null).RawText(), signed ? $"«{Words}»" : $"\"{Words}\"");
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void ComprehensionEffect_RequiresTheLanguageChannelForSpeechAndSigning(bool signed)
	{
		var speaker = new DummyPerceiver("a traveller");
		var receiver = new Mock<ICharacter>();
		var effect = new Mock<IComprehendLanguageEffect>();
		effect.Setup(x => x.Applies()).Returns(true);
		receiver.Setup(x => x.EffectsOfType<IComprehendLanguageEffect>(
			It.IsAny<Predicate<IComprehendLanguageEffect>>())).Returns([effect.Object]);
		receiver.SetupGet(x => x.InnerLineFormatLength).Returns(120);
		var info = Language(signed, speaker, Languages());

		var obscured = info.ParseFor(receiver.Object);
		StringAssert.Contains(obscured, signed ? "cannot see clearly" : "cannot hear");
		receiver.Setup(x => x.CanHear(speaker)).Returns(!signed);
		receiver.Setup(x => x.CanSee(speaker, PerceiveIgnoreFlags.None)).Returns(signed);
		StringAssert.Contains(info.ParseFor(receiver.Object), Words);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	[DoNotParallelize]
	public void LiveAndRecordedLanguage_UseTheCurrentMaskAndComprehension(bool signed)
	{
		var languages = Languages();
		languages.Spoken.SetupGet(x => x.LanguageObfuscationFactor).Returns(0.2);
		languages.Signed.SetupGet(x => x.LanguageObfuscationFactor).Returns(0.2);
		var speaker = new DummyPerceiver("a traveller");
		var device = new DummyPerceiver("a playback device");
		var info = Language(signed, speaker, languages);
		LanguageInfo inline = signed
			? new EmoteSignedLanguageInfo(languages.Signed.Object, languages.Variety.Object, Words, Outcome.MajorPass,
				speaker)
			: new EmoteSpokenLanguageInfo(languages.Spoken.Object, null, AudioVolume.Decent, Words, Outcome.MajorPass,
				speaker, null);
		var output = new LanguageOutput(new Emote(signed ? "@ sign|signs" : "@ say|says", speaker), info, null);
		var payload = MediaComponentUtilities.CreateLanguagePayload(output);
		Assert.AreEqual(Words, payload.RawText);
		Assert.AreEqual(signed ? languages.Variety.Object.Id : 0L, payload.AccentOrVarietyId);
		var address = new MediaEndpointAddress(7L, 1L, "source");
		var packet = new MediaPacket(Guid.NewGuid(), 1L, DateTime.UnixEpoch,
			signed ? MediaCapabilities.Video : MediaCapabilities.Audio,
			signed ? MediaEventKind.Video : MediaEventKind.Audio, address, [address], payload);
		var stored = JsonSerializer.Deserialize<MediaPacket>(JsonSerializer.Serialize(packet))!;
		Assert.AreEqual(payload, stored.Payload);

		using var settingsWorld = new Futuremud(null);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.LanguageScrambler).Returns(settingsWorld.LanguageScrambler);
		var spoken = new All<ILanguage>();
		spoken.Add(languages.Spoken.Object);
		world.SetupGet(x => x.Languages).Returns(spoken);
		var signs = new All<ISignedLanguage>();
		signs.Add(languages.Signed.Object);
		world.SetupGet(x => x.SignedLanguages).Returns(signs);
		var learned = false;
		var outcome = Outcome.MajorFail;
		var comprehension = LanguageCheck(() => outcome);
		world.Setup(x => x.GetCheck(CheckType.LanguageListenCheck)).Returns(ListenCheck().Object);
		world.Setup(x => x.GetCheck(CheckType.SpokenLanguageHearCheck)).Returns(comprehension.Object);
		world.Setup(x => x.GetCheck(CheckType.SignedLanguageUnderstandCheck)).Returns(comprehension.Object);
		var listener = new Mock<ILanguagePerceiver>();
		listener.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		listener.SetupGet(x => x.Gameworld).Returns(world.Object);
		listener.SetupGet(x => x.InnerLineFormatLength).Returns(120);
		listener.SetupGet(x => x.Languages).Returns(() => learned ? [languages.Spoken.Object] : []);
		listener.SetupGet(x => x.SignedLanguages).Returns(() => learned ? [languages.Signed.Object] : []);
		listener.Setup(x => x.CanHear(device)).Returns(!signed);
		listener.Setup(x => x.CanSee(device, PerceiveIgnoreFlags.None)).Returns(signed);
		listener.Setup(x => x.CanHear(speaker)).Returns(!signed);
		listener.Setup(x => x.CanSee(speaker, PerceiveIgnoreFlags.None)).Returns(signed);
		var playback = new MediaPlaybackOutput(world.Object, device, stored);
		Assert.IsTrue(playback.ShouldSee(listener.Object));
		var unknown = playback.ParseFor(listener.Object);
		StringAssert.Contains(unknown, signed ? "unfamiliar signing" : "an unfamiliar tongue");
		Assert.IsFalse(unknown.Contains(Words, StringComparison.Ordinal));
		learned = true;
		outcome = Outcome.MinorFail;
		AssertMasked(output.ParseFor(listener.Object), "...");
		AssertMasked(inline.ParseFor(listener.Object), "...");
		AssertMasked(playback.ParseFor(listener.Object), "...");

		settingsWorld.UpdateStaticString(DefaultStaticSettings.LanguageWordMaskSetting, "[???]");
		var live = output.ParseFor(listener.Object);
		var replayed = playback.ParseFor(listener.Object);
		AssertMasked(live, "[???]");
		AssertMasked(inline.ParseFor(listener.Object), "[???]");
		AssertMasked(replayed, "[???]");
		Assert.IsFalse(live.Contains("...", StringComparison.Ordinal));
		Assert.IsFalse(replayed.Contains("...", StringComparison.Ordinal));
		Assert.AreEqual(Words, payload.RawText);
		StringAssert.Contains(output.ParseFor(null), Words);
		StringAssert.Contains(playback.ParseFor(null!), Words);

		outcome = Outcome.MajorPass;
		StringAssert.Contains(output.ParseFor(listener.Object), Words);
		StringAssert.Contains(playback.ParseFor(listener.Object), Words);
	}

	private static void AssertMasked(string output, string mask)
	{
		Assert.AreEqual(2, output.Split(mask, StringSplitOptions.None).Length, output);
		Assert.IsFalse(output.Contains(Words, StringComparison.Ordinal), output);
	}

	[TestMethod]
	[DoNotParallelize]
	public void LanguageMask_UsesDefaultForMissingOrInvalidSettingsAndKeepsWorldsIndependent()
	{
		using var world = new Futuremud(null);
		using var otherWorld = new Futuremud(null);
		const string setting = DefaultStaticSettings.LanguageWordMaskSetting;
		CollectionAssert.Contains(world.StaticStringNames.ToArray(), setting);
		var fallback = DefaultStaticSettings.DefaultStaticStrings[setting];
		Assert.AreEqual(fallback, world.LanguageScrambler.Scramble("unheard", 1.0));
		world.UpdateStaticString(setting, "  ???  ");
		Assert.AreEqual("???", world.LanguageScrambler.Scramble("unheard", 1.0));
		Assert.AreEqual(fallback, otherWorld.LanguageScrambler.Scramble("unheard", 1.0));

		world.UpdateStaticString(setting, " \r\n ");
		Assert.AreEqual(fallback, world.LanguageScrambler.Scramble("unheard", 1.0));
		world.UpdateStaticString(setting, "???\n???");
		Assert.AreEqual(fallback, world.LanguageScrambler.Scramble("unheard", 1.0));
	}

	[TestMethod]
	public void InlineSpeech_AppliesLanguageObfuscationEvenWhenEveryWordWasAudible()
	{
		var speaker = new DummyPerceiver("a traveller");
		var listener = new Mock<ILanguagePerceiver>();
		var languages = Languages();
		languages.Spoken.SetupGet(x => x.LanguageObfuscationFactor).Returns(0.25);
		var world = new Mock<IFuturemud>();
		var scrambler = new Mock<ILanguageScrambler>(MockBehavior.Strict);
		scrambler.Setup(x => x.Scramble(It.IsAny<ExplodedString>(), 0.0, 0.25)).Returns("Meet at the ...");
		world.SetupGet(x => x.LanguageScrambler).Returns(scrambler.Object);
		world.Setup(x => x.GetCheck(CheckType.LanguageListenCheck)).Returns(ListenCheck().Object);
		world.Setup(x => x.GetCheck(CheckType.SpokenLanguageHearCheck)).Returns(LanguageCheck(() => Outcome.MinorFail).Object);
		listener.SetupGet(x => x.Gameworld).Returns(world.Object);
		listener.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		listener.SetupGet(x => x.Languages).Returns([languages.Spoken.Object]);
		listener.Setup(x => x.CanHear(speaker)).Returns(true);
		var info = new EmoteSpokenLanguageInfo(languages.Spoken.Object, null, AudioVolume.Decent, Words,
			Outcome.MajorPass, speaker, null);

		StringAssert.Contains(info.ParseFor(listener.Object).RawText(), "Meet at the ...");
	}

	[TestMethod]
	[DataRow(MediaCapabilities.Audio | MediaCapabilities.Video, Difficulty.Normal, true)]
	[DataRow(MediaCapabilities.Audio | MediaCapabilities.Video, Difficulty.Impossible, false)]
	[DataRow(MediaCapabilities.Video, Difficulty.Normal, false)]
	public void Camera_PreservesInlineSpeechWhenItsMicrophoneCanCaptureIt(MediaCapabilities capabilities,
		Difficulty audioDifficulty, bool capturesWords)
	{
		var world = new Mock<IFuturemud>();
		var room = new Mock<IRoom>();
		room.Setup(x => x.LocalAudioDifficulty(It.IsAny<IPerceiver>(), AudioVolume.Decent, It.IsAny<Proximity>()))
			.Returns(audioDifficulty);
		world.Setup(x => x.GetCheck(CheckType.SpokenLanguageSpeakCheck)).Returns(LanguageCheck().Object);
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Id).Returns(47L);
		item.SetupGet(x => x.TrueLocations).Returns([room.Object]);
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		item.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1L));
		var speaker = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1L));
		speaker.SetupGet(x => x.Body).Returns(body.Object);
		speaker.SetupGet(x => x.Location).Returns(room.Object);
		speaker.SetupGet(x => x.Gameworld).Returns(world.Object);
		speaker.SetupGet(x => x.CurrentLanguage).Returns(Languages().Spoken.Object);
		speaker.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1L));
		var emote = new PlayerEmote($"nods and says \"{Words}\"", speaker.Object);
		Assert.IsTrue(emote.Valid, emote.ErrorMessage);
		var camera = new PoweredCamera(world.Object, item.Object, capabilities);

		Assert.IsTrue(camera.TryCapture(room.Object, new EmoteOutput(emote), out var packet));
		Assert.IsInstanceOfType<MediaTextPayload>(packet.Payload);
		var playback = new MediaPlaybackOutput(world.Object, item.Object, packet);
		var rendered = playback.ParseFor(new DummyPerceiver()).RawText();
		StringAssert.StartsWith(rendered, "Nods and says");
		Assert.AreEqual(capturesWords, rendered.Contains(Words, StringComparison.Ordinal));
	}

	private static (Mock<ILanguage> Spoken, Mock<ISignedLanguage> Signed, Mock<ISignedLanguageVariety> Variety) Languages()
	{
		var spoken = new Mock<ILanguage>();
		spoken.SetupGet(x => x.Id).Returns(1L);
		spoken.SetupGet(x => x.Name).Returns("Common");
		spoken.SetupGet(x => x.UnknownLanguageSpokenDescription).Returns("an unfamiliar tongue");
		spoken.SetupGet(x => x.Model).Returns(Mock.Of<ILanguageDifficultyModel>());
		var signed = new Mock<ISignedLanguage>();
		signed.SetupGet(x => x.Id).Returns(2L);
		signed.SetupGet(x => x.Name).Returns("Common Sign");
		signed.SetupGet(x => x.UnknownLanguageDescription).Returns("unfamiliar signing");
		signed.SetupGet(x => x.Model).Returns(Mock.Of<ILanguageDifficultyModel>());
		var variety = new Mock<ISignedLanguageVariety>();
		variety.SetupGet(x => x.Id).Returns(3L);
		variety.SetupGet(x => x.Name).Returns("Coastal");
		variety.SetupGet(x => x.Suffix).Returns("with coastal forms");
		variety.SetupGet(x => x.VagueSuffix).Returns("with regional forms");
		signed.SetupGet(x => x.Varieties).Returns([variety.Object]);
		return (spoken, signed, variety);
	}

	private static LanguageInfo Language(bool signed, IPerceivable source,
		(Mock<ILanguage> Spoken, Mock<ISignedLanguage> Signed, Mock<ISignedLanguageVariety> Variety) languages,
		IAccent? accent = null) => signed
		? new SignedLanguageInfo(languages.Signed.Object, languages.Variety.Object, Words, Outcome.MajorPass, source)
		: new SpokenLanguageInfo(languages.Spoken.Object, accent, AudioVolume.Decent, Words, Outcome.MajorPass, source, null);

	private static Mock<ICheck> LanguageCheck(Func<Outcome>? outcome = null)
	{
		var check = new Mock<ICheck>();
		check.Setup(x => x.Check(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(), It.IsAny<ITraitDefinition>(),
				It.IsAny<IPerceivable>(), It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>()))
			.Returns(() => CheckOutcome.SimpleOutcome(CheckType.None, outcome?.Invoke() ?? Outcome.MajorPass));
		return check;
	}

	private static Mock<ICheck> ListenCheck()
	{
		var check = new Mock<ICheck>();
		check.Setup(x => x.Check(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(),
				It.IsAny<IPerceivable>(), It.IsAny<IUseTrait>(), It.IsAny<double>(), It.IsAny<TraitUseType>(),
				It.IsAny<(string, object)[]>()))
			.Returns(CheckOutcome.SimpleOutcome(CheckType.LanguageListenCheck, Outcome.MajorPass));
		return check;
	}

	private sealed class TestCameraPrototype(IFuturemud world, MediaCapabilities capabilities)
		: CameraGameItemComponentProto(new MudSharp.Models.GameItemComponentProto
		{
			Id = 1L,
			Name = "test camera",
			EditableItem = new MudSharp.Models.EditableItem(),
			Definition = $"<Definition><Capabilities>{capabilities}</Capabilities></Definition>"
		}, world);

	private sealed class PoweredCamera : CameraGameItemComponent
	{
		public PoweredCamera(IFuturemud world, IGameItem parent, MediaCapabilities capabilities)
			: base(new TestCameraPrototype(world, capabilities), parent, temporary: true)
		{
			_onAndPowered = true;
		}
	}
}
