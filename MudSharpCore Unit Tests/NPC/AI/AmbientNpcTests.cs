#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Communication.Language;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Form.Audio;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.PerceptionEngine.Handlers;
using MudSharp.PerceptionEngine.Outputs;
using MudSharp.RPG.Checks;
using Model = MudSharp.Models.ArtificialIntelligence;

namespace MudSharp_Unit_Tests.NPC.AI;

[TestClass]
public class AmbientNpcTests
{
	private readonly Mock<IFuturemud> _world = new();
	private readonly Mock<IRoom> _room = new();
	private readonly List<DelayedAction> _pending = [];

	private sealed class Idle(string xml, IFuturemud world) :
		IdleEmoterAI(new Model { Id = 105, Definition = xml }, world)
	{
		public XElement SaveDefinition() => XElement.Parse(SaveToXml());
	}

	private sealed class Reaction(string xml, IFuturemud world) :
		ReactAI(new Model { Id = 106, Definition = xml }, world)
	{
		public XElement SaveDefinition() => XElement.Parse(SaveToXml());
	}

	private sealed class Clock : TimeProvider
	{
		public int Seconds { get; set; }
		public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddSeconds(Seconds);
	}

	private Mock<INPC> Person(long id, params IArtificialIntelligence[] ais)
	{
		var npc = new Mock<INPC>();
		npc.SetupGet(x => x.Id).Returns(id);
		npc.SetupGet(x => x.InstanceId).Returns(id);
		npc.SetupGet(x => x.Gameworld).Returns(_world.Object);
		npc.SetupGet(x => x.Location).Returns(_room.Object);
		npc.SetupGet(x => x.State).Returns(CharacterState.Awake);
		npc.SetupGet(x => x.AIs).Returns(ais);
		npc.Setup(x => x.IsSelf(npc.Object)).Returns(true);
		npc.Setup(x => x.CanSee(It.IsAny<IPerceivable>(), PerceiveIgnoreFlags.None)).Returns(true);
		npc.Setup(x => x.EffectsOfType<DelayedAction>(null)).Returns(() => _pending.Where(x => x.Owner == npc.Object));
		npc.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => _pending.Add((DelayedAction)effect));
		return npc;
	}

	private void Expire()
	{
		var effect = _pending.Single();
		_pending.Clear();
		effect.ExpireEffect();
	}

	private Mock<IFutureProg> Prog(long id, ProgVariableTypes type)
	{
		var prog = new Mock<IFutureProg>();
		prog.SetupGet(x => x.Id).Returns(id);
		prog.SetupGet(x => x.ReturnType).Returns(type);
		prog.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);
		_world.Setup(x => x.FutureProgs.Get(id)).Returns(prog.Object);
		return prog;
	}

	[TestMethod]
	public void LegacyIdle_SchedulesOnceForAttachedCharacterAndRechecksBeforeEmitting()
	{
		var idle = new Idle("<Definition><Emote>@ stretch|stretches.</Emote></Definition>", _world.Object);
		var npc = Person(5000, idle);
		var stranger = Person(105);
		void Tick() => idle.HandleEvent(EventType.TenSecondTick, npc.Object);
		idle.HandleEvent(EventType.TenSecondTick, stranger.Object);
		Assert.IsEmpty(_pending);
		Tick();
		Tick();
		npc.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Expire();
		Assert.IsNull(AmbientEmotePolicy.LastIdle(npc.Object));
		Tick();
		npc.SetupGet(x => x.AIs).Returns([]);
		Expire();
		Assert.IsNull(AmbientEmotePolicy.LastIdle(npc.Object));
		npc.SetupGet(x => x.AIs).Returns([idle]);
		Tick();
		npc.Setup(x => x.EffectsOfType<IPauseAIEffect>(null)).Returns([Mock.Of<IPauseAIEffect>()]);
		Expire();
		Assert.IsNull(AmbientEmotePolicy.LastIdle(npc.Object));
		npc.Setup(x => x.EffectsOfType<IPauseAIEffect>(null)).Returns([]);
		Tick();
		Expire();
		Assert.AreEqual(idle.Emotes.Single(), AmbientEmotePolicy.LastIdle(npc.Object));
		Assert.AreEqual("1", idle.SaveDefinition().Element("Emote")!.Attribute("weight")!.Value);
	}

	[TestMethod]
	public void ConditionalIdle_VariesEligibleEntriesAndRechecksAudienceAtExpiry()
	{
		var idle = new Idle("""
			<Definition><Pacing audience="true"/><EmoteDelayDiceExpression>1d5</EmoteDelayDiceExpression>
			<Emote weight="4" prog="81">@ nod|nods.</Emote><Emote>@ blink|blinks.</Emote>
			<Emote prog="82">@ rub|rubs both hands.</Emote></Definition>
			""", _world.Object);
		var npc = Person(5001, idle);
		var viewer = Person(125);
		viewer.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		var condition = Prog(81, ProgVariableTypes.Boolean);
		condition.Setup(x => x.Execute(npc.Object)).Returns(false);
		void Tick() => idle.HandleEvent(EventType.TenSecondTick, npc.Object);
		Tick();
		Assert.IsEmpty(_pending);
		_room.Setup(x => x.LayerCharacters(npc.Object.RoomLayer)).Returns([viewer.Object]);
		Tick();
		viewer.Setup(x => x.CanSee(npc.Object, PerceiveIgnoreFlags.None)).Returns(false);
		Expire();
		Assert.IsNull(AmbientEmotePolicy.LastIdle(npc.Object));
		viewer.Setup(x => x.CanSee(npc.Object, PerceiveIgnoreFlags.None)).Returns(true);
		Tick();
		Expire();
		Assert.AreEqual("@ blink|blinks.", AmbientEmotePolicy.LastIdle(npc.Object));
		Tick();
		condition.Setup(x => x.Execute(npc.Object)).Returns(true);
		Expire();
		Assert.AreEqual("@ nod|nods.", AmbientEmotePolicy.LastIdle(npc.Object));
		var xml = idle.SaveDefinition();
		Assert.AreEqual("4", xml.Element("Emote")!.Attribute("weight")!.Value);
		Assert.AreEqual("81", xml.Element("Emote")!.Attribute("prog")!.Value);
	}

	[TestMethod]
	public void SharedRoomPacing_ArrivalAndIdleShareTimeButDangerAndDirectGiftsAreIndependent()
	{
		var ai = new Reaction("""
			<Definition><Pacing personal="300" room="180"/>
			<Reaction key="greet"><Emote>@ nod|nods to $1.</Emote></Reaction>
			<Reaction key="damage"><Emote>@ flinch|flinches.</Emote></Reaction>
			<Reaction key="receive"><Emote>@ smile|smiles at $1.</Emote></Reaction></Definition>
			""", _world.Object);
		var idle = new Idle("""
			<Definition><Pacing room="180"/><Emote>@ stretch|stretches.</Emote></Definition>
			""", _world.Object);
		var clock = new Clock();
		using var scope = RuntimeClock.Push(clock);
		var a = Person(7, ai).Object;
		var b = Person(8, ai, idle).Object;
		var visitor = Person(9).Object;
		bool Arrive(INPC npc) => ai.HandleEvent(EventType.CharacterEnterRoomFinishWitness, visitor, _room.Object, null!, npc);
		Assert.IsFalse(Arrive(Person(106).Object));
		Assert.IsTrue(Arrive(a));
		Assert.IsFalse(Arrive(b));
		idle.HandleEvent(EventType.TenSecondTick, b);
		Assert.IsEmpty(_pending);
		Assert.IsTrue(ai.HandleEvent(EventType.CharacterDamagedWitness, visitor, null!, null!, b));
		Assert.IsFalse(ai.HandleEvent(EventType.CharacterDamagedWitness, visitor, null!, null!, a));
		Assert.IsTrue(ai.HandleEvent(EventType.CharacterGiveItemReceiver, visitor, b, Mock.Of<IGameItem>()));
		Assert.IsFalse(ai.HandleEvent(EventType.CharacterGiveItemReceiver, visitor, b, Mock.Of<IGameItem>()));
		clock.Seconds = 179;
		Assert.IsFalse(Arrive(b));
		clock.Seconds = 180;
		Assert.IsFalse(Arrive(a));
		Assert.IsTrue(Arrive(b));
	}

	[TestMethod]
	public void WitnessChecks_UseCorrectSubjectsAndOnlyRunActionsAfterVisibleMatchingEvents()
	{
		var ai = new Reaction("""
			<Definition><Reaction key="gift"><Prog>40</Prog><Action>41</Action><Emote>@ notice|notices $1.</Emote></Reaction>
			<Reaction key="damage"><Prog>42</Prog><Emote>@ wince|winces.</Emote></Reaction></Definition>
			""", _world.Object);
		var witness = Person(7, ai);
		var giver = Person(8).Object;
		var recipient = Person(9).Object;
		var item = Mock.Of<IGameItem>();
		var accepted = Prog(40, ProgVariableTypes.Boolean);
		var action = Prog(41, ProgVariableTypes.Void);
		var hurt = Prog(42, ProgVariableTypes.Boolean);
		bool Give() => ai.HandleEvent(EventType.CharacterGiveItemWitness, giver, recipient, item, witness.Object);
		Assert.IsFalse(Give());
		accepted.Setup(x => x.ExecuteBool(false, witness.Object, giver, recipient, item)).Returns(true);
		witness.Setup(x => x.CanSee(item, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsFalse(Give());
		witness.Setup(x => x.CanSee(item, PerceiveIgnoreFlags.None)).Returns(true);
		Assert.IsTrue(Give());
		action.Verify(x => x.Execute(witness.Object, giver, recipient, item), Times.Once);
		hurt.Setup(x => x.ExecuteBool(false, witness.Object, recipient, null!, giver)).Returns(true);
		Assert.IsTrue(ai.HandleEvent(EventType.CharacterDamagedWitness, recipient, null!, giver, witness.Object));
		witness.Setup(x => x.CanSee(recipient, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsFalse(ai.HandleEvent(EventType.CharacterDamagedWitness, recipient, null!, giver, witness.Object));
		Assert.IsFalse(ai.HandleEvent(EventType.CharacterDamagedWitness, witness.Object, item, giver, witness.Object));
		Assert.IsFalse(ai.HandlesEvent(EventType.CharacterHidesWitness));
		Assert.AreEqual("41", ai.SaveDefinition().Elements("Reaction").Single(x => (string?)x.Attribute("key") == "gift").Element("Action")!.Value);
	}

	[TestMethod]
	public void LegacyWitnessSignature_RemainsUsableForExistingGiftPredicates()
	{
		var ai = new Reaction("""
			<Definition><Reaction key="gift"><Prog>40</Prog><Emote>@ notice|notices $1.</Emote></Reaction></Definition>
			""", _world.Object);
		var witness = Person(7, ai).Object;
		var giver = Person(8).Object;
		var recipient = Person(9).Object;
		var item = Mock.Of<IGameItem>();
		var accepted = Prog(40, ProgVariableTypes.Boolean);
		accepted.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>()))
			.Returns<IEnumerable<ProgVariableTypes>>(types => types.ElementAt(2) == ProgVariableTypes.Item);
		accepted.Setup(x => x.ExecuteBool(false, giver, recipient, item, witness)).Returns(true);
		Assert.IsTrue(ai.HandleEvent(EventType.CharacterGiveItemWitness, giver, recipient, item, witness));
	}

	[TestMethod]
	public void ConditionsDetachingTheirOwnAi_CancelTheEmissionAndActionWithoutInterruptingOtherHandlers()
	{
		var idle = new Idle("""<Definition><Emote prog="81">@ nod|nods.</Emote></Definition>""", _world.Object);
		var react = new Reaction("""
			<Definition><Reaction key="greet"><Prog>82</Prog><Action>83</Action><Emote>@ nod|nods to $1.</Emote></Reaction></Definition>
			""", _world.Object);
		var other = new Mock<IArtificialIntelligence>();
		var attachments = new List<IArtificialIntelligence> { idle, react, other.Object };
		var npc = Person(12);
		npc.SetupGet(x => x.AIs).Returns(attachments);
		var mover = Person(13).Object;
		Prog(81, ProgVariableTypes.Boolean).Setup(x => x.Execute(npc.Object)).Returns(() => attachments.Remove(idle));
		Prog(82, ProgVariableTypes.Boolean).Setup(x => x.ExecuteBool(false, npc.Object, mover))
			.Returns(() => attachments.Remove(react));
		var action = Prog(83, ProgVariableTypes.Void);

		idle.HandleEvent(EventType.TenSecondTick, npc.Object);
		Expire();
		Assert.IsNull(AmbientEmotePolicy.LastIdle(npc.Object));
		Assert.IsFalse(AIEventDispatcher.HandleEvent(attachments,
			EventType.CharacterEnterRoomFinishWitness, mover, _room.Object, null!, npc.Object));
		Assert.AreSame(other.Object, attachments.Single());
		action.Verify(x => x.Execute(It.IsAny<object[]>()), Times.Never);
		other.Verify(x => x.HandleEvent(EventType.CharacterEnterRoomFinishWitness, It.IsAny<object[]>()), Times.Once);
	}

	[TestMethod]
	public void NativeReply_RequiresUnderstoodDirectSpeechAndRechecksBothPeopleBeforeSpeakingOnce()
	{
		var ai = new Reaction("<Definition><Reply>50</Reply><ReplySeconds>15</ReplySeconds></Definition>", _world.Object);
		var listener = Person(31, ai);
		var speaker = Person(32);
		speaker.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		var language = new Mock<ILanguage> { DefaultValue = DefaultValue.Mock }.Object;
		var accent = Mock.Of<IAccent>();
		listener.SetupGet(x => x.CurrentLanguage).Returns(language);
		listener.SetupGet(x => x.CurrentAccent).Returns(accent);
		listener.SetupGet(x => x.Languages).Returns([language]);
		var understanding = new Mock<IComprehendLanguageEffect>();
		understanding.Setup(x => x.Applies()).Returns(true);
		listener.Setup(x => x.EffectsOfType<IComprehendLanguageEffect>(null)).Returns([understanding.Object]);
		var reply = Prog(50, ProgVariableTypes.Text);
		const string question = "Where is the well?";
		const string answer = "Try the square.";
		reply.Setup(x => x.ExecuteString(listener.Object, speaker.Object, language, question)).Returns(answer);
		_world.Setup(x => x.GetStaticInt("MaximumSayLength")).Returns(1024);
		var body = new Mock<IBody>();
		listener.SetupGet(x => x.Body).Returns(body.Object);
		body.Setup(x => x.Say(speaker.Object, answer, null)).Callback(() =>
		{
			var emitted = MagicSpeechContext.Capture(listener.Object, "Say", AudioVolume.Decent, language, answer);
			Assert.IsNotNull(emitted);
			Assert.IsFalse(NpcAgentSpeech.TryGetConversation(emitted.Provenance, listener.Object, out _));
		});
		var handler = new NonPlayerOutputHandler();
		handler.Register(listener.Object);
		var preamble = new Mock<IEmote>();
		preamble.SetupGet(x => x.Source).Returns(speaker.Object);
		preamble.SetupGet(x => x.Valid).Returns(true);
		void Say(SpeechOriginKind kind = SpeechOriginKind.PlayerInput, bool direct = true, bool eligible = true,
			AudioVolume volume = AudioVolume.Decent)
		{
			var speech = new SpokenLanguageInfo(language, accent, volume, question, Outcome.Pass, speaker.Object,
				direct ? listener.Object : null, provenance: new SpeechProvenance(Guid.NewGuid(), 32, kind));
			handler.Send(new LanguageOutput(preamble.Object, speech, null) { IsNpcAgentEligibleSpeech = eligible });
		}

		Say();
		listener.Setup(x => x.CanHear(speaker.Object)).Returns(true);
		Say(SpeechOriginKind.GeneratedCasting);
		Say(SpeechOriginKind.Relay);
		Say(direct: false);
		Say(eligible: false);
		Say(volume: AudioVolume.Quiet);
		Assert.IsEmpty(_pending);
		Say();
		speaker.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Expire();
		speaker.SetupGet(x => x.Location).Returns(_room.Object);
		Say();
		listener.Setup(x => x.EffectsOfType<PerformanceClaimEffect>(null))
			.Returns([new PerformanceClaimEffect(listener.Object, Guid.NewGuid())]);
		Expire();
		reply.Verify(x => x.ExecuteString(It.IsAny<object[]>()), Times.Never);
		listener.Setup(x => x.EffectsOfType<PerformanceClaimEffect>(null)).Returns([]);
		Say();
		Say();
		Expire();
		Say();
		Assert.IsEmpty(_pending);
		reply.Verify(x => x.ExecuteString(listener.Object, speaker.Object, language, question), Times.Once);
		body.Verify(x => x.Say(speaker.Object, answer, null), Times.Once);
		Assert.AreEqual("15", ai.SaveDefinition().Element("ReplySeconds")!.Value);
	}
}
