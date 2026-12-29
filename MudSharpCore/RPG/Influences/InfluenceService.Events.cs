#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MudSharp.RPG.Influences;

internal readonly record struct InfluenceResult(bool Success, string Message, bool Replay = false)
{
	internal static InfluenceResult No(string message) => new(false, message);
	internal static InfluenceResult Yes(string message) => new(true, message);
}

internal sealed partial class InfluenceService
{
	internal static bool Key(string? value) => value is { Length: > 0 and <= 140 } &&
		value.All(x => char.IsAsciiLetterOrDigit(x) || x is '-' or '_' or ':' or '.');

	private static string Operation(string key) => key.Length <= 190
		? key
		: "sha256/" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));

	private static InfluenceReceipt Receipt(Scale scale, string key, string kind, long? actorId,
		InfluenceAudit audit, long? person = null, long? room = null, string? incident = null) => new()
	{
		ScaleId = scale.Row.Id, DefinitionRevision = scale.Row.Revision, Operation = Operation(key),
		Kind = kind, ActorId = actorId, CharacterId = person, RoomId = room,
		Incident = incident, RecordedUtc = Now, Details = InfluenceJson.Write(audit)
	};

	private InfluenceResult? Replay(Scale scale, string key, long? subject = null, string? incident = null)
	{
		var previous = _store.Receipt(scale.Row.Id, Operation(key));
		if (previous is null) return null;
		if (previous.CharacterId != subject || previous.Incident != incident)
			return InfluenceResult.No("That completion has already been used elsewhere.");
		var audit = InfluenceJson.Read<InfluenceAudit>(previous.Details);
		return new InfluenceResult(true, audit.Result, true);
	}

	internal IReadOnlyList<InfluenceReceipt> History(Scale scale, long? subject, int count = 15) =>
		_store.Read(db => db.InfluenceReceipts.AsNoTracking()
			.Where(x => x.ScaleId == scale.Row.Id && (!subject.HasValue || x.CharacterId == subject ||
				x.Kind == "rite" && x.ActorId == subject))
			.OrderByDescending(x => x.Id).Take(count).ToArray());

	/// <summary>Never publish a replacement, message or callback until the whole operation is durable.</summary>
	private void Commit(Scale scale, InfluenceReceipt receipt,
		IReadOnlyList<(Participant Person, InfluenceState Candidate)> changes,
		InfluenceDose? dose = null, IReadOnlyList<ReserveChange>? reserves = null,
		IReadOnlyList<InfluenceReceipt>? additional = null)
	{
		var now = receipt.RecordedUtc;
		foreach (var (person, state) in changes)
			state.Advance(scale.Rules, person.Sources, TimeSpan.Zero, now);
		_store.Commit(changes.Select(x => Row(scale, x.Person, x.Candidate)), [],
			additional is null ? [receipt] : [receipt, .. additional], db =>
		{
			dose?.Write(db);
			if (reserves is not null)
				foreach (var reserve in reserves) reserve.Write(db);
		});
		dose?.Publish();
		if (reserves is not null)
			foreach (var reserve in reserves) Publish(reserve);
		var notices = changes.Select(x => (x.Person, Band: x.Person.State.Read(scale.Rules).Band)).ToArray();
		foreach (var (person, state) in changes)
		{
			person.State = state;
			person.Changes++;
			Saved(scale, person);
			Schedule(scale, person);
		}
		foreach (var (person, band) in notices) Feedback(scale, person, band, now);
		dose?.Notify();
	}

	public bool Observes(InfluenceFactKind kind) => _scales.Values.Any(x => x.Active &&
		x.Rules.Causes.Values.Any(rule => rule.Fact == kind ||
			kind == InfluenceFactKind.Sober && rule.Fact == InfluenceFactKind.VoluntaryIntoxication ||
			kind == InfluenceFactKind.DisputedDeath && rule.Fact == InfluenceFactKind.Killing));

	public void Report(InfluenceFact fact)
	{
		if (Id(fact.Actor) <= 0 || !Key(fact.Occurrence) || fact.Actor.IsGuest) return;
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || !scale.Applies(fact.Actor)) continue;
			var binding = scale.Rules.Causes.FirstOrDefault(x => x.Value.Fact == (fact.Kind switch
			{
				InfluenceFactKind.Sober => InfluenceFactKind.VoluntaryIntoxication,
				InfluenceFactKind.DisputedDeath => InfluenceFactKind.Killing,
				_ => fact.Kind
			}));
			if (binding.Value is null) continue;
			try
			{
				var id = Id(fact.Actor);
				var evidence = $"{fact.Kind.DescribeEnum()} {fact.Evidence}".Trim();
				var logKey = $"fact/{id}/{fact.Kind}/{fact.Occurrence}";
				// A retry of an observed fact must never promote it just because the builder
				// switched modes. An explicit staff finding can still classify the incident.
				if (Replay(scale, logKey, id, fact.Occurrence) is not null) continue;
				if (binding.Value.RecordOnly || fact.Kind == InfluenceFactKind.DisputedDeath)
				{
					_store.Commit([], [], [Receipt(scale, logKey, "observed", id,
						new InfluenceAudit(evidence, "Recorded for review.", OtherId: fact.TargetId, Source: binding.Key),
						id, incident: fact.Occurrence)]);
					continue;
				}

				if (fact.Kind == InfluenceFactKind.Sober)
				{
					var person = Get(scale, id);
					if (!person.State.Intoxicated) continue;
					Settle(scale, person, Now);
					var candidate = person.State.Copy();
					candidate.Intoxicated = false;
					Commit(scale, Receipt(scale, logKey, "rearm", id, new InfluenceAudit(evidence, "Episode ended."),
						id, incident: fact.Occurrence), [(person, candidate)]);
					continue;
				}

				Apply(scale, fact.Actor, binding.Key, fact.Occurrence, id, evidence, fact);
			}
			catch (Exception ex)
			{
				// The native action has already happened. Never make its owner repeat a payment or wound.
				_world.SystemMessage($"Review {scale.Row.Name} {fact.Kind.DescribeEnum()} for #{Id(fact.Actor)}, " +
					$"event {fact.Occurrence}. Recording failed ({ex.GetType().Name}).", true);
			}
		}
	}

	internal InfluenceResult Apply(Scale scale, ICharacter target, string causeKey, string incident, long actorId,
		string reason, InfluenceFact? fact = null)
	{
		if (!scale.Active || !scale.Applies(target) || Id(target) <= 0 || target.IsGuest)
			return InfluenceResult.No("This scale or subject is unavailable.");
		if (!Key(incident) || string.IsNullOrWhiteSpace(reason)) return InfluenceResult.No("Supply a stable occurrence and reason.");
		if (!scale.Rules.Causes.TryGetValue(causeKey, out var cause)) return InfluenceResult.No("Unknown cause.");
		var subject = Id(target);
		var operation = $"act/{subject}/{causeKey}/{incident}";
		if (Replay(scale, operation, subject, incident) is { } previous) return previous;
		if (incident.StartsWith(LabourPrefix, StringComparison.OrdinalIgnoreCase) ||
			fact is null && _store.Receipt(scale.Row.Id, $"service/{incident}") is not null)
			return InfluenceResult.No("Service evidence cannot also be used for a separate award.");
		var person = Get(scale, subject, target);
		var now = Now;
		Settle(scale, person, now);
		var before = person.State.Read(scale.Rules);
		var prior = _store.Finding(scale.Row.Id, subject, incident);
		var candidate = person.State.Copy();
		if (fact?.Kind == InfluenceFactKind.VoluntaryIntoxication)
		{
			if (candidate.Intoxicated) return InfluenceResult.No("This episode has already been counted.");
			candidate.Intoxicated = true;
		}

		var check = candidate.Apply(scale.Rules, causeKey, incident, prior, scale.Row.Revision, now, actorId, reason);
		if (!check.Allowed)
		{
			if (fact is not null && prior is null)
			{
				// An event outside a rolling allowance cannot be replayed when the window opens.
				Commit(scale, Receipt(scale, operation, "withheld", actorId,
					new InfluenceAudit(reason, check.Reason, OtherId: fact.TargetId, Source: causeKey),
					subject, incident: incident), [(person, candidate)]);
			}
			return InfluenceResult.No(check.Reason);
		}

		var after = candidate.Read(scale.Rules);
		var finding = new InfluenceHistory(causeKey, cause.Family, cause.Rank, false, cause.Route switch
		{
			InfluenceRoute.Earned => after.Earned - before.Earned,
			InfluenceRoute.Exposure => after.Exposure - before.Exposure,
			_ => 0
		}, cause.Route);
		var audit = new InfluenceAudit(reason, $"Recorded {causeKey} for {incident}.", finding, before, after,
			fact?.TargetId, Source: fact?.Kind.ToString());
		Commit(scale, Receipt(scale, operation, "finding", actorId, audit, subject, incident: incident), [(person, candidate)]);
		if (!string.IsNullOrWhiteSpace(cause.Feedback)) target.OutputHandler?.Send(cause.Feedback);
		return InfluenceResult.Yes(audit.Result);
	}

	internal InfluenceResult Resolve(Scale scale, ICharacter target, string incident, string expected, string transition,
		string proof, long actorId, string reason, bool verifiedWork = false)
	{
		if (!scale.Active || !scale.Applies(target) || Id(target) <= 0 || target.IsGuest ||
			!Key(incident) || !Key(proof) || string.IsNullOrWhiteSpace(reason))
			return InfluenceResult.No("Supply a valid participant, obligation, completion and reason.");
		var subject = Id(target);
		var operation = $"service/{proof}";
		if (Replay(scale, operation, subject, incident) is { } previous) return previous;
		if (!verifiedWork && (proof.StartsWith(LabourPrefix, StringComparison.OrdinalIgnoreCase) ||
			_store.Finding(scale.Row.Id, subject, proof) is not null))
			return InfluenceResult.No("Use a separate, unused completion. Present verified project work through the service rite.");
		var person = Get(scale, subject);
		var now = Now;
		Settle(scale, person, now);
		var candidate = person.State.Copy();
		var check = candidate.Resolve(scale.Rules, incident, expected, transition, scale.Row.Revision, now, actorId, reason);
		if (!check.Allowed) return InfluenceResult.No(check.Reason);
		var receipt = Resolution(scale, person, candidate, operation, incident, transition, actorId, reason);
		Commit(scale, receipt, [(person, candidate)]);
		return InfluenceResult.Yes($"Recorded {transition} for {incident}.");
	}

	private InfluenceReceipt Resolution(Scale scale, Participant person, InfluenceState candidate,
		string operation, string incident, string transition, long actorId, string reason)
	{
		var prior = _store.Finding(scale.Row.Id, person.Id, incident) ??
			throw new InvalidOperationException("Missing incident evidence. Staff review is required.");
		var audit = new InfluenceAudit(reason, $"Recorded {transition} for {incident}.",
			prior with { Closed = true }, person.State.Read(scale.Rules), candidate.Read(scale.Rules), Source: transition);
		return Receipt(scale, operation, "resolution", actorId, audit, person.Id, incident: incident);
	}

	internal InfluenceResult Correct(Scale scale, ICharacter target, string incident, long actorId, string reason)
	{
		if (!scale.Active || !Key(incident) || string.IsNullOrWhiteSpace(reason))
			return InfluenceResult.No("Supply a valid incident and a reason for correction.");
		var subject = Id(target);
		var operation = $"correct/{subject}/{incident}";
		if (Replay(scale, operation, subject, incident) is { } previous) return previous;
		var prior = _store.Finding(scale.Row.Id, subject, incident);
		if (prior is null) return InfluenceResult.No("There is no such finding.");
		var person = Get(scale, subject);
		Settle(scale, person, Now);
		var candidate = person.State.Copy();
		switch (prior.Route)
		{
			case InfluenceRoute.Earned:
				candidate.ChangeEarned(scale.Rules, -prior.Credited);
				break;
			case InfluenceRoute.Consequence:
				candidate.Marks.Remove(incident);
				break;
			default:
				return InfluenceResult.No("Exposure may have changed since that event. Use an audited adjustment.");
		}

		var audit = new InfluenceAudit(reason, $"Corrected {incident}. Later events remain in effect.",
			prior with { Closed = true }, person.State.Read(scale.Rules), candidate.Read(scale.Rules));
		Commit(scale, Receipt(scale, operation, "correction", actorId, audit, subject, incident: incident), [(person, candidate)]);
		return InfluenceResult.Yes(audit.Result);
	}
}
