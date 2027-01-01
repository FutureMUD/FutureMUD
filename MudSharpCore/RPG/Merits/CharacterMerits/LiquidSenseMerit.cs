#nullable enable

using MudSharp.Models;

namespace MudSharp.RPG.Merits.CharacterMerits;

public sealed class LiquidSenseMerit : CharacterMeritBase
{
	private const string Kind = "Liquid Sense";
	internal int Stages { get; private set; } = 1;

	private LiquidSenseMerit() { }
	private LiquidSenseMerit(IFuturemud world, string name)
		: base(world, name, Kind, "@ pick|picks out subtle aromas and flavours in drinks") => DoDatabaseInsert();

	internal LiquidSenseMerit(Merit merit, IFuturemud world) : base(merit, world)
	{
		Stages = Math.Clamp((int?)XElement.Parse(merit.Definition).Element("Stages") ?? 1, 1, 3);
	}

	protected override XElement SaveSubtypeDefinition(XElement root)
	{
		root.Add(new XElement("Stages", Stages));
		return root;
	}

	protected override string SubtypeHelp => $@"{base.SubtypeHelp}
	#3stages <1-3>#0 - make smell, taste and assess checks this many steps easier";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (command.PopForSwitch() != "stages") return base.BuildingCommand(actor, command.GetUndo());
		if (!int.TryParse(command.SafeRemainingArgument, out var stages) || stages is < 1 or > 3)
		{
			actor.Send("Choose between one and three difficulty steps.");
			return false;
		}
		Stages = stages;
		Changed = true;
		actor.Send($"The sensory advantage now removes {Stages.ToString("N0", actor)} steps of difficulty.");
		return true;
	}

	protected override void SubtypeShow(ICharacter actor, StringBuilder sb) =>
		sb.AppendLine($"Drink assessment difficulty steps removed: {Stages.ToString("N0", actor).ColourValue()}");

	public static void RegisterMeritInitialiser()
	{
		MeritFactory.RegisterMeritInitialiser(Kind, (row, world) => new LiquidSenseMerit(row, world));
		MeritFactory.RegisterBuilderMeritInitialiser(Kind, (world, name) => new LiquidSenseMerit(world, name));
		MeritFactory.RegisterMeritHelp(Kind, "Makes it easier to discern the character of drinks", new LiquidSenseMerit().HelpText);
	}
}
