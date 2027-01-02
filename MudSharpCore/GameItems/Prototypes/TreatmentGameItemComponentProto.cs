using MudSharp.Accounts;
using System.Globalization;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Components;
using MudSharp.Health;

#nullable enable annotations

namespace MudSharp.GameItems.Prototypes;

internal sealed record TreatmentMedication(TreatmentType Action, long DrugId, double Grams)
{
	internal static bool Supports(TreatmentType type) => type is TreatmentType.Trauma or TreatmentType.Close
		or TreatmentType.Clean or TreatmentType.Antiseptic or TreatmentType.Tend or TreatmentType.AntiInflammatory;

	// A bedside receipt can persist a normal contact dose. Immediate callbacks
	// for infection or per-dose onset have no replayable recipient operation.
	internal static bool HasImmediateConsequences(IDrug drug) => drug.DrugTypes.Contains(DrugType.Infection) ||
		drug.DrugTypes.Contains(DrugType.Symptoms) &&
		drug.AdditionalInfoFor<DrugSymptomsAdditionalInfo>(DrugType.Symptoms)?.OnsetPerDose == true;

	internal bool Compatible(IDrug? drug) =>
		drug is not null && drug.Id == DrugId && drug.DrugVectors.HasFlag(DrugVector.Touched) &&
		!HasImmediateConsequences(drug) && double.IsFinite(Grams) && Grams > 0.0 && DrugDosePolicy.Normalise(drug, Grams) == Grams;

	internal XElement Save() => new("Medication", new XAttribute("action", (int)Action),
		new XAttribute("drug", DrugId), new XAttribute("grams", Grams));

	internal static TreatmentMedication? Read(XElement definition)
	{
		if (definition.Element("Medication") is not { } element) return null;
		// A corrupt link must never turn into automatically selectable ordinary stock.
		if (definition.Elements("Medication").Skip(1).Any() ||
		    !int.TryParse(element.Attribute("action")?.Value, out var action) ||
		    !long.TryParse(element.Attribute("drug")?.Value, out var id) ||
		    !double.TryParse(element.Attribute("grams")?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var grams))
			return new(TreatmentType.None, 0, 0);
		return new((TreatmentType)action, id, grams);
	}
}

public class TreatmentGameItemComponentProto : GameItemComponentProto, ITreatmentPrototype
{
    private readonly List<TreatmentType> _treatmentTypes = new();
    public IEnumerable<TreatmentType> TreatmentTypes => _treatmentTypes;
    public int MaximumUses { get; private set; } = -1;
    public bool Refillable { get; private set; }
    public int DifficultyStages { get; private set; }
	internal TreatmentMedication? Medication { get; private set; }
	internal IDrug? MedicationDrug => Medication is { DrugId: > 0 } profile ? Gameworld.Drugs.Get(profile.DrugId) : null;
	internal bool ValidMedication => Medication is null ||
		MaximumUses > 0 && _treatmentTypes.Contains(Medication.Action) && TreatmentMedication.Supports(Medication.Action) &&
		Medication.Compatible(MedicationDrug);

	public override bool CanSubmit() => ValidMedication && base.CanSubmit();
	public override string WhyCannotSubmit() => ValidMedication
		? base.WhyCannotSubmit()
		: "Set finite uses, a supported treatment and a valid contact drug with a matching dose, or clear the medication.";

	internal static string? CompositionError(IEnumerable<IGameItemComponentProto> components)
	{
		var list = components.ToArray();
		if (!list.OfType<TreatmentGameItemComponentProto>().Any(x => x.Medication is not null)) return null;
		if (list.OfType<ITreatmentPrototype>().Count() != 1 || list.Any(x => x is IApplyPrototype or IStackablePrototype))
			return "A medicated treatment needs one charge pool. It cannot be stacked or combined with a separate apply action.";
		return list.OfType<TreatmentGameItemComponentProto>().All(x => x.ValidMedication)
			? null : "This treatment has an invalid medication link. Repair its component before using it.";
	}
    public override string TypeDescription => "Treatment";

    public static void RegisterComponentInitialiser(GameItemComponentManager manager)
    {
        manager.AddBuilderLoader("treatment", true,
            (gameworld, account) => new TreatmentGameItemComponentProto(gameworld, account));
        manager.AddDatabaseLoader("Treatment",
            (proto, gameworld) => new TreatmentGameItemComponentProto(proto, gameworld));
        manager.AddTypeHelpInfo(
            "Treatment",
            $"A kit that can be used for medical treatments like suturing, binding, cleaning, etc",
            BuildingHelpText
        );
    }

    public override string ComponentDescriptionOLC(ICharacter actor)
    {
        var text = string.Format(actor,
            "{0} (#{1:N0}r{2:N0})\n\nThis item can be used to treat wounds by {3}. {6}. It has {4} uses before exhaustion and {5} be recharged from other similar treatment items.",
            "Treatment Game Item Component".Colour(Telnet.Cyan),
            Id,
            RevisionNumber,
            TreatmentTypes.Any()
                ? $"treatment types {TreatmentTypes.Select(x => x.Describe().Colour(Telnet.Green)).ListToString()}"
                : "no treatment types selected".Colour(Telnet.Red),
            MaximumUses == -1 ? "unlimited" : MaximumUses.ToString("N0", actor),
            Refillable ? "can" : "cannot",
            DifficultyStages == 0
                ? "It does not impact upon the difficulty of treatment positively or negatively"
                : string.Format(actor, "It makes treatment {0:N0} degrees {1}", Math.Abs((long)DifficultyStages),
                    DifficultyStages < 0 ? "harder" : "easier")
        );
		if (Medication is null) return text + "\nNo medication is linked.";
		return text + (ValidMedication
			? $"\nExplicit selection only. {Medication.Action.Describe().ColourName()} applies {Medication.Grams.ToString("G", actor).ColourValue()} g of {MedicationDrug!.Name.ColourName()} by contact per use."
			: $"\n{WhyCannotSubmit().ColourError()}");
    }

    protected override void LoadFromXml(XElement root)
    {
		Medication = TreatmentMedication.Read(root);
        XElement element = root.Element("MaximumUses");
        if (element != null)
        {
            MaximumUses = int.Parse(element.Value);
        }

        element = root.Element("Refillable");
        if (element != null)
        {
            Refillable = bool.Parse(element.Value);
        }

        element = root.Element("DifficultyStages");
        if (element != null)
        {
            DifficultyStages = int.Parse(element.Value);
        }

        foreach (XElement item in root.Elements("TreatmentType"))
        {
            _treatmentTypes.Add((TreatmentType)int.Parse(item.Value));
        }
    }

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("MaximumUses", MaximumUses),
            new XElement("Refillable", Refillable),
            new XElement("DifficultyStages", DifficultyStages),
			Medication?.Save(),
            from item in _treatmentTypes select new XElement("TreatmentType", (int)item)
        ).ToString();
    }

    public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false)
    {
        return new TreatmentGameItemComponent(this, parent, temporary);
    }

    public override IGameItemComponent LoadComponent(MudSharp.Models.GameItemComponent component, IGameItem parent)
    {
        return new TreatmentGameItemComponent(component, this, parent);
    }

    public override IEditableRevisableItem CreateNewRevision(ICharacter initiator)
    {
        return CreateNewRevision(initiator,
            (proto, gameworld) => new TreatmentGameItemComponentProto(proto, gameworld));
    }

    #region Constructors

    protected TreatmentGameItemComponentProto(MudSharp.Models.GameItemComponentProto proto, IFuturemud gameworld)
        : base(proto, gameworld)
    {
    }

    protected TreatmentGameItemComponentProto(IFuturemud gameworld, IAccount originator)
        : base(gameworld, originator, "Treatment")
    {
        Changed = true;
    }

    #endregion

    #region Building Commands

    private const string BuildingHelpText =
        "You can use the following options with this component:\n\tname <name> - sets the name of the component\n\tdesc <desc> - sets the description of the component\n\ttreatment <type> - toggles an action sharing the same stock\n\tstages <number> - positive makes treatment easier, negative harder\n\tuses <number> - sets the capacity (-1 for unlimited plain supplies)\n\trefill - allows refilling from identical stock\n\tmedication <type> <drug> <grams> - links one contact dose to this action\n\tmedication clear - removes the link";

    public override string ShowBuildingHelp => BuildingHelpText;

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "use":
            case "uses":
                return BuildingCommandUses(actor, command);
            case "refillable":
            case "refill":
                return BuildingCommandRefill(actor, command);
            case "difficulty":
            case "stages":
            case "bonus":
            case "stage":
            case "diff":
                return BuildingCommandDifficulty(actor, command);
            case "treatment":
                return BuildingCommandTreatment(actor, command);
			case "medication":
				return BuildingCommandMedication(actor, command);
        }

        return base.BuildingCommand(actor, command);
    }

	private bool BuildingCommandMedication(ICharacter actor, StringStack command)
	{
		var action = command.PopSpeech();
		if (action.EqualTo("clear") && command.IsFinished)
		{
			Medication = null;
			Changed = true;
			actor.Send("This treatment no longer administers medication.");
			return true;
		}

		if (MaximumUses < 1)
		{
			actor.Send("Set a finite number of uses before linking medication.");
			return false;
		}

		if (!WoundExtensions.GetTreatmentType(action, out var type) || !TreatmentMedication.Supports(type) ||
		    !_treatmentTypes.Contains(type))
		{
			actor.Send("Choose an enabled bedside treatment type for this supply.");
			return false;
		}

		var drug = Gameworld.Drugs.GetByIdOrName(command.PopSpeech());
		if (drug is null || !drug.DrugVectors.HasFlag(DrugVector.Touched))
		{
			actor.Send("Specify a drug that supports the touched vector.");
			return false;
		}

		if (TreatmentMedication.HasImmediateConsequences(drug))
		{
			actor.Send("Dressings cannot deliver infections or drugs with symptom onset on each dose.");
			return false;
		}

		if (!double.TryParse(command.SafeRemainingArgument, NumberStyles.Float, actor, out var grams) ||
		    !new TreatmentMedication(type, drug.Id, grams).Compatible(drug))
		{
			actor.Send("Specify positive finite grams per use. For a fixed-dose drug enter its exact dose.");
			return false;
		}

		Medication = new(type, drug.Id, grams);
		Changed = true;
		actor.Send($"Each {type.Describe().ColourName()} use will apply {grams.ToString("G", actor).ColourValue()} g of {drug.Name.ColourName()} by contact.");
		return true;
	}

    private bool BuildingCommandDifficulty(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                "You must specify a number of degrees of difficulty to add or remove. Negative numbers make it harder.");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int value))
        {
            actor.Send(
                "You must specify a number of degrees of difficulty to add or remove. Negative numbers make it harder.");
            return false;
        }

        DifficultyStages = value;
        Changed = true;
        actor.Send(DifficultyStages == 0
            ? "This item now does not impact upon the difficulty of treatment positively or negatively"
            : string.Format(actor, "This item now makes treatment {0:N0} degrees {1}.", Math.Abs((long)DifficultyStages),
                DifficultyStages < 0 ? "harder" : "easier"));
        return true;
    }

    private bool BuildingCommandTreatment(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("Which treatment types do you want this item to be able to treat? See SHOW TREATMENTTYPES.");
            return false;
        }

        if (!WoundExtensions.GetTreatmentType(command.SafeRemainingArgument, out TreatmentType value))
        {
            actor.Send("That is not a valid treatment type.");
            return false;
        }

        if (_treatmentTypes.Contains(value))
        {
			if (Medication?.Action == value)
			{
				actor.Send($"Use {"medication clear".ColourCommand()} before removing the linked treatment.");
				return false;
			}
            _treatmentTypes.Remove(value);
            actor.Send("This treatment item will no longer help with {0}.", value.Describe());
            Changed = true;
            return true;
        }

        _treatmentTypes.Add(value);
        Changed = true;
        actor.Send("This treatment type will now help with {0}.", value.Describe());
        return true;
    }

    private bool BuildingCommandRefill(ICharacter actor, StringStack command)
    {
        if (Refillable)
        {
            actor.Send("This treatment item will no longer be refillable.");
            Refillable = false;
            Changed = true;
            return true;
        }

        actor.Send("This treatment item will now be refillable.");
        Refillable = true;
        Changed = true;
        return true;
    }

    private bool BuildingCommandUses(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("How many uses should this treatment item have? Use -1 for unlimited.");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int value))
        {
            if (command.Last.Equals("unlimited", StringComparison.InvariantCultureIgnoreCase))
            {
                value = -1;
            }
            else
            {
                actor.Send("You must enter a number of uses for this treatment item to have.");
                return false;
            }
        }

        if (value <= 0 && value != -1)
        {
            actor.Send("You must enter a positive number of uses, or -1 for unlimited.");
            return false;
        }

		if (value < 1 && Medication is not null)
		{
			actor.Send("Medicated treatments must have a finite capacity.");
			return false;
		}

        MaximumUses = value;
        actor.Send("You set the maximum number of uses for this treatment item to {0}.",
            MaximumUses == -1 ? "unlimited" : MaximumUses.ToString("N0", actor));
        Changed = true;
        return true;
    }

    #endregion Building Commands
}
