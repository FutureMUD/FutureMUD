#nullable enable

using System.Text.Json;

namespace MudSharp.Economy.Returns;

internal sealed record RevenuePost(long Appointment, long Room, string Role);
internal sealed record BookAuthority(long Contract, string Role);
internal sealed record TaxInstalment(long Shop, long Period, string Due, decimal Remaining);

internal enum SettlementSource { Cash, Credit, Forgiveness }

internal readonly record struct TaxSettlement(decimal Paid = 0M, decimal Offset = 0M, decimal Forgiven = 0M,
	decimal Credited = 0M)
{
	public static TaxSettlement operator +(TaxSettlement a, TaxSettlement b) =>
		new(a.Paid + b.Paid, a.Offset + b.Offset, a.Forgiven + b.Forgiven, a.Credited + b.Credited);
}

internal sealed class FilingPolicy
{
	public string Mode { get; set; } = "standing";
	public bool SeniorReview { get; set; }
	public Dictionary<long, BookAuthority> Grants { get; init; } = [];
	internal bool Enrolled => Mode != "off";
}

// The balance remains the zone's ordinary tax balance. Instalments only identify
// which part of outstanding sales tax has a filing reference and payment deadline.
internal sealed class SalesTaxOffice
{
	public long FilingRoom { get; set; }
	public long Skill { get; set; }
	public int FilingDays { get; set; } = 7;
	public int PaymentDays { get; set; } = 14;
	public int ReviewMonths { get; set; } = 6;
	public List<RevenuePost> Posts { get; init; } = [];
	public Dictionary<long, FilingPolicy> Shops { get; init; } = [];
	public List<TaxInstalment> Instalments { get; init; } = [];

	// Payments share the existing zone save. Roll the allocation totals into the return
	// at the next close so a busy zone does not carry every historical receipt forever.
	public Dictionary<long, Dictionary<long, TaxSettlement>> PendingSettlements { get; init; } = [];

	internal TaxSettlement Pending(long shop, long period) =>
		PendingSettlements.GetValueOrDefault(shop)?.GetValueOrDefault(period) ?? default;

	private void Record(long shop, long period, TaxSettlement movement)
	{
		if (movement == default) return;
		if (!PendingSettlements.TryGetValue(shop, out var periods))
			PendingSettlements[shop] = periods = [];
		periods[period] = periods.GetValueOrDefault(period) + movement;
	}

	internal static SalesTaxOffice? Read(string? data) => data is null ? null :
		JsonSerializer.Deserialize<SalesTaxOffice>(data) ?? throw new InvalidOperationException("Invalid revenue office.");
	internal string Save() => JsonSerializer.Serialize(this);
	internal SalesTaxOffice Copy() => Read(Save())!;
	internal decimal Outstanding(long shop, long period) =>
		Instalments.FirstOrDefault(x => x.Shop == shop && x.Period == period)?.Remaining ?? 0M;

	internal void Discharge(long shop, decimal amount, decimal salesBefore,
		SettlementSource source = SettlementSource.Cash)
	{
		// Pre-enrolment liabilities are older than any return. Pay them first.
		amount -= Math.Max(0M, salesBefore - Instalments.Where(x => x.Shop == shop).Sum(x => x.Remaining));
		for (var i = 0; amount > 0 && i < Instalments.Count; i++)
		{
			var item = Instalments[i];
			if (item.Shop != shop) continue;
			var applied = Math.Min(item.Remaining, amount);
			Record(shop, item.Period, source switch
			{
				SettlementSource.Cash => new(Paid: applied),
				SettlementSource.Credit => new(Offset: applied),
				SettlementSource.Forgiveness => new(Forgiven: applied),
				_ => throw new ArgumentOutOfRangeException(nameof(source))
			});
			amount -= applied;
			if (applied == item.Remaining) Instalments.RemoveAt(i--);
			else Instalments[i] = item with { Remaining = item.Remaining - applied };
		}
	}

	// A loss credit or a refund after suspension can settle a prior return even
	// when this period has nothing new to assess. Follow the normal age order.
	internal (decimal Sales, decimal Credit) OffsetCredit(long shop, decimal sales, decimal credit)
	{
		var offset = Math.Min(sales, credit);
		if (offset <= 0M) return (sales, credit);
		Discharge(shop, offset, sales, SettlementSource.Credit);
		return (sales - offset, credit - offset);
	}

	internal (decimal Sales, decimal Credit) Revise(long shop, long period, string due, decimal delta,
		decimal sales, decimal credit, decimal priorForgiveness = 0M)
	{
		(sales, credit) = OffsetCredit(shop, sales, credit);
		if (delta == 0M) return (sales, credit);
		var index = Instalments.FindIndex(x => x.Shop == shop && x.Period == period);
		if (delta > 0M)
		{
			var increase = delta;
			var offset = Math.Min(delta, credit);
			delta -= offset;
			credit -= offset;
			if (sales < 0M)
			{
				offset = Math.Min(delta, -sales);
				sales += offset;
				delta -= offset;
			}
			Record(shop, period, new(Offset: increase - delta));
			if (delta == 0M) return (sales, credit);
			if (index < 0) Instalments.Add(new(shop, period, due, delta));
			else Instalments[index] = Instalments[index] with { Remaining = Instalments[index].Remaining + delta };
			return (sales + delta, credit);
		}

		// Reduce this assessment first. Any already-settled excess offsets other sales debt,
		// then becomes a credit. Never withdraw cash from the treasury on a revision.
		var reduction = -delta;
		if (index >= 0)
		{
			var item = Instalments[index];
			var applied = Math.Min(item.Remaining, reduction);
			if (applied == item.Remaining) Instalments.RemoveAt(index);
			else Instalments[index] = item with { Remaining = item.Remaining - applied };
			sales -= applied;
			reduction -= applied;
		}
		// A waiver settled no money. Reverse it before issuing any credit for a
		// reduction of an assessment that is no longer outstanding.
		var waived = Math.Min(reduction, priorForgiveness + Pending(shop, period).Forgiven);
		reduction -= waived;
		Record(shop, period, new(Forgiven: -waived, Credited: reduction));
		var other = Math.Min(reduction, Math.Max(sales, 0M));
		Discharge(shop, other, sales, SettlementSource.Credit);
		return (sales - other, credit + reduction - other);
	}
}
