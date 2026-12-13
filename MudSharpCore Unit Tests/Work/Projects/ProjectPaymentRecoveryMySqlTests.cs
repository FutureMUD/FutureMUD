#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.Work.Projects;
using MySqlConnector;
using DbCurrency = MudSharp.Models.Currency;

namespace MudSharp_Unit_Tests.Work.Projects;

[TestClass, DoNotParallelize]
public class ProjectPaymentRecoveryMySqlTests
{
	private const string FailureConstraint = "ck_f12_project_payment_recovery_failure";
	private const long LabourProjectId = 710001;
	private const long RefundProjectId = 710002;
	private const long CurrencyId = 710010;
	private const long OwnerId = 710020;
	private const long WorkerId = 710021;

	[TestMethod, TestCategory("Integration")]
	public void FailedWageAndRefundWrites_RollBackBalanceAndLedger_ThenRetryOnce()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_PROJECT_PAYMENT_MYSQL");
		if (string.IsNullOrWhiteSpace(connection))
		{
			Assert.Inconclusive("Set FUTUREMUD_PROJECT_PAYMENT_MYSQL to an externally provisioned empty, disposable schema.");
		}

		var builder = new MySqlConnectionStringBuilder(connection);
		Assert.IsTrue(builder.Database.StartsWith("f12_project_payment_", StringComparison.OrdinalIgnoreCase),
			"The project-payment integration test may only write to a schema prefixed f12_project_payment_.");

		var previousConnection = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			AssertEmptySchema();
			var currency = SeedCurrency();
			var labourProject = CreateProject(LabourProjectId, currency.Object, 20.0M);
			var refundProject = CreateProject(RefundProjectId, currency.Object, 13.0M);
			var owner = CreateCharacter(OwnerId, "Project Owner");
			var worker = CreateCharacter(WorkerId, "Project Worker");
			var definition = CreateDefinition();
			var labour = CreateLabour();

			RejectPayableFor(LabourProjectId, ProjectPayableType.Labour);
			try
			{
				Assert.IsFalse(ProjectPaymentService.TryReserveLabourPayment(
					CreateActiveProject(labourProject, definition, owner), worker.Object, labour.Object, currency.Object, 4.0M));
			}
			finally
			{
				DropFailureConstraint();
			}

			AssertAtomicFailure(LabourProjectId, 20.0M);
			Assert.IsTrue(ProjectPaymentService.TryReserveLabourPayment(
				CreateActiveProject(labourProject, definition, owner), worker.Object, labour.Object, currency.Object, 4.0M));
			AssertPersistedPayment(LabourProjectId, WorkerId, 16.0M, 4.0M, ProjectPayableType.Labour);

			RejectPayableFor(RefundProjectId, ProjectPayableType.ProjectRefund);
			try
			{
				Assert.IsFalse(ProjectPaymentService.TryRefundProjectReserve(
					CreateActiveProject(refundProject, definition, owner), owner.Object, currency.Object));
			}
			finally
			{
				DropFailureConstraint();
			}

			AssertAtomicFailure(RefundProjectId, 13.0M);
			var activeRefundProject = CreateActiveProject(refundProject, definition, owner);
			Assert.IsTrue(ProjectPaymentService.TryRefundProjectReserve(activeRefundProject, owner.Object, currency.Object));
			Assert.IsTrue(ProjectPaymentService.TryRefundProjectReserve(activeRefundProject, owner.Object, currency.Object));
			AssertPersistedPayment(RefundProjectId, OwnerId, 0.0M, 13.0M, ProjectPayableType.ProjectRefund);
		}
		finally
		{
			FMDB.ConnectionString = previousConnection;
		}
	}

	private static void AssertEmptySchema()
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var db = FMDB.Context;
		Assert.AreEqual(0, db.Currencies.Count(), "Use only an empty, disposable schema.");
		Assert.AreEqual(0, db.ProjectPayables.Count(), "Use only an empty, disposable schema.");
		Assert.AreEqual(0, db.VirtualCashLedgerEntries.Count(), "Use only an empty, disposable schema.");
		Assert.AreEqual(0, db.VirtualCashBalances.Count(), "Use only an empty, disposable schema.");
	}

	private static Mock<ICurrency> SeedCurrency()
	{
		using (var independent = FMDB.BeginIndependentScope(requireWrites: true))
		using (var scope = new FMDB())
		{
			FMDB.Context.Currencies.Add(new DbCurrency
			{
				Id = CurrencyId,
				Name = "F12 payment test currency",
				BaseCurrencyToGlobalBaseCurrencyConversion = 1.0M
			});
			FMDB.Context.SaveChanges();
		}

		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Id).Returns(CurrencyId);
		currency.SetupGet(x => x.Name).Returns("test currency");
		currency.SetupGet(x => x.FrameworkItemType).Returns("Currency");
		return currency;
	}

	private static Mock<IActiveProject> CreateProject(long id, ICurrency currency, decimal balance)
	{
		var project = new Mock<IActiveProject>();
		project.SetupGet(x => x.Id).Returns(id);
		project.SetupGet(x => x.Name).Returns($"Synthetic project {id}");
		project.SetupGet(x => x.FrameworkItemType).Returns("ActiveProject");
		VirtualCashLedger.Credit(project.Object, currency, balance, null, null, "TestSeed", "Opening test reserve");
		return project;
	}

	private static Mock<ICharacter> CreateCharacter(long id, string name)
	{
		var personalName = new Mock<IPersonalName>();
		personalName.Setup(x => x.GetName(NameStyle.FullName)).Returns(name);
		var character = new Mock<ICharacter>();
		character.SetupGet(x => x.Id).Returns(id);
		character.SetupGet(x => x.Name).Returns(name);
		character.SetupGet(x => x.FrameworkItemType).Returns("Character");
		character.SetupGet(x => x.PersonalName).Returns(personalName.Object);
		return character;
	}

	private static IProject CreateDefinition()
	{
		var definition = new Mock<IProject>();
		definition.SetupGet(x => x.Id).Returns(710030);
		definition.SetupGet(x => x.RevisionNumber).Returns(1);
		return definition.Object;
	}

	private static Mock<IProjectLabourRequirement> CreateLabour()
	{
		var labour = new Mock<IProjectLabourRequirement>();
		labour.SetupGet(x => x.Id).Returns(710040);
		labour.SetupGet(x => x.Name).Returns("Synthetic labour");
		return labour;
	}

	private static IActiveProject CreateActiveProject(Mock<IActiveProject> project, IProject definition,
		Mock<ICharacter> owner)
	{
		project.SetupGet(x => x.ProjectDefinition).Returns(definition);
		project.SetupGet(x => x.CharacterOwner).Returns(owner.Object);
		return project.Object;
	}

	private static void AssertAtomicFailure(long projectId, decimal expectedBalance)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var db = FMDB.Context;
		Assert.AreEqual(expectedBalance, db.VirtualCashBalances.AsNoTracking()
			.Single(x => x.OwnerType == "ActiveProject" && x.OwnerId == projectId && x.CurrencyId == CurrencyId).Balance);
		Assert.AreEqual(0, db.VirtualCashLedgerEntries.AsNoTracking()
			.Count(x => x.OwnerType == "ActiveProject" && x.OwnerId == projectId && x.Amount < 0.0M));
		Assert.AreEqual(0, db.ProjectPayables.AsNoTracking().Count(x => x.ActiveProjectId == projectId));
	}

	private static void AssertPersistedPayment(long projectId, long recipientId, decimal expectedBalance,
		decimal expectedAmount, ProjectPayableType type)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var db = FMDB.Context;
		Assert.AreEqual(expectedBalance, db.VirtualCashBalances.AsNoTracking()
			.Single(x => x.OwnerType == "ActiveProject" && x.OwnerId == projectId && x.CurrencyId == CurrencyId).Balance);
		var debits = db.VirtualCashLedgerEntries.AsNoTracking()
			.Where(x => x.OwnerType == "ActiveProject" && x.OwnerId == projectId && x.Amount < 0.0M).ToList();
		Assert.AreEqual(1, debits.Count, "The retry must debit the reserve exactly once.");
		Assert.AreEqual(-expectedAmount, debits.Single().Amount);
		var payables = db.ProjectPayables.AsNoTracking().Where(x => x.ActiveProjectId == projectId).ToList();
		Assert.AreEqual(1, payables.Count, "The retry must create exactly one payable.");
		Assert.AreEqual(recipientId, payables.Single().CharacterId);
		Assert.AreEqual(expectedAmount, payables.Single().Amount);
		Assert.AreEqual((int)type, payables.Single().PayableType);
	}

	private static void RejectPayableFor(long projectId, ProjectPayableType type)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		// MySQL requires literal values in a CHECK definition. The IDs and types come from this fixture.
		var statement = FormattableString.Invariant(
			$"ALTER TABLE ProjectPayables ADD CONSTRAINT {FailureConstraint} CHECK (ActiveProjectId <> {projectId} OR PayableType <> {(int)type})");
		FMDB.Context.Database.ExecuteSqlRaw(statement);
	}

	private static void DropFailureConstraint()
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var exists = FMDB.Context.Database.SqlQueryRaw<long>(
			"SELECT COUNT(*) AS `Value` FROM information_schema.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'ProjectPayables' AND CONSTRAINT_NAME = 'ck_f12_project_payment_recovery_failure'")
			.Single();
		if (exists > 0)
		{
			FMDB.Context.Database.ExecuteSqlRaw($"ALTER TABLE ProjectPayables DROP CHECK {FailureConstraint}");
		}
	}
}
