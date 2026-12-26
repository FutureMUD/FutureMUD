using MudSharp.Editor;
using MudSharp.RPG.ScriptedEvents;
using MudSharp.Server;

namespace MudSharp.Menus;
#nullable enable
public class ScriptedEventMenu : CharacterLoginMenu
{
    public IScriptedEvent ScriptedEvent { get; }
    public bool FirstTime { get; }
    private readonly bool _returnToWorld;
    private readonly bool _characterAlreadyInitialized;
    private readonly HashSet<long> _deferredEventIds;
    private bool _awaitingDone;
    private IScriptedEventQuestion? _currentQuestion;
    private List<IScriptedEventMultipleChoiceQuestionAnswer> _visibleAnswers = [];
    private bool _blockedOnUncertainConsequence;
    private bool _pathAlreadyComplete;
    private bool _malformedPath;
    private bool _cancelledFreeText;
    private bool _eventFinished;

    public ScriptedEventMenu(ICharacter character, IScriptedEvent scriptedEvent, bool firstTime, bool returnToWorld = false, bool characterAlreadyInitialized = false, HashSet<long>? deferredEventIds = null) : base(character)
    {
        ScriptedEvent = scriptedEvent;
        FirstTime = firstTime;
        _returnToWorld = returnToWorld;
        _characterAlreadyInitialized = characterAlreadyInitialized;
        _deferredEventIds = deferredEventIds ?? [];
        _currentQuestion = FindNextQuestionFromStart();
    }

    private IScriptedEventQuestion? FindNextQuestionFromStart()
    {
        ScriptedEventQuestionPathResult result = ScriptedEventQuestionPath.FindFirstUnanswered(ScriptedEvent);
        _blockedOnUncertainConsequence = result.BlockedByUncertainConsequence;
        _pathAlreadyComplete = result.Complete;
        _malformedPath = result.Malformed;
        return result.Question;
    }

    private bool AdvanceToNextQuestion()
    {
        if (_currentQuestion is null)
        {
            return false;
        }

        ScriptedEventQuestionPathResult result = ScriptedEventQuestionPath.FindNextUnanswered(ScriptedEvent, _currentQuestion);
        _blockedOnUncertainConsequence = result.BlockedByUncertainConsequence;
        _pathAlreadyComplete = result.Complete;
        _malformedPath = result.Malformed;
        _currentQuestion = result.Question;
        return _currentQuestion is not null;
    }

    public string ShowMenuText()
    {
        StringBuilder sb = new();
        sb.AppendLine();
        sb.AppendLine($"Offline Event - {ScriptedEvent.Name}".GetLineWithTitle(Character, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        if (_currentQuestion is IScriptedEventMultipleChoiceQuestion multipleChoiceQuestion)
        {
            sb.AppendLine(multipleChoiceQuestion.Question.SubstituteANSIColour().Wrap(Character.InnerLineFormatLength));
			if (ScriptedEvent.BallotClosesUtc is { } closes)
			{
				sb.AppendLine($"Responses close {closes.GetLocalDateString(Character).ColourValue()}. Your selection is final. Use {"back".ColourCommand()} to decide later and {"events".ColourCommand()} to return.");
				sb.AppendLine("Ties favour the first listed of the leading options. If nobody expresses a preference, the caretaker response applies.");
			}
            _visibleAnswers = EligibleAnswers(multipleChoiceQuestion);
            if (_visibleAnswers.Count == 0)
            {
                return sb.AppendLine("No answers are currently available. Please contact staff.").ToString();
            }

            int index = 1;
            foreach (IScriptedEventMultipleChoiceQuestionAnswer answer in _visibleAnswers)
            {
                sb.AppendLine();
                sb.AppendLine($"Option #{index++.ToString("N0", Character)}".GetLineWithTitle(Character, Telnet.Cyan, Telnet.BoldWhite));
                sb.AppendLine();
                sb.AppendLine(answer.DescriptionBeforeChoice.SubstituteANSIColour().Wrap(Character.InnerLineFormatLength));
            }

            sb.AppendLine();
            sb.AppendLine("Enter the number of the option you would like to choose: ".ColourCommand());
            return sb.ToString();
        }

        if (_currentQuestion is IScriptedEventFreeTextQuestion freeTextQuestion)
        {
            sb.AppendLine(freeTextQuestion.Question.SubstituteANSIColour().Wrap(Character.InnerLineFormatLength));
            sb.AppendLine();
            sb.AppendLine("Enter your answer in the text editor below:\nYou are now entering an editor, use @ on a blank line to exit and *help to see help.\n".ColourCommand());
            return sb.ToString();
        }

        return sb.ToString();
    }

    private List<IScriptedEventMultipleChoiceQuestionAnswer> EligibleAnswers(IScriptedEventMultipleChoiceQuestion question)
    {
        return GetEligibleAnswers(question, Character, ScriptedEvent.Id);
    }

    internal static List<IScriptedEventMultipleChoiceQuestionAnswer> GetEligibleAnswers(
        IScriptedEventMultipleChoiceQuestion question,
        ICharacter character,
        long eventId)
    {
        return question.Answers
            .Where(answer => IsAnswerEligible(answer, character, eventId))
            .ToList();
    }

    private static bool IsAnswerEligible(
        IScriptedEventMultipleChoiceQuestionAnswer answer,
        ICharacter character,
        long eventId)
    {
        if (answer.AnswerFilterProg is not { } filter)
        {
            return true;
        }

        try
        {
            if (!FutureProg.WorldProgCallback.TryExecute(character.Gameworld,
                    Framework.Diagnostics.RuntimeProgCallback.ScriptedEventAnswerFilter, filter, out var result, character))
            {
                return false;
            }

            return result switch
            {
                bool permitted => permitted,
                _ => false
            };
        }
        catch (Exception exception)
        {
            ExceptionReporter.Annotate(exception,
                ("Operation", () => "Scripted event answer filter"),
                ("EntityId", () => eventId),
                ("EntityType", () => "ScriptedEvent"),
                ("DefinitionId", () => filter.Id));
            ExceptionReporter.WriteFallback(Console.Error,
                ExceptionReporter.Format(exception, "Scripted event answer filter", false));
            return false;
        }
    }

    private void CancelFreeText(IOutputHandler handler, object[] args)
    {
        _cancelledFreeText = true;
    }

    private void PostFreeText(string text, IOutputHandler handler, object[] args)
    {
        if ((_returnToWorld && !ReferenceEquals(CurrentReturnTarget(), Character)) ||
            _currentQuestion is not IScriptedEventFreeTextQuestion freeTextQuestion)
        {
            return;
        }

        freeTextQuestion.SetAnswer(text);
        freeTextQuestion.SetIsAnswered(true);
        Gameworld.SaveManager.Flush();
        AdvanceToNextQuestion();
    }

    private void FinishScriptedEvent()
    {
        if (!_eventFinished)
        {
            ScriptedEvent.SetFinished();
            _eventFinished = true;
        }

        ReturnToCallerAfterSession();
    }

    private void DeferEvent()
    {
        _deferredEventIds.Add(ScriptedEvent.Id);
        ReturnToCallerAfterSession();
    }

    private void ReturnToCallerAfterSession()
    {
        if (Controller is null)
        {
            return;
        }

        if (_returnToWorld)
        {
            RestoreWorldControl();
            return;
        }

        DoLogin(FirstTime, initializeCharacter: !_characterAlreadyInitialized, deferredEventIds: _deferredEventIds);

        IControllable? nextContext = _nextContext;
        _nextContext = null;
        if (nextContext is not null)
        {
            Controller.SetContext(nextContext);
        }
    }

    internal static ICharacter? WorldReturnTarget(ICharacter original, ICharacter? livePrimary)
    {
        if (livePrimary is null || !ReferenceEquals(original.Identity.PrimaryInstance, livePrimary)) return null;
        if (original is ICharacterInstance instance && CharacterInstanceFocusService.CanFocus(original, instance).Success)
            return original;
        return livePrimary is ICharacterInstance primary && CharacterInstanceFocusService.CanFocus(livePrimary, primary).Success
            ? livePrimary : null;
    }

    private ICharacter? CurrentReturnTarget() =>
        WorldReturnTarget(Character, Gameworld.Characters.Get(CharacterInstanceIdentityComparer.IdentityId(Character)));

    private void RestoreWorldControl()
    {
        var target = CurrentReturnTarget();
        if (!ReferenceEquals(target, Character) && ReferenceEquals(Character.OutputHandler, OutputHandler))
            Character.Register(null);
        Controller?.SetContext(target is null ? new LoggedInMenu(Account, Gameworld) : target);
    }

    private void ReturnToCaller()
    {
        if (_returnToWorld)
        {
            RestoreWorldControl();
            return;
        }

        DeferEvent();
    }

    public override bool ExecuteCommand(string command)
    {
        if (_returnToWorld && !ReferenceEquals(CurrentReturnTarget(), Character))
        {
            RestoreWorldControl();
            return true;
        }

        if (_currentQuestion is null)
        {
            if (_blockedOnUncertainConsequence)
            {
                OutputHandler.Send("A previous choice may have applied its effects before the server stopped. Staff must review and acknowledge it before this event can continue.");
                DeferEvent();
                return true;
            }

            if (_pathAlreadyComplete)
            {
                FinishScriptedEvent();
                return true;
            }

            if (_malformedPath)
            {
                OutputHandler.Send("This event has an invalid question sequence and has been left pending for staff review.");
                DeferEvent();
                return true;
            }

            OutputHandler.Send("This event contains no answerable questions and has been left pending for staff review.");
            DeferEvent();
            return true;
        }

        if (command.EqualToAny("quit", "close", "stop", "back"))
        {
            ReturnToCaller();
            return true;
        }

        if (_awaitingDone)
        {
            if (!string.Equals(command.Trim(), "done", StringComparison.OrdinalIgnoreCase))
            {
                OutputHandler.Send($"Type {"done".ColourCommand()} to continue.");
                return true;
            }

            _awaitingDone = false;
            if (!AdvanceToNextQuestion())
            {
                if (_pathAlreadyComplete)
                {
                    FinishScriptedEvent();
                }
                else
                {
                    OutputHandler.Send(_blockedOnUncertainConsequence
                        ? "A previous choice may have applied its effects before the server stopped. Staff must review and acknowledge it before this event can continue."
                        : "This event has an invalid question sequence and has been left pending for staff review.");
                    DeferEvent();
                }
                return true;
            }

            ResumeOrPresentQuestion();
            return true;
        }

        if (string.IsNullOrWhiteSpace(command))
        {
            OutputHandler.Send(ShowMenuText());
            return true;
        }

        if (_currentQuestion is not IScriptedEventMultipleChoiceQuestion multipleChoiceQuestion)
        {
            OutputHandler.Send(ShowMenuText());
            return true;
        }

        List<IScriptedEventMultipleChoiceQuestionAnswer> answers = EligibleAnswers(multipleChoiceQuestion);
        if (answers.Count == 0)
        {
            OutputHandler.Send("No answers are currently available for this question. This event has been left pending for staff review.");
            DeferEvent();
            return true;
        }

        if (!_visibleAnswers.SequenceEqual(answers))
        {
            OutputHandler.Send("The available answers changed. Please choose from the updated list.");
            OutputHandler.Send(ShowMenuText());
            return true;
        }

        if (!int.TryParse(command, out int index) || index < 1 || index > answers.Count)
        {
            OutputHandler.Send($"You must enter a valid number between {1.ToString("N0", Character).ColourValue()} and {answers.Count.ToString("N0", Character).ColourValue()}.");
            return true;
        }

        IScriptedEventMultipleChoiceQuestionAnswer answer = answers[index - 1];
		if (ScriptedEvent.BallotClosesUtc.HasValue)
		{
			if (ScriptedEvent is not RPG.ScriptedEvents.ScriptedEvent ballot ||
			    !ballot.TryVote(CharacterInstanceIdentityComparer.IdentityId(Character), multipleChoiceQuestion, answer, DateTime.UtcNow))
			{
				OutputHandler.Send("This question has closed or your response has already been recorded.".ColourError());
				ReturnToCaller();
				return true;
			}

			// Ballots have a single final choice. Closing the result screen is optional.
			ballot.SetFinished();
			_eventFinished = true;
		}
        else if (answer.AfterChoiceProg is null)
        {
            multipleChoiceQuestion.ChooseAnswer(answer);
            multipleChoiceQuestion.MarkConsequenceCompleted();
            Gameworld.SaveManager.Flush();
        }
        else
        {
            multipleChoiceQuestion.ChooseAnswer(answer);
            multipleChoiceQuestion.MarkConsequencePending();
            Gameworld.SaveManager.Flush();
            try
            {
                if (!FutureProg.WorldProgCallback.TryExecute(Gameworld,
                        Framework.Diagnostics.RuntimeProgCallback.ScriptedEventConsequence, answer.AfterChoiceProg,
                        out _, Character))
                {
                    throw new InvalidOperationException("The scripted-event consequence prog failed or exceeded its execution budget.");
                }

                multipleChoiceQuestion.MarkConsequenceCompleted();
                Gameworld.SaveManager.Flush();
            }
            catch (Exception exception)
            {
                ExceptionReporter.Annotate(exception,
                    ("Operation", () => "Scripted event on-choice prog"),
                    ("EntityId", () => ScriptedEvent.Id),
                    ("EntityType", () => "ScriptedEvent"),
                    ("DefinitionId", () => answer.AfterChoiceProg.Id));
                ExceptionReporter.WriteFallback(Console.Error,
                    ExceptionReporter.Format(exception, "Scripted event on-choice prog", false));
                multipleChoiceQuestion.MarkConsequenceUncertain();
                Gameworld.SaveManager.Flush();
                OutputHandler.Send("The event could not continue safely. Staff must acknowledge the uncertain outcome before it can resume.");
                DeferEvent();
                return true;
            }
        }

        StringBuilder sb = new();
        sb.AppendLine();
        sb.AppendLine("Result".GetLineWithTitle(Character, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine(answer.DescriptionAfterChoice.SubstituteANSIColour().Wrap(Character.InnerLineFormatLength));
        sb.AppendLine();
        if (_eventFinished)
        {
            _awaitingDone = true;
            sb.AppendLine($"Your response is recorded. Type {"done".ColourCommand()} to close this result.");
        }
        else if (answer.EndsEvent)
        {
            _awaitingDone = true;
            sb.AppendLine($"Type {"done".ColourCommand()} to finish this event.");
        }
        else
        {
            _awaitingDone = true;
            sb.AppendLine($"Type {"done".ColourCommand()} to continue.");
        }
        OutputHandler.Send(sb.ToString());
        return true;
    }

    public override string Prompt => "> \n";

    public override void AssumeControl(IController controller)
    {
        base.AssumeControl(controller);
        Character.Register(controller.OutputHandler);
        ResumeOrPresentQuestion();
    }

    public override void SilentAssumeControl(IController controller)
    {
        base.SilentAssumeControl(controller);
        Character.Register(controller.OutputHandler);
        ResumeOrPresentQuestion();
    }

    private void ResumeOrPresentQuestion()
    {
        if (_returnToWorld && !ReferenceEquals(CurrentReturnTarget(), Character))
        {
            RestoreWorldControl();
            return;
        }
        if (_returnToWorld && Controller is FuturemudControlContext context) context.TrackWorldCharacter(Character);

        if (_cancelledFreeText)
        {
            _cancelledFreeText = false;
            if (_returnToWorld)
            {
                RestoreWorldControl();
            }
            else
            {
                DeferEvent();
            }
            return;
        }

        if (_eventFinished)
        {
            OutputHandler.Send("This scripted event is complete.");
            ReturnToCallerAfterSession();
            return;
        }

        if (_currentQuestion is null)
        {
            if (_blockedOnUncertainConsequence)
            {
                OutputHandler.Send("A previous choice may have applied its effects before the server stopped. Staff must review and acknowledge it before this event can continue.");
                DeferEvent();
                return;
            }

            if (_pathAlreadyComplete)
            {
                FinishScriptedEvent();
                return;
            }

            OutputHandler.Send(_malformedPath
                ? "This event has an invalid question sequence and has been left pending for staff review."
                : "This event contains no answerable questions and has been left pending for staff review.");
            DeferEvent();
            return;
        }

        OutputHandler.Send(ShowMenuText());
        if (_currentQuestion is IScriptedEventFreeTextQuestion)
        {
            Controller?.SetContext(new EditorController(this, null, PostFreeText, CancelFreeText, EditorOptions.None));
            return;
        }

        DeferIfNoEligibleAnswers();
    }

    private void DeferIfNoEligibleAnswers()
    {
        if (_currentQuestion is IScriptedEventMultipleChoiceQuestion question && EligibleAnswers(question).Count == 0)
        {
            OutputHandler.Send("No answers are available for this question. Please contact staff. This event has been left pending.");
            DeferEvent();
        }
    }
}
