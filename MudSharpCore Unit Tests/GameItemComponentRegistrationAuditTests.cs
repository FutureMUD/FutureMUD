#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems;
using System;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class GameItemComponentRegistrationAuditTests
{
	[TestMethod]
	public void RegistrationAuditEntries_LiveRegistry_IsCompleteAndDeterministic()
	{
		var manager = new GameItemComponentManager();
		var entries = manager.RegistrationAuditEntries;

		Assert.IsNotEmpty(entries);
		foreach (var type in new[] { "PlayingCard", "PlayingCardPack", "GameRules" })
		{
			Assert.AreEqual(GameItemComponentTypeTechnology.None,
				entries.Single(e => e.CanonicalDatabaseType == type).Technology);
		}

		foreach (var type in new[] { "Grave", "Ossuary" })
		{
			var entry = entries.Single(x => x.CanonicalDatabaseType == type);
			Assert.AreEqual(GameItemComponentTypeTechnology.None, entry.Technology);
			CollectionAssert.Contains(entry.ExclusiveCapabilities.ToList(), "IContainer");
		}
		Assert.AreEqual(entries.Count,
			entries.Select(x => x.CanonicalDatabaseType).Distinct(StringComparer.OrdinalIgnoreCase).Count());
		Assert.IsTrue(entries.All(x => x.HasDatabaseLoader));
		Assert.IsTrue(entries.All(x => x.HasHelp));
		Assert.IsTrue(entries.All(x => x.HasPrototypeXmlLoad));
		Assert.IsTrue(entries.All(x => x.HasPrototypeXmlSave));
		Assert.IsTrue(entries.All(x => x.HasCreateNew));
		Assert.IsTrue(entries.All(x => x.HasComponentLoad));
		Assert.IsTrue(entries.All(x => x.HasRevisionCopy));
		Assert.IsTrue(entries.All(x => x.HasBuilderCommands));
		Assert.IsTrue(entries.All(x => !string.IsNullOrWhiteSpace(x.RuntimeComponentClass)));
		Assert.IsTrue(entries.All(x => x.HasRuntimeCopy));
		CollectionAssert.AreEqual(
			entries.Select(x => x.CanonicalDatabaseType).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),
			entries.Select(x => x.CanonicalDatabaseType).ToList());
	}

}
