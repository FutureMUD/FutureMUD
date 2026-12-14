#nullable enable

using MudSharp.Economy.Employment;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;

namespace MudSharp.Economy.Hospitals;

/// <summary>Find a usable path from a bag, through a drip, to one port on this patient.</summary>
internal sealed record HospitalIvEquipment(ICannula Access, bool Installed, IDrip Drip)
{
	internal static bool Free(IGameItem item)
	{
		if (item.Deleted || item.GetItemTypes<IConnectable>().Any(x => x.ConnectedItems.Any()))
		{
			return false;
		}

		// DeepItems includes stock inside closed containers. An orderly
		// cannot collect those items and a doctor must not use them remotely.
		for (var parent = item.ContainedIn; parent is not null; parent = parent.ContainedIn)
		{
			if (parent.GetItemType<IOpenable>() is { IsOpen: false })
			{
				return false;
			}
		}

		return true;
	}

	internal static ICannula? AvailableCannula(ICharacter patient, string? site) =>
		AvailableCannulas(patient, site).FirstOrDefault();

	private static IEnumerable<ICannula> AvailableCannulas(ICharacter patient, string? site)
	{
		var specified = !string.IsNullOrWhiteSpace(site);
		var target = specified ? HospitalSurgicalPlan.FindSite(patient, site!) : null;
		return patient.Body.Implants
			.Select(x => x as ICannula ?? x.Parent?.GetItemType<ICannula>())
			.OfType<ICannula>()
			.Where(x => (x.Parent is null || Free(x.Parent)) &&
			            (!specified || target is not null && x.TargetBodypart == target));
	}

	internal bool Fits(ILiquidContainer bag) =>
		bag.Parent != Drip.Parent && bag.Parent != Access.Parent &&
		bag is IConnectable connector && connector.CanConnect(null, Drip) &&
		(bag is not IVBagGameItemComponent native || native.SupportsFlowThrough(Drip, Access));

	internal static IEnumerable<HospitalIvEquipment> Lines(IHospitalService definition, ICharacter? patient,
		IReadOnlyCollection<IGameItem> items, string? site, long? installedId = null)
	{
		var installed = patient is null ? [] : AvailableCannulas(patient, installedId is null ? site : null)
			.Where(x => installedId is null || x.Parent.Id == installedId)
			.ToList();
		if (installedId is not null && installed.Count == 0)
		{
			yield break;
		}

		var access = installed.Count > 0 ? installed : items
			.Select(x => x.GetItemType<ICannula>()).OfType<ICannula>()
			.Where(x => Free(x.Parent) && (patient is null || patient.Body.Prototype.CountsAs(x.TargetBody)))
			.OrderByDescending(x => HospitalSupplyPreparationActionStep.RequiredBy(definition, x.Parent))
			.ToList();
		var drips = items.Select(x => x.GetItemType<IDrip>()).OfType<IDrip>()
			.Where(x => Free(x.Parent))
			.OrderByDescending(x => HospitalSupplyPreparationActionStep.RequiredBy(definition, x.Parent))
			.ToList();
		foreach (var cannula in access)
		foreach (var drip in drips)
		{
			if (drip.Parent != cannula.Parent && drip.CanConnect(null, cannula))
			{
				yield return new HospitalIvEquipment(cannula, installed.Count > 0, drip);
			}
		}
	}
}
