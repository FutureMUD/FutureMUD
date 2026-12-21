#nullable enable

using System.Xml.Linq;
using System.Text;
using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Property;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.Economy.Analytics;

public sealed partial class EconomyAnalyticsService : IEconomyAnalyticsService
{
	internal sealed class EconomyVolumeAggregateRow
	{
		public int ActivityType { get; init; }
		public long CurrencyId { get; init; }
		public int VolumeClassification { get; init; }
		public decimal PcIncomeGlobalBaseValue { get; init; }
		public decimal PcIncomeAmount { get; init; }
		public bool PcInvolved { get; init; }
		public long EventCount { get; init; }
		public decimal ExchangeAmount { get; init; }
		public decimal MovementAmount { get; init; }
		public decimal ExchangeGlobalBaseValue { get; init; }
		public decimal MovementGlobalBaseValue { get; init; }
		public decimal TotalGlobalBaseValue { get; init; }
	}

	private sealed record CharacterControlRecord(long Id, long? AccountId, bool IsAdminAvatar, bool IsGuest,
		bool IsNpc, long? BodyguardCharacterId);

	public const string SnapshotsEnabledConfiguration = "EconomyAnalyticsSnapshotsEnabled";
	public const string CashGiftsEnabledConfiguration = "EconomyAnalyticsCashGiftsEnabled";
	public const string SnapshotIntervalConfiguration = "EconomyAnalyticsSnapshotIntervalMinutes";
	public const string RolloverSnapshotsEnabledConfiguration = "EconomyAnalyticsRolloverSnapshotsEnabled";
	public const string GlobalDisplayCurrencyConfiguration = "EconomyAnalyticsGlobalDisplayCurrencyId";
	public static readonly TimeSpan MinimumSnapshotInterval = TimeSpan.FromHours(1.0);

	private readonly IFuturemud _gameworld;
	private readonly object _snapshotLock = new();
	private bool _initialised;
	private bool _snapshotInProgress;
	private long? _lastScheduledSnapshotId;
	private readonly object _pendingActivityLock = new();
	private readonly HashSet<EconomicActivityRecordItem> _pendingActivities = new();

	public EconomyAnalyticsService(IFuturemud gameworld)
	{
		_gameworld = gameworld;
	}

	public bool SnapshotsEnabled => _gameworld.GetStaticBool(SnapshotsEnabledConfiguration);
	public TimeSpan SnapshotInterval => TimeSpan.FromMinutes(
		Math.Max(MinimumSnapshotInterval.TotalMinutes,
			_gameworld.GetStaticDouble(SnapshotIntervalConfiguration)));
	public bool RolloverSnapshotsEnabled => _gameworld.GetStaticBool(RolloverSnapshotsEnabledConfiguration);
	public ICurrency GlobalDisplayCurrency
	{
		get
		{
			var firstCurrency = _gameworld.Currencies.FirstOrDefault() ??
			                    throw new InvalidOperationException(
				                    "Economy analytics requires at least one currency.");
			var configuredCurrency = _gameworld.Currencies.Get(
				_gameworld.GetStaticLong(GlobalDisplayCurrencyConfiguration));
			if (configuredCurrency?.BaseCurrencyToGlobalBaseCurrencyConversion > 0.0M)
			{
				return configuredCurrency;
			}

			if (firstCurrency.BaseCurrencyToGlobalBaseCurrencyConversion > 0.0M)
			{
				return firstCurrency;
			}

			return _gameworld.Currencies.FirstOrDefault(x =>
			           x.BaseCurrencyToGlobalBaseCurrencyConversion > 0.0M) ??
			       throw new InvalidOperationException(
				       "Economy analytics requires at least one currency with a positive global-base conversion factor.");
		}
	}
	public DateTime? LastSnapshotUtc { get; private set; }
	public DateTime? LastPeriodicSnapshotUtc { get; private set; }
	private DateTime _baselineDueUtc = DateTime.UtcNow;
	public DateTime? NextPeriodicSnapshotUtc => !SnapshotsEnabled
		? null
		: LastPeriodicSnapshotUtc.HasValue
			? EconomyAnalyticsMath.NextPeriodicDue(LastPeriodicSnapshotUtc.Value, SnapshotInterval)
			: _baselineDueUtc;
	public DateTime? ActivityCoverageStartUtc { get; private set; }

	private DateTime? _issuanceCoverageStartUtc;

	public void Initialise()
	{
		if (_initialised)
		{
			return;
		}

		using (new FMDB())
		{
			LastSnapshotUtc = FMDB.Context.EconomySnapshots
				.AsNoTracking()
				.Max(x => (DateTime?)x.RealDateTime);
			var lastScheduled = FMDB.Context.EconomySnapshots
				.AsNoTracking()
				.Where(x => x.Reason == (int)EconomySnapshotReason.Periodic ||
				            x.Reason == (int)EconomySnapshotReason.Baseline)
				.OrderByDescending(x => x.RealDateTime)
				.ThenByDescending(x => x.Id)
				.Select(x => new { x.Id, x.RealDateTime })
				.FirstOrDefault();
			LastPeriodicSnapshotUtc = lastScheduled?.RealDateTime;
			_lastScheduledSnapshotId = lastScheduled?.Id;
			ActivityCoverageStartUtc = FMDB.Context.EconomicActivityRecords
				.AsNoTracking()
				.Min(x => (DateTime?)x.RealDateTime);
			InitialiseRetentionStatus(FMDB.Context);
			const string coverageKey = "EconomyIssuanceCoverageStartUtc";
			var coverage = FMDB.Context.StaticConfigurations.Find(coverageKey);
			if (coverage is null)
			{
				_issuanceCoverageStartUtc = DateTime.UtcNow;
				FMDB.Context.StaticConfigurations.Add(new Models.StaticConfiguration
				{
					SettingName = coverageKey, Definition = _issuanceCoverageStartUtc.Value.ToString("O")
				});
				FMDB.Context.SaveChanges();
			}
			else if (DateTime.TryParse(coverage.Definition, System.Globalization.CultureInfo.InvariantCulture,
				         System.Globalization.DateTimeStyles.RoundtripKind, out var started))
			{
				_issuanceCoverageStartUtc = started.ToUniversalTime();
			}
		}

		_gameworld.HeartbeatManager.FuzzyMinuteHeartbeat += CheckSnapshotSchedule;
		_gameworld.HeartbeatManager.FuzzyMinuteHeartbeat += CheckRetentionSchedule;
		_initialised = true;
		if (SnapshotsEnabled && LastSnapshotUtc is null)
		{
			TakeSnapshot(EconomySnapshotReason.Baseline);
		}
	}

	private void CheckSnapshotSchedule()
	{
		if (_gameworld.DiscordConnection is { } discord)
		{
			using var digest = PersistenceTimer.Start((_gameworld as IRuntimePerformanceMonitorProvider)?.RuntimePerformanceMonitor,
				RuntimePersistenceStage.EconomyDigestCheck, 1);
			discord.CheckEconomyRiskDigest();
			digest?.Complete();
		}

		if (!SnapshotsEnabled || _snapshotInProgress)
		{
			return;
		}

		if (LastPeriodicSnapshotUtc is null || DateTime.UtcNow >=
		    EconomyAnalyticsMath.NextPeriodicDue(LastPeriodicSnapshotUtc.Value, SnapshotInterval))
		{
			TakeSnapshot(LastPeriodicSnapshotUtc is null
				? EconomySnapshotReason.Baseline
				: EconomySnapshotReason.Periodic);
		}
	}

	// The journal stores 500 Unicode characters. Take the fast path for ordinary receipts.
	private static string? FitJournalReference(string? text)
	{
		if (text is null || text.Length <= 500) return text;
		var length = 0;
		foreach (var rune in text.EnumerateRunes().Take(500))
		{
			length += rune.Utf16SequenceLength;
		}
		return length == text.Length ? text : text[..length];
	}

	public void RecordActivity(EconomicActivityEvent activity)
	{
		if ((activity.Amount == 0.0M && activity.Classification != EconomicVolumeClassification.None) || activity.ActivityType == EconomicActivityType.CashGift &&
		    !_gameworld.GetStaticBool(CashGiftsEnabledConfiguration))
		{
			return;
		}

		var currency = _gameworld.Currencies.Get(activity.CurrencyId);
		if (currency is null)
		{
			return;
		}

		var zone = activity.EconomicZoneId.HasValue
			? _gameworld.EconomicZones.Get(activity.EconomicZoneId.Value)
			: null;
		var mudDate = zone?.FinancialPeriodReferenceCalendar.CurrentDate;
		var now = DateTime.UtcNow;
		var dbRecord = new Models.EconomicActivityRecord
		{
			RealDateTime = now,
			EconomicZoneId = zone?.Id,
			CurrencyId = currency.Id,
			FinancialPeriodId = zone?.CurrentFinancialPeriod?.Id,
			MudCalendarId = zone?.FinancialPeriodReferenceCalendar.Id,
			MudYear = mudDate?.Year,
			MudMonth = mudDate?.Month.NominalOrder,
			MudWeek = mudDate is null ? null : mudDate.DayNumberInYear() / 7,
			MudDay = mudDate?.Day,
			MudDateTime = zone?.ZoneForTimePurposes.DateTime().GetDateTimeString(),
			ActivityType = (int)activity.ActivityType,
			VolumeClassification = (int)activity.Classification,
			Amount = Math.Abs(activity.Amount),
			GlobalBaseValue = Math.Abs(activity.Amount) * currency.BaseCurrencyToGlobalBaseCurrencyConversion,
			SourceId = activity.SourceId,
			SourceType = activity.SourceType,
			SourceControlBucket = (int)ResolveControl(activity.SourceType, activity.SourceId),
			DestinationId = activity.DestinationId,
			DestinationType = activity.DestinationType,
			DestinationControlBucket = (int)ResolveControl(activity.DestinationType, activity.DestinationId),
			ReferenceId = activity.ReferenceId,
			ReferenceType = activity.ReferenceType,
			ReferenceText = FitJournalReference(activity.ReferenceText)
		};
		// A settlement which owns an EF transaction must commit (or roll back) its evidence with the money.
		if (FMDB.Connection is not null)
		{
			using var scope = new FMDB();
			if (FMDB.Context.Database.CurrentTransaction is not null)
			{
				FMDB.Context.EconomicActivityRecords.Add(dbRecord);
				return;
			}
		}

		var pending = new EconomicActivityRecordItem(_gameworld, dbRecord);
		pending.IdRegistered += PendingActivityIdRegistered;
		var previousCoverageStartUtc = ActivityCoverageStartUtc;
		lock (_pendingActivityLock)
		{
			_pendingActivities.Add(pending);
		}
		ActivityCoverageStartUtc ??= now;
		if (LoanService.GuardingSettlement)
		{
			LoanService.OnRollback(() =>
			{
				_gameworld.SaveManager.Abort(pending);
				lock (_pendingActivityLock)
				{
					_pendingActivities.Remove(pending);
				}

				ActivityCoverageStartUtc = previousCoverageStartUtc;
			});
		}
	}

	private void PendingActivityIdRegistered(MudSharp.Framework.Save.ILateInitialisingItem item)
	{
		lock (_pendingActivityLock)
		{
			_pendingActivities.Remove((EconomicActivityRecordItem)item);
		}
	}

	public EconomicControlBucket ResolveControl(string? frameworkItemType, long? frameworkItemId)
	{
		return ResolveControl(frameworkItemType, frameworkItemId, new Dictionary<long, EconomicControlBucket>());
	}

	private EconomicControlBucket ResolveControl(string? frameworkItemType, long? frameworkItemId,
		Dictionary<long, EconomicControlBucket> characterControlCache)
	{
		if (string.IsNullOrWhiteSpace(frameworkItemType) || !frameworkItemId.HasValue)
		{
			return EconomicControlBucket.Unclaimed;
		}

		if (frameworkItemType.EqualTo("Character") || frameworkItemType.EqualTo("ICharacter"))
		{
			return ResolveCharacterControl(frameworkItemId.Value, characterControlCache);
		}

		if (frameworkItemType.EqualTo("EconomicZone"))
		{
			var clan = _gameworld.EconomicZones.Get(frameworkItemId.Value)?.ControllingClan;
			return clan?.Memberships.Any(x => !x.IsArchivedMembership &&
				x.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageEconomicZones) &&
				ResolveCharacterControl(x.MemberId, characterControlCache) == EconomicControlBucket.DirectPc) == true
				? EconomicControlBucket.SharedPcControlled
				: EconomicControlBucket.Institutional;
		}

		if (frameworkItemType.EqualTo("Clan") || frameworkItemType.EqualTo("IClan"))
		{
			var clan = _gameworld.Clans.Get(frameworkItemId.Value);
			if (clan is null)
			{
				return EconomicControlBucket.Institutional;
			}

			return clan.Memberships.Any(x =>
				!x.IsArchivedMembership &&
				(x.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageBankAccounts) ||
				 x.NetPrivileges.HasFlag(ClanPrivilegeType.CanViewTreasury) ||
				 x.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageClanProperty)) &&
				ResolveCharacterControl(x.MemberId, characterControlCache) == EconomicControlBucket.DirectPc)
				? EconomicControlBucket.SharedPcControlled
				: EconomicControlBucket.Institutional;
		}

		if (frameworkItemType.EqualTo("Shop") || frameworkItemType.EqualTo("IShop"))
		{
			var shop = _gameworld.Shops.Get(frameworkItemId.Value);
			return shop is not null && shop.ActiveEmploymentContracts()
				.Where(x => x.Role is EmploymentRole.Manager or EmploymentRole.Proprietor)
				.Any(x => ResolveCharacterControl(x.Employee.Id, characterControlCache) == EconomicControlBucket.DirectPc)
				? EconomicControlBucket.SharedPcControlled
				: EconomicControlBucket.Institutional;
		}

		if (frameworkItemType.EqualTo("Property") || frameworkItemType.EqualTo("IProperty"))
		{
			var property = _gameworld.Properties.Get(frameworkItemId.Value);
			if (property is null)
			{
				return EconomicControlBucket.Institutional;
			}

			var controls = property.PropertyOwners
				.Select(x => ResolveControl(x.OwnerFrameworkItemType, x.OwnerId, characterControlCache))
				.Append(property.Lease is null
					? EconomicControlBucket.Institutional
					: ResolveControl(property.Lease.Leaseholder.FrameworkItemType, property.Lease.Leaseholder.Id,
						characterControlCache));
			return controls.Any(IsPcControlled)
				? EconomicControlBucket.SharedPcControlled
				: EconomicControlBucket.Institutional;
		}

		return EconomicControlBucket.Institutional;
	}

	private EconomicControlBucket ResolveCharacterControl(long characterId,
		Dictionary<long, EconomicControlBucket> characterControlCache)
	{
		if (characterControlCache.TryGetValue(characterId, out var known)) return known;
		// Hot postings usually name a present character. Only an offline holder (or a bodyguard
		// whose control chain needs resolving) needs the persisted identity lookup.
		if (_gameworld.Characters?.Get(characterId) is { } present &&
		    present is not MudSharp.NPC.INPC { BodyguardingCharacterID: not null })
		{
			return characterControlCache[characterId] = present.IsAdministrator()
				? EconomicControlBucket.Staff
				: present.IsGuest || present is MudSharp.NPC.INPC
					? EconomicControlBucket.Npc
					: present.Account is not null ? EconomicControlBucket.DirectPc : EconomicControlBucket.Ambiguous;
		}
		PreloadCharacterControls([characterId], characterControlCache);
		return characterControlCache.GetValueOrDefault(characterId, EconomicControlBucket.Ambiguous);
	}

	private void PreloadCharacterControls(IEnumerable<long> characterIds,
		Dictionary<long, EconomicControlBucket> characterControlCache)
	{
		var requestedIds = characterIds
			.Where(x => x > 0 && !characterControlCache.ContainsKey(x))
			.Distinct()
			.ToList();
		if (requestedIds.Count == 0)
		{
			return;
		}

		var records = new Dictionary<long, CharacterControlRecord>();
		var pendingIds = requestedIds.ToHashSet();
		using (new FMDB())
		{
			while (pendingIds.Count > 0)
			{
				var batchIds = pendingIds.Take(1000).ToList();
				pendingIds.ExceptWith(batchIds);
				var characters = FMDB.Context.Characters
					.AsNoTracking()
					.Where(x => batchIds.Contains(x.Id))
					.Select(x => new { x.Id, x.AccountId, x.IsAdminAvatar })
					.ToList();
				var guestIds = FMDB.Context.Guests
					.AsNoTracking()
					.Where(x => batchIds.Contains(x.CharacterId))
					.Select(x => x.CharacterId)
					.ToHashSet();
				var npcs = FMDB.Context.Npcs
					.AsNoTracking()
					.Where(x => batchIds.Contains(x.CharacterId))
					.Select(x => new { x.CharacterId, x.BodyguardCharacterId })
					.ToDictionary(x => x.CharacterId);
				foreach (var character in characters)
				{
					var npc = npcs.GetValueOrDefault(character.Id);
					var record = new CharacterControlRecord(character.Id, character.AccountId,
						character.IsAdminAvatar, guestIds.Contains(character.Id), npc is not null,
						npc?.BodyguardCharacterId);
					records[record.Id] = record;
					if (record.BodyguardCharacterId is { } bodyguardId &&
					    !characterControlCache.ContainsKey(bodyguardId) && !records.ContainsKey(bodyguardId))
					{
						pendingIds.Add(bodyguardId);
					}
				}
			}
		}

		foreach (var characterId in requestedIds)
		{
			ResolveCharacterControlRecord(characterId, records, characterControlCache, []);
		}
	}

	private static EconomicControlBucket ResolveCharacterControlRecord(long characterId,
		IReadOnlyDictionary<long, CharacterControlRecord> records,
		Dictionary<long, EconomicControlBucket> characterControlCache, HashSet<long> resolving)
	{
		if (characterControlCache.TryGetValue(characterId, out var cached))
		{
			return cached;
		}

		if (!records.TryGetValue(characterId, out var character))
		{
			return characterControlCache[characterId] = EconomicControlBucket.Ambiguous;
		}

		if (!resolving.Add(characterId))
		{
			return EconomicControlBucket.Npc;
		}

		var result = character.IsAdminAvatar
			? EconomicControlBucket.Staff
			: character.IsGuest
				? EconomicControlBucket.Npc
				: !character.IsNpc
					? character.AccountId.HasValue
						? EconomicControlBucket.DirectPc
						: EconomicControlBucket.Ambiguous
					: character.BodyguardCharacterId is { } bodyguardId &&
					  ResolveCharacterControlRecord(bodyguardId, records, characterControlCache, resolving) ==
					  EconomicControlBucket.DirectPc
						? EconomicControlBucket.SharedPcControlled
						: EconomicControlBucket.Npc;
		resolving.Remove(characterId);
		return characterControlCache[characterId] = result;
	}

	private static bool IsPcControlled(EconomicControlBucket bucket)
	{
		return bucket is EconomicControlBucket.DirectPc or EconomicControlBucket.SharedPcControlled;
	}

	public IReadOnlyList<EconomyHolding> GetCurrentHoldings(long? economicZoneId = null, long? currencyId = null)
	{
		var holdings = new List<EconomyHolding>();
		var bankAccounts = _gameworld.BankAccounts
			.Where(x => x.CurrentBalance != 0.0M)
			.Where(x => !economicZoneId.HasValue || x.Bank.EconomicZone.Id == economicZoneId)
			.Where(x => !currencyId.HasValue || x.Currency.Id == currencyId)
			.ToList();
		var characterControlCache = new Dictionary<long, EconomicControlBucket>();
		PreloadCharacterControls(bankAccounts
			.Where(x => x.AccountOwnerFrameworkItemType.EqualTo("Character") ||
			            x.AccountOwnerFrameworkItemType.EqualTo("ICharacter"))
			.Select(x => x.AccountOwnerId), characterControlCache);
		AddPhysicalCashHoldings(holdings, characterControlCache);
		var loans = Lending.LoanService.Balances(_gameworld, economicZoneId, currencyId);
		foreach (var pawn in Lending.LoanService.RetainedPawns(_gameworld, economicZoneId, currencyId))
		{
			holdings.Add(CreateHolding(pawn.ZoneId, _gameworld.Currencies.Get(pawn.CurrencyId) ??
				throw new InvalidOperationException($"Missing pawn currency #{pawn.CurrencyId}."), EconomyHoldingMetric.RetainedGoods,
				ResolveControl(pawn.LenderType, pawn.LenderId, characterControlCache), pawn.Value, pawn.LenderId,
				pawn.LenderType, $"Retained item #{pawn.ItemId}"));
		}
		PreloadCharacterControls(loans.Select(x => x.BorrowerId).Distinct(), characterControlCache);
		foreach (var loan in loans)
		{
			var currency = _gameworld.Currencies.Get(loan.CurrencyId);
			var borrower = ResolveControl("Character", loan.BorrowerId, characterControlCache);
			var receivable = loan.Principal + loan.Interest;
			if (receivable <= 0 && loan.Surplus <= 0) continue;
			if (currency is null) throw new InvalidOperationException($"Loan #{loan.Id} references missing currency #{loan.CurrencyId}.");
			if (receivable > 0)
			{
				holdings.Add(CreateHolding(loan.EconomicZoneId, currency, EconomyHoldingMetric.LoanDebt,
					borrower, receivable, loan.BorrowerId, "Character", $"Loan #{loan.Id}"));
				holdings.Add(CreateHolding(loan.EconomicZoneId, currency, EconomyHoldingMetric.LoanReceivable,
					ResolveControl(loan.LenderType, loan.LenderId, characterControlCache), receivable, loan.LenderId,
					loan.LenderType, $"Loan #{loan.Id}"));
			}
			if (loan.Surplus > 0)
				holdings.Add(CreateHolding(loan.EconomicZoneId, currency, EconomyHoldingMetric.LoanSurplus,
					borrower, loan.Surplus, loan.BorrowerId, "Character", $"Loan #{loan.Id} surplus payable"));
		}

		foreach (var account in bankAccounts)
		{
			var amount = account.CurrentBalance;
			var metric = amount >= 0.0M ? EconomyHoldingMetric.BankDeposits : EconomyHoldingMetric.BankDebt;
			holdings.Add(CreateHolding(account.Bank.EconomicZone.Id, account.Currency, metric,
				ResolveControl(account.AccountOwnerFrameworkItemType, account.AccountOwnerId, characterControlCache),
				Math.Abs(amount), account.AccountOwnerId, account.AccountOwnerFrameworkItemType,
				account.AccountReference));
		}

		foreach (var bank in _gameworld.Banks
		         .Where(x => !economicZoneId.HasValue || x.EconomicZone.Id == economicZoneId))
		{
			foreach (var reserve in bank.CurrencyReserves
			         .Where(x => !currencyId.HasValue || x.Key.Id == currencyId))
			{
				holdings.Add(CreateHolding(bank.EconomicZone.Id, reserve.Key, EconomyHoldingMetric.BankReserves,
					EconomicControlBucket.Institutional, reserve.Value, bank.Id, bank.FrameworkItemType, bank.Name));
			}
		}

		foreach (var shop in _gameworld.Shops
		         .Where(x => x.CashBalance != 0.0M)
		         .Where(x => !economicZoneId.HasValue || x.EconomicZone.Id == economicZoneId)
		         .Where(x => !currencyId.HasValue || x.Currency.Id == currencyId))
		{
			holdings.Add(CreateHolding(shop.EconomicZone.Id, shop.Currency, EconomyHoldingMetric.VirtualBalance,
				ResolveControl(shop.FrameworkItemType, shop.Id, characterControlCache), shop.CashBalance, shop.Id,
				shop.FrameworkItemType, shop.Name));
		}

		foreach (var zone in _gameworld.EconomicZones.Where(x => x.TotalRevenueHeld != 0M &&
			         (!economicZoneId.HasValue || economicZoneId == x.Id) &&
			         (!currencyId.HasValue || currencyId == x.Currency.Id)))
		{
			holdings.Add(CreateHolding(zone.Id, zone.Currency, EconomyHoldingMetric.VirtualBalance,
				ResolveControl(zone.FrameworkItemType, zone.Id, characterControlCache), zone.TotalRevenueHeld,
				zone.Id, zone.FrameworkItemType, $"{zone.Name} held revenue"));
		}

		using (new FMDB())
		{
			// Revenue is mirrored in the zone. Shop working funds are separate from
			// the shop's rounding balance and the physical coins in its registers.
			var virtualBalanceQuery = FMDB.Context.VirtualCashBalances
				.AsNoTracking()
				.Where(x => x.Balance != 0.0M && x.OwnerType != "EconomicZone");
			if (currencyId.HasValue)
			{
				virtualBalanceQuery = virtualBalanceQuery.Where(x => x.CurrencyId == currencyId);
			}

			var virtualBalances = virtualBalanceQuery.ToList();
			foreach (var balance in virtualBalances)
			{
				var currency = _gameworld.Currencies.Get(balance.CurrencyId);
				if (currency is null)
				{
					continue;
				}

				var zoneId = ResolveEconomicZone(balance.OwnerType, balance.OwnerId);
				holdings.Add(CreateHolding(zoneId, currency, EconomyHoldingMetric.VirtualBalance,
					ResolveControl(balance.OwnerType, balance.OwnerId, characterControlCache), balance.Balance, balance.OwnerId,
					balance.OwnerType, balance.OwnerType.EqualTo("Shop")
						? $"Shop #{balance.OwnerId:N0} working funds"
						: $"{balance.OwnerType} #{balance.OwnerId:N0}"));
			}
		}

		var recoveries = loans.Where(x => x.Status == "Recovery" && x.SecurityKey != null)
			.ToDictionary(x => x.SecurityKey, x => x.BorrowerId);
		foreach (var property in _gameworld.Properties
		         .Where(x => !economicZoneId.HasValue || x.EconomicZone.Id == economicZoneId)
		         .Where(x => !currencyId.HasValue || x.EconomicZone.Currency.Id == currencyId))
		{
			var value = property.SaleOrder is { ShowForSale: true }
				? property.SaleOrder.ReservePrice
				: property.LastSaleValue;
			if (value <= 0.0M)
			{
				continue;
			}

			if (recoveries.TryGetValue($"Property:{property.Id}", out var borrowerId))
			{
				holdings.Add(CreateHolding(property.EconomicZone.Id, property.EconomicZone.Currency, EconomyHoldingMetric.PropertyEquity,
					ResolveControl("Character", borrowerId, characterControlCache), value, borrowerId, "Character", property.Name));
				continue;
			}
			foreach (var owner in property.PropertyOwners)
			{
				var amount = value * owner.ShareOfOwnership;
				holdings.Add(CreateHolding(property.EconomicZone.Id, property.EconomicZone.Currency,
					EconomyHoldingMetric.PropertyEquity,
					ResolveControl(owner.OwnerFrameworkItemType, owner.OwnerId, characterControlCache), amount, owner.OwnerId,
					owner.OwnerFrameworkItemType, property.Name));
			}
		}

		if (!economicZoneId.HasValue && !currencyId.HasValue) return holdings;
		return holdings
			.Where(x => (!economicZoneId.HasValue || x.EconomicZoneId == economicZoneId) &&
			            (!currencyId.HasValue || x.CurrencyId == currencyId))
			.ToList();
	}

	private EconomyHolding CreateHolding(long? zoneId, ICurrency currency, EconomyHoldingMetric metric,
		EconomicControlBucket bucket, decimal amount, long? controllerId = null, string? controllerType = null,
		string? description = null)
	{
		return new EconomyHolding(zoneId, currency.Id, metric, bucket, amount,
			amount * currency.BaseCurrencyToGlobalBaseCurrencyConversion, controllerId, controllerType, description);
	}

	private void AddPhysicalCashHoldings(List<EconomyHolding> holdings,
		Dictionary<long, EconomicControlBucket> characterControlCache)
	{
		using (new FMDB())
		{
			var currencyComponents = (from component in FMDB.Context.GameItemComponents.AsNoTracking()
				join prototype in FMDB.Context.GameItemComponentProtos.AsNoTracking()
					on new { Id = component.GameItemComponentProtoId, Revision = component.GameItemComponentProtoRevision }
					equals new { prototype.Id, Revision = prototype.RevisionNumber }
				join item in FMDB.Context.GameItems.AsNoTracking() on component.GameItemId equals item.Id
				where prototype.Type == "Currency Pile" || prototype.Type == "Currency"
				select new
				{
					component.GameItemId,
					component.Definition,
					item.ContainerId,
					item.OwnerId,
					item.OwnerType
				}).ToList();
			if (currencyComponents.Count == 0) return;

			var coinValues = FMDB.Context.Coins
				.AsNoTracking()
				.ToDictionary(x => x.Id, x => (x.CurrencyId, x.Value));
			var itemCustody = currencyComponents.ToDictionary(x => x.GameItemId,
				x => (x.ContainerId, x.OwnerId, OwnerType: (string?)x.OwnerType));
			var parentIds = itemCustody.Values
				.Select(x => x.ContainerId)
				.Where(x => x.HasValue)
				.Select(x => x!.Value)
				.Where(x => !itemCustody.ContainsKey(x))
				.ToHashSet();
			while (parentIds.Count > 0)
			{
				var nextParentIds = new HashSet<long>();
				foreach (var batch in parentIds.Chunk(1000))
				{
					var ids = batch.ToList();
					var parents = FMDB.Context.GameItems
						.AsNoTracking()
						.Where(x => ids.Contains(x.Id))
						.Select(x => new { x.Id, x.ContainerId, x.OwnerId, x.OwnerType })
						.ToList();
					foreach (var parent in parents)
					{
						itemCustody[parent.Id] = (parent.ContainerId, parent.OwnerId, parent.OwnerType);
						if (parent.ContainerId is { } nextParentId && !itemCustody.ContainsKey(nextParentId))
						{
							nextParentIds.Add(nextParentId);
						}
					}
				}

				parentIds = nextParentIds;
			}

			// Resolve each custody chain once, preserving component order and cycle handling.
			var roots = currencyComponents.Select(x => RootItemId(x.GameItemId, itemCustody)).ToArray();
			var rootIds = roots.ToHashSet();
			var bodyItems = new Dictionary<long, long>();
			var cellItems = new Dictionary<long, long>();
			var tillItems = new Dictionary<long, long>();
			foreach (var batch in rootIds.Chunk(1000))
			{
				var ids = batch.ToList();
				foreach (var row in FMDB.Context.BodiesGameItems.AsNoTracking()
					         .Where(x => ids.Contains(x.GameItemId))
					         .Select(x => new { x.GameItemId, x.BodyId }))
				{
					bodyItems[row.GameItemId] = row.BodyId;
				}

				foreach (var row in FMDB.Context.RoomsGameItems.AsNoTracking()
					         .Where(x => ids.Contains(x.GameItemId))
					         .Select(x => new { x.GameItemId, x.RoomId }))
				{
					cellItems[row.GameItemId] = row.RoomId;
				}

				foreach (var row in FMDB.Context.ShopsTills.AsNoTracking()
					         .Where(x => ids.Contains(x.GameItemId))
					         .Select(x => new { x.GameItemId, x.ShopId }))
				{
					tillItems[row.GameItemId] = row.ShopId;
				}
			}

			var bodyCustodians = new Dictionary<long, (long CharacterId, long? RoomId)>();
			var bodyIds = bodyItems.Values.ToHashSet();
			foreach (var batch in bodyIds.Chunk(1000))
			{
				var ids = batch.ToList();
				foreach (var character in FMDB.Context.Characters.AsNoTracking()
					         .Where(x => !x.IsArchived && x.BodyId != null && ids.Contains(x.BodyId.Value))
					         .Select(x => new { BodyId = x.BodyId!.Value, x.Id, x.Location }))
				{
					bodyCustodians.TryAdd(character.BodyId, (character.Id, character.Location));
				}

				var missingIds = ids.Where(x => !bodyCustodians.ContainsKey(x)).ToList();
				if (missingIds.Count == 0) continue;
				foreach (var instance in FMDB.Context.CharacterInstances.AsNoTracking()
					         .Where(x => missingIds.Contains(x.BodyId) && x.IsControllable)
					         .Select(x => new
					         {
						         x.BodyId,
						         CharacterId = x.PrimaryCharacterId ?? x.CharacterId,
						         x.LocationId
					         }))
				{
					bodyCustodians.TryAdd(instance.BodyId, (instance.CharacterId, instance.LocationId));
				}
			}

			PreloadCharacterControls(bodyCustodians.Values.Select(x => x.CharacterId), characterControlCache);
			var relevantRoomIds = cellItems.Values.ToHashSet();
			var treasuryRooms = new Dictionary<long, List<long>>();
			var propertyRooms = new Dictionary<long, List<long>>();
			foreach (var batch in relevantRoomIds.Chunk(1000))
			{
				var ids = batch.ToList();
				foreach (var row in FMDB.Context.ClansTreasuryRooms.AsNoTracking()
					         .Where(x => ids.Contains(x.RoomId))
					         .Select(x => new { x.RoomId, x.ClanId }))
				{
					if (!treasuryRooms.TryGetValue(row.RoomId, out var clanIds))
					{
						clanIds = [];
						treasuryRooms[row.RoomId] = clanIds;
					}

					clanIds.Add(row.ClanId);
				}

				foreach (var row in FMDB.Context.PropertyLocations.AsNoTracking()
					         .Where(x => ids.Contains(x.RoomId))
					         .Select(x => new { x.RoomId, x.PropertyId }))
				{
					if (!propertyRooms.TryGetValue(row.RoomId, out var propertyIds))
					{
						propertyIds = [];
						propertyRooms[row.RoomId] = propertyIds;
					}

					propertyIds.Add(row.PropertyId);
				}
			}

			for (var i = 0; i < currencyComponents.Count; i++)
			{
				var component = currencyComponents[i];
				var rootId = roots[i];
				var rootOwner = itemCustody.GetValueOrDefault(rootId);
				// A shop can own the takings in a stall that belongs to its proprietor.
				// Use the complete ownership pair on the cash before the outer container.
				var ownedPile = component.OwnerId.HasValue && !string.IsNullOrWhiteSpace(component.OwnerType);
				var (ownerType, ownerId, bucket, zoneId, description) = ResolvePhysicalCustody(
					ownedPile ? component.OwnerType : rootOwner.OwnerType, ownedPile ? component.OwnerId : rootOwner.OwnerId,
					rootId, bodyItems, bodyCustodians, cellItems, tillItems,
					treasuryRooms, propertyRooms, characterControlCache);
				var loaded = _gameworld.Items.Get(component.GameItemId)
					?.GetItemType<ICurrencyPile>();
				if (loaded is not null)
				{
					holdings.Add(CreateHolding(zoneId, loaded.Currency, EconomyHoldingMetric.PhysicalCash,
						bucket, loaded.TotalValue, ownerId, ownerType, description));
					continue;
				}

				try
				{
					var root = XElement.Parse(component.Definition);
					var amounts = root.Descendants("Coin")
						.Select(x => new
						{
							Id = long.Parse(x.Attribute("Id")!.Value),
							Count = int.Parse(x.Attribute("Count")!.Value)
						})
						.Where(x => coinValues.ContainsKey(x.Id))
						.GroupBy(x => coinValues[x.Id].CurrencyId);
					foreach (var currencyGroup in amounts)
					{
						var currency = _gameworld.Currencies.Get(currencyGroup.Key);
						if (currency is null)
						{
							continue;
						}

						var amount = currencyGroup.Sum(x => coinValues[x.Id].Value * x.Count);
						holdings.Add(CreateHolding(zoneId, currency, EconomyHoldingMetric.PhysicalCash,
							bucket, amount, ownerId, ownerType, description));
					}
				}
				catch (Exception)
				{
					holdings.Add(new EconomyHolding(zoneId, 0, EconomyHoldingMetric.PhysicalCash,
						EconomicControlBucket.Ambiguous, 0.0M, 0.0M, ownerId, ownerType,
						$"Malformed currency component on item #{component.GameItemId:N0}"));
				}
			}
		}
	}

	private (string? OwnerType, long? OwnerId, EconomicControlBucket Bucket, long? ZoneId, string Description)
		ResolvePhysicalCustody(string? explicitOwnerType, long? explicitOwnerId, long rootItemId,
			IReadOnlyDictionary<long, long> bodyItems,
			IReadOnlyDictionary<long, (long CharacterId, long? RoomId)> bodyCustodians,
			IReadOnlyDictionary<long, long> cellItems,
			IReadOnlyDictionary<long, long> tillItems, IReadOnlyDictionary<long, List<long>> treasuryRooms,
			IReadOnlyDictionary<long, List<long>> propertyRooms,
			Dictionary<long, EconomicControlBucket> characterControlCache)
	{
		if (!string.IsNullOrWhiteSpace(explicitOwnerType) && explicitOwnerId.HasValue)
		{
			return (explicitOwnerType, explicitOwnerId,
				ResolveControl(explicitOwnerType, explicitOwnerId, characterControlCache),
				ResolveEconomicZone(explicitOwnerType, explicitOwnerId.Value), "explicit ownership");
		}

		if (bodyItems.TryGetValue(rootItemId, out var bodyId) &&
		    bodyCustodians.TryGetValue(bodyId, out var custodian))
		{
			return ("Character", custodian.CharacterId,
				ResolveCharacterControl(custodian.CharacterId, characterControlCache),
				custodian.RoomId.HasValue ? ResolveRoomZone(custodian.RoomId.Value) : null, "body custody");
		}

		if (tillItems.TryGetValue(rootItemId, out var shopId))
		{
			return ("Shop", shopId, ResolveControl("Shop", shopId, characterControlCache),
				ResolveEconomicZone("Shop", shopId),
				"shop register");
		}

		if (!cellItems.TryGetValue(rootItemId, out var cellId))
		{
			return (null, null, EconomicControlBucket.Unclaimed, null, "no owner or location");
		}

		var claims = new List<(string Type, long Id)>();
		if (treasuryRooms.TryGetValue(cellId, out var clans))
		{
			claims.AddRange(clans.Select(x => ("Clan", x)));
		}

		if (propertyRooms.TryGetValue(cellId, out var properties))
		{
			claims.AddRange(properties.Select(x => ("Property", x)));
		}

		if (claims.Count > 1)
		{
			return (null, null, EconomicControlBucket.Ambiguous, ResolveRoomZone(cellId),
				"conflicting treasury or property custody");
		}

		if (claims.Count == 1)
		{
			var claim = claims[0];
			return (claim.Type, claim.Id, ResolveControl(claim.Type, claim.Id, characterControlCache),
				ResolveEconomicZone(claim.Type, claim.Id) ?? ResolveRoomZone(cellId), $"{claim.Type.ToLowerInvariant()} custody");
		}

		return (null, null, EconomicControlBucket.Unclaimed, ResolveRoomZone(cellId), "unclaimed room cash");
	}

	private long? ResolveEconomicZone(string ownerType, long ownerId)
	{
		if (ownerType.EqualTo("Shop"))
		{
			return _gameworld.Shops.Get(ownerId)?.EconomicZone.Id;
		}

		if (ownerType.EqualTo("Bank"))
		{
			return _gameworld.Banks.Get(ownerId)?.EconomicZone.Id;
		}

		if (ownerType.EqualTo("Property"))
		{
			return _gameworld.Properties.Get(ownerId)?.EconomicZone.Id;
		}

		if (ownerType.EqualTo("Character"))
		{
			return ResolveCharacterZone(ownerId);
		}

		return null;
	}

	private long? ResolveCharacterZone(long characterId)
	{
		using (new FMDB())
		{
			var cellId = FMDB.Context.Characters.AsNoTracking()
				.Where(x => x.Id == characterId)
				.Select(x => (long?)x.Location)
				.FirstOrDefault();
			return cellId.HasValue ? ResolveRoomZone(cellId.Value) : null;
		}
	}

	private long? ResolveRoomZone(long cellId)
	{
		var room = _gameworld.Rooms.Get(cellId);
		return room is null
			? null
			: _gameworld.EconomicZones.FirstOrDefault(x => x.ZoneForTimePurposes == room.Zone)?.Id;
	}

	public EconomyVolumeResult GetVolume(EconomyQueryWindowKind window, long? economicZoneId = null,
		long? currencyId = null, long? financialPeriodId = null)
	{
		var now = DateTime.UtcNow;
		var start = window switch
		{
			EconomyQueryWindowKind.RealDay => now.AddDays(-1),
			EconomyQueryWindowKind.RealWeek => now.AddDays(-7),
			EconomyQueryWindowKind.RealMonth => now.AddMonths(-1),
			_ => DateTime.MinValue
		};
		using (new FMDB())
		{
			using var transaction = FMDB.Context.Database.IsRelational() && FMDB.Context.Database.CurrentTransaction is null
				? FMDB.Context.Database.BeginTransaction(IsolationLevel.RepeatableRead)
				: null;
			var query = FMDB.Context.EconomicActivityRecords.AsNoTracking();
			if (economicZoneId.HasValue)
			{
				query = query.Where(x => x.EconomicZoneId == economicZoneId);
			}

			if (currencyId.HasValue)
			{
				query = query.Where(x => x.CurrencyId == currencyId);
			}

			if (window is EconomyQueryWindowKind.RealDay or EconomyQueryWindowKind.RealWeek or EconomyQueryWindowKind.RealMonth)
			{
				query = query.Where(x => x.RealDateTime >= start && x.RealDateTime <= now);
			}
			else if (window == EconomyQueryWindowKind.FinancialPeriod)
			{
				query = query.Where(x => x.FinancialPeriodId == financialPeriodId);
			}
			else
			{
				var zone = economicZoneId.HasValue
					? _gameworld.EconomicZones.Get(economicZoneId.Value)
					: null;
				var date = zone?.FinancialPeriodReferenceCalendar.CurrentDate;
				if (zone is null || date is null)
				{
					return EmptyVolume(start, now);
				}

				query = query.Where(x => x.MudCalendarId == zone.FinancialPeriodReferenceCalendar.Id &&
				                         x.MudYear == date.Year);
				query = window switch
				{
					EconomyQueryWindowKind.MudDay => query.Where(x => x.MudMonth == date.Month.NominalOrder && x.MudDay == date.Day),
					EconomyQueryWindowKind.MudWeek => query.Where(x => x.MudWeek == date.DayNumberInYear() / 7),
					EconomyQueryWindowKind.MudMonth => query.Where(x => x.MudMonth == date.Month.NominalOrder),
					_ => query
				};
			}

			var aggregates = BuildVolumeAggregateQuery(query, economicZoneId.HasValue).ToList();
			var retained = GetRetainedVolumeAggregates(window, start, now, economicZoneId, currencyId,
				financialPeriodId, out var incompleteBucketCoverage);
			aggregates.AddRange(retained);
			List<Models.EconomicActivityRecord> pendingRecords;
			lock (_pendingActivityLock)
			{
				pendingRecords = _pendingActivities
					.Select(x => x.Record)
					.Where(x => (!economicZoneId.HasValue || x.EconomicZoneId == economicZoneId) &&
					            (!currencyId.HasValue || x.CurrencyId == currencyId) &&
					            (window switch
					            {
						            EconomyQueryWindowKind.RealDay or EconomyQueryWindowKind.RealWeek or EconomyQueryWindowKind.RealMonth =>
							            x.RealDateTime >= start && x.RealDateTime <= now,
						            EconomyQueryWindowKind.FinancialPeriod => x.FinancialPeriodId == financialPeriodId,
						            _ => MatchesCurrentMudWindow(x, window, economicZoneId)
					            }))
					.ToList();
			}

			// Persisted and pending events must use identical classification and currency arithmetic.
			var totals = aggregates.Concat(BuildVolumeAggregateQuery(pendingRecords.AsQueryable(), economicZoneId.HasValue)).ToList();
			var byCurrency = totals.GroupBy(x => x.CurrencyId).ToDictionary(x => x.Key, x => new EconomyCurrencyVolume(
				x.Sum(y => y.ExchangeAmount), x.Sum(y => y.MovementAmount),
				x.Sum(y => y.ExchangeGlobalBaseValue), x.Sum(y => y.MovementGlobalBaseValue), x.Sum(y => y.EventCount)));
			var byActivity = totals.GroupBy(x => (EconomicActivityType)x.ActivityType)
				.ToDictionary(x => x.Key, x => x.Sum(y => y.TotalGlobalBaseValue));
			var byPc = totals.GroupBy(x => x.PcInvolved ? EconomicControlBucket.SharedPcControlled : EconomicControlBucket.Institutional)
				.ToDictionary(x => x.Key, x => x.Sum(y => y.TotalGlobalBaseValue));
			var incomeGroups = totals
				.Where(x => x.ActivityType is (int)EconomicActivityType.Wage or
					(int)EconomicActivityType.ProjectPayment or (int)EconomicActivityType.ClanPayment)
				.GroupBy(x => (x.CurrencyId, (EconomicActivityType)x.ActivityType)).ToList();
			var result = new EconomyVolumeResult(ActivityCoverageStartUtc ?? now, start, now,
				totals.Sum(x => x.ExchangeGlobalBaseValue), totals.Sum(x => x.MovementGlobalBaseValue),
				byActivity, byPc, totals.Sum(x => x.EventCount)) {
				PcIncome = incomeGroups.ToDictionary(x => x.Key, x => x.Sum(y => y.PcIncomeGlobalBaseValue)),
				PcIncomeNative = incomeGroups.ToDictionary(x => x.Key, x => x.Sum(y => y.PcIncomeAmount)),
				CurrencyVolumes = byCurrency,
				IncompleteBucketCoverage = incompleteBucketCoverage
			};
			transaction?.Commit();
			return result;
		}
	}

	private List<EconomyVolumeAggregateRow> GetRetainedVolumeAggregates(EconomyQueryWindowKind window,
		DateTime start, DateTime now, long? zoneId, long? currencyId, long? financialPeriodId,
		out bool incompleteBucketCoverage)
	{
		const int exchangeMask = (int)(EconomicVolumeClassification.Exchange | EconomicVolumeClassification.AccruedExchange);
		const int movementMask = (int)(EconomicVolumeClassification.Exchange |
		                               EconomicVolumeClassification.GeneralTransfer |
		                               EconomicVolumeClassification.Source |
		                               EconomicVolumeClassification.Sink);
		var daily = FMDB.Context.EconomicActivityDailyAggregates.AsNoTracking();
		daily = daily.Where(x => x.VolumeClassification != 0 &&
		                         (zoneId.HasValue || x.ActivityType != (int)EconomicActivityType.ForeignExchangeReceipt));
		if (zoneId.HasValue) daily = daily.Where(x => x.ZoneId == zoneId.Value);
		if (currencyId.HasValue) daily = daily.Where(x => x.CurrencyId == currencyId.Value);
		incompleteBucketCoverage = false;
		switch (window)
		{
			case EconomyQueryWindowKind.RealDay:
			case EconomyQueryWindowKind.RealWeek:
			case EconomyQueryWindowKind.RealMonth:
				if (start != start.Date && daily.Any(x => x.BucketUtc == DateTime.SpecifyKind(start.Date, DateTimeKind.Utc)))
				{
					incompleteBucketCoverage = true;
				}
				var firstFullDay = start == start.Date ? start : start.Date.AddDays(1);
				var lastFullDayExclusive = now.Date;
				daily = daily.Where(x => x.BucketUtc >= firstFullDay && x.BucketUtc < lastFullDayExclusive);
				break;
			case EconomyQueryWindowKind.FinancialPeriod:
				daily = daily.Where(x => x.FinancialPeriodKey == (financialPeriodId ?? 0L));
				break;
			default:
				var zone = zoneId.HasValue ? _gameworld.EconomicZones.Get(zoneId.Value) : null;
				var currentDate = zone?.FinancialPeriodReferenceCalendar.CurrentDate;
				if (zone is null || currentDate is null) return [];
				daily = daily.Where(x => x.MudCalendarKey == zone.FinancialPeriodReferenceCalendar.Id &&
				                        x.MudYearKey == currentDate.Year);
				daily = window switch
				{
					EconomyQueryWindowKind.MudDay => daily.Where(x => x.MudMonthKey == currentDate.Month.NominalOrder && x.MudDayKey == currentDate.Day),
					EconomyQueryWindowKind.MudWeek => daily.Where(x => x.MudWeekKey == currentDate.DayNumberInYear() / 7),
					EconomyQueryWindowKind.MudMonth => daily.Where(x => x.MudMonthKey == currentDate.Month.NominalOrder),
					_ => daily
				};
				break;
		}

		var dailyGrouped = daily.GroupBy(x => new
				{ x.ActivityType, x.CurrencyId, x.VolumeClassification, x.PcInvolved })
			.Select(g => new EconomyVolumeAggregateRow
			{
				ActivityType = g.Key.ActivityType,
				CurrencyId = g.Key.CurrencyId,
				VolumeClassification = g.Key.VolumeClassification,
				PcInvolved = g.Key.PcInvolved,
				EventCount = g.Sum(x => x.EventCount),
				PcIncomeAmount = g.Sum(x => x.PcIncomeAmount),
				PcIncomeGlobalBaseValue = g.Sum(x => x.PcIncomeGlobalBaseValue),
				ExchangeAmount = g.Sum(x => (x.VolumeClassification & exchangeMask) != 0 ? x.Amount : 0M),
				MovementAmount = g.Sum(x => (x.VolumeClassification & movementMask) != 0 ? x.Amount : 0M),
				ExchangeGlobalBaseValue = g.Sum(x => (x.VolumeClassification & exchangeMask) != 0 ? x.GlobalBaseValue : 0M),
				MovementGlobalBaseValue = g.Sum(x => (x.VolumeClassification & movementMask) != 0 ? x.GlobalBaseValue : 0M),
				TotalGlobalBaseValue = g.Sum(x => x.GlobalBaseValue)
			});

		var merged = dailyGrouped;
		if (window is EconomyQueryWindowKind.RealDay or EconomyQueryWindowKind.RealWeek or EconomyQueryWindowKind.RealMonth)
		{
			var monthStart = new DateTime(start.Year, start.Month, 1);
			var firstFullMonth = start == monthStart ? start : monthStart.AddMonths(1);
			var lastFullMonthExclusive = new DateTime(now.Year, now.Month, 1);
			var monthly = FMDB.Context.EconomicActivityMonthlyAggregates.AsNoTracking()
				.Where(x => x.VolumeClassification != 0 &&
				            (zoneId.HasValue || x.ActivityType != (int)EconomicActivityType.ForeignExchangeReceipt));
			if (zoneId.HasValue) monthly = monthly.Where(x => x.ZoneId == zoneId.Value);
			if (currencyId.HasValue) monthly = monthly.Where(x => x.CurrencyId == currencyId.Value);
			if (start > monthStart && monthly.Any(x => x.BucketUtc == monthStart))
			{
				incompleteBucketCoverage = true;
			}
			monthly = monthly.Where(x => x.BucketUtc >= firstFullMonth && x.BucketUtc < lastFullMonthExclusive);
			var monthlyGrouped = monthly.GroupBy(x => new
					{ x.ActivityType, x.CurrencyId, x.VolumeClassification, x.PcInvolved })
				.Select(g => new EconomyVolumeAggregateRow
				{
					ActivityType = g.Key.ActivityType,
					CurrencyId = g.Key.CurrencyId,
					VolumeClassification = g.Key.VolumeClassification,
					PcInvolved = g.Key.PcInvolved,
					EventCount = g.Sum(x => x.EventCount),
					PcIncomeAmount = g.Sum(x => x.PcIncomeAmount),
					PcIncomeGlobalBaseValue = g.Sum(x => x.PcIncomeGlobalBaseValue),
					ExchangeAmount = g.Sum(x => (x.VolumeClassification & exchangeMask) != 0 ? x.Amount : 0M),
					MovementAmount = g.Sum(x => (x.VolumeClassification & movementMask) != 0 ? x.Amount : 0M),
					ExchangeGlobalBaseValue = g.Sum(x => (x.VolumeClassification & exchangeMask) != 0 ? x.GlobalBaseValue : 0M),
					MovementGlobalBaseValue = g.Sum(x => (x.VolumeClassification & movementMask) != 0 ? x.GlobalBaseValue : 0M),
					TotalGlobalBaseValue = g.Sum(x => x.GlobalBaseValue)
				});
			merged = merged.Concat(monthlyGrouped);
		}

		return merged.GroupBy(x => new { x.ActivityType, x.CurrencyId, x.VolumeClassification, x.PcInvolved })
			.Select(g => new EconomyVolumeAggregateRow
			{
				ActivityType = g.Key.ActivityType,
				CurrencyId = g.Key.CurrencyId,
				VolumeClassification = g.Key.VolumeClassification,
				PcInvolved = g.Key.PcInvolved,
				EventCount = g.Sum(x => x.EventCount),
				PcIncomeAmount = g.Sum(x => x.PcIncomeAmount),
				PcIncomeGlobalBaseValue = g.Sum(x => x.PcIncomeGlobalBaseValue),
				ExchangeAmount = g.Sum(x => x.ExchangeAmount),
				MovementAmount = g.Sum(x => x.MovementAmount),
				ExchangeGlobalBaseValue = g.Sum(x => x.ExchangeGlobalBaseValue),
				MovementGlobalBaseValue = g.Sum(x => x.MovementGlobalBaseValue),
				TotalGlobalBaseValue = g.Sum(x => x.TotalGlobalBaseValue)
			}).ToList();
	}

	private static long RootItemId(long itemId,
		IReadOnlyDictionary<long, (long? ContainerId, long? OwnerId, string? OwnerType)> itemCustody)
	{
		if (!itemCustody.TryGetValue(itemId, out var item) || item.ContainerId is null) return itemId;
		var rootId = itemId;
		var visited = new HashSet<long>();
		while (itemCustody.TryGetValue(rootId, out var custody) && custody.ContainerId is { } parentId &&
		       visited.Add(rootId))
		{
			rootId = parentId;
		}

		return rootId;
	}

	internal static IQueryable<EconomyVolumeAggregateRow> BuildVolumeAggregateQuery(
		IQueryable<Models.EconomicActivityRecord> query, bool zonal = false)
	{
		query = query.Where(x => x.VolumeClassification != 0 && (zonal || x.ActivityType != (int)EconomicActivityType.ForeignExchangeReceipt));
		const int exchangeMask = (int)(EconomicVolumeClassification.Exchange | EconomicVolumeClassification.AccruedExchange);
		const int movementMask = (int)(EconomicVolumeClassification.Exchange |
		                               EconomicVolumeClassification.GeneralTransfer |
		                               EconomicVolumeClassification.Source |
		                               EconomicVolumeClassification.Sink);
		return query
			.GroupBy(x => new
			{
				x.ActivityType,
				x.CurrencyId,
				PcInvolved = x.SourceControlBucket == (int)EconomicControlBucket.DirectPc ||
				             x.SourceControlBucket == (int)EconomicControlBucket.SharedPcControlled ||
				             x.DestinationControlBucket == (int)EconomicControlBucket.DirectPc ||
				             x.DestinationControlBucket == (int)EconomicControlBucket.SharedPcControlled
			})
			.Select(x => new EconomyVolumeAggregateRow
			{
				ActivityType = x.Key.ActivityType,
				CurrencyId = x.Key.CurrencyId,
				PcIncomeAmount = x.Sum(y =>
					y.DestinationControlBucket == (int)EconomicControlBucket.DirectPc &&
					y.DestinationType == "Character" && (y.VolumeClassification & movementMask) != 0
						? y.Amount : 0.0M),
				PcIncomeGlobalBaseValue = x.Sum(y =>
					y.DestinationControlBucket == (int)EconomicControlBucket.DirectPc &&
					y.DestinationType == "Character" && (y.VolumeClassification & movementMask) != 0
						? y.GlobalBaseValue : 0.0M),
				PcInvolved = x.Key.PcInvolved,
				EventCount = x.LongCount(),
				ExchangeAmount = x.Sum(y => (y.VolumeClassification & exchangeMask) != 0 ? y.Amount : 0M),
				MovementAmount = x.Sum(y => (y.VolumeClassification & movementMask) != 0 ? y.Amount : 0M),
				ExchangeGlobalBaseValue = x.Sum(y => (y.VolumeClassification & exchangeMask) != 0
					? y.GlobalBaseValue
					: 0.0M),
				MovementGlobalBaseValue = x.Sum(y => (y.VolumeClassification & movementMask) != 0
					? y.GlobalBaseValue
					: 0.0M),
				TotalGlobalBaseValue = x.Sum(y => y.GlobalBaseValue)
			});
	}

	private bool MatchesCurrentMudWindow(Models.EconomicActivityRecord record, EconomyQueryWindowKind window,
		long? economicZoneId)
	{
		var zone = economicZoneId.HasValue
			? _gameworld.EconomicZones.Get(economicZoneId.Value)
			: null;
		var date = zone?.FinancialPeriodReferenceCalendar.CurrentDate;
		if (zone is null || date is null || record.MudCalendarId != zone.FinancialPeriodReferenceCalendar.Id ||
		    record.MudYear != date.Year)
		{
			return false;
		}

		return window switch
		{
			EconomyQueryWindowKind.MudDay => record.MudMonth == date.Month.NominalOrder && record.MudDay == date.Day,
			EconomyQueryWindowKind.MudWeek => record.MudWeek == date.DayNumberInYear() / 7,
			EconomyQueryWindowKind.MudMonth => record.MudMonth == date.Month.NominalOrder,
			_ => false
		};
	}

	private EconomyVolumeResult EmptyVolume(DateTime start, DateTime end)
	{
		return new EconomyVolumeResult(ActivityCoverageStartUtc ?? end, start, end, 0.0M, 0.0M,
			new Dictionary<EconomicActivityType, decimal>(),
			new Dictionary<EconomicControlBucket, decimal>(), 0);
	}

	public IReadOnlyList<EconomySnapshotPoint> GetTrends(EconomyHoldingMetric? metric,
		EconomicVolumeClassification? volumeClassification, long? economicZoneId = null,
		long? currencyId = null, int count = 30)
	{
		var selectedMetric = metric ?? (volumeClassification == EconomicVolumeClassification.Exchange
			? EconomyHoldingMetric.ExchangeVolume
			: EconomyHoldingMetric.GrossMovement);
		using (new FMDB())
		{
			if (currencyId.HasValue)
			{
				selectedMetric = selectedMetric switch
				{
					EconomyHoldingMetric.BroadMoneySupply => EconomyHoldingMetric.CurrencySupply,
					EconomyHoldingMetric.PcControlledWealth => EconomyHoldingMetric.CurrencyPcWealth,
					EconomyHoldingMetric.PcNetWealth => EconomyHoldingMetric.CurrencyPcNetWealth,
					EconomyHoldingMetric.ExchangeVolume => EconomyHoldingMetric.CurrencyExchange,
					EconomyHoldingMetric.GrossMovement => EconomyHoldingMetric.CurrencyMovement,
					_ => selectedMetric
				};
			}
			var query = FMDB.Context.EconomySnapshotEntries.AsNoTracking()
				.Where(x => x.Metric == (int)selectedMetric && x.EconomySnapshot.EconomicZoneId == economicZoneId);

			if (currencyId.HasValue)
			{
				query = query.Where(x => x.CurrencyId == currencyId);
			}

			var limit = Math.Clamp(count, 1, 100);
			// Read both tiers at one database instant while background compaction is active.
			using var consistentRead = FMDB.Context.Database.IsRelational() && FMDB.Context.Database.CurrentTransaction is null
				? FMDB.Context.Database.BeginTransaction(System.Data.IsolationLevel.RepeatableRead) : null;
			var points = BuildTrendQuery(query, limit).ToList();
			var retained = FMDB.Context.EconomySnapshotRetentionSamples.AsNoTracking()
				.Where(x => x.EconomicZoneId == (economicZoneId ?? 0L) && x.Metric == (int)selectedMetric);
			retained = retained.Where(x => x.CurrencyId == (currencyId ?? 0L));

			points.AddRange(retained
				.OrderByDescending(x => x.ClosingObservedAtUtc).ThenByDescending(x => x.ClosingSnapshotId)
				.Take(limit)
				.Select(x => new EconomySnapshotPoint(x.ClosingSnapshotId, x.ClosingObservedAtUtc,
					x.EconomicZoneId == 0L ? null : x.EconomicZoneId, null,
					x.Tier == 1 ? EconomySnapshotReason.RetainedDaily : EconomySnapshotReason.RetainedMonthly,
					x.ClosingGlobalBaseValue)
				{
					LowGlobalBaseValue = x.LowGlobalBaseValue,
					HighGlobalBaseValue = x.HighGlobalBaseValue
				}));
			return points.OrderByDescending(x => x.RealDateTimeUtc).ThenByDescending(x => x.SnapshotId)
				.Take(limit).ToList();
		}
	}

	internal static IQueryable<EconomySnapshotPoint> BuildTrendQuery(
		IQueryable<Models.EconomySnapshotEntry> query, int count)
	{
		return query
				.GroupBy(x => new
				{
					x.EconomySnapshotId,
					x.EconomySnapshot.RealDateTime,
					x.EconomySnapshot.EconomicZoneId,
					x.EconomySnapshot.FinancialPeriodId,
					x.EconomySnapshot.Reason
				})
				.OrderByDescending(x => x.Key.RealDateTime)
				.Take(Math.Clamp(count, 1, 100))
				.Select(x => new EconomySnapshotPoint(x.Key.EconomySnapshotId, x.Key.RealDateTime,
					x.Key.EconomicZoneId, x.Key.FinancialPeriodId, (EconomySnapshotReason)x.Key.Reason,
					x.Sum(y => y.GlobalBaseValue)));
	}

	public IReadOnlyList<EconomyRisk> GetRisks(long? economicZoneId = null)
	{
		return GetRisks(GetCurrentHoldings(economicZoneId), economicZoneId);
	}

	private EconomyRisk? ReserveShortfall(long? zoneId, long currencyId, decimal deposits, decimal reserves) =>
		deposits > 0m && reserves < deposits
			? new EconomyRisk("reserve-shortfall", $"Bank reserves cover {reserves / deposits:P1} of positive deposits.",
				(deposits - reserves) * GetConversion(currencyId), zoneId, currencyId)
			: null;

	private EconomyRisk? OverdueSnapshot() =>
		NextPeriodicSnapshotUtc is { } due && DateTime.UtcNow - due > TimeSpan.FromMinutes(10)
			? new EconomyRisk("stale-snapshot", $"The scheduled economy snapshot was due at {due:u}.")
				{ LastScheduledSnapshotId = _lastScheduledSnapshotId }
			: null;

	public IReadOnlyList<EconomyRisk> GetDigestRisks()
	{
		var reserves = _gameworld.Banks
			.SelectMany(bank => bank.CurrencyReserves.Select(x => (Key: (bank.EconomicZone.Id, x.Key.Id), x.Value)))
			.GroupBy(x => x.Key)
			.ToDictionary(g => g.Key, g => g.Sum(x => x.Value));
		var risks = new List<EconomyRisk>();
		foreach (var group in _gameworld.BankAccounts.Where(x => x.CurrentBalance > 0m)
			         .GroupBy(x => (Zone: x.Bank.EconomicZone.Id, Currency: x.Currency.Id)))
		{
			if (ReserveShortfall(group.Key.Zone, group.Key.Currency, group.Sum(x => x.CurrentBalance),
				    reserves.GetValueOrDefault(group.Key)) is { } risk)
			{
				risks.Add(risk);
			}
		}
		if (OverdueSnapshot() is { } overdue) { risks.Add(overdue); }
		return risks;
	}

	public IReadOnlyList<EconomyRisk> GetRisks(IReadOnlyList<EconomyHolding> currentHoldings,
		long? economicZoneId = null)
	{
		var risks = new List<EconomyRisk>();
		foreach (var group in currentHoldings.GroupBy(x => new { x.EconomicZoneId, x.CurrencyId }))
		{
			var deposits = group.Where(x => x.Metric == EconomyHoldingMetric.BankDeposits).Sum(x => x.Amount);
			var reserves = group.Where(x => x.Metric == EconomyHoldingMetric.BankReserves).Sum(x => x.Amount);
			if (ReserveShortfall(group.Key.EconomicZoneId, group.Key.CurrencyId, deposits, reserves) is { } shortfall)
			{
				risks.Add(shortfall);
			}

			var debt = group.Where(x => x.Metric == EconomyHoldingMetric.BankDebt).Sum(x => x.Amount);
			if (debt > 0.0M)
			{
				risks.Add(new EconomyRisk("negative-balances", "Customer accounts have outstanding overdraft debt.",
					debt * GetConversion(group.Key.CurrencyId), group.Key.EconomicZoneId, group.Key.CurrencyId));
			}
		}

		var ambiguous = currentHoldings
			.Where(x => x.Metric == EconomyHoldingMetric.PhysicalCash &&
			            x.ControlBucket is EconomicControlBucket.Ambiguous or EconomicControlBucket.Unclaimed)
			.Sum(x => x.GlobalBaseValue);
		if (ambiguous > 0.0M)
		{
			risks.Add(new EconomyRisk("unclaimed-cash", "Physical cash has ambiguous or unclaimed custody.", ambiguous,
				economicZoneId));
		}
		var malformedCount = currentHoldings.Count(x => x.Metric == EconomyHoldingMetric.PhysicalCash &&
			x.Description?.StartsWith("Malformed", StringComparison.InvariantCultureIgnoreCase) == true);
		if (malformedCount > 0)
		{
			risks.Add(new EconomyRisk("malformed-currency", $"{malformedCount:N0} persisted currency components could not be parsed."));
		}

		var virtualLiabilities = currentHoldings
			.Where(x => x.Metric == EconomyHoldingMetric.VirtualBalance && x.Amount < 0.0M)
			.Sum(x => Math.Abs(x.GlobalBaseValue));
		if (virtualLiabilities > 0.0M)
		{
			risks.Add(new EconomyRisk("virtual-liabilities", "One or more virtual host balances are negative.", virtualLiabilities,
				economicZoneId));
		}

		if (!SnapshotsEnabled)
		{
			risks.Add(new EconomyRisk("snapshots-disabled", "Snapshot collection is disabled; existing history is preserved."));
		}
		else if (OverdueSnapshot() is { } overdue)
		{
			risks.Add(overdue);
		}

		return risks;
	}

	private decimal GetConversion(long currencyId)
	{
		return _gameworld.Currencies.Get(currencyId)
			?.BaseCurrencyToGlobalBaseCurrencyConversion ?? 0.0M;
	}

	public long? TakeSnapshot(EconomySnapshotReason reason, long? economicZoneId = null,
		long? financialPeriodId = null)
	{
		if (!SnapshotsEnabled)
		{
			return null;
		}

		lock (_snapshotLock)
		{
			if (_snapshotInProgress)
			{
				return null;
			}

			_snapshotInProgress = true;
		}

		try
		{
			using (new FMDB())
			{
				if (reason == EconomySnapshotReason.FinancialPeriodRollover && economicZoneId.HasValue &&
				    financialPeriodId.HasValue && FMDB.Context.EconomySnapshots.AsNoTracking().Any(x =>
					    x.EconomicZoneId == economicZoneId && x.FinancialPeriodId == financialPeriodId &&
					    x.Reason == (int)reason))
				{
					return null;
				}

				var monitor = (_gameworld as IRuntimePerformanceMonitorProvider)?.RuntimePerformanceMonitor;
				using var total = PersistenceTimer.Start(monitor, reason switch
				{
					EconomySnapshotReason.Baseline => RuntimePersistenceStage.SnapshotBaseline,
					EconomySnapshotReason.Periodic => RuntimePersistenceStage.SnapshotPeriodic,
					EconomySnapshotReason.FinancialPeriodRollover => RuntimePersistenceStage.SnapshotRollover,
					_ => RuntimePersistenceStage.SnapshotManual
				});
				var now = DateTime.UtcNow;
				var zone = economicZoneId.HasValue
					? _gameworld.EconomicZones.Get(economicZoneId.Value)
					: null;
				var snapshot = new Models.EconomySnapshot
				{
					RealDateTime = now,
					EconomicZoneId = economicZoneId,
					FinancialPeriodId = financialPeriodId,
					MudDateTime = zone?.ZoneForTimePurposes.DateTime().GetDateTimeString(),
					Reason = (int)reason
				};
				using var census = PersistenceTimer.Start(monitor, RuntimePersistenceStage.SnapshotHoldings);
				var holdings = GetCurrentHoldings(economicZoneId);
				census?.Complete(holdings.Count);
				using var grouping = PersistenceTimer.Start(monitor, RuntimePersistenceStage.SnapshotGrouping, holdings.Count);
				foreach (var group in holdings
				         .Where(x => x.CurrencyId > 0)
				         .GroupBy(x => new { x.CurrencyId, x.Metric, x.ControlBucket }))
				{
					snapshot.Entries.Add(new Models.EconomySnapshotEntry
					{
						CurrencyId = group.Key.CurrencyId,
						Metric = (int)group.Key.Metric,
						ControlBucket = (int)group.Key.ControlBucket,
						Amount = group.Sum(x => x.Amount),
						GlobalBaseValue = group.Sum(x => x.GlobalBaseValue),
						EntityCount = group.Count()
					});
				}

				grouping?.Complete();
				using var volume = PersistenceTimer.Start(monitor, RuntimePersistenceStage.SnapshotVolume);
				var dayVolume = GetVolume(EconomyQueryWindowKind.RealDay, economicZoneId);
				volume?.Complete(dayVolume.EventCount);
				using var entries = PersistenceTimer.Start(monitor, RuntimePersistenceStage.SnapshotEntries);
				var primaryCurrency = zone?.Currency ?? _gameworld.Currencies.FirstOrDefault();
				if (primaryCurrency is not null && primaryCurrency.BaseCurrencyToGlobalBaseCurrencyConversion <= 0M)
				{
					primaryCurrency = _gameworld.Currencies.FirstOrDefault(x => x.BaseCurrencyToGlobalBaseCurrencyConversion > 0M);
				}
				if (primaryCurrency is not null)
				{
					AddCurrencySnapshotEntries(snapshot, holdings, dayVolume);
					using var employment = PersistenceTimer.Start(monitor, RuntimePersistenceStage.SnapshotEmployment);
					var market = GetEmploymentMarket(economicZoneId);
					employment?.Complete(market.Openings.Count);
					AddEmploymentSnapshotEntries(snapshot, market, dayVolume, primaryCurrency);
					var broadSupply = holdings
						.Where(x => x.Metric is EconomyHoldingMetric.PhysicalCash or EconomyHoldingMetric.BankDeposits or
							EconomyHoldingMetric.VirtualBalance)
						.Sum(x => x.GlobalBaseValue);
					var pcWealth = holdings
						.Where(x => IsPcControlled(x.ControlBucket) &&
						            x.Metric is not EconomyHoldingMetric.BankDebt and not EconomyHoldingMetric.BankReserves and not EconomyHoldingMetric.LoanDebt)
						.Sum(x => x.GlobalBaseValue);
					var deposits = holdings.Where(x => x.Metric == EconomyHoldingMetric.BankDeposits)
						.Sum(x => x.GlobalBaseValue);
					var reserves = holdings.Where(x => x.Metric == EconomyHoldingMetric.BankReserves)
						.Sum(x => x.GlobalBaseValue);
					foreach (var aggregate in new[]
					         {
						         (EconomyHoldingMetric.BroadMoneySupply, broadSupply),
						         (EconomyHoldingMetric.PcControlledWealth, pcWealth),
					         (EconomyHoldingMetric.PcNetWealth, holdings.Where(x => IsPcControlled(x.ControlBucket)).Sum(x => x.NetWealthValue)),
						         (EconomyHoldingMetric.ReserveCoverage, deposits <= 0.0M ? 1.0M : reserves / deposits)
					         })
					{
						snapshot.Entries.Add(new Models.EconomySnapshotEntry
						{
							CurrencyId = primaryCurrency.Id,
							Metric = (int)aggregate.Item1,
							ControlBucket = (int)EconomicControlBucket.Institutional,
							GlobalBaseValue = aggregate.Item2,
							Amount = aggregate.Item1 == EconomyHoldingMetric.ReserveCoverage
								? aggregate.Item2 : aggregate.Item2 / primaryCurrency.BaseCurrencyToGlobalBaseCurrencyConversion,
							EntityCount = holdings.Count
						});
					}

					snapshot.Entries.Add(new Models.EconomySnapshotEntry
					{
						CurrencyId = primaryCurrency.Id,
						Metric = (int)EconomyHoldingMetric.ExchangeVolume,
						ControlBucket = (int)EconomicControlBucket.Institutional,
						GlobalBaseValue = dayVolume.ExchangeGlobalBaseValue,
						Amount = dayVolume.ExchangeGlobalBaseValue /
						         primaryCurrency.BaseCurrencyToGlobalBaseCurrencyConversion,
						EntityCount = (int)Math.Min(int.MaxValue, dayVolume.EventCount)
					});
					snapshot.Entries.Add(new Models.EconomySnapshotEntry
					{
						CurrencyId = primaryCurrency.Id,
						Metric = (int)EconomyHoldingMetric.GrossMovement,
						ControlBucket = (int)EconomicControlBucket.Institutional,
						GlobalBaseValue = dayVolume.MovementGlobalBaseValue,
						Amount = dayVolume.MovementGlobalBaseValue /
						         primaryCurrency.BaseCurrencyToGlobalBaseCurrencyConversion,
						EntityCount = (int)Math.Min(int.MaxValue, dayVolume.EventCount)
					});
				}

				entries?.Complete(snapshot.Entries.Count);
				using var write = PersistenceTimer.Start(monitor, RuntimePersistenceStage.SnapshotWrite, snapshot.Entries.Count);
				// Lazy employment host creation can call SaveChanges on this same context during the census.
				// Attach only the finished graph so a nested save cannot publish a partial snapshot.
				FMDB.Context.EconomySnapshots.Add(snapshot);
				FMDB.Context.SaveChanges();
				write?.Complete();
				LastSnapshotUtc = now;
				if (reason is EconomySnapshotReason.Baseline or EconomySnapshotReason.Periodic)
				{
					LastPeriodicSnapshotUtc = now;
					_lastScheduledSnapshotId = snapshot.Id;
				}

				total?.Complete(snapshot.Entries.Count);
				return snapshot.Id;
			}
		}
		finally
		{
			_snapshotInProgress = false;
		}
	}

	public void NotifyFinancialPeriodClosed(long economicZoneId, long financialPeriodId)
	{
		if (SnapshotsEnabled && RolloverSnapshotsEnabled)
		{
			TakeSnapshot(EconomySnapshotReason.FinancialPeriodRollover, economicZoneId, financialPeriodId);
		}
	}

	internal void AddCurrencySnapshotEntries(Models.EconomySnapshot snapshot, IReadOnlyList<EconomyHolding> holdings,
		EconomyVolumeResult volume)
	{
		var byCurrency = holdings.ToLookup(x => x.CurrencyId);
		foreach (var currency in _gameworld.Currencies)
		{
			var layer = byCurrency[currency.Id];
			var pcHoldings = layer.Where(x => IsPcControlled(x.ControlBucket) && x.Metric != EconomyHoldingMetric.BankReserves).ToList();
			var assets = pcHoldings.Where(x => x.Metric is not (EconomyHoldingMetric.LoanDebt or EconomyHoldingMetric.BankDebt)).ToList();
			var gross = assets.Sum(x => x.Amount);
			var net = gross - pcHoldings.Where(x => x.Metric is EconomyHoldingMetric.LoanDebt or EconomyHoldingMetric.BankDebt).Sum(x => x.Amount);
			var liquid = layer.Where(x => x.Metric is EconomyHoldingMetric.PhysicalCash or EconomyHoldingMetric.BankDeposits or
				EconomyHoldingMetric.VirtualBalance).ToList();
			var supply = liquid.Sum(x => x.Amount);
			var flows = volume.CurrencyVolumes.GetValueOrDefault(currency.Id);
			var rate = currency.BaseCurrencyToGlobalBaseCurrencyConversion;
			var eventCount = (int)Math.Min(int.MaxValue, flows?.EventCount ?? 0L);
			foreach (var (metric, native, global, count) in new[]
			         {
				         (EconomyHoldingMetric.CurrencySupply, supply, supply * rate, liquid.Count),
				         (EconomyHoldingMetric.CurrencyPcWealth, gross, gross * rate, assets.Count),
				         (EconomyHoldingMetric.CurrencyPcNetWealth, net, net * rate, pcHoldings.Count),
				         (EconomyHoldingMetric.CurrencyExchange, flows?.Exchange ?? 0M, flows?.ExchangeGlobal ?? 0M, eventCount),
				         (EconomyHoldingMetric.CurrencyMovement, flows?.Movement ?? 0M, flows?.MovementGlobal ?? 0M, eventCount)
			         })
			{
				snapshot.Entries.Add(new Models.EconomySnapshotEntry
				{
					CurrencyId = currency.Id, Metric = (int)metric, ControlBucket = (int)EconomicControlBucket.Institutional,
					Amount = native, GlobalBaseValue = global, EntityCount = count
				});
			}
		}
	}

	public void SetSnapshotsEnabled(bool enabled)
	{
		SaveConfiguration(SnapshotsEnabledConfiguration, enabled.ToString().ToLowerInvariant());
		if (enabled && LastSnapshotUtc is null)
		{
			_baselineDueUtc = DateTime.UtcNow;
			TakeSnapshot(EconomySnapshotReason.Baseline);
		}
	}

	public bool TrySetSnapshotInterval(TimeSpan interval, out string error)
	{
		if (!EconomyAnalyticsMath.IsValidSnapshotInterval(interval))
		{
			error = "The snapshot interval must be at least one hour.";
			return false;
		}

		SaveConfiguration(SnapshotIntervalConfiguration,
			interval.TotalMinutes.ToString(System.Globalization.CultureInfo.InvariantCulture));
		error = string.Empty;
		return true;
	}

	public void SetRolloverSnapshotsEnabled(bool enabled)
	{
		SaveConfiguration(RolloverSnapshotsEnabledConfiguration, enabled.ToString().ToLowerInvariant());
	}

	public bool TrySetGlobalDisplayCurrency(ICurrency currency, out string error)
	{
		if (currency.BaseCurrencyToGlobalBaseCurrencyConversion <= 0.0M)
		{
			error = $"{currency.Name} cannot display global values because its global-base conversion factor is zero.";
			return false;
		}

		SaveConfiguration(GlobalDisplayCurrencyConfiguration,
			currency.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));
		error = string.Empty;
		return true;
	}

	private void SaveConfiguration(string name, string value)
	{
		using (new FMDB())
		{
			var setting = FMDB.Context.StaticConfigurations.Find(name);
			if (setting is null)
			{
				setting = new Models.StaticConfiguration { SettingName = name };
				FMDB.Context.StaticConfigurations.Add(setting);
			}

			setting.Definition = value;
			FMDB.Context.SaveChanges();
		}

		_gameworld.UpdateStaticConfiguration(name, value);
	}
}
