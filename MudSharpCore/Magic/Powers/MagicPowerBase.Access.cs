#nullable enable

namespace MudSharp.Magic.Powers;

public abstract partial class MagicPowerBase
{
	private string? _visibilityReference;
	public IFutureProg? CanSeePowerProg { get; private set; }
	public bool? AllowInNoMagicRooms { get; private set; }

	// A broken reference must not make hidden powers public. Keep it across unrelated edits.
	public virtual bool IsVisibleTo(ICharacter actor) =>
		_visibilityReference is null || CanSeePowerProg?.Execute<bool?>(actor) == true;

	private void LoadPowerAccess(XElement root)
	{
		AllowInNoMagicRooms = (bool?)root.Element("AllowInNoMagicRooms");
		_visibilityReference = root.Element("CanSeePowerProg")?.Value.Trim();
		if (_visibilityReference is null) return;

		var prog = Gameworld.FutureProgs.GetByIdOrName(_visibilityReference, false);
		if (prog?.ReturnType == ProgVariableTypes.Boolean && prog.MatchesParameters([ProgVariableTypes.Character]))
		{
			CanSeePowerProg = prog;
		}
	}

	private void SavePowerAccess(XElement root)
	{
		if (_visibilityReference is not null)
			root.Add(new XElement("CanSeePowerProg", CanSeePowerProg?.Id.ToString() ?? _visibilityReference));
		if (AllowInNoMagicRooms is { } allow)
			root.Add(new XElement("AllowInNoMagicRooms", allow));
	}

	private bool BuildingCommandVisibility(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Specify a Boolean character prog or " + "none".ColourCommand() + ".");
			return false;
		}

		var text = command.SafeRemainingArgument;
		if (text.EqualTo("none"))
		{
			_visibilityReference = null;
			CanSeePowerProg = null;
			actor.OutputHandler.Send("This power no longer has an additional visibility requirement.");
		}
		else
		{
			var prog = new ProgLookupFromBuilderInput(Gameworld, actor, text, ProgVariableTypes.Boolean,
				[[ProgVariableTypes.Character]]).LookupProg();
			if (prog is null) return false;
			CanSeePowerProg = prog;
			_visibilityReference = prog.Id.ToString();
			actor.OutputHandler.Send($"The {prog.MXPClickableFunctionName()} prog now controls who can see this power.");
		}

		Changed = true;
		return true;
	}

	private bool BuildingCommandNoMagic(ICharacter actor, StringStack command)
	{
		switch (command.SafeRemainingArgument.ToLowerInvariant())
		{
			case "allow":
				AllowInNoMagicRooms = true;
				break;
			case "deny":
				AllowInNoMagicRooms = false;
				break;
			case "default":
				AllowInNoMagicRooms = null;
				break;
			default:
				actor.OutputHandler.Send("Choose " + "allow".ColourCommand() + ", " + "deny".ColourCommand() +
				                         " or " + "default".ColourCommand() + " for rooms that prohibit magic.");
				return false;
		}

		Changed = true;
		actor.OutputHandler.Send($"In rooms that prohibit magic, this power is now {((AllowInNoMagicRooms ?? IsPsionic) ? "allowed" : "blocked").ColourValue()}{(AllowInNoMagicRooms.HasValue ? "" : " by default")}. School wards still apply.");
		return true;
	}
}
