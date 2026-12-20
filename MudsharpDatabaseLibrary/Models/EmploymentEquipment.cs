#nullable enable

namespace MudSharp.Models;

public partial class EmploymentEquipmentRequirement
{
	public long EmploymentHostStateId { get; set; }
	public string RuleKey { get; set; } = string.Empty;
	public string ConfigurationJson { get; set; } = string.Empty;

	public virtual EmploymentHostState EmploymentHostState { get; set; } = null!;
}

public partial class EmploymentEquipmentItem
{
	// An absent or destroyed item must leave evidence until a manager resolves the loss.
	public long GameItemId { get; set; }
	public long EmploymentHostStateId { get; set; }
	public string RuleKey { get; set; } = string.Empty;
	public string InspectionJson { get; set; } = string.Empty;

	public virtual EmploymentEquipmentRequirement Requirement { get; set; } = null!;
}
