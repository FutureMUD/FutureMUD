#nullable enable

using MudSharp.Commands.Modules;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

internal sealed partial class CardSession
{
	private bool Opportunity(PracticeGame game, ICharacter actor, TrickIntent plan)
	{
		if (!ReadyToHandle(actor) || !StealthModule.HasTraining(actor, plan.Kind) ||
		    Lawful(actor) && Fraud(game, actor) is not null) return false;
		if (plan.Target == 0) return true;
		return Player(plan.Target) is { } target && plan.Addresses(Seat(target)) &&
			CanAddress(actor, plan.Kind, plan.Target);
	}

	private void ResolveDealers(CardEdit edit)
	{
		var game = edit.Layout.Game!;
		if (game.At(game.Handler) is not
		    { Trick: { Kind: GameTrick.FalseShuffle or GameTrick.SecondDeal, Result: TrickResult.Planned } plan } player)
			return;
		if (Player(player.Number) is not { } actor)
		{
			player.Trick = plan with { Result = TrickResult.Lost };
			return;
		}

		var lost = game.CutBy > 0 || !Opportunity(game, actor, plan) ||
		           Table.Stock.Cards.Count < 2 || !Table.Stock.Cards[0].Up ||
		           plan.Kind == GameTrick.SecondDeal && plan.Target != game.Lead;
		var result = Resolve(edit, player, actor, Player(plan.Target), Anchor, lost: lost);
		result.PrivateMessage = plan.Kind == GameTrick.FalseShuffle
			? "You keep the order intact through the shuffle."
			: "You deal the second card first.";
	}

	private void ResolveGlimpses(CardEdit edit)
	{
		var game = edit.Layout.Game!;
		if (game.Handling.Mode == GameSupervision.Protected) return;
		foreach (var player in game.Players)
		{
			if (Player(player.Number) is not { } actor) continue;
			if (player.Trick is { Kind: GameTrick.Glimpse, Result: TrickResult.Planned } plan)
			{
				var target = edit.Layout.Seats.Find(s => plan.Addresses(s));
				var lost = target is null || !Opportunity(game, actor, plan) ||
				           Player(Table.Dealer) is not { } dealer || !CanObserve(actor, dealer, Anchor);
				var attempt = Resolve(edit, player, actor, Player(plan.Target), Anchor, lost: lost);
				if (attempt.Completed)
				{
					var card = Card(edit.Layout.Hand(target!).Cards[0].Id);
					player.Sights = [..player.Sights, new GameSight(plan.Target, card.Face, "glimpse")];
					attempt.PrivateMessage = $"As the first card reaches seat {plan.Target.ToString("N0", actor)}, you glimpse the {card.Front}.";
				}
			}

			if (game.Handling.Marked && ReadyToHandle(actor)) ReadBacks(edit.Layout, actor, player);
		}
	}

	// The callback is invoked only after the last valid call. One roll can bias only the first die.
	private Func<int> ManagedCast(CardEdit edit, DiceGameItemComponent dice)
	{
		var first = true;
		return () =>
		{
			var game = edit.Layout.Game!;
			if (!first || game.At(game.Caster) is not
			    { Trick: { Kind: GameTrick.Favour, Result: TrickResult.Planned } plan } caster)
				return dice.Cast();
			first = false;
			if (Player(caster.Number) is not { } actor)
			{
				caster.Trick = plan with { Result = TrickResult.Lost };
				return dice.Cast();
			}
			var attempt = Resolve(edit, caster, actor, null, dice.Parent, lost: !Opportunity(game, actor, plan));
			attempt.PrivateMessage = $"You favour {plan.Position.ToString("N0", actor)} on one die.";
			return attempt.Completed ? dice.Cast(plan.Position, attempt.Outcome.Degrees) : dice.Cast();
		};
	}

	private string PrivateHandling(ICharacter viewer, PracticeGame game, int seat, bool prompt)
	{
		var player = game.At(seat)!;
		var output = new StringBuilder();
		if (!prompt)
		{
			if (player.Focus != 0)
				output.AppendLine($"You are focusing on seat {player.Focus.ToString("N0", viewer)}.");
			if (player.Trick is { } trick)
				output.AppendLine($"Your {SupervisedPlay.Name(trick.Kind)} attempt is {trick.Result.DescribeEnum().ToLowerInvariant()}.");
			foreach (var sight in player.Sights)
				output.AppendLine($"Seat {sight.Seat.ToString("N0", viewer)} ({sight.Source}) — {sight.Face.Name}. That may have changed.");
		}

		if (game.Discrepancy)
		{
			output.AppendLine("There are too many copies of a face among the exposed cards.");
			if (_packs.Values.Any(p => p.State.Review))
				output.AppendLine("Inspect all the faces before another deal.");
		}
		if (player.Sleeve is { } reserved)
			output.AppendLine($"You hold the {Card(reserved).Front} aside. Use {"game exchange <position>".ColourCommand()} before your decision.");
		if (game.Phase == PracticePhase.Finished || game.Handling.Mode == GameSupervision.Protected) return output.ToString();
		var options = new List<string>();
		if (game.Phase == PracticePhase.Forming && !player.Ready && player.Focus == 0 && !player.TrickSpent)
			options.Add("game focus <seat>");
		foreach (var kind in Enum.GetValues<GameTrick>())
		{
			if (!game.CanAttempt(seat, kind, RuntimeClock.UtcNow) || !StealthModule.HasTraining(viewer, kind) ||
			    (kind & GameHandling.Dealing) != 0 && !HasOrder(game, 0)) continue;
			options.Add("game trick " + (kind switch
			{
				GameTrick.Glimpse => "glimpse <seat>",
				GameTrick.Mark => "mark <position> [nick|crease]",
				GameTrick.Switch => "switch <position> with <loose card>",
				GameTrick.Signal => "signal <seat> <position>",
				GameTrick.FalseShuffle => "shuffle",
				GameTrick.SecondDeal => "second <first seat>",
				GameTrick.Favour => "favour <face>",
				GameTrick.Palm => "palm",
				_ => throw new ArgumentOutOfRangeException(nameof(kind))
			}));
		}

		if (options.Count > 0)
			output.AppendLine("Choose at most one per hand. " + options.Select(x => x.ColourCommand()).ListToString(conjunction: "or ") + ".");
		return output.ToString();
	}
}
