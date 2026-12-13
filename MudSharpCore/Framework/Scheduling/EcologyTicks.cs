#nullable enable

using System.Runtime.CompilerServices;
using MudSharp.Construction;
using MudSharp.Work.Agriculture;

namespace MudSharp.Framework.Scheduling;

internal sealed class EcologyTicks
{
	private sealed record ForageRegistration(IRoom Room, Action Recover);
	private static readonly ConditionalWeakTable<IFuturemud, EcologyTicks> Worlds = new();
	private readonly IFuturemud _world;
	private readonly EcologySweep<IAgricultureField> _fields;
	private readonly EcologySweep<ForageRegistration> _forage;
	private readonly Dictionary<IRoom, ForageRegistration> _depleted = new(ReferenceEqualityComparer.Instance);
	private bool _subscribed;

	internal EcologyTicks(IFuturemud world, TimeProvider clock)
	{
		_world = world;
		_fields = new(world, clock, "Agriculture", AdvanceField, field => $"field #{field.Id}");
		_forage = new(world, clock, "Forage recovery", Recover, entry => $"room #{entry.Room.Id}");
	}

	internal static EcologyTicks For(IFuturemud world) =>
		Worlds.GetValue(world, static w => new EcologyTicks(w, TimeProvider.System));

	internal void TickFields() => _fields.Start(_world.AgricultureFields.ToArray());

	private bool AdvanceField(IAgricultureField field)
	{
		if (!ReferenceEquals(_world.AgricultureFields.Get(field.Id), field) ||
		    field.Room is not { } room || !ReferenceEquals(_world.Rooms.Get(room.Id), room)) return false;
		field.DailyTick();
		return true;
	}

	internal void TrackForage(IRoom room, Action? recover)
	{
		lock (_depleted)
		{
			if (recover is null)
			{
				_depleted.Remove(room);
				return;
			}

			if (_depleted.ContainsKey(room)) return;
			_depleted.Add(room, new ForageRegistration(room, recover));
			if (_subscribed) return;
			_world.HeartbeatManager.HourHeartbeat += TickForage;
			_subscribed = true;
		}
	}

	private void TickForage()
	{
		ForageRegistration[] rooms;
		lock (_depleted) rooms = _depleted.Values.ToArray();
		_forage.Start(rooms);
	}

	private bool Recover(ForageRegistration entry)
	{
		var room = entry.Room;
		lock (_depleted)
		{
			// Refilling then depleting a pool again creates a new registration for the next hour.
			if (!ReferenceEquals(_depleted.GetValueOrDefault(room), entry)) return false;
			if (!ReferenceEquals(_world.Rooms.Get(room.Id), room))
			{
				_depleted.Remove(room);
				return false;
			}
		}

		entry.Recover();
		return true;
	}

	internal void AppendReport(StringBuilder sb)
	{
		_fields.AppendReport(sb);
		_forage.AppendReport(sb);
	}
}
