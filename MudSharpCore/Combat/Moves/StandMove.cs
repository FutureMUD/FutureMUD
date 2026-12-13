using MudSharp.Body.Position.PositionStates;

namespace MudSharp.Combat.Moves;

public class StandMove : RepositionMove
{
	public StandMove()
	{
		TargetState = PositionStanding.Instance;
	}

	public override string Description => "Attempting to stand up.";
	protected override bool ReportBlocker => false;
}
