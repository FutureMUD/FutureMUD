#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.RPG.Influences;
using System;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceDevotionTests
{
	private static readonly DateTime Now = new(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc);
	private static readonly InfluenceDevotion Terms = new(7, 3, 86400);

	[TestMethod]
	public void Credit_OneOrSeveralUnits_CrossesTheSamePriceBoundaries()
	{
		var record = new ServiceRecord();
		var balance = record.Credit(Terms, Now, 1, 0, 12);
		balance = record.Credit(Terms, Now, 2, balance, 12);
		Assert.AreEqual(3.0, balance);
		balance = record.Credit(Terms, Now, 3, balance, 12);
		Assert.AreEqual(4.25, balance);
		// Spending is independent of recent service. The next unit still costs a quarter.
		Assert.AreEqual(3.5, record.Credit(Terms, Now, 1, balance - 1, 12));

		record = new ServiceRecord();
		balance = 0;
		foreach (var expected in new[] { 1.0, 2, 3, 3.5, 4, 4.25, 4.5, 4.75, 5, 5.125 })
		{
			balance = record.Credit(Terms, Now, 1, balance, 12);
			Assert.AreEqual(expected, balance);
		}
		for (var i = 10; i < 65; i++) balance = record.Credit(Terms, Now, 1, balance, 12);
		Assert.AreEqual(8.0, balance);
	}

	[TestMethod]
	public void Credit_RollingExpiryAndRestart_RetainsEarningsAndOnlyRepricesNewWork()
	{
		var record = new ServiceRecord();
		var balance = record.Credit(Terms, Now, 3, 0, 12);
		balance = record.Credit(Terms, Now.AddHours(23), 1, balance, 12);
		Assert.AreEqual(3.5, balance);
		record = InfluenceJson.Read<ServiceRecord>(InfluenceJson.Write(record));
		Assert.IsTrue(record.HasServed);
		balance = record.Credit(Terms, Now.AddDays(1).AddTicks(-1), 1, balance, 12);
		Assert.AreEqual(4.0, balance);
		balance = record.Credit(Terms, Now.AddDays(1), 1, balance, 12);
		Assert.AreEqual(5.0, balance);
		Assert.AreEqual(3, record.RecentUtcTicks.Count);
		Assert.IsTrue(record.RecentUtcTicks.All(t => t > Now.Ticks));
	}

	[TestMethod]
	public void Credit_FullOrOverflowing_RecordsServiceWithoutBankingExcess()
	{
		var full = new ServiceRecord();
		Assert.AreEqual(12.0, full.Credit(Terms, Now, 3, 12, 12));
		Assert.IsTrue(full.HasServed);
		Assert.AreEqual(0, full.RecentUtcTicks.Count);
		Assert.AreEqual(12.0, full.Credit(Terms, Now, 3, 11.75, 12));
		Assert.AreEqual(1, full.RecentUtcTicks.Count);
		Assert.AreEqual(9.0, full.Credit(Terms, Now, 1, 8, 12));
	}

	[TestMethod]
	public void Copy_ProvisionalProgress_DoesNotMutateCommittedStudyOrPrices()
	{
		var state = InfluenceState.Start(InfluenceTemplates.Load("sanctity"));
		state.Service = new ServiceRecord { AwaitingPractice = [12], ShiftHours = new() { [7] = 0.1 } };
		state.Service.Credit(Terms, Now, 1, 0, 12);
		var copy = state.Copy();
		copy.Service!.ShiftHours[7] += 0.1;
		Assert.AreEqual(0.1, state.Service.ShiftHours[7]);
		copy.Service!.AwaitingPractice.Remove(12);
		copy.Service.Lessons.Add(12);
		copy.Service.Credit(Terms, Now, 2, 1, 12);
		Assert.IsTrue(state.Service.AwaitingPractice.Contains(12));
		Assert.AreEqual(0, state.Service.Lessons.Count);
		Assert.AreEqual(1, state.Service.RecentUtcTicks.Count);
		var reloaded = InfluenceJson.Read<InfluenceState>(InfluenceJson.Write(copy));
		Assert.AreEqual(3, reloaded.Service!.RecentUtcTicks.Count);
		Assert.AreEqual(0.2, reloaded.Service.ShiftHours[7]);
		Assert.IsTrue(reloaded.Service.Lessons.Contains(12));
		Assert.AreEqual(0, reloaded.Service.AwaitingPractice.Count);
	}

	[TestMethod]
	public void Validate_UnreliableDeliveryAndOverlappingRescueTerms_AreRejected()
	{
		var definition = InfluenceTemplates.Load("sanctity");
		var rescue = new ServiceRescue(-40, 0, MudSharp.Health.WoundSeverity.Moderate, 3600, 86400, 3, "Safe.");
		(definition with { Devotion = Terms with { Rescue = rescue } }).Validate();
		foreach (var invalid in new[] { rescue with { SafeMinimum = -40 }, rescue with { DangerMaximum = -101 },
			         rescue with { RepeatSeconds = 60 }, rescue with { MinimumSeverity = MudSharp.Health.WoundSeverity.Minor } })
			Assert.ThrowsExactly<ArgumentException>(() =>
				(definition with { Devotion = Terms with { Rescue = invalid } }).Validate());
		var devotion = new InfluenceDevotion(7, 3, 86400);
		devotion.Deliveries[1] = new ServiceDelivery(5, [1], null!, 1, 1800, "Delivered.");
		Assert.ThrowsExactly<ArgumentException>(() => (definition with { Devotion = devotion }).Validate());
	}

	[TestMethod]
	public void Validate_MinistriesNeedAuthoritySchoolAndDuration_AndRejectUnappliedCosts()
	{
		foreach (var kind in new[] { InfluenceRiteKind.CharacterMinistry, InfluenceRiteKind.ItemMinistry })
		{
			var rules = InfluenceTemplates.Load("sanctity");
			var rite = new InfluenceRite(kind, "Attend the case.", SchoolId: 2, AccessProgId: 5, DurationSeconds: 30);
			rules.Rites["attend"] = rite;
			InfluenceJson.Read<InfluenceDefinition>(InfluenceJson.Write(rules)).Validate();
			foreach (var invalid in new[] { rite with { AccessProgId = null }, rite with { SchoolId = null },
				         rite with { DurationSeconds = 0 }, rite with { Cost = 1 }, rite with { Attended = true },
				         rite with { LiquidId = 1, Volume = 0.05 }, rite with { CooldownSeconds = 60 } })
			{
				rules.Rites["attend"] = invalid;
				Assert.ThrowsExactly<ArgumentException>(() => rules.Validate());
			}
		}
	}

	[TestMethod]
	public void Validate_StudyAndExercise_MustReferToEachOtherAndRequireSupplies()
	{
		var devotion = new InfluenceDevotion(3, 3, 86400);
		var rules = InfluenceTemplates.Load("sanctity") with { Devotion = devotion };
		devotion.Lessons[8] = new ServiceLesson(1, 2, 3, 2, [19], 4, RehearsalSpellId: 7);
		Assert.ThrowsExactly<ArgumentException>(() => rules.Validate());
		devotion.Spells[7] = new ServicePractice(8, 1, 3600, "Ready.", InputLiquidId: 1,
			OutputLiquidId: 2, Volume: 0.05, PreparationSeconds: 60, VesselPrototypeId: 6);
		InfluenceJson.Read<InfluenceDefinition>(InfluenceJson.Write(rules)).Validate();
		devotion.Spells[7] = devotion.Spells[7] with { OutputLiquidId = 1 };
		Assert.ThrowsExactly<ArgumentException>(() => rules.Validate());
		devotion.Spells[7] = devotion.Spells[7] with { OutputLiquidId = 2, VesselPrototypeId = 0 };
		Assert.ThrowsExactly<ArgumentException>(() => rules.Validate());
	}
}
