#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.RPG.Influences;
using System;
using System.Linq;
using System.Text.Json;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceScaleTests
{
	private static readonly DateTime Now = new(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc);
	// Pin the arithmetic inputs here so builder edits to the example templates cannot change these scenarios.
	private static readonly InfluenceDefinition Model = Scenario();

	private static InfluenceDefinition Scenario() => new()
	{
		Motion =
		{
			["down"] = new(InfluenceTarget.Ground, 0.5m, new(Max: 0, IncludeMax: false),
				InfluenceDirection.Decrease, true, InfluenceValue.Earned, Floor: -80, Priority: 1,
				Protection: "travel", MaxReduction: 0.75m),
			["up"] = new(InfluenceTarget.Standing, 0.5m, new(Min: 0, IncludeMin: false),
				InfluenceDirection.Increase, true)
		},
		Conflicts =
		{
			["burn"] = new(new(Max: -60), new(Min: 60), "Burning", 20, 15, 60,
				Damage: 2, Suppression: "escort", RecordOnly: false)
		},
		Groups = { ["violence"] = new(-15, 0) },
		Stages =
		{
			["injury"] = new(-2, "violence", Seconds: 3600),
			["killing"] = new(-5, "violence", Seconds: 14400),
			["bloodguilt"] = new(-15, Flag: "pending", Transitions: new() { ["restitution"] = "amends" }),
			["amends"] = new(-5, Flag: "pending", Seconds: 28800,
				Transitions: new() { ["reconciliation"] = "released" }),
			["vigil"] = new(10, Seconds: 86400),
			["wager"] = new(-1, Seconds: 3600)
		},
		Causes =
		{
			["injury"] = new(InfluenceRoute.Consequence, Stage: "injury", Family: "violence", Rank: 1),
			["killing"] = new(InfluenceRoute.Consequence, Stage: "killing", Family: "violence", Rank: 2),
			["murder"] = new(InfluenceRoute.Consequence, Stage: "bloodguilt", Family: "violence", Rank: 3),
			["wager"] = new(InfluenceRoute.Consequence, Stage: "wager", WindowSeconds: 3600, MaxPerWindow: 3),
			["vigil"] = new(InfluenceRoute.Consequence, Stage: "vigil"),
			["rescue"] = new(InfluenceRoute.Earned, 6, 40),
			["burial"] = new(InfluenceRoute.Earned, 4, 40)
		},
		Roles = { ["witness"] = new(new(Min: 60), "Refused", Exclude: ["pending"]) },
		Protections =
		{
			["blessing"] = new("travel", "blessing", 0.5m, 5400),
			["conduct"] = new("escort", "escort", 1, 120)
		}
	};

	private static void Apply(InfluenceState state, string cause, string incident = "event", InfluenceHistory? prior = null)
	{
		var check = state.Apply(Model, cause, incident, prior, 1, Now, 2, "test");
		Assert.IsTrue(check.Allowed, check.Reason);
	}

	private static void Stay(InfluenceState state, decimal? ground, int seconds) =>
		state.Advance(Model, [new(1, true, ground)], TimeSpan.FromSeconds(seconds), Now.AddSeconds(seconds));

	[TestMethod]
	public void EveryTemplate_RoundTrips_WithoutSharingMutableDefinition()
	{
		Assert.IsTrue(InfluenceTemplates.Names.Any());
		foreach (var key in InfluenceTemplates.Names)
		{
			var definition = InfluenceTemplates.Load(key);
			var json = InfluenceJson.Write(definition);
			var copy = InfluenceJson.Read<InfluenceDefinition>(json);
			copy.Validate();
			Assert.AreEqual(json, InfluenceJson.Write(copy));
			copy.Motion.Clear();
			Assert.AreEqual(json, InfluenceJson.Write(InfluenceTemplates.Load(key)));
		}
	}

	[TestMethod]
	[DataRow(null, -45, 0)]
	[DataRow("killing", -40, -5)]
	[DataRow("murder", -30, -15)]
	public void Church_ClearsTheJourney_LeavesTheDeed(string? cause, int displacement, int final)
	{
		var person = InfluenceState.Start(Model);
		if (cause is not null) Apply(person, cause);
		person.Displace(Model, displacement);
		Assert.AreEqual(-45m, person.Read(Model).Present);
		Stay(person, 100, 36 * 60);
		Assert.AreEqual(-15m, person.Read(Model).Present);
		person = InfluenceJson.Read<InfluenceState>(InfluenceJson.Write(person));
		Stay(person, 100, 18 * 60);
		Assert.AreEqual((decimal)final, person.Read(Model).Present);
	}

	[TestMethod]
	public void EarnedStanding_ReturnsAfterATrip_ButSafeGroundCreatesNone()
	{
		var person = new InfluenceState { Earned = 70 };
		Stay(person, -90, 1200);
		Assert.AreEqual(55m, person.Read(Model).Present);
		Stay(person, 100, 1080);
		Assert.AreEqual(70m, person.Read(Model).Present);
		Stay(person, 100, 604800);
		Assert.AreEqual(70m, person.Read(Model).Present);
		Stay(person, -90, 20000);
		Assert.AreEqual(-150m, person.Exposure);
		Stay(person, 100, 600);
		Assert.AreEqual(-80m, person.Read(Model).Present);
		person.Cleanse(30, InfluenceDirection.Increase);
		Stay(person, 100, 144 * 60);
		Assert.AreEqual(70m, person.Read(Model).Present);
	}

	[TestMethod]
	public void Saturation_PreservesHiddenDisplacementAndOpposingRecords()
	{
		var person = new InfluenceState();
		Apply(person, "murder", "one");
		Apply(person, "murder", "two");
		Stay(person, -90, 7200);
		Assert.AreEqual(-100m, person.Read(Model).Present);
		Assert.AreEqual(-80m, person.Exposure);
		person.Marks.Remove("one");
		Assert.AreEqual(-95m, person.Read(Model).Present);
		Apply(person, "vigil");
		Assert.AreEqual(-85m, person.Read(Model).Present);
		Assert.AreEqual(2, person.Marks.Count);
	}

	[TestMethod]
	public void Classification_ReplacesTheEarlierFinding_EvenAfterItsExpiry()
	{
		var person = new InfluenceState();
		Apply(person, "injury");
		Assert.AreEqual(-2m, person.Read(Model).Present);
		Apply(person, "killing", prior: new InfluenceHistory("injury", "violence", 1));
		Assert.AreEqual(-5m, person.Read(Model).Present);
		Stay(person, null, 14400);
		Assert.AreEqual(0m, person.Read(Model).Present);
		Apply(person, "murder", prior: new InfluenceHistory("killing", "violence", 2));
		Assert.AreEqual(-15m, person.Read(Model).Present);
		Assert.IsFalse(person.Apply(Model, "injury", "event", new InfluenceHistory("murder", "violence", 3),
			1, Now, 2, "duplicate").Allowed);
		Assert.AreEqual(1, person.Marks.Count);
	}

	[TestMethod]
	public void Restitution_AndCleansing_CommuteAndCannotBeReplayed()
	{
		foreach (var washFirst in new[] { true, false })
		{
			var person = new InfluenceState();
			Apply(person, "murder");
			person.Displace(Model, -30);
			if (washFirst) Stay(person, 100, 2160);
			Assert.IsTrue(person.Resolve(Model, "event", "bloodguilt", "restitution", 1, Now, 5, "service").Allowed);
			Assert.AreEqual(washFirst ? -5m : -35m, person.Read(Model).Present);
			Assert.IsFalse(person.Resolve(Model, "event", "bloodguilt", "restitution", 1, Now, 5, "service").Allowed);
			Assert.IsTrue(person.Resolve(Model, "event", "amends", "reconciliation", 1, Now, 5, "rite").Allowed);
			if (!washFirst) Stay(person, 100, 2160);
			Assert.AreEqual(0m, person.Read(Model).Present);
			Assert.AreEqual(0, person.Marks.Count);
		}
	}

	[TestMethod]
	public void Role_CanBeRefusedDespiteTheNumber_AndRecoverWithoutClergy()
	{
		var person = new InfluenceState { Earned = 80 };
		Apply(person, "murder");
		Assert.AreEqual(65m, person.Read(Model).Present);
		Assert.IsFalse(person.Check(Model, "witness").Allowed);
		Stay(person, 100, 604800);
		Assert.IsFalse(person.Check(Model, "witness").Allowed);
		Assert.IsTrue(person.Resolve(Model, "event", "bloodguilt", "restitution", 1, Now, 2, "work").Allowed);
		Stay(person, null, 28799);
		Assert.IsFalse(person.Check(Model, "witness").Allowed);
		Stay(person, null, 1);
		Assert.IsTrue(person.Check(Model, "witness").Allowed);
	}

	[TestMethod]
	public void FourFindings_RequireAmends_EvenAfterTreatment()
	{
		var person = new InfluenceState();
		for (var i = 1; i <= 4; i++) Apply(person, "murder", i.ToString());
		Stay(person, 100, 600);
		Assert.AreEqual(-60m, person.Read(Model).Standing);
		person.Displace(Model, -30);
		Assert.IsTrue(person.Resolve(Model, "1", "bloodguilt", "restitution", 1, Now, 2, "work").Allowed);
		Assert.AreEqual(-80m, person.Read(Model).Present);
		Assert.AreEqual(20m, person.Cleanse(20, InfluenceDirection.Increase));
		Assert.AreEqual(-60m, person.Read(Model).Present);
		Assert.AreEqual(10m, person.Cleanse(10, InfluenceDirection.Increase));
		Assert.AreEqual(-50m, person.Read(Model).Present);
		Assert.AreEqual(0m, person.Cleanse(10, InfluenceDirection.Increase));
	}

	[TestMethod]
	public void Caps_ApplyToEachGroupOnce_AndOnlyToTheEarnedChange()
	{
		var person = new InfluenceState { Earned = 39 };
		for (var i = 1; i <= 5; i++) Apply(person, "killing", i.ToString());
		Assert.AreEqual(-15m, person.Read(Model).Marks);
		person.Displace(Model, -80);
		Apply(person, "rescue");
		Assert.AreEqual(40m, person.Earned);
		person.Earned = 65;
		Apply(person, "burial", "another");
		Assert.AreEqual(65m, person.Earned);
		for (var i = 1; i <= 3; i++) Apply(person, "wager", "bet" + i);
		Assert.IsFalse(person.Apply(Model, "wager", "bet4", null, 1, Now, null, "").Allowed);
		Stay(person, null, 3600);
		Apply(person, "wager", "bet5");
	}

	[TestMethod]
	public void EquipmentAndTimedBlessing_StackByFamily_AndSplitExactlyOnExpiry()
	{
		var model = Scenario();
		model.Protections.Add("relic", new("travel", "relic", 0.25m, WornPrototypeId: 12));
		model.Protections.Add("copy", new("travel", "relic", 0.1m, WornPrototypeId: 13));
		var person = new InfluenceState();
		person.ProtectionUntil["blessing"] = TimeSpan.FromMinutes(90).Ticks;
		InfluencePresence[] bodies = [new(1, true, -90, ["relic", "copy"])];
		Assert.AreEqual(0.625m, person.Pull(model, bodies, Now).Reduction);
		var whole = person.Copy();
		whole.Advance(model, bodies, TimeSpan.FromSeconds(9100), Now.AddSeconds(9100));
		person.Advance(model, bodies, TimeSpan.FromMinutes(90), Now.AddMinutes(90));
		Assert.AreEqual(-25.3125m, person.Exposure);
		person.Advance(model, bodies, TimeSpan.FromSeconds(3700), Now.AddSeconds(9100));
		Assert.AreEqual(-60m, person.Exposure);
		Assert.AreEqual(whole.ExposureUnits, person.ExposureUnits);
	}

	[TestMethod]
	public void MultiBody_PrioritisesOneSource_CountsAgeOnce_AndHarmStaysLocal()
	{
		var person = new InfluenceState();
		Apply(person, "injury");
		InfluencePresence[] party = [new(1, true, 100), new(2, false, -90), new(3, false, -30)];
		person.Advance(Model, party, TimeSpan.FromMinutes(30), Now.AddMinutes(30));
		Assert.AreEqual(-24.5m, person.Read(Model).Present);
		person.Advance(Model, party, TimeSpan.FromMinutes(50), Now.AddMinutes(80));
		Assert.AreEqual(-60m, person.Read(Model).Present);
		person.Advance(Model, party, TimeSpan.FromSeconds(20), Now.AddMinutes(80).AddSeconds(20));
		Assert.IsTrue(person.Danger[1].Due);
		Assert.AreEqual(1, person.Danger.Count);
		Assert.AreEqual(-60m, person.Exposure);
	}

	[TestMethod]
	[DataRow(30, -30)]
	[DataRow(-30, 30)]
	public void OpposingRooms_TieFollowsPrimaryAndStaysAtItsTarget_RegardlessOfOrderOrTickSize(int home, int away)
	{
		var model = new InfluenceDefinition { Motion = { ["pull"] = new(InfluenceTarget.Ground, 12, new()) } };
		InfluencePresence[] bodies = [new(2, true, home), new(1, false, away)];
		var whole = new InfluenceState();
		whole.Advance(model, bodies, TimeSpan.FromHours(5), Now.AddHours(5));
		Assert.AreEqual((decimal)home, whole.Exposure);
		Assert.IsNull(whole.NextWake(model, bodies, Now.AddHours(5)));

		var split = new InfluenceState();
		Array.Reverse(bodies);
		for (var minute = 1; minute <= 300; minute++)
			split.Advance(model, bodies, TimeSpan.FromMinutes(1), Now.AddMinutes(minute));
		Assert.AreEqual(whole.ExposureUnits, split.ExposureUnits);
		split.Advance(model, [bodies[0]], TimeSpan.FromHours(1), Now.AddHours(6));
		Assert.AreEqual(home - Math.Sign(home) * 12m, split.Exposure);
	}

	[TestMethod]
	public void OneWaySources_RespectOpposingLimitsButAllowFurtherTravelInTheSameDirection()
	{
		var model = new InfluenceDefinition
		{
			Motion =
			{
				["down"] = new(InfluenceTarget.Ground, 30, new(Max: 0), InfluenceDirection.Decrease),
				["up"] = new(InfluenceTarget.Ground, 12, new(Min: 0, IncludeMin: false), InfluenceDirection.Increase)
			}
		};
		model.Validate();
		var person = new InfluenceState();
		person.Displace(model, -60);
		InfluencePresence[] opposing = [new(1, true, 30), new(2, false, -30)];
		person.Advance(model, opposing, TimeSpan.FromHours(6), Now.AddHours(6));
		Assert.AreEqual(-30m, person.Exposure);
		Assert.IsNull(person.NextWake(model, opposing, Now.AddHours(6)));
		InfluencePresence[] same = [new(1, true, -30), new(2, false, -65)];
		person.Advance(model, same, TimeSpan.FromHours(2), Now.AddHours(8));
		Assert.AreEqual(-65m, person.Exposure);
	}

	[TestMethod]
	public void Grace_SurvivesSaveAndShortExits_SuppressionPauses_SafeMinuteResets()
	{
		var person = new InfluenceState { Earned = -60 };
		Stay(person, 100, 12);
		person = InfluenceJson.Read<InfluenceState>(InfluenceJson.Write(person));
		Stay(person, 15, 59);
		Stay(person, 100, 7);
		Assert.AreEqual(TimeSpan.TicksPerSecond, person.Danger[1].Remaining);
		person.ProtectionUntil["conduct"] = person.Age + TimeSpan.FromMinutes(2).Ticks;
		Stay(person, 100, 120);
		Assert.IsFalse(person.Danger[1].Due);
		Stay(person, 100, 1);
		Assert.IsTrue(person.Danger[1].Due);
		Assert.AreEqual(TimeSpan.FromSeconds(15).Ticks, person.Danger[1].Remaining);
		Stay(person, 15, 60);
		Assert.IsEmpty(person.Danger);
		Stay(person, 60, 19);
		Assert.IsFalse(person.Danger[1].Due);
	}

	[TestMethod]
	public void DivisionOfElapsedTime_NeverRemovesOrInventsExposure()
	{
		var subject = new InfluenceState();
		var other = subject.Copy();
		Stay(subject, -65, 3600);
		for (var second = 1; second <= 3600; second++) Stay(other, -65, 1);
		Assert.AreEqual(-32.5m, other.Exposure);
		Assert.AreEqual(subject.ExposureUnits, other.ExposureUnits);
	}

	[TestMethod]
	public void ReflectedModel_WithNonzeroNeutral_MirrorsMotionCostsAndSafety()
	{
		var original = InfluenceTemplates.Load("sanctity");
		var reflected = InfluenceTemplates.Load("reflected");
		foreach (var earned in new[] { -100, -30, 0, 70, 100 })
		foreach (var site in new[] { -100, -90, -65, -30, 0, 15, 100 })
		foreach (var minutes in new[] { 1, 20, 80, 180, 480 })
		{
			var person = new InfluenceState { Earned = earned };
			var twin = new InfluenceState { Earned = 100 - earned };
			Assert.IsTrue(person.Apply(original, "murder", "event", null, 1, Now, 1, "test").Allowed);
			Assert.IsTrue(twin.Apply(reflected, "murder", "event", null, 1, Now, 1, "test").Allowed);
			var elapsed = TimeSpan.FromMinutes(minutes);
			person.Advance(original, [new(1, true, site)], elapsed, Now + elapsed);
			twin.Advance(reflected, [new(1, true, 100 - site)], elapsed, Now + elapsed);
			Assert.AreEqual(100 - person.Read(original).Present, twin.Read(reflected).Present);
			Assert.AreEqual(-person.ExposureUnits, twin.ExposureUnits);
			Assert.AreEqual(person.Danger.Count, twin.Danger.Count);
			Assert.AreEqual(person.Check(original, "witness").Allowed, twin.Check(reflected, "witness").Allowed);
		}
	}

	[TestMethod]
	public void Roomless_ClockOnly_AndSymmetricExamplesUseTheSameOperations()
	{
		var guild = InfluenceTemplates.Load("reputation");
		var member = InfluenceState.Start(guild);
		Assert.IsTrue(member.Apply(guild, "commission", "a", null, 1, Now, null, "").Allowed);
		var earned = member.Read(guild).Present;
		Assert.IsTrue(member.Apply(guild, "dispute", "b", null, 1, Now, null, "").Allowed);
		var disputed = member.Read(guild).Present;
		Assert.IsTrue(disputed < earned);
		Assert.IsFalse(member.Advance(guild, [new(1, true, 100)], TimeSpan.FromDays(5), Now));
		Assert.AreEqual(disputed, member.Read(guild).Present);
		Assert.IsNull(member.NextWake(guild, [new(1, true, 100)], Now));
		Assert.IsTrue(member.Resolve(guild, "b", "complaint", "arbitration", 1, Now, null, "settled").Allowed);
		Assert.AreEqual(earned, member.Read(guild).Present);

		foreach (var sign in new[] { -1, 1 })
		{
			var personal = InfluenceTemplates.Load("temperament");
			var person = InfluenceState.Start(personal);
			person.Displace(personal, sign * 30);
			var initial = person.Read(personal).Present;
			person.Advance(personal, [new(1, true, null)], TimeSpan.FromHours(2), Now);
			Assert.IsTrue(sign * (initial - person.Read(personal).Present) > 0);
			Assert.IsTrue(sign * person.Exposure > 0);
			var resonance = InfluenceTemplates.Load("resonance");
			var subject = new InfluenceState { Earned = sign * 60 };
			subject.Advance(resonance, [new(1, true, sign * 30)], TimeSpan.FromHours(1), Now);
			Assert.IsTrue(sign * subject.Read(resonance).Present is > 30 and < 60);
		}
	}


	[TestMethod]
	public void BuilderEditor_ParsesLocalisedFieldsAndNestedIntervalsWithoutMutatingTheLiveRule()
	{
		var culture = System.Globalization.CultureInfo.GetCultureInfo("it-IT");
		InfluenceDefinition Edit(InfluenceDefinition source, string section, string key,
			params (string Field, string Value)[] fields) => InfluenceEditor.Edit(source, section, key, fields, culture);
		var original = InfluenceTemplates.Load("sanctity");
		var before = InfluenceJson.Write(original);
		var changed = Edit(original, "MOTION", "expedition", ("rate", "0,75"), ("Source.Max", "-5"));
		Assert.AreEqual(0.75m, changed.Motion["expedition"].Rate);
		Assert.AreEqual(-5m, changed.Motion["expedition"].Source!.Max);
		changed = Edit(changed, "NpcTemplates", "12", ("profile", "infernal"));
		Assert.AreEqual("infernal", changed.NpcTemplates[12].Profile);
		changed = Edit(changed, "causes", "kindness", ("route", "earned"), ("amount", "1,5"), ("limit", "60"));
		Assert.AreEqual(1.5m, changed.Causes["kindness"].Amount);
		changed = Edit(changed, "causes", "kindness", ("limit", "none"));
		Assert.IsNull(changed.Causes["kindness"].Limit);
		changed = Edit(changed, "stages", "bloodguilt", ("Transitions.service", "amends"));
		Assert.AreEqual("amends", changed.Stages["bloodguilt"].Transitions!["service"]);
		changed = Edit(changed, "service", "public", ("projectid", "19"), ("stage", "bloodguilt"),
			("transition", "service"), ("minimumhours", "1,5"));
		Assert.AreEqual(1.5, changed.Service["public"].MinimumHours);
		Assert.ThrowsExactly<ArgumentException>(() => Edit(changed, "stages", "bloodguilt", ("Transitions.service", "none")));
		Assert.ThrowsExactly<ArgumentException>(() => Edit(changed, "conflicts", "rejection", ("maxparts", "0")));
		Assert.ThrowsExactly<ArgumentException>(() => Edit(changed, "npctemplates", "13", ("profile", "invalid")));
		Assert.ThrowsExactly<ArgumentException>(() => Edit(changed, "scale", "", ("Npcs", "no")));
		Assert.ThrowsExactly<ArgumentException>(() => Edit(changed, "motion", "expedition", ("Source.Max.Typo", "1")));
		Assert.AreEqual(before, InfluenceJson.Write(original));
	}

	[TestMethod]
	public void Validation_RefusesAmbiguityMissingExitsAndTypos()
	{
		var model = InfluenceTemplates.Load("sanctity");
		model.Motion.Add("duplicate", model.Motion["expedition"]);
		Assert.ThrowsExactly<ArgumentException>(() => model.Validate());
		model.Motion.Remove("duplicate");
		model.Stages["bloodguilt"] = model.Stages["bloodguilt"] with { Transitions = null };
		Assert.ThrowsExactly<ArgumentException>(() => model.Validate());
		Assert.ThrowsExactly<JsonException>(() => InfluenceJson.Read<InfluenceDefinition>("{\"Neutrl\":4}"));
	}
}
