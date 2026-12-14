#nullable enable

using System.Diagnostics;
using MudSharp.GameItems;

namespace MudSharp.GameItems.Components;

/// <summary>
/// A single bounded use of a physical IV bag. Only its receipt survives a
/// reload. A new connection cannot inherit permission to transfer liquid.
/// All quantities here are in the world's base fluid unit.
/// </summary>
internal sealed class IVTransferMeter(Guid id, IVBagGameItemComponent.IVMode mode,
	ICharacter patient, IDrip drip, ICannula cannula, double startingVolume, double maximum,
	Func<double> availableVolume, bool controlledDose = false)
{
	private readonly long _started = Stopwatch.GetTimestamp();
	internal TimeSpan Elapsed => Stopwatch.GetElapsedTime(_started);
	internal Guid Id { get; } = id;
	internal bool ControlledDose { get; } = controlledDose;
	internal bool Paused { get; private set; }
	internal double Transferred { get; private set; }

	internal double Limit(IVBagGameItemComponent.IVMode currentMode, ICharacter? currentPatient,
		IDrip? currentDrip, ICannula? currentCannula, double volume, double requested)
	{
		Paused = false;
		if (mode != currentMode || !ReferenceEquals(patient, currentPatient) ||
		    !ReferenceEquals(drip, currentDrip) || !ReferenceEquals(cannula, currentCannula) ||
		    !double.IsFinite(requested) || requested <= 0.0 || !double.IsFinite(volume))
		{
			return 0.0;
		}

		var expected = mode == IVBagGameItemComponent.IVMode.Drain
			? startingVolume + Transferred
			: startingVolume - Transferred;
		if (Math.Abs(volume - expected) > 1.0e-9 * Math.Max(1.0, Math.Abs(expected)))
		{
			return 0.0;
		}

		// An anaesthetic can reach its target while the procedure still needs
		// the line. Only an explicit zero requests a pause. Bad orders stop.
		var available = availableVolume();
		Paused = ControlledDose && available == 0 && Transferred < maximum;
		var actual = Math.Min(requested, Math.Min(maximum - Transferred, available));
		return double.IsFinite(actual) && actual > 0.0 ? actual : 0.0;
	}

	internal bool Record(double amount)
	{
		Transferred += amount;
		return Transferred >= maximum;
	}
}
