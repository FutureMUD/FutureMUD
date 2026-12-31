#nullable enable

using MudSharp.GameItems;

namespace MudSharp.Work.Crafts;

/// <summary>A single weighted contribution per tool requirement, even when the worker changes tools.</summary>
internal sealed class CraftToolQuality
{
	private sealed record Sample(int Phase, double Ticks, double QualityTicks);

	private readonly Dictionary<ICraftTool, Sample> _samples = new();
	internal Dictionary<ICraftTool, (ItemQuality Quality, double Weight)> Grades { get; } = new();

	internal void Record(ICraftTool tool, int phase, ItemQuality grade, TimeSpan duration)
	{
		if (duration <= TimeSpan.Zero || tool.ToolQualityWeight <= 0.0)
		{
			return;
		}

		_samples.TryGetValue(tool, out var previous);
		if (previous is not null && phase <= previous.Phase)
		{
			return;
		}

		var sample = new Sample(phase, (previous?.Ticks ?? 0) + duration.Ticks,
			(previous?.QualityTicks ?? 0) + (double)grade * duration.Ticks);
		Set(tool, sample);
	}

	private void Set(ICraftTool tool, Sample sample)
	{
		_samples[tool] = sample;
		Grades[tool] = ((ItemQuality)(int)(sample.QualityTicks / sample.Ticks), tool.ToolQualityWeight);
	}

	internal IEnumerable<XElement> Save() => _samples.Select(x =>
		new XElement("ToolQuality", new XAttribute("id", x.Key.Id),
			new XAttribute("phase", x.Value.Phase), new XAttribute("ticks", x.Value.Ticks),
			new XAttribute("qualityTicks", x.Value.QualityTicks)));

	internal void Load(IEnumerable<XElement> elements, IEnumerable<ICraftTool> tools)
	{
		foreach (var entry in elements)
		{
			var tool = tools.FirstOrDefault(x => x.Id == (long?)entry.Attribute("id"));
			var ticks = (double?)entry.Attribute("ticks") ?? 0;
			var qualityTicks = (double?)entry.Attribute("qualityTicks") ?? -1;
			var phase = (int?)entry.Attribute("phase") ?? 0;
			if (tool is null || phase < 1 || !double.IsFinite(ticks) || ticks <= 0 ||
			    !double.IsFinite(qualityTicks) || qualityTicks < 0 || qualityTicks > ticks * (int)ItemQuality.Legendary)
			{
				continue;
			}

			Set(tool, new Sample(phase, ticks, qualityTicks));
		}
	}
}
