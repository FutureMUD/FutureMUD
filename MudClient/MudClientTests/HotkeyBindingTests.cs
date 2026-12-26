using MudClientBlazor.Services;

namespace MudClientTests;

public class HotkeyBindingTests
{
	[Fact]
	public void DefaultMap_ResolvesEnabledCommandsAndIgnoresUnboundKeys()
	{
		var settings = HotkeySettings.CreateDefault();
		var map = HotkeyBindingMap.Create(settings.Bindings);

		Assert.Contains(settings.Bindings, binding => binding.RequiresCommand);
		Assert.Contains(settings.Bindings, binding => !binding.RequiresCommand);
		foreach (var binding in settings.Bindings)
		{
			var found = map.TryGetCommand(binding.KeyCode, out var command);
			Assert.Equal(binding.IsEnabled && !string.IsNullOrWhiteSpace(binding.Command), found);
			Assert.Equal(found ? binding.Command : string.Empty, command);
		}
	}

	[Fact]
	public void Validate_AllowsDefaultNoOpNumpadButtons()
	{
		var settings = HotkeySettings.CreateDefault();

		var errors = HotkeyBindingValidator.Validate(settings.Bindings);

		Assert.Empty(errors);
	}

	[Fact]
	public void Map_IgnoresDisabledBindings()
	{
		var settings = HotkeySettings.CreateDefault();
		settings.Bindings.Single(binding => binding.Id == "north").IsEnabled = false;
		var map = HotkeyBindingMap.Create(settings.Bindings);

		var found = map.TryGetCommand("Numpad8", out _);

		Assert.False(found);
	}

	[Fact]
	public void Validate_ReportsDuplicateEnabledKeys()
	{
		var settings = HotkeySettings.CreateDefault();
		settings.Bindings.Single(binding => binding.Id == "south").KeyCode = "Numpad8";

		var errors = HotkeyBindingValidator.Validate(settings.Bindings);

		var error = Assert.Single(errors);
		Assert.Contains("Numpad 8", error);
		Assert.Contains("North", error);
		Assert.Contains("South", error);
	}

	[Fact]
	public void Normalize_PreservesSavedValuesAndAddsMissingDefaults()
	{
		var saved = new HotkeySettings
		{
			Bindings =
			[
				new HotkeyBinding
				{
					Id = "north",
					Label = "Forward",
					KeyCode = "KeyW",
					Command = "north",
					IsEnabled = true
				}
			]
		};

		var normalized = HotkeySettings.Normalize(saved);

		var north = normalized.Bindings.Single(binding => binding.Id == "north");
		Assert.Equal("Forward", north.Label);
		Assert.Equal("KeyW", north.KeyCode);
		Assert.Equal("W", north.KeyDisplay);

		foreach (var expected in HotkeySettings.CreateDefault().Bindings.Where(binding => binding.Id != north.Id))
		{
			var restored = Assert.Single(normalized.Bindings, binding => binding.Id == expected.Id);
			Assert.Equal(expected.KeyCode, restored.KeyCode);
			Assert.Equal(expected.RequiresCommand, restored.RequiresCommand);
			Assert.Equal(expected.Command, restored.Command);
		}
	}

	[Theory]
	[InlineData("NumpadAdd", "Numpad +")]
	[InlineData("NumpadDecimal", "Numpad .")]
	[InlineData("NumpadDivide", "Numpad /")]
	[InlineData("NumpadEnter", "Numpad Enter")]
	[InlineData("NumpadMultiply", "Numpad *")]
	[InlineData("NumpadSubtract", "Numpad -")]
	[InlineData("KeyQ", "Q")]
	[InlineData("Digit7", "7")]
	[InlineData("ArrowLeft", "Left")]
	public void Formatter_ProducesFriendlyLabels(string keyCode, string expected)
	{
		Assert.Equal(expected, HotkeyKeyFormatter.Format(keyCode));
	}

	[Theory]
	[InlineData("KeyW", "w", false)]
	[InlineData("Digit1", "1", false)]
	[InlineData("Space", " ", false)]
	[InlineData("Numpad1", "1", true)]
	[InlineData("NumpadAdd", "+", true)]
	[InlineData("ArrowUp", "ArrowUp", true)]
	[InlineData("F1", "F1", true)]
	public void InputPolicy_IgnoresPrintableNonNumpadKeysInEditableFields(
		string keyCode,
		string key,
		bool expected)
	{
		Assert.Equal(expected, HotkeyInputPolicy.ShouldSendHotkeyFromEditableField(keyCode, key));
	}
}
