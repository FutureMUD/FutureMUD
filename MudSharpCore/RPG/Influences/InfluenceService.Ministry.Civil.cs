#nullable enable

using MudSharp.Character;
using MudSharp.Economy.Civil;
using MudSharp.RPG.Influences;

namespace MudSharp.Framework;

public sealed partial class Futuremud : IInfluenceMinistryRegistry
{
	bool IInfluenceMinistryRegistry.TryBegin(ICharacter priest, string riteKey, IPerceivable target,
		out string caseKey, out string reason) =>
		DeathRiteRegistry.TryBegin(priest, riteKey, target, out caseKey, out reason);

	bool IInfluenceMinistryRegistry.TryComplete(ICharacter priest, string riteKey, IPerceivable target,
		string caseKey, string completionKey, out string reason) =>
		DeathRiteRegistry.TryComplete(priest, riteKey, target, caseKey, completionKey, out reason);
}
