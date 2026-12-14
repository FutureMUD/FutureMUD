#nullable enable

namespace MudSharp.Effects.Concrete;

/// <summary>An operator hold on this physical NPC. Native AIs retain their own independent pause rules.</summary>
public sealed class NpcAgentPause : Effect
{
	public NpcAgentPause(IPerceivable owner) : base(owner) { }
	private NpcAgentPause(XElement effect, IPerceivable owner) : base(effect, owner) { }

	public override string Describe(IPerceiver voyeur) => "External NPC decisions are paused on this body.";
	protected override string SpecificEffectType => "NpcAgentPause";
	public override bool SavingEffect => true;
	public static void InitialiseEffectType() => RegisterFactory("NpcAgentPause", (data, owner) => new NpcAgentPause(data, owner));
}
