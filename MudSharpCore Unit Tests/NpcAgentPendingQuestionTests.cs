#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcAgentPendingQuestionTests
{
	[TestMethod]
	public void PendingQuestion_ExposesBoundedContextForVisibleParticipant()
	{
		var now = new DateTime(2026, 11, 22, 3, 0, 0, DateTimeKind.Utc);
		var pending = NpcAgentPendingQuestion.FromNpcUtterance("Do you know where the registrar's office is?", now);
		Assert.IsNotNull(pending);

		var context = pending.ForScheduledWake(now.AddSeconds(38), now.AddMinutes(2), true);
		Assert.IsNotNull(context);
		Assert.AreEqual("Do you know where the registrar's office is?", context.Question);
		Assert.AreEqual(38, context.ElapsedSeconds);

		using var json = JsonDocument.Parse(JsonSerializer.Serialize(context));
		Assert.AreEqual(context.Question, json.RootElement.GetProperty("question").GetString());
		Assert.AreEqual(38, json.RootElement.GetProperty("elapsed_seconds").GetInt32());
		Assert.AreEqual(2, json.RootElement.EnumerateObject().Count());
	}

	[TestMethod]
	public void PendingQuestion_SurvivesShortSessionExpiryUntilFirstFiveMinuteWake()
	{
		var now = new DateTime(2026, 11, 22, 3, 0, 0, DateTimeKind.Utc);
		var interval = TimeSpan.FromMinutes(5);
		var deadline = TimeSpan.FromSeconds(20);
		var retention = NpcAgentPendingQuestion.RetentionFor(interval, deadline);
		var pending = NpcAgentPendingQuestion.FromNpcUtterance("Do you have a question before we begin?", now)!;

		Assert.AreEqual(TimeSpan.FromMinutes(5) + deadline + NpcAgentPendingQuestion.HeartbeatAlignmentAllowance, retention);
		Assert.IsNotNull(pending.ForScheduledWake(now.Add(interval), now.Add(retention), true));
		Assert.IsNull(pending.ForScheduledWake(now.Add(retention), now.Add(retention), true));
		Assert.AreEqual(NpcAgentPendingQuestion.MaximumRetention,
			NpcAgentPendingQuestion.RetentionFor(TimeSpan.FromHours(1), TimeSpan.FromSeconds(20)));
	}

	[TestMethod]
	public void InteractionSummary_UsesOnlyTheMostRecentFreshExchange()
	{
		var now = new DateTime(2026, 11, 22, 3, 0, 0, DateTimeKind.Utc);
		var exchanges = new Queue<(string Question, string Answer)>();
		exchanges.Enqueue(("Earlier", "Earlier reply"));
		exchanges.Enqueue(("Latest player line", "Latest NPC reply"));

		var recent = NpcAgentInteractionSummary.MostRecentExchange(exchanges, now.AddSeconds(-19), now, TimeSpan.FromMinutes(3));
		Assert.IsNotNull(recent);
		Assert.AreEqual("Latest player line", recent.Player);
		Assert.AreEqual("Latest NPC reply", recent.Npc);
		Assert.AreEqual(19, recent.ElapsedSeconds);
		using var json = JsonDocument.Parse(JsonSerializer.Serialize(recent));
		Assert.AreEqual("Latest player line", json.RootElement.GetProperty("player").GetString());
		Assert.AreEqual("Latest NPC reply", json.RootElement.GetProperty("npc").GetString());
		Assert.IsNull(NpcAgentInteractionSummary.MostRecentExchange(exchanges, now.AddMinutes(-4), now, TimeSpan.FromMinutes(3)));
	}

	[TestMethod]
	[DataRow("I will check the register.")]
	[DataRow("Good morning!")]
	[DataRow("")]
	public void PendingQuestion_RequiresQuestionEnding(string utterance)
	{
		Assert.IsNull(NpcAgentPendingQuestion.FromNpcUtterance(utterance, DateTime.UtcNow));
	}

	[TestMethod]
	public void PendingQuestion_SuppressesExpiredAnsweredAndInvisibleParticipants()
	{
		var now = new DateTime(2026, 11, 22, 3, 0, 0, DateTimeKind.Utc);
		var pending = NpcAgentPendingQuestion.FromNpcUtterance("Where are you headed?", now)!;
		var expires = now + NpcAgentPendingQuestion.RetentionFor(TimeSpan.FromMinutes(5), TimeSpan.FromSeconds(20));

		Assert.IsNull(pending.ForScheduledWake(now.AddSeconds(10), expires, false));
		Assert.IsNull(pending.ForScheduledWake(now.AddSeconds(10), now.AddSeconds(5), true));
		Assert.IsNull(pending.ForScheduledWake(expires, expires, true));
		Assert.IsNull(pending.ForInterruption(now.AddSeconds(10), expires, false));
	}

	[TestMethod]
	public void PendingQuestion_ClipsAndRemovesControlCharacters()
	{
		var now = DateTime.UtcNow;
		var pending = NpcAgentPendingQuestion.FromNpcUtterance("What?\n" + new string('x', 400) + "?", now);
		Assert.IsNotNull(pending);
		Assert.AreEqual(NpcAgentPendingQuestion.MaximumQuestionLength, pending.Text.Length);
		Assert.IsFalse(pending.Text.Contains('\n'));
	}
}
