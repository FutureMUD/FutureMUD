#nullable enable
using MudSharp.NPC.AI;
namespace MudSharp.Effects.Concrete;
/// <summary>Compatibility loader for existing AnimalHunt saves; mechanics live in the shared pursuit effect.</summary>
public sealed class AnimalHuntEffect : CreaturePursuitEffect
{
	public override void ExpireEffect()
	{
		base.ExpireEffect();
		if (Owner is ICharacter hunter)
			NpcAgentRuntime.HuntEnded(hunter, EmbodiedControllerId, "You have spent long enough looking for this animal.");
	}

	public AnimalHuntEffect(ICharacter owner, AnimalAI ai, ICharacter target) : base(owner, ai, target) { }
	public AnimalHuntEffect(ICharacter owner, AnimalAI ai, ICharacter target, long controllerId,
		IReadOnlySet<long> allowedRooms) : base(owner, ai, target, controllerId, allowedRooms) { }
	private AnimalHuntEffect(XElement root, IPerceivable owner) : base(root, owner) { }
	public static void InitialiseEffectType() => RegisterFactory("AnimalHunt", (xml, owner) => new AnimalHuntEffect(xml, owner));
	protected override string SpecificEffectType => "AnimalHunt";
}
