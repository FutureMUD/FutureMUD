using MudSharp.Database;
using MudSharp.Framework.Save;
using System.Numerics;

namespace MudSharp.RPG.ScriptedEvents
{
    internal class ScriptedEventMultipleChoiceQuestion : SaveableItem, IScriptedEventMultipleChoiceQuestion
    {
        private readonly IScriptedEvent _owner;

        public ScriptedEventMultipleChoiceQuestion(Models.ScriptedEventMultipleChoiceQuestion question, IFuturemud gameworld, IScriptedEvent owner)
        {
            _owner = owner;
            Gameworld = gameworld;
            _id = question.Id;
            _name = "Question";
            Question = question.Question;
            DisplayOrder = question.DisplayOrder;
            ConsequenceState = question.ConsequenceState;
            foreach (Models.ScriptedEventMultipleChoiceQuestionAnswer dbanswer in question.Answers.OrderBy(x => x.Id))
            {
                ScriptedEventMultipleChoiceQuestionAnswer answer = new(dbanswer, gameworld, () => CanEditStructure);
                _answers.Add(answer);
                if (question.ChosenAnswerId == answer.Id)
                {
                    ChosenAnswer = answer;
                }
            }
        }

        public ScriptedEventMultipleChoiceQuestion(IScriptedEvent scriptedEvent, string question, int displayOrder = 0)
        {
            _owner = scriptedEvent;
            Gameworld = scriptedEvent.Gameworld;
            _name = "Question";
            Question = question;
            DisplayOrder = displayOrder;
            using (new FMDB())
            {
                Models.ScriptedEventMultipleChoiceQuestion dbitem = new()
                {
                    Question = question,
                    DisplayOrder = displayOrder,
                    ScriptedEventId = scriptedEvent.Id,
                };
                FMDB.Context.ScriptedEventMultipleChoiceQuestions.Add(dbitem);
                FMDB.Context.SaveChanges();
                _id = dbitem.Id;
            }
        }

        public void Delete()
        {
            if (!CanEditStructure)
            {
                throw new InvalidOperationException("A scripted event question cannot be deleted after the character has answered any part of it.");
            }

            Gameworld.SaveManager.Abort(this);
            if (_id != 0)
            {
                using (new FMDB())
                {
                    Gameworld.SaveManager.Flush();
                    Models.ScriptedEventMultipleChoiceQuestion dbitem = FMDB.Context.ScriptedEventMultipleChoiceQuestions.Find(Id);
                    if (dbitem != null)
                    {
                        FMDB.Context.ScriptedEventMultipleChoiceQuestions.Remove(dbitem);
                        FMDB.Context.SaveChanges();
                    }
                }
            }
        }

        public string Question { get; private set; }
        public bool CanEditStructure => _owner.CanEditStructure;
        public int DisplayOrder { get; private set; }
        public bool IsAnswered => ChosenAnswer is not null;
        public IScriptedEventMultipleChoiceQuestionAnswer ChosenAnswer { get; private set; }
        public int ConsequenceState { get; private set; }

        public void MarkConsequencePending()
        {
            ConsequenceState = 1;
            Changed = true;
        }

        public void MarkConsequenceCompleted()
        {
            ConsequenceState = 2;
            Changed = true;
        }

        public void MarkConsequenceUncertain()
        {
            // Pending and uncertain share the durable state. Neither state is replayed automatically.
            ConsequenceState = 1;
            Changed = true;
        }

        private readonly List<IScriptedEventMultipleChoiceQuestionAnswer> _answers = new();
        public IEnumerable<IScriptedEventMultipleChoiceQuestionAnswer> Answers => _answers;

        public void ChooseAnswer(IScriptedEventMultipleChoiceQuestionAnswer answer)
        {
            ChosenAnswer = answer;
            Changed = true;
        }

		internal void AcceptPersistedChoice(IScriptedEventMultipleChoiceQuestionAnswer answer, int state)
		{
			ChosenAnswer = answer;
			ConsequenceState = state;
		}

        public void SetDisplayOrder(int order)
        {
            if (!CanEditStructure || DisplayOrder == order)
            {
                return;
            }

            DisplayOrder = order;
            Changed = true;
        }

        public bool BuildingCommand(ICharacter actor, StringStack command)
        {
            if (!CanEditStructure)
            {
                actor.OutputHandler.Send("This event's questions are locked while it is ready, finished, or already answered.");
                return false;
            }

            switch (command.PopForSwitch())
            {
                case "question":
                    return BuildingCommandQuestion(actor);
                case "addanswer":
                    return BuildingCommandAddAnswer(actor, command);
                case "deleteanswer":
                case "removeanswer":
                case "delanswer":
                case "remanswer":
                    return BuildingCommandRemoveAnswer(actor, command);
                case "answer":
                    return BuildingCommandAnswer(actor, command);
                default:
                    actor.OutputHandler.Send(@"You can use the following options with this subcommand:

	#3question#0 - edit the question text
	#3addanswer#0 - adds a new answer
	#3removeanswer <##>#0 - removes an answer
	#3answer <##>#0 - shows detailed information about an answer
	#3answer <##> before#0 - edits the before text of an answer
	#3answer <##> after#0 - edits the after text of an answer
	#3answer <##> filter <prog>#0 - edits the filter prog of an answer
	#3answer <##> choice <prog>#0 - edits the on choice prog of an answer".SubstituteANSIColour());
                    return false;
            }
        }

        private bool BuildingCommandAnswer(ICharacter actor, StringStack command)
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which answer do you want to edit?");
                return false;
            }

            if (!int.TryParse(command.PopSpeech(), out int index) || index < 1 || index > _answers.Count)
            {
                actor.OutputHandler.Send($"You must enter a valid answer number between {1.ToString("N0", actor).ColourValue()} and {_answers.Count.ToString("N0", actor).ColourValue()}.");
                return false;
            }

            if (command.IsFinished)
            {
                actor.OutputHandler.Send(_answers.ElementAt(index - 1).Show(actor));
                return true;
            }
            _answers.ElementAt(index - 1).BuildingCommand(actor, command);
            return true;
        }

        private bool BuildingCommandRemoveAnswer(ICharacter actor, StringStack command)
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which answer do you want to remove?");
                return false;
            }

            if (!int.TryParse(command.PopSpeech(), out int index) || index < 1 || index > _answers.Count)
            {
                actor.OutputHandler.Send($"You must enter a valid answer question number between {1.ToString("N0", actor).ColourValue()} and {_answers.Count.ToString("N0", actor).ColourValue()}.");
                return false;
            }

            IScriptedEventMultipleChoiceQuestionAnswer answer = _answers.ElementAt(index - 1);
            _answers.Remove(answer);
            answer.Delete();
            actor.OutputHandler.Send($"You delete the {index.ToOrdinal().ColourValue()} answer.");
            return true;
        }

        private bool BuildingCommandAddAnswer(ICharacter actor, StringStack command)
        {
            actor.EditorModeMulti(AddAnswerPost, AddAnswerCancel, new List<string>
            {
                $"Enter the text shown to the character before they have made their choice below:\n{"You are now entering an editor, use @ on a blank line to exit and *help to see help.".Colour(Telnet.Yellow)}\n{CommonStringUtilities.GetWidthRuler(actor.Account.LineFormatLength).Colour(Telnet.Yellow)}",
                $"Enter the text shown to the character after they have locked in their choice below:\n{"You are now entering an editor, use @ on a blank line to exit and *help to see help.".Colour(Telnet.Yellow)}\n{CommonStringUtilities.GetWidthRuler(actor.Account.LineFormatLength).Colour(Telnet.Yellow)}",
            }, suppliedArguments: new[] { actor });
            return true;
        }

        private void AddAnswerPost(IEnumerable<string> text, IOutputHandler handler, object[] args)
        {
            ICharacter actor = (ICharacter)args[0];
            if (!CanEditStructure)
            {
                handler.Send("This event's answers became locked before the editor was submitted.");
                return;
            }

            string before = text.First();
            string after = text.Last();
            ScriptedEventMultipleChoiceQuestionAnswer newAnswer = new(before, after, this);
            _answers.Add(newAnswer);
            handler.Send($"You create a new answer at position {_answers.Count.ToString("N0", actor).ColourValue()}.");
        }

        private void AddAnswerCancel(IOutputHandler handler, object[] arg2)
        {
            handler.Send("You decide not to create a new answer.");
        }

        private bool BuildingCommandQuestion(ICharacter actor)
        {
            actor.OutputHandler.Send($"Replacing:\n\n{Question.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength)}\n\nEnter the question in the editor below:");
            actor.EditorMode(QuestionPost, QuestionCancel, 1.0);
            return true;
        }

        private void QuestionCancel(IOutputHandler handler, object[] arg2)
        {
            handler.Send("You decide not to change the question.");
        }

        private void QuestionPost(string text, IOutputHandler handler, object[] arg3)
        {
            if (!CanEditStructure)
            {
                handler.Send("This event's questions became locked before the editor was submitted.");
                return;
            }

            Question = text;
            Changed = true;
            handler.Send("You change the question text.");
        }

        public string Show(ICharacter actor)
        {
            StringBuilder sb = new();
            sb.AppendLine($"Question #{Id.ToString("N0", actor)}".GetLineWithTitle(actor, Telnet.Blue, Telnet.BoldWhite));
            sb.AppendLine($"Sequence position: {DisplayOrder.ToString("N0", actor).ColourValue()}");
            sb.AppendLine();
            sb.AppendLine("Question:");
            sb.AppendLine();
            sb.AppendLine(Question.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t"));
            sb.AppendLine();
            foreach (IScriptedEventMultipleChoiceQuestionAnswer answer in Answers)
            {
                sb.AppendLine($"Answer #{answer.Id.ToString("N0", actor)}".GetLineWithTitle(actor, Telnet.Blue, Telnet.BoldWhite));
                sb.AppendLine();
                sb.AppendLine($"Filter Prog: {answer.AnswerFilterProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
                sb.AppendLine($"On Choice Prog: {answer.AfterChoiceProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
                sb.AppendLine($"Is Chosen Answer: {(ChosenAnswer == answer).ToColouredString()}");
                sb.AppendLine();
                sb.AppendLine($"Description Before Choice:");
                sb.AppendLine();
                sb.AppendLine(answer.DescriptionBeforeChoice.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t"));
                sb.AppendLine();
                sb.AppendLine($"Description After Choice:");
                sb.AppendLine();
                sb.AppendLine(answer.DescriptionAfterChoice.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t"));
            }
            return sb.ToString();
        }

        public override void Save()
        {
            Models.ScriptedEventMultipleChoiceQuestion dbitem = FMDB.Context.ScriptedEventMultipleChoiceQuestions.Find(Id);
            dbitem.Question = Question;
            dbitem.DisplayOrder = DisplayOrder;
            dbitem.ChosenAnswerId = ChosenAnswer?.Id;
            dbitem.ConsequenceState = ConsequenceState;
            Changed = false;
        }

        public override string FrameworkItemType => "ScriptedEventMultipleChoiceQuestion";
    }
}
