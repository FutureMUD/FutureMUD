#nullable enable

using MudSharp.Construction;

namespace MudSharp.Economy.Employment;

internal sealed record WatchInstruction(long PostId, int SiteVersion, long Window)
{
	internal string Key => FormattableString.Invariant($"security/{PostId}/{SiteVersion}/{Window}");
}

internal sealed class StandWatchActionStep(WatchInstruction instruction) : EmploymentActionStepBase(
	EmploymentActionStepType.StandWatch, EmploymentAuthoritySet.Empty, [EmploymentAICapability.CanStandWatch],
	false, false), IEmploymentActionStepLocationHint
{
	internal const string Ineligible = "This post is unavailable or the worker is ineligible for this shift.";
	internal WatchInstruction Instruction { get; } = instruction;

	public IReadOnlyCollection<IRoom> ExecutionLocationHints(IEmploymentTaskContext context, ICharacter actor)
	{
		var staff = FacilitySecurity.For(actor.Gameworld);
		if (staff.DutyOf(actor) is not null) return [];
		return staff.Post(Instruction.PostId)?.RoomId is { } room && actor.Gameworld.Rooms.Get(room) is { } station
			? [station]
			: [];
	}

	public override bool CanExecute(IEmploymentTaskContext context, ICharacter actor, out string reason)
	{
		if (!base.CanExecute(context, actor, out reason)) return false;
		if (FacilitySecurity.For(actor.Gameworld).MayClaim(context.Employer, actor, Instruction)) return true;
		reason = Ineligible;
		return false;
	}

	public override EmploymentActionStepResult Execute(IEmploymentTaskContext context, ICharacter actor)
	{
		var task = context.Employer.TaskBoard.ActiveTasks.FirstOrDefault(x =>
			x.IdempotencyKey == Instruction.Key && x.AssignedEmployee == actor && x.ActionPlan.Steps is [StandWatchActionStep]);
		return task is not null && FacilitySecurity.For(actor.Gameworld).Resume(actor, task, Instruction)
			? new EmploymentActionStepResult(true, "The worker takes up the watch.", Completed: false)
			: EmploymentActionStepResult.Blocked("The worker cannot take the post here.");
	}
}
