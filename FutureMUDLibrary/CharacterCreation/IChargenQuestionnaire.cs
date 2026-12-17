#nullable enable
using System.Collections.Generic;

namespace MudSharp.CharacterCreation;

public enum ChargenQuestionType
{
	Single, Multiple, Ranked, Text, Numeric
}

public enum ChargenBenefitType
{
	Merit, Skill, AdjustSkill, Knowledge, Role, Attribute, Currency, Item, Outfit, Register
}

public interface IChargenQuestionnaire
{
	long Id { get; }
	string Name { get; }
	bool Enabled { get; }
	bool Retired { get; }
	int Revision { get; }
	ChargenStage Anchor { get; }
	bool Before { get; }
	int Order { get; }
	IReadOnlyList<IChargenQuestion> Questions { get; }
}

public interface IChargenQuestionPayload
{
	long Id { get; }
	string Name { get; }
	int Revision { get; }
	bool Retired { get; }
	long? AvailabilityProgId { get; }
	long? CreationProgId { get; }
	string FollowUp { get; }
	bool Journal { get; }
	IReadOnlyList<IChargenAnswerBenefit> Benefits { get; }
}

public interface IChargenQuestion : IChargenQuestionPayload
{
	long QuestionnaireId { get; }
	bool Enabled { get; }
	string Prompt { get; }
	ChargenQuestionType Type { get; }
	int Priority { get; }
	decimal Minimum { get; }
	decimal Maximum { get; }
	decimal Increment { get; }
	int Precision { get; }
	IReadOnlyList<IChargenAnswer> Answers { get; }
}

public interface IChargenAnswer : IChargenQuestionPayload
{
	long QuestionId { get; }
	string Tagline { get; }
	string Description { get; }
	int Order { get; }
	decimal? From { get; }
	decimal? To { get; }
}

public interface IChargenAnswerBenefit
{
	ChargenBenefitType Type { get; }
	long Target { get; }
	decimal Amount { get; }
	string Register { get; }
	string Operation { get; }
	string Value { get; }
	bool Temporary { get; }
	int Rank { get; }
	bool? Visible { get; }
}

public interface IChargenQuestionResponse
{
	long QuestionnaireId { get; }
	string Questionnaire { get; }
	long QuestionId { get; }
	string QuestionName { get; }
	ChargenQuestionType Type { get; }
	IReadOnlyList<long> AnswerIds { get; }
	string Prompt { get; }
	IReadOnlyList<string> AnswerNames { get; }
	string Text { get; }
	decimal? Number { get; }
}
