#nullable enable
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Models;

namespace MudsharpDatabaseLibrary_Unit_Tests;

[TestClass]
[TestCategory("Integration")]
public class ChargenQuestionnaireModelTests
{
	[TestMethod]
	public void QuestionnaireModel_NamesAndHistory_UseStableKeys()
	{
		using var context = new FuturemudDatabaseContextFactory().CreateDbContext([]);
		Assert.AreEqual("longtext", context.Model.FindEntityType(typeof(Chargen))!.FindProperty("Definition")!.GetColumnType());
		Assert.AreEqual("longtext", context.Model.FindEntityType(typeof(AccountNote))!.FindProperty("Text")!.GetColumnType());
		var answer = context.Model.FindEntityType(typeof(ChargenAnswer))!;
		Assert.IsTrue(answer.GetIndexes().Any(x => x.IsUnique &&
			x.Properties.Select(p => p.Name).SequenceEqual(["QuestionId", "Name"])));
		Assert.AreEqual(DeleteBehavior.Restrict, answer.GetForeignKeys().Single().DeleteBehavior);
		var history = context.Model.FindEntityType(typeof(CharacterQuestionnaireHistory))!;
		Assert.AreEqual("CharacterId", history.FindPrimaryKey()!.Properties.Single().Name);
		Assert.IsTrue(history.GetIndexes().Any(x => x.IsUnique && x.Properties.Single().Name == "ApplicationId"));
		Assert.IsTrue(history.FindProperty("Delivery")!.IsConcurrencyToken);
	}
}
