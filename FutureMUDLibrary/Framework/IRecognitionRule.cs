#nullable enable

using System.Collections.Generic;
using System.Linq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Form.Material;
using MudSharp.GameItems;

namespace MudSharp.Framework;

/// <summary>Optional observer-specific wording and craft input classification. Never changes physical identity.</summary>
public interface IRecognitionRule
{
	bool Recognises(IPerceiver? viewer);
	string? Short { get; }
	string? Long { get; }
	string? Full { get; }
	IReadOnlyList<ITag> AddedTags { get; }
	IReadOnlyList<ITag> RemovedTags { get; }
}

public static class RecognitionExtensions
{
	// Inventory and some handling messages use the body as their perceiver.
	public static ICharacter? RecognitionObserver(this IPerceiver? viewer) =>
		viewer as ICharacter ?? (viewer as IBody)?.Actor;

	public static string ShortFor(this IGameItemProto proto, ICharacter viewer)
	{
		if (proto.Recognition is { Short: { } text } rule && rule.Recognises(viewer)) return text;
		return proto.ExtraDescriptions
			.FirstOrDefault(x => !string.IsNullOrEmpty(x.ShortDescription) && x.Prog?.Execute<bool?>(viewer) == true)
			.ShortDescription ?? proto.ShortDescription;
	}

	/// <summary>Preview only definition-level text, without loading a sample or running item on-load hooks.</summary>
	public static string VisibleShort(this IGameItemProto proto, IPerceiver? viewer)
	{
		var text = (viewer.RecognitionObserver() is { } actor ? proto.ShortFor(actor) : proto.ShortDescription)
			.SubstituteANSIColour();
		text = viewer is null
			? text.SubstitutePublicRoomDetails()
			: text.SubstituteCheckTrait(viewer, viewer.Gameworld)
				.SubstituteWrittenLanguage(viewer, viewer.Gameworld);
		if (proto.Material is { } solid)
		{
			if (text.Contains("@material")) text = text.Replace("@material", solid.VisibleName(viewer));
			if (text.Contains("@matdesc")) text = text.Replace("@matdesc", solid.VisibleDescription(viewer));
		}

		return text.RawText();
	}

	public static string VisibleName(this IMaterial material, IPerceiver? viewer) =>
		material.Recognition is not { } rule ? material.Name :
			rule.Recognises(viewer) ? rule.Short ?? material.Name : material.MaterialDescription;

	public static string VisibleDescription(this IMaterial material, IPerceiver? viewer) =>
		material.Recognition is { } rule && rule.Recognises(viewer)
			? rule.Short ?? material.Name
			: material.MaterialDescription;

	public static bool IsCraftTag(this IGameItem item, IPerceiver? viewer, ITag tag) =>
		Matches(item, item.Prototype?.Recognition, viewer, tag);

	public static bool IsCraftTag(this IMaterial material, IPerceiver? viewer, ITag tag) =>
		Matches(material, material.Recognition, viewer, tag);

	private static bool Matches(IHaveTags source, IRecognitionRule? rule, IPerceiver? viewer, ITag tag)
	{
		// Item inputs historically test their tag collection directly. Material inputs use IsA.
		bool OriginalMatch() => source is IGameItem ? source.Tags.Any(x => x.IsA(tag)) : source.IsA(tag);
		if (tag is null || rule is null || !rule.Recognises(viewer)) return OriginalMatch();
		if (rule.AddedTags.Any(x => x.IsA(tag))) return true;

		// Remove whole branches before asking about parents. Other siblings can still satisfy a parent.
		var removed = rule.RemovedTags;
		return removed.Count == 0
			? OriginalMatch()
			: source.Tags.Any(x => !removed.Any(x.IsA) && x.IsA(tag));
	}
}
