#nullable enable
using System.Text.Json;
using MudSharp.Accounts;
using MudSharp.CharacterCreation.Screens;
using static MudSharp.CharacterCreation.ChargenStage;

namespace MudSharp.CharacterCreation;

public partial class Chargen
{
	internal ChargenQuestionnaireProgress Progress { get; private set; } = new();
	public IReadOnlyList<IChargenQuestionResponse> QuestionResponses => Progress.Responses;
	internal bool HasQuestionnaires => Gameworld.ChargenQuestionnaires?.Any(x => x.Enabled && !x.Retired) == true;
	private ChargenStepKey Step => new(Stage, Stage == ChargenQuestions ? Progress.Current : 0);
	internal bool Done(ChargenStepKey step) => step.QuestionnaireId == 0
		? _completedStages.Contains(step.Stage)
		: Progress.Completed.ContainsKey(step.QuestionnaireId) &&
		  !Progress.Responses.Any(x => x.QuestionnaireId == step.QuestionnaireId && x.AwaitingFollowUp);

	// Compare the exact outcomes displayed to the player with the revalidated
	// draft at confirmation. A filter can drop an answer without leaving any
	// unanswered questions, for example when a whole questionnaire is disabled.
	internal string QuestionReviewStamp() => Progress.Completed.Count == 0 && Progress.Responses.Count == 0
		? "" : JsonSerializer.Serialize(new { Progress.Completed, Progress.Responses });

	private XElement? SaveQuestions()
	{
		Progress.CurrentQuestion = CurrentScreen is ChargenQuestionsScreen screen && Progress.Current != 0 ? screen.CurrentQuestion : 0;
		return Progress.Current == 0 && Progress.Responses.Count == 0 &&
			Progress.Completed.Count == 0 && Progress.Reviews.Count == 0 && Progress.Pending.Count == 0 ? null :
			new XElement("Questionnaires", JsonSerializer.Serialize(Progress));
	}

	private void LoadQuestions(XElement root)
	{
		if (root.Element("Questionnaires") is { } data)
		{
			Progress = QuestionnaireStore.Read<ChargenQuestionnaireProgress>(data.Value);
			ProjectBenefits();
		}
		if (State == ChargenState.InProgress && !_skillEvaluationContext) ReconcileQuestions();
	}

	internal void SaveQuestionsNow()
	{
		RecalculateCurrentCosts();
		Save();
	}

	internal void InvalidateQuestions(ChargenStage changed)
	{
		if (!HasQuestionnaires) return;
		var route = ChargenRoute.For(Gameworld);
		foreach (var step in route.Steps.SkipWhile(x => x.Stage != changed).Where(x => x.QuestionnaireId > 0))
			Progress.Invalidate(step.QuestionnaireId);
		ProjectBenefits();
	}

	internal bool CanOpen(ChargenRoute route, ChargenStepKey step, out string error)
	{
		var missing = route.Required(step).Where(x => !Done(x)).ToList();
		error = missing.Count == 0 ? "" : $"First complete {missing.Select(route.Label).ListToString()}.";
		return missing.Count == 0;
	}

	internal IChargenScreen? NextRouteScreen(ChargenStepKey current)
	{
		var route = ChargenRoute.For(Gameworld);
		var index = route.Steps.IndexOf(current);
		if (index < 0 || route.Errors.Count > 0) return null;
		foreach (var step in route.Steps.Skip(index + 1).Where(x => !Done(x)))
			return step.QuestionnaireId == 0 ? Gameworld.ChargenStoryboard.StageScreenMap[step.Stage].GetScreen(this) :
				new ChargenQuestionsScreen(this, route.Books[step.QuestionnaireId]);
		return null;
	}

	private void RestoreScreen()
	{
		if (Stage == ChargenQuestions)
		{
			var route = ChargenRoute.For(Gameworld);
			if (route.Books.TryGetValue(Progress.Current, out var book) &&
			    route.Errors.Count == 0 && CanOpen(route, Step, out _))
			{
				CurrentScreen = new ChargenQuestionsScreen(this, book);
				return;
			}
			Stage = ChargenStage.Menu;
			Progress.Current = 0;
		}
		CurrentScreen = Gameworld.ChargenStoryboard.StageScreenMap[Stage].GetScreen(this);
	}

	internal string OpenBook(ChargenQuestionsStoryboard book)
	{
		var route = ChargenRoute.For(Gameworld);
		if (route.Errors.Count > 0) return "The questionnaire route needs staff attention.".ColourError();
		ReconcileQuestions();
		if (!CanOpen(route, ChargenStepKey.For(book.Id), out var error)) return error;
		Stage = ChargenQuestions;
		Progress.Current = book.Id;
		CurrentScreen = new ChargenQuestionsScreen(this, book, true);
		return CurrentScreen.Display();
	}

	internal void ResumeMenu()
	{
		Progress.Current = 0;
		SetStage(ChargenStage.Menu);
	}

	internal void ReviewConsumers(ChargenQuestionsStoryboard book)
	{
		foreach (var stage in book.Consumers)
		{
			if (stage == Submit || !_completedStages.Contains(stage)) continue;
			// Skills have a non-destructive validator which can retain valid claims.
			if (stage == SelectSkills)
			{
				if (!SkillClaims.Initialised)
					_ = new SkillGroupResolver(this, FreeSkillsProgForStoryboard(Gameworld.ChargenStoryboard.StageScreenMap[stage]));
				if (RevalidateSkillGroups()) continue;
			}
			Progress.Reviews.Add(stage);
			_completedStages.Remove(stage);
		}
	}

	private bool QuestionsReady()
	{
		if (_skillEvaluationContext || State != ChargenState.InProgress) return true;
		if (!HasQuestionnaires && Progress.Responses.Count == 0 && Progress.Completed.Count == 0 &&
		    Progress.Pending.Count == 0 && Progress.Reviews.Count == 0) return true;
		ReconcileQuestions();
		RecalculateCurrentCosts();
		var route = ChargenRoute.For(Gameworld);
		return route.Errors.Count == 0 && route.OrderedBooks.All(x => Progress.Completed.ContainsKey(x.Id)) &&
			(!HasSkillGrants || !route.Steps.Contains(new(SelectSkills)) || _completedStages.Contains(SelectSkills)) &&
			Progress.Responses.All(x => !x.AwaitingFollowUp) && Progress.Pending.Count == 0 &&
			Progress.Reviews.Count == 0 && QuestionProblems().Count == 0;
	}

	internal string QuestionnaireBlocker()
	{
		if (Progress.Reviews.Count > 0)
			return $"Review {Progress.Reviews.Select(x => x.Describe()).ListToString()} after changing your answers.";
		if (!HasQuestionnaires) return "";
		var route = ChargenRoute.For(Gameworld);
		if (route.Errors.Count > 0) return "The questionnaire route needs staff attention.";
		var unfinished = route.OrderedBooks.FirstOrDefault(x => !Done(ChargenStepKey.For(x.Id)));
		if (unfinished != null) return $"Finish {($"questions {unfinished.Name}").ColourCommand()} before submitting.";
		if (HasSkillGrants && route.Steps.Contains(new(SelectSkills)) && !_completedStages.Contains(SelectSkills))
			return "Complete the skills screen before submitting, even if you have already received some skills.";
		if (QuestionProblems().Count > 0)
			return "An answer conflicts with your application or needs staff attention. Review your answers or contact staff.";
		return "";
	}

	private void AdvanceRoute()
	{
		var route = ChargenRoute.For(Gameworld);
		var start = route.Steps.IndexOf(Step);
		if (start < 0 || route.Errors.Count > 0)
		{
			ResumeMenu();
			return;
		}
		for (var i = start; i < route.Steps.Count; i++)
		{
			var step = route.Steps[i];
			if (i == start || CurrentScreen.State == ChargenScreenState.Complete && Step == step)
			{
				if (step.QuestionnaireId != 0)
				{
					Progress.Completed[step.QuestionnaireId] =
						ChargenQuestionnaireProgress.Stamp(route.Books[step.QuestionnaireId]);
				}
				else
				{
					_completedStages.Add(step.Stage);
					Progress.Reviews.Remove(step.Stage);
				}
			}
			ReconcileQuestions();
			if (step.QuestionnaireId > 0 && !Done(step)) break;
			while (i + 1 < route.Steps.Count && Done(route.Steps[i + 1])) i++;
			if (i + 1 == route.Steps.Count) break;
			var next = route.Steps[i + 1];
			if (!CanOpen(route, next, out _)) break;
			Stage = next.Stage;
			Progress.Current = next.QuestionnaireId;
			RestoreScreen();
			if (CurrentScreen.State != ChargenScreenState.Complete)
			{
				SaveQuestionsNow();
				return;
			}
		}
		ResumeMenu();
		Save();
	}

	// Replay into local collections first. A preview and a cancelled edit must never
	// change live answers, eligibility, costs, skill ownership or completion.
	private ChargenQuestionnaireProgress Replay(ChargenRoute route, ChargenQuestionResponse? proposed = null)
	{
		var candidates = Progress.Responses.Concat(Progress.Pending).DistinctBy(x => x.QuestionId)
			.ToDictionary(x => x.QuestionId);
		if (proposed != null) candidates[proposed.QuestionId] = proposed;
		var touched = candidates.Values.Select(x => x.QuestionnaireId).ToHashSet();
		var result = new ChargenQuestionnaireProgress();
		var waiting = route.Errors.Count != 0;
		var beforeSkills = route.Steps.TakeWhile(x => x.Stage != SelectSkills).ToHashSet();
		foreach (var book in route.OrderedBooks)
		{
			var key = ChargenStepKey.For(book.Id);
			var stamp = ChargenQuestionnaireProgress.Stamp(book);
			var finished = Progress.Completed.GetValueOrDefault(book.Id) == stamp;
			// Don't run filters on an empty, unvisited questionnaire while the
			// ordinary inputs that precede it may still be missing. A required
			// review retains its inputs, so the answer that triggered it (e.g. a
			// language after Accents) remains available during the revisit.
			if (!finished && !touched.Contains(book.Id) ||
			    route.Required(key).Any(x => x.QuestionnaireId == 0 ? !Done(x) && !Progress.Reviews.Contains(x.Stage) : !result.Completed.ContainsKey(x.QuestionnaireId)))
				waiting = true;
			foreach (var question in book.OrderedQuestions())
			{
				var saved = candidates.GetValueOrDefault(question.Id);
				if (saved?.QuestionnaireId != book.Id || saved.Revision != question.Revision ||
				    !saved.ProgramsCurrent(Gameworld)) saved = null;
				if (waiting)
				{
					if (saved != null) result.Pending.Add(saved);
					continue;
				}
				var offer = Offer(book, question, route, result.Responses);
				if (offer == null) continue;
				if (saved == null || !offer.Accepts(saved))
				{
					waiting = true;
					continue;
				}
				result.Responses.Add(saved.InQuestionnaire(book, !beforeSkills.Contains(key)));
			}
			if (!waiting && finished) result.Completed.Add(book.Id, stamp);
			else waiting = true;
		}
		return result;
	}

	internal string DescribeChange(ChargenQuestionsStoryboard book, ChargenQuestionResponse proposed)
	{
		var route = ChargenRoute.For(Gameworld);
		var preview = Replay(route, proposed);
		var changed = Progress.Responses.Where(x => preview.Find(x.QuestionId) == null)
			.Select(x => x.Prompt.SubstituteANSIColour()).ToList();
		var reviews = book.Consumers.Where(_completedStages.Contains).ToHashSet();
		if (RemovedQuestionRoles(preview).Any() && _completedStages.Contains(SelectRole))
			reviews.Add(SelectRole);
		var sb = new StringBuilder();
		if (changed.Count > 0) sb.AppendLine($"These answers will be rechecked or removed: {changed.ListToString()}");
		if (reviews.Count > 0) sb.AppendLine($"You may need to review {reviews.Select(x => x.Describe()).ListToString()}.");
		var reopened = route.OrderedBooks.Where(x => x.Id != book.Id &&
			Progress.Completed.ContainsKey(x.Id) && !preview.Completed.ContainsKey(x.Id)).Select(x => x.Name).ToList();
		if (reopened.Count > 0) sb.AppendLine($"You will need to revisit {reopened.ListToString()}.");
		return sb.ToString().TrimEnd();
	}

	internal void ReconcileQuestions()
	{
		if (_skillEvaluationContext || State != ChargenState.InProgress ||
		    !HasQuestionnaires && Progress.Completed.Count == 0 && Progress.Responses.Count == 0 && Progress.Pending.Count == 0) return;
		var route = ChargenRoute.For(Gameworld);
		var result = Replay(route);
		var lostRoles = RemovedQuestionRoles(result).ToList();
		var affected = Progress.Responses.Where(x => result.Find(x.QuestionId) == null &&
				!result.Pending.Any(y => y.QuestionId == x.QuestionId))
			.Select(x => x.QuestionnaireId).Distinct().ToList();
		Progress.Responses = result.Responses;
		Progress.Pending = result.Pending;
		Progress.Completed = result.Completed;
		ProjectBenefits();
		CheckLaterSelections(lostRoles);
		if (affected.Count > 0)
			foreach (var book in ChargenRoute.All(Gameworld).Where(x => affected.Contains(x.Id)))
				ReviewConsumers(book);
	}

	internal QuestionOffer? Offer(ChargenQuestionsStoryboard book, ChargenQuestion question, ChargenRoute? route = null,
		IEnumerable<ChargenQuestionResponse>? prefix = null)
	{
		if (question.AvailabilityProgId == null && question.Options.All(x => x.AvailabilityProgId == null))
			return QuestionOffer.Evaluate(question, this);
		route ??= book.Enabled && !book.Retired
			? ChargenRoute.For(Gameworld) : ChargenRoute.ForPreview(Gameworld, book);
		var previous = route.Steps.TakeWhile(x => x != ChargenStepKey.For(book.Id)).ToList();
		var earlier = previous.Select(x => x.Stage).ToHashSet();
		var ids = previous.Where(x => x.QuestionnaireId > 0)
			.SelectMany(x => route.Books[x.QuestionnaireId].OrderedQuestions())
			.Concat(book.OrderedQuestions().Where(x => x.Priority > question.Priority ||
				x.Priority == question.Priority && x.Id < question.Id))
			.Select(x => x.Id).ToHashSet();
		var view = DetachedContext(this, earlier.Contains(SelectSkills) ? SkillsAtSelection() : []);
		view.Progress = new() { Responses = prefix?.ToList() ?? Progress.Responses.Where(x => ids.Contains(x.QuestionId)).ToList() };
		view.Stage = ChargenQuestions;
		view._completedStages.UnionWith(earlier.Where(_completedStages.Contains));
		if (!earlier.Contains(SpecialApplication))
		{
			view.ApplicationType = ApplicationType.Normal;
			view.IsSpecialApplication = false;
		}
		view.SelectedRoles.RemoveAll(x => _answerRoles.Contains(x.Id) ||
			!earlier.Contains(x.RoleType == Roles.ChargenRoleType.StartingLocation ? SelectStartingLocation : SelectRole));
		view.SelectedKnowledges.RemoveAll(x => !earlier.Contains(SelectKnowledges) || _answerKnowledges.Contains(x.Id));
		view.SelectedMerits.RemoveAll(x => !earlier.Contains(SelectMerits) || _answerMerits.Contains(x.Id));
		if (!earlier.Contains(SelectAttributes)) view.SelectedAttributes.Clear();
		else foreach (var trait in view.SelectedAttributes) trait.Value = BaseAttribute(trait.Definition.Id, trait.Value);
		if (!earlier.Contains(SelectRace)) view.SelectedRace = null!;
		if (!earlier.Contains(SelectCulture)) view.SelectedCulture = null!;
		if (!earlier.Contains(SelectEthnicity)) view.SelectedEthnicity = null!;
		if (!earlier.Contains(SelectBirthday)) view.SelectedBirthday = null!;
		if (!earlier.Contains(SelectGender)) view.SelectedGender = default;
		if (!earlier.Contains(SelectName)) view.SelectedName = null!;
		if (!earlier.Contains(SelectHeight)) view.SelectedHeight = 0;
		if (!earlier.Contains(SelectWeight)) view.SelectedWeight = 0;
		if (!earlier.Contains(SelectNotes)) view.SelectedNotes.Clear();
		if (!earlier.Contains(SelectHandedness)) view.Handedness = default;
		if (!earlier.Contains(SelectCharacteristics)) view.SelectedCharacteristics.Clear();
		if (!earlier.Contains(SelectDescription))
		{
			view.SelectedSdesc = "";
			view.SelectedFullDesc = "";
			view.SelectedEntityDescriptionPatterns.Clear();
		}
		if (!earlier.Contains(SelectStartingLocation)) view.StartingLocation = null!;
		if (!earlier.Contains(SelectAccents)) { view.SelectedAccents.Clear(); view.SelectedNativeLanguage = null; }
		if (!earlier.Contains(SelectDisfigurements))
		{
			view.SelectedDisfigurements.Clear();
			view.SelectedProstheses.Clear();
			view.MissingBodyparts.Clear();
			view.SelectedTattoos.Clear();
			view.SelectedScars.Clear();
		}
		view.ProjectBenefits();
		return QuestionOffer.Evaluate(question, view);
	}
}
