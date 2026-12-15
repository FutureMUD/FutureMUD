using MudSharp.Body;

#nullable enable

namespace MudSharp.Health;

/// <summary>A health model that can absorb and subsequently dissipate heat from a physical exposure.</summary>
public interface IThermalLoadStrategy
{
	void ApplyThermalLoad(IBody body, double heat);

	/// <summary>True while a living body still needs temperature ticks, even if its wounds have healed.</summary>
	bool HasPendingThermalLoad(IBody body);
}
