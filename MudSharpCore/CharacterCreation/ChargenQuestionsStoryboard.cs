#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using MudSharp.Database;

namespace MudSharp.CharacterCreation;

public sealed class ChargenQuestionsStoryboard : IChargenQuestionnaire
{
	public long Id { get; set; }
	public string Name { get; set; } = "";
	public bool Enabled { get; set; }
	public bool Retired { get; set; }
	public int Revision { get; set; }
	public ChargenStage Anchor { get; set; } = ChargenStage.SelectNotes;
	public bool Before { get; set; } = true;
	public int Order { get; set; }
	public string Introduction { get; set; } = "";
	public string Completion { get; set; } = "";
	public bool ShowBenefits { get; set; }
	public bool ShowSummary { get; set; } = true;
	public bool AllowReview { get; set; } = true;
	public string JournalTitle { get; set; } = "";
	public bool Consolidate { get; set; }
	public List<ChargenStepKey> Requires { get; set; } = [];
	public List<ChargenStage> Consumers { get; set; } = [];
	[JsonIgnore] public List<ChargenQuestion> Items { get; set; } = [];
	IReadOnlyList<IChargenQuestion> IChargenQuestionnaire.Questions => Items;
	public IEnumerable<ChargenQuestion> OrderedQuestions() => Items.Where(x => x.Enabled && !x.Retired)
		.OrderByDescending(x => x.Priority).ThenBy(x => x.Id);
}

public abstract class QuestionPayload : IChargenQuestionPayload
{
	public long Id { get; set; }
	public string Name { get; set; } = "";
	public int Revision { get; set; }
	public bool Retired { get; set; }
	public long? AvailabilityProgId { get; set; }
	public long? CreationProgId { get; set; }
	public bool Journal { get; set; }
	public string FollowUp { get; set; } = "";
	public List<ChargenBenefit> Grants { get; set; } = [];
	IReadOnlyList<IChargenAnswerBenefit> IChargenQuestionPayload.Benefits => Grants;
}

public sealed class ChargenQuestion : QuestionPayload, IChargenQuestion
{
	public long QuestionnaireId { get; set; }
	public bool Enabled { get; set; }
	public string Prompt { get; set; } = "";
	public int Priority { get; set; }
	public ChargenQuestionType Type { get; set; }
	public decimal Minimum { get; set; } = 1;
	public decimal Maximum { get; set; } = 1;
	public decimal Increment { get; set; } = 1;
	public int Precision { get; set; }
	[JsonIgnore] public List<ChargenAnswer> Options { get; set; } = [];
	IReadOnlyList<IChargenAnswer> IChargenQuestion.Answers => Options;
	public IEnumerable<ChargenAnswer> OrderedAnswers() => Options.Where(x => !x.Retired)
		.OrderBy(x => x.Order).ThenBy(x => x.Id);
}

public sealed class ChargenAnswer : QuestionPayload, IChargenAnswer
{
	public long QuestionId { get; set; }
	public int Order { get; set; }
	public string Tagline { get; set; } = "";
	public string Description { get; set; } = "";
	public decimal? From { get; set; }
	public decimal? To { get; set; }
}

public sealed record ChargenBenefit(ChargenBenefitType Type, long Target = 0, decimal Amount = 0,
	string Register = "", string Operation = "", string Value = "", bool Temporary = false,
	int Rank = 0, bool? Visible = null) : IChargenAnswerBenefit;

public readonly record struct ChargenStepKey(ChargenStage Stage, long QuestionnaireId = 0)
{
	public static ChargenStepKey For(long id) => new(ChargenStage.ChargenQuestions, id);
}

internal static class QuestionnaireStore
{
	internal static void Load(IFuturemud world)
	{
		using (new FMDB())
		{
			var questionnaires = FMDB.Context.ChargenQuestionnaires.ToList()
				.ToDictionary(x => x.Id, x => Read<ChargenQuestionsStoryboard>(x.Definition));
			var questions = FMDB.Context.ChargenQuestions.ToList()
				.ToDictionary(x => x.Id, x => Read<ChargenQuestion>(x.Definition));
			foreach (var row in FMDB.Context.ChargenAnswers)
			{
				questions[row.QuestionId].Options.Add(Read<ChargenAnswer>(row.Definition));
			}
			foreach (var q in questions.Values)
			{
				questionnaires[q.QuestionnaireId].Items.Add(q);
			}
			foreach (var item in questionnaires.Values) world.ChargenQuestionnaires.Add(item);
		}
	}

	internal static T Read<T>(string data) => JsonSerializer.Deserialize<T>(data)
		?? throw new InvalidOperationException($"Invalid {typeof(T).Name} definition.");

	internal static T Copy<T>(T item) => Read<T>(JsonSerializer.Serialize(item));

	internal static void Save(ChargenQuestionsStoryboard book)
	{
		using (new FMDB())
		{
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction();
			var row = db.ChargenQuestionnaires.Find(book.Id);
			if (row is null)
			{
				row = new Models.ChargenQuestionnaire { Name = book.Name };
				db.ChargenQuestionnaires.Add(row);
				db.SaveChanges();
				book.Id = row.Id;
			}
			if (row.Revision != book.Revision) throw new InvalidOperationException("Stale questionnaire edit.");
			row.Name = book.Name;
			row.Revision = ++book.Revision;
			row.Definition = JsonSerializer.Serialize(book);
			db.SaveChanges();
			transaction.Commit();
		}
	}

	internal static void Save(ChargenQuestion question)
	{
		using (new FMDB())
		{
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction();
			var row = db.ChargenQuestions.Find(question.Id);
			if (row is null)
			{
				row = new Models.ChargenQuestion { Name = question.Name, QuestionnaireId = question.QuestionnaireId };
				db.ChargenQuestions.Add(row);
				db.SaveChanges();
				question.Id = row.Id;
			}
			if (row.Revision != question.Revision) throw new InvalidOperationException("Stale question edit.");
			row.Name = question.Name;
			row.QuestionnaireId = question.QuestionnaireId;
			row.Revision = ++question.Revision;
			row.Definition = JsonSerializer.Serialize(question);
			foreach (var answer in question.Options)
			{
				var option = db.ChargenAnswers.Find(answer.Id);
				if (option is null)
				{
					option = new Models.ChargenAnswer { Name = answer.Name, QuestionId = question.Id };
					db.ChargenAnswers.Add(option);
					db.SaveChanges();
					answer.Id = option.Id;
				}
				answer.QuestionId = question.Id;
				option.Name = answer.Name;
				option.Revision = answer.Revision = question.Revision;
				option.Definition = JsonSerializer.Serialize(answer);
			}
			db.SaveChanges();
			transaction.Commit();
		}
	}
}
