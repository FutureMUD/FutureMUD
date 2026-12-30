#nullable enable

using System;
using System.IO;
using MudSharp.Database;
using MySql.Data.MySqlClient;

namespace FutureMUD.Tests;

internal static class MySqlDecimalBackupRoundTrip
{
	private const string Amount = "0.12345678901234567890123456785";

	public static void Main()
	{
		var options = new MySqlConnectionStringBuilder(
			Environment.GetEnvironmentVariable("FUTUREMUD_BACKUP_TEST_CONNECTION") ??
			throw new InvalidOperationException("Set FUTUREMUD_BACKUP_TEST_CONNECTION to a local server connection."));
		if (options.Server != "127.0.0.1" || !string.IsNullOrEmpty(options.Database))
		{
			throw new InvalidOperationException("Use 127.0.0.1 and omit the database name.");
		}

		options.Pooling = false;
		var server = options.ConnectionString;
		var name = $"fm_backup_test_{Guid.NewGuid():N}";
		Execute(server, $"CREATE DATABASE {name}");
		try
		{
			options.Database = name;
			RoundTrip(options.ConnectionString);
		}
		finally
		{
			Execute(server, $"DROP DATABASE IF EXISTS {name}");
		}

		Console.WriteLine("The native backup restored the exact decimal, SQL NULL and the companion table.");
	}

	private static void RoundTrip(string connection)
	{
		Execute(connection, "CREATE TABLE prices (id INT PRIMARY KEY, amount DECIMAL(58,29) NULL)");
		Execute(connection, $"INSERT INTO prices VALUES (1, {Amount}), (2, NULL)");
		Execute(connection, "CREATE TABLE markers (id INT PRIMARY KEY)");
		Execute(connection, "INSERT INTO markers VALUES (1)");

		// Round-tripping through a CLR decimal here would mask the regression.
		const string query = """
			SELECT CAST(p.amount AS CHAR) FROM prices p JOIN markers m ON p.id = m.id
			WHERE p.id = 1 AND EXISTS (SELECT 1 FROM prices WHERE id = 2 AND amount IS NULL)
			""";
		if (Execute(connection, query) != Amount)
		{
			throw new InvalidOperationException("MySQL did not store the expected fixture.");
		}

		var temp = Directory.CreateTempSubdirectory(nameof(MySqlDecimalBackupRoundTrip));
		try
		{
			var request = new DatabaseUpgradeRequest
			{
				ConnectionString = connection,
				WorkingDirectory = temp.FullName,
				ExecutableType = nameof(MySqlDecimalBackupRoundTrip)
			};
			var file = new DatabaseUpgradeCoordinator().CreateBackup(request);
			Execute(connection, "UPDATE prices SET amount = 0");
			new MySqlDatabaseBackupService().RestoreBackup(connection, file);
			var restored = Execute(connection, query);
			if (restored != Amount)
			{
				throw new InvalidOperationException($"Expected {Amount}, restored {restored ?? "no value"}.");
			}
		}
		finally
		{
			temp.Delete(recursive: true);
		}
	}

	private static string? Execute(string connection, string sql)
	{
		using var database = new MySqlConnection(connection);
		database.Open();
		using var command = new MySqlCommand(sql, database);
		return command.ExecuteScalar() as string;
	}
}
