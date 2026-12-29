#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.Economy.Currency;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.Work.Crafts;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CommercialAppraisalTests
{
	private readonly Mock<IFuturemud> _world = new();
	private readonly Mock<IGameItem> _item = new();
	private readonly Mock<ICharacter> _actor = new();
	private readonly Mock<ICheck> _check = new();
	private readonly Mock<IShop> _shop = new();
	private readonly Mock<ITraitDefinition> _skill = new();
	private readonly List<IEffect> _actorEffects = [];
	private readonly List<IEffect> _itemEffects = [];
	private readonly Mock<IUneditableAll<IFutureProg>> _progs = new();
	private readonly Mock<IUneditableAll<ITraitDefinition>> _traits = new();
	private readonly List<(ITraitDefinition? Trait, Difficulty Difficulty, double Bonus)> _checks = [];
	private readonly ManualTimeProvider _clock = new(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));
	private IDisposable _scope = null!;
	private Outcome _result = Outcome.Pass;
	private string _rules = "<Appraisal />";
	private ICharacter _maker = null!;

	[TestInitialize]
	public void SetUp()
	{
		_scope = RuntimeClock.Push(_clock);
		_world.Setup(x => x.GetStaticConfiguration("AppraisalRules")).Returns(() => _rules);
		_world.Setup(x => x.GetStaticBool("AppraisalEnabled")).Returns(true);
		_world.Setup(x => x.GetStaticLong("AppraiseCommandSkill")).Returns(12);
		_world.SetupGet(x => x.FutureProgs).Returns(_progs.Object);
		_traits.Setup(x => x.Get(12)).Returns(_skill.Object);
		_world.SetupGet(x => x.Traits).Returns(_traits.Object);
		_actor.SetupGet(x => x.Gameworld).Returns(_world.Object);
		_actor.SetupGet(x => x.Id).Returns(32);
		_actor.Setup(x => x.HasTrait(_skill.Object)).Returns(true);
		_actor.Setup(x => x.CanSee(It.IsAny<IPerceivable>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(2m);
		currency.Setup(x => x.Describe(It.IsAny<decimal>(), CurrencyDescriptionPatternType.ShortDecimal))
			.Returns<decimal, CurrencyDescriptionPatternType>((value, _) => value.ToString("N2"));
		_actor.SetupGet(x => x.Currency).Returns(currency.Object);
		_actor.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(_actorEffects.Add);
		_actor.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>())).Callback<IEffect, TimeSpan>((e, _) => _actorEffects.Add(e));
		_actor.Setup(x => x.EffectsOfType<AppraisalJudgement>(null)).Returns(() => _actorEffects.OfType<AppraisalJudgement>());
		_actor.Setup(x => x.EffectsOfType<RecognisedQuality>(null)).Returns(() => _actorEffects.OfType<RecognisedQuality>());
		_maker = Mock.Of<ICharacter>(x => x.Id == 9 && x.Gameworld == _world.Object);
		_shop.SetupGet(x => x.Id).Returns(19);
		_item.SetupGet(x => x.Gameworld).Returns(_world.Object);
		_item.SetupGet(x => x.Id).Returns(100);
		_item.SetupGet(x => x.Prototype).Returns(Mock.Of<IGameItemProto>(x => x.Id == 5 &&
			x.BaseItemQuality == ItemQuality.Standard && x.CostInBaseCurrency == 100m));
		_item.SetupGet(x => x.Quality).Returns(ItemQuality.Poor);
		_item.SetupGet(x => x.Quantity).Returns(3);
		_item.SetupGet(x => x.DamageCondition).Returns(1);
		_item.SetupGet(x => x.Condition).Returns(1);
		_item.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
			It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a woven belt");
		_item.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(_itemEffects.Add);
		_item.Setup(x => x.EffectsOfType<FalseQuality>(null)).Returns(() => _itemEffects.OfType<FalseQuality>());
		_item.Setup(x => x.EffectsOfType<IFalseQuality>(null)).Returns(() => _itemEffects.OfType<FalseQuality>());
		_item.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>(null)).Returns(() => _itemEffects.OfType<ItemOnDisplayInShop>());
		_world.Setup(x => x.GetCheck(CheckType.CommercialAppraisalCheck)).Returns(_check.Object);
		_check.Setup(x => x.Check(_actor.Object, It.IsAny<Difficulty>(), It.IsAny<ITraitDefinition>(), It.IsAny<IPerceivable>(),
				0, TraitUseType.Practical, It.IsAny<(string, object)[]>()))
			.Callback<IPerceivableHaveTraits, Difficulty, ITraitDefinition, IPerceivable, double, TraitUseType, (string, object)[]>(
				(_, difficulty, skill, _, _, _, args) => _checks.Add((skill, difficulty,
					(double)args.Single(x => x.Item1 == CheckEvaluationContext.FlatBonusParameterName).Item2)))
			.Returns(() => new CheckOutcome { Outcome = _result });
	}

	[TestCleanup]
	public void TearDown() => _scope.Dispose();

	[TestMethod]
	public void ProtectedCustody_BlocksChangingTheFinishBeforeOrAfterAnAppraisal()
	{
		_item.SetupGet(x => x.IsInProtectedCustody).Returns(true);
		Assert.IsFalse(FalseQuality.Apply(_item.Object, _maker, ItemQuality.VeryGood, Difficulty.Hard));
		Assert.IsFalse(_itemEffects.Any());

		_item.SetupGet(x => x.IsInProtectedCustody).Returns(false);
		var claim = Dress();
		Examine();
		_item.SetupGet(x => x.IsInProtectedCustody).Returns(true);
		Assert.IsFalse(FalseQuality.CanChangeFinish(_item.Object));
		Assert.AreSame(claim, _itemEffects.OfType<FalseQuality>().Single());
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void PlayingCards_ReservedPackPreventsFinishChangesUntilReleased(bool nested)
	{
		var deck = nested ? new Mock<IGameItem>() : _item;
		var pack = new Mock<IPlayingCardPack>();
		deck.Setup(x => x.GetItemType<IPlayingCardPack>()).Returns(pack.Object);
		if (nested) _item.SetupGet(x => x.DeepItems).Returns([_item.Object, deck.Object]);

		pack.SetupGet(x => x.InPlay).Returns(true);
		Assert.IsFalse(FalseQuality.Apply(_item.Object, _maker, ItemQuality.VeryGood, Difficulty.Hard));
		Assert.IsEmpty(_itemEffects);

		pack.SetupGet(x => x.InPlay).Returns(false);
		var claim = Dress();
		pack.SetupGet(x => x.InPlay).Returns(true);
		Assert.IsFalse(FalseQuality.CanChangeFinish(_item.Object));
		Assert.AreSame(claim, _itemEffects.OfType<FalseQuality>().Single());
		pack.SetupGet(x => x.InPlay).Returns(false);
		Assert.IsTrue(FalseQuality.CanChangeFinish(_item.Object));
	}

	private FalseQuality Dress()
	{
		Assert.IsTrue(FalseQuality.Apply(_item.Object, _maker, ItemQuality.VeryGood, Difficulty.Hard));
		return _itemEffects.OfType<FalseQuality>().Single();
	}

	private string Examine() => CommercialAppraisal.Describe(_actor.Object, [_item.Object], true);

	[TestMethod]
	public void IntrinsicReference_UsesCountAndWeakerConditionOnce_ExplicitZeroDiffersFromUnknown()
	{
		_item.SetupGet(x => x.DamageCondition).Returns(0.5);
		_item.SetupGet(x => x.Condition).Returns(0.75);
		decimal? Value(string rules) => CommercialAppraisal.Reference(_item.Object, ItemQuality.Poor, AppraisalRules.Parse(rules), 2m);
		Assert.AreEqual(60m, Value("<Appraisal />"));
		Assert.AreEqual(150m, Value("<Appraisal condition='0' step='0' />"));
		Assert.IsNull(Value("<Appraisal><Item prototype='5' exclude='true'/></Appraisal>"));
		Assert.AreEqual(0m, Value("<Appraisal><Item prototype='5' value='0'/></Appraisal>"));
		Assert.IsNull(CommercialAppraisal.Reference(_item.Object, ItemQuality.Standard, AppraisalRules.Parse(_rules), 0));
	}

	[TestMethod]
	public void Estimate_BoundsAreCoarseAndRetainUncertaintyWithoutAZeroSubtotalForUnknowns()
	{
		var rough = CommercialAppraisal.Range(96m, Outcome.MinorFail, 0m)!.Value;
		Assert.AreEqual(new CommercialAppraisal.Estimate(50m, 140m), rough);
		Assert.AreEqual(rough, CommercialAppraisal.Range(97m, Outcome.MinorFail, 0m));
		var expert = CommercialAppraisal.Range(96m, Outcome.MajorPass, 1m)!.Value;
		Assert.IsTrue(expert.Low <= 96m && expert.High >= 96m && expert.High - expert.Low < 7m);
		Assert.IsNull(CommercialAppraisal.Range(96m, Outcome.Fail, 1m));
		Assert.AreEqual(new CommercialAppraisal.Estimate(0m, 0m), CommercialAppraisal.Range(0m, Outcome.Pass, 0m));
		Assert.IsTrue(CommercialAppraisal.Range(0.0001m, Outcome.MajorPass, -1m)!.Value.High > 0);
		_rules = "<Appraisal><Item prototype='5' exclude='true'/></Appraisal>";
		var second = Mock.Of<IGameItem>(x => x.Prototype == _item.Object.Prototype && x.Id == 101);
		Mock.Get(second).Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
			It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("another woven belt");
		var output = CommercialAppraisal.Describe(_actor.Object, [_item.Object, second], false);
		Assert.AreEqual(2, output.Split("no sound reference").Length - 1);
		Assert.IsFalse(output.Contains("Subtotal"));
		Assert.AreEqual(0, _checks.Count);
	}

	[TestMethod]
	public void Commodity_MassAndTagTakePrecedenceOverCountAndPrototype_CashUsesFaceValue()
	{
		var commodity = Mock.Of<ICommodity>(x => x.Material == Mock.Of<ISolid>(m => m.Id == 12) && x.Weight == 2500);
		_item.Setup(x => x.GetItemType<ICommodity>()).Returns(commodity);
		Assert.IsNull(CommercialAppraisal.Reference(_item.Object, ItemQuality.Standard, AppraisalRules.Parse(_rules), 1));
		var rules = AppraisalRules.Parse("<Appraisal><Commodity material='12' value='10'/><Commodity material='12' tag='6' mass='100' value='2'/></Appraisal>");
		Assert.AreEqual(25m, CommercialAppraisal.Reference(_item.Object, ItemQuality.Standard, rules, 1));
		Mock.Get(commodity).SetupGet(x => x.Tag).Returns(Mock.Of<ITag>(x => x.Id == 6));
		Assert.AreEqual(50m, CommercialAppraisal.Reference(_item.Object, ItemQuality.Standard, rules, 1));
		Assert.AreEqual(5m, CommercialAppraisal.Reference(_item.Object, ItemQuality.Standard, rules, 2, 500));
		_item.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(Mock.Of<ICurrencyPile>(x => x.TotalValue == 50m &&
			x.Currency == Mock.Of<ICurrency>(c => c.BaseCurrencyToGlobalBaseCurrencyConversion == 3m)));
		Assert.AreEqual(75m, CommercialAppraisal.Reference(_item.Object, ItemQuality.Terrible, rules, 2));
	}

	[TestMethod]
	public void RetainedFailure_IsNotReplacedByAFreePreviewOrAnotherAttempt_ExpiresOffline()
	{
		_result = Outcome.Fail;
		var claim = Dress();
		var sb = new StringBuilder();
		CommercialAppraisal.AppendEvaluation(sb, _actor.Object, _item.Object);
		Assert.AreEqual(0, _checks.Count);
		Assert.IsFalse(sb.ToString().Contains("actually"));
		var first = Examine();
		StringAssert.Contains(first, "cannot put a reliable value");
		_result = Outcome.Pass;
		_item.SetupGet(x => x.Quantity).Returns(1);
		_item.SetupGet(x => x.Id).Returns(878);
		Assert.AreEqual(first, Examine());
		Assert.AreEqual(1, _checks.Count);
		Assert.IsFalse(claim.RecognisedBy(_actor.Object));
		AppraisalJudgement.InitialiseEffectType();
		var previous = _actorEffects.OfType<AppraisalJudgement>().Single();
		_actorEffects.Clear();
		var restored = (AppraisalJudgement)Effect.LoadEffect(previous.SaveToXml([]), _actor.Object);
		_actorEffects.Add(restored);
		Assert.AreEqual(previous.Skew, restored.Skew);
		Assert.AreEqual(first, Examine());
		_clock.Advance(TimeSpan.FromHours(7));
		StringAssert.Contains(Examine(), "actually");
		Assert.AreEqual(2, _checks.Count);
		Assert.AreSame(_skill.Object, _checks[0].Trait);
		Assert.AreEqual(Difficulty.Normal, _checks[0].Difficulty);
		Assert.IsTrue(claim.RecognisedBy(_actor.Object));
	}

	[TestMethod]
	public void UntrainedAttempts_BindNoSkillForLearning_ExpertiseDoesNotStack()
	{
		_actor.Setup(x => x.HasTrait(_skill.Object)).Returns(false);
		var trade = Mock.Of<ITraitDefinition>();
		_traits.Setup(x => x.Get(50)).Returns(trade);
		_actor.Setup(x => x.HasTrait(trade)).Returns(true);
		_actor.Setup(x => x.TraitValue(trade, TraitBonusContext.None)).Returns(32);
		_rules = "<Appraisal><Expertise trait='50' prototype='5'/><Expertise trait='50' prototype='5'/></Appraisal>";
		Assert.IsTrue(CommercialAppraisal.CanAssess(_actor.Object));
		Examine();
		Assert.IsNull(_checks.Single().Trait);
		Assert.AreEqual(5.0, _checks.Single().Bonus);
		Assert.AreEqual(85.0, AppraisalRules.For(_world.Object).Ceiling);
		_rules = "<Appraisal ceiling='78' expertise='9'><Expertise trait='50' prototype='5'/></Appraisal>";
		Assert.AreEqual(8.0, AppraisalRules.For(_world.Object).Expertise(_actor.Object, _item.Object));
		Assert.AreEqual(78.0, AppraisalRules.For(_world.Object).Ceiling);
		_world.Setup(x => x.GetStaticBool("AppraiseCommandRequiresSkill")).Returns(true);
		Assert.IsFalse(CommercialAppraisal.CanAssess(_actor.Object));
	}

	[TestMethod]
	public void ClosedAndInvisibleContents_AreExcludedAndVisibleItemsCountOnlyOnce()
	{
		var child = new Mock<IGameItem>();
		child.SetupGet(x => x.Prototype).Returns(_item.Object.Prototype);
		child.SetupGet(x => x.Id).Returns(101);
		child.SetupGet(x => x.Quantity).Returns(1);
		child.SetupGet(x => x.Quality).Returns(ItemQuality.Standard);
		child.SetupGet(x => x.Condition).Returns(1);
		child.SetupGet(x => x.DamageCondition).Returns(1);
		child.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
			It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a hidden coin purse");
		var container = new Mock<IContainer>();
		container.SetupGet(x => x.Contents).Returns([child.Object]);
		_item.Setup(x => x.GetItemType<IContainer>()).Returns(container.Object);
		Assert.IsFalse(Examine().Contains("hidden coin purse"));
		container.VerifyGet(x => x.Contents, Times.Never);
		container.SetupGet(x => x.Transparent).Returns(true);
		_actor.Setup(x => x.CanSee(child.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(false);
		Assert.IsFalse(Examine().Contains("hidden coin purse"));
		_actor.Setup(x => x.CanSee(child.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		var result = CommercialAppraisal.Describe(_actor.Object, [_item.Object, child.Object], false);
		Assert.AreEqual(1, result.Split("hidden coin purse").Length - 1);
		StringAssert.Contains(result, "Total for visible items");
		Assert.IsFalse(CommercialAppraisal.Describe(_actor.Object, [_item.Object], true, true).Contains("hidden coin purse"));
		Assert.AreEqual(1, _checks.Count);
	}

	[TestMethod]
	public void Inspection_UsesPhysicalCheckAndRetainsEachPurposeWithoutTrainingCommercialSkill()
	{
		_actor.Setup(x => x.TraitValue(_skill.Object, TraitBonusContext.None)).Returns(60);
		var physical = new Mock<ICheck>();
		_world.Setup(x => x.GetCheck(CheckType.AppraiseItemCheck)).Returns(physical.Object);
		var bonuses = new List<double>();
		physical.Setup(x => x.Check(_actor.Object, Difficulty.Normal, _item.Object, null, 0,
				TraitUseType.Practical, It.IsAny<(string, object)[]>()))
			.Callback<IPerceivableHaveTraits, Difficulty, IPerceivable, IUseTrait, double, TraitUseType, (string, object)[]>(
				(_, _, _, _, _, _, args) => bonuses.Add((double)args.Single().Item2))
			.Returns(() => new CheckOutcome { Outcome = _result });
		bool Check(string purpose) => CommercialAppraisal.PhysicalInspection(_actor.Object, _item.Object, Difficulty.Normal, purpose);
		Assert.IsTrue(Check("seal"));
		_result = Outcome.Fail;
		Assert.IsTrue(Check("seal"));
		Assert.IsFalse(Check("calibration"));
		_actor.Setup(x => x.HasTrait(_skill.Object)).Returns(false);
		_clock.Advance(TimeSpan.FromHours(7));
		Assert.IsFalse(Check("seal"));
		CollectionAssert.AreEqual(new[] { 10.0, 10.0, 0.0 }, bonuses);
		Assert.AreEqual(0, _checks.Count);
	}

	[TestMethod]
	public void HighIntelligence_ContributesTwiceItsRatingBeforeTheConfiguredCeiling()
	{
		var intelligence = Mock.Of<ITraitDefinition>();
		_traits.Setup(x => x.Get(3)).Returns(intelligence);
		_actor.Setup(x => x.TraitValue(intelligence, TraitBonusContext.None)).Returns(17);
		_rules = "<Appraisal intelligence='3' ceiling='80' />";
		Examine();
		Assert.AreEqual(34.0, _checks.Single().Bonus);
		var args = ((string, object)[])_check.Invocations.Single(x => x.Method.Name == "Check").Arguments.Last()!;
		Assert.AreEqual(80.0, CheckEvaluationContext.Find(args)!.MaximumBaseTargetNumber);
	}

	[TestMethod]
	public void Discovery_IsPrivateAndPersistent_SkinQualityNeverChangesMechanics()
	{
		var skins = new Mock<IUneditableRevisableAll<IGameItemSkin>>();
		_world.SetupGet(x => x.ItemSkins).Returns(skins.Object);
		var finish = new CounterfeitFinish(ItemQuality.VeryGood, Difficulty.Normal, 16, 17);
		Assert.AreEqual(finish, CounterfeitFinish.Read(finish.Save()));
		Assert.IsFalse(finish.Valid(_world.Object, 5));
		foreach (var id in new long[] { 16, 17 })
		{
			var skin = new Mock<IGameItemSkin>();
			skin.SetupGet(x => x.Id).Returns(id);
			skin.SetupGet(x => x.RevisionNumber).Returns(3);
			skin.SetupGet(x => x.Status).Returns(RevisionStatus.Current);
			skin.SetupGet(x => x.Quality).Returns(ItemQuality.Legendary);
			skin.SetupGet(x => x.ItemProto).Returns(_item.Object.Prototype);
			skin.Setup(x => x.CanUseSkin(_maker, _item.Object.Prototype)).Returns((true, ""));
			skins.Setup(x => x.Get(id)).Returns(skin.Object);
			skins.Setup(x => x.Get(id, 3)).Returns(skin.Object);
		}

		Assert.IsTrue(finish.Valid(_world.Object, 5));
		Assert.IsTrue(FalseQuality.Apply(_item.Object, _maker, finish.Quality, finish.Difficulty, 16, 17));
		Assert.IsFalse(FalseQuality.Apply(_item.Object, _maker, ItemQuality.Standard, Difficulty.Easy));
		var claim = _itemEffects.OfType<FalseQuality>().Single();
		Assert.AreEqual(16L, claim.PresentationFor(_actor.Object)!.Id);
		Assert.AreEqual(ItemQuality.VeryGood, _item.Object.ApparentQuality(_actor.Object));
		Assert.AreEqual(ItemQuality.Poor, _item.Object.ApparentQuality(_maker));
		_result = Outcome.MinorPass;
		StringAssert.Contains(Examine(), "out of keeping");
		Assert.IsFalse(claim.RecognisedBy(_actor.Object));
		_clock.Advance(TimeSpan.FromHours(7));
		_result = Outcome.MajorPass;
		StringAssert.Contains(Examine(), "misleading finish");
		RecognisedQuality.InitialiseEffectType();
		var memory = _actorEffects.OfType<RecognisedQuality>().Single();
		_actorEffects.Clear();
		_actorEffects.Add(Effect.LoadEffect(memory.SaveToXml([]), _actor.Object));
		Assert.AreEqual(17L, claim.PresentationFor(_actor.Object)!.Id);
		Assert.AreEqual(ItemQuality.Poor, _item.Object.ApparentQuality(_actor.Object));
		Assert.AreEqual(ItemQuality.VeryGood, _item.Object.ApparentQuality(Mock.Of<ICharacter>(x => x.Id == 14)));
		Assert.AreEqual(ItemQuality.Poor, _item.Object.Quality);
		_world.Setup(x => x.GetStaticBool("AppraisalEnabled")).Returns(false);
		Assert.AreEqual(ItemQuality.Poor, _item.Object.ApparentQuality(Mock.Of<ICharacter>(x => x.Id == 14)));
		Assert.IsNull(claim.PresentationFor(_actor.Object));
	}

	[TestMethod]
	public void CustomerInspectionCannotReport_EmployeeConfirmationUsesTheSettledFactsAndAcknowledgement()
	{
		var claim = Dress();
		claim.RecordPurchase(_maker, _shop.Object, false);
		var evidence = claim.Sale!;
		Assert.IsTrue(evidence.Knew);
		Assert.IsFalse(CommercialDiscovery.Eligible(evidence, _maker.Id, _shop.Object.Id));
		Assert.IsFalse(CommercialDiscovery.Eligible(evidence, 4, 21));
		Assert.IsFalse(CommercialDiscovery.Eligible(evidence with { Disclosed = true }, 4, 19));
		Assert.IsFalse(CommercialDiscovery.Eligible(evidence with { Actual = ItemQuality.Excellent }, 4, 19));
		FalseQuality.InitialiseEffectType();
		_itemEffects.Clear();
		claim = (FalseQuality)Effect.LoadEffect(claim.SaveToXml([]), _item.Object);
		Assert.AreEqual(evidence, claim.Sale);
		_itemEffects.Add(claim);
		_itemEffects.Add(new ItemOnDisplayInShop(_item.Object, _shop.Object, Mock.Of<IMerchandise>()));
		_item.Setup(x => x.IsOwnedBy(_shop.Object)).Returns(true);
		_world.Setup(x => x.GetStaticLong("AppraisalDiscoveryProg")).Returns(37);
		_world.Setup(x => x.TryGetCharacter(9, true)).Returns(_maker);
		var prog = new Mock<IFutureProg>();
		_progs.Setup(x => x.Get(37)).Returns(prog.Object);
		prog.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		prog.Setup(x => x.MatchesParameters(CommercialDiscovery.Signature)).Returns(true);
		var calls = new List<object[]>();
		prog.Setup(x => x.ExecuteBool(It.IsAny<object[]>())).Returns<object[]>(args =>
		{
			calls.Add(args);
			return calls.Count == 2;
		});
		_item.SetupGet(x => x.Quality).Returns(ItemQuality.Terrible);
		Examine();
		Assert.AreEqual(0, calls.Count);
		_shop.Setup(x => x.IsManager(_actor.Object)).Returns(true);
		Examine();
		Assert.IsFalse(claim.Sale!.Reported);
		Examine();
		Examine();
		Assert.IsTrue(claim.Sale!.Reported);
		Assert.AreEqual(2, calls.Count);
		CollectionAssert.AreEqual(calls[0], calls[1]);
		CollectionAssert.AreEqual(new object[] { evidence.Reference.ToString("N"), _maker, _shop.Object, _item.Object, 7m, 3m, true }, calls[0]);
	}

	[TestMethod]
	public void OptionalPurchasing_IsStableAndRespectsDisclosuresAndMinimumGrade()
	{
		var claim = Dress();
		var rules = AppraisalRules.Parse("<Appraisal><Shop id='19' inspection='100'/><Shop id='19' merchandise='5' step='0.1' minimum='Poor'/></Appraisal>");
		var rule = rules.Purchasing(19, 5)!;
		Assert.IsNull(rules.Purchasing(18, 5));
		Assert.AreEqual((true, 1.2m, false), CommercialDiscovery.InspectOffer(_item.Object, 19, rule, false));
		Assert.AreEqual((true, 0.8m, true), CommercialDiscovery.InspectOffer(_item.Object, 19, rule, true));
		Assert.IsFalse(CommercialDiscovery.InspectOffer(_item.Object, 19, rules.Purchasing(19, 6)!, false).Accepted);
		var detector = rule with { Inspection = 45 };
		Assert.AreEqual(detector.Detects(claim.Impression, 19, Difficulty.Hard, 2),
			detector.Detects(claim.Impression, 19, Difficulty.Hard, 2));
		claim.RecordPurchase(_actor.Object, _shop.Object, true);
		Assert.IsFalse(claim.Sale!.Knew);
		Assert.IsTrue(claim.Sale.Disclosed);
		Assert.IsFalse(CommercialDiscovery.InspectOffer(_item.Object, 19, rule with { Minimum = ItemQuality.Standard }, true).Accepted);
	}

	[TestMethod]
	public void BrokenConfiguration_RejectsPartialRulesAndRefreshesAfterCorrection()
	{
		_rules = "<Appraisal><Shop id='19'/><Commodity material='5' mass='0' value='40'/></Appraisal>";
		var bad = AppraisalRules.For(_world.Object);
		Assert.IsNotNull(bad.Error);
		_skill.SetupGet(x => x.Name).Returns("Appraisal");
		StringAssert.Contains(bad.Describe(_actor.Object), "Invalid AppraisalRules");
		Assert.IsNull(bad.Purchasing(19, 1));
		_rules = "<Appraisal><Shop id='19'/></Appraisal>";
		Assert.IsNotNull(AppraisalRules.For(_world.Object).Purchasing(19, 1));
	}
}
