#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.CharacterCreation;
using MudSharp.CharacterCreation.Resources;
using MudSharp.CharacterCreation.Roles;
using MudSharp.CharacterCreation.Screens;
using MudSharp.Communication.Language;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Functions;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.RPG.Merits;
using static MudSharp.CharacterCreation.ChargenStage;
using F = MudSharp_Unit_Tests.ChargenSkillSelectionGroupTests.Fixture;

namespace MudSharp_Unit_Tests.CharacterCreation;

[TestClass]
[DoNotParallelize]
public class ChargenQuestionnaireTests
{
	private static ChargenQuestionsStoryboard Book(long id, ChargenStage anchor = SelectNotes) =>
		new() { Id = id, Anchor = anchor, Name = $"Story {id}", Enabled = true };

	private static ChargenQuestion Choice(long id, int count = 2)
	{
		var question = new ChargenQuestion { Id = id, Name = $"Q{id}", Prompt = $"Prompt {id}", Enabled = true };
		for (var i = 1; i <= count; i++)
			question.Options.Add(new() { Id = 100 * id + i, Name = $"A{i}", Description = $"Detail {i}", Tagline = $"Choice {i}" });
		return question;
	}

	private sealed class World : IDisposable
	{
		public readonly InMemoryDatabaseTestScope Database = new();
		public readonly F Fixture = new();
		public readonly List<IChargenQuestionnaire> Books = [];
		public readonly Mock<IChargenMenu> Menu = new();
		public readonly Mock<IChargenStoryboard> Storyboard = new();
		public readonly Dictionary<ChargenStage, IChargenScreenStoryboard> Map = [];
		public IFuturemud Game => Fixture.World.Object;
		public Chargen App { get; }

		public World(params ChargenQuestionsStoryboard[] books)
		{
			Books.AddRange(books);
			Fixture.World.DefaultValue = DefaultValue.Mock;
			Fixture.World.SetupGet(x => x.ChargenQuestionnaires).Returns(Books);
			Fixture.World.SetupGet(x => x.ChargenStoryboard).Returns(Storyboard.Object);
			Storyboard.SetupGet(x => x.FirstStage).Returns(Welcome);
			Storyboard.SetupGet(x => x.DefaultNextStage).Returns(new Dictionary<ChargenStage, ChargenStage>
				{ [Welcome] = SelectNotes, [SelectNotes] = Submit, [Submit] = None });
			Storyboard.SetupGet(x => x.DefaultOrder).Returns([Welcome, SelectNotes, Submit, ChargenStage.Menu]);
			Storyboard.SetupGet(x => x.StageScreenMap).Returns(Map);
			Storyboard.SetupGet(x => x.StageDependencies).Returns(new CollectionDictionary<ChargenStage, ChargenStage>().AsReadOnlyCollectionDictionary());
			foreach (var stage in new[] { Welcome, SelectNotes, Submit, ChargenStage.Menu, SelectSkills, SelectRole })
			{
				var screen = new Mock<IChargenScreen>();
				screen.Setup(x => x.Display()).Returns(stage.ToString());
				screen.Setup(x => x.HandleCommand(It.IsAny<string>())).Returns(() =>
				{
					screen.SetupGet(x => x.State).Returns(ChargenScreenState.Complete);
					return "";
				});
				var board = new Mock<IChargenScreenStoryboard>();
				board.Setup(x => x.GetScreen(It.IsAny<IChargen>())).Returns(screen.Object);
				board.Setup(x => x.ChargenCosts(It.IsAny<IChargen>())).Returns(Array.Empty<(IChargenResource, int)>());
				Map[stage] = board.Object;
			}
			Map[SelectStartingLocation] = new StartingLocationPickerScreenStoryboard(Game,
				new MudSharp.Models.ChargenScreenStoryboard { StageDefinition = "<Definition><Locations /></Definition>" });
			App = new Chargen(Menu.Object, Game, DummyAccount.Instance);
		}

		public Chargen Resume() => new(Database.Context.Chargens.Single(), Menu.Object, Game, DummyAccount.Instance);
		public void Dispose() => Database.Dispose();
	}

	[TestMethod]
	public void Route_TiesAndBothSides_StableIndependentStepsAndInvalidMovesRejected()
	{
		var a = Book(10, Welcome);
		a.Before = false;
		var b = Book(20);
		var c = Book(21);
		c.Requires.Add(ChargenStepKey.For(20));
		var route = new ChargenRoute([Welcome, SelectNotes, Submit, ChargenStage.Menu], [c, b, a]);
		CollectionAssert.AreEqual(new long[] { 0, 10, 20, 21, 0, 0 }, route.Steps.Select(x => x.QuestionnaireId).ToArray());
		Assert.AreEqual(0, route.Errors.Count);
		b.Order = 1;
		Assert.AreEqual(1, new ChargenRoute([Welcome, SelectNotes, Submit], [c, b, a]).Errors.Count);
		b.Enabled = false;
		Assert.AreEqual(1, new ChargenRoute([Welcome, SelectNotes, Submit], [c, b, a]).Errors.Count);
	}

	[TestMethod]
	public void Navigation_EmptyBookAndOneOption_RequiresConfirmationAndResumesFollowUp()
	{
		var first = Book(1);
		var second = Book(2);
		var third = Book(3, SelectNotes);
		third.Before = false;
		second.Items.Add(Choice(30, 1));
		second.Items[0].Options[0].FollowUp = "The bells fall silent.";
		third.Items.Add(Choice(40));
		using var w = new World(first, second, third);
		Assert.IsFalse(w.App.SaveToXml().Elements("Questionnaires").Any());
		StringAssert.Contains(w.App.HandleCommand("continue"), "Prompt 30");
		Assert.IsTrue(w.App.Progress.Completed.ContainsKey(1));
		Assert.IsFalse(w.App.Progress.Completed.ContainsKey(2));
		StringAssert.Contains(w.App.HandleCommand("1"), "Detail 1");
		Assert.AreEqual(0, w.App.QuestionResponses.Count);
		StringAssert.Contains(w.App.HandleCommand("yes"), "bells fall silent");
		w.App.HandleCommand("quit");
		w.App.HandleCommand("yes");
		var resumed = w.Resume();
		StringAssert.Contains(resumed.Display(), "bells fall silent");
		resumed.HandleCommand("");
		resumed.HandleCommand("yes");
		Assert.AreEqual(SelectNotes, resumed.Stage);
		StringAssert.Contains(resumed.HandleCommand("done"), "Prompt 40");
		Assert.AreEqual(3L, resumed.Progress.Current);
		Assert.AreEqual(1, resumed.QuestionResponses.Count);
		Assert.IsFalse(resumed.Progress.Completed.ContainsKey(3));
	}

	[TestMethod]
	public void MultiAndRanked_RespectBoundsAndDifferentSelectionOrders()
	{
		foreach (var type in new[] { ChargenQuestionType.Multiple, ChargenQuestionType.Ranked })
		{
			var book = Book(1);
			var q = Choice(7, 3);
			q.Type = type;
			q.Minimum = q.Maximum = 2;
			q.Options[2].Grants.Add(new(ChargenBenefitType.Currency, 1, 3, Rank: 1));
			book.Items.Add(q);
			using var w = new World(book);
			w.App.HandleCommand("go");
			w.App.HandleCommand("3");
			StringAssert.Contains(w.App.HandleCommand("done"), "more selections");
			w.App.HandleCommand("1");
			StringAssert.Contains(w.App.HandleCommand("2"), "Remove another");
			w.App.HandleCommand("done");
			w.App.HandleCommand("yes");
			var response = w.App.Progress.Responses.Single();
			Assert.AreEqual(type == ChargenQuestionType.Ranked ? "A3" : "A1", response.AnswerNames[0]);
			Assert.AreEqual(type == ChargenQuestionType.Ranked ? 1 : 0, response.Benefits.Count);
		}
	}

	[TestMethod]
	public void Numeric_RangeAndPrecision_RejectOffGridAndPersistZero()
	{
		var q = Choice(10, 1);
		q.Type = ChargenQuestionType.Numeric;
		q.Minimum = -1;
		q.Maximum = 3;
		q.Increment = 0.25m;
		q.Precision = 2;
		q.Options[0].From = -1;
		q.Options[0].To = 0;
		var offer = new QuestionOffer(q, q.Options);
		Assert.IsFalse(offer.ValidNumber(0.123m));
		Assert.IsFalse(offer.ValidNumber(0.2m));
		Assert.IsFalse(offer.ValidNumber(4));
		Assert.IsTrue(offer.ValidNumber(-0.75m));
		var book = Book(1);
		book.Items.Add(q);
		using var w = new World(book);
		w.App.HandleCommand("go");
		w.App.HandleCommand("0");
		w.App.HandleCommand("yes");
		var saved = w.Resume().Progress.Responses.Single();
		Assert.AreEqual(0m, saved.Number);
		StringAssert.Contains(saved.Describe(DummyAccount.Instance, true), "Detail 1");
		Assert.AreEqual("A1", saved.AnswerNames.Single());
	}

	[TestMethod]
	public void RevisionOrRetirement_RechecksDraftButRetainsSnapshotText()
	{
		var book = Book(1);
		var q = Choice(1);
		book.Items.Add(q);
		using var w = new World(book);
		w.App.HandleCommand("go");
		w.App.HandleCommand("1");
		w.App.HandleCommand("yes");
		var snapshot = JsonSerializer.Serialize(w.App.Progress.Responses);
		q.Revision++;
		q.Options[0].Tagline = "Changed";
		var draft = w.Resume();
		Assert.AreEqual(0, draft.QuestionResponses.Count);
		var history = QuestionnaireStore.Read<List<ChargenQuestionResponse>>(snapshot);
		Assert.AreEqual("Choice 1", history[0].Choices[0].Tagline);
		book.Retired = true;
		Assert.AreEqual(ChargenStage.Menu, w.Resume().Stage);
	}

	[TestMethod]
	public void Filter_BranchingAndEdits_SeeOnlyEarlierAnswersAndPreserveValidOnes()
	{
		var book = Book(1);
		var early = Choice(1);
		early.Priority = 100;
		var branch = Choice(2);
		branch.AvailabilityProgId = 1;
		var last = Choice(3);
		book.Items.AddRange([last, branch, early]);
		using var w = new World(book);
		object value = null!;
		w.Fixture.Eligibility.Setup(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>()))
			.Returns(new CheckFilter((out object result, object[] args) =>
			{
				var view = (IChargen)args[0];
				Assert.IsFalse(view.QuestionResponses.Any(x => x.QuestionId >= 2));
				result = view.QuestionResponses.Any(x => x.QuestionId == 1 && x.AnswerNames.Contains("A1"));
				return true;
			}));
		StringAssert.Contains(w.App.HandleCommand("go"), "Prompt 1");
		foreach (var n in new[] { "1", "2", "1" }) { w.App.HandleCommand(n); w.App.HandleCommand("yes"); }
		Assert.AreEqual(3, w.App.QuestionResponses.Count);
		w.App.HandleCommand("edit 1");
		w.App.HandleCommand("2");
		w.App.HandleCommand("cancel");
		Assert.AreEqual(3, w.App.QuestionResponses.Count);
		w.App.HandleCommand("edit 1");
		w.App.HandleCommand("2");
		w.App.HandleCommand("yes");
		CollectionAssert.AreEqual(new long[] { 1, 3 }, w.App.QuestionResponses.Select(x => x.QuestionId).ToArray());
	}

	private delegate bool CheckFilter(out object result, object[] args);

	[TestMethod]
	public void ReversibleBenefits_OverlapAndEarlySkill_KeepBaseOwnership()
	{
		using var w = new World();
		var initial = Mock.Of<ICharacterMerit>(x => x.Id == 1);
		var extra = Mock.Of<ICharacterMerit>(x => x.Id == 2);
		w.Fixture.World.SetupGet(x => x.Merits).Returns(F.Repository<IMerit>([initial, extra]));
		w.App.SelectedMerits.Add(initial);
		var a = new ChargenQuestionResponse { Benefits = [new(ChargenBenefitType.Merit, 1),
			new(ChargenBenefitType.Merit, 2), new(ChargenBenefitType.Skill, 1, 5)] };
		var b = new ChargenQuestionResponse { Benefits = [new(ChargenBenefitType.Merit, 2)] };
		w.App.Progress.Responses.AddRange([a, b]);
		w.App.ProjectBenefits();
		Assert.AreEqual(2, w.App.SelectedMerits.Count);
		Assert.IsTrue(w.App.SelectedSkills.Contains(w.Fixture.Skills[0]));
		w.App.Progress.Responses.Remove(a);
		w.App.ProjectBenefits();
		Assert.AreEqual(2, w.App.SelectedMerits.Count);
		Assert.AreEqual(0, w.App.SelectedSkills.Count);
		w.App.Progress.Responses.Clear();
		w.App.ProjectBenefits();
		Assert.AreSame(initial, w.App.SelectedMerits.Single());
	}

	[TestMethod]
	public void LateSkillGrant_WhenAlreadyPurchased_RestoresOrdinaryPrice()
	{
		using var w = new World();
		w.App.SelectedSkills.Add(w.Fixture.Skills[0]);
		w.App.Progress.Responses.Add(new() { Benefits = [new(ChargenBenefitType.Skill, 1)] });
		var resolver = new SkillGroupResolver(w.App, w.Fixture.Free.Object);
		Assert.IsTrue(resolver.Claims.Ordinary.Contains(1));
		Assert.IsFalse(resolver.Claims.ChargeableOrdinary.Any());
		w.App.Progress.Responses.Clear();
		resolver.Revalidate();
		Assert.AreEqual(1L, resolver.Claims.ChargeableOrdinary.Single());
	}

	[TestMethod]
	public void Register_StackedSignedOperations_RecalculateFromDefault()
	{
		var register = new Mock<IVariableRegister>();
		register.Setup(x => x.GetType(ProgVariableTypes.Character, "Piety")).Returns(ProgVariableTypes.Number);
		register.Setup(x => x.GetDefaultValue(ProgVariableTypes.Character, "Piety")).Returns(new NumberVariable(2));
		ChargenBenefit[] grants = [new(ChargenBenefitType.Register, Register: "Piety", Operation: "add", Value: "3"),
			new(ChargenBenefitType.Register, Register: "Piety", Operation: "subtract", Value: "8")];
		Assert.AreEqual(-3m, ChargenBenefitResolver.RegisterValue(register.Object, "Piety", grants).GetObject);
		Assert.AreEqual(5m, ChargenBenefitResolver.RegisterValue(register.Object, "Piety", grants[..1]).GetObject);
	}

	[TestMethod]
	public void Lookup_RankedTextNumericAndAbsent_ReturnStableValues()
	{
		var q = Choice(5);
		q.Type = ChargenQuestionType.Ranked;
		using var w = new World();
		var response = ChargenQuestionResponse.Capture(w.Game, Book(7), q, q.Options.AsEnumerable().Reverse());
		var written = new ChargenQuestionResponse { QuestionId = 4, QuestionName = "Regrets", Type = ChargenQuestionType.Text, Text = "A promise." };
		object Get(string op, string key, string answer = "") => ChargenAnswerFunction.Lookup(op, [written, response], key, answer).GetObject;
		Assert.AreEqual(true, Get("hasansweredchargenquestion", "regrets"));
		Assert.AreEqual(true, Get("haschargenanswer", "5", "501"));
		Assert.AreEqual("A2", Get("chargenanswer", "Q5"));
		Assert.AreEqual(2m, Get("chargenanswerrank", "Q5", "a1"));
		Assert.AreEqual("A promise.", Get("chargentextanswer", "4"));
		Assert.AreEqual(false, Get("hasansweredchargenquestion", "missing"));
		Assert.AreEqual(0m, Get("chargennumericanswer", "missing"));
	}

	[TestMethod]
	public void Route_DetectsMissingLinksLoopsAndOrdinaryDependencyConflicts()
	{
		using var w = new World(Book(1));
		Assert.AreEqual(0, ChargenRoute.For(w.Game).Errors.Count);
		w.Storyboard.SetupGet(x => x.DefaultNextStage).Returns(new Dictionary<ChargenStage, ChargenStage> { [Welcome] = Welcome });
		Assert.IsTrue(ChargenRoute.For(w.Game).Errors.Any(x => x.Contains("Expected")));
		w.Storyboard.SetupGet(x => x.DefaultNextStage).Returns(new Dictionary<ChargenStage, ChargenStage>());
		Assert.IsTrue(ChargenRoute.For(w.Game).Errors.Any(x => x.Contains("no link")));
		var deps = new CollectionDictionary<ChargenStage, ChargenStage>();
		deps.Add(Welcome, SelectNotes);
		w.Storyboard.SetupGet(x => x.StageDependencies).Returns(deps.AsReadOnlyCollectionDictionary());
		Assert.IsTrue(ChargenRoute.For(w.Game).Errors.Any(x => x.Contains("requires SelectNotes")));
	}

	[TestMethod]
	public void FailedFilters_AreIsolatedAndUntouchedQuestionsDoNotExecuteAheadOfTime()
	{
		var book = Book(1, SelectNotes);
		book.Before = false;
		var q = Choice(1);
		q.Options[0].AvailabilityProgId = 1;
		book.Items.Add(q);
		using var w = new World(book);
		object value = null!;
		w.Fixture.Eligibility.Setup(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>()))
			.Throws(new InvalidOperationException("illustrative broken filter"));
		w.App.HandleCommand("go");
		w.Fixture.Eligibility.Verify(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>()), Times.Never);
		var prompt = w.App.HandleCommand("go");
		StringAssert.Contains(prompt, "Choice 2");
		Assert.IsFalse(prompt.Contains("Choice 1"));
		Assert.IsFalse(prompt.Contains("illustrative broken filter"));
		w.App.HandleCommand("1");
		w.App.HandleCommand("yes");
		Assert.AreEqual("A2", w.App.QuestionResponses.Single().AnswerNames.Single());
	}

	private static Mock<IFutureProg> CreationProg(World w)
	{
		var prog = new Mock<IFutureProg>();
		prog.SetupGet(x => x.Id).Returns(27);
		prog.SetupGet(x => x.FunctionText).Returns("return");
		prog.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Void);
		prog.SetupGet(x => x.Parameters).Returns([ProgVariableTypes.Character]);
		prog.Setup(x => x.Compile()).Returns(true);
		w.Fixture.Progs.Add(prog.Object);
		return prog;
	}

	[TestMethod]
	public void ChangedCreationProg_RequiresFreshConfirmationEvenWhenReviewDisabled()
	{
		var book = Book(1);
		book.AllowReview = false;
		var q = Choice(1);
		q.CreationProgId = 27;
		book.Items.Add(q);
		using var w = new World(book);
		var prog = CreationProg(w);
		w.App.HandleCommand("go");
		w.App.HandleCommand("1");
		w.App.HandleCommand("yes");
		Assert.AreEqual(1, w.App.QuestionResponses.Count);
		Assert.AreEqual(0, w.App.QuestionProblems().Count);
		prog.SetupGet(x => x.FunctionText).Returns("changed");
		Assert.AreEqual(1, w.App.QuestionProblems().Count);
		var draft = w.Resume();
		Assert.AreEqual(0, draft.QuestionResponses.Count);
		StringAssert.Contains(draft.Display(), "Prompt 1");
		object result = null!;
		prog.Verify(x => x.ExecuteWithStatus(out result, It.IsAny<object[]>()), Times.Never);
	}

	[TestMethod]
	public void Store_SeparateInstancesScopedAnswerNamesAndRetirement_RoundTrip()
	{
		using var w = new World();
		var a = Book(0);
		a.Name = "Roots";
		var b = Book(0);
		b.Name = "Aftermath";
		QuestionnaireStore.Save(a);
		QuestionnaireStore.Save(b);
		foreach (var book in new[] { a, b })
		{
			var q = Choice(0);
			q.Name = book.Name;
			q.QuestionnaireId = book.Id;
			foreach (var answer in q.Options) answer.Id = 0;
			QuestionnaireStore.Save(q);
			q.Options[0].Retired = true;
			QuestionnaireStore.Save(q);
		}
		QuestionnaireStore.Load(w.Game);
		var books = ChargenRoute.All(w.Game).ToList();
		Assert.AreEqual(2, books.Count);
		Assert.AreNotEqual(books[0].Items.Single().Id, books[1].Items.Single().Id);
		foreach (var book in books)
		{
			var q = book.Items.Single();
			Assert.AreEqual(2, q.Revision);
			Assert.AreEqual(2, q.Options.Count);
			Assert.AreEqual("A2", q.OrderedAnswers().Single().Name);
			Assert.AreEqual(q.Id, q.OrderedAnswers().Single().QuestionId);
		}
	}

	[TestMethod]
	public void Approval_DurableHistoryAndRegistersBeforeCallbacks_CannotRepeatOrRetryUncertainWork()
	{
		using var w = new World();
		var prog = CreationProg(w);
		var q = Choice(42);
		q.CreationProgId = 27;
		q.Options[0].CreationProgId = 27;
		q.Grants.Add(new(ChargenBenefitType.Register, Register: "Piety", Operation: "add", Value: "-3"));
		q.Grants.Add(new(ChargenBenefitType.Register, Register: "Local", Operation: "set", Value: "5", Temporary: true));
		w.App.Progress.Put(ChargenQuestionResponse.Capture(w.Game, Book(1), q, [q.Options[0]]));
		var register = new Mock<IVariableRegister>();
		w.Fixture.World.SetupGet(x => x.VariableRegister).Returns(register.Object);
		register.Setup(x => x.GetType(ProgVariableTypes.Character, "Piety")).Returns(ProgVariableTypes.Number);
		register.Setup(x => x.GetDefaultValue(ProgVariableTypes.Character, "Piety")).Returns(new NumberVariable(2));
		var actor = Mock.Of<ICharacter>(x => x.Id == 53 && x.IsPrimaryInstance && x.Gameworld == w.Game);
		decimal? transferred = null;
		register.Setup(x => x.SetValue(actor, "Piety", It.IsAny<IProgVariable>())).Returns(
			(IProgVariable _, string _, IProgVariable value) => { transferred = (decimal)value.GetObject; return true; });
		QuestionnaireHistory.Record(w.App, actor, DateTime.UtcNow);
		w.Database.Context.SaveChanges();
		object value = null!;
		var calls = 0;
		var sawHistoryAndRegister = false;
		prog.Setup(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>())).Returns(new CheckFilter(
			(out object result, object[] args) =>
			{
				sawHistoryAndRegister = args.Single() == actor && QuestionnaireHistory.Read(actor).Single().QuestionId == 42 &&
					transferred == -1;
				result = null!;
				return ++calls == 1;
			}));
		QuestionnaireHistory.Deliver(actor, false);
		QuestionnaireHistory.Deliver(actor, false);
		QuestionnaireHistory.Deliver(actor, true);
		Assert.IsTrue(sawHistoryAndRegister);
		Assert.AreEqual(2, calls);
		register.Verify(x => x.SetValue(actor, "Piety", It.IsAny<IProgVariable>()), Times.Once);
		register.Verify(x => x.SetValue(actor, "Local", It.IsAny<IProgVariable>()), Times.Never);
		var row = w.Database.Context.CharacterQuestionnaireHistories.Single();
		var ledger = QuestionnaireStore.Read<Dictionary<string, string>>(row.Delivery);
		Assert.AreEqual("complete", ledger["question/42/prog/0/27"]);
		Assert.AreEqual("check", ledger["question/42/prog/1/27"]);
		q.Name = "Renamed";
		var reloaded = Mock.Of<ICharacter>(x => x.Id == 53 && x.IsPrimaryInstance);
		Assert.AreEqual("Q42", QuestionnaireHistory.Read(reloaded).Single().QuestionName);
	}

	[TestMethod]
	public void FutureProg_RealCompilerCanReadButCannotWriteTheDerivedRegister()
	{
		static MudSharp.Models.FutureProg Definition(int id, ProgVariableTypes target, string body,
			ProgVariableTypes? result = null)
		{
			var def = new MudSharp.Models.FutureProg { Id = id, FunctionName = $"test_chargen_qa_{id}",
				ReturnTypeDefinition = (result ?? ProgVariableTypes.Boolean).ToStorageString(), FunctionText = body };
			def.FutureProgsParameters.Add(new() { ParameterIndex = 0, ParameterName = "ch",
				ParameterTypeDefinition = target.ToStorageString() });
			return def;
		}
		var definitions = new[]
		{
			Definition(1, ProgVariableTypes.Chargen, "return haschargenanswer(@ch, \"Q5\", \"A1\")"),
			Definition(2, ProgVariableTypes.Character, "return hasansweredchargenquestion(@ch, \"Q5\")"),
			Definition(3, ProgVariableTypes.Chargen, "return getregister(@ch, \"piety\")", ProgVariableTypes.Number),
			Definition(4, ProgVariableTypes.Chargen, "setregister @ch \"piety\" 1", ProgVariableTypes.Void)
		};
		using var compiler = new OfflineProgCompilation(definitions,
			[new MudSharp.Models.VariableDefinition { OwnerTypeDefinition = ProgVariableTypes.Character.ToStorageString(),
				Property = "piety", ContainedTypeDefinition = ProgVariableTypes.Number.ToStorageString() }]);
		Assert.AreEqual(ProgVariableTypes.Boolean, compiler.Compile(1).ReturnType);
		Assert.AreEqual(ProgVariableTypes.Boolean, compiler.Compile(2).ReturnType);
		Assert.AreEqual(ProgVariableTypes.Number, compiler.Compile(3).ReturnType);
		Assert.ThrowsExactly<InvalidOperationException>(() => compiler.Compile(4));
	}

	[TestMethod]
	public void NoEnabledQuestionnaires_UsesLegacyNavigationAndXml()
	{
		var disabled = Book(1);
		disabled.Enabled = false;
		disabled.Items.Add(Choice(1));
		using var w = new World(disabled);
		w.App.HandleCommand("go");
		Assert.AreEqual(SelectNotes, w.App.Stage);
		Assert.IsFalse(w.App.SaveToXml().Elements("Questionnaires").Any());
		var resumed = w.Resume();
		Assert.AreEqual(SelectNotes, resumed.Stage);
		Assert.AreEqual(0, resumed.QuestionResponses.Count);
	}

	[TestMethod]
	public void EarlierEditPreview_PreservesIndependentLaterAnswersAndCancelHasNoEffect()
	{
		var a = Book(1);
		var b = Book(2);
		a.Items.Add(Choice(1));
		b.Items.Add(Choice(2));
		var c = Choice(3);
		c.AvailabilityProgId = 1;
		b.Items.Add(c);
		using var w = new World(a, b);
		object value = null!;
		w.Fixture.Eligibility.Setup(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>()))
			.Returns(new CheckFilter((out object result, object[] args) =>
			{
				result = ((IChargen)args[0]).QuestionResponses.Any(x => x.QuestionId == 1 && x.AnswerNames.Contains("A1"));
				return true;
			}));
		foreach (var command in new[] { "go", "1", "yes", "yes", "1", "yes", "2", "yes", "yes" })
			w.App.HandleCommand(command);
		Assert.AreEqual(3, w.App.QuestionResponses.Count);
		w.App.OpenBook(a);
		w.App.HandleCommand("edit 1");
		var preview = w.App.HandleCommand("2");
		StringAssert.Contains(preview, "Prompt 3");
		Assert.IsFalse(preview.Contains("Prompt 2"));
		w.App.HandleCommand("cancel");
		Assert.AreEqual(3, w.App.QuestionResponses.Count);
		Assert.IsTrue(w.App.Done(ChargenStepKey.For(b.Id)));
		w.App.HandleCommand("edit 1");
		w.App.HandleCommand("2");
		w.App.HandleCommand("yes");
		w.App.HandleCommand("yes");
		CollectionAssert.AreEqual(new long[] { 1, 2 }, w.App.QuestionResponses.Select(x => x.QuestionId).ToArray());
		Assert.AreEqual("A1", w.App.QuestionResponses.Last().AnswerNames.Single());
	}

	[TestMethod]
	public void LateLanguageAfterAccents_RetainsGrantWhileRevisitingPicker()
	{
		var book = Book(1, SelectAccents);
		book.Before = false;
		var q = Choice(1);
		q.Options[0].Grants.Add(new(ChargenBenefitType.Skill, 1, 10));
		book.Items.Add(q);
		using var w = new World(book);
		w.Storyboard.SetupGet(x => x.DefaultOrder).Returns([Welcome, SelectSkills, SelectAccents, Submit, ChargenStage.Menu]);
		w.Storyboard.SetupGet(x => x.DefaultNextStage).Returns(new Dictionary<ChargenStage, ChargenStage>
			{ [Welcome] = SelectSkills, [SelectSkills] = SelectAccents, [SelectAccents] = Submit });
		w.Map[ChargenStage.Menu] = new MenuScreenStoryboard(w.Game, new MudSharp.Models.ChargenScreenStoryboard());
		w.Map[SelectAccents] = new AccentPickerScreenStoryboard(w.Game,
			new MudSharp.Models.ChargenScreenStoryboard { StageDefinition = "<Definition><Blurb>Choose.</Blurb></Definition>" });
		var language = Mock.Of<ILanguage>(x => x.Id == 1 && x.LinkedTrait == w.Fixture.Skills[0]);
		var accent = new Mock<IAccent>();
		accent.SetupGet(x => x.Id).Returns(1);
		accent.SetupGet(x => x.Language).Returns(language);
		accent.Setup(x => x.IsAvailableInChargen(It.IsAny<ICharacterTemplate>())).Returns(true);
		w.Fixture.World.SetupGet(x => x.Languages).Returns(F.Repository<ILanguage>([language]));
		w.Fixture.World.SetupGet(x => x.Accents).Returns(F.Repository<IAccent>([accent.Object]));
		w.App.HandleCommand("go");
		StringAssert.Contains(w.App.HandleCommand("done"), "Prompt 1");
		w.App.HandleCommand("1");
		w.App.HandleCommand("yes");
		Assert.IsTrue(w.App.Progress.Reviews.Contains(SelectAccents));
		w.App.HandleCommand("yes");
		w.App.HandleCommand("menu");
		w.App.HandleCommand("accents");
		Assert.AreSame(accent.Object, w.App.SelectedAccents.Single());
		Assert.IsTrue(w.App.SelectedSkills.Contains(w.Fixture.Skills[0]));
		Assert.IsFalse(w.App.Progress.Reviews.Contains(SelectAccents));
		Assert.AreEqual(1, w.App.QuestionResponses.Count);
	}

	[TestMethod]
	public void RoleGrant_DoesNotWaiveAvailabilityAuthorityOrDesignatedApprovers()
	{
		using var w = new World();
		var role = new Mock<IChargenRole>();
		role.SetupGet(x => x.Id).Returns(42);
		role.SetupGet(x => x.RoleType).Returns(ChargenRoleType.Story);
		role.SetupGet(x => x.MinimumPermissionToApprove).Returns(PermissionLevel.Guide);
		role.SetupGet(x => x.RequiredApprovers).Returns(["Reviewer"]);
		role.Setup(x => x.ChargenAvailable(w.App)).Returns(true);
		w.Fixture.World.SetupGet(x => x.Roles).Returns(F.Repository<IChargenRole>([role.Object]));
		w.App.Progress.Completed[1] = "version";
		w.App.Progress.Put(new() { QuestionnaireId = 1, QuestionId = 1, Benefits = [new(ChargenBenefitType.Role, 42)] });
		w.App.ProjectBenefits();
		var guide = Mock.Of<ICharacter>(x => x.PermissionLevel == PermissionLevel.Guide);
		var reviewer = Mock.Of<IAccount>(x => x.Name == "Reviewer");
		Assert.IsFalse(w.App.CheckQuestionApproval(null, null, null, true));
		Assert.IsFalse(w.App.CheckQuestionApproval(null, reviewer, null, false));
		Assert.IsFalse(w.App.CheckQuestionApproval(null, Mock.Of<IAccount>(x => x.Name == "Other"), guide, false));
		Assert.IsTrue(w.App.CheckQuestionApproval(null, reviewer, guide, false));
		role.Setup(x => x.ChargenAvailable(w.App)).Returns(false);
		Assert.IsFalse(w.App.CheckQuestionApproval(null, reviewer, guide, false));
	}

	[TestMethod]
	public void CurrencyValidation_RejectsAmountsWithoutUsableDenominations()
	{
		using var w = new World();
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Id).Returns(7);
		w.Fixture.World.SetupGet(x => x.Currencies).Returns(F.Repository<ICurrency>([currency.Object]));
		var q = Choice(1);
		q.Grants.Add(new(ChargenBenefitType.Currency, 7, 4));
		var exact = false;
		currency.Setup(x => x.FindCoinsForAmount(4, out exact)).Returns([]);
		Assert.IsTrue(QuestionnaireValidation.Problems(w.Game, q).Any(x => x.Contains("enabled for change")));
		var valid = true;
		currency.Setup(x => x.FindCoinsForAmount(4, out valid)).Returns(new Dictionary<ICoin, int> { [Mock.Of<ICoin>()] = 1 });
		Assert.AreEqual(0, QuestionnaireValidation.Problems(w.Game, q).Count());
	}

	[TestMethod]
	public void EarlierDefinitionChangedDuringLaterConfirmation_StopsAndRechecksPrerequisites()
	{
		var first = Book(1);
		var later = Book(2);
		first.Items.Add(Choice(1));
		later.Items.Add(Choice(2));
		using var w = new World(first, later);
		foreach (var command in new[] { "go", "1", "yes", "yes", "2" }) w.App.HandleCommand(command);
		first.Items[0].Revision++;
		StringAssert.Contains(w.App.HandleCommand("yes"), "has changed");
		Assert.AreEqual(ChargenStage.Menu, w.App.Stage);
		Assert.AreEqual(0, w.App.QuestionResponses.Count);
		Assert.IsFalse(w.App.Done(ChargenStepKey.For(first.Id)));
	}

	[TestMethod]
	public void PresentationChange_ReusesChoiceAndRefreshesOnlyTheDraft()
	{
		var book = Book(1);
		var q = Choice(1);
		q.Options[0].Grants.Add(new(ChargenBenefitType.Skill, 1, 10));
		book.Items.Add(q);
		using var w = new World(book);
		foreach (var command in new[] { "go", "1", "yes" }) w.App.HandleCommand(command);
		var previous = w.App.Progress.Responses.Single();
		Assert.IsFalse(w.App.Display().Contains("Hearthcraft"));
		book.Revision++;
		book.Name = "The Reckoning";
		book.JournalTitle = "The old road";
		book.Consolidate = true;
		book.ShowBenefits = true;
		w.App.ReconcileQuestions();
		var current = w.App.Progress.Responses.Single();
		Assert.AreEqual("Story 1", previous.Questionnaire);
		Assert.IsFalse(previous.ShowBenefits);
		Assert.AreEqual(book.Name, current.Questionnaire);
		Assert.AreEqual(book.JournalTitle, current.JournalTitle);
		Assert.IsTrue(current.Consolidate);
		StringAssert.Contains(w.App.OpenBook(book), "Hearthcraft");
	}

	[TestMethod]
	public void EarlierSkillGrantsAffectAdmission_LaterOnesOnlyCoverTheCost()
	{
		using var w = new World();
		var group = w.Fixture.Group(1, 1);
		var early = new ChargenQuestionResponse { QuestionId = 11, Benefits =
			[new(ChargenBenefitType.Skill, 1, 12), new(ChargenBenefitType.AdjustSkill, 1, -2)] };
		var late = new ChargenQuestionResponse { QuestionId = 12, AfterSkills = true, Benefits =
			[new(ChargenBenefitType.Skill, 2, 18), new(ChargenBenefitType.AdjustSkill, 1, 6)] };
		w.App.Progress.Put(early);
		w.App.ProjectBenefits();
		var resolver = new SkillGroupResolver(w.App, w.Fixture.Free.Object);
		Assert.IsNull(resolver.Pick(group, w.Fixture.Skills[1]));
		Assert.IsNull(resolver.Finish(group));
		IChargen? inputs = null;
		w.Fixture.Free.Setup(x => x.ExecuteCollection<ITraitDefinition>(It.IsAny<object[]>()))
			.Returns((object[] args) => { inputs = (IChargen)args.Single(); return Array.Empty<ITraitDefinition>(); });
		w.App.Progress.Put(late);
		resolver.Revalidate();
		Assert.IsTrue(resolver.Complete, string.Join(", ", resolver.Errors));
		Assert.IsNotNull(inputs);
		Assert.AreEqual(11L, inputs.QuestionResponses.Single().QuestionId);
		Assert.AreEqual(10.0, inputs.TraitValue(w.Fixture.Skills[0]));
		Assert.IsFalse(inputs.SelectedSkills.Contains(w.Fixture.Skills[1]));
		Assert.IsTrue(resolver.Candidates[group.StableKey].Contains(w.Fixture.Skills[1]));
		Assert.IsFalse(resolver.Candidates[group.StableKey].Contains(w.Fixture.Skills[0]));
		Assert.AreEqual(2L, resolver.Claims.Groups[group.StableKey].Skills.Single());
		Assert.IsTrue(resolver.Claims.Mandatory.Contains(2));
		Assert.AreEqual(16.0, w.App.TraitValue(w.Fixture.Skills[0]));
		Assert.AreEqual(18.0, w.App.TraitValue(w.Fixture.Skills[1]));
	}

	[TestMethod]
	public void FirstLoginAfterInterruptedApproval_RunsOnlyUnstartedActions()
	{
		using var w = new World();
		var prog = CreationProg(w);
		var q = Choice(42);
		q.CreationProgId = 27;
		w.App.Progress.Put(ChargenQuestionResponse.Capture(w.Game, Book(1), q, [q.Options[0]]));
		var actor = Mock.Of<ICharacter>(x => x.Id == 53 && x.IsPrimaryInstance && x.Gameworld == w.Game);
		QuestionnaireHistory.Record(w.App, actor, DateTime.UtcNow);
		w.Database.Context.SaveChanges();
		object value = null!;
		prog.Setup(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>())).Returns(true);
		QuestionnaireHistory.Deliver(actor, true);
		QuestionnaireHistory.Deliver(actor, true);
		prog.Verify(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>()), Times.Once);
		var row = w.Database.Context.CharacterQuestionnaireHistories.Single();
		Assert.AreEqual("complete", QuestionnaireStore.Read<Dictionary<string, string>>(row.Delivery)["question/42/prog/0/27"]);
		row.Delivery = """{"question/42/prog/0/27":"started"}""";
		w.Database.Context.SaveChanges();
		QuestionnaireHistory.Deliver(actor, true);
		prog.Verify(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>()), Times.Once);
	}

	[TestMethod]
	public void ReopeningAnEarlierDecision_ReusesUnaffectedStepsButWaitsForFollowUp()
	{
		var a = Book(1);
		var b = Book(2);
		var c = Book(3);
		a.Items.Add(Choice(1));
		a.Items[0].Options[1].FollowUp = "New outcome";
		b.Items.Add(Choice(2));
		c.Items.Add(Choice(3));
		c.Items[0].AvailabilityProgId = 1;
		using var w = new World(a, b, c);
		object value = null!;
		w.Fixture.Eligibility.Setup(x => x.ExecuteWithStatus(out value, It.IsAny<object[]>()))
			.Returns(new CheckFilter((out object result, object[] args) =>
			{
				result = ((IChargen)args[0]).QuestionResponses.Any(x => x.QuestionId == 1 && x.AnswerNames.Contains("A2"));
				return true;
			}));
		foreach (var command in new[] { "go", "1", "yes", "yes", "1", "yes", "yes" })
			w.App.HandleCommand(command);
		Assert.IsTrue(w.App.Done(ChargenStepKey.For(c.Id)));
		w.App.OpenBook(a);
		w.App.HandleCommand("edit 1");
		StringAssert.Contains(w.App.HandleCommand("2"), c.Name);
		StringAssert.Contains(w.App.HandleCommand("yes"), "New outcome");
		Assert.IsFalse(w.App.Done(ChargenStepKey.For(a.Id)));
		Assert.IsFalse(w.App.CanOpen(ChargenRoute.For(w.Game), ChargenStepKey.For(b.Id), out _));
		var resumed = w.Resume();
		StringAssert.Contains(resumed.Display(), "New outcome");
		resumed.HandleCommand("");
		StringAssert.Contains(resumed.HandleCommand("yes"), "Prompt 3");
		Assert.IsTrue(resumed.Done(ChargenStepKey.For(b.Id)));
		Assert.AreEqual("A1", resumed.Progress.Find(2)!.AnswerNames.Single());
	}

	private sealed class ApplicationTypeBoard(IFuturemud world) : SpecialApplicationScreenStoryboard(world,
		new MudSharp.Models.ChargenScreenStoryboard
		{
			StageDefinition = "<Definition><Blurb>Choose one.</Blurb><AutomaticallyDoShortApplicationForAccountFirst>false</AutomaticallyDoShortApplicationForAccountFirst></Definition>"
		});

	[TestMethod]
	public void InvalidApplicationType_CannotUnlockDependentQuestionnaire()
	{
		var book = Book(1, SpecialApplication);
		book.Before = false;
		book.Items.Add(Choice(1));
		using var w = new World(book);
		w.Map[SpecialApplication] = new ApplicationTypeBoard(w.Game);
		w.Storyboard.SetupGet(x => x.DefaultOrder).Returns([Welcome, SpecialApplication, Submit]);
		w.Storyboard.SetupGet(x => x.DefaultNextStage).Returns(new Dictionary<ChargenStage, ChargenStage>
			{ [Welcome] = SpecialApplication, [SpecialApplication] = Submit });
		w.App.HandleCommand("go");
		StringAssert.Contains(w.App.HandleCommand("invalid"), "valid choices");
		Assert.AreEqual(SpecialApplication, w.App.Stage);
		Assert.IsFalse(w.App.CanOpen(ChargenRoute.For(w.Game), ChargenStepKey.For(1), out _));
		StringAssert.Contains(w.App.HandleCommand("normal"), "Prompt 1");
	}

	[TestMethod]
	public void DiscordOptions_SpecificSavedInstanceShowsOnlyEligibleChoices()
	{
		var first = Book(1);
		var later = Book(2);
		var q = Choice(2);
		q.Options[0].AvailabilityProgId = 1;
		q.Options[1].FollowUp = "Private outcome";
		q.Options[1].Description = "Private details";
		later.Items.Add(q);
		using var w = new World(first, later);
		object result = false;
		w.Fixture.Eligibility.Setup(x => x.ExecuteWithStatus(out result, It.IsAny<object[]>())).Returns(true);
		w.App.HandleCommand("go");
		w.App.HandleCommand("quit");
		var report = MudSharp.Discord.DiscordRemoteService.QuestionnaireOptions(w.App);
		Assert.IsNotNull(report);
		StringAssert.Contains(report, later.Name);
		StringAssert.Contains(report, "Choice 2");
		Assert.IsFalse(report.Contains("Choice 1"));
		Assert.IsFalse(report.Contains("Private"));
		Assert.AreEqual(0, w.App.QuestionResponses.Count);
		w.App.HandleCommand("yes");
		var draft = w.Resume();
		draft.HandleCommand("1");
		draft.HandleCommand("yes");
		var after = MudSharp.Discord.DiscordRemoteService.QuestionnaireOptions(draft);
		Assert.IsNotNull(after);
		StringAssert.Contains(after, "read the outcome");
		Assert.IsFalse(after.Contains("Private"));
		Assert.IsTrue(draft.Progress.Responses.Single().AwaitingFollowUp);
	}

	[TestMethod]
	public void ApprovalValidation_RechecksCombinedAwardsAndBothRegisterViews()
	{
		using var w = new World();
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Id).Returns(7);
		w.Fixture.World.SetupGet(x => x.Currencies).Returns(F.Repository<ICurrency>([currency.Object]));
		var issued = true;
		var invalid = false;
		currency.Setup(x => x.FindCoinsForAmount(4, out issued)).Returns(new Dictionary<ICoin, int> { [Mock.Of<ICoin>()] = 1 });
		currency.Setup(x => x.FindCoinsForAmount(8, out invalid)).Returns([]);
		var role = new Mock<IChargenRole>();
		role.SetupGet(x => x.StartingCurrency).Returns(new Dictionary<ICurrency, decimal> { [currency.Object] = 4 });
		w.App.SelectedRoles.Add(role.Object);
		var register = new Mock<IVariableRegister>();
		w.Fixture.World.SetupGet(x => x.VariableRegister).Returns(register.Object);
		register.Setup(x => x.GetType(ProgVariableTypes.Character, "Score")).Returns(ProgVariableTypes.Number);
		register.Setup(x => x.GetDefaultValue(ProgVariableTypes.Character, "Score")).Returns(new NumberVariable(decimal.MaxValue));
		w.App.Progress.Put(new() { QuestionId = 1, Benefits =
			[new(ChargenBenefitType.Currency, 7, 4),
			new(ChargenBenefitType.Register, Register: "Score", Operation: "set", Value: "0", Temporary: true),
			new(ChargenBenefitType.Register, Register: "Score", Operation: "add", Value: "1")] });
		var problems = w.App.QuestionProblems();
		Assert.IsTrue(problems.Any(x => x.Contains("combined starting allowance")));
		Assert.IsTrue(problems.Any(x => x.Contains("Score")));
		w.App.SelectedRoles.Clear();
		register.Setup(x => x.GetDefaultValue(ProgVariableTypes.Character, "Score")).Returns(new NumberVariable(1));
		Assert.AreEqual(0, w.App.QuestionProblems().Count);
	}

	[TestMethod]
	public void OutfitGrant_WaitsForEntryAndMaterialisesOnceAcrossLogins()
	{
		using var w = new World();
		var outfit = new Mock<IOutfitTemplate>();
		outfit.SetupGet(x => x.Id).Returns(88);
		outfit.SetupGet(x => x.ValidationWarnings).Returns([]);
		w.Fixture.World.SetupGet(x => x.OutfitTemplates).Returns(F.Repository<IOutfitTemplate>([outfit.Object]));
		w.App.Progress.Put(new() { QuestionId = 9, Benefits = [new(ChargenBenefitType.Outfit, 88)] });
		var actor = Mock.Of<ICharacter>(x => x.Id == 55 && x.IsPrimaryInstance && x.Gameworld == w.Game);
		outfit.Setup(x => x.Materialise(actor, null, null)).Returns(Mock.Of<IOutfit>());
		w.App.ProjectBenefits();
		Assert.AreEqual(0, w.App.QuestionProblems().Count);
		QuestionnaireHistory.Record(w.App, actor, DateTime.UtcNow);
		w.Database.Context.SaveChanges();
		QuestionnaireHistory.Deliver(actor, false);
		outfit.Verify(x => x.Materialise(actor, null, null), Times.Never);
		QuestionnaireHistory.Deliver(actor, true);
		QuestionnaireHistory.Deliver(actor, true);
		outfit.Verify(x => x.Materialise(actor, null, null), Times.Once);
	}

	[TestMethod]
	public void SubmissionReviewStamp_ChangesWhenTheLastQuestionnaireIsDisabled()
	{
		var book = Book(1);
		book.Items.Add(Choice(1));
		using var w = new World(book);
		foreach (var command in new[] { "go", "1", "yes", "yes" }) w.App.HandleCommand(command);
		var seen = w.App.QuestionReviewStamp();
		Assert.IsTrue(seen.Length > 0);
		w.App.ReconcileQuestions();
		Assert.AreEqual(seen, w.App.QuestionReviewStamp());
		book.Enabled = false;
		w.App.ReconcileQuestions();
		Assert.AreEqual(0, w.App.QuestionResponses.Count);
		Assert.AreNotEqual(seen, w.App.QuestionReviewStamp());
	}

	[TestMethod]
	public void DraftPreview_EvaluatesAtConfiguredPositionAndExcludesLaterAnswers()
	{
		var draft = Book(1);
		draft.Enabled = false;
		var target = Choice(1);
		target.Enabled = false;
		target.AvailabilityProgId = 1;
		draft.Items.Add(target);
		draft.Items.Add(Choice(2));
		var live = Book(2);
		live.Items.Add(Choice(3));
		using var w = new World(draft, live);
		w.App.Progress.Put(new() { QuestionnaireId = draft.Id, QuestionId = 2 });
		w.App.Progress.Put(new() { QuestionnaireId = live.Id, QuestionId = 3 });
		object result = null!;
		w.Fixture.Eligibility.Setup(x => x.ExecuteWithStatus(out result, It.IsAny<object[]>()))
			.Returns(new CheckFilter((out object value, object[] args) =>
			{
				value = ((IChargen)args[0]).QuestionResponses.Count == 0;
				return true;
			}));
		Assert.IsNotNull(w.App.Offer(draft, target));
		draft.Order = 10;
		Assert.IsNull(w.App.Offer(draft, target));
		Assert.IsFalse(draft.Enabled);
		Assert.IsFalse(target.Enabled);
		Assert.AreEqual(2, w.App.QuestionResponses.Count);
		Assert.AreEqual(live.Id, ChargenRoute.For(w.Game).OrderedBooks.Single().Id);
	}

	[TestMethod]
	[DataRow(false, true, true)]
	[DataRow(true, true, false)]
	[DataRow(false, false, false)]
	public void LosingAnAnswerRole_OnlyReopensRequiredAvailableChoices(bool optional, bool available, bool needsReview)
	{
		var book = Book(1, SelectRole);
		var q = Choice(1);
		q.Options[0].Grants.Add(new(ChargenBenefitType.Role, 10));
		book.Items.Add(q);
		using var w = new World(book);
		w.Storyboard.SetupGet(x => x.DefaultOrder).Returns([Welcome, SelectRole, SelectNotes, Submit]);
		w.Storyboard.SetupGet(x => x.DefaultNextStage).Returns(new Dictionary<ChargenStage, ChargenStage>
			{ [Welcome] = SelectRole, [SelectRole] = SelectNotes, [SelectNotes] = Submit });
		var profession = new Mock<IChargenRole>();
		profession.SetupGet(x => x.Id).Returns(10);
		profession.SetupGet(x => x.RoleType).Returns(ChargenRoleType.Profession);
		profession.SetupGet(x => x.Name).Returns("Wayfarer");
		profession.Setup(x => x.ChargenAvailable(w.App)).Returns(true);
		var family = new Mock<IChargenRole>();
		family.SetupGet(x => x.Id).Returns(11);
		family.SetupGet(x => x.RoleType).Returns(ChargenRoleType.Family);
		family.SetupGet(x => x.Name).Returns("Rossi");
		family.Setup(x => x.ChargenAvailable(w.App)).Returns(true);
		w.Fixture.World.SetupGet(x => x.Roles).Returns(F.Repository<IChargenRole>([profession.Object, family.Object]));
		w.Fixture.World.SetupGet(x => x.ChargenResources).Returns(F.Repository<IChargenResource>([]));
		foreach (var command in new[] { "go", "1", "yes", "yes", "go" }) w.App.HandleCommand(command);
		Assert.IsTrue(w.App.CompletedStages.Contains(SelectRole));
		w.App.SelectedRoles.Add(family.Object);
		w.Map[SelectRole] = new RolePickerScreenStoryboard(w.Game, new MudSharp.Models.ChargenScreenStoryboard
		{
			StageDefinition = $"<Screen><IntroductionBlurb>Choose.</IntroductionBlurb><RoleTypes><RoleType Type='Profession' Name='Profession' CanSelectNone='{optional}'>Choose a profession.</RoleType></RoleTypes></Screen>"
		});
		profession.Setup(x => x.ChargenAvailable(w.App)).Returns(available);
		w.App.OpenBook(book);
		w.App.HandleCommand("edit 1");
		w.App.HandleCommand("2");
		w.App.HandleCommand("yes");
		Assert.AreSame(family.Object, w.App.SelectedRoles.Single());
		Assert.AreEqual(needsReview, w.App.Progress.Reviews.Contains(SelectRole));
		Assert.AreEqual(!needsReview, w.App.CompletedStages.Contains(SelectRole));
		if (!needsReview) return;
		StringAssert.Contains(w.App.HandleCommand("yes"), "Role Selection");
		Assert.AreSame(family.Object, w.App.SelectedRoles.Single());
		StringAssert.Contains(w.App.HandleCommand("continue"), profession.Object.Name);
	}

	[TestMethod]
	public void SkillFloorAndSignedAdjustments_ApplyOnceAndLeaveAbsentSkillAbsent()
	{
		using var w = new World();
		w.App.Progress.Put(new() { QuestionId = 1, Benefits =
			[new(ChargenBenefitType.Skill, 1, 12), new(ChargenBenefitType.AdjustSkill, 1, -2),
			new(ChargenBenefitType.AdjustSkill, 2, 4)] });
		w.App.ProjectBenefits();
		Assert.AreEqual(10.0, w.App.TraitValue(w.Fixture.Skills[0]));
		Assert.AreEqual(0.0, w.App.TraitValue(w.Fixture.Skills[1]));
		w.App.ProjectBenefits();
		Assert.AreEqual(10.0, w.App.TraitValue(w.Fixture.Skills[0]));
		Assert.AreEqual(13.0, w.App.AdjustSkill(w.Fixture.Skills[0], 15));
		w.App.Progress.Responses.Clear();
		w.App.ProjectBenefits();
		Assert.AreEqual(0.0, w.App.TraitValue(w.Fixture.Skills[0]));
	}
}
