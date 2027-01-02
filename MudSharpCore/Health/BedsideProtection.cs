#nullable enable

using MudSharp.Body;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;

namespace MudSharp.Health;

/// <summary>
/// Prepare the saving effect without scheduling it. The body row and the
/// treatment receipt must agree even if publication is interrupted.
/// </summary>
internal sealed record BedsideProtection(IEffect Effect, IBodypart Site, TimeSpan Duration, Action Publish)
{
	internal static BedsideProtection Antiseptic(IBody body, IBodypart site, TimeSpan duration)
	{
		var existing = body.EffectsOfType<IAntisepticTreatmentEffect>().FirstOrDefault(x => x.Bodypart == site);
		if (existing is not null)
			return new(existing, site, duration, () => body.Reschedule(existing, duration));

		var protection = new AntisepticProtection(body, site, null);
		return new(protection, site, duration, () => body.AddEffect(protection, duration));
	}

	internal static BedsideProtection AntiInflammatory(IBody body, IBodypart site, double multiplier, double flat,
		TimeSpan duration)
	{
		var existing = body.EffectsOfType<AntiInflammatoryTreatment>().FirstOrDefault(x => x.Bodypart == site);
		if (existing is not null)
		{
			multiplier = Math.Min(multiplier, existing.PainReductionMultiplier);
			flat = Math.Max(flat, existing.FlatPainReductionAmount);
			var remaining = body.ScheduledDuration(existing);
			if (remaining > duration) duration = remaining;
		}

		var protection = new AntiInflammatoryTreatment(body, site, multiplier, flat);
		return new(protection, site, duration,
			() => AntiInflammatoryTreatment.ApplyOrUpdate(body, site, multiplier, flat, duration));
	}

	internal bool Stage(Models.Body body)
	{
		// Merge only this site into the saved body. Other effects have their own
		// save cycles and must not run serialisation callbacks during this write.
		var effects = XElement.Parse(string.IsNullOrWhiteSpace(body.EffectData) ? "<Effects/>" : body.EffectData);
		if (effects.Name != "Effects") return false;
		var saved = Effect.SaveToXml(new Dictionary<IEffect, TimeSpan> { [Effect] = Duration });
		var matches = effects.Elements("Effect")
			.Where(x => (string?)x.Element("Type") == Effect.FrameworkItemType &&
			            x.Descendants("Bodypart").Any(part => (long?)part == Site.Id))
			.Take(2)
			.ToList();
		if (matches.Count > 1) return false;
		if (matches.Count == 1) matches[0].ReplaceWith(saved);
		else effects.Add(saved);
		body.EffectData = effects.ToString();
		return true;
	}
}
