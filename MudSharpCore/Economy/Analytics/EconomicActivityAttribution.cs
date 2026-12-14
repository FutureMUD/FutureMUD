#nullable enable

using MudSharp.Economy.Currency;
using MudSharp.GameItems;
using MudSharp.Framework;
using MudSharp.Character;
using MudSharp.Construction;

namespace MudSharp.Economy;

/// <summary>
/// Tracks nested FutureProg attribution and batches currency destruction. Prog execution is synchronous, so
/// thread-local value scopes avoid AsyncLocal and closure allocations on every ordinary prog execution.
/// </summary>
internal static class EconomicActivityAttribution
{
	[ThreadStatic]
	private static long? _currentProgId;
	[ThreadStatic]
	private static DeletionAttribution? _currentDeletion;

	public static long? ProgId => _currentProgId;
	public static bool IsTrackingDeletion => _currentDeletion is not null;

	public static Scope ForProg(long progId)
	{
		var previous = _currentProgId;
		_currentProgId = progId;
		return new Scope(previous, null, null, true, false);
	}

	public static Scope ForDeletion(IFuturemud gameworld, EconomicActivityType activityType, long? referenceId,
		string referenceType, object? target = null)
	{
		var previous = _currentDeletion;
		_currentDeletion = new DeletionAttribution(activityType, referenceId, referenceType,
			target is null ? null : ResolveEconomicZoneId(gameworld, target));
		return new Scope(null, previous, gameworld, false, true);
	}

	public static void SetDeletionTarget(IFuturemud gameworld, object target,
		bool preserveZoneWhenUnresolved = false)
	{
		if (_currentDeletion is { } attribution)
		{
			attribution.EconomicZoneFallbackId = ResolveEconomicZoneId(gameworld, target) ??
				(preserveZoneWhenUnresolved ? attribution.EconomicZoneFallbackId : null);
		}
	}

	public static CurrencyDeletionSnapshot? CaptureDeletedCurrency(IFuturemud gameworld, IGameItem item)
	{
		if (!IsTrackingDeletion)
		{
			return null;
		}
		var pile = item.GetItemType<ICurrencyPile>();
		if (pile is null || pile.TotalValue == 0.0M) return null;

		return new CurrencyDeletionSnapshot(pile.Currency.Id,
			ResolveEconomicZoneId(gameworld, item) ?? _currentDeletion?.EconomicZoneFallbackId, pile.TotalValue);
	}

	public static void RecordDeletedCurrency(CurrencyDeletionSnapshot? snapshot)
	{
		if (snapshot is null || _currentDeletion is null) return;
		_currentDeletion.Add(snapshot.Value.CurrencyId, snapshot.Value.EconomicZoneId, snapshot.Value.Amount);
	}

	public static decimal ActualCurrencyAdded(decimal previousValue, decimal currentValue) =>
		currentValue - previousValue;

	public static decimal ActualCurrencyRetired(decimal removedValue, decimal returnedChange) =>
		removedValue - returnedChange;

	public static void RecordCurrencyCreated(IFuturemud gameworld, EconomicActivityType activityType,
		ICurrency currency, decimal actualValue,
		long? destinationId, string? destinationType, long? referenceId, string referenceType,
		long? economicZoneId = null)
	{
		gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			activityType, EconomicVolumeClassification.Source, currency.Id, actualValue,
			economicZoneId, DestinationId: destinationId, DestinationType: destinationType,
			ReferenceId: referenceId, ReferenceType: referenceType));
	}

	public static void RecordCurrencyGiven(IFuturemud gameworld, ICurrency currency, decimal previousValue,
		decimal currentValue, long? destinationId, string? destinationType, long? progId, long? economicZoneId)
	{
		gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.ProgCurrencyGive, EconomicVolumeClassification.Source, currency.Id,
			ActualCurrencyAdded(previousValue, currentValue), DestinationId: destinationId,
			DestinationType: destinationType, EconomicZoneId: economicZoneId,
			ReferenceId: progId, ReferenceType: "FutureProg"));
	}

	public static void RecordCurrencyTaken(IFuturemud gameworld, ICurrency currency, decimal removedValue,
		decimal returnedChange, long? sourceId, string? sourceType, long? progId, long? economicZoneId)
	{
		gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.ProgCurrencyTake, EconomicVolumeClassification.Sink, currency.Id,
			ActualCurrencyRetired(removedValue, returnedChange), SourceId: sourceId, SourceType: sourceType,
			EconomicZoneId: economicZoneId, ReferenceId: progId, ReferenceType: "FutureProg"));
	}

	public static long? ResolveEconomicZoneId(IFuturemud gameworld, object target)
	{
		var room = target switch
		{
			IRoom roomTarget => roomTarget,
			ICharacter characterTarget => characterTarget.Location,
			IGameItem itemTarget => itemTarget.LocationLevelPerceivable as IRoom ??
				(itemTarget.LocationLevelPerceivable as ICharacter)?.Location,
			_ => null
		};
		return room is null
			? null
			: gameworld.EconomicZones.FirstOrDefault(x => x.ZoneForTimePurposes == room.Zone)?.Id;
	}

	internal readonly record struct CurrencyDeletionSnapshot(long CurrencyId, long? EconomicZoneId, decimal Amount);

	internal sealed class DeletionAttribution(EconomicActivityType activityType, long? referenceId,
		string referenceType, long? economicZoneFallbackId)
	{
		private Dictionary<(long CurrencyId, long? EconomicZoneId), decimal>? _amounts;

		public EconomicActivityType ActivityType { get; } = activityType;
		public long? ReferenceId { get; } = referenceId;
		public string ReferenceType { get; } = referenceType;
		public long? EconomicZoneFallbackId { get; set; } = economicZoneFallbackId;

		public void Add(long currencyId, long? economicZoneId, decimal amount)
		{
			var key = (currencyId, economicZoneId);
			_amounts ??= new Dictionary<(long CurrencyId, long? EconomicZoneId), decimal>();
			_amounts[key] = _amounts.GetValueOrDefault(key) + amount;
		}

		public void Flush(IFuturemud gameworld)
		{
			if (_amounts is null) return;
			foreach (var amount in _amounts)
			{
				gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
					ActivityType, EconomicVolumeClassification.Sink, amount.Key.CurrencyId, amount.Value,
					EconomicZoneId: amount.Key.EconomicZoneId,
					ReferenceId: ReferenceId, ReferenceType: ReferenceType));
			}
		}
	}

	internal readonly struct Scope(long? previousProgId, DeletionAttribution? previousDeletion,
		IFuturemud? deletionGameworld, bool restoresProgId, bool restoresDeletion) : IDisposable
	{
		public void Dispose()
		{
			if (restoresProgId) _currentProgId = previousProgId;
			if (restoresDeletion)
			{
				var completed = _currentDeletion;
				_currentDeletion = previousDeletion;
				completed?.Flush(deletionGameworld!);
			}
		}
	}
}
