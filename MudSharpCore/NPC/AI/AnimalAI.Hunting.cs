#nullable enable
using MudSharp.Character.Heritage;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI.Groups;
namespace MudSharp.NPC.AI;
public partial class AnimalAI
{
	protected override void AwarenessStrategyChanged(AnimalAwarenessStrategyType strategy)
	{
		if (strategy.In(AnimalAwarenessStrategyType.Wimpy, AnimalAwarenessStrategyType.Skittish) &&
		    ThreatStrategy == AnimalThreatStrategyType.Passive)
			ThreatStrategy = AnimalThreatStrategyType.Flee;
	}
	protected override double HuntMotivationAdjustment(ICharacter actor) => IsStarving(actor) ? Hunting.StarvationAdjustment : 0;
	protected override string? HuntPolicyRejection(ICharacter actor, ICharacter target, bool continuing)
	{
		var people = Hunting.ClassificationProgId == 0
			? !AnimalLineageHelper.IsAnimal(target)
			: Gameworld.FutureProgs.Get(Hunting.ClassificationProgId)?.ExecuteBool(true, actor, target) != false;
		if (people && (Hunting.People == AnimalPeoplePreyPolicy.Never ||
		              Hunting.People == AnimalPeoplePreyPolicy.Desperate && !IsStarving(actor))) return "people policy";
		if (!PredatorAIHelpers.CouldEatAfterKilling(actor, target)) return "inedible prey";
		if (!Hunting.EmbodiedControl && (!PredatorAIHelpers.IsHungry(actor) || NpcSurvivalAIHelpers.IsThirsty(actor))) return "survival needs";
		return null;
	}
	protected override bool CanSeekHunt(ICharacter actor) => !Hunting.EmbodiedControl && IsHungry(actor) &&
		!NpcSurvivalAIHelpers.IsThirsty(actor) && !IsGroupControlled(actor, GroupAIControlScope.Feeding) &&
		PredatorAIHelpers.FindLocalEdibleCorpse(actor) is null;
	protected override bool HuntPolicyExpired(ICharacter actor, CreaturePursuitEffect hunt) =>
		!Hunting.EmbodiedControl && (NpcSurvivalAIHelpers.IsThirsty(actor) || !IsHungry(actor));
	protected override CreaturePursuitEffect CreateHunt(ICharacter actor, ICharacter target) => new AnimalHuntEffect(actor, this, target);
	protected override bool HuntCompleted(ICharacter actor, CreaturePursuitEffect hunt)
	{
		NpcAgentRuntime.HuntEnded(actor, hunt.EmbodiedControllerId, "You saw the animal you pursued die.");
		return !Hunting.EmbodiedControl && PredatorAIHelpers.EatLocalCorpseIfHungry(actor);
	}

	protected override void EndHunt(ICharacter actor, CreaturePursuitEffect hunt)
	{
		base.EndHunt(actor, hunt);
		NpcAgentRuntime.HuntEnded(actor, hunt.EmbodiedControllerId, "Your pursuit has ended. Take stock of your surroundings.");
	}

	internal bool CanEmbodiedHuntTarget(ICharacter actor, ICharacter target, AIControlledAI controller, bool preview = false) =>
		Hunting.Enabled && Hunting.EmbodiedControl && actor is INPC npc && npc.AIs.Contains(this) &&
		Hunting.IncludedRaces.Count > 0 && controller.AllowedRoomIds.Count <= CreaturePursuitEffect.MaxEmbodiedAllowedRooms && controller.EmbodiedTools.Contains("hunt") &&
		(preview || NpcAgentRuntime.MayUseEmbodiedTool(actor, controller, "hunt", false)) && !target.IsPlayerCharacter &&
		AnimalLineageHelper.IsAnimal(target) && controller.AllowedRoomIds.Contains(actor.Location.Id) &&
		controller.AllowedRoomIds.Contains(target.Location.Id) && CanHuntTarget(actor, target) &&
		HuntPathStaysInArea(actor, target, controller.AllowedRoomIds.ToHashSet());

	private bool HuntPathStaysInArea(ICharacter actor, ICharacter target, IReadOnlySet<long> allowedRooms)
	{
		if (ReferenceEquals(actor.Location, target.Location)) return true;
		var path = actor.PathBetween(target.Location, (uint)Hunting.PursuitRange, GetAnimalSuitabilityFunction(actor)).ToList();
		return path.Count > 0 && path.All(x => allowedRooms.Contains(x.Destination.Id));
	}

	internal bool BeginEmbodiedHunt(ICharacter actor, ICharacter target, AIControlledAI controller)
	{
		if (!CanEmbodiedHuntTarget(actor, target, controller) || actor.EffectsOfType<CreaturePursuitEffect>().Any() ||
		    actor.Combat is not null || actor.Movement is not null ||
		    actor.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general"))) return false;
		var allowedRooms = controller.AllowedRoomIds.ToHashSet();
		if (!HuntPathStaysInArea(actor, target, allowedRooms)) return false;
		var hunt = new AnimalHuntEffect(actor, this, target, controller.Id, allowedRooms);
		ClearHuntPaths(actor);
		actor.AddEffect(hunt, Hunting.PursuitTimeout);
		return AdvanceHunt(actor, hunt);
	}

	internal bool AbandonEmbodiedHunt(ICharacter actor, AIControlledAI controller)
	{
		var hunt = actor.EffectsOfType<AnimalHuntEffect>().FirstOrDefault(x =>
			x.AiId == Id && x.EmbodiedControllerId == controller.Id);
		if (hunt is null) return false;
		hunt.Phase = AnimalHuntPhase.Abandoned;
		if (actor.Combat is null) actor.RemoveEffect(hunt);
		return true;
	}
}
