#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.Work.Agriculture;
using MudSharp.Work.Projects.ConcreteTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	private void References(InfluenceDefinition rules, Scale? current = null)
	{
		void Item(long? id)
		{
			if (id.HasValue && _world.ItemProtos.Get(id.Value) is null)
				throw new ArgumentException($"Unknown current item prototype #{id}.");
		}
		void Knowledge(long? id)
		{
			if (id.HasValue && _world.Knowledges.Get(id.Value) is null)
				throw new ArgumentException($"Unknown knowledge #{id}.");
		}
		void Liquid(long? id)
		{
			if (id.HasValue && _world.Liquids.Get(id.Value) is null)
				throw new ArgumentException($"Unknown liquid #{id}.");
		}
		void Project(long id)
		{
			if (_world.Projects.Get(id) is not LocalProject)
				throw new ArgumentException($"Project #{id} must be a current local project.");
		}

		foreach (var zone in rules.Zones.Keys)
			if (_world.Zones.Get(zone) is null) throw new ArgumentException($"Unknown zone #{zone}.");
		foreach (var template in rules.NpcTemplates.Keys)
			if (_world.NpcTemplates.Get(template) is null) throw new ArgumentException($"Unknown NPC template #{template}.");
		foreach (var terrain in rules.Terrains.Keys)
			if (_world.Terrains.Get(terrain) is null) throw new ArgumentException($"Unknown terrain #{terrain}.");
		foreach (var band in rules.Bands.Values) Knowledge(band.ObserverKnowledgeId);
		foreach (var protection in rules.Protections.Values) Item(protection.WornPrototypeId);
		foreach (var rite in rules.Rites.Values)
		{
			Item(rite.InstrumentId);
			Knowledge(rite.KnowledgeId);
			Liquid(rite.LiquidId);
			CheckPermission(rite.AccessProgId);
			if (rite.SchoolId is { } school && _world.MagicSchools.Get(school) is null)
				throw new ArgumentException($"Unknown magic school #{school}.");
		}
		if (rules.Devotion is { } devotion) CheckDevotion(devotion, current);

		foreach (var rule in rules.Work.Values)
		{
			switch (rule.Kind)
			{
				case InfluenceWorkKind.Craft:
					var craft = _world.Crafts.Get(rule.DefinitionId);
					if (craft is null || rule.Maintained && !craft.Interruptable)
						throw new ArgumentException($"Check craft #{rule.DefinitionId}. A maintained craft must be interruptible.");
					break;
				case InfluenceWorkKind.LocalProject:
					Project(rule.DefinitionId);
					break;
				case InfluenceWorkKind.Agriculture:
					if (rule.DefinitionId > int.MaxValue || !Enum.IsDefined((AgricultureOperationType)rule.DefinitionId))
						throw new ArgumentException("Unknown agriculture operation type.");
					break;
			}
		}

		var occupied = ProjectOutcomes(rules).ToHashSet();
		if (occupied.Count > 0 && _scales.Values.Any(x => x != current && ProjectOutcomes(x.Rules).Any(occupied.Contains)))
			throw new ArgumentException("A project can serve only one influence scale and one purpose.");

		foreach (var service in rules.Service.Values)
		{
			Project(service.ProjectId);
		}

		foreach (var step in rules.Settlements.Values)
		{
			Project(step.ProjectId);
			Item(step.FocusId);
			if (!_world.ItemProtos.Get(step.FocusId).IsItemType<IOfferingReceiverPrototype>())
				throw new ArgumentException($"The offering focus #{step.FocusId} needs an offering receiver.");
			Knowledge(step.KnowledgeId);
			Liquid(step.LiquidId);
			if (_scales.Values.Any(x => x != current && x.Rules.Settlements.Values.Any(s => s.FocusId == step.FocusId)))
				throw new ArgumentException("A project and its offering focus can serve only one influence scale.");
		}
	}

	private static IEnumerable<long> ProjectOutcomes(InfluenceDefinition rules) =>
		rules.Service.Values.Select(x => x.ProjectId)
			.Concat(rules.Settlements.Values.Select(x => x.ProjectId))
			.Concat(rules.Devotion?.Shifts.Keys.AsEnumerable() ?? [])
			.Concat(rules.Devotion?.Lessons.Keys.AsEnumerable() ?? []);

	private void CheckActiveProjects(InfluenceDefinition before, InfluenceDefinition after)
	{
		if (ReferenceEquals(before, after)) return;
		// Existing labour cannot retroactively qualify for a different service, and a
		// saved completion plan must still recognise its final step after a restart.
		var changed = before.Service.Except(after.Service).Concat(after.Service.Except(before.Service))
			.Select(x => x.Value.ProjectId)
			.Concat(before.Settlements.Except(after.Settlements).Concat(after.Settlements.Except(before.Settlements))
				.Select(x => x.Value.ProjectId))
			.ToHashSet();
		if (!ReferenceEquals(before.Devotion, after.Devotion))
		{
			foreach (var id in ProjectOutcomes(before).Union(ProjectOutcomes(after)))
			{
				if (InfluenceJson.Write(before.Devotion?.Lessons.GetValueOrDefault(id)) !=
				    InfluenceJson.Write(after.Devotion?.Lessons.GetValueOrDefault(id)) ||
				    InfluenceJson.Write(before.Devotion?.Shifts.GetValueOrDefault(id)) !=
				    InfluenceJson.Write(after.Devotion?.Shifts.GetValueOrDefault(id)))
					changed.Add(id);
			}
		}
		if (changed.Count != 0 && _world.ActiveProjects.FirstOrDefault(x => changed.Contains(x.ProjectDefinition.Id)) is { } active)
			throw new ArgumentException($"Complete or cancel active project #{active.Id} before changing its outcome.");
	}

	internal Scale Create(string name, InfluenceDefinition rules, long actorId)
	{
		if (!InfluenceDefinition.IsKey(name) || name is "list" or "templates" or "new" || Find(name) is not null)
			throw new ArgumentException("Choose an unused, lower-case identifier of up to 48 characters. List, templates and new are reserved.");
		rules.Validate();
		var scale = new Scale(new InfluenceScale
		{
			Name = name, Revision = 1, Definition = InfluenceJson.Write(rules)
		}, rules);
		References(rules, scale);
		CheckActiveProjects(new InfluenceDefinition(), rules);
		var receipt = Receipt(scale, "definition/1", "definition", actorId,
			new InfluenceAudit("Created a paused scale.", "Created.", Source: scale.Row.Definition));
		_store.SaveDefinition(scale.Row, receipt);
		_scales.Add(scale.Row.Id, scale);
		return scale;
	}

	private int ValidateRevision(Scale scale, InfluenceDefinition rules)
	{
		if (scale.NeedsRepair) throw new ArgumentException("Recover the stored data and reload this scale first.");
		rules.Validate();
		References(rules, scale);
		CheckActiveProjects(scale.Rules, rules);
		var marks = 0;
		void CheckParticipant(InfluenceState state)
		{
			ValidateState(rules, state);
			if (state.Service is { } record && scale.Rules.Devotion is { } previous &&
			    (previous.ResourceId != rules.Devotion?.ResourceId ||
			     record.Lessons.Concat(record.AwaitingPractice).Any(id =>
				     InfluenceJson.Write(previous.Lessons[id]) != InfluenceJson.Write(rules.Devotion.Lessons[id]))))
				throw new ArgumentException("A saved reserve or lesson would change ownership. Migrate those records first.");
			foreach (var mark in state.Marks.Values)
			{
				var old = scale.Rules.Stages[mark.Stage];
				if (InfluenceJson.Write(old) != InfluenceJson.Write(rules.Stages[mark.Stage]) ||
					old.Group is { } group && scale.Rules.Groups[group] != rules.Groups[group] ||
					scale.Rules.Causes[mark.Cause] with { RecordOnly = false } != rules.Causes[mark.Cause] with { RecordOnly = false })
					throw new ArgumentException($"Stage {mark.Stage} is still in use. Resolve or migrate the affected incidents first.");
				marks++;
			}
		}

		foreach (var person in scale.People.Values) CheckParticipant(person.State);
		foreach (var (id, site) in scale.Sites)
		{
			ValidateSite(rules, site.Data);
			if (site.Data.Claim is { } claim && rules.Settlements[claim.Step] != scale.Rules.Settlements[claim.Step])
				throw new ArgumentException($"Room #{id} has pending work. Complete or cancel it first.");
		}

		_store.Read(db =>
		{
			foreach (var row in db.CharacterInfluences.AsNoTracking().Where(x => x.ScaleId == scale.Row.Id))
			{
				if (!scale.People.ContainsKey(row.CharacterId)) CheckParticipant(InfluenceJson.Read<InfluenceState>(row.State));
			}
			return true;
		});
		return marks;
	}

	internal string Preview(Scale scale, InfluenceDefinition rules, ICharacter actor)
	{
		var count = ValidateRevision(scale, rules);
		var proposed = new Scale(new InfluenceScale { Enabled = true }, rules);
		foreach (var (id, site) in scale.Sites) proposed.Sites.Add(id, site);
		var mapped = 0;
		var locked = 0;
		var changed = 0;
		var now = Now;
		foreach (var room in _world.Rooms)
		{
			var after = Ground(proposed, room, now);
			if (after.HasValue) mapped++;
			if (after?.Locked == true) locked++;
			if (Ground(scale, room, now) != after) changed++;
		}

		return $"After activation, {mapped.ToString("N0", actor).ColourValue()} rooms would be bound, " +
			$"{locked.ToString("N0", actor).ColourValue()} locked and {changed.ToString("N0", actor).ColourValue()} changed. " +
			$"{count.ToString("N0", actor).ColourValue()} active consequences would be retained.";
	}

	internal InfluenceResult Revise(Scale scale, long revision, InfluenceDefinition rules, bool enabled, bool harm,
		long actorId, string reason)
	{
		if (revision != scale.Row.Revision || string.IsNullOrWhiteSpace(reason))
			return InfluenceResult.No("The definition has changed or the reason is missing.");
		if (scale.NeedsRepair) return InfluenceResult.No("Recover the stored data and reload this scale first.");
		if (enabled || !ReferenceEquals(scale.Rules, rules)) ValidateRevision(scale, rules);
		if (!enabled) rules = rules.WithContactInjury(false);
		Checkpoint();
		var row = new InfluenceScale
		{
			Id = scale.Row.Id, Revision = revision + 1, Name = scale.Row.Name, Enabled = enabled,
			AllowHarm = enabled && harm, Definition = InfluenceJson.Write(rules)
		};
		var receipt = Receipt(scale, $"definition/{row.Revision}", "definition", actorId,
			new InfluenceAudit(reason, $"Enabled {row.Enabled}, injury {row.AllowHarm}.", Source: row.Definition));
		receipt.DefinitionRevision = row.Revision;
		_store.SaveDefinition(row, receipt);
		scale.Row = row;
		scale.Rules = rules;
		scale.Problem = null;
		Rebuild();
		return InfluenceResult.Yes("The revised definition has been saved.");
	}

	internal (InfluenceState State, long Changes) Snapshot(Scale scale, ICharacter actor)
	{
		var person = Get(scale, Id(actor), actor);
		return (Projection(scale, person, Now).Copy(), person.Changes);
	}

	internal InfluenceResult Adjust(Scale scale, ICharacter target, string? profile, decimal earned, decimal displacement,
		long expected, long actorId, string reason)
	{
		if (!scale.Active || !scale.Applies(target) || Id(target) <= 0 || target.IsGuest ||
			string.IsNullOrWhiteSpace(reason) || profile is not null && !scale.Rules.Profiles.ContainsKey(profile))
			return InfluenceResult.No("Check the participant, profile and reason.");
		var person = Get(scale, Id(target));
		Settle(scale, person, Now);
		if (person.Changes != expected) return InfluenceResult.No("The participant changed. Preview the adjustment again.");
		if (scale.Rules.Bound(earned, profile) != earned || scale.Rules.BoundExposure(displacement) != displacement)
			return InfluenceResult.No("This would truncate earned value or exposure. Specify values inside the new limits.");
		var state = person.State.Copy();
		state.Profile = profile;
		state.Earned = earned;
		state.ExposureUnits = displacement * TimeSpan.TicksPerHour;
		var audit = new InfluenceAudit(reason, "The adjustment has been recorded.", Before: person.State.Read(scale.Rules),
			After: state.Read(scale.Rules), Source: $"{person.State.Profile ?? "default"} to {profile ?? "default"}");
		Commit(scale, Receipt(scale, $"adjust/{Guid.NewGuid():N}", "adjust", actorId, audit, person.Id), [(person, state)]);
		return InfluenceResult.Yes(audit.Result);
	}
}
