using System;
using System.Collections.Generic;
using MudSharp.GameItems;

#nullable enable

namespace MudSharp.Economy.Employment;

/// <summary>One physical article satisfies at most one requirement, including while on loan.</summary>
public interface IEmploymentEquipmentRegister
{
	IReadOnlyCollection<EquipmentRequirement> Requirements { get; }
	IReadOnlyCollection<RegisteredEquipment> Items { get; }
	EquipmentRequirement? Requirement(string key);
	RegisteredEquipment? Find(long itemId);
}

public enum EquipmentFunction
{
	Any,
	Tool,
	Container,
	LiquidContainer
}

/// <summary>Capacities use the game's base units. Room is the return point, other rooms are authorised work sites.</summary>
public sealed record EquipmentRequirement(
	string Key,
	long? PrototypeId,
	long? TagId,
	int InService,
	int Spares,
	long RoomId,
	long? BinId = null,
	long[]? OtherRooms = null,
	ItemQuality MinimumQuality = ItemQuality.Terrible,
	EquipmentFunction Function = EquipmentFunction.Any,
	double MinimumCapacity = 0.0,
	double ServiceAt = 0.5,
	double WithdrawAt = 0.2,
	long[]? ServiceCrafts = null,
	long? SupplierId = null,
	long? SupplierLineId = null,
	decimal MaximumPrice = 0m,
	bool Purchase = false,
	int LossGraceMinutes = 1440,
	bool Installed = false,
	int LoanMinutes = 1440)
{
	/// <summary>Existing goal approvals cannot follow edits to a requirement.</summary>
	public Guid ApprovalVersion { get; init; } = Guid.NewGuid();
	public int Target => InService + Spares;
	public bool PermitsRoom(long roomId) => RoomId == roomId || Array.IndexOf(OtherRooms ?? [], roomId) >= 0;
}

/// <summary>
/// Signed elapsed seconds on the host calendar. Without a calendar use Unix seconds.
/// The legacy employment timestamp clamps all dates before a calendar's epoch.
/// </summary>
public readonly record struct EquipmentTime(string Epoch, long CalendarId, long ClockId, long Seconds)
{
	public TimeSpan? Since(EquipmentTime earlier)
	{
		if (CalendarId != earlier.CalendarId || ClockId != earlier.ClockId || Epoch != earlier.Epoch ||
		    Seconds < earlier.Seconds)
		{
			return null;
		}

		var ticks = ((decimal)Seconds - earlier.Seconds) * TimeSpan.TicksPerSecond;
		return ticks > long.MaxValue ? TimeSpan.MaxValue : TimeSpan.FromTicks((long)ticks);
	}
}

/// <summary>
/// Custody and serviceability are independent. A missing item retains its place until loss is
/// confirmed. Inspection times use the employment host's clock.
/// </summary>
public sealed record RegisteredEquipment(
	string Key,
	long ItemId,
	long? CustodianId = null,
	Guid? TaskId = null,
	EquipmentTime? Inspected = null,
	double? Condition = null,
	double? DamageCondition = null,
	EquipmentTime? MissingSince = null,
	bool Lost = false,
	string? ServiceHold = null,
	EquipmentTime? LastService = null,
	long? LastRoomId = null,
	Guid? LastServiceTask = null,
	double? ServiceStartCondition = null,
	EquipmentTime? IssuedAt = null,
	int Services = 0);
