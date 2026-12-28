#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Body.Disfigurements;
using MudSharp.Body.Traits;
using MudSharp.Character.Heritage;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Lending;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Magic.Lifecycle;
using MudSharp.NPC.Templates;
using NativeNpc = MudSharp.NPC.NPC;

namespace MudSharp.Economy.Civil;

internal static partial class DeathReturnService
{
	// A fresh autonomous identity. No account, equipment, keys, permissions, clan positions,
	// merits, secondary bodies, chargen roles, learned knowledge or on-load script is inherited.
	internal static SimpleCharacterTemplate Likeness(ICharacter dead, IRace race, IRoom room, bool hollow,
		DeathReturnPolicy policy)
	{
		var original = (SimpleCharacterTemplate)dead.GetCharacterTemplate();
		var skills = hollow ? new Dictionary<ITraitDefinition, double>() :
			original.SkillValues.ToDictionary(x => x.Item1, x => x.Item2);
		foreach (var (id, value) in hollow ? policy.HollowSkills : policy.ReturnedSkills)
		{
			if (dead.Gameworld.Traits.Get(id) is { TraitType: TraitType.Skill } skill)
				skills[skill] = Math.Max(skills.GetValueOrDefault(skill), value);
		}
		return original with
		{
			SkillValues = skills.Select(x => (x.Key, x.Value)).ToList(),
			SelectedAccents = hollow ? [] : original.SelectedAccents,
			SelectedNativeLanguage = hollow ? null : original.SelectedNativeLanguage,
			SelectedStartingLocation = room,
			SelectedRace = race,
			HealthStrategy = race.DefaultHealthStrategy,
			SelectedMerits = [],
			SelectedRoles = [],
			SelectedKnowledges = [],
			SelectedProstheses = [],
			SelectedScars = dead.Body.Scars.ToList(),
			SelectedTattoos = dead.Body.Tattoos
				.Select(x => (ISelectedTattoo)new SelectedTattoo(x.TattooTemplate, x.Bodypart, x.TextValues)).ToList(),
			SelectedEntityDescriptionPatterns = [],
			SelectedFullDesc = original.SelectedFullDesc + (hollow
				? "\nThe jaw hangs loose. The chest is still, and the hands open and close in slow succession."
				: "\nThere is a watchful stillness about the eyes. No breath stirs the chest."),
			SelectedSdesc = hollow ? original.SelectedSdesc + ", grey and slack-jawed" : original.SelectedSdesc
		};
	}

	private static void Issue(IEconomicZone zone, FuneralCase record, GameItem body, ICharacter dead,
		DeathReturnPolicy policy, IRoom room, GraveGameItemComponent? grave, bool hollow)
	{
		var world = zone.Gameworld;
		if (world.NpcTemplates.Get(hollow ? policy.HollowTemplateId : policy.ReturnedTemplateId) is not { } template ||
		    world.Races.Get(hollow ? policy.HollowRaceId : policy.ReturnedRaceId) is not { } race ||
		    race.BaseBody != dead.Race.BaseBody || record.Return is not { NpcId: 0, Spent: false } state ||
		    (state.Rites is not null) != hollow || !hollow && template.ArtificialIntelligences.Any()) return;

		var spec = Likeness(dead, race, room, hollow, policy);
		var npc = new NativeNpc(world, spec, template, deferInitialisation: true);
		var committed = false;
		try
		{
			npc.SetPreparedNativeNpcLocation(CharacterInstanceService.CreateDefaultSpawnLocation(room, RoomLayer.GroundLevel));
			npc.PrepareCommittedNativeNpc(spec, noNeeds: true);
			MortuaryService.Transfer(zone, record, () =>
			{
				if (!ReferenceEquals(record, MortuaryService.Find(zone, body.Id)) ||
				    record.Return != state || MortuaryService.Office(zone) is not { } office ||
				    !ReferenceEquals(office.Returns, policy) || policy.Paused ||
				    !ReferenceEquals(MortuaryService.Deceased(body), dead) ||
				    body.GetItemType<ICorpse>().Decay == DecayState.Skeletal ||
				    record.Status == FuneralStatus.RevivalReview || dead.Body.Id != state.BodyId ||
				    (hollow ? !Exposed(office, zone, record, body, grave, room) || !Witness(room) :
					    !IsHoldingRoom(room)))
					throw new InvalidOperationException("The remains, office or destination have changed.");

				using var handle = new FMDB();
				var db = FMDB.Context;
				if (SpellOwnedCorpseAnimationService.HasUnfinishedBorrow(db, body.Id) ||
				    !db.Characters.AsNoTracking().Any(x => x.Id == dead.Id && !x.IsArchived &&
					    x.Status == (int)CharacterStatus.Deceased && x.BodyId == state.BodyId))
					throw new InvalidOperationException("The deceased or their body has another claim.");

				if (hollow)
				{
					if (grave is not null)
					{
						var plot = BurialService.Plots(world).Single(x => x.ItemId == grave.Parent.Id);
						grave.RiseFromOpenGrave(body, plot);
					}
					else
					{
						if (SpellOwnedCreation.PersistedCorpseError(db, body.Id, dead.Id, state.BodyId, room.Id) is { } error)
							throw new InvalidOperationException(error);
						MortuaryService.EnlistTransfer(body, room);
						body.HideBorrowedCorpseForAnimation();
					}

					if (!ComponentItemTransfer.IsDetached(body))
						throw new InvalidOperationException("The body is still held elsewhere.");
				}

				var inserted = npc.DatabaseInsert();
				var model = (Models.Character)((Tuple<object, Models.Npc>)inserted).Item1;
				db.SaveChanges();
				if (model.Id <= 0 || model.BodyId is null || model.BodyId == state.BodyId || model.Id == dead.Id)
					throw new InvalidOperationException("The new actor has no independent identity.");
				npc.BindPreparedNativeNpcIdentity(inserted);
				record.Return = state with
				{
					NpcId = model.Id, CreatedUtc = RuntimeClock.UtcNow, OriginId = room.Id, ActivationPending = true
				};
				if (hollow)
				{
					record.Status = FuneralStatus.AtLarge;
					record.ReleasedTo = 0;
					record.DispatchAfterUtc = null;
					record.Delay = null;
					LoanService.AfterCommit(() => MortuaryService.CompleteReports(zone, body.Id, false));
				}

				MortuaryService.Log(zone, record, null, hollow ? "Hollow rose" : "Returned held",
					$"NPC #{model.Id} in room #{room.Id}.");
				// Both the actor and the claim exist before any event callback can run.
				LoanService.PublishOnCommit(() =>
				{
					npc.ActivatePreparedCommittedNativeNpc();
					npc.CommitPreparedNativeNpcIdentity();
					committed = true;
					Publish(zone, record, npc);
					npc.HandleEvent(EventType.NPCOnGameLoadFinished, npc);
					if (hollow)
						npc.OutputHandler.Handle(new EmoteOutput(new Emote("$0 lurches upright, arms hanging loose.", npc, npc)));
				});
			});
		}
		finally
		{
			if (!committed) npc.ReleaseUnpublishedNativeNpc();
		}
	}

	private static void Publish(IEconomicZone zone, FuneralCase record, NativeNpc npc)
	{
		if (record.Return is not { ActivationPending: true, Spent: false } state ||
		    npc.Id != state.NpcId || npc.State.IsDead() || npc.Location is not { } room) return;
		// Complete only missing memberships. A failing notification never authorises
		// another insertion, an extra loadout, or moving an already deployed NPC.
		if (zone.Gameworld.NPCs.Get(npc.Id) is null) zone.Gameworld.Add(npc, true);
		if (!room.Characters.Contains(npc)) room.Login(npc);
		npc.SetupEventSubscriptions();
		if (record.Return != state || !room.Characters.Contains(npc)) return;
		record.Return = state with { ActivationPending = false };
		MortuaryService.Save(zone, record);
	}

	private static void ResumePublication(IEconomicZone zone, FuneralCase record)
	{
		var state = record.Return!;
		var world = zone.Gameworld;
		if (world.NPCs.Get(state.NpcId) is NativeNpc loaded)
		{
			Publish(zone, record, loaded);
			return;
		}

		using var handle = new FMDB();
		var id = state.NpcId;
		if (FMDB.Context.Npcs.Any(x => x.CharacterId == id &&
		        x.Character.Status == (int)CharacterStatus.Active && !x.Character.IsArchived) &&
		    world.TryGetCharacter(id, true) is NativeNpc npc) Publish(zone, record, npc);
	}

	internal static bool IsWalkingBody(IGameItem body) => body.Id > 0 &&
		MortuaryService.ForCorpse(body) is
			{ Status: not FuneralStatus.RevivalReview, Return: { Spent: false, NpcId: > 0, Rites: not null } };

	internal static IGameItem? ObserveDeath(ICharacter actor, IRoom? room, RoomLayer layer)
	{
		if (ActorCase(actor) is not { Return.Spent: false } record ||
		    actor.Gameworld.EconomicZones.Get(record.ZoneId) is not { } zone) return null;
		try
		{
			return Finish(zone, record, room, layer);
		}
		catch (Exception error)
		{
			Report(error, $"Recovery deferred after the death of NPC #{actor.Id}");
			return null;
		}
	}

	private static void RecoverIfDead(IEconomicZone zone, FuneralCase record)
	{
		using var handle = new FMDB();
		var id = record.Return!.NpcId;
		var saved = FMDB.Context.Characters.AsNoTracking().Where(x => x.Id == id)
			.Select(x => new { x.Status, x.Location, x.RoomLayer }).SingleOrDefault();
		if (saved?.Status == (int)CharacterStatus.Deceased)
			Finish(zone, record, zone.Gameworld.Rooms.Get(saved.Location), (RoomLayer)saved.RoomLayer);
	}

	private static IGameItem? Finish(IEconomicZone zone, FuneralCase record, IRoom? location, RoomLayer layer)
	{
		var state = record.Return!;
		var world = zone.Gameworld;
		var restore = state.Rites is not null && record.Status != FuneralStatus.RevivalReview;
		var room = location is { Temporary: false } ? location : world.Rooms.Get(state.OriginId);
		var body = restore ? world.TryGetItem(record.CorpseId, true) as GameItem : null;
		if (restore && (room is null || body is null || !ComponentItemTransfer.IsDetached(body) ||
		                MortuaryService.Deceased(body) is not { } deceased || deceased.Id != record.CharacterId ||
		                deceased.Body.Id != state.BodyId || !IsWalkingBody(body))) return null;

		var ok = MortuaryService.Transfer(zone, record, () =>
		{
			if (record.Return != state || state.Spent) throw new InvalidOperationException("The body was already returned.");
			if (body is not null)
			{
				MortuaryService.EnlistTransfer(body, room!);
				using var permission = CivilProtection.AuthoriseTransfer(body);
				body.RoomLayer = room == location ? layer : RoomLayer.GroundLevel;
				room!.Insert(body, true);
				if (body.Location != room || !room.GameItems.Contains(body))
					throw new InvalidOperationException("The original remains could not be restored.");
			}
			record.Return = state with { Spent = true, ActivationPending = false };
			MortuaryService.Log(zone, record, null, restore ? "Remains recovered" : "Return ended",
				$"NPC #{state.NpcId}.");
		});
		return ok ? body : null;
	}

	private static void Withdraw(IEconomicZone zone, FuneralCase record)
	{
		var state = record.Return!;
		if (state.NpcId != 0)
		{
			if (zone.Gameworld.NPCs.Get(state.NpcId) is { } actor)
			{
				if (!actor.State.IsDead()) actor.Die();
				return;
			}

			RecoverIfDead(zone, record);
			return;
		}
		record.Return = state with { Spent = true };
		MortuaryService.Log(zone, record, null, "Revival cancelled the return");
	}
}
