#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Magic;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PsychometricRecorderTests
{

	[TestMethod]
	public void SplitAndMerge_CopyIsIdempotentAndMixedProvenanceRetainsAuthoredClues()
	{
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticBool(PsychometricRecorder.EnabledSetting)).Returns(true);
		var left = Item(world.Object, out var leftEffects);
		var right = Item(world.Object, out var rightEffects);
		var author = new Mock<ICharacter>();
		PsychometricRecorder.AuthorClue(left.Object, author.Object, "Left clue");
		PsychometricRecorder.CopyHistory(left.Object, right.Object);
		PsychometricRecorder.CopyHistory(left.Object, right.Object);
		Assert.AreEqual(1, rightEffects.Single().History.Impressions.Count);
		PsychometricRecorder.AuthorClue(right.Object, author.Object, "Right clue");
		PsychometricRecorder.MergeHistory(left.Object, right.Object);
		Assert.IsTrue(leftEffects.Single().History.MixedProvenance);
		Assert.AreEqual(2, leftEffects.Single().History.Impressions.Count);
	}

	[TestMethod]
	public void DisabledRecorder_PreservesStoredCluesAndDoesNotObserveCustody()
	{
		var world = new Mock<IFuturemud>();
		var item = Item(world.Object, out var effects);
		var author = new Mock<ICharacter>();
		var history = new PsychometricHistoryEffect(item.Object);
		history.History.Record(new(ImpressionKind.Authored, 1, null, DateTime.UtcNow, null, "An old clue", 0, ""), true);
		effects.Add(history);
		Assert.IsNull(PsychometricRecorder.Read(item.Object));
		Assert.IsFalse(PsychometricRecorder.AuthorClue(item.Object, author.Object, "new clue"));
		PsychometricRecorder.ObserveCustody(item.Object);
		Assert.AreEqual(1, history.History.Impressions.Count);
		item.VerifyGet(x => x.InInventoryOf, Times.Never);
		item.Verify(x => x.AddEffect(It.IsAny<IEffect>()), Times.Never);
	}

	[TestMethod]
	public void Custody_RearrangementPreservesBeginningAndNewEpochMakesBeginningUnknown()
	{
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticBool(PsychometricRecorder.EnabledSetting)).Returns(true);
		var epoch = "first";
		world.Setup(x => x.GetStaticConfiguration(PsychometricRecorder.EpochSetting)).Returns(() => epoch);
		var item = Item(world.Object, out var effects);
		var body = new Mock<IBody>();
		var carrier = new Mock<ICharacter>();
		carrier.SetupGet(x => x.Id).Returns(42);
		body.SetupGet(x => x.Actor).Returns(carrier.Object);
		item.SetupGet(x => x.InInventoryOf).Returns(body.Object);
		PsychometricRecorder.ObserveCustody(item.Object);
		var first = effects.Single().History.CurrentCarrier;
		PsychometricRecorder.ObserveCustody(item.Object);
		Assert.AreEqual(first, effects.Single().History.CurrentCarrier);
		epoch = "after-disabled-gap";
		PsychometricRecorder.ObserveCustody(item.Object);
		Assert.IsTrue(effects.Single().History.CurrentCarrier!.UnknownBeginning);
		Assert.AreEqual(0, effects.Single().History.PreviousCarriers.Count);
		Assert.AreEqual(epoch, effects.Single().History.Epoch);
	}

	[TestMethod]
	public void Recording_BoundsHistoryWithoutAccessingGlobalRegistry()
	{
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticBool(PsychometricRecorder.EnabledSetting)).Returns(true);
		var registry = new Mock<IUneditableAll<IGameItem>>(MockBehavior.Strict);
		registry.SetupGet(x => x.Count).Returns(100000);
		world.SetupGet(x => x.Items).Returns(registry.Object);
		var item = Item(world.Object, out var effects);
		var author = new Mock<ICharacter>();
		author.SetupGet(x => x.Id).Returns(1);
		PsychometricRecorder.AuthorClue(item.Object, author.Object, "warmup");
		for (var i = 0; i < 16; i++) PsychometricRecorder.AuthorClue(item.Object, author.Object, "bounded clue");
		Assert.AreEqual(8, effects.Single().History.Impressions.Count);
		world.VerifyGet(x => x.Items, Times.Never);
	}

	private static Mock<IGameItem> Item(IFuturemud world, out List<PsychometricHistoryEffect> effects)
	{
		var stored = new List<PsychometricHistoryEffect>();
		effects = stored;
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Gameworld).Returns(world);
		item.Setup(x => x.EffectsOfType<PsychometricHistoryEffect>(It.IsAny<Predicate<PsychometricHistoryEffect>?>()))
			.Returns<Predicate<PsychometricHistoryEffect>?>(predicate => predicate is null ? stored : stored.Where(x => predicate(x)));
		item.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(effect => stored.Add((PsychometricHistoryEffect)effect));
		return item;
	}
}
