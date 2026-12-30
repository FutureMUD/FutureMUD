#nullable enable

using MudSharp.Economy.Currency;
using MudSharp.GameItems.Cards;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private const string HostHelp = @"#3game host offers#0 - find work here. A first lesson requires no job.
#3game host take lesson|shift [table]#0 - accept one local booking at the stated fee
#3game host status#0 - check progress. Start or find a game at your assigned table.
#3game host introduce <guest|seat number>#0 - welcome a seated guest before play
#3game host check#0 - inspect the pieces and explain the rules before anyone deals
#3game host ask <employee>#0 - ask an on-duty NPC to host your proposed game
#3game host vouch|object <host>#0 - as the guest, acknowledge or dispute the service after play
#3game host close#0 - finish witnessed work. #3game host cancel#0 releases an unfinished booking.
#3game host collect#0 - receive outstanding fees with a free hand
You can demonstrate with counters. Stay out of any game for money you supervise. A result reached by abandoning the table earns nothing. Your guest can be a regular. A PC guest must vouch for you. Complete your shift before closing time.";

	private void Hosting(StringStack input)
	{
		var action = Word(input);
		switch (action)
		{
			case "":
			case "help":
				Send(HostHelp.SubstituteANSIColour());
				return;
			case "collect":
				End(input);
				var claims = GamingWork.Owing(_actor);
				Require(claims.Count != 0, "You have no outstanding hosting fees.");
				foreach (var claim in claims)
				{
					var paid = GamingWork.Collect(_actor, claim);
					Send(paid ? $"You collect {HostMoney(claim.CurrencyId, claim.Fee)} for hosting."
						: "The fee is still due. Check your hands and carrying capacity, then try again.");
				}
				return;
		}

		GamingWork.Expire(_actor.Gameworld);
		switch (action)
		{
			case "offers":
				End(input);
				HostingOffers();
				return;
			case "take":
				TakeBooking(input);
				return;
			case "ask":
				AskEmployee(input);
				return;
			case "vouch":
			case "object":
				Acknowledge(input, action == "vouch");
				return;
		}

		var work = GamingWork.Active(_actor);
		Require(work is not null, "You have no active booking. Use game host offers or game host collect.");
		if (action == "cancel")
		{
			End(input);
			Require(GamingWork.Release(_actor.Gameworld, work), "The booking could not be released. Check game host status.");
			Send("You release the unfinished booking. Any reserved fee returns to the establishment.");
			return;
		}

		var place = GameVenues.Find(work.SurfaceId);
		Require(place is not null, "The table is unavailable. Use game host cancel to release your booking.");
		if (action == "status")
		{
			End(input);
			var step = work.WitnessedAt is not null ? "Your guest has vouched for the hand. Use game host close." :
				work.PlayedAt is not null ? "Ask the guest to use game host vouch <host> or game host object <host>." :
				work.CheckedAt is not null ? "Finish the hand together. For a new hand, introduce the guest again." :
				work.GuestId is not null ? "Use game host check before the deal." :
				"Arrange a game and use game host introduce <guest> before anyone confirms.";
			Send($"{place.Venue.Name.ColourName()} - {place.Label.ColourName()} ({Hours(place.Venue, _actor)}). {step}");
			return;
		}

		Require(GamingWork.Current(_actor, place, work) && GameVenues.Furniture(_actor, place) is { } furniture &&
		        CanObserve(_actor, _actor, furniture), "You must be on duty and at your booked table.");
		if (action == "close")
		{
			End(input);
			Require(GamingWork.Close(_actor, place, work),
				"Complete a checked hand and have a guest vouch for you first. Use game host status.");
			Send(work.Fee > 0 ? $"The evening is recorded. Use {"game host collect".ColourCommand()} for {HostMoney(work.CurrencyId, work.Fee)}."
				: "You finish the hosting task under your employment contract.");
			if (work.Lesson && place.Venue.JobListingId is { } job && _actor.IsPlayerCharacter)
			{
				Send($"You can now apply for regular work. Use {($"job preview {job}").ColourCommand()} and {($"job apply {job}").ColourCommand()} here.");
			}

			if (NearbyGuest(work) is { } witness) GamingWork.Notify(place, _actor, witness, "close");
			return;
		}

		Require(action is "introduce" or "check", "Use game host help for hosting commands.");
		_session = CardSession.Nearby(_actor, true).FirstOrDefault(x => x.Table.Surface == work.SurfaceId) ??
		           throw new InvalidMove("Arrange a game on your assigned table first.");
		var checking = action == "check";
		if (checking) End(input);
		var guest = checking ? NearbyGuest(work) : HostingGuest(input.SafeRemainingArgument);
		Require(guest is not null && GamingWork.Prepare(place, _actor, guest, work, _session, checking),
			"Introduce a seated guest, then check the pieces before the deal. Use a new hand if that step has passed.");
		PresentWork(place, _actor, guest, _session, checking);
	}

	private ICharacter? HostingGuest(string key)
	{
		if (!int.TryParse(key.TrimStart('#'), out var number)) return Person(key);
		var guest = _session.Player(number);
		return guest is not null && guest != _actor && _session.Available(guest) &&
		       CanObserve(_actor, guest, _session.Anchor) ? guest : null;
	}

	private ICharacter? NearbyGuest(GamingBooking work) => _actor.Location.LayerCharacters(_actor.RoomLayer)
		.FirstOrDefault(x => GameLedger.Identity(x) == work.GuestId && _actor.ColocatedWith(x) && _actor.CanSee(x));

	private string HostMoney(long currency, decimal amount) =>
		_actor.Gameworld.Currencies.Get(currency)?.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()
		?? "an outstanding fee";

	private void HostingOffers()
	{
		var places = GameVenues.Nearby(_actor).Where(x => x.Venue.ShopId is not null).ToList();
		Require(places.Count != 0, "No hosting work is advertised here.");
		var active = GamingWork.Active(_actor);
		foreach (var place in places)
		{
			var venue = place.Venue;
			var shift = GamingShift.Current(_actor.Gameworld, venue);
			var lesson = place.Service == GameVenues.Lesson && _actor.IsPlayerCharacter;
			var label = $"{venue.Name.ColourName()} - {place.Label.ColourName()} ({Hours(venue, _actor)})";
			if (venue.ShopId is not { } shopId || _actor.Gameworld.Shops.Get(shopId) is not { } shop) continue;
			var job = venue.JobListingId;
			var availability = !shift.Open ? "Hosting is closed." :
				active is not null ? "You already have a booking. Use game host status." :
				BookingProblem(place) is { } problem ? problem :
				GamingWork.AtTable(place.SurfaceId) is not null || _actor.IsPlayerCharacter && GamingWork.Taken(place, shift)
					? "Already booked." :
				lesson && GamingWork.Qualified(_actor, venue.Id) ? "Your first lesson is complete." :
				GamingDuty.For(_actor, venue, shop, lesson) is null ? job is null ? "No regular job is posted." :
					$"Requires the hosting job. Use {($"job preview {job}").ColourCommand()}." :
				_actor.IsPlayerCharacter && !GamingWork.CanPay(shop, venue.Fee) ? "No funded booking available." :
				(_actor.IsPlayerCharacter ? HostMoney(shop.Currency.Id, venue.Fee) : "On duty") +
				$" - {($"game host take {(lesson ? "lesson" : "shift")} {place.SurfaceId}").ColourCommand()}";
			Send($"{label} - {availability}");
		}
	}

	private string? BookingProblem(GamingTable place)
	{
		if (GameVenues.Furniture(_actor, place) is not { } surface || CardSession.IsSurface(surface))
		{
			return "Wait until this table is free before booking it.";
		}

		var regular = Regular(place);
		if (regular is not null && !CanMeet(regular)) regular = null;
		foreach (var entry in Catalogue().Where(x => GameVenues.Permitted(place, place.RoomId, x.Id)))
		{
			if (Equipment(_actor, entry.Rules) is not null ||
			    regular is not null && GamePlayerAI.Active(regular) is { } ai &&
			    ai.Profile.Allows(entry.Id) && Equipment(regular, entry.Rules) is not null)
			{
				return null;
			}
		}

		return "No suitable pieces are available. Bring a complete set or wait for the lender.";
	}

	private void TakeBooking(StringStack input)
	{
		var kind = Word(input);
		Require(kind is "lesson" or "shift", "Use game host take lesson|shift [table].");
		var lesson = kind == "lesson";
		var key = input.SafeRemainingArgument;
		var place = SelectPlace(GameVenues.Nearby(_actor).Where(x => x.Venue.ShopId is not null &&
			(lesson ? x.Service == GameVenues.Lesson : x.Service != GameVenues.Lesson || !_actor.IsPlayerCharacter)), key);
		if (BookingProblem(place) is { } problem) throw new InvalidMove(problem);
		Require(GamingWork.Start(_actor, place, lesson, out var error), error);
		Send($"Your booking at {place.Label.ColourName()} is recorded. " +
		     (_actor.IsPlayerCharacter ? $"The house sets aside {HostMoney(_actor.Gameworld.Shops.Get(place.Venue.ShopId!.Value)!.Currency.Id, place.Venue.Fee)}. " : "") +
		     "Arrange a hand and use game host introduce <guest> before the deal.");
		if (lesson && !string.IsNullOrWhiteSpace(place.Venue.LessonPrompt)) Send(place.Venue.LessonPrompt);
	}

	private static void PresentWork(GamingTable place, ICharacter host, ICharacter guest, CardSession session, bool checking)
	{
		var game = session.Table.Game!;
		if (session.Seat(host) is null) session.Spectate(host, true);
		session.Announce(viewer => checking
			? $"{host.HowSeen(viewer, true)} {(viewer == host ? "check" : "checks")} the {(game.Rules.UsesDice ? "dice" : "pack and card backs")} and {(viewer == host ? "explain" : "explains")} the rules. " +
			  (game.Stake is null ? "Only practice counters are at stake." : session.Quote(game, viewer)) + " Use game rules for details."
			: $"{host.HowSeen(viewer, true)} {(viewer == host ? "welcome" : "welcomes")} {guest.HowSeen(viewer)} to the table.");
		host.OutputHandler.Send(checking
			? "You checked the count and visible features. This does not certify every face or the balance of the dice. Stay for the outcome, then use game host status."
			: "Use game host check before the deal.");
		GamingWork.Notify(place, host, guest, checking ? "check" : "introduce");
	}

	private void AskEmployee(StringStack input)
	{
		var host = _actor.TargetActor(input.SafeRemainingArgument);
		Require(host is not null && _actor.IsPlayerCharacter && GamePlayerAI.Active(host) is not null &&
		        _actor.ColocatedWith(host) && _actor.CanSee(host), "Choose an available gaming employee here.");
		SelectTable(new StringStack(""), false);
		Require(_session.Available(_actor) && Table.Game is { Phase: PracticePhase.Forming } game &&
		        (game.Stake is null || _session.Seat(host) is null), "Take a seat before play. A host must sit out a wager.");
		var place = GameVenues.Find(Table.Surface);
		Require(place is not null && GamingWork.Together(_session, host, _actor) &&
		        (place.Venue.KeeperId == GameLedger.Identity(host) ||
		         GameVenues.Nearby(host).Any(x => x.VenueId == place.VenueId && x.RegularId == GameLedger.Identity(host))) &&
		        !CardSession.Nearby(host, true).Any(x => x != _session && x.Seat(host) is not null),
			"The employee is not assigned to this table.");
		Require(GamingWork.Start(host, place, false, out var error), error);
		var work = GamingWork.Active(host)!;
		if (!GamingWork.Prepare(place, host, _actor, work, _session, false) ||
		    !GamingWork.Prepare(place, host, _actor, work, _session, true))
		{
			GamingWork.Release(_actor.Gameworld, work);
			throw new InvalidMove("They cannot host this hand at present.");
		}

		PresentWork(place, host, _actor, _session, false);
		PresentWork(place, host, _actor, _session, true);
		Send("After the game, use game host vouch <host> or game host object <host>.");
	}

	private void Acknowledge(StringStack input, bool agrees)
	{
		var host = _actor.TargetActor(input.SafeRemainingArgument);
		Require(host is not null && host != _actor && _actor.IsPlayerCharacter && _actor.ColocatedWith(host) &&
		        _actor.CanSee(host) && host.CanSee(_actor), "Choose your host here.");
		var work = GamingWork.Active(host);
		var place = work is null ? null : GameVenues.Find(work.SurfaceId);
		Require(work is not null && place is not null &&
		        GameVenues.Furniture(_actor, place) is not null && GamingWork.Current(host, place, work) &&
		        GamingWork.Vouch(_actor, work, agrees), "You are not the outstanding witness for a completed hand here.");
		Send(agrees ? "You vouch for the hosting. The result stands." : "You dispute the service. The result stands.");
		host.OutputHandler.Send(agrees ? "Your guest vouches for the hand. Use game host close."
			: "Your guest disputes the service. Introduce a guest for a fresh hand or release the booking.");
		GamingWork.Notify(place, host, _actor, agrees ? "vouch" : "object");
		if (work.ContractId is not null && GamePlayerAI.Active(host) is not null)
		{
			if (!agrees) GamingWork.Release(_actor.Gameworld, work);
			else if (GamingWork.Close(host, place, work)) GamingWork.Notify(place, host, _actor, "close");
		}
	}
}
