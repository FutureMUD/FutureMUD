#nullable enable

using System;
using System.Text;
using System.Text.Json;

namespace MudSharp.Discord;

public sealed record DiscordStoryDelivery(Guid Id, string Kind, ulong Destination, string Text)
{
	public string Encode()
	{
		Validate();
		return Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(this));
	}

	public static DiscordStoryDelivery Decode(string payload)
	{
		if (string.IsNullOrWhiteSpace(payload) || payload.Length > 60_000)
			throw new FormatException("Invalid story delivery payload.");
		try
		{
			var result = JsonSerializer.Deserialize<DiscordStoryDelivery>(Convert.FromBase64String(payload))
				?? throw new FormatException("Empty story delivery.");
			result.Validate();
			return result;
		}
		catch (JsonException error)
		{
			throw new FormatException("Invalid story delivery payload.", error);
		}
	}

	private void Validate()
	{
		if (Id == Guid.Empty || Destination == 0 || Kind is not ("event" or "board") ||
		    string.IsNullOrWhiteSpace(Text) || Text.Length > 6000)
			throw new FormatException("Invalid story delivery.");
	}
}
