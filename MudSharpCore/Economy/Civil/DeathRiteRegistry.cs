#nullable enable

using System.Globalization;
using System.Runtime.CompilerServices;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Estates;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

/// <summary>One outstanding, interruptible ministry per officiant. Only a completed ministry
/// writes a receipt. The liturgy owns the delay and interruption handlers.</summary>
public static class DeathRiteRegistry
{
	private const string LivingKind = "LastRites";

	private sealed record Ministry(long ZoneId, long CharacterId, long BodyId, long CorpseId,
		long TargetId, string Rite, long PreviousDeath);

	private sealed record Ticket(string Key, Ministry Subject, IPerceivable Target, DateTime Started);
	internal sealed record Receipt(long ZoneId, long CharacterId, long BodyId, long PriestId, string Rite,
		string CaseKey, string CompletionKey, string Date, string? RecoveryUntil = null);

	private static readonly ConditionalWeakTable<ICharacter, Ticket> Pending = new();

	internal static bool HasReceipts(IEconomicZone zone) =>
		CivilRegistry.For(zone.Gameworld).All<Receipt>(LivingKind).Any(x => x.ZoneId == zone.Id);

	internal static string Key(long id) => id.ToString(CultureInfo.InvariantCulture);

	public static bool TryBegin(ICharacter priest, string riteKey, IPerceivable target,
		out string caseKey, out string reason)
	{
		caseKey = string.Empty;
		if (!Resolve(priest, riteKey, target, out var subject, out reason)) return false;
		caseKey = Guid.NewGuid().ToString("N");
		Pending.AddOrUpdate(priest, new Ticket(caseKey, subject!, target, RuntimeClock.UtcNow));
		return true;
	}

	public static bool TryComplete(ICharacter priest, string riteKey, IPerceivable target, string caseKey,
		string completionKey, out string reason)
	{
		reason = "That ministry is no longer in progress.";
		if (string.IsNullOrWhiteSpace(completionKey) || completionKey.Length > 128 ||
		    !Pending.TryGetValue(priest, out var ticket) || ticket.Key != caseKey ||
		    !ReferenceEquals(target, ticket.Target) || RuntimeClock.UtcNow - ticket.Started > TimeSpan.FromHours(1))
			return false;

		Pending.Remove(priest);
		if (!Resolve(priest, riteKey, target, out var subject, out reason)) return false;
		if (subject != ticket.Subject)
		{
			reason = "The person or remains have changed since you began.";
			return false;
		}

		if (priest.Gameworld.EconomicZones.Get(subject!.ZoneId) is not { } zone)
		{
			reason = "The receiving office is no longer available.";
			return false;
		}
		var receipt = new Receipt(zone.Id, subject.CharacterId, subject.BodyId, priest.Id, subject.Rite,
			caseKey, completionKey, FuneralCase.Now(zone).GetDateTimeString());
		if (subject.CorpseId == 0)
		{
			CivilRegistry.For(priest.Gameworld).Put(zone.Id, LivingKind, Key(subject.CharacterId), receipt);
			return true;
		}

		var record = MortuaryService.Find(zone, subject.CorpseId)!;
		record.Return = record.Return! with { Rites = receipt };
		MortuaryService.Log(zone, record, priest, "Commendation completed");
		return true;
	}

	private static bool Resolve(ICharacter priest, string key, IPerceivable target,
		out Ministry? subject, out string reason)
	{
		subject = null;
		reason = "The officiant and the subject must both be present.";
		if (priest.Location is null || !ReferenceEquals(priest.Location, target.Location) ||
		    target.RoomLayer != priest.RoomLayer || !priest.IsPrimaryInstance || priest.IsGuest ||
		    !priest.State.IsAble() || priest.Movement is not null || priest.Combat is not null ||
		    priest.Id <= 0 || target.Id <= 0) return false;

		var world = priest.Gameworld;
		IEconomicZone? zone;
		if (key.EqualTo("lastrites") && target is ICharacter patient)
		{
			reason = "Last rites are for a living person in mortal danger.";
			if (patient.Id == priest.Id || !patient.IsPrimaryInstance || patient.IsGuest ||
			    patient.Status != CharacterStatus.Active || patient.State.IsDead() ||
			    patient.Movement is not null || !InDanger(patient) ||
			    Estate.OfficeForDeath(patient) is not { } office ||
			    world.EconomicZones.Get(office.ZoneId) is not { } receiving ||
			    !MortuaryService.IsEligible(receiving, patient)) return false;
			zone = receiving;
			if (Current(zone, patient) is not null)
			{
				reason = "This person has already received last rites during this crisis.";
				return false;
			}

			subject = new Ministry(zone.Id, patient.Id, patient.Body.Id, 0, patient.Id, "lastrites",
				MortuaryService.Latest(patient)?.CorpseId ?? 0);
		}
		else if (key.EqualTo("commend") && target is IGameItem item)
		{
			reason = "Choose the actual remains or their occupied grave.";
			if (item.Deleted || item.Destroyed || item.ContainedIn is not null || item.InInventoryOf is not null ||
			    !priest.Location.GameItems.Contains(item)) return false;
			var corpse = item;
			if (item.GetItemType<GraveGameItemComponent>() is { } grave)
			{
				if (!BurialService.Available(world, item.Id) || grave.RoomId != priest.Location.Id ||
				    grave.Contents.Where(x => x.IsItemType<ICorpse>()).ToList() is not [var body] ||
				    !ReferenceEquals(body.ContainedIn, item)) return false;
				corpse = body;
			}

			if (MortuaryService.Deceased(corpse) is not { } deceased ||
			    MortuaryService.ForCorpse(corpse) is not { Return: { } state } record ||
			    record.Status == FuneralStatus.RevivalReview || record.CharacterId != deceased.Id ||
			    state.BodyId != deceased.Body.Id || state.NpcId != 0 || state.Spent ||
			    corpse.GetItemType<ICorpse>().Decay == DecayState.Skeletal ||
			    (zone = world.EconomicZones.Get(record.ZoneId)) is null) return false;
			if (state.Rites is not null)
			{
				reason = "The dead have already been commended.";
				return false;
			}

			subject = new Ministry(zone.Id, deceased.Id, state.BodyId, corpse.Id, item.Id, "commend", 0);
		}
		else
		{
			reason = "Choose a living patient for last rites or remains for commendation.";
			return false;
		}

		if (MortuaryService.Office(zone)?.Returns is not { } policy ||
		    !priest.ClanMemberships.Any(x => !x.IsArchivedMembership && x.Clan.Id == policy.ClergyClanId &&
			    policy.ClergyRankIds.Contains(x.Rank.Id)))
		{
			reason = "You do not hold the required priestly orders.";
			return false;
		}

		reason = string.Empty;
		return true;
	}

	internal static bool InDanger(ICharacter person) => person.HealthStrategy.IsCriticallyInjured(person);

	internal static Receipt? Current(IEconomicZone zone, ICharacter patient)
	{
		var receipt = CivilRegistry.For(zone.Gameworld).Get<Receipt>(zone.Id, LivingKind, Key(patient.Id));
		return receipt is not null && receipt.BodyId == patient.Body.Id &&
		       (receipt.RecoveryUntil is null || FuneralCase.Now(zone) < new MudDateTime(receipt.RecoveryUntil, zone.Gameworld))
			? receipt
			: null;
	}

	internal static void EndLife(IEconomicZone zone, long characterId)
	{
		CivilRegistry.For(zone.Gameworld).Remove(zone.Id, LivingKind, Key(characterId));
	}

	internal static void CheckRecoveries(IFuturemud world)
	{
		var registry = CivilRegistry.For(world);
		foreach (var receipt in registry.All<Receipt>(LivingKind))
		{
			if (world.EconomicZones.Get(receipt.ZoneId) is not { } zone) continue;
			if (receipt.RecoveryUntil is not null &&
			    FuneralCase.Now(zone) >= new MudDateTime(receipt.RecoveryUntil, world))
			{
				EndLife(zone, receipt.CharacterId);
				continue;
			}

			if (world.Actors.Get(receipt.CharacterId) is not { } patient) continue;
			if (patient.Body.Id != receipt.BodyId || patient.State.IsDead())
			{
				EndLife(zone, receipt.CharacterId);
				continue;
			}

			var inDanger = InDanger(patient);
			if (inDanger == (receipt.RecoveryUntil is null)) continue;
			registry.Put(zone.Id, LivingKind, Key(receipt.CharacterId),
				receipt with { RecoveryUntil = inDanger ? null : FuneralCase.AfterDays(zone, 1) });
		}
	}
}
