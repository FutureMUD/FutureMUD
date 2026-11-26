namespace MudSharp.Models;

public class NpcAgentWorldPolicy
{
	public int Id { get; set; }
	public bool IsActive { get; set; }
	public string Model { get; set; }
	public string ReasoningEffort { get; set; }
	public string StandardModel { get; set; }
	public string FeaturedModel { get; set; }
	public string StandardReasoningEffort { get; set; }
	public string FeaturedReasoningEffort { get; set; }
	public long WorldDailyTokenLimit { get; set; }
	public int MaxConcurrentRequests { get; set; }
	public string AttentionModel { get; set; }
	public string AttentionReasoningEffort { get; set; }
	public int AttentionMaxInputTokens { get; set; }
	public int AttentionMaxOutputTokens { get; set; }
	public int StandardMaxInputTokens { get; set; }
	public int StandardMaxOutputTokens { get; set; }
	public int StandardHourlyRequests { get; set; }
	public long StandardDailyTokens { get; set; }
	public int FeaturedMaxInputTokens { get; set; }
	public int FeaturedMaxOutputTokens { get; set; }
	public int FeaturedHourlyRequests { get; set; }
	public long FeaturedDailyTokens { get; set; }
	public int MaxCharacterPeople { get; set; }
	public int MaxNotesPerPerson { get; set; }
	public int MaxBytesPerNote { get; set; }
	public int MaxGeneralNotes { get; set; }
	public int MaxGeneralBytes { get; set; }
}
