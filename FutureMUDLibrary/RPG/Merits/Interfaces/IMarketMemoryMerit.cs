#nullable enable
namespace MudSharp.RPG.Merits.Interfaces;

/// <summary>Scales the rate at which the reader's observations and purchased reports age.</summary>
public interface IMarketMemoryMerit : ICharacterMerit
{
	decimal DecayMultiplier { get; }
}
