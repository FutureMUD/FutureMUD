#nullable enable

using MudSharp.Economy.Currency;
using MudSharp.RPG.Law;

namespace MudSharp.Effects.Concrete;

public sealed class BailRefundDue : Effect, IScoreAddendumEffect
{
	public static void InitialiseEffectType() =>
		RegisterFactory("BailRefundDue", (xml, owner) => new BailRefundDue(xml, owner));

	public BailRefundDue(ICharacter owner, ILegalAuthority authority, ICurrency currency, decimal amount) : base(owner)
	{
		AuthorityId = authority.Id;
		CurrencyId = currency.Id;
		Amount = amount;
	}

	private BailRefundDue(XElement xml, IPerceivable owner) : base(xml, owner)
	{
		var data = xml.Element("Effect")!;
		AuthorityId = (long)data.Element("Authority")!;
		CurrencyId = (long)data.Element("Currency")!;
		Amount = (decimal)data.Element("Amount")!;
	}

	public long AuthorityId { get; }
	public long CurrencyId { get; }
	public decimal Amount { get; }
	public override bool SavingEffect => true;
	protected override string SpecificEffectType => "BailRefundDue";
	protected override XElement SaveDefinition() => new("Effect", new XElement("Authority", AuthorityId),
		new XElement("Currency", CurrencyId), new XElement("Amount", Amount));
	public bool ShowInScore => true;
	public bool ShowInHealth => false;
	public string ScoreAddendum => $"You have a bail refund to collect with returnbail claim at the prison desk of {Gameworld.LegalAuthorities.Get(AuthorityId)?.Name}.";
	public override string Describe(IPerceiver voyeur) => ScoreAddendum;
}
