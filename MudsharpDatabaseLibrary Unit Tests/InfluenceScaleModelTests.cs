#nullable enable
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Migrations;
using MudSharp.Models;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceScaleModelTests
{
	[TestMethod]
	public void Migration_OnlyCreatesOptInTablesWithUniqueReceiptAndSubjectKeys()
	{
		var migration = new _20261218063657_InfluenceScales();
		var operations = migration.UpOperations;
		Assert.IsTrue(operations.All(x => x is CreateTableOperation or CreateIndexOperation));
		var tables = operations.OfType<CreateTableOperation>().ToDictionary(x => x.Name);
		CollectionAssert.AreEquivalent(new[] { "InfluenceScales", "CharacterInfluences", "RoomInfluences", "InfluenceReceipts" },
			tables.Keys.ToArray());
		CollectionAssert.AreEqual(new[] { "ScaleId", "CharacterId" }, tables["CharacterInfluences"].PrimaryKey!.Columns);
		CollectionAssert.AreEqual(new[] { "ScaleId", "RoomId" }, tables["RoomInfluences"].PrimaryKey!.Columns);
		Assert.IsTrue(operations.OfType<CreateIndexOperation>().Any(x => x.Table == "InfluenceReceipts" && x.IsUnique &&
			x.Columns.SequenceEqual(new[] { "ScaleId", "Operation" })));
		CollectionAssert.AreEquivalent(tables.Keys.ToArray(), migration.DownOperations.OfType<DropTableOperation>().Select(x => x.Name).ToArray());
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void LiveState_HasConcurrencyControlAndSubjectOwnership_ReceiptsSurviveSubjectDeletion()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseMySql("server=localhost;database=unused", ServerVersion.Parse("8.0.36-mysql")).Options;
		using var context = new FuturemudDatabaseContext(options);
		foreach (var type in new[] { typeof(InfluenceScale), typeof(CharacterInfluence), typeof(RoomInfluence) })
		{
			Assert.IsTrue(context.Model.FindEntityType(type)!.FindProperty("Revision")!.IsConcurrencyToken);
		}

		foreach (var (type, owner) in new[] { (typeof(CharacterInfluence), typeof(Character)), (typeof(RoomInfluence), typeof(Room)) })
		{
			var subject = context.Model.FindEntityType(type)!.GetForeignKeys().Single(x => x.PrincipalEntityType.ClrType == owner);
			Assert.AreEqual(DeleteBehavior.Cascade, subject.DeleteBehavior);
		}

		var receiptOwner = context.Model.FindEntityType(typeof(InfluenceReceipt))!.GetForeignKeys().Single();
		Assert.AreEqual(typeof(InfluenceScale), receiptOwner.PrincipalEntityType.ClrType);
		Assert.AreEqual(DeleteBehavior.Restrict, receiptOwner.DeleteBehavior);
	}
}
