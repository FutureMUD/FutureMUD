#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Community.Boards;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Auctions;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Economy.Shops;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MySqlConnector;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass, DoNotParallelize]
public class MaintenanceHistoryMySqlTests
{
	private static readonly DateTime Now = new(2026, 12, 10, 6, 0, 0, DateTimeKind.Utc);
	private static readonly DateTime Old = Now.AddDays(-400);

	[TestMethod, TestCategory("Integration")]
	public void Retention_UsesNativeOwnersAndDurableClaimsAcrossDisposalAndReload()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_MAINTENANCE_HISTORY_CONNECTION");
		if (string.IsNullOrWhiteSpace(connection))
			Assert.Inconclusive("Requires a fresh disposable local fm_maintenance_history_ seeded copy with two characters.");
		var builder = new MySqlConnectionStringBuilder(connection);
		Assert.IsTrue(builder.Server is "127.0.0.1" or "localhost" &&
		              builder.Database.StartsWith("fm_maintenance_history_", StringComparison.OrdinalIgnoreCase));
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			Assert.IsFalse(db.Database.GetPendingMigrations().Any());
			Assert.IsFalse(db.CharacterLogs.Any() || db.ShopperLogs.Any() || db.AuctionHouses.Any() ||
			               db.RestaurantOrders.Any() || db.RestaurantTableSessions.Any() ||
			               db.HospitalServiceRequests.Any() || db.Characters.Any(x => x.HasRetainedAttribution),
				"Requires a dedicated unused copy of a stock world.");
			var owner = db.Characters.Where(x => x.AccountId != null)
				.Select(x => new { x.Id, Account = x.AccountId!.Value }).First();
			var other = db.Characters.Where(x => x.AccountId == null).Select(x => x.Id).First();
			var room = db.Rooms.Select(x => x.Id).First();
			var zone = db.EconomicZones.Select(x => new { x.Id, x.CurrencyId }).First();
			var world = new Mock<IFuturemud>();
			var calendar = Mock.Of<ICalendar>(x => x.CurrentDateTime == MudDateTime.Never);
			var currency = Mock.Of<ICurrency>(x => x.Id == zone.CurrencyId);
			var economicZone = Mock.Of<IEconomicZone>(x => x.Id == zone.Id && x.Gameworld == world.Object &&
				x.Currency == currency && x.FinancialPeriodReferenceCalendar == calendar);
			world.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
			world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { economicZone });
			world.SetupGet(x => x.Rooms).Returns(new All<IRoom> { Mock.Of<IRoom>(x => x.Id == room) });
			world.SetupGet(x => x.BankAccounts).Returns(new All<IBankAccount>());
			world.SetupGet(x => x.Characters).Returns(new All<ICharacter>());
			world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { currency });
			world.SetupGet(x => x.Items).Returns(new All<IGameItem>());
			world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
			world.SetupGet(x => x.Boards).Returns(new All<IBoard>());
			world.SetupGet(x => x.Calendars).Returns(new All<ICalendar>());

			CheckLogs(db, owner.Id, owner.Account, other, room);
			CheckShoppers(db, world.Object);
			Assert.IsFalse(db.Characters.Any(x => x.HasRetainedAttribution), "Diagnostic and command history leaves no marker.");
			using (var rollback = db.Database.BeginTransaction())
			{
				ServerMaintenanceJobs.PreserveAttribution(db, [owner.Id, other]);
				Assert.AreEqual(2, db.Characters.Count(x => x.HasRetainedAttribution));
				rollback.Rollback();
			}
			Assert.IsFalse(db.Characters.Any(x => x.HasRetainedAttribution));
			CheckAuctions(db, world, economicZone, room, owner.Id, other);
			CheckRestaurants(db, world, economicZone, owner.Id, other);
			CheckBookings(db, world, economicZone, owner.Id, other);
			world.Verify(x => x.TryGetCharacter(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	private static void CheckLogs(FuturemudDatabaseContext db, long owner, long account, long other, long room)
	{
		Db.CharacterLog Log(long character, bool player, DateTime time, long? loggedBy = null) =>
			new() { AccountId = loggedBy, CharacterId = character, RoomId = room,
				Command = "Synthetic", Time = time, IsPlayerCharacter = player };
		var viaOwner = Log(owner, true, Old);
		var viaRecord = Log(other, true, Old, account);
		var boundary = Log(other, true, Now.AddDays(-15));
		db.CharacterLogs.AddRange(viaOwner, viaRecord, boundary, Log(other, true, Old));
		db.CharacterLogs.AddRange(Enumerable.Range(0, 501).Select(_ => Log(other, false, Old)));
		db.SaveChanges();
		db.ChangeTracker.Clear();
		var holds = new MaintenanceRetention(15, null, [account], null);
		StringAssert.Contains(ServerMaintenanceJobs.CommandLogs(db, holds, true, Now, false).Summary, "1 command");
		Assert.AreEqual(505, db.CharacterLogs.Count());
		ServerMaintenanceJobs.CommandLogs(db, holds, true, Now, true);
		Assert.AreEqual(3, db.CharacterLogs.Count(x => x.IsPlayerCharacter));
		Assert.IsTrue(db.CharacterLogs.Any(x => x.Id == viaOwner.Id));
		Assert.IsTrue(db.CharacterLogs.Any(x => x.Id == viaRecord.Id));
		ServerMaintenanceJobs.CommandLogs(db, holds with { HeldAccountIds = [] }, true, Now, true);
		Assert.AreEqual(boundary.Id, db.CharacterLogs.Single(x => x.IsPlayerCharacter).Id);
		var latest = db.CharacterLogs.Where(x => !x.IsPlayerCharacter).Max(x => x.Id);
		StringAssert.Contains(ServerMaintenanceJobs.CommandLogs(db, holds, false, Now, true).Summary, "More remain");
		Assert.AreEqual(latest, db.CharacterLogs.Single(x => !x.IsPlayerCharacter).Id);
		ServerMaintenanceJobs.CommandLogs(db, holds, false, Now, true);
		Assert.AreEqual(boundary.Id, db.CharacterLogs.Single().Id);

		// One page is entirely held. Equal timestamps must not trap the next pass on that page.
		db.CharacterLogs.AddRange(Enumerable.Range(0, 1000).Select(_ => Log(owner, false, Old)));
		db.SaveChanges();
		var afterHeld = Log(other, false, Old);
		db.CharacterLogs.Add(afterHeld);
		db.SaveChanges();
		db.ChangeTracker.Clear();
		var heldPage = ServerMaintenanceJobs.CommandLogs(db, holds, false, Now, true);
		Assert.AreEqual(afterHeld.Id, heldPage.Cursor);
		Assert.AreEqual(1001, db.CharacterLogs.Count(x => !x.IsPlayerCharacter));
		var end = ServerMaintenanceJobs.CommandLogs(db, holds, false, Now, true, heldPage.Cursor);
		Assert.AreEqual(0L, end.Cursor);
		Assert.AreEqual(1000, db.CharacterLogs.Count(x => !x.IsPlayerCharacter));
		Assert.IsFalse(db.CharacterLogs.Any(x => x.Id == afterHeld.Id));
		// A vanished scan anchor is safe, and releasing the hold allows subsequent passes.
		Assert.AreEqual(0L, ServerMaintenanceJobs.CommandLogs(db, holds, false, Now, true, afterHeld.Id).Cursor);
		var cursorless = ServerMaintenanceJobs.CommandLogs(db, holds with { HeldAccountIds = [] }, false, Now, true);
		Assert.IsTrue(cursorless.MoreWork);
		Assert.AreEqual(0L, cursorless.Cursor);
		Assert.IsFalse(ServerMaintenanceJobs.CommandLogs(db, holds with { HeldAccountIds = [] }, false, Now, true).MoreWork);
		Assert.AreEqual(boundary.Id, db.CharacterLogs.Single().Id);
	}

	private static void CheckShoppers(FuturemudDatabaseContext db, IFuturemud world)
	{
		var shoppers = db.Shoppers.OrderBy(x => x.Id).Select(x => x.Id).Take(2).ToArray();
		Assert.HasCount(2, shoppers);
		var logs = new List<Db.ShopperLog>();
		foreach (var shopper in shoppers)
		{
			foreach (var type in new[] { "noshop", "skipped", "noshop", "skipped", "buy", "finish", "start" })
				logs.Add(new() { ShopperId = shopper, LogType = type, DateTime = Old, MudDateTime = "Never", LogEntry = "test" });
		}
		db.ShopperLogs.AddRange(logs);
		db.SaveChanges();
		db.ChangeTracker.Clear();
		var job = ServerMaintenanceJobs.Create(world).Single(x => x.Key == "shopperlogs");
		var task = new ServerMaintenanceService(world, TimeProvider.System, [job],
			new Dictionary<string, Db.ServerMaintenanceTask>(), _ => { }).Tasks.Single() with
		{
			Retention = new MaintenanceRetention(90, 2, null, null)
		};
		StringAssert.Contains(ServerMaintenanceJobs.ShopperLogs(db, task, Now, false).Summary, "6 shopper");
		Assert.AreEqual(14, db.ShopperLogs.Count());
		ServerMaintenanceJobs.ShopperLogs(db, task, Now, true);
		foreach (var shopper in shoppers)
		{
			var group = logs.Where(x => x.ShopperId == shopper).OrderBy(x => x.Id).ToArray();
			var kept = new[] { group[2].Id, group[3].Id, group[5].Id, group[6].Id };
			CollectionAssert.AreEqual(kept, db.ShopperLogs.Where(x => x.ShopperId == shopper)
				.OrderBy(x => x.Id).Select(x => x.Id).ToArray());
		}
		ServerMaintenanceJobs.ShopperLogs(db, task with { Retention = task.Retention! with { MinimumPerShopper = 0 } }, Now, true);
		Assert.AreEqual(4, db.ShopperLogs.Count());
		Assert.IsTrue(db.ShopperLogs.All(x => x.LogType == "noshop" || x.LogType == "skipped"));

		db.ShopperLogs.AddRange(Enumerable.Range(0, 501).Select(_ => new Db.ShopperLog
		{
			ShopperId = shoppers[0], LogType = "buy", DateTime = Old, MudDateTime = "Never", LogEntry = "test"
		}));
		db.SaveChanges();
		db.ChangeTracker.Clear();
		task = task with { Retention = task.Retention! with { MinimumPerShopper = 0 } };
		var full = ServerMaintenanceJobs.ShopperLogs(db, task, Now, true);
		Assert.IsTrue(full.MoreWork);
		Assert.AreEqual(shoppers[0], full.Cursor, "Normal schedules must give other shoppers a turn.");
		Assert.AreEqual(0L, full.BacklogCursor, "The first shopper still has an eligible entry.");
		Assert.AreEqual(5, db.ShopperLogs.Count());
		ServerMaintenanceJobs.ShopperLogs(db, task with { Cursor = full.BacklogCursor!.Value }, Now, true);
		Assert.AreEqual(4, db.ShopperLogs.Count());
	}

	private static void CheckAuctions(FuturemudDatabaseContext db, Mock<IFuturemud> world, IEconomicZone zone, long room,
		long owner, long other)
	{
		var estate = new Db.Estate { EconomicZoneId = zone.Id, CharacterId = owner,
			EstateStatus = (int)EstateStatus.Liquidating, EstateStartTime = "Never" };
		db.Estates.Add(estate);
		db.SaveChanges();
		var sale = MaintenanceHistoryTests.Sale() with { SellerId = owner, SoldToId = other, RecordedUtc = Old };
		var unsold = sale with { SellerId = estate.Id, SellerType = "Estate", Sold = false, SoldToId = 0, SalePrice = 0 };
		var legacy = unsold.SaveToXml();
		legacy.Attribute("recordedutc")!.Remove();
		var house = new Db.AuctionHouse
		{
			Name = "Test market", EconomicZoneId = zone.Id, AuctionHouseRoomId = room, DefaultListingTime = 3600,
			Definition = new XElement("Definition", legacy, sale.SaveToXml(),
				(sale with { PaidOutAtTime = false, AssetId = 8 }).SaveToXml(),
				(sale with { RecordedUtc = Now, AssetId = 9 }).SaveToXml()).ToString()
		};
		db.AuctionHouses.Add(house);
		db.SaveChanges();
		db.ChangeTracker.Clear();
		AuctionHouse.StampLegacyResults(db, Old);
		AuctionHouse.StampLegacyResults(db, Now);
		AuctionHouse Load()
		{
			var saved = db.AuctionHouses.AsNoTracking().Include(x => x.EstateEvidence).Single(x => x.Id == house.Id);
			Assert.AreEqual(Old, saved.LegacyResultsRecordedUtc);
			var loaded = new AuctionHouse(saved, world.Object);
			world.SetupGet(x => x.AuctionHouses).Returns(new All<IAuctionHouse> { loaded });
			return loaded;
		}

		var current = Load();
		Assert.AreEqual(Old, current.AuctionResults.First().RecordedUtc);
		var asset = Mock.Of<IGameItem>(x => x.Id == 7 && x.FrameworkItemType == "GameItem");
		string Run(bool apply) => AuctionHouse.PruneResults(world.Object, 0L, Now, apply).Summary;
		StringAssert.Contains(Run(false), "2 results and 0 obsolete");
		Assert.AreEqual(4, current.AuctionResults.Count());
		Assert.IsFalse(db.EstateAuctionEvidence.Any());
		var replacement = house.Definition + " ";
		db.AuctionHouses.Where(x => x.Id == house.Id).ExecuteUpdate(s => s.SetProperty(x => x.Definition, replacement));
		StringAssert.Contains(Run(true), "diverged");
		Assert.IsFalse(db.Characters.Any(x => x.HasRetainedAttribution));
		current = Load();
		StringAssert.Contains(Run(true), "2 results and 0 obsolete");
		Assert.AreEqual(2, db.Characters.Count(x => x.HasRetainedAttribution));
		foreach (var loaded in new[] { current, Load() })
		{
			Assert.AreEqual(2, loaded.AuctionResults.Count());
			Assert.IsTrue(loaded.AuctionResults.Any(x => x.AssetId == 8 && !x.PaidOutAtTime));
			Assert.IsTrue(loaded.AuctionResults.Any(x => x.AssetId == 9));
			Assert.IsTrue(loaded.HasExpiredEstateResult(estate.Id, asset, true));
			Assert.IsTrue(loaded.HasExpiredEstateResult(estate.Id, asset, false));
			Assert.IsFalse(loaded.HasExpiredEstateResult(estate.Id + 1, asset, true));
		}
		db.Estates.Where(x => x.Id == estate.Id).ExecuteUpdate(s => s.SetProperty(x => x.EstateStatus, (int)EstateStatus.Finalised));
		StringAssert.Contains(Run(true), "1 obsolete");
		Assert.IsFalse(db.EstateAuctionEvidence.Any());
		Assert.IsFalse(Load().HasExpiredEstateResult(estate.Id, asset, false));

		var bulk = new XElement("Definition", Enumerable.Range(1000, 101)
			.Select(id => (sale with { AssetId = id }).SaveToXml())).ToString();
		db.AuctionHouses.Where(x => x.Id == house.Id).ExecuteUpdate(s => s.SetProperty(x => x.Definition, bulk));
		current = Load();
		var first = AuctionHouse.PruneResults(world.Object, 0, Now, true);
		Assert.IsTrue(first.MoreWork);
		Assert.AreEqual(0L, first.BacklogCursor);
		Assert.AreEqual(1, current.AuctionResults.Count());
		Assert.IsFalse(AuctionHouse.PruneResults(world.Object, first.Cursor, Now, true).MoreWork);
		Assert.IsFalse(Load().AuctionResults.Any());
	}

	private static void CheckRestaurants(FuturemudDatabaseContext db, Mock<IFuturemud> world, IEconomicZone zone,
		long owner, long other)
	{
		var shop = new Db.Shop { Name = "Test restaurant", CurrencyId = zone.Currency.Id, EconomicZoneId = zone.Id,
			ShopType = "Restaurant", EmployeeRecords = "<Employees/>", Restaurant = new Db.Restaurant() };
		var goods = new Db.Merchandise { Name = "test product", ItemProtoId = 1, Shop = shop };
		var menu = new Db.RestaurantMenuItem { Restaurant = shop.Restaurant, Merchandise = goods };
		db.RestaurantMenuItems.Add(menu);
		db.SaveChanges();
		var session = new Db.RestaurantTableSession
		{
			RestaurantShopId = shop.Id, TableGameItemId = 55, CreatedAtUtc = Old,
			LastUpdatedAtUtc = Old.AddDays(1), ClosedAtUtc = Old.AddDays(1),
			Status = (int)RestaurantTableSessionStatus.Closed,
			Participants = { new() { CharacterId = owner, JoinedAtUtc = Old, Accepted = true } }
		};
		db.RestaurantTableSessions.Add(session);
		db.SaveChanges();

		Db.RestaurantOrder Order(bool dineIn = false)
		{
			var row = MaintenanceHistoryTests.Served();
			row.RestaurantShopId = shop.Id;
			row.RestaurantTableSessionId = dineIn ? session.Id : null;
			row.RestaurantMenuItemId = menu.Id;
			row.OrderType = (int)(dineIn ? RestaurantOrderType.DineIn : RestaurantOrderType.Takeaway);
			row.OrdererCharacterId = owner;
			row.RecipientCharacterId = other;
			row.Payments.Single().PayerCharacterId = owner;
			db.RestaurantOrders.Add(row);
			return row;
		}
		var takeaway = Order();
		db.SaveChanges();
		Assert.AreEqual(session.Id, takeaway.Id, "The fixture requires the colliding table and takeaway roots.");
		var dineIn = Order(true);
		var unpaid = Order();
		unpaid.Status = (int)RestaurantOrderStatus.Cancelled;
		unpaid.RevenueRecognised = false;
		Db.GameItem MakeItem() => new()
		{
			GameItemProtoId = 1, EffectData = "<Effects/>", SurfaceLiquidData = "", MaterialId = 1
		};
		var rack = MakeItem();
		var tray = MakeItem();
		var plate = MakeItem();
		db.GameItems.AddRange(rack, plate, tray);
		db.SaveChanges();
		plate.ContainerId = tray.Id;
		dineIn.ProducedItems.Add(new Db.RestaurantOrderItem
		{
			GameItemId = plate.Id, Role = (int)RestaurantOrderItemRole.ServingContainer, Delivered = true,
			CreatedAtUtc = dineIn.CreatedAtUtc, DeliveredAtUtc = dineIn.ServedAtUtc
		});
		db.RestaurantStorageContainers.Add(new Db.RestaurantStorageContainer
			{ RestaurantShopId = shop.Id, GameItemId = rack.Id, Roles = (int)RestaurantStorageRole.Servingware });
		db.SaveChanges();
		db.ChangeTracker.Clear();
		Restaurant Load()
		{
			var stored = db.Shops.AsNoTrackingWithIdentityResolution().AsSplitQuery()
				.Include(x => x.Merchandises)
				.Include(x => x.Restaurant).ThenInclude(x => x.MenuItems)
				.Include(x => x.Restaurant).ThenInclude(x => x.Orders).ThenInclude(x => x.Payments)
				.Include(x => x.Restaurant).ThenInclude(x => x.Orders).ThenInclude(x => x.ProducedItems)
				.Include(x => x.Restaurant).ThenInclude(x => x.TableSessions).ThenInclude(x => x.Participants)
				.Single(x => x.Id == shop.Id);
			var live = new Restaurant(stored, world.Object);
			world.SetupGet(x => x.Shops).Returns(new All<IShop> { live });
			return live;
		}

		var current = Load();
		var stale = (RestaurantOrder)current.Orders.Single(x => x.Id == takeaway.Id);
		string Run(bool apply) => Restaurant.PruneHistory(world.Object, 0L, Now, apply).Summary;
		StringAssert.Contains(Run(false), "1 order, 1 payment and 0 tables");
		Assert.AreEqual(3, db.RestaurantOrders.Count());
		Assert.AreEqual(3, current.Orders.Count());
		var mismatched = db.RestaurantOrders.Where(x => x.Id == takeaway.Id);
		mismatched.ExecuteUpdate(s => s.SetProperty(x => x.Quantity, 2));
		StringAssert.Contains(Run(true), "0 orders");
		Assert.AreEqual(3, db.RestaurantOrders.Count());
		mismatched.ExecuteUpdate(s => s.SetProperty(x => x.Quantity, 1));
		StringAssert.Contains(Run(true), "Refunds ended for 1");
		Assert.AreEqual(2, db.RestaurantPayments.Count());
		Assert.AreEqual(2, current.Orders.Count());
		Assert.AreEqual(1, current.TableSessions.Count());
		var founder = Mock.Of<ICharacter>(x => x.IsAdministrator(PermissionLevel.JuniorAdmin));
		var refund = current.RefundOrder(founder, founder, stale, 1M, null!);
		Assert.IsFalse(refund.Success);
		StringAssert.Contains(refund.Message, "no longer available");
		current = Load();
		Assert.AreEqual(2, current.Orders.Count());
		StringAssert.Contains(Run(false), "0 orders");
		db.GameItems.Where(x => x.Id == plate.Id).ExecuteUpdate(s => s.SetProperty(x => x.ContainerId, rack.Id));
		StringAssert.Contains(Run(true), "1 order, 1 payment and 1 table");
		Assert.IsEmpty(current.TableSessions);
		Assert.AreEqual(unpaid.Id, current.Orders.Single().Id);
		Assert.AreEqual(unpaid.Id, Load().Orders.Single().Id);
		Assert.AreEqual(1, db.RestaurantPayments.Count());
		Assert.IsFalse(db.RestaurantOrderItems.Any() || db.RestaurantTableParticipants.Any());
		Assert.AreEqual(rack.Id, db.GameItems.Find(plate.Id)!.ContainerId);
	}

	private static void CheckBookings(FuturemudDatabaseContext db, Mock<IFuturemud> world, IEconomicZone zone,
		long owner, long other)
	{
		var hospital = new Hospital(zone, null, "Retention test hospital");
		var theatre = world.Object.Rooms.First().Id;
		var definition = new HospitalService(hospital, "Bandage", HospitalServiceType.Binding, 0);
		hospital.AddService(definition);
		world.SetupGet(x => x.Hospitals).Returns(new All<IHospital> { hospital });

		HospitalServiceRequest Request(string notes = "")
		{
			var saved = new Db.HospitalServiceRequest
			{
				HospitalId = hospital.Id, HospitalServiceId = definition.Id, RequesterId = owner, PatientId = other,
				CreatedAtUtc = Old, CompletedAtUtc = Old.AddDays(1), LastUpdatedAtUtc = Old.AddDays(1),
				PaymentMethod = (int)HospitalPaymentMethod.Waived, Status = (int)HospitalServiceRequestStatus.Completed,
				OperatingTheatreRoomId = theatre, OperationalNotes = notes
			};
			db.HospitalServiceRequests.Add(saved);
			db.SaveChanges();
			var request = new HospitalServiceRequest(saved, hospital);
			hospital.AddServiceRequest(request);
			return request;
		}

		EmploymentActiveTask Book(HospitalServiceRequest request, bool completed)
		{
			var task = (EmploymentActiveTask)hospital.Employment.TaskBoard.CreateActiveTask(
				$"Test {request.Id}", new EmploymentActionPlan([new HospitalServiceActionStep(hospital, request)]), null,
				idempotencyKey: $"hospital-request:{request.Id}");
			request.EmploymentTaskId = task.Id;
			request.Save();
			db.SaveChanges();
			if (completed)
			{
				task.MarkStep(0, EmploymentActionStepStatus.Completed, new EmploymentActionStepOperationalState(
					OperationalPayload: $"hospitalservice;hospital={hospital.Id};request={request.Id};type=Binding;completed=True",
					SelectedResources: $"hospitalservice:request={request.Id};patient={other};service={definition.Id}"));
			}
			return task;
		}

		var done = Request();
		var task = Book(done, true);
		var pending = Request();
		Book(pending, false);
		var shared = Request();
		Book(shared, true);
		hospital.Employment.TaskBoard.CreateActiveTask("Another owner",
			new EmploymentActionPlan([new HospitalServiceActionStep(hospital, shared)]), null);
		var offline = Request("Recovery on return for patient instance #3");
		var superseding = Request();
		var cutoff = DateTime.UtcNow.AddDays(2);
		var savedTask = db.EmploymentActiveTasks.AsNoTracking().Single(x => x.PublicId == task.Id.ToString("D"));
		var plan = savedTask.EmploymentActionPlanId;
		var entryCount = db.EmploymentRegisterEntries.Count();
		Assert.IsGreaterThan(0, entryCount);
		db.ChangeTracker.Clear();

		const string property = "HospitalRequestId";
		var steps = db.EmploymentActionSteps.Where(x => x.EmploymentActionPlanId == plan);
		var original = steps.Select(x => new { x.BoardText, Request = EF.Property<long?>(x, property) }).Single();
		Assert.AreEqual(done.Id, original.Request);
		steps.ExecuteUpdate(s => s.SetProperty(x => EF.Property<long?>(x, property), (long?)null)
			.SetProperty(x => x.BoardText, "bad"));
		MaintenanceResult Run(bool apply) => Hospital.PruneHistory(world.Object, 0L, cutoff, apply);
		Assert.IsTrue(Run(true).Retry);
		Assert.AreEqual(5, db.HospitalServiceRequests.Count());
		steps.ExecuteUpdate(s => s.SetProperty(x => x.BoardText, original.BoardText));
		StringAssert.Contains(Run(false).Summary, "need indexing");
		Assert.IsNull(steps.Select(x => EF.Property<long?>(x, property)).Single());
		var indexed = Run(true);
		StringAssert.Contains(indexed.Summary, "indexed");
		Assert.IsTrue(indexed.MoreWork);
		Assert.AreEqual(done.Id, steps.Select(x => EF.Property<long?>(x, property)).Single());
		Assert.AreEqual(savedTask.ProvenanceJson,
			db.EmploymentActiveTasks.AsNoTracking().Single(x => x.Id == savedTask.Id).ProvenanceJson);
		var adminStep = new Db.EmploymentActionStepRecord
		{
			StepType = (int)EmploymentActionStepType.ActiveTaskAdministration,
			BoardText = System.Text.Json.JsonSerializer.Serialize(new { Operation = "Inspect", TaskId = savedTask.PublicId })
		};
		var adminPlan = new Db.EmploymentActionPlanRecord
		{
			Name = "Other administrative work", EmploymentHostStateId = savedTask.EmploymentHostStateId,
			Steps = { adminStep }
		};
		db.EmploymentActionPlans.Add(adminPlan);
		db.SaveChanges();
		db.ChangeTracker.Clear();
		StringAssert.Contains(Run(true).Summary, "0 requests", "A separate task administration step still points at the booking.");
		db.EmploymentActionSteps.Where(x => x.Id == adminStep.Id).ExecuteUpdate(s => s.SetProperty(x => x.BoardText, "{"));
		StringAssert.Contains(Run(true).Summary, "0 requests", "An unreadable administration target must hold the booking.");
		Assert.AreEqual(5, db.HospitalServiceRequests.Count());
		Assert.AreEqual(1, db.EmploymentActionPlans.Where(x => x.Id == adminPlan.Id).ExecuteDelete());
		StringAssert.Contains(Run(false).Summary, "1 request and 1 private");
		Assert.AreEqual(5, hospital.ServiceRequests.Count());
		Assert.AreEqual(4, hospital.Employment.TaskBoard.ActiveTasks.Count);
		StringAssert.Contains(Run(true).Summary, "1 request and 1 private");
		Assert.AreEqual(3, hospital.Employment.TaskBoard.ActiveTasks.Count);
		Assert.IsNull(hospital.RequestById(done.Id.ToString()));
		Assert.IsFalse(db.EmploymentActiveTasks.Any(x => x.Id == savedTask.Id));
		Assert.IsFalse(db.EmploymentActiveTaskStepStates.Any(x => x.EmploymentActiveTaskId == savedTask.Id));
		Assert.IsFalse(db.EmploymentActionPlans.Any(x => x.Id == plan) || steps.Any());
		Assert.AreEqual(entryCount, db.EmploymentRegisterEntries.Count());
		var reload = new Hospital(db.Hospitals.AsNoTracking().AsSplitQuery().Include(x => x.Services)
			.Include(x => x.ServiceRequests).Single(x => x.Id == hospital.Id), world.Object);
		world.SetupGet(x => x.Hospitals).Returns(new All<IHospital> { reload });
		StringAssert.Contains(Run(true).Summary, "0 requests");
		Assert.IsTrue(reload.HasUnloadedEmployment, "Inspection must not hydrate an employment host.");
		CollectionAssert.AreEquivalent(new[] { pending.Id, shared.Id, offline.Id, superseding.Id },
			reload.ServiceRequests.Select(x => x.Id).ToArray());
		Assert.AreEqual(3, reload.Employment.TaskBoard.ActiveTasks.Count);
		Assert.IsTrue(reload.Employment.TaskBoard.ActiveTasks.All(x => x.Provenance.RecoveryIssue is null));
		StringAssert.Contains(Run(true).Summary, "0 requests");
	}
}
