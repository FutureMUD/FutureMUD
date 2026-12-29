#nullable enable

using System;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Civil;
using MudSharp.Framework;
using MudSharp.Health;
using MudSharp.TimeAndDate;

namespace MudSharp_Unit_Tests;

public partial class MudDateTimeTests
{
	private static DeathRiteRegistry.Receipt RiteReceipt() =>
		new(7, 99, 101, 62, "lastrites", "crisis", "completed", "date");

	[TestMethod]
	public void DeathReturns_WhenTheClockMatures_OnlyRitesAndActualCoverDetermineTheOutcome()
	{
		var f = new BurialFixture();
		var subject = new DeathReturn(101, FuneralCase.AfterDays(f.Zone, 12), RiteReceipt());
		f.Now += MudTimeSpan.FromDays(11);
		Assert.AreEqual(ReturnOutcome.Waiting, subject.Outcome(subject.IsDue(f.Zone), false, false));
		f.Now += MudTimeSpan.FromDays(1);
		Assert.IsTrue(subject.IsDue(f.Zone));
		Assert.AreEqual(ReturnOutcome.Quiet, subject.Outcome(true, true, true));
		Assert.AreEqual(ReturnOutcome.Confined, subject.Outcome(true, true, false));
		Assert.AreEqual(ReturnOutcome.Hollow, subject.Outcome(true, false, true));
		Assert.AreEqual(ReturnOutcome.Hollow, subject.Outcome(true, false, false));
		var uncommended = subject with { Rites = null };
		Assert.AreEqual(ReturnOutcome.Returned, uncommended.Outcome(true, true, true));
		Assert.AreEqual(ReturnOutcome.Returned, uncommended.Outcome(true, true, false));
		Assert.AreEqual(ReturnOutcome.Returned, uncommended.Outcome(true, false, false));
		Assert.AreEqual(ReturnOutcome.Offstage, (uncommended with { NpcId = 400 }).Outcome(true, false, false));
		Assert.AreEqual(ReturnOutcome.Walking, (subject with { NpcId = 401 }).Outcome(true, false, false));
		Assert.AreEqual(ReturnOutcome.Spent, (subject with { Spent = true }).Outcome(true, false, false));
	}

	[TestMethod]
	public void DeathReturns_NpcRecoveryExpiresOnlyAfterAFullStableDay()
	{
		var f = new BurialFixture();
		var registry = CivilRegistry.For(f.World);
		var health = new Mock<IHealthStrategy>();
		var patient = Mock.Of<ICharacter>(x => x.Id == 99 && x.Gameworld == f.World &&
			x.Body == Mock.Of<IBody>(b => b.Id == 101) && x.HealthStrategy == health.Object &&
			x.State == CharacterState.Awake && !x.IsPlayerCharacter);
		var actors = new All<ICharacter> { patient };
		Mock.Get(f.World).SetupGet(x => x.Actors).Returns(actors);
		Mock.Get(f.World).SetupGet(x => x.Characters).Returns(new All<ICharacter>());
		registry.Put(7, "LastRites", "99", RiteReceipt());
		DeathRiteRegistry.CheckRecoveries(f.World);
		Assert.IsNotNull(DeathRiteRegistry.Current(f.Zone, patient)?.RecoveryUntil);
		health.Setup(x => x.IsCriticallyInjured(patient)).Returns(true);
		DeathRiteRegistry.CheckRecoveries(f.World);
		f.Now += MudTimeSpan.FromDays(2);
		Assert.AreEqual(RiteReceipt(), DeathRiteRegistry.Current(f.Zone, patient));
		health.Setup(x => x.IsCriticallyInjured(patient)).Returns(false);
		DeathRiteRegistry.CheckRecoveries(f.World);
		f.Now += MudTimeSpan.FromDays(1);
		Assert.IsNull(DeathRiteRegistry.Current(f.Zone, patient));
		DeathRiteRegistry.CheckRecoveries(f.World);
		Assert.IsFalse(DeathRiteRegistry.HasReceipts(f.Zone));
	}

	[TestMethod]
	public void DeathReturns_AbsentPolicyAndOldCases_AreInert()
	{
		var f = new BurialFixture();
		var old = JsonSerializer.Deserialize<FuneralCase>("""{"ZoneId":7,"CharacterId":99,"CorpseId":500}""")!;
		MortuaryService.Save(f.Zone, old);
		DeathReturnService.Tick(f.World);
		CivilRegistry.For(f.World).Put(7, MortuaryService.OfficeKind, "7",
			new MortuaryOffice { ZoneId = 7, Returns = new DeathReturnPolicy(1, 2, 3, 4, 5, 6, [7]) });
		DeathReturnService.Tick(f.World);
		Assert.IsNull(MortuaryService.Find(f.Zone, 500)!.Return);
		Assert.IsFalse(DeathReturnService.IsReturn(f.Worker));
	}

	[TestMethod]
	public void DeathReturns_ParallelOrReplayedArrivals_RespectLimitAndSpacing()
	{
		var policy = new DeathReturnPolicy(1, 2, 3, 4, 5, 6, [7]);
		var now = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);
		var recent = new DeathReturn(101, "date", RiteReceipt()) { NpcId = 777, CreatedUtc = now };
		var old = recent with { NpcId = 778, CreatedUtc = now.AddHours(-3) };
		var a = new FuneralCase { Return = recent };
		var b = new FuneralCase { Return = old };
		var offstage = new FuneralCase { Return = recent with { NpcId = 779, Rites = null } };
		Assert.IsTrue(DeathReturnService.SlotAvailable([b, offstage], policy, now));
		Assert.IsFalse(DeathReturnService.SlotAvailable([a], policy, now.AddSeconds(1799)));
		Assert.IsFalse(DeathReturnService.SlotAvailable([a, b], policy, now.AddHours(2)));
		a.Return = recent with { Spent = true };
		Assert.IsFalse(DeathReturnService.SlotAvailable([a, b], policy, now.AddMinutes(2)));
		Assert.IsTrue(DeathReturnService.SlotAvailable([a, b], policy, now.AddMinutes(30)));
	}

	[TestMethod]
	public void DeathReturns_SavedPublicationAndBoneTallies_ReloadOnTheSameReceipt()
	{
		var f = new BurialFixture();
		var reg = CivilRegistry.For(f.World);
		var saved = new FuneralCase
		{
			ZoneId = 7, CharacterId = 99, CorpseId = 201,
			Return = new DeathReturn(101, FuneralCase.AfterDays(f.Zone, 12), RiteReceipt())
			{
				NpcId = 700, ActivationPending = true, OriginId = 25
			}
		};
		reg.Put(7, MortuaryService.CaseKind, "201", saved);
		var registered = Mock.Of<ICharacter>(x => x.Id == 700 && x.Gameworld == f.World && !x.IsPlayerCharacter);
		Assert.IsTrue(DeathReturnService.IsReturn(registered));
		Mock.Get(registered).SetupGet(x => x.IsPlayerCharacter).Returns(true);
		Assert.IsFalse(DeathReturnService.IsReturn(registered));
		var copy = JsonSerializer.Deserialize<FuneralCase>(JsonSerializer.Serialize(saved))!;
		Assert.AreEqual(saved.Return, copy.Return);
		Assert.IsNull(copy.Ossuary);
		copy.Return = copy.Return! with { ActivationPending = false, Spent = true };
		copy.Status = FuneralStatus.Ossuary;
		copy.LastExhumedGraveId = 32;
		copy.Ossuary = new OssuaryReceipt(32, "G04", 78, 81, 30, "date");
		var after = JsonSerializer.Deserialize<FuneralCase>(JsonSerializer.Serialize(copy))!;
		Assert.AreEqual(copy.Ossuary, after.Ossuary);
		Assert.AreEqual(32L, after.LastExhumedGraveId);
		Assert.AreEqual(copy.Return, after.Return);
		Assert.AreEqual(FuneralStatus.Ossuary, after.Status);
		var plot = new BurialPlot(7, 25, 4, "G04", 32, null, null, true, false, true) { LastRemovalItemId = 201 };
		Assert.AreEqual(plot, JsonSerializer.Deserialize<BurialPlot>(JsonSerializer.Serialize(plot)));
		Assert.AreEqual(1, reg.All<FuneralCase>(MortuaryService.CaseKind).Count);
	}
}
