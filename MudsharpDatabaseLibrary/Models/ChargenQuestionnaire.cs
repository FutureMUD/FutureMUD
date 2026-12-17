#nullable enable
namespace MudSharp.Models;

public class ChargenQuestionnaire
{
	public long Id { get; set; }
	public string Name { get; set; } = "";
	public string Definition { get; set; } = "";
	public int Revision { get; set; }
}

public class ChargenQuestion
{
	public long Id { get; set; }
	public long QuestionnaireId { get; set; }
	public string Name { get; set; } = "";
	public string Definition { get; set; } = "";
	public int Revision { get; set; }
}

public class ChargenAnswer
{
	public long Id { get; set; }
	public long QuestionId { get; set; }
	public string Name { get; set; } = "";
	public string Definition { get; set; } = "";
	public int Revision { get; set; }
}

public class CharacterQuestionnaireHistory
{
	public long CharacterId { get; set; }
	public long ApplicationId { get; set; }
	public string Responses { get; set; } = "";
	public string Delivery { get; set; } = "";
}
