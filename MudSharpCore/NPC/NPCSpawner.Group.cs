#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.NPC.AI.Groups;
using MudSharp.NPC.Templates;

namespace MudSharp.NPC;

public partial class NPCSpawner
{
	private GroupSpawnerSettings _group = new();
	private string? _lastRecruitError;
	private bool _requiresGroupReload;
	private readonly HashSet<NPC> _pendingRecruitForms = [];
	private IGroupAI? BoundGroup => Gameworld.GroupAIs.Get(_group.GroupId ?? 0);

	private INPCSpawner? OtherOwner(long id) => Gameworld.NPCSpawners.OfType<NPCSpawner>()
		.FirstOrDefault(x => x != this && x.SpawnStrategy == SpawnStrategy.Group && x._group.GroupId == id);

	private List<ICharacter> LivingRoster()
	{
		var group = BoundGroup;
		var members = group is GroupAI live ? live.PopulationMembers : group?.GroupMembers;
		return members?.Where(ch => ch is INPC && ch.Status == CharacterStatus.Active &&
			!ch.State.HasFlag(CharacterState.Dead)).ToList() ?? [];
	}

	private bool ConditionPasses(long? id, IReadOnlyList<ICharacter> members)
	{
		if (id is null) return true;
		var prog = Gameworld.FutureProgs.Get(id.Value);
		if (prog is null || !prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean) ||
			!prog.MatchesParameters([ProgVariableTypes.Number, ProgVariableTypes.Collection | ProgVariableTypes.Character])) return false;
		try
		{
			return prog.ExecuteWithStatus(out var result, (decimal)_group.GroupId!.Value, members) && result is true;
		}
		catch (Exception ex)
		{
			ReportRecruitError($"Condition {prog.FunctionName} failed: {ex.Message}");
			return false;
		}
	}

	private string? GroupBlock(IGroupAI? group, List<ICharacter> roster, bool checkInterval, DateTime now)
	{
		if (_requiresGroupReload) return "Recruitment is paused until restart to reconcile the persisted group arrival.";
		if (group is null) return "The bound live group is missing.";
		if (OtherOwner(group.Id) is { } other) return $"The group is also claimed by {other.Name}.";
		if (!IsActive) return "The active condition is false or unavailable.";
		if (_group.Survivor && roster.Count == 0) return "At least one living member is required.";
		if (!ConditionPasses(_group.Condition, roster)) return "The group condition is false or unavailable.";
		if (checkInterval && _group.LastArrival is { } last && now - last < _group.Interval)
			return "The minimum time between batches has not elapsed.";
		return null;
	}

	private IEnumerable<IRoom> ArrivalRooms() => SpawnLocations.Where(x => _group.Visible || !x.Characters.Any(ch => ch.IsPlayerCharacter));

	private string? RowBlock(GroupSpawnerRow row, IGroupAI group, List<ICharacter> roster)
	{
		var template = Gameworld.NpcTemplates.Get(row.TemplateId);
		if (template is null || template.Status != RevisionStatus.Current) return "missing approved NPC template";
		return GroupAI.TemplateAdmissionError(group, template.ArtificialIntelligences) ??
			(ConditionPasses(row.Condition, roster) ? null : "member condition false or unavailable");
	}

	internal string GroupReport(ICharacter actor, bool preview)
	{
		var group = BoundGroup;
		var roster = LivingRoster();
		var counts = roster.Cast<INPC>().GroupBy(x => x.Template.Id).ToDictionary(x => x.Key, x => x.Count());
		var sb = new StringBuilder();
		sb.AppendLine($"Live group: {group?.Name ?? "missing"} (#{_group.GroupId?.ToString("N0", actor) ?? "unbound"}), living members: {roster.Count.ToString("N0", actor)}");
		sb.AppendLine($"Batch: {_group.Batch.ToString("N0", actor)}, interval: {_group.Interval.Describe(actor)}, visible arrivals: {_group.Visible.ToColouredString()}, survivor required: {_group.Survivor.ToColouredString()}");
		sb.AppendLine($"Active prog: {IsActiveProg?.Name ?? "none"}; group condition: {ConditionName(_group.Condition)}; on spawn: {OnSpawnProg?.Name ?? "none"}");
		sb.AppendLine($"Arrival rooms: {SpawnLocations.Select(room => room.GetFriendlyReference(actor)).ListToString()}");
		var vacancies = 0;
		foreach (var row in _group.InTurnOrder())
		{
			var count = counts.GetValueOrDefault(row.TemplateId);
			var deficit = row.NeedsRefill(count);
			var reason = preview && group is not null && deficit ? RowBlock(row, group, roster) : null;
			if (deficit && reason is null) vacancies += Math.Min(_group.Batch - vacancies, row.Target - count);
			sb.AppendLine($"{Gameworld.NpcTemplates.Get(row.TemplateId)?.Name ?? "Missing template"} (#{row.TemplateId}): {count.ToString("N0", actor)}, minimum {row.Minimum.ToString("N0", actor)}, target {row.Target.ToString("N0", actor)}, {(deficit ? "refill" : "satisfied")}; when {ConditionName(row.Condition)}{(reason is null ? "" : $" ({reason})")}");
		}
		if (preview)
		{
			var block = GroupBlock(group, roster, true, RuntimeClock.UtcNow);
			if (block is null && !ArrivalRooms().Any()) block = "No eligible arrival room.";
			sb.AppendLine(block ?? $"Up to {vacancies.ToString("N0", actor)} arrivals on the next check.");
		}
		if (_lastRecruitError is not null) sb.AppendLine($"Last recruitment problem: {_lastRecruitError}");
		return sb.ToString();
	}

	private string ConditionName(long? id) => id is { } value ? Gameworld.FutureProgs.Get(value)?.Name ?? $"missing #{value}" : "none";

	private void ReportRecruitError(string error)
	{
		if (_lastRecruitError == error) return;
		_lastRecruitError = error;
		Gameworld.SystemMessage($"Group spawner {Name} (#{Id}): {error}", true);
	}

	private void CheckGroupSpawn()
	{
		try { RefillGroup(); }
		catch (Exception ex) { ReportRecruitError(ex.GetBaseException().Message); }
	}

	private void RefillGroup()
	{
		var group = BoundGroup;
		if (group is not GroupAI live) return;
		if (_requiresGroupReload) return;
		foreach (var recruit in _pendingRecruitForms.ToArray())
		{
			if (recruit.Status != CharacterStatus.Active || recruit.State.HasFlag(CharacterState.Dead))
				_pendingRecruitForms.Remove(recruit);
			else
				EnsureRecruitForms(recruit);
		}
		var now = RuntimeClock.UtcNow;
		for (var arrival = 0; arrival < _group.Batch; arrival++)
		{
			var roster = LivingRoster();
			var counts = roster.Cast<INPC>().GroupBy(x => x.Template.Id).ToDictionary(x => x.Key, x => x.Count());
			foreach (var row in _group.Rows)
			{
				var needed = row.NeedsRefill(counts.GetValueOrDefault(row.TemplateId));
				if (needed == row.Refilling) continue;
				row.Refilling = needed;
				Changed = true;
			}
			if (!_group.Rows.Any(row => row.Refilling) || GroupBlock(group, roster, arrival == 0, now) is not null) return;
			var room = ArrivalRooms().GetRandomElement();
			if (room is null) return;
			var next = _group.InTurnOrder().FirstOrDefault(row => row.Refilling && RowBlock(row, group, roster) is null);
			if (next is null) return;
			SpawnRecruit(live, next, room, now, counts.GetValueOrDefault(next.TemplateId));
		}
	}

	private void SpawnRecruit(GroupAI group, GroupSpawnerRow row, IRoom room, DateTime now, int count)
	{
		var template = Gameworld.NpcTemplates.Get(row.TemplateId)!;
		var spec = template.GetCharacterTemplate(room);
		var location = CharacterInstanceService.CreateDefaultSpawnLocation(room, RoomLayer.GroundLevel);
		NPC? committed = null;
		try
		{
			var npc = new NPC(Gameworld, spec, template, insertWithMembership: recruit =>
			{
				recruit.SetPreparedNativeNpcLocation(location);
				InsertGroupRecruit(recruit, group, row, now, count);
				committed = recruit;
			});
			EnsureRecruitForms(npc);
			FinishSpawn(npc, template, room);
			if (_pendingRecruitForms.Count == 0) _lastRecruitError = null;
		}
		catch when (committed is not null)
		{
			// Arbitrary load callbacks may already have run. Never replay them or the arrival.
			_requiresGroupReload = true;
			group.PreserveUnconfirmedRecruit(committed.Id);
			throw;
		}
	}

	private void EnsureRecruitForms(NPC recruit)
	{
		try
		{
			recruit.EnsureProvisionedFormsFromMerits();
			_pendingRecruitForms.Remove(recruit);
		}
		catch (Exception ex)
		{
			// An optional form has its own persistence path. The primary NPC is already durable.
			_pendingRecruitForms.Add(recruit);
			ReportRecruitError($"Could not provision optional forms for NPC #{recruit.Id}: {ex.GetBaseException().Message}");
		}
	}

	private void InsertGroupRecruit(NPC recruit, GroupAI group, GroupSpawnerRow row, DateTime now, int count)
	{
		// Stage progress separately. A failed write must leave the same slot available on retry.
		var progress = GroupSpawnerSettings.Load(_group.ToXml());
		progress.LastRow = row.TemplateId;
		progress.LastArrival = now;
		progress.Rows.Single(x => x.TemplateId == row.TemplateId).Refilling = count + 1 < row.Target;
		object? inserted = null;
		long candidateId = 0;
		var confirmingCommit = false;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var db = new FMDB();
			using var transaction = FMDB.Context.Database.BeginTransaction();
			inserted = recruit.DatabaseInsert();
			var model = (Models.Character)((Tuple<object, Models.Npc>)inserted).Item1;
			FMDB.Context.SaveChanges();
			candidateId = model.Id;
			var primary = model.CharacterInstances.Single(x => x.IsPrimary);
			FMDB.Context.GroupAis.Find(group.Id)!.Definition = group.DefinitionWithRecruit(model.Id, primary.Id);
			WriteConfiguration(progress.ToXml().ToString());
			FMDB.Context.SaveChanges();
			confirmingCommit = true;
			transaction.Commit();
		}
		catch
		{
			if (!confirmingCommit)
			{
				recruit.ReleaseUnpublishedNativeNpc();
				throw;
			}
			// A lost acknowledgement can follow a successful commit. The generated character ID
			// identifies this exact transaction; the other rows were written in that transaction too.
			bool committed;
			try
			{
				using var scope = FMDB.BeginIndependentScope();
				using var db = new FMDB();
				committed = FMDB.Context.Npcs.Any(x => x.CharacterId == candidateId);
			}
			catch
			{
				_requiresGroupReload = true;
				group.PreserveUnconfirmedRecruit(candidateId);
				recruit.ReleaseUnpublishedNativeNpc();
				throw;
			}
			if (!committed)
			{
				recruit.ReleaseUnpublishedNativeNpc();
				throw;
			}
		}
		_group = progress;
		try
		{
			recruit.BindPreparedNativeNpcIdentity(inserted!);
			group.RegisterNewRecruit(recruit);
			recruit.CommitPreparedNativeNpcIdentity();
		}
		catch
		{
			// Preserve the committed roster entry even if binding local runtime identity failed.
			group.PreserveUnconfirmedRecruit(candidateId);
			_requiresGroupReload = true;
			recruit.ReleaseUnpublishedNativeNpc();
			throw;
		}
	}
}
