#nullable enable
namespace MudSharp.RPG.Checks;

public static class CommercialAppraisalDefaults
{
	// Aptitude and relevant trade experience enter through CheckEvaluationContext.
	public const string Formula = "20 + 0.6 * variable";
}
