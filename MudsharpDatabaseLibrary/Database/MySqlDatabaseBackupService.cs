#nullable enable
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MudSharp.Database;

public sealed class MySqlDatabaseBackupService : IDatabaseBackupService
{
    private const string MigrationHistoryTableName = "__EFMigrationsHistory";

    public string CreateBackup(string connectionString, string backupDirectory)
    {
        Directory.CreateDirectory(backupDirectory);
        MySqlConnectionStringBuilder builder = MySqlConnectionStrings.CreateBuilder(connectionString);
        string fileName = $"{builder.Database}-DB-Backup-{DateTime.UtcNow:yyyyMMddHHmmss}.sql";
        string destination = Path.Combine(backupDirectory, fileName);

        using MySqlConnection connection = new(builder.ConnectionString);
        using MySqlCommand command = new()
        {
            Connection = connection
        };
        using MySqlBackup backup = new(command);
        connection.Open();
        backup.ExportInfo.AddCreateDatabase = true;
        backup.ExportInfo.AddDropDatabase = true;
		// A custom SELECT list also filters the tables exported by MySqlBackup.NET.
		// Include every base table and verify the provider discovered the same set.
		var queries = BuildExportQueries(ReadBackupColumns(connection));
		backup.ExportInfo.TablesToBeExportedDic = queries;
		var pending = $"{destination}.{Guid.NewGuid():N}.tmp";
		try
		{
			backup.ExportToFile(pending);
			if (backup.Database.Tables.Count != queries.Count ||
			    backup.Database.Tables.Any(table => !queries.ContainsKey(table.Name)))
			{
				throw new InvalidOperationException("The database table list changed during backup. Retry the backup.");
			}

			File.Move(pending, destination, overwrite: true);
			return destination;
		}
		finally
		{
			File.Delete(pending);
		}
	}

	private static IEnumerable<(string Table, string Column, string DataType)> ReadBackupColumns(MySqlConnection connection)
	{
		using var command = connection.CreateCommand();
		command.CommandText = """
			SELECT c.TABLE_NAME, c.COLUMN_NAME, c.DATA_TYPE
			FROM INFORMATION_SCHEMA.COLUMNS c
			JOIN INFORMATION_SCHEMA.TABLES t ON t.TABLE_SCHEMA = c.TABLE_SCHEMA AND t.TABLE_NAME = c.TABLE_NAME
			WHERE c.TABLE_SCHEMA = DATABASE() AND t.TABLE_TYPE = 'BASE TABLE'
			  AND c.EXTRA NOT LIKE '%INVISIBLE%'
			ORDER BY c.TABLE_NAME, c.ORDINAL_POSITION
			""";
		using var reader = command.ExecuteReader();
		while (reader.Read())
		{
			yield return (reader.GetString(0), reader.GetString(1), reader.GetString(2));
		}
	}

	internal static Dictionary<string, string> BuildExportQueries(
		IEnumerable<(string Table, string Column, string DataType)> columns)
	{
		static bool IsDecimal(string type) => type.Equals("decimal", StringComparison.OrdinalIgnoreCase);
		static string Quote(string name) => $"`{QueryExpress.EscapeIdentifier(name)}`";

		// The connector can round or overflow before the backup writer sees a CLR decimal.
		// Ask MySQL for exact text under the original column name. SQL NULL stays NULL.
		var queries = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var table in columns.GroupBy(column => column.Table, StringComparer.Ordinal))
		{
			var selection = "*";
			if (table.Any(column => IsDecimal(column.DataType)))
			{
				selection = string.Join(", ", table.Select(column =>
				{
					var name = Quote(column.Column);
					return IsDecimal(column.DataType)
						? $"CAST({name} AS CHAR) AS {name}"
						: name;
				}));
			}

			queries.Add(table.Key, $"SELECT {selection} FROM {Quote(table.Key)};");
		}

		return queries;
	}

	public void RestoreBackup(string connectionString, string backupFilePath)
	{
		MySqlConnectionStringBuilder builder = MySqlConnectionStrings.CreateBuilder(connectionString);
		if (string.IsNullOrWhiteSpace(builder.Database))
		{
			throw new InvalidOperationException("Cannot restore a database backup when the connection string has no database name.");
		}

		string escapedDatabaseName = builder.Database.Replace("`", "``", StringComparison.Ordinal);
		string serverConnectionString = GetServerConnectionString(connectionString);
		using MySqlConnection connection = new(serverConnectionString);
		using MySqlCommand command = new()
        {
			Connection = connection
		};
		connection.Open();
		command.CommandText = $"CREATE DATABASE IF NOT EXISTS `{escapedDatabaseName}`; USE `{escapedDatabaseName}`;";
		command.ExecuteNonQuery();
		using MySqlBackup backup = new(command);
		backup.ImportFromFile(backupFilePath);
	}

    public bool DatabaseLooksBlank(string connectionString)
    {
        MySqlConnectionStringBuilder builder = MySqlConnectionStrings.CreateBuilder(connectionString);
        string databaseName = builder.Database;
        if (string.IsNullOrWhiteSpace(databaseName))
        {
            return true;
        }

        using MySqlConnection connection = new(GetServerConnectionString(connectionString));
        connection.Open();

        using MySqlCommand existsCommand = connection.CreateCommand();
        existsCommand.CommandText =
            "SELECT COUNT(*) FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @databaseName;";
        existsCommand.Parameters.AddWithValue("@databaseName", databaseName);
        bool exists = Convert.ToInt32(existsCommand.ExecuteScalar()) > 0;
        if (!exists)
        {
            return true;
        }

        using MySqlCommand tableCommand = connection.CreateCommand();
        tableCommand.CommandText =
            """
			SELECT COUNT(*)
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_SCHEMA = @databaseName
			AND TABLE_TYPE = 'BASE TABLE';
			""";
        tableCommand.Parameters.AddWithValue("@databaseName", databaseName);
        int tableCount = Convert.ToInt32(tableCommand.ExecuteScalar());
        if (tableCount == 0)
        {
            return true;
        }

        using MySqlCommand historyCommand = connection.CreateCommand();
        historyCommand.CommandText =
            """
			SELECT COUNT(*)
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_SCHEMA = @databaseName
			AND TABLE_NAME = @historyTable;
			""";
        historyCommand.Parameters.AddWithValue("@databaseName", databaseName);
        historyCommand.Parameters.AddWithValue("@historyTable", MigrationHistoryTableName);
        bool hasHistoryTable = Convert.ToInt32(historyCommand.ExecuteScalar()) > 0;
        return tableCount == 1 && hasHistoryTable;
    }

    public void RecreateEmptyDatabase(string connectionString)
    {
        MySqlConnectionStringBuilder builder = MySqlConnectionStrings.CreateBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(builder.Database))
        {
            throw new InvalidOperationException("Cannot recreate a database when the connection string has no database name.");
        }

        string escapedDatabaseName = builder.Database.Replace("`", "``", StringComparison.Ordinal);
        using MySqlConnection connection = new(GetServerConnectionString(connectionString));
        connection.Open();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText =
            $"""
			DROP DATABASE IF EXISTS `{escapedDatabaseName}`;
			CREATE DATABASE `{escapedDatabaseName}`;
			""";
        command.ExecuteNonQuery();
    }

	public void ExecuteSqlScript(string connectionString, string scriptContents)
	{
		using MySqlConnection connection = new(MySqlConnectionStrings.CreateBuilder(connectionString).ConnectionString);
		connection.Open();
		foreach (var batch in MySqlScriptBatchParser.Parse(scriptContents))
		{
			MySqlScript script = new(connection, batch.Script)
			{
				Delimiter = batch.Delimiter
			};
			script.Execute();
		}
	}

    private static string GetServerConnectionString(string connectionString)
    {
        MySqlConnectionStringBuilder builder = MySqlConnectionStrings.CreateBuilder(connectionString);
        builder.Database = string.Empty;
        return builder.ConnectionString;
    }
}
