#nullable enable
using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcAgentJournalTests
{
	[TestMethod]
	public void BusyRoom_RetainsSpeechAndTraceIndependently()
	{
		var journal = new NpcAgentJournal(24);
		var now = DateTime.UtcNow;
		for (var i = 1; i <= 80; i++)
		{
			journal.Add(now, i, "Submitted", $"Call #{i}");
			if (i <= 20) journal.Add(now, i, "Heard (ambient)", "Hello", true);
		}

		Assert.AreEqual(48, journal.Events.Count());
		Assert.AreEqual(33L, journal.Events.First().Turn);
		Assert.AreEqual(80L, journal.Events.Last().Turn);
		Assert.AreEqual(16, journal.Messages.Count());
		Assert.AreEqual(5L, journal.Messages.First().Turn);
		Assert.AreEqual(now, journal.Messages.Last().Utc);
	}

	[TestMethod]
	public void CapturedSpeech_IsBoundedAndRenderedAsPlainText()
	{
		var journal = new NpcAgentJournal(24);
		journal.Add(DateTime.UtcNow, 42, "Heard", "\u001b[31mHello\nthere\u001b[0m" + new string('!', 1000), true);
		var text = journal.Messages.Single().Text;
		Assert.IsTrue(text.StartsWith("Hello there"));
		Assert.AreEqual(768, text.Length);
		Assert.IsTrue(text.EndsWith('…'));
		Assert.IsFalse(text.Any(char.IsControl));
	}
}
