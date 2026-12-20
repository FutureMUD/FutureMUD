#nullable enable

using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ShopDisplayContainerModelTests
{
	[TestMethod]
	[TestCategory("Integration")]
	public void ShopDisplayContainer_Model_HasUniqueShopItemPairsAndCascadingForeignKeys()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseMySql("server=localhost;database=unused_model_only;uid=unused", ServerVersion.Parse("8.0.36-mysql")).Options);
		var entity = db.Model.FindEntityType(typeof(ShopDisplayContainer))!;
		CollectionAssert.AreEqual(new[] { nameof(ShopDisplayContainer.ShopId), nameof(ShopDisplayContainer.GameItemId) },
			entity.FindPrimaryKey()!.Properties.Select(x => x.Name).ToArray());
		var foreignKeys = entity.GetForeignKeys().ToList();
		CollectionAssert.AreEquivalent(new[] { typeof(Shop), typeof(GameItem) },
			foreignKeys.Select(x => x.PrincipalEntityType.ClrType).ToArray());
		Assert.IsTrue(foreignKeys.All(x => x.IsRequired && x.DeleteBehavior == DeleteBehavior.Cascade));
		Assert.AreEqual(nameof(Shop.DisplayContainers),
			foreignKeys.Single(x => x.PrincipalEntityType.ClrType == typeof(Shop)).PrincipalToDependent!.Name);
	}
}
