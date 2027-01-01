#nullable enable

using System.Diagnostics;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Framework.Diagnostics;
using MudSharp.FutureProg;
using MudSharp.Server;
using MudSharp.Work.Projects.Actions;

namespace MudSharp.Work.Projects.ConcreteTypes;

public abstract partial class ActiveProject
{
	private ProjectCompletionCheckpoint? _completion;
	private string? _persistedCompletion;
	private bool _runningCompletion;
	public bool CompletionInProgress => _completionAwaitingRefund || _resumePaidMaterialPhaseCompletion ||
	                                    _completion is not null || _runningCompletion;
	// A paid contribution may survive a restart before any completion action ran. If the
	// initiator has since lost access, allow the usual cancellation and refund checks.
	internal bool CanCancelRevokedPlot => PlotSizing is not null && _completion is null && !_runningCompletion &&
		(_completionAwaitingRefund || _resumePaidMaterialPhaseCompletion) &&
		this is ActiveLocalProject local && !local.CheckPlotAccess().Allowed;
	protected bool ClosingConfirmedPlot { get; private set; }
	internal ProjectCompletionCheckpoint? Completion => _completion;
	internal long OwnerId => _characterOwnerId;
	private bool HasInfluenceOutcome => this is ActiveLocalProject
		? Gameworld.Influences?.HasProjectOutcome(ProjectDefinition.Id) == true
		: Gameworld.Influences?.HasStudyOutcome(ProjectDefinition.Id) == true;
	protected bool HasCompletionActions => CurrentPhase.CompletionActions.Any() ||
		FinalPhaseRequirementsMet && (ProjectDefinition.OnFinishProg is not null || HasInfluenceOutcome);

	internal void LoadCompletion(string? json)
	{
		_persistedCompletion = json;
		if (json is null) return;

		try
		{
			_completion = ProjectCompletionCheckpoint.Parse(json);
		}
		catch (JsonException)
		{
			// Corruption must neither prevent boot nor authorise another effect.
			_completion = ProjectCompletionCheckpoint.Start(CurrentPhase.Id, ["invalid checkpoint"]) with
			{
				Failure = "Invalid completion record. Restore the original record before recovery."
			};
		}
	}

	protected void ClearCompletion()
	{
		_completion = null;
		_persistedCompletion = null;
	}

	private sealed record Step(IProjectAction? Action, IFutureProg? Prog, bool Influence = false)
	{
		public string Key => Influence ? "influence outcome" : Action switch
		{
			null => $"finish prog #{Prog!.Id}",
			ProgAction authored => $"action #{Action.Id} prog #{authored.ProgId}",
			_ => $"{Action.GetType().Name} #{Action.Id}"
		};

		public bool Execute(ActiveProject project, HashSet<long> markers)
		{
			if (Prog is not null)
			{
				return WorldProgCallback.TryExecute(project.Gameworld,
					Action is null ? RuntimeProgCallback.ProjectFinish : RuntimeProgCallback.ProjectPhaseAction,
					Prog, out _, project);
			}

			CompleteNativeAction(project, Action!, markers);
			return true;
		}
	}

	internal static IEnumerable<IProjectAction> OrderedActions(IEnumerable<IProjectAction> actions) =>
		actions.OrderBy(x => x.SortOrder).ThenBy(x => x.Id);

	private List<Step> Steps(bool final)
	{
		var steps = OrderedActions(CurrentPhase.CompletionActions)
			.Select(x => new Step(x, (x as ProgAction)?.ProgToExecute))
			.ToList();
		if (final && ProjectDefinition.OnFinishProg is { } finish)
		{
			steps.Add(new Step(null, finish));
		}
		if (final && HasInfluenceOutcome) steps.Add(new Step(null, null, Influence: true));

		return steps;
	}

	private bool IsCurrent(ProjectCompletionCheckpoint state) =>
		CurrentPhase?.Id == state.PhaseId && ReferenceEquals(Gameworld.ActiveProjects.Get(Id), this) &&
		AreCurrentPhaseCompletionRequirementsMet();

	// Each write is a barrier. Flush progress before the first attempt and queued effects before
	// advancing. An uncertain commit leaves the old in-memory cursor unable to overwrite a newer one.
	private void Store(ProjectCompletionCheckpoint state, ICharacter? staff = null, string? reason = null)
	{
		if (!IsCurrent(state) || Gameworld.SaveManager.Flushing)
		{
			throw new InvalidOperationException("Project or phase changed during completion.");
		}

		Gameworld.SaveManager.Flush();
		var json = JsonSerializer.Serialize(state);
		WriteCompletion(json, staff, reason);
		_persistedCompletion = json;
		_completion = state;
	}

	internal virtual void WriteCompletion(string json, ICharacter? staff, string? reason)
	{
		var phaseId = CurrentPhase.Id;
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var transaction = db.Database.BeginTransaction();
		var affected = db.ActiveProjects
			.Where(x => x.Id == Id && x.CurrentPhaseId == phaseId && x.CompletionCheckpoint == _persistedCompletion)
			.ExecuteUpdate(set => set.SetProperty(x => x.CompletionCheckpoint, json));
		if (affected != 1) throw new InvalidOperationException("Project completion record changed. Reload before recovery.");
		if (staff is not null)
		{
			db.AccountNotes.Add(new Models.AccountNote
			{
				AccountId = CharacterOwner.Account.Id,
				CharacterId = _characterOwnerId,
				AuthorId = staff.Account.Id,
				TimeStamp = DateTime.UtcNow,
				InGameTimeStamp = (Location ?? staff.Location).DateTime().GetDateTimeString(),
				Subject = $"[Project Recovery] Project #{Id}",
				Text = $"Phase #{phaseId}, {_completion!.Step} acknowledged without replay.\nReason: {reason}"
			});
			db.SaveChanges();
		}

		transaction.Commit();
	}

	protected bool TryCompleteActions(bool final)
	{
		if (_runningCompletion || _completion?.Pending == true) return false;
		if (this is ActiveLocalProject local && !local.CheckInfluence().Allowed) return false;
		if (_completion is null && !HasCompletionActions) return true;
		var steps = Steps(final);
		var keys = steps.Select(x => x.Key).ToArray();
		_completion ??= ProjectCompletionCheckpoint.Start(CurrentPhase.Id, keys);
		if (!_completion.Matches(CurrentPhase.Id, keys)) return false;
		_runningCompletion = true;
		try
		{
			while (_completion.Next < steps.Count)
			{
				if (this is ActiveLocalProject currentLocal && !currentLocal.CheckInfluence().Allowed) return false;
				var step = steps[_completion.Next];
				if (step.Influence)
				{
					// Flush progress and keep workers assigned even on projects with no authored actions.
					// This step can be resumed safely. Its owner reconciles by the active project ID.
					Store(_completion);
					var outcome = Gameworld.Influences?.FinishProject(this);
					if (outcome is not { Allowed: true })
					{
						Store(_completion with { Failure = outcome?.Reason ?? "The influence service is unavailable." });
						return false;
					}

					Store(_completion.Advance(_completion.ResourceMarkers));
					continue;
				}
				if ((step.Action is ProgAction && step.Prog is null) || !string.IsNullOrEmpty(step.Prog?.CompileError))
				{
					Store(_completion with { Failure = "Prog missing or failed to compile. No execution attempted." });
					return false;
				}

				Store(_completion.Begin());
				var markers = _completion.ResourceMarkers.ToHashSet();
				var started = Stopwatch.GetTimestamp();
				var ok = step.Execute(this, markers);
				var elapsed = Stopwatch.GetElapsedTime(started);
				if (!ok || elapsed >= WorldProgCallback.MaximumElapsed)
				{
					Gameworld.DebugMessage($"Project #{Id}, phase #{_completion.PhaseId}, {step.Key} took {elapsed.TotalMilliseconds:N1} ms. Success: {ok}");
				}

				if (!ok)
				{
					Store(_completion with { Failure = "Prog failed or exceeded its execution limit. Check for partial effects." });
					return false;
				}

				Store(_completion.Advance(markers));
			}

			if (!IsCurrent(_completion)) return false;
			if (final)
			{
				if (this is ActiveLocalProject finalLocal && !finalLocal.CheckInfluence().Allowed) return false;
				CommitCompletedProject();
			}
			return true;
		}
		catch (Exception ex)
		{
			ReportCompletionFailure(ex);
			return false;
		}
		finally
		{
			_runningCompletion = false;
		}
	}

	// Do not publish completion, release workers or remove the site until deletion succeeds.
	// The legacy character FK clears its project ID. Physical instances have no such FK.
	internal virtual void CommitCompletedProject()
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var transaction = db.Database.BeginTransaction();
		// ExecuteDelete bypasses tracked relationship fixup. Release the assignment in the
		// same transaction as the checkpoint-guarded deletion.
		if (this is IPersonalProject)
		{
			db.ActiveJobs.Where(x => x.ActiveProjectId == Id)
				.ExecuteUpdate(set => set.SetProperty(x => x.ActiveProjectId, (long?)null));
		}

		var affected = db.ActiveProjects
			.Where(x => x.Id == Id && x.CurrentPhaseId == CurrentPhase.Id && x.CompletionCheckpoint == _persistedCompletion)
			.ExecuteDelete();
		if (affected != 1) throw new InvalidOperationException("The completed project changed. Reload before recovery.");

		db.CharacterInstances.Where(x => x.CurrentProjectId == Id)
			.ExecuteUpdate(set => set
				.SetProperty(x => x.CurrentProjectId, (long?)null)
				.SetProperty(x => x.CurrentProjectLabourId, (long?)null)
				.SetProperty(x => x.CurrentProjectHours, 0.0)
				.SetProperty(x => x.CurrentProjectProjectHours, 0.0));
		transaction.Commit();
	}

	private void ReportCompletionFailure(Exception ex)
	{
		var context = $"Project #{Id}, phase #{_completion!.PhaseId}, {_completion.Step}";
		_completion = _completion with { Failure = $"{ex.GetType().Name}. Check the server log and saved effects." };
		ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(ex, context, false));
		Gameworld.DebugMessage($"{context} paused. Use project recovery show {Id}.");
	}

	internal string Recover(ICharacter staff, string? acknowledgement)
	{
		if (!staff.IsAdministrator() || _runningCompletion || _completion is not { } state || !IsCurrent(state) ||
		    !state.Matches(CurrentPhase.Id, Steps(FinalPhaseRequirementsMet).Select(x => x.Key)))
		{
			return "Recovery refused. Check the active phase, requirements and original action order.";
		}

		if (state.Pending)
		{
			if (string.IsNullOrWhiteSpace(acknowledgement))
			{
				return "This step may have run. Inspect its effects and acknowledge with a reason. Retry is unsafe.";
			}

			try
			{
				Store(state.Advance(state.ResourceMarkers), staff, acknowledgement);
			}
			catch (Exception ex)
			{
				ReportCompletionFailure(ex);
				return "Could not confirm acknowledgement. Check the stored record before continuing.";
			}
		}
		else if (acknowledgement is not null)
		{
			return "No uncertain step to acknowledge. Use retry to resume.";
		}

		_completionAwaitingRefund = false;
		_resumePaidMaterialPhaseCompletion = false;
		// Once every step is confirmed, staff can retire the site after a tenancy or job
		// has ended. No operation or callback may run under this exception.
		ClosingConfirmedPlot = PlotSizing is not null && FinalPhaseRequirementsMet &&
			_completion is { Pending: false, Next: > 0 } confirmed && confirmed.Next == confirmed.Plan.Length;
		try
		{
			// A receipt can only be created after settlement. Never pay or refund again on resumption.
			return CheckForProjectCompletion(ActiveLabour.Select(x => x.Character).ToList(), refundSettled: true)
				? "Project completion resumed."
				: $"Project remains paused. Use project recovery show {Id}.";
		}
		finally
		{
			ClosingConfirmedPlot = false;
		}
	}
}
