#nullable enable
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Work.Projects.ConcreteTypes;
using System;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	internal sealed record Request(Scale Scale, string Rite, ICharacter Leader, ICharacter Patient,
		IRoom Room, long Revision, long RoomRevision, long LeaderVersion, long PatientVersion,
		object LeaderPresence, object PatientPresence, IGameItem? Vessel, string? Incident, string? Expected,
		string Operation, DateTime Expiry, string? Contents = null, double? Withdrawal = null,
		Func<IPerceivable, bool>? PowerCheck = null);

	internal bool KnowsRite(ICharacter actor, InfluenceRite rite) =>
		rite.Available && Knows(actor, rite.KnowledgeId) &&
		(IsMinistry(rite) ? _world is IInfluenceMinistryRegistry :
			rite.SchoolId is null || actor.Capabilities.Any(x => x.School.Id == rite.SchoolId)) &&
		Permitted(actor, rite.AccessProgId);

	internal bool PresentForOffer(Request request) =>
		ReferenceEquals(request.LeaderPresence, Link(request.Leader)) &&
		ReferenceEquals(request.PatientPresence, Link(request.Patient)) &&
		ReferenceEquals(request.Room, request.Leader.Location) &&
		ReferenceEquals(request.Room, request.Patient.Location) &&
		request.Leader.RoomLayer == request.Patient.RoomLayer;

	internal InfluenceResult RequestRite(Scale scale, string key, ICharacter leader, ICharacter patient,
		IGameItem? vessel, string? incident, out Request? request, Func<IPerceivable, bool>? powerCheck = null)
	{
		request = null;
		if (!scale.Active || !scale.Rules.Rites.TryGetValue(key, out var rite) || IsMinistry(rite) ||
			!Live(leader) || !Live(patient) || !scale.Applies(leader) || !scale.Applies(patient) ||
			!KnowsRite(leader, rite))
			return InfluenceResult.No("You do not know a usable rite by that name.");
		if (rite.Attended && Id(leader) == Id(patient)) return InfluenceResult.No("Another person must attend this rite.");
		if (rite.Kind == InfluenceRiteKind.Ward && !ReferenceEquals(leader, patient))
			return InfluenceResult.No("This rite affects the site, not a patient.");
		var first = Link(leader);
		var second = Link(patient);
		if (first is null || second is null || leader.Location is not { } site)
			return InfluenceResult.No("Both participants must be present.");
		var a = Get(scale, Id(leader));
		var b = Get(scale, Id(patient));
		var now = Now;
		Settle(scale, a, now);
		if (a != b) Settle(scale, b, now);
		var expected = incident is not null ? b.State.Marks.GetValueOrDefault(incident)?.Stage : null;
		var proposed = new Request(scale, key, leader, patient, site, scale.Row.Revision, Site(scale, site.Id).Revision,
			a.Changes, b.Changes, first, second, vessel, incident, expected, $"rite/{Guid.NewGuid():N}", now.AddSeconds(60),
			PowerCheck: powerCheck);
		var result = Evaluate(proposed, false, out var plan);
		if (result.Success)
			request = proposed with { Contents = plan?.OriginalContents, Withdrawal = plan?.Offered.TotalVolume };
		return result;
	}

	private BodyLink? Link(ICharacter actor) =>
		_present.GetValueOrDefault(Id(actor))?.Find(x => ReferenceEquals(x.Actor, actor));

	internal InfluenceResult Complete(Request request) => Evaluate(request, true, out _);

	private InfluenceResult Evaluate(Request request, bool perform, out InfluenceDose? dose)
	{
		dose = null;
		var scale = request.Scale;
		var actor = request.Leader;
		var patient = request.Patient;
		var room = request.Room;
		if (!scale.Active || scale.Row.Revision != request.Revision || Now > request.Expiry ||
			!scale.Rules.Rites.TryGetValue(request.Rite, out var rite) || !rite.Available || IsMinistry(rite))
			return InfluenceResult.No("The rite has expired or changed.");
		if (perform && Replay(scale, request.Operation, rite.Kind == InfluenceRiteKind.Ward ? null : Id(patient), request.Incident) is { } replay) return replay;
		using var environment = perform && request.Vessel is not null
			? EnvironmentalExposureService.Changing(request.Vessel) : null;
		if (perform && rite.LiquidId.HasValue) _world.SaveManager.Flush();
		var a = Get(scale, Id(actor));
		var b = Get(scale, Id(patient));
		var now = Now;
		Settle(scale, a, now);
		if (a != b) Settle(scale, b, now);
		if (!Live(actor) || !Live(patient) || !CharacterState.Able.HasFlag(actor.State) ||
			!CharacterState.Able.HasFlag(patient.State) || actor.Movement is not null || patient.Movement is not null ||
			actor.Combat is not null || patient.Combat is not null ||
			!ReferenceEquals(request.LeaderPresence, Link(actor)) || !ReferenceEquals(request.PatientPresence, Link(patient)) ||
			!ReferenceEquals(actor.Location, room) || !ReferenceEquals(patient.Location, room) ||
			actor.RoomLayer != patient.RoomLayer || !LocalProjectSpatialRules.IsAtSite(
				RouteSpatialService.Instance.GetEffectiveLocation(actor), patient) ||
			a.Changes != request.LeaderVersion || b.Changes != request.PatientVersion ||
			Site(scale, room.Id).Revision != request.RoomRevision)
			return InfluenceResult.No("The participants or site changed. Begin the rite again.");

		var site = Ground(scale, room, now);
		if (rite.Ground is not null && (!site.HasValue || !rite.Ground.Contains(site.Value.Effective)))
			return InfluenceResult.No("The ground here is unsuitable for this rite.");
		if (!KnowsRite(actor, rite) || request.PowerCheck?.Invoke(patient) == false ||
		    rite.Role is not null && !a.State.Check(scale.Rules, rite.Role).Allowed)
			return InfluenceResult.No("The officiant is not eligible for this rite.");
		if (rite.InstrumentId is { } proto && !actor.Body.HeldOrWieldedItems.Any(x =>
			x.Prototype.Id == proto && ItemManipulationGuard.CanManipulate(actor, out _, x)))
			return InfluenceResult.No("Hold the required instrument.");
		var cooldown = "rite/" + request.Rite;
		if (rite.Kind == InfluenceRiteKind.Resolve && string.IsNullOrWhiteSpace(request.Incident))
			return InfluenceResult.No("Specify the obligation to address.");
		if (rite.LiquidId is { } liquid)
		{
			var prepared = InfluenceDose.Prepare(actor, request.Vessel, liquid, rite.Volume, null, out dose);
			if (!prepared.Allowed) return InfluenceResult.No(prepared.Reason);
			if (perform && request.Contents != dose!.OriginalContents)
				return InfluenceResult.No("The vessel contents changed. Begin the rite again.");
		}
		else if (request.Vessel is not null) return InfluenceResult.No("This rite takes no liquid.");

		var candidate = b.State.Copy();
		var leader = a.State.Copy();
		var rules = scale.Rules;
		if (rite.Kind == InfluenceRiteKind.Surety && (a == b ||
			(rite.Cost < 0 ? leader.Earned + rite.Cost < rules.Neutral : leader.Earned + rite.Cost > rules.Neutral) ||
			leader.ChangeEarned(rules, rite.Cost) != rite.Cost ||
			leader.Read(rules).Standing - a.State.Read(rules).Standing != rite.Cost))
			return InfluenceResult.No("The officiant cannot give the full amount.");

		// Never reveal another person's exposure, cooling period or obligation by probing an offer.
		// The recipient authorises that check by accepting. All costs remain tentative until commit.
		if (!perform && !ReferenceEquals(actor, patient))
			return InfluenceResult.Yes(DescribeRite(rite, patient, dose?.Offered.TotalVolume));
		if (!b.State.Ready(cooldown)) return InfluenceResult.No("The previous treatment must wear off first.");
		var before = candidate.Read(rules);
		var outcome = "The rite is complete.";
		switch (rite.Kind)
		{
			case InfluenceRiteKind.Ward:
				if (site is not { Locked: false } ground || !Permanent(room))
					return InfluenceResult.No("This ground cannot be warded.");
				var old = Site(scale, room.Id);
				var distance = rules.Neutral - ground.Durable;
				if (old.Data.Expires > now || !InfluenceState.Allows(rite.Direction, distance))
					return InfluenceResult.No("The ward would have no effect here.");
				var ward = ground.Durable + Math.Sign(distance) * Math.Min(Math.Abs(distance), rite.Amount);
				if (!perform) return InfluenceResult.Yes(DescribeRite(rite, actor, dose?.Offered.TotalVolume));
				SaveSites(scale, [(room, old, old.Data with { Ward = ward, Expires = now.AddSeconds(rite.DurationSeconds) })],
					request.Operation, "ward", Id(actor), "The ward takes effect. The underlying ground is unchanged.", dose,
					(a, cooldown, rite.CooldownSeconds));
				return InfluenceResult.Yes("The ward takes effect. The underlying ground is unchanged.");
			case InfluenceRiteKind.Cleanse:
			case InfluenceRiteKind.Surety:
				var treatment = Treat(rules, rite, candidate, before, !perform);
				if (!treatment.Success) return treatment;
				outcome = treatment.Message;
				break;
			case InfluenceRiteKind.Examine:
				outcome = $"The reading is {before.Band ?? "indistinct"}." + Safety(rules, candidate, rite);
				if (site.HasValue) outcome += $" The ground reads {rules.Band(site.Value.Effective)?.Label ?? "indistinct"}.";
				break;
			case InfluenceRiteKind.Protect:
				var protection = rules.Protections[rite.Protection!];
				candidate.ProtectionUntil[rite.Protection!] = candidate.Age + protection.Seconds!.Value * TimeSpan.TicksPerSecond;
				outcome = "The protection takes hold.";
				break;
			case InfluenceRiteKind.Resolve:
				if (request.Incident is null || request.Expected is null ||
					!candidate.Resolve(rules, request.Incident, request.Expected, rite.Transition!, request.Revision, now,
						Id(actor), request.Rite).Allowed)
					return InfluenceResult.No("There is no eligible obligation for that rite.");
				outcome = "The witnessed obligation has been settled.";
				break;
		}

		if (!perform) return InfluenceResult.Yes(DescribeRite(rite, patient, dose?.Offered.TotalVolume) + (rite.Kind is InfluenceRiteKind.Cleanse or InfluenceRiteKind.Surety
			? " " + outcome : string.Empty));
		candidate.Spend(cooldown, rite.CooldownSeconds);
		var paired = rite.Kind == InfluenceRiteKind.Surety;
		var receipt = rite.Kind == InfluenceRiteKind.Resolve
			? Resolution(scale, b, candidate, request.Operation, request.Incident!, rite.Transition!, Id(actor), request.Rite)
			: Receipt(scale, request.Operation, "rite", Id(actor),
				new InfluenceAudit(request.Rite, outcome, Before: before, After: candidate.Read(rules),
					OtherId: paired ? a.Id : null, OtherBefore: paired ? a.State.Read(rules) : null,
					OtherAfter: paired ? leader.Read(rules) : null, Source: request.Vessel?.Id.ToString()),
				b.Id, room.Id, request.Incident);
		// Determine susceptibility from the untreated reading. Only a committed dose can cause injury.
		var contact = dose is not null && rite.Kind == InfluenceRiteKind.Cleanse &&
		              scale.Rules.Devotion?.Contact is { Enabled: true } reaction && rite.LiquidId == reaction.LiquidId &&
		              Susceptible(patient, before.Present, reaction) ? reaction : null;
		Commit(scale, receipt, paired ? [(a, leader), (b, candidate)] : [(b, candidate)], dose);
		if (contact is not null) ContactDamage(scale, patient, contact, rite.Volume);
		return InfluenceResult.Yes(outcome);
	}

	// Only the proposed recipient can see how the dose would affect their own signs and safety.
	// The initiator receives identical offer terms regardless of the recipient's private condition.
	internal string TreatmentPreview(Request request, ICharacter viewer)
	{
		var scale = request.Scale;
		if (!ReferenceEquals(viewer, request.Patient) ||
			!scale.Active || scale.Row.Revision != request.Revision ||
			!scale.Rules.Rites.TryGetValue(request.Rite, out var rite) ||
			rite.Kind is not (InfluenceRiteKind.Cleanse or InfluenceRiteKind.Surety) ||
			!scale.People.TryGetValue(Id(viewer), out var person)) return string.Empty;

		var state = Projection(scale, person, Now).Copy();
		var warning = rite.Kind == InfluenceRiteKind.Cleanse && scale.Rules.Devotion?.Contact is { Enabled: true } contact &&
		              contact.LiquidId == rite.LiquidId && Susceptible(viewer, state.Read(scale.Rules).Present, contact)
			? contact.Warning + " " : string.Empty;
		if (ReferenceEquals(viewer, request.Leader)) return warning.Trim();
		if (!state.Ready("rite/" + request.Rite)) return "The previous treatment must wear off first.";
		return warning + Treat(scale.Rules, rite, state, state.Read(scale.Rules), true).Message;
	}

	private static InfluenceResult Treat(InfluenceDefinition rules, InfluenceRite rite, InfluenceState candidate,
		InfluenceReading before, bool preview)
	{
		var removed = candidate.Cleanse(rite.Amount, rite.Direction);
		if (removed == 0) return InfluenceResult.No("There is no exposure this treatment could remove.");
		var after = candidate.Read(rules);
		if (rite.Kind == InfluenceRiteKind.Surety && (removed != rite.Amount ||
			Math.Abs(after.Present - before.Present) != rite.Amount))
			return InfluenceResult.No("Both parties must be able to give and receive the full amount.");
		var message = (preview, candidate.ExposureUnits == 0) switch
		{
			(true, true) => "This would clear your exposure.",
			(true, false) => "Some exposure would remain.",
			(false, true) => "The last of the exposure has cleared.",
			_ => "Some exposure remains."
		};
		if (before.Band is not null && before.Band == after.Band)
			message += preview ? " The visible signs would stay much the same." : " The visible signs remain much the same.";
		return InfluenceResult.Yes(message + Safety(rules, candidate, rite, preview));
	}

	private static string Safety(InfluenceDefinition rules, InfluenceState state, InfluenceRite rite, bool preview = false)
	{
		if (rite.TestGround is not { } test) return string.Empty;
		var reaction = rules.Conflict(state.Read(rules).Present, test).Value;
		if (reaction is null or { RecordOnly: true })
			return preview ? " The tested threshold would be safe." : " The tested threshold is safe at present.";
		return reaction.Damage > 0 || reaction.Pain > 0 || reaction.Stun > 0
			? " The tested threshold would still hurt without protection."
			: " The tested threshold would still react.";
	}

	public InfluenceOffering? Offer(ICharacter actor, IGameItem focus, IGameItem source, double amount)
	{
		var scale = _scales.Values.FirstOrDefault(s => s.Rules.Settlements.Values.Any(x => x.FocusId == focus.Prototype.Id));
		if (scale is null) return null;
		var room = actor.Location;
		if (!scale.Active || !scale.Applies(actor) || !Live(actor) || !Permanent(room) ||
			!ReferenceEquals(focus.Location, room) || actor.RoomLayer != focus.RoomLayer ||
			!ItemManipulationGuard.CanManipulate(actor, out _, focus, source))
			return new InfluenceOffering(null, "The site or offering focus is unavailable.");
		using var environment = EnvironmentalExposureService.Changing(source);
		_world.SaveManager.Flush();
		var now = Now;
		var person = Get(scale, Id(actor));
		Settle(scale, person, now);
		var old = Site(scale, room.Id);
		if (old.Data.Claim is not { Ready: true } claim ||
			!scale.Rules.Settlements.TryGetValue(claim.Step, out var step) || step.FocusId != focus.Prototype.Id ||
			Ground(scale, room, now) is not { Locked: false } ground || !step.From.Contains(ground.Durable) ||
			ground.Durable != claim.From || !ReferenceEquals(actor.Location, room) || !Live(actor))
			return new InfluenceOffering(null, "No matching work here is ready for this offering.");
		if (!Knows(actor, step.KnowledgeId) || step.Role is not null && !person.State.Check(scale.Rules, step.Role).Allowed)
			return new InfluenceOffering(null, "You lack the knowledge or eligibility to complete this offering.");
		var prepared = InfluenceDose.Prepare(actor, source, step.LiquidId, step.Volume, amount, out var dose);
		if (!prepared.Allowed) return new InfluenceOffering(null, prepared.Reason);
		var result = step.Message ?? "The ground is sealed.";
		var data = new InfluenceSite(SiteBinding.Override, step.Target);
		SaveSites(scale, [(room, old, data)], $"seal/{claim.Project}", "seal", Id(actor),
			$"Project #{claim.Project}, focus #{focus.Id}, vessel #{source.Id}. {result}", dose);
		return new InfluenceOffering(dose!.Offered, result);
	}
}
