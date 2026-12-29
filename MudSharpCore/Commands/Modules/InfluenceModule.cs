#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.RPG.Influences;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using Scale = MudSharp.RPG.Influences.InfluenceService.Scale;

namespace MudSharp.Commands.Modules;

internal partial class InfluenceModule : Module<ICharacter>
{
	private InfluenceModule() : base("Influence")
	{
		IsNecessary = true;
	}

	public static InfluenceModule Instance { get; } = new();

	private const string InfluenceHelp = @"Manage independent influence scales. New scales are paused, with bodily harm off.
	#3influence list|templates#0
	#3influence new <name> <template>#0 or #3influence new <name> <minimum> <neutral> <maximum>#0
	#3influence <scale> show [<section> [<key>]]#0
	#3influence <scale> set scale <field> <value> ...#0
	#3influence <scale> set <section> <key> <field> <value> ...#0
	#3influence <scale> remove <section> <key>#0
	#3influence <scale> enable|pause#0
	#3influence <scale> site [<room id>]#0
	#3influence <scale> bind here|<room id>|area <area> <value>|inherit|off [lock] <reason>#0

The following operations require senior administrator authority
	#3influence <scale> inspect <person> [<role>]#0
	#3influence <scale> forecast <person> <minutes> [<ground>]#0
	#3influence <scale> history [<person>]#0
	#3influence <scale> harm on|contact|off#0 - enable site injury, enable configured liquid injury, or stop both
	#3influence <scale> unlock <room id> <reason>#0
	#3influence <scale> adjust <person> <earned> <exposure> <profile|default> <reason>#0
	#3influence <scale> apply <person> <cause> <incident> <reason>#0
	#3influence <scale> resolve <person> <incident> <expected stage> <action> <completion> <reason>#0
	#3influence <scale> correct <person> <incident> <reason>#0

Use #3me#0, a local target or a character ID. Keys use lower-case letters, digits, underscores or hyphens.
Use #3show#0 to see sections. Quote multi-word values. Use #3none#0 to clear an optional field, #3any#0 for an unrestricted interval and #3Range.Min#0 for a nested field. Durations are seconds and rates are per real hour.
For example, #3influence guild set causes service route Earned amount 4 limit 70#0.
Changes to a definition require confirmation. Verify the preview, then #3accept influence#0.";

	[PlayerCommand("Influence", "influence")]
	[CommandPermission(PermissionLevel.Admin)]
	[HelpInfo("influence", InfluenceHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void Influence(ICharacter actor, string input)
	{
		if (actor.Gameworld is not Futuremud { InfluenceRuntime: { } service }) return;
		InfluenceAction(actor, () => InfluenceAdmin(service, actor, new StringStack(input.RemoveFirstWord())));
	}

	private static void InfluenceAction(ICharacter actor, Action action)
	{
		try { action(); }
		catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException or JsonException)
		{
			actor.OutputHandler.Send(ex.Message.ColourError());
		}
		catch (Exception ex) when (ex is DbUpdateException or System.Data.Common.DbException or InvalidOperationException)
		{
			actor.OutputHandler.Send("The operation could not be confirmed. Ask staff to check its receipt before retrying.".ColourError());
			actor.Gameworld.SystemMessage($"Influence operation for #{InfluenceService.Id(actor)} requires review ({ex.GetType().Name}).", true);
		}
	}

	private static void SendInfluenceResult(ICharacter actor, InfluenceResult result)
	{
		var text = result.Replay ? $"Already recorded. {result.Message}" : result.Message;
		actor.OutputHandler.Send(result.Success ? text : text.ColourError());
	}

	private static void ConfirmInfluence(ICharacter actor, Scale scale, string preview, Func<InfluenceResult> apply,
		PermissionLevel authority = PermissionLevel.Admin)
	{
		var revision = scale.Row.Revision;
		actor.OutputHandler.Send($"{preview}\nType {"accept influence".ColourCommand()} within one minute to confirm.");
		actor.AddEffect(new Accept(actor, new GenericProposal
		{
			Keywords = ["influence"], DescriptionString = $"changing {scale.Row.Name}",
			AcceptAction = _ => InfluenceAction(actor, () =>
			{
				if (!actor.IsAdministrator(authority) || scale.Row.Revision != revision || scale.NeedsRepair)
				{
					actor.OutputHandler.Send("The definition or your authority changed. Request a new preview.".ColourError());
					return;
				}
				SendInfluenceResult(actor, apply());
			}),
			RejectAction = _ => actor.OutputHandler.Send("The change was cancelled."),
			ExpireAction = () => actor.OutputHandler.Send("The preview expired.")
		}), TimeSpan.FromMinutes(1));
	}

	private static void InfluenceAdmin(InfluenceService service, ICharacter actor, StringStack input)
	{
		var name = input.PopSpeech().ToLowerInvariant();
		var who = InfluenceService.Id(actor);
		var senior = actor.IsAdministrator(PermissionLevel.SeniorAdmin);
		switch (name)
		{
			case "templates":
				actor.OutputHandler.Send($"Available templates include {InfluenceTemplates.Names.Select(x => x.ColourName()).ListToString()}.");
				return;
			case "list":
				var names = service.Scales.Select(x => $"{x.Row.Name.ColourName()} ({(x.Problem is not null ? "suspended".ColourError() : x.Active ? "active" : "paused")})");
				actor.OutputHandler.Send(service.Configured
					? $"Scales include {names.ListToString()}. Scheduled {service.Scheduled.ToString("N0", actor).ColourValue()}, " +
					  $"unsaved {service.Unsaved.ToString("N0", actor).ColourValue()}, occupied rooms {service.Occupied.ToString("N0", actor).ColourValue()}."
					: "No influence scales have been created.");
				return;
			case "new":
				var key = input.PopSpeech().ToLowerInvariant();
				var template = input.PopSpeech().ToLowerInvariant();
				InfluenceDefinition rules;
				if (decimal.TryParse(template, NumberStyles.Float, actor, out var minimum))
				{
					rules = new InfluenceDefinition { Minimum = minimum, Neutral = Number(actor, input), Maximum = Number(actor, input) };
				}
				else rules = InfluenceTemplates.Load(template);
				if (!input.IsFinished) throw new ArgumentException("Unexpected text after the new scale.");
				service.Create(key, rules, who);
				actor.OutputHandler.Send($"Created {key.ColourName()} paused, with bodily harm off.");
				return;
		}

		var scale = service.Find(name) ?? throw new ArgumentException("There is no scale with that name.");
		var verb = input.PopSpeech().ToLowerInvariant();
		var revision = scale.Row.Revision;
		if (verb is "adjust" or "apply" or "resolve" or "correct" or "harm" or "unlock" or "history" or "inspect" or "forecast" && !senior)
			throw new ArgumentException("That action requires senior administrator authority.");
		switch (verb)
		{
			case "":
			case "show":
				ShowInfluence(actor, scale, input);
				return;
			case "set":
			case "remove":
				var section = input.PopSpeech();
				var entry = section.EqualTo("scale") ? "" : input.PopSpeech().ToLowerInvariant();
				var fields = new List<(string Field, string Value)>();
				while (!input.IsFinished)
				{
					var field = input.PopSpeech();
					if (input.IsFinished || verb == "remove") throw new ArgumentException("Expected a field and its value.");
					fields.Add((field, input.PopSpeech()));
				}
				var changed = InfluenceEditor.Edit(scale.Rules, section, entry, fields, actor, verb == "remove");
				var edit = $"{verb} {section} {entry} {string.Join(" ", fields.Select(x => $"{x.Field}={x.Value}"))}".Trim();
				var preview = service.Preview(scale, changed, actor);
				var injury = scale.Row.AllowHarm || scale.Rules.Devotion?.Contact?.Enabled == true;
				if (injury && !senior) throw new ArgumentException("A senior administrator must change a scale with injury enabled.");
				ConfirmInfluence(actor, scale, $"{edit.ColourCommand()}\n{preview}",
					() => service.Revise(scale, revision, changed, scale.Row.Enabled, scale.Row.AllowHarm, who, edit),
					injury ? PermissionLevel.SeniorAdmin : PermissionLevel.Admin);
				return;
			case "enable":
			case "pause":
				var enable = verb == "enable";
				ConfirmInfluence(actor, scale, enable ? service.Preview(scale, scale.Rules, actor) :
					"Pause all movement and reactions. Dependent work may be held. Injury will be switched off.",
					() => service.Revise(scale, revision, scale.Rules, enable, false, who, verb));
				return;
			case "harm":
				switch (input.PopSpeech().ToLowerInvariant())
				{
					case "off":
						SendInfluenceResult(actor, service.StopInjury(scale, who));
						return;
					case "contact" when scale.Active && scale.Rules.Devotion?.Contact is { } contact:
						ConfirmInfluence(actor, scale,
							$"Allow contact with liquid #{contact.LiquidId.ToString(actor)} to wound susceptible characters?",
							() => service.Revise(scale, revision, scale.Rules.WithContactInjury(true), true,
								scale.Row.AllowHarm, who, "Enable liquid injury."), PermissionLevel.SeniorAdmin);
						return;
					case "on" when scale.Active:
						ConfirmInfluence(actor, scale, "Allow live conflict rules to inflict actual wounds on players and NPCs?",
							() => service.Revise(scale, revision, scale.Rules, true, true, who, "Enable injury."), PermissionLevel.SeniorAdmin);
						return;
					default: throw new ArgumentException("Enable the scale first. Use harm on, harm contact for a configured liquid, or harm off.");
				}
			case "bind":
			case "unlock":
				InfluenceBinding(service, actor, scale, input, verb == "unlock");
				return;
			case "site":
				var room = InfluenceRoom(actor, input.IsFinished ? "here" : input.PopSpeech());
				var ground = service.Ground(room, name);
				var stored = scale.Sites.GetValueOrDefault(room.Id);
				actor.OutputHandler.Send($"Room #{room.Id.ToString("N0", actor)}. Binding {(stored?.Data.Binding ?? SiteBinding.Inherit).DescribeEnum().ColourName()}. " +
					(ground is null ? "Unbound or paused." : $"Durable {Point(actor, ground.Value.Durable)} from {ground.Value.Origin}, effective {Point(actor, ground.Value.Effective)}. Locked {ground.Value.Locked.ToColouredString()}.") +
					(stored?.Data.Claim is { } claim ? $" Project #{claim.Project.ToString("N0", actor)} for {claim.Step.ColourName()}. Ready {claim.Ready.ToColouredString()}." : ""));
				return;
			case "history":
				var id = input.IsFinished ? (long?)null : InfluenceService.Id(InfluenceTargetActor(actor, input));
				var history = new StringBuilder();
				foreach (var record in service.History(scale, id))
				{
					var audit = InfluenceJson.Read<InfluenceAudit>(record.Details);
					history.Append($"#{record.Id.ToString("N0", actor)} {record.RecordedUtc.ToString("g", actor)} UTC {record.Kind.ColourName()}");
					if (record.ActorId is { } by) history.Append($" by #{by.ToString("N0", actor)}");
					if (record.CharacterId is { } target) history.Append($" subject #{target.ToString("N0", actor)}");
					if (record.RoomId is { } location) history.Append($" site #{location.ToString("N0", actor)}");
					if (audit.OtherId is { } other) history.Append($" other #{other.ToString("N0", actor)}");
					if (audit.Before is { } start && audit.After is { } end)
						history.Append($" present {Point(actor, start.Present)} to {Point(actor, end.Present)}");
					if (audit.OtherBefore is { } donor && audit.OtherAfter is { } paid)
						history.Append($" other earned {Point(actor, donor.Earned)} to {Point(actor, paid.Earned)}");
					history.Append($" {record.Incident ?? record.Operation}");
					if (audit.Source is { Length: > 0 and <= 140 }) history.Append($" {audit.Source}");
					if (audit.Reason != audit.Result) history.Append($" {audit.Reason}");
					history.AppendLine($" {audit.Result}");
				}
				actor.OutputHandler.Send(history.Length == 0 ? "No receipts." : history.ToString());
				return;
			case "inspect":
			case "forecast":
				var inspect = InfluenceTargetActor(actor, input);
				if (!scale.Active) throw new ArgumentException("The scale is paused.");
				if (verb == "inspect") actor.OutputHandler.Send(service.ReportFor(actor, scale, inspect, input.PopSpeech()));
				else
				{
					var duration = Number(actor, input);
					if (duration is <= 0 or > 525600) throw new ArgumentException("Choose up to a year of minutes.");
					actor.OutputHandler.Send(service.Forecast(actor, scale, inspect, TimeSpan.FromMinutes((double)duration),
						input.IsFinished ? null : Number(actor, input)));
				}
				return;
			case "adjust":
			case "apply":
			case "correct":
			case "resolve":
				InfluenceFinding(service, actor, scale, input, verb);
				return;
			default:
				actor.OutputHandler.Send(InfluenceHelp.SubstituteANSIColour());
				return;
		}
	}

	private static void InfluenceFinding(InfluenceService service, ICharacter actor, Scale scale, StringStack input, string verb)
	{
		var subject = InfluenceTargetActor(actor, input);
		var who = InfluenceService.Id(actor);
		switch (verb)
		{
			case "adjust":
				var earned = Number(actor, input);
				var displacement = Number(actor, input);
				var profile = input.PopSpeech().ToLowerInvariant();
				var reason = input.SafeRemainingArgument;
				var snapshot = service.Snapshot(scale, subject);
				ConfirmInfluence(actor, scale, $"Set {subject.HowSeen(actor)} to {profile.ColourName()}, " +
					$"earned {Point(actor, snapshot.State.Earned)} to {Point(actor, earned)}, exposure {Point(actor, snapshot.State.Exposure)} to {Point(actor, displacement)}. " +
					$"Existing consequences remain. {reason}",
					() => service.Adjust(scale, subject, profile == "default" ? null : profile, earned, displacement,
						snapshot.Changes, who, reason), PermissionLevel.SeniorAdmin);
				return;
			case "apply":
				var cause = input.PopSpeech().ToLowerInvariant();
				var incident = input.PopSpeech().ToLowerInvariant();
				SendInfluenceResult(actor, service.Apply(scale, subject, cause, incident, who, input.SafeRemainingArgument));
				return;
			case "correct":
				var eventId = input.PopSpeech().ToLowerInvariant();
				var note = input.SafeRemainingArgument;
				ConfirmInfluence(actor, scale, $"Correct {eventId.ColourName()} for {subject.HowSeen(actor)}? Existing wounds, inventory and other events remain.",
					() => service.Correct(scale, subject, eventId, who, note), PermissionLevel.SeniorAdmin);
				return;
			case "resolve":
				var obligation = input.PopSpeech().ToLowerInvariant();
				var expected = input.PopSpeech().ToLowerInvariant();
				var action = input.PopSpeech().ToLowerInvariant();
				var proof = input.PopSpeech().ToLowerInvariant();
				SendInfluenceResult(actor, service.Resolve(scale, subject, obligation, expected, action, proof, who, input.SafeRemainingArgument));
				return;
		}
	}

	private static decimal Number(ICharacter actor, StringStack input) => decimal.Parse(input.PopSpeech(), NumberStyles.Float, actor);
	private static string Point(ICharacter actor, decimal value) => value.ToString("0.####", actor).ColourValue();

	private static ICharacter InfluenceTargetActor(ICharacter actor, StringStack args)
	{
		var token = args.PopSpeech();
		if (token.EqualTo("me") || token.EqualTo("self")) return actor;
		var target = long.TryParse(token.TrimStart('#'), out var id) ? actor.Gameworld.TryGetCharacter(id, true) : actor.TargetActor(token);
		return target ?? throw new ArgumentException("Choose a local person or a character ID.");
	}

	private static IRoom InfluenceRoom(ICharacter actor, string token) => token.EqualTo("here") ? actor.Location :
		long.TryParse(token.TrimStart('#'), out var id) && actor.Gameworld.Rooms.Get(id) is { } room ? room :
			throw new ArgumentException("Choose here or a valid room ID.");

	private static void InfluenceBinding(InfluenceService service, ICharacter actor, Scale scale, StringStack input, bool unlock)
	{
		var selector = input.PopSpeech();
		var rooms = selector.EqualTo("area")
			? actor.Gameworld.Areas.GetByIdOrName(input.PopSpeech(), false)?.Rooms.DistinctBy(x => x.Id).ToArray()
			: [InfluenceRoom(actor, selector)];
		if (rooms is not { Length: > 0 }) throw new ArgumentException("No rooms matched that selection.");
		var senior = unlock || scale.Row.AllowHarm;
		if (senior && !actor.IsAdministrator(PermissionLevel.SeniorAdmin))
			throw new ArgumentException("A senior administrator must change a site while injury is enabled.");
		var value = unlock ? "unlock" : input.PopSpeech().ToLowerInvariant();
		var locked = input.PeekSpeech().EqualTo("lock");
		if (locked) input.PopSpeech();
		var reason = input.SafeRemainingArgument;
		if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Supply a reason for this change.");
		var data = value switch
		{
			"off" when !locked => new InfluenceSite(SiteBinding.Disabled),
			"inherit" when !locked => new InfluenceSite(),
			"unlock" when unlock && rooms.Length == 1 && service.Ground(rooms[0], scale.Row.Name) is { Locked: true } previous =>
				new InfluenceSite(SiteBinding.Override, previous.Durable),
			_ when !unlock => new InfluenceSite(SiteBinding.Override, decimal.Parse(value, NumberStyles.Float, actor), locked),
			_ => throw new ArgumentException("Unlock one active, locked room at a time.")
		};
		var selection = rooms.Select(x => (Room: x, Revision: scale.Sites.GetValueOrDefault(x.Id)?.Revision ?? 0)).ToArray();
		var collisions = rooms.Count(x => scale.Sites.ContainsKey(x.Id));
		var locks = rooms.Count(x => service.Ground(x, scale.Row.Name)?.Locked == true);
		var preview = $"Apply {value.ColourValue()} to {rooms.Length.ToString("N0", actor).ColourValue()} sites. " +
			$"Existing records {collisions.ToString("N0", actor)}, locked {locks.ToString("N0", actor)}, new lock {locked.ToColouredString()}. " +
			$"Rooms {rooms.Select(x => $"#{x.Id.ToString(actor)}").ListToCommaSeparatedValues()}. {reason}";
		ConfirmInfluence(actor, scale, preview, () => service.Bind(scale, selection, data, InfluenceService.Id(actor), reason, unlock),
			senior ? PermissionLevel.SeniorAdmin : PermissionLevel.Admin);
	}

	private static void ShowInfluence(ICharacter actor, Scale scale, StringStack input)
	{
		if (!input.IsFinished)
		{
			var section = input.PopSpeech();
			var key = input.PopSpeech().ToLowerInvariant();
			actor.OutputHandler.Send(string.Join("\n", InfluenceEditor.Describe(scale.Rules, section, key)));
			return;
		}

		var rules = scale.Rules;
		var body = new StringBuilder();
		body.AppendLine($"{scale.Row.Name.ColourName()} revision {scale.Row.Revision.ToString("N0", actor)}. Active {scale.Active.ToColouredString()}, " +
			$"site injury {scale.Row.AllowHarm.ToColouredString()}.");
		if (rules.Devotion?.Contact is { } contact)
			body.AppendLine($"Contact injury from liquid #{contact.LiquidId.ToString(actor)} {(scale.Active && contact.Enabled).ToColouredString()}.");
		if (scale.Problem is not null) body.AppendLine(scale.Problem.ColourError());
		body.AppendLine($"Minimum {Point(actor, rules.Minimum)}, neutral {Point(actor, rules.Neutral)}, maximum {Point(actor, rules.Maximum)}, " +
			$"initial {Point(actor, rules.Initial ?? rules.Neutral)}. Players {rules.Players.ToColouredString()}, NPCs {rules.Npcs.ToColouredString()}, presence {rules.Presence.DescribeEnum().ColourName()}.");
		body.AppendLine($"Sections include {InfluenceEditor.Sections.Select(x => x.ColourName()).ListToString()}.");
		body.AppendLine($"Known participants {scale.Known.Count.ToString("N0", actor)}. Room records {scale.Sites.Count.ToString("N0", actor)}.");
		body.AppendLine($"Causes {rules.Causes.Keys.Select(x => x.ColourName()).DefaultIfEmpty("none").ListToString()}.");
		body.AppendLine($"Roles {rules.Roles.Keys.Select(x => x.ColourName()).DefaultIfEmpty("none").ListToString()}.");
		actor.OutputHandler.Send(body.ToString());
	}
}
