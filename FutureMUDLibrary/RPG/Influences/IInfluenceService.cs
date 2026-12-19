#nullable enable
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.Work.Projects;
using System;

namespace MudSharp.RPG.Influences;

/// <summary>Facts supplied by their authoritative owners. A fact never carries an award or a ruling.</summary>
public enum InfluenceFactKind
{
	Injury,
	Killing,
	DisputedDeath,
	AcceptedWager,
	VoluntaryIntoxication,
	Sober
}

/// <param name="Occurrence">Stable per actor and event. A killing supersedes the injury with this key.</param>
public sealed record InfluenceFact(InfluenceFactKind Kind, ICharacter Actor, string Occurrence,
	long? TargetId = null, string? Evidence = null);

public enum InfluenceWorkKind
{
	Craft,
	LocalProject,
	Agriculture
}

/// <summary>
/// DefinitionId is the stable craft or project ID, or the numeric AgricultureOperationType.
/// A local project always checks its own room, even when a worker is somewhere else.
/// </summary>
public sealed record InfluenceWork(InfluenceWorkKind Kind, long DefinitionId, IRoom? Site,
	ICharacter? Actor = null, bool Starting = false, bool Interruptible = true,
	long? BoundRoomId = null, long? ActiveProjectId = null);

public readonly record struct InfluenceCheck(bool Allowed, string Reason = "", bool BindSite = false)
{
	public static InfluenceCheck Pass => new(true);
	public static InfluenceCheck Refuse(string reason) => new(false, reason);
}

public readonly record struct InfluenceReading(decimal Earned, decimal Marks, decimal Standing, decimal Exposure,
	decimal Present, string? Band);

public readonly record struct InfluenceGround(decimal Durable, decimal Effective, bool Locked, long Revision,
	string Origin);

/// <summary>Null result means an ordinary offering. A result with no liquid is a refusal before spending.</summary>
public sealed record InfluenceOffering(LiquidMixture? Liquid, string Message);

/// <summary>
/// World-thread boundary. Worlds without definitions have no service. Observations and checks do not
/// mutate scores or deliver side effects. Only a successful action may publish a fact or finish work.
/// </summary>
public interface IInfluenceService
{
	InfluenceReading? Inspect(ICharacter actor, string scale);
	InfluenceGround? Ground(IRoom site, string scale);
	InfluenceCheck CheckRole(ICharacter actor, string scale, string role);
	InfluenceCheck CheckWork(InfluenceWork work);
	bool HasProjectOutcome(long projectDefinitionId);
	bool RequiresWorkerVerification(long projectDefinitionId);
	bool RequiresAgricultureCheck(long? operationType = null);
	InfluenceCheck ClaimProject(IActiveProject project);
	InfluenceCheck FinishProject(IActiveProject project);
	InfluenceCheck CancelProject(IActiveProject project);
	InfluenceOffering? Offer(ICharacter actor, IGameItem focus, IGameItem source, double amount);
	bool Observes(InfluenceFactKind kind);
	void Report(InfluenceFact fact);
	void Enter(ICharacter actor, IRoom site);
	void Leave(ICharacter actor, IRoom site);
	void Refresh(ICharacter actor);
	void Refresh(IRoom site);
	InfluenceCheck CheckEntry(ICharacter actor, IRoom destination);
	string? Description(ICharacter subject, ICharacter observer);
	string? Description(IRoom site, ICharacter observer);
}
