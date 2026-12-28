#nullable enable
using MudSharp.Community;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Estates;
using MudSharp.Economy.Lending;
using MudSharp.NPC;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	private static IEnumerable<WageGroup> Mandates(IFuturemud world, long id) =>
		Groups(world).Where(x => x.Status != WageStatus.Draft && x.Sources.Any(s => s.CharacterId == id));

	private static decimal Owed(IFuturemud world, WageGroup group, long id) =>
		group.Desks.Sum(x => Book(world, group, x.ClanId).Claims.Where(c => c.CharacterId == id).Sum(c => c.Owed));

	internal static bool BlocksRetirement(ICharacter actor) => BlocksRetirement(actor.Gameworld, actor.Id);

	internal static bool BlocksRetirement(IFuturemud? world, long id) =>
		world != null && Mandates(world, id).Any(group =>
			group.Sources.Any(x => !x.Retired && x.CharacterId == id) ||
			Owed(world, group, id) > 0 ||
			VirtualCashLedger.HasOutstandingBalance(Account(world, group.ZoneId, id)));

	internal static IEconomicZone[] EstateZones(ICharacter actor)
	{
		if (actor is not INPC { IsPrimaryInstance: true, IsGuest: false, IsPlayerCharacter: false }) return [];
		return Mandates(actor.Gameworld, actor.Id)
			.Select(g => actor.Gameworld.EconomicZones.Get(g.ZoneId))
			.OfType<IEconomicZone>().Where(x => x.EstatesEnabled).DistinctBy(x => x.Id).ToArray();
	}

	internal static void Freeze(ICharacter actor)
	{
		if (actor is not INPC { IsPrimaryInstance: true, IsGuest: false, IsPlayerCharacter: false }) return;
		foreach (var group in Mandates(actor.Gameworld, actor.Id))
		{
			var a = Account(actor.Gameworld, group.ZoneId, actor.Id);
			if (!a.Frozen) Save(actor.Gameworld, a with { Frozen = true });
		}
	}

	internal static void Bind(ICharacter actor, IEstate? estate)
	{
		if (estate == null) return;
		var world = actor.Gameworld;
		var group = Mandates(world, actor.Id).Single(g => g.ZoneId == estate.EconomicZone.Id);
		var a = Account(world, group.ZoneId, actor.Id);
		if (!a.Frozen || a.EstateId > 0) return;
		Save(world, a with { EstateId = estate.Id });
		var due = Owed(world, group, actor.Id);
		Receipt(world, group.ZoneId, $"estate:{estate.Id}", new WageReceipt(group.Id, actor.Id,
			Stamp(estate.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime), "Frozen", estate.Id,
			VirtualCashLedger.Balance(a, estate.EconomicZone.Currency), Detail: $"Unfunded claims {due} base units."));
	}

	private static WageAccount? Bound(IEstate estate)
	{
		if (!CivilRegistry.For(estate.Gameworld).HasRecords(AccountKind) || estate.Character is not INPC npc) return null;
		var a = Account(estate.Gameworld, estate.EconomicZone.Id, npc.Id);
		return a.Frozen && a.EstateId == estate.Id && estate.Id > 0 ? a : null;
	}

	internal static bool HasEstate(IEstate estate) => Bound(estate) != null;

	internal static decimal Realised(IEstate estate) => Bound(estate) is { Settled: false } a
		? VirtualCashLedger.Balance(a, estate.EconomicZone.Currency) : 0M;

	// Finalisation takes only recovered cash. Keep the original approved native claims
	// linked to this estate so a successor cannot inherit the employment mandate.
	internal static decimal CollectEstate(IEstate estate, IFrameworkItem? inheritor)
	{
		if (Bound(estate) is not { Settled: false } a) return 0M;
		if (!LoanService.GuardingSettlement) throw new InvalidOperationException("Probate requires a guarded settlement.");
		var world = estate.Gameworld;
		var group = Mandates(world, a.CharacterId).Single(x => x.ZoneId == a.ZoneId);
		var cash = Realised(estate);
		Transfer(estate, group, a, cash, $"probate:{estate.Id}", 0);
		Save(world, a with { Savings = 0, Held = 0, RoundingReserve = 0, SavingsRemainder = 0, LocalRemainder = 0, Settled = true, BeneficiaryId = inheritor?.Id ?? 0,
			BeneficiaryType = inheritor?.FrameworkItemType ?? "" });
		return cash;
	}

	private static void Transfer(IEstate estate, WageGroup group, WageAccount account, decimal amount,
		string key, long entry)
	{
		var zone = estate.EconomicZone;
		var now = zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		if (amount < 0 || group.CurrencyId != zone.Currency.Id)
			throw new InvalidOperationException("Invalid probate wage balance.");
		if (amount > 0 && !VirtualCashLedger.Debit(account, zone.Currency, amount, null, estate, "WageEstate",
			    "Household probate", null, now, out var error, estate, key))
			throw new InvalidOperationException(error);
		Receipt(estate.Gameworld, zone.Id, key, new WageReceipt(group.Id, account.CharacterId, Stamp(now),
			"Probate", estate.Id, amount, Reference: entry));
	}

	internal static void RecordClaimsCovered(IEstate estate)
	{
		if (Bound(estate) is { Settled: true } account)
			Save(estate.Gameworld, account with { ClaimsCovered = true });
	}

	internal static bool ReviewProbate(ICharacter officer, WageGroup group, long person, bool revival, string reason)
	{
		var world = officer.Gameworld;
		if (!officer.IsAdministrator(Accounts.PermissionLevel.SeniorAdmin) || string.IsNullOrWhiteSpace(reason) ||
		    !group.Sources.Any(x => x.CharacterId == person) || group.Status == WageStatus.Draft ||
		    CharacterInstanceIdentityComparer.IdentityId(officer) == person) return false;
		var zone = Zone(world, group);
		var account = Account(world, group.ZoneId, person);
		if (!account.Frozen || world.Estates.Get(account.EstateId) is not Estate estate ||
		    Bound(estate) != account || estate.EconomicZone != zone) return false;
		return Atomic(world, group.ZoneId, $"review:{person}", () =>
		{
			var tag = Guid.NewGuid().ToString("N");
			var amount = VirtualCashLedger.Balance(account, zone.Currency);
			if (revival)
			{
				if (!Autonomous(world.NPCs.Get(person)) || !estate.TryRestoreOrdinaryWages()) return false;
			}
			else
			{
				// A clerk can attest that the creditors have been dealt with. No
				// command here may nominate a different recipient or pay the clerk.
				if (!account.Settled || amount <= 0 || account.BeneficiaryType == officer.FrameworkItemType &&
				    account.BeneficiaryId == CharacterInstanceIdentityComparer.IdentityId(officer) ||
				    !estate.TryRouteLateWages(account.BeneficiaryType, account.BeneficiaryId, amount, true)) return false;
				Transfer(estate, group, account, amount, $"release:{tag}", 0);
				RecordClaimsCovered(estate);
			}
			Receipt(world, group.ZoneId, $"review:{tag}", new WageReceipt(group.Id, person,
				Stamp(zone.FinancialPeriodReferenceCalendar.CurrentDateTime), revival ? "Revival" : "Creditors resolved",
				estate.Id, amount, ActorId: officer.Id, Detail: reason));
			return true;
		});
	}

	private static void LatePayment(IFuturemud world, WageGroup group, WageAccount account, long entry, decimal amount)
	{
		if (!account.Settled || amount == 0) return;
		if (!account.Frozen || world.Estates.Get(account.EstateId) is not Estate estate ||
		    estate.EstateStatus != EstateStatus.Finalised || Bound(estate) == null ||
		    !estate.TryRouteLateWages(account.BeneficiaryType, account.BeneficiaryId, amount, account.ClaimsCovered))
		{
			Receipt(world, group.ZoneId, $"hold:{entry}", new WageReceipt(group.Id, account.CharacterId,
				Stamp(Zone(world, group).FinancialPeriodReferenceCalendar.CurrentDateTime), "Probate hold",
				account.EstateId, amount, Reference: entry, Detail: "Review late wages and the recorded beneficiary."));
			return;
		}
		Transfer(estate, group, account, amount, $"residual:{entry}", entry);
	}

	internal static bool ReconcileRevival(IEstate estate)
	{
		if (Bound(estate) is not { } a) return true;
		var world = estate.Gameworld;
		var group = Mandates(world, a.CharacterId).Single(x => x.ZoneId == a.ZoneId);
		if (a.Settled && (Owed(world, group, a.CharacterId) > 0 || VirtualCashLedger.HasOutstandingBalance(a))) return false;
		Save(world, a with { EstateId = 0, Frozen = false, Settled = false, ClaimsCovered = false, BeneficiaryId = 0, BeneficiaryType = "" });
		return true;
	}
}
