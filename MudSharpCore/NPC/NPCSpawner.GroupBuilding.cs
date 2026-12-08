#nullable enable
using MudSharp.Commands.Helpers;
using MudSharp.NPC.AI.Groups;

namespace MudSharp.NPC;

public partial class NPCSpawner
{
	private const string GroupHelp = @"
Group strategy uses one live group's roster:
	#3group <id|name|none>#0 - binds or releases a live group
	#3member <npc template> <minimum> <target>#0 - adds or updates a refill range
	#3member <npc template> remove#0 - removes that range
	#3member <npc template> when <prog|none>#0 - sets eligibility for this range
	#3when <prog|none>#0 - sets eligibility for the whole group
	#3batch <number>#0 - maximum arrivals per five-minute population check
	#3interval <minutes>#0 - minimum real minutes between successful batches
	#3visible <on|off>#0 - allow arrivals in rooms with PCs (default off)
	#3survivor <on|off>#0 - require a living group member (default off)";

	private bool? TryGroupCommand(ICharacter actor, string verb, StringStack args)
	{
		switch (verb)
		{
			case "group":
				if (args.IsFinished) return GroupError(actor, "Specify a live group by name or ID, or none.");
				var name = args.SafeRemainingArgument;
				var group = long.TryParse(name, out var id) ? Gameworld.GroupAIs.Get(id)
					: Gameworld.GroupAIs.FirstOrDefault(x => x.Name.EqualTo(name));
				if (name.EqualTo("none")) group = null;
				else if (group is null) return GroupError(actor, "Specify the exact name or ID of an existing live group.");
				if (group is not null && OtherOwner(group.Id) is { } owner)
					return GroupError(actor, $"That group already has spawner {owner.Name}.");
				if (_group.GroupId != group?.Id) _group.ResetProgress();
				_group.GroupId = group?.Id;
				break;
			case "member":
				return SetGroupMember(actor, args);
			case "when":
				return SetGroupCondition(actor, args, null);
			case "batch":
				if (!int.TryParse(args.SafeRemainingArgument, out var batch) || batch < 1)
					return GroupError(actor, "Specify a positive whole number of arrivals per check.");
				_group.Batch = batch;
				break;
			case "interval":
				if (!int.TryParse(args.SafeRemainingArgument, out var minutes) || minutes < 0)
					return GroupError(actor, "Specify zero or more whole real minutes.");
				_group.Interval = TimeSpan.FromMinutes(minutes);
				break;
			case "visible":
			case "survivor":
				var setting = args.SafeRemainingArgument;
				if (!setting.EqualToAny("on", "off")) return GroupError(actor, "Specify on or off.");
				if (verb == "visible") _group.Visible = setting.EqualTo("on");
				else _group.Survivor = setting.EqualTo("on");
				break;
			case "zone": case "minimum": case "min": case "target": case "tar": case "template": case "npc": case "which":
			case "countas": case "countsas": case "countasprog": case "countsasprog": case "countprog": case "count": case "counts":
				return GroupError(actor, "Group spawners count roster members. Use member to set a template's range and cell to choose its arrival rooms.");
			default: return null;
		}
		Changed = true;
		actor.OutputHandler.Send(GroupReport(actor, false));
		return true;
	}

	private static bool GroupError(ICharacter actor, string message)
	{
		actor.OutputHandler.Send(message);
		return false;
	}

	private bool SetGroupCondition(ICharacter actor, StringStack args, GroupSpawnerRow? row)
	{
		long? id = null;
		if (!args.SafeRemainingArgument.EqualTo("none"))
		{
			var prog = new ProgLookupFromBuilderInput(Gameworld, actor, args.SafeRemainingArgument,
				ProgVariableTypes.Boolean, new[] { ProgVariableTypes.Number, ProgVariableTypes.Character | ProgVariableTypes.Collection }).LookupProg();
			if (prog is null) return false;
			id = prog.Id;
		}
		if (row is null) _group.Condition = id;
		else row.Condition = id;
		Changed = true;
		actor.OutputHandler.Send(GroupReport(actor, false));
		return true;
	}

	private bool SetGroupMember(ICharacter actor, StringStack args)
	{
		var which = args.PopSpeech();
		var template = Gameworld.NpcTemplates.GetByIdOrName(which);
		// A deleted template must still be removable by ID.
		var id = template?.Id ?? (long.TryParse(which, out var parsed) ? parsed : 0L);
		var row = _group.Rows.Find(x => x.TemplateId == id);
		var option = args.PopSpeech();
		if (option.EqualTo("remove") && row is not null)
			_group.Rows.Remove(row);
		else if (option.EqualTo("when") && row is not null)
			return SetGroupCondition(actor, args, row);
		else
		{
			if (template is null) return GroupError(actor, "Specify an existing NPC template.");
			if (BoundGroup is { } group && GroupAI.TemplateAdmissionError(group, template.ArtificialIntelligences) is { } error)
				return GroupError(actor, error);
			if (!int.TryParse(option, out var minimum) || !int.TryParse(args.SafeRemainingArgument, out var target) ||
				minimum < 1 || target < minimum)
				return GroupError(actor, "Specify a positive minimum and a target at least as large, or use remove or when on an existing range.");
			if (row is null) _group.Rows.Add(new GroupSpawnerRow(id, minimum, target));
			else { row.Minimum = minimum; row.Target = target; row.Refilling = false; }
		}

		Changed = true;
		actor.OutputHandler.Send(GroupReport(actor, false));
		return true;
	}
}
