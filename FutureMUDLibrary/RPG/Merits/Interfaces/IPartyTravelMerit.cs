#nullable enable

namespace MudSharp.RPG.Merits.Interfaces;

public interface IPartyTravelMerit : ICharacterMerit
{
	double WalkingMultiplier { get; }
	double ClimbBonus { get; }
	double FootingBonus { get; }
	double WarningChance { get; }
}
