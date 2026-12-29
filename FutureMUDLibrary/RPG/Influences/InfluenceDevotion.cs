#nullable enable

using MudSharp.Health;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

/// <summary>Optional, world-authored links between a scale and a private magic reserve.</summary>
public sealed record InfluenceDevotion(long ResourceId, int FullRateUnits, int WindowSeconds)
{
	public Dictionary<long, ServicePractice> Spells { get; init; } = [];
	public Dictionary<long, ServiceLesson> Lessons { get; init; } = [];
	public Dictionary<long, ServiceShift> Shifts { get; init; } = [];
	public Dictionary<long, ServiceDelivery> Deliveries { get; init; } = [];
	public ServiceContact? Contact { get; init; }
	public ServiceRescue? Rescue { get; init; }

	internal void Validate(InfluenceDefinition rules)
	{
		if (ResourceId <= 0 || FullRateUnits < 0 || WindowSeconds <= 0 ||
		    Spells is null || Lessons is null || Shifts is null || Deliveries is null ||
		    Lessons.Keys.Intersect(Shifts.Keys).Any() ||
		    Lessons.Keys.Concat(Shifts.Keys).Any(id => rules.Service.Values.Any(x => x.ProjectId == id) ||
		                                              rules.Settlements.Values.Any(x => x.ProjectId == id)))
			throw new ArgumentException("Invalid service reserve or conflicting project outcomes.");

		foreach (var (id, lesson) in Lessons)
		{
			if (id <= 0 || lesson is null || lesson.KnowledgeId <= 0 || lesson.MeritId <= 0 ||
			    lesson.EligibilityProgId <= 0 || lesson.SkillId is <= 0 || lesson.SourceItems is null ||
			    lesson.SourceItems.Any(x => x <= 0) ||
			    lesson.AlternativeProgId is <= 0 || lesson.MinimumHours <= 0 || !double.IsFinite(lesson.MinimumHours) ||
			    lesson.RehearsalSpellId is { } rehearsal && (!Spells.TryGetValue(rehearsal, out var practice) ||
			        practice is null || practice.LessonProjectId != id || practice.Protection is not null ||
			        lesson.SkillId is null || lesson.SourceItems.Length == 0))
				throw new ArgumentException($"Invalid lesson project #{id}.");
		}

		foreach (var (id, spell) in Spells)
		{
			if (id <= 0 || spell is null || !Lessons.ContainsKey(spell.LessonProjectId) ||
			    spell.Cost <= 0 || spell.CooldownSeconds < 0 || spell.AuthorityProgId is <= 0 ||
			    string.IsNullOrWhiteSpace(spell.Success) || spell.VesselPrototypeId is <= 0 ||
			    (spell.Protection is { } protection
				    ? !rules.Protections.TryGetValue(protection, out var rule) || !rule.Seconds.HasValue ||
				      spell.InputLiquidId.HasValue || spell.OutputLiquidId.HasValue || spell.VesselPrototypeId.HasValue ||
				      spell.PreparationSeconds != 0
				    : spell.InputLiquidId is not > 0 || spell.OutputLiquidId is not > 0 ||
				      spell.InputLiquidId == spell.OutputLiquidId || !double.IsFinite(spell.Volume) ||
				      spell.Volume <= 0 || spell.PreparationSeconds <= 0))
				throw new ArgumentException($"Invalid service spell #{id}.");
		}

		foreach (var (id, shift) in Shifts)
		{
			if (id <= 0 || shift is null || shift.RoomIds is not { Length: > 0 } || shift.RoomIds.Any(x => x <= 0) ||
			    shift.Units is < 1 or > 3 || shift.MinimumHours <= 0 || !double.IsFinite(shift.MinimumHours) ||
			    shift.PeriodSeconds <= 0 || shift.ReleaseSeconds <= 0 || string.IsNullOrWhiteSpace(shift.Completion))
				throw new ArgumentException($"Invalid shift project #{id}.");
		}

		foreach (var (id, work) in Deliveries)
		{
			if (id <= 0 || work is null || work.ProductId <= 0 || work.SourceRooms is not { Length: > 0 } ||
			    work.SourceRooms.Any(x => x <= 0) || work.Destinations is not { Count: > 0 } ||
			    work.Destinations.Any(x => x.Key <= 0 || x.Value <= 0) || work.Units is < 1 or > 3 ||
			    work.PeriodSeconds <= 0 || string.IsNullOrWhiteSpace(work.Completion))
				throw new ArgumentException($"Invalid delivery craft #{id}.");
		}

		if (Rescue is { } rescue && (rescue.DangerMaximum < rules.Minimum || rescue.SafeMinimum > rules.Maximum ||
		    rescue.DangerMaximum >= rescue.SafeMinimum || rescue.Units is < 1 or > 3 ||
		    rescue.IncidentSeconds <= 0 || rescue.RepeatSeconds < rescue.IncidentSeconds ||
		    !Enum.IsDefined(rescue.MinimumSeverity) || rescue.MinimumSeverity < WoundSeverity.Moderate ||
		    string.IsNullOrWhiteSpace(rescue.Completion)))
			throw new ArgumentException("Invalid rescue thresholds or duration.");

		if (Contact is { } contact && (contact.LiquidId <= 0 || contact.SusceptibleProgId is <= 0 ||
		    contact.Threshold < rules.Minimum || contact.Threshold > rules.Maximum ||
		    !double.IsFinite(contact.Volume) || contact.Volume <= 0 || !double.IsFinite(contact.Damage) ||
		    contact.Damage <= 0 || string.IsNullOrWhiteSpace(contact.Warning)))
			throw new ArgumentException("Invalid contact reaction.");
	}
}

public sealed record ServicePractice(long LessonProjectId, int Cost, int CooldownSeconds, string Success,
	long? AuthorityProgId = null, string? Protection = null, long? InputLiquidId = null,
	long? OutputLiquidId = null, double Volume = 0, int PreparationSeconds = 0, long? VesselPrototypeId = null);

public sealed record ServiceLesson(long KnowledgeId, long MeritId, long EligibilityProgId, double MinimumHours,
	long[] SourceItems, long? SkillId = null, bool RequiresService = false, long? AlternativeProgId = null,
	bool AllowOfflineStudy = false, long? RehearsalSpellId = null);

public sealed record ServiceShift(long[] RoomIds, int Units, double MinimumHours, int PeriodSeconds, string Completion,
	int ReleaseSeconds = 120);

/// <summary>Destination keys are permanent container identities. Each value pins that container to its receiving room.</summary>
public sealed record ServiceDelivery(long ProductId, long[] SourceRooms, Dictionary<long, long> Destinations,
	int Units, int PeriodSeconds, string Completion, bool MakerOnly = false);

public sealed record ServiceContact(long LiquidId, decimal Threshold, double Volume, double Damage,
	DamageType DamageType, string Warning, long? SusceptibleProgId = null, bool Enabled = false);

public sealed record ServiceRescue(decimal DangerMaximum, decimal SafeMinimum, WoundSeverity MinimumSeverity,
	int IncidentSeconds, int RepeatSeconds, int Units, string Completion);

public sealed record ServiceInjury(Guid CaseId, long BodyId, long RoomId, string ExposureKey, DateTime Wounded,
	DateTime Opened);

/// <summary>
/// The spendable amount lives in Characters_MagicResources. This checkpoint is saved alongside it and the
/// unique work receipt. Real time controls the price of the next unit. Expiry never awards a second payment.
/// </summary>
public sealed class ServiceRecord
{
	public List<long> RecentUtcTicks { get; set; } = [];
	public HashSet<long> AwaitingPractice { get; set; } = [];
	public HashSet<long> Lessons { get; set; } = [];
	public Dictionary<long, double> ShiftHours { get; set; } = [];
	public ServiceInjury? Injury { get; set; }
	public DateTime? RescuedUntil { get; set; }
	public bool HasServed { get; set; }

	public ServiceRecord Copy() => new()
	{
		RecentUtcTicks = [.. RecentUtcTicks],
		AwaitingPractice = [.. AwaitingPractice],
		Lessons = [.. Lessons],
		ShiftHours = new(ShiftHours),
		Injury = Injury,
		RescuedUntil = RescuedUntil,
		HasServed = HasServed
	};

	public double Credit(InfluenceDevotion rule, DateTime utc, int units, double balance, double cap)
	{
		if (units is < 1 or > 3 || !double.IsFinite(balance) || !double.IsFinite(cap) || cap < 0 ||
		    balance < 0 || balance > cap || rule.WindowSeconds <= 0 || rule.FullRateUnits < 0)
			throw new ArgumentOutOfRangeException(nameof(units), "Invalid service amount or balance.");

		var cutoff = utc.Ticks - rule.WindowSeconds * TimeSpan.TicksPerSecond;
		RecentUtcTicks.RemoveAll(x => x <= cutoff);
		HasServed = true;
		while (units-- > 0 && balance < cap)
		{
			// After the full-price units, buckets of 2, 4, 8 ... consecutive units each buy one point.
			var extra = RecentUtcTicks.Count - rule.FullRateUnits;
			var price = extra < 0 ? 1 : 1L << System.Numerics.BitOperations.Log2((uint)extra + 2);
			balance = Math.Min(cap, balance + 1.0 / price);
			RecentUtcTicks.Add(utc.Ticks);
		}

		return balance;
	}
}
