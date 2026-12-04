#nullable enable

using System.Globalization;
using CultureInfo = System.Globalization.CultureInfo;
using MudSharp.Body;

namespace MudSharp.Body.AnatomyPackages;

/// <summary>Canonical field encoding and safe conversion set for anatomy part capabilities.</summary>
public static class AnatomyPartCapabilities
{
	private static readonly BodypartTypeEnum[] ConvertibleTypes =
	[
		BodypartTypeEnum.Wear,
		BodypartTypeEnum.Wielding,
		BodypartTypeEnum.Grabbing,
		BodypartTypeEnum.GrabbingWielding
	];

	/// <summary>Normalizes an allowed enum ID or label to the invariant numeric enum ID used by package edits.</summary>
	public static string? Normalize(string? value) => TryNormalize(value, out var normalized) ? normalized : null;

	/// <summary>Reads an allowed numeric enum ID or label and returns its canonical invariant numeric encoding.</summary>
	public static bool TryNormalize(string? value, out string normalized)
	{
		normalized = string.Empty;
		if (string.IsNullOrWhiteSpace(value)) return false;
		BodypartTypeEnum type;
		if (int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
		{
			type = (BodypartTypeEnum)id;
		}
		else if (!Enum.TryParse(value.Trim(), true, out type))
		{
			return false;
		}

		if (!ConvertibleTypes.Contains(type)) return false;
		normalized = ((int)type).ToString(CultureInfo.InvariantCulture);
		return true;
	}
}
