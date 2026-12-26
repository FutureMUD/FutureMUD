#nullable enable

namespace MudSharp.Effects.Concrete;

/// <summary>Marks a primary NPC whose ordinary re-entry is governed by a persisted character rule.</summary>
internal sealed class ScheduledNpcAbsence : Effect, IEffectSubtype
{
	public ScheduledNpcAbsence(IPerceivable owner, long ruleId) : base(owner)
	{
		RuleId = ruleId;
	}

	private ScheduledNpcAbsence(XElement xml, IPerceivable owner) : base(xml, owner)
	{
		long.TryParse(xml.Element("Element")?.Element("Rule")?.Value, out var ruleId);
		RuleId = ruleId;
	}

	public long RuleId { get; }
	public static void InitialiseEffectType() =>
		RegisterFactory("ScheduledNpcAbsence", (xml, owner) => new ScheduledNpcAbsence(xml, owner));

	protected override string SpecificEffectType => "ScheduledNpcAbsence";
	public override bool SavingEffect => true;
	protected override XElement SaveDefinition() => new("Element", new XElement("Rule", RuleId));
	public override string Describe(IPerceiver voyeur) =>
		$"Temporarily away under NPC attendance prog #{RuleId.ToString("N0", voyeur)}.";
}
