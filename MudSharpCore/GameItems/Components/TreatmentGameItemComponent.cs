using MudSharp.Body.Traits;
using MudSharp.Construction;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.RPG.Checks;

#nullable enable annotations

namespace MudSharp.GameItems.Components;

public class TreatmentGameItemComponent : GameItemComponent, ITreatment
{
    private TreatmentGameItemComponentProto _prototype;
	// A native procedure (for example a fracture) may share this plain kit
	// with bedside care before the next ordinary save pass.
	private int? _beforeNativeUse;
	public int UsesRemaining { get; private set; }
	public int MaximumUses => _prototype.MaximumUses;
	public bool RequiresExplicitSelection => _prototype.Medication is not null;
	internal TreatmentMedication? Medication => _prototype.Medication;
	internal IDrug? MedicationDrug => _prototype.MedicationDrug;
	internal bool Refillable => _prototype.Refillable;
	internal bool NeedsReconciliation { get; private set; }
	public bool IsValidStock => !NeedsReconciliation &&
		(!RequiresExplicitSelection || _prototype.ValidMedication && Parent.GetItemType<IApply>() is null &&
			Parent.GetItemType<IStackable>() is null && Parent.SpellCreationOrigin is null &&
			!Parent.GetItemTypes<ITreatment>().Skip(1).Any());
    public override IGameItemComponentProto Prototype => _prototype;

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new TreatmentGameItemComponent(this, newParent, temporary);
    }

    public override int DecorationPriority => 0;

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Full;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        ICheck check = Gameworld.GetCheck(CheckType.TreatmentItemRecognitionCheck);
        if (voyeur is not IPerceivableHaveTraits perceiver)
        {
            return description;
        }

        if (check.Check(perceiver, Difficulty.Normal).IsPass())
        {
            StringBuilder sb = new(description);
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendFormat("This item can be used for {0}. ",
                _prototype.TreatmentTypes.Select(x => x.Describe().Colour(Telnet.Green)).ListToString());
            if (NeedsReconciliation)
            {
                sb.Append("The remaining stock cannot be verified.".ColourError());
            }
            else if (UsesRemaining == -1 || UsesRemaining == _prototype.MaximumUses)
            {
                sb.AppendFormat("It is fully stocked.");
            }
            else if (UsesRemaining == 0)
            {
                sb.AppendFormat("It does not have any stock remaining.");
            }
            else
            {
                sb.AppendFormat(voyeur, "It is approximately {0:P0} stocked.",
                    (double)UsesRemaining / _prototype.MaximumUses);
            }

            return sb.ToString();
        }

        return description;
    }

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
		_beforeNativeUse = null;
		var previous = _prototype;
		_prototype = (TreatmentGameItemComponentProto)newProto;
		if (previous.Medication != Medication)
		{
			// Revising a plain kit or changing its contents cannot create medicine.
			UsesRemaining = 0;
		}
		else if (MaximumUses > 0)
		{
			UsesRemaining = Math.Clamp(UsesRemaining, 0, MaximumUses);
		}
		else if (Medication is null && UsesRemaining != 0)
		{
			UsesRemaining = -1;
		}
		Changed = true;
    }

	protected override string SaveToXml() => DefinitionFor(UsesRemaining);

	internal string DefinitionFor(int remaining) => new XElement("Definition",
		new XElement("UsesRemaining", remaining), Medication?.Save(),
		NeedsReconciliation ? new XElement("Unverified") : null).ToString();

	internal bool MatchesSavedStock(Models.GameItemComponent row, int? expected = null) =>
		row.GameItemId == Parent.Id && row.GameItemComponentProtoId == Prototype.Id &&
		row.GameItemComponentProtoRevision == Prototype.RevisionNumber &&
		TryReadStock(row.Definition, out var count) &&
		(count == (expected ?? UsesRemaining) ||
		 expected is null && Changed && !RequiresExplicitSelection && _beforeNativeUse == count && count > UsesRemaining);

	internal void AcceptSavedBalance() => _beforeNativeUse = null;

    #region Constructors

    public TreatmentGameItemComponent(TreatmentGameItemComponentProto proto, IGameItem parent,
        bool temporary = false)
        : base(parent, proto, temporary)
    {
        _prototype = proto;
        UsesRemaining = _prototype.MaximumUses;
        NeedsReconciliation = RequiresExplicitSelection && MaximumUses < 1;
        Changed = true;
    }

    public TreatmentGameItemComponent(MudSharp.Models.GameItemComponent component,
        TreatmentGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
		NeedsReconciliation = !TryReadStock(component.Definition, out var count);
		UsesRemaining = NeedsReconciliation ? 0 : count;
        _noSave = false;
    }

	private bool TryReadStock(string definition, out int count)
	{
		count = 0;
		if (string.IsNullOrWhiteSpace(definition)) return false;
		XElement root;
		try
		{
			root = XElement.Parse(definition);
		}
		catch (System.Xml.XmlException)
		{
			return false;
		}

		return root.Element("Unverified") is null && !root.Elements("UsesRemaining").Skip(1).Any() &&
		       int.TryParse(root.Element("UsesRemaining")?.Value, out count) &&
		       TreatmentMedication.Read(root) == Medication &&
		       (MaximumUses > 0 ? count >= 0 && count <= MaximumUses : Medication is null && count == -1);
	}

    public TreatmentGameItemComponent(TreatmentGameItemComponent rhs, IGameItem newParent, bool temporary = false) :
        base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
        UsesRemaining = RequiresExplicitSelection ? 0 : rhs.UsesRemaining;
        NeedsReconciliation = rhs.NeedsReconciliation;
    }

    #endregion

    #region ITreatment Members

    public bool IsTreatmentType(TreatmentType type)
    {
        return UsesRemaining != 0 && _prototype.TreatmentTypes.Contains(type) && IsValidStock;
    }

    public void UseTreatment()
    {
		// Context-free callers (including older special procedures) cannot administer a linked use.
		if (RequiresExplicitSelection || UsesRemaining <= 0 || !IsValidStock) return;
		if (!Changed || !_beforeNativeUse.HasValue) _beforeNativeUse = UsesRemaining;
		UsesRemaining--;
		Changed = true;
		FinishUse();
    }

	// Adding a component to an existing item or a replacement cannot restock it.
	internal static void EmptyAddedMedication(IEnumerable<IGameItemComponent> components)
	{
		foreach (var treatment in components.OfType<TreatmentGameItemComponent>().Where(x => x.RequiresExplicitSelection))
			treatment.PublishBalance(0);
	}

	internal void PublishBalance(int remaining, bool persisted = false)
	{
		AcceptSavedBalance();
		UsesRemaining = remaining;
		if (!persisted) Changed = true;
	}

	internal void FinishUse()
	{
		if (UsesRemaining != 0 || Parent.Deleted || Parent.Destroyed) return;
		Parent.OutputHandler.Handle(new EmoteOutput(new Emote("@ have|has been completely used up!", Parent)));
		if (!Refillable && !Parent.GetItemTypes<ITreatment>().Any(x => x != this && x.UsesRemaining != 0))
		{
			Parent.InInventoryOf?.Take(Parent);
			Parent.Delete();
		}
	}

    public Difficulty GetTreatmentDifficulty(Difficulty baseDifficulty)
    {
		if (baseDifficulty == Difficulty.Impossible) return baseDifficulty;
		return baseDifficulty.StageDown(Math.Clamp(_prototype.DifficultyStages,
			-(int)Difficulty.Impossible, (int)Difficulty.Impossible));
    }

    public override bool HandleDieOrMorph(IGameItem newItem, IRoom location)
    {
        TreatmentGameItemComponent newItemTreatment = newItem?.GetItemType<TreatmentGameItemComponent>();
        if (newItemTreatment == null)
        {
            return false;
        }

		newItemTreatment.PublishBalance(RequiresExplicitSelection || newItemTreatment.RequiresExplicitSelection
			? 0
			: newItemTreatment.MaximumUses < 1 ? -1 : Math.Clamp(UsesRemaining, 0, newItemTreatment.MaximumUses));
        return false;
    }

    #endregion
}
