using System;

namespace MudSharp.GameItems.Interfaces;

/// <summary>
/// Requests a new upstream allocation and runs a callback after that allocation has completed.
/// Producers without deferred allocation may invoke the callback immediately.
/// </summary>
public interface IRefreshPowerDemand
{
	void RefreshPowerDemand(Action afterAllocation);
}
