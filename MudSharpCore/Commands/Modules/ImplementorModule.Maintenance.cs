#nullable enable

using System.Globalization;
using MudSharp.Accounts;
using MudSharp.Effects.Concrete;

namespace MudSharp.Commands.Modules;

public partial class ImplementorModule
{
	private const string MaintenanceHelp = @"Founders can review, run and schedule the engine's built-in maintenance tasks. All times are real UTC.

	#3maintenance#0 - list tasks and see when they are due
	#3maintenance show <task>#0 - see scope, schedule, last result and scan position
	#3maintenance history <task>#0 - see the ten most recent results (orphan scans omit empty pages)
	#3maintenance preview <task>#0 - inspect the next pass without advancing the scan
	#3maintenance run <task>#0 - run one pass, even when automatic runs are off
	#3maintenance backlog <task> [passes]#0 - work through the remainder of one sweep, up to 10000 passes or two hours
	#3maintenance cancel <task>#0 - stop a backlog after any pass already started
	#3maintenance report orphans [page]#0 - review candidate IDs from the current scan in this session
	#3maintenance schedule <task> <interval> [HH:mm]#0 - repeat at an interval, optionally starting at a specified UTC time
	#3maintenance retain <task> <days|default> [minimum]#0 - set real days to keep, with an optional row minimum for shopperlogs
	#3maintenance hold <playerlogs|npclogs> <account ID>#0 - protect an account in this log
	#3maintenance release <playerlogs|npclogs> <account ID>#0 - remove that protection
	#3maintenance disable <task>#0 - stop automatic runs
	#3maintenance reset <task>#0 - restore the built-in schedule and keep the scan position

Use whole minutes, hours or days, from #31m#0 to #3365d#0. For example, #3maintenance schedule visits 1d 03:30#0 runs daily at 03:30 UTC. Missed intervals run once when possible. Only one pass runs at a time.

Retention is independent of scheduling. Use 1 to 36500 real days. For example, #3maintenance retain shopperlogs 90d 50#0 keeps at least 50 rows per shopper. The minimum may be 0 to 1000. Restoring defaults preserves holds. Changing retention or holds restarts that scan.

A backlog starts one task at a time, shares heartbeats with due tasks and keeps the existing schedule and holds. It stops on completion, limits, a partial result, failure, cancellation or shutdown. Check progress with #3maintenance show <task>#0. A restart keeps the saved scan position and ends the backlog.

Changes and destructive passes require confirmation. The pass checks current eligibility when it runs. Inspect a failed or interrupted task before resuming it. Use #3maintenance report orphans#0 after an orphan pass. The report resets on restart, at the next sweep or after a full range of up to 100000 candidates. It cannot delete anything.";

	[PlayerCommand("Maintenance", "maintenance")]
	[CommandPermission(PermissionLevel.Founder)]
	[HelpInfo("maintenance", MaintenanceHelp, AutoHelp.HelpArg)]
	protected static void Maintenance(ICharacter actor, string input)
	{
		if (!CanMaintain(actor) || actor.Gameworld.ServerMaintenance is not { } service)
		{
			actor.Send("Maintenance requires a founder account and a running maintenance service.".ColourError());
			return;
		}

		var ss = new StringStack(input.RemoveFirstWord());
		var action = ss.PopSpeech().ToLowerInvariant();
		if (action is "" or "list" && ss.IsFinished)
		{
			var rows = service.Tasks.Select(x => new[]
			{
				x.Key.ColourName(), ScheduleText(x.IntervalMinutes, actor),
				x.Retention is { } policy ? $"{policy.Days.ToString("N0", actor)}d".ColourValue() : "-",
				x.Paused ? "Paused".ColourError() : DueText(x.NextRunUtc, actor),
				(service.Backlog is { StopReason: null } active && active.Key == x.Key ? "Backlog" : x.Outcome)
					.Colour(x.Paused ? Telnet.Red : Telnet.Green),
				x.LastFinishedUtc?.ToString("yyyy-MM-dd HH:mm", actor) ?? "-"
			});
			actor.Send("Server maintenance (UTC)\n" +
				StringUtilities.GetTextTable(rows, new[] { "Task", "Interval", "Keep", "Next", "Status", "Last finish" }, actor, Telnet.Green) +
				$"\nUse {"maintenance show <task>".ColourCommand()} or {"help maintenance".ColourCommand()}.");
			return;
		}

		var key = ss.PopSpeech().ToLowerInvariant();
		var task = service.Tasks.FirstOrDefault(x => x.Key == key);
		if (task is null)
		{
			actor.Send($"Choose a task from {service.Tasks.Select(x => x.Key.ColourName()).ListToString()}. See {"help maintenance".ColourCommand()}.");
			return;
		}

		switch (action)
		{
			case "show" when ss.IsFinished:
				actor.Send(DescribeTask(task, actor, service.Backlog));
				return;
			case "history" when ss.IsFinished:
				actor.Send(DescribeHistory(task, actor));
				return;
			case "preview" when ss.IsFinished:
				actor.Send(task.Description + RetentionText(task, actor));
				SendMaintenance(actor, service.Preview(key));
				return;
			case "backlog":
				var passes = ServerMaintenanceService.MaximumBacklogPasses;
				if (!ss.IsFinished && (!int.TryParse(ss.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out passes) ||
				    passes is < 1 or > ServerMaintenanceService.MaximumBacklogPasses || !ss.IsFinished)) break;
				ConfirmMaintenance(actor, service, [task],
					$"Work through {key.ColourName()} from the current position for up to {passes.ToString("N0", actor).ColourValue()} " +
					$"{"pass".Pluralise(passes != 1)} or {ServerMaintenanceService.BacklogBudget.Describe(actor)}, keeping the schedule and holds. " +
					$"Use {$"maintenance cancel {key}".ColourCommand()} to stop after a started pass. Begin now",
					id => SendMaintenance(actor, service.StartBacklog(key, task.Revision, id, passes)));
				return;
			case "cancel" when ss.IsFinished:
				SendMaintenance(actor, service.CancelBacklog(key, actor.Account.Id));
				return;
			case "report" when key == "orphans":
				var page = 1;
				if (!ss.IsFinished && (!int.TryParse(ss.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out page) ||
				    page < 1 || !ss.IsFinished)) break;
				actor.Send(DescribeOrphanReport(service.OrphanReport, page, actor));
				return;
			case "run" when ss.IsFinished:
				if (task.ReportOnly)
				{
					SendMaintenance(actor, service.Run(key, task.Revision, actor.Account.Id));
					return;
				}
				ConfirmMaintenance(actor, service, [task], $"Run one pass of {key.ColourName()} now",
					id => SendMaintenance(actor, service.Run(key, task.Revision, id)));
				return;
			case "disable" when ss.IsFinished:
			case "reset" when ss.IsFinished:
				var reset = action == "reset";
				var target = reset ? $"Restore the built-in schedule ({ScheduleText(task.DefaultMinutes, actor)})" :
					"Disable automatic runs";
				ConfirmMaintenance(actor, service, [task], $"{target} for {key.ColourName()}",
					id => SendMaintenance(actor, service.Configure(key, task.Revision, id, null, null, reset)));
				return;
			case "retain":
			case "retention":
				if (task.Retention is not { } current || task.DefaultRetention is not { } defaults)
				{
					actor.Send("That task has no adjustable retention window here.".ColourError());
					return;
				}

				var window = ss.PopSpeech().ToLowerInvariant();
				var restore = window == "default";
				var days = defaults.Days;
				if (!restore && !TryMaintenanceDays(window, out days)) break;
				int? minimum = null;
				if (!ss.IsFinished)
				{
					if (restore || current.MinimumPerShopper is null ||
					    !int.TryParse(ss.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var floor) ||
					    floor is < 0 or > ServerMaintenanceService.MaximumShopperMinimum || !ss.IsFinished) break;
					minimum = floor;
				}

				var rowsToKeep = restore ? defaults.MinimumPerShopper : minimum ?? current.MinimumPerShopper;
				var extra = rowsToKeep is { } n
					? $" with a minimum of {n.ToString("N0", actor)} {"row".Pluralise(n != 1)} per shopper"
					: "";
				ConfirmMaintenance(actor, service, [task],
					$"Set {key.ColourName()} retention to {days.ToString("N0", actor).ColourValue()} real {"day".Pluralise(days != 1)}{extra} and restart the scan without changing the schedule or holds",
					id => SendMaintenance(actor, service.SetRetention(key, task.Revision, id, restore ? null : days, minimum)));
				return;
			case "hold":
			case "release":
				if (task.Retention?.HeldAccountIds is not { } holds ||
				    !long.TryParse(ss.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var account) ||
				    account <= 0 || !ss.IsFinished) break;
				var holding = action == "hold";
				if (holding == holds.Contains(account))
				{
					actor.Send(holding ? "That account is already on hold." : "That account is not on hold.");
					return;
				}

				var name = ServerMaintenanceJobs.Read(db => db.Accounts.Where(x => x.Id == account)
					.Select(x => x.Name).SingleOrDefault());
				if (holding && name is null)
				{
					actor.Send("There is no such account.".ColourError());
					return;
				}

				var accountLabel = $"#{account.ToString("N0", actor)} {name}".TrimEnd().ColourName();
				ConfirmMaintenance(actor, service, [task], holding
						? $"Protect account {accountLabel} from {key.ColourName()} cleanup"
						: $"Release account {accountLabel} and allow expired {key.ColourName()} entries to be deleted on the next pass",
					id => SendMaintenance(actor, service.SetAccountHold(key, task.Revision, id, account, holding)));
				return;
			case "schedule":
				if (!TryMaintenanceInterval(ss.PopSpeech(), out var minutes)) break;
				TimeOnly? first = null;
				if (!ss.IsFinished)
				{
					var time = ss.PopSpeech();
					// TimeOnly can normalise 24:00 to 00:00. Require the exact clock time we will display.
					if (!ss.IsFinished || !TimeOnly.TryParseExact(time, "HH:mm", CultureInfo.InvariantCulture,
						    DateTimeStyles.None, out var anchor) ||
					    time != anchor.ToString("HH:mm", CultureInfo.InvariantCulture)) break;
					first = anchor;
				}
				var start = first is null ? "after one interval" : $"at the next {first:HH:mm} UTC";
				ConfirmMaintenance(actor, service, [task],
					$"Run {key.ColourName()} every {ScheduleText(minutes, actor)}, starting {start}",
					id => SendMaintenance(actor, service.Configure(key, task.Revision, id, minutes, first)));
				return;
		}

		actor.Send(MaintenanceHelp.SubstituteANSIColour());
	}

	internal static bool TryMaintenanceDays(string text, out int days)
	{
		var number = text.EndsWith('d') || text.EndsWith('D') ? text.AsSpan(0, text.Length - 1) : text.AsSpan();
		return int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out days) &&
		       days is >= 1 and <= ServerMaintenanceService.MaximumRetentionDays;
	}

	internal static bool TryMaintenanceInterval(string text, out int minutes)
	{
		minutes = 0;
		if (text.Length < 2 || !int.TryParse(text.AsSpan(0, text.Length - 1), NumberStyles.None,
			    CultureInfo.InvariantCulture, out var count) || count < 1) return false;
		var scale = char.ToLowerInvariant(text[^1]) switch { 'm' => 1, 'h' => 60, 'd' => 1440, _ => 0 };
		if (scale == 0 || count > ServerMaintenanceService.MaximumMinutes / scale) return false;
		minutes = count * scale;
		return true;
	}

	private static bool CanMaintain(ICharacter actor) =>
		actor.PermissionLevel == PermissionLevel.Founder && actor.Account is { Id: > 0, Authority.Level: PermissionLevel.Founder };

	private static string DueText(DateTime? utc, ICharacter actor) =>
		utc?.ToString("yyyy-MM-dd HH:mm", actor).ColourValue() ?? "-";

	private static string ScheduleText(int? minutes, ICharacter actor) =>
		minutes is { } amount ? TimeSpan.FromMinutes(amount).Describe(actor).ColourValue() : "Off";

	private static string RetentionText(MaintenanceTaskInfo task, ICharacter actor)
	{
		if (task.Retention is not { } policy || task.DefaultRetention is not { } defaults) return "";
		var text = new StringBuilder();
		text.Append($"\nKeep {policy.Days.ToString("N0", actor).ColourValue()} real {"day".Pluralise(policy.Days != 1)} (default {defaults.Days.ToString("N0", actor)}).");
		if (policy.MinimumPerShopper is { } floor)
			text.Append($" Keep at least {floor.ToString("N0", actor).ColourValue()} {"row".Pluralise(floor != 1)} per shopper (default {defaults.MinimumPerShopper!.Value.ToString("N0", actor)}).");
		if (policy.HeldAccountIds is { } holds)
			text.Append(holds.Count == 0 ? " No account holds." :
				$"\nAccounts on hold in this log: {holds.Select(id => $"#{id.ToString("N0", actor)}".ColourValue()).ListToString()}.");
		if (policy.ChangedByAccountId is { } id)
			text.Append($" Last retention change by account #{id.ToString("N0", actor)}.");
		return text.ToString();
	}

	internal static string DescribeOrphanReport(MaintenanceItemReport? report, int page, ICharacter actor)
	{
		const int pageSize = 50;
		if (report is null) return $"No report in this session. Use {"maintenance run orphans".ColourCommand()} first.";
		var pages = Math.Max(1, (report.Candidates.Count + pageSize - 1) / pageSize);
		if (page < 1 || page > pages) return $"Choose a page from 1 to {pages.ToString("N0", actor)}.".ColourError();

		var text = new StringBuilder();
		text.AppendLine($"Report only. {report.Candidates.Count.ToString("N0", actor).ColourValue()} possible orphans. " +
			$"Page {page.ToString("N0", actor)} of {pages.ToString("N0", actor)}.");
		text.AppendLine((report.AfterId == 0 ? "From the beginning" : $"After #{report.AfterId.ToString("N0", actor)}") +
			(report.ReachedEnd ? " through the end of the sweep." : $" through #{report.ThroughId.ToString("N0", actor)}."));
		if (report.Incomplete) text.AppendLine("Some custody records could not be checked.".ColourError());
		text.AppendLine("Verify ownership before acting. Other references may exist. This list resets with a new range or restart.");
		text.Append(string.Join(", ", report.Candidates.Skip((page - 1) * pageSize).Take(pageSize)
			.Select(x => $"#{x.ToString("N0", actor)}".ColourValue())));
		return text.ToString();
	}

	private static string DescribeTask(MaintenanceTaskInfo task, ICharacter actor, MaintenanceBacklog? backlog)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"{task.Key.ColourName()} {(task.ReportOnly ? "(report only)" : "")}".TrimEnd());
		sb.AppendLine(task.Description + RetentionText(task, actor));
		if (backlog?.Key == task.Key)
		{
			sb.AppendLine($"Backlog by account #{backlog.AccountId.ToString("N0", actor)} from {DueText(backlog.StartedUtc, actor)} UTC. " +
				$"{backlog.CompletedPasses.ToString("N0", actor).ColourValue()} of up to {backlog.MaximumPasses.ToString("N0", actor)} passes finished.");
			sb.AppendLine(backlog.StopReason ??
				$"Running until {DueText(backlog.DeadlineUtc, actor)} UTC at latest. Use {$"maintenance cancel {task.Key}".ColourCommand()} to stop.");
		}
		if (task.ReportOnly) sb.AppendLine($"Review this session's IDs with {"maintenance report orphans".ColourCommand()}.");
		sb.AppendLine($"Automatic interval {ScheduleText(task.IntervalMinutes, actor)}. Built-in interval {ScheduleText(task.DefaultMinutes, actor)}.");
		sb.AppendLine(task.ConfiguredByAccountId is { } staff ? $"Configured by account #{staff.ToString("N0", actor)}." : "Using the built-in schedule.");
		sb.AppendLine(task.Paused ? "Automatic runs paused. Inspect before retrying or changing this schedule.".ColourError() :
			$"Next run (UTC) {DueText(task.NextRunUtc, actor)}");
		if (task.Cursor != 0)
		{
			var position = task.Retention?.HeldAccountIds is null ? "Continue after" : "Resume at command";
			sb.AppendLine($"{position} #{task.Cursor.ToString("N0", actor).ColourValue()}.");
		}
		var by = task.LastStartedUtc is null ? "" : task.LastRunByAccountId is { } id ? $" by account #{id.ToString("N0", actor)}" : " automatically";
		sb.AppendLine($"Last pass{by} (UTC) {DueText(task.LastStartedUtc, actor)} to {DueText(task.LastFinishedUtc, actor)}");
		sb.AppendLine(task.Outcome.Colour(task.Paused ? Telnet.Red : Telnet.Green));
		return sb.Append(task.Result).ToString();
	}

	private static string DescribeHistory(MaintenanceTaskInfo task, ICharacter actor)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"Recent {task.Key.ColourName()} passes, newest first (UTC)");
		if (task.ReportOnly) sb.AppendLine("Empty, complete scans are omitted. The latest pass is always shown by maintenance show.");
		if (task.History.Count == 0) sb.AppendLine("No saved results.");
		foreach (var entry in task.History)
		{
			var source = entry.AccountId is { } id ? $"Account #{id.ToString("N0", actor)}" : "Automatic";
			var elapsed = entry.FinishedUtc - entry.StartedUtc;
			sb.AppendLine($"{entry.StartedUtc.ToString("yyyy-MM-dd HH:mm:ss", actor).ColourValue()}  {source}  " +
				$"{entry.Outcome.Colour(entry.Outcome == "Succeeded" ? Telnet.Green : Telnet.Red)}  " +
				$"{Math.Max(0, elapsed.TotalMilliseconds).ToString("N0", actor)} ms");
			sb.AppendLine(entry.Result);
		}
		return sb.ToString();
	}

	private static void SendMaintenance(ICharacter actor, MaintenanceReply reply) =>
		actor.Send(reply.Success ? reply.Message : reply.Message.ColourError());

	private static void ConfirmMaintenance(ICharacter actor, IServerMaintenance service, MaintenanceTaskInfo[] tasks,
		string description, Action<long> accepted)
	{
		if (actor.EffectsOfType<IProposalEffect>().Any(x => x.Proposal.Keywords.Contains("maintenance")))
		{
			actor.Send($"Resolve your existing maintenance proposal first. Use {"accept ?".ColourCommand()} to see pending proposals.");
			return;
		}

		var accountId = actor.Account.Id;
		actor.Send(string.Join("\n", tasks.Select(x => x.Description + RetentionText(x, actor) +
			(x.Paused ? $"\n{x.Outcome}. {x.Result}".ColourError() : ""))) +
			$"\n{description}? This uses the eligible records at execution time.\nUse {"accept maintenance".ColourCommand()} or {"decline maintenance".ColourCommand()} within two minutes.");
		void Cancel() => actor.Send("You leave maintenance unchanged.");
		actor.AddEffect(new Accept(actor, new GenericProposal(_ =>
		{
			if (!CanMaintain(actor) || actor.Account.Id != accountId || !ReferenceEquals(service, actor.Gameworld.ServerMaintenance) ||
			    tasks.Any(x => !service.Tasks.Any(current => current.Key == x.Key && current.Revision == x.Revision)))
			{
				actor.Send("Authority or task state changed. Review the current settings and try again.".ColourError());
				return;
			}

			accepted(accountId);
		}, _ => Cancel(), Cancel, description, "maintenance", tasks[0].Key)), TimeSpan.FromMinutes(2));
	}

	private static void ConfirmLegacyRemains(ICharacter actor)
	{
		if (!CanMaintain(actor) || actor.Gameworld.ServerMaintenance is not { } service)
		{
			actor.Send("Founder maintenance is unavailable.".ColourError());
			return;
		}

		var corpses = service.Tasks.Single(x => x.Key == "corpses");
		var npcs = service.Tasks.Single(x => x.Key == "deadnpcs");
		ConfirmMaintenance(actor, service, [corpses, npcs], "Run one corpse and one dead NPC pass now", id =>
		{
			var first = service.Run(corpses.Key, corpses.Revision, id);
			SendMaintenance(actor, first);
			if (first.Success) SendMaintenance(actor, service.Run(npcs.Key, npcs.Revision, id));
		});
	}
}
