#nullable enable

using MudSharp.Magic.Environment;
using MudSharp.Magic.Gathering;
using MudSharp.Magic;
using MudSharp.RPG.Influences;

namespace MudSharp.Framework;

public partial class Futuremud
{
	internal InfluenceService? InfluenceRuntime { get; private set; }
	public IInfluenceService? Influences => InfluenceRuntime is { Configured: true } service ? service : null;
	public IEnvironmentalMagicService? EnvironmentalMagic { get; private set; }
	public IMagicGatheringService? MagicGathering { get; private set; }
	public IMagicCastingService? MagicCasting { get; private set; }
}
