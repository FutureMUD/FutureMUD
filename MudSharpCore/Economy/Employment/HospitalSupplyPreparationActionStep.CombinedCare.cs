#nullable enable

using MudSharp.Construction;
using MudSharp.Economy.Hospitals;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Economy.Employment;

public sealed partial class HospitalSupplyPreparationActionStep
{
	// Each candidate is one treatment room plus, at most, one delivery.
	// Prefer staged tools and only collect the missing items. The native wound
	// actions own the actual use of finite stock, including any repeat attempts.
	internal static bool TrySelectCombinedSupplies(IHospital hospital, IHospitalService service, ICharacter? patient,
		IEnumerable<IGameItem> items, out IReadOnlyCollection<IGameItem> selected, out string reason,
		IHospitalService? phase = null, ICharacter? doctor = null,
		Dictionary<long, List<TreatmentType>>? plannedUses = null)
	{
		selected = [];
		var available = items
			.DistinctBy(x => x.Id)
			.Where(x => !x.Deleted && HospitalTreatmentSupplies.CanStage(hospital, x))
			.ToList();
		var chosen = new List<IGameItem>();
		var wounds = patient is null ? [] : doctor is null
			? patient.Wounds.Where(x => !x.Internal).ToList()
			: patient.VisibleWounds(doctor, WoundExaminationType.Examination).ToList();
		var components = phase is null
			? HospitalServiceBilling.BedsideComponents(hospital, service.ServiceType).ToList()
			: [phase];
		var afterBinding = components.Any(x => x.ServiceType == HospitalServiceType.Binding)
			? wounds.Where(x => x.BleedStatus == BleedStatus.Bleeding && x.Lodged is null &&
			                    x.CanBeTreated(TreatmentType.Trauma) != Difficulty.Impossible).ToHashSet()
			: [];
		var supplies = available.Select(x => (Item: x, Treatment: x.GetItemType<ITreatment>()))
			.Where(x => x.Treatment is { UsesRemaining: not 0 })
			.ToList();
		var allocated = new Dictionary<long, List<TreatmentType>>();

		int Units(TreatmentType type) => patient is null ? 1 : wounds.Count(x =>
			type switch
			{
				TreatmentType.Trauma => x.BleedStatus == BleedStatus.Bleeding &&
				                        x.CanBeTreated(type) != Difficulty.Impossible,
				TreatmentType.Close => afterBinding.Contains(x) ||
				                       x.BleedStatus == BleedStatus.TraumaControlled &&
				                       x.CanBeTreated(type) != Difficulty.Impossible,
				_ => afterBinding.Contains(x) || x.CanBeTreated(type) != Difficulty.Impossible
			});

		// Match each application to a remaining use. If the only closing kit
		// was provisionally assigned to binding, try moving that binding to
		// a different dressing before reporting a shortage.
		bool Allocate(TreatmentType type, HashSet<long> visited)
		{
			foreach (var (item, treatment) in supplies)
			{
				if ((!treatment.IsTreatmentType(type) &&
				     (type != TreatmentType.Clean || !treatment.IsTreatmentType(TreatmentType.Antiseptic))) ||
				    !visited.Add(item.Id))
				{
					continue;
				}

				if (!allocated.TryGetValue(item.Id, out var uses))
				{
					uses = [];
					allocated.Add(item.Id, uses);
				}

				if (treatment.UsesRemaining < 0 || uses.Count < treatment.UsesRemaining)
				{
					uses.Add(type);
					chosen.Add(item);
					return true;
				}

				for (var i = 0; i < uses.Count; i++)
				{
					if (uses[i] != type && Allocate(uses[i], visited))
					{
						uses[i] = type;
						return true;
					}
				}
			}

			return false;
		}

		bool Choose(int count, TreatmentType type)
		{
			for (var i = 0; i < count; i++)
			{
				if (!Allocate(type, []))
				{
					return false;
				}
			}

			return true;
		}

		bool Equipment(IHospitalService definition)
		{
			var used = new HashSet<long>();
			foreach (var requirement in definition.RequiredEquipment)
			{
				var matches = available.Where(x => !used.Contains(x.Id) && MatchesSelector(x, requirement.Selector))
					.Take(requirement.Quantity)
					.ToList();
				if (matches.Count != requirement.Quantity)
				{
					return false;
				}

				used.UnionWith(matches.Select(x => x.Id));
				chosen.AddRange(matches);
			}

			return true;
		}

		if (!Equipment(service))
		{
			reason = $"missing required equipment for {service.Name}";
			return false;
		}

		foreach (var component in components)
		{
			bool stocked;
			switch (component.ServiceType)
			{
				case HospitalServiceType.Binding when Units(TreatmentType.Trauma) is > 0 and var bind:
					stocked = Choose(bind, TreatmentType.Trauma);
					break;
				case HospitalServiceType.WoundClosing when Units(TreatmentType.Close) is > 0 and var close:
					stocked = Choose(close, TreatmentType.Close);
					break;
				case HospitalServiceType.WoundCleaning:
					var regular = Units(TreatmentType.Clean);
					var antisepticOnly = wounds.Count(x => !afterBinding.Contains(x) &&
						x.CanBeTreated(TreatmentType.Clean) == Difficulty.Impossible &&
						x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible);
					if (regular + antisepticOnly == 0)
					{
						continue;
					}

					stocked = Choose(antisepticOnly, TreatmentType.Antiseptic) &&
					          Choose(regular, TreatmentType.Clean);
					break;
				case HospitalServiceType.WoundTending:
					var tend = Units(TreatmentType.Tend);
					var anti = wounds.Count(x => x.CanBeTreated(TreatmentType.AntiInflammatory) != Difficulty.Impossible ||
					                             afterBinding.Contains(x) && x.CurrentPain > 0.0);
					if (tend + anti == 0)
					{
						continue;
					}

					stocked = Choose(tend, TreatmentType.Tend) && Choose(anti, TreatmentType.AntiInflammatory);
					break;
				case HospitalServiceType.BoneRelocation when phase is not null || patient is null ||
				                                             patient.Wounds.Any(x => x.CanBeTreated(TreatmentType.Relocation) != Difficulty.Impossible):
					stocked = true;
					break;
				default:
					continue;
			}

			if (!stocked || !Equipment(component))
			{
				reason = $"missing treatment supplies or required equipment for {component.ServiceType.DescribeEnum(true)}";
				return false;
			}
		}

		if (phase is null && patient is not null &&
		    HospitalMedicalServiceRunner.NeedsCombinedTransfusion(hospital, service.ServiceType, patient))
		{
			if (!Equipment(HospitalBloodSupplies.Definition(hospital, service)) ||
			    !TryFindImplicitBloodSupplyItems(available, hospital, service, patient, out var blood))
			{
				reason = "missing compatible IV supplies for combined treatment";
				return false;
			}

			chosen.AddRange(blood);
		}

		if (plannedUses is not null)
		{
			foreach (var (id, uses) in allocated)
			{
				plannedUses.Add(id, uses);
			}
		}

		selected = chosen.DistinctBy(x => x.Id).ToList();
		reason = string.Empty;
		return true;
	}

	internal static bool RequiredBy(IHospitalService service, IGameItem item) =>
		service.RequiredEquipment.Any(x => MatchesSelector(item, x.Selector));

	internal static bool TrySelectBloodSupplies(IHospital hospital, IHospitalService service, ICharacter? patient,
		IReadOnlyCollection<IGameItem> available, out IReadOnlyCollection<IGameItem> selected, string? ivSite = null)
	{
		selected = [];
		if (!TryFindImplicitBloodSupplyItems(available, hospital, service, patient, out var blood, ivSite))
		{
			return false;
		}

		return TryIncludeEquipment(service, blood, available, out selected);
	}

	internal static bool TrySelectAnaesthesiaSupplies(IHospitalService service, ICharacter? patient,
		IReadOnlyCollection<IGameItem> available, out IReadOnlyCollection<IGameItem> selected, out string reason)
	{
		selected = [];
		if (!HospitalAnaesthesiaSupplies.TrySelect(service, patient, available, out var supplies, out reason))
		{
			return false;
		}

		if (!TryIncludeEquipment(service, supplies!.Stock(), available.Where(HospitalIvEquipment.Free), out selected))
		{
			reason = "The IV circuit is available, but the configured surgical equipment is missing.";
			return false;
		}

		return true;
	}

	private static bool TryIncludeEquipment(IHospitalService service, IEnumerable<IGameItem> circuit,
		IEnumerable<IGameItem> available, out IReadOnlyCollection<IGameItem> selected)
	{
		selected = [];
		// A required drip may also be the working drip. Prefer the actual
		// circuit when matching explicit selectors so we do not fetch a spare.
		var candidates = circuit.Concat(available).DistinctBy(x => x.Id).ToList();
		var equipment = new List<IGameItem>();
		foreach (var requirement in service.RequiredEquipment)
		{
			var matches = candidates.Where(x => MatchesSelector(x, requirement.Selector))
				.Take(requirement.Quantity).ToList();
			if (matches.Count != requirement.Quantity)
			{
				return false;
			}

			equipment.AddRange(matches);
			candidates.RemoveAll(x => matches.Contains(x));
		}

		selected = circuit.Concat(equipment).DistinctBy(x => x.Id).ToList();
		return true;
	}

	internal static bool TryFindStagedSupplyBundle(IEmploymentTaskContext context, ICharacter employee,
		IHospital hospital, IHospitalService service, ICharacter? patient, IRoom theatre,
		out IRoom source, out IReadOnlyCollection<(IGameItem Item, IRoom Source)> items, out string reason,
		string? ivSite = null)
	{
		source = null!;
		items = [];
		var staged = (theatre.GameItems ?? []).Concat(context.AvailableItems(theatre))
			.SelectMany(DeepItemsOrSelf).DistinctBy(x => x.Id).ToList();
		var stagedIds = staged.Select(x => x.Id).ToHashSet();
		reason = "no hospital supply room can supply the missing treatment stock";
		foreach (var room in hospital.SupplyRooms)
		{
			var available = staged.Concat(context.AvailableItems(room).SelectMany(DeepItemsOrSelf))
				.DistinctBy(x => x.Id).ToList();
			IReadOnlyCollection<IGameItem> bundle;
			if (HospitalBloodSupplies.IsBloodService(service))
			{
				if (!TrySelectBloodSupplies(hospital, service, patient, available, out bundle, ivSite))
				{
					reason = "the supply room and theatre lack a complete set of usable IV supplies";
					continue;
				}
			}
			else if (HospitalAnaesthesiaSupplies.Required(service, patient))
			{
				if (!TrySelectAnaesthesiaSupplies(service, patient, available, out bundle, out reason))
				{
					continue;
				}
			}
			else if (!TrySelectCombinedSupplies(hospital, service, patient, available, out bundle, out reason))
			{
				continue;
			}

			if (!context.CanPath(employee, room) || !context.CanPath(employee, theatre))
			{
				reason = "no available supply employee can reach a suitable hospital supply room and treatment location";
				continue;
			}

			source = room;
			items = bundle.Where(x => !stagedIds.Contains(x.Id)).Select(x => (x, room)).ToList();
			return true;
		}

		return false;
	}
}
