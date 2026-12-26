#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Combat.Simulation;
using MudSharp.Database;
using MudSharp.Effects.Concrete.SpellEffects;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Health;
using MudSharp.Health.Infections;
using MudSharp.Health.Wounds;

namespace MudSharp.Body.Implementations;

public partial class Body
{
	public IEnumerable<IInfection> PartInfections => _partInfections;

	internal void LoadInfections(ICollection<Models.Infection> rows)
	{
		if (rows.Count == 0 || !HealthStrategySupportsOrganicTrauma())
		{
			return;
		}

		// Resolve a body's complete set once, after its severed roots, organs and wounds have loaded.
		var parts = Bodyparts.Concat(Organs).Concat(Bones).DistinctBy(x => x.Id).ToDictionary(x => x.Id);
		var wounds = _wounds.ToDictionary(x => x.Id);
		foreach (var row in rows.OrderBy(x => x.Id))
		{
			if (row.OwnerId != Id || row.SeveredItemId.HasValue)
			{
				continue;
			}

			var wound = row.WoundId is { } woundId ? wounds.GetValueOrDefault(woundId) : null;
			if (wound is not null &&
			    (wound is not (SimpleOrganicWound or BoneFracture) || wound.DamageType == DamageType.Necrotic))
			{
				continue;
			}

			var part = row.BodypartId is { } partId ? parts.GetValueOrDefault(partId) : null;
			if (Infection.LoadInfection(row, this, wound, part) is not Infection infection)
			{
				continue;
			}

			if (wound is not null)
			{
				wound.Infection = infection;
				continue;
			}

			AttachPartInfection(infection);
		}
	}

	// Called after anatomy has been recalculated. A shared organ still on the body stays active.
	internal void DetachInfections(IGameItem item, IReadOnlySet<IBodypart> removedParts, IReadOnlyCollection<IWound> removedWounds)
	{
		var local = _partInfections
			.Where(x => x.Bodypart is { } part && removedParts.Contains(part))
			.ToList();
		if (local.Count == 0 && removedWounds.All(x => x.Infection is null))
		{
			return;
		}

		if (CanPersistTransfer(item))
		{
			// A sever can happen in the same tick as exposure. Publish any pending identities
			// and current infection state before changing custody.
			Gameworld.SaveManager.Flush();
			if (local.Count > 0)
			{
				var itemId = item.Id;
				var targets = local.ToDictionary(x => x.Id, x => x.Bodypart.Id);
				var ids = targets.Keys.ToArray();
				using (new FMDB())
				{
					var rows = FMDB.Context.Infections
						.Where(x => x.OwnerId == Id && x.WoundId == null && x.SeveredItemId == null && ids.Contains(x.Id))
						.ToList();
					if (itemId <= 0 || rows.Count != local.Count || rows.Any(x => x.BodypartId != targets[x.Id]))
					{
						throw new InvalidOperationException("Could not confirm all infection identities during severing.");
					}

					foreach (var row in rows)
					{
						row.SeveredItemId = itemId;
					}

					FMDB.Context.SaveChanges();
				}
			}
		}

		foreach (var infection in local)
		{
			RemoveInfection(infection);
		}

		// A wound already has a durable link to its item. Avoid a second ownership link.
		foreach (var wound in removedWounds.Where(x => x.Infection is not null))
		{
			wound.Infection = null;
		}
	}

	private bool CanPersistTransfer(IGameItem item) =>
		!GetNoSave() && CombatSimulationRuntimeScope.Current is null && !FMDB.WritesAreSuppressed &&
		(item is not ILateInitialisingItem late || !late.GetNoSave());

	// Check the actual anatomy that will result from surgery before moving wounds, gear or tattoos.
	// A missing target must not turn into a whole-body effect or be lost when the item is consumed.
	internal bool CanRestoreSeveredInfections(ISeveredBodypart item)
	{
		if (item.Parent.Deleted)
		{
			return false;
		}

		if (!CanPersistTransfer(item.Parent))
		{
			return true;
		}

		var wounds = item.RootPart is IOrganProto ? [] : item.Wounds.ToList();
		using (new FMDB())
		{
			var rows = SeveredInfectionRows(item.Parent.Id, wounds);
			if (rows.Count == 0)
			{
				return true;
			}

			var restoredRoots = item.Organs.Cast<IBodypart>().Concat(item.Bones).Append(item.RootPart);
			var (parts, organs, bones) = CalculateAnatomy(_severedRoots.Except(restoredRoots));
			return CanAttachInfections(item, wounds, rows, parts.Concat(organs).Concat(bones), true);
		}
	}

	private static List<Models.Infection> SeveredInfectionRows(long itemId, IReadOnlyCollection<IWound> wounds)
	{
		var woundIds = wounds.Select(x => x.Id).ToArray();
		return FMDB.Context.Infections
			.Include(x => x.Wound)
			.Where(x => x.SeveredItemId == itemId ||
			            x.WoundId.HasValue && (woundIds.Contains(x.WoundId.Value) || x.Wound.GameItemId == itemId))
			.ToList();
	}

	private bool CanAttachInfections(ISeveredBodypart item, IReadOnlyCollection<IWound> wounds,
		IEnumerable<Models.Infection> rows, IEnumerable<IBodypart> anatomy, bool beforeSurgery)
	{
		if (item.Parent.Id <= 0 || item.OriginalBodyId <= 0 || !HealthStrategySupportsOrganicTrauma())
		{
			return false;
		}

		var parts = anatomy.Select(x => x.Id).ToHashSet();
		var seenWounds = new HashSet<long>();
		foreach (var row in rows)
		{
			if (row.OwnerId != item.OriginalBodyId || row.BodypartId is not { } partId || !parts.Contains(partId) ||
			    !Enum.IsDefined((InfectionType)row.InfectionType) || (InfectionType)row.InfectionType == InfectionType.Configured)
			{
				return false;
			}

			if (row.WoundId is not { } woundId)
			{
				if (row.SeveredItemId != item.Parent.Id)
				{
					return false;
				}

				continue;
			}

			var wound = wounds.FirstOrDefault(x => x.Id == woundId);
			if (row.SeveredItemId.HasValue || !seenWounds.Add(woundId) || row.Wound is null ||
			    wound is not (SimpleOrganicWound or BoneFracture) || wound.DamageType == DamageType.Necrotic ||
			    wound.Infection is not null || wound.Bodypart?.Id != partId || row.Wound.BodypartProtoId != partId ||
			    row.Wound.GameItemId != (beforeSurgery ? item.Parent.Id : (long?)null) ||
			    row.Wound.BodyId != (beforeSurgery ? null : (long?)Id) ||
			    !beforeSurgery && !_wounds.Contains(wound))
			{
				return false;
			}
		}

		return true;
	}

	internal void RestoreSeveredInfections(ISeveredBodypart item, IReadOnlyCollection<IWound> wounds)
	{
		if (!CanPersistTransfer(item.Parent) || item.Parent.Deleted)
		{
			return;
		}

		List<Models.Infection> rows;
		using (new FMDB())
		{
			rows = SeveredInfectionRows(item.Parent.Id, wounds);
			rows.RemoveAll(row => !row.SeveredItemId.HasValue && row.OwnerId == Id &&
			                      wounds.Any(w => w.Id == row.WoundId && w.Infection?.Id == row.Id));
			if (rows.Count == 0)
			{
				return;
			}

			if (!CanAttachInfections(item, wounds, rows, Bodyparts.Concat(Organs).Concat(Bones), false))
			{
				throw new InvalidOperationException("Infection ownership or anatomy does not match the severed item.");
			}

			foreach (var row in rows)
			{
				row.OwnerId = Id;
				row.SeveredItemId = null;
			}

			// Release the item FK before surgery consumes the item, including after a restart.
			FMDB.Context.SaveChanges();
		}

		LoadInfections(rows);
	}

	public void AddInfection(IInfection infection)
	{
		ArgumentNullException.ThrowIfNull(infection);
		if (infection.Wound is not null || !HealthStrategySupportsOrganicTrauma() ||
		    infection is Infection native && !ReferenceEquals(native.Owner, this) ||
		    _partInfections.Any(x => ReferenceEquals(x, infection)))
		{
			return;
		}

		if (infection.Bodypart is { } part &&
		    (!Bodyparts.Contains(part) && !Organs.Contains(part) && !Bones.Contains(part) ||
		     _partInfections.Any(x => x.Bodypart == part && x.InfectionType == infection.InfectionType)))
		{
			return;
		}

		AttachPartInfection(infection);
	}

	// Only new exposures go through AddInfection's duplicate check. Restores and simulation
	// copies must retain distinct sources, even when their type and location coincide.
	private void AttachPartInfection(IInfection infection)
	{
		_partInfections.Add(infection);
		(infection as Infection)?.Activate();
	}

	internal static void CurePartInfections(IBody body, IReadOnlyCollection<IInfection> infections)
	{
		if (infections.Count == 0)
		{
			return;
		}

		// A disease child persists its exact infection ID on the spell parent. Let its native
		// removal release that identity first so a later load cannot recreate a cured illness.
		var targets = infections.ToHashSet<IInfection>(ReferenceEqualityComparer.Instance);
		var actor = body.Actor;
		foreach (var effect in actor.EffectsOfType<SpellDiseaseEffect>()
			         .Where(x => x.AppliedInfection is { } applied && targets.Contains(applied))
			         .ToArray())
		{
			actor.RemoveEffect(effect, true);
		}

		foreach (var infection in body.PartInfections.Where(targets.Contains).ToArray())
		{
			body.RemoveInfection(infection);
			infection.Delete();
		}
	}

	public void RemoveInfection(IInfection infection)
	{
		if (_partInfections.Remove(infection))
		{
			(infection as Infection)?.Suspend();
		}
	}
}
