#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Property;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
[DoNotParallelize]
public class PropertyCreationTests
{
	private readonly Mock<IFuturemud> _world = BuilderWorkflowRegressionTests.World();
	private readonly Mock<ICharacter> _actor;
	private readonly All<IProperty> _properties = new();
	private readonly All<IBankAccount> _accounts = new();
	private readonly IClan _clan = Mock.Of<IClan>(x => x.Id == 12 && x.FrameworkItemType == "Clan" &&
		x.Names == new[] { "Alder", "Alder Council", "Council" });

	public PropertyCreationTests()
	{
		_actor = BuilderWorkflowRegressionTests.Actor(_world.Object);
		_actor.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(true);
		var room = Mock.Of<IRoom>(x => x.Id == 22);
		_actor.SetupGet(x => x.Location).Returns(room);
		_world.SetupGet(x => x.Rooms).Returns(new All<IRoom> { room });
		_world.SetupGet(x => x.BankAccounts).Returns(_accounts);
		var currency = new Mock<ICurrency>();
		var value = 100m;
		currency.Setup(x => x.TryGetBaseCurrency("100 crowns", out value)).Returns(true);
		var calendar = Mock.Of<ICalendar>(x => x.CurrentDateTime == MudDateTime.Never);
		var zone = Mock.Of<IEconomicZone>(x => x.Id == 21 && x.Name == "Port District" &&
			x.Gameworld == _world.Object && x.Currency == currency.Object && x.FinancialPeriodReferenceCalendar == calendar &&
			x.ConveyancingRooms == new[] { room });
		_world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone });
		_world.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		_world.SetupGet(x => x.Clans).Returns(new All<IClan>
		{
			_clan,
			Mock.Of<IClan>(x => x.Id == 13 && x.Names == new[] { "Council", "Oak" }),
			Mock.Of<IClan>(x => x.Id == 14 && x.Names == new[] { "Template" } && x.IsTemplate)
		});
		_world.SetupGet(x => x.Properties).Returns(_properties);
		_world.Setup(x => x.Add(It.IsAny<IProperty>())).Callback<IProperty>(property => _properties.Add(property));
	}

	private void Create(string owner, PermissionLevel permission = PermissionLevel.Admin)
	{
		var command = $"property edit new \"Market Hall\" \"Port District\" \"100 crowns\" {owner}".TrimEnd();
		Assert.IsTrue(PropertyModule.Instance.Commands.TCommands["property"]
			.Execute(_actor.Object, command, CharacterState.Awake, permission));
	}

	private void AssertCreated(InMemoryDatabaseTestScope db, IFrameworkItem owner, IBankAccount? account)
	{
		var property = _properties.Single();
		_actor.Verify(x => x.AddEffect(It.Is<BuilderEditingEffect<IProperty>>(e => e.EditingItem == property)), Times.Once);
		var share = property.PropertyOwners.Single();
		Assert.AreSame(owner, share.Owner);
		Assert.AreEqual(1m, share.ShareOfOwnership);
		Assert.AreSame(account, share.RevenueAccount);

		var title = db.Context.Properties.AsNoTracking().Single();
		Assert.AreEqual(property.Id, title.Id);
		Assert.AreEqual("Market Hall", title.Name);
		Assert.AreEqual(100m, title.LastSaleValue);
		var stored = db.Context.PropertyOwners.AsNoTracking().Single();
		Assert.AreEqual(title.Id, stored.PropertyId);
		Assert.AreEqual(owner.Id, stored.FrameworkItemId);
		Assert.AreEqual(owner.FrameworkItemType, stored.FrameworkItemType);
		Assert.AreEqual(1m, stored.ShareOfOwnership);
		Assert.AreEqual(account?.Id, stored.RevenueAccountId);

		// Exercise the real load constructor from a fresh, untracked persistence graph.
		var reloaded = new Property(db.Context.Properties.AsNoTracking().Include(x => x.PropertyOwners)
			.Include(x => x.PropertyLocations).Single(), _world.Object);
		Assert.AreEqual(title.Id, reloaded.Id);
		Assert.AreEqual("Market Hall", reloaded.Name);
		Assert.AreEqual(22L, reloaded.PropertyLocations.Single().Id);
		var reloadedOwner = reloaded.PropertyOwners.Single();
		Assert.AreEqual(owner.Id, reloadedOwner.OwnerId);
		Assert.AreSame(owner, reloadedOwner.Owner);
		Assert.AreEqual(1M, reloadedOwner.ShareOfOwnership);
		Assert.AreSame(account, reloadedOwner.RevenueAccount);
	}

	private void AssertRejected(InMemoryDatabaseTestScope db)
	{
		Assert.IsFalse(db.Context.Properties.Any());
		Assert.IsFalse(db.Context.PropertyOwners.Any());
		Assert.IsFalse(db.Context.PropertyLocations.Any());
		Assert.IsFalse(db.Context.VirtualCashBalances.Any());
		_world.Verify(x => x.Add(It.IsAny<IProperty>()), Times.Never);
		_actor.VerifyGet(x => x.Location, Times.Never);
		_actor.Verify(x => x.RemoveAllEffects<BuilderEditingEffect<IProperty>>(
			It.IsAny<Predicate<BuilderEditingEffect<IProperty>>>(), It.IsAny<bool>()), Times.Never);
		_actor.Verify(x => x.AddEffect(It.IsAny<IEffect>()), Times.Never);
	}

	[TestMethod]
	[DataRow("clan alder")]
	[DataRow("CLAN \"Alder Council\"")]
	public void PropertyEditNew_ExistingClan_CreatesSoleOwnerWithoutRevenueAccount(string owner)
	{
		using var db = new InMemoryDatabaseTestScope();
		using var handle = new FMDB();
		Create(owner);
		AssertCreated(db, _clan, null);
	}

	[TestMethod]
	[DataRow("")]
	[DataRow("clan")]
	[DataRow("clan \"\"")]
	[DataRow("clan Unknown")]
	[DataRow("clan Ald")]
	[DataRow("clan Council")]
	[DataRow("clan Template")]
	[DataRow("clan Alder clan Oak")]
	[DataRow("Alder")]
	public void PropertyEditNew_InvalidOrMissingOwner_RejectsBeforeMutation(string owner)
	{
		using var db = new InMemoryDatabaseTestScope();
		using var handle = new FMDB();
		var output = BuilderWorkflowImprovementTests.Capture(_actor);
		Create(owner);
		AssertRejected(db);
		Assert.IsFalse(string.IsNullOrWhiteSpace(output.Single()));
	}

	[TestMethod]
	[DataRow("clan Alder")]
	[DataRow("PORT:123")]
	public void PropertyEditNew_Player_CannotCreateTitle(string owner)
	{
		using var db = new InMemoryDatabaseTestScope();
		using var handle = new FMDB();
		_actor.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(false);
		Create(owner, PermissionLevel.Any);
		AssertRejected(db);
	}

	[TestMethod]
	[DataRow("PORT:123", true)]
	[DataRow("PORT:124", true)]
	[DataRow("PORT:125", false)]
	[DataRow("PORT:126", false)]
	[DataRow("PORT:0", false)]
	[DataRow("PORT:123 extra", false)]
	public void PropertyEditNew_BankReference_RequiresActiveCharacterOrClanAccount(string reference, bool valid)
	{
		using var db = new InMemoryDatabaseTestScope();
		using var handle = new FMDB();
		var character = Mock.Of<ICharacter>(x => x.Id == 27 && x.FrameworkItemType == "Character");
		_world.Setup(x => x.TryGetCharacter(27, true)).Returns(character);
		var accounts = new[]
		{
			Account(123, _clan), Account(124, character), Account(125, Mock.Of<IShop>()),
			Account(126, _clan, BankAccountStatus.Closed)
		};
		foreach (var account in accounts) _accounts.Add(account);
		var bank = Mock.Of<IBank>(x => x.Id == 8 && x.Name == "Harbour Bank" && x.Code == "PORT" &&
			x.BankAccounts == accounts);

		// Bank.FindBankAccount resolves codes against the first registered game.
		var game = TestObjectFactory.CreateUninitialized<Futuremud>();
		typeof(Futuremud).GetField("_banks", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(game, new All<IBank> { bank });
		var games = (List<Futuremud>)Futuremud.Games;
		games.Insert(0, game);
		try
		{
			Create(reference);
		}
		finally
		{
			games.Remove(game);
		}

		if (!valid)
		{
			AssertRejected(db);
			return;
		}

		var expected = reference == "PORT:123" ? accounts[0] : accounts[1];
		AssertCreated(db, expected.AccountOwner, expected);
	}

	[TestMethod]
	public void PropertyEditNew_BanklessClan_CanAssignAndPersistRevenueAccountLater()
	{
		using var db = new InMemoryDatabaseTestScope();
		using var handle = new FMDB();
		Create("clan Alder");
		AssertCreated(db, _clan, null);

		_actor.SetupGet(x => x.ClanMemberships).Returns(new[]
		{
			Mock.Of<IClanMembership>(x => x.Clan == _clan && x.NetPrivileges == ClanPrivilegeType.CanManageClanProperty)
		});
		var account = new Mock<IBankAccount>();
		account.SetupGet(x => x.Id).Returns(1123L);
		account.SetupGet(x => x.AccountNumber).Returns(123);
		account.SetupGet(x => x.AccountOwner).Returns(_clan);
		account.SetupGet(x => x.AccountStatus).Returns(BankAccountStatus.Active);
		account.SetupGet(x => x.Currency).Returns(_world.Object.EconomicZones.Single().Currency);
		account.Setup(x => x.IsAuthorisedAccountUser(_actor.Object)).Returns(true);
		var bank = Mock.Of<IBank>(x => x.Id == 8 && x.Name == "Harbour Bank" && x.Code == "PORT" &&
			x.BankAccounts == new[] { account.Object });
		account.SetupGet(x => x.Bank).Returns(bank);
		_accounts.Add(account.Object);
		var game = TestObjectFactory.CreateUninitialized<Futuremud>();
		typeof(Futuremud).GetField("_banks", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(game, new All<IBank> { bank });
		var games = (List<Futuremud>)Futuremud.Games;
		games.Insert(0, game);
		try
		{
			Assert.IsTrue(PropertyModule.Instance.Commands.TCommands["property"].Execute(_actor.Object,
				"property setbank #1 PORT:123", CharacterState.Awake, PermissionLevel.Admin));
		}
		finally
		{
			games.Remove(game);
		}

		var share = (PropertyOwner)_properties.Single().PropertyOwners.Single();
		Assert.AreSame(account.Object, share.RevenueAccount);
		share.Save();
		db.Context.SaveChanges();
		var stored = db.Context.PropertyOwners.AsNoTracking().Single();
		Assert.AreEqual(account.Object.Id, stored.RevenueAccountId);
		var reloadedOwner = new PropertyOwner(stored, _world.Object);
		Assert.AreSame(account.Object, reloadedOwner.RevenueAccount);
		Assert.AreSame(_clan, reloadedOwner.Owner);
	}

	private static IBankAccount Account(int number, IFrameworkItem owner, BankAccountStatus status = BankAccountStatus.Active)
	{
		return Mock.Of<IBankAccount>(x => x.Id == number + 1000 && x.AccountNumber == number &&
			x.AccountOwner == owner && x.AccountStatus == status);
	}
}
