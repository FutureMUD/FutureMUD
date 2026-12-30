#nullable enable

using MudSharp.NPC;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

internal sealed partial class CardSession
{
	private sealed record Invitation(long Guest, DateTime Due, Action Answer);
	private readonly List<Invitation> _invitations = [];
	private readonly Dictionary<int, (CardTable Layout, DateTime Due)> _thinking = [];
	private readonly Dictionary<int, int> _hands = [];
	private readonly Dictionary<int, int> _bets = [];
	private DateTime _lastMove = RuntimeClock.UtcNow;

	internal bool Invite(ICharacter guest, int delay, Action answer)
	{
		if (_invitations.Any(x => x.Guest == guest.InstanceId))
		{
			return false;
		}

		_invitations.Add(new Invitation(guest.InstanceId, RuntimeClock.UtcNow.AddSeconds(delay), answer));
		return true;
	}

	private ICharacter? Opponent() => _players.Values.FirstOrDefault(p => p.IsPlayerCharacter && Available(p));

	internal bool Willing(GamePlayerAI ai, ICharacter npc, PracticeGame game)
	{
		var humans = _players.Values.Where(x => x.IsPlayerCharacter).ToList();
		return humans.Count > 0 && humans.All(p => Available(p) && ai.Accepts(npc, p, game)) &&
			CanObserve(npc, npc, Anchor) && npc.CanManipulateItem(Anchor).Truth;
	}

	private void AfterMove(CardTable before, CardTable after, bool close)
	{
		_lastMove = RuntimeClock.UtcNow;
		if (close)
		{
			_host.ReturnLoan();
			return;
		}

		if (after.Game is not { } game)
		{
			_hands.Clear();
			_bets.Clear();
			_invitations.Clear();
			_thinking.Clear();
			return;
		}

		if (before.Game is { InProgress: true, Betting: false, Turn: { } actor } && game.Betting)
		{
			_bets[actor] = _bets.GetValueOrDefault(actor) + 1;
		}

		if (before.Game?.InProgress == true && game.Phase == PracticePhase.Finished)
		{
			foreach (var seat in game.Players)
			{
				_hands[seat.Number] = _hands.GetValueOrDefault(seat.Number) + 1;
			}
		}
	}

	private void TickPlayers(DateTime now)
	{
		foreach (var invitation in _invitations.Where(x => x.Due <= now).ToArray())
		{
			_invitations.Remove(invitation);
			invitation.Answer();
		}

		if (!Intact || Table.Game is not { } game)
		{
			return;
		}

		NpcInspectBetweenHands(game);
		var live = game.InProgress;
		if (!live && Table.Seats.All(s => Player(s.Number) is INPC))
		{
			// No unattended money or endless NPC-only loops. Keep missing or reconnecting PCs' seats.
			Edit().Commit(close: true);
			return;
		}

		foreach (var seat in Table.Seats.ToArray())
		{
			if (Player(seat.Number) is not INPC npc || !Available(npc))
			{
				continue;
			}

			var ai = GamePlayerAI.Active(npc);
			if (!live && (ai is null || (now - _lastMove).TotalSeconds > ai.Profile.Patience ||
			    game.Phase == PracticePhase.Forming && _hands.GetValueOrDefault(seat.Number) >= ai.Profile.Rounds))
			{
				Leave(seat.Number);
				return;
			}

			if (ai is null || !CanObserve(npc, npc, Anchor) || !npc.CanManipulateItem(Anchor).Truth)
			{
				continue;
			}

			if (!live && (game.Phase != PracticePhase.Forming || game.Players.Count < game.Rules.MinimumPlayers ||
			    game.Players.Any(p => !p.Ready && Player(p.Number) is not INPC) ||
			    game.Players.Any(p => p.Number == seat.Number && p.Ready)) ||
			    live && (!game.Awaiting(seat.Number) || game.Deadline <= now))
			{
				continue;
			}

			if (!_thinking.TryGetValue(seat.Number, out var pending) || pending.Layout != Table)
			{
				var delay = Math.Min(game.Rules.Seconds / 2, ai.Profile.Delay);
				_thinking[seat.Number] = (Table, now.AddMilliseconds(Random.Shared.Next(delay * 650, delay * 1300)));
				continue;
			}

			if (pending.Due > now)
			{
				continue;
			}

			_thinking.Remove(seat.Number);
			if (!live)
			{
				var ready = Willing(ai, npc, game) && GameLedger.CanFund(npc, game, ai.Profile) && Intact &&
					pending.Layout == Table;
				if (ready)
				{
					NpcPrepare(npc, seat, game, ai.Profile);
					ready = Intact && Table.Game?.Round == game.Round && Confirm(seat.Number, game.Stake?.Maximum(game),
						game.Stake is { Illicit: true, Professional: false }, game.Stake?.Professional == true);
				}
				if (!ready)
				{
					if (Current && Table.Game?.Round == game.Round)
					{
						Announce(v => $"{npc.HowSeen(v, true)} cannot agree to those terms. Check the stakes and held coins.");
						Leave(seat.Number);
					}
				}

				return;
			}

			int? call = game.Rules.UsesDice ? GameStrategy.Call(game.Rules, ai.Profile, Random.Shared.Next) : null;
			NpcTryTurnTrick(npc, seat, game, ai.Profile, call);
			if (!Intact || Table.Game is not { } current || current.Round != game.Round ||
			    !current.Awaiting(seat.Number) || current.Deadline <= RuntimeClock.UtcNow) return;
			if (call is { } total)
			{
				Act(seat.Number, PracticeMove.Guess, total);
			}
			else
			{
				var hand = Table.Hand(seat).Cards.Select(c => Card(c.Id).Face).ToArray();
				var opponents = current.Players.Where(p => p.Number != seat.Number && !p.Folded).ToList();
				var bettor = opponents.Find(p => p.AddedBet)?.Number ?? 0;
				var remembered = opponents.SelectMany(p => RememberedFaces(seat.Number, p.Number)).ToArray();
				var view = new GameView(current.Rules, hand, opponents.Count, current.Betting,
					_bets.GetValueOrDefault(bettor), _hands.GetValueOrDefault(bettor), remembered);
				Act(seat.Number, GameStrategy.Choose(view, ai.Profile, Random.Shared.Next));
			}

			return;
		}
	}
}
