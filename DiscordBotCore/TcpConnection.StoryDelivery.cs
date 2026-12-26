#nullable enable

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using DSharpPlus.Entities;
using MudSharp.Discord;
using Serilog;

namespace Discord_Bot;

public partial class TcpConnection
{
	private sealed class DeliveryProgress
	{
		public required string Fingerprint { get; init; }
		public int NextChunk { get; set; }
		public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
	}

	private static readonly SemaphoreSlim DeliveryGate = new(1, 1);
	private static readonly Dictionary<Guid, DeliveryProgress> Deliveries = [];

	internal static string StoryText(string text)
	{
		var safe = DiscordResponseText.NeutraliseMentions(text)
			.Replace("<#", "<#\u200b", StringComparison.Ordinal)
			.Replace("<:", "<\u200b:", StringComparison.Ordinal);
		foreach (var character in new[] { "\\", "`", "*", "_", "~", "|", "[", "]", ">", "#" })
			safe = safe.Replace(character, "\\" + character, StringComparison.Ordinal);
		safe = Regex.Replace(safe, @"(?i)\b(https?|discord(?:app)?|ftp)(://|\.)", "$1\u200b$2",
			RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
		safe = Regex.Replace(safe, @"(?i)\bwww\.", "www\u200b.",
			RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
		return Regex.Replace(safe, @"(?<=\w)\.(?=\w)", ".\u200b",
			RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
	}

	private async Task HandleStoryDeliveryAsync(string payload)
	{
		if (!_frameDecoder.IsVersion2 || !TcpClientAuthenticated) return;
		DiscordStoryDelivery delivery;
		try { delivery = DiscordStoryDelivery.Decode(payload); }
		catch (FormatException)
		{
			Log.Warning("Rejected invalid story delivery.");
			return;
		}

		var ok = false;
		await DeliveryGate.WaitAsync();
		try
		{
			var cutoff = DateTime.UtcNow.AddHours(-24);
			foreach (var id in new List<Guid>(Deliveries.Keys))
				if (Deliveries[id].UpdatedUtc < cutoff) Deliveries.Remove(id);
			var fingerprint = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
				System.Text.Encoding.UTF8.GetBytes(delivery.Encode())));
			if (!Deliveries.TryGetValue(delivery.Id, out var progress))
			{
				if (Deliveries.Count >= 4096) throw new InvalidOperationException("Delivery cache full.");
				Deliveries.Add(delivery.Id, progress = new DeliveryProgress { Fingerprint = fingerprint });
			}
			if (progress.Fingerprint != fingerprint) throw new InvalidOperationException("Delivery ID reused.");
			var chunks = DiscordResponseText.Split(StoryText(delivery.Text));
			// Resolve the destination before sending. A failed DM never falls back to a channel.
			DiscordChannel? channel = null;
			DiscordDmChannel? dm = null;
			if (progress.NextChunk < chunks.Count)
			{
				if (delivery.Kind == "event") dm = await _discordBot.CreatePrivateChannelAsync(delivery.Destination);
				else
				{
					channel = await _discordClient.GetChannelAsync(delivery.Destination);
					if (Convert.ToUInt64(channel.GuildId) == 0)
						throw new InvalidOperationException("Board destination must be a guild channel.");
				}
			}
			while (progress.NextChunk < chunks.Count)
			{
				var message = new DiscordMessageBuilder().WithContent(chunks[progress.NextChunk]);
				if (dm is not null) await dm.SendMessageAsync(message);
				else if (channel is not null) await channel.SendMessageAsync(message);
				else throw new InvalidOperationException("Missing destination.");
				progress.NextChunk++;
				progress.UpdatedUtc = DateTime.UtcNow;
			}
			ok = true;
		}
		catch (Exception error)
		{
			Log.Warning("Story delivery {DeliveryId} failed ({ExceptionType}).", delivery.Id, error.GetType().Name);
		}
		finally { DeliveryGate.Release(); }
		await SendTcpCommand($"storyreceipt {delivery.Id:D} {(ok ? "ok" : "failed")}");
	}
}
