#nullable enable

using System.Globalization;
using System.Xml;
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Magic;
using MudSharp.Magic.Casting;
using MudSharp.Magic.Vancian;
using MudSharp.NPC;
using MudSharp.NPC.Templates;
using Db = MudSharp.Models;

namespace MudSharp.Character;

public sealed partial class CharacterArchiveService
{
	private sealed record OrdinaryRequest(IFuturemud World, long CharacterId, long BodyId, long TemplateId, int Revision,
		NpcDisposition Disposition, DateTime Cutoff, bool Apply, PhysicalReferenceDocuments? Documents)
	{
		public NpcCleanupPolicy Policy => Disposition.Effective;
	}

	// An NPC keeps at least the protection it was created with. Publishing a safer
	// setting protects older populations without mutating their saved revisions.
	internal readonly record struct NpcDisposition(NpcCleanupPolicy Original, NpcCleanupPolicy Effective, int? PublishedRevision)
	{
		public string Explanation => Original == Effective ? "" :
			$" Current r{PublishedRevision} protects this NPC from deletion.";
	}

	internal static Dictionary<(long Id, int Revision), NpcDisposition> ReadDispositions(
		IQueryable<Db.NpcTemplate> revisions, int count)
	{
		if (count == 0) return [];
		var rows = revisions.AsNoTracking()
			.Select(x => new { x.Id, x.RevisionNumber, x.Type, x.Definition, x.EditableItem.RevisionStatus })
			.Take(count * 2 + 1).ToArray();
		// Each candidate needs at most its creation revision and one current revision.
		// Never choose a more permissive policy from an incomplete result.
		if (rows.Length > count * 2) return [];
		var result = new Dictionary<(long Id, int Revision), NpcDisposition>();
		foreach (var group in rows.GroupBy(x => x.Id))
		{
			var current = group.Where(x => x.RevisionStatus == (int)RevisionStatus.Current).ToArray();
			if (current.Length > 1) continue;
			var published = current.SingleOrDefault();
			var protection = published is null ? NpcCleanupPolicy.Delete : OrdinaryPolicy(published.Type, published.Definition);
			foreach (var row in group)
			{
				var original = (RevisionStatus)row.RevisionStatus is RevisionStatus.Current or RevisionStatus.Revised or RevisionStatus.Obsolete
					? OrdinaryPolicy(row.Type, row.Definition)
					: NpcCleanupPolicy.Keep;
				var effective = (original, protection) switch
				{
					(NpcCleanupPolicy.Keep, _) or (_, NpcCleanupPolicy.Keep) => NpcCleanupPolicy.Keep,
					(NpcCleanupPolicy.Archive, _) or (_, NpcCleanupPolicy.Archive) => NpcCleanupPolicy.Archive,
					(NpcCleanupPolicy.Delete, NpcCleanupPolicy.Delete) => NpcCleanupPolicy.Delete,
					_ => NpcCleanupPolicy.Keep
				};
				result[(row.Id, row.RevisionNumber)] = new NpcDisposition(original, effective, published?.RevisionNumber);
			}
		}
		return result;
	}

	internal static NpcCleanupPolicy OrdinaryPolicy(string? type, string? definition)
	{
		if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(definition)) return NpcCleanupPolicy.Keep;
		try
		{
			return NPCTemplateBase.ReadCleanupPolicy(type, XElement.Parse(definition));
		}
		catch (XmlException)
		{
			return NpcCleanupPolicy.Keep;
		}
	}

	// An offline, accountless identity needs no controller, AI or login just to inspect
	// its saved graph. A resident NPC must also pass the native runtime guards.
	internal static string ProcessOrdinaryNpc(IFuturemud world, long characterId, long bodyId, long templateId, int revision,
		NpcDisposition disposition, DateTime now, DateTime cutoff, bool apply, PhysicalReferenceDocuments? documents = null)
	{
		var actor = world.Actors.Get(characterId) ?? world.CachedActors.Get(characterId) ??
		            world.Characters.Get(characterId) ?? world.NPCs.FirstOrDefault(x => x.Id == characterId);
		var ordinary = new OrdinaryRequest(world, characterId, bodyId, templateId, revision, disposition, cutoff, apply, documents);
		var result = ArchiveNpc(null, 0, actor, now, ordinary);
		return result.Success ? result.Diagnostic : $"Held NPC #{characterId}. {result.Diagnostic}";
	}

	private static string? OrdinaryHold(FuturemudDatabaseContext db, OrdinaryRequest request, Db.Character identity,
		ICharacter? character)
	{
		var world = request.World;
		var id = request.CharacterId;
		var bodyId = request.BodyId;
		if (request.Policy is not (NpcCleanupPolicy.Archive or NpcCleanupPolicy.Delete) ||
		    identity.Status != (int)CharacterStatus.Deceased || identity.DeathTime is null ||
		    identity.DeathTime > request.Cutoff || identity.ChargenId is not null || identity.CurrentProjectId is not null ||
		    identity.CurrentProjectLabourId is not null || identity.PositionTargetId is not null)
			return "Missing or protected identity, current project or death too recent.";
		var rows = db.Npcs.Where(x => x.CharacterId == id)
			.Select(x => new { x.TemplateId, x.TemplateRevnum, x.BodyguardCharacterId }).Take(2).ToArray();
		if (rows.Length != 1 || rows[0].TemplateId != request.TemplateId || rows[0].TemplateRevnum != request.Revision ||
		    rows[0].BodyguardCharacterId is not null)
			return "The exact NPC registration or bodyguard assignment changed.";
		var actual = ReadDispositions(db.NpcTemplates.Where(x => x.Id == request.TemplateId &&
			(x.RevisionNumber == request.Revision || x.EditableItem.RevisionStatus == (int)RevisionStatus.Current)), 1);
		if (actual.GetValueOrDefault((request.TemplateId, request.Revision)) != request.Disposition)
			return "The creation revision or published protection changed.";

		if (character is not null && (character is not INPC npc || npc.Status != CharacterStatus.Deceased ||
			    npc.Template?.Id != request.TemplateId || npc.Template.RevisionNumber != request.Revision ||
			    npc.Template.CleanupPolicy != request.Disposition.Original || npc.BodyguardingCharacterID is not null ||
			    npc.Corpse is not null || npc.Changed || npc.Body.Changed || npc.Body.Wounds.Any(x => x.Changed)) ||
		    world.Bodies.Any(x => x.Id == bodyId && !ReferenceEquals(x, character?.Body)) ||
		    world.Connections.Any(x => x.ControlPuppet?.Actor?.Id == id) ||
		    world.GroupAIs.Any(x => x.GroupMembers.Any(y => y.Id == id) || x.GroupRoles.Keys.Any(y => y.Id == id)) ||
		    world.NPCs.OfType<INPC>().Any(x => x.BodyguardingCharacterID == id) ||
		    world.CachedBodyguards.Any(x => x.Key == id && x.Value.Count > 0 || x.Value.Any(y => y.Id == id)))
			return "Loaded NPC, remains, unsaved state or runtime dependants require review.";

		if (world.Items.Any(x => !x.Deleted &&
		        (x.OwnershipReference is { } owner &&
		           (owner.FrameworkItemType == "Character" && owner.Id == id || owner.FrameworkItemType == "Body" && owner.Id == bodyId) ||
		         x.PositionTarget is ICharacter target && target.Id == id || x.PositionTarget is MudSharp.Body.IBody body && body.Id == bodyId)))
			return "Loaded item ownership or positioning retains the NPC.";

		if (db.MagicSpellOwnedEntities.Any(x => x.Kind == (int)SpellOwnedEntityKind.AutonomousCharacter && x.EntityId == id ||
		        x.Kind == (int)SpellOwnedEntityKind.Body && x.EntityId == bodyId) ||
		    db.MagicSpellLifecycles.Any(x => x.CreatorId == id && x.State != (int)SpellLifecycleState.Completed) ||
		    db.CharacterInstances.Where(x => x.CharacterId == id).Any(x => x.AnchorInstanceId != null ||
		        x.CreatedBySourceId != null || x.PositionTargetId != null || x.CurrentProjectId != null || x.CurrentProjectLabourId != null) ||
		    db.CharacterInstances.Where(x => x.CharacterId == id).Select(x => x.EffectData).Take(2).ToArray()
			    .Any(x => !NpcArchiveReferencePolicy.IsEmptyEffects(x)))
			return "A spell, physical instance or its effects still claim this identity.";

		if (db.MagicCastingOperations.Any(x => (x.CharacterId == id || x.ActorId == id || x.BodyId == bodyId) &&
		        !MagicCastingStateStore.TerminalStages.Contains(x.Stage)) ||
		    db.MagicGatheringOperations.Any(x => (x.OwnerId == id || x.ActorId == id || x.BodyId == bodyId) && x.Status != "Completed") ||
		    db.EnvironmentalMagicOperations.Any(x => x.ActorId == id && x.Status != "Completed") ||
		    VancianStateStore.Unresolved(db).Any(x => x.CharacterId == id))
			return "Unfinished magic operations require the original body or identity.";
		if (Economy.Wages.WageService.BlocksRetirement(world, id))
			return "This NPC has a household pay mandate, balance or outstanding claim.";
		if (db.VirtualCashBalances.Any(x => x.OwnerId == id && x.OwnerType == "Character" && x.Balance != 0))
			return "A nonzero virtual cash balance still belongs to this NPC.";

		if (db.EmploymentContracts.Any(x => x.EmployeeId == id) || db.EmploymentApplications.Any(x => x.CandidateId == id) ||
		    db.RestaurantTableParticipants.Any(x => x.CharacterId == id) || db.HotelLostProperties.Any(x => x.OwnerId == id) ||
		    db.EstateClaims.Any(x => x.ClaimantType == "Character" && x.ClaimantId == id ||
		        x.TargetType == "Character" && x.TargetId == id) ||
		    db.EstatePayouts.Any(x => x.RecipientType == "Character" && x.RecipientId == id && x.CollectedDate == null) ||
		    db.Characters.Any(x => x.EstateHeirId == id && x.EstateHeirType == "Character") ||
		    db.CharacterRoomPresences.Any(x => x.CharacterId == id && x.ExitedUtc == null))
			return "A live work, estate, property or service relationship needs the NPC.";
		try
		{
			if (db.VariableValues.Where(x => x.ReferenceId == id).Select(x => x.ReferenceTypeDefinition)
			    .Distinct().ToArray().Any(PhysicalReferenceCodecs.IsCharacterVariableType))
				return "The NPC still owns script variables.";
		}
		catch (FormatException)
		{
			return "A malformed script variable owner cannot be classified.";
		}
		return null;
	}

	// Preserve the principal even where database deletion would cascade or set a foreign key to null.
	private static bool IsIdentityHistory(string type, string property, bool ordinary) =>
		type is nameof(Db.Crime) or nameof(Db.CharacterLog) ||
		ordinary && type is (nameof(Db.Track) or nameof(Db.ClanPayrollHistory)
			or nameof(Db.BankManagerAuditLog) or nameof(Db.ClanBudgetTransaction) or nameof(Db.GPTMessage)
			or nameof(Db.StableStayLedgerEntry) or nameof(Db.ArenaElimination) or nameof(Db.AccountNote)
			or nameof(Db.CharacterQuestionnaireHistory)) ||
		type == nameof(Db.Wound) && property == nameof(Db.Wound.ActorOriginId) ||
		type == nameof(Db.Writing) && property is nameof(Db.Writing.AuthorId) or nameof(Db.Writing.TrueAuthorId) ||
		type == nameof(Db.Drawing) && property == nameof(Db.Drawing.AuthorId) ||
		type == nameof(Db.CharacterCombatSetting) && property == nameof(Db.CharacterCombatSetting.CharacterOwnerId);

	// Neither the legacy space-separated witness list nor the newer witness memories
	// have foreign keys. A numeric match in a virtual source, room or time is not a witness.
	internal static bool HasWitnessHistory(FuturemudDatabaseContext db, long id)
	{
		var token = id.ToString(CultureInfo.InvariantCulture);
		var rows = db.Crimes.AsNoTracking()
			.Where(x => x.WitnessIds.Contains(token) || x.WitnessMemory != null && x.WitnessMemory.Contains(token))
			.Select(x => new { x.WitnessIds, x.WitnessMemory }).Take(RowLimit + 1);
		var count = 0;
		foreach (var row in rows)
		{
			if (++count > RowLimit || row.WitnessIds?.Length > 1048576 || row.WitnessMemory?.Length > 1048576)
				return true;
			if (row.WitnessIds?.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(token) == true) return true;
			if (string.IsNullOrWhiteSpace(row.WitnessMemory)) continue;
			try
			{
				if (XElement.Parse(row.WitnessMemory).Elements("Witness")
				    .Any(x => (string?)x.Attribute("kind") != "Virtual" && (long?)x.Attribute("source") == id))
					return true;
			}
			catch (Exception error) when (error is XmlException or FormatException or OverflowException)
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasIdentityHistory(FuturemudDatabaseContext db, IFuturemud world, long id, long bodyId) =>
		// The heartbeat runs before the regular log flush. A zero-day policy must
		// still preserve commands already queued for the current loop.
		world.LogManager?.HasPendingCommand(id) == true ||
		world.Tracks.Any(x => x.CharacterId == id) ||
		db.Dubs.Any(x => x.TargetId == id && x.TargetType == "Character") ||
		db.Crimes.Any(x => x.ThirdPartyId == id && x.ThirdPartyIItemType == "Character") ||
		HasWitnessHistory(db, id) ||
		db.BoardPosts.Any(x => x.AuthorId == id && x.AuthorIsCharacter) ||
		db.CharacterRoomPresences.Any(x => x.CharacterId == id) ||
		db.NpcAgentRequestReservations.Any(x => x.NpcCharacterId == id) ||
		db.NpcAgentMemories.Any(x => x.SubjectType == "Character" && x.SubjectId == id) ||
		db.EstateAssets.Any(x => x.FrameworkItemType == "Character" && x.FrameworkItemId == id) ||
		db.JobListings.Any(x => x.PosterType == "Character" && x.PosterId == id) ||
		db.EmploymentActiveTasks.Any(x => x.AssignedEmployeeId == id) ||
		db.InfluenceReceipts.Any(x => x.CharacterId == id || x.ActorId == id) ||
		db.MagicSpellLifecycles.Any(x => x.CreatorId == id) ||
		db.MagicCastingOperations.Any(x => x.CharacterId == id || x.ActorId == id || x.BodyId == bodyId) ||
		db.MagicGatheringOperations.Any(x => x.OwnerId == id || x.ActorId == id || x.BodyId == bodyId) ||
		db.EnvironmentalMagicOperations.Any(x => x.ActorId == id) ||
		db.VancianMagicOperations.Any(x => x.CharacterId == id) ||
		db.RestaurantOrders.Any(x => x.RecipientCharacterId == id || x.OrdererCharacterId == id ||
			x.PreparedByEmployeeId == id || x.ServedByEmployeeId == id) ||
		db.RestaurantPayments.Any(x => x.PayerCharacterId == id) ||
		db.LendingPostings.Any(x => x.ActorId == id) ||
		db.EmploymentRegisterEntries.Any(x => x.ActorId == id) ||
		db.EmploymentLedgerEntries.Any(x => x.ActorId == id) ||
		db.EstatePayouts.Any(x => x.RecipientType == "Character" && x.RecipientId == id) ||
		db.ShopTransactionRecords.Any(x => x.ThirdPartyId == id) ||
		db.VirtualCashBalances.Any(x => x.OwnerId == id && x.OwnerType == "Character") ||
		db.VirtualCashLedgerEntries.Any(x => x.ActorId == id || x.OwnerId == id && x.OwnerType == "Character" ||
			x.CounterpartyId == id && x.CounterpartyType == "Character" || x.ReferenceId == id && x.ReferenceType == "Character") ||
		db.Set<Db.EconomicStatementRetentionSummary>().Any(x => x.OwnerId == id && x.OwnerType == "Character") ||
		db.EconomicActivityDailyAggregates.Any(x => x.AttributionId == id && x.AttributionType == "Character") ||
		db.EconomicActivityRecords.Any(x => x.SourceId == id && x.SourceType == "Character" ||
			x.DestinationId == id && x.DestinationType == "Character" || x.ReferenceId == id && x.ReferenceType == "Character");
}
