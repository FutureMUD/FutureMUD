using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.Server;

namespace MudSharp.RPG.ScriptedEvents;

#nullable enable
internal partial class ScriptedEvent
{
	private const int MaximumRecipientsPerSlice = 32;
	private static readonly TimeSpan RecipientSliceBudget = TimeSpan.FromMilliseconds(20);
	private long _audienceRevision;
	private bool _scanningRecipients;

	private bool StartRecipientScan(ICharacter actor, IReadOnlySet<long>? approved,
		Action<IReadOnlyList<(long CharacterId, string Name, bool Eligible, string Reason)>> completed)
	{
		if (_scanningRecipients)
		{
			actor.OutputHandler.Send("A recipient scan is already running for this template.");
			return false;
		}

		if (actor.Account.ControllingContext is not FuturemudControlContext context ||
		    context.ConnectedWorldCharacter != actor)
		{
			actor.OutputHandler.Send("You must be in the world to scan scripted-event recipients.");
			return false;
		}

		var revision = _audienceRevision;
		var filterSource = CharacterFilterProg?.FunctionText;
		var results = new List<(long CharacterId, string Name, bool Eligible, string Reason)>();
		var scan = EnumerateRecipientPreviews(approved).GetEnumerator();
		void FinishScan()
		{
			_scanningRecipients = false;
			scan.Dispose();
		}

		void ScheduleSlice()
		{
			// The scheduler yields at its work limit. Queue this slice behind other due work.
			Gameworld.Scheduler.AddSchedule(new Schedule(RunSlice, ScheduleType.System, TimeSpan.Zero,
				$"Scripted event #{Id:N0} recipient scan"));
		}

		void RunSlice()
		{
			if (actor.Account.ControllingContext != context || context.ConnectedWorldCharacter != actor ||
			    !actor.IsAdministrator(PermissionLevel.JuniorAdmin))
			{
				FinishScan();
				return;
			}

			if (!IsTemplate || _audienceRevision != revision || filterSource != CharacterFilterProg?.FunctionText ||
			    Gameworld.ScriptedEvents.Get(Id) != this)
			{
				FinishScan();
				actor.OutputHandler.Send("The template's audience changed. Run the preview again.");
				return;
			}

			try
			{
				var started = Stopwatch.GetTimestamp();
				for (var processed = 0; processed < MaximumRecipientsPerSlice; processed++)
				{
					if (!scan.MoveNext())
					{
						FinishScan();
						completed(results);
						return;
					}

					results.Add(scan.Current);
					if (Stopwatch.GetElapsedTime(started) >= RecipientSliceBudget)
					{
						break;
					}
				}

				ScheduleSlice();
			}
			catch (Exception exception)
			{
				FinishScan();
				ExceptionReporter.Annotate(exception, ("Scripted event", () => Id));
				ExceptionReporter.WriteFallback(Console.Error,
					ExceptionReporter.Format(exception, "Scripted event recipient scan", false));
				actor.OutputHandler.Send("The recipient scan stopped with an error. Review the template before trying again.");
			}
		}

		_scanningRecipients = true;
		actor.OutputHandler.Send("Checking scripted-event recipients. You can continue playing while the scan runs.");
		ScheduleSlice();
		return true;
	}

	private void FinishRecipientAssignment(ICharacter actor, int originallyEligible,
		IReadOnlyList<(long CharacterId, string Name, bool Eligible, string Reason)> results)
	{
		if (!ValidateConfiguration(out var error))
		{
			actor.OutputHandler.Send(error.ColourError());
			return;
		}

		var eligible = results.Where(x => x.Eligible).Select(x => x.CharacterId).ToArray();
		List<long?> recipients = [];
		if (eligible.Length > 0)
		{
			// Manual assignment or another lifecycle operation may have changed a recipient between slices.
			using (new FMDB())
			{
				recipients = FMDB.Context.Characters.Where(x => eligible.Contains(x.Id) && !x.IsArchived &&
					    !x.NpcsCharacter.Any() && x.Guest == null &&
					    (x.Status == (int)CharacterStatus.Active || x.Status == (int)CharacterStatus.Retired) &&
					    !FMDB.Context.ScriptedEvents.Any(e => e.SourceTemplateId == Id && e.CharacterId == x.Id))
					.OrderBy(x => x.Id)
					.Select(x => (long?)x.Id).ToList();
			}
		}

		if (recipients.Count > 0) CopyEvents(recipients);
		actor.OutputHandler.Send($"Assigned {recipients.Count.ToString("N0", actor)} copies. {(originallyEligible - recipients.Count).ToString("N0", actor)} originally eligible characters were skipped.");
	}
}
