#nullable enable
using System.Globalization;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Wages;

internal enum WageStatus { Draft, Active, PurchasesPaused, Stopped }

/// <summary>The approval is for this identity and this source. Zero office means a rank.</summary>
internal sealed record WageSource(long CharacterId, long ClanId, long OfficeId, decimal Monthly,
	long GradeId, string Effective, bool Retired = false);

internal sealed record WageDesk(long ClanId, long RoomId, long FixtureId, long BankId,
	decimal Hold, decimal IncomeCap, string Income, long[] ExcludedShops, bool Closed = false, long CashboxId = 0);

internal sealed record WageGroup(long Id, long ZoneId, long CurrencyId, string Name)
{
	public WageStatus Status { get; init; }
	public WageSource[] Sources { get; init; } = [];
	public WageDesk[] Desks { get; init; } = [];
	public decimal LocalPercent { get; init; } = 10M;
	public decimal SavePercent { get; init; } = 10M;
	public decimal SavingTargetPercent { get; init; } = 50M;
	public int PeriodDay { get; init; } = 1;
	public int PeriodHour { get; init; }
	public int DelayMinutes { get; init; } = 5;
	public bool Commissioned { get; init; }
	public bool IncomeEnabled { get; init; }
	public WageChoiceReview? ShoppingReview { get; init; }
	public long[] SuspendedLines { get; init; } = [];
	public string ApprovedFrom { get; init; } = "";
	public bool ValidPolicy => Id > 0 && ZoneId > 0 && CurrencyId > 0 &&
		LocalPercent is >= 0 and <= 100 && SavePercent is >= 0 and <= 100 &&
		LocalPercent + SavePercent <= 100 && SavingTargetPercent is >= 0 and <= 1200 &&
		PeriodDay is >= 1 and <= 28 && PeriodHour is >= 0 and <= 23 && DelayMinutes is >= 0 and < 1440;
	public decimal Rate(long character) => Sources.Where(x => x.CharacterId == character && !x.Retired).Sum(x => x.Monthly);
	public bool Collecting => Status is WageStatus.Active or WageStatus.PurchasesPaused;
}

// The only money is the virtual balance. These numbers describe restrictions on it.
internal sealed record WageAccount(long CharacterId, long ZoneId) : IFrameworkItem
{
	public long Id => CharacterId;
	public string FrameworkItemType => "Wage:" + ZoneId.ToString(CultureInfo.InvariantCulture);
	public string Name => $"Household of #{CharacterId}";
	public decimal Savings { get; init; }
	public decimal Held { get; init; }
	public decimal LocalAdded { get; init; }
	public decimal Saved { get; init; }
	public decimal ReliefSpent { get; init; }
	public decimal Assessed { get; init; }
	public decimal LocalRemainder { get; init; }
	public decimal SavingsRemainder { get; init; }
	public decimal RoundingReserve { get; init; }
	public string Period { get; init; } = "";
	public string LastPurchase { get; init; } = "";
	public Dictionary<long, string> LastByLine { get; init; } = [];
	public bool Frozen { get; init; }
	public long EstateId { get; init; }
	public bool Settled { get; init; }
	public string BeneficiaryType { get; init; } = "";
	public long BeneficiaryId { get; init; }
	public bool ClaimsCovered { get; init; }
	public decimal Available(decimal balance) => balance - Savings - Held - RoundingReserve;
	public WageAccount NewPeriod(string period) => Period == period ? this : this with
	{
		Period = period, LocalAdded = 0M, Saved = 0M, ReliefSpent = 0M, Assessed = 0M
	};
}

internal sealed record WageAward(long CharacterId, long OfficeId, long HistoryId, string Due,
	string CollectAfter, decimal Amount, decimal Owed, decimal Rate);

internal sealed record WageBook(long ClanId)
{
	public WageAward[] Claims { get; init; } = [];
	// Separately verified, non-household sums still owed by ordinary payday.
	public Dictionary<long, decimal> OtherPay { get; init; } = [];
	public decimal TrackedDebt(long person) => OtherPay.GetValueOrDefault(person) +
		Claims.Where(x => x.CharacterId == person).Sum(x => x.Owed);
	public decimal? ExpectedFunds { get; init; }
	public string LastAttempt { get; init; } = "";
	public string LastAward { get; init; } = "";
	public string Period { get; init; } = "";
	public decimal Measured { get; init; }
	public decimal Support { get; init; }
	public int Rotation { get; init; }
	public string Warning { get; init; } = "";
	public bool Review { get; init; }
}

internal sealed record WageChoiceReview(string Effective, WageChoiceRevision[] Revisions);
internal sealed record WageChoiceRevision(long ShopperId, WageShoppingChoice[] Before, WageShoppingChoice[] After);
internal sealed record WageOffer(long ShopId, long Line, long? Stock, int Reserve, decimal Limit, decimal? Quote, string Result);
internal sealed record WageReceipt(long GroupId, long CharacterId, string Date, string Action,
	long SourceId, decimal Gross, decimal Household = 0M, decimal Supplement = 0M, decimal Tax = 0M,
	long Reference = 0, long Line = 0, string Detail = "", long ActorId = 0, long AwardId = 0,
	WageOffer[]? Offers = null);
internal sealed record WageAllocation(WageAccount Account, decimal Expenses, decimal Local, decimal Saved);
internal sealed record WageShare(long Key, decimal Amount);

internal static class WagePolicy
{
	internal static decimal Floor(decimal value, decimal step) => decimal.Floor(value / step) * step;

	internal static decimal Supplement(decimal due, decimal cap, decimal real, decimal used) =>
		Math.Max(0M, Math.Min(due, cap - Math.Max(0M, real) - used));

	// Never allocate a fractional coin. Ties rotate across instalments.
	internal static Dictionary<long, decimal> Divide(IReadOnlyList<WageShare> claims,
		decimal funds, decimal unit, int rotation)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unit);
		var total = claims.Sum(x => x.Amount);
		var spend = Floor(Math.Min(total, Math.Max(0M, funds)), unit);
		if (total == 0 || spend == 0) return claims.ToDictionary(x => x.Key, _ => 0M);
		if (spend == total) return claims.ToDictionary(x => x.Key, x => x.Amount);
		var shares = claims.Select((c, i) =>
		{
			var exact = spend * c.Amount / total;
			var lower = Floor(exact, unit);
			return (c.Key, Lower: lower, Remainder: exact - lower, Tie: (i + claims.Count - rotation % claims.Count) % claims.Count);
		}).ToArray();
		var result = shares.ToDictionary(x => x.Key, x => x.Lower);
		var extra = (int)((spend - shares.Sum(x => x.Lower)) / unit);
		foreach (var share in shares.OrderByDescending(x => x.Remainder).ThenBy(x => x.Tie).Take(extra))
			result[share.Key] += unit;
		return result;
	}

	internal static WageAllocation Allocate(WageGroup group, WageAccount account, decimal before,
		decimal net, decimal rate, decimal unit)
	{
		if (!group.ValidPolicy || net < 0M || unit <= 0M || net % unit != 0 || rate < 0 ||
		    account.Available(before) < 0 || account.Savings < 0 || account.Held < 0 || account.Frozen)
			throw new InvalidOperationException("Invalid household allocation.");
		var normal = Math.Min(net, Math.Max(0, rate - account.Assessed));
		var purseCap = Floor(rate * group.LocalPercent / 100M, unit);
		var reserveCap = Floor(rate * group.SavingTargetPercent / 100M, unit);
		var monthlySaving = Floor(rate * group.SavePercent / 100M, unit);
		var localTarget = normal * group.LocalPercent / 100M + account.LocalRemainder;
		var saveTarget = normal * group.SavePercent / 100M + account.SavingsRemainder;
		var local = Math.Max(0M, Math.Min(Floor(localTarget, unit),
			purseCap - Math.Max(account.LocalAdded, account.Available(before))));
		// Two fractional shares can mature on the same one-coin instalment. Set
		// aside the whole coin represented by their combined fractions in advance.
		var rounding = Floor(localTarget % unit + saveTarget % unit, unit);
		var saving = Math.Max(0M, Math.Min(Floor(saveTarget, unit),
			Math.Min(reserveCap - account.Savings, monthlySaving - account.Saved)));
		var expenses = normal + account.RoundingReserve - rounding - local - saving;
		if (expenses < 0) throw new InvalidOperationException("Unfunded fractional household allowance.");
		return new WageAllocation(account with
		{
			Savings = account.Savings + saving, Held = account.Held + net - normal,
			LocalAdded = account.LocalAdded + local, Saved = account.Saved + saving,
			Assessed = account.Assessed + normal, LocalRemainder = localTarget % unit,
			SavingsRemainder = saveTarget % unit, RoundingReserve = rounding
		}, expenses, local, saving);
	}

	internal static WageAccount? Buy(WageAccount account, decimal balance, decimal amount, decimal allowance,
		bool overdue, bool essential, bool allowRelief = true)
	{
		if (amount <= 0 || account.Frozen || account.Available(balance) < 0 || overdue && !essential) return null;
		var draw = Math.Max(0M, amount - account.Available(balance));
		if (draw > 0 && (!allowRelief || !overdue || !essential || draw > account.Savings || draw + account.ReliefSpent > allowance)) return null;
		return account with { Savings = account.Savings - draw, ReliefSpent = account.ReliefSpent + draw };
	}

	internal static MudDateTime Period(WageGroup group, MudDateTime now)
	{
		MudDateTime Anchor(MudDateTime start)
		{
			var next = start + MudTimeSpan.FromMonths(1);
			var day = start + MudTimeSpan.FromDays(group.PeriodDay - 1);
			if (day >= next) day = next - MudTimeSpan.FromDays(1);
			return day + MudTimeSpan.FromHours(group.PeriodHour);
		}
		var month = now.StartOfMonth();
		var anchor = Anchor(month);
		return now >= anchor ? anchor : Anchor(month - MudTimeSpan.FromMonths(1));
	}
}
