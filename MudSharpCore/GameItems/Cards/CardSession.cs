#nullable enable

using MudSharp.Body;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

/// <summary>Runtime access to a layout. The actual packs or set of dice hold all durable state.</summary>
internal sealed partial class CardSession
{
	private sealed class SurfaceUse(IGameItem surface, CardSession session) : Effect(surface), INoGetEffect
	{
		internal CardSession Session => session;
		public bool CombatRelated => false;
		protected override string SpecificEffectType => "CardSurface";
		public override string Describe(IPerceiver voyeur) => "In use as a playing surface.";
		public override string BlockingDescription(string blockingType, IPerceiver voyeur) => "in use for a table game";
	}

	private readonly Dictionary<long, PlayingCardPackGameItemComponent> _packs;
	private readonly Dictionary<int, ICharacter> _players = [];
	private readonly Dictionary<int, PlayingCardGameItemComponent> _fans = [];
	private readonly CardComponent _host;
	private readonly IGameItem? _surface;
	private readonly SurfaceUse? _surfaceUse;
	private bool _closed;
	private bool _busy;
	private bool _broken;

	internal static bool IsSurface(IGameItem item) => item.AffectedBy<SurfaceUse>();

	internal static CardTable? LayoutOn(IGameItem? surface) =>
		surface?.EffectsOfType<SurfaceUse>().FirstOrDefault()?.Session is { Intact: true } session
			? session.Table : null;

	// Only the actual equipment for an authorised, funded round is covered. A quote, the rest of
	// the room, or an unrelated item on the same table does not inherit that authorisation.
	private static CardSession? SessionFor(IGameItem item) =>
		item.GetItemType<PlayingCardPackGameItemComponent>()?.Session ??
		item.GetItemType<DiceGameItemComponent>()?.Session ??
		item.EffectsOfType<SurfaceUse>().FirstOrDefault()?.Session;

	internal static bool IsLicensed(IGameItem item) =>
		SessionFor(item) is { Intact: true, Table.Game: { Funded: true, Stake.Licensed: true } };

	internal static bool IsUnlicensedKeeper(IGameItem item, long character, long law) =>
		SessionFor(item) is { Intact: true, Table.Game: { Funded: true, Stake.Unlicensed: { } offer } } &&
		offer.KeeperId == character && offer.Law == law;

	private CardSession(CardComponent host, Dictionary<long, PlayingCardPackGameItemComponent> packs,
		IGameItem? surface)
	{
		_host = host;
		_packs = packs;
		_surface = surface;
		if (surface is not null)
		{
			_surfaceUse = new SurfaceUse(surface, this);
			surface.AddEffect(_surfaceUse);
			Watch(surface);
		}

		foreach (var pack in packs.Values)
		{
			pack.Session = this;
			Watch(pack.Parent);
		}

		if (Dice is { } dice)
		{
			dice.Session = this;
			Watch(dice.Parent);
		}

		host.Gameworld.HeartbeatManager.SecondHeartbeat += Tick;
	}

	internal IGameItem Anchor => _host.Parent;
	internal DiceGameItemComponent? Dice => _host as DiceGameItemComponent;
	private CardTable? Layout => _host is PlayingCardPackGameItemComponent pack ? pack.State.Table : Dice?.Table;
	internal CardTable Table => Layout!;
	internal bool EquipmentReady(PracticeGame game) => Intact && TableGameEquipment.Ready(game.Rules, Table,
		_packs.ToDictionary(x => x.Key, x => x.Value.State), game.Handling);
	internal bool Current => !_closed && !_broken && !_host.InDoubt && Layout is not null && !_packs.Values.Any(p => p.InDoubt);
	internal CardSeat? Seat(ICharacter actor) => Current ? Table.Seats.Find(x => x.Matches(actor)) : null;
	internal ICharacter? Player(int number) => _players.GetValueOrDefault(number);
	internal bool Available(ICharacter player) => Seat(player) is { ReservedUntil: null } seat &&
		Player(seat.Number) == player && AtTable(player) && Connected(player);
	internal PlayingCard Card(Guid id) => _packs.Values.SelectMany(x => x.State.Cards).Single(x => x.Id == id);
	internal PackLink Source(Guid id) => Table.Packs.Single(link => _packs[link.Item].State.Cards.Any(x => x.Id == id));
	internal IGameItem Pack(PackLink link) => _packs[link.Item].Parent;

	internal static IEnumerable<CardSession> Nearby(ICharacter actor, bool includeDice = false) =>
		actor.Location.LayerGameItems(actor.RoomLayer)
			.Select(x => x.GetItemType<PlayingCardPackGameItemComponent>()?.Session ??
			             (includeDice ? x.GetItemType<DiceGameItemComponent>()?.Session : null))
			.OfType<CardSession>()
			.Distinct()
			.Where(x => x.Current && x.AtTable(actor));

	internal bool AtTable(ICharacter actor) => actor.Location is not null && actor.ColocatedWith(Anchor) &&
		actor.Location == Anchor.Location && actor.RoomLayer == Anchor.RoomLayer;

	private bool AtAnchor(IGameItem item) => !item.Deleted && item.Location?.Id == Table.Room &&
		(int)item.RoomLayer == Table.Layer && item.ContainedIn is null && item.InInventoryOf is null &&
		(item == Anchor || item.ColocatedWith(Anchor));

	internal bool Intact => Current && _packs.Values.All(x => AtAnchor(x.Parent) && x.Session == this) &&
		(Dice is null || Dice.Session == this && AtAnchor(Anchor) && Table.Game is { } game && Dice.Supports(game.Rules, game.Handling)) &&
		(_surface is null || AtAnchor(_surface));

	internal static CardSession? Open(ICharacter actor, PlayingCardPackGameItemComponent pack, IGameItem? surface,
		PracticeGame? game = null, long? privateVenue = null)
	{
		var next = pack.State.Copy();
		var table = CardTable.Open(actor.Location.Id, (int)actor.RoomLayer, surface?.Id ?? 0,
			actor.InstanceId, actor.Body.Id, pack.Parent.Id, next);
		if (privateVenue is not null)
		{
			table.ByInvitation = true;
			table.Seats[0] = table.Seats[0] with { Admission = privateVenue };
		}

		if (game is not null)
		{
			table.Game = game;
			table.ByInvitation |= GameLedger.Licence(table, game)?.InvitationOnly == true;
			game.ApplyHandling(table, SupervisedPlay.At(table, game));
			if (!table.AccountsFor(new Dictionary<long, CardPackState> { [pack.Parent.Id] = next }))
			{
				return null;
			}
		}

		if (!CardPersistence.Commit([CardPersistence.Update(pack, next)]))
		{
			return null;
		}

		var session = new CardSession(pack, new() { [pack.Parent.Id] = pack }, surface);
		session.Attach(table.Seats[0], actor);
		return session;
	}

	internal static void Recover(PlayingCardPackGameItemComponent source)
	{
		var world = source.Gameworld;
		var host = world.Items.Get(source.State.HostItemId)?.GetItemType<PlayingCardPackGameItemComponent>();
		if (host?.State.Table is not { } table || table.Id != source.State.Reservation ||
		    table.Packs.All(x => x.Item != source.Parent.Id))
		{
			Release([source]);
			return;
		}

		var packs = new Dictionary<long, PlayingCardPackGameItemComponent>();
		foreach (var link in table.Packs)
		{
			var member = world.Items.Get(link.Item)?.GetItemType<PlayingCardPackGameItemComponent>();
			if (member?.State.Reservation == table.Id && member.State.HostItemId == host.Parent.Id)
			{
				packs[link.Item] = member;
			}
		}

		var surface = table.Surface == 0 ? null : world.Items.Get(table.Surface);
		if (!table.AccountsFor(packs.ToDictionary(x => x.Key, x => x.Value.State)) ||
		    table.Surface != 0 && surface is null)
		{
			// A missing physical pack invalidates the layout. Never recreate any of its cards.
			Release(packs.Values);
			return;
		}

		var session = new CardSession(host, packs, surface);
		session.Tick();
	}

	internal static CardSession? OpenDice(ICharacter actor, DiceGameItemComponent dice, IGameItem? surface, PracticeGame game,
		long? privateVenue = null)
	{
		var table = CardTable.OpenDice(actor.Location.Id, (int)actor.RoomLayer, surface?.Id ?? 0,
			actor.InstanceId, actor.Body.Id, dice.Parent.Id, game);
		if (privateVenue is not null)
		{
			table.Seats[0] = table.Seats[0] with { Admission = privateVenue };
		}

		table.ByInvitation = privateVenue is not null || GameLedger.Licence(table, game)?.InvitationOnly == true;
		game.ApplyHandling(table, SupervisedPlay.At(table, game));
		if (dice.InPlay || !dice.Supports(game.Rules, game.Handling) || !table.AccountsFor(new Dictionary<long, CardPackState>()) ||
		    !CardPersistence.Commit([CardPersistence.Update(dice, table)]))
		{
			return null;
		}

		var session = new CardSession(dice, [], surface);
		session.Attach(table.Seats[0], actor);
		return session;
	}

	internal static void Recover(DiceGameItemComponent dice)
	{
		var table = dice.Table!;
		var surface = table.Surface == 0 ? null : dice.Gameworld.Items.Get(table.Surface);
		if (table.Dice != dice.Parent.Id || !table.AccountsFor(new Dictionary<long, CardPackState>()) ||
		    !dice.Supports(table.Game!.Rules, table.Game.Handling) || table.Surface != 0 && surface is null)
		{
			CardPersistence.Commit([CardPersistence.Update(dice, null)]);
			return;
		}

		var session = new CardSession(dice, [], surface);
		session.Tick();
	}

	private static bool Release(IEnumerable<PlayingCardPackGameItemComponent> packs) =>
		CardPersistence.Commit(packs.Select(pack =>
		{
			var state = pack.State.Copy();
			state.Release();
			return CardPersistence.Update(pack, state);
		}));

	internal CardEdit Edit() => new(this, _packs);

	internal sealed partial class CardEdit
	{
		private readonly CardSession _owner;
		private readonly CardTable _original;
		private readonly Dictionary<long, PlayingCardPackGameItemComponent> _items;
		private PlayingCardPackGameItemComponent? _addition;
		internal Dictionary<long, CardPackState> Packs { get; }
		internal CardTable Layout { get; }

		internal CardEdit(CardSession session, Dictionary<long, PlayingCardPackGameItemComponent> items)
		{
			_owner = session;
			_original = session.Table;
			_items = new(items);
			Packs = items.ToDictionary(x => x.Key, x => x.Value.State.Copy());
			Layout = session.Dice is null ? Packs[session.Anchor.Id].Table! : _original.Copy();
		}

		internal void Add(PlayingCardPackGameItemComponent addition, CardSeat owner, string name, bool personal)
		{
			_addition = addition;
			_items.Add(addition.Parent.Id, addition);
			var state = addition.State.Copy();
			Packs.Add(addition.Parent.Id, state);
			Layout.Admit(owner, addition.Parent.Id, state, name, personal);
		}

		internal bool Commit(CardPersistence.Change? loose = null, bool close = false, bool decision = false,
			bool timedOut = false)
		{
			if (!close && Layout.Game is { Phase: PracticePhase.Forming } offer &&
			    (_original.Game?.Round != offer.Round || _original.Game.Stake != offer.Stake ||
			     _original.ByInvitation != Layout.ByInvitation))
			{
				offer.ApplyHandling(Layout, SupervisedPlay.At(Layout, offer));
			}

			if (_owner._busy || !_owner.Intact || _owner.Table != _original ||
			    _addition is not null && (_addition.InPlay || !_owner.AtAnchor(_addition.Parent)) ||
			    !Layout.AccountsFor(Packs) ||
			    !close && _owner.Dice is { } set && Layout.Game is { } proposed &&
			    !set.Supports(proposed.Rules, proposed.Handling))
			{
				return false;
			}

			var before = _original.Game;
			var after = Layout.Game;
			if (before?.Funded == true && (close || after is null || after.Round != before.Round || after.Stake != before.Stake))
			{
				return false;
			}

			var wager = before is not null && after is not null && (before.Funded || after.Funded)
				? new WagerWrite(_owner, _owner._host.Id, before, after)
				: null;
			var returnTo = close ? before?.Lender ?? 0 : 0;
			if (close && _owner.Dice is null)
			{
				Layout.PackUp(Packs);
				Packs[_owner.Anchor.Id].ReturnTo = returnTo;
			}

			var changes = _items.Select(x => CardPersistence.Update(x.Value, Packs[x.Key])).ToList();
			if (_owner.Dice is { } dice)
			{
				changes.Add(CardPersistence.Update(dice, close ? null : Layout, returnTo));
			}

			if (loose is not null)
			{
				changes.Add(loose);
			}

			_owner._busy = true;
			try
			{
				var evidence = GamingWork.NeedsNewCheck(_original, Layout, close, timedOut)
					? GamingWork.Invalidate(_original)
					: decision && after is { Phase: PracticePhase.Finished } ? GamingWork.Evidence(_owner, after) : null;
				if (_attempts.Count > 0)
				{
					evidence += WriteAttempts;
				}

				if (!CardPersistence.Commit(changes, wager, evidence))
				{
					return false;
				}

				if (_addition is not null)
				{
					_owner._packs.Add(_addition.Parent.Id, _addition);
					_addition.Session = _owner;
					_owner.Watch(_addition.Parent);
				}

				if (close)
				{
					_owner.Stop();
				}
				else
				{
					// Playing, passing or extracting the last card releases a real grip.
					foreach (var number in _owner._fans.Keys.ToArray())
					{
						var seat = Layout.Seats.Find(x => x.Number == number);
						if (seat is null || Layout.Hand(seat).Cards.Count == 0 || _owner._fans[number].Hand != seat.Active)
						{
							_owner.Lay(number);
						}
					}
				}

				_owner.AfterMove(_original, Layout, close);
				wager?.Finish();
			}
			finally
			{
				_owner._busy = false;
			}

			PublishAttempts();
			return true;
		}
	}
}
