#nullable enable

using MudSharp.Body.Position;
using MudSharp.Construction;
using MudSharp.GameItems;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class TakeCover : CombatMoveBase
{
	private readonly IRoom _startingRoom;
	private readonly RoomLayer _startingLayer;
	private double? _staminaCost;

	public TakeCover(ICharacter assailant, CombatantCover cover)
	{
		Assailant = assailant;
		Cover = cover;
		_startingRoom = assailant.Location;
		_startingLayer = assailant.RoomLayer;
	}

	protected override bool IncludeCurrentCombatTarget => false;
	public override string Description => "Seeking cover.";
	public CombatantCover Cover { get; }
	public bool IsManual { get; init; }
	public bool RequireMovingCover { get; init; }
	public override double StaminaCost => _staminaCost ??= MoveStaminaCost(Assailant);
	public override double BaseDelay => 0.5;

	public static double MoveStaminaCost(ICharacter assailant) =>
		assailant.Gameworld.GetStaticDouble("TakeCoverMoveStaminaCost") * CombatBase.GraceMoveStaminaMultiplier(assailant);

	internal static string? WhyCannotSeekCover(ICharacter actor)
	{
		if (actor.IsEngagedInMelee)
		{
			return "You cannot take cover while engaged in melee.";
		}

		return actor.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers)
			? null
			: "You need to be able to move to seek cover.";
	}

	internal static IEnumerable<(IRangedCover Cover, IProvideCover? Provider)> NearbyCover(ICharacter actor)
	{
		foreach (var (thing, proximity) in actor.LocalThingsAndProximities())
		{
			if (proximity <= Proximity.Immediate && thing is IGameItem { Destroyed: false } item &&
			    item.GetItemType<IProvideCover>() is { Cover: { } cover } provider &&
			    actor.ColocatedWith(item) && actor.CanSee(item))
			{
				yield return (cover, provider);
			}
		}

		foreach (var cover in actor.Location.GetCoverFor(actor))
		{
			yield return (cover, null);
		}
	}

	internal static string? WhyCannotUseCover(ICharacter actor, IRangedCover cover, IProvideCover? provider,
		bool requireMovingCover)
	{
		if (requireMovingCover && !cover.CoverStaysWhileMoving)
		{
			return "That cover cannot be used while moving.";
		}

		if (cover.MaximumSimultaneousCovers > 0 &&
		    actor.LocalThingsAndProximities()
		         .Count(x => x.Proximity <= Proximity.Immediate && x.Thing is ICharacter other &&
		                     !ReferenceEquals(other, actor) && other.Cover is { } occupied &&
		                     ReferenceEquals(occupied.Cover, cover) && ReferenceEquals(occupied.CoverItem, provider)) >=
		    cover.MaximumSimultaneousCovers)
		{
			return "There are already too many people taking cover there.";
		}

		var position = cover.HighestPositionState;
		if (position.CompareTo(actor.PositionState) == PositionHeightComparison.Lower && !actor.CanMovePosition(position))
		{
			return $"You cannot get low enough to use that cover. {actor.WhyCannotMovePosition(position, actor.PositionModifier, actor.PositionTarget, false, false)}";
		}

		return null;
	}

	private static double CoverScore(IRangedCover cover)
	{
		var extent = cover.CoverExtent switch
		{
			CoverExtent.Marginal => 1.0,
			CoverExtent.Partial => 2.0,
			CoverExtent.NearTotal => 5.0,
			CoverExtent.Total => 10.0,
			_ => 0.0
		};
		return extent + (cover.CoverType == CoverType.Hard ? 10.0 : 0.0) + (cover.CoverStaysWhileMoving ? 1.0 : 0.0);
	}

	internal static CombatantCover? GetCoverFor(ICharacter actor, bool requireMovingCover,
		IPositionState? minimumFiringPosition = null, bool requireUprightCover = false)
	{
		var candidate = NearbyCover(actor)
			.Where(x => !requireUprightCover || x.Cover.HighestPositionState.Upright ||
			            x.Cover.HighestPositionState.CompareTo(actor.PositionState) != PositionHeightComparison.Lower)
			.Where(x => minimumFiringPosition?.CompareTo(x.Cover.HighestPositionState) != PositionHeightComparison.Higher)
			.Where(x => WhyCannotUseCover(actor, x.Cover, x.Provider, requireMovingCover) is null)
			.Select(x => (x.Cover, x.Provider, Score: CoverScore(x.Cover)))
			.Where(x => x.Score > 0)
			.WhereMax(x => x.Score)
			.GetRandomElement();
		return candidate.Cover is null ? null : new CombatantCover(actor, candidate.Cover, candidate.Provider);
	}

	private string? WhyCoverIsUnavailable()
	{
		if (!ReferenceEquals(Assailant.Location, _startingRoom) || Assailant.RoomLayer != _startingLayer ||
		    !NearbyCover(Assailant).Any(x => ReferenceEquals(x.Cover, Cover.Cover) &&
		                                     ReferenceEquals(x.Provider, Cover.CoverItem)))
		{
			return "Your chosen cover is no longer available.";
		}

		return WhyCannotUseCover(Assailant, Cover.Cover, Cover.CoverItem, RequireMovingCover);
	}

	private bool Refuse(string reason)
	{
		if (IsManual)
		{
			Assailant.Send(reason);
		}

		return false;
	}

	internal bool TryTakePosition(bool inCombat)
	{
		if (!CanContinueCommand()) return false;
		if ((WhyCannotSeekCover(Assailant) ?? WhyCoverIsUnavailable()) is { } reason) return Refuse(reason);
		if (inCombat && !Assailant.CanSpendStamina(StaminaCost)) return Refuse("You are too exhausted to take cover.");
		if (!CanContinueCommand()) return false;

		var target = Cover.CoverItem?.Parent;
		var position = Cover.Cover.HighestPositionState;
		if (position.CompareTo(Assailant.PositionState) != PositionHeightComparison.Lower)
		{
			position = Assailant.PositionState;
		}

		Assailant.Cover?.ReleaseEvents();
		Assailant.SetPosition(position, target is null ? PositionModifier.None : PositionModifier.Behind, target, null);
		if (!CanContinueCommand()) return false;
		if ((WhyCoverIsUnavailable() ?? (Assailant.IsEngagedInMelee ? "You cannot take cover while engaged in melee." : null)) is { } changed)
		{
			return Refuse(changed);
		}

		if (!ReferenceEquals(Assailant.PositionTarget, target) ||
		    Cover.Cover.HighestPositionState.CompareTo(Assailant.PositionState) == PositionHeightComparison.Lower)
		{
			return Refuse("You cannot get into position to use that cover.");
		}

		CommandExecutionScope.MarkCommitted(Assailant);
		Assailant.Cover = Cover;
		Cover.RegisterEvents();
		var emote = Cover.Cover.DescribeAction(Assailant, target);
		Assailant.OutputHandler.Handle(inCombat
			? new EmoteOutput(emote, style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap)
			: new EmoteOutput(emote));
		return true;
	}

	public override bool UsesStaminaWithResult(CombatMoveResult result) =>
		result.MoveWasSuccessful && base.UsesStaminaWithResult(result);

	public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
	{
		using var execution = CommandExecutionScope.EnterMove(this);
		return TryTakePosition(inCombat: true)
			? new CombatMoveResult { RecoveryDifficulty = Difficulty.Normal, MoveWasSuccessful = true }
			: CombatMoveResult.Irrelevant;
	}
}
