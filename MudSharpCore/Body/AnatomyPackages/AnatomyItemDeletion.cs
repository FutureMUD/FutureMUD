#nullable enable

using System.Reflection;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Body.AnatomyPackages;

/// <summary>Deleting a reviewed piece of clothing cannot also retire unrelated objects or erase gameplay records via FK cascades.</summary>
internal static class AnatomyItemDeletion
{
	private static readonly MethodInfo ReadReferences = typeof(AnatomyItemDeletion)
		.GetMethod(nameof(ReferencedIds), BindingFlags.Static | BindingFlags.NonPublic)!;

	internal static HashSet<long> ProtectedItems(FuturemudDatabaseContext db, long[] itemIds)
	{
		var blocked = new HashSet<long>();
		if (itemIds.Length == 0) return blocked;
		var item = db.Model.FindEntityType(typeof(GameItem))!;
		foreach (var fk in item.GetReferencingForeignKeys())
		{
			var type = fk.DeclaringEntityType.ClrType;
			if (type == typeof(BodiesGameItems) || type == typeof(GameItemComponent)) continue;
			if (fk.Properties.Count != 1 || fk.PrincipalKey.Properties.Count != 1 || fk.PrincipalKey.Properties[0].Name != nameof(GameItem.Id))
				throw new InvalidOperationException($"An item reference from {type.Name} needs explicit deletion handling.");
			var query = ReadReferences.MakeGenericMethod(type)
				.CreateDelegate<Func<FuturemudDatabaseContext, string?, string, bool, long[], IEnumerable<long>>>();
			blocked.UnionWith(query(db, fk.DeclaringEntityType.HasSharedClrType ? fk.DeclaringEntityType.Name : null,
				fk.Properties[0].Name, fk.Properties[0].IsNullable, itemIds));
		}

		// Component teardown can own links outside the item FKs (for example, a keyring or a powered implant).
		// Ordinary clothing, armour and holdability have no such disposal obligations.
		var safeTypes = new[] { "Wearable", "Holdable", "Armour" };
		var unsafeComponents = from c in db.GameItemComponents
			where itemIds.Contains(c.GameItemId) && !db.GameItemComponentProtos.Any(p =>
				p.Id == c.GameItemComponentProtoId && p.RevisionNumber == c.GameItemComponentProtoRevision && safeTypes.Contains(p.Type))
			select c.GameItemId;
		blocked.UnionWith(unsafeComponents.Distinct());
		blocked.UnionWith(db.BodiesGameItems.Where(x => itemIds.Contains(x.GameItemId)).GroupBy(x => x.GameItemId)
			.Where(x => x.Count() > 1).Select(x => x.Key));
		// Position targets are polymorphic and have no physical FK. Preserve the target if another item rests on it.
		blocked.UnionWith(db.GameItems.Where(x => x.PositionTargetId.HasValue && itemIds.Contains(x.PositionTargetId.Value) &&
			(x.PositionTargetType == "GameItem" || x.PositionTargetType == "Item")).Select(x => x.PositionTargetId!.Value));
		return blocked;
	}

	private static IEnumerable<long> ReferencedIds<TEntity>(FuturemudDatabaseContext db, string? entityName, string property,
		bool nullable, long[] ids) where TEntity : class
	{
		var rows = entityName is null ? db.Set<TEntity>() : db.Set<TEntity>(entityName);
		return nullable
			? rows.AsNoTracking().Select(x => EF.Property<long?>(x, property)).Where(id => id.HasValue && ids.Contains(id.Value))
				.Select(id => id!.Value).Distinct().ToList()
			: rows.AsNoTracking().Select(x => EF.Property<long>(x, property)).Where(id => ids.Contains(id)).Distinct().ToList();
	}
}
