#nullable enable

using System.Data;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character.Name;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Magic;
using MudSharp.NPC.Templates;
using MudSharp.Magic.Lifecycle;
using Db = MudSharp.Models;

namespace MudSharp.Character;

/// <summary>Conservative, transactional compaction after explicit ownership or template authorization.</summary>
public sealed partial class CharacterArchiveService : ICharacterArchiveService
{
	private const int RowLimit = 100000;
	private static readonly MethodInfo SetMethod = typeof(DbContext).GetMethods()
		.Single(x => x.Name == nameof(DbContext.Set) && x.IsGenericMethod && x.GetParameters().Length == 0);
	private static readonly HashSet<string> CharacterStateRows = new(StringComparer.Ordinal)
	{
		"CharacterBody", "CharacterBodySource", "CharacterTrait", "CharacterKnowledge", "CharacterAccent",
		"CharactersChargenRoles", "CharactersLanguages", "CharactersMagicResources", "CharactersScripts",
		"CharactersSignedLanguage", "CharacterSignedLanguageVariety", "PerceiverMerit", "HooksPerceivable",
		"Dub", "DreamsAlreadyDreamt", "DreamsCharacters", "CharacterBodyRetirement"
	};
	private static readonly HashSet<string> BodyStateRows = new(StringComparer.Ordinal)
	{
		"BodyDrugDose", "BodyDrugExposure", "BodiesSeveredParts", "Characteristic", "Trait",
		"HooksPerceivable", "PerceiverMerit", "CharacterBody", "CharacterBodySource", "CharacterBodyRetirement",
		"Wound"
	};

	public ArchivedCharacterIdentity? Find(long characterId)
	{
		if (characterId <= 0) return null;
		using var isolated = FMDB.BeginIndependentScope();
		using var db = new FMDB();
		var row = (from archive in FMDB.Context.CharacterArchives.AsNoTracking()
			join identity in FMDB.Context.Characters.AsNoTracking() on archive.CharacterId equals identity.Id
			where archive.CharacterId == characterId
			select new { Archive = archive, identity.NameInfo }).SingleOrDefault();
		return row is null ? null : Read(row.Archive) with { NameInfo = row.NameInfo };
	}

	public bool TryArchiveNpc(Guid lifecycleId, long expectedVersion, ICharacter character, DateTime nowUtc,
		out string diagnostic)
	{
		if (character is null || Economy.Wages.WageService.BlocksRetirement(character))
		{
			diagnostic = "Reconcile the household pay mandate, balance and outstanding claims before retirement.";
			return false;
		}
		var result = ArchiveNpc(lifecycleId, expectedVersion, character, nowUtc);
		diagnostic = result.Diagnostic;
		return result.Success;
	}

	private static (bool Success, string Diagnostic) ArchiveNpc(Guid? lifecycleId, long expectedVersion,
		ICharacter? character, DateTime nowUtc, OrdinaryRequest? ordinary = null)
	{
		var diagnostic = string.Empty;
		var runtime = character as MudSharp.NPC.NPC;
		var characterId = ordinary?.CharacterId ?? character?.Id ?? 0;
		var bodyId = ordinary?.BodyId ?? character?.Body?.Id ?? 0;
		var apply = ordinary?.Apply ?? true;
		if (apply && FMDB.WritesAreSuppressed || nowUtc.Kind != DateTimeKind.Utc || characterId <= 0 || bodyId <= 0 ||
		    (ordinary is null) != lifecycleId.HasValue || character is null && ordinary is null ||
		    character is not null && (runtime is null || character.IsPlayerCharacter ||
		        character.Id != characterId || character.Body?.Id != bodyId))
			return (false, "Compaction requires a confirmed NPC identity, exact persisted body and valid authority.");
		var world = ordinary?.World ?? character!.Gameworld;
		using (var isolated = FMDB.BeginIndependentScope(requireWrites: apply))
		using (var db = new FMDB())
		using (var transaction = FMDB.Context.Database.BeginTransaction(IsolationLevel.Serializable))
		{
			var context = FMDB.Context;
			Db.MagicSpellLifecycle? row = null;
			SpellOwnedLifecycle? lifecycle = null;
			IReadOnlyList<SpellOwnedEntity> claims = [];
			if (lifecycleId.HasValue)
			{
				row = context.MagicSpellLifecycles.Include(x => x.Entities).SingleOrDefault(x => x.Id == lifecycleId);
				if (row is null || row.Version != expectedVersion)
				{
					diagnostic = "The lifecycle is missing or changed; reload before compaction.";
					return (false, diagnostic);
				}
				lifecycle = SpellOwnedLifecycleStore.Read(row);
				SpellLifecycleTransitions.ValidateUtc(nowUtc, lifecycle);
				claims = lifecycle.Entities;
				if (!lifecycle.MayRemoveOwnedEntities ||
				    claims.Count(x => x.Kind == SpellOwnedEntityKind.AutonomousCharacter) != 1 ||
				    claims.Count(x => x.Kind == SpellOwnedEntityKind.AutonomousCharacter && x.Id == characterId) != 1 ||
				    claims.Count(x => x.Kind == SpellOwnedEntityKind.Body && x.Id == bodyId) != 1 ||
				    claims.Any(x => x.Kind is SpellOwnedEntityKind.CharacterInstance or SpellOwnedEntityKind.Room or SpellOwnedEntityKind.Exit ||
					    x.Kind == SpellOwnedEntityKind.Body && x.Id != bodyId) ||
				    lifecycle.State is not (SpellLifecycleState.Retiring or SpellLifecycleState.RemainsPending or SpellLifecycleState.Completed))
				{
					return (false, "Only an exact retiring autonomous NPC and its creation-proven body can be compacted.");
				}
			}
			var archive = context.CharacterArchives.SingleOrDefault(x => x.CharacterId == characterId);
			if (archive is not null)
			{
				if (lifecycle is null || archive.LifecycleId != lifecycleId || archive.OriginalBodyId != bodyId ||
				    !context.Characters.Any(x => x.Id == characterId && x.IsArchived && x.BodyId == null) ||
				    context.Bodies.Any(x => x.Id == bodyId) || context.Npcs.Any(x => x.CharacterId == characterId) ||
				    context.CharacterInstances.Any(x => x.CharacterId == characterId) ||
				    context.CharacterBodies.Any(x => x.CharacterId == characterId) ||
				    context.CharacterBodySources.Any(x => x.CharacterId == characterId) || lifecycle.DeathObservedUtc is null)
				{
					return Hold("The existing archive does not match this lifecycle's compacted graph.");
				}
				transaction.Commit();
			}
			else
			{
				if (lifecycle?.State == SpellLifecycleState.Completed)
					return Hold("Completed ownership has no matching archive; do not infer compaction authority.");
				var identity = context.Characters.SingleOrDefault(x => x.Id == characterId);
				var body = context.Bodies.SingleOrDefault(x => x.Id == bodyId);
				if (identity is null || body is null || identity.IsArchived || identity.AccountId is not null ||
				    identity.IsAdminAvatar || identity.BodyId != bodyId || identity.DeathTime is null ||
				    !((CharacterState)identity.State).HasFlag(CharacterState.Dead) ||
				    character is not null && !character.State.HasFlag(CharacterState.Dead) ||
				    lifecycle is { DeathObservedUtc: null } ||
				    !context.Npcs.Any(x => x.CharacterId == characterId))
				{
					return Hold("Persisted native death and an accountless NPC graph must be correlated before compaction.");
				}
				if (ordinary is not null && OrdinaryHold(context, ordinary, identity, character) is { } ordinaryHold)
					return Hold(ordinaryHold);
				if (character is not null && HasRuntimeDependants(character))
					return Hold("A runtime group, guard, movement, mount, combat or position relationship retains the NPC.");
				if (context.Crimes.Any(x => x.CriminalId == characterId && !x.IsFinalised))
					return Hold("Unresolved enforcement still requires a physical criminal; preserve the NPC graph.");
				var physicalHold = character?.Body.AllItems.Any() == true ? "physical possessions" :
					character?.Bodies.Any(x => x.Id != bodyId) == true ? "other body forms" :
					character?.Effects.Any() == true ? "runtime character effects" :
					character is not null && !RetirementBodyEffects.TryCapture(character.Body, out _) ? "runtime body effects" :
					world.Characters.Any(x => x.Id != characterId && x.Body?.Id == bodyId) ? "another live actor using this body" :
					!NpcArchiveReferencePolicy.IsEmptyEffects(identity.EffectData) ? "persisted character effects or unrecognized effect XML" :
					!NpcArchiveReferencePolicy.IsEmptyEffects(body.EffectData) ? "persisted body effects or unrecognized effect XML" :
					claims.Any(x => x.Kind == SpellOwnedEntityKind.GameItem && context.GameItems.Any(y => y.Id == x.Id)) ? "dependent owned items" :
					lifecycle?.RemainsItemId is { } remains && context.GameItems.Any(x => x.Id == remains) ? "persisted remains" : null;
				if (physicalHold is not null)
				{
					return Hold($"Physical archival held: {physicalHold} remain; retain the physical graph.");
				}
				if (context.CharacterInstances.Any(x => x.CharacterId == characterId &&
					    (!x.IsPrimary || x.BodyId != bodyId || !((CharacterState)x.State).HasFlag(CharacterState.Dead))) ||
				    context.CharacterBodies.Any(x => x.CharacterId == characterId && x.BodyId != bodyId) ||
				    context.CharacterBodySources.Any(x => x.CharacterId == characterId && x.BodyId != bodyId) ||
				    context.Wounds.Any(x => x.BodyId == bodyId && x.LodgedItemId != null))
				{
					return Hold("A live instance, borrowed form or lodged possession remains.");
				}
				var wounds = context.Wounds.AsNoTracking().Where(x => x.BodyId == bodyId).Take(257).ToArray();
				var woundHistory = JsonSerializer.Serialize(wounds.Select(x => new
				{
					x.Id, x.BodypartProtoId, x.DamageType, x.OriginalDamage, x.CurrentDamage, x.CurrentPain,
					x.CurrentShock, x.CurrentStun, x.Internal, x.ActorOriginId, x.ToolOriginId, x.RealTimeOfWound,
					x.WoundType, x.ExtraInformation
				}));
				var displayName = character?.PersonalName.GetName(NameStyle.FullWithNickname) ?? identity.Name ?? string.Empty;
				var shortDescription = body.ShortDescription ?? string.Empty;
				var fullDescription = body.FullDescription ?? string.Empty;
				if (wounds.Length > 256 || woundHistory.Length > 65535 || displayName.Length > 1024 ||
				    shortDescription.Length > 4096 || fullDescription.Length > 65535 ||
				    (identity.NameInfo?.Length ?? 0) > 65535 || (identity.IntroductionMessage?.Length ?? 0) > 4096 ||
				    (identity.CustomAlertEmote?.Length ?? 0) > 4096 || (identity.CustomDistantAlertEmote?.Length ?? 0) > 4096 ||
				    (identity.LongTermPlan?.Length ?? 0) > 4096 || (identity.ShortTermPlan?.Length ?? 0) > 4096)
				{
					return Hold("Historical attribution exceeds this bounded archive format; retain the graph for explicit handling.");
				}
				var history = false;
				if (ordinary is not null)
				{
					var claimsOnIdentity = OrdinaryClaims(context, characterId);
					if (claimsOnIdentity.Hold is not null) return Hold(claimsOnIdentity.Hold);
					history = identity.HasRetainedAttribution || claimsOnIdentity.History;
				}
				var compactRows = new HashSet<object>(ReferenceEqualityComparer.Instance);
				foreach (var principal in new[] { (typeof(Db.Character), characterId), (typeof(Db.Body), bodyId) })
				{
					foreach (var foreignKey in context.Model.FindEntityType(principal.Item1)!.GetReferencingForeignKeys())
					{
						if (foreignKey.Properties.Count != 1 || foreignKey.PrincipalKey.Properties.Count != 1 || foreignKey.PrincipalKey.Properties[0].Name != "Id")
							return Hold("An unclassified composite/alternate identity relation requires explicit archival handling.");
						var type = foreignKey.DeclaringEntityType.ClrType.Name;
						var property = foreignKey.Properties.Single().Name;
						if (principal.Item1 == typeof(Db.Character) && IsIdentityHistory(type, property, ordinary is not null))
						{
							// A single matching row rules out deletion. Never materialise the character's entire log.
							if (ordinary?.Policy == NpcCleanupPolicy.Delete && !history)
								history = Rows(context, foreignKey.DeclaringEntityType, foreignKey.Properties[0], characterId, 1).Count != 0;
							continue;
						}
						// One reference is enough for an unknown or non-local relation. Avoid
						// materialising potentially large histories just to decline the pass.
						var local = principal.Item1 == typeof(Db.Character)
							? property == "CharacterId" && (CharacterStateRows.Contains(type) || type is "Npc" or "CharacterInstance")
							: property == "BodyId" && (BodyStateRows.Contains(type) || type is "CharacterInstance" or "Character");
						var matches = Rows(context, foreignKey.DeclaringEntityType, foreignKey.Properties.Single(), principal.Item2,
							local ? RowLimit + 1 : 1);
						if (matches.Count == 0) continue;
						if (matches.Count > RowLimit) return Hold("A dependent graph exceeds the bounded compaction batch.");
						if (matches.Any(x => HasForeignPhysicalOwner(x, characterId, bodyId)))
							return Hold($"Foreign ownership in {type}.{property} retains the claimed graph.");
						if (principal.Item1 == typeof(Db.Body) && type == "Character" && property == "BodyId" &&
						    matches.All(x => ((Db.Character)x).Id == characterId)) continue;
						if (!local || type == "Character")
							return Hold($"Retained or unclassified relation {type}.{property} requires explicit handling.");
						foreach (var match in matches) compactRows.Add(match);
					}
				}
				var npcRows = compactRows.OfType<Db.Npc>().ToArray();
				foreach (var npcRow in npcRows)
				{
					foreach (var foreignKey in context.Model.FindEntityType(typeof(Db.Npc))!.GetReferencingForeignKeys())
					{
						if (foreignKey.Properties.Count != 1 || foreignKey.DeclaringEntityType.ClrType != typeof(Db.NpcsArtificialIntelligences))
							return Hold("An unclassified NPC relationship prevents release of its AI graph.");
						var aiRows = Rows(context, foreignKey.DeclaringEntityType, foreignKey.Properties.Single(), npcRow.Id);
						if (aiRows.Count > RowLimit) return Hold("The NPC AI assignment graph exceeds the bounded compaction batch.");
						foreach (var match in aiRows)
							compactRows.Add(match);
					}
				}
				var instanceIds = compactRows.OfType<Db.CharacterInstance>().Select(x => x.Id).ToArray();
				if (ordinary is not null && HasInstanceClaims(context, characterId, instanceIds))
					return Hold("Movement, transport, stabling, a patrol or an arena retains the character instance.");
				if (context.CharacterInstances.Any(x => x.AnchorInstanceId != null && instanceIds.Contains(x.AnchorInstanceId.Value)))
					return Hold("A dependent anchored instance prevents identity compaction.");
				var woundIds = wounds.Select(x => x.Id).ToArray();
				var targets = new PhysicalReferenceTargets(
					new[] { new PhysicalEntityReference(PhysicalEntityKind.Character, characterId, "CharacterId"),
						new PhysicalEntityReference(PhysicalEntityKind.Body, bodyId, "BodyId") }
					.Concat(instanceIds.Select(x => new PhysicalEntityReference(PhysicalEntityKind.CharacterInstance, x, "InstanceId")))
					.Concat(wounds.Select(x => new PhysicalEntityReference(PhysicalEntityKind.Wound, x.Id, "WoundId"))))
				{
					Documents = ordinary?.Documents
				};
				if (ordinary is not null && context.MagicSpellOwnedEntities.Any(x =>
				        x.Kind == (int)SpellOwnedEntityKind.CharacterInstance && instanceIds.Contains(x.EntityId)))
					return Hold("A spell still claims a physical instance.");
				if (!DeletedPrincipalReferencesAreClear(context, compactRows, out var referenceDiagnostic))
					return Hold(referenceDiagnostic);
				if (!PhysicalReferenceGuard.RuntimeReferencesAreClear(world, targets))
					return Hold("A typed live effect reference retains the physical graph.");
				if (!PhysicalReferenceGuard.PersistedReferencesAreClear(context, targets, [characterId], [bodyId],
					instanceIds, null, out referenceDiagnostic))
					return Hold(referenceDiagnostic);

				if (ordinary?.Policy == NpcCleanupPolicy.Delete && !history)
					history = HasIdentityHistory(context, world, characterId, bodyId);
				var delete = ordinary?.Policy == NpcCleanupPolicy.Delete && !history;
				if (ordinary is not null)
				{
					var action = delete ? (apply ? "Deleted" : "Would delete") : (apply ? "Archived" : "Would archive");
					diagnostic = $"{action} NPC #{characterId} from template #{ordinary.TemplateId}r{ordinary.Revision}.{ordinary.Disposition.Explanation}" +
					             (history ? " History requires permanent attribution." : "");
					if (!apply) return (true, diagnostic);
				}

				if (delete)
				{
					context.Characters.Remove(identity);
				}
				else
				{
					context.CharacterArchives.Add(new Db.CharacterArchive
					{
						CharacterId = characterId, OriginalBodyId = bodyId, LifecycleId = lifecycleId,
						ArchivedUtc = nowUtc, DisplayName = displayName, ShortDescription = shortDescription,
						FullDescription = fullDescription, WoundHistory = woundHistory,
						Provenance = lifecycle?.Origin.Provenance ??
								$"NPC template #{ordinary!.TemplateId}r{ordinary.Revision} ({ordinary.Policy}), history fallback {history}.{ordinary.Disposition.Explanation}"
					});
					identity.IsArchived = true;
					identity.BodyId = null;
					identity.Body = null;
					identity.Status = (int)CharacterStatus.Retired;
					identity.NeedsModel = "NoNeeds";
					identity.Outfits = null;
					identity.PositionTargetId = null;
					identity.PositionTargetType = string.Empty;
					identity.PositionEmote = string.Empty;
					identity.RoutePosition = null;
				}
				context.RemoveRange(compactRows);
				context.Bodies.Remove(body);
				context.SaveChanges();
				transaction.Commit();
			}

			(bool Success, string Diagnostic) Hold(string reason)
			{
				if (row is not null && lifecycle?.State != SpellLifecycleState.Completed && row.Diagnostic != reason)
				{
					row.Diagnostic = reason;
					row.Version = checked(row.Version + 1);
					row.UpdatedUtc = nowUtc;
					context.SaveChanges();
				}
				transaction.Commit();
				return (false, reason);
			}
		}
		runtime?.ReleaseArchivedRuntime();
		return (true, diagnostic);
	}

	// An imported row can have more than one populated owner column even when the
	// native writer normally sets just one. A shared row is never local state.
	internal static bool HasForeignPhysicalOwner(object row, long characterId, long bodyId) => row switch
	{
		Db.CharacterBody form => form.CharacterId != characterId || form.BodyId != bodyId,
		Db.CharacterBodySource source => source.CharacterId != characterId || source.BodyId != bodyId,
		Db.CharacterBodyRetirement retirement => retirement.CharacterId != characterId || retirement.BodyId != bodyId,
		Db.CharacterInstance instance => instance.CharacterId != characterId || instance.BodyId != bodyId,
		Db.Wound wound => wound.GameItemId is not null || wound.VehicleId is not null || wound.VehicleDamageZoneId is not null,
		Db.PerceiverMerit merit => merit.GameItemId is not null || merit.BodyId is { } b && b != bodyId ||
			merit.CharacterId is { } c && c != characterId,
		Db.HooksPerceivable hook => hook.GameItemId is not null || hook.RoomId is not null ||
			hook.ZoneId is not null || hook.ShardId is not null || hook.BodyId is { } b && b != bodyId ||
			hook.CharacterId is { } c && c != characterId,
		_ => false
	};

	// A single identity can have over a hundred inbound relationships. Cache only the
	// parameterised query plan per EF model property. Always execute it in the caller's
	// current transaction with tracking, including the one-row history/hold checks.
	private static readonly ConditionalWeakTable<IProperty, Func<FuturemudDatabaseContext, long, int, IEnumerable<object>>>
		RelationshipQueries = new();

	private static Func<FuturemudDatabaseContext, long, int, IEnumerable<object>> CompileRelationship<T>(IProperty property)
		where T : class
	{
		var name = property.Name;
		return property.ClrType == typeof(long?)
			? EF.CompileQuery((FuturemudDatabaseContext db, long id, int limit) =>
				db.Set<T>().Where(row => EF.Property<long?>(row, name) == id).Take(limit))
			: EF.CompileQuery((FuturemudDatabaseContext db, long id, int limit) =>
				db.Set<T>().Where(row => EF.Property<long>(row, name) == id).Take(limit));
	}

	private static List<object> Rows(FuturemudDatabaseContext context, IEntityType type, IProperty property, long id,
		int limit = RowLimit + 1)
	{
		if (type != property.DeclaringType || property.ClrType != typeof(long) && property.ClrType != typeof(long?))
			return Rows(context, type, property, [id], limit);
		var query = RelationshipQueries.GetValue(property, static key =>
			(Func<FuturemudDatabaseContext, long, int, IEnumerable<object>>)typeof(CharacterArchiveService)
				.GetMethod(nameof(CompileRelationship), BindingFlags.Static | BindingFlags.NonPublic)!
				.MakeGenericMethod(key.DeclaringType.ClrType).Invoke(null, [key])!);
		return query(context, id, limit).ToList();
	}

	private static List<object> Rows(FuturemudDatabaseContext context, IEntityType type, IProperty property, long[] ids, int limit)
	{
		var query = (IQueryable)SetMethod.MakeGenericMethod(type.ClrType).Invoke(context, null)!;
		var parameter = Expression.Parameter(type.ClrType, "row");
		var value = Expression.Call(typeof(EF), nameof(EF.Property), [property.ClrType], parameter, Expression.Constant(property.Name));
		// Capture the ID as a query parameter. A literal in the dynamic expression
		// would compile a separate EF query per identity per relationship.
		Expression comparison;
		if (ids.Length == 1)
		{
			Expression<Func<long>> bindId = () => ids[0];
			comparison = Expression.Equal(value, Expression.Convert(bindId.Body, value.Type));
		}
		else
		{
			Expression<Func<long[]>> bindIds = () => ids;
			var nullable = Nullable.GetUnderlyingType(value.Type) is not null;
			Expression key = nullable ? Expression.Property(value, "Value") : value;
			comparison = Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains), [typeof(long)], bindIds.Body, key);
			if (nullable) comparison = Expression.AndAlso(Expression.Property(value, "HasValue"), comparison);
		}
		var predicate = Expression.Lambda(comparison, parameter);
		var where = Expression.Call(typeof(Queryable), nameof(Queryable.Where), [type.ClrType], query.Expression, Expression.Quote(predicate));
		var take = Expression.Call(typeof(Queryable), nameof(Queryable.Take), [type.ClrType], where, Expression.Constant(limit));
		return query.Provider.CreateQuery(take).Cast<object>().ToList();
	}

	internal static bool DeletedPrincipalReferencesAreClear(FuturemudDatabaseContext context,
		HashSet<object> removedRows, out string diagnostic)
	{
		// A wounded body may have hundreds of historical wounds. Check their inbound
		// links in a single bounded query per relationship, not one round trip per wound.
		var principals = removedRows.Where(x => x is Db.CharacterInstance or Db.Wound)
			.GroupBy(x => context.Entry(x).Metadata, x => (long)context.Entry(x).Property("Id").CurrentValue!);
		foreach (var group in principals)
		{
			var entity = group.Key;
			foreach (var key in entity.GetReferencingForeignKeys())
			{
				if (key.Properties.Count != 1 || key.PrincipalKey.Properties.Count != 1 ||
					key.PrincipalKey.Properties[0].Name != "Id")
				{
					diagnostic = $"{entity.ClrType.Name}: an incoming composite/alternate physical relation needs a disposition.";
					return false;
				}
				foreach (var ids in group.Chunk(256))
				{
					var matches = Rows(context, key.DeclaringEntityType, key.Properties[0], ids, RowLimit + 1);
					var retained = matches.FirstOrDefault(x => !removedRows.Contains(x));
					if (retained is null && matches.Count <= RowLimit) continue;
					var source = $"{key.DeclaringEntityType.ClrType.Name}.{key.Properties[0].Name}";
					diagnostic = retained is null
						? $"{source} exceeds the bounded reference check."
						: $"{source} retains {entity.ClrType.Name} {context.Entry(retained).Property(key.Properties[0].Name).CurrentValue}.";
					return false;
				}
			}
		}
		diagnostic = string.Empty;
		return true;
	}

	internal static bool ProjectionBodyReferencesAreClear(FuturemudDatabaseContext context, Db.Body body,
		HashSet<object> removedRows, out string diagnostic)
	{
		// These are body-local native state, with the same lifetime as the created body.
		var localState = new HashSet<string>(StringComparer.Ordinal)
		{
			"BodyDrugDose", "BodyDrugExposure", "BodiesSeveredParts", "Characteristic", "Trait", "Wound", "PerceiverMerit"
		};
		foreach (var key in context.Entry(body).Metadata.GetReferencingForeignKeys())
		{
			if (key.Properties.Count != 1 || key.PrincipalKey.Properties.Count != 1 || key.PrincipalKey.Properties[0].Name != "Id")
			{
				diagnostic = "The projection body has an incoming composite or alternate relation without a cleanup disposition.";
				return false;
			}
			var rows = Rows(context, key.DeclaringEntityType, key.Properties[0], body.Id);
			if (rows.Count > RowLimit || !localState.Contains(key.DeclaringEntityType.ClrType.Name) && rows.Any(x => !removedRows.Contains(x)))
			{
				diagnostic = $"{key.DeclaringEntityType.ClrType.Name}.{key.Properties[0].Name} retains projection body {body.Id}.";
				return false;
			}
		}
		diagnostic = "";
		return true;
	}

	internal static bool ProjectionItemReferencesAreClear(FuturemudDatabaseContext context, Db.GameItem item, out string diagnostic)
	{
		foreach (var key in context.Entry(item).Metadata.GetReferencingForeignKeys())
		{
			if (key.Properties.Count != 1 || key.PrincipalKey.Properties.Count != 1 || key.PrincipalKey.Properties[0].Name != "Id")
			{
				diagnostic = "The effigy has an incoming composite or alternate relation without a cleanup disposition.";
				return false;
			}
			var rows = Rows(context, key.DeclaringEntityType, key.Properties[0], item.Id);
			var nativeCustody = key.DeclaringEntityType.ClrType == typeof(Db.RoomsGameItems) || key.DeclaringEntityType.ClrType == typeof(Db.BodiesGameItems);
			var nativeComponents = key.DeclaringEntityType.ClrType == typeof(Db.GameItemComponent);
			var ownedWounds = key.DeclaringEntityType.ClrType == typeof(Db.Wound) && key.Properties[0].Name == nameof(Db.Wound.GameItemId) &&
				rows.Cast<Db.Wound>().All(x => x.LodgedItemId is null);
			if (rows.Count > RowLimit || rows.Count > 0 && !nativeCustody && !nativeComponents && !ownedWounds)
			{
				diagnostic = $"{key.DeclaringEntityType.ClrType.Name}.{key.Properties[0].Name} retains effigy {item.Id}.";
				return false;
			}
		}
		diagnostic = "";
		return true;
	}

	internal static bool HasRuntimeDependants(ICharacter character)
	{
		var world = character.Gameworld;
		return character.Combat is not null || character.Movement is not null || character.Party is not null ||
		       character.CharacterController is not null and not MudSharp.NPC.NPCController ||
		       character is Character actor && actor.Instances.Any(x => !ReferenceEquals(x, character)) ||
		       character.Following is not null || character.RidingMount is not null || character.Riders.Any() ||
		       character.PositionTarget is not null || character.TargetedBy.Any() || character.SeenTargets.Any() ||
		       world.Connections.Any(x => x.ControlPuppet?.Actor?.Id == character.Id) ||
		       world.Actors.Concat(world.CachedActors).Concat(world.Characters).Concat(world.NPCs)
			       .Any(x => x.Id == character.Id && !ReferenceEquals(x, character)) ||
		       world.Bodies.Any(x => x.Id == character.Body.Id && !ReferenceEquals(x, character.Body)) ||
		       world.GroupAIs.Any(x => x.GroupMembers.Any(y => y.Id == character.Id) ||
			       x.GroupRoles.Keys.Any(y => y.Id == character.Id)) ||
		       world.NPCs.OfType<MudSharp.NPC.INPC>().Any(x => x.BodyguardingCharacterID == character.Id) ||
		       world.CachedBodyguards.Any(x => x.Key == character.Id && x.Value.Count != 0 ||
			       x.Value.Any(y => y.Id == character.Id)) ||
		       world.Actors.Concat(world.CachedActors).Any(x => x.Id != character.Id &&
			       (x.Following?.Id == character.Id || x.RidingMount?.Id == character.Id ||
			        x.SeenTargets.Any(y => y.Id == character.Id && y.FrameworkItemType == character.FrameworkItemType) ||
			        x.CombatTarget is ICharacter target && target.Id == character.Id ||
			        x.PositionTarget is ICharacter position && position.Id == character.Id));
	}

	private static ArchivedCharacterIdentity Read(Db.CharacterArchive archive) =>
		new(archive.CharacterId, archive.OriginalBodyId, archive.LifecycleId,
			DateTime.SpecifyKind(archive.ArchivedUtc, DateTimeKind.Utc), archive.DisplayName,
			archive.ShortDescription, archive.FullDescription);
}
