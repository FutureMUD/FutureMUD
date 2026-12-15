#nullable enable

using MudSharp.Form.Material;

namespace MudSharp.RPG.Merits.Interfaces;

/// <summary>Scales environmental injury on the receiving body after physical exposure.</summary>
public interface IExposureResistanceMerit : ICharacterMerit
{
	ExposureRoute Routes { get; }
	string Category { get; }
	double Multiplier { get; }
}
