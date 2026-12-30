#nullable enable

using System.Xml;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Computers;
using MudSharp.Database;
using MudSharp.Effects;
using MudSharp.Framework;
using Db = MudSharp.Models;

namespace MudSharp.Character;

/// <summary>Checks only relational identities and payloads with code-proven physical reference contracts.</summary>
public static class PhysicalReferenceGuard
{
	private const int RowLimit = 100000;
	private const int PayloadLimit = 1048576;
	public sealed record ComponentRow(long Id, long ItemId, string Type, string Definition)
	{
		internal ComponentRow() : this(0, 0, string.Empty, string.Empty) { }
	}
	private sealed record Payload(long Id, string? Value);

	public static IQueryable<ComponentRow> RemainsComponents(FuturemudDatabaseContext context, long? excludingItemId = null) =>
		ReferenceComponents(context, excludingItemId, true, false);

	private static IQueryable<ComponentRow> ReferenceComponents(FuturemudDatabaseContext context, long? excludingItemId,
		bool remains, bool creators) =>
		from component in context.GameItemComponents.AsNoTracking()
		join prototype in context.GameItemComponentProtos.AsNoTracking()
			on new { Id = component.GameItemComponentProtoId, Revision = component.GameItemComponentProtoRevision }
			equals new { prototype.Id, Revision = prototype.RevisionNumber }
		where (remains && (prototype.Type == "Corpse" || prototype.Type == "Bodypart") ||
		       creators && (prototype.Type == "TopicalCream" || prototype.Type == "ArmageddonEmberSeed")) &&
			(excludingItemId == null || component.GameItemId != excludingItemId)
		// Keep the projection composable. A positional constructor hides column bindings
		// from the relational provider when a caller filters for a specific saved corpse.
		select new ComponentRow
		{
			Id = component.Id, ItemId = component.GameItemId, Type = prototype.Type, Definition = component.Definition
		};

	public static bool PersistedReferencesAreClear(FuturemudDatabaseContext context, PhysicalReferenceTargets targets,
		IReadOnlyCollection<long> removedCharacters, IReadOnlyCollection<long> removedBodies,
		IReadOnlyCollection<long> removedInstances, long? excludingItemId, out string diagnostic)
	{
		var characterIds = targets.Ids(PhysicalEntityKind.Character);
		var instanceIds = targets.Ids(PhysicalEntityKind.CharacterInstance);
		var linkedIds = characterIds.Concat(instanceIds).Concat(targets.Ids(PhysicalEntityKind.Body))
			.Concat(targets.Ids(PhysicalEntityKind.GameItem)).Distinct().ToArray();

		// Legacy final-death remains identify their body through the original character.
		// Resolve just the bodies being retired before streaming components. This avoids
		// a query per legacy item and a second reader on the same MySQL connection.
		var bodyIds = targets.Ids(PhysicalEntityKind.Body);
		var owners = bodyIds.Length == 0 ? new Dictionary<long, long?>() :
			context.Characters.AsNoTracking().Where(x => !x.IsArchived && x.BodyId != null && bodyIds.Contains(x.BodyId.Value))
				.Select(x => new { x.Id, x.BodyId }).ToDictionary(x => x.Id, x => x.BodyId);
		var itemIds = targets.Ids(PhysicalEntityKind.GameItem);
		if (itemIds.Length > 0 && context.Crimes.AsNoTracking().Any(x => x.ThirdPartyIItemType == "GameItem" && itemIds.Contains(x.ThirdPartyId ?? 0)))
		{
			diagnostic = "Crime.ThirdPartyIItemType/ThirdPartyId retains the item.";
			return false;
		}
		var checkRemains = bodyIds.Length > 0 || targets.HasKind(PhysicalEntityKind.Wound);
		var checkCreators = characterIds.Length > 0 || instanceIds.Length > 0;
		if ((checkRemains || checkCreators) &&
		    !Check(ReferenceComponents(context, excludingItemId, checkRemains, checkCreators), "GameItemComponent",
			    x => x.Id, x => x.Definition, x => PhysicalReferenceCodecs.Component(x.Type, x.Definition,
				    id => owners.GetValueOrDefault(id), targets.Documents), targets, out diagnostic)) return false;
		// Apply the payload budget to possible references. Empty native Effects envelopes
		// are the common case and must not use up the entire limit on established worlds.
		// Combine owner, position and effect checks in one read of each table. Shared
		// numeric IDs still require an exact match on the framework item type.
		if (!Check(context.Characters.AsNoTracking().Where(x => !removedCharacters.Contains(x.Id))
			.Where(x => x.PositionTargetId != null && linkedIds.Contains(x.PositionTargetId.Value) ||
			            x.EffectData != null && x.EffectData != "" && x.EffectData != "<Effects/>" && x.EffectData != "<Effects />")
			.Select(x => new LinkedPayload(x.Id, x.EffectData, x.PositionTargetId, x.PositionTargetType, null, null)),
			"Character.EffectData", x => x.Id, x => x.Value, x => x.References(targets), targets, out diagnostic)) return false;
		if (!Check(context.Bodies.AsNoTracking().Where(x => !removedBodies.Contains(x.Id))
			.Where(x => x.EffectData != null && x.EffectData != "" && x.EffectData != "<Effects/>" && x.EffectData != "<Effects />")
			.Select(x => new Payload(x.Id, x.EffectData)), "Body.EffectData", x => x.Id, x => x.Value,
			x => PhysicalReferenceCodecs.Effects(x.Value, targets: targets), targets, out diagnostic)) return false;
		if (!Check(context.CharacterInstances.AsNoTracking().Where(x => !removedInstances.Contains(x.Id))
			.Where(x => x.PositionTargetId != null && linkedIds.Contains(x.PositionTargetId.Value) ||
			            x.EffectData != null && x.EffectData != "" && x.EffectData != "<Effects/>" && x.EffectData != "<Effects />")
			.Select(x => new LinkedPayload(x.Id, x.EffectData, x.PositionTargetId, x.PositionTargetType, null, null)),
			"CharacterInstance.EffectData", x => x.Id, x => x.Value, x => x.References(targets, true), targets, out diagnostic)) return false;
		if (!Check(context.GameItems.AsNoTracking().Where(x => excludingItemId == null || x.Id != excludingItemId)
			.Where(x => x.OwnerId != null && linkedIds.Contains(x.OwnerId.Value) ||
			            x.PositionTargetId != null && linkedIds.Contains(x.PositionTargetId.Value) ||
			            x.EffectData != null && x.EffectData != "" && x.EffectData != "<Effects/>" && x.EffectData != "<Effects />")
			.Select(x => new LinkedPayload(x.Id, x.EffectData, x.PositionTargetId, x.PositionTargetType, x.OwnerId, x.OwnerType)),
			"GameItem.EffectData", x => x.Id, x => x.Value, x => x.References(targets), targets, out diagnostic)) return false;
		if (!Check(context.Rooms.AsNoTracking()
			.Where(x => x.EffectData != null && x.EffectData != "" && x.EffectData != "<Effects/>" && x.EffectData != "<Effects />")
			.Select(x => new Payload(x.Id, x.EffectData)), "Room.EffectData", x => x.Id, x => x.Value,
			x => PhysicalReferenceCodecs.Effects(x.Value, targets: targets), targets, out diagnostic)) return false;
		if (characterIds.Length > 0 || instanceIds.Length > 0)
		{
			if (!Check(context.GroupAis.AsNoTracking().Select(x => new Payload(x.Id, x.Definition)), "GroupAi.Definition", x => x.Id, x => x.Value,
				x => PhysicalReferenceCodecs.Group(x.Value!), targets, out diagnostic)) return false;
			if (!Check(context.ActiveRouteMotions.AsNoTracking().Select(x => new Payload(x.Id, x.StateData)), "ActiveRouteMotion.StateData", x => x.Id, x => x.Value,
				x => PhysicalReferenceCodecs.RouteMotion(x.Value), targets, out diagnostic)) return false;
		}
		if (characterIds.Length > 0)
		{
			if (!Check(context.CharacterComputerProgramProcesses.AsNoTracking().Where(x => x.WaitType == (int)ComputerProcessWaitType.UserInput && x.EndedAtUtc == null)
				.Select(x => new Payload(x.Id, x.WaitArgument)), "CharacterComputerProgramProcess.WaitArgument", x => x.Id, x => x.Value,
				x => PhysicalReferenceCodecs.UserInput(x.Value), targets, out diagnostic)) return false;
			if (!CharacterVariableTypes(context.VariableValues.Select(x => x.ValueTypeDefinition), out var valueTypes, out diagnostic)) return false;
			if (!Check(context.VariableValues.AsNoTracking().Where(x => valueTypes.Contains(x.ValueTypeDefinition)), "VariableValue.ValueDefinition", x => $"{x.ReferenceTypeDefinition}/{x.ReferenceId}/{x.ReferenceProperty}", x => x.ValueDefinition,
				x => PhysicalReferenceCodecs.Variable(x.ValueTypeDefinition, x.ValueDefinition), targets, out diagnostic)) return false;
			var defaults = from value in context.VariableDefaults.AsNoTracking()
				join definition in context.VariableDefinitions.AsNoTracking()
					on new { value.OwnerTypeDefinition, Name = value.Property }
					equals new { definition.OwnerTypeDefinition, Name = definition.Property }
				select new { value.OwnerTypeDefinition, value.Property, value.DefaultValue, definition.ContainedTypeDefinition };
			if (!CharacterVariableTypes(context.VariableDefinitions.Select(x => x.ContainedTypeDefinition), out var defaultTypes, out diagnostic)) return false;
			if (!Check(defaults.Where(x => defaultTypes.Contains(x.ContainedTypeDefinition)), "VariableDefault.DefaultValue", x => $"{x.OwnerTypeDefinition}/{x.Property}", x => x.DefaultValue,
				x => PhysicalReferenceCodecs.Variable(x.ContainedTypeDefinition, x.DefaultValue), targets, out diagnostic)) return false;
		}
		diagnostic = string.Empty;
		return true;
	}

	private sealed record LinkedPayload(long Id, string? Value, long? PositionId, string? PositionType,
		long? OwnerId, string? OwnerType)
	{
		internal IEnumerable<PhysicalEntityReference> References(PhysicalReferenceTargets targets, bool instance = false)
		{
			if (PositionId is > 0 && TryKind(PositionType, out var position))
				yield return new(position, PositionId.Value, "PositionTargetType/PositionTargetId");
			if (OwnerId is > 0 && TryKind(OwnerType, out var owner))
				yield return new(owner, OwnerId.Value, "OwnerType/OwnerId");
			foreach (var reference in PhysicalReferenceCodecs.Effects(Value, instance, targets))
				yield return reference;
		}

		private static bool TryKind(string? type, out PhysicalEntityKind kind) =>
			Enum.TryParse(string.Equals(type, "Item", StringComparison.OrdinalIgnoreCase) ? "GameItem" : type,
				ignoreCase: true, out kind);
	}

	private static bool CharacterVariableTypes(IQueryable<string> definitions, out string[] types, out string diagnostic)
	{
		types = [];
		var declared = definitions.Distinct().Take(RowLimit + 1).ToArray();
		if (declared.Length > RowLimit)
		{
			diagnostic = "Variable type definitions exceed the bounded row limit.";
			return false;
		}
		try
		{
			types = declared.Where(PhysicalReferenceCodecs.IsCharacterVariableType).ToArray();
			diagnostic = string.Empty;
			return true;
		}
		catch (FormatException)
		{
			diagnostic = "Variable declared type is malformed; its reference contract cannot be determined.";
			return false;
		}
	}

	private static bool Check<T>(IQueryable<T> query, string source, Func<T, object> id, Func<T, string?> payload,
		Func<T, IEnumerable<PhysicalEntityReference>> references, PhysicalReferenceTargets targets, out string diagnostic)
	{
		var count = 0;
		foreach (var row in query.Take(RowLimit + 1))
		{
			if (++count > RowLimit)
			{
				diagnostic = $"{source}: the known reference channel exceeds the bounded row limit.";
				return false;
			}
			try
			{
				if (payload(row)?.Length > PayloadLimit) throw new FormatException("Known reference payload exceeds its size limit.");
				foreach (var reference in references(row))
				{
					if (!targets.Includes(reference)) continue;
					var channel = reference.Field is "PositionTargetType/PositionTargetId" or "OwnerType/OwnerId"
						? source.Split('.')[0] : source;
					diagnostic = $"{channel} {id(row)}: {reference.Field} retains {reference.Kind} {reference.Id}.";
					return false;
				}
			}
			catch (Exception error) when (error is XmlException or FormatException or OverflowException or JsonException or InvalidOperationException or KeyNotFoundException)
			{
				diagnostic = $"{source} {id(row)}: malformed known reference contract ({error.Message}).";
				return false;
			}
		}
		diagnostic = string.Empty;
		return true;
	}

	public static bool HasLiveReference(IEnumerable<IEffect> effects, PhysicalReferenceTargets targets) =>
		effects.OfType<IPhysicalEntityReferenceProvider>().Any(x => x.PhysicalReferences.Any(targets.Includes));

	public static bool RuntimeReferencesAreClear(IFuturemud world, PhysicalReferenceTargets targets)
	{
		var actors = world.Actors.Concat(world.CachedActors).Concat(world.Characters)
			.SelectMany(x => x.Identity.Instances.OfType<ICharacter>()).DistinctBy(x => x.InstanceId);
		return !actors.Any(x => HasLiveReference(x.Effects, targets) || HasLiveReference(x.Body.Effects, targets)) &&
			!world.Bodies.Any(x => HasLiveReference(x.Effects, targets)) &&
			!world.Items.Any(x => !x.Deleted && HasLiveReference(x.Effects, targets)) &&
			!world.Rooms.Any(x => HasLiveReference(x.Effects, targets));
	}
}
