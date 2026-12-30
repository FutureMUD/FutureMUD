#nullable enable
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Magic.Powers;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	internal InfluenceResult StopInjury(Scale scale, long actorId)
	{
		// The emergency stop must take effect even when a referenced prototype has been deleted,
		// storage is unavailable or a pulse was due before staff entered the command.
		scale.Row.AllowHarm = false;
		if (scale.Rules.Devotion?.Contact?.Enabled == true)
		{
			scale.Rules = scale.Rules.WithContactInjury(false);
			scale.Row.Definition = InfluenceJson.Write(scale.Rules);
		}
		var row = new InfluenceScale
		{
			Id = scale.Row.Id, Name = scale.Row.Name, Definition = scale.Row.Definition, Enabled = scale.Row.Enabled,
			Revision = scale.Row.Revision + 1, AllowHarm = false
		};
		var receipt = Receipt(scale, $"definition/{row.Revision}", "stop", actorId,
			new InfluenceAudit("Emergency stop.", "Bodily harm stopped."));
		receipt.DefinitionRevision = row.Revision;
		_store.SaveDefinition(row, receipt);
		scale.Row = row;
		return InfluenceResult.Yes("Bodily harm is off. Stored values and clocks remain intact.");
	}

	private static string Arithmetic(ICharacter actor, InfluenceReading view)
	{
		string Point(decimal value) => value.ToString("+0.####;-0.####;0", actor).ColourValue();
		return $"Earned {Point(view.Earned)}, contributions {Point(view.Marks)}, standing {Point(view.Standing)}, " +
			$"exposure {Point(view.Exposure)}, present {Point(view.Present)}. {view.Band?.ColourName()}";
	}

	internal string ReportFor(ICharacter staff, Scale scale, ICharacter subject, string role)
	{
		if (!scale.Applies(subject) || Id(subject) <= 0) throw new ArgumentException("This subject does not participate.");
		var person = Get(scale, Id(subject), subject);
		var now = Now;
		var projected = Projection(scale, person, now);
		var output = new StringBuilder();
		output.AppendLine($"{scale.Row.Name.ColourName()} for #{person.Id.ToString(staff)}. Profile {(projected.Profile ?? "default").ColourName()}.");
		output.AppendLine(Arithmetic(staff, projected.Read(scale.Rules)));
		if (scale.Rules.Devotion is { } devotion && _world.MagicResources.Get(devotion.ResourceId) is { } resource)
		{
			var balance = ReserveBalance(person.Id, resource.Id);
			var cutoff = now.AddSeconds(-devotion.WindowSeconds).Ticks;
			var recent = projected.Service?.RecentUtcTicks.Count(x => x > cutoff) ?? 0;
			output.AppendLine($"{resource.Name.ColourName()} {balance.ToString("0.########", staff).ColourValue()} / {resource.ResourceCap(subject).ToString("N0", staff).ColourValue()}. " +
			                  $"Work units in the current window {recent.ToString("N0", staff).ColourValue()}.");
		}
		var pull = projected.Pull(scale.Rules, person.Sources, now);
		output.AppendLine($"Current movement {pull.Rate.ToString("+0.####;-0.####;0", staff).ColourValue()} points per hour. " +
			$"Reduction {pull.Reduction.ToString("P2", staff).ColourValue()}.");
		foreach (var (key, mark) in projected.Marks)
		{
			var remaining = mark.Until.HasValue ? TimeSpan.FromTicks(mark.Until.Value - projected.Age).Describe(staff) :
				mark.Deadline?.ToString("g", staff) + (mark.Deadline.HasValue ? " UTC" : "until resolved");
			output.AppendLine($"{key.ColourName()} {mark.Stage} {scale.Rules.Stages[mark.Stage].Amount.ToString("0.####", staff)} " +
				$"({remaining}). {mark.Reason}");
		}
		foreach (var (key, until) in projected.ProtectionUntil)
			output.AppendLine($"{key.ColourName()} for {TimeSpan.FromTicks(until - projected.Age).Describe(staff)}.");
		foreach (var (body, danger) in projected.Danger)
		{
			var rule = scale.Rules.Conflicts[danger.Rule];
			var source = person.Sources.FirstOrDefault(x => x.BodyId == body);
			var status = source is null ? "away" :
				source.At(now) is not { } site || !rule.Ground.Contains(site) || !rule.Subject.Contains(projected.Read(scale.Rules).Present)
					? $"safe for {TimeSpan.FromTicks(danger.Safe).Describe(staff)}" :
				projected.Suppressed(scale.Rules, source, rule) ? "protected" :
				scale.Row.AllowHarm ? "active" : "injury off";
			output.AppendLine($"Body #{body.ToString(staff)} {danger.Rule.ColourName()} ({status}). " +
				$"Time remaining on the reaction clock {TimeSpan.FromTicks(danger.Remaining).Describe(staff)}.");
		}
		if (!string.IsNullOrWhiteSpace(role))
		{
			var result = projected.Check(scale.Rules, role.ToLowerInvariant());
			output.AppendLine($"Eligible for {role.ColourName()} {result.Allowed.ToColouredString()}. {result.Reason}");
		}
		return output.ToString();
	}

	internal string Forecast(ICharacter staff, Scale scale, ICharacter subject, TimeSpan duration, decimal? ground)
	{
		if (ground is { } value && scale.Rules.Bound(value) != value) throw new ArgumentException("The ground is out of range.");
		var person = Get(scale, Id(subject), subject);
		var now = Now;
		var state = Projection(scale, person, now).Copy();
		var sources = person.Sources;
		if (ground.HasValue)
		{
			var current = sources.FirstOrDefault(x => x.BodyId == subject.Body?.Id);
			sources = [new InfluencePresence(subject.Body?.Id ?? 0, true, ground.Value, current?.Equipment)];
		}
		if (sources.Length == 0) return "Specify hypothetical ground for a person outside the world.";
		var initial = Arithmetic(staff, state.Read(scale.Rules));
		state.Advance(scale.Rules, sources, duration, now + duration);
		return $"Now {initial}\nAfter {duration.Describe(staff)} with unchanged equipment and no further deeds, " +
			$"{Arithmetic(staff, state.Read(scale.Rules))}\nThis projection does not inflict wounds.";
	}

	internal static string DescribeRite(InfluenceRite rite, ICharacter viewer, double? withdrawal = null)
	{
		string Volume(double value) => viewer.Gameworld.UnitManager?.DescribeMostSignificantExact(value,
			MudSharp.Framework.Units.UnitType.FluidVolume, viewer) ?? value.ToString("G", viewer);
		var terms = rite.Description;
		if (IsMinistry(rite))
			terms += $" Remain present for {TimeSpan.FromSeconds(rite.DurationSeconds).Describe(viewer)}.";
		if (rite.Kind == InfluenceRiteKind.Surety)
			terms += $" The officiant's earned standing changes by {rite.Cost.ToString("+0.####;-0.####;0", viewer)} " +
				$"to clear {rite.Amount.ToString("0.####", viewer)} points of exposure.";
		if (rite.LiquidId.HasValue)
		{
			terms += $" The rite requires {Volume(rite.Volume)} of the active liquid.";
			if (withdrawal.HasValue) terms += $" It will draw {Volume(withdrawal.Value)} from the vessel.";
		}
		return terms;
	}

	// A native power owns discovery and help for a bound rite. Neither of the
	// legacy lists may expose the rite or grant the office-only school command.
	private bool ListsRite(Scale scale, ICharacter actor, string key, InfluenceRite rite) =>
		KnowsRite(actor, rite) && (rite.SchoolId is null ||
			_world.MagicPowers?.OfType<MinistryPower>().Any(power => power.Binds(scale.Row.Id, key)) != true);

	internal IEnumerable<string> KnownRites(Scale scale, ICharacter actor) => scale.Rules.Rites
		.Where(x => ListsRite(scale, actor, x.Key, x.Value))
		.Select(x => $"{x.Key.ColourCommand()}  {DescribeRite(x.Value, actor)}")
		.Concat(ExerciseInstructions(scale, actor));

	internal IEnumerable<(string ScaleName, string Key, InfluenceRite Rite)> SchoolRites(ICharacter actor, long schoolId) =>
		from scale in _scales.Values
		where scale.Active && scale.Applies(actor)
		from entry in scale.Rules.Rites
		where entry.Value.SchoolId == schoolId && ListsRite(scale, actor, entry.Key, entry.Value)
		select (scale.Row.Name, entry.Key, entry.Value);

	internal string Personal(ICharacter actor)
	{
		var text = new StringBuilder();
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || !scale.Applies(actor)) continue;
			var now = Now;
			if (TryGet(scale, Id(actor), actor) is not { } person) continue;
			var state = Projection(scale, person, now);
			if (scale.Rules.Band(state.Read(scale.Rules).Present)?.Feeling is { } cue) text.AppendLine(cue);
			foreach (var (key, mark) in state.Marks)
			{
				if (scale.Rules.Stages[mark.Stage].Guidance is not { Length: > 0 } guidance) continue;
				text.AppendLine($"{key.ColourName()}  {guidance}");
			}
			foreach (var (key, end) in state.ProtectionUntil)
			{
				var name = scale.Rules.Devotion?.Spells.Where(x => x.Value.Protection == key)
					.Select(x => _world.MagicSpells.Get(x.Key)?.Name).FirstOrDefault() ?? key;
				text.AppendLine($"{name.ColourName()} will last another {TimeSpan.FromTicks(end - state.Age).Describe(actor)}.");
			}
			foreach (var credit in Credits(scale, person.Id, state))
			{
				var choices = credit.Incidents.Where(x => state.Marks.GetValueOrDefault(x)?.Stage == credit.Stage).ToArray();
				if (choices.Length == 0) continue;
				var syntax = $"rite {scale.Row.Name} service {credit.Project} for {choices[0]}";
				text.AppendLine($"Use your service for one of {choices.ListToString()}. For example, {syntax.ColourCommand()}.");
			}
		}

		return text.Length == 0 ? "You feel no distinct sign or outstanding obligation." : text.ToString();
	}
}
