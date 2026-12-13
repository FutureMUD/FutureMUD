#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Economy.Currency;
using MudSharp.RPG.Law;

namespace MudSharp.Effects.Concrete;

public sealed class BailRefundDue : Effect, IScoreAddendumEffect
{
	public static void InitialiseEffectType() =>
		RegisterFactory("BailRefundDue", (xml, owner) => new BailRefundDue(xml, owner));

	public BailRefundDue(ICharacter owner, ILegalAuthority authority, ICurrency currency, decimal amount,
		IReadOnlyDictionary<long, decimal>? caseAmounts = null) : base(owner)
	{
		AuthorityId = authority.Id;
		CurrencyId = currency.Id;
		Amount = amount;
		SettlementId = BitConverter.ToInt64(Guid.NewGuid().ToByteArray(), 0) & long.MaxValue;
		CaseAmounts = caseAmounts?.ToDictionary() ?? new Dictionary<long, decimal>();
	}

	private BailRefundDue(XElement xml, IPerceivable owner) : base(xml, owner)
	{
		var data = xml.Element("Effect")!;
		AuthorityId = (long)data.Element("Authority")!;
		CurrencyId = (long)data.Element("Currency")!;
		Amount = (decimal)data.Element("Amount")!;
		SettlementId = (long?)data.Element("SettlementId") ?? AuthorityId;
		CaseAmounts = data.Element("Cases")?.Elements("Case")
			.ToDictionary(x => (long)x.Attribute("id")!, x => (decimal)x.Attribute("amount")!) ?? new Dictionary<long, decimal>();
	}

	public long AuthorityId { get; }
	public long CurrencyId { get; }
	public decimal Amount { get; }
	public long SettlementId { get; }
	public IReadOnlyDictionary<long, decimal> CaseAmounts { get; }
	public override bool SavingEffect => true;
	protected override string SpecificEffectType => "BailRefundDue";
	protected override XElement SaveDefinition() => new("Effect", new XElement("Authority", AuthorityId),
		new XElement("Currency", CurrencyId), new XElement("Amount", Amount), new XElement("SettlementId", SettlementId),
		new XElement("Cases", CaseAmounts.Select(x => new XElement("Case", new XAttribute("id", x.Key), new XAttribute("amount", x.Value)))));
	public bool ShowInScore => true;
	public bool ShowInHealth => false;
	public string ScoreAddendum => $"You have a bail refund to collect with returnbail claim at the prison desk of {Gameworld.LegalAuthorities.Get(AuthorityId)?.Name}.";
	public override string Describe(IPerceiver voyeur) => ScoreAddendum;
}
