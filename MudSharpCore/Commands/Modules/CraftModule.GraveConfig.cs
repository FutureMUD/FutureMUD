#nullable enable

using MudSharp.Economy.Burial;

namespace MudSharp.Commands.Modules;

internal partial class CraftModule
{
	private static void ConfigureGraves(ICharacter actor, string action, StringStack args)
	{
		if (!actor.IsAdministrator()) { actor.Send("Only administrators may configure burial grounds."); return; }
		if (args.IsFinished) { actor.Send(GraveConfigurationHelp); return; }
		var operation = args.PopForSwitch();
		if (action == "desk")
		{
			if (operation == "clear") { actor.Send(BurialService.ConfigureDesk(actor, 0, string.Empty, true) ? "The register desk has been cleared." : "The desk could not be cleared."); return; }
			if (operation != "set" || args.IsFinished || !long.TryParse(args.PopSpeech(), out var zone) || args.IsFinished ||
			    !BurialService.ConfigureDesk(actor, zone, args.SafeRemainingArgument, false))
			{ actor.Send(GraveConfigurationHelp); return; }
			actor.Send("The public register desk has been configured.");
			return;
		}
		if (action == "fieldpolicy")
		{
			if (operation == "clear" && !args.IsFinished && long.TryParse(args.PopSpeech(), out var physical))
			{
				var cleared = BurialService.ConfigureField(actor, 0, physical, 0, true, out var failure);
				actor.Send(cleared ? "The field policy has been cleared." : failure);
				return;
			}
			if (operation != "set" || args.IsFinished || !long.TryParse(args.PopSpeech(), out var zone) ||
			    args.IsFinished || !long.TryParse(args.PopSpeech(), out var physicalZone) ||
			    args.IsFinished || !long.TryParse(args.PopSpeech(), out var soil))
			{ actor.Send(GraveConfigurationHelp); return; }
			var configured = BurialService.ConfigureField(actor, zone, physicalZone, soil, false, out var reason);
			actor.Send(configured ? "The field policy has been configured." : reason);
			return;
		}
		if (operation == "clear")
		{
			actor.Send(BurialService.ClearGround(actor) ? "The ground has been cleared." : "The ground has existing plots or history, or was never configured.");
			return;
		}
		if (operation != "set" || args.IsFinished || !long.TryParse(args.PopSpeech(), out var economicZone) ||
		    args.IsFinished) { actor.Send(GraveConfigurationHelp); return; }
		var group = args.PopSpeech();
		if (args.IsFinished) { actor.Send(GraveConfigurationHelp); return; }
		var prefix = args.PopSpeech();
		if (args.IsFinished || !int.TryParse(args.PopSpeech(), out var first) ||
		    args.IsFinished || !int.TryParse(args.PopSpeech(), out var capacity) ||
		    args.IsFinished || !long.TryParse(args.PopSpeech(), out var clan))
		{ actor.Send(GraveConfigurationHelp); return; }
		if (args.IsFinished) { actor.Send(GraveConfigurationHelp); return; }
		var appointmentText = args.PopSpeech();
		var appointments = new List<long>();
		if (!appointmentText.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			foreach (var part in appointmentText.Split(','))
			{
				if (!long.TryParse(part, out var id)) { actor.Send(GraveConfigurationHelp); return; }
				appointments.Add(id);
			}
		}
		if (args.IsFinished || !bool.TryParse(args.PopSpeech(), out var consecrated) ||
		    args.IsFinished || !bool.TryParse(args.PopSpeech(), out var isPublic))
		{ actor.Send(GraveConfigurationHelp); return; }
		var warnings = new List<int>();
		if (!args.IsFinished)
		{
			var text = args.PopSpeech();
			if (!text.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				foreach (var part in text.Split(','))
				{
					if (!int.TryParse(part, out var value) || value < 0) { actor.Send(GraveConfigurationHelp); return; }
					warnings.Add(value);
				}
			}
		}
		var ground = new BurialGround(economicZone, actor.Location.Id, group, prefix, first, capacity, clan,
			appointments.ToArray(), consecrated, warnings.ToArray(), isPublic);
		var success = BurialService.ConfigureGround(actor, ground, out var error);
		actor.Send(success ? "This room is now configured as a burial ground." : error);
	}

	private const string GraveConfigurationHelp = @"Use one of the following in the relevant room.

	#3grave ground set <economic zone> <group> <prefix> <first> <capacity> <keeper clan> <appointment ids|none> <consecrated> <public> [warning counts|none]#0
	#3grave ground clear#0
	#3grave fieldpolicy set <economic zone> <physical zone> <soil tag>#0
	#3grave fieldpolicy clear <physical zone>#0
	#3grave desk set <economic zone> <group>#0
	#3grave desk clear#0

Separate appointment IDs and warning counts with commas. Quote group names containing spaces.";
}
