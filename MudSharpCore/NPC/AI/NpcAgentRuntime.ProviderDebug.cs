#nullable enable
using System.Text;
using MudSharp.Accounts;

namespace MudSharp.NPC.AI;

#if DEBUG
internal sealed partial class NpcAgentRuntime
{
	private sealed record DebugSubscription(ICharacter Viewer, ICharacter Subject, AIControlledAI Ai, DateTime Expires);
	private DebugSubscription? _debug;

	internal static string SetDebug(ICharacter viewer, ICharacter? npc, int minutes)
	{
		if (viewer.Account.Authority.Level < PermissionLevel.Founder) return "Implementor authority is required.";
		var runtime = For(viewer.Gameworld);
		if (minutes == 0)
		{
			runtime._debug = null;
			return "Private AI NPC payload diagnostics are off.";
		}
		if (minutes < 1 || minutes > 5 || npc is null || Definition(npc) is not { } ai)
			return "Use ai agent debug <npc> <1-5 minutes> or ai agent debug off.";
		runtime._debug = new(viewer, npc, ai, runtime.Now.AddMinutes(minutes));
		return $"Private provider payloads for {npc.HowSeen(viewer)} will be sent to you for {TimeSpan.FromMinutes(minutes).Describe(viewer)}. They can contain player speech and private memories.";
	}

	private static string ProviderErrorBody(System.ClientModel.ClientResultException exception)
	{
		try
		{
			return exception.GetRawResponse()?.Content.ToString() ?? "(provider supplied no buffered response body)";
		}
		catch (Exception ex)
		{
			return $"(provider response body unavailable: {ex.GetType().Name})";
		}
	}

	internal static string[] SplitDebugPayload(string payload, int maximumCharacters = 8_000)
	{
		if (maximumCharacters < 2) throw new ArgumentOutOfRangeException(nameof(maximumCharacters));
		if (payload.Length == 0) return ["(empty)"];

		var chunks = new List<string>((payload.Length + maximumCharacters - 1) / maximumCharacters);
		for (var start = 0; start < payload.Length;)
		{
			var length = Math.Min(maximumCharacters, payload.Length - start);
			if (start + length < payload.Length && char.IsHighSurrogate(payload[start + length - 1]) && char.IsLowSurrogate(payload[start + length]))
			{
				length--;
			}
			chunks.Add(payload.Substring(start, length));
			start += length;
		}
		return chunks.ToArray();
	}

	internal static string SafeDebugBody(string body, string? secret)
	{
		if (!string.IsNullOrEmpty(secret)) body = body.Replace(secret, "[REDACTED]", StringComparison.Ordinal);
		var safe = new StringBuilder(body.Length);
		foreach (var character in body)
		{
			if (char.IsControl(character) && character is not ('\r' or '\n' or '\t'))
			{
				safe.Append("\\u").Append(((int)character).ToString("x4"));
			}
			else safe.Append(character);
		}
		return safe.ToString();
	}

	private static void DebugPayload(Turn turn, long reservation, string level, string phase, string body, string secret)
	{
		try
		{
			var runtime = For(turn.Npc.Gameworld);
			if (runtime._debug is not { } subscription || PrivateScene(turn.Npc) || subscription.Expires <= runtime.Now ||
			    !ReferenceEquals(subscription.Subject, turn.Npc) || subscription.Ai != turn.AI ||
			    subscription.Viewer.Account.Authority.Level < PermissionLevel.Founder ||
			    !turn.Npc.Gameworld.Actors.Contains(subscription.Viewer)) return;
			var header = $"[AI NPC #{turn.AI.Id} · body {Id(turn.Npc)} · T{turn.Number} · Call #{reservation} · {level}] {phase}";
			var chunks = SplitDebugPayload(SafeDebugBody(body, secret));
			for (var index = 0; index < chunks.Length; index++)
			{
				subscription.Viewer.OutputHandler?.Send($"{header} (part {index + 1}/{chunks.Length})\n{chunks[index]}", nopage: true);
			}
		}
		catch (Exception)
		{
			// A failing diagnostic sink must not cancel, retry or otherwise affect a game action.
		}
	}
}
#endif
