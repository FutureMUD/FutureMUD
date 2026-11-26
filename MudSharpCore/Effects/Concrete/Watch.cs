using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Health;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

public class Watch : Effect, IRemoteObservationEffect, IScoreAddendumEffect
{
    public ICharacter CharacterOwner { get; set; }
    public string ExitDescription { get; set; }
    public IRoom RoomOwner { get; set; }
    private readonly IRoomExit _watchedExit;

    internal bool CanObserveThroughExit() =>
        CharacterOwner.Location is { } origin && ReferenceEquals(origin.GetExitTo(RoomOwner, CharacterOwner), _watchedExit) &&
        CharacterOwner.CanSee(origin, _watchedExit) &&
        (_watchedExit.Exit.Door is not { IsOpen: false } door || door.CanSeeThrough(CharacterOwner.Body));

    public Watch(IRoom owner, ICharacter characterOwner, IFutureProg applicabilityProg = null) : base(owner,
        applicabilityProg)
    {
        RoomOwner = owner;
        _watchedExit = characterOwner.Location.GetExitTo(owner, characterOwner);
        ExitDescription = _watchedExit.OutboundDirectionDescription;
        CharacterOwner = characterOwner;
        RegisterEvents();
    }

    public override void Login()
    {
        RegisterEvents();
    }

    protected void RegisterEvents()
    {
        CharacterOwner.OnQuit -= CharacterOwner_NoLongerValid;
        CharacterOwner.OnQuit += CharacterOwner_NoLongerValid;
        CharacterOwner.OnDeath -= CharacterOwner_NoLongerValid;
        CharacterOwner.OnDeath += CharacterOwner_NoLongerValid;
        CharacterOwner.OnMoved -= CharacterOwner_OnMoved;
        CharacterOwner.OnMoved += CharacterOwner_OnMoved;
        CharacterOwner.OnStateChanged -= CharacterOwner_OnStateChanged;
        CharacterOwner.OnStateChanged += CharacterOwner_OnStateChanged;
        CharacterOwner.OnEngagedInMelee -= CharacterOwner_NoLongerValid;
        CharacterOwner.OnEngagedInMelee += CharacterOwner_NoLongerValid;
    }

    protected void ReleaseEvents()
    {
        CharacterOwner.OnQuit -= CharacterOwner_NoLongerValid;
        CharacterOwner.OnDeath -= CharacterOwner_NoLongerValid;
        CharacterOwner.OnMoved -= CharacterOwner_OnMoved;
        CharacterOwner.OnStateChanged -= CharacterOwner_OnStateChanged;
        CharacterOwner.OnEngagedInMelee -= CharacterOwner_NoLongerValid;
    }

    private void CharacterOwner_OnStateChanged(IPerceivable owner)
    {
        if (!CharacterState.Conscious.HasFlag(CharacterOwner.State))
        {
            StopWatching();
        }
    }

    private void CharacterOwner_OnMoved(object sender, Movement.MoveEventArgs e)
    {
        StopWatching();
    }

    protected override string SpecificEffectType => "Watch";

    public override string Describe(IPerceiver voyeur)
    {
        return "Watching a location from afar.";
    }

    private void CharacterOwner_NoLongerValid(IPerceivable owner)
    {
        StopWatching();
    }

    private void StopWatching()
    {
        var master = CharacterOwner.EffectsOfType<WatchMaster>().FirstOrDefault(x => x.WatchEffects.Contains(this));
        if (master is null) Owner.RemoveEffect(this, true);
        else master.RemoveSpiedRoom(RoomOwner);
    }

    public override void RemovalEffect()
    {
        ReleaseEvents();
        CharacterOwner.EffectsOfType<WatchMaster>().FirstOrDefault()?.DetachWatch(this);
    }

    public void HandleOutput(string text, ILocation location)
    {
        if (!CharacterOwner.EffectsOfType<WatchMaster>().Any(x => x.WatchEffects.Contains(this)))
        {
            Owner.RemoveEffect(this, true);
            return;
        }

        if (!CanObserveThroughExit())
        {
            return;
        }

        CharacterOwner.OutputHandler.Send($"[{location.HowSeen(CharacterOwner)} ({$"to {ExitDescription}".Colour(Telnet.Green)})]\r\n{text}");
    }

	public bool Observes(SpatialLocation source)
	{
		if (!ReferenceEquals(source.Room, RoomOwner)) return false;
		if (source.Room.RouteDefinition is null)
		{
			return true;
		}

		if (!source.RoutePositionMetres.HasValue)
		{
			return false;
		}

		var watchedExit = _watchedExit.Exit.RoomExitFor(RoomOwner);
		if (watchedExit is null ||
		    !RouteSpatialService.Instance.TryGetExitAnchor(watchedExit, RoomOwner, out var anchor))
		{
			return false;
		}

		var maximumDistance = Gameworld.GetStaticDouble("RouteCellVeryDistantDistanceMetres");
		if (!double.IsFinite(maximumDistance) || maximumDistance <= 0.0)
		{
			maximumDistance = RouteSpatialConfiguration.Default.VeryDistantDistanceMetres;
		}

		var nearest = Math.Clamp(
			source.RoutePositionMetres.Value,
			anchor!.MinimumPositionMetres,
			anchor.MaximumPositionMetres);
		return Math.Abs(source.RoutePositionMetres.Value - nearest) <= maximumDistance;
	}

    public void HandleOutput(IOutput output, ILocation location)
    {
        if (!CharacterOwner.EffectsOfType<WatchMaster>().Any(x => x.WatchEffects.Contains(this)))
        {
            Owner.RemoveEffect(this, true);
            return;
        }

        if (!CanObserveThroughExit())
        {
            return;
        }

        if (output is EmoteOutput eo)
        {
            if (output.Flags.HasFlag(OutputFlags.NoticeCheckRequired))
            {
                EmoteOutput newEO = new(eo);
                newEO.NoticeCheckDifficulty = newEO.NoticeCheckDifficulty.StageUp(3);
                output = newEO;
            }
        }

        if (!output.ShouldSee(CharacterOwner))
        {
            return;
        }

        ICheck check = Gameworld.GetCheck(CheckType.WatchLocation);
        if (!output.Flags.HasFlag(OutputFlags.PurelyAudible))
        {
            Difficulty difficulty = CharacterOwner.Location.Terrain(CharacterOwner).SpotDifficulty
                                           .Highest(RoomOwner.Terrain(CharacterOwner).SpotDifficulty)
                                           .StageUp(CharacterOwner.EffectsOfType<WatchMaster>().First().WatchEffects
                                                                  .Count);
            if (check.Check(CharacterOwner, difficulty).IsFail())
            {
                return;
            }
        }

        if (!output.Flags.HasFlag(OutputFlags.PurelyAudible) && output is IEmoteOutput { DefaultSource: IMortalPerceiver seen } &&
            CharacterOwner.CanSee(seen))
            CharacterOwner.SeeTarget(seen);
        CharacterOwner.OutputHandler.Send(new PrependOutputWrapper(output,
            $"[{location.HowSeen(CharacterOwner)} ({$"to {ExitDescription}".Colour(Telnet.Green)})]\r\n"));

        if (!CharacterOwner.IsPlayerCharacter && !output.Flags.HasFlag(OutputFlags.PurelyAudible) &&
            output is IEmoteOutput { DefaultSource: ICharacter source } && source.IsPlayerCharacter)
        {
            NpcAgentRuntime.ObservedWatch(CharacterOwner, this, source);
        }
    }

    public bool ShowInScore => true;
    public bool ShowInHealth => false;
    public string ScoreAddendum => $"You are watching {RoomOwner.HowSeen(CharacterOwner)}.";
}
