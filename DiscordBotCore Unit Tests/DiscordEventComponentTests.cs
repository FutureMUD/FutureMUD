#nullable enable

using System;
using System.Linq;
using Discord_Bot;
using Discord_Bot.Modules;
using DSharpPlus;
using DSharpPlus.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Discord;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class DiscordEventComponentTests
{
	private const string Prompt = "275ACE42B7129458AC92";
	private const ulong User = ulong.MaxValue;

	private static void AssertCommand(DiscordButtonComponent button, string operation, object?[] arguments, string? text = null)
	{
		Assert.IsTrue(button.CustomId.Length <= 100);
		Assert.IsNull(DiscordEventComponents.Resolve(button.CustomId, User - 1, text));
		var action = DiscordEventComponents.Resolve(button.CustomId, User, text);
		Assert.IsNotNull(action);
		Assert.AreEqual(operation, action.Operation);
		Assert.AreEqual(RemoteDiscordCommands.SerializeArguments(operation, arguments), action.Arguments);
	}

	[TestMethod]
	public void Inbox_OnlyVisibleAssignmentsBecomeButtonsAndNavigationKeepsTheRequestPrivate()
	{
		AssertCommand(DiscordEventComponents.Inbox(User), "events.list", [1L]);
		var panel = new DiscordEventControls(DiscordEventPanel.Inbox, Page: 2, Pages: 3, Assignments: [34, 37]);
		var message = new DiscordRemoteResponse { Status = "completed", EventControls = panel };
		var reply = DiscordRemoteWire.DeserializeResponse(DiscordRemoteWire.SerializeResponse(message));
		var rows = DiscordBot.PrivateControls(User, reply);
		Assert.AreEqual(2, rows.Length);
		Assert.AreEqual(2, rows[0].Length);
		AssertCommand(rows[0][0], "events.show", [34L, 1L]);
		AssertCommand(rows[0][1], "events.show", [37L, 1L]);
		AssertCommand(rows[1][0], "events.list", [1L]);
		AssertCommand(rows[1][1], "events.list", [3L]);
		Assert.AreEqual(0, DiscordBot.PrivateControls(User, new DiscordRemoteResponse()).Length);
	}

	[TestMethod]
	public void Choice_OnlyFinalPageOffersNumberedOptionsAndOnlyAChallengeCanConfirm()
	{
		var panel = new DiscordEventControls(DiscordEventPanel.MultipleChoice, long.MaxValue, Prompt, Choices: 20, Pages: 2);
		var pageOne = DiscordEventComponents.Rows(User, panel);
		Assert.AreEqual(1, pageOne.Length);
		AssertCommand(pageOne[0][0], "events.show", [long.MaxValue, 2L]);
		var rows = DiscordEventComponents.Rows(User, panel with { Page = 2 });
		Assert.AreEqual(5, rows.Length);
		var builder = new DiscordWebhookBuilder().WithContent("Choices");
		foreach (var row in rows)
		{
			Assert.IsTrue(row.Length is > 0 and <= 5);
			builder.AddComponents(row);
		}
		Assert.AreEqual(5, builder.Components.Count);
		AssertCommand(rows[3][4], "events.answer", [long.MaxValue, Prompt, "20"]);
		AssertCommand(rows[4][0], "events.show", [long.MaxValue, 1L]);
		Assert.IsNull(DiscordEventComponents.Resolve(rows[0][0].CustomId, User, "Override"));
		Assert.IsNull(DiscordEventComponents.Resolve(rows[0][0].CustomId + ":other", User));
		Assert.AreEqual(1, DiscordEventComponents.Rows(User, panel with { Choices = 21, Page = 2 }).Length);

		var challenge = Guid.NewGuid();
		var only = DiscordBot.PrivateControls(User, new DiscordRemoteResponse
		{
			EventControls = panel, ConfirmationId = challenge
		}).Single().Single();
		Assert.AreEqual($"mudconfirm:{challenge:N}", only.CustomId);
		Assert.IsNull(DiscordEventComponents.Resolve(only.CustomId, User));
	}

	[TestMethod]
	public void FreeText_UsesParagraphFormAndPreviewsTheUnmodifiedReplyWithoutEmbeddingTextInItsId()
	{
		var button = DiscordEventComponents.Rows(User, new DiscordEventControls(DiscordEventPanel.FreeText, 34, Prompt))[0].Single();
		Assert.AreEqual("modal", DiscordEventComponents.Resolve(button.CustomId, User)?.Operation);
		var form = DiscordEventComponents.ReplyForm(button.CustomId);
		Assert.AreEqual(button.CustomId, form.CustomId);
		var field = (TextInputComponent)form.Components.Single().Components.Single();
		Assert.AreEqual(DiscordEventComponents.Field, field.CustomId);
		Assert.AreEqual(TextInputStyle.Paragraph, field.Style);
		Assert.AreEqual(4000, field.MaximumLength);
		const string answer = "I saw the ship.\n\"What ship?\"";
		AssertCommand(button, "events.answer", [34L, Prompt, answer], answer);
		Assert.IsFalse(button.CustomId.Contains("ship"));
		Assert.IsNull(DiscordEventComponents.Resolve(button.CustomId, User, ""));
		Assert.IsNull(DiscordEventComponents.Resolve(button.CustomId, User, new string('x', 4001)));
		AssertCommand(button, "events.answer", [34L, Prompt, new string('港', 4000)], new string('港', 4000));
	}

	[TestMethod]
	public void FollowUp_OffersTheNextQuestionOrInboxAndCannotDispatchOtherEngineOperations()
	{
		var panel = new DiscordEventControls(DiscordEventPanel.Continue, 34);
		AssertCommand(DiscordEventComponents.Rows(User, panel)[0][0], "events.show", [34L, 1L]);
		AssertCommand(DiscordEventComponents.Rows(User, panel with { Panel = DiscordEventPanel.Completed }).Single().Single(),
			"events.list", [1L]);
		var finish = DiscordEventComponents.Rows(User, panel with { Panel = DiscordEventPanel.Finish, Prompt = Prompt });
		AssertCommand(finish[0].Single(), "events.answer", [34L, Prompt, "finish"]);
		foreach (var key in new[] { "show:0:1", "show:1:0", "list:-1", "events.answer:34", "admin.ban:1",
			         "write:34:bad", $"pick:34:{Prompt}:21", $"pick:34:{Prompt}:0", "list:1:2" })
			Assert.IsNull(DiscordEventComponents.Resolve($"mudevent:{User}:{key}", User));
	}
}
