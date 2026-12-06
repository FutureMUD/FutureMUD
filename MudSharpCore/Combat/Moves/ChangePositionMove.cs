using MudSharp.Body.Position;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class ChangePositionMove : RepositionMove
{
	public IPositionState DesiredState
	{
		get => TargetState;
		init => TargetState = value;
	}

	protected override bool ReportBlocker => false;

	protected override Difficulty RecoveryAfterReposition =>
		Assailant.PositionState.Upright || Assailant.PositionState.MoveRestrictions == MovementAbility.Free
			? Difficulty.Easy
			: Difficulty.Hard;
}
