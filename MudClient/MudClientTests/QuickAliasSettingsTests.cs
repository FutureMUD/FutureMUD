using System.Text.Json;
using MudClientBlazor.Services;

namespace MudClientTests;

public class QuickAliasSettingsTests
{
	[Fact]
	public void CreateDefault_AddsLoginAndConfiguredAliases()
	{
		var settings = QuickAliasSettings.CreateDefault();

		Assert.False(string.IsNullOrWhiteSpace(settings.Login.Label));
		Assert.Equal(QuickAliasSettings.AliasCount, settings.Aliases.Count);
		Assert.All(settings.Aliases, item => Assert.False(string.IsNullOrWhiteSpace(item.Label)));
		Assert.Distinct(settings.Aliases.Select(item => item.Label));
	}

	[Fact]
	public void Normalize_PreservesSavedValuesAndAddsMissingAliases()
	{
		var saved = new QuickAliasSettings
		{
			Login = new LoginAliasSettings
			{
				InitialCommand = "connect",
				Username = "tester",
				Password = "secret"
			},
			Aliases =
			[
				new QuickAliasBinding
				{
					Id = "alias-3",
					Label = "Heal",
					Command = "cast heal self",
					IsEnabled = true
				}
			]
		};

		var normalized = QuickAliasSettings.Normalize(saved);

		Assert.Equal("connect", normalized.Login.InitialCommand);
		Assert.Equal("tester", normalized.Login.Username);
		Assert.Equal("secret", normalized.Login.Password);
		Assert.Equal(QuickAliasSettings.AliasCount, normalized.Aliases.Count);

		var alias = normalized.Aliases.Single(item => item.Id == "alias-3");
		Assert.Equal("Heal", alias.Label);
		Assert.Equal("cast heal self", alias.Command);
		Assert.Distinct(normalized.Aliases.Select(item => item.Id));
		Assert.Contains(normalized.Aliases, item => item.Id == $"alias-{QuickAliasSettings.AliasCount}");
	}

	[Fact]
	public void CreatePersistentCopy_RemovesLoginPasswordFromLocalStoragePayload()
	{
		var settings = QuickAliasSettings.CreateDefault();
		settings.Login.Password = "secret";

		var json = JsonSerializer.Serialize(
			QuickAliasSettings.CreatePersistentCopy(settings),
			new JsonSerializerOptions(JsonSerializerDefaults.Web));

		Assert.DoesNotContain("secret", json);
		Assert.DoesNotContain("\"password\"", json, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public void PasswordManagerChoiceSurvivesReloadButThePasswordDoesNot()
	{
		var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
		var settings = QuickAliasSettings.CreateDefault();
		settings.Login.Username = "tester";
		settings.Login.UsePasswordManager = true;
		settings.Login.Password = "secret";
		var json = JsonSerializer.Serialize(settings.Clone(), options);
		Assert.DoesNotContain("secret", json);

		var loaded = QuickAliasSettings.Normalize(JsonSerializer.Deserialize<QuickAliasSettings>(json, options));
		Assert.True(loaded.Login.UsePasswordManager);
		Assert.Equal("tester", loaded.Login.Username);
		Assert.Empty(loaded.Login.Password);
		Assert.False(loaded.Login.HadLegacyPassword);
	}

	[Fact]
	public void LegacyPasswordIsFlaggedForRemovalWithoutBeingLoaded()
	{
		var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
		var settings = JsonSerializer.Deserialize<QuickAliasSettings>(
			"""{"login":{"Password":"secret","username":"tester"}}""", options)!;
		Assert.True(settings.Login.HadLegacyPassword);
		Assert.Empty(settings.Login.Password);
		Assert.False(settings.Login.UsePasswordManager);
		Assert.Equal("tester", settings.Login.Username);
		Assert.DoesNotContain("secret", JsonSerializer.Serialize(settings, options));
	}

	[Theory]
	[InlineData("\nPlease enter your password: ", true)]
	[InlineData("\r\n\u001b[1z\u001b[33mPlease enter your password: \u001b[0m", true)]
	[InlineData("Please enter your account name: ", false)]
	[InlineData("Someone says Please enter your password: ", false)]
	[InlineData("Please enter your password: \r\nMenu", false)]
	public void PasswordPromptRequiresTheWholeLoginRecord(string record, bool expected)
	{
		Assert.Equal(expected, AnsiMxpParser.IsLoginPasswordPrompt(record));
	}

	[Theory]
	[InlineData("l", "name", " first; second ", false)]
	[InlineData("l", "name", "secret\nsay more", true)]
	[InlineData("l", "name\rnext", "secret", true)]
	[InlineData("l\0", "name", "secret", true)]
	public void LoginFieldsMustEachFitOneLine(string initialCommand, string username, string password, bool invalid)
	{
		var login = new LoginAliasSettings { InitialCommand = initialCommand, Username = username, Password = password };
		Assert.Equal(invalid, login.HasLineBreaks());
	}

	[Fact]
	public void LoginCommandSequence_KeepsPasswordAfterInitialCommand()
	{
		var login = new LoginAliasSettings
		{
			InitialCommand = "connect",
			Username = "tester",
			Password = "secret"
		};

		var steps = LoginAliasCommandSequence.Build(login);

		Assert.Collection(
			steps,
			step =>
			{
				Assert.Equal("connect", step.Command);
				Assert.True(step.EchoCommand);
				Assert.True(step.LogCommandText);
				Assert.True(step.AddToHistory);
				Assert.True(step.DelayAfterCommand);
			},
			step =>
			{
				Assert.Equal("tester", step.Command);
				Assert.True(step.EchoCommand);
				Assert.True(step.LogCommandText);
				Assert.True(step.AddToHistory);
				Assert.True(step.DelayAfterCommand);
			},
			step =>
			{
				Assert.Equal("secret", step.Command);
				Assert.True(step.IsPassword);
				Assert.DoesNotContain("secret", step.ToString());
				Assert.False(step.EchoCommand);
				Assert.False(step.LogCommandText);
				Assert.False(step.AddToHistory);
				Assert.False(step.DelayAfterCommand);
			});
	}

	[Fact]
	public void LoginCommandSequence_SkipsBlankPromptStepsButPreservesPassword()
	{
		var login = new LoginAliasSettings
		{
			InitialCommand = " ",
			Username = "\t",
			Password = " secret "
		};

		var step = Assert.Single(LoginAliasCommandSequence.Build(login));
		Assert.Equal(" secret ", step.Command);
		Assert.False(step.EchoCommand);
		Assert.False(step.LogCommandText);
		Assert.False(step.AddToHistory);
		Assert.False(step.DelayAfterCommand);
	}
}
