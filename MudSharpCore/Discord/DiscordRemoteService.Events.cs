#nullable enable

using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.RPG.ScriptedEvents;
using CultureInfo = System.Globalization.CultureInfo;

namespace MudSharp.Discord;

internal sealed partial class DiscordRemoteService
{
	private const int EventTextLimit = 4000;
	private readonly Func<long, IReadOnlyDictionary<long, string>> _eventRecipients;
	private sealed record EventView(IScriptedEvent Assignment, ICharacter Character, string Recipient,
		IScriptedEventQuestion? Question, IReadOnlyList<IScriptedEventMultipleChoiceQuestionAnswer> Choices,
		string Token);

	private sealed record EventReply(EventView View, int Number, string Text, string Confirmation);

	private static IReadOnlyDictionary<long, string> EventRecipients(long accountId)
	{
		using (new FMDB())
		{
			return FMDB.Context.Characters.AsNoTracking()
				.Where(x => x.AccountId == accountId && !x.IsArchived && !x.NpcsCharacter.Any() && x.Guest == null &&
				            (x.Status == (int)CharacterStatus.Active || x.Status == (int)CharacterStatus.Retired))
				.Select(x => new { x.Id, x.Name })
				.ToDictionary(x => x.Id, x => x.Name);
		}
	}

	private static string EventText(string text) => ReportText(text.SubstituteANSIColour());

	private static int RequestedPage(JsonElement args, int count)
	{
		var page = 1;
		if (args.TryGetProperty("page", out var value) &&
		    !int.TryParse(value.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out page))
			throw new ArgumentException("Supply a positive page number.");

		if (page < 1 || page > count) throw new ArgumentException($"Choose a page from 1 to {count}.");
		return page;
	}

	private static List<string> EventPages(string text)
	{
		const int size = 3000;
		var pages = new List<string>();
		for (var start = 0; start < text.Length;)
		{
			var count = Math.Min(size, text.Length - start);
			if (start + count < text.Length)
			{
				var split = text.LastIndexOf('\n', start + count - 1, count);
				if (split >= start + size / 2) count = split - start + 1;
				else if (char.IsHighSurrogate(text[start + count - 1])) count--;
			}

			pages.Add(text.Substring(start, count));
			start += count;
		}

		return pages;
	}

	private string ListEvents(long accountId, JsonElement args, out DiscordEventControls? controls)
	{
		controls = null;
		const int pageSize = 5;
		var characters = _eventRecipients(accountId);
		var now = _utcNow();
		var available = _world.ScriptedEvents
			.Where(x => x.CharacterId is { } id && characters.ContainsKey(id) && ScriptedEventAvailability.IsDue(x, id, now))
			.OrderBy(x => x.BallotClosesUtc ?? DateTime.MaxValue)
			.ThenBy(x => x.Id)
			.ToList();
		if (available.Count == 0) return "You have no Scripted Events available.";

		var count = (available.Count + pageSize - 1) / pageSize;
		var page = RequestedPage(args, count);
		var entries = available.Skip((page - 1) * pageSize).Take(pageSize).ToArray();
		controls = new DiscordEventControls(DiscordEventPanel.Inbox, Page: page, Pages: count,
			Assignments: entries.Select(x => x.Id).ToArray());
		var lines = entries.Select(x => $"#{x.Id} · {ReportText(characters[x.CharacterId!.Value])} · {EventText(x.Name)}" +
		                               (x.BallotClosesUtc is { } closes ? $" · closes {closes:u}" : ""));
		return "Your Scripted Events · select an event or use /events show with the assignment ID\n" +
		       (count > 1 ? $"Page {page} of {count}\n" : "") + string.Join("\n", lines);
	}

	private EventView ReadEvent(JsonElement args, long accountId)
	{
		const string unavailable = "That event is unavailable. Use /events list for your current assignments.";
		if (!long.TryParse(TextArgument(args, "id"), NumberStyles.None, CultureInfo.InvariantCulture, out var id) ||
		    id <= 0 || _world.ScriptedEvents.Get(id) is not { CharacterId: { } recipient } assignment ||
		    !ScriptedEventAvailability.IsDue(assignment, recipient, _utcNow()) ||
		    !_eventRecipients(accountId).TryGetValue(recipient, out var name))
		{
			throw new ArgumentException(unavailable);
		}

		// Resolve the current player instance again, even if this assignment was previously viewed offline.
		var character = _world.TryGetCharacter(recipient, true);
		if (character is not { IsPlayerCharacter: true, IsGuest: false, Status: CharacterStatus.Active or CharacterStatus.Retired } ||
		    CharacterInstanceIdentityComparer.IdentityId(character) != recipient || character.Account?.Id != accountId)
		{
			throw new ArgumentException(unavailable);
		}

		var path = ScriptedEventQuestionPath.FindFirstUnanswered(assignment);
		if (path.BlockedByUncertainConsequence) throw new ArgumentException(ScriptedEventSession.UncertainMessage);
		if (path.Malformed || path.Question is null && !path.Complete)
			throw new ArgumentException("Staff need to review this event's question sequence.");
		var question = path.Question;
		var choices = question is IScriptedEventMultipleChoiceQuestion choice
			? ScriptedEventSession.GetEligibleAnswers(choice, character, id)
			: [];
		if (question is IScriptedEventMultipleChoiceQuestion && choices.Count == 0)
			throw new ArgumentException("No answers are available for this question. Please contact staff.");

		// The token binds displayed numbering to one assignment, path and set of visible responses.
		// It is a stale-view check. Ownership and eligibility are always evaluated independently.
		var token = Hash(JsonSerializer.Serialize(new
		{
			accountId, recipient, id, assignment.Name, assignment.BallotClosesUtc,
			choice = question is IScriptedEventMultipleChoiceQuestion,
			questionId = question?.Id, question?.Question,
			options = choices.Select(x => new
			{
				x.Id, x.DescriptionBeforeChoice, x.DescriptionAfterChoice, x.EndsEvent,
				x.NextMultipleChoiceQuestionId, x.NextFreeTextQuestionId,
				filter = x.AnswerFilterProg?.Id, prog = x.AfterChoiceProg?.Id,
				source = x.AfterChoiceProg?.FunctionText
			})
		}))[..20];
		return new EventView(assignment, character, name, question, choices, token);
	}

	private static string ShowEvent(EventView view, JsonElement args, out DiscordEventControls controls)
	{
		var assignment = view.Assignment;
		var body = new StringBuilder();
		if (assignment.BallotClosesUtc is { } closes)
		{
			body.AppendLine($"Closes {closes:u}. Your response is final.");
			body.AppendLine(ScriptedEventSession.BallotExplanation(assignment));
		}

		if (view.Question is { } question) body.AppendLine(EventText(question.Question));
		for (var i = 0; i < view.Choices.Count; i++)
			body.AppendLine($"\n{i + 1}. {EventText(view.Choices[i].DescriptionBeforeChoice)}");
		if (view.Question is null) body.AppendLine("All answers are recorded. Finish this event to add the journal entry.");
		var instruction = view.Question switch
		{
			null => "the word finish",
			IScriptedEventFreeTextQuestion => "your full text",
			_ => "an option number"
		};
		var pages = EventPages(body.ToString());
		var page = RequestedPage(args, pages.Count);
		var panel = view.Question switch
		{
			null => DiscordEventPanel.Finish,
			IScriptedEventFreeTextQuestion => DiscordEventPanel.FreeText,
			_ => DiscordEventPanel.MultipleChoice
		};
		controls = new DiscordEventControls(panel, assignment.Id, view.Token, view.Choices.Count, page, pages.Count);
		return $"#{assignment.Id} · {ReportText(view.Recipient)} · {EventText(assignment.Name)}\n" +
		       (pages.Count > 1 ? $"Page {page} of {pages.Count}\n" : "") + pages[page - 1] +
		       $"\nUse /events answer with ID {assignment.Id}, prompt {view.Token} and {instruction}.";
	}

	private EventReply PrepareEventReply(JsonElement args, long accountId)
	{
		var view = ReadEvent(args, accountId);
		if (!TextArgument(args, "prompt").Equals(view.Token, StringComparison.OrdinalIgnoreCase))
			throw new ArgumentException(ScriptedEventSession.StaleMessage);
		var text = TextArgument(args, "response");
		var number = 0;
		string answer;
		switch (view.Question)
		{
			case IScriptedEventMultipleChoiceQuestion:
				if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number) ||
				    number < 1 || number > view.Choices.Count)
					throw new ArgumentException("Choose an option number from your current question.");
				answer = $"Option {number} · {EventText(view.Choices[number - 1].DescriptionBeforeChoice)}";
				break;
			case IScriptedEventFreeTextQuestion:
				if (text.Length > EventTextLimit || text.Any(ch => char.IsControl(ch) && ch is not ('\t' or '\r' or '\n')))
					throw new ArgumentException("Use up to 4,000 characters of plain text or use the in-game editor.");
				answer = ReportText(text);
				break;
			default:
				if (!text.Equals("finish", StringComparison.OrdinalIgnoreCase))
					throw new ArgumentException("Use finish to record the completed event in your journal.");
				answer = "Finish and journal this event.";
				break;
		}

		var confirmation = $"Confirm for {ReportText(view.Recipient)} · #{view.Assignment.Id} · {EventText(view.Assignment.Name)}\n" +
		                   $"{answer}\nThis is final and may have immediate consequences.";
		if (confirmation.Length > 11000) throw new ArgumentException("This choice is too long to confirm safely. Use the in-game event menu.");
		return new EventReply(view, number, text, confirmation);
	}

	private string SubmitEventReply(EventReply reply, out DiscordEventControls? controls)
	{
		controls = null;
		var view = reply.View;
		var assignment = view.Assignment;
		var now = _utcNow();
		var result = "Response recorded.";
		switch (view.Question)
		{
			case IScriptedEventFreeTextQuestion text:
				if (!ScriptedEventSession.SubmitText(assignment, view.Character, text, reply.Text, now))
					throw new ArgumentException(ScriptedEventSession.StaleMessage);
				break;
			case IScriptedEventMultipleChoiceQuestion question:
				var submission = ScriptedEventSession.SubmitChoice(assignment, view.Character, question, view.Choices, reply.Number, now);
				if (submission == ScriptedEventSubmission.Uncertain)
					throw new ArgumentException(ScriptedEventSession.UncertainMessage);
				if (submission != ScriptedEventSubmission.Accepted)
					throw new ArgumentException(ScriptedEventSession.StaleMessage);
				result += "\n" + EventText(view.Choices[reply.Number - 1].DescriptionAfterChoice);
				if (result.Length > 10000)
				{
					var length = char.IsHighSurrogate(result[9999]) ? 9999 : 10000;
					result = result[..length].TrimEnd() + "\n[See your in-game journal for the full result.]";
				}
				break;
			default:
				if (!ScriptedEventAvailability.IsDue(assignment, CharacterInstanceIdentityComparer.IdentityId(view.Character), now) ||
				    !ScriptedEventQuestionPath.FindFirstUnanswered(assignment).Complete)
					throw new ArgumentException(ScriptedEventSession.StaleMessage);
				break;
		}

		if (!assignment.IsFinished)
		{
			var path = ScriptedEventQuestionPath.FindFirstUnanswered(assignment);
			if (path.Question is not null)
			{
				controls = new DiscordEventControls(DiscordEventPanel.Continue, assignment.Id);
				return $"{result}\nContinue with /events show {assignment.Id}.";
			}
			if (!path.Complete) return result + "\nStaff must review this event before you can continue.";
			assignment.SetFinished();
		}

		controls = new DiscordEventControls(DiscordEventPanel.Completed);
		return result + "\nEvent complete. The record is in your character's journal.";
	}
}
