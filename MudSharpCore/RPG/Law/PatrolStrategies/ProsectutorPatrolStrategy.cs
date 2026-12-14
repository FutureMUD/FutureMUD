using MudSharp.Construction.Boundary;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI;

namespace MudSharp.RPG.Law.PatrolStrategies;

public class ProsectutorPatrolStrategy : PatrolStrategyBase
{
    /// <inheritdoc />
    public override string Name => "Prosecutor";

    public ProsectutorPatrolStrategy(IFuturemud gameworld) : base(gameworld)
    {
    }

    protected override void PatrolTickPreparationPhase(IPatrol patrol)
    {
        if (patrol.PatrolMembers.All(x => x.Location == patrol.LegalAuthority.CourtLocation))
        {
            patrol.PatrolPhase = PatrolPhase.Patrol;
            patrol.LastArrivedTime = RuntimeClock.UtcNow;
            patrol.LastMajorNode = patrol.LegalAuthority.CourtLocation;
            patrol.NextMajorNode = patrol.LegalAuthority.CourtLocation;
            return;
        }

        base.PatrolTickPreparationPhase(patrol);
    }

    protected override void PatrolTickPatrolPhase(IPatrol patrol)
    {
        if (patrol.ActiveEnforcementTarget != null)
        {
            return;
        }

        // Patrol can only be completed if there is no trial on-going
        if (patrol.PatrolLeader.Location
                  .CharactersInImmediateVicinity(patrol.PatrolLeader)
                  .All(x => !x.EffectsOfType<OnTrial>(y => y.LegalAuthority == patrol.LegalAuthority).Any()))
        {
            if (RuntimeClock.UtcNow - patrol.LastArrivedTime >= patrol.PatrolRoute.LingerTimeMajorNode)
            {
                patrol.CompletePatrol();
                return;
            }

            if (!patrol.PatrolRoute.TimeOfDays.Contains(patrol.PatrolLeader.Location.CurrentTimeOfDay))
            {
                patrol.CompletePatrol();
                return;
            }
        }


        if (patrol.PatrolLeader.Location != patrol.NextMajorNode)
        {
            FollowingPath effect = patrol.PatrolLeader.CombinedEffectsOfType<FollowingPath>().FirstOrDefault();
            if (effect != null)
            {
                return;
            }

            List<IRoomExit> path = patrol.PatrolLeader
                             .PathBetween(patrol.NextMajorNode, 20,
                                 PathSearch.PathIncludeUnlockableDoors(patrol.PatrolLeader))
                             .ToList();
            // If we can't find a path, try to get closer at least
            if (path.Count == 0)
            {
                path = patrol.PatrolLeader.PathBetween(patrol.NextMajorNode, 50,
                    PathSearch.IgnorePresenceOfDoors).ToList();
                if (path.Count == 0)
                {
                    if (RuntimeClock.UtcNow - patrol.LastArrivedTime > TimeSpan.FromMinutes(3))
                    {
                        // Abort patrol
                        patrol.AbortPatrol();
                        return;
                    }

                    return;
                }
            }

            BeginPatrolPath(patrol.PatrolLeader, path);
            return;
        }

        // Argue in the trials
        OnTrial trial = patrol.PatrolLeader.Location
                                    .CharactersInImmediateVicinity(patrol.PatrolLeader)
                                    .SelectNotNull(x => x.EffectsOfType<OnTrial>(hearing => hearing.LegalAuthority == patrol.LegalAuthority).FirstOrDefault())
                                    .FirstOrDefault();
		if (trial is null)
		{
			return;
		}

		if (trial.PresidingInstance == 0 && (trial.Prosecutor is null ||
		    !trial.Prosecutor.ColocatedWith(trial.CharacterOwner) ||
		    !trial.Prosecutor.CombinedEffectsOfType<PatrolMemberEffect>().Any(x =>
			    x.Patrol?.LegalAuthority == patrol.LegalAuthority &&
			    x.Patrol.PatrolStrategy.Name == "Prosecutor")))
		{
			trial.Prosecutor = patrol.PatrolLeader;
		}

		if (!CharacterInstanceIdentityComparer.SamePhysicalInstanceOrBody(trial.Prosecutor, patrol.PatrolLeader))
		{
			return;
		}

		if (trial.Phase.In(TrialPhase.Case, TrialPhase.ClosingArguments) &&
		    NpcEmbodiedTools.AdvocateController(patrol.PatrolLeader, trial) is null && Dice.Roll(1, 3) == 1)
		{
			trial.HandleArgueCommand(patrol.PatrolLeader, false);
        }
    }
}
