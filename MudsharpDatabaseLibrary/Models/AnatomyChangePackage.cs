#nullable enable

using System;

namespace MudSharp.Models;

public class AnatomyChangePackage
{
	public long Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public long OwnerAccountId { get; set; }
	public string Status { get; set; } = "Draft";
	public long Version { get; set; }
	public string Edits { get; set; } = string.Empty;
	public string Baselines { get; set; } = string.Empty;
	public string Policy { get; set; } = "block";
	public long? ReviewerAccountId { get; set; }
	public long? QueuedByAccountId { get; set; }
	public DateTime UpdatedUtc { get; set; }
	public string Report { get; set; } = string.Empty;
}
