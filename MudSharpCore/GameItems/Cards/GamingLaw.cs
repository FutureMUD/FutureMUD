#nullable enable

using MudSharp.RPG.Law;

namespace MudSharp.GameItems.Cards;

/// <summary>
/// A law's five-argument prog can ask about a real, funded table or a specific validated inquiry.
/// Only the synchronous legal check grants the latter. User text and reportcrime context are never proof.
/// </summary>
internal static class GamingLaw
{
	[ThreadStatic] private static (ILaw Law, ICharacter Keeper)? _inquiry;

	internal static bool Supported(ICharacter actor, IGameItem? item, long lawId) =>
		item is not null
			? CardSession.IsUnlicensedKeeper(item, GameLedger.Identity(actor), lawId)
			: _inquiry is { } proof && ReferenceEquals(proof.Keeper, actor) && proof.Law.Id == lawId;

	// Caller has checked the specific offer, statement or explicit officer allegation. Preserve the
	// ordinary class and script gates even though preflight and delayed evidence have no current item.
	internal static bool Applies(ILaw law, ICharacter keeper)
	{
		if (law.CrimeType != CrimeTypes.Gambling || law.CanBeAppliedAutomatically) return false;
		var previous = _inquiry;
		try
		{
			_inquiry = (law, keeper);
			return law.IsCrime(keeper, null!, null!, "manual");
		}
		finally
		{
			_inquiry = previous;
		}
	}
}
