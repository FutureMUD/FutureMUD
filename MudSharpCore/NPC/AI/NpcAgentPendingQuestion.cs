#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace MudSharp.NPC.AI;

/// <summary>A short-lived, bounded reminder that an NPC asked a nearby participant a question.</summary>
internal sealed record NpcAgentPendingQuestion(string Text, DateTime AskedAtUtc)
{
	internal const int MaximumQuestionLength = 240;
	internal static readonly TimeSpan MinimumRetention = TimeSpan.FromMinutes(5);
	internal static readonly TimeSpan MaximumRetention = TimeSpan.FromMinutes(30);
	internal static readonly TimeSpan HeartbeatAlignmentAllowance = TimeSpan.FromMinutes(1);

	internal static TimeSpan RetentionFor(TimeSpan wakeInterval, TimeSpan decisionDeadline)
	{
		var configured = wakeInterval > TimeSpan.Zero ? wakeInterval : MinimumRetention;
		if (decisionDeadline > TimeSpan.Zero)
			configured = configured > MaximumRetention - decisionDeadline ? MaximumRetention : configured + decisionDeadline;
		configured = configured > MaximumRetention - HeartbeatAlignmentAllowance
			? MaximumRetention
			: configured + HeartbeatAlignmentAllowance;
		return configured < MinimumRetention ? MinimumRetention : configured > MaximumRetention ? MaximumRetention : configured;
	}

	internal static NpcAgentPendingQuestion? FromNpcUtterance(string? utterance, DateTime now)
	{
		if (string.IsNullOrWhiteSpace(utterance)) return null;
		var text = utterance.Trim();
		var end = text.Length - 1;
		while (end >= 0 && (char.IsWhiteSpace(text[end]) || text[end] is '"' or '\'' or ')' or ']' or '}')) end--;
		if (end < 0 || text[end] != '?') return null;
		text = text[..(end + 1)];
		var safe = new string(text.Where(c => !char.IsControl(c)).Take(MaximumQuestionLength).ToArray()).Trim();
		return safe.Length == 0 ? null : new(safe, now);
	}

	internal NpcAgentPendingReply? ForInterruption(DateTime now, DateTime pendingExpires, bool sameParticipantPresent) =>
		ForContext(now, pendingExpires, sameParticipantPresent);

	internal NpcAgentPendingReply? ForScheduledWake(DateTime now, DateTime pendingExpires, bool sameParticipantPresent) =>
		ForContext(now, pendingExpires, sameParticipantPresent);

	private NpcAgentPendingReply? ForContext(DateTime now, DateTime pendingExpires, bool sameParticipantPresent)
	{
		if (!sameParticipantPresent || AskedAtUtc > now || now >= pendingExpires)
			return null;

		var elapsed = (int)Math.Clamp((now - AskedAtUtc).TotalSeconds, 0, (int)MaximumRetention.TotalSeconds);
		return new(Text, elapsed);
	}
}

internal sealed record NpcAgentPendingReply(
	[property: JsonPropertyName("question")] string Question,
	[property: JsonPropertyName("elapsed_seconds")] int ElapsedSeconds);

internal sealed record NpcAgentRecentExchange(
	[property: JsonPropertyName("player")] string Player,
	[property: JsonPropertyName("npc")] string Npc,
	[property: JsonPropertyName("elapsed_seconds")] int ElapsedSeconds);

internal static class NpcAgentInteractionSummary
{
	internal static NpcAgentRecentExchange? MostRecentExchange(
		IReadOnlyCollection<(string Question, string Answer)> exchanges, DateTime atUtc, DateTime now,
		TimeSpan freshness)
	{
		if (exchanges.Count == 0 || atUtc == default || atUtc > now || now - atUtc > freshness) return null;
		var exchange = exchanges.Last();
		return new(exchange.Question[..Math.Min(exchange.Question.Length, 240)],
			exchange.Answer[..Math.Min(exchange.Answer.Length, 240)],
			(int)(now - atUtc).TotalSeconds);
	}
}
