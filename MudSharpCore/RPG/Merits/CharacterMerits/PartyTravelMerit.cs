#nullable enable

using System.Globalization;
using Merit = MudSharp.Models.Merit;
using MudSharp.RPG.Merits.Interfaces;

namespace MudSharp.RPG.Merits.CharacterMerits;

public class PartyTravelMerit : CharacterMeritBase, IPartyTravelMerit
{
	public const double MaximumBonus = 50.0;
	public const double MaximumWarningChance = 0.95;

	protected PartyTravelMerit(Merit merit, IFuturemud gameworld) : base(merit, gameworld)
	{
		var definition = XElement.Parse(merit.Definition);
		WalkingMultiplier = ReadValue(definition, "walking", 1.0, x => x > 0.0 && x <= 1.0);
		ClimbBonus = ReadValue(definition, "climb", 0.0, x => x >= 0.0 && x <= MaximumBonus);
		FootingBonus = ReadValue(definition, "footing", 0.0, x => x >= 0.0 && x <= MaximumBonus);
		WarningChance = ReadValue(definition, "warning", 0.0, x => x >= 0.0 && x <= MaximumWarningChance);
	}

	protected PartyTravelMerit() { }

	protected PartyTravelMerit(IFuturemud gameworld, string name)
		: base(gameworld, name, "Party Travel", "@ guide|guides companions while travelling")
	{
		DoDatabaseInsert();
	}

	public double WalkingMultiplier { get; private set; } = 1.0;
	public double ClimbBonus { get; private set; }
	public double FootingBonus { get; private set; }
	public double WarningChance { get; private set; }

	private static double ReadValue(XElement definition, string name, double fallback, Func<double, bool> valid)
	{
		return double.TryParse(definition.Attribute(name)?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
		       double.IsFinite(value) && valid(value) ? value : fallback;
	}

	protected override XElement SaveSubtypeDefinition(XElement root)
	{
		root.Add(new XAttribute("walking", WalkingMultiplier), new XAttribute("climb", ClimbBonus),
			new XAttribute("footing", FootingBonus), new XAttribute("warning", WarningChance));
		return root;
	}

	public static void RegisterMeritInitialiser()
	{
		MeritFactory.RegisterMeritInitialiser("Party Travel", (merit, gameworld) => new PartyTravelMerit(merit, gameworld));
		MeritFactory.RegisterBuilderMeritInitialiser("Party Travel", (gameworld, name) => new PartyTravelMerit(gameworld, name));
		MeritFactory.RegisterMeritHelp("Party Travel", "Assists companions while leading shared travel", new PartyTravelMerit().HelpText);
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var option = command.PopForSwitch();
		if (option is not ("walking" or "climb" or "footing" or "warning"))
		{
			return base.BuildingCommand(actor, command.GetUndo());
		}

		var percentage = option is "walking" or "warning";
		var input = command.SafeRemainingArgument;
		var culture = actor.Account.Culture;
		var parsed = percentage
			? input.TryParsePercentage(culture, out var value)
			: double.TryParse(input, NumberStyles.Float, culture, out value);
		if (!parsed || !SetValue(option, value))
		{
			actor.OutputHandler.Send(option switch
			{
				"walking" => "Enter a finite walking percentage greater than 0% and no greater than 100%.",
				"warning" => "Enter a finite warning percentage from 0% to 95%.",
				_ => "Enter a finite bonus from 0 to 50 points."
			});
			return false;
		}

		Changed = true;
		var display = percentage ? value.ToString("P2", actor) : $"{value.ToString("N2", actor)} points";
		actor.OutputHandler.Send($"The {option} value is now {display.ColourValue()}.");
		return true;
	}

	private bool SetValue(string option, double value)
	{
		if (!double.IsFinite(value)) return false;
		switch (option)
		{
			case "walking" when value > 0.0 && value <= 1.0: WalkingMultiplier = value; return true;
			case "climb" when value >= 0.0 && value <= MaximumBonus: ClimbBonus = value; return true;
			case "footing" when value >= 0.0 && value <= MaximumBonus: FootingBonus = value; return true;
			case "warning" when value >= 0.0 && value <= MaximumWarningChance: WarningChance = value; return true;
			default: return false;
		}
	}

	protected override string SubtypeHelp => $@"{base.SubtypeHelp}
	#3walking <%>#0 - walking stamina multiplier for the leader and companions, greater than 0% to 100%
	#3climb <points>#0 - assisted climb bonus, 0 to 50 points
	#3footing <points>#0 - wind and tremor footing bonus, 0 to 50 points
	#3warning <%>#0 - chance to warn companions of a movement trap, 0% to 95%";

	protected override void SubtypeShow(ICharacter actor, StringBuilder sb)
	{
		sb.AppendLine("The leader and at least one companion must walk together or be within immediate supporting range.");
		sb.AppendLine($"Shared walking stamina multiplier: {WalkingMultiplier.ToString("P2", actor).ColourValue()}");
		sb.AppendLine($"Assisted climb bonus: {ClimbBonus.ToString("N2", actor).ColourValue()} points");
		sb.AppendLine($"Wind and tremor footing bonus: {FootingBonus.ToString("N2", actor).ColourValue()} points");
		sb.AppendLine($"Movement trap warning chance: {WarningChance.ToString("P2", actor).ColourValue()}");
	}
}
