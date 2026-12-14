using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using System.Text.Json;

namespace TerrainPlanner.Client.Services;

public sealed class BrowserStorage
{
	private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
	{
		WriteIndented = true
	};
	private readonly IJSRuntime _jsRuntime;
	private readonly ILogger<BrowserStorage> _logger;

	public BrowserStorage(IJSRuntime jsRuntime, ILogger<BrowserStorage> logger)
	{
		_jsRuntime = jsRuntime;
		_logger = logger;
	}

	public async Task<T?> GetAsync<T>(string key)
	{
		string? json;
		try
		{
			json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", key);
		}
		catch (JSException)
		{
			_logger.LogWarning("Browser storage read failed.");
			throw;
		}
		return string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, JsonOptions);
	}

	public ValueTask SetAsync<T>(string key, T value) =>
		UpdateAsync("localStorage.setItem", key, JsonSerializer.Serialize(value, JsonOptions));

	public ValueTask RemoveAsync(string key) => UpdateAsync("localStorage.removeItem", key);

	private async ValueTask UpdateAsync(string operation, params object[] arguments)
	{
		try
		{
			await _jsRuntime.InvokeVoidAsync(operation, arguments);
		}
		catch (JSException)
		{
			_logger.LogWarning("Browser storage operation {Operation} failed.", operation);
			throw;
		}
	}

	public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, JsonOptions);

	public static T Deserialize<T>(string json) =>
		JsonSerializer.Deserialize<T>(json, JsonOptions) ?? throw new InvalidDataException("The JSON document was empty.");
}
