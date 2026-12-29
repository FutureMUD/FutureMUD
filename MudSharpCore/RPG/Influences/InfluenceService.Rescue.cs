#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy.Employment;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Material;
using MudSharp.Health;
using MudSharp.Movement;
using System;
using System.Collections.Generic;
using System.Linq;
using InfluenceReceipt = MudSharp.Models.InfluenceReceipt;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	public bool TracksEnvironmentalInjuries => _scales.Values.Any(x => x.Active && x.Rules.Devotion?.Rescue is not null);

	// The resolver supplies only real damage. A spill, an item, a self-inflicted wound,
	// a cloud created by a character or injury from a rite cannot open a rescue.
	public void RecordEnvironmentalInjury(ICharacter casualty, IContinuousExposureWound wound, ExposureSourceKind source,
		WoundSeverity previousSeverity)
	{
		if (source is not (ExposureSourceKind.Ground or ExposureSourceKind.Ambient or
		    ExposureSourceKind.Atmosphere or ExposureSourceKind.Immersion) ||
		    !ReferenceEquals(wound.Parent, casualty) || wound.ActorOrigin is not null ||
		    wound.ExposureKey is not { Length: > 0 } key || wound.RealTimeOfWound is not { } wounded ||
		    !Live(casualty) || casualty.Location is not { } room) return;

		var now = Now;
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || scale.Rules.Devotion?.Rescue is not { } rescue ||
			    !scale.People.TryGetValue(Id(casualty), out var person) ||
			    person.State.Service?.RescuedUntil > now || now < wounded ||
			    person.State.Service?.Injury is { } prior && now - prior.Opened < TimeSpan.FromSeconds(rescue.IncidentSeconds) ||
			    previousSeverity >= rescue.MinimumSeverity || wound.Severity < rescue.MinimumSeverity ||
			    !CharacterState.Able.HasFlag(casualty.State) ||
			    Ground(scale, room, now) is not { } ground || ground.Effective > rescue.DangerMaximum ||
			    casualty.EffectsOfType<Dragging.DragTarget>().Any()) continue;
			var record = person.State.Service ??= new ServiceRecord();
			// Continuous damage reuses a wound. Its creation may precede the qualifying injury by days.
			record.Injury = new ServiceInjury(Guid.NewGuid(), casualty.Body.Id, room.Id, key, wounded, now);
			Changed(scale, person);
		}
	}

	private void CloseInjuryOnArrival(ICharacter actor, IRoom site, DateTime now)
	{
		// Even a solo return or a teleport closes this case. Only a qualifying departure
		// captured before entry can still earn a handover at the end of this movement.
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || scale.Rules.Devotion?.Rescue is not { } rules ||
			    !scale.People.TryGetValue(Id(actor), out var person) ||
			    person.State.Service is not { Injury: { } injury } record || injury.BodyId != actor.Body.Id ||
			    Ground(scale, site, now) is not { } ground || ground.Effective < rules.SafeMinimum) continue;
			record.Injury = null;
			record.RescuedUntil = now.AddSeconds(rules.RepeatSeconds);
			Changed(scale, person);
		}
	}

	private static bool Bearer(IMovement movement, IDragging drag, ICharacter helper, IRoom room, ICharacter casualty) =>
		helper.IsPlayerCharacter && Live(helper) && helper.Controller is not null && helper.Account is { Id: > 0 } &&
		!helper.EffectsOfType<LinkdeadLogout>().Any() && CharacterState.Able.HasFlag(helper.State) &&
		ReferenceEquals(helper.Location, room) && helper.RoomLayer == casualty.RoomLayer &&
		Id(helper) != Id(casualty) && (!casualty.IsPlayerCharacter || helper.Account.Id != casualty.Account?.Id) &&
		helper.Identity?.FocusedInstance?.InstanceId == helper.InstanceId &&
		movement.CharacterMovers.Any(x => ReferenceEquals(x, helper)) &&
		(ReferenceEquals(drag.CharacterOwner, helper)
			? movement.Draggers.Any(x => ReferenceEquals(x, helper))
			: movement.Helpers.Any(x => ReferenceEquals(x, helper)) && drag.Helpers.Any(x => ReferenceEquals(x, helper))) &&
		!helper.ActiveJobs.Any(job => !job.IsJobComplete && job.Listing.Employer is IEmploymentHost employer &&
			employer.TaskBoard.ActiveTasks.Any(task => task.AssignedEmployee is { } employee &&
				Id(employee) == Id(helper) && task.Status is EmploymentTaskStatus.Assigned or EmploymentTaskStatus.InProgress));

	private static bool Carried(IMovement movement, IDragging drag, ICharacter casualty, IRoom room,
		ServiceInjury injury, ServiceRescue rules) =>
		!movement.Cancelled && ReferenceEquals(casualty.Location, room) && Live(casualty) &&
		casualty.State.HasFlag(CharacterState.Unconscious) && casualty.Body.Id == injury.BodyId &&
		movement.DragEffects.Contains(drag) && ReferenceEquals(drag.Target, casualty) &&
		movement.Targets.Any(x => ReferenceEquals(x, casualty)) &&
		movement.CharacterMovers.Any(x => ReferenceEquals(x, casualty)) &&
		casualty.Body.Wounds.OfType<IContinuousExposureWound>().Any(wound =>
			wound.ExposureKey == injury.ExposureKey && wound.RealTimeOfWound is { } time &&
			Math.Abs((time - injury.Wounded).TotalSeconds) < 1 &&
			wound.Severity >= rules.MinimumSeverity);

	public Action? PrepareRescue(IMovement movement)
	{
		if (movement is not { Cancelled: false, Phase: MovementPhase.OriginalRoom, Exit: { } exit }) return null;
		Action? report = null;
		var now = Now;
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || scale.Rules.Devotion?.Rescue is not { } rescue ||
			    Ground(scale, exit.Origin, now) is not { } origin || origin.Effective >= rescue.SafeMinimum ||
			    Ground(scale, exit.Destination, now) is not { } safe || safe.Effective < rescue.SafeMinimum) continue;

			var revision = scale.Row.Revision;
			foreach (var drag in movement.DragEffects)
			{
				if (drag.Target is not ICharacter casualty ||
				    !scale.People.TryGetValue(Id(casualty), out var person) ||
				    person.State.Service?.Injury is not { } injury || now < injury.Opened ||
				    now - injury.Opened >= TimeSpan.FromSeconds(rescue.IncidentSeconds) ||
				    !Carried(movement, drag, casualty, exit.Origin, injury, rescue)) continue;
				var helpers = drag.Helpers.Prepend(drag.CharacterOwner)
					.Where(h => scale.Applies(h) && Bearer(movement, drag, h, exit.Origin, casualty))
					.DistinctBy(Id).DistinctBy(h => h.Account.Id).ToArray();
				if (helpers.Length == 0) continue;

				report += () =>
				{
					if (!scale.Active || scale.Row.Revision != revision || movement.Phase != MovementPhase.NewRoom ||
					    Ground(scale, exit.Destination, Now) is not { } destination ||
					    destination.Effective < rescue.SafeMinimum ||
					    !Carried(movement, drag, casualty, exit.Destination, injury, rescue)) return;
					try
					{
						CompleteRescue(scale, rescue, casualty, injury, helpers
							.Where(h => Bearer(movement, drag, h, exit.Destination, casualty)).ToArray());
					}
					catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException or
					                          Microsoft.EntityFrameworkCore.DbUpdateException)
					{
						_world.SystemMessage($"Check rescue {injury.CaseId:N} ({ex.GetType().Name}).", true);
					}
				};
			}
		}
		return report;
	}

	private void CompleteRescue(Scale scale, ServiceRescue rescue, ICharacter casualty, ServiceInjury injury,
		ICharacter[] helpers)
	{
		var now = Now;
		var rules = scale.Rules.Devotion!;
		var key = $"rescue/{injury.CaseId:N}";
		if (helpers.Length == 0 || now - injury.Opened >= TimeSpan.FromSeconds(rescue.IncidentSeconds) ||
		    _store.Receipt(scale.Row.Id, key) is not null ||
		    _world.MagicResources.Get(rules.ResourceId) is not { IsServiceReserve: true } resource) return;

		var patient = Get(scale, Id(casualty), casualty);
		Settle(scale, patient, now);
		if (!Live(casualty)) return;
		var safe = patient.State.Copy();
		var record = safe.Service ??= new ServiceRecord();
		record.Injury = null;
		record.RescuedUntil = now.AddSeconds(rescue.RepeatSeconds);
		List<(Participant, InfluenceState)> changes = [(patient, safe)];
		List<ReserveChange> payments = [];
		List<InfluenceReceipt> receipts = [];
		foreach (var worker in helpers)
		{
			var helper = Get(scale, Id(worker), worker);
			Settle(scale, helper, now);
			if (!Live(worker) || worker.Location != casualty.Location) return;
			var next = helper.State.Copy();
			var service = next.Service ??= new ServiceRecord();
			var before = ReserveBalance(helper.Id, resource.Id);
			var after = service.Credit(rules, now, rescue.Units, before, resource.ResourceCap(worker));
			payments.Add(new ReserveChange(helper.Id, resource, before, after));
			changes.Add((helper, next));
			receipts.Add(Receipt(scale, $"{key}/{helper.Id}", "service", helper.Id,
				new InfluenceAudit(key, rescue.Completion, OtherId: patient.Id,
					Source: $"{rescue.Units} units, {before:R} to {after:R}"), helper.Id, worker.Location.Id));
		}

		var handover = Receipt(scale, key, "rescue", null,
			new InfluenceAudit($"Injured in room #{injury.RoomId}.", rescue.Completion, Source: injury.ExposureKey),
			patient.Id, casualty.Location.Id);
		Commit(scale, handover, changes, reserves: payments, additional: receipts);
		foreach (var helper in helpers) helper.OutputHandler.Send(rescue.Completion);
	}
}
