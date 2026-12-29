#nullable enable

using MudSharp.RPG.Checks;

namespace MudSharp.Economy;

internal static class CommercialChecks
{
	internal static double Skill(ICharacter actor, long traitId) =>
		actor.Gameworld.Traits.Get(traitId) is { } trait ? actor.TraitValue(trait) : 0;

	// One attempt per submitted version and examiner, or per reworked source line.
	// Older worlds without these optional checks retain a skill-based examination.
	internal static int Strength(ICharacter actor, long traitId, bool conceal)
	{
		var trait = actor.Gameworld.Traits.Get(traitId);
		if (trait is null || actor.TraitValue(trait) <= 0) return 0;
		var type = conceal ? CheckType.CommercialFalsification : CheckType.CommercialExamination;
		var check = actor.Gameworld.GetCheck(type);
		var skill = (int)actor.TraitValue(trait);
		if (check?.Type != type)
			return Math.Clamp(conceal ? skill / 2 + Random.Shared.Next(1, 41) : skill, 1, 100);

		var modifier = check.Check(actor, Difficulty.Normal, trait).Outcome switch
		{
			Outcome.MajorPass => 20,
			Outcome.Pass => 10,
			Outcome.MinorPass => 4,
			Outcome.MinorFail => -4,
			Outcome.Fail => -10,
			_ => -20
		};
		return Math.Clamp(skill + modifier, 1, 100);
	}
}
