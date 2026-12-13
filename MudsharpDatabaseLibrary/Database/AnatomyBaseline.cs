#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;

namespace MudSharp.Body.AnatomyPackages;

/// <summary>Legacy builder commands can write these tables without incrementing a revision number.</summary>
public static class AnatomyBaseline
{
	public static string Capture(FuturemudDatabaseContext db, long prototype)
	{
		var tree = db.BodyProtos.AsNoTracking().Select(x => new { x.Id, x.CountsAsId }).ToList();
		var affected = new HashSet<long> { prototype };
		var children = tree.Where(x => x.CountsAsId.HasValue).ToLookup(x => x.CountsAsId!.Value, x => x.Id);
		var pending = new Queue<long>(affected);
		while (pending.TryDequeue(out var parent))
		{
			foreach (var child in children[parent].Where(affected.Add)) pending.Enqueue(child);
		}

		var parents = tree.ToDictionary(x => x.Id, x => x.CountsAsId);
		var ancestor = prototype;
		while (parents.TryGetValue(ancestor, out var next) && next.HasValue && affected.Add(next.Value))
			ancestor = next.Value;

		var owners = affected.Order().ToArray();
		var parts = db.BodypartProtos.Where(x => owners.Contains(x.BodyId));
		var partIds = parts.Select(x => x.Id);
		var limbs = db.Limbs.Where(x => owners.Contains(x.RootBodyId));
		var limbIds = limbs.Select(x => x.Id);
		using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
		void Add<T>(IQueryable<T> rows) where T : class
		{
			// Hash mapped scalar fields only. Navigation properties can be cyclic.
			var properties = db.Model.FindEntityType(typeof(T))!.GetProperties()
				.OrderBy(x => x.Name, StringComparer.Ordinal).Select(p => p.PropertyInfo!).ToArray();
			hash.AppendData(Encoding.UTF8.GetBytes(typeof(T).Name));
			foreach (var row in rows.AsNoTracking())
				hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(properties.Select(p => p.GetValue(row)).ToArray()));
		}
		Add(db.BodyProtos.Where(x => owners.Contains(x.Id)).OrderBy(x => x.Id));
		Add(parts.OrderBy(x => x.Id));
		Add(db.BodypartProtoAlignmentHits.Where(x => partIds.Contains(x.BodypartProtoId)).OrderBy(x => x.Id));
		Add(db.BodypartProtoOrientationHits.Where(x => partIds.Contains(x.BodypartProtoId)).OrderBy(x => x.Id));
		Add(db.BodyProtosAdditionalBodyparts.Where(x => owners.Contains(x.BodyProtoId))
			.OrderBy(x => x.BodyProtoId).ThenBy(x => x.BodypartId).ThenBy(x => x.Usage));
		Add(db.BodypartProtoBodypartProtoUpstream.Where(x => partIds.Contains(x.Child) || partIds.Contains(x.Parent))
			.OrderBy(x => x.Child).ThenBy(x => x.Parent));
		Add(db.BodypartInternalInfos.Where(x => partIds.Contains(x.BodypartProtoId) || partIds.Contains(x.InternalPartId))
			.OrderBy(x => x.BodypartProtoId).ThenBy(x => x.InternalPartId));
		Add(db.BoneOrganCoverages.Where(x => partIds.Contains(x.BoneId) || partIds.Contains(x.OrganId))
			.OrderBy(x => x.BoneId).ThenBy(x => x.OrganId));
		Add(limbs.OrderBy(x => x.Id));
		Add(db.LimbsBodypartProto.Where(x => limbIds.Contains(x.LimbId) || partIds.Contains(x.BodypartProtoId))
			.OrderBy(x => x.LimbId).ThenBy(x => x.BodypartProtoId));
		Add(db.LimbsSpinalParts.Where(x => limbIds.Contains(x.LimbId))
			.OrderBy(x => x.LimbId).ThenBy(x => x.BodypartProtoId));
		Add(db.BodyProtosPositions.Where(x => owners.Contains(x.BodyProtoId)).OrderBy(x => x.BodyProtoId).ThenBy(x => x.Position));
		Add(db.MoveSpeeds.Where(x => owners.Contains(x.BodyProtoId)).OrderBy(x => x.Id));
		return Convert.ToHexString(hash.GetHashAndReset());
	}
}
