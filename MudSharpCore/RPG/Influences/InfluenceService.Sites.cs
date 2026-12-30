#nullable enable
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.Work.Projects;
using System;
using System.Collections.Generic;
using System.Linq;
using Room = MudSharp.Construction.Room;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	private static SiteRecord Site(Scale scale, long roomId) =>
		scale.Sites.GetValueOrDefault(roomId) ?? new SiteRecord(0, new InfluenceSite());

	private static bool Permanent(IRoom? site) =>
		site is { Id: > 0, Temporary: false } and not Room { HostedVehicleId: not null };

	public bool RequiresAgricultureCheck(long? operationType = null) =>
		_scales.Values.Any(x => x.Rules.Work.Values.Any(r => r.Kind == InfluenceWorkKind.Agriculture &&
			r.Maintained && (!operationType.HasValue || r.DefinitionId == operationType.Value)));

	public InfluenceCheck CheckWork(InfluenceWork work)
	{
		var bind = false;
		foreach (var scale in _scales.Values)
		{
			foreach (var rule in scale.Rules.Work.Values)
			{
				if (rule.Kind != work.Kind || rule.DefinitionId != work.DefinitionId || !work.Starting && !rule.Maintained) continue;
				if (!scale.Active) return InfluenceCheck.Refuse($"{scale.Row.Name} is unavailable. This work is on hold.");
				if (work.Site is null || Ground(scale, work.Site, Now) is not { } site ||
					!rule.Ground.Contains(rule.Effective ? site.Effective : site.Durable)) return InfluenceCheck.Refuse(rule.Refusal);
				if (rule.Role is not null && (work.Actor is null || !CheckRole(work.Actor, scale.Row.Name, rule.Role).Allowed))
					return InfluenceCheck.Refuse(rule.Refusal);

				if (work.Kind == InfluenceWorkKind.Craft && rule.Maintained)
				{
					if (!work.Interruptible)
						return InfluenceCheck.Refuse("Maintained conditions require an interruptible recipe.");
					if (!work.Starting && work.BoundRoomId.HasValue && work.BoundRoomId != work.Site.Id)
						return InfluenceCheck.Refuse("Resume this work at the site where it began.");
					bind = true;
				}
			}

			if (work.Kind == InfluenceWorkKind.Craft &&
			    scale.Rules.Devotion?.Deliveries.TryGetValue(work.DefinitionId, out var order) == true)
			{
				var permission = CheckDelivery(scale, order, work);
				if (!permission.Allowed) return permission;
			}

			if (work.Kind != InfluenceWorkKind.LocalProject) continue;
			if (scale.Rules.Devotion?.Shifts.TryGetValue(work.DefinitionId, out var shift) == true)
			{
				var permission = CheckShift(scale, shift, work);
				if (!permission.Allowed) return permission;
				bind = true;
				continue;
			}
			if (scale.Rules.Service.Values.Any(x => x.ProjectId == work.DefinitionId))
			{
				if (!scale.Active) return InfluenceCheck.Refuse("Service has been suspended. This project is on hold.");
				bind = true;
				continue;
			}
			if (!scale.Rules.Settlements.Values.Any(x => x.ProjectId == work.DefinitionId)) continue;
			if (!scale.Active || !Permanent(work.Site)) return InfluenceCheck.Refuse("This site is unavailable for settlement.");
			var room = work.Site!;
			var claim = Site(scale, room.Id).Data.Claim;
			if (!work.Starting && work.ActiveProjectId is { } id && claim?.Project != id &&
				_store.Receipt(scale.Row.Id, $"finish/{id}")?.RoomId == room.Id) continue;
			if (Ground(scale, room, Now) is not { Locked: false } current)
				return InfluenceCheck.Refuse("The ground here is locked or unbound.");
			if (work.Starting)
			{
				if (claim is not null) return InfluenceCheck.Refuse("This ground is already claimed by unfinished work or a pending dedication.");
				if (!scale.Rules.Settlements.Values.Any(x => x.ProjectId == work.DefinitionId && x.From.Contains(current.Durable)))
					return InfluenceCheck.Refuse("The ground is not at the required stage for this project.");
				bind = true;
				continue;
			}

			if (claim is null || claim.Project != work.ActiveProjectId || claim.From != current.Durable ||
				!scale.Rules.Settlements.TryGetValue(claim.Step, out var step) || step.ProjectId != work.DefinitionId)
				return InfluenceCheck.Refuse("The site has changed or this project does not hold its claim.");
		}

		return new InfluenceCheck(true, BindSite: bind);
	}

	private Scale? Commission(IActiveProject project) => _scales.Values.FirstOrDefault(x =>
		x.Rules.Settlements.Values.Any(s => s.ProjectId == project.ProjectDefinition.Id));

	public InfluenceCheck ClaimProject(IActiveProject project)
	{
		var scale = Commission(project);
		if (scale is null) return InfluenceCheck.Pass;
		if (project.Id <= 0 || !Permanent(project.Location)) return InfluenceCheck.Refuse("A saved local project is required.");
		var key = $"claim/{project.Id}";
		var site = project.Location;
		var current = Site(scale, site.Id);
		if (current.Data.Claim?.Project == project.Id) return InfluenceCheck.Pass;
		if (_store.Receipt(scale.Row.Id, key) is not null)
			return InfluenceCheck.Refuse("This project already used its claim.");
		var check = CheckWork(new InfluenceWork(InfluenceWorkKind.LocalProject, project.ProjectDefinition.Id, site,
			project.CharacterOwner, Starting: true));
		if (!check.Allowed) return check;
		var ground = Ground(scale, site, Now)!.Value;
		var step = scale.Rules.Settlements.Single(x => x.Value.ProjectId == project.ProjectDefinition.Id &&
			x.Value.From.Contains(ground.Durable));
		var data = current.Data with { Claim = new SiteClaim(project.Id, step.Key, ground.Durable) };
		SaveSites(scale, [(site, current, data)], key, "claim", Id(project.CharacterOwner), $"Claimed by project #{project.Id}.");
		return InfluenceCheck.Pass;
	}

	public InfluenceCheck FinishProject(IActiveProject project)
	{
		if (FinishDevotionProject(project) is { } result) return result;
		var scale = Commission(project);
		if (scale is null) return FinishService(project);
		var site = project.Location;
		if (site is null || project.Id <= 0) return InfluenceCheck.Refuse("This project has no saved site.");
		var key = $"finish/{project.Id}";
		if (_store.Receipt(scale.Row.Id, key)?.RoomId == site.Id) return InfluenceCheck.Pass;
		var check = CheckWork(new InfluenceWork(InfluenceWorkKind.LocalProject, project.ProjectDefinition.Id, site,
			ActiveProjectId: project.Id));
		if (!check.Allowed) return check;
		var current = Site(scale, site.Id);
		if (current.Data.Claim is not { } claim || claim.Project != project.Id)
			return InfluenceCheck.Refuse("The project is missing its site claim.");
		var data = current.Data with { Claim = claim with { Ready = true } };
		SaveSites(scale, [(site, current, data)], key, "finish", Id(project.CharacterOwner),
			$"Project #{project.Id} is ready for its on-site offering.");
		return InfluenceCheck.Pass;
	}

	public InfluenceCheck CancelProject(IActiveProject project)
	{
		if (project.Location is not { } room || Commission(project) is not { } scale) return InfluenceCheck.Pass;
		if (scale.NeedsRepair) return InfluenceCheck.Refuse("The claim needs staff review before cancellation.");
		var current = Site(scale, room.Id);
		if (current.Data.Claim is not { } claim || claim.Project != project.Id) return InfluenceCheck.Pass;
		if (claim.Ready) return InfluenceCheck.Refuse("This project has already completed its work.");
		SaveSites(scale, [(room, current, current.Data with { Claim = null })], $"cancel/{project.Id}", "cancel",
			Id(project.CharacterOwner), $"Cancelled project #{project.Id}.");
		return InfluenceCheck.Pass;
	}

	private void SaveSites(Scale scale, IReadOnlyList<(IRoom Room, SiteRecord Old, InfluenceSite Data)> edits,
		string operation, string kind, long actorId, string reason, InfluenceDose? dose = null,
		(Participant Person, string Key, int Seconds)? cooldown = null)
	{
		var now = Now;
		var people = edits.SelectMany(x => _bySite.TryGetValue(x.Room.Id, out var ids)
			? (IEnumerable<long>)ids : []).Distinct().ToArray();
		foreach (var id in people) Settle(id, now);
		var rows = new List<RoomInfluence>(edits.Count);
		var receipts = new List<InfluenceReceipt>(edits.Count);
		foreach (var (room, old, data) in edits)
		{
			if (old.Revision != Site(scale, room.Id).Revision)
				throw new InvalidOperationException("The site changed during this operation.");
			ValidateSite(scale.Rules, data);
			rows.Add(new RoomInfluence
			{
				RoomId = room.Id, ScaleId = scale.Row.Id, Revision = old.Revision + 1, State = InfluenceJson.Write(data)
			});
			var key = edits.Count == 1 ? operation : $"{operation}/{room.Id}";
			receipts.Add(Receipt(scale, key, kind, actorId, new InfluenceAudit(reason, reason, OldSite: old.Data, NewSite: data),
				room: room.Id));
		}

		InfluenceState? candidate = null;
		if (cooldown is { Seconds: > 0 } cost)
		{
			candidate = cost.Person.State.Copy();
			if (!candidate.Ready(cost.Key)) throw new InvalidOperationException("The rite is still on cooldown.");
			candidate.Spend(cost.Key, cost.Seconds);
		}
		_store.Commit(candidate is null ? [] : [Row(scale, cooldown!.Value.Person, candidate)], rows, receipts,
			dose is null ? null : dose.Write);
		if (candidate is not null && cooldown is { Person: var person })
		{
			person.State = candidate;
			person.Changes++;
			Saved(scale, person);
		}
		foreach (var (room, old, data) in edits) scale.Sites[room.Id] = new SiteRecord(old.Revision + 1, data);
		dose?.Publish();
		foreach (var id in people) Rebind(id, now);
		dose?.Notify();
	}

	internal InfluenceResult Bind(Scale scale, IReadOnlyList<(IRoom Room, long Revision)> rooms, InfluenceSite data,
		long actorId, string reason, bool unlock = false)
	{
		if (scale.NeedsRepair) return InfluenceResult.No("Recover stored data and reload the scale first.");
		if (rooms.Count == 0 || rooms.Select(x => x.Room.Id).Distinct().Count() != rooms.Count ||
			string.IsNullOrWhiteSpace(reason)) return InfluenceResult.No("Choose distinct rooms and supply a reason.");
		ValidateSite(scale.Rules, data);
		var edits = new List<(IRoom, SiteRecord, InfluenceSite)>();
		foreach (var (room, revision) in rooms)
		{
			var old = Site(scale, room.Id);
			if (room.Id <= 0 || room.Temporary || old.Revision != revision || old.Data.Claim is not null)
				return InfluenceResult.No($"Room #{room.Id} is temporary, changed or claimed. No sites were updated.");
			var locked = old.Data.Locked || Ground(scale, room, Now, includeInactive: true)?.Locked == true;
			if (locked != unlock)
				return InfluenceResult.No($"Review the lock on room #{room.Id} separately. No sites were updated.");
			edits.Add((room, old, data));
		}

		SaveSites(scale, edits, $"bind/{Guid.NewGuid():N}", unlock ? "unlock" : "bind", actorId, reason);
		return InfluenceResult.Yes($"Updated {edits.Count} site(s).");
	}
}
