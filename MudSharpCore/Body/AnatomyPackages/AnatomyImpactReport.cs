#nullable enable

namespace MudSharp.Body.AnatomyPackages;

public sealed record AnatomyImpactFinding(string Code, string Message, long? BodyId = null, long? CharacterId = null, long? ItemId = null, long? PartId = null);
public sealed record AnatomyImpactDisposition(long BodyId, long ItemId, string Action, long? CharacterId = null, long? RoomId = null, int? RoomLayer = null);

public sealed class AnatomyImpactReport
{
	public AnatomyImpactReport(IReadOnlyList<AnatomyImpactFinding> findings, int affectedBodyCount, int displacedItemCount,
		int page = 1, int pageSize = 10, bool? canApply = null, int? totalFindingCount = null, bool findingsAlreadyPaged = false)
	{
		Page = Math.Max(1, page);
		PageSize = Math.Max(1, pageSize);
		TotalFindingCount = totalFindingCount ?? findings.Count;
		Findings = findingsAlreadyPaged ? findings.ToArray() : findings.Skip((Page - 1) * PageSize).Take(PageSize).ToArray();
		AffectedBodyCount = affectedBodyCount;
		DisplacedItemCount = displacedItemCount;
		CanApply = canApply ?? findings.All(x => x.Code != "blocked");
		DispositionFingerprint = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Array.Empty<byte>()));
	}

	public IReadOnlyList<AnatomyImpactFinding> Findings { get; }
	public IReadOnlyList<AnatomyImpactDisposition> Dispositions { get; internal init; } = Array.Empty<AnatomyImpactDisposition>();
	public int AffectedBodyCount { get; }
	public int DisplacedItemCount { get; }
	public int Page { get; }
	public int PageSize { get; }
	public int TotalFindingCount { get; }
	/// <summary>SHA-256 receipt for the concrete disposition set. The caller should bind it to its package identity.</summary>
	public string DispositionFingerprint { get; internal init; }
	public bool CanApply { get; }
	public int PageCount => Math.Max(1, (TotalFindingCount + PageSize - 1) / PageSize);
	public string Summary => CanApply
		? $"Compatible with {AffectedBodyCount} persisted body/bodies; {DisplacedItemCount} item/items will be displaced. Showing page {Page} of {PageCount} ({TotalFindingCount} findings). {string.Join(" ", Findings.Select(x => x.Message))} This report inspects durable database state only."
		: $"Blocked across {AffectedBodyCount} persisted body/bodies. Showing page {Page} of {PageCount} ({TotalFindingCount} findings). {string.Join(" ", Findings.Where(x => x.Code == "blocked").Select(x => x.Message))} This report inspects durable database state only.";
}
