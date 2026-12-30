#nullable enable

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DSharpPlus.Entities;
using Discord_Bot;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Discord;
using StoryDestination = Discord_Bot.TcpConnection.StoryDestination;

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

	[TestMethod]
	public async Task Delivery_RequiresAuthenticatedV2AndDecodablePayloadBeforeResolvingADestination()
	{
		var requests = 0;
		Task<StoryDestination> Open(ulong id)
		{
			requests++;
			throw new InvalidOperationException();
		}
		var payload = new DiscordStoryDelivery(Guid.NewGuid(), "event", 7, "Inbox").Encode();
		Assert.IsNull(await TcpConnection.DeliverStoryAsync(payload, false, true, Open, Open));
		Assert.IsNull(await TcpConnection.DeliverStoryAsync(payload, true, false, Open, Open));
		Assert.IsNull(await TcpConnection.DeliverStoryAsync("invalid", true, true, Open, Open));
		Assert.AreEqual(0, requests);
	}

	[TestMethod]
	[DataRow("event", true)]
	[DataRow("event", false)]
	[DataRow("board", true)]
	[DataRow("board", false)]
	public async Task Delivery_UnavailableOrMismatchedChannelFailsWithoutFallback(string kind, bool missing)
	{
		var item = new DiscordStoryDelivery(Guid.NewGuid(), kind, 71, "Notice");
		var lookups = new List<string>();
		var sent = 0;
		Task<StoryDestination> Open(string route, ulong id)
		{
			lookups.Add($"{route} {id}");
			if (missing) throw new InvalidOperationException();
			return Task.FromResult(new StoryDestination(kind == "event", _ =>
			{
				sent++;
				return Task.CompletedTask;
			}));
		}

		var receipt = await TcpConnection.DeliverStoryAsync(item.Encode(), true, true,
			id => Open("event", id), id => Open("board", id));

		Assert.AreEqual($"storyreceipt {item.Id:D} failed", receipt);
		CollectionAssert.AreEqual(new[] { $"{kind} 71" }, lookups);
		Assert.AreEqual(0, sent);
	}

	[TestMethod]
	[DataRow("event")]
	[DataRow("board")]
	public async Task Delivery_PartialSendAndLostReceiptRetryOnlyUnsentChunks(string kind)
	{
		var item = new DiscordStoryDelivery(Guid.NewGuid(), kind, 39, new string('a', 2200));
		var delivered = new List<DiscordMessageBuilder>();
		var attempts = 0;
		var opened = 0;
		Task<StoryDestination> Open(ulong id)
		{
			opened++;
			return Task.FromResult(new StoryDestination(kind == "board", message =>
			{
				if (++attempts == 2) throw new InvalidOperationException();
				delivered.Add(message);
				return Task.CompletedTask;
			}));
		}
		Task<string?> Send(DiscordStoryDelivery next) =>
			TcpConnection.DeliverStoryAsync(next.Encode(), true, true, Open, Open);

		Assert.AreEqual($"storyreceipt {item.Id:D} failed", await Send(item));
		Assert.AreEqual(1, delivered.Count);
		Assert.AreEqual(0, delivered[0].Components.Count);
		var retry = item with { Text = "Later revision" };
		var ok = $"storyreceipt {item.Id:D} ok";
		Assert.AreEqual(ok, await Send(retry));
		Assert.AreEqual(ok, await Send(retry)); // The previous receipt was lost.
		Assert.AreEqual($"storyreceipt {item.Id:D} failed", await Send(retry with { Destination = 40 }));
		Assert.AreEqual(2, opened);
		Assert.AreEqual(3, attempts);
		Assert.AreEqual(2, delivered.Count);
		Assert.AreEqual(item.Text, delivered[0].Content + delivered[1].Content);
		Assert.AreEqual(kind == "event" ? 1 : 0, delivered[1].Components.Count);
	}
}
