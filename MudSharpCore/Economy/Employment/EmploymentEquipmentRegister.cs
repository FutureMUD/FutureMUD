using System.Runtime.CompilerServices;
using MudSharp.Database;
using MudSharp.TimeAndDate;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.Economy.Employment;

internal enum EquipmentAvailability
{
	Ready,
	ServiceDue,
	Withdrawn,
	Damaged,
	Review,
	Missing,
	Lost,
	Busy,
	Issued,
	Overdue,
	Recover
}

internal sealed partial class EmploymentEquipmentRegister : IEmploymentEquipmentRegister
{
	private readonly IEmploymentHost _host;
	private readonly EmploymentPersistenceStore? _store;
	private readonly Dictionary<string, EquipmentRequirement> _rules = new(StringComparer.OrdinalIgnoreCase);
	private readonly Dictionary<long, RegisteredEquipment> _items = new();
	private readonly IFuturemud? _world;
	private static readonly ConditionalWeakTable<IFuturemud, HashSet<long>> RegisteredIds = new();

	internal EmploymentEquipmentRegister(IEmploymentHost host, EmploymentPersistenceStore? store = null)
	{
		_host = host;
		_world = EmploymentPersistenceStore.ResolveGameworld(host);
		_store = store;
	}

	public IReadOnlyCollection<EquipmentRequirement> Requirements => _rules.Values;
	public IReadOnlyCollection<RegisteredEquipment> Items => _items.Values;
	public EquipmentRequirement? Requirement(string key) => _rules.GetValueOrDefault(key);
	public RegisteredEquipment? Find(long itemId) => _items.GetValueOrDefault(itemId);

	// Load only identities here. Checking a possible sale or craft input must not initialise
	// employment for every business or bring a logged-out character's inventory online.
	internal static void LoadIndex(IFuturemud world)
	{
		using (new FMDB())
		{
			var ids = RegisteredIds.GetOrCreateValue(world);
			ids.Clear();
			ids.UnionWith(FMDB.Context.EmploymentEquipmentItems.Select(x => x.GameItemId));
		}
	}

	internal static bool Registered(IGameItem item) =>
		item.Id > 0 && item.Gameworld is { } world && RegisteredIds.TryGetValue(world, out var ids) && ids.Contains(item.Id);

	internal static bool ContainsRegistered(IGameItem item) =>
		Registered(item) || (item.DeepItems ?? []).Any(Registered);

	internal static EmploymentEquipmentRegister? For(IEmploymentHost? host) =>
		host?.Employment?.Equipment as EmploymentEquipmentRegister;

	internal void Load(EquipmentRequirement rule) => _rules[rule.Key] = rule;

	internal void Load(RegisteredEquipment item)
	{
		_items[item.ItemId] = item;
		if (_world is not null)
		{
			RegisteredIds.GetOrCreateValue(_world).Add(item.ItemId);
		}
	}

	private void Save(RegisteredEquipment item)
	{
		if (item == Find(item.ItemId))
		{
			return;
		}

		_store?.StoreEquipment(item, false);
		Load(item);
	}

	internal void Audit(ICharacter? actor, string message, Guid? task = null) =>
		_host.EmploymentRegister.Record(EmploymentRegisterEntryType.AuditActionRecorded, actor, message, task);

	internal static bool Valid(EquipmentRequirement rule) =>
		rule.Key is { Length: > 0 and <= 64 } && rule.Key.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_') &&
		(rule.PrototypeId is > 0 && rule.TagId is null || rule.TagId is > 0 && rule.PrototypeId is null) &&
		rule.InService is > 0 and <= 10000 && rule.Spares is >= 0 and <= 10000 &&
		rule.RoomId > 0 && rule.BinId is null or > 0 && (rule.OtherRooms ?? []).All(x => x > 0) &&
		Enum.IsDefined(rule.MinimumQuality) && Enum.IsDefined(rule.Function) &&
		double.IsFinite(rule.MinimumCapacity) && rule.MinimumCapacity >= 0 &&
		(rule.MinimumCapacity == 0 || rule.Function is EquipmentFunction.Container or EquipmentFunction.LiquidContainer) &&
		rule.ServiceAt is >= 0 and < 1 && rule.WithdrawAt >= 0 && rule.WithdrawAt <= rule.ServiceAt &&
		rule.LossGraceMinutes is >= 0 and <= 5256000 && (rule.ServiceCrafts ?? []).All(x => x > 0) &&
		rule.LoanMinutes is >= 0 and <= 5256000 &&
		(!rule.Installed || rule.BinId is null && !rule.Purchase) &&
		(!rule.Purchase || rule.SupplierId is > 0 && rule.SupplierLineId is > 0 && rule.MaximumPrice > 0m);

	internal bool TryConfigure(EquipmentRequirement rule, ICharacter actor, out string reason, bool remove = false)
	{
		if (!Valid(rule))
		{
			reason = "Check the equipment key, counts, thresholds, storage, component and supplier settings.";
			return false;
		}

		var old = Requirement(rule.Key);
		if (old is not null && (remove || old.PrototypeId != rule.PrototypeId || old.TagId != rule.TagId) &&
		    Items.Any(x => x.Key == old.Key))
		{
			reason = "Release the registered items before removing this requirement or changing its identity.";
			return false;
		}

		if (old is not null && (Items.Any(x => x.Key == old.Key && x.TaskId.HasValue) ||
		    EquipmentCondition.Outstanding(_host, old.Key) ||
		    _host.ManagerGoalBoard.Goals.Any(x => x.Status != ManagerGoalStatus.Cancelled &&
		        x.Configuration.Conditions?.OfType<EquipmentCondition>().Any(y => y.Key == old.Key) == true)))
		{
			reason = "Finish equipment work and cancel the existing management goal before changing this requirement.";
			return false;
		}

		rule = rule with { Key = old?.Key ?? rule.Key.ToLowerInvariant(), ApprovalVersion = Guid.NewGuid() };
		_store?.StoreRequirement(rule, remove);
		if (remove)
		{
			_rules.Remove(rule.Key);
		}
		else
		{
			Load(rule);
		}

		reason = remove ? $"Removed equipment requirement {rule.Key}." : $"Saved equipment requirement {rule.Key}.";
		Audit(actor, reason);
		return true;
	}

	internal static bool MatchesIdentity(EquipmentRequirement rule, IGameItem item) =>
		rule.PrototypeId is { } proto ? item.Prototype?.Id == proto :
			rule.TagId is { } tag && item.Gameworld.Tags.Get(tag) is { } actual && item.IsA(actual);

	internal static bool Matches(EquipmentRequirement rule, IGameItem item)
	{
		if (item.Deleted || item.Destroyed || item.Quality < rule.MinimumQuality ||
		    !MatchesIdentity(rule, item))
		{
			return false;
		}

		return rule.Function switch
		{
			EquipmentFunction.Tool => item.GetItemType<IToolItem>() is not null,
			EquipmentFunction.LiquidContainer => item.GetItemType<ILiquidContainer>() is { OwnsLiquidMixture: true } liquid &&
			                                     liquid.LiquidCapacity >= rule.MinimumCapacity,
			EquipmentFunction.Container => item.GetItemType<IContainer>() is { } container &&
				(rule.MinimumCapacity == 0 || double.IsFinite(container.RemainingContentsWeight) &&
				 container.RemainingContentsWeight + container.Contents.Sum(x => x.Weight) >= rule.MinimumCapacity),
			_ => rule.Function == EquipmentFunction.Any
		};
	}

	internal static bool AtHome(EquipmentRequirement rule, IGameItem item) =>
		item.InInventoryOf is null && (rule.BinId.HasValue
			? item.ContainedIn?.Id == rule.BinId && item.ContainedIn.Location?.Id == rule.RoomId
			: item.ContainedIn is null && item.Location?.Id == rule.RoomId);

	internal static bool InWorkshop(EquipmentRequirement rule, IGameItem item) =>
		AtHome(rule, item) || !rule.Installed && item.InInventoryOf is null && item.ContainedIn is null &&
		item.Location is { } room && rule.PermitsRoom(room.Id);

	internal static EquipmentAvailability Health(EquipmentRequirement rule, IGameItem item)
	{
		if (!Matches(rule, item) || !double.IsFinite(item.DamageCondition) || !double.IsFinite(item.Condition))
		{
			return EquipmentAvailability.Review;
		}

		if (item.DamageCondition <= rule.ServiceAt)
		{
			return EquipmentAvailability.Damaged;
		}

		if (item.Condition <= rule.WithdrawAt)
		{
			return EquipmentAvailability.Withdrawn;
		}

		return item.Condition <= rule.ServiceAt ? EquipmentAvailability.ServiceDue : EquipmentAvailability.Ready;
	}

	internal bool TryRegister(EquipmentRequirement rule, IGameItem item, ICharacter actor, out string reason,
		Guid? task = null)
	{
		if (item.Id <= 0 || Find(item.Id) is not null || Registered(item) || !item.IsOwnedBy(_host) ||
		    item.GetItemType<IStackable>() is not null || item.GetItemType<ICommodity>() is not null ||
		    SpellOwnedItemValuePolicy.ContainsTemporaryValue(item) || item.EffectsOfType<ItemOnDisplayInShop>().Any() ||
		    _host is IShop shop && shop.AllStockedItems.Any(x => x.Id == item.Id) ||
		    !Matches(rule, item) || !InWorkshop(rule, item))
		{
			reason = "Register a matching permanent, individually owned business item in its authorised workshop or bin. Remove it from stock first.";
			return false;
		}

		var entry = new RegisteredEquipment(rule.Key, item.Id);
		Save(Observe(entry, item, CurrentTime(_host)));
		reason = $"Registered equipment #{item.Id} under {rule.Key}.";
		Audit(actor, reason, task);
		return true;
	}

	internal bool TryRelease(RegisteredEquipment entry, ICharacter actor, out string reason)
	{
		if (entry.TaskId.HasValue || entry.CustodianId.HasValue ||
		    !entry.Lost && (Resolve(entry) is not { } item || !AtHome(_rules[entry.Key], item) || !item.IsOwnedBy(_host)))
		{
			reason = "Recover and return the item, or confirm its loss, before releasing the record.";
			return false;
		}

		_store?.StoreEquipment(entry, true);
		_items.Remove(entry.ItemId);
		if (_world is not null)
		{
			RegisteredIds.GetOrCreateValue(_world).Remove(entry.ItemId);
		}

		reason = $"Released equipment #{entry.ItemId} from {entry.Key}. Ownership has not changed.";
		Audit(actor, reason);
		return true;
	}

	internal IGameItem? Resolve(RegisteredEquipment entry) => _world?.Items.Get(entry.ItemId);

	private static long? Holder(IGameItem item) => item.InInventoryOf?.Actor is { } holder
		? CharacterInstanceIdentityComparer.IdentityId(holder)
		: null;

	internal static EquipmentTime CurrentTime(IEmploymentHost host)
	{
		if (EmploymentClock.CurrentDateTime(host) is { Date: not null } current)
		{
			var instant = MudInstant.FromMudDateTime(current);
			if (instant.HasSourceContext)
			{
				return new EquipmentTime(instant.Epoch, instant.SourceCalendarId, instant.SourceClockId, instant.Ticks);
			}
		}

		return new EquipmentTime("UTC", 0, 0, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
	}

	private RegisteredEquipment Observe(RegisteredEquipment entry, IGameItem? item, EquipmentTime now)
	{
		if (entry.IssuedAt is { } issued && now.Since(issued) is null) entry = entry with { IssuedAt = now };
		var known = item is { Deleted: false, Destroyed: false } && item.IsOwnedBy(_host) &&
		            (InWorkshop(_rules[entry.Key], item) || entry.CustodianId is { } holder && Holder(item) == holder);
		// Do not load offline inventories. The persisted custody chain can confirm a sign-out.
		if (item is null && entry.CustodianId.HasValue && _store?.HasStoredCustody(entry) == true)
		{
			return entry with { MissingSince = null };
		}
		if (!known)
		{
			return entry.TaskId.HasValue ? entry : entry with { MissingSince = entry.MissingSince is { } last && now.Since(last).HasValue ? last : now, Inspected = now };
		}

		return entry with
		{
			Inspected = now, Condition = item!.Condition, DamageCondition = item.DamageCondition,
			MissingSince = null, LastRoomId = item.Location?.Id ?? item.ContainedIn?.Location?.Id ?? entry.LastRoomId
		};
	}

	internal RegisteredEquipment Inspect(RegisteredEquipment entry, EquipmentTime now)
	{
		var updated = Observe(entry, Resolve(entry), now);
		Save(updated);
		return updated;
	}

	internal EquipmentAvailability Status(RegisteredEquipment entry)
	{
		if (entry.Lost) return EquipmentAvailability.Lost;
		if (entry.TaskId.HasValue) return EquipmentAvailability.Busy;
		var rule = _rules[entry.Key];
		var item = Resolve(entry);
		if (item is null && entry.CustodianId.HasValue && entry.MissingSince is null)
			return LoanStatus(rule, entry);
		if (item is null || item.Deleted || item.Destroyed || !item.IsOwnedBy(_host)) return EquipmentAvailability.Missing;
		if (ActiveLoan(entry, item)) return EquipmentAvailability.Busy;
		var health = entry.ServiceHold is not null ? EquipmentAvailability.Review : Health(rule, item);
		if (entry.CustodianId.HasValue && Holder(item) == entry.CustodianId)
			return health == EquipmentAvailability.Ready ? LoanStatus(rule, entry) : health;
		if (!InWorkshop(rule, item)) return EquipmentAvailability.Missing;
		if (entry.CustodianId.HasValue || !AtHome(rule, item)) return EquipmentAvailability.Recover;
		return health;
	}

	private EquipmentAvailability LoanStatus(EquipmentRequirement rule, RegisteredEquipment entry) =>
		rule.LoanMinutes > 0 && entry.IssuedAt is { } issued &&
		CurrentTime(_host).Since(issued)?.TotalMinutes >= rule.LoanMinutes
			? EquipmentAvailability.Overdue
			: EquipmentAvailability.Issued;

	internal bool TryConfirmLoss(RegisteredEquipment entry, ICharacter actor, out string reason)
	{
		var now = CurrentTime(_host);
		entry = Inspect(entry, now);
		if (entry.Lost || entry.TaskId.HasValue || entry.MissingSince is not { } missing ||
		    (now.Since(missing)?.TotalMinutes ?? -1) < _rules[entry.Key].LossGraceMinutes)
		{
			reason = "The item is accounted for, already lost, still reserved or within the loss grace period.";
			return false;
		}

		Save(entry with { Lost = true, CustodianId = null, IssuedAt = null, ServiceStartCondition = null });
		reason = $"Confirmed loss of equipment #{entry.ItemId}.";
		Audit(actor, reason);
		return true;
	}
}
