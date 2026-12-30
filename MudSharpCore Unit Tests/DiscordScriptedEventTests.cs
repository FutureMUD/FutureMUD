#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Discord;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.Models;
using MudSharp.RPG.ScriptedEvents;

namespace MudSharp_Unit_Tests;

public partial class DiscordRemoteServiceTests
{
	private sealed class Inbox
	{
		internal readonly Fixture F = new();
		internal readonly Mock<ICharacter> Player = new();
		internal readonly Mock<IScriptedEvent> Event = new();
		internal readonly Mock<IScriptedEventMultipleChoiceQuestion> Choice = new();
		internal readonly Mock<IScriptedEventMultipleChoiceQuestionAnswer> Answer = new();
		internal readonly Mock<IScriptedEventFreeTextQuestion> Text = new();
		internal readonly Dictionary<long, string> Owners = new() { [71] = "Marin" };
		internal readonly DiscordRemoteService Service;
		internal string? SavedText;
		internal int Choices;
		internal int Finishes;

		internal Inbox()
		{
			F.Authority.SetupGet(x => x.Level).Returns(PermissionLevel.Player);
			F.World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			Player.SetupGet(x => x.Id).Returns(71);
			Player.SetupGet(x => x.IsPlayerCharacter).Returns(true);
			Player.SetupGet(x => x.Account).Returns(F.Account.Object);
			Player.SetupGet(x => x.Status).Returns(CharacterStatus.Active);
			Player.SetupGet(x => x.Gameworld).Returns(F.World.Object);
			F.World.Setup(x => x.TryGetCharacter(71, true)).Returns(Player.Object);
			Event.SetupGet(x => x.Id).Returns(34);
			Event.SetupGet(x => x.Name).Returns("A private invitation");
			Event.SetupGet(x => x.CharacterId).Returns(71);
			Event.SetupGet(x => x.IsReady).Returns(true);
			Event.SetupGet(x => x.IsFinished).Returns(() => Finishes != 0);
			Event.SetupGet(x => x.Questions).Returns([Choice.Object, Text.Object]);
			Event.Setup(x => x.ResolveNext(Choice.Object, Answer.Object)).Returns(Text.Object);
			Choice.SetupGet(x => x.Question).Returns("Will you attend?");
			Choice.SetupGet(x => x.Id).Returns(7);
			Choice.SetupGet(x => x.Answers).Returns([Answer.Object]);
			Choice.SetupGet(x => x.ChosenAnswer).Returns(() => Choices == 0 ? null : Answer.Object);
			Choice.SetupGet(x => x.IsAnswered).Returns(() => Choices > 0);
			Answer.SetupGet(x => x.Id).Returns(3);
			Answer.SetupGet(x => x.DescriptionBeforeChoice).Returns("Accept");
			Answer.SetupGet(x => x.DescriptionAfterChoice).Returns("You receive a key.");
			Answer.SetupGet(x => x.NextFreeTextQuestionId).Returns(7);
			Text.SetupGet(x => x.Id).Returns(7); // IDs can coincide across the two question tables.
			Text.SetupGet(x => x.Question).Returns("What message do you leave?");
			Text.SetupGet(x => x.IsAnswered).Returns(() => SavedText is not null);
			Event.Setup(x => x.TryRecordChoice(71, Choice.Object, Answer.Object, It.IsAny<DateTime>()))
				.Returns(() => ++Choices == 1);
			Event.Setup(x => x.TryRecordText(71, Text.Object, It.IsAny<string>(), It.IsAny<DateTime>()))
				.Callback<long, IScriptedEventFreeTextQuestion, string, DateTime>((_, _, value, _) => SavedText = value)
				.Returns(true);
			Event.Setup(x => x.SetFinished()).Callback(() => Finishes++);
			F.World.SetupGet(x => x.ScriptedEvents).Returns(new All<IScriptedEvent> { Event.Object });
			Service = new DiscordRemoteService(F.World.Object, F.Store, () => F.Now, _ => F.Account.Object,
				eventRecipients: account => account == 1 ? Owners : []);
		}

		internal DiscordRemoteResponse Call(string operation, object args) =>
			Service.Process(F.Request("events." + operation) with { Arguments = JsonSerializer.Serialize(args) });

		internal string Prompt()
		{
			var response = Call("show", new { id = 34 });
			Assert.AreEqual("completed", response.Status, response.Text);
			var token = response.Text.Split("prompt ")[1].Split(' ')[0];
			Assert.AreEqual(token, response.EventControls?.Prompt);
			Assert.AreEqual(34L, response.EventControls?.AssignmentId);
			return token;
		}

		internal DiscordRemoteRequest Request(string token, string answer) => F.Request("events.answer") with
		{
			Arguments = JsonSerializer.Serialize(new { id = 34, prompt = token, response = answer })
		};

		internal DiscordRemoteRequest Confirm(DiscordRemoteRequest request)
		{
			var preview = Service.Process(request);
			Assert.AreEqual("confirmation", preview.Status, preview.Text);
			StringAssert.Contains(preview.Text, "Marin");
			Assert.IsNotNull(preview.ConfirmationId);
			Assert.IsNull(preview.EventControls);
			return request with { ConfirmationId = preview.ConfirmationId };
		}
	}

	[TestMethod]
	public void PrivateInbox_ResolvesChoiceThenTextOnTheAssignedCharacterOnceAcrossClients()
	{
		var box = new Inbox();
		var inbox = box.Call("list", new { });
		StringAssert.Contains(inbox.Text, "Marin");
		CollectionAssert.AreEqual(new long[] { 34 }, inbox.EventControls!.Assignments);
		box.F.World.Verify(x => x.TryGetCharacter(It.IsAny<long>(), true), Times.Never);
		var question = box.Call("show", new { id = 34 });
		Assert.AreEqual(DiscordEventPanel.MultipleChoice, question.EventControls!.Panel);
		Assert.AreEqual(1, question.EventControls.Choices);
		box.Answer.SetupGet(x => x.AfterChoiceProg).Returns(box.F.Prog.Object);
		var prompt = box.Prompt();
		var confirmed = box.Confirm(box.Request(prompt, "1"));
		Assert.AreEqual(0, box.Choices);
		var result = box.Service.Process(confirmed);
		Assert.AreEqual("completed", result.Status, result.Text);
		StringAssert.Contains(result.Text, "You receive a key");
		Assert.AreEqual(DiscordEventPanel.Continue, result.EventControls?.Panel);
		var duplicate = box.Service.Process(confirmed);
		Assert.AreEqual("completed", duplicate.Status);
		Assert.IsNull(duplicate.EventControls);
		Assert.AreNotEqual("confirmation", box.Service.Process(box.Request(prompt, "1")).Status);
		Assert.AreEqual(1, box.Choices);
		box.F.Prog.Verify(x => x.ExecuteWithStatus(out It.Ref<object>.IsAny, It.Is<object[]>(a =>
			a.Length == 1 && a[0] == box.Player.Object)), Times.Once);
		box.Choice.Verify(x => x.MarkConsequenceCompleted(), Times.Once);
		Assert.AreEqual(0, box.Finishes);
		Assert.AreEqual(DiscordEventPanel.FreeText, box.Call("show", new { id = 34 }).EventControls?.Panel);
		var next = box.Prompt();
		Assert.AreNotEqual(prompt, next);
		const string response = "A private sentence.\n\"Tomorrow, at noon.\"";
		var last = box.Confirm(box.Request(next, response));
		Assert.IsNull(box.SavedText);
		var completed = box.Service.Process(last);
		StringAssert.Contains(completed.Text, "journal");
		Assert.AreEqual(DiscordEventPanel.Completed, completed.EventControls?.Panel);
		Assert.IsFalse(box.Service.Process(last).Text.Contains(response));
		Assert.AreEqual(response, box.SavedText);
		Assert.AreEqual(1, box.Finishes);
		// Simulate returning from an editor which was open before the Discord confirmation.
		Assert.IsFalse(ScriptedEventSession.SubmitText(box.Event.Object, box.Player.Object, box.Text.Object, "late", box.F.Now));
		Assert.AreEqual(response, box.SavedText);
		Assert.IsTrue(box.F.Store.Invocations.Values.All(x => x.Arguments == "{}" &&
			!x.ResultText.Contains("private sentence") && !x.ResultText.Contains("private invitation") &&
			!x.ResultText.Contains("Marin") && !x.ResultText.Contains("receive a key")));
	}

	[TestMethod]
	public void PrivateInbox_MatchesControlsToPageAndFiltersOtherCharactersBeforePaging()
	{
		var box = new Inbox();
		var events = new All<IScriptedEvent>();
		for (var i = 1; i <= 7; i++)
		{
			var entry = new Mock<IScriptedEvent>();
			entry.SetupGet(x => x.IsReady).Returns(true);
			entry.SetupGet(x => x.Id).Returns(i);
			entry.SetupGet(x => x.CharacterId).Returns(i == 2 ? 99L : 71L);
			entry.SetupGet(x => x.Name).Returns($"Event {i}");
			events.Add(entry.Object);
		}
		box.F.World.SetupGet(x => x.ScriptedEvents).Returns(events);
		var first = box.Call("list", new { });
		Assert.AreEqual(2, first.EventControls?.Pages);
		CollectionAssert.AreEqual(new long[] { 1, 3, 4, 5, 6 }, first.EventControls!.Assignments);
		Assert.IsFalse(first.Text.Contains("Event 2"));
		Assert.IsFalse(first.Text.Contains("Event 7"));
		var last = box.Call("list", new { page = 2 });
		CollectionAssert.AreEqual(new long[] { 7 }, last.EventControls!.Assignments);
		StringAssert.Contains(last.Text, "Event 7");
		Assert.IsNull(box.Call("list", new { page = 3 }).EventControls);
		box.F.World.Verify(x => x.TryGetCharacter(It.IsAny<long>(), true), Times.Never);
	}

	[TestMethod]
	public void PrivateInbox_ChangesToLinkedOwnerOrVisibleNumberingInvalidatePendingConfirmation()
	{
		var box = new Inbox();
		var confirmation = box.Confirm(box.Request(box.Prompt(), "1"));
		box.Owners.Clear();
		Assert.AreEqual("error", box.Service.Process(confirmation).Status);
		Assert.IsFalse(box.Call("list", new { }).Text.Contains("invitation"));
		box.Owners.Add(71, "Marin");
		var other = new Mock<IScriptedEventMultipleChoiceQuestionAnswer>();
		other.SetupGet(x => x.Id).Returns(22);
		other.SetupGet(x => x.DescriptionBeforeChoice).Returns("Decline");
		box.Choice.SetupGet(x => x.Answers).Returns([other.Object, box.Answer.Object]);
		Assert.AreEqual("error", box.Service.Process(confirmation).Status);
		box.Choice.SetupGet(x => x.Answers).Returns([box.Answer.Object]);
		box.Player.SetupGet(x => x.Status).Returns(CharacterStatus.Deceased);
		Assert.AreEqual("error", box.Service.Process(confirmation).Status);
		box.F.Store.Link = null;
		Assert.AreEqual("denied", box.Service.Process(confirmation).Status);
		Assert.AreEqual(0, box.Choices);
	}

	[TestMethod]
	public void PrivateInbox_HiddenChoicesStaffRecoveryAndFutureOrExpiredAssignmentsStayUnavailable()
	{
		var box = new Inbox();
		var hidden = new Mock<IFutureProg>();
		object no = false;
		hidden.Setup(x => x.ExecuteWithStatus(out no, It.IsAny<object[]>())).Returns(true);
		box.Answer.SetupGet(x => x.AnswerFilterProg).Returns(hidden.Object);
		var unavailable = box.Call("show", new { id = 34 });
		Assert.AreNotEqual("completed", unavailable.Status);
		Assert.IsFalse(unavailable.Text.Contains("Accept"));
		box.Answer.SetupGet(x => x.AnswerFilterProg).Returns((IFutureProg?)null);
		box.Event.SetupGet(x => x.EarliestDate).Returns(box.F.Now.AddHours(1));
		Assert.IsFalse(box.Call("list", new { }).Text.Contains("Marin"));
		box.F.Now = box.F.Now.AddHours(1);
		box.Event.SetupGet(x => x.BallotClosesUtc).Returns(box.F.Now.AddSeconds(15));
		var confirmation = box.Confirm(box.Request(box.Prompt(), "1"));
		box.F.Now = box.F.Now.AddSeconds(15);
		Assert.AreEqual("error", box.Service.Process(confirmation).Status);
		Assert.AreEqual(0, box.Choices);
		box.Event.SetupGet(x => x.BallotClosesUtc).Returns((DateTime?)null);
		box.Choices = 1;
		box.Choice.SetupGet(x => x.ConsequenceState).Returns(1);
		StringAssert.Contains(box.Call("show", new { id = 34 }).Text, "Staff");
		Assert.AreEqual(0, box.Finishes);
	}

	[TestMethod]
	public void PrivateInbox_FailedConsequenceNeverContinuesOrReplays()
	{
		var box = new Inbox();
		var failure = new Mock<IFutureProg>();
		box.Answer.SetupGet(x => x.AfterChoiceProg).Returns(failure.Object);
		box.Choice.Setup(x => x.MarkConsequenceUncertain()).Callback(() =>
			box.Choice.SetupGet(x => x.ConsequenceState).Returns(1));
		var confirmation = box.Confirm(box.Request(box.Prompt(), "1"));
		var result = box.Service.Process(confirmation);
		Assert.AreEqual("failed", result.Status);
		StringAssert.Contains(result.Text, "Staff");
		Assert.AreEqual("failed", box.Service.Process(confirmation).Status);
		StringAssert.Contains(box.Call("show", new { id = 34 }).Text, "Staff");
		box.Choice.Verify(x => x.MarkConsequenceUncertain(), Times.Once);
		failure.Verify(x => x.ExecuteWithStatus(out It.Ref<object>.IsAny, It.IsAny<object[]>()), Times.Once);
		Assert.AreEqual(0, box.Finishes);
	}

	[TestMethod]
	public void PrivateInbox_PagesLongQuestionsHonoursConfirmationExpiryAndCanFinishAnInterruptedResult()
	{
		var box = new Inbox();
		box.Choice.SetupGet(x => x.Question).Returns(new string('x', 3500) + " The last word.");
		var page = box.Call("show", new { id = 34, page = 2 });
		StringAssert.Contains(page.Text, "The last word");
		Assert.AreEqual(2, page.EventControls?.Page);
		Assert.AreEqual(2, page.EventControls?.Pages);
		Assert.AreEqual("failed", box.Call("show", new { id = 34, page = 3 }).Status);
		var confirmation = box.Confirm(box.Request(box.Prompt(), "1"));
		box.F.Now = box.F.Now.AddMinutes(3);
		Assert.AreEqual("expired", box.Service.Process(confirmation).Status);
		Assert.AreEqual(0, box.Choices);
		box.Choices = 1;
		box.SavedText = "already answered";
		Assert.AreEqual(DiscordEventPanel.Finish, box.Call("show", new { id = 34 }).EventControls?.Panel);
		var finish = box.Confirm(box.Request(box.Prompt(), "finish"));
		Assert.AreEqual(0, box.Finishes);
		Assert.AreEqual("completed", box.Service.Process(finish).Status);
		Assert.AreEqual(1, box.Finishes);
	}

	[TestMethod]
	public void PrivateInbox_ValidatesTheDecodedAnswerAndPreservesLongUnicodeResponses()
	{
		var box = new Inbox { Choices = 1 };
		var prompt = box.Prompt();
		var text = new string('港', 4000);
		Assert.AreEqual("error", box.Service.Process(box.Request(prompt, text + "x")).Status);
		var request = box.Request(prompt, text);
		Assert.IsTrue(request.Arguments.Length > 8000);
		var wire = DiscordRemoteWire.SerializeRequest(request);
		Assert.IsTrue(wire.Length + 7 < DiscordBridgeProtocol.MaximumPayloadBytes);
		var confirmation = box.Confirm(DiscordRemoteWire.DeserializeRequest(wire));
		Assert.AreEqual("completed", box.Service.Process(confirmation).Status);
		Assert.AreEqual(text, box.SavedText);
	}

	[TestMethod]
	public void PrivateInbox_AlertsRequireASeparateOptInOnTheVerifiedLink()
	{
		var box = new Inbox();
		Assert.IsFalse(box.F.Store.Link!.EventAlertsEnabled);
		StringAssert.Contains(box.Call("alerts", new { enabled = true }).Text, "are on");
		Assert.IsTrue(box.F.Store.Link.EventAlertsEnabled);
		Assert.IsFalse(box.F.Store.Link.NotificationsEnabled);
		Assert.AreEqual("failed", box.Call("alerts", new { enabled = "yes" }).Status);
		Assert.IsTrue(box.F.Store.Link.EventAlertsEnabled);
		box.F.Store.Link = null;
		Assert.AreEqual("denied", box.Call("alerts", new { enabled = true }).Status);
	}
}
