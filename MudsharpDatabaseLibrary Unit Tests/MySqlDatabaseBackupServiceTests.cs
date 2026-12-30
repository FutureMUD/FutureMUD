#nullable enable

using System;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MySql.Data.MySqlClient;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MySqlDatabaseBackupServiceTests
{
	[TestMethod]
	public void BuildExportQueries_ProjectsDecimalsAsServerTextAndKeepsAllTablesAndColumnNames()
	{
		var queries = MySqlDatabaseBackupService.BuildExportQueries(
		[
			("order", "id", "bigint"),
			("order", "amount", "decimal"),
			("order", "notes", "text"),
			("order", "fee`rate", "DECIMAL"),
			("log`items", "message", "varchar"),
			("log`items", "weight", "double")
		]);

		Assert.AreEqual(2, queries.Count);
		Assert.AreEqual(
			"SELECT `id`, CAST(`amount` AS CHAR) AS `amount`, `notes`, CAST(`fee``rate` AS CHAR) AS `fee``rate` FROM `order`;",
			queries["order"]);
		Assert.AreEqual("SELECT * FROM `log``items`;", queries["log`items"]);
	}

	[TestMethod]
	[DataRow("decimal(58,29)", "0.12345678901234567890123456785")]
	[DataRow("decimal(58,29)", "-99999999999999999999999999999.99999999999999999999999999999")]
	[DataRow("decimal(65,30)", "99999999999999999999999999999999999.999999999999999999999999999999")]
	public void ExportDecimalText_ProviderPreservesEveryDigitAndNull(string columnType, string value)
	{
		var column = new MySqlColumn("amount", typeof(decimal), columnType, "", true, "", "", "", "", "");
		var output = new StringBuilder();
		QueryExpress.ConvertToSqlFormat(output, value, column, true, true);
		Assert.AreEqual($"'{value}'", output.ToString());

		output.Clear();
		QueryExpress.ConvertToSqlFormat(output, DBNull.Value, column, true, true);
		Assert.AreEqual("NULL", output.ToString());
	}
}
