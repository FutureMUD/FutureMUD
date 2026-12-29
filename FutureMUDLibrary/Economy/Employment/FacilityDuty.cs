#nullable enable

using System;
using MudSharp.Character;
using MudSharp.Construction;

namespace MudSharp.Economy.Employment;

public enum FacilityDuty
{
	Door,
	Floor,
	Patrol,
	Table,
	Response,
	Keeper
}

[Flags]
public enum FacilityOrders
{
	Civil = 0,
	Escort = 1,
	Injure = 2,
	Kill = 4,
	Defend = 8,
	LethalDefence = 16
}

public enum FacilityIncident
{
	Complaint,
	Suspicion,
	IrregularPack,
	ObservedHandling,
	Leave,
	Refusal,
	Assault,
	ArmedAssault
}

public enum FacilityResponse
{
	Observe,
	Warn,
	Escort,
	Defend,
	Injure,
	Kill
}

/// <summary>An attended position, shared by active Jobs and Employment Host workers.</summary>
public interface IFacilityDuty
{
	long PostId { get; }
	ICharacter Worker { get; }
	FacilityDuty Duty { get; }
	IRoom Station { get; }
	bool OnStation { get; }
}
