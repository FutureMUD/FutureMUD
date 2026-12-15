#nullable enable

using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Form.Material;
using MudSharp.RPG.Merits.CharacterMerits;
using MudSharp.RPG.Merits.Interfaces;

namespace MudSharp.RPG.Merits;

internal static class PhysiologyMeritEffects
{
	internal static void SettleBeforeMeritChange(IFuturemud world, IMerit merit)
	{
		if (merit is IExposureResistanceMerit ||
		    merit is ComboMerit combo && combo.CharacterMerits.OfType<IExposureResistanceMerit>().Any())
			EnvironmentalExposureService.SettleExisting(world);
	}

	internal static double ExposureResistance(IBody body, ExposureDamageContext context, bool dryRun)
	{
		var actor = body.Actor;
		if (actor is null) return 1.0;

		// Use the affected form's intrinsic merits, never those of another active body.
		var merits = (actor.ExplicitMerits ?? Enumerable.Empty<IMerit>())
			.Concat(body.Merits ?? Enumerable.Empty<IMerit>())
			.OfType<IExposureResistanceMerit>()
			.Where(x => x.Routes.HasFlag(context.Route) && (x.Category == "*" || x.Category.EqualTo(context.Category)))
			.DistinctBy(x => x.Id)
			.ToArray(); // An applicability prog can change grants. Re-evaluate them on the next patch.
		var multiplier = 1.0;
		foreach (var merit in merits)
		{
			var condition = merit.ParentMerit ?? merit;
			if (condition.ApplicabilityProg is not null && condition.ApplicabilityProg != body.Gameworld.AlwaysTrueProg)
			{
				if (dryRun) continue;
				var applies = actor is MudSharp.Character.Character runtime
					? runtime.EvaluateMeritsForBody(body, () => merit.Applies(actor))
					: merit.Applies(actor);
				if (!applies) continue;
			}

			multiplier = Math.Clamp(multiplier * merit.Multiplier, 0.0, 100.0);
		}

		return multiplier;
	}

	internal static double StaminaCapacity(double baseline, ICharacter actor, IBody? body = null)
	{
		if (body is not null && actor is MudSharp.Character.Character runtime && !ReferenceEquals(actor.Body, body))
			return runtime.EvaluateMeritsForBody(body, () => StaminaCapacity(baseline, actor, body));
		var effective = body is null ? actor.Merits :
			(actor.ExplicitMerits ?? Enumerable.Empty<IMerit>()).Concat(body.Merits ?? Enumerable.Empty<IMerit>());
		effective ??= Enumerable.Empty<IMerit>();
		var modifiers = effective.DistinctBy(x => x.Id).OfType<IStaminaCapacityMerit>()
			.Where(x => x.Applies(actor)).ToArray();
		var bonus = modifiers.Where(x => double.IsFinite(x.StaminaBonus)).Sum(x => x.StaminaBonus);
		var multiplier = modifiers.Where(x => double.IsFinite(x.StaminaMultiplier) && x.StaminaMultiplier >= 0)
			.Aggregate(1.0, (value, merit) => value * merit.StaminaMultiplier);
		var result = (baseline + bonus) * multiplier;
		return double.IsFinite(result) ? Math.Max(0, result) : Math.Max(0, baseline);
	}
}
