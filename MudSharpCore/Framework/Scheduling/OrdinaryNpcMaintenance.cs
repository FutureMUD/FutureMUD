#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.Magic;
using MudSharp.NPC.Templates;

namespace MudSharp.Framework.Scheduling;

internal static class OrdinaryNpcMaintenance
{
	internal const string GraceSetting = "DeadNpcMaintenanceGraceDays";
	private const int PageSize = 100;

	internal sealed record Candidate(long CharacterId, long BodyId, long TemplateId, int TemplateRevnum,
		string? CharacterEffects, string? BodyEffects, bool SpellOwned, bool HasSeveredParts, bool HasInfections,
		bool HasPossessions);

	// These are reasons to keep a graph, never blanket authority to release one.
	// BodiesSeveredParts.BodiesId and Infection.OwnerId are nonlocal relations in
	// the native archive check. Neither can be treated like a compactable BodyId.
	internal static Candidate[] ReadPage(FuturemudDatabaseContext db, long cursor, DateTime cutoff) =>
		(from actor in db.Characters.AsNoTracking()
		 join npc in db.Npcs on actor.Id equals npc.CharacterId
		 where actor.Id > cursor && !actor.IsArchived && actor.AccountId == null &&
		       !actor.IsAdminAvatar && actor.ChargenId == null &&
		       actor.BodyId > 0 && actor.Status == (int)CharacterStatus.Deceased &&
		       (actor.State & (int)CharacterState.Dead) != 0 && actor.DeathTime <= cutoff
		 // Order by the primary key before consulting spell ownership. A correlated
		 // anti-join here can make MySQL sort all remaining NPCs on every pass.
		 orderby actor.Id
		 select new Candidate(actor.Id, actor.BodyId!.Value, npc.TemplateId, npc.TemplateRevnum,
			 actor.EffectData, actor.Body.EffectData,
			 db.MagicSpellOwnedEntities.Any(y =>
				 y.Kind == (int)SpellOwnedEntityKind.AutonomousCharacter && y.EntityId == actor.Id ||
				 y.Kind == (int)SpellOwnedEntityKind.Body && y.EntityId == actor.BodyId),
			 actor.Body.BodiesSeveredParts.Any(), actor.Body.Infections.Any(),
			 actor.Body.BodiesGameItems.Any() || actor.Body.BodiesImplants.Any() ||
			 actor.Body.BodiesProsthetics.Any() || actor.Body.Wounds.Any(w => w.LodgedItemId != null)))
		.Take(PageSize + 1).ToArray();

	internal static MaintenanceResult Inspect(IFuturemud world, long cursor, bool apply,
		PhysicalReferenceDocuments? documents = null)
	{
		var now = RuntimeClock.UtcNow;
		var (days, cutoff, page, policies) = ServerMaintenanceJobs.Read(db =>
		{
			var configured = db.StaticConfigurations
				.Where(x => x.SettingName == GraceSetting).Select(x => x.Definition).SingleOrDefault();
			var grace = int.Parse(configured ?? DefaultStaticSettings.DefaultStaticConfigurations[GraceSetting],
				System.Globalization.CultureInfo.InvariantCulture);
			if (grace is < 0 or > 36500)
				throw new InvalidOperationException($"{GraceSetting} must be between zero and 36,500 real days.");
			var threshold = now.AddDays(-grace);
			var rows = ReadPage(db, cursor, threshold);
			var characterIds = rows.Take(PageSize).Select(x => x.CharacterId).ToArray();
			var templateIds = rows.Take(PageSize).Select(x => x.TemplateId).Distinct().ToArray();
			var dispositions = CharacterArchiveService.ReadDispositions(
				db.NpcTemplates.Where(x => templateIds.Contains(x.Id) &&
					(x.EditableItem.RevisionStatus == (int)RevisionStatus.Current ||
					 db.Npcs.Any(n => characterIds.Contains(n.CharacterId) && n.TemplateId == x.Id && n.TemplateRevnum == x.RevisionNumber))),
				characterIds.Length);
			return (grace, threshold, rows, dispositions);
		});

		var last = cursor;
		var inspected = 0;
		var effects = 0;
		var parts = 0;
		var infections = 0;
		var possessions = 0;
		var result = "No eligible NPC found.";
		var protectedCount = 0;
		var remains = page.Length > 0 ? RemainsMaintenance.LoadedRemainsOwners(world) : [];
		foreach (var npc in page.Take(PageSize))
		{
			inspected++;
			last = npc.CharacterId;
			var disposition = policies.GetValueOrDefault((npc.TemplateId, npc.TemplateRevnum));
			if (npc.SpellOwned || disposition.Effective == NpcCleanupPolicy.Keep || remains.Contains(last))
			{
				protectedCount++;
				continue;
			}

			if (!NpcArchiveReferencePolicy.IsEmptyEffects(npc.CharacterEffects) ||
			    !NpcArchiveReferencePolicy.IsEmptyEffects(npc.BodyEffects))
			{
				effects++;
				continue;
			}
			if (npc.HasSeveredParts) { parts++; continue; }
			if (npc.HasInfections) { infections++; continue; }
			if (npc.HasPossessions) { possessions++; continue; }

			if (apply) ServerMaintenanceJobs.FlushPhysicalClaims(world);
			result = CharacterArchiveService.ProcessOrdinaryNpc(world, last, npc.BodyId,
				npc.TemplateId, npc.TemplateRevnum, disposition, now, cutoff, apply, documents);
			break;
		}

		var next = inspected < page.Length ? last : 0;
		if (next == 0) documents?.Clear();
		return new MaintenanceResult($"Death grace {days} real {(days == 1 ? "day" : "days")}. " +
			$"Checked {inspected} ordinary {(inspected == 1 ? "NPC" : "NPCs")}. " +
			$"Kept {protectedCount} by spell ownership, policy or loaded remains, {effects} for effects, {parts} for severed parts, " +
			$"{infections} for infections and {possessions} for possessions. {result} " +
			(next == 0 ? "End of scan." : $"Continue after #{next}."), next);
	}
}
