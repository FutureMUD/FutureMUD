#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Communication.Language;
using MudSharp.Communication.Language;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.Economy.Markets;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Functions.Economy;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Merits;
using MudSharp.RPG.Merits.Interfaces;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using MudSharp.Work.Projects;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Products;
using MudSharp.Work.Projects.Impacts;
using System.Globalization;
using Calendar = MudSharp.TimeAndDate.Date.Calendar;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MarketKnowledgeTests
{
	private readonly Mock<IFuturemud> _world = new();
	private readonly Mock<ICharacter> _reader = new();
	private readonly Mock<IMarket> _market = new();
	private readonly Mock<ITraitDefinition> _trait = new();
	private readonly Mock<ICheck> _merchant = new();
	private readonly Mock<ICheck> _outlook = new();
	private readonly Mock<IEconomicZone> _economy = new();
	private readonly List<IEffect> _effects = [];
	private readonly List<IMerit> _merits = [];
	private readonly IZone _zone = Mock.Of<IZone>(x => x.Id == 102);
	private readonly Mock<IClock> _clock = new();
	private Calendar _calendar = null!;
	private MudDateTime _now = null!;
	private ICharacter Reader => _reader.Object;
	private IMarket Hillford => _market.Object;
	private MarketKnowledgeEffect Memory => _effects.OfType<MarketKnowledgeEffect>().Single();
	private MarketSurvey Survey => Memory.Get(Hillford.Id)!.Survey;
	private bool _trained = true;
	private bool _abject;
	private int _merchantRolls;
	private int _outlookRolls;
	private string _rules = "<MarketKnowledge version='1'><Market id='1' enabled='true'/><Market id='2' enabled='true'/></MarketKnowledge>";

	[TestInitialize]
	public void Setup()
	{
		_world.Setup(x => x.GetStaticBool("MarketKnowledgeEnabled")).Returns(true);
		_world.Setup(x => x.GetStaticLong("AppraiseCommandSkill")).Returns(17);
		_world.Setup(x => x.GetStaticLong("MarketScoutingProjectId")).Returns(61);
		_world.Setup(x => x.GetStaticConfiguration("MarketKnowledgeRules")).Returns(() => _rules);
		_world.Setup(x => x.GetStaticConfiguration("MarketKnowledgeDecayStagesPerDay")).Returns("1");
		_world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		_world.SetupGet(x => x.SaveManager).Returns(Mock.Of<MudSharp.Framework.Save.ISaveManager>());
		_trait.SetupGet(x => x.Id).Returns(17);
		_trait.SetupGet(x => x.Name).Returns("Appraisal");
		_world.SetupGet(x => x.Traits).Returns(new All<ITraitDefinition> { _trait.Object });
		_reader.SetupGet(x => x.Id).Returns(7);
		_reader.SetupGet(x => x.Gameworld).Returns(_world.Object);
		_reader.SetupGet(x => x.Merits).Returns(() => _merits);
		_reader.SetupGet(x => x.Account).Returns(Mock.Of<IAccount>(x =>
			x.Culture == CultureInfo.InvariantCulture && x.LineFormatLength == 100));
		_reader.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		_reader.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(_effects.Add);
		_reader.Setup(x => x.EffectsOfType<MarketKnowledgeEffect>(null)).Returns(() => _effects.OfType<MarketKnowledgeEffect>());
		_reader.Setup(x => x.HasTrait(_trait.Object)).Returns(() => _trained);
		_reader.Setup(x => x.TraitValue(_trait.Object, TraitBonusContext.None)).Returns(35.0);
		_reader.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>(x => x.Id == 71 && x.Zone == _zone));
		_clock.SetupGet(x => x.Id).Returns(5);
		_clock.SetupGet(x => x.SecondsPerMinute).Returns(60);
		_clock.SetupGet(x => x.MinutesPerHour).Returns(60);
		_clock.SetupGet(x => x.HoursPerDay).Returns(24);
		_clock.SetupGet(x => x.PrimaryTimezone).Returns(new MudTimeZone(3, 0, 0, "Test", "UTC", _clock.Object));
		_world.SetupGet(x => x.Clocks).Returns(new All<IClock> { _clock.Object });
		_calendar = new Calendar(1, _world.Object);
		_calendar.SetNoSave(true);
		_calendar.SetupTestData();
		_calendar.FeedClock = _clock.Object;
		_now = At(4);
		var calendar = new Mock<ICalendar>();
		calendar.SetupGet(x => x.Id).Returns(_calendar.Id);
		calendar.SetupGet(x => x.CurrentDateTime).Returns(() => _now);
		_economy.SetupGet(x => x.Id).Returns(27);
		_economy.SetupGet(x => x.FinancialPeriodReferenceCalendar).Returns(calendar.Object);
		_economy.SetupGet(x => x.FinancialPeriodReferenceClock).Returns(_clock.Object);
		_economy.SetupGet(x => x.ZoneForTimePurposes).Returns(_zone);
		_market.SetupGet(x => x.Id).Returns(1);
		_market.SetupGet(x => x.Name).Returns("Hillford");
		_market.SetupGet(x => x.Gameworld).Returns(_world.Object);
		_market.SetupGet(x => x.EconomicZone).Returns(_economy.Object);
		_market.SetupGet(x => x.MarketScoutingTicksPerProgress).Returns(2);
		var harbour = Mock.Of<IMarket>(x => x.Id == 2 && x.Name == "Harbour" && x.Gameworld == _world.Object &&
		                                   x.EconomicZone == _economy.Object);
		_world.SetupGet(x => x.Markets).Returns(new All<IMarket> { Hillford, harbour });
		_reader.SetupGet(x => x.GetObject).Returns(Reader);
		_market.SetupGet(x => x.GetObject).Returns(Hillford);

		foreach (var (check, type) in new[] { (_merchant, CheckType.MarketAppraisalCheck), (_outlook, CheckType.MarketOutlookCheck) })
		{
			_world.Setup(x => x.GetCheck(type)).Returns(check.Object);
			check.SetupGet(x => x.Type).Returns(type);
			check.SetupGet(x => x.StandardRollProfile).Returns("100,75,50,33,15,0,-10,-20,-33,-50,-100");
			check.SetupGet(x => x.TargetNumberExpression).Returns(Mock.Of<ITraitExpression>(x =>
				x.OriginalFormulaText == MarketCheckDefaults.Formula(type)));
			check.SetupGet(x => x.FailIfTraitMissing).Returns(type == CheckType.MarketAppraisalCheck
				? FailIfTraitMissingType.FailIfAnyMissing : FailIfTraitMissingType.DoNotFail);
			check.Setup(x => x.CheckAgainstAllDifficulties(Reader, It.IsAny<Difficulty>(), It.IsAny<ITraitDefinition>(),
					null, 0, TraitUseType.Practical, It.IsAny<(string, object)[]>()))
				.Returns(() =>
				{
					if (type == CheckType.MarketAppraisalCheck) _merchantRolls++;
					else _outlookRolls++;
					return Enum.GetValues<Difficulty>().ToDictionary(d => d, d =>
						CheckOutcome.SimpleOutcome(type, d <= Difficulty.VeryEasy ? Outcome.Pass : Outcome.Fail, _abject));
				});
		}
	}

	private MudDateTime At(int day, int hour = 0) => new(_calendar.GetDate($"{day}/jan/2026"),
		MudTime.CreatePrimaryTime(0, 0, hour, _clock.Object.PrimaryTimezone, _clock.Object), _clock.Object.PrimaryTimezone);

	private MarketClock Current()
	{
		Assert.IsTrue(MarketClock.TryGet(Hillford, Reader, out var clock));
		return clock;
	}

	private void Grant(Difficulty grade, MudDateTime? date = null)
	{
		Assert.IsTrue(MarketKnowledge.TrySet(Reader, Hillford, date, grade, out _, out var error), error);
	}

	private void Reload()
	{
		var data = Memory.SaveToXml([]);
		MarketKnowledgeEffect.InitialiseEffectType();
		_effects.Clear();
		_effects.Add(Effect.LoadEffect(XElement.Parse(data.ToString()), Reader));
	}

	[TestMethod]
	public void MarketReport_SavedSurveyRevalidatesSkillsClockAndAccessWithoutAnExtraRoll()
	{
		var language = Mock.Of<ILanguage>(x => x.Id == 31);
		var script = Mock.Of<IScript>(x => x.Id == 32);
		_world.SetupGet(x => x.Languages).Returns(new All<ILanguage> { language });
		_world.SetupGet(x => x.Scripts).Returns(new All<IScript> { script });
		_reader.SetupGet(x => x.Languages).Returns([language]);
		_reader.SetupGet(x => x.Scripts).Returns([script]);
		_reader.SetupGet(x => x.IsLiterate).Returns(true);
		_trained = true;
		Grant(Difficulty.Easy);
		var frozen = Survey;
		var report = new XElement("Report", new XAttribute("language", 31), new XAttribute("script", 32),
			new XAttribute("style", 0), frozen.ToXml(), new XElement("Text", "Hillford market report"));
		var bindings = new Dictionary<string, CraftArgumentValue>
		{
			["market"] = new("market", "marketreport", "1", new XElement("Data", report))
		};
		Assert.IsTrue(MarketReportProduct.ValidateSurvey(Reader, bindings, out var error), error);
		_trained = false;
		Assert.IsFalse(MarketReportProduct.ValidateSurvey(Reader, bindings, out _));
		_trained = true;
		_reader.SetupGet(x => x.Scripts).Returns([]);
		Assert.IsFalse(MarketReportProduct.ValidateSurvey(Reader, bindings, out _));
		_reader.SetupGet(x => x.Scripts).Returns([script]);
		var rules = _rules;
		_rules = "<MarketKnowledge version='1'/>";
		Assert.IsFalse(MarketReportProduct.ValidateSurvey(Reader, bindings, out _));
		_rules = rules;
		_now = At(11);
		Grant(Difficulty.Automatic);
		Assert.IsFalse(MarketReportProduct.ValidateSurvey(Reader, bindings, out _), "A fresh survey cannot revive a stale workpiece.");
		Assert.AreEqual(0, _merchantRolls);
	}

	[TestMethod]
	public void Resolve_StableIdsNeverRebindToNumericPrefixesOrEmptyQueries()
	{
		var named = Mock.Of<IMarket>(x => x.Id == 44 && x.Name == "42 Bridges");
		Assert.IsFalse(MarketKnowledge.TryResolve([named], "42", out _, out _));
		Assert.IsFalse(MarketKnowledge.TryResolve([named], "", out _, out _));
		Assert.IsTrue(MarketKnowledge.TryResolve([named], "42 B", out var market, out _));
		Assert.AreSame(named, market);
	}

	[TestMethod]
	public void MarketModel_LoadEditAndInvalidInput_PreservesPositiveTicks()
	{
		var row = new MudSharp.Models.Market { Id = 5, Name = "Simple", EconomicZoneId = 27, MarketPriceFormula = "1" };
		Assert.AreEqual(1, row.MarketScoutingTicksPerProgress);
		row.MarketScoutingTicksPerProgress = 3;
		_world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { _economy.Object });
		var market = new Market(_world.Object, row);
		Assert.AreEqual(3, market.MarketScoutingTicksPerProgress);
		foreach (var value in new[] { "0", "-1", "1.5", "2 extra" })
		{
			Assert.IsFalse(market.BuildingCommand(Reader, new StringStack($"scoutingticks {value}")));
			Assert.AreEqual(3, market.MarketScoutingTicksPerProgress);
		}

		Assert.IsTrue(market.BuildingCommand(Reader, new StringStack("scoutingticks 2")));
		Assert.AreEqual(2, market.MarketScoutingTicksPerProgress);
	}

	[TestMethod]
	public void Age_UsesWorldDaysFloorsOnlyOnceAndStopsAtImpossible()
	{
		var clock = new MarketClock(1, 2, 3, 2000, 1000, 100, 0.5m, 2m);
		var survey = clock.Stamp(Difficulty.Automatic);
		for (var n = 1; n <= 11; n++)
		{
			Assert.AreEqual((Difficulty)Math.Min(10, n - 1), (clock with { Now = 2000 + n * 1000 - 1 }).Base(survey));
			Assert.AreEqual((Difficulty)Math.Min(10, n), (clock with { Now = 2000 + n * 1000 }).Base(survey));
		}

		Assert.AreEqual(Difficulty.Automatic, (clock with { Now = long.MaxValue, Decay = 0 }).Base(survey));
		Assert.AreEqual(Difficulty.Impossible, clock.Base(null));
		Assert.AreEqual(Difficulty.Impossible, clock.Base(survey with { CalendarId = 4 }));
		Assert.AreEqual(Difficulty.Impossible, clock.Base(survey with { Ticks = 2001 }));
		Assert.IsTrue(clock.Improves(survey with { Ticks = -1250 }, survey with { Ticks = -1750 }));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(5)]
	public void ScoutingSteps_TenGroupsToAutomatic_MaintainsWithoutBanking(int count)
	{
		var assignment = new ScoutingAssignment(1, 1, 7);
		for (var step = 1; step <= 11; step++)
		{
			for (var tick = 1; tick < count; tick++)
			{
				Assert.IsNull(assignment.Advance(count, Difficulty.Impossible));
			}

			// A fast clock can age the published grade between groups of uninterrupted work.
			Assert.AreEqual((Difficulty)Math.Max(0, 10 - step), assignment.Advance(count, Difficulty.Impossible));
		}

		assignment.Pause();
		Assert.AreEqual(Difficulty.Hard, assignment.Advance(1, Difficulty.VeryHard));
		Assert.IsNull(assignment.Advance(4, Difficulty.Hard));
		Assert.IsNull(assignment.Advance(4, Difficulty.Hard));
		Assert.AreEqual(Difficulty.Trivial, assignment.Advance(2, Difficulty.ExtremelyEasy));
	}

	[TestMethod]
	public void ScoutingTick_OfflineWorkerResumesPartialWorkInAssignedZoneOnly()
	{
		var project = Mock.Of<IPersonalProject>(x => x.Id == 81 && x.CharacterOwner == Reader &&
			x.ProjectDefinition == Mock.Of<IProject>(p => p.Id == 61));
		var labour = new Mock<IProjectLabourRequirement>();
		labour.Setup(x => x.CharacterIsQualified(Reader)).Returns(true);
		var impact = new MarketScoutingImpact(new MudSharp.Models.ProjectLabourImpact
		{
			Type = "MarketScouting", Name = "Scout", Definition = "<Impact />"
		}, _world.Object);
		labour.SetupGet(x => x.LabourImpacts).Returns([impact]);
		_reader.SetupGet(x => x.CurrentProject).Returns((project, labour.Object));
		void Tick() => impact.DoAction(Reader, project, labour.Object);
		Tick();
		Assert.IsEmpty(_effects);
		var effect = new MarketKnowledgeEffect(Reader);
		_effects.Add(effect);
		effect.Assign(new ScoutingAssignment(1, project.Id, Reader.Id));
		Tick();
		Assert.IsNull(Memory.Get(1));
		Assert.AreEqual(1, Memory.Scouting!.Ticks);
		Reload();
		_reader.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>(x => x.Zone == Mock.Of<IZone>(z => z.Id == 410)));
		Tick();
		_reader.SetupGet(x => x.Location).Returns((IRoom)null!);
		Tick();
		Assert.IsNull(Memory.Get(1));
		Assert.AreEqual(1, Memory.Scouting!.Ticks);
		_reader.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>(x => x.Zone == _zone));
		Tick();
		Assert.AreEqual(Difficulty.Insane, Survey.Stage);
		Assert.IsNull(Memory.Get(2));
		_now = At(6);
		_trained = false;
		Tick();
		Assert.AreEqual(0, Memory.Scouting.Ticks);
		_trained = true;
		Tick();
		Assert.AreEqual(1, Memory.Scouting.Ticks);
		Grant(Difficulty.Easy);
		Assert.AreEqual(0, Memory.Scouting.Ticks);
		Tick();
		MarketKnowledge.LeaveScouting(Reader, project);
		Assert.IsNull(Memory.Scouting);
		Tick();
		Assert.AreEqual(Difficulty.Easy, Survey.Stage);
		Assert.AreEqual(0, _merchantRolls);
	}

	[TestMethod]
	public void ReadReport_RequiresTheSpecificWritingAndIntactSurveyOnTheLoadedReport()
	{
		var writing = Mock.Of<IWriting>(x => x.Id == 501);
		_world.SetupGet(x => x.Writings).Returns(new All<IWriting> { writing });
		var item = Mock.Of<IGameItem>(x => x.Gameworld == _world.Object);
		var prototype = (MarketReportGameItemComponentProto)new GameItemComponentManager().GetProto(
			new MudSharp.Models.GameItemComponentProto
			{
				Id = 7001, Name = "Market report", Type = "MarketReport", Definition = "<Definition />",
				EditableItem = new MudSharp.Models.EditableItem { BuilderDate = DateTime.UtcNow }
			}, _world.Object)!;
		var stamp = Current().Stamp(Difficulty.Automatic);
		MarketReportGameItemComponent Load(XElement survey, long writingId = 501) => new(
			new MudSharp.Models.GameItemComponent
			{
				Id = 18, Definition = new XElement("Definition", survey, new XElement("Writing", writingId)).ToString()
			}, prototype, item);

		var report = Load(stamp.ToXml());
		Assert.AreSame(writing, report.Writings.Single());
		Assert.IsFalse(report.ReadReport(Reader, Mock.Of<IWriting>(x => x.Id == 501)));
		var bad = stamp.ToXml();
		bad.SetAttributeValue("stage", -1);
		var damaged = Load(bad);
		Assert.AreSame(writing, damaged.Writings.Single());
		Assert.IsFalse(damaged.ReadReport(Reader, writing));
		Assert.IsFalse(Load(stamp.ToXml(), 999).ReadReport(Reader, writing));
		Assert.IsEmpty(_effects);
		Assert.IsTrue(report.ReadReport(Reader, writing));
		Assert.AreEqual(stamp, Survey);
		Assert.IsFalse(report.ReadReport(Reader, writing));
	}

	[TestMethod]
	public void ReadReport_UntrainedReaderCanOnlyAssessOutlook_EvenAtAutomatic()
	{
		_trained = false;
		var survey = Current().Stamp(Difficulty.Automatic);
		Assert.IsTrue(MarketKnowledge.ReadReport(Reader, survey));
		Assert.IsTrue(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Offer, out _));
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Route, out _));
		Assert.IsFalse(MarketKnowledge.TrySurveyForReport(Reader, "Hillford", false, out _, out _));
		Assert.IsFalse(MarketKnowledge.CanFinishReport(Reader, survey, out _));
		Assert.AreEqual(1, _outlookRolls);
		Assert.AreEqual(0, _merchantRolls);
		Assert.IsFalse(MarketKnowledge.ReadReport(Reader, survey));
		_now = At(14);
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		Assert.AreEqual(1, _outlookRolls);
	}

	[TestMethod]
	public void Assess_SuppressedSkillCannotRerollAsUntrainedAndTemplateChangesInvalidateOldResults()
	{
		Grant(Difficulty.Normal);
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		_reader.Setup(x => x.TraitValue(_trait.Object, TraitBonusContext.None)).Returns(0);
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		Assert.AreEqual(0, _outlookRolls);
		_reader.Setup(x => x.TraitValue(_trait.Object, TraitBonusContext.None)).Returns(35);
		_merchant.SetupGet(x => x.StandardRollProfile).Returns((string)null!);
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		Assert.AreEqual(1, _merchantRolls);
		_merchant.SetupGet(x => x.StandardRollProfile).Returns("100,75,50,33,15,0,-10,-20,-33,-50,-99");
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		Assert.AreEqual(2, _merchantRolls);
	}

	[TestMethod]
	public void Assess_AbjectEvenWithPassingRollCannotRevealAnyTierOrFallBack()
	{
		Grant(Difficulty.Automatic);
		_abject = true;
		foreach (var question in Enum.GetValues<MarketQuestion>())
		{
			Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, question, out _));
		}

		Assert.AreEqual(1, _merchantRolls);
		Assert.AreEqual(0, _outlookRolls);
		_now = At(4, 1);
		_abject = false;
		_merchant.Setup(x => x.WouldBeAbjectFailure(Reader, _trait.Object)).Returns(true);
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		Assert.AreEqual(1, _merchantRolls);
		_world.Setup(x => x.GetCheck(CheckType.MarketAppraisalCheck)).Returns(Mock.Of<ICheck>());
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Offer, out _));
	}

	[TestMethod]
	public void Assess_FailureSurvivesReloadAndRegradesWithoutRerollingOnGrantOrReport()
	{
		Grant(Difficulty.Automatic, At(1));
		Assert.AreEqual(Difficulty.VeryEasy, Current().Base(Survey));
		Assert.IsTrue(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Offer, out _));
		Reload();
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Offer, out _));
		Grant(Difficulty.ExtremelyEasy);
		Assert.IsTrue(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Offer, out _));
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Route, out _));
		Assert.IsTrue(MarketKnowledge.ReadReport(Reader, Current().Stamp(Difficulty.Automatic)));
		Assert.IsTrue(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Route, out _));
		Assert.AreEqual(1, _merchantRolls);
		_now = At(4, 1);
		Assert.IsFalse(Memory.SaveToXml([]).Descendants("Merchant").Any());
		Reload();
		Assert.IsNull(Memory.Get(Hillford.Id)!.Merchant);
		Assert.IsTrue(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Route, out _));
		Assert.AreEqual(2, _merchantRolls);
	}

	[TestMethod]
	public void Report_OriginalTimeAndStageArePreservedWhenCopiedAndReaderAppliesOwnRate()
	{
		Grant(Difficulty.Automatic, At(1));
		var original = Survey;
		Assert.IsTrue(MarketKnowledge.TrySurveyForReport(Reader, "Hillford", true, out var preview, out _));
		Assert.AreEqual(original, preview);
		Assert.AreEqual(0, _merchantRolls);
		Assert.IsTrue(MarketKnowledge.TrySurveyForReport(Reader, "1", false, out var copy, out _));
		Assert.AreEqual(1, _merchantRolls);
		Assert.AreEqual(original, copy);
		Grant(Difficulty.Impossible);
		Assert.IsTrue(MarketKnowledge.ReadReport(Reader, copy));
		Assert.IsFalse(MarketKnowledge.ReadReport(Reader, copy with { Ticks = copy.Ticks - 1 }));
		Assert.IsFalse(MarketKnowledge.ReadReport(Reader, copy with { ClockId = 100 }));
		_merits.Add(Mock.Of<IMarketMemoryMerit>(x => x.Applies(Reader) && x.DecayMultiplier == 0.5m));
		Assert.AreEqual(Difficulty.Trivial, Current().Base(Survey));
		_merits.Clear();
		_merits.Add(Mock.Of<IMarketMemoryMerit>(x => x.Applies(Reader) && x.DecayMultiplier == 2m));
		Assert.AreEqual(Difficulty.Hard, Current().Base(Survey));
		_world.Setup(x => x.GetStaticConfiguration("MarketKnowledgeDecayStagesPerDay")).Returns("0.5");
		Assert.AreEqual(Difficulty.VeryEasy, Current().Base(Survey));
		Assert.AreEqual(original, Survey);
		Assert.IsNull(Memory.Get(2));
	}

	[TestMethod]
	public void SetMarketKnowledge_ProgOverloadsAndAdministrativeWrite_AgreeWithoutGrantingSkillsOrRerolls()
	{
		_trained = false;
		var past = At(1);
		Assert.IsTrue(MarketKnowledge.TrySet(Reader, Hillford, past, Difficulty.Automatic, out var grade, out _));
		Assert.AreEqual(Difficulty.VeryEasy, grade);
		var original = Survey;
		Assert.IsTrue(Prog(Reader, Hillford, past, new TextVariable("Automatic")));
		Assert.AreEqual(original, Survey);
		Assert.IsTrue(Prog(Reader, Hillford, new TextVariable("very easy")));
		Assert.AreEqual(Current().Stamp(Difficulty.VeryEasy), Survey);
		Assert.IsTrue(Prog(Reader, Hillford, past, new NumberVariable(0)));
		Assert.AreEqual(original, Survey);
		foreach (var wrong in new IProgVariable[] { new TextVariable("Unknown"), new NumberVariable(-1),
			         new NumberVariable(2.1m), new NumberVariable(11) })
		{
			Assert.IsFalse(Prog(Reader, Hillford, wrong));
		}

		Assert.IsFalse(Prog(Reader, Hillford, MudDateTime.Never, new NumberVariable(1)));
		Assert.IsFalse(Prog(Reader, Hillford, At(5), new NumberVariable(0)));
		Assert.IsFalse(Prog(null, Hillford, new NumberVariable(0)));
		Assert.IsFalse(Prog(Reader, null, new NumberVariable(0)));
		Assert.IsFalse(Prog(Reader, Hillford, null, new NumberVariable(0)));
		Assert.AreEqual(original, Survey);
		Assert.IsTrue(Prog(Reader, Hillford, new NumberVariable(10)));
		Assert.AreEqual(Difficulty.Impossible, Current().Base(Survey));
		Assert.IsFalse(MarketKnowledge.Assess(Reader, Hillford, MarketQuestion.Outlook, out _));
		Assert.AreEqual(0, _merchantRolls + _outlookRolls);
		Assert.IsNull(Memory.Get(2));
	}

	private static bool Prog(params IProgVariable?[] values)
	{
		var function = new SetMarketKnowledge(values.Select(v =>
		{
			var parameter = new Mock<IFunction>();
			parameter.Setup(x => x.Execute(It.IsAny<IVariableSpace>())).Returns(StatementResult.Normal);
			parameter.SetupGet(x => x.Result).Returns(v!);
			return parameter.Object;
		}).ToArray());
		Assert.AreEqual(StatementResult.Normal, function.Execute(Mock.Of<IVariableSpace>()));
		return (bool)function.Result.GetObject;
	}

	[TestMethod]
	public void Publication_OnlyKnownActiveInfluencesAndNamedPopulations_AreVisibleToReader()
	{
		_rules = "<MarketKnowledge version='1'><Market id='1' enabled='true'>" +
		         "<Population id='4'>Dockworkers</Population><Influence id='5'>Ferry closed</Influence>" +
		         "<Influence id='6'>Secret event</Influence></Market></MarketKnowledge>";
		var population = new Mock<IMarketPopulation>();
		population.SetupGet(x => x.Id).Returns(4);
		population.SetupGet(x => x.Market).Returns(Hillford);
		population.SetupGet(x => x.CurrentStress).Returns(0.18m);
		population.SetupGet(x => x.CurrentStressPoint).Returns(new MarketStressPoint
		{
			Name = "Strained", Description = "Private details", StressThreshold = 0.20m, ExecuteOnStart = null, ExecuteOnEnd = null
		});
		var known = new Mock<IMarketInfluence>();
		known.SetupGet(x => x.Id).Returns(5);
		known.SetupGet(x => x.Market).Returns(Hillford);
		var prog = Mock.Of<IFutureProg>(x => x.ReturnType == ProgVariableTypes.Boolean);
		known.SetupGet(x => x.CharacterKnowsAboutInfluenceProg).Returns(prog);
		known.Setup(x => x.Applies(null, _now)).Returns(true);
		known.Setup(x => x.CharacterKnowsAboutInfluence(Reader)).Returns(true);
		var hidden = Mock.Of<IMarketInfluence>(x => x.Id == 6 && x.Market == Hillford &&
			x.CharacterKnowsAboutInfluenceProg == prog && x.Applies(null, _now) && !x.CharacterKnowsAboutInfluence(Reader));
		_world.SetupGet(x => x.MarketInfluences).Returns(new All<IMarketInfluence> { known.Object, hidden });
		_world.SetupGet(x => x.MarketPopulations).Returns(new All<IMarketPopulation> { population.Object });
		var text = MarketKnowledge.Outlook(Reader, Hillford);
		StringAssert.Contains(text, "Ferry closed");
		StringAssert.Contains(text, "Dockworkers");
		StringAssert.Contains(text, "Strained");
		StringAssert.Contains(text, "18");
		Assert.IsFalse(text.Contains("Private details") || text.Contains("Secret event"));
		population.Verify(x => x.MarketPopulationHeartbeat(), Times.Never);
		known.Setup(x => x.Applies(null, _now)).Returns(false);
		Assert.IsFalse(MarketKnowledge.Outlook(Reader, Hillford).Contains("Ferry closed"));
	}

	[TestMethod]
	public void Publication_RoomMappingsAreLocalWhenRequestedAndAmbiguityBlocksDiscovery()
	{
		var room = Reader.Location;
		_world.SetupGet(x => x.Rooms).Returns(new All<IRoom> { room });
		var rules = MarketKnowledgeRules.Parse(_rules);
		var local = rules.Get(Hillford).Set(MarketNotice.Room, room.Id, new MarketPublication(MarketNotice.Room, room.Id, true, ""));
		rules = MarketKnowledgeRules.Parse(rules.With(local));
		Assert.IsTrue(new MarketPublicationIndex(Reader, rules).Room(Hillford, room.Id));
		_reader.SetupGet(x => x.Location).Returns((IRoom)null!);
		Assert.IsFalse(new MarketPublicationIndex(Reader, rules).Room(Hillford, room.Id));
		rules = MarketKnowledgeRules.Parse(rules.With(local with { MarketId = 2 }));
		var index = new MarketPublicationIndex(Reader, rules);
		Assert.Contains(room.Id, index.AmbiguousRooms);
		Assert.IsFalse(index.Room(Hillford, room.Id));
		Assert.IsNotNull(MarketKnowledgeRules.Parse("<MarketKnowledge version='2'/>").Error);
		_rules = "<MarketKnowledge version='1'><Market id='1' enabled='true'/><Market id='1'/></MarketKnowledge>";
		Assert.IsFalse(MarketKnowledge.TrySet(Reader, Hillford, null, Difficulty.Automatic, out _, out _));
		Assert.IsEmpty(_effects);
	}
}
