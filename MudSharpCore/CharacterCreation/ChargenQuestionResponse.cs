#nullable enable
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace MudSharp.CharacterCreation;

public sealed class ChargenQuestionResponse : IChargenQuestionResponse
{
	public long QuestionnaireId { get; set; }
	public string Questionnaire { get; set; } = "";
	public string JournalTitle { get; set; } = "";
	public bool Consolidate { get; set; }
	public bool ShowBenefits { get; set; }
	public bool AfterSkills { get; set; }
	public long QuestionId { get; set; }
	public int Revision { get; set; }
	public ChargenQuestionType Type { get; set; }
	public string QuestionName { get; set; } = "";
	public string Prompt { get; set; } = "";
	public string Text { get; set; } = "";
	public decimal? Number { get; set; }
	public List<ChargenAnswer> Choices { get; set; } = [];
	public List<ChargenBenefit> Benefits { get; set; } = [];
	public List<ChargenCreationProg> Programs { get; set; } = [];
	public bool AwaitingFollowUp { get; set; }
	public bool Journal { get; set; }
	public string FollowUp { get; set; } = "";
	[JsonIgnore] public IReadOnlyList<long> AnswerIds => Choices.Select(x => x.Id).ToArray();
	[JsonIgnore] public IReadOnlyList<string> AnswerNames => Choices.Select(x => x.Name).ToArray();

	internal bool ProgramsCurrent(IFuturemud world) => Programs.All(x => x.Matches(world.FutureProgs.Get(x.Id)));

	internal static string Fingerprint(IFutureProg prog) =>
		Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(prog.FunctionText ?? "")));

	// Refresh draft-only settings without mutating the original during a preview.
	// Once submitted, these settings (including placement) are part of the history.
	internal ChargenQuestionResponse InQuestionnaire(ChargenQuestionsStoryboard book, bool afterSkills)
	{
		if (Questionnaire == book.Name && JournalTitle == book.JournalTitle && Consolidate == book.Consolidate &&
		    ShowBenefits == book.ShowBenefits && AfterSkills == afterSkills) return this;
		var copy = (ChargenQuestionResponse)MemberwiseClone();
		copy.Questionnaire = book.Name;
		copy.JournalTitle = book.JournalTitle;
		copy.Consolidate = book.Consolidate;
		copy.ShowBenefits = book.ShowBenefits;
		copy.AfterSkills = afterSkills;
		return copy;
	}

	public string Describe(IFormatProvider provider, bool detailed = false)
	{
		if (Number is { } number)
		{
			var value = number.ToString(provider);
			if (Choices.FirstOrDefault() is not { } band) return value;
			return $"{value} — {band.Name} — {band.Tagline}" + (detailed ? $"\n{band.Description}" : "");
		}
		if (Type == ChargenQuestionType.Text) return Text;
		return string.Join("\n", Choices.Select((x, i) =>
			(Type == ChargenQuestionType.Ranked ? $"{(i + 1).ToString(provider)}. " : "") +
			$"{x.Name} — {x.Tagline}" + (detailed ? $"\n{x.Description}" : "")));
	}

	internal static ChargenQuestionResponse Capture(IFuturemud world, ChargenQuestionsStoryboard book,
		ChargenQuestion question, IEnumerable<ChargenAnswer> answers, string text = "", decimal? number = null)
	{
		var response = new ChargenQuestionResponse
		{
			QuestionnaireId = book.Id, Questionnaire = book.Name, JournalTitle = book.JournalTitle,
			Consolidate = book.Consolidate, ShowBenefits = book.ShowBenefits, QuestionId = question.Id,
			QuestionName = question.Name, Prompt = question.Prompt, Revision = question.Revision,
			Type = question.Type, Text = text, Number = number, Choices = answers.ToList()
		};
		var outcomes = new List<string>();
		void Apply(QuestionPayload payload, int rank)
		{
			response.Journal |= payload.Journal;
			if (!string.IsNullOrWhiteSpace(payload.FollowUp)) outcomes.Add(payload.FollowUp);
			if (payload.CreationProgId is { } id)
			{
				var prog = world.FutureProgs.Get(id);
				response.Programs.Add(new(id, prog == null ? "" : Fingerprint(prog)));
			}
			response.Benefits.AddRange(payload.Grants.Where(x => x.Rank == 0 || x.Rank == rank));
		}
		Apply(question, 0);
		for (var i = 0; i < response.Choices.Count; i++) Apply(response.Choices[i], i + 1);
		response.FollowUp = string.Join("\n\n", outcomes);
		return response;
	}
}

public sealed record ChargenCreationProg(long Id, string Hash)
{
	public bool Matches(IFutureProg? prog) =>
		prog != null && !prog.AcceptsAnyParameters && prog.ReturnType == ProgVariableTypes.Void &&
		prog.Parameters.SequenceEqual([ProgVariableTypes.Character]) &&
		ChargenQuestionResponse.Fingerprint(prog) == Hash;
}

internal sealed class ChargenQuestionnaireProgress
{
	public long Current { get; set; }
	public HashSet<ChargenStage> Reviews { get; set; } = [];
	public long CurrentQuestion { get; set; }
	public Dictionary<long, string> Completed { get; set; } = [];
	public List<ChargenQuestionResponse> Responses { get; set; } = [];
	public List<ChargenQuestionResponse> Pending { get; set; } = [];

	internal static string Stamp(ChargenQuestionsStoryboard book) => book.Revision + "/" +
		string.Join(",", book.OrderedQuestions().Select(x => $"{x.Id}.{x.Revision}"));

	public void Invalidate(long id)
	{
		Completed.Remove(id);
		var suspended = Responses.Where(x => x.QuestionnaireId == id).ToList();
		Pending.AddRange(suspended);
		Responses.RemoveAll(x => x.QuestionnaireId == id);
	}

	public ChargenQuestionResponse? Find(long id) => Responses.Find(x => x.QuestionId == id);

	public void Put(ChargenQuestionResponse answer)
	{
		Pending.RemoveAll(x => x.QuestionId == answer.QuestionId);
		Responses.RemoveAll(x => x.QuestionId == answer.QuestionId);
		Responses.Add(answer);
	}
}

internal sealed record QuestionOffer(ChargenQuestion Question, List<ChargenAnswer> Options)
{
	public bool ValidNumber(decimal number) => number >= Question.Minimum && number <= Question.Maximum &&
		Question.Increment > 0 && decimal.Round(number, Question.Precision) == number &&
		(number - Question.Minimum) % Question.Increment == 0;

	public List<ChargenAnswer> Ranges(decimal value) => Options.Where(x => x.From <= value && x.To >= value).ToList();

	public bool Accepts(ChargenQuestionResponse response)
	{
		if (response.QuestionId != Question.Id || response.Revision != Question.Revision || response.Type != Question.Type) return false;
		switch (Question.Type)
		{
			case ChargenQuestionType.Text:
				return response.Text.Length >= Question.Minimum && response.Text.Length <= Question.Maximum;
			case ChargenQuestionType.Numeric:
				return response.Number is { } number && ValidNumber(number) &&
					Ranges(number).Select(x => x.Id).SequenceEqual(response.Choices.Select(x => x.Id));
			default:
				return response.Choices.Count >= Question.Minimum && response.Choices.Count <= Question.Maximum &&
					response.Choices.DistinctBy(x => x.Id).Count() == response.Choices.Count &&
					response.Choices.All(x => Options.Any(y => y.Id == x.Id));
		}
	}

	internal static QuestionOffer? Evaluate(ChargenQuestion question, IChargen context)
	{
		bool Available(long? id, long? answerId = null)
		{
			if (id is null) return true;
			var label = $"Chargen question #{question.Id}" + (answerId == null ? "" : $", answer #{answerId}");
			try
			{
				var prog = context.Gameworld.FutureProgs.Get(id.Value);
				if (prog != null && prog.ReturnType == ProgVariableTypes.Boolean && !prog.AcceptsAnyParameters &&
				    prog.Parameters.SequenceEqual([ProgVariableTypes.Chargen]) &&
				    prog.ExecuteWithStatus(out var result, context) && result is bool value) return value;
			}
			catch (Exception ex)
			{
				// Eligibility errors should exclude only the affected candidate. Never
				// include exception text or applicant data in the staff diagnostic.
				label += $" ({ex.GetType().Name})";
			}
			context.Gameworld.SystemMessage($"{label} failed eligibility prog #{id}.");
			return false;
		}
		if (!Available(question.AvailabilityProgId)) return null;
		var options = question.OrderedAnswers().Where(x => Available(x.AvailabilityProgId, x.Id)).ToList();
		if (question.Type is not (ChargenQuestionType.Text or ChargenQuestionType.Numeric))
		{
			if (options.Count == 0) return null;
			if (options.Count < question.Minimum)
			{
				context.Gameworld.SystemMessage($"Chargen question #{question.Id} has too few eligible answers.");
				return null;
			}
		}
		return new(question, options);
	}
}
