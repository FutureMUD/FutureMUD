#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Body.PartProtos;
using MudSharp.Database;

namespace MudSharp.Body.AnatomyPackages;

/// <summary>A body has an internal organ or bone only while one of its primary external hosts is present.</summary>
internal sealed class AnatomyInternalHostProjection
{
	private readonly HashSet<long> _internals;
	private readonly ILookup<long, long> _published;
	private readonly ILookup<long, long> _candidate;

	internal AnatomyInternalHostProjection(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> edits)
	{
		_internals = db.BodypartProtos.AsNoTracking().Select(x => new { x.Id, x.IsOrgan, x.BodypartType }).AsEnumerable()
			.Where(x => x.IsOrgan != 0 || ((BodypartTypeEnum)x.BodypartType).IsBone()).Select(x => x.Id).ToHashSet();
		var primary = db.BodypartInternalInfos.AsNoTracking().Where(x => x.IsPrimaryOrganLocation)
			.Select(x => new { x.InternalPartId, x.BodypartProtoId }).AsEnumerable()
			.Select(x => (Internal: x.InternalPartId, Host: x.BodypartProtoId)).ToHashSet();
		_published = primary.ToLookup(x => x.Internal, x => x.Host);
		foreach (var edit in edits.Where(x => x.Field.StartsWith("internal-location:", StringComparison.Ordinal)))
		{
			var key = (long.Parse(edit.Field["internal-location:".Length..], System.Globalization.CultureInfo.InvariantCulture), edit.PartId);
			primary.Remove(key);
			if (edit.After.Length != 0 && bool.Parse(edit.After.Split('|')[1])) primary.Add(key);
		}
		_candidate = primary.ToLookup(x => x.Internal, x => x.Host);
	}

	internal void Prune(HashSet<long> currentParts, HashSet<long> candidateParts)
	{
		currentParts.RemoveWhere(id => _internals.Contains(id) && !_published[id].Any(currentParts.Contains));
		candidateParts.RemoveWhere(id => _internals.Contains(id) && !_candidate[id].Any(candidateParts.Contains));
	}
}
