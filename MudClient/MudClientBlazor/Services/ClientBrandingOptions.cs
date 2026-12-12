using Microsoft.Extensions.Configuration;

namespace MudClientBlazor.Services;

public sealed class ClientBrandingOptions
{
	public const string DefaultTitle = "FutureMUD Web Client";
	public const string DefaultIconUrl = "terminal.svg";
	public const string DefaultAboutText = "A browser-based ANSI, Telnet, and MXP client for FutureMUD.";

	public bool FitBanner { get; set; }
	public int? BannerPosition { get; set; }
	public string TitleStyle { get; set; } = "Sans";
	public string BannerUrl { get; set; } = "";
	public string Tagline { get; set; } = "";
	public ColourProfile Colours { get; set; } = ColourProfile.Presets[0];
	public string Title { get; set; } = DefaultTitle;
	public string IconUrl { get; set; } = DefaultIconUrl;
	public string AboutText { get; set; } = DefaultAboutText;

	public static ClientBrandingOptions FromConfiguration(IConfiguration configuration)
	{
		ArgumentNullException.ThrowIfNull(configuration);

		var profile = ColourProfile.Find(configuration["ClientBranding:Profile"]);
		return Normalize(new ClientBrandingOptions
		{
			FitBanner = bool.TryParse(configuration["ClientBranding:FitBanner"], out var fit) && fit,
			BannerPosition = int.TryParse(configuration["ClientBranding:BannerPosition"], out var position) ? position : null,
			TitleStyle = configuration["ClientBranding:TitleStyle"] ?? "Sans",
			BannerUrl = configuration["ClientBranding:BannerUrl"] ?? "",
			Tagline = configuration["ClientBranding:Tagline"] ?? "",
			Colours = profile with
			{
				Background = configuration["ClientBranding:Background"] ?? profile.Background,
				Surface = configuration["ClientBranding:Surface"] ?? profile.Surface,
				Accent = configuration["ClientBranding:Accent"] ?? profile.Accent,
				Text = configuration["ClientBranding:Text"] ?? profile.Text
			},
			Title = configuration["ClientBranding:Title"] ?? DefaultTitle,
			IconUrl = configuration["ClientBranding:IconUrl"] ?? DefaultIconUrl,
			AboutText = configuration["ClientBranding:AboutText"] ?? DefaultAboutText
		});
	}

	public static ClientBrandingOptions Normalize(ClientBrandingOptions? options)
	{
		var defaults = new ClientBrandingOptions();
		if (options == null)
		{
			return defaults;
		}

		return new ClientBrandingOptions
		{
			FitBanner = options.FitBanner,
			BannerPosition = NormalizePosition(options.BannerPosition),
			TitleStyle = string.Equals(options.TitleStyle, "Serif", StringComparison.OrdinalIgnoreCase) ? "Serif" : "Sans",
			BannerUrl = IsSafeRelativeAssetUrl(options.BannerUrl) ? options.BannerUrl.Trim() : "",
			Tagline = NormalizeText(options.Tagline, "", 120),
			Colours = NormalizeColours(options.Colours),
			Title = NormalizeText(options.Title, defaults.Title, 100),
			IconUrl = IsSafeRelativeAssetUrl(options.IconUrl) ? options.IconUrl.Trim() : defaults.IconUrl,
			AboutText = NormalizeText(options.AboutText, defaults.AboutText, 500)
		};
	}

	private static ColourProfile NormalizeColours(ColourProfile colours)
	{
		var fallback = ColourProfile.Find(colours.Name);
		return fallback with
		{
			Background = ColourProfile.Hex(colours.Background, fallback.Background),
			Surface = ColourProfile.Hex(colours.Surface, fallback.Surface),
			Accent = ColourProfile.Hex(colours.Accent, fallback.Accent),
			Text = ColourProfile.Hex(colours.Text, fallback.Text)
		};
	}

	internal static int? NormalizePosition(int? position) => position is >= 0 and <= 100 ? position : null;

	internal static string NormalizeText(string? text, string fallback, int maximumLength)
	{
		var normalized = text?.Trim();
		if (string.IsNullOrWhiteSpace(normalized))
		{
			return fallback;
		}

		return normalized.Length <= maximumLength ? normalized : normalized[..maximumLength];
	}

	private static bool IsSafeRelativeAssetUrl(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return false;
		}

		var normalized = Uri.UnescapeDataString(url.Trim());
		if (normalized.StartsWith("//", StringComparison.Ordinal) ||
		    normalized.Contains('\\') ||
		    normalized.Any(char.IsControl) ||
		    !Uri.TryCreate(normalized, UriKind.Relative, out _))
		{
			return false;
		}

		var path = normalized.Split(['?', '#'], 2)[0];
		return !string.IsNullOrWhiteSpace(path) && !path.Split('/', StringSplitOptions.RemoveEmptyEntries)
			.Any(segment => segment is "." or "..");
	}
}
