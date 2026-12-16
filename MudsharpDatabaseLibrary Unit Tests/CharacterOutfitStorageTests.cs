#nullable enable

using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CharacterOutfitStorageTests
{
	[TestMethod]
	[TestCategory("Integration")]
	public void CharacterOutfitCollectionsCanExceedTheLegacyTextLimit()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseMySql("server=localhost;database=unused_model_only;uid=unused", ServerVersion.Parse("8.0.36-mysql")).Options);
		var outfits = db.Model.FindEntityType(typeof(Character))!.FindProperty(nameof(Character.Outfits))!;
		Assert.AreEqual("mediumtext", outfits.GetColumnType());
		Assert.IsTrue(outfits.IsNullable);
	}
}
