#nullable enable

using MudSharp.Character;
using MudSharp.Framework;

namespace MudSharp.RPG.Influences;

/// <summary>
/// Optional world integration for a timed rite attached to one existing case. The registry
/// owns case eligibility, expiry and idempotent completion. Beginning a rite never marks it.
/// </summary>
public interface IInfluenceMinistryRegistry
{
	bool TryBegin(ICharacter priest, string riteKey, IPerceivable target, out string caseKey, out string reason);

	bool TryComplete(ICharacter priest, string riteKey, IPerceivable target, string caseKey, string completionKey,
		out string reason);
}
