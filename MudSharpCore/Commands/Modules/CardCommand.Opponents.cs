#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.NPC.AI;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private bool CanMeet(ICharacter guest) => _actor.IsPlayerCharacter && _actor.State.IsAble() &&
		_actor.Combat is null && _actor.Movement is null && _actor.ColocatedWith(guest) &&
		_actor.CanSee(guest) && guest.CanSee(_actor) &&
		!CardSession.Nearby(guest, true).Any(s => s.Seat(guest) is not null || s.Table.Game?.Lender == guest.InstanceId) &&
		!GamingWork.Supervising(guest);

	private static IGameItem? Equipment(ICharacter npc, TableGameRules rules)
	{
		var accessible = npc.Body.HeldItems.Concat(npc.Body.ExternalItems
			.Where(bag => bag.GetItemType<IOpenable>()?.IsOpen != false)
			.SelectMany(bag => bag.GetItemType<IContainer>()?.Contents ?? []));
		return accessible.FirstOrDefault(item => npc.CanSee(item) && !item.Deleted &&
			(rules.UsesDice
				? item.GetItemType<DiceGameItemComponent>() is { InPlay: false } dice && dice.Supports(rules)
				: rules.Packs == 1 && item.GetItemType<PlayingCardPackGameItemComponent>() is { InPlay: false } pack &&
				  TableGameEquipment.Matches(rules, pack.State)));
	}

	internal static void InviteNewcomer(ICharacter npc, ICharacter entrant, GamePlayerAI ai)
	{
		var command = new CardCommand(entrant);
		if (!command.CanMeet(npc) || entrant.EffectsOfType<IProposalEffect>().Any() ||
		    CardSession.Nearby(entrant, true).Any(x => x.Seat(entrant) is not null))
		{
			return;
		}

		var place = GameVenues.Find(ai.Profile.Surface);
		if (ai.Profile.Illicit && ai.Profile.Surface != 0 && place is null) return;
		if (place is not null && (!GameVenues.RegularAvailable(npc, place) ||
		    GameVenues.Furniture(entrant, place) is not { } surface || CardSession.IsSurface(surface) ||
		    place.Service == GameVenues.Private && !GameVenues.CanSponsor(npc, place)))
		{
			return;
		}

		var entry = command.Catalogue().Where(p => ai.Profile.Allows(p.Id) &&
				(place is null || GameVenues.Permitted(place, place.RoomId, p.Id)))
			.OrderBy(p => Array.IndexOf(ai.Profile.Games, p.Id))
			.ThenBy(p => p.Rules.MaximumPlayers)
			.FirstOrDefault(p => Equipment(npc, p.Rules) is not null);
		if (entry is null || !ai.Accepts(npc, entrant, new PracticeGame(entry.Id, entry.RevisionNumber, entry.Rules)))
		{
			return;
		}

		var body = entrant.Body;
		var location = entrant.Location;
		entrant.AddEffect(new Accept(entrant, new GenericProposal(
			_ =>
			{
				try
				{
					Require(entrant.Body == body && entrant.Location == location &&
					        command.Catalogue().Contains(entry) && GamePlayerAI.Active(npc) == ai,
						"The offer is no longer available.");
					if (place?.Service == GameVenues.Private)
					{
						var current = GameVenues.Find(place.SurfaceId);
						Require(current is not null && current.VenueId == place.VenueId &&
						        GameVenues.CanSponsor(npc, current) && command.CanMeet(npc),
							"The offer is no longer available.");
						GameVenues.Invite(entrant, current, npc);
					}

					command.Challenge(npc, entry);
				}
				catch (InvalidMove e)
				{
					command.Send(e.Message);
				}
			}, _ => { }, () => { }, $"play {entry.Rules.Title} for free with {npc.HowSeen(entrant)}", "game")),
			TimeSpan.FromSeconds(30));
		command.Send($"{npc.HowSeen(entrant, true)} offers you a free game of {entry.Rules.Title.ColourName()}. " +
		             $"Use {"accept game".ColourCommand()} or {"decline game".ColourCommand()} within thirty seconds.");
	}

	private void Challenge(ICharacter npc, ITableGameRulesPrototype rules)
	{
		var ai = GamePlayerAI.Active(npc);
		Require(ai is not null && CanMeet(npc), "They are not available for a game.");
		Require(!CardSession.Nearby(_actor, true).Any(s => s.Seat(_actor) is not null), "Leave your current table first.");
		var game = new PracticeGame(rules.Id, rules.RevisionNumber, rules.Rules) { Lender = npc.InstanceId };
		Require(ai.Accepts(npc, _actor, game), "They decline that game.");
		var item = Equipment(npc, game.Rules);
		Require(item is not null, "They lack the right pieces. Start a game with your own equipment and invite them.");
		var surface = npc.Location.LayerGameItems(npc.RoomLayer)
			.FirstOrDefault(x => (ai.Profile.Surface == 0 || x.Id == ai.Profile.Surface) && x.IsItemType<ITable>() &&
				npc.ColocatedWith(x) && npc.CanSee(x) && _actor.CanSee(x) && !CardSession.IsSurface(x));
		Require(surface is not null || ai.Profile.Surface == 0, "Their usual table is unavailable right now.");
		Admission(_actor, GameVenues.Find(surface?.Id ?? 0), game);
		var host = new CardCommand(npc);
		host.PlaceEquipment(new StringStack(""), false, game, item, surface);
		_session = host._session;
		try
		{
			Require(_session.Intact && CanObserve(_actor, npc, item) && _actor.CanManipulateItem(item).Truth &&
			        ai.Accepts(npc, _actor, game), "You cannot play with those pieces here.");
			Join(_actor, lead: true);
		}
		catch (InvalidMove)
		{
			if (_session.Intact) _session.Edit().Commit(close: true);
			throw;
		}

		Send($"You lead a free round of {rules.Rules.Title.ColourName()}. Use game ready when you want to begin.");
		if (_session.Table.ByInvitation)
		{
			Send("This table is by invitation only. Use game invite <person> to offer a seat.");
		}
		if (ai.Profile.Teach)
		{
			Send(TableGameText.Guide(game.Rules, _actor, _session.Table.Game!.Handling));
		}

		ai.React(npc, _actor, "join");
	}

	private void InviteRegular(ICharacter npc, PracticeGame game)
	{
		var ai = GamePlayerAI.Active(npc);
		Require(ai is not null && CanMeet(npc) && _session.Willing(ai, npc, game) &&
		        GameLedger.CanFund(npc, game, ai.Profile), "They decline those terms or are unavailable.");
		var owner = Seat;
		var body = npc.Body;
		var session = _session;
		Require(session.Invite(npc, ai.Profile.Delay, () =>
		{
			if (!session.Intact || session.Table.Game is not { Phase: PracticePhase.Forming } current ||
			    current.Round != game.Round || current.Stake != game.Stake || session.Seat(_actor) != owner ||
			    !session.Available(_actor) || !Dealer || npc.Body != body || !CanMeet(npc) ||
			    !session.Willing(ai, npc, current) || !GameLedger.CanFund(npc, current, ai.Profile))
			{
				return;
			}

			try
			{
				Join(npc, regular: true);
				if (ai.Profile.Teach && current.Stake is null)
				{
					Send("Your opponent will wait for you. Use game rules to learn, then game ready.");
				}

				ai.React(npc, _actor, "join");
			}
			catch (InvalidMove e)
			{
				Send(e.Message);
			}
		}), "They are still considering your invitation.");
		Send($"{npc.HowSeen(_actor, true)} considers your invitation.");
	}
}
