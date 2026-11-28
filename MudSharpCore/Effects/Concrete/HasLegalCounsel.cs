
namespace MudSharp.Effects.Concrete;

public class HasLegalCounsel : Effect, IEffect
{
    #region Static Initialisation
    public static void InitialiseEffectType()
    {
        RegisterFactory("HasLegalCounsel", (effect, owner) => new HasLegalCounsel(effect, owner));
    }
    #endregion

    #region Constructors
    public HasLegalCounsel(ICharacter owner, ICharacter lawyer) : base(owner, null)
    {
        _lawyer = lawyer;
        _lawyerId = lawyer.Id;
    }

    protected HasLegalCounsel(XElement effect, IPerceivable owner) : base(effect, owner)
    {
        long.TryParse(effect.Element("Effect")?.Element("Lawyer")?.Value, out _lawyerId);
    }
    #endregion

    // Note: You can safely delete this entire region if your effect acts more like a flag and doesn't actually save any specific data on it (e.g. immwalk, admin telepathy, etc)
    #region Saving and Loading
    protected override XElement SaveDefinition()
    {
        return new XElement("Effect",
            new XElement("Lawyer", _lawyerId)
        );
    }
    #endregion

    #region Overrides of Effect
	public override IEnumerable<PhysicalEntityReference> PhysicalReferences =>
		[new PhysicalEntityReference(PhysicalEntityKind.Character, _lawyerId, "Lawyer")];

    protected override string SpecificEffectType => "HasLegalCounsel";

    public override string Describe(IPerceiver voyeur)
    {
        return "An undescribed effect of type HasLegalCounsel.";
    }

    public override bool SavingEffect => true;
    #endregion

#nullable enable
    private long _lawyerId;
    private ICharacter? _lawyer;

    public ICharacter? Lawyer => _lawyer ??= Gameworld.TryGetCharacter(_lawyerId, true);
}
