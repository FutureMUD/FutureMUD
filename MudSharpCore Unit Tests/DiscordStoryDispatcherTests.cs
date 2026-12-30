#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.Discord;
using MudSharp.Framework;
using MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DiscordStoryDispatcherTests
{
	private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

	private static FuturemudDatabaseContext NewStore()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString("N"), x => x.EnableNullChecks(false))
			.Options;
		var db = new FuturemudDatabaseContext(options);
		var account = new MudSharp.Models.Account
		{
			Id = 11, AccessStatus = (int)AccountStatus.Normal,
			AuthorityGroup = new AuthorityGroup { Id = 1, AuthorityLevel = (int)PermissionLevel.Player }
		};
		db.DiscordAccountLinks.Add(new DiscordAccountLink
		{
			DiscordUserId = "44001", Account = account, CreatedUtc = Now, EventAlertsEnabled = true
		});
		db.Characters.Add(new MudSharp.Models.Character { Id = 53, AccountId = account.Id, Status = (int)CharacterStatus.Active });
		db.ScriptedEvents.Add(new ScriptedEvent
		{
			Id = 35, CharacterId = 53, IsReady = true, EarliestDate = Now, Name = "Do not disclose me"
		});
		db.SaveChanges();
		return db;
	}

	[TestMethod, TestCategory("Integration"), DoNotParallelize]
	public void Delivery_MySqlReceiptRequiresAnAttemptAndPreservesTheFirstAcknowledgement()
	{
		StoryTestDatabase.Run(db =>
		{
			var id = Guid.NewGuid();
			var dispatch = new DiscordStoryDispatch
			{
				Id = id.ToString("D"), Destination = "445566", NextAttemptUtc = Now,
				ScriptedEvent = new ScriptedEvent { Name = "An invitation", EarliestDate = Now }
			};
			db.DiscordStoryDispatches.Add(dispatch);
			db.SaveChanges();

			DiscordStoryDispatcher.Acknowledge(db, id, Now);
			db.Entry(dispatch).Reload();
			Assert.IsNull(dispatch.DeliveredUtc);
			Assert.AreEqual(Now, dispatch.NextAttemptUtc);

			dispatch.Attempts = 1;
			dispatch.NextAttemptUtc = DiscordStoryDispatcher.NextAttempt(1, Now);
			db.SaveChanges();
			db.ChangeTracker.Clear();
			var received = Now.AddSeconds(1);
			DiscordStoryDispatcher.Acknowledge(db, id, received);
			DiscordStoryDispatcher.Acknowledge(db, id, Now.AddMinutes(1));
			var saved = db.DiscordStoryDispatches.AsNoTracking().Single(x => x.Id == dispatch.Id);
			Assert.AreEqual(received, saved.DeliveredUtc);
			Assert.AreEqual(1, saved.Attempts);
			Assert.IsNull(saved.NextAttemptUtc);
			var world = new Mock<IFuturemud>(MockBehavior.Strict).Object;
			Assert.AreEqual(0, DiscordStoryDispatcher.Claim(world, db, Now.AddHours(1)).Count);
		});
	}

	[TestMethod]
	public void Delivery_OnlySelectsDueCopiesAndKeepsOneIdUntilTheRetryLimit()
	{
		using var db = NewStore();
		var world = new Mock<IFuturemud>(MockBehavior.Strict).Object;
		db.ScriptedEvents.AddRange(
			new ScriptedEvent { Id = 36, CharacterId = 53, IsReady = false, EarliestDate = Now },
			new ScriptedEvent { Id = 37, CharacterId = 53, IsReady = true, EarliestDate = Now, IsTemplate = true },
			new ScriptedEvent { Id = 38, CharacterId = 53, IsReady = true, EarliestDate = Now, IsFinished = true },
			new ScriptedEvent { Id = 39, CharacterId = 53, IsReady = true, EarliestDate = Now, BallotClosesUtc = Now },
			new ScriptedEvent { Id = 40, CharacterId = 54, IsReady = true, EarliestDate = Now });
		db.SaveChanges();
		Assert.AreEqual(0, DiscordStoryDispatcher.Claim(world, db, Now.AddSeconds(-1)).Count);
		var delivery = DiscordStoryDispatcher.Claim(world, db, Now).Single();
		Assert.AreEqual(44001UL, delivery.Destination);
		Assert.AreEqual("event", delivery.Kind);
		Assert.IsFalse(delivery.Text.Contains("Do not disclose"));
		Assert.AreEqual(0, DiscordStoryDispatcher.Claim(world, db, Now.AddSeconds(29)).Count);
		var now = Now;
		for (var i = 0; i < 7; i++)
		{
			db.ChangeTracker.Clear();
			var next = db.DiscordStoryDispatches.Single().NextAttemptUtc;
			Assert.IsTrue(next > now);
			now = next.Value;
			Assert.AreEqual(delivery, DiscordStoryDispatcher.Claim(world, db, now).Single());
		}

		Assert.IsNull(db.DiscordStoryDispatches.Single().NextAttemptUtc);
		Assert.AreEqual(0, DiscordStoryDispatcher.Claim(world, db, Now.AddDays(1)).Count);
	}

	[TestMethod]
	[DataRow("optout")]
	[DataRow("unlink")]
	[DataRow("closed")]
	[DataRow("finished")]
	[DataRow("archived")]
	[DataRow("differentaccount")]
	[DataRow("differentdiscord")]
	public void PendingDm_RevalidatesAssignmentAndLinkOnEveryRetry(string change)
	{
		using var db = NewStore();
		var world = new Mock<IFuturemud>(MockBehavior.Strict).Object;
		var link = db.DiscordAccountLinks.Single();
		link.EventAlertsEnabled = false;
		db.SaveChanges();
		Assert.AreEqual(0, DiscordStoryDispatcher.Claim(world, db, Now).Count);
		link.EventAlertsEnabled = true;
		db.SaveChanges();
		Assert.AreEqual(1, DiscordStoryDispatcher.Claim(world, db, Now).Count);
		switch (change)
		{
			case "optout": link.EventAlertsEnabled = false; break;
			case "unlink": db.DiscordAccountLinks.Remove(link); break;
			case "closed": db.ScriptedEvents.Single().BallotClosesUtc = Now.AddSeconds(30); break;
			case "finished": db.ScriptedEvents.Single().IsFinished = true; break;
			case "archived": db.Characters.Single().IsArchived = true; break;
			case "differentaccount": db.Characters.Single().AccountId = 22; break;
			case "differentdiscord":
				db.DiscordAccountLinks.Remove(link);
				db.DiscordAccountLinks.Add(new DiscordAccountLink
				{
					DiscordUserId = "44002", AccountId = 11, EventAlertsEnabled = true
				});
				break;
		}

		db.SaveChanges();
		db.ChangeTracker.Clear();
		Assert.AreEqual(0, DiscordStoryDispatcher.Claim(world, db, Now.AddSeconds(30)).Count);
		Assert.IsNull(db.DiscordStoryDispatches.Single().NextAttemptUtc);
	}

	[TestMethod]
	public void BoardMirrors_RequireConsistentlyPublicReadersAndOnlyCopyTitleAndContent()
	{
		Assert.IsFalse(DiscordStoryDispatcher.PublicViews(5, []));
		Assert.IsFalse(DiscordStoryDispatcher.PublicViews(0, [0]));
		Assert.IsFalse(DiscordStoryDispatcher.PublicViews(5, [5, null]));
		Assert.IsFalse(DiscordStoryDispatcher.PublicViews(5, [5, 9]));
		Assert.IsTrue(DiscordStoryDispatcher.PublicViews(5, [5, 5]));
		var post = new BoardPost
		{
			Title = "New #2notice#0", Content = "A public message.", AuthorName = "Secret",
			AuthorFullDescription = "Private description", AuthorShortDescription = "A stranger"
		};
		Assert.AreEqual("New notice\n\nA public message.", DiscordStoryDispatcher.PublicText(post));
		post.Content = new string('x', 9000);
		var text = DiscordStoryDispatcher.PublicText(post);
		Assert.IsTrue(text.Length <= 6000);
		StringAssert.EndsWith(text, "[Read the full post in game.]");
	}

	[TestMethod]
	public void BoardMirrors_QueueNewPostsOnlyAndCancelOnRouteChangesBeforeSending()
	{
		using var db = NewStore();
		db.DiscordAccountLinks.Single().EventAlertsEnabled = false;
		var board = new Board { Id = 456, Name = "Announcements", DiscordChannelId = "888" };
		db.BoardPosts.Add(new BoardPost { Board = board, Title = "Old", Content = "Not backfilled." });
		db.SaveChanges();
		Assert.AreEqual(0, db.DiscordStoryDispatches.Count());
		var next = new BoardPost { Board = board, Title = "New", Content = "New item." };
		DiscordStoryDispatcher.QueuePost(db, next, "888", Now);
		db.SaveChanges();
		Assert.AreEqual(next.Id, db.DiscordStoryDispatches.Single().BoardPostId);
		board.DiscordChannelId = "999";
		db.SaveChanges();
		db.ChangeTracker.Clear();
		var world = new Mock<IFuturemud>(MockBehavior.Strict).Object;
		Assert.AreEqual(0, DiscordStoryDispatcher.Claim(world, db, Now).Count);
		Assert.IsNull(db.DiscordStoryDispatches.Single().NextAttemptUtc);
	}
}
