#nullable enable

using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.Health;
using MudSharp.Health.Wounds;
using MudSharp.Magic;
using NativeBody = MudSharp.Body.Implementations.Body;

namespace MudSharp.Body;

/// <summary>
/// An adapter only for skeletal remains. Keep all equipment in place if any attachment
/// cannot be detached and restored without invoking arbitrary callbacks.
/// </summary>
internal sealed class RemainsEquipment
{
	private readonly NativeBody _body;
	private readonly IImplant[] _implants;
	private readonly IProsthetic[] _prosthetics;
	private readonly (IWound Wound, IGameItem Item)[] _lodged;
	private readonly IGameItem[] _direct;

	internal RemainsEquipment(IBody body)
	{
		if (body is not NativeBody native || !body.Actor.State.HasFlag(CharacterState.Dead))
			throw new InventoryHold("Unresolved dead body.");
		_body = native;
		_direct = body.DirectItems.ToArray();
		_implants = body.Implants.ToArray();
		_prosthetics = body.Prosthetics.ToArray();
		_lodged = body.Wounds.Where(x => x.Lodged is not null).Select(x => (x, x.Lodged!)).ToArray();
		if (_implants.Any(x => !ReferenceEquals(x.InstalledBody, body) || !SupportedImplant(x)) ||
		    _prosthetics.Any(x => x.GetType() != typeof(ProstheticGameItemComponent) || !ReferenceEquals(x.InstalledBody, body)) ||
		    _lodged.Any(x => !SupportedWound(x.Wound) || !ComponentItemTransfer.IsDetached(x.Item) ||
		                     !ReferenceEquals(x.Wound.Parent, body.Actor) && !ReferenceEquals(x.Wound.Parent, body)))
			throw new InventoryHold("Unresolved, connected or powered body attachment.");
	}

	private static bool SupportedImplant(IImplant implant) =>
		implant.GetType() == typeof(CannulaGameItemComponent) && implant is CannulaGameItemComponent { CanDetachFromRemains: true } ||
		implant is ImplantBaseGameItemComponent { CanDetachFromRemains: true } &&
		(implant.GetType() == typeof(ImplantBaseGameItemComponent) ||
		 implant.GetType() == typeof(ImplantOrganGameItemComponent) ||
		 implant.GetType() == typeof(ImplantTraitChangerGameItemComponent));

	private static bool SupportedWound(IWound wound) =>
		wound is ILateInitialisingItem { IdHasBeenRegistered: true } && wound.Id > 0 &&
		(wound.GetType() == typeof(SimpleWound) || wound.GetType() == typeof(SimpleOrganicWound) ||
		 wound.GetType() == typeof(RobotWound) || wound.GetType() == typeof(HealingSimpleWound));

	internal void Validate(FuturemudDatabaseContext db, IGameItem[] roots, IGameItem[] graph)
	{
		var bodyId = _body.Id;
		var ids = graph.Select(x => x.Id).ToArray();
		var expected = _direct.Concat(_implants.Select(x => x.Parent)).Concat(_prosthetics.Select(x => x.Parent))
			.Concat(_lodged.Select(x => x.Item)).ToArray();
		if (expected.Length == 0 || expected.Length != roots.Length ||
		    !new HashSet<IGameItem>(roots, ReferenceEqualityComparer.Instance).SetEquals(expected) ||
		    _direct.Any(x => !ReferenceEquals(x.InInventoryOf, _body)) ||
		    graph.Any(x => x is not GameItem { HasMaintenanceHold: false } || x.Destroyed ||
		                   x.SpellCreationOrigin is not null || ComponentItemTransfer.DirectLocationOf(x) is not null ||
		                   x.InInventoryOf is { } holder && !ReferenceEquals(holder, _body) ||
		                   x.Gameworld.Items.Get(x.Id) is { } other && !ReferenceEquals(other, x)))
			throw new InventoryHold("Unresolved equipment custody.");

		var claims = ProcessItemClaims.Exclude(db, ids);
		if (claims.Incomplete || claims.Protected > 0)
			throw new InventoryHold("Craft or auction custody could not be excluded.");

		// The exact kind of each direct claim must match, including the wound ID. A second
		// body's claim or a persisted child outside the captured graph vetoes the entire move.
		var inventory = db.BodiesGameItems.Where(x => x.BodyId == bodyId || ids.Contains(x.GameItemId))
			.Select(x => new { x.BodyId, x.GameItemId }).ToArray();
		var implants = db.BodiesImplants.Where(x => x.BodyId == bodyId || ids.Contains(x.ImplantId))
			.Select(x => new { x.BodyId, x.ImplantId }).ToArray();
		var prosthetics = db.BodiesProsthetics.Where(x => x.BodyId == bodyId || ids.Contains(x.ProstheticId))
			.Select(x => new { x.BodyId, x.ProstheticId }).ToArray();
		var wounds = db.Wounds.Where(x => x.LodgedItemId != null && (x.BodyId == bodyId || ids.Contains(x.LodgedItemId.Value)))
			.Select(x => new { x.Id, x.BodyId, x.GameItemId, x.LodgedItemId }).ToArray();
		if (inventory.Length != _direct.Length || implants.Length != _implants.Length ||
		    prosthetics.Length != _prosthetics.Length || wounds.Length != _lodged.Length ||
		    inventory.Any(x => x.BodyId != bodyId || !_direct.Any(y => y.Id == x.GameItemId)) ||
		    implants.Any(x => x.BodyId != bodyId || !_implants.Any(y => y.Parent.Id == x.ImplantId)) ||
		    prosthetics.Any(x => x.BodyId != bodyId || !_prosthetics.Any(y => y.Parent.Id == x.ProstheticId)) ||
		    wounds.Any(x => x.BodyId != bodyId || x.GameItemId is not null ||
		                    !_lodged.Any(y => y.Wound.Id == x.Id && y.Item.Id == x.LodgedItemId)) ||
		    db.MagicSpellOwnedEntities.Any(x => x.Kind == (int)SpellOwnedEntityKind.Body && x.EntityId == bodyId ||
		                                         x.Kind == (int)SpellOwnedEntityKind.GameItem && ids.Contains(x.EntityId)))
			throw new InventoryHold("Conflicting saved body claims.");
		var saved = db.GameItems.Where(x => ids.Contains(x.Id) && x.NativeDeletionStage == null &&
				!x.RoomsGameItems.Any() && !x.InverseContainer.Any(y => !ids.Contains(y.Id)))
			.Select(x => new { x.Id, x.ContainerId }).ToDictionary(x => x.Id);
		if (graph.Any(x => !saved.TryGetValue(x.Id, out var row) || row.ContainerId != x.ContainedIn?.Id))
			throw new InventoryHold("Equipment moved, missing or already being deleted.");
	}

	internal bool Detach(FuturemudDatabaseContext db, IGameItem item)
	{
		if (_implants.FirstOrDefault(x => ReferenceEquals(x.Parent, item)) is { } implant)
			_body.RemoveImplant(implant);
		else if (_prosthetics.FirstOrDefault(x => ReferenceEquals(x.Parent, item)) is { } prosthetic)
			_body.DetachDeadProsthetic(prosthetic);
		else if (_lodged.FirstOrDefault(x => ReferenceEquals(x.Item, item)).Wound is { } wound)
		{
			// Discharge this single reference without deleting or rewriting the injury.
			var row = db.Wounds.Find(wound.Id)!;
			if (!ReferenceEquals(wound.Lodged, item) || row.LodgedItemId != item.Id)
				throw new InvalidOperationException("The lodged item changed during transfer.");
			row.LodgedItemId = null;
			wound.Lodged = null;
		}
		else return false;

		if (!ComponentItemTransfer.IsDetached(item) || ComponentItemTransfer.HasDirectBodyCustody(item))
			throw new InvalidOperationException("The native item was not detached.");
		return true;
	}

	internal void Restore()
	{
		foreach (var part in _prosthetics) part.InstallProsthetic(_body);
		foreach (var implant in _implants.OfType<CannulaGameItemComponent>()) implant.InstallImplant(_body);
		foreach (var (wound, item) in _lodged) wound.Lodged = item;
	}

	internal bool IsRestored(IGameItem item) =>
		_lodged.Any(x => ReferenceEquals(x.Item, item) && ReferenceEquals(x.Wound.Lodged, item));

	internal void Complete()
	{
		if (_prosthetics.Length == 0) return;
		_body.RecalculatePartsAndOrgans();
		_body.ReevaluateLimbAndPartDamageEffects();
		_body.RecalculateItemHelpers();
	}
}
