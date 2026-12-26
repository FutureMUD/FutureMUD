#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Framework.Revision;
using MudSharp.Magic;
using MudSharp.NPC.Templates;

namespace MudSharp.Framework.Scheduling;

internal static class OrdinaryNpcMaintenance
{
	internal const string GraceSetting = "DeadNpcMaintenanceGraceDays";
	private const int PageSize = 100;

	internal static MaintenanceResult Inspect(IFuturemud world, long cursor, bool apply)
	{
		var now = RuntimeClock.UtcNow;
		var configured = ServerMaintenanceJobs.Read(db => db.StaticConfigurations
			.Where(x => x.SettingName == GraceSetting).Select(x => x.Definition).SingleOrDefault());
		var days = int.Parse(configured ?? DefaultStaticSettings.DefaultStaticConfigurations[GraceSetting],
			System.Globalization.CultureInfo.InvariantCulture);
		if (days is < 0 or > 36500)
			throw new InvalidOperationException($"{GraceSetting} must be between zero and 36,500 real days.");
		var cutoff = now.AddDays(-days);
		var page = ServerMaintenanceJobs.Read(db => db.Npcs.AsNoTracking()
			.Where(x => x.CharacterId > cursor && !x.Character.IsArchived && x.Character.AccountId == null &&
				!x.Character.IsAdminAvatar && x.Character.ChargenId == null &&
				x.Character.BodyId > 0 && x.Character.Status == (int)CharacterStatus.Deceased &&
				(x.Character.State & (int)CharacterState.Dead) != 0 && x.Character.DeathTime <= cutoff &&
				!db.MagicSpellOwnedEntities.Any(y =>
					y.Kind == (int)SpellOwnedEntityKind.AutonomousCharacter && y.EntityId == x.CharacterId ||
					y.Kind == (int)SpellOwnedEntityKind.Body && y.EntityId == x.Character.BodyId))
			.OrderBy(x => x.CharacterId)
			.Select(x => new { x.CharacterId, x.Character.BodyId, x.TemplateId, x.TemplateRevnum })
			.Take(PageSize + 1).ToArray());

		var last = cursor;
		var inspected = 0;
		var characterIds = page.Take(PageSize).Select(x => x.CharacterId).ToArray();
		var templateIds = page.Take(PageSize).Select(x => x.TemplateId).Distinct().ToArray();
		var policies = ServerMaintenanceJobs.Read(db => CharacterArchiveService.ReadDispositions(
			db.NpcTemplates.Where(x => templateIds.Contains(x.Id) &&
				(x.EditableItem.RevisionStatus == (int)RevisionStatus.Current ||
				 db.Npcs.Any(n => characterIds.Contains(n.CharacterId) && n.TemplateId == x.Id && n.TemplateRevnum == x.RevisionNumber))),
			characterIds.Length));
		var result = "No eligible NPC found.";
		var protectedCount = 0;
		var remains = page.Length > 0 ? RemainsMaintenance.LoadedRemainsOwners(world) : [];
		foreach (var npc in page.Take(PageSize))
		{
			inspected++;
			last = npc.CharacterId;
			var disposition = policies.GetValueOrDefault((npc.TemplateId, npc.TemplateRevnum));
			if (disposition.Effective == NpcCleanupPolicy.Keep || remains.Contains(last))
			{
				protectedCount++;
				continue;
			}

			if (apply) ServerMaintenanceJobs.FlushPhysicalClaims(world);
			result = CharacterArchiveService.ProcessOrdinaryNpc(world, last, npc.BodyId!.Value,
				npc.TemplateId, npc.TemplateRevnum, disposition, now, cutoff, apply);
			break;
		}

		var next = inspected < page.Length ? last : 0;
		return new MaintenanceResult($"Death grace {days} real {(days == 1 ? "day" : "days")}. " +
			$"Checked {inspected} ordinary {(inspected == 1 ? "NPC" : "NPCs")}. " +
			$"Kept {protectedCount} by policy or loaded remains. {result} " +
			(next == 0 ? "End of scan." : $"Continue after #{next}."), next);
	}
}
