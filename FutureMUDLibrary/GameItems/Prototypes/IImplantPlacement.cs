#nullable enable

using MudSharp.Body;

namespace MudSharp.GameItems.Prototypes;

/// <summary>Placement data available without creating a live implant.</summary>
public interface IImplantPlacement
{
	IBodyPrototype? TargetBody { get; }
	IBodypart? TargetBodypart { get; }
	double ImplantSpaceOccupied { get; }
}
