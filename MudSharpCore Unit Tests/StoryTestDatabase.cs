#nullable enable

using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MySqlConnector;

namespace MudSharp_Unit_Tests;

internal static class StoryTestDatabase
{
	// Each integration case owns an isolated context and transaction in a disposable blank schema.
	internal static void Run(Action<FuturemudDatabaseContext> exercise)
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_STORY_TEST_CONNECTION");
		if (string.IsNullOrEmpty(connection)) Assert.Inconclusive("Requires a disposable local storyarea_snapshot database.");
		var settings = new MySqlConnectionStringBuilder(connection);
		Assert.AreEqual("127.0.0.1", settings.Server);
		Assert.AreEqual("storyarea_snapshot", settings.Database);
		var previous = FMDB.ConnectionString;
		try
		{
			FMDB.ConnectionString = connection;
			using var isolated = FMDB.BeginIsolatedScope();
			using var database = new FMDB();
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction();
			Assert.IsFalse(db.Database.HasPendingModelChanges());
			exercise(db);
			transaction.Rollback();
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}
}
