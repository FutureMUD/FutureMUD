#nullable enable
using System;
using System.Linq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.NPC.AI;
using MudSharp.Work.Crafts;

namespace MudSharp.Economy.Civil;

/// <summary>One ordinary civilian crew per office. Every tick takes at most one physical step.
/// No path ever teleports a worker, a tool, or a reported body into the receiving office.</summary>
internal static class MortuaryDispatch
{
	internal static void Attach(IFuturemud world)
	{
		world.HeartbeatManager.TenSecondHeartbeat += () => Tick(world);
		world.HeartbeatManager.TenSecondHeartbeat += () => DeathReturnService.Tick(world);
	}

	internal static void Tick(IFuturemud world)
	{
		foreach (var office in CivilRegistry.For(world).All<MortuaryOffice>(MortuaryService.OfficeKind))
		{
			try
			{
				Dispatch(world, office);
			}
			catch (Exception error) when (error is InvalidOperationException || LoanService.IsDatabaseFailure(error))
			{
				MudSharp.Server.ExceptionReporter.WriteFallback(null,
					MudSharp.Server.ExceptionReporter.Format(error, $"Mortuary dispatch deferred in zone #{office.ZoneId}", false));
			}
		}
	}

	private static void Dispatch(IFuturemud world, MortuaryOffice office)
	{
		if (office.BearerIds.Length != 2 || world.EconomicZones.Get(office.ZoneId) is not { } zone ||
		    zone.MorgueOfficeRoom is not { } desk || zone.MorgueStorageRoom is null)
		{
			return;
		}

		var leader = world.NPCs.Get(office.BearerIds[0]);
		var second = world.NPCs.Get(office.BearerIds[1]);
		var now = RuntimeClock.UtcNow;
		var jobs = MortuaryService.Cases(zone).Where(x =>
			x.Status == FuneralStatus.Reported && x.DispatchAfterUtc <= now ||
			x.Status == FuneralStatus.Released && x.Charity ||
			x.Due(zone)).ToList();
		var job = jobs.Where(x => x.RetryAfterUtc is null || x.RetryAfterUtc <= now)
			.OrderByDescending(x => x.InTransit || x.ActiveWorkId > 0)
			.ThenByDescending(x => x.Status == FuneralStatus.Reported)
			.ThenBy(x => x.DispatchAfterUtc)
			.FirstOrDefault();
		if (!Ready(leader) || !Ready(second) || leader == second)
		{
			if (job is not null) Delay(zone, job, "A bearer is unavailable.");
			return;
		}

		if (leader.Movement is not null || second.Movement is not null ||
		    leader.AffectedBy<IActiveCraftEffect>() || second.AffectedBy<IActiveCraftEffect>())
		{
			return;
		}

		if (job is null)
		{
			if (jobs.Count == 0 && !leader.AffectedBy<IDragging>() && !second.AffectedBy<IDragging>())
			{
				if (leader.Location != desk) Walk(leader, desk, office);
				if (second.Location != desk) Walk(second, desk, office);
			}

			return;
		}

		if (leader.Combat is not null || second.Combat is not null ||
		    leader.Location.Characters.Any(x => x.Combat is not null) ||
		    second.Location.Characters.Any(x => x.Combat is not null))
		{
			Delay(zone, job, "The route is dangerous.");
			return;
		}

		if (job.HasHold(zone) && job.Status != FuneralStatus.Reported ||
		    job.Charity && job.HasVigil(zone))
		{
			Delay(zone, job, "Awaiting release.");
			return;
		}

		if (world.Items.Get(job.CorpseId) is not { } corpse || MortuaryService.Deceased(corpse) is null ||
		    CivilProtection.IsCourtHeld(corpse))
		{
			Delay(zone, job, "The body is missing or unavailable.");
			return;
		}

		if (job.Status == FuneralStatus.Reported)
		{
			Collect(zone, office, job, leader, second, corpse);
		}
		else
		{
			Funeral(zone, office, job, leader, second, corpse);
		}
	}

	private static bool Ready([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] ICharacter? actor) =>
		actor?.Location is not null && actor.State.IsAble() && !actor.State.IsInStatis() &&
		!actor.IsPlayerCharacter && actor.RoomLayer == RoomLayer.GroundLevel;

	private static void Delay(IEconomicZone zone, FuneralCase job, string reason)
	{
		// Rollback replaces the stored record. Never save an abandoned in-flight transition.
		job = MortuaryService.Find(zone, job.CorpseId) ?? job;
		job.RetryAfterUtc = RuntimeClock.UtcNow.AddMinutes(2);
		if (job.Delay == reason) return;
		job.Delay = reason;
		MortuaryService.Log(zone, job, null, "Dispatch delayed", reason);
	}

	private static bool Allowed(ICharacter bearer, IRoom room, MortuaryOffice office)
	{
		if (room.Zone.Id != office.PhysicalZoneId || office.NoEntryRoomIds.Contains(room.Id) ||
		    room.Characters.Any(x => x.Combat is not null)) return false;
		return !bearer.Gameworld.Properties.Any(x => x.PropertyLocations.Contains(room) &&
			(x.Lease is not null ? !x.IsAuthorisedLeaseHolder(bearer) :
				x.PropertyOwners.Any(y => y.Owner is ICharacter) && !x.IsAuthorisedOwner(bearer)));
	}

	private static bool Walk(ICharacter actor, IRoom room, MortuaryOffice office)
	{
		if (actor.Location == room) return true;
		bool Suitable(IRoomExit exit) => Allowed(actor, exit.Destination, office) &&
			(exit.Exit.Door?.IsOpen == false
				? PathingAIBase.CanPlanDoor(actor, exit, false)
				: actor.CanCross(exit).Success && actor.CanMoveForPathPlanning(exit));
		var next = actor.PathBetween(room, (uint)Math.Clamp(office.MaximumDistance, 1, 128), Suitable).FirstOrDefault();
		if (next is null) return false;
		if (next.Exit.Door is { IsOpen: false } door)
		{
			if (!actor.Body.CanOpen(door)) return false;
			actor.Body.Open(door, null!, null!);
			if (!door.IsOpen) return false;
		}

		return actor.CanCross(next).Success && actor.Move(next);
	}

	private static bool Assemble(IEconomicZone zone, MortuaryOffice office, FuneralCase job, ICharacter leader,
		ICharacter second, IRoom destination)
	{
		if (leader.Location == destination && second.Location == destination) return true;
		if (!Walk(leader, destination, office) || !Walk(second, destination, office))
		{
			Delay(zone, job, "No safe, permitted route. Check doors and access.");
		}

		return false;
	}

	private static bool Supply(ICharacter bearer, long itemId)
	{
		if (bearer.Body.HeldOrWieldedItems.Any(x => x.Id == itemId)) return true;
		var item = bearer.Location.GameItems.FirstOrDefault(x => x.Id == itemId && x.RoomLayer == bearer.RoomLayer);
		if (item is null || !bearer.Body.CanGet(item, 0)) return false;
		bearer.Body.Get(item);
		return bearer.Body.HeldOrWieldedItems.Contains(item);
	}

	private static void Collect(IEconomicZone zone, MortuaryOffice office, FuneralCase job, ICharacter leader,
		ICharacter second, IGameItem corpse)
	{
		if (!job.InTransit)
		{
			var source = leader.Gameworld.Rooms.Get(job.ReportRoomId);
			if (source is null || corpse.Location != source || corpse.ContainedIn is not null ||
			    corpse.InInventoryOf is not null || corpse.RoomLayer != RoomLayer.GroundLevel)
			{
				Delay(zone, job, "The body is no longer at the reported place. Please report it again.");
				return;
			}

			if (!Supply(leader, office.LitterId))
			{
				if (!Assemble(zone, office, job, leader, second, zone.MorgueOfficeRoom)) return;
				Delay(zone, job, "The litter is unavailable.");
				return;
			}

			if (!Assemble(zone, office, job, leader, second, source)) return;
		}

		if (!Carry(zone, office, job, leader, second, corpse, zone.MorgueOfficeRoom)) return;
		if (!MortuaryService.Intake(zone, corpse, leader, out _))
		{
			Delay(zone, job, "The receiving desk needs a custody review.");
			return;
		}

		leader.OutputHandler.Handle(new EmoteOutput(new Emote("@ hand|hands the litter to the receiving desk.", leader)));
	}

	private static bool Carry(IEconomicZone zone, MortuaryOffice office, FuneralCase job, ICharacter leader,
		ICharacter second, IGameItem corpse, IRoom destination)
	{
		var aid = leader.Body.HeldOrWieldedItems.FirstOrDefault(x => x.Id == office.LitterId)?.GetItemType<IDragAid>();
		if (aid is null || aid.MaximumUsers < 2 || corpse.Location != leader.Location ||
		    leader.Location != second.Location || corpse.ContainedIn is not null || corpse.InInventoryOf is not null ||
		    corpse.RoomLayer != leader.RoomLayer || corpse.IsInProtectedCustody ||
		    !Dragging.AllowsItemMovement(leader, corpse) || !Dragging.AllowsItemMovement(second, corpse) ||
		    !leader.CanReachItem(corpse).Truth || !second.CanReachItem(corpse).Truth ||
		    !leader.Location.CanGet(corpse, leader) || MortuaryService.UnderCareOfAnother(corpse, leader))
		{
			Delay(zone, job, "The bearers cannot reach the body or do not have custody.");
			return false;
		}

		if (leader.Location == destination) return true;
		var drag = leader.EffectsOfType<IDragging>().FirstOrDefault();
		if (drag is null && !second.AffectedBy<IDragParticipant>() && !corpse.AffectedBy<Dragging.DragTarget>())
		{
			drag = new Dragging(leader, aid, corpse);
			leader.AddEffect(drag);
			drag.AddHelper(second, aid);
			leader.OutputHandler.Handle(new EmoteOutput(new Emote("@ and $1 settle $2 on $3 and lift it together.",
				leader, leader, second, corpse, aid.Parent)));
		}

		if (drag?.Target != corpse || !drag.Helpers.Contains(second))
		{
			Delay(zone, job, "A bearer or the body is already committed elsewhere.");
			return false;
		}

		if (!job.InTransit || job.Delay is not null)
		{
			job.InTransit = true;
			job.Delay = null;
			MortuaryService.Log(zone, job, leader, "Litter lifted");
		}

		if (!Walk(leader, destination, office))
		{
			MortuaryService.StopDragging(corpse);
			job.InTransit = false;
			job.ReportRoomId = leader.Location.Id;
			Delay(zone, job, "The return route is blocked or the litter is too heavy.");
		}

		return false;
	}

	private static void Funeral(IEconomicZone zone, MortuaryOffice office, FuneralCase job, ICharacter leader,
		ICharacter digger, IGameItem corpse)
	{
		var world = leader.Gameworld;
		var yard = world.Rooms.Get(office.CommonRoomId);
		if (yard is null || !Allowed(digger, yard, office))
		{
			Delay(zone, job, "The common ground is inaccessible.");
			return;
		}

		if (job.GraveId == 0)
		{
			if (job.ActiveWorkId == 0 && !BurialService.HasSpace(digger, yard))
			{
				Delay(zone, job, "No places remain in the common ground. The body stays at the receiving desk.");
				return;
			}

			if (!Supply(leader, office.LitterId) || !Supply(digger, office.ShovelId))
			{
				if (!Assemble(zone, office, job, leader, digger, zone.MorgueOfficeRoom)) return;
				Delay(zone, job, "The funeral tools are unavailable.");
				return;
			}

			if (!Assemble(zone, office, job, leader, digger, yard)) return;
			Work(zone, job, digger, office.DigCraftId, false);
			return;
		}

		var plot = BurialService.Plots(world).FirstOrDefault(x => x.RoomId == yard.Id && x.ItemId == job.GraveId);
		var grave = yard.GameItems.FirstOrDefault(x => x.Id == job.GraveId)?.GetItemType<GraveGameItemComponent>();
		if (plot is null || grave is not { IsOpen: true } ||
		    grave.Contents.Any(x => x.GetItemType<ICorpse>() is not null && x != corpse))
		{
			Delay(zone, job, "The grave needs a keeper's review.");
			return;
		}

		if (job.Status == FuneralStatus.Stored)
		{
			if (!Assemble(zone, office, job, leader, digger, zone.MorgueOfficeRoom)) return;
			if (!job.Due(zone) || !BurialService.Available(world, job.GraveId) ||
			    !Supply(leader, office.LitterId) || !MortuaryService.Release(zone, leader, job, true))
			{
				Delay(zone, job, "Waiting for an authorised funeral release.");
				return;
			}
		}

		if (corpse.ContainedIn != grave.Parent)
		{
			if (!Carry(zone, office, job, leader, digger, corpse, yard)) return;
			if (!BurialService.Available(world, job.GraveId) || !grave.TryLower(leader, corpse, plot, out _))
			{
				Delay(zone, job, "The grave cannot receive the body.");
				return;
			}

			leader.OutputHandler.Handle(new EmoteOutput(new Emote("@ and $1 lower the body into $2.", leader,
				leader, digger, grave.Parent)));
		}

		if (!Assemble(zone, office, job, leader, digger, yard)) return;
		Work(zone, job, digger, office.FillCraftId, true);
	}

	private static void Work(IEconomicZone zone, FuneralCase job, ICharacter worker, long craftId, bool fill)
	{
		if (worker.Gameworld.Crafts.Get(craftId) is not Craft { Status: RevisionStatus.Current } craft)
		{
			Delay(zone, job, "The burial craft is unavailable.");
			return;
		}

		var existing = worker.Location.GameItems.FirstOrDefault(x => x.Id == job.ActiveWorkId)
			?.GetItemType<IActiveCraftGameItemComponent>();
		if (existing is not null)
		{
			if (existing.Craft != craft || !craft.CanResumeCraft(worker, existing).Success)
			{
				Delay(zone, job, "The interrupted grave work cannot be resumed.");
				return;
			}

			craft.ResumeCraft(worker, existing);
		}
		else if (fill)
		{
			craft.BeginGraveCraft(worker, job.GraveId);
		}
		else
		{
			craft.BeginCraft(worker);
		}

		var active = worker.EffectsOfType<IActiveCraftEffect>().FirstOrDefault(x => x.Component.Craft == craft);
		if (active is null)
		{
			Delay(zone, job, "The bearers need a usable shovel, permission and a free place.");
			return;
		}

		job.ActiveWorkId = active.Component.Parent.Id;
		job.Delay = null;
		MortuaryService.Log(zone, job, worker, fill ? "Covering the grave" : "Cutting a grave");
	}

	internal static void PlotOpened(ICharacter actor, IGameItem grave, long workId)
	{
		if (MortuaryService.ForRoom(actor.Location) is not { } office ||
		    office.CommonRoomId != actor.Location.Id || office.BearerIds.LastOrDefault() != actor.Id)
		{
			return;
		}

		if (actor.Gameworld.EconomicZones.Get(office.ZoneId) is not { } zone) return;
		if (workId <= 0) return;
		var job = MortuaryService.Cases(zone).FirstOrDefault(x => x.ActiveWorkId == workId && x.GraveId == 0);
		if (job is null) return;
		job.GraveId = grave.Id;
		job.ActiveWorkId = 0;
		MortuaryService.Log(zone, job, actor, "Charitable grave opened", itemId: grave.Id);
	}
}
