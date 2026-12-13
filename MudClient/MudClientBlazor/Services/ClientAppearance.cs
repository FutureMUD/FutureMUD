namespace MudClientBlazor.Services;

public sealed record ColourProfile(string Name, string Background, string Surface, string Accent, string Text)
{
	public static IReadOnlyList<ColourProfile> Presets { get; } =
	[
		new("Harbour", "#0b141c", "#152532", "#72dfc6", "#e1edf3"),
		new("Aurora", "#0b0d19", "#191b31", "#61f4d4", "#edeafa"),
		new("Ember", "#181110", "#30201c", "#ffbb78", "#ffead8"),
		new("Gilt", "#120e10", "#27191c", "#f3c078", "#f5e8d5"),
		new("Moonlight", "#0f1119", "#202338", "#b5baff", "#eff0ff"),
		new("Contrast", "#000000", "#151515", "#ffe45c", "#ffffff")
	];

	public static ColourProfile Find(string? name) =>
		Presets.FirstOrDefault(profile => profile.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? Presets[0];

	public static string Hex(string? value, string fallback = "") =>
		value is { Length: 7 } && value[0] == '#' && value.Skip(1).All(char.IsAsciiHexDigit) ? value : fallback;

	public string Style
	{
		get
		{
			var colour = Convert.ToInt32(Accent[1..], 16);
			var luminance = .2126 * Linear(colour >> 16) + .7152 * Linear((colour >> 8) & 255) + .0722 * Linear(colour & 255);
			var ink = luminance > .179 ? "#000000" : "#ffffff";
			var label = luminance > .179 ? Accent : $"color-mix(in srgb, {Accent}, white 65%)";
			return $"--page-bg:{Background};--panel-bg:{Surface};--accent:{Accent};--accent-contrast:{ink};--accent-label:{label};--text-main:{Text};";
		}
	}

	private static double Linear(int channel)
	{
		var component = channel / 255.0;
		return component <= .04045 ? component / 12.92 : Math.Pow((component + .055) / 1.055, 2.4);
	}
}

// Empty preferences inherit the current deployment, including after an operator changes its branding.
public sealed class ClientAppearance
{
	public string Profile { get; set; } = "";
	public string Accent { get; set; } = "";
	public string Title { get; set; } = "";
	public string Tagline { get; set; } = "";
	public string TitleStyle { get; set; } = "";
	public int? BannerPosition { get; set; }
	public string Banner { get; set; } = "";
	public string Icon { get; set; } = "";
	public bool? FitBanner { get; set; }
	public bool HideArtwork { get; set; }

	public ClientAppearance Clone() => (ClientAppearance)MemberwiseClone();

	public ClientAppearance Normalize() => new()
	{
		Profile = ColourProfile.Presets.Any(p => p.Name == Profile) ? Profile : "",
		Accent = ColourProfile.Hex(Accent),
		Title = ClientBrandingOptions.NormalizeText(Title, "", 100),
		Tagline = ClientBrandingOptions.NormalizeText(Tagline, "", 120),
		TitleStyle = TitleStyle is "Sans" or "Serif" ? TitleStyle : "",
		BannerPosition = ClientBrandingOptions.NormalizePosition(BannerPosition),
		Banner = LocalImage(Banner),
		Icon = LocalImage(Icon),
		FitBanner = FitBanner,
		HideArtwork = HideArtwork
	};

	private static string LocalImage(string? value) =>
		value is { Length: <= 1000000 } && (value.StartsWith("data:image/webp;base64,", StringComparison.Ordinal) ||
			value.StartsWith("data:image/png;base64,", StringComparison.Ordinal)) ? value : "";

	public ColourProfile Resolve(ClientBrandingOptions site)
	{
		var profile = Profile.Length == 0 ? site.Colours : ColourProfile.Find(Profile);
		return profile with { Accent = ColourProfile.Hex(Accent, profile.Accent) };
	}
}
