#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Arenas;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.FutureProg;
using System;
using System.Xml.Linq;

namespace MudSharp_Unit_Tests.Arenas;

[TestClass]
public class ArenaParticipationServiceTests
{
    private ArenaParticipationService _service = null!;
    private Mock<IFuturemud> _gameworld = null!;

    [TestInitialize]
    public void Setup()
    {
        _gameworld = new Mock<IFuturemud>();
        _service = new ArenaParticipationService(_gameworld.Object);
    }

	[TestMethod]
	[DoNotParallelize]
	[DataRow(ArenaEventState.RegistrationOpen)]
	[DataRow(ArenaEventState.Preparing)]
	[DataRow(ArenaEventState.Live)]
	public void SavedPhaseEffect_CharacterCanReconnectWithOriginalEvent(ArenaEventState state)
	{
		ArenaStagingEffect.InitialiseEffectType();
		ArenaPreparingEffect.InitialiseEffectType();
		ArenaParticipationEffect.InitialiseEffectType();
		_gameworld.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var room = Mock.Of<IRoom>();
		var arena = new Mock<ICombatArena>();
		arena.SetupGet(x => x.Id).Returns(1);
		arena.SetupGet(x => x.WaitingRooms).Returns([room]);
		var bout = Mock.Of<IArenaEvent>(x => x.Id == 4200000001L && x.State == state && x.Arena == arena.Object);
		arena.SetupGet(x => x.ActiveEvents).Returns([bout]);
		_gameworld.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena> { arena.Object });
		var player = Mock.Of<ICharacter>(x => x.Gameworld == _gameworld.Object);
		Effect effect = state switch
		{
			ArenaEventState.RegistrationOpen => new ArenaStagingEffect(player, bout),
			ArenaEventState.Preparing => new ArenaPreparingEffect(player, bout),
			_ => new ArenaParticipationEffect(player, bout)
		};

		var xml = effect.SaveToXml([]);
		Assert.AreEqual(bout.Id, (long)xml.Element("Definition")!.Element("ArenaEventId")!);
		var returning = new Mock<ICharacter>();
		returning.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		returning.SetupGet(x => x.Location).Returns(room);
		foreach (var flat in new[] { false, true })
		{
			var saved = new XElement(xml);
			if (flat)
			{
				saved.Element("Definition")!.ReplaceWith(new XElement("ArenaEventId", bout.Id));
			}

			var loaded = Effect.LoadEffect(saved, returning.Object);
			Assert.IsFalse(loaded.LoadErrors);
			Assert.AreEqual(effect.GetType(), loaded.GetType());
			loaded.Login();
			Assert.AreSame(bout, loaded switch
			{
				ArenaStagingEffect staging => staging.ArenaEvent,
				ArenaPreparingEffect preparing => preparing.ArenaEvent,
				ArenaParticipationEffect participant => participant.ArenaEvent,
				_ => null
			});
			returning.Verify(x => x.RemoveEffect(loaded, true), Times.Never);
			Mock.Get(bout).Verify(x => x.Withdraw(It.IsAny<ICharacter>()), Times.Never);
			loaded.RemovalEffect();
		}

		xml.Element("Definition")!.RemoveNodes();
		Assert.IsTrue(Effect.LoadEffect(xml, returning.Object).LoadErrors);
	}

    [TestMethod]
    public void EnsureParticipation_AddsEffectAndRemovesLinkdead()
    {
        Mock<ICharacter> participant = new();
        participant.SetupGet(x => x.IsPlayerCharacter).Returns(true);
        participant.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
        participant.Setup(x => x.CombinedEffectsOfType<ArenaParticipationEffect>())
                .Returns(Array.Empty<ArenaParticipationEffect>());

        Predicate<IEffect>? predicate = null;
        participant.Setup(x => x.RemoveAllEffects(It.IsAny<Predicate<IEffect>>(), It.IsAny<bool>()))
                .Callback<Predicate<IEffect>, bool>((pred, _) => predicate = pred);

        IEffect? capturedEffect = null;
        participant.Setup(x => x.AddEffect(It.IsAny<IEffect>()))
                .Callback<IEffect>(effect => capturedEffect = effect);

        Mock<IArenaEvent> arenaEvent = new();
        arenaEvent.SetupGet(x => x.Id).Returns(42);
        arenaEvent.SetupGet(x => x.Name).Returns("Test Event");

        _service.EnsureParticipation(participant.Object, arenaEvent.Object);

        participant.Verify(x => x.AddEffect(It.IsAny<ArenaParticipationEffect>()), Times.Once);
        participant.Verify(x => x.RemoveAllEffects(It.IsAny<Predicate<IEffect>>(), It.IsAny<bool>()), Times.Once);
        Assert.IsNotNull(capturedEffect);
        Assert.IsInstanceOfType(capturedEffect, typeof(ArenaParticipationEffect));
        Assert.IsNotNull(predicate, "Expected Linkdead cleanup predicate to be provided.");
        LinkdeadLogout linkdead = new(participant.Object);
        Assert.IsTrue(predicate!(linkdead), "Predicate should match linkdead effects.");
    }

    [TestMethod]
    public void EnsureParticipation_WhenEffectExists_DoesNotDuplicate()
    {
        Mock<ICharacter> participant = new();
        participant.SetupGet(x => x.IsPlayerCharacter).Returns(true);
        participant.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);

        Mock<IArenaEvent> arenaEvent = new();
        arenaEvent.SetupGet(x => x.Id).Returns(99);
        arenaEvent.SetupGet(x => x.Name).Returns("Existing Event");

        ArenaParticipationEffect existingEffect = new(participant.Object, arenaEvent.Object);
        participant.Setup(x => x.CombinedEffectsOfType<ArenaParticipationEffect>())
                .Returns(new[] { existingEffect });

        _service.EnsureParticipation(participant.Object, arenaEvent.Object);

        participant.Verify(x => x.AddEffect(It.IsAny<IEffect>()), Times.Never);
        participant.Verify(x => x.RemoveAllEffects(It.IsAny<Predicate<IEffect>>(), It.IsAny<bool>()), Times.Never);
    }

    [TestMethod]
    public void ClearParticipation_RemovesEffect()
    {
        Mock<ICharacter> participant = new();
        participant.SetupGet(x => x.IsPlayerCharacter).Returns(true);
        participant.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);

        Mock<IArenaEvent> arenaEvent = new();
        arenaEvent.SetupGet(x => x.Id).Returns(7);
        arenaEvent.SetupGet(x => x.Name).Returns("Cleanup Event");

        ArenaParticipationEffect effect = new(participant.Object, arenaEvent.Object);
        participant.Setup(x => x.CombinedEffectsOfType<ArenaParticipationEffect>())
                .Returns(new[] { effect });

        _service.ClearParticipation(participant.Object, arenaEvent.Object);

        participant.Verify(x => x.RemoveEffect(effect, true), Times.Once);
    }

    [TestMethod]
    public void ClearParticipation_Event_RemovesCachedActorEffect()
    {
        Mock<ICharacter> cachedParticipant = new();
        cachedParticipant.SetupGet(x => x.Id).Returns(200L);
        cachedParticipant.SetupGet(x => x.Name).Returns("Cached Participant");
        cachedParticipant.SetupGet(x => x.FrameworkItemType).Returns("Character");
        cachedParticipant.SetupGet(x => x.IsPlayerCharacter).Returns(true);
        cachedParticipant.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);

        Mock<IArenaEvent> arenaEvent = new();
        arenaEvent.SetupGet(x => x.Id).Returns(21);
        arenaEvent.SetupGet(x => x.Name).Returns("Cached Event");
        arenaEvent.SetupGet(x => x.Participants).Returns(Array.Empty<IArenaParticipant>());

        ArenaParticipationEffect effect = new(cachedParticipant.Object, arenaEvent.Object);
        cachedParticipant.Setup(x => x.CombinedEffectsOfType<ArenaParticipationEffect>())
                .Returns(new[] { effect });
        All<ICharacter> actors = new();
        All<ICharacter> cachedActors = new();
        cachedActors.Add(cachedParticipant.Object);
        _gameworld.SetupGet(x => x.Actors).Returns(actors);
        _gameworld.SetupGet(x => x.CachedActors).Returns(cachedActors);

        _service.ClearParticipation(arenaEvent.Object);

        cachedParticipant.Verify(x => x.RemoveEffect(effect, true), Times.Once);
    }

    [TestMethod]
    public void HasParticipation_ReturnsTrueWhenEffectPresent()
    {
        Mock<ICharacter> participant = new();
        participant.SetupGet(x => x.IsPlayerCharacter).Returns(true);
        participant.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);

        Mock<IArenaEvent> arenaEvent = new();
        arenaEvent.SetupGet(x => x.Id).Returns(13);
        arenaEvent.SetupGet(x => x.Name).Returns("Status Event");

        ArenaParticipationEffect effect = new(participant.Object, arenaEvent.Object);
        participant.Setup(x => x.CombinedEffectsOfType<ArenaParticipationEffect>())
                .Returns(new[] { effect });

        bool result = _service.HasParticipation(participant.Object, arenaEvent.Object);

        Assert.IsTrue(result);
    }
}
