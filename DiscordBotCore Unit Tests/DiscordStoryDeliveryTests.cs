#nullable enable

using System;
using Discord_Bot;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Discord;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DiscordStoryDeliveryTests
{
	[TestMethod]
	public void Delivery_RoundTripsUnicodeAndRejectsInvalidPayloads()
	{
		var message = new DiscordStoryDelivery(Guid.NewGuid(), "event", 123, "A bell rings.\nἘν τῇ πόλει.");
		Assert.AreEqual(message, DiscordStoryDelivery.Decode(message.Encode()));
		Assert.ThrowsExactly<FormatException>(() => DiscordStoryDelivery.Decode("not base64"));
		Assert.ThrowsExactly<FormatException>(() => (message with { Kind = "public" }).Encode());
		Assert.ThrowsExactly<FormatException>(() => (message with { Destination = 0 }).Encode());
		Assert.ThrowsExactly<FormatException>(() => (message with { Text = new string('a', 6001) }).Encode());
	}

	[TestMethod]
	public void StoryText_NeutralisesMentionsAndLinks()
	{
		var safe = TcpConnection.StoryText("@everyone <@123> <#456> https://example.org www.example.org `code`");
		Assert.IsFalse(safe.Contains("@everyone", StringComparison.Ordinal));
		Assert.IsFalse(safe.Contains("<@123", StringComparison.Ordinal));
		Assert.IsFalse(safe.Contains("<#456", StringComparison.Ordinal));
		Assert.IsFalse(safe.Contains("https://", StringComparison.Ordinal));
		Assert.IsFalse(safe.Contains("www.", StringComparison.Ordinal));
	}

	[TestMethod]
	public void EditedBoardDelivery_RetriesTheLatestUnsentPostButNeverMixesPublishedRevisions()
	{
		var original = new DiscordStoryDelivery(Guid.NewGuid(), "board", 88, "Old title");
		var pending = new TcpConnection.DeliveryProgress(original);
		Assert.AreEqual("Old title", pending.Prepare(original)[0]);
		// The first attempt failed before sending. The author then edited the title and body.
		var edited = original with { Text = "Updated title " + new string('x', 2200) };
		var chunks = pending.Prepare(edited);
		StringAssert.StartsWith(chunks[0], "Updated title");
		Assert.AreEqual(2, chunks.Count);
		pending.Sent(chunks);
		var latest = original with { Text = "An unrelated revision" };
		Assert.AreSame(chunks, pending.Prepare(latest));
		Assert.AreEqual(1, pending.NextChunk);
		pending.Sent(chunks);
		Assert.AreEqual(0, pending.Prepare(latest).Count);
		Assert.ThrowsExactly<InvalidOperationException>(() => pending.Prepare(latest with { Destination = 91 }));
		Assert.ThrowsExactly<InvalidOperationException>(() => pending.Prepare(latest with { Kind = "event" }));
	}

	[TestMethod]
	public void StoryDelivery_RequiresAuthentication()
	{
		Assert.IsTrue(DiscordTcpCommandRouter.TryParse("storydelivery abc", out var command));
		Assert.IsTrue(command.RequiresAuthentication);
		Assert.AreEqual("abc", command.Payload);
	}
}
