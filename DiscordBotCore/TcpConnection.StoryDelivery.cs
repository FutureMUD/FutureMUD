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
	internal sealed class DeliveryProgress(DiscordStoryDelivery delivery)
	{
		private readonly string _kind = delivery.Kind;
		private readonly ulong _destination = delivery.Destination;
		private IReadOnlyList<string>? _remaining;
		private bool _complete;

		internal int NextChunk { get; private set; }
		internal DateTime UpdatedUtc { get; private set; } = DateTime.UtcNow;

		internal IReadOnlyList<string> Prepare(DiscordStoryDelivery current)
		{
			if (current.Kind != _kind || current.Destination != _destination)
				throw new InvalidOperationException("Delivery destination changed.");
			// Honour edits until publication starts. Then keep the same version for every remaining
			// chunk. A lost receipt on an already complete post only needs another acknowledgement.
			if (_complete) return [];
			return _remaining ?? DiscordResponseText.Split(StoryText(current.Text));
		}

		internal void Sent(IReadOnlyList<string> chunks)
		{
			UpdatedUtc = DateTime.UtcNow;
			_complete = ++NextChunk == chunks.Count;
			_remaining = _complete ? null : chunks;
		}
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

	internal sealed record StoryDestination(bool IsGuild, Func<DiscordMessageBuilder, Task> Send)
	{
		internal static StoryDestination From(DiscordChannel channel) =>
			new(Convert.ToUInt64(channel.GuildId) != 0, message => channel.SendMessageAsync(message));
	}

	private async Task HandleStoryDeliveryAsync(string payload)
	{
		var receipt = await DeliverStoryAsync(payload, _frameDecoder.IsVersion2, TcpClientAuthenticated,
			async user => StoryDestination.From(await _discordBot.CreatePrivateChannelAsync(user)),
			async channel => StoryDestination.From(await _discordClient.GetChannelAsync(channel)));
		if (receipt is not null) await SendTcpCommand(receipt);
	}

	internal static async Task<string?> DeliverStoryAsync(string payload, bool version2, bool authenticated,
		Func<ulong, Task<StoryDestination>> openPrivate, Func<ulong, Task<StoryDestination>> openBoard)
	{
		if (!version2 || !authenticated) return null;
		DiscordStoryDelivery delivery;
		try { delivery = DiscordStoryDelivery.Decode(payload); }
		catch (FormatException)
		{
			Log.Warning("Rejected invalid story delivery.");
			return null;
		}

		var ok = false;
		await DeliveryGate.WaitAsync();
		try
		{
			var cutoff = DateTime.UtcNow.AddHours(-24);
			foreach (var id in new List<Guid>(Deliveries.Keys))
				if (Deliveries[id].UpdatedUtc < cutoff) Deliveries.Remove(id);
			if (!Deliveries.TryGetValue(delivery.Id, out var progress))
			{
				if (Deliveries.Count >= 4096) throw new InvalidOperationException("Delivery cache full.");
				Deliveries.Add(delivery.Id, progress = new DeliveryProgress(delivery));
			}

			var chunks = progress.Prepare(delivery);
			// A completed delivery only needs another receipt. Never fall back to a different channel.
			if (progress.NextChunk < chunks.Count)
			{
				var direct = delivery.Kind == "event";
				var destination = await (direct ? openPrivate : openBoard)(delivery.Destination);
				if (destination.IsGuild == direct)
					throw new InvalidOperationException("Wrong story delivery channel type.");

				while (progress.NextChunk < chunks.Count)
				{
					var message = new DiscordMessageBuilder().WithContent(chunks[progress.NextChunk]);
					if (direct && progress.NextChunk == chunks.Count - 1)
						message.AddComponents(DiscordEventComponents.Inbox(delivery.Destination));
					await destination.Send(message);
					progress.Sent(chunks);
				}
			}
			ok = true;
		}
		catch (Exception error)
		{
			Log.Warning("Story delivery {DeliveryId} failed ({ExceptionType}).", delivery.Id, error.GetType().Name);
		}
		finally { DeliveryGate.Release(); }
		return $"storyreceipt {delivery.Id:D} {(ok ? "ok" : "failed")}";
	}
}
