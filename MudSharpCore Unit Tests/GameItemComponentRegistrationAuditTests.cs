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

		Assert.AreEqual(263, entries.Count);
		Assert.AreEqual(109, entries.Count(x => x.Technology == GameItemComponentTypeTechnology.Modern));
		Assert.AreEqual(18, entries.Count(x => x.Technology == GameItemComponentTypeTechnology.Futuristic));
		Assert.AreEqual(136, entries.Count(x => x.Technology == GameItemComponentTypeTechnology.None));
		foreach (var type in new[] { "PlayingCard", "PlayingCardPack", "GameRules" })
		{
			Assert.AreEqual(GameItemComponentTypeTechnology.None,
				entries.Single(e => e.CanonicalDatabaseType == type).Technology);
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

	[TestMethod]
	public void RegistrationAuditEntries_RecordsAliasesCapabilitiesAndRequirements()
	{
		var entries = new GameItemComponentManager().RegistrationAuditEntries;

		var refrigerator = entries.Single(x => x.CanonicalDatabaseType == "Refrigerator");
		Assert.AreEqual("refrigerator", refrigerator.PrimaryBuilderType);
		CollectionAssert.Contains(refrigerator.BuilderAliases.ToList(), "fridge");
		Assert.AreEqual(GameItemComponentTypeTechnology.Modern, refrigerator.Technology);

		var grave = entries.Single(x => x.CanonicalDatabaseType == "Grave");
		Assert.AreEqual("grave", grave.PrimaryBuilderType);
		Assert.AreEqual(GameItemComponentTypeTechnology.None, grave.Technology);
		CollectionAssert.Contains(grave.ExclusiveCapabilities.ToList(), "IContainer");

		var ossuary = entries.Single(x => x.CanonicalDatabaseType == "Ossuary");
		Assert.AreEqual("ossuary", ossuary.PrimaryBuilderType);
		Assert.AreEqual(GameItemComponentTypeTechnology.None, ossuary.Technology);
		CollectionAssert.Contains(ossuary.ExclusiveCapabilities.ToList(), "IContainer");

		var ammoClip = entries.Single(x => x.CanonicalDatabaseType == "AmmoClip");
		CollectionAssert.Contains(ammoClip.ExclusiveCapabilities.ToList(), "IAmmoClip");
		CollectionAssert.Contains(ammoClip.ExclusiveCapabilities.ToList(), "IContainer");

		var pocket = entries.Single(x => x.CanonicalDatabaseType == "FoldedPocket");
		CollectionAssert.Contains(pocket.ExclusiveCapabilities.ToList(), "ISpellPocket");
		CollectionAssert.Contains(pocket.ExclusiveCapabilities.ToList(), "IContainer");

		var pinPull = entries.Single(x => x.CanonicalDatabaseType == "PinPullDetonator");
		CollectionAssert.Contains(pinPull.RequiredSiblingCapabilities.ToList(), "IDetonatable");
		Assert.IsFalse(pinPull.HasContextDependentRequirements);

		var attachment = entries.Single(x => x.CanonicalDatabaseType == "FirearmAttachment");
		Assert.IsTrue(attachment.HasContextDependentRequirements);

		foreach (var canonicalType in new[]
		         {
			         "PowerTool", "Compressor", "Refrigerator", "Dryer", "PowerBank", "Photocopier",
			         "FaxMachine", "Vending Machine", "BankPayment", "Flare", "FlareAmmunition", "AmmoClip",
			         "BoltAction", "ClockDetonator", "RadioDetonator", "RadioDetonatorTransmitter"
		         })
		{
			var entry = entries.Single(x => x.CanonicalDatabaseType == canonicalType);
			Assert.IsFalse(string.IsNullOrWhiteSpace(entry.RuntimeComponentClass), canonicalType);
			Assert.IsTrue(entry.HasRuntimeCopy, canonicalType);
		}
	}
}
