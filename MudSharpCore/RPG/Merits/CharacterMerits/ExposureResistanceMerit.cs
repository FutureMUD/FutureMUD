#nullable enable

using System.Globalization;
using MudSharp.Form.Material;
using MudSharp.Models;
using MudSharp.RPG.Merits.Interfaces;

namespace MudSharp.RPG.Merits.CharacterMerits;

public sealed class ExposureResistanceMerit : CharacterMeritBase, IExposureResistanceMerit
{
	public const string MeritTypeName = "Exposure Resistance";
	public double Multiplier { get; private set; } = 1.0;
	public ExposureRoute Routes { get; private set; } = ExposureRoute.LiquidContact | ExposureRoute.GroundContact;
	public string Category { get; private set; } = "*";

	private ExposureResistanceMerit() { }

	private ExposureResistanceMerit(IFuturemud gameworld, string name)
		: base(gameworld, name, MeritTypeName, "@ have|has an unusual response to environmental exposure")
	{
		MeritScope = MeritScope.Body;
		DoDatabaseInsert();
	}

	private ExposureResistanceMerit(Merit merit, IFuturemud gameworld) : base(merit, gameworld)
	{
		var definition = XElement.Parse(merit.Definition);
		if (!double.TryParse((string?)definition.Element("Multiplier"), NumberStyles.Float,
			    System.Globalization.CultureInfo.InvariantCulture, out var multiplier) || multiplier is not (>= 0 and <= 100) ||
		    !TryRoutes((string?)definition.Element("Routes"), out var routes) ||
		    (string?)definition.Element("Category") is not { } category || string.IsNullOrWhiteSpace(category))
		{
			throw new InvalidOperationException($"Exposure resistance merit #{merit.Id} requires valid routes, category and multiplier.");
		}

		Multiplier = multiplier;
		Routes = routes;
		Category = category.Trim();
	}

	private static bool TryRoutes(string? text, out ExposureRoute routes) =>
		Enum.TryParse(text, true, out routes) && routes != ExposureRoute.None &&
		(routes & ~IExposureResistance.SupportedRoutes) == 0;

	public static void RegisterMeritInitialiser()
	{
		MeritFactory.RegisterMeritInitialiser(MeritTypeName, (merit, world) => new ExposureResistanceMerit(merit, world));
		MeritFactory.RegisterBuilderMeritInitialiser(MeritTypeName, (world, name) => new ExposureResistanceMerit(world, name));
		MeritFactory.RegisterMeritHelp(MeritTypeName, "Scales environmental injuries by route and category",
			new ExposureResistanceMerit().HelpText);
	}

	protected override XElement SaveSubtypeDefinition(XElement root)
	{
		root.Add(new XElement("Multiplier", Multiplier), new XElement("Routes", Routes.ToString()),
			new XElement("Category", Category));
		return root;
	}

	protected override string SubtypeHelp => $@"{base.SubtypeHelp}
	#3multiplier <0-100>#0 - scales injury, with 0 for immunity and 1 for normal injury
	#3routes <LiquidContact,GasContact,Inhalation,AmbientHeat,GroundContact>#0 - selects one or more routes
	#3category <name|*>#0 - limits protection to a category or matches all with *";

	protected override void SubtypeShow(ICharacter actor, StringBuilder sb)
	{
		sb.AppendLine($"Exposure multiplier: {Multiplier.ToString("G", actor).ColourValue()}");
		sb.AppendLine($"Exposure routes: {Routes.DescribeEnum().ColourName()}");
		sb.AppendLine($"Exposure category: {Category.ColourName()}");
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		EnvironmentalExposureService.SettleExisting(Gameworld);
		switch (command.PopForSwitch())
		{
			case "multiplier":
				if (!double.TryParse(command.SafeRemainingArgument, NumberStyles.Float, actor, out var multiplier) ||
				    multiplier is not (>= 0 and <= 100))
				{
					actor.OutputHandler.Send("Choose a finite multiplier from 0 to 100. A value of 1 means normal injury.");
					return false;
				}

				Multiplier = multiplier;
				actor.OutputHandler.Send($"Matching exposure injuries will be multiplied by {Multiplier.ToString("G", actor).ColourValue()}.");
				break;
			case "routes":
				if (!TryRoutes(command.SafeRemainingArgument, out var routes))
				{
					actor.OutputHandler.Send("Choose one or more of LiquidContact, GasContact, Inhalation, AmbientHeat and GroundContact, separated by commas.");
					return false;
				}

				Routes = routes;
				actor.OutputHandler.Send($"This merit now applies to {Routes.DescribeEnum().ColourName()}.");
				break;
			case "category":
				var category = command.SafeRemainingArgument.Trim();
				if (category.Length == 0)
				{
					actor.OutputHandler.Send("Enter the exposure category, or * for all categories.");
					return false;
				}

				Category = category;
				actor.OutputHandler.Send($"This merit now matches the exposure category {Category.ColourName()}.");
				break;
			default:
				return base.BuildingCommand(actor, command.GetUndo());
		}

		Changed = true;
		return true;
	}
}
