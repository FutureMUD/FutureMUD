#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class NpcAgentAdmissionTests
{
	private static readonly DateTime Hour = new(2026, 12, 14, 8, 0, 0, DateTimeKind.Utc);

	private static NpcAgentRequestReservation Row(long body = 2, long definition = 1, int hoursAgo = 0,
		bool attention = false, bool submitted = true, bool settled = true, long? input = 11, long? output = 3)
	{
		var at = Hour.AddHours(-hoursAgo);
		return new NpcAgentRequestReservation
		{
			ArtificialIntelligenceId = definition,
			NpcCharacterId = body,
			HourWindowUtc = at,
			DayWindowUtc = at.Date,
			ReservedInputTokens = 100,
			ReservedOutputTokens = 20,
			ActualInputTokens = input,
			ActualOutputTokens = output,
			IsAttentionRequest = attention,
			WasSubmitted = submitted,
			IsSettled = settled,
			IsInFlight = !settled
		};
	}

	[TestMethod]
	public void ProviderCounters_KeepMissingUsageUncertainAndAcceptGenuineZero()
	{
		using var data = JsonDocument.Parse("""[0, 17, -1, null, "bad", 1.5, 9223372036854775808]""");
		var counts = data.RootElement.EnumerateArray().Select(NpcAgentRuntime.ReportedTokens).ToArray();
		CollectionAssert.AreEqual(new long?[] { 0, 17, null, null, null, null, null }, counts);
	}

	[TestMethod]
	public void DailyTotals_ChargeUncertainAndPendingUsageButKeepHourBodyAndAttentionSeparate()
	{
		var ledger = new[]
		{
			Row(),
			Row(attention: true, input: null, output: null),
			Row(settled: false, input: null, output: 4),
			Row(attention: true, submitted: false, settled: false, input: 10, output: null),
			Row(attention: true, submitted: false, input: 0, output: 0),
			Row(hoursAgo: 1, attention: true),
			Row(definition: 3, attention: true),
			Row(body: 9, attention: true),
			Row(hoursAgo: 9, settled: false, input: null, output: null)
		}.AsQueryable();

		var usage = NpcAgentStore.UsageForAdmission(ledger, 1, 2, Hour.Date, Hour);
		Assert.AreEqual(new NpcAgentStore.DailyUsage(310, 282, 4, 2), usage);
		Assert.AreEqual(new NpcAgentStore.DailyUsage(310, 0, 0, 0),
			NpcAgentStore.UsageForAdmission(ledger, 1, 55, Hour.Date, Hour));
		Assert.AreEqual(new NpcAgentStore.DailyUsage(0, 0, 0, 0),
			NpcAgentStore.UsageForAdmission(ledger, 1, 2, Hour.Date.AddDays(1), Hour.AddDays(1)));
	}

	[TestMethod]
	public void Allowances_AnExactFitIsAdmittedAndEachLimitIsIndependent()
	{
		var request = new NpcAgentStore.RequestAllowance(1, 2, true, 12, 8, 5, 2, 100);
		var usage = new NpcAgentStore.DailyUsage(980, 80, 4, 1);
		Assert.IsTrue(request.Valid);
		Assert.AreEqual(string.Empty, request.Refusal(usage, 1000));
		Assert.AreEqual("World daily token allowance cannot cover this request", request.Refusal(usage, 999));
		Assert.AreEqual("NPC daily token allowance cannot cover this request",
			request.Refusal(usage with { BodyTokens = 81 }, 1000));
		Assert.AreEqual("NPC hourly request limit reached", request.Refusal(usage with { Requests = 5 }, 1000));
		Assert.AreEqual("NPC hourly attention limit reached", request.Refusal(usage with { Attention = 2 }, 1000));
		Assert.AreEqual(string.Empty, (request with { Attention = false }).Refusal(usage with { Attention = 2 }, 1000));
		Assert.IsFalse((request with { Input = -1 }).Valid);
		Assert.IsFalse((request with { Hourly = 0 }).Valid);
		Assert.AreEqual("World daily token allowance cannot cover this request",
			(request with { Input = long.MaxValue }).Refusal(usage, long.MaxValue));
	}

	[TestMethod]
	public void SettledSummary_TracksEachBodyAndStillReadsEarlierPendingAndLaterOutOfOrderReplies()
	{
		var rows = new List<NpcAgentRequestReservation>();
		void Add(long id, NpcAgentRequestReservation row)
		{
			row.Id = id;
			rows.Add(row);
		}

		Add(2, Row(attention: true));
		Add(3, Row(body: 9, input: null, output: null));
		Add(5, Row(definition: 3, attention: true, input: 4));
		Add(6, Row(submitted: false, input: 0, output: 0));
		var open = Row(attention: true, settled: false, input: null, output: null);
		Add(8, open);
		Add(12, Row(body: 9, hoursAgo: 1));
		var ledger = new NpcAgentStore.AdmissionLedger();
		void Verify(DateTime hour)
		{
			foreach (var (definition, body) in new[] { (1, 2), (1, 9), (3, 2), (3, 55) })
			{
				var all = NpcAgentStore.UsageForAdmission(rows.AsQueryable(), definition, body, hour.Date, hour);
				Assert.AreEqual(all, ledger.Read(rows.AsQueryable(), definition, body, hour));
			}
		}

		Verify(Hour);
		open.IsSettled = true;
		open.IsInFlight = false;
		open.ActualInputTokens = 3;
		open.ActualOutputTokens = 1;
		Add(15, Row(attention: true, settled: false, input: null, output: 11));
		Verify(Hour);
		Verify(Hour.AddHours(1));
		Verify(Hour.AddDays(1));
	}

	[TestMethod]
	public void LevelCharges_IncludeOnlyCurrentBodyHourAndCommittedOrPendingRequests()
	{
		var rows = new List<NpcAgentRequestReservation>();
		void Add(string level, NpcAgentRequestReservation row)
		{
			row.Id = rows.Count + 1;
			row.ThinkingLevel = level;
			rows.Add(row);
		}

		Add("appraisal", Row(attention: true));
		Add("routine", Row());
		Add("appraisal", Row(hoursAgo: 1));
		Add("reasoning", Row(definition: 2));
		Add("routine", Row(body: 3));
		Add("routine", Row(submitted: false, input: 0, output: 0));
		Add("reasoning", Row(input: null, output: null));
		var pending = Row(settled: false, input: null, output: null);
		Add("appraisal", pending);
		var ledger = new NpcAgentStore.AdmissionLedger();
		var usage = ledger.Read(rows.AsQueryable(), 1, 2, Hour);
		Assert.AreEqual((2, 1, 1), (usage.Appraisal, usage.Routine, usage.Reasoning));
		Assert.IsFalse(new NpcAgentStore.LevelCharge("appraisal", 2, default).Permits(usage, Hour));
		Assert.IsFalse(new NpcAgentStore.LevelCharge("unknown", 2, default).Permits(usage, Hour));
		pending.WasSubmitted = false;
		pending.IsInFlight = false;
		pending.IsSettled = true;
		pending.ActualInputTokens = pending.ActualOutputTokens = 0;
		Add("routine", Row());
		usage = ledger.Read(rows.AsQueryable(), 1, 2, Hour);
		Assert.AreEqual((1, 2, 1), (usage.Appraisal, usage.Routine, usage.Reasoning));
		var carried = new NpcAgentStore.LevelCharge("routine", 3, (Hour, 1));
		Assert.IsFalse(carried.Permits(usage, Hour));
		Assert.IsTrue((carried with { LegacyUsage = default }).Permits(usage, Hour));
		var next = Hour.AddHours(1);
		Assert.IsTrue(carried.Permits(ledger.Read(rows.AsQueryable(), 1, 2, next), next));
	}

	[TestMethod]
	public void SettledSummary_EmptyStartAndOversizeCastStillReadEveryCharge()
	{
		var ledger = new NpcAgentStore.AdmissionLedger();
		var rows = new List<NpcAgentRequestReservation>();
		Assert.AreEqual(new NpcAgentStore.DailyUsage(0, 0, 0, 0), ledger.Read(rows.AsQueryable(), 1, 2, Hour));
		for (var i = 1; i <= 1025; i++)
		{
			var row = Row(body: i);
			row.Id = i;
			rows.Add(row);
		}

		Assert.AreEqual(new NpcAgentStore.DailyUsage(14350, 14, 1, 0), ledger.Read(rows.AsQueryable(), 1, 1025, Hour));
		Assert.AreEqual(new NpcAgentStore.DailyUsage(14350, 14, 0, 0),
			ledger.Read(rows.AsQueryable(), 1, 1025, Hour.AddHours(1)));
	}
}
