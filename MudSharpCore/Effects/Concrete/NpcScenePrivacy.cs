#nullable enable

namespace MudSharp.Effects.Concrete;

/// <summary>Saved on the requesting player's physical body. Never exposes that choice to an agent.</summary>
public sealed class NpcScenePrivacy : Effect
{
	public NpcScenePrivacy(IPerceivable owner) : base(owner) { }
	private NpcScenePrivacy(XElement effect, IPerceivable owner) : base(effect, owner) { }

	public override string Describe(IPerceiver voyeur) => "External NPC decisions are suspended in this character's room.";
	protected override string SpecificEffectType => "NpcScenePrivacy";
	public override bool SavingEffect => true;
	public static void InitialiseEffectType() => RegisterFactory("NpcScenePrivacy", (data, owner) => new NpcScenePrivacy(data, owner));
}
