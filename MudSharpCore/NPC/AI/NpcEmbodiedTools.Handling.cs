#nullable enable
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private static IEnumerable<NpcCapability> HandlingCapabilities()
	{
		static NpcCapability Handle(string name, string group, string description) =>
			Native(name, group, description, NpcToolEffect.World,
				(v, a) => v.HandleObject(name, a.Target), targets: v => v.HandlingTargets(name));

		yield return Native("fill", "objects",
			"Fill an empty open vessel in your hands from a reachable open source, up to capacity. Choose a single handle from fill_options. The appearance does not guarantee safe drinking.",
			NpcToolEffect.World, (v, a) => v.Fill(a.Target), targets: v => v.FillTargets());
		yield return Handle("open", "objects", "Try to open a visible item or a door on an offered exit. A lock may prevent this.");
		yield return Handle("close", "objects", "Close an open item or door. Contents stay inside. This does not lock it.");
		yield return Handle("knock", "objects", "Knock on the closed door on this exit. Others may hear the knock. Stay here.");
		yield return Handle("unlock", "objects", "Try one engaged lock on this item or exit using normal access or a key already in hand. This does not open it.");
		yield return Handle("lock", "objects", "Try one lock on this closed item or exit using normal access or a key already in hand.");
		yield return Handle("wear", "equipment", "Try to wear a garment you hold using its normal wear profile. Check what you are wearing afterwards.");
		yield return Handle("remove", "equipment", "Take off one of your own outer garments into your hands. You need a free hand.");
		yield return Handle("light", "equipment", "Try to light a reachable lamp or similar light source. No additional ignition item is supplied.");
		yield return Handle("extinguish", "equipment", "Put out a reachable lit lamp or similar light source.");
	}

	// Prevent a replacement door, changed attachment or newly acquired key from
	// being substituted for the object the NPC considered in its original scene.
	private sealed record HandlingChoice(Target Target, IGameItem Item, IGameItemComponent Component);
	private readonly Dictionary<string, List<HandlingChoice>> _handling = new(StringComparer.Ordinal);
	private IKey[] _heldKeys = [];
	private bool HandlingGranted => Grants("open") || Grants("close") || Grants("knock") ||
		Grants("lock") || Grants("unlock") || HasGroup("equipment");

	private bool FreeToAct(string command, bool noHide = false, string? blocker = "general") =>
		FreeToAct(_npc, command, noHide, blocker);

	private static bool FreeToAct(ICharacter actor, string command, bool noHide = false, string? blocker = "general") =>
		actor.Movement is null && actor.Combat is null &&
		(!noHide || !actor.AffectedBy<IHideEffect>()) &&
		!actor.EffectsOfType<ICommandDelay>().Any(x => x.IsDelayed(command)) &&
		(blocker is null || !actor.CombinedEffectsOfType<IEffect>().Any(e => e.IsBlockingEffect(blocker)));

	private bool StillInPlace(Target target, IGameItem item)
	{
		if (item.Deleted || item.Destroyed || !StillPerceivable(target) || !_npc.CanSee(item)) return false;
		if (target.Entity is IRoomExit exit)
			return ReferenceEquals(exit.Exit.Door?.Parent, item);
		if (!ReferenceEquals(target.Entity, item) || item.ContainedIn is not null) return false;
		return target.Context switch
		{
			"held" => ReferenceEquals(item.InInventoryOf, _npc.Body) && _npc.Body.ItemsInHands.Contains(item),
			"worn" => ReferenceEquals(item.InInventoryOf, _npc.Body) && _npc.Body.WornItems.Contains(item),
			"carried" => ReferenceEquals(item.InInventoryOf, _npc.Body) && _npc.Body.ExternalItems.Contains(item) &&
			             !_npc.Body.ItemsInHands.Contains(item) && !_npc.Body.WornItems.Contains(item),
			"room" => item.InInventoryOf is null && item.Location == _npc.Location && item.RoomLayer == _npc.RoomLayer,
			_ => false
		};
	}

	private void ObserveHandling()
	{
		if (_fight is not null || _npc.Movement is not null) return;
		var locks = Grants("unlock") || Grants("lock");
		if (locks)
			_heldKeys = _targets.Values.Where(t => t is { Kind: "item", Context: "held" } && StillPerceivable(t))
				.Select(t => ((IGameItem)t.Entity).GetItemType<IKey>()).OfType<IKey>().ToArray();
		foreach (var target in _targets.Values)
		{
			var door = (target.Entity as IRoomExit)?.Exit.Door;
			var item = door?.Parent ?? target.Entity as IGameItem;
			if (item is null || !StillInPlace(target, item) || !_npc.CanManipulateItem(item).Truth) continue;

			void Offer(string tool, IGameItemComponent component)
			{
				if (!Grants(tool) || !HandlingAllowed(tool)) return;
				if (!_handling.TryGetValue(tool, out var choices)) _handling[tool] = choices = [];
				choices.Add(new(target, item, component));
			}

			var lid = door ?? item.GetItemType<IOpenable>();
			// Cups and open buckets also implement IOpenable. A visible opening
			// can still be locked, but a lidless vessel has nothing to close.
			if (lid is { IsOpen: false }) Offer("open", lid);
			else if (lid is not null && Grants("close") && lid.CanClose(_npc.Body)) Offer("close", lid);
			if (door is { IsOpen: false }) Offer("knock", door);
			if (locks && lid?.IsOpen != true)
				foreach (var latch in LocksOn(item, door))
					Offer(latch.IsLocked ? "unlock" : "lock", latch);
			if ((Grants("wear") || Grants("remove")) && item.GetItemType<IWearable>() is { } wearable)
			{
				if (target.Context == "held") Offer("wear", wearable);
				if (target.Context == "worn" && _npc.Body.DirectWornItems.Contains(item)) Offer("remove", wearable);
			}
			if ((Grants("light") || Grants("extinguish")) && item.GetItemType<ILightable>() is { } lamp && lamp is IProduceLight)
				Offer(lamp.Lit ? "extinguish" : "light", lamp);
		}
	}

	private bool NoticesLocks => Grants("open") || Grants("lock") || Grants("unlock") || Grants("knock");

	// Describe only what a visible lock establishes. A hidden lock or another
	// restriction can still prevent opening when none of these locks is engaged.
	private string ClosedState(IGameItem item, IDoor? door) =>
		NoticesLocks && LocksOn(item, door).Any(x => x.IsLocked) ? "closed and visibly locked" : "closed";

	private IEnumerable<ILock> LocksOn(IGameItem item, IDoor? door)
	{
		var housing = door ?? item.GetItemType<ILockable>();
		if (housing is not null)
			foreach (var latch in housing.Locks)
				if (ReferenceEquals(latch.Parent, item) || !latch.Parent.Deleted && !latch.Parent.Destroyed && _npc.CanSee(latch.Parent))
					yield return latch;
		if (housing is ILock builtIn) yield return builtIn;
		else if (housing is null && item.GetItemType<ILock>() is { } standalone) yield return standalone;
	}

	private bool HandlingAllowed(string tool) => FreeToAct(tool, tool is "knock" or "lock" or "unlock" or "light" or "extinguish");

	private object? HandlingView() => _handling.Count == 0 ? null :
		_handling.ToDictionary(pair => pair.Key, pair => pair.Value.Select(x => x.Target.Handle).Distinct().ToArray());

	private bool StillOffered(string tool, HandlingChoice choice)
	{
		var (target, item, component) = choice;
		if (!StillInPlace(target, item) || !_npc.CanManipulateItem(item).Truth) return false;
		var door = (target.Entity as IRoomExit)?.Exit.Door;
		var lid = door ?? item.GetItemType<IOpenable>();
		return tool switch
		{
			"open" => ReferenceEquals(lid, component) && !lid!.IsOpen,
			"close" => ReferenceEquals(lid, component) && lid!.IsOpen && lid.CanClose(_npc.Body),
			"knock" => ReferenceEquals(door, component) && !door!.IsOpen,
			"lock" or "unlock" => lid?.IsOpen != true && ((ILock)component).IsLocked == (tool == "unlock") &&
			                     LocksOn(item, door).Any(x => ReferenceEquals(x, component)),
			"wear" or "remove" => ReferenceEquals(item.GetItemType<IWearable>(), component) &&
			                      (tool == "wear" || _npc.Body.DirectWornItems.Contains(item)),
			"light" or "extinguish" => ReferenceEquals(item.GetItemType<ILightable>(), component) &&
			                           ((ILightable)component).Lit == (tool == "extinguish"),
			_ => false
		};
	}

	private IEnumerable<string> HandlingTargets(string tool) =>
		_handling.TryGetValue(tool, out var choices) && HandlingAllowed(tool)
			? choices.Where(c => StillOffered(tool, c)).Select(c => c.Target.Handle).Distinct()
			: [];

	private NpcToolOutcome HandleObject(string tool, string handle)
	{
		bool Authorised() => CanControlHere() && HandlingAllowed(tool) &&
		                     NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, tool, _routine);
		using var scope = CommandExecutionScope.EnterIndependentPhysicalOperation(_npc, Authorised);
		foreach (var choice in _handling[tool].Where(x => x.Target.Handle == handle))
		{
			if (!StillOffered(tool, choice) || !CommandExecutionAuthority.IsCurrent(_npc, false) ||
			    !CommandExecutionScope.TryContinue(_npc)) continue;
			switch (tool)
			{
				case "open": return Open(choice);
				case "close":
					var lid = (IOpenable)choice.Component;
					if (!_npc.Body.CanClose(lid))
						return NpcToolOutcome.Refused(Bound(_npc.Body.WhyCannotClose ?? "You cannot close it."));
					if (!StillOffered(tool, choice) || !CommandExecutionScope.TryContinue(_npc)) break;
					_npc.Body.Close(lid, null!, null!);
					return !lid.IsOpen ? NpcToolOutcome.Success("You closed it.") : NpcToolOutcome.Refused("It remains open.");
				case "knock":
					((IDoor)choice.Component).Knock(_npc);
					return NpcToolOutcome.Success("You knocked on the door. You are still on this side.");
				case "lock" or "unlock":
					if (TurnLock(choice, tool == "lock") is { } result) return result;
					continue;
				case "wear" or "remove":
					return ChangeClothing(choice, tool == "wear");
				case "light" or "extinguish":
					return ChangeLight(choice, tool == "light");
			}
		}
		return NpcToolOutcome.Refused(tool is "lock" or "unlock"
			? "No lock responded to your access or the keys in hand." : "You can no longer do that here.");
	}

	private NpcToolOutcome Open(HandlingChoice choice)
	{
		var item = choice.Item;
		var openable = (IOpenable)choice.Component;
		if (!_npc.Body.CanOpen(openable))
		{
			var reason = openable.WhyCannotOpen(_npc.Body);
			var refusal = NpcToolOutcome.Refused(reason.ToString());
			if (item.Id <= 0 || !_npc.CanSee(item) ||
			    reason is WhyCannotOpenReason.Unknown or WhyCannotOpenReason.AlreadyOpen) return refusal;
			return refusal with { Obstacle = new NpcItemBarrier(item.Id, reason.DescribeEnum(),
				"Visible opening or new evidence about access.") };
		}
		if (!StillOffered("open", choice) || !CommandExecutionScope.TryContinue(_npc))
			return NpcToolOutcome.Refused("Your access changed.");
		_npc.Body.Open(openable, null!, null!);
		return openable.IsOpen ? NpcToolOutcome.Success("You opened it.") : NpcToolOutcome.Refused("It remains closed.");
	}

	private NpcToolOutcome? TurnLock(HandlingChoice choice, bool locking)
	{
		var latch = (ILock)choice.Component;
		bool Permitted(IKey? key) => locking ? latch.CanLock(_npc, key) : latch.CanUnlock(_npc, key);
		bool StillHeld(IKey key) => !key.Parent.Deleted && !key.Parent.Destroyed &&
			_npc.Body.HeldOrWieldedItems.Contains(key.Parent) && _npc.CanSee(key.Parent) &&
			ReferenceEquals(key.Parent.GetItemType<IKey>(), key);
		IKey? key = null;
		if (!Permitted(null))
		{
			key = _heldKeys.FirstOrDefault(x => StillHeld(x) && Permitted(x));
			if (key is null) return null;
		}
		if ((key is not null && !StillHeld(key)) || !StillOffered(locking ? "lock" : "unlock", choice) ||
		    !CommandExecutionScope.TryContinue(_npc)) return NpcToolOutcome.Refused("Your access changed.");
		var parent = ReferenceEquals(latch.Parent, choice.Item) ? null : choice.Item;
		var changed = locking ? latch.Lock(_npc, key, parent, null) : latch.Unlock(_npc, key, parent, null);
		if (!changed || latch.IsLocked != locking) return NpcToolOutcome.Refused("The lock did not turn.");
		return NpcToolOutcome.Success(locking ? "You engaged one lock." : "You released one lock.");
	}

	private NpcToolOutcome ChangeClothing(HandlingChoice choice, bool wear)
	{
		var item = choice.Item;
		var body = _npc.Body;
		if (wear)
		{
			if (!body.CanWear(item)) return NpcToolOutcome.Refused(Bound(body.WhyCannotWear(item) ?? "You cannot wear it."));
			if (StillOffered("wear", choice) && CommandExecutionScope.TryContinue(_npc)) body.Wear(item);
			return body.WornItems.Contains(item) ? NpcToolOutcome.Success("You put it on.") :
				NpcToolOutcome.Refused("It did not end up worn.");
		}
		if (!body.CanRemoveItem(item, ItemCanGetIgnore.IgnoreWeight))
			return NpcToolOutcome.Refused(Bound(body.WhyCannotRemove(item, false, ItemCanGetIgnore.IgnoreWeight) ?? "You cannot take it off."));
		if (StillOffered("remove", choice) && CommandExecutionScope.TryContinue(_npc)) body.RemoveItem(item, null!, ignoreFlags: ItemCanGetIgnore.IgnoreWeight);
		return !body.WornItems.Contains(item) && body.ItemsInHands.Contains(item)
			? NpcToolOutcome.Success("You took it off and now hold it.") : NpcToolOutcome.Refused("It did not come off into your hands.");
	}

	private NpcToolOutcome ChangeLight(HandlingChoice choice, bool light)
	{
		var lamp = (ILightable)choice.Component;
		if (light && !lamp.CanLight(_npc, null)) return NpcToolOutcome.Refused(Bound(lamp.WhyCannotLight(_npc, null)));
		if (!light && !lamp.CanExtinguish(_npc)) return NpcToolOutcome.Refused(Bound(lamp.WhyCannotExtinguish(_npc)));
		if (!StillOffered(light ? "light" : "extinguish", choice) || !CommandExecutionScope.TryContinue(_npc))
			return NpcToolOutcome.Refused("Your access changed.");
		var changed = light ? lamp.Light(_npc, null, null) : lamp.Extinguish(_npc, null);
		return changed && lamp.Lit == light
			? NpcToolOutcome.Success(light ? "You lit it." : "You put it out.")
			: NpcToolOutcome.Refused("The light did not change as expected.");
	}
}
