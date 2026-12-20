#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Arenas;
using MudSharp.Framework;
using System;

namespace MudSharp_Unit_Tests.Arenas;

[TestClass]
public class ArenaLifecycleServiceTests
{
    private ArenaLifecycleService _service = null!;
    private Mock<IArenaScheduler> _scheduler = null!;
    private Mock<IFuturemud> _gameworld = null!;
    private Mock<IArenaRatingsService> _ratingsService = null!;

    [TestInitialize]
    public void Setup()
    {
        _gameworld = new Mock<IFuturemud>();
        _gameworld.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena>());
        _ratingsService = new Mock<IArenaRatingsService>();
        _gameworld.SetupGet(x => x.ArenaRatingsService).Returns(_ratingsService.Object);
        _scheduler = new Mock<IArenaScheduler>();
        _service = new ArenaLifecycleService(_gameworld.Object);
        _service.AttachScheduler(_scheduler.Object);
    }

    [TestMethod]
    public void Transition_ForwardState_EnforcesAndSchedules()
    {
        Mock<IArenaEvent> arenaEvent = BuildEvent(ArenaEventState.Scheduled);

        _service.Transition(arenaEvent.Object, ArenaEventState.RegistrationOpen);

        arenaEvent.Verify(x => x.OpenRegistration(), Times.Once);
        _scheduler.Verify(x => x.Schedule(arenaEvent.Object), Times.Once);
    }

    [TestMethod]
    public void Transition_MultiPhaseTarget_ExecutesIntermediateTransitions()
    {
        Mock<IArenaEvent> arenaEvent = BuildEvent(ArenaEventState.RegistrationOpen);

        _service.Transition(arenaEvent.Object, ArenaEventState.Live);

        arenaEvent.Verify(x => x.StartPreparation(), Times.Once);
        arenaEvent.Verify(x => x.Stage(), Times.Once);
        arenaEvent.Verify(x => x.StartLive(), Times.Once);
        _scheduler.Verify(x => x.Schedule(arenaEvent.Object), Times.Once);
    }

	[TestMethod]
	public void Transition_AbortedDuringPreparation_DoesNotForceStagingOrCombat()
	{
		var bout = BuildEvent(ArenaEventState.RegistrationOpen);
		bout.Setup(x => x.StartPreparation()).Callback(() => bout.Object.EnforceState(ArenaEventState.Aborted));
		_service.Transition(bout.Object, ArenaEventState.Live);
		bout.Verify(x => x.Stage(), Times.Never);
		bout.Verify(x => x.StartLive(), Times.Never);
		_scheduler.Verify(x => x.Cancel(bout.Object), Times.Once);
	}

    [TestMethod]
    public void Transition_BackwardOrSameState_NoAction()
    {
        Mock<IArenaEvent> arenaEvent = BuildEvent(ArenaEventState.Preparing);

        _service.Transition(arenaEvent.Object, ArenaEventState.RegistrationOpen);
        _service.Transition(arenaEvent.Object, ArenaEventState.Preparing);

        arenaEvent.Verify(x => x.OpenRegistration(), Times.Never);
        arenaEvent.Verify(x => x.StartPreparation(), Times.Never);
        _scheduler.Verify(x => x.Schedule(It.IsAny<IArenaEvent>()), Times.Never);
    }

    [TestMethod]
    public void Transition_FinalStates_CancelsScheduling()
    {
        Mock<IArenaEvent> arenaEvent = BuildEvent(ArenaEventState.Cleanup);

        _service.Transition(arenaEvent.Object, ArenaEventState.Completed);

        arenaEvent.Verify(x => x.Complete(), Times.Once);
        _ratingsService.Verify(x => x.ApplyDefaultElo(arenaEvent.Object), Times.Once);
        _scheduler.Verify(x => x.Cancel(arenaEvent.Object), Times.Once);
        _scheduler.Verify(x => x.Schedule(It.IsAny<IArenaEvent>()), Times.Never);
    }

    [TestMethod]
    public void Transition_Abort_CancelsScheduling()
    {
        Mock<IArenaEvent> arenaEvent = BuildEvent(ArenaEventState.Live);

        _service.Transition(arenaEvent.Object, ArenaEventState.Aborted);

        arenaEvent.Verify(x => x.Abort(It.IsAny<string>()), Times.Once);
        _ratingsService.Verify(x => x.ApplyDefaultElo(It.IsAny<IArenaEvent>()), Times.Never);
        _scheduler.Verify(x => x.Cancel(arenaEvent.Object), Times.Once);
        _scheduler.Verify(x => x.Schedule(It.IsAny<IArenaEvent>()), Times.Never);
    }

    [TestMethod]
    public void RebootRecovery_InvokesSchedulerRecovery()
    {
        _service.RebootRecovery();

        _scheduler.Verify(x => x.RecoverAfterReboot(), Times.Once);
    }

    [TestMethod]
    public void Transition_NullEvent_Throws()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => _service.Transition(null!, ArenaEventState.Live));
    }

    private static Mock<IArenaEvent> BuildEvent(ArenaEventState initialState)
    {
        ArenaEventState state = initialState;
        Mock<IArenaEvent> arenaEvent = new();
        arenaEvent.SetupGet(x => x.State).Returns(() => state);
        arenaEvent.Setup(x => x.EnforceState(It.IsAny<ArenaEventState>()))
                .Callback<ArenaEventState>(next => state = next);
        return arenaEvent;
    }
}
