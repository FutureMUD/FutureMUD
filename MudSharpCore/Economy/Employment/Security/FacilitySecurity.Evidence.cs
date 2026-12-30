#nullable enable

using MudSharp.Effects;
using MudSharp.Effects.Interfaces;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;

namespace MudSharp.Economy.Employment;

internal sealed partial class FacilitySecurity
{
	private sealed record Sighting(long Site, int Version, ICharacter Witness, ICharacter Subject, DateTime Until);
	private readonly List<Sighting> _sightings = [];

	internal string Inspect(SecuritySite site, ICharacter actor, IGameItem? item)
	{
		if (item?.GetItemType<PlayingCardPackGameItemComponent>() is not { InPlay: false } pack ||
		    pack.Prototype is not IPlayingCardPackPrototype print || !actor.Body.HeldItems.Contains(item) ||
		    !actor.CanSee(item) || !Free(actor) || !(CanManage(site, actor) || Staff(site, actor)))
			return "You need to be holding a closed pack that you can see.";

		var backs = pack.State.Cards;
		var marked = backs.Count(x => x.Mark.Length != 0);
		var different = backs.Count(x => x.Back != print.Pattern.Back);
		var result = $"You count {backs.Count.ToString("N0", actor)} of {print.Pattern.Faces.Count.ToString("N0", actor)} expected cards. " +
			$"{marked.ToString("N0", actor)} visibly marked, {different.ToString("N0", actor)} with different backs.";
		if (backs.Count != print.Pattern.Faces.Count || marked != 0 || different != 0)
		{
			Record(site, actor, null, "IrregularPack", $"{item.HowSeen(actor, colour: false)}. {result}");
			return $"{result} Set the pack aside if you wish. This does not tell you who handled it.";
		}
		return result;
	}

	internal static string? ObservedAct(string? action) => action switch
	{
		"out" => "slipping a card out of a hand",
		"stock" => "slipping a card out of the stock",
		"in" => "slipping an extra card into a hand",
		"switch" => "exchanging a card with a concealed one",
		"mark" => "making a mark on a card back",
		"shuffle" => "preserving the order of the cards through a false shuffle",
		"second" => "dealing from beneath the top card",
		"favour" => "controlling a die as it leaves the cup",
		_ => null
	};

	// Only observers selected by the normal line-of-sight and stealth checks reach this point.
	// A poor view supplies a cue, never a name, a card face or a basis for punishment.
	internal static void ObserveCards(ICharacter actor, IGameItem pack, IReadOnlyCollection<ICharacter> observers,
		string? action, bool alreadyNotified = false)
	{
		if (observers.Count == 0 || !Worlds.TryGetValue(actor.Gameworld, out var service) ||
		    (pack.GetItemType<PlayingCardPackGameItemComponent>()?.Session ??
		     pack.GetItemType<DiceGameItemComponent>()?.Session) is not { Intact: true } session ||
		    session.Table.Surface == 0) return;
		var act = ObservedAct(action);
		foreach (var site in service.Local(actor.Location))
		{
			var watchers = site.Posts.Where(p => p.SurfaceId == session.Table.Surface &&
					(Is(p, FacilityDuty.Table) || Is(p, FacilityDuty.Keeper)))
				.Select(service.Attendant).OfType<ICharacter>().Where(observers.Contains).Distinct().ToList();
			foreach (var witness in watchers)
			{
				if (!Together(witness, actor) || !witness.CanSee(actor) || !witness.CanSee(pack)) continue;
				if (act is null)
				{
					if (witness.IsPlayerCharacter)
						witness.OutputHandler.Send("You could ask to examine the equipment after play.");
					continue;
				}

				if (!alreadyNotified) witness.OutputHandler.Send($"You see {actor.HowSeen(witness)} {act}.");
				var station = service.DutyOf(witness)?.Post.Name ?? "Keeper";
				service.Record(site, witness, actor, "Handling", $"{station} observed {act}.");
				if (!service.Identified(witness, actor)) continue;
				service._sightings.Add(new Sighting(site.Id, site.Version, witness, actor,
					RuntimeClock.UtcNow.AddMinutes(2)));
				if (!witness.IsPlayerCharacter)
					service.Warn(site, witness, actor, FacilityIncident.ObservedHandling);
			}
		}
	}

	private sealed class TableAttention(ICharacter worker, SecurityPost post, Guid round, ICharacter guest)
		: Effect(worker), IRemoveOnMovementEffect
	{
		internal long Site { get; } = post.Site.Id;
		internal int Version { get; } = post.Site.Version;
		internal long Post { get; } = post.Id;
		internal Guid Round { get; } = round;
		internal long Guest { get; } = guest.InstanceId;
		internal long Body { get; } = guest.Body.Id;
		public bool ShouldRemove() => true;
		protected override string SpecificEffectType => "TableAttention";
		public override string Describe(IPerceiver voyeur) => "Watching one person's handling at a table.";
	}

	internal string Focus(SecuritySite site, ICharacter worker, ICharacter guest)
	{
		if (!Free(worker) || !Together(worker, guest) || !worker.CanSee(guest) || worker == guest)
			return "Choose someone visible at your station.";
		var post = site.Posts.FirstOrDefault(p => p.SurfaceId is > 0 &&
			(Is(p, FacilityDuty.Table) || Is(p, FacilityDuty.Keeper)) && Attendant(p) == worker);
		var session = post is null ? null : CardSession.Nearby(worker, true)
			.FirstOrDefault(s => s.Table.Surface == post.SurfaceId);
		// Do not confirm whether the guest is a player or reveal a private seating plan.
		if (session?.Table.Game is not { Phase: PracticePhase.Forming } game || session.Seat(worker) is not null ||
		    !CardSession.CanObserve(worker, guest, session.Anchor) || !worker.CanManipulateItem(session.Anchor).Truth)
			return "You must be on duty beside a table before play begins.";
		if (worker.EffectsOfType<TableAttention>().Any(e => e.Round == game.Round))
			return "You are already watching someone for this hand.";
		worker.RemoveAllEffects(e => e is TableAttention);
		worker.AddEffect(new TableAttention(worker, post!, game.Round, guest), TimeSpan.FromMinutes(65));
		return $"You concentrate on {guest.HowSeen(worker)} for this hand.";
	}

	internal static bool Watching(CardSession session, ICharacter witness, ICharacter actor)
	{
		if (session.Table.Surface == 0 || session.Seat(witness) is not null || !Free(witness) ||
		    !Together(witness, actor) || !Worlds.TryGetValue(actor.Gameworld, out var service)) return false;
		var focus = witness.EffectsOfType<TableAttention>().FirstOrDefault(x => x.Round == session.Table.Game?.Round);
		return focus is not null && focus.Guest == actor.InstanceId && focus.Body == actor.Body.Id &&
			service.Local(witness.Location).Any(site => site.Id == focus.Site && site.Version == focus.Version &&
				site.Posts.Any(p => p.Id == focus.Post && p.SurfaceId == session.Table.Surface &&
					(Is(p, FacilityDuty.Table) || Is(p, FacilityDuty.Keeper)) && service.Attendant(p) == witness));
	}

	internal string Complain(SecuritySite site, ICharacter actor, ICharacter guest, string reason)
	{
		if (reason.Length > 160) return "Please keep the reason to 160 characters or fewer.";
		if (reason.Length > 0 && Able(actor) && actor.CanSee(guest) && Together(actor, guest) &&
		    !_lastCall.ContainsKey((site.Id, Id(guest))))
		{
			foreach (var witness in site.Posts.Select(Attendant).OfType<ICharacter>().Distinct()
				         .Where(w => w != guest && CanSignal(actor, w)))
				witness.OutputHandler.Send($"Someone calls for help. They allege \"{reason.SubstituteANSIColour().StripANSIColour()}\".");
		}
		return Call(site, actor, guest, FacilityIncident.Complaint, FacilityResponse.Observe);
	}

	internal string RequestRemoval(SecuritySite site, ICharacter actor, ICharacter guest)
	{
		var notice = _notices.FirstOrDefault(x => x.Site.Id == site.Id && x.Guest == guest);
		if (notice is not { Refused: true } || notice.Issuer != actor || !MayRemove(notice))
			return "The guest must expressly refuse your request, be able to leave and have a clear way out.";
		return Call(site, actor, guest, FacilityIncident.Refusal, FacilityResponse.Escort);
	}

	internal string Withdraw(SecuritySite site, ICharacter actor, ICharacter guest)
	{
		bool Authorised(ICharacter caller) => caller == actor || CanManage(site, actor);
		var officers = _watch.Values.Where(x => x.Site.Id == site.Id && x.Response is { } call &&
				call.Target == guest && Authorised(call.Caller)).ToArray();
		var removed = _notices.RemoveAll(x => x.Site.Id == site.Id && x.Guest == guest && Authorised(x.Issuer));
		if (officers.Length == 0 && removed == 0) return "There is no order you can withdraw.";
		foreach (var guard in officers) StandDown(guard);
		Record(site, actor, guest, "Withdraw", "Withdrew an instruction to security.");
		return "You withdraw the instruction.";
	}
}
