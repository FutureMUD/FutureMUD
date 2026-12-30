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
	private readonly ICharacter _actor;
	private readonly string _action;
	private readonly LiquidMixture? _remaining;
	private readonly string _original;
	private readonly string _replacement;
	internal LiquidMixture Offered { get; }
	internal string OriginalContents => _original;

	private InfluenceDose(LiquidContainerGameItemComponent vessel, double amount, ICharacter actor, string action,
		ILiquid? replacement = null)
	{
		_vessel = vessel;
		_actor = actor;
		_action = action;
		var copy = vessel.LiquidMixture.Clone();
		Offered = copy.RemoveLiquidVolume(amount);
		if (replacement is not null) copy.AddLiquid(new LiquidMixture(replacement, Offered.TotalVolume, actor.Gameworld));
		_remaining = copy.IsEmpty ? null : copy;
		_original = vessel.PreparedDefinition(vessel.LiquidMixture);
		_replacement = vessel.PreparedDefinition(_remaining);
	}

	internal static double? RequiredVolume(double volume, double active, double dose)
	{
		if (!double.IsFinite(volume) || !double.IsFinite(active) || !double.IsFinite(dose) ||
			volume <= 0 || active <= 0 || dose <= 0 || active > volume) return null;
		// Repeated withdrawals can leave the last measure a few floating-point steps
		// either side of the requested dose. Consume that whole measure, including diluent.
		if (Math.Abs(active - dose) <= dose * 1e-12) return volume;
		if (active < dose) return null;
		var amount = volume * (dose / active);
		return amount > 0 ? amount : null;
	}

	internal static InfluenceCheck Prepare(ICharacter actor, IGameItem? item, long liquidId, double dose,
		double? exact, out InfluenceDose? plan)
	{
		plan = null;
		if (item is null || !actor.Body.HeldItems.Any(x => ReferenceEquals(x, item)))
			return InfluenceCheck.Refuse("You must hold the vessel throughout the rite.");
		if (!ItemManipulationGuard.CanManipulate(actor, out var reason, item))
			return InfluenceCheck.Refuse(reason);
		if (item.GetItemType<ILiquidContainer>() is not LiquidContainerGameItemComponent vessel)
			return InfluenceCheck.Refuse("This requires a finite, ordinary liquid container.");
		if (item.Id <= 0 || vessel.Id <= 0) return InfluenceCheck.Refuse("That vessel is not ready yet.");
		if (!vessel.IsOpen) return InfluenceCheck.Refuse("Open the vessel first.");
		if (vessel.LiquidMixture is not { IsEmpty: false } mix)
			return InfluenceCheck.Refuse("The vessel is empty.");
		var active = mix.Instances.Where(x => x.Liquid.Id == liquidId).Sum(x => x.Amount);
		if (RequiredVolume(mix.TotalVolume, active, dose) is not { } amount)
			return InfluenceCheck.Refuse("There is not a full measure of the required liquid in that vessel.");
		if (exact.HasValue && (!double.IsFinite(exact.Value) ||
			Math.Abs(exact.Value - dose) > dose * 1e-9 ||
			mix.Instances.Any(x => x.Liquid.Id != liquidId)))
			return InfluenceCheck.Refuse("The offering must be exactly one undiluted measure.");
		plan = new InfluenceDose(vessel, amount, actor, exact.HasValue ? "libate" : "rite");
		return InfluenceCheck.Pass;
	}

	internal static InfluenceCheck Convert(ICharacter actor, IGameItem item, ServicePractice spell, out InfluenceDose? plan,
		bool rehearse = false)
	{
		plan = null;
		if (spell.VesselPrototypeId.HasValue && item.Prototype.Id != spell.VesselPrototypeId)
			return InfluenceCheck.Refuse("You need the correct vessel for this rite.");
		var check = Prepare(actor, item, spell.InputLiquidId!.Value, spell.Volume, null, out plan);
		if (!check.Allowed) return check;
		var vessel = plan!._vessel;
		if (vessel.LiquidMixture.Instances.Any(x => x.Liquid.Id != spell.InputLiquidId) ||
		    actor.Gameworld.Liquids.Get(spell.OutputLiquidId!.Value) is not { } product)
			return InfluenceCheck.Refuse("This requires an undiluted measure.");
		if (!rehearse) plan = new InfluenceDose(vessel, plan.Offered.TotalVolume, actor, "convert", product);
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

	// Any optional callback observes the new liquid, score and ground together.
	internal void Notify()
	{
		if (_action != "convert") _vessel.NotifyPreparedWithdrawal(Offered.TotalVolume, _actor, _action);
	}
}
