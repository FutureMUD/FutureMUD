#nullable enable
using MudSharp.Editor;

namespace MudSharp.CharacterCreation.Screens;

internal sealed class ChargenQuestionsScreen : IChargenScreen
{
	private readonly Chargen _app;
	private readonly ChargenQuestionsStoryboard _book;
	private readonly string _stamp;
	private QuestionOffer? _offer;
	private ChargenQuestionResponse? _candidate;
	private bool _intro;
	private bool _editing;
	private string _notice = "";
	private readonly List<ChargenAnswer> _picks = [];
	private IEnumerable<ChargenQuestionResponse> Answers =>
		_app.Progress.Responses.Where(x => x.QuestionnaireId == _book.Id);
	private ChargenQuestionResponse? Outcome => Answers.FirstOrDefault(x => x.AwaitingFollowUp);
	internal long CurrentQuestion => Outcome?.QuestionId ?? _offer?.Question.Id ?? 0;
	private int Width => _app.Account.InnerLineFormatLength;

	public ChargenQuestionsScreen(Chargen app, ChargenQuestionsStoryboard book, bool review = false)
	{
		_app = app;
		_book = book;
		_stamp = ChargenQuestionnaireProgress.Stamp(book);
		Next();
		_intro = _offer != null && !Answers.Any() && !string.IsNullOrWhiteSpace(book.Introduction);
		if (review) State = ChargenScreenState.Incomplete;
	}

	public ChargenStage AssociatedStage => ChargenStage.ChargenQuestions;
	public IChargenScreen NextScreen => _app.NextRouteScreen(ChargenStepKey.For(_book.Id))!;
	public ChargenScreenState State { get; private set; }

	private void Next()
	{
		_candidate = null;
		_picks.Clear();
		_editing = false;
		_offer = null;
		if (Outcome != null) return;
		foreach (var question in _book.OrderedQuestions())
		{
			if (_app.Progress.Find(question.Id) != null) continue;
			_offer = _app.Offer(_book, question);
			if (_offer != null) return;
		}
		if (!Answers.Any() || !_book.ShowSummary && string.IsNullOrWhiteSpace(_book.Completion))
			State = ChargenScreenState.Complete;
	}

	public string Display()
	{
		if (State == ChargenScreenState.Complete) return "";
		var sb = new StringBuilder();
		sb.AppendLine(_book.Name.GetLineWithTitle(Width, _app.Account.UseUnicode, Telnet.Cyan, Telnet.BoldYellow));
		if (_notice.Length > 0) sb.AppendLine(_notice.ColourError());
		if (_intro) return sb.AppendLine(_book.Introduction.SubstituteANSIColour().Wrap(Width))
			.Append("Press ENTER to continue.".ColourCommand()).ToString();
		if (Outcome is { } result) return sb.AppendLine(result.FollowUp.SubstituteANSIColour().Wrap(Width))
			.Append("Press ENTER to continue.".ColourCommand()).ToString();

		if (_offer == null)
		{
			if (!Answers.Any()) sb.AppendLine("There are no applicable questions.");
			if (!string.IsNullOrWhiteSpace(_book.Completion)) sb.AppendLine(_book.Completion.SubstituteANSIColour().Wrap(Width));
			if (_book.ShowSummary || _book.AllowReview)
			{
				var i = 0;
				foreach (var response in Answers)
				{
					sb.AppendLine($"{(++i).ToString(_app.Account)}. {response.Prompt.SubstituteANSIColour()}".Wrap(Width));
					sb.AppendLine(response.Describe(_app.Account).Wrap(Width, "   "));
					AppendBenefits(sb, response);
				}
			}
			return sb.Append((_book.AllowReview && Answers.Any()
				? "Type yes to finish or edit <number> to change an answer." : "Type yes to finish.").ColourCommand()).ToString();
		}

		var question = _offer.Question;
		sb.AppendLine(question.Prompt.SubstituteANSIColour().Wrap(Width));
		if (_candidate != null)
		{
			sb.AppendLine();
			sb.AppendLine(_candidate.Describe(_app.Account, true).Wrap(Width));
			AppendBenefits(sb, _candidate);
			if (_editing && _app.DescribeChange(_book, _candidate) is { Length: > 0 } changes)
				sb.AppendLine(changes.ColourError().Wrap(Width));
			return sb.Append("Confirm this answer? [Yes/No]".ColourCommand()).ToString();
		}

		var bounds = question.Minimum == question.Maximum ? $"exactly {question.Minimum.ToString(_app.Account)}"
			: $"{question.Minimum.ToString(_app.Account)} to {question.Maximum.ToString(_app.Account)}";
		switch (question.Type)
		{
			case ChargenQuestionType.Text:
				sb.AppendLine($"Type write to use the editor ({bounds} characters).".ColourCommand());
				break;
			case ChargenQuestionType.Numeric:
				sb.AppendLine($"Enter a number from {bounds} in steps of {question.Increment.ToString(_app.Account)}.".ColourCommand());
				break;
			default:
				var index = 0;
				foreach (var option in _offer.Options)
				{
					var rank = _picks.IndexOf(option);
					var marker = rank < 0 ? "" : question.Type == ChargenQuestionType.Ranked
						? $" [{(rank + 1).ToString(_app.Account)}]" : " [selected]";
					sb.AppendLine($"{(++index).ToString(_app.Account)}. {option.Name.ColourName()}{marker} — {option.Tagline.SubstituteANSIColour()}".Wrap(Width));
				}
				sb.AppendLine((question.Type switch
				{
					ChargenQuestionType.Single => "Choose by number or name.",
					ChargenQuestionType.Ranked => $"Rank {bounds} options in preference order. Select again to remove. Type done to confirm.",
					_ => $"Select {bounds} options. Select again to remove. Type done to confirm."
				}).ColourCommand());
				sb.AppendLine("Use info <answer> for details.".ColourCommand());
				break;
		}
		if (_editing) sb.AppendLine("Type cancel to keep your existing answer.".ColourCommand());
		return sb.ToString();
	}

	private void AppendBenefits(StringBuilder sb, ChargenQuestionResponse response)
	{
		foreach (var benefit in response.Benefits.Where(x => x.Visible ?? response.ShowBenefits))
			sb.AppendLine(ChargenBenefitResolver.Display(benefit, _app.Gameworld, _app.Account).ColourValue().Wrap(Width, "   "));
	}

	private ChargenAnswer? Resolve(string input) => int.TryParse(input, out var n)
		? _offer!.Options.ElementAtOrDefault(n - 1) : _offer!.Options.Find(x => x.Name.EqualTo(input));

	public string HandleCommand(string command)
	{
		_notice = "";
		var route = ChargenRoute.For(_app.Gameworld);
		var key = ChargenStepKey.For(_book.Id);
		if (route.Errors.Count > 0 || !route.Books.TryGetValue(_book.Id, out var live) ||
		    _stamp != ChargenQuestionnaireProgress.Stamp(live) || !_app.CanOpen(route, key, out _) ||
		    route.OrderedBooks.TakeWhile(x => x.Id != _book.Id).Any(x =>
			    _app.Progress.Completed.GetValueOrDefault(x.Id) != ChargenQuestionnaireProgress.Stamp(x)))
		{
			_app.ReconcileQuestions();
			_app.ResumeMenu();
			return "The questionnaire has changed. Please review your application.\n" + _app.Display();
		}
		var input = command.Trim();
		if (_intro || Outcome != null)
		{
			if (input.Length != 0 && !input.EqualTo("continue")) return Display();
			if (_intro) _intro = false;
			else
			{
				Outcome!.AwaitingFollowUp = false;
				Next();
				_app.SaveQuestionsNow();
			}
			return Display();
		}
		var args = new StringStack(input);
		var verb = args.PopForSwitch();
		if (_offer == null)
		{
			if (verb is "yes" or "done" or "continue")
			{
				State = ChargenScreenState.Complete;
				return "";
			}
			if (_book.AllowReview && verb == "edit" && int.TryParse(args.SafeRemainingArgument, out var n)
			    && Answers.ElementAtOrDefault(n - 1) is { } old)
			{
				_offer = _app.Offer(_book, _book.Items.Single(x => x.Id == old.QuestionId));
				_editing = _offer != null;
			}
			return Display();
		}
		if (_editing && verb == "cancel")
		{
			Next();
			State = ChargenScreenState.Incomplete;
			return Display();
		}
		if (_candidate != null)
		{
			if (verb == "yes") return Confirm();
			if (verb == "no") _candidate = null;
			return Display();
		}

		var q = _offer.Question;
		switch (q.Type)
		{
			case ChargenQuestionType.Text:
				if (verb != "write") return Display();
				_app.SetEditor(new EditorController(_app.Menu, null, PostText, null, EditorOptions.DenyCancel));
				return "Enter your response. Finish with @ on an empty line.";
			case ChargenQuestionType.Numeric:
				if (!decimal.TryParse(input, System.Globalization.NumberStyles.Number, _app.Account, out var number) ||
				    !_offer.ValidNumber(number)) return "That is not a valid value.\n" + Display();
				_candidate = ChargenQuestionResponse.Capture(_app.Gameworld, _book, q, _offer.Ranges(number), number: number);
				return Display();
		}

		if (verb == "info") return Resolve(args.SafeRemainingArgument)?.Description.SubstituteANSIColour().Wrap(Width) ??
			"No such answer.";
		if (q.Type != ChargenQuestionType.Single && verb == "done")
		{
			if (_picks.Count < q.Minimum) return "You need to make more selections.";
			var choices = q.Type == ChargenQuestionType.Ranked ? _picks : _offer.Options.Where(_picks.Contains).ToList();
			_candidate = ChargenQuestionResponse.Capture(_app.Gameworld, _book, q, choices);
			return Display();
		}
		var answer = Resolve(new StringStack(input).SafeRemainingArgument);
		if (answer == null) return "Choose an available answer.\n" + Display();
		if (q.Type == ChargenQuestionType.Single)
			_candidate = ChargenQuestionResponse.Capture(_app.Gameworld, _book, q, [answer]);
		else if (!_picks.Remove(answer))
		{
			if (_picks.Count >= q.Maximum) return "Remove another choice first.";
			_picks.Add(answer);
		}
		return Display();
	}

	private void PostText(string text, IOutputHandler handler, object[] args)
	{
		var q = _offer!.Question;
		text = text.Trim();
		if (text.Length < q.Minimum || text.Length > q.Maximum) _notice = "The response length is outside the permitted range.";
		else _candidate = ChargenQuestionResponse.Capture(_app.Gameworld, _book, q, [], text);
	}

	private string Confirm()
	{
		var current = _app.Offer(_book, _offer!.Question);
		if (!_candidate!.ProgramsCurrent(_app.Gameworld))
		{
			_candidate = null;
			return "This answer's outcome has changed or needs staff attention. Choose again or contact staff.\n" + Display();
		}
		if (current == null || !current.Accepts(_candidate))
		{
			_app.ReconcileQuestions();
			Next();
			return "Those options are no longer available.\n" + Display();
		}
		var response = _candidate!;
		var existing = _app.Progress.Find(response.QuestionId);
		if (existing != null && existing.Text == response.Text && existing.Number == response.Number &&
			existing.Choices.Select(x => x.Id).SequenceEqual(response.Choices.Select(x => x.Id)) &&
			existing.Programs.SequenceEqual(response.Programs))
		{
			Next();
			return Display();
		}
		// A confirmed edit can leave every remaining choice valid. Replay the
		// existing completions and invalidate only those which no longer qualify.
		if (existing == null) _app.Progress.Completed.Remove(_book.Id);
		_app.Progress.Put(response);
		response.AwaitingFollowUp = response.FollowUp.Length > 0;
		_app.ReconcileQuestions();
		_app.ReviewConsumers(_book);
		Next();
		_app.SaveQuestionsNow();
		return Display();
	}
}
