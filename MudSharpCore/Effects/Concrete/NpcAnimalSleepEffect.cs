#nullable enable
using MudSharp.NPC;
using MudSharp.NPC.AI;

namespace MudSharp.Effects.Concrete;

/// <summary>The presence of this effect reserves the single memory review for this physical sleep.</summary>
internal sealed class NpcAnimalSleepEffect : Effect, IRemoveOnStateChange, IEffectRemovalNotification
{
	internal long AiId { get; }
	internal NpcAnimalSleepEffect(ICharacter owner, long aiId) : base(owner) => AiId = aiId;
	private NpcAnimalSleepEffect(XElement xml, IPerceivable owner) : base(xml, owner) =>
		AiId = long.TryParse(xml.Element("Effect")?.Element("Ai")?.Value, out var ai) ? ai : 0;
	public static void InitialiseEffectType() =>
		RegisterFactory("NpcAnimalSleep", (xml, owner) => new NpcAnimalSleepEffect(xml, owner));
	protected override string SpecificEffectType => "NpcAnimalSleep";
	public override bool SavingEffect => true;
	public override void ExpireEffect()
	{
		if (Owner is not INPC npc || !npc.State.IsAsleep()) { base.ExpireEffect(); return; }
		if (NpcAgentRuntime.ReleaseScheduledSleep(npc, AiId)) return;
		Owner.Reschedule(this, TimeSpan.FromMinutes(1));
		RefreshPhysicalSnapshot();
	}
	public void OnRemovedFromOwner() => RefreshPhysicalSnapshot();

	private void RefreshPhysicalSnapshot()
	{
		// Canonical instances save a cached effect snapshot. Keep the episode's timer
		// and removal in step with it, even if no further thinking turn ever runs.
		if (Owner is ICharacter npc) NpcEmbodiedIntentEffect.For(npc, AiId)?.RefreshSavedEffect();
	}

	public bool ShouldRemove(CharacterState state) => !state.IsAsleep();
	protected override XElement SaveDefinition() => new("Effect", new XElement("Ai", AiId));
	public override string Describe(IPerceiver voyeur) => "This animal has reserved its memory review for this sleep.";
}
