#nullable enable
using System.Globalization;
using MudSharp.Accounts;
using System.Runtime.CompilerServices;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Shoppers;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.NPC;
using MudSharp.Server;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Wages;

/// <summary>World-thread operations. The civil register supplies durable, versioned records
/// and the cash ledger is the sole authority on spendable funds.</summary>
internal static partial class WageService
{
	internal const string GroupKind = "WageGroup";
	internal const string BookKind = "WageDesk";
	internal const string AccountKind = "WageAccount";
	internal const string ReceiptKind = "WageReceipt";
	private sealed record Commit(string Token);
	private static readonly ConditionalWeakTable<IFuturemud, object> Attached = new();
	internal static string Key(long id) => id.ToString(CultureInfo.InvariantCulture);
	internal static string Stamp(MudDateTime when) => when.GetDateTimeString();
	internal static MudDateTime Date(IFuturemud world, string s) =>
		MudDateTime.TryParseStored(s, world, out var result, out _) ? result :
			throw new InvalidOperationException("Invalid wage record date.");
	internal static IEconomicZone Zone(IFuturemud world, WageGroup group)
	{
		var zone = world.EconomicZones.Get(group.ZoneId);
		if (zone?.Currency?.Id != group.CurrencyId || !group.ValidPolicy)
			throw new InvalidOperationException("Review the wage group's currency and limits.");
		return zone;
	}

	internal static decimal Unit(ICurrency currency)
	{
		var unit = ShopSaleTerms.ChangeIncrement(currency);
		return unit > 0 ? unit : throw new InvalidOperationException("No denomination is available for wages.");
	}

	internal static IReadOnlyList<WageGroup> Groups(IFuturemud world) =>
		CivilRegistry.For(world).All<WageGroup>(GroupKind);

	internal static WageGroup? Group(IFuturemud world, long id) =>
		Groups(world).SingleOrDefault(x => x.Id == id);

	internal static WageGroup? ForClan(IFuturemud world, long clanId) =>
		Groups(world).SingleOrDefault(x => x.Status != WageStatus.Draft && x.Desks.Any(d => d.ClanId == clanId));

	internal static WageBook Book(IFuturemud world, WageGroup group, long clanId) =>
		CivilRegistry.For(world).Get<WageBook>(group.ZoneId, BookKind, Key(clanId)) ?? new WageBook(clanId);

	internal static WageAccount Account(IFuturemud world, long zoneId, long characterId) =>
		CivilRegistry.For(world).Get<WageAccount>(zoneId, AccountKind, Key(characterId)) ?? new WageAccount(characterId, zoneId);

	internal static WageAccount CurrentAccount(IFuturemud world, WageGroup group, long characterId, MudDateTime now)
	{
		var account = Account(world, group.ZoneId, characterId);
		var start = WagePolicy.Period(group, now);
		if (account.Period.Length > 0 && Date(world, account.Period) > start)
			throw new InvalidOperationException("The household is ahead of the calendar.");
		return account.NewPeriod(Stamp(start));
	}

	internal static void Save(IFuturemud world, WageGroup group) =>
		CivilRegistry.For(world).Put(group.ZoneId, GroupKind, Key(group.Id), group);

	internal static void Save(IFuturemud world, WageGroup group, WageBook book) =>
		CivilRegistry.For(world).Put(group.ZoneId, BookKind, Key(book.ClanId), book);

	internal static void Save(IFuturemud world, WageAccount account) =>
		CivilRegistry.For(world).Put(account.ZoneId, AccountKind, Key(account.CharacterId), account);

	internal static void Receipt(IFuturemud world, long zoneId, string key, WageReceipt receipt)
	{
		var registry = CivilRegistry.For(world);
		if (registry.Get<WageReceipt>(zoneId, ReceiptKind, key) is not null)
			throw new InvalidOperationException("Duplicate wage receipt.");
		registry.Put(zoneId, ReceiptKind, key, receipt);
	}

	// The commit marker is bounded (one per operation stream). The game thread
	// verifies an ambiguous reply before any following transaction can replace it.
	internal static T Atomic<T>(IFuturemud world, long zone, string stream, Func<T> run)
	{
		var token = Guid.NewGuid().ToString("N");
		var records = CivilRegistry.For(world);
		return LoanService.GuardedTransaction(world, () =>
		{
			var result = run();
			records.Put(zone, "WageCommit", stream, new Commit(token));
			return result;
		}, _ =>
		{
			using var independent = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			return records.GetFresh<Commit>(zone, "WageCommit", stream)?.Token == token;
		});
	}

	internal static bool Autonomous(ICharacter? actor) =>
		actor is INPC { IsPrimaryInstance: true, IsGuest: false, IsPlayerCharacter: false,
			Status: CharacterStatus.Active, Id: > 0, CharacterController: NPCController } &&
		!actor.State.IsDead() && !actor.State.IsInStatis() && !actor.AffectedBy<EmploymentStasisEffect>() &&
		!actor.AffectedBy<IPossessedBodyEffect>() && actor.Location is { Temporary: false } && !DeathReturnService.IsHoldingRoom(actor.Location) &&
		actor.Gameworld.SpellOwnedNpcs?.SuppressNativeRemains(actor) != true;

	internal static void Attach(IFuturemud world)
	{
		if (!CivilRegistry.For(world).HasRecords(GroupKind) || Attached.TryGetValue(world, out _)) return;
		Attached.Add(world, new object());
		world.HeartbeatManager.TenSecondHeartbeat += () => Tick(world);
	}

	internal static void Tick(IFuturemud world)
	{
		if (LoanService.GuardingSettlement) return;
		foreach (var current in Groups(world).Where(x => x.Collecting))
		{
			var group = current;
			try
			{
				var now = Zone(world, group).FinancialPeriodReferenceCalendar.CurrentDateTime;
				try
				{
					group = ReviewChoices(world, group, now);
				}
				catch (Exception error)
				{
					ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Wage shopping review #{group.Id} deferred", false));
				}

				foreach (var desk in group.Desks)
				{
					var book = Book(world, group, desk.ClanId);
					if (desk.Closed || book.Review || book.Claims.Length == 0 ||
					    book.LastAttempt.Length != 0 && Date(world, book.LastAttempt).Date >= now.Date ||
					    !book.Claims.Any(x => Date(world, x.CollectAfter) <= now)) continue;
					try
					{
						Atomic(world, group.ZoneId, $"collect:{desk.ClanId}", () => Collect(world, group, desk, now));
					}
					catch (Exception error)
					{
						// Each employer has its own transaction. A failed desk must not
						// prevent the remaining employers from paying their households.
						ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Wage desk #{desk.ClanId} deferred", false));
					}
				}

				if (!group.Commissioned && group.Status == WageStatus.Active && group.Sources.Any(x => !x.Retired) &&
				    group.Sources.Any(x => Account(world, group.ZoneId, x.CharacterId).Period.Length > 0))
					Commission(world, group, now);
			}
			catch (Exception error)
			{
				ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Wage group #{group.Id} deferred", false));
			}
		}
	}
}
