#nullable enable
using System;
using System.Linq;
using MudSharp.Effects;
using MudSharp.Framework;
using MudSharp.RPG.Checks;

namespace MudSharp.GameItems.Interfaces;

/// <summary>A claim about workmanship. Never use this in place of functional item quality.</summary>
public interface IFalseQuality : IEffect
{
	Guid Impression { get; }
	ItemQuality RepresentedQuality { get; }
	Difficulty DetectionDifficulty { get; }
	long CreatorId { get; }
	bool RecognisedBy(IPerceiver observer);
	IGameItemSkin? PresentationFor(IPerceiver observer);
}

public static class CommercialAppearance
{
	/// <summary>Returns what this observer knows, without rolling, teaching or mutating the item.</summary>
	public static ItemQuality ApparentQuality(this IGameItem item, IPerceiver observer)
	{
		var claim = item.EffectsOfType<IFalseQuality>().FirstOrDefault();
		return claim is not null && item.Gameworld.GetStaticBool("AppraisalEnabled") && !claim.RecognisedBy(observer)
			? claim.RepresentedQuality : item.Quality;
	}
}
