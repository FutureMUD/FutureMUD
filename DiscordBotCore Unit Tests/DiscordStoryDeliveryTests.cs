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
	public void StoryDelivery_RequiresAuthentication()
	{
		Assert.IsTrue(DiscordTcpCommandRouter.TryParse("storydelivery abc", out var command));
		Assert.IsTrue(command.RequiresAuthentication);
		Assert.AreEqual("abc", command.Payload);
	}
}
