#nullable enable

using MudSharp.Database;
using MudSharp.Server;

namespace MudSharp.Discord;

public sealed partial class DiscordConnection
{
	private DateTime _nextStoryCheck;

	private void PumpStoryDeliveries()
	{
		var now = DateTime.UtcNow;
		if (!_authenticated || !_frameDecoder.IsVersion2 || now < _nextStoryCheck) return;
		_nextStoryCheck = now.AddSeconds(15);

		try
		{
			IReadOnlyList<DiscordStoryDelivery> deliveries;
			using (FMDB.BeginIndependentScope(requireWrites: true))
			using (new FMDB())
			{
				deliveries = DiscordStoryDispatcher.Claim(Gameworld, FMDB.Context, now);
			}

			foreach (var delivery in deliveries)
			{
				if (!_authenticated) break;
				SendClientMessage($"storydelivery {delivery.Encode()}", truncate: false);
			}
		}
		catch (Exception error)
		{
			// An optional destination or store outage must not interrupt the game or expose the message body.
			ExceptionReporter.WriteFallback(Console.Error, $"Could not dispatch Discord story notifications ({error.GetType().Name}).");
		}
	}

	private static void HandleStoryReceipt(StringStack args)
	{
		// A failed or absent receipt leaves the already scheduled retry in place.
		if (!Guid.TryParseExact(args.PopSpeech(), "D", out var id) || args.PopSpeech() != "ok" || !args.IsFinished)
			return;

		try
		{
			using (FMDB.BeginIndependentScope(requireWrites: true))
			using (new FMDB())
			{
				DiscordStoryDispatcher.Acknowledge(FMDB.Context, id, DateTime.UtcNow);
			}
		}
		catch (Exception error)
		{
			ExceptionReporter.WriteFallback(Console.Error, $"Failed to save Discord story receipt {id:D} ({error.GetType().Name}).");
		}
	}
}
