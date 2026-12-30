#nullable enable

using MudSharp.Character;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.Work.Crafts;

/// <summary>
/// A product that changes existing world state after the final successful phase has elapsed.
/// Completion may be retried after interruption or restart, so implementations must
/// recognise a previously committed change before applying it again.
/// </summary>
public interface ICraftProductOnSuccessfulCompletion
{
	bool CompleteProduct(ICharacter actor, IActiveCraftGameItemComponent component, ICraftProductData data, out string reason);
}
