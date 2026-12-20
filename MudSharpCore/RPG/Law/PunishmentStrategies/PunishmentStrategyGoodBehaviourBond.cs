using MudSharp.TimeAndDate;

namespace MudSharp.RPG.Law.PunishmentStrategies;

public class PunishmentStrategyGoodBehaviourBond : PunishmentStrategyBase
{
    public PunishmentStrategyGoodBehaviourBond(IFuturemud gameworld) : base(gameworld)
    {
        GoodBehaviourBondLength = MudTimeSpan.FromDays(30);
    }

    public PunishmentStrategyGoodBehaviourBond(IFuturemud gameworld, XElement root) : base(gameworld, root)
    {
        GoodBehaviourBondLength = MudTimeSpan.Parse(root.Element("Length").Value);
		if (root.Element("MinimumLength") is { } minimum)
		{
			var length = MudTimeSpan.Parse(minimum.Value);
			if (length <= MudTimeSpan.Zero || length > GoodBehaviourBondLength)
			{
				throw new ApplicationException("The minimum bond term must be positive and no greater than the default term.");
			}

			MinimumLength = length;
		}
    }

    public MudTimeSpan GoodBehaviourBondLength { get; set; }
	public MudTimeSpan MinimumLength
	{
		get => field ?? GoodBehaviourBondLength;
		private set;
	}

    public override string TypeSpecificHelpText => @"
	length <time span> - set a fixed term and clear any shorter option
	minimum <time span> - allow a judge to choose between this and the fixed term";

    public override string Describe(IPerceiver voyeur)
    {
		return MinimumLength < GoodBehaviourBondLength
			? $"a good behaviour bond of {MinimumLength.Describe(voyeur)} to {GoodBehaviourBondLength.Describe(voyeur)}"
			: $"a good behaviour bond for {GoodBehaviourBondLength.Describe(voyeur)}";
    }

    public override bool BuildingCommand(ICharacter actor, ILegalAuthority authority, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "length":
                return BuildingCommandLength(actor, command, false);
			case "minimum":
			case "min":
				return BuildingCommandLength(actor, command, true);
            default:
                return base.BuildingCommand(actor, authority, command.GetUndo());
        }
    }

    private bool BuildingCommandLength(ICharacter actor, StringStack command, bool minimum)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How long should the good behaviour bond be?");
            return false;
        }

        if (!MudTimeSpan.TryParse(command.SafeRemainingArgument, actor, out MudTimeSpan mts) || mts <= MudTimeSpan.Zero)
        {
            actor.OutputHandler.Send(
                $"The text {command.SafeRemainingArgument.ColourCommand()} is not a positive time span.");
            return false;
        }

		if (minimum && mts > GoodBehaviourBondLength)
		{
			actor.OutputHandler.Send($"The minimum cannot exceed {GoodBehaviourBondLength.Describe(actor).ColourValue()}.");
			return false;
		}

		MinimumLength = mts;
		if (minimum)
		{
			actor.OutputHandler.Send($"The minimum good behaviour bond is now {mts.Describe(actor).ColourValue()}.");
			return true;
		}

        GoodBehaviourBondLength = mts;
        actor.OutputHandler.Send(
            $"This punishment will now impose a good behaviour bond for {mts.Describe(actor).ColourValue()}.");
        return true;
    }

    public override string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Good Behaviour Bond".ColourName());
        sb.AppendLine($"Length: {GoodBehaviourBondLength.Describe(actor).ColourValue()}");
		if (MinimumLength < GoodBehaviourBondLength)
		{
			sb.AppendLine($"Minimum term: {MinimumLength.Describe(actor).ColourValue()}");
		}

        BaseShowText(actor, sb);
        return sb.ToString();
    }

    protected override PunishmentResult GetResultCore(ICharacter actor, ICrime crime, double severity)
    {
        return new PunishmentResult { GoodBehaviourBondLength = GoodBehaviourBondLength };
    }

    /// <inheritdoc />
    protected override PunishmentOptions GetOptionsCore(ICharacter actor, ICrime crime)
    {
        return new PunishmentOptions
        {
			MinimumGoodBehaviourBondLength = MinimumLength,
            GoodBehaviourBondLength = GoodBehaviourBondLength
        };
    }

    protected override void SaveSpecificType(XElement root)
    {
        root.Add(new XAttribute("type", "bond"));
        root.Add(new XElement("Length", GoodBehaviourBondLength.GetRoundTripParseText));
		if (MinimumLength < GoodBehaviourBondLength)
		{
			root.Add(new XElement("MinimumLength", MinimumLength.GetRoundTripParseText));
		}
    }
}