#nullable enable
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using System;
using System.Linq;

namespace MudSharp.RPG.Influences;

/// <summary>A measured withdrawal from a single finite vessel. Project and save the entire mixture once.</summary>
internal sealed class InfluenceDose
{
	private readonly LiquidContainerGameItemComponent _vessel;
	private readonly LiquidMixture? _remaining;
	private readonly string _original;
	private readonly string _replacement;
	internal LiquidMixture Offered { get; }

	private InfluenceDose(LiquidContainerGameItemComponent vessel, double amount)
	{
		_vessel = vessel;
		var copy = vessel.LiquidMixture.Clone();
		Offered = copy.RemoveLiquidVolume(amount);
		_remaining = copy.IsEmpty ? null : copy;
		_original = vessel.PreparedDefinition(vessel.LiquidMixture);
		_replacement = vessel.PreparedDefinition(_remaining);
	}

	internal static double? RequiredVolume(double volume, double active, double dose)
	{
		if (!double.IsFinite(volume) || !double.IsFinite(active) || !double.IsFinite(dose) ||
			volume <= 0 || dose <= 0 || active < dose || active > volume) return null;
		return volume * (dose / active);
	}

	internal static InfluenceCheck Prepare(ICharacter actor, IGameItem? item, long liquidId, double dose,
		double? exact, out InfluenceDose? plan)
	{
		plan = null;
		if (item is null || item.Id <= 0 || !actor.Body.HeldItems.Contains(item) ||
			!ItemManipulationGuard.CanManipulate(actor, out _, item) ||
			item.GetItemType<ILiquidContainer>() is not LiquidContainerGameItemComponent
				{ IsOpen: true, Id: > 0, LiquidMixture: { IsEmpty: false } mix } vessel)
			return InfluenceCheck.Refuse("Hold an open, finite flask containing the required liquid.");
		var active = mix.Instances.Where(x => x.Liquid.Id == liquidId).Sum(x => x.Amount);
		if (RequiredVolume(mix.TotalVolume, active, dose) is not { } amount)
			return InfluenceCheck.Refuse("There is not a full measure of the required liquid in that vessel.");
		if (exact.HasValue && (!double.IsFinite(exact.Value) ||
			Math.Abs(exact.Value - dose) > Math.Max(1e-12, dose * 1e-9) ||
			mix.Instances.Any(x => x.Liquid.Id != liquidId)))
			return InfluenceCheck.Refuse("The offering must be exactly one undiluted measure.");
		plan = new InfluenceDose(vessel, amount);
		return InfluenceCheck.Pass;
	}

	internal void Write(FuturemudDatabaseContext db)
	{
		var row = db.GameItemComponents.Find(_vessel.Id);
		if (row is null || row.GameItemId != _vessel.Parent.Id || row.Definition != _original)
			throw new InvalidOperationException("The saved flask has changed. Check it before trying again.");
		row.Definition = _replacement;
	}

	internal void Publish()
	{
		_vessel.CommitPreparedLiquidMixture(_remaining!);
		_vessel.FinishPreparedLiquidMixture();
	}
}
