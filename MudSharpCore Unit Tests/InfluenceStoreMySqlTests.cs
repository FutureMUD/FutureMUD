#nullable enable

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.RPG.Influences;
using MySqlConnector;
using System;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceStoreMySqlTests
{
	private sealed class Disconnect : SaveChangesInterceptor
	{
		public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) =>
			throw new TimeoutException("The writer disconnected before the result was known.");
	}

	[TestMethod, TestCategory("Integration")]
	public void InFlightCommit_OldVersionsRequireSuspensionUntilThePendingTransactionSettles()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_INFLUENCE_MYSQL");
		if (string.IsNullOrWhiteSpace(connection))
			Assert.Inconclusive("Set FUTUREMUD_INFLUENCE_MYSQL to a disposable blank FutureMUD schema.");

		var database = new MySqlConnectionStringBuilder(connection).Database;
		Assert.IsTrue(database.StartsWith("futuremud_is_", StringComparison.OrdinalIgnoreCase),
			"Use a disposable schema with the prefix futuremud_is_.");
		var version = ServerVersion.AutoDetect(connection);
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>().UseMySql(connection, version).Options;
		var failing = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseMySql(connection, version)
			.AddInterceptors(new Disconnect())
			.Options;
		using var writer = new FuturemudDatabaseContext(options);
		Assert.AreEqual(database, writer.Database.SqlQueryRaw<string>("SELECT DATABASE() AS Value").Single());
		Assert.IsFalse(writer.Accounts.Any() || writer.Characters.Any() || writer.InfluenceScales.Any(),
			"Run against a freshly migrated schema without game content.");
		var scale = new InfluenceScale
		{
			Name = $"probe-{Guid.NewGuid():N}", Revision = 1, Definition = InfluenceJson.Write(new InfluenceDefinition())
		};
		writer.InfluenceScales.Add(scale);
		writer.SaveChanges();
		try
		{
			var operation = $"receipt/{Guid.NewGuid():N}";
			InfluenceReceipt Grant() => new()
			{
				ScaleId = scale.Id, DefinitionRevision = 1, Operation = operation, Kind = "test",
				RecordedUtc = DateTime.UtcNow, Details = InfluenceJson.Write(new InfluenceAudit("race check", "accepted"))
			};

			// Hold the actual receipt in one transaction. The service has lost its connection,
			// so its reconciliation session can still see the previous version during COMMIT.
			using var pending = writer.Database.BeginTransaction();
			writer.InfluenceReceipts.Add(Grant());
			writer.SaveChanges();
			var store = new InfluenceStore(() => new FuturemudDatabaseContext(failing));
			var suspended = 0L;
			store.Uncertain += id => suspended = id;
			Assert.IsNull(store.Receipt(scale.Id, operation));
			Assert.ThrowsExactly<InvalidOperationException>(() => store.Commit([], [], [Grant()]));
			Assert.AreEqual(scale.Id, suspended);
			Assert.IsNull(store.Receipt(scale.Id, operation));

			pending.Commit();
			Assert.IsNotNull(store.Receipt(scale.Id, operation));
			Assert.AreEqual(1, writer.InfluenceReceipts.Count(x => x.ScaleId == scale.Id && x.Operation == operation));
		}
		finally
		{
			using var cleanup = new FuturemudDatabaseContext(options);
			cleanup.InfluenceReceipts.Where(x => x.ScaleId == scale.Id).ExecuteDelete();
			cleanup.InfluenceScales.Where(x => x.Id == scale.Id && x.Name == scale.Name).ExecuteDelete();
		}
	}
}
