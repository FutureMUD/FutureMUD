#nullable enable

using System.Text.Json;

namespace MudSharp.Work.Projects;

// Next is the first unconfirmed step. Pending means it may have changed the world.
internal sealed record ProjectCompletionCheckpoint(long PhaseId, string[] Plan, int Next, bool Pending,
	long[] ResourceMarkers, DateTime UpdatedUtc, string? Failure)
{
	// A missing Pending flag or Next index must never deserialize as permission to replay.
	private static readonly JsonSerializerOptions ReadOptions = new() { RespectRequiredConstructorParameters = true };

	public string Step => Next == Plan.Length ? "phase transition" : Plan[Next];

	public static ProjectCompletionCheckpoint Start(long phaseId, string[] plan) =>
		new(phaseId, plan, 0, false, [], DateTime.UtcNow, null);

	public ProjectCompletionCheckpoint Begin() =>
		this with { Pending = true, UpdatedUtc = DateTime.UtcNow, Failure = null };

	public ProjectCompletionCheckpoint Advance(IEnumerable<long> markers) =>
		this with { Next = Next + 1, Pending = false, ResourceMarkers = markers.ToArray(),
			UpdatedUtc = DateTime.UtcNow, Failure = null };

	public bool Matches(long phaseId, IEnumerable<string> plan) =>
		PhaseId == phaseId && Plan.SequenceEqual(plan);

	public static ProjectCompletionCheckpoint Parse(string json)
	{
		var state = JsonSerializer.Deserialize<ProjectCompletionCheckpoint>(json, ReadOptions);
		if (state is not { Plan.Length: > 0, ResourceMarkers: not null, Next: >= 0 } ||
		    state.Next > state.Plan.Length || state.Pending && state.Next == state.Plan.Length)
		{
			throw new JsonException("Invalid project completion checkpoint.");
		}

		return state;
	}
}
