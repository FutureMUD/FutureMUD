#nullable enable

using MudSharp.Body;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Movement;

namespace MudSharp.GameItems.Cards;

internal sealed partial class CardSession
{
	private void Watch(IGameItem item)
	{
		item.OnRemovedFromLocation += AnchorLost;
		item.OnDeleted += AnchorLost;
		item.OnQuit += AnchorLost;
	}

	private void Unwatch(IGameItem item)
	{
		item.OnRemovedFromLocation -= AnchorLost;
		item.OnDeleted -= AnchorLost;
		item.OnQuit -= AnchorLost;
	}

	private void AnchorLost(IPerceivable item) =>
		Disband(item is IGameItem { Deleted: true } gone ? gone.GetItemType<PlayingCardPackGameItemComponent>() : null);

	internal void Disband(CardComponent? destroyed = null)
	{
		if (_closed)
		{
			return;
		}

		_broken = true;
		if (Layout?.Game is { Funded: true } game)
		{
			_host.Gameworld.SystemMessage($"Unfinished wager {game.Round:N} lost its equipment. Check game licence audit.", true);
		}
		if (!_busy && (Dice is { } dice
			    ? dice == destroyed || dice.Parent.Deleted || CardPersistence.Commit([CardPersistence.Update(dice, null)])
			    : Release(_packs.Values.Where(p => p != destroyed && !p.Parent.Deleted))))
		{
			Stop();
		}
	}

	private void Stop()
	{
		_closed = true;
		_host.Gameworld.HeartbeatManager.SecondHeartbeat -= Tick;
		if (Dice is { } dice)
		{
			dice.Session = null;
			Unwatch(dice.Parent);
		}

		if (_surface is not null)
		{
			Unwatch(_surface);
			_surface.RemoveEffect(_surfaceUse!);
		}

		foreach (var pack in _packs.Values)
		{
			pack.Session = null;
			Unwatch(pack.Parent);
		}

		foreach (var number in _players.Keys.ToArray())
		{
			Detach(number);
		}
	}

	internal void Attach(CardSeat seat, ICharacter actor)
	{
		if (!_players.TryAdd(seat.Number, actor))
		{
			return;
		}

		actor.OnQuit += Departed;
		actor.OnDeath += Departed;
		actor.OnDeleted += Departed;
		actor.OnMoved += Moved;
		actor.OnLocationChanged += Relocated;
		actor.OnSpatialPositionChanged += SpatialMove;
		actor.CurrentBodyChanged += BodyChanged;
	}

	internal void Detach(int number)
	{
		_thinking.Remove(number);
		_hands.Remove(number);
		_bets.Remove(number);
		if (_players.Remove(number, out var actor))
		{
			actor.OnQuit -= Departed;
			actor.OnDeath -= Departed;
			actor.OnDeleted -= Departed;
			actor.OnMoved -= Moved;
			actor.OnLocationChanged -= Relocated;
			actor.OnSpatialPositionChanged -= SpatialMove;
			actor.CurrentBodyChanged -= BodyChanged;
		}

		Lay(number);
	}

	private void Moved(object? sender, MoveEventArgs args)
	{
		if (sender is ICharacter actor && !AtTable(actor))
		{
			Departed(actor);
		}
	}

	private void Relocated(ILocateable actor, IRoomExit exit)
	{
		if (actor is ICharacter player && !AtTable(player))
		{
			Departed(player);
		}
	}

	private void SpatialMove(ILocateable actor, SpatialLocation before, SpatialLocation after)
	{
		if (actor is ICharacter player && !AtTable(player))
		{
			Departed(player);
		}
	}

	private void BodyChanged(ICharacter actor, IBody previous, IBody next) => Departed(actor);

	private void Departed(IPerceivable actor)
	{
		if (!Current)
		{
			return;
		}

		// Do not ask for the current body here. A body change has already replaced it.
		var number = _players.FirstOrDefault(x => ReferenceEquals(x.Value, actor)).Key;
		if (number != 0)
		{
			Leave(number);
		}
	}

	internal bool Leave(int number)
	{
		var edit = Edit();
		if (edit.Layout.Seats.Find(x => x.Number == number) is not { } seat)
		{
			return false;
		}

		if (edit.Layout.Seats.Count == 1)
		{
			return edit.Commit(close: true);
		}

		if (edit.Layout.Game is { } game)
		{
			game.Depart(seat, edit.Layout, edit.Packs, RuntimeClock.UtcNow);
		}
		else
		{
			edit.Layout.Leave(seat);
		}

		if (edit.Layout.Game is { } remaining && Player(edit.Layout.Dealer) is { IsPlayerCharacter: false } &&
		    edit.Layout.Seats.FirstOrDefault(s => Player(s.Number) is { IsPlayerCharacter: true }) is { } dealer)
		{
			edit.Layout.Dealer = dealer.Number;
			if (remaining.Phase == PracticePhase.Forming)
			{
				remaining.SetRoster(edit.Layout);
			}
		}

		if (!edit.Commit())
		{
			return false;
		}

		Detach(number);
		if (Table.Game is not null)
		{
			Announce(v => $"Seat {number.ToString("N0", v)} leaves the game.");
		}

		return true;
	}

	internal static bool Connected(ICharacter actor) =>
		!actor.IsPlayerCharacter || actor.CharacterController is not null &&
		actor.CharacterController is not FuturemudControlContext { ConnectedWorldCharacter: null } &&
		!actor.EffectsOfType<LinkdeadLogout>().Any();

	private void Tick()
	{
		if (_closed || _busy)
		{
			return;
		}

		if (!Intact)
		{
			Disband();
			return;
		}

		PruneWatchers();
		foreach (var seat in Table.Seats.ToArray())
		{
			if (!Current)
			{
				break;
			}

			var actor = Player(seat.Number);
			if (actor is null)
			{
				actor = Anchor.Location.LayerCharacters(Anchor.RoomLayer).FirstOrDefault(seat.Matches);
				if (actor is not null)
				{
					Attach(seat, actor);
				}
			}

			if (actor is not null && (!seat.Matches(actor) || !AtTable(actor) || actor.State.IsDead()))
			{
				Leave(seat.Number);
				continue;
			}

			if (_fans.ContainsKey(seat.Number) && (actor is null || !HasFan(actor, seat)))
			{
				Lay(seat.Number);
			}

			var now = RuntimeClock.UtcNow;
			var connected = actor is not null && Connected(actor);
			var grace = (_host.Prototype as PlayingCardPackGameItemComponentProto)?.GraceSeconds ?? 120;
			if (seat.ReservedUntil <= now || !connected && grace == 0)
			{
				Leave(seat.Number);
				continue;
			}

			if (connected == seat.ReservedUntil.HasValue)
			{
				var edit = Edit();
				edit.Layout.Seats[edit.Layout.Seats.IndexOf(seat)] =
					seat with { ReservedUntil = connected ? null : now.AddSeconds(grace) };
				if (!connected && edit.Layout.Game is { Phase: PracticePhase.Forming } forming)
				{
					forming.SetRoster(edit.Layout);
				}

				if (connected && edit.Layout.Game is { InProgress: true } game && game.Awaiting(seat.Number))
				{
					game.ResetClock(now);
				}

				if (edit.Commit() && connected && Table.Game is not null)
				{
					Announce(v => $"Seat {seat.Number.ToString("N0", v)} returns to the game.");
				}
			}
		}

		if (Current && Table.Game is not null)
		{
			TickPlayers(RuntimeClock.UtcNow);
		}

		if (Current && Table.Game is { InProgress: true } live && live.Deadline <= RuntimeClock.UtcNow &&
		    Table.Seats.All(s => !live.Awaiting(s.Number) || s.ReservedUntil is null))
		{
			var edit = Edit();
			if (edit.Layout.Game!.Expire(edit.Layout, edit.Packs, RuntimeClock.UtcNow) && edit.Commit(timedOut: true))
			{
				Announce(v => live.Turn is { } turn
					? $"Time runs out. Seat {turn.ToString("N0", v)} {(live.Betting ? "folds" : "checks")}."
					: "Time runs out before everyone calls. All counters are returned.");
			}
		}
	}

	internal bool HasFan(ICharacter actor, CardSeat seat) =>
		_fans.TryGetValue(seat.Number, out var fan) && !fan.Parent.Deleted && fan.IsFan &&
		fan.Area == Table.Id && fan.Seat == seat.Number && fan.Hand == seat.Active &&
		actor.Body.HeldItems.Contains(fan.Parent) && fan.Parent.InInventoryOf == actor.Body && seat.Matches(actor);

	internal bool Lift(ICharacter actor, CardSeat seat)
	{
		if (Table.Hand(seat).Cards.Count == 0)
		{
			return false;
		}

		if (HasFan(actor, seat))
		{
			return true;
		}

		Lay(seat.Number);
		var fan = CreateGrip(actor);
		if (fan is null)
		{
			return false;
		}

		if (!Available(actor) || Seat(actor) != seat)
		{
			fan.Parent.Delete();
			return false;
		}

		fan.Bind(Table.Id, seat);
		_fans[seat.Number] = fan;
		return true;
	}

	internal void Lay(int number)
	{
		if (_fans.Remove(number, out var fan) && !fan.Parent.Deleted && fan.IsFan)
		{
			fan.Parent.Delete();
		}
	}

	internal static PlayingCardGameItemComponent? CreateGrip(ICharacter actor)
	{
		if (!actor.Body.FunctioningFreeHands.Any())
		{
			return null;
		}

		var item = PlayingCardGameItemComponentProto.NewGrip(actor.Gameworld);
		actor.Gameworld.Add(item);
		item.Login();
		item.HandleEvent(Events.EventType.ItemFinishedLoading, item);
		if (!item.Deleted && actor.Body.FunctioningFreeHands.Any(h => h.CanGrab(item, actor.Body) == WearlocGrabResult.Success) &&
		    actor.Body.CanGet(item, 0) && actor.Body.GetWithoutMerge(item, silent: true, triggerEvents: false) == item &&
		    actor.Body.HeldItems.Contains(item) && item.InInventoryOf == actor.Body)
		{
			return item.GetItemType<PlayingCardGameItemComponent>();
		}

		if (!item.Deleted)
		{
			item.Delete();
		}

		return null;
	}
}
