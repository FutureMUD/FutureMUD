#nullable enable

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Helpers;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shops;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MySqlConnector;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	[TestMethod, TestCategory("Integration"), DoNotParallelize]
	[DataRow(false)]
	[DataRow(true)]
	public void FloatSweepMySql_ChangeAndDestinationSurviveEitherCommitOutcome(bool toBank)
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_SHOP_FLOAT_MYSQL");
		if (string.IsNullOrWhiteSpace(connection))
			Assert.Inconclusive("Supply a disposable seeded f12_shop_float_ MySQL copy with a character, room and item.");
		var settings = new MySqlConnectionStringBuilder(connection);
		Assert.IsTrue(settings.Server is "localhost" or "127.0.0.1" &&
			settings.Database.StartsWith("f12_shop_float_", StringComparison.OrdinalIgnoreCase),
			"Till verification only writes to a local f12_shop_float_ test database.");
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			using var session = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			var zoneRow = db.EconomicZones.OrderBy(x => x.Id).Select(x => new { x.Id, x.CurrencyId }).First();
			var user = Character(db.Characters.Min(x => x.Id), "Test manager", administrator: true);
			var room = Room(db.Rooms.Min(x => x.Id), "Test counter");
			var money = Currency(zoneRow.CurrencyId);
			var division = new Mock<ICurrencyDivision>();
			division.SetupGet(x => x.Patterns).Returns([new Regex(@"(\d+)d$")]);
			division.SetupGet(x => x.BaseUnitConversionRate).Returns(1M);
			money.SetupGet(x => x.CurrencyDivisions).Returns([division.Object]);
			var large = Mock.Of<ICoin>(x => x.Id == 1 && x.Value == 100M);
			var small = Mock.Of<ICoin>(x => x.Id == 2 && x.Value == 1M);
			money.SetupGet(x => x.Coins).Returns([large, small]);
			var world = Gameworld(money.Object, new Dictionary<long, ICharacter> { [user.Object.Id] = user.Object },
				[room.Object]);
			user.SetupGet(x => x.Gameworld).Returns(world.Object);
			world.SetupGet(x => x.SaveManager).Returns(new SaveManager());
			world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
			var zone = new Mock<IEconomicZone>();
			var place = new Mock<IZone>();
			place.Setup(x => x.DateTime(It.IsAny<ICalendar>())).Returns(MudDateTime.Never);
			room.Setup(x => x.DateTime(It.IsAny<ICalendar>())).Returns(MudDateTime.Never);
			zone.SetupGet(x => x.ZoneForTimePurposes).Returns(place.Object);
			zone.SetupGet(x => x.Id).Returns(zoneRow.Id);
			zone.SetupGet(x => x.Currency).Returns(money.Object);
			world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone.Object });

			// Only the newly inserted records participate in this transfer.
			var token = Guid.NewGuid().ToString("N");
			var bankRow = new Db.Bank
			{
				Name = $"Cash test {token}", Code = $"T{token[..6]}", EconomicZoneId = zoneRow.Id,
				PrimaryCurrencyId = zoneRow.CurrencyId, MaximumBankAccountsPerCustomer = 2
			};
			bankRow.BankCurrencyReserves.Add(new Db.BankCurrencyReserve { CurrencyId = zoneRow.CurrencyId, Amount = 150M });
			var accountRow = new Db.BankAccount
			{
				Name = "Current", Bank = bankRow, AccountNumber = 1, CurrentBalance = 10M,
				BankAccountType = new Db.BankAccountType { Name = "Test", CustomerDescription = "Test", Bank = bankRow },
				AccountCreationDate = "Never", AccountStatus = (int)BankAccountStatus.Active,
				AuthorisedBankPaymentItems = string.Empty
			};
			var shopRow = new Db.Shop
			{
				Name = $"Till test {token}", ExpectedCashBalance = 100M, ShopType = "Permanent",
				EconomicZoneId = zoneRow.Id, CurrencyId = zoneRow.CurrencyId, EmployeeRecords = "<Employees/>",
				BankAccount = accountRow, IsTrading = true
			};
			var sample = db.GameItemComponents.AsNoTracking().OrderBy(x => x.Id).First();
			var item = db.GameItems.AsNoTracking().Single(x => x.Id == sample.GameItemId);
			item.Id = 0;
			db.GameItems.Add(item);
			db.Shops.Add(shopRow);
			db.SaveChanges();
			var component = new Db.GameItemComponent
			{
				GameItemId = item.Id, GameItemComponentProtoId = sample.GameItemComponentProtoId,
				GameItemComponentProtoRevision = sample.GameItemComponentProtoRevision,
				Definition = $"""<Definition Currency="{money.Object.Id}"><Coins><Coin Id="1" Count="1"/></Coins></Definition>"""
			};
			db.GameItemComponents.Add(component);
			shopRow.ShopsTills.Add(new Db.ShopsTill { GameItemId = item.Id });
			shopRow.ShopsStoreroomRooms.Add(new Db.ShopsStoreroomRoom { RoomId = room.Object.Id });
			db.SaveChanges();

			var accounts = new All<IBankAccount>();
			var types = new All<IBankAccountType>();
			world.SetupGet(x => x.BankAccounts).Returns(accounts);
			world.SetupGet(x => x.BankAccountTypes).Returns(types);
			world.Setup(x => x.Add(It.IsAny<IBankAccountType>())).Callback<IBankAccountType>(x => types.Add(x));
			world.Setup(x => x.Add(It.IsAny<IBankAccount>())).Callback<IBankAccount>(x => accounts.Add(x));
			var bank = new MudSharp.Economy.Banking.Bank(bankRow, world.Object);
			var account = accounts.Single();
			var till = Item(item.Id, "test currency");
			till.SetupGet(x => x.Gameworld).Returns(world.Object);
			var pile = new CurrencyGameItemComponent(component, null!, till.Object);
			till.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
			till.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile);
			room.SetupGet(x => x.GameItems).Returns([till.Object]);
			money.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), 65M))
				.Returns(new Dictionary<ICurrencyPile, Dictionary<ICoin, int>> { [pile] = new() { [large] = 1 } });
			var exact = true;
			money.Setup(x => x.FindCoinsForAmount(35M, out exact)).Returns(new Dictionary<ICoin, int> { [small] = 35 });
			IPermanentShop shop = new PermanentShop(shopRow, world.Object);
			world.SetupGet(x => x.Shops).Returns(new All<IShop> { shop });
			_ = shop.Employment;
			var hostId = db.EmploymentHostStates.Single(x => x.HostType == "Shop" && x.HostId == shop.Id).Id;
			var command = toBank ? "sweep 35d to bank" : "sweep 35d to funds";

			void CheckMoney(bool committed)
			{
				world.Object.SaveManager.Flush();
				using var fresh = FMDB.BeginIndependentScope();
				using var reader = new FMDB();
				var saved = FMDB.Context;
				var count = committed ? 1 : 0;
				var deposited = toBank && committed ? 65M : 0M;
				var funds = !toBank && committed ? 65M : 0M;
				var expectedRemaining = committed ? 35M : 100M;
				var stored = saved.GameItemComponents.AsNoTracking().Single(x => x.Id == component.Id);
				var reloaded = new CurrencyGameItemComponent(stored, null!, till.Object);
				Assert.AreEqual(expectedRemaining, pile.TotalValue);
				Assert.AreEqual(expectedRemaining, reloaded.TotalValue);
				Assert.AreEqual(committed ? 35 : 1, reloaded.Coins.Single().Item2);
				Assert.AreEqual(expectedRemaining, shop.ExpectedCashBalance);
				Assert.AreEqual(expectedRemaining, saved.Shops.Single(x => x.Id == shop.Id).ExpectedCashBalance);
				Assert.AreEqual(10M + deposited, account.CurrentBalance);
				Assert.AreEqual(account.CurrentBalance, saved.BankAccounts.Single(x => x.Id == account.Id).CurrentBalance);
				Assert.AreEqual(150M + deposited, bank.CurrencyReserves[money.Object]);
				Assert.AreEqual(150M + deposited, saved.BankCurrencyReserves.Single(x => x.BankId == bank.Id).Amount);
				Assert.AreEqual(toBank ? count : 0, saved.BankAccountTransactions.Count(x => x.BankAccountId == account.Id));
				Assert.AreEqual(funds, VirtualCashLedger.Balance(shop, money.Object));
				Assert.AreEqual(toBank ? 0 : count, VirtualCashLedger.LedgerEntries(shop).Count());
				Assert.HasCount(count, shop.BusinessLedger.Entries);
				Assert.HasCount(count, shop.EmploymentRegister.Entries);
				Assert.AreEqual(count, saved.EmploymentLedgerEntries.Count(x => x.EmploymentHostStateId == hostId));
				Assert.AreEqual(count, saved.EmploymentRegisterEntries.Count(x => x.EmploymentHostStateId == hostId));
			}

			foreach (var committed in new[] { false, true })
			{
				using var fault = new TillCommitFault(hostId, committed);
				var result = ShopFloatCommands.Execute(user.Object, shop, new StringStack(command));
				Assert.IsTrue(fault.Injected, result);
				StringAssert.Contains(result, committed ? "Transferred" : "could not be saved");
				CheckMoney(committed);
			}

			StringAssert.Contains(ShopFloatCommands.Execute(user.Object, shop, new StringStack(command)), "No cash was moved");
			CheckMoney(true);
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	// Simulate a lost commit reply on either side of the provider's real COMMIT.
	private sealed class TillCommitFault : IObserver<DiagnosticListener>, IObserver<KeyValuePair<string, object?>>, IDisposable
	{
		private readonly long _host;
		private readonly string _event;
		private readonly List<IDisposable> _subscriptions = [];
		public bool Injected { get; private set; }

		public TillCommitFault(long host, bool after)
		{
			_host = host;
			_event = (after ? RelationalEventId.TransactionCommitted : RelationalEventId.TransactionCommitting).Name!;
			_subscriptions.Add(DiagnosticListener.AllListeners.Subscribe(this));
		}

		public void OnNext(DiagnosticListener value)
		{
			if (value.Name == "Microsoft.EntityFrameworkCore")
				_subscriptions.Add(value.Subscribe(this, name => name == _event));
		}

		public void OnNext(KeyValuePair<string, object?> notification)
		{
			if (Injected || notification.Key != _event ||
			    notification.Value is not DbContextEventData { Context: FuturemudDatabaseContext db } ||
			    !db.ChangeTracker.Entries<Db.EmploymentLedgerEntryRecord>().Any(x => x.Entity.EmploymentHostStateId == _host))
				return;
			Injected = true;
			throw new IOException("Simulated till settlement interruption.");
		}

		public void OnCompleted() { }
		public void OnError(Exception error) => throw error;
		public void Dispose()
		{
			foreach (var subscription in _subscriptions) subscription.Dispose();
		}
	}
}
