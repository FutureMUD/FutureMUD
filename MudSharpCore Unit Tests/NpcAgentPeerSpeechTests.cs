#nullable enable
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Communication.Language;
using MudSharp.Form.Audio;
using MudSharp.Framework;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcAgentPeerSpeechTests
{
	[TestMethod]
	public void ObservedRoomsAndPeopleRemainIdentifiableForPrivacyUntilTheObservationAgesOut()
	{
		var scene = new NpcAgentRoomConversation(27, 1403, 0);
		scene.Record(DateTime.UtcNow, 1, "You spotted someone.", 1404, 4501);
		scene.Record(DateTime.UtcNow, 1, "You spotted a second visitor.", 1405, 4502);
		Assert.IsTrue(scene.ObservedFrom(1404, 4503));
		Assert.IsTrue(scene.ObservedFrom(1406, 4501));
		Assert.IsFalse(scene.ObservedFrom(1406, 4503));
		for (var i = 0; i < 5; i++) scene.Record(DateTime.UtcNow, 1, "An unrelated observation.");
		Assert.IsFalse(scene.ObservedFrom(1404, 4501));
	}

	[TestMethod]
	public void RoomConversation_OnlyOffersRecentPerceivedRemarksOutsideTheCurrentTurn()
	{
		var scene = new NpcAgentRoomConversation(27, 1403, 0);
		Assert.IsTrue(scene.Matches(27, 1403, 0));
		Assert.IsFalse(scene.Matches(27, 1404, 0));
		Assert.IsFalse(scene.Matches(27, 1403, 1));
		var now = DateTime.UnixEpoch;
		for (var i = 1; i <= 7; i++) scene.Record(now.AddSeconds(i), i, $"Remark {i}");
		CollectionAssert.AreEqual(new[] { "Remark 3", "Remark 4", "Remark 5", "Remark 7" },
			scene.Before(now.AddSeconds(8), TimeSpan.FromMinutes(1), 6));
		CollectionAssert.AreEqual(Array.Empty<string>(), scene.Before(now.AddMinutes(2), TimeSpan.FromMinutes(1), 8));
	}

	[TestMethod]
	public void NativeSay_OnlyTheOriginalOptedInEmissionSharesItsFiniteReactionBudget()
	{
		const string message = "Did you actually see the water reach the sill?";
		var npc = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		npc.SetupGet(x => x.InstanceId).Returns(17);
		npc.Setup(x => x.Gameworld.GetStaticInt("MaximumSayLength")).Returns(1024);
		var conversation = new NpcPeerConversation();
		var body = new Mock<IBody>();
		npc.SetupGet(x => x.Body).Returns(body.Object);
		SpeechProvenance? emitted = null;
		body.Setup(x => x.Say(null!, message, null)).Callback(() =>
		{
			emitted = MagicSpeechContext.Capture(npc.Object, "Say", AudioVolume.Decent, Mock.Of<ILanguage>(), message)!.Provenance;
			Assert.IsTrue(NpcAgentSpeech.TryGetConversation(emitted, npc.Object, out var heard));
			Assert.AreSame(conversation, heard);
			Assert.IsFalse(NpcAgentSpeech.TryGetConversation(emitted.AsRelay(), npc.Object, out _));
			Assert.IsFalse(NpcAgentSpeech.TryGetConversation(emitted with { Id = Guid.NewGuid() }, npc.Object, out _));
			for (var i = 0; i < NpcPeerConversation.MaximumReactions; i++) Assert.IsTrue(heard!.TryAdmit());
			Assert.IsFalse(heard!.TryAdmit());
			Assert.IsFalse(NpcAgentSpeech.TryGetConversation(emitted, npc.Object, out _));
		});
		Assert.IsTrue(NpcAgentSpeech.TrySpeak(npc.Object, null, message, conversation));
		Assert.IsFalse(NpcAgentSpeech.TryGetConversation(emitted, npc.Object, out _));
		Assert.IsFalse(NpcAgentSpeech.TryGetConversation(null, npc.Object, out _));
		Assert.IsTrue(NpcAgentSpeech.TryGetConversation(new(Guid.NewGuid(), 17, SpeechOriginKind.PlayerInput),
			npc.Object, out var peer));
		Assert.IsNull(peer);
	}
}
