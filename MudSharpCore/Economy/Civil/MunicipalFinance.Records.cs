#nullable enable
using System;
using System.Collections.Generic;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal sealed partial record Municipality
{
	public MunicipalFinancePolicy Finance { get; init; } = new();
}

/// <summary>Optional municipal appropriation. All amounts are base units of the office currency.</summary>
internal sealed record MunicipalFinancePolicy
{
	public bool Enabled { get; init; }
	public long LordshipAccountId { get; init; }
	public long CivicAccountId { get; init; }
	public long CourtAccountId { get; init; }
	public decimal CommissionTransfer { get; init; }
	public decimal VirtualTaxableTurnover { get; init; }
	public decimal VirtualTaxRate { get; init; }
	public int ReserveMonths { get; init; } = 3;
	public decimal ReserveTransferCap { get; init; }
	public decimal LevyCap { get; init; }
	public long WarrantAppointmentId { get; init; }
	public string CustodianDutyKey { get; init; } = "";
	public long[] BudgetExecutorAppointmentIds { get; init; } = [];
	public Dictionary<long, decimal> ProtectedBalances { get; init; } = [];
	public int PayDay { get; init; } = 1;
	public int PayHour { get; init; } = 9;
	public MunicipalFinanceRate[] Rates { get; init; } = [];
	public Dictionary<string, decimal> OrderCaps { get; init; } = new(StringComparer.Ordinal);
}

internal sealed record MunicipalFinanceRate(long ClanId, long AppointmentId, decimal MonthlyAmount, int Slots = 1);

internal sealed record MunicipalFinanceBook
{
	public bool Commissioned { get; init; }
	public string PeriodStart { get; init; } = "";
	public long LastTaxEntryId { get; init; }
	public decimal UnallocatedRealTax { get; init; }
	public decimal PendingMeasuredTax { get; init; }
	public decimal UnreceiptedTax { get; init; }
	public List<MunicipalTaxSignature> TaxSignatures { get; init; } = [];
	public decimal PeriodMeasuredTax { get; init; }
	public decimal PeriodLevy { get; init; }
	public decimal PeriodReserveTransfers { get; init; }
	public Dictionary<long, MunicipalWarrantReceipt> Warrants { get; init; } = [];
	public Dictionary<string, decimal> BudgetAdjustments { get; init; } = new(StringComparer.Ordinal);
	public decimal PeriodRealTax { get; init; }
	public decimal PeriodVirtualTax { get; init; }
	public List<MunicipalTaxReview> TaxReviews { get; init; } = [];
	public Dictionary<string, MunicipalReservation> Reservations { get; init; } = new(StringComparer.Ordinal);
	public Dictionary<string, MunicipalPayTerm> Terms { get; init; } = new(StringComparer.Ordinal);
	public Dictionary<string, MunicipalPayable> Payables { get; init; } = new(StringComparer.Ordinal);
}

internal sealed record MunicipalTaxSignature(string Period, decimal Amount);

internal sealed record MunicipalTaxReview(string Period, decimal MeasuredTax, decimal RealTransferred,
	decimal VirtualTransferred, decimal VirtualCeiling, decimal Lordship, decimal Civic, decimal Court);

internal sealed record MunicipalReservation(string Key, string Category, string Period, long AuthorId,
	long PayeeId, decimal Amount, string State = "Pending", long VerifierId = 0);

internal sealed record MunicipalPayTerm(string Key, string TermId, long ClanId, long AppointmentId,
	long CharacterId, long AccountId, decimal Rate, int Months, string Start, string End, string LastPeriod,
	decimal Booked = 0M, bool Closed = false);

internal sealed record MunicipalPayable(string Key, long CharacterId, long AccountId, decimal Amount,
	string Description, bool Collected = false, string? PayableOn = null);

internal sealed record MunicipalWarrantReceipt(long MotionId, string Kind, string Reference,
	long SourceClanId, long TargetClanId, decimal Amount, string Period);
