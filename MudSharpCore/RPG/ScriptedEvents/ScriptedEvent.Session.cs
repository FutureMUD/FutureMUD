using Microsoft.EntityFrameworkCore;
using MudSharp.Database;

namespace MudSharp.RPG.ScriptedEvents;
#nullable enable
internal partial class ScriptedEvent
{
	public bool TryRecordChoice(long characterId, IScriptedEventMultipleChoiceQuestion question,
		IScriptedEventMultipleChoiceQuestionAnswer answer, DateTime now)
	{
		if (!ScriptedEventAvailability.IsDue(this, characterId, now) ||
		    question is not ScriptedEventMultipleChoiceQuestion concrete || !question.Answers.Contains(answer) ||
		    !ReferenceEquals(ScriptedEventQuestionPath.FindFirstUnanswered(this).Question, question))
		{
			return false;
		}

		if (Changed || question.Changed) Gameworld.SaveManager.Flush();
		var timed = BallotClosesUtc.HasValue;
		var state = !timed && answer.AfterChoiceProg is not null ? 1 : 2;
		DateTime? voted = timed ? now : null;
		using (new FMDB())
		{
			// A stale menu, confirmation or loaded copy cannot replace a choice or replay its prog.
			var accepted = FMDB.Context.ScriptedEventMultipleChoiceQuestions
				.Where(q => q.Id == question.Id && q.ScriptedEventId == Id && q.ChosenAnswerId == null &&
				            q.ScriptedEvent.CharacterId == characterId && q.ScriptedEvent.IsReady &&
				            !q.ScriptedEvent.IsTemplate && !q.ScriptedEvent.IsFinished && q.ScriptedEvent.EarliestDate <= now &&
				            (timed ? q.ScriptedEvent.BallotClosesUtc > now : q.ScriptedEvent.BallotClosesUtc == null) &&
				            q.Answers.Any(a => a.Id == answer.Id && (!timed || a.BallotOption != null)))
				.ExecuteUpdate(update => update
					.SetProperty(q => q.ChosenAnswerId, answer.Id)
					.SetProperty(q => q.VotedUtc, voted)
					.SetProperty(q => q.ConsequenceState, state)) == 1;
			if (accepted) concrete.AcceptPersistedChoice(answer, state);
			return accepted;
		}
	}

	public bool TryRecordText(long characterId, IScriptedEventFreeTextQuestion question, string text, DateTime now)
	{
		if (!ScriptedEventAvailability.IsDue(this, characterId, now) || BallotClosesUtc.HasValue ||
		    question is not ScriptedEventFreeTextQuestion concrete ||
		    !ReferenceEquals(ScriptedEventQuestionPath.FindFirstUnanswered(this).Question, question))
		{
			return false;
		}

		if (Changed || question.Changed) Gameworld.SaveManager.Flush();
		using (new FMDB())
		{
			var accepted = FMDB.Context.ScriptedEventFreeTextQuestions
				.Where(q => q.Id == question.Id && q.ScriptedEventId == Id && !q.IsAnswered &&
				            (q.Answer == null || q.Answer == "") && q.ScriptedEvent.CharacterId == characterId &&
				            q.ScriptedEvent.IsReady && !q.ScriptedEvent.IsTemplate && !q.ScriptedEvent.IsFinished &&
				            q.ScriptedEvent.BallotClosesUtc == null && q.ScriptedEvent.EarliestDate <= now)
				.ExecuteUpdate(update => update
					.SetProperty(q => q.Answer, text)
					.SetProperty(q => q.IsAnswered, true)) == 1;
			if (accepted) concrete.AcceptPersistedText(text);
			return accepted;
		}
	}

    public void SetFinished()
    {
        if (IsFinished) return;
        ICharacter character = (CharacterId is { } id ? Gameworld.TryGetCharacter(id, true) : null) ?? Character ?? throw new InvalidOperationException("A scripted event cannot be completed without its assigned character being loaded.");
        Gameworld.SaveManager.Flush();
        StringBuilder sb = new();
        sb.AppendLine($"{character.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName).ColourName()} had the {Name.ColourValue()} offline event.");
        int number = 0;
        foreach (IScriptedEventQuestion question in Questions)
        {
            if (!question.IsAnswered)
            {
                continue;
            }

            sb.AppendLine();
            sb.AppendLine($"Question #{(++number).ToString("N0", character)}".GetLineWithTitle(character.InnerLineFormatLength, character.Account.UseUnicode, Telnet.Cyan, Telnet.BoldWhite));
            sb.AppendLine();
            sb.AppendLine(question.Question.SubstituteANSIColour().Wrap(character.InnerLineFormatLength));
            sb.AppendLine();
            sb.AppendLine("Answered".GetLineWithTitle(character.InnerLineFormatLength, character.Account.UseUnicode, Telnet.BoldCyan, Telnet.BoldWhite));
            sb.AppendLine();
            if (question is IScriptedEventMultipleChoiceQuestion multipleChoice)
            {
                sb.AppendLine(multipleChoice.ChosenAnswer!.DescriptionBeforeChoice.SubstituteANSIColour().Wrap(character.InnerLineFormatLength));
                sb.AppendLine();
                sb.AppendLine("Result".GetLineWithTitle(character.InnerLineFormatLength, character.Account.UseUnicode, Telnet.BoldCyan, Telnet.BoldWhite));
                sb.AppendLine();
                sb.AppendLine(multipleChoice.ChosenAnswer.DescriptionAfterChoice.SubstituteANSIColour().Wrap(character.InnerLineFormatLength));
            }
            else if (question is IScriptedEventFreeTextQuestion freeText)
            {
                sb.AppendLine(freeText.Answer.SubstituteANSIColour().Wrap(character.InnerLineFormatLength));
            }
        }

        using (new FMDB())
        using (var transaction = FMDB.Context.Database.BeginTransaction())
        {
            var updated = FMDB.Context.ScriptedEvents.Where(x => x.Id == Id && !x.IsFinished)
                .ExecuteUpdate(update => update.SetProperty(x => x.IsFinished, true));
            if (updated == 1)
            {
                Models.AccountNote dbnote = new()
                {
                    AccountId = character.Account.Id,
                    CharacterId = CharacterInstanceIdentityComparer.IdentityId(character),
                    AuthorId = character.Account.Id,
                    IsJournalEntry = true,
                    TimeStamp = DateTime.UtcNow,
                    Subject = $"[Event] {Name}",
                    InGameTimeStamp = (character.Location?.DateTime() ?? Gameworld.Rooms.First().DateTime()).GetDateTimeString(),
                    Text = sb.ToString()
                };
                FMDB.Context.AccountNotes.Add(dbnote);
                FMDB.Context.SaveChanges();
            }

            transaction.Commit();
        }

        IsFinished = true;
        Gameworld.SaveManager.Abort(this);
    }

    public bool AcknowledgeConsequence(int questionNumber, ICharacter staff, string reason)
    {
        if (questionNumber < 1 || string.IsNullOrWhiteSpace(reason) || Character is not { } character)
        {
            return false;
        }

        IScriptedEventQuestion? question = Questions.Skip(questionNumber - 1).FirstOrDefault();
        if (question is not IScriptedEventMultipleChoiceQuestion multipleChoice ||
            multipleChoice.ChosenAnswer is null || multipleChoice.ConsequenceState != 1)
        {
            return false;
        }

        Gameworld.SaveManager.Flush();
        using (new FMDB())
        using (var transaction = FMDB.Context.Database.BeginTransaction())
        {
            var updated = FMDB.Context.ScriptedEventMultipleChoiceQuestions
                .Where(x => x.Id == multipleChoice.Id && x.ChosenAnswerId == multipleChoice.ChosenAnswer.Id && x.ConsequenceState == 1)
                .ExecuteUpdate(update => update.SetProperty(x => x.ConsequenceState, 2));
            if (updated != 1) return false;

            FMDB.Context.AccountNotes.Add(new Models.AccountNote
            {
                AccountId = character.Account.Id,
                CharacterId = CharacterInstanceIdentityComparer.IdentityId(character),
                AuthorId = staff.Account.Id,
                IsJournalEntry = false,
                TimeStamp = DateTime.UtcNow,
                Subject = $"[Event Recovery] {Name}",
                InGameTimeStamp = (character.Location?.DateTime() ?? Gameworld.Rooms.First().DateTime()).GetDateTimeString(),
                Text = $"{staff.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName)} acknowledged the uncertain consequence for question #{questionNumber} in scripted event {Name} (#{Id}). The on-choice prog was not replayed.\n\nReason: {reason}"
            });
            FMDB.Context.SaveChanges();
            transaction.Commit();
        }

        multipleChoice.MarkConsequenceCompleted();
        multipleChoice.Changed = false;
        Gameworld.SaveManager.Abort(multipleChoice);
        return true;
    }

}
