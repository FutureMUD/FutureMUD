#nullable enable
using System.Globalization;
using MudSharp.CharacterCreation;
using Merit = MudSharp.Models.Merit;
using MudSharp.RPG.Merits.Interfaces;

namespace MudSharp.RPG.Merits.CharacterMerits;

public sealed class MarketMemoryMerit : CharacterMeritBase, IMarketMemoryMerit
{
	private const string TypeName = "Market Memory";
	public decimal DecayMultiplier { get; private set; } = 1.0m;

	private MarketMemoryMerit() { }

	private MarketMemoryMerit(Merit merit, IFuturemud world) : base(merit, world)
	{
		var value = (string?)XElement.Parse(merit.Definition).Attribute("marketDecay");
		if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var multiplier) && multiplier > 0)
		{
			DecayMultiplier = multiplier;
		}
	}

	private MarketMemoryMerit(IFuturemud world, string name)
		: base(world, name, TypeName, "@ remember|remembers news of markets for a different length of time")
	{
		DoDatabaseInsert();
	}

	public override bool ChargenAvailable(IChargen chargen) =>
		!chargen.SelectedMerits.OfType<IMarketMemoryMerit>().Any(x => x.Id != Id) && base.ChargenAvailable(chargen);

	protected override XElement SaveSubtypeDefinition(XElement root)
	{
		root.Add(new XAttribute("marketDecay", DecayMultiplier));
		return root;
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (!command.PopForSwitch().EqualTo("multiplier"))
		{
			return base.BuildingCommand(actor, command.GetUndo());
		}

		if (!decimal.TryParse(command.SafeRemainingArgument, NumberStyles.Float, actor, out var value) || value <= 0)
		{
			actor.Send("Enter a positive multiplier, e.g. 0.5 for half the usual rate, or 2 for twice the rate.");
			return false;
		}

		DecayMultiplier = value;
		Changed = true;
		actor.Send($"Market knowledge now ages at {value.ToString("P1", actor).ColourValue()} of the game-wide rate.");
		return true;
	}

	protected override string SubtypeHelp => $@"{base.SubtypeHelp}
	#3multiplier <number>#0 - sets how quickly surveys and reports age (0.5 halves decay, 2 doubles it)";

	protected override void SubtypeShow(ICharacter actor, StringBuilder sb) =>
		sb.AppendLine($"Market knowledge decay: {DecayMultiplier.ToString("P1", actor).ColourValue()} of the game-wide rate");

	public static void RegisterMeritInitialiser()
	{
		MeritFactory.RegisterMeritInitialiser(TypeName, (merit, world) => new MarketMemoryMerit(merit, world));
		MeritFactory.RegisterBuilderMeritInitialiser(TypeName, (world, name) => new MarketMemoryMerit(world, name));
		MeritFactory.RegisterMeritHelp(TypeName, "Changes how quickly market knowledge ages", new MarketMemoryMerit().HelpText);
	}
}
