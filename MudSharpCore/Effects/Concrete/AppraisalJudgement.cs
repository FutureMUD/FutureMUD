#nullable enable
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

/// <summary>Retains the outcome and the position of the estimate within its confidence band.</summary>
public sealed class AppraisalJudgement : Effect
{
	internal string Sample { get; }
	internal Outcome Result { get; }
	internal decimal Skew { get; }
	internal DateTime Until { get; }

	internal AppraisalJudgement(ICharacter owner, string sample, Outcome result, decimal skew, DateTime until) : base(owner)
	{
		Sample = sample;
		Result = result;
		Skew = skew;
		Until = until;
	}

	private AppraisalJudgement(XElement root, IPerceivable owner) : base(root, owner)
	{
		var data = root.Element("Assessment")!;
		Sample = (string)data.Attribute("Sample")!;
		Result = (Outcome)(int)data.Attribute("Outcome")!;
		Skew = (decimal)data.Attribute("Skew")!;
		Until = (DateTime)data.Attribute("Until")!;
	}

	public static void InitialiseEffectType() => RegisterFactory("AppraisalJudgement", (root, owner) => new AppraisalJudgement(root, owner));
	protected override string SpecificEffectType => "AppraisalJudgement";
	public override bool SavingEffect => true;
	protected override XElement SaveDefinition() => new("Assessment",
		new XAttribute("Sample", Sample), new XAttribute("Outcome", (int)Result),
		new XAttribute("Skew", Skew), new XAttribute("Until", Until));
	public override string Describe(IPerceiver voyeur) => "Remembers a commercial assessment.";
}
