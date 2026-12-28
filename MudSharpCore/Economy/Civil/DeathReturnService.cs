#nullable enable

using System.Runtime.CompilerServices;
using MudSharp.Accounts;
using MudSharp.Construction;
using MudSharp.Economy.Burial;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Server;

namespace MudSharp.Economy.Civil;

/// <summary>Only final deaths registered by an opted-in office participate. A closed grave
/// stays a single physical container. A room, a warning and a prepared actor are needed
/// only when flesh can actually get up.</summary>
internal static partial class DeathReturnService
{
	private sealed record Warning(long RoomId, long GraveId, DateTime At);
	private sealed class Watch
	{
		internal readonly Dictionary<long, Warning> Warnings = [];
		internal readonly Dictionary<long, DateTime> Retry = [];
		internal readonly Dictionary<long, DateTime> Signs = [];
		internal readonly HashSet<long> InProgress = [];
	}

	private static readonly ConditionalWeakTable<IFuturemud, Watch> Watches = new();
	private static Watch For(IFuturemud world) => Watches.GetValue(world, _ => new Watch());

	private static FuneralCase? ActorCase(ICharacter actor) => actor.Id > 0 && !actor.IsPlayerCharacter
		? CivilRegistry.For(actor.Gameworld).All<FuneralCase>(MortuaryService.CaseKind)
			.FirstOrDefault(x => x.Return?.NpcId == actor.Id)
		: null;

	internal static bool IsReturn(ICharacter actor) => ActorCase(actor) is not null;

	internal static string Describe(IEconomicZone zone, FuneralCase record, ICharacter viewer)
	{
		var state = record.Return!;
		var world = zone.Gameworld;
		var body = world.Items.Get(record.CorpseId);
		var grave = body?.ContainedIn?.GetItemType<GraveGameItemComponent>();
		var actor = world.NPCs.Get(state.NpcId);
		var watch = For(world);
		var status = record.Status == FuneralStatus.RevivalReview ? "revival review" :
			state.ActivationPending ? "awaiting publication" :
			state.NpcId != 0 ? $"{(state.Rites is null ? "Returned" : "Hollow")} NPC #{state.NpcId} in room #{actor?.Location?.Id}" :
			MortuaryService.Office(zone)?.Returns is not { Paused: false } policy ? "suspended" :
			!state.IsDue(zone) ? $"due {state.Due}" :
			body is null ? "remains unavailable" :
			watch.Warnings.TryGetValue(record.CorpseId, out var warning)
				? $"warning in room #{warning.RoomId} for {(RuntimeClock.UtcNow - warning.At).Describe(viewer)}" :
			state.Rites is null ? "awaiting the holding room" :
			grave is { IsOpen: false } ? BurialService.Ground(world, grave.RoomId)?.Consecrated == true
				? "quiet in consecrated ground" : "confined by earth" :
			!SlotAvailable(MortuaryService.Cases(zone), policy, RuntimeClock.UtcNow) ? "waiting for a walking place" :
			"waiting for released, exposed remains and a witness";
		var rites = state.Rites is null ? "no rites" : $"{state.Rites.Rite} by #{state.Rites.PriestId}";
		return $"Body item #{record.CorpseId}    Character #{record.CharacterId}    {rites}    {status}";
	}

	internal static string GraveSign(GraveGameItemComponent grave)
	{
		if (grave.Contents.FirstOrDefault(x => x.IsItemType<ICorpse>()) is not { } body ||
		    MortuaryService.ForCorpse(body) is not { Return: { Spent: false } state } record ||
		    record.Status == FuneralStatus.RevivalReview || body.GetItemType<ICorpse>().Decay == DecayState.Skeletal ||
		    body.Gameworld.EconomicZones.Get(record.ZoneId) is not { } zone || !state.IsDue(zone)) return "";
		var consecrated = BurialService.Ground(body.Gameworld, grave.RoomId)?.Consecrated == true;
		return state.Outcome(true, !grave.IsOpen, consecrated) switch
		{
			ReturnOutcome.Confined => " A dull knock comes from under the earth. A few grains of soil roll down the mound.",
			ReturnOutcome.Hollow => " The fingers in the grave curl slowly into the earth.",
			ReturnOutcome.Offstage or ReturnOutcome.Returned when !grave.IsOpen =>
				" Three distinct taps sound beneath the earth. After a pause, they come again.",
			_ => ""
		};
	}

	internal static void Tick(IFuturemud world)
	{
		var offices = CivilRegistry.For(world).All<MortuaryOffice>(MortuaryService.OfficeKind);
		if (!offices.Any(x => x.Returns is not null)) return;
		try
		{
			DeathRiteRegistry.CheckRecoveries(world);
		}
		catch (Exception error)
		{
			Report(error, "Unable to review ministries for recovering patients");
		}

		var watch = For(world);
		foreach (var office in offices)
		{
			if (office.Returns is not { } policy || world.EconomicZones.Get(office.ZoneId) is not { } zone) continue;
			var now = RuntimeClock.UtcNow;
			foreach (var record in MortuaryService.Cases(zone)
				         .Where(x => x.Return is { Spent: false }).OrderBy(x => x.CorpseId))
			{
				var id = record.CorpseId;
				if (watch.Retry.GetValueOrDefault(id) > now || !watch.InProgress.Add(id)) continue;
				try
				{
					watch.Retry.Remove(id);
					Inspect(zone, office, policy, record, watch, now);
				}
				catch (Exception error)
				{
					watch.Retry[id] = now.AddMinutes(2);
					Report(error, $"Return deferred for remains #{id}");
				}
				finally
				{
					watch.InProgress.Remove(id);
				}
			}
		}
	}

	private static void Report(Exception error, string context) =>
		ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, context, false));

	internal static bool SlotAvailable(IEnumerable<FuneralCase> cases, DeathReturnPolicy policy, DateTime now)
	{
		var count = 0;
		foreach (var record in cases)
		{
			if (record.Return is not { Rites: not null, NpcId: > 0 } state) continue;
			if (state.CreatedUtc?.AddSeconds(policy.IntervalSeconds) > now) return false;
			if (!state.Spent && ++count >= policy.MaximumHollows) return false;
		}

		return policy.MaximumHollows > 0;
	}

	private static void Inspect(IEconomicZone zone, MortuaryOffice office, DeathReturnPolicy policy, FuneralCase record,
		Watch watch, DateTime now)
	{
		var state = record.Return!;
		var world = zone.Gameworld;
		var id = record.CorpseId;
		if (state.ActivationPending) ResumePublication(zone, record);
		if (record.Status == FuneralStatus.RevivalReview)
		{
			watch.Warnings.Remove(id);
			Withdraw(zone, record);
			return;
		}

		if (state.NpcId != 0)
		{
			if (world.NPCs.Get(state.NpcId) is null && watch.Retry.GetValueOrDefault(id) <= now)
			{
				// A crash between the native death and recovery must not strand the body.
				watch.Retry[id] = now.AddMinutes(2);
				RecoverIfDead(zone, record);
			}
			else if (state.Rites is null) SoundGrave(world.Items.Get(id), watch, now);
			return;
		}

		if (policy.Paused || !state.IsDue(zone))
		{
			watch.Warnings.Remove(id);
			return;
		}

		var item = world.Items.Get(id);
		if (item is not GameItem body || MortuaryService.Deceased(body) is not { } dead ||
		    dead.Id != record.CharacterId || dead.Body.Id != state.BodyId)
		{
			watch.Warnings.Remove(id);
			return;
		}

		if (body.GetItemType<ICorpse>().Decay == DecayState.Skeletal)
		{
			watch.Warnings.Remove(id);
			record.Return = state with { Spent = true };
			MortuaryService.Log(zone, record, null, "Only bones remain");
			return;
		}

		var grave = body.ContainedIn?.GetItemType<GraveGameItemComponent>();
		var closed = grave?.IsOpen == false;
		var consecrated = closed && BurialService.Ground(world, grave!.RoomId)?.Consecrated == true;
		switch (state.Outcome(true, closed, consecrated))
		{
			case ReturnOutcome.Returned:
				// No movement of the original, no release of property and no access to the town.
				if (world.Rooms.Get(policy.HoldingRoomId) is { } pool && IsHoldingRoom(pool))
					Issue(zone, record, body, dead, policy, pool, null, false);
				return;
			case ReturnOutcome.Confined:
				SoundGrave(body, watch, now);
				goto default;
			default:
				watch.Warnings.Remove(id);
				return;
			case ReturnOutcome.Hollow:
				break;
		}

		var room = (grave?.Parent ?? body).Location;
		if (room is null || !Exposed(office, zone, record, body, grave, room) || !Witness(room) ||
		    !SlotAvailable(MortuaryService.Cases(zone), policy, now))
		{
			watch.Warnings.Remove(id);
			return;
		}

		var graveId = grave?.Parent.Id ?? 0;
		if (!watch.Warnings.TryGetValue(id, out var warning) || warning.RoomId != room.Id || warning.GraveId != graveId)
		{
			watch.Warnings[id] = new Warning(room.Id, graveId, now);
			var source = grave?.Parent ?? body;
			source.OutputHandler.Handle(new EmoteOutput(new Emote(grave is null
				? "One hand of $0 scrapes against the ground. The fingers flex again, more sharply."
				: "A hand gropes up the side of $0, dragging a little earth down into the pit.", source, source)));
			return;
		}

		if (now < warning.At.AddSeconds(policy.WarningSeconds)) return;
		watch.Warnings.Remove(id);
		Issue(zone, record, body, dead, policy, room, grave, true);
	}

	internal static bool IsHoldingRoom(IRoom room) => !room.Temporary &&
		room.EffectsOfType<IPeacefulEffect>().Any() && !room.CurrentOverlay.ExitIDs.Any();

	private static bool Witness(IRoom room) => room.Characters.Any(x => x.IsPlayerCharacter && x.IsPrimaryInstance &&
		x.IsEmbodied && !x.IsGuest && x.State.IsAble() && !x.State.HasFlag(CharacterState.Stasis) &&
		!x.IsHelpless && !x.AffectedBy<LinkdeadLogout>() &&
		x.RoomLayer == RoomLayer.GroundLevel);

	private static void SoundGrave(IGameItem? body, Watch watch, DateTime now)
	{
		if (body?.ContainedIn?.GetItemType<GraveGameItemComponent>() is not { IsOpen: false } grave ||
		    grave.Parent.Location is not { } room || watch.Signs.GetValueOrDefault(body.Id) > now ||
		    !Witness(room) || GraveSign(grave) is not { Length: > 0 } sign) return;
		watch.Signs[body.Id] = now.AddMinutes(15);
		grave.Parent.OutputHandler.Handle(new EmoteOutput(new Emote(
			"From $0 comes a sound." + sign, grave.Parent, grave.Parent)));
	}

	private static bool Exposed(MortuaryOffice office, IEconomicZone zone, FuneralCase record, GameItem body,
		GraveGameItemComponent? grave, IRoom room)
	{
		if (record.Status is FuneralStatus.Stored or FuneralStatus.RevivalReview || record.InTransit ||
		    record.ActiveWorkId != 0 || record.HasHold(zone) || record.HasVigil(zone) || record.Charity ||
		    body.InInventoryOf is not null || body.AffectedBy<Dragging.DragTarget>() ||
		    body.AffectedBy<ICorpsePreservationEffect>() || CivilProtection.IsCourtHeld(body) ||
		    room.Temporary || room.Zone.Id != office.PhysicalZoneId || room == zone.MorgueStorageRoom ||
		    room.EffectsOfType<IPeacefulEffect>().Any() || office.NoEntryRoomIds.Contains(room.Id)) return false;

		var root = grave?.Parent ?? body;
		if (root.Location != room || root.RoomLayer != RoomLayer.GroundLevel ||
		    root.RoutePositionMetres is not null || !room.GameItems.Contains(root)) return false;
		return grave is null
			? body.ContainedIn is null && !body.IsInProtectedCustody
			: grave.IsOpen && grave.Contents.Contains(body) && grave.RoomId == room.Id &&
			  BurialService.Available(zone.Gameworld, root.Id) && BurialService.Plots(zone.Gameworld).Any(x =>
				  x.ItemId == root.Id && x.RoomId == room.Id && x.Occupied && x.Open);
	}
}
