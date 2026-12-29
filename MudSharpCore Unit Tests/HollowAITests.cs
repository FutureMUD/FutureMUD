#nullable enable

using System;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class HollowAITests
{
	private static HollowAI CreateAI(string xml = "<Definition />") =>
		new(new ArtificialIntelligence { Id = 42, Name = "Hollow", Type = "Hollow", Definition = xml },
			Mock.Of<IFuturemud>());

	[TestMethod]
	public void Definition_LoadAndSave_PreservesConfigurationAndBounds()
	{
		var ai = CreateAI("""
			<Definition>
			  <BellFamily>Temple gong</BellFamily><MinimumVolume>5</MinimumVolume>
			  <NoiseRange>8</NoiseRange><MemorySeconds>120</MemorySeconds>
			  <MoveDelaySeconds>12</MoveDelaySeconds><AttackDelaySeconds>10</AttackDelaySeconds>
			  <MoveChance>45</MoveChance><AttackChance>7</AttackChance>
			</Definition>
			""");
		var save = typeof(HollowAI).GetMethod("SaveToXml", BindingFlags.Instance | BindingFlags.NonPublic);
		Assert.IsNotNull(save);
		var xml = XElement.Parse((string)save.Invoke(ai, null)!);
		var reloaded = CreateAI(xml.ToString());
		Assert.AreEqual("Temple gong", reloaded.BellFamily);
		Assert.AreEqual(5, reloaded.MinimumVolume);
		Assert.AreEqual(8, reloaded.NoiseRange);
		Assert.AreEqual(120, reloaded.MemorySeconds);
		Assert.AreEqual(12, reloaded.MoveDelaySeconds);
		Assert.AreEqual(10, reloaded.AttackDelaySeconds);
		Assert.AreEqual(45, reloaded.MoveChance);
		Assert.AreEqual(7, reloaded.AttackChance);

		var invalid = CreateAI("<Definition><NoiseRange>10000</NoiseRange><AttackDelaySeconds>0</AttackDelaySeconds><MoveChance>-1</MoveChance></Definition>");
		Assert.AreEqual(4, invalid.NoiseRange);
		Assert.AreEqual(8, invalid.AttackDelaySeconds);
		Assert.AreEqual(65, invalid.MoveChance);
	}

	[TestMethod]
	public void Bell_OnlyMatchingSignalInstrumentFamilyIsPreferred()
	{
		var ai = CreateAI();
		var instrument = new Mock<ISignalInstrument>();
		instrument.SetupGet(x => x.InstrumentFamily).Returns("CHURCH BELL");
		var item = new Mock<IGameItem>();
		item.Setup(x => x.GetItemType<ISignalInstrument>()).Returns(instrument.Object);
		Assert.IsTrue(ai.IsBell(item.Object, "signal"));
		Assert.IsFalse(ai.IsBell(item.Object, "sound"));
		instrument.SetupGet(x => x.InstrumentFamily).Returns("Hand bell");
		Assert.IsFalse(ai.IsBell(item.Object, "signal"));
		Assert.IsFalse(ai.IsBell(Mock.Of<ICharacter>(), "signal"));
	}

	[TestMethod]
	[DataRow(false, false, true)]
	[DataRow(false, true, true)]
	[DataRow(true, false, false)]
	[DataRow(true, true, true)]
	public void NoisePriority_BellMemoryRejectsOrdinaryNoise(bool previousBell, bool newBell, bool expected) =>
		Assert.AreEqual(expected, HollowAI.ShouldReplaceNoise(previousBell, newBell));

	[TestMethod]
	[DataRow(0, false)]
	[DataRow(1, true)]
	[DataRow(2, true)]
	[DataRow(3, false)]
	[DataRow(20, false)]
	public void Crowd_OnlySmallVisibleGroupsAllowNewAttacks(int count, bool expected) =>
		Assert.AreEqual(expected, HollowAI.CrowdAllowsAttack(count));

	[TestMethod]
	public void Targets_RequireAnActiveEmbodiedPrimaryPlayer()
	{
		var actor = Mock.Of<ICharacter>();
		var target = new Mock<ICharacter>();
		target.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		target.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		target.SetupGet(x => x.IsEmbodied).Returns(true);
		target.SetupGet(x => x.State).Returns(CharacterState.Awake);
		Assert.IsTrue(HollowAI.EligibleTarget(actor, target.Object));
		target.SetupGet(x => x.IsGuest).Returns(true);
		Assert.IsFalse(HollowAI.EligibleTarget(actor, target.Object));
		target.SetupGet(x => x.IsGuest).Returns(false);
		target.SetupGet(x => x.State).Returns(CharacterState.Awake | CharacterState.Stasis);
		Assert.IsFalse(HollowAI.EligibleTarget(actor, target.Object));
		target.SetupGet(x => x.State).Returns(CharacterState.Awake);
		target.SetupGet(x => x.IsPlayerCharacter).Returns(false);
		Assert.IsFalse(HollowAI.EligibleTarget(actor, target.Object));
		target.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		target.SetupGet(x => x.IsPrimaryInstance).Returns(false);
		Assert.IsFalse(HollowAI.EligibleTarget(actor, target.Object));
		target.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		target.SetupGet(x => x.IsEmbodied).Returns(false);
		Assert.IsFalse(HollowAI.EligibleTarget(actor, target.Object));
		target.SetupGet(x => x.IsEmbodied).Returns(true);
		target.Setup(x => x.AffectedBy<LinkdeadLogout>()).Returns(true);
		Assert.IsFalse(HollowAI.EligibleTarget(actor, target.Object));
		target.Setup(x => x.AffectedBy<LinkdeadLogout>()).Returns(false);
		target.SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		Assert.IsFalse(HollowAI.EligibleTarget(actor, target.Object));
		Assert.IsFalse(HollowAI.EligibleTarget(target.Object, target.Object));
	}

	[TestMethod]
	public void Events_OnlyClaimsRelevantNoiseAndLocalOpportunityEvents()
	{
		var ai = CreateAI();
		Assert.IsTrue(ai.HandlesEvent(EventType.CharacterNoiseReceived));
		Assert.IsTrue(ai.HandlesEvent(EventType.CharacterSpeaksNearbyWitness));
		Assert.IsTrue(ai.HandlesEvent(EventType.TenSecondTick));
		Assert.IsFalse(ai.HandlesEvent(EventType.HourTick));
		Assert.IsFalse(ai.HandlesEvent(EventType.CharacterLeaveRoomWitness));
		Assert.IsFalse(ai.HandleEvent(EventType.CharacterNoiseReceived, Array.Empty<object>()));
	}
}
