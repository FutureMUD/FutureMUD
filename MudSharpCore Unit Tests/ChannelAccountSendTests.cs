#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Communication;
using MudSharp.Database;
using MudSharp.Discord;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ChannelAccountSendTests
{
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void SendAccount_EligibleLiveOrCachedSpeaker_LoadsNoCharacters(bool cached)
	{
		using var database = CreateDatabase();
		database.Context.Characters.Add(new Db.Character { Id = 1, AccountId = 7 });
		database.Context.SaveChanges();

		var fixture = new ChannelFixture();
		var speaker = fixture.Character(20, fixture.Sender);
		(cached ? fixture.Cached : fixture.Live).Add(speaker);
		fixture.AllowSpeaker(speaker);

		Assert.IsTrue(fixture.Channel.Send(fixture.Sender, "hello from Discord"));

		fixture.AssertDeliveredBy(speaker);
		fixture.World.Verify(x => x.TryGetCharacter(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);
		fixture.World.Verify(x => x.LoadAllPlayerCharacters(), Times.Never);
	}

	[TestMethod]
	public void SendAccount_ColdSpeaker_LoadsOnlyOwnedCandidatesThroughFirstEligibleCharacter()
	{
		using var database = CreateDatabase();
		database.Context.Characters.AddRange(
			new Db.Character { Id = 1, AccountId = 8 },
			new Db.Character { Id = 2, AccountId = 7, IsArchived = true },
			new Db.Character { Id = 3, AccountId = 7, Guest = new Db.Guest() },
			new Db.Character { Id = 4, AccountId = 7, NpcsCharacter = { new Db.Npc { Id = 400 } } },
			new Db.Character { Id = 10, AccountId = 7 },
			new Db.Character { Id = 12, AccountId = 7 },
			new Db.Character { Id = 20, AccountId = 7 },
			new Db.Character { Id = 30, AccountId = 7 },
			new Db.Character { Id = 40, AccountId = 7 });
		database.Context.SaveChanges();
		database.Context.ChangeTracker.Clear();

		var fixture = new ChannelFixture();
		var online = fixture.Character(10, fixture.Sender);
		var cached = fixture.Character(12, fixture.Sender);
		var denied = fixture.Character(20, fixture.Sender);
		var allowed = fixture.Character(30, fixture.Sender);
		fixture.Live.Add(online);
		fixture.Cached.Add(online);
		fixture.Cached.Add(cached);
		fixture.World.Setup(x => x.TryGetCharacter(20, true)).Returns(denied);
		fixture.World.Setup(x => x.TryGetCharacter(30, true)).Returns(allowed);
		fixture.AllowSpeaker(allowed, candidate =>
		{
			if (candidate.Id == 12)
			{
				fixture.Cached.Add(fixture.Character(13, fixture.Listener.Account));
			}
		});

		Assert.IsTrue(fixture.Channel.Send(fixture.Sender, "hello from Discord"));

		CollectionAssert.AreEqual(new long[] { 10, 12, 20, 30 }, fixture.SpeakerChecks);
		fixture.World.Verify(x => x.TryGetCharacter(20, true), Times.Once);
		fixture.World.Verify(x => x.TryGetCharacter(30, true), Times.Once);
		fixture.World.Verify(x => x.TryGetCharacter(It.IsAny<long>(), It.IsAny<bool>()), Times.Exactly(2));
		fixture.World.Verify(x => x.LoadAllPlayerCharacters(), Times.Never);
		fixture.AssertDeliveredBy(allowed);
	}

	[TestMethod]
	public void SendAccount_NoOwnedSpeaker_DoesNotLoadOrSendOnBehalfOfAnotherAccount()
	{
		using var database = CreateDatabase();
		database.Context.Characters.Add(new Db.Character { Id = 1, AccountId = 8 });
		database.Context.SaveChanges();

		var fixture = new ChannelFixture();
		fixture.AllowSpeaker(fixture.Listener);

		Assert.IsFalse(fixture.Channel.Send(fixture.Sender, "hello from Discord"));

		Assert.IsEmpty(fixture.SpeakerChecks);
		fixture.World.Verify(x => x.TryGetCharacter(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);
		fixture.World.Verify(x => x.LoadAllPlayerCharacters(), Times.Never);
		fixture.Discord.VerifyNoOtherCalls();
		fixture.ListenerOutput.VerifyNoOtherCalls();
	}

	private static InMemoryDatabaseTestScope CreateDatabase() => new(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
		.UseInMemoryDatabase(Guid.NewGuid().ToString("N"), options => options.EnableNullChecks(false))
		.Options);

	private sealed class ChannelFixture
	{
		private readonly Mock<IFutureProg> _speakerProg = new();
		private readonly Mock<IFutureProg> _listenerProg = new();

		public ChannelFixture()
		{
			var progs = new All<IFutureProg>();
			_speakerProg.SetupGet(x => x.Id).Returns(1);
			_listenerProg.SetupGet(x => x.Id).Returns(2);
			progs.Add(_speakerProg.Object);
			progs.Add(_listenerProg.Object);
			World.SetupGet(x => x.FutureProgs).Returns(progs);
			World.SetupGet(x => x.Characters).Returns(Live);
			World.SetupGet(x => x.CachedActors).Returns(Cached);
			World.SetupGet(x => x.DiscordConnection).Returns(Discord.Object);
			Listener = Character(100, Mock.Of<IAccount>(x => x.Id == 8));
			Mock.Get(Listener).SetupGet(x => x.OutputHandler).Returns(ListenerOutput.Object);
			Live.Add(Listener);
			Channel = new Channel(new Db.Channel
			{
				Id = 1,
				ChannelName = "Wiznet",
				ChannelColour = Telnet.Red.Name,
				ChannelSpeakerProgId = 1,
				ChannelListenerProgId = 2,
				Mode = (int)ChannelSpeakerNameMode.AccountName,
				DiscordChannelId = 123
			}, World.Object);
		}

		public Mock<IFuturemud> World { get; } = new();
		public Mock<IDiscordConnection> Discord { get; } = new();
		public Mock<IOutputHandler> ListenerOutput { get; } = new();
		public All<ICharacter> Live { get; } = new();
		public All<ICharacter> Cached { get; } = new();
		public IAccount Sender { get; } = Mock.Of<IAccount>(x => x.Id == 7 && x.Name == "Staffer");
		public ICharacter Listener { get; }
		public Channel Channel { get; }
		public List<long> SpeakerChecks { get; } = [];

		public ICharacter Character(long id, IAccount account) =>
			Mock.Of<ICharacter>(x => x.Id == id && x.Account == account);

		public void AllowSpeaker(ICharacter speaker, Action<ICharacter>? onCheck = null)
		{
			_speakerProg.Setup(x => x.ExecuteBool(false, It.IsAny<object[]>()))
				.Returns((bool _, object[] args) =>
				{
					var candidate = (ICharacter)args[0];
					SpeakerChecks.Add(candidate.Id);
					onCheck?.Invoke(candidate);
					return ReferenceEquals(candidate, speaker);
				});
			_listenerProg.Setup(x => x.ExecuteBool(It.Is<object[]>(args =>
				args.Length == 2 && args[0] == Listener && args[1] == speaker))).Returns(true);
		}

		public void AssertDeliveredBy(ICharacter speaker)
		{
			_listenerProg.Verify(x => x.ExecuteBool(It.Is<object[]>(args =>
				args.Length == 2 && args[0] == Listener && args[1] == speaker)), Times.Once);
			ListenerOutput.Verify(x => x.Send(It.Is<string>(text => text.RawText() == "[Wiznet: Staffer] Hello from Discord."),
				true, false), Times.Once);
			Discord.Verify(x => x.NotifyInGameChannelUsed("Wiznet", 123, "Staffer", "Hello from Discord."), Times.Once);
		}
	}
}
