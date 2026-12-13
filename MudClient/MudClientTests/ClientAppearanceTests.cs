using System.Text.Json;
using Microsoft.Extensions.Configuration;
using MudClientBlazor.Services;

namespace MudClientTests;

public class ClientAppearanceTests
{
	[Fact]
	public void Deployment_DefaultsAndOverridesAreIndependent()
	{
		var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
		{
			["ClientBranding:Profile"] = "aurora",
			["ClientBranding:FitBanner"] = "true",
			["ClientBranding:Accent"] = "#63f5d3",
			["ClientBranding:Surface"] = "red;background:url(other)",
			["ClientBranding:BannerUrl"] = "custom/harbour.jpg",
			["ClientBranding:Tagline"] = "  West Quay  "
		}).Build();

		var site = ClientBrandingOptions.FromConfiguration(configuration);
		Assert.Equal("custom/harbour.jpg", site.BannerUrl);
		Assert.Equal("West Quay", site.Tagline);
		Assert.True(site.FitBanner);
		Assert.Equal(ColourProfile.Find("Aurora") with { Accent = "#63f5d3" }, site.Colours);
		Assert.Equal(site.Colours, ClientSettings.Normalize(new()).Appearance.Resolve(site));
		Assert.Equal(ColourProfile.Find("Ember"), new ClientAppearance { Profile = "Ember" }.Resolve(site));
	}

	[Theory]
	[InlineData("serif", "34", "Serif", 34)]
	[InlineData("Sans", "0", "Sans", 0)]
	[InlineData("Invalid", "100", "Sans", 100)]
	[InlineData(null, "-1", "Sans", null)]
	[InlineData(null, "101", "Sans", null)]
	[InlineData(null, "50%;color:red", "Sans", null)]
	public void Deployment_OnlyAcceptsKnownTypeAndBannerPositions(string? style, string? position, string expectedStyle, int? expectedPosition)
	{
		var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
		{
			["ClientBranding:TitleStyle"] = style,
			["ClientBranding:BannerPosition"] = position,
			["ClientBranding:Profile"] = "Gilt"
		}).Build();

		var site = ClientBrandingOptions.FromConfiguration(configuration);
		Assert.Equal(expectedStyle, site.TitleStyle);
		Assert.Equal(expectedPosition, site.BannerPosition);
		Assert.Equal("Gilt", site.Colours.Name);
	}

	[Fact]
	public void InvalidBrowserHeaderOptions_RevertToSiteDefaults()
	{
		var appearance = new ClientAppearance { TitleStyle = "unknown", BannerPosition = 101 }.Normalize();
		Assert.Empty(appearance.TitleStyle);
		Assert.Null(appearance.BannerPosition);
	}

	[Theory]
	[InlineData("../banner.png")]
	[InlineData("custom/%2e%2e/banner.jpg")]
	[InlineData("//example.com/banner.jpg")]
	[InlineData("https://example.com/banner.jpg")]
	[InlineData("data:image/png;base64,AAAA")]
	public void Deployment_RejectsNonLocalArtwork(string value)
	{
		Assert.Empty(ClientBrandingOptions.Normalize(new() { BannerUrl = value }).BannerUrl);
	}

	[Theory]
	[InlineData("{}")]
	[InlineData("""{"appearance":null}""")]
	[InlineData("""{"appearance":{"profile":"bad","accent":"#ffffff;display:none","banner":"https://example.com","icon":"data:image/svg+xml,bad"}}""")]
	public void SavedSettings_MissingOrInvalidOverridesInheritDeployment(string json)
	{
		var settings = ClientSettings.Normalize(JsonSerializer.Deserialize<ClientSettings>(json, JsonSerializerOptions.Web));
		var site = new ClientBrandingOptions { Colours = ColourProfile.Find("Moonlight") };
		Assert.Equal(site.Colours, settings.Appearance.Resolve(site));
		Assert.Null(settings.Appearance.FitBanner);
		Assert.Empty(settings.Appearance.Banner);
		Assert.Empty(settings.Appearance.Icon);
	}

	[Fact]
	public void Draft_IsolatedUntilSavedAndPersistsOnReload()
	{
		var current = ClientSettings.CreateDefault();
		var draft = current.Clone();
		draft.Appearance.Title = "  Harbour  ";
		draft.Appearance.Profile = "Aurora";
		draft.Appearance.Accent = "#011020";
		draft.Appearance.TitleStyle = "Serif";
		draft.Appearance.BannerPosition = 34;
		draft.Appearance.FitBanner = false;
		draft.Appearance.HideArtwork = true;
		draft.Appearance.Banner = "data:image/webp;base64,AAAA";
		Assert.Empty(current.Appearance.Title);
		Assert.False(current.Appearance.HideArtwork);

		var json = JsonSerializer.Serialize(draft, JsonSerializerOptions.Web);
		var saved = ClientSettings.Normalize(JsonSerializer.Deserialize<ClientSettings>(json, JsonSerializerOptions.Web));
		Assert.Equal("Harbour", saved.Appearance.Title);
		Assert.True(saved.Appearance.HideArtwork);
		Assert.False(saved.Appearance.FitBanner);
		Assert.Equal("Serif", saved.Appearance.TitleStyle);
		Assert.Equal(34, saved.Appearance.BannerPosition);
		Assert.Equal(draft.Appearance.Banner, saved.Appearance.Banner);
		var style = saved.Appearance.Resolve(new()).Style;
		Assert.Contains("--accent:#011020;", style);
		Assert.Contains("--accent-contrast:#ffffff;", style);
	}
}
