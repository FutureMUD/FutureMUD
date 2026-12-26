using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Save;
using MudSharp.Character;
using MudSharp.Framework.Diagnostics;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine.Handlers;
using Microsoft.EntityFrameworkCore;
using MudSharp.Menus;
using System.Globalization;

namespace MudSharp.RPG.ScriptedEvents;
#nullable enable
internal partial class ScriptedEvent : SaveableItem, IScriptedEvent
{
    public override string FrameworkItemType => "ScriptedEvent";

    private IReadOnlyList<ScriptedEvent> CopyEvents(IEnumerable<long?> recipients, bool asTemplate = false)
    {
        IReadOnlyList<Models.ScriptedEvent> copies;
        using (new FMDB())
        using (var transaction = FMDB.Context.Database.BeginTransaction())
        {
            copies = PersistCopies(recipients, asTemplate);
            transaction.Commit();
        }

        return copies.Select(x => RegisterCopy(x, Gameworld)).ToList();
    }

    // Called inside the owning transaction. Question IDs are needed before remapping answer branches.
    internal IReadOnlyList<Models.ScriptedEvent> PersistCopies(IEnumerable<long?> recipients, bool asTemplate = false)
    {
        var copies = new List<Models.ScriptedEvent>();
        var questions = new List<(IScriptedEventMultipleChoiceQuestion Source, Models.ScriptedEventMultipleChoiceQuestion Copy,
            Dictionary<long, Models.ScriptedEventMultipleChoiceQuestion> Choices, Dictionary<long, Models.ScriptedEventFreeTextQuestion> Texts)>();
        foreach (var recipient in recipients)
        {
            var copy = new Models.ScriptedEvent
            {
                Name = Name, CharacterId = recipient, SourceTemplateId = recipient.HasValue ? Id : null,
                IsTemplate = asTemplate, IsReady = recipient.HasValue, EarliestDate = EarliestDate,
                CharacterFilterProgId = asTemplate ? CharacterFilterProg?.Id : null,
                AudienceRoomId = AudienceRoomId, AudienceRoomStartUtc = AudienceRoomStartUtc,
                AudienceRoomEndUtc = AudienceRoomEndUtc, AudienceAttendanceMode = AudienceAttendanceMode
            };
            var choices = new Dictionary<long, Models.ScriptedEventMultipleChoiceQuestion>();
            var texts = new Dictionary<long, Models.ScriptedEventFreeTextQuestion>();
            foreach (var question in FreeTextQuestions)
            {
                var text = new Models.ScriptedEventFreeTextQuestion { Question = question.Question, DisplayOrder = question.DisplayOrder, Answer = "" };
                copy.FreeTextQuestions.Add(text);
                texts.Add(question.Id, text);
            }
            foreach (var question in MultipleChoiceQuestions)
            {
                var choice = new Models.ScriptedEventMultipleChoiceQuestion { Question = question.Question, DisplayOrder = question.DisplayOrder };
                copy.MultipleChoiceQuestions.Add(choice);
                choices.Add(question.Id, choice);
                questions.Add((question, choice, choices, texts));
            }
            FMDB.Context.ScriptedEvents.Add(copy);
            copies.Add(copy);
        }
        FMDB.Context.SaveChanges();
        foreach (var (source, copy, choices, texts) in questions)
        {
            foreach (var answer in source.Answers)
            {
                copy.Answers.Add(new Models.ScriptedEventMultipleChoiceQuestionAnswer
                {
                    DescriptionBeforeChoice = answer.DescriptionBeforeChoice,
                    DescriptionAfterChoice = answer.DescriptionAfterChoice,
                    AnswerFilterProgId = answer.AnswerFilterProg?.Id, AfterChoiceProgId = answer.AfterChoiceProg?.Id,
                    EndsEvent = answer.EndsEvent,
                    NextMultipleChoiceQuestionId = answer.NextMultipleChoiceQuestionId is {} mc ? choices[mc].Id : null,
                    NextFreeTextQuestionId = answer.NextFreeTextQuestionId is {} ft ? texts[ft].Id : null
                });
            }
        }
        FMDB.Context.SaveChanges();
        return copies;
    }

    internal static ScriptedEvent RegisterCopy(Models.ScriptedEvent copy, IFuturemud gameworld)
    {
        var result = new ScriptedEvent(copy, gameworld);
        gameworld.Add(result);
        result.NotifyOnlineRecipient();
        return result;
    }

    public ScriptedEvent(Models.ScriptedEvent dbitem, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = dbitem.Id;
        _name = dbitem.Name;
        _characterId = dbitem.CharacterId;
        CharacterFilterProg = Gameworld.FutureProgs.Get(dbitem.CharacterFilterProgId ?? 0L);
        IsReady = dbitem.IsReady;
        IsFinished = dbitem.IsFinished;
		StoryArcId = dbitem.StoryArcId;
		BallotClosesUtc = dbitem.BallotClosesUtc is { } closes ? DateTime.SpecifyKind(closes, DateTimeKind.Utc) : null;
        IsTemplate = dbitem.IsTemplate;
        AssignOnChargen = IsTemplate && dbitem.AssignOnChargen;
        ChargenAssignmentUntilUtc = AssignOnChargen && dbitem.ChargenAssignmentUntilUtc is {} cutoff
            ? DateTime.SpecifyKind(cutoff, DateTimeKind.Utc)
            : null;
        EarliestDate = DateTime.SpecifyKind(dbitem.EarliestDate, DateTimeKind.Utc);
        SourceTemplateId = dbitem.SourceTemplateId;
        AudienceRoomId = dbitem.AudienceRoomId;
        AudienceRoomStartUtc = dbitem.AudienceRoomStartUtc;
        AudienceRoomEndUtc = dbitem.AudienceRoomEndUtc;
        AudienceAttendanceMode = dbitem.AudienceAttendanceMode;

        foreach (Models.ScriptedEventFreeTextQuestion? question in dbitem.FreeTextQuestions)
        {
            _freeTextQuestions.Add(new ScriptedEventFreeTextQuestion(question, Gameworld, this));
        }

        foreach (Models.ScriptedEventMultipleChoiceQuestion? question in dbitem.MultipleChoiceQuestions)
        {
            _multipleChoiceQuestions.Add(new ScriptedEventMultipleChoiceQuestion(question, Gameworld, this));
        }

        if (IsReady)
        {
            ScheduleEligibilityNotification();
        }
    }

    public ScriptedEvent(string name, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _name = name;
        IsReady = false;
        IsTemplate = false;
        IsFinished = false;
        EarliestDate = DateTime.UtcNow;

        using (new FMDB())
        {
            Models.ScriptedEvent dbitem = new()
            {
                Name = name,
                IsFinished = false,
                IsReady = false,
                IsTemplate = false,
                EarliestDate = EarliestDate
            };
            FMDB.Context.ScriptedEvents.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    private long? _characterId;
    private ICharacter? _character;
    public ICharacter? Character
    {
        get
        {
            if (_character is null && _characterId is not null)
            {
                _character = Gameworld.TryGetCharacter(_characterId.Value, true);
            }

            return _character;
        }
    }

    public IFutureProg? CharacterFilterProg { get; private set; }
    public bool IsReady { get; private set; }
    public bool IsFinished { get; private set; }
    public bool IsTemplate { get; private set; }
    public bool AssignOnChargen { get; private set; }
    public DateTime? ChargenAssignmentUntilUtc { get; private set; }
    public DateTime EarliestDate { get; private set; }
	public DateTime? BallotClosesUtc { get; }
	internal long? StoryArcId { get; }
    public long? CharacterId => _characterId;
    public long? SourceTemplateId { get; private set; }
    public long? AudienceRoomId { get; private set; }
    public DateTime? AudienceRoomStartUtc { get; private set; }
    public DateTime? AudienceRoomEndUtc { get; private set; }
    public int AudienceAttendanceMode { get; private set; }

    private readonly List<IScriptedEventFreeTextQuestion> _freeTextQuestions = new();
    public IEnumerable<IScriptedEventFreeTextQuestion> FreeTextQuestions => _freeTextQuestions;

    private readonly List<IScriptedEventMultipleChoiceQuestion> _multipleChoiceQuestions = new();
    public IEnumerable<IScriptedEventMultipleChoiceQuestion> MultipleChoiceQuestions => _multipleChoiceQuestions;
    public IEnumerable<IScriptedEventQuestion> Questions => _multipleChoiceQuestions.Cast<IScriptedEventQuestion>()
        .Concat(_freeTextQuestions)
        .OrderBy(x => x.DisplayOrder)
        .ThenBy(x => x is IScriptedEventMultipleChoiceQuestion ? 0 : 1)
        .ThenBy(x => x.Id);
    private bool HasProgress => Questions.Any(x => x.IsAnswered) ||
                                Questions.OfType<IScriptedEventMultipleChoiceQuestion>().Any(x => x.ConsequenceState != 0);
    public bool CanEditStructure => !IsReady && !IsFinished && !HasProgress;

    public IScriptedEventQuestion? ResolveNext(IScriptedEventQuestion current,
        IScriptedEventMultipleChoiceQuestionAnswer? chosenAnswer = null)
    {
        return ScriptedEventQuestionFlow.ResolveNext(Questions.ToList(), current, chosenAnswer);
    }

    public bool ValidateConfiguration(out string error)
    {
        List<IScriptedEventQuestion> questions = Questions.ToList();
        if (questions.Count == 0)
        {
            error = "A scripted event must have at least one question.";
            return false;
        }

        if (questions.OfType<IScriptedEventMultipleChoiceQuestion>().Any(x => !x.Answers.Any()))
        {
            error = "Every multiple-choice question must have at least one answer.";
            return false;
        }

        return ScriptedEventQuestionFlow.ValidateBranchOrder(questions, out error);
    }

    public string PreviewAs(ICharacter target)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Preview of {Name.ColourValue()} for {target.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName).ColourName()}");
        sb.AppendLine();

        List<IScriptedEventQuestion> questions = Questions.ToList();
        int questionNumber = 0;
        foreach (IScriptedEventQuestion question in questions)
        {
            questionNumber++;
            sb.AppendLine($"Question #{questionNumber.ToString("N0", target).ColourValue()}" +
                          (question is IScriptedEventMultipleChoiceQuestion ? " (multiple choice)" : " (free text)"));
            sb.AppendLine(question.Question.SubstituteANSIColour().Wrap(target.InnerLineFormatLength));
            if (question is IScriptedEventMultipleChoiceQuestion multipleChoice)
            {
                IEnumerable<IScriptedEventMultipleChoiceQuestionAnswer> visibleAnswers = ScriptedEventSession.GetEligibleAnswers(multipleChoice, target, Id);
                int answerNumber = 0;
                foreach (IScriptedEventMultipleChoiceQuestionAnswer answer in visibleAnswers)
                {
                    answerNumber++;
                    sb.AppendLine();
                    sb.AppendLine($"Option #{answerNumber.ToString("N0", target).ColourValue()}");
                    sb.AppendLine(answer.DescriptionBeforeChoice.SubstituteANSIColour().Wrap(target.InnerLineFormatLength));
                    sb.AppendLine(answer.DescriptionAfterChoice.SubstituteANSIColour().Wrap(target.InnerLineFormatLength));
                    string continuation = answer.EndsEvent
                        ? "Ends the event"
                        : answer.NextMultipleChoiceQuestionId.HasValue || answer.NextFreeTextQuestionId.HasValue
                            ? $"Continues to {DescribeBranch(answer, questions, target)}"
                            : "Continues to the next question";
                    sb.AppendLine(continuation.Colour(Telnet.Cyan));
                }
                if (answerNumber == 0)
                {
                    sb.AppendLine("No answers are currently available to this character.".ColourError());
                }
            }

            sb.AppendLine();
        }

        sb.AppendLine("Preview only. On-choice progs were not run and no answers were saved.");
        return sb.ToString();
    }

    public IScriptedEvent Assign(ICharacter actor)
    {
        if (!TryAssign(actor, out var assignedEvent, out var failure))
        {
            throw new InvalidOperationException(failure);
        }

        return assignedEvent!;
    }

    public bool TryAssign(ICharacter actor, out IScriptedEvent? assignedEvent, out string? failure)
    {
        assignedEvent = null;
        failure = AssignmentFailure(actor);
        if (failure is not null)
        {
            return false;
        }

        if (!IsTemplate)
        {
            if (HasProgress || IsFinished || SourceTemplateId.HasValue || BallotClosesUtc.HasValue)
            {
                failure = "This assignment belongs to its original recipient.";
                return false;
            }

            _character = actor;
            _characterId = CharacterInstanceIdentityComparer.IdentityId(actor);
            Changed = true;
            assignedEvent = this;
            if (IsReady)
            {
                NotifyOnlineRecipient();
            }

            return true;
        }

        ScriptedEvent item = CopyEvents([CharacterInstanceIdentityComparer.IdentityId(actor)]).Single();
        assignedEvent = item;
        return true;
    }

    public IReadOnlyList<(long CharacterId, string Name, bool Eligible, string Reason)> PreviewRecipients() =>
        EnumerateRecipientPreviews(null).ToList();

    private IEnumerable<(long CharacterId, string Name, bool Eligible, string Reason)> EnumerateRecipientPreviews(
        IReadOnlySet<long>? approved)
    {
        if (!IsTemplate)
        {
            yield break;
        }

		var approvedIds = approved?.ToArray();
		long upperId;
		using (new FMDB())
		{
			upperId = FMDB.Context.Characters.Max(x => (long?)x.Id) ?? 0;
		}

		long lastId = 0;
		while (lastId < upperId)
		{
			List<(long Id, string Name)> candidates;
			HashSet<long> assignedIds;
			using (new FMDB())
			{
				var query = FMDB.Context.Characters.Where(x => x.Id > lastId && x.Id <= upperId &&
					!x.IsArchived && !x.NpcsCharacter.Any() && x.Guest == null &&
					(x.Status == (int)CharacterStatus.Active || x.Status == (int)CharacterStatus.Retired));
				if (approvedIds is not null)
				{
					query = query.Where(x => approvedIds.Contains(x.Id));
				}

				candidates = query.OrderBy(x => x.Id).Take(MaximumRecipientsPerSlice)
					.Select(x => new { x.Id, x.Name }).AsEnumerable().Select(x => (x.Id, x.Name)).ToList();
				if (candidates.Count == 0)
				{
					yield break;
				}

				lastId = candidates[^1].Id;
				var ids = candidates.Select(x => x.Id).ToArray();
				assignedIds = FMDB.Context.ScriptedEvents
					.Where(x => x.SourceTemplateId == Id && x.CharacterId != null && ids.Contains(x.CharacterId.Value))
					.Select(x => x.CharacterId!.Value).ToHashSet();
			}

			IReadOnlyDictionary<long, bool?>? attendanceEvidence = AudienceRoomId is { } roomId &&
				AudienceRoomStartUtc is { } startUtc && AudienceRoomEndUtc is { } endUtc && AudienceAttendanceMode is 1 or 2
				? CharacterRoomPresenceRecorder.GetVisitEvidence(candidates.Select(x => x.Id), roomId, startUtc, endUtc)
				: null;
			foreach (var (id, name) in candidates)
			{
				string? failure = null;
				if (assignedIds.Contains(id))
				{
					failure = "Already assigned from this template";
				}

				if (failure is null && (AudienceRoomId is not null || AudienceAttendanceMode != 0))
				{
					if (AudienceRoomId is null || AudienceRoomStartUtc is null || AudienceRoomEndUtc is null || AudienceAttendanceMode is not (1 or 2))
					{
						failure = "Attendance selection is incomplete or invalid";
					}
					else if (attendanceEvidence is null || !attendanceEvidence.TryGetValue(id, out bool? visited) || visited is null)
					{
						failure = "Attendance unknown (unconfirmed departure or outside retained history)";
					}
					else if (AudienceAttendanceMode == 1 && !visited.Value)
					{
						failure = "No confirmed visit in the configured window";
					}
					else if (AudienceAttendanceMode == 2 && visited.Value)
					{
						failure = "Confirmed visit in the configured window";
					}
				}

				if (failure is null && CharacterFilterProg is not null)
				{
					ICharacter? character = Gameworld.TryGetCharacter(id, true);

					if (character is null)
					{
						failure = "Character could not be loaded for the filter prog";
					}
					else
					{
						failure = CharacterFilterFailure(character);
					}
				}

				yield return (id, name, failure is null, failure ?? "Eligible");
			}
		}
	}

    internal bool MatchesNewCharacter(ICharacter character, DateTime approvalUtc) =>
        IsTemplate && AssignOnChargen &&
        (ChargenAssignmentUntilUtc is null || approvalUtc < ChargenAssignmentUntilUtc.Value) &&
        AssignmentFailure(character) is null;

    private string? CharacterFilterFailure(ICharacter character)
    {
        if (CharacterFilterProg is not { } filter) return null;
        try
        {
            if (!WorldProgCallback.TryExecute(Gameworld, RuntimeProgCallback.ScriptedEventAudience, filter,
                    out var result, character))
            {
                return "Character filter prog failed or exceeded its execution budget";
            }

            return result is true ? null : "Character filter prog did not return true";
        }
        catch (Exception exception)
        {
            MudSharp.Server.ExceptionReporter.Annotate(exception, ("EntityId", () => Id),
                ("EntityType", () => "ScriptedEvent"), ("DefinitionId", () => filter.Id));
            MudSharp.Server.ExceptionReporter.WriteFallback(Console.Error,
                MudSharp.Server.ExceptionReporter.Format(exception, "Scripted event audience filter", false));
            return "Character filter prog failed";
        }
    }

	private string? AssignmentFailure(ICharacter actor)
	{
		if (actor is null || !actor.IsPlayerCharacter || actor.IsGuest ||
		    actor.Status is not (CharacterStatus.Active or CharacterStatus.Retired))
		{
			return "Not an eligible player character";
		}

		if (IsTemplate)
		{
			if (!ValidateConfiguration(out var error)) return error;
			if (CharacterFilterFailure(actor) is { } failure)
			{
				return failure;
			}

			long identityId = CharacterInstanceIdentityComparer.IdentityId(actor);
			bool alreadyAssigned;
			using (new FMDB())
			{
				alreadyAssigned = FMDB.Context.ScriptedEvents.Any(x => x.SourceTemplateId == Id && x.CharacterId == identityId);
			}
			if (alreadyAssigned)
			{
				return "Already assigned from this template";
			}

			if (AudienceRoomId is not null || AudienceAttendanceMode != 0)
			{
				if (AudienceRoomId is null || AudienceRoomStartUtc is null || AudienceRoomEndUtc is null || AudienceAttendanceMode is not (1 or 2))
				{
					return "Attendance selection is incomplete or invalid";
				}

				bool? visited = CharacterRoomPresenceRecorder.HasConfirmedVisit(identityId,
					AudienceRoomId.Value, AudienceRoomStartUtc.Value, AudienceRoomEndUtc.Value);
				if (visited is null)
				{
					return "Attendance unknown (unconfirmed departure or outside retained history)";
				}

				if (AudienceAttendanceMode == 1 && !visited.Value)
				{
					return "No confirmed visit in the configured window";
				}

				if (AudienceAttendanceMode == 2 && visited.Value)
				{
					return "Confirmed visit in the configured window";
				}
			}
		}

		return null;
	}

	private void SetAudienceRoomWindow(long? roomId, DateTime? startUtc, DateTime? endUtc, int attendanceMode)
	{
		AudienceRoomId = roomId;
		AudienceRoomStartUtc = startUtc;
		AudienceRoomEndUtc = endUtc;
		AudienceAttendanceMode = attendanceMode;
		_audienceRevision++;
		Changed = true;
	}

    private void NotifyOnlineRecipient()
    {
        if (!IsReady || IsFinished || CharacterId is not { } id) return;
        var connected = Gameworld.Accounts.Select(x => x.ControllingContext).OfType<FuturemudControlContext>()
            .FirstOrDefault(x => x.ConnectedWorldCharacter is { } actor && CharacterInstanceIdentityComparer.IdentityId(actor) == id);
        if (connected?.ConnectedWorldCharacter is not { } character) return;
        var availability = EarliestDate > DateTime.UtcNow
            ? $" It will be available after {EarliestDate.GetLocalDateString(character, true).ColourValue()}."
            : $" It will be waiting at your next login. Type {"events".ColourCommand()} to open it now.";
        connected.OutputHandler.Send($"You have a new scripted event, {Name.ColourValue()}.{availability}");
    }

	private void ScheduleEligibilityNotification()
	{
		Gameworld.Scheduler.Destroy(this);
		if (!IsReady || IsFinished || EarliestDate <= DateTime.UtcNow)
		{
			return;
		}

		Gameworld.Scheduler.AddSchedule(new Schedule<IScriptedEvent>(this, NotifyEligibilityReached,
			ScheduleType.System, EarliestDate - DateTime.UtcNow, $"Scripted event #{Id:N0} becomes due"));
	}

	private static void NotifyEligibilityReached(IScriptedEvent scriptedEvent)
	{
		if (scriptedEvent is ScriptedEvent { IsReady: true, IsFinished: false } concrete &&
		    concrete.EarliestDate <= DateTime.UtcNow)
		{
			concrete.NotifyOnlineRecipient();
		}
	}

    public IScriptedEvent Clone() => CopyEvents([null], IsTemplate).Single();

    public void Delete()
    {
        Gameworld.Scheduler.Destroy(this);
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                Models.ScriptedEvent? dbitem = FMDB.Context.ScriptedEvents.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.ScriptedEvents.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    public const string BuildingHelpText = @"You can use the following options with this command:

	#3name <name>#0 - gives a name to this event
	#3earliest <date>#0 - sets the earliest time this event can fire
	#3attendance room <id> include|exclude last <duration>#0 - selects recipients using a frozen recent room-attendance window
	#3attendance room <id> include|exclude between <UTC start> and <UTC end>#0 - selects recipients using an absolute room-attendance window
	#3chargen on [until <date or duration>]|off#0 - controls assignment to matching newly approved characters
	#3attendance clear#0 - removes the room-attendance selection
	#3preview#0 - previews eligible, skipped and unknown recipients on a template
	#3character <name|id>#0 - sets this event as assigned to a character
	#3ready#0 - toggles this event being ready to be fire
	#3template#0 - toggles this event being a template for other events
	#3filter <prog>#0 - sets a prog as a filter for auto assigning
	#3autoassign#0 - automatically assigned clones of this event to all matching PCs
	#3addfree#0 - drops you into an editor to enter the text of a new free text question
	#3addmulti#0 - drops you into an editor to enter the text of a new multiple choice question
	#3move <question> <position>#0 - moves a question in the shared sequence
	#3branch <question> <answer> <next|end|default>#0 - sets an answer branch to a later question, the event end, or the normal next question
	#3acknowledge <question> <reason>#0 - acknowledges an interrupted choice consequence so it is not replayed
	#3remfree <##>#0 - removes a free text question
	#3remmulti <##>#0 - removes a multiple choice question
	#3free <##>#0 - shows detailed information about a free text question
	#3free <##> question#0 - edits the question text
	#3multi <##>#0 - shows detailed information about a multi choice question
	#3multi <##> question#0 - edits the question text
	#3multi <##> question#0 - edit the question text
	#3multi <##> addanswer#0 - adds a new answer
	#3multi <##> removeanswer <##>#0 - removes an answer
	#3multi <##> answer <##>#0 - shows detailed information about an answer
	#3multi <##> answer <##> before#0 - edits the before text of an answer
	#3multi <##> answer <##> after#0 - edits the after text of an answer
	#3multi <##> answer <##> filter <prog>#0 - edits the filter prog of an answer
	#3multi <##> answer <##> choice <prog>#0 - edits the on choice prog of an answer";

    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
		if (BallotClosesUtc.HasValue)
		{
			actor.OutputHandler.Send("A story ballot is a frozen personal copy.".ColourError());
			return false;
		}

        switch (command.PopForSwitch())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "template":
                return BuildingCommandTemplate(actor);
            case "earliest":
            case "early":
            case "date":
            case "earliestdate":
            case "eventdate":
                return BuildingCommandEarliestDate(actor, command);
            case "ready":
            case "isready":
                return BuildingCommandIsReady(actor);
            case "prog":
            case "filter":
            case "filterprog":
            case "progfilter":
                return BuildingCommandFilterProg(actor, command);
            case "character":
            case "char":
            case "person":
            case "who":
                return BuildingCommandCharacter(actor, command);
            case "assign":
            case "autoassign":
                return BuildingCommandAutoAssign(actor);
            case "chargen":
                return BuildingCommandChargen(actor, command);
            case "attendance":
                return BuildingCommandAttendance(actor, command);
            case "preview":
                return BuildingCommandPreview(actor);
            case "addfree":
                return BuildingCommandAddFreeQuestion(actor, command);
            case "addmulti":
                return BuildingCommandAddMultiQuestion(actor, command);
            case "remfree":
            case "delfree":
            case "deletefree":
            case "removefree":
                return BuildingCommandRemoveFreeTextQuestion(actor, command);
            case "remmulti":
            case "delmulti":
            case "removemulti":
            case "deletemulti":
                return BuildingCommandRemoveMultiQuestion(actor, command);
            case "text":
                return BuildingCommandText(actor, command);
            case "multi":
                return BuildingCommandMulti(actor, command);
            case "move":
                return BuildingCommandMove(actor, command);
            case "branch":
                return BuildingCommandBranch(actor, command);
            case "acknowledge":
                return BuildingCommandAcknowledge(actor, command);
            default:
                actor.OutputHandler.Send(BuildingHelpText.SubstituteANSIColour());
                break;
        }

        return false;
    }

    private bool BuildingCommandMove(ICharacter actor, StringStack command)
    {
        if (!CanEditStructure)
        {
            actor.OutputHandler.Send("Question order can only change before the event is ready, finished, or answered.");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int questionNumber) || !int.TryParse(command.PopSpeech(), out int targetPosition))
        {
            actor.OutputHandler.Send("Use #3move <question number> <new position>#0.".SubstituteANSIColour());
            return false;
        }

        List<IScriptedEventQuestion> questions = Questions.ToList();
        if (questionNumber < 1 || questionNumber > questions.Count || targetPosition < 1 || targetPosition > questions.Count)
        {
            actor.OutputHandler.Send($"Question and position numbers must be between 1 and {questions.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        IScriptedEventQuestion moved = questions[questionNumber - 1];
        Dictionary<IScriptedEventQuestion, int> previousOrders = questions.ToDictionary(x => x, x => x.DisplayOrder);
        questions.RemoveAt(questionNumber - 1);
        questions.Insert(targetPosition - 1, moved);
        for (int i = 0; i < questions.Count; i++)
        {
            if (questions[i] is IScriptedEventMultipleChoiceQuestion multipleChoice)
            {
                multipleChoice.SetDisplayOrder(i + 1);
            }
            else if (questions[i] is IScriptedEventFreeTextQuestion freeText)
            {
                freeText.SetDisplayOrder(i + 1);
            }
        }

        if (!ValidateConfiguration(out string error))
        {
            foreach (IScriptedEventQuestion question in questions)
            {
                if (question is IScriptedEventMultipleChoiceQuestion multipleChoice)
                {
                    multipleChoice.SetDisplayOrder(previousOrders[question]);
                }
                else if (question is IScriptedEventFreeTextQuestion freeText)
                {
                    freeText.SetDisplayOrder(previousOrders[question]);
                }
            }

            actor.OutputHandler.Send($"That order would invalidate an answer branch. {error.ColourError()}");
            return false;
        }

        Changed = true;
        actor.OutputHandler.Send($"You move question #{questionNumber.ToString("N0", actor).ColourValue()} to position #{targetPosition.ToString("N0", actor).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandBranch(ICharacter actor, StringStack command)
    {
        if (!CanEditStructure)
        {
            actor.OutputHandler.Send("Answer branches can only change before the event is ready, finished, or answered.");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int questionNumber) || !int.TryParse(command.PopSpeech(), out int answerNumber) || command.IsFinished)
        {
            actor.OutputHandler.Send("Use #3branch <multiple-choice question> <answer> <later question|end|default>#0.".SubstituteANSIColour());
            return false;
        }

        List<IScriptedEventQuestion> questions = Questions.ToList();
        if (questionNumber < 1 || questionNumber > questions.Count || questions[questionNumber - 1] is not IScriptedEventMultipleChoiceQuestion source)
        {
            actor.OutputHandler.Send("That question number does not identify a multiple-choice question.");
            return false;
        }

        if (answerNumber < 1 || answerNumber > source.Answers.Count())
        {
            actor.OutputHandler.Send("That answer number is not valid for the selected question.");
            return false;
        }

        IScriptedEventMultipleChoiceQuestionAnswer answer = source.Answers.ElementAt(answerNumber - 1);
        string destination = command.SafeRemainingArgument;
        if (destination.EqualToAny("default", "next", "clear", "none"))
        {
            answer.SetBranch(null, false);
        }
        else if (destination.EqualToAny("end", "finish", "stop"))
        {
            answer.SetBranch(null, true);
        }
        else if (int.TryParse(destination, out int targetQuestionNumber) && targetQuestionNumber > questionNumber && targetQuestionNumber <= questions.Count)
        {
            answer.SetBranch(questions[targetQuestionNumber - 1], false);
        }
        else
        {
            actor.OutputHandler.Send("Choose a later question number, #3end#0, or #3default#0.".SubstituteANSIColour());
            return false;
        }

        Changed = true;
        actor.OutputHandler.Send($"Answer #{answerNumber.ToString("N0", actor).ColourValue()} now {(answer.EndsEvent ? "ends this event" : answer.NextMultipleChoiceQuestionId.HasValue || answer.NextFreeTextQuestionId.HasValue ? "branches to the selected later question" : "continues to the next question")}.");
        return true;
    }

    private bool BuildingCommandAcknowledge(ICharacter actor, StringStack command)
    {
        if (!int.TryParse(command.PopSpeech(), out int questionNumber) || command.IsFinished)
        {
            actor.OutputHandler.Send("Use #3acknowledge <question number> <reason>#0.".SubstituteANSIColour());
            return false;
        }

        if (!AcknowledgeConsequence(questionNumber, actor, command.SafeRemainingArgument))
        {
            actor.OutputHandler.Send("That question has no pending interrupted consequence to acknowledge.");
            return false;
        }

        actor.OutputHandler.Send("You acknowledge the interrupted consequence without replaying it.");
        return true;
    }

    private bool BuildingCommandMulti(ICharacter actor, StringStack command)
    {
        if (!CanEditStructure)
        {
            actor.OutputHandler.Send("This event's questions are locked while it is ready, finished, or already answered.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which multiple choice question do you want to edit?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index) || index < 1 || index > _multipleChoiceQuestions.Count)
        {
            actor.OutputHandler.Send($"You must enter a valid multiple choice text question number between {1.ToString("N0", actor).ColourValue()} and {_multipleChoiceQuestions.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(_multipleChoiceQuestions.ElementAt(index - 1).Show(actor));
            return true;
        }

        _multipleChoiceQuestions.ElementAt(index - 1).BuildingCommand(actor, command);
        return true;
    }

    private bool BuildingCommandText(ICharacter actor, StringStack command)
    {
        if (!CanEditStructure)
        {
            actor.OutputHandler.Send("This event's questions are locked while it is ready, finished, or already answered.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which text question do you want to edit?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index) || index < 1 || index > _freeTextQuestions.Count)
        {
            actor.OutputHandler.Send($"You must enter a valid free text question number between {1.ToString("N0", actor).ColourValue()} and {_freeTextQuestions.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(_freeTextQuestions.ElementAt(index - 1).Show(actor));
            return true;
        }
        _freeTextQuestions.ElementAt(index - 1).BuildingCommand(actor, command);
        return true;
    }

    private bool BuildingCommandRemoveMultiQuestion(ICharacter actor, StringStack command)
    {
        if (!CanEditStructure)
        {
            actor.OutputHandler.Send("This event's questions are locked while it is ready, finished, or already answered.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which multiple choice question do you want to remove?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index) || index < 1 || index > _multipleChoiceQuestions.Count)
        {
            actor.OutputHandler.Send($"You must enter a valid multiple choice text question number between {1.ToString("N0", actor).ColourValue()} and {_multipleChoiceQuestions.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        IScriptedEventMultipleChoiceQuestion question = _multipleChoiceQuestions.ElementAt(index - 1);
        ClearBranchesTo(question);
        _multipleChoiceQuestions.Remove(question);
        question.Delete();
        RenumberQuestions();
        actor.OutputHandler.Send($"You delete the {index.ToOrdinal().ColourValue()} multiple choice question.");
        return true;
    }

    private int NextQuestionOrder => Questions.Select(x => x.DisplayOrder).DefaultIfEmpty(0).Max() + 1;

    private void RenumberQuestions()
    {
        int order = 1;
        foreach (IScriptedEventQuestion question in Questions.ToList())
        {
            if (question is IScriptedEventMultipleChoiceQuestion multipleChoice)
            {
                multipleChoice.SetDisplayOrder(order++);
            }
            else if (question is IScriptedEventFreeTextQuestion freeText)
            {
                freeText.SetDisplayOrder(order++);
            }
        }
    }

    private void ClearBranchesTo(IScriptedEventQuestion removedQuestion)
    {
        foreach (IScriptedEventMultipleChoiceQuestionAnswer answer in _multipleChoiceQuestions.SelectMany(x => x.Answers))
        {
            bool refersToRemovedQuestion = removedQuestion is IScriptedEventMultipleChoiceQuestion
                ? answer.NextMultipleChoiceQuestionId == removedQuestion.Id
                : answer.NextFreeTextQuestionId == removedQuestion.Id;
            if (refersToRemovedQuestion)
            {
                answer.SetBranch(null, false);
            }
        }
    }

    private bool BuildingCommandAddFreeQuestion(ICharacter actor, StringStack command)
    {
        if (!CanEditStructure)
        {
            actor.OutputHandler.Send("This event's questions are locked while it is ready, finished, or already answered.");
            return false;
        }

        actor.OutputHandler.Send("Enter the text that will be shown to the player in the editor below.");
        actor.EditorMode(AddFreeQuestionPost, AddFreeQuestionCancel, 1.0, suppliedArguments: new object[] { actor });
        return true;
    }

    private void AddFreeQuestionCancel(IOutputHandler handler, object[] args)
    {
        handler.Send("You decide not to create a new question.");
    }

    private void AddFreeQuestionPost(string text, IOutputHandler handler, object[] args)
    {
        if (!CanEditStructure)
        {
            handler.Send("This event's questions became locked before the editor was submitted.");
            return;
        }

        ScriptedEventFreeTextQuestion newQuestion = new(this, text, NextQuestionOrder);
        _freeTextQuestions.Add(newQuestion);
        handler.Send($"You add a new free text question at sequence position {newQuestion.DisplayOrder.ToString("N0", ((ICharacter)args[0])).ColourValue()}.");
    }

    private bool BuildingCommandAddMultiQuestion(ICharacter actor, StringStack command)
    {
        if (!CanEditStructure)
        {
            actor.OutputHandler.Send("This event's questions are locked while it is ready, finished, or already answered.");
            return false;
        }

        actor.OutputHandler.Send("Enter the text that will be shown to the player in the editor below.");
        actor.EditorMode(AddMultiQuestionPost, AddMultiQuestionCancel, 1.0, suppliedArguments: new object[] { actor });
        return true;
    }

    private void AddMultiQuestionCancel(IOutputHandler handler, object[] args)
    {
        handler.Send("You decide not to create a new question.");
    }

    private void AddMultiQuestionPost(string text, IOutputHandler handler, object[] args)
    {
        if (!CanEditStructure)
        {
            handler.Send("This event's questions became locked before the editor was submitted.");
            return;
        }

        ScriptedEventMultipleChoiceQuestion newQuestion = new(this, text, NextQuestionOrder);
        _multipleChoiceQuestions.Add(newQuestion);
        handler.Send($"You add a new multiple choice question at sequence position {newQuestion.DisplayOrder.ToString("N0", ((ICharacter)args[0])).ColourValue()}.");
    }

    private bool BuildingCommandRemoveFreeTextQuestion(ICharacter actor, StringStack command)
    {
        if (!CanEditStructure)
        {
            actor.OutputHandler.Send("This event's questions are locked while it is ready, finished, or already answered.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which free text question do you want to remove?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int index) || index < 1 || index > _freeTextQuestions.Count)
        {
            actor.OutputHandler.Send($"You must enter a valid free text text question number between {1.ToString("N0", actor).ColourValue()} and {_freeTextQuestions.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        IScriptedEventFreeTextQuestion question = _freeTextQuestions.ElementAt(index - 1);
        ClearBranchesTo(question);
        _freeTextQuestions.Remove(question);
        question.Delete();
        RenumberQuestions();
        actor.OutputHandler.Send($"You delete the {index.ToOrdinal().ColourValue()} free text question.");
        return true;
    }

    private bool BuildingCommandAutoAssign(ICharacter actor)
    {
        if (!IsTemplate || (CharacterFilterProg is null && AudienceRoomId is null))
        {
            actor.OutputHandler.Send("Select a template with a character filter or room attendance rule first.");
            return false;
        }
        if (!ValidateConfiguration(out var error))
        {
            actor.OutputHandler.Send(error.ColourError());
            return false;
        }
        return StartRecipientScan(actor, null, preview => ProposeRecipientAssignment(actor, preview));
    }

    private void ProposeRecipientAssignment(ICharacter actor,
        IReadOnlyList<(long CharacterId, string Name, bool Eligible, string Reason)> preview)
    {
        var approved = preview.Where(x => x.Eligible).Select(x => x.CharacterId).ToHashSet();
        var revision = _audienceRevision;
        var filterSource = CharacterFilterProg?.FunctionText;
        actor.OutputHandler.Send(DescribeRecipients(actor, preview));
        if (approved.Count == 0) return;
        actor.OutputHandler.Send($"Assign copies to these {approved.Count.ToString("N0", actor)} characters? {Accept.StandardAcceptPhrasing}");
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            AcceptAction = _ =>
            {
                if (!IsTemplate || revision != _audienceRevision || filterSource != CharacterFilterProg?.FunctionText ||
                    !ValidateConfiguration(out _))
                {
                    actor.OutputHandler.Send("The template changed and can no longer be assigned.");
                    return;
                }
                StartRecipientScan(actor, approved, results => FinishRecipientAssignment(actor, approved.Count, results));
            },
            RejectAction = _ => actor.OutputHandler.Send("You cancel the assignment."),
            ExpireAction = () => actor.OutputHandler.Send("The assignment preview expired."),
            DescriptionString = "Assigning scripted events"
        }), TimeSpan.FromSeconds(120));
    }

    internal static bool TryParseAudienceDuration(string input, out TimeSpan duration)
    {
        return (TimeSpan.TryParse(input, CultureInfo.InvariantCulture, out duration) ||
                TimeSpanParserUtil.TimeSpanParser.TryParse(input, TimeSpanParserUtil.Units.Minutes,
                    TimeSpanParserUtil.Units.Seconds, out duration)) &&
               duration > TimeSpan.Zero && duration <= TimeSpan.FromDays(30);
    }

    private bool BuildingCommandChargen(ICharacter actor, StringStack command)
    {
        if (!IsTemplate)
        {
            actor.OutputHandler.Send("Select a scripted event template to configure assignment after chargen.");
            return false;
        }

        string setting = command.PopForSwitch();
        const string syntax = "Use #3chargen on#0, #3chargen on until <date or duration>#0, or #3chargen off#0.";
        if (setting is not ("on" or "off") || (setting == "off" && !command.IsFinished))
        {
            actor.OutputHandler.Send(syntax.SubstituteANSIColour());
            return false;
        }

        DateTime? cutoff = null;
        if (!command.IsFinished)
        {
            if (command.PopForSwitch() != "until" ||
                !DateUtilities.TryParseDateTimeOrRelative(command.SafeRemainingArgument, actor.Account, true, out var date))
            {
                actor.OutputHandler.Send(syntax.SubstituteANSIColour());
                return false;
            }

            // Keep a relative deadline at the same second displayed to builders and persisted across restarts.
            cutoff = date.AddTicks(-(date.Ticks % TimeSpan.TicksPerSecond));
        }

        if (setting == "on" && !ValidateConfiguration(out var error))
        {
            actor.OutputHandler.Send(error.ColourError());
            return false;
        }

        AssignOnChargen = setting == "on";
        ChargenAssignmentUntilUtc = cutoff;
        Changed = true;
        if (cutoff is {} until)
        {
            actor.OutputHandler.Send($"Only matching characters approved before {until.GetLocalDateString(actor).ColourValue()} will receive a copy.");
            return true;
        }

        actor.OutputHandler.Send(AssignOnChargen
            ? "Newly approved characters who meet this template's audience rules will receive a copy."
            : "This template will no longer assign copies after character creation.");
        return true;
    }

    private bool BuildingCommandAttendance(ICharacter actor, StringStack command)
    {
		if (!IsTemplate)
		{
			actor.OutputHandler.Send("Attendance selection can only be configured on a scripted event template.");
			return false;
		}
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Use attendance clear, or attendance room <id> include|exclude last <duration> or attendance room <id> include|exclude between <UTC start> and <UTC end>.");
			return false;
		}
		string operation = command.PopForSwitch();
		if (operation == "clear")
		{
			SetAudienceRoomWindow(null, null, null, 0);
			actor.OutputHandler.Send("This template no longer filters recipients by room attendance.");
			return true;
		}
		if (operation != "room" || !long.TryParse(command.PopSpeech(), out long roomId) || Gameworld.Rooms.Get(roomId) is null)
		{
			actor.OutputHandler.Send("Specify a valid room id.");
			return false;
		}
		string mode = command.PopForSwitch();
		int attendanceMode = mode switch { "include" => 1, "exclude" => 2, _ => 0 };
		if (attendanceMode == 0)
		{
			actor.OutputHandler.Send("Choose include or exclude.");
			return false;
		}
		string windowType = command.PopForSwitch();
		DateTime startUtc;
		DateTime endUtc;
		if (windowType == "last")
		{
			if (!TryParseAudienceDuration(command.SafeRemainingArgument, out TimeSpan duration))
			{
				actor.OutputHandler.Send("The lookback duration must be greater than zero and no longer than the 30 days of retained room history.");
				return false;
			}
			endUtc = DateTime.UtcNow;
			startUtc = endUtc - duration;
		}
		else if (windowType == "between")
		{
			string remaining = command.SafeRemainingArgument;
			int andIndex = remaining.IndexOf(" and ", StringComparison.OrdinalIgnoreCase);
			if (andIndex < 0 ||
			    !DateTimeOffset.TryParse(remaining[..andIndex], CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTimeOffset parsedStart) ||
			    !DateTimeOffset.TryParse(remaining[(andIndex + 5)..], CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTimeOffset parsedEnd))
			{
				actor.OutputHandler.Send("Provide two UTC ISO date-times separated by 'and', such as 2026-12-01T10:00:00Z and 2026-12-02T10:00:00Z.");
				return false;
			}
			startUtc = parsedStart.UtcDateTime;
			endUtc = parsedEnd.UtcDateTime;
		}
		else
		{
			actor.OutputHandler.Send("Choose last <duration> or between <UTC start> and <UTC end>.");
			return false;
		}
		if (startUtc >= endUtc || endUtc > DateTime.UtcNow)
		{
			actor.OutputHandler.Send("The attendance window must end at or before now and start before it ends.");
			return false;
		}
		CharacterRoomPresenceRecorder.StartTracking();
		if (startUtc < CharacterRoomPresenceRecorder.TrackingFloorUtc)
		{
			actor.OutputHandler.Send($"Room attendance is only known from {CharacterRoomPresenceRecorder.TrackingFloorUtc.ToString("u", CultureInfo.InvariantCulture)} UTC. Choose a window starting after that time.");
			return false;
		}
		SetAudienceRoomWindow(roomId, startUtc, endUtc, attendanceMode);
		actor.OutputHandler.Send($"This template will {mode} characters who were in {(Gameworld.Rooms.Get(roomId) ?? throw new InvalidOperationException($"Missing room #{roomId}.")).HowSeen(actor)} between {startUtc.ToString("u", CultureInfo.InvariantCulture)} and {endUtc.ToString("u", CultureInfo.InvariantCulture)} UTC.");
		return true;
    }

    private bool BuildingCommandPreview(ICharacter actor)
    {
        if (!IsTemplate)
        {
            actor.OutputHandler.Send("Select a template to preview its recipients.");
            return false;
        }
        return StartRecipientScan(actor, null, recipients => actor.OutputHandler.Send(DescribeRecipients(actor, recipients)));
    }

    private string DescribeRecipients(ICharacter actor, IReadOnlyList<(long CharacterId, string Name, bool Eligible, string Reason)> recipients)
    {
        var lines = new StringBuilder();
        lines.AppendLine($"Recipients for {Name.ColourName()}. {recipients.Count(x => x.Eligible).ToString("N0", actor)} eligible.");
        if (AudienceRoomId is {} roomId)
            lines.AppendLine($"Room #{roomId.ToString("N0", actor)}, {AudienceRoomStartUtc:u} to {AudienceRoomEndUtc:u} (UTC).");
        lines.Append(StringUtilities.GetTextTable(recipients.Select(x => new List<string>
            { x.CharacterId.ToString("N0", actor), x.Name, x.Reason }), new List<string> { "Id", "Name", "Eligibility" }, actor, Telnet.Green));
        return lines.ToString();
    }

    private bool BuildingCommandCharacter(ICharacter actor, StringStack command)
    {
        if (IsTemplate)
        {
            actor.OutputHandler.Send("Templates cannot be assigned to characters. Clone the scripted event and assign that to someone instead.");
            return false;
        }

        if (IsFinished)
        {
            actor.OutputHandler.Send("You can't reassign finished scripted events.");
            return false;
        }

        if (HasProgress)
        {
            actor.OutputHandler.Send("You cannot reassign a scripted event after a character has answered any part of it.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which character do you want to assign this scripted event to?");
            return false;
        }

        ICharacter? target;
        if (long.TryParse(command.SafeRemainingArgument, out long id))
        {
            target = Gameworld.TryGetCharacter(id, true);
            if (target is null)
            {
                actor.OutputHandler.Send("There is no such character with that id.");
                return false;
            }
        }
        else
        {
            target = Gameworld.TryPlayerCharacterByName(command.SafeRemainingArgument);
            if (target is null)
            {
                actor.OutputHandler.Send("There is no such character by that name.");
                return false;
            }
        }

        if (!TryAssign(target, out _, out var failure))
        {
            actor.OutputHandler.Send(failure);
            return false;
        }
        actor.OutputHandler.Send($"This scripted event is now assigned to {target.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullWithNickname).ColourName()} ({target.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreSelf)}).");
        return true;
    }

    private bool BuildingCommandFilterProg(ICharacter actor, StringStack command)
    {
        if (!IsTemplate)
        {
            actor.OutputHandler.Send("Only template scripted events may have a filter prog assigned.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog should be used to automatically assign this scripted event to characters?");
            return false;
        }

        IFutureProg? prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument, ProgVariableTypes.Boolean, new List<ProgVariableTypes> { ProgVariableTypes.Character }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        CharacterFilterProg = prog;
        _audienceRevision++;
        Changed = true;
        actor.OutputHandler.Send($"This scripted event template will now use the {prog.MXPClickableFunctionName()} prog to assign to characters.");
        return true;
    }

    private bool BuildingCommandIsReady(ICharacter actor)
    {
        if (IsReady)
        {
            if (IsFinished && !IsTemplate)
            {
                actor.OutputHandler.Send("You cannot unready a finished non-template scripted event.");
                return false;
            }

            if (HasProgress)
            {
                actor.OutputHandler.Send("You cannot unready a scripted event after the character has begun answering it.");
                return false;
            }

            IsReady = false;
            Gameworld.Scheduler.Destroy(this);
            Changed = true;
            actor.OutputHandler.Send("This scripted event is no longer ready.");
            return true;
        }

        if (IsTemplate)
        {
            actor.OutputHandler.Send("You cannot make templates ready. Clone a scripted event and assign it to a character.");
            return false;
        }

        if (Character is null)
        {
            actor.OutputHandler.Send("You must first assign the scripted event to a character.");
            return false;
        }

        if (!ValidateConfiguration(out string configurationError))
        {
            actor.OutputHandler.Send(configurationError.ColourError());
            return false;
        }

        IsReady = true;
        Changed = true;
        NotifyOnlineRecipient();
        ScheduleEligibilityNotification();
        actor.OutputHandler.Send("This scripted event is now ready and will be triggered when appropriate.");
        return true;
    }

    private bool BuildingCommandEarliestDate(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What date should this scripted event wait for before executing?");
            return false;
        }

        if (!DateUtilities.TryParseDateTimeOrRelative(command.SafeRemainingArgument, actor.Account, true, out DateTime dt))
        {
            actor.OutputHandler.Send("That is not a valid date.");
            return false;
        }

        DateTime now = DateTime.UtcNow;
        if (dt < now)
        {
            dt = now;
        }

        DateTime previousDate = EarliestDate;
        EarliestDate = dt;
        Changed = true;
        if (IsReady)
        {
            ScheduleEligibilityNotification();
            if (previousDate > now && dt <= now)
            {
                NotifyOnlineRecipient();
            }
        }
        actor.OutputHandler.Send($"This scripted event will be available from {(dt == now ? "right now".ColourValue() : dt.GetLocalDateString(actor, true).ColourValue())}.");
        return true;
    }

    private bool BuildingCommandTemplate(ICharacter actor)
    {
        if (IsTemplate)
        {
            IsTemplate = false;
            _audienceRevision++;
            AssignOnChargen = false;
            ChargenAssignmentUntilUtc = null;
            Changed = true;
            actor.OutputHandler.Send($"This scripted event is no longer a template.");
            return true;
        }

        if (Character is not null)
        {
            ScriptedEvent newTemplate = CopyEvents([null], true).Single();
            actor.RemoveAllEffects<BuilderEditingEffect<IScriptedEvent>>();
            actor.AddEffect(new BuilderEditingEffect<IScriptedEvent>(actor) { EditingItem = newTemplate });
            actor.OutputHandler.Send($"You create a new scripted event template from the scripted event you were editing, with new ID #{newTemplate.Id.ToString("N0", actor)}. You are now editing the new scripted event.");
            return true;
        }

        IsTemplate = true;
        _audienceRevision++;
        Changed = true;
        actor.OutputHandler.Send($"This scripted event is now a template.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to this scripted event?");
            return false;
        }

        _name = command.SafeRemainingArgument.TitleCase();
        Changed = true;
        actor.OutputHandler.Send($"You rename this scripted event to {Name.ColourName()}.");
        return true;
    }

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Scripted Event #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine($"Is Template: {IsTemplate.ToColouredString()}");
        if (IsTemplate)
        {
            sb.AppendLine($"Assign after chargen: {AssignOnChargen.ToColouredString()}");
            if (ChargenAssignmentUntilUtc is {} cutoff)
            {
                var expired = cutoff <= DateTime.UtcNow ? " (expired)".ColourError() : string.Empty;
                sb.AppendLine($"Assign to characters approved before: {cutoff.GetLocalDateString(actor).ColourValue()}{expired}");
            }
        }
        sb.AppendLine($"Ready For Use: {IsReady.ToColouredString()}");
        sb.AppendLine($"Is Finished: {IsFinished.ToColouredString()}");
        sb.AppendLine($"Earliest Date: {EarliestDate.GetLocalDateString(actor, true).ColourValue()}");
        sb.AppendLine($"Character Filter Prog: {CharacterFilterProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Source Template: {SourceTemplateId?.ToString("N0", actor).ColourValue() ?? "None".ColourError()}");
        if (AudienceRoomId is { } roomId && AudienceRoomStartUtc is { } startUtc && AudienceRoomEndUtc is { } endUtc)
        {
            string mode = AudienceAttendanceMode == 1 ? "Include" : "Exclude";
            sb.AppendLine($"Room Audience: {mode.ColourValue()} characters in {Gameworld.Rooms.Get(roomId)?.HowSeen(actor) ?? $"room #{roomId:N0}"} from {startUtc.ToString("u", CultureInfo.InvariantCulture)} to {endUtc.ToString("u", CultureInfo.InvariantCulture)} UTC");
        }
        else
        {
            sb.AppendLine($"Room Audience: {"None".ColourError()}");
        }
        if (!IsTemplate)
        {
            if (Character is null)
            {
                sb.AppendLine($"Assigned Character: {"None".ColourError()}");
            }
            else
            {
                sb.AppendLine($"Assigned Character: {Character.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName).ColourName()} ({Character.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreSelf)}) [#{Character.Id.ToString("N0", actor)}]");
            }
        }

        sb.AppendLine();
        sb.AppendLine("Question Sequence".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
        List<IScriptedEventQuestion> questions = Questions.ToList();
        for (int questionIndex = 0; questionIndex < questions.Count; questionIndex++)
        {
            IScriptedEventQuestion question = questions[questionIndex];
            sb.AppendLine();
            sb.AppendLine($"Question #{(questionIndex + 1).ToString("N0", actor)} ({(question is IScriptedEventMultipleChoiceQuestion ? "multiple choice" : "free text")})".GetLineWithTitle(actor, Telnet.BoldCyan, Telnet.BoldWhite));
            sb.AppendLine(question.Question.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));

            if (question is IScriptedEventMultipleChoiceQuestion multipleChoice)
            {
                if (multipleChoice.ConsequenceState == 1)
                {
                    sb.AppendLine();
                    sb.AppendLine($"CONSEQUENCE NEEDS REVIEW: selected {multipleChoice.ChosenAnswer?.DescriptionBeforeChoice ?? "unknown answer"}. Use scriptedevent set acknowledge {questionIndex + 1} <reason> after reviewing the existing world state.".ColourError());
                }

                sb.AppendLine();
                sb.AppendLine(StringUtilities.GetTextTable(
                    multipleChoice.Answers.Select((item, answerIndex) => new List<string>
                    {
                        (answerIndex + 1).ToString("N0", actor),
                        item.AnswerFilterProg?.MXPClickableFunctionName() ?? "",
                        item.AfterChoiceProg?.MXPClickableFunctionName() ?? "",
                        DescribeBranch(item, questions, actor),
                        item.DescriptionBeforeChoice,
                        (multipleChoice.ChosenAnswer == item).ToColouredString()
                    }),
                    new List<string>
                    {
                        "Answer",
                        "Filter",
                        "Prog",
                        "Next",
                        "Before Desc",
                        "Chosen?"
                    },
                    actor,
                    Telnet.BoldCyan,
                    3
                ));
            }
            else if (question is IScriptedEventFreeTextQuestion freeText && !IsTemplate)
            {
                sb.AppendLine();
                if (freeText.IsAnswered)
                {
                    sb.AppendLine("Answer");
                    sb.AppendLine();
                    sb.AppendLine(freeText.Answer.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
                }
                else
                {
                    sb.AppendLine("Not Yet Answered".ColourCommand());
                }
            }
        }
        return sb.ToString();
    }

    private static string DescribeBranch(IScriptedEventMultipleChoiceQuestionAnswer answer,
        IReadOnlyList<IScriptedEventQuestion> questions, ICharacter actor)
    {
        if (answer.EndsEvent)
        {
            return "End";
        }

        IScriptedEventQuestion? target = answer.NextMultipleChoiceQuestionId is long multipleChoiceId
            ? questions.OfType<IScriptedEventMultipleChoiceQuestion>().FirstOrDefault(x => x.Id == multipleChoiceId)
            : answer.NextFreeTextQuestionId is long freeTextId
                ? questions.OfType<IScriptedEventFreeTextQuestion>().FirstOrDefault(x => x.Id == freeTextId)
                : null;
        if (target is null)
        {
            return answer.NextMultipleChoiceQuestionId.HasValue || answer.NextFreeTextQuestionId.HasValue ? "Invalid target" : "Next";
        }

        for (int i = 0; i < questions.Count; i++)
        {
            if (ReferenceEquals(questions[i], target))
            {
                return $"Question #{(i + 1).ToString("N0", actor)}";
            }
        }

        return "Invalid target";
    }

    public override void Save()
    {
        Models.ScriptedEvent? dbitem = FMDB.Context.ScriptedEvents.Find(Id);
        if (dbitem is null)
        {
            throw new ApplicationException($"ScriptedEvent {Id:N0} Named \"{Name}\" could not find itself in the database during save.");
        }
        dbitem.Name = Name;
        dbitem.IsReady = IsReady;
        dbitem.IsFinished = IsFinished;
        dbitem.IsTemplate = IsTemplate;
        dbitem.AssignOnChargen = IsTemplate && AssignOnChargen;
        dbitem.ChargenAssignmentUntilUtc = dbitem.AssignOnChargen ? ChargenAssignmentUntilUtc : null;
        dbitem.CharacterId = _characterId;
        dbitem.CharacterFilterProgId = CharacterFilterProg?.Id;
        dbitem.EarliestDate = EarliestDate;
        dbitem.SourceTemplateId = SourceTemplateId;
        dbitem.AudienceRoomId = AudienceRoomId;
        dbitem.AudienceRoomStartUtc = AudienceRoomStartUtc;
        dbitem.AudienceRoomEndUtc = AudienceRoomEndUtc;
        dbitem.AudienceAttendanceMode = AudienceAttendanceMode;
        Changed = false;
    }
}
