#nullable enable
using System.Text.Json.Serialization;
using MudSharp.Construction;
using MudSharp.GameItems;
using MudSharp.RPG.Law;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private sealed record InventoryTransfer(
		[property: JsonPropertyName("tool")] string Tool,
		[property: JsonPropertyName("target")] string Target,
		[property: JsonPropertyName("destination")] string? Destination);

	private readonly List<InventoryTransfer> _transfers = [];
	private readonly List<object> _blockedGifts = [];
	private SpatialLocation? _transferSite;

	private void ObserveTransfers()
	{
		if (_npc.Combat is not null || _npc.Movement is not null || !CanControlHere()) return;
		foreach (var tool in _ai.EmbodiedTools.Where(x => x is "put" or "give" or "drop"))
		{
			if (_routine && !_ai.Thinking.RoutineTools.Contains(tool)) continue;
			_transferSite ??= RouteSpatialService.Instance.GetEffectiveLocation(_npc);
			var options = from source in _targets.Values
			              where source.Kind == "item" && source.Context == "held"
			              from destination in TransferDestinations(tool)
			              select (source, destination);
			var offered = 0;
			foreach (var (source, destination) in options)
			{
				if (TransferRefusal(tool, (IGameItem)source.Entity, destination) is { } reason)
				{
					if (_preview && _transferExclusions.Count < 12)
						_transferExclusions.Add($"{tool} {source.Name}{(destination is null ? "" : $" to {destination.Name}")}: {Bound(reason)}");
					if (tool == "give" && destination is not null && ReferenceEquals(destination.Entity, _speaker) &&
					    _blockedGifts.Count < 4)
						_blockedGifts.Add(new { held_by_you = source.Handle, recipient = destination.Handle, reason = Bound(reason) });
					continue;
				}
				_transfers.Add(new InventoryTransfer(tool, source.Handle, destination?.Handle));
				if (++offered == 16) break;
			}
		}
	}

	internal IReadOnlyList<string> TransferExclusions => _transferExclusions;
	private readonly List<string> _transferExclusions = [];

	private IEnumerable<Target?> TransferDestinations(string tool)
	{
		if (tool == "put") return _targets.Values.Where(x => x.Kind == "item" && ((IGameItem)x.Entity).GetItemType<IContainer>() is not null);
		if (tool == "give") return _targets.Values.Where(x => x.Kind == "character");
		return [null];
	}

	private IEnumerable<string> TransferTargets(string tool) => _transfers
		.Where(x => x.Tool == tool && _ai.Transfers.AllowsItem((IGameItem)_targets[x.Target].Entity) &&
			_ai.Transfers.AllowsDestination(_npc, _speaker, tool, x.Destination is null ? null : _targets[x.Destination].Entity))
		.Select(x => x.Target).Distinct(StringComparer.Ordinal);

	private string? TransferRefusal(string tool, IGameItem item, Target? destination)
	{
		if (_transferSite != RouteSpatialService.Instance.GetEffectiveLocation(_npc) || _npc.Movement is not null ||
		    _npc.Combat is not null || item.Deleted || item.Destroyed || !_npc.CanSee(item) ||
		    !ReferenceEquals(item.InInventoryOf, _npc.Body) || !_npc.Body.ItemsInHands.Contains(item))
			return "You are no longer free to transfer that held item here.";
		if (!_ai.Transfers.AllowsItem(item)) return "You must keep that possession.";
		if (!_ai.Transfers.AllowsDestination(_npc, _speaker, tool, destination?.Entity))
			return "You may not leave it there or hand it to this person.";
		switch (tool)
		{
			case "drop":
				return _npc.Body.CanDrop(item, 0) ? null : (_npc.Body.WhyCannotDrop(item, 0) ?? "The item cannot be dropped.");
			case "give" when destination?.Entity is ICharacter recipient && destination.Kind == "character":
				if (recipient == _npc || !StillPerceivable(destination) || !_npc.ColocatedWith(recipient) ||
				    recipient.Movement is not null || recipient.State.IsDead() || recipient.State.HasFlag(CharacterState.Stasis) ||
				    recipient.Combat is not null && !recipient.IsAlly(_npc))
					return "The recipient is no longer available for a handoff here.";
				return _npc.Body.CanGive(item, recipient.Body) ? null : (_npc.Body.WhyCannotGive(item, recipient.Body) ?? "The recipient cannot accept that item.");
			case "put" when destination?.Entity is IGameItem container:
				if (container == item || container.Deleted || container.Destroyed || container.ContainedIn is not null ||
				    container.InInventoryOf is not null && !ReferenceEquals(container.InInventoryOf, _npc.Body) ||
				    !(container.Location == _npc.Location && container.RoomLayer == _npc.RoomLayer || _npc.Body.ExternalItems.Contains(container)) ||
				    !_npc.CanSee(container) || container.GetItemType<IContainer>() is null || container.IsItemType<ICorpse>() ||
				    container.GetItemType<IOpenable>()?.IsOpen == false || !_npc.CanManipulateItem(container).Truth)
					return "That container must be open and within reach.";
				return _npc.Body.CanPut(item, container, null, 0, false) ? null : (_npc.Body.WhyCannotPut(item, container, null, 0, false) ?? "The container cannot accept that item.");
			default:
				return "Choose a destination offered for this item.";
		}
	}

	private NpcToolOutcome TransferItem(string tool, string sourceHandle, string destinationHandle)
	{
		var choice = new InventoryTransfer(tool, sourceHandle, tool == "drop" ? null : destinationHandle);
		var item = (IGameItem)_targets[sourceHandle].Entity;
		if (!_transfers.Contains(choice) || tool == "drop" && destinationHandle.Length != 0)
		{
			if (tool != "give") return NpcToolOutcome.Refused("That combination was not offered in this observation.");
			// A different bystander can make give available even when this recipient has
			// full hands. Explain the native refusal without authorising an unlisted pair.
			var refusal = _targets.TryGetValue(destinationHandle, out var candidate) && candidate.Kind == "character"
				? TransferRefusal(tool, item, candidate)
				: null;
			return NpcToolOutcome.Refused($"No handover. {Bound(refusal ?? "This recipient was not offered for this item.")} Do not substitute a bystander or retry until something changes.");
		}
		var destination = choice.Destination is null ? null : _targets[choice.Destination];
		var body = _npc.Body;
		bool StillAuthorised() => ReferenceEquals(_npc.Body, body) && _npc.Movement is null &&
			_transferSite == RouteSpatialService.Instance.GetEffectiveLocation(_npc) &&
			NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, tool, _routine) &&
			(CommandExecutionScope.HasCommitted || !item.Deleted && !item.Destroyed && _ai.Transfers.AllowsItem(item) &&
				_ai.Transfers.AllowsDestination(_npc, _speaker, tool, destination?.Entity) &&
				ReferenceEquals(item.InInventoryOf, body) && body.ItemsInHands.Contains(item) && _npc.CanSee(item)) &&
			(destination is null || StillPerceivable(destination) &&
				(destination.Entity is not ICharacter other || _npc.ColocatedWith(other) && other.Movement is null &&
				 !other.State.IsDead() && !other.State.HasFlag(CharacterState.Stasis) && (other.Combat is null || other.IsAlly(_npc))));
		using var execution = CommandExecutionScope.EnterIndependentPhysicalOperation(_npc, StillAuthorised);
		if (!CommandExecutionScope.TryContinue(_npc)) return NpcToolOutcome.Refused("The participants or your authority changed.");
		if (TransferRefusal(tool, item, destination) is { } reason) return NpcToolOutcome.Refused(Bound(reason));
		var name = Bound(item.HowSeen(_npc, colour: false));
		if (!CommandExecutionScope.TryContinue(_npc)) return NpcToolOutcome.Refused("The participants or your authority changed.");
		switch (tool)
		{
			case "give":
				var recipient = (ICharacter)destination!.Entity;
				return _npc.Body.GiveWithoutMerge(item, recipient.Body) is not null
					? NpcToolOutcome.Delivered(recipient, $"You handed {name} to {Bound(destination.Name)}.")
					: NpcToolOutcome.Refused("The native handoff did not complete.");
			case "put":
				var container = (IGameItem)destination!.Entity;
				return _npc.Body.Put(item, container, null, 0, null, false, false, null!) is not null
					? NpcToolOutcome.Success($"You put {name} in {Bound(destination.Name)}.")
					: NpcToolOutcome.Refused("The native placement did not complete.");
			default:
				if (CrimeExtensions.HandleCrimesAndLawfulActing(_npc, CrimeTypes.Littering, null, item))
					return NpcToolOutcome.Refused("Your lawful-action setting prevented the drop.");
				if (!CommandExecutionScope.TryContinue(_npc)) return NpcToolOutcome.Refused("The participants or your authority changed.");
				var room = _npc.Location;
				var layer = _npc.RoomLayer;
				_npc.Body.Drop(item, newStack: true);
				return ReferenceEquals(item.Location, room) && item.RoomLayer == layer && item.InInventoryOf is null && item.ContainedIn is null
					? NpcToolOutcome.Success($"You set down {name}.")
					: NpcToolOutcome.Refused("The item did not come to rest here.");
		}
	}
}
