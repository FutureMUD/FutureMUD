using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.Effects.Concrete;

public class OnBail : Effect, IEffect, IScoreAddendumEffect
{
    #region Static Initialisation

    public static void InitialiseEffectType()
    {
        RegisterFactory("OnBail", (effect, owner) => new OnBail(effect, owner));
    }

    #endregion

    #region Constructors

    public OnBail(ICharacter owner, ILegalAuthority legalAuthority, MudDateTime returnDueDate, decimal? amountPosted = null) : base(owner, null)
    {
        LegalAuthority = legalAuthority;
        ReturnDueDate = returnDueDate;
        AmountPosted = amountPosted;
        CurrencyId = legalAuthority.Currency?.Id;
    }

    protected OnBail(XElement effect, IPerceivable owner) : base(effect, owner)
    {
        XElement root = effect.Element("Effect");
        LegalAuthority = Gameworld.LegalAuthorities.Get(long.Parse(root.Element("LegalAuthority").Value));
        AmountPosted = (decimal?)root.Element("AmountPosted");
        CurrencyId = (long?)root.Element("Currency");
        XElement returnDueDate = root.Element("ReturnDueDate") ?? root.Element("ArrestTime");
        ReturnDueDate = MudDateTime.FromStoredStringOrFallback(returnDueDate?.Value, Gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "Effect:OnBail", Owner?.Id, Owner?.Name, "ReturnDueDate");
    }

    #endregion

    public decimal? AmountPosted { get; }
    public long? CurrencyId { get; }
    public ILegalAuthority LegalAuthority { get; set; }
    public MudDateTime ReturnDueDate { get; set; }

    // Note: You can safely delete this entire region if your effect acts more like a flag and doesn't actually save any specific data on it (e.g. immwalk, admin telepathy, etc)

    #region Saving and Loading

    protected override XElement SaveDefinition()
    {
        return new XElement("Effect",
            new XElement("LegalAuthority", LegalAuthority.Id),
            AmountPosted.HasValue ? new XElement("AmountPosted", AmountPosted.Value) : null,
            CurrencyId.HasValue ? new XElement("Currency", CurrencyId.Value) : null,
            new XElement("ReturnDueDate", new XCData(ReturnDueDate.GetDateTimeString()))
        );
    }

    #endregion

    #region Overrides of Effect

    protected override string SpecificEffectType => "OnBail";

    public override string Describe(IPerceiver voyeur)
    {
        return
            $"On bail until {ReturnDueDate.ToString(TimeAndDate.Date.CalendarDisplayMode.Short, TimeAndDate.Time.TimeDisplayTypes.Short).ColourValue()}.";
    }

    public override bool SavingEffect => true;

    public override bool Applies(object target)
    {
        if (target is ILegalAuthority authority)
        {
            return base.Applies(target) && authority == LegalAuthority;
        }

        return base.Applies(target);
    }

    #endregion

    public bool ShowInScore => true;
    public bool ShowInHealth => false;

    public string ScoreAddendum =>
        $"You are on bail in the {LegalAuthority.Name.ColourName()} jurisdiction until {ReturnDueDate.ToString(TimeAndDate.Date.CalendarDisplayMode.Short, TimeAndDate.Time.TimeDisplayTypes.Short).ColourValue()}.";
}
