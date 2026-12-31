#nullable enable

using MudSharp.GameItems;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Merits.CharacterMerits;

namespace MudSharp.Form.Material;

internal enum BeverageAction { Smell, Taste, Assess }

/// <summary>
/// Only use the descriptions that an author made perceptible. A substance with the same
/// sensory profile as its carrier cannot be distinguished by knowing its internal identity.
/// </summary>
internal static class BeverageAssessment
{
	internal static Difficulty DifficultyFor(BeverageAction action, int stages) =>
		(action == BeverageAction.Taste ? Difficulty.Easy : Difficulty.Normal).StageDown(Math.Clamp(stages, 0, 3));

	internal static Outcome Check(ICharacter actor, IGameItem vessel, BeverageAction action)
	{
		var stages = actor.Merits.OfType<LiquidSenseMerit>().Where(x => x.Applies(actor))
			.Select(x => x.Stages).DefaultIfEmpty(0).Max();
		var difficulty = DifficultyFor(action, stages);
		var world = actor.Gameworld;
		var trait = world.Traits.Get(world.GetStaticLong("BeverageAssessmentTrait"));
		var trained = trait is not null && actor.HasTrait(trait);
		var type = trained ? CheckType.GenericSkillCheck : CheckType.GenericSpotCheck;
		// Repeatedly smelling the same cup is not a source of skill gains.
		using var scope = new CheckImprovementScope(actor, type);
		var check = world.GetCheck(type);
		return trained
			? check.Check(actor, difficulty, trait, vessel).Outcome
			: check.Check(actor, difficulty, vessel).Outcome;
	}

	private static (string Detail, string Hint) Descriptor(ILiquid liquid, bool taste) => taste
		? (liquid.TasteText?.Trim() ?? "", liquid.VagueTasteText?.Trim() ?? "")
		: (liquid.SmellText?.Trim() ?? "", liquid.VagueSmellText?.Trim() ?? "");

	internal static string Describe(IEnumerable<LiquidInstance> instances, BeverageAction action, Outcome result)
	{
		var taste = action == BeverageAction.Taste;
		var all = instances.Where(x => double.IsFinite(x.Amount) && x.Amount > 0).ToArray();
		var volume = all.Sum(x => x.Amount);
		var signals = all.Select(x => (Source: x, Text: Descriptor(x.Liquid, taste),
				Signal: x.Amount * (taste ? x.Liquid.TasteIntensity : x.Liquid.SmellIntensity)))
			.Where(x => x.Signal > 0 && double.IsFinite(x.Signal) && x.Text != ("", ""))
			.GroupBy(x => x.Text)
			.Select(group => (Text: group.Key, Power: group.Sum(x => x.Signal), Parts: group.Select(x => x.Source).ToList()))
			.OrderByDescending(x => x.Power).ToList();

		// A trace in an otherwise neutral drink must meet an absolute floor too.
		var scale = Math.Max(volume, signals.Sum(x => x.Power));
		var threshold = result switch
		{
			Outcome.MajorPass => taste ? 0.0025 : 0.005,
			Outcome.Pass => taste ? 0.01 : 0.02,
			Outcome.MinorPass => taste ? 0.025 : 0.04,
			_ => 0.05
		};
		var lines = new List<string>();
		var detected = new List<LiquidInstance>();
		foreach (var (text, power, parts) in signals)
		{
			var share = power / scale;
			if (share < threshold) continue;
			var description = share >= 0.2 && text.Detail.Length > 0 ? text.Detail : text.Hint;
			if (description.Length == 0) continue;
			detected.AddRange(parts);
			if (share < 0.05)
			{
				lines.Add(taste ? "You pick out a faint aftertaste." : "You catch a faint underlying scent.");
				lines.Add(description.Fullstop());
			}
			else if (!taste)
			{
				// The normal drink path already describes dominant flavours when tasting.
				lines.Add(description.Fullstop());
			}
		}

		if (action == BeverageAction.Assess && result >= Outcome.MinorPass && detected.Count > 0)
		{
			var strength = detected.Sum(x => x.Amount * x.Liquid.AlcoholLitresPerLitre) / volume;
			if (strength > 0)
			{
				lines.Add(strength switch
				{
					< 0.03 => "You suspect there is a little alcohol in it.",
					< 0.08 => "The alcohol seems about as strong as in an ordinary beer.",
					< 0.18 => "You judge it to be about the strength of wine.",
					_ => "It strikes you as a particularly strong alcoholic drink."
				});
			}

			if (result >= Outcome.Pass)
			{
				var bland = all.Where(x => x.Liquid.WaterLitresPerLitre >= 0.98 &&
					x.Liquid.AlcoholLitresPerLitre <= 0 && x.Liquid.FoodSatiatedHoursPerLitre <= 0 &&
					x.Liquid.SmellIntensity <= 1).Sum(x => x.Amount);
				if (bland >= volume * 0.2 && detected.Any(x => x.Liquid.SmellIntensity > 1))
					lines.Add("The aroma seems thin. It may have been watered down.");

				var age = detected.Where(x => Descriptor(x.OriginLiquid, false) != Descriptor(x.Liquid, false))
					.Select(x => x.FreshnessStage).DefaultIfEmpty(LiquidFreshnessStage.Fresh).Max();
				if (age == LiquidFreshnessStage.Spoiled) lines.Add("It smells as though it may have gone off.");
				else if (age == LiquidFreshnessStage.Stale) lines.Add("You suspect it is past its best.");
			}
		}

		if (lines.Count == 0 || action == BeverageAction.Assess && result < Outcome.MinorPass)
			lines.Add("You cannot make out anything further.");
		lines.Add("Your senses cannot establish whether it is safe to drink.");
		return string.Join(Environment.NewLine, lines);
	}
}
