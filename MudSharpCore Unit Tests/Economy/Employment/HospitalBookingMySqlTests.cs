#nullable enable

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using MudSharp.Construction;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.GameItems.Decorators;
using MudSharp.Planes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Framework.Save;
using MySqlConnector;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	[TestMethod, TestCategory("Integration")]
	public void HospitalBookingMySql_LastCardUseRecoversEitherOutcomeOfAnInterruptedCommit()
	{
		var connection = HospitalTestConnection();
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			using var fixture = new HospitalConsentFixture(useCurrentDatabase: true);
			var db = FMDB.Context;
			var (source, component) = PrepareHospitalBookingRows(db, fixture);
			var (account, card) = GiveNativeHospitalCard(fixture, 1, source, component);
			var hospital = fixture.Hospital.Object;
			var state = db.EmploymentHostStates.Single(x => x.HostType == "Hospital" && x.HostId == hospital.Id);

			void AttemptBooking(BookingFault fault)
			{
				fixture.Offers.Clear();
				var proposal = fixture.Offer("with card");
				using var interruption = new BookingInterruption(hospital.Id, state.Id, fault);
				proposal.Accept();
				proposal.Accept();
				Assert.IsTrue(interruption.Injected, $"No {fault} observed. {fixture.PayerOutput.Last()}");
				hospital.Gameworld.SaveManager.Flush();
			}

			foreach (var fault in new[] { BookingFault.Request, BookingFault.Task, BookingFault.Register, BookingFault.BeforeCommit })
			{
				AttemptBooking(fault);
				StringAssert.Contains(fixture.PayerOutput.Last(), "No payment was taken");
				Assert.IsEmpty(fixture.Requests);
				Assert.IsEmpty(hospital.TaskBoard.ActiveTasks);
				Assert.IsEmpty(hospital.EmploymentRegister.Entries);
				Assert.AreEqual(100M, account.CurrentBalance);
				Assert.AreEqual(100M, account.Bank.CurrencyReserves[hospital.Currency]);
				Assert.AreEqual(1, card.CurrentUsesRemaining);
				Assert.IsTrue(account.IsAuthorisedPaymentItem(card));
				Mock.Get(card.Parent).Verify(x => x.Delete(), Times.Never);
				Assert.IsFalse(db.HospitalServiceRequests.Any(x => x.HospitalId == hospital.Id));
				Assert.IsFalse(db.EmploymentActionPlans.Any(x => x.EmploymentHostStateId == state.Id));
				Assert.IsFalse(db.EmploymentActiveTasks.Any(x => x.EmploymentHostStateId == state.Id));
				Assert.IsFalse(db.EmploymentRegisterEntries.Any(x => x.EmploymentHostStateId == state.Id));
				Assert.IsFalse(db.BankAccountTransactions.Any(x => x.BankAccountId == account.Id));
				var unchanged = db.BankAccounts.AsNoTracking().Single(x => x.Id == account.Id);
				Assert.AreEqual(100M, unchanged.CurrentBalance);
				Assert.AreEqual(source.AuthorisedBankPaymentItems, unchanged.AuthorisedBankPaymentItems);
				Assert.AreEqual(component.Definition, db.GameItemComponents.AsNoTracking().Single(x => x.Id == card.Id).Definition);
				Assert.AreEqual(0M, VirtualCashLedger.Balance(hospital, hospital.Currency));
				Assert.IsEmpty(VirtualCashLedger.LedgerEntries(hospital));
			}

			AttemptBooking(BookingFault.AfterCommit);
			var request = fixture.Requests.Single();
			var task = hospital.TaskBoard.ActiveTasks.Single();
			Assert.AreEqual(task.Id, request.EmploymentTaskId);
			Assert.AreEqual(task.CorrelationId, hospital.EmploymentRegister.Entries.Single().CorrelationId);
			var saved = db.HospitalServiceRequests.AsNoTracking().Single(x => x.HospitalId == hospital.Id);
			Assert.AreEqual(request.Id, saved.Id);
			Assert.AreEqual(12M, saved.AmountPaid);
			Assert.AreEqual(0M, saved.DebtCharged);
			Assert.AreEqual("arm", saved.ProcedureParameters);
			Assert.AreEqual(task.Id.ToString("D"), saved.EmploymentTaskId);
			Assert.AreEqual(saved.EmploymentTaskId, db.EmploymentActiveTasks.AsNoTracking()
				.Single(x => x.EmploymentHostStateId == state.Id).PublicId);
			Assert.AreEqual(task.CorrelationId.ToString("D"), db.EmploymentRegisterEntries.AsNoTracking()
				.Single(x => x.EmploymentHostStateId == state.Id).CorrelationId);
			var persistedAccount = db.BankAccounts.AsNoTracking().Single(x => x.Id == account.Id);
			Assert.AreEqual(86M, persistedAccount.CurrentBalance);
			Assert.AreEqual(86M, account.CurrentBalance);
			Assert.AreEqual(88M, account.Bank.CurrencyReserves[hospital.Currency]);
			Assert.AreEqual(string.Empty, persistedAccount.AuthorisedBankPaymentItems);
			Assert.AreEqual(2, db.BankAccountTransactions.Count(x => x.BankAccountId == account.Id));
			Assert.AreEqual(12M, VirtualCashLedger.Balance(hospital, hospital.Currency));
			Assert.AreEqual(12M, VirtualCashLedger.LedgerEntries(hospital).Single().Amount);
			StringAssert.Contains(db.GameItemComponents.AsNoTracking().Single(x => x.Id == card.Id).Definition,
				"<UsesRemaining>0</UsesRemaining>");
			Assert.IsFalse(account.IsAuthorisedPaymentItem(card));
			Mock.Get(card.Parent).Verify(x => x.Delete(), Times.Once);
			StringAssert.Contains(fixture.PayerOutput.Last(), $"#{request.Id}");
			StringAssert.Contains(fixture.PatientOutput.Last(), $"#{request.Id}");
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	[TestMethod, TestCategory("Integration")]
	public void HospitalBookingMySql_ImplantPlanCardAndDispatchCommitTogetherEvenWithALostReply()
	{
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = HospitalTestConnection();
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			using var visit = new ImplantVisit(useCurrentDatabase: true);
			var fixture = visit.Desk;
			var db = FMDB.Context;
			var (source, component) = PrepareHospitalBookingRows(db, fixture);
			var (account, card) = GiveNativeHospitalCard(fixture, 1, source, component);
			visit.Surgery.PatientBody.SetupGet(x => x.ExternalItems).Returns([card.Parent]);
			visit.Surgery.Theatre.SetupGet(x => x.Id).Returns(db.Rooms.OrderBy(x => x.Id).Select(x => x.Id).Skip(1).First());
			var hospital = fixture.Hospital.Object;
			var state = db.EmploymentHostStates.Single(x => x.HostType == "Hospital" && x.HostId == hospital.Id);
			foreach (var service in visit.Services)
			{
				var record = new HospitalService(hospital, service.Name, service.ServiceType, service.Price);
				Mock.Get(service).SetupGet(x => x.Id).Returns(record.Id);
			}

			visit.Choose("", "1", "1", "2", "1", "7", "1", "1", "1");
			foreach (var fault in new[] { BookingFault.Task, BookingFault.BeforeCommit, BookingFault.AfterCommit })
			{
				var preview = visit.Input("checkout with card");
				Assert.IsNotNull(visit.Draft!.Quote, preview);
				Assert.AreEqual(37M, visit.Draft.Quote.Value.Service.Price);
				Assert.AreEqual(100M, account.CurrentBalance);
				using var interruption = new BookingInterruption(hospital.Id, state.Id, fault);
				var message = visit.Input("confirm");
				Assert.IsTrue(interruption.Injected, $"No {fault} observed. {message}");
				hospital.Gameworld.SaveManager.Flush();
				if (fault == BookingFault.AfterCommit) break;
				StringAssert.Contains(message, "No payment was taken");
				Assert.IsEmpty(fixture.Requests);
				Assert.IsEmpty(hospital.TaskBoard.ActiveTasks);
				Assert.IsFalse(db.HospitalServiceRequests.Any(x => x.HospitalId == hospital.Id));
				Assert.IsFalse(db.EmploymentActiveTasks.Any(x => x.EmploymentHostStateId == state.Id));
				Assert.IsFalse(db.BankAccountTransactions.Any(x => x.BankAccountId == account.Id));
				Assert.AreEqual(100M, account.CurrentBalance);
				Assert.AreEqual(1, card.CurrentUsesRemaining);
				Assert.IsTrue(account.IsAuthorisedPaymentItem(card));
				Assert.AreEqual(0M, VirtualCashLedger.Balance(hospital, hospital.Currency));
			}

			visit.Input("confirm");
			var request = fixture.Requests.Single();
			var task = hospital.TaskBoard.ActiveTasks.Single();
			var saved = db.HospitalServiceRequests.AsNoTracking().Single(x => x.HospitalId == hospital.Id);
			Assert.AreEqual(request.Id, saved.Id);
			Assert.AreEqual(37M, saved.Price);
			Assert.AreEqual(37M, saved.AmountPaid);
			Assert.AreEqual(0M, saved.DebtCharged);
			Assert.AreEqual(task.Id.ToString("D"), saved.EmploymentTaskId);
			Assert.AreEqual(saved.EmploymentTaskId,
				db.EmploymentActiveTasks.AsNoTracking().Single(x => x.EmploymentHostStateId == state.Id).PublicId);
			var restored = new HospitalServiceRequest(saved, hospital);
			var plan = HospitalImplantPlan.For(restored)!;
			Assert.AreEqual(37M, restored.Service.Price);
			Assert.HasCount(5, plan.Steps);
			Assert.AreEqual(1, plan.Steps[3].Other!.Source);
			Assert.AreEqual(2, plan.Steps[4].Other!.Source);
			Assert.AreEqual(0, plan.Started);
			Assert.IsEmpty(visit.Created);
			Assert.AreEqual(61M, db.BankAccounts.AsNoTracking().Single(x => x.Id == account.Id).CurrentBalance);
			Assert.AreEqual(61M, account.CurrentBalance);
			Assert.AreEqual(2, db.BankAccountTransactions.Count(x => x.BankAccountId == account.Id));
			Assert.AreEqual(0, card.CurrentUsesRemaining);
			Assert.AreEqual(37M, VirtualCashLedger.LedgerEntries(hospital).Single().Amount);
			Mock.Get(card.Parent).Verify(x => x.Delete(), Times.Once);
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	[TestMethod, TestCategory("Integration")]
	public void HospitalBookingMySql_FittingBindsOneExistingDeviceToOneSettledRequestAcrossCommitFaults()
	{
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = HospitalTestConnection();
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			using var visit = new FittingVisit(useCurrentDatabase: true);
			var db = FMDB.Context;
			var (source, component) = PrepareHospitalBookingRows(db, visit.Desk);
			var (account, card) = GiveNativeHospitalCard(visit.Desk, 1, source, component);
			visit.Surgery.PatientBody.SetupGet(x => x.ExternalItems).Returns([card.Parent]);
			visit.Surgery.Theatre.SetupGet(x => x.Id).Returns(db.Rooms.OrderBy(x => x.Id).Select(x => x.Id).Skip(1).First());
			var hospital = visit.Hospital;
			var state = db.EmploymentHostStates.Single(x => x.HostType == "Hospital" && x.HostId == hospital.Id);

			foreach (var fault in new[] { BookingFault.Task, BookingFault.BeforeCommit, BookingFault.AfterCommit })
			{
				using var interruption = new BookingInterruption(hospital.Id, state.Id, fault);
				visit.Desk.Command(FittingVisit.Order + " with card");
				Assert.IsTrue(interruption.Injected, $"No {fault} observed. {visit.Desk.PayerOutput.Last()}");
				hospital.Gameworld.SaveManager.Flush();
				Assert.AreSame(visit.Hand.Object, visit.Held.Single());
				Assert.IsEmpty(visit.Worn);
				if (fault == BookingFault.AfterCommit) break;
				Assert.IsEmpty(visit.Desk.Requests);
				Assert.IsEmpty(hospital.TaskBoard.ActiveTasks);
				Assert.IsFalse(db.HospitalServiceRequests.Any(x => x.HospitalId == hospital.Id));
				Assert.IsFalse(db.EmploymentActiveTasks.Any(x => x.EmploymentHostStateId == state.Id));
				Assert.IsFalse(db.BankAccountTransactions.Any(x => x.BankAccountId == account.Id));
				Assert.AreEqual(100M, account.CurrentBalance);
				Assert.AreEqual(1, card.CurrentUsesRemaining);
			}

			var saved = db.HospitalServiceRequests.AsNoTracking().Single(x => x.HospitalId == hospital.Id);
			var task = db.EmploymentActiveTasks.AsNoTracking().Single(x => x.EmploymentHostStateId == state.Id);
			var restored = new HospitalServiceRequest(saved, hospital);
			Assert.AreEqual(task.PublicId, saved.EmploymentTaskId);
			Assert.AreEqual(hospital.TaskBoard.ActiveTasks.Single().Id, restored.EmploymentTaskId);
			Assert.AreEqual(12M, restored.AmountPaid);
			Assert.AreEqual(86M, db.BankAccounts.AsNoTracking().Single(x => x.Id == account.Id).CurrentBalance);
			Assert.AreEqual(12M, VirtualCashLedger.LedgerEntries(hospital).Single().Amount);
			Assert.AreEqual(0, card.CurrentUsesRemaining);
			var plan = HospitalProstheticPlan.For(restored)!;
			Assert.AreEqual(HospitalProstheticPlan.For(visit.Desk.Requests.Single()), plan);
			Assert.AreEqual(visit.Hand.Object.Id, plan.ItemId);
			Assert.AreSame(visit.Hand.Object, plan.HeldDevice(visit.Fitter.Object));
			Assert.IsFalse(plan.Started);
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	[TestMethod, TestCategory("Integration")]
	public void HospitalBookingMySql_InterruptedUsageCommitsKeepBalanceReceiptAndStepTogether()
	{
		var connection = HospitalTestConnection();
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			var db = FMDB.Context;
			var people = db.Characters.OrderBy(x => x.Id).Select(x => x.Id).Take(2).ToArray();
			Assert.HasCount(2, people);
			var room = db.Rooms.OrderBy(x => x.Id).Select(x => x.Id).First();
			var zone = db.EconomicZones.OrderBy(x => x.Id).Select(x => new { x.Id, x.CurrencyId }).First();
			foreach (var fault in new[]
			         {
				         BookingFault.BeforeUsage, BookingFault.AfterUsage,
				         BookingFault.BeforeStart, BookingFault.AfterStart,
				         BookingFault.BeforeRefund, BookingFault.AfterRefund
			         })
			{
				var hospital = new Db.Hospital
				{
					Name = $"F12 care {Guid.NewGuid():N}", EconomicZoneId = zone.Id, IsTrading = true
				};
				db.Hospitals.Add(hospital);
				db.SaveChanges();
				var ids = new HospitalBillingIds(people[0], people[1], hospital.Id, room, zone.CurrencyId);
				var visit = new HospitalBillingFixture(db, HospitalServiceType.Stabilisation, balance: -20M,
					seeded: ids) { StartCommand = fault is not (BookingFault.BeforeRefund or BookingFault.AfterRefund) };
				var taskId = visit.Task.Id.ToString("D");
				using var interruption = new BookingInterruption(hospital.Id, 0, fault);
				var result = visit.Execute();
				Assert.IsTrue(interruption.Injected, $"No {fault} observed. {result.Message}");
				if (fault == BookingFault.BeforeRefund)
				{
					Assert.IsTrue(result.Success && !result.Completed);
					StringAssert.Contains(result.Message, "release the reservation");
					Assert.IsEmpty(visit.Actions);
					Assert.IsEmpty(visit.Permissions);
					Assert.AreEqual(-7.5M, visit.Account.Balance);
					Assert.AreEqual(12.5M, visit.Request.DebtCharged);
					var pending = db.EmploymentActiveTaskStepStates.AsNoTracking()
						.Single(x => x.EmploymentActiveTask.PublicId == taskId).OperationalPayload;
					StringAssert.Contains(pending, "pending=true");
					Assert.AreEqual(pending, result.OperationalState?.OperationalPayload);
					visit.Task.MarkStep(0, EmploymentActionStepStatus.InProgress, result.OperationalState);
					visit.Context.HydrateTaskState(visit.Task, 0);
					result = visit.Execute();
					StringAssert.Contains(result.Message, "reservation was released");
				}

				var started = fault is BookingFault.AfterUsage or BookingFault.AfterStart;
				Assert.AreEqual(started, result.Success, result.Message);
				Assert.AreEqual(started ? 1 : 0, visit.Actions.Count);
				Assert.AreEqual(fault == BookingFault.BeforeUsage ? 0 : 1, visit.CommandsRun.Count);
				Assert.IsEmpty(visit.Permissions);

				var expected = started ? 12.5M : 0M;
				Assert.AreEqual(expected, visit.Request.DebtCharged);
				Assert.AreEqual(expected, visit.Request.Price);
				Assert.AreEqual(expected - 20M, visit.Account.Balance);
				visit.Hospital.Object.Gameworld.SaveManager.Flush();
				var receipt = db.HospitalServiceRequests.AsNoTracking().Single(x => x.Id == visit.Request.Id);
				Assert.AreEqual(expected, receipt.DebtCharged);
				Assert.AreEqual(expected, receipt.Price);
				Assert.AreEqual(expected - 20M, db.HospitalPatientDebtAccounts.AsNoTracking()
					.Single(x => x.HospitalId == hospital.Id).Balance);
				var payload = db.EmploymentActiveTaskStepStates.AsNoTracking()
					.Single(x => x.EmploymentActiveTask.PublicId == taskId).OperationalPayload;
				Assert.AreEqual(visit.Task.StepOperationalStates[0].OperationalPayload, payload);
				Assert.AreEqual(expected > 0M, payload?.Contains("reserved=bind:1:12.5") ?? false);
				Assert.IsFalse(payload?.Contains("pending=") ?? false);
				Assert.AreEqual(fault is BookingFault.BeforeStart or BookingFault.BeforeRefund or BookingFault.AfterRefund,
					payload?.Contains("released=true") ?? false);
			}
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	[TestMethod, TestCategory("Integration")]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalBookingMySql_DonorCashAndPaidStepSurviveEitherSideOfCommit(bool splitWithBank)
	{
		var connection = HospitalTestConnection();
		var previous = FMDB.ConnectionString;
		var original = CurrencyGameItemComponentProto.ItemPrototype;
		FMDB.ConnectionString = connection;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			var db = FMDB.Context;
			var people = db.Characters.OrderBy(x => x.Id).Select(x => x.Id).Take(2).ToArray();
			var zone = db.EconomicZones.OrderBy(x => x.Id).Select(x => new { x.Id, x.CurrencyId }).First();
			var template = db.Rooms.AsNoTracking().OrderBy(x => x.Id).First();
			foreach (var fault in new[] { BookingFault.BeforePayout, BookingFault.AfterPayout })
			{
				var hospital = new Db.Hospital
				{
					Name = $"F12 blood {Guid.NewGuid():N}", EconomicZoneId = zone.Id, IsTrading = true
				};
				// Use fresh custody rows. No seeded room or existing currency is spent.
				var room = new Db.Room { ZoneId = template.ZoneId, CurrentOverlayId = template.CurrentOverlayId,
					EffectData = "<Effects/>" };
				db.Rooms.Add(room);
				db.Hospitals.Add(hospital);
				db.SaveChanges();
				var ids = new HospitalBillingIds(people[0], people[1], hospital.Id, room.Id, zone.CurrencyId);
				var visit = new HospitalBillingFixture(db, HospitalServiceType.BloodDonation,
					paymentMethod: HospitalPaymentMethod.DonorPayout, seeded: ids);
				var world = visit.Hospital.Object.Gameworld;
				var currency = visit.Hospital.Object.Currency;
				var coin = db.Coins.AsNoTracking().First(x => x.CurrencyId == zone.CurrencyId && x.Value == 1M);
				var penny = Mock.Of<ICoin>(x => x.Id == coin.Id && x.Value == 1M);
				var exact = true;
				Mock.Get(currency).Setup(x => x.FindCoinsForAmount(5M, out exact))
					.Returns(new Dictionary<ICoin, int> { [penny] = 5 });
				PrepareDonationCounter(db, visit, room);
				// The split case takes two from the till and three from the
				// linked account. The bank charges the hospital a further two.
				var openingCash = splitWithBank ? 2M : 13M;
				var account = splitWithBank
					? NativeHospitalAccount(visit.Hospital.Object, PrepareHospitalAccountRow(db, hospital, currency.Id))
					: null;
				visit.Hospital.SetupGet(x => x.BankAccount).Returns(account);
				VirtualCashLedger.Credit(visit.Hospital.Object, currency, openingCash, null, null, "Funds", "Test funds");

				void CheckFunds(bool committed)
				{
					var cash = !committed ? openingCash : splitWithBank ? 0M : 8M;
					Assert.AreEqual(cash, VirtualCashLedger.Balance(visit.Hospital.Object, currency));
					if (account is null) return;
					var persisted = db.BankAccounts.AsNoTracking().Single(x => x.Id == account.Id);
					Assert.AreEqual(committed ? 95M : 100M, persisted.CurrentBalance);
					Assert.AreEqual(persisted.CurrentBalance, account.CurrentBalance);
					Assert.AreEqual(committed ? 97M : 100M, account.Bank.CurrencyReserves[currency]);
					Assert.AreEqual(committed ? 2 : 0, db.BankAccountTransactions.Count(x => x.BankAccountId == account.Id));
				}

				visit.Request.MarkStatus(HospitalServiceRequestStatus.InProgress, "Collected");
				visit.Hydrate("active=blooddonation;activecount=0;blood=kind:blooddonation|stage:payingdonor|target:0.015|startblood:5|startcontainer:0|stockbefore:0|completed:0.015|inserted:False|substitute:False|container:999|drip:1000|cannula:1001|used:999|payout:5");
				world.SaveManager.Flush();
				var taskId = visit.Task.Id.ToString("D");
				string Payload() => db.EmploymentActiveTaskStepStates.AsNoTracking()
					.Single(x => x.EmploymentActiveTask.PublicId == taskId).OperationalPayload!;
				int Debits() => db.VirtualCashLedgerEntries.AsNoTracking().Count(x =>
					x.OwnerType == "Hospital" && x.OwnerId == hospital.Id && x.ReferenceId == visit.Request.Id &&
					x.DestinationKind == "BloodDonor" && x.Amount == -5M);
				var unpaid = Payload();
				var initialItem = db.GameItems.Max(x => x.Id);
				if (fault == BookingFault.BeforePayout)
				{
					// Even a failed cancellation must keep an earned claim
					// payable until the hospital can make exact change again.
					var bag = RestoreDonationBag(visit, 15);
					var canPay = false;
					Mock.Get(currency).Setup(x => x.FindCoinsForAmount(5M, out canPay))
						.Returns(new Dictionary<ICoin, int>());
					Assert.IsFalse(HospitalMedicalServiceRunner.TrySettleCollectedDonation(visit.Request,
						visit.Task, out var issue));
					StringAssert.Contains(issue, "exact donor fee");
					Assert.IsNull(bag.TransferReceipt);
					Assert.AreEqual(0, Debits());
					StringAssert.Contains(Payload(), "stage:payingdonor");
					Assert.IsFalse(Payload().Contains("paid:true"));
					Mock.Get(currency).Setup(x => x.FindCoinsForAmount(5M, out exact))
						.Returns(new Dictionary<ICoin, int> { [penny] = 5 });
				}

				using var interruption = new BookingInterruption(hospital.Id, 0, fault);
				var result = visit.Execute();
				Assert.IsTrue(interruption.Injected, $"No {fault} observed. {result.Message}");
				if (fault == BookingFault.BeforePayout)
				{
					Assert.IsTrue(result.Success && !result.Completed, result.Message);
					Assert.AreEqual(0, Debits());
					CheckFunds(false);
					Assert.IsFalse(Payload().Contains("paid:true"));
					Assert.IsFalse(visit.Request.OperationalNotes.Contains("Donation paid with coin pile #"));
					Assert.IsFalse(db.GameItems.AsNoTracking().Any(x => x.Id > initialItem));
					Assert.IsEmpty(visit.Patient.Object.Location.GameItems);
					visit.Service.SetupGet(x => x.Price).Returns(100M);
					Mock.Get(visit.Patient.Object.Body).SetupGet(x => x.Bloodtype).Returns((MudSharp.Health.IBloodtype)null!);
					result = visit.Execute();
				}

				Assert.IsTrue(result.Success && result.Completed, result.Message);
				StringAssert.Contains(Payload(), "paid:true");
				Assert.AreEqual(1, Debits());
				CheckFunds(true);
				var debit = db.VirtualCashLedgerEntries.AsNoTracking().Single(x => x.OwnerType == "Hospital" &&
					x.OwnerId == hospital.Id && x.DestinationKind == "BloodDonor");
				Assert.AreEqual(account?.Id, debit.LinkedBankAccountId);
				Assert.AreEqual(splitWithBank ? "VirtualCash+Bank" : "VirtualCash", debit.SourceKind);
				var saved = db.GameItems.AsNoTracking().Single(x => x.Id > initialItem);
				Assert.AreEqual(people[1], saved.OwnerId);
				Assert.IsTrue(db.RoomsGameItems.AsNoTracking().Any(x => x.GameItemId == saved.Id && x.RoomId == room.Id));
				var components = db.GameItemComponents.AsNoTracking().Where(x => x.GameItemId == saved.Id)
					.Select(x => x.Definition).ToList();
				Assert.HasCount(2, components);
				var pile = components.Select(xml => XElement.Parse(xml)).Single(x => x.Element("Coins") is not null);
				Assert.AreEqual(currency.Id, (long)pile.Attribute("Currency")!);
				var savedCoin = pile.Descendants("Coin").Single();
				Assert.AreEqual(coin.Id, (long)savedCoin.Attribute("Id")!);
				Assert.AreEqual(5, (int)savedCoin.Attribute("Count")!);
				var payment = db.HospitalServiceRequests.AsNoTracking().Single(x => x.Id == visit.Request.Id);
				StringAssert.Contains(payment.OperationalNotes, HospitalPatientFlow.DonationPaymentNote(saved.Id));
				Assert.AreEqual(0M, payment.DebtCharged);
				Assert.AreEqual(0M, payment.AmountPaid);
				// Re-read the exact interval after the coin commit and before the worker marks completion.
				// Also replay the older unpaid checkpoint. The matching ledger
				// entry must prevent a second debit and physical coin pile.
				foreach (var checkpoint in new[] { Payload(), unpaid })
				{
					var replay = new HospitalServiceRequest(payment, visit.Hospital.Object);
					visit.Task.MarkStep(0, EmploymentActionStepStatus.InProgress,
						new EmploymentActionStepOperationalState(OperationalPayload: checkpoint));
					visit.Context.HydrateTaskState(visit.Task, 0);
					var replayed = HospitalMedicalServiceRunner.ExecuteServiceRequest(visit.Context,
						visit.Doctor.Object, visit.Hospital.Object, replay);
					Assert.IsTrue(replayed.Success && replayed.Completed, replayed.Message);
					Assert.AreEqual(1, Debits());
					CheckFunds(true);
					Assert.AreEqual(1, db.GameItems.AsNoTracking().Count(x => x.Id > initialItem));
					StringAssert.Contains(Payload(), "paid:true");
				}
			}
		}
		finally
		{
			CurrencyGameItemComponentProto.ItemPrototype = original;
			FMDB.ConnectionString = previous;
		}
	}

	private static void PrepareDonationCounter(FuturemudDatabaseContext db, HospitalBillingFixture visit, Db.Room room)
	{
		var world = Mock.Get(visit.Hospital.Object.Gameworld);
		var zone = new Mock<IEconomicZone>();
		zone.SetupGet(x => x.FinancialPeriodReferenceCalendar).Returns(Mock.Of<MudSharp.TimeAndDate.Date.ICalendar>());
		visit.Hospital.SetupGet(x => x.EconomicZone).Returns(zone.Object);
		Mock.Get(visit.Patient.Object.Body).SetupGet(x => x.Bloodtype).Returns(Mock.Of<MudSharp.Health.IBloodtype>());
		Mock.Get(visit.Patient.Object.Body).SetupGet(x => x.BloodLiquid).Returns(Mock.Of<MudSharp.Form.Material.ILiquid>());
		visit.Patient.SetupGet(x => x.FrameworkItemType).Returns("Character");
		var terrain = new Mock<ITerrain>();
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel]);
		var overlay = new Mock<IRoomOverlay>();
		overlay.SetupGet(x => x.Id).Returns(room.CurrentOverlayId!.Value);
		overlay.SetupGet(x => x.Terrain).Returns(terrain.Object);
		var template = new Mock<IRoom> { DefaultValue = DefaultValue.Mock };
		template.SetupGet(x => x.Gameworld).Returns(world.Object);
		template.SetupGet(x => x.Id).Returns(room.Id);
		template.SetupGet(x => x.OwningZone.Id).Returns(room.ZoneId);
		template.SetupGet(x => x.CurrentOverlay).Returns(overlay.Object);
		template.SetupGet(x => x.RouteDefinition).Returns((IRouteRoomDefinition)null!);
		var counter = new Room(template.Object, room.Id);
		SetFixtureValue(counter, "_noSave", false);
		visit.Patient.SetupGet(x => x.Location).Returns(counter);
		visit.Patient.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(counter, RoomLayer.GroundLevel, null));
		visit.Doctor.SetupGet(x => x.Location).Returns(counter);
		var rows = db.GameItemProtosGameItemComponentProtos.AsNoTracking().Include(x => x.GameItemComponent)
			.ThenInclude(x => x.EditableItem).Where(x => x.GameItemProto.Name == "Currency").ToList();
		var currency = rows.First(x => x.GameItemComponent.Type == "Currency Pile");
		world.Setup(x => x.StackDecorators.Get(It.IsAny<long>())).Returns(Mock.Of<IStackDecorator>());
		var componentManager = new GameItemComponentManager();
		var prototype = TestObjectFactory.CreateUninitialized<GameItemProto>();
		SetFixtureValue(prototype, "Gameworld", world.Object);
		SetFixtureValue(prototype, "_id", currency.GameItemProtoId);
		SetFixtureValue(prototype, "_name", "currency");
		SetFixtureValue(prototype, "RevisionNumber", currency.GameItemProtoRevision);
		SetFixtureValue(prototype, "BasePlanarPresence", PlanarPresenceDefinition.DefaultMaterial(1));
		SetFixtureValue(prototype, "_components", rows.Where(x => x.GameItemProtoId == currency.GameItemProtoId &&
				x.GameItemProtoRevision == currency.GameItemProtoRevision)
			.Select(x => componentManager.GetProto(x.GameItemComponent, world.Object)!).ToList());
		prototype.OnLoadProgs = [];
		CurrencyGameItemComponentProto.ItemPrototype = prototype;

		static void SetFixtureValue(object target, string name, object value)
		{
			const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly;
			for (var type = target.GetType(); type is not null; type = type.BaseType)
			{
				if (type.GetField(name, flags) is { } field)
				{
					field.SetValue(target, value);
					return;
				}

				if (type.GetProperty(name, flags) is { } property)
				{
					property.SetValue(target, value);
					return;
				}
			}

			Assert.Fail($"Missing fixture member {name}");
		}
	}

	private static string HospitalTestConnection()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_HOSPITAL_BOOKING_MYSQL");
		if (string.IsNullOrWhiteSpace(connection))
		{
			Assert.Inconclusive("Supply an isolated, seeded f12_hospital_booking_ MySQL copy with two characters and an item.");
		}

		var settings = new MySqlConnectionStringBuilder(connection);
		Assert.IsTrue(settings.Server is "localhost" or "127.0.0.1" &&
			settings.Database.StartsWith("f12_hospital_booking_", StringComparison.OrdinalIgnoreCase),
			"Hospital booking verification writes only to a disposable local f12_hospital_booking_ schema.");
		return connection;
	}

	private static (Db.BankAccount, Db.GameItemComponent) PrepareHospitalBookingRows(
		FuturemudDatabaseContext db, HospitalConsentFixture fixture)
	{
		var people = db.Characters.OrderBy(x => x.Id).Select(x => x.Id).Take(2).ToArray();
		Assert.HasCount(2, people);
		var room = db.Rooms.OrderBy(x => x.Id).Select(x => x.Id).First();
		var zone = db.EconomicZones.OrderBy(x => x.Id).Select(x => new { x.Id, x.CurrencyId }).First();
		fixture.Requester.SetupGet(x => x.Id).Returns(people[0]);
		fixture.Patient.SetupGet(x => x.Id).Returns(people[1]);
		fixture.Reception.SetupGet(x => x.Id).Returns(room);
		fixture.Currency.SetupGet(x => x.Id).Returns(zone.CurrencyId);
		var hospital = new Db.Hospital { Name = $"F12 booking {Guid.NewGuid():N}", EconomicZoneId = zone.Id, IsTrading = true };
		db.Hospitals.Add(hospital);
		db.SaveChanges();
		fixture.Hospital.SetupGet(x => x.Id).Returns(hospital.Id);
		fixture.Hospital.SetupGet(x => x.EmploymentHostName).Returns(hospital.Name);
		var world = Mock.Get(fixture.Hospital.Object.Gameworld);
		world.SetupGet(x => x.SaveManager).Returns(new SaveManager());
		var definition = fixture.Service.Object;
		var service = new HospitalService(fixture.Hospital.Object, definition.Name, definition.ServiceType, definition.Price);
		fixture.Service.SetupGet(x => x.Id).Returns(service.Id);
		var state = EmploymentPersistenceStore.LoadOrCreate(fixture.Hospital.Object);
		fixture.Hospital.SetupGet(x => x.Employment).Returns(state);
		fixture.Hospital.SetupGet(x => x.TaskBoard).Returns(state.TaskBoard);
		fixture.Hospital.SetupGet(x => x.EmploymentRegister).Returns(state.EmploymentRegister);

		// Clone only fresh item/component rows for the card. Do not spend or modify a seeded item.
		var sample = db.GameItemComponents.AsNoTracking().OrderBy(x => x.Id).First();
		var item = db.GameItems.AsNoTracking().Single(x => x.Id == sample.GameItemId);
		item.Id = 0;
		db.GameItems.Add(item);
		db.SaveChanges();
		var source = PrepareHospitalAccountRow(db, hospital, zone.CurrencyId, item.Id);
		var component = new Db.GameItemComponent
		{
			GameItemId = item.Id, GameItemComponentProtoId = sample.GameItemComponentProtoId,
			GameItemComponentProtoRevision = sample.GameItemComponentProtoRevision,
			Definition = $"<Definition><BankAccount>{source.Id}</BankAccount><UsesRemaining>1</UsesRemaining></Definition>"
		};
		db.GameItemComponents.Add(component);
		db.SaveChanges();
		return (source, component);
	}

	private static Db.BankAccount PrepareHospitalAccountRow(FuturemudDatabaseContext db, Db.Hospital hospital,
		long currencyId, long? cardId = null)
	{
		var bank = new Db.Bank
		{
			Name = hospital.Name, Code = $"H{hospital.Id}", EconomicZoneId = hospital.EconomicZoneId,
			PrimaryCurrencyId = currencyId, MaximumBankAccountsPerCustomer = 2
		};
		var source = new Db.BankAccount
		{
			Name = "Payer", Bank = bank, AccountNumber = 1,
			BankAccountType = new Db.BankAccountType
			{
				Name = "Checking", CustomerDescription = "Checking", Bank = bank, WithdrawalFleeFlat = 2M
			},
			AccountCreationDate = "Never", CurrentBalance = 100M, AccountStatus = (int)BankAccountStatus.Active,
			AuthorisedBankPaymentItems = cardId?.ToString("F0") ?? string.Empty
		};
		db.BankAccounts.Add(source);
		db.SaveChanges();
		return source;
	}

	// Inject at the real provider boundary without a global database change or a test hook in game code.
	private enum BookingFault { Request, Task, Register, BeforeCommit, AfterCommit, BeforeUsage, AfterUsage, BeforeStart, AfterStart, BeforeRefund, AfterRefund, BeforePayout, AfterPayout }

	private sealed class BookingInterruption : IObserver<DiagnosticListener>,
		IObserver<KeyValuePair<string, object?>>, IDisposable
	{
		private readonly long _hospital;
		private readonly long _hostState;
		private readonly BookingFault _fault;
		private readonly string _event;
		private readonly List<IDisposable> _subscriptions = [];
		public bool Injected { get; private set; }

		public BookingInterruption(long hospital, long hostState, BookingFault fault)
		{
			_hospital = hospital;
			_hostState = hostState;
			_fault = fault;
			_event = fault switch
			{
				BookingFault.BeforePayout or BookingFault.BeforeCommit or BookingFault.BeforeUsage or BookingFault.BeforeStart or BookingFault.BeforeRefund => RelationalEventId.TransactionCommitting.Name!,
				BookingFault.AfterPayout or BookingFault.AfterCommit or BookingFault.AfterUsage or BookingFault.AfterStart or BookingFault.AfterRefund => RelationalEventId.TransactionCommitted.Name!,
				_ => CoreEventId.SaveChangesStarting.Name!
			};
			_subscriptions.Add(DiagnosticListener.AllListeners.Subscribe(this));
		}

		public void OnNext(DiagnosticListener listener)
		{
			if (listener.Name == "Microsoft.EntityFrameworkCore")
			{
				_subscriptions.Add(listener.Subscribe(this, name => name == _event));
			}
		}

		public void OnNext(KeyValuePair<string, object?> notification)
		{
			if (Injected || notification.Key != _event ||
			    notification.Value is not DbContextEventData { Context: FuturemudDatabaseContext db })
			{
				return;
			}

			var target = _fault switch
			{
				BookingFault.Request => db.ChangeTracker.Entries<Db.HospitalServiceRequest>()
					.Any(x => x.State == EntityState.Added && x.Entity.HospitalId == _hospital),
				BookingFault.Task => db.ChangeTracker.Entries<Db.EmploymentActiveTaskRecord>()
					.Any(x => x.State == EntityState.Added && x.Entity.EmploymentHostStateId == _hostState),
				BookingFault.Register => db.ChangeTracker.Entries<Db.EmploymentRegisterEntryRecord>()
					.Any(x => x.State == EntityState.Added && x.Entity.EmploymentHostStateId == _hostState),
				BookingFault.BeforePayout or BookingFault.AfterPayout =>
					db.ChangeTracker.Entries<Db.VirtualCashLedgerEntry>().Any(x => x.Entity.OwnerId == _hospital &&
						x.Entity.DestinationKind == "BloodDonor") &&
					db.ChangeTracker.Entries<Db.EmploymentActiveTaskStepStateRecord>().Any(x =>
						x.Entity.OperationalPayload?.Contains("paid:true") == true),
				BookingFault.BeforeStart or BookingFault.AfterStart =>
					db.ChangeTracker.Entries<Db.HospitalServiceRequest>().Any(x => x.Entity.HospitalId == _hospital) &&
					db.ChangeTracker.Entries<Db.EmploymentActiveTaskStepStateRecord>().Any(x =>
						x.Entity.OperationalPayload is { } payload && payload.Contains("reserved=bind:") && !payload.Contains("pending=")),
				BookingFault.BeforeUsage or BookingFault.AfterUsage or BookingFault.BeforeRefund or BookingFault.AfterRefund =>
					db.ChangeTracker.Entries<Db.HospitalPatientDebtAccount>().Any(x => x.Entity.HospitalId == _hospital) &&
					db.ChangeTracker.Entries<Db.HospitalServiceRequest>().Any(x => x.Entity.HospitalId == _hospital &&
						(_fault is BookingFault.BeforeRefund or BookingFault.AfterRefund ? x.Entity.DebtCharged == 0M : x.Entity.DebtCharged > 0M)),
				_ => db.ChangeTracker.Entries<Db.HospitalServiceRequest>()
					.Any(x => x.Entity.HospitalId == _hospital && x.Entity.EmploymentTaskId != null)
			};
			if (target)
			{
				Injected = true;
				throw new IOException($"Simulated interruption at {_fault}.");
			}
		}

		public void OnCompleted() { }
		public void OnError(Exception error) => throw error;

		public void Dispose()
		{
			foreach (var subscription in _subscriptions)
			{
				subscription.Dispose();
			}
		}
	}
}
